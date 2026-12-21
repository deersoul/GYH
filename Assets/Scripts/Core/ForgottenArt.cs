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
}
