using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    System.Collections.IEnumerator CheckFishing(WaitForEndOfFrame end)
    {
        var keep=quests;
        string key=BookKey+".Fishing."+System.Guid.NewGuid().ToString("N");
        try
        {
            quests=new FerryQuests{HasFox=true};
            Scene(true);
            motor.Position=Angling.Spot-new V(1.25f,0,0);
            motor.Yaw=motor.Facing=1.57f;
            RefreshHero();yield return end;CaptureScene("fishing-dock");
            CaptureChart(Region.Bank,"fishing",7);
            Interact();
            if(!AtFishery)throw new System.InvalidOperationException("Fishing spot");
            fight.LightLantern(true);
            castLine=new Angling(new System.Random(312));
            FishingCamera();yield return end;CaptureScene("fishing");
            fishBook=true;FishingCamera();yield return end;CaptureScene("fishing-empty");
            fishBook=false;
            StepFishing(0,true,false);
            StepFishing(17,false,false);
            FishingCamera();yield return end;CaptureScene("fishing-wait");
            StepFishing(7.99f,true,true);
            if(castLine.Stage!=CastStage.Waiting)throw new System.InvalidOperationException("Early bite");
            StepFishing(25f-castLine.Age,false,false);
            if(castLine.Stage!=CastStage.Bite)throw new System.InvalidOperationException("Late bite");
            FishingCamera();yield return end;CaptureScene("fishing-bite");
            StepFishing(2,false,false);
            if(castLine.Stage!=CastStage.Lost)throw new System.InvalidOperationException("Timeout");
            for(int fault=0;fault<2;fault++){
                StepFishing(0,true,false);StepFishing(25,false,false);StepFishing(.3f,true,true);
                for(int k=0;k<120;k++)StepFishing(.04f,false,fault==1);
                if(castLine.Stage!=CastStage.Lost)throw new System.InvalidOperationException("Line failure");
            }
            FishingCamera();yield return end;CaptureScene("fishing-snap");
            int stones=0;
            for(int i=0;i<10000;i++)
            {
                castLine.Cast(i>=1000);
                if(i<1000 && castLine.Target.Rank>=3)throw new System.InvalidOperationException("Lantern gate");
                castLine.Tick(25,false,false,quests);
                castLine.Tick(.35f,true,true,quests);
                for(int j=0;j<450 && castLine.Stage==CastStage.Reel;j++)
                {
                    castLine.Tick(1f/30,false,castLine.Tension<.55f,quests);
                    if(i==0 && j==70){FishingCamera();yield return end;CaptureScene("fishing-reel");}
                }
                if(castLine.Stage!=CastStage.Lift)throw new System.InvalidOperationException("Landing");
                castLine.Tick(1.5f,false,false,quests);
                if(castLine.Stage==CastStage.Stone)stones++;
                if(stones==1 && castLine.Stage==CastStage.Stone || !castLine.Pebble && castLine.First && (castLine.Id==7 || castLine.Id==8 || castLine.Id==14)){
                    FishingCamera();yield return end;
                    CaptureScene("fishing-"+(castLine.Pebble?"stone":castLine.Id.ToString()));
                }
            }
            if(stones<4800 || stones>5200 || quests.SpeciesCount!=15 || quests.SpareFish!=10000-stones-15 || quests.Coins!=0)
                throw new System.InvalidOperationException("Catch distribution");
            int credits=quests.SpareFish/5;
            if(!quests.TradeCatch() || quests.Coins!=credits || quests.TradeCatch() || !quests.WearFish(8))throw new System.InvalidOperationException("Sale");
            StoreBook(key,quests);quests=LoadBook(key);quests.PrepareFish();
            if(quests.SpeciesCount!=15 || quests.FishBest[8]<165 || quests.FishCharm!=9)throw new System.InvalidOperationException("Catch restore");
            fishBook=true;chosenFish=8;FishingCamera();yield return end;CaptureScene("fishing-book");
            FishInput(true,false);FishInput(true,false);
            motor.Yaw=2.75f;motor.Position=new V(0,0,-17);
            RefreshHero();yield return end;CaptureScene("fishing-companion");
            if(!fox.gameObject.activeSelf || !fishModel.gameObject.activeSelf || page!=Page.Play)
                throw new System.InvalidOperationException("Companions");
            Debug.Log("GYH fishing: 25s, hook timeout, snap, slack, 10000 casts stones="+stones+", 15 species, exchange, save and two companions passed");
        }
        finally
        {
            quests=keep;castLine=new Angling(new System.Random());
            PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();
        }
    }
}
