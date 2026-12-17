using System;

namespace GYH
{
    public sealed partial class Guide
    {
        static float Square(float v){return v*v;}
        static float Bell(float x,float y) { return (float)Math.Exp(-x*x-y*y); }

        // Horizontal sections from the point of the chin to the crown.
        // The back of the mandible rises towards the ear while the chin projects.
        // Values are half width, front depth and back depth, in millimetres.
        static readonly V[] sections={
            new V(1,66,65),new V(34,84,11),new V(51,87,-19),
            new V(61,89,-50),new V(70,90,-83),new V(77,91,-105),
            new V(82,92,-113),new V(85,92,-118),new V(86,91,-121),
            new V(87,94,-123),new V(88,94,-123),new V(88,92,-121),
            new V(86,88,-117),new V(83,82,-111),new V(76,72,-103),
            new V(66,59,-94),new V(54,46,-80),new V(40,30,-61),
            new V(16,5,-36)
        };
        static V SectionProfile(float y)
        {
            float u=(y+.116f)/.014f;
            int i=Math.Min(sections.Length-2,Math.Max(0,(int)u));
            float t=Sat(u-i);
            V a=sections[Math.Max(0,i-1)],b=sections[i],c=sections[i+1],d=sections[Math.Min(sections.Length-1,i+2)];
            return (b+(c-a)*(.5f*t)+(a*2-b*5+c*4-d)*(.5f*t*t)+(b*3-a-c*3+d)*(.5f*t*t*t))*.001f;
        }
        public bool Sculpted { get; set; }
        public V HeadForward { get; private set; }
        public V HeadUp { get; private set; }
        int sculptEnd;
        bool webtoon;
        public bool Webtoon
        {
            get { return webtoon; }
            set
            {
                if(webtoon==value) return;
                webtoon=value;
                facePoints=null; // Shape, normals and UVs must switch together.
            }
        }
        V Skull(float angle,float y)
        {
            V section=SectionProfile(y);
            if(y<-.102f)
            {
                float rounded=(float)Math.Sqrt(Sat((y+.116f)/.014f));
                section.x=.001f+.033f*rounded;
                section.y=.066f+.018f*rounded;
            }
            if(webtoon) section.x*=1-.118f*Bell(0,(y+.079f)/.044f);
            float x=section.x*Sin(angle),front=Cos(angle);
            float middle=(section.y+section.z)*.5f;
            float z=middle+front*(section.y-section.z)*.5f;
            if(front>0)
            {
                float ax=Math.Abs(x);
                // Rounded malar eminence, orbital rim and a recessed socket.
                float lid=(y-.002f*(ax-.033f)/.016f);
                z+=front*(.0095f*Bell((ax-.045f)/.031f,(y+.024f)/.029f)
                    -.0058f*Bell((ax-.032f)/.024f,lid/.014f)
                    +.0035f*Bell((ax-.032f)/.013f,lid/.008f)
                    +.0031f*Bell((ax-.032f)/.029f,(y-.017f)/.012f)
                    -.002f*Bell((ax-.065f)/.017f,(y-.009f)/.028f)
                    +.0108f*Bell(x/.011f,(y+.023f)/.032f)
                    +.0126f*Bell(x/.011f,(y+.041f)/.010f)
                    +.0061f*Bell((ax-.012f)/.007f,(y+.046f)/.007f)
                    -.0024f*Bell((ax-.010f)/.004f,(y+.051f)/.003f)
                    +.0017f*Bell((ax-.004f)/.003f,(y+.059f)/.008f)
                    +.0048f*Bell(x/.022f,(y+.071f)/.006f)
                    +.0043f*Bell(x/.019f,(y+.081f)/.0058f)
                    -.0028f*Bell(x/.018f,(y+.089f)/.005f)
                    +.0038f*Bell(x/.028f,(y+.100f)/.011f));
                if(webtoon)
                {
                    // Softer bridge, small nose tip, wider orbital arc and a tapered chin.
                    z+=front*(.0026f*Bell((ax-.036f)/.020f,lid/.011f)
                        -.0045f*Bell(x/.016f,(y+.030f)/.026f)
                        -.0028f*Bell(x/.017f,(y+.045f)/.008f)
                        -.0025f*Bell(x/.021f,(y+.079f)/.008f)
                        -.0032f*Bell(x/.026f,(y+.098f)/.014f));
                }
            }
            // Turn the underside of the jaw up just before the ear.
            float jaw=Ease((-y-.032f)/.046f)*Ease((.026f-z)/.081f);
            float contour=webtoon?.008f*jaw-.005f*Bell((z+.004f)/.027f,(y+.072f)/.022f):.012f*jaw;
            return new V(x,y+contour,z);
        }
        static V Crown(float theta,float f)
        {
            float edge=.765f+.88f*(1-Cos(theta))+.063f*(float)Math.Exp(-Square(theta/.177f));
            float a=f*edge;
            float sweep=.088f*Sin(f*Pi)*Sin(theta);
            float h=1+.018f*Sin(24*theta+f*3)+.012f*Cos(15*theta-f*4);
            return new V(.109f*Sin(a)*Sin(theta+sweep)*h,
                .004f+.14f*Cos(a)*h,.137f*Sin(a)*Cos(theta+sweep)*h-.023f);
        }

        V[] facePoints,faceNormals,faceUV;
        V[] focusShape,smileShape,painShape;
        int facialVertices;
        public float Focus {get;private set;}
        public float Smile {get;private set;}
        public float Wince {get;private set;}
        public float Blink {get;private set;}
        public float Gaze {get;private set;}
        void Expression(Motion a,Encounter fight)
        {
            float t=a.time;
            bool won=fight!=null && fight.State==ActionState.Cleared;
            float tension=fight!=null && fight.State==ActionState.Warning?.41f:0;
            Focus=won?0:Sat(.68f*a.stance+.28f*a.reach+.28f*a.draw+tension+.19f*a.run);
            Wince=Sat(a.impact+.22f*a.tuck);
            Smile=won?.92f:(.35f+.23f*Sin(1.68f*t)+.13f*Sin(.87f*t))*(1-Focus)*(1-Wince);
            float local=t%10.81f;
            Blink=Math.Max(Pulse(local-2.34f,.068f,.095f,.205f),Pulse(local-6.12f,.074f,.092f,.231f));
            Blink=Math.Max(Blink,Pulse(local-8.65f,.057f,.088f,.202f));
            Blink=Sat(Blink+.85f*Wince);
            Gaze=(.011f*Pulse(local-.51f,.09f,.74f,1.14f)-.015f*Pulse(local-3.47f,.14f,.83f,1.05f)
                +.006f*Sin(1.28f*t))*(1-Focus)-.01f*a.twist;
        }
        void CacheExpressionShapes()
        {
            focusShape=new V[facialVertices];smileShape=new V[facialVertices];painShape=new V[facialVertices];
            for(int i=0;i<facialVertices;i++)
            {
                V p=facePoints[i];
                if(p.z<.04f) continue;
                float x=Math.Abs(p.x),y=p.y,sgn=Math.Sign(p.x);
                float brow=Bell((x-.025f)/.024f,(y-.018f)/.013f);
                float cheek=Bell((x-.042f)/.025f,(y+.035f)/.021f);
                float lip=Bell((x-.023f)/.015f,(y+.073f)/.013f);
                float jaw=Bell(x/.046f,(y+.105f)/.02f);
                focusShape[i]=new V(-sgn*.0012f*brow,-.0029f*brow-.0014f*lip,.0015f*brow-.001f*lip);
                smileShape[i]=new V(sgn*.0022f*lip,.0058f*lip+.0026f*cheek+.001f*brow,.002f*cheek-.0018f*lip);
                painShape[i]=new V(-sgn*.002f*brow,.005f*brow-.004f*jaw-.003f*lip+.004f*cheek,-.002f*jaw);
            }
        }
        int[] faceColors;
        void Sculpt()
        {
            int start=Count;
            for(int j=0;j<=128;j++)
            for(int i=0;i<=55;i++)
            {
                // Concentrate samples on lips, nose and eyelids.
                float y=i<6?-.116f+.014f*Square(i/6f):
                    i<=39?-.102f+.131f*(i-6)/33:.029f+.103f*(i-39)/16;
                float angle=(j-64)*Pi/64;
                grid[i*Pitch+j]=Skull(angle-.39f*Sin(angle),y);
            }
            SurfaceGrid(128,55,Skin,Fabric.Portrait,1,true,true);
            facialVertices=Count-start;
            for(int j=0;j<=96;j++)
            for(int i=0;i<=18;i++)
                grid[i*Pitch+j]=Crown((j-48)*Pi/48,i/18f);
            SurfaceGrid(96,18,Hair,Fabric.Locks,4);
            for(int s=-1;s<=1;s+=2)
            {
                // Recessed ear bowl, folded rim and a soft lobe.
                for(int j=0;j<=32;j++)
                for(int k=0;k<=8;k++)
                {
                    float phi=j*Pi/16,r=k/8f,h=Cos(phi)*r;
                    float rim=.0085f*Bell((r-.79f)/.16f,0)+.004f*Bell((r-.44f)/.14f,h);
                    grid[k*Pitch+j]=new V(s*(.088f+rim-.003f*h-.009f*Ease((r-.88f)/.12f)
                        -(webtoon?.024f*Ease((r-.78f)/.22f)*Ease((.3f-h)/1.15f):0)),
                        -.017f+.033f*h,-.012f+.018f*Sin(phi)*r*(1+.24f*h)-.005f*h);
                }
                SurfaceGrid(32,8,0xe8ad8f,Fabric.Ear);
                // Swept side locks converge behind the ear, with free wisps at the temples.
                for(int k=0;k<=16;k++)
                for(int j=0;j<=52;j++)
                {
                    float u=k/16f,f=j/52f;
                    V at=Fringe(s,u,f);
                    grid[j*Pitch+k]=at;
                }
                SurfaceGrid(16,52,Hair,Fabric.Locks,1,false);
                // Narrow overlapping locks soften the part and break up the hairline.
                for(int k=0;k<16;k++)
                {
                    for(int j=0;j<=19;j++)
                    {
                        float f=j/19f, u=(k+.54f)/16.8f+.029f*Sin(8*f+k*2);
                        float width=(.006f+.009f*Square(Sin(k*11)))*Sin(Pi*f)+.001f;
                        V lift=(North*Cos(f*1.72f)+Right*(s*Sin(f*1.72f)))*(.001f+.0016f*Sin(Pi*f));
                        grid[j*Pitch]=Fringe(s,u-width,f)+lift;
                        grid[j*Pitch+1]=Fringe(s,u+width,f)+lift;
                    }
                    SurfaceGrid(1,19,k%4==1?0x372b30:0x1e1824,Fabric.Filament,1,false);
                }
            }
            material=Fabric.Hair;
            Oval(new V(0,-.021f,-.118f),.074f,.067f,.064f,Hair,20,12);
            sculptEnd=Count-start;
            V pin=new V(0,-.015f,-.175f);
            material=Fabric.Metal;
            Tube(pin-Right*.117f-Up*.018f,pin+Right*.122f+Up*.022f,.003f,.005f,Gold);
            for(int j=0;j<3;j++)
            {
                V center=pin+Right*(j*.043f-.065f)+Up*(j==1?.021f:0)-North*.009f;
                for(int k=0;k<5;k++)
                {
                    V flower=center+new V(Sin(k*1.257f),Cos(k*1.257f),0)*(j==1?.017f:.012f);
                    Oval(flower,.01f,.011f,.006f,j==1?0xffccb1:0xd73839,7,4);
                }
                Oval(center-North*.009f,.007f,.007f,.007f,Gold);
            }
            int n=Count-start;
            facePoints=new V[n];faceNormals=new V[n];faceUV=new V[n];faceColors=new int[n];
            Array.Copy(Points,start,facePoints,0,n);
            Array.Copy(Surface,start,faceUV,0,n);
            Array.Copy(Colors,start,faceColors,0,n);
            if(Smooth.Length<Count) Array.Resize(ref Smooth,Count);
            Array.Copy(Smooth,start,faceNormals,0,n);
            CacheExpressionShapes();
            Count=start;
        }
        static V Fringe(int s,float u,float f)
        {
            float wave=Sin(f*Pi);
            // Comb around the oval of the skull, converging behind the ears.
            float angle=.103f+u*.95f;
            V path=Bezier(new V(-.001f*s,Cos(angle),Sin(angle)),
                new V(s*(1.57f+.24f*u),.43f-.68f*u,-.42f+.99f*u),
                new V(.54f*s,-.21f-.34f*u,-.87f),f).Unit;
            float puff=1.015f+(.045f+.009f*Sin(14*u+f*4))*wave-.096f*Ease((f-.72f)/.28f);
            float fringe=.005f*u*u*Sin(f*Pi*4)*Ease(f*11)-.009f*Square(u)*Sin(3*Pi*f)
                +.009f*Ease(u)*Sin(Pi*Sat(f*3))+.002f*Sin(19*f+s)*u
                +.0024f*s*Sin(6*Pi*f)*u;
            return new V(.111f*path.x*puff-.006f*Square(1-f),.004f+.145f*path.y*puff+fringe,
                .14f*path.z*puff-.023f);
        }
        void Wisps(Motion a,float tilt,float yaw)
        {
            for(int s=-1;s<=1;s+=2)
            for(int lockId=0;lockId<9;lockId++)
            {
                float r=lockId*.125f;
                V root=Fringe(s,.837f+.153f*r,.206f+.086f*r);
                for(int j=0;j<=16;j++)
                {
                    float f=j/16f;
                    float swing=.004f*Sin(a.time*2.45f+s+1.7f*r-2*f)+.011f*a.turn;
                    float cluster=.012f*Sin(lockId*1.33f);
                    V p=Bezier(root,new V(s*(.080f+.010f*r),-.003f,.068f-.024f*r+cluster),
                        new V(s*(.094f+.006f*r)+swing,-.032f-.016f*r+cluster,.007f-.016f*r-.01f*a.trail+cluster),f);
                    p.x+=s*.005f*Sin(6*f+r*2.3f)*f;
                    p.z+=.012f*Sin(3.9f*f+r)*f;
                    float w=(.0012f+.003f*Square(Sin(2.1f*lockId)))*(1-f*f*.99f);
                    if(webtoon && lockId<5)
                    {
                        // A tapered side lock sits in front of the ear and follows the head in a turn.
                        V tip=new V(s*(.076f+.014f*r)+swing,-.081f+.033f*r+cluster,.026f+cluster-.006f*a.trail);
                        p=Bezier(root,new V(s*.092f,.009f,.057f+.012f*r),tip,f);
                        p.x+=s*.006f*Sin(7*f+2*r)*f;
                        w*=1.85f;
                    }
                    V edge=(Right+North*(s*.48f))*w;
                    grid[j*Pitch]=a.head+Bend(p-edge,tilt).Turn(yaw);
                    grid[j*Pitch+1]=a.head+Bend(p+edge,tilt).Turn(yaw);
                }
                SurfaceGrid(1,16,Hair,Fabric.Filament,1,false);
            }
        }
        void Head(Motion a)
        {
            ClothBounds(a);
            if(facePoints==null) Sculpt();
            int start=Count;
            // The Blender head is rendered separately. Only copy its hairpin
            // and flowers from the legacy head when that renderer is active.
            int skip=Sculpted?sculptEnd:0;
            int visible=facePoints.Length-skip;
            Count+=visible;
            Array.Copy(faceUV,skip,Surface,start,visible);
            Array.Copy(faceColors,skip,Colors,start,visible);
            float tilt=.028f*Sin(a.time*1.28f)+.083f*a.reach+.56f*a.tuck-.11f*a.impact+.015f*Blink;
            float yaw=.16f*a.twist+.073f*Sin(a.time*1.64f)*(1-a.stance);
            float c=Cos(tilt),sn=Sin(tilt),cy=Cos(yaw),sy=Sin(yaw);
            HeadForward=TransformVector(North,c,sn,cy,sy,1,0);
            HeadUp=TransformVector(Up,c,sn,cy,sy,1,0);
            for(int i=start;i<Count;i++)
            {
                int j=skip+i-start;
                V local=facePoints[j];
                if(j<facialVertices && local.z>.04f)
                    local+=focusShape[j]*Focus+smileShape[j]*Smile+painShape[j]*Wince;
                Points[i]=a.head+TransformVector(local,c,sn,cy,sy,1,0);
                Smooth[i]=TransformVector(faceNormals[j],c,sn,cy,sy,1,0);
            }
            if(!Sculpted)Wisps(a,tilt,yaw);
            long begin=System.Diagnostics.Stopwatch.GetTimestamp();
            SimulateLocks(a);
            EarDrops(a,tilt,yaw);
            V braid=a.head+Bend(new V(0,-.058f,-.145f),tilt).Turn(yaw);
            Braid(a,braid);
            HairTicks=System.Diagnostics.Stopwatch.GetTimestamp()-begin;
        }
        void Braid(Motion a,V root)
        {
            SimulateBraid(a,root);
            BraidFrames();
            Weave();
            BraidStart=Count;
            for(int strand=0;strand<3;strand++)
            {
                for(int j=0;j<Rings;j++)
                for(int k=0;k<=8;k++)
                {
                    int i=strand*Rings+j,index=i*8+k%8;
                    grid[j*Pitch+k]=woven[i]+rim[index]*squeeze[index];
                }
                SurfaceGrid(8,54,Hair,Fabric.Locks);
            }
            V tail=Plait(1,0);
            material=Fabric.Hair;
            V tip=BehindCloth(tail-Up*.109f-North*(.088f+.044f*a.tuck),.027f);
            V endDir=(plait[PlaitLinks]-plait[PlaitLinks-1]).Unit;
            // The exit ring stays perpendicular to the last braid link, even
            // when the free tail trails sideways during a reversal.
            V exit=tail+endDir*.017f;
            tip+=endDir*Math.Max(0,.029f-V.Dot(tip-exit,endDir));
            for(int k=0;k<=10;k++)
            {
                float angle=2*Pi*k/10;
                V r=braidAcross[PlaitLinks]*Cos(angle)+braidDepth[PlaitLinks]*Sin(angle);
                grid[k]=exit+r*.018f;
                grid[Pitch+k]=tip+r*.004f;
            }
            SurfaceGrid(10,1,Hair,Fabric.Locks);
            BraidEnd=Count;
            BeginDetail(Detail.Braid);
            material=Fabric.Ribbon;
            Oval(tail,.029f,.019f,.029f,Red);
            Rosette(tail-North*.027f,North*(-1),.014f);
            EndDetail(Detail.Braid);
            tail-=North*.029f;
            Streamer(tail,new V(-.339f,-.139f+.329f*a.reach,-.241f-.18f*a.trail)*(1-.56f*a.tuck),.022f,a.time,Fabric.Crimson,Red,1,a);
            Streamer(tail,new V(-.189f,-.261f,-.213f-.21f*a.trail)*(1-.56f*a.tuck),.016f,a.time+.37f,Fabric.Crimson,Red,1,a);
        }
    }
}
