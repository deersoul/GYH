using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    System.Collections.IEnumerator CheckVerdict(WaitForEndOfFrame end,string key)
    {
        int xp=quests.TotalXp,pots=quests.Potions,coins=quests.Coins;
        motor.Position=StillTown.Seoyul+new V(0,0,1.6f);
        RefreshHero();Interact();
        if(!ReadingVerdict){NightError("verdict offer");yield break;}
        for(int i=0;i<4 && ReadingVerdict;i++)ConfirmVerdict();
        motor.Position=Tribunal.Gate+new V(0,0,2);
        RefreshHero();yield return end;CaptureScene("verdict-gate");
        Interact();
        if(!motor.TribunalHall || fight.LanternLit){NightError("verdict entry");yield break;}
        if(!FieldBounds.Contains(World(Tribunal.Desk)) || !FieldBounds.Contains(World(Tribunal.Exit)))
            {NightError("court outside body and effect bounds");yield break;}
        yield return end;CaptureScene("tribunal-entry");
        int purseBefore=quests.Coins;
        quests.Coins=999;
        yield return end;CaptureScene("purse-three-digits");
        quests.Coins=purseBefore;
        cam.transform.position=new Vector3(5.7f,4.73f,-396.4f);
        cam.transform.LookAt(new Vector3(0,3.5f,-416));
        yield return end;CaptureScene("tribunal-hall");
        motor.Position=Tribunal.Seal+new V(0,0,2);
        RefreshHero();Interact();
        if(!fight.LanternLit || fight.Jailers){NightError("verdict lantern");yield break;}
        yield return end;CaptureScene("tribunal");CaptureChart(Region.Tribunal,"tribunal");
        Interact();
        if(!fight.Jailers || fight.Alive!=5){NightError("jailer spawn");yield break;}
        bool saved=false;
        for(int i=0;i<5 && fight.Alive>0;i++)
        {
            motor.Position=quests.VerdictTarget(fight)+new V(0,0,2.76f);
            int before=fight.Alive;
            for(int j=0;j<470 && fight.Alive==before && !fight.Finished;j++)
            {
                fight.Tick(1f/30,0,0,false,false,true,true,true);
                if(i==0 && j==3){noticeTime=0;RefreshHero();yield return end;CaptureScene("jailers");}
            }
            SaveBook();
            if(!saved && fight.Alive<5 && fight.Alive>0)
            {
                int left=fight.Alive;
                StoreBook(key,quests);quests=LoadBook(key);EnterTemple(false,true);
                if(!motor.TribunalHall || fight.Alive!=left){NightError("jailer reload");yield break;}
                saved=true;
            }
        }
        if(!saved || quests.Verdict!=VerdictStep.Challenge || quests.JailersSlain!=31){NightError("jailers "+fight.Alive);yield break;}
        motor.Position=Tribunal.Arena+new V(0,0,2);
        RefreshHero();Interact();
        yield return end;CaptureScene("sentencer");
        var chin=judge.TransformPoint(new Vector3(0,1.634f,.094f));
        cam.transform.position=chin+new Vector3(1.02f,.054f,3.07f);
        cam.transform.LookAt(chin-Vector3.up*.146f);
        yield return end;CaptureScene("sentencer-portrait");
        for(int i=0;i<4 && ReadingVerdict;i++)ConfirmVerdict();
        if(!fight.Sentencer){NightError("sentencer start");yield break;}
        cam.transform.position=judge.TransformPoint(new Vector3(-1.24f,1.32f,3.51f));
        cam.transform.LookAt(judge.TransformPoint(new Vector3(0,1.12f,0)));
        yield return end;CaptureScene("sentencer-full");
        fight.Health=1;
        for(int i=0;i<230 && !fight.Finished;i++)fight.Tick(1f/30,0,0,false,false,false);
        if(!fight.Finished){NightError("chain hit");yield break;}
        SaveBook();EnterTribunal(true,true);
        bool line=false,circle=false,spikes=false,chain=false,wrath=false;
        for(int i=0;i<2200 && fight.Alive>0 && !fight.Finished;i++)
        {
            var m=fight.Mobs[0];
            if(!wrath && fight.Wrath && m.Warning>.18f && m.Flash<=0)
            {
                RefreshHero();yield return end;CaptureScene("sentencer-edge");
                cam.transform.position=judge.TransformPoint(new Vector3(.84f,1.47f,2.83f));
                cam.transform.LookAt(judge.TransformPoint(new Vector3(0,1.294f,0)));
                yield return end;CaptureScene("sentencer-wrath");wrath=true;
            }
            if(m.Warning>.12f && m.Warning<.55f && (fight.Chains?!line:!circle))
            {
                RefreshHero();yield return end;CaptureScene(fight.Chains?"sentence-chain":"sentence-circle");
                if(fight.Chains)line=true;else circle=true;
            }
            if(m.Splash>.17f && m.Splash<.24f && (fight.Chains?!chain:!spikes))
            {
                RefreshHero();yield return end;CaptureScene(fight.Chains?"iron-chain":"iron-spikes");
                if(fight.Chains)chain=true;else spikes=true;
            }
            bool roll=m.Warning>0 && m.Warning<.22f;
            fight.Tick(1f/30,roll?(motor.Position.x>0?-1:1):0,0,false,roll,true,true,true);
        }
        SaveBook();
        if(quests.Verdict!=VerdictStep.Scroll || !line || !circle || !chain || !spikes){NightError("sentencer end "+fight.Mobs[0].Hp);yield break;}
        FinishSentencer();
        StoreBook(key,quests);quests=LoadBook(key);EnterTemple(false,true);
        motor.Position=Tribunal.Desk+new V(0,0,5);RefreshHero();yield return end;CaptureScene("tribunal-desk");
        motor.Position=Tribunal.Desk+new V(0,0,2);
        fight.LightLantern(false);RefreshHero();Interact();
        if(ReadingVerdict || !fight.LanternLit){NightError("unlit scroll");yield break;}
        Interact();VerdictInput(true,false);
        if(ReadingVerdict || quests.Verdict!=VerdictStep.Scroll){NightError("scroll cancel");yield break;}
        Interact();
        for(int i=0;i<12 && ReadingVerdict;i++)
        {
            if(verse==1 || verse==7 || verse==8)
            {
                pageTime=2;Follow();yield return end;CaptureScene(verse==1?"verdict":verse==7?"father-note":"court-witness");
            }
            ConfirmVerdict();
        }
        if(quests.Verdict!=VerdictStep.Complete || quests.TotalXp!=xp+FerryQuests.VerdictXp+5*115+710 ||
           quests.Potions!=pots+FerryQuests.VerdictPotions || quests.Coins!=coins+FerryQuests.VerdictCoins ||
           quests.AdvanceVerdict(fight,VerdictStep.Scroll)){NightError("verdict reward "+(quests.TotalXp-xp));yield break;}
        motor.Position=Tribunal.Exit-new V(0,0,1.45f);noticeTime=0;RefreshHero();yield return end;CaptureScene("tribunal-return");Interact();
        StoreBook(key,quests);quests=LoadBook(key);EnterTemple(false,true);
        if(!AtNight || quests.InTribunal || quests.Verdict!=VerdictStep.Complete){NightError("court exit");yield break;}
        Debug.Log("GYH verdict: lantern, five jailers, reload, chains, defeat, retry, spikes, scroll, note, single reward and exit passed");
    }
}
