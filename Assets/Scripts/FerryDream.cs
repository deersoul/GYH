using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    bool DreamTalk=>page==Page.Dream;
    bool AtDream=>quests.DreamNear(fight);
    bool GardenExit=>motor.Garden && (motor.Position-DreamGarden.Exit).Length<1.9f;
    DreamStep dreamScene;
    AudioSource lullaby;
    bool replaySong;
    const string DreamReward="경험치 +2500   ·   체력 물약 10개   ·   엽전 5개";
    const string Seorin="한서린";
    static readonly Speech[][] dreamLines={
        new[]{
            new Speech(HeroName,"서율, 방금 그 자장가 들었어요? 어머니가 불러 주시던 노래예요."),
            new Speech(HeroName,"먼 길 돌아 지친 발을, 엄마 품에 쉬어 가게…","여기까지 부르시면 꼭 제 발을 양손으로 감싸 주셨어요."),
            new Speech("서율","잠깐, 소하야. 여기선 네 기억을 훔쳐서 흉내 내는 귀신도 있어."),
            new Speech(HeroName,"사당에서도 그런 귀신을 만났어. 그런데 이 가락지 좀 봐.","저쪽으로 갈수록 따뜻해져. 나, 저 길을 알아."),
            new Speech("서율","북쪽 돌담길 끝에 집이 한 채 있어. 같이 가자.","등불을 비춰 보면 누가 널 불렀는지 알 수 있을 거야.")},
        new[]{
            new Speech("어린 소하","엄마! 신발이 또 바뀌었어. 오른쪽이 어느 쪽이야?"),
            new Speech(Seorin,"두 발을 나란히 모아 봐. 자, 꽃 두 송이가 마주 보지? 그럼 맞게 신은 거야."),
            new Speech(HeroName,"그래서 늘 꽃이 안쪽에 있었구나. 어머니가 직접 수놓아 주신 거였어.")},
        new[]{
            new Speech("어린 소하","아야! 엄마, 살살 빗어 줘."),
            new Speech(Seorin,"아이고, 미안해라. 어디서 이렇게 잔뜩 엉켜 왔어?"),
            new Speech("어린 소하","엄마한테 줄 꽃 따다가 그랬지. 자, 눈 감아 봐."),
            new Speech(HeroName,"매화 한 송이… 그날 어머니 머리에 내가 꽂아 드렸어.")},
        new[]{
            new Speech("어린 소하","엄마, 나는 엄마보다 오래 살 거야."),
            new Speech(Seorin,"그래? 그럼 엄마가 할머니 되면 우리 소하가 밥도 해 줄 거야?"),
            new Speech("어린 소하","응! 머리도 빗겨 주고, 잠이 안 오면 자장가도 불러 줄게."),
            new Speech(Seorin,"그럼 엄마는 참 좋겠다. 우리 딸 다 클 때까지 꼭 살아야겠네."),
            new Speech(HeroName,"……약속했잖아요.")},
        null,
        new[]{
            new Speech("어머니의 목소리","우리 소하, 발이 시리겠네. 이리 와. 엄마가 꽃신 신겨 줄게."),
            new Speech("어머니의 목소리","자, 꽃이 바깥으로 보이게. 이제 눈 감고 엄마랑 여기서 살자."),
            new Speech(HeroName,"…틀렸어. 두 송이가 서로 마주 봐야 해.","내가 자꾸 거꾸로 신으니까, 어머니가 일부러 그렇게 수놓으셨어."),
            new Speech("식몽귀","그런 것까지 기억하니? 그럼 네가 제일 아끼는 꿈부터 먹어야겠구나.")},
        null,
        new[]{
            new Speech(Seorin,"먼 길 돌아 지친 발을…"),
            new Speech(HeroName,"…엄마 품에 쉬어 가게."),
            new Speech(Seorin,"그래. 엄마가 여기까지 부르면 넌 꼭 자는 척을 했지.","발을 놓으면 금세 꼼지락거려서 다 알았는데."),
            new Speech(HeroName,"알고 계셨어요? 그럼 왜 매번 처음부터 다시 불러 주셨어요?"),
            new Speech(Seorin,"그야… 엄마도 네 발을 조금 더 쥐고 싶었으니까."),
            new Speech(HeroName,"…엄마."),
            new Speech(HeroName,"저, 아버지 모셔 왔어요. 혼자서 머리도 잘 묶고요.","엄마 만나면 잘 컸다고, 걱정하지 마시라고 하려고 했는데…"),
            new Speech(Seorin,"우리 딸, 이만큼 컸네. 엄마가 못 본 생일이 몇 번이니.","한 번도 옆에 못 있어 줘서 미안해."),
            new Speech(HeroName,"나 사실은… 엄마가 너무 보고 싶었어.","오늘은 그냥 나 좀 안아 줘."),
            new Speech(HeroName,"…엄마? 왜 손이 그냥 지나가요?"),
            new Speech(Seorin,"여기 있는 건 엄마가 이 집에 남긴 기억이야.","이렇게 얼굴을 보고도 우리 딸 한 번을 못 안아 주네."),
            new Speech(HeroName,"그럼 잠깐만 눈 감아 봐요. 나 어릴 때 베개에 누워서 약속했잖아요.","엄마가 잠이 안 오면 내가 불러 주기로."),
            new Speech(HeroName,"먼 길 돌아 지친 발을, 내 품에 쉬어 가게…"),
            new Speech(Seorin,"…참 좋다. 우리 소하가 불러 주니까.","엄마, 이제야 좀 잠이 올 것 같아."),
            new Speech(HeroName,"엄마, 가락지가 따뜻해졌어요. 꼭 그때 엄마 손 같아."),
            new Speech(Seorin,"소하야. 이 은비녀도 네가 가져가렴.","네가 따다 준 매화가 시드는 게 아까워서, 그 꽃을 본떠 만들었어."),
            new Speech("서율","그 비녀 안쪽에 새겨진 건 저승 기록관의 인장인데… 기록관님?"),
            new Speech(Seorin,"오랜만이구나, 서율아. 내 딸 곁을 지켜 줬구나."),
            new Speech("서율","소하야. 열두 해 전 명부 한 권을 들고 사라진 기록관이 있어.","그분이 한서린… 네 어머니야."),
            new Speech(HeroName,"그럼 그날 아버지보다 먼저 명부를 보신 거예요?"),
            new Speech(Seorin,"그래. 네가 그날 일을 아버지 탓으로만 기억할까 봐 꼭 말해 주고 싶었어.","소하야, 그날 밤 예순아홉 사람의 이름을 명부에서 지운 건…"),
            new Speech(Seorin,"바로 나란다.")}
    };
    Speech[] DreamLines=>dreamLines[(int)dreamScene];
    bool Recalling=>DreamTalk && dreamScene>=DreamStep.Shoes && dreamScene<=DreamStep.Pillow;
    bool Meeting=>DreamTalk && dreamScene==DreamStep.Mother;
    void MixLullaby(ref float target)
    {
        bool call=MoonTalk && moonScene==WolhaStep.Read && verse>=3;
        bool song=call || motor.WolhaVillage && quests.HasJadeRing && quests.Dream==DreamStep.Offer || SnowTalk || page==Page.Finale || DreamTalk && dreamScene!=DreamStep.Call || motor.Garden && (replaySong || quests.Dream==DreamStep.Mother);
        if(song && !lullaby)
        {
            lullaby=gameObject.AddComponent<AudioSource>();
            lullaby.playOnAwake=false;lullaby.loop=true;lullaby.volume=0;
            lullaby.clip=Resources.Load<AudioClip>("Lullaby");
        }
        if(!lullaby)return;
        if(song || lullaby.volume>.03f)target=0;
        lullaby.mute=score.mute;
        if(song && !lullaby.isPlaying)lullaby.Play();
        bool silence=Meeting && (verse==9 || verse==DreamLines.Length-1);
        lullaby.volume=Mathf.MoveTowards(lullaby.volume,song && !silence?(call && verse==3?.19f:.48f):0,Time.unscaledDeltaTime*(silence?1.1f:.39f));
        if(!song && lullaby.volume==0 && lullaby.isPlaying)lullaby.Stop();
    }
    string DreamGoal()
    {
        if(quests.SilverPin)return SnowGoal();
        if(quests.Dream==DreamStep.Offer)return "당산나무 옆 서율과 대화";
        if(!motor.Garden)return "북쪽 돌담길로 옛집에 가기";
        if(quests.Dream<=DreamStep.Pillow)return "등불로 "+DreamGarden.Objects[(int)quests.Dream-1]+" 살펴보기";
        if(quests.Dream==DreamStep.Hunt)return "몽귀 처치   "+Hollow.Count(quests.Nightmares)+" / 6";
        if(quests.Dream==DreamStep.Duel)return "식몽귀 처치";
        return quests.Dream==DreamStep.Call?"매화나무에서 목소리 확인":"매화나무 아래 어머니 만나기";
    }
    void EnterGarden(bool retry=false,bool stay=false)
    {
        V here=motor.Position;
        village=quests.InVale=quests.InGarden=true;
        quests.InWolha=quests.InTemple=quests.OnRoad=quests.InBeyond=quests.InTribunal=false;
        portrait=inspectKeeper=false;noticeTime=0;replaySong=false;
        fight=Encounter.GardenFight(quests,retry?0:fight.Health);
        if(stay)motor.Position=here;
        deerStartle=0;
        Open(Page.Play);FaceWitness(quests.SilverPin?quests.SnowTarget:quests.DreamTarget(fight));SaveBook();
        if(fight.DreamLord)motor.Yaw=motor.Facing=Mathf.PI;
        arrivalFade=.58f;
    }
    void LeaveGarden()
    {
        replaySong=false;EnterMoon(fight.Finished);
        motor.Position=DreamGarden.Path+new V(0,0,2.93f);FaceWitness(Wolha.Exit);
    }
    void VisitDream()
    {
        if(!AtDream)return;
        if(GardenExit){LeaveGarden();return;}
        if(motor.WolhaVillage && quests.Dream!=DreamStep.Offer){EnterGarden();return;}
        if(quests.SilverPin){replaySong=!replaySong;Tell(replaySong?"월하의 자장가":"자장가 재생을 멈췄어요.");return;}
        if(motor.Garden && !fight.LanternLit){ToggleLantern();RefreshHero();return;}
        dreamScene=quests.Dream;verse=0;noticeTime=0;
        if(dreamScene==DreamStep.Mother)
        {
            motor.Position=DreamGarden.Plum+new V(-.45f,0,1.93f);motor.Facing=2.61f;
        }
        Open(Page.Dream);RefreshHero();
    }
    void DreamInput(bool esc,bool next)
    {
        if(esc || Pressed(sendClose)){Open(Page.Play);RefreshHero();return;}
        if(!next && !Pressed(sendNext)){Follow();return;}
        if(verse+1<DreamLines.Length){verse++;pageTime=0;Follow();return;}
        QuestStage before=quests.DreamStage;
        if(!quests.AdvanceDream(fight,dreamScene)){Open(Page.Play);RefreshHero();return;}
        SaveQuest(before,quests.DreamStage);
        // Keep the pin and its rewards distinct from the final bond.
        if(quests.SilverPin)
        {
            fight.LightLantern(false);
            Open(Page.Play);arrivalFade=.65f;
            FaceWitness(quests.SnowTarget);
            Tell("은비녀 획득   ·   매화나무 아래 서율과 대화");
            return;
        }
        if(quests.Dream==DreamStep.Duel || quests.Dream==DreamStep.Hunt)EnterGarden(false,quests.Dream==DreamStep.Hunt);
        else
        {
            Open(Page.Play);
            FaceWitness(quests.DreamTarget(fight));
        }
        Tell(DreamGoal());
    }

    bool finaleReplay;
    bool CanReplayFinale=>page==Page.Play && motor.Garden && quests.HasSeolhwa && !GardenExit && AtDream;
    static readonly Rect reviewEnding=new Rect(475,501,330,57);
    void BeginFinale(bool replay)
    {
        if(!quests.HasSeolhwa || (replay && !CanReplayFinale))return;
        finaleReplay=replay;
        Open(Page.Finale);
        cam.cullingMask=0;
    }
    static readonly Rect exploreAgain=new Rect(142,510,322,61);
    const float FinaleReady=2.3f;
    void FinaleInput(bool key)
    {
        if(pageTime<FinaleReady || !(key || Pressed(exploreAgain)))return;
        cam.cullingMask=cameraLayers;
        Open(Page.Play);
        arrivalFade=.8f;
        if(finaleReplay)return;
        FaceWitness(DreamGarden.Exit);
        Tell("백록 정령 설화와 동행   ·   경험치 +2700");
    }
    void DrawFinale(StoryCanvas s)
    {
        Rect full=CoverRect(s);
        river.Draw(full,false,pageTime);
        s.Image(Texture2D.whiteTexture,full,new Color(.002f,.012f,.035f,.86f),new Color(.008f,.036f,.067f,.11f));
        const float x=303;
        s.Text(x,172,75,"귀야행",new Color(1,.91f,.73f),true,true);
        s.Text(x,257,26,"제1부   끝",amber,true,true);
        for(int side=-1;side<=1;side+=2)
        {
            float edge=x+side*83;
            Diamond(s,edge,257,4,amber);
            s.Box(new Rect(side<0?edge-101:edge,256.5f,101,1),new Color(.92f,.71f,.39f,.68f));
        }
        float reveal=Mathf.SmoothStep(0,1,(pageTime-.84f)/.94f);
        s.Text(x,347,24,"그날, 누가 소하의 이름을 적었을까?",new Color(.97f,.937f,.854f,reveal),true,true);
        s.Text(x,411,31,"Part 2 업데이트 예정",new Color(1,.799f,.49f,Mathf.SmoothStep(0,1,(pageTime-1.45f)/.8f)),true,true);
        if(pageTime>=FinaleReady)FrontButton(s,exploreAgain,"계속 탐험하기",false);
        if(pageTime<1.2f)s.Box(full,new Color(.008f,.019f,.041f,1-Mathf.SmoothStep(0,1,pageTime/1.2f)));
    }
    void DreamBattleEnd()
    {
        if(quests.Dream==DreamStep.Mother)EnterGarden();
        else FaceWitness(DreamGarden.Plum);
        Tell(DreamGoal());
    }
    void DrawDreamField(StoryCanvas s)
    {
        if(EnemyBanner(s,fight.Veiled?"거짓 목소리   "+fight.Mirage.ToString("0.0")+"초":fight.Slow>0?"악몽의 안개":fight.SleepEcho>0?"악몽의 잔상":fight.DreamFury?"광폭화":fight.Nightmare?"깨어나지 못하는 꿈":null))return;
        bool lit=fight.LanternLit;
        s.Round(new Rect(438,22,404,47),14,inkBlue);
        s.Text(640,46,20,motor.Position.z> -540?"월하마을   ·   북쪽 돌담길":"월하마을   ·   소하의 옛집",lit?amber:paper,true,true);
        if(quests.SilverPin || (motor.Position-DreamGarden.Exit).Length<8)Mark(s,DreamGarden.Exit,2,"월하마을",jade);
        if(quests.SilverPin && !quests.HasSeolhwa){DrawSnowField(s);return;}
        if(quests.Dream==DreamStep.Hunt)
        {
            for(int i=0;i<fight.Mobs.Length;i++)if(fight.Mobs[i].Hp>0)Mark(s,fight.Mobs[i].Position,2.41f,"몽귀",paper);
            return;
        }
        string label=quests.SilverPin?"자장가":!lit?"등불의 흔적":quests.Dream<=DreamStep.Pillow?
            DreamGarden.Objects[(int)quests.Dream-1]:quests.Dream==DreamStep.Mother?"어머니":"매화나무";
        Mark(s,quests.DreamTarget(fight),1.76f,label,amber);
        string verb=GardenExit?"월하마을로":quests.SilverPin?(replaySong?"자장가 멈추기":"자장가 듣기"):!lit?"등불 켜기":quests.Dream==DreamStep.Mother?"어머니와 대화":"살펴보기";
        if(CanReplayFinale)Button(s,reviewEnding,(Application.isMobilePlatform?"":"Y   ")+"엔딩 다시 보기",paper);
        if(AtDream)Button(s,interact,(Application.isMobilePlatform?"":"F   ")+verb,amber);
    }
    void DrawDream(StoryCanvas s)
    {
        var line=DreamLines[verse];
        bool last=verse==DreamLines.Length-1;
        if(Meeting && last)s.Box(new Rect(-1500,-900,4280,2520),new Color(.008f,.019f,.041f,Mathf.SmoothStep(0,1,pageTime/1.68f)));
        if(Recalling)MemoryHeading(s,"옛집  ·  "+DreamGarden.Objects[(int)dreamScene-1]);
        else
        {
            s.Round(new Rect(356,21,568,46),14,inkBlue);
            s.Text(640,44,21,"제4장   ·   어머니의 자장가",amber,true,true);
        }
        s.Round(new Rect(87,438,1106,230),22,inkBlue);
        s.Text(126,474,23,line.who,amber,false,true);
        s.Text(126,514,23,line.a,paper);s.Text(126,550,23,line.b,paper);
        if(last && Meeting)s.Text(299,614,18,DreamReward,jade);
        if(last && dreamScene==DreamStep.Offer)s.Text(293,614,18,DreamReward,jade);
        string action=!last?"다음":Meeting?"보상 받기":dreamScene==DreamStep.Call?"전투 시작":dreamScene==DreamStep.Offer?"의뢰 수락":"기억 확인";
        Button(s,sendClose,(Application.isMobilePlatform?"":"Esc   ")+"닫기",paper);
        Button(s,sendNext,(Application.isMobilePlatform?"":"F   ")+action,amber);
    }
}
