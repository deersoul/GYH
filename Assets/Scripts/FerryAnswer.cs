using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    bool AnswerTalk=>page==Page.Answer;
    bool AnswerFamily=>AnswerTalk && motor.Road;
    bool AtAnswer=>quests.AtAnswer(fight);
    bool AnswerBoat=>village && quests.CanBoardAtInn(fight);
    bool carryingWrit;
    AnswerStep answerScene;
    const int WaitingChild=5,DinnerReply=6,KnotVerse=10,RollVerse=3;
    bool AnswerFlashback=>AnswerFamily && answerScene==AnswerStep.Father && verse==WaitingChild;
    static readonly Speech[] answerOffer={
        new Speech("서율","소하야! 어떻게 됐어? 그날 널 본 사람은 찾았어?"),
        new Speech(HeroName,"주모님이 저를 업고 주막까지 데려가셨대요.","여기, 그날 장부랑 주모님이 써 주신 증언서예요."),
        new Speech("서율","죽 두 그릇… 윤소하, 일곱 살. 날짜도 맞네.","직접 보신 분의 손도장까지 찍혀 있으니 이거면 돼."),
        new Speech(HeroName,"그럼 이제 아버지를 풀어 드릴 수 있는 거죠?"),
        new Speech("서율","그래. 많이 기다리셨겠다. 너도, 네 아버지도.","재판소로 가자. 판결대에 증언서를 올리면 돼.")};
    static readonly Speech[] answerSubmit={
        new Speech(HeroName,"여기 두면 되나요? 주모님이 적어 주신 제 이름이 빛나요."),
        new Speech("서율","날짜가 맞아. 네가 유천역에 갇혔다던 바로 그날 밤, 넌 주막에 있었어.","봐. 네 귀환 기록이 되살아나고 있어."),
        new Speech("서율","잠깐, 바닥 좀 봐. 저 사슬 세 가닥이 유천역까지 이어져 있어.","등불로 하나씩 풀자. 봉인이 풀릴 때마다 옥졸귀가 깨어날 거야.")};
    static readonly Speech[] answerWrit={
        new Speech(HeroName,"마지막 사슬까지 다 풀었어요. 판결문 아래에 새 글씨가 보여요."),
        new Speech("서율","고발은 거짓으로 밝혀졌다. 이미 형기를 마쳤으므로 즉시 석방한다.","소하야, 끝났어. 이제 아버지를 모셔 와도 돼."),
        new Speech("서율","여기 석방 문서야. 저 거울에 유천역이 보이지?","문서를 들고 거울 앞으로 가 봐. 네가 직접 전해 드려.")};
    static readonly Speech[] answerMirror={
        new Speech(HeroName,"저기… 아버지가 보여요. 아버지, 지금 갈게요!")};
    static readonly Speech[] answerFather={
        new Speech(HeroName,"아버지, 저 왔어요. 이번엔 같이 나가요.","여기, 아버지 석방 문서예요."),
        new Speech("소하의 아버지","소하야… 내 손목 좀 보렴.","손목이 이렇게 가벼운 게 얼마 만인지…"),
        new Speech(HeroName,"이제 어디든 가셔도 돼요.","저 때문에 여기서 얼마나 오래…"),
        new Speech("소하의 아버지","어디 안 간다. 우리 딸 얼굴 좀 보자.","아비가 고개를 이만큼 숙여야 눈이 마주쳤는데…"),
        new Speech(HeroName,"아버지, 판결문 뒤에 쓰신 글을 봤어요.","그날 제가 저녁도 못 먹고 가서 마음에 걸리신다고…"),
        SupperPromise(),
        new Speech(HeroName,"아버지. 저 그날 밥 잘 먹었어요.","주모님이 끓여 주신 죽, 한 그릇 다 비웠어요."),
        new Speech("소하의 아버지","…다 먹었구나.","이상하지. 그 말 한마디 들으니까 이제야 배가 고프네."),
        new Speech(HeroName,"아버지 것도 한 그릇 남겨 뒀는데…","잠들면 아버지가 오셔도 모를까 봐, 자꾸 문을 봤어요."),
        new Speech("소하의 아버지","혼자 기다리게 해서 미안하다, 소하야.","이제 같이 가자. 두 그릇 다 따뜻할 때 먹으러."),
        new Speech("소하의 아버지","참, 잠깐 돌아서 보렴. 댕기가 느슨하구나.","한 번 묶고…"),
        new Speech(HeroName,"또 한 번은… 제가 아버지한테 뛰어갈 때도 안 풀리게.","저, 그 말 아직도 기억해요."),
        new Speech("소하의 아버지","그래. 한 번 더.","이 매듭은 아비가 여기서 만들었단다. 네 머리에 꼭 묶어 주고 싶어서."),
        new Speech(HeroName,"아버지, 저 왔어요.","그날 문이 열리면, 이렇게 말하고 싶었어요."),
        new Speech("소하의 아버지","그래, 소하야. 잘 다녀왔니?","…어서 오너라, 우리 딸.")};
    static readonly Speech[] answerLedger={
        new Speech("서율","소하야. 미안해, 잠시만…","재판소에서 네 기록을 바로잡다가 이상한 걸 봤어."),
        new Speech(HeroName,"제 이름이 또 지워졌어요?"),
        new Speech("서율","아니, 네 이름은 여기 있어. 바로 옆을 봐.","빈칸인 줄 알았는데 종이가 패여 있어. 등불 좀 비춰 볼래?"),
        new Speech(HeroName,"여기… 글씨 위에 먹을 덧칠했어요.","이 옆에도요. 서율, 뒷장도 보여 주세요."),
        new Speech("서율","뒷장도 그다음 장도 전부 같은 날이야.","열두 해 전, 네가 강에 빠진 바로 그날 밤."),
        new Speech(HeroName,"저 말고도 예순아홉 명이나…","그 사람들도 누군가 집에서 기다리고 있었을 텐데."),
        new Speech("소하의 아버지","…그날 그 명부구나. 소하야, 이리 좀 다오."),
        new Speech(HeroName,"아버지… 이걸 전에 보셨어요?"),
        new Speech("소하의 아버지","네 이름에 먹이 채 마르기도 전이었다.","소하야. 네가 그날 강에 빠진 건 우연이 아니었다.")};
    static readonly Speech[] answerAfter={
        new Speech("소하의 아버지","소하야, 다녀왔니? 이번엔 아비가 여기서 기다리고 있으마.","나갈 땐 등불 꼭 챙기고. 밥 거르지 말고.")};
    Speech[] AnswerLines
    {
        get
        {
            switch(answerScene)
            {
                case AnswerStep.Offer:return answerOffer;
                case AnswerStep.Submit:return answerSubmit;
                case AnswerStep.Writ:return answerWrit;
                case AnswerStep.Mirror:return answerMirror;
                case AnswerStep.Father:return answerFather;
                case AnswerStep.Ledger:return answerLedger;
                default:return answerAfter;
            }
        }
    }
    string AnswerGoal()
    {
        var a=quests.Answer;
        if(a==AnswerStep.Complete)return "유천역에서 아버지와 재회";
        if(motor.Willow)return "배 타고 주막으로 돌아가기";
        if(!motor.Vale)return "주막 앞 나루에서 저승행 배 타기";
        if(motor.Road)
            return a==AnswerStep.Father?"아버지께 석방 문서 전하기":a==AnswerStep.Ledger?"서율과 명부 확인하기":"안개골로 돌아가기";
        if(!motor.Temple)return a>=AnswerStep.Father?"북쪽 숲길을 지나 유천역으로":"폐사찰에서 황천 나루로";
        if(!motor.Beyond)return "무진의 배로 저승 나루에 가기";
        if(a==AnswerStep.Offer)return motor.TribunalHall?"마을로 나가 서율 만나기":"서율에게 증언서 보여주기";
        if(!motor.TribunalHall)return "마을 끝 저승 재판소로 가기";
        if(a==AnswerStep.Submit)return "판결대에 증언서 올리기";
        if(a==AnswerStep.Chains)return quests.BrokenChains!=quests.FreedGuards?"봉인된 옥졸귀 처치":
            "등불로 사슬 풀기   "+Hollow.Count(quests.BrokenChains)+" / 3";
        if(a==AnswerStep.Writ)return "판결대에서 석방 문서 받기";
        return "판결대 앞 거울로 유천역 이동";
    }
    void VisitAnswer()
    {
        if(AnswerBoat)
        {
            // Only the ship's arrival commits a change of shore.
            carryingWrit=true;
            quests.InBeyond=quests.InTribunal=false;
            EnterTemple(false);
            sailingHome=false;voyage=new NightVoyage();lastCall=-1;
            Open(Page.NightBoat);PoseNight(0);
            return;
        }
        if(!AtAnswer)return;
        answerScene=motor.TribunalHall && quests.Answer>=AnswerStep.Mirror?AnswerStep.Mirror:quests.Answer;
        if(answerScene==AnswerStep.Chains)
        {
            if(!fight.LanternLit){ToggleLantern();RefreshHero();return;}
            V here=motor.Position;
            if(!quests.AdvanceAnswer(fight,answerScene))return;
            EnterTribunal(false);
            motor.Position=here;
            FaceWitness(quests.AnswerTarget(fight));
            Tell("아버지의 사슬   ·   "+fight.ShackleStage+" / 3");
            return;
        }
        verse=0;noticeTime=0;
        if(motor.Road)
        {
            motor.Position=Yucheon.Father+new V(answerScene==AnswerStep.Ledger?-.77f:0,0,1.83f);
            motor.Facing=motor.Yaw=Mathf.PI;
            RefreshHero();
        }
        Open(Page.Answer);
    }
    void AnswerInput(bool cancel,bool next)
    {
        if(!AnswerTalk)return;
        if(cancel || Pressed(sendClose))
        {
            if(Tying)StandForKnot(false);
            Open(Page.Play);RefreshHero();return;
        }
        if(!next && !Pressed(sendNext)){Follow();return;}
        if(verse+1<AnswerLines.Length)
        {
            verse++;pageTime=0;
            if(answerScene==AnswerStep.Father && (verse==KnotVerse || verse==KnotVerse+2))StandForKnot(Tying);
            else if(answerScene==AnswerStep.Father && verse==answerFather.Length-1)
            {
                motor.Position=Yucheon.Father+new V(0,0,.92f);
                RefreshHero();
            }
            else Follow();
            return;
        }
        var before=quests.AnswerStage;
        if(!(answerScene==AnswerStep.Mirror && quests.Answer>AnswerStep.Mirror && AtAnswer) && !quests.AdvanceAnswer(fight,answerScene)){Open(Page.Play);RefreshHero();return;}
        if(answerScene==AnswerStep.Mirror)
        {
            quests.InTribunal=quests.InBeyond=false;
            EnterRoad(false);
            arrivalFade=.85f;
        }
        else
        {
            Open(Page.Play);
            SaveQuest(before,quests.AnswerStage);
            if(answerScene==AnswerStep.Submit)
            {
                FaceWitness(quests.AnswerTarget(fight));
            }
            else if(answerScene==AnswerStep.Writ)FaceWitness(Tribunal.Desk);
            else if(answerScene==AnswerStep.Father)FaceWitness(FerryQuests.Scribe);
            else if(answerScene==AnswerStep.Offer)FaceWitness(Tribunal.Gate);
            else RefreshHero();
        }
        if(answerScene==AnswerStep.Complete)return;
        if(answerScene==AnswerStep.Ledger){Tell(AnswerReward);return;}
        Tell(quests.HasFatherKnot?"아버지의 매듭 획득   ·   서율과 대화하기":AnswerGoal());
    }
    const string AnswerReward="경험치 +2000   ·   체력 물약 7개   ·   엽전 5개";
}
