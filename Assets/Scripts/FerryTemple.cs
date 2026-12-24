using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    bool TempleTalk=>page==Page.Temple;
    TempleStep templeScene;
    Speech[] templeLines;
    int stoneIndex;
    bool AtTempleExit=>motor.Temple && !fight.Gatekeeper && (motor.Position-Ruins.Exit).Length<=2.45f;
    bool AtTemple=>AtTempleExit || quests.NearTemple(fight) &&
        (!motor.Temple || fight.LanternLit || quests.Temple!=TempleStep.Stones);
    static readonly Speech[] templeOffer={
        new Speech(HeroName,"어르신, 유천역에서 아버지를 만났어요.","왜 제게 말씀 안 해 주셨어요?"),
        new Speech("월령","네 아비가 떠나기 전에 신신당부했어.","네가 알면 분명히 자길 찾아올 거라더구나."),
        new Speech(HeroName,"아버지 손목에 사슬이 묶여 있었어요. 다른 쪽 끝은 저승에 있대요.","제가 가서 풀어 드릴게요. 어떻게 가면 돼요?"),
        new Speech("월령","소하야, 그 문을 건넌 산 사람이 무사히 돌아왔다는 얘긴 못 들었다."),
        new Speech(HeroName,"열두 해 동안이나 기다리셨어요. 그냥 두고 올 수는 없어요."),
        new Speech("월령","…그 고집은 네 아비랑 똑같구나. 마을 북서쪽에 버려진 절이 하나 있어.","등불을 켜면 절 마당에 숨겨진 비석 세 개가 보일 게야."),
        new Speech("월령","비석에 새겨진 문양을 하나씩 밝혀라. 그러면 문지기가 깨어날 거다.","저승문은 그자가 지키고 있어.")};
    static readonly Speech[][] stoneWords={
        new[]{new Speech(HeroName,"솔잎 밑에 화살표가 있어. 안개골 쪽이야.","등불을 가까이 대니까 누가 돌에 글자를 새기는 게 보여."),
              new Speech("열두 해 전의 사내","혹시 그 애가 절 찾아오거든, 이쪽으로 돌려보내 주세요.")},
        new[]{new Speech(HeroName,"돌탑 밑에 작은 짚신 한 켤레가 있어.","왼쪽 코에 감아 놓은 파란 실… 어릴 때 내가 신던 거야."),
              new Speech("열두 해 전의 사내","강에서 건질 때 신발이 벗겨졌어요. 발이 시릴 텐데…","돌아갈 때 신게 여기 좀 두겠습니다.")},
        new[]{new Speech(HeroName,"연꽃에 댕기가 묶여 있어. 매듭이 두 개야.","아버지… 여기까지 날 안고 오셨구나."),
              new Speech("열두 해 전의 사내","소하야, 눈 뜨면 뒤돌아보지 말고 집으로 가. 알았지?")}};
    static readonly Speech[] gateWarning={
        new Speech("문지기 망령","살아 있는 자는 이 문을 지날 수 없다. 돌아가라."),
        new Speech(HeroName,"아버지를 묶은 사슬이 저 문 너머까지 이어져 있어요.","제가 풀어 드리러 왔어요."),
        new Speech("문지기 망령","열두 해 전, 새벽까지 널 안고 있던 그 사내 말이냐?","네 아비는 널 돌려보내려고 여기 남았다."),
        new Speech(HeroName,"알아요. 그래서 이번엔 제가 데리러 가는 거예요."),
        new Speech("문지기 망령","종이 울리면 죽은 자들도 네 등불을 탐낼 게다.","그래도 가겠다면, 그 불을 지켜 봐라.")};
    static readonly Speech[] gateScene={
        new Speech(HeroName,"아버지, 저 길 잊지 않았어요.","우리 돌아올 땐 같이 걸어요."),
        new Speech(HeroName,"강가에 배가 한 척 있어. 저기 뱃사공도 보이네.","아버지, 조금만 더 기다려 주세요.")};

    string TempleGoal()
    {
        if(quests.NightOpen)return NightGoal();
        if(quests.FareOpen)return FareGoal();
        if(quests.Across)return OldPier.BeyondBank(motor.Position)?"물길을 따라 버들마을로":"배 타고 주막으로 돌아가기";
        if(!motor.Vale)return "솔재 숲 끝에서 안개골로 이동";
        if(motor.Road)return "북쪽 숲길 입구에서 안개골로";
        if(fight.Gatekeeper)return "문지기 망령 처치";
        if(!fight.LanternLit)return "등불을 켜세요";
        if(quests.Temple==TempleStep.Offer)return "월령에게 저승으로 가는 길 묻기";
        if(!motor.Temple)return "안개골 북서쪽 폐사찰로 이동";
        if(quests.Temple==TempleStep.Stones)return "숨은 비석 밝히기  "+Hollow.Count(quests.LitStones)+" / 3";
        return quests.Temple==TempleStep.Challenge?"제단에서 문지기 깨우기":"등불로 저승문 열기";
    }
    void EnterTemple(bool battle,bool retry=false)
    {
        wishes=0;
        quests.OnRoad=false;
        quests.InTemple=quests.InVale=village=true;
        portrait=inspectKeeper=false;
        if(quests.InTribunal && quests.InBeyond && quests.VerdictOpen && quests.Verdict!=VerdictStep.Offer)
        {EnterTribunal(false,retry);return;}
        fight=Encounter.TempleFight(quests,retry?0:fight.Health,battle);
        if(!battle && quests.Temple==TempleStep.Challenge)motor.Position=Ruins.Altar+new V(0,0,2);
        if(quests.Temple>=TempleStep.Unseal)motor.Position=Ruins.Door+new V(0,0,5);
        if(quests.FareOpen && quests.Fare!=QuestStage.Available)
        {
            motor.Position=motor.Beyond?NightRiver.Landing:new V(0,0,-281);
            if(quests.Fare==QuestStage.Accepted)FaceNextSpirit();
        }
        noticeTime=0;
        Open(Page.Play);RefreshHero();if(!carryingWrit)SaveBook();
    }
    void ReturnFromTemple()
    {
        quests.InBeyond=false;
        EnterVale(false,fight.Finished);
        motor.Position=Ruins.Trail+new V(3,0,0);
        motor.Yaw=motor.Facing=Mathf.PI*.5f;
        RefreshHero();
    }
    void VisitTemple()
    {
        if(AtTempleExit){ReturnFromTemple();return;}
        if(!fight.LanternLit){ToggleLantern();RefreshHero();return;}
        if(!motor.Temple && quests.Temple!=TempleStep.Offer){EnterTemple(false);return;}
        templeScene=quests.Temple;
        switch(templeScene)
        {
            case TempleStep.Offer:templeLines=templeOffer;break;
            case TempleStep.Stones:
                stoneIndex=quests.NextStone(motor.Position);
                templeLines=stoneWords[stoneIndex];break;
            case TempleStep.Challenge:templeLines=gateWarning;break;
            case TempleStep.Unseal:
                if(!quests.AdvanceTemple(fight,TempleStep.Unseal))return;
                SaveQuest(QuestStage.Ready,quests.TempleStage);
                templeScene=TempleStep.Complete;templeLines=gateScene;
                motor.Position=Ruins.Door+new V(0,0,3.3f);
                motor.Yaw=motor.Facing=Mathf.PI;
                break;
            default:return;
        }
        verse=0;Open(Page.Temple);
    }
    void ConfirmTemple()
    {
        if(!TempleTalk)return;
        if(GateCinema){pageTime=GateLength;Follow();return;}
        if(verse+1<templeLines.Length){verse++;pageTime=0;Follow();return;}
        if(templeScene==TempleStep.Challenge){EnterTemple(true);return;}
        if(templeScene==TempleStep.Complete){Open(Page.Play);RefreshHero();return;}
        var before=quests.TempleStage;
        if(!quests.AdvanceTemple(fight,templeScene)){Open(Page.Play);return;}
        SaveQuest(before,quests.TempleStage);
        V d=quests.TempleTarget(fight)-motor.Position;
        motor.Yaw=motor.Facing=Mathf.Atan2(d.x,d.z);
        Open(Page.Play);RefreshHero();
        Tell(quests.Temple==TempleStep.Challenge?"세 비석이 모두 빛나요. 제단으로 가세요.":TempleGoal());
    }
    void TempleInput(bool esc,bool advance)
    {
        if(GateCinema && pageTime>.45f && (Input.GetMouseButtonDown(0) ||
                Input.touchCount>0 && Input.GetTouch(0).phase==TouchPhase.Began))
            {ConfirmTemple();return;}
            if(esc || (templeScene!=TempleStep.Complete && Pressed(sendClose))){Open(Page.Play);RefreshHero();}
        else if(advance || Input.GetKeyDown(KeyCode.Space) || Pressed(sendNext))ConfirmTemple();
        else {SyncTemple();TempleCamera();GateLights();}
    }
    bool EndGatekeeper()
    {
        if(fight.State!=ActionState.Cleared)return false;
        SaveBook();EnterTemple(false);
        Tell("문지기 망령을 물리쳤어요. 저승문을 여세요.");return true;
    }
    void DrawTemple(StoryCanvas s)
    {
        if(GateCinema)
        {
            s.Box(new Rect(-1600,-400,4500,456),inkBlue);
            s.Box(new Rect(-1600,664,4500,480),inkBlue);
            s.Text(640,690,21,"저 승 문",amber,true,true);
            return;
        }
        bool done=templeScene==TempleStep.Complete;
        var line=templeLines[verse];
        s.Round(new Rect(395,20,490,50),12,inkBlue);
        s.Text(640,45,22,"제3장   ·   금지된 문"+(done?"   ·   의뢰 완료":"    "+(verse+1)+" / "+templeLines.Length),amber,true,true);
        s.Round(new Rect(87,438,1106,230),22,inkBlue);
        s.Text(126,474,23,line.who,amber,false,true);
        s.Text(126,514,23,line.a,paper);
        s.Text(126,550,23,line.b,paper);
        if(done || templeScene==TempleStep.Offer)
            s.Text(286,615,18,(done?"획득   ":"보상   ")+"경험치 "+FerryQuests.TempleXp+"   ·   체력 물약 "+
                FerryQuests.TemplePotions+"개   ·   엽전 "+FerryQuests.TempleCoins+"개",jade);
        string action=templeScene==TempleStep.Offer?"의뢰 수락":templeScene==TempleStep.Stones?"비석 밝히기":done?"둘러보기":"전투 시작";
        if(!done)Button(s,sendClose,(Application.isMobilePlatform?"":"Esc   ")+"닫기",paper);
        Button(s,sendNext,(Application.isMobilePlatform?"":"F   ")+(verse==templeLines.Length-1?action:"다음"),amber);
    }
    void DrawTempleRoute(StoryCanvas s)
    {
        bool outside=!motor.Temple;
        var step=quests.Temple;
        if(!outside && quests.FareOpen && !AtTempleExit){DrawFareField(s);return;}
        bool exit=AtTempleExit || !outside && step==TempleStep.Complete;
        var target=exit?Ruins.Exit:quests.TempleTarget(fight);
        if(outside && PaidTrip && (target-motor.Position).Length>7)return;
        string label=exit?"안개골":step==TempleStep.Offer?"월령  !":outside?"폐사찰 입구":
            step==TempleStep.Stones?Ruins.Names[quests.NextStone(motor.Position)]:step==TempleStep.Challenge?"문지기 제단":"저승문";
        if(exit || fight.LanternLit)Mark(s,target,step==TempleStep.Stones && !outside?2.71f:2.19f,label,exit?jade:amber);
        if(!AtTemple)return;
        string action=exit?"안개골로":!fight.LanternLit?"등불 켜기":step==TempleStep.Offer?"월령과 대화":
            outside?"폐사찰로 이동":step==TempleStep.Stones?"비석 조사":step==TempleStep.Challenge?"문지기 깨우기":"저승문 열기";
        Button(s,interact,(Application.isMobilePlatform?"":"F   ")+action,amber);
    }
    void DrawTempleField(StoryCanvas s)
    {
        string tip="폐사찰";
        if(fight.Gatekeeper)
        {
            if(fight.SoulBell>0)
            {
                tip=(fight.SafeFromBell?"진혼종   ·   보호 중":"진혼종")
                    +"   "+fight.SoulBell.ToString("0.0")+"초";
                if(fight.LanternLit && !fight.SafeFromBell)Mark(s,fight.Refuge,1.03f,"보호진",amber);
            }
            else tip=fight.BrokenVow?"봉인 해제  ·  2페이즈":null;
        }
        else
        {
            if(motor.TribunalHall)tip=fight.Sentencer?SentenceStatus(s):fight.Pursuers>0?null:"저승   ·   재판소";
            else if(motor.Beyond)tip=fight.Oblivion && fight.Pursuers>0?MemoryStatus(s):
                motor.Position.z< -342?"저승   ·   이름 없는 마을":"저승   ·   망자의 나루";
            else if(quests.FareOpen)tip=motor.Position.z> -277?"저승문   ·   상사화길":
                fight.Pursuers>0?"떠도는 망자   ·   "+fight.Pursuers+"명 추격 중":quests.Fare==QuestStage.Complete?"황천 나루   ·   뱃삯 지불 완료":"황천 나루";
            else if(!fight.LanternLit)tip="등불을 켜면 숨은 흔적이 보여요";
            DrawTempleRoute(s);
            if(!AtTempleExit && !PaidTrip && (motor.Position-Ruins.Exit).Length<8)
                Mark(s,Ruins.Exit,1.8f,"안개골",jade);
        }
        if(EnemyBanner(s,fight.FareHunt && fight.Pursuers==1?null:tip))return;
        s.Round(new Rect(425,25,430,52),12,inkBlue);
        s.Text(640,51,20,tip,fight.SoulBell>0?amber:paper,true);
    }
}
