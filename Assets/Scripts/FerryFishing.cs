using UnityEngine;
using GYH;
using static UnityEngine.Mathf;

public sealed partial class FerryGame
{
    Angling castLine=new Angling(new System.Random());
    int chosenFish;
    bool fishBook;
    bool AtFishery=>page==Page.Fishing;
    bool NearFishery=>village && !motor.Willow && !motor.Vale && !fight.Roaming && (motor.Position-Angling.Spot).Length<2.22f;
    static readonly Rect fishBack=new Rect(54,40,151,56),fishLog=new Rect(1004,40,222,56),
        fishLight=new Rect(61,594,202,64),fishAction=new Rect(465,580,350,82),
        fishSell=new Rect(988,594,230,64),fishEquip=new Rect(777,551,339,64);
    static Rect SpeciesCard(int i)=>new Rect(78+i%3*210,152+i/3*89,199,78);
    static bool OnLine(Rect area,StoryCanvas s)
    {
        if(Input.GetKey(KeyCode.F) || Input.GetKey(KeyCode.Return) || Input.GetKey(KeyCode.Space))return true;
        if(Input.GetMouseButton(0) && area.Contains(s.Local(Input.mousePosition)))return true;
        for(int i=0;i<Input.touchCount;i++)
        {
            var p=Input.GetTouch(i);
            if(p.phase!=TouchPhase.Ended && p.phase!=TouchPhase.Canceled && area.Contains(s.Local(p.position)))return true;
        }
        return false;
    }
    void VisitFishing()
    {
        quests.PrepareFish();
        castLine.Reset();
        noticeTime=0;fishBook=false;
        chosenFish=Max(0,quests.FishCharm-1);
        Open(Page.Fishing);
    }
    void StepFishing(float dt,bool tap,bool held)
    {
        var previous=castLine.Stage;
        if(castLine.Idle)
        {
            if(!tap)return;
            noticeTime=0;
            castLine.Cast(fight.LanternLit);
        }
        else castLine.Tick(dt,tap,held,quests);
        if(previous==castLine.Stage)return;
        if(castLine.Stage==CastStage.Caught)
        {
            chosenFish=castLine.Id;
            SaveBook();
        }
        feedback.FishingSound(castLine.Stage);
    }
    void FishInput(bool exit,bool tap)
    {
        var stage=castLine.Stage;
        if(exit || Pressed(fishBack))
        {
            if(fishBook){fishBook=false;FishingCamera();return;}
            if(stage!=CastStage.Lift){noticeTime=0;Open(Page.Play);RefreshHero();return;}
        }
        if(fishBook)
        {
            for(int i=0;i<Angling.Fish.Length;i++)if(Pressed(SpeciesCard(i)))chosenFish=i;
            if(Input.GetKeyDown(KeyCode.RightArrow))chosenFish=(chosenFish+1)%Angling.Fish.Length;
            if(Input.GetKeyDown(KeyCode.LeftArrow))chosenFish=(chosenFish+Angling.Fish.Length-1)%Angling.Fish.Length;
            if((tap || Pressed(fishEquip)) && quests.WearFish(chosenFish))
            {
                SaveBook();feedback.FishingSound(CastStage.Reel);
            }
        }
        else if(stage==CastStage.Caught && Pressed(fishQuick))
        {
            if(quests.WearFish(castLine.Id)){SaveBook();feedback.FishingSound(CastStage.Reel);}
        }
        else if(castLine.Idle && (Pressed(fishLog) || Input.GetKeyDown(KeyCode.B)))
        {
            fishBook=true;
            if(stage==CastStage.Caught)chosenFish=castLine.Id;
            else if(quests.FishCharm>0)chosenFish=quests.FishCharm-1;
        }
        else if(castLine.Idle && (Pressed(fishLight) || Input.GetKeyDown(KeyCode.L)))ToggleLantern();
        else if(castLine.Idle && (Pressed(fishSell) || Input.GetKeyDown(KeyCode.X)))
        {
            int earned=quests.SpareFish/5;
            if(quests.TradeCatch()){SaveBook();feedback.FishingSound(CastStage.Caught);Tell("엽전  +"+earned);}
            else Tell("중복 5마리마다 엽전 1개");
        }
        else StepFishing(castLine.Stage==CastStage.Waiting?Time.unscaledDeltaTime:Min(Time.unscaledDeltaTime,.12f),tap || Pressed(fishAction),OnLine(fishAction,canvas));
        FishingCamera();
    }
}
