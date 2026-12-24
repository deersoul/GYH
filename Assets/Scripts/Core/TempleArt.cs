namespace GYH
{
    public sealed partial class Ferry
    {
        void TempleScenery()
        {
            for(int i=-20;i<20;i++)Meadow(new V(i,0,-229),new V(i+1,0,-229),new V(0,0,-285));
            FallenCourt();
            V center=new V(0,0,-261);
            for(int i=0;i<64;i++)
            {
                V a=center+Ring(i*Pi/32)*45,b=center+Ring((i+1)*Pi/32)*45;
                Patch(a-Up*5,b-Up*5,b+Up*31,a+Up*31,0x111729,Fabric.Shore,i/22f,.67f,(i+1)/22f,.97f);
                material=Fabric.Granite;
                Oval(center+Ring(i*Pi/32)*41,8,Rand(7,16),6,0x203448,9,4);
            }
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<26;i++)
                {
                    var p=new V(s*(i>=22?19.35f:Rand(13.8f,16.3f)),0,-232-i*2);
                    material=Fabric.Granite;
                    Oval(p,1.86f,Rand(.8f,3.14f),2.1f,0x435160,8,4);
                    if(i%2==0)PineTree(p+Right*(s*1.65f),Rand(7,13));
                    if(i>=22 || i%5==2 || i==19)continue;
                    V pillar=new V(s*12.9f,0,p.z);
                    material=Fabric.Wood;
                    float h=i%3==1?1.41f:4.65f;
                    Tube(pillar,pillar+Up*h,.24f,.19f,0x8c3627,10);
                    if(h>3.5f)
                    {
                        Box(pillar+Up*4.32f,.58f,.4f,2.4f,0x245d56);
                        Box(pillar+Up*4.64f,2.86f,.24f,2.18f,0x283645);
                        for(int r=-3;r<=3;r++)
                            Tube(pillar+Up*4.78f+North*(r*.31f)-Right*1.45f,pillar+Up*4.78f+North*(r*.31f)+Right*1.45f,.146f,.14f,0x485469,6);
                    }
                }
                for(int j=0;j<3;j++)
                {
                    V p=new V(s*(j==2?8.9f:j==1?7.29f:4.25f),0,-239-j*11.3f);
                    material=Fabric.Granite;
                    Box(p+Up*.13f,.96f,.26f,.96f,0x6d7982);
                    Tube(p+Up*.23f,p+Up*1.05f,.24f,.17f,0x71717a);
                    Tube(p+Up,p+Up*1.15f,.26f,.49f,0x9495a0);
                    Lamp(p+Up*1.48f,.57f);
                    material=Fabric.Granite;
                    Tube(p+Up*1.83f,p+Up*2.18f,.63f,.06f,0x505a6e);
                }
                V basePoint=new V(s*10.93f,0,s<0?-252:-268);
                material=Fabric.Granite;
                for(int j=0;j<(s<0?5:3);j++)
                {
                    V p=basePoint+Up*(.97f*j);
                    float span=2.46f-.28f*j;
                    Box(p+Up*.42f,span*.59f,.89f,span*.59f,0x727983);
                    for(int k=0;k<4;k++)Box(p+Up*(.72f+.069f*k),span-.14f*k,.085f,span-.14f*k,0x5d6974);
                }
                for(int j=0;j<55;j++)
                {
                    int row=j%11;
                    Box(Ruins.Door+new V(s*(3.51f+row*1.01f),.29f+j/11*.579f,0),1,.56f,.71f,0x485764);
                }
                for(int j=0;j<38;j++)
                    Lilies(new V(s*Rand(1.18f,3.53f),0,Rand(-284,-274.5f)));
                for(int j=0;j<8;j++)Lilies(new V(s*Rand(3.4f,5.7f),0,Rand(-273,-270)));
            }
            material=Fabric.Granite;
            for(int i=0;i<72;i++)
            {
                float a=i*Pi/36;
                Box(Ruins.Court+Ring(a)*6.87f,.575f,.071f,.44f,0xa99b89,a);
            }
            for(int j=0;j<46;j++)
            {
                if(j>=20 && j<34)continue;
                for(int k=-1;k<=1;k++)
                    Box(new V(k*.95f,Rand(-.048f,-.021f),-237.5f-j),.92f,.111f,.97f,0x7f7973,Rand(-.035f,.035f));
            }
            for(int i=0;i<300;i++)
            {
                V p=new V(Rand(-12,12),0,Rand(-273,-236));
                if(System.Math.Abs(p.x)>2.1f && (p-Ruins.Court).Length>7)Grass(p,i);
            }
            // Worn plinths mark solid ground even while the inscriptions are hidden.
            material=Fabric.Granite;
            for(int k=0;k<Ruins.Stones.Length;k++)
                Box(Ruins.Stones[k]+Up*.125f,1.62f,.29f,.99f,0x687080,(k==1?26:-26)*Pi/180);
            for(int i=-9;i<=9;i++)
            {
                V p=new V(i*1.93f,0,-283.9f+Rand(-.81f,.43f));
                if(i>=-3 && i<=2)continue;
                p.z=-285.15f;
                material=Fabric.Granite;
                Oval(p,1.54f,Rand(.19f,.54f),1.33f,0x47526d,8,5);
                if(i%8==0)PineTree(p,6.6f);
                Reeds(p+North*.85f);
            }
            // Pines break up the far bank. Leave a gap for the river passage.
            for(int s=-1;s<=1;s+=2)
            {
                for(int k=0;k<9;k++)
                {
                    V p=new V(s*(3.5f+2.43f*k),-.62f,-296+.21f*k+Rand(-.45f,.45f));
                    material=Fabric.Granite;
                    Oval(p,2.46f,Rand(1.02f,2.24f),2.52f,0x233349,11,5);
                    PineTree(p,Rand(4,9));
                    if(k%2==0)Lamp(p+Up*2.21f+North*1.82f,.39f);
                }
                for(int k=0;k<26;k++)
                {
                    float x=Rand(4,17);
                    Lilies(new V(x*s,0,k%2==0?Rand(-284,-283.35f):Rand(-276.8f,-275.3f)));
                }
            }
            Moorings();
            PrayerLights(-287,11);
            Patch(new V(-26,-.35f,-285),new V(26,-.35f,-285),new V(26,-.35f,-303),new V(-26,-.35f,-303),0x21466c,Fabric.Water);
        }
    }

    public sealed partial class TempleArt:Shapes
    {
        public enum Piece { LotusBoat, Veil, BoatLamp, Arch, Leaf, Stone, Light, Halo, Staff, Altar }
        const int Gold=0xd5a355,Blue=0x49deff,Iron=0x28374c,Black=0x151624;
        public TempleArt(Piece type,int index=0)
        {
            switch(type)
            {
                case Piece.LotusBoat:
                    material=Fabric.Wood;
                    Tube(Up*(-.05f),Up*.024f,.139f,.219f,0x672221,14);
                    material=Fabric.Light;
                    Tube(Up*.02f,Up*.156f,.068f,.055f,0xffd269,11);
                    material=Fabric.Flame;
                    Oval(Up*.184f,.028f,.064f,.028f,0xffdf87,8,6);
                    for(int j=0;j<20;j++)
                    {
                        float a=j*Pi/10;
                        V dir=Ring(a),side=Ring(a+Pi*.5f);
                        float r=j%2==0?.168f:.247f;
                        V v=dir*(r*.55f)+Up*.068f;
                        V crest=dir*r+Up*(j%2==0?.223f:.151f);
                        material=Fabric.Light;
                        int shade=j%2==0?0xff985c:0xdf3a3c;
                        Quad(Up*.03f,v-side*.072f,crest,v+dir*.046f,shade);
                        Quad(Up*.03f,v+dir*.046f,crest,v+side*.072f,shade);
                    }
                    break;
                case Piece.Veil:
                    Patch(new V(-3.3f,-.18f,.31f),new V(3.3f,-.18f,.31f),new V(3.3f,5.12f,.31f),new V(-3.3f,5.12f,.31f),0xffffff,Fabric.Light);
                    break;
                case Piece.BoatLamp:BoatLamp();break;
                case Piece.Arch:Arch();break;
                case Piece.Leaf:Door(index);break;
                case Piece.Stone:Stone(index);break;
                case Piece.Light:Sigil(index);break;
                case Piece.Halo:Halo();break;
                case Piece.Staff:Staff();break;
                case Piece.Altar:
                    material=Fabric.Granite;
                    Box(Up*.16f,1.9f,.32f,.72f,0x767c80);
                    Box(Up*.61f,1.41f,.66f,.53f,0x53616d);
                    Box(Up*.96f,1.98f,.13f,.77f,0xb2a99a);
                    for(int i=-1;i<=1;i++)Lamp(Up*1.26f+Right*(i*.56f),.4f);
                    break;
            }
        }
        void Wheel(V p,float radius,float weight,int color,int n=36)
        {
            for(int i=0;i<n;i++)
            {
                float a=i*2*Pi/n,b=(i+1)*2*Pi/n;
                Tube(p+new V(Cos(a),Sin(a),0)*radius,p+new V(Cos(b),Sin(b),0)*radius,weight,weight,color,5);
            }
        }
        void BoatLamp()
        {
            V post=new V(1.49f,.34f,0);
            material=Fabric.Wood;
            Tube(post,post+Up*1.86f,.043f,.031f,0x71462f);
            Tube(post+Up*1.71f+Right*.11f,post+Up*1.74f-Right*.48f,.03f,.025f,0x855736);
            V hanger=post-Right*.395f+Up*1.73f;
            Tube(hanger,hanger-Up*.25f,.01f,.01f,Gold);
            Lamp(hanger-Up*.4f,.31f);
            for(int j=0;j<6;j++)
            {
                V thread=hanger-Up*.59f+Right*(j*.009f-.023f);
                Tube(thread,thread-Up*.22f+Right*(j*.002f),.006f,.012f,0xab271f,5);
            }
        }
        void Arch()
        {
            for(int s=-1;s<=1;s+=2)
            {
                V p=Right*(s*2.71f);
                material=Fabric.Granite;
                Box(p+Up*.29f,1.12f,.58f,1.31f,0x948c83);
                material=Fabric.Wood;
                Tube(p+Up*.49f,p+Up*5.5f,.365f,.298f,0xb83d27,18);
                for(int j=0;j<7;j++)
                {
                    V c=p+Up*(4.21f+.153f*j);
                    Box(c,1+j*.29f,.152f,1.12f+j*.34f,j%2==0?0x2f816c:0xb04a38);
                    Box(c+North*(.59f+j*.17f),.34f,.135f,.09f,Gold);
                }
                for(int j=0;j<3;j++)
                    Tube(p+Up*(.51f+1.79f*j),p+Up*(.65f+1.79f*j),.38f,.38f,Gold,18);
                V hook=p+Right*(s*.94f)+North*1.39f;
                Tube(hook+Up*5.27f,hook+Up*4.15f,.031f,.031f,Gold);
                StreetLamp(hook+Up*3.71f,.397f,true);
                for(int j=0;j<9;j++)
                    Tube(hook+Up*3.14f,hook+Up*2.51f+Ring(2.4f*j)*.086f,.028f,.013f,0xac2026);
            }
            material=Fabric.Wood;
            Box(Up*4.64f,8.56f,.82f,1.36f,0x85311f);
            Box(Up*4.66f+North*.723f,4.66f,.76f,.12f,0x1f4545);
            for(int i=-1;i<=1;i++)
            {
                material=Fabric.Metal;
                Wheel(Up*4.66f+North*.82f+Right*i,.278f,.034f,Gold);
            }
            GateRelief();
            GiwaRoof(Up*5.33f,5.07f,2.32f,1.51f,.882f,36);
        }
        void Door(int s)
        {
            material=Fabric.Wood;
            V x=Right*(-s);
            for(int j=0;j<8;j++)
                Box(x*(.15f+j*.3f)+Up*2.14f,.296f,4.26f,.18f,j%2==0?0x872b22:0x773023);
            for(int j=0;j<4;j++)
            {
                V p=x*1.2f+Up*(.29f+1.19f*j)+North*.118f;
                material=Fabric.Wood;Box(p,2.4f,.21f,.14f,0x452532);
                material=Fabric.Metal;
                for(int k=-3;k<=3;k++)Oval(p+x*(k*.328f)+North*.084f,.061f,.061f,.04f,Gold,8,4);
            }
            V basePoint=x*1.93f+Up*2.18f+North*.16f;
            Tube(basePoint,basePoint+North*.064f,.32f,.28f,Gold,12);
            Wheel(basePoint+North*.122f-Up*.126f,.173f,.034f,0xeeb75b);
            material=Fabric.Light;
            Box(x*2.37f+Up*2.14f+North*.21f,.023f,4.14f,.015f,0xd96c35);
        }
        void Stone(int index)
        {
            material=Fabric.Granite;
            Box(Up*.38f,1.32f,.19f,.74f,0x9a9889);
            if(index==1)Box(Up*.38f+North*.496f,1.32f,.19f,.28f,0x9a9889);
            Box(Up*1.29f,1.06f,1.66f,.44f,0x4d6573);
            Box(Up*1.29f+North*.227f,.83f,1.46f,.044f,0x263344);
            Box(Up*2.13f,1.36f,.14f,.7f,0x888282);
            if(index==0)
            {
                material=Fabric.Metal;
                V center=Up*.79f+North*.26f;
                Tube(center+Right*.26f,center-Right*.26f,.019f,.019f,Gold,6);
                for(int s=-1;s<=1;s+=2)
                    Tube(center-Right*.26f,center-Right*.104f+Up*(.105f*s),.019f,.013f,Gold,6);
            }
            if(index==2)
            {
                material=Fabric.Plain;
                V knot=Up*1.22f+North*.318f;
                for(int s=-1;s<=1;s+=2)
                {
                    V p=knot;
                    for(int i=0;i<18;i++)
                    {
                        float a=(i+1)*Pi/9;
                        V q=knot+Right*(s*.102f*(1-Cos(a)))+Up*(.061f*Sin(a));
                        Tube(p,q,.017f,.017f,0xf03b2a,7);p=q;
                    }
                    V tail=knot+Right*(s*.191f)-Up*.473f;
                    Quad(knot,knot+Right*(s*.055f),tail+Right*(s*.059f),tail,0xba2117);
                    Oval(knot+Up*(s*.026f),.058f,.038f,.035f,0xe33129,11,6);
                }
            }
            GiwaRoof(Up*2.246f,.836f,.49f,.35f,.115f,10,false);
            material=Fabric.Flame;
            V pivot=Up*1.5f+North*.265f;
            Wheel(pivot,.315f,.014f,Blue);
            for(int j=0;j<6+index*2;j++)
            {
                float angle=2*Pi*j/(6+index*2);
                V a=new V(Cos(angle),Sin(angle),0),b=new V(-a.y,a.x,0);
                V root=pivot+a*.062f,tip=pivot+a*.27f;
                for(int s=-1;s<=1;s+=2)
                {
                    V edge=pivot+a*.141f+b*(s*.045f);
                    Tube(root,edge,.009f,.014f,Blue,5);
                    Tube(edge,tip,.014f,.006f,Blue,5);
                }
            }
            if(index==1)for(int j=0;j<3;j++)Wheel(Up*(.75f+.142f*j)+North*.265f,.053f,.009f,Blue,8);
        }
        void Sigil(int index)
        {
            material=Fabric.Light;
            V p=Up*1.5f+North*.303f;
            Wheel(p,.345f,.018f,0xffad35);
            for(int i=0;i<=index;i++)Oval(p+Up*(.53f+i*.158f),.05f,.065f,.05f,0xffb64c);
            Oval(p,.097f,.097f,.051f,0xffbd62);
            for(int j=0;j<9;j++)
            {
                V a=Up*2.62f+Ring(2.4f*j)*.12f;
                Tube(a,a+Up*(.31f+.13f*Sin(j*4))+Right*.048f,.076f,.001f,0xffa536,6);
            }
        }
        void Halo()
        {
            material=Fabric.Metal;
            Wheel(new V(),.716f,.017f,Gold,64);
            Wheel(new V(),.762f,.009f,0xbf8b4f,64);
            for(int i=0;i<16;i++)
            {
                float a=i*Pi/8;
                V x=new V(Cos(a),Sin(a),0),y=new V(-Sin(a),Cos(a),0);
                for(int s=-1;s<=1;s+=2)
                {
                    V turn=x*.787f+y*(.048f*s);
                    Tube(x*.719f,turn,.009f,.012f,Gold,6);
                    Tube(turn,x*(i%2==0?.922f:.862f),.012f,.003f,Gold,6);
                }
                Oval(x*.752f,.023f,.023f,.021f,0xe2ad61,8,4);
            }
            material=Fabric.Flame;
            Wheel(new V(),.687f,.005f,Blue,64);
        }
        void Staff()
        {
            material=Fabric.Metal;
            Tube(Up*(-1.76f),Up*1.01f,.032f,.032f,0x51291e,14);
            for(int j=0;j<5;j++)
            {
                float h=-1.76f+j*.67f;
                Tube(Up*h,Up*(h+.07f),.04f,.04f,Gold,14);
                Tube(Up*(h+.086f),Up*(h+.102f),.038f,.038f,Gold,14);
            }
            Wheel(Up*1.22f,.216f,.029f,Gold);
            for(int s=-1;s<=1;s+=2)
            for(int j=0;j<3;j++)
                Wheel(Up*(1.09f+.08f*j)+Right*(s*.227f)+North*(.04f*j),.084f,.012f,Gold,14);
            material=Fabric.Flame;
            Oval(Up*1.22f,.077f,.111f,.08f,Blue,12,6);
        }
    }
}
