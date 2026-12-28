using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    System.Collections.IEnumerator CheckWitness(WaitForEndOfFrame end,string key)
    {
        int xp=quests.TotalXp,coins=quests.Coins,pots=quests.Potions;
        if(!InnRoute || !quests.WitnessOpen || quests.AdvanceWitness(fight,QuestStage.Available))
        {NightError("witness prerequisite");yield break;}
        Interact();yield return end;CaptureScene("witness-pier");
        ConfirmNight();NightInput(true,false);
        if(!InnRoute || sailingHome || !quests.InBeyond){NightError("cancel return");yield break;}
        Interact();ConfirmNight(true);pageTime=8;NightInput(false,false);
        if(motor.Beyond || !motor.Temple){NightError("regular ferry");yield break;}
        Interact();ConfirmNight();pageTime=8;NightInput(false,false);
        if(!InnRoute){NightError("direct voyage");yield break;}
        Interact();ConfirmNight();pageTime=4;NightInput(false,false);
        yield return end;CaptureScene("witness-crossing");
        pageTime=8;NightInput(false,false);
        if(quests.InBeyond || quests.InVale || motor.Vale || !fight.Training || !village)
        {NightError("return to mortal world");yield break;}
        arrivalFade=noticeTime=0;
        motor.Position=FerryQuests.Arrival;RefreshHero();Interact();
        if(page!=Page.Menu){NightError("host menu");yield break;}
        yield return end;CaptureScene("witness-menu");
        Choose(false);
        if(page!=Page.Detail){NightError("side quest access");yield break;}
        Open(Page.Menu);Choose(true);
        if(!WitnessTalk){NightError("inn offer");yield break;}
        WitnessInput(true,false);
        if(quests.Witness!=QuestStage.Available){NightError("cancel offer");yield break;}
        Interact();Choose(true);
        for(int j=0;j<10 && WitnessTalk;j++)
        {
            if(verse==3){yield return end;CaptureScene("witness-host");}
            AdvanceWitnessStory();
        }
        StoreBook(key,quests);quests=LoadBook(key);Scene(true);
        if(quests.Witness!=QuestStage.Accepted || quests.AdvanceWitness(fight,QuestStage.Accepted))
        {NightError("witness accept");yield break;}
        motor.Position=FerryQuests.WetBoards+new V(1.27f,0,-1.68f);
        motor.Yaw=motor.Facing=0;fight.LightLantern(false);RefreshHero();
        if(!AtWetBoards || quests.AdvanceWitness(fight,QuestStage.Accepted)){NightError("dark wharf");yield break;}
        Interact();yield return end;CaptureScene("witness-trail");
        if(!fight.LanternLit || WitnessTalk || !wetTrail.gameObject.activeSelf){NightError("trail");yield break;}
        Interact();AdvanceWitnessStory();WitnessInput(true,false);
        if(quests.Witness!=QuestStage.Accepted || littleSoha.gameObject.activeSelf){NightError("cancel recollection");yield break;}
        Interact();
        for(int j=0;j<10 && WitnessTalk;j++)
        {
            if(verse==2){yield return end;CaptureScene("witness-child");}
            AdvanceWitnessStory();
        }
        if(quests.Witness!=QuestStage.Ready || quests.AdvanceWitness(fight,QuestStage.Ready))
        {NightError("return to host");yield break;}
        StoreBook(key,quests);quests=LoadBook(key);Scene(true);Interact();Choose(true);
        for(int j=0;j<witnessReport.Length && WitnessTalk;j++)
        {
            if(verse==2 || verse==LedgerPage || verse==SignedPage)
            {
                pageTime=2;Follow();yield return end;
                CaptureScene(verse==2?"witness-supper":verse==LedgerPage?"witness-ledger":"witness-letter");
            }
            if(verse==SignedPage){WitnessInput(true,false);break;}
            AdvanceWitnessStory();
        }
        if(quests.HasTestimony || quests.TotalXp!=xp){NightError("unclaimed testimony");yield break;}
        Interact();Choose(true);
        for(int j=0;j<witnessReport.Length && WitnessTalk;j++)AdvanceWitnessStory();
        StoreBook(key,quests);quests=LoadBook(key);Scene(true);Interact();Choose(true);
        if(!ShowingTestimony){NightError("read testimony again");yield break;}
        AdvanceWitnessStory();
        if(!quests.HasTestimony || quests.TotalXp!=xp+FerryQuests.WitnessXp || quests.Potions!=pots+FerryQuests.WitnessPotions ||
            quests.Coins!=coins+FerryQuests.WitnessCoins || quests.AdvanceWitness(fight,QuestStage.Ready))
        {NightError("witness single payout");yield break;}
        Debug.Log("GYH witness: both ferry routes, cancellation, inn, lantern, child, supper, ledger, testimony, reload and single reward passed");
        yield return CheckAnswer(end,key);
        // The enclosing test also checks a normal return after the new quest.
        quests.InBeyond=true;EnterTemple(false,true);
    }
}
