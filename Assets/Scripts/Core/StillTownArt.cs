namespace GYH
{
    public sealed partial class Ferry
    {
        void NamelessStreet()
        {
            MoonStreet();
            material=Fabric.Granite;
            Box(new V(0,-.53f,-360),36,1,29,0x455564);
            for(int j=0;j<33;j++)
            for(int k=-3;k<=3;k++)
            {
                float x=k*.69f+(j%2)*.18f;
                Box(new V(x,-.07f,-342.72f-.91f*j),.678f,.14f,.89f,j%3==0?0x667482:0x606b79);
            }
            for(int s=-1;s<=1;s+=2)
            {
                for(int h=0;h<3;h++)
                {
                    V p=new V(s*(h==2?12.68f:9.92f),0,-349.35f-9.36f*h);
                    House(p,-s,h!=1);
                    V light=p-Right*s*1.08f;
                    material=Fabric.Wood;
                    Tube(light,light+Up*3.25f,.088f,.071f,0x43262a);
                    Tube(light+Up*3,light+Up*3-Right*s*1.15f,.071f,.058f,0x583231);
                    SpiritLamp(light+Up*2.45f-Right*s*.94f);
                }
                material=Fabric.Granite;
                for(int i=0;i<9;i++)
                {
                    V p=new V(s*(4.43f+i),0,-343.14f);
                    Oval(p,1.27f,Rand(1.37f,3.23f),1.48f,0x31445b,8,4);
                    if(i==2 || i==6)PineTree(p,Rand(5,8));
                }
                for(int j=0;j<15;j++)
                {
                    V edge=new V(s*Rand(6.92f,7.48f),0,-345-j*1.8f);
                    Lilies(edge);
                    material=Fabric.Granite;
                    Oval(edge,.46f,Rand(.12f,.34f),.51f,0x687785,7,4);
                }
                if(s<0)for(int j=0;j<4;j++)
                {
                    V p=new V(s*(7.72f+j*.36f),0,-351.14f);
                    material=Fabric.Wood;
                    Jar(p-Right*s*1.44f+North*.94f,.54f+.13f*j);
                }
                for(int j=0;j<12;j++)
                {
                    V p=new V(s*(.42f+j*1.13f),0,-373.72f);
                    material=Fabric.Granite;
                    Oval(p,1.44f,Rand(1.71f,3.51f),2.21f,0x263649,8,4);
                    if(j%3==0)PineTree(p,Rand(6,10));
                }
            }
            V well=new V(6.41f,0,-355.94f);
            material=Fabric.Granite;
            for(int j=0;j<3;j++)
            for(int k=0;k<14;k++)
            {
                float a=(k+j*.5f)*Pi/7;
                Box(well+Ring(a)*.79f+Up*(.12f+.237f*j),.353f,.224f,.34f,0x748293,a);
            }
            material=Fabric.Wood;
            for(int s=-1;s<=1;s+=2)Tube(well+North*s*.79f,well+North*s*.79f+Up*2,.059f,.059f,Timber);
            Tube(well+Up*2-North,well+Up*2+North,.081f,.083f,Timber);
            Tube(well+Up*2,well+Up*1.04f+Right*.79f,.017f,.017f,Rope);
            Willow(new V(-3.29f,0,-359.8f),1);
            for(int row=0;row<3;row++)
            {
                V prev=new V();
                for(int k=-6;k<=6;k++)
                {
                    V p=new V(k*1.26f,4.83f+.029f*k*k,-348.4f-row*10.21f);
                    material=Fabric.Wood;
                    if(k!=-6)Tube(prev,p,.022f,.022f,Rope,5);
                    prev=p;
                    if(k%2==0)SpiritLamp(p-Up*.5f);
                    else
                    {
                        material=Fabric.Silk;
                        Box(p-Up*.32f,.145f,.64f,.014f,0xc0b89b);
                        Box(p-Up*.52f+North*.012f,.088f,.09f,.015f,0x9c3831);
                    }
                }
            }
        }
        void SpiritLamp(V p)
        {
            material=Fabric.Flame;
            Tube(p-Up*.279f,p+Up*.279f,.17f,.17f,0x438f99,10);
            material=Fabric.Metal;
            for(int k=-1;k<=1;k+=2)
                Tube(p+Up*(.276f*k),p+Up*(.338f*k),.206f,.153f,0x66421f,10);
            for(int k=0;k<6;k++)
            {
                V rib=p+Ring(k*Pi/3)*.172f;
                Tube(rib-Up*.29f,rib+Up*.29f,.012f,.01f,0x59402b,4);
            }
            Tube(p+Up*.3f,p+Up*.55f,.019f,.019f,Timber);
            Tube(p-Up*.33f,p-Up*.64f,.024f,.048f,0x992627);
            for(int j=0;j<8;j++)
            {
                V a=p+Ring(j*Pi/4)*.163f,b=p+Ring((j+1)*Pi/4)*.163f;
                V tip=p+Ring((j+.5f)*Pi/4)*.245f-Up*.079f;
                material=Fabric.Metal;
                Tube(a-Up*.29f,tip,.009f,.006f,0xe9c57c,5);
                Tube(b-Up*.29f,tip,.009f,.006f,0xe9c57c,5);
            }
        }
    }
    public sealed class SoulTablet:Shapes
    {
        public SoulTablet(int index)
        {
            material=Fabric.Wood;
            Box(Up*.12f,.245f,.49f,.048f,0x482b25);
            material=Fabric.Metal;
            for(int s=-1;s<=1;s+=2)
            {
                Box(Up*.12f+Right*(s*.112f),.017f,.48f,.057f,0xdfb775);
                Box(Up*(.12f+s*.232f),.24f,.02f,.057f,0xdfb775);
                material=Fabric.Flame;
                for(int i=0;i<=index;i++)Box(Up*(.21f-.09f*i)+North*s*.031f,.102f,.026f,.01f,0x62ccbf);
                material=Fabric.Metal;
            }
            Tube(Up*.36f,Up*.54f,.015f,.016f,0xbc3334);
            Tube(Up*(-1)*.11f,Up*(-1)*.32f,.017f,.047f,0xb0292b);
            material=Fabric.Flame;
            for(int i=0;i<17;i++)Oval(Ring(i*2.4f)*(.22f+.012f*i)+Up*(i*.052f-.38f),.013f,.024f,.013f,0x58b4a9,4,2);
        }
    }
}
