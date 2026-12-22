using UnityEngine;
using GYH;
using Part=GYH.StationArt.Piece;

public sealed partial class FerryGame
{
    GameObject roadRoot;
    Transform stationHouse,warhorse,glaive,boundMan,passLight;
    readonly Transform[] sentries=new Transform[6],postSeals=new Transform[3],hips=new Transform[4],shins=new Transform[4];
    GuideHead fatherFace;
    Transform RoadObject(string title,Shapes shape,Transform parent=null)
    {
        valeMeshes.Add(MakeMesh(title,shape,false));
        Transform item=transform.Find(title);
        item.SetParent(parent?parent:roadRoot.transform,false);
        return item;
    }
    void BuildStation()
    {
        roadRoot=new GameObject("유천역");
        roadRoot.transform.SetParent(transform,false);
        RoadObject("북쪽 숲길",new Ferry(road:true));
        stationHouse=RoadObject("역참",new StationArt(Part.Gate));
        stationHouse.position=new Vector3(0,0,-277);
        for(int i=0;i<3;i++)
        {
            var post=RoadObject("장승 "+i,new StationArt(Part.Post));
            post.position=World(Yucheon.Totems[i]);
            postSeals[i]=RoadObject("역참 봉인 "+i,new StationArt(Part.Seal),post);
            RoadObject("장승의 불 "+i,new StationArt(Part.Torch),postSeals[i]).localPosition=Vector3.up*3.28f;
        }
        sentries[0]=RoadObject("귀병",new StationArt(Part.Guard));
        for(int i=1;i<6;i++)sentries[i]=Instantiate(sentries[0],roadRoot.transform);
        warhorse=RoadObject("흑마",new StationArt(Part.Mount));
        RoadObject("흑마장군",new StationArt(Part.Rider),warhorse);
        glaive=RoadObject("대월도",new StationArt(Part.Blade),warhorse);
        glaive.localPosition=new Vector3(.545f,2.30f,.441f);
        for(int i=0;i<4;i++)
        {
            hips[i]=RoadObject("말 다리 "+i,new StationArt(Part.Thigh),warhorse);
            hips[i].localPosition=new Vector3(i%2==0?-.293f:.293f,1.145f,i<2?.74f:-.74f);
            shins[i]=RoadObject("말굽 "+i,new StationArt(Part.Shin),hips[i]);
            shins[i].localPosition=new Vector3(0,-.58f,-.09f);
        }
        boundMan=RoadObject("검은 도포",new StationArt(Part.Robe));
        boundMan.position=World(Yucheon.Father);
        fatherChains=RoadObject("저승의 사슬",new StationArt(Part.Chains),boundMan);
        fatherFace=hostHead.Villager(boundMan,3);
        fatherFace.name="소하의 아버지";
        fatherFace.transform.localPosition=new Vector3(0,1.223f,.015f);
        RoadObject("흑립",new StationArt(Part.Hat),fatherFace.transform);
    }
    void SyncStation()
    {
        if(!motor.Road)
        {
            if(roadRoot && roadRoot.activeSelf)roadRoot.SetActive(false);
            if(!motor.Vale || motor.Garden || motor.WolhaVillage || motor.Temple)return;
            if(!passLight && quests.StationOpen)
            {
                passLight=ValeObject("북쪽 길잡이",new StationArt(Part.Torch));
                passLight.position=World(Yucheon.Pass)+Vector3.up*1.2f;
            }
            if(passLight)passLight.gameObject.SetActive(quests.StationOpen && quests.Station>StationStep.Offer && fight.LanternLit);
            return;
        }
        if(!roadRoot)BuildStation();
        if(!roadRoot.activeSelf)roadRoot.SetActive(true);
        float t=Time.time;
        bool visible=quests.Station>=StationStep.Father;
        stationHouse.gameObject.SetActive(visible);
        boundMan.gameObject.SetActive(visible);
        if(visible)
        {
            bool speaks=Reunion && stationLines[verse].who!=HeroName;
            float lift=!Reunion || verse>1?1:verse==0?0:Mathf.SmoothStep(0,1,pageTime/1.3f);
            var tilt=Quaternion.Euler(24-31*lift+Mathf.Sin(t*(speaks?4:1))*1.6f,-3,0);
            fatherFace.PoseChild(t,speaks,.68f,tilt);
            if(Reunion)head.ReunionPose(guide,t,!speaks);
        }
        for(int i=0;i<3;i++)postSeals[i].gameObject.SetActive(fight.LanternLit && (quests.Unbound&(1<<i))==0);
        Vector3 hero=World(motor.Position);
        for(int i=0;i<sentries.Length;i++)
        {
            bool active=i<fight.Mobs.Length && (!fight.General || i!=0) && fight.Mobs[i].Hp>0 && !fight.Veiled;
            var guard=sentries[i];
            guard.gameObject.SetActive(active);
            if(!active)continue;
            var m=fight.Mobs[i];
            FaceVale(guard,World(m.Position)+Vector3.up*(.065f+.038f*Mathf.Sin(3*t+i)),hero,.88f);
            guard.Rotate(m.Splash>0?22:m.Warning>0?-12:0,0,0);
        }
        warhorse.gameObject.SetActive(quests.Station==StationStep.Duel && !fight.Veiled);
        if(!warhorse.gameObject.activeSelf)return;
        var boss=fight.Mobs[0];
        bool rush=fight.General && fight.Charging && (boss.Warning>0 || fight.Gallop>0);
        bool moving=fight.General && (fight.Gallop>0 || boss.Warning<=0 && boss.Ready<=0 && !rush);
        float stride=fight.Gallop>0?42:moving?19:rush?11:2;
        float phase=fight.Time*(fight.Gallop>0?19:10);
        var pos=World(fight.General?boss.Position:Yucheon.Ring);
        pos.y+=.0025f*stride*Mathf.Abs(Mathf.Sin(phase));
        FaceVale(warhorse,pos,rush?pos+World(fight.DashTo-fight.DashFrom):hero,1);
        for(int j=0;j<4;j++)
        {
            float arc=Mathf.Sin(phase+(j==1 || j==2?Mathf.PI:0));
            hips[j].localRotation=Quaternion.Euler(stride*arc,0,0);
            shins[j].localRotation=Quaternion.Euler(Mathf.Max(0,-arc)*stride*(j<2?1:-1),0,0);
        }
        bool swing=fight.General && !fight.Charging;
        float slash=swing && boss.Splash>0?1-boss.Splash/.35f:0;
        float draw=swing && boss.Warning>0?1-boss.Warning/fight.RoadDelay:0;
        glaive.localRotation=slash>0?Quaternion.Euler(92,85-167*slash,0):
            Quaternion.Euler(rush?60:16+70*draw,26+54*draw,-14);
    }
    void StationCamera()
    {
        Vector3 at=World(MistVale.Elder)+Vector3.up*1.34f;
        Vector3 offset=new Vector3(-.46f,.18f,2.14f);
        float fov=35;
        if(stationScene==StationStep.Duel)
        {
            at=World(Yucheon.Ring)+Vector3.up*1.96f;
            offset=new Vector3(-4.58f,-.06f,6.67f);
            fov=41;
        }
        else if(Reunion || stationScene==StationStep.Complete)
        {
            at=World(Yucheon.Father);
            if(verse==0 || verse>=11)
            {
                at+=new Vector3(0,.91f,1);
                offset=new Vector3(3.7f,.33f,1.71f);
                fov=39;
            }
            else if(stationLines[verse].who==HeroName)
            {
                at=World(guide.Face)-Vector3.up*.09f;
                offset=new Vector3(.48f,-.09f,-1.21f);
                fov=32;
            }
            else
            {
                at+=Vector3.up*1.11f;
                offset=new Vector3(.57f,.26f,1.86f);
            }
        }
        cam.transform.position=at+offset;
        cam.transform.LookAt(at);cam.fieldOfView=fov;
    }
}
