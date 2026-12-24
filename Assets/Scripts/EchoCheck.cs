using UnityEngine;
using GYH;
using System.Collections;

public sealed partial class FerryGame
{
    IEnumerator CheckEchoReel(WaitForEndOfFrame end)
    {
        quests=new FerryQuests{Main=QuestStage.Complete,Delivery=QuestStage.Complete,Hunt=QuestStage.Complete,
            Guest=QuestStage.Complete,Lights=CrossingStep.Complete,TotalXp=2450,Potions=26,Across=true,
            Flood=FloodStep.Complete,Shrine=ShrineStep.Complete,WestLit=true,EastLit=true,Echo=EchoStep.Battle};
        Scene(true);
        feedback.CaptureFrame=0;
        StartWillowBattle(Encounter.EchoCourt(2450,0));
        const float dt=1f/30;
        int phase=-1,last=-1;
        bool hidden=false,revealed=false,extinguished=false;
        for(int k=0;k<1210;k++)
        {
            feedback.CaptureFrame=k;
            if(fight.Calling && fight.VoiceLeft<fight.VoiceSpan-1.32f && !fight.LanternLit)ToggleLantern();
            bool roll=motor.Cooldown<=0 && fight.NextSound<.14f;
            bool cast=fight.Time>2 && (!fight.Calling || fight.VoiceLeft<.84f) && (!fight.ShrineDark || fight.Waves>=5);
            if(fight.Calling && fight.SourceLit && fight.VoiceLeft<.84f)cast=true;
            fight.Tick(dt,roll?(motor.Position.x>0?-1:1):0,0,false,roll,cast,cast && fight.LotusReady,cast,feedback.Pause(dt));
            if(fight.ShrineDark && phase<0){phase=k;Debug.Log("GYH cry61 change "+k);}
            if(fight.Finished && last<0)last=k;
            float gain=.35f;
            MixBoss(ref gain,dt);
            RefreshHero();
            hidden|=fight.EchoShield;
            revealed|=fight.SourceLit;
            extinguished|=fight.ShrineDark && !lamps[0].activeSelf && !lamps[1].activeSelf;
            yield return end;
            CaptureScene("cry61-"+k.ToString("D3"),true);
            if(last>=0 && k-last>=12){last=k;break;}
        }
        Debug.LogFormat("GYH cry61 {0} voices {1} waves {2} perfect {3} hp {4} boss {5} seals {6} music {7}",
            fight.State,fight.VoiceCalls,fight.Waves,fight.PerfectDodges,fight.Health,fight.Mobs[0].Hp,fight.SealsBroken,tideSong.clip.length);
        if(phase<0 || !hidden || !revealed || !extinguished || fight.SealsBroken<2 || !tideSong.clip || !tideDrums.clip ||
            tideSong.clip.samples!=tideDrums.clip.samples || fight.State!=ActionState.Cleared)
        {Application.Quit(8);yield break;}
        Debug.Log("GYH cry61 passed "+last);
    }
}
