using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    LedgerStep reading;
    int verse;
    bool LedgerTalk => page==Page.Ledger;
    bool LedgerOffer => quests.LedgerOpen && quests.Ledger==LedgerStep.Offer;
    bool AtValeGate => quests.LedgerOpen && !LedgerOffer && !motor.Willow && village && !fight.Trial &&
        fight.Pursuers==0 && (motor.Position-(motor.Vale?MistVale.Exit:MistVale.Gate)).Length<2.52f;
    static readonly Speech[][] ledgerLines={
        new[]{
            new Speech(HeroName,"주모님, 이 종이 좀 봐 주세요.","옛 나루터에서 돌아온 배에 붉은 실로 매여 있었어요."),
            new Speech("주모","이 붉은 실… 소하야, 혹시 여기에 글씨가 보였니?","잠깐, 네 등불로 한 번 비춰 보렴."),
            new Speech(HeroName,"여기, 제 이름 밑에 ‘죽은 자의 명부’라고 적혀 있어요."),
            new Speech("주모","저승사자가 사람을 데리러 올 때 들고 다니는 책이야.","이 붉은 실로 장마다 꿰매지. 거기서 한 장을 떼어 냈구나."),
            new Speech(HeroName,"그런데 저는 살아 있잖아요. 주모님, 왜 손을 떠세요?"),
            new Speech("주모","그날도 네 손이 이렇게 차가웠는데…","아니다. 솔재 숲을 지나 안개골로 가 보렴."),
            new Speech("주모","등불을 켜면 월령 어른 댁으로 가는 길이 보여.","그분께 이 종이를 보여 드리겠니?")},
        new[]{
            new Speech("월령","많이 컸구나. 이리 와 봐라."),
            new Speech(HeroName,"저를 아세요? 전 어르신을 뵌 기억이 없는데요."),
            new Speech("월령","그럴 테지. 네가 자다가도 물에 빠졌다며 울었거든.","내가 잠시 잊게 해 준다는 게… 벌써 열두 해가 흘렀구나."),
            new Speech("월령","등불을 좀 가까이 대 보렴. 이름 아래, 저기."),
            new Speech(HeroName,"일곱 살… 익사?","제가 여기서 죽었다고요?"),
            new Speech("월령","이름에 먹을 덧칠한 자국이 있구나. 누군가 네 이름을 지웠어.","그런데 등불을 대니 글씨가 다시 올라오네."),
            new Speech(HeroName,"주모님이 말씀하신 붉은 실도 보여요.","어? 실 끝이 서낭당 쪽으로 이어져 있어요."),
            new Speech("월령","명부지기가 널 찾고 있구나. 놈은 가짜 명부로 사람 눈을 속여.","등불에 붉은 실이 보이는 게 진짜란다. 잊지 마라."),
            new Speech("월령","그날을 직접 보고 싶으냐? 네 물건 세 가지가 여기 남아 있다.","동쪽 폐가에서 붉은 댕기부터 찾아보렴."),
            new Speech("월령","강가의 무덤귀가 가져간 버선도 찾아야 해.","마지막으로 서낭당에서 깨진 등불 조각을 챙겨 오너라.")},
        new[]{
            new Speech(HeroName,"매듭이 두 개네. 내가 자꾸 댕기를 풀고 다녀서 누가 매일 아침…"),
            new Speech("어린 소하","잠깐만요! 저도 같이 가요!"),
            new Speech(HeroName,"강가에 누가 서 있었어. 내가 그 사람을 따라 뛰어갔어.")},
        new[]{
            new Speech(HeroName,"작은 버선 한 짝이야. 발뒤꿈치에 모래가 잔뜩 들었어."),
            new Speech("물속에서 들려오는 목소리","나 여기 있다. 이리 좀 보거라."),
            new Speech(HeroName,"발밑이 푹 꺼졌어. 숨을 못 쉬겠는데…","이상하게 저 목소리만 또렷하게 들렸어.")},
        new[]{
            new Speech(HeroName,"깨진 등불 조각이네. 내 등불에 난 금이랑 딱 맞아."),
            new Speech("낯선 사내","소하야, 눈 떠. 이 손을 잡아.","무슨 일이 있어도 등불을 놓치면 안 된다."),
            new Speech(HeroName,"검은 도포를 입은 사람이 내 손을 잡았어.","그런데… 종이에 있던 붉은 실이 왜 내 손목에…?"),
            new Speech("명부지기","윤소하. 열두 해나 걸렸구나. 네 이름을 도로 적을 때가 됐다."),
            new Speech(HeroName,"내 이름을 지운 게 그 사내였어? 그래서 날 데려가지 못한 거야?"),
            new Speech("명부지기","마지막 획을 긋는 순간, 네 숨도 끊어진다."),
            new Speech(HeroName,"등불에 붉은 실이 보이는 책… 가까이 가서 그 명부를 찢어야 해!")},
        new[]{new Speech(HeroName,"이번엔 내 이름을 다 쓰게 두지 않겠어.","붉은 실이 이어진 명부부터 찾아야 해.")},
        new[]{
            new Speech("월령","실이 끊기고 나니 네 손에 온기가 돌아왔구나."),
            new Speech(HeroName,"그때 제 손을 잡아 준 사람이 있었어요. 어르신도 보셨어요?"),
            new Speech("월령","그래. 그 사내가 널 강에서 건져 냈을 땐 이미 숨이 멎어 있었어."),
            new Speech(HeroName,"그럼… 지금 여기 있는 저는 뭔데요?"),
            new Speech("월령","그 사내는 저승사자였어. 널 데려가려는 줄 알았지.","그런데 붓을 들더니 명부에서 네 이름을 지워 버리더구나."),
            new Speech("월령","그 사내가 네 손에 등불을 쥐여 주자 네가 물을 토했어.","그제야 널 안고 한참을 울었단다."),
            new Speech(HeroName,"이 등불이요? 열두 해 동안 제가 들고 다닌 이걸…","그분은 왜 저를 살려 주셨을까요?"),
            new Speech("월령","나도 몰라. 등불을 두고 유천역으로 가는 뒷모습만 봤어."),
            new Speech(HeroName,"그럼 제가 직접 가서 여쭤볼게요. 유천역은 어디에 있죠?"),
            new Speech("월령","소하야. 유천역은 열두 해 전에 사라졌어.","네가 다시 숨을 쉬기 시작한 바로 그날 밤에.")},
        new[]{new Speech(HeroName,"주모님한테 유천역 얘길 여쭤봐야겠어.","잠깐, 누가 월령 어르신을 부르는데?")}
    };
    static readonly string[] ledgerActions={"의뢰 수락","기억 찾기","댕기 챙기기","버선 챙기기","명부지기와 전투","다시 도전","보상 받기","대화 끝내기"};
    Speech[] LedgerLines=>ledgerLines[(int)reading];
    bool Flashback=>LedgerTalk && verse==1 && reading>=LedgerStep.Ribbon && reading<=LedgerStep.Shard;
    string LedgerGoal()
    {
        if(quests.TempleOpen)return TempleGoal();
        if(quests.StationOpen)return StationGoal();
        if(quests.MissingOpen)return MissingGoal();
        if(quests.Across)return OldPier.BeyondBank(motor.Position)?"물길을 따라 버들마을로 돌아가기":"선착장에서 배 타고 주막으로";
        if(LedgerOffer)return "주모에게 찢어진 종이 보여주기";
        if(!motor.Vale)return "솔재 숲 끝에서 안개골로 이동";
        if(fight.Trial)return fight.Sealed?(fight.PageSeen?"붉은 실로 묶인 명부 파괴":"등불로 진짜 명부 찾기"):"서낭당의 명부지기 처치";
        if(!fight.LanternLit)return "등불을 켜고 숨은 길 찾기";
        switch(quests.Ledger)
        {
            case LedgerStep.Elder:return "오솔길 끝 월령과 대화";
            case LedgerStep.Ribbon:return "폐가의 붉은 댕기 조사   0/3";
            case LedgerStep.Stocking:return fight.Mobs[0].Hp>0?"강가의 무덤귀 처치   1/3":"강가의 버선 조사   1/3";
            case LedgerStep.Shard:return "서낭당 등불 조각 조사   2/3";
            case LedgerStep.Trial:return "서낭당에서 명부지기와 재대결";
            case LedgerStep.Return:return "월령에게 세 가지 물건 전달";
            default:return "완료";
        }
    }
    void EnterVale(bool trial,bool retry=false)
    {
        bool lit=fight.LanternLit;
        quests.InTemple=quests.OnRoad=false;quests.InVale=true;
        village=true;
        inspectKeeper=portrait=false;
        V at=trial?MistVale.Court+new V(0,0,3.2f):MistVale.Exit-new V(0,0,3);
        fight=Encounter.ValeFight(quests.TotalXp,at,retry?0:fight.Health,trial,trial?UnityEngine.Random.Range(0,3):0);
        fight.LightLantern(!trial && lit);
        quests.RestoreLost(fight);
        noticeTime=0;
        Open(Page.Play);RefreshHero();SaveBook();
    }
    void LeaveVale()
    {
        quests.InTemple=quests.OnRoad=false;quests.InVale=false;
        int hp=fight.Health;
        Scene(true);
        if(hp>0)fight.Health=hp;
        motor.Position=MistVale.Gate+new V(0,0,3.1f);
        motor.Facing=motor.Yaw=0;
        SaveBook();RefreshHero();
    }
    void VisitLedger()
    {
        if(AtValeGate){if(motor.Vale)LeaveVale();else EnterVale(false);return;}
        if(!quests.AtLedger(fight))return;
        if(motor.Vale && !fight.LanternLit){ToggleLantern();RefreshHero();return;}
        if(quests.Ledger==LedgerStep.Stocking && fight.Mobs[0].Hp>0){Tell("먼저 강가의 무덤귀를 물리치세요.");return;}
        reading=quests.Ledger;verse=0;
        Open(Page.Ledger);
    }
    void ConfirmLedger()
    {
        if(!LedgerTalk)return;
        if(verse+1<LedgerLines.Length)
        {
            verse++;pageTime=0;Follow();
            if(memoryVoice)memoryVoice.Stop();
            if(Flashback && reading==LedgerStep.Stocking)
            {
                if(!memoryVoice)
                {
                    memoryVoice=new GameObject("물속의 목소리").AddComponent<AudioSource>();
                    memoryVoice.transform.SetParent(transform,false);
                    memoryVoice.playOnAwake=false;
                    memoryVoice.loop=false;
                    memoryVoice.clip=Resources.Load<AudioClip>("FatherCall1");
                    memoryVoice.volume=.62f;
                    memoryVoice.pitch=.92f;
                    memoryVoice.gameObject.AddComponent<AudioLowPassFilter>().cutoffFrequency=1360;
                }
                memoryVoice.mute=feedback.Muted;
                memoryVoice.PlayDelayed(.71f);
            }
            return;
        }
        if(reading==LedgerStep.Complete){Open(Page.Play);return;}
        if(reading==LedgerStep.Trial){EnterVale(true);return;}
        QuestStage before=quests.LedgerStage;
        if(!quests.AdvanceLedger(fight,reading)){Open(Page.Play);return;}
        SaveQuest(before,quests.LedgerStage);
        if(quests.Ledger==LedgerStep.Trial){EnterVale(true);return;}
        if(quests.Ledger==LedgerStep.Complete){reading=LedgerStep.Complete;verse=0;Open(Page.Ledger);return;}
        V dir=(motor.Vale?quests.LedgerTarget:MistVale.Gate)-motor.Position;
        motor.Yaw=motor.Facing=Mathf.Atan2(dir.x,dir.z);
        Open(Page.Play);RefreshHero();Tell(LedgerGoal());
    }
    void LedgerInput(bool close,bool next)
    {
        if(close || Pressed(sendClose)){Open(reading==LedgerStep.Offer?Page.Menu:Page.Play);return;}
        if((next || Pressed(sendNext) || Input.GetKeyDown(KeyCode.Space)) && (!Flashback || pageTime>.72f))ConfirmLedger();
        else {SyncVale();LedgerCamera();}
    }
    AudioSource memoryVoice;
    // Recurring memory heading stays visible even when the water changes the colour grade.
    void MemoryHeading(StoryCanvas s,string place)
    {
        var brown=new Color(.091f,.055f,.037f,.91f);
        Color line=new Color(.87f,.675f,.404f,.82f);
        s.Round(new Rect(440,17,400,85),12,brown);
        s.Box(new Rect(464,20,352,1),line);
        s.Box(new Rect(464,98,352,1),line);
        s.Text(640,47,28,"회상  ·  열두 해 전",new Color(1,.846f,.563f),true,true);
        s.Text(640,80,18,place,paper,true);
        for(int sign=-1;sign<=1;sign+=2)
        {
            s.Box(new Rect(640+sign*151-26,79,52,1),line);
            s.Box(new Rect(640+sign*123-2,77,5,5),line);
        }
    }
    void DrawLedger(StoryCanvas s)
    {
        var p=LedgerLines[verse];
        bool done=reading==LedgerStep.Complete;
        if(Flashback)MemoryHeading(s,"유천역 강가");
        else
        {
            s.Round(new Rect(399,20,482,53),12,inkBlue);
            s.Text(640,46,23,done?"죽은 자의 명부   ·   의뢰 완료":
                "죽은 자의 명부    "+(verse+1)+" / "+LedgerLines.Length,amber,true,true);
        }
        if(reading==LedgerStep.Elder && verse==4)
        {
            s.Round(new Rect(380,93,520,316),12,brass);
            s.Round(new Rect(382,95,516,312),11,dusk);
            BrushName(s,pageTime,483);
            s.Box(new Rect(557,135,1,224),brass);
            string[] labels={"나이","사인","장소"};
            string[] values={"일곱 살","익사","유천역 인근 강가"};
            for(int i=0;i<3;i++)
            {
                s.Text(590,178+i*70,19,labels[i],amber);
                s.Text(663,178+i*70,22,values[i],paper,false,true);
            }
        }
        s.Round(new Rect(87,438,1106,230),22,inkBlue);
        s.Text(126,474,23,p.who,amber,false,true);
        s.Text(126,514,23,p.a,paper);
        s.Text(126,550,23,p.b,paper);
        if(reading==LedgerStep.Offer || reading>=LedgerStep.Return)
            s.Text(300,615,19,(done?"획득   ":"보상   ")+"경험치 "+FerryQuests.LedgerXp+"   ·   체력 물약 "+FerryQuests.LedgerPotions+"개",jade);
        Button(s,sendClose,(Application.isMobilePlatform?"":"Esc   ")+(reading==LedgerStep.Offer?"다른 의뢰":"닫기"),paper);
        Button(s,sendNext,(Application.isMobilePlatform?"":"F   ")+(verse==LedgerLines.Length-1?ledgerActions[(int)reading]:"다음"),amber);
    }
    void DrawVale(StoryCanvas s)
    {
        if(motor.Garden){DrawDreamField(s);return;}
        if(motor.WolhaVillage){DrawMoonField(s);return;}
        if(motor.Temple){DrawTempleField(s);return;}
        if(motor.Road){DrawRoad(s);return;}
        if(!fight.Trial && motor.Position.z> -145.5f && fight.Pursuers==0)
        {
            var gate=World(MistVale.Checkpoint)+Vector3.up*2.49f;
            var screen=cam.WorldToViewportPoint(gate);
            if((motor.Position-MistVale.Checkpoint).Length<8.9f && screen.z>0 && screen.x>.04f && screen.x<.96f)
            {
                var p=s.Project(gate);
                float x=Mathf.Clamp(p.x,185,1095),y=Mathf.Clamp(p.y,143,502);
                var plate=new Rect(x-161,y-26,322,52);
                s.Round(plate,8,brass);
                s.Round(Inset(plate,1.5f),7,inkBlue);
                Diamond(s,x-139,y,5,amber);Diamond(s,x+139,y,5,amber);
                s.Text(x,y,22,"Part2 업데이트 예정",amber,true,true);
            }
            return;
        }
        string tip="안개골";
        if(!fight.Trial && (motor.Position-MistVale.Checkpoint).Length<22)
            Mark(s,new V(9,0,-145),1.84f,"북쪽 샛길",jade);
        if(fight.Trial)
        {
            var boss=fight.Mobs[0];
            tip=fight.Sealed?"사망 선고   "+fight.Sentence.ToString("0.0")+"초"+(fight.PageInReach?"   ·   명부  "+fight.Mobs[1].Hp+" / "+Encounter.SealHp:""):
                fight.Veiled?"분신 출현":null;
            if(fight.Mirage>0 && !fight.Veiled)Mark(s,boss.Position,3.62f,"본체",jade);
            if(fight.Sealed)
            {
                float u=1-fight.Sentence/fight.SentenceLength;
                s.Box(new Rect(502,138,276,4),inkBlue);
                s.Box(new Rect(502,138,276*(1-u),4),new Color(.98f,.21f,.12f));
                s.Round(new Rect(48,248,68,146),5,new Color(.12f,.016f,.028f,.86f));
                s.Box(new Rect(53,252,58,2),brass);
                s.Box(new Rect(53,388,58,2),brass);
                BrushName(s,u*1.33f,82,258,.65f);
                if(fight.PageSeen)Mark(s,fight.Mobs[1].Position,2.34f,"진짜 명부",amber);
            }
        }
        else
        {
            if(fight.Slow>0)tip="처녀귀의 저주   ·   이동 속도 감소";
            if(quests.Ledger!=LedgerStep.Complete && fight.LanternLit)
                Mark(s,quests.LedgerTarget,2.1f,quests.Ledger==LedgerStep.Elder?"월령  !":quests.Ledger==LedgerStep.Return?"월령  ?":
                    quests.Ledger==LedgerStep.Ribbon?"붉은 댕기":quests.Ledger==LedgerStep.Stocking?"강가":"서낭당",amber);
            if((motor.Position-MistVale.Exit).Length<10 || quests.Station==StationStep.Complete)
                Mark(s,MistVale.Exit,2,"솔재 숲",jade);
            DrawMoonRoute(s);
            if(quests.TempleOpen)DrawTempleRoute(s);
            if(quests.StationOpen)DrawStationField(s);
            else if(quests.MissingOpen)DrawMissingField(s);
            for(int i=0;i<4;i++)if(fight.Lives(i))Mark(s,fight.Mobs[i].Position,i==3?2.64f:2.21f,MistVale.Names[i],paper);
            if(AtValeGate || quests.AtLedger(fight))
                Button(s,interact,(Application.isMobilePlatform?"":"F   ")+(AtValeGate?"솔재 숲으로":!fight.LanternLit?"등불 켜기":
                    quests.Ledger==LedgerStep.Elder || quests.Ledger==LedgerStep.Return?"월령과 대화":quests.Ledger==LedgerStep.Trial?"다시 도전":"기억 조사"),amber);
        }
        if(EnemyBanner(s,fight.Trial || fight.Slow>0?tip:null))return;
        s.Round(new Rect(432,25,416,52),12,inkBlue);
        s.Text(640,51,20,tip,fight.Sealed?amber:paper,true);
    }
}
