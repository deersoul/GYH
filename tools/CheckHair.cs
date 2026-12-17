// Build with /define:HAIR and CheckLayers.cs to replay the same movement suite.
// Compare the deformed Blender surfaces and body triangles, not their collision proxies.
using System;
using System.IO;
using System.Collections.Generic;
using GYH;

static partial class CheckLayers
{
    static V[] positions,world,coords;
    static V[][] morph;
    static int[] draw;
    static int[] relevant;
    static int checkedFrames;
    static float maxStretch,tipTravel,minDot=1;
    static V Read(BinaryReader r){return new V(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());}
    static void LoadHead(Guide g)
    {
        g.Sculpted=g.Webtoon=true;
        if(positions==null)
        using(var file=new BinaryReader(File.OpenRead("Assets/Resources/GuideHead.bytes")))
        {
            if(new string(file.ReadChars(4))!="GH01")throw new Exception("Guide format");
            int n=file.ReadInt32(),tri=file.ReadInt32(),keys=file.ReadInt32();
            positions=new V[n];world=new V[n];coords=new V[n];
            var visible=new List<int>();
            for(int i=0;i<n;i++)
            {
                positions[i]=Read(file);Read(file);coords[i]=Read(file);
                float k=coords[i].z;
                if(k==0 || k==5 || k>=11)visible.Add(i);
            }
            relevant=visible.ToArray();
            var ids=new List<int>();
            for(int i=0;i<tri;i+=3)
            {
                int a=file.ReadInt32(),b=file.ReadInt32(),c=file.ReadInt32();
                float k=coords[a].z;
                if(k==0 || k==5 || k>=11){ids.Add(a);ids.Add(b);ids.Add(c);}
            }
            draw=ids.ToArray();
            morph=new V[keys][];
            for(int k=0;k<keys;k++)
            {
                file.ReadBytes(16);int m=file.ReadInt32();morph[k]=new V[n];
                for(int i=0;i<m;i++){int id=file.ReadInt32();morph[k][id]=Read(file);Read(file);}
            }
        }
        foreach(int i in relevant)if(coords[i].z>=11)g.ReadLockVertex((int)coords[i].z-11,coords[i].y,positions[i]);
        g.BindLocks();
    }
    static float Ease(float v){v=Math.Max(0,Math.Min(1,v));return v*v*(3-2*v);}
    // Match the animated skin offsets in GuideSkin before the collar blend.
    static V IllustratedFace(V p)
    {
        float x=p.x*1000,y=p.y*1000,z=p.z*1000,a=Math.Abs(x);
        if(z<=24 && y>=-36)return p;
        float front=Ease((z-24)/42);
        float eye=front*Ease((a-1)/14)*(1-Ease((a-51)/22))*(1-Ease((Math.Abs(y)-9)/23));
        x+=Math.Sign(x)*.144f*(a-34)*eye;
        y+=(.327f*y-1.7f-.087f*(a-34))*eye;
        float nose=Bell(x/15,(y+35)/20),mouth=Bell(x/29,(y+70)/13);
        float tipLift=front*Bell(x/9.6f,(y+38)/10.5f);
        z+=1.32f*tipLift-front*(5.36f*nose+2.4f*mouth);
        y+=1.05f*tipLift;
        x*=1-.16f*mouth*front;
        float cheek=Bell((a-50)/24,(y+49)/23);
        x+=Math.Sign(x)*1.65f*cheek*front;
        z+=front*(1.45f*cheek-1.6f*Bell(x/25,(y+95)/18));
        y+=3.6f*Ease((-y-36)/65)*Ease(z/50);
        return new V(x*.001f,y*.001f,z*.001f);
    }
    static float Bell(float x,float y){return (float)Math.Exp(-x*x-y*y);}
    static void Skin(Guide g)
    {
        V side=V.Cross(g.HeadUp,g.HeadForward),collarSide=V.Cross(g.CollarUp,g.CollarForward);
        float lid=Math.Min(1,g.Blink+.08f*g.Focus+.035f*g.Smile);
        float half=1-Math.Abs(2*lid-1),closed=Math.Max(0,2*lid-1);
        foreach(int i in relevant)
        {
            V p=positions[i];
            if(coords[i].z>=11)
            {
                int index=((int)coords[i].z-11)*28+(int)Math.Round(coords[i].y*27);
                p+=g.LockDelta[index];
            }
            else if(coords[i].z==0)
                p+=morph[0][i]*half+morph[1][i]*closed+morph[2][i]*g.Focus+morph[3][i]*g.Smile+morph[4][i]*g.Wince;
            if(coords[i].z==0)p=IllustratedFace(p);
            V q=g.Face+side*p.x+g.HeadUp*p.y+g.HeadForward*p.z;
            if(coords[i].z==0 && p.y<-.063f)
            {
                float start=.066f+.039f*Ease((p.z+.03f)/.082f);
                float t=Ease((-p.y-start)/(.163f-start));
                t*=1-Ease((p.z-.014f)/.043f)*(1-Ease((-p.y-.11f)/.047f));
                V collar=g.CollarAnchor+collarSide*p.x+g.CollarUp*(p.y+.168f)+g.CollarForward*(p.z+.016f);
                q+=(collar-q)*t;
            }
            world[i]=q;
        }
    }

    // Hash only the moving hair into a 3D grid. Opposing triangles query those
    // cells and run the exact same piercing predicate as the garment test.
    const int Bins=65536;
    static int[] buckets=new int[Bins],seen=new int[16000],next=new int[200000],owner=new int[200000];
    static Face[] strands=new Face[16000];
    static int entries,hairCount,serial;
    static int Bin(float x){return (int)Math.Floor(x*65);}
    static int Hash(int x,int y,int z){return (x*73856093^y*19349663^z*83492791)&(Bins-1);}
    static Face Tri(V a,V b,V c,int group,int id)
    {
        V lo=new V(Math.Min(a.x,Math.Min(b.x,c.x)),Math.Min(a.y,Math.Min(b.y,c.y)),Math.Min(a.z,Math.Min(b.z,c.z)));
        V hi=new V(Math.Max(a.x,Math.Max(b.x,c.x)),Math.Max(a.y,Math.Max(b.y,c.y)),Math.Max(a.z,Math.Max(b.z,c.z)));
        return new Face{a=a,b=b,c=c,lo=lo,hi=hi,group=group,part=id};
    }
    static void Test(Face a,bool insert)
    {
        serial++;
        if(insert)strands[hairCount]=a;
        int x1=Bin(a.hi.x),y1=Bin(a.hi.y),z1=Bin(a.hi.z);
        for(int x=Bin(a.lo.x);x<=x1;x++)
        for(int y=Bin(a.lo.y);y<=y1;y++)
        for(int z=Bin(a.lo.z);z<=z1;z++)
        {
            int id=Hash(x,y,z);
            if(insert && a.group==0)
            {
                for(int e=buckets[id];e!=0;e=next[e])
                {
                    int index=owner[e];
                    if(seen[index]==serial)continue;
                    seen[index]=serial;
                    Face b=strands[index];
                    if(a.part==b.part)continue;
                    if(a.hi.x<=b.lo.x || a.lo.x>=b.hi.x || a.hi.y<=b.lo.y || a.lo.y>=b.hi.y || a.hi.z<=b.lo.z || a.lo.z>=b.hi.z)continue;
                    if(a.Crosses(ref b) && hits[Groups*2+(b.group==0?0:1)]++==0)
                        Console.WriteLine("Hair pair at frame {0}: {1} / {2}",checkedFrames,a.part,b.part);
                }
            }
            if(insert)
            {
                next[++entries]=buckets[id];buckets[id]=entries;owner[entries]=hairCount;
                continue;
            }
            for(int e=buckets[id];e!=0;e=next[e])
            {
                int index=owner[e];
                if(seen[index]==serial)continue;
                seen[index]=serial;
                Face b=strands[index];
                if(a.hi.x<=b.lo.x || a.lo.x>=b.hi.x || a.hi.y<=b.lo.y || a.lo.y>=b.hi.y || a.hi.z<=b.lo.z || a.lo.z>=b.hi.z)continue;
                if(a.Crosses(ref b))
                {
                    int key=b.group*Groups+a.group;
                    if(hits[key]++==0 && frames[key]==0)
                        Console.WriteLine("frame {0} contact: hair {1} tri {2} vs {3}, point {4:f3} {5:f3} {6:f3}",checkedFrames,b.group,b.part,a.group,b.a.x,b.a.y,b.a.z);
                }
            }
        }
        if(insert)hairCount++;
    }
    // Compare the final vertex edges, independently of the solver's radius.
    // Edges linearly interpolate between common planes, so a strictly positive
    // gap at both ends also separates the triangles throughout the span.
    static readonly float[] frontEdge=new float[Guide.StrandCount*Guide.StrandRows];
    static readonly float[] backEdge=new float[frontEdge.Length],plane=new float[Guide.StrandRows*2];
    static readonly V[] roots=new V[Guide.StrandCount];
    static float leastGap=1;
    static long peakContact;
    static void CheckPlanes(Guide g)
    {
        for(int i=0;i<frontEdge.Length;i++){frontEdge[i]=-1;backEdge[i]=1;}
        Array.Clear(plane,0,plane.Length);
        foreach(int i in relevant)if(coords[i].z>=11)
        {
            int strand=(int)coords[i].z-11,row=(int)Math.Round(coords[i].y*27);
            int k=strand*Guide.StrandRows+row;
            V p=positions[i]+g.LockDelta[k];
            int level=strand/(Guide.StrandCount/2)*Guide.StrandRows+row;
            if(plane[level]!=0 && Math.Abs(plane[level]-p.y)>1e-7f)throw new Exception("Sheared level");
            plane[level]=p.y;
            frontEdge[k]=Math.Max(frontEdge[k],p.z);
            backEdge[k]=Math.Min(backEdge[k],p.z);
        }
        int active=0;
        for(int side=0;side<2;side++)
        for(int j=0;j<Guide.StrandRows;j++)
        {
            float last=1;
            int layer=side*Guide.StrandRows+j;
            if(j>0 && plane[layer]!=0 && plane[layer-1]!=0 && plane[layer]>=plane[layer-1])throw new Exception("Inverted level");
            for(int s=side*Guide.StrandCount/2;s<(side+1)*Guide.StrandCount/2;s++)
            {
                int i=s*Guide.StrandRows+j;
                if(frontEdge[i]==-1)continue;
                float gap=last-frontEdge[i];
                if(!(gap>.00005f))throw new Exception("Fibre gap "+gap+" at "+s+" row "+j);
                leastGap=Math.Min(leastGap,gap);
                last=backEdge[i];
                if(j==0 || frontEdge[i-1]==-1)
                {
                    active++;
                    if(checkedFrames==1)roots[s]=g.LockDelta[i];
                    if((roots[s]-g.LockDelta[i]).Length>1e-7f)throw new Exception("Loose root");
                }
            }
        }
        if(active!=Guide.StrandCount)throw new Exception("Missing strands");
        peakContact=Math.Max(peakContact,g.FibreContacts);
    }
    static void MeasureHair(Guide g)
    {
        checkedFrames++;
        Array.Clear(buckets,0,buckets.Length);entries=hairCount=0;
        Skin(g);
        CheckPlanes(g);
        for(int i=0;i<draw.Length;i+=3)
            if(coords[draw[i]].z>=11)Test(Tri(world[draw[i]],world[draw[i+1]],world[draw[i+2]],1,draw[i]),true);
        for(int i=0;i<count;i++)if(faces[i].group==13)
        {
            Face b=faces[i];b.group=0;
            // Each woven section has 54 rows of 8 quads, followed by the tail.
            b.part=-1-(i-(count-(g.BraidEnd-g.BraidStart)/3))/(54*8*2);
            Test(b,true);
        }
        for(int i=0;i<draw.Length;i+=3)
            if(coords[draw[i]].z<11)Test(Tri(world[draw[i]],world[draw[i+1]],world[draw[i+2]],coords[draw[i]].z==5?9:10,-1),false);
        for(int i=0;i<count;i++)
        {
            Face a=faces[i];
            // Omit the braid's own elastic and its two tied streamers.
            if(a.group==13 || a.group==4 || a.group==10 || a.group==9)continue;
            Test(a,false);
        }
        for(int i=1;i<g.plait.Length;i++)
        {
            V p=g.plait[i-1],q=g.plait[i];
            if((p-q).Length>Math.Max(.06f,maxStretch))
                Console.WriteLine("stretch {0} link {1} ({2:f2},{3:f2},{4:f2}) to ({5:f2},{6:f2},{7:f2})",checkedFrames,i,p.x,p.y,p.z,q.x,q.y,q.z);
            maxStretch=Math.Max(maxStretch,(p-q).Length);
            if(i>1)
            {
                float dot=V.Dot((q-p).Unit,(p-g.plait[i-2]).Unit);
                if(dot<Math.Min(minDot,.2f))
                    Console.WriteLine("Bend f{0} i{1} dot {2:f2} at {3:f3} {4:f3} {5:f3}",checkedFrames,i,dot,p.x,p.y,p.z);
                minDot=Math.Min(minDot,dot);
            }
        }
        for(int i=0;i<g.LockDelta.Length;i++)
        {

            tipTravel=Math.Max(tipTravel,g.LockDelta[i].Length);
        }
    }
    static void HairSummary()
    {
        Console.WriteLine("Hair: {0} poses, max guide offset {1:f2} mm, peak braid link {2:f2} mm",checkedFrames,tipTravel*1000,maxStretch*1000);
        Console.WriteLine("Min consecutive tangent dot {0:f3}",minDot);
        Console.WriteLine("Smallest free edge gap {0:f4} mm, peak cumulative contacts {1}",leastGap*1000,peakContact);
        if(peakContact==0)throw new Exception("No contacts resolved");
        if(minDot<0)throw new Exception("Braid folded back on itself");
        if(!(maxStretch<.0341f))throw new Exception("Stretched braid");
        if(!(tipTravel>.001f && tipTravel<.06f))throw new Exception("Missing or divergent motion");
    }
}
