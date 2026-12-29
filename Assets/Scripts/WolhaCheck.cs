using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    void FinishMoonLines()
    {
        for(int i=0;i<12 && MoonTalk;i++)MoonInput(false,true);
    }
    System.Collections.IEnumerator CheckWolha(WaitForEndOfFrame end,string key)
    {
        Interact();yield return end;CaptureScene("moon-father");FinishMoonLines();
        if(quests.Moon!=WolhaStep.Scribe){NightError("moon father");yield break;}
        motor.Position=FerryQuests.Scribe+new V(0,0,1.4f);RefreshHero();Interact();FinishMoonLines();
        if(quests.Moon!=WolhaStep.Memories){NightError("moon scribe");yield break;}
        motor.Position=Yucheon.Exit;RefreshHero();Interact();
        if(motor.Road){NightError("moon road exit");yield break;}
        motor.Position=Wolha.Pass+new V(1.5f,0,0);RefreshHero();Interact();
        if(!motor.WolhaVillage || fight.LanternLit){NightError("moon pass");yield break;}
        motor.Yaw=motor.Facing=Mathf.PI;motor.Position=new V(0,0,-455);arrivalFade=noticeTime=0;
        RefreshHero();yield return end;CaptureScene("moon-present");CaptureChart(Region.WolhaTown,"wolha");
        ToggleLantern();
        for(int j=0;j<54;j++)
        {
            Follow();
            if(j==17){yield return end;CaptureScene("moon-cross");}
        }
        yield return end;CaptureScene("moon-past");
        if(!pastStreet.gameObject.activeInHierarchy || emptyStreet.gameObject.activeInHierarchy){NightError("moon time");yield break;}
        foreach(int id in new[]{2,0,1})
        {
            motor.Position=Wolha.Clues[id]+new V(id==1?1.4f:-1.4f,0,1.2f);
            fight.LightLantern(false);RefreshHero();
            if(quests.AdvanceMoon(fight,WolhaStep.Memories)){NightError("moon unlit");yield break;}
            Interact();Interact();
            if(!MoonTalk || clue!=id){NightError("moon clue "+id);yield break;}
            for(int k=0;k<52;k++)Follow();
            yield return end;CaptureScene("moon-clue"+id);
            if(id==2)
            {
                MoonInput(true,false);
                if(quests.MoonMemories!=0){NightError("moon cancel");yield break;}
                Interact();
            }
            FinishMoonLines();
            if(id==2){StoreBook(key,quests);quests=LoadBook(key);EnterMoon(true);}
        }
        if(quests.Moon!=WolhaStep.Hunt || fight.Alive!=6){NightError("moon spawn");yield break;}
        for(int i=0;i<6;i++)
        {
            if(fight.Mobs[i].Hp==0)continue;
            motor.Position=Wolha.Haunts[i]+new V(0,0,2.25f);
            motor.Facing=motor.Yaw=Mathf.PI;
            for(int j=0;j<440 && fight.Mobs[i].Hp>0 && !fight.Finished;j++)
            {
                if(j%30==0 && fight.Health<165)quests.Drink(fight);
                bool evade=fight.Mobs[i].Warning>0 && fight.Mobs[i].Warning<.19f;
                fight.Tick(1f/30,evade?(motor.Position.x>0?-1:1):0,0,false,evade,true,true,true);
                if(j==4 && i==0){noticeTime=arrivalFade=0;RefreshHero();yield return end;CaptureScene("moon-faceless");}
            }
            SaveBook();
            if(fight.Finished || fight.Mobs[i].Hp>0){NightError("moon hunt "+i+" hp "+fight.Health+" enemy "+fight.Mobs[i].Hp);yield break;}
            if(i==0)
            {
                StoreBook(key,quests);quests=LoadBook(key);EnterMoon(true);
                if(fight.Alive!=6-Hollow.Count(quests.LostNames) || fight.Mobs[i].Hp!=0){NightError("moon reload");yield break;}
            }
        }
        if(quests.LostNames!=63 || quests.Moon!=WolhaStep.Book){NightError("moon count");yield break;}
        MoonBattleEnd();motor.Position=Wolha.Register+new V(0,0,1.84f);fight.LightLantern(true);RefreshHero();
        Interact();MoonInput(false,true);yield return end;CaptureScene("moon-judge");FinishMoonLines();
        if(!fight.InkJudge || quests.Moon!=WolhaStep.Duel){NightError("moon duel");yield break;}
        for(int j=0;j<900 && !fight.Finished;j++)fight.Tick(1f/30,0,0,false,false,false);
        if(!fight.Finished || quests.Moon!=WolhaStep.Duel){NightError("moon defeat");yield break;}
        SaveBook();StoreBook(key,quests);quests=LoadBook(key);EnterMoon(true);
        bool poolSeen=false,slash=false,torn=false;
        float gain=1;
        MixBoss(ref gain,1);
        if(!tideSong.clip || tideSong.clip.name!="InkRequiem" || gain!=0){NightError("moon music");yield break;}
        fight.Tick(2.26f,0,0,false,false,false);RefreshHero();yield return end;CaptureScene("moon-intro");
        arrivalFade=noticeTime=0;
        for(int j=0;j<2100 && !fight.Finished && fight.Alive>0;j++)
        {
            var m=fight.Mobs[0];
            if(fight.TornRegister && fight.BossFilm>0 && !torn)
            {
                torn=true;
                if(m.Hp!=Encounter.InkHp/2 || fight.StolenSkill!=1){NightError("moon seal");yield break;}
                fight.Tick(1.78f,0,0,false,false,false);
                MixBoss(ref gain,1);
                if(!tideDrums.isPlaying){NightError("moon crescendo");yield break;}
                RefreshHero();yield return end;CaptureScene("moon-torn");
                fight.EndBossCut();fight.LightLantern(true);
                RefreshHero();yield return end;CaptureScene("moon-slip");
                motor.Position=fight.NameSlip;
            }
            if(fight.Veiled)
            {
                RefreshHero();yield return end;CaptureScene("moon-shadows");
                fight.LightLantern(true);
            }
            if(m.Warning>0 && fight.Chains)slash=true;
            if(fight.InkLeft>0 && !poolSeen)
            {
                poolSeen=true;RefreshHero();yield return end;CaptureScene("moon-ink");
            }
            if(j%35==0 && fight.Health<126)quests.Drink(fight);
            bool roll=m.Warning>0 && m.Warning<.22f;
            fight.Tick(1f/30,roll?(motor.Position.x>0?-1:1):0,0,false,roll,j>145,j>145,j>145);
        }
        SaveBook();
        if(!torn || fight.NamesSaved<1 || !poolSeen || !slash || fight.Calls!=2 || quests.Moon!=WolhaStep.Read)
        {NightError("moon fight "+fight.Health+" / "+fight.Mobs[0].Hp+" calls "+fight.Calls);yield break;}
        MoonBattleEnd();arrivalFade=noticeTime=0;
        int xp=quests.TotalXp,coins=quests.Coins,pots=quests.Potions;
        Interact();
        for(int i=0;i<4;i++)MoonInput(false,true);
        MoonInput(true,false);
        if(!fight.LanternLit || quests.HasJadeRing){NightError("moon cancel register");yield break;}
        Interact();
        for(int i=0;i<8 && MoonTalk;i++)
        {
            pageTime=2;Follow();yield return end;
            if(i==5)
            {
                MixLullaby(ref gain);
                if(!traveler.activeSelf || !head.gameObject.activeSelf || !lullaby || !lullaby.isPlaying){NightError("moon lullaby");yield break;}
                CaptureScene("moon-song");
            }
            if(i==6)CaptureScene("moon-voice");
            if(i==2 || i==4)CaptureScene(i==2?"moon-register":"moon-mother");
            MoonInput(false,true);
        }
        StoreBook(key,quests);quests=LoadBook(key);EnterMoon(true);
        if(!quests.HasJadeRing || quests.TotalXp!=xp+2200 || quests.Potions!=pots+8 || quests.Coins!=coins+5 || quests.AdvanceMoon(fight,WolhaStep.Read))
        {NightError("moon single reward");yield break;}
        yield return CheckDream(end,key);
        motor.Position=Wolha.Exit;RefreshHero();Interact();
        if(motor.WolhaVillage || quests.InWolha || !motor.Vale){NightError("moon exit");yield break;}
        Debug.Log("GYH wolha: father, register, two eras, 3 clues, 6 spirits, reload, defeat, ink, brush, 2 veils, mother, ring and single reward passed");
    }
}
