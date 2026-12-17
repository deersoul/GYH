using System;

namespace GYH
{
    // Indexed strips in model space. +Z points towards the prey.
    public sealed class WhiteTiger
    {
        const int Capacity=32768;
        public readonly V[] Points=new V[Capacity], Normals=new V[Capacity], Surface=new V[Capacity];
        public readonly int[] Colors=new int[Capacity], Indices=new int[Capacity*6];
        public int Count,IndexCount;
        public V Head {get;private set;}
        const int Snow=0xfff8ee, Pearl=0xc6d8e2, Ink=0x111321, Ivory=0xffe6bb, Slate=0x8399b3;
        enum Finish { Fur, Head, Trunk, Leg, Tail, Lock, Eye, Leather, Fang, Jewel, Inside, Ear, Muzzle }
        static readonly V X=new V(1,0,0),Y=new V(0,1,0),Z=new V(0,0,1);
        const float Pi=(float)Math.PI;
        static float Sin(float a){return (float)Math.Sin(a);}
        static float Cos(float a){return (float)Math.Cos(a);}
        static float Sq(float a){return a*a;}
        static float Root(float a){return (float)Math.Sqrt(Math.Max(0,a));}
        static float Sat(float t){return Math.Max(0,Math.Min(1,t));}
        static V Mix(V a,V b,float u){return a+(b-a)*u;}
        static readonly V[][] circles=new V[65][];
        static V[] Circle(int n)
        {
            if(circles[n]==null)
            {
                var c=circles[n]=new V[n+1];
                for(int i=0;i<n;i++)c[i]=new V(Sin(2*Pi*i/n),0,Cos(2*Pi*i/n));
                c[n]=c[0];
            }
            return circles[n];
        }

        bool bind=true;
        int start;
        void Grid(){start=Count;}
        void Point(V p,float u,float v,Finish kind,int color)
        {
            if(bind)
            {
                Surface[Count]=new V(u,v,(int)kind);
                Colors[Count]=color;
            }
            Points[Count++]=p;
        }
        // Area-independent differences also smooth the seam of a closed strip.
        void End(int cols,bool loop=true)
        {
            int stride=cols+1;
            for(int k=start;k<Count;k+=stride)
            {
                int bottom=k==start?k:k-stride,top=k+stride==Count?k:k+stride;
                for(int i=0;i<=cols;i++)
                {
                    int j=k+i;
                    V h=Points[i==cols?(loop?k+1:j):j+1]-Points[i==0?(loop?k+cols-1:j):j-1];
                    V v=Points[top+i]-Points[bottom+i];
                    Normals[j]=V.Cross(h,v).Unit;
                    if(!bind || i==0 || k==start)continue;
                    Indices[IndexCount++]=j-stride-1;Indices[IndexCount++]=j-stride;Indices[IndexCount++]=j;
                    Indices[IndexCount++]=j-stride-1;Indices[IndexCount++]=j;Indices[IndexCount++]=j-1;
                }
            }
        }
        void Oval(V p,float w,float h,float d,int tone,Finish kind=Finish.Fur,int n=12,int rows=7,float tilt=0)
        {
            V[] c=Circle(n);
            Grid();
            for(int k=0;k<=rows;k++)
            {
                float v=k/(float)rows,b=(v-.5f)*3.133f,r=Cos(b);
                for(int i=0;i<=n;i++)
                {
                    float x=c[i].x*r*w;
                    Point(p+new V(x,h*Sin(b)+x*tilt,d*r*c[i].z),i/(float)n,v,kind,tone);
                }
            }
            End(n);
        }
        // Sweep a taper along a bowed centreline for whiskers, lips and curved teeth.
        void Arc(V a,V b,V tip,float radius,float end,int tone,Finish kind,int n=7,int rows=5)
        {
            V axis=Math.Abs((tip-a).Unit.y)>.83f?Z:Y;
            var c=Circle(n);
            Grid();
            for(int k=0;k<=rows;k++)
            {
                float v=k/(float)rows;
                V p=Mix(a,b,v),q=Mix(b,tip,v),t=(q-p).Unit;
                V right=V.Cross(t,axis).Unit,up=V.Cross(right,t);
                V center=Mix(p,q,v);
                float r=radius*(1-v)+end*v;
                for(int i=0;i<=n;i++)
                    Point(center+(right*c[i].x+up*c[i].z)*r,i/(float)n,v,kind,tone);
            }
            End(n);
        }
        // Curved locks with a rounded ridge. The shader breaks the tips into fibres.
        void Lock(V a,V b,V end,V span,V lift,int tone)
        {
            Grid();
            for(int j=0;j<=5;j++)
            {
                float v=j*.2f;
                V p=Mix(Mix(a,b,v),Mix(b,end,v),v);
                float r=(1-.92f*v*v)*(.86f+.23f*Sin(Pi*v));
                for(int i=-2;i<=2;i++)
                {
                    float x=i*.5f;
                    Point(p+(span*x+lift*(1-x*x))*r,(x+1)*.5f,v,Finish.Lock,tone);
                }
            }
            End(4,false);
        }

        // The bridge runs into the cheekbones. Use the same depth function to
        // lay the almond-shaped eyes and eyelids directly on this surface.
        static float Width(float y){return .552f*Root(1-Sq(y/.505f))*(1-.13f*Math.Max(0,-y));}
        static float FaceZ(float x,float y)
        {
            float z=.473f*Root(1-Sq(y/.505f))*Root(1-Sq(x/Math.Max(.001f,Width(y))));
            float bridge=Sat(1-Math.Abs(x)*5.5f)*Sat((.18f-y)*4)*Sat((y+.4f)*4);
            return z+.102f*bridge+.031f*Sat(1-6*Math.Abs(y-.14f))*Sat(1-Math.Abs(x-.23f)*3.3f);
        }
        void Skull()
        {
            Grid();
            var ring=Circle(64);
            for(int j=0;j<=36;j++)
            {
                float y=Sin((j/36f-.5f)*3.134f)*.505f;
                for(int i=0;i<=64;i++)
                {
                    float x=ring[i].x*Width(y);
                    float z=ring[i].z>=0?FaceZ(Math.Abs(x),y):ring[i].z*.47f*Root(1-Sq(y/.505f));
                    Point(new V(x,y,z),Math.Min(i,64-i)/16f,y,Finish.Head,Snow);
                }
            }
            End(64);
            Oval(new V(0,-.19f,.456f),.143f,.247f,.148f,Pearl,Finish.Fur,20,12);
            Oval(new V(0,-.289f,.401f),.291f,.131f,.22f,0x261224,Finish.Inside,22,10);
            for(int s=-1;s<=1;s+=2)
            {
                V x=X*s;
                // Rounded, dark-rimmed ears with the pale ocelli of a tiger.
                V ear=x*.426f+Y*.361f-Z*.031f;
                Oval(ear,.168f,.19f,.102f,Ink,Finish.Fur,20,12,s*.19f);
                Oval(ear+Z*.031f,.149f,.154f,.091f,0x9b747a,Finish.Ear,18,10,s*.19f);
                Oval(ear-Z*.087f+Y*.025f,.096f,.065f,.022f,Snow);
                for(int k=0;k<6;k++)
                {
                    V a=ear+Z*.126f-x*.115f+Y*(k*.021f-.1f);
                    Lock(a,a+x*.055f+Y*.06f,a+x*(.067f+.046f*Cos(4*k))+Y*(.103f+.03f*Sin(k)),x*.021f,Z*.013f,Pearl);
                }
                // Ink outline and a separate convex eyeball with a vertical pupil.
                for(int layer=0;layer<=1;layer++)
                {
                    Grid();
                    for(int j=0;j<=8;j++)for(int i=0;i<=20;i++)
                    {
                        float u=(i-10)*.1f,v=(j-4)*.25f;
                        float q=.228f+u*(layer==0?.136f:.095f);
                        float width=Root(1-u*u*.994f);
                        float y=.036f+.39f*(q-.228f)+width*v*(layer==0?.082f:.051f);
                        float z=FaceZ(q,y)+.009f+layer*.009f+.039f*(1-u*u)*(1-v*v);
                        Point(new V(q*s,y,z),u,v*width,layer==0?Finish.Inside:Finish.Eye,Ink);
                    }
                    End(20,false);
                }
                V lip=x*.126f+Z*.513f-Y*.191f;
                Oval(lip,.174f,.15f,.154f,Snow,Finish.Muzzle,24,14,s*.11f);
                Arc(x*.008f+Z*.639f-Y*.29f,x*.137f+Z*.644f-Y*.376f,x*.283f+Z*.55f-Y*.254f,
                    .014f,.009f,Ink,Finish.Inside);
                Arc(x*.188f+Z*.583f-Y*.27f,x*.204f+Z*.645f-Y*.402f,
                    x*.183f+Z*.586f-Y*.529f,.05f,.002f,Ivory,Finish.Fang,12,8);
                for(int k=0;k<3;k++)
                {
                    V tooth=x*(.033f+k*.048f)+Z*.614f-Y*.304f;
                    Arc(tooth,tooth-Y*.045f,tooth-Y*.071f-Z*.01f,.024f,.008f,Ivory,Finish.Fang);
                }
                for(int k=0;k<10;k++)
                {
                    float dx=.041f+.022f*(k%4),dy=.042f-.035f*(k/4)-dx*.22f;
                    V a=lip+x*dx+Y*dy+Z*(.154f*Root(1-Sq(dx/.174f)-Sq(dy/.15f)));
                    Oval(a,.009f,.007f,.009f,0x453c46,Finish.Inside,6,4);
                    Arc(a,a+x*.221f+Y*(.093f-.017f*k)+Z*.08f,
                        a+x*(.41f+.09f*Cos(k*2.2f))+Y*(.145f-.042f*k)-Z*(.05f+.087f*Cos(k)),.0046f,.0008f,Snow,Finish.Fang,4,6);
                }
                for(int k=0;k<4;k++)
                {
                    V a=x*(.2f+.026f*k)+Y*.142f+Z*(.453f-.016f*k);
                    Arc(a,a+x*.058f+Y*.146f,a+x*(.082f+.052f*k)+Y*(.226f-.026f*k)-Z*.14f,.005f,.0007f,Pearl,Finish.Fang,4,5);
                }
            }
            // Broad triangular nose, nostril folds, and philtrum.
            Grid();
            ring=Circle(24);
            for(int j=0;j<=12;j++)
            {
                float v=j/12f, r=Root(1-Sq(2*v-1)*.998f);
                for(int k=0;k<=24;k++)
                {
                    float x=ring[k].x*r*(.071f+.099f*v);
                    Point(new V(x,-.189f+.139f*v+.24f*Math.Abs(x),.668f+.068f*r*ring[k].z-.19f*Math.Abs(x)),k/24f,v,Finish.Leather,0x442536);
                }
            }
            End(24);
            Arc(new V(0,-.158f,.69f),new V(0,-.212f,.646f),new V(0,-.295f,.647f),.012f,.01f,Ink,Finish.Inside);
            for(int s=-1;s<=1;s+=2)
            {
                Oval(new V(.079f*s,-.101f,.701f),.034f,.015f,.014f,0x130e19,Finish.Inside,14,7,s*.46f);
                // Inlaid flame sigil on the forehead.
                for(int k=0;k<2;k++)
                {
                    Grid();
                    for(int j=0;j<=12;j++)
                    {
                        float v=j/12f,y=.139f+.223f*v-.042f*k;
                        float width=Sin(Pi*v)*(.023f-.012f*k)+.0005f;
                        float q=(.047f+.038f*k)*Sin(Pi*v)+k*.022f;
                        for(int i=-1;i<=1;i+=2)
                        {
                            float x=q+i*width;
                            Point(new V(s*x,y,FaceZ(x,y)+.012f),i,v,Finish.Jewel,0xff5c25);
                        }
                    }
                    End(1,false);
                }
            }
        }
        void Jaw()
        {
            Oval(new V(0,-.395f,.418f),.247f,.116f,.209f,Pearl,Finish.Fur,20,10);
            Oval(new V(0,-.345f,.444f),.241f,.085f,.196f,0x351522,Finish.Inside,20,8);
            Oval(new V(0,-.312f,.483f),.142f,.066f,.131f,0xbb5267,Finish.Leather,16,8);
            for(int s=-1;s<=1;s+=2)
            {
                V a=new V(s*.133f,-.34f,.569f);
                Arc(a,a+Y*.064f+Z*.023f,a+Y*.117f,.031f,.002f,Ivory,Finish.Fang);
            }
        }
        int jawStart,neckStart;
        V[] face,faceN;
        void Face(float pitch,float open)
        {
            if(bind)
            {
                Skull();jawStart=Count;
                Jaw();neckStart=Count;
                face=new V[Count];faceN=new V[Count];
                Array.Copy(Points,face,Count);Array.Copy(Normals,faceN,Count);
            }
            Count=neckStart;
            for(int k=0;k<2;k++)
            {
                float a=pitch-open*k,c=Cos(a),s=Sin(a);
                V axis=new V(0,-.26f,.173f)*k;
                V offset=Head+new V(0,axis.y*Cos(pitch)+axis.z*Sin(pitch),axis.z*Cos(pitch)-axis.y*Sin(pitch));
                for(int i=k==0?0:jawStart;i<(k==0?jawStart:neckStart);i++)
                {
                    V p=face[i]-axis,n=faceN[i];
                    Points[i]=offset+new V(p.x,p.y*c+p.z*s,p.z*c-p.y*s);
                    Normals[i]=new V(n.x,n.y*c+n.z*s,n.z*c-n.y*s);
                }
            }
        }
        void Torso(V hip,V chest)
        {
            var c=Circle(32);
            Grid();
            for(int j=0;j<=36;j++)
            {
                float u=j/36f;
                V p=Mix(hip,chest,Sat((u-.22f)*1.9f));
                p.z=hip.z-.602f+u*(chest.z-hip.z+1.22f);
                float end=Root(1-Sq(Math.Max(0,Math.Max((.22f-u)/.22f,(u-.78f)/.22f)))*.999f);
                float bulge=.82f+.18f*Cos(4*Pi*(u-.22f));
                float w=(.224f+.336f*bulge+.068f*u)*end,h=(.232f+.285f*bulge+.143f*u)*end;
                for(int i=0;i<=32;i++)
                {
                    float shoulder=1+.202f*Sat(1-Math.Abs(u-.745f)*5)*Sat(1-Math.Abs(c[i].z-.1f)*2);
                    Point(p+new V(c[i].x*w*shoulder,c[i].z*h,0),i/32f,u,Finish.Trunk,Snow);
                }
            }
            End(32);
        }
        void Leg(V joint,int side,bool front,float phase,float step,float air,float crouch)
        {
            V x=X*side;
            float dir=front?1:-1;
            float stride=step*.395f*Sin(phase)+dir*(air*.65f+crouch*.19f);
            float lift=.212f*step*Math.Max(0,Cos(phase))+air*(front?.26f:.16f);
            V paw=x*(.429f+crouch*.164f)+Y*(.141f+lift)+Z*(dir*.76f+stride);
            V elbow=Mix(joint,paw,.48f)+x*.067f-Z*(dir*(.24f+.18f*crouch));
            V ankle=paw+Y*(front?.205f:.252f)-Z*(front?.108f:.273f);
            V upper=joint+Y*(front?.37f:.409f);
            // Angle the shin rings across the bone. A forward tilt on the
            // swept-back hind leg flattened its silhouette during a crouch.
            V shin=(ankle-elbow).Unit;
            float lean=shin.z*(front?.075f:.129f);
            V knee=Mix(elbow,ankle,.12f),hock=Mix(ankle,elbow,.11f);
            var ring=Circle(18);
            Grid();
            for(int k=0;k<=20;k++)
            {
                float u=k/20f;
                V p;
                float w;
                if(k<=10)
                {
                    float t=k*.1f;
                    p=Mix(Mix(upper,joint+Z*.091f,t),Mix(joint+Z*.091f,knee,t),t);
                    w=(front?.296f:.319f)*Root(1-.995f*Sq(t*1.64f-1));
                }
                else if(k<=16)
                {
                    float t=(k-10)/6f;
                    p=Mix(knee,hock,t)+Y*(.026f*Sin(t*Pi));
                    w=.222f-.094f*t+.009f*Cos(t*Pi);
                }
                else
                {
                    float t=(k-16)*.25f;
                    p=Mix(Mix(hock,ankle,t),Mix(ankle,paw,t),t);
                    w=.119f+.061f*t*t;
                }
                float tilt=lean*Sat((k-6)*.2f)*Sat((19-k)*.25f);
                for(int i=0;i<=18;i++)
                {
                    V n=ring[i];
                    Point(p+new V(n.x*w,n.z*tilt,n.z*w*(1.34f-.32f*u)),i/18f,u,Finish.Leg,Pearl);
                }
            }
            End(18);
            Oval(paw,.229f,.15f,.242f,Pearl,Finish.Fur,16,8);
            for(int j=0;j<4;j++)
            {
                float d=j-1.5f;
                V toe=paw+new V(.108f*d,-.041f,.199f-.044f*Math.Abs(d));
                Oval(toe,.073f,.097f,.138f,Snow,Finish.Fur,10,6);
                V a=toe+Z*.092f;
                Arc(a,a+Z*.087f+Y*.008f,a+Z*(.115f+.057f*air)-Y*.09f,.032f,.001f,0x99877b,Finish.Fang,6,4);
            }
        }
        void Tail(V hip,float t,float jump)
        {
            var ring=Circle(12);
            Grid();
            V up=Y;
            V p=hip+new V(0,.159f,-.423f);
            for(int k=0;k<=38;k++)
            {
                float u=k/38f;
                V dir=new V(.52f*Sin(t*2.26f-4*u)+.32f,
                    -.56f+1.98f*u*u+.49f*Sin(t*2.67f-3*u)-jump*.46f,-1+1.46f*u*u).Unit;
                V right=V.Cross(dir,up).Unit;
                up=V.Cross(right,dir);
                if(k>0)p+=dir*.058f;
                float r=(.128f-.052f*u)*(1-.97f*Sat((u-.944f)*18));
                for(int j=0;j<=12;j++)Point(p+(right*ring[j].x+up*ring[j].z)*r,j/12f,u,Finish.Tail,Pearl);
            }
            End(12);
        }
        void Mane(V chest,float t,float jump)
        {
            for(int row=0;row<4;row++)
            {
                for(int i=0;i<32;i++)
                {
                    float a=(i+row*.47f)*Pi/16;
                    V n=new V(Sin(a),Cos(a),0),across=new V(Cos(a),-Sin(a),0);
                    float seed=i*2.4f+row*1.73f,flutter=Sin(t*4.3f+seed)*.038f;
                    float lower=Sat(.36f-n.y),side=1-Math.Abs(n.y);
                    V root=Mix(Head,chest,row*.295f)+n*(.397f+row*.047f)+Z*(.193f-.029f*row);
                    float span=.168f+.093f*side+.068f*Cos(seed);
                    V tip=root+n*span-Z*(.329f+.089f*row+.208f*jump+.121f*Cos(seed))
                        +across*(.052f*Sin(seed))-Y*(.14f+.168f*side+flutter-.095f*lower-.088f*jump);
                    V crest=Mix(root,tip,.53f)+n*(.124f+.044f*Sin(seed))+Z*.072f;
                    Lock(root,crest,tip,across*(.093f+.021f*row),n*.038f,
                        (i+3*row)%9==3?Slate:row==0?Snow:Pearl);
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                V x=X*s;
                for(int j=0;j<14;j++)
                {
                    float u=j/13f;
                    V a=Head+x*(.357f-.151f*u)+Y*(.16f-.468f*u)+Z*(.225f+.093f*u);
                    V b=a+x*(.183f+.044f*Sin(3*j))+Z*.038f-Y*(.025f+.094f*u);
                    V tip=a+x*(.302f+.085f*Sin(u*Pi)+.054f*Cos(j*4))-Z*(.141f+.147f*jump)
                        -Y*(.102f+.303f*u+.028f*Sin(t*4+j*.6f));
                    Lock(a,b,tip,Y*.065f+Z*.026f,Z*.029f,j==3 || j==7?0x344361:Snow);
                }
            }
        }

        public void Pose(Encounter f)
        {
            Count=0;
            float t=f.Time,phase=f.TigerGait;
            float stride=f.State==ActionState.Pursuit || f.State==ActionState.Mimic?1:0;
            float crouch=f.State==ActionState.Warning?Sat((Encounter.WarningTime-f.Remaining)*3)*Sat((f.Remaining-.21f)*5):
                f.State==ActionState.Impact?f.Remaining/.29f:0;
            float jump=f.TigerLeap;
            float breath=.036f*Sin(t*3.7f)+stride*.044f*Sin(2*phase);
            V chest=new V(0,1.11f+breath-.31f*crouch,.53f+.073f*jump);
            V hip=new V(.041f*Sin(phase),1.04f-breath*.5f-.15f*crouch,-.67f-.08f*jump);
            float call=f.State==ActionState.Mimic?Sin(Pi*Sat(f.Remaining/Encounter.MimicDuration)):0;
            Head=chest+new V(.042f*Sin(phase)*stride,.209f+.147f*call-.109f*crouch,.702f+.085f*jump);
            float pitch=.085f+.177f*call-.142f*jump-.087f*crouch;
            Face(pitch,.035f+.19f*call+.294f*jump+(f.Enraged?.084f:0)+.017f*Sin(5*t));
            Torso(hip,chest);
            Tail(hip,t,jump);
            for(int s=-1;s<=1;s+=2)
            {
                Leg(chest+X*(s*.387f),s,true,phase+(s==1?0:Pi),stride,jump,crouch);
                Leg(hip+X*(s*.351f),s,false,phase+(s==1?Pi:0),stride,jump,crouch);
            }
            Mane(chest,t,jump);
            bind=false;
        }
    }
}
