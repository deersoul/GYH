using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    Transform chamber,screenDoor,seatedGirl,mealFull,mealEmpty,fatherDish,cover;
    readonly Transform[] sleeve=new Transform[2],wrist=new Transform[2],fingers=new Transform[2];
    GuideHead supperGirl,supperHost;
    InnkeeperBody seatedHost;
    Material roomInk;
    AudioSource supperScore;
    float supperAge;

    void MixSupper(ref float field,float dt)
    {
        bool returning=AnswerFamily && answerScene==AnswerStep.Father;
        bool play=returning || WitnessTalk && witnessScene==QuestStage.Ready;
        if(play && !supperScore)
        {
            supperScore=TideTrack();
            supperScore.clip=Resources.Load<AudioClip>("FathersBowl");
        }
        if(!supperScore || !supperScore.clip)return;
        if(play)
        {
            field=0;
            score.volume=Mathf.MoveTowards(score.volume,0,dt*.8f);
            if(!supperScore.isPlaying)supperScore.Play();
        }
        supperScore.mute=score.mute;
        float level=!play?0:returning?(verse<WaitingChild?.36f:.71f):RememberSupper?.76f:verse==0?.44f:.55f;
        supperScore.volume=Mathf.MoveTowards(supperScore.volume,level,dt*.52f);
        if(!play && supperScore.volume==0 && supperScore.isPlaying)supperScore.Stop();
    }

    Transform Dish(string title,Mesh m,bool hot)
    {
        var g=new GameObject(title);
        g.transform.SetParent(chamber,false);
        g.AddComponent<MeshFilter>().sharedMesh=m;
        g.AddComponent<MeshRenderer>().sharedMaterial=mealInk;
        g.transform.localScale=Vector3.one*.558f;
        if(hot)
        {
            var wisps=Instantiate(steam,g.transform,false);
            wisps.transform.localRotation=Quaternion.identity;
            wisps.transform.localScale=new Vector3(.51f,.51f,1);
            wisps.SetActive(true);
        }
        return g.transform;
    }
    void PrepareSupper()
    {
        chamber=new GameObject("그날 밤의 주막").transform;
        chamber.SetParent(transform,false);
        chamber.position=new Vector3(0,14,-20);
        roomInk=new Material(Resources.Load<Shader>("InnMemory"));
        Transform SetPiece(SupperArt.Piece part)
        {
            var piece=WitnessProp("주막 "+part,new SupperArt(part),chamber);
            piece.GetComponent<MeshRenderer>().sharedMaterial=roomInk;
            return piece;
        }
        SetPiece(SupperArt.Piece.Room);
        screenDoor=SetPiece(SupperArt.Piece.Door);
        cover=SetPiece(SupperArt.Piece.Cloth);
        SetMeal(2);
        floodProps[2].SetActive(false);
        var food=new RiverFigure().BuildMeal(true);
        var empty=new RiverFigure().BuildMeal(true,true);
        valeMeshes.Add(food);valeMeshes.Add(empty);
        mealFull=Dish("소하 몫",food,true);
        mealEmpty=Dish("빈 죽그릇",empty,false);
        fatherDish=Dish("아버지 몫",food,true);
        seatedGirl=WitnessProp("소하의 저고리",new ShrineProps(ShrineProps.Piece.SeatedSoha),chamber);
        supperGirl=hostHead.Child(seatedGirl,false);
        supperGirl.YoungSoha();
        WitnessProp("매화 비녀",new Remembrance(Remembrance.Part.Flowers),supperGirl.transform);
        WitnessProp("어린 소하의 댕기",new Remembrance(Remembrance.Part.Braid),seatedGirl);
        for(int i=0;i<2;i++)
        {
            sleeve[i]=WitnessProp("색동저고리 "+i,new SupperArt(SupperArt.Piece.Upper),chamber);
            wrist[i]=WitnessProp("끝동 "+i,new SupperArt(SupperArt.Piece.Cuff),chamber);
            fingers[i]=WitnessProp("소하의 손 "+i,new SupperArt(SupperArt.Piece.Hand),chamber);
        }
        seatedHost=InnkeeperBody.Create(chamber,chamber.TransformPoint(.415f,0,-.187f));
        seatedHost.transform.localRotation=Quaternion.Euler(0,-50,0);
        supperHost=GuideHead.CreateHost(chamber);
    }

    // Two-link reach with a low, outward elbow. The palm stops at the rim.
    void Serve(int i,Vector3 palm,Vector3 direction)
    {
        float sign=i==0?-1:1;
        Vector3 a=seatedGirl.localPosition+seatedGirl.localRotation*new Vector3(.119f*sign,.837f,0);
        Vector3 d=palm-a;
        Vector3 pole=Vector3.ProjectOnPlane(new Vector3(sign,-1,-.45f),d).normalized;
        Vector3 b=(a+palm)*.5f+pole*Mathf.Sqrt(Mathf.Max(.0016f,.195f*.195f-d.sqrMagnitude*.25f));
        void Link(Transform piece,Vector3 from,Vector3 to)
        {
            piece.localPosition=from;
            piece.localRotation=Quaternion.LookRotation(to-from);
            piece.localScale=new Vector3(1,1,(to-from).magnitude/.19f);
        }
        Link(sleeve[i],a,b);Link(wrist[i],b,palm);
        fingers[i].localPosition=palm;
        fingers[i].localRotation=Quaternion.LookRotation(direction);
        fingers[i].localScale=new Vector3(-sign,1,1);
    }
    int SupperBeat=>AnswerFlashback?Dozing:verse;
    float SinceLine(int line,float start,float end)
    {
        return SupperBeat<line?0:SupperBeat>line?1:Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,end,pageTime));
    }
    void SupperPose()
    {
        if(!chamber)PrepareSupper();
        float dt=smokeTest?1f/24:Time.deltaTime;
        supperAge+=dt;
        float t=supperAge;
        float push=SinceLine(SetAside,.48f,1.87f);
        float reach=SinceLine(SetAside,0,.46f)-SinceLine(SetAside,2.01f,2.83f);
        float listen=SinceLine(AtDoor,.12f,.59f)-SinceLine(StillWaiting,.21f,1.33f);
        float sleepy=SinceLine(Dozing,.21f,1.05f)-SinceLine(Dozing,1.21f,1.84f);
        float rest=SinceLine(Promise,.18f,2.72f);
        float dawn=SinceLine(Dawn,.34f,3.74f);
        float nod=SinceLine(Promise,.04f,.66f)-SinceLine(Promise,.67f,1.29f);
        screenDoor.localPosition=new Vector3(-.921f+.064f*Mathf.Sin(pageTime*13)*listen*(1-SinceLine(AtDoor,.59f,1.67f)),0,-1.186f);
        roomInk.SetFloat("_Dawn",dawn);
        bool eaten=SupperBeat>=AtDoor;
        mealEmpty.gameObject.SetActive(eaten);
        mealFull.gameObject.SetActive(!eaten);
        mealEmpty.localPosition=mealFull.localPosition=new Vector3(-.294f,.112f,.405f);
        fatherDish.localPosition=new Vector3(.022f+.248f*push,.112f,.344f+.099f*push);
        roomInk.SetVector("_Bowl",new Vector4(-.294f,.405f,fatherDish.localPosition.x,fatherDish.localPosition.z));
        cover.gameObject.SetActive(SupperBeat==Dawn);
        cover.localPosition=fatherDish.localPosition+Vector3.up*.274f;
        fatherDish.GetChild(0).localScale=new Vector3(.5f,.54f,1)*(SupperBeat==Dawn?.37f:1);
        float shortLine=SupperBeat==AtDoor?1.05f:3.28f;
        float word=Mathf.SmoothStep(0,1,pageTime/.29f)*(1-Mathf.SmoothStep(0,1,(pageTime-shortLine)/.48f));
        float voice=word*(.31f+.16f*Mathf.Sin(pageTime*16)+.11f*Mathf.Sin(pageTime*22.3f));
        bool child=witnessReport[SupperBeat].who=="어린 소하";
        float ask=SinceLine(StillWaiting,.78f,1.66f)*(1-rest);
        float lean=reach*7+7*sleepy+8*rest+.61f*Mathf.Sin(1.87f*t);
        Quaternion tilt=Quaternion.Euler(lean,10+reach*12-listen*31+ask*17,-rest*31);
        seatedGirl.localRotation=tilt;
        seatedGirl.localPosition=new Vector3(-.222f+.118f*rest+.055f*reach,.196f+.003f*Mathf.Sin(t*2),0)-tilt*Vector3.up*.58f;
        float look=SupperBeat==SupperStart?11:SupperBeat==SetAside?11-16*SinceLine(SetAside,2.13f,2.96f):4;
        float lids=Mathf.Max(sleepy*.94f,SinceLine(Promise,.1f,1.1f));
        supperGirl.SupperExpression(t,Quaternion.Euler(look-10*listen-22*ask+sleepy*9,11+ask*18-50*listen+13*(SinceLine(SetAside,2,3)-SinceLine(AtDoor,0,.47f)),-3-rest*11),
            .043f*(ask-listen),.047f*(ask-reach),lids,.21f+.63f*ask,SupperBeat==SetAside?32:8,child?voice:0);
        Vector3 right=Vector3.Lerp(new Vector3(-.109f,.29f,.159f),fatherDish.localPosition+new Vector3(-.18f,.225f,-.029f),reach);
        Serve(1,Vector3.Lerp(right,new Vector3(.14f,.28f,.175f),rest),Vector3.Lerp(new Vector3(-.69f,-.24f,.69f),new Vector3(.83f,.11f,.64f),reach));
        Serve(0,new Vector3(-.382f+.174f*rest,.292f,.161f),new Vector3(.73f,-.24f,.69f));
        bool respond=!child && SupperBeat!=Dawn;
        Vector3 touch=seatedGirl.TransformPoint(.014f,1.249f,.005f);
        touch.y+=.011f*Mathf.Sin(3*t);
        touch.z+=.028f*Mathf.Sin(2.1f*t);
        float tuck=SinceLine(Promise,0,1.56f);
        seatedHost.Pose(t,pageTime,respond,false,false,dt,true,1,1,touch,tuck);
        supperHost.transform.position=seatedHost.Head+Vector3.up*.012f;
        supperHost.SeatAtCollar(seatedHost);
        supperHost.SupperExpression(t+.91f,Quaternion.Euler(21+3*nod+5*rest+Mathf.Sin(t*1.45f),-65-10*listen+9*rest,4+rest*5),
            -.023f,-.054f,0,.36f+.46f*rest,23+nod*17,respond?voice:0);
    }

    void SupperShot()
    {
        Vector3 aim,eye;
        float u=Mathf.SmoothStep(0,1,pageTime/4);
        switch(SupperBeat)
        {
            case SetAside:
                aim=new Vector3(-.057f,.338f,.23f);
                eye=new Vector3(.068f+.09f*u,1.02f,1.95f);
                break;
            case AtDoor:
                aim=new Vector3(-.549f,.624f,-.093f);
                eye=new Vector3(-.923f,.79f,1.29f-.084f*u);
                break;
            case StillWaiting:
                aim=new Vector3(.249f,1.036f,-.118f);
                eye=new Vector3(-.609f,1.12f,1.226f-.124f*u);
                break;
            case Dozing:
                aim=new Vector3(-.227f,.64f,.011f);
                eye=new Vector3(.403f,.885f,1.185f-.091f*u);
                break;
            case Promise:
                aim=new Vector3(.052f,.512f,-.038f);
                eye=new Vector3(-.5f,1.17f,2.86f-.078f*u);
                break;
            case Dawn:
                aim=new Vector3(.075f,.41f,.347f);
                eye=new Vector3(.424f,1.27f,1.7f+.41f*u);
                break;
            default:
                aim=new Vector3(.016f,.458f,.1f);
                eye=new Vector3(-.31f,1.19f,3.06f-.12f*u);
                break;
        }
        cam.transform.position=chamber.TransformPoint(eye);
        cam.transform.LookAt(chamber.TransformPoint(aim));
        cam.fieldOfView=36;
    }
    System.Collections.IEnumerator SupperCheck(WaitForEndOfFrame end)
    {
        witnessScene=QuestStage.Ready;verse=0;
        Open(Page.Witness);
        for(int j=0;j<40;j++)UpdateScore();
        if(!supperScore || !supperScore.clip || !supperScore.isPlaying)throw new System.Exception("supper music missing");
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-gyhSupperReel")>=0)
        {
            Time.captureFramerate=24;
            int frame=0;
            int[] seconds={4,4,6,4,5,6,6,6,4,4,5,5,4};
            for(int i=0;i<seconds.Length;i++)
            {
                if(i>0)AdvanceWitnessStory();
                for(int j=0;j<seconds[i]*24;j++)
                {
                    pageTime=j/24f;
                    SyncWitness();WitnessCamera();yield return end;
                    CaptureScene("supperfilm-"+(frame++).ToString("D4"),true);
                }
            }
            Debug.Log("GYH supper: reel "+frame);
            yield break;
        }
        string[] poses={"host","room","push","door","kind","child","sleep","dawn","return","ledger"};
        for(int i=1;i<poses.Length;i++)
        {
            AdvanceWitnessStory();
            if(i==Promise)
            {
                pageTime=1.32f;Follow();yield return end;CaptureScene("supper-rest");
            }
            pageTime=i==SetAside?1.53f:i==Dawn?3.6f:2.96f;
            for(int k=0;k<8;k++)SyncWitness();
            Follow();yield return end;
            CaptureScene("supper-"+poses[i]);
        }
        WitnessInput(true,false);
        if(chamber.gameObject.activeSelf)throw new System.Exception("supper still visible");
        Debug.Log("GYH supper: "+supperScore.clip.name+" "+supperScore.clip.length+"s, memories and exit OK");
    }
}
