using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    bool StationTalk=>page==Page.Station;
    bool Reunion=>StationTalk && stationScene==StationStep.Father;
    StationStep stationScene;
    Speech[] stationLines;
    static readonly Speech[] stationOffer={
        new Speech("월령","소하야, 부적을 등불에 비춰 봤더니 글씨가 더 보이더구나.","유천역에 갇힌 저승사자가 한 명 있대."),
        new Speech("윤소하","열두 해 전에 제 이름을 지워 주신 분이요?"),
        new Speech("월령","그래. 명부를 함부로 고치면 저승에서 벌을 받는단다."),
        new Speech("윤소하","그럼 저 때문에… 열두 해 동안이나 거기 갇혀 계신 거예요?"),
        new Speech("월령","그분을 가둔 게 흑마장군이야. 이번엔 널 잡으려고 마을 사람들까지 끌고 갔어.","혼자 가기엔 너무 위험하다."),
        new Speech("윤소하","또 누가 사라질지 모르잖아요. 제가 가 볼게요.","어떻게 하면 역참을 찾을 수 있을까요?"),
        new Speech("월령","북쪽 숲에 장승이 셋 있어. 등불을 비춰서 부적을 떼어 내렴.","장승을 지키는 귀병들을 조심하고.")};
    static readonly Speech[] challenge={
        new Speech("흑마장군","윤소하. 그 아이 등에 지도를 붙여 보낸 보람이 있군."),
        new Speech("윤소하","순이한테 저를 찾아오라고 한 게 당신이었어?","마을 사람들은 이제 그만 건드려. 날 살려 준 분은 어디 계셔?"),
        new Speech("흑마장군","저 문 너머에 있다. 네 이름을 명부에 다시 적으면 풀려날 테지."),
        new Speech("윤소하","그분한테 직접 물어볼 거야. 비켜.")};
    const int FirstKnot=5,SecondKnot=7,BackToStation=9,Recognise=10,ReachChain=15;
    bool KnotMemory=>Reunion && verse>=FirstKnot && verse<BackToStation;
    static readonly Speech[] reunionLines={
        new Speech("윤소하","안개가 걷히고 있어. 저 문 뒤에…","저기요! 제 말 들리세요?"),
        new Speech("검은 도포의 사내","소하야."),
        new Speech("윤소하","그날 강에서 들은 목소리… 제 손을 잡아 주신 분이죠?","왜 저를 살려 주셨어요?"),
        new Speech("검은 도포의 사내","가만있어 보렴. 뒤에… 댕기가 또 풀렸구나."),
        new Speech("윤소하","또… 라고요?"),
        new Speech("어린 소하","아버지, 다 됐어요? 애들이 밖에서 기다려요!"),
        new Speech("아버지","하나. 자, 한 번만 더.","우리 소하는 뛰어다니느라 한 번으론 안 되지."),
        new Speech("어린 소하","두 번 묶어도 저녁이면 풀리던데요?"),
        new Speech("아버지","그럼 풀린 채로 와. 아버지가 다시 묶어 줄게.","자, 다 됐다. 다녀오렴."),
        new Speech("검은 도포의 사내","이리 오렴. 다시 묶어…","…참, 이 손으론 안 되겠구나."),
        new Speech("윤소하","……아버지?"),
        new Speech("소하의 아버지","그래, 소하야. 아버지 여기 있다."),
        new Speech("윤소하","저, 그날 저녁에도 댕기가 풀렸어요.","혼자 묶는 법을 배웠는데… 오늘은 왜 이렇게 안 되지."),
        new Speech("소하의 아버지","혼자서 다 했구나. 아침마다 머리도 빗고, 밥도 챙겨 먹고…","아버지가 옆에 있어 주지 못해서 미안하다."),
        new Speech("윤소하","아니에요. 저 잘 컸어요. 보세요.","이제 아버지보다 조금밖에 안 작잖아요."),
        new Speech("윤소하","잠깐만요. 이 사슬부터 풀어 볼게요.","왜 이러지? 등불을 비춰도 끝이 안 보여요."),
        new Speech("소하의 아버지","다른 끝은 저승에 있단다. 소하야, 저 문은 넘지 마라.","한번 건너가면 돌아오지 못할 수도 있어."),
        new Speech("윤소하","그날 아버지가 제 손을 잡아 주셨잖아요.","이번엔 제가 잡을게요. 돌아와서 꼭 다시 묶어 주세요.")};

    bool NearRoadExit=>motor.Road && !fight.General && !fight.Finished && fight.Pursuers==0 &&
        (motor.Position-Yucheon.Exit).Length<2.45f;
    bool AtStation=>NearRoadExit || (quests.Station!=StationStep.Guards || !motor.Road) && quests.NearStation(fight);
    string StationGoal()
    {
        if(quests.Station==StationStep.Complete)return "유천역에서 아버지와 재회";
        if(quests.Across)return OldPier.BeyondBank(motor.Position)?"물길을 따라 버들마을로":"배 타고 주막으로 돌아가기";
        if(!motor.Vale)return "솔재 숲 끝에서 안개골로 이동";
        if(fight.General)return "흑마장군 처치";
        if(!fight.LanternLit)return "등불을 켜세요";
        if(quests.Station==StationStep.Offer)return "월령에게 지도에 관해 묻기";
        if(!motor.Road)return "마을 북쪽 숲길로 이동";
        switch(quests.Station)
        {
            case StationStep.Seals:return "장승 봉인 해제  "+Hollow.Count(quests.Unbound)+" / 3";
            case StationStep.Guards:return "귀병 처치  "+Hollow.Count(quests.GuardKills)+" / 6";
            case StationStep.Duel:return "역참 입구에서 흑마장군과 대결";
            default:return "유천역의 사내와 대화";
        }
    }
    void EnterRoad(bool boss,bool retry=false)
    {
        quests.InTemple=false;
        quests.InVale=quests.OnRoad=village=true;
        portrait=inspectKeeper=false;
        fight=Encounter.RoadFight(quests,retry?0:fight.Health,boss);
        if(quests.Station==StationStep.Father)motor.Position=Yucheon.Father+new V(0,0,2);
        if(quests.AnswerOpen && (quests.Answer==AnswerStep.Father || quests.Answer==AnswerStep.Ledger || quests.WolhaOpen && quests.Moon<=WolhaStep.Scribe))
        {
            motor.Position=Yucheon.Father+new V(0,0,4.3f);
            motor.Yaw=motor.Facing=Mathf.PI;
        }
        noticeTime=0;
        Open(Page.Play);RefreshHero();SaveBook();
    }
    void ReturnFromRoad()
    {
        EnterVale(false,fight.Finished);
        motor.Position=Yucheon.Pass-new V(0,0,3);
        RefreshHero();
    }
    void VisitStation()
    {
        if(NearRoadExit){ReturnFromRoad();return;}
        if(!fight.LanternLit){ToggleLantern();RefreshHero();return;}
        if(!motor.Road && quests.Station!=StationStep.Offer){EnterRoad(false);return;}
        stationScene=quests.Station;
        if(stationScene==StationStep.Seals)
        {
            if(!quests.AdvanceStation(fight,stationScene))return;
            SaveBook();RefreshHero();Tell("봉인이 풀렸어요. 귀병을 처치하세요.");return;
        }
        if(stationScene==StationStep.Father)
        {
            motor.Position=Yucheon.Father+new V(0,0,2);
            motor.Yaw=motor.Facing=Mathf.PI;
            RefreshHero();
        }
        stationLines=stationScene==StationStep.Offer?stationOffer:stationScene==StationStep.Duel?challenge:reunionLines;
        verse=0;Open(Page.Station);
    }
    bool EndGeneral()
    {
        if(fight.State!=ActionState.Cleared)return false;
        SaveBook();EnterRoad(false);VisitStation();return true;
    }
    void ConfirmStation()
    {
        if(!StationTalk)return;
        if(stationScene==StationStep.Complete){ReturnFromRoad();return;}
        if(verse+1<stationLines.Length){verse++;pageTime=0;Follow();return;}
        if(stationScene==StationStep.Duel){EnterRoad(true);return;}
        var before=quests.StationStage;
        if(!quests.AdvanceStation(fight,stationScene)){Open(Page.Play);return;}
        SaveQuest(before,quests.StationStage);
        if(quests.Station==StationStep.Complete)
        {
            stationScene=StationStep.Complete;Open(Page.Station);return;
        }
        V dir=Yucheon.Pass-motor.Position;
        motor.Yaw=motor.Facing=Mathf.Atan2(dir.x,dir.z);
        Open(Page.Play);RefreshHero();Tell(StationGoal());
    }
    void DrawStation(StoryCanvas s)
    {
        string key=Application.isMobilePlatform?"":"F   ";
        string reward="경험치 "+FerryQuests.StationXp+"   ·   체력 물약 "+FerryQuests.StationPots+"개   ·   엽전 "+FerryQuests.StationCoins+"개";
        if(stationScene==StationStep.Complete)
        {
            s.Box(new Rect(-1500,-900,4280,2520),new Color(.012f,.026f,.055f,.94f));
            s.Text(640,180,22,FerryQuests.StationTitle+"   ·   의뢰 완료",jade,true);
            s.Text(640,230,20,reward,paper,true);
            s.Text(640,334,25,"제 3 장",amber,true,true);
            s.Box(new Rect(498,366,284,2),brass);
            s.Text(640,426,51,"저승으로 가는 길",paper,true,true);
            Button(s,sendNext,key+"안개골로",amber);return;
        }
        if(Reunion && verse==0)
            s.Box(new Rect(-1500,-900,4280,2520),new Color(.44f,.56f,.66f,.97f*Mathf.Clamp01(1-pageTime/1.64f)));
        var p=stationLines[verse];
        if(KnotMemory)MemoryHeading(s,"소하네 집  ·  아침");
        else if(!Reunion)
        {
            s.Round(new Rect(403,20,474,50),12,inkBlue);
            s.Text(640,45,22,FerryQuests.StationTitle+"    "+(verse+1)+" / "+stationLines.Length,amber,true,true);
        }
        if(Reunion && (verse==FirstKnot || verse==BackToStation))
            s.Box(new Rect(-1600,-900,4500,2700),new Color(.93f,.78f,.57f,.81f*(1-Ease(0,.64f,pageTime))));
        s.Round(new Rect(87,438,1106,230),22,inkBlue);
        s.Text(126,474,23,p.who,amber,false,true);
        s.Text(126,514,23,p.a,paper);
        s.Text(126,550,23,p.b,paper);
        if(stationScene==StationStep.Offer || Reunion && verse==stationLines.Length-1)s.Text(286,615,18,"보상   "+reward,jade);
        string action=stationScene==StationStep.Offer?"의뢰 수락":Reunion?"보상 받기":"전투 시작";
        Button(s,sendClose,(Application.isMobilePlatform?"":"Esc   ")+"닫기",paper);
        Button(s,sendNext,key+(verse==stationLines.Length-1?action:"다음"),amber);
    }
    void DrawStationField(StoryCanvas s)
    {
        var step=quests.Station;
        if(quests.WolhaOpen && motor.Road && quests.Moon<=WolhaStep.Scribe)
        {
            DrawMoonRoute(s);
            if(!NearRoadExit)return;
        }
        else if(motor.Road && quests.AnswerOpen && quests.Answer>=AnswerStep.Father)
        {
            bool ledger=quests.Answer==AnswerStep.Ledger;
            if(!NearRoadExit)Mark(s,quests.AnswerTarget(fight),2.06f,ledger?"서율  ?":"아버지",amber);
            if(AtAnswer)
            {
                Button(s,interact,(Application.isMobilePlatform?"":"F   ")+(ledger?"명부 확인":quests.FatherFree?"아버지와 대화":"석방 문서 전하기"),amber);
                return;
            }
        }
        if(!motor.Road && step==StationStep.Complete && (motor.Position-Yucheon.Pass).Length>6)return;
        bool exit=NearRoadExit || motor.Road && step==StationStep.Complete;
        string name=exit?"안개골":step==StationStep.Offer?"월령  !":!motor.Road?"북쪽 숲길":
            step==StationStep.Seals?"봉인 장승":step==StationStep.Guards?"귀병":step==StationStep.Duel?"역참 입구":"검은 도포의 사내";
        if(exit || fight.LanternLit)Mark(s,exit?Yucheon.Exit:quests.StationTarget(fight),2.46f,name,exit?jade:amber);
        if(!AtStation)return;
        string action=exit?"안개골로":!fight.LanternLit?"등불 켜기":step==StationStep.Offer?"월령과 대화":
            !motor.Road?"숲길로 이동":step==StationStep.Seals?"봉인 풀기":step==StationStep.Duel?"흑마장군":"사내와 대화";
        Button(s,interact,(Application.isMobilePlatform?"":"F   ")+action,amber);
    }
    void DrawRoad(StoryCanvas s)
    {
        string tip="북쪽 숲길   ·   귀병 "+Hollow.Count(quests.GuardKills)+" / 6";
        if(fight.General)
        {
            if(fight.Veiled)s.Box(new Rect(-1500,-900,4280,2520),new Color(.018f,.01f,.062f,.69f));
            tip=fight.Veiled?"암흑 장막   "+fight.Darkness.ToString("0.0")+"초":
                fight.Columns?"망령 기병대":fight.Volley && fight.Mobs[0].Warning>0?"기마 사격":fight.Frenzy?"격노":fight.Dismounted?"대월도":"흑마 돌격";
        }
        else
        {
            if(quests.Station>=StationStep.Father)tip="유천역";
            else if(quests.Station==StationStep.Duel)tip="유천역 입구";
            DrawStationField(s);
            if(!NearRoadExit && quests.Station!=StationStep.Complete && (motor.Position-Yucheon.Exit).Length<7)
                Mark(s,Yucheon.Exit,1.8f,"안개골",jade);
        }
        if(EnemyBanner(s,tip))return;
        s.Round(new Rect(432,25,416,52),12,inkBlue);
        s.Text(640,51,20,tip,fight.General?amber:paper,true);
    }
}
