namespace GYH
{
    public sealed class WillowProps : Shapes
    {
        public WillowProps(FloodTarget kind)
        {
            if(kind==FloodTarget.Ribbon)Sash();
            else if(kind==FloodTarget.Nest)Trail();
            else Hairpin(kind==FloodTarget.Healer);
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
