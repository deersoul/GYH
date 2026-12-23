using UnityEngine;
using GYH;
using System.Collections;

public sealed partial class FerryGame
{
    IEnumerator CheckTiger(WaitForEndOfFrame end)
    {
        village=portrait=inspectKeeper=false;
        fight=Encounter.Forest(580,FerryQuests.Tracks,100);
        fight.BeginTigerIntro();
        fight.LightLantern(true);
        SyncProps();
        Open(Page.Play);
        RefreshHero();
        const float dt=1f/30;
        int phase=-1,last=-1,prior=0;
        bool hidden=false,revealed=false;
        for(int k=0;k<1050;k++)
        {
            feedback.CaptureFrame=k;
            if(fight.Images && fight.SplitAge>.78f && !fight.LanternLit)ToggleLantern();
            bool roll=motor.Cooldown<=0 && fight.State==ActionState.Warning && fight.Remaining<.14f;
            bool cast=fight.Time>1 && (!fight.Enraged || fight.Waves>=prior+2);
            fight.Tick(dt,roll?(motor.Position.x>0?1:-1):0,0,false,roll,cast,
                cast && fight.LotusReady,cast,feedback.Pause(dt));
            fight.TrackTiger(dt);
            if(fight.Enraged && phase<0){prior=fight.Waves;phase=k;Debug.Log("GYH hunt59 change "+k);}
            if(fight.Finished && last<0)last=k;
            float gain=.35f;
            MixBoss(ref gain,dt);
            RefreshHero();
            hidden|=tiger.PackVisible && fight.TigerHidden;
            revealed|=tiger.PackVisible && fight.LanternLit;
            yield return end;
            CaptureScene("hunt59-"+k.ToString("D3"),true);
            if(last>=0 && k-last>=15){last=k;break;}
        }
        Debug.LogFormat("GYH hunt59 {0} packs {1} waves {2} perfect {3} hp {4} boss {5} numbers {6} music {7}",fight.State,fight.Calls,fight.Waves,fight.PerfectDodges,fight.Health,fight.Spirit,fight.ImpactCount,tideSong.clip.length);
        if(phase<0 || !hidden || !revealed || fight.Waves<prior+2 || !tideSong.clip || !tideDrums.clip ||
            tideSong.clip.samples!=tideDrums.clip.samples || fight.State!=ActionState.Cleared)
        {Application.Quit(8);yield break;}
        Debug.Log("GYH hunt59 passed "+last);
    }
}
