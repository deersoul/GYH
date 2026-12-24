using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    // Stroke samples in the shared ink title plane. Each point has a pressure.
    static readonly float[][] gateBrush={
        // 문
        new float[]{-13,5,1,-11,16,3,-10,29,1},
        new float[]{-12,7,1,1,5,3,17,5,3,14,25,1},
        new float[]{-10,27,2,2,26,3,16,24,.4f},
        new float[]{-21,40,.3f,-14,42,3,6,39,3,26,37,.4f},
        new float[]{4,40,3,5,52,2,4,61,.2f},
        new float[]{-8,52,.3f,-6,57,3,-6,70,3,10,70,3,24,67,.2f},
        // 지
        new float[]{32,16,.3f,39,17,3,58,13,3,64,13,.4f},
        new float[]{51,15,2,49,27,4,40,44,2,28,55,.1f},
        new float[]{46,32,.5f,58,42,3,65,49,.1f},
        new float[]{67,0,.3f,74,7,4,73,44,3,72,73,.1f},
        // 기
        new float[]{83,17,.2f,90,18,3,112,14,3,107,32,3,96,48,2,82,57,.2f},
        new float[]{118,2,.4f,124,9,4,123,49,3,121,73,.3f},
        // 망
        new float[]{144,10,.2f,148,17,3,148,41,1},
        new float[]{147,14,2,160,12,3,170,11,3,168,36,.4f},
        new float[]{147,39,1,157,39,3,170,36,.3f},
        new float[]{174,0,.1f,181,7,3,180,45,.6f},
        new float[]{180,23,2,187,22,3,195,20,.3f},
        new float[]{169,49,.4f,158,54,2,156,64,3,165,72,3,178,70,2,183,61,3,177,52,3,165,51,.4f},
        // 령
        new float[]{196,9,.4f,204,10,3,220,7,3,218,21,.4f},
        new float[]{199,24,1,208,23,3,220,21,.6f},
        new float[]{198,23,.3f,200,29,3,201,39,3,215,37,2,225,34,.2f},
        new float[]{225,15,1,236,14,3,239,12,1},
        new float[]{226,29,.2f,235,27,3,239,27,2},
        new float[]{232,1,.1f,240,6,3,239,45,.2f},
        new float[]{225,49,1,213,54,3,214,65,3,224,71,3,236,67,2,238,56,3,229,50,3,219,51,.1f}
    };
    const float GateLength=5.9f;
    bool GateCinema=>TempleTalk && templeScene==TempleStep.Complete && verse==0 && pageTime<GateLength;

    void GateShot()
    {
        bool broken=fight.BrokenVow;
        float t=fight.FilmAge,u=Ease(0,fight.BossCutLength,t);
        Vector3 focus=templeKeeper.position+Vector3.up*(broken?2.29f:1.96f);
        if(broken)
        {
            float burst=Ease(.84f,1.69f,t);
            float shake=.073f*Mathf.Sin(t*69)*Mathf.Clamp01(1-Mathf.Abs(t-1.12f)*2.5f);
            focus+=Vector3.up*(shake-.27f*burst);
            cam.transform.position=focus+templeKeeper.forward*(3.76f+4.64f*burst)+
                templeKeeper.right*(-1.28f+2.21f*u)+Vector3.up*(-.38f+.68f*burst);
            cam.transform.LookAt(focus);
        }
        else
        {
            cam.transform.position=focus+new Vector3(-3.42f+3.9f*u,-.89f+.67f*u,8.25f-2.5f*u);
            cam.transform.LookAt(focus+Vector3.right*1.46f);
        }
        cam.fieldOfView=40;
    }

    void OpeningShot(Vector3 gate)
    {
        float t=pageTime;
        float pull=Ease(.05f,2.43f,t),push=Ease(2.54f,GateLength,t);
        float shake=Mathf.Sin(t*53)*.052f*Mathf.Clamp01(1-Mathf.Abs(t-2.16f)*1.5f);
        var focus=gate+new Vector3(0,2.19f+1.14f*pull-1.57f*push+shake,-5*push);
        cam.transform.position=gate+new Vector3(-1.55f*(1-pull)+.38f*push,2.45f-.87f*pull+.84f*push,
            5.53f+7.41f*pull-8.53f*push);
        cam.transform.LookAt(focus);
        cam.fieldOfView=44+3*pull;
    }
    void GateLights()
    {
        if(!feedback || templeScene!=TempleStep.Complete || verse!=0)return;
        if(GateCinema)feedback.OpeningLights(pageTime,DoorProgress);
        else feedback.ClearOpening();
    }
}

sealed partial class CombatFeedback
{
    bool struckVow;
    int staffBeat;
    void TempleBattle(Encounter f)
    {
        var m=f.Mobs[0];
        float t=f.FilmAge;
        var p=P(m.Position);
        ValleyHaze(P(Ruins.Court),f.Time+t,f.BossFilm>0?.85f:.28f);
        if(f.BrokenVow && !struckVow && (t>=1.04f || f.BossFilm<=0))
        {
            struckVow=true;Play(Cue.TempleBell);Play(Cue.Resonance,.71f);
        }
        if(f.TempleStrikes!=staffBeat)
        {
            staffBeat=f.TempleStrikes;
            Play(f.SpiritStrike?Cue.Resonance:Cue.Oar,.77f);
            Impact(.033f,.027f);
        }
        if(f.BossFilm>0)
        {
            float u=f.BrokenVow?Mathf.Clamp01((t-1.04f)/1.62f):Mathf.Clamp01(t/2.14f);
            var c=f.BrokenVow?fire:pool;
            Glow(p+up*2.61f,2.67f,c,.24f);
            if(f.BrokenVow)Scatter(p+up*2.19f,t-1.04f,1.22f,gold,68,2.83f);
            for(int i=0;i<60;i++)
            {
                float h=Frac(2.71f*i+u);
                Vector3 a=p+Ring(i*2.4f+u*3)*(1.25f+.63f*Frac(i*.478f))+up*(4.13f*h);
                Streak(a,up*(.05f+h*.098f),.025f,i%4==0?gold:c,.95f*(1-h));
            }
            FloorRing(p+up*.13f,(1+4*u)/.84f,0,c,.8f*(1-u));
            return;
        }
        if(f.PulseLeft>0)
        {
            float r=f.PulseRadius;
            Vector3 at=P(f.PulseCenter)+up*.11f;
            float a=Mathf.Clamp01(f.PulseLeft*5);
            FloorRing(at,r/.84f,0,fire,a);
            FloorRing(at,(r+Encounter.PulseWidth)/.84f,0,gold,a*.87f);
            for(int k=0;k<72;k++)
            {
                Vector3 d=Ring(k*Mathf.PI/36);
                Streak(at+d*r,d*.24f+up*(.04f+.22f*Frac(k*.732f)),.056f,fire,a);
            }
        }
        if(f.SpiritStrike && (m.Warning>0 || m.Splash>0))
        {
            for(int j=-1;j<=1;j+=2)
            {
                Vector3 at=P(f.TwinMark(j))+up*.095f;
                float u=1-m.Warning/f.StaffTime;
                FloorRing(at,f.StaffRadius/.84f,0,fire,.93f);
                FloorRing(at,u*f.StaffRadius/.84f,0,gold,.75f);
                if(m.Splash>0)Scatter(at,.34f-m.Splash,.34f,fire,19,1.38f);
            }
        }
    }

    float lastOpenTime=-1;
    public void ClearOpening()
    {
        if(lastOpenTime<0)return;
        lastOpenTime=-1;count=0;UploadLights();
    }
    public void OpeningLights(float t,float opening)
    {
        count=0;right=cam.transform.right;vertical=cam.transform.up;forward=cam.transform.forward;
        if(t<lastOpenTime)lastOpenTime=-1;
        if(lastOpenTime<0)Play(Cue.Resonance,.68f);
        if(t>=1.96f && lastOpenTime<1.96f)Play(Cue.TempleBell);
        if(t>=2.31f && lastOpenTime<2.31f)Play(Cue.Wave,.78f);
        lastOpenTime=t;
        Vector3 gate=P(Ruins.Door),lockAt=gate+up*2.18f+Vector3.forward*.39f;
        for(int i=0;i<3;i++)
        {
            float f=(t-.18f-.23f*i)*.77f;
            Vector3 lamp=gate+new Vector3(i-1,4.64f,.93f);
            Glow(lamp,1.28f,gold,Mathf.Clamp01(t*2)*(1-opening)*.45f);
            for(int j=0;j<28;j++)
            {
                float u=Mathf.Clamp01(f-j*.014f);
                Vector3 d=Vector3.Lerp(lamp,lockAt,u)+new Vector3((i-1)*.47f,.07f,.65f)*Mathf.Sin(Mathf.PI*u);
                Glow(d,.173f-j*.0037f,gold,(1-j/28f)*Mathf.Sin(u*Mathf.PI));
            }
        }
        float burst=Mathf.Clamp01(1-Mathf.Abs(t-2.22f)*1.65f);
        Glow(lockAt,4.1f,gold,burst*.85f);
        Scatter(lockAt,t-2.08f,2,gold,65,3);
        for(int i=0;i<78;i++)
        {
            float u=Frac(i*.38197f+t*.29f);
            Vector3 a=gate+new Vector3(Mathf.Sin(i*57+u)*u*5,.2f+Frac(i*.721f)*3.74f,u*6);
            Glow(a,.039f+.068f*Frac(i*.11f),i%3==0?pool:gold,opening*(1-u));
        }
        ValleyHaze(gate,t,opening*.94f);
        UploadLights();
    }
}
