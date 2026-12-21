using UnityEngine;
using static UnityEngine.Mathf;
using P=UnityEngine.Vector3;

internal sealed partial class RiverFigure
{
    const int Onyx=0x121626,BlueSilk=0x253247,Pearl=0xd5dce0,Jade=0x50c5b3;
    public Mesh BuildSeoyul()
    {
        CourtDress();
        nod=1;
        CourtFace();
        HorsehairHat();
        return FinishMesh("저승사자 서율");
    }

    static P Cheek(float x,float y,float extra=0)
    {
        P p=OnFace(x,y,extra);
        float jaw=Bell((y-1.438f)/.052f);
        p.x*=1-.077f*jaw;
        p.y-=.009f*jaw;
        p.z-=.008f*Bell((y-1.486f)/.039f)*Bell(x/.02f);
        return p;
    }

    void CourtFace()
    {
        const int skin=0xf4c7ae,black=0x15111a;
        Surface(92,62,Finish.Skin,skin,(u,t)=>{
            float a=(u-.5f)*Tau,y=1.3951f+.2718f*t,x=Width(y)*Sin(a);
            if(Cos(a)>=0)return Cheek(x,y);
            P p=Cheek(x,y);
            p.z=.05f+Width(y)*1.29f*Cos(a)+.036f*Bell((y-1.412f)/.054f);
            return p;
        });
        Ellipse(new P(0,1.54f,-.015f),.098f,.138f,.111f,Onyx,Finish.Hair,24);
        for(int s=-1;s<=1;s+=2)
        {
            Ellipse(new P(s*.089f,1.493f,.042f),.014f,.033f,.015f,skin,Finish.Skin,16);
            Ellipse(new P(s*.095f,1.498f,.051f),.009f,.022f,.007f,0xb17060,Finish.Skin);
            // Almond shaped lids follow the socket, including the iris and lash line.
            P Lid(float u,float v,float z)
            {
                float x=s*(.012f+.049f*u);
                float y=1.515f+.0054f*u+(.013f*v-.0057f)*Pow(Max(0,Sin(u*PI)),.78f);
                return Cheek(x,y,z+.004f*Sin(PI*u));
            }
            Surface(28,9,Finish.Eye,0xf7e8db,(u,t)=>Lid(u,t,.002f));
            Surface(14,8,Finish.Eye,0x674332,(u,t)=>Lid(.48f+(u-.5f)*.36f*Sqrt(1-.86f*(t-.5f)*(t-.5f)*4),t,.0027f));
            Surface(14,8,Finish.Eye,black,(u,t)=>Lid(.48f+(u-.5f)*.226f*Sqrt(1-.88f*(t-.5f)*(t-.5f)*4),.12f+.88f*t,.0035f));
            Ellipse(Lid(.45f,.59f,.0046f),.00178f,.00167f,.001f,0xfff4dc,Finish.Ember,8);
            for(int k=0;k<3;k++)
            {
                float v=k==0?1:k==1?0:1.31f;
                Sweep(t=>Lid(t,v,.0036f),(a,t)=>(k==0?.0021f:.00085f)*Sin(PI*t),5,20,Finish.Eye,k==0?black:0x995c52);
            }
            Line(Lid(.82f,1,.0038f),Cheek(.067f*s,1.525f,.001f),.0019f,.0001f,black,Finish.Hair);
            Surface(20,4,Finish.Hair,0x291e23,(u,t)=>{
                float thickness=.0078f*Pow(1-u,.67f)*(.55f+.45f*Min(1,12*u));
                return Cheek(s*(.011f+u*.063f),1.537f+.009f*Sin(u*2.58f)+thickness*(t-.45f),.003f);
            });
            Ellipse(Cheek(s*.011f,1.473f,.001f),.0041f,.0016f,.0016f,0x884e46,Finish.Eye,8);
            for(int j=0;j<19;j++)
            {
                float f=j/18f;
                Lock(new P(s*.023f,1.622f,.129f),new P(s*.095f,1.585f,.164f-f*.066f),
                    new P(s*.102f,1.528f,.1f-f*.075f),new P(s*.086f,1.47f-f*.046f,.063f-f*.08f),
                    .014f,j%3==0?0x262434:Onyx,.71f,10);
            }
            for(int j=0;j<15;j++)
            {
                float f=j/14f;
                Lock(new P(-.019f,1.619f,.131f),new P(s*(.025f+f*.037f),1.603f,.197f),
                    new P(s*(.062f+f*.025f),1.579f-.034f*f,.154f-f*.018f),
                    new P(s*(.076f+.013f*f),1.501f+.029f*f,.089f),
                    .010f,j%4==0?0x262232:0x12131d,.53f,12);
            }
            for(int j=0;j<6;j++)
            {
                float f=j*.003f;
                Lock(new P(-.018f,1.616f,.15f),new P(s*.026f,1.59f,.186f),new P(s*(.066f+f),1.567f,.17f),
                    new P(s*(.047f+f),1.52f-.004f*j,.153f),.0027f,black,.58f,13);
            }
        }
        for(int k=0;k<2;k++)
            Surface(26,5,Finish.Eye,k==0?0xac5852:0xce7567,(u,t)=>{
                float f=Sin(PI*u),x=.064f*(u-.5f);
                float y=1.444f+.0013f*Cos(Tau*u)+t*f*(k==0?.006f-.003f*Bell(x/.004f):-.007f);
                return Cheek(x,y,.001f+.003f*f*Sin(t*PI));
            });
        Sweep(u=>Cheek(.064f*(u-.5f),1.444f+.0013f*Cos(Tau*u),.002f),(a,t)=>.0011f*Sin(t*PI),5,22,Finish.Eye,0x612d32);
    }

    void HorsehairHat()
    {
        P Brim(float a,float t)
        {
            float r=.1f+.292f*t;
            return new P(Sin(a)*r,1.621f+.018f*t*t+.009f*Cos(a*2)*t,.039f+Cos(a)*r);
        }
        Surface(76,12,Finish.Straw,0x12172a,(u,t)=>Brim(u*Tau,t));
        Surface(64,16,Finish.Cloth,0x101525,(u,t)=>Y*(1.611f+.233f*t)+Z*.04f+Ring(u*Tau)*(.136f-.038f*t));
        for(int j=0;j<13;j++)
        {
            float a=(j-6)*.255f;
            Ellipse(Brim(a,.985f),.004f,.003f,.004f,Gold,Finish.Brass,6);
        }
        Ellipse(Y*1.844f+Z*.04f,.099f,.006f,.099f,Onyx,Finish.Cloth,28);
        for(int j=0;j<4;j++)
        {
            float r=j==0?.393f:j==1?.137f:j==2?.132f:.099f;
            float y=j==0?1.63f:j==1?1.637f:j==2?1.663f:1.842f;
            Sweep(t=>j==0?Brim(t*Tau,1):Y*y+Z*.04f+Ring(Tau*t)*r,(a,t)=>j==0?.004f:.0025f,6,72,Finish.Thread,j==0?0x424b60:0xae915f);
        }
        for(int s=-1;s<=1;s+=2)
        {
            P Cord(float t)=>Arc(new P(s*.136f,1.623f,.091f),new P(s*.163f,1.31f,.105f),
                new P(s*.144f,1.18f,.194f),new P(s*.107f,1.055f,.153f),t);
            Sweep(Cord,(a,t)=>.002f,5,22,Finish.Thread,Gold);
            for(int k=0;k<20;k++)Ellipse(Cord((k+.5f)/20),.009f,.013f,.009f,k%6==1?Gold:k%6==2?Jade:0x282338,Finish.Brass,7);
            P p=Cord(1);
            Ellipse(p,.013f,.023f,.012f,Jade,Finish.Brass);
            Line(p,p-Y*.119f,.007f,.015f,0x722c34,Finish.Thread);
        }
    }

    void CourtDress()
    {
        Surface(76,43,Finish.Cloth,BlueSilk,(u,t)=>{
            float a=(u-.5f)*Tau,y=.074f+1.32f*t;
            float r=.25f-.117f*Bell((y-1)/.26f)-.171f*Bell((y-1.392f)/.07f)
                +(.023f*Cos(a*17+t)+.01f*Sin(a*9-4*t))*(1-t);
            return new P(Sin(a)*r,y,Cos(a)*r*.66f-.068f*(1-t));
        });
        Ellipse(Y*1.373f+Z*.041f,.062f,.121f,.064f,0xe4af99,Finish.Skin,20);
        for(int s=-1;s<=1;s+=2)
        {
            Ellipse(new P(s*.1f,.058f,.024f),.074f,.06f,.162f,Onyx,Finish.Cloth,16);
            P Collar(float u,float t)=>Arc(new P(s*(.047f+u*.041f),1.397f,.042f),
                new P(s*(.093f+u*.073f),1.374f,.232f),new P(-s*.059f,1.186f,.215f),
                new P(-s*.131f,1.061f,.098f),t)+Y*((u-.5f)*.036f)+Z*(s*.009f);
            Surface(6,24,Finish.Cloth,Pearl,Collar);
            Surface(10,21,Finish.Cloth,0xe2ded1,(u,t)=>Arc(new P(s*(.05f+.02f*u),1.377f,.063f),
                new P(s*.088f,1.334f,.17f),new P(-s*.021f,1.24f,.187f),
                new P(-s*.111f,1.13f,.136f),t)+Y*(.034f*u)+Z*(.008f*s));
            Surface(10,24,Finish.Cloth,Onyx,(u,t)=>Collar(.23f+u,t)+Z*.003f);
            Sweep(t=>Collar(.29f,t)+Z*.005f,(a,t)=>.0024f,6,24,Finish.Thread,Gold);
            P shoulder=new P(s*.154f,1.305f,0),elbow=new P(s*.313f,.89f,0),wrist=new P(s*.093f,.957f,.226f);
            Sweep(t=>Arc(shoulder,shoulder+X*(s*.154f)-Y*.106f,elbow,wrist,t),(a,t)=>
                (.092f+.053f*Sin(PI*t)-.024f*t)*(1+.064f*Cos(11*a-3*t)),32,21,Finish.Cloth,Onyx);
            Surface(26,16,Finish.Cloth,Onyx,(u,t)=>{
                float a=u*Tau;
                return new P(s*(.258f+.107f*Sin(a)+.013f*Sin(9*a+t*3)),1-t*(.59f+.057f*Cos(a*3)),
                    .064f+.115f*Cos(a)-.124f*t*t);
            });
            // Fold one cuff over the other in a formal greeting.
            P cuff=wrist+new P(-s*.137f,.033f*s,.018f*s);
            P sleeve=wrist+new P(s*.055f,-.036f,-.034f);
            Sweep(t=>P.Lerp(sleeve,cuff,t),(a,t)=>
                (.079f+.025f*t+.004f*Sin(8*a+t*3)),28,10,Finish.Cloth,Onyx,1.24f);
            for(int j=0;j<3;j++)
            {
                P end=P.Lerp(cuff,sleeve,j*.061f);
                Sweep(t=>end-X*(s*.006f*t),(a,t)=>.105f-.002f*j,28,1,Finish.Thread,j==0?Pearl:j==1?BlueSilk:Gold,1.19f);
            }
            // Silver plum branches worked into each shoulder.
            for(int k=0;k<5;k++)
            {
                P p=new P(s*(.153f+k*.033f),1.349f-k*.056f,.132f+.008f*k);
                if(k>0)Line(p,p+new P(-s*.033f,.056f,-.008f),.002f,.002f,0x9da49c);
                for(int j=0;j<5;j++)
                    Ellipse(p+new P(.008f*Sin(Tau*j/5),.008f*Cos(Tau*j/5),0),.005f,.006f,.003f,Pearl,Finish.Thread,6);
                Ellipse(p,.006f,.006f,.005f,Gold,Finish.Brass,7);
            }
        }
        Surface(54,8,Finish.Cloth,0x431725,(u,t)=>Ring(u*Tau)*(.157f+.005f*Sin(t*16))+Y*(.98f+.091f*t));
        Ellipse(Y*1.037f+Z*.162f,.054f,.042f,.012f,Gold,Finish.Brass,16);
        Ellipse(Y*1.037f+Z*.173f,.039f,.031f,.008f,Jade,Finish.Brass,16);
    }
}
