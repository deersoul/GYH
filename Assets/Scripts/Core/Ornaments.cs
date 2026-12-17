using System;

namespace GYH
{
    public sealed partial class Guide
    {
        // Mesh ranges are also used by the independent triangle intersection test.
        internal int JacketStart,JacketEnd;
        internal enum Detail { Front, Back, Pendant, Earrings, Braid }
        internal readonly int[] DetailStart=new int[5],DetailEnd=new int[5];
        void BeginDetail(Detail part) { DetailStart[(int)part]=Count; }
        void EndDetail(Detail part) { DetailEnd[(int)part]=Count; }

        // Deflection relative to a moving attachment. Transfer part of the
        // motion in character space, with critically limited excursions on rolls.
        struct Spring
        {
            V prior,offset,velocity;
            public V Swing(Guide g,V target,float stiffness,float drag,float freedom,float limit)
            {
                if(g.dt<0) { prior=target; offset=velocity=new V(); }
                if(g.dt<=0)return target+offset;
                int n=g.drapeSteps;
                float h=g.dt/n;
                V drive=(prior.Turn(-g.turn)+g.translation-target)*freedom;
                prior=target;
                float decay=(float)Math.Exp(-drag*h);
                for(int i=0;i<n;i++)
                {
                    offset+=drive*(1f/n);
                    velocity=velocity*decay+(g.gravity*freedom-offset*stiffness)*h;
                    offset+=velocity*h;
                    if(V.Dot(offset,offset)>limit*limit)
                    {
                        V dir=offset.Unit;
                        offset=dir*limit;
                        velocity-=dir*Math.Max(0,V.Dot(dir,velocity));
                    }
                }
                return target+offset;
            }
        }
        readonly Spring[] loops=new Spring[4],earrings=new Spring[2];

        void EarDrops(Motion a,float tilt,float yaw)
        {
            BeginDetail(Detail.Earrings);
            material=Fabric.Metal;
            for(int s=-1;s<=1;s+=2)
            {
                V pin=Sculpted?new V(s*.091f,-.040f,-.003f):new V(s*.098f,-.042f,-.011f);
                V stud=a.head+Bend(pin,tilt).Turn(yaw);
                V target=stud+new V(s*.007f,-.038f,.006f);
                V p=earrings[(s+1)/2].Swing(this,target,235,10,.13f,.027f);
                V d=p-stud;
                d.x=s*Math.Max(.005f,d.x*s);
                p=stud+d.Unit*.04f;
                Oval(stud,.0038f,.0038f,.0038f,Gold,12,7);
                Tube(stud,p,.0024f,.0016f,Gold,6);
                Oval(p,.0062f,.0115f,.0062f,0x81d2c8,16,10);
            }
            EndDetail(Detail.Earrings);
        }

        // Keep the bow and ribbon over the collar, belt and folded panels.
        float KnotDepth(float x,float y,int sign)
        {
            float level=Movement.Clamp((y-waistCenter.y+.023f)/Math.Max(.1f,chest.y+.023f),0,1);
            float side=x-waistCenter.x-level*chest.x;
            float span=.177f+.021f*Sin(level*Pi);
            float body=sign*waistCenter.z+level*sign*chest.z+
                (float)Math.Sqrt(Math.Max(0,span*span-side*side));
            return Math.Max(body,sign*CoverDepth(x,y,sign));
        }
        V chest;
        readonly V[] guards=new V[48];
        readonly float[] sizes=new float[48];
        int guardCount;
        void Guard(V center,float radius)
        {
            guards[guardCount]=center;
            sizes[guardCount++]=radius;
        }
        // Intersect the sleeve plane with each small sphere. Slide the ring
        // along that plane, so it stays ordered with the rings on either side.
        void ClearDetails(int row,V spine,ref V move)
        {
            V center=(grid[row]+grid[row+12])*.5f;
            for(int i=0;i<guardCount;i++)
            {
                V d=center+move-guards[i];
                float z=V.Dot(d,spine);
                float r=sizes[i]+.021f;
                if(Math.Abs(z)>=r)continue;
                V normal=d-spine*z;
                float span=normal.Length;
                if(span>.32f || span<.00001f)continue;
                normal*=1/span;
                // Around the bows the upper arm must consistently pass over
                // the knot, even if its centre crosses the sleeve plane.
                if(i<bowCount && Math.Abs(spine.y)<.69f && normal.y<.66f)
                {
                    float bias=Ease((.19f-span)/.098f)*Ease((.69f-Math.Abs(spine.y))/.24f);
                    normal=Lerp(normal,(Up-spine*spine.y).Unit,bias).Unit;
                }
                float gap=(float)Math.Sqrt(r*r-z*z)-V.Dot(d,normal);
                float need=0;
                for(int j=0;j<24;j++)
                    need=Math.Max(need,gap+V.Dot(center-grid[row+j],normal));
                move+=normal*need;
            }
        }
        int bowCount;
        V FitCuff(V shoulder,ref V wrist,int side)
        {
            V pole=new V(side*.44f,-.73f,-.88f);
            V elbow=Joint(shoulder,ref wrist,pole,.302f,.263f);
            for(int pass=0;pass<4;pass++)
            {
                // Moving just the coloured cuff would detach it from the hand.
                // Re-solve the whole arm after pushing the wrist out of contact.
                V center=wrist+(elbow-wrist).Unit*.017f;
                V target=center;
                ProjectCloth(ref target,.111f,true);
                // When casting, the centre may already be above the waist
                // while the lower rim still catches on the outer pleats.
                if(center.y<waistCenter.y+.105f)
                {
                    V arm=(wrist-elbow).Unit;
                    V along=V.Cross(arm,Math.Abs(arm.y)>.92f?North:Up).Unit;
                    V across=V.Cross(arm,along);
                    for(int k=0;k<16;k++)
                    {
                        V dir=along*Cos(k*Pi/8)+across*Sin(k*Pi/8);
                        V edge=target+dir*.071f-arm*.022f;
                        V clear=edge;
                        ProjectCloth(ref clear,.027f,true);
                        V slide=clear-edge;
                        target+=slide+Up*(.36f*slide.Length);
                    }
                }
                for(int i=0;i<guardCount;i++)
                {
                    V d=target-guards[i];
                    float gap=sizes[i]+.083f;
                    if(V.Dot(d,d)>=gap*gap)continue;
                    d.x=side*Math.Max(.04f,side*d.x);
                    target=guards[i]+d.Unit*gap;
                }
                V push=target-center;
                if(V.Dot(push,push)<.000001f)break;
                wrist+=push+Right*(side*.45f*push.Length);
                elbow=Joint(shoulder,ref wrist,pole,.302f,.263f);
            }
            return elbow;
        }
        void WaistOrnaments(Motion a)
        {
            guardCount=0;
            chest=a.neck-a.waist;
            V tie=Bodice(a,.22f,.34f);
            tie.x=a.waist.x+.034f+.037f*a.twist;
            V loop=a.waist-North.Turn(a.twist*.14f)*.19f+Up*.042f;
            tie.z=KnotDepth(tie.x,tie.y,1)+.023f;
            loop.z=-KnotDepth(loop.x,loop.y,-1)-.026f;
            Bow(a,tie,1);
            Bow(a,loop,-1);
            bowCount=guardCount;
            for(int s=-1;s<=1;s+=2)
            {
                Streamer(tie-Up*.014f,new V(.047f*s,-.219f,.105f)*(1-.58f*a.tuck),.016f,a.time+.12f*s,Fabric.Crimson,Red,.3f,a);
                Streamer(loop-Up*.022f,new V(.168f*s+.222f*a.reach+.17f*a.turn,-.47f+.065f*s,-.32f-.19f*a.trail)
                    *(1-.61f*a.tuck),.033f,a.time+.2f*s,s>0?Fabric.Crimson:Fabric.Jade,s>0?Red:0x195151,1,a);
            }
            Norigae(a);
        }
        void Bow(Motion a,V pin,int sign)
        {
            bool front=sign==1;
            Detail part=front?Detail.Front:Detail.Back;
            BeginDetail(part);
            V outwards=North*sign;
            float size=front?.59f:.84f;
            Guard(pin+outwards*(.006f*size),.038f*size);
            for(int s=-1;s<=1;s+=2)
            {
                V rest=new V(.114f*s,.036f,.009f*sign)*size;
                V tip=loops[(front?0:2)+(s+1)/2].Swing(this,pin+rest,335,16,.19f,.04f*size);
                V axis=(tip-pin).Unit*rest.Length;
                V prev=pin;
                // Folded loop. The upper and lower edges return into the knot.
                for(int j=1;j<=16;j++)
                {
                    float t=j*Pi/8;
                    V center=pin+axis*(.5f-.5f*Cos(t))+Up*(.023f*size*Sin(t));
                    center.z=sign*Math.Max(sign*center.z,KnotDepth(center.x,center.y,sign)+.014f*size);
                    if(j%2==0)Guard(center,.019f*size);
                    material=Fabric.Ribbon;
                    Tube(prev,center,.009f*size,.009f*size,Red,6);
                    Tube(prev+outwards*(.008f*size),center+outwards*(.008f*size),.0014f*size,.0014f*size,Gold,4);
                    prev=center;
                }
            }
            material=Fabric.Ribbon;
            Oval(pin,.034f*size,.03f*size,.021f*size,0xb71430,12,7);
            Rosette(pin+outwards*(.021f*size),outwards,.018f*size);
            EndDetail(part);
        }
        void Rosette(V p,V normal,float r)
        {
            material=Fabric.Metal;
            V along=V.Cross(Up,normal);
            for(int i=0;i<5;i++)
            {
                float t=2*i*Pi/5;
                V petal=p+(Up*Cos(t)+along*Sin(t))*(r*.66f);
                Oval(petal,.38f*r,.4f*r,.38f*r,Gold,6,4);
            }
            Oval(p+normal*(r*.23f),r*.51f,r*.51f,r*.51f,0x60d4bd,8,5);
        }

        const int Links=12;
        readonly V[] bead=new V[Links+1],speed=new V[Links+1],before=new V[Links+1];
        internal V Tassel {get {return bead[Links];}}
        static float CordLength(int i) { return i<=9?.039f:.041f; }
        static float Freedom(int i) { return i==0?0:i==9?.46f:i>9?1.6f:1; }

        // Constrain the drop to the sector between the lantern sleeve and
        // the front sash. Project against the moving folds, not a rest skirt.
        V OutsidePanel(V p,int i)
        {
            V axis=Axis(p.y),d=p-axis;
            float angle=Movement.Clamp((float)Math.Atan2(d.x,d.z),-.86f,-.55f);
            p=axis+Ring(angle)*Math.Max(.21f,d.Length);
            float gap=i>=9?.062f:.043f;
            V hit=p;
            ProjectCloth(ref hit,gap,true);
            // Resolve a component of the contact uphill, so a knee under
            // the silk raises the cord instead of pulling the links apart.
            float step=(hit-p).Length;
            if(step>.0001f)
            {
                p.y=Math.Min(bead[i-1].y-.005f,p.y+.62f*step);
                ProjectCloth(ref p,gap,true);
            }
            if(i>=9)
            {
                // The jade drop and the fringe span several pleats at
                // a time. Sample their lower and upper edges at the knee.
                V lo=p-Up*.023f,hi=p+Up*.023f;
                ProjectCloth(ref lo,.049f,true);
                ProjectCloth(ref hi,.049f,true);
                V dir=Ring(angle);
                p+=dir*Math.Max(0,Math.Max(V.Dot(lo-p,dir),V.Dot(hi-p,dir)));
            }
            return p;
        }
        void SimulateCord(Motion a,V hook)
        {
            if(dt==0)return;
            bool reset=dt<0;
            int n=drapeSteps;
            float h=reset?0:dt/n;
            float drag=(float)Math.Exp(-h*(5.6f+9*a.tuck));
            V origin=bead[0];
            float yaw=-(float)Math.Atan2(Sin(turn),Cos(turn))/n;
            for(int step=1;step<=n;step++)
            {
                bead[0]=reset?hook:Lerp(origin,hook,step/(float)n);
                V goal=bead[0];
                for(int i=1;i<=Links;i++)
                {
                    float f=i/(float)Links;
                    goal+=new V(-.39f,-.79f,.48f)*CordLength(i);
                    if(reset)
                    {
                        bead[i]=OutsidePanel(goal,i);
                        speed[i]=new V();
                        continue;
                    }
                    V p=bead[i];
                    float carry=(.29f+.41f*f)*(1-.87f*a.tuck);
                    V drift=p.Turn(yaw)-p+translation*(1f/n);
                    before[i]=p+drift*carry;
                    V force=gravity+(goal-p)*(64+180*a.tuck);
                    bead[i]=before[i]+speed[i].Turn(yaw)*(drag*h)+force*(h*h);
                }
                for(int pass=0;pass<(reset?14:6);pass++)
                {
                    for(int j=1;j<=Links;j++)
                    {
                        int i=pass%2==0?Links+1-j:j;
                        V d=bead[i]-bead[i-1];
                        float len=d.Length;
                        if(len<.00001f)continue;
                        float w=Freedom(i),v=Freedom(i-1);
                        V split=d*((len-CordLength(i))/(len*(w+v)));
                        bead[i]-=split*w;
                        bead[i-1]+=split*v;
                    }
                    for(int i=1;i<=Links;i++)
                    {
                        V p=bead[i];
                        if(i<Links)p=Lerp(p,(bead[i-1]+bead[i+1])*.5f,.13f);
                        p.y=Math.Min(p.y,bead[i-1].y-.008f);
                        bead[i]=OutsidePanel(p,i);
                    }
                }
                if(!reset)
                for(int i=1;i<=Links;i++)
                {
                    V v=(bead[i]-before[i])*(1/h);
                    speed[i]=V.Dot(v,v)>6.25f?v.Unit*2.5f:v;
                }
            }
        }
        void Norigae(Motion a)
        {
            BeginDetail(Detail.Pendant);
            V radial=Ring(-.756f);
            V hook=a.waist+radial*.222f+Up*.029f;
            ProjectCloth(ref hook,.042f,true);
            SimulateCord(a,hook);
            for(int i=0;i<=Links;i++)Guard(bead[i],i>=9?.034f:i==0?.027f:.02f);
            Rosette(hook,radial,.024f);
            for(int i=1;i<=9;i++)
            {
                material=Fabric.Ribbon;
                Tube(bead[i-1],bead[i],.0036f,.0036f,0x952035,6);
                material=Fabric.Metal;
                float r=i==9?.022f:i%2==1?.012f:.008f;
                Oval(bead[i],r,r*1.13f,r,i%2==1?0x61c9b6:Gold,9,6);
            }
            V tangent=(bead[10]-bead[9]).Unit;
            Tube(bead[9]+tangent*.018f,bead[9]+tangent*.031f,.012f,.017f,Gold,10);
            material=Fabric.Ribbon;
            for(int i=10;i<=Links;i++)
            {
                for(int j=0;j<12;j++)
                {
                    V strand=Ring(j*Pi/6);
                    V start=bead[i-1]+strand*(.009f+.006f*(i-10));
                    V end=bead[i]+strand*(.009f+.006f*(i-9));
                    Tube(start,end,.006f,i==Links?.0035f:.006f,j%4==0?0xf55730:Red,5);
                }
            }
            EndDetail(Detail.Pendant);
        }
    }
}

