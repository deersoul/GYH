using UnityEngine;
using GYH;
using Part=GYH.StationArt.Piece;

public sealed partial class FerryGame
{
    GameObject roadRoot;
    Transform stationHouse,boundMan,passLight,commander,groundBlade;
    Cavalier horse;
    readonly Cavalier[] column=new Cavalier[3];
    readonly Transform[] boots=new Transform[2];
    readonly Transform[] sentries=new Transform[6],postSeals=new Transform[3];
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
        horse=BuildCavalier(roadRoot.transform);
        commander=RoadObject("흑마장군 보행",new StationArt(Part.Commander));
        groundBlade=RoadObject("장군의 대월도",new StationArt(Part.Blade),commander);
        groundBlade.localPosition=new Vector3(.545f,.47f,.441f);
        for(int i=0;i<2;i++)
        {
            boots[i]=RoadObject("장군의 장화 "+i,new StationArt(Part.Leg),commander);
            boots[i].localPosition=new Vector3(i==0?-.193f:.193f,0,0);
        }
        boundMan=RoadObject("검은 도포",new StationArt(Part.Robe));
        boundMan.position=World(Yucheon.Father);
        fatherChains=RoadObject("저승의 사슬",new StationArt(Part.Chains),boundMan);
        fatherFace=hostHead.Father(boundMan,false);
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
        bool visible=quests.Station>=StationStep.Father && !KnotMemory;
        stationHouse.gameObject.SetActive(visible);
        boundMan.gameObject.SetActive(visible);
        if(visible)
        {
            bool speaks=Reunion && stationLines[verse].who!=HeroName;
            float lift=!Reunion || verse>1?1:verse==0?0:Mathf.SmoothStep(0,1,pageTime/1.3f);
            var tilt=Quaternion.Euler(24-31*lift+Mathf.Sin(t*(speaks?4:1))*1.6f,-3,0);
            if(Reunion && (verse==11 || verse==13))
            {
                float nod=Ease(.08f,1.08f,pageTime);
                tilt=Quaternion.Euler(-8+(verse==11?6:11)*nod,-4+nod*5,-3);
                speaks=pageTime>.37f && pageTime<(verse==11?2.85f:5.19f);
            }
            fatherFace.PoseChild(t,speaks,Reunion && verse==11?.39f:.72f,tilt);
            if(Reunion)head.ReunionPose(guide,t,stationLines[verse].who==HeroName && (verse!=Recognise || pageTime>.72f));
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
        PoseGeneral(hero);
        SyncKnot();
    }
    void StationCamera()
    {
        Vector3 at=World(MistVale.Elder)+Vector3.up*1.34f;
        Vector3 offset=new Vector3(-.46f,.18f,2.14f);
        float fov=35;
        if(KnotMemory){KnotCamera();return;}
        if(stationScene==StationStep.Duel)
        {
            at=World(Yucheon.Ring)+Vector3.up*1.96f;
            offset=new Vector3(-4.58f,-.06f,6.67f);
            fov=41;
        }
        else if(Reunion || stationScene==StationStep.Complete)
        {
            at=World(Yucheon.Father);
            if(verse==0 || verse>=ReachChain || verse==BackToStation)
            {
                at+=new Vector3(0,.82f,1);
                offset=new Vector3(3.7f,.33f,1.71f);
                fov=39;
                if(verse==BackToStation)
                {
                    at=World(Yucheon.Father)+new Vector3(0,.535f,.38f);
                    offset=new Vector3(1.47f,.33f,1.16f);
                    fov=34;
                }
            }
            else if(stationLines[verse].who==HeroName)
            {
                at=World(guide.Face)-Vector3.up*.09f;
                offset=new Vector3(.48f,-.09f,verse==Recognise?-.98f-.19f*(1-Ease(0,1.75f,pageTime)):-1.21f);
                fov=32;
            }
            else
            {
                at+=Vector3.up*1.11f;
                at+=Vector3.up*(verse==11 || verse==13?-.061f:.033f);
                offset=verse==11 || verse==13?
                    new Vector3(verse==11?.32f:-.39f,.13f,1.29f+.105f*(1-Ease(0,1.93f,pageTime))):
                    new Vector3(.57f,.26f,1.86f);
            }
        }
        cam.transform.position=at+offset;
        cam.transform.LookAt(at);cam.fieldOfView=fov;
    }
}
