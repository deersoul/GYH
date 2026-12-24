using System;

namespace GYH
{
    public sealed partial class TribunalArt
    {
        // A second static batch for the ironwork. Leave the whole playable floor open.
        void TribunalGallery()
        {
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=0;i<5;i++)
                {
                    V p=new V(side*9.07f,5.11f,-399.72f-i*4.72f);
                    Festoon(p,North,2.36f,1.07f);
                    for(int k=-1;k<=1;k+=2)
                    {
                        V tag=p+North*(k*1.35f)-Up*.84f;
                        ScriptTag(tag,.14f,.67f,North);
                    }
                    if(i>0)
                    {
                        V c=p-Up*5.11f-North*1.34f+Right*side*.08f;
                        material=Fabric.Granite;
                        Box(c+Up*.175f,.8f,.35f,.8f,0x514753);
                        material=Fabric.Metal;
                        Tube(c+Up*.33f,c+Up*.87f,.28f,.15f,0xa86532,12);
                        Tube(c+Up*.85f,c+Up*1.18f,.17f,.49f,0x824328,16);
                        Tube(c+Up*1.15f,c+Up*1.23f,.51f,.51f,0xe6ad52,16);
                        for(int n=0;n<9;n++)
                        {
                            V a=Ring(n*2*Pi/9);
                            Tube(c+Up*1.23f+a*.42f,c+Up*1.47f+a*.49f,.11f,0,0xe5a355,6);
                        }
                    }
                }
                V start=new V(side*4.36f,5.72f,-422.4f);
                Festoon(start,Right,3.26f,.87f);
                for(int i=0;i<6;i++)
                    ScriptTag(start+Right*(side*(i-2.5f)*1.02f)-Up*(.92f-.072f*(i-2.5f)*(i-2.5f)),.155f,.57f+.116f*Sin(i*33),Right);
                for(int i=0;i<3;i++)
                {
                    V top=new V(side*(2.13f+i*3.17f),5.25f,-423.18f);
                    for(int j=0;j<4;j++)
                    {
                        material=Fabric.Wood;
                        Box(top+Up*(j*.122f),.91f+j*.265f,.13f,.84f+j*.184f,j%2==1?0x9f391d:0x206862);
                        material=Fabric.Metal;
                        Box(top+Up*(j*.122f)+North*(.431f+j*.092f),.88f+j*.265f,.025f,.027f,0xffbf65);
                    }
                }
                // Raised crimson curtains framing the mirror.
                V beam=new V(side*1.97f,5.68f,-422.42f);
                for(int i=0;i<24;i++)
                {
                    float u=i/24f,v=(i+1)/24f;
                    V a=beam+Right*(side*3.8f*(u-.5f)),b=beam+Right*(side*3.8f*(v-.5f));
                    V c=b-Up*(.22f+.69f*Sin(v*Pi))+North*(.11f*Cos(v*25));
                    V d=a-Up*(.22f+.69f*Sin(u*Pi))+North*(.11f*Cos(u*25));
                    Patch(a,b,c,d,0x911427,Fabric.Silk,u,0,v,1);
                    material=Fabric.Metal;
                    Tube(c,d,.023f,.023f,0xffcd75,5);
                }
            }
        }
        void Festoon(V p,V axis,float half,float sag)
        {
            material=Fabric.Metal;
            int n=(int)(half*8.4f);
            for(int i=-n;i<=n;i++)
            {
                float t=(float)i/n;
                V dir=axis+Up*(t*2*sag/half);
                Link(p+axis*(t*half)-Up*(sag*(1-t*t)),dir,(i&1)==0?Up:new V(-axis.z,.18f,axis.x),.094f,.05f,.014f,(i&1)==0?0xc08946:0x88673e,6);
            }
        }
        void ScriptTag(V p,float w,float h,V axis)
        {
            V a=p-axis*w,b=p+axis*w;
            Patch(a,b,b-Up*h,a-Up*h,0xffd198,Fabric.Pennant);
        }
        void CourtLights()
        {
            for(int side=-1;side<=1;side+=2)
            for(int i=1;i<5;i++)
            {
                V c=new V(side*9.15f,1.57f,-401.06f-i*4.72f);
                Patch(c-North*.77f-Up*.59f,c+North*.77f-Up*.59f,c+North*.77f+Up*1.14f,c-North*.77f+Up*1.14f,0xffffff,Fabric.Flame);
                for(int j=0;j<8;j++)
                {
                    V a=c+new V(-side*(.12f+.24f*j),1.4f*Sin(j+23*i),2*Cos(i+j*54));
                    float r=.014f+.018f*(1+Cos(j+side));
                    Patch(a-Right*r-Up*r,a+Right*r-Up*r,a+Right*r+Up*r,a-Right*r+Up*r,0xffffff,Fabric.Effect);
                }
            }
        }
        void Decree(bool revealed)
        {
            int color=revealed?0x6dfff9:0xffbb62;
            V c=Up*1.32f;
            material=Fabric.Metal;
            for(int k=-1;k<=1;k+=2)
            {
                V p=c+Up*(k*.76f);
                Tube(p-Right*.55f,p+Right*.55f,.065f,.065f,0x72382c,12);
                for(int j=-1;j<=1;j+=2)
                {
                    V pin=p+Right*(j*.53f);
                    Tube(pin,pin+Right*(j*.1f),.092f,.07f,0xffbd64,10);
                }
            }
            Patch(c-Right*.48f-Up*.76f,c+Right*.48f-Up*.76f,c+Right*.48f+Up*.76f,c-Right*.48f+Up*.76f,color,Fabric.Pennant);
            if(!revealed)return;
            material=Fabric.Spirit;
            Link(c,Right,Up,1.09f,1.09f,.021f,color,42);
            for(int i=0;i<12;i++)
            {
                float a=Pi*i/6;
                V d=Up*Cos(a)+Right*Sin(a);
                Tube(c+d*1.07f,c+d*1.26f,.05f,0,color,5);
            }
        }
        void ChainBind()
        {
            material=Fabric.Metal;
            for(int i=0;i<28;i++)
            {
                float a=i*Pi/7;
                V dir=Ring(a);
                Link(dir*.46f+Up*(.28f+i*.029f),Ring(a+Pi*.5f),i%2==0?dir:Up,.145f,.061f,.024f,0xffa750,8);
            }
        }
    }
}