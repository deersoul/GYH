using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    void FinishAnswerTalk()
    {
        for(int i=0;i<16 && AnswerTalk;i++)AnswerInput(false,true);
    }
    System.Collections.IEnumerator CheckAnswer(WaitForEndOfFrame end,string key)
    {
        motor.Position=FerryQuests.AnswerPier;RefreshHero();Interact();
        if(!carryingWrit || !OnRiver){NightError("answer boat");yield break;}
        NightInput(true,false);
        if(motor.Vale || carryingWrit){NightError("answer cancel crossing");yield break;}
        motor.Position=FerryQuests.AnswerPier;RefreshHero();Interact();
        pageTime=4;NightInput(false,false);yield return end;CaptureScene("answer-trip");
        pageTime=8;NightInput(false,false);
        if(!motor.Beyond || carryingWrit){NightError("answer landing");yield break;}
        arrivalFade=noticeTime=0;
        motor.Position=StillTown.Seoyul+new V(0,0,1.9f);RefreshHero();Interact();
        yield return end;CaptureScene("answer-offer");
        AnswerInput(true,false);
        if(quests.Answer!=AnswerStep.Offer){NightError("answer cancel");yield break;}
        Interact();FinishAnswerTalk();
        motor.Position=Tribunal.Gate+new V(0,0,2);RefreshHero();Interact();
        if(quests.Answer!=AnswerStep.Submit || !motor.TribunalHall){NightError("answer submit");yield break;}
        motor.Position=Tribunal.Desk+new V(0,0,2);RefreshHero();Interact();FinishAnswerTalk();
        if(quests.Answer!=AnswerStep.Chains){NightError("answer desk");yield break;}
        foreach(int id in new[]{1,0,2})
        {
            V spot=FerryQuests.Shackles[id]+new V(0,0,2);
            motor.Position=spot;motor.Facing=motor.Yaw=Mathf.PI;fight.LightLantern(false);RefreshHero();
            if(quests.AdvanceAnswer(fight,AnswerStep.Chains)){NightError("answer dark chain");yield break;}
            Interact();
            if(!fight.LanternLit || !chainSeals[id].gameObject.activeSelf){NightError("answer seal "+id);yield break;}
            if(id==1){noticeTime=0;yield return end;CaptureScene("answer-seals");}
            Interact();
            if(id==1){StoreBook(key,quests);quests=LoadBook(key);EnterTemple(false,true);motor.Position=spot;RefreshHero();}
            if(!fight.ReleaseGuards || fight.Alive!=1 || fight.Mobs[id].Hp!=Encounter.BoundJailerHp || AtAnswer)
            {NightError("answer jailer "+id);yield break;}
            for(int j=0;j<600 && fight.Alive>0 && !fight.Finished;j++)
                fight.Tick(1f/30,0,0,false,false,true,true,true);
            SaveBook();
            if(fight.Alive!=0 || quests.BrokenChains!=quests.FreedGuards){NightError("answer battle "+id);yield break;}
        }
        if(quests.Answer!=AnswerStep.Writ){NightError("answer writ");yield break;}
        motor.Position=Tribunal.Desk+new V(0,0,2);RefreshHero();Interact();
        pageTime=2;yield return end;CaptureScene("answer-writ");FinishAnswerTalk();
        if(quests.Answer!=AnswerStep.Mirror){NightError("answer mirror");yield break;}
        motor.Position=FerryQuests.MirrorStep;RefreshHero();Interact();FinishAnswerTalk();
        if(!motor.Road || quests.Answer!=AnswerStep.Father){NightError("answer road");yield break;}
        motor.Position=Yucheon.Father+new V(0,0,2);arrivalFade=noticeTime=0;RefreshHero();Interact();
        for(int i=0;i<=KnotVerse && AnswerTalk;i++)AnswerInput(false,true);
        AnswerInput(true,false);
        if(quests.FatherFree || !fatherChains.gameObject.activeSelf){NightError("answer cancel meeting");yield break;}
        Interact();
        for(int i=0;i<14 && AnswerTalk;i++)
        {
            pageTime=i==1?.29f:2;Follow();yield return end;
            if(i==0)CaptureScene("answer-bound");
            if(i==1 || i==5 || i==7 || i==8)
                CaptureScene(i==1?"answer-reunion":i==5?"answer-supper":i==7?"answer-father":"answer-knot");
            AnswerInput(false,true);
        }
        StoreBook(key,quests);quests=LoadBook(key);EnterRoad(false,true);
        if(!quests.HasFatherKnot || fatherChains.gameObject.activeSelf){NightError("answer freedom");yield break;}
        int xp=quests.TotalXp,pots=quests.Potions,coins=quests.Coins;
        motor.Position=FerryQuests.Scribe+new V(0,0,1);RefreshHero();Interact();
        for(int i=0;i<10 && AnswerTalk;i++)
        {
            pageTime=2.5f;Follow();yield return end;
            if(i==5)CaptureScene("answer-warning");
            if(i==0 || i==4 || i==7)CaptureScene(i==0?"answer-seoyul":i==4?"answer-ledger":"answer-reveal");
            AnswerInput(false,true);
        }
        StoreBook(key,quests);quests=LoadBook(key);EnterRoad(false,true);
        motor.Position=Yucheon.Father+new V(0,0,2);RefreshHero();Interact();
        if(!MoonTalk || moonScene!=WolhaStep.Offer){NightError("answer revisit");yield break;}
        MoonInput(true,false);
        if(quests.Answer!=AnswerStep.Complete || quests.TotalXp!=xp+2000 || quests.Coins!=coins+5 || quests.Potions!=pots+7 ||
            quests.AdvanceAnswer(fight,AnswerStep.Ledger)){NightError("answer single payout");yield break;}
        Debug.Log("GYH answer: ferry, testimony, 3 seals, guards, reload, writ, mirror, father, knot, 69 names, revisit and single reward passed");
        yield return CheckWolha(end,key);
    }
}
