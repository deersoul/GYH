using GYH;
using UnityEngine;
public sealed partial class FerryGame
{
    // Brush paths in the common boss-title plane, 흑 / 마 / 장 / 군
    static readonly float[][] generalBrush={
        new float[]{13,2,1,21,4,4,29,3,.4f},
        new float[]{1,13,.4f,13,12,3,35,9,3,43,11,.3f},
        new float[]{19,15,.4f,10,21,3,15,29,3,27,28,3,32,20,3,26,16,2,17,17,.1f},
        new float[]{0,38,.3f,9,40,3,37,35,3,46,37,.2f},
        new float[]{4,50,.2f,14,52,4,35,47,3,39,51,4,34,69,3,30,78,.2f},
        new float[]{51,20,.1f,56,27,4,56,54,3,59,60,.3f},
        new float[]{55,23,1,74,17,3,79,20,4,75,49,3,75,56,.2f},
        new float[]{55,55,2,64,54,3,78,50,2},
        new float[]{81,2,.2f,90,7,4,88,52,3,84,77,.1f},
        new float[]{88,34,2,99,31,4,105,34,.1f},
        new float[]{107,10,.2f,115,12,4,134,8,3,126,23,4,105,38,.1f},
        new float[]{121,25,1,127,27,3,135,36,4,136,39,.1f},
        new float[]{137,0,.3f,145,5,4,143,31,3,139,46,.1f},
        new float[]{144,20,2,154,17,3,160,19,.2f},
        new float[]{127,48,.4f,116,54,3,115,64,4,125,73,3,139,70,3,145,60,4,139,51,3,123,50,.2f},
        new float[]{166,9,.2f,174,11,3,198,7,4,200,12,4,193,34,.2f},
        new float[]{155,36,.2f,163,39,4,199,34,3,211,36,.1f},
        new float[]{182,36,3,184,43,4,181,57,.2f},
        new float[]{165,48,.2f,170,54,4,168,69,4,175,73,3,197,70,3,208,72,.1f}
    };
}

sealed partial class CombatFeedback
{
    static readonly Color fogTint=new Color(.34f,.44f,.57f);
    void ValleyHaze(Vector3 center,float t,float strength)
    {
        for(int i=0;i<45;i++)
        {
            float q=Frac(i*.618f+.036f*t);
            Vector3 at=center+new Vector3((q-.5f)*23,.23f+.58f*Frac(i*.375f),16*Frac(i*.729f)-8);
            if(Vector3.Dot(at-cam.transform.position,forward)<2.1f)continue;
            Quad(at,right*(2.3f+1.3f*Frac(i*.47f)),vertical*(.45f+.61f*Frac(i*.293f)),fogTint,
                strength*.22f*Mathf.Sin(q*Mathf.PI),4);
        }
    }
    void GeneralEffects(Encounter f)
    {
        var m=f.Mobs[0];
        Vector3 center=P(m.Position);
        float t=f.RideTime;
        ValleyHaze(P(Yucheon.Ring),t,f.Veiled?1.42f:f.BossFilm>0?.9f:.38f);
        if(f.Veiled)return;
        if(f.Dismounted && f.BossFilm>0)
        {
            float age=f.FilmAge-1.31f;
            Scatter(center,age,.68f,gold,54,1.9f);
            if(age>0 && age<.67f)FloorRing(center+up*.12f,.22f+age*5,0,gold,1-age/.67f);
        }
        if(f.Columns)
        {
            for(int lane=-1;lane<=1;lane++)
            {
                Vector3 p=P(f.Lane(lane))+up*.135f;
                Vector3 z=Vector3.forward*10;
                Vector3 x=Vector3.right*Encounter.ColumnWidth;
                if(f.Gallop<=0)
                {
                    float u=1-m.Warning/f.RoadDelay;
                    Quad(p+z,x,z,fire,.18f+.25f*u,5);
                    for(int s=-1;s<=1;s+=2)Quad(p+z+x*s,Vector3.right*.044f,z,fire,1,5);
                    Quad(p+z*u,Vector3.right*.045f,z*u,gold,.91f,5);
                }
                else
                {
                    p+=2*z*f.ColumnTime;
                    Glow(p+up*1.15f,1.86f,pool,.32f);
                    for(int k=0;k<14;k++)
                        Streak(p+Ring(k*2.4f)*.58f+up*(.25f+Frac(k*.72f)*1.55f)-z*.17f,z*.23f,.092f,pool,.38f);
                }
            }
        }
        else if(f.Volley && m.Warning>0)
        {
            Vector3 to=P(m.Strike)+up*.12f;
            Vector3 d=(to-center).normalized;
            Vector3 start=center+up*2.38f+d*.48f+Vector3.Cross(up,d)*(-.54f);
            float u=Mathf.Clamp01(1-m.Warning/.69f);
            Vector3 head=Vector3.Lerp(start,to,u)+up*(6*u*(1-u));
            Vector3 axis=(to-start+up*(6-12*u)).normalized;
            Quad(head,Vector3.Cross(axis,forward).normalized*.021f,axis*.57f,white,.99f,5);
            Glow(head+axis*.54f,.21f,fire,1);
            Streak(head-axis*.81f,axis*.86f,.093f,gold,.68f);
        }
        else if(!f.Charging && m.Splash>0 && !f.Volley)
        {
            float u=1-m.Splash/.35f;
            Vector3 d=P(f.Player.Position)-center;
            float baseAngle=Mathf.Atan2(d.x,d.z);
            for(int i=0;i<29;i++)
            {
                float a=baseAngle-1.4f+u*3.5f-i*.056f;
                Vector3 a1=Ring(a);
                Vector3 p=center+a1*3+up*((f.Dismounted?1.22f:1.73f)+.53f*a1.x);
                Streak(p,Ring(a+1.57f)*.23f,.122f,i<4?white:fire,(1-i/29f)*(1-u));
            }
        }
    }
}
