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
    float riverCalm;
    bool CalmWater {get{return fight.Surge && fight.State==ActionState.Cleared;}}
    float Departure {get{return Departing?Mathf.SmoothStep(0,1,(LastLine?1-pageTime/3.72f:(pageTime-2.04f)/3.14f)):0;}}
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
            float warn=m.Warning>0?1-m.Warning/fight.SurgeDelay:0;
            Vector3 center=World(m.Position);
            t=fight.BasinClock+(CalmWater?riverCalm:0);
            float rise=fight.Storm?1:Mathf.SmoothStep(0,1,(t-.11f)/1.22f);
            if(CalmWater)rise=1-Mathf.SmoothStep(0,1,riverCalm/1.09f);
            float burst=fight.Ambushing?Mathf.Sin(Mathf.PI*m.Splash/.26f):0;
            float h=fight.Mist?-1.68f+.14f*Mathf.Sin(t*7):.075f*Mathf.Sin(t*2.2f)+.24f*warn-.21f*m.Flash+.62f*burst;
            riverLord.position=center+Vector3.up*(h-3.6f*(1-rise));
            V d=(m.Warning>0?m.Strike:motor.Position)-m.Position;
            if(d.Length>.04f)
                riverLord.rotation=Quaternion.Euler(-8*warn-12*burst,Mathf.Atan2(d.x,d.z)*Mathf.Rad2Deg,2.4f*Mathf.Sin(t*1.54f));
            fog.position=center+Vector3.up*(fight.Mist?-2.14f:-.84f);
            fog.rotation=Quaternion.Euler(0,t*87,0);
            fog.localScale=Vector3.one*(fight.Mist?.86f:rise*(.57f+warn*.31f));
        }
        bool dock=lit && q>=SendStep.Dock && OldPier.OnDeck(motor.Position);
        bool reveal=SendTalk && sceneStep==SendStep.Seal;
        DisplayHill(departBoat.gameObject,dock);
        bool returning=Departing && LastLine;
        DisplayHill(seal.gameObject,dock && (q==SendStep.Seal || returning));
        DisplayHill(lastPaper.gameObject,dock && AtFamily && !(Departing && LastLine) && Departure<.98f);
        lastPaper.localScale=Vector3.one*(.36f*Mathf.Clamp01((.98f-Departure)/.2f));
        DisplayHill(mother,lit && ((q==SendStep.Mother && fight.Reveals(FerryQuests.BankGhost)) ||
            (AtFamily && !(Departing && LastLine))));
        if(!dock)return;
        departBoat.position=familyOrigin+new Vector3(-.66f-3.35f*Departure*Departure,.12f+.026f*Mathf.Sin(t*2),-3.32f-7.04f*Departure);
        departBoat.rotation=Quaternion.Euler(0,0,1.34f*Mathf.Sin(t));
        seal.position=departBoat.position+new Vector3(.83f,reveal?1.14f:.47f,reveal?.14f:.56f);
        float flip=TurningPage?Mathf.SmoothStep(0,1,pageTime/.71f):reveal && LastLine?1:0;
        seal.rotation=Quaternion.Euler(reveal?0:-18,180*flip,0);
        float handoff=Departing?1:FamilyShot && line==16?Mathf.SmoothStep(0,1,pageTime/.94f):0;
        lastPaper.position=Vector3.Lerp(ChildOnPier(1)+new Vector3(-.105f,.652f,-.21f),MotherPoint+new Vector3(.045f,1.157f-.45f*Kneel,.36f),handoff);
        lastPaper.rotation=Quaternion.Euler(0,15,4*Mathf.Sin(t));
    }
    Vector3 MotherPoint
    {
        get
        {
            if(quests.Send==SendStep.Mother)return World(FerryQuests.BankGhost);
            Vector3 from=familyOrigin+new Vector3(0,0,-.48f);
            return Departing?departBoat.position+Vector3.right*.88f:from;
        }
    }
    void AnimateMother(float t,float dt)
    {
        if(!mother || !mother.activeSelf)return;
        bool talk=SendTalk && Lines[line].who==MotherName;
        var p=MotherPoint;
        float fade=Mathf.Max(.002f,1-Mathf.SmoothStep(0,1,(Departure-.7f)/.26f));
        int child=line==4 || line==8?0:line==1 || line==10?1:-1;
        float pet=child<0 || !FamilyShot?0:Mathf.SmoothStep(0,1,pageTime*1.9f)*Mathf.SmoothStep(1,0,(pageTime-1.43f)*1.44f);
        Vector3 touch=ChildOnPier(child)+new Vector3(0,child==0?1.229f:1.063f,-.17f+.042f*Mathf.Sin(pageTime*5));
        float turn=FamilyShot && !Departing?(line==0 || line==1 || line==9 || line==10 || line==15?17:line<=8?-12:0):0;
        motherBody.transform.SetPositionAndRotation(p+Vector3.up*(.094f+.013f*Mathf.Sin(t*2)),
            Quaternion.Euler(0,turn,0));
        motherBody.Pose(t,pageTime,talk,talk && !FamilyShot,Departing,dt,true,Kneel,child,touch,pet);
        motherFace.PoseHost(t,AtFamily?FerryQuests.FarewellSpot+new V(turn*.015f,0,.32f):motor.Position,talk,AtFamily && (!SendTalk || line<3),motherBody,dt);
        motherBody.Spirit(t,fade);
        motherFace.Spirit(fade);
    }
    void SendCamera()
    {
        Vector3 pos,focus;
        cam.fieldOfView=36;
        if(sceneStep==SendStep.Dock)
        {
            float push=Mathf.SmoothStep(0,1,pageTime/3);
            cam.nearClipPlane=.064f;
            focus=familyOrigin+new Vector3(0,1.065f,-.21f);
            pos=focus+new Vector3(1.52f-.14f*push,.28f,1.71f);
            cam.fieldOfView=39;
            if(Departing && !LastLine && pageTime<1.7f)
            {
                focus=familyOrigin+new Vector3(0,.916f,.29f);
                pos=familyOrigin+new Vector3(-.2f,1.09f,-1.56f);
                cam.fieldOfView=34;
            }
            else if(Departing)
            {
                // Track the boat from just inside the arch, clear of the willow and the posts.
                pos=familyOrigin+new Vector3(0,1.92f,1.64f-Departure*4.85f);
                focus=departBoat.position+new Vector3(.66f,.46f,0);
                cam.fieldOfView=42;
            }
            else if(line==0 || line==1 || line==4 || line==8 || line==10 || line==15 || line==16)
            {
                float side=line==4 || line==8?-1:1;
                focus=familyOrigin+new Vector3(side*.095f,.94f+(1-Kneel)*.17f,-.074f);
                pos=focus+new Vector3(1.89f-push*.16f,.32f,.16f);
                if(side<0)
                {
                    focus+=Vector3.up*.117f;
                    pos=focus+new Vector3(1.93f-push*.17f,.47f,.83f);
                }
                cam.fieldOfView=43;
            }
            else if(Lines[line].who!=MotherName)
            {
                focus=familyOrigin+new Vector3(.01f,.963f,.31f);
                cam.fieldOfView=51;
                if(line==9)
                {
                    pos=familyOrigin+new Vector3(1.62f,.97f,-.41f);
                    focus=familyOrigin+new Vector3(.22f,.91f,.025f);
                    cam.fieldOfView=37;
                }
                pos=focus+new Vector3(.92f,.21f,-1.04f+push*.09f);
            }
        }
        else if(sceneStep==SendStep.Seal)
        {
            bool reaction=LastLine && pageTime>=3.18f;
            traveler.SetActive(reaction);
            head.gameObject.SetActive(reaction && guide.Sculpted);
            cam.nearClipPlane=.062f;
            if(reaction)
            {
                head.ReunionPose(guide,pageTime,pageTime>3.6f && pageTime<5.6f);
                focus=World(guide.Face)-Vector3.up*.056f;
                float distance=Mathf.SmoothStep(1.13f,.82f,(pageTime-3.18f)/2.09f);
                pos=focus+World(guide.HeadForward)*distance+Vector3.up*.035f;
            }
            else
            {
                focus=seal.position-Vector3.up*.36f;
                pos=focus+Vector3.forward*3.26f;
            }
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
        if(FamilyShot)feedback.PierLight(MotherPoint,departBoat.position,Departure,Departing && !LastLine,Time.time);
    }
}
