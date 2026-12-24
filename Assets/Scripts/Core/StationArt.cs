namespace GYH
{
    public sealed partial class Ferry
    {
        void StationScenery()
        {
            for(int i=-24;i<24;i++)Meadow(new V(i,0,-232),new V(i+1,0,-232),new V(0,0,-285));
            V center=new V(0,0,-257);
            for(int i=0;i<64;i++)
            {
                V a=center+Ring(i*Pi/32)*42,b=center+Ring((i+1)*Pi/32)*42;
                Patch(a-Up*4,b-Up*4,b+Up*30,a+Up*30,0x16243a,Fabric.Shore,i/20f,.667f,(i+1)/20f,.995f);
                material=Fabric.Granite;
                Oval(center+Ring(i*Pi/32)*35,7,Rand(5,14),7,0x273249,8,5);
            }
            for(int j=0;j<370;j++)
            {
                V p=new V(Rand(-23,23),0,Rand(-284,-232));
                if(System.Math.Abs(p.x)<15 && p.z< -235 && p.z> -278)continue;
                Bamboo(p,Rand(6,13),j,System.Math.Abs(p.x)<18 && j%3==0);
            }
            for(int i=0;i<395;i++)
            {
                V p=new V(Rand(-16,16),0,Rand(-278,-235));
                if((p-Yucheon.Ring).Length>8 && System.Math.Abs(p.x)>2)Grass(p,i);
            }
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=0;i<21;i++)
                {
                    V rock=new V(s*Rand(15.4f,17),0,-236-i*2);
                    material=Fabric.Granite;
                    Oval(rock,Rand(1.12f,2.2f),Rand(1,4.1f),2,0x384657,9,5);
                }
                for(int j=0;j<7;j++)
                {
                    V p=new V(s*(j<3?3.5f:9.7f),0,-240-5.34f*j);
                    material=Fabric.Wood;
                    Tube(p,p+Up*2,.072f,.058f,0x613625,10);
                    Tube(p+Up*1.93f,p+Up*1.93f-Right*(s*.62f),.04f,.04f,Timber);
                    Lamp(p+Up*1.52f-Right*(s*.52f),.78f);
                }
            }
            for(int i=0;i<66;i++)
            {
                float a=i*2*Pi/66;
                V p=Yucheon.Ring+Ring(a)*7.62f;
                material=Fabric.Granite;
                Box(p,.709f,.081f,.35f,0x706458,a);
            }
        }
    }

    public sealed class StationArt : Shapes
    {
        public enum Piece { Post, Seal, Gate, Guard, Mount, Thigh, Shin, Rider, Blade, Robe, Hat, Chains, Torch, Tying, Standing, Commander, Leg, Bow, Mane, KnotBody }
        const int Iron=0x283144,Edge=0xb98848,Silk=0x171427,Red=0x882138;
        public StationArt(Piece kind)
        {
            material=Fabric.Plain;
            switch(kind)
            {
                case Piece.Gate:Gate();break;
                case Piece.Post:Post();break;
                case Piece.Seal:
                    material=Fabric.Light;
                    Box(Up*1.19f+North*.263f,.196f,.74f,.022f,0xfda83e);
                    material=Fabric.Ribbon;
                    for(int k=0;k<7;k++)Box(Up*(.94f+.08f*k)+North*.282f,.15f-.014f*(k%3),.027f,.01f,0x9d1c28);
                    Box(Up*1.18f+North*.286f,.022f,.59f,.008f,Red);break;
                case Piece.Torch:
                    material=Fabric.Flame;
                    Oval(Up*.23f,.118f,.222f,.121f,0x3ad5ff,12,5);
                    Tube(Up*.31f,Up*.62f+Right*.105f,.095f,.004f,0x5de7fe);break;
                case Piece.Mount:Horse();break;
                case Piece.Mane:HorseHead();break;
                case Piece.Commander:Warrior(true,true);break;
                case Piece.Leg:
                    Tube(new V(),Up*(-.45f)+North*.073f,.169f,.128f,Silk,14);
                    for(int n=0;n<4;n++)
                    {
                        V a=Up*(-.16f-.063f*n)+North*.05f;
                        Tube(a,a-Up*.071f,.189f,.201f,n%2==0?Iron:0x3c3340,14);
                        Tube(a-Up*.06f,a-Up*.075f,.204f,.203f,Edge,14);
                    }
                    Oval(new V(0,-.455f,.076f),.148f,.126f,.151f,Iron,16,8);
                    Tube(Up*(-.46f)+North*.076f,Up*(-.858f),.124f,.084f,0x271c23,14);
                    for(int n=0;n<3;n++)Tube(new V(0,-.59f-.08f*n,.05f-.015f*n),new V(0,-.62f-.08f*n,.046f-.015f*n),.128f,.125f,Edge,14);
                    Oval(Up*(-.902f)+North*.063f,.126f,.096f,.221f,0x241925,16,8);
                    break;
                case Piece.Bow:
                    for(int side=-1;side<=1;side+=2)
                    {
                        V a=new V(),b=new V(0,side*.32f,.13f),c=new V(0,side*.62f,-.061f),d=new V(0,side*.81f,-.03f);
                        Tube(a,b,.037f,.032f,Red);Tube(b,c,.033f,.026f,Edge);Tube(c,d,.027f,.01f,Iron);
                        Tube(d,new V(.021f,0,-.29f),.006f,.006f,0xffdfad);
                    }
                    break;
                case Piece.Thigh:
                    Oval(new V(),.167f,.268f,.223f,0x252535,16,9);
                    Tube(new V(),new V(0,-.58f,-.09f),.152f,.083f,0x252536,14);
                    Oval(new V(0,-.58f,-.09f),.091f,.11f,.113f,Iron);
                    break;
                case Piece.Shin:
                    Tube(new V(),Up*(-.46f)+North*.094f,.069f,.078f,0x171724,12);
                    for(int i=1;i<4;i++)Tube(new V(0,-.1f*i,.02f*i),new V(0,-.1f*i-.052f,.02f*i),.087f,.085f,i==2?Edge:Iron,12);
                    Oval(new V(0,-.493f,.136f),.096f,.082f,.136f,0x100e1a,14,6);
                    material=Fabric.Light;
                    Oval(new V(0,-.542f,.136f),.102f,.017f,.138f,0xff5c25,14,5);
                    break;
                case Piece.Guard:Warrior(false);break;
                case Piece.Rider:Warrior(true);break;
                case Piece.Blade:Blade();break;
                case Piece.Robe:Robe(false);break;
                case Piece.KnotBody:Robe(true,true);break;
                case Piece.Tying:
                case Piece.Standing:
                    Robe(kind==Piece.Tying);
                    // Lengthen the folds below the sash, keeping the hem planted at the station.
                    for(int i=0;i<Count;i++)
                    {
                        float lift=Movement.Clamp(Points[i].y/.49f,0,1);
                        Points[i]=Points[i]*(.72f+.28f*lift)+Up*(.46f*lift);
                    }
                    break;
                case Piece.Hat:Hat();break;
                case Piece.Chains:Chains();break;
            }
        }
        void Gate()
        {
            material=Fabric.Granite;
            Box(Up*.28f,16,.54f,4,0x6a6466);
            for(int i=0;i<4;i++)Box(Up*(.06f+i*.13f)+North*(3.45f-.42f*i),6,.13f,.53f,0x878488);
            for(int j=-4;j<=4;j++)
            {
                V x=Right*(j*1.81f);
                material=Fabric.Wood;
                Tube(x+North*1.49f,x+North*1.49f+Up*4.35f,.172f,.154f,0x93342b,12);
                if(j==4)continue;
                material=Fabric.Paper;
                Box(x+Right*.91f+Up*2.23f,1.76f,3.22f,.14f,0xf5a456);
                material=Fabric.Wood;
                for(int k=0;k<8;k++)Box(x+Right*(.226f*k)+Up*2.23f+North*.093f,.058f,3.3f,.064f,0x60281e);
                for(int k=0;k<12;k++)Box(x+Right*.9f+Up*(.66f+.276f*k)+North*.098f,1.81f,.04f,.072f,0x633128);
            }
            for(int i=0;i<4;i++)
            {
                material=Fabric.Wood;
                Box(Up*(4.06f+.143f*i),15.9f,.16f,4.14f+.42f*i,i%2==0?0x22675c:0xa14a32);
            }
            GiwaRoof(Up*4.65f,8.63f,3.31f,1.74f,.883f,56);
            for(int j=-4;j<=4;j++)Bracket(Right*(j*1.81f)+North*1.54f+Up*3.773f,1.22f);
            for(int s=-1;s<=1;s+=2)
            for(int i=0;i<3;i++)Lamp(new V(s*(2.55f+1.84f*i),3.32f,2.17f),1.12f);
        }
        void Post()
        {
            material=Fabric.Wood;
            Tube(new V(),Up*2.86f,.282f,.246f,0x914b2b,16);
            Tube(Up*2.76f,Up*3.36f,.421f,.058f,0x363548,14);
            for(int s=-1;s<=1;s+=2)
            {
                V p=Up*2.29f+Right*(s*.122f)+North*.212f;
                Oval(p,.112f,.123f,.08f,0xeee2bd);
                Oval(p+North*.076f,.061f,.069f,.033f,0x181422);
                Tube(p+Up*.093f,p+Up*.221f+Right*(s*.19f),.061f,.034f,0x321d1b);
                for(int j=0;j<3;j++)Box(Up*1.83f+North*.228f+Right*((j+.5f)*s*.068f),.057f,.128f,.053f,0xffcc94);
            }
            Oval(Up*2.117f+North*.26f,.086f,.158f,.113f,0xcd7851);
            material=Fabric.Ribbon;
            for(int j=0;j<4;j++)Tube(Up*(.62f+j*.079f),Up*(.7f+j*.079f),.297f,.299f,j%2==0?Red:0x315888);
        }
        void Horse()
        {
            Oval(Up*1.354f,.468f,.542f,1.22f,0x171827,26,14);
            Oval(Up*1.32f+North*.773f,.457f,.571f,.55f,0x201d2a,20,12);
            Oval(Up*1.43f-North*.718f,.495f,.513f,.57f,0x201e2a,20,12);
            V shoulder=Up*1.43f+North*.77f;
            Tube(shoulder,shoulder+Up*.77f+North*.41f,.423f,.236f,0x222030,26);
            for(int i=0;i<5;i++)
            {
                V a=shoulder+Up*(.11f*i)+North*(.063f*i);
                float r=.447f-.027f*i;
                Tube(a,a+Up*.136f+North*.074f,r,r-.025f,Iron,20);
                Tube(a,a+Up*.021f+North*.012f,r+.009f,r+.01f,Edge,20);
            }
            for(int i=0;i<19;i++)
            {
                V a=shoulder+Up*(.34f+i*.031f)+North*(i*.027f-.16f);
                V b=a-North*(.26f+.09f*Sin(i))+Right*(.05f*Cos(i*5))+Up*.069f;
                Tube(a,b,.056f,.073f,0x171523);
                Tube(b,b-North*.261f-Up*(.27f+.125f*Cos(i*2)),.074f,.005f,i%4==0?0x484156:0x171626);
            }
            for(int i=0;i<11;i++)
            {
                V a=Up*1.59f-North*1.19f+Right*(.074f*Sin(i));
                Tube(a,a-North*.53f-Up*.4f,.07f,.047f,Silk);
                Tube(a-North*.53f-Up*.4f,a-North*.73f-Up*(1.12f+.19f*Sin(i*4)),.055f,.001f,Silk);
            }
            Oval(Up*1.79f,.54f,.19f,.663f,Red,22,8);
            for(int s=-1;s<=1;s+=2)
            for(int i=0;i<9;i++)
            {
                float z=(i-4)*.225f;
                V p=new V(s*(.5f-.053f*z*z),1.32f+.117f*z*z,z);
                Box(p,.057f,.574f,.216f,i%2==0?Iron:0x384359);
                Box(p-Up*.267f,.069f,.029f,.21f,Edge);
                Oval(p+Right*(s*.041f)+Up*.17f,.016f,.033f,.036f,0xe7b666);
            }
        }
        // Profile rings from poll to muzzle, in a frame pitched down towards the bit.
        void HorseHead()
        {
            V axis=new V(0,-.68f,.733f), brow=new V(0,.733f,.68f);
            float[] width={.104f,.206f,.236f,.192f,.151f,.139f,.156f,.151f,.092f,.01f};
            float[] depth={.136f,.261f,.283f,.254f,.214f,.178f,.151f,.139f,.091f,.018f};
            for(int k=1;k<width.Length;k++)
            for(int i=0;i<24;i++)
            {
                float a=i*Pi/12,b=(i+1)*Pi/12;
                V p=axis*((k-1)*.098f),q=axis*(k*.098f);
                Quad(p+Right*(Cos(a)*width[k-1])+brow*(Sin(a)*depth[k-1]),
                    p+Right*(Cos(b)*width[k-1])+brow*(Sin(b)*depth[k-1]),
                    q+Right*(Cos(b)*width[k])+brow*(Sin(b)*depth[k]),
                    q+Right*(Cos(a)*width[k])+brow*(Sin(a)*depth[k]),
                    Tint(k>6?0x39323d:0x252434,.89f+.28f*Sin(a)));
            }
            for(int sign=-1;sign<=1;sign+=2)
            {
                V x=Right*sign;
                V ear=x*.126f+Up*.094f;
                Tube(ear,ear+Up*.26f+x*.071f-North*.067f,.074f,.008f,0x171522,13);
                Tube(ear+North*.042f,ear+Up*.207f+x*.06f-North*.022f,.041f,.003f,0x79504c);
                V eye=axis*.276f+x*.205f+brow*.087f;
                Oval(eye,.033f,.052f,.082f,0x101018,12,7);
                material=Fabric.Light;
                Oval(eye+x*.022f,.021f,.023f,.056f,0xff5722,14,7);
                material=Fabric.Plain;
                Oval(axis*.721f+x*.125f+brow*.057f,.027f,.047f,.041f,0x0f0f18,12,7);
                V cheek=axis*.206f+x*.238f;
                V bit=axis*.665f+x*.157f-brow*.057f;
                Tube(cheek,bit,.024f,.018f,0x93332c);
                Tube(cheek,axis*.152f+brow*.288f,.027f,.031f,Edge);
                Tube(bit,axis*.622f+brow*.16f,.022f,.023f,Edge);
                Oval(cheek,.045f,.042f,.044f,Edge);
                Oval(bit,.038f,.044f,.046f,Edge);
                V rein=bit+x*.31f-Up*.174f-North*.665f;
                Tube(bit,rein,.015f,.013f,Red);Tube(rein,x*.525f-North*.821f-Up*.036f,.013f,.016f,Red);
            }
            Tube(brow*.272f+axis*.165f,brow*.21f+axis*.463f,.062f,.008f,Edge,10);
        }
        void Warrior(bool mounted,bool onFoot=false)
        {
            V seat=Up*(onFoot?0:mounted?1.83f:.77f);
            material=Fabric.Plain;
            if(!mounted)Tube(Up*.118f,seat+Up*.24f,.4f,.27f,Silk,18);
            for(int i=0;i<7;i++)
            {
                V a=seat+Up*(.126f*i);
                float r=.296f+.056f*Sin(i*.42f);
                Tube(a,a+Up*.155f,r,r-.016f,i%2==0?Iron:0x393e53,20);
                Tube(a,a+Up*.02f,r+.009f,r+.009f,i==1?Red:Edge,20);
            }
            V head=seat+Up*1.16f;
            Oval(head,.234f,.314f,.232f,Silk,20,11);
            Oval(head+Up*.113f,.272f,.247f,.274f,Iron,20,12);
            Tube(head+Up*.073f,head+Up*.115f,.32f,.274f,Edge,24);
            Tube(head+Up*.32f,head+Up*.504f,.071f,.024f,Edge);
            for(int i=0;i<12;i++)
            {
                V a=head+Up*.46f;
                V b=a+new V(.047f*Sin(i),.29f+.077f*Cos(i*7),-.32f);
                Tube(a,b,.044f,.075f,Red);
                Tube(b,a-North*(.76f+.215f*Sin(i))+Right*(.09f*Sin(i)) ,.08f,.002f,0xb3212d);
            }
            for(int s=-1;s<=1;s+=2)
            {
                V x=Right*s;
                material=Fabric.Plain;
                if(mounted)
                {
                    if(!onFoot)
                    {
                        V knee=seat+x*.56f-Up*.35f+North*.32f;
                        Tube(seat+x*.168f,knee,.191f,.142f,Silk);
                        Tube(knee,knee-Up*.49f-North*.12f,.159f,.108f,Iron);
                        Oval(knee-Up*.49f,.142f,.095f,.227f,0x18131a);
                    }
                    for(int row=0;row<5;row++)
                    {
                        V p=seat+x*(.143f+row*.033f)+North*(.316f-.008f*row)+Up*(.66f-.105f*row);
                        Tube(p,p-Up*.052f+x*.033f,.021f,.012f,Edge);
                        Oval(p,.024f,.021f,.022f,0xecc578);
                    }
                    Tube(seat+North*.347f+Up*.15f,seat+North*.356f+Up*.015f,.079f,.064f,Edge);
                    for(int j=0;j<4;j++)
                    {
                        V p=seat+x*(.24f+j*.061f)+North*(-.17f+j*.059f);
                        V b=p+x*.16f-Up*.54f-North*.22f;
                        Quad(p,p+North*.078f,b+North*.122f,b,j%2==0?Red:0x4d2031);
                        Tube(b,b+North*.122f,.013f,.013f,Edge);
                    }
                    Tube(head+x*.19f,head+x*.45f+Up*.38f,.095f,.007f,Edge);
                }
                V arm=seat+x*.417f+Up*.786f,hand=seat+x*.545f+Up*.47f+North*.441f;
                Tube(arm,hand,.152f,.113f,Iron,14);
                Oval(hand,.112f,.114f,.109f,0x584437);
                for(int j=0;j<4;j++)
                {
                    V p=arm-Up*(.077f*j)+x*(.042f*j);
                    Oval(p,.218f,.119f,.287f,Iron);
                    Tube(p-Up*.026f,p-Up*.048f,.229f,.216f,Edge,15);
                }
                Tube(arm,seat+North*.326f+Up*.268f,.031f,.03f,Red);
                Tube(head+x*.21f-North*.046f,head+x*.252f-Up*.356f,.081f,.113f,Iron);
                material=Fabric.Light;
                Tube(head+x*.031f+North*.228f,head+x*.162f+North*.187f+Up*.047f,.017f,.008f,0xff3c19);
            }
            if(!mounted)
            {
                material=Fabric.Wood;
                V tip=seat+Up*1.41f+Right*.545f+North*.441f;
                Tube(tip-Up*2,tip,.023f,.023f,Edge);
                material=Fabric.Metal;Tube(tip,tip+Up*.414f,.078f,.001f,0xd6dee3);
            }
        }
        void Blade()
        {
            material=Fabric.Wood;
            Tube(Up*(-1.17f),Up*1.16f,.04f,.035f,0x8f4a28);
            material=Fabric.Metal;
            Tube(Up*1.04f,Up*1.13f,.145f,.084f,Edge);
            for(int j=0;j<18;j++)
            {
                float a=j/18f,b=(j+1)/18f;
                V p=Up*(1.1f+1.24f*a)-North*(a*a*.39f),q=Up*(1.1f+1.24f*b)-North*(b*b*.39f);
                V u=p+North*((.176f+.219f*Sin(a*Pi))*(1-a*a)),v=q+North*((.176f+.219f*Sin(b*Pi))*(1-b*b));
                Quad(p,q,v,u,0x8296ac);
                Tube(u,v,.013f,.011f,0xffdf9c,6);
            }
        }
        void Robe(bool tying,bool separate=false)
        {
            material=Fabric.Silk;
            // Rounded folds above the sash, compressed pleats around the knees.
            for(int j=0;j<17;j++)
            for(int i=0;i<80;i++)
            {
                float a=i*Pi/40,b=(i+1)*Pi/40;
                float v=j/17f,w=(j+1)/17f;
                int ink=Tint(0x333350,.86f+.145f*Cos(a*12+.6f*v));
                Quad(RobePoint(a,v),RobePoint(b,v),RobePoint(b,w),RobePoint(a,w),j==1?0x766045:ink);
            }
            material=Fabric.Plain;
            Tube(Up*.557f,Up*.638f,.242f,.237f,0x6b2634,40);
            Tube(Up*.575f,Up*.582f,.244f,.244f,0xb38556,40);
            Tube(Up*.627f,Up*.633f,.241f,.241f,0xb38556,40);
            Oval(Up*.601f+North*.243f,.041f,.04f,.015f,Edge,20,8);
            Oval(Up*.601f+North*.255f,.03f,.029f,.014f,0x307577,20,8);
            // Flared shoulder and overlapping cloth panels around the collar.
            material=Fabric.Silk;
            Oval(Up*.958f,.337f,.103f,.19f,0x333552,36,14);
            Tube(Up*1.012f,Up*1.048f,.14f,.081f,0x373956,36);
            Tube(Up*1.044f,Up*1.05f,.084f,.08f,0xaaa79f,36);
            for(int s=-1;s<=1;s+=2)
            {
                V x=Right*s;
                float length=s==1?.422f:.233f;
                for(int j=0;j<24;j++)
                {
                    V p=CollarPoint(s,j/24f,length),q=CollarPoint(s,(j+1)/24f,length);
                    V border=x*.051f-North*.007f;
                    Quad(p,q,q+x*.014f,p+x*.014f,0xede3d2);
                    Quad(p+x*.014f,q+x*.014f,q+border,p+border,0x45475e);
                    Quad(p+border,q+border,q+border+x*.004f,p+border+x*.004f,0xc49c65);
                }
                V elbow=Up*.589f+x*.324f,hand=Up*.563f+x*.082f+North*.429f;
                if(tying){elbow=Up*.691f+x*.307f+North*.274f;hand=Up*.755f+x*.082f+North*.515f;}
                V shoulder=Up*.912f+x*.218f;
                Tube(shoulder,elbow,.126f,.155f,0x30314e,24);
                Oval(shoulder,.121f,.123f,.139f,0x333553,24,10);
                if(separate)continue;
                Oval(elbow,.156f,.164f,.16f,0x282c47,20,10);
                Tube(elbow,hand,.163f,.097f,0x31354f,24);
                V along=(hand-elbow).Unit;
                Tube(hand-along*.058f,hand-along*.041f,.112f,.11f,0x514357,24);
                Tube(hand-along*.051f,hand-along*.047f,.113f,.112f,0xcc9768,24);
                Tube(hand,hand+North*.053f,.099f,.081f,0xccc1ae,24);
                if(!tying)
                {
                    material=Fabric.Metal;
                    Tube(hand,hand+North*.037f,.105f,.104f,0x4d3e32,24);
                    for(int j=0;j<10;j++)
                    {
                        V bolt=hand+North*.018f+x*(.104f*Cos(j*Pi/5))+Up*(.104f*Sin(j*Pi/5));
                        Oval(bolt,.008f,.008f,.008f,0xc49759,7,4);
                    }
                }
                material=Fabric.Skin;
                V palm=hand+North*.093f;
                Oval(palm,.059f,.04f,.081f,0xcc9677,18,9);
                for(int k=0;k<4;k++)
                {
                    V p=palm+North*.039f+x*((k-1.5f)*.023f);
                    V q=p+North*(.049f+.007f*Cos(k-1.5f))-Up*.014f;
                    V end=q-Up*.035f-North*.004f;
                    Tube(p,q,.013f,.011f,0xd09a7e,9);
                    Oval(q,.0115f,.0115f,.0115f,0xdca385,9,5);
                    Tube(q,end,.011f,.009f,0xce9877,9);
                    Oval(end,.009f,.009f,.009f,0xe2a986,8,5);
                }
                Tube(palm-x*.036f,palm+North*.055f-x*.052f+Up*.015f,.022f,.014f,0xcd9075,12);
                material=Fabric.Silk;
            }
        }
        V CollarPoint(int s,float t,float length)
        {
            float down=length*t;
            return new V(s*(.085f-down*.56f),1.076f-down,.068f+.176f*(1-(float)System.Math.Exp(-down*22))+.008f*s);
        }
        V RobePoint(float a,float t)
        {
            float bottom=Movement.Clamp(1-t*1.78f,0,1);
            float pleat=.022f*Sin(12*a+1.53f*t)+.012f*Cos(21*a-2.12f*t);
            float radius=.217f+.018f*t+(.335f+pleat)*bottom*bottom+pleat*(1-t);
            return new V(Sin(a)*radius,t*1.006f,Cos(a)*radius*.91f);
        }
        void Hat()
        {
            // A shallow curved brim with a raised binding and fine radial ribs.
            for(int i=0;i<96;i++)
            {
                V d=Ring(i*Pi/48),e=Ring((i+1)*Pi/48);
                V a=d*.323f+Up*.071f,b=e*.323f+Up*.071f;
                V c=d*.12f+Up*.083f,f=e*.12f+Up*.083f;
                Quad(c,f,b,a,i%2==0?0x171625:0x191928);
                Quad(a,b,b+Up*.004f,a+Up*.004f,0x43323a);
                if(i%3==0)Tube(c,a,.00094f,.0007f,0x3b3241,4);
            }
            Tube(Up*.081f,Up*.234f,.12f,.098f,0x151524,48);
            Tube(Up*.228f,Up*.235f,.1f,.099f,0x312c37,48);
            Tube(Up*.082f,Up*.103f,.122f,.12f,0x48333c,48);
            Tube(Up*.098f,Up*.101f,.121f,.121f,0x9d7957,48);
            for(int s=-1;s<=1;s+=2)
            {
                V last=Up*.077f+Right*(s*.128f)+North*.052f;
                for(int j=0;j<25;j++)
                {
                    float t=j/24f;
                    V p=new V(s*(.126f-.023f*t+.009f*Sin(t*Pi)),.068f-j*.012f,.052f+.078f*t);
                    Tube(last,p,.0015f,.0015f,0x241b28,5);
                    float r=j%6==0?.0065f:.0046f;
                    material=Fabric.Metal;
                    Oval(p,r,r*1.17f,r,j%6==0?0xaa8057:j%3==0?0x3c584e:0x251c27,9,5);
                    material=Fabric.Plain;
                    last=p;
                }
            }
            // A short goatee, with the roots tucked under the shaded jaw.
            for(int j=-48;j<=48;j++)
            {
                float u=j/48f,h=Sin(j*7.38f);
                float len=.017f+.013f*(1-u*u)+.003f*h;
                V p=new V(u*.031f,-.095f+.007f*u*u,.069f-.014f*u*u);
                for(int k=1;k<=5;k++)
                {
                    float t=k/5f;
                    V q=new V(u*(.031f-.008f*t*t)+.0009f*Sin(j+t*4),-.095f+.007f*u*u-len*t,
                        .071f-.011f*u*u+.0012f*h+.009f*Sin(t*Pi)-.017f*t*t);
                    V w=Right*.0017f;
                    V tip=w*(1-t*t);
                    int dye=Tint(j%9==0?0x9a8477:0x735e57,1.14f-.38f*t);
                    Quad(p-w,p+w,q+tip,q-tip,dye);
                    p=q;
                }
            }
        }
        void Chains()
        {
            material=Fabric.Metal;
            for(int s=-1;s<=1;s+=2)
            for(int i=0;i<28;i++)
            {
                float t=i/27f;
                V p=new V(s*(.132f+t*1.84f),.579f-.477f*Sin(t*Pi)+.32f*t,.456f-.915f*t);
                V side=i%2==0?Up:North;
                for(int j=0;j<10;j++)
                {
                    float a=j*Pi*.2f,b=(j+1)*Pi*.2f;
                    V axis=new V(s*.069f,0,-.035f);
                    Tube(p+axis*Cos(a)+side*(.039f*Sin(a)),p+axis*Cos(b)+side*(.039f*Sin(b)),.012f,.012f,0x8e7153,6);
                }
                if(i==27){material=Fabric.Wood;Tube(p-Up*.95f,p+Up*.295f,.111f,.113f,0x602e22);material=Fabric.Metal;}
            }
        }
    }
}
