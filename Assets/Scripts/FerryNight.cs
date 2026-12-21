using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    bool NightOffer=>page==Page.NightOffer;
    bool OnRiver=>page==Page.NightBoat;
    bool AtNight=>quests.AtNightPier(fight);
    bool PaidTrip=>quests.Night==QuestStage.Complete;
    NightVoyage voyage;
    Transform nightBank,templeGround;
    AudioSource father;
    readonly AudioClip[] calls=new AudioClip[NightVoyage.Words.Length];
    int lastCall=-1;
    static readonly Rect cancelNight=new Rect(1068,664,174,48);
    static readonly Rect faceAhead=new Rect(648,580,322,66),turnBack=new Rect(310,580,291,66);
    static readonly Speech[] nightIntro={
        new Speech("무진","이제 출발해도 되겠나? 물안개가 끼면 뒤에서 누가 자네를 부를 거야."),
        new Speech(HeroName,"아버지가 제 이름을 불러도 돌아보지 말라는 말씀이죠?"),
        new Speech("무진","그래. 이 강은 자네가 가장 듣고 싶은 목소리로 말을 걸거든.","등불을 꼭 쥐고 앞만 보게. 내가 저쪽 나루까지 데려다주지.")};
    string NightGoal()
    {
        if(quests.NamesOpen)return NamesGoal();
        if(quests.Across)return OldPier.BeyondBank(motor.Position)?"물길을 따라 버들마을로":"배 타고 주막으로 돌아가기";
        if(!motor.Vale)return "솔재 숲 끝에서 안개골로 이동";
        if(motor.Road)return "북쪽 숲길 입구에서 안개골로";
        if(!motor.Temple)return fight.LanternLit?"안개골 북서쪽 폐사찰로 이동":"등불 켜고 폐사찰로 이동";
        return "무진의 배에 올라 저승으로";
    }
    void DrawNightPier(StoryCanvas s)
    {
        if(motor.Beyond){DrawNamesField(s);return;}
        else if(PaidTrip && !AtNight && motor.Position.z> -277)Mark(s,Ruins.Exit,1.8f,"안개골",jade);
        else Mark(s,SpiritShore.Mujin,2.68f,PaidTrip?"저승행":"무진  !",amber);
        if(AtNight)Button(s,interact,(Application.isMobilePlatform?"":"F   ")+(PaidTrip?"배 타기":"무진과 대화"),amber);
    }
    void DrawNightOffer(StoryCanvas s)
    {
        bool ferry=PaidTrip;
        var line=InnRoute?new Speech("무진","그날 밤 자네를 업고 간 주모를 만나러 가나?","오늘은 주막 앞 나루까지 데려다주지. 뱃삯은 됐네."):ferry?new Speech("무진",motor.Beyond?"황천 나루로 돌아가겠나?":"다시 저승 나루로 가겠나?","뱃삯은 이미 받았으니 걱정 말게."):nightIntro[verse];
        s.Round(new Rect(395,20,490,50),12,inkBlue);
        s.Text(640,45,22,ferry?"무진의 나룻배":"제3장   ·   "+FerryQuests.NightTitle,amber,true,true);
        s.Round(new Rect(87,438,1106,230),22,inkBlue);
        s.Text(126,474,23,line.who,amber,false,true);
        s.Text(126,514,23,line.a,paper);
        s.Text(126,550,23,line.b,paper);
        if(!ferry)s.Text(296,615,18,"보상   경험치 "+FerryQuests.NightXp+"   ·   체력 물약 "+FerryQuests.NightPotions+"개",jade);
        if(InnRoute)Button(s,tieOnce,(Application.isMobilePlatform?"":"2   ")+"황천 나루로",paper);
        string action=InnRoute?"주막 나루로":!ferry && verse+1<nightIntro.Length?"다음":
            quests.Night==QuestStage.Available?"의뢰 수락 후 승선":"배 타기";
        Button(s,sendClose,(Application.isMobilePlatform?"":"Esc   ")+"닫기",paper);
        Button(s,sendNext,(Application.isMobilePlatform?"":"F   ")+action,amber);
    }
    void ConfirmNight(bool ordinary=false)
    {
        if(!NightOffer)return;
        if(!PaidTrip && verse+1<nightIntro.Length){verse++;pageTime=0;return;}
        var before=quests.Night;
        if(!quests.StartNight(fight)){Open(Page.Play);return;}
        sailingHome=InnRoute && !ordinary;
        if(!PaidTrip && !father)
        {
            father=gameObject.AddComponent<AudioSource>();
            father.playOnAwake=false;father.spatialBlend=0;father.volume=.92f;
            for(int i=0;i<calls.Length;i++)calls[i]=Resources.Load<AudioClip>("FatherCall"+i);
        }
        if(before!=quests.Night)SaveQuest(before,quests.Night);
        voyage=new NightVoyage();
        lastCall=-1;
        Open(Page.NightBoat);PoseNight(0);
    }
    void SyncCall()
    {
        if(!father || PaidTrip)return;
        father.mute=feedback.Muted;
        int id=voyage.Call;
        if(id==lastCall)return;
        lastCall=id;
        if(id<0)return;
        father.panStereo=id==0?-.35f:id==1?.32f:0;
        father.clip=calls[id];
        if(father.clip)father.Play();
    }
    float NightProgress=>PaidTrip?Mathf.Clamp01(pageTime/7f):voyage.Time/NightVoyage.Duration;
    void SyncNightView()
    {
        if(!nightBank)nightBank=TempleObject("황천강과 저승 나루",new Ferry(nightRiver:true));
        if(!nightBank.gameObject.activeSelf)nightBank.gameObject.SetActive(true);
        float t=Time.time;
        float along=OnRiver?Mathf.SmoothStep(0,1,NightProgress):0;
        if(motor.Beyond)along=1-along;
        float heading=motor.Beyond && OnRiver?90:-90;
        float z=Mathf.Lerp(-288,-319.27f,along);
        float x=1.88f*Mathf.Sin(along*2*Mathf.PI);
        farBoat.SetPositionAndRotation(new Vector3(x,.1f+.04f*Mathf.Sin(t*1.65f),z),
            Quaternion.Euler(0,heading,-.68f*Mathf.Sin(t*1.24f)));
        mujin.localRotation=Quaternion.Euler(3*Mathf.Sin(t*1.62f),-51+8*Mathf.Cos(t*1.62f),1.4f*Mathf.Sin(t));
        mujinInk.SetFloat("_Speaking",NightOffer?1:0);
        ink.SetVector("_Skiff",new Vector4(x,z,OnRiver?(motor.Beyond?1:-1)*Mathf.Sin(along*Mathf.PI):0,0));
    }
    void PoseNight(float dt)
    {
        // Keep the saved berth on land. The rendered body follows the bow.
        fight.Time+=dt;motor.Time+=dt;motor.Speed=0;
        SyncNightView();
        V saved=motor.Position;
        var p=farBoat.TransformPoint(new Vector3(-2.88f,.29f,.12f));
        motor.Position=new V(p.x,p.y,p.z);
        motor.Facing=motor.Beyond?0:Mathf.PI;
        if(!PaidTrip && voyage.LookingBack)motor.Facing+=Mathf.PI*Mathf.Sin((21-voyage.Time)*Mathf.PI/6);
        RefreshHero();
        motor.Position=saved;
        SyncCall();
    }
    void NightCamera()
    {
        if(NightOffer && !motor.Beyond){MujinCamera();return;}
        float dir=motor.Beyond && OnRiver?1:-1;
        float k=OnRiver?NightProgress:0;
        float close=PaidTrip?0:Mathf.SmoothStep(0,1,Mathf.InverseLerp(.15f,.49f,k))*
            (1-Mathf.SmoothStep(0,1,Mathf.InverseLerp(.69f,.94f,k)));
        Vector3 center=farBoat.position;
        Vector3 focus=center+new Vector3(0,1.07f+.46f*close,dir*Mathf.Lerp(.65f,3.13f,close));
        Vector3 eye=center+new Vector3(-10.11f+7.43f*close,3.58f-1.82f*close,dir*(-3.31f+8.93f*close));
        cam.transform.position=eye;
        cam.transform.LookAt(focus);
        cam.fieldOfView=41;
    }
    void EndNight(bool landed)
    {
        if(father)father.Stop();
        QuestStage before=quests.Night;
        if(carryingWrit)
        {
            carryingWrit=false;
            if(!landed){voyage=null;LandAtInn();return;}
        }
        bool home=sailingHome;
        sailingHome=false;
        if(landed && home){voyage=null;LandAtInn();return;}
        if(landed)
        {
            if(PaidTrip)quests.InBeyond=!quests.InBeyond;
            else if(!quests.FinishNight(fight,voyage))return;
            if(before!=quests.Night)SaveQuest(before,quests.Night);
        }
        voyage=null;
        EnterTemple(false);
        if(landed)Tell(!quests.InBeyond?"황천 나루로 돌아왔어요.":before==QuestStage.Complete?
            "저승 나루에 도착했어요.":"돌아보지 마라 완료  ·  경험치 +1250  물약 +4");
    }
    void NightInput(bool esc,bool advance)
    {
        if(NightOffer)
        {
            if(esc || Pressed(sendClose)){Open(Page.Play);RefreshHero();}
            else if(InnRoute && (Pressed(tieOnce) || Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)))ConfirmNight(true);
            else if(advance || Pressed(sendNext))ConfirmNight();
            else {SyncTemple();NightCamera();}
            return;
        }
        if(esc || Pressed(cancelNight)){EndNight(false);return;}
        float dt=Mathf.Min(.1f,Time.unscaledDeltaTime);
        if(!PaidTrip)
        {
            if(voyage.Waiting)
            {
                if(advance || Input.GetKeyDown(KeyCode.L) || Pressed(faceAhead))voyage.Decide(true);
                else if(Input.GetKeyDown(KeyCode.R) || Pressed(turnBack))voyage.Decide(false);
            }
            voyage.Tick(dt);
        }
        if(PaidTrip?pageTime>=7:voyage.Done){EndNight(true);return;}
        PoseNight(dt);
    }
    void DrawNightBoat(StoryCanvas s)
    {
        s.Box(new Rect(-1500,-940,4300,1000),Color.black);
        s.Box(new Rect(-1500,660,4300,1000),Color.black);
        string title=carryingWrit?"열두 해 만의 대답    ·    저승으로":sailingHome?"그날 밤의 증인    ·    이승으로":PaidTrip?(motor.Beyond?"황천 나루로":"저승 나루로"):"제3장    ·    돌아보지 마라";
        s.Text(640,31,22,title,amber,true,true);
        string who="",words="";
        if(carryingWrit)
        {
            s.Round(new Rect(207,532,866,91),16,inkBlue);
            s.Text(640,555,19,pageTime<3.4f?"무진":HeroName,amber,true,true);
            s.Text(640,593,24,pageTime<3.4f?"서율이 마을에서 기다리고 있네.":"아버지, 이번엔 제가 모시러 갈게요.",paper,true,true);
        }
        if(sailingHome)
        {
            s.Round(new Rect(207,532,866,91),16,inkBlue);
            s.Text(640,555,19,pageTime<3.4f?"무진":HeroName,amber,true,true);
            s.Text(640,593,25,pageTime<3.4f?"저기 주막에 불이 켜져 있군.":"그날 밤에도 저 불이 보였어요. 저를 부르는 소리도…",paper,true,true);
        }
        if(!PaidTrip)
        {
            float t=voyage.Time;
            if(voyage.LookingBack){who="무진";words="그 목소리에 속지 말게! 같은 자리를 맴돌고 있어.";}
            else if(voyage.Call>=0){who="아버지의 목소리";words=NightVoyage.Words[voyage.Call];}
            else if(t<4.7f){who="무진";words="물안개가 몰려오는군. 눈은 앞에 두게.";}
            else if(t>=8.15f && t<10.6f){who=HeroName;words="…아버지?";}
            else if(t>=15.05f && t<16.5f){who="무진";words="소하야, 약속을 잊지 마라.";}
            else if(voyage.Waiting){who=HeroName;words="바로 뒤에 계신 것 같아. 한 번만 돌아보면…";}
            else if(t>=21 && t<25.55f){who=HeroName;words="아버지, 조금만 기다려 주세요. 제가 찾아갈게요.";}
            else if(t>=29.2f){who="무진";words="다 왔네. 여기가 저승 나루야.";}
            if(words.Length>0)
            {
                float y=voyage.Waiting?504:576;
                s.Round(new Rect(180,y-47,920,96),18,inkBlue);
                s.Text(640,y-21,19,who,voyage.Call>=0?jade:amber,true,true);
                s.Text(640,y+16,25,words,paper,true,true);
            }
            if(voyage.Waiting)
            {
                Button(s,turnBack,(Application.isMobilePlatform?"":"R   ")+"뒤돌아보기",paper);
                Button(s,faceAhead,(Application.isMobilePlatform?"":"F   ")+"앞만 보기",amber);
            }
        }
        Button(s,cancelNight,"승선 취소",paper);
        float fade=Mathf.Max(1-pageTime*1.65f,Mathf.InverseLerp(.975f,1,NightProgress));
        if(fade>0)s.Box(new Rect(-1500,-900,4280,2520),new Color(0,0,0,fade));
    }
}
