using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    GameObject bell;
    Mesh bellMesh;
    Material bellBrass;
    AudioClip bellChime;
    AudioSource bellSource;
    float nextChime;

    bool GuestDialogue
    {
        get {return page==Page.Bell || (WithSoul && speakerId==FerryQuests.GuestSoul &&
            (quests.SeekingVoice || page==Page.Farewell));}
    }
    void SetupBell()
    {
        bellMesh=MakeMesh("Lost brass bell",new GuestBell(),false);
        bell=transform.Find("Lost brass bell").gameObject;
        bell.transform.position=World(FerryQuests.Bell);
        bellBrass=new Material(Resources.Load<Shader>("BrassBell"));
        bell.GetComponent<MeshRenderer>().sharedMaterial=bellBrass;
        bell.layer=2;
        bell.SetActive(false);
        bellSource=bell.AddComponent<AudioSource>();
        bellSource.playOnAwake=false;
        bellSource.spatialBlend=.72f;
        bellSource.minDistance=3;
        bellSource.maxDistance=14;
    }
    void RingBell(AudioSource source=null)
    {
        if(feedback.Muted)return;
        if(!bellChime)
        {
            const int rate=24000;
            var samples=new float[rate];
            for(int i=0;i<rate;i++)
            {
                float t=i/(float)rate;
                float attack=Mathf.Min(1,t*430)*(1-t);
                samples[i]=attack*(.32f*Mathf.Sin(t*5574)*Mathf.Exp(-3*t)+
                    .12f*Mathf.Sin(t*5602)*Mathf.Exp(-4*t)+.15f*Mathf.Sin(t*13940)*Mathf.Exp(-8*t));
            }
            bellChime=AudioClip.Create("Dani's bell",rate,1,rate,false);
            bellChime.SetData(samples,0);
        }
        (source?source:bellSource).PlayOneShot(bellChime,.69f);
    }
    void SyncBell(bool lit)
    {
        bool show=lit && quests.SeekingBell && fight.Reveals(FerryQuests.Bell) &&
            (page==Page.Play || page==Page.Bell);
        if(bell.activeSelf!=show)bell.SetActive(show);
        if(!show || page!=Page.Play)return;
        float distance=(motor.Position-FerryQuests.Bell).Length;
        if(distance<10 && Time.unscaledTime>=nextChime)
        {
            RingBell();
            nextChime=Time.unscaledTime+1.6f+distance*.21f;
        }
    }
    string GuestGoal()
    {
        if(quests.SeekingBell)return fight.LanternLit?"솔재 고개에서 놋방울 찾기":"솔재 고개에서 등불 켜기";
        if(quests.SeekingVoice)return fight.LanternLit?"나루 입구의 혼령과 대화":"나루 입구에서 등불 켜기";
        if(quests.Guest==QuestStage.Ready)return "연이에게 놋방울 돌려주기";
        return quests.Guest==QuestStage.Complete?"완료":"솔재마을 연이와 대화";
    }
    void GuestMarkers(StoryCanvas s)
    {
        if(quests.SeekingBell)
        {
            if(bell.activeSelf)Mark(s,FerryQuests.Bell,1.05f,"놋방울",amber);
            else Mark(s,FerryQuests.Bell,1.3f,"솔재 고개",amber);
        }
        if(quests.SeekingVoice)
        {
            const int id=FerryQuests.GuestSoul;
            if(apparitions[id].activeSelf)Mark(s,souls[id],2.18f,"나루의 혼령  !",jade);
            else Mark(s,new V(0,0,-10),1.45f,"나루 입구",amber);
        }
    }
    void RespondToYeoni()
    {
        var before=quests.Guest;
        if(page==Page.Delivery && (quests.Guest==QuestStage.Available || quests.Guest==QuestStage.Ready)
            && quests.AdvanceGuest(fight))
        {
            SaveQuest(before,quests.Guest);
            if(quests.Guest==QuestStage.Complete)
            {
                Open(Page.GuestReward);
                RefreshHero();
                return;
            }
            Tell("주막 쪽으로 고개를 넘어 등불을 켜 보세요.");
        }
        Open(Page.Play);
    }
    void GuestBriefing(StoryCanvas s,out string a,out string b,out string c,out string action)
    {
        switch(quests.Guest)
        {
            case QuestStage.Available:
                a="나루에서 건진 놋방울을 고갯길에서 잃어버렸어요.";
                b="주막으로 가는 길인데, 밤마다 방울 소리가 나요.";
                c="등불을 켜고 제 방울 좀 찾아 주실래요?";
                action="의뢰 수락";
                break;
            case QuestStage.Accepted:
                a="솔재 고개를 넘어 주막 쪽으로 가 보세요.";
                b="빨간 끈이 달린 작은 놋방울이에요.";
                c="등불을 켜면 소리가 들릴 거예요.";
                action="찾아볼게요";
                break;
            case QuestStage.Investigated:
                a="방울에 단이라고 적혀 있다고요?";
                b="나루에서 건진 거니까 주인이 근처에 있을 거예요.";
                c="나루 입구에서 등불을 켜 보실래요?";
                action="나루에 가 볼게요";
                break;
            case QuestStage.Ready:
                a="단이도 그 배에 타고 있었군요.";
                b="명부에 이름이 여섯뿐이라 제사상도 여섯 자리였어요.";
                c="방울을 주시면 단이 자리도 마련할게요.";
                action="방울 돌려주고 보상 받기";
                break;
            default:
                a="이제 단이 이름도 명부에 적었어요.";
                b="다음 제사 때는 밥을 일곱 그릇 올릴 거예요.";
                c="이름을 찾아 주셔서 고마워요.";
                action=page==Page.GuestReward?"다음 의뢰 듣기":"대화 끝내기";
                break;
        }
        bool done=quests.Guest==QuestStage.Complete;
        string pay="경험치 "+FerryQuests.GuestXp+"    ·    체력 물약 "+FerryQuests.GuestPotions+"개";
        s.Text(628,469,20,done && page!=Page.GuestReward?"보상 수령 완료":(done?"의뢰 완료    ·    ":"")+pay,jade);
    }
    void ConfirmGuestClue()
    {
        if(page==Page.Farewell || !quests.AdvanceGuest(fight)){Open(Page.Play);return;}
        SaveBook();
        if(page==Page.Bell)
        {
            Open(Page.Play);
            Tell("나루 입구에서 등불을 켜고 목소리의 주인을 찾으세요.");
        }
        else Open(Page.Farewell);
    }
    System.Collections.IEnumerator CheckGuestScene(WaitForEndOfFrame end)
    {
        // Start from the hunt test's real payout. Old saves have no Guest member.
        var old=JsonUtility.FromJson<FerryQuests>("{\"Main\":4,\"Delivery\":4,\"Hunt\":4}");
        if(!old.GuestUnlocked || old.Guest!=QuestStage.Available)
        {Debug.LogError("GYH old guest save failed");Application.Quit(36);yield break;}
        Confirm();
        yield return end;
        CaptureScene("guest-offer");
        portrait=true;
        var rig=sisterBody.transform;
        cam.transform.position=rig.TransformPoint(new Vector3(.082f,1.17f,1.21f));
        cam.transform.LookAt(rig.TransformPoint(new Vector3(0,1.04f,.29f)));
        cam.fieldOfView=19;
        CaptureScene("yeoni-hands");
        portrait=false;
        Follow();
        Confirm();
        fight.LightLantern(false);
        motor.Position=FerryQuests.Bell+new V(1.42f,0,-1.29f);
        motor.Yaw=motor.Facing=0;
        RefreshHero();
        noticeTime=0;
        Interact();
        if(page!=Page.Play || bell.activeSelf || !quests.SeekingBell)
        {Debug.LogError("GYH dark bell visible");Application.Quit(37);yield break;}
        ToggleLantern();
        RefreshHero();
        yield return end;
        CaptureScene("guest-path");
        Interact();
        yield return end;
        CaptureScene("guest-bell");
        if(page!=Page.Bell || !bell.activeSelf)
        {Debug.LogError("GYH bell missing");Application.Quit(38);yield break;}
        Open(Page.Play);
        Interact();
        Confirm();
        string key=BookKey+".guest."+System.Guid.NewGuid().ToString("N");
        try
        {
            StoreBook(key,quests);
            quests=LoadBook(key);
            Scene(true);
            motor.Position=souls[FerryQuests.GuestSoul]+new V(-1.36f,0,-1.42f);
            motor.Yaw=motor.Facing=.6f;
            RefreshHero();
            yield return end;
            CaptureScene("guest-pier");
            Interact();
            pageTime=.8f;
            yield return end;
            CaptureScene("guest-voice");
            if(!GuestDialogue || !quests.SeekingVoice || bell.activeSelf)
            {Debug.LogError("GYH voice missing");Application.Quit(39);yield break;}
            Confirm();
            pageTime=.56f;
            yield return end;
            CaptureScene("guest-goodbye");
            Confirm();
            StoreBook(key,quests);
            quests=LoadBook(key);
            ReturnToYeoni();
            Interact();
            yield return end;
            CaptureScene("guest-return");
            Confirm();
            yield return end;
            CaptureScene("guest-reward");
            StoreBook(key,quests);
            quests=LoadBook(key);
            if(page!=Page.GuestReward || quests.Guest!=QuestStage.Complete ||
                quests.TotalXp!=1210 || quests.Potions!=15 || quests.AdvanceGuest(fight))
            {Debug.LogError("GYH guest payout failed");Application.Quit(40);yield break;}
            Debug.Log("GYH guest: legacy save, clue, cancel, voice, reload and unique 1210 XP / 15 potion balance passed");
        }
        finally {PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
    }
    void GuestClue(out string name,out string a,out string b,out string c,out string choice,out string hint)
    {
        if(page==Page.Bell)
        {
            name="솔재 고개";
            a="빨간 끈이 달린 놋방울이다. 옆에 이름이 새겨져 있다.";
            b="‘단이’… 방울을 흔드니 낯익은 목소리가 들린다.";
            c="“저도… 그날 그 배에 탔어요.”";
            choice="놋방울 챙기기";
            hint="나루 입구에서 등불을 켜 보세요.";
        }
        else if(page==Page.Soul)
        {
            name="나루의 혼령";
            a="그거 제 방울이에요. 제 이름은 단이예요.";
            b="뱃삯이 모자라서 돌아서는데 사공 아저씨가 불렀어요.";
            c="“얘야, 네 몫까지 매듭을 묶었으니 어서 타렴.”";
            choice="그럼 일곱 번째 손님이…";
            hint="빈 배에서 들렸던 바로 그 목소리다.";
        }
        else
        {
            name="단이";
            a="네. 제가 마지막으로 탔어요.";
            b="다들 제가 그날 집에 돌아간 줄 알아요.";
            c="연이한테 제 이름도 꼭 전해 주세요.";
            choice="꼭 전할게요";
            hint="솔재마을 연이에게 놋방울을 돌려주세요.";
        }
    }
}
