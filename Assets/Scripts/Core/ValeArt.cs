namespace GYH
{
    public sealed partial class Ferry
    {
        void ValeScenery()
        {
            for(int i=-31;i<18;i++)Meadow(new V(i,0,-144),new V(i+1,0,-144),new V(0,0,-186));
            Patch(new V(16.6f,.013f,-187),new V(29,.013f,-187),new V(29,.013f,-143),new V(16.6f,.013f,-143),0x14446c,Fabric.Water);
            V center=new V(0,0,-164);
            for(int i=0;i<64;i++)
            {
                V a=center+Ring(i*Pi/32)*41,b=center+Ring((i+1)*Pi/32)*41;
                Patch(a-Up*3,b-Up*3,b+Up*30,a+Up*30,0x183244,Fabric.Shore,i/20f,0,(i+1)/20f,1);
                material=Fabric.Granite;
                Oval(center+Ring(i*Pi/32)*38,6,Rand(4,11),7,0x313d51,7,3);
            }
            // Keep a clear bend for the tracks and frame the abandoned house with bamboo.
            for(int i=0;i<384;i++)
            {
                V p=new V(Rand(-34,24),0,Rand(-191,-138));
                if(i<265 && ((p.x>16 && p.x<23) || (p.z> -185 && p.z< -144 && p.x> -30 && p.x<17 &&
                    (p.x> -14 || p.x< -16 || (p.z> -154 && p.z< -149)) && !(p.x>1 && p.x<4 && p.z< -153 && p.z> -163))))continue;
                if(i>=265)
                {
                    int bank=i%3;
                    p=bank==0?new V(Rand(-31,-29),0,Rand(-185,-149)):
                        bank==1?new V(Rand(-30,-15),0,Rand(-185,-181)):new V(Rand(-17,-14),0,Rand(-180,-155));
                }
                float h=Rand(5,10);
                material=Fabric.Boundary;
                V axis=Up+Right*Rand(-.11f,.11f)+North*Rand(-.12f,.12f);
                Tube(p, p+axis*h,.098f,.041f,i%3==0?0x41644d:0x294b41,6);
                for(int j=1;j<=8;j++)
                {
                    V a=p+axis*(j*h/9);
                    Tube(a,a+Up*.047f,.098f,.091f,0x719272,5);
                    if(j<4)continue;
                    V branch=Ring(i*7+j*4);
                    V twig=a+branch*Rand(.55f,1.46f)+Up*.49f;
                    Tube(a,twig,.024f,.008f,0x354c33,4);
                    for(int k=0;k<7;k++)
                    {
                        V leaf=Ring(k*2.4f+i);
                        Tri(twig,twig+leaf*.44f+branch*.44f-Up*Rand(0,.63f),twig+branch*.18f+Up*.085f,0x3e7555);
                    }
                }
            }
            for(int j=0;j<8;j++)
            {
                V p=new V(j<4?-13+j*2.7f:5+(j-4)*2.8f,0,j<4?-171:-167);
                material=Fabric.Granite;
                Oval(p,1.29f,.77f,1.16f,0x444e35,12,5);
                V marker=p+North*.99f;
                Box(marker+Up*.48f,.48f,.95f,.19f,0x797b79);
                Box(marker+Up*.95f,.64f,.13f,.32f,0x6d6e64);
                Box(marker+Up*.5f+North*.1f,.085f,.62f,.016f,0x333335);
            }
            for(int i=0;i<435;i++)
            {
                V p=new V(Rand(-30,17),0,Rand(-185,-145));
                if((p-MistVale.Court).Length>5 && System.Math.Abs(p.x)>2)Grass(p,i);
            }
            for(int i=0;i<46;i++)
            {
                V p=i<23?new V(-29.6f,0,-150-i*1.47f):new V(-30+(i-23)*.69f,0,-181.3f);
                material=Fabric.Granite;
                Oval(p,Rand(.71f,1.63f),Rand(.72f,2.6f),Rand(.71f,1.41f),0x3a4557,9,4);
            }
            Shrine(MistVale.Shrine-North*1.26f,0x982239);
            for(int j=0;j<4;j++)
            {
                V p=j==3?Hollow.House:(j==0?MistVale.Elder:j==2?Hollow.Shoe:MistVale.Ribbon)-North*3.6f;
                bool intact=j==0 || j==2;
                material=Fabric.Granite;
                Box(p,6.45f,.48f,3.31f,0x60656a);
                material=Fabric.Wood;
                Box(p+Up*1.42f-North,6,2.71f,.21f,Timber);
                for(int k=-3;k<=3;k++)
                {
                    V beam=p+Right*k;
                    Tube(beam+North,beam+North+Up*2.82f,.116f,.1f,0x67382c);
                    if(intact && k!=0 && k!=3)
                    {
                        material=Fabric.Paper;
                        Box(beam+North*.92f+Up*1.55f+Right*.5f,.94f,1.69f,.04f,0xffbc66);
                        material=Fabric.Wood;
                        for(int n=1;n<=5;n++)Box(beam+North*.95f+Up*1.55f+Right*(n/6f),.034f,1.71f,.044f,Timber);
                        for(int n=0;n<6;n++)Box(beam+North*.95f+Up*(.72f+n*.31f)+Right*.5f,1,.047f,.04f,Timber);
                    }
                }
                Box(p+Up*2.76f,6.8f,.2f,3.38f,0x523f34);
                material=Fabric.Plain;
                for(int k=-20;k<=20;k++)for(int d=-1;d<=1;d+=2)
                {
                    if(!intact && k> -6 && k<8)continue;
                    Tube(p+Right*(k*.177f)+North*(d*1.88f)+Up*(2.83f+.00089f*k*k),
                        p+Right*(k*.159f)+Up*3.91f,.147f,.115f,k%2==0?0x243141:0x435164,6);
                }
                if(intact)for(int d=-1;d<=1;d+=2)Lamp(p+Right*(d*1.48f)+North*1.67f+Up*1.91f,.81f);
            }
        }
    }

    // Mesh variants share the river material. Only animated roots move per frame.
    public sealed class ValeProp : Shapes
    {
        public ValeProp(int id)
        {
            if(id==12)
            {
                material=Fabric.Plain;
                for(int k=0;k<9;k++)Oval(Up*(1.038f-.045f*k)-North*(.117f+.026f*k),.041f,.046f,.04f,0x1a1119);
                material=Fabric.Ribbon;
                for(int d=-1;d<=1;d+=2)
                    Tube(Up*.696f-North*.334f,Up*(.59f+d*.09f)-North*.62f,.054f,.018f,0xff142c);
                return;
            }
            if(id==13)
            {
                material=Fabric.Plain;
                Tube(Up*1.51f-Right*.8f,Up*.51f,.397f,.217f,0x121220,18);
                Tube(Up*.7f-Right*.17f,Up*.39f+Right*.12f,.089f,.101f,0xd5baa4,10);
                Oval(Up*.36f+Right*.159f,.111f,.12f,.063f,0xd5baa4);
                for(int k=-2;k<=2;k++)
                {
                    V p=Up*.34f+Right*.177f+North*(k*.036f);
                    Tube(p,p+Right*(.09f+.043f*k)-Up*(.175f-.02f*k*k),.029f,.014f,0xd5baa4,6);
                }
                return;
            }
            if(id==6)
            {
                material=Fabric.Light;
                for(int i=0;i<25;i++)
                {
                    float t=i/25f;
                    V p=MistVale.Exit+(MistVale.Elder-MistVale.Exit)*t+Right*(1.6f*Sin(t*5))+Up*.042f;
                    Oval(p,.072f,.014f,.152f,0x70f9db,7,3);
                    if(i%4==0)Oval(p+Up*.42f+Right,.045f,.061f,.045f,0x75e4ff);
                }
                return;
            }
            if(id==5)
            {
                material=Fabric.Light;
                Box(Up*1.25f,.63f,1.52f,.068f,0xffab46);
                material=Fabric.Ribbon;
                for(int i=0;i<9;i++)Box(Up*(.65f+i*.149f)+North*.046f,i%2==0?.41f:.25f,.048f,.023f,0x761d21);
                Box(Up*1.22f+North*.05f,.048f,1.2f,.023f,0x841b14);
                return;
            }
            if(id>=7 && id!=9)
            {
                material=Fabric.Light;
                if(id==7)for(int i=-1;i<=1;i+=2)Tube(Up*.69f,Up*.16f+Right*(i*.2f),.099f,.065f,0xff2734,6);
                if(id==8){Oval(Up*.24f,.194f,.09f,.107f,0xffedc1);Box(Up*.33f-Right*.088f,.17f,.216f,.14f,0xfff3c2);}
                if(id==10){material=Fabric.Granite;Oval(new V(),.32f,.27f,.29f,0x9a8066);}
                if(id==11)Tri(Up*.23f-Right*.18f,Up*.66f+Right*.14f,Up*.23f+Right*.14f,0xffb332);
                return;
            }
            bool boss=id==4,wood=id==3;
            bool lost=id==9;
            int robe=lost?0x45263c:boss?0x181929:id==2?0xcbd2cb:id==1?0x524635:0x31414b;
            material=wood?Fabric.Wood:Fabric.Plain;
            if(wood)
            {
                Tube(new V(),Up*2.2f,.313f,.38f,0x6a3924,10);
                Box(Up*1.99f,1.06f,.23f,.74f,0x552e19);
                for(int j=0;j<6;j++)Box(Up*1.24f+North*.35f+Right*(.075f*j-.18f),.048f,.156f,.044f,0xd7b388);
            }
            else
            {
                Tube(Up*.34f,Up*1.43f,.43f,.32f,robe,16);
                Oval(Up*1.37f,.51f,.21f,.29f,robe,16);
                for(int j=0;j<22;j++)
                {
                    V d=Ring(j*Pi/11),side=Ring(j*Pi/11+Pi*.5f);
                    V p=Up*1.3f+d*.318f;
                    Tri(p-side*.095f,p+side*.095f,d*(.53f+.12f*Cos(j))+Up*(.14f+.21f*Sin(j*7)),j%4==0?0x492638:robe);
                }
                Oval(Up*1.726f,.226f,.294f,.213f,0x111523,16,8);
                if(boss)
                {
                    for(int k=0;k<34;k++)
                    {
                        float a=k*Pi/17;
                        V d=Ring(a),b=Ring(a+.22f);
                        V end=d*(.51f+.129f*Sin(k*3)) - Up*(.12f*Sin(a*6)) - North*.18f;
                        Tri(d*.29f+Up*1.26f,b*.29f+Up*1.26f,end,k%6==1?0x842338:0x201d30);
                    }
                    for(int k=-3;k<=3;k++)
                    {
                        material=Fabric.Metal;
                        Tube(new V(k*.076f,1.952f,.264f),new V(k*.078f,1.562f,.26f),
                            .004f,.007f,0xbe8b52,5);
                        for(int j=0;j<6;j++)Oval(new V(k*.078f,1.58f+.063f*j,.263f),.011f,.019f,.011f,
                            j==0?0xcc4a26:0x997352,6,3);
                    }
                }
                if(lost)
                {
                    material=Fabric.Straw;
                    Tube(Up*1.92f,Up*2.23f,.48f,.064f,0x6b5143,19);
                    Tube(Up*1.89f,Up*1.93f,.49f,.48f,0x372327,19);
                    for(int l=-2;l<=2;l++)
                    {
                        V q=Up*1.52f+Right*(l*.09f)+North*.31f;
                        material=Fabric.Ribbon;
                        Box(q,.071f,.44f,.018f,0x942f21);
                        material=Fabric.Light;
                        for(int j=0;j<4;j++)Box(q+Up*(.085f-.06f*j)+North*.011f,.045f,.013f,.008f,0xffb25b);
                    }
                }
                if(id==2)
                    for(int j=0;j<12;j++)Tube(Up*1.82f+Ring(j*.52f)*.18f,Up*.59f+Ring(j*.52f)*.385f,.064f,.009f,0x191523,5);
                if(id==1){material=Fabric.Granite;Oval(Up*1.51f-North*.37f,.48f,.66f,.395f,0x70625b,9,7);}
            }
            for(int side=-1;side<=1;side+=2)
            {
                V x=Right*side;
                material=wood?Fabric.Wood:Fabric.Plain;
                V hand=x*.68f+Up*1.03f+North*.42f;
                Tube(x*.33f+Up*1.36f,hand,.13f,.215f,wood?0x573422:robe,9);
                Oval(hand+North*.13f,.077f,.095f,.119f,0x807568);
                for(int j=-1;j<3;j++)
                {
                    V a=hand+North*.196f+x*(j*.034f-.014f);
                    Tube(a,a+North*.08f-Up*.064f,.018f,.014f,0xb0a695,6);
                    Tube(a+North*.08f-Up*.064f,a+North*.054f-Up*.122f,.014f,.009f,0xa2988a,6);
                }
                material=Fabric.Light;
                Tube(Up*1.718f+x*.052f+North*(wood?.37f:.204f),Up*1.749f+x*.162f+North*(wood?.34f:.167f),.021f,.008f,boss || lost?0xff3118:0x66f6ed);
                if(boss)
                {
                    material=Fabric.Metal;
                    Tube(Up*1.52f+x*.22f+North*.24f,Up*.88f-x*.14f+North*.325f,.023f,.018f,0xc69157);
                    for(int j=0;j<11;j++)
                    {
                        V center=hand-Up*(j*.088f)+North*.194f-x*(.123f*Sin(j*.35f));
                        V axis=j%2==0?Right:North;
                        for(int k=0;k<10;k++)
                        {
                            float a=k*Pi*.2f,b=a+Pi*.2f;
                            Tube(center+axis*(.041f*Cos(a))+Up*(.063f*Sin(a)),
                                center+axis*(.041f*Cos(b))+Up*(.063f*Sin(b)),.011f,.011f,0xbd8642,5);
                        }
                    }
                    for(int j=0;j<5;j++)
                    {
                        V l=x*(.25f+j*.047f)+Up*(1.53f-j*.015f)+North*.1f;
                        Tube(l,l+North*.15f+Up*.03f,.067f,.05f,0x8c5b31,8);
                    }
                    material=Fabric.Ribbon;
                    Box(Up*1.27f+x*.45f+North*.21f,.106f,.61f,.019f,0x942736);
                }
            }
            if(boss)
            {
                material=Fabric.Plain;
                Tube(Up*1.91f,Up*2.32f,.24f,.206f,0x110f19,16);
                Box(Up*1.98f,1.21f,.078f,.39f,0x231827);
                material=Fabric.Metal;
                Box(Up*2.086f+North*.237f,.335f,.036f,.013f,0xe5ae64);
                Box(Up*1.16f+North*.388f,.504f,.318f,.082f,0x924729);
                material=Fabric.Light;
                Box(Up*1.16f+North*.436f,.462f,.274f,.014f,0xaa864f);
                material=Fabric.Plain;
                for(int i=-4;i<=4;i++)for(int j=0;j<6;j++)
                    Box(new V(i*.047f,1.066f+j*.037f,.449f),i==0?.011f:.026f+.011f*Cos(j+i),.023f,.01f,i==0?0xad1f16:0x261414);
            }
        }
    }
}
