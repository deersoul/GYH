using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    const string BookKey="GYH.Soha.Ferry.v1";
    static FerryQuests LoadBook(string key)
    {
        string data=PlayerPrefs.GetString(key,"");
        if(data.Length>0)return JsonUtility.FromJson<FerryQuests>(data);
        return new FerryQuests{TotalXp=key==BookKey?PlayerPrefs.GetInt(ExperienceKey,0):0};
    }
    static void StoreBook(string key,FerryQuests book)
    {
        // One snapshot includes the claim flags and the rewards they granted.
        PlayerPrefs.SetString(key,JsonUtility.ToJson(book));
        PlayerPrefs.Save();
    }
    FerryQuests quests=new FerryQuests();
    void SaveBook()
    {
        quests.Record(fight);
        if(!smokeTest && frameRun==null) StoreBook(BookKey,quests);
    }

    // Only confirmed transitions can play a cue. Merely opening a page, loading
    // a book or reaching the report stage must stay quiet.
    int acceptChecks,completeChecks;
    void SaveQuest(QuestStage before,QuestStage after)
    {
        SaveBook();
        bool completed=after==QuestStage.Complete && before!=QuestStage.Complete;
        bool accepted=before==QuestStage.Available && after==QuestStage.Accepted;
        if(!completed && !accepted)return;
        feedback.QuestSound(completed);
        if(smokeTest)
        {
            if(completed)completeChecks++;else acceptChecks++;
            Debug.Log("GYH quest sound "+(completed?"complete":"accept")+" "+page);
        }
    }

    enum Page { Play, Intro, Menu, Detail, Receipt, Knot, Delivery, Delivered, HuntReward, GuestReward, Soul, Letter, Bell, Farewell, RiverHost, Signal, Approach, Gilsang, Passage, Sailing, Flood, FloodReward, Shrine, ShrineReward, Echo, EchoReward, Paper, PaperReward, Court, Toss, Send, Ledger, Missing, Station, Temple, Fare, NightOffer, NightBoat, Names, Forgotten, Fishing, Verdict, Witness, Answer, Wolha, Dream, Finale, Snow, Market }
    Page page;
    StoryCanvas canvas;
    bool village, mainTopic,blockMouse;
    int levelBeforeClaim;
    float pageTime,noticeTime;
    string notice;
    GameObject hostess,knot,lantern;
    GuideHead hostHead,sisterHead;
    InnkeeperBody sisterBody;
    GameObject sister,trail,shrineLight;
    Mesh trailMesh,shrineMesh,trackMesh;
    GameObject tracks;
    bool deliveryTopic;
    InnkeeperBody hostBody;
    GameObject traveler;
    Mesh hostMesh,ropeMesh,lampMesh;
    readonly GameObject[] apparitions=new GameObject[souls.Length];
    Mesh spiritMesh;
    Material soulInk;
    void SetupSight()
    {
        spiritMesh=MakeMesh("Wandering soul",new SpiritPath(),false);
        GameObject first=transform.Find("Wandering soul").gameObject;
        soulInk=new Material(Resources.Load<Shader>("SpiritSight"));
        first.GetComponent<MeshRenderer>().sharedMaterial=soulInk;
        first.layer=2;
        SetupSpirits();
        for(int i=0;i<souls.Length;i++)
        {
            var soul=apparitions[i]=i==0?first:Instantiate(first,transform);
            soul.transform.SetPositionAndRotation(World(souls[i]),Quaternion.Euler(0,soulYaw[i],0));
            soul.SetActive(false);
        }
        tracks.GetComponent<MeshRenderer>().sharedMaterial=soulInk;
        trail.GetComponent<MeshRenderer>().sharedMaterial=soulInk;
    }
    void SyncSight()
    {
        if(!soulInk)return;
        bool lit=village && fight.LanternLit && (page==Page.Play || WithSoul || InspectingItem) && !inspectKeeper && !portrait;
        if(lit)
        {
            soulInk.SetVector("_Hero",World(motor.Position));
        }
        for(int i=0;i<souls.Length;i++)
        {
            bool visible=lit && fight.Reveals(souls[i]) && (page==Page.Play || (WithSoul && i==speakerId))
                && (page==Page.Farewell || ((i!=0 || quests.Flower!=QuestStage.Complete)
                    && (i!=FerryQuests.GuestSoul || !quests.GuestGone)));
            if(apparitions[i].activeSelf!=visible)apparitions[i].SetActive(visible);
        }
        // The trail extends six metres towards the village. Fade individual prints at its edge.
        bool showShoes=lit && (quests.Flower==QuestStage.Accepted || page==Page.Letter) && fight.Reveals(FerryQuests.Shoes);
        if(shoes.activeSelf!=showShoes)shoes.SetActive(showShoes);
        SyncBell(lit);
        bool paws=lit && quests.Hunting && page==Page.Play;
        bool steps=lit && quests.HasMedicine && page==Page.Play;
        if(tracks.activeSelf!=paws)tracks.SetActive(paws);
        if(trail.activeSelf!=steps)trail.SetActive(steps);
    }
    void ToggleLantern()
    {
        if(!fight.Surge && motor.Willow && OldPier.BeyondBank(motor.Position) && fight.LanternLit)
        {
            Tell("버들마을에 도착하면 등불을 끌 수 있어요.");
            return;
        }
        fight.LightLantern(!fight.LanternLit);
        SyncPaper();
        noticeTime=0;
    }
    Texture2D warmLamp,blueLamp;
    static Texture2D LanternIcon(bool lit)
    {
        const int n=192;
        var pixels=new Color32[n*n];
        Color bronze=new Color(.39f,.173f,.061f),gold=new Color(1,.826f,.415f);
        Color glow=lit?new Color(.023f,.93f,.91f):new Color(1,.514f,.068f);
        for(int j=0;j<n;j++)for(int i=0;i<n;i++)
        {
            float x=(i+.5f)*2/n-1,y=(j+.5f)*2/n-1;
            float a=Mathf.Abs(x), r=Mathf.Sqrt(x*x+y*y);
            float highlight=.5f+.5f*Mathf.Cos(x*9+.75f);
            Color metal=Color.Lerp(bronze,gold,highlight);
            Color c=new Color(glow.r,glow.g,glow.b,.62f*Mathf.Exp(-3.72f*r*r));
            float arch=Mathf.Sqrt(x*x+(y-.59f)*(y-.59f));
            if(y>.59f && Mathf.Abs(arch-.301f)<.026f)c=gold;
            float w=.566f-.47f*y*y;
            if(a<w && Mathf.Abs(y)<.493f)
            {
                float u=x/w;
                float band=y-.065f*u*u;
                c=Color.Lerp(glow,Color.white,Mathf.Clamp01(1.036f-.87f*u*u-1.8f*y*y));
                c*=.947f+.053f*Mathf.Cos(band*63);
                if(a>w-.034f || Mathf.Abs(Mathf.Abs(u)-.63f)<.039f)c=bronze;
                if(Mathf.Abs(Mathf.Abs(band)-.339f)<.024f)c=Color.Lerp(metal,bronze,.5f);
                c.a=1;
            }
            float lip=Mathf.Abs(y);
            if(lip>.432f && lip<.617f && a<.514f-(lip-.432f)*1.35f)
                c=lip<.46f || Mathf.Abs(lip-.526f)<.018f?gold:metal*.72f+new Color(0,0,0,.28f);
            if((lip>.593f && lip<.685f && a<.22f) || (a<.036f && y<-.61f && y>-.82f))c=metal;
            if(a+Mathf.Abs(y+.72f)<.119f)c=gold;
            if(y<-.78f && y>-.97f && a<.056f+(-y-.78f)*.35f)
                c=Color.Lerp(new Color(.71f,.019f,.013f),new Color(1,.49f,.12f),highlight);
            pixels[j*n+i]=c;
        }
        var icon=new Texture2D(n,n,TextureFormat.RGBA32,true){wrapMode=TextureWrapMode.Clamp};
        icon.SetPixels32(pixels);icon.Apply(true,true);
        return icon;
    }
    void DrawLantern(StoryCanvas s)
    {
        bool lit=fight.LanternLit;
        Color c=lit?jade:amber;
        Rect r=sightButton;
        s.Round(r,12,c);
        s.Round(Inset(r,1.5f),11,inkBlue);
        s.Image(lit?blueLamp:warmLamp,new Rect(r.x+2,r.y+1,52,52),Color.white,Color.white);
        s.Text(r.x+96,r.center.y,16,(Application.isMobilePlatform?"":"L  ")+(lit?"등불 끄기":"등불 켜기"),c,true);
    }
    void SetupStory()
    {
        potionIcon=Flask(); warmLamp=LanternIcon(false); blueLamp=LanternIcon(true);
        LoadOpening();
        hostMesh=MakeMesh("Inn hostess",new InnProps(Landmark.Inn),false);
        ropeMesh=MakeMesh("Seven knots",new InnProps(Landmark.Rope),false);
        lampMesh=MakeMesh("Lost light",new InnProps(Landmark.Lantern),false);
        hostess=transform.Find("Inn hostess").gameObject;
        hostBody=InnkeeperBody.Create(hostess.transform,World(FerryQuests.Inn));
        hostHead=GuideHead.CreateHost(hostess.transform);
        sister=new GameObject("솔재마을 연이");
        sister.transform.SetParent(transform,false);
        sisterBody=InnkeeperBody.Create(sister.transform,World(FerryQuests.Yeoni),true);
        sisterHead=GuideHead.CreateHost(sister.transform);
        sister.SetActive(false);
        trackMesh=MakeMesh("Tiger tracks",new ClawTrail(),false);
        tracks=transform.Find("Tiger tracks").gameObject;
        trailMesh=MakeMesh("Pine pass path",new PassClues(false),false);
        shrineMesh=MakeMesh("Shrine light",new PassClues(true),false);
        trail=transform.Find("Pine pass path").gameObject;
        shrineLight=transform.Find("Shrine light").gameObject;
        SetupSight();
        traveler=transform.Find("Spirit guide").gameObject;
        knot=transform.Find("Seven knots").gameObject;
        lantern=transform.Find("Lost light").gameObject;
        SyncProps();
        canvas=cam.gameObject.AddComponent<StoryCanvas>();
        canvas.Setup(this,korean);
        cam.GetComponent<LanternBloom>().story=canvas;
    }
    void SyncProps()
    {
        hostess.SetActive(true);
        knot.SetActive(true);
        lantern.SetActive(quests.Side==QuestStage.Accepted);
        SyncSight();
        shrineLight.SetActive(quests.Delivery==QuestStage.Ready || quests.Delivery==QuestStage.Complete);
    }
    void Open(Page next)
    {
        if(Remembering && next!=page)cam.nearClipPlane=.4f;
        if(LedgerTalk && next!=page && memoryVoice)memoryVoice.Stop();
        if(page==Page.Echo && next!=page && feedback)feedback.QuietMother();
        mapOpen=false;
        page=next; pageTime=0;
        ink.SetFloat("_Fishing",AtFishery?1:0);
        heldRow=focusedRow=0;
        // Use a reverse shot so the player cannot obscure the speaker from any approach.
        traveler.SetActive(!Talking || Reunion || AnswerFamily || Meeting);
        head.gameObject.SetActive(guide.Sculpted && (!Talking || Reunion || AnswerFamily || Meeting));
        OnApplicationFocus(true);
        blockMouse=true;
        if(village && next!=Page.Intro)Follow();
    }
    bool VisitingYeoni {get {return page==Page.Delivery || page==Page.Delivered || page==Page.HuntReward || page==Page.GuestReward;}}
    V Speaker {get {return WithSoul?souls[speakerId]:VisitingYeoni?FerryQuests.Yeoni:FerryQuests.Inn;}}
    bool InspectingItem {get {return page==Page.Letter || page==Page.Bell;}}
    bool Talking {get {return InMarket || SnowTalk || DreamTalk || MoonTalk || AnswerTalk || WitnessTalk || ReadingVerdict || Remembering || NamesTalk || NightOffer || FareTalk || TempleTalk || StationTalk || MissingTalk || LedgerTalk || InCourt || AtFishery || SendTalk || PaperTalk || EchoTalk || ShrineTalk || FloodTalk || page==Page.RiverHost || page==Page.Gilsang || page==Page.Passage || WithSoul || InspectingItem || VisitingYeoni || page==Page.Menu || page==Page.Detail || page==Page.Receipt;}}
    void TalkCamera()
    {
        if(FareTalk){MujinCamera();return;}
        if(TempleTalk){TempleCamera();return;}
        if(StationTalk){StationCamera();return;}
        if(MissingTalk){MissingCamera();return;}
        if(LedgerTalk && motor.Vale){LedgerCamera();return;}
        if(AtFishery){FishingCamera();return;}
        if(InMarket){MarketCamera();return;}
        if(InCourt){CourtCamera();return;}
        if(SendTalk){SendCamera();return;}
        if(PaperTalk){PaperCamera();return;}
        if(EchoTalk){EchoCamera();return;}
        if(ShrineTalk){ShrineCamera();return;}
        if(FloodTalk){FloodCamera();return;}
        if(WithSoul){SoulCamera();return;}
        if(InspectingItem)
        {
            Vector3 at=World(page==Page.Bell?FerryQuests.Bell:FerryQuests.Shoes);
            cam.transform.position=at+new Vector3(.14f,.91f,1.04f);
            cam.transform.LookAt(at+new Vector3(-.346f,.113f,0));
            cam.fieldOfView=35;
            return;
        }
        Vector3 focus=World(Speaker);
        float side=VisitingYeoni?-1:1;
        cam.transform.position=focus+new Vector3(2.5f*side,1.69f,-1.67f*side);
        cam.transform.LookAt(focus+new Vector3(.31f*side,1.26f,.655f*side));
        cam.fieldOfView=29;
    }
    void Scene(bool toInn,bool inPlace=false)
    {
        V here=motor.Position;
        float yaw=motor.Yaw,zoom=motor.Zoom,pitch=motor.Pitch,facing=motor.Facing;
        int hp=fight.Health;
        village=toInn;
        inspectKeeper=portrait=false;
        noticeTime=0;
        bool lit=fight.LanternLit;
        fight=new Encounter(!village,quests.TotalXp,training:village);
        if(!village)fight.AwakenKeeper();
        fight.LightLantern(lit);
        if(village)
        {
            motor.Position=FerryQuests.Arrival;
            motor.Yaw=-.67f;
            motor.Facing=-1.25f;
            motor.Zoom=5.69f;
            motor.Pitch=.198f;
            if(quests.CanSail && quests.Across)
            {
                motor.Willow=true;
                motor.Position=WillowBank.Landing;
                motor.Yaw=motor.Facing=0;
            }
        }
        motor.OpenField=true;
        if(inPlace)
        {
            motor.Position=here;
            motor.Zoom=zoom;
            motor.Pitch=pitch;
            fight.Health=hp;
            if(village){motor.Yaw=yaw;motor.Facing=facing;}
            else
            {
                // Call the ferryman on this dock. Mirror the opening formation
                // toward shore, keeping the original distances and area hits.
                motor.Yaw=motor.Facing=Mathf.PI;
                V offset=here-new V(0,0,4);
                foreach(var spirit in fight.Mobs)spirit.Position=offset-spirit.Position;
                fight.Ghost=offset-fight.Ghost;
            }
        }
        SyncProps();
        Open(Page.Play);
        RefreshHero();
    }
    void BeginHunt(bool retry=false)
    {
        if(!quests.Hunting)return;
        V start=retry?FerryQuests.Tracks:motor.Position;
        int hp=retry?fight.Hero.MaxHealth:fight.Health;
        village=portrait=inspectKeeper=false;
        noticeTime=0;
        bool lit=fight.LanternLit;
        fight=Encounter.Forest(quests.TotalXp,start,hp);
        fight.BeginTigerIntro();
        fight.LightLantern(lit);
        SyncProps();
        Open(Page.Play);
        RefreshHero();
    }
    void ReturnToYeoni()
    {
        Scene(true);
        motor.Position=FerryQuests.Yeoni+new V(-1.55f,0,1.24f);
        motor.Yaw=motor.Facing=2.43f;
        RefreshHero();
    }
    void RefreshHero()
    {
        guide.Pose(motor,fight);
        Upload(playerMesh,guide);
        Follow();
    }
    void Tell(string message)
    {
        notice=message; noticeTime=2.2f;
    }
    void Interact()
    {
        if(quests.ByFerry(fight)){InteractFerry();return;}
        if(motor.Willow)
        {
            if(quests.NearSend(fight))VisitSend();
            else if(quests.PaperNear(fight)!=PaperPoint.None)VisitPaper();
            else if(quests.EchoNear(fight)!=EchoPoint.None)VisitEcho();
            else if(quests.ShrineNear(fight)!=ShrinePoint.None)VisitShrine();
            else VisitFlood();
            return;
        }
        if(AtSnow){VisitSnow();return;}
        if(AtDream){VisitDream();return;}
        if(AtMoon){VisitMoon();return;}
        if(AnswerBoat || AtAnswer){VisitAnswer();return;}
        if(AtWetBoards){VisitWitness(true);return;}
        if(AtVerdict){VisitVerdict();return;}
        if(AtMemory){VisitMemory();return;}
        if(AtName){VisitName();return;}
        if(AtNight){verse=0;Open(Page.NightOffer);return;}
        if(AtMujin){verse=0;Open(Page.Fare);return;}
        if(AtTemple){VisitTemple();return;}
        if(AtStation){VisitStation();return;}
        if(quests.AtMissing(fight)){VisitMissing();return;}
        if(AtValeGate || quests.AtLedger(fight)){VisitLedger();return;}
        if(NearMarket){VisitMarket();return;}
        if(NearFishery){VisitFishing();return;}
        if(NearCourt){OpenCourt();return;}
        if(TrySpirit())return;
        Landmark near=quests.Nearby(motor.Position);
        if(near==Landmark.Inn){Open(AskHost?Page.RiverHost:Page.Menu);return;}
        if(near==Landmark.Yeoni){Open(Page.Delivery);return;}
        if(near==Landmark.Tracks)
        {
            if(fight.Reveals(FerryQuests.Tracks))BeginHunt();
            else ToggleLantern();
            return;
        }
        if(near==Landmark.Pass && quests.Examine(motor.Position))
        {
            SaveBook();
            Tell("파란 깃발 앞에서 연이를 찾으세요.");
            return;
        }
        if(near==Landmark.Lantern && quests.Examine(motor.Position))
        {
            SyncProps(); SaveBook(); Tell("등롱을 건졌다. 주모에게 돌려주자.");
        }
        if(near==Landmark.Rope && !UsingPier)
        {
            if(quests.Examine(motor.Position)) SaveBook();
            if(quests.Main==QuestStage.Investigated) Open(Page.Knot);
            else Scene(false,true);
        }
    }
    void Choose(bool main)
    {
        if(main && quests.WitnessOpen){VisitWitness(false);return;}
        mainTopic=main;
        deliveryTopic=main && quests.SecondChapter;
        Open(Page.Detail);
    }
    void Confirm()
    {
        if(FareTalk){ConfirmFare();return;}
        if(TempleTalk){ConfirmTemple();return;}
        if(StationTalk){ConfirmStation();return;}
        if(MissingTalk){ConfirmMissing();return;}
        if(LedgerTalk){ConfirmLedger();return;}
        if(SendTalk){ConfirmSend();return;}
        if(PaperTalk){ConfirmPaper();return;}
        if(EchoTalk){ConfirmEcho();return;}
        if(ShrineTalk){ConfirmShrine();return;}
        if(FloodTalk){ConfirmFlood();return;}
        if(ConfirmLights())return;
        if(WithSoul || InspectingItem){ConfirmSpirit();return;}
        if(VisitingYeoni)
        {
            if(page==Page.HuntReward){Open(Page.Delivery);return;}
            if(quests.GuestUnlocked)
            {
                RespondToYeoni();
                return;
            }
            if(page==Page.Delivery && quests.AcceptHunt(motor.Position))
            {
                SaveQuest(QuestStage.Available,quests.Hunt); SyncProps(); Open(Page.Play);
                Tell("숲 입구에서 등불을 켜고 발자국을 찾으세요.");
                return;
            }
            if(page==Page.Delivery && quests.ClaimHunt(fight))
            {
                SaveQuest(QuestStage.Ready,quests.Hunt); SyncProps(); RefreshHero(); Open(Page.HuntReward);
                return;
            }
            if(page==Page.Delivery && quests.HasMedicine &&
               quests.Nearby(motor.Position)==Landmark.Yeoni && quests.Examine(motor.Position))
            {
                SaveBook(); SyncProps(); Open(Page.Delivered);
            }
            else Open(Page.Play);
            return;
        }
        if(page==Page.Knot){Scene(false,true);return;}
        if(page==Page.Receipt){Open(Page.Menu);return;}
        if(page!=Page.Detail)return;
        if(quests.Accept(mainTopic))
        {
            SaveQuest(QuestStage.Available,quests.Stage(mainTopic)); SyncProps();
            if(deliveryTopic){Open(Page.Play);Tell("약 꾸러미를 받았어요. 솔재마을로 가세요.");}
            else Open(Page.Menu);
            return;
        }
        levelBeforeClaim=fight.Hero.Level;
        if(quests.TurnIn(mainTopic,fight))
        {
            SaveQuest(QuestStage.Ready,QuestStage.Complete); SyncProps(); RefreshHero(); Open(Page.Receipt);
            return;
        }
        Open(Page.Menu);
    }

    static readonly Rect primary=new Rect(620,342,511,72),secondary=new Rect(620,431,511,72),
        leave=new Rect(623,524,238,54),
        interact=new Rect(475,567,330,60);
    bool Pressed(Rect area)
    {
        if(Input.GetMouseButtonDown(0) && area.Contains(canvas.Local(Input.mousePosition)))return true;
        for(int i=0;i<Input.touchCount;i++)
        {
            var touch=Input.GetTouch(i);
            if(touch.phase==TouchPhase.Began && area.Contains(canvas.Local(touch.position)))return true;
        }
        return false;
    }
    bool StoryInput()
    {
        pageTime+=Time.unscaledDeltaTime;
        noticeTime-=Time.unscaledDeltaTime;
        if(!Input.GetMouseButton(0))blockMouse=false;
        bool esc=Input.GetKeyDown(KeyCode.Escape),f=Input.GetKeyDown(KeyCode.F);
        bool enter=Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter);
        bool one=Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1);
        bool two=Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2);
        arrivalFade=Mathf.Max(0,arrivalFade-Time.unscaledDeltaTime);
        if(page==Page.Finale){FinaleInput(esc || f || enter || Input.GetKeyDown(KeyCode.Space));return true;}
        if(SnowTalk){SnowInput(esc,f || enter || Input.GetKeyDown(KeyCode.Space));return true;}
        if(DreamTalk){DreamInput(esc,f || enter || Input.GetKeyDown(KeyCode.Space));return true;}
        if(MoonTalk){MoonInput(esc,f || enter || Input.GetKeyDown(KeyCode.Space));return true;}
        if(AnswerTalk){AnswerInput(esc,f || enter || Input.GetKeyDown(KeyCode.Space));return true;}
        if(WitnessTalk){WitnessInput(esc,f || enter || Input.GetKeyDown(KeyCode.Space));return true;}
        if(ReadingVerdict){VerdictInput(esc,f || enter || Input.GetKeyDown(KeyCode.Space));return true;}
        if(Remembering)
        {
            if(esc || Pressed(sendClose)){Open(Page.Play);RefreshHero();}
            else if(TieRibbon && (one || Pressed(tieOnce)))ConfirmMemory(1);
            else if(TieRibbon && (two || Pressed(sendNext)))ConfirmMemory(2);
            else if(!TieRibbon && (f || enter || Input.GetKeyDown(KeyCode.Space) || Pressed(sendNext)))ConfirmMemory();
            else {SyncTemple();ForgottenCamera();}
            return true;
        }
        if(NamesTalk)
        {
            if(esc || Pressed(sendClose)){Open(Page.Play);RefreshHero();}
            else if(f || enter || Input.GetKeyDown(KeyCode.Space) || Pressed(sendNext))ConfirmName();
            else {SyncTemple();NamesCamera();}
            return true;
        }
        if(WakeFight)return RaidInput(esc,f || enter);
        if(OnRiver || NightOffer){NightInput(esc,f || enter || Input.GetKeyDown(KeyCode.Space));return true;}
        if(FareTalk){FareInput(esc,f || enter);return true;}
        if(TempleTalk){TempleInput(esc,f || enter);return true;}
        if(StationTalk)
        {
            if(esc || (stationScene!=StationStep.Complete && Pressed(sendClose)))
            {
                if(stationScene==StationStep.Complete)ReturnFromRoad();
                else {Open(Page.Play);RefreshHero();}
            }
            else if(f || enter || Input.GetKeyDown(KeyCode.Space) || Pressed(sendNext))ConfirmStation();
            else {SyncStation();StationCamera();}
            return true;
        }
        if(MissingTalk)
        {
            if(esc || Pressed(sendClose))Open(Page.Play);
            else if(f || enter || Input.GetKeyDown(KeyCode.Space) || Pressed(sendNext))ConfirmMissing();
            else {SyncVale();MissingCamera();}
            return true;
        }
        if(LedgerTalk){LedgerInput(esc,f || enter);return true;}
        if(SendTalk){SendInput(esc,f || enter);return true;}
        if(InMarket){MarketInput(esc,f || enter);return true;}
        if(AtFishery){FishInput(esc,f || enter || Input.GetKeyDown(KeyCode.Space));return true;}
        if(InCourt){CourtInput(esc,f || enter);return true;}
        if(page==Page.Intro){OpeningInput(enter,esc);return true;}
        if(RiverInput(f || enter,esc))return true;
        if(page!=Page.Play)
        {
            int choice=ReleaseChoice(page==Page.Menu);
            if(esc || (page!=Page.Receipt && Pressed(leave)))Open(page==Page.Detail || page==Page.Receipt?Page.Menu:Page.Play);
            else if(page==Page.Menu)
            {
                if(Input.GetKeyDown(KeyCode.UpArrow))focusedRow=1;
                if(Input.GetKeyDown(KeyCode.DownArrow))focusedRow=2;
                if(enter || f)choice=focusedRow!=0?focusedRow:enter?1:0;
                if(one || choice==1)Choose(true);
                else if(two || choice==2)Choose(false);
                else if(f || enter)Open(Page.Play);
            }
            else if(enter || f || choice==1) Confirm();
            return true;
        }
        if(fight.Finished)
        {
            if(motor.Vale)
            {
                if(esc || Pressed(exitAmbush)){if(motor.Garden)LeaveGarden();else if(motor.WolhaVillage)LeaveMoon();else if(motor.TribunalHall)LeaveTribunal(true);else if(motor.Temple)ReturnFromTemple();else if(motor.Road)ReturnFromRoad();else LeaveVale();}
                else if(f || enter || Input.GetKeyDown(KeyCode.R) || Pressed(interact))
                {if(motor.Garden)EnterGarden(true);else if(motor.WolhaVillage)EnterMoon(true);else if(motor.TribunalHall)EnterTribunal(fight.Sentencer,true);else if(motor.Temple)EnterTemple(fight.Gatekeeper,true);else if(motor.Road)EnterRoad(fight.General,true);else EnterVale(fight.Trial,true);}
                return true;
            }
            if(fight.Roaming)
            {
                if(f || enter || esc || Input.GetMouseButtonDown(0) || (Input.touchCount>0 && Input.GetTouch(0).phase==TouchPhase.Began))
                    Scene(true);
                return true;
            }
            if(fight.Rescue || fight.Nets || fight.Surge || fight.EchoFight)
            {
                if(f || Input.GetKeyDown(KeyCode.R) || Pressed(interact))
                {
                    if(fight.Surge)StartWillowBattle(Encounter.Whirlpool(quests.TotalXp,0));
                    else if(fight.EchoFight)StartWillowBattle(Encounter.EchoCourt(quests.TotalXp,0));
                    else if(fight.Nets)RetryNets();else StartAmbush();
                }
                else if(esc || enter || Pressed(exitAmbush))Scene(true);
                return true;
            }
            ResultInput(enter,esc,f);
            return true;
        }
        if(!portrait && !inspectKeeper && !motor.Rolling && CanReplayFinale && (Input.GetKeyDown(KeyCode.Y) || Pressed(reviewEnding)))
        {BeginFinale(true);return true;}
        if(page==Page.Play && !motor.Rolling && (AtValeGate || quests.AtLedger(fight) || quests.AtMissing(fight) || AtStation || AtTemple || AtMujin || AtNight || AtName || AtMemory || AtVerdict || AtWetBoards || AtSnow || AtDream || AtMoon || AtAnswer || AnswerBoat) && (f || Pressed(interact)))
        {Interact();return true;}
        if(village && !fight.Roaming && !portrait && !inspectKeeper)
        {
            if(Input.GetKeyDown(KeyCode.I)){StartOpening(true);return true;}
            if(!motor.Rolling && (f || Pressed(interact)) &&
                (NearMarket || NearFishery || NearCourt || quests.ByFerry(fight) || quests.NearSend(fight) || quests.PaperNear(fight)!=PaperPoint.None || quests.EchoNear(fight)!=EchoPoint.None || quests.ShrineNear(fight)!=ShrinePoint.None || quests.FloodNear(fight)!=FloodTarget.None || quests.Nearby(motor.Position)!=Landmark.None || CloseSoul()>=0 || quests.AtShoes(fight) || quests.AtBell(fight)))
            {Interact();return true;}
        }
        if(!village && Input.GetKeyDown(KeyCode.B) && fight.State==ActionState.Waiting)
        {Scene(true);return true;}
        if(!portrait && !inspectKeeper && (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3) || Pressed(potion)))
        {
            UsePotion();
            blockMouse=true;
        }
        return false;
    }
    static readonly Color amber=new Color(1,.81f,.51f),paper=new Color(1,.952f,.843f),
        inkBlue=new Color(.024f,.055f,.083f,.91f),jade=new Color(.56f,.914f,.85f);
    internal bool ShowStory {get {return canvas && ((motor.Vale && fight.Finished) || ResultOpen || (!portrait && !inspectKeeper && !fight.Finished));}}
    void Button(StoryCanvas s,Rect area,string title,Color c)
    {
        bool hover=area.Contains(s.Local(Input.mousePosition));
        s.Box(area,hover?new Color(.25f,.16f,.09f,.94f):inkBlue);
        s.Box(new Rect(area.x,area.y,3,area.height),c);
        s.Box(new Rect(area.x,area.yMax-1,area.width,1),new Color(c.r,c.g,c.b,.55f));
        s.Text(area.center.x,area.center.y,area.height>52?20:17,title,hover?Color.white:c,true);
    }
    // A press belongs to one pointer and one row. Releasing after a drag cancels it.
    int heldRow,heldFinger,focusedRow;
    bool insideRow;
    static int HitRow(Vector2 pt,bool list)
    {
        return primary.Contains(pt)?1:list && secondary.Contains(pt)?2:0;
    }
    int ReleaseChoice(bool list)
    {
        if(!Application.isFocused && !smokeTest){heldRow=0;return 0;}
        bool touch=Input.touchCount>0;
        Vector2 point=Input.mousePosition;
        bool down=Input.GetMouseButtonDown(0),up=Input.GetMouseButtonUp(0);
        int finger=-1;
        if(touch)
        {
            int index=0;
            if(heldRow!=0)
            {
                while(index<Input.touchCount && Input.GetTouch(index).fingerId!=heldFinger)index++;
                if(index==Input.touchCount){heldRow=0;return 0;}
            }
            Touch tap=Input.GetTouch(index);
            if(tap.phase==TouchPhase.Canceled){heldRow=0;return 0;}
            point=tap.position;finger=tap.fingerId;
            down=tap.phase==TouchPhase.Began;up=tap.phase==TouchPhase.Ended;
        }
        return TrackChoice(canvas.Local(point),list,down,up,finger);
    }
    int TrackChoice(Vector2 point,bool list,bool down,bool up,int finger)
    {
        int row=HitRow(point,list);
        if(down){heldRow=row;heldFinger=finger;focusedRow=0;}
        if(finger!=heldFinger){heldRow=0;return 0;}
        insideRow=row==heldRow;
        if(!up)return 0;
        heldRow=0;
        return insideRow?row:0;
    }

    static Rect Inset(Rect r,float n){return new Rect(r.x+n,r.y+n,r.width-2*n,r.height-2*n);}
    void QuestButton(StoryCanvas s,int row,string title)
    {
        bool menu=page==Page.Menu;
        bool main=menu?row==1:PaperTalk || EchoTalk || ShrineTalk || FloodTalk || GuestDialogue || (!WithSoul && !InspectingItem && (page==Page.Knot || VisitingYeoni || mainTopic));
        Rect r=row==1?primary:secondary;
        bool down=heldRow==row && insideRow;
        bool hot=focusedRow==row || (!Application.isMobilePlatform && r.Contains(s.Local(Input.mousePosition)));
        Color inkTone=main?new Color(.205f,.111f,.051f):new Color(.026f,.155f,.16f);
        Color accent=main?new Color(.965f,.713f,.326f):new Color(.34f,.804f,.722f);
        Color high=main?new Color(1,.89f,.64f):new Color(.733f,.941f,.864f);
        Color low=main?new Color(.842f,.574f,.263f):new Color(.347f,.674f,.633f);
        if(hot){high=Color.Lerp(high,Color.white,.36f);low=Color.Lerp(low,high,.31f);}
        if(down){r.y+=4;high=Color.Lerp(low,inkTone,.12f);}
        if(hot && !down)s.Round(Inset(r,-4),16,new Color(accent.r,accent.g,accent.b,.32f));
        s.Round(new Rect(r.x,r.y+ (down?1:5),r.width,r.height),12,Color.Lerp(inkTone,accent,.32f));
        s.Round(r,12,hot?Color.white:high);
        s.Round(Inset(r,2),10,high,low);
        s.Round(Inset(r,5),8,new Color(inkTone.r,inkTone.g,inkTone.b,.43f));
        s.Round(Inset(r,6),7,high,low);
        float x=r.x,y=r.center.y;
        s.Round(new Rect(x+17,y-19,38,38),9,inkTone);
        if(Application.isMobilePlatform)
        {
            s.Text(x+36,y-1,menu?20:14,menu?(main?"1":"2"):"확인",high,true);
        }
        else s.Text(x+36,y-1,22,menu?(main?"1":"2"):"F",high,true);
        if(menu)
        {
            s.Text(x+71,y-1,17,main?"메인":"서브",inkTone);
            s.Box(new Rect(x+119,y-11,1,22),new Color(inkTone.r,inkTone.g,inkTone.b,.42f));
            s.Text(x+138,y-1,23,title,inkTone);
            s.Round(new Rect(r.xMax-146,y-15,92,30),15,new Color(inkTone.r,inkTone.g,inkTone.b,.13f));
            s.Text(r.xMax-100,y-1,16,Status(main),inkTone,true);
        }
        else s.Text(r.center.x,y-1,23,title,inkTone,true);
        float arrow=r.xMax-34+(hot?3:0);
        for(int k=-1;k<=1;k+=2)
        {
            Vector2 a=new Vector2(arrow,y+k*10),b=new Vector2(arrow+10,y);
            s.Triangle(a,b,a+Vector2.right*5,inkTone);
            s.Triangle(a+Vector2.right*5,b,b+Vector2.right*5,inkTone);
        }
    }
    string Goal(bool main)
    {
        if(main && quests.SilverPin)return SnowGoal();
        if(main && quests.HasJadeRing && (motor.WolhaVillage || motor.Garden || quests.SilverPin))return DreamGoal();
        if(main && quests.WolhaOpen)return MoonGoal();
        if(main && quests.AnswerOpen)return AnswerGoal();
        if(main && quests.WitnessOpen)return WitnessGoal();
        if(main && quests.LedgerOpen)return LedgerGoal();
        if(main && quests.SendOpen)return SendGoal();
        if(main && quests.PaperOpen)return PaperGoal();
        if(main && quests.EchoOpen)return EchoGoal();
        if(main && quests.ShrineOpen)return ShrineGoal();
        if(main && quests.CanSail)return FloodGoal();
        if(main && quests.LightsUnlocked)return LightGoal();
        if(main && quests.GuestUnlocked)return GuestGoal();
        if(main && quests.HuntUnlocked)
        {
            if(quests.Hunting)return fight.LanternLit?"숲에서 금빛 발자국 조사하기":"숲에서 등불 켜고 발자국 찾기";
            if(quests.Hunt==QuestStage.Ready)return "연이에게 돌아가 보상 받기";
            return quests.Hunt==QuestStage.Complete?"완료":"솔재마을 연이와 대화";
        }
        if(main && quests.HasMedicine)return "솔재마을 연이에게 약 전하기";
        switch(quests.Stage(main))
        {
            case QuestStage.Accepted:return main?"선착장 끝의 붉은 매듭 조사":"갈대밭에서 등롱 찾기";
            case QuestStage.Investigated:return "붉은 매듭에서 나루지기 부르기";
            case QuestStage.Ready:return "주모에게 돌아가 보상 받기";
            case QuestStage.Complete:return "완료";
            default:return "주모와 대화";
        }
    }
    string Status(bool main)
    {
        switch(main && quests.WitnessOpen?quests.Witness:quests.Stage(main))
        {
            case QuestStage.Available:return "수락 가능";
            case QuestStage.Ready:return "보상 받기";
            case QuestStage.Complete:return "완료";
            default:return "진행 중";
        }
    }
    void TalkArt(StoryCanvas s)
    {
        bool knotPage=page==Page.Knot;
        var tip=s.Project(PaperTalk?PaperFocus:EchoTalk?EchoFocus:ShrineTalk?ShrineFocus:FloodTalk?FloodFocus:RiverTalk?GilsangPoint:knotPage?World(guide.Face):World(Speaker)+Vector3.up*1.62f);
        if(ShrineTalk && shrineTarget==ShrinePoint.Children){tip.x=sanTalking?392:198;tip.y=sanTalking?215:154;}
        else if(!knotPage)tip.y+=56;
        float tx=Mathf.Min(tip.x+(knotPage?53:93),558);
        s.Triangle(new Vector2(tx,tip.y),new Vector2(621,184),new Vector2(621,251),amber);
        s.Round(new Rect(580,66,591,550),26,amber);
        Color body=new Color(.037f,.076f,.101f,1);
        s.Round(new Rect(582,68,587,546),24,body);
        s.Triangle(new Vector2(tx+8,tip.y),new Vector2(621,187),new Vector2(621,248),body);
        s.Text(626,113,20,PaperTalk?PaperSpeaker:EchoTalk?EchoSpeaker:ShrineTalk?ShrineSpeaker:FloodTalk?FloodSpeaker:RiverTalk?"선착장    /    길상":knotPage?"선착장    /    윤소하":VisitingYeoni?"솔재마을    /    연이":"나루 주막    /    주모",amber);
        string title,a,b,c,action;
        var stage=quests.Stage(mainTopic);
        if(PaperTalk)
        {
            title=FerryQuests.PaperTitle;
            PaperBriefing(s,out a,out b,out c,out action);
        }
        else if(EchoTalk)
        {
            title=FerryQuests.EchoTitle;
            EchoBriefing(s,out a,out b,out c,out action);
        }
        else if(ShrineTalk)
        {
            title=FerryQuests.ShrineTitle;
            ShrineBriefing(s,out a,out b,out c,out action);
        }
        else if(FloodTalk)
        {
            title=FerryQuests.FloodTitle;
            FloodBriefing(s,out a,out b,out c,out action);
        }
        else if(RiverTalk || page==Page.RiverHost || (page==Page.Delivery && quests.LightsUnlocked))
        {
            title=FerryQuests.LightsTitle;
            LightsBriefing(s,out a,out b,out c,out action);
        }
        else if(VisitingYeoni)
        {
            title="솔재마을";
            if(quests.GuestUnlocked && page!=Page.HuntReward)
            {
                title=FerryQuests.GuestTitle;
                GuestBriefing(s,out a,out b,out c,out action);
            }
            else if(quests.HuntUnlocked)
            {
                title=FerryQuests.HuntTitle;
                if(quests.Hunt==QuestStage.Available)
                {
                    a="어제 숲에서 제 목소리를 들었다는 사람이 있어요.";
                    b="전 집에 있었거든요. 장산범이 또 나타났나 봐요.";
                    c="마을 뒤 숲에 가서 장산범을 잡아 주실래요?";
                    action="장산범 잡으러 가기";
                }
                else if(quests.Hunting)
                {
                    a="등불을 켜면 숲에 난 발자국이 보일 거예요.";
                    b="제 목소리가 들려도 따라가지 마세요.";
                    c="전 소하님이 돌아오실 때까지 여기 있을게요.";
                    action="알겠어요";
                }
                else if(quests.Hunt==QuestStage.Ready)
                {
                    a="정말 장산범을 잡으셨어요?";
                    b="이제 다들 안심하고 나무하러 갈 수 있겠어요.";
                    c="고마워요. 이건 마을 사람들이 준비했어요.";
                    action="보상 받기";
                }
                else
                {
                    a="장산범을 잡아 주셔서 고마워요.";
                    b="이젠 숲에서 제 목소리가 들리지 않는대요.";
                    c="저기, 한 가지 더 부탁드려도 될까요?";
                    action="다음 의뢰 듣기";
                }
                string pay=quests.Hunt==QuestStage.Complete && page!=Page.HuntReward?"보상 수령 완료":
                    "경험치 "+FerryQuests.HuntXp+"    ·    체력 물약 "+FerryQuests.HuntPotions+"개";
                s.Text(628,469,20,pay,jade);
            }
            else if(page==Page.Delivered)
            {
                a="약 잘 받았어요. 고맙습니다!";
                b="언니가 걱정을 많이 했을 거예요.";
                c="주막에 가시면 잘 받았다고 전해 주세요.";
                action="네, 전해 드릴게요";
            }
            else if(quests.HasMedicine)
            {
                a="안녕하세요. 제가 연이예요.";
                b="주막에서 오셨어요?";
                c="혹시 언니가 부탁한 약을 가져오셨나요?";
                action="약 꾸러미 건네기";
            }
            else
            {
                a="안녕하세요. 저는 연이예요.";
                b="나루터 주막을 하는 사람이 제 언니예요.";
                c=quests.Delivery==QuestStage.Ready?"언니한테 약 잘 받았다고 전해 주세요.":"주막은 저기 큰 문을 지나 쭉 가면 나와요.";
                action="대화 끝내기";
            }
        }
        else if(page==Page.Menu)
        {
            bool done=quests.SecondChapter;
            title="어서 오세요!";
            a=done?"지난번에 나루터 일 도와주셔서 고마워요.":"요즘 밤마다 나루터에 물귀가 나타나요.";
            b=done?(quests.Delivery==QuestStage.Available?"혹시 솔재마을에 들르실 수 있어요?":"솔재마을에 제 동생 연이가 살아요."):"마을 사람들이 무서워서 배를 못 타요.";
            c="어떤 얘기부터 할까요?";
            action=FerryQuests.Name(true,done);
            if(quests.WitnessOpen)
            {
                title="소하야, 왔구나.";
                a=quests.HasTestimony?"그날 장부를 다시 보고 싶니?":quests.Witness==QuestStage.Ready?"나루에 다녀왔니? 장부를 찾아 놨어.":"무슨 일이니? 천천히 얘기해 봐.";
                b=quests.Witness==QuestStage.Accepted?"나루 왼쪽 난간을 등불로 비춰 보렴.":"";
                c="어떤 얘기부터 할까?";
                action=quests.HasTestimony?"주모의 증언서 보기":FerryQuests.WitnessTitle;
            }
            QuestButton(s,2,FerryQuests.Name(false));
        }
        else if(knotPage)
        {
            title="일곱 번째 매듭";
            a="여기 붉은 댕기가 묶여 있네.";
            b="주모가 말한 게 이건가 봐.";
            c="길상을 부르면 전투가 시작됩니다.";
            action="길상의 이름을 부른다";
        }
        else
        {
            title=FerryQuests.Name(mainTopic,deliveryTopic);
            bool paid=stage==QuestStage.Complete || page==Page.Receipt;
            bool ready=stage==QuestStage.Ready;
            if(deliveryTopic)
            {
                a=ready || paid?"연이가 약을 잘 받았다고요?":"옆 마을에 사는 제 동생이 몸이 안 좋아요.";
                b=ready || paid?"이제 좀 마음이 놓이네요.":"솔재마을 연이한테 이 약 좀 전해 주실래요?";
                c=ready || paid?"멀리까지 다녀와 주셔서 고마워요.":"큰 문을 지나면 파란 깃발 앞에 있을 거예요.";
            }
            else if(paid || ready)
            {
                a=mainTopic?"길상이가 절 구해 준 거였군요.":"어머, 제 등롱을 찾으셨네요!";
                b=mainTopic?"이제 안심하고 배를 탈 수 있겠어요.":"어머니가 선물해 주신 거예요.";
                c=mainTopic?"도와주셔서 고맙습니다.":"찾아 주셔서 정말 고마워요.";
            }
            else if(mainTopic)
            {
                a="선착장 끝에 빨간 매듭이 있어요.";
                b="거기서 사공 길상의 이름을 불러 보세요.";
                c="물귀와 나루지기를 잡아 주실래요?";
            }
            else
            {
                a="강가에 걸어 둔 등롱이 없어졌어요.";
                b="아까 나루 오른쪽 갈대밭에서 봤는데…";
                c="거기서 찾아다 주실래요?";
            }
            action=ready?"보상 받기":stage==QuestStage.Available?"의뢰 수락":"목록으로";
            if(page==Page.Receipt)
            {
                a=fight.Hero.Level>levelBeforeClaim?"의뢰를 마쳤다.   레벨 업!":"의뢰를 마쳤다.";
                b="경험치 +"+FerryQuests.Xp(mainTopic,deliveryTopic)+"     체력 물약 +"+FerryQuests.Bottles(mainTopic);
                c="윤소하   Lv. "+fight.Hero.Level+"      경험치 "+fight.Hero.Current+" / "+fight.Hero.Required;
            }
            string reward=paid?"보상 수령 완료":"경험치 "+FerryQuests.Xp(mainTopic,deliveryTopic)+"    ·    체력 물약 "+FerryQuests.Bottles(mainTopic)+"개";
            s.Text(628,469,20,reward,jade);
        }
        s.Text(623,166,34,title,paper,false,true);
        s.Text(626,227,21,a,paper);s.Text(626,265,21,b,paper);s.Text(626,303,21,c,amber);
        QuestButton(s,1,action);
        if(page!=Page.Receipt)
        {
            string back=PaperTalk || EchoTalk || ShrineTalk || FloodTalk?"닫기":knotPage?"돌아가기":page==Page.Menu || VisitingYeoni || RiverTalk || page==Page.RiverHost?"대화 끝내기":"목록으로";
            Button(s,leave,(Application.isMobilePlatform?"":"Esc    ")+back,paper);
        }
    }
    void HostMarker(StoryCanvas s)
    {
        Vector3 point=World(FerryQuests.Inn)+Vector3.up*2.14f;
        var pos=cam.WorldToViewportPoint(point);
        if(pos.z<=0 || pos.x<.07f || pos.x>.93f || pos.y<.06f || pos.y>.94f ||
           (motor.Position-FerryQuests.Inn).Length>15)
        {
            Mark(s,FerryQuests.Inn,2.14f,"주모",amber);
            return;
        }
        Vector2 at=s.Project(point);
        float x=at.x,y=at.y;
        if(labelCount<labels.Length)labels[labelCount++]=new Rect(x-44,y-71,88,96);
        bool claim=quests.WitnessOpen && quests.Witness==QuestStage.Ready || quests.Stage(true)==QuestStage.Ready || quests.Side==QuestStage.Ready;
        bool offer=quests.WitnessOpen && quests.Witness==QuestStage.Available || LedgerOffer || AskHost || quests.Stage(true)==QuestStage.Available || quests.Side==QuestStage.Available;
        s.Round(new Rect(x-38,y-10,76,29),12,inkBlue);
        s.Text(x,y+4,17,"주모",paper,true);
        if(!claim && !offer)return;
        float anchor=y-45+Mathf.Sin(fight.Time*3.3f)*3;
        Color color=offer?new Color(1,.793f,.16f):jade;
        s.Round(new Rect(x-23,anchor-24,46,46),22,color);
        s.Round(new Rect(x-21,anchor-22,42,42),20,inkBlue);
        s.Text(x,anchor-2,37,offer?"!":"?",color,true);
        if(claim && offer)
        {
            s.Round(new Rect(x+16,anchor-13,29,29),14,inkBlue);
            s.Text(x+31,anchor,23,"?",jade,true);
        }
    }
    readonly Rect[] labels=new Rect[48];
    int labelCount;
    // Reserve the complete text bounds, including the edge arrow. One pass per HUD draw.
    void PlaceLabel(ref Vector2 pt,float size)
    {
        float x=Mathf.Clamp(pt.x,size*.5f+10,1270-size*.5f);
        float y=Mathf.Clamp(pt.y,126,570);
        for(int slot=0;slot<36;slot++)
        {
            float cy=y+(slot%2==0?1:-1)*((slot+1)/2)*29;
            if(cy<103 || cy>584)continue;
            Rect box=new Rect(x-size*.5f,cy-13,size,26);
            if(box.Overlaps(sightButton) || box.Overlaps(interact) ||
               box.xMin<349 && (cy<192 || cy>443) || box.xMax>908 && (cy<228 || cy>421))continue;
            bool free=true;
            for(int i=0;i<labelCount;i++)if(box.Overlaps(labels[i])){free=false;break;}
            if(!free)continue;
            pt=new Vector2(x,cy);
            if(labelCount<labels.Length)labels[labelCount++]=box;
            return;
        }
        pt.x=-4000;
    }
    void Mark(StoryCanvas s,V position,float height,string name,Color color)
    {
        Vector2 pt=s.Project(World(position)+Vector3.up*height);
        Vector3 delta=cam.transform.InverseTransformDirection(World(position-motor.Position));
        int slot=position.z< -74?5:position.z< -50?4:position.z< -24?3:position.x< -4?0:position.x>4?2:1;
        if((position-souls[0]).Length<.01f)slot=-1;
        if(motor.Willow)
            slot=position.z>70?(position.x<0?1:2):position.z<43?0:position.z<47?1:position.z<51?2:position.z<55?3:4;
        bool side=delta.z<0 || pt.x<87 || pt.x>1193;
        if(side)
        {
            pt.x=delta.x>0?1186:94;
            pt.y=331+slot*46;
        }
        else
        {
            pt.x=Mathf.Clamp(pt.x,263,1017);
            if(village && pt.y<236 && pt.x>845)pt.x=845;
            if(Mathf.Abs(pt.x-539)<100 && pt.y>280)pt.y=264;
        }
        if(pt.x>sightButton.x-85 && pt.y>sightButton.y-24 && pt.y<sightButton.yMax+24)
            pt.x=sightButton.x-88;
        string dir=side?(delta.x>0?"  >":"<  "):"";
        string caption=name+"  "+(position-motor.Position).Length.ToString("0.0")+"m";
        string label=delta.x>0?caption+dir:dir+caption;
        PlaceLabel(ref pt,s.TextWidth(16,label)+15);
        Color outline=new Color(.008f,.011f,.021f,.98f);
        if(motor.TribunalHall && !side)
        {
            // Keep the label legible against the lit mirror without adding a panel.
            s.Text(pt.x-1,pt.y-1,16,label,outline,true);
            s.Text(pt.x+1,pt.y-1,16,label,outline,true);
            s.Text(pt.x-1,pt.y+1,16,label,outline,true);
            color=Color.Lerp(color,Color.white,.32f);
        }
        s.Text(pt.x+1,pt.y+1.5f,16,label,outline,true);
        s.Text(pt.x,pt.y,16,label,color,true);
    }
    // Player status and purse share the same safe-area anchor and type scale.
    void DrawStatus(StoryCanvas s)
    {
        var hero=fight.Hero;
        float x=(Screen.safeArea.xMin-s.x0)/s.scale+21;
        float y=(Screen.height-Screen.safeArea.yMax-s.y0)/s.scale+12;
        string attack="공격력 "+hero.Attack, xp="경험치 "+hero.Current+" / "+hero.Required;
        string hp=fight.Health+" / "+hero.MaxHealth;
        float a=s.TextWidth(16,attack), b=s.TextWidth(16,xp);
        float left=x+94, width=Mathf.Max(205,a+22+b);
        s.Round(new Rect(x+57,y+4,width+50,96),10,new Color(.014f,.045f,.078f,.81f),inkBlue);
        s.Text(left,y+21,19,HeroName,paper);
        s.Text(left+width-s.TextWidth(18,hp),y+21,18,hp,paper);
        s.Box(new Rect(left-7,y+39,width+8,14),brass);
        s.Box(new Rect(left-6,y+40,width+6,12),new Color(.17f,.055f,.08f));
        float health=(width+6)*fight.Health/hero.MaxHealth;
        s.Box(new Rect(left-6,y+40,health,12),new Color(.78f,.115f,.11f));
        s.Box(new Rect(left-6,y+40,health,3),new Color(1,.48f,.32f));
        Diamond(s,left+width,y+46,8,amber);
        Diamond(s,left+width,y+46,5,dusk);
        s.Box(new Rect(left-6,y+61,width+6,5),new Color(.29f,.22f,.14f));
        s.Box(new Rect(left-6,y+61,(width+6)*hero.Current/hero.Required,5),amber);
        s.Image(badges[0],new Rect(x,y-7,96,96),Color.white,Color.white);
        s.Text(x+48,y+95,18,"Lv. "+hero.Level,Color.black,true);
        s.Text(x+48,y+93,18,"Lv. "+hero.Level,amber,true);
        s.Text(left,y+83,16,attack,amber);
        Diamond(s,left+(width+a-b)*.5f,y+83,2.4f,brass);
        s.Text(left+width-b,y+83,16,xp,amber);
        float age=fight.Time-fight.AwardTime;
        if(fight.LastAward>0 && age<1.45f)
        {
            float rise=y+191-age*13;
            string gain="경험치  +"+fight.LastAward;
            s.Text(x+24,rise+2,19,gain,Color.black);
            s.Text(x+24,rise,19,gain,amber);
        }
    }
    void DrawPurse(StoryCanvas s)
    {
        // Follow the HUD's safe edge even when the 16:9 canvas is letterboxed.
        float x=(Screen.safeArea.xMin-s.x0)/s.scale+40;
        float y=(Screen.height-Screen.safeArea.yMax-s.y0)/s.scale+147;
        string amount=quests.Coins+"개";
        string patrol=!quests.Patrolling?"":quests.PatrolKills>=3?"투호장에 보고":"순찰 "+quests.PatrolKills+" / 3";
        float width=123+Mathf.Max(0,amount.Length-3)*13+(quests.Patrolling?137:0);
        Rect r=new Rect(x,y-17,width,34);
        s.Round(r,16,new Color32(191,151,87,238),new Color32(113,83,46,232));
        s.Round(Inset(r,1),15,new Color32(24,40,50,253),new Color32(6,16,25,249));
        s.Text(x+39,y,16,"엽전",amber);
        s.Text(x+82,y,14,amount,paper);
        if(quests.Patrolling)
        {
            s.Box(new Rect(x+width-135,y-9,1,18),brass);
            s.Text(x+width-68,y,16,patrol,jade,true);
        }
        if(quests.FareOpen && (quests.Fare==QuestStage.Accepted || quests.Fare==QuestStage.Ready))
        {
            float cy=y+40;
            s.Round(new Rect(x,cy-17,143,34),16,jade);
            s.Round(new Rect(x+1,cy-16,141,32),15,inkBlue);
            s.Round(new Rect(x+2,cy-14,28,28),14,jade,new Color32(36,130,138,255));
            s.Round(new Rect(x+5,cy-11,22,22),11,new Color32(36,130,138,255),jade);
            s.Box(new Rect(x+12,cy-4,8,8),inkBlue);
            s.Text(x+39,cy,16,"명전",jade);
            s.Text(x+82,cy,17,FareCount,paper);
        }
        // Raised rim, four minted ornaments and a square through-hole.
        float cx=x+14;
        Color shade=new Color32(103,56,23,255),shine=new Color32(255,228,147,255);
        s.Round(new Rect(cx-17,y-16,34,34),17,shade);
        s.Round(new Rect(cx-16,y-16,32,32),16,shine,new Color32(196,119,39,255));
        s.Round(new Rect(cx-13,y-13,26,26),13,shade,new Color32(227,157,63,255));
        s.Box(new Rect(cx-5,y-5,10,10),amber);
        s.Box(new Rect(cx-3.5f,y-3.5f,7,7),dusk);
        for(int sign=-1;sign<=1;sign+=2)
        {
            Diamond(s,cx+sign*9,y,2.8f,shine);
            Diamond(s,cx,y+sign*9,2.8f,shine);
        }
    }
    internal void DrawStory(StoryCanvas s)
    {
        labelCount=0;
        if(InMarket || Chasing){DrawMarket(s);return;}
        if(CalmWater)
        {
            float fade=Mathf.SmoothStep(0,1,(riverCalm-1.82f)/.41f);
            s.Box(new Rect(-2000,-1000,5300,3000),new Color(.026f,.081f,.115f,fade));
            return;
        }
        if(fight.BossFilm>0){BossTitle(s);EchoWords(s);return;}
        if(mapOpen){DrawAtlas(s);return;}
        if(WakeFight){DrawWake(s);return;}
        if(motor.Vale && fight.Finished)
        {
            s.Box(new Rect(-1500,-900,4280,2520),new Color(.01f,.025f,.07f,.69f));
            s.Text(640,304,42,motor.Garden?(fight.DreamLord?"식몽귀에게 패했어요":"몽귀에게 쓰러졌어요"):motor.WolhaVillage?(fight.InkJudge?"기록살귀에게 패했어요":"무명귀에게 쓰러졌어요"):motor.TribunalHall?(fight.Sentencer?"형벌지기에게 패했어요":"옥졸귀에게 쓰러졌어요"):fight.Oblivion?"망각귀에게 쓰러졌어요":fight.FareHunt?"황천 강가에서 쓰러졌어요":fight.Gatekeeper?"문지기 망령에게 패했어요":fight.General?"흑마장군에게 패했어요":fight.Trial?"명부지기의 선고":"안개골에서 쓰러졌어요",amber,true,true);
            string progress=fight.Oblivion?"이름패는 그대로 남아요.":
                fight.FareHunt?"모은 명전은 그대로 남아요. 무진 앞에서 다시 시작할 수 있어요.":"의뢰 진행은 유지됩니다.";
            s.Text(640,380,21,progress,paper,true);
            Button(s,interact,(Application.isMobilePlatform?"":"F   ")+"다시 도전",amber);
            Button(s,exitAmbush,motor.Garden?"월하마을로":motor.TribunalHall?"이름 없는 마을로":motor.Road || motor.Temple || motor.WolhaVillage?"안개골로":"솔재 숲으로",paper);return;
        }
        if(ResultOpen){DrawResult(s);return;}
        if(page==Page.Intro){IntroArt(s);return;}
        if(page==Page.Finale){DrawFinale(s);return;}
        if(SnowTalk){DrawSnow(s);return;}
        if(DreamTalk){DrawDream(s);return;}
        if(MoonTalk){DrawMoon(s);return;}
        if(AnswerTalk){DrawAnswer(s);return;}
        if(WitnessTalk){DrawWitness(s);return;}
        if(ReadingVerdict){DrawVerdict(s);return;}
        if(Remembering){DrawForgotten(s);return;}
        if(NamesTalk){DrawNames(s);return;}
        if(OnRiver){DrawNightBoat(s);return;}
        if(NightOffer){DrawNightOffer(s);return;}
        if(FareTalk){DrawFare(s);return;}
        if(TempleTalk){DrawTemple(s);return;}
        if(StationTalk){DrawStation(s);return;}
        if(MissingTalk){DrawMissing(s);return;}
        if(LedgerTalk){DrawLedger(s);return;}
        if(SendTalk){DrawSend(s);return;}
        if(AtFishery){DrawFishing(s);return;}
        if(InCourt){DrawCourt(s);return;}
        if(page==Page.Play && !portrait && !inspectKeeper)
        {
            if(fight.Blackout<=0)
            {
                DrawDamage(s);
                DrawStatus(s);
            }
            DrawPurse(s);
            ChartIcon(s);
        }
        if(page==Page.Play && !village && !fight.Finished)EnemyBanner(s,CombatStatus());
        if(page==Page.Play)EchoWords(s);
        if(DrawRiver(s))return;
        if(WithSoul || InspectingItem){SpiritTalk(s);return;}
        if(page!=Page.Play){TalkArt(s);return;}
        if(motor.Vale)DrawVale(s);
        else if(fight.Roaming)
        {
            Mark(s,Encounter.Gate,3.36f,"마을 입구",jade);
            if(!EnemyBanner(s,fight.Pursuers>1?fight.Pursuers+"마리 추격 중":null))
            {
                s.Round(new Rect(432,26,416,48),13,inkBlue);
                s.Text(640,50,19,motor.Position.x>83?"깊은 갈대벌   ·   늪 물귀 서식지":"갈대벌   ·   물귀 서식지",jade,true);
            }
        }
        else if(village)
        {
            HostMarker(s);
            if(quests.WitnessOpen && quests.Witness==QuestStage.Accepted)
                Mark(s,FerryQuests.WetBoards,1.44f,fight.Reveals(FerryQuests.WetBoards)?"젖은 발자국":"왼쪽 난간",amber);
            if(quests.LedgerOpen && !LedgerOffer)
            {
                Mark(s,MistVale.Gate,2.27f,"안개골 입구",jade);
                if(AtValeGate)Button(s,interact,(Application.isMobilePlatform?"":"F   ")+"안개골로 이동",amber);
            }
            if(motor.Position.z> -49 && motor.Position.z< -12)
                Mark(s,Encounter.Gate,3.6f,"갈대벌 사냥터",jade);
            if((motor.Position-Tuho.Line).Length<(quests.WitnessOpen && !quests.HasTestimony?12:22) || quests.Patrolling)
                Mark(s,Tuho.Center,2.16f,quests.Patrolling && quests.PatrolKills>=3?"투호장  ?":"투호장",amber);
            if((motor.Position-NightMarket.Stall).Length<21)Mark(s,NightMarket.Stall,3.22f,"도깨비 야시장",jade);
            SpiritMarkers(s);
            if(!fight.InRange && (motor.Position-Riverbank.PracticeSpot).Length<18)
                Mark(s,Riverbank.PracticeSpot,1.9f,"수련장",amber);
            bool offerHunt=quests.LightsUnlocked?quests.Lights==CrossingStep.Offer:quests.GuestUnlocked?quests.Guest==QuestStage.Available:quests.HuntUnlocked && quests.Hunt==QuestStage.Available;
            bool report=quests.HasMedicine || quests.Hunt==QuestStage.Ready || (quests.GuestUnlocked && quests.Guest==QuestStage.Ready);
            if(offerHunt || report || (motor.Position-FerryQuests.Yeoni).Length<12)
                Mark(s,FerryQuests.Yeoni,2.15f,offerHunt?"연이  !":report?"연이  ?":"연이",report?jade:amber);
            if(quests.Hunting)
            {
                if(fight.Reveals(FerryQuests.Tracks))Mark(s,FerryQuests.Tracks,.68f,"발자국",amber);
                else Mark(s,new V(0,0,-73),1.2f,"숲 입구",amber);
            }
            if(UsingPier)Mark(s,FerryQuests.Pier,1.9f,PierMarker,amber);
            else if(!quests.SecondChapter || (motor.Position.z>-12 && !quests.SeekingVoice))
                Mark(s,FerryQuests.Rope,1.9f,"나룻줄",amber);
            if(quests.Side==QuestStage.Accepted)Mark(s,FerryQuests.Lantern,1.35f,"등롱",jade);
            Landmark near=quests.Nearby(motor.Position);
            bool ferry=quests.ByFerry(fight);
            if(UsingPier && near==Landmark.Rope)near=Landmark.None;
            int soul=CloseSoul();
            bool find=quests.AtShoes(fight);
            bool bellHere=quests.AtBell(fight);
            if(!motor.Willow && (motor.Position-Angling.Spot).Length<29)
                Mark(s,Angling.Spot,1.35f,"낚시터",jade);
            if(quests.AnswerOpen && quests.Answer!=AnswerStep.Complete && !motor.Willow)Mark(s,FerryQuests.AnswerPier,1.72f,"무진  ·  저승행",jade);
            if(AnswerBoat)Button(s,interact,(Application.isMobilePlatform?"":"F   ")+"저승행 배 타기",amber);
            else if(AtWetBoards)Button(s,interact,(Application.isMobilePlatform?"":"F   ")+(fight.LanternLit?"발자국 살펴보기":"등불 켜기"),amber);
            else if(NearMarket)Button(s,interact,(Application.isMobilePlatform?"":"F    ")+"도깨비 야시장",jade);
            else if(NearFishery)Button(s,interact,(Application.isMobilePlatform?"":"F    ")+"낚시와 물고기 도감",amber);
            else if(NearCourt)Button(s,interact,(Application.isMobilePlatform?"":"F    ")+"투호와 일일 의뢰",amber);
            else if(ferry || near!=Landmark.None || soul>=0 || find || bellHere)
            {
                string verb=ferry?PierVerb:bellHere?"놋방울 살펴보기":find?"꽃신과 편지 살펴보기":soul>=0?soulNames[soul]+" 대화":near==Landmark.Tracks?(fight.LanternLit?"발자국 조사 · 장산범 전투":"등불 켜기"):near==Landmark.Yeoni?"연이와 대화":near==Landmark.Pass?"마을 입구 살펴보기":near==Landmark.Inn?"주모와 대화":near==Landmark.Lantern?"등롱 줍기":
                    quests.Main==QuestStage.Accepted || quests.Main==QuestStage.Investigated?"붉은 매듭 조사":"나루터 전투";
                Button(s,interact,(Application.isMobilePlatform?"":"F     ")+verb,amber);
            }
            if(fight.InRange)
            {
                string status=fight.OutOfReach>0?"금련진   ·   사거리 밖":
                    fight.LotusAge<1.5f?"금련진   "+fight.LotusHits+"개 적중":
                    fight.BurnsLeft>0?"홍염부   남은 피해 "+fight.BurnsLeft+"회":"허수아비 수련   ·   경험치 없음";
                s.Box(new Rect(458,31,364,43),inkBlue);
                s.Text(640,52,18,status,amber,true);
            }
            else
            {
                s.Box(new Rect(205,656,870,43),inkBlue);
                s.Text(640,677,17,Application.isMobilePlatform?"왼쪽 드래그   이동       오른쪽 드래그   시점       가까이 가서 대화 버튼을 누르세요":"WASD   이동      Q / E   시점      F   상호작용      R   바로 전투      I   서장 다시 보기      M   음악",paper,true);
            }
        }
        else
        {
            if(fight.Tiger)
            {
                if(fight.LanternLit && !fight.TigerHidden)Mark(s,fight.Ghost,2.55f+fight.TigerLeap*1.28f,"장산범 본체",jade);
                if(fight.Images && !fight.LanternLit)
                {
                    s.Round(new Rect(508,579,264,45),14,inkBlue);
                    s.Text(640,602,19,"“소하님, 이쪽이에요!”",amber,true);
                }
            }
            else if(fight.State==ActionState.Waiting)s.Text(1166,207,16,"B   주막으로",paper,true);
        }
        if(village)DrawTracker(s);
        DrawLantern(s);
        DrawPotion(s);
        if(noticeTime>0)
        {
            s.Box(new Rect(420,465,440,48),inkBlue);
            s.Text(640,488,19,notice,jade,true);
        }
        if(arrivalFade>0)s.Box(new Rect(-1500,-900,4280,2520),new Color(0,0,0,Mathf.Clamp01(arrivalFade/.75f)));
    }
}
