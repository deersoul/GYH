using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    readonly System.Collections.Generic.List<Mesh> valeMeshes=new System.Collections.Generic.List<Mesh>();
    GameObject valeRoot;
    readonly Transform[] props=new Transform[14],copies=new Transform[2];
    InnkeeperBody elderBody;
    GuideHead elderFace,youngFace;
    Transform inkBrush;
    readonly Transform[] volumes=new Transform[3];
    readonly Transform[] youngFeet=new Transform[2];

    Transform ValeObject(string title,Shapes shape)
    {
        valeMeshes.Add(MakeMesh(title,shape,false));
        Transform node=transform.Find(title);
        node.SetParent(valeRoot.transform,false);
        return node;
    }
    void BuildVale()
    {
        valeRoot=new GameObject("안개골");
        valeRoot.transform.SetParent(transform,false);
        ValeObject("대숲과 서낭당",new Ferry(vale:true));
        for(int sign=-1;sign<=1;sign+=2)
        {
            Transform guard=ValeObject("북쪽 길 경비원 "+sign,new PassAgent(sign<0));
            guard.position=World(MistVale.Checkpoint)+Vector3.right*(sign*.615f);
            guard.rotation=Quaternion.Euler(0,sign*7,0);
            guard.localScale=Vector3.one*(sign<0?1.05f:1);
        }
        AddCenser(valeRoot.transform,MistVale.Shrine-new V(0,0,1.26f));
        for(int i=0;i<props.Length;i++)if(i!=9 && i!=4)
            props[i]=ValeObject("안개골 소품 "+i,new ValeProp(i));
        ValeObject("어린 소하의 한복",new ShrineProps(ShrineProps.Piece.Older)).SetParent(props[12],false);
        youngFace=hostHead.Child(props[12],false);
        for(int k=0;k<2;k++)
        {
            youngFeet[k]=ValeObject("어린 소하의 발 "+k,new ShrineProps(ShrineProps.Piece.Foot));
            youngFeet[k].SetParent(props[12],false);
        }
        props[4]=SpiritFigure(valeRoot.transform,Apparition.Judge,out judgeInk);
        inkBrush=ValeObject("판관의 붓",new ValeProp(14));
        inkBrush.SetParent(props[4],false);
        inkBrush.localPosition=new Vector3(.53f,1.068f,.49f);
        volumes[0]=props[5];
        for(int i=1;i<3;i++)volumes[i]=Instantiate(props[5],valeRoot.transform);
        for(int i=0;i<2;i++)copies[i]=Instantiate(props[4],valeRoot.transform);
        elderBody=InnkeeperBody.Create(valeRoot.transform,World(MistVale.Elder));
        elderBody.transform.rotation=Quaternion.identity;
        elderBody.WillowOutfit(3);
        elderFace=GuideHead.CreateHost(valeRoot.transform);
        elderFace.Elder();
        props[7].position=World(MistVale.Ribbon);
        props[8].position=World(MistVale.River);
        props[11].position=World(MistVale.Shrine);
    }
    void PoseElder(float t,float dt)
    {
        if(!motor.Vale || motor.Temple || motor.Road || !elderBody)return;
        bool talk=TempleTalk && templeScene==TempleStep.Offer && templeLines[verse].who=="월령" || StationTalk && stationLines[verse].who=="월령" || LedgerTalk && LedgerLines[verse].who=="월령" || MissingTalk && missingLines[verse].who=="월령";
        PoseResidents(t,dt);
        bool close=(motor.Position-MistVale.Elder).Length<14;
        elderBody.Pose(t,pageTime,talk,talk,false,dt,close);
        elderFace.PoseHost(t,motor.Position,talk,false,elderBody,dt);
    }
    static void FaceVale(Transform node,Vector3 position,Vector3 viewer,float scale)
    {
        Vector3 offset=viewer-position;offset.y=0;
        if(offset.sqrMagnitude<.0001f)offset=Vector3.forward;
        node.SetPositionAndRotation(position,Quaternion.LookRotation(offset));
        node.localScale=Vector3.one*scale;
    }
    bool WardenAppears=>LedgerTalk && reading==LedgerStep.Shard && verse>=2;
    void SyncVale()
    {
        if(!motor.Vale || motor.Garden || motor.WolhaVillage || motor.Temple || motor.Road){if(valeRoot && valeRoot.activeSelf)valeRoot.SetActive(false);return;}
        if(!valeRoot)BuildVale();
        if(!valeRoot.activeSelf)valeRoot.SetActive(true);
        bool lit=fight.LanternLit && !fight.Trial && !WardenAppears;
        bool field=!fight.Trial && !LedgerTalk && !MissingTalk && !StationTalk && !TempleTalk;
        Vector3 hero=World(motor.Position);
        float t=fight.Trial?fight.InkTime:fight.Time;
        elderBody.gameObject.SetActive(lit);
        elderFace.gameObject.SetActive(lit);
        props[6].gameObject.SetActive(lit && (quests.TempleOpen && quests.Temple==TempleStep.Offer || quests.StationOpen && quests.Station==StationStep.Offer || !quests.MissingOpen || quests.Missing==MissingStep.Offer || quests.Missing==MissingStep.Report));
        SyncMissing(lit,field);
        props[7].gameObject.SetActive(lit && quests.Ledger==LedgerStep.Ribbon && !Flashback);
        props[8].gameObject.SetActive(lit && quests.Ledger==LedgerStep.Stocking && fight.Mobs[0].Hp==0 && !Flashback);
        props[11].gameObject.SetActive(lit && quests.Ledger==LedgerStep.Shard && !Flashback);
        for(int i=0;i<4;i++)
        {
            Transform node=props[i];
            bool show=field && fight.Mobs[i].Hp>0;
            node.gameObject.SetActive(show);
            if(!show)continue;
            var m=fight.Mobs[i];
            float raise=i==0?Mathf.Clamp01((6.25f-(motor.Position-m.Position).Length)*.83f):1;
            Vector3 ground=World(m.Position)+Vector3.up*((raise-1)*1.91f+.057f*Mathf.Sin(3*t+i));
            FaceVale(node,ground,hero,i==3?1.04f:.94f);
            node.Rotate(-m.Warning*16,0,0);
        }
        bool rock=field && fight.Mobs[1].Warning>0;
        props[10].gameObject.SetActive(rock);
        if(rock)
        {
            var m=fight.Mobs[1];float u=1-m.Warning/fight.WindupTime;
            props[10].position=Vector3.Lerp(World(m.Position)+Vector3.up*1.8f,World(m.Strike),u)+Vector3.up*(7*u*(1-u));
        }
        props[4].gameObject.SetActive(fight.Trial || WardenAppears);
        for(int i=0;i<volumes.Length;i++)
        {
            var book=volumes[i];
            book.gameObject.SetActive(fight.Sealed);
            if(!fight.Sealed)continue;
            float hit=i==fight.BoundPage?fight.Mobs[1].Flash:0;
            FaceVale(book,World(Encounter.Pages[i])+Vector3.up*(.092f*Mathf.Sin(3*t+i)),hero,1+hit*.39f);
            book.Rotate(-11-65*hit,9*Mathf.Sin(2*t+i),5*Mathf.Cos(t*2+i));
        }
        if(fight.Trial || WardenAppears)
        {
            Vector3 center=World(WardenAppears?MistVale.Shrine:fight.Mobs[0].Position);
            Vector3 viewer=WardenAppears?center+Vector3.forward:hero;
            float rise=WardenAppears && verse==2?Mathf.Clamp01(pageTime):fight.Trial && !fight.LastInk && fight.BossFilm>0?Mathf.SmoothStep(0,1,fight.FilmAge/.89f):1;
            FaceVale(props[4],center+Vector3.up*(.13f*Mathf.Sin(t*2)+.21f-3.6f*(1-rise)),viewer,1.54f);
            var mob=fight.Trial?fight.Mobs[0]:null;
            float wind=mob!=null && mob.Warning>0?1-mob.Warning/fight.WindupTime:0;
            float swipe=mob==null?0:Mathf.Sin(Mathf.PI*mob.Splash/.26f);
            inkBrush.localRotation=Quaternion.Euler(16-49*wind+67*swipe,0,-23+wind*53-68*swipe+(fight.Sealed?49*Mathf.Sin(t*4):0));
            RitualPose(judgeInk,wind,mob==null?0:mob.Splash/.26f,mob==null?0:mob.Flash,fight.Sealed?1:0);
        }
        for(int j=0;j<2;j++)
        {
            copies[j].gameObject.SetActive(fight.Trial && fight.Mirage>0);
            if(!copies[j].gameObject.activeSelf)continue;
            Vector3 p=World(MistVale.Court)+new Vector3(j==0?0:(fight.Mobs[0].Position.x>0?-3:3),.21f+.13f*Mathf.Sin(t*2),j==0?-3:-1);
            FaceVale(copies[j],p,hero,fight.LanternLit?.93f:1.54f);
        }
        props[12].gameObject.SetActive(Flashback);
        props[13].gameObject.SetActive(Flashback && reading==LedgerStep.Shard);
        if(Flashback)
        {
            bool rescue=reading==LedgerStep.Shard,run=reading==LedgerStep.Ribbon;
            float plunge=Mathf.SmoothStep(0,1,pageTime/1.55f);
            float lift=rescue?Mathf.SmoothStep(0,1,(pageTime-1.08f)/1.45f):0;
            float depth=run?0:rescue?1-lift*.81f:plunge;
            float stride=run?Mathf.Sin(10*pageTime):0;
            float travel=run?Mathf.SmoothStep(0,1,pageTime/2.56f):1;
            Vector3 bank=new Vector3(17,.055f,-174);
            Vector3 child=bank+new Vector3(-1.52f+travel*1.22f+1.43f*depth,
                -.55f*depth+.054f*Mathf.Abs(stride)+.024f*Mathf.Sin(4*pageTime),0);
            Transform girl=props[12];
            girl.SetPositionAndRotation(child,Quaternion.Euler(-26*depth,run?67:Mathf.Lerp(67,-61,rescue?1:plunge),stride*4+depth*6));
            youngFace.PoseChild(pageTime,run,depth);
            for(int i=0;i<2;i++)
            {
                float side=i==0?-1:1;
                youngFeet[i].localPosition=new Vector3(.078f*side,.056f*Mathf.Max(0,stride*side),.16f*stride*side);
            }
            if(rescue)
            {
                float reach=Mathf.SmoothStep(0,1,pageTime/1.08f);
                Vector3 palm=girl.TransformPoint(new Vector3(0,.66f,.23f));
                props[13].position=palm-new Vector3(.23f,.262f,0)+new Vector3(-.64f,.94f,0)*(1-reach);
            }
        }
    }
    void LedgerCamera()
    {
        if(!motor.Vale)return;
        Vector3 focus,offset;
        if(Flashback)
        {
            float u=Mathf.SmoothStep(0,1,pageTime/2.55f);
            bool rescue=reading==LedgerStep.Shard;
            focus=props[12].position+Vector3.up*(rescue?.612f:.458f);
            if(rescue)focus+=Vector3.left*.26f;
            offset=new Vector3(-.74f+.89f*u,.85f+.19f*u,(rescue?3.52f:4.48f)-u*.66f);
        }
        else if(WardenAppears)
        {
            focus=World(MistVale.Shrine)+Vector3.up*2.32f;
            offset=new Vector3(-.69f,.13f,4.29f);
        }
        else if(reading>=LedgerStep.Ribbon && reading<=LedgerStep.Trial)
        {
            focus=World(quests.LedgerTarget)+Vector3.up*.28f;
            offset=new Vector3(-.48f,.59f,1.67f);
        }
        else
        {
            focus=World(MistVale.Elder)+Vector3.up*1.35f;
            offset=new Vector3(-.47f,.19f,2.13f);
        }
        cam.transform.position=focus+offset;
        cam.transform.LookAt(focus);cam.fieldOfView=35;
        if(Flashback && feedback)feedback.MemoryRiver(props[12].position,props[12].TransformPoint(new Vector3(0,.66f,.23f)),
            pageTime,reading==LedgerStep.Stocking,reading==LedgerStep.Shard);
    }
    bool EndTrial()
    {
        if(!fight.Trial || fight.State!=ActionState.Cleared)return false;
        SaveBook();
        int hp=fight.Health;
        fight=Encounter.ValeFight(quests.TotalXp,MistVale.Court+new V(1.35f,0,4),hp,false);
        fight.LightLantern(true);
        motor.Facing=motor.Yaw=-.38f;
        RefreshHero();
        Tell("명부지기 처치   ·   월령에게 돌아가세요.");
        return true;
    }
}
