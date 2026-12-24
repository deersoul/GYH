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
                V rock=center+Ring(i*Pi/32)*38;
                if(rock.z> -133 && System.Math.Abs(rock.x-MistVale.Checkpoint.x)<8)rock+=North*5.9f;
                Oval(rock,6,Rand(4,11),7,0x313d51,7,3);
            }
            // Ground the grove past the edge of the walkable clearing.
            material=Fabric.Granite;
            Box(new V(-6,-.35f,-190),57,.59f,8.3f,0x253b35);
            for(int i=0;i<42;i++)
            {
                V foot=new V(-30+i*1.214f,-.12f,-185.84f+.45f*Sin(i*7.5f));
                Oval(foot,1.02f,.44f+.25f*Cos(i*2.4f),1.31f,0x384435,8,4);
                Bamboo(foot,6.8f+1.76f*Cos(i),i+420,true);
                Bamboo(foot+new V(.48f,0,-1.4f),8.2f+1.279f*Sin(i*2.73f),i+530,false);
                for(int j=0;j<4;j++)Grass(foot+new V(.32f*j,.12f,1.05f),i+j);
                material=Fabric.Granite;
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
                if(p.z> -145 && System.Math.Abs(p.x-MistVale.Checkpoint.x)<3.2f)continue;
                Bamboo(p,Rand(5.6f,11.3f),i,i<265 || i%4==0);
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
                GiwaRoof(p+Up*2.926f,3.67f,1.89f,1.034f,.358f,26,false,!intact);
                material=Fabric.Wood;
                for(int k=-3;k<=3;k++)
                {
                    V post=p+Right*k+North;
                    Box(post+Up*2.59f,.385f,.157f,.47f,0x63372c);
                    Box(post+Up*.35f,.281f,.226f,.311f,0x70665d);
                }
                if(intact)for(int d=-1;d<=1;d+=2)Lamp(p+Right*(d*1.48f)+North*1.67f+Up*1.91f,.81f);
            }
            NorthPass();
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
                V cuff=Up*.46f+Right*.057f,axis=(Up-Right*.81f).Unit;
                Tube(cuff+axis*2.05f,cuff,.283f,.153f,0x121220,24);
                for(int i=0;i<3;i++)
                {
                    V edge=cuff+axis*(.012f+i*.023f);
                    Tube(edge,edge+axis*.012f,.159f,.16f,i==1?0x604d39:0xaf8b54,24);
                }
                material=Fabric.Skin;
                const int skin=0xe0b299;
                V palm=Up*.337f+Right*.153f;
                Tube(cuff+axis*.034f,palm,.057f,.062f,skin,16);
                Oval(palm,.074f,.071f,.064f,skin,18,11);
                for(int k=0;k<4;k++)
                {
                    V p=palm+new V(.048f,-.026f,(k-1.5f)*.029f);
                    V bend=p+Right*(.062f-.005f*k)-Up*(.041f+.008f*k);
                    V tip=bend-Right*.007f-Up*(.045f-.004f*k);
                    Tube(p,bend,.019f,.015f,skin,10);
                    Oval(bend,.016f,.016f,.016f,skin,10,6);
                    Tube(bend,tip,.015f,.012f,skin,10);
                    Oval(tip,.012f,.013f,.012f,skin,10,6);
                }
                Tube(palm+North*.035f,palm+North*.06f+Right*.038f-Up*.077f,.029f,.018f,skin,12);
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
            if(id==14)
            {
                // Brush balanced about the grip, with a tapered, ink-soaked tip.
                material=Fabric.Wood;
                Tube(Up*(-.49f),Up*1.16f,.04f,.034f,0x50211b,12);
                material=Fabric.Plain;
                foreach(float y in new[]{-.48f,-.36f,.18f,1.06f,1.14f})
                    Tube(Up*y,Up*(y+.042f),.048f,.048f,0xd4a45e,12);
                Tube(Up*(-.47f),Up*(-.64f),.066f,.089f,0x251920,12);
                Tube(Up*(-.64f),Up*(-.81f),.089f,.107f,0xcaa57a,12);
                Tube(Up*(-.81f),Up*(-1.17f)+Right*.058f,.107f,.004f,0x19111c,12);
                return;
            }
            if(id==5)
            {
                V c=Up*1.23f;
                material=Fabric.Plain;
                Box(c,.79f,1.14f,.137f,0xe0c18c);
                for(int k=-1;k<=1;k+=2)
                {
                    Box(c+North*(k*.081f),.84f,1.19f,.034f,0x192233);
                    material=Fabric.Light;
                    Box(c+Up*(k*.55f)+North*.105f,.78f,.015f,.009f,0xe8a650);
                    Box(c+Right*(k*.382f)+North*.105f,.015f,1.11f,.009f,0xc28e4c);
                    material=Fabric.Plain;
                }
                Box(c+Right*.193f+Up*.119f+North*.109f,.186f,.749f,.018f,0xffe0a5);
                for(int i=0;i<12;i++)
                    Box(c+Right*(.19f+.016f*Sin(i))+Up*(.412f-i*.051f)+North*.121f,i%2==0?.077f:.117f,.017f,.01f,0x331b1b);
                Box(c+Right*.19f-Up*.362f+North*.112f,.131f,.13f,.018f,0xbd211a);
                for(int i=0;i<6;i++)
                {
                    V a=c-Right*.302f+Up*(i*.197f-.495f)+North*.118f;
                    Tube(a,a-Right*.13f,.013f,.013f,0xffca77,6);
                    Tube(a-Right*.13f,a-Right*.13f-North*.22f,.013f,.013f,0xffca77,6);
                    if(i<5)Tube(a,a+Up*.197f,.012f,.012f,0xeab76b,6);
                }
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
            bool wood=id==3;
            bool lost=id==9;
            int robe=lost?0x45263c:id==2?0xcbd2cb:id==1?0x524635:0x31414b;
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
                Tube(Up*1.718f+x*.052f+North*(wood?.37f:.204f),Up*1.749f+x*.162f+North*(wood?.34f:.167f),.021f,.008f,lost?0xff3118:0x66f6ed);
            }
        }
    }
}
