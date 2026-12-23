using UnityEngine;
using GYH;
using System.Collections;

public sealed partial class FerryGame
{
    IEnumerator CheckKeeper(WaitForEndOfFrame end)
    {
        Scene(false);
        fight=new Encounter();
        fight.AwakenKeeper();
        fight.Ghost=motor.Position+new V(.3f,0,4.7f);
        motor.Zoom=5.94f;
        motor.Pitch=.31f;
        const float dt=1f/30;
        int phase=-1,last=-1;
        for(int k=0;k<660;k++)
        {
            feedback.CaptureFrame=k;
            bool swing=!fight.CastingSurf && fight.State==ActionState.Warning && fight.Remaining<.12f;
            bool surf=false;
            if(fight.CastingSurf && fight.State==ActionState.Impact)
            {
                for(int j=0;j<fight.Surges;j++)
                {
                    float ahead=V.Dot(motor.Position-fight.Ghost,fight.OarAxis)-fight.Front(j);
                    if(ahead>0 && ahead<fight.SurfSpeed*.128f)surf=true;
                }
            }
            bool roll=motor.Cooldown<=0 && (swing || surf);
            bool cast=fight.Crests>=2 && (!fight.HighTide || fight.Crests>=5);
            V dir=fight.Ghost-motor.Position;
            bool back=fight.Crests>=2 && !fight.HighTide && dir.Length>3.05f;
            float step=roll?(motor.Position.x>0?-1:1):0;
            fight.Tick(dt,step,back && !roll?1:0,false,roll,cast,
                cast && fight.LotusReady,cast && !fight.HighTide,feedback.Pause(dt));
            if(fight.HighTide && phase<0){phase=k;Debug.Log("GYH tide change "+k);}
            if(fight.Finished && last<0)last=k;
            float target=Mathf.Atan2(dir.x,dir.z);
            motor.Yaw=Mathf.LerpAngle(motor.Yaw*Mathf.Rad2Deg,target*Mathf.Rad2Deg,.15f)*Mathf.Deg2Rad;
            float gain=.35f;
            MixBoss(ref gain,dt);
            RefreshHero();
            yield return end;
            CaptureScene("tide-"+k.ToString("D3"),true);
            if(last>=0 && k-last>=15){last=k;break;}
        }
        Debug.LogFormat("GYH tide stats {0} sweeps {1} waves {2} perfect {3} hp {4} boss {5} music {6}",fight.State,fight.Sweeps,fight.Crests,fight.PerfectDodges,fight.Health,fight.Spirit,tideSong.clip.length);
        if(phase<0 || fight.Crests<5 || fight.Sweeps<1 || !tideSong.clip || !tideDrums.clip ||
            tideSong.clip.samples!=tideDrums.clip.samples || fight.State!=ActionState.Cleared)
        {Application.Quit(8);yield break;}
        Debug.Log("GYH tide passed "+last);
    }
}
