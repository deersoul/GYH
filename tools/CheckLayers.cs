using System;
using GYH;

// Independent narrow phase on the final rendered triangles. Coplanar contacts
// and shared seams do not count: a segment must pass through a triangle's interior.
static partial class CheckLayers
{
    struct Face:IComparable<Face>
    {
        public V a,b,c,lo,hi;
        public int group,part,pin;
        public int CompareTo(Face f){return lo.y.CompareTo(f.lo.y);}
        // Double precision prevents near-parallel pleats giving a spurious
        // crossing when the two rows lie on the same section of the waist.
        static double Triple(V a,V b,V c)
        {
            return a.x*((double)b.y*c.z-(double)b.z*c.y)
                +a.y*((double)b.z*c.x-(double)b.x*c.z)
                +a.z*((double)b.x*c.y-(double)b.y*c.x);
        }
        static bool Pierces(V a,V b,ref Face f)
        {
            V u=f.b-f.a,v=f.c-f.a,dir=b-a,d=a-f.a;
            double det=Triple(u,dir,v);
            if(Math.Abs(det)<1e-11)return false;
            double s=Triple(d,dir,v)/det;
            const double eps=.00025;
            if(s<=eps||s>=1-eps)return false;
            double t=Triple(dir,d,u)/det;
            if(t<=eps||s+t>=1-eps)return false;
            double k=Triple(v,d,u)/det;
            return k>eps && k<1-eps;
        }
        public bool Crosses(ref Face f)
        {
            if(part==f.part && (Shared(a,ref f)||Shared(b,ref f)||Shared(c,ref f)))return false;
            return Pierces(a,b,ref f)||Pierces(b,c,ref f)||Pierces(c,a,ref f)
                ||Pierces(f.a,f.b,ref this)||Pierces(f.b,f.c,ref this)||Pierces(f.c,f.a,ref this);
        }
        static bool Shared(V p,ref Face f)
        {
            V a=p-f.a,b=p-f.b,c=p-f.c;
            return V.Dot(a,a)<4e-10f||V.Dot(b,b)<4e-10f||V.Dot(c,c)<4e-10f;
        }
    }
    const int Jacket=5,FirstDetail=6,Cuff=11,Groups=12;
    static readonly Face[] faces=new Face[22000];
    static int count;
#if HAIR
    static readonly string[] labels={"skirt","overskirt","sash","sleeve","hair tie","jacket","front knot","back knot","norigae","ear","face/neck","cuff"};
    static readonly string[] hairLabels={"braid","locks","weave"};
#else
    static readonly string[] labels={"skirt","overskirt","sash","sleeve","hair tie","jacket","front knot","back knot","norigae","earrings","braid knot","cuff"};
#endif
    static readonly int[] hits=new int[Groups*Groups],frames=new int[Groups*Groups],worst=new int[Groups*Groups];

    static void Add(Guide g,int start,int end,int group,int part,int pin=0)
    {
        for(int i=start;i<end;i+=3)
        {
            V a=g.Points[i],b=g.Points[i+1],c=g.Points[i+2];
            V lo=new V(Math.Min(a.x,Math.Min(b.x,c.x)),Math.Min(a.y,Math.Min(b.y,c.y)),Math.Min(a.z,Math.Min(b.z,c.z)));
            V hi=new V(Math.Max(a.x,Math.Max(b.x,c.x)),Math.Max(a.y,Math.Max(b.y,c.y)),Math.Max(a.z,Math.Max(b.z,c.z)));
            faces[count++]=new Face{a=a,b=b,c=c,lo=lo,hi=hi,group=group,part=part,pin=i-start<18?pin:0};
        }
    }
    static void Read(Guide g)
    {
        count=0;
        int pieces=0,ties=0,outer=0,sleeves=0,inner=0,cuffs=0,seam=-1;
        for(int start=0,end;start<g.Count;start=end)
        {
            float kind=g.Surface[start].z;
            end=start+3;
            while(end<g.Count && g.Surface[end].z==kind)end+=3;
            if(kind==24 && end-start==264)end=start+132;
            int group,pin=0;
            if(kind==2){group=0;inner++;}
            else if(kind==24 && end-start==24*3*6)
            {
                group=Cuff;cuffs++;
                if(seam<0)throw new Exception("Missing sleeve");
                for(int j=0;j<24;j++)
                for(int v=0;v<=1;v++)
                    if((g.Points[seam+6*j+v]-g.Points[start+6*j+v]).Length>.000001f)
                        throw new Exception("Open cuff seam");
                seam=-1;
            }
            else if(kind==23 && end-start>132){group=1;outer++;}
            else if((kind==23 || kind==24) && end-start==132)
            {
                group=ties<4?2:4;
                pin=ties<4?((ties%2==0)?6:7):10;
                ties++;
            }
            else if(kind==21 && end-start==24*24*6){group=3;sleeves++;seam=start;}
            else continue;
            Add(g,start,end,group,++pieces,pin);
        }
        if(inner!=1 || outer!=1 || ties!=6 || sleeves!=2 || cuffs!=2) { Console.WriteLine("Layout {0} {1} {2} {3} {4}",inner,outer,ties,sleeves,cuffs);Environment.Exit(2); }
        Add(g,g.JacketStart,g.JacketEnd,Jacket,++pieces);
        for(int i=0;i<g.DetailStart.Length;i++)
        {
            if(g.DetailEnd[i]<=g.DetailStart[i])throw new Exception("Missing detail "+i);
            Add(g,g.DetailStart[i],g.DetailEnd[i],FirstDetail+i,++pieces);
        }
#if HAIR
        Add(g,g.BraidStart,g.BraidEnd,13,++pieces);
#else
        Array.Sort(faces,0,count);
#endif
    }
    static void Measure(Guide g)
    {
        Read(g);
        Array.Clear(hits,0,hits.Length);
#if HAIR
        MeasureHair(g);
#else
        for(int i=0;i<count;i++)
        {
            Face a=faces[i];
            for(int j=i+1;j<count && faces[j].lo.y<a.hi.y;j++)
            {
                if(a.hi.x<=faces[j].lo.x||a.lo.x>=faces[j].hi.x||a.hi.z<=faces[j].lo.z||a.lo.z>=faces[j].hi.z)continue;
                int x=Math.Min(a.group,faces[j].group),y=Math.Max(a.group,faces[j].group);
                // Only skip sewn joins and a component's own solid geometry.
                // The first three ribbon rows still collide with other garments.
                if(x==y && x>=Jacket)continue;
                if(y==Jacket && x!=2 && x!=4)continue;
                if(a.pin!=0 && a.pin==faces[j].group)continue;
                if(faces[j].pin==a.group && a.group>=FirstDetail)continue;
                if(a.Crosses(ref faces[j]))hits[x*Groups+y]++;
            }
        }
        #endif
        for(int i=0;i<hits.Length;i++)if(hits[i]>0){frames[i]++;worst[i]=Math.Max(worst[i],hits[i]);}
    }

    static int Main(string[] args)
    {
        int hz=args.Length>0?int.Parse(args[0]):60;
        string[] scenes={"turn","roll","cast","combined","roll to cast","snap turns"};
        int failures=0;
        for(int scene=0;scene<scenes.Length;scene++)
        {
            var guide=new Guide();
#if HAIR
            LoadHead(guide);
#endif
            Array.Clear(frames,0,frames.Length);Array.Clear(worst,0,worst.Length);
            var f=new Encounter();
            guide.Pose(f.Player,f);
            int any=0,core=0;
            int total=scene==3?hz*3:hz;
            for(int i=0;i<total;i++)
            {
                float t=i/(float)hz;
                bool roll=scene==1 && i==hz/4;
                float x=scene==0?(t<.25f?1:t<.56f?-1:0):scene==1?(t<.25f?1:-1):.6f;
                float z=scene==0?(t<.56f?0:t<.78f?1:-1):scene==1?.3f:-.6f;
                if(scene==3)
                {
                    // Reverse rapidly while holding cast, rolling once per second.
                    float b=(float)Math.Floor(t*5)*2.49f+2;
                    x=(float)Math.Cos(b);
                    z=(float)Math.Sin(b);
                    roll=i%hz==hz/4;
                }
                bool cast=scene==2 || scene==3;
                if(scene==4)
                {
                    roll=i==0;
                    cast=i>0 && !f.Player.Rolling;
                    x=cast?1:-1;z=cast?-.25f:.18f;
                }
                if(scene==5)
                {
                    int n=i*9/hz;
                    x=n%2==0?1:-1;z=n%4<2?.34f:-.34f;
                }
                f.Tick(1f/hz,x,z,false,roll,cast);
                if(scene==4 && cast && f.Casts==0)throw new Exception("Missed first post-roll cast");
                guide.Pose(f.Player,f);
                Measure(guide);
                if(Array.Exists(hits,n=>n!=0))any++;
                if(hits[0]+hits[1]+hits[2]+hits[Groups+1]+hits[Groups+2]+hits[Groups*2+2]>0)core++;
                if(args.Length>1 && args[1]=="detail")Console.WriteLine("{0} {1}: {2}",scene,i,string.Join(",",hits));
            }
            failures+=any;
#if HAIR
            Console.WriteLine("{0} {1} Hz: hair crossings {2}/{3}",scenes[scene],hz,any,total);
            for(int i=0;i<hits.Length;i++)if(frames[i]>0)
                Console.WriteLine("  {0}/{1} {2} frames, peak {3} pairs",hairLabels[i/Groups],i/Groups==2?hairLabels[i%Groups]:labels[i%Groups],frames[i],worst[i]);
#else
            Console.WriteLine("{0} {1} Hz: any {2}/{4}, skirt and sash {3}/{4}",scenes[scene],hz,any,core,total);
            for(int i=0;i<hits.Length;i++)if(frames[i]>0)
                Console.WriteLine("  {0}/{1} {2} frames, peak {3} pairs",labels[i/Groups],labels[i%Groups],frames[i],worst[i]);
#endif
        }
#if HAIR
        HairSummary();
#endif
        return failures==0?0:1;
    }
}



