using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    static readonly V[] souls=FerryQuests.Souls;
    static readonly float[] soulYaw={166,194,0,7};
    static readonly string[] soulNames={"월선","나루의 혼령","고갯길의 혼령","숲의 혼령"};
    // None of the three roadside spirits are within 28m of each other.
    // Share their rig, even if a second spirit can be seen from the inn.
    readonly InnkeeperBody[] spiritBodies=new InnkeeperBody[2];
    readonly GuideHead[] spiritHeads=new GuideHead[2];
    readonly GameObject[] spiritRoots=new GameObject[2];
    int speakerId;
    GameObject shoes;
    Mesh shoeMesh;
    bool WithSoul {get {return page==Page.Soul || page==Page.Farewell;}}
    void SetupSpirits()
    {
        SetupBell();
        shoeMesh=MakeMesh("Flower shoes",new FlowerShoes(),false);
        shoes=transform.Find("Flower shoes").gameObject;
        shoes.transform.position=World(FerryQuests.Shoes);
        shoes.GetComponent<MeshRenderer>().sharedMaterial=soulInk;
        shoes.layer=2;
        for(int j=0;j<2;j++)
        {
            var root=spiritRoots[j]=new GameObject("강가의 혼령");
            root.transform.SetParent(transform,false);
            spiritBodies[j]=InnkeeperBody.Create(root.transform,Vector3.zero);
            spiritHeads[j]=GuideHead.CreateHost(root.transform);
            foreach(var r in root.GetComponentsInChildren<Renderer>())r.gameObject.layer=2;
            root.SetActive(false);
        }
    }
    void AnimateSpirits(float t,float dt)
    {
        soulInk.SetFloat("_Clock",t);
        if(WillowActors(t,dt))return;
        int other=-1;
        for(int i=1;i<souls.Length;i++)if(apparitions[i].activeSelf)other=i;
        for(int j=0;j<2;j++)
        {
            int i=j==0?0:other;
            var root=spiritRoots[j];
            bool active=i>=0 && apparitions[i].activeSelf;
            bool arrived=active && !root.activeSelf;
            if(active!=root.activeSelf)root.SetActive(active);
            if(!active)continue;
            bool talk=WithSoul && speakerId==i;
            float time=t+i*3.7f;
            float dist=(motor.Position-souls[i]).Length;
            float fade=Mathf.SmoothStep(.001f,1,(14-dist)/2.5f);
            bool bye=page==Page.Farewell;
            float rise=bye?Mathf.SmoothStep(0,1,(pageTime-1.2f)/1.6f):0;
            fade=Mathf.Max(.001f,fade*(1-rise));
            var body=spiritBodies[j];
            var face=spiritHeads[j];
            Vector3 pos=World(souls[i])+Vector3.up*(.118f+.049f*Mathf.Sin(time*1.72f)+rise*.65f);
            body.transform.SetPositionAndRotation(pos,Quaternion.Euler(0,soulYaw[i],0));
            body.Pose(time,pageTime,talk,talk && (i==0?quests.Flower==QuestStage.Ready:GuestDialogue),bye,dt,dist<8);
            if(arrived)face.transform.rotation=body.transform.rotation;
            face.PoseHost(time,motor.Position,talk,bye,body,dt);
            body.Spirit(time,fade);
            face.Spirit(fade);
        }
    }
    void SoulCamera()
    {
        Quaternion yaw=Quaternion.Euler(0,soulYaw[speakerId],0);
        var center=World(Speaker)+Vector3.up*1.44f;
        cam.transform.position=center+yaw*new Vector3(-.42f,.18f,2.12f);
        cam.transform.LookAt(center+yaw*new Vector3(-.39f,-.014f,-.08f));
        cam.fieldOfView=33;
    }
    int CloseSoul()
    {
        int i=quests.NearbySoul(fight);
        // Keep the hunt accessible where the two interaction ranges overlap.
        if(i==3 && quests.Nearby(motor.Position)==Landmark.Tracks &&
            (motor.Position-FerryQuests.Tracks).Length<(motor.Position-souls[i]).Length)return -1;
        return i;
    }
    bool TrySpirit()
    {
        if(quests.AtBell(fight))
        {
            RingBell();
            Open(Page.Bell);
            return true;
        }
        if(quests.AtShoes(fight) && quests.AdvanceFlower(fight))
        {
            speakerId=0;
            SaveBook();
            Open(Page.Letter);
            return true;
        }
        int i=CloseSoul();
        if(i<0)return false;
        speakerId=i;
        Open(Page.Soul);
        return true;
    }
    void ConfirmSpirit()
    {
        if(GuestDialogue)
        {
            ConfirmGuestClue();
            return;
        }
        var before=quests.Flower;
        if(page!=Page.Soul || speakerId!=0 || !quests.AdvanceFlower(fight))
        {
            Open(Page.Play);
            return;
        }
        SaveQuest(before,quests.Flower);
        if(quests.Flower==QuestStage.Complete)Open(Page.Farewell);
        else
        {
            Open(Page.Play);
            Tell("나루 왼쪽 난간에서 꽃신을 찾아보세요.");
        }
    }
    void SpiritTalk(StoryCanvas s)
    {
        string title="옥이의 꽃신",a,b,c,choice="대화 끝내기";
        string name=page==Page.Letter?"꽃신에 묶인 편지":soulNames[speakerId];
        string reward="경험치 "+FerryQuests.FlowerXp+"    ·    체력 물약 "+FerryQuests.FlowerPotions+"개";
        if(GuestDialogue)
        {
            title=FerryQuests.GuestTitle;
            GuestClue(out name,out a,out b,out c,out choice,out reward);
        }
        else if(page==Page.Letter)
        {
            a="엄마, 저 옥이예요. 그날 사공 아저씨가 절 구해 주셨어요.";
            b="저도 이젠 엄마가 됐어요. 우리 딸이 저랑 꼭 닮았대요.";
            c="엄마가 만들어 준 꽃신, 여기 두고 갈게요.";
            choice="편지 챙기기";
            reward="주막 뒤 강가에서 월선을 만나세요.";
        }
        else if(speakerId!=0)
        {
            title="잠깐만요.";choice="알겠어요";
            a=speakerId==1?(quests.Flower==QuestStage.Complete?"월선이 소식을 듣고 떠났군요.":"여기서 엄마를 찾던 여자가 있었어요."):speakerId==2?"고개를 넘으면 솔재마을이에요.":"저 소리 들리세요? 연이 목소리요.";
            b=speakerId==1?(quests.Flower==QuestStage.Complete?"그렇게 딸을 걱정하더니, 다행이에요.":"주막 뒤 강가에도 한번 가 보세요."):speakerId==2?"파란 깃발 쪽으로 가면 연이가 있어요.":"저도 그 소리를 따라갔다가 길을 잃었어요.";
            c=speakerId==3?"등불을 켜고 어디서 나는지 꼭 확인하세요.":"조심해서 가세요.";
            reward="";
        }
        else if(page==Page.Farewell)
        {
            a="우리 옥이가 살았다고요?";
            b="세상에, 저한테 손녀도 있었네요.";
            c="이제 마음 놓고 갈 수 있겠어요. 고마워요.";
            reward="의뢰 완료    ·    "+reward;
            choice="월선 배웅하기";
        }
        else if(quests.Flower==QuestStage.Ready)
        {
            a="이 꽃신… 제가 옥이한테 만들어 준 거예요.";
            b="여기 편지도 있네요. 전 글을 읽을 줄 몰라서요.";
            c="혹시 읽어 주실 수 있을까요?";
            choice="옥이의 편지를 읽어 준다";
        }
        else if(quests.Flower==QuestStage.Accepted)
        {
            choice="알겠어요";
            a="나루 왼쪽 난간에 작은 꽃신 한 켤레가 있어요.";
            b="빨간 신에 노란 꽃을 수놓았어요.";
            c="등불을 켜고 한번 찾아봐 주세요.";
        }
        else
        {
            a="큰물에 배가 뒤집혀서 딸아이를 놓쳤어요.";
            b="얼마 전 나루에 그 애 꽃신이 보이더라고요.";
            c="혹시 그 꽃신 좀 가져다주실래요?";
            choice="꽃신을 찾아볼게요";
        }
        if(!InspectingItem && page!=Page.Farewell)
        {
            var pt=s.Project(World(Speaker)+Vector3.up*1.63f);
            s.Triangle(pt+new Vector2(83,13),new Vector2(615,221),new Vector2(615,272),jade);
        }
        s.Round(new Rect(580,62,621,552),22,jade);
        s.Round(new Rect(582,64,617,548),20,new Color(.021f,.081f,.109f,1));
        s.Text(625,111,20,(GuestDialogue?"메인 의뢰    /    ":speakerId==0?"숨은 의뢰    /    ":"")+name,jade);
        s.Text(623,165,34,title,paper,false,true);
        s.Text(626,223,20,a,paper);s.Text(626,261,20,b,paper);s.Text(626,299,20,c,amber);
        QuestButton(s,1,choice);
        s.Text(626,463,19,reward,jade);
        if(page==Page.Soul || page==Page.Bell)
            Button(s,leave,(Application.isMobilePlatform?"":"Esc    ")+(page==Page.Bell?"나중에 줍기":"대화 끝내기"),paper);
    }
    System.Collections.IEnumerator CheckFlowerScene(WaitForEndOfFrame end)
    {
        string key=BookKey+".flower."+System.Guid.NewGuid().ToString("N");
        var original=quests;
        quests=new FerryQuests{Main=QuestStage.Accepted,Side=QuestStage.Ready,Potions=3};
        ToggleLantern();
        RefreshHero();
        yield return end;
        CaptureScene("spirit-inn");
        motor.Position=souls[0]+new V(.56f,0,-1.88f);
        RefreshHero();
        Interact();
        pageTime=.76f;
        yield return end;
        CaptureScene("spirit-talk");
        if(page!=Page.Soul || !spiritRoots[0].activeSelf)
        { Debug.LogError("GYH missing spirit"); Application.Quit(30);yield break; }
        Confirm();
        noticeTime=0;
        motor.Position=new V(0,0,-14);
        motor.Yaw=motor.Facing=0;
        RefreshHero();
        yield return end;
        CaptureScene("spirit-tracker");
        motor.Position=FerryQuests.Shoes+new V(0,0,-1.5f);
        RefreshHero();
        Interact();
        yield return end;
        CaptureScene("spirit-letter");
        if(page!=Page.Letter || !shoes.activeSelf)
        { Debug.LogError("GYH missing shoes"); Application.Quit(31);yield break; }
        Confirm();
        try{StoreBook(key,quests);quests=LoadBook(key);}
        finally{PlayerPrefs.DeleteKey(key);PlayerPrefs.Save();}
        motor.Position=souls[0]+new V(.56f,0,-1.88f);
        RefreshHero();
        Interact();
        Confirm();
        pageTime=.5f;
        yield return end;
        CaptureScene("spirit-farewell");
        Confirm();
        fight.Health=42;
        UsePotion();
        yield return end;
        CaptureScene("potion");
        if(quests.Flower!=QuestStage.Complete || quests.TotalXp!=100 || quests.Potions!=4 ||
           fight.Health!=72 || apparitions[0].activeSelf || spiritRoots[0].activeSelf || quests.AdvanceFlower(fight))
        { Debug.LogError("GYH flower reward or healing failed"); Application.Quit(32);yield break; }
        Debug.Log("GYH flower: dialogue, letter, reload, farewell, reward and potion passed");
        quests=original;
        ToggleLantern();
        Scene(true);
        yield return end;
    }
    void SpiritMarkers(StoryCanvas s)
    {
        GuestMarkers(s);
        if(quests.FlowerOpen)
        {
            bool find=quests.Flower==QuestStage.Accepted;
            if(fight.LanternLit)
            {
                if(find)Mark(s,shoes.activeSelf?FerryQuests.Shoes:new V(0,0,-7),.59f,shoes.activeSelf?"꽃신":"나루",amber);
                else if(!apparitions[0].activeSelf)Mark(s,souls[0],2.19f,"월선",jade);
            }
        }
        if(apparitions[0].activeSelf && quests.Flower!=QuestStage.Accepted)
            Mark(s,souls[0],2.16f,quests.Flower==QuestStage.Ready?"월선  ?":quests.FlowerOpen?"월선":"월선  !",jade);
    }
}
