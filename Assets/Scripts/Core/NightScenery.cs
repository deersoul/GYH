namespace GYH
{
    public sealed partial class Ferry
    {
        void NightScenery()
        {
            V center=new V(0,0,-330);
            for(int i=0;i<52;i++)
            {
                V a=center+Ring(i*Pi/26)*79,b=center+Ring((i+1)*Pi/26)*79;
                Patch(a-Up*5,b-Up*5,b+Up*30,a+Up*30,0x162338,Fabric.Shore,i/16f,.32f,(i+1)/16f,1);
            }
            Patch(new V(-38,-.35f,-264),new V(38,-.35f,-264),new V(38,-.35f,-354),new V(-38,-.35f,-354),0x21466c,Fabric.Water);
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<21;i++)
                {
                    V p=new V(s*Rand(16.4f,20.2f),-.71f,-274-3.6f*i);
                    material=Fabric.Granite;
                    Oval(p,Rand(2.9f,5),Rand(1.4f,4.5f),4,0x213647,10,6);
                    if(i%2==0)PineTree(p-Right*(s*1.2f),Rand(6,13));
                }
                for(int i=0;i<33;i++)
                {
                    V p=new V(s*Rand(3.1f,10.1f),-.26f,Rand(-329,-282));
                    material=Fabric.Wood;
                    Tube(p-Up*.08f,p,.24f,.2f,0x572920,8);
                    Lamp(p+Up*.162f,.245f);
                }
                for(int i=0;i<18;i++)
                {
                    V p=new V(s*Rand(10.9f,12.7f),0,-330-i*.94f);
                    material=Fabric.Granite;
                    Oval(p,1.46f,Rand(.82f,2.61f),1.9f,0x313e55,9,4);
                    if(i%4==0)PineTree(p,Rand(6,10));
                }
                for(int i=0;i<39;i++)Lilies(new V(s*Rand(2.3f,9.8f),0,Rand(-343,-330)));
            }
            material=Fabric.Granite;
            Box(new V(0,-.58f,-338),24,1.12f,16,0x384356);
            for(int i=-3;i<=3;i++)
                for(int j=0;j<14;j++)
                    Box(new V(i*.68f,-.056f,-330.42f-.85f*j),.666f,.139f,.83f,0x7c7980);
            material=Fabric.Wood;
            for(int i=0;i<21;i++)Box(new V(0,-.093f,-324.32f-i*.286f),3.38f,.18f,.276f,i%3==0?0x6c4432:0x775645);
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<4;i++)
                {
                    V p=new V(s*1.59f,0,-324.52f-i*1.73f);
                    Tube(p-Up,p+Up*.62f,.1f,.09f,Timber,10);
                    Lamp(p+Up*.89f,.423f);
                }
                for(int i=0;i<4;i++)
                {
                    V p=new V(s*2.66f,0,-330.8f-i*3.41f);
                    material=Fabric.Granite;
                    Box(p+Up*.12f,.83f,.25f,.83f,0x536071);
                    Tube(p,p+Up*1.44f,.26f,.17f,0x627280,8);
                    Lamp(p+Up*1.64f,.69f);
                    Tube(p+Up*2.04f,p+Up*2.34f,.62f,.07f,0x304a58,8);
                }
            }
            // Two vermilion gates lead up to the shadow of a court beyond the landing.
            for(int j=0;j<2;j++)
            {
                V basePoint=new V(0,0,-333-j*9.6f);
                material=Fabric.Wood;
                for(int s=-1;s<=1;s+=2)
                {
                    V post=basePoint+Right*(s*3.55f);
                    Tube(post,post+Up*6,.32f,.235f,0xa52f21,16);
                    for(int r=0;r<3;r++)Tube(post+Up*(.29f+r*2.53f),post+Up*(.43f+r*2.53f),.34f,.34f,0xc08a44,14);
                    Lamp(post+Up*4.1f-Right*(s*.72f),.94f);
                }
                Box(basePoint+Up*4.92f,9,.34f,.55f,0x913c27);
                Box(basePoint+Up*5.61f,9.63f,.42f,.73f,0x763725);
                GiwaRoof(basePoint+Up*5.952f,5.12f,1.12f,.89f,.619f,32);
                for(int s=-1;s<=1;s+=2)Bracket(basePoint+Right*(s*3.55f)+Up*5.19f,1.4f);
                Box(basePoint+Up*5.26f+North*.418f,1.92f,.78f,.13f,0x19323c);
                for(int k=-1;k<=1;k++)Lamp(basePoint+Up*5.25f+North*.58f+Right*(k*.49f),.31f);
            }
            NamelessStreet();
            for(int i=-6;i<=6;i++)
            {
                V p=new V(i*2.3f,0,-377);
                material=Fabric.Granite;
                Oval(p,2.48f,Rand(1.21f,4.8f),2.33f,0x2c4251,9,6);
                if(i%2==0)PineTree(p,Rand(6,10));
            }
        }
    }
}
