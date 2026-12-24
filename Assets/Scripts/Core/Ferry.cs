using System;

namespace GYH
{
    public sealed partial class Ferry : Shapes
    {
        readonly Random random=new Random(731);
        float Rand(float lo,float hi) { return lo+(float)random.NextDouble()*(hi-lo); }
        const int Timber=0x79543f, Rope=0xbd935c;

        public Ferry(bool bank=false,bool skiff=false,bool willow=false,bool vale=false,bool road=false,bool temple=false,bool nightRiver=false,bool tribunal=false,int wolha=0,bool garden=false,bool gardenGate=false)
        {
            if(gardenGate){OldHouseGate();return;}
            if(garden){OldHouse();return;}
            if(wolha!=0){WolhaScenery(wolha);return;}
            if(tribunal){TribunalScenery();return;}
            if(nightRiver){NightScenery();return;}
            if(temple){TempleScenery();return;}
            if(road){StationScenery();return;}
            if(vale){ValeScenery();return;}
            if(skiff){Boat();SkiffTrim();return;}
            if(willow){FloodedVillage();return;}
            if(bank){Countryside();return;}
            // Shoreline wraps the whole landing. The foreground river is a separate surface.
            for(int j=0;j<120;j++)
            {
                V a=Ring(j*Pi/60)*82-North*19, b=Ring((j+1)*Pi/60)*82-North*19;
                // Bend the eastern skyline beyond the farthest corner of the hunting grounds.
                a.x+=Math.Max(0,a.x-24)*2.84f;
                b.x+=Math.Max(0,b.x-24)*2.84f;
                // Leave the north slope inside the painted mountain horizon.
                a.z+=Math.Max(0,a.z-39)*3.4f;
                b.z+=Math.Max(0,b.z-39)*3.4f;
                Patch(a-Up*1.4f,b-Up*1.4f,b+Up*82,a+Up*82,0x283d5b,Fabric.Shore,
                      j/30f+.32f,.408f,(j+1)/30f+.32f,1.881f);
            }
            Patch(new V(-84,-.73f,-84),new V(84,-.73f,-84),new V(84,-.73f,146),new V(-84,-.73f,146),0x164768,Fabric.Water);
            material=Fabric.Wood;
            Box(new V(0,-.21f,0),14,.36f,20,0x281c1c);
            for(int i=0;i<55;i++)
            {
                float a=-10+i*20f/55, b=a+20f/55-.007f;
                float x=-7;
                while(x<6.99f)
                {
                    float e=Math.Min(7,x+Rand(3,6));
                    if(e>6.2f) e=7;
                    float u=Rand(.04f,.22f),v=.074f+.093f*random.Next(9);
                    int tone=Tint(0x918375,Rand(.88f,1.12f));
                    Patch(new V(x,0,a),new V(e-.009f,0,a),new V(e-.009f,0,b),new V(x,0,b),
                          tone,Fabric.Deck,u,v,u+(e-x)*.122f,v+.09f);
                    for(int end=0;end<2;end++)
                    {
                        V nail=new V(end==0?x+.055f:e-.055f,.003f,a+.086f);
                        for(int k=0;k<2;k++)
                        {
                            Tube(nail,nail+Up*.004f,.015f,.013f,0x332b28,5);
                            nail+=North*.19f;
                        }
                    }
                    x=e;
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                for(int i=-2;i<=2;i++)
                {
                    V p=new V(s*6.92f,0,i*4);
                    Post(p,i%2==0);
                    if(i<2) Rail(p,p+North*4);
                    else Rail(p,new V(s*6.92f,0,9.9f));
                    if(i==-2) Rail(p,new V(s*6.92f,0,-9.9f));
                }
                for(int i=-2;i<=2;i++)
                {
                    V p=new V(i*3.46f,0,s*9.9f);
                    if(s>0 || i!=0) Post(p,false);
                    if(i<2 && (i<-1 || i>0)) Rail(p,p+Right*3.46f);
                }
                for(int j=0;j<12;j++)
                {
                    float z=Rand(-10,10);
                    if(s==1 || z<1) SilverGrass(new V(s*Rand(7.1f,8.6f),-.73f,z));
                }
                for(int i=0;i<10;i++) Lilies(new V(s*Rand(6.62f,7f),.03f,Rand(-9,9)));
            }
            // Chipped edges, fallen willow leaves and red maple leaves.
            for(int j=0;j<380;j++)
            {
                V p=new V(Rand(-6.93f,6.93f),.008f,Rand(-9.86f,9.86f));
                if(Math.Abs(p.x)<4 && j%4!=0) continue;
                V dir=Ring(Rand(0,6.28f)) * Rand(.034f,.093f);
                V axis=V.Cross(dir,Up);
                int tone=j%7==0 ? 0xca4923 : j%3==0 ? 0xc79b39 : 0x728044;
                for(int k=-1;k<=1;k++)
                    Tri(p,p+dir+axis*(k*.71f)+Up*.014f,p+dir*.52f+axis*(k*.54f-.31f),tone);
            }
            foreach(V c in Movement.Crates) Cargo(c);
            House(new V(-7.61f,0,4.85f),1);
            House(new V(9.1f,0,-8.3f),-1);
            Willow(new V(-7.75f,-.6f,9.2f),1);
            Willow(new V(9.1f,-.64f,6.3f),-1);
            Willow(new V(-9.35f,-.65f,-6.4f),1);
        }

        void Rail(V a,V b)
        {
            material=Fabric.Plain;
            V prev=a+Up*.78f;
            for(int j=1;j<=18;j++)
            {
                float t=j/18f;
                V p=a+(b-a)*t+Up*(.78f-1.12f*t*(1-t));
                Tube(prev,p,.036f,.036f,Tint(Rope,j%2==0?.79f:1),6);
                prev=p;
            }
        }
        void Tassel(V p,float size)
        {
            material=Fabric.Ribbon;
            Tube(p,p-Up*(size*.27f),.025f,.03f,0xad151e,6);
            Oval(p-Up*(.31f*size),.047f,.044f,.047f,0xfab446,7,4);
            for(int i=-1;i<=1;i++)
                Tube(p-Up*(.36f*size),p+new V(.062f*i,-1+Rand(0,.16f),Rand(-.08f,.08f))*size,.021f,.031f,0xd92029,5);
        }
        void Post(V p,bool lamp)
        {
            material=Fabric.Wood;
            Tube(p-Up,p+Up*.99f,.13f,.146f,Timber,10);
            Tube(p+Up*.988f,p+Up, .125f,.118f,0xbd9364,10);
            material=Fabric.Plain;
            for(int i=0;i<5;i++)
                Tube(p+Up*(.684f+i*.04f),p+Up*(.719f+i*.04f),.161f,.161f,Rope,10);
            if(lamp)
            {
                StreetLamp(p+Up*1.33f,.49f,false);
                material=Fabric.LanternFrame;
                Tube(p+Up*.958f,p+Up*1.021f,.163f,.186f,0xa47949,10);
            }
            else
            {
                V inner=(new V(-p.x,0,-p.z)).Unit;
                V cross=V.Cross(inner,Up);
                V knot=p+Up*.81f+inner*.183f;
                Tassel(knot,.58f);
                // Paired loops on the rope lashing, with a beaten brass bead.
                for(int s=-1;s<=1;s+=2)
                {
                    V a=knot;
                    for(int j=1;j<=10;j++)
                    {
                        float t=j*Pi*.2f;
                        V b=knot+(cross*s+Up*.78f)*(.051f*(1-Cos(t)))+(Up-cross*(.78f*s))*(.033f*Sin(t));
                        Tube(a,b,.014f,.014f,0xb01c26,4);
                        a=b;
                    }
                }
                material=Fabric.Metal;
                Oval(knot+inner*.026f,.028f,.027f,.028f,0xf1ab49,6,3);
            }
        }
        void Jar(V p,float h)
        {
            material=Fabric.Pot;
            float[] r={.23f,.33f,.38f,.35f,.245f,.245f,.28f,.29f,.22f};
            float[] y={0,.15f,.45f,.71f,.86f,.89f,.92f,.95f,1};
            for(int i=1;i<r.Length;i++)
                Tube(p+Up*(h*y[i-1]),p+Up*(h*y[i]),h*r[i-1],h*r[i],i>=7?0x3f2728:0x634139,16);
            Tube(p+Up*h,p+Up*(h*1.025f),h*.23f,h*.082f,0x59352a,16);
        }
        void Cargo(V p)
        {
            if(p.x<0)
            {
                Jar(p+Right*.12f,.99f); Jar(p-Right*.39f-North*.35f,.64f);
                Jar(p-Right*.34f+North*.31f,.54f);
                return;
            }
            material=Fabric.Wood;
            Box(p+Up*.42f,1.23f,.84f,1.22f,0x9b794a);
            for(int k=0;k<=4;k++)
            {
                float z=-.56f+.28f*k;
                Box(p+Up*.85f+North*z,1.27f,.068f,.25f,0x9c704a);
                Box(p+Up*(.09f+k*.18f),1.26f,.155f,1.25f,0x8b6143);
            }
            material=Fabric.Metal;
            for(int s=-1;s<=1;s+=2)
            {
                Box(p+Right*(s*.41f)+Up*.45f,.074f,.91f,1.28f,0x50372e);
                Box(p+North*(s*.45f)+Up*.45f,1.28f,.91f,.074f,0x62442b);
            }
            material=Fabric.Plain;
            V prev=p+Up*.94f;
            for(int j=1;j<=94;j++)
            {
                V knot=p+Up*.94f+Ring(j*.34f)*(.062f+j*.0037f);
                Tube(prev,knot,.021f,.021f,Rope,5);
                prev=knot;
            }
            Tassel(p+Up*.87f-North*.66f,.71f);
        }
        void House(V o,int sign,bool tiled=false)
        {
            V outward=Right*sign;
            material=Fabric.Wood;
            Box(o-Up*.37f,1.38f,.7f,7.8f,0x4e4b4c);
            bool near=!tiled && o.z>=-22 && o.z<=6 && Math.Abs(o.x)<11;
            if(near)
            {
                Box(o-outward*3.36f+Up*.79f,1.86f,3.31f,7.4f,0x543426);
                SupperRoom(o-North*1.83f,outward);
            }
            else Box(o-outward*2.18f+Up*.79f,4.22f,3.31f,7.4f,0x543426);
            for(int i=0;i<4;i++)
            {
                V a=o+North*(i*1.83f-3.66f);
                if(near && i==1)continue;
                Patch(a,a+North*1.83f,a+North*1.83f+Up*2.36f,a+Up*2.36f,0xffbd68,Fabric.Paper);
                Box(a+Up*1.25f,.2f,2.55f,.18f,Timber);
                Box(a+Up*.36f+North*.9f,.135f,.55f,1.79f,0x48251d);
                Box(a+Up*.69f+North*.9f,.163f,.078f,1.82f,0x89452b);
                Box(a+Up*1.48f+North*.9f+outward*.037f,.08f,1.61f,.071f,0x5c3021);
                Box(a+Up*2.245f+North*.9f,.13f,.088f,1.82f,0x512822);
                Box(a+Up*2.242f+outward*.176f,.67f,.116f,.304f,0x8b4930);
                Box(a+Up*2.142f+outward*.112f,.42f,.114f,.23f,0x59372a);
                for(int k=1;k<5;k++)Box(a+Up*.37f+North*(k*.36f),.166f,.519f,.032f,0x75442c);
                Box(a+Up*.17f+outward*.24f+North*.88f,.51f,.22f,1.78f,0x646064);
                if(i%2==0)
                {
                    V lamp=a+outward*(near?.837f:.64f)+North*(near?.282f:.1f)+Up*1.93f;
                    if(near)StreetLamp(lamp,.59f,true);
                    else Lamp(lamp,.59f);
                    Tube(lamp+Up*.31f,lamp+Up*(near?.54f:.84f),.023f,.023f,0x1d1821);
                    Tassel(lamp-Up*.37f,.47f);
                    material=Fabric.Wood;
                }
            }
            for(int i=0;i<3;i++) Box(o+Up*(2.32f+i*.11f),.45f,.099f,7.65f,Timber);
            for(int s=-1;s<=1;s+=2)
            {
                V wall=o+North*(s*3.72f);
                V ridge=o-outward*2+Up*4.04f+North*(s*3.384f);
                V eave=o-outward*2+Up*2.48f+North*(s*4.23f);
                if(!tiled)for(int j=0;j<8;j++)
                {
                    V a=eave+outward*(.77f*j-3.08f);
                    V b=a+outward*.775f;
                    Patch(a,b,ridge+outward*((j-3)*.19f),ridge+outward*((j-4)*.19f),0x8c6435,Fabric.Straw,0,0,.27f,1);
                    Patch(a-Up*.27f,b-Up*.27f,b,a,0x745435,Fabric.Straw,0,0,.5f,.25f);
                }
                if(near)CourtyardWall(wall,outward,s);
                else for(int j=0;j<2;j++)
                {
                    V a=wall-outward*(j*2.1f);
                    Patch(a,a-outward*2.09f,a-outward*2.09f+Up*2.41f,a+Up*2.41f,0xf8b050,Fabric.Paper);
                }
                Box(wall+Up*1.3f,.25f,2.6f,.22f,Timber);
            }
            if(tiled)
            {
                GiwaRoof(o-outward*2+Up*2.731f,4.23f,3.12f,1.63f,.52f,30,false,false,true);
                return;
            }
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<8;j++)
                {
                    float z=-4.23f+1.0575f*j;
                    V eave=o+Up*2.48f+outward*(-2+s*3.08f)+North*z;
                    V top=o+Up*4.04f-outward*2+North*(z*.8f);
                    Patch(eave,eave+North*1.058f,top+North*.847f,top,0x735235,Fabric.Straw,0,0,.48f,1);
                    Patch(eave-Up*.27f,eave+North*1.058f-Up*.27f,eave+North*1.058f,eave,0x654939,Fabric.Straw,0,.1f,.5f,.26f);
                    for(int k=0;k<4;k++)
                    {
                        V line=eave+North*(.264f*k)+Up*.02f;
                        Tube(line,top+North*(.211f*k),.016f,.016f,0x4d351d,4);
                    }
                    for(int k=0;k<34;k++)
                    {
                        V f=eave+North*Rand(0,1.05f);
                        Tri(f-Up*.19f+outward*(s*.018f),f+North*.046f-Up*.19f+outward*(s*.013f),f+outward*(s*.08f)-Up*Rand(.26f,.42f),0x8a6338);
                    }
                }
            }
            if(near)EaveDetail(o,outward);
            for(int i=0;i<5;i++)
            {
                float height=Rand(.51f,.94f);
                if(near)
                {
                    if(i==0 || i>2)Jar(o+outward*.39f+North*(i==0?-2.8f:i==3?1.08f:2.66f)+Up*.323f,height);
                }
                else Jar(o+outward*.38f+North*(i*1.33f-3.2f)+Up*.24f,height);
            }
        }
        void Willow(V root,int sign)
        {
            material=Fabric.Wood;
            Oval(root,1.26f,.58f,1.5f,0x59616a);
            bool riverside=(root.z> -11 && root.z<11) || root.z< -340;
            V split=root+new V(.31f*sign,3.13f,.27f);
            Tube(root,split,.54f,.32f,0x513b34,10);
            for(int j=0;j<7;j++)
            {
                V arm=split+Ring(j*2.39f)*Rand(1.55f,2.65f)+Up*Rand(.84f,1.65f);
                material=Fabric.Wood;
                Tube(split,arm,.24f,.083f,Timber);
                for(int i=0;i<6;i++)
                {
                    V end=arm+Ring(i*1.03f)*Rand(1.15f,2.2f)+Up*Rand(.1f,1.25f);
                    Tube(arm,end,.084f,.018f,Timber,5);
                    for(int j2=0;j2<(root.z>35?32:55);j2++)
                    {
                        V sprig=end+Ring(j2*2.4f)*Rand(0,1.39f)+Up*Rand(-.31f,.69f);
                        V edge=Ring(j2*4)*(riverside?.061f:.108f);
                        V tip=Ring(j2*2.4f)*.33f-Up*.32f;
                        Patch(sprig,sprig+tip*.49f+edge,sprig+tip,sprig+tip*.49f-edge,0x384c28,riverside?Fabric.WillowLeaf:Fabric.Leaf);
                    }
                    for(int b=0;b<(root.z>35?3:4);b++)
                    {
                        V last=end+Ring(b*1.58f)*Rand(.08f,.36f);
                        int steps=(int)Rand(9,27);
                        float phase=Rand(0,6);
                        for(int k=0;k<steps;k++)
                        {
                            V n=last+new V(.031f*Sin(phase+.36f*k),-.13f,.02f*Cos(phase+.39f*k));
                            V leaf=Ring(phase+k*2.65f)*Rand(.1f,.22f);
                            V across=V.Cross(Up,leaf)*(riverside?.167f:.31f);
                            V mid=n+leaf*.59f-Up*.08f;
                            int c=Tint(k%4==0?0x94a452:0x456944,Rand(.66f,1.13f));
                            if(riverside)
                            {
                                V endLeaf=n+leaf-Up*(.185f+.07f*Sin(phase+k));
                                Patch(last-across*.09f,last+across*.09f,mid+across,mid-across,c,Fabric.WillowLeaf,0,0,1,.44f);
                                Patch(mid-across,mid+across,endLeaf+across*.025f,endLeaf-across*.025f,c,Fabric.WillowLeaf,0,.44f,1,1);
                            }
                            else Patch(last,mid+across,n+leaf-Up*.205f,mid-across,c,Fabric.Leaf);
                            if(riverside)Patch(last-Right*.005f,last+Right*.005f,n+Right*.004f,n-Right*.004f,0x665936,Fabric.WillowLeaf);
                            else Tri(last-Right*.009f,last+Right*.009f,n,0x383f25);
                            last=n;
                        }
                    }
                }
            }
            Tassel(split-Right*.23f,1.32f);
        }
        void Reeds(V p)
        {
            if(p.z< -340)
            {
                // Low arching sedges at the well rather than tall river reeds.
                for(int i=0;i<18;i++)
                {
                    V d=Ring(i*2.4f),b=p+d*Rand(.045f,.29f);
                    V w=V.Cross(d,Up)*Rand(.008f,.017f);
                    float h=Rand(.18f,.55f);
                    V m=b+Up*h*.82f+d*.072f;
                    V tip=b+Up*h+d*(.21f+.092f*Cos(i));
                    int color=i%4==0?0x95a55e:0x68845d;
                    Patch(b-w,b+w,m+w*.62f,m-w*.62f,color,Fabric.Sedge,0,0,1,.64f);
                    Patch(m-w*.62f,m+w*.62f,tip+w*.014f,tip-w*.014f,color,Fabric.Sedge,0,.64f,1,1);
                }
                return;
            }
            material=Fabric.Leaf;
            for(int i=0;i<30;i++)
            {
                V baseP=p+Ring(i*2.4f)*Rand(.01f,.48f);
                V dir=Ring(i*5.7f), across=V.Cross(Up,dir);
                float h=Rand(1.04f,2.01f);
                V mid=baseP+Up*(h*.7f)+dir*.16f, tip=baseP+Up*h+dir*.46f;
                V w=across*(i%4==1?.009f:.021f);
                Quad(baseP-w,baseP+w,mid+w,mid-w,i%3==0?0x708047:0x506135);
                Tri(mid-w,mid+w,tip,i%3==0?0xc2ae73:0x819053);
                if(i%4!=1) continue;
                for(int k=0;k<13;k++)
                {
                    V v=tip+(dir+Up)*(.017f*k);
                    Tri(v,v+across*.04f,v+Up*Rand(.05f,.17f)+dir*.064f,0xf0debd);
                }
            }
        }
        void Lilies(V p)
        {
            material=Fabric.Leaf;
            for(int j=0;j<6;j++)
            {
                V f=p+Ring(j*2.4f)*Rand(.08f,.28f)+Up*Rand(.29f,.56f);
                Tube(p,f,.008f,.005f,0x657e2c,4);
                for(int k=0;k<9;k++)
                {
                    V d=Ring(k*Pi*2/9),s=V.Cross(d,Up);
                    V tip=f+d*.116f+Up*.024f;
                    Quad(f,f+d*.064f+s*.034f+Up*.08f,tip,f+d*.07f-s*.025f+Up*.066f,0xec3022);
                    Tri(f,f+s*.008f,f+d*.154f+Up*.093f,0xff7751);
                    Tri(p,p+s*.085f,p+d*.364f+Up*.147f,0x397645);
                }
            }
        }
        void Boat()
        {
            material=Fabric.Wood;
            V p=new V(0,-.59f,0);
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<20;j++)
                {
                    float x=(j-10)*.49f,x2=x+.49f;
                    V a=p+new V(x,.58f+.035f*x*x,s*(1.34f-.049f*x*x));
                    V b=p+new V(x2,.58f+.035f*x2*x2,s*(1.34f-.049f*x2*x2));
                    Patch(a-Up*1.1f,b-Up*1.1f,b,a,0x694333,Fabric.Wood);
                    Quad(a,b,b-North*(b.z-p.z),a-North*(a.z-p.z),0x69412d);
                    Tube(a+Up*.15f,b+Up*.15f,.084f,.084f,0xb27f52,7);
                    if(j%3==0) Tube(a-Up*.27f,a+Up*.24f,.062f,.07f,0x463334);
                }
                for(int j=-1;j<=1;j+=2)
                {
                    V pole=p+new V(j*1.02f-.66f,.4f,s*1.17f);
                    Tube(pole,pole+Up*2.34f,.056f,.046f,Timber);
                    Tassel(pole+Up*2.09f,.62f);
                    material=Fabric.Wood;
                }
            }
            for(int i=-8;i<8;i++)
            {
                V a=p+new V(-1.89f,2.92f-.011f*i*i,.181f*i);
                V b=p+new V(-1.89f,2.92f-.011f*(i+1)*(i+1),.181f*(i+1));
                Patch(a,a+Right*2.46f,b+Right*2.46f,b,0x826341,Fabric.Straw,0,(i+8)/16f,1,(i+9)/16f);
                for(int k=0;k<=4;k++) Tube(a+Right*(.615f*k),b+Right*(.615f*k),.036f,.036f,0x513726,5);
            }
            for(int s=-1;s<=1;s+=2)
            {
                V end=p+new V(s*4.9f,1.42f,0);
                Box(end-Up*.5f,.09f,1.04f,.334f,0x603f2f);
                Box(end+Up*.15f,.141f,.13f,.416f,0x935e3f);
            }
            V mast=p+new V(.39f,.46f,1.08f);
            Tube(mast,mast+Up*3.93f,.071f,.045f,Timber);
            for(int j=0;j<9;j++)
            {
                V a=mast+Up*3.7f+Right*(-.14f*j)+North*(.125f*Sin(j));
                V b=a-Right*.14f+North*(.125f*(Sin(j+1)-Sin(j)));
                float drape=.82f+.35f*Sin(j*.33f)+.125f*Cos(j*3);
                float next=.82f+.35f*Sin((j+1)*.33f)+.125f*Cos((j+1)*3);
                Patch(a-Up*drape,b-Up*next,b,a,j==0?0xa5412c:0xefe4d4,Fabric.Pennant,j/9f,0,(j+1)/9f,1);
                if(j==8)Tube(mast+Up*3.74f,b-Right*.13f+Up*.04f,.033f,.023f,0xb99560,5);
            }
            V lantern=p+new V(-1.58f,1.94f,-1.15f);
            Lamp(lantern,.54f);
            Lamp(p+new V(.33f,1.96f,1.13f),.52f);
        }
    }
}
