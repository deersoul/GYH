using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    bool InMarket { get { return page==Page.Market; } }
    bool NearMarket { get { return village && !motor.Willow && !motor.Vale && !fight.Roaming &&
        (motor.Position-NightMarket.Front).Length<2.42f; } }
    bool Chasing { get { return marketPursuit && page==Page.Play; } }
    bool marketPursuit;
    FerryQuests rehearsal;
    FerryQuests MarketBook { get { return rehearsal??quests; } }
    int choice;
    Material marketInk;
    Transform stall,merchant,glints;
    readonly Transform[] omens=new Transform[3];
    readonly Transform[] gifts=new Transform[3],goblinFeet=new Transform[2],charms=new Transform[2];
    static readonly Rect marketQuit=new Rect(42,33,157,54),probe=new Rect(377,553,252,57),
        unwrap=new Rect(651,553,252,57),beginRun=new Rect(472,553,336,57);
    static Rect GiftCard(int j){return new Rect(276+j*251,487,226,55);}
    static Rect CharmButton(int j){return new Rect(479+j*296,639,284,56);}

    Transform MakeMarketPart(MarketArt.Part part)
    {
        if(!marketInk)marketInk=new Material(Resources.Load<Shader>("NightMarket"));
        string title="Bazaar "+part;
        valeMeshes.Add(MakeMesh(title,new MarketArt(part),false,part!=MarketArt.Part.Stand));
        Transform node=transform.Find(title);
        node.gameObject.layer=2;
        node.GetComponent<MeshRenderer>().sharedMaterial=marketInk;
        return node;
    }
    void SyncMarket()
    {
        float t=Time.unscaledTime;
        for(int i=0;i<2;i++)
        {
            bool wearing=(int)quests.EquippedCharm==i+1 && page==Page.Play && !portrait && !inspectKeeper && traveler.activeSelf;
            if(wearing && !charms[i])charms[i]=MakeMarketPart(i==0?MarketArt.Part.Bell:MarketArt.Part.Plum);
            if(!charms[i])continue;
            DisplayHill(charms[i].gameObject,wearing);
            if(!wearing)continue;
            charms[i].rotation=Quaternion.Euler(0,180+motor.Yaw*Mathf.Rad2Deg,Mathf.Sin(t*4)*14);
            charms[i].position=World(guide.Lantern)-charms[i].up*.249f;
        }
        bool show=village && !motor.Vale && !motor.Willow && !portrait && !inspectKeeper && page!=Page.Intro &&
            (InMarket || Chasing || (motor.Position-NightMarket.Stall).Length<31);
        if(!stall && !show)return;
        if(!stall)
        {
            stall=MakeMarketPart(MarketArt.Part.Stand);
            stall.position=World(NightMarket.Stall);
            merchant=MakeMarketPart(MarketArt.Part.Merchant);
            glints=MakeMarketPart(MarketArt.Part.Shine);
            for(int j=0;j<3;j++)gifts[j]=MakeMarketPart(MarketArt.Part.Jade+j);
            for(int j=0;j<2;j++)
            {
                goblinFeet[j]=j==0?MakeMarketPart(MarketArt.Part.Shoe):Instantiate(goblinFeet[0]);
                goblinFeet[j].SetParent(merchant,false);
                goblinFeet[j].localPosition=new Vector3(j==0?-.136f:.136f,0,0);
            }
        }
        DisplayHill(stall.gameObject,show);
        DisplayHill(merchant.gameObject,show);
        DisplayHill(glints.gameObject,show && (Chasing || InMarket));
        foreach(var gift in gifts)DisplayHill(gift.gameObject,show);
        bool reveal=InMarket && MarketBook.Bazaar==BazaarStep.Choosing && MarketBook.Inspected>=0;
        int clue=reveal?(int)MarketBook.HintAt(MarketBook.Inspected)-1:-1;
        for(int j=0;j<3;j++)
        {
            if(j==clue && !omens[j])
                omens[j]=MakeMarketPart(j==0?MarketArt.Part.Bell:j==1?MarketArt.Part.Petals:MarketArt.Part.Coins);
            if(omens[j])DisplayHill(omens[j].gameObject,j==clue);
        }
        if(!show)return;
        FerryQuests q=MarketBook;
        float stride=q.RunTime*15;
        if(Chasing)
        {
            Vector3 p=World(NightMarket.Runner(q.RunTime));
            Vector3 d=World(NightMarket.Runner(q.RunTime+.16f))-p;
            merchant.position=p+Vector3.up*(.088f*Mathf.Abs(Mathf.Sin(stride)));
            merchant.rotation=Quaternion.LookRotation(-d)*Quaternion.Euler(-14,0,0);
            for(int i=0;i<2;i++)goblinFeet[i].localRotation=Quaternion.Euler(Mathf.Sin(stride)*(i==0?38:-38),0,0);
        }
        else
        {
            merchant.position=stall.position+new Vector3(0,.632f+.024f*Mathf.Sin(3*t),.318f);
            merchant.rotation=Quaternion.Euler(0,Mathf.Sin(t*1.7f)*8,0);
        }
        int lit=Chasing?q.Picked:!InMarket?-1:q.Bazaar==BazaarStep.Choosing?q.Inspected:q.Picked;
        DisplayHill(glints.gameObject,lit>=0);
        for(int j=0;j<3;j++)
        {
            Transform g=gifts[j];
            bool carried=j==lit && (Chasing || q.Bazaar==BazaarStep.Stolen || q.Bazaar==BazaarStep.Racing);
            g.localScale=Vector3.one*(carried?.69f:1);
            g.rotation=carried?merchant.rotation:Quaternion.identity;
            g.position=carried?merchant.TransformPoint(0,Chasing?.83f:.624f,Chasing?.353f:-.344f):
                stall.position+new Vector3((j-1)*.985f,.843f+(InMarket && j==choice?.028f+.022f*Mathf.Sin(t*4):0),-.31f);
            if(j!=lit)continue;
            glints.position=g.position;
            glints.rotation=Quaternion.Euler(0,t*71,0);
        }
        if(reveal)
        {
            Transform omen=omens[clue];
            if(clue==0)
            {
                omen.position=glints.position+new Vector3(.18f,.56f,-.26f);
                omen.rotation=Quaternion.Euler(0,0,Mathf.Sin(5*t)*21);
                omen.localScale=Vector3.one*1.8f;
            }
            else
            {
                omen.position=glints.position+Vector3.up*(.082f*Mathf.Sin(t*3));
                omen.rotation=Quaternion.Euler(0,t*87,0);
            }
        }
        Vector3 glow=glints.position+Vector3.up*.278f;
        marketInk.SetVector("_MarketGlow",new Vector4(glow.x,glow.y,glow.z,lit>=0?1:0));
    }
    void MarketCamera()
    {
        cam.transform.position=stall.position+new Vector3(0,1.71f,-4.85f);
        cam.transform.LookAt(stall.position+Vector3.up*1.19f);
        cam.fieldOfView=39;
    }
    void VisitMarket()
    {
        rehearsal=null;
        quests.VisitBazaar(Today,coinDice);
        choice=Mathf.Max(0,Mathf.Max(quests.Inspected,quests.Picked));
        noticeTime=0;
        SaveBook();
        Open(Page.Market);
    }
    void StartRun()
    {
        if(!MarketBook.StartPursuit() && MarketBook.Bazaar!=BazaarStep.Racing)return;
        marketPursuit=true;
        motor.Position=NightMarket.Front;
        motor.Facing=-1.67f;
        motor.Yaw=0;
        Open(Page.Play);
        SaveBook();
        RefreshHero();
    }
    void StepMarket(float dt,Vector2 move,bool roll)
    {
        motor.Yaw=0;
        fight.Tick(dt,move.x,move.y,false,roll,false);
        // Keep the pursuit on the bank, clear of exits and combat triggers.
        V p=motor.Position;
        motor.Position=new V(Mathf.Clamp(p.x,-6.8f,12),p.y,Mathf.Clamp(p.z,-25,-18.1f));
        MarketBook.Pursue(dt,motor.Position,motor.Rolling);
        if(MarketBook.Bazaar==BazaarStep.Settled)
        {
            marketPursuit=false;
            SaveBook();
            Open(Page.Market);
        }
        RefreshHero();
    }
    void ChaseCamera()
    {
        Vector3 p=World(motor.Position);
        Vector3 delta=World(NightMarket.Runner(MarketBook.RunTime))-p;
        Vector3 centre=p+Vector3.ClampMagnitude(delta*.5f,3.6f)+Vector3.up*.63f;
        cam.transform.position=centre+new Vector3(0,5.1f,-6.65f)*Mathf.Clamp(.8f+delta.magnitude*.049f,1,1.68f);
        cam.transform.LookAt(centre);
        cam.fieldOfView=48;
    }
    void MarketInput(bool close,bool confirm)
    {
        if(close || Pressed(marketQuit))
        {
            rehearsal=null;
            Open(Page.Play);return;
        }
        FerryQuests q=MarketBook;
        bool changed=false;
        if(q.Bazaar==BazaarStep.Choosing)
        {
            for(int i=0;i<3;i++)
                if(Pressed(GiftCard(i)) || Pressed(new Rect(277+i*251,301,224,152)) ||
                    Input.GetKeyDown(KeyCode.Alpha1+i))choice=i;
            if(Input.GetKeyDown(KeyCode.A)||Input.GetKeyDown(KeyCode.LeftArrow))choice=(choice+2)%3;
            if(Input.GetKeyDown(KeyCode.D)||Input.GetKeyDown(KeyCode.RightArrow))choice=(choice+1)%3;
            if(Pressed(probe) || Input.GetKeyDown(KeyCode.L))changed=q.InspectBundle(choice);
            else if(Pressed(unwrap) || confirm)changed=q.Unwrap(choice);
        }
        else if(Pressed(beginRun) || confirm)
        {
            if(q.Bazaar!=BazaarStep.Settled){StartRun();return;}
            rehearsal=new FerryQuests();
            rehearsal.VisitBazaar(Today,coinDice);
            choice=0;
        }
        if(q==quests)
        {
            for(int i=0;i<2;i++)
                if(Pressed(CharmButton(i)))changed|=quests.ChangeCharm((NightPrize)(i+1));
            if(changed)
                SaveBook();
        }
        Follow();
    }
    static string PrizeText(NightPrize p)
    {
        switch(p)
        {
            case NightPrize.Bell:return "금방울 장식";
            case NightPrize.Plum:return "매화 장식";
            case NightPrize.Cash:return "엽전 3개";
            case NightPrize.Medicine:return "체력 물약 3개";
            default:return "달빛 조각 1개";
        }
    }
    void DrawMarket(StoryCanvas s)
    {
        var q=MarketBook;
        bool practice=q!=quests,phone=Application.isMobilePlatform;
        if(Chasing)
        {
            V thief=NightMarket.Runner(q.RunTime);
            Vector2 pt=s.Project(World(thief)+Vector3.up*2.17f);
            float left=NightMarket.Limit-q.RunTime;
            s.Round(new Rect(382,24,516,86),18,inkBlue);
            s.Text(640,53,24,(practice?"연습   ·   ":"")+"도깨비를 잡아라!      "+left.ToString("0.0")+"초",amber,true,true);
            s.Round(new Rect(416,82,448,7),3,new Color(.25f,.23f,.23f));
            s.Round(new Rect(416,82,448*left/NightMarket.Limit,7),3,left<4?new Color(1,.33f,.25f):jade);
            float x=Mathf.Clamp(pt.x,85,1195),y=Mathf.Clamp(pt.y,145,626);
            s.Round(new Rect(x-75,y-20,150,40),13,inkBlue);
            s.Text(x,y,18,"도깨비  "+(motor.Position-thief).Length.ToString("0.0")+"m",amber,true);
            return;
        }
        bool choosing=q.Bazaar==BazaarStep.Choosing,done=q.Bazaar==BazaarStep.Settled;
        s.Round(new Rect(325,12,630,84),18,inkBlue);
        s.Text(640,38,29,"도깨비 야시장",amber,true,true);
        s.Text(640,71,18,practice?"연습 중   ·   실제 보상은 지급되지 않아요":choosing?"하루 한 번 무료   ·   보따리 셋 중 하나를 골라 보세요":done?"오늘의 보상 수령 완료   ·   한국 시간 자정에 다시 열려요":"도깨비가 보따리를 들고 달아났어요!",paper,true);
        Button(s,marketQuit,phone?"나가기":"Esc   나가기",paper);
        s.Round(new Rect(191,441,898,182),18,inkBlue);
        if(choosing)
        {
            string clue="보따리를 고르고 등불을 한 번 비춰 보세요. 다른 보따리를 열어도 돼요.";
            if(q.Inspected>=0)
            {
                NightPrize p=q.HintAt(q.Inspected);
                clue=(q.Inspected+1)+"번에서 "+(p==NightPrize.Plum?"꽃잎이 날려요":p==NightPrize.Bell?"방울이 흔들려요":"엽전이 반짝여요")+"    ·    "+PrizeText(p)+"  75%    /    물약 3개  25%";
            }
            s.Text(640,464,20,clue,q.Inspected<0?paper:jade,true);
            for(int j=0;j<3;j++)
            {
                Rect r=GiftCard(j);
                s.Round(r,11,choice==j?amber:new Color(.19f,.28f,.3f));
                r.x+=2;r.y+=2;r.width-=4;r.height-=4;
                s.Round(r,10,choice==j?new Color(.34f,.19f,.11f):inkBlue);
                s.Text(r.center.x,r.center.y,19,(j+1)+"   "+(j==0?"비취빛":j==1?"연지빛":"쪽빛")+(j==q.Inspected?"   단서":" 보따리"),choice==j?amber:paper,true);
            }
            Button(s,probe,q.Inspected>=0?"등불 사용 완료":(phone?"":"L   ")+"등불 비추기",q.Inspected>=0?Color.gray:jade);
            Button(s,unwrap,(phone?"":"F   ")+(choice+1)+"번 풀어보기",amber);
        }
        else
        {
            s.Text(640,473,27,!done?"“이걸 갖고 싶으면 날 잡아 봐!”":q.CaughtThief?"보따리를 되찾았어요!":q.RunTime>0?"아쉽게 놓쳤어요":q.Payout==NightPrize.Shard?"이미 가진 장식이에요":"보따리를 풀었어요",amber,true,true);
            s.Text(640,518,21,done?(practice?"연습 결과    ":"획득    ")+PrizeText(q.Payout):"13초 안에 도깨비에게 바짝 다가가세요. 놓치면 달빛 조각을 남겨요.",paper,true);
            Button(s,beginRun,(phone?"":"F   ")+(done?"다시 연습하기  ·  보상 없음":"쫓아가기"),jade);
        }
        if(practice)return;
        s.Round(new Rect(188,632,906,70),16,inkBlue);
        s.Text(336,662,18,"등불 장식   ·   달빛 조각 "+quests.MoonShards+"개",paper,true);
        for(int j=0;j<2;j++)
        {
            NightPrize c=(NightPrize)(j+1);
            Button(s,CharmButton(j),PrizeText(c)+(quests.EquippedCharm==c?"   해제":quests.OwnCharm(c)?"   장착":"   조각 3개 교환"),
                quests.OwnCharm(c)?jade:quests.MoonShards>=3?amber:Color.gray);
        }
    }
    System.Collections.IEnumerator MarketCheck(WaitForEndOfFrame end)
    {
        motor.Position=NightMarket.Front;
        motor.Yaw=0;
        RefreshHero();yield return end;
        CaptureScene("market-town");
        CaptureChart(Region.Bank,"bazaar",9);
        if(PlaceRow(VisibleSites-1).yMax>=594){Debug.LogError("failed at map legend");yield break;}
        if(!NearMarket){Debug.LogError("failed at stall");yield break;}
        var rng=new System.Random(42);
        int seed=0;
        for(int i=0;i<500;i++)
        {
            var test=new FerryQuests();
            test.VisitBazaar(Today,rng);
            test.Unwrap(1);
            if(test.Bazaar!=BazaarStep.Stolen || test.Payout!=NightPrize.Plum)continue;
            seed=test.BundleSeed;break;
        }
        VisitMarket();
        choice=1;
        quests.BundleSeed=seed;
        quests.InspectBundle(choice);
        quests=JsonUtility.FromJson<FerryQuests>(JsonUtility.ToJson(quests));
        RefreshHero();yield return end;
        CaptureScene("market-open");
        quests.Unwrap(choice);
        Follow();yield return end;
        CaptureScene("market-thief");
        StartRun();
        if(!Chasing){Debug.LogError("failed at pursuit");yield break;}
        for(int i=0;i<31;i++)StepMarket(1f/60,Vector2.left,false);
        yield return end;
        CaptureScene("market-chase");
        for(int i=0;i<800 && Chasing;i++)
        {
            V d=(NightMarket.Runner(quests.RunTime)-motor.Position).Unit;
            StepMarket(1f/60,new Vector2(d.x,d.z),i==8);
        }
        yield return end;
        CaptureScene("market-prize");
        if(!quests.CaughtThief || quests.EquippedCharm!=NightPrize.Plum || !InMarket)
        {Debug.LogError("failed at catch");yield break;}
        MarketInput(false,true);
        rehearsal.BundleSeed=seed;
        rehearsal.Unwrap(1);
        StartRun();
        for(int i=0;i<132 && Chasing;i++)StepMarket(.1f,Vector2.zero,false);
        if(!InMarket || rehearsal.CaughtThief || rehearsal.MoonShards!=1 || quests.MoonShards!=0)
        {Debug.LogError("failed at timeout "+rehearsal.Bazaar+" "+rehearsal.RunTime+" "+rehearsal.CaughtThief);yield break;}
        MarketInput(true,false);
        RefreshHero();yield return end;
        Debug.Log("GYH market: clue, save/load, theft, pursuit, prize, practice timeout passed");
    }
}
