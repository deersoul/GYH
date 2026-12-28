using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    bool WitnessTalk=>page==Page.Witness;
    bool AtWetBoards=>village && quests.NearWitness(fight,true);
    bool InnRoute=>quests.WitnessPier(fight);
    bool sailingHome;
    float arrivalFade;
    QuestStage witnessScene;
    const int SupperStart=1,SetAside=2,AtDoor=3,StillWaiting=4,Dozing=5,Promise=6,Dawn=7;
    const int SupperEnd=Dawn,LedgerPage=Dawn+2,SignedPage=LedgerPage+3;
    bool RememberSupper=>WitnessTalk && witnessScene==QuestStage.Ready && verse>=SupperStart && verse<=SupperEnd;
    bool RememberWharf=>WitnessTalk && witnessScene==QuestStage.Accepted;
    bool ShowingTestimony=>WitnessTalk && (witnessScene==QuestStage.Complete || witnessScene==QuestStage.Ready && verse==SignedPage);
    static readonly Speech[] witnessIntro={
        new Speech("주모","소하야! 옷이 왜 이렇게 젖었어? 어서 들어와. 불부터 쬐자."),
        new Speech(HeroName,"주모님. 전에 제 손이 그날도 이렇게 차가웠다고 하셨죠.","열두 해 전, 제가 강에서 돌아온 날 말이에요."),
        new Speech("주모","…기억이 났구나. 월령 어른이 네가 밤마다 물에 빠지는 꿈을 꾼다고 하셨어.","내가 얘길 꺼냈다가 또 그럴까 봐, 그땐 말을 못 했어."),
        new Speech(HeroName,"누군가 아버지가 그날 밤 제 혼을 유천역에 숨겼다고 거짓말을 했어요.","주모님, 제가 그날 여기 있었다는 걸 증명해 주실 수 있어요?"),
        new Speech("주모","그날 널 업고 여기까지 온 게 나야. 내 두 눈으로 봤어.","나루 왼쪽 난간에서 네가 내 손을 잡았거든."),
        new Speech("주모","난 그날 쓴 장부를 찾아볼게. 넌 등불을 들고 거기 한번 다녀오렴.","네가 내게 뭘 부탁했는지 기억나면, 돌아와서 말해 줄래?")};
    static readonly Speech[] witnessWharf={
        new Speech(HeroName,"젖은 발자국이 여기서 끊겼어. 발이 참 작네…"),
        new Speech("주모의 목소리","소하야! 윤소하! 얘야, 내 목소리 들리니?"),
        new Speech("어린 소하","네! 저 여기 있어요!"),
        new Speech(HeroName,"아버지가 문 앞에서 그랬지. 누가 이름을 부르면 크게 대답하라고.","그때 내 이름을 부른 사람이 주모님이었구나."),
        new Speech("주모의 목소리","됐다, 이제 됐어. 자, 업혀. 집에 가서 따뜻한 것 좀 먹자."),
        new Speech("어린 소하","아주머니… 저, 밥 한 그릇만 더 주시면 안 돼요?"),
        new Speech(HeroName,"맞아. 한 그릇 더 달라고 했어. 아직 한 술도 뜨기 전이었는데.")};
    static Speech SupperPromise()=>new Speech("어린 소하","그럼… 아버지 오시면 꼭 깨워 주세요.","저 밥 잘 먹었다고… 제가 말씀드릴래요.");
    static readonly Speech[] witnessReport={
        new Speech(HeroName,"주모님, 생각났어요. 제가 밥을 한 그릇 더 달라고 했죠?"),
        new Speech("주모","천천히 먹어, 소하야. 다 먹으면 또 떠 줄 테니까."),
        new Speech("어린 소하","아니에요. 이건 아버지 거예요.","여기 앉으시면 저랑 같이 먹을 수 있잖아요."),
        new Speech("어린 소하","…아버지?"),
        new Speech("주모","바람에 문이 좀 흔들렸나 보다.","이리 와. 아주머니한테 기대서 조금만 자자."),
        SupperPromise(),
        new Speech("주모","그래. 약속할게.","아버지 오시면 네가 먼저 말씀드려."),
        new Speech("주모","네가 잠든 뒤에도 저 그릇은 못 치우겠더라.","금방이라도 문이 열릴 것 같아서, 식을 때마다 다시 데웠어."),
        new Speech("주모","날이 밝아서야 장부를 덮었지. 봐, 그날 내가 적어 둔 거야."),
        new Speech(HeroName,"죽 두 그릇. 윤소하, 일곱 살. 한 그릇은 아버지 몫…","여기엔 제 이름이 남아 있었네요."),
        new Speech("주모","네가 깨어난 건 월령 어른이 보셨고, 네가 대답하고 밥 먹은 건 내가 봤어.","누가 물어도 똑같이 말할 수 있어. 이 장에 내가 직접 써 줄게."),
        new Speech(HeroName,"고맙습니다. 아버지가 가장 궁금해하셨던 게 제가 그날 저녁을 먹었는지였어요.","이제야 대답해 드릴 수 있겠어요."),
        new Speech("주모","여기, 내 손도장도 찍었다. 이걸 재판소에 가져가렴.","소하야, 다음엔 아버지랑 같이 와. 이번엔 두 그릇 다 따뜻할 때 먹자.")};
    static readonly Speech[] witnessRepeat={new Speech("주모","그날 장부에 쓴 대로야. 네가 돌아온 걸 내가 봤어.")};
    Speech[] WitnessLines=>witnessScene==QuestStage.Available?witnessIntro:witnessScene==QuestStage.Accepted?witnessWharf:
        witnessScene==QuestStage.Ready?witnessReport:witnessRepeat;
    static readonly string witnessPay="경험치 +"+FerryQuests.WitnessXp+"   ·   체력 물약 "+FerryQuests.WitnessPotions+"개   ·   엽전 "+FerryQuests.WitnessCoins+"개";
    string WitnessGoal()
    {
        if(quests.HasTestimony)return "주모의 증언서 획득";
        if(motor.TribunalHall)return "재판소 입구로 돌아가기";
        if(motor.Beyond)return quests.Witness==QuestStage.Available?"무진의 배로 주막 나루에 가기":"무진의 배로 이승에 돌아가기";
        if(motor.Temple)return "폐사찰 입구에서 안개골로";
        if(motor.Road)return "북쪽 숲길 입구에서 안개골로";
        if(motor.Vale)return "솔재 숲을 지나 주막으로";
        if(motor.Willow)return "배를 타고 주막으로 돌아가기";
        if(quests.Witness==QuestStage.Accepted)return "등불로 나루 왼쪽 발자국 조사";
        return quests.Witness==QuestStage.Ready?"주모와 그날 장부 확인하기":"주막에서 주모와 대화하기";
    }
    void LandAtInn()
    {
        int health=fight.Health;
        quests.InBeyond=quests.InTribunal=quests.InTemple=quests.OnRoad=quests.InVale=false;
        Scene(true);
        fight.Health=health;
        motor.Position=new V(0,0,-7.8f);
        FaceWitness(FerryQuests.Inn);
        arrivalFade=.75f;SaveBook();Tell("이승   ·   나루 주막");
    }
    void FaceWitness(V p)
    {
        V d=p-motor.Position;
        motor.Yaw=motor.Facing=Mathf.Atan2(d.x,d.z);RefreshHero();
    }
    void VisitWitness(bool boards)
    {
        if(!quests.NearWitness(fight,boards))return;
        if(boards && !fight.LanternLit){ToggleLantern();RefreshHero();return;}
        if(!boards && quests.Witness==QuestStage.Accepted)
        {Open(Page.Play);FaceWitness(FerryQuests.WetBoards);Tell(WitnessGoal());return;}
        witnessScene=quests.Witness;verse=0;noticeTime=0;Open(Page.Witness);
    }
    void AdvanceWitnessStory()
    {
        if(!WitnessTalk)return;
        if(verse+1<WitnessLines.Length){verse++;pageTime=0;Follow();return;}
        bool advanced=quests.AdvanceWitness(fight,witnessScene);
        Open(Page.Play);
        if(!advanced){RefreshHero();return;}
        SaveQuest(witnessScene,quests.Witness);
        if(quests.HasTestimony){Tell("주모의 증언서 획득   ·   경험치 +"+FerryQuests.WitnessXp);return;}
        FaceWitness(quests.Witness==QuestStage.Accepted?FerryQuests.WetBoards:FerryQuests.Inn);
        Tell(WitnessGoal());
    }
    void WitnessInput(bool cancel,bool next)
    {
        if(cancel || Pressed(sendClose)){Open(Page.Play);RefreshHero();}
        else if(next || Pressed(sendNext))AdvanceWitnessStory();
        else {SyncWitness();WitnessCamera();}
    }
    void DrawWitness(StoryCanvas s)
    {
        var line=WitnessLines[verse];
        bool last=verse==WitnessLines.Length-1;
        bool ledger=witnessScene==QuestStage.Ready && verse==LedgerPage;
        if(ShowingTestimony || ledger)DrawWitnessBook(s,ShowingTestimony);
        else if(RememberWharf)MemoryHeading(s,"주막 앞 나루");
        else if(RememberSupper)
        {
            s.Round(new Rect(38,26,262,72),12,new Color(.093f,.042f,.019f,.86f));
            s.Box(new Rect(56,29,226,1),amber);
            s.Text(169,50,21,"회상  ·  열두 해 전",amber,true,true);
            s.Text(169,79,17,verse==Dawn?"날이 밝을 무렵":"주막 안방",paper,true);
        }
        else
        {
            s.Round(new Rect(398,19,484,46),12,inkBlue);
            const string header="제3장";
            s.Text(640,42,21,header+"   ·   그날 밤의 증인      "+(verse+1)+" / "+WitnessLines.Length,amber,true,true);
        }
        if(RememberSupper)
        {
            s.Round(new Rect(87,506,1106,162),22,inkBlue);
            s.Text(126,534,23,line.who,amber,false,true);
            s.Text(264,534,23,line.a,paper);s.Text(264,570,23,line.b,paper);
        }
        else
        {
            s.Round(new Rect(87,438,1106,230),22,inkBlue);
            s.Text(126,474,23,line.who,amber,false,true);
            s.Text(126,514,23,line.a,paper);s.Text(126,550,23,line.b,paper);
        }
        if(last && witnessScene==QuestStage.Ready)s.Text(287,615,18,witnessPay,jade);
        Button(s,sendClose,(Application.isMobilePlatform?"":"Esc   ")+"닫기",paper);
        string action=last?(witnessScene==QuestStage.Available?"의뢰 수락":witnessScene==QuestStage.Accepted?"주모에게 돌아가기":
            witnessScene==QuestStage.Ready?"증언서와 보상 받기":"확인"):witnessScene==QuestStage.Ready && verse==LedgerPage-1?"장부 펼치기":
            witnessScene==QuestStage.Ready && verse==SignedPage-1?"증언서 확인":witnessScene==QuestStage.Ready && verse==SupperStart?"한 그릇 남겨 두기":"다음";
        Button(s,sendNext,(Application.isMobilePlatform?"":"F   ")+action,amber);
    }
    void DrawWitnessBook(StoryCanvas s,bool signed)
    {
        Color umber=new Color(.237f,.14f,.082f),red=new Color(.58f,.13f,.078f);
        s.Box(new Rect(-1500,-900,4280,2520),new Color(.024f,.022f,.034f,.74f));
        s.Round(new Rect(223,49,834,350),9,new Color(.32f,.125f,.075f));
        s.Round(new Rect(252,41,790,346),5,new Color(.991f,.911f,.75f),new Color(.844f,.68f,.47f));
        for(int i=0;i<7;i++)s.Round(new Rect(231,69+i*48,42,6),3,amber);
        for(int i=0;i<4;i++)s.Box(new Rect(304,138+i*57,681,1),new Color(.31f,.14f,.08f,.31f));
        s.Text(640,94,30,signed?"주모의 증언서":"나루 주막 장부",umber,true,true);
        s.Text(321,166,22,signed?"그날 밤, 나루에서 윤소하를 불렀습니다.":"열두 해 전     ·     강물이 불어난 밤",umber,false,true);
        s.Text(321,221,22,signed?"아이가 제 말에 대답했고, 제가 주막까지 업고 왔습니다.":"윤소하   일곱 살      /      흰죽 두 그릇",umber,false,true);
        s.Text(321,278,22,signed?"제 앞에서 따뜻한 죽 한 그릇을 다 먹었습니다.":"한 그릇은 아이가 먹음. 한 그릇은 아버지 몫.",umber,false,true);
        s.Text(321,344,21,signed?"위 일을 직접 보았습니다.    나루 주막 주모":"아버지가 오시면 아이를 깨워 줄 것.",red,false,true);
        if(!signed)return;
        if(!witnessPrint)witnessPrint=MakeWitnessPrint();
        red.a=Mathf.SmoothStep(.12f,1f,pageTime*2);
        s.Image(witnessPrint,new Rect(912,318,48,56),red,red);
    }

    Texture2D witnessPrint;
    static Texture2D MakeWitnessPrint()
    {
        // Sample a continuous ink impression so no radial seam opens at the base.
        const int w=192,h=224;
        var pixels=new Color32[w*h];
        var grain=new System.Random(127);
        for(int y=0;y<h;y++)
        for(int x=0;x<w;x++)
        {
            float v=(y+.5f-h*.5f)/102f;
            float u=((x+.5f-w*.5f)/85f-.14f*v)*(1+.07f*v);
            float edge=Mathf.Sqrt(u*u+v*v)+.012f*Mathf.Sin(11*u+5*v)+.009f*Mathf.Sin(13*v-7*u);
            if(edge>1.02f)continue;
            float dx=u+.12f+.18f*v-.07f*Mathf.Sin(5*v+u);
            float dy=v-.12f+.17f*Mathf.Sin(3*u+v)*Mathf.Sin(2*u);
            float ridge=Mathf.Sqrt(dx*dx+dy*dy*1.15f)+.016f*Mathf.Sin(8*u-4*v);
            float line=Mathf.Clamp01(.86f+1.33f*Mathf.Cos(54*ridge));
            float ink=(.23f+.77f*line)*(.8f+.2f*(float)grain.NextDouble());
            ink*=Mathf.Clamp01((1.02f-edge)*20);
            pixels[y*w+x]=new Color32(255,255,255,(byte)(255*ink));
        }
        var print=new Texture2D(w,h,TextureFormat.RGBA32,true){name="주모의 지장",wrapMode=TextureWrapMode.Clamp};
        print.SetPixels32(pixels);
        print.Apply(true,true);
        return print;
    }
}
