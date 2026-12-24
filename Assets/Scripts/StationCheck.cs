using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    System.Collections.IEnumerator CheckStationScene(WaitForEndOfFrame end)
    {
        string key=BookKey+".Station."+System.Guid.NewGuid().ToString("N");
        try
        {
            EnterVale(false,true);arrivalFade=0;
            motor.Position=MistVale.Elder+new V(0,0,1.63f);
            fight.LightLantern(true);
            RefreshHero();Interact();
            if(!StationTalk || quests.Station!=StationStep.Offer){StationError("offer");yield break;}
            Open(Page.Play);Interact();
            while(StationTalk)ConfirmStation();
            motor.Position=Yucheon.Pass;RefreshHero();Interact();
            if(!motor.Road || !playerMesh.bounds.Contains(World(motor.Position)) ||
                !playerMesh.bounds.Contains(World(Yucheon.Father))){StationError("pass");yield break;}
            foreach(int i in new[]{0,2,1})
            {
                motor.Position=Yucheon.Totems[i]+new V(0,0,1.38f);
                RefreshHero();
                if(i==0){yield return end;CaptureScene("station-seal");CaptureChart(Region.Road,"road");}
                Interact();
                if(fight.Alive!=2){StationError("guard "+i);yield break;}
                for(int j=0;j<600 && !fight.Finished && fight.Alive>0;j++)
                {
                    fight.Tick(1f/30,0,0,false,false,true,true,true);
                    if(j==18 && i==0){RefreshHero();yield return end;CaptureScene("station-guard");}
                }
                SaveBook();StoreBook(key,quests);quests=LoadBook(key);
                EnterRoad(false,true);
            }
            if(quests.Station!=StationStep.Duel || fight.Alive>0){StationError("reload");yield break;}
            motor.Position=Yucheon.Gate;RefreshHero();Interact();
            if(!StationTalk){StationError("gate");yield break;}
            yield return end;CaptureScene("station-general");
            while(StationTalk)ConfirmStation();
            for(int j=0;j<1800 && !fight.Finished;j++)fight.Tick(1f/30,0,0,false,false,false);
            SaveBook();
            if(!fight.Finished || quests.Station!=StationStep.Duel){StationError("loss");yield break;}
            EnterRoad(true,true);
            bool rush=false,veil=false,jump=false,fall=false,foot=false,ride=false,volley=false,show=false;
            for(int j=0;j<2550 && !fight.Finished;j++)
            {
                string shot=null;
                if(fight.BossFilm>0 && fight.Mounted && fight.FilmAge>1.92f && !show){shot="intro";show=true;}
                if(fight.BossFilm>0 && fight.Dismounted && fight.FilmAge>.83f && !jump){shot="leap";jump=true;}
                if(fight.BossFilm>0 && fight.Dismounted && fight.FilmAge>1.74f && !fall){shot="land";fall=true;}
                if(fight.BossFilm<=0 && fight.Dismounted && fight.Mobs[0].Warning>.1f && !fight.Columns && !foot){shot="foot";foot=true;}
                if(fight.Columns && fight.ColumnTime>.38f && !ride){shot="ride";ride=true;}
                if(fight.Volley && fight.Mobs[0].Warning<.48f && !volley){shot="arrow";volley=true;}
                if(shot!=null){RefreshHero();yield return end;CaptureScene("station-"+shot);}
                if(fight.Veiled)
                {
                    if(!veil){veil=true;RefreshHero();yield return end;CaptureScene("station-veil");}
                    fight.LightLantern(true);
                }
                float warn=fight.Mobs[0].Warning;
                if(!rush && fight.Charging && warn>.3f && warn<.8f)
                {rush=true;RefreshHero();yield return end;CaptureScene("station-charge");}
                bool dodge=warn>0 && warn<.23f && motor.Cooldown<=0;
                fight.Tick(1f/30,dodge && fight.Charging?1:0,0,false,dodge,true,true,true);
                if(fight.Health>0 && fight.Health<84)quests.Drink(fight);
            }
            if(!rush || !veil || !jump || !fall || !ride || !EndGeneral() || !Reunion){StationError("battle");yield break;}
            StoreBook(key,quests);quests=LoadBook(key);
            Open(Page.Play);EnterRoad(false,true);Interact();
            int xp=quests.TotalXp,pots=quests.Potions,coins=quests.Coins;
            while(StationTalk)
            {
                if(verse==0 || verse==4 || KnotMemory || verse==BackToStation || verse==Recognise || verse==11 || verse==13 || verse==15)
                {
                    pageTime=verse==6?.78f:verse==11?1.74f:2;SyncStation();StationCamera();
                    yield return end;CaptureScene(stationScene==StationStep.Complete?"station-end":"station-reunion"+verse);
                }
                ConfirmStation();
            }
            if(motor.Road || quests.Station!=StationStep.Complete || quests.TotalXp!=xp+1200 ||
                quests.Coins!=coins+3 || quests.Potions!=pots+7){StationError("payout");yield break;}
            LeaveVale();
            Debug.Log("GYH station: seals, guards, defeat and retry, charge, darkness, reunion reload and rewards passed");
        }
        finally{PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
    }
    void StationError(string point)
    {
        Debug.LogError("GYH station failed at "+point+" "+quests.Station+" "+quests.Unbound+" "+quests.GuardKills+" "+fight.Health);
        Application.Quit(121);
    }
}
