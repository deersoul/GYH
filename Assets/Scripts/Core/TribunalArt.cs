using System;

namespace GYH
{
    public sealed partial class Ferry
    {
        void TribunalScenery()
        {
            material=Fabric.Granite;
            Box(new V(0,-.29f,-409),56,.51f,49,0x292738);
            for(int iz=0;iz<25;iz++)
            for(int ix=-6;ix<=6;ix++)
            {
                V p=new V(ix*1.58f,-.085f,-394-iz*1.3f);
                Box(p,1.565f,.15f,1.286f,Tint(Math.Abs(ix)<=1?0x737684:0x494959,.86f+.12f*Cos(ix*43+iz*81)));
            }
            material=Fabric.Metal;
            for(int k=-1;k<=1;k+=2)
            {
                Box(new V(k*2.37f,.001f,-409),.052f,.012f,30,0xb0824b);
                Box(new V(k*2.52f,.001f,-409),.023f,.012f,30,0x99673b);
            }
            for(int ring=0;ring<3;ring++)
            for(int i=0;i<72;i++)
            {
                float a=i*Pi/36,r=ring==0?5.1f:ring==1?4.84f:1.5f;
                V dir=new V(Sin(a),0,Cos(a));
                Box(Tribunal.Arena+dir*r+Up*.005f,r*.088f,.01f,.049f,0xad8148,a);
                if(i%3==0)Box(Tribunal.Arena+dir*4.63f+Up*.005f,.13f,.01f,.13f,0xbc9958,a+.785f);
            }
            // Raised dais, tiers of black tile, gold lattice and vermilion colonnades.
            V hall=new V(0,0,-426);
            material=Fabric.Granite;
            for(int i=0;i<4;i++)Box(hall+Up*(.13f+i*.26f),21-i*.32f,.265f,6.6f-i*.65f,0x706876);
            material=Fabric.Wood;
            Box(hall+Up*5,19,9,3,0x441b24);
            GiwaRoof(hall+Up*6,11.4f,3.85f,2.14f,1.24f,42);
            GiwaRoof(hall+Up*9,8.96f,3.4f,2.95f,1.42f,34);
            for(int level=0;level<2;level++)
            {
                float y=level==0?3.32f:7.56f;
                for(int i=-4+level;i<=4-level;i++)
                {
                    V p=hall+new V(i*2.04f,y,1.57f);
                    float h=level==0?4.22f:2.43f;
                    material=Fabric.Light;
                    Box(p,1.86f,h,.09f,0x984324);
                    material=Fabric.Wood;
                    for(int j=-4;j<=4;j++)Box(p+new V(j*.206f,0,.08f),.052f,h,.09f,0x35181c);
                    for(int j=-5;j<=5;j++)Box(p+new V(0,j*h*.087f,.1f),1.89f,.06f,.08f,0x35181c);
                }
            }
            for(int k=-1;k<=1;k+=2)
            {
                for(int i=0;i<3;i++)TribunalPost(hall+new V(k*(1.8f+i*3.22f),0,2.74f),6.06f);
                V wing=new V(k*11.71f,0,-410);
                GiwaRoof(wing+Up*5.61f,16,3.1f,2.25f,.87f,52,true,false,true);
                material=Fabric.Wood;
                Box(wing+Up*2.77f,1,5.64f,31,0x251925);
                Box(wing+new V(-k*1.9f,5.12f,0),.38f,.63f,30,0x7d2620);
                for(int i=0;i<=6;i++)
                {
                    V p=new V(k*9.48f,0,-395-i*4.72f);
                    TribunalPost(p,5.53f);
                    if(i==6)continue;
                    V l=p+new V(k*.51f,3.83f,-2.3f);
                    Tube(l,l+Up*1.6f,.026f,.026f,0x442623);
                    Lamp(l,.78f);
                    for(int j=0;j<8;j++)
                    {
                        V shelf=p+new V(k*1.42f,.46f+j*.57f,-.48f);
                        material=Fabric.Wood;
                        Box(shelf-North*1.86f,.9f,.101f,4.38f,0x532722);
                        for(int n=0;n<12;n++)
                        {
                            float seed=i*37+j*7+n*23+k;
                            V roll=shelf+new V(-k*.48f,.214f,-n*.338f);
                            material=Fabric.Paper;
                            Tube(roll,roll+Right*(k*.81f),.156f,.15f,Tint(0xe7c391,.68f+.22f*Cos(seed)),6);
                            material=Fabric.Wood;
                            Box(roll-Right*(k*.034f),.062f,.084f,.085f,n%4==0?0x98271f:0x553634);
                        }
                    }
                }
                for(int i=0;i<6;i++)
                {
                    V p=new V(k*3.31f,0,-394-i*1.61f);
                    material=Fabric.Granite;
                    Box(p+Up*.47f,.32f,.94f,.32f,0x595462);
                    if(i<5)Box(p+new V(0,.67f,-.81f),.19f,.17f,1.61f,0x716975);
                    if(i%2==1)Lamp(p+Up*1.22f,.48f);
                }
                for(int i=0;i<9;i++)
                {
                    V p=new V(k*(17+i%3*4),0,-390-i*5);
                    Tube(p,p+Up*(10+6*Sin(i*35)),8,.93f,0x172337,7);
                }
            }
            material=Fabric.Wood;
            V desk=Tribunal.Desk-North*.31f;
            Box(desk+Up*.87f,3.45f,.16f,1.14f,0x7e3022);
            Box(desk+Up*.745f,3.28f,.08f,1.08f,0xce9145);
            for(int k=-1;k<=1;k+=2)
            {
                Box(desk+Right*(k*1.32f)+Up*.36f,.23f,.72f,.84f,0x532021);
                Lamp(desk+Right*(k*1.41f)+Up*1.19f,.393f);
            }
        }
        void TribunalPost(V p,float height)
        {
            material=Fabric.Granite;
            Tube(p,p+Up*.48f,.59f,.49f,0x69616a,10);
            material=Fabric.Wood;
            Tube(p+Up*.48f,p+Up*height,.38f,.33f,0xa42c21,14);
            material=Fabric.Metal;
            for(int j=0;j<4;j++)
            {
                float y=j<2?.52f+.21f*j:height-1.25f+.24f*j;
                Tube(p+Up*y,p+Up*(y+.115f),.41f,.41f,0xcf9853,14);
            }
        }
    }

    public sealed class TribunalArt : Shapes
    {
        public enum Part { Gate,Seal,Scroll,Jailer,Chain,Spikes }
        public TribunalArt(Part part)
        {
            switch(part)
            {
                case Part.Gate:
                    GiwaRoof(Up*4.18f,4.46f,1.87f,1.72f,.76f,21);
                    material=Fabric.Wood;
                    Box(Up*2,5.9f,4,.24f,0x631921);
                    Box(Up*3.86f,7.22f,.42f,.82f,0x812920);
                    for(int k=-1;k<=1;k+=2)
                    {
                        Tube(Right*(k*2.9f),Right*(k*2.9f)+Up*4.21f,.315f,.28f,0x97271a,12);
                        Lamp(new V(2.22f*k,2.98f,.62f),.81f);
                        for(int j=0;j<3;j++)
                        {
                            Box(new V(k*1.28f,.61f+j*1.28f,.18f),2.46f,.17f,.12f,0x251823);
                            for(int i=0;i<6;i++)Oval(new V(k*(.23f+i*.42f),.61f+j*1.28f,.25f),.057f,.057f,.055f,0xcc9a4f,6,3);
                        }
                        Link(new V(k*.36f,1.66f,.26f),Right,Up,.17f,.21f,.041f,0xdfa453);
                    }
                    break;
                case Part.Seal:
                    material=Fabric.Spirit;
                    for(int j=0;j<2;j++)Link(new V(0,1.46f,0),Right,Up,1.16f+j*.12f,1.16f+j*.12f,.016f,0x42d8db,48);
                    for(int k=-1;k<=1;k+=2)
                    {
                        for(int i=-12;i<=12;i++)Link(new V(i*.239f,1.46f+k*i*.095f,0),new V(.93f,k*.37f,0),i%2==0?Up:North,.164f,.083f,.024f,0x62dbdd);
                    }
                    material=Fabric.Light;
                    Box(new V(0,1.46f,.17f),.41f,1.11f,.06f,0xffba5a);
                    material=Fabric.Crimson;
                    for(int k=-1;k<=1;k+=2)
                    {
                        Box(new V(k*.168f,1.46f,.21f),.012f,1.051f,.012f,0x992117);
                        for(int j=0;j<4;j++)
                        {
                            V tip=new V(0,1.21f+j*.164f,.218f);
                            Tube(tip,tip+new V(k*.116f,k*.056f,.001f),.017f,.012f,0xa5260d,5);
                        }
                        Tube(new V(k*.12f,1.85f,.22f),new V(0,1.754f,.22f),.02f,.02f,0x972111,5);
                        Tube(new V(k*.12f,1.03f,.22f),new V(0,1.172f,.22f),.02f,.02f,0x972111,5);
                    }
                    Box(new V(0,1.46f,.212f),.042f,.91f,.03f,0x922015);
                    break;
                case Part.Scroll:
                    material=Fabric.Light;
                    Box(Up*.965f,1.16f,.02f,.68f,0xffdc95);
                    material=Fabric.Wood;
                    for(int i=-1;i<=1;i+=2)Tube(new V(i*.56f,1,-.43f),new V(i*.56f,1,.43f),.074f,.074f,0xd49956,12);
                    for(int i=0;i<8;i++)Box(new V(0,.981f,i*.066f-.25f),.69f,.012f,.019f,0x3b1b15);
                    Box(new V(.36f,.989f,.26f),.13f,.014f,.13f,0xb31c12);
                    break;
                case Part.Chain:
                    material=Fabric.Metal;
                    for(int i=0;i<45;i++)
                        Link(new V(0,0,i*.29f),North,i%2==0?Up:Right,.203f,.104f,.038f,0xc59b66);
                    break;
                case Part.Spikes:
                    for(int i=0;i<19;i++)
                    {
                        V d=new V(Sin(i*2.4f),0,Cos(i*2.4f));
                        V p=d*(.43f*(float)Math.Sqrt(i));
                        V end=p+d*.24f+Up*(1.72f+.68f*Cos(i*31));
                        material=Fabric.Metal;Tube(p,end,.24f,.004f,0x602132,6);
                        material=Fabric.Light;Tube(p+North*.124f,end,.061f,0,0xff5923,5);
                    }
                    break;
                case Part.Jailer:Jailer();break;
            }
        }
        void Link(V o,V x,V y,float a,float b,float r,int color,int segments=10)
        {
            V prev=o+x*a;
            for(int i=1;i<=segments;i++)
            {
                float t=i*2*Pi/segments;
                V p=o+x*(a*Cos(t))+y*(b*Sin(t));
                Tube(prev,p,r,r,color,5);prev=p;
            }
        }
        void Arm(int k)
        {
            V shoulder=new V(k*.414f,1.477f,0);
            V elbow=new V(k*.612f,1.063f,.104f),palm=new V(k*.59f,.965f,.49f);
            material=Fabric.Silk;
            Tube(shoulder,elbow,.198f,.146f,0x44182a,10);
            Tube(elbow,palm,.168f,.112f,0x272434);
            material=Fabric.Metal;
            Tube(palm,palm+(elbow-palm)*.37f,.135f,.133f,0xc58c50);
            Oval(palm+North*.063f,.086f,.101f,.093f,0xbfb3a1);
            for(int i=0;i<4;i++)Tube(palm+new V(.067f*k,.048f-i*.034f,.096f),palm+new V(-k*.057f,.026f-i*.034f,.152f),.021f,.018f,0xbfb3a1,6);
        }
        void Jailer()
        {
            const int iron=0x272434,brass=0xc58c50,ash=0xbfb3a1;
            const int cloth=0x213e50;
            material=Fabric.Silk;
            Tube(Up*.18f,Up*1.12f,.54f,.275f,cloth,18);
            for(int i=0;i<28;i++)
            {
                float a=i*Pi/14;
                V d=new V(Sin(a),0,Cos(a)),s=new V(d.z,0,-d.x);
                V hem=d*(.62f+.073f*Sin(i*61))+Up*(.14f+.11f*Cos(i*47));
                V top=d*.291f+Up*1.08f;
                Quad(hem-s*.066f,hem+s*.067f,top+s*.04f,top-s*.04f,i%3==0?cloth:0x19192a);
                Tube(top,hem,.014f,.005f,i%4==0?brass:iron,4);
            }
            material=Fabric.Metal;
            Tube(Up*.95f,Up*1.57f,.29f,.412f,iron,12);
            for(int j=0;j<5;j++)
            for(int i=-4;i<=4;i++)
            {
                float a=i*.344f;
                V p=new V(Sin(a),0,Cos(a))*(.325f+.021f*j)+Up*(1.016f+j*.111f);
                Box(p,.13f,.117f,.06f,(i+j)%2==0?0x53434a:0x383343,a);
                V pin=p+new V(Sin(a),0,Cos(a))*.043f;
                Oval(pin,.016f,.016f,.016f,brass,5,3);
            }
            Tube(Up*.94f,Up*1.056f,.366f,.352f,0x962728,16);
            for(int k=-1;k<=1;k+=2)
            {
                V shoulder=new V(k*.414f,1.477f,0);
                Arm(k);
                material=Fabric.Metal;
                for(int i=0;i<4;i++)
                {
                    V p=shoulder+new V(.044f*k*i,-i*.094f,0);
                    Oval(p,.256f,.121f,.286f,i==0?brass:0x423946,12,5);
                    Oval(p+Up*.033f,.26f,.121f,.292f,iron,12,5);
                }
                // Cangue bar and the iron collars on either side of the neck.
                material=Fabric.Wood;
                Box(new V(k*.46f,1.646f,.026f),.54f,.116f,.78f,0x4e2e25);
                Box(new V(k*.7f,1.646f,.026f),.065f,.13f,.81f,brass);
                material=Fabric.Metal;
                Link(new V(k*.38f,1.556f,.45f),Right,Up,.079f,.118f,.021f,brass);
                for(int i=0;i<=7;i++)Link(new V(k*i*.051f,1.194f+.0054f*i*i,.47f),Right,Up,.049f,.061f,.014f,i%2==0?brass:0x885438);
                material=Fabric.Hair;
                for(int i=0;i<7;i++)Tube(new V(k*.18f,2,.1f-i*.05f),new V(k*(.232f+i*.026f),1.36f-.23f*Sin(i),.34f-i*.091f),.066f,.007f,0x13111d,6);
            }
            material=Fabric.Silk;
            Tube(Up*1.48f,Up*1.84f,.27f,.147f,0x221829,16);
            for(int j=0;j<3;j++)
            {
                float h=1.586f+j*.044f;
                Tube(Up*h,Up*(h+.043f),.263f-j*.022f,.246f-j*.022f,j==2?0x995729:0x3f2533,16);
            }
            material=Fabric.Skin;
            Oval(new V(0,1.925f,.054f),.201f,.252f,.208f,ash,28,16);
            Tube(new V(0,1.834f,.284f),new V(0,1.97f,.257f),.032f,.012f,0xa9998d);
            material=Fabric.Plain;
            Oval(new V(0,1.785f,.227f),.058f,.009f,.016f,0x3a2225,12,4);
            material=Fabric.Metal;
            Oval(new V(0,1.998f,.052f),.232f,.102f,.226f,0x0d0a14,24,9);
            // A lacquer blindfold, two bronze mourning pins and a broken red seal.
            for(int k=-1;k<=1;k+=2)
            {
                V edge=new V(k*.196f,1.948f,.207f);
                Quad(new V(0,1.914f,.282f),edge,edge+Up*.103f,new V(0,2.06f,.283f),0x130e19);
                Tube(new V(0,1.914f,.282f),edge,.005f,.006f,brass,5);
                Tube(edge,edge+new V(.038f*k,0,-.177f),.012f,.014f,brass,6);
                Tube(edge,edge-Up*.241f,.006f,.005f,brass,6);
                Oval(edge-Up*.243f,.019f,.044f,.021f,0xaf3825,7,5);
                Tube(new V(.112f*k,1.912f,.238f),new V(.09f*k,1.848f,.235f),.013f,.003f,0x752323,6);
                Tube(new V(.09f*k,1.848f,.235f),new V(.11f*k,1.828f,.219f),.006f,.002f,0x692528,5);
            }
            Tube(Up*2.041f,Up*2.095f,.36f,.31f,iron,22);
            Tube(Up*2.079f,Up*2.39f,.262f,.075f,0x1a1723,14);
            Tube(Up*2.1f,Up*2.139f,.273f,.265f,brass,18);
            material=Fabric.Spirit;
            Oval(new V(0,1.165f,.473f),.062f,.13f,.047f,0x57efff);
            for(int k=-1;k<=1;k+=2)Oval(new V(.082f*k,1.972f,.261f),.036f,.008f,.008f,0x6cffff);
            material=Fabric.Wood;
            Tube(new V(-.598f,.046f,.531f),new V(-.598f,2.16f,.531f),.04f,.034f,0xa5512c);
            material=Fabric.Metal;
            Tube(new V(-.598f,2.067f,.531f),new V(-.598f,2.55f,.531f),.109f,0,0xcfa960,6);
        }
    }
}
