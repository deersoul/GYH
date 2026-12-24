using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    // Render in the same logical coordinates as the player panel and quest tracker.
    Encounter gaugeFight;
    Encounter.Drowned gaugeMob;
    float damageTail,gaugeTime;

    static void GaugeStroke(StoryCanvas s,Vector2 a,Vector2 b,float width,Color color)
    {
        Vector2 d=b-a;
        Vector2 r=new Vector2(-d.y,d.x).normalized*(width*.5f);
        s.Dab(a+r,b+r,b-r,a-r,color);
    }
    static void GaugeGem(StoryCanvas s,float x,float y,float rx,float ry,Color color)
    {
        s.Dab(new Vector2(x-rx,y),new Vector2(x,y-ry),new Vector2(x+rx,y),new Vector2(x,y+ry),color);
    }
    static void GaugeBand(StoryCanvas s,float width,float h,Color color)
    {
        const float x=640,y=60;
        s.Dab(new Vector2(x-width,y-h),new Vector2(x+width,y-h),new Vector2(x+width,y+h),new Vector2(x-width,y+h),color);
        GaugeGem(s,x-width,y,h,h,color);
        GaugeGem(s,x+width,y,h,h,color);
    }
    static void GaugeWings(StoryCanvas s,int sign,Color gold,Color shine)
    {
        Vector2 origin=new Vector2(640+sign*206,60);
        Vector2 Point(float x,float y)=>origin+new Vector2(x*sign,y);
        for(int k=-1;k<=1;k+=2)
        {
            GaugeStroke(s,Point(-10,0),Point(4,k*13),1.65f,gold);
            GaugeStroke(s,Point(4,k*13),Point(16,k*3),1.65f,gold);
            GaugeStroke(s,Point(16,k*3),Point(40,0),1.45f,shine);
            GaugeStroke(s,Point(8,k*6),Point(22,k*6),1.1f,gold);
            GaugeStroke(s,Point(22,k*6),Point(30,0),1.1f,gold);
            GaugeStroke(s,Point(-40,k*11),Point(-65,k*11),1,gold);
            GaugeStroke(s,Point(-41,k*11),Point(-37,k*8),1,gold);
        }
        GaugeGem(s,origin.x+sign*3,60,9,10,shine);
        GaugeGem(s,origin.x+sign*3,60,7,8,new Color(.12f,.042f,.044f));
        GaugeGem(s,origin.x+sign*3,60,4,5,new Color(.9f,.19f,.1f));
        GaugeGem(s,origin.x+sign*3,58,1.6f,1.7f,Color.white);
        GaugeGem(s,origin.x+sign*17,60,3,3,gold);
    }

    bool EnemyBanner(StoryCanvas s,string status=null)
    {
        int id=fight.BannerTarget;
        if(id==Encounter.NoEnemy)return false;
        var mob=id<0?null:fight.Mobs[id];
        int hp=mob==null?fight.Spirit:mob.Hp;
        int max=fight.MaximumHp(id);
        string title=fight.EnemyName(id),amount=hp+" / "+max;
        float nameWidth=s.TextWidth(22,title);
        float half=(nameWidth+22+s.TextWidth(17,amount))*.5f;
        float margin=Mathf.Max(113,half+21);
        float ratio=Mathf.Clamp01(hp/(float)max);
        if(gaugeFight!=fight || gaugeMob!=mob || fight.Time<gaugeTime)
            damageTail=ratio;
        else damageTail=Mathf.Max(ratio,damageTail-.32f*(fight.Time-gaugeTime));
        gaugeFight=fight;gaugeMob=mob;gaugeTime=fight.Time;

        Color gold=new Color(.78f,.536f,.26f),shine=new Color(1,.846f,.526f);
        Color shade=new Color(.026f,.027f,.053f,.95f);
        s.Round(new Rect(407,10,466,68),18,new Color(.023f,.041f,.07f,.82f),new Color(.071f,.032f,.047f,.89f));
        s.StartBrush();
        GaugeBand(s,199,10,shade);
        GaugeBand(s,198,8.5f,gold);
        GaugeBand(s,197,7,new Color(.145f,.039f,.049f));
        GaugeBand(s,196,6,new Color(.23f,.071f,.073f));
        s.EndBrush();
        float w=392*ratio;
        if(damageTail>ratio)s.Box(new Rect(444+w,54,392*damageTail-w,12),new Color(1,.687f,.29f));
        if(w>0)
        {
            s.Image(Texture2D.whiteTexture,new Rect(444,54,w,12),new Color(.68f,.034f,.065f),new Color(.97f,.135f,.073f));
            s.Box(new Rect(444,54,w,2),new Color(1,.57f,.38f,.77f));
            s.Box(new Rect(444,62,w,4),new Color(.32f,.012f,.03f,.42f));
            s.Box(new Rect(444+w-1,54,1.5f,12),shine);
        }
        s.StartBrush();
        for(int j=1;j<10;j++)
        {
            float x=444+39.2f*j;
            GaugeStroke(s,new Vector2(x,54),new Vector2(x,j==5?66:59),1.2f,new Color(.17f,.021f,.02f,.65f));
        }
        for(int side=-1;side<=1;side+=2)
        {
            GaugeWings(s,side,gold,shine);
            float x=640+side*margin;
            GaugeStroke(s,new Vector2(x,33),new Vector2(640+side*181,33),1,gold);
            GaugeGem(s,x,33,5,4,gold);
            GaugeGem(s,640+side*184,33,3,3,shine);
        }
        s.EndBrush();
        s.Text(640-half,32,22,title,shine);
        s.Text(640-half+nameWidth+22,33,17,amount,paper);
        bool perfect=fight.PerfectAge<.74f;
        bool counter=fight.CounterHit && fight.HitAge<.47f;
        if(counter)status="반격  ·  "+fight.LastCharmDamage+" 피해";
        else if(perfect)status="완벽 회피";
        if(!string.IsNullOrEmpty(status))
        {
            float span=Mathf.Min(530,s.TextWidth(17,status)+42);
            s.Round(new Rect(640-span*.5f,81,span,31),10,inkBlue);
            s.Text(640,96,17,status,perfect || counter?new Color(.52f,1,.96f):amber,true);
        }
        return true;
    }

    string CombatStatus()
    {
        if(fight.Calling)return fight.SourceLit?"목소리의 근원":"엄마의 목소리";
        if(fight.Stunned>0)return "봉인  ·  무방비";
        if(fight.Surge && fight.Mist)return fight.LanternLit?"물살귀  ·  수면 아래":"잠수";
        if(fight.Surge && fight.Storm)return "범람";
        if(fight.Tiger && fight.Enraged)return "광폭화";
        if(fight.Hurt>0)return "피격   −"+fight.LastHurt;
        if(fight.Dodge>0)return "회피 성공";
        if(fight.OutOfReach>0)return "금련진   ·   사거리 밖";
        if(fight.LotusAge<1.25f)return "금련진   ·   "+fight.LotusHits+"명 적중";
        if(fight.BurnsLeft>0)return "홍염부   ·   남은 피해 "+fight.BurnsLeft+"회";
        if(fight.Nets || fight.Rescue)return (fight.Nets?"그물귀":"물귀")+" 처치   "+(fight.Mobs.Length-fight.Alive)+" / "+fight.Mobs.Length;
        if(fight.State==ActionState.Waiting || fight.Tiger || fight.EchoFight || fight.Surge)return null;
        return fight.Alive>0?"남은 물귀   "+fight.Alive+" / "+fight.Mobs.Length:null;
    }
}
