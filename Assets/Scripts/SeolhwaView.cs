using UnityEngine;
using GYH;
using DeerPiece=GYH.SeolhwaArt.Piece;

public sealed partial class FerryGame
{
    Transform snowRoot,snowBody,snowHead,snowBell,snowTail;
    readonly Transform[] snowLegs=new Transform[4],snowFeet=new Transform[4],hoofTrail=new Transform[12];
    readonly Mesh[] snowMeshes=new Mesh[(int)DeerPiece.Tail+1];
    Material snowInk,snowLights;
    Texture2D snowNap;
    Mesh snowGlow,snowFleece;
    Material snowGuard;
    readonly Matrix4x4[] snowPose=new Matrix4x4[7];
    readonly Vector4[] antlerLights=new Vector4[3];
    readonly Transform[] cluesSnow=new Transform[3];
    AudioSource snowChime;
    float snowPhase,snowTime,snowPace,snowHeading;
    Vector3 snowVelocity;
    bool followingSnow;
    void ReleaseSeolhwa()
    {
        foreach(var mesh in snowMeshes)Destroy(mesh);
        Destroy(snowInk);Destroy(snowNap);Destroy(snowGlow);Destroy(snowLights);
        Destroy(snowSkin);Destroy(snowGuard);Destroy(snowFleece);
    }
    Transform SnowPiece(DeerPiece part,Transform parent)
    {
        if(!snowInk)
        {
            snowInk=new Material(Resources.Load<Shader>("Seolhwa"));
            snowNap=FoxGrain();
            snowInk.SetTexture("_Grain",snowNap);
        }
        string label="Seolhwa "+part;
        var mesh=snowMeshes[(int)part];
        Transform node;
        if(!mesh)
        {
            snowMeshes[(int)part]=MakeMesh(label,new SeolhwaArt(part),false,true);
            node=transform.Find(label);
        }
        else
        {
            node=new GameObject(label).transform;
            node.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            node.gameObject.AddComponent<MeshRenderer>();
        }
        node.gameObject.layer=2;
        node.SetParent(parent,false);
        node.GetComponent<MeshRenderer>().sharedMaterial=snowInk;
        return node;
    }
    void BuildSeolhwa()
    {
        snowRoot=new GameObject("백록 설화").transform;
        snowRoot.SetParent(transform,false);
        snowBody=new GameObject("Seolhwa body"){layer=2}.transform;
        snowBody.SetParent(snowRoot,false);
        snowTail=SnowPiece(DeerPiece.Tail,snowBody);
        snowTail.localPosition=new Vector3(0,.737f,-.428f);
        snowHead=SnowPiece(DeerPiece.Head,snowBody);
        snowHead.localPosition=SnowAtlas;
        snowEars[0]=SnowPiece(DeerPiece.EarLeft,snowHead);
        snowEars[1]=SnowPiece(DeerPiece.EarRight,snowHead);
        snowBell=SnowPiece(DeerPiece.Bell,snowBody);
        snowBell.localPosition=SnowCollar;
        snowPendant=SnowPiece(DeerPiece.Pendant,snowBell);
        snowPendant.localPosition=new Vector3(0,-.065f,.14f);
        for(int i=0;i<2;i++)
        {
            snowDrops[i]=SnowPiece(DeerPiece.Eardrop,snowEars[i]);
            snowDrops[i].localPosition=World(SeolhwaArt.Ear(i==0?-1:1,.53f,-.88f))+Vector3.forward*.01f;
        }
        for(int i=0;i<4;i++)
        {
            bool rear=i>=2;
            snowLegs[i]=new GameObject(rear?"Hind leg":"Foreleg").transform;
            snowLegs[i].SetParent(snowBody,false);
            snowLegs[i].localPosition=new Vector3(i%2==0?-.101f:.101f,.60f,rear?-.278f:.193f);
            snowFeet[i]=SnowPiece(DeerPiece.Hoof,snowLegs[i]);
            snowFeet[i].localPosition=new Vector3(0,-.30f,rear?-.055f:.008f);
        }
        FitSeolhwaSkin();
        CreateCompanionLight(snowRoot,"Snow motes",.36f,.67f,out snowGlow,out snowLights);
        snowFleece=new FoxCoatBuilder().BuildSnow();
        snowGuard=new Material(Resources.Load<Shader>("FoxCoat"));
        snowGuard.SetTexture("_Grain",snowNap);
        var guard=new GameObject("Seolhwa winter coat"){layer=2};
        guard.transform.SetParent(snowBody,false);
        guard.AddComponent<MeshFilter>().sharedMesh=snowFleece;
        var r=guard.AddComponent<MeshRenderer>();
        r.sharedMaterial=snowGuard;
        r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        snowChime=snowRoot.gameObject.AddComponent<AudioSource>();
        snowChime.playOnAwake=false;
        snowChime.pitch=1.21f;
        snowRoot.gameObject.SetActive(false);
    }

    void SnowApproach(float dt)
    {
        float d=(motor.Position-quests.SnowTarget).Length;
        if(deerStartle>0){deerStartle=Mathf.Max(0,deerStartle-dt);return;}
        if(d<4.9f && (motor.Rolling || motor.Speed>Movement.Walk+.35f))
        {
            deerStartle=2.85f;
            Tell("설화가 놀랐어요. 잠시 멈춰 기다려 주세요.");
        }
    }
    void SnowTracks()
    {
        bool trail=motor.Garden && quests.SilverPin && quests.ReadingTracks;
        bool lit=trail && fight.LanternLit && (page==Page.Play || SnowTalk);
        for(int j=0;j<hoofTrail.Length;j++)
        {
            if(!lit)
            {
                if(hoofTrail[j])hoofTrail[j].gameObject.SetActive(false);
                continue;
            }
            if(!hoofTrail[j])hoofTrail[j]=SnowPiece(DeerPiece.Prints,transform);
            V start=FerryQuests.SnowPath[(int)quests.Snow-1],end=quests.SnowTarget;
            Vector3 path=World(end-start);
            Quaternion angle=Quaternion.LookRotation(path);
            Vector3 at=World(start)+path*((j+1)/12f)+angle*Vector3.right*(j%2==0?.125f:-.125f);
            var step=hoofTrail[j];
            step.gameObject.SetActive((at-World(motor.Position)).sqrMagnitude<196);
            step.SetPositionAndRotation(at,angle*Quaternion.Euler(0,j%2==0?8:-8,0));
            step.localScale=Vector3.one*(j==11?1.65f:1);
        }
        for(int k=0;k<3;k++)
        {
            bool active=lit && (int)quests.Snow==k+1 && fight.Reveals(quests.SnowTarget);
            if(!active){if(cluesSnow[k])cluesSnow[k].gameObject.SetActive(false);continue;}
            if(!cluesSnow[k])cluesSnow[k]=SnowPiece(k==0?DeerPiece.Petals:k==1?DeerPiece.Keepsake:DeerPiece.Fruit,transform);
            cluesSnow[k].gameObject.SetActive(true);
            cluesSnow[k].position=World(quests.SnowTarget)+new Vector3(.51f,.024f,.01f);
        }
    }

    void SyncSeolhwa()
    {
        if(quests.SilverPin || hoofTrail[0])SnowTracks();
        bool pet=quests.HasSeolhwa && page==Page.Play && !portrait && !inspectKeeper;
        bool show=pet || (ShyDeer && (page==Page.Play || SnowTalk) && !portrait && !inspectKeeper);
        if(!show)
        {
            if(snowRoot)snowRoot.gameObject.SetActive(false);
            if(snowGrass)snowGrass.gameObject.SetActive(false);
            return;
        }
        if(!snowRoot)BuildSeolhwa();
        bool snap=!snowRoot.gameObject.activeSelf || pet!=followingSnow;
        followingSnow=pet;
        snowRoot.gameObject.SetActive(true);
        float dt=smokeTest?1f/30:Mathf.Min(.07f,Time.deltaTime);
        snowTime+=dt;
        Vector3 hero=World(motor.Position);
        Vector3 previous=snowRoot.position;
        float speed=0;
        if(pet)
        {
            snowHeading=snap?motor.Facing*Mathf.Rad2Deg:Mathf.LerpAngle(snowHeading,motor.Facing*Mathf.Rad2Deg,1-Mathf.Exp(-5*dt));
            Quaternion yaw=Quaternion.Euler(0,snowHeading,0);
            Vector3 goal=hero+yaw*new Vector3(-1.14f,0,-.8f);
            if(Together)goal+=yaw*new Vector3(.41f*deerStep-.115f*deerRecoil,0,-.31f*deerStep);
            if(motor.Garden)
            {
                float edge=DreamGarden.Edge(goal.z)-.27f;
                goal.x=Mathf.Clamp(goal.x,-edge,edge);goal.z=Mathf.Clamp(goal.z,-562,-509);
            }
            if(motor.Willow && OldPier.BeyondBank(motor.Position) && !OldPier.OnDeck(motor.Position))
            {
                goal.z=Mathf.Clamp(goal.z,28.84f,44.42f);goal.x=OldPier.Center(goal.z)-.46f;
            }
            if(snap || (goal-previous).sqrMagnitude>25)
            {
                snap=true;
                snowRoot.SetPositionAndRotation(goal,yaw);
                snowVelocity=Vector3.zero;snowPace=0;
            }
            else
            {
                snowRoot.position=Vector3.SmoothDamp(previous,goal,ref snowVelocity,.195f,7.5f,dt);
                Vector3 step=snowRoot.position-previous;step.y=0;
                speed=step.magnitude/Mathf.Max(.001f,dt);
                if(Together && !pairLeaving)
                {
                    Quaternion target=yaw*Quaternion.Euler(0,deerToward*(71+17*deerStep),0);
                    float turnSpeed=Quaternion.Angle(snowRoot.rotation,target)/Mathf.Max(.001f,dt);
                    snowRoot.rotation=Quaternion.RotateTowards(snowRoot.rotation,target,dt*185);
                    speed=Mathf.Max(speed,Mathf.Min(.48f,turnSpeed*.0034f));
                }
                else if(speed>.095f)snowRoot.rotation=Quaternion.RotateTowards(snowRoot.rotation,Quaternion.LookRotation(step),dt*480);
                else if(motor.Speed<.04f && snowRest==DeerRest.None)
                    snowRoot.rotation=Quaternion.RotateTowards(snowRoot.rotation,yaw,dt*88);
            }
        }
        else
        {
            float retreat=Mathf.Sin(Mathf.PI*deerStartle/2.85f);
            Vector3 at=World(quests.SnowTarget)+new Vector3(-1.35f,0,3.1f)*retreat;
            Vector3 dir=hero-at;
            if(deerStartle>1.5f)dir=new Vector3(-1.35f,0,3.1f);
            if(dir.sqrMagnitude<.001f)dir=Vector3.back;
            Quaternion face=Quaternion.LookRotation(dir);
            snowRoot.position=at;
            snowRoot.rotation=snap?face:Quaternion.RotateTowards(snowRoot.rotation,face,dt*410);
            speed=snap?0:(at-previous).magnitude/Mathf.Max(dt,.001f);
        }
        snowRoot.localScale=Vector3.one*(pet?.74f:1);
        snowBell.gameObject.SetActive(pet || (SnowTalk && snowScene==SnowStep.Bell && verse>0));
        snowBell.localRotation=Quaternion.Euler(0,2.6f*Mathf.Sin(snowTime*2.7f),Mathf.Sin(snowTime*4.1f)*(1+snowPace));
        snowPace=Mathf.Lerp(snowPace,speed,1-Mathf.Exp(-16*dt));
        float weight=EaseFox(.065f,.68f,snowPace),run=EaseFox(2.4f,4.3f,snowPace);
        snowPhase=Mathf.Repeat(snowPhase+speed*dt/(.83f+.274f*speed),1);
        float a=snowPhase*Mathf.PI*2;
        if(ShyDeer && page==Page.Play)
        {
            float close=1-EaseFox(2.1f,5.6f,(hero-snowRoot.position).magnitude);
            cam.transform.position+=cam.transform.right*(.66f*close);
            cam.transform.LookAt(World(motor.Target)+cam.transform.right*(.66f*close));
        }
        float bow=0;
        if(SnowTalk && snowScene==SnowStep.Feed)bow=.62f+.26f*Mathf.Sin(pageTime*4.7f);
        if(SnowTalk && snowScene==SnowStep.Touch)bow=.41f+.21f*Mathf.Sin(pageTime*2.6f);
        float bob=.005f*Mathf.Sin(snowTime*2.84f)+weight*(-.008f+.018f*Mathf.Cos(2*a));
        snowBody.localPosition=Vector3.up*bob;
        snowHead.localRotation=Quaternion.Euler(3+bow*29+Mathf.Sin(snowTime*2)*2+run*5,
            (1-weight)*Mathf.Sin(snowTime*1.49f)*9,4*Mathf.Cos(snowTime*1.15f));
        float flick=Mathf.Pow(Mathf.Max(0,Mathf.Cos(snowTime*1.43f+.55f)),10);
        float alert=ShyDeer?EaseFox(0,.24f,deerStartle):0;
        float lift=-32+weight*(12+6*Mathf.Sin(2*a-.8f))+run*36+flick*18+alert*42;
        float swish=5*Mathf.Sin(snowTime*2)+weight*8*Mathf.Sin(a-.65f)+flick*23*Mathf.Sin(snowTime*14);
        Quaternion brush=Quaternion.Euler(lift,swish,0);
        snowTail.localRotation=snap?brush:Quaternion.Slerp(snowTail.localRotation,brush,1-Mathf.Exp(-19*dt));
        snowPose[5]=Matrix4x4.TRS(snowTail.localPosition,snowTail.localRotation,Vector3.one);
        snowPose[0]=Matrix4x4.identity;
        RestSeolhwa(pet,snap,dt);
        PoseSnowRest(hero);
        snowGuard.SetMatrixArray(CoatPoseId,snowPose);
        antlerLights[0]=snowHead.TransformPoint(new Vector3(.204f,.33f,-.119f));
        antlerLights[1]=snowHead.TransformPoint(new Vector3(-.204f,.33f,-.119f));
        antlerLights[2]=snowBody.TransformPoint(new Vector3(0,.76f,-.32f));
        snowLights.SetVectorArray("_Tips",antlerLights);
        snowLights.SetFloat("_Clock",snowTime);
        for(int i=0;i<4;i++)
        {
            float cycle=a+(i>=2?Mathf.Lerp(1.71f,Mathf.PI,weight):0)+(i%2==1?Mathf.PI:0);
            float swing=weight*Mathf.Sin(cycle)*(23+12*run);
            float fold=weight*Mathf.Max(0,Mathf.Cos(cycle))*(25+20*run);
            if(i>=2)fold=-fold;
            if(i==0){swing-=16*deerTap;fold+=48*deerTap;}
            snowLegs[i].localRotation=Quaternion.Euler(swing-.52f*fold,0,0);
            snowFeet[i].localRotation=Quaternion.Euler(fold,0,0);
        }
    }
    void SnowCamera()
    {
        Vector3 focus,offset;
        if(DeerOffer)
        {
            focus=homeScribe.position+Vector3.up*1.26f;
            offset=homeScribe.forward*2.56f+Vector3.up*.17f;
        }
        else if(quests.ReadingTracks)
        {
            focus=World(quests.SnowTarget)+Vector3.right*.26f-Vector3.forward*.26f;
            offset=new Vector3(.45f,1.36f,-1.11f);
        }
        else
        {
            focus=snowRoot.position+Vector3.up*.78f+snowRoot.forward*.31f;
            offset=snowRoot.rotation*new Vector3(-1.30f,.32f,2.84f);
        }
        cam.transform.position=focus+offset*(1-.043f*Mathf.SmoothStep(0,1,pageTime/3));
        cam.transform.LookAt(focus);cam.fieldOfView=39;
    }
}
