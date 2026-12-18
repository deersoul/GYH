using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    readonly System.Random coinDice=new System.Random();
    Tuho round;
    bool InCourt {get{return page==Page.Court || page==Page.Toss;}}
    bool NearCourt {get{return village && !motor.Willow && ((motor.Position-Tuho.Line).Length<=2.16f || (motor.Position-Tuho.Center).Length<=2.23f);}}
    static int Today {get{return FerryQuests.KoreaDay(System.DateTime.UtcNow);}}
    static readonly Rect throwButton=new Rect(455,592,370,72),courtExit=new Rect(50,605,182,56),
        courtPlay=new Rect(255,532,365,63),courtQuest=new Rect(660,532,365,63);
    readonly Mesh[] courtMeshes=new Mesh[5];
    Transform court,fox,tail;
    readonly Transform[] arrows=new Transform[3],paws=new Transform[4];
    float strideFox;
    Material foxFur;

    Transform CourtPiece(TuhoArt.Part part)
    {
        string label="Tuho "+part;
        courtMeshes[(int)part]=MakeMesh(label,new TuhoArt(part),false);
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
            court=CourtPiece(TuhoArt.Part.Court);
            court.position=World(Tuho.Center);
            arrows[0]=CourtPiece(TuhoArt.Part.Arrow);
            for(int j=1;j<3;j++)arrows[j]=Instantiate(arrows[0],transform);
        }
        if(court)
        {
            DisplayHill(court.gameObject,show);
            if(page!=Page.Toss)foreach(var a in arrows)DisplayHill(a.gameObject,false);
        }
        bool companion=quests.HasFox && !portrait && !inspectKeeper && (page==Page.Play || InCourt);
        if(!fox && companion)
        {
            foxFur=new Material(Resources.Load<Shader>("Fox"));
            fox=CourtPiece(TuhoArt.Part.Fox);
            tail=CourtPiece(TuhoArt.Part.Tail);
            tail.SetParent(fox,false);
            tail.localPosition=new Vector3(0,.249f,-.168f);
            paws[0]=CourtPiece(TuhoArt.Part.Paw);
            for(int i=0;i<4;i++)
            {
                if(i!=0)paws[i]=Instantiate(paws[0]);
                paws[i].SetParent(fox,false);
                paws[i].localPosition=new Vector3(i%2==0?-.084f:.084f,.211f,i<2?.133f:-.137f);
            }
            fox.gameObject.SetActive(false);
        }
        if(!fox)return;
        bool reset=!fox.gameObject.activeSelf;
        DisplayHill(fox.gameObject,companion);
        if(!companion)return;
        float t=InCourt?pageTime:fight.Time;
        Vector3 goal=World(motor.Position)+Quaternion.Euler(0,motor.Facing*Mathf.Rad2Deg,0)*new Vector3(1.05f,0,-.48f);
        if(motor.Willow && OldPier.BeyondBank(motor.Position) && !OldPier.OnDeck(motor.Position))
        {
            goal.z=Mathf.Clamp(goal.z,28.84f,44.42f);
            goal.x=OldPier.Center(goal.z)+.42f;
        }
        if(InCourt)goal=court.position+new Vector3(1.67f,0,-.84f);
        Vector3 pos=fox.position;
        pos.y=goal.y;
        float dt=Mathf.Min(.07f,Time.deltaTime);
        Vector3 delta=goal-pos;
        float speed=Mathf.Min(6.8f,delta.magnitude*7);
        if(reset || InCourt || delta.sqrMagnitude>25){pos=goal;speed=0;}
        else pos=Vector3.MoveTowards(pos,goal,dt*speed);
        if(InCourt)fox.rotation=Quaternion.Euler(0,217,0);
        else if(speed>.44f)fox.rotation=Quaternion.Slerp(fox.rotation,Quaternion.LookRotation(delta),dt*12);
        strideFox+=speed*dt*4.12f;
        float run=Mathf.Clamp01(speed*.33f);
        fox.position=pos+Vector3.up*(.036f+.013f*Mathf.Sin(t*3)+run*Mathf.Abs(Mathf.Sin(strideFox))*.082f);
        tail.localRotation=Quaternion.Euler(3+Mathf.Sin(t*3)*9,Mathf.Sin(t*4)*27+16,0);
        for(int i=0;i<4;i++)
            paws[i].localRotation=Quaternion.Euler(run*Mathf.Sin(strideFox)*43*(i==0 || i==3?1:-1),0,0);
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
            if(round.Toss(quests))
            {
                if(round.Throws==1)SaveBook();
                feedback.TuhoSound(-1);
            }
        }
        if(round.Throws==0 || !round.Flying){round.Tick(dt,quests);return;}
        Transform shaft=arrows[round.Throws-1];
        DisplayHill(shaft.gameObject,true);
        bool scored=round.Tick(dt,quests);
        float u=Mathf.Clamp01(round.Age/Tuho.Flight);
        Vector3 point=new Vector3(round.Offset*u,Mathf.Lerp(1.24f,Tuho.Rim,u)+4*.92f*u*(1-u),-3.42f*(1-u));
        Vector3 axis=new Vector3(-round.Offset,.30f-3.68f*(1-2*u),-3.42f);
        if(scored)
        {
            if(round.Hit>0)
            {
                point.x=round.Hit==10?0:Mathf.Sign(round.Offset)*Tuho.Spread;
                point.y-=.49f;
                axis=new Vector3((round.Throws-2)*.19f,1,-.13f);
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
        s.Text(640,53,28,"주막 마당  ·  투호",amber,true,true);
        s.Text(640,94,19,"엽전 "+quests.Coins+"개     ·     최고 "+quests.TuhoBest+"점     ·     "+
            (quests.HasFox?"여우 정령 동행 중":"가운데 적중 시 여우 정령 획득"),paper,true);
        Button(s,courtExit,phone?"나가기":"Esc   나가기",paper);
        if(page==Page.Court)
        {
            s.Round(new Rect(233,418,814,191),17,inkBlue);
            s.Text(640,449,21,"첫 발에 엽전 1개 차감   ·   세 발 도전   ·   가운데 10점   ·   양옆 3점",paper,true);
            s.Text(640,492,18,"일일 의뢰    나루 순찰    /    물귀나 그물귀 3마리 처치    /    보상 엽전 1개    /    오늘 "+quests.PatrolCount+" / 3회",jade,true);
            Button(s,courtPlay,(phone?"":"1    ")+"투호 도전   ·   엽전 1개",amber);
            string daily=quests.PatrolCount>=3?"오늘 3회 완료":!quests.Patrolling?"순찰 의뢰 수락":
                quests.PatrolKills>=3?"순찰 보상 받기":"나루로 출발   "+quests.PatrolKills+" / 3";
            Button(s,courtQuest,(phone?"":"2    ")+daily,jade);
            s.Text(640,647,19,noticeTime>0?notice:"매일 한국 시간 자정에 순찰 횟수가 초기화돼요.",amber,true);
            return;
        }
        s.Round(new Rect(346,455,588,121),15,inkBlue);
        string result=round.Flying?"화살이 날아가는 중":round.Throws==0?"금빛 표식이 붉은 칸에 올 때 던지세요":
            round.Hit==10?"정중앙!  +10점":round.Hit==3?"적중!  +3점":"아쉽게 빗나갔어요";
        if(round.Won && !round.Flying)result="여우 정령이 소하를 따라옵니다!";
        s.Text(640,480,19,result,amber,true);
        s.Text(640,514,18,"남은 화살   "+(3-round.Throws)+" / 3      ·      "+round.Score+"점",paper,true);
        if(!round.Done)
        {
            s.Round(new Rect(388,542,504,12),6,new Color(.23f,.29f,.33f));
            for(int i=-1;i<=1;i++)
                s.Box(new Rect(640+(Tuho.Spread*i-Tuho.Radius)*164,539,Tuho.Radius*328,18),i==0?new Color(.83f,.2f,.13f):jade);
            Diamond(s,640+164*(round.Flying?round.Offset:round.Aim),548,11,amber);
        }
        Button(s,throwButton,(phone?"":"Space    ")+(round.Done?"결과 확인":round.Flying?"투척 중":"화살 던지기"),amber);
    }
}
