using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    System.Collections.IEnumerator CheckTuho(WaitForEndOfFrame end)
    {
        string key=BookKey+".tuho."+System.Guid.NewGuid().ToString("N");
        try
        {
            Scene(true);
            motor.Position=Tuho.Line;
            Interact();
            StartRound();
            if(page!=Page.Court || quests.Coins!=0)
            {Debug.LogError("GYH tuho free entry");Application.Quit(86);yield break;}
            PatrolButton();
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
            round.Clock=.54f;
            yield return end;
            CaptureScene("tuho-aim");
            AdvanceRound(.36f,true);
            yield return end;
            CaptureScene("tuho-flight");
            AdvanceRound(.62f,false);
            round.Clock=1.33f/1.79f;
            AdvanceRound(.94f,true);
            yield return end;
            CaptureScene("tuho-fox");
            round.Clock=1.55f;
            AdvanceRound(.91f,true);
            if(!round.Done || !round.Won || quests.Coins!=prior || !quests.HasFox)
            {Debug.LogError("GYH tuho result");Application.Quit(88);yield break;}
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
            Debug.Log("GYH tuho: entry fee, patrol, three arrows, bullseye, fox and score reload passed");
        }
        finally{PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
    }
}
