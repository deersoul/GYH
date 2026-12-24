using System;

namespace GYH
{
    public sealed partial class Ferry
    {
        const int Gilt=0xffc572,Oxide=0x6c352c,Ink=0x1c1725,SealRed=0x9e3026;
        void TribunalScenery()
        {
            // A single continuous pavement for the inlaid bronze lotus. Leave the fighting area clear.
            Patch(new V(-30,-.01f,-434),new V(30,-.01f,-434),new V(30,-.01f,-387),new V(-30,-.01f,-387),0xffffff,Fabric.Deck);
            V hall=new V(0,0,-426);
            material=Fabric.Granite;
            for(int i=0;i<5;i++)
            {
                V tier=hall+Up*(.106f+i*.212f);
                Box(tier,21-i*.33f,.212f,6.78f-i*.53f,0x867d82);
                Box(tier+Up*.075f,21.06f-i*.33f,.057f,6.86f-i*.53f,0xc6baa3);
            }
            GiwaRoof(hall+Up*6,11.4f,3.85f,2.14f,1.24f,42);
            GiwaRoof(hall+Up*9.52f,9.35f,3.4f,2.95f,1.42f,36);
            for(int level=0;level<2;level++)
            {
                bool top=level>0;
                float y=top?7.85f:3.35f,h=top?2.55f:3.78f;
                int bays=top?3:4;
                material=Fabric.Wood;
                Box(hall+Up*y,top?14.95f:18.48f,h+1.52f,3,Ink);
                Box(hall+Up*(top?9.29f:5.8f),top?16.17f:19.86f,.48f,5.67f,0x572921);
                for(int i=-bays;i<=bays;i++)
                {
                    V p=hall+new V(i*2.04f,y,1.57f);
                    if(top || Math.Abs(i)>0)
                    {
                        V w=Right*.936f,d=Up*(h*.5f);
                        Patch(p-w-d,p+w-d,p+w+d,p-w+d,0xffffff,Fabric.Paper);
                    }
                    Box(p+Right*.986f,.115f,h+.37f,.19f,SealRed);
                    for(int side=-1;side<=1;side+=2)
                    {
                        Box(p+Up*(side*h*.509f),2.06f,.162f,.26f,Oxide);
                        V trim=p+North*.067f+Up*(side*h*.35f);
                        Box(trim,1.88f,.094f,.1f,Ink);
                        material=Fabric.Metal;
                        Box(trim+North*.055f,1.89f,.019f,.036f,Gilt);
                        material=Fabric.Wood;
                    }
                }
                V beam=hall+new V(0,top?9.15f:5.54f,2.43f);
                float length=top?14.97f:19.16f;
                Box(beam,length,.62f,.56f,Oxide);
                V e=Right*(length*.5f),f=beam+North*.285f;
                Patch(f-e-Up*.265f,f+e-Up*.265f,f+e+Up*.265f,f-e+Up*.265f,0x226c66,Fabric.Dancheong,0,0,length,1);
            }
            for(int k=-1;k<=1;k+=2)
            {
                for(int i=0;i<3;i++)
                {
                    float x=k*(2.13f+i*3.17f);
                    TribunalPost(hall+new V(x,1.04f,2.8f),4.91f);
                    if(i<2)TribunalPost(hall+new V(x,6.53f,2.03f),2.95f);
                    V lamp=hall+new V(k*(2.72f+3.13f*i),i==1?3.6f:4.26f,3.74f);
                    CourtLantern(lamp,i==1?.98f:.72f,5.86f+.14f*i);
                }
                HangingSilk(hall+new V(k*4.42f,5.48f,3.36f),1.17f,3.94f);
                HangingSilk(hall+new V(k*7.51f,5.59f,3.36f),.99f,3.27f);
                HangingSilk(hall+new V(k*3.72f,8.91f,2.48f),.8f,1.71f);
                // Gilt chigi at the two ends of the ridge.
                V ridge=hall+new V(k*8,12.81f,0);
                material=Fabric.Metal;
                for(int j=0;j<5;j++)
                {
                    V tip=ridge+new V(k*(.13f+.058f*j),.14f+.041f*j,0);
                    Tube(ridge,tip,.38f-j*.071f,.31f-j*.074f,0xd69849,8);
                    ridge=tip;
                }
                CourtWing(k);
                for(int i=0;i<6;i++)
                {
                    V p=new V(k*3.31f,0,-394-i*1.61f);
                    material=Fabric.Granite;
                    Box(p+Up*.47f,.32f,.94f,.32f,0x908c8b);
                    Box(p+Up*.12f,.45f,.24f,.45f,0x625767);
                    Box(p+Up*.93f,.423f,.093f,.423f,0xbcb1a1);
                    if(i<5)
                    {
                        V rail=p-North*.805f;
                        Box(rail+Up*.68f,.19f,.15f,1.61f,0xb0a49c);
                        Box(rail+Up*.19f,.17f,.09f,1.61f,0x736d77);
                        for(int j=-1;j<=1;j++)Box(rail+Up*.414f+North*(j*.36f),.085f,.41f,.092f,0x847a81);
                    }
                    material=Fabric.Metal;
                    if(i%2==1)Lamp(p+Up*1.274f,.48f);
                    else Tube(p+Up*.968f,p+Up*1.18f,.18f,.035f,Gilt);
                }
            }
            JudgementMirror(hall+new V(0,3.47f,3.18f));
            CourtDesk(Tribunal.Desk-North*.31f);
            // Wrap the whole playable court, including the reverse shot at the village gate.
            for(int i=0;i<20;i++)
            {
                V a=new V(0,0,-409)+Ring(i*Pi/10)*41,b=new V(0,0,-409)+Ring((i+1)*Pi/10)*41;
                Patch(a-Up*3,b-Up*3,b+Up*42,a+Up*42,0xffffff,Fabric.Boundary);
            }
        }
        void TribunalPost(V p,float h)
        {
            material=Fabric.Granite;
            Tube(p,p+Up*.31f,.55f,.47f,0xa39386,12);
            Tube(p+Up*.31f,p+Up*.42f,.48f,.44f,0xcebaa1,12);
            material=Fabric.Wood;
            Tube(p+Up*.42f,p+Up*h,.358f,.302f,SealRed,18);
            material=Fabric.Metal;
            for(int j=0;j<4;j++)
            {
                float y=j<2?.45f+.19f*j:h-1.13f+.21f*j;
                float r=j<2?.378f:.343f;
                Tube(p+Up*y,p+Up*(y+(j%2==0?.09f:.042f)),r,r,Gilt,16);
            }
            Bracket(p+Up*(h-.84f),2.22f);
        }
        void CourtLantern(V p,float s,float y)
        {
            material=Fabric.Metal;
            Tube(p+Up*(s*.57f),new V(p.x,y,p.z),.022f,.022f,0x805441,5);
            Lamp(p,s);
            Tube(p-Up*(s*.57f),p-Up*(s*.84f),.138f*s,.052f*s,Gilt);
            Tube(p-Up*(s*.84f),p-Up*(s*1.34f),.046f*s,.089f*s,SealRed);
            Tube(p-Up*(s*.91f),p-Up*(s*.964f),.069f*s,.069f*s,Gilt);
        }
        void HangingSilk(V p,float width,float h)
        {
            material=Fabric.Metal;
            Tube(p-Right*(width*.59f),p+Right*(width*.59f),.05f,.05f,Gilt);
            for(int i=0;i<12;i++)
            {
                float u=i/12f,v=(i+1)/12f;
                V a=p+Right*((u-.5f)*width)+North*(.055f*Sin(6*Pi*u));
                V b=p+Right*((v-.5f)*width)+North*(.055f*Sin(6*Pi*v));
                Patch(a,b,b-Up*(h-.53f*width*Math.Abs(v-.5f)),a-Up*(h-.53f*width*Math.Abs(u-.5f)),0xffffff,Fabric.Silk,u,0,v,1);
            }
            Tube(p-Up*h,p-Up*(h+.26f),.042f,.074f,Gilt,6);
        }
        void CourtWing(int k)
        {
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
                CourtLantern(p+new V(-k*.42f,3.43f,-2.36f),.82f,5.48f);
                V cabinet=p+new V(k*1.39f,0,-2.36f);
                material=Fabric.Wood;
                Box(cabinet+Up*2.38f,.55f,4.77f,4.69f,Ink);
                for(int n=-2;n<=2;n++)
                    Box(cabinet+new V(-k*.411f,2.4f,n*1.14f),.49f,4.79f,.085f,Oxide);
                for(int j=0;j<7;j++)
                {
                    V shelf=cabinet+new V(-k*.42f,.31f+j*.631f,0);
                    Box(shelf,.53f,.104f,4.62f,0x9d4832);
                    for(int n=0;n<4;n++)
                    {
                        float seed=i*37+j*7+n*23+k;
                        V c=shelf+new V(-k*(.063f+.052f*Sin(seed)),.31f,(n-1.5f)*1.14f);
                        // Stacked court registers, and drawers with a brass plate and pull.
                        if(Cos(seed)>.37f)
                        {
                            V a=c-Right*(k*.229f),d=Up*.213f,b=North*.495f;
                            Patch(a-b-d,a+b-d,a+b+d,a-b+d,0xffffff,Fabric.Straw);
                        }
                        else
                        {
                            Box(c,.41f,.448f,1.024f,Tint(0xa64728,.73f+.25f*Cos(seed)));
                            material=Fabric.Metal;
                            Box(c-Right*(k*.214f),.035f,.154f,.28f,0xd4a361);
                            Box(c-Right*(k*.26f),.078f,.06f,.132f,0x56291e);
                            material=Fabric.Wood;
                        }
                    }
                }
            }
        }
        void JudgementMirror(V p)
        {
            material=Fabric.Wood;
            Box(p-North*.32f,3.83f,4.24f,.61f,Ink);
            material=Fabric.Metal;
            Tube(p,p+North*.16f,1.88f,1.76f,Gilt,64);
            Tube(p+North*.16f,p+North*.2f,1.68f,1.64f,0x322128,64);
            for(int i=0;i<24;i++)
            {
                float a=i*Pi/12;
                V r=new V(Cos(a),Sin(a),0),side=new V(-r.y,r.x,0);
                V origin=p+North*.235f;
                V peak=origin+r*1.735f+North*.057f;
                V root=origin+r*1.285f;
                Tri(root,peak,origin+r*1.515f+side*.148f,0xffdb83);
                Tri(root,peak,origin+r*1.515f-side*.148f,0xb6642b);
                V stud=p+North*.168f+r*1.809f;
                Tube(stud,stud+North*.048f,.046f,.026f,Gilt,6);
            }
            Tube(p+North*.233f,p+North*.281f,1.34f,1.29f,Gilt,64);
            p+=North*.287f;
            V w=Right*1.247f,d=Up*1.247f;
            Patch(p-w-d,p+w-d,p+w+d,p-w+d,0xffffff,Fabric.Jade,-1,-1,1,1);
        }
        void CourtDesk(V desk)
        {
            material=Fabric.Wood;
            Box(desk+Up*.87f,3.82f,.16f,1.19f,0xb34925);
            Box(desk+Up*.744f,3.67f,.085f,1.12f,Ink);
            Box(desk+Up*.467f,3.18f,.56f,.88f,0x811c16);
            material=Fabric.Metal;
            Box(desk+Up*.782f,3.84f,.033f,1.204f,Gilt);
            Box(desk+Up*.185f,3.26f,.05f,.97f,Gilt);
            for(int k=-1;k<=1;k+=2)
            {
                V leg=desk+Right*(k*1.485f);
                material=Fabric.Wood;
                Box(leg+Up*.376f,.213f,.75f,1.079f,Ink);
                material=Fabric.Metal;
                Box(leg+Up*.056f,.26f,.11f,1.105f,Gilt);
                Lamp(leg+Up*1.316f,.56f);
                for(int j=0;j<3;j++)
                {
                    V roll=desk+new V(k*(.89f+j*.046f),.997f+j*.088f,-.215f);
                    material=Fabric.Wood;
                    Box(roll,.438f,.09f,.47f,j==1?0x642021:0x253a4c);
                    material=Fabric.Paper;
                    Box(roll+North*.239f,.392f,.055f,.012f,0xe7d197);
                }
            }
            V center=desk+new V(0,.451f,.448f);
            material=Fabric.Metal;
            Tube(center,center+North*.05f,.24f,.204f,Gilt,24);
            V c=center+North*.053f,w=Right*.185f,d=Up*.185f;
            Patch(c-w-d,c+w-d,c+w+d,c-w+d,0xffffff,Fabric.Jade,-1,-1,1,1);
            for(int i=0;i<2;i++)
            {
                V v=Right*(i==0?1.338f:1.207f);
                V h=Up*(i==0?.222f:.154f);
                V z=center+North*.012f;
                for(int k=-1;k<=1;k+=2)
                {
                    Box(z+h*k,2*v.x,.02f,.027f,Gilt);
                    Box(z+v*k,.023f,h.y*2,.028f,Gilt);
                }
            }
        }
    }

    public sealed partial class TribunalArt : Shapes
    {
        public enum Part { Gate,Seal,Scroll,Jailer,Chain,Spikes,Gallery,Lights,Copy,Original,Bind }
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
                case Part.Gallery:TribunalGallery();break;
                case Part.Lights:CourtLights();break;
                case Part.Copy:Decree(false);break;
                case Part.Original:Decree(true);break;
                case Part.Bind:ChainBind();break;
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
