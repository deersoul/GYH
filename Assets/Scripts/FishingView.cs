using UnityEngine;
using GYH;
using static UnityEngine.Mathf;

public sealed partial class FerryGame
{
    readonly Mesh[] speciesShapes=new Mesh[Angling.Fish.Length];
    Transform fishModel,rod,bobber,creel,displayRod;
    Material scaleInk,tackleInk;
    Mesh stoneShape,floatShape,rodShape,creelShape;
    Vector2 floatPoint,rodPoint;
    Transform FishingPiece(string label,Mesh shape,Material material)
    {
        var g=new GameObject(label){layer=2};
        g.transform.SetParent(transform,false);
        g.AddComponent<MeshFilter>().sharedMesh=shape;
        g.AddComponent<MeshRenderer>().sharedMaterial=material;
        return g.transform;
    }
    void BuildTackle()
    {
        if(creel)return;
        tackleInk=new Material(Resources.Load<Shader>("Fishing"));
        scaleInk=new Material(tackleInk);
        creel=FishingPiece("어망",creelShape=new FishingArt().Basket(),tackleInk);
        creel.position=World(Angling.Spot)+new Vector3(.66f,.01f,-.46f);
        displayRod=FishingPiece("낚싯대",rodShape=new FishingArt().Rod(),tackleInk);
        displayRod.SetParent(creel,false);
        displayRod.localPosition=new Vector3(-.12f,.03f,.08f);
        displayRod.rotation=Quaternion.LookRotation(new Vector3(1,1,.34f));
        displayRod.localScale=new Vector3(1,1,2.25f);
        fishModel=FishingPiece("물고기",null,scaleInk);
        rod=FishingPiece("대나무 낚싯대",rodShape,tackleInk);
        bobber=FishingPiece("찌",floatShape=new FishingArt().Float(),tackleInk);
        fishModel.gameObject.SetActive(false);
        rod.gameObject.SetActive(false);
        bobber.gameObject.SetActive(false);
    }
    // The guidebook uses the same meshes as the prize and the companion.
    // One offscreen render on first opening, rebuilt only after graphics context loss.
    RenderTexture fishPlate;
    const int plateColumns=5;
    static int PlateRows=>(Angling.Fish.Length+plateColumns-1)/plateColumns;
    Mesh FishShape(int id)
    {
        if(!speciesShapes[id])speciesShapes[id]=new FishingArt().Fish(id);
        return speciesShapes[id];
    }
    void PreparePlate()
    {
        if(fishPlate && fishPlate.IsCreated())return;
        if(!fishPlate)fishPlate=new RenderTexture(plateColumns*192,PlateRows*128,16,RenderTextureFormat.ARGB32)
        {
            name="달빛 나루 물고기 도감",filterMode=FilterMode.Trilinear,useMipMap=true,autoGenerateMips=true
        };
        var go=new GameObject("도감 촬영");
        var lens=go.AddComponent<Camera>();
        lens.enabled=false;
        lens.cullingMask=1<<30;
        lens.clearFlags=CameraClearFlags.SolidColor;
        lens.backgroundColor=Color.clear;
        lens.orthographic=true;
        lens.orthographicSize=PlateRows*.4f;
        lens.nearClipPlane=.1f;lens.farClipPlane=5;
        lens.targetTexture=fishPlate;
        lens.aspect=(float)fishPlate.width/fishPlate.height;
        var props=new MaterialPropertyBlock();
        try
        {
            for(int i=0;i<Angling.Fish.Length;i++)
            {
                Transform item=FishingPiece(Angling.Fish[i].Name,FishShape(i),scaleInk);
                item.gameObject.layer=30;
                item.SetParent(go.transform,false);
                item.localPosition=new Vector3((i%plateColumns-(plateColumns-1)*.5f)*1.2f,
                    (i/plateColumns-(PlateRows-1)*.5f)*.8f-.02f,2.5f);
                item.localScale=Vector3.one*(i>=11 || i==5 || i==6?.9f:1.01f);
                props.SetFloat("_Species",i);
                item.GetComponent<MeshRenderer>().SetPropertyBlock(props);
            }
            lens.Render();
        }
        finally
        {
            lens.targetTexture=null;go.SetActive(false);Destroy(go);
        }
    }
    void CatchModel(int index,Vector3 position,Quaternion facing,float length)
    {
        Mesh shape;
        if(index<0)
        {
            if(!stoneShape)stoneShape=new FishingArt().Rock();
            shape=stoneShape;
        }
        else shape=FishShape(index);
        var filter=fishModel.GetComponent<MeshFilter>();
        if(filter.sharedMesh!=shape)
        {
            filter.sharedMesh=shape;
            scaleInk.SetFloat("_Species",index);
        }
        fishModel.gameObject.SetActive(true);
        fishModel.SetPositionAndRotation(position,facing);
        fishModel.localScale=Vector3.one*length;
    }
    void SyncFishing()
    {
        if(!creel && !village && quests.FishCharm==0)return;
        BuildTackle();
        bool bankSide=village && !fight.Roaming && !motor.Vale && !motor.Willow;
        creel.gameObject.SetActive(bankSide && (motor.Position-Angling.Spot).Length<34);
        if(AtFishery)return;
        rod.gameObject.SetActive(false);bobber.gameObject.SetActive(false);
        if(quests.FishCharm<=0 || quests.FishCharm>speciesShapes.Length || page!=Page.Play || portrait || inspectKeeper || fight.Finished)
        {
            fishModel.gameObject.SetActive(false);return;
        }
        float t=fight.Time;
        var yaw=Quaternion.Euler(0,motor.Facing*Rad2Deg,0);
        Vector3 at=World(motor.Position)+yaw*new Vector3(-.23f+.185f*Sin(t*1.38f),2.22f+.076f*Sin(t*2.54f),.22f*Cos(t*1.38f));
        CatchModel(quests.FishCharm-1,at,yaw*Quaternion.Euler(0,28*Sin(t*1.38f),7*Cos(t*2.54f)),.54f);
    }
    Vector2 TacklePoint(Vector3 world)
    {
        var p=cam.WorldToScreenPoint(world);
        return new Vector2((p.x-canvas.x0)/canvas.scale,(Screen.height-p.y-canvas.y0)/canvas.scale);
    }
    void FishingCamera()
    {
        BuildTackle();
        canvas.Layout(Screen.width,Screen.height);
        var view=cam.transform;
        view.position=new Vector3(8.85f,1.26f,1.58f);
        Vector3 water=new Vector3(13.33f,-.712f,1.58f);
        view.LookAt(water);
        cam.fieldOfView=37;
        ink.SetFloat("_Clock",fight.Time+pageTime);
        ink.SetFloat("_Sight",fight.LanternLit?1:0);
        var state=castLine.Stage;
        float t=pageTime,age=castLine.Age;
        if(fishBook)PreparePlate();
        bool show=fishBook || state==CastStage.Caught || state==CastStage.Stone || state==CastStage.Lift;
        bool active=!fishBook && !castLine.Idle;
        bobber.gameObject.SetActive(active && state!=CastStage.Lift);
        rod.gameObject.SetActive(!show && state!=CastStage.Lost);
        if(show)
        {
            int id=fishBook?chosenFish:castLine.Pebble?-1:castLine.Id;
            if(fishBook && quests.FishCount[id]==0){fishModel.gameObject.SetActive(false);return;}
            float u=state==CastStage.Lift && !fishBook?SmoothStep(0,1,age/1.42f):1;
            float zoom=2*Tan(cam.fieldOfView*.5f*Deg2Rad)*1.9f*canvas.scale/Screen.height;
            Vector3 center=view.position+view.forward*1.9f+view.right*(fishBook?306*zoom:0)+view.up*((fishBook?34:54)*zoom+.016f*Sin(t*2));
            Vector3 point=Vector3.Lerp(water,center,u)+Vector3.up*(.58f*Sin(PI*u));
            CatchModel(id,point,view.rotation*Quaternion.Euler(-8,12*Sin(t*1.8f),4*Sin(t*2)+65*(1-u)),(fishBook?321:408)*zoom);
            return;
        }
        fishModel.gameObject.SetActive(false);
        float flight=state==CastStage.Waiting?Clamp01(age/.78f):1;
        float bend=state==CastStage.Reel?castLine.Tension:0;
        Vector3 grip=view.position+view.TransformDirection(.48f,-.384f,.81f);
        Vector3 tip=view.position+view.TransformDirection(.51f+.15f*Sin(t*1.74f)*bend,.18f+.04f*Sin(t*2)-bend*.26f+.32f*Sin(PI*flight),2.83f);
        rod.SetPositionAndRotation(grip,Quaternion.LookRotation(tip-grip));
        rod.localScale=new Vector3(.74f,.74f,(tip-grip).magnitude);
        Vector3 pos=water+new Vector3(.12f*Sin(t*.88f),.009f*Sin(t*5),.103f*Cos(t*1.1f));
        if(state==CastStage.Bite)pos.y-=.192f+.093f*Sin(16*age);
        if(state==CastStage.Reel)pos+=new Vector3(-.49f*castLine.Progress,-.08f-.09f*castLine.Pull,.62f*Sin(3.15f*age));
        pos=Vector3.Lerp(tip,pos,flight)+Vector3.up*(.42f*Sin(PI*flight));
        bobber.SetPositionAndRotation(pos,Quaternion.Euler((state==CastStage.Reel?33:5)*Sin(t*4),0,6*Cos(t*3)));
        floatPoint=TacklePoint(flight<1?pos:new Vector3(pos.x,water.y,pos.z));
        rodPoint=TacklePoint(tip);
    }
    void ReleaseTackle()
    {
        if(fishPlate){fishPlate.Release();Destroy(fishPlate);}
        foreach(var mesh in speciesShapes)Destroy(mesh);
        Destroy(tackleInk);Destroy(scaleInk);
        Destroy(rodShape);Destroy(floatShape);Destroy(creelShape);Destroy(stoneShape);
    }
}
