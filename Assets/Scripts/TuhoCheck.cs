using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    // Capture the actual companion rig at a repeatable timestep. The optional
    // reel runs in the isolated smoke session, after the reload check.
    System.Collections.IEnumerator FoxReel(WaitForEndOfFrame end)
    {
        var bloom=cam.GetComponent<LanternBloom>();
        var ui=bloom.story;
        const float dt=1f/30;
        try
        {
            bloom.story=null;
            OpenCourt();
            spiritTime=blinkCount=0;
            blinkStart=1.68f;
            blinkLength=.204f;
            for(int j=0;j<135;j++)
            {
                SyncCourt();
                Vector3 at=fox.position+Vector3.up*.537f;
                float yaw=Mathf.Lerp(-.64f,.06f,j/134f);
                cam.transform.position=at+new Vector3(2.86f*Mathf.Sin(yaw),.49f,-2.86f*Mathf.Cos(yaw));
                cam.transform.LookAt(at);
                cam.fieldOfView=28;
                yield return end;
                CaptureScene("fox-motion-"+j.ToString("D3"),true);
            }
            CourtInput(true,false);
            motor.Position=new V(-.84f,0,-8.18f);
            motor.Yaw=motor.Facing=0;
            float fastest=0;
            for(int j=0;j<210;j++)
            {
                float move=j<18 || j>=172?0:j<49?.46f:1;
                bool walk=j<96 || j>=152;
                fight.Tick(dt,0,move,walk,false,false);
                RefreshHero();
                fastest=Mathf.Max(fastest,foxSpeed);
                float arc=EaseFox(0,88,j);
                float finish=EaseFox(140,209,j);
                Vector3 at=fox.position+new Vector3(-.23f,.712f+.078f*arc,.13f);
                cam.transform.position=at+new Vector3(2.59f+.61f*arc-.97f*finish,.24f+.12f*arc,1.05f+.64f*arc+.57f*finish);
                cam.transform.LookAt(at);
                cam.fieldOfView=36;
                yield return end;
                CaptureScene("fox-motion-"+(135+j).ToString("D3"),true);
            }
            Debug.Log("GYH fox reel: 345 frames, fastest "+fastest+" settled "+foxSpeed);
            if(fastest<4 || foxSpeed>.1f){Debug.LogError("Fox movement range");Application.Quit(91);}
        }
        finally{bloom.story=ui;}
    }

    // Keep the preview independent of the live wait interval. Record real
    // poses in the field and check the transition back to running as well.
    System.Collections.IEnumerator FoxRestReel(WaitForEndOfFrame end)
    {
        var bloom=cam.GetComponent<LanternBloom>();
        var ui=bloom.story;
        const float dt=1f/30;
        try
        {
            bloom.story=null;
            motor.Position=new V(-.84f,0,-8.18f);
            motor.Yaw=motor.Facing=0;
            motor.Speed=0;
            MoveFox(dt,true);
            for(int j=0;j<142;j++)MoveFox(dt,false);
            if(foxRest!=FoxRest.None){Debug.LogError("Fox rested too early");Application.Quit(92);yield break;}
            for(int j=0;j<6;j++)MoveFox(dt,false);
            if(foxRest==FoxRest.None){Debug.LogError("Fox did not rest");Application.Quit(92);yield break;}

            for(int action=1;action<=3;action++)
            {
                MoveFox(dt,true);
                foxRest=(FoxRest)action;
                restTime=action==3?1.22f:1;
                restBlend=1;
                rising=false;
                MoveFox(dt,false);
                if(sit+stretch+pawLift<.9f){Debug.LogError("Fox pose missing");Application.Quit(92);yield break;}
                motor.Speed=Movement.Run;
                for(int j=0;j<7;j++)MoveFox(dt,false);
                if(foxRest!=FoxRest.None || sit+stretch+pawLift>0){Debug.LogError("Fox failed to rise");Application.Quit(92);yield break;}
                motor.Speed=0;
            }
            Debug.Log("GYH fox idle: pause, sit, stretch, wash, interrupt passed");
            MoveFox(dt,true);
            spiritTime=blinkCount=0;
            blinkStart=1.68f;
            washSide=1;
            for(int j=0;j<450;j++)
            {
                if(j==14 || j==163 || j==286)
                {
                    foxRest=j==14?FoxRest.Sit:j==163?FoxRest.Stretch:FoxRest.Wash;
                    restTime=0;
                    restBlend=1;
                    rising=false;
                }
                fight.Tick(dt,0,j>=412?1:0,false,false,false);
                RefreshHero();
                bool side=j>=156 && j<269;
                float widen=EaseFox(380,445,j);
                float angle=side?1.12f+.3f*EaseFox(156,268,j):
                    j<156?.98f-.58f*EaseFox(0,155,j):.35f+.81f*widen;
                float distance=(side?3.02f:j<156?2.65f:2.38f)+1.5f*widen;
                Vector3 at=fox.position+new Vector3(-.26f*widen,.47f+.34f*widen,side?-.08f:.08f);
                cam.transform.position=at+new Vector3(distance*Mathf.Sin(angle),side?.28f:.38f,distance*Mathf.Cos(angle));
                cam.transform.LookAt(at);
                cam.fieldOfView=29+7*widen;
                yield return end;
                CaptureScene("fox-rest-"+j.ToString("D3"),true);
            }
            Debug.Log("GYH fox rest reel: 450 frames, speed "+foxSpeed);
        }
        finally{bloom.story=ui;}
    }

    System.Collections.IEnumerator CheckTuho(WaitForEndOfFrame end)
    {
        string key=BookKey+".tuho."+System.Guid.NewGuid().ToString("N");
        try
        {
            // Test the empty purse on its own, independent of campaign rewards.
            quests=new FerryQuests{TotalXp=quests.TotalXp};
            Scene(true);
            motor.Position=Tuho.Line;
            Interact();
            StartRound();
            if(page!=Page.Court || quests.Coins!=0)
            {Debug.LogError("GYH tuho free entry");Application.Quit(86);yield break;}
            PatrolButton();
            SyncCourt();
            yield return end;
            CaptureScene("tuho");
            PatrolButton();
            var dice=new System.Random(173);
            for(int i=0;i<1500 && !fight.Finished;i++)
            {
                int alive=fight.Alive;
                fight.Tick(1f/30,0,0,false,fight.State==ActionState.Warning && fight.Remaining<.23f,true,i%30==0,i==1);
                quests.CollectHunt(fight,alive,dice);
            }
            SaveBook();
            Scene(true);
            motor.Position=Tuho.Line;
            Interact();
            int prior=quests.Coins;
            PatrolButton();
            if(quests.Coins!=prior+1 || quests.PatrolCount!=1 || quests.Patrolling)
            {Debug.LogError("GYH tuho patrol");Application.Quit(87);yield break;}
            StartRound();
            CourtInput(true,false);
            if(quests.Coins!=prior+1 || quests.HasFox || fox.gameObject.activeSelf)
            {Debug.LogError("GYH tuho preview or cancel");Application.Quit(90);yield break;}
            Interact();
            StartRound();
            windDice=new System.Random(1);
            round.Clock=1.33f/1.79f;
            SyncCourt();
            yield return end;
            CaptureScene("tuho-aim");
            var lamp=cam.GetComponent<LanternBloom>();
            var overlay=lamp.story;
            try
            {
                lamp.story=null;
                cam.transform.position=court.position+new Vector3(.52f,1.38f,-3.41f);
                cam.transform.LookAt(court.position+Vector3.up*.47f);
                cam.fieldOfView=32;
                CaptureScene("tuho-ware");
            }
            finally {lamp.story=overlay;CourtCamera();}
            AdvanceRound(.36f,true);
            AdvanceRound(.02f,true);
            yield return end;
            CaptureScene("tuho-flight");
            AdvanceRound(.62f,false);
            yield return end;
            CaptureScene("tuho-fox");
            if(!round.Done || !round.Won || quests.Coins!=prior || !quests.HasFox || round.Hit!=10)
            {Debug.LogError("GYH tuho result");Application.Quit(88);yield break;}
            var at=fox.position+Vector3.up*.49f;
            var bloom=cam.GetComponent<LanternBloom>();
            var ui=bloom.story;
            try
            {
                bloom.story=null;
                cam.transform.position=at+new Vector3(-.66f,.692f,-2.5f);
                cam.transform.LookAt(at+Vector3.up*.08f);
                cam.fieldOfView=32;
                CaptureScene("tuho-portrait");
                cam.transform.position=at+new Vector3(1.66f,.425f,-2.14f);
                cam.transform.LookAt(at+Vector3.up*.061f+Vector3.forward*.18f);
                CaptureScene("tuho-profile");
                cam.transform.position=at+new Vector3(.77f,.074f,-2.87f);
                cam.transform.LookAt(at+Vector3.up*.072f+Vector3.forward*.13f);
                cam.fieldOfView=27;
                CaptureScene("tuho-spirit");
            }
            finally{bloom.story=ui;CourtCamera();}
            StoreBook(key,quests);
            quests=LoadBook(key);
            CourtInput(true,false);
            motor.Position=new V(-3.65f,0,-21.73f);
            motor.Yaw=.08f;
            motor.Facing=2.94f;
            for(int i=0;i<36;i++)SyncCourt();
            RefreshHero();
            yield return end;
            CaptureScene("tuho-follow");
            if(!quests.HasFox || !fox.gameObject.activeSelf || quests.TuhoBest<10)
            {Debug.LogError("GYH tuho reload");Application.Quit(89);yield break;}
            Debug.Log("GYH tuho: entry fee, patrol, free cancellation, single arrow, bullseye, fox and score reload passed");
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhFoxReel")>=0)
                yield return FoxReel(end);
            if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhFoxRestReel")>=0)
                yield return FoxRestReel(end);
        }
        finally{PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
    }
}
