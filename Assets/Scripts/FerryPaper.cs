using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    PaperPoint paperTarget;
    bool PaperTalk {get {return page==Page.Paper || page==Page.PaperReward;}}
    string PaperGoal()
    {
        if(quests.Paper==PaperStep.Complete)return "완료";
        if(!quests.Across)return "배를 타고 버들마을로 건너가기";
        if(quests.Paper>=PaperStep.Crossing && quests.Paper<PaperStep.Report && !OldPier.BeyondBank(motor.Position))
            return fight.LanternLit?"선착장 서쪽 물길로 돌아가기":"선착장 서쪽에서 등불 켜기";
        switch(quests.Paper)
        {
            case PaperStep.Offer:return "다래 옆에 있는 산이와 대화";
            case PaperStep.Launch:return fight.LanternLit?"선착장 서쪽에 종이배 띄우기":"선착장 서쪽에서 등불 켜기";
            case PaperStep.Tag:return "말뚝에 걸린 이름패 찾기";
            case PaperStep.Farewell:return "별이에게 이름패 돌려주기";
            case PaperStep.Report:return "버들마을 산이에게 소식 전하기";
            default:return OldPier.OnDeck(motor.Position)?"종이배에 답장을 쓴 아이와 대화":"푸른 물길을 따라 옛 나루터로";
        }
    }
    string PaperSpeaker
    {
        get
        {
            if(paperTarget==PaperPoint.San)return "버들마을    /    산이";
            if(paperTarget==PaperPoint.Boat)return "강가    /    윤소하";
            if(paperTarget==PaperPoint.Post)return "옛 나루터    /    윤소하";
            return "옛 나루터    /    "+(quests.Paper==PaperStep.Crossing?"낯선 아이":"별이");
        }
    }
    void VisitPaper()
    {
        paperTarget=quests.PaperNear(fight);
        if(paperTarget!=PaperPoint.San && !fight.LanternLit){ToggleLantern();RefreshHero();return;}
        Open(Page.Paper);
    }
    void ConfirmPaper()
    {
        var before=quests.PaperStage;
        if(page==Page.PaperReward || paperTarget!=quests.PaperNear(fight) || !quests.AdvancePaper(fight))
        {Open(Page.Play);return;}
        SaveQuest(before,quests.PaperStage);
        Open(quests.Paper==PaperStep.Complete?Page.PaperReward:Page.Play);
        if(quests.Paper==PaperStep.Launch || quests.Paper==PaperStep.Crossing)motor.Yaw=motor.Facing=Mathf.PI;
        if(quests.Paper==PaperStep.Report)motor.Yaw=motor.Facing=0;
        if(quests.Paper==PaperStep.Tag || quests.Paper==PaperStep.Farewell)
        {
            V d=(quests.Paper==PaperStep.Tag?OldPier.Tag:OldPier.Child)-motor.Position;
            motor.Yaw=motor.Facing=Mathf.Atan2(d.x,d.z);
        }
        RefreshHero();
        Tell(quests.Paper==PaperStep.Report?"별이가 남긴 답장을 산이에게 전하자.":PaperGoal());
    }
    void PaperBriefing(StoryCanvas s,out string a,out string b,out string c,out string action)
    {
        if(paperTarget==PaperPoint.San)
        {
            if(quests.Paper==PaperStep.Offer)
            {
                a="엄마한테 띄운 종이배가 돌아왔어요.";
                b="근데 여기 좀 봐요. 누가 답장을 썼어요.";
                c="누가 보냈는지 알아봐 줄래요?";
                action="의뢰 수락";
            }
            else if(quests.Paper==PaperStep.Report)
            {
                a="별이가 보낸 거였어요? 뭐라고 썼어요?";
                b="“꼬마 사공아, 고마워. 나 이제 집에 가.”";
                c="누나! 우리 배가 진짜 사람을 태웠어!";
                action="보상 받기";
            }
            else if(quests.Paper==PaperStep.Complete)
            {
                bool back=quests.Send>=SendStep.Seal;
                a=back?"엄마가 내 배를 가져갔어요.":"엄마한테 보낸 배만 자꾸 돌아와요.";
                b=back?"이젠 누나랑 이모한테도 접어 줄 거예요.":"누나랑 여기서 기다릴게요.";
                c=back?"같이 가 주셔서 고마워요.":SendGoal();
                action="대화 끝내기";
            }
            else
            {
                a="배는 선착장 서쪽 물가에서 주웠어요.";
                b="어두우니까 등불을 꼭 켜고 가세요.";
                c=PaperGoal();
                action="대화 끝내기";
            }
            s.Text(626,469,19,(quests.Paper==PaperStep.Complete?"보상 수령 완료    ·    ":"")+"경험치 "+
                FerryQuests.PaperXp+"    ·    체력 물약 "+FerryQuests.PaperPotions+"개",jade);
        }
        else if(paperTarget==PaperPoint.Boat)
        {
            a="“나도 집에 가고 싶어. 나도 데리러 와 줄래?”";
            b="등불을 비추니까 글씨가 더 선명해졌어.";
            c="배를 다시 띄워 보면 어디서 왔는지 알 수 있겠지?";
            action="종이배 띄우기";
        }
        else if(paperTarget==PaperPoint.Post)
        {
            a="말뚝에 꽃무늬 나무패가 걸려 있어.";
            b="뒷면에 ‘별이’라고 적혀 있네.";
            c="다행이다. 끈만 다시 묶어 주면 되겠어.";
            action="이름패 챙기기";
        }
        else if(quests.Paper==PaperStep.Crossing)
        {
            a="제가 답장 썼어요. 제 이름은 별이예요.";
            b="배를 타려면 엄마가 주신 이름패가 필요한데…";
            c="저쪽 말뚝 근처에서 놓쳤어요. 꽃이 그려진 패예요.";
            action="이름패 찾아주기";
        }
        else
        {
            a="맞아요! 엄마가 그려 준 꽃이에요.";
            b="이제 저도 저 배를 탈 수 있겠어요.";
            c="꼬마 사공한테 이 답장 좀 전해 주세요.";
            action="이름패를 건네고 답장 받기";
        }
    }
    void PaperMarkers(StoryCanvas s)
    {
        Card(s,20,"메인",FerryQuests.PaperTitle,quests.PaperStage,PaperGoal(),amber);
        var step=quests.Paper;
        var near=quests.PaperNear(fight);
        bool here=OldPier.BeyondBank(motor.Position);
        if(step==PaperStep.Offer || step==PaperStep.Report)
            ResidentMark(s,OldPier.San,"산이",step==PaperStep.Offer?"!":"?");
        else if(step==PaperStep.Launch || (step<PaperStep.Report && !here))
            Mark(s,OldPier.Launch,.94f,step==PaperStep.Launch?"종이배":"물길 입구",jade);
        else if(step==PaperStep.Tag)Mark(s,OldPier.Tag,2,"이름패",amber);
        else if(step==PaperStep.Crossing || step==PaperStep.Farewell)
            Mark(s,OldPier.Child,1.79f,step==PaperStep.Crossing?"옛 나루터":"별이",jade);
        if(near==PaperPoint.None)
        {
            if(quests.EchoNear(fight)==EchoPoint.Darae)
                Button(s,interact,(Application.isMobilePlatform?"":"F    ")+"다래와 대화",amber);
            return;
        }
        string verb=near==PaperPoint.San?"산이와 대화":!fight.LanternLit?"등불 켜기":
            near==PaperPoint.Boat?"종이배 살펴보기":near==PaperPoint.Post?"이름패 조사하기":"아이와 대화";
        Button(s,interact,(Application.isMobilePlatform?"":"F    ")+verb,amber);
    }
}
