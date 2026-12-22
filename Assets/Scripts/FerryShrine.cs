using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    System.Collections.IEnumerator CheckShrineScene(WaitForEndOfFrame end)
    {
        string key=BookKey+".shrine."+System.Guid.NewGuid().ToString("N");
        try
        {
            Interact();FinishSailing();
            motor.Position=new V(.73f,0,55.92f+Hill.RoadLength);
            Interact();
            yield return end;
            CaptureScene("shrine-offer");
            Confirm();
            fight.LightLantern(false);
            motor.Position=Hill.Ground(.28f,61.32f);
            RefreshHero();
            if(prints.activeSelf || folded.activeSelf || quests.Shrine!=ShrineStep.Trail)
            {Debug.LogError("GYH hidden footprints");Application.Quit(57);yield break;}
            ToggleLantern();RefreshHero();
            yield return end;
            CaptureScene("shrine-trail");
            motor.Position=Hill.Ground(-.43f,64.52f);
            Interact();
            yield return end;
            CaptureScene("shrine-boat");
            Open(Page.Play);
            if(quests.Shrine!=ShrineStep.Trail){Debug.LogError("GYH boat cancel");Application.Quit(58);yield break;}
            Interact();Confirm();
            noticeTime=0;
            motor.Position=Hill.Ground(.09f,67.82f);
            RefreshHero();
            yield return end;
            CaptureScene("shrine-hall");
            motor.Position=Hill.Ground(1.72f,73.84f);
            Interact();Confirm();
            StoreBook(key,quests);
            quests=LoadBook(key);
            Scene(true);
            if(!lamps[1].activeSelf || lamps[0].activeSelf || quests.Shrine!=ShrineStep.Lamps)
            {Debug.LogError("GYH first lamp reload");Application.Quit(59);yield break;}
            motor.Position=Hill.Ground(-1.78f,73.76f);
            fight.LightLantern(false);
            Interact();Interact();
            yield return end;
            CaptureScene("shrine-lamp");
            Confirm();
            noticeTime=0;
            motor.Position=Hill.Ground(-1.43f,73.42f);
            motor.Yaw=motor.Facing=0;
            RefreshHero();
            yield return end;
            CaptureScene("shrine-lit");
            motor.Position=Hill.Ground(.18f,76.47f);
            Interact();
            yield return end;
            CaptureScene("shrine-children");
            Confirm();
            if(!sanTalking || quests.Shrine!=ShrineStep.Children)
            {Debug.LogError("GYH younger brother");Application.Quit(63);yield break;}
            yield return end;
            CaptureScene("shrine-san");
            Confirm();
            for(int i=0;i<60;i++)AnimateChildren(i/30f,1f/30);
            motor.Position=Hill.Ground(0,74.23f);
            RefreshHero();
            yield return end;
            CaptureScene("shrine-descent");
            for(int i=0;i<150;i++)AnimateChildren(i/30f,1f/30);
            StoreBook(key,quests);
            quests=LoadBook(key);
            Scene(true);
            if(!motor.ChildrenHome || !children[0].activeSelf || !children[1].activeSelf)
            {Debug.LogError("GYH rescued children reload");Application.Quit(62);yield break;}
            noticeTime=0;
            motor.Position=new V(.73f,0,55.78f+Hill.RoadLength);
            motor.Yaw=motor.Facing=0;
            RefreshHero();
            yield return end;
            CaptureScene("shrine-home");
            Interact();Confirm();
            StoreBook(key,quests);
            quests=LoadBook(key);
            yield return end;
            CaptureScene("shrine-reward");
            if(page!=Page.ShrineReward || quests.Shrine!=ShrineStep.Complete || quests.TotalXp!=2450 ||
                quests.Potions!=26 || quests.AdvanceShrine(fight) || descent>0)
            {Debug.LogError("GYH shrine payout");Application.Quit(60);yield break;}
            Confirm();
            motor.Position=WillowBank.Landing;
            Interact();FinishSailing();
            if(motor.Willow || children[0].activeSelf || lamps[0].activeSelf)
            {Debug.LogError("GYH shrine return");Application.Quit(61);yield break;}
            Debug.Log("GYH shrine: trail, boat, cancel, one lamp reload, children, descent, single payout, ferry passed");
        }
        finally {PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
    }
    ShrinePoint shrineTarget;
    bool sanTalking;
    bool ShrineTalk {get {return page==Page.Shrine || page==Page.ShrineReward;}}
    static bool NeedsLight(ShrinePoint at)
    {
        return at==ShrinePoint.Boat || at==ShrinePoint.West || at==ShrinePoint.East;
    }
    string ShrineSpeaker
    {
        get
        {
            if(shrineTarget==ShrinePoint.Darae)return "버들마을    /    다래";
            if(shrineTarget==ShrinePoint.Children)return sanTalking?"산속 사당    /    산이":"산속 사당    /    여울";
            return shrineTarget==ShrinePoint.Boat?"버들마을 뒷산    /    윤소하":"산속 사당    /    윤소하";
        }
    }
    string ShrineGoal()
    {
        if(quests.Shrine==ShrineStep.Complete)return "완료";
        if(!quests.Across)return "선착장에서 버들마을로 건너가기";
        switch(quests.Shrine)
        {
            case ShrineStep.Offer:return "둑길 건너 다래와 대화";
            case ShrineStep.Trail:return fight.LanternLit?"뒷산 돌탑에서 종이배 조사":"등불 켜고 뒷산 발자국 찾기";
            case ShrineStep.Lamps:return (fight.LanternLit?"사당 앞 석등 밝히기   ":"등불 켜고 석등 밝히기   ")+
                (quests.WestLit || quests.EastLit?"1":"0")+" / 2";
            case ShrineStep.Children:return "사당 문 앞에서 아이들과 대화";
            default:return "산길을 내려가 다래와 대화";
        }
    }
    void VisitShrine()
    {
        sanTalking=false;
        shrineTarget=quests.ShrineNear(fight);
        if(shrineTarget==ShrinePoint.None)return;
        if(NeedsLight(shrineTarget) && !fight.LanternLit){ToggleLantern();RefreshHero();return;}
        Open(Page.Shrine);
    }
    void ConfirmShrine()
    {
        var before=quests.ShrineStage;
        if(!sanTalking && shrineTarget==ShrinePoint.Children && quests.ShrineNear(fight)==shrineTarget)
        {
            sanTalking=true;
            Open(Page.Shrine);
            return;
        }
        if(page==Page.ShrineReward || shrineTarget!=quests.ShrineNear(fight) || !quests.AdvanceShrine(fight))
        {Open(Page.Play);return;}
        SaveQuest(before,quests.ShrineStage);
        if(quests.Shrine==ShrineStep.Complete)
        {
            Open(Page.ShrineReward);
            RefreshHero();
            return;
        }
        if(quests.Shrine==ShrineStep.Report)
        {
            descent=Hill.Door.z-Hill.HomeZ;
            motor.Yaw=motor.Facing=Mathf.PI;
        }
        else if(shrineTarget==ShrinePoint.Darae || shrineTarget==ShrinePoint.Boat)
            motor.Yaw=motor.Facing=0;
        else
        {
            V goal=quests.Shrine==ShrineStep.Children?Hill.Door:quests.WestLit?Hill.East:Hill.West;
            V d=goal-motor.Position;
            motor.Yaw=motor.Facing=Mathf.Atan2(d.x,d.z);
        }
        Open(Page.Play);
        RefreshHero();
        Tell(ShrineGoal());
    }
    void ShrineBriefing(StoryCanvas s,out string a,out string b,out string c,out string action)
    {
        action="대화 끝내기";
        if(shrineTarget==ShrinePoint.Boat)
        {
            a="돌탑 위에 작은 종이배가 있어. 안에 글씨가 보이네.";
            b="‘다래 누나, 우리 사당에 숨어 있어요.’";
            c="‘누나가 오면 석등 두 개를 다 켜 주세요.’";
            action="사당으로 가기";
            return;
        }
        if(shrineTarget==ShrinePoint.West || shrineTarget==ShrinePoint.East)
        {
            bool last=quests.WestLit || quests.EastLit;
            a=last?"문 안쪽에서 발소리가 들려.":"석등 안에 아직 심지가 남아 있어.";
            b=last?"누가 문틈으로 이쪽을 보고 있는데…":"아이들이 여기서 불이 켜지길 기다렸나 봐.";
            c=last?"이쪽에도 불을 붙이면 나올 거야.":"내 등불에서 불을 옮겨 보자.";
            action=last?"마지막 석등 밝히기":"석등 밝히기";
            return;
        }
        if(shrineTarget==ShrinePoint.Children)
        {
            if(sanTalking)
            {
                a="돌탑에 둔 종이배, 보셨어요? 제가 접었어요.";
                b="누나가 무서워해서 제가 꼭 손잡아 줬어요.";
                c="이제 다래 누나한테 같이 가도 돼요?";
                action="함께 마을로 내려가기";
                return;
            }
            a="전 여울이에요. 얘는 제 동생 산이고요.";
            b="아까 엄마 목소리가 들려서 문틈으로 봤는데…";
            c="발이 안 보였어요. 무서워서 문을 못 열었어요.";
            action="산이 이야기 듣기";
            return;
        }
        switch(quests.Shrine)
        {
            case ShrineStep.Offer:
                a="여울이랑 남동생 산이가 뒷산으로 뛰어가는 걸 봤어요.";
                b="산이는 길을 표시할 때 종이배를 놓고 가요.";
                c="산길에 있는 돌탑부터 좀 살펴봐 주실래요?";
                action="의뢰 수락";
                break;
            case ShrineStep.Report:
                a="여울아! 산아! 다친 데는 없어?";
                b="둘 다 무사해서 정말 다행이에요.";
                c="산까지 올라가서 애들을 데려와 주셔서 고마워요.";
                action="보상 받기";
                break;
            case ShrineStep.Complete:
                a="애들 엄마 목소리를 들었다고요?";
                b="그분은 작년에 강에서 돌아가셨어요.";
                c="그런데 누가 애들 이름을 알고 불렀을까요?";
                break;
            default:
                a="아이들이 비를 피할 곳은 사당뿐이에요.";
                b="제 뒤로 난 산길을 따라 올라가 보세요.";
                c=ShrineGoal();
                break;
        }
        s.Text(626,469,19,(quests.Shrine==ShrineStep.Complete?"보상 수령 완료    ·    ":"")+"경험치 "+
            FerryQuests.ShrineXp+"    ·    체력 물약 "+FerryQuests.ShrinePotions+"개",jade);
    }
    void ShrineMarkers(StoryCanvas s)
    {
        Card(s,20,"메인",FerryQuests.ShrineTitle,quests.ShrineStage,ShrineGoal(),amber);
        var step=quests.Shrine;
        var at=quests.ShrineNear(fight);
        if(step==ShrineStep.Offer || step==ShrineStep.Report || at==ShrinePoint.Darae)
            ResidentMark(s,FerryQuests.Survivor,"다래",step==ShrineStep.Offer?"!":step==ShrineStep.Report?"?":"");
        if(step==ShrineStep.Trail)Mark(s,Hill.Boat,1.42f,fight.Reveals(Hill.Boat)?"종이배":"돌탑",jade);
        if(step==ShrineStep.Lamps)
        {
            if(!quests.WestLit)Mark(s,Hill.West,2.56f,"서쪽 석등",jade);
            if(!quests.EastLit)Mark(s,Hill.East,2.56f,"동쪽 석등",reedGold);
        }
        if(step==ShrineStep.Children)Mark(s,Hill.Door,2.03f,"여울과 산이",amber);
        if(at==ShrinePoint.None)return;
        string verb=at==ShrinePoint.Darae?"다래와 대화":at==ShrinePoint.Children?"아이들과 대화":
            !fight.LanternLit?"등불 켜기":at==ShrinePoint.Boat?"종이배 살펴보기":"석등 밝히기";
        Button(s,interact,(Application.isMobilePlatform?"":"F    ")+verb,amber);
    }
}
