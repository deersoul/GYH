using UnityEngine;
using GYH;
using Piece=GYH.SendArt.Piece;

public sealed partial class FerryGame
{
    readonly Mesh[] sendMeshes=new Mesh[(int)Piece.Seal+1];
    readonly Transform[] relics=new Transform[3];
    Transform ruin,wetPrints,basin,riverLord,fog,seal,departBoat,lastPaper;
    GameObject mother;
    InnkeeperBody motherBody;
    GuideHead motherFace;
    static readonly Vector3 familyOrigin=new Vector3(-6.08f,0,23.6f);
    Transform SendPart(Piece piece)
    {
        string name="Send "+piece;
        sendMeshes[(int)piece]=MakeMesh(name,new SendArt(piece),false);
        var part=transform.Find(name);
        part.gameObject.layer=2;
        return part;
    }
    void ReleaseSend(){foreach(var mesh in sendMeshes)Destroy(mesh);}
    void SetupSend()
    {
        ruin=SendPart(Piece.Ruin);
        wetPrints=SendPart(Piece.Trail);
        for(int i=0;i<3;i++)
        {
            relics[i]=SendPart(Piece.Top+i);
            relics[i].position=World(i==0?FerryQuests.Spindle:i==1?FerryQuests.Slipper:FerryQuests.Jacket)+Vector3.up*.118f;
            relics[i].localScale=Vector3.one*1.32f;
        }
        basin=SendPart(Piece.Basin);
        basin.position=World(Encounter.Basin);
        riverLord=SendPart(Piece.Lord);
        fog=SendPart(Piece.Veil);
        seal=SendPart(Piece.Seal);
        departBoat=Instantiate(skiff,transform);
        departBoat.localScale=Vector3.one*.609f;
        lastPaper=Instantiate(folded.transform,transform);
        mother=new GameObject("산이와 여울이의 엄마");
        mother.transform.SetParent(transform,false);
        motherBody=InnkeeperBody.Create(mother.transform,Vector3.zero,true);
        motherFace=GuideHead.CreateHost(mother.transform);
        foreach(var r in mother.GetComponentsInChildren<Renderer>())r.gameObject.layer=2;
        mother.SetActive(false);
    }
    float Departure {get{return Departing?Mathf.SmoothStep(0,1,(LastLine?1-pageTime/3.72f:(pageTime-.74f)/3.06f)):0;}}
    void SyncSend()
    {
        bool active=quests.SendOpen && motor.Willow && (village || fight.Surge) && page!=Page.Sailing && !portrait && !inspectKeeper;
        if(!ruin){if(!active)return;SetupSend();}
        SendStep q=quests.Send;
        float t=Time.time;
        bool lit=active && fight.LanternLit && !fight.Surge;
        bool battle=active && fight.Surge;
        DisplayHill(ruin.gameObject,active && !battle);
        DisplayHill(wetPrints.gameObject,lit && q==SendStep.Top);
        for(int i=0;i<3;i++)DisplayHill(relics[i].gameObject,lit && (q==SendStep.Battle?2:(int)q-1)==i);
        DisplayHill(basin.gameObject,battle);
        DisplayHill(riverLord.gameObject,battle && (!fight.Mist || fight.LanternLit));
        DisplayHill(fog.gameObject,battle);
        if(battle)
        {
            var m=fight.Mobs[0];
            float warn=m.Warning>0?1-m.Warning/Encounter.SurgeDelay:0;
            Vector3 center=World(m.Position);
            riverLord.position=center+Vector3.up*(.075f*Mathf.Sin(t*2.2f)+.24f*warn-.21f*m.Flash);
            V d=(m.Warning>0?m.Strike:motor.Position)-m.Position;
            riverLord.rotation=Quaternion.Euler(-8*warn,Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg,2.4f*Mathf.Sin(t*1.54f));
            fog.position=center;
            fog.rotation=Quaternion.Euler(0,t*87,0);
            fog.localScale=Vector3.one*(fight.Mist?1.39f:.7f+warn*.45f);
        }
        bool dock=lit && q>=SendStep.Dock && OldPier.OnDeck(motor.Position);
        bool reveal=SendTalk && sceneStep==SendStep.Seal;
        DisplayHill(departBoat.gameObject,dock);
        DisplayHill(seal.gameObject,dock && q==SendStep.Seal);
        DisplayHill(lastPaper.gameObject,dock && AtFamily && !(Departing && LastLine) && Departure<.98f);
        lastPaper.localScale=Vector3.one*(.36f*Mathf.Clamp01((.98f-Departure)/.2f));
        DisplayHill(mother,lit && ((q==SendStep.Mother && fight.Reveals(FerryQuests.BankGhost)) ||
            (AtFamily && !(Departing && LastLine))));
        if(!dock)return;
        departBoat.position=familyOrigin+new Vector3(-.66f-3.35f*Departure*Departure,.12f+.026f*Mathf.Sin(t*2),-3.32f-7.04f*Departure);
        departBoat.rotation=Quaternion.Euler(0,0,1.34f*Mathf.Sin(t));
        seal.position=departBoat.position+new Vector3(.83f,reveal?1.14f:.48f,.14f);
        seal.rotation=Quaternion.Euler(reveal?0:-18,0,0);
        float handoff=Departing?1:SendTalk && line==16?Mathf.SmoothStep(0,1,pageTime/.94f):0;
        lastPaper.position=Vector3.Lerp(familyOrigin+new Vector3(.25f,.701f,.388f),MotherPoint+new Vector3(.09f,1,.28f),handoff);
        lastPaper.rotation=Quaternion.Euler(0,15,4*Mathf.Sin(t));
    }
    Vector3 MotherPoint
    {
        get
        {
            if(quests.Send==SendStep.Mother)return World(FerryQuests.BankGhost);
            Vector3 from=familyOrigin+new Vector3(0,0,-.88f);
            return Departing?Vector3.Lerp(from,departBoat.position+Vector3.right*.88f,Mathf.SmoothStep(0,1,pageTime/.94f)):from;
        }
    }
    void AnimateMother(float t,float dt)
    {
        if(!mother || !mother.activeSelf)return;
        bool talk=SendTalk && Lines[line].who==MotherName;
        var p=MotherPoint;
        float fade=Mathf.Max(.002f,1-Mathf.SmoothStep(0,1,(Departure-.78f)/.2f));
        motherBody.transform.SetPositionAndRotation(p+Vector3.up*(.116f+.022f*Mathf.Sin(t*2)),
            Quaternion.Euler(0,AtFamily?9:0,0));
        motherBody.Pose(t,pageTime,talk,talk,Departing,dt,true);
        motherFace.PoseHost(t,AtFamily?FerryQuests.FarewellSpot:motor.Position,talk,AtFamily && (!SendTalk || line<3),motherBody,dt);
        motherBody.Spirit(t,fade);
        motherFace.Spirit(fade);
    }
    void SendCamera()
    {
        Vector3 pos,focus;
        cam.fieldOfView=36;
        if(sceneStep==SendStep.Dock)
        {
            focus=familyOrigin+new Vector3(0,1.31f,-.77f);
            pos=focus+new Vector3(.99f,.27f,3.03f);
            if(Departing)
            {
                // Track the boat from just inside the arch, clear of the willow and the posts.
                pos=familyOrigin+new Vector3(0,1.92f,1.64f-Departure*4.85f);
                focus=departBoat.position+new Vector3(.66f,.21f,0);
                cam.fieldOfView=42;
            }
            else if(Lines[line].who!=MotherName)
            {
                pos=familyOrigin+new Vector3(.25f,1.13f,-.56f);
                focus=familyOrigin+new Vector3(.035f,.96f,.62f);
                cam.fieldOfView=47;
            }
        }
        else if(sceneStep==SendStep.Seal)
        {
            focus=seal.position-Vector3.up*.36f;
            pos=focus+Vector3.forward*3.26f;
        }
        else if(sceneStep==SendStep.Mother)
        {
            focus=MotherPoint+Vector3.up*1.52f;
            pos=focus+new Vector3(-.52f,.12f,3.27f);
        }
        else if(sceneStep>=SendStep.Top && sceneStep<=SendStep.Battle)
        {
            focus=relics[Mathf.Min(2,(int)sceneStep-1)].position+Vector3.up*.042f;
            pos=focus+new Vector3(.58f,1.08f,1.29f);
        }
        else if(sceneStep==SendStep.Complete)
        {
            focus=familyOrigin+new Vector3(0,1.35f,-1);
            pos=familyOrigin+new Vector3(0,1.7f,4.1f);
        }
        else
        {
            focus=World(OldPier.San)+new Vector3(sceneStep==SendStep.Offer?0:-.83f,1.12f,0);
            pos=focus+new Vector3(.06f,.1f,sceneStep==SendStep.Offer?-2.82f:-4.09f);
        }
        cam.transform.position=pos;
        cam.transform.LookAt(focus);
    }
}
