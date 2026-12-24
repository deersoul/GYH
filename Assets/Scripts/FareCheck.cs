using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    System.Collections.IEnumerator CheckFareScene(WaitForEndOfFrame end)
    {
        string key=BookKey+".Fare."+System.Guid.NewGuid().ToString("N");
        try
        {
            EnterTemple(false,true);
            for(int j=0;j<180 && !AtMujin;j++)fight.Tick(1f/30,0,1,false,false,false);
            if(!AtMujin || fight.Alive!=0){FareError("pier");yield break;}
            int coins=quests.Coins,pots=quests.Potions,xp=quests.TotalXp;
            RefreshHero();yield return end;CaptureScene("fare-pier");
            Interact();
            if(!FareTalk){FareError("offer");yield break;}
            yield return end;CaptureScene("fare-mujin");
            FareInput(true,false);
            if(quests.Fare!=QuestStage.Available){FareError("closed offer");yield break;}
            Interact();
            for(int j=0;j<10 && FareTalk;j++)ConfirmFare();
            if(fight.Alive!=5 || !wanderers[0].gameObject.activeSelf){FareError("spawn");yield break;}
            noticeTime=0;
            RefreshHero();yield return end;CaptureScene("fare-shore");
            var spirit=wanderers[0];
            motor.Position=SpiritShore.Haunts[0]+new V(0,0,3);
            cam.transform.position=spirit.position+spirit.forward*2.92f+Vector3.up*1.53f;
            cam.transform.LookAt(spirit.position+Vector3.up*1.19f);
            yield return end;CaptureScene("night-wanderer");
            cam.transform.position=spirit.position+spirit.forward*1.74f+spirit.right*1.98f+Vector3.up*1.54f;
            cam.transform.LookAt(spirit.position+Vector3.up*1.17f);
            yield return end;CaptureScene("wanderer-side");
            motor.Position=SpiritShore.Mujin+new V(0,0,2);RefreshHero();
            for(int n=0;n<5 && fight.Alive>0;n++)
            {
                int id=Hollow.Nearest(SpiritShore.Haunts,motor.Position,quests.FareSlain);
                FaceNextSpirit();
                for(int j=0;j<260 && fight.Pursuers==0;j++)
                    fight.Tick(1f/30,0,1,false,false,false);
                if(fight.Pursuers==0){FareError("approach "+id);yield break;}
                int before=fight.Alive,priorSlain=quests.FareSlain;
                for(int j=0;j<450 && !fight.Finished && fight.Alive==before;j++)
                {
                    fight.Tick(1f/30,0,0,false,false,true,true,true);
                    if(j==21 && n==0){RefreshHero();yield return end;CaptureScene("fare-hunt");}
                }
                SaveBook();
                if(fight.Finished || fight.Alive==before || quests.Myeongjeon+fight.Alive!=5)
                {FareError("drop "+id);yield break;}
                CollectMemories(priorSlain);
                if(wishes==0){FareError("memory");yield break;}
                if(n==0){RefreshHero();yield return end;CaptureScene("fare-memory");}
                StoreBook(key,quests);quests=LoadBook(key);
                EnterTemple(false,true);
                if(n==0)
                {
                    RefreshHero();yield return end;CaptureScene("fare-reload");
                    int saved=quests.Myeongjeon;
                    bool captured=false;
                    for(int j=0;j<1200 && !fight.Finished;j++)
                    {
                        fight.Tick(1f/30,0,fight.Pursuers==0?1:0,false,false,false);
                        if(captured || fight.Pursuers==0)continue;
                        RefreshHero();
                        for(int k=0;k<wanderers.Length;k++)
                        {
                            var warning=fight.Mobs[k].Warning;
                            if(warning<=0 || warning>.12f)continue;
                            var attacker=wanderers[k];
                            cam.transform.position=attacker.position+attacker.forward*2.24f+attacker.right*1.65f+Vector3.up*1.57f;
                            cam.transform.LookAt(attacker.position+Vector3.up*1.22f+attacker.forward*.2f);
                            yield return end;CaptureScene("wanderer-attack");
                            captured=true;break;
                        }
                    }
                    SaveBook();
                    if(!fight.Finished || saved!=quests.Myeongjeon){FareError("loss");yield break;}
                    EnterTemple(fight.Gatekeeper,true);
                    if(fight.Alive+saved!=5){FareError("retry");yield break;}
                    motor.Position=SpiritShore.Mujin+new V(0,0,2);
                    RefreshHero();Interact();ConfirmFare();
                    if(FareTalk || quests.Fare!=QuestStage.Accepted){FareError("reminder");yield break;}
                }
            }
            if(quests.Fare!=QuestStage.Ready || fight.Alive!=0 || quests.Coins!=coins){FareError("ready");yield break;}
            motor.Position=SpiritShore.Mujin+new V(0,0,2);
            RefreshHero();yield return end;CaptureScene("fare-ready");
            Interact();ConfirmFare();FareInput(false,false);
            yield return end;CaptureScene("fare-pay");
            FareInput(true,false);
            if(quests.Myeongjeon!=5 || quests.Fare!=QuestStage.Ready){FareError("cancel");yield break;}
            Interact();ConfirmFare();ConfirmFare();
            if(quests.Fare!=QuestStage.Complete){FareError("payment");yield break;}
            pageTime=1.67f;FareInput(false,false);
            yield return end;CaptureScene("fare-paid");
            for(int j=0;j<8 && FareTalk;j++)ConfirmFare();
            StoreBook(key,quests);quests=LoadBook(key);
            EnterTemple(false,true);
            if(quests.Fare!=QuestStage.Complete || fight.Alive!=0 || quests.Myeongjeon!=0 ||
                quests.Coins!=coins || quests.Potions!=pots+5 || quests.TotalXp!=xp+1650 || quests.PayFare(fight))
            {FareError("reward");yield break;}
            ReturnFromTemple();LeaveVale();
            Debug.Log("GYH fare: boatman, hunt, partial reload, loss, retry, reminder, cancel, payment and single reward passed");
        }
        finally{PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
    }
    void FareError(string why)
    {
        Debug.LogError("GYH fare failed at "+why+" "+quests.Fare+" "+quests.Myeongjeon+" "+fight.Health);
        Application.Quit(123);
    }
}
