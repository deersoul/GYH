using UnityEngine;
using static UnityEngine.Mathf;
using P=UnityEngine.Vector3;

internal sealed partial class RiverFigure
{
    // Shared topology for the lesser river spirits. UV.w binds the neck, shoulders and loose ends.
    public Mesh BuildWaterSpirit()
    {
        Shroud();
        // Broaden the chest and pull the skirt into a current behind the legs.
        for(int i=0;i<points.Count;i++)
        {
            P p=points[i];
            float hem=Clamp01(1-p.y);
            p.x*=1.18f+.32f*hem;
            p.z=p.z*1.14f-.13f*hem*hem;
            points[i]=p;
        }
        RiverBraid();
        for(int s=-1;s<=1;s+=2)
        {
            nod=2*s;
            int start=points.Count;
            LostSleeve(s);
            for(int i=start;i<points.Count;i++)
            {
                P p=points[i];
                p.x=s*.171f+(p.x-.136f*s)*1.22f;
                p.z*=1.09f;
                points[i]=p;
            }
        }
        nod=1;
        CarvedVisage();
        RiverLocks();
        var result=FinishMesh("물귀 · 물에 잠긴 탈");
        result.bounds=new Bounds(new P(0,.92f,.08f),new P(2.16f,2.86f,3.36f));
        return result;
    }

    // Coordinates are expressed on the face used by the village cast. The clay shell
    // extends past the temples, with cheekbones and deeper eye wells under the brow.
    static P MaskPoint(float x,float y,float lift=0)
    {
        float d=Abs(x);
        P p=OnFace(x,y);
        float eye=Bell((d-.038f)/.026f)*Bell((y-1.523f)/.014f);
        float bone=Bell((d-.055f)/.019f)*Bell((y-1.498f)/.014f);
        float z=p.z-.012f*eye+.008f*bone+.009f*Bell((y-1.442f)/.023f)*Bell(x/.03f);
        return new P(x*1.42f,1.534f+(y-1.53f)*1.29f,.022f+z*1.18f+lift);
    }
    void CarvedVisage()
    {
        const int porcelain=0xd1c5a6,tar=0x130e18,oxide=0x452729;
        Surface(60,54,Finish.Timber,porcelain,(u,t)=>{
            float y=Lerp(1.3951f,1.6669f,t);
            return MaskPoint(Width(y)*Sin((u-.5f)*PI),y);
        });
        Ellipse(new P(0,1.535f,.039f),.136f,.174f,.146f,0x110f16,Finish.Hair,24);
        for(int s=-1;s<=1;s+=2)
        {
            P Eye(float t,float v,float lift)
            {
                float x=.011f+.056f*t, curve=Sin(t*PI);
                float y=1.517f+.011f*t+curve*(.0102f*v-.0007f);
                return MaskPoint(s*x,y,lift);
            }
            Surface(20,7,Finish.Eye,tar,(u,v)=>Eye(u,2*v-1,.0034f));
            Sweep(t=>Eye(t,1,.0042f),(a,t)=>.0023f*Sin(t*PI),5,19,Finish.Timber,0x76554b);
            Sweep(t=>Eye(t,-1,.0042f),(a,t)=>.0017f*Sin(t*PI),5,19,Finish.Timber,0x927364);
            P pupil=Eye(.43f,0,.0084f);
            Ellipse(pupil,.0073f,.009f,.005f,0xe73212,Finish.Ember,12);
            Ellipse(pupil+Z*.005f,.0021f,.006f,.0016f,0xffb654,Finish.Ember,8);
            // Tapered cinnabar brushwork following the ridges, with run-off from the eye.
            Surface(18,3,Finish.Thread,oxide,(u,t)=>{
                float x=.012f+u*.062f;
                float y=1.545f+.009f*u+.008f*Sin(PI*u)+(.5f-t)*.007f*Pow(1-u,.58f)*SmoothStep(0,1,u*8);
                return MaskPoint(s*x,y,.0028f);
            });
            for(int j=0;j<3;j++)
            {
                float length=j==0?.076f:j==1?.049f:.026f;
                Surface(2,14,Finish.Thread,j==0?0x551822:0x802e27,(u,t)=>{
                    float x=.047f+.006f*j-.011f*t*t+.002f*Sin(t*9+j)+(.5f-u)*(.0033f-.003f*t);
                    return MaskPoint(s*x,1.517f-length*t*(1-.14f*s),.0027f);
                });
            }
            Ellipse(MaskPoint(s*.012f,1.472f,.0007f),.0052f,.0022f,.0024f,tar,Finish.Eye,10);
            Sweep(t=>MaskPoint(s*(.023f+.028f*t),1.471f-.031f*t,.002f),
                (a,t)=>.0014f*Sin(PI*t),4,10,Finish.Timber,0x836b57);
            // Dark, worn antler tips wrapped at the base in bronze.
            P Horn(float t)=>Arc(new P(.096f*s,1.62f,.069f),new P(.184f*s,1.667f,.044f),
                new P(.214f*s,1.703f,-.113f),new P(.19f*s,1.856f,-.146f),t);
            Sweep(Horn,(a,t)=>.042f*Pow(1-t,.79f)*(1+.06f*Cos(a*7)+.057f*Sin(t*97)),
                13,27,Finish.Brass,0x59402e);
            for(int k=0;k<3;k++)
            {
                float at=.159f+k*.058f;
                Sweep(t=>Horn(at+t*.026f),(a,t)=>.045f*Pow(1-at,.79f),13,2,Finish.Brass,0xcd9852);
            }
        }
        float Mouth(float u)=>1.443f+.0013f*Cos(u*Tau)+.0022f*(u-.5f)-.0012f*Cos(u*Tau*2);
        Surface(24,6,Finish.Eye,0x150f17,(u,v)=>{
            float x=(u-.5f)*.065f;
            float y=Mouth(u)+(.010f*v-.006f)*Sin(PI*u);
            return MaskPoint(x,y,.003f);
        });
        for(int sign=-1;sign<=1;sign+=2)
            Sweep(t=>MaskPoint((t-.5f)*.065f,Mouth(t)+(.005f*sign-.001f)*Sin(t*PI),.0035f),
                (a,t)=>.0034f*Sin(PI*t),6,20,Finish.Thread,0x5b2d2e);
        // The break runs from the hairline towards the left temple.
        P[] path={new P(-.015f,1.661f),new P(-.006f,1.628f),new P(-.028f,1.608f),
            new P(-.023f,1.588f),new P(-.048f,1.563f),new P(-.049f,1.542f),new P(-.071f,1.515f),
            new P(-.066f,1.488f),new P(-.079f,1.476f)};
        for(int j=1;j<path.Length;j++)
            Sweep(t=>{P p=P.Lerp(path[j-1],path[j],t);return MaskPoint(p.x,p.y,.003f);},
                (a,t)=>.0019f-.00012f*j,5,6,Finish.Brass,j%3==0?0x382429:0xa7733b);
    }

    void RiverLocks()
    {
        // Layered ribbons share roots. Keep the eyes clear and split the tips into wet strands.
        for(int i=0;i<68;i++)
        {
            bool fine=i>=36;
            float a=fine?Range(-PI,PI):(i+.5f)*Tau/36-PI;
            float width=fine?Range(.015f,.056f):Range(.18f,.28f);
            float fall=Range(.61f,1.03f),drift=Range(-.15f,.15f);
            float extra=fine?Range(.008f,.018f):Range(0,.006f);
            Surface(fine?2:4,16,Finish.Hair,i%3==0?0x14212a:0x0b1019,(u,t)=>{
                float q=Clamp01((t-.32f)/.68f);
                float angle=a+(u-.5f)*width*(1-q*q*.987f)+drift*q;
                float arc=Min(t/.32f,1)*PI*.5f;
                float front=SmoothStep(0,1,InverseLerp(-.34f,.71f,Cos(a)));
                float part=SmoothStep(0,1,InverseLerp(.129f,.294f,t));
                angle+=Sign(a)*front*part*(1.18f+.063f*Sin(a*7)-Min(1,Abs(a))*.75f);
                float r=Sin(arc)*(.15f+extra+.063f*q+.04f*Sin(q*PI));
                float x=Sin(angle)*r+.021f*q*Sin(angle*9+t*7);
                float y=1.542f+(.182f+extra)*Cos(arc)-fall*q;
                float z=.05f+Cos(angle)*r*1.22f-.32f*q*q+.074f*q*Sin(a*5+t*5);
                return new P(x,y,z);
            });
        }
        for(int s=-1;s<=1;s+=2)
        for(int k=0;k<10;k++)
        {
            P a=new P(s*Range(.007f,.059f),1.682f,.171f);
            P b=new P(s*Range(.056f,.144f),1.57f,.26f);
            P c=new P(s*Range(.087f,.16f),1.39f,.211f);
            P d=new P(s*Range(.073f,.179f),Range(1.17f,1.36f),.192f);
            Lock(a,b,c,d,Range(.0008f,.0027f),Ink,.48f,12);
        }
    }

    void RiverBraid()
    {
        P seal=new P(0,1.119f,.186f);
        for(int s=-1;s<=1;s+=2)
        {
            P Braid(float t)=>Arc(new P(.094f*s,1.403f,.037f),new P(.159f*s,1.32f,.18f),
                new P(.06f*s,1.212f,.167f),seal+Y*.024f,t);
            for(int j=0;j<2;j++)
                Sweep(t=>Braid(t)+Ring(t*85+j*PI)*.0045f,(a,t)=>.0055f,5,55,
                    Finish.Thread,j==0?0x9b2828:0x682122);
            for(int k=0;k<4;k++)
                Ellipse(Braid(.24f+.083f*k),.013f,.013f,.013f,k==1?Gold:0x59342d,Finish.Brass,9);
            for(int j=0;j<5;j++)
            {
                float spread=Range(.025f,.147f),len=Range(.27f,.53f);
                Sweep(t=>seal+new P(s*t*spread+.014f*Sin(10*t+j)*t,-.023f-len*t,.03f*Sin(PI*t)-.092f*t*t),
                    (a,t)=>.005f*(1-.86f*t),4,11,Finish.Thread,0x9d2524);
            }
        }
        P Curl(float t)=>X*Sin(Tau*t)+Y*Cos(Tau*t);
        Ellipse(seal,.051f,.052f,.014f,0x502e2a,Finish.Brass,16);
        Sweep(t=>seal+.05f*Curl(t)+Z*.007f,(a,t)=>.0045f,6,28,Finish.Brass,Gold);
        for(int j=0;j<8;j++)
        {
            P d=Curl(j/8f);
            Sweep(t=>seal+d*(.014f+t*.027f)+Z*.014f,(a,t)=>.006f*Sin(t*PI),5,5,Finish.Brass,0xd9a766);
        }
        Ellipse(seal+Z*.014f,.015f,.015f,.008f,0xe54817,Finish.Ember,12);
    }
}
