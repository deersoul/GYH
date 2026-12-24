using System;

namespace GYH
{
    public sealed class MemoryRibbon : Shapes
    {
        public MemoryRibbon()
        {
            for(int side=-1;side<=1;side+=2)
            {
                material=Fabric.Silk;
                V prev=Up*0;
                for(int j=1;j<=18;j++)
                {
                    float a=j*Pi/9;
                    V p=new V(.135f*side*(1-(float)Math.Cos(a)),.083f*(float)Math.Sin(a)+.055f*(1-(float)Math.Cos(a)),.04f*(float)Math.Sin(a));
                    Tube(prev,p,.025f,.025f,0xd42a36,6);
                    prev=p;
                }
                prev=Up*0;
                for(int j=1;j<=12;j++)
                {
                    float u=j/12f;
                    V p=new V(side*(.135f*u+.052f*(float)Math.Sin(7*u)),-u*(.51f+.095f*side),.064f*(float)Math.Sin(4*u));
                    Tube(prev,p,.034f,.035f,j==11?0xffba60:0xc92032,6);
                    prev=p;
                }
            }
            material=Fabric.Flame;
            for(int i=0;i<5;i++)Oval(new V(.047f*(float)Math.Sin(i*Pi*.4f),.047f*(float)Math.Cos(i*Pi*.4f),.042f),.028f,.028f,.016f,0xffae47,6,4);
            Oval(North*.062f,.022f,.022f,.016f,0xffefb1,6,4);
            for(int i=0;i<31;i++)Oval(Ring(i*2.4f)*(.36f+.003f*i)+Up*(i*.042f-.84f),.009f,.023f,.009f,0xffc66a,4,2);
        }
    }

    public sealed class MemoryDoor : Shapes
    {
        public MemoryDoor()
        {
            material=Fabric.Granite;
            Box(Up*.07f,4.25f,.15f,1.24f,0x605969);
            Box(Up*.19f,3.95f,.12f,.91f,0x857777);
            for(int side=-1;side<=1;side+=2)
            {
                V post=Right*(side*1.33f);
                material=Fabric.Wood;
                Tube(post,post+Up*3.63f,.151f,.135f,0x983732,12);
                Box(post+Up*3.38f,.22f,.34f,1.22f,0x692c2e);
                material=Fabric.Metal;
                for(int i=0;i<4;i++)
                {
                    V edge=post+Up*(i==0?.28f:i==1?.54f:i==2?2.84f:3.16f);
                    Tube(edge,edge+Up*.105f,.174f,.174f,0xde9b4d,12);
                }
                material=Fabric.Flame;
                Box(post-Right*(side*.17f)+Up*1.58f,.035f,2.78f,.03f,0xffc36d);
                Oval(post+Up*2.83f+North*.44f,.136f,.209f,.136f,0xffac55,10,6);
                for(int i=0;i<45;i++)
                    Oval(new V(side*(.08f+(i*17%31)*.035f),.28f+i*.059f,.36f*(float)Math.Sin(i)),.009f,.021f,.009f,0xffcd81,4,2);
            }
            material=Fabric.Wood;
            Box(Up*3.1f,3.75f,.21f,.21f,0x84302e);
            material=Fabric.Granite;
            for(int j=-20;j<=20;j++)
            {
                V p=Up*(3.52f+.0011f*j*j)+Right*(.11f*j);
                Tube(p-North*.79f,p+North*.79f,.074f,.074f,0x49546a,7);
            }
            material=Fabric.Flame;
            for(int i=0;i<3;i++)Box(Up*(3.018f-.048f*i),2.34f,.016f,.019f,0xffba64);
        }
    }
    // Costume and props unique to Soha's childhood in the nameless village.
    public sealed class Remembrance : Shapes
    {
        public enum Part { Dress, Flowers, Braid, Bow, Glints, Water, Threshold }
        const int Red=0xba173a,Gold=0xf6bf62,Cream=0xffead2;
        public Remembrance(Part part,int side=1)
        {
            if(part==Part.Dress)Dress();
            else if(part==Part.Flowers)
            {
                material=Fabric.Metal;
                for(int k=0;k<3;k++)
                {
                    V p=new V(.102f+.006f*k,.053f-.012f*k,.077f-.018f*k);
                    Blossom(p,k==1?.018f:.011f,k==1?Red:Cream);
                }
                Tube(new V(.114f,.029f,.044f),new V(.121f,-.016f,.047f),.0015f,.0014f,Gold,6);
                Oval(new V(.121f,-.02f,.047f),.0045f,.009f,.0045f,0x6db8ab,9,6);
            }
            else if(part==Part.Braid)
            {
                material=Fabric.Plain;
                for(int i=0;i<17;i++)
                {
                    float t=i/16f,r=.026f-.009f*t;
                    V c=new V(0,1.051f-.335f*t,-.117f-.22f*Sin(t*1.45f));
                    for(int j=-1;j<=1;j+=2)
                    {
                        V b=c+new V(j*r*.66f,-.01f*j,j*.005f*Cos(i*Pi));
                        Oval(b,r,.032f,r*1.24f,i%2==0?0x211823:0x2d1e27,12,8);
                    }
                }
                material=Fabric.Ribbon;
                Tube(new V(0,.699f,-.337f),new V(0,.766f,-.335f),.026f,.031f,Red,18);
                for(int i=0;i<2;i++)
                {
                    V a=new V(0,.717f+.033f*i,-.337f);
                    Tube(a,a+Up*.004f,.03f,.031f,Gold,16);
                }
            }
            else if(part==Part.Bow)Bow(side);
            else if(part==Part.Glints)
            {
                material=Fabric.Flame;
                for(int i=0;i<42;i++)
                {
                    V p=Ring(i*2.4f)*(.48f+(i%9)*.08f)+Up*(i*.043f);
                    Oval(p,.003f,.007f,.003f,i%4==0?0xfff2ad:0xd38437,4,3);
                }
            }
            else if(part==Part.Threshold)
            {
                material=Fabric.Light;
                for(int i=0;i<36;i++)
                {
                    float x=(i-17.5f)*.064f;
                    Box(new V(x,1.61f,0),.066f,2.77f,.014f,Mix(0xffe8ae,0xc87537,x*x*.67f));
                }
            }
            else if(part==Part.Water)
            {
                material=Fabric.Granite;
                Tube(Up*(-.015f),new V(),.63f,.63f,0x173548,56);
            }
        }
        void Blossom(V p,float r,int color)
        {
            for(int i=0;i<5;i++)
            {
                float a=i*.4f*Pi;
                Oval(p+new V(.67f*r*Cos(a),.67f*r*Sin(a),0),r*.48f,r*.49f,r*.29f,color,8,5);
            }
            Oval(p+North*r*.34f,r*.29f,r*.29f,r*.27f,Gold,8,5);
        }
        static V Skirt(float a,float t)
        {
            float d=.137f+.185f*Sin(t*1.31f)+(.006f+.009f*t)*Sin(a*19+1.8f*t)+.004f*Cos(a*31-t);
            return Ring(a)*d+Up*(.656f-.56f*t+.007f*t*Sin(a*7));
        }
        void Dress()
        {
            material=Fabric.ChildSilk;
            for(int j=0;j<19;j++)
            for(int i=0;i<96;i++)
            {
                float a=i*Pi/48,b=(i+1)*Pi/48,t=j/19f,u=(j+1)/19f;
                int hue=j==18?0x421434:j==17?Gold:j==15?0x8b2036:Mix(0xd53648,0x72143a,t);
                Quad(Skirt(a,t),Skirt(b,t),Skirt(b,u),Skirt(a,u),Tint(hue,.91f+.115f*Cos(19*a+1.8f*t)));
            }
            for(int j=0;j<24;j++)
            {
                float a=j*Pi/12;
                V p=Skirt(a,.803f-.047f*(j%2))+Ring(a)*.005f;
                for(int k=0;k<5;k++)
                {
                    V d=Up*Cos(k*.4f*Pi)+Ring(a+Pi*.5f)*Sin(k*.4f*Pi);
                    V w=V.Cross(d,Ring(a))*.005f;
                    Quad(p,p+d*.012f+w,p+d*.021f,p+d*.012f-w,j%2==0?Gold:0xd57860);
                }
            }
            for(int side=-1;side<=1;side+=2)
            {
                V a=new V(side*.114f,.844f,0),b=new V(side*.2f,.67f,.04f);
                for(int i=0;i<6;i++)
                {
                    float t=.21f+i*.093f;
                    Tube(a+(b-a)*t,a+(b-a)*(t+.095f),.091f+.009f*t,.093f+.009f*t,
                        i==1?0x438c86:i==3?Red:i==5?0x5e4971:i==0?Gold:Cream,24);
                }
            }
            material=Fabric.Metal;
            Blossom(new V(.039f,.748f,.205f),.022f,Cream);
            Tube(new V(.04f,.746f,.2f),new V(.055f,.576f,.225f),.003f,.003f,Gold);
            Oval(new V(.055f,.577f,.225f),.017f,.019f,.011f,0x449785,12,7);
            for(int j=-3;j<=3;j++)
                Tube(new V(.055f+.002f*j,.56f,.225f),new V(.059f+.004f*j,.472f,.248f),.002f,.003f,Gold,5);
        }
        void Bow(int s)
        {
            material=Fabric.ChildSilk;
            V last=new V(),prev=Up*.009f;
            for(int j=1;j<=32;j++)
            {
                float a=j*Pi/16;
                V p=new V(s*.068f*(1-Cos(a)),.038f*Sin(a)+.018f*(1-Cos(a)),-.019f*Sin(2*a));
                V edge=Up*(.015f-.006f*Cos(a))+North*(.009f*Sin(a));
                Quad(last-prev,p-edge,p+edge,last+prev,Tint(Red,1+.21f*Sin(2*a)));
                Tube(last+prev,p+edge,.0016f,.0016f,Gold,6);
                last=p;prev=edge;
            }
            last=new V();prev=Right*.014f;
            for(int j=1;j<=24;j++)
            {
                float t=j/24f;
                V p=new V(s*(.078f*t+.012f*Sin(t*6)),-t*(.235f+.032f*s),-.021f-.023f*Sin(t*7));
                V w=Right*(.016f+.005f*t)+North*.009f*Sin(t*5);
                Quad(last-prev,last+prev,p+w,p-w,j==22?Gold:Red);
                Tube(last-prev,p-w,.001f,.001f,Gold,4);
                last=p;prev=w;
            }
            if(s>0)
            {
                Oval(new V(),.029f,.026f,.022f,Red,18,9);
                material=Fabric.Metal;
                Blossom(North*(-.025f),.018f,Cream);
                Oval(North*(-.032f),.005f,.005f,.004f,Gold,10,6);
            }
        }
    }
}
