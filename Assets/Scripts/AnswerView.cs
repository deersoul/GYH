using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    Transform fatherChains,freedRobe,tyingRobe,arrivalScribe,answerLight,fatherKnot;
    readonly Transform[] shackles=new Transform[3],chainSeals=new Transform[3];
    bool Tying=>AnswerFamily && answerScene==AnswerStep.Father && (verse==KnotVerse || verse==KnotVerse+1);
    void StandForKnot(bool turn)
    {
        motor.Facing=motor.Yaw=turn?0:Mathf.PI;
        motor.Position=Yucheon.Father+new V(0,0,turn?.944f:1.83f);
        RefreshHero();
    }
    void SyncAnswer()
    {
        float t=Time.time;
        bool pier=quests.AnswerOpen && quests.Answer!=AnswerStep.Complete && village && !motor.Vale && !motor.Willow;
        if(pier && !answerLight)
        {
            answerLight=WitnessProp("저승행 나루 등불",new WitnessRelic(false),transform);
            answerLight.localScale=Vector3.one*1.65f;
        }
        if(answerLight)
        {
            answerLight.gameObject.SetActive(pier);
            if(pier)answerLight.position=World(FerryQuests.AnswerPier)+new Vector3(1.21f,1.11f+.057f*Mathf.Sin(2*t),0);
        }
        if((quests.HasFatherKnot || Tying) && !fatherKnot)
            fatherKnot=WitnessProp("아버지의 매듭",new MemoryRibbon(),transform);
        if(fatherKnot)
        {
            fatherKnot.gameObject.SetActive(Tying || quests.HasFatherKnot && (!Talking || AnswerFamily));
            fatherKnot.position=Tying?World(Yucheon.Father)+new Vector3(0,1.18f,.704f):World(guide.Lantern)-Vector3.up*.11f;
            fatherKnot.rotation=Quaternion.Euler(0,Tying?0:motor.Facing*Mathf.Rad2Deg,6*Mathf.Sin(2*t));
            float tug=Tying?Mathf.Sin(Mathf.PI*Mathf.Clamp01(pageTime/1.8f)*2):0;
            fatherKnot.localScale=Tying?new Vector3(.36f+.055f*tug,.36f-.034f*tug,.36f):Vector3.one*.216f;
        }
        if(motor.Road)
        {
            bool meeting=AnswerFamily && answerScene==AnswerStep.Father;
            float fall=quests.FatherFree?1:!meeting || verse==0?0:verse==1?Mathf.Clamp01(pageTime/.96f):1;
            fatherChains.gameObject.SetActive(fall<1);
            fatherChains.localScale=new Vector3(1,Mathf.Max(.03f,1-fall*fall),1);
            bool standing=quests.FatherFree || meeting && verse>=2;
            if(standing && !freedRobe)freedRobe=RoadObject("일어선 아버지",new StationArt(StationArt.Piece.Standing),boundMan);
            if(freedRobe)
            {
                fatherFace.transform.localPosition=new Vector3(0,standing?1.683f:1.223f,.015f);
                freedRobe.gameObject.SetActive(standing && !Tying);
                boundMan.GetComponent<MeshRenderer>().enabled=!standing;
            }
            if(Tying && !tyingRobe)tyingRobe=RoadObject("매듭을 묶는 손",new StationArt(StationArt.Piece.Tying),boundMan);
            if(tyingRobe)tyingRobe.gameObject.SetActive(Tying);
            if(quests.FatherFree && !arrivalScribe)
            {
                if(!seoyul)
                {
                    if(!templeRoot)BuildTemple();
                    BuildNames();templeRoot.SetActive(false);
                }
                arrivalScribe=Instantiate(seoyul,roadRoot.transform);
            }
            if(arrivalScribe)
            {
                arrivalScribe.gameObject.SetActive(quests.FatherFree);
                FaceVale(arrivalScribe,World(FerryQuests.Scribe),World(Yucheon.Father)+Vector3.forward,1.12f);
            }
            if(AnswerFamily)
            {
                string voice=AnswerLines[verse].who;
                float ease=Mathf.SmoothStep(0,1,pageTime/1.65f);
                float breath=Mathf.Sin(Mathf.PI*ease);
                float relief=meeting && verse>=DinnerReply?(verse==DinnerReply?ease:.92f):0;
                float pause=meeting && verse==DinnerReply+1?.68f:.11f;
                float speech=Mathf.SmoothStep(0,1,(pageTime-pause)*6)*Mathf.SmoothStep(1,0,(pageTime-3.2f)*2);
                float dip=meeting && verse==answerFather.Length-1?-12*ease:meeting && (verse==DinnerReply || verse==2)?10*(1-ease):Tying?8:0;
                head.ReunionPose(guide,t,voice==HeroName,relief,dip,Tying?.94f*breath:0,speech);
                float sigh=meeting && (verse==DinnerReply+1 || verse==answerFather.Length-1)?breath:0;
                float pitch=(Tying?15:standing?3:-7)+8*sigh+1.1f*Mathf.Sin(t*2);
                fatherFace.SupperExpression(t,Quaternion.Euler(pitch,meeting?0:-17,-2*relief),
                    0,-.016f,sigh,.72f-.47f*relief,9+30*relief,
                    voice=="소하의 아버지"?speech*Mathf.Abs(Mathf.Sin(t*9.5f)):0);
            }
        }
        if(AnswerTalk && seoyulInk)
            seoyulInk.SetFloat("_Speaking",AnswerLines[verse].who=="서율"?1:0);
        if(!motor.TribunalHall)return;
        if(quests.AnswerOpen)judgement.gameObject.SetActive(quests.Answer==AnswerStep.Submit || quests.Answer==AnswerStep.Writ || quests.Answer==AnswerStep.Mirror);
        for(int i=0;i<3;i++)
        {
            V start=FerryQuests.Shackles[i];
            bool active=quests.Answer==AnswerStep.Chains && (quests.BrokenChains&(1<<i))==0 && fight.Reveals(start);
            if(active && !shackles[i])
            {
                var line=shackles[i]=CourtPiece("유천역으로 이어진 사슬 "+i,TribunalArt.Part.Chain,start);
                Vector3 path=World(Tribunal.Desk-start);
                line.rotation=Quaternion.LookRotation(path);
                line.localScale=new Vector3(.76f,.76f,path.magnitude/12.76f);
                chainSeals[i]=CourtPiece("사슬 봉인 "+i,TribunalArt.Part.Seal,start);
                chainSeals[i].localScale=Vector3.one*.53f;
            }
            if(!shackles[i])continue;
            shackles[i].gameObject.SetActive(active);
            chainSeals[i].gameObject.SetActive(active);
            if(active)chainSeals[i].position=World(start)+Vector3.up*(.11f+.05f*Mathf.Sin(2*t+i));
        }
    }
    void AnswerCamera()
    {
        if(AnswerFlashback){SupperShot();return;}
        Vector3 at,offset;
        float fov=32;
        if(AnswerFamily)
        {
            at=World(Yucheon.Father);
            if(Tying)
            {
                at+=new Vector3(0,1.146f,.55f);
                offset=new Vector3(3.12f,.27f,.76f);
            }
            else if(answerScene==AnswerStep.Father && verse<2)
            {
                if(verse==0)
                {
                    at+=new Vector3(0,.85f,1);
                    offset=new Vector3(3.7f,.33f,1.71f);fov=39;
                }
                else
                {
                    at+=new Vector3(0,.38f,.42f);
                    offset=new Vector3(.91f,.86f,1.08f);fov=38;
                }
            }
            else if(answerScene==AnswerStep.Father && verse==answerFather.Length-1)
            {
                at+=new Vector3(0,1.435f,.462f);
                offset=new Vector3(2.07f,.101f,.187f);
            }
            else if(answerScene==AnswerStep.Father && verse==3)
            {
                at+=new Vector3(0,1.28f,.93f);
                offset=new Vector3(3.38f,.27f,.29f);
            }
            else if(AnswerLines[verse].who==HeroName)
            {
                at=World(guide.Face)-Vector3.up*.09f;
                offset=new Vector3(.48f,-.09f,-1.21f);
            }
            else if(AnswerLines[verse].who=="서율")
            {
                at=World(FerryQuests.Scribe)+Vector3.up*1.584f;
                offset=new Vector3(1.92f,.11f,-1.32f);
            }
            else
            {
                at+=Vector3.up*1.57f;
                offset=new Vector3(.54f,.24f,1.86f);
            }
        }
        else if(motor.TribunalHall)
        {
            bool mirror=answerScene==AnswerStep.Mirror;
            at=new Vector3(0,mirror?3.14f:1.72f,-422.53f);
            offset=mirror?new Vector3(0,.36f,6.24f):new Vector3(1.42f,.94f,6.31f);
            fov=43;
        }
        else
        {
            at=seoyul.position+Vector3.up*1.588f;
            offset=new Vector3(-.64f,.066f,2.17f);
        }
        cam.transform.position=at+offset*(1-.045f*Mathf.SmoothStep(0,1,pageTime/3));
        cam.transform.LookAt(at);cam.fieldOfView=fov;
    }
}
