using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    System.Collections.IEnumerator CheckForgottenScene(WaitForEndOfFrame end,string key)
    {
        int xp=quests.TotalXp,pots=quests.Potions,coins=quests.Coins;
        for(int i=0;i<5;i++)
        {
            if((int)quests.Forgotten!=i){NightError("memory reload "+i);yield break;}
            motor.Position=quests.ForgottenTarget+new V(0,0,1.62f);
            fight.LightLantern(false);
            RefreshHero();Interact();
            if(quests.AtRecollection)
            {
                if(Remembering || !fight.LanternLit){NightError("memory lantern");yield break;}
                yield return end;
                if(i==3)CaptureScene("forgotten-path");
                Interact();
            }
            if(!Remembering){NightError("memory start "+i);yield break;}
            for(int j=0;j<16 && Remembering;j++)
            {
                if(quests.AtRecollection)
                {
                    pageTime=i==3 && j==crossGate?1.67f:1.52f;
                    Follow();
                    if(i==2 && j==4 && (flowerLoops[0].localScale.x<.97f || flowerLoops[1].localScale.x<.97f))
                        {NightError("two knots not tied");yield break;}
                    if(i==3 && j==11 && (nameChild.gameObject.activeSelf || memoryFather.gameObject.activeSelf))
                        {NightError("past actors still visible");yield break;}
                    yield return end;
                    CaptureScene("past-"+i+"-"+j);
                    if(i==1 && j==0)CaptureScene("forgotten-well");
                    if(i==3 && j==4)CaptureScene("forgotten-gate");
                }
                if(TieRibbon)
                {
                    ConfirmMemory(1);
                    if(!Remembering || !looseKnot){NightError("loose ribbon");yield break;}
                    pageTime=.52f;Follow();yield return end;CaptureScene("forgotten-knot");
                    pageTime=1.56f;Follow();
                    if(flowerLoops[0].localScale.x>.15f || quests.Forgotten!=ForgottenStep.Willow)
                        {NightError("ribbon did not loosen");yield break;}
                    ConfirmMemory(2);
                }
                else ConfirmMemory();
            }
            StoreBook(key,quests);quests=LoadBook(key);EnterTemple(false,true);
        }
        if(quests.Forgotten!=ForgottenStep.Complete || !AtNight || quests.TotalXp!=xp+FerryQuests.ForgottenXp ||
            quests.Coins!=coins+FerryQuests.ForgottenCoins || quests.Potions!=pots+FerryQuests.ForgottenPotions)
            {NightError("memory reward");yield break;}
        Debug.Log("GYH forgotten: three memories, lantern, retry knot, father, report, saves and reward passed");
    }
    System.Collections.IEnumerator CheckNamesScene(WaitForEndOfFrame end,string key)
    {
        int xp=quests.TotalXp,coins=quests.Coins,pots=quests.Potions;
        quests.InBeyond=true;
        EnterTemple(false,true);
        for(int j=0;j<330 && !AtName;j++)fight.Tick(1f/30,0,1,false,false,false);
        if(!AtName || quests.Names!=NameStep.Offer){NightError("village gate");yield break;}
        RefreshHero();yield return end;CaptureScene("nameless-gate");
        Interact();
        if(!NamesTalk){NightError("Seoyul offer");yield break;}
        yield return end;CaptureScene("seoyul");
        Open(Page.Play);Interact();
        for(int j=0;j<15 && NamesTalk;j++)ConfirmName();
        if(quests.Names!=NameStep.Search){NightError("name accept");yield break;}
        motor.Position=new V(0,0,-347);
        motor.Facing=motor.Yaw=Mathf.PI;
        noticeTime=0;RefreshHero();yield return end;CaptureScene("nameless-village");CaptureChart(Region.Beyond,"beyond");
        foreach(int id in new[]{1,0,2})
        {
            motor.Position=StillTown.Plates[id]+new V(0,0,1.7f);
            fight.LightLantern(false);RefreshHero();
            if(tablets[id].gameObject.activeSelf){NightError("visible tablet");yield break;}
            Interact();
            if(!fight.LanternLit || (quests.FoundNames&(1<<id))!=0){NightError("unlit");yield break;}
            if(id==0){motor.Yaw=Mathf.PI;RefreshHero();yield return end;CaptureScene("nameless-plate");}
            Interact();StoreBook(key,quests);quests=LoadBook(key);EnterTemple(false,true);
        }
        if(!fight.Oblivion || fight.Alive!=1){NightError("shade spawn");yield break;}
        motor.Position=StillTown.Square+new V(0,0,4);
        fight.Tick(.1f,0,0,false,false,false);
        if(fight.BossFilm<=0){NightError("missing shade introduction");yield break;}
        fight.Tick(2.12f,0,0,false,false,false);
        RefreshHero();yield return end;CaptureScene("shade-intro");
        fight.EndBossCut();RefreshHero();
        cam.transform.position=World(StillTown.Square)+new Vector3(-.78f,1.81f,4.57f);
        cam.transform.LookAt(World(StillTown.Square)+Vector3.up*1.63f);
        yield return end;CaptureScene("oblivion");
        var face=oblivion.TransformPoint(new Vector3(0,1.48f,.17f));
        cam.transform.position=face+new Vector3(.67f,.11f,2.12f);
        cam.transform.LookAt(face);
        yield return end;CaptureScene("oblivion-mask");
        RefreshHero();
        bool relit=false,hpShown=false;
        for(int j=0;j<1600 && fight.Alive>0 && !fight.Finished;j++)
        {
            if(fight.BossFilm>0)
            {
                if(!fight.Unmasked || fight.Mobs[0].Hp!=Encounter.MaskHp){NightError("mask break");yield break;}
                fight.Tick(1.86f,0,0,false,false,false);
                RefreshHero();yield return end;CaptureScene("shade-break");
                fight.EndBossCut();
            }
            if(!hpShown && fight.Mobs[0].Hp<1000)
            {
                hpShown=true;RefreshHero();yield return end;CaptureScene("oblivion-hp");
                cam.transform.position=World(fight.Mobs[0].Position)+new Vector3(-.78f,1.81f,4.57f);
                cam.transform.LookAt(World(fight.Mobs[0].Position)+Vector3.up*1.63f);
                yield return end;CaptureScene("oblivion-strike");
            }
            if(fight.Shrouded)
            {
                RefreshHero();yield return end;CaptureScene("nameless-dark");
                cam.transform.position=oblivion.position+oblivion.TransformDirection(new Vector3(.03f,2.98f,4.08f));
                cam.transform.LookAt(oblivion.position+Vector3.up*2.13f);
                yield return end;CaptureScene("oblivion-veil");
                ToggleLantern();relit=true;
                RefreshHero();yield return end;CaptureScene("shade-fragment"+fight.StolenSkill);
                motor.Position=fight.LostAt;
                fight.Tick(.033f,0,0,false,false,false);
                if(fight.StolenSkill!=0){NightError("recall");yield break;}
                RefreshHero();yield return end;CaptureScene("shade-recovered");
            }
            float warning=fight.Mobs[0].Warning;
            if(fight.SplitStrike && warning>.42f && warning<.45f)
            {RefreshHero();yield return end;CaptureScene("shade-three");}
            bool roll=warning>0 && warning<.21f;
            fight.Tick(1f/30,roll?(motor.Position.x>0?-1:1):0,0,false,roll,true,true,true);
        }
        SaveBook();
        if(!relit || fight.MemoriesRecovered!=2 || quests.Names!=NameStep.Restore){NightError("relight");yield break;}
        for(int i=0;i<3;i++)
        {
            motor.Position=StillTown.Owners[i]+new V(0,0,1.8f);
            RefreshHero();Interact();
            if(!NamesTalk || traveler.activeSelf){NightError("name return");yield break;}
            ConfirmName();yield return end;CaptureScene("nameless-owner-"+i);
            ConfirmName();StoreBook(key,quests);quests=LoadBook(key);EnterTemple(false,true);
        }
        motor.Position=StillTown.Seoyul+new V(0,0,1.6f);
        RefreshHero();Interact();
        for(int j=0;j<15 && NamesTalk;j++)
        {
            if(verse==3)
            {
                pageTime=.53f;Follow();yield return end;CaptureScene("name-drop");
                pageTime=2.08f;Follow();yield return end;CaptureScene("name-soha");
                if(!lostName.gameObject.activeSelf){NightError("fourth tablet");yield break;}
            }
            if(verse==5){pageTime=1.67f;Follow();yield return end;CaptureScene("nameless-memory");}
            if(verse==4){yield return end;CaptureScene("nameless-granny");}
            ConfirmName();
        }
        StoreBook(key,quests);quests=LoadBook(key);EnterTemple(false,true);
        if(quests.Names!=NameStep.Complete || !AtNight || fight.Alive!=0 ||
           quests.TotalXp!=xp+FerryQuests.NamesXp+Encounter.OblivionXp || quests.Coins!=coins+FerryQuests.NamesCoins ||
           quests.Potions!=pots+FerryQuests.NamesPotions){NightError("name reward");yield break;}
        yield return CheckForgottenScene(end,key);
        yield return CheckVerdict(end,key);
        yield return CheckWitness(end,key);
        Interact();ConfirmNight();pageTime=8;NightInput(false,false);
        if(motor.Beyond){NightError("last ferry");yield break;}
        Debug.Log("GYH names: Seoyul, three tablets, reload, shade, relight, three residents, memory, reward and ferry passed");
    }
}
