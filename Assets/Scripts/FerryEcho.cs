using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    System.Collections.IEnumerator CheckEchoScene(WaitForEndOfFrame end)
    {
        string key=BookKey+".echo."+System.Guid.NewGuid().ToString("N");
        try
        {
            Interact();FinishSailing();
            motor.Position=new V(.73f,0,55.78f+Hill.RoadLength);
            Interact();
            yield return end;
            CaptureScene("echo-offer");
            Confirm();
            motor.Position=Hill.Ground(.18f,76.47f);
            fight.LightLantern(false);
            RefreshHero();
            if(windBell.gameObject.activeSelf || quests.AdvanceEcho(fight))
            {Debug.LogError("GYH echo dark chime");Application.Quit(64);yield break;}
            Interact();Interact();
            yield return end;
            CaptureScene("echo-chime");
            Confirm();
            motor.Position=Hill.Ground(-1.64f,74.53f);
            Interact();Open(Page.Play);
            if(quests.HeardWest){Debug.LogError("GYH echo cancel");Application.Quit(65);yield break;}
            Interact();Confirm();
            StoreBook(key,quests);
            quests=LoadBook(key);
            Scene(true);
            if(!quests.HeardWest || quests.HeardEast || quests.Echo!=EchoStep.Listen)
            {Debug.LogError("GYH echo first voice reload");Application.Quit(66);yield break;}
            motor.Position=Hill.Ground(1.64f,74.53f);
            fight.LightLantern(true);
            Interact();Confirm();
            Interact();
            yield return end;
            CaptureScene("echo-choice");
            Confirm();
            if(quests.Echo!=EchoStep.Choose || !fight.Training || quests.Potions!=26)
            {Debug.LogError("GYH echo wrong choice");Application.Quit(67);yield break;}
            motor.Position=Hill.Ground(-1.64f,74.53f);
            Interact();Confirm();
            yield return end;
            CaptureScene("echo-reveal");
            Confirm();
            if(!fight.EchoFight){Debug.LogError("GYH echo spawn");Application.Quit(68);yield break;}
            fight.EndBossCut();
            for(int i=0;i<20;i++)fight.Tick(1f/30,0,-1,false,i==0,false);
            if(EndEchoIfNeeded()){Debug.LogError("GYH echo roll exit");Application.Quit(74);yield break;}
            motor.Position=Hill.Ground(0,68.6f);
            if(!EndEchoIfNeeded()){Debug.LogError("GYH echo escape");Application.Quit(69);yield break;}
            StoreBook(key,quests);
            quests=LoadBook(key);
            Scene(true);
            motor.Position=Hill.Ground(-1.64f,74.53f);
            fight.LightLantern(true);
            Interact();Confirm();
            if(!fight.EchoFight || fight.Hero.Total!=2450)
            {Debug.LogError("GYH echo retry");Application.Quit(70);yield break;}
            RefreshHero();yield return end;
            CaptureScene("echo-idle");
            fight.EndBossCut();
            for(int i=0;i<43;i++)fight.Tick(1f/30,0,0,false,false,false);
            RefreshHero();
            yield return end;
            CaptureScene("echo-battle");
            bool sawDark=false;
            for(int i=0;i<1350 && !fight.Finished;i++)
            {
                if(fight.Calling && fight.VoiceLeft<fight.VoiceSpan-.85f)fight.LightLantern(true);
                fight.Tick(1f/30,0,0,false,fight.NextSound<.125f,true,i%30==0,i%30==0);
                if(fight.ShrineDark && !sawDark && fight.BossFilm<=0)
                {
                    RefreshHero();yield return end;CaptureScene("echo-dark");
                    if(lamps[0].activeSelf || lamps[1].activeSelf)throw new System.Exception("Stone lamps still on");
                    sawDark=true;
                }
            }
            if(!sawDark || fight.SealsBroken<1)throw new System.Exception("Missed echo phase");
            if(!EndEchoIfNeeded() || quests.Echo!=EchoStep.Farewell || quests.TotalXp!=2630)
            {Debug.LogError("GYH echo victory");Application.Quit(71);yield break;}
            motor.Position=Hill.Ground(0,76.4f);
            Interact();
            yield return end;
            CaptureScene("echo-farewell");
            Confirm();
            motor.Position=new V(.73f,0,55.78f+Hill.RoadLength);
            Interact();Confirm();
            StoreBook(key,quests);
            quests=LoadBook(key);
            yield return end;
            CaptureScene("echo-reward");
            if(page!=Page.EchoReward || quests.Echo!=EchoStep.Complete || quests.TotalXp!=3080 ||
                quests.Potions!=31 || quests.AdvanceEcho(fight))
            {Debug.LogError("GYH echo payout");Application.Quit(72);yield break;}
            Confirm();
            motor.Position=WillowBank.Landing;
            Interact();FinishSailing();
            if(motor.Willow || mantle.gameObject.activeSelf || windBell.gameObject.activeSelf)
            {Debug.LogError("GYH echo return");Application.Quit(73);yield break;}
            Debug.Log("GYH echo: chime, cancellation, first voice reload, wrong seal, escape, restart, victory, farewell, one reward and return passed");
        }
        finally {PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
    }
    EchoPoint echoTarget;
    bool EchoTalk { get { return page==Page.Echo || page==Page.EchoReward; } }
    string EchoGoal()
    {
        if(quests.Echo==EchoStep.Complete)return "완료";
        if(!quests.Across)return "배를 타고 버들마을로 건너가기";
        if(!fight.LanternLit && quests.Echo!=EchoStep.Offer && quests.Echo!=EchoStep.Report)
            return "사당에서 등불 켜기";
        switch(quests.Echo)
        {
            case EchoStep.Offer:return "둑길 건너 다래와 대화";
            case EchoStep.Chime:return "사당 문 앞 풍경 조사하기";
            case EchoStep.Listen:return quests.HeardWest?"동쪽 석등 소리 듣기   1 / 2":
                quests.HeardEast?"서쪽 석등 소리 듣기   1 / 2":"두 석등의 소리 듣기   0 / 2";
            case EchoStep.Choose:return "가짜 목소리가 난 석등 봉인";
            case EchoStep.Battle:return "서쪽 석등에서 메아리귀 처치";
            case EchoStep.Farewell:return "사당 문 앞 풍경 다시 울리기";
            default:return "다래에게 엄마의 말 전하기";
        }
    }
    string EchoSpeaker
    {
        get
        {
            if(echoTarget==EchoPoint.Darae)return "버들마을    /    다래";
            if(quests.Echo==EchoStep.Battle)return "산속 사당    /    윤소하";
            if(echoTarget==EchoPoint.Chime)return quests.Echo==EchoStep.Farewell?"사당 풍경    /    남매의 어머니":"산속 사당    /    윤소하";
            return echoTarget==EchoPoint.West?"서쪽 석등    /    남은 목소리":"동쪽 석등    /    남은 목소리";
        }
    }
    void VisitEcho()
    {
        echoTarget=quests.EchoNear(fight);
        if(echoTarget==EchoPoint.None)return;
        if(echoTarget!=EchoPoint.Darae && !fight.LanternLit){ToggleLantern();RefreshHero();return;}
        Open(Page.Echo);
        if(echoTarget!=EchoPoint.Darae)SoundEcho(echoTarget==EchoPoint.West);
        if(quests.Echo==EchoStep.Listen)
        {
            if(echoTarget==EchoPoint.West)feedback.MotherLine(0,-.42f);
            if(echoTarget==EchoPoint.East)feedback.MotherLine(3,.42f);
        }
        if(quests.Echo==EchoStep.Farewell && echoTarget==EchoPoint.Chime)feedback.MotherLine(4,0);
    }
    void ConfirmEcho()
    {
        var before=quests.EchoStage;
        if(page==Page.EchoReward || echoTarget!=quests.EchoNear(fight)){Open(Page.Play);return;}
        if(quests.Echo==EchoStep.Choose && echoTarget==EchoPoint.East)
        {
            Open(Page.Play);
            Tell("엄마만 아는 별명이야. 반대쪽을 확인하자.");
            return;
        }
        if(quests.Echo==EchoStep.Battle && echoTarget==EchoPoint.West)
        {
            StartWillowBattle(quests.StartEcho(fight));
            return;
        }
        if(!quests.AdvanceEcho(fight)){Open(Page.Play);return;}
        SaveQuest(before,quests.EchoStage);
        if(quests.Echo==EchoStep.Battle){Open(Page.Echo);SoundEcho(true);return;}
        if(quests.Echo==EchoStep.Complete){Open(Page.EchoReward);RefreshHero();return;}
        Open(Page.Play);
        if(quests.Echo==EchoStep.Chime)motor.Yaw=motor.Facing=0;
        else if(quests.Echo==EchoStep.Report || echoTarget==EchoPoint.Chime)motor.Yaw=motor.Facing=Mathf.PI;
        else if(quests.Echo==EchoStep.Listen)motor.Yaw=quests.HeardWest?Mathf.PI*.5f:-Mathf.PI*.5f;
        RefreshHero();
        Tell(EchoGoal());
    }
    bool EndEchoIfNeeded()
    {
        bool win=fight.State==ActionState.Cleared;
        if(!win && (fight.Finished || motor.Position.z>=68.82f+Hill.RoadLength))return false;
        SaveBook();
        Scene(true,true);
        motor.Yaw=motor.Facing=0;
        RefreshHero();
        Tell(win?"메아리귀를 물리쳤어요. 풍경을 울려 보세요.":"서쪽 석등에서 다시 도전할 수 있어요.");
        return true;
    }
    void EchoBriefing(StoryCanvas s,out string a,out string b,out string c,out string action)
    {
        action="대화 끝내기";
        if(echoTarget==EchoPoint.Darae)
        {
            switch(quests.Echo)
            {
                case EchoStep.Offer:
                    a="애들 엄마는 산이를 늘 ‘꼬마 사공’이라고 불렀어요.";
                    b="그런데 사당에선 두 목소리가 번갈아 들렸대요.";
                    c="사당 문에 달린 풍경에 소리가 남았을지 몰라요.";
                    action="의뢰 수락";
                    break;
                case EchoStep.Report:
                    a="메아리귀가 엄마 목소리로 애들을 유인했군요.";
                    b="문을 열지 말라고 한 건 정말 애들 엄마였고요.";
                    c="엄마가 끝까지 지켜 줬다고 꼭 전할게요.";
                    action="보상 받기";
                    break;
                case EchoStep.Complete:
                    a="산이가 엄마한테 보낼 종이배를 접고 있어요.";
                    b="이번엔 누나랑 같이 강에 띄우고 싶대요.";
                    c="아이들을 지켜 주셔서 고마워요.";
                    break;
                default:
                    a="산이는 어릴 때부터 종이배를 잘 접었어요.";
                    b="그래서 엄마가 ‘꼬마 사공’이라고 불렀죠.";
                    c=EchoGoal();
                    break;
            }
            s.Text(626,469,19,(quests.Echo==EchoStep.Complete?"보상 수령 완료    ·    ":"")+"경험치 "+
                FerryQuests.EchoXp+"    ·    체력 물약 "+FerryQuests.EchoPotions+"개",jade);
            return;
        }
        if(echoTarget==EchoPoint.Chime)
        {
            if(quests.Echo==EchoStep.Farewell)
            {
                a="여울아, 우리 꼬마 사공 손 꼭 잡아.";
                b="엄마 목소리가 들려도 절대 문을 열면 안 돼.";
                c="둘이 꼭 붙어 있어. 엄마가 여기서 지켜 줄게.";
                action="다래에게 전하러 가기";
            }
            else
            {
                a="풍경을 한 번 울렸는데 소리가 두 번 났어.";
                b="양쪽 석등에서 같은 사람 목소리가 들려.";
                c="한쪽은 들은 말을 따라 하는 메아리귀 같아.";
                action="두 목소리 비교하기";
            }
            return;
        }
        if(quests.Echo==EchoStep.Battle)
        {
            a="잠깐… 아이들 엄마의 혼이 강물에 갇혀 있어!";
            b="메아리귀가 그 목소리를 흉내 내서";
            c="아이들을 사당 밖으로 꾀어내려던 거였구나!";
            s.Text(626,469,18,"등불을 비추면 목소리의 근원이 드러나요.",jade);
            action="메아리귀와 전투";
            return;
        }
        bool west=echoTarget==EchoPoint.West;
        a=west?"“여울아, 산아. 엄마야. 얼른 문 열어.”":"“여울아, 우리 꼬마 사공 손 꼭 잡아.”";
        b=west?"“엄마야. 얼른 문 열어. 문 열어…”":"“밖에서 누가 불러도 문을 열면 안 돼.”";
        if(quests.Echo==EchoStep.Choose)
        {
            c="두 목소리 중 아이들을 꾀어낸 쪽을 봉인하자.";
            s.Text(626,469,18,"다래가 알려 준 별명    ·    꼬마 사공",jade);
            action=west?"서쪽 목소리 봉인하기":"동쪽 목소리 봉인하기";
        }
        else
        {
            c=west?"문을 열라는 말만 계속 반복하네.":"다래가 알려 준 산이의 별명이 들렸어.";
            action="목소리 기억하기";
        }
    }
    void EchoMarkers(StoryCanvas s)
    {
        Card(s,20,"메인",FerryQuests.EchoTitle,quests.EchoStage,EchoGoal(),amber);
        var step=quests.Echo;
        var at=quests.EchoNear(fight);
        if(step==EchoStep.Offer || step==EchoStep.Report || at==EchoPoint.Darae)
            ResidentMark(s,FerryQuests.Survivor,"다래",step==EchoStep.Offer?"!":step==EchoStep.Report?"?":"");
        if(step==EchoStep.Chime || step==EchoStep.Farewell)
            Mark(s,Hill.Door,2.6f,fight.LanternLit?"풍경":"사당 문",jade);
        if(step==EchoStep.Choose || step==EchoStep.Listen && !quests.HeardWest || step==EchoStep.Battle)
            Mark(s,Hill.West,2.75f,step==EchoStep.Battle?"메아리귀":"서쪽 석등",reedGold);
        if(step==EchoStep.Choose || step==EchoStep.Listen && !quests.HeardEast)
            Mark(s,Hill.East,2.75f,"동쪽 석등",reedGold);
        if(at==EchoPoint.None)return;
        string verb=at==EchoPoint.Darae?"다래와 대화":!fight.LanternLit?"등불 켜기":
            at==EchoPoint.Chime?"풍경 울리기":step==EchoStep.Battle?"메아리귀에 재도전":
            step==EchoStep.Choose?"목소리 확인 후 선택":"목소리 듣기";
        Button(s,interact,(Application.isMobilePlatform?"":"F    ")+verb,amber);
    }
}
