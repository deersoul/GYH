using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    bool MoonTalk=>page==Page.Wolha;
    bool AtMoon=>quests.MoonNear(fight);
    bool MoonExit=>motor.WolhaVillage && (motor.Position-Wolha.Exit).Length<1.87f;
    WolhaStep moonScene;
    int clue;
    const string MoonReward="경험치 +2200   ·   체력 물약 8개   ·   엽전 5개";
    static readonly Speech[] moonStart={
        new Speech("소하의 아버지","그날 낮에 네 이름을 봤다. 죽은 사람들 명부에 말이다."),
        new Speech(HeroName,"낮에요? 전 해가 다 지고 나서야 강가에 갔는데요."),
        new Speech("소하의 아버지","그래. 누군가 살아 있는 사람들 이름을 미리 적어 놨어.","한 사람씩 찾아가 봤지만, 내가 구한 건 너 하나였다."),
        new Speech(HeroName,"아버지, 그 명부가 아직 있어요. 서율이 가져왔어요.","지워진 이름들을 제가 찾아볼게요.")};
    static readonly Speech[] moonList={
        new Speech("서율","이것 좀 봐. 지워진 사람들 주소는 그대로 남았어. 전부 월하마을이야."),
        new Speech(HeroName,"저도 거기 살았어요? 전 나루터밖에 기억이 안 나요."),
        new Speech("서율","이 명부를 가져가. 안개골 서쪽 길로 가면 월하마을이 나와.","마을이 비어 있어도 등불을 켜 봐. 그날 일이 보일지도 몰라.")};
    static readonly Speech[][] moonPast={
        new[]{new Speech("빨래를 걷는 여인","소하야, 네 댕기 다 말랐다. 어머니 오시면 묶어 달라고 해."),
              new Speech(HeroName,"이 댕기… 끝에 꽃 한 송이가 수놓여 있어. 내 거야.")},
        new[]{new Speech("그네 옆의 아이","나도 그 아저씨한테 이름 말했어. 큰 붓 들고 다니는 아저씨 있잖아.","근데 이상해. 날 보기도 전에 벌써 내 이름을 쓰고 있었어."),
              new Speech(HeroName,"그 사람이 아이들 이름까지 받아 갔구나.")},
        new[]{new Speech("우물가의 여인","호적대장은 내가 당산나무 밑에 숨겨 놨어.","또 그 사람이 와도 절대 내주지 마."),
              new Speech(HeroName,"이 목소리… 어디서 들어 봤는데. 당산나무 밑을 찾아봐야겠어.")}};
    static readonly Speech[] moonBook={
        new Speech(HeroName,"나무뿌리 사이에 책이 있어. 월하마을 호적대장… 찾았다!"),
        new Speech("기록살귀","그 책은 두고 가라. 네 이름까지 다시 써 넣기 전에."),
        new Speech(HeroName,"당신이었어? 그날 사람들 이름을 적고 다닌 게.")};
    static readonly Speech[] moonEnd={
        new Speech(HeroName,"책 사이에 옥가락지가 끼어 있어. 안쪽에 이름이 새겨져 있네.","등불로 비추니까 명부에서 지워진 이름들도 읽을 수 있어."),
        new Speech(HeroName,"예순아홉 명. 그리고 일흔 번째가 나야.","그런데 내 이름 바로 위에… 이 이름은…"),
        new Speech(HeroName,"한서린… 옥가락지에 새겨진 이름이야. 아버지가 내 물건에 적어 주시던…","어머니 이름이라고 하셨어. 어머니도 여기 계셨던 거야?"),
        new Speech("낯익은 목소리","소하야."),
        new Speech("낯익은 목소리","우리 딸… 이렇게나 많이 컸구나."),
        new Speech(HeroName,"……어머니?")};
    Speech[] MoonLines=>moonScene==WolhaStep.Offer?moonStart:moonScene==WolhaStep.Scribe?moonList:
        moonScene==WolhaStep.Memories?moonPast[clue]:moonScene==WolhaStep.Book?moonBook:moonEnd;
    string MoonGoal()
    {
        var stage=quests.Moon;
        if(quests.HasJadeRing && motor.WolhaVillage)return DreamGoal();
        if(!motor.Vale)return motor.Willow?"나루 주막으로 돌아가기":"솔재 숲 끝에서 안개골로";
        if(motor.Temple)return motor.TribunalHall?"재판소에서 마을로":motor.Beyond?"저승 나루에서 배 타기":"폐사찰 입구에서 안개골로";
        if(stage<=WolhaStep.Scribe)return !motor.Road?"북쪽 숲길로 유천역에 가기":stage==WolhaStep.Offer?"아버지의 이야기 듣기":"서율에게 명부 받기";
        if(motor.Road)return "숲길 입구에서 안개골로";
        if(!motor.WolhaVillage)return "안개골 서쪽에서 월하마을로";
        if(stage==WolhaStep.Memories)return "등불로 기억 조사   "+Hollow.Count(quests.MoonMemories)+" / 3";
        if(stage==WolhaStep.Hunt)return "무명귀 처치   "+Hollow.Count(quests.LostNames)+" / 6";
        if(stage==WolhaStep.Duel)return "기록살귀 처치";
        return stage==WolhaStep.Book?"당산나무 아래 호적대장 찾기":"등불로 호적대장 확인하기";
    }
    void EnterMoon(bool retry=false,bool stay=false)
    {
        V here=motor.Position;
        quests.InGarden=false;
        quests.InVale=quests.InWolha=village=true;
        quests.InTemple=quests.OnRoad=quests.InBeyond=quests.InTribunal=false;
        portrait=inspectKeeper=false;noticeTime=0;
        fight=Encounter.MoonFight(quests,retry?0:fight.Health);
        if(stay){motor.Position=here;fight.LightLantern(true);}
        Open(Page.Play);
        if(quests.Moon==WolhaStep.Memories || quests.Moon==WolhaStep.Duel)RefreshHero();
        else FaceWitness(quests.MoonTarget(fight));
        SaveBook();
        arrivalFade=.54f;
    }
    void LeaveMoon()
    {
        quests.InWolha=false;
        EnterVale(false,fight.Finished);
        motor.Position=Wolha.Pass+new V(2.9f,0,0);FaceWitness(MistVale.Exit);
    }
    void VisitMoon()
    {
        if(!AtMoon)return;
        if(MoonExit){LeaveMoon();return;}
        if(!motor.Road && !motor.WolhaVillage){EnterMoon();return;}
        if(motor.WolhaVillage && !fight.LanternLit){ToggleLantern();RefreshHero();return;}
        moonScene=quests.Moon;verse=0;noticeTime=0;
        if(moonScene==WolhaStep.Memories)clue=Hollow.Nearest(Wolha.Clues,motor.Position,quests.MoonMemories);
        Open(Page.Wolha);
    }
    void MoonInput(bool esc,bool next)
    {
        if(esc || Pressed(sendClose))
        {
            if(moonScene==WolhaStep.Read)fight.LightLantern(true);
            Open(Page.Play);RefreshHero();return;
        }
        if(!next && !Pressed(sendNext)){Follow();return;}
        if(verse+1<MoonLines.Length)
        {
            verse++;pageTime=0;
            if(moonScene==WolhaStep.Read && verse==3)fight.LightLantern(false);
            Follow();return;
        }
        QuestStage before=quests.MoonStage;
        if(moonScene==WolhaStep.Read)fight.LightLantern(true);
        if(!quests.AdvanceMoon(fight,moonScene)){Open(Page.Play);RefreshHero();return;}
        SaveQuest(before,quests.MoonStage);
        if(quests.Moon==WolhaStep.Duel || quests.Moon==WolhaStep.Hunt)
            EnterMoon(false,quests.Moon==WolhaStep.Hunt);
        else
        {
            if(quests.HasJadeRing)fight.LightLantern(false);
            Open(Page.Play);
            FaceWitness(motor.Road && quests.Moon==WolhaStep.Memories?Yucheon.Exit:quests.HasJadeRing?DreamGarden.Scribe:quests.MoonTarget(fight));
        }
        Tell(quests.HasJadeRing?"월하의 옥가락지   ·   "+MoonReward:MoonGoal());
    }
    void MoonBattleEnd()
    {
        if(quests.Moon==WolhaStep.Read)
        {
            EnterMoon();Tell("당산나무 아래 호적대장이 빛나요.");
        }
        else if(quests.Moon==WolhaStep.Book)
        {
            FaceWitness(Wolha.Register);Tell(MoonGoal());
        }
    }
    void DrawMoonRoute(StoryCanvas s)
    {
        bool road=motor.Road;
        if(!quests.WolhaOpen || road!=(quests.Moon<=WolhaStep.Scribe) || fight.Pursuers>0)return;
        string label=!road?"월하마을":quests.Moon==WolhaStep.Offer?"아버지  !":"서율";
        Mark(s,quests.MoonTarget(fight),2.3f,label,amber);
        if(AtMoon)Button(s,interact,(Application.isMobilePlatform?"":"F   ")+(!road?"월하마을로 이동":quests.Moon==WolhaStep.Offer?"아버지와 대화":"명부 받기"),amber);
    }
    void DrawMoonField(StoryCanvas s)
    {
        string tip=fight.Veiled?"망각의 영역   "+fight.Mirage.ToString("0.0")+"초":fight.Blackout>0?"이름 지우기":null;
        if(EnemyBanner(s,tip))return;
        bool lit=fight.LanternLit;
        s.Round(new Rect(438,22,404,47),14,inkBlue);
        s.Text(640,46,20,lit?"월하마을   ·   열두 해 전":"월하마을   ·   현재",lit?amber:paper,true,true);
        if(quests.HasJadeRing)
        {
            bool offer=quests.Dream==DreamStep.Offer;
            Mark(s,quests.DreamTarget(fight),2.17f,offer?"서율  !":"북쪽 옛집",amber);
            if(AtDream)Button(s,interact,(Application.isMobilePlatform?"":"F   ")+(offer?"서율과 대화":"옛집으로"),amber);
        }
        if(quests.HasJadeRing || (motor.Position-Wolha.Exit).Length<4)Mark(s,Wolha.Exit,2.02f,"안개골",jade);
        string action=!lit?"등불 켜기":quests.Moon==WolhaStep.Memories?"기억 살펴보기":"호적대장 펼치기";
        if(quests.Moon==WolhaStep.Hunt)
        {
            for(int i=0;i<fight.Mobs.Length;i++)if(fight.Mobs[i].Hp>0)Mark(s,fight.Mobs[i].Position,2.25f,"무명귀",paper);
        }
        else if(quests.Moon==WolhaStep.Memories)
        {
            for(int i=0;i<3;i++)if((quests.MoonMemories&(1<<i))==0)
                Mark(s,Wolha.Clues[i],2.42f,lit?Wolha.Places[i]:"등불의 흔적",lit?amber:jade);
        }
        else if(!quests.HasJadeRing)Mark(s,Wolha.Register,1.54f,lit?"호적대장":"당산나무",amber);
        if(AtMoon)Button(s,interact,(Application.isMobilePlatform?"":"F   ")+(MoonExit?"안개골로":action),amber);
    }
    void DrawMoon(StoryCanvas s)
    {
        var line=MoonLines[verse];
        bool last=verse==MoonLines.Length-1,reading=moonScene==WolhaStep.Read;
        if(reading && verse>=3)
            s.Box(new Rect(-1500,-900,4280,2520),new Color(.008f,.019f,.041f,verse==3?Mathf.SmoothStep(.92f,.39f,pageTime/2):.37f));
        s.Round(new Rect(356,21,568,46),14,inkBlue);
        s.Text(640,44,21,"제4장   ·   일흔 번째 이름      "+(verse+1)+" / "+MoonLines.Length,amber,true,true);
        if(reading && verse<=2)DrawMoonRegister(s);
        s.Round(new Rect(87,438,1106,230),22,inkBlue);
        s.Text(126,474,23,line.who,amber,false,true);
        s.Text(126,514,23,line.a,paper);s.Text(126,550,23,line.b,paper);
        if(last && reading)s.Text(306,614,18,"희귀 장신구   ·   월하의 옥가락지",jade,false,true);
        if(last && moonScene==WolhaStep.Offer)s.Text(293,614,18,MoonReward,jade);
        string action=!last?"다음":reading?"보상 받기":moonScene==WolhaStep.Book?"전투 시작":moonScene==WolhaStep.Offer?"의뢰 수락":moonScene==WolhaStep.Scribe?"명부 받기":"기억 확인";
        Button(s,sendClose,(Application.isMobilePlatform?"":"Esc   ")+"닫기",paper);
        Button(s,sendNext,(Application.isMobilePlatform?"":"F   ")+action,amber);
    }
    void DrawMoonRegister(StoryCanvas s)
    {
        Color ink=new Color(.23f,.112f,.063f),red=new Color(.59f,.094f,.066f);
        s.Round(new Rect(274,96,732,317),10,new Color(.35f,.14f,.087f));
        s.Round(new Rect(286,87,708,316),6,new Color(.965f,.887f,.713f),amber);
        s.Text(640,135,29,"월하마을 호적대장",ink,true,true);
        for(int j=0;j<4;j++)
        {
            int y=198+54*j;
            s.Box(new Rect(342,y-28,596,1),new Color(.4f,.24f,.09f,.36f));
            s.Text(405,y,20,(67+j)+"",ink,true,true);
            s.Text(655,y,24,j==0?"박길수":j==1?"최복례":j==2 && verse==0?"번진 먹 자국":j==2?"한서린":"윤소하",j==2 && verse>0?red:ink,true,true);
            if(j==2 && verse==2)s.Text(854,y,21,"어머니",red,true,true);
        }
    }
}
