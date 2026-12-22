using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    System.Collections.IEnumerator CheckPaperScene(WaitForEndOfFrame end)
    {
        string key=BookKey+".paper."+System.Guid.NewGuid().ToString("N");
        try
        {
            Interact();FinishSailing();
            motor.Position=new V(1.79f,0,57.1f+Hill.RoadLength);
            fight.LightLantern(false);
            RefreshHero();
            Interact();Open(Page.Play);
            if(!quests.PaperOpen || quests.Paper!=PaperStep.Offer)
            {Debug.LogError("GYH paper cancel");Application.Quit(76);yield break;}
            Interact();
            yield return end;
            CaptureScene("paper-offer");
            Confirm();
            motor.Position=new V(-1.44f,0,45.36f);
            motor.Yaw=Mathf.PI;
            motor.Tick(.94f,0,1,false,true);
            if(motor.Position.z<44.5f || quests.AdvancePaper(fight) || oldDock.gameObject.activeSelf)
            {Debug.LogError("GYH paper dark gate");Application.Quit(77);yield break;}
            Interact();Interact();
            yield return end;
            CaptureScene("paper-boat");
            Confirm();
            StoreBook(key,quests);
            quests=LoadBook(key);
            Scene(true);
            motor.Position=new V(-1.44f,0,45.36f);
            motor.Yaw=Mathf.PI;
            if(quests.Paper!=PaperStep.Crossing)
            {Debug.LogError("GYH paper launch");Application.Quit(78);yield break;}
            fight.LightLantern(false);RefreshHero();
            if(waterway.gameObject.activeSelf || motor.PaperPath)
            {Debug.LogError("GYH paper dark reload");Application.Quit(79);yield break;}
            ToggleLantern();
            motor.Tick(1.6f,0,1,false,false);
            ToggleLantern();
            noticeTime=0;
            RefreshHero();
            yield return end;
            CaptureScene("paper-current");
            motor.Yaw=3.56f;
            motor.Tick(.78f,0,1,false,false);
            RefreshHero();
            yield return end;
            CaptureScene("paper-path");
            motor.Yaw=Mathf.PI;
            if(!fight.LanternLit || !motor.PaperPath || motor.Position.z>39)
            {Debug.LogError("GYH paper crossing");Application.Quit(80);yield break;}
            motor.Tick(1.605f,0,1,false,false);
            RefreshHero();
            yield return end;
            CaptureScene("paper-dock");
            Interact();
            yield return end;
            CaptureScene("paper-child");
            Confirm();
            motor.Position=new V(-8.16f,0,23.9f);
            Interact();
            yield return end;
            CaptureScene("paper-tag");
            Confirm();
            StoreBook(key,quests);
            quests=LoadBook(key);
            if(quests.Paper!=PaperStep.Farewell)
            {Debug.LogError("GYH paper token");Application.Quit(81);yield break;}
            motor.Position=new V(-6.08f,0,27.05f);
            Interact();Confirm();
            if(quests.Paper!=PaperStep.Report || lostChild.gameObject.activeSelf)
            {Debug.LogError("GYH paper reply");Application.Quit(82);yield break;}
            motor.Tick(4.04f,0,1,false,false);
            if(motor.Position.z<44.5f)
            {Debug.LogError("GYH paper return");Application.Quit(83);yield break;}
            ToggleLantern();
            motor.Position=new V(1.79f,0,57.1f+Hill.RoadLength);
            Interact();Confirm();
            yield return end;
            CaptureScene("paper-reward");
            StoreBook(key,quests);
            quests=LoadBook(key);
            if(quests.Paper!=PaperStep.Complete || quests.TotalXp!=3580 || quests.Potions!=36 ||
                quests.AdvancePaper(fight) || motor.PaperPath || fight.LanternLit)
            {Debug.LogError("GYH paper payout");Application.Quit(84);yield break;}
            Confirm();
            motor.Position=WillowBank.Landing;
            Interact();FinishSailing();
            if(motor.Willow || oldDock.gameObject.activeSelf)
            {Debug.LogError("GYH paper ferry");Application.Quit(85);yield break;}
            Debug.Log("GYH paper: cancel, dark roll, launch reload, lights, walking both ways, lost tag, reply, one reward, ferry passed");
        }
        finally{PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
    }
}
