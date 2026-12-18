namespace GYH
{
    // Local UV channels for the fox shader. The head has its own nod pivot.
    public sealed partial class TuhoArt
    {
        const Fabric Fur=(Fabric)0, Eye=(Fabric)1, Plume=(Fabric)2, Jewel=(Fabric)3, Lacquer=(Fabric)4;
        const int Snow=0xfff6ef,Ice=0xc7e4f2,Ink=0x20162b;
        void FoxBody()
        {
            material=Fur;
            Oval(Up*.259f,.152f,.163f,.287f,Ice,20,10);
            Oval(Up*.313f+North*.121f,.159f,.179f,.164f,Snow,18,10);
            for(int j=-3;j<=3;j++)
            {
                float x=j*.037f;
                Tube(new V(x,.302f,.202f),new V(x*1.26f,.136f+x*x*4,.262f),.043f,.0015f,Snow,7);
            }
            material=Lacquer;
            V neck=Up*.365f+North*.117f;
            Tube(neck-Up*.061f,neck,.17f,.166f,0xa02037,24);
            Tube(neck-Up*.06f,neck-Up*.051f,.172f,.172f,Gold,24);
            V p=neck+North*.181f-Up*.053f;
            for(int s=-1;s<=1;s+=2)
            {
                Oval(p+Right*(s*.053f),.057f,.033f,.025f,Red,12,6);
                Tube(p+Right*(s*.018f),p+new V(s*.091f,-.115f,.003f),.024f,.012f,Red,6);
            }
            Oval(p,.028f,.031f,.029f,Gold);
            V bell=p+new V(0,-.058f,.029f);
            Oval(bell,.04f,.044f,.04f,Gold,14,8);
            Tube(bell-Up*.005f,bell+Up*.003f,.042f,.042f,0xffe1a2,14);
            Oval(bell+North*.037f-Up*.014f,.007f,.008f,.006f,Ink);
        }
        void FoxPaw()
        {
            material=Fur;
            Tube(Up*(-.165f),Up*.009f,.035f,.058f,Ice,10);
            Oval(new V(0,-.169f,.024f),.053f,.043f,.077f,Snow,12,7);
            material=Lacquer;
            Tube(Up*(-.134f),Up*(-.119f),.042f,.044f,0xbc2a30,12);
            Tube(Up*(-.119f),Up*(-.114f),.043f,.045f,Gold,12);
        }
        static V Brush(float t,float a)
        {
            float r=.003f+.135f*Sin(t*Pi)*(.7f+.53f*t)+.005f*Sin(9*a+4*t)*Sin(t*Pi);
            float bend=.16f+t*1.38f;
            return new V(Cos(a)*r+.042f*Sin(2*Pi*t),.085f*t+.55f*t*t+Sin(a)*r*Cos(bend),
                -.79f*t+.281f*t*t*t+Sin(a)*r*Sin(bend));
        }
        void FoxTail()
        {
            for(int i=0;i<24;i++)
            for(int j=0;j<20;j++)
            {
                float t=i/24f,u=(i+1)/24f,a=j*Pi/10,b=(j+1)*Pi/10;
                Patch(Brush(t,a),Brush(t,b),Brush(u,b),Brush(u,a),Snow,Plume,a,t,b,u);
            }
        }
        void Ear(int s)
        {
            V a=new V(s*.04f,.112f,.071f),b=new V(s*.208f,.04f,-.019f);
            V tip=new V(s*.219f,.327f,-.066f);
            V back=new V(s*.147f,.094f,-.133f);
            material=Fur;
            Tri(a,back,tip,Ice);Tri(back,b,tip,Ice);
            for(int i=0;i<16;i++)
            {
                float t=i/16f,u=(i+1)/16f;
                V bend=new V(.041f*s,.008f,.04f)*Sin(t*Pi);
                V next=new V(.041f*s,.008f,.04f)*Sin(u*Pi);
                V p=a+(tip-a)*t,q=b+(tip-b)*t+bend;
                V r=a+(tip-a)*u,w=b+(tip-b)*u+next;
                Quad(p,q,w,r,Snow);
                if(i>0 && i<13)
                {
                    float m=.143f+t*t*.31f,n=.143f+u*u*.31f;
                    V front=North*.004f;
                    Quad(p+(q-p)*m+front,q+(p-q)*m+front,w+(r-w)*n+front,r+(w-r)*n+front,
                        Mix(0xffba9e,0x7d293e,t));
                }
            }
            // Tufts along the inside of each ear.
            for(int i=0;i<4;i++)
            {
                V p=new V(s*(.128f+.018f*i),.118f,.053f-.011f*i);
                Tri(p-Right*.027f,p+Right*.027f,p+new V(s*.022f,.061f+.019f*Sin(i*4),-.024f),Snow);
            }
        }
        V Lid(int side,float x,float y)
        {
            float h=.045f*(1-x*x);
            return new V(side*(.092f+.059f*x),.004f+.018f*x+h*y,.194f-.033f*x-.014f*x*x+.008f*(1-y*y));
        }
        void FoxHead()
        {
            material=Fur;
            Oval(new V(0,.019f,-.016f),.212f,.181f,.209f,Snow,32,18);
            Oval(new V(0,-.052f,.076f),.17f,.086f,.128f,Snow,24,10);
            for(int s=-1;s<=1;s+=2)
            {
                Ear(s);
                for(int i=0;i<4;i++)
                {
                    float y=.002f-i*.024f;
                    V p=new V(s*.135f,y,.053f);
                    Tube(p,new V(s*(.268f-.016f*i),y+.031f-.014f*i,.044f),.066f-.006f*i,.001f,i%2==0?Snow:Ice,9);
                }
                for(int j=0;j<18;j++)
                {
                    float a=j/9f-1,b=(j+1)/9f-1;
                    for(int k=0;k<4;k++)
                    {
                        float y=k*.5f-1,v=y+.5f;
                        Patch(Lid(s,a,y),Lid(s,b,y),Lid(s,b,v),Lid(s,a,v),Ink,Eye,a,y,b,v);
                    }
                }
                material=Lacquer;
                Tube(Lid(s,.44f,1),Lid(s,1,0)+new V(s*.019f,.019f,-.024f),.009f,.001f,Ink,6);
                for(int j=0;j<2;j++)
                {
                    V p=new V(s*(.108f+.016f*j),-.054f-j*.019f,.17f-.013f*j);
                    V q=new V(s*(.156f+.011f*j),-.033f-j*.017f,.134f-.018f*j);
                    Tube(p,q,.002f,.011f,Red,7);
                    Tube(q,new V(.212f*s,.003f-j*.029f,.087f),.011f,.001f,Red,7);
                }
                Tube(new V(.067f*s,.068f,.174f),new V(.122f*s,.081f,.133f),.011f,.002f,0xc33738,8);
                material=Fur;
                Oval(new V(s*.029f,-.066f,.188f),.059f,.046f,.063f,0xfff6ea,16,9);
            }
            material=Lacquer;
            Oval(new V(0,-.045f,.244f),.029f,.021f,.018f,Ink,14,8);
            Oval(new V(-.007f,-.04f,.26f),.008f,.004f,.003f,0xd6ced9);
            for(int s=-1;s<=1;s+=2)
            {
                V p=new V(0,-.08f,.246f),q=p+new V(.02f*s,-.007f,0);
                Tube(p,q,.003f,.004f,Ink,5);
                Tube(q,p+Right*(s*.042f),.004f,.001f,Ink,5);
                V a=new V(s*.013f,.053f,.192f),b=new V(s*.044f,.091f,.177f);
                Tube(a,b,.004f,.012f,Red,7);
                Tube(b,new V(s*.037f,.14f,.15f),.012f,.001f,Red,7);
            }
            V center=Up*.088f+North*.191f;
            Quad(center-Right*.027f,center+Up*.06f,center+Right*.027f,center-Up*.053f,Gold);
            material=Jewel;
            Oval(center+North*.004f,.017f,.035f,.01f,0x40e6dc,10,7);
        }
    }
}
