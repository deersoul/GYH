using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    void FinishSnowLines()
    {
        for(int j=0;j<12 && SnowTalk;j++)SnowInput(false,true);
    }
    System.Collections.IEnumerator SnowPortrait(WaitForEndOfFrame end)
    {
        quests=new FerryQuests{
            Main=QuestStage.Complete,Delivery=QuestStage.Complete,Hunt=QuestStage.Complete,Guest=QuestStage.Complete,
            Lights=CrossingStep.Complete,Flood=FloodStep.Complete,Shrine=ShrineStep.Complete,Echo=EchoStep.Complete,
            Paper=PaperStep.Complete,Send=SendStep.Complete,Ledger=LedgerStep.Complete,Missing=MissingStep.Complete,
            Station=StationStep.Complete,Temple=TempleStep.Complete,Fare=QuestStage.Complete,Night=QuestStage.Complete,
            Names=NameStep.Complete,Forgotten=ForgottenStep.Complete,Verdict=VerdictStep.Complete,Witness=QuestStage.Complete,
            Answer=AnswerStep.Complete,Moon=WolhaStep.Complete,Dream=DreamStep.Complete,Snow=SnowStep.Bell};
        EnterGarden(true);
        motor.Position=quests.SnowTarget-new V(.12f,0,1.75f);
        motor.Speed=0;motor.Facing=motor.Yaw=0;noticeTime=arrivalFade=0;
        RefreshHero();Interact();SnowInput(false,true);SnowInput(false,true);
        yield return end;CaptureScene("snow-test");
        var snowBloom=cam.GetComponent<LanternBloom>();
        snowBloom.story=null;
        Vector3 focusSnow=snowRoot.position+Vector3.up*.81f;
        for(int i=0;i<5;i++)
        {
            cam.transform.position=focusSnow+snowRoot.rotation*Quaternion.Euler(0,-51+i*49,0)*new Vector3(0,.39f,3.35f);
            cam.transform.LookAt(focusSnow);cam.fieldOfView=34;
            yield return end;CaptureScene("snow-test"+i);
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhPetPair")>=0)
        {
            FinishSnowLines();pageTime=4;FinaleInput(true);
            quests.HasFox=true;
            motor.Facing=motor.Yaw=0;
            arrivalFade=noticeTime=0;
            RefreshHero();
            // Allow the level-up particles to settle before filming.
            for(int n=0;n<69;n++)
            {
                fight.Tick(1f/30,0,0,true,false,false);
                RefreshHero();
            }
            int seen=0;
            float closest=100;
            for(int j=0;j<510;j++)
            {
                // Shorten only the pauses between the two demonstrations.
                if(j==0 || j==269)pairWait=.54f;
                fight.Tick(1f/30,0,j>450?1:0,true,false,false);
                RefreshHero();
                if(Together)
                {
                    seen|=1<<(int)pair;
                    if(foxRest!=FoxRest.None || snowRest!=DeerRest.None)
                    {NightError("overlapping pet gestures");yield break;}
                    Vector3 noses=snowHead.TransformPoint(0,-.074f,.247f)-foxHead.TransformPoint(0,-.04f,.28f);
                    closest=Mathf.Min(closest,noses.magnitude);
                    if(pairTime>1.9f && pairTime<2.01f)
                    {
                        Vector3 d=(snowHead.position-foxHead.position).normalized;
                        if(Vector3.Dot(d,foxHead.forward)<.9f || Vector3.Dot(-d,snowHead.forward)<.9f)
                        {NightError("pet gaze");yield break;}
                    }
                }
                float wide=1-EaseFox(6,90,j)+EaseFox(196,282,j);
                float angle=Mathf.Lerp(-13,13,EaseFox(10,430,j));
                var at=World(motor.Position)+new Vector3(.01f,.56f+.22f*wide,-.89f);
                cam.transform.position=at+Quaternion.Euler(0,angle,0)*new Vector3(0,.41f+.31f*wide,-3.88f-.95f*wide);
                cam.transform.LookAt(at);cam.fieldOfView=32;
                yield return end;
                CaptureScene("pair-"+j.ToString("D3"),true);
            }
            if(seen!=6 || closest<.075f || Together || snowPace<.25f || foxSpeed<.25f)
            {NightError("pair test "+seen+" gap "+closest);yield break;}
            Debug.Log("GYH Pet pair: 510 frames, closest "+closest);
            // Exercise real waiting times, then break away at the top of
            // the fox's jump. End the second encounter by starting combat.
            bool jumped=false,interrupted=false,soloFox=false,soloDeer=false;
            for(int j=0;j<600;j++)
            {
                bool go=jumped && !interrupted;
                fight.Tick(1f/30,0,go?1:0,true,false,false);
                SyncSpiritPair();SyncCourt();SyncSeolhwa();
                if(j<77 && Together){NightError("early pair");yield break;}
                if(foxBound>.93f)jumped=true;
                if(go && !Together)
                {
                    if(foxBound>0 || foxSpeed<.25f || snowPace<.25f ||
                       Mathf.Abs(fox.position.y-motor.Position.y)>.01f)
                    {NightError("pair movement");yield break;}
                    interrupted=true;
                }
                if(interrupted && Together && pairTime>1.5f)break;
            }
            if(!interrupted || !Together){NightError("pair restart");yield break;}
            fight.Hurt=.2f;
            for(int n=0;n<15;n++){SyncSpiritPair();SyncCourt();SyncSeolhwa();}
            if(Together){NightError("pair combat");yield break;}
            fight.Hurt=0;
            for(int n=0;n<740;n++)
            {
                fight.Tick(1f/30,0,0,true,false,false);
                SyncSpiritPair();SyncCourt();SyncSeolhwa();
                soloFox|=foxRest!=FoxRest.None;
                soloDeer|=snowRest!=DeerRest.None;
                if(soloFox && soloDeer)break;
            }
            if(!soloFox || !soloDeer){NightError("pair solo cycle");yield break;}
            Debug.Log("GYH Pet pair: natural pause, jump interruption, restart, damage, both solo idles passed");
        }
        else if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhSnowIdle")>=0)
        {
            FinishSnowLines();pageTime=4;FinaleInput(true);
            motor.Facing=motor.Yaw=0;
            arrivalFade=noticeTime=0;
            RefreshHero();
            snowNext=1;snowOrder=1;snowWait=.65f;
            int seen=0;
            for(int j=0;j<480;j++)
            {
                fight.Tick(1f/30,0,j>452?1:0,true,false,false);
                if(snowWait>1)snowWait=.89f;
                RefreshHero();
                if(snowRest!=DeerRest.None)seen|=1<<(int)snowRest;
                float wide=FoxEnvelope(70,114,199,251,j)+EaseFox(395,468,j);
                float angle=Mathf.Lerp(-24,-67,EaseFox(0,137,j))-27*EaseFox(199,384,j);
                var at=snowRoot.position+new Vector3(.48f*wide,.66f+.18f*wide-.17f*FoxEnvelope(261,315,368,410,j),.19f+.31f*wide);
                cam.transform.position=at+Quaternion.Euler(0,angle,0)*new Vector3(0,.32f,2.39f+wide*1.34f);
                cam.transform.LookAt(at);cam.fieldOfView=35;
                yield return end;
                CaptureScene("snow-idle-"+j.ToString("D3"),true);
            }
            if(seen!=14){NightError("idle gestures "+seen);yield break;}
            Debug.Log("GYH Snow idle: 480 frames");
            // Test the ordinary idle delay as well as cancelling each pose
            // with movement. Run off-camera without changing the preview.
            for(int i=0;i<3;i++)
            {
                snowNext=i;
                snowOrder=1;
                for(int f=0;f<180 && snowRest==DeerRest.None;f++)
                {
                    fight.Tick(1f/30,0,0,true,false,false);
                    SyncSeolhwa();
                    if(f<88 && snowRest!=DeerRest.None){NightError("deer idle early");yield break;}
                }
                if((int)snowRest!=i+1){NightError("deer idle delay");yield break;}
                for(int f=0;f<(i==0?64:i==1?12:45);f++)SyncSeolhwa();
                if(i==0 && (snowRenderer.GetBlendShapeWeight(0)<95 || !snowGrass.gameObject.activeSelf))
                {NightError("deer grazing");yield break;}
                if(i==2 && Vector3.Dot(snowHead.forward,(World(motor.Position)+Vector3.up*1.42f-snowHead.position).normalized)<.93f)
                {NightError("deer gaze");yield break;}
                Vector3 shootsAt=snowGrass.position;
                for(int f=0;f<20;f++)
                {
                    fight.Tick(1f/30,0,1,true,false,false);
                    SyncSeolhwa();
                }
                if(snowRest!=DeerRest.None || snowGrass.gameObject.activeSelf || snowGrass.position!=shootsAt ||
                    snowRenderer.GetBlendShapeWeight(0)>.01f || snowPace<.2f)
                {NightError("deer interrupted");yield break;}
            }
            Debug.Log("GYH Snow idle: pause, gaze, grazing, three movement interruptions passed");
        }
        else if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhSnowReel")>=0)
        {
            for(int j=0;j<300;j++)
            {
                if(j==140)
                {
                    FinishSnowLines();
                    pageTime=4;FinaleInput(true);
                    motor.Facing=motor.Yaw=0;
                    arrivalFade=noticeTime=0;
                }
                if(j<140)
                {
                    pageTime+=1f/30;
                    Follow();
                    float angle=Mathf.Lerp(52,-57,EaseFox(0,150,j));
                    cam.transform.position=focusSnow+snowRoot.rotation*Quaternion.Euler(0,angle,0)*new Vector3(0,.28f,3.34f);
                    cam.transform.LookAt(focusSnow);
                    cam.fieldOfView=34;
                }
                else
                {
                    fight.Tick(1f/30,0,j<156 || j>262?0:1,j<230,false,false);
                    RefreshHero();
                    var at=snowRoot.position+new Vector3(.53f,.8f,.54f);
                    cam.transform.position=at+Quaternion.Euler(0,Mathf.Lerp(-32,-117,EaseFox(145,289,j)),0)*new Vector3(0,.29f,3.75f);
                    cam.transform.LookAt(at);cam.fieldOfView=37;
                }
                yield return end;
                CaptureScene("snow-reel-"+j.ToString("D3"),true);
            }
            Debug.Log("GYH Snow reel: 300 frames");
        }
        Debug.Log("GYH Snow portraits passed");
    }
    void FinishDreamLines()
    {
        for(int j=0;j<32 && DreamTalk;j++)DreamInput(false,true);
    }
    System.Collections.IEnumerator CheckDream(WaitForEndOfFrame end,string key)
    {
        motor.Position=DreamGarden.Scribe+new V(0,0,1.74f);
        RefreshHero();Interact();yield return end;CaptureScene("dream-offer");FinishDreamLines();
        if(quests.Dream!=DreamStep.Shoes){NightError("dream offer");yield break;}
        motor.Position=DreamGarden.Path;RefreshHero();Interact();
        if(!motor.Garden || fight.LanternLit){NightError("dream path");yield break;}
        motor.Position=new V(0,0,-532);motor.Yaw=motor.Facing=Mathf.PI;arrivalFade=noticeTime=0;
        RefreshHero();yield return end;CaptureScene("dream-gate");CaptureChart(Region.Garden,"garden");
        for(int i=0;i<3;i++)
        {
            motor.Position=DreamGarden.Memories[i]+new V(0,0,1.38f);
            fight.LightLantern(false);RefreshHero();
            if(quests.AdvanceDream(fight,quests.Dream)){NightError("dream unlit");yield break;}
            Interact();Interact();
            if(!DreamTalk || !Recalling){NightError("dream clue "+i);yield break;}
            if(i==0){DreamInput(true,false);Interact();}
            yield return end;CaptureScene("dream-memory"+i);
            while(verse+1<DreamLines.Length)DreamInput(false,true);
            RefreshHero();yield return end;CaptureScene("dream-token"+i);FinishDreamLines();
            if(i==1){StoreBook(key,quests);quests=LoadBook(key);EnterGarden(true);}
        }
        if(quests.Dream!=DreamStep.Hunt || fight.Alive!=6){NightError("dream hunt");yield break;}
        for(int i=0;i<6;i++)
        {
            if(fight.Mobs[i].Hp==0)continue;
            motor.Position=DreamGarden.Haunts[i]+new V(0,0,1.72f);
            motor.Yaw=motor.Facing=Mathf.PI;
            for(int j=0;j<530 && fight.Mobs[i].Hp>0 && !fight.Finished;j++)
            {
                if(j%18==0 && fight.Health<125)quests.Drink(fight);
                fight.Tick(1f/30,0,0,false,false,true,true,true);
                if(j==7 && i==0){noticeTime=arrivalFade=0;RefreshHero();yield return end;CaptureScene("dream-spirits");}
            }
            SaveBook();
            if(fight.Finished || fight.Mobs[i].Hp>0){NightError("dream kill "+i+" hp "+fight.Health+" mob "+fight.Mobs[i].Hp);yield break;}
            if(i==0)
            {
                StoreBook(key,quests);quests=LoadBook(key);EnterGarden(true);
                if(fight.Alive!=6-Hollow.Count(quests.Nightmares) || fight.Mobs[i].Hp!=0){NightError("dream reload");yield break;}
            }
        }
        if(quests.Dream!=DreamStep.Call){NightError("dream count");yield break;}
        DreamBattleEnd();motor.Position=DreamGarden.Plum+new V(0,0,1.78f);fight.LightLantern(true);RefreshHero();
        Interact();DreamInput(false,true);DreamInput(false,true);RefreshHero();yield return end;CaptureScene("dream-lord");FinishDreamLines();
        if(!fight.DreamLord){NightError("dream duel");yield break;}
        for(int j=0;j<1100 && !fight.Finished;j++)fight.Tick(1f/30,0,0,false,false,false);
        if(!fight.Finished){NightError("dream loss");yield break;}
        SaveBook();StoreBook(key,quests);quests=LoadBook(key);EnterGarden(true);
        bool fog=false,fury=false,opening=false,broken=false;
        arrivalFade=noticeTime=0;
        for(int j=0;j<2300 && !fight.Finished && fight.Alive>0;j++)
        {
            var m=fight.Mobs[0];
            if(fight.BossFilm>0 && fight.FilmAge>1.93f && (fight.Nightmare?!broken:!opening))
            {
                if(fight.Nightmare)broken=true;else opening=true;
                float field=1;MixBoss(ref field,1);
                if(!tideSong.clip || tideSong.clip.name!="PlumNightmare" || field!=0 ||
                    broken && (tideDrums.volume<=0 || tideSong.volume>0))
                {NightError("dream music");yield break;}
                RefreshHero();Follow();yield return end;CaptureScene(broken?"dream-break":"dream-intro");
            }
            if(fight.Veiled){RefreshHero();yield return end;CaptureScene("dream-voices");fight.LightLantern(true);}
            if(fight.InkLeft>0 && !fog){fog=true;RefreshHero();yield return end;CaptureScene("dream-fog");}
            if(fight.DreamFury)fury=true;
            if(j%30==0 && fight.Health<125)quests.Drink(fight);
            bool roll=m.Warning>0 && m.Warning<.22f;
            fight.Tick(1f/30,roll?(motor.Position.x>0?-1:1):0,0,false,roll,j>105,j>105,j>105);
        }
        SaveBook();
        if(!opening || !broken || !fog || !fury || fight.Calls!=2 || quests.Dream!=DreamStep.Mother)
        {NightError("dream duel "+fight.Health+" / "+fight.Mobs[0].Hp+" calls "+fight.Calls);yield break;}
        DreamBattleEnd();arrivalFade=noticeTime=0;
        int xp=quests.TotalXp,coins=quests.Coins,pots=quests.Potions;
        Interact();DreamInput(true,false);Interact();
        if(!Meeting || quests.SilverPin){NightError("dream reunion");yield break;}
        for(int i=0;i<32 && DreamTalk;i++)
        {
            pageTime=2;RefreshHero();Follow();yield return end;
            if(i==0 || i==5 || i==8 || i==9 || i==12 || i==13 || i==15 || i==16 || i==20)CaptureScene("dream-mother"+i);
            DreamInput(false,true);
        }
        if(page!=Page.Play || !quests.SilverPin || quests.HasSeolhwa || CanReplayFinale || !AtSnow)
        {NightError("missing snow offer");yield break;}
        StoreBook(key,quests);quests=LoadBook(key);EnterGarden(true);
        if(quests.TotalXp!=xp+2500 || quests.Potions!=pots+10 || quests.Coins!=coins+5 || quests.AdvanceDream(fight,DreamStep.Mother))
        {NightError("dream single reward");yield break;}
        Interact();SnowInput(true,false);
        if(quests.Snow!=SnowStep.Offer){NightError("snow cancel");yield break;}
        Interact();yield return end;CaptureScene("snow-offer");FinishSnowLines();
        if(!quests.ReadingTracks || quests.AdvanceSnow(fight,SnowStep.Petals)){NightError("snow remote");yield break;}
        for(int j=1;j<=3;j++)
        {
            motor.Position=quests.SnowTarget-new V(.13f,0,1.66f);
            motor.Speed=0;motor.Facing=motor.Yaw=0;
            fight.LightLantern(false);RefreshHero();
            if(quests.AdvanceSnow(fight,(SnowStep)j)){NightError("snow dark");yield break;}
            Interact();
            if(!fight.LanternLit || !hoofTrail[11].gameObject.activeSelf){NightError("snow print");yield break;}
            noticeTime=arrivalFade=0;yield return end;CaptureScene("snow-trail"+j);
            Interact();if(!SnowTalk){NightError("snow investigate");yield break;}
            yield return end;CaptureScene("snow-clue"+j);FinishSnowLines();
            if(j==1){StoreBook(key,quests);quests=LoadBook(key);EnterGarden(true);}
        }
        if(!ShyDeer || quests.SnowBond!=0){NightError("white deer");yield break;}
        motor.Position=quests.SnowTarget-new V(0,0,1.76f);
        motor.Speed=Movement.Run;SnowApproach(.02f);
        fight.LightLantern(false);Interact();
        if(SnowTalk || deerStartle<=0 || quests.AdvanceSnow(fight,SnowStep.Feed)){NightError("shy deer");yield break;}
        motor.Speed=0;SnowApproach(3);fight.LightLantern(true);
        if(quests.AdvanceSnow(fight,SnowStep.Feed)){NightError("deer lit");yield break;}
        Interact();
        for(int i=0;i<3;i++)
        {
            motor.Position=quests.SnowTarget-new V(.12f,0,1.75f);
            motor.Speed=0;motor.Facing=motor.Yaw=0;noticeTime=arrivalFade=0;
            RefreshHero();yield return end;CaptureScene("snow-bond"+i);
            Interact();
            if(!SnowTalk || quests.SnowBond!=i){NightError("bond "+i);yield break;}
            if(i==1){SnowInput(true,false);Interact();}
            if(i==2)
            {
                SnowInput(false,true);SnowInput(false,true);
                var bloom=cam.GetComponent<LanternBloom>();
                var saved=bloom.story;
                bloom.story=null;
                Vector3 at=snowRoot.position+Vector3.up*.81f;
                cam.transform.position=at+snowRoot.rotation*new Vector3(-2.63f,.39f,2.07f);
                cam.transform.LookAt(at);
                cam.fieldOfView=34;
                yield return end;CaptureScene("seolhwa");
                bloom.story=saved;
                Follow();
            }
            yield return end;CaptureScene("snow-scene"+i);FinishSnowLines();
            if(i==0){StoreBook(key,quests);quests=LoadBook(key);EnterGarden(true);}
        }
        if(!quests.HasSeolhwa || quests.SnowBond!=3 || quests.TotalXp!=xp+5200 || quests.AdvanceSnow(fight,SnowStep.Bell))
        {NightError("snow reward");yield break;}
        if(page!=Page.Finale || cam.cullingMask!=0 || !quests.SilverPin){NightError("missing finale");yield break;}
        FinaleInput(true);
        if(page!=Page.Finale){NightError("finale skipped");yield break;}
        pageTime=4;yield return end;CaptureScene("part-one");
        FinaleInput(true);
        if(page!=Page.Play || !motor.Garden || cam.cullingMask==0 || fight.LanternLit){NightError("finale return");yield break;}
        arrivalFade=0;yield return end;CaptureScene("after-finale");
        StoreBook(key,quests);quests=LoadBook(key);EnterGarden(true);
        if(page!=Page.Play || !quests.HasSeolhwa || !snowRoot.gameObject.activeSelf || quests.TotalXp!=xp+5200 || quests.Potions!=pots+10 || quests.Coins!=coins+5 || quests.AdvanceDream(fight,DreamStep.Mother))
        {NightError("dream single reward");yield break;}
        Debug.Log("GYH snow: three hidden tracks, approach, three bonds, old save, pet, one reward passed");
        int cues=completeChecks;
        if(!CanReplayFinale){NightError("missing finale replay on old save");yield break;}
        BeginFinale(true);
        if(page!=Page.Finale){NightError("finale replay did not open");yield break;}
        pageTime=3;FinaleInput(true);
        if(page!=Page.Play || completeChecks!=cues || quests.TotalXp!=xp+5200 || quests.Potions!=pots+10 || quests.Coins!=coins+5)
        {NightError("duplicate finale reward");yield break;}
        Interact();float target=1;MixLullaby(ref target);
        if(!lullaby || !lullaby.clip || !replaySong){NightError("dream replay");yield break;}
        motor.Position=DreamGarden.Exit;RefreshHero();Interact();
        if(!motor.WolhaVillage || quests.InGarden){NightError("dream exit");yield break;}
        if(!snowRoot.gameObject.activeSelf){NightError("snow companion");yield break;}
        Debug.Log("GYH dream: 3 memories, 6 spirits, fog, doubles, fury, reunion, finale, exploration, reload, ending replay, song and single reward passed");
    }
}
