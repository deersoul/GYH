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
                Patch(a-Up*4,b-Up*4,b+Up*30,a+Up*30,0x16243a,Fabric.Shore,i/20f,0,(i+1)/20f,1);
                material=Fabric.Granite;
                Oval(center+Ring(i*Pi/32)*35,7,Rand(5,14),7,0x273249,8,5);
            }
            for(int j=0;j<370;j++)
            {
                V p=new V(Rand(-23,23),0,Rand(-284,-232));
                if(System.Math.Abs(p.x)<15 && p.z< -235 && p.z> -278)continue;
                float h=Rand(5,13);
                material=Fabric.Boundary;
                V tip=p+Up*h+Right*Rand(-1.1f,1.1f);
                Tube(p,tip,.124f,.06f,0x234037,6);
                for(int i=0;i<6;i++)
                {
                    V branch=Ring(i*2.1f+j);
                    V start=p+(tip-p)*(.41f+i*.109f),end=start+branch*1.13f+Up*.53f;
                    Tube(start,end,.035f,.009f,0x375449,4);
                    for(int l=0;l<7;l++)Tri(end,end+Ring(l+j)*.56f-Up*.31f,end+branch*.17f+Up*.066f,0x456652);
                }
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
        public enum Piece { Post, Seal, Gate, Guard, Mount, Thigh, Shin, Rider, Blade, Robe, Hat, Chains, Torch }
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
                case Piece.Robe:Robe();break;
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
            material=Fabric.Plain;
            for(int i=-42;i<=42;i++)
            for(int d=-1;d<=1;d+=2)
            {
                V eave=new V(i*.204f,4.52f+.00058f*i*i,d*3.31f);
                V ridge=new V(i*.181f,6.4f+.00019f*i*i,0);
                V mid=(eave+ridge)*.5f-Up*.44f;
                Tube(eave,mid,.151f,.147f,i%2==0?0x283149:0x404863,7);
                Tube(mid,ridge,.148f,.138f,Iron,7);
                Oval(eave,.123f,.129f,.101f,0x6d6976,7,4);
            }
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
            // A spectral warhorse. The empty gorget burns where its head should be.
            Oval(Up*1.354f,.468f,.542f,1.22f,0x252432,26,14);
            Oval(Up*1.32f+North*.773f,.457f,.571f,.55f,0x262333,20,12);
            Oval(Up*1.43f-North*.718f,.495f,.513f,.57f,0x272533,20,12);
            V baseNeck=Up*1.51f+North*.74f;
            for(int j=0;j<6;j++)
            {
                V p=baseNeck+new V(0,j*.093f,j*.069f);
                Tube(p,p+new V(0,.128f,.09f),.44f-j*.03f,.412f-j*.03f,Iron,24);
                Tube(p,p+new V(0,.024f,.016f),.45f-j*.03f,.449f-j*.03f,Edge,24);
            }
            material=Fabric.Flame;
            for(int i=0;i<9;i++)
            {
                V p=baseNeck+Up*.573f+North*.41f+Ring(i*2.4f)*.14f;
                Tube(p,p+Up*(.38f+.16f*Sin(i*4))+North*.09f,.098f,.004f,0xff532a,9);
            }
            material=Fabric.Plain;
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
        void Warrior(bool mounted)
        {
            V seat=Up*(mounted?1.83f:.77f);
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
                    V knee=seat+x*.56f-Up*.35f+North*.32f;
                    Tube(seat+x*.168f,knee,.191f,.142f,Silk);
                    Tube(knee,knee-Up*.49f-North*.12f,.159f,.108f,Iron);
                    Oval(knee-Up*.49f,.142f,.095f,.227f,0x18131a);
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
        void Robe()
        {
            for(int i=0;i<56;i++)
            {
                V d=Ring(i*Pi/28),e=Ring((i+1)*Pi/28);
                V a=d*(.59f+.05f*Sin(i*5)),b=e*(.59f+.05f*Sin((i+1)*5));
                Quad(a,b,Up*.75f+e*.174f,Up*.75f+d*.174f,i%3==0?0x222238:Silk);
                Quad(a,b,b+Up*.018f,a+Up*.018f,Edge);
            }
            Tube(Up*.53f,Up*.971f,.197f,.236f,0x21243a,22);
            Oval(Up*.943f,.33f,.113f,.203f,0x23263e,20,9);
            Tube(Up*.57f,Up*.647f,.224f,.213f,0x82312c,22);
            for(int s=-1;s<=1;s+=2)
            {
                V x=Right*s;
                V collar=Up*1.065f+x*.101f+North*.068f;
                V fold=Up*.94f+North*.204f+x*.036f;
                V foldEnd=Up*.746f+North*.231f-x*.099f;
                Tube(collar,fold,.026f,.026f,0xbbb9ae);
                Tube(fold,foldEnd,.026f,.025f,0xbbb9ae);
                Tube(collar+x*.034f,fold+x*.045f,.031f,.033f,0x323145);
                Tube(fold+x*.045f,foldEnd+x*.046f,.033f,.033f,0x323145);
                Tube(foldEnd+x*.046f,Up*.625f+North*.211f-x*.117f,.033f,.034f,0x323145);
                V elbow=Up*.589f+x*.324f,hand=Up*.563f+x*.082f+North*.429f;
                Tube(Up*.931f+x*.215f,elbow,.119f,.167f,Silk,16);
                Tube(elbow,hand,.176f,.096f,0x25273f,16);
                Tube(hand,hand+North*.046f,.104f,.102f,Edge,16);
                Oval(hand+North*.097f,.059f,.042f,.079f,0xba8870,14,6);
                for(int k=0;k<4;k++)
                {
                    V p=hand+North*.14f+x*((k-1.5f)*.023f);
                    Tube(p,p-Up*.031f+North*(.051f+.016f*Cos(k-1.5f)),.013f,.009f,0xc39274,7);
                }
            }
        }
        void Hat()
        {
            Tube(Up*.072f,Up*.078f,.349f,.345f,0x121322,48);
            Tube(Up*.078f,Up*.226f,.116f,.093f,0x111221,32);
            Tube(Up*.079f,Up*.092f,.118f,.118f,0x3d3034,32);
            for(int s=-1;s<=1;s+=2)
            for(int j=0;j<22;j++)
                Oval(new V(s*(.144f+.014f*Sin(j*.16f)),.068f-j*.016f,.055f),.006f,.008f,.006f,j%5==0?Edge:0x291923,7,4);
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
