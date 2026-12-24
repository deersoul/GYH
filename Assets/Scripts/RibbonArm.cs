using UnityEngine;
using static UnityEngine.Mathf;
using P=UnityEngine.Vector3;

internal sealed partial class RiverFigure
{
    // The two hands share this right arm, reflected about the braid. All the
    // patterns are laid out in mm in the kneeling father's local coordinates.
    static readonly P elbowAt=new P(307,691,274);
    static readonly P bandAt=new P(178,710,465);
    static readonly P acrossHand=new P(0,.864f,.504f);
    static readonly P backHand=new P(0,.504f,-.864f);
    static P ArmSpace(P p)=>(p-elbowAt)*.001f;

    public Mesh BuildRibbonArm()
    {
        // Bell sleeve, a turned hem, and a recessed opening for the wrist.
        P cuffDir=(bandAt-elbowAt).normalized;
        P radial=P.Cross(cuffDir,Y).normalized;
        P vertical=P.Cross(radial,cuffDir);
        Surface(64,60,Finish.Cloth,0x29253b,(u,v)=>{
            float a=u*Tau;
            float t=Min(1,v/.90f);
            P center=P.Lerp(elbowAt,bandAt,t);
            float hem=Clamp01((v-.9f)*10);
            float radius=144-80*SmoothStep(0,1,t)+6*Sin(t*PI);
            float fold=Sin(7*a+t*1.63f)+.45f*Sin(12*a-t*3)+.24f*Cos(19*a+t);
            radius+=fold*Lerp(6,1.4f,t)+5*Bell((t-.82f)/.046f);
            float turn=hem*PI;
            radius-=14*(1-Cos(turn));
            center+=cuffDir*(8*Sin(turn)-26*hem*hem);
            center.y-=10*(1-t);
            return ArmSpace(center+radius*(radial*Cos(a)+vertical*(1+.1f*(1-t))*Sin(a)));
        });
        nod=-1;
        Ellipse(ArmSpace(elbowAt),.144f,.147f,.144f,0x29253b,Finish.Cloth,28);

        // The palm rolls into four separate elliptical sections at the web.
        // Matching the edges of adjacent quadrants avoids cylinders meeting
        // the palm at a visible step. The dorsal and volar sides share a rim.
        for(int digit=0;digit<4;digit++)
        {
            int j=digit;
            nod=j+1;
            Surface(16,48,Finish.Skin,0xdfa68a,(u,t)=>ArmSpace(HandStrip(j,u*.5f,t,1)));
            Surface(16,48,Finish.Skin,0xdfa68a,(u,t)=>ArmSpace(HandStrip(j,.5f+u*.5f,t,-1)));
            Fingernail(j);
        }
        nod=5;
        Surface(32,56,Finish.Skin,0xe0a488,(u,t)=>ArmSpace(ThumbSurface(u,t)));
        Fingernail(4);
        return FinishMesh("댕기를 묶는 손과 도포 소매");
    }

    static readonly float[] fingerLengths={41,53,60,62};
    static readonly float[] fingerWidths={8.9f,9.85f,10.15f,10.02f};
    static readonly float[] knuckles={92,86,81,83};
    static readonly float[] curl={35,34,26,17};

    static P HandStrip(int j,float u,float t,int face=1)
    {
        float a=u*Tau;
        float h=-Cos(a),d=Sin(a);
        float lateral=(j-1.5f)*.5f+h*.25f;
        float palm=Min(1,t/.5f);
        float sweep=SmoothStep(0,1,(palm-.12f)/.69f);
        float spread=31+11*sweep+2*Bell((palm-.68f)/.17f);
        float offset=20.8f*(j-1.5f);
        float reach=knuckles[j];
        float split=SmoothStep(0,1,(palm-.77f)/.23f);
        float finger=Max(0,2*t-1);
        float radius=fingerWidths[j];
        float joint=1+.055f*Bell((finger-.38f)/.085f)+.025f*Bell((finger-.68f)/.08f)-.248f*finger;
        float cap=Clamp01((finger-.85f)/.15f);
        float width=radius*joint*Sqrt(Max(.0001f,1-cap*cap));
        float w=Lerp(lateral*spread,offset+width*h,split);
        float dome=Pow(Max(0,1-Pow(Abs(lateral),2.65f)),.48f);
        float thickness=(23-6*sweep+3.1f*Bell((palm-.6f)/.19f))*dome;
        float ridge=Bell(h/.68f)*Bell((palm-.75f)/.28f);
        float top=face*(thickness+1.55f*ridge);
        float depth=Lerp(top,d*width*.91f,split);
        // Raise the knuckle row and turn the tips into the fabric. The
        // little finger relaxes earlier; the index guides the upper edge.
        float x=Lerp(213,Lerp(82+10*lateral*lateral-5*lateral,reach,split),palm)-fingerLengths[j]*finger;
        float arc=-3*Sin(PI*finger)-curl[j]*finger*finger;
        float y=702+22*palm+2.7f*Sin(PI*palm);
        float z=432+121*palm-23*palm*palm-6*palm*palm*palm;
        float lift=arc-6*lateral*lateral+3*Bell((palm-.78f)/.15f);
        float turn=finger*(j==0?.125f:j==1?.058f:j==3?-.115f:0);
        w+=turn*40;
        float bend=Atan2(2*curl[j]*finger+3*PI*Cos(PI*finger),fingerLengths[j]);
        float angle=Lerp(.64f,bend,split);
        return new P(x-Sin(angle)*depth,y,z)+acrossHand*w+backHand*(lift+depth*Cos(angle));
    }

    static P ThumbSurface(float u,float t)
    {
        P c=Arc(new P(136,718,512),new P(117,757,536),new P(63,787,536),new P(23,755,553),t);
        float a=Tau*u;
        float cap=Clamp01((t-.91f)/.09f);
        float size=(12+7.5f*Bell((t-.19f)/.25f)+1.5f*Bell((t-.65f)/.09f)-2.5f*t)
            *Sqrt(Max(.0001f,1-cap*cap));
        P tangent=new P(-57-210*t+147*t*t,117-54*t-159*t*t,72-144*t+123*t*t).normalized;
        P outward=P.Cross(tangent,acrossHand).normalized;
        P side=P.Cross(outward,tangent);
        return c+size*(-Cos(a)*side+Sin(a)*outward);
    }

    void Fingernail(int j)
    {
        Surface(14,12,Finish.Eye,0xf2b69f,(u,v)=>{
            float y=v*2-1;
            float x=(u*2-1)*Sqrt(1-.76f*Pow(y,4));
            float a=.25f+.095f*x;
            P p=j==4?ThumbSurface(a,.853f+.069f*y):HandStrip(j,a,.895f+.048f*y);
            // Raise a thin, rounded nail bed just above the distal phalanx.
            P n=j==4?new P(-.58f,.33f,-.74f):backHand-X*.86f;
            return ArmSpace(p+n*(.37f+.35f*(1-x*x)));
        });
    }
}
