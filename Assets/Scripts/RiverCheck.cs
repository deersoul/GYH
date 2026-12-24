using UnityEngine;
using System.Collections;
using GYH;

public sealed partial class FerryGame
{
    IEnumerator CheckRiverReel(WaitForEndOfFrame end)
    {
        bool film=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhPierFilm")>=0;
        bool ending=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhPierEnding")>=0;
        int frame=0;
        quests=new FerryQuests{Main=QuestStage.Complete,Delivery=QuestStage.Complete,Hunt=QuestStage.Complete,
            Guest=QuestStage.Complete,Lights=CrossingStep.Complete,TotalXp=3580,Potions=36,Across=true,
            Flood=FloodStep.Complete,Shrine=ShrineStep.Complete,WestLit=true,EastLit=true,Echo=EchoStep.Complete,
            Paper=PaperStep.Complete,Send=SendStep.Battle};
        Scene(true);
        if(ending)film=false;
        if(film)feedback.CaptureFrame=0;
        StartWillowBattle(Encounter.Whirlpool(3580,0));
        const float dt=1f/30;
        bool changeLogged=false,storm=false,hidden=false,seen=false,wave=false;
        for(int k=0;k<1300 && !fight.Finished;k++)
        {
            var m=fight.Mobs[0];
            if(fight.Mist && !fight.LanternLit && m.Warning<fight.SurgeDelay-.42f)ToggleLantern();
            bool dodge=m.Warning>0 && m.Warning<.22f;
            fight.Tick(dt,dodge?(motor.Position.x>Encounter.Basin.x?-1:1):0,0,false,dodge,true,k%15==0,k%15==0);
            float gain=.35f;
            MixBoss(ref gain,dt);
            bool shot=k==62 || (fight.Travelling && !wave && fight.WaveTravel>1.7f) ||
                (!hidden && fight.Mist) || (!seen && fight.Mist && fight.LanternLit) ||
                (!storm && fight.Storm && fight.FilmAge>1.18f);
            if(!shot && !film)continue;
            if(!changeLogged && fight.Storm){changeLogged=true;Debug.Log("GYH pier62 change "+frame);}
            RefreshHero();
            yield return end;
            if(film)
            {
                CaptureScene("pier-reel-"+frame.ToString("D4"),true);
                feedback.CaptureFrame=++frame;
            }
            if(shot)CaptureScene("pier62-"+(k==62?"intro":fight.Storm?"storm":fight.Mist?(fight.LanternLit?"seen":"mist"):"wave"));
            if(shot)storm|=fight.Storm && fight.FilmAge>1.18f;
            hidden|=fight.Mist;
            seen|=fight.Mist && fight.LanternLit;
            wave|=fight.Travelling && fight.WaveTravel>1.7f;
        }
        Debug.Log("GYH pier62 "+fight.State+" storm "+storm+" wave "+wave+" dive "+seen);
        if(film)
        {
            Debug.Log("GYH pier62 clear "+frame);
            for(int k=0;k<67;k++)
            {
                riverCalm=k*dt;
                Follow();yield return end;
                CaptureScene("pier-reel-"+frame.ToString("D4"),true);
                feedback.CaptureFrame=++frame;
            }
        }
        riverCalm=1.16f;RefreshHero();yield return end;CaptureScene("pier62-calm");
        if(!storm || !wave || !seen || !EndSurge()){Application.Quit(18);yield break;}
        if(ending){film=true;feedback.CaptureFrame=0;}
        Debug.Log("GYH pier62 dock "+frame);
        quests.Send=SendStep.Dock;
        motor.Position=FerryQuests.FarewellSpot+new V(0,0,1.04f);
        fight.LightLantern(true);
        RefreshHero();
        for(int j=0;j<2;j++)
        {
            if(j==1)Debug.Log("GYH pier62 seal "+frame);
            Interact();
            if(!SendTalk){Application.Quit(19);yield break;}
            int count=Lines.Length;
            for(int k=0;k<count;k++)
            {
                if(film)
                {
                    int length=ending && j==0 && k<18?0:j==1?(k==0?121:k==1?151:183):k==8?133:k==9?114:k==10?142:k==13?128:k==15?132:k==16?141:k==17?169:k==18?126:0;
                    for(int n=0;n<length;n++)
                    {
                        pageTime=n*dt;
                        AnimateSend();
                        yield return end;
                        CaptureScene((ending?"page-reel-":"pier-reel-")+frame.ToString("D4"),true);
                        feedback.CaptureFrame=++frame;
                    }
                    ConfirmSend();
                    continue;
                }
                float[] times=j==0?(k==17?new[]{.46f,1.12f,1.55f,2.94f,4.54f,5.37f}:new[]{1.14f}):k==2?new[]{1.19f,2.74f,4.21f}:new[]{1.21f,2.64f};
                foreach(float at in times)
                {
                    pageTime=at;
                    for(int p=0;p<7;p++)
                    {
                        SyncSend();SendCamera();
                        yield return end;
                    }
                    CaptureScene("pier62-"+j+"-"+k+"-"+Mathf.RoundToInt(at*100));
                }
                ConfirmSend();
            }
        }
        if(quests.Send!=SendStep.Complete || quests.TotalXp!=4420){Application.Quit(20);yield break;}
        Debug.Log("GYH pier62 passed "+frame);
    }
}
