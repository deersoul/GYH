using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    internal Vector3 LedgerGrade
    {
        get
        {
            if(Flashback)
            {
                float water=reading==LedgerStep.Stocking?Mathf.SmoothStep(0,1,(pageTime-.65f)*1.6f):
                    reading==LedgerStep.Shard?1-Mathf.SmoothStep(0,1,pageTime/2.2f):0;
                return new Vector3(0,1,water);
            }
            if(Remembering && quests.AtRecollection && !BackAtGate)
                return new Vector3(0,.78f,memoryScene==ForgottenStep.Well && verse==1?.78f:0);
            if(KnotMemory || Recalling || RememberWharf || RememberSupper || AnswerFlashback)return new Vector3(0,1,0);
            return fight!=null && fight.LastInk && !fight.Finished?
                new Vector3(fight.BossFilm>0?Mathf.SmoothStep(0,1,fight.FilmAge*1.8f):1,0,0):Vector3.zero;
        }
    }
    void WardenShot()
    {
        float u=Mathf.SmoothStep(0,1,fight.FilmAge/fight.BossCutLength);
        Vector3 p=World(fight.Mobs[0].Position)+Vector3.up*2.14f;
        cam.nearClipPlane=.06f;
        cam.fieldOfView=39;
        cam.transform.position=p+(fight.LastInk?new Vector3(-.55f+u,.32f+1.85f*u,4+4*u):
            new Vector3(2.45f-2.23f*u,.22f-.39f*u,6.22f-1.87f*u));
        cam.transform.LookAt(p+Vector3.right*(fight.LastInk?0:1.15f));
    }
    static readonly float[][] wardenBrush={
        new float[]{0,11,.1f,5,16,4,6,36,2,9,42,.2f},
        new float[]{4,14,1,24,9,3,29,11,4,25,34,2,26,38,.2f},
        new float[]{5,37,2,17,35,3,29,32,.1f},
        new float[]{27,18,.8f,42,15,3,46,16,.1f},
        new float[]{27,30,.3f,39,28,3,45,27,1},
        new float[]{38,0,.1f,45,5,4,43,37,3,40,48,.1f},
        new float[]{26,48,.4f,17,53,3,13,62,4,20,72,3,33,74,3,43,65,4,40,55,3,31,50,2,22,53,.1f},
        new float[]{61,7,.1f,65,10,4,64,33,3,67,39,2,91,35,3,98,36,.1f},
        new float[]{86,2,.1f,94,7,4,91,36,3,90,39,.1f},
        new float[]{65,22,1,80,19,3,91,17,.2f},
        new float[]{50,52,.1f,60,55,4,85,51,2,101,48,4,108,50,.1f},
        new float[]{78,53,2,81,57,4,78,74,2,75,81,.1f},
        new float[]{109,17,.2f,116,19,4,138,13,3,143,15,4,133,35,3,119,50,3,104,60,.1f},
        new float[]{129,38,1,136,41,3,145,51,4,146,57,.1f},
        new float[]{147,1,.1f,155,6,4,154,53,3,151,71,2,148,77,.1f},
        new float[]{161,16,.2f,169,18,4,190,12,3,195,15,4,183,42,3,161,61,.1f},
        new float[]{197,0,.1f,206,6,4,204,50,3,201,72,2,198,80,.1f}
    };
}

sealed partial class CombatFeedback
{
    public void MemoryRiver(Vector3 child,Vector3 palm,float t,bool falling,bool rescue)
    {
        count=0;
        right=cam.transform.right;vertical=cam.transform.up;forward=cam.transform.forward;
        Vector3 surface=child;surface.y=.057f;
        if(falling || rescue)
        {
            float age=falling?t-.55f:t-1.11f;
            Scatter(surface,age,.83f,pool,34,.83f);
            for(int i=0;i<3;i++)
            {
                float u=(age-i*.22f)*.63f;
                if(u>0 && u<1)FloorRing(surface,.29f+1.26f*u,0,pool,.45f*(1-u));
            }
        }
        if(rescue)
        {
            float light=Mathf.SmoothStep(0,1,(t-.92f)*3);
            Glow(palm,.29f,gold,.74f*light);
            Glow(palm,.098f,white,.8f*light);
            Scatter(palm,t-1.08f,1.33f,gold,18,.34f);
        }
        UploadLights();
    }
    void WardenEffects(Encounter f)
    {
        float t=f.InkTime;
        var m=f.Mobs[0];
        Vector3 court=P(MistVale.Court);
        bool film=f.BossFilm>0;
        int sheets=film?126:f.Sealed?69:27;
        for(int j=0;j<sheets;j++)
        {
            float h=Frac(j*.617f+t*.16f);
            float angle=j*2.4f+t*(.46f+Frac(j*.29f));
            Vector3 dir=Ring(angle);
            float radius=film?3.5f+1.45f*Mathf.Sin(j):5.18f+.63f*Mathf.Sin(3*angle);
            Vector3 at=(film?P(m.Position):court)+dir*radius+up*(.29f+4.81f*h);
            float alpha=.58f*Mathf.Sin(h*Mathf.PI);
            if(Vector3.Dot(at-cam.transform.position,forward)<1.5f)continue;
            if(film && dir.z>0 && Mathf.Abs(dir.x)<.49f)continue;
            Vector3 x=Ring(angle+1.54f)*.069f,y=(up+dir*(.55f*Mathf.Sin(angle*4)))*.128f;
            Quad(at,x,y,white,alpha,5);
            Quad(at+x*.42f,x*.074f,y*.68f,fire,alpha,5);
            Quad(at-y*.53f,x*.69f,y*.073f,gold,alpha,5);
        }
        if(f.Sealed)
        {
            for(int i=0;i<3;i++)
            {
                var pos=P(Encounter.Pages[i]);
                bool red=f.PageSeen && i==f.BoundPage;
                FloorRing(pos+up*.049f,red?Encounter.BookReach/.84f:.94f,t*.3f,red?white:gold,red?.55f:.43f,1);
                Glow(pos+up*1.18f,.96f,red?fire:gold,.44f);
                if(!red)continue;
                Vector3 prev=P(m.Position)+up*2.1f;
                for(int j=1;j<=40;j++)
                {
                    float u=j/40f;
                    Vector3 next=Vector3.Lerp(P(m.Position)+up*2.1f,pos+up*1.23f,u)
                        +Mathf.Sin(u*Mathf.PI)*(up*(.53f+.27f*Mathf.Cos(t*4+u*8))+right*.28f*Mathf.Sin(u*9+t*2));
                    Streak((prev+next)*.5f,(next-prev)*.92f,.053f,fire,1);
                    if(j%5==0)Glow(next,.092f,fire,.86f);
                    prev=next;
                }
                Scatter(pos+up*1.23f,.2f-f.Mobs[1].Flash,.2f,fire,12,.66f);
            }
        }
        if(f.BrokenSeals>0 && !f.Sealed && f.Time-f.LastTear<.66f)
        {
            Vector3 at=P(Encounter.Pages[f.BoundPage])+up*1.23f;
            float age=f.Time-f.LastTear;
            Scatter(at,age,.62f,gold,23,.78f);
            for(int j=0;j<19;j++)
            {
                Vector3 drift=Ring(j*2.4f);
                Vector3 p=at+(drift*1.65f+up*(2.9f*Frac(j*.71f)-age*4))*age;
                Quad(p,drift*.056f,(up+.76f*Ring(j+age*11))*.074f,j%4==0?fire:white,1-age/.66f,5);
            }
        }
        if(m.Splash<=0 || !f.Chains)return;
        Vector3 axis=P(f.ChainAxis);
        for(int i=0;i<54;i++)
        {
            Vector3 at=P(f.ChainOrigin)+axis*(i*.235f)+up*(.39f+.12f*Mathf.Sin(t*17+i*.3f));
            Quad(at,axis*.18f,(i%2==0?up:Vector3.Cross(axis,up))*.093f,gold,m.Splash*4,1);
        }
    }
}
