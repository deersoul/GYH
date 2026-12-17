using System;

namespace GYH
{
    public sealed partial class Guide
    {
        // Each Blender temple guide becomes three independently moving fibres.
        // Rows line up in head space so ordered edges on two adjacent planes
        // cannot swap sides anywhere along the triangles between them.
        public const int StrandCount=96, StrandRows=28;
        const int PerSide=StrandCount/2, Total=StrandCount*StrandRows, PlaitLinks=18;
        public readonly V[] LockDelta=new V[Total];
        readonly V[] source=new V[Total],lockRest=new V[Total],lockPos=new V[Total];
        readonly V[] curlRest=new V[Total],lockLag=new V[Total];
        readonly float[] liftFraction=new float[StrandRows];
        readonly V[] lockSpeed=new V[Total],lockBefore=new V[Total];
        readonly float[] halfWidth=new float[Total],strandLength=new float[Total];
        readonly int[] samples=new int[Total],rootRow=new int[StrandCount],tipRow=new int[StrandCount];
        readonly int[] ids=new int[PerSide],poolSize=new int[PerSide];
        readonly float[] gap=new float[PerSide],poolZ=new float[PerSide];
        internal long FibreContacts;
        readonly float[] lift=new float[2],liftSpeed=new float[2];
        bool bound,started;
        V previousHead, previousSide, previousUp, previousFront;
        V sideAxis;
        internal int BraidStart,BraidEnd;
        internal readonly V[] plait=new V[PlaitLinks+1];
        readonly V[] braidAcross=new V[PlaitLinks+1],braidDepth=new V[PlaitLinks+1];
        readonly V[] velocity=new V[PlaitLinks+1],prior=new V[PlaitLinks+1],goal=new V[PlaitLinks+1];

        public void ReadLockVertex(int id,float v,V p)
        {
            int i=id*StrandRows+(int)Math.Round(v*(StrandRows-1));
            if(samples[i]==1)halfWidth[i]=Math.Abs(source[i].z-p.z)*.5f;
            source[i]+=p;
            samples[i]++;
        }
        public void BindLocks()
        {
            for(int s=0;s<StrandCount;s++)
            {
                int start=s*StrandRows;
                int j=0;
                while(j<StrandRows && samples[start+j]==0)j++;
                rootRow[s]=j;
                for(;j<StrandRows && samples[start+j]==2;j++)
                {
                    int i=start+j;
                    source[i]*=.5f;
                    lockPos[i]=source[i];
                }
                tipRow[s]=j-1;
                if(j-rootRow[s]<3)throw new InvalidOperationException("Invalid Blender fibre "+s);
                for(;j<StrandRows;j++)if(samples[start+j]!=0)throw new InvalidOperationException("Broken fibre");
            }
            // Remove intersections already present in the authored resting
            // guides once. Pin the combed roots, including on subsequent resets.
            for(int side=0;side<2;side++)
            for(int row=0;row<StrandRows;row++)ResolveRow(side,row,true);
            Array.Copy(lockPos,lockRest,Total);
            for(int s=0;s<StrandCount;s++)
            for(int j=rootRow[s]+1;j<=tipRow[s];j++)
            {
                int i=s*StrandRows+j;
                strandLength[i]=(lockRest[i]-lockRest[i-1]).Length;
                if(j<tipRow[s])curlRest[i]=lockRest[i-1]+lockRest[i+1]-lockRest[i]*2;
            }
            for(int j=0;j<StrandRows;j++)liftFraction[j]=Ease((j-8)/19f);
            bound=true;
        }
        static V Limited(V v,float extent)
        {
            float d=V.Dot(v,v);
            return d>extent*extent?v*(extent/(float)Math.Sqrt(d)):v;
        }
        V Local(V v)
        {
            return new V(V.Dot(v,sideAxis),V.Dot(v,HeadUp),V.Dot(v,HeadForward));
        }
        V Oriented(V p) {return sideAxis*p.x+HeadUp*p.y+HeadForward*p.z;}

        // Moving garment silhouette in character space. Use conservative triangle
        // bounds, including the sleeves, jacket, bow, ribbons and both skirt layers.
        // The rear map constrains the braid, the upper map protects short locks.
        const int Map=48;
        const float Cell=.03f;
        readonly float[] rear=new float[Map*Map],high=new float[Map*Map];
        static float Smallest(float a,float b,float c)
        {
            float m=a<b?a:b;
            return m<c?m:c;
        }
        static float Largest(float a,float b,float c)
        {
            float m=a>b?a:b;
            return m>c?m:c;
        }
        static int CellId(float v)
        {
            int cell=(int)(v/Cell+Map*.5f);
            return cell<0?0:cell>=Map?Map-1:cell;
        }
        float heightOrigin;
        void ClothBounds(Motion a)
        {
            heightOrigin=a.neck.y-.35f;
            for(int i=0;i<rear.Length;i++) {rear[i]=2;high[i]=-2;}
            for(int i=garmentStart;i<Count;i+=3)
            {
                int type=(int)Surface[i].z;
                if(type==(int)Fabric.Neck || type==(int)Fabric.Skin || type==(int)Fabric.Nail)continue;
                V p=Points[i],q=Points[i+1],r=Points[i+2];
                float y1=Largest(p.y,q.y,r.y);
                if(y1<heightOrigin-.69f)continue;
                float y0=Smallest(p.y,q.y,r.y);
                int l=CellId(Smallest(p.x,q.x,r.x)),right=CellId(Largest(p.x,q.x,r.x));
                float z0=Smallest(p.z,q.z,r.z);
                int top=CellId(y1-heightOrigin);
                for(int y=CellId(y0-heightOrigin);y<=top;y++)
                for(int x=l;x<=right;x++)
                {
                    int k=y*Map+x;
                    if(rear[k]>z0)rear[k]=z0;
                }
                if(y1<a.neck.y-.07f)continue;
                int back=CellId(Largest(p.z,q.z,r.z));
                for(int z=CellId(z0);z<=back;z++)
                for(int x=l;x<=right;x++)
                {
                    int k=z*Map+x;
                    if(high[k]<y1)high[k]=y1;
                }
            }
        }
        float GarmentTop(V p)
        {
            int x0=CellId(p.x-.012f),x1=CellId(p.x+.012f),z1=CellId(p.z+.012f);
            float cap=-2;
            for(int z=CellId(p.z-.012f);z<=z1;z++)
            for(int x=x0;x<=x1;x++)if(cap<high[z*Map+x])cap=high[z*Map+x];
            return cap;
        }
        // A side fringe is combed from front to back. Solve the contact
        // inequalities as a least-squares projection (pool adjacent violators).
        // Subtract the cumulative widths first. Overlapping neighbours then
        // share a correction, while separated ones keep their own trajectory.
        void ResolveRow(int side,int row,bool bind)
        {
            int n=0,pools=0;
            float spacing=0;
            for(int s=side*PerSide;s<(side+1)*PerSide;s++)
            {
                if(row<rootRow[s] || row>tipRow[s])continue;
                int i=s*StrandRows+row;
                if(n>0)spacing+=halfWidth[ids[n-1]]+halfWidth[i]+.000055f;
                ids[n]=i;
                gap[n++]=spacing;
                float z=lockPos[i].z+spacing;
                int size=1;
                while(pools>0 && poolZ[pools-1]<z)
                {
                    int k=--pools;
                    z+=(poolZ[k]-z)*poolSize[k]/(size+poolSize[k]);
                    size+=poolSize[k];
                    if(!bind)FibreContacts++;
                }
                poolZ[pools]=z;
                poolSize[pools++]=size;
            }
            if(n==0)return;
            float y=lockPos[ids[0]].y;
            float ear=.015f*Ease((y+.064f)/.022f)*Ease((.026f-y)/.017f);
            float floor=ear+spacing+halfWidth[ids[n-1]];
            float cheek=.088f-.019f*Ease((-y-.012f)/.078f);
            float sign=side==0?-1:1;
            int end=n;
            for(int p=pools-1;p>=0;p--)
            {
                float z=Math.Max(floor,poolZ[p]);
                for(int k=0;k<poolSize[p];k++)
                {
                    int i=ids[--end];
                    if(!bind && row==rootRow[i/StrandRows])
                        z=lockRest[i].z+gap[end];
                    lockPos[i].z=z-gap[end];
                    floor=z;
                }
            }
            for(int k=0;k<n;k++)
            {
                int i=ids[k];
                if(!bind && row==rootRow[i/StrandRows]){lockPos[i]=lockRest[i];continue;}
                float limit=cheek-.021f*Ease((lockPos[i].z-.014f)/.068f)+halfWidth[i];
                if(sign*lockPos[i].x<limit)lockPos[i].x=sign*limit;
            }
        }
        void SimulateLocks(Motion a)
        {
            if(!bound || !Sculpted) {started=false;return;}
            if(dt==0 && started)return;
            sideAxis=V.Cross(HeadUp,HeadForward);
            bool reset=dt<0 || !started;
            int steps=drapeSteps;
            float h=reset?0:dt/steps;
            float damping=(float)Math.Exp(-16*h);
            V pull=Local(gravity)*.43f;
            V shift=Local(previousHead.Turn(-turn)+translation-a.head);
            V ex=Local(previousSide.Turn(-turn))-Right,ey=Local(previousUp.Turn(-turn))-Up;
            V ez=Local(previousFront.Turn(-turn))-North;
            if(reset)
            {
                Array.Copy(lockRest,lockPos,Total);
                Array.Clear(lockSpeed,0,Total);
                Array.Clear(lift,0,2);
                Array.Clear(liftSpeed,0,2);
                FibreContacts=0;
            }
            for(int step=0;step<steps;step++)
            {
                for(int side=0;side<2;side++)
                {
                    // Preserve shared slice heights while allowing the free ends
                    // to rise together as gravity reverses or the shoulder lifts.
                    V swing=shift+ex*(side==0?-.09f:.09f)-ey*.05f+ez*.03f;
                    float target=Math.Max(0,pull.y)*.003f;
                    liftSpeed[side]=damping*liftSpeed[side]+(target-lift[side])*310*h;
                    float inertia=reset?0:Math.Min(.005f,Math.Max(-.005f,swing.y*.12f))/steps;
                    lift[side]=Math.Max(0,Math.Min(.018f,lift[side]+liftSpeed[side]*h+inertia));
                }
                for(int s=0;s<StrandCount;s++)
                {
                    int start=s*StrandRows,side=s/PerSide;
                    float stiffness=220+13*(s%7);
                    for(int j=rootRow[s]+1;j<=tipRow[s];j++)
                    {
                        int i=start+j;
                        V rest=lockRest[i],p=lockPos[i];
                        if(step==0)
                        {
                            float u=(j-rootRow[s])/(float)(tipRow[s]-rootRow[s]);
                            V motion=shift+ex*rest.x+ey*rest.y+ez*rest.z;
                            lockLag[i]=reset?new V():Limited(motion,.064f)*((.145f+.012f*(s%3))*u/steps);
                        }
                        lockBefore[i]=p+lockLag[i];
                        lockPos[i].x=lockBefore[i].x+lockSpeed[i].x*(h*damping)+(pull.x+(rest.x-p.x)*stiffness)*(h*h);
                        lockPos[i].z=lockBefore[i].z+lockSpeed[i].z*(h*damping)+(pull.z+(rest.z-p.z)*stiffness)*(h*h);
                        lockPos[i].y=rest.y+lift[side]*liftFraction[j];
                    }
                }
                for(int pass=0;pass<3;pass++)
                {
                    for(int s=0;s<StrandCount;s++)
                    for(int j=rootRow[s]+1;j<=tipRow[s];j++)
                    {
                        int i=s*StrandRows+j;
                        // Only X and Z are independent. Avoid building Y corrections
                        // that would be discarded by the common contact plane.
                        float x=lockPos[i].x,z=lockPos[i].z;
                        float dx=x-lockPos[i-1].x,dy=lockPos[i].y-lockPos[i-1].y,dz=z-lockPos[i-1].z;
                        float len=(float)Math.Sqrt(dx*dx+dy*dy+dz*dz);
                        float scale=len>.000001f?(len-strandLength[i])/len:0;
                        dx*=scale;dz*=scale;
                        if(j>rootRow[s]+1)
                        {
                            lockPos[i-1].x+=dx*.35f;
                            lockPos[i-1].z+=dz*.35f;
                        }
                        x-=dx*.65f;z-=dz*.65f;
                        if(j<tipRow[s])
                        {
                            x+=((lockPos[i-1].x+lockPos[i+1].x-curlRest[i].x)*.5f-x)*.38f;
                            z+=((lockPos[i-1].z+lockPos[i+1].z-curlRest[i].z)*.5f-z)*.38f;
                        }
                        dx=x-lockRest[i].x;dz=z-lockRest[i].z;
                        float limit=.0017f*(j-rootRow[s]),r2=dx*dx+dz*dz;
                        if(r2>limit*limit)
                        {
                            float ratio=limit/(float)Math.Sqrt(r2);
                            dx*=ratio;dz*=ratio;
                        }
                        lockPos[i].x=lockRest[i].x+dx;
                        lockPos[i].z=lockRest[i].z+dz;
                    }
                    for(int side=0;side<2;side++)
                    for(int row=0;row<StrandRows;row++)ResolveRow(side,row,false);
                }
                for(int side=0;side<2;side++)
                {
                    float rise=0;
                    for(int s=side*PerSide;s<(side+1)*PerSide;s++)
                    for(int j=Math.Max(9,rootRow[s]+1);j<=tipRow[s];j++)
                    {
                        V world=a.head+Oriented(lockPos[s*StrandRows+j]);
                        float diff=GarmentTop(world)+.009f-world.y;
                        if(diff>0)rise=Math.Max(rise,diff/(Math.Max(.5f,HeadUp.y)*liftFraction[j]));
                    }
                    if(rise<=0)continue;
                    rise=Math.Min(rise,.036f-lift[side]);
                    lift[side]+=rise;
                    for(int s=side*PerSide;s<(side+1)*PerSide;s++)
                    for(int j=Math.Max(9,rootRow[s]+1);j<=tipRow[s];j++)
                        lockPos[s*StrandRows+j].y+=rise*liftFraction[j];
                    for(int j=9;j<StrandRows;j++)ResolveRow(side,j,false);
                }
                if(!reset)for(int s=0;s<StrandCount;s++)
                for(int j=rootRow[s]+1;j<=tipRow[s];j++)
                {
                    int i=s*StrandRows+j;
                    V v=(lockPos[i]-lockBefore[i])*(1/h);
                    v.y=0;
                    lockSpeed[i]=Limited(v,.85f);
                }
            }
            for(int i=0;i<Total;i++)LockDelta[i]=lockPos[i]-source[i];
            previousHead=a.head;previousSide=sideAxis;previousUp=HeadUp;previousFront=HeadForward;
            started=true;
        }
        V BehindCloth(V p,float radius)
        {
            float clearance=radius+.018f;
            int x0=CellId(p.x-clearance),x1=CellId(p.x+clearance);
            int top=CellId(p.y-heightOrigin+clearance);
            float limit=2;
            for(int y=CellId(p.y-heightOrigin-clearance);y<=top;y++)
            for(int x=x0;x<=x1;x++)if(limit>rear[y*Map+x])limit=rear[y*Map+x];
            p.z=Math.Min(p.z,limit-radius-.009f);
            return p;
        }
        // A folded head can lie ahead of the standing collar. Prefer sliding
        // over its top to teleporting the first link all the way behind it.
        V SlideBraid(V p,float radius)
        {
            V behind=BehindCloth(p,radius);
            if(p.z-behind.z<.006f)return behind;
            float best=p.z-behind.z;
            V result=behind;
            for(int j=1;j<=5;j++)
            {
                float lift=.012f*j;
                if(lift>=best)break;
                V q=BehindCloth(p+Up*lift,radius);
                float distance=(p-q).Length;
                if(distance<best){best=distance;result=q;}
            }
            return result;
        }

        // Final forward sweep. Keep link length independent of contact impulses.
        // If the desired direction is blocked, rotate towards the free rear side.
        static float BraidRadius(int i)
        {
            // Gradually include the larger knot before the final link.
            float f=i/(float)PlaitLinks;
            return .051f-.017f*f+.020f*Ease((f-.67f)/.33f);
        }
        void FitLength()
        {
            const float length=.034f;
            V tangent=new V(),raw=plait[0];
            for(int i=1;i<=PlaitLinks;i++)
            {
                V pin=plait[i-1],desired=plait[i]-Lerp(pin,raw,.67f);
                raw=plait[i];
                float r=BraidRadius(i);
                V dir=desired.Length<.001f?North*(-1):desired.Unit;
                // Prevent a correction at a collar edge from folding the next
                // link backwards. Blend directions, not already-stretched endpoints.
                dir.y=Math.Min(dir.y,-.06f);
                dir.z=Math.Min(dir.z,.07f);
                dir=dir.Unit;
                if(i>1)dir=Lerp(dir,tangent,.55f).Unit;
                V p=pin+dir*length;
                if(BehindCloth(p,r).z<p.z)
                {
                    float lo=0,hi=1;
                    V safe=new V(0,.08f,-.997f);
                    for(int j=0;j<6;j++)
                    {
                        float t=(lo+hi)*.5f;
                        V test=pin+Lerp(dir,safe,t).Unit*length;
                        if(BehindCloth(test,r).z<test.z)lo=t;
                        else hi=t;
                    }
                    p=pin+Lerp(dir,safe,hi).Unit*length;
                }
                plait[i]=p;
                tangent=(p-pin).Unit;
            }
        }
        void SimulateBraid(Motion a,V root)
        {
            if(dt==0)return;
            bool reset=dt<0;
            int steps=drapeSteps;
            float h=reset?0:dt/steps;
            V basePoint=reset?root:plait[0];
            float drag=(float)Math.Exp(-(9+6*a.tuck)*h);
            float yaw=-(float)Math.Atan2(Sin(turn),Cos(turn))/steps;
            float stiffness=78+220*a.tuck;
            for(int i=1;i<=PlaitLinks;i++)
            {
                float f=i/(float)PlaitLinks;
                V rest=new V(-.094f*a.reach*f*f,(-.565f+.112f*a.reach*f+.085f*a.trail*f)*f,
                    -.132f*f-.176f*a.reach*f-.18f*a.trail*f);
                V tucked=new V(-.068f*f,-.157f*f*f*f,-.594f*f-.018f*Sin(Pi*f));
                goal[i]=root+Lerp(rest,tucked,a.tuck);
                if(reset) {plait[i]=goal[i];velocity[i]=new V();}
            }
            for(int step=0;step<steps;step++)
            {
                plait[0]=Lerp(basePoint,root,(step+1f)/steps);
                for(int i=1;i<=PlaitLinks;i++)
                {
                    float f=i/(float)PlaitLinks;
                    V p=plait[i];
                    V carry=(p.Turn(yaw)-p+translation*(1f/steps))*((.13f+.23f*f)*(1-.92f*a.tuck));
                    prior[i]=p+(reset?new V():carry);
                    V force=gravity*.7f+(goal[i]-p)*stiffness;
                    plait[i]=prior[i]+velocity[i].Turn(yaw)*(drag*h)+force*(h*h);
                }
                for(int pass=0;pass<(reset?12:6);pass++)
                {
                    for(int j=1;j<=PlaitLinks;j++)
                    {
                        int i=(pass%2==0)?PlaitLinks+1-j:j;
                        V d=plait[i]-plait[i-1];
                        float length=Math.Max(.000001f,d.Length);
                        V push=d*((length-.034f)/length);
                        if(i>1)plait[i-1]+=push*.45f;
                        plait[i]-=push*(i==1?1:.55f);
                    }
                    for(int i=1;i<=PlaitLinks;i++)
                    {
                        float f=i/(float)PlaitLinks;
                        V p=plait[i];
                        if(i<PlaitLinks)p=Lerp(p,(plait[i-1]+plait[i+1])*.5f,.26f);
                        p=goal[i]+Limited(p-goal[i],(.021f+.218f*f)*(1-.63f*a.tuck));
                        // Remain behind the skull even when gravity reverses during a roll.
                        p.z=Math.Min(p.z,root.z+.004f);
                        p.y=Math.Min(p.y,plait[i-1].y-(.014f-.012f*a.tuck));
                        plait[i]=SlideBraid(p,BraidRadius(i));
                    }
                }
                FitLength();
                if(!reset)for(int i=1;i<=PlaitLinks;i++)
                    velocity[i]=Limited((plait[i]-prior[i])*(1/h),2.95f);
            }
        }
        // Transport the weave with the braid instead of flattening its three
        // locks into a plane when the spine rotates towards the rear in a roll.
        void BraidFrames()
        {
            V across=Right;
            for(int i=0;i<=PlaitLinks;i++)
            {
                V along=(plait[Math.Min(i+1,PlaitLinks)]-plait[Math.Max(0,i-1)]).Unit;
                V depth=V.Cross(along,across).Unit;
                if(depth.Length<.5f)depth=V.Cross(along,Up).Unit;
                across=V.Cross(depth,along).Unit;
                braidAcross[i]=across;
                braidDepth[i]=depth;
            }
        }
        // Clamp the rings against separating planes between pairs of woven
        // segments. Only the facing side compresses. The outer silhouette keeps
        // its volume as the three paths exchange positions around the spine.
        const int Rings=55;
        readonly V[] woven=new V[3*Rings],rim=new V[3*Rings*8];
        readonly float[] squeeze=new float[3*Rings*8];
        void Flatten(int index,V axis,float limit)
        {
            for(int k=index*8;k<index*8+8;k++)
            {
                float d=V.Dot(rim[k],axis);
                if(d>limit)squeeze[k]=Math.Min(squeeze[k],limit/d);
            }
        }
        void Weave()
        {
            for(int s=0;s<3;s++)
            {
                V axis=braidAcross[0];
                for(int j=0;j<Rings;j++)woven[s*Rings+j]=Plait(j/54f,s*2*Pi/3);
                for(int j=0;j<Rings;j++)
                {
                    int i=s*Rings+j;
                    V tangent=(woven[j==54?i:i+1]-woven[j==0?i:i-1]).Unit;
                    axis=(axis-tangent*V.Dot(axis,tangent)).Unit;
                    if(axis.Length<.5f)axis=V.Cross(tangent,Up).Unit;
                    V other=V.Cross(axis,tangent);
                    for(int k=0;k<8;k++)
                    {
                        float angle=k*Pi/4;
                        rim[i*8+k]=(axis*Cos(angle)+other*Sin(angle))*(.022f-.010f*j/54);
                        squeeze[i*8+k]=1;
                    }
                }
            }
            for(int s=0;s<2;s++)
            for(int t=s+1;t<3;t++)
            for(int i=s*Rings;i<(s+1)*Rings-1;i++)
            for(int j=t*Rings;j<(t+1)*Rings-1;j++)
            {
                V w=woven[i]-woven[j];
                if(V.Dot(w,w)>.011f)continue;
                V u=woven[i+1]-woven[i],v=woven[j+1]-woven[j];
                float a=V.Dot(u,u),b=V.Dot(u,v),c=V.Dot(v,v),d=V.Dot(u,w),e=V.Dot(v,w);
                float det=a*c-b*b;
                float x=det>1e-14f?Sat((b*e-c*d)/det):0;
                float y=Sat((b*x+e)/c);
                x=Sat((b*y-d)/a);
                V normal=v*y-u*x-w;
                float length=normal.Length;
                if(length>.045f || length<1e-6f)continue;
                normal=normal*(1/length);
                float h=length*.492f;
                float du=V.Dot(normal,u),dv=V.Dot(normal,v);
                Flatten(i,normal,h+x*du);
                Flatten(i+1,normal,h-(1-x)*du);
                Flatten(j,normal*(-1),h-y*dv);
                Flatten(j+1,normal*(-1),h+(1-y)*dv);
            }
        }

        V Plait(float f,float phase)
        {
            float u=Sat(f)*PlaitLinks;
            int i=Math.Min(PlaitLinks-1,(int)u);
            V center=Lerp(plait[i],plait[i+1],u-i);
            float angle=f*Pi*6+phase,size=.025f-.010f*f;
            V across=Lerp(braidAcross[i],braidAcross[i+1],u-i);
            V depth=Lerp(braidDepth[i],braidDepth[i+1],u-i);
            return center+across*(Sin(angle)*size)+depth*(Sin(2*angle)*size*.74f);
        }
    }
}
