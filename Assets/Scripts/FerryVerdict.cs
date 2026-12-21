using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    bool ReadingVerdict=>page==Page.Verdict;
    bool AtVerdict=>quests.NearVerdict(fight);
    static readonly Speech[] verdictOffer={
        new Speech("서율","저기, 마을 끝에 붉은 문 보이지? 저 문을 지나면 재판소야.","네 아버지가 거기서 판결을 받았어. 기록고에 판결문이 남아 있을 거야."),
        new Speech(HeroName,"그럼 아버지를 묶어 둔 사슬도 거기서 풀 수 있는 거죠?"),
        new Speech("서율","그래. 먼저 판결문부터 찾아보자. 언제 풀어 주기로 했는지 알아야 하니까.","기록고는 봉인이 걸려 있어. 내가 앞장설 테니 등불을 챙겨.")};
    static readonly Speech[] verdictDuel={
        new Speech("형벌지기","유천역의 죄수라… 그자를 찾아온 건 네가 처음이구나."),
        new Speech(HeroName,"열두 해나 지났어요. 아버지는 언제까지 거기 계셔야 하죠?"),
        new Speech("형벌지기","나도 열두 해를 기다렸다. 석방하라는 명이 오기를.","하지만 명이 없는 한, 이 사슬은 내줄 수 없다.")};
    const int TurnSheet=6;
    static readonly Speech[] verdictLetter={
        new Speech(HeroName,"여기 있어요. 유천역… 아버지 판결문이에요.","아래쪽에 뭔가 더 쓰여 있는 것 같은데, 잘 안 보여요."),
        new Speech("서율","등불을 조금만 더 가까이 대 봐. 그래, 거기. 석방 조건이라고 적혀 있어."),
        new Speech(HeroName,"…잠깐만요. 그럼 제가 집에 돌아간 날, 아버지도 풀려나셨어야 하는 거잖아요."),
        new Speech("서율","그래. 그런데 네가 이승에 도착했다는 기록이 없어."),
        new Speech(HeroName,"제가 이렇게 살아 있는데요?"),
        new Speech("서율","네 아버지가 널 살리려고 명부에서 이름을 지웠잖아.","그러니 네가 돌아갔다는 기록도 남지 않은 거야. …잠깐, 뒷장에 글씨가 있어."),
        new Speech(HeroName,"이 글씨… 아버지 글씨예요."),
        new Speech(HeroName,"…아버지. 저 그날 집에 잘 도착했어요.","밥도 잘 먹고… 이렇게 잘 컸는데…"),
        new Speech("서율","소하야. 아직 방법이 있어. 그날 네가 이승으로 돌아오는 걸 직접 본 사람을 찾으면 돼."),
        new Speech(HeroName,"그날 밤, 나한테 따뜻한 밥을 차려 준 사람…","주모님이야. 나루터로 돌아가야겠어요.")};
    Speech[] VerdictLines=>quests.Verdict==VerdictStep.Offer?verdictOffer:
        quests.Verdict==VerdictStep.Challenge?verdictDuel:verdictLetter;
    string VerdictGoal()
    {
        if(quests.Verdict==VerdictStep.Complete)return "판결문 확인 완료";
        if(!motor.Beyond)return !motor.Vale?"안개골로 돌아가기":!motor.Temple?"폐사찰로 이동":"무진의 배로 저승 나루 가기";
        if(quests.Verdict==VerdictStep.Offer)return "이름 없는 마을에서 서율과 대화";
        if(!motor.TribunalHall)return "마을 끝의 재판소로 이동";
        switch(quests.Verdict)
        {
            case VerdictStep.Archive:return "등불로 기록고 봉인 찾기";
            case VerdictStep.Jailers:return "옥졸귀 처치   "+(5-fight.Alive)+" / 5";
            case VerdictStep.Challenge:return "형벌지기 처치";
            default:return "등불로 아버지의 판결문 확인";
        }
    }
    void EnterTribunal(bool duel,bool retry=false)
    {
        quests.InTribunal=true;
        fight=Encounter.TribunalFight(quests,retry?0:fight.Health,duel);
        noticeTime=0;
        Open(Page.Play);RefreshHero();SaveBook();
    }
    void LeaveTribunal(bool retry)
    {
        quests.InTribunal=false;
        EnterTemple(false,retry);
        motor.Position=Tribunal.Gate+new V(0,0,2.7f);
        motor.Yaw=motor.Facing=0;
        RefreshHero();
    }
    void FinishSentencer()
    {
        V here=motor.Position;
        bool lit=fight.LanternLit;
        EnterTribunal(false);
        motor.Position=here;
        fight.LightLantern(lit);
        FaceVerdict();
        Tell("형벌지기가 지키던 판결문이 보입니다.");
    }
    void FaceVerdict()
    {
        V d=quests.VerdictTarget(fight)-motor.Position;
        motor.Yaw=motor.Facing=Mathf.Atan2(d.x,d.z);
        RefreshHero();
    }
    void VisitVerdict()
    {
        if(quests.AtTribunalExit(fight)){LeaveTribunal(false);return;}
        if(!motor.TribunalHall && quests.Verdict!=VerdictStep.Offer){EnterTribunal(false);return;}
        if(quests.Verdict==VerdictStep.Archive || quests.Verdict==VerdictStep.Scroll)
        {
            if(!fight.LanternLit){ToggleLantern();RefreshHero();return;}
            if(quests.Verdict==VerdictStep.Archive)
            {
                V here=motor.Position;
                if(!quests.AdvanceVerdict(fight,VerdictStep.Archive))return;
                EnterTribunal(false);motor.Position=here;RefreshHero();Tell("기록고의 봉인이 풀렸어요.");return;
            }
        }
        verse=0;noticeTime=0;Open(Page.Verdict);
    }
    void VerdictInput(bool esc,bool next)
    {
        if(esc || Pressed(sendClose)){Open(Page.Play);RefreshHero();}
        else if(next || Pressed(sendNext))ConfirmVerdict();
        else {SyncTemple();VerdictCamera();}
    }
    void ConfirmVerdict()
    {
        if(!ReadingVerdict)return;
        if(verse+1<VerdictLines.Length)
        {
            verse++;pageTime=0;
            if(quests.Verdict==VerdictStep.Scroll && verse==TurnSheet && score && score.clip)
            {score.volume=.04f;score.time=0;}
            Follow();return;
        }
        if(quests.Verdict==VerdictStep.Challenge){EnterTribunal(true);return;}
        var before=quests.VerdictStage;
        bool changed=quests.AdvanceVerdict(fight,quests.Verdict);
        Open(Page.Play);
        if(!changed)return;
        SaveQuest(before,quests.VerdictStage);
        if(quests.Verdict==VerdictStep.Complete)
        {
            motor.Yaw=motor.Facing=0;RefreshHero();Tell(verdictReward);return;
        }
        FaceVerdict();Tell(VerdictGoal());
    }
    static readonly string verdictReward="경험치 +"+FerryQuests.VerdictXp+"   ·   체력 물약 "+FerryQuests.VerdictPotions+"개   ·   엽전 "+FerryQuests.VerdictCoins+"개";
    void DrawVerdictField(StoryCanvas s)
    {
        if(fight.Sentencer || fight.Pursuers>0)return;
        if(quests.AnswerOpen && quests.Answer!=AnswerStep.Complete){DrawAnswerCourt(s);return;}
        bool hall=motor.TribunalHall,exit=quests.AtTribunalExit(fight);
        var step=quests.Verdict;
        if(hall && (exit || motor.Forward.z>0 && motor.Position.z> -404 || step==VerdictStep.Complete))Mark(s,Tribunal.Exit,1.8f,"마을로",jade);
        if(!hall && step==VerdictStep.Complete && motor.Position.z> -360)return;
        string label=!hall?(step==VerdictStep.Offer?"서율  !":"저승 재판소"):
            step==VerdictStep.Archive?(fight.LanternLit?"기록고 봉인":"등불의 흔적"):
            step==VerdictStep.Jailers?"옥졸귀":step==VerdictStep.Challenge?"형벌지기":"판결문  ?";
        if(!hall || step!=VerdictStep.Complete)
            Mark(s,quests.VerdictTarget(fight),step==VerdictStep.Challenge && hall?3.65f:step==VerdictStep.Archive && hall?(fight.LanternLit?3.28f:1.48f):2.5f,label,amber);
        if(!AtVerdict)return;
        string act=exit?"마을로 돌아가기":!hall?(step==VerdictStep.Offer?"서율과 대화":"재판소 입장"):
            step==VerdictStep.Challenge?"형벌지기와 대면":!fight.LanternLit?"등불 켜기":step==VerdictStep.Archive?"봉인 풀기":"판결문 펼치기";
        Button(s,interact,(Application.isMobilePlatform?"":"F   ")+act,amber);
    }
    void VerdictCamera()
    {
        bool intro=quests.Verdict==VerdictStep.Offer,duel=quests.Verdict==VerdictStep.Challenge;
        Vector3 point=intro?seoyul.position+Vector3.up*1.43f:duel?judge.position+Vector3.up*2.386f:
            verse>=8?clerk.position+Vector3.up*1.39f:World(Tribunal.Desk)+Vector3.up*.9f;
        Vector3 offset=duel?new Vector3(-1.12f,.13f,4.34f):!intro && verse<8?new Vector3(.75f,1.55f,1.25f):new Vector3(-.52f,.17f,2.35f);
        cam.transform.position=point+offset*(1-.065f*Mathf.SmoothStep(0,1,pageTime/4));
        cam.transform.LookAt(point);cam.fieldOfView=36;
    }
    void DrawVerdict(StoryCanvas s)
    {
        bool scroll=quests.Verdict==VerdictStep.Scroll,last=verse==VerdictLines.Length-1;
        if(scroll && verse<8)DrawJudgement(s);
        else
        {
            s.Round(new Rect(428,20,424,48),11,inkBlue);
            s.Text(640,44,21,"제3장    ·    끝나지 않은 형벌     "+(verse+1)+" / "+VerdictLines.Length,amber,true,true);
        }
        var line=VerdictLines[verse];
        s.Round(new Rect(87,438,1106,230),22,inkBlue);
        s.Text(126,474,23,line.who,amber,false,true);
        s.Text(126,514,23,line.a,paper);
        s.Text(126,550,23,line.b,paper);
        string act=last?(scroll?"보상 받기":quests.Verdict==VerdictStep.Offer?"의뢰 수락":"전투 시작"):
            scroll && verse==0?"등불 비추기":scroll && verse==TurnSheet-1?"뒤집어 보기":"다음";
        if(last && scroll)s.Text(287,615,18,verdictReward,jade);
        Button(s,sendClose,(Application.isMobilePlatform?"":"Esc   ")+"닫기",paper);
        Button(s,sendNext,(Application.isMobilePlatform?"":"F   ")+act,amber);
    }
    void DrawJudgement(StoryCanvas s)
    {
        bool back=verse>=TurnSheet;
        Color dark=new Color(.21f,.116f,.085f),red=new Color(.57f,.128f,.08f),edge=new Color(.6f,.33f,.14f);
        s.Box(new Rect(-1500,-900,4280,2520),new Color(.013f,.022f,.037f,.72f));
        s.Round(new Rect(218,45,844,354),9,new Color(.99f,.895f,.7f),new Color(.83f,.674f,.436f));
        for(int i=0;i<2;i++)
        {
            float x=207+838*i;
            s.Round(new Rect(x+5,23,24,398),6,dark);
            s.Round(new Rect(x,39,34,366),5,edge,dark);
            s.Box(new Rect(x+9,40,4,364),new Color(1,.78f,.44f,.48f));
            for(int j=0;j<2;j++)s.Box(new Rect(x,53+329*j,34,9),amber);
            s.Box(new Rect(262,66+309*i,756,2),edge);
            s.Box(new Rect(262+754*i,66,2,311),edge);
        }
        for(int i=0;i<50;i++)s.Box(new Rect(265+15*i,69,1,305),new Color(.45f,.22f,.1f,.047f));
        if(back)
        {
            s.Text(640,120,21,"판결문 뒷면    ·    아버지의 글씨",red,true,true);
            s.Text(640,200,30,"아이가 무사히 도착했는지만이라도",dark,true,true);
            s.Text(640,249,30,"알려 주십시오.",dark,true,true);
            Color slow=dark;slow.a=verse==TurnSheet?Mathf.SmoothStep(0,1,(pageTime-.36f)/1.25f):1;
            s.Text(640,321,27,"그날 저녁도 먹이지 못하고 보냈습니다.",slow,true,true);
            return;
        }
        s.Text(640,112,34,"판   결   문",dark,true,true);
        s.Box(new Rect(314,153,652,1),edge);
        s.Text(311,194,22,"죄목",red,false,true);s.Text(455,194,23,"죽은 아이를 허락 없이 이승으로 돌려보낸 죄",dark,false,true);
        s.Text(311,243,22,"형벌",red,false,true);s.Text(455,243,23,"유천역에 구속한다.",dark,false,true);
        Color hidden=red;hidden.a=verse==0?.055f:verse==1?Mathf.SmoothStep(.08f,1,pageTime/1.1f):1;
        s.Text(311,299,22,"석방 조건",hidden,false,true);
        s.Text(455,299,23,"아이가 이승에 무사히 도착했다는 사실이",hidden,false,true);
        s.Text(455,336,23,"확인되는 즉시 석방한다.",hidden,false,true);
        s.Round(new Rect(898,82,68,58),4,red);
        s.Text(932,111,20,"관인",paper,true,true);
    }
}
