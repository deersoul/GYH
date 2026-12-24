namespace GYH
{
    public sealed partial class Ferry
    {
        void FallenCourt()
        {
            // Inlaid stone court, below the height of the combat indicators.
            V center=Ruins.Court;
            for(int j=0;j<8;j++)
            {
                int count=(j+1)*8;
                float inner=j*.833f+.011f,outer=(j+1)*.833f-.012f;
                for(int i=0;i<count;i++)
                {
                    float a=(i+j*.37f)*2*Pi/count,b=a+2*Pi/count-.004f;
                    float y=.014f+.005f*Sin(i*7+j);
                    V p=center+Up*y;
                    Patch(p+Ring(a)*inner,p+Ring(a)*outer,p+Ring(b)*outer,p+Ring(b)*inner,
                        Tint(j%3==1?0x536271:0x475768,.88f+.108f*Cos(39*i+j)),Fabric.Flagstone);
                }
            }
            material=Fabric.Plain;
            for(int j=0;j<144;j++)
            {
                float a=j*Pi/72,b=(j+1)*Pi/72;
                V p=center+Up*.03f;
                for(int m=0;m<3;m++)
                {
                    float r=m==0?6.26f:m==1?6.39f:1.49f;
                    Quad(p+Ring(a)*r,p+Ring(b)*r,p+Ring(b)*(r+.023f),p+Ring(a)*(r+.023f),0xc39355);
                }
                float u=1.54f+3.13f*Sin((j%12)*Pi/12),v=1.54f+3.13f*Sin((j%12+1)*Pi/12);
                Quad(p+Ring(a)*u,p+Ring(b)*v,p+Ring(b)*(v+.057f),p+Ring(a)*(u+.057f),0x968259);
            }
            for(int s=-1;s<=1;s+=2)
            {
                // Seated stone guardians face the approach from either side of the doors.
                V statue=Ruins.Door+Right*(6.29f*s)+North*1.12f;
                material=Fabric.Granite;
                for(int j=0;j<4;j++)
                    Box(statue+Up*(.11f+.215f*j),3.26f-j*.18f,.21f,2.56f-j*.18f,0x5f6367);
                Oval(statue+Up*1.16f,1.37f,.46f,.94f,0x677479,24,9);
                Oval(statue+Up*2.03f,.81f,1.06f,.62f,0x737b78,22,12);
                Oval(statue+Up*3.28f,.544f,.678f,.541f,0x999c8d,26,17);
                Oval(statue+Up*3.65f,.567f,.457f,.543f,0x555f61,21,9);
                Oval(statue+Up*4.03f,.236f,.234f,.226f,0x5b7165,12,7);
                V face=statue+Up*3.26f+North*.51f;
                // Falling robe folds, stone beads and a bronze nimbus.
                for(int i=0;i<25;i++)
                {
                    float a=(i/24f-.5f)*2.51f;
                    Oval(statue+new V(.559f*Sin(a),2.71f-.62f*Cos(a),.616f*Cos(a)),.061f,.062f,.059f,0x423e41,7,4);
                }
                for(int j=0;j<4;j++)
                {
                    V p=statue+new V(-.646f,2.51f-j*.154f,.335f);
                    for(int i=1;i<=14;i++)
                    {
                        float u=i/14f;
                        float a=(u-.5f)*2.18f;
                        V q=statue+new V(.729f*Sin(a),2.51f-j*.154f-.423f*Sin(u*Pi)+.38f*u,.69f*Cos(a));
                        Tube(p,q,.044f,.042f,0x737c78,6);p=q;
                    }
                }
                material=Fabric.Metal;
                V disk=statue+Up*3.22f-North*.652f;
                for(int i=0;i<60;i++)
                {
                    float a=i*Pi/30,b=(i+1)*Pi/30;
                    V u=Right*Sin(a)+Up*Cos(a),v=Right*Sin(b)+Up*Cos(b);
                    Quad(disk+u*1.058f,disk+v*1.058f,disk+v*1.25f,disk+u*1.25f,0x594938);
                    Tube(disk+u*1.243f,disk+v*1.243f,.017f,.017f,0xb99b68,5);
                    if(i%2==0)Oval(disk+u*1.159f+North*.028f,.035f,.035f,.025f,0xb58749,7,4);
                }
                material=Fabric.Granite;
                Tube(face+Up*.109f,face-Up*.136f+North*.071f,.043f,.084f,0x9a9985,10);
                Oval(face-Up*.245f,.119f,.022f,.034f,0x484b45,12,6);
                for(int d=-1;d<=1;d+=2)
                {
                    V x=Right*d;
                    Oval(face+x*.177f+Up*.024f,.123f,.02f,.02f,0x404949,12,6);
                    Oval(face+x*.17f+Up*.104f,.142f,.037f,.042f,0x747a71,10,4);
                    Oval(statue+x*.522f+Up*3.18f,.097f,.28f,.103f,0x8e9586,11,7);
                    V elbow=statue+x*.826f+Up*1.59f+North*.29f;
                    Tube(statue+x*.49f+Up*2.48f,elbow,.311f,.23f,0x6a797d,14);
                    Oval(elbow,.24f,.24f,.246f,0x6d7677,14,6);
                    Tube(elbow,statue+x*.13f+Up*1.63f+North*.763f,.249f,.126f,0x7f8783,14);
                    Oval(statue+x*.124f+Up*1.67f+North*.774f,.175f,.113f,.14f,0x929588,13,6);
                }
                for(int j=0;j<26;j++)
                {
                    float a=j*Pi/13;
                    Oval(statue+Up*.87f+new V(1.28f*Sin(a),0,.904f*Cos(a)),.154f,.214f,.134f,0x838678,8,4);
                }
                for(int j=0;j<5;j++)
                {
                    V candle=statue+North*1.363f+Right*((j-2)*.31f);
                    float h=.23f+.114f*Cos(j*7);
                    material=Fabric.Plain;
                    Tube(candle,candle+Up*h,.068f,.065f,0xdbb478,9);
                    material=Fabric.Light;
                    Oval(candle+Up*(h+.066f),.029f,.075f,.029f,0xff9327,8,5);
                }
                material=Fabric.Granite;
                for(int j=0;j<17;j++)
                {
                    V p=statue+new V(s*(j-.7f)*.29f,0,1.48f+.46f*Cos(j*4));
                    Oval(p,.25f,.138f+.107f*Sin(j),.24f,0x5a655a,8,4);
                    if(j%4==0)Lilies(p+North*.21f);
                }
                // A broken tiled wall with moss, knotted cloth and votive lanterns.
                for(int j=0;j<9;j++)
                {
                    V p=Ruins.Door+Right*(s*(4+j))+Up*2.92f;
                    if(j==6 || j==7 && s<0)continue;
                    material=Fabric.Wood;
                    Box(p,1.01f,.14f,1.23f,0x613d36);
                    material=Fabric.Granite;
                    for(int k=-2;k<=2;k++)
                    {
                        V top=p+Right*(.201f*k)+Up*.376f;
                        Tube(top,top+North*.77f-Up*.244f,.102f,.101f,0x424e5c,7);
                    }
                }
                for(int i=0;i<11;i++)
                {
                    V p=new V(s*(11.56f+.43f*Sin(i*2)),.03f,-237-i*3.41f);
                    material=Fabric.Granite;
                    for(int j=0;j<4;j++)
                    {
                        V d=new V(Cos(j*2)*.72f,.091f,.56f*j);
                        Box(p+d,.71f,.19f,.38f,0x707b7f,i+j);
                        Oval(p+d+Up*.119f,.279f,.054f,.211f,0x466048,7,3);
                    }
                    if(i%3==1)StreetLamp(p+Up*.75f,.215f,false);
                }
                for(int i=0;i<6;i++)
                    Bamboo(new V(s*(11.61f+.72f*Sin(i)),0,-239-i*4.9f),5+.39f*i,23+i,false);
            }
            foreach(V foot in Ruins.Stones)
            {
                for(int j=0;j<14;j++)
                {
                    V p=foot+Ring(j*2.39f)*(1.03f+.23f*Cos(j*7));
                    material=Fabric.Granite;
                    Oval(p,.21f,.093f,.17f,0x596358,8,4);
                    if(j%3==0 && p.z<foot.z+.12f)Lilies(p);
                }
            }
        }
    }

    public sealed partial class TempleArt
    {
        void GateRelief()
        {
            for(int s=-1;s<=1;s+=2)
            {
                V side=Right*s;
                V pivot=Up*4.63f+North*.837f+side*1.77f;
                material=Fabric.Metal;
                for(int n=0;n<12;n++)
                {
                    float a=n*Pi/6;
                    V dir=Up*Cos(a)+Right*Sin(a);
                    Tube(pivot+dir*.067f,pivot+dir*.244f,.044f,.006f,Gold,5);
                }
                material=Fabric.Wood;
                for(int i=0;i<8;i++)
                {
                    V beam=side*(i*.53f+.266f)+Up*5.16f;
                    Box(beam,.18f,.175f,3.35f,0x246756);
                    Box(beam+North*1.681f,.135f,.11f,.031f,0xdeae72);
                }
                for(int j=0;j<3;j++)
                {
                    V a=side*(2.45f+j*.249f)+Up*(4.16f-.062f*j)+North*.654f;
                    int color=j==1?0xa21e19:0x802128;
                    for(int k=0;k<12;k++)
                    {
                        V b=a-Up*.139f+side*(.063f*Sin(k*.47f+j)) +North*(.029f*Cos(k+j));
                        Quad(a-side*.072f,a+side*.072f,b+side*.072f,b-side*.072f,k==9?Gold:color);
                        a=b;
                    }
                }
            }
        }
    }
}
