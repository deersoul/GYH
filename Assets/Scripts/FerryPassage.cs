using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    Mesh skiffMesh,willowMesh;
    Transform skiff;
    GameObject willowVillage;
    float pulseAge;
    const float SailTime=7.6f,ApproachTime=3.6f;
    static readonly Vector3 beacon=new Vector3(3.76f,2.95f,43.85f);
    static readonly Rect riverSkip=new Rect(1052,630,175,54);
    static readonly Rect stopSignals=new Rect(57,627,170,55);
    static readonly Rect signalButton=new Rect(465,566,350,74);
    bool SignalOpen {get {return page==Page.Signal && pulseAge>.68f && Mathf.Repeat(pageTime,2.1f)<1.52f;}}
    Vector3 GilsangPoint {get {return skiff.position+new Vector3(0,2.06f,-3.1f);}}
    void SetupFerry()
    {
        skiffMesh=MakeMesh("Willow ferry",new Ferry(skiff:true),false);
        skiff=transform.Find("Willow ferry");
    }
    void SyncFerry()
    {
        bool active=UsingPier;
        if(active && !willowVillage)
        {
            willowMesh=MakeMesh("Willow village",new Ferry(willow:true),false);
            willowVillage=transform.Find("Willow village").gameObject;
        }
        if(willowVillage)
        {
            // The original jetty doesn't sample the flooded lane's reflection.
            // Skip the far shore in its mirror pass and while inland.
            bool visible=active && motor.Position.z>-24;
            if(willowVillage.activeSelf!=visible)willowVillage.SetActive(visible);
            int layer=motor.Position.z<21?2:0;
            if(willowVillage.layer!=layer)willowVillage.layer=layer;
        }
        if(page!=Page.Sailing)PositionFerry();
        bool sailing=page==Page.Sailing;
        if(village && active && (RiverTalk || sailing ||
            (quests.Lights==CrossingStep.Meet && fight.LanternLit && !portrait && !inspectKeeper &&
             (motor.Position-FerryQuests.Pier).Length<13 && page==Page.Play)))
        {
            Vector3 spot=skiff.position+new Vector3(0,.34f,-3.1f);
            keeper.Sync(fight,guide.Lantern,spot);
            keeper.transform.rotation=Quaternion.Euler(0,sailing && !quests.Across?0:180,0);
        }
        else if(village && !inspectKeeper && keeper.gameObject.activeSelf)keeper.gameObject.SetActive(false);
    }
    void PositionFerry()
    {
        bool active=UsingPier;
        bool sailing=page==Page.Sailing,approaching=page==Page.Approach;
        float speed=0;
        if(!active)
            skiff.SetPositionAndRotation(new Vector3(3.36f,0,13.1f),Quaternion.Euler(0,-20.63f,0));
        else
        {
            float t=Mathf.Clamp01(pageTime/SailTime);
            float k=quests.Across?1:0;
            if(sailing)
            {
                k=Mathf.SmoothStep(k,1-k,t);
                speed=(quests.Across?-1:1)*Mathf.Sin(t*Mathf.PI);
            }
            else if(approaching)
            {
                float u=Mathf.Clamp01(pageTime/ApproachTime);
                k=.54f*Mathf.SmoothStep(1,0,u);
                speed=-Mathf.Sin(u*Mathf.PI);
            }
            else if(quests.Lights<CrossingStep.Meet)k=.54f;
            float bob=.036f*Mathf.Sin(fight.Time*2.21f);
            skiff.SetPositionAndRotation(new Vector3(FerryQuests.Pier.x,bob,Mathf.Lerp(15.04f,33.95f,k)),
                Quaternion.Euler(0,-90,0));
        }
        var p=skiff.position;
        ink.SetVector("_Skiff",new Vector4(p.x,p.z,speed,0));
        ink.SetFloat("_Beacon",SignalOpen?1:0);
    }
    bool RiverCamera()
    {
        if(page==Page.Signal)
        {
            cam.transform.position=new Vector3(3.71f,2.03f,5.54f);
            cam.transform.LookAt(new Vector3(1.75f,1.16f,13));
            cam.fieldOfView=38;
        }
        else if(page==Page.Approach)
        {
            cam.transform.position=new Vector3(-2.55f,2.38f,6.2f);
            cam.transform.LookAt(skiff.position+Vector3.up*.84f);
            cam.fieldOfView=42;
        }
        else if(RiverTalk)
        {
            cam.transform.position=GilsangPoint+new Vector3(.13f,.29f,-3.74f);
            cam.transform.LookAt(GilsangPoint+new Vector3(.97f,-.1f,0));
            cam.fieldOfView=37;
        }
        else if(page==Page.Sailing)
        {
            float t=Mathf.Clamp01(pageTime/SailTime),dir=quests.Across?-1:1;
            Vector3 center=skiff.position;
            cam.transform.position=center+new Vector3(10.7f-3.15f*t,3.22f+1.81f*t,-dir*(4.75f+3.9f*t));
            cam.transform.LookAt(center+new Vector3(0,.89f,dir*(.9f+2.5f*t)));
            cam.fieldOfView=43;
        }
        else return false;
        return true;
    }
    void BeginSailing()
    {
        if(!quests.CanSail || !quests.ByFerry(fight))return;
        Open(Page.Sailing);
        PoseVoyage(0);
    }
    void PoseVoyage(float dt)
    {
        // Maintain the last safe berth for saving and the landing check. Only the rendered
        // pose follows the moving deck. The field collision solver never runs on water.
        fight.Time+=dt;
        motor.Time+=dt;
        motor.Speed=0;
        motor.Facing=quests.Across?Mathf.PI:0;
        V berth=motor.Position;
        PositionFerry();
        var p=skiff.position;
        motor.Position=new V(p.x+.37f,p.y+.124f,p.z+1.94f);
        RefreshHero();
        motor.Position=berth;
    }
    void FinishSailing()
    {
        if(!quests.Land(fight)){Open(Page.Play);RefreshHero();return;}
        SaveBook();
        motor.Zoom=5.52f;
        motor.Pitch=.29f;
        Open(Page.Play);
        RefreshHero();
        Tell(quests.Across?"버들마을에 도착했어요.":"나루터로 돌아왔어요.");
    }
    void SignalReply()
    {
        if(!SignalOpen || !quests.Reply(fight))return;
        pulseAge=0;
        pageTime=1.52f;
        SaveBook();
        if(!feedback.Muted)typing.PlayOneShot(keyTap,.75f);
    }
    bool RiverInput(bool confirm,bool escape)
    {
        if(page!=Page.Signal && page!=Page.Sailing && page!=Page.Approach)return false;
        float dt=Mathf.Min(.1f,Time.unscaledDeltaTime);
        if(page==Page.Sailing)
        {
            if(pageTime>=SailTime || (pageTime>.45f && (confirm || escape || Pressed(riverSkip))))FinishSailing();
            else PoseVoyage(dt);
            return true;
        }
        if(page==Page.Signal)
        {
            pulseAge+=dt;
            if(quests.Lights==CrossingStep.Defend)
            {
                if(pulseAge>.64f){StartAmbush();return true;}
            }
            else if(escape || Pressed(stopSignals)){Open(Page.Play);return true;}
            else if(confirm || Input.GetKeyDown(KeyCode.L) || Pressed(signalButton))SignalReply();
        }
        else if(pageTime>=ApproachTime || escape || confirm || Pressed(riverSkip))
        {
            Open(Page.Gilsang);
            return true;
        }
        fight.Explore(dt,0,0,false,false);
        RefreshHero();
        return true;
    }
    static void Glow(StoryCanvas s,Vector2 center,float radius,Color c)
    {
        for(int i=6;i>0;i--)
        {
            float r=radius*i/6;
            c.a=i==1?.98f:.41f/i;
            s.Round(new Rect(center.x-r,center.y-r,2*r,2*r),r,c);
        }
    }
    bool DrawRiver(StoryCanvas s)
    {
        if(page==Page.Signal)
        {
            if(SignalOpen)Glow(s,s.Project(beacon),38+6*Mathf.Sin(pageTime*5),jade);
            if(pulseAge<.64f)Glow(s,s.Project(World(guide.Lantern)),89*Mathf.Sin(pulseAge*4.9f),amber);
            s.Round(new Rect(391,35,498,96),18,inkBlue);
            s.Text(640,65,25,FerryQuests.LightsTitle,amber,true,true);
            s.Text(640,102,18,"건너편에 푸른 불빛이 보일 때마다 답하세요.",paper,true);
            for(int i=0;i<3;i++)
            {
                var tint=i<quests.Replies?Color.white:muted;
                var r=new Rect(542+69*i,488,58,58);
                s.Round(r,29,inkBlue);
                s.Image(i<quests.Replies?blueLamp:warmLamp,r,tint,tint);
            }
            Button(s,signalButton,quests.Replies==3?"신호가 닿았어요!":SignalOpen?
                (Application.isMobilePlatform?"":"L    ")+"등불로 신호 보내기":"다음 불빛을 기다리세요",SignalOpen?jade:amber);
            if(quests.Replies<3)Button(s,stopSignals,"그만두기",paper);
            return true;
        }
        if(page==Page.Approach || page==Page.Sailing)
        {
            string title=page==Page.Approach?"나룻배가 다가온다":quests.Across?"나루터로 돌아가는 길":"버들마을로 가는 길";
            s.Round(new Rect(469,42,342,58),23,inkBlue);
            s.Text(640,71,24,title,amber,true,true);
            Button(s,riverSkip,"건너뛰기",paper);
            if(page==Page.Sailing)
            {
                float alpha=Mathf.Clamp01(1-Mathf.Min(pageTime,SailTime-pageTime)/.47f);
                if(alpha>0)s.Box(new Rect(-1500,-900,4280,2520),new Color(.01f,.025f,.044f,alpha));
            }
            return true;
        }
        if(!motor.Willow || page!=Page.Play)return false;
        if(fight.Nets || fight.Surge || fight.EchoFight){DrawLantern(s);DrawPotion(s);return true;}
        FloodMarkers(s);
        if(fight.Roaming && EnemyBanner(s,null)){DrawLantern(s);DrawPotion(s);return true;}
        s.Round(new Rect(514,26,252,49),18,inkBlue);
        s.Text(640,50,25,OldPier.OnDeck(motor.Position)?"옛 나루터":OldPier.BeyondBank(motor.Position)?"숨은 물길":motor.Position.z>71+Hill.RoadLength?"산속 사당":motor.Position.z>59.5f+Hill.RoadLength?"버들마을 뒷산":motor.Position.z>=90?"버들 윗마을":motor.Position.z>59?"버들 둑길":"버들마을",amber,true,true);
        if(quests.ByFerry(fight))Button(s,interact,(Application.isMobilePlatform?"":"F    ")+PierVerb,amber);
        else if(!OldPier.BeyondBank(motor.Position) && motor.Position.z<59.5f+Hill.RoadLength && (!quests.PaperOpen || quests.Paper!=PaperStep.Launch))Mark(s,WillowBank.Landing,1.88f,"나루터 배편",amber);
        DrawLantern(s);
        DrawPotion(s);
        if(noticeTime>0)
        {
            s.Round(new Rect(420,465,440,48),18,inkBlue);
            s.Text(640,488,19,notice,jade,true);
        }
        return true;
    }
}
