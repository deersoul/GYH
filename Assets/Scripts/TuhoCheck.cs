using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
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
                cam.transform.position=at+new Vector3(-1.18f,.87f,-2.46f);
                cam.transform.LookAt(at+Vector3.up*.08f);
                cam.fieldOfView=29;
                CaptureScene("tuho-portrait");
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
        }
        finally{PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
    }
}
