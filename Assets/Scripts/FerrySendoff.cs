using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    bool SendTalk {get{return page==Page.Send;}}
    int line;
    SendStep sceneStep;
    struct Speech
    {
        public string who,a,b;
        public Speech(string who,string a,string b=""){this.who=who;this.a=a;this.b=b;}
    }
    const string MotherName="아이들 엄마",SanName="산이",SisterName="여울이";
    static readonly Speech[][] sendLines={
        new[]{
            new Speech(SanName,"누나, 어제 배를 두 척 접어서 띄웠어요.","하나는 별이한테, 하나는 엄마한테요."),
            new Speech(SanName,"근데 엄마한테 보낸 배만 자꾸 돌아와요.","혹시 우리 집에 엄마가 와 있는지 봐 주실래요?")},
        new[]{
            new Speech(HeroName,"나무 팽이네. 줄이 아직 감겨 있어.","등불을 가까이 대니까 그날 소리가 들려."),
            new Speech(MotherName,"산아, 팽이는 엄마가 챙길게. 얼른 누나 손 잡아!","여울아, 동생 데리고 사당으로 먼저 올라가.")},
        new[]{
            new Speech(SisterName,"엄마! 나 꽃신 한 짝 벗겨졌어!"),
            new Speech(MotherName,"그냥 가, 여울아! 돌부리에 발 다치지 않게 조심하고.","엄마가 찾아서 가져갈게.")},
        new[]{
            new Speech(HeroName,"작은 저고리에 바늘이 꽂혀 있어. 소매를 달다 말았구나."),
            new Speech(MotherName,"저 집에 아직 사람이 있어요! 이쪽으로 줄 좀 던져 주세요!"),
            new Speech(HeroName,"사람들을 구하러 물에 뛰어드셨구나.","사당에서 본 그 혼이야. 물살귀가 아직도 붙잡고 있어!")},
        new[]{new Speech(HeroName,"물살귀가 아직 여기 있어.","저 안개 속에서 사람들 목소리가 들려.")},
        new[]{
            new Speech(MotherName,"우리 애들은요? 여울이랑 산이, 둘 다 무사한가요?"),
            new Speech(HeroName,"네. 사당에서 둘이 손을 꼭 잡고 있었어요.","지금은 다래 씨랑 같이 지내요."),
            new Speech(MotherName,"다행이다… 그날 애들을 먼저 사당으로 보냈어요.","옆집에 사람이 남아 있어서 구하러 갔다가…"),
            new Speech(MotherName,"저는 그만 물살에 휩쓸려 죽고 말았어요.","애들한테 금방 따라간다고 해 놓고는…"),
            new Speech(MotherName,"물에 휩쓸리고 나서 줄곧 옛 나루터를 맴돌았어요.","거기 빈 배가 한 척 있었거든요."),
            new Speech(MotherName,"뱃전에 걸린 붉은 실만 잡으면 올라탈 수 있을 것 같았는데…","손을 뻗을 때마다 물살이 절 끌어당겼어요."),
            new Speech(MotherName,"떠나기 전에 애들 얼굴을 한 번만 보고 싶어요.","옛 나루터로 데려와 주실 수 있을까요?")},
        new[]{
            new Speech(SanName,"엄마가 내 배를 받았대요? 나도 갈래요!"),
            new Speech(SisterName,"산아, 배 하나만 더 접어 가자. 이번엔 네가 직접 드려.","소하 언니, 우리 같이 가요.")},
        new[]{
            new Speech(SanName,"엄마! 내가 보낸 종이배 봤어?"),
            new Speech(MotherName,"그럼. 뱃머리가 조금 삐뚤어진 것까지 다 봤지.","딱 보자마자 우리 꼬마 사공이 접은 줄 알았어."),
            new Speech(SisterName,"엄마, 이제 우리 집에 같이 가는 거지?"),
            new Speech(MotherName,"여울아, 엄마가 금방 따라간다고 했지.","둘이서 얼마나 오래 기다렸을까. 약속 못 지켜서 미안해."),
            new Speech(MotherName,"신발도 한 짝밖에 없었는데… 발은 안 다쳤어?"),
            new Speech(SisterName,"응. 산이가 자기 버선 한 짝을 벗어 줬어.","그거 신고 내려왔어, 엄마."),
            new Speech(MotherName,"그랬구나. 둘이서 서로 잘 돌봐 줬네.","엄마가 해 줘야 할 일을… 고맙다, 우리 애들."),
            new Speech(MotherName,"엄마는 이제 조금 멀리 가야 해.","여울아, 산이랑 밥 잘 챙겨 먹고 다래 이모 말씀 잘 들어야 한다."),
            new Speech(MotherName,"여울아, 이리 와 봐. 머리 한 번만 더 쓸어 보게.","너도 울고 싶을 땐 이모한테 안아 달라고 해. 너도 아직 아기잖아."),
            new Speech(SanName,"엄마… 옷자락이 왜 안 잡혀?","어디 가? 오늘 안 와? 그럼… 내일은?"),
            new Speech(MotherName,"산아, 미안해. 내일도 엄마가 집에 갈 수는 없어.","그러니까 문 앞에서 기다리느라 늦게까지 깨어 있지 마."),
            new Speech(MotherName,"아주 먼 훗날에 우리 꼭 다시 만나자.","그때 너희가 어떻게 살았는지 다 들려줘. 엄마가 다 들어 줄게."),
            new Speech(SanName,"누나… 나 엄마 더 보고 싶은데…"),
            new Speech(SisterName,"나도 그래. 나도 엄마랑 더 있고 싶어.","산아, 누나 손 잡아. 우리 나중에 엄마 다시 만날 수 있대."),
            new Speech(SisterName,"오늘은 우리 둘이 엄마 배웅해 드리자.","엄마가 우리 볼 수 있게 배가 안 보일 때까지 손 흔들자."),
            new Speech(SanName,"엄마, 이 배 가져가. 이번엔 똑바로 접었어.","이건… 다시 보내지 마. 엄마 거야."),
            new Speech(MotherName,"응. 엄마가 꼭 갖고 갈게.","여울아, 산아. 엄마 딸, 엄마 아들로 태어나 줘서 고마워. 사랑해."),
            new Speech(SisterName,"엄마, 우리 손 흔드는 거 보여?","…잘 가, 엄마. 나도 사랑해."),
            new Speech(HeroName,"…빈 배가 돌아오고 있어.","저기, 뱃전에 걸린 게… 아까 말씀하신 붉은 실인가?")},
        new[]{
            new Speech(HeroName,"붉은 실 끝에 검은 종이가 달려 있어. 부적인가?","잠깐, 등불을 가까이 대니까 뒤에 뭔가 비쳐."),
            new Speech(HeroName,"여기, 실로 꿰맨 자국이 있어.","이건… 부적이 아니잖아. 책에서 찢어 낸 종이야."),
            new Speech(HeroName,"윤소하…?","왜 내 이름이 여기 적혀 있지?")},
        new[]{new Speech(HeroName,"‘죽은 자의 명부’… 난 살아 있는데, 왜…","주모님께 이 종이를 보여 드리자. 뭔가 아실지도 몰라.")}
    };
    Speech[] Lines {get{return sendLines[(int)sceneStep];}}
    bool LastLine {get{return line==Lines.Length-1;}}
    bool PierScene {get{return sceneStep==SendStep.Dock || sceneStep==SendStep.Seal;}}
    bool TurningPage {get{return sceneStep==SendStep.Seal && line==1;}}
    bool ReadyToContinue {get{return (!TurningPage || pageTime>1.22f) && !WritingName && (!Departing || pageTime>(LastLine?3.8f:5.37f));}}
    bool WritingName {get{return sceneStep==SendStep.Seal && LastLine && pageTime<3.68f;}}
    bool Departing {get{return SendTalk && sceneStep==SendStep.Dock && line>=Lines.Length-2;}}
    bool Carrying {get{return quests.SendOpen && quests.Send==SendStep.Dock && motor.Willow && village;}}
    bool AtFamily {get{return Carrying && (OldPier.OnDeck(motor.Position) || (SendTalk && sceneStep==SendStep.Dock));}}
    Rect sendNext {get{return new Rect(875,PierScene?637:583,290,63);}}
    Rect sendClose {get{return new Rect(112,PierScene?641:588,150,52);}}
    static readonly string[] sendItems={"산이","나무 팽이","꽃신","저고리","물살귀","아이들 엄마","산이와 여울이","아이들 엄마","붉은 실","완료"};
    string SendGoal()
    {
        var q=quests.Send;
        if(q==SendStep.Complete)return "완료";
        if(!quests.Across)return "배를 타고 버들마을로 건너가기";
        if(q==SendStep.Offer)return "다래 옆 산이에게 말 걸기";
        if(q==SendStep.Children)return "산이와 여울이 데리러 가기";
        if(!fight.LanternLit)return q>=SendStep.Dock?"선착장 서쪽에서 등불 켜기":"등불을 켜고 젖은 발자국 찾기";
        if(q<=SendStep.Coat)return "무너진 집에서 "+sendItems[(int)q]+" 조사  "+((int)q-1)+"/3";
        if(q==SendStep.Battle)return "저고리 앞에서 물살귀 처치";
        if(q==SendStep.Mother)return "무너진 집에서 엄마와 대화";
        return q==SendStep.Dock?"아이들과 옛 나루터로 가기":"뱃전에 걸린 붉은 실 조사";
    }
    void SendMarkers(StoryCanvas s)
    {
        Card(s,20,"메인",FerryQuests.SendTitle,quests.SendStage,SendGoal(),amber);
        var q=quests.Send;
        if(q==SendStep.Offer || q==SendStep.Children)ResidentMark(s,OldPier.San,"산이","!");
        else if(q!=SendStep.Complete)
        {
            if(q>=SendStep.Dock && !OldPier.BeyondBank(motor.Position))Mark(s,OldPier.Launch,.9f,"물길 입구",jade);
            else Mark(s,quests.SendTarget,1.69f,fight.LanternLit?sendItems[(int)q]:"무너진 집",jade);
        }
        string verb=quests.NearSend(fight)?(quests.SendLight && !fight.LanternLit?"등불 켜기":
            q==SendStep.Battle?"물살귀에 도전":q==SendStep.Children?"아이들과 대화":q==SendStep.Dock?"마지막 배웅":
            sendItems[(int)q]+(q==SendStep.Offer || q==SendStep.Mother?"와 대화":" 조사")):
            quests.PaperNear(fight)==PaperPoint.San?"산이와 대화":quests.EchoNear(fight)==EchoPoint.Darae?"다래와 대화":null;
        if(verb!=null)Button(s,interact,(Application.isMobilePlatform?"":"F    ")+verb,amber);
    }
    void VisitSend()
    {
        if(quests.SendLight && !fight.LanternLit){ToggleLantern();RefreshHero();return;}
        inkBeat=0;
        sceneStep=quests.Send;
        line=0;
        Open(Page.Send);
    }
    void ConfirmSend()
    {
        if(!SendTalk)return;
        if(!LastLine){line++;pageTime=0;Follow();return;}
        if(sceneStep==SendStep.Complete){Open(Page.Play);return;}
        if(sceneStep==SendStep.Battle)
        {
            if(quests.NearSend(fight) && fight.LanternLit)StartWillowBattle(Encounter.Whirlpool(quests.TotalXp,fight.Health));
            else Open(Page.Play);
            return;
        }
        QuestStage before=quests.SendStage;
        if(!quests.AdvanceSend(fight,sceneStep)){Open(Page.Play);return;}
        SaveQuest(before,quests.SendStage);
        if(quests.Send==SendStep.Battle){StartWillowBattle(Encounter.Whirlpool(quests.TotalXp,fight.Health));return;}
        if(quests.Send==SendStep.Complete){sceneStep=SendStep.Complete;line=0;Open(Page.Send);return;}
        V dir=(quests.Send==SendStep.Dock?OldPier.Launch:quests.SendTarget)-motor.Position;
        motor.Yaw=motor.Facing=Mathf.Atan2(dir.x,dir.z);
        Open(Page.Play);
        RefreshHero();
        Tell(SendGoal());
    }
    void SendInput(bool esc,bool next)
    {
        if(esc || Pressed(sendClose)){Open(Page.Play);return;}
        AnimateSend();
        if((next || Pressed(sendNext) || Input.GetKeyDown(KeyCode.Space)) && ReadyToContinue)ConfirmSend();
    }
    void AnimateSend()
    {
        SyncSend();
        SendCamera();
        if(sceneStep==SendStep.Seal && LastLine)
        {
            int beat=pageTime>2.49f?4:pageTime>1.86f?3:pageTime>1.26f?2:pageTime>.66f?1:0;
            if(beat>inkBeat){inkBeat=beat;feedback.SealBeat(beat==4);}
        }
    }
    static readonly string[] sendAction={"의뢰 수락","팽이 챙기기","꽃신 챙기기","물살귀와 전투","다시 도전","아이들 데리러 가기","함께 출발","붉은 실 살펴보기","보상 받기","대화 끝내기"};
    void DrawSend(StoryCanvas s)
    {
        if(TurningPage || WritingName)
        {
            ShowTornPage(s);
            if(WritingName || pageTime<.89f)return;
        }
        Speech p=Lines[line];
        bool done=sceneStep==SendStep.Complete;
        if(PierScene)
        {
            for(int j=0;j<16;j++)
                s.Box(new Rect(-2000,431+j*10,5300,10),new Color(.007f,.021f,.039f,j*.057f));
            s.Box(new Rect(-2000,591,5300,1200),new Color(.007f,.021f,.039f,.93f));
            s.Text(640,517,21,p.who,amber,true,true);
            s.Box(new Rect(452,517,100,1),amber);
            s.Box(new Rect(728,517,100,1),amber);
            s.Text(640,557,25,p.a,paper,true,true);
            s.Text(640,596,25,p.b,paper,true,true);
            Button(s,sendClose,Application.isMobilePlatform?"닫기":"Esc   닫기",paper);
            if(ReadyToContinue)
                Button(s,sendNext,(Application.isMobilePlatform?"":"F   ")+(LastLine?sendAction[(int)sceneStep]:sceneStep==SendStep.Seal?(line==0?"뒤집어 보기":"등불 비추기"):"다음"),amber);
            return;
        }
        s.Round(new Rect(405,22,470,53),14,inkBlue);
        s.Text(640,49,23,done?"마지막 배웅   ·   의뢰 완료":"마지막 배웅     "+(line+1)+" / "+Lines.Length,amber,true,true);
        s.Round(new Rect(87,438,1106,230),22,inkBlue);
        s.Text(126,474,23,p.who,amber,false,true);
        s.Text(126,514,23,p.a,paper);
        s.Text(126,550,23,p.b,paper);
        if(sceneStep==SendStep.Offer || done)
            s.Text(300,615,19,(done?"획득   ":"보상   ")+"경험치 "+FerryQuests.SendXp+"   ·   체력 물약 "+FerryQuests.SendPotions+"개",jade);
        Button(s,sendClose,Application.isMobilePlatform?"닫기":"Esc   닫기",paper);
        if(ReadyToContinue)
            Button(s,sendNext,(Application.isMobilePlatform?"":"F   ")+(LastLine?sendAction[(int)sceneStep]:sceneStep==SendStep.Seal?(line==0?"뒤집어 보기":"등불 비추기"):"다음"),amber);

    }
    bool EndSurge()
    {
        if(fight.State!=ActionState.Cleared)return false;
        SaveBook();
        int hp=fight.Health;
        Scene(true);
        fight.Health=hp;
        motor.Position=new V(-4.55f,0,52.13f);
        motor.Yaw=motor.Facing=Mathf.PI;
        fight.LightLantern(true);
        RefreshHero();
        arrivalFade=.75f;
        Tell("물살귀를 물리쳤어요. 아이들 엄마가 나타났어요.");
        return true;
    }

}
