using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    bool NamesTalk=>page==Page.Names;
    bool AtName=>quests.NearName(fight);
    NameStep nameScene;
    int nameId;
    Speech[] nameLines;
    static readonly Speech[] meetSeoyul={
        new Speech("저승사자 서율","잠깐. 거기, 등불 든 아가씨.","배에서 내리면 다들 내게 이름을 대고 가는데, 어디 그렇게 바빠?"),
        new Speech(HeroName,"아버지를 찾고 있어요. 유천역에 계신데, 손목에 검은 사슬이 묶여 있어요.","그 사슬 끝이 여기로 이어진다고 하셨어요."),
        new Speech("서율","유천역이라면 내가 맡았던 곳인데… 잠깐, 이름이 뭐라고?"),
        new Speech(HeroName,"윤소하예요."),
        new Speech("서율","소하… 혹시 어릴 때 댕기 매듭을 꼭 두 번씩 묶었니?"),
        new Speech(HeroName,"아버지가 그렇게 묶어 주셨어요. 그걸 어떻게 아세요?"),
        new Speech("서율","기록을 찾아볼게. 그동안 이 마을 사람들 좀 도와줄래?","망각귀가 이름을 훔쳐 가서 다들 자기 집도 못 찾고 있어."),
        new Speech("서율","장독대랑 우물가, 버드나무 밑에 떨어진 이름패를 찾아 줘.","망각귀가 네 기억까지 훔치면 등불을 켜고 빛나는 조각에 다가가. 되찾을 수 있어.")};
    static readonly Speech[][] restoreWords={
        new[]{new Speech(HeroName,"길재 씨, 이 이름패가 아저씨 거예요?"),
              new Speech("길재","길재… 그래, 그게 내 이름이지! 저기 장독이 늘어선 집이 우리 집이야.","바로 앞에 두고도 몰랐네. 고마워요.")},
        new[]{new Speech(HeroName,"여기 초희라고 쓰여 있어요. 혹시 기억나요?"),
              new Speech("초희","네! 어머니가 저를 부르던 목소리까지 생각났어요.","아까부터 저 우물가에서 누가 부르는 것 같더라니…")},
        new[]{new Speech(HeroName,"할머니, 금례라는 이름이 낯익으세요?"),
              new Speech("금례 할머니","그거 내 이름이야. 어디, 얼굴 좀 보자꾸나.","가만… 너, 잠깐만 기다려 보렴. 내가 뭘 좀 가져올게.")}};
    static readonly Speech[] namesReport={
        new Speech("서율","셋 다 자기 집을 찾았어. 고맙다, 소하야.","네 아버지 손목에 사슬을 채운 곳도 알아냈어. 저 너머 재판소야."),
        new Speech(HeroName,"그런데 망각귀가 제 이름도 가져갔다고 했어요.","이름패는 세 개 다 돌려드렸는데…"),
        new Speech("금례 할머니","얘야, 잠깐만. 그놈이 사라지니까 내 눈에도 이게 보이더구나.","네가 두고 간 댕기를 펴 보니 안에 뭔가…"),
        new Speech(HeroName,"윤소하…? 제 이름이잖아요.","이렇게 삐뚤게 쓴 글씨, 꼭 어릴 때 제 글씨 같아요."),
        new Speech("금례 할머니","네가 직접 썼지. 아버지가 널 찾으러 오시면 보여 드린다고.","내가 아침마다 머리를 땋아 주면 그 안에 꼭 숨겨 뒀잖니."),
        new Speech("어린 소하","할머니, 한 번만 더 묶어 주세요!","아버지는 꼭 두 번씩 묶어 주신단 말이에요."),
        new Speech("금례 할머니","두 번, 이렇게? 자, 이제 아무리 뛰어도 안 풀릴 거야."),
        new Speech(HeroName,"이 골목… 저 우물도 기억나요.","저, 여기서 살았던 거예요?"),
        new Speech("서율","그래. 열두 해 전, 너도 이 마을에 살았어.","네가 들어온 날은 기록에 있는데 나간 날만 비어 있어."),
        new Speech(HeroName,"아버지를 찾기 전에 제가 여기서 어떻게 나갔는지부터 알아야겠어요."),
        new Speech("서율","그날 밤 너를 마지막으로 본 분이 금례 할머니야.","댕기를 가지고 가 봐. 어디서 주우셨는지 여쭤보자.")};
    bool FourthName=>NamesTalk && nameScene==NameStep.Report && verse==3;
    bool NameMemory=>NamesTalk && nameScene==NameStep.Report && (verse==5 || verse==6);
    bool GrannyHere=>NamesTalk && nameScene==NameStep.Report && verse>=2 && verse<=7;
    string NamesGoal()
    {
        if(quests.VerdictOpen)return VerdictGoal();
        if(quests.ForgottenOpen)return ForgottenGoal();
        if(quests.Names==NameStep.Complete)return "서율에게 아버지의 기록 확인";
        if(!motor.Beyond)return !motor.Vale?"안개골로 돌아가기":!motor.Temple?"폐사찰로 이동":"무진의 배로 저승 나루 가기";
        int id=quests.NextName(motor.Position);
        switch(quests.Names)
        {
            case NameStep.Search:return (fight.LanternLit?StillTown.Places[id]+" 이름패":"등불 켜고 이름패 찾기")+"  "+Hollow.Count(quests.FoundNames)+" / 3";
            case NameStep.Shade:return "마을 끝에서 망각귀 처치";
            case NameStep.Restore:return StillTown.Names[id]+"에게 돌려주기  "+Hollow.Count(quests.ReturnedNames)+" / 3";
            case NameStep.Report:return "입구의 서율에게 돌아가기";
            default:return "마을 입구에서 서율 만나기";
        }
    }
    void VisitName()
    {
        if(!AtName)return;
        nameScene=quests.Names;nameId=quests.NextName(motor.Position);
        if(nameScene==NameStep.Search)
        {
            if(!fight.LanternLit){ToggleLantern();RefreshHero();return;}
            if(!quests.AdvanceName(fight,nameScene,nameId))return;
            SaveBook();LookToName();
            Tell(StillTown.Names[nameId]+"의 이름패 획득   ·   "+(quests.Names==NameStep.Shade?"망각귀가 나타났어요!":NamesGoal()));
            return;
        }
        nameLines=nameScene==NameStep.Offer?meetSeoyul:nameScene==NameStep.Report?namesReport:restoreWords[nameId];
        verse=0;Open(Page.Names);
    }
    void LookToName()
    {
        V d=(quests.ForgottenOpen?quests.ForgottenTarget:quests.NameTarget(fight))-motor.Position;
        motor.Yaw=motor.Facing=Mathf.Atan2(d.x,d.z);
        RefreshHero();
    }
    void ConfirmName()
    {
        if(!NamesTalk)return;
        if(FourthName && pageTime<1.75f){pageTime=1.75f;Follow();return;}
        if(verse+1<nameLines.Length){verse++;pageTime=0;Follow();return;}
        var before=quests.NamesStage;
        bool changed=quests.AdvanceName(fight,nameScene,nameId);
        Open(Page.Play);
        if(!changed)return;
        SaveQuest(before,quests.NamesStage);
        if(quests.Names==NameStep.Complete)
        {
            LookToName();Tell(namesReward);
            return;
        }
        LookToName();Tell(NamesGoal());
    }
    static readonly string namesReward="경험치 +"+FerryQuests.NamesXp+"   ·   체력 물약 "+FerryQuests.NamesPotions+"개   ·   엽전 "+FerryQuests.NamesCoins+"개";
    void DrawNames(StoryCanvas s)
    {
        if(FourthName && pageTime<1.26f)return;
        var line=nameLines[verse];
        s.Round(new Rect(395,20,490,50),12,inkBlue);
        s.Text(640,45,22,NameMemory?"회상   ·   열두 해 전":FourthName?"네 번째 이름패":"제3장   ·   이름 없는 마을     "+(verse+1)+" / "+nameLines.Length,amber,true,true);
        s.Round(new Rect(87,438,1106,230),22,inkBlue);
        s.Text(126,474,23,line.who,amber,false,true);
        s.Text(126,514,23,line.a,paper);
        s.Text(126,550,23,line.b,paper);
        if(nameScene==NameStep.Offer || verse==nameLines.Length-1 && nameScene==NameStep.Report)s.Text(287,615,18,namesReward,jade);
        string act=nameScene==NameStep.Offer?"의뢰 수락":nameScene==NameStep.Report?"보상 받기":"이름패 건네기";
        Button(s,sendClose,(Application.isMobilePlatform?"":"Esc   ")+"닫기",paper);
        Button(s,sendNext,(Application.isMobilePlatform?"":"F   ")+(verse==nameLines.Length-1?act:"다음"),amber);
    }
    void DrawNamesField(StoryCanvas s)
    {
        if(!motor.TribunalHall && (AtNight || quests.Forgotten==ForgottenStep.Complete || motor.Position.z> -330))
            Mark(s,NightRiver.Pier,1.9f,quests.WitnessOpen && quests.Witness==QuestStage.Available?"무진  ·  주막행":"황천 나루행",jade);
        if(AtNight)Button(s,interact,(Application.isMobilePlatform?"":"F   ")+"배 타기",amber);
        if(quests.VerdictOpen){DrawVerdictField(s);return;}
        if(quests.ForgottenOpen){DrawForgottenField(s);return;}
        if(quests.Names==NameStep.Complete)return;
        NameStep step=quests.Names;
        int id=quests.NextName(motor.Position);
        bool search=step==NameStep.Search;
        V target=quests.NameTarget(fight);
        string label=search?(fight.Reveals(target)?"이름패":StillTown.Places[id]):step==NameStep.Restore?StillTown.Names[id]:
            step==NameStep.Shade?"망각귀":step==NameStep.Report?"서율  ?":"서율  !";
        if(fight.Pursuers==0)Mark(s,target,search?1.65f:step==NameStep.Shade?3.82f:2.53f,label,amber);
        if(AtName)Button(s,interact,(Application.isMobilePlatform?"":"F   ")+(search?(fight.LanternLit?"이름패 줍기":"등불 켜기"):
            step==NameStep.Restore?"이름 돌려주기":"서율과 대화"),amber);
    }
}
