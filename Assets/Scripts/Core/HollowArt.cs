namespace GYH
{
    public sealed class HollowArt : Shapes
    {
        public enum Piece { Trail, Shoe, Knot, Map, Stones, Hairpiece, Memory }
        public HollowArt(Piece piece,int id=0)
        {
            switch(piece)
            {
                case Piece.Trail:Hooves(id);break;
                case Piece.Shoe:
                    Sandal();
                    if(id==1)
                    {
                        material=Fabric.Plain;
                        for(int j=0;j<4;j++)
                        {
                            V p=North*(.127f+j*.018f)+Up*.107f;
                            Tube(p-Right*.058f,p+Right*.044f+North*.013f,.009f,.008f,0x359ed2,7);
                        }
                    }
                    break;
                case Piece.Memory:Silhouette();break;
                case Piece.Hairpiece:Hairpiece(id);break;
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
        void Silhouette()
        {
            Tube(Up*.07f,Up*1.03f,.373f,.155f,0xffffff,18);
            Tube(Up*.91f,Up*1.29f,.145f,.181f,0xffffff,16);
            Oval(Up*1.264f,.221f,.115f,.157f,0xffffff,16,7);
            Tube(Up*1.3f,Up*1.491f,.075f,.068f,0xffffff,10);
            Oval(Up*1.56f+North*.041f,.136f,.183f,.157f,0xffffff,16,9);
            Oval(Up*1.515f-North*.085f,.096f,.104f,.08f,0xffffff,12,7);
            for(int s=-1;s<=1;s+=2)
            {
                V a=Up*1.276f+Right*(.17f*s),b=Up*.986f+Right*(.248f*s)+North*(.067f*s);
                V c=b-Up*.277f+North*.114f;
                Tube(a,b,.091f,.084f,0xffffff,10);
                Tube(b,c,.084f,.136f,0xffffff,10);
                Oval(c-Up*.059f,.04f,.099f,.046f,0xffffff,10,5);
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
        void Hairpiece(int id)
        {
            if(id==0 || id==3)
            {
                material=Fabric.Plain;
                V crown=Up*.119f-North*.023f;
                Oval(crown,.053f,.035f,.05f,0x1f1820,24,9);
                Oval(crown+Up*.035f,.034f,.042f,.033f,0x1a151c,24,9);
                for(int i=0;i<23;i++)
                {
                    V d=Ring(i*Pi*2/23);
                    Tube(crown+d*.049f,crown+Up*.067f+d*.023f,.0048f,.0027f,0x302432,6);
                }
                material=Fabric.Plain;
                int color=id==0?0x283349:0x68503b;
                for(int j=0;j<64;j++)
                {
                    V a=Ring(j*Pi/32),b=Ring((j+1)*Pi/32);
                    V p=new V(.106f*a.x,.027f+.014f*a.z,.12f*a.z-.012f);
                    V q=new V(.106f*b.x,.027f+.014f*b.z,.12f*b.z-.012f);
                    Quad(p,q,q+Up*.044f,p+Up*.044f,color);
                    Tube(p,q,.0015f,.0015f,0x9d8066,5);
                    Tube(p+Up*.04f,q+Up*.04f,.0012f,.0012f,0x564738,5);
                }
                material=Fabric.Metal;
                for(int s=-1;s<=1;s+=2)
                {
                    Oval(new V(s*.102f,.045f,.029f),.005f,.01f,.009f,0xc4965e,12,6);
                    V a=Up*.014f-North*.107f;
                    V b=a-Up*(s>0?.15f:.106f)-North*.031f+Right*(s*.04f);
                    material=Fabric.Plain;
                    Quad(a-Right*.014f,a+Right*.014f,b+Right*.01f,b-Right*.01f,color);
                }
                Tube(crown+Up*.022f,crown+Up*.034f,.041f,.04f,color,24);
                return;
            }
            material=Fabric.Metal;
            int petal=id==1?0xc05b42:id==2?0xffebca:id==4?0xb985da:0xf78b26;
            V pin=new V(.092f,.034f,.045f);
            for(int i=0;i<3;i++)
            {
                V p=pin+Up*(i*.022f)-North*(i*.012f)+Right*(.01f-.006f*i);
                float r=i==1?.0084f:.0052f;
                for(int j=0;j<5;j++)
                    Oval(p+new V(.43f*Sin(j*1.256f),Cos(j*1.256f),Sin(j*1.256f))*r,.004f,r*.74f,r*.73f,petal,9,4);
                Oval(p+Right*.004f+North*.004f,.004f,.004f,.004f,0xf6c164);
            }
            Tube(pin,pin-Up*.043f,.0014f,.0011f,0xf4c06b,6);
            Oval(pin-Up*.045f,.004f,.007f,.004f,0x8ee1d2);
        }
    }
}
