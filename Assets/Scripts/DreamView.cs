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
        childSohaFace.YoungSoha();
        for(int i=-1;i<=1;i+=2)
        {
            var foot=WitnessProp("소하의 버선 "+i,new ShrineProps(ShrineProps.Piece.Foot),childSoha);
            foot.localPosition=Vector3.right*(i*.083f);
        }
        seorin=InnkeeperBody.Villager(parent,2);
        seorin.name=Seorin;seorin.MotherSilk();
        seorinFace=hostHead.Villager(seorin.transform,2);
        WitnessProp("어머니의 매화 은비녀",new DreamArt(DreamPart.Pin),seorinFace.transform);
        seorinFace.MotherPortrait();
        BuildDreamWind();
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
        oldGate.gameObject.SetActive(!Recalling && Mathf.Abs(gateEye)>1.7f && (motor.Position.z+541)*gateEye>0);
        float dt=smokeTest?.033f:Time.deltaTime;
        for(int i=0;i<3;i++)
            lostThings[i].gameObject.SetActive(fight.LanternLit && quests.Dream==(DreamStep)(i+1));
        Vector3 plum=World(DreamGarden.Plum);
        plumPetals.position=plum+new Vector3(0,-.26f+.37f*Mathf.Sin(t*.8f),1.97f);
        plumPetals.rotation=Quaternion.Euler(0,t*9,4*Mathf.Sin(t));
        float embrace=!Meeting?0:verse==8?Ease(.12f,1.67f,pageTime):verse==9?1:verse==10?1-Ease(.15f,1.68f,pageTime):0;
        if(guide.Embrace!=embrace)
        {
            guide.Embrace=embrace;
            guide.Pose(motor,fight);
            Upload(playerMesh,guide);
        }
        string voice=DreamTalk?DreamLines[verse].who:"";
        homeScribe.gameObject.SetActive(DeerOffer || Meeting && verse>=16);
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
                float rock=Mathf.Sin(t*1.88f);
                head.ReunionPose(guide,t,voice==HeroName,verse>=11 && verse<=15?.83f:.14f,
                    verse==12?4+rock*2:verse==9?8:verse==14?11:0,
                    verse==8?embrace:verse==12?.84f:0,verse==12?.54f:.8f);
                p=Vector3.Lerp(p,hero+new Vector3(.28f,.045f,-.357f),embrace);
                fade=1-embrace*.47f;
            }
            FaceVale(seorin.transform,p,atTree?hero:child+Vector3.forward*.86f,1.04f);
            bool talk=voice==Seorin;
            seorin.Pose(t,pageTime,talk,talk || Meeting && verse==8,false,dt,true);
            V look=atTree?motor.Position:new V(child.x,0,child.z);
            seorinFace.PoseHost(t,look,talk,Recalling || !Meeting || verse<5 || verse>=11 && verse<=15,seorin,dt);
            if(Meeting)seorinFace.MotherExpression(verse,pageTime);
            seorin.Spirit(t,atTree?fade:0);seorinFace.Spirit(atTree?1:0,1-.2f*embrace);
        }
        bool live=fight.DreamLord && fight.Alive>0;
        bool intro=DreamTalk && dreamScene==DreamStep.Call && verse>=2;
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
        UpdateNightmare(live,t);
        if(!live && !intro)return;
        var boss=live?fight.Mobs[0]:null;
        Vector3 pos=live?World(boss.Position):plum+Vector3.forward;
        float wind=live && boss.Warning>0?1-boss.Warning/fight.WindupTime:0,swing=live?boss.Splash/.35f:0;
        FaceVale(nightLord,pos+Vector3.up*(.16f+.057f*Mathf.Sin(t*2)),intro || fight.BossFilm>0?pos+Vector3.forward:hero,1.91f);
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
            offset=new Vector3(.31f,2.04f,5.92f);
            if(verse==DreamLines.Length-1)
            {
                bool shoes=dreamScene==DreamStep.Shoes,comb=dreamScene==DreamStep.Comb;
                focus=World(quests.DreamTarget(fight))+Vector3.up*(shoes?-.116f:comb?.461f:.112f);
                offset=shoes?new Vector3(.22f,1.02f,.94f):comb?new Vector3(-.37f,1.07f,1.4f):new Vector3(.58f,1.02f,1.89f);
            }
        }
        else if(Meeting)
        {
            string who=DreamLines[verse].who;
            if(who=="서율")
            {
                focus=homeScribe.position+Vector3.up*1.49f;offset=homeScribe.forward*1.91f+Vector3.up*.1f;
            }
            else if(verse==8 || verse==9 || verse==10 || verse==5 || verse==17)
            {
                focus=(World(motor.Position)+seorin.transform.position)*.5f+Vector3.up*1.38f;
                offset=new Vector3(1.72f,.22f,1.17f)*(verse==9?.99f:1.19f);
            }
            else if(who==HeroName)
            {
                focus=head.transform.position-Vector3.up*.129f;
                offset=new Vector3(1.34f,.079f,-.53f);
            }
            else
            {
                focus=seorinFace.transform.position-Vector3.up*.139f;
                offset=new Vector3(-.33f,.062f,verse==0?1.94f:1.52f);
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

    readonly Transform[] dreamMoths=new Transform[18];
    void BuildDreamWind()
    {
        dreamMoths[0]=DreamProp("매화의 꿈",DreamPart.Moth);
        for(int i=1;i<dreamMoths.Length;i++)dreamMoths[i]=Instantiate(dreamMoths[0],gardenRoot.transform);
    }
    void UpdateNightmare(bool live,float clock)
    {
        bool cut=live && fight.Nightmare && fight.BossFilm>0;
        float age=cut?fight.FilmAge:clock;
        float burst=cut?Ease(.58f,1.92f,age):1;
        for(int i=0;i<dreamMoths.Length;i++)
        {
            var wing=dreamMoths[i];
            bool visible=cut || live && fight.Nightmare && i<6 || Meeting && verse>=8 && verse<16 && i<11;
            if(wing.gameObject.activeSelf!=visible)wing.gameObject.SetActive(visible);
            if(!visible)continue;
            float a=i*2.4f+age*(cut?2.69f:.91f);
            float radius=live?(cut?.28f+burst*(1.52f+.34f*(i%4)):1.41f):.56f+.12f*(i%4);
            float y=live?2.23f+burst*1.44f*Mathf.Sin(a*.67f+i):.35f+1.53f*Mathf.Repeat(i*.31f+age*.16f,1);
            Vector3 pivot=live?World(fight.Mobs[0].Position):(seorin.transform.position+World(motor.Position))*.5f;
            wing.position=pivot+new Vector3(radius*Mathf.Sin(a),y,radius*Mathf.Cos(a));
            wing.rotation=Quaternion.Euler(47+26*Mathf.Sin(11*age+i),a*Mathf.Rad2Deg,12);
            wing.localScale=Vector3.one*(cut?1.28f:live?.7f:.29f);
        }
    }
    void NightmareShot()
    {
        bool broken=fight.Nightmare;
        float u=Ease(0,fight.BossCutLength,fight.FilmAge);
        float angle=broken?-.77f+1.26f*u:.49f-.48f*u;
        Vector3 center=nightLord.position+Vector3.up*(broken?2.32f:2.24f);
        float d=broken?4.55f+2.46f*u:7.87f-1.92f*u;
        var ray=new Vector3(Mathf.Sin(angle),0,Mathf.Cos(angle));
        cam.transform.position=center+ray*d+Vector3.up*(broken?1.17f-2*u:.28f-.64f*u);
        cam.transform.LookAt(center+Vector3.Cross(Vector3.up,ray)*(broken?0:d*.219f));
        cam.fieldOfView=43;
    }
    static readonly float[][] dreamBrush={
        new float[]{17,6,1,21,12,5,16,24,3,0,39,.1f},
        new float[]{18,18,2,26,23,4,35,33,.2f},
        new float[]{46,0,.3f,50,7,4,48,41,2},
        new float[]{11,51,1,34,47,4,51,46,3,49,69,2,46,75,.2f},
        new float[]{73,7,.5f,76,11,4,76,29,3,88,28,2,111,26,3},
        new float[]{77,11,1,112,6,4,110,26,2},
        new float[]{94,29,3,93,42,3},
        new float[]{63,45,.4f,82,42,4,115,39,3,126,41,.2f},
        new float[]{88,54,.6f,76,59,4,78,70,3,95,74,4,108,66,3,106,55,3,94,51,.4f,85,55,1},
        new float[]{140,14,.3f,152,13,4,174,9,4,172,21,3,168,31,.2f},
        new float[]{133,39,.2f,150,37,4,181,33,2},
        new float[]{159,38,4,158,58,3,155,72,.3f},
        new float[]{191,2,.3f,196,9,5,194,51,3,192,77,.2f}
    };
}
