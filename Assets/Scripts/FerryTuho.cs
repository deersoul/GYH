using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    readonly System.Random coinDice=new System.Random();
    System.Random windDice=new System.Random();
    Tuho round;
    bool InCourt {get{return page==Page.Court || page==Page.Toss;}}
    bool NearCourt {get{return village && !motor.Willow && ((motor.Position-Tuho.Line).Length<=2.16f || (motor.Position-Tuho.Center).Length<=2.23f);}}
    static int Today {get{return FerryQuests.KoreaDay(System.DateTime.UtcNow);}}
    static readonly Rect throwButton=new Rect(455,592,370,72),courtExit=new Rect(50,605,182,56),
        courtPlay=new Rect(339,546,290,63),courtQuest=new Rect(651,546,290,63);
    readonly Mesh[] courtMeshes=new Mesh[(int)TuhoArt.Part.Head+1];
    Transform court,fox,foxHead,arrow;
    Transform foxBody;
    readonly Transform[] tails=new Transform[3],ears=new Transform[2];
    int foxFrame=-1;
    bool foxAtCourt;
    Material foxFur;
    Material foxLight;
    Mesh foxLightMesh;
    readonly Vector4[] tailTips=new Vector4[3];

    // A single transparent batch holds the soft contact shadow and tail motes.
    void CreateFoxLight()
    {
        CreateCompanionLight(fox,"Fox motes",.31f,.415f,out foxLightMesh,out foxLight);
    }
    static void CreateCompanionLight(Transform parent,string title,float width,float depth,out Mesh lightMesh,out Material lights)
    {
        const int count=19;
        var vertices=new Vector3[count*4];
        var cards=new Vector3[count*4];
        var indices=new int[count*6];
        for(int i=0;i<count;i++)
        {
            int a=i*4,b=i*6;
            for(int k=0;k<4;k++)
            {
                float x=k==0 || k==3?-1:1,y=k<2?-1:1;
                cards[a+k]=new Vector3(x,y,i);
                if(i==0)vertices[a+k]=new Vector3(x*width,.019f,y*depth);
            }
            indices[b]=a;indices[b+1]=a+1;indices[b+2]=a+2;
            indices[b+3]=a;indices[b+4]=a+2;indices[b+5]=a+3;
        }
        lightMesh=new Mesh{name="Spirit lights",vertices=vertices,triangles=indices};
        lightMesh.SetUVs(0,cards);
        lightMesh.bounds=new Bounds(new Vector3(0,.5f,-.32f),new Vector3(2.6f,2,2.3f));
        lightMesh.UploadMeshData(true);
        lights=new Material(Resources.Load<Shader>("FoxLight"));
        var lightNode=new GameObject(title){layer=2};
        lightNode.transform.SetParent(parent,false);
        lightNode.AddComponent<MeshFilter>().sharedMesh=lightMesh;
        lightNode.AddComponent<MeshRenderer>().sharedMaterial=lights;
    }


    // Shapes keeps a separate vertex per triangle. Accumulate area-weighted
    // normals across matching seams once when the companion is first loaded.
    static Vector3[] FoxNormals(Vector3[] vertices,Vector3[] uv)
    {
        var shared=new System.Collections.Generic.Dictionary<Vector4,Vector3>();
        var keys=new Vector4[vertices.Length];
        var result=new Vector3[vertices.Length];
        for(int i=0;i<vertices.Length;i+=3)
        {
            Vector3 n=Vector3.Cross(vertices[i+1]-vertices[i],vertices[i+2]-vertices[i]);
            for(int j=i;j<i+3;j++)
            {
                Vector3 v=vertices[j]*100000;
                var key=new Vector4(Mathf.Round(v.x),Mathf.Round(v.y),Mathf.Round(v.z),uv[j].z+16*Mathf.Min(0,uv[j].y));
                keys[j]=key;
                shared.TryGetValue(key,out Vector3 sum);
                shared[key]=sum+n;
            }
        }
        for(int i=0;i<vertices.Length;i++)
        {
            Vector3 n=shared[keys[i]];
            result[i]=n.sqrMagnitude<1e-18f?Vector3.up:n/Mathf.Sqrt(n.sqrMagnitude);
        }
        return result;
    }

    Transform CourtPiece(TuhoArt.Part part)
    {
        string label="Tuho "+part;
        courtMeshes[(int)part]=MakeMesh(label,new TuhoArt(part),false,part>=TuhoArt.Part.Fox);
        var node=transform.Find(label);
        node.gameObject.layer=2;
        if(part>=TuhoArt.Part.Fox)node.GetComponent<MeshRenderer>().sharedMaterial=foxFur;
        return node;
    }
    void SyncCourt()
    {
        bool show=village && !motor.Willow && page!=Page.Intro && !portrait && !inspectKeeper &&
            (InCourt || (motor.Position-Tuho.Line).Length<30);
        if(!court && show)
        {
            ink.SetTexture("_TuhoInlay",Resources.Load<Texture2D>("TuhoInlay"));
            court=CourtPiece(TuhoArt.Part.Court);
            court.position=World(Tuho.Center);
            arrow=CourtPiece(TuhoArt.Part.Arrow);
        }
        if(court)
        {
            DisplayHill(court.gameObject,show);
            if(page!=Page.Toss)DisplayHill(arrow.gameObject,false);
        }
        bool companion=!portrait && !inspectKeeper && (page==Page.Court || (quests.HasFox && (page==Page.Play || InCourt)));
        if(!fox && companion)
        {
            foxFur=new Material(Resources.Load<Shader>("Fox"));
            fox=new GameObject("Fox companion").transform;
            fox.SetParent(transform,false);
            foxBody=CourtPiece(TuhoArt.Part.Fox);
            foxBody.SetParent(fox,false);
            foxHead=CourtPiece(TuhoArt.Part.Head);
            foxHead.SetParent(foxBody,false);
            foxHead.localPosition=new Vector3(0,.505f,.198f);
            ears[0]=CourtPiece(TuhoArt.Part.Ear);
            for(int j=0;j<2;j++)
            {
                if(j==1)ears[j]=Instantiate(ears[0]);
                ears[j].SetParent(foxHead,false);
                ears[j].localScale=new Vector3(j==0?-1:1,1,1);
            }
            tails[0]=CourtPiece(TuhoArt.Part.Tail);
            for(int j=0;j<tails.Length;j++)
            {
                if(j!=0)tails[j]=Instantiate(tails[0]);
                tails[j].SetParent(foxBody,false);
                tails[j].localPosition=new Vector3(0,.249f,-.168f);
            }
            Transform legs=CourtPiece(TuhoArt.Part.Paw);
            legs.SetParent(fox,false);
            legs.GetComponent<MeshRenderer>().localBounds=new Bounds(Vector3.up*.19f,new Vector3(1,.9f,1.45f));
            CreateFoxLight();
            CreateFoxCoat();
            fox.gameObject.SetActive(false);
        }
        if(!fox)return;
        bool reset=!fox.gameObject.activeSelf;
        DisplayHill(fox.gameObject,companion);
        if(!companion)return;
        float dt=smokeTest?1f/30:Mathf.Min(.07f,Time.deltaTime);
        // Court input and camera updates may both request a sync during a transition.
        if(!smokeTest && foxFrame==Time.frameCount && !reset && foxAtCourt==InCourt)return;
        foxFrame=Time.frameCount;
        MoveFox(dt,reset || foxAtCourt!=InCourt);
        foxAtCourt=InCourt;
    }
    void CourtCamera()
    {
        cam.transform.position=court.position+new Vector3(0,2.86f,-5.28f);
        cam.transform.LookAt(court.position+Vector3.up*.345f);
        cam.fieldOfView=37;
    }
    void OpenCourt()
    {
        quests.RefreshPatrol(Today);
        noticeTime=0;
        round=null;
        Open(Page.Court);
    }
    void PatrolButton()
    {
        if(!quests.Patrolling)
        {
            if(quests.AcceptPatrol(Today))
            {
                SaveQuest(QuestStage.Available,QuestStage.Accepted);
                Tell("나루 순찰을 수락했어요.");
            }
        }
        else if(quests.ClaimPatrol(Today))
        {
            SaveQuest(QuestStage.Ready,QuestStage.Complete);
            Tell("순찰 완료! 엽전 1개를 받았어요.");
        }
        else Scene(false);
    }
    void StartRound()
    {
        if(quests.Coins<=0){Tell("엽전이 부족해요. 나루 순찰로 모아 보세요.");return;}
        round=new Tuho();
        noticeTime=0;
        Open(Page.Toss);
    }
    void AdvanceRound(float dt,bool toss)
    {
        if(toss && !round.Flying)
        {
            if(round.Done){OpenCourt();return;}
            if(round.Toss(quests,windDice))
            {
                SaveBook();
                feedback.TuhoSound(-1);
            }
        }
        if(!round.Flying){round.Tick(dt,quests);return;}
        Transform shaft=arrow;
        DisplayHill(shaft.gameObject,true);
        bool scored=round.Tick(dt,quests);
        float u=Mathf.Clamp01(round.Age/Tuho.Flight);
        Vector3 point=new Vector3((round.Release+round.Drift*u)*u,Mathf.Lerp(1.24f,Tuho.Rim,u)+4*.92f*u*(1-u),-3.42f*(1-u));
        Vector3 axis=new Vector3(-round.Release-2*round.Drift*u,.30f-3.68f*(1-2*u),-3.42f);
        if(scored)
        {
            if(round.Hit>0)
            {
                point.x=Mathf.Lerp(round.Offset,round.Hit==10?0:Mathf.Sign(round.Offset)*Tuho.Spread,.53f);
                point.y-=.49f;
                axis=new Vector3(-round.Drift*.45f,1,-.13f);
            }
            else
            {
                point.y=.095f;point.z=-.78f;
                axis=new Vector3(-Mathf.Sign(round.Offset)*.79f,0,-1);
            }
            SaveBook();
            feedback.TuhoSound(round.Hit);
            SyncCourt();
        }
        shaft.SetPositionAndRotation(court.position+point,Quaternion.FromToRotation(Vector3.up,axis));
    }
    void CourtInput(bool close,bool action)
    {
        quests.RefreshPatrol(Today);
        if(close || Pressed(courtExit))
        {
            if(round!=null && round.Flying)AdvanceRound(Tuho.Flight,false);
            if(fox)fox.gameObject.SetActive(false);
            Open(Page.Play);
            return;
        }
        if(page==Page.Court)
        {
            if(Pressed(courtQuest) || Input.GetKeyDown(KeyCode.Alpha2))PatrolButton();
            else if(Pressed(courtPlay) || Input.GetKeyDown(KeyCode.Alpha1) || action)StartRound();
        }
        else AdvanceRound(Mathf.Min(.08f,Time.unscaledDeltaTime),action || Pressed(throwButton) || Input.GetKeyDown(KeyCode.Space));
        if(InCourt)SyncCourt();
    }
    void DrawCourt(StoryCanvas s)
    {
        bool phone=Application.isMobilePlatform;
        s.Round(new Rect(315,22,650,102),16,inkBlue);
        s.Text(640,51,20,"주막 투호     ·     엽전 "+quests.Coins+"개     ·     최고 기록 "+quests.TuhoBest+"점",paper,true);
        s.Text(640,93,25,quests.HasFox?"여우 정령 펫과 동행 중":"가운데 붉은 항아리에 넣으면 여우 정령 펫 획득!",amber,true,true);
        Button(s,courtExit,phone?"나가기":"Esc   나가기",paper);
        if(page==Page.Court)
        {
            if(!quests.HasFox)
            {
                s.Text(1096,182,19,"보상 미리보기",Color.black,true,true);
                s.Text(1095,180,19,"보상 미리보기",amber,true,true);
            }
            s.Round(new Rect(323,446,634,178),17,inkBlue);
            s.Text(640,475,21,"엽전 1개로 1발 도전    ·    가운데 10점    ·    양옆 3점",paper,true);
            s.Text(640,514,18,"나루 순찰   ·   물귀나 그물귀 3마리   ·   보상 엽전 1개   ·   오늘 "+quests.PatrolCount+" / 3회",jade,true);
            Button(s,courtPlay,(phone?"":"1    ")+"투호 도전   ·   엽전 1개",amber);
            string daily=quests.PatrolCount>=3?"오늘 3회 완료":!quests.Patrolling?"순찰 의뢰 수락":
                quests.PatrolKills>=3?"순찰 보상 받기":"나루로 출발   "+quests.PatrolKills+" / 3";
            Button(s,courtQuest,(phone?"":"2    ")+daily,jade);
            s.Text(640,660,19,noticeTime>0?notice:"바람에 따라 화살이 매번 조금씩 휘어요.",amber,true);
            return;
        }
        if(round.Done)
        {
            s.Round(new Rect(346,455,588,103),15,inkBlue);
            string result=round.Won?"가운데 적중!  여우 정령 펫 획득":round.Hit==10?"가운데 적중!  10점":
                round.Hit==3?"옆 항아리 적중!  3점":"아쉽게 빗나갔어요";
            s.Text(640,486,26,result,amber,true,true);
            s.Text(640,527,19,round.Won?"10점  ·  이제 여우 정령이 소하를 따라다녀요.":
                round.Hit==10?"이미 여우 정령과 함께하고 있어요.":"다시 도전하려면 엽전 1개가 필요해요.",paper,true);
        }
        else
        {
            s.Round(new Rect(346,455,588,121),15,inkBlue);
            s.Text(640,480,20,round.Flying?"화살이 날아가는 중":"금빛 표식이 붉은 칸에 올 때 던지세요",amber,true);
            s.Text(640,514,18,"바람에 따라 화살이 좌우로 조금씩 휘어요.",paper,true);
            s.Round(new Rect(388,542,504,12),6,new Color(.23f,.29f,.33f));
            for(int i=-1;i<=1;i++)
                s.Box(new Rect(640+(Tuho.Spread*i-Tuho.Radius)*164,539,Tuho.Radius*328,18),i==0?new Color(.83f,.2f,.13f):jade);
            Diamond(s,640+164*(round.Flying?round.Release:round.Aim),548,11,amber);
        }
        Button(s,throwButton,(phone?"":"Space    ")+(round.Done?"투호장으로":round.Flying?"투척 중":"1발 던지기  ·  엽전 1개"),amber);
    }
}
