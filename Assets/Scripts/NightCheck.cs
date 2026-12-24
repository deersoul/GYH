using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    System.Collections.IEnumerator CheckNightScene(WaitForEndOfFrame end)
    {
        string key=BookKey+".Night."+System.Guid.NewGuid().ToString("N");
        try
        {
            EnterTemple(false,true);
            int pots=quests.Potions,xp=quests.TotalXp,coins=quests.Coins;
            for(int j=0;j<60 && !AtNight;j++)fight.Tick(1f/30,0,1,false,false,false);
            if(!AtNight){NightError("pier");yield break;}
            RefreshHero();Interact();
            if(!NightOffer){NightError("offer");yield break;}
            NightInput(true,false);
            if(quests.Night!=QuestStage.Available){NightError("decline");yield break;}
            Interact();
            for(int i=0;i<4 && NightOffer;i++)ConfirmNight();
            if(!OnRiver || !traveler.activeSelf || quests.Night!=QuestStage.Accepted){NightError("boarding");yield break;}
            foreach(var voice in calls)
                if(!voice || voice.length<2 || voice.length>4.23f){NightError("voice");yield break;}
            voyage.Tick(5.4f);PoseNight(.05f);
            if(father.clip!=calls[0] || !father.mute){NightError("voice sync");yield break;}
            EndNight(false);
            StoreBook(key,quests);quests=LoadBook(key);EnterTemple(false,true);
            if(quests.Night!=QuestStage.Accepted || motor.Beyond || quests.Coins!=coins){NightError("cancel");yield break;}
            motor.Position=SpiritShore.Mujin+new V(0,0,2);
            RefreshHero();Interact();
            for(int i=0;i<4 && NightOffer;i++)ConfirmNight();
            int heard=0;
            foreach(float time in new[]{2f,5.6f,11.2f,17.3f,21f})
            {
                pageTime=time;voyage.Tick(time-voyage.Time);PoseNight(.05f);
                if(voyage.Call>=0 && father.clip==calls[voyage.Call])heard|=1<<voyage.Call;
                yield return end;CaptureScene(time==2?"night-boat":time==21?"night-choice":"night-call"+voyage.Call);
            }
            if(heard!=7 || !voyage.Listening || quests.FinishNight(fight,voyage)){NightError("calls");yield break;}
            voyage.Tick(5);PoseNight(.05f);
            if(father.clip!=calls[3] || voyage.Call!=3){NightError("last call");yield break;}
            yield return end;CaptureScene("night-last");
            voyage.Tick(4);PoseNight(.05f);yield return end;CaptureScene("night-gate");
            voyage.Tick(3);
            if(!voyage.Done || voyage.Attacked){NightError("safe route");yield break;}
            EndNight(false);
            motor.Position=SpiritShore.Mujin+new V(0,0,2);
            RefreshHero();Interact();
            for(int i=0;i<4 && NightOffer;i++)ConfirmNight();
            pageTime=11.26f;voyage.Tick(pageTime);PoseNight(.05f);
            voyage.Tick(.05f,92);PoseNight(.05f);
            if(voyage.Attacked || voyage.Call!=1){NightError("side glance");yield break;}
            yield return end;CaptureScene("night-side");
            voyage.Tick(.05f,31);StartWake(false);
            if(!WakeFight || !voyage.Attacked || fight.Alive!=3 || father.isPlaying){NightError("ambush");yield break;}
            raidAge=.97f;PoseLeap();
            yield return end;CaptureScene("night-back");
            for(int i=0;i<700 && !fight.Finished;i++)fight.Tick(1f/30,0,0,false,false,false);
            if(!fight.Finished || quests.InBeyond || quests.TotalXp!=xp){NightError("defeat");yield break;}
            StartWake(true);raidAge=2;PoseLeap();
            for(int i=0;i<600 && !fight.Finished && fight.Alive>0;i++)
            {
                bool dodge=false;
                foreach(var mob in fight.Mobs)if(mob.Warning>0 && mob.Warning<.21f)dodge=true;
                fight.Tick(1f/30,dodge?(motor.Position.x>0?-1:1):0,i<30?-1:0,false,dodge,true,i>60,true);
                if(i==39 || i==70 || i==101)
                {RefreshHero();yield return end;CaptureScene("night-raid"+i);}
            }
            if(fight.Finished || fight.Alive>0 || fight.Hero.Total!=xp){NightError("combat");yield break;}
            AfterWake();returned=2.8f;PoseNight(.02f);yield return end;CaptureScene("night-rescue");
            if(!voyage.Escaped || WakeFight || !AtNight || wanderers[0].gameObject.activeSelf){NightError("save berth");yield break;}
            voyage.Tick(34);EndNight(true);
            if(!motor.Beyond || !AtNight || !PaidTrip){NightError("landing");yield break;}
            yield return end;CaptureScene("night-arrival");
            StoreBook(key,quests);quests=LoadBook(key);EnterTemple(false,true);
            if(!motor.Beyond || !AtNight){NightError("save");yield break;}
            for(int i=0;i<60;i++)fight.Tick(1f/30,0,1,false,false,false);
            if(motor.Position.z> -331 || AtNight){NightError("walk");yield break;}
            motor.Position=NightRiver.Landing;RefreshHero();
            for(int i=0;i<3;i++)
            {
                Interact();ConfirmNight();
                if(!OnRiver){NightError("return ferry");yield break;}
                pageTime=7.1f;NightInput(false,false);
                if(!motor.Beyond){motor.Position=SpiritShore.Mujin+new V(0,0,2);RefreshHero();}
            }
            if(motor.Beyond || quests.TotalXp!=xp+FerryQuests.NightXp || quests.Coins!=coins ||
                quests.Potions!=pots+FerryQuests.NightPotions){NightError("reward");yield break;}
            yield return CheckNamesScene(end,key);
            ReturnFromTemple();LeaveVale();
            Debug.Log("GYH night: four voice cues, captions, save, cancel, side glance, raid, defeat, retry, victory, return to boat, arrival and repeat passage passed");
        }
        finally{PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
    }
    void NightError(string why)
    {
        Debug.LogError("GYH night failed at "+why+" "+page+" "+quests.Night);
        Application.Quit(124);
    }
}
