using UnityEngine;
using static UnityEngine.Mathf;
using P=UnityEngine.Vector3;

internal sealed partial class RiverFigure
{
    const float SoupY=.456f;
    static readonly Quaternion TrayTurn=Quaternion.Euler(0,.19f*Rad2Deg,0);
    static P OnTray(float x,float y,float z)=>TrayTurn*new P(x,y,z);
    static float Congee(float x,float z)=>SoupY+.0021f*Sin(x*55+Sin(z*73))*Sin(z*52)
        +.0022f*Sin(z*101+x*79)*Cos(x*66)+.004f*Bell((x*x+z*z-.038f)*410);

    public Mesh BuildMeal(bool bowlOnly=false,bool empty=false)
    {
        if(!bowlOnly)
        {
            // An inset lacquer table, in the same local coordinates as the two spoons.
            nod=0;
            for(int side=-1;side<=1;side+=2)
            {
                Surface(1,1,Finish.Timber,0x773322,(u,v)=>OnTray(.49f*side-.07f,.064f+.21f*v,.67f*(u-.5f)));
                Surface(1,1,Finish.Timber,0x773322,(u,v)=>OnTray(.98f*(u-.5f)-.07f,.064f+.21f*v,.335f*side));
            }
            Surface(1,1,Finish.Timber,0xa35d34,(u,v)=>OnTray(.98f*(u-.5f)-.07f,.274f,.67f*(v-.5f)));
            for(int j=0;j<2;j++)
            {
                float r=j==0?.008f:.024f;
                P Edge(int x,int z)=>OnTray((.49f-r)*x-.07f,.274f,(.335f-r)*z);
                for(int k=-1;k<=1;k+=2)
                {
                    Line(Edge(-1,k),Edge(1,k),.006f-j*.004f,.006f-j*.004f,j==0?0x6a2916:0xb07b3a,Finish.Timber);
                    Line(Edge(k,-1),Edge(k,1),.006f-j*.004f,.006f-j*.004f,j==0?0x6a2916:0xb07b3a,Finish.Timber);
                }
            }
        }
        nod=1;
        const int ivory=0xe5eee6,blue=0x285b81;
        void Wheel(float r,float h,float r2,float h2,int c) =>
            Surface(84,2,Finish.Cloth,c,(u,t)=>Ring(u*Tau)*Lerp(r,r2,t)+Y*Lerp(h,h2,t));
        Wheel(.091f,.274f,.098f,.305f,ivory);
        Wheel(.095f,.283f,.096f,.286f,blue);
        Surface(84,21,Finish.Cloth,ivory,(u,t)=>Ring(u*Tau)*DishRadius(t)+Y*(.30f+.177f*t));
        Wheel(.215f,.477f,.205f,.477f,ivory);
        Wheel(.205f,.477f,.183f,.423f,ivory);
        Sweep(t=>Ring(t*Tau)*.21f+Y*.477f,(a,t)=>.0057f,9,80,Finish.Cloth,blue);
        for(int j=0;j<4;j++)
        {
            float t=j==0?.862f:j==1?.911f:j==2?.127f:.164f;
            Wheel(DishRadius(t)+.0008f,.3f+t*.177f,DishRadius(t+.018f)+.0008f,.3032f+t*.177f,blue);
        }
        for(int k=0;k<4;k++)PlumSpray(-2.05f+k*PI*.5f);
        if(empty)
        {
            Surface(56,12,Finish.Cloth,0x98a4a4,(u,t)=>Ring(u*Tau)*(.183f*t)+Y*(.319f+.104f*t*t*t));
            return FinishMesh("소하가 비운 그릇");
        }
        nod=2;
        Surface(88,28,Finish.Cloth,0xedcd90,(u,t)=>{
            var p=Ring(Tau*u)*(.203f*t);
            return p+Y*Congee(p.x,p.z);
        });
        // Vary depth, direction and size so cooked grains break the surface unevenly.
        for(int j=0;j<365;j++)
        {
            P p=Ring(Range(0,Tau))*(.187f*Sqrt(Range(0,1)));
            P dir=Ring(Range(0,Tau));
            float r=Range(.0031f,.0061f),len=Range(.007f,.014f);
            p.y=Congee(p.x,p.z)-Range(.0004f,.0032f);
            Surface(7,5,Finish.Skin,j%5==0?0xe5bd79:0xffedc2,(u,v)=>{
                float a=Tau*u,b=(v-.5f)*PI;
                return p+dir*(len*Sin(b))+(Y*Cos(a)+P.Cross(dir,Y)*Sin(a))*(r*Cos(b));
            });
        }
        nod=3;
        for(int j=0;j<53;j++)
        {
            float angle=Range(0,Tau),r=Range(.004f,.009f);
            P p=Ring(angle)*Range(.027f,.172f);
            p.y=Congee(p.x,p.z)+.001f;
            Ellipse(p,r,.0042f,r*.83f,j%3==0?0xf08129:j%3==1?0x937044:0x729236,Finish.Eye,7);
        }
        for(int j=0;j<16;j++)
        {
            P p=Ring(j*2.4f)*Range(.013f,.111f);
            float r=Range(.008f,.015f);
            p.y=Congee(p.x,p.z)+.008f;
            Sweep(t=>p+Ring(t*Tau)*r+Y*(.003f*Sin(t*Tau+j)),(a,t)=>.0034f,6,14,Finish.Eye,j%2==0?0x519533:0x9db348);
        }
        for(int j=0;j<12;j++)
        {
            P p=Ring(j*2.4f)*Range(.006f,.053f);
            P d=Ring(Range(0,Tau));float len=Range(.02f,.046f),y=SoupY+.007f+j*.0009f;
            Surface(3,9,Finish.Eye,0x273523,(u,t)=>p+Y*(y+.003f*Sin(t*7+j)+.005f*Sin(PI*t))+d*((t*2-1)*len)+P.Cross(d,Y)*((u-.5f)*.01f));
        }
        for(int j=0;j<27;j++)
        {
            P p=Ring(j*2.4f)*Range(.011f,.081f);
            Ellipse(p+Y*(SoupY+(p.magnitude<.05f?.019f:.01f)),.003f,.0025f,.004f,0xffda8a,Finish.Skin,6);
        }
        if(!bowlOnly)for(int j=0;j<2;j++)ChildSpoon(j);
        return FinishMesh("매화 백자와 두 아이의 놋숟가락");
    }

    static float DishRadius(float t)=>.095f+.12f*(1.95f*t-.95f*t*t);
    void PlumSpray(float angle)
    {
        P Glaze(float x,float y,float offset=.0014f)
            =>Ring(angle+x)* (DishRadius(y)+offset)+Y*(.3f+.177f*y);
        Sweep(t=>Glaze(-.67f+1.23f*t,.34f+.31f*t+.033f*Sin(t*12)),(a,t)=>.0038f-.0032f*t,5,33,Finish.Eye,0x254359);
        for(int i=0;i<5;i++)
        {
            float x=-.4f+.207f*i,y=i==0?.55f:i==1?.38f:i==2?.664f:i==3?.464f:.741f;
            float r=i==1?.092f:i==2?.125f:.058f;
            float ax=x-.113f,u=(ax+.67f)/1.23f;
            Sweep(t=>Glaze(ax+.113f*t,Lerp(.34f+.31f*u+.033f*Sin(12*u),y,t)),(a,t)=>.0017f,4,6,Finish.Eye,0x254359);
            for(int k=0;k<5;k++)
            {
                float a=k*Tau/5+i;
                Surface(9,2,Finish.Eye,k%2==0?0xb32843:0xcf4256,(v,t)=>{
                    float dx=Sin(a)*.56f+.5f*t*Sin(Tau*v),dy=Cos(a)*.56f+.55f*t*Cos(Tau*v);
                    return Glaze(x+r*dx,y+r*dy,.0025f+.0005f*k/5);
                });
            }
            Ellipse(Glaze(x,y,.004f),.0045f,.0045f,.0045f,0xffca65,Finish.Eye,7);
        }
    }

    void ChildSpoon(int id)
    {
        nod=4+id;
        P origin=OnTray(-.303f-.128f*id,.278f,.186f+.022f*id);
        var rot=TrayTurn*Quaternion.Euler(0,id==0?-4:3,0);
        P At(float x,float y,float z)=>origin+rot*new P(x,y,z);
        const int brass=0xdfa855;
        P Basin(float a,float r,float under)=>At(.053f*Sin(a)*r*(1+.10f*Cos(a)*r),
            .022f*r*r+.004f*Pow(r,5)-under,.073f*Cos(a)*r);
        for(int i=0;i<2;i++)
            Surface(44,12,Finish.Brass,brass,(u,t)=>Basin(Tau*u,t,.0033f*i));
        Sweep(t=>Basin(t*Tau,1,.0016f),(a,t)=>.0021f,8,44,Finish.Brass,0xffd481);
        Surface(18,42,Finish.Brass,brass,(u,t)=>{
            float w=(.011f+.006f*Bell(t*18)+.004f*t+.009f*Bell((t-.936f)*16))*Sqrt(Clamp01((1-t)*24));
            return At(w*Sin(Tau*u),.023f-.019f*t+.011f*Sin(t*PI)+.0038f*Cos(Tau*u),-.068f-.361f*t);
        });
        for(int side=-1;side<=1;side+=2)
            Sweep(t=>At(side*(.004f+.009f*Sin(PI*t)),.014f-.0056f*t,-.381f-.036f*t),
                (a,t)=>.00095f,5,10,Finish.Brass,0x986025);
    }
}
