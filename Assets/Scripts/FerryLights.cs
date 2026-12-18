using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    System.Collections.IEnumerator CheckLightsScene(WaitForEndOfFrame end)
    {
        string key=BookKey+".signals."+System.Guid.NewGuid().ToString("N");
        try
        {
            Confirm();
            yield return end;
            CaptureScene("lights-offer");
            Confirm();
            if(!AskHost){Debug.LogError("GYH lights offer");Application.Quit(41);yield break;}
            Scene(true);
            Interact();
            yield return end;
            CaptureScene("lights-host");
            Confirm();
            motor.Position=FerryQuests.Pier;
            fight.LightLantern(false);
            Interact();
            pageTime=.3f;
            yield return end;
            CaptureScene("lights-signal");
            SignalReply();
            SignalReply();
            if(quests.Replies!=1){Debug.LogError("GYH signal debounce");Application.Quit(42);yield break;}
            StoreBook(key,quests);
            quests=LoadBook(key);
            Open(Page.Play);
            Interact();
            SignalReply();
            pulseAge=1;pageTime=2.41f;
            SignalReply();
            pulseAge=1;
            RiverInput(false,false);
            if(!fight.Rescue || fight.Alive!=4 || fight.Spirit!=0)
            {Debug.LogError("GYH ambush failed");Application.Quit(43);yield break;}
            yield return end;
            CaptureScene("lights-mobs");
            for(int i=0;i<900 && !fight.Finished;i++)fight.Tick(1f/30,0,0,false,false,true,i%20==0,i==0);
            if(fight.State!=ActionState.Cleared)
            {Debug.LogError("GYH rescue combat failed");Application.Quit(44);yield break;}
            EndAmbush();
            pageTime=1.5f;
            RefreshHero();
            yield return end;
            CaptureScene("lights-arrival");
            pageTime=ApproachTime;
            RiverInput(false,false);
            yield return end;
            CaptureScene("lights-gilsang");
            Confirm();
            yield return end;
            CaptureScene("lights-reward");
            if(page!=Page.Passage || quests.TotalXp!=1610 || quests.Potions!=18 || quests.AdvanceLights(fight))
            {Debug.LogError("GYH passage reward");Application.Quit(45);yield break;}
            Confirm();
            pageTime=SailTime*.52f;
            PoseVoyage(.04f);
            yield return end;
            CaptureScene("lights-boat");
            pageTime=SailTime;
            RiverInput(false,false);
            StoreBook(key,quests);
            quests=LoadBook(key);
            Scene(true);
            if(!motor.Willow || !quests.ByFerry(fight))
            {Debug.LogError("GYH arrival reload");Application.Quit(46);yield break;}
            yield return end;
            CaptureScene("willow");
            for(int i=0;i<66;i++)fight.Explore(1f/30,0,1,false,false);
            RefreshHero();
            yield return end;
            CaptureScene("willow-lane");
            if(motor.Position.z<49 || quests.ByFerry(fight))
            {Debug.LogError("GYH willow walk");Application.Quit(47);yield break;}
            for(int i=0;i<66;i++)fight.Explore(1f/30,0,-1,false,false);
            Interact();
            pageTime=SailTime*.5f;
            PoseVoyage(.04f);
            yield return end;
            CaptureScene("lights-home");
            RiverInput(true,false);
            if(quests.Across || page!=Page.Play || !quests.ByFerry(fight) || quests.TotalXp!=1610)
            {Debug.LogError("GYH return ride");Application.Quit(48);yield break;}
            Debug.Log("GYH lights: reply reload, four drowned, single reward, crossing, village reload, walk and return passed");
        }
        finally {PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
    }
    bool AskHost {get {return quests.LightsUnlocked && quests.Lights==CrossingStep.AskHost;}}
    bool UsingPier {get {return quests.LightsUnlocked && quests.Lights>=CrossingStep.Signal;}}
    bool RiverTalk {get {return page==Page.Gilsang || page==Page.Passage;}}
    QuestStage LightStage
    {
        get
        {
            switch(quests.Lights)
            {
                case CrossingStep.Offer:return QuestStage.Available;
                case CrossingStep.Meet:return QuestStage.Ready;
                case CrossingStep.Complete:return QuestStage.Complete;
                default:return QuestStage.Accepted;
            }
        }
    }
    string LightGoal()
    {
        switch(quests.Lights)
        {
            case CrossingStep.Offer:return "솔재마을 연이와 대화";
            case CrossingStep.AskHost:return "주막에서 주모에게 물어보기";
            case CrossingStep.Signal:return "선착장에서 신호 보내기  "+quests.Replies+" / 3";
            case CrossingStep.Defend:return "선착장으로 돌아가 물귀 처치";
            case CrossingStep.Meet:return "선착장에서 등불 켜고 길상과 대화";
            default:return "완료";
        }
    }
    string PierMarker {get {return quests.CanSail?"버들마을 배편":quests.Lights==CrossingStep.Meet?"길상  ?":"선착장";}}
    string PierVerb
    {
        get
        {
            if(quests.CanSail)return quests.Across?"나루터로 돌아가기":"버들마을로 출발";
            if(quests.Lights==CrossingStep.Defend)return "물귀와 전투";
            if(!fight.LanternLit)return "등불 켜기";
            return quests.Lights==CrossingStep.Meet?"길상과 대화":"강 건너 신호 살펴보기";
        }
    }
    void LightsBriefing(StoryCanvas s,out string a,out string b,out string c,out string action)
    {
        if(page==Page.RiverHost)
        {
            a="강 건너요? 홍수 때 잠긴 버들마을인데…";
            b="불빛이 세 번 깜빡이면 살려 달라는 신호예요.";
            c="선착장 끝에서 등불로 세 번 답해 주실래요?";
            action="선착장으로 갈게요";
        }
        else if(page==Page.Gilsang)
        {
            a="제 신호를 보셨군요. 전 사공 길상입니다.";
            b="버들마을에 아직 데려오지 못한 사람들이 있어요.";
            c="제 배로 모셔다 드릴게요. 함께 가 주시겠어요?";
            action="보상 받기";
        }
        else if(page==Page.Passage)
        {
            a="고맙습니다. 배는 언제든 타실 수 있어요.";
            b="마을 길이 물에 잠겼으니 발밑을 조심하세요.";
            c="돌아오실 땐 선착장에서 이 배를 타시면 됩니다.";
            action="버들마을로 출발";
        }
        else if(quests.Lights==CrossingStep.Offer)
        {
            a="소하님, 어젯밤에 강 건너에서 불빛을 봤어요.";
            b="아무도 안 산다는데 세 번씩 깜빡이더라고요.";
            c="주막에 있는 언니한테 좀 물어봐 주실래요?";
            action="의뢰 수락";
        }
        else
        {
            a="그날 밤에 단이 자리도 마련했어요.";
            b=quests.CanSail?"길상 아저씨가 다시 배를 모신다면서요?":"그런데 강 건너에 누가 남아 있는 걸까요?";
            c=AskHost?"주막에 있는 언니라면 뭔가 알 거예요.":"강가에 가실 때 조심하세요.";
            action="대화 끝내기";
        }
        s.Text(626,469,19,(quests.CanSail?"보상 수령 완료    ·    ":"")+"경험치 "+FerryQuests.LightsXp+
            "    ·    체력 물약 "+FerryQuests.LightsPotions+"개",jade);
    }
    bool ConfirmLights()
    {
        if(!quests.LightsUnlocked)return false;
        if(page==Page.GuestReward){Open(Page.Delivery);return true;}
        if(page==Page.Passage){BeginSailing();return true;}
        if(page!=Page.Delivery && page!=Page.RiverHost && page!=Page.Gilsang)return false;
        var before=LightStage;
        if(quests.AdvanceLights(fight))
        {
            SaveQuest(before,LightStage);
            if(quests.CanSail){Open(Page.Passage);RefreshHero();return true;}
            Tell(AskHost?"나루 주막으로 가서 주모와 대화하세요.":"선착장 끝에서 등불을 켜세요.");
        }
        Open(Page.Play);
        return true;
    }
    void InteractFerry()
    {
        if(quests.CanSail){BeginSailing();return;}
        if(quests.Lights==CrossingStep.Defend){StartAmbush();return;}
        if(!fight.LanternLit)ToggleLantern();
        if(quests.Lights==CrossingStep.Meet){Open(Page.Gilsang);return;}
        motor.Position=FerryQuests.Pier;
        motor.Facing=motor.Yaw=0;
        pulseAge=10;
        Open(Page.Signal);
        RefreshHero();
    }
    void StartAmbush()
    {
        village=false;
        fight=Encounter.Ambush(quests.TotalXp,fight.Health);
        noticeTime=0;
        Open(Page.Play);
        RefreshHero();
    }
    void EndAmbush()
    {
        SaveBook();
        Scene(true,true);
        motor.Position=FerryQuests.Pier;
        motor.Facing=motor.Yaw=0;
        fight.LightLantern(true);
        Open(Page.Approach);
        RefreshHero();
    }
    static readonly Rect exitAmbush=new Rect(475,640,330,52);
    void AmbushHud(float mid,float top,float w,float r,Color blue,Color gold)
    {
        TextAt(mid,top,w*.45f,.28f*r,fight.Surge?"물살귀    "+fight.Mobs[0].Hp+" / "+Encounter.SurgeHp:fight.EchoFight?"메아리귀    "+fight.Mobs[0].Hp+" / "+Encounter.EchoHp:(fight.Nets?"물에 잠긴 마을    ·    그물귀 ":"강 건너의 불빛    ·    물귀 ")+(fight.Mobs.Length-fight.Alive)+" / "+fight.Mobs.Length,gold);
        if(!fight.Finished)
        {
            string tip=fight.Hurt>0?"피격  −"+fight.LastHurt:fight.Dodge>0?"회피 성공":
                fight.Surge?SurgeHint():fight.EchoFight?(fight.Repeating?"같은 자리에 한 번 더!":"붉은 원 밖으로 구르세요."):
                fight.LotusAge<1.25f?"금련진   "+fight.LotusHits+"명 적중":fight.Nets?"붉은 원이 차기 전에 굴러 피하세요.":"물귀를 모두 물리치세요";
            TextAt(mid,top+r*.48f,w,.21f*r,tip,Color.white);
            ActionButtons(r,blue,gold,false);
            return;
        }
        Fill(new Rect(0,0,w,Screen.height),new Color(.01f,.03f,.06f,.68f));
        TextAt(mid,Screen.height*.43f,w,.47f*r,"등불이 꺼졌다",gold);
        TextAt(mid,Screen.height*.54f,w,.23f*r,fight.Surge?"무너진 집에서 다시 도전할 수 있어요.":fight.EchoFight?"다시 도전하거나 사당 서쪽 석등으로 돌아오세요.":fight.Nets?"금줄 앞에서 다시 도전할 수 있어요.":"신호를 다시 보내지 않고 바로 도전할 수 있어요.",Color.white);
        canvas.Layout(Screen.width,Screen.height);
        foreach(Rect b in new[]{interact,exitAmbush})
        {
            float y=canvas.y0+canvas.scale*b.y;
            Fill(new Rect(mid-b.width*.5f*canvas.scale,y,b.width*canvas.scale,b.height*canvas.scale),blue);
            TextAt(mid,y+b.height*.5f*canvas.scale,b.width*canvas.scale,.23f*r,
                b==interact?"다시 도전":fight.Nets || fight.Surge || fight.EchoFight?"버들마을 선착장으로":"주막으로 돌아가기",gold);
        }
    }
}
