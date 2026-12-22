using GYH;
using UnityEngine;
using DreamPart=GYH.DreamArt.Part;

public sealed partial class FerryGame
{
    GameObject gardenRoot;
    Transform oldGate,treeScribe,homeScribe,jadeGlow,childSoha,nightLord,mistPool,plumPetals;
    InnkeeperBody seorin;
    GuideHead seorinFace,childSohaFace;
    readonly Transform[] nightmares=new Transform[6],lostThings=new Transform[3],falseMother=new Transform[2];
    readonly Renderer[] dreamCloth=new Renderer[6];
    Material ghostCloth,lordCloth;
    MaterialPropertyBlock dreamPose;
    Transform ScholarAt(Transform parent)
    {
        if(!seoyul)
        {
            if(!templeRoot)BuildTemple();
            BuildNames();templeRoot.SetActive(false);
        }
        return Instantiate(seoyul,parent);
    }
    Transform DreamProp(string title,DreamPart part)
    {
        return WitnessProp(title,new DreamArt(part),gardenRoot.transform);
    }
    void BuildDream()
    {
        gardenRoot=new GameObject("월하마을 옛집");
        var parent=gardenRoot.transform;
        parent.SetParent(transform,false);
        WitnessProp("북쪽 돌담길과 매화 뜰",new Ferry(garden:true),parent);
        oldGate=WitnessProp("옛집 대문",new Ferry(gardenGate:true),parent);
        homeScribe=ScholarAt(parent);
        for(int i=0;i<3;i++)
        {
            lostThings[i]=DreamProp("소하의 "+DreamGarden.Objects[i],(DreamPart)i);
            lostThings[i].position=World(DreamGarden.Memories[i]);
        }
        plumPetals=DreamProp("흩날리는 매화",DreamPart.Petals);
        childSoha=WitnessProp("어린 윤소하",new ShrineProps(ShrineProps.Piece.Older),parent);
        childSohaFace=hostHead.Child(childSoha,false);
        for(int i=-1;i<=1;i+=2)
        {
            var foot=WitnessProp("소하의 버선 "+i,new ShrineProps(ShrineProps.Piece.Foot),childSoha);
            foot.localPosition=Vector3.right*(i*.083f);
        }
        seorin=InnkeeperBody.Villager(parent,2);
        seorin.name=Seorin;seorin.MotherSilk();
        seorinFace=hostHead.Villager(seorin.transform,2);
        WitnessProp("어머니의 매화 은비녀",new DreamArt(DreamPart.Pin),seorinFace.transform);
        mistPool=DreamProp("악몽의 안개",DreamPart.Fog);
        var mesh=new RiverFigure().BuildWanderer(true);
        valeMeshes.Add(mesh);
        ghostCloth=new Material(Resources.Load<Shader>("Wanderer"));
        ghostCloth.SetFloat("_Dream",1);
        lordCloth=new Material(ghostCloth);lordCloth.SetFloat("_Dream",2);
        dreamPose=new MaterialPropertyBlock();
        for(int i=0;i<6;i++)
        {
            var body=nightmares[i]=new GameObject("몽귀").transform;
            body.SetParent(parent,false);
            body.gameObject.AddComponent<MeshFilter>().sharedMesh=mesh;
            var renderer=dreamCloth[i]=body.gameObject.AddComponent<MeshRenderer>();
            renderer.sharedMaterial=ghostCloth;
        }
        nightLord=Instantiate(nightmares[0],parent);
        nightLord.name="식몽귀";nightLord.GetComponent<Renderer>().sharedMaterial=lordCloth;
        WitnessProp("훔친 꿈의 얼굴들",new DreamArt(DreamPart.Crown),nightLord);
        for(int i=0;i<2;i++)
        {
            var echo=falseMother[i]=new GameObject("거짓 어머니").transform;
            echo.SetParent(parent,false);
            var body=InnkeeperBody.Villager(echo,2);
            var face=hostHead.Villager(body.transform,2);
            body.Pose(1,1,true,true,false,.03f,true);body.Spirit(1,.79f);
            face.PoseHost(1,new V(0,0,2),false,true,body,.03f);face.Spirit(.79f);
        }
    }
    void SyncDream()
    {
        float t=Time.time;
        Vector3 hero=World(motor.Position);
        if(motor.WolhaVillage && quests.HasJadeRing)
        {
            if(!treeScribe)
            {
                treeScribe=ScholarAt(wolhaRoot.transform);
                jadeGlow=WitnessProp("옥가락지의 빛",new DreamArt(DreamPart.Ring),wolhaRoot.transform);
            }
            treeScribe.gameObject.SetActive(quests.Dream==DreamStep.Offer);
            FaceVale(treeScribe,World(DreamGarden.Scribe),hero,1.09f);
            jadeGlow.position=World(quests.DreamTarget(fight))+new Vector3(-.43f,1.24f+.065f*Mathf.Sin(t*2),.57f);
            jadeGlow.rotation=Quaternion.Euler(65,t*53,0);
            seoyulInk.SetFloat("_Speaking",DreamTalk && DreamLines[verse].who=="서율"?1:0);
        }
        if(!motor.Garden)
        {
            if(gardenRoot && gardenRoot.activeSelf)gardenRoot.SetActive(false);
            return;
        }
        if(!gardenRoot)BuildDream();
        gardenRoot.SetActive(true);
        float gateEye=motor.Eye.z+541;
        oldGate.gameObject.SetActive(DreamTalk || Mathf.Abs(gateEye)>1.7f && (motor.Position.z+541)*gateEye>0);
        float dt=smokeTest?.033f:Time.deltaTime;
        for(int i=0;i<3;i++)
            lostThings[i].gameObject.SetActive(fight.LanternLit && quests.Dream==(DreamStep)(i+1));
        Vector3 plum=World(DreamGarden.Plum);
        plumPetals.position=plum+new Vector3(0,-.26f+.37f*Mathf.Sin(t*.8f),1.97f);
        plumPetals.rotation=Quaternion.Euler(0,t*9,4*Mathf.Sin(t));
        float embrace=!Meeting?0:verse==7?Mathf.SmoothStep(0,1,pageTime/1.6f):verse==8?1:verse==9?1-Mathf.SmoothStep(0,1,pageTime/1.4f):0;
        if(guide.Embrace!=embrace)
        {
            guide.Embrace=embrace;
            guide.Pose(motor,fight);
            Upload(playerMesh,guide);
        }
        string voice=DreamTalk?DreamLines[verse].who:"";
        homeScribe.gameObject.SetActive(DeerOffer || Meeting && verse>=10);
        seoyulInk.SetFloat("_Speaking",voice=="서율"?1:0);
        FaceVale(homeScribe,DeerOffer?World(quests.SnowTarget):plum+new Vector3(-1.91f,0,.36f),hero,1.08f);
        childSoha.gameObject.SetActive(Recalling);
        bool atTree=quests.Dream==DreamStep.Mother && fight.LanternLit;
        seorin.gameObject.SetActive(Recalling || atTree);
        if(Recalling || atTree)
        {
            Vector3 p=atTree?plum+new Vector3(.37f,.054f,.78f):World(quests.DreamTarget(fight))+new Vector3(.53f,.02f,-.47f);
            Vector3 child=p+new Vector3(-1.06f,0,.26f);
            if(Recalling)
            {
                FaceVale(childSoha,child,p+Vector3.forward*.62f,.94f);
                childSohaFace.PoseChild(t,voice=="어린 소하",.12f,Quaternion.Euler(-13,-11,1));
            }
            float fade=1;
            if(Meeting)
            {
                head.ReunionPose(guide,t,voice==HeroName);
                p=Vector3.Lerp(p,hero+new Vector3(.28f,.045f,-.357f),embrace);
                fade=1-embrace*.35f;
            }
            FaceVale(seorin.transform,p,atTree?hero:child+Vector3.forward*.86f,1.04f);
            bool talk=voice==Seorin;
            seorin.Pose(t,pageTime,talk,talk || Meeting && verse==7,false,dt,true);
            V look=atTree?motor.Position:new V(child.x,0,child.z);
            seorinFace.PoseHost(t,look,talk,true,seorin,dt);
            seorin.Spirit(t,atTree?fade:0);seorinFace.Spirit(atTree?fade:0);
        }
        bool live=fight.DreamLord && fight.Alive>0;
        bool intro=DreamTalk && dreamScene==DreamStep.Call && verse>0;
        nightLord.gameObject.SetActive(intro || live);
        mistPool.gameObject.SetActive(live && fight.InkLeft>0);
        if(live && fight.InkLeft>0)
        {
            mistPool.position=World(fight.InkCenter)+Vector3.up*.049f;
            mistPool.rotation=Quaternion.Euler(0,t*28,0);
        }
        for(int i=0;i<2;i++)
        {
            falseMother[i].gameObject.SetActive(live && fight.Veiled);
            if(live && fight.Veiled)FaceVale(falseMother[i],World(DreamGarden.Court)+new Vector3(i==0?0:fight.Calls==1?3.7f:-3.7f,.1f,-1),hero,1.31f);
        }
        for(int i=0;i<6;i++)
        {
            var figure=nightmares[i];
            bool show=quests.Dream==DreamStep.Hunt && i<fight.Mobs.Length && fight.Mobs[i].Hp>0;
            figure.gameObject.SetActive(show);
            if(!show)continue;
            var g=fight.Mobs[i];
            FaceVale(figure,World(g.Position)+Vector3.up*(.18f+.076f*Mathf.Sin(t*2+i)),hero,1.17f);
            dreamPose.SetVector(HauntId,new Vector4(i,g.Temperament==Encounter.Temper.Chase?1:0,g.Warning>0?1-g.Warning/Encounter.Drowned.Windup:0,g.Splash/.23f));
            dreamCloth[i].SetPropertyBlock(dreamPose);
        }
        if(!live && !intro)return;
        var boss=live?fight.Mobs[0]:null;
        Vector3 pos=live?World(boss.Position):plum+Vector3.forward;
        float wind=live && boss.Warning>0?1-boss.Warning/fight.WindupTime:0,swing=live?boss.Splash/.35f:0;
        FaceVale(nightLord,pos+Vector3.up*(.16f+.057f*Mathf.Sin(t*2)),intro?pos+Vector3.forward:hero,1.91f);
        nightLord.Rotate(12*swing-11*wind-(live?boss.Flash*35:0),0,2*Mathf.Sin(t));
        lordCloth.SetVector(HauntId,new Vector4(0,1,wind,swing));
    }
    void DreamCamera()
    {
        Vector3 focus,offset;
        if(dreamScene==DreamStep.Offer)
        {
            focus=treeScribe.position+Vector3.up*1.48f;
            offset=treeScribe.forward*2.56f+Vector3.up*.18f;
        }
        else if(Recalling)
        {
            focus=World(quests.DreamTarget(fight))+Vector3.up*.65f;
            offset=new Vector3(.37f,1.97f,4.97f);
        }
        else if(Meeting)
        {
            bool scholar=verse==10 || verse==12;
            if(scholar){focus=homeScribe.position+Vector3.up*1.49f;offset=homeScribe.forward*1.91f+Vector3.up*.1f;}
            else
            {
                focus=World(DreamGarden.Plum)+new Vector3(0,1.4f,1.38f);
                offset=verse==7 || verse==8?new Vector3(-2.17f,.37f,-.29f):new Vector3(-2.64f,.44f,-.11f);
                if(verse==0 || verse==2 || verse==14)
                {
                    focus=seorin.transform.position+Vector3.up*1.51f;
                    offset=new Vector3(-.32f,.15f,1.75f);
                }
            }
        }
        else
        {
            focus=World(DreamGarden.Plum)+new Vector3(0,2.37f,1);
            offset=new Vector3(.32f,.32f,5.67f);
        }
        cam.transform.position=focus+offset*(1-.049f*Mathf.SmoothStep(0,1,pageTime/3));
        cam.transform.LookAt(focus);cam.fieldOfView=Recalling?36:39;
    }
}
