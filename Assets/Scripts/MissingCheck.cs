using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    System.Collections.IEnumerator CheckMissingScene(WaitForEndOfFrame end)
    {
        string key=BookKey+".Missing."+System.Guid.NewGuid().ToString("N");
        try
        {
            EnterVale(false,true);arrivalFade=0;
            motor.Position=MistVale.Elder+new V(0,0,1.48f);
            fight.LightLantern(true);
            RefreshHero();Interact();
            if(!MissingTalk || quests.Missing!=MissingStep.Offer){MissingError("offer");yield break;}
            Open(Page.Play);
            motor.Position=Hollow.Brother+new V(1.34f,0,3.92f);
            RefreshHero();
            yield return end;
            var effect=cam.GetComponent<LanternBloom>();
            var normalUI=effect.story;
            try
            {
                effect.story=null;
                var focus=World(Hollow.Brother)+Vector3.up*.99f;
                cam.transform.position=focus+new Vector3(-1.03f,.16f,3.29f);
                cam.transform.LookAt(focus);cam.fieldOfView=35;
                CaptureScene("missing-village");
                var face=townHeads[0].transform;
                var at=face.position-Vector3.up*.035f;
                cam.transform.position=at+face.right*.87f+face.forward*.52f;
                cam.transform.LookAt(at);cam.fieldOfView=24;
                CaptureScene("deokgu-ear");
            }
            finally{effect.story=normalUI;}
            motor.Position=MistVale.Elder+new V(0,0,1.48f);
            RefreshHero();Interact();
            yield return end;CaptureScene("missing-deokgu");
            for(int i=0;i<3;i++)
            {
                if(i>0){motor.Position=quests.MissingTarget(motor.Position)+new V(0,0,1.52f);RefreshHero();Interact();}
                if(!MissingTalk || (int)conversation!=i){MissingError("dialog"+i);yield break;}
                if(i>0){yield return end;CaptureScene(i==1?"missing-witness":"missing-shoe");}
                while(MissingTalk)ConfirmMissing();
            }
            for(int i=1;i<Hollow.Trail.Length;i++)
            {
                motor.Position=Hollow.Trail[i-1];
                AimMissing();RefreshHero();
                if(i==3)
                {
                    for(int j=0;j<16;j++)fight.Tick(.05f,0,0,false,false,false);
                    RefreshHero();
                    if(!memories[0].gameObject.activeInHierarchy || !passingRider.root.gameObject.activeInHierarchy)
                    {MissingError("memories");yield break;}
                }
                if(i==3 || i==6){yield return end;CaptureScene("missing-track"+i);}
                motor.Position=Hollow.Trail[i];
                fight.LightLantern(false);RefreshHero();
                if(quests.FollowHooves(fight) || hoofPath[i-1].gameObject.activeSelf || memories[0].gameObject.activeSelf || passingRider.root.gameObject.activeSelf){MissingError("dark");yield break;}
                fight.LightLantern(true);
                if(!quests.FollowHooves(fight)){MissingError("track "+i);yield break;}
                SaveBook();
                if(i==5){StoreBook(key,quests);quests=LoadBook(key);EnterVale(false,true);}
            }
            if(quests.Missing!=MissingStep.Hunt){MissingError("hunt");yield break;}
            for(int k=0;k<5;k++)
            {
                if((quests.LostSlain&(1<<k))!=0)continue;
                EnterVale(false,true);
                fight.LightLantern(true);
                motor.Position=Hollow.Guards[k]+new V(0,0,1.51f);
                for(int j=0;j<420 && !fight.Finished && fight.Mobs[4+k].Hp>0;j++)
                {
                    fight.Tick(1f/30,0,0,false,false,true,j==2,j==6);
                    if(j==14 && k==0){RefreshHero();yield return end;CaptureScene("missing-ghost");}
                }
                SaveBook();StoreBook(key,quests);quests=LoadBook(key);
                if((quests.LostSlain&(1<<k))==0){MissingError("ghost "+k);yield break;}
            }
            EnterVale(false,true);fight.LightLantern(true);
            motor.Position=Hollow.Trail[7]+new V(0,0,-2);
            RefreshHero();yield return end;CaptureScene("missing-rescue");
            int xp=quests.TotalXp,coins=quests.Coins,pots=quests.Potions;
            foreach(int id in new[]{1,2,0,3,4})
            {
                if(id<3)motor.Position=Hollow.Captives[id]+new V(0,0,1.42f);
                if(id==3)motor.Position=Hollow.Sister+new V(0,0,1.42f);
                RefreshHero();Interact();
                if(!MissingTalk || (id<3 && resident!=id)){MissingError("visit "+id);yield break;}
                while(MissingTalk)
                {
                    if((verse==0 && id!=0 && id!=2) || (verse==4 && id==3) || (conversation==MissingStep.Report && verse==1))
                    {pageTime=1.9f;SyncVale();MissingCamera();yield return end;CaptureScene("missing-"+conversation+"-"+verse);}
                    ConfirmMissing();
                }
                StoreBook(key,quests);quests=LoadBook(key);
                if(id==1){EnterVale(false,true);fight.LightLantern(true);}
            }
            if(quests.Freed!=7 || quests.Missing!=MissingStep.Complete || quests.TotalXp!=xp+900 ||
                quests.Coins!=coins+2 || quests.Potions!=pots+6 || quests.AtMissing(fight))
            {MissingError("payout");yield break;}
            LeaveVale();
            Debug.Log("GYH missing: offer, clues, lantern, trail reload, five ghosts, three rescues, sister, single reward passed");
        }
        finally{PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
    }
    void MissingError(string point)
    {
        Debug.LogError("GYH missing failed at "+point+" "+quests.Missing+" "+quests.Hooves+" "+quests.LostSlain+" "+quests.Freed);
        Application.Quit(120);
    }
}
