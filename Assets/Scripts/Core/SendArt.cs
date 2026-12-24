namespace GYH
{
    public sealed class SendArt:Shapes
    {
        public enum Piece { Ruin, Trail, Top, Shoes, Coat, Basin, Lord, Veil, Seal }
        const int Teal=0x159da8,Ice=0x67fff5,Deep=0x10263e,Gilt=0xe4aa57,Bone=0xd4eae0;
        public SendArt(Piece piece)
        {
            switch(piece)
            {
                case Piece.Ruin:
                    material=Fabric.Wood;
                    for(int i=0;i<13;i++)Box(new V(-6.96f+i*.325f,.015f,50.76f),.304f,.116f,2.07f+Sin(i)*.42f,0x784e3e);
                    for(int j=0;j<2;j++)
                    {
                        V p=new V(-7.05f+j*4.2f,0,49.58f);
                        Tube(p,p+new V(-.37f,2.77f-j*1.75f,0),.15f,.116f,0x573224);
                    }
                    Tube(new V(-7.48f,2.68f,49.56f),new V(-2.55f,.74f,49.4f),.18f,.15f,0x50362c);
                    for(int j=0;j<14;j++)
                    {
                        V p=new V(-7.42f+j*.18f,2.79f-j*.071f,49.55f);
                        Tube(p-North*.65f,p+North*(.45f+.37f*Sin(j)),.14f,.055f,0x997041);
                    }
                    break;
                case Piece.Trail:
                    material=Fabric.Light;
                    Trail(new V(.67f,0,Hill.HomeZ-.91f),new V(0,0,57.03f),105);
                    Trail(new V(0,0,57.03f),new V(-2.91f,0,54.77f),7);
                    Trail(new V(-2.91f,0,54.77f),FerryQuests.Spindle,5);
                    break;
                case Piece.Top:
                    Tube(Up*.04f,Up*.246f,.012f,.121f,0xa74a2d,19);
                    Tube(Up*.246f,Up*.297f,.121f,.08f,0xe89043,19);
                    Tube(Up*.246f,Up*.38f,.034f,.024f,0xa16438);
                    for(int i=0;i<6;i++)Tube(Up*(.165f+i*.012f),Up*(.177f+i*.012f),.086f+i*.006f,.091f+i*.006f,0xffdfac,16);
                    break;
                case Piece.Shoes:
                    Oval(Up*.092f,.225f,.057f,.09f,0xede5c4,18);
                    Oval(Up*.136f,.222f,.064f,.087f,0xc43248,18);
                    Oval(new V(-.055f,.18f,0),.127f,.029f,.062f,Deep);
                    Oval(new V(.17f,.177f,0),.064f,.054f,.074f,0xfdc357);
                    for(int i=0;i<5;i++)Oval(new V(.131f+.031f*Sin(i*1.257f),.164f+.026f*Cos(i*1.257f),.071f),.016f,.018f,.017f,0xffdfbf);
                    break;
                case Piece.Coat:
                    Box(Up*.09f,.48f,.08f,.44f,0x6acdc1);
                    for(int j=-1;j<=1;j+=2)
                    {
                        Box(new V(j*.36f,.097f,-.13f),.37f,.075f,.22f,0x56bbb7,-j*.22f);
                        Box(new V(j*.49f,.1f,-.093f),.086f,.081f,.225f,0xed6845,-j*.22f);
                        Box(new V(j*.074f,.135f,-.099f),.052f,.021f,.3f,0xffefd4,j*.54f);
                    }
                    Box(new V(-.02f,.15f,.081f),.19f,.027f,.041f,0xbe3036);
                    Tube(new V(.11f,.15f,.086f),new V(.19f,.27f,.08f),.005f,.003f,0xd8dfeb);
                    break;
                case Piece.Basin:
                    for(int i=0;i<112;i++)
                    {
                        V p=Ring(i*Pi/56),q=Ring((i+1)*Pi/56);
                        material=Fabric.Water;
                        Tri(Up*.034f,p*5.55f+Up*.034f,q*5.55f+Up*.034f,0x174458);
                        material=Fabric.Light;
                        Tube(p*5.42f+Up*.04f,q*5.42f+Up*.04f,.027f,.027f,Ice,5);
                        if(i%7==0)Tube(p*5.48f,p*5.48f+Up*.46f,.057f,.001f,Teal);
                    }
                    break;
                case Piece.Lord:Lord();break;
                case Piece.Veil:
                    material=Fabric.Light;
                    for(int i=0;i<9;i++)
                    for(int j=0;j<28;j++)
                    {
                        float a=j*.122f+i*2.094f;
                        V p=Ring(a)*(.96f+.24f*Sin(a*3))+Up*(i*.284f+j*.016f);
                        Tube(p,p+Ring(a+Pi*.5f)*.143f,.022f,.002f,0x51c9d9,5);
                    }
                    break;
                case Piece.Seal:
                    Box(new V(),.42f,.98f,.018f,0x0a101f);
                    Box(new V(0,0,-.012f),.418f,.975f,.005f,0xdec696);
                    for(int j=0;j<3;j++)
                    {
                        V tip=new V(.18f,.33f-.026f*j,.023f);
                        for(int k=1;k<=23;k++)
                        {
                            float u=k/23f;
                            V next=new V(.18f+.28f*u+.029f*Sin(11*u+j*.42f),.33f+.33f*u-.026f*j-.14f*Sin(Pi*u),.027f+.02f*Sin(12*u));
                            Tube(tip,next,.009f,.008f,j==1?0xff7044:0xc42122,6);
                            tip=next;
                        }
                    }
                    for(int i=-1;i<=1;i+=2)
                    {
                        Box(new V(.188f*i,0,.012f),.01f,.944f,.006f,Gilt);
                        Box(new V(0,.466f*i,.012f),.38f,.01f,.006f,Gilt);
                        Box(new V(0,.387f*i,.015f),.082f,.081f,.008f,0xcc332a);
                    }
                    break;
            }
        }
        void Trail(V a,V b,int count)
        {
            V stride=(b-a).Unit*.051f,side=V.Cross(stride,Up);
            for(int i=0;i<count;i++)
            {
                V p=a+(b-a)*(i/(float)count)+Up*.085f+side*(i%2==0?1.81f:-1.81f);
                Quad(p-side-stride,p+side-stride,p+side+stride,p-side+stride,Ice);
                for(int j=-2;j<=2;j++)Oval(p+stride*1.58f+side*(j*.4f),.013f,.007f,.017f,Ice,5,3);
            }
        }
        void Lord()
        {
            // A river spirit with a broken porcelain mask, branch crown and curling sleeves.
            V face=Up*2.34f;
            Oval(face,.384f,.478f,.36f,Deep,22,13);
            Oval(face+North*.17f,.302f,.411f,.263f,Bone,20,12);
            Tube(Up*.44f,Up*1.87f,.32f,.575f,Deep,24);
            for(int i=0;i<28;i++)
            {
                float a=i*Pi/14;
                for(int j=0;j<10;j++)
                {
                    float t=j*.1f;
                    Quad(Fold(a,t),Fold(a+.215f,t),Fold(a+.215f,t+.1f),Fold(a,t+.1f),
                        Mix(i%4==0?0x33a5aa:Deep,0x42c9d5,t*t));
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                V eye=face+new V(.136f*s,.032f,.399f);
                Tube(eye-Right*(s*.114f)-Up*.04f,eye+Right*(s*.125f)+Up*.055f,.061f,.016f,0x071025,12);
                material=Fabric.Light;
                Oval(eye+North*.038f,.024f,.057f,.02f,Ice);
                material=Fabric.Plain;
                Tube(eye-Up*.06f,eye+new V(-.035f*s,-.259f,-.055f),.021f,.002f,0x17445b);
                V horn=face+new V(.26f*s,.216f,.012f);
                for(int j=0;j<5;j++)
                {
                    V p=horn+new V(s*(.18f-j*.048f),.119f+.021f*j,-.04f);
                    Tube(horn,p,.105f-j*.02f,.084f-j*.02f,j>=3?Gilt:0x26606f);
                    if(j==2)Tube(p,p+new V(.26f*s,.28f,.03f),.051f,.002f,Gilt);
                    horn=p;
                }
                V shoulder=new V(.48f*s,1.78f,0),hand=new V(1.28f*s,1.29f,.64f);
                Oval(shoulder,.37f,.26f,.43f,0x244c63);
                Tube(shoulder,hand,.305f,.168f,0x193451,14);
                Tube(hand+(shoulder-hand)*.18f,hand,.207f,.152f,Gilt,14);
                Oval(hand,.18f,.114f,.19f,Teal);
                for(int j=0;j<5;j++)
                {
                    V p=hand+new V((j-2)*.078f*s,0,.09f);
                    V q=p+new V(.037f*s,.016f*j,.222f);
                    Tube(p,q,.048f,.031f,Bone);
                    Tube(q,q+new V(-.082f*s,-.15f,.071f),.032f,.001f,Ice);
                }
                Tube(shoulder+North*.34f,Up*1.345f+North*.55f,.069f,.042f,Gilt);
                for(int j=0;j<6;j++)
                {
                    V p=shoulder+new V(s*.103f*j,-.12f,.053f*j);
                    Tube(p,p+new V(s*(.39f+.05f*j),-1.08f+j*.044f,-.48f),.148f,.01f,0x167588,8);
                }
            }
            material=Fabric.Light;
            Oval(Up*1.345f+North*.59f,.103f,.158f,.083f,Ice);
            Oval(face+new V(0,.193f,.398f),.04f,.089f,.034f,Teal);
        }
        static V Fold(float a,float t)
        {
            return Ring(a+2.73f*t)*(.56f+.55f*t*t)+Up*(1.8f-t*(1.67f+.13f*Sin(7*a)));
        }
    }
}
