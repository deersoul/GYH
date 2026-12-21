using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    bool FareTalk=>page==Page.Fare;
    bool AtMujin=>quests.NearMujin(fight);
    string FareCount=>quests.Myeongjeon+" / "+FerryQuests.FareCost;
    static readonly Speech[] fareOffer={
        new Speech("뱃사공 무진","허허, 별일이 다 있군. 산 사람이 제 발로 여기까지 오다니.","나는 이 강에서 배를 모는 무진이라네."),
        new Speech(HeroName,"아버지 손목에 묶인 사슬을 풀려면 이 강을 건너야 해요.","저도 배를 탈 수 있을까요?"),
        new Speech("무진","탈 수야 있지. 근데 그 엽전은 도로 넣게. 여기선 명전으로 뱃삯을 받아.","강을 건너려면 다섯 개가 필요해."),
        new Speech(HeroName,"명전이요? 어디서 구할 수 있나요?"),
        new Speech("무진","강가에 떠도는 망자들이 보이나? 목에 걸고 있는 게 바로 명전일세.","길을 잃고 강가를 맴돌다 이젠 산 사람까지 물로 끌고 들어가."),
        new Speech("무진","자네 부적으로 망자들을 풀어 주게. 한 사람씩 떠날 때마다 명전 하나가 남을 거야.","다섯 개를 모아 오면 그걸로 자네 뱃삯을 받겠네.")};
    static readonly Speech[] fareReminder={
        new Speech("무진","강가를 따라 양쪽을 살펴보게. 가까이 가면 놈들이 달려들 거야.","여럿이 한꺼번에 덤비면 배 쪽으로 물러나게.")};
    static readonly Speech[] farePayment={
        new Speech(HeroName,"강가를 다 돌아봤어요. 마지막 한 분도 떠나셨어요.","여기, 명전 다섯 개예요."),
        new Speech("무진","고생했네. 이제 다들 편히 갈 수 있겠어.","그럼 이 다섯 개를 뱃삯으로 받겠네.")};
    static readonly Speech[] farePaid={
        new Speech("무진","뱃삯은 잘 받았네. 그런데 그 등불… 열두 해 전에도 본 적이 있어."),
        new Speech(HeroName,"그때 손목에 사슬이 묶인 분이 이 배에 타셨나요?"),
        new Speech("무진","그래. 배에서 내리면서 내게 한 가지 부탁을 했지.","언젠가 딸이 이 등불을 들고 오면 꼭 이 말을 전해 달라고."),
        new Speech("무진","소하야, 강을 건널 때 아비 목소리가 들려도 절대 돌아보지 마라.")};
    Speech[] FareLines=>quests.Fare==QuestStage.Available?fareOffer:quests.Fare==QuestStage.Accepted?
        fareReminder:quests.Fare==QuestStage.Ready?farePayment:farePaid;

    string FareGoal()
    {
        if(quests.Fare==QuestStage.Complete)return "무진에게 뱃삯을 냈어요";
        if(quests.Across)return OldPier.BeyondBank(motor.Position)?"물길을 따라 버들마을로":"배 타고 주막으로 돌아가기";
        if(!motor.Vale)return "솔재 숲 끝에서 안개골로 이동";
        if(motor.Road)return "북쪽 숲길 입구에서 안개골로";
        if(!motor.Temple)return fight.LanternLit?"안개골 북서쪽 폐사찰로 이동":"등불 켜고 폐사찰로 이동";
        if(quests.Fare==QuestStage.Accepted)return "떠도는 망자 처치  ·  명전 "+FareCount;
        return quests.Fare==QuestStage.Ready?"무진에게 뱃삯 내기  "+FareCount:"저승문 너머 무진과 대화";
    }
    void DrawFareField(StoryCanvas s)
    {
        if(quests.NightOpen){DrawNightPier(s);return;}
        if(motor.Position.z> -274 && quests.Fare!=QuestStage.Complete)
            Mark(s,Ruins.Door,2.1f,"저승문",amber);
        else if(quests.Fare==QuestStage.Accepted && !AtMujin)
        {
            int id=Hollow.Nearest(SpiritShore.Haunts,motor.Position,quests.FareSlain);
            if(id>=0)Mark(s,fight.Mobs[id].Position,3.06f,"떠도는 망자",jade);
        }
        else if(quests.Fare==QuestStage.Complete && !AtMujin)
            Mark(s,Ruins.Exit,1.8f,"안개골",jade);
        else Mark(s,SpiritShore.Mujin,2.62f,quests.Fare==QuestStage.Available?"무진  !":quests.Fare==QuestStage.Ready?"무진  ?":"무진",amber);
        if(AtMujin)Button(s,interact,(Application.isMobilePlatform?"":"F   ")+"무진과 대화",amber);
    }
    void FaceNextSpirit()
    {
        int id=Hollow.Nearest(SpiritShore.Haunts,motor.Position,quests.FareSlain);
        V d=(id<0?SpiritShore.Mujin:SpiritShore.Haunts[id])-motor.Position;
        motor.Yaw=motor.Facing=Mathf.Atan2(d.x,d.z);
    }
    void ConfirmFare()
    {
        if(!FareTalk)return;
        if(++verse<FareLines.Length){pageTime=0;return;}
        verse=0;
        QuestStage before=quests.Fare;
        if(before==QuestStage.Ready && quests.PayFare(fight))
        {
            SaveQuest(before,quests.Fare);
            pageTime=0;return;
        }
        if(before==QuestStage.Available && quests.AcceptFare(fight))
        {
            SaveQuest(before,quests.Fare);
            Tell("강가 양쪽에서 명전을 모으세요.");
        }
        if(quests.Fare==QuestStage.Accepted)FaceNextSpirit();
        Open(Page.Play);RefreshHero();
    }
    void FareInput(bool esc,bool advance)
    {
        if(esc || Pressed(sendClose)){Open(Page.Play);RefreshHero();}
        else if(advance || Input.GetKeyDown(KeyCode.Space) || Pressed(sendNext))ConfirmFare();
        else {SyncTemple();MujinCamera();}
    }
    void DrawFare(StoryCanvas s)
    {
        bool done=quests.Fare==QuestStage.Complete,ready=quests.Fare==QuestStage.Ready;
        var line=FareLines[verse];
        s.Round(new Rect(395,20,490,50),12,inkBlue);
        s.Text(640,45,22,"제3장   ·   "+FerryQuests.FareTitle+(done?"   ·   의뢰 완료":"    "+(verse+1)+" / "+FareLines.Length),amber,true,true);
        s.Round(new Rect(87,438,1106,230),22,inkBlue);
        s.Text(126,474,23,line.who,amber,false,true);
        s.Text(126,514,23,line.a,paper);
        s.Text(126,550,23,line.b,paper);
        string reward="경험치 "+FerryQuests.FareXp+"   ·   체력 물약 "+FerryQuests.FarePotions+"개";
        s.Text(295,615,18,done?"지불 완료   ·   "+reward:quests.Fare==QuestStage.Available?"보상   "+reward:
            "보유 명전   "+FareCount+(ready?"     ·     뱃삯  5개":"     ·     망자 한 명당 1개"),jade);
        string action=verse+1<FareLines.Length?"다음":ready?"뱃삯 내기  ·  명전 5개":
            quests.Fare==QuestStage.Available?"의뢰 수락":done?"대화 끝내기":"사냥 계속하기";
        Button(s,sendClose,(Application.isMobilePlatform?"":"Esc   ")+"닫기",paper);
        Button(s,sendNext,(Application.isMobilePlatform?"":"F   ")+action,amber);
    }
}
