using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    System.Collections.IEnumerator CheckSendScene(WaitForEndOfFrame end)
    {
        string key=BookKey+".send."+System.Guid.NewGuid().ToString("N");
        try
        {
            Interact();FinishSailing();
            for(int j=0;j<(int)SendStep.Complete;j++)
            {
                SendStep phase=(SendStep)j;
                if(quests.Send!=phase){Debug.LogError("GYH send step "+phase);Application.Quit(92);yield break;}
                if(phase==SendStep.Battle)
                {
                    for(int i=0;i<2200 && !fight.Finished;i++)
                    {
                        fight.Tick(1f/30,0,0,false,false,false);
                        if(fight.Mist && !fight.LanternLit)ToggleLantern();
                        if(i==42 || i==139 || i==190)
                        {
                            RefreshHero();yield return end;CaptureScene(i==42?"surge-intro":i==139?"surge":"surge-jet");
                        }
                    }
                    if(fight.State!=ActionState.Fallen){Debug.LogError("GYH surge defeat");Application.Quit(93);yield break;}
                    SaveBook();Scene(true);
                }
                motor.Position=phase==SendStep.Offer || phase==SendStep.Children?new V(1.6f,0,57.08f+Hill.RoadLength):
                    quests.SendTarget+new V(0,0,1.04f);
                if(phase==SendStep.Top)
                {
                    fight.LightLantern(false);
                    Interact();
                    if(SendTalk || !fight.LanternLit){Debug.LogError("GYH send dark");Application.Quit(94);yield break;}
                }
                fight.LightLantern(true);
                RefreshHero();
                Interact();
                if(!SendTalk){Debug.LogError("GYH send dialog "+phase);Application.Quit(95);yield break;}
                if(phase==SendStep.Offer){Open(Page.Play);Interact();}
                int count=Lines.Length;
                for(int k=0;k<count;k++)
                {
                    pageTime=phase==SendStep.Seal && k==2?2.74f:Departing?2.94f:1.35f;
                    SyncSend();SendCamera();
                    yield return end;
                    if(phase==SendStep.Dock && (k==1 || k==9 || k==13 || k==17 || k==18))CaptureScene("family-"+k);
                    if(phase==SendStep.Seal && k==2)CaptureScene("seal");
                    if(phase==SendStep.Dock && k==17)
                    {
                        pageTime=5.46f;SyncSend();SendCamera();yield return end;CaptureScene("family-away");
                    }
                    if(phase==SendStep.Mother || phase==SendStep.Coat)CaptureScene("send-"+phase);
                    Confirm();
                }
                if(phase==SendStep.Battle)
                {
                    bool relit=false;
                    for(int i=0;i<1400 && !fight.Finished;i++)
                    {
                        if(fight.Mist && !fight.LanternLit)
                        {
                            RefreshHero();yield return end;CaptureScene("surge-mist");
                            ToggleLantern();relit=true;
                        }
                        bool dodge=fight.Mobs[0].Warning>0 && fight.Mobs[0].Warning<.23f;
                        fight.Tick(1f/30,dodge?(motor.Position.x>Encounter.Basin.x?-1:1):0,0,false,dodge,true,i%15==0,i%15==0);
                        if(i==164){RefreshHero();yield return end;CaptureScene("surge-minions");}
                    }
                    if(!relit || !fight.Called || !EndSurge()){Debug.LogError("GYH surge victory "+fight.State+" hp "+fight.Health+" boss "+fight.Mobs[0].Hp);Application.Quit(96);yield break;}
                }
                StoreBook(key,quests);quests=LoadBook(key);
            }
            if(quests.TotalXp!=4420 || quests.Potions!=41 || quests.Send!=SendStep.Complete || quests.AdvanceSend(fight,SendStep.Seal))
            {Debug.LogError("GYH send payout");Application.Quit(97);yield break;}
            Confirm();motor.Position=WillowBank.Landing;Interact();FinishSailing();
            arrivalFade=noticeTime=0;
            motor.Position=new V(25.6f,0,-36);
            motor.Yaw=motor.Facing=Mathf.PI*.5f;
            for(int i=0;i<77;i++)fight.Tick(1f/30,0,1,false,false,false);
            RefreshHero();yield return end;CaptureScene("field");
            if(fight.Pursuers==0 || motor.Position.x<36){Debug.LogError("GYH field enter");Application.Quit(98);yield break;}
            for(int i=0;i<140;i++)fight.Tick(1f/30,0,i<42?-1:0,false,false,false);
            if(fight.Pursuers>0 || fight.FieldKills!=0 || fight.Mobs[0].Temperament!=Encounter.Temper.Watch)
            {Debug.LogError("GYH field return");Application.Quit(99);yield break;}
            for(int i=0;i<165;i++)fight.Tick(1f/30,0,i<55?1:0,false,false,true,i==58,false);
            if(fight.FieldKills==0 || fight.Finished){Debug.LogError("GYH field hunt");Application.Quit(100);yield break;}
            motor.Position=new V(90,0,-60.6f);
            motor.Yaw=motor.Facing=Mathf.PI*.79f;
            for(int i=0;i<9;i++)fight.Tick(1f/30,0,0,false,false,false);
            RefreshHero();yield return end;CaptureScene("deep-field");
            if(fight.Mobs[14].Temperament!=Encounter.Temper.Chase){Debug.LogError("GYH outer field");Application.Quit(100);yield break;}
            Debug.Log("GYH field: walk, aggro, leash, home and field kill passed");
            Debug.Log("GYH send: three memories, defeat, retry, mist, children, farewell, seal and payout passed");
        }
        finally{PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
    }
}
