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
        void Mask()
        {
            material=Fabric.Plain;
            Oval(new V(0,.04f,-.042f),.425f,.506f,.34f,0x19162d,24,13);
            for(int j=0;j<15;j++)
            {
                float lo=j/15f,hi=(j+1)/15f;
                for(int i=0;i<28;i++)
                {
                    float x=i/14f-1,y=(i+1)/14f-1;
                    Quad(Face(x,lo),Face(x,hi),Face(y,hi),Face(y,lo),Tint(0xffefcc,1-.36f*x*x));
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                material=Fabric.Plain;
                V h=new V(.289f*s,.325f,-.025f);
                V line=new V(.152f*s,-.093f,.335f);
                for(int k=1;k<=6;k++)
                {
                    V end=new V((.15f+.027f*Sin(k*2)+.008f*k)*s,-.093f-.038f*k,.327f-.011f*k);
                    Tube(line,end,.006f,.004f,0x9e2122,6);
                    line=end;
                }
                Tube(h,h+new V(s*.176f,.21f,-.06f),.137f,.083f,0x67243a);
                Tube(h+new V(s*.176f,.21f,-.06f),h+new V(s*.13f,.488f,-.117f),.084f,.001f,0xe5b678);
                for(int j=0;j<24;j++)
                {
                    float t=j/24f,u=(j+1)/24f;
                    V a=new V(s*(.061f+.264f*t),.025f+.116f*t*t,.365f-.116f*t*t);
                    V b=new V(s*(.061f+.264f*u),.025f+.116f*u*u,.365f-.116f*u*u);
                    float w=.002f+.05f*Sin(t*Pi),v=.002f+.05f*Sin(u*Pi);
                    material=Fabric.Plain;
                    Quad(a-Up*w,a+Up*w,b+Up*v,b-Up*v,0x251322);
                    Tube(a+Up*.098f,b+Up*.098f,.024f-.017f*t,.024f-.017f*u,0x8a2527,6);
                    Tube(a-Up*.108f,b-Up*.108f,.004f+.005f*t,.004f+.005f*u,0x9b1c21,5);
                }
                material=Fabric.Flame;
                Oval(new V(.166f*s,.048f,.371f),.022f,.049f,.017f,0x5ffdfc);
                for(int j=0;j<4;j++)
                    Oval(new V(.391f*s,-j*.09f,.052f),.036f,.049f,.038f,j==3?0x79dbb6:0xcd7422);
            }
            material=Fabric.Plain;
            Oval(new V(0,-.237f,.306f),.114f,.116f,.05f,0x591127);
            Oval(new V(0,-.233f,.332f),.083f,.091f,.043f,0x130e22);
            material=Fabric.Flame;
            Oval(new V(0,-.235f,.37f),.034f,.049f,.016f,0x53e4dc);
            Quad(new V(0,.18f,.35f),new V(.055f,.285f,.307f),new V(0,.402f,.25f),new V(-.055f,.285f,.307f),0x62dccc);
        }
        V Face(float x,float t)
        {
            float y=2*t-1;
            float width=.42f*(.78f+.22f*y)*(1-y*y*.72f);
            return new V(x*width,.47f*y,.342f-.145f*x*x-.126f*y*y);
        }
        void Cloak()
        {
            for(int i=0;i<42;i++)
            {
                float a=2*Pi*i/42;
                V prev=Ring(a)*.28f+Up*1.93f;
                for(int j=1;j<=14;j++)
                {
                    float t=j/14f;
                    V n=Ring(a+.6f*t);
                    V p=n*(.23f+.31f*Sin(3.14f*t)+.72f*t*t)+Up*(1.93f-t*(1.72f+.21f*Sin(i*7.5f)))-North*(t*t*.61f);
                    V d=V.Cross(Up,n)*(.078f*(1-t)+.014f);
                    material=i%7==0?Fabric.Flame:Fabric.ChildSilk;
                    Quad(prev-d,prev+d,p+d,p-d,i%7==0?0x2a9cae:i%3==0?0x87233a:0x22162f);
                    prev=p;
                }
            }
            material=Fabric.Metal;
            for(int i=0;i<32;i++)
            {
                V c=Ring(i*Pi/16)*.57f+Up*1.29f;
                Oval(c,.062f,.067f,.064f,i%4==0?0xf9b64c:0x782434);
            }
        }
    }
}
