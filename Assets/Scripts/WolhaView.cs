using GYH;
using UnityEngine;
using MoonPart=GYH.WolhaArt.Piece;

public sealed partial class FerryGame
{
    GameObject wolhaRoot;
    Transform moonGate,festival,pastStreet,emptyStreet,moonSwing,moonBookProp,pool,brushJudge,greatBrush;
    readonly Transform[] faceless=new Transform[6],ghostScribes=new Transform[2];
    readonly InnkeeperBody[] neighbors=new InnkeeperBody[3];
    readonly GuideHead[] neighborHeads=new GuideHead[3];
    Transform MoonProp(string title,MoonPart part)
    {
        return WitnessProp(title,new WolhaArt(part),wolhaRoot.transform);
    }
    void BuildMoon()
    {
        wolhaRoot=new GameObject("월하마을");
        wolhaRoot.transform.SetParent(transform,false);
        WitnessProp("월하마을 당산나무와 옛길",new Ferry(wolha:1),wolhaRoot.transform);
        pastStreet=WitnessProp("축제 전날",new Ferry(wolha:2),wolhaRoot.transform);
        festival=WitnessProp("등 축제",new Ferry(wolha:4),wolhaRoot.transform);
        emptyStreet=WitnessProp("무너진 집",new Ferry(wolha:3),wolhaRoot.transform);
        moonSwing=MoonProp("빈 그네",MoonPart.Swing);
        moonSwing.position=World(Wolha.Clues[1])+Vector3.up*3.07f;
        moonBookProp=MoonProp("월하마을 호적대장",MoonPart.Book);
        moonBookProp.position=World(Wolha.Register)+Vector3.up*.04f;
        pool=MoonProp("먹물",MoonPart.Pool);
        faceless[0]=MoonProp("무명귀",MoonPart.Faceless);
        for(int i=1;i<6;i++)faceless[i]=Instantiate(faceless[0],wolhaRoot.transform);
        brushJudge=MoonProp("기록살귀",MoonPart.Judge);
        greatBrush=WitnessProp("빼앗긴 이름의 붓",new WolhaArt(MoonPart.Brush),brushJudge);
        greatBrush.localPosition=new Vector3(.534f,1.25f,.46f);
        for(int i=0;i<2;i++)ghostScribes[i]=Instantiate(brushJudge,wolhaRoot.transform);
        for(int i=0;i<3;i++)
        {
            int type=i==0?1:i==1?5:2;
            var body=neighbors[i]=InnkeeperBody.Villager(pastStreet,type);
            var face=neighborHeads[i]=hostHead.Villager(body.transform,type);
            WitnessProp("월하마을 장식 "+i,new HollowArt(HollowArt.Piece.Hairpiece,type),face.transform);
            Vector3 p=World(Wolha.Clues[i])+new Vector3(i==1?1.86f:i==0?-.91f:-1.47f,0,.39f);
            FaceVale(body.transform,p,p+new Vector3(i==1?1:-1,0,1),i==1?.71f:1);
        }
    }
    void SyncMoon()
    {
        if(quests.WolhaOpen && valeRoot && valeRoot.activeSelf)
        {
            if(!moonGate)
            {
                moonGate=ValeObject("월하마을 서쪽길",new WolhaArt(MoonPart.Gate));
                moonGate.position=World(Wolha.Pass);
            }
            moonGate.gameObject.SetActive(quests.Moon>=WolhaStep.Memories);
        }
        if(!motor.WolhaVillage)
        {
            if(wolhaRoot && wolhaRoot.activeSelf)wolhaRoot.SetActive(false);
            if(MoonTalk && motor.Road)
            {
                string voice=MoonLines[verse].who;
                fatherFace.PoseChild(Time.time,voice=="소하의 아버지",.48f,Quaternion.Euler(1,-8,1));
                seoyulInk.SetFloat("_Speaking",voice=="서율"?1:0);
            }
            return;
        }
        if(!wolhaRoot)BuildMoon();
        if(!wolhaRoot.activeSelf)wolhaRoot.SetActive(true);
        float t=Time.time;
        bool lit=fight.LanternLit;
        festival.gameObject.SetActive(lit && (quests.Moon==WolhaStep.Memories || quests.HasJadeRing));
        pastStreet.gameObject.SetActive(lit);emptyStreet.gameObject.SetActive(!lit);
        moonSwing.localRotation=Quaternion.Euler((lit?16:6)*Mathf.Sin(1.89f*t),0,0);
        moonBookProp.gameObject.SetActive(lit && (quests.Moon==WolhaStep.Book || quests.Moon==WolhaStep.Read));
        if(lit)
        for(int i=0;i<3;i++)
        {
            var model=neighbors[i];
            bool occupied=quests.Moon==WolhaStep.Memories || quests.HasJadeRing;
            if(model.gameObject.activeSelf!=occupied)model.gameObject.SetActive(occupied);
            if(!occupied)continue;
            float delta=smokeTest?.033f:Time.deltaTime;
            bool speaking=MoonTalk && moonScene==WolhaStep.Memories && clue==i && verse==0;
            bool close=(motor.Position-Wolha.Clues[i]).Length<7;
            if(!close && !speaking && Time.frameCount%6!=i && !smokeTest)continue;
            model.Pose(t+i,pageTime,speaking,speaking,false,delta,close);
            neighborHeads[i].PoseHost(t+i,motor.Position,speaking,true,model,delta);
        }
        Vector3 hero=World(motor.Position);
        for(int i=0;i<6;i++)
        {
            bool live=(quests.Moon==WolhaStep.Hunt || fight.Mobs.Length==2) && i<fight.Mobs.Length && fight.Mobs[i].Hp>0;
            var body=faceless[i];
            body.gameObject.SetActive(live);
            if(!live)continue;
            var soul=fight.Mobs[i];
            FaceVale(body,World(soul.Position)+Vector3.up*(.1f+.074f*Mathf.Sin(2*t+i)),hero,1.06f);
            body.Rotate(7-soul.Warning*14+56*soul.Splash-42*soul.Flash,0,4*Mathf.Sin(i+t));
        }
        bool intro=MoonTalk && moonScene==WolhaStep.Book && verse>0;
        bool liveJudge=fight.InkJudge && fight.Alive>0;
        brushJudge.gameObject.SetActive(intro || liveJudge);
        pool.gameObject.SetActive(liveJudge && fight.InkLeft>0);
        if(fight.InkLeft>0)pool.position=World(fight.InkCenter)+Vector3.up*.038f;
        for(int i=0;i<2;i++)
        {
            var shadow=ghostScribes[i];
            shadow.gameObject.SetActive(liveJudge && fight.Veiled);
            if(liveJudge && fight.Veiled)
                FaceVale(shadow,World(Wolha.Court)+new Vector3(i==0?0:fight.Calls==1?3.7f:-3.7f,.13f,-1),hero,1.59f);
        }
        if(!liveJudge && !intro)return;
        var m=liveJudge?fight.Mobs[0]:null;
        Vector3 at=World(liveJudge?m.Position:Wolha.Register)+Vector3.up*(.107f+.063f*Mathf.Sin(2*t));
        float swing=liveJudge?m.Splash/.35f:0;
        float wind=liveJudge && m.Warning>0?1-m.Warning/fight.WindupTime:0;
        FaceVale(brushJudge,at,intro?at+Vector3.forward:wind>0?World(m.Strike):hero,1.59f);
        brushJudge.Rotate(-wind*9+swing*19-(liveJudge?m.Flash*38:0),0,1.5f*Mathf.Sin(t));
        greatBrush.localRotation=Quaternion.Euler(12-42*wind+76*swing,0,-17-14*wind+(fight.Chains?64*swing:0));
    }
    void MoonCamera()
    {
        Vector3 focus,offset;
        float fov=36;
        if(motor.Road)
        {
            bool dad=moonScene==WolhaStep.Offer;
            focus=World(dad?Yucheon.Father:FerryQuests.Scribe)+Vector3.up*1.57f;
            offset=dad?new Vector3(.54f,.26f,1.92f):new Vector3(1.92f,.11f,-1.32f);
        }
        else if(moonScene==WolhaStep.Memories)
        {
            focus=World(Wolha.Clues[clue])+new Vector3(clue==1?.78f:-.6f,clue==1?.86f:.99f,.2f);
            offset=new Vector3(clue==1?2.11f:-2.82f,.94f,3.46f);fov=41;
        }
        else if(moonScene==WolhaStep.Book && verse>0)
        {
            focus=brushJudge.position+Vector3.up*1.88f;offset=new Vector3(1.02f,.12f,5.06f);fov=44;
        }
        else
        {
            bool finale=moonScene==WolhaStep.Read && verse>=3;
            focus=World(Wolha.Register)+Vector3.up*(finale?3.86f:.17f);
            offset=finale?new Vector3(-2.55f,-1.54f,9.87f):new Vector3(.45f,1.95f,1.57f);
            fov=finale?50:39;
        }
        cam.transform.position=focus+offset*(1-.043f*Mathf.SmoothStep(0,1,pageTime/3));
        cam.transform.LookAt(focus);cam.fieldOfView=fov;
    }
}
