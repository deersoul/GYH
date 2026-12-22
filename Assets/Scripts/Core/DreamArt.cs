using System;
namespace GYH
{
    public sealed partial class Ferry
    {
        void OldHouseGate()
        {
            for(int s=-1;s<=1;s+=2)
            {
                V post=new V(2.53f*s,0,-541);
                material=Fabric.Wood;
                Tube(post,post+Up*3.62f,.23f,.18f,0x6c2d24,14);
                Box(post+Right*(s*4)+Up*1.13f,7.95f,2.26f,.5f,0xb29871);
                Lamp(post+Up*2.55f+North*.51f,.82f);
                GiwaRoof(post+Right*(s*4)+Up*2.24f,4.1f,.67f,.32f,.12f,28,false);
            }
            material=Fabric.Wood;
            Box(new V(0,3.33f,-541),6.72f,.4f,.62f,0x652825);
            GiwaRoof(new V(0,3.52f,-541),3.79f,1.43f,.9f,.41f,24);
        }
        void OldHouse()
        {
            for(int i=-17;i<17;i++)Meadow(new V(i,0,-501),new V(i+1,0,-501),new V(0,0,-573));
            V center=new V(0,0,-537);
            for(int i=0;i<50;i++)
            {
                V a=center+Ring(i*Pi/25)*48,b=center+Ring((i+1)*Pi/25)*48;
                Patch(a-Up*5,b-Up*5,b+Up*32,a+Up*32,0x253358,Fabric.Shore,i/15f,.46f,(i+1)/15f,.988f);
                if(Math.Abs(a.x)<12)continue;
                PineTree(new V(a.x*.41f,0,center.z+(a.z-center.z)*.83f),Rand(9,16));
            }
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<36;j++)
                {
                    V p=new V(s*(4.06f+.14f*Sin(j)),0,-505-j);
                    material=Fabric.Granite;
                    for(int k=0;k<3;k++)
                        Box(p+Up*(.16f+.303f*k)+North*(k%2*.25f),.58f,.297f,.979f,Tint(0x756961,Rand(.65f,1.24f)),Rand(-.036f,.036f));
                    Box(p+Up*.976f,.76f,.17f,1,0x293143);
                    for(int k=0;k<3;k++)Grass(p-Right*(s*Rand(.49f,1.62f))+North*Rand(0,1),k);
                    if(j%3==0)PineTree(p+Right*(s*Rand(2,6)),Rand(5,12));
                    if(j%7==3)Lamp(p+Up*1.41f,.66f);
                }
                House(new V(9.36f*s,0,-557),-s,true);
                House(new V(10.2f*s,0,-548),-s,false);
                for(int k=0;k<16;k++)
                {
                    V b=new V(s*Rand(5.6f,12),0,Rand(-574,-562));
                    PineTree(b,Rand(5,12));
                }
                for(int i=0;i<115;i++)Grass(new V(s*Rand(7.35f,9.32f),0,Rand(-562,-543)),i);
            }
            // Open room, paper lattice and the low family sleeping mat.
            V room=new V(6.29f,0,-561.31f);
            material=Fabric.Paper;
            Box(room+Up*1.54f,5.31f,3,.24f,0xebb776);
            material=Fabric.Wood;
            for(int i=-10;i<=10;i++)Box(room+Right*(i*.26f)+Up*1.59f+North*.16f,.042f,3,.06f,0x62382b);
            for(int j=0;j<14;j++)Box(room+Up*(.27f+j*.2f)+North*.16f,5.3f,.037f,.06f,0x6d3925);
            GiwaRoof(room+Up*3.04f,3.35f,2.2f,.95f,.48f,24);
            Box(room+North*1.43f,5.38f,.09f,3.16f,Timber);
            material=Fabric.Silk;
            Box(room+North*1.67f+Up*.07f,2.86f,.073f,1.92f,0x6a3448);
            Lamp(room+North*.52f-Right*1.86f+Up*.47f,.73f);
            V pond=new V(-10.31f,.093f,-552);
            material=Fabric.Granite;
            for(int j=0;j<38;j++)
            {
                V a=Ring(j*Pi/19);
                Oval(pond+new V(a.x*2.07f,0,a.z*2.83f),.37f,Rand(.15f,.36f),.45f,0x515663);
            }
            Patch(pond-Right*2-North*2.67f,pond+Right*2-North*2.67f,pond+Right*2+North*2.67f,pond-Right*2+North*2.67f,0x27667e,Fabric.Water);
            Willow(pond-Right*1.95f,-1);
            for(int j=-10;j<=10;j++)
            {
                V p=new V(j*1.15f,0,-566.6f-.67f*Sin(j*.55f));
                material=Fabric.Granite;
                for(int k=0;k<5;k++)Box(p+Up*(k*.31f+.16f)+Right*(k%2*.43f),1.15f,.305f,.79f,Tint(0x675f63,Rand(.68f,1.14f)));
                Box(p+Up*1.61f,1.17f,.17f,.97f,0x2a3147);
                if(j%5==0)Lamp(p+Up*2,.69f);
            }
            V tree=DreamGarden.Plum-North*1.64f-Right*1.28f;
            material=Fabric.Wood;
            Tube(tree,tree+Up*2.28f+Right*.43f,.52f,.32f,0x44232b,15);
            for(int i=0;i<13;i++)
            {
                V dir=Ring(i*2.4f);
                V elbow=tree+dir*Rand(1,2.68f)+Up*Rand(2.7f,4.38f),tip=elbow+dir*Rand(1.42f,3.75f)+Up*Rand(.11f,1.32f);
                material=Fabric.Wood;
                Tube(tree+Up*1.9f+Right*.36f,elbow,.225f,.133f,0x48232c);
                Tube(elbow,tip,.145f,.036f,0x432227);
                for(int j=0;j<9;j++)
                {
                    V a=elbow+(tip-elbow)*(j/9f);
                    V b=a+Ring(j*2.4f)*Rand(.63f,1.69f)+Up*Rand(.19f,1.23f);
                    material=Fabric.Wood;
                    Tube(a,b,.05f,.009f,0x48232c,5);
                    material=Fabric.Plain;
                    for(int k=0;k<12;k++)
                    {
                        V p=b+Ring(k*2.4f)*Rand(.01f,.65f)+Up*Rand(-.22f,.2f);
                        V r=Ring(k*.59f)*.079f;
                        V u=Up*.082f+Ring(k*.59f+1.57f)*.049f;
                        for(int flower=0;flower<5;flower++)
                        {
                            float petal=flower*Pi*.4f;
                            V d=r*Sin(petal)+u*Cos(petal),w=(r*Cos(petal)-u*Sin(petal))*.56f;
                            Quad(p,p+d+w,p+d*1.76f,p+d-w,flower%2==0?0xffcdda:k%3==0?0xda557c:0xf38bad);
                        }
                    }
                }
            }
            for(int i=0;i<270;i++)
            {
                V p=DreamGarden.Plum+North*2.92f+Ring(i*2.4f)*Rand(.4f,7.2f)+Up*.027f;
                material=Fabric.Plain;
                Quad(p-Right*.054f,p+North*.034f,p+Right*.051f,p-North*.034f,i%2==0?0xe76779:0xffc5a9);
            }
        }
    }
    public sealed class DreamArt:Shapes
    {
        public enum Part { Shoes, Comb, Pillow, Pin, Crown, Fog, Ring, Petals }
        void Blossom(V p,float r)
        {
            for(int j=0;j<5;j++)Oval(p+(Right*Sin(j*Pi*.4f)+Up*Cos(j*Pi*.4f))*r,r*.8f,r*.79f,r*.33f,0xffdcdb,8,4);
            Oval(p+North*(r*.36f),r*.47f,r*.47f,r*.33f,0xffb350);
        }
        public DreamArt(Part part)
        {
            if(part==Part.Crown)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    for(int j=0;j<11;j++)
                    {
                        material=Fabric.Hair;
                        V a=new V(s*.18f,1.23f,-.09f);
                        for(int k=1;k<=11;k++)
                        {
                            float u=k/11f;
                            V b=new V(s*(.18f+u*(.46f+j*.053f)+.073f*Sin(u*8+j)),1.23f+.4f*Sin(u*3.52f)+u*(.82f-j*.171f),-.12f-u*.39f);
                            Tube(a,b,(12-k)*.0067f,(11.1f-k)*.0067f,j%4==0?0x571731:0x221729,6);
                            a=b;
                        }
                    }
                    for(int j=0;j<2;j++)
                    {
                        V face=new V(s*(.34f+j*.255f),1.49f-j*.184f,.127f-j*.19f);
                        material=Fabric.Ivory;
                        Oval(face,.113f,.189f,.099f,0xa59789,22,12);
                        material=Fabric.Plain;
                        Oval(face-Up*.069f+North*.093f,.018f,.049f,.009f,0x260d22);
                        for(int eye=-1;eye<=1;eye+=2)
                        {
                            V p=face+Right*(eye*.048f)+Up*.031f+North*.094f;
                            Tube(p-Right*(eye*.028f),p+Right*(eye*.037f)+Up*.023f,.012f,.002f,0x270f20);
                            Tube(p+Up*.036f-Right*(eye*.028f),p+Right*(eye*.034f)+Up*.062f,.006f,.001f,0x4c2a2f);
                            Oval(p,.017f,.007f,.008f,0xc81e24);
                            Tube(face+Up*.041f+North*.091f,face-Up*.022f+North*.109f,.004f,.013f,0xaa9987);
                            Tube(p,p-Up*.069f,.008f,.002f,0x9a203b,5);
                        }
                        material=Fabric.Ribbon;
                        for(int k=0;k<4;k++)
                        {
                            V a=face-Right*(.047f-k*.032f)-Up*.166f;
                            Tube(a,a-Up*(.33f+.21f*Sin(k*4)) , .012f,.003f,0xb72539,5);
                        }
                    }
                }
                material=Fabric.Metal;
                for(int j=0;j<53;j++)
                {
                    V a=new V(.507f*Sin(j*.098f-2.6f),1.484f+.507f*Cos(j*.098f-2.6f),-.28f);
                    Tube(a,a+new V(.05f*Cos(j*.098f-2.55f),-.05f*Sin(j*.098f-2.55f),0),.013f,.012f,0xc79359,6);
                }
                return;
            }
            if(part==Part.Fog)
            {
                for(int j=0;j<84;j++)
                {
                    V a=Ring(j*Pi/42),b=Ring((j+1)*Pi/42);
                    material=Fabric.Plain;
                    Tri(new V(),a*Encounter.InkRadius,b*Encounter.InkRadius,0x351339);
                    material=Fabric.Spirit;
                    Tube(a*Encounter.InkRadius,b*Encounter.InkRadius,.017f,.017f,0xe059b1,5);
                    V p=a*(2.3f*Sin(j*14));
                    Tube(p,p+Up*(.29f+.23f*Sin(32*j))+b*.19f,.033f,.002f,0x974087,5);
                }
                return;
            }
            if(part==Part.Petals)
            {
                for(int j=0;j<106;j++)
                {
                    V p=Ring(j*2.4f)*(2.5f+2.31f*Sin(j*.33f))+Up*(j*.046f);
                    Oval(p,.036f,.014f,.024f,j%2==0?0xffbbae:0xe76a81,5,2);
                }
                return;
            }
            if(part==Part.Ring)
            {
                material=Fabric.Spirit;
                for(int j=0;j<32;j++)
                    Tube(Ring(j*Pi/16)*.19f,Ring((j+1)*Pi/16)*.19f,.033f,.033f,0x71f5ba,7);
                return;
            }
            if(part==Part.Pin)
            {
                material=Fabric.Metal;
                Tube(new V(-.19f,.042f,-.085f),new V(.195f,.081f,-.085f),.005f,.009f,0xd8e7ed);
                Blossom(new V(.17f,.079f,-.079f),.023f);
                for(int i=0;i<7;i++)Oval(new V(.185f,.063f-i*.015f,-.075f),.007f,.009f,.007f,0x95ded9);
                return;
            }
            material=Fabric.Silk;
            if(part==Part.Shoes)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    V p=new V(s*.118f,.065f,.02f);
                    Oval(p,.092f,.066f,.194f,0xa92238,16,7);
                    Oval(p+Up*.044f-North*.038f,.065f,.028f,.133f,0x3e1d25,16,6);
                    Blossom(p+Up*.044f+North*.155f-Right*(s*.041f),.026f);
                }
            }
            if(part==Part.Comb)
            {
                material=Fabric.Wood;
                Box(Up*.26f,.7f,.52f,.46f,0x49261b);
                Oval(Up*.57f,.217f,.076f,.045f,0xdb8c4d,22,8);
                for(int j=-10;j<=10;j++)Tube(new V(j*.018f,.56f,.03f),new V(j*.018f,.504f,.14f),.008f,.004f,0xffcd85,5);
                Blossom(Up*.601f+North*.052f,.025f);
            }
            if(part==Part.Pillow)
            {
                V p=Up*.224f;
                Tube(p-Right*.38f,p+Right*.38f,.15f,.15f,0x38938d,24);
                for(int s=-1;s<=1;s+=2)
                    Tube(p+Right*(s*.317f),p+Right*(s*.398f),.152f,.153f,0xeeb071,24);
                for(int i=-2;i<=2;i++)Blossom(p+Right*(i*.113f)+North*.148f,.024f);
            }
        }
    }
}
