using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    System.Collections.IEnumerator CheckTempleScene(WaitForEndOfFrame end)
    {
        string key=BookKey+".Temple."+System.Guid.NewGuid().ToString("N");
        try
        {
            EnterVale(false,true);arrivalFade=0;fight.LightLantern(true);
            motor.Position=MistVale.Elder+new V(0,0,1.48f);
            RefreshHero();Interact();
            if(!TempleTalk || quests.Temple!=TempleStep.Offer){TempleError("offer");yield break;}
            Open(Page.Play);Interact();
            yield return end;CaptureScene("temple-offer");
            while(TempleTalk)ConfirmTemple();
            for(int j=0;j<240 && !AtTemple;j++)fight.Tick(1f/30,0,1,false,false,false);
            if(!AtTemple){TempleError("trail");yield break;}
            RefreshHero();yield return end;CaptureScene("temple-trail");Interact();
            if(!motor.Temple || !templeRoot.activeSelf || valeRoot.activeSelf || roadRoot.activeSelf)
            {TempleError("map");yield break;}
            foreach(int id in new[]{1,0,2})
            {
                motor.Position=Ruins.Stones[id]+new V(0,0,3.96f);
                motor.Facing=motor.Yaw=Mathf.PI;
                fight.LightLantern(false);RefreshHero();
                if(steles[id].gameObject.activeSelf){TempleError("visible in dark");yield break;}
                if(id==1){yield return end;CaptureScene("temple-dark");CaptureChart(Region.Temple,"temple");}
                fight.LightLantern(true);RefreshHero();
                if(id==1){yield return end;CaptureScene("temple-light");}
                motor.Position=Ruins.Stones[id]+new V(0,0,1.63f);
                RefreshHero();Interact();
                if(!TempleTalk || id!=stoneIndex){TempleError("stone "+id);yield break;}
                if(id==1){yield return end;CaptureScene("temple-stone");}
                if(id==2){yield return end;CaptureScene("temple-knot");}
                ConfirmTemple();
                if(TempleTalk && verse==1)
                {
                    pageTime=1.3f;SyncTemple();TempleCamera();
                    yield return end;CaptureScene(id==2?"temple-past":"temple-memory"+id);
                    ConfirmTemple();
                }
                if(!doorLights[id].gameObject.activeSelf){TempleError("lamp");yield break;}
                StoreBook(key,quests);quests=LoadBook(key);
                EnterTemple(false,true);
            }
            if(quests.LitStones!=7 || quests.Temple!=TempleStep.Challenge){TempleError("reload");yield break;}
            RefreshHero();Interact();
            if(!TempleTalk){TempleError("altar");yield break;}
            yield return end;CaptureScene("temple-keeper");
            while(TempleTalk)ConfirmTemple();
            for(int j=0;j<1500 && !fight.Finished;j++)fight.Tick(1f/30,0,0,false,false,false);
            SaveBook();
            if(!fight.Finished || quests.Temple!=TempleStep.Challenge){TempleError("loss");yield break;}
            EnterTemple(true,true);
            int rings=0;bool intro=false,release=false,pulse=false,mirrors=false;
            for(int j=0;j<2700 && !fight.Finished;j++)
            {
                float field=.34f;
                MixBoss(ref field,1f/30);
                if(!tideSong.clip || !tideDrums.clip || tideSong.clip.name!="GateVow" || tideDrums.clip.name!="GateWrath" ||
                    tideSong.mute!=score.mute || tideDrums.mute!=score.mute){TempleError("score");yield break;}
                bool bell=fight.SoulBell>0;
                string shot=null;
                if(fight.BossFilm>0 && fight.FilmAge>1.97f)
                {
                    if(!fight.BrokenVow && !intro){shot="intro";intro=true;}
                    if(fight.BrokenVow && !release){shot="release";release=true;}
                }
                if(fight.SpiritStrike && fight.Mobs[0].Warning>.18f && fight.Mobs[0].Warning<.38f && !mirrors){shot="twins";mirrors=true;}
                if(fight.PulseLeft>0 && fight.PulseRadius>3 && !pulse){shot="pulse";pulse=true;}
                if(shot!=null){RefreshHero();yield return end;CaptureScene("temple-"+shot);}
                if(bell && !fight.LanternLit)
                {
                    rings++;RefreshHero();
                    if(rings==1){yield return end;CaptureScene("temple-bell");}
                    ToggleLantern();RefreshHero();
                    if(rings==1){yield return end;CaptureScene("temple-refuge");}
                }
                V dir=bell?(fight.Refuge-motor.Position).Unit.Turn(-motor.Yaw):new V();
                bool move=bell && !fight.SafeFromBell;
                float warn=fight.Mobs[0].Warning;
                bool roll=!bell && warn>0 && warn<.23f && motor.Cooldown<=0;
                fight.Tick(1f/30,move?dir.x:0,move?dir.z:0,false,roll,true,true,true);
                if(bell && fight.SafeFromBell && rings==1 && fight.SoulBell>2.04f && fight.SoulBell<2.08f)
                {RefreshHero();yield return end;CaptureScene("temple-safe");}
                if(j==119){RefreshHero();yield return end;CaptureScene("temple-fight");}
            }
            if(!intro || !release || !pulse || !mirrors || rings!=2 || tideDrums.volume<=0 || !EndGatekeeper()){TempleError("combat");yield break;}
            StoreBook(key,quests);quests=LoadBook(key);
            EnterTemple(false,true);
            float ambience=.34f;MixBoss(ref ambience,2);
            if(musicDuel!=null){TempleError("music exit");yield break;}
            if(quests.Temple!=TempleStep.Unseal || fight.Alive!=0 || DoorProgress!=0){TempleError("unseal");yield break;}
            int coins=quests.Coins,xp=quests.TotalXp,pots=quests.Potions;
            motor.Position=Ruins.Door+new V(0,0,1.87f);
            RefreshHero();yield return end;CaptureScene("temple-closed");
            Interact();
            if(!TempleTalk || quests.Temple!=TempleStep.Complete){TempleError("open");yield break;}
            foreach(float time in new[]{1.79f,2.2f,3.58f,5.28f})
            {
                pageTime=time;Follow();
                yield return end;CaptureScene("temple-"+(time<2?"seal":time<3?"burst":time<4?"opening":"open"));
            }
            ConfirmTemple();
            if(verse!=0 || DoorProgress<1 || GateCinema){TempleError("skip");yield break;}
            ConfirmTemple();
            yield return end;CaptureScene("temple-boat");
            ConfirmTemple();
            StoreBook(key,quests);quests=LoadBook(key);
            EnterTemple(false,true);
            for(int i=0;i<77;i++)fight.Tick(1f/30,0,1,false,false,false);
            RefreshHero();yield return end;CaptureScene("temple-path");
            if(motor.Position.z> -279 || DoorProgress!=1 || quests.TotalXp!=xp+FerryQuests.TempleXp ||
                quests.Coins!=coins+FerryQuests.TempleCoins || quests.Potions!=pots+FerryQuests.TemplePotions ||
                quests.AdvanceTemple(fight,TempleStep.Unseal)){TempleError("reward");yield break;}
            motor.Position=Ruins.Exit;RefreshHero();Interact();
            if(motor.Temple || !motor.Vale || quests.InTemple){TempleError("exit");yield break;}
            LeaveVale();
            Debug.Log("GYH temple: three lantern stones, defeat, brush title, pulse, second phase, two shadows, two bell shelters, unlock, reward, reload, path and exit passed");
        }
        finally{PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
    }
    void TempleError(string why)
    {
        Debug.LogError("GYH temple failed at "+why+" "+quests.Temple+" "+quests.LitStones+" "+fight.Health);
        Application.Quit(122);
    }
}
