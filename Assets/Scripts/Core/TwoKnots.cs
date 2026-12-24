namespace GYH
{
    public sealed class TwoKnots:Shapes
    {
        public enum Part { Room, Arm, Loop, Hair }
        public TwoKnots(Part part,int s=1)
        {
            if(part==Part.Room)
            {
                material=Fabric.Wood;
                for(int j=-10;j<=10;j++)Box(new V(0,-.058f,j*.35f),7,.11f,.347f,j%3==0?0x835239:0x694732);
                for(int k=0;k<4;k++)
                {
                    V d=Ring(k*Pi*.5f),x=Ring((k+1)*Pi*.5f),p=d*3.43f;
                    material=Fabric.Paper;
                    Box(p+Up*1.5f,6.92f,3,.048f,0xffdc95,k*Pi*.5f);
                    material=Fabric.Wood;
                    for(int j=-20;j<=20;j++)
                    {
                        float w=j%5==0?.091f:.022f;
                        V a=p+x*(j*.17f)-d*.09f;
                        Tube(a,a+Up*3,w,w,0x61412a,6);
                    }
                    for(int j=0;j<=18;j++)
                    {
                        float w=j%6==0?.056f:.016f;
                        V a=p-d*.096f+Up*(j*.159f);
                        Tube(a-x*3.4f,a+x*3.4f,w,w,0x553122,6);
                    }
                    Box(p-d*.164f+Up*.247f,6.87f,.49f,.097f,0x673627,k*Pi*.5f);
                }
                for(int j=-1;j<=1;j+=2)
                {
                    V lamp=new V(-1.86f,1.33f,j*1.56f);
                    StreetLamp(lamp,.69f,true);
                }
                return;
            }
            if(part==Part.Hair)
            {
                material=Fabric.Plain;
                for(int j=0;j<12;j++)
                    Oval(new V(.011f*Sin(3*j),1.058f-j*.032f,-.13f-.209f*Sin(j*.143f)),.043f,.046f,.051f,0x211722,12,7);
                material=Fabric.Ribbon;
                Tube(new V(0,.701f,-.335f),new V(0,.757f,-.337f),.047f,.046f,0xd52623,12);
                return;
            }
            if(part==Part.Arm)
            {
                V start=new V(),wrist=new V(-s*.219f,.045f,.241f);
                material=Fabric.Plain;
                Tube(start,wrist,.154f,.078f,0x27283f,20);
                Oval(start,.162f,.166f,.161f,0x21233a,18,10);
                Tube(wrist*.89f,wrist,.092f,.086f,0x9b6541,16);
                V hand=wrist+new V(-s*.033f,0,.054f);
                material=Fabric.Skin;
                Tube(wrist*.91f,hand,.044f,.037f,0xdba086,19);
                Oval(hand,.056f,.038f,.041f,0xe4ad91,22,13);
                for(int j=0;j<4;j++)
                {
                    V a=hand+new V(-s*.026f,.018f-j*.018f,-.013f+.003f*j);
                    V b=a+new V(-s*(.039f-.004f*j),.004f,.003f);
                    V c=b+new V(-s*.024f,-.009f,.021f);
                    Tube(a,b,.011f,.0092f,0xe3af94,11);
                    Oval(b,.0096f,.0096f,.0096f,0xe4ac8d,11,7);
                    Tube(b,c,.009f,.0077f,0xe3af94,11);
                    Oval(c,.008f,.008f,.008f,0xe3af94,11,7);
                }
                V thumb=hand+Up*.028f-Right*(s*.055f)+North*.012f;
                Tube(hand+Up*.018f,thumb,.019f,.012f,0xf0ba96,14);
                Oval(thumb,.013f,.012f,.012f,0xefbb9c,14,8);
                return;
            }
            material=Fabric.Light;
            Oval(new V(),.032f,.026f,.022f,0x9f2114,18,10);
            for(int j=0;j<24;j++)
            {
                float a=j*Pi/12,b=(j+1)*Pi/12;
                V l=new V(s*.071f*(1-Cos(a)),.043f*Sin(a),-.019f*Sin(a*2));
                V r=new V(s*.071f*(1-Cos(b)),.043f*Sin(b),-.019f*Sin(b*2));
                Quad(l-Up*.017f,r-Up*.017f,r+Up*.017f,l+Up*.017f,0x7f150e);
                Tube(l+Up*.011f,r+Up*.011f,.0025f,.0025f,0xba8847,5);
            }
            for(int j=0;j<12;j++)
            {
                V p=new V(s*(.019f+j*.006f),-j*.024f,-.028f*Sin(j*.57f));
                V q=new V(s*(.025f+j*.006f),-(j+1)*.024f,-.028f*Sin((j+1)*.57f));
                Quad(p-Right*.022f,p+Right*.022f,q+Right*.022f,q-Right*.022f,j==10?0xf1af56:0x681309);
            }
        }
    }
}
