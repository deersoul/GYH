using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    System.Collections.IEnumerator CheckLedgerScene(WaitForEndOfFrame end)
    {
        string testKey=BookKey+".Ledger."+System.Guid.NewGuid().ToString("N");
        try
        {
            Scene(true);arrivalFade=noticeTime=0;
            motor.Position=FerryQuests.Inn+new V(1.4f,0,-1.23f);
            RefreshHero();Interact();
            if(!LedgerTalk || !LedgerOffer){Debug.LogError("GYH ledger legacy");Application.Quit(111);yield break;}
            Open(Page.Play);
            Interact();
            yield return end;CaptureScene("ledger-inn");
            while(LedgerTalk)ConfirmLedger();
            motor.Position=MistVale.Gate;
            Interact();
            if(!motor.Vale || quests.Ledger!=LedgerStep.Elder){Debug.LogError("GYH vale entry");Application.Quit(112);yield break;}
            fight.LightLantern(true);
            motor.Yaw=-2.32f;
            RefreshHero();yield return end;CaptureScene("vale");
            CaptureChart(Region.Vale,"vale",3);
            var start=motor.Position;
            float yaw=motor.Yaw,face=motor.Facing,pitch=motor.Pitch,zoom=motor.Zoom;
            motor.Yaw=motor.Facing=0;motor.Pitch=.24f;motor.Zoom=4.65f;
            motor.Position=new V(9,0,-136.4f);
            RefreshHero();yield return end;CaptureScene("north-pass");
            motor.Position=start;motor.Yaw=yaw;motor.Facing=face;motor.Pitch=pitch;motor.Zoom=zoom;
            RefreshHero();
            var view=cam.transform;
            view.position=World(MistVale.Shrine)+new Vector3(3.3f,2.02f,6.23f);
            view.LookAt(World(MistVale.Shrine)+new Vector3(0,2.02f,-1.19f));
            cam.fieldOfView=34;
            CaptureScene("shrine-roof");
            bool oldPortrait=portrait;
            portrait=true;
            var offering=CenserPosition(MistVale.Shrine-new V(0,0,1.26f));
            view.position=offering+new Vector3(-.24f,.734f,1.744f);
            view.LookAt(offering+Vector3.up*.412f);
            cam.fieldOfView=33;
            CaptureScene("incense");
            view.position=offering+new Vector3(.561f,.569f,2.24f);
            view.LookAt(offering+Vector3.up*.461f);
            CaptureScene("incense-side");
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhIncenseReel")>=0)
            {
                System.IO.Directory.CreateDirectory(System.IO.Path.Combine(Application.dataPath,"..","GYH-censer-reel"));
                int previousRate=Time.captureFramerate;
                try
                {
                    Time.captureFramerate=30;
                    for(int i=0;i<180;i++)
                    {
                        yield return end;
                        float u=.5f-.5f*Mathf.Cos(i*Mathf.PI/179);
                        view.position=offering+new Vector3(Mathf.Lerp(.561f,-.245f,u),Mathf.Lerp(.569f,.734f,u),Mathf.Lerp(2.24f,1.89f,u));
                        view.LookAt(offering+Vector3.up*Mathf.Lerp(.461f,.453f,u));
                        cam.fieldOfView=33;
                        CaptureScene("censer-reel/frame-"+i.ToString("D3"),true);
                    }
                }
                finally { Time.captureFramerate=previousRate; }
            }
            portrait=oldPortrait;
            RefreshHero();
            for(int part=1;part<=4;part++)
            {
                motor.Position=quests.LedgerTarget+new V(0,0,1.61f);
                if(part==3)
                {
                    for(int j=0;j<460 && fight.Mobs[0].Hp>0;j++)
                    {
                        fight.Tick(1f/30,0,0,false,false,true,j==2,j==5);
                        if(j==16){RefreshHero();yield return end;CaptureScene("grave");}
                    }
                    if(fight.Mobs[0].Hp>0){Debug.LogError("GYH grave fight");Application.Quit(113);yield break;}
                }
                RefreshHero();Interact();
                if(!LedgerTalk || reading!=(LedgerStep)part){Debug.LogError("GYH ledger dialog "+part+" "+quests.Ledger+" "+fight.Pursuers);Application.Quit(114);yield break;}
                while(LedgerTalk)
                {
                    pageTime=Flashback && part==4?2.27f:1.7f;
                    SyncVale();LedgerCamera();yield return end;
                    if(verse==0 || Flashback || part==1 && verse==4 || part==4 && verse==3)
                        CaptureScene("ledger-"+part+"-"+verse);
                    ConfirmLedger();
                }
                StoreBook(testKey,quests);quests=LoadBook(testKey);
            }
            if(!fight.Trial){Debug.LogError("GYH no trial");Application.Quit(115);yield break;}
            for(int k=0;k<750 && !fight.Finished;k++)fight.Tick(.05f,0,0,false,false,false);
            if(fight.Health>0 || quests.Ledger!=LedgerStep.Trial){Debug.LogError("GYH death");Application.Quit(116);yield break;}
            EnterVale(true,true);arrivalFade=noticeTime=0;
            bool mirage=false,sealSeen=false,chainSeen=false,litSeen=false,darkSeen=false;
            for(int j=0;j<2400 && !fight.Finished;j++)
            {
                if(fight.Veiled && fight.BossFilm<=0)
                {
                    RefreshHero();yield return end;CaptureScene(fight.Sealed?"ledger-hidden":"ledger-mirage");
                    mirage|=!fight.Sealed;ToggleLantern();
                }
                if(fight.PageSeen && fight.BossFilm<=0 && fight.Sentence<fight.SentenceLength-.38f &&
                    (fight.LastInk?!darkSeen:!litSeen))
                {
                    RefreshHero();yield return end;CaptureScene(fight.LastInk?"ledger-black":"ledger-thread");
                    if(fight.LastInk)darkSeen=true;else litSeen=true;
                }
                bool dodge=fight.Mobs[0].Warning>0 && fight.Mobs[0].Warning<.23f;
                V seek=fight.PageSeen && !fight.PageInReach?(fight.Mobs[1].Position-motor.Position).Unit.Turn(-motor.Yaw):new V();
                bool strike=!fight.Sealed || fight.Sentence<fight.SentenceLength-1.35f;
                fight.Tick(1f/30,seek.x,seek.z,false,dodge,strike,strike && j%12==0,strike && j%12==0);
                float fieldGain=.35f;
                MixBoss(ref fieldGain,1f/30);
                if(j==46 && (!tideSong.clip || !tideDrums.clip || tideSong.clip.name!="WardenInk" || tideDrums.clip.name!="WardenNight"))
                    throw new System.Exception("Missing warden music");
                if(j==46 || (!sealSeen && fight.Sealed) || (!chainSeen && fight.Chains && fight.Mobs[0].Warning>.2f))
                {
                    RefreshHero();yield return end;
                    CaptureScene(j==46?"warden":fight.Sealed?"ledger-seal":"ledger-chains");
                    chainSeen|=fight.Chains;sealSeen|=fight.Sealed;
                }
            }
            if(fight.BrokenSeals!=2 || !litSeen || !darkSeen || !mirage || !chainSeen || !EndTrial())
            {Debug.LogError("GYH warden fight "+fight.State+" "+fight.BrokenSeals+" "+fight.Calls+" "+fight.Health);Application.Quit(117);yield break;}
            int award=quests.TotalXp;
            int bottles=quests.Potions;
            motor.Position=MistVale.Elder+new V(0,0,1.68f);
            RefreshHero();Interact();
            while(LedgerTalk)
            {
                if(reading==LedgerStep.Complete){yield return end;CaptureScene("ledger-end");}
                ConfirmLedger();
            }
            StoreBook(testKey,quests);quests=LoadBook(testKey);
            if(quests.Ledger!=LedgerStep.Complete || quests.TotalXp!=award+FerryQuests.LedgerXp ||
                quests.Potions!=bottles+FerryQuests.LedgerPotions || quests.AdvanceLedger(fight,LedgerStep.Return))
            {Debug.LogError("GYH ledger reward");Application.Quit(118);yield break;}
            motor.Position=MistVale.Exit;
            Interact();
            if(motor.Vale || quests.InVale){Debug.LogError("GYH vale exit");Application.Quit(119);yield break;}
            Debug.Log("GYH ledger: legacy, cancel, entry, memories, grave, fail, retry, chains, clones, seals, reward, reload, exit passed");
        }
        finally{PlayerPrefs.DeleteKey(testKey);PlayerPrefs.Save();}
    }
}
