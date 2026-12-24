using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    bool Remembering=>page==Page.Forgotten;
    bool AtMemory=>quests.NearForgotten(fight);
    ForgottenStep memoryScene;
    bool looseKnot;
    static readonly Rect tieOnce=new Rect(569,583,275,63);
    static readonly Speech[][] forgottenLines={
        new[]{
            new Speech("금례 할머니","그 댕기 끝에 수놓은 꽃, 기억나니?","네가 하도 머리를 풀고 다녀서 내가 꿰매 준 거야."),
            new Speech(HeroName,"어쩐지 손에 익더라니… 할머니, 제가 떠난 날 밤에 무슨 일이 있었어요?"),
            new Speech("금례 할머니","우물에 아버지 얼굴이 보인다고 날 깨우더니, 맨발로 뛰어나갔어.","마을 끝까지 뒤쫓아갔더니 이 댕기만 걸려 있더구나."),
            new Speech("금례 할머니","우물가에서 등불을 켜 보렴. 네가 그날 뭘 봤는지 기억날지도 몰라.")},
        new[]{
            new Speech("어린 소하","아버지! 저 여기 있어요!","…어? 물에 비친 건데, 어떻게 제 이름을 부르세요?"),
            new Speech("아버지의 목소리","소하야, 저기 버드나무 보이지? 거기서 기다려. 아버지가 금방 갈게."),
            new Speech(HeroName,"맞아. 저 나무 밑에서 한참을 기다렸어.","발이 시려서 두 발을 치맛자락으로 꼭 감싸고…")},
        new[]{
            new Speech("어린 소하","왜 이제 오셨어요… 저, 아버지가 제 얼굴을 잊어버린 줄 알았어요."),
            new Speech("아버지","내가 우리 소하를 어떻게 잊어. 자, 이리 등 돌려 봐. 머리 묶어 줄게."),
            new Speech(HeroName,"아버지는 늘 마지막에 이렇게 하셨지. 매듭을 몇 번 묶으셨더라?")},
        new[]{
            new Speech("어린 소하","아버지, 저 문 너머가 우리 집이에요? 그럼 같이 가요."),
            new Speech("아버지","소하야, 오늘은 네가 먼저 가야 해. 저쪽에서 네 이름을 부르면 크게 대답해."),
            new Speech("어린 소하","그런데 왜 제 이름을 지우세요? 나중에 저를 어떻게 찾으시려고요?"),
            new Speech("아버지","여기 네 이름이 남아 있으면 집에 못 가거든.","걱정 마. 아버지는 우리 소하 목소리만 들어도 금방 알아."),
            new Speech("어린 소하","그럼 제 댕기는 여기 걸어 둘래요. 아버지가 집에 오실 때 가져오세요.","그때 또 묶어 주셔야 해요. 약속이에요."),
            new Speech(HeroName,"…그래서 댕기를 두고 왔구나. 아버지는 문 앞에 혼자 남으셨고.","기억났어요, 아버지. 그날 저를 집으로 보내 주신 거였어요.")},
        new[]{
            new Speech(HeroName,"서율, 기억났어요. 아버지가 제 이름을 지우고 저만 문밖으로 보내셨어요."),
            new Speech("서율","그래서 네가 나간 기록이 없었구나. 잠깐만, 그날 당직 기록을 다시 볼게."),
            new Speech("서율","여기 있다. 한 아이를 이승으로 돌려보낸 죄로, 그 아비를 유천역에 묶어 둔다…"),
            new Speech(HeroName,"저는 내내 아버지가 절 두고 떠나신 줄 알았어요.","기다리면서 미워한 날도 많았는데…"),
            new Speech("서율","소하야. 이 판결에 도장을 찍은 사람이 누군지 재판소에 가서 알아보자."),
            new Speech(HeroName,"네. 이젠 제가 아버지를 데리러 갈 차례예요.")}};
    Speech[] MemoryLines=>forgottenLines[(int)memoryScene];
    bool TieRibbon=>memoryScene==ForgottenStep.Willow && verse==MemoryLines.Length-1;
    string ForgottenGoal()
    {
        if(quests.Forgotten==ForgottenStep.Complete)return "소하의 기억을 되찾음";
        if(!motor.Beyond)return !motor.Vale?"안개골로 돌아가기":!motor.Temple?"폐사찰로 이동":"무진의 배로 저승 나루 가기";
        string light=fight.LanternLit?"":"등불 켜고 ";
        switch(quests.Forgotten)
        {
            case ForgottenStep.Well:return light+"우물가 조사  0 / 3";
            case ForgottenStep.Willow:return light+"버드나무 조사  1 / 3";
            case ForgottenStep.Gate:return light+"마을 끝 조사  2 / 3";
            case ForgottenStep.Report:return "서율에게 기억 이야기하기";
            default:return "금례 할머니와 대화하기";
        }
    }
    void VisitMemory()
    {
        if(!AtMemory)return;
        if(quests.AtRecollection && !fight.LanternLit){ToggleLantern();RefreshHero();return;}
        memoryScene=quests.Forgotten;looseKnot=false;verse=0;
        Open(Page.Forgotten);
    }
    void ConfirmMemory(int knots=0)
    {
        if(!Remembering)return;
        if(verse+1<MemoryLines.Length){verse++;pageTime=0;Follow();return;}
        if(TieRibbon && knots!=2){looseKnot=knots==1;return;}
        var before=quests.ForgottenStage;
        bool changed=quests.AdvanceForgotten(fight,memoryScene,knots);
        Open(Page.Play);
        if(!changed)return;
        SaveQuest(before,quests.ForgottenStage);
        if(quests.Forgotten==ForgottenStep.Complete){Tell(forgottenReward);return;}
        V d=quests.ForgottenTarget-motor.Position;
        motor.Yaw=motor.Facing=Mathf.Atan2(d.x,d.z);
        RefreshHero();Tell(ForgottenGoal());
    }
    static readonly string forgottenReward="경험치 +"+FerryQuests.ForgottenXp+"   ·   체력 물약 "+FerryQuests.ForgottenPotions+"개   ·   엽전 "+FerryQuests.ForgottenCoins+"개";
    void DrawForgotten(StoryCanvas s)
    {
        var line=MemoryLines[verse];
        bool last=verse==MemoryLines.Length-1;
        if(quests.AtRecollection)MemoryHeading(s,"이름 없는 마을");
        else
        {
            s.Round(new Rect(395,20,490,50),12,inkBlue);
            s.Text(640,45,22,"제3장   ·   잊혀진 아이     "+(verse+1)+" / "+MemoryLines.Length,amber,true,true);
        }
        s.Round(new Rect(87,438,1106,230),22,inkBlue);
        s.Text(126,474,23,line.who,amber,false,true);
        s.Text(126,514,23,line.a,paper);
        s.Text(126,550,23,looseKnot?"한 번으론 금방 풀렸어. 그래서 꼭 한 번 더 묶어 주셨지.":line.b,looseKnot?jade:paper);
        Button(s,sendClose,(Application.isMobilePlatform?"":"Esc   ")+"닫기",paper);
        if(TieRibbon)
        {
            Button(s,tieOnce,(Application.isMobilePlatform?"":"1   ")+"한 번 묶기",amber);
            Button(s,sendNext,(Application.isMobilePlatform?"":"2   ")+"두 번 묶기",amber);
            return;
        }
        if(last && !quests.AtRecollection)s.Text(287,615,18,forgottenReward,jade);
        string act=memoryScene==ForgottenStep.Offer?"의뢰 수락":memoryScene==ForgottenStep.Report?"보상 받기":"기억 되찾기";
        Button(s,sendNext,(Application.isMobilePlatform?"":"F   ")+(last?act:"다음"),amber);
    }
    void DrawForgottenField(StoryCanvas s)
    {
        if(quests.Forgotten==ForgottenStep.Complete)return;
        bool past=quests.AtRecollection;
        string label=quests.Forgotten==ForgottenStep.Offer?"금례  !":quests.Forgotten==ForgottenStep.Report?"서율  ?":
            quests.Forgotten==ForgottenStep.Well?"우물가":quests.Forgotten==ForgottenStep.Willow?"버드나무":"마을 끝";
        Mark(s,quests.ForgottenTarget,past?1.85f:2.53f,label,amber);
        if(AtMemory)Button(s,interact,(Application.isMobilePlatform?"":"F   ")+(past?(fight.LanternLit?"댕기 비추기":"등불 켜기"):"대화하기"),amber);
    }
}
