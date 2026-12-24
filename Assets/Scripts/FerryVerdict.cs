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
        new Speech("형벌지기","유천역의 죄수를 찾아왔다고? 열두 해 만에 처음이구나."),
        new Speech(HeroName,"그 사람이 제 아버지예요. 언제까지 거기 계셔야 하는지 알려 주세요."),
        new Speech("형벌지기","처음 여기 끌려왔을 때부터 내게 묻던 게 하나 있었다. 제 형량은 묻지도 않더구나."),
        new Speech(HeroName,"…뭘 물어보셨는데요?"),
        new Speech("형벌지기","내 관인이 찍힌 원본 뒤에 그자가 직접 써 놓았다.","거짓으로 베껴 쓴 것들 사이에서 내 관인을 알아볼 수 있다면 말이다.")};
    const int TurnSheet=6,Petition=8,AfterPetition=10;
    bool FathersPlea=>ReadingVerdict && quests.Verdict==VerdictStep.Scroll && verse>=Petition && verse<AfterPetition;
    static readonly Speech[] verdictLetter={
        new Speech(HeroName,"찾았어요. 유천역… 아버지 판결문이에요.","맨 아랫줄은 먹이 번져서 잘 안 보여요."),
        new Speech("서율","등불을 가까이 대 봐. …이상한데. 형벌은 딱 삼 년이야.","그런데 풀려나실 날에 누가 한 줄을 더 적었어."),
        new Speech(HeroName,"그날 밤 아이의 혼을 유천역에 숨겼다는 고발이 들어와… 석방을 보류한다?","그날 전 나루로 돌아왔어요. 아버지가 절 숨기긴 뭘 숨겨요."),
        new Speech("서율","저승문을 허락 없이 연 벌은 이미 다 치르셨어.","그런데 네 이름이 지워져서, 그날 네가 문을 나갔다는 기록도 없는 거야."),
        new Speech(HeroName,"그 거짓말 한 줄 때문에… 아홉 해를 더 갇혀 계신 거예요?"),
        new Speech("서율","그래. 누가 이런 고발을 했을까? 이름이 있어야 할 자리에 먹이 번져 있어.","잠깐만. 종이 뒤쪽에 뭐가 적혀 있어."),
        new Speech(HeroName,"이거… 아버지 글씨예요. 저한테 제 이름 쓰는 법을 가르쳐 주실 때도","이렇게 마지막 획을 길게 빼셨어요."),
        new Speech(HeroName,"아버지가 형벌지기한테 물어보신 게… 이거였구나."),
        new Speech("아버지","나리, 혹시 오늘은 나루에서 온 소식이 없습니까?"),
        new Speech("아버지","집에 잘 들어갔다고, 따뜻한 밥 한술 떴다고…","그 말만 전해 주시면 됩니다."),
        new Speech(HeroName,"아버지, 저 그날 무사히 도착했어요. 주모님이 따뜻한 죽도 끓여 주셨어요."),
        new Speech(HeroName,"그날은 저도 아버지가 오시면 꼭 말씀드리려고 했는데…","저녁 잘 먹었다고. 그 한마디 하려고 기다렸는데…"),
        new Speech("서율","소하야. 그날 밤 네가 유천역이 아니라 나루에 있었다는 걸 증명하자.","그때 널 직접 본 분의 증언이 있으면 그 고발이 거짓이란 걸 밝힐 수 있어."),
        new Speech(HeroName,"주모님을 만나러 갈게요. 그리고 이번엔 제가 직접 말씀드릴래요.","아버지, 저 그날 저녁 잘 먹었다고요.")};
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
        if(FathersPlea)
        {
            Vector3 focus=petitionFather.position+Vector3.up*1.185f;
            float push=Ease(0,3.6f,pageTime);
            cam.transform.position=focus+new Vector3(.97f,.071f,-1.14f)*(verse==Petition?1.24f-.19f*push:1.05f-.15f*push);
            cam.transform.LookAt(focus-Vector3.up*.074f);
            cam.fieldOfView=34;
            return;
        }
        bool intro=quests.Verdict==VerdictStep.Offer,duel=quests.Verdict==VerdictStep.Challenge;
        Vector3 point=intro?seoyul.position+Vector3.up*1.43f:duel?judge.position+Vector3.up*2.386f:
            verse>=AfterPetition?clerk.position+Vector3.up*1.39f:World(Tribunal.Desk)+Vector3.up*.9f;
        Vector3 offset=duel?new Vector3(-1.12f,.13f,4.34f):!intro && verse<AfterPetition?new Vector3(.75f,1.55f,1.25f):new Vector3(-.52f,.17f,2.35f);
        cam.transform.position=point+offset*(1-.065f*Mathf.SmoothStep(0,1,pageTime/4));
        cam.transform.LookAt(point);cam.fieldOfView=36;
    }
    void DrawVerdict(StoryCanvas s)
    {
        bool scroll=quests.Verdict==VerdictStep.Scroll,last=verse==VerdictLines.Length-1;
        if(FathersPlea)
        {
            s.Box(new Rect(-1500,-900,4280,2520),new Color(.41f,.21f,.065f,.16f));
            if(verse==Petition)s.Box(new Rect(-1500,-900,4280,2520),new Color(1,.87f,.64f,.86f*(1-Ease(0,.74f,pageTime))));
            s.Round(new Rect(450,21,380,54),12,new Color(.09f,.047f,.02f,.81f));
            s.Text(640,48,23,"회상   ·   열두 해 전의 재판소",amber,true,true);
        }
        else if(scroll && verse<AfterPetition+2)DrawJudgement(s);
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
        float opening=verse==0?Ease(0,.72f,pageTime):verse==TurnSheet?Ease(.1f,.64f,pageTime):1;
        float half=18+385*opening;
        float left=640-half,right=640+half;
        Color dark=new Color(.21f,.116f,.085f),red=new Color(.57f,.128f,.08f),edge=new Color(.6f,.33f,.14f);
        s.Box(new Rect(-1500,-900,4280,2520),new Color(.013f,.022f,.037f,.72f));
        s.Round(new Rect(left-4,52,2*half+13,356),9,new Color(0,0,0,.48f));
        s.Round(new Rect(left,45,2*half,354),9,new Color(.99f,.895f,.7f),new Color(.83f,.674f,.436f));
        for(int i=0;i<45;i++)
        {
            float x=left+i*half*2/45;
            s.Box(new Rect(x,45,half*2/45,354),new Color(.44f,.21f,.066f,.067f+.051f*Mathf.Sin(i*.87f)));
        }
        for(int i=0;i<2;i++)
        {
            float x=i==0?left-30:right-1;
            s.Round(new Rect(x+5,23,24,398),6,dark);
            s.Round(new Rect(x,39,34,366),5,edge,dark);
            s.Box(new Rect(x+9,40,4,364),new Color(1,.78f,.44f,.48f));
            for(int j=0;j<2;j++)s.Box(new Rect(x,53+329*j,34,9),amber);
            if(opening<1)continue;
            s.Box(new Rect(262,66+309*i,756,2),edge);
            s.Box(new Rect(269,73+295*i,742,1),edge);
            s.Box(new Rect(269+741*i,73,1,296),edge);
            s.Box(new Rect(262+754*i,66,2,311),edge);
        }
        if(opening<1)return;
        for(int i=0;i<50;i++)s.Box(new Rect(265+15*i,69,1,305),new Color(.45f,.22f,.1f,.047f));
        if(back)
        {
            s.Text(640,120,21,"판결문 뒷면    ·    아버지의 글씨",red,true,true);
            Color writing=dark;
            if(verse==TurnSheet)writing.a=Ease(.58f,1.06f,pageTime);
            s.Text(640,190,30,"아이가 무사히 집에 닿았는지",writing,true,true);
            if(verse==TurnSheet)writing.a=Ease(.96f,1.58f,pageTime);
            s.Text(640,237,30,"그것만이라도 알려 주십시오.",writing,true,true);
            Color slow=dark;slow.a=verse==TurnSheet?Ease(1.48f,2.39f,pageTime):1;
            s.Text(640,306,27,"저녁도 못 먹이고 보낸 게 마음에 걸립니다.",slow,true,true);
            if(verse>=AfterPetition)
            {
                float fall=verse==AfterPetition?Ease(.34f,1.76f,pageTime):1;
                if(fall<=0)return;
                for(int i=0;i<4;i++)
                {
                    float r=(11+3*i)*fall;
                    s.Round(new Rect(814-r,239-r,r*2,r*2),r,new Color(.52f,.26f,.102f,.074f*fall));
                }
            }
            return;
        }
        s.Text(640,112,34,"판   결   문",dark,true,true);
        s.Box(new Rect(314,153,652,1),edge);
        s.Text(311,194,22,"죄목",red,false,true);s.Text(455,194,23,"허락 없이 저승문을 연 죄",dark,false,true);
        s.Text(311,243,22,"형벌",red,false,true);s.Text(455,243,23,"유천역에 삼 년간 구금한다.",dark,false,true);
        s.Text(798,243,20,"형기 만료",red,false,true);
        Color hidden=red;hidden.a=verse==0?.055f:verse==1?Mathf.SmoothStep(.08f,1,pageTime/1.1f):1;
        s.Text(311,299,22,"추가 기록",hidden,false,true);
        s.Text(455,299,23,"그날 밤 아이의 혼을 유천역에 숨겼다는",hidden,false,true);
        s.Text(455,336,23,"고발이 들어와 석방을 보류한다.",hidden,false,true);
        if(verse>=5)
        {
            s.Text(784,336,17,"고발인",hidden,false,true);
            for(int n=0;n<12;n++)
            {
                float r=3+8*Mathf.Abs(Mathf.Sin(n*4));
                s.Round(new Rect(846+5*n,331+4*Mathf.Cos(n*2)-r*.54f,1.8f*r,1.4f*r),r*.67f,new Color(.074f,.046f,.054f,.74f));
            }
        }
        s.Round(new Rect(898,82,68,58),4,red);
        s.Text(932,111,20,"관인",paper,true,true);
    }
}
