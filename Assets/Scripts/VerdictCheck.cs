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
        for(int i=0;i<6 && ReadingVerdict;i++)ConfirmVerdict();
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
        for(int i=0;i<6 && ReadingVerdict;i++)ConfirmVerdict();
        if(!fight.Sentencer){NightError("sentencer start");yield break;}
        cam.transform.position=judge.TransformPoint(new Vector3(-1.24f,1.32f,3.51f));
        cam.transform.LookAt(judge.TransformPoint(new Vector3(0,1.12f,0)));
        yield return end;CaptureScene("sentencer-full");
        fight.Tick(1.75f,0,0,false,false,false);
        RefreshHero();UpdateScore();
        if(!tideSong.clip || tideSong.clip.name!="UnbrokenSentence"){NightError("sentence theme");yield break;}
        yield return end;CaptureScene("sentence-title");
        fight.Health=1;
        for(int i=0;i<230 && !fight.Finished;i++)fight.Tick(1f/30,0,0,false,false,false);
        if(!fight.Finished){NightError("chain hit");yield break;}
        SaveBook();EnterTribunal(true,true);
        bool line=false,circle=false,spikes=false,chain=false,wrath=false;
        bool cut=false,proof=false,opened=false;
        for(int i=0;i<2200 && fight.Alive>0 && !fight.Finished;i++)
        {
            var m=fight.Mobs[0];
            if(fight.Wrath && fight.BossFilm>0)
            {
                if(m.Hp!=Encounter.SentencerHp/2 || !fight.Forgery || fight.LanternLit){NightError("sentence threshold");yield break;}
                if(!cut && fight.FilmAge>2.41f)
                {
                    RefreshHero();UpdateScore();yield return end;CaptureScene("sentence-break");
                    cut=true;
                }
            }
            if(fight.Forgery && fight.BossFilm<=0)
            {
                fight.LightLantern(true);
                if(!proof)
                {
                    V towards=fight.Original-motor.Position;
                    motor.Yaw=Mathf.Atan2(towards.x,towards.z);
                    RefreshHero();yield return end;CaptureScene("true-edict");
                    proof=true;
                }
                V seek=fight.CanBreakSeal?new V():(fight.Original-motor.Position).Unit.Turn(-motor.Yaw);
                fight.Tick(1f/30,seek.x,seek.z,false,false,true);
                if(fight.EdictBurst>0)
                {
                    opened=true;
                    V towardBoss=fight.Mobs[0].Position-motor.Position;
                    motor.Yaw=Mathf.Atan2(towardBoss.x,towardBoss.z);
                }
                continue;
            }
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
        if(quests.Verdict!=VerdictStep.Scroll || !cut || !opened || !line || !circle || !chain || !spikes){NightError("sentencer end "+fight.Mobs[0].Hp);yield break;}
        FinishSentencer();
        StoreBook(key,quests);quests=LoadBook(key);EnterTemple(false,true);
        motor.Position=Tribunal.Desk+new V(0,0,5);RefreshHero();yield return end;CaptureScene("tribunal-desk");
        motor.Position=Tribunal.Desk+new V(0,0,2);
        fight.LightLantern(false);RefreshHero();Interact();
        if(ReadingVerdict || !fight.LanternLit){NightError("unlit scroll");yield break;}
        Interact();VerdictInput(true,false);
        if(ReadingVerdict || quests.Verdict!=VerdictStep.Scroll){NightError("scroll cancel");yield break;}
        Interact();
        for(int i=0;i<18 && ReadingVerdict;i++)
        {
            if(verse==1 || verse==5 || verse==7 || verse==8 || verse==9 || verse==11 || verse==12)
            {
                pageTime=2;Follow();yield return end;CaptureScene(verse==1?"verdict":verse==5?"verdict-ink":verse==7?"father-note":verse==8?"father-plea":verse==9?"father-supper":verse==11?"father-tear":"court-witness");
            }
            ConfirmVerdict();
        }
        if(quests.Verdict!=VerdictStep.Complete || quests.TotalXp!=xp+FerryQuests.VerdictXp+5*115+710 ||
           quests.Potions!=pots+FerryQuests.VerdictPotions || quests.Coins!=coins+FerryQuests.VerdictCoins ||
           quests.AdvanceVerdict(fight,VerdictStep.Scroll)){NightError("verdict reward "+(quests.TotalXp-xp));yield break;}
        motor.Position=Tribunal.Exit-new V(0,0,1.45f);noticeTime=0;RefreshHero();yield return end;CaptureScene("tribunal-return");Interact();
        StoreBook(key,quests);quests=LoadBook(key);EnterTemple(false,true);
        if(!AtNight || quests.InTribunal || quests.Verdict!=VerdictStep.Complete){NightError("court exit");yield break;}
        Debug.Log("GYH verdict: lantern, five jailers, reload, theme, chains, defeat, retry, spikes, half health, lantern, edict broken, scroll, note, single reward and exit passed");
    }
}
