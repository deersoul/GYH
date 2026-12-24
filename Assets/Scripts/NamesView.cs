using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    GameObject namesRoot;
    Transform seoyul,oblivion,nameChild,shard,lostName;
    Material seoyulInk,oblivionInk;
    readonly Transform[] tablets=new Transform[3],memoryFeet=new Transform[2];
    readonly InnkeeperBody[] owners=new InnkeeperBody[3];
    readonly GuideHead[] ownerHeads=new GuideHead[3];
    GuideHead memoryFace;

    Transform TownFigure(Mesh mesh)
    {
        var node=new GameObject(mesh.name);
        node.transform.SetParent(namesRoot.transform,false);
        valeMeshes.Add(mesh);
        node.AddComponent<MeshFilter>().sharedMesh=mesh;
        node.AddComponent<MeshRenderer>().sharedMaterial=seoyulInk;
        return node.transform;
    }
    void BuildNames()
    {
        namesRoot=new GameObject("이름 없는 마을");
        namesRoot.transform.SetParent(templeRoot.transform,false);
        seoyulInk=new Material(Resources.Load<Shader>("Seoyul"));
        seoyul=TownFigure(new RiverFigure().BuildSeoyul());
        lostName=TempleObject("댕기 속 윤소하 이름패",new ChildTablet(signature),namesRoot.transform);
        shard=TempleObject("빼앗긴 기억",new SoulTablet(1),namesRoot.transform);
        oblivion=TownFigure(new RiverFigure().BuildOblivion());
        oblivionInk=new Material(Resources.Load<Shader>("Oblivion"));
        oblivion.GetComponent<MeshRenderer>().sharedMaterial=oblivionInk;
        for(int i=0;i<3;i++)
        {
            tablets[i]=TempleObject("잃어버린 이름 "+i,new SoulTablet(i),namesRoot.transform);
            int look=i==0?3:i==1?2:1;
            owners[i]=InnkeeperBody.Villager(namesRoot.transform,look);
            var person=owners[i].transform;
            person.name=StillTown.Names[i];
            person.position=World(StillTown.Owners[i]);
            ownerHeads[i]=hostHead.Villager(person,look);
            if(i==2)ownerHeads[i].Elder();
            TempleObject("저승 머리 장식 "+i,new HollowArt(HollowArt.Piece.Hairpiece,look),ownerHeads[i].transform);
        }
        nameChild=TempleObject("기억 속 소하",new ShrineProps(ShrineProps.Piece.Soha),namesRoot.transform);
        memoryFace=hostHead.Child(nameChild,false);
        memoryFace.YoungSoha();
        TempleObject("어린 소하의 색동과 꽃자수",new Remembrance(Remembrance.Part.Dress),nameChild);
        TempleObject("매화 머리 장식",new Remembrance(Remembrance.Part.Flowers),memoryFace.transform);
        TempleObject("세 갈래로 땋은 머리",new Remembrance(Remembrance.Part.Braid),nameChild);
        for(int i=0;i<2;i++)memoryFeet[i]=TempleObject("댕기 소녀의 꽃신 "+i,new ShrineProps(ShrineProps.Piece.Foot),nameChild);
    }
    void SyncNames()
    {
        if(!namesRoot)BuildNames();
        SyncTribunalGate();
        Vector3 hero=World(motor.Position),post=World(StillTown.Seoyul);
        float t=Time.time;
        lostName.gameObject.SetActive(FourthName);
        if(FourthName)
        {
            float fall=Mathf.Clamp01((pageTime-.09f)/.79f);
            float bounce=Mathf.Clamp01((pageTime-.88f)/.32f);
            float y=.027f+1.05f*(1-fall*fall)+.074f*Mathf.Sin(Mathf.PI*bounce);
            lostName.position=World(StillTown.Owners[2])+new Vector3(.056f+.16f*fall,y,.33f+.51f*fall);
            lostName.rotation=Quaternion.Euler(8-98*fall+8*Mathf.Sin(bounce*Mathf.PI),-16+31*fall,-23+17*fall);
        }
        bool talking=NamesTalk && !GrannyHere && nameScene!=NameStep.Restore;
        bool report=Remembering && memoryScene==ForgottenStep.Report;
        FaceVale(seoyul,post,ReadingVerdict || talking || report || (hero-post).sqrMagnitude>19?post+Vector3.forward:hero,1.12f);
        seoyulInk.SetFloat("_Speaking",(ReadingVerdict && VerdictLines[verse].who!=HeroName || talking && nameLines[verse].who!=HeroName || report && MemoryLines[verse].who!=HeroName)?1:0);
        for(int i=0;i<3;i++)
        {
            bool show=!NamesTalk && quests.Names==NameStep.Search && (quests.FoundNames&(1<<i))==0 && fight.Reveals(StillTown.Plates[i]);
            tablets[i].gameObject.SetActive(show);
            if(show)
            {
                FaceVale(tablets[i],World(StillTown.Plates[i])+Vector3.up*(.79f+.079f*Mathf.Sin(t*2+i)),hero,1);
                tablets[i].Rotate(0,0,9*Mathf.Sin(t+i));
            }
            var body=owners[i];
            bool focus=NamesTalk && (nameScene==NameStep.Restore && nameId==i || GrannyHere && i==2);
            focus|=Remembering && memoryScene==ForgottenStep.Offer && i==2;
            Vector3 p=World(StillTown.Owners[i]);
            bool nearby=(hero-p).sqrMagnitude<21;
            body.gameObject.SetActive(!NameMemory && !(Remembering && quests.AtRecollection) && (focus || (hero-p).sqrMagnitude<350));
            if(!body.gameObject.activeSelf)continue;
            Vector3 facing=focus?Vector3.forward:nearby?hero-p:new Vector3(-p.x,0,2);
            if(facing.sqrMagnitude>.001f)body.transform.rotation=Quaternion.LookRotation(facing);
            float dt=Mathf.Max(.001f,Time.deltaTime);
            bool speaks=focus && (Remembering?MemoryLines:nameLines)[verse].who!=HeroName;
            body.Pose(t+i,pageTime,speaks,speaks,false,dt,focus || nearby);
            bool named=(quests.ReturnedNames&(1<<i))!=0 || quests.Names>=NameStep.Report ||
                (focus && nameScene==NameStep.Restore && verse>0);
            // These residents stay visible. Let the lantern change their glow
            // without punching screen-space holes in their skin and hair.
            ownerHeads[i].Spirit(named?0:1, fight.LanternLit?1f:.61f);
            ownerHeads[i].PoseHost(t+i,focus?StillTown.Owners[i]+new V(0,0,3):motor.Position,speaks,
                (quests.ReturnedNames&(1<<i))!=0,body,dt);
        }
        nameChild.gameObject.SetActive(NameMemory || (Remembering && quests.AtRecollection && !BackAtGate));
        SyncForgotten(t);
        if(NameMemory)
        {
            float run=verse==5?Mathf.SmoothStep(0,1,pageTime/2.7f):1;
            float step=run>=1?0:Mathf.Sin(10*pageTime);
            nameChild.SetPositionAndRotation(new Vector3(-2.5f+3.27f*run,.042f*Mathf.Abs(step),-353.9f+run*2.1f),
                Quaternion.Euler(0,54-37*run,step*4));
            memoryFace.PoseChild(pageTime,verse==5);
            for(int i=0;i<2;i++)
            {
                float side=i==0?-1:1;
                memoryFeet[i].localPosition=new Vector3(.078f*side,.056f*Mathf.Max(0,step*side),.16f*step*side);
            }
        }
        shard.gameObject.SetActive(fight.ShowFragment);
        if(fight.ShowFragment)
        {
            FaceVale(shard,World(fight.LostAt)+Vector3.up*(.73f+.083f*Mathf.Sin(t*3)),hero,1.19f);
            shard.Rotate(0,0,13*Mathf.Sin(t*2));
        }
        bool awake=fight.Oblivion && fight.Alive>0;
        oblivion.gameObject.SetActive(awake);
        if(awake)
        {
            var m=fight.Mobs[0];
            float crack=fight.Unmasked?(fight.BossFilm>0?Ease(.89f,1.53f,fight.FilmAge):1):0;
            oblivionInk.SetFloat("_Fracture",crack);
            oblivionInk.SetFloat("_Veil",fight.Shrouded && fight.BossFilm<=0?1:0);
            float gather=m.Warning>0?Mathf.SmoothStep(0,1,(fight.WindupTime-m.Warning)*1.45f):0;
            float release=Mathf.Clamp01(m.Splash/.32f);
            gather+=Mathf.SmoothStep(0,1,(release-.73f)*3.71f);
            float strike=Mathf.SmoothStep(0,1,release)*Mathf.Sin(Mathf.PI*release);
            oblivionInk.SetVector("_Rite",new Vector4(gather,strike,m.Flash,t));
            float rise=.235f+.067f*Mathf.Sin(t*2.3f)+.083f*gather-.072f*strike;
            FaceVale(oblivion,World(m.Position)+Vector3.up*rise,hero,1.39f+.094f*crack);
            oblivion.Rotate(12*strike-5*gather-32*m.Flash,0,2*Mathf.Sin(t));
        }
    }

    void NamesCamera()
    {
        Vector3 focus,offset;
        float lens=32;
        if(FourthName)
        {
            float u=Ease(.51f,1.68f,pageTime);
            focus=lostName.position+new Vector3(0,0,.123f*u);
            offset=Vector3.Lerp(new Vector3(-.36f,.27f,1.7f),new Vector3(.03f,1.21f,.42f),u);
            lens=37;
        }
        else if(NameMemory)
        {
            focus=nameChild.position+Vector3.up*.88f;
            offset=new Vector3(1.14f,.27f,2.29f);
            lens=38;
        }
        else if(GrannyHere || nameScene==NameStep.Restore)
        {
            focus=owners[GrannyHere?2:nameId].Head-Vector3.up*.16f;
            offset=new Vector3(-.36f,.097f,1.64f);
        }
        else
        {
            focus=seoyul.position+Vector3.up*1.584f;
            offset=new Vector3(-.668f,.062f,1.764f);
        }
        cam.transform.position=focus+offset;
        cam.transform.LookAt(focus);
        cam.fieldOfView=lens;
    }
}
