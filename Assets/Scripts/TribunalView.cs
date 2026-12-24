using GYH;
using UnityEngine;
using Piece=GYH.TribunalArt.Part;

public sealed partial class FerryGame
{
    GameObject tribunalRoot;
    Transform returnGate,justiceGate,archiveSeal,judgement,judge,clerk,ironTrail,ironThorns;
    Transform petitionFather;
    GuideHead petitionFace;
    Material sentenceInk,tribunalInk;
    readonly Transform[] jailers=new Transform[Tribunal.Watch.Length];
    void SyncTribunalGate()
    {
        bool open=quests.VerdictOpen && quests.Verdict!=VerdictStep.Offer;
        if(open && !justiceGate)
        {
            justiceGate=TempleObject("재판소 정문",new TribunalArt(Piece.Gate),namesRoot.transform);
            justiceGate.position=World(Tribunal.Gate)-Vector3.forward*1.91f;
        }
        if(justiceGate)justiceGate.gameObject.SetActive(open);
    }
    Transform CourtPiece(string title,Piece part,V p)
    {
        var node=TempleObject(title,new TribunalArt(part),tribunalRoot.transform);
        node.position=World(p);return node;
    }
    void BuildTribunal()
    {
        if(!namesRoot)BuildNames();
        namesRoot.SetActive(false);
        tribunalRoot=new GameObject("저승 재판소");
        tribunalRoot.transform.SetParent(templeRoot.transform,false);
        var court=TempleObject("기록고와 판결대",new Ferry(tribunal:true),tribunalRoot.transform);
        tribunalInk=new Material(Resources.Load<Shader>("Tribunal"));
        tribunalInk.SetTexture("_Atlas",ink.GetTexture("_Atlas"));
        court.GetComponent<MeshRenderer>().sharedMaterial=tribunalInk;
        if(smokeTest)Debug.Log("GYH tribunal vertices "+court.GetComponent<MeshFilter>().sharedMesh.vertexCount);
        DecorateCourt();
        returnGate=CourtPiece("마을로 가는 문",Piece.Gate,Tribunal.Exit+new V(0,0,1.25f));
        returnGate.localRotation=Quaternion.Euler(0,180,0);
        archiveSeal=CourtPiece("기록고 봉인",Piece.Seal,Tribunal.Seal);
        judgement=CourtPiece("아버지의 판결문",Piece.Scroll,Tribunal.Desk);
        judge=new GameObject("형벌지기").transform;
        judge.SetParent(tribunalRoot.transform,false);
        var sentencer=new RiverFigure().BuildSentencer();
        valeMeshes.Add(sentencer);
        judge.gameObject.AddComponent<MeshFilter>().sharedMesh=sentencer;
        sentenceInk=new Material(Resources.Load<Shader>("Sentencer"));
        judge.gameObject.AddComponent<MeshRenderer>().sharedMaterial=sentenceInk;
        if(smokeTest)Debug.Log("GYH sentencer vertices "+sentencer.vertexCount);
        ironTrail=CourtPiece("형벌의 사슬",Piece.Chain,Tribunal.Arena);
        ironThorns=CourtPiece("형벌의 가시",Piece.Spikes,Tribunal.Arena);
        jailers[0]=CourtPiece("옥졸귀",Piece.Jailer,Tribunal.Watch[0]);
        for(int i=1;i<jailers.Length;i++)jailers[i]=Instantiate(jailers[0],tribunalRoot.transform);
        clerk=Instantiate(seoyul,tribunalRoot.transform);
        petitionFather=TempleObject("판결을 받은 날",new StationArt(StationArt.Piece.Robe),tribunalRoot.transform);
        petitionFace=hostHead.Father(petitionFather,true);
        TempleObject("아버지의 갓",new StationArt(StationArt.Piece.Hat),petitionFace.transform);
        petitionFather.SetPositionAndRotation(World(Tribunal.Arena)+new Vector3(-1.28f,0,-3.56f),Quaternion.Euler(0,158,0));
    }
    void SyncTribunal()
    {
        if(!tribunalRoot)BuildTribunal();
        float t=Time.time;
        Vector3 hero=World(motor.Position);
        tribunalInk.SetVector("_Bearer",new Vector4(hero.x,hero.y,hero.z,fight.LanternLit?1:0));
        SyncDecrees(hero,t);
        VerdictStep step=quests.Verdict;
        returnGate.gameObject.SetActive(motor.Eye.z< -395.25f);
        archiveSeal.gameObject.SetActive(step==VerdictStep.Archive && fight.Reveals(Tribunal.Seal));
        archiveSeal.position=World(Tribunal.Seal)+Vector3.up*(.135f+.07f*Mathf.Sin(t*2));
        petitionFather.gameObject.SetActive(FathersPlea);
        if(FathersPlea)
        {
            float bow=verse==Petition?1-Ease(.21f,1.78f,pageTime):Ease(.52f,2.84f,pageTime);
            petitionFace.PoseChild(t,pageTime<2.55f,.78f,Quaternion.Euler(-3+bow*10,8,1),verse==Petition?0:bow*.65f);
        }
        judgement.gameObject.SetActive(step==VerdictStep.Scroll);
        clerk.gameObject.SetActive(step==VerdictStep.Archive || step>=VerdictStep.Scroll && (!quests.AnswerOpen || quests.Answer>AnswerStep.Offer && quests.Answer<=AnswerStep.Mirror));
        Vector3 witness=step==VerdictStep.Archive?new Vector3(2.03f,0,-401.45f):new Vector3(-2.12f,0,-421.48f);
        FaceVale(clerk,witness,ReadingVerdict?witness+Vector3.forward:hero,1.12f);
        seoyulInk.SetFloat("_Speaking",ReadingVerdict && VerdictLines[verse].who=="서율"?1:0);
        for(int i=0;i<jailers.Length;i++)
        {
            Transform node=jailers[i];
            bool alive=fight.Jailers && i<fight.Mobs.Length && fight.Mobs[i].Hp>0;
            node.gameObject.SetActive(alive);
            if(!alive)continue;
            var guard=fight.Mobs[i];
            Vector3 foot=World(guard.Position)+Vector3.up*(.025f+.048f*Mathf.Sin(i+2*t));
            FaceVale(node,foot,hero,.91f);
            node.Rotate(-guard.Warning*9+guard.Splash*65-55*guard.Flash,0,2*Mathf.Sin(i+t));
        }
        judge.gameObject.SetActive(step==VerdictStep.Challenge);
        ironTrail.gameObject.SetActive(fight.Sentencer && fight.Chains && fight.Mobs[0].Splash>0);
        ironThorns.gameObject.SetActive(fight.Sentencer && !fight.Chains && fight.Mobs[0].Splash>0);
        if(step!=VerdictStep.Challenge)return;
        var m=fight.Sentencer?fight.Mobs[0]:null;
        float charge=m!=null && m.Warning>0?1-m.Warning/fight.WindupTime:0;
        float impact=m==null?0:Mathf.Sin(Mathf.PI*m.Splash/.39f);
        Vector3 pos=World(m==null?Tribunal.Arena-new V(0,0,1.8f):m.Position)+Vector3.up*(.133f+.071f*Mathf.Sin(t*2));
        Vector3 look=m==null?pos+Vector3.forward:m.Warning>0 || m.Splash>0?World(m.Strike):hero;
        if(fight.BossFilm>0)
        {
            look=pos+Vector3.forward;
            float age=fight.FilmAge;
            if(fight.Wrath)
            {
                charge=Ease(0,.89f,age)*(1-Ease(.93f,1.34f,age));
                impact=Mathf.Sin(Ease(.94f,1.95f,age)*Mathf.PI);
                pos.y+=.54f*impact;
            }
            else pos.y+=1.4f*(1-Ease(0,1.54f,age));
        }
        FaceVale(judge,pos,look,1.63f);
        judge.Rotate(-charge*8+impact*13-(m==null?0:m.Flash*46),0,1.4f*Mathf.Sin(t));
        // Follow through after the telegraph without snapping the raised hand down.
        float held=m==null?0:Mathf.SmoothStep(0,1,(m.Splash-.21f)/.18f);
        sentenceInk.SetVector("_Rite",new Vector4(charge+held,impact,m==null?0:m.Flash,t));
        sentenceInk.SetFloat("_Lash",fight.Chains?1:0);
        sentenceInk.SetFloat("_Wrath",CourtWrath);
        sentenceInk.SetFloat("_Speaking",ReadingVerdict && VerdictLines[verse].who=="형벌지기"?1:0);
        if(m==null || m.Splash<=0)return;
        if(fight.Chains)
        {
            ironTrail.SetPositionAndRotation(World(fight.ChainOrigin)+Vector3.up*(.37f+impact*.21f),Quaternion.LookRotation(World(fight.ChainAxis)));
            ironTrail.localScale=new Vector3(1.53f,1.53f,Mathf.Clamp01((.39f-m.Splash)*16));
        }
        else
        {
            ironThorns.position=World(m.Strike);
            ironThorns.localScale=new Vector3(1,impact,1);
        }
    }
}
