using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    static readonly float[][] forgetBrush={
        new float[]{0,11,1,4,20,3,6,40,1},
        new float[]{3,14,1,19,12,3,30,10,3,27,37,.5f},
        new float[]{5,39,2,17,37,3,30,36,.3f},
        new float[]{33,1,.1f,40,7,3,39,46,.2f},
        new float[]{40,22,2,48,20,3,56,19,.2f},
        new float[]{29,48,.3f,19,51,2,14,61,3,19,70,3,31,72,3,40,65,2,40,56,3,32,51,3,23,50,.4f},
        new float[]{64,12,.2f,70,14,3,94,10,3,88,25,3,65,41,.1f},
        new float[]{97,1,.2f,104,6,3,103,44,.2f},
        new float[]{103,21,1,113,19,3,120,18,.2f},
        new float[]{74,52,.3f,81,53,3,104,50,3,103,74,.1f},
        new float[]{132,9,.2f,140,10,3,167,7,3,162,28,.2f},
        new float[]{123,37,.3f,130,38,3,154,35,3,174,32,.3f},
        new float[]{149,37,2,150,43,3,148,65,.1f},
        new float[]{173,2,.3f,181,7,4,180,44,3,179,76,.1f}
    };
    void ShadeShot()
    {
        float t=fight.FilmAge;
        var center=oblivion.position+Vector3.up*2.25f;
        if(!fight.Unmasked)
        {
            float u=Ease(0,3.1f,t);
            cam.transform.position=center+oblivion.forward*(7.6f-2.63f*u)+oblivion.right*(-1.82f+.85f*u)+Vector3.up*(-1.16f+.95f*u);
            cam.transform.LookAt(center+oblivion.right*1.34f-Vector3.up*.34f);
        }
        else
        {
            float u=Ease(.9f,2.95f,t);
            cam.transform.position=center+oblivion.forward*(1.73f+u*3.45f)+oblivion.right*(.49f-.98f*u)+Vector3.up*.12f;
            cam.transform.LookAt(center-Vector3.up*(.06f+.39f*u));
        }
        cam.fieldOfView=41;
    }
    string MemoryStatus(StoryCanvas s)
    {
        if(fight.RecallGlow>0)return "기억 회복  ·  기술 봉인 해제";
        if(fight.StolenSkill!=0)
        {
            if(fight.ShowFragment)Mark(s,fight.LostAt,1.67f,"기억 조각",jade);
            string label=fight.StolenSkill==1?"금련진":"홍염부";
            return label+" 봉인   "+Mathf.CeilToInt(fight.MemoryTime)+"초   ·   "+(fight.LanternLit?"기억 조각":"꺼진 등불");
        }
        return fight.Shrouded?"꺼진 등불":fight.Unmasked?"가면 파괴  ·  2페이즈":null;
    }
}

sealed partial class CombatFeedback
{
    void RecallEffects(Encounter f)
    {
        if(f.ShowFragment || f.RecallGlow>0)
        {
            Vector3 origin=P(f.LostAt),dest=P(f.Player.Position)+up*1.21f;
            float u=f.RecallGlow>0?1-f.RecallGlow/1.22f:0;
            FloorRing(origin+up*.079f,1.31f/.84f,f.Time*.55f,pool,.88f*(1-u));
            for(int j=0;j<23;j++)
            {
                float h=Mathf.Repeat(f.Time*.57f+j*.157f,1);
                Vector3 p=origin+Ring(j*2.4f+f.Time*2.05f)*(.26f+h*.38f)+up*(.15f+h);
                Glow(Vector3.Lerp(p,dest,u),.109f,j%3==0?gold:pool,.86f*(1-u));
            }
            Glow(Vector3.Lerp(origin+up*.78f,dest,u),.82f,pool,.51f*(1-u));
        }
        if(f.Unmasked && f.BossFilm>0)
        {
            Vector3 at=P(f.Mobs[0].Position)+up*2.54f;
            Scatter(at,f.FilmAge-.96f,1.47f,gold,56,2.2f);
            Scatter(at,f.FilmAge-1.04f,1.15f,fire,43,1.67f);
        }
    }
}
