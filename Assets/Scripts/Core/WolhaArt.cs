using System;

namespace GYH
{
    public sealed partial class Ferry
    {
        // The street, tree and well are shared. Only the occupied and ruined facades swap.
        void WolhaScenery(int layer)
        {
            if(layer==4)
            {
                for(int row=0;row<3;row++)
                for(int i=0;i<32;i++)
                {
                    V a=new V(-8+i*.5f,4.48f-.76f*Sin(i*Pi/32),-459-row*9);
                    Tube(a,a+Right*.5f+Up*(.76f*(Sin(i*Pi/32)-Sin((i+1)*Pi/32))),.017f,.017f,Rope,4);
                    if(i%4==2)Lamp(a-Up*.33f,.48f);
                }
                return;
            }
            if(layer==1)
            {
                for(int j=-24;j<24;j++)Meadow(new V(j,0,-416),new V(j+1,0,-416),new V(0,0,-491));
                for(int i=0;i<32;i++)
                {
                    V p=new V((i%2==0?1:-1)*(5+Rand(0,3)),0,-420-i);
                    PineTree(p,Rand(6,11));
                    if(i%5==0)Lamp(new V(i%2==0?3.72f:-3.72f,1.68f,p.z),.65f);
                    for(int k=0;k<6;k++)Grass(p+Ring(k)*1.26f,k);
                }
                V center=new V(0,0,-452);
                for(int i=0;i<52;i++)
                {
                    V a=center+Ring(i*Pi/26)*52,b=center+Ring((i+1)*Pi/26)*52;
                    Patch(a-Up*4,b-Up*4,b+Up*32,a+Up*32,0x213753,Fabric.Shore,i/18f,0,(i+1)/18f,1);
                    if(Math.Abs(a.x)<13)continue;
                    material=Fabric.Granite;
                    Oval(center+Ring(i*Pi/26)*32,6,Rand(4,11),7,0x2e3d54,8,4);
                    PineTree(center+Ring(i*Pi/26)*Rand(21,26),Rand(6,14));
                }
                for(int j=0;j<460;j++)
                {
                    V p=new V(Rand(-16,16),0,Rand(-486,-446));
                    if(Math.Abs(p.x)>4.3f && (p-Wolha.Court).Length>7)Grass(p,j);
                }
                V tree=Wolha.Tree;
                material=Fabric.Wood;
                Tube(tree,tree+Up*3.7f-Right*.42f,1.22f,.68f,0x493133,16);
                for(int i=0;i<14;i++)
                {
                    V r=Ring(i*2.4f);
                    Tube(tree+r*1.83f,tree+r*.51f+Up*1.65f,.22f,.39f,0x513230);
                    V p=tree+Up*2.52f-Right*.3f;
                    V elbow=p+r*Rand(1.3f,2.9f)+Up*Rand(1.15f,3.29f);
                    V tip=elbow+r*Rand(1.7f,3.24f)+Up*Rand(.3f,1.41f);
                    material=Fabric.Wood;
                    Tube(p,elbow,.46f,.215f,0x543732,9);Tube(elbow,tip,.22f,.073f,0x483131);
                    if(i%2==0)
                    {
                        Tube(tip,tip-Up*1.37f,.014f,.014f,Rope);
                        Lamp(tip-Up*1.47f,.49f);
                    }
                    material=Fabric.Leaf;
                    for(int k=0;k<15;k++)
                        Oval(tip+Ring(k*2.4f)*Rand(.15f,2.46f)+Up*Rand(.08f,1.73f),1.32f,.68f,1.19f,
                            k%3==0?0x922139:k%3==1?0xcf4d27:0x742234,7,4);
                }
                for(int i=0;i<42;i++)
                {
                    V a=tree+Ring(i*Pi/21)*1.12f+Up*1.98f,b=tree+Ring((i+1)*Pi/21)*1.12f+Up*1.98f;
                    Tube(a,b,.044f,.044f,Rope,6);
                    if(i%2==0)
                    {
                        material=Fabric.Ribbon;
                        Quad(a,b,b-Up*.59f,a-Up*.61f,i%4==0?0xeecc9c:0xc92d30);
                    }
                }
                for(int i=0;i<470;i++)
                {
                    V p=tree+Ring(i*2.399f)*Rand(1.3f,9.6f)+North*Rand(.51f,6.28f);
                    V a=Ring(i)*.096f,b=Ring(i+1.55f)*.047f;
                    material=Fabric.Plain;
                    Quad(p+a+Up*.016f,p+b+Up*.022f,p-a+Up*.035f,p-b+Up*.023f,i%3==0?0x923022:0xc46c35);
                }
                V well=Wolha.Clues[2];
                material=Fabric.Granite;
                for(int j=0;j<4;j++)for(int i=0;i<15;i++)
                {
                    float angle=(i+j*.5f)*Pi*2/15;
                    Box(well+Ring(angle)*.83f+Up*(.108f+j*.212f),.36f,.203f,.27f,j==3?0x948d83:0x575667,angle);
                }
                material=Fabric.Jade;
                Oval(well+Up*.53f,.86f,.04f,.86f,0x266477,21,3);
                material=Fabric.Wood;
                V swing=Wolha.Clues[1];
                for(int s=-1;s<=1;s+=2)
                {
                    Tube(swing+Right*(s*1.31f),swing+Up*3.25f+Right*s,.135f,.106f,0x553b29);
                    Tube(Wolha.Clues[0]+North*(s*2.8f),Wolha.Clues[0]+North*(s*2.8f)+Up*2.58f,.087f,.069f,Timber);
                }
                Tube(swing+Up*3.07f-Right*1.48f,swing+Up*3.07f+Right*1.48f,.134f,.122f,Timber);
                for(int j=0;j<24;j++)
                {
                    V p=Wolha.Clues[0]+North*(j*.2333f-2.8f)+Up*(2.38f-.36f*Sin(j*Pi/24));
                    Tube(p,p+North*.234f+Up*(.36f*(Sin(j*Pi/24)-Sin((j+1)*Pi/24))),.017f,.017f,Rope,5);
                }
                return;
            }
            bool past=layer==2;
            for(int s=-1;s<=1;s+=2)
            for(int j=0;j<3;j++)
            {
                V basePt=new V(s*(j==2?11.83f:8.98f),0,-456-j*10);
                if(past)House(basePt,-s,j==2);
                else
                {
                    material=Fabric.Granite;
                    Box(basePt+Right*(s*2),4.7f,.36f,7.63f,0x525160);
                    material=Fabric.Wood;
                    for(int i=0;i<5;i++)
                    {
                        V a=basePt+North*(i*1.79f-3.58f);
                        Tube(a,a+Up*Rand(1.7f,3.28f)+Right*Rand(-.23f,.23f),.138f,.102f,0x3c3032);
                        if(i==4)continue;
                        for(int k=0;k<6;k++)
                        {
                            float height=Rand(.32f,2.47f);
                            Box(a+North*(k*.297f+.16f)+Up*(height*.5f),.08f,height,.268f,0x493637);
                        }
                        V edge=a-Right*s*.53f+Up*(1.88f+.62f*Sin(i*j+s));
                        V ridge=a+Right*s*2.9f+Up*Rand(2.03f,3.39f);
                        Patch(edge,edge+North*1.84f,ridge+North*1.84f,ridge,0x493f32,Fabric.Straw);
                        Tube(edge,edge+North*1.84f,.1f,.079f,0x362429);
                        for(int k=0;k<7;k++)
                        {
                            V rubble=a+North*Rand(0,1.78f)-Right*s*Rand(.41f,1.42f);
                            Oval(rubble,.36f,Rand(.18f,.48f),.28f,0x453f42,6,3);
                            Grass(rubble,k);
                        }
                        material=Fabric.Wood;
                    }
                }
                V pole=basePt-Right*(1.46f*s)-North*3;
                Tube(pole,pole+Up*2.92f,.087f,.078f,0x563328);
                Tube(pole+Up*2.76f,pole+Up*2.76f-Right*s*.85f,.056f,.046f,Timber);
                if(past)Lamp(pole+Up*2.31f-Right*s*.67f,.67f);
            }
            if(past)
            {
                for(int i=0;i<6;i++)
                {
                    V a=Wolha.Clues[0]+North*(i*.79f-2.35f)+Up*(2.34f-.32f*Sin(i*.56f));
                    for(int j=0;j<8;j++)
                    {
                        V b=a+North*(j*.079f)+Right*(.05f*Sin(2*j)),c=a+North*((j+1)*.079f)+Right*(.05f*Sin(2*j+2));
                        Patch(b,c,c-Up*1.16f,b-Up*1.16f,i%3==0?0xa73235:i%3==1?0x43758a:0xf1dbbb,Fabric.Silk);
                    }
                }
                // A child's embroidered hair ribbon, hanging among the drying bolts.
                V ribbon=Wolha.Clues[0]+Up*2.05f-North*.42f-Right*.1f;
                material=Fabric.Ribbon;
                Quad(ribbon,ribbon+North*.146f,ribbon+North*.146f-Up*1.32f,ribbon-Up*1.32f,0xd52524);
                for(int i=0;i<6;i++)
                {
                    float a=i*Pi/3;
                    Oval(ribbon+North*(.073f+.039f*Cos(a))-Right*.012f-Up*(1.22f+.039f*Sin(a)),.009f,.018f,.018f,0xf5ce7f,6,3);
                }
            }
            else for(int i=0;i<375;i++)
            {
                V p=new V(Rand(-8,8),0,Rand(-469,-451));
                if(Math.Abs(p.x)>2.55f)Grass(p,i);
            }
        }
    }

    public sealed class WolhaArt:Shapes
    {
        public enum Piece { Swing,Book,Faceless,Judge,Pool,Brush,Gate }
        public WolhaArt(Piece part)
        {
            switch(part)
            {
                case Piece.Swing:
                    material=Fabric.Wood;
                    Box(Up*(-2.42f),1.22f,.085f,.48f,0x9a6239);
                    for(int s=-1;s<=1;s+=2)Tube(Right*(s*.51f),Right*(s*.51f)-Up*2.5f,.027f,.027f,0xcca679);
                    break;
                case Piece.Book:
                    material=Fabric.Silk;
                    Box(Up*.12f,.81f,.15f,1,0x224254);
                    Box(Up*.115f,.805f,.105f,.984f,0xecc789);
                    Box(Up*.205f-Right*.218f-North*.135f,.16f,.017f,.53f,0xffdda7);
                    for(int i=0;i<7;i++)Box(Up*.22f-Right*.218f-North*(i*.07f-.07f),.074f,.008f,.029f,0x381812);
                    for(int i=0;i<9;i++)Box(Up*.121f+Right*.35f+North*(i*.11f-.44f),.134f,.174f,.018f,0xdba54b);
                    break;
                case Piece.Pool:
                    material=Fabric.Plain;
                    for(int i=0;i<72;i++)
                    {
                        V d=Ring(i*Pi/36),e=Ring((i+1)*Pi/36);
                        Tri(new V(),d*Encounter.InkRadius,e*Encounter.InkRadius,0x110b21);
                        Tube(d*Encounter.InkRadius,e*Encounter.InkRadius,.025f,.025f,0xc03035,5);
                        Oval(d*(2.48f+.15f*Sin(i*9)),.09f,.019f,.12f,0x130f1c,5,2);
                    }
                    break;
                case Piece.Gate:
                    material=Fabric.Wood;
                    for(int s=-1;s<=1;s+=2)
                    {
                        V p=North*(2.24f*s);
                        Tube(p,p+Up*3.4f,.14f,.12f,0x582226);
                        Lamp(p+Up*2.48f+Right*.3f,.61f);
                    }
                    Tube(Up*3.21f-North*2.8f,Up*3.21f+North*2.8f,.13f,.13f,0x832c2a);
                    break;
                case Piece.Brush:
                    material=Fabric.Wood;
                    Tube(Up*(-.95f),Up*1.45f,.072f,.064f,0x8b301f,14);
                    material=Fabric.Metal;
                    for(int i=0;i<4;i++)Tube(Up*(.97f+i*.134f),Up*(1.03f+i*.134f),.09f,.09f,0xc38846,14);
                    material=Fabric.Hair;
                    Tube(Up*1.45f,Up*1.74f,.122f,.171f,0xcaaa84,16);
                    Tube(Up*1.74f,Up*2.15f-Right*.098f,.171f,.008f,0x180e20,16);
                    break;
                default: Apparition(part==Piece.Judge);break;
            }
        }
        void Apparition(bool boss)
        {
            int coat=boss?0x191424:0x37424d,edge=boss?0xca9654:0x627c82;
            material=Fabric.Silk;
            for(int i=0;i<48;i++)
            {
                float a=i*Pi/24,b=(i+1)*Pi/24;
                V u=Ring(a),v=Ring(b);
                float w=.56f+.061f*Cos(i*Pi),h=.56f+.061f*Cos((i+1)*Pi);
                V l=u*w+Up*(.16f+.079f*Sin(i*7)),r=v*h+Up*(.16f+.079f*Sin((i+1)*7));
                V left=u*.216f+Up*.951f,right=v*.216f+Up*.951f;
                Quad(l,r,right,left,i%4==0?0x241e32:coat);
                Quad(l,r,r+Up*.021f,l+Up*.021f,edge);
                Quad(left,right,v*.291f+Up*1.42f,u*.291f+Up*1.42f,coat);
            }
            for(int side=-1;side<=1;side+=2)
            {
                V x=Right*side;
                V shoulder=Up*1.38f+x*.227f;
                V wrist=Up*(boss && side==1?1.25f:.91f)+x*.534f+North*.291f;
                material=Fabric.Silk;
                Tube(shoulder,wrist,.155f,.177f,coat,18);
                Tube(wrist,wrist+North*.04f,.182f,.183f,edge,18);
                Tube(wrist+North*.041f,wrist+North*.047f,.162f,.16f,0x170f1f,18);
                for(int k=0;k<8;k++)
                {
                    V pleat=x*(k*.04f-.14f)+North*.01f;
                    V rim=wrist+pleat-Up*.09f;
                    V end=rim+x*.028f-Up*(.395f+.059f*Cos(k*.78f))-North*.074f;
                    Quad(rim,rim+x*.043f,end+x*.044f,end,k%2==0?coat:0x251b2e);
                    Quad(end,end+x*.044f,end+x*.044f+Up*.021f,end+Up*.021f,edge);
                }
                if(boss)
                {
                    V neck=Up*1.447f+x*.129f+North*.234f,breast=Up*1.09f-x*.084f+North*.256f;
                    Tube(neck,breast,.032f,.026f,0x90232a,12);
                    Tube(neck+x*.034f,breast+x*.037f,.009f,.01f,0xe2ad5a,8);
                    for(int j=0;j<15;j++)
                    {
                        float t=j/14f;
                        Oval(x*(.29f*(1-t))+North*(.198f+.117f*t)+Up*(1.173f+.19f*(1-t)*(1-t)),
                            .023f,.023f,.022f,j%3==0?0xd5a048:0x831722,7,4);
                    }
                }
                Tube(shoulder+Up*.02f,Up*1.043f-x*.144f+North*.21f,.05f,.041f,boss?0x842336:0x9e927e);
                V hand=wrist+North*.134f;
                material=Fabric.Plain;
                Oval(hand,.068f,.093f,.123f,0x675769,11,6);
                for(int j=0;j<4;j++)
                {
                    V p=hand+Up*(j*.029f-.04f)+North*.061f;
                    Tube(p,p+North*.118f-x*.043f,.014f,.008f,0x968377,6);
                }
                for(int k=0;k<6;k++)
                {
                    V p=shoulder+x*(.056f*k)-North*.22f;
                    for(int j=1;j<=10;j++)
                    {
                        V q=p-Up*(.103f+k*.006f)+x*(.038f+.038f*Sin(k+j))-North*.051f;
                        Quad(p,p+x*.052f,q+x*.04f,q,k%2==0?coat:boss?0x782037:0x554553);
                        p=q;
                    }
                }
            }
            if(boss)
            {
                material=Fabric.Metal;
                Oval(Up*1.174f+North*.322f,.065f,.074f,.026f,0xe7ac54,12,6);
                material=Fabric.Flame;
                Oval(Up*1.174f+North*.346f,.031f,.041f,.017f,0xe5311b,9,5);
            }
            material=Fabric.Metal;
            Tube(Up*.93f,Up*1.028f,.256f,.258f,0x632535,20);
            for(int i=0;i<19;i++)Oval(Ring(i*2*Pi/19)*.258f+Up*.98f,.031f,.047f,.017f,edge,7,4);
            material=Fabric.Hair;
            Oval(Up*1.57f,.209f,.264f,.194f,0x140f1c,22,10);
            if(boss)
            {
                Tube(Up*1.733f,Up*2.012f,.229f,.184f,0x100f1d,24);
                Tube(Up*1.78f,Up*1.809f,.234f,.235f,edge,24);
                for(int s=-1;s<=1;s+=2)
                {
                    V x=Right*s;
                    Tube(Up*1.84f+x*.153f,Up*1.94f+x*.57f,.041f,.074f,0x24182b,12);
                    for(int i=0;i<11;i++)
                        Oval(x*.31f+Up*(1.84f-.035f*i),.017f,.021f,.017f,i%3==0?edge:0x831827,6,4);
                }
            }
            material=Fabric.Plain;
            Oval(Up*1.563f+North*.083f,.158f,.207f,.13f,boss?0x221321:0xc4b7a2,22,12);
            if(boss)
            {
                for(int s=-1;s<=1;s+=2)
                {
                    material=Fabric.Flame;
                    V p=Up*1.595f+North*.237f;
                    Tri(p+Right*s*.027f,p+Right*s*.127f+Up*.03f,p+Right*s*.076f-Up*.012f,0xff4632);
                }
                for(int i=0;i<7;i++)
                {
                    if(i==2)continue;
                    material=Fabric.Plain;
                    float y=1.744f-i*.057f;
                    int hue=i%2==0?0xecd9b3:0xcbb28c;
                    V last=new V(),bottom=new V();
                    for(int k=0;k<=18;k++)
                    {
                        float a=(k-9)*.155f,tilt=Sin(i*3.82f)*.028f*Sin(a);
                        float width=.182f-.024f*Math.Abs(i-3)/3;
                        V p=Up*(y+tilt)+North*.079f+Ring(a)*width;
                        V hem=p-Up*(.061f+.008f*Cos(k*7+i));
                        if(k>0)Quad(last,p,hem,bottom,hue);
                        if(k>1 && k<17 && (k+i)%4==0)
                        {
                            V mark=p-Up*.017f+Ring(a)*.004f;
                            Tube(mark,mark-Up*.026f,.004f,.003f,0x86221a,5);
                            Tube(mark+North*.001f-Right*.008f,mark+Right*.008f-Up*.005f,.003f,.003f,0x86221a,5);
                        }
                        last=p;bottom=hem;
                    }
                }
            }
            else for(int i=0;i<18;i++)
            {
                material=Fabric.Hair;
                float a=1.01f+i*.25f;
                V p=Up*1.65f+Ring(a)*.2f;
                Tube(p,p-Up*(.4f+.23f*Sin(i*7))+Ring(a)*.16f,.038f,.003f,0x151621,6);
            }
        }
    }
}
