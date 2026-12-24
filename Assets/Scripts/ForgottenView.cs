using GYH;
using UnityEngine;
using Keepsake=GYH.Remembrance.Part;

public sealed partial class FerryGame
{
    Transform memoryBow,memoryDoor,memoryFather,willowDad,doorLight,fireflies,wellPool;
    GuideHead pastFace,tyingFace;
    readonly Material[] pastSilk=new Material[2];
    readonly Transform[] pastArms=new Transform[2],flowerLoops=new Transform[2];

    void BuildPast()
    {
        var root=namesRoot.transform;
        fireflies=TempleObject("기억의 반딧불",new Remembrance(Keepsake.Glints),root);
        memoryDoor=TempleObject("열두 해 전 귀갓길",new MemoryDoor(),root);
        memoryDoor.position=new Vector3(0,0,-371.1f);
        doorLight=TempleObject("이승의 새벽빛",new Remembrance(Keepsake.Threshold),memoryDoor);
        doorLight.localPosition=Vector3.back*.12f;

        memoryFather=TempleObject("문 앞에 남은 아버지",new StationArt(StationArt.Piece.Robe),root);
        pastFace=hostHead.Father(memoryFather,true);
        TempleObject("문 앞의 갓",new StationArt(StationArt.Piece.Hat),pastFace.transform);
        willowDad=TempleObject("버드나무 아래의 아버지",new StationArt(StationArt.Piece.KnotBody),root);
        tyingFace=hostHead.Father(willowDad,true);
        TempleObject("버드나무 아래의 갓",new StationArt(StationArt.Piece.Hat),tyingFace.transform);
        var arm=new RiverFigure().BuildRibbonArm();
        valeMeshes.Add(arm);
        for(int i=0;i<2;i++)
        {
            int s=i*2-1;
            var sleeve=new GameObject("댕기를 묶는 손 "+i);
            sleeve.AddComponent<MeshFilter>().sharedMesh=arm;
            pastSilk[i]=new Material(Resources.Load<Shader>("KnotHand"));
            sleeve.AddComponent<MeshRenderer>().sharedMaterial=pastSilk[i];
            pastArms[i]=sleeve.transform;
            pastArms[i].SetParent(willowDad,false);
            pastArms[i].localScale=new Vector3(s,1,1);
            flowerLoops[i]=TempleObject("금례의 꽃매듭 "+i,new Remembrance(Keepsake.Bow,s),nameChild);
            flowerLoops[i].localPosition=new Vector3(0,.727f,-.375f);
        }
        wellPool=TempleObject("우물의 달그림자",new Remembrance(Keepsake.Water),root);
        wellPool.position=new Vector3(6.41f,.599f,-355.94f);
        wellInk=new Material(Resources.Load<Shader>("WellMemory"));
        wellPool.GetComponent<MeshRenderer>().sharedMaterial=wellInk;
    }

    Camera wellLens;
    Material wellInk;
    RenderTexture wellPortrait;
    float nextWellFrame;
    void ReleaseWell()
    {
        if(wellLens)wellLens.targetTexture=null;
        if(wellPortrait){wellPortrait.Release();Destroy(wellPortrait);}
        Destroy(wellInk);
    }

    // A small, isolated live portrait preserves the father's normal proportions
    // and expression. Only the water material distorts the reflection.
    void ReflectFather(float t,float reveal)
    {
        if(!wellLens)
        {
            wellLens=new GameObject("우물 속 회상").AddComponent<Camera>();
            wellLens.enabled=false;
            wellLens.transform.SetParent(namesRoot.transform,false);
            wellLens.clearFlags=CameraClearFlags.SolidColor;
            wellLens.backgroundColor=new Color(.057f,.134f,.16f,0);
            wellLens.nearClipPlane=.16f;
            wellLens.farClipPlane=2;
            wellLens.fieldOfView=35;
            wellLens.aspect=1;
            wellLens.allowHDR=false;
            wellPortrait=new RenderTexture(512,512,24,RenderTextureFormat.ARGB32);
            wellPortrait.wrapMode=TextureWrapMode.Clamp;
            wellLens.targetTexture=wellPortrait;
            wellInk.SetTexture("_Portrait",wellPortrait);
        }
        wellInk.SetFloat("_Reveal",reveal);
        if(reveal<=0 || (t<nextWellFrame && wellPortrait.IsCreated()))return;
        nextWellFrame=t+.05f;
        memoryFather.SetPositionAndRotation(new Vector3(0,205,-355),Quaternion.identity);
        pastFace.PoseChild(t,verse==1,.32f,Quaternion.Euler(4+Mathf.Sin(t*2),-7,-2));
        Vector3 eye=memoryFather.position+Vector3.up*1.199f;
        wellLens.transform.position=eye+new Vector3(.175f,-.105f,1.16f);
        wellLens.transform.LookAt(eye);
        wellLens.Render();
    }

    void SyncForgotten(float t)
    {
        bool scene=Remembering && quests.AtRecollection && !BackAtGate;
        bool visible=quests.ForgottenOpen && quests.AtRecollection && (Remembering || fight.Reveals(quests.ForgottenTarget));
        if(!memoryBow && visible)
        {
            memoryBow=new GameObject("금례의 꽃댕기").transform;
            memoryBow.SetParent(namesRoot.transform,false);
            for(int s=-1;s<=1;s+=2)
            {
                var silk=TempleObject("댕기의 금실 "+s,new Remembrance(Keepsake.Bow,s),memoryBow);
                silk.localRotation=Quaternion.Euler(0,180,0);
                silk.localScale=Vector3.one*2;
            }
        }
        bool gate=visible && quests.Forgotten==ForgottenStep.Gate;
        bool well=scene && memoryScene==ForgottenStep.Well;
        bool tying=scene && memoryScene==ForgottenStep.Willow;
        if(!memoryDoor && visible)BuildPast();
        if(!memoryDoor)return;
        bool leaving=gate && scene && verse>=leaveRibbon;
        memoryBow.gameObject.SetActive(visible && (!scene || leaving));
        memoryDoor.gameObject.SetActive(gate && !BackAtGate);
        doorLight.gameObject.SetActive(scene && gate && verse>=crossGate-1);
        memoryFather.gameObject.SetActive((scene && gate) || well);
        if(well)memoryFather.position=new Vector3(0,205,-355);
        willowDad.gameObject.SetActive(tying);
        wellPool.gameObject.SetActive(well);
        fireflies.gameObject.SetActive(scene);
        foreach(var loop in flowerLoops)loop.gameObject.SetActive(tying || (gate && scene && !leaving));
        if(!visible)return;
        Vector3 at=World(quests.ForgottenTarget);
        if(!scene)
        {
            FaceVale(memoryBow,at+Vector3.up*(1.08f+.056f*Mathf.Sin(2*t)),World(motor.Position),BackAtGate?.56f:1);
            memoryBow.Rotate(0,0,8*Mathf.Sin(t));
            return;
        }
        fireflies.position=at+Vector3.up*(.11f*Mathf.Sin(t));
        fireflies.rotation=Quaternion.Euler(0,t*11,0);
        string voice=MemoryLines[verse].who;
        float u=pageTime;
        float step=0,grief=.33f;
        Vector3 child;
        Quaternion pose;
        float turn;
        if(well)
        {
            child=at+new Vector3(.075f,0,.12f);
            turn=66;
            pose=Quaternion.Euler(13+2*Mathf.Sin(2*t),-9,4);
            float reveal=verse==0?0:verse==1?Ease(0,1.16f,u):1-Ease(0,1.4f,u);
            ReflectFather(t,reveal);
        }
        else if(tying)
        {
            willowDad.SetPositionAndRotation(at+new Vector3(.38f,0,-.14f),Quaternion.Euler(0,62,0));
            child=willowDad.TransformPoint(new Vector3(0,0,.951f));
            float faceAway=verse==0?0:verse==1?Ease(.12f,1.31f,u):1;
            turn=62-198*(1-faceAway);
            pose=Quaternion.Euler(Mathf.Lerp(-11,7,faceAway),verse==5?34*Ease(0,1,u):8,2);
            tyingFace.PoseChild(t,voice=="아버지",.15f,Quaternion.Euler(12+7*faceAway+Mathf.Sin(t*2),-3,-3));
            for(int i=0;i<2;i++)
            {
                float s=2*i-1;
                float pull=verse<3+i?0:verse==3+i?Ease(0,1.21f,u):1;
                if(looseKnot && i==0)pull=Ease(0,.43f,u)*(1-Ease(.54f,1.42f,u));
                float away=verse==5?Ease(0,1.27f,u):1-faceAway;
                float tug=Mathf.Sin(pull*Mathf.PI);
                pastSilk[i].SetFloat("_Grip",(1-away)*(.32f+.65f*tug));
                pastArms[i].localPosition=new Vector3(s*.302f,.698f+.003f*s,.258f-.031f*tug);
                pastArms[i].localRotation=Quaternion.Euler(away*37-2*tug-.5f*s,s*(6*tug+away*31),s*.85f*tug);
                flowerLoops[i].localScale=new Vector3(.065f+.935f*pull+.29f*tug,.87f+.13f*pull,1);
                flowerLoops[i].localRotation=Quaternion.Euler(0,0,s*(19*(1-pull)+2*Mathf.Sin(t*3)));
            }
        }
        else
        {
            float walk=verse<crossGate?0:verse==crossGate?Ease(.38f,2.7f,u):1;
            float away=verse<crossGate?0:verse==crossGate?Ease(0,.71f,u):1;
            step=Mathf.Sin(12*Mathf.PI*walk);
            child=at+new Vector3(.53f*(1-walk),.033f*Mathf.Abs(step)+.25f*Ease(.68f,.91f,walk),.14f-2.98f*walk);
            turn=-64-116*away;
            grief=verse>=5?.95f:.45f;
            pose=Quaternion.Euler(-9+away*13,-5+8*step,verse>=5?-5:1);
            memoryFather.SetPositionAndRotation(at+new Vector3(-.48f,0,-.14f),Quaternion.Euler(0,66+91*away,0));
            float bow=verse>crossGate?Ease(.1f,2.03f,u):0;
            pastFace.PoseChild(t,voice=="아버지",verse>=6?.96f:.47f,
                Quaternion.Euler(8-6*away+11*bow,2,-3),bow);
            if(leaving)
            {
                float hang=verse==leaveRibbon?Ease(.06f,1.25f,u):1;
                memoryBow.position=Vector3.Lerp(at+new Vector3(.75f,.96f,.22f),new Vector3(1.33f,1.42f,-370.89f),hang);
                memoryBow.rotation=Quaternion.Euler(0,-8,6*Mathf.Sin(2*t));
                memoryBow.localScale=Vector3.one*.68f;
            }
            foreach(var loop in flowerLoops){loop.localScale=Vector3.one;loop.localRotation=Quaternion.identity;}
        }
        nameChild.SetPositionAndRotation(child,Quaternion.Euler(0,turn,step*1.6f));
        memoryFace.PoseChild(smokeTest?u:t,voice=="어린 소하",grief,pose);
        for(int i=0;i<2;i++)
        {
            float s=2*i-1;
            memoryFeet[i].localPosition=new Vector3(s*.078f,.05f*Mathf.Max(0,s*step),s*.13f*step);
        }
    }
    void ForgottenCamera()
    {
        cam.nearClipPlane=.06f;
        Vector3 focus,offset;
        float fov=32,move=Ease(0,2.75f,pageTime);
        if(memoryScene==ForgottenStep.Offer)
        {
            focus=owners[2].Head-Vector3.up*.16f;
            offset=new Vector3(-.36f,.097f,1.64f);
        }
        else if(memoryScene==ForgottenStep.Report)
        {
            focus=seoyul.position+Vector3.up*1.588f;
            offset=new Vector3(-.64f,.066f,2.17f);
        }
        else if(memoryScene==ForgottenStep.Well)
        {
            if(verse==1)
            {
                focus=wellPool.position+Vector3.left*.098f;
                offset=new Vector3(-.65f,1.38f,.012f);
            }
            else
            {
                focus=nameChild.position+new Vector3(.147f,.925f,0);
                offset=new Vector3(.49f,.204f,1.69f);
            }
        }
        else if(memoryScene==ForgottenStep.Willow)
        {
            bool detail=verse>=knotQuestion && verse<=4;
            Vector3 pivot=detail?new Vector3(0,.668f,.55f):new Vector3(0,verse==5?.838f:.913f,.55f);
            focus=willowDad.TransformPoint(pivot);
            offset=willowDad.TransformDirection(detail?new Vector3(.014f,.321f,-.479f):new Vector3(verse==5?2.65f:2.27f,.24f,.47f));
            if(detail){fov=46;cam.nearClipPlane=.31f;}
        }
        else
        {
            Vector3 origin=World(quests.ForgottenTarget);
            focus=origin+Vector3.up*.893f;
            offset=new Vector3(.23f,.41f,3.29f);
            if(BackAtGate)
            {
                focus=origin+Vector3.up*.942f;
                offset=new Vector3(-.28f,.16f,1.51f);
            }
            else if(verse==leaveRibbon)
            {
                focus=memoryBow.position-Vector3.up*.18f;
                offset=new Vector3(-.31f,.12f,1.55f);
            }
            else if(verse==5 || verse==7)
            {
                focus=nameChild.position+Vector3.up*.976f;
                offset=new Vector3(-.883f,.104f,1.052f);
            }
            else if(verse==6 || verse==8 || verse>crossGate)
            {
                focus=memoryFather.position+Vector3.up*1.115f;
                offset=verse>crossGate?new Vector3(.96f,-.17f,-1.19f):new Vector3(.72f,.068f,1.06f);
            }
            else if(verse==crossGate)
            {
                focus=origin+new Vector3(.08f,.85f,-1.33f);
                offset=new Vector3(1.14f,.52f,4.22f);
            }
        }
        cam.transform.position=focus+offset*(1-.053f*move);
        cam.transform.LookAt(focus);
        cam.fieldOfView=fov;
    }
}
