using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    bool SnowTalk=>page==Page.Snow;
    bool AtSnow=>quests.NearSnow(fight);
    bool ShyDeer=>motor.Garden && quests.SilverPin && quests.Befriending;
    bool DeerOffer=>motor.Garden && quests.SilverPin && quests.Snow==SnowStep.Offer;
    SnowStep snowScene;
    float deerStartle;
    static readonly string[] snowActions={"의뢰 수락","발자국 확인","댕기 줍기","산딸기 따기","산딸기 건네기","이마 쓰다듬기","설화와 함께 가기"};
    static readonly Speech[][] snowLines={
        new[]{
            new Speech(HeroName,"잠깐만요, 어머니! 왜 그 사람들 이름을 지우셨어요?"),
            new Speech("서율","기억은 여기까지인가 봐. 소하야, 네 비녀 좀 봐.","매화가 새겨진 쪽에서 빛이 나는데?"),
            new Speech(HeroName,"나무 아래에도 같은 빛이 있어. 이건… 사슴 발자국이잖아."),
            new Speech("서율","등불을 켜고 따라가 보자. 네 어머니가 기르던 흰 사슴일지도 몰라.")},
        new[]{
            new Speech(HeroName,"발굽 자국이 두 갈래로 갈라져 있어. 여기 매화 꽃잎도 떨어져 있고.","어머니 비녀에 새겨진 꽃이랑 똑같아.")},
        new[]{
            new Speech(HeroName,"빨간 댕기 끝에 작은 방울이 달렸네. 안쪽에 글씨가 있어.","‘설화’. 맞아, 어릴 때 내가 지어 준 이름이야.")},
        new[]{
            new Speech(HeroName,"산딸기를 먹다 말고 갔구나. 몇 알만 따 가야지."),
            new Speech("서율","저기 돌담 옆에 있어. 불빛에 놀라겠어.","등불을 끄고 천천히 걸어가 봐.")},
        new[]{
            new Speech(HeroName,"설화야, 나 기억나? 손바닥에 올려 줄게. 천천히 먹어."),
            new Speech(HeroName,"간지러워! 너 아직도 산딸기부터 골라 먹는구나.")},
        new[]{
            new Speech(HeroName,"왜 그래? …아, 이마를 긁어 달라고?"),
            new Speech(HeroName,"어릴 때 내가 울면 꼭 이렇게 네가 먼저 다가왔어.","나 혼자 남은 줄 알았는데. 너도 날 기다렸구나.")},
        new[]{
            new Speech(HeroName,"자, 네 방울도 다시 달아 줄게. 이제 잃어버리면 안 돼."),
            new Speech("서율","소하야, 들어 봐. 방울에서 목소리가 나."),
            new Speech(Seorin,"소하야. 넌 어릴 때도 길을 잃으면 설화 방울 소리부터 찾았지?"),
            new Speech(Seorin,"그날 밤, 아직 살아 있는 사람들의 이름이 명부에 적혀 있었어.","그대로 두면 날이 밝기도 전에 저승사자들이 데려갈 참이었단다."),
            new Speech(Seorin,"그래서 엄마가 지웠어. 그 사람들한테 내일을 돌려주고 싶었거든."),
            new Speech(HeroName,"그럼… 그 사람들은 어디에 있어요?"),
            new Speech(Seorin,"설화가 맨 처음 지운 이름의 주인을 알아. 그 아이를 찾아가렴.","그리고 소하야. 그날 네 이름을 적은 사람이 누군지 꼭 물어보렴."),
            new Speech(HeroName,"설화야, 이번엔 내가 너랑 같이 갈게. 우리 집에 들렀다가 가자.","너 좋아하는 산딸기도 더 챙기고.")}
    };

    string SnowGoal()
    {
        if(quests.HasSeolhwa)return "설화와 함께 자유 탐험";
        if(!motor.Garden)return motor.WolhaVillage?"북쪽 돌담길로 옛집에 가기":"월하마을 옛집으로 돌아가기";
        if(DeerOffer)return "매화나무 아래 서율과 대화";
        if(quests.ReadingTracks)return fight.LanternLit?"은빛 발자국 조사   "+((int)quests.Snow-1)+" / 3":"등불로 발자국 찾기";
        if(fight.LanternLit)return "등불 끄고 설화에게 다가가기";
        if(quests.Snow==SnowStep.Feed)return Application.isMobilePlatform?"천천히 다가가 산딸기 주기":"Shift로 걸어가 산딸기 주기";
        return snowActions[(int)quests.Snow];
    }

    void VisitSnow()
    {
        if(!AtSnow)return;
        if(quests.ReadingTracks && !fight.LanternLit){ToggleLantern();RefreshHero();return;}
        if(quests.Befriending)
        {
            if(fight.LanternLit){ToggleLantern();RefreshHero();return;}
            if(deerStartle>0 || motor.Speed>Movement.Walk+.12f){Tell("잠시 멈춰서 설화를 기다려 주세요.");return;}
        }
        snowScene=quests.Snow;
        verse=0;noticeTime=0;
        Open(Page.Snow);
    }

    void SnowInput(bool cancel,bool next)
    {
        if(cancel || Pressed(sendClose)){Open(Page.Play);return;}
        if(!next && !Pressed(sendNext)){Follow();return;}
        if(verse+1<snowLines[(int)snowScene].Length)
        {
            verse++;pageTime=0;Follow();
            if(snowScene==SnowStep.Bell && verse==1)RingBell(snowChime);
            return;
        }
        QuestStage before=quests.SnowStage;
        if(!quests.AdvanceSnow(fight,snowScene)){Open(Page.Play);return;}
        SaveQuest(before,quests.SnowStage);
        if(quests.HasSeolhwa){BeginFinale(false);return;}
        Open(Page.Play);
        if(!quests.Befriending || quests.Snow==SnowStep.Feed)FaceWitness(quests.SnowTarget);
        Tell(quests.SnowBond>0?"설화 친밀도   "+quests.SnowBond+" / 3":SnowGoal());
    }

    void DrawSnow(StoryCanvas s)
    {
        var lines=snowLines[(int)snowScene];
        var line=lines[verse];
        bool last=verse==lines.Length-1;
        s.Round(new Rect(356,21,568,46),14,inkBlue);
        s.Text(640,44,21,"제4장   ·   "+FerryQuests.SnowTitle,amber,true,true);
        s.Round(new Rect(87,438,1106,230),22,inkBlue);
        s.Text(126,474,23,line.who,amber,false,true);
        s.Text(126,514,23,line.a,paper);s.Text(126,550,23,line.b,paper);
        if(last && (snowScene==SnowStep.Bell || snowScene==SnowStep.Offer))
            s.Text(304,614,19,"백록 정령 설화   ·   경험치 +2700",jade);
        else if(quests.Befriending)SnowBondBar(s,304,612);
        Button(s,sendClose,(Application.isMobilePlatform?"":"Esc   ")+"닫기",paper);
        Button(s,sendNext,(Application.isMobilePlatform?"":"F   ")+(last?snowActions[(int)snowScene]:"다음"),amber);
    }
    void SnowBondBar(StoryCanvas s,float x,float y)
    {
        s.Text(x,y,19,"설화   ·   친밀도",paper);
        for(int j=0;j<3;j++)
        {
            Diamond(s,x+159+29*j,y,9,amber);
            Diamond(s,x+159+29*j,y,6,j<quests.SnowBond?jade:inkBlue);
        }
        s.Text(x+244,y,18,quests.SnowBond+" / 3",jade);
    }
    void DrawSnowField(StoryCanvas s)
    {
        if(quests.Befriending)
        {
            s.Round(new Rect(482,80,316,43),14,inkBlue);
            SnowBondBar(s,499,101);
        }
        if(DeerOffer)Mark(s,quests.SnowTarget,2.1f,"서율  !",amber);
        else if(quests.Befriending)Mark(s,deerStartle>0?quests.SnowTarget+new V(-1.35f,0,3.1f)*Mathf.Sin(Mathf.PI*deerStartle/2.85f):quests.SnowTarget,1.82f,"설화",jade);
        else if(fight.LanternLit)Mark(s,quests.SnowTarget,.82f,"은빛 발자국",jade);
        if(AtSnow && deerStartle<=0)
        {
            string verb=DeerOffer?"서율과 대화":quests.ReadingTracks&&!fight.LanternLit?"등불 켜기":
                quests.Befriending&&fight.LanternLit?"등불 끄기":snowActions[(int)quests.Snow];
            Button(s,interact,(Application.isMobilePlatform?"":"F   ")+verb,amber);
        }
        else if(AtDream && !GardenExit)Button(s,interact,(Application.isMobilePlatform?"":"F   ")+(replaySong?"자장가 멈추기":"자장가 듣기"),amber);
        else if(GardenExit)Button(s,interact,(Application.isMobilePlatform?"":"F   ")+"월하마을로",amber);
    }
}
