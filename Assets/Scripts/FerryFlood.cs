using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    System.Collections.IEnumerator CheckFloodScene(WaitForEndOfFrame end)
    {
        string key=BookKey+".willow."+System.Guid.NewGuid().ToString("N");
        try
        {
            Interact();
            FinishSailing();
            yield return end;
            if(!willowCast || !spiritRoots[0].activeSelf || spiritRoots[1].activeSelf)
            {Debug.LogError("GYH healer visibility");Application.Quit(49);yield break;}
            motor.Position=new V(1.73f,0,45.86f);
            Interact();
            yield return end;
            CaptureScene("willow-healer");
            Confirm();
            motor.Position=new V(3.56f,0,49.24f);
            fight.LightLantern(false);
            RefreshHero();
            if(floodProps[2].activeSelf || quests.AdvanceFlood(fight))
            {Debug.LogError("GYH dark bowl");Application.Quit(50);yield break;}
            Interact();Interact();
            yield return end;
            CaptureScene("willow-bowl");
            Open(Page.Play);
            Interact();Confirm();
            StoreBook(key,quests);
            quests=LoadBook(key);
            Scene(true);
            fight.LightLantern(true);
            motor.Position=new V(4.03f,0,48.97f);
            motor.Yaw=motor.Facing=-1;
            RefreshHero();
            yield return end;
            CaptureScene("willow-trail");CaptureChart(Region.Willow,"willow");
            motor.Position=new V(-.94f,0,51.58f);
            Interact();
            yield return end;
            CaptureScene("willow-ribbon");
            Confirm();
            if(!fight.Nets || fight.Alive!=2)
            {Debug.LogError("GYH crab spawn");Application.Quit(51);yield break;}
            for(int i=0;i<30;i++)fight.Tick(1f/30,0,0,false,false,false);
            RefreshHero();
            yield return end;
            CaptureScene("willow-crabs");
            for(int i=0;i<300 && fight.Alive==2;i++)fight.Tick(1f/30,0,0,false,false,true,false,false);
            if(fight.Alive!=1){Debug.LogError("GYH first crab");Application.Quit(55);yield break;}
            SaveBook();
            StoreBook(key,quests);
            quests=LoadBook(key);
            Scene(true);
            motor.Position=new V(-.94f,0,51.58f);
            Interact();Confirm();
            if(!fight.Nets || fight.Alive!=1 || fight.Hero.Total!=1655)
            {Debug.LogError("GYH net resume");Application.Quit(56);yield break;}
            for(int i=0;i<780 && !fight.Finished;i++)fight.Tick(1f/30,0,0,false,false,true,i%30==0,i==0);
            if(!EndNetsIfNeeded() || quests.Flood!=FloodStep.Find || !motor.Willow)
            {Debug.LogError("GYH crab victory");Application.Quit(52);yield break;}
            motor.Position=new V(0,0,61.8f);
            motor.Yaw=motor.Facing=0;
            fight.Tick(.18f,0,0,false,false,false);
            noticeTime=0;RefreshHero();yield return end;CaptureScene("causeway");InspectWaterSpirit();
            if(!fight.Roaming || fight.Pursuers==0){NightError("causeway pursuit");yield break;}
            motor.Position=new V(.26f,0,55.72f+Hill.RoadLength);
            fight.Tick(.1f,0,0,false,false,false);
            if(!fight.Training || fight.Pursuers>0){NightError("upper village retreat");yield break;}
            Interact();
            yield return end;
            CaptureScene("willow-sister");
            Confirm();
            motor.Position=new V(1.78f,0,46);
            Interact();Confirm();
            yield return end;
            CaptureScene("willow-reward");
            StoreBook(key,quests);
            quests=LoadBook(key);
            if(page!=Page.FloodReward || quests.Flood!=FloodStep.Complete ||
                quests.TotalXp!=2050 || quests.Potions!=22 || quests.AdvanceFlood(fight))
            {Debug.LogError("GYH flood payout");Application.Quit(53);yield break;}
            Confirm();
            motor.Position=WillowBank.Landing;
            Interact();FinishSailing();
            yield return end;
            if(willowCast || motor.Willow || quests.Across || floodProps[0].activeSelf)
            {Debug.LogError("GYH casting reset");Application.Quit(54);yield break;}
            Debug.Log("GYH flood: healer, lantern, cancelled clue, one-crab reload, net crabs, survivor, 2050 XP, 22 potions and return passed");
        }
        finally {PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
    }
    FloodTarget floodTarget;
    bool FloodTalk {get {return page==Page.Flood || page==Page.FloodReward;}}
    bool IsTrace {get {return floodTarget==FloodTarget.Bowl || floodTarget==FloodTarget.Ribbon;}}
    static readonly Color reedGold=new Color(1,.86f,.51f);
    string FloodGoal()
    {
        if(!quests.Across)return "선착장에서 버들마을로 건너가기";
        switch(quests.Flood)
        {
            case FloodStep.Offer:return "선착장 앞 약초꾼 채령과 대화";
            case FloodStep.Bowl:return fight.LanternLit?"불 켜진 집 앞 죽그릇 조사":"집 앞에서 등불 켜기";
            case FloodStep.Ribbon:return fight.LanternLit?"발자국 끝의 붉은 천 조사":"등불 켜고 발자국 찾기";
            case FloodStep.Fight:return "금줄 옆 그물귀 처치   "+(quests.NetsCleared==0?"0":"1")+" / 2";
            case FloodStep.Find:return "북쪽 둑길 끝에서 다래 찾기";
            case FloodStep.Report:return "채령에게 다래의 소식 전하기";
            default:return "완료";
        }
    }
    void InspectWaterSpirit()
    {
        Transform actor=transform.Find("Water spirit 1");
        if(!actor || !actor.gameObject.activeSelf)throw new System.InvalidOperationException("Missing water spirit");
        Transform view=cam.transform;
        Vector3 p=view.position;
        Quaternion rot=view.rotation;
        float fov=cam.fieldOfView;
        bool old=portrait;
        try
        {
            portrait=true;
            view.position=actor.TransformPoint(new Vector3(.39f,1.64f,1.96f));
            view.LookAt(actor.TransformPoint(new Vector3(0,1.427f,.22f)));
            cam.fieldOfView=35;
            CaptureScene("water-spirit");
            view.position=actor.TransformPoint(new Vector3(-1.73f,1.39f,2.48f));
            view.LookAt(actor.TransformPoint(new Vector3(0,.98f,.08f)));
            cam.fieldOfView=39;
            CaptureScene("water-spirit-side");
        }
        finally
        {
            view.SetPositionAndRotation(p,rot);cam.fieldOfView=fov;portrait=old;
        }
    }
    string FloodSpeaker
    {
        get
        {
            switch(floodTarget)
            {
                case FloodTarget.Healer:return "버들마을    /    약초꾼 채령";
                case FloodTarget.Survivor:return "버들마을    /    다래";
                default:return "버들마을    /    윤소하";
            }
        }
    }
    void VisitFlood()
    {
        floodTarget=quests.FloodNear(fight);
        if(floodTarget==FloodTarget.None)return;
        if(IsTrace && !fight.LanternLit){ToggleLantern();RefreshHero();return;}
        Open(Page.Flood);
    }
    void ConfirmFlood()
    {
        var before=quests.FloodStage;
        if(page==Page.FloodReward || floodTarget!=quests.FloodNear(fight)){Open(Page.Play);return;}
        if(floodTarget==FloodTarget.Nest){StartWillowBattle(quests.StartNets(fight));return;}
        if(!quests.AdvanceFlood(fight)){Open(Page.Play);return;}
        SaveQuest(before,quests.FloodStage);
        if(quests.Flood==FloodStep.Fight){StartWillowBattle(quests.StartNets(fight));return;}
        if(quests.Flood==FloodStep.Complete)
        {
            Open(Page.FloodReward);
            RefreshHero();
            return;
        }
        Open(Page.Play);
        Tell(FloodGoal());
    }
    void FloodBriefing(StoryCanvas s,out string a,out string b,out string c,out string action)
    {
        action="대화 끝내기";
        if(floodTarget==FloodTarget.Bowl)
        {
            a="죽이 아직 따뜻해. 작은 숟가락도 두 개 있네.";
            b="그릇에 매화가 그려져 있어. 다래가 두고 갔을까?";
            c="여기서부터 젖은 발자국이 이어져 있어.";
            action="발자국 따라가기";
        }
        else if(floodTarget==FloodTarget.Ribbon)
        {
            a="금줄에 붉은 천이 묶여 있어. 다래가 남겼나 봐.";
            b="저쪽에서 누가 살려 달라고 하는데…";
            c="조심해! 물속에서 그물귀가 올라온다!";
            action="그물귀와 전투";
        }
        else if(floodTarget==FloodTarget.Nest)
        {
            a="금줄 아래에서 낡은 그물이 꿈틀거린다.";
            b=quests.Flood==FloodStep.Complete?"다시 그물귀가 모여들었어.":"남은 그물귀를 먼저 처리해야겠어.";
            c="저 그물 너머에 누가 있는 것 같아.";
            action=quests.Flood==FloodStep.Complete?"그물귀 사냥":"전투 이어가기";
        }
        else if(floodTarget==FloodTarget.Survivor)
        {
            a="언니가 보내셨다고요? 전 다래예요.";
            b="아이들을 뒷산으로 보내다 발목을 다쳤어요.";
            c="언니한테 제가 여기 있다고 좀 전해 주실래요?";
            action="소식 전하러 가기";
            if(quests.Flood!=FloodStep.Find)
            {
                a="아이들은 뒷산 쪽으로 뛰어갔어요.";
                b="다리가 아파서 전 여기까지밖에 못 왔어요.";
                c=quests.Flood==FloodStep.Report?"언니가 많이 걱정할 거예요.":"언니한테 알려 주셔서 고마워요.";
                action="대화 끝내기";
            }
        }
        else if(quests.Flood==FloodStep.Offer)
        {
            a="혹시 제 동생 다래 못 보셨어요?";
            b="아이들한테 죽을 가져다준다고 나갔거든요.";
            c="불 켜진 집 앞에서 등불로 흔적 좀 찾아 주실래요?";
            action="의뢰 수락";
        }
        else if(quests.Flood==FloodStep.Report)
        {
            a="다래가 윗마을에 있다고요? 살아 있었구나!";
            b="다리를 다쳤다니 제가 약을 챙겨서 갈게요.";
            c="동생을 찾아 주셔서 정말 고마워요.";
            action="보상 받기";
        }
        else if(quests.Flood==FloodStep.Complete)
        {
            a=quests.Shrine>=ShrineStep.Report?"여울이랑 산이도 무사하다고요?":"뒷산으로 올라간 아이들이 둘이라고요?";
            b=quests.Shrine>=ShrineStep.Report?"마침 죽이 다 됐어요. 한 그릇씩 줘야겠네요.":"거기엔 오래된 사당 하나밖에 없는데…";
            c=quests.Shrine>=ShrineStep.Report?"다들 무사해서 정말 다행이에요.":"아직 마을로 돌아온 아이는 없어요.";
        }
        else
        {
            a="다래는 늘 매화가 그려진 그릇을 써요.";
            b="길을 잃지 않게 붉은 천을 묶어 두기도 하고요.";
            c=FloodGoal();
        }
        if(floodTarget==FloodTarget.Healer)
            s.Text(626,469,19,(quests.Flood==FloodStep.Complete?"보상 수령 완료    ·    ":"")+"경험치 "+FerryQuests.FloodXp+
                "    ·    체력 물약 "+FerryQuests.FloodPotions+"개",jade);
        else if(floodTarget==FloodTarget.Nest || floodTarget==FloodTarget.Ribbon)
            s.Text(626,469,19,"그물귀 한 마리당 경험치 "+Encounter.CrabXp,jade);
    }
    void StartWillowBattle(Encounter next)
    {
        if(next==null){Open(Page.Play);return;}
        village=portrait=inspectKeeper=false;
        fight=next;
        noticeTime=0;
        Open(Page.Play);
        RefreshHero();
    }
    void RetryNets()
    {
        StartWillowBattle(Encounter.NetCrabs(quests.TotalXp,0,quests.Flood==FloodStep.Fight?quests.NetsCleared:0));
    }
    bool EndNetsIfNeeded()
    {
        bool win=fight.State==ActionState.Cleared;
        if(!win && (fight.Finished || (motor.Position-Encounter.NetStart).Length<9.2f && motor.Position.z>44.6f))return false;
        SaveBook();
        Scene(true,true);
        motor.Zoom=5.52f;
        if(win && quests.Flood==FloodStep.Find)
        {
            if((motor.Position-FerryQuests.Survivor).Length<.82f)
                motor.Position=FerryQuests.Survivor-new V(0,0,1.18f);
            motor.Yaw=motor.Facing=Mathf.Atan2(FerryQuests.Survivor.x-motor.Position.x,FerryQuests.Survivor.z-motor.Position.z);
            RefreshHero();
            Tell("북쪽 둑길 끝에 누가 있어요.");
        }
        else Tell(win?"그물귀를 모두 물리쳤어요.":"전투를 벗어났어요. 금줄에서 다시 도전하세요.");
        return true;
    }
    void ResidentMark(StoryCanvas s,V at,string name,string status)
    {
        Color color=status=="?"?jade:amber;
        var point=World(at)+Vector3.up*2.11f;
        Vector2 pos=s.Project(point);
        if(status!="" && pos.x>102 && pos.x<1110 && cam.WorldToViewportPoint(point).z>0)
        {
            float y=pos.y-37+3*Mathf.Sin(fight.Time*3);
            if(labelCount<labels.Length)labels[labelCount++]=new Rect(pos.x-18,y-18,36,36);
            s.Round(new Rect(pos.x-17,y-17,34,34),17,color);
            s.Round(new Rect(pos.x-15,y-15,30,30),15,inkBlue);
            s.Text(pos.x,y-1,26,status,color,true);
            status="";
        }
        Mark(s,at,2.11f,name+status,color);
    }
    void FloodMarkers(StoryCanvas s)
    {
        if(quests.LedgerOpen)
        {
            Card(s,20,"메인",quests.ForgottenOpen?FerryQuests.ForgottenTitle:quests.NamesOpen?FerryQuests.NamesTitle:quests.NightOpen?FerryQuests.NightTitle:quests.FareOpen?FerryQuests.FareTitle:quests.TempleOpen?FerryQuests.TempleTitle:quests.StationOpen?FerryQuests.StationTitle:quests.MissingOpen?FerryQuests.MissingTitle:FerryQuests.LedgerTitle,quests.ForgottenOpen?quests.ForgottenStage:quests.NamesOpen?quests.NamesStage:quests.NightOpen?quests.Night:quests.FareOpen?quests.Fare:quests.TempleOpen?quests.TempleStage:quests.StationOpen?quests.StationStage:quests.MissingOpen?quests.MissingStage:quests.LedgerStage,LedgerGoal(),amber);
            if(OldPier.BeyondBank(motor.Position))Mark(s,OldPier.Launch,1.24f,"버들마을",jade);
        }
        else if(quests.SendOpen)SendMarkers(s);
        else if(quests.PaperOpen)PaperMarkers(s);
        else if(quests.EchoOpen)EchoMarkers(s);
        else if(quests.ShrineOpen)ShrineMarkers(s);
        else Card(s,20,"메인",FerryQuests.FloodTitle,quests.FloodStage,FloodGoal(),amber);
        FloodStep step=quests.Flood;
        if(step==FloodStep.Offer || step==FloodStep.Report || (motor.Position-FerryQuests.Healer).Length<2.26f)
            ResidentMark(s,FerryQuests.Healer,"채령",step==FloodStep.Offer?"!":step==FloodStep.Report?"?":"");
        if(step==FloodStep.Bowl)Mark(s,FerryQuests.Bowl,.86f,fight.LanternLit?"죽그릇":"불 켜진 집",jade);
        if(step==FloodStep.Ribbon || step==FloodStep.Fight || (step==FloodStep.Complete && (motor.Position-FerryQuests.Ribbon).Length<7))
            Mark(s,FerryQuests.Ribbon,1.78f,step==FloodStep.Ribbon?(fight.LanternLit?"붉은 천":"금줄"):"그물귀",reedGold);
        if(!quests.ShrineOpen && (step==FloodStep.Find || quests.FoundSister && (motor.Position-FerryQuests.Survivor).Length<5))
            ResidentMark(s,FerryQuests.Survivor,"다래",step==FloodStep.Find?"!":"");
        FloodTarget target=quests.FloodNear(fight);
        if(quests.NearSend(fight) || quests.PaperNear(fight)!=PaperPoint.None || quests.EchoNear(fight)!=EchoPoint.None || quests.ShrineNear(fight)!=ShrinePoint.None || target==FloodTarget.None || quests.ByFerry(fight))return;
        string verb=target==FloodTarget.Healer?"채령과 대화":target==FloodTarget.Survivor?"다래와 대화":
            target==FloodTarget.Nest?"그물 살펴보기":!fight.LanternLit?"등불 켜기":target==FloodTarget.Bowl?"죽그릇 살펴보기":"붉은 천 살펴보기";
        Button(s,interact,(Application.isMobilePlatform?"":"F    ")+verb,amber);
    }
}
