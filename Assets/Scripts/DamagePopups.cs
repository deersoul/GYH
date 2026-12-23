using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    // Newest number owns its spot. Older hits rise above it, even for simultaneous area hits.
    readonly Rect[] hitLabels=new Rect[32];
    static readonly string[] damageDigits=new string[512];
    static string Loss(int n)
    {
        if(n>=damageDigits.Length)return "-"+n;
        return damageDigits[n]??(damageDigits[n]="-"+n);
    }
    void DrawDamage(StoryCanvas s)
    {
        int used=0;
        for(int i=0;i<Mathf.Min(fight.ImpactCount,fight.Impacts.Length);i++)
        {
            var hit=fight.Impacts[(fight.ImpactCount-1-i)%fight.Impacts.Length];
            float age=fight.Time-hit.At;
            if(age>.78f)break;
            bool burn=hit.Kind==Encounter.HitKind.Burn;
            bool counter=hit.Kind==Encounter.HitKind.Counter;
            bool lotus=hit.Kind==Encounter.HitKind.Lotus;
            bool boss=hit.Target<0 || (fight.MobBoss && hit.Target==0);
            Color tint=burn?new Color(1,.51f,.22f):counter?new Color(.47f,1,.96f):
                lotus?new Color(1,.79f,.28f):new Color(1,.94f,.75f);
            float h=fight.Training?2.08f:fight.Tiger?2.21f:boss?2.48f:2.05f;
            Vector3 p=cam.WorldToViewportPoint(World(hit.Origin)+Vector3.up*h);
            float x=(p.x*Screen.width-s.x0)/s.scale,y=((1-p.y)*Screen.height-s.y0)/s.scale;
            // Existing burns keep ticking in the fog without pointing at the real tiger.
            if(fight.TigerHidden){x=640;y=191;}
            else if(p.z<0 || x<0 || x>1280 || y>720)continue;
            float lift=age/.78f;
            x=Mathf.Clamp(x+(burn?-1:1)*(boss?(fight.Tiger && !fight.TigerHidden?117:69)+lift*23:10+lift*18),42,1238);
            y=Mathf.Clamp(y-16-61*lift,138,608);
            int size=(counter?36:burn?24:lotus?31:28)+(age<.115f?4:0);
            float width=hit.Amount>=100?95:72;
            var box=new Rect(x-width*.5f,y-20,width,40);
            for(int retry=0;retry<=used;retry++)
            {
                int j=0;
                while(j<used && !box.Overlaps(hitLabels[j]))j++;
                if(j==used)break;
                box.y=hitLabels[j].yMin-box.height;
                if(box.y<114){box.x+=x>640?-97:97;box.y=y-20;}
            }
            hitLabels[used++]=box;
            if(labelCount<labels.Length)labels[labelCount++]=box;
            x=box.center.x;y=box.center.y;
            tint.a=Mathf.Clamp01((.78f-age)/.26f);
            string label=Loss(hit.Amount);
            Color edge=new Color(.07f,.025f,.029f,tint.a);
            s.Text(x-1.5f,y-1,size,label,edge,true);
            s.Text(x+1.5f,y+2,size,label,edge,true);
            s.Text(x,y,size,label,tint,true);
        }
    }
}
