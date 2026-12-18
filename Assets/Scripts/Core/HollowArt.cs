namespace GYH
{
    public sealed class HollowArt : Shapes
    {
        public enum Piece { Trail, Shoe, Knot, Map, Stones, Resident }
        public HollowArt(Piece piece,int id=0)
        {
            switch(piece)
            {
                case Piece.Trail:Hooves(id);break;
                case Piece.Shoe:Sandal();break;
                case Piece.Resident:Hanbok(id);break;
                case Piece.Stones:Marker();break;
                case Piece.Map:Talisman();break;
                case Piece.Knot:
                    for(int i=0;i<4;i++)
                    for(int j=0;j<32;j++)
                    {
                        material=i==3?Fabric.Light:Fabric.Plain;
                        V a=Ring(j*Pi/16),b=Ring((j+1)*Pi/16);
                        V p=Up*(.29f+i*.089f);
                        Tube(p+a*.44f+Up*(a.x*.135f),p+b*.44f+Up*(b.x*.135f),.018f,.018f,i==3?0xe44331:0x211426,4);
                    }
                    break;
            }
        }
        void Hooves(int section)
        {
            material=Fabric.Light;
            V from=Hollow.Trail[section],delta=Hollow.Trail[section+1]-from;
            V front=delta.Unit,side=V.Cross(Up,front);
            int count=(int)(delta.Length/.8f);
            for(int i=0;i<count;i++)
            {
                V p=from+delta*((i+.5f)/count)+side*(i%2==0?.21f:-.21f)+Up*.038f;
                // Open heel, broad toe and three nail holes down either branch.
                for(int j=0;j<20;j++)
                {
                    float a=(j-10)*.232f,b=a+.232f;
                    V q=side*(.155f*Sin(a))+front*(.201f*Cos(a));
                    V r=side*(.155f*Sin(b))+front*(.201f*Cos(b));
                    Quad(p+q,p+r,p+r*.63f,p+q*.63f,j<3 || j>16?0xffad4b:0xffdd79);
                    if(j==3 || j==5 || j==7 || j==13 || j==15 || j==17)
                        Oval(p+q*.81f+Up*.009f,.015f,.009f,.015f,0xfff4dc,5,2);
                }
                if(i%2==0)Oval(p+Up*(.09f+i*.021f)+side*.18f,.019f,.029f,.019f,0xffd058,5,3);
            }
        }
        void Sandal()
        {
            material=Fabric.Straw;
            Oval(Up*.056f,.103f,.034f,.229f,0xab7138,24,7);
            for(int j=-8;j<=8;j++)
            {
                float r=.105f*Cos(j*.167f);
                V p=Up*.079f+North*(j*.024f);
                Tube(p-Right*r,p+Right*r,.013f,.012f,j%2==0?0xe0ac5d:0xb4814b,7);
                if(j< -2 || j>=6)continue;
                for(int d=-1;d<=1;d+=2)
                {
                    V a=p+Right*(d*r);
                    Tube(a,p+Up*.103f+North*.039f,.009f,.008f,0xe7bd82);
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                V a=Up*.139f-North*.185f;
                Tube(a,a+North*.238f+Right*(s*.094f),.013f,.014f,0xe0aa66);
                Tube(a,a-Up*.08f+Right*(s*.045f),.016f,.012f,0xb58654);
            }
        }
        void Talisman()
        {
            material=Fabric.Plain;
            Box(new V(),.159f,.334f,.012f,0x201728);
            material=Fabric.Light;
            for(int d=-1;d<=1;d+=2)Box(Right*(d*.068f)+North*.009f,.004f,.315f,.003f,0xe4984f);
            for(int j=0;j<9;j++)
            {
                V p=Up*(.131f-.031f*j)+North*.009f+Right*(.024f*Sin(j*1.2f));
                Box(p,.042f,.006f,.004f,0xffbd66);
                if(j<8)Tube(p,p-Up*.031f+Right*(.024f*(Sin((j+1)*1.2f)-Sin(j*1.2f))),.003f,.003f,0xff8e3a,5);
            }
            Box(Up*.112f+North*.009f-Right*.036f,.032f,.035f,.005f,0xeb3c2c);
        }
        void Marker()
        {
            for(int s=-1;s<=1;s+=2)
            {
                V p=Hollow.Sister+Right*(1.33f*s)-North*1.32f;
                material=Fabric.Granite;
                for(int i=0;i<8;i++)
                {
                    Oval(p+Up*(i*.211f)+Right*(.068f*Sin(i)),.61f-.062f*i,.19f,.54f-.05f*i,0x777c7d,10,5);
                }
                Lamp(p+Up*1.97f,.68f);
            }
            for(int j=0;j<6;j++)
            {
                V p=Hollow.Trail[3+j]+Right*(j%2==0?1.8f:-1.8f);
                material=Fabric.Wood;
                Tube(p,p+Up*1.57f,.05f,.043f,0x5d4027);
                Lamp(p+Up*1.8f,.55f);
            }
        }
        void Hanbok(int id)
        {
            int[] coats={0x557990,0xd58b55,0x8ab69b,0x8f795a,0x9785ac,0xf6be67};
            int[] hems={0x263751,0x713544,0x234e57,0x403336,0x40274e,0xb52d48};
            int coat=coats[id],hem=hems[id],skin=0xe1ac90;
            bool male=id==0 || id==3;
            material=Fabric.ChildSilk;
            if(!male)
                for(int j=0;j<44;j++)
                {
                    V a=Ring(j*Pi/22),b=Ring((j+1)*Pi/22);
                    V p=Up*.093f+a*(j%2==0?.391f:.372f),q=Up*.093f+b*(j%2==0?.372f:.391f);
                    Quad(p,q,Up*1.02f+b*.173f,Up*1.02f+a*.173f,Tint(hem,j%2==0?1:.85f));
                    Quad(p,p+Up*.025f,q+Up*.025f,q,0xd1a260);
                }
            Tube(Up*(male?.68f:.94f),Up*1.25f,male?.266f:.197f,.216f,coat,28);
            Oval(Up*1.265f,.286f,.121f,.187f,coat,22,9);
            Tube(Up*.929f,Up*1.008f,.213f,.209f,hem,28);
            Tube(Up*1.318f,Up*1.55f,.076f,.072f,skin,14);
            for(int s=-1;s<=1;s+=2)
            {
                V x=Right*s;
                if(male)
                {
                    V a=x*.122f;
                    Tube(a+Up*.089f,a+Up*.751f,.083f,.134f,hem,15);
                    Oval(a+Up*.296f,.119f,.177f,.121f,hem);
                    Tube(a+Up*.145f,a+Up*.18f,.102f,.107f,0xd5c19e);
                }
                Oval(x*.122f+Up*.072f+North*.052f,.085f,.074f,.18f,id==5?skin:0x291e21,15,6);
                V elbow=x*.332f+Up*.968f,hand=x*.091f+Up*(.92f+s*.048f)+North*.29f;
                Tube(x*.204f+Up*1.27f,elbow,.114f,.146f,coat,16);
                Oval(elbow,.149f,.151f,.151f,coat,16,7);
                Tube(elbow,hand,.158f,.102f,coat,16);
                Tube(hand+(elbow-hand)*.18f,hand,.119f,.109f,hem,18);
                Oval(hand-x*.044f,.084f,.053f,.04f,skin,12,6);
                for(int j=0;j<4;j++)
                {
                    V a=hand-x*.095f+Up*(.017f*j-.027f);
                    Tube(a,a-x*(.066f-.008f*j)-Up*.012f,.011f,.008f,skin,6);
                }
                V start=x*.094f+Up*1.381f+North*.056f,mid=x*.105f+Up*1.31f+North*.171f;
                V fold=x*.076f+Up*1.247f+North*.219f;
                V end=Up*1.14f+North*.234f;
                V collar=start;
                foreach(V b in new[]{mid,fold,end})
                {
                    V edge=x*.03f+Up*.015f;
                    Quad(collar-edge,collar+edge,b+edge,b-edge,0xffefd5);
                    Quad(collar+edge,collar+edge+x*.012f,b+edge+x*.012f,b+edge,hem);
                    collar=b;
                }
            }
            Tube(Up*1.14f+North*.236f,Up*1.039f+North*.232f-Right*.098f,.029f,.032f,hem);
            Oval(Up*1.045f+North*.222f-Right*.096f,.046f,.039f,.027f,0xe1ae57);
        }
    }
}
