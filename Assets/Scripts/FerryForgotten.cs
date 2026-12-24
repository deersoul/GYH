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
            new Speech("금례 할머니","이름패를 감싼 댕기 끝에 수놓은 꽃, 기억나니?","네가 하도 머리를 풀고 다녀서 내가 꿰매 준 거야."),
            new Speech(HeroName,"할머니, 이 댕기는 어디서 찾으셨어요? 제가 떠난 날 밤에 무슨 일이 있었어요?"),
            new Speech("금례 할머니","우물에 아버지 얼굴이 보인다고 날 깨우더니, 맨발로 뛰어나갔어.","마을 끝까지 뒤쫓아갔더니 이 댕기만 걸려 있더구나."),
            new Speech("금례 할머니","우물가에서 등불을 켜 보렴. 네가 그날 뭘 봤는지 기억날지도 몰라.")},
        new[]{
            new Speech("어린 소하","아버지? 거기서 뭐 하세요?","잠깐만요. 제가 두레박 내려 드릴게요!"),
            new Speech("아버지의 목소리","소하야, 손 놓아도 돼. 아버지 물에 빠진 거 아니야.","저기 버드나무 보이지? 거기서 기다려. 금방 갈게."),
            new Speech(HeroName,"맞아. 그날 맨발로 나왔었지.","발이 시려서 치맛자락으로 두 발을 꼭 감싸고 기다렸어.")},
        new[]{
            new Speech("어린 소하","왜 이제 오셨어요… 저, 아버지가 제 얼굴을 잊어버린 줄 알았어요."),
            new Speech("아버지","내가 우리 소하를 어떻게 잊어. 머리가 다 풀렸네.","자, 이리 등 돌려 봐. 아버지가 묶어 줄게."),
            new Speech(HeroName,"손이 참 따뜻했어. 이 꽃이 바깥으로 오게 하시고…","그다음에 매듭을 몇 번 묶으셨더라?"),
            new Speech("아버지","한 번은 우리 소하가 뛰어도 안 풀리게."),
            new Speech("어린 소하","또 한 번은… 제가 아버지한테 뛰어갈 때도 안 풀리게!"),
            new Speech("아버지","그걸 다 기억하네.","다 됐다. 어디, 아프진 않니?")},
        new[]{
            new Speech("어린 소하","아버지, 저 문 너머가 우리 집이에요? 그럼 같이 가요."),
            new Speech("아버지","소하야, 오늘은 네가 먼저 가야 해.","저쪽에서 네 이름을 부르면 크게 대답해. 알겠지?"),
            new Speech("어린 소하","그런데 아버지, 왜 제 이름을 지우세요?","이름이 없어지면 나중에 저를 어떻게 찾으시려고요?"),
            new Speech("아버지","여기 네 이름이 남아 있으면 집에 못 가거든.","아버지는 우리 소하 목소리만 들어도 금방 알아."),
            new Speech("어린 소하","그럼 제 댕기는 여기 걸어 둘래요.","집에 오실 때 가져오세요. 그때 또 묶어 주셔야 해요."),
            new Speech("어린 소하","아버지… 저 혼자 가면 무서운데요."),
            new Speech("아버지","그럼 문을 지나서 눈을 꼭 감고 열까지만 세어 봐.","열을 세면 우리 소하, 집에 가 있을 거야."),
            new Speech("어린 소하","열까지 세면… 아버지도 와요?"),
            new Speech("아버지","……그럼. 우리 소하가 기다리는데.","먼저 가. 아버지가 여기서 보고 있을게."),
            new Speech("어린 소하","하나, 둘, 셋…","아버지, 저 아주 천천히 셀 거예요."),
            new Speech("아버지","…미안하다, 소하야."),
            new Speech(HeroName,"그날 전 열까지 세고도 눈을 못 떴어요.","조금만 더 기다리면 아버지가 오실까 봐… 백까지 셌어요.")},
        new[]{
            new Speech(HeroName,"서율, 기억났어요. 아버지가 제 이름을 지우고 저만 문밖으로 보내셨어요."),
            new Speech("서율","그래서 네가 나간 기록이 없었구나. 잠깐만, 그날 당직 기록을 다시 볼게."),
            new Speech("서율","여기 있다. 허락 없이 저승문을 연 죄로, 아이의 아비를 유천역에 묶어 둔다…"),
            new Speech(HeroName,"저는 내내 아버지가 절 두고 떠나신 줄 알았어요.","기다리면서 미워한 날도 많았는데…"),
            new Speech("서율","소하야. 이 판결에 도장을 찍은 사람이 누군지 재판소에 가서 알아보자."),
            new Speech(HeroName,"네. 이젠 제가 아버지를 데리러 갈 차례예요.")}};
    Speech[] MemoryLines=>forgottenLines[(int)memoryScene];
    const int knotQuestion=2, leaveRibbon=4, crossGate=9;
    bool TieRibbon=>memoryScene==ForgottenStep.Willow && verse==knotQuestion;
    bool BackAtGate=>Remembering && memoryScene==ForgottenStep.Gate && verse==MemoryLines.Length-1;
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
        if(TieRibbon && knots!=2)
        {
            if(knots==1){looseKnot=true;pageTime=0;Follow();}
            return;
        }
        if(verse+1<MemoryLines.Length)
        {
            looseKnot=false;
            verse++;pageTime=0;Follow();return;
        }
        var before=quests.ForgottenStage;
        bool changed=quests.AdvanceForgotten(fight,memoryScene,memoryScene==ForgottenStep.Willow?2:0);
        Open(Page.Play);
        if(!changed)return;
        SaveQuest(before,quests.ForgottenStage);
        if(quests.Forgotten==ForgottenStep.Complete){Tell(forgottenReward);return;}
        V d=quests.ForgottenTarget-motor.Position;
        motor.Yaw=motor.Facing=Mathf.Atan2(d.x,d.z);
        RefreshHero();Tell(ForgottenGoal());
    }
    static readonly string forgottenReward="경험치 +"+FerryQuests.ForgottenXp+"   ·   체력 물약 "+FerryQuests.ForgottenPotions+"개   ·   엽전 "+FerryQuests.ForgottenCoins+"개";
    // Recall the same brush strokes the player saw on the page at the pier.
    void ErasingSoha(StoryCanvas s)
    {
        float erase=Ease(.58f,2.45f,pageTime);
        s.Box(new Rect(-1600,-900,4500,2600),new Color(.025f,.014f,.01f,.63f));
        s.Round(new Rect(541,106,198,322),5,new Color(.13f,.064f,.022f,.95f));
        s.Round(new Rect(546,109,188,314),3,new Color(1,.9f,.68f),new Color(.73f,.49f,.29f));
        Color rule=new Color(.46f,.183f,.073f,.62f);
        for(int side=-1;side<=1;side+=2)
        {
            s.Box(new Rect(640+side*73,121,1,286),rule);
            s.Box(new Rect(561,264+143*side,158,1),rule);
        }
        s.Text(640,146,19,"죽은 자의 명부",new Color(.27f,.12f,.06f),true,true);
        BrushName(s,1.37f*(1-erase),640,178,1.21f,true);
        s.StartBrush();
        for(int i=0;i<68;i++)
        {
            float life=erase*1.52f-i*.012f;
            if(life<=0 || life>=.66f) continue;
            Vector2 p=new Vector2(640+Mathf.Sin(i*32f)*26+life*195,377-i*2.61f-89*life+Mathf.Sin(i*34+life*7)*11);
            Vector2 x=Vector2.right*1.4f,y=Vector2.up*(2+Mathf.Sin(i));
            s.Dab(p-x,p+y,p+x,p-y,new Color(1,.76f,.26f,.84f*Mathf.Sin(life*4.76f)));
        }
        s.EndBrush();
    }
    void DrawForgotten(StoryCanvas s)
    {
        var line=MemoryLines[verse];
        bool last=verse==MemoryLines.Length-1;
        if(BackAtGate)
        {
            s.Round(new Rect(477,22,326,43),15,inkBlue);
            s.Text(640,44,20,"현재  ·  이름 없는 마을",amber,true,true);
        }
        else if(quests.AtRecollection)
        {
            if(memoryScene==ForgottenStep.Gate && verse==2)ErasingSoha(s);
            if(memoryScene==ForgottenStep.Gate && verse==crossGate)
                s.Box(new Rect(0,0,1280,720),new Color(1,.83f,.52f,.42f*Ease(1.85f,2.66f,pageTime)));
            MemoryHeading(s,memoryScene==ForgottenStep.Well?"우물가":memoryScene==ForgottenStep.Willow?"버드나무 아래":"돌아가는 문");
        }
        else
        {
            s.Round(new Rect(395,20,490,50),12,inkBlue);
            s.Text(640,45,22,"제3장   ·   잊혀진 아이     "+(verse+1)+" / "+MemoryLines.Length,amber,true,true);
        }
        s.Round(new Rect(87,438,1106,230),22,inkBlue);
        if(quests.AtRecollection)
        {
            s.Box(new Rect(117,438,1046,1),new Color(.98f,.74f,.42f,.52f));
            int index=memoryScene==ForgottenStep.Well?1:memoryScene==ForgottenStep.Willow?2:3;
            s.Text(1018,475,18,"기억  "+index+" / 3",amber,true);
        }
        s.Text(126,474,23,line.who,amber,false,true);
        s.Text(126,514,23,line.a,paper);
        s.Text(126,550,23,looseKnot?"아, 한 번만 묶으면 뛰다가 이렇게 풀렸지.":line.b,looseKnot?jade:paper);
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
