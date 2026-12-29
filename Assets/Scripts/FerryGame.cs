using UnityEngine;
using UnityEngine.Rendering;
using GYH;

public sealed partial class FerryGame : MonoBehaviour
{
    const string ExperienceKey="GYH.Soha.TotalXp.v1";
    Encounter fight;
    DrownedView drowned;
    TigerView tiger;
    Movement motor { get { return fight.Player; } }
    readonly Guide guide = new Guide {LocalBody=true};
    Camera cam;
    Camera mirror;
    RenderTexture reflection;
    readonly RenderTexture[] badges=new RenderTexture[5];
    CombatFeedback feedback;
    Mesh stageMesh, bankMesh, playerMesh;
    Color32[] colors;
    Material ink;
    int stickId=-1, cameraId=-1, castId=-1;
    Vector2 stickOrigin, axis, lastMouse;
    bool mouseLook, mouseAction;
    Font korean;
    bool smokeTest;
    const string HeroName="윤소하";
    bool portrait;
    float portraitYaw;
    Texture2D naturalFace,webtoonFace;
    GuideHead head;
    Ferryman keeper;
    bool inspectKeeper;
    float keeperYaw=.31f,keeperZoom;
    void KeeperCamera()
    {
        float close=keeperZoom;
        var center=World(fight.Ghost)+Vector3.up*Mathf.Lerp(1.42f,2.164f,close);
        float angle=keeperYaw;
        Vector3 dir=new Vector3(Mathf.Sin(angle),Mathf.Lerp(.104f,-.047f,close),Mathf.Cos(angle));
        cam.nearClipPlane=.06f;
        cam.fieldOfView=Mathf.Lerp(39,26,close);
        cam.transform.position=center+keeper.transform.rotation*dir*Mathf.Lerp(5.78f,1.77f,close);
        cam.transform.LookAt(center);
    }

    int style;
    void SetStyle(int next)
    {
        style=next;
        guide.Sculpted=style==0 || style==1;
        head.Illustrate(style==0);
        head.gameObject.SetActive(guide.Sculpted);
        guide.Webtoon=style!=3 && webtoonFace!=null;
        ink.SetTexture("_Portrait",guide.Webtoon?webtoonFace:naturalFace);
        ink.SetFloat("_Webtoon",guide.Webtoon?1:0);
    }
    Texture2D disc;
    GUIStyle label;

    static Vector3 World(V p) { return new Vector3(p.x,p.y,p.z); }
    // Reproducible player benchmark. Keep the HUD, reflection and bloom active,
    // and measure between Update calls without ReadPixels or JPEG encoding.
    sealed class FrameRun
    {
        const int Warm=45, Samples=240;
        readonly double[] frame=new double[Samples], pose=new double[Samples], upload=new double[Samples];
        readonly double[] hair=new double[Samples],cloth=new double[Samples],battle=new double[Samples];
        readonly bool live=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhLive")>=0;
        int index=-Warm;
        long last;
        static long Now {get {return System.Diagnostics.Stopwatch.GetTimestamp();}}
        static double Ms(long ticks){return ticks*(1000.0/System.Diagnostics.Stopwatch.Frequency);}
        static void Report(string label,double[] data)
        {
            System.Array.Sort(data);
            double sum=0;
            int slow=0;
            foreach(double a in data){sum+=a;if(a>25)slow++;}
            Debug.LogFormat("GYH timings {0} mean={1:F2} p50={2:F2} p95={3:F2} p99={4:F2} max={5:F2} over25={6}",label,
                sum/Samples,data[Samples/2],data[Samples*95/100],data[Samples*99/100],data[Samples-1],slow);
        }
        public void Step(FerryGame game)
        {
            long now=Now;
            if(index>0)frame[index-1]=Ms(now-last);
            last=now;
            if(index>=Samples)
            {
                Debug.LogFormat("GYH timings {0}x{1}, vsync={2}, vertices={3}",Screen.width,Screen.height,QualitySettings.vSyncCount,game.guide.Count);
                Report("frame",frame); Report("pose",pose); Report("upload",upload);
                Report("hair",hair); Report("garments",cloth); Report("battle",battle);
                game.smokeTest=true;
                Application.Quit();
                return;
            }
            int k=index<0?index+Warm:index;
            float angle=Mathf.Floor(k/12f)*2.49f+2;
            game.fight.Tick(live?Mathf.Min(.1f,Time.deltaTime):1f/60,Mathf.Cos(angle),Mathf.Sin(angle),false,k%60==15,k%60>=36);
            long a=Now;
            game.guide.Pose(game.motor,game.fight);
            long b=Now;
            game.Upload(game.playerMesh,game.guide);
            game.Follow();
            if(index>=0)
            {
                upload[index]=Ms(Now-b);
                pose[index]=Ms(b-a);
                hair[index]=Ms(game.guide.HairTicks);
                cloth[index]=Ms(game.guide.ClothTicks);
                battle[index]=Ms(game.guide.BattleTicks);
            }
            index++;
        }
    }
    FrameRun frameRun;
    AudioSource score;
    bool quiet;
    void StartScore()
    {
        // One listener for both views, one uninterrupted loop across retries.
        cam.gameObject.AddComponent<AudioListener>();
        score=gameObject.AddComponent<AudioSource>();
        score.playOnAwake=false;
        score.clip=Resources.Load<AudioClip>("MoonlitPassage");
        score.loop=true;
        score.spatialBlend=0;
        quiet=PlayerPrefs.GetInt("GYH.MusicOff",0)!=0;
        score.volume=0;
        score.mute=quiet || smokeTest || frameRun!=null;
        if(!score.clip){Debug.LogError("GYH missing MoonlitPassage");return;}
        score.Play();
    }
    void UpdateScore()
    {
        if(Input.GetKeyDown(KeyCode.M))
        {
            quiet=!quiet;
            score.mute=quiet;
            PlayerPrefs.SetInt("GYH.MusicOff",quiet?1:0);
        }
        float target=AnswerFamily?(answerScene==AnswerStep.Father?.45f:.18f):WitnessTalk?(RememberWharf?.18f:.36f):ReadingVerdict && quests.Verdict==VerdictStep.Scroll?(verse<6?.14f:.45f):OnRiver?(WakeFight?.29f:!PaidTrip && voyage.Listening?0:.115f):Reunion?(verse<3?.19f:.53f):SendTalk && sceneStep==SendStep.Dock?.58f:fight.State==ActionState.Waiting?.43f:.34f;
        MixLullaby(ref target);
        MixBoss(ref target,Time.unscaledDeltaTime);
        MixGoodbye(ref target,Time.unscaledDeltaTime);
        if(AnswerFamily && answerScene==AnswerStep.Ledger && verse>=RollVerse-1)target=0;
        MixSupper(ref target,Time.unscaledDeltaTime);
        score.volume=Mathf.MoveTowards(score.volume,target,Time.unscaledDeltaTime*.29f);
    }
    void Awake()
    {
        Application.targetFrameRate=60;
        smokeTest=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhSmoke")>=0;
        bool layers=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhLayers")>=0;
        bool ornaments=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhOrnaments")>=0;
        bool tailor=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhTailor")>=0;
        bool benchmark=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhFrames")>=0;
        bool reel=tailor || ornaments || layers || System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhReel")>=0;
        // Replays and frame measurements never load or save the player's progress.
        fight=new Encounter(true);
        if(!smokeTest && !benchmark && !reel) quests=LoadBook(BookKey);
        korean=Font.CreateDynamicFontFromOSFont(new[]{"Malgun Gothic","Apple SD Gothic Neo","Noto Sans CJK KR","Noto Sans KR","Arial"},22);
        Input.simulateMouseWithTouches=false;
        Screen.orientation=ScreenOrientation.LandscapeLeft;
        cam=new GameObject("Follow camera").AddComponent<Camera>();
        cam.transform.SetParent(transform,false);
        cam.tag="MainCamera";
        cam.clearFlags=CameraClearFlags.SolidColor;
        cam.backgroundColor=new Color32(7,21,40,255);
        cam.allowMSAA=true;
        QualitySettings.antiAliasing=4;
        cam.gameObject.AddComponent<LanternBloom>().game=this;
        cam.fieldOfView=47;
        cam.farClipPlane=150;
        cam.nearClipPlane=.4f;
        ink=new Material(Resources.Load<Shader>("River"));
        if(Application.isBatchMode && !ink.shader.isSupported)
        {
            Debug.LogError("GYH rendering check failed: unsupported River shader");
            Application.Quit(3);
            return;
        }
        ink.SetTexture("_Atlas",Resources.Load<Texture2D>("NaruMaterials"));
        ink.SetTexture("_Bank",Resources.Load<Texture2D>("FarBank"));
        naturalFace=Resources.Load<Texture2D>("GuideFace");
        webtoonFace=Resources.Load<Texture2D>("GuideWebtoon");
        head=GuideHead.Create(transform,webtoonFace,guide);
        SetStyle(0);
        var silk=Resources.Load<Texture2D>("GuideSilk");
        ink.SetTexture("_Silks",silk);
        drowned=gameObject.AddComponent<DrownedView>();
        drowned.Setup(Encounter.Lairs.Length);
        keeper=Ferryman.Create(transform,silk);
        mirror=new GameObject("Wet deck reflection").AddComponent<Camera>();
        mirror.enabled=false;
        mirror.transform.SetParent(transform,false);
        MakeBadges();
        stageMesh=MakeMesh("Ferry landing",new Ferry(),false);
        PrepareBankAir();
        SetupFerry();
        bankMesh=MakeMesh("River village",new Ferry(true),false);
        var bank=transform.Find("River village");
        bank.gameObject.layer=2;
        AddCenser(bank,FerryQuests.RedShrine);
        AddCenser(bank,FerryQuests.BlueShrine);
        guide.Pose(motor,fight);
        playerMesh=MakeMesh("Spirit guide",guide,true);
        Follow();
        disc=new Texture2D(96,96,TextureFormat.RGBA32,false);
        for(int y=0;y<96;y++) for(int x=0;x<96;x++)
            disc.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(47.5f-new Vector2(x-47.5f,y-47.5f).magnitude)));
        disc.Apply();
        if(benchmark)
        {
            Application.runInBackground=true;
            frameRun=new FrameRun();
        }
        else if(smokeTest) StartCoroutine(Playback());
        else if(reel)
        {
            smokeTest=true;
            StartCoroutine(MotionReel(layers,ornaments,tailor));
        }
        feedback=gameObject.AddComponent<CombatFeedback>();
        feedback.Setup(cam,smokeTest || frameRun!=null || PlayerPrefs.GetInt("GYH.EffectsOff",0)!=0);
        StartScore();
        if(!benchmark && !reel)
        {
            SetupStory();
            if(!smokeTest)
            {
                if(quests.InGarden && quests.HasJadeRing && quests.Dream!=DreamStep.Offer)EnterGarden(true);
                else if(quests.WolhaOpen && quests.InWolha && quests.Moon>=WolhaStep.Memories)EnterMoon(true);
                else if(quests.TempleOpen && quests.InTemple && quests.InVale && !quests.Across && quests.Temple!=TempleStep.Offer)EnterTemple(false,true);
                else if(quests.StationOpen && quests.OnRoad && quests.InVale && !quests.Across && quests.Station!=StationStep.Offer)EnterRoad(false,true);
                else if(quests.LedgerOpen && quests.InVale && !quests.Across && quests.Ledger!=LedgerStep.Offer)EnterVale(false,true);
                else Scene(true);
                StartOpening();
            }
        }
    }

    void MakeBadges()
    {
        var atlas=Resources.Load<Texture2D>("Medallions");
        var previous=RenderTexture.active;
        var crop=new Material(Resources.Load<Shader>("Medallion"));
        for(int i=0;i<badges.Length;i++)
        {
            badges[i]=new RenderTexture(256,256,0,RenderTextureFormat.ARGB32);
            crop.SetFloat("_Index",i);
            Graphics.Blit(atlas,badges[i],crop);
        }
        RenderTexture.active=previous;
        Destroy(crop);
    }
    void Badge(int i,float x,float y,float r,float intensity=1)
    {
        GUI.color=new Color(intensity,intensity,intensity,1);
        GUI.DrawTexture(new Rect(x-r,y-r,r*2,r*2),badges[i]);
        GUI.color=Color.white;
    }

    // Mirror the world mesh across the boards. Render only above-deck geometry.
    float previewClock;
    void LateUpdate()
    {
        if(page==Page.Finale || page==Page.Intro && opening!=Opening.FadeIn)return;
        if(hostHead)
        {
            float dt=smokeTest?(feedback.CaptureFrame>=0?1f/30:1f/24):Time.deltaTime;
            float time=smokeTest?previewClock:Time.time;
            if(smokeTest)previewClock+=dt;
            AnimateSpirits(time,dt);
            AnimateMother(time,dt);
            PoseElder(time,dt);
            AnimateChildren(time,dt);
            bool atInn=Talking && !RememberSupper && !InMarket && !RememberWharf && !motor.Vale && !InCourt && !AtFishery && !SendTalk && !PaperTalk && !EchoTalk && !ShrineTalk && !FloodTalk && !RiverTalk && !VisitingYeoni && !WithSoul && !InspectingItem;
            hostBody.Pose(time,pageTime,atInn,page==Page.Detail,page==Page.Receipt,dt,atInn || (motor.Position-FerryQuests.Inn).Length<14f);
            hostHead.PoseHost(time,motor.Position,atInn && (!WitnessTalk || WitnessLines[verse].who=="주모"),!WitnessTalk && quests.Main==QuestStage.Complete,hostBody,dt);
            float distance=(motor.Position-FerryQuests.Yeoni).Length;
            if(sister.activeSelf!=(distance<26))sister.SetActive(distance<26);
            if(sister.activeSelf)
            {
                bool received=page==Page.Delivered || page==Page.HuntReward || page==Page.GuestReward;
                sisterBody.Pose(time+1.2f,pageTime,VisitingYeoni,page==Page.Delivery,received,dt,distance<12);
                sisterHead.PoseHost(time+1.2f,motor.Position,VisitingYeoni,received,sisterBody,dt);
            }
        }
        if(RememberSupper || AnswerFlashback)return;
        RenderBankShadows();
        if(village && motor.Position.z< -23)return;
        int w=Mathf.Clamp(Screen.width/2,256,960);
        int h=Mathf.RoundToInt(w/cam.aspect);
        if(h<2) return;
        if(!reflection || reflection.width!=w || reflection.height!=h)
        {
            if(reflection) { reflection.Release(); Destroy(reflection); }
            reflection=new RenderTexture(w,h,24,RenderTextureFormat.ARGB32);
            reflection.wrapMode=TextureWrapMode.Clamp;
        }
        mirror.CopyFrom(cam);
        mirror.cullingMask&=~(1<<2); // Additive combat lights are not mirrored.
        mirror.enabled=false;
        mirror.allowMSAA=false;
        mirror.transform.SetPositionAndRotation(cam.transform.position,cam.transform.rotation);
        mirror.targetTexture=reflection;
        mirror.backgroundColor=new Color(.022f,.041f,.066f);
        ink.SetTexture("_Reflection",null);
        ink.SetFloat("_MirrorPass",1);
        head.Mirror(true);
        if(hostHead){hostHead.Mirror(true);hostBody.Mirror(true);}
        keeper.Mirror(true);
        drowned.Mirror(true);
        var previous=RenderTexture.active;
        try { mirror.Render(); }
        finally
        {
            RenderTexture.active=previous;
            ink.SetFloat("_MirrorPass",0);
            head.Mirror(false);
            if(hostHead){hostHead.Mirror(false);hostBody.Mirror(false);}
            keeper.Mirror(false);
            drowned.Mirror(false);
            ink.SetTexture("_Reflection",reflection);
        }
    }

    // The off-screen check renders the 3D camera, independent of the window and HUD.
    void FringeShot(string name,bool reel)
    {
        bool oldPortrait=portrait;
        float fov=cam.fieldOfView;
        var pos=cam.transform.position;
        var rotation=cam.transform.rotation;
        try
        {
            portrait=true;
            var rig=hostBody.transform;
            cam.transform.position=rig.TransformPoint(new Vector3(-.247f,.786f,1.071f));
            cam.transform.LookAt(rig.TransformPoint(new Vector3(-.078f,.778f,.277f)));
            cam.fieldOfView=22;
            CaptureScene(name,reel);
        }
        finally
        {
            portrait=oldPortrait;
            cam.transform.SetPositionAndRotation(pos,rotation);
            cam.fieldOfView=fov;
        }
    }
    void InspectTiger()
    {
        bool old=portrait;
        portrait=true;
        var view=cam.transform;
        var p=view.position;
        var rot=view.rotation;
        float fov=cam.fieldOfView;
        try
        {
            var target=tiger.Head;
            var basis=tiger.transform;
            view.position=target+basis.forward*3.24f+basis.right*.62f+Vector3.up*.26f;
            view.LookAt(target-Vector3.up*.053f);
            cam.fieldOfView=29;
            CaptureScene("tiger-face");
            view.position=target+basis.forward*3.31f+basis.right*4.46f+Vector3.up*.86f;
            view.LookAt(basis.position+Vector3.up*1.07f);
            cam.fieldOfView=30;
            CaptureScene("tiger-coat");
        }
        finally{view.SetPositionAndRotation(p,rot);cam.fieldOfView=fov;portrait=old;}
    }
    void CaptureScenery(string name)
    {
        bool old=portrait;
        try {portrait=true;CaptureScene(name);}
        finally {portrait=old;}
    }
    void CaptureScene(string name,bool reel=false)
    {
        var target=RenderTexture.GetTemporary(Screen.width,Screen.height,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
        var old=RenderTexture.active;
        var shot=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
        try
        {
            cam.targetTexture=target;
            cam.Render();
            RenderTexture.active=target;
            shot.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);
            shot.Apply();
            string path=System.IO.Path.Combine(Application.dataPath,"..","GYH-"+name+(reel?".jpg":".png"));
            System.IO.File.WriteAllBytes(path,reel?shot.EncodeToJPG(89):shot.EncodeToPNG());
        }
        finally
        {
            cam.targetTexture=null;
            RenderTexture.active=old;
            RenderTexture.ReleaseTemporary(target);
            Destroy(shot);
        }
    }

    void AimAtHand(bool left)
    {
        Vector3 center=left?World(guide.Grip):World(guide.Palm);
        cam.nearClipPlane=.035f;
        cam.transform.position=center+(left?new Vector3(-.36f,-.034f,.205f):new Vector3(.399f,.032f,.21f));
        cam.transform.LookAt(center+(left?-.037f*Vector3.up:.043f*Vector3.forward));
    }

    // Deterministic real-time sample, four shots at 24 fps. Runs only on request.
    void LayerShot(int shot,int frame)
    {
        float t=frame/48f;
        bool turn=shot==0,roll=shot==1 || shot==2;
        float x=turn?(t<.25f?1:t<.56f?-1:0):roll?(t<.25f?1:-1):.6f;
        float z=turn?(t<.56f?0:t<.78f?1:-1):roll?.3f:-.6f;
        fight.Tick(1f/48,x,z,false,roll && frame==12,shot==3);
        guide.Pose(motor,fight);
        Upload(playerMesh,guide);
        Follow();
        Vector3 focus=World(motor.Position)+Vector3.up*(roll?.82f:.93f);
        Vector3 offset=turn?new Vector3(.42f,1.13f,-3.16f):
            shot==1?new Vector3(-.52f,.64f,-3.14f):
            shot==2?new Vector3(2.83f,1.19f,-1.53f):new Vector3(-2.11f,.59f,-2.42f);
        cam.transform.position=focus+offset;
        cam.transform.LookAt(focus);
    }
    void OrnamentShot(int shot,int frame)
    {
        bool roll=shot==2,casting=shot==3;
        float x=roll?(frame<12?1:-1):casting?.6f:frame<12?.48f:frame<24?-.54f:0;
        float z=roll?.3f:casting?-.6f:frame<24?.84f:0;
        fight.Tick(1f/48,x,z,false,roll && frame==12,casting);
        guide.Pose(motor,fight);
        Upload(playerMesh,guide);
        Follow();
        Vector3 focus=World(motor.Position)+Vector3.up*(roll?.78f:shot==1?1.18f:1.06f);
        Vector3 offset=shot==0?new Vector3(-.51f,.17f,1.36f):
            shot==1?new Vector3(.57f,.21f,-1.44f):
            roll?new Vector3(1.46f,.58f,2.11f):new Vector3(-.82f,.36f,1.89f);
        cam.transform.position=focus+offset;
        cam.transform.LookAt(focus);
    }
    void TailorShot(int shot,int frame)
    {
        portrait=shot<2;
        float u=frame/47f;
        if(shot==0)
        {
            portraitYaw=Mathf.Lerp(2.32f,-.28f,Mathf.SmoothStep(0,1,Mathf.Min(1,u*1.10f)));
            if(frame==0)fight.Tick(.98f,0,0,false,false,false);
            fight.Tick(1f/24,0,0,false,false,false);
        }
        else if(shot==1)
        {
            portraitYaw=1.32f-.37f*u;
            fight.Tick(1f/48,0,0,false,false,frame>=8 && frame<=20);
        }
        else if(shot==2)
        {
            bool attack=frame>0 && !motor.Rolling;
            fight.Tick(1f/48,attack?1:-1,attack?-.25f:.18f,false,frame==0,attack);
        }
        else
        {
            int n=frame*9/48;
            fight.Tick(1f/48,n%2==0?1:-1,n%4<2?.34f:-.34f,false,false,false);
        }
        guide.Pose(motor,fight);
        Upload(playerMesh,guide);
        Follow();
        if(portrait)
        {
            if(shot==1)
            {
                cam.fieldOfView=16;
                cam.transform.LookAt(World(guide.Face));
            }
            return;
        }
        Vector3 focus=World(motor.Position)+Vector3.up*(shot==2?.94f:1.26f);
        Vector3 offset=shot==2?new Vector3(-.54f,.46f,-2.23f):new Vector3(-.81f,.29f,-1.1f);
        cam.transform.position=focus+offset;
        cam.transform.LookAt(focus);
    }
    System.Collections.IEnumerator MotionReel(bool layers,bool ornaments,bool tailor)
    {
        Application.runInBackground=true;
        var end=new WaitForEndOfFrame();
        for(int i=0;i<4;i++) yield return end;
        for(int shot=0;shot<4;shot++)
        {
            fight=new Encounter();
            portrait=!layers && !ornaments && !tailor && shot==0;
            cam.nearClipPlane=.14f;
            guide.Pose(motor,fight);
            for(int frame=0;frame<48;frame++)
            {
                if(tailor || ornaments || layers)
                {
                    if(tailor)TailorShot(shot,frame);
                    else if(ornaments)OrnamentShot(shot,frame);
                    else LayerShot(shot,frame);
                    yield return end;
                    CaptureScene((tailor?"tailor-":ornaments?"ornaments-":"layers-")+(shot*48+frame).ToString("D3"),true);
                    continue;
                }
                float t=frame/24f;
                if(shot==0)
                {
                    portraitYaw=.79f-.62f*t;
                    if(frame==0) fight.Tick(1.06f,0,0,false,false,false);
                }
                if(shot==2){ motor.Yaw=-1.04f;motor.Zoom=4.67f; }
                if(shot==3){ motor.Yaw=-.47f;motor.Zoom=5.34f; }
                bool moving=shot==2 && frame<23;
                float rate=shot==1?.26f:1;
                fight.Tick(rate/24,moving?-Mathf.Sin(motor.Yaw):0,moving?Mathf.Cos(motor.Yaw):0,false,shot==3 && frame==23,
                    (shot==1 && frame>=5 && frame<14) || (shot==3 && frame<20));
                guide.Pose(motor,fight);
                Upload(playerMesh,guide);
                Follow();
                if(shot==1)
                {
                    cam.nearClipPlane=.08f;
                    cam.transform.position=World(motor.Position)+new Vector3(1.06f,1.62f,.95f);
                    cam.transform.LookAt(World(motor.Position)+new Vector3(.13f,1.36f,.277f));
                }
                yield return end;
                CaptureScene("reel-"+(shot*48+frame).ToString("D3"),true);
            }
        }
        Debug.Log("GYH reel complete");
        Application.Quit(0);
    }
    System.Collections.IEnumerator Playback()
    {
        Application.runInBackground=true;
        var end=new WaitForEndOfFrame();
        for(int i=0;i<6;i++) yield return end;
        Debug.Log("GYH music "+score.clip.name+" length="+score.clip.length+" loop="+score.loop+" playing="+score.isPlaying+" position="+score.timeSamples);
        korean.RequestCharactersInTexture(HeroName,30,FontStyle.Bold);
        foreach(char c in HeroName)
        {
            CharacterInfo glyph;
            if(!korean.GetCharacterInfo(c,out glyph,30,FontStyle.Bold))
                throw new System.Exception("Missing hero glyph "+c);
        }
        Debug.Log("GYH hero font ready "+HeroName);
        score.timeSamples=score.clip.samples-score.clip.frequency/3;
        Scene(true);
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhSupper")>=0)
        {
            yield return SupperCheck(end);
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhMarket")>=0)
        {
            yield return MarketCheck(end);
            Application.Quit();yield break;
        }
        bool scribePortrait=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhSeoyul")>=0;
        bool ribbonShot=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhRibbon")>=0;
        bool checkNames=scribePortrait || ribbonShot || System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhNames")>=0;
        bool checkNight=checkNames || System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhNight")>=0;
        bool checkGate=checkNight || System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhTemple")>=0;
        if(checkGate || System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhStation")>=0)
        {
            quests=new FerryQuests{Main=QuestStage.Complete,Delivery=QuestStage.Complete,Hunt=QuestStage.Complete,
                Guest=QuestStage.Complete,Lights=CrossingStep.Complete,TotalXp=5650,Potions=47,
                Flood=FloodStep.Complete,Shrine=ShrineStep.Complete,WestLit=true,EastLit=true,Echo=EchoStep.Complete,
                Paper=PaperStep.Complete,Send=SendStep.Complete,Ledger=LedgerStep.Complete};
            arrivalFade=0;
            if(scribePortrait || ribbonShot)
            {
                quests.Missing=MissingStep.Complete;
                quests.Station=StationStep.Complete;
                quests.Temple=TempleStep.Complete;
                quests.Fare=quests.Night=QuestStage.Complete;
                quests.InBeyond=true;
                EnterTemple(false,true);
                if(ribbonShot)
                {
                    quests.Names=NameStep.Complete;
                    quests.Forgotten=ForgottenStep.Willow;
                    motor.Position=quests.ForgottenTarget+new V(0,0,1.62f);
                    fight.LightLantern(true);
                    RefreshHero();Interact();
                    if(!Remembering)throw new System.Exception("No ribbon scene");
                    for(int j=0;j<=5;j++)
                    {
                        pageTime=1.54f;Follow();yield return end;CaptureScene("past-2-"+j);
                        if(j==3 || j==4)
                        {
                            pageTime=.6f;Follow();yield return end;CaptureScene("tug-"+j);
                        }
                        if(j<5)ConfirmMemory(j==2?2:0);
                    }
                    Debug.Log("GYH ribbon: both hands and two knots");
                    Application.Quit();yield break;
                }
                motor.Position=StillTown.Seoyul+new V(0,0,1.84f);
                RefreshHero();Interact();
                yield return end;
                if(!NamesTalk)throw new System.Exception("Seoyul preview requires the village offer");
                seoyulInk.SetFloat("_PortraitTime",1.2f);
                CaptureScene("scribe-talk");
                Open(Page.Play);
                cam.GetComponent<LanternBloom>().story=null;
                traveler.SetActive(false);
                head.gameObject.SetActive(false);
                seoyulInk.SetFloat("_Speaking",0);
                cam.nearClipPlane=.04f;
                cam.fieldOfView=25;
                var pivot=seoyul.TransformPoint(new Vector3(-.016f,1.514f,.086f));
                for(int i=0;i<5;i++)
                {
                    float angle=i==0?-10:i==1?-44:i==2?56:i==3?-97:82;
                    cam.transform.position=pivot+Quaternion.Euler(0,angle,0)*new Vector3(0,.019f,1.06f);
                    cam.transform.LookAt(pivot);
                    CaptureScene("scribe-"+i);
                    if(i==0)
                    {
                        seoyulInk.SetFloat("_PortraitTime",2.47f);
                        CaptureScene("scribe-blink");
                        seoyulInk.SetFloat("_PortraitTime",.072f);
                        seoyulInk.SetFloat("_Speaking",1);
                        CaptureScene("scribe-speaking");
                        seoyulInk.SetFloat("_Speaking",0);
                        seoyulInk.SetFloat("_PortraitTime",1.2f);
                    }
                }
                seoyulInk.SetFloat("_PortraitTime",0);
                cam.GetComponent<LanternBloom>().story=canvas;
                Debug.Log("GYH scribe: "+seoyul.GetComponent<MeshFilter>().sharedMesh.vertexCount+" vertices");
                Application.Quit();yield break;
            }
            yield return CheckMissingScene(end);
            yield return CheckStationScene(end);
            if(checkGate)yield return CheckTempleScene(end);
            if(checkNight){yield return CheckFareScene(end);yield return CheckNightScene(end);}
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhLedger")>=0)
        {
            quests=new FerryQuests{Main=QuestStage.Complete,Delivery=QuestStage.Complete,Hunt=QuestStage.Complete,
                Guest=QuestStage.Complete,Lights=CrossingStep.Complete,TotalXp=4420,Potions=41,
                Flood=FloodStep.Complete,Shrine=ShrineStep.Complete,WestLit=true,EastLit=true,Echo=EchoStep.Complete,
                Paper=PaperStep.Complete,Send=SendStep.Complete};
            Scene(true);
            motor.Position=new V(89,0,-60);
            motor.Yaw=motor.Facing=Mathf.PI*.79f;
            for(int i=0;i<9;i++)fight.Tick(1f/30,0,0,false,false,false);
            arrivalFade=noticeTime=0;RefreshHero();yield return end;CaptureScene("deep-field");
            motor.Position=new V(67,0,-49);
            motor.Yaw=motor.Facing=Mathf.PI*.6f;
            RefreshHero();yield return end;CaptureScene("mid-field");
            yield return CheckLedgerScene(end);
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhRiverReel")>=0)
        {
            yield return CheckRiverReel(end);
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhEchoReel")>=0)
        {
            yield return CheckEchoReel(end);
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhTigerReel")>=0)
        {
            yield return CheckTiger(end);
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhKeeperReel")>=0)
        {
            yield return CheckKeeper(end);
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhCombatReel")>=0)
        {
            Scene(false);
            fight=new Encounter();
            fight.Ghost=motor.Position+new V(.37f,0,3.61f);
            motor.Zoom=5.31f;
            motor.Pitch=.335f;
            const float dt=1f/30;
            int counters=0;
            for(int frame=0;frame<240;frame++)
            {
                bool evade=fight.State==ActionState.Warning && fight.Remaining<.126f && !motor.Rolling;
                bool attack=(frame==8 || frame==116 || frame==183 || (fight.CounterReady && motor.Phase>.79f));
                bool lotus=frame>=83 && fight.LotusReady && fight.LotusCasts==0;
                int hits=fight.Hits;
                feedback.CaptureFrame=frame;
                fight.Tick(dt,evade?(motor.Position.x>0?-1:1):0,0,false,evade,attack,lotus,frame==27,feedback.Pause(dt));
                if(fight.Hits>hits && fight.CounterHit)counters++;
                V d=fight.Ghost-motor.Position;
                motor.Yaw=Mathf.LerpAngle(motor.Yaw*Mathf.Rad2Deg,Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg,.114f)*Mathf.Deg2Rad;
                RefreshHero();
                yield return end;
                CaptureScene("combat-"+frame.ToString("D3"),true);
            }
            feedback.CaptureFrame=-1;
            Debug.LogFormat("GYH combat perfect={0} counters={1} lotus={2} burns={3} hp={4}",fight.PerfectDodges,counters,fight.LotusHits,fight.BurnTicks,fight.Health);
            if(counters<1 || fight.LotusHits!=1 || fight.BurnTicks!=5){Application.Quit(7);yield break;}
            Debug.Log("GYH combat reel passed");
            Application.Quit();yield break;
        }
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhSnowPortrait")>=0)
        {
            yield return SnowPortrait(end);
            Application.Quit();yield break;
        }
        StartOpening();
        yield return end;
        CaptureScene("title");
        bool openingReel=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhOpeningReel")>=0;
        if(openingReel)
            for(int frame=0;frame<96;frame++)
            {
                pageTime=frame/24f;
                yield return end;
                CaptureScene("opening-"+frame.ToString("D3"),true);
            }
        pageTime=1.68f;
        yield return end;
        CaptureScene("title-light");
        StepOpening(false,true,false);
        yield return end;
        CaptureScene("credits");
        StepOpening(false,false,true);
        StepOpening(true,false,false);
        if(openingReel)
        {
            for(int frame=0;frame<456;frame++)
            {
                pageTime=frame/24f;
                StepOpening(false,false,false);
                yield return end;
                CaptureScene("opening-"+(frame+96).ToString("D3"),true);
            }
            if(letters!=LastLetter){Debug.LogError("GYH narration incomplete");Application.Quit(35);yield break;}
            Debug.Log("GYH opening reel complete");
            Application.Quit();yield break;
        }
        pageTime=2.4f;StepOpening(false,false,false);
        if(letters<=0 || letters>=LastLetter || opening!=Opening.Crossing)
        {Debug.LogError("GYH typewriter failed");Application.Quit(34);yield break;}
        yield return end;
        CaptureScene("typing");
        StepOpening(true,false,false);
        yield return end;
        CaptureScene("crossing-early");
        pageTime=16;
        yield return end;
        CaptureScene("crossing");
        pageTime=58;
        yield return end;
        CaptureScene("crossing-late");
        StepOpening(true,false,false);
        pageTime=FadeSeconds*.5f;
        yield return end;
        CaptureScene("fade-out");
        pageTime=FadeSeconds;StepOpening(false,false,false);
        pageTime=FadeSeconds*.5f;
        yield return end;
        CaptureScene("fade-in");
        pageTime=FadeSeconds;StepOpening(false,false,false);
        yield return end;
        if(page!=Page.Play || !village || (motor.Position-FerryQuests.Arrival).Length>.01f || cam.cullingMask==0)
        {Debug.LogError("GYH inn startup failed");Application.Quit(33);yield break;}
        Debug.Log("GYH title: credits, story, typewriter, fade and arrival passed");
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhFishing")>=0)
        {
            yield return CheckFishing(end);
            Application.Quit(0);yield break;
        }
        if(!hostBody.CheckDrape()) { Debug.LogError("GYH drape failed");Application.Quit(17);yield break; }
        Debug.Log("GYH drape: 6 rates and distance reset passed");
        Debug.Log("GYH fringe: 16 strands and capsule contacts passed");
        yield return end;
        CaptureScene("inn");
        CaptureScenery("inn-view");
        CaptureChart(Region.Bank,"map");
        yield return CheckFlowerScene(end);
        portrait=true;
        Vector3 hostPoint=World(FerryQuests.Inn)+Vector3.up*1.56f;
        cam.transform.position=hostPoint+new Vector3(1.125f,.042f,.21f);
        cam.transform.LookAt(hostPoint);
        cam.fieldOfView=25;
        CaptureScene("host-face");
        traveler.SetActive(false);
        head.gameObject.SetActive(false);
        cam.transform.position=hostPoint+new Vector3(2.88f,-.31f,-1.68f);
        cam.transform.LookAt(hostPoint-Vector3.up*.66f);
        cam.fieldOfView=35;
        bool film=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhHostReel")>=0;
        bool macro=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhFringeReel")>=0;
        previewClock=0;
        hostBody.BeginFringeReplay();
        for(int j=0;j<48;j++)
        {
            yield return end;
            if(j==17)CaptureScene("host-body");
            if(film)CaptureScene("host-"+j.ToString("D3"),true);
            if(macro)FringeShot("silk-"+j.ToString("D3"),true);
        }
        traveler.SetActive(true);
        head.gameObject.SetActive(guide.Sculpted);
        portrait=false;
        Follow();
        Interact();
        for(int j=0;j<48;j++)
        {
            pageTime=j/24f;
            yield return end;
            if(j==26)CaptureScene("talk");
            if(film)CaptureScene("host-"+(48+j).ToString("D3"),true);
            if(macro)FringeShot("silk-"+(48+j).ToString("D3"),true);
        }
        if(TrackChoice(primary.center,true,true,false,1)!=0 ||
           TrackChoice(secondary.center,true,false,true,1)!=0 ||
           TrackChoice(secondary.center,true,true,false,2)!=0 ||
           TrackChoice(secondary.center,true,false,true,2)!=2 ||
           HitRow(secondary.center,false)!=0 || HitRow(primary.center,true)!=1)
        {
            Debug.LogError("GYH quest input failed");Application.Quit(14);yield break;
        }
        Choose(true);
        for(int j=0;j<48;j++)
        {
            pageTime=j/24f;
            yield return end;
            if(j==33){CaptureScene("main");FringeShot("fringe-detail",false);}
            if(film)CaptureScene("host-"+(96+j).ToString("D3"),true);
            if(macro)FringeShot("silk-"+(96+j).ToString("D3"),true);
        }
        if(hostBody.Reach<.52f){Debug.LogError("GYH gesture failed");Application.Quit(15);yield break;}
        Debug.Log("GYH host: gesture and quest selection passed, cross-row drag canceled");
        Confirm();
        Choose(false);
        yield return end;
        CaptureScene("side");
        Confirm();
        Open(Page.Play);
        motor.Position=new V(-2,0,-31);
        motor.Yaw=-.06f;
        motor.Pitch=.34f;
        motor.Zoom=7.7f;
        motor.Facing=0;
        RefreshHero();
        yield return end;
        CaptureScene("village");
        motor.Position=new V(0,0,-3.22f);
        motor.Yaw=motor.Facing=Mathf.PI;
        RefreshHero();yield return end;CaptureScene("road-labels");
        for(int a=0;a<labelCount;a++)for(int b=0;b<a;b++)
            if(labels[a].Overlaps(labels[b])){NightError("marker overlap");yield break;}
        motor.Position=new V(-.85f,0,-3.7f);
        motor.Yaw=motor.Facing=-.085f;motor.Pitch=.239f;motor.Zoom=6.14f;
        RefreshHero();yield return end;CaptureScene("moon-pier");CaptureScenery("pier-view");
        motor.Position=Riverbank.PracticeSpot;
        motor.Yaw=motor.Facing=Mathf.PI;
        motor.Pitch=.36f;
        motor.Zoom=5.8f;
        int trainingXp=fight.Hero.Total;
        fight.Tick(.18f,0,0,false,false,false,true);
        RefreshHero();
        yield return end;
        CaptureScene("training");
        fight.Tick(1.4f,0,0,false,false,false);
        if(fight.LotusHits!=3 || fight.Hero.Total!=trainingXp || fight.Finished)
        {Debug.LogError("GYH training failed");Application.Quit(19);yield break;}
        Debug.Log("GYH training: three dummies hit, no XP");
        motor.Facing=0;
        motor.Position=new V(-1,0,-21);
        motor.Yaw=.08f;
        motor.Pitch=.31f;
        motor.Zoom=6.9f;
        RefreshHero();
        yield return end;
        CaptureScene("trail");
        motor.Position=FerryQuests.Lantern-new V(1.6f,0,1.24f);
        motor.Yaw=1.44f;
        motor.Facing=.92f;
        RefreshHero();
        yield return end;
        CaptureScene("reeds");
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhVillageOnly")>=0)
        {
            motor.Position=new V(-2.38f,0,-16.84f);
            motor.Facing=motor.Yaw=.27f;motor.Pitch=.186f;motor.Zoom=4.31f;
            RefreshHero();yield return end;CaptureScenery("verge");
            motor.Position=new V(-4.44f,0,-1.16f);
            motor.Facing=motor.Yaw=-.41f;motor.Pitch=.194f;motor.Zoom=5.52f;
            RefreshHero();yield return end;CaptureScenery("wharf-house");
            motor.Position=new V(5.64f,0,-1.1f);
            motor.Facing=motor.Yaw=.24f;motor.Pitch=.107f;motor.Zoom=2.47f;
            RefreshHero();yield return end;CaptureScenery("post-lamp");
            yield return CheckTuho(end);
            Application.Quit(0);yield break;
        }
        Interact();
        motor.Position=FerryQuests.Rope-new V(.98f,0,1.75f);
        motor.Yaw=0;
        motor.Facing=.5f;
        noticeTime=0;
        RefreshHero();
        yield return end;
        CaptureScene("rope");
        Interact();
        yield return end;
        CaptureScene("knot");
        if(page!=Page.Knot || quests.Side!=QuestStage.Ready){Debug.LogError("GYH quest route failed");Application.Quit(8);yield break;}
        V atRope=motor.Position;
        Confirm();
        if((motor.Position-atRope).Length>.01f){Debug.LogError("GYH moved on quest start");Application.Quit(11);yield break;}
        float yaw=0, pitch=.262f, zoom=5.76f;
        fight.Tick(1.82f,0,0,false,false,false);
        RefreshHero();
        yield return end;
        CaptureScene("keeper-at-rope");
        fight.EndBossCut();
        RefreshHero();
        yield return end;
        CaptureScene("shoal");
        fight.Tick(.19f,0,0,false,false,false,true);
        guide.Pose(motor,fight);
        Upload(playerMesh,guide);
        Follow();
        yield return end;
        CaptureScene("multi");
        var group=fight.Mobs;
        Debug.Log("GYH lotus targets="+fight.LotusHits+" hp="+group[0].Hp+","+group[1].Hp+","+group[2].Hp+","+group[3].Hp+" keeper="+fight.Spirit);
        if(fight.LotusHits!=3 || group[0].Hp!=8 || group[1].Hp!=8 || group[2].Hp!=8 ||
           group[3].Hp!=32 || fight.Spirit!=Encounter.MaxSpirit)
        {
            Debug.LogError("GYH multi-hit replay failed");
            Application.Quit(5);
            yield break;
        }
        bool sawLevel=false;
        for(int k=0;k<1800 && !fight.Finished;k++)
        {
            fight.Tick(1f/60,0,0,false,fight.State==ActionState.Warning && fight.Remaining<.22f,true,false,k==1);
            if(!sawLevel && fight.Hero.Level==2 && fight.Time-fight.LevelUpTime>.52f)
            {
                sawLevel=true;
                guide.Pose(motor,fight);
                Upload(playerMesh,guide);
                Follow();
                yield return end;
                CaptureScene("level-up");
            }
        }
        Debug.Log("GYH growth: earned="+fight.Earned+" level="+fight.Hero.Level+" xp="+fight.Hero.Current+"/"+fight.Hero.Required+" maxHP="+fight.Hero.MaxHealth);
        Debug.Log("GYH shoal: "+fight.State+" remaining="+fight.Alive+" health="+fight.Health);
        if(fight.State!=ActionState.Cleared || fight.Alive!=0 || !sawLevel || fight.Earned!=200 ||
            fight.Hero.Level!=2 || fight.Hero.Current!=100 || fight.Hero.Required!=150 || fight.Hero.MaxHealth!=105)
        {
            Debug.LogError("GYH shoal replay failed");
            Application.Quit(6);
            yield break;
        }
        // Use an isolated key so replay testing cannot affect a real playthrough.
        string scratch=ExperienceKey+".Test."+System.Guid.NewGuid().ToString("N");
        Encounter restored;
        try
        {
            var sample=new FerryQuests();
            sample.Record(fight);
            StoreBook(scratch,sample);
            restored=new Encounter(true,LoadBook(scratch).TotalXp);
        }
        finally
        {
            PlayerPrefs.DeleteKey(scratch);
            PlayerPrefs.Save();
        }
        if(restored.StartingLevel!=2 || restored.Hero.Current!=100 || restored.Health!=105 ||
            restored.Earned!=0 || restored.Alive!=4 || restored.Spirit!=120)
        {
            Debug.LogError("GYH growth restore failed");
            Application.Quit(7);
            yield break;
        }
        Debug.Log("GYH growth restored: fresh encounter with XP and HP retained");
        SaveBook();
        V cleared=motor.Position;
        RefreshHero();
        yield return end;
        CaptureScene("result");
        if(!ResultOpen || ResultAt(new Vector2(24,30))!=Outcome.None ||
            ResultAt(ResultButton(Outcome.Back).center)!=Outcome.Back ||
            ResultAt(ResultButton(Outcome.Retry).center)!=Outcome.Retry ||
            ResultAt(ResultButton(Outcome.Explore).center)!=Outcome.Explore)
        {Debug.LogError("GYH result controls failed");Application.Quit(43);yield break;}
        ResolveResult(ResultAt(ResultButton(Outcome.Explore).center));
        if(!village || (motor.Position-cleared).Length>.01f){Debug.LogError("GYH moved after victory");Application.Quit(12);yield break;}
        Debug.Log("GYH field: preserved position through combat and exploration");
        Scene(true);
        yield return end;
        CaptureScene("report");
        Interact();
        Choose(true);
        Confirm();
        for(int j=0;j<48;j++)
        {
            pageTime=j/24f;
            yield return end;
            if(j==16)
            {
                if(hostBody.Bow<.76f){Debug.LogError("GYH bow failed");Application.Quit(16);yield break;}
                CaptureScene("reward");
                FringeShot("fringe-bow",false);
            }
            if(film)CaptureScene("host-"+(144+j).ToString("D3"),true);
            if(macro)FringeShot("silk-"+(144+j).ToString("D3"),true);
        }
        if(!hostBody.FinishFringeReplay()){Debug.LogError("GYH fringe replay failed");Application.Quit(18);yield break;}
        Confirm();
        Open(Page.Play);
        yield return end;
        CaptureScene("return");
        Interact();
        Choose(false);
        Confirm();
        FerryQuests saved;
        try
        {
            StoreBook(scratch,quests);
            saved=LoadBook(scratch);
        }
        finally { PlayerPrefs.DeleteKey(scratch); PlayerPrefs.Save(); }
        if(saved.TotalXp!=400 || saved.Potions!=5 || saved.Main!=QuestStage.Complete ||
           saved.Side!=QuestStage.Complete || saved.TurnIn(true,fight) || saved.TurnIn(false,fight))
        {
            Debug.LogError("GYH quest rewards failed");
            Application.Quit(9);
            yield break;
        }
        Debug.Log("GYH quests: both complete, totalXP=400 potions=5, duplicate claims blocked");
        Confirm();
        Choose(true);
        yield return end;
        CaptureScene("delivery-offer");
        Confirm();
        noticeTime=0;
        motor.Position=new V(0,0,-47.5f);
        motor.Yaw=motor.Facing=Mathf.PI;
        motor.Pitch=.31f;motor.Zoom=6.8f;
        RefreshHero();
        yield return end;
        CaptureScene("soljae");
        // Reproduce the two player HUD layouts that used to wrap the XP total.
        Encounter savedFight=fight;
        try
        {
            foreach(int xp in new[]{350,1140})
            {
                fight=new Encounter(false,xp,true);
                motor.Position=savedFight.Player.Position;
                if(xp==1140)fight.Health=119;
                CaptureScene("status-"+fight.Hero.Level);
            }
        }
        finally {fight=savedFight;}
        motor.Position=FerryQuests.Pass;
        Interact();
        noticeTime=0;
        motor.Position=new V(6.95f,0,-63.95f);
        motor.Yaw=motor.Facing=2.68f;
        RefreshHero();
        yield return end;
        CaptureScene("yeoni");
        Interact();
        for(int i=0;i<10;i++)yield return end;
        CaptureScene("delivery-talk");
        Confirm();
        if(page!=Page.Delivered || quests.HasMedicine){Debug.LogError("GYH missing parcel");Application.Quit(20);yield break;}
        Confirm();
        try
        {
            StoreBook(scratch,quests);
            quests=LoadBook(scratch);
        }
        finally {PlayerPrefs.DeleteKey(scratch);PlayerPrefs.Save();}
        Scene(true);
        Interact();Choose(true);Confirm();
        if(quests.Delivery!=QuestStage.Complete || quests.TotalXp!=580 || quests.Potions!=8 ||
           quests.TurnIn(true,fight))
        {Debug.LogError("GYH delivery reward failed");Application.Quit(21);yield break;}
        Debug.Log("GYH delivery: handoff, save, reload and one reward passed");
        ReturnToYeoni();
        Interact();
        yield return end;
        CaptureScene("hunt-offer");
        Confirm();
        motor.Position=new V(0,0,-70.4f);
        motor.Yaw=motor.Facing=Mathf.PI;
        motor.Pitch=.33f;
        motor.Zoom=5;
        noticeTime=0;
        RefreshHero();
        yield return end;
        CaptureScene("sight-off");
        if(tracks.activeSelf || apparitions[3].activeSelf)
        {Debug.LogError("GYH hidden clue visible");Application.Quit(25);yield break;}
        ToggleLantern();
        RefreshHero();
        yield return end;
        CaptureScene("sight-on");
        if(!tracks.activeSelf || !apparitions[3].activeSelf)
        {Debug.LogError("GYH lantern reveal failed");Application.Quit(26);yield break;}
        ToggleLantern();
        motor.Position=FerryQuests.Tracks;
        Interact();
        if(!village || !fight.LanternLit)
        {Debug.LogError("GYH investigation bypass");Application.Quit(27);yield break;}
        Interact();
        bool sawCall=false,sawLeap=false;
        if(!fight.Tiger){Debug.LogError("GYH hunt start failed");Application.Quit(22);yield break;}
        RefreshHero();
        yield return end;
        fight.EndBossCut();
        RefreshHero();
        InspectTiger();
        for(int i=0;i<2400 && !fight.Finished;i++)
        {
            bool evade=fight.State==ActionState.Warning && fight.Remaining<=.21f;
            fight.Tick(1f/60,evade?(motor.Position.x>0?1:-1):0,0,false,evade,true,fight.LotusReady,true);
            fight.TrackTiger(1f/60);
            bool lure=!sawCall && fight.State==ActionState.Mimic && fight.Remaining<.45f;
            bool leap=!sawLeap && fight.TigerLeap>.9f;
            if(lure || leap || i==88 || i==210 || i%24==0)
            {
                RefreshHero();
                yield return end;
                if(lure)
                {
                    if(!tiger.PackVisible || !fight.TigerHidden || fight.LanternLit)
                    {Debug.LogError("GYH tiger mimic failed");Application.Quit(29);yield break;}
                    CaptureScene("tiger-hidden");
                    ToggleLantern();
                    RefreshHero();
                    yield return end;
                    CaptureScene("tiger-reveal");
                    if(!tiger.PackVisible || fight.TigerHidden || !fight.LanternLit)
                    {Debug.LogError("GYH tiger reveal failed");Application.Quit(28);yield break;}
                    sawCall=true;
                    Debug.Log("GYH lantern: clues, investigation and hidden tiger passed");
                }
                if(leap){CaptureScene("hunt-leap");sawLeap=true;}
                if(i==88 || i==210)CaptureScene("hunt-"+i);
            }
        }
        SaveBook();
        if(quests.Hunt!=QuestStage.Ready || !sawLeap || !sawCall || fight.Dodges==0)
        {Debug.LogError("GYH hunt combat failed");Application.Quit(23);yield break;}
        try
        {
            StoreBook(scratch,quests);
            quests=LoadBook(scratch);
        }
        finally {PlayerPrefs.DeleteKey(scratch);PlayerPrefs.Save();}
        yield return end;
        CaptureScene("result-tiger");
        if(!ResultOpen || ResultButton(Outcome.Retry).width!=0)
        {Debug.LogError("GYH hunt controls failed");Application.Quit(44);yield break;}
        ResolveResult(Outcome.Back);
        Interact();Confirm();
        yield return end;
        CaptureScene("hunt-reward");
        if(page!=Page.HuntReward || quests.Hunt!=QuestStage.Complete || quests.TotalXp!=990 ||
           quests.Potions!=12 || quests.ClaimHunt(fight))
        {Debug.LogError("GYH hunt payment failed");Application.Quit(24);yield break;}
        Debug.Log("GYH hunt: Yeoni, attacks, kill, reload, 990 XP and 12 potions passed");
        yield return CheckGuestScene(end);
        yield return CheckLightsScene(end);
        yield return CheckFloodScene(end);
        yield return CheckShrineScene(end);
        yield return CheckEchoScene(end);
        yield return CheckPaperScene(end);
        yield return CheckSendScene(end);
        yield return CheckLedgerScene(end);
        yield return CheckMissingScene(end);
        yield return CheckStationScene(end);
        yield return CheckTempleScene(end);
        yield return CheckFareScene(end);
        yield return CheckNightScene(end);
        if(acceptChecks!=26 || completeChecks!=26 || !feedback.Muted)
        {Debug.LogError("GYH quest cues "+acceptChecks+" / "+completeChecks);Application.Quit(75);yield break;}
        Debug.Log("GYH quest cues: "+acceptChecks+" accepts, "+completeChecks+" completions, effects muted");
        yield return CheckTuho(end);
        yield return CheckFishing(end);
        quests=new FerryQuests();
        Scene(false);
        // Other camera and animation checks use the isolated ferryman.
        fight=new Encounter();
        guide.Pose(motor,fight);
        Upload(playerMesh,guide);
        Follow();
        yield return end;
        foreach(float angle in new[]{.31f,-.92f,2.62f,0f})
        {
            keeperYaw=angle;keeperZoom=angle==0?1:0;
            KeeperCamera();
            yield return end;
            CaptureScene(angle==0?"keeper-face":angle>2?"keeper-back":angle<0?"keeper-side":"keeper");
        }
        keeperYaw=-.58f;keeperZoom=.965f;
        KeeperCamera();
        yield return end;
        CaptureScene("keeper-profile");
        keeperZoom=0;
        motor.Yaw=Mathf.PI-.48f;
        motor.Pitch=.246f;
        motor.Zoom=4.6f;
        Follow();
        yield return end;
        CaptureScene("front");
        portrait=true;
        for(int j=0;j<3;j++)
        {
            portraitYaw=.18f+j*.61f;
            Follow();
            yield return end;
            CaptureScene("portrait"+j);
            SetStyle(1);
            yield return end;
            CaptureScene("sculpt"+j);
            SetStyle(2);
            guide.Pose(motor,fight);
            Upload(playerMesh,guide);
            yield return end;
            CaptureScene("painted"+j);
            SetStyle(3);
            guide.Pose(motor,fight);
            Upload(playerMesh,guide);
            yield return end;
            CaptureScene("natural"+j);
            SetStyle(0);
            guide.Pose(motor,fight);
            Upload(playerMesh,guide);
        }
        float[] angles={0f,-.78f,-1.57f,1.57f,2.42f,.5f,-.55f};
        for(int j=0;j<angles.Length;j++)
        {
            portraitYaw=angles[j];
            Follow();
            yield return end;
            if(j>=5)
            {
                cam.transform.position+=Vector3.up*(j==5?.37f:-.177f);
                cam.transform.LookAt(World(guide.Face)-Vector3.up*.022f);
            }
            CaptureScene("turn"+j);
        }
        portrait=false;
        Follow();
        AimAtHand(true);
        yield return end;
        CaptureScene("grip");
        cam.nearClipPlane=.4f;
        var initial=fight;
        // Rehearse both distinct cooldowns, including a roll through the crest.
        fight=new Encounter();
        fight.Ghost=motor.Position+new V(.37f,0,3.61f);
        motor.Zoom=6.24f;
        motor.Pitch=.43f;
        bool rolled=false;
        for(int k=0;k<266;k++)
        {
            bool evade=!rolled && fight.State==ActionState.Warning && fight.Remaining<.211f;
            rolled|=evade;
            fight.Tick(1f/60,evade?1:0,0,false,evade,k==22,k==52,k==0);
            guide.Pose(motor,fight);
            Upload(playerMesh,guide);
            Follow();
            if(k==18 || k==30 || k==42 || k==65 || k==77 || (motor.Rolling && motor.Phase>.49f && motor.Phase<.525f))
            {
                yield return end;
                CaptureScene(k==18?"brand":k==30?"streak":k==42?"burst":k==65?"lotus":k==77?"bloom":"echo");
            }
            else if(k%6==0) yield return null;
        }
        Debug.LogFormat("GYH skills lotus={0} mark={1} ticks={2} hits={3} spirit={4} dodges={5}",
            fight.LotusCasts,fight.BrandCasts,fight.BurnTicks,fight.Hits,fight.Spirit,fight.Dodges);
        if(fight.LotusCasts!=1 || fight.BrandCasts!=1 || fight.BurnTicks!=5 || fight.Spirit!=68 || fight.Dodges<1)
        {
            Debug.LogError("GYH skill replay failed");
            Application.Quit(4);
            yield break;
        }
        fight=initial;
        guide.Pose(motor,fight);
        Upload(playerMesh,guide);
        Follow();
        fight=new Encounter();
        for(int i=0;i<29;i++)
        {
            fight.Tick(1f/60,0,1,false,false,false);
            guide.Pose(motor,fight);
        }
        motor.Yaw=-1.25f;
        motor.Zoom=4.85f;
        guide.Pose(motor,fight);
        Upload(playerMesh,guide);
        Follow();
        yield return end;
        CaptureScene("run");
        for(int i=0;i<7;i++)
        {
            fight.Tick(1f/60,0,0,false,false,false);
            guide.Pose(motor,fight);
        }
        Upload(playerMesh,guide);
        Follow();
        yield return end;
        CaptureScene("stop");
        fight=initial;
        guide.Pose(motor,fight);
        Upload(playerMesh,guide);
        motor.Yaw=yaw; motor.Pitch=pitch; motor.Zoom=zoom;
        Follow();
        for(int frame=0;frame<=1000;frame++)
        {
            if(frame==0 || frame==4 || frame==12 || frame==18 || frame==141 || frame==154 || frame==177 || frame==200 || fight.Finished)
            {
                yield return end;
                CaptureScene(frame.ToString());
                if(frame==141)
                {
                    keeperYaw=-.42f;
                    KeeperCamera();
                    yield return end;
                    CaptureScene("keeper-attack");
                    Follow();
                }
                if(frame==12)
                {
                    motor.Yaw=-.64f;
                    motor.Zoom=4.62f;
                    Follow();
                    yield return end;
                    CaptureScene("cast");
                    AimAtHand(false);
                    yield return end;
                    CaptureScene("hand");
                    cam.nearClipPlane=.4f;
                    portrait=true;
                    portraitYaw=.62f;
                    Follow();
                    yield return end;
                    CaptureScene("focus");
                    portrait=false;
                    motor.Yaw=yaw;
                    motor.Zoom=zoom;
                    Follow();
                }
                if(fight.Finished) break;
            }
            bool dodge=fight.State==ActionState.Warning && fight.Remaining<.22f;
            fight.Tick(1f/60,0,0,false,dodge,true);
            guide.Pose(motor,fight);
            Upload(playerMesh,guide);
            Follow();
            if(frame%8==0) yield return null;
        }
        Debug.Log("GYH music wrapped="+(score.isPlaying && score.time<score.clip.length-1)+" position="+score.time);
        Debug.Log("GYH smoke: "+fight.State+" hits="+fight.Hits+" dodges="+fight.Dodges);
        Application.Quit(fight.State==ActionState.Cleared ? 0 : 2);
    }

    Mesh MakeMesh(string title,Shapes source,bool dynamicMesh,bool smooth=false)
    {
        var node=new GameObject(title);
        node.transform.SetParent(transform,false);
        Mesh mesh=new Mesh { name=title, indexFormat=IndexFormat.UInt32 };
        node.AddComponent<MeshFilter>().sharedMesh=mesh;
        node.AddComponent<MeshRenderer>().sharedMaterial=ink;
        if(dynamicMesh)
        {
            mesh.MarkDynamic();
            Upload(mesh,guide);
            return mesh;
        }
        var vertices=new Vector3[source.Count];
        var surfaces=new Vector3[source.Count];
        var colors=new Color32[source.Count];
        var indices=new int[source.Count];
        for(int i=0;i<indices.Length;i++)
        {
            indices[i]=i;
            vertices[i]=World(source.Points[i]);
            surfaces[i]=World(source.Surface[i]);
            int v=source.Colors[i];
            colors[i]=new Color32((byte)(v>>16),(byte)(v>>8),(byte)v,255);
        }
        mesh.vertices=vertices;
        mesh.SetUVs(0,surfaces);
        mesh.colors32=colors;
        mesh.triangles=indices;
        if(smooth)mesh.normals=FoxNormals(vertices,surfaces);
        mesh.UploadMeshData(true);
        return mesh;
    }

    const MeshUpdateFlags StreamFlags=MeshUpdateFlags.DontRecalculateBounds |
        MeshUpdateFlags.DontValidateIndices | MeshUpdateFlags.DontResetBoneBounds;
    // Vertex positions use world space even when the actor is far from the ferry.
    internal static readonly Bounds FieldBounds=new Bounds(new Vector3(40,2,-222),new Vector3(168,36,748));
    // Identity indices and bounds only change when the active portrait changes.
    void ConfigureBody(Mesh mesh,int count)
    {
        mesh.Clear(false);
        mesh.SetVertexBufferParams(count,
            new VertexAttributeDescriptor(VertexAttribute.Position,VertexAttributeFormat.Float32,3,0),
            new VertexAttributeDescriptor(VertexAttribute.Color,VertexAttributeFormat.UNorm8,4,1),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord0,VertexAttributeFormat.Float32,3,2),
            new VertexAttributeDescriptor(VertexAttribute.TexCoord1,VertexAttributeFormat.Float32,3,3));
        mesh.SetIndexBufferParams(count,IndexFormat.UInt32);
        int[] indices=new int[count];
        for(int i=0;i<count;i++)indices[i]=i;
        mesh.SetIndexBufferData(indices,0,0,count,StreamFlags);
        var bounds=FieldBounds;
        mesh.subMeshCount=1;
        mesh.SetSubMesh(0,new SubMeshDescriptor(0,count){vertexCount=count,bounds=bounds},StreamFlags);
        mesh.bounds=bounds;
        if(colors==null || colors.Length<count) colors=new Color32[count];
    }

    void Upload(Mesh mesh,Guide body)
    {
        int n=body.Count;
        if(mesh.vertexCount!=n)ConfigureBody(mesh,n);
        int start=body.GhostStart,end=body.GhostEnd;
        ink.SetVector("_BodyOrigin",World(body.BodyOrigin));
        ink.SetVector("_BodyRight",World(body.BodyRight));
        ink.SetVector("_BodyUp",World(body.BodyUp));
        ink.SetVector("_BodyNorth",World(body.BodyNorth));
        for(int i=0;i<n;i++)
        {
            int v=body.Colors[i];
            colors[i].r=(byte)(v>>16);
            colors[i].g=(byte)(v>>8);
            colors[i].b=(byte)v;
            colors[i].a=(byte)(i<body.BodyCount?192:i>=start && i<end?0:160);
        }
        // V is three sequential floats. Upload the simulation buffers directly.
        mesh.SetVertexBufferData(body.Points,0,0,n,0,StreamFlags);
        mesh.SetVertexBufferData(colors,0,0,n,1,StreamFlags);
        mesh.SetVertexBufferData(body.Surface,0,0,n,2,StreamFlags);
        mesh.SetVertexBufferData(body.Smooth,0,0,n,3,StreamFlags);
        head.Sync(body,fight.Time);
        if(fight.Tiger)keeper.gameObject.SetActive(false);
        else if(!village || inspectKeeper)keeper.Sync(fight,body.Lantern);
    }

    float Radius { get { return Mathf.Min(Screen.width*.076f,Screen.height*.121f); } }
    Vector2 CastCenter { get { return new Vector2(Screen.safeArea.xMax-Radius*1.41f,Screen.safeArea.yMin+Radius*1.58f); } }
    Vector2 RollCenter { get { return CastCenter-new Vector2(Radius*1.95f,Radius*.33f); } }
    Vector2 LotusCenter { get {return CastCenter+new Vector2(-1.77f,1.46f)*Radius;} }
    Vector2 BrandCenter { get {return CastCenter+new Vector2(.031f,1.98f)*Radius;} }
    void SkillButton(Vector2 p,int index,string name,float cooldown,bool inRange)
    {
        float r=Radius,y=Screen.height-p.y;
        if(fight.StolenSkill==index-2)
        {
            Badge(index,p.x,y,r*.694f,.21f);
            TextAt(p.x,y,1.65f*r,.23f*r,"봉인",new Color(1,.68f,.45f));
            TextAt(p.x,y+.78f*r,2*r,.19f*r,name,new Color(.6f,.8f,.9f));
            return;
        }
        Badge(index,p.x,y,r*.694f,cooldown>0?.31f:inRange?1:.63f);
        if(cooldown>0)
            TextAt(p.x,y,1.5f*r,.296f*r,(Mathf.Ceil(cooldown*10)*.1f).ToString("0.0"),Color.white);
        TextAt(p.x,y+.78f*r,r*1.95f,.19f*r,name,new Color(1,.85f,.62f));
    }
    Vector2 BaseCenter { get { return new Vector2(Screen.safeArea.xMin+Radius*1.65f,Screen.safeArea.yMin+Radius*1.6f); } }
    void OnApplicationFocus(bool focused)
    {
        stickId=cameraId=castId=riverFinger=-1;
        axis=Vector2.zero;
        mouseLook=mouseAction=false;
    }
    void Update()
    {
        if(smokeTest) return;
        if(frameRun!=null){frameRun.Step(this);return;}
        UpdateScore();
        if(Input.GetKeyDown(KeyCode.N))
        {
            feedback.Muted=!feedback.Muted;
            PlayerPrefs.SetInt("GYH.EffectsOff",feedback.Muted?1:0);
        }
        if(CalmWater)
        {
            riverCalm+=Mathf.Min(.1f,Time.unscaledDeltaTime);
            if(riverCalm>=2.24f){EndSurge();return;}
            Follow();
            return;
        }
        if(fight.BossFilm>0)
        {
            OnApplicationFocus(true);
            blockMouse=true;
            if(fight.FilmAge>.38f && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return) ||
                Input.GetMouseButtonDown(0) || (Input.touchCount>0 && Input.GetTouch(0).phase==TouchPhase.Began)))
                fight.EndBossCut();
            else fight.Tick(Mathf.Min(.1f,Time.unscaledDeltaTime),0,0,false,false,false);
            RefreshHero();
            return;
        }
        if(!Chasing)
        {
            if(ChartInput() || StoryInput())return;
            if(Input.GetKeyDown(KeyCode.V)) SetStyle((style+1)%4);
            if(Input.GetKeyDown(KeyCode.Escape)) Application.Quit();
            if(!WakeFight && Input.GetKeyDown(KeyCode.H) && fight.State==ActionState.Waiting)
            {
                inspectKeeper=!inspectKeeper;
                portrait=false; keeperYaw=.31f; keeperZoom=0;
            }
            if(!WakeFight && Input.GetKeyDown(KeyCode.C) && fight.State==ActionState.Waiting)
            {
                inspectKeeper=false;
                portrait=!portrait;
                portraitYaw=.18f;
            }
            if(!fight.Roaming && !fight.Tiger && !fight.Rescue && !motor.Willow && Input.GetKeyDown(KeyCode.R)){Scene(false);return;}
        }
        bool toggleLight=!Chasing && Input.GetKeyDown(KeyCode.L);
        bool attackButtons=!Chasing && (!village || fight.InRange);
        bool roll=Input.GetKeyDown(KeyCode.Space);
        bool lotus=Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1);
        bool brand=Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2);
        float scale=3.8f/Mathf.Max(1,Screen.height);
        for(int i=0;i<Input.touchCount;i++)
        {
            Touch t=Input.GetTouch(i);
            if(t.phase==TouchPhase.Began)
            {
                if(!Chasing && ShowStory && potion.Contains(canvas.Local(t.position)))continue;
                if(!Chasing && ShowStory && sightButton.Contains(canvas.Local(t.position))){toggleLight=true;continue;}
                if(attackButtons && (t.position-LotusCenter).magnitude<Radius*.81f) lotus=true;
                else if(attackButtons && (t.position-BrandCenter).magnitude<Radius*.81f) brand=true;
                else if(attackButtons && (t.position-CastCenter).magnitude<Radius) castId=t.fingerId;
                else if((t.position-RollCenter).magnitude<Radius) roll=true;
                else if(t.position.x<Screen.width*.43f && stickId<0)
                {
                    stickId=t.fingerId;
                    stickOrigin=t.position;
                }
                else if(cameraId<0) cameraId=t.fingerId;
            }
            bool up=t.phase==TouchPhase.Ended || t.phase==TouchPhase.Canceled;
            if(t.fingerId==castId && up) castId=-1;
            if(t.fingerId==stickId)
            {
                axis=up ? Vector2.zero:Vector2.ClampMagnitude((t.position-stickOrigin)/Radius,1);
                if(up) stickId=-1;
            }
            if(t.fingerId==cameraId)
            {
                if(up) cameraId=-1;
                else if(t.phase==TouchPhase.Moved)
                    motor.Look(t.deltaPosition.x*scale,-t.deltaPosition.y*scale,0);
            }
        }
        Vector2 mouse=Input.mousePosition;
        if(!blockMouse && Input.GetMouseButtonDown(0))
        {
            toggleLight|=ShowStory && sightButton.Contains(canvas.Local(mouse));
            bool areaClick=(mouse-LotusCenter).magnitude<Radius*.81f;
            bool markClick=(mouse-BrandCenter).magnitude<Radius*.81f;
            bool rollClick=!areaClick && (mouse-RollCenter).magnitude<Radius;
            mouseAction=toggleLight || areaClick || markClick || rollClick;
            roll|=rollClick;
            lotus|=areaClick;
            brand|=markClick;
        }
        if(!Chasing && toggleLight && ShowStory)ToggleLantern();
        bool cast=Input.GetKey(KeyCode.J) || Input.GetKeyDown(KeyCode.J) || castId>=0
                  || (!blockMouse && !mouseAction && (Input.GetMouseButtonDown(0) || Input.GetMouseButton(0)));
        if(Input.GetMouseButtonDown(1)) { lastMouse=mouse; mouseLook=true; }
        if(!Input.GetMouseButton(1)) mouseLook=false;
        Vector2 drag=mouseLook?mouse-lastMouse:Vector2.zero;
        lastMouse=mouse;
        float dt=Mathf.Min(.1f,Time.deltaTime);
        float orbit=drag.x*scale+(Key(KeyCode.E)-Key(KeyCode.Q))*dt*1.95f;
        if(inspectKeeper)
        {
            keeperYaw+=orbit;
            keeperZoom=Mathf.Clamp01(keeperZoom+Input.mouseScrollDelta.y*.16f);
        }
        else if(portrait) portraitYaw-=orbit;
        else motor.Look(orbit,-drag.y*scale,Input.mouseScrollDelta.y*.45f);
        Vector2 keys=new Vector2(Key(KeyCode.D,KeyCode.RightArrow)-Key(KeyCode.A,KeyCode.LeftArrow),
                                 Key(KeyCode.W,KeyCode.UpArrow)-Key(KeyCode.S,KeyCode.DownArrow));
        Vector2 move=stickId>=0 ? axis:keys;
        if(cast || roll || lotus || brand || move.sqrMagnitude>.0025f) portrait=inspectKeeper=false;
        if(Chasing)
        {
            StepMarket(dt,move,roll);
            return;
        }
        int beforeXp=fight.Hero.Total;
        bool walking=Input.GetKey(KeyCode.LeftShift)||Input.GetKey(KeyCode.RightShift);
        if(ShyDeer && stickId>=0 && !fight.LanternLit && (motor.Position-quests.SnowTarget).Length<8)walking=true;
        int coinsBefore=quests.Myeongjeon,priorSlain=quests.FareSlain;
        if(wishes!=0 && (wishTime-=dt)<=0){wishes&=wishes-1;wishTime=2.68f;}
        int killsBefore=fight.FieldKills;
        int aliveBefore=fight.Alive;
        fight.Tick(dt,move.x,move.y,walking,roll,cast,lotus,brand,feedback.Pause(dt));
        if(WakeFight)
        {
            if(fight.Alive==0)AfterWake();
            else RefreshHero();
            return;
        }
        if(ShyDeer)SnowApproach(dt);
        if(fight.Targets!=null)aliveBefore=fight.Alive+fight.FieldKills-killsBefore;
        if(fight.Alive<aliveBefore)
        {
            int drops=quests.CollectHunt(fight,aliveBefore,coinDice);
            if(drops>0)Tell("엽전 "+drops+"개 획득");
        }
        if(motor.Vale && quests.FollowHooves(fight))
        {
            SaveBook();
            if(quests.Hooves==4)Tell("대숲에서 망자들이 나타났어요.");
            else if(quests.Missing!=MissingStep.Trail)Tell(MissingGoal());
        }
        if(fight.Gatekeeper && EndGatekeeper())return;
        if(fight.General && EndGeneral())return;
        if(fight.Trial && EndTrial())return;
        if(fight.Tiger && !mouseLook && cameraId<0 && Mathf.Abs(orbit)<.0001f)
            fight.TrackTiger(dt);
        if((fight.DreamLord || fight.InkJudge || fight.Sentencer || fight.Trial || fight.General || fight.Oblivion && fight.Pursuers>0 || fight.Gatekeeper && fight.SoulBell<=0) && !fight.Finished && !mouseLook && cameraId<0 && Mathf.Abs(orbit)<.0001f)
        {
            V dir=(fight.Forgery?(fight.OriginalLit?fight.Original:Tribunal.Arena):fight.Sealed?(fight.PageSeen?fight.Mobs[1].Position:MistVale.Court):fight.Mobs[0].Position)-motor.Position;
            if(dir.Length>1)motor.Yaw=Mathf.MoveTowardsAngle(motor.Yaw*Mathf.Rad2Deg,Mathf.Atan2(dir.x,dir.z)*Mathf.Rad2Deg,130*dt)*Mathf.Deg2Rad;
        }
        if(fight.Surge || fight.EchoFight)
        {
            if(CalmWater)
            {
                SaveBook();
                riverCalm=0;
                OnApplicationFocus(true);
                RefreshHero();
                return;
            }
            if(fight.EchoFight && EndEchoIfNeeded())return;
            if(!fight.Finished && !motor.Rolling && !mouseLook && cameraId<0 && Mathf.Abs(orbit)<.0001f)
            {
                V d=fight.Mobs[0].Position-motor.Position;
                if(d.Length>.8f)motor.Yaw=Mathf.MoveTowardsAngle(motor.Yaw*Mathf.Rad2Deg,
                    Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg,135*dt)*Mathf.Deg2Rad;
            }
        }
        if(fight.Nets && EndNetsIfNeeded())return;
        if(fight.Rescue && fight.State==ActionState.Cleared){EndAmbush();return;}
        if(fight.Alive<aliveBefore || fight.Hero.Total!=beforeXp || (fight.State==ActionState.Cleared && quests.Main==QuestStage.Investigated))SaveBook();
        if(motor.Garden && fight.Alive<aliveBefore && fight.Alive==0){DreamBattleEnd();return;}
        if(motor.WolhaVillage && fight.Alive<aliveBefore && fight.Alive==0){MoonBattleEnd();return;}
        if(fight.Oblivion && fight.Alive<aliveBefore){LookToName();Tell("망각귀를 물리쳤어요. 주민들에게 이름패를 돌려주세요.");}
        if(fight.Sentencer && quests.Verdict==VerdictStep.Scroll){FinishSentencer();return;}
        if(fight.Jailers && fight.Alive<aliveBefore)Tell(fight.ReleaseGuards?AnswerGoal():VerdictGoal());
        if(quests.Myeongjeon>coinsBefore)
        {
            CollectMemories(priorSlain);
            Tell("명전 +"+(quests.Myeongjeon-coinsBefore)+"    "+quests.Myeongjeon+" / "+FerryQuests.FareCost+
                (quests.Fare==QuestStage.Ready?"    무진에게 돌아가세요.":""));
        }
        if(fight.Tiger && !fight.Finished && (motor.Position-Encounter.Den).Length>12.5f)
        {
            Scene(true,true);
            Tell("숲을 벗어났어요. 발자국에서 다시 시작하세요.");
            return;
        }
        if(!village && !fight.Tiger && !fight.Finished && motor.Position.z< -10.25f)
        {
            Scene(true,true);
            Tell("나루를 벗어나 전투가 끝났다.");
            return;
        }
        guide.Pose(motor,fight);
        Upload(playerMesh,guide);
        Follow();
    }
    static int Key(KeyCode key,KeyCode alt=KeyCode.None)
    {
        return (Input.GetKey(key)||(alt!=KeyCode.None && Input.GetKey(alt))) ? 1:0;
    }
    void Follow()
    {
        SyncBankAir();
        cam.farClipPlane=motor.Position.z> -100 && !motor.Vale?264:150;
        SyncFerry();
        SyncSight();
        SyncFlood();
        SyncShrine();
        ink.SetFloat("_ShrineDusk",fight.ShrineDark?Mathf.Clamp01(fight.FilmAge*.91f):0);
        ink.SetFloat("_Sight",fight.LanternLit?1:0);
        ink.SetVector("_Lantern",World(guide.Lantern));
        ink.SetVector("_Face",World(guide.Face));
        ink.SetVector("_Hero",World(motor.Position));
        ink.SetFloat("_PastVillage",Remembering && quests.AtRecollection && !BackAtGate?1:0);
        if(fight.Oblivion && fight.Pursuers>0 && fight.Alive>0)
        {
            var center=fight.Mobs[0].Position;
            ink.SetVector("_ShadeFocus",new Vector4(center.x,center.y+1.5f,center.z,1));
        }
        else ink.SetVector("_ShadeFocus",Vector4.zero);
        ink.SetFloat("_Tuck",Mathf.Clamp01(Mathf.Sin(Mathf.PI*motor.Phase)*2.65f));
        ink.SetVector("_Ghost",fight.TigerHidden || fight.Spirit==0 || (village && !inspectKeeper) ? new Vector3(100,0,100):World(fight.Ghost));
        ink.SetFloat("_Clock",fight.Time);
        ink.SetFloat("_Blink",guide.Blink);
        ink.SetVector("_Expression",new Vector4(guide.Focus,guide.Smile,guide.Wince,guide.Gaze));
        cam.transform.position=World(motor.Eye);
        var aim=World(motor.Target);
        if((fight.General || fight.Gatekeeper || fight.Sentencer || fight.InkJudge || fight.DreamLord) && !portrait && !fight.Finished)
        {
            // The staff and the face must clear the warning banner at casting distance.
            float distance=(World(fight.Mobs[0].Position)-World(motor.Position)).magnitude;
            aim.y+=Mathf.SmoothStep(0,.69f,(distance-1.1f)/5.3f);
        }
        cam.transform.LookAt(aim);
        cam.fieldOfView=portrait?25:fight.Nets || fight.Surge?53:47;
        if(fight.Tiger && !tiger)tiger=TigerView.Create(transform);
        if(tiger)tiger.Sync(fight);
        if(fight.DreamLord || fight.InkJudge || fight.Sentencer || (fight.Oblivion && fight.Alive>0) || fight.KeeperDuel || fight.Tiger || fight.EchoFight || fight.Surge || fight.Trial || fight.General || fight.Gatekeeper)
        {
            bool visible=fight.BossFilm<=0;
            if(traveler.activeSelf!=visible)traveler.SetActive(visible);
            if(head.gameObject.activeSelf!=(visible && guide.Sculpted))head.gameObject.SetActive(visible && guide.Sculpted);
        }
        drowned.Sync(fight,portrait || inspectKeeper || fight.EchoFight || motor.Vale || fight.BossFilm>0);
        SyncVale();SyncStation();SyncTemple();
        SyncEcho();
        SyncPaper();
        SyncSend();
        SyncSpiritPair();
        SyncCourt();SyncMarket();SyncFishing();SyncWitness();SyncAnswer();SyncMoon();SyncDream();SyncSeolhwa();
        if(feedback)feedback.Sync(fight,guide,head,portrait || inspectKeeper,OnRiver && !WakeFight,
            fogPath && valeRoot && valeRoot.activeSelf && page==Page.Play);
        if(CalmWater)
        {
            feedback.AfterStorm(fight,riverCalm);
            return;
        }
        if(fight.BossFilm>0){if(fight.DreamLord)NightmareShot();else if(fight.InkJudge)RegisterShot();else if(fight.Sentencer)SentenceShot();else if(fight.Oblivion)ShadeShot();else if(fight.Gatekeeper)GateShot();else if(fight.General)GeneralShot();else if(fight.Trial)WardenShot();else if(fight.Surge)RiverShot();else if(fight.EchoFight)EchoShot();else if(fight.Tiger)TigerShot();else KeeperShot();return;}
        if(fight.Forgery && !fight.Finished){EdictCamera();return;}
        if(SnowTalk){SnowCamera();return;}
        if(DreamTalk){DreamCamera();return;}
        if(MoonTalk){MoonCamera();return;}
        if(AnswerTalk){AnswerCamera();return;}
        if(WitnessTalk){WitnessCamera();return;}
        if(ReadingVerdict){VerdictCamera();return;}
        if(Remembering){ForgottenCamera();return;}
        if(NamesTalk){NamesCamera();return;}
        if(OnRiver || NightOffer){NightCamera();return;}
        if(RiverCamera())return;
        if(Chasing){ChaseCamera();return;}
        if(Talking){TalkCamera();if(TempleTalk)GateLights();return;}
        if(inspectKeeper){KeeperCamera();return;}
        if(portrait)cam.nearClipPlane=.07f;
        else if(!smokeTest)cam.nearClipPlane=.4f;
        if(portrait)
        {
            float angle=portraitYaw-motor.Facing;
            cam.transform.position=World(guide.Face)+new Vector3(-Mathf.Sin(angle)*1.09f,.019f,Mathf.Cos(angle)*1.09f);
            cam.transform.LookAt(World(guide.Face)-Vector3.up*.028f);
        }
    }
    void Circle(Vector2 center,float r,Color tint)
    {
        GUI.color=tint;
        GUI.DrawTexture(new Rect(center.x-r,Screen.height-center.y-r,2*r,2*r),disc);
    }
    void Fill(Rect rect,Color color)
    {
        GUI.color=color;
        GUI.DrawTexture(rect,Texture2D.whiteTexture);
    }
    void TextAt(float x,float y,float width,float size,string text,Color color)
    {
        label.fontSize=Mathf.Max(11,Mathf.RoundToInt(size));
        Rect box=new Rect(x-width*.5f,y-size,width,size*2);
        GUI.color=Color.white;
        label.normal.textColor=Color.black;
        GUI.Label(new Rect(box.x+1,box.y+2,box.width,box.height),text,label);
        label.normal.textColor=color;
        GUI.Label(box,text,label);
    }
    void GrowthHud(float top,float r,float w,Color gold)
    {
        if(fight.Finished)return;
        HeroProgress hero=fight.Hero;
        if(hero.Level>fight.StartingLevel && fight.Time-fight.LevelUpTime<2.1f)
        {
            float mid=w*.5f, line=top+1.51f*r;
            Fill(new Rect(mid-3.2f*r,line-.31f*r,6.4f*r,.62f*r),new Color(.055f,.036f,.06f,.78f));
            Fill(new Rect(mid-3.2f*r,line-.31f*r,6.4f*r,1),gold);
            Fill(new Rect(mid-3.2f*r,line+.31f*r,6.4f*r,1),gold);
            TextAt(mid,line,6.4f*r,.246f*r,"레벨 업   Lv. "+hero.Level+"    공격력 "+hero.Attack+" (+1)    최대 체력 +"+HeroProgress.HealthPerLevel,gold);
        }
    }
    void OnGUI()
    {
        if(CalmWater || fight.BossFilm>0 || mapOpen || Event.current.type!=EventType.Repaint || (WakeFight?raidAge<1.4f:page!=Page.Play) || ResultOpen || (motor.Vale && fight.Finished)) return;
        float r=Radius;
        Color gold=new Color(1,.82f,.5f,.92f),blue=new Color(.03f,.075f,.135f,.78f);
        if(label==null) label=new GUIStyle(GUI.skin.label){alignment=TextAnchor.MiddleCenter,fontStyle=FontStyle.Bold,font=korean};
        float mid=Screen.width*.5f, top=Screen.height-Screen.safeArea.yMax+.45f*r;
        float w=Screen.width;
        if(inspectKeeper)
        {
            TextAt(mid,Screen.height-.48f*r,w,.2f*r,"나루지기     Q / E 회전     휠 확대     H 돌아가기",Color.white);
            return;
        }
        if(portrait)
        {
            TextAt(mid,Screen.height-1.02f*r,w,.36f*r,HeroName,gold);
            TextAt(mid,Screen.height-.48f*r,w,.19f*r,(style==0?"애니메이션풍":guide.Sculpted?"입체 얼굴":guide.Webtoon?"웹툰풍":"기존 얼굴")+"     V 얼굴 전환     Q / E 회전     C 돌아가기",Color.white);
            return;
        }
        if(fight.Hurt>.1f) Fill(new Rect(0,0,w,Screen.height),new Color(.95f,.05f,.02f,fight.Hurt*.44f));
        GrowthHud(top,r,w,gold);
        if(fight.Roaming && fight.Finished)
        {
            Fill(new Rect(0,0,w,Screen.height),new Color(.01f,.025f,.07f,.67f));
            TextAt(mid,Screen.height*.41f,w,.42f*r,"쓰러졌어요",gold);
            TextAt(mid,Screen.height*.56f,w,.24f*r,motor.Willow?"화면을 누르면 버들마을 선착장에서 다시 시작해요.":"화면을 누르면 주막에서 다시 시작해요.",Color.white);
            return;
        }
        if(village)
        {
            ActionButtons(r,blue,gold,Chasing || !fight.InRange);
            return;
        }
        if(fight.Rescue || fight.Nets || fight.Surge || fight.EchoFight){AmbushHud(mid,top,w,r,blue,gold);return;}
        ActionButtons(r,blue,gold,false);
        if(!Application.isMobilePlatform)
        {
            TextAt(mid-r,Screen.height-.37f*r,w*.73f,.19f*r,fight.Tiger?"WASD 이동    J 부적    Space 구르기    1 금련진    2 홍염부    3 물약":"WASD 이동    좌클릭 / J 부적    Space 구르기    우클릭 시점    "+(fight.State==ActionState.Waiting?"C "+HeroName+"    H 나루지기":"R 다시 시작")+(quiet?"    M 음악 켜기":"    M 음악 끄기")+(feedback!=null && feedback.Muted?"    N 효과음 켜기":"    N 효과음 끄기"),Color.white);
        }
        GUI.color=Color.white;
    }
    void ActionButtons(float r,Color blue,Color gold,bool movementOnly)
    {
        Vector2 stick=stickId<0 ? BaseCenter:stickOrigin;
        if(Application.isMobilePlatform || stickId>=0)
        {
            Circle(stick,r,new Color(1,1,1,.28f));
            Circle(stick,r*.96f,blue);
            Circle(stick+axis*(r*.66f),r*.33f,gold);
        }
        Vector2 button=RollCenter;
        Badge(1,button.x,Screen.height-button.y,.76f*r,motor.Cooldown>0?.35f:1);
        if(motor.Cooldown>0) TextAt(button.x,Screen.height-button.y,r*2,.3f*r,motor.Cooldown.ToString("0.0"),gold);
        TextAt(button.x,Screen.height-button.y+.84f*r,r*2,.19f*r,"구르기",gold);
        if(movementOnly){GUI.color=Color.white;return;}
        SkillButton(LotusCenter,3,Application.isMobilePlatform?"금련진":"1  금련진",fight.LotusCooldown,fight.LotusReady);
        SkillButton(BrandCenter,4,Application.isMobilePlatform?"홍염부":"2  홍염부",fight.BrandCooldown,!fight.Shrouded);
        Badge(2,CastCenter.x,Screen.height-CastCenter.y,.93f*r,1-.47f*fight.CastDelay/Encounter.CastPeriod);
        TextAt(CastCenter.x,Screen.height-CastCenter.y+1.01f*r,r*2,.19f*r,fight.CounterReady?"반격 부적":"부적",fight.CounterReady?new Color(.52f,1,.96f):gold);
        GUI.color=Color.white;
    }
    void OnDestroy()
    {
        if(mirror) mirror.targetTexture=null;
        if(reflection) { reflection.Release(); Destroy(reflection); }
        foreach(var icon in badges) if(icon) { icon.Release(); Destroy(icon); }
        Destroy(hostMesh); Destroy(ropeMesh); Destroy(lampMesh);
        Destroy(trailMesh); Destroy(shrineMesh); Destroy(trackMesh);
        river?.Dispose();
        Destroy(keyTap); Destroy(witnessPrint);
        Destroy(warmLamp); Destroy(blueLamp); Destroy(potionIcon);
        Destroy(bellBrass); Destroy(bellChime); Destroy(bellMesh); Destroy(shoeMesh); Destroy(spiritMesh); Destroy(soulInk);
        foreach(var prop in floodMeshes)Destroy(prop);
        ReleaseTackle();
        Destroy(censerBody);Destroy(censerMist);
        Destroy(censerMetal);Destroy(censerAir);
        Destroy(doorInk);Destroy(twinInk);Destroy(pilgrimInk);Destroy(terrainInk);Destroy(riderShade);Destroy(peopleShade);
        Destroy(mealInk);Destroy(steamInk);
        ReleaseWell();
        foreach(var silk in pastSilk)Destroy(silk);
        foreach(var prop in hillMeshes)Destroy(prop);
        ReleaseEcho();
        Destroy(judgeInk);Destroy(monkInk);
        Destroy(echoGhostInk);Destroy(echoTraceInk);
        ReleasePaper();
        ReleaseSend();
        if(roomInk)Destroy(roomInk);
        if(marketInk)Destroy(marketInk);
        foreach(var mesh in valeMeshes)Destroy(mesh);
        Destroy(courtFire);Destroy(tribunalInk);Destroy(sentenceInk);Destroy(seoyulInk);Destroy(oblivionInk);Destroy(mujinInk);Destroy(wandererInk);
        foreach(var mesh in courtMeshes)Destroy(mesh);
        Destroy(foxFur);Destroy(foxLight);Destroy(foxLightMesh);
        ReleaseSeolhwa();
        Destroy(coatMaterial);Destroy(coatMesh);Destroy(coatGrain);
        Destroy(skiffMesh); Destroy(willowMesh);
        ReleaseShade();Destroy(pineSpray); Destroy(riverAir); Destroy(airLight);
        Destroy(bankMesh); Destroy(stageMesh); Destroy(playerMesh); Destroy(ink); Destroy(disc); Destroy(korean);
    }
}

