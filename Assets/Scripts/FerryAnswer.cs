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
    const int KnotVerse=8,RollVerse=3;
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
        new Speech(HeroName,"아버지! 저 왔어요. 여기 좀 보세요!"),
        new Speech("소하의 아버지","소하야… 네가 여길 어떻게…","잠깐, 내 손목에 있던 사슬이…"),
        new Speech(HeroName,"이제 됐어요. 더는 여기 묶여 계시지 않아도 돼요.","아버지, 저를 살려 주셔서 고마워요."),
        new Speech("소하의 아버지","우리 딸이… 참 많이 컸구나."),
        new Speech(HeroName,"아버지, 판결문 뒤에 쓰신 글을 봤어요. 그날 제가 저녁도 못 먹고 갔다고…"),
        new Speech(HeroName,"저… 밥 잘 먹었어요.","주모님이 따뜻한 죽을 끓여 주셨어요. 한 그릇 다 비웠어요."),
        new Speech(HeroName,"한 그릇은 아버지 드리려고 남겨 뒀는데…","다음엔 같이 먹어요. 주모님이 두 그릇 다 따뜻할 때 오시래요."),
        new Speech("소하의 아버지","……다 먹었구나. 아비는 그게 그렇게 궁금했단다.","그래, 소하야. 이번엔 같이 먹자."),
        new Speech("소하의 아버지","잠깐 이리 돌아서 보렴. 댕기가 또 풀렸네.","한 번 묶고… 자, 한 번 더."),
        new Speech(HeroName,"열두 해나 지났는데, 아직도 두 번씩 묶어 주시네요."),
        new Speech("소하의 아버지","네가 하루 종일 뛰어다녀도 풀리지 말라고.","자, 이건 네가 간직하렴. 아비가 널 기다리면서 만든 매듭이란다.")};
    static readonly Speech[] answerLedger={
        new Speech("서율","잠깐만! 두 분 다 여기 계셨군요. 이걸 좀 보셔야겠어요."),
        new Speech(HeroName,"서율, 왜 그래요? 무슨 일 생겼어요?"),
        new Speech("서율","네 귀환 기록을 되살리면서 그날 명부를 다시 펼쳐 봤어.","그런데 네 이름 옆에도 먹이 번져 있더라. 등불을 좀 빌릴게."),
        new Speech("서율","한 장만 그런 게 아니야. 뒤에도, 그 뒤에도…","열두 해 전 그날 밤, 네 이름 말고도 지워진 이름이 있어."),
        new Speech("서율","다 세어 봤어. 너 말고도 예순아홉 명이야."),
        new Speech("소하의 아버지","……아직도 그 짓을 하고 있었구나."),
        new Speech(HeroName,"아버지… 알고 계셨어요?"),
        new Speech("소하의 아버지","소하야. 네가 그날 강에 빠진 건 우연이 아니었다.")};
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
            Tell("사슬이 풀렸어요. 봉인된 옥졸귀가 깨어납니다.");
            return;
        }
        verse=0;noticeTime=0;
        if(motor.Road)
        {
            motor.Position=Yucheon.Father+new V(answerScene==AnswerStep.Ledger?-.77f:0,0,1.83f);
            motor.Facing=motor.Yaw=Mathf.PI;
            if(answerScene==AnswerStep.Father && score && score.clip){score.volume=.018f;score.time=0;}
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
