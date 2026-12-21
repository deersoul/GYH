using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    readonly Mesh[] floodMeshes=new Mesh[5];
    readonly GameObject[] floodProps=new GameObject[5];
    bool willowCast;
    Material mealInk,steamInk;
    GameObject steam;

    void SetMeal(int index)
    {
        if(floodProps[index])return;
        var table=floodProps[index]=new GameObject("다래의 죽상");
        table.transform.SetParent(transform,false);
        table.transform.position=World(FerryQuests.Bowl);
        floodMeshes[index]=new RiverFigure().BuildMeal();
        table.AddComponent<MeshFilter>().sharedMesh=floodMeshes[index];
        mealInk=new Material(Resources.Load<Shader>("WillowMeal"));
        table.AddComponent<MeshRenderer>().sharedMaterial=mealInk;
        steam=new GameObject("죽그릇의 김");
        steam.transform.SetParent(table.transform,false);
        steam.transform.localPosition=Vector3.up*.661f;
        steam.transform.localScale=new Vector3(.439f,.411f,1);
        steam.transform.localRotation=Quaternion.Euler(0,-118,0);
        steam.AddComponent<MeshFilter>().sharedMesh=Resources.GetBuiltinResource<Mesh>("Quad.fbx");
        steamInk=new Material(Resources.Load<Shader>("WillowSteam"));
        steam.AddComponent<MeshRenderer>().sharedMaterial=steamInk;
        table.SetActive(false);
    }
    void SetupFlood()
    {
        var parts=new[]{FloodTarget.Healer,FloodTarget.Survivor,FloodTarget.Bowl,FloodTarget.Ribbon,FloodTarget.Nest};
        for(int j=0;j<parts.Length;j++)
        {
            if(parts[j]==FloodTarget.Bowl){SetMeal(j);continue;}
            string name="Willow "+parts[j];
            floodMeshes[j]=MakeMesh(name,new WillowProps(parts[j]),false);
            var obj=floodProps[j]=transform.Find(name).gameObject;
            if(j<2)
            {
                obj.transform.SetParent(spiritHeads[j].transform,false);
                obj.layer=2;
            }
            if(j==3)obj.transform.position=World(FerryQuests.Ribbon);
            if(j==4)
            {
                obj.GetComponent<MeshRenderer>().sharedMaterial=soulInk;
                obj.layer=2;
            }
            obj.SetActive(false);
        }
    }
    void SyncFlood()
    {
        if(!soulInk)return;
        if(!floodProps[0])
        {
            if(!motor.Willow)return;
            SetupFlood();
        }
        motor.SurvivorVisible=motor.Willow && quests.FoundSister;
        bool lit=motor.Willow && village && fight.LanternLit && (page==Page.Play || FloodTalk);
        bool bowl=lit && quests.Flood==FloodStep.Bowl;
        steam.SetActive(bowl && FloodTalk && floodTarget==FloodTarget.Bowl);
        bool sash=lit && quests.Flood==FloodStep.Ribbon;
        if(floodProps[2].activeSelf!=bowl)floodProps[2].SetActive(bowl);
        if(floodProps[3].activeSelf!=sash)floodProps[3].SetActive(sash);
        if(floodProps[4].activeSelf!=sash)floodProps[4].SetActive(sash);
    }
    // The two distant spirits are out of sight across the river. Reuse their
    // skinned meshes, expressions and cloth rigs instead of keeping two extra copies.
    bool WillowActors(float time,float dt)
    {
        bool use=motor.Willow && page!=Page.Sailing && floodProps[0];
        if(use!=willowCast)
        {
            willowCast=use;
            for(int j=0;j<2;j++)
            {
                spiritRoots[j].SetActive(false);
                spiritBodies[j].WillowOutfit(use?j+1:0);
                spiritBodies[j].Spirit(time,0);
                spiritHeads[j].Spirit(0);
                floodProps[j].SetActive(use);
            }
        }
        if(!use)return false;
        for(int j=0;j<2;j++)
        {
            bool healer=j==0;
            bool speaking=FloodTalk && floodTarget==(healer?FloodTarget.Healer:FloodTarget.Survivor);
            if(!healer && (ShrineTalk && shrineTarget==ShrinePoint.Darae ||
                EchoTalk && echoTarget==EchoPoint.Darae))speaking=true;
            V pos=healer?FerryQuests.Healer:FerryQuests.Survivor;
            float distance=(pos-motor.Position).Length;
            bool visible=(healer || quests.FoundSister) && (distance<16 || speaking);
            var root=spiritRoots[j];
            bool arrived=visible && !root.activeSelf;
            if(visible!=root.activeSelf)root.SetActive(visible);
            if(!visible)continue;
            var body=spiritBodies[j];
            var head=spiritHeads[j];
            body.transform.SetPositionAndRotation(World(pos),Quaternion.Euler(0,healer?-117:163,0));
            float t=time+j*1.78f;
            bool thanks=speaking && page==Page.FloodReward;
            body.Pose(t,pageTime,speaking,speaking,thanks,dt,distance<8);
            if(arrived)head.transform.rotation=body.transform.rotation;
            head.PoseHost(t,motor.Position,speaking,thanks || quests.Flood==FloodStep.Complete,body,dt);
        }
        return true;
    }
    Vector3 FloodFocus
    {
        get
        {
            switch(floodTarget)
            {
                case FloodTarget.Healer:return World(FerryQuests.Healer)+Vector3.up*1.59f;
                case FloodTarget.Survivor:return World(FerryQuests.Survivor)+Vector3.up*1.59f;
                case FloodTarget.Bowl:return World(FerryQuests.Bowl)+Vector3.up*.41f;
                default:return World(FerryQuests.Ribbon)+new Vector3(0,1.21f,-.24f);
            }
        }
    }
    void FloodCamera()
    {
        bool item=IsTrace || floodTarget==FloodTarget.Nest;
        bool bowl=floodTarget==FloodTarget.Bowl;
        float yaw=item?(bowl?-118:167):floodTarget==FloodTarget.Healer?-116:162;
        var rotation=Quaternion.Euler(0,yaw,0);
        Vector3 at=FloodFocus;
        cam.transform.position=at+rotation*(item?new Vector3(.02f,bowl?1.19f:.18f,bowl?1.61f:2.19f):new Vector3(.27f,.07f,2.86f));
        cam.transform.LookAt(at+rotation*(item?new Vector3(bowl?-.476f:-.57f,bowl?-.122f:-.13f,0):new Vector3(-.64f,-.32f,0)));
        cam.fieldOfView=item?34:30;
    }
}
