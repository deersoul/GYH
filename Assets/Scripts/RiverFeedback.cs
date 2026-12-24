using GYH;
using UnityEngine;

sealed partial class CombatFeedback
{
    static readonly Color foam=new Color(.78f,.98f,1);
    void RiverWeather(Encounter f)
    {
        float t=f.BasinClock;
        Vector3 center=P(Encounter.Basin), lord=P(f.Mobs[0].Position);
        float flood=f.Storm?Mathf.SmoothStep(0,1,f.FilmAge/1.7f):0;
        if(f.Storm)
        {
            // Water rushes inward from the arena boundary. Keep attack signals above it.
            for(int i=0;i<3;i++)
            {
                float u=Mathf.Repeat((f.FilmAge+f.Time)*.26f+i/3f,1);
                FloorRing(center+up*.053f,6.39f*(1-u),t,pool,(1-u)*.38f*flood,1);
            }
            for(int j=0;j<142;j++)
            {
                float u=Frac(j*.618f+t*1.75f);
                Vector3 a=center+Ring(j*2.4f)*(6.35f*Frac(j*.357f))+up*(6*(1-u))+right*(u-.6f);
                Streak(a,up*.197f-right*.034f,.015f,foam,flood*.68f);
            }
            for(int j=0;j<94;j++)
            {
                float phase=j*.335f+t*3.8f;
                float h=.43f+.22f*Mathf.Sin(phase)+.14f*Mathf.Sin(phase*3);
                Vector3 a=center+Ring(j*.06684f+t*.23f)*5.28f;
                Streak(a+up*h*flood,up*h*flood,.215f,pool,.53f);
                Glow(a+up*h*1.89f*flood,.136f,foam,.76f*flood);
            }
        }
        if(f.BossFilm<=0)return;
        float lift=Mathf.Sin(Mathf.PI*f.FilmAge/f.BossCutLength);
        for(int j=0;j<134;j++)
        {
            float u=Frac(j*.381f+t*.76f);
            Vector3 ray=Ring(j*2.4f+t*.53f);
            float height=(1.29f+2.17f*Frac(j*.113f))*u*(1-u)*4*lift;
            Vector3 a=lord+ray*(.58f+u*(f.Storm?4:2.42f))+up*height;
            Streak(a,ray*.075f+up*(.33f-.66f*u)*lift,.047f,pool,.83f*lift);
            Glow(a,.091f,foam,.87f*lift);
        }
    }

    void RiverAttack(Encounter f)
    {
        var m=f.Mobs[0];
        if(m.Warning<=0 && m.Splash<=0 && !f.Travelling)return;
        float u=1-m.Warning/f.SurgeDelay, t=f.BasinClock;
        if(f.Jet)
        {
            Vector3 dir=P(f.Current),across=Vector3.Cross(up,dir);
            Vector3 origin=P(f.FrontOrigin)+up*.129f;
            if(!f.Travelling)
            {
                Quad(origin+dir*5.5f,across*f.WaveWidth,dir*5.5f,fire,.2f,5);
                for(int s=-1;s<=1;s+=2)
                    Quad(origin+dir*5.5f+across*(s*f.WaveWidth),across*.038f,dir*5.5f,fire,.87f,5);
            }
            float wave=f.Travelling?1:u;
            Vector3 front=origin+dir*f.WaveTravel;
            for(int j=0;j<=50;j++)
            {
                float x=j*.04f-1;
                float h=wave*(.68f+.13f*Mathf.Sin(x*13+t*12)+.084f*Mathf.Sin(j*5+t*7))*(f.Storm?1.35f:1);
                Vector3 a=front+across*(x*f.WaveWidth);
                Streak(a+up*h*.49f,up*h*.62f+dir*.078f,.15f,pool,.85f);
                Glow(a+up*h+dir*.1f,.16f,foam,.95f);
                float p=Frac(j*.72f+t*2.3f);
                Glow(a+up*(h+p*(1-p)*1.25f)+dir*(.1f+.38f*p),.074f,foam,1-p);
                if(f.Travelling)Streak(a-dir*.53f,dir*.63f,.082f,pool,.56f);
            }
            return;
        }
        Vector3 pivot=P(m.Strike)+up*.115f;
        bool seen=!f.Mist || f.LanternLit;
        if(f.Mist && seen)
        {
            var root=P(m.Position)+up*.16f;
            FloorRing(root,1.04f,t,gold,.98f,1);
            for(int j=0;j<24;j++)
                Glow(root+Ring(t*4+j*.262f)*.71f+up*(.34f*Frac(j*.19f+t)),.082f,gold,.82f);
        }
        if(!seen && m.Warning>.61f)return;
        FloorRing(pivot,Encounter.EddyRadius/.84f,0,fire,.99f);
        FloorRing(pivot,u*Encounter.EddyRadius/.84f,0,gold,.91f);
        for(int j=0;j<78;j++)
        {
            float v=j%26/26f;
            Vector3 ray=Ring(v*5.52f+(j/26)*2.0944f-t*5);
            Vector3 a=pivot+ray*(.21f+v*1.98f);
            float h=m.Splash>0?Mathf.Sin(m.Splash*12.08f)*(.47f+1.67f*Frac(j*.713f)):.055f;
            Streak(a+up*h*.52f,Vector3.Cross(up,ray)*(.06f+.21f*v)+up*h*.59f,.072f,pool,.89f);
            Glow(a+up*h,.065f,foam,.8f);
        }
    }

    public void AfterStorm(Encounter f,float t)
    {
        count=0;
        Vector3 center=P(f.Mobs[0].Position),water=P(Encounter.Basin);
        float rain=Mathf.Clamp01(1-t/.87f);
        for(int j=0;j<124;j++)
        {
            float u=Frac(j*.618f+(f.BasinClock+t)*1.75f);
            Vector3 a=water+Ring(j*2.4f)*(6.35f*Frac(j*.357f))+up*(6*(1-u))+right*(u-.6f);
            Streak(a,up*.197f-right*.034f,.015f,foam,rain*.68f);
            float age=Mathf.Clamp01((t-.27f*Frac(j*.42f))*.54f);
            Vector3 point=center+Ring(2.4f*j)*(.55f+age*2.13f)+up*(Frac(j*.36f)*2.24f+age*age*3.2f);
            Glow(point,.097f,foam,Mathf.Sin(age*3.14f));
        }
        for(int j=0;j<52;j++)
        {
            Vector3 a=water+new Vector3(.77f*Mathf.Sin(j*1.37f),.103f,4.5f-j*.16f);
            Streak(a,right*(.17f+.14f*Mathf.Sin(t*5+j)),.032f,foam,(1-rain)*.83f);
        }
        FloorRing(center+up*.11f,t*2.7f,0,foam,1-t*.46f,1);
        UploadLights();
    }

    public void PierLight(Vector3 mom,Vector3 boat,float distance,bool away,float time)
    {
        count=0;
        right=cam.transform.right;
        vertical=cam.transform.up;
        forward=cam.transform.forward;
        for(int j=0;j<56;j++)
        {
            float a=Frac(j*.371f+time*.12f);
            Vector3 p=mom+Ring(j*2.4f+time*.19f)*(.42f+.24f*Frac(j*.17f))+up*(.29f+1.81f*a);
            Glow(p,.026f+.012f*a,j%4==0?gold:foam,Mathf.Sin(a*3.14f)*.71f*(1-distance));
        }
        if(away)
        {
            for(int j=0;j<124;j++)
            {
                float u=Mathf.Clamp01((distance-.532f-Frac(j*.583f)*.29f)*3.41f);
                Vector3 p=mom+up*(.47f+1.25f*Frac(j*.781f)+1.71f*u)+Ring(j*2.4f)*(.18f+1.54f*u)+Vector3.right*(u*1.72f);
                Glow(p,.053f+u*.043f,j%3==0?gold:foam,Mathf.Sin(u*Mathf.PI));
            }
        }
        for(int j=0;j<48;j++)
        {
            Vector3 p=boat+new Vector3(Mathf.Sin(j*7)*1.22f,.024f,j*.123f);
            Streak(p,Vector3.right*(.24f+.17f*Mathf.Sin(j+time)),.018f,foam,.42f*(.55f+.45f*Mathf.Sin(j*5+time*3)));
        }
        UploadLights();
    }
    public void SealBeat(bool stamp){Play(stamp?Cue.TempleBell:Cue.Ember,stamp?.58f:.3f);}
}
