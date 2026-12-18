namespace GYH
{
    public sealed partial class Ferry
    {
        public enum RiverPiece { Deck, Waterway, Token }
        public Ferry(RiverPiece piece)
        {
            if(piece==RiverPiece.Waterway){Waterway();return;}
            if(piece==RiverPiece.Token)
            {
                material=Fabric.Wood;
                Box(new V(),.213f,.389f,.058f,0xb07234);
                material=Fabric.Metal;
                Tube(Up*.189f,Up*.32f,.012f,.009f,0xc93827);
                for(int i=0;i<5;i++)
                {
                    float a=i*2*Pi/5;
                    Oval(new V(.048f*Sin(a),.036f+.048f*Cos(a),.034f),.029f,.029f,.012f,0xffcc73);
                }
                material=Fabric.Light;
                Oval(Up*.036f+North*.05f,.02f,.02f,.012f,0xffefab);
                Tassel(Up*(-.187f),.37f);
                return;
            }
            V center=new V(OldPier.Child.x,0,25.5f);
            material=Fabric.Wood;
            for(int i=0;i<22;i++)
            {
                V p=center+North*((i-10.5f)*.33f);
                float w=Rand(3.45f,3.66f);
                Box(p-Up*.11f,w*2,.16f,.308f,0x453429);
                Patch(p-Right*w-North*.154f,p+Right*w-North*.154f,p+Right*w+North*.154f,p-Right*w+North*.154f,
                    Tint(0x947259,Rand(.73f,1.06f)),Fabric.Deck,.05f,.31f,.86f,.39f);
            }
            foreach(int s in new[]{-1,1})
            {
                V last=center+Right*(s*3.4f)-North*3.42f;
                for(int i=0;i<=3;i++)
                {
                    V p=last+North*(i*2.27f);
                    Post(p,i==0 || i==3);
                    if(i>0)Rail(p-North*2.27f,p);
                }
                Post(center+new V(s*1.66f,0,3.38f),false);
                Rail(last+North*6.81f,center+new V(s*1.66f,0,3.38f));
                Willow(center+new V(s*5.1f,-.72f,-2.35f),-s);
                for(int i=0;i<12;i++)Reeds(center+new V(s*Rand(3.75f,5),-.72f,Rand(-4,3.1f)));
                for(int i=0;i<2;i++)
                {
                    V p=center+new V(s*2.69f,0,-3.45f-i*1.18f);
                    material=Fabric.Wood;
                    Tube(p-Up,p+Up*3.37f,.165f,.123f,0x622f28,14);
                    Tube(p,p+Up*.28f,.24f,.21f,0x45414b);
                    Box(p+Up*3.03f,.44f,.25f,1.72f,0x1a564c);
                    if(i==0)
                    {
                        Lamp(p+new V(-s*.37f,2.21f,.25f),.78f);
                        Tassel(p+new V(-s*.37f,1.83f,.25f),.81f);
                    }
                }
            }
            V ridge=center+new V(0,3.92f,-4);
            material=Fabric.Wood;
            Box(ridge-Up*.88f,6.44f,.33f,1.19f,0x24473f);
            Box(ridge-Up*.69f,6.56f,.09f,1.39f,0x9d4732);
            for(int i=0;i<50;i++)
            {
                float x=(i-24.5f)*.157f;
                V p=ridge+Right*x+Up*(.00187f*x*x*x*x);
                material=Fabric.Granite;
                for(int s=-1;s<=1;s+=2)
                {
                    V tip=p+new V(0,-.67f,1.45f*s);
                    Tube(p,tip,.107f,.1f,i%2==0?0x31384b:0x394458,7);
                    Oval(tip,.097f,.085f,.089f,0x645b56,7,4);
                }
            }
            material=Fabric.Wood;
            Tube(OldPier.Tag-Up,OldPier.Tag+Up*1.63f,.146f,.121f,0x563223);
            Tube(OldPier.Tag+Up*1.57f,OldPier.Tag+Up*1.65f,.155f,.146f,0xd3a257);
            Box(OldPier.Tag+Up*1.51f,.94f,.091f,.11f,Timber);
            Jar(center+new V(2.86f,0,-2.48f),.89f);
            Jar(center+new V(2.27f,0,-2.47f),.61f);
        }
        void Waterway()
        {
            for(int i=0;i<84;i++)
            {
                float z=44.52f-i*.19f;
                V a=new V(OldPier.Center(z),.073f,z),b=new V(OldPier.Center(z-.19f),.073f,z-.19f);
                Patch(a-Right*1.17f,a+Right*1.17f,b+Right*1.17f,b-Right*1.17f,0xffffff,Fabric.Plain,-1,i*.19f,1,(i+1)*.19f);
            }
            // Small fragments of lantern light rising from both banks of the path.
            for(int j=0;j<135;j++)
            {
                float z=Rand(28.9f,44.45f);
                V p=new V(OldPier.Center(z)+(j%2==0?1:-1)*Rand(.8f,1.15f),Rand(0,1),z);
                Patch(p,p,p,p,0xffe3a3,Fabric.Light,-1,-1,1,1);
            }
        }
    }
}
