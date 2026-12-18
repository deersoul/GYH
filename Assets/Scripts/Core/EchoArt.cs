namespace GYH
{
    // The fish pendant hangs below a bronze wind bell. The three masks share one mesh.
    public sealed class EchoArt:Shapes
    {
        public enum Part { Chime, Face, Mantle, Ripple }
        public EchoArt(Part part)
        {
            if(part==Part.Chime)Bell();
            else if(part==Part.Face)Mask();
            else if(part==Part.Mantle)Cloak();
            else
            {
                material=Fabric.Flame;
                for(int j=0;j<40;j++)Tube(Ring(j*Pi/20),Ring((j+1)*Pi/20),.016f,.016f,0x4bcbb6,5);
            }
        }
        void Bell()
        {
            material=Fabric.Metal;
            Tube(Up*.23f,Up*1.44f,.016f,.016f,0xc78845);
            Oval(Up*.163f,.178f,.174f,.178f,0x719977,22,9);
            Tube(Up*(-.031f),Up*.205f,.223f,.166f,0x4b8980,26);
            Tube(Up*(-.128f),Up*(-.031f),.277f,.225f,0x70a491,26);
            for(int s=-1;s<=1;s+=2)
                Tube(Up*(s*.12f),Up*(s*.12f+.025f),s<0?.282f:.198f,s<0?.276f:.193f,0xfed579,28);
            for(int i=0;i<16;i++)
            {
                V a=Ring(i*Pi/8)*.213f;
                Oval(a+Up*.039f,.021f,.029f,.021f,0xebae55);
            }
            Tube(Up*(-.53f),Up*(-.123f),.009f,.014f,0x982b26);
            Oval(Up*(-.214f),.052f,.086f,.051f,0xe89038);
            material=Fabric.Light;
            V p=Up*(-.56f);
            Oval(p,.177f,.073f,.026f,0x42c6b1,16,6);
            Tri(p-Right*.125f,p-Right*.27f+Up*.095f,p-Right*.27f-Up*.09f,0x36caa6);
            Oval(p+Right*.112f+North*.025f,.013f,.014f,.009f,0x151732);
        }
        // Material ids are local to EchoVeil. The chime and ripples still use the field shader.
        const Fabric Porcelain=(Fabric)1,Silk=(Fabric)2,Hair=(Fabric)3,Gold=(Fabric)4,Light=(Fabric)5,Veil=(Fabric)6;
        const int ink=0x161527,brass=0xe5b563,ruby=0xb22239;
        V Face(float x,float y)
        {
            float w=.238f*(1+.14f*y)* (float)System.Math.Sqrt(1-.97f*y*y);
            float nose=.047f*(float)System.Math.Exp(-x*x*53-(y+.21f)*(y+.21f)*13);
            return new V(w*x,.322f*y,.093f+.176f*(float)System.Math.Sqrt(1-.92f*x*x)*(1-y*y*.62f)+nose);
        }
        void Mask()
        {
            material=Hair;
            Oval(new V(0,.044f,-.062f),.286f,.344f,.275f,ink,32,16);
            Oval(new V(.018f,.22f,-.258f),.204f,.19f,.187f,0x262139,20,10);
            for(int j=0;j<32;j++)
            for(int i=0;i<36;i++)
            {
                float x=i/18f-1,u=(i+1)/18f-1,y=j/16f-1,v=(j+1)/16f-1;
                Patch(Face(x,y),Face(u,y),Face(u,v),Face(x,v),0xffffff,Porcelain,x,y,u,v);
            }
            for(int s=-1;s<=1;s+=2)
            {
                // Parted hair, fine loose locks and long ear pendants.
                for(int k=0;k<14;k++)
                for(int j=0;j<22;j++)
                {
                    float a=j/22f,b=(j+1)/22f;
                    int color=k%3==1?0x30283b:ink;
                    Patch(Lock(a,s,k,-1),Lock(a,s,k,1),Lock(b,s,k,1),Lock(b,s,k,-1),color,Hair,0,a,1,b);
                }
                material=Gold;
                V p=new V(.264f*s,-.065f,.095f);
                Oval(p,.025f,.025f,.02f,brass);
                for(int k=0;k<2;k++)
                {
                    V q=p+new V(.024f*s*k,-.23f+.085f*k,.028f);
                    Tube(p,q,.004f,.003f,brass,5);
                    Oval(q,.016f,.021f,.016f,brass);
                    material=Light;
                    Oval(q-Up*.046f,.012f,.032f,.012f,0x90eadb);
                    material=Gold;
                }
            }
            V bloom=new V(.242f,.202f,.117f);
            Tube(bloom-Right*.15f-North*.18f,bloom+Right*.21f+Up*.082f,.013f,.006f,brass);
            for(int i=0;i<3;i++)
            {
                V p=bloom+new V(.079f*i-.026f*i*i,.071f*i-.082f*(i%2),.025f*i);
                float r=.047f-.011f*i;
                material=Fabric.Plain;
                for(int j=0;j<5;j++)
                    Oval(p+new V(Sin(j*1.257f)*r,Cos(j*1.257f)*r,.002f*j),r*.76f,r*.76f,.023f,j%2==0?0xb92737:0xdf4847);
                material=Gold;
                Oval(p+North*.031f,r*.5f,r*.5f,.02f,0xffdf85);
            }
        }
        V Lock(float t,int s,int k,int edge)
        {
            float u=System.Math.Min(1,t*1.78f),a=u*1.57f;
            float w=(k<10?.049f:.009f)*edge*(1-t*t);
            float x=-.006f+(.227f+.006f*k)*Sin(a)+.03f*Sin(t*9+k*.5f)*t+w*Sin(a);
            float y=.294f+.006f*k-.066f*u-(.86f+.014f*k+.13f*Sin(k))*t*t+w*Cos(a);
            float z=.225f-.009f*k-.12f*u*u+.045f*Sin(7*t+k)*t+.021f*edge;
            return new V(x*s,y,z);
        }
        V Robe(float a,float h)
        {
            float f=h*h,w=.247f+.54f*f+.04f*h;
            float pleat=1+(.032f+.034f*h)*Sin(18*a+.46f*Sin(5*h)+.48f*Sin(9*a));
            return new V(Sin(a)*w*pleat,1.47f-1.32f*h+f*f*(.075f*Sin(9*a)+.066f*Sin(17*a)),Cos(a)*w*pleat*.81f-.25f*f);
        }
        V Sleeve(int s,float t,float a)
        {
            float r=.138f+.065f*t+.32f*t*t;
            float fold=1+.064f*Sin(7*a+t*3);
            return new V(s*(.222f+.832f*t+.055f*Sin(a)*t),1.698f-.46f*t+.069f*Sin(t*4.4f)+r*Cos(a)*fold,
                         .018f+.17f*t+(.152f+.087f*t)*Sin(a)*fold);
        }
        void Arm(int s)
        {
            const int n=36;
            for(int i=0;i<n;i++)
            for(int j=0;j<15;j++)
            {
                float a=i*2*Pi/n,b=(i+1)*2*Pi/n,t=j/15f,u=(j+1)/15f;
                Patch(Sleeve(s,t,a),Sleeve(s,t,b),Sleeve(s,u,b),Sleeve(s,u,a),
                    j==14?0xd7ede7:0x274765,Silk,i/(float)n,t,(i+1)/(float)n,u);
                if(j==14)Tri(Sleeve(s,1,a),Sleeve(s,1,b),new V(.96f*s,1.18f,.18f),0x101222);
            }
            material=Fabric.Plain;
            V wrist=new V(s*1.118f,1.478f,.256f);
            Tube(wrist+new V(-s*.129f,.01f,-.036f),wrist,.069f,.044f,0xa3bec9);
            Oval(wrist+new V(.052f*s,-.023f,.021f),.086f,.039f,.058f,0xc2d6df);
            for(int j=0;j<5;j++)
            {
                V p=wrist+new V(s*(j==4?.043f:.102f),-.027f,j*.026f-.033f);
                V joint=p+new V(.052f*s,-.023f-.011f*j,j==4?.04f:.007f*j);
                V tip=joint+new V(s*(.035f+.015f*Sin(j)),-.072f+.008f*j,.008f);
                Tube(p,joint,.016f,.012f,0xbad3e1,6);
                Tube(joint,tip,.012f,.004f,0x93b9cc,6);
            }
        }
        void Cloak()
        {
            // The back hair and silk streamers trail behind the silhouette.
            for(int i=0;i<40;i++)
            for(int j=0;j<18;j++)
            {
                float t=j/18f,u=(j+1)/18f;
                Patch(Trail(i,t,-1),Trail(i,t,1),Trail(i,u,1),Trail(i,u,-1),
                    i<4?ruby:i%3==0?0x2b344e:ink,i<4?Veil:Hair,0,t,1,u);
            }
            for(int i=0;i<96;i++)
            for(int j=0;j<21;j++)
            {
                float a=i*Pi/48,b=(i+1)*Pi/48,t=j/21f,u=(j+1)/21f;
                Patch(Robe(a,t),Robe(b,t),Robe(b,u),Robe(a,u),0x18344c,Silk,i/96f,t,(i+1)/96f,u);
            }
            material=Fabric.Plain;
            Oval(Up*1.615f,.318f,.294f,.206f,0x243952,28,14);
            Tube(Up*1.71f,Up*2.084f,.124f,.105f,0x91a6b9,20);
            Tube(Up*1.361f,Up*1.49f,.283f,.274f,0x631d32,36);
            for(int s=-1;s<=1;s+=2)
            {
                Arm(s);
                for(int j=0;j<12;j++)
                {
                    float t=j/12f,u=(j+1)/12f;
                    V a=Collar(s,t),b=Collar(s,u),w=new V(.069f*s,-.026f,-.001f);
                    Quad(a,b,b+w,a+w,0xe4e9d8);
                    Quad(a+w,b+w,b+w*1.2f,a+w*1.2f,brass);
                }
                for(int j=0;j<22;j++)
                {
                    float a=j/22f,b=(j+1)/22f;
                    V p=Sash(s,a),q=Sash(s,b);
                    Patch(p,p+Right*.076f,q+Right*.076f,q,s==1?0xb12a3a:0x8e192d,Veil,0,a,1,b);
                }
                V knot=new V(s*.068f,1.455f,.266f);
                for(int j=0;j<8;j++)
                {
                    float a=j*.125f,b=a+.125f;
                    V v=knot+new V(s*(a-.5f)*.169f,.038f*a,.013f*a);
                    V w=knot+new V(s*(b-.5f)*.169f,.038f*b,.013f*b);
                    Quad(v-Up*(.032f+a*.019f),v+Up*(.032f+a*.019f),
                        w+Up*(.032f+b*.019f),w-Up*(.032f+b*.019f),Tint(ruby,.75f+.25f*Sin(3*a)));
                }
                material=Gold;
                Tube(Up*(1.426f+s*.061f),Up*(1.436f+s*.061f),.283f,.283f,brass,36);
            }
            Oval(new V(0,1.444f,.315f),.044f,.044f,.017f,brass);
            material=Light;
            Oval(new V(0,1.444f,.33f),.028f,.03f,.018f,0x8defdb);
            material=Gold;
            for(int i=0;i<108;i++)
            {
                float a=i*Pi/54,b=(i+1)*Pi/54;
                if(i%27<25)Tube(Halo(a,.555f),Halo(b,.555f),.009f,.009f,brass,5);
                if(i%27<16)Tube(Halo(a,.59f),Halo(b,.59f),.004f,.004f,0xffdb8c,4);
                if(i%9==0)Oval(Halo(a,.592f),.016f,.023f,.016f,0xffd17d);
            }
        }
        V Trail(int i,float t,int edge)
        {
            float s=i%2==0?1:-1;
            float w=(i<4?.048f:.031f+.028f*Sin(i*9))*(1-t*t)*edge;
            return new V(s*(.197f+.051f*Sin(i*5)+t*(.51f+.29f*Sin(i*3))+.139f*Sin(6*t+i)*t+w),
                2.29f-t*(1.85f+.37f*Sin(i*4))+.028f*edge*t,-.124f-.66f*t+.135f*Sin(i+t*5));
        }
        V Halo(float a,float r){return new V(r*Sin(a),2.104f+r*Cos(a),-.422f);}
        V Sash(int s,float t){return new V(-.04f+s*(.025f+.234f*t*t)+.066f*Sin(6*t),1.443f-t*(.893f+s*.156f),.292f+.158f*t*t);}
        V Collar(int s,float t){return new V(s*(.107f-.207f*t),1.886f-.41f*t,.14f+.103f*Sin(t*1.97f)+.012f*s);}
    }
}
