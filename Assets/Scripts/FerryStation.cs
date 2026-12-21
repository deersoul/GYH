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
    static readonly Speech[] reunionLines={
        new Speech("윤소하","안개가 걷히고 있어. 저기가 유천역이구나.","저기요! 제 말 들리세요?"),
        new Speech("검은 도포의 사내","…많이 컸구나."),
        new Speech("검은 도포의 사내","마지막으로 봤을 때는 내 허리에도 채 닿지 않았는데."),
        new Speech("윤소하","그 목소리… 그날 물속에서 제 손을 잡아 주신 분이죠?","왜 저를 살려 주셨어요?"),
        new Speech("검은 도포의 사내","소하야. 잠깐 뒤돌아 보렴.","또 댕기가 풀리려고 하는구나."),
        new Speech("윤소하","어릴 때도 그랬어요. 제가 하도 뛰어다녀서…","아침마다 아버지가 매듭을 두 번씩 묶어 주셨어요."),
        new Speech("검은 도포의 사내","그래도 저녁이면 한쪽이 풀려 있었지.","소하야. 이제 이 아비를 알아보겠느냐?"),
        new Speech("윤소하","…아버지?"),
        new Speech("소하의 아버지","그래, 나다. 한 번만 더 이렇게 불러 주는 걸 듣고 싶었어."),
        new Speech("윤소하","아버지… 전 얼굴도 잊고 살았어요.","그런데 아버지는 여기서 줄곧 혼자…"),
        new Speech("소하의 아버지","아니다. 네가 잘 살아 줘서 고맙구나.","아비가 딸을 살렸는데, 네가 왜 미안해하니."),
        new Speech("윤소하","잠깐만 기다리세요. 제가 이 사슬을 풀어 볼게요.","왜 이래… 등불을 비춰도 안 풀리잖아."),
        new Speech("소하의 아버지","이 사슬의 다른 끝은 저승에 있단다. 이 문을 넘어가면 네가 돌아오기 힘들어."),
        new Speech("윤소하","그날 제 손을 잡고 그러셨잖아요. 등불만은 놓지 말라고.","저 아직 갖고 있어요. 이번엔 제가 아버지 손을 잡을게요.")};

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
        s.Round(new Rect(403,20,474,50),12,inkBlue);
        s.Text(640,45,22,FerryQuests.StationTitle+"    "+(verse+1)+" / "+stationLines.Length,amber,true,true);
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
                fight.Frenzy?"격노":null;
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
