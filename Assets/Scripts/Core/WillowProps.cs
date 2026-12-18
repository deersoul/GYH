namespace GYH
{
    public sealed class WillowProps : Shapes
    {
        public WillowProps(FloodTarget kind)
        {
            if(kind==FloodTarget.Bowl)Porridge();
            else if(kind==FloodTarget.Ribbon)Sash();
            else if(kind==FloodTarget.Nest)Trail();
            else Hairpin(kind==FloodTarget.Healer);
        }
        void Porridge()
        {
            material=Fabric.Wood;
            Box(Up*.135f-Right*.072f,.93f,.18f,.63f,0x693624,.19f);
            Box(Up*.24f-Right*.072f,.98f,.06f,.67f,0xaa6541,.19f);
            V p=Up*.274f;
            material=Fabric.Plain;
            Tube(p,p+Up*.04f,.106f,.104f,0x679194,24);
            Tube(p+Up*.039f,p+Up*.108f,.104f,.183f,0xafdada,24);
            Tube(p+Up*.106f,p+Up*.221f,.182f,.222f,0xd2f2ef,24);
            Tube(p+Up*.18f,p+Up*.197f,.211f,.218f,0x20578a,24);
            Tube(p+Up*.222f,p+Up*.225f,.223f,.224f,0x4a92b4,24);
            Tube(p+Up*.225f,p+Up*.229f,.209f,.208f,0xffe4ae,24);
            for(int i=0;i<6;i++)
            {
                V outwards=Ring(i*Pi/3),c=p+outwards*.205f+Up*.144f;
                for(int j=0;j<5;j++)
                {
                    float a=j*Pi*.4f;
                    Oval(c+V.Cross(Up,outwards)*(.022f*Sin(a))+Up*(.018f*Cos(a)),.012f,.012f,.011f,0xc82835,6,3);
                }
                Oval(c+outwards*.008f,.011f,.011f,.011f,0xe7b549,6,3);
            }
            for(int i=0;i<60;i++)
            {
                V grain=p+Up*.227f+Ring(i*2.4f)*(.022f*(float)System.Math.Sqrt(i));
                Oval(grain,.024f,.008f,.012f,i%8==0?0x82a648:0xffe5a7,5,3);
            }
            material=Fabric.Metal;
            // A pair of children's brass spoons, laid across the low table.
            for(int i=0;i<2;i++)
            {
                V spoon=p+new V(-.331f-i*.113f,.017f,.198f).Turn(.19f);
                V stem=North.Turn(.19f);
                V tip=spoon-stem*.434f+Up*.004f;
                Tube(spoon-stem*.057f,tip,.01f,.016f,0xe09947,10);
                Oval(tip,.018f,.01f,.024f,0xffc460);
                Oval(spoon,.049f,.019f,.073f,0xe9ae54,18,7);
                Oval(spoon+Up*.009f,.039f,.013f,.059f,0xffd78a,18,6);
            }
        }
        void Sash()
        {
            material=Fabric.Ribbon;
            for(int s=-1;s<=1;s+=2)
            {
                V a=new V(s*.018f,1.36f,-.183f);
                for(int i=1;i<=14;i++)
                {
                    V b=new V(s*(.052f+.013f*i)+.062f*Sin(i*.43f),1.36f-i*(s<0?.048f:.061f),-.221f-.05f*Sin(i*.67f));
                    V w=Right*.062f;
                    Quad(a-w,a+w,b+w,b-w,i==12?0xf4bf4c:0xeb3028);
                    a=b;
                }
                Oval(new V(s*.124f,1.376f,-.21f),.126f,.064f,.057f,0xd32220);
            }
            V clasp=new V(0,1.37f,-.25f);
            material=Fabric.Metal;
            Oval(clasp,.073f,.073f,.046f,0xf5bc51,18,8);
            for(int k=0;k<5;k++)
            {
                float a=k*Pi*.4f;
                Oval(clasp+new V(.034f*Sin(a),.034f*Cos(a),-.044f),.021f,.021f,.009f,0xffe3c2,10,5);
            }
            Oval(clasp-North*.05f,.017f,.017f,.01f,0x971623);
        }
        void Trail()
        {
            material=Fabric.Light;
            V from=FerryQuests.Bowl-Right*.42f, to=FerryQuests.Ribbon-North*.65f;
            V along=(to-from).Unit,side=V.Cross(Up,along);
            for(int i=1;i<12;i++)
            {
                V p=from+(to-from)*(i/12f)+side*((i%2==0?.12f:-.12f)+.26f*Sin(i*.47f))+Up*.083f;
                Oval(p,.094f,.007f,.069f,0x3adadf,9,3);
                Oval(p+along*.139f,.062f,.007f,.056f,0x9dfff9,8,3);
                for(int j=-2;j<=2;j++)Oval(p+along*.226f+side*(.025f*j),.015f,.008f,.017f,0x65ffef,5,2);
            }
        }
        void Hairpin(bool healer)
        {
            int s=healer?1:-1;
            V p=new V(s*.103f,.065f,.055f);
            material=Fabric.Metal;
            Tube(p-Right*(s*.052f),p+new V(s*.058f,.046f,0),.003f,.002f,0xeab452);
            for(int j=0;j<3;j++)
            {
                V c=p+new V(s*j*.022f,-.014f*j,.001f-j*.023f);
                float size=j==0?.017f:.011f;
                for(int i=0;i<5;i++)
                {
                    float a=i*Pi*.4f;
                    Oval(c+new V(.68f*Sin(a),Cos(a),-.68f*s*Sin(a))*size,size*.65f,size*.76f,size*.65f,
                        healer?0xfff8d8:0xe63c31,7,4);
                }
                Oval(c+new V(s*.006f,0,.006f),.009f,.009f,.008f,0xf7b643);
            }
            for(int i=0;i<5;i++)Oval(p+new V(s*.031f,-.032f-.011f*i,-.025f),.004f,.006f,.004f,i==4?0x25d6b9:0xf4bf5c,6,3);
        }
    }
}
