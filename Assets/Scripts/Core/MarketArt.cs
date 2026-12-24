using System;

namespace GYH
{
    public sealed class MarketArt:Shapes
    {
        const int Gold=0xf1bc62, Red=0xb52238, Teal=0x135658, Ink=0x251627;
        public enum Part { Stand, Jade, Wine, Indigo, Merchant, Shoe, Bell, Plum, Shine, Petals, Coins }
        public MarketArt(Part part)
        {
            switch(part)
            {
                case Part.Stand: Stand();break;
                case Part.Merchant: Merchant();break;
                case Part.Shoe:
                    Tube(Up*.39f,Up*.11f,.11f,.077f,0x352839);
                    Oval(Up*.095f-North*.055f,.101f,.084f,.163f,0x301520);
                    Tube(Up*.13f,Up*.16f,.093f,.094f,Gold);
                    break;
                case Part.Bell: case Part.Plum: Charm(part==Part.Bell);break;
                case Part.Petals: case Part.Coins:
                    material=Fabric.Light;
                    for(int j=0;j<8;j++)
                    {
                        V p=Ring(j*2.4f)*.31f+Up*(.3f+j*.05f);
                        if(part==Part.Petals)Oval(p,.037f,.021f,.028f,0xff7699,8,5);
                        else
                        {
                            Tube(p,p-North*.014f,.042f,.042f,Gold,12);
                            Box(p,.022f,.022f,.035f,0x9a4522);
                        }
                    }
                    break;
                case Part.Shine:
                    material=Fabric.Light;
                    for(int j=0;j<15;j++)
                    {
                        V p=Ring(j*2.4f)*(.34f+.022f*(j%4))+Up*(.083f+(j*7%15)*.042f);
                        Oval(p,.011f,.03f,.011f,j%2==0?0xffdf87:0x86fff0,4,2);
                    }
                    break;
                default: Bag(part==Part.Jade?0x0ba296:part==Part.Wine?0xde3058:0x6062ce);break;
            }
        }
        void Bloom(V p,float r)
        {
            for(int j=0;j<5;j++)
            {
                float a=j*Pi*.4f;
                Oval(p+new V(Sin(a),Cos(a),0)*(r*.58f),r*.44f,r*.44f,r*.19f,0xff8895,8,4);
            }
            Oval(p-North*(.15f*r),r*.32f,r*.32f,r*.18f,0xffdf72);
        }
        void Charm(bool bell)
        {
            Tube(Up*.01f,Up*.105f,.007f,.005f,Red);
            Tube(Up*.01f,Up*(-.137f),.009f,.021f,Red);
            material=Fabric.Light;
            if(!bell)Bloom(new V(),.063f);
            else
            {
                Oval(new V(),.051f,.052f,.051f,Gold,14,8);
                Tube(Up*.006f,Up*(-.005f),.055f,.055f,0xffe585,16);
                material=Fabric.Plain;
                Oval(new V(0,-.022f,-.046f),.009f,.01f,.007f,Ink);
            }
        }
        static V Fold(float a,float t)
        {
            float r=(.06f+.31f*(float)Math.Pow(Math.Max(0,Sin(t*Pi)),.56f))*(1.13f-.38f*t);
            r*=1+(.012f+.14f*t*t)*Sin(10*a+t*1.6f);
            return Ring(a)*r+Up*(.006f+t*.49f);
        }
        void Bag(int colour)
        {
            for(int i=0;i<44;i++)
            for(int j=0;j<14;j++)
            {
                float a=2*Pi*i/44,b=2*Pi*(i+1)/44,t=j/14f,u=(j+1)/14f;
                Patch(Fold(a,t),Fold(b,t),Fold(b,u),Fold(a,u),colour,Fabric.Silk,i/44f,t,(i+1)/44f,u);
            }
            material=Fabric.Metal;
            Tube(Up*.456f,Up*.51f,.163f,.105f,Gold,24);
            for(int s=-1;s<=1;s+=2)
            {
                V prev=Up*.52f;
                for(int j=1;j<=14;j++)
                {
                    float a=j*Pi/14;
                    V p=new V(s*Sin(a)*.178f,.52f+Sin(a)*(.108f+.078f*Cos(a)),-.05f*Sin(a));
                    Tube(prev,p,.037f,.038f,colour);
                    Tube(prev-North*.036f,p-North*.036f,.005f,.005f,Gold,5);
                    prev=p;
                }
            }
            Oval(Up*.517f,.085f,.069f,.068f,colour);
            Tube(new V(0,.497f,-.11f),new V(0,.307f,-.352f),.011f,.01f,Gold);
            V coin=new V(0,.272f,-.37f);
            Tube(coin,coin-North*.022f,.077f,.077f,Gold,20);
            Tube(coin-North*.023f,coin-North*.028f,.061f,.061f,0x8c4324,20);
            Bloom(coin-North*.032f,.052f);
        }
        void Stand()
        {
            material=Fabric.Wood;
            Box(Up*.36f,3.55f,.72f,1.43f,0x53251e);
            Box(Up*.735f,3.82f,.11f,1.57f,0x813521);
            Box(Up*.731f,3.83f,.023f,1.58f,Gold);
            for(int j=-2;j<=2;j++)
            {
                float x=j*.68f;
                Box(new V(x,.395f,-.73f),.65f,.543f,.05f,Gold);
                Box(new V(x,.395f,-.741f),.627f,.52f,.057f,Teal);
                Bloom(new V(x,.41f,-.773f),.13f);
            }
            for(int i=-1;i<=1;i++)
            {
                Box(new V(i*.985f,.811f,-.31f),.85f,.064f,.86f,0x351522);
                Box(new V(i*.985f,.831f,-.31f),.856f,.012f,.868f,Gold);
            }
            for(int s=-1;s<=1;s+=2)
            {
                V a=Right*(s*1.74f);
                Tube(a,a+Up*2.8f,.092f,.084f,0x8b3020,14);
                for(int j=0;j<7;j++)Tube(a+Up*(j*.43f),a+Up*(j*.43f+.045f),.1f,.1f,Gold);
                V p=Right*(s*1.58f)-North*.8f+Up*1.89f;
                Tube(p+Up*.91f,p-Up*.66f,.016f,.016f,Red);
                material=Fabric.Light;
                Oval(p,.188f,.31f,.188f,0xffcc68,18,12);
                material=Fabric.Wood;
                for(int k=-4;k<=4;k++)
                {
                    float r=.195f*Cos(k*.355f);
                    Tube(p+Up*(.31f*Sin(k*.355f)-.007f),p+Up*(.31f*Sin(k*.355f)+.007f),r,r,k%2==0?Red:Gold,18);
                }
                for(int k=-1;k<=1;k+=2)Tube(p+Up*(.284f*k),p+Up*(.35f*k),.107f,.093f,Ink,16);
                Tube(p-Up*.38f,p-Up*.59f,.022f,.041f,Red);
                Oval(p-Up*.368f,.04f,.04f,.04f,Gold);
            }
            for(int j=-10;j<=10;j++)
            {
                float x=j*.2f,h=2.69f+.062f*x*x;
                Box(new V(x,h-.127f,-.839f),.199f,.276f,.037f,j%2==0?Teal:0x173e49);
                Box(new V(x,h-.239f,-.863f),.196f,.019f,.023f,Gold);
                if(j%2==0)Bloom(new V(x,h-.111f,-.869f),.069f);
                for(int k=-1;k<=1;k+=2)
                {
                    V a=new V(x-.1f,h+.46f,.16f),b=new V(x-.1f,h,k*1.15f);
                    Quad(a,b,b+Right*.201f,a+Right*.201f,j%2==0?0x193147:Teal);
                    Tube(b,b+Right*.201f,.036f,.036f,Gold);
                }
            }
        }
        void Merchant()
        {
            const int russet=0xc4472c, mane=0x251731;
            Oval(Up*.647f,.348f,.405f,.263f,Teal,20,12);
            Tube(Up*.414f,Up*.496f,.32f,.35f,0x771e2c,18);
            for(int s=-1;s<=1;s+=2)
            {
                V hand=new V(.32f*s,.843f,-.275f);
                Tube(new V(.214f*s,.73f,0),hand,.146f,.114f,0x173554,12);
                Oval(hand,.12f,.09f,.115f,russet);
                for(int i=0;i<3;i++)Oval(hand+new V(s*(i-1)*.054f,-.01f,-.084f),.032f,.058f,.048f,0xe36941);
                Tube(Up*.66f-North*.27f,new V(.24f*s,.941f,-.157f),.032f,.049f,Gold);
            }
            Oval(new V(0,1.255f,.052f),.418f,.38f,.341f,mane,26,15);
            Oval(Up*1.201f,.38f,.346f,.329f,russet,32,21);
            for(int s=-1;s<=1;s+=2)
            {
                V ear=new V(.34f*s,1.17f,0);
                Tube(ear,ear+new V(.21f*s,.183f,-.036f),.122f,.002f,russet,13);
                Oval(ear+new V(s*.077f,.06f,-.078f),.052f,.061f,.025f,0x782029);
                Oval(ear+new V(s*.066f,-.055f,-.096f),.035f,.048f,.036f,Gold);
                for(int j=0;j<6;j++)
                {
                    float a=.22f+j*.38f;
                    Oval(new V(.342f*s*Sin(a),1.264f+.29f*Cos(a),-.113f),.09f,.116f,.097f,mane);
                }
                V horn=new V(.215f*s,1.488f,-.03f);
                for(int j=0;j<7;j++)
                {
                    V next=horn+new V(s*(.038f-j*.009f),.043f,-.012f);
                    Tube(horn,next,.014f*(7-j),.014f*(6-j),j<2?0xda8134:0xffe5ab,14);
                    horn=next;
                }
                V eye=new V(.154f*s,1.241f,-.305f);
                Oval(eye,.104f,.079f,.045f,0x451125,18,9);
                material=Fabric.Light;
                Oval(eye-North*.018f,.076f,.062f,.041f,0xffd14e,18,9);
                material=Fabric.Plain;
                Oval(eye-North*.052f,.033f,.05f,.022f,Ink);
                Oval(eye+new V(-.01f,.018f,-.074f),.012f,.012f,.009f,0xffffff);
                Tube(eye+new V(-s*.101f,.064f,-.025f),eye+new V(s*.16f,.154f,.088f),.04f,.016f,mane,14);
                Oval(new V(.21f*s,1.147f,-.267f),.083f,.045f,.034f,0xf3703e);
                V fang=new V(.114f*s,1.025f,-.278f);
                Tube(fang,fang+new V(s*.019f,.104f,-.041f),.031f,.003f,0xffedbf,12);
                Tube(new V(0,1.049f,-.295f),new V(.187f*s,1.1f,-.258f),.025f,.008f,Ink);
            }
            Oval(new V(0,1.155f,-.342f),.079f,.058f,.065f,0x9f2622,16,10);
            Oval(new V(0,1.436f,-.26f),.051f,.081f,.042f,Gold);
            Oval(new V(0,1.436f,-.282f),.035f,.053f,.031f,0x49ead7);
        }
    }
}
