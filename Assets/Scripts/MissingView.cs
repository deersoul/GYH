using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    readonly Transform[] townsfolk=new Transform[6],roots=new Transform[3],lost=new Transform[5],
        hoofPath=new Transform[Hollow.Trail.Length-1];
    readonly GuideHead[] townHeads=new GuideHead[6];
    static readonly V[] safeSpots={new V(-3,0,-157),new V(3,0,-151),new V(8,0,-151),new V(-6.68f,0,-155)};
    Transform strawShoe,blackCharm;
    void BuildMissing()
    {
        ValeObject("안개골 돌탑과 길등",new HollowArt(HollowArt.Piece.Stones));
        strawShoe=ValeObject("벗겨진 짚신",new HollowArt(HollowArt.Piece.Shoe));
        strawShoe.position=World(Hollow.Shoe);
        blackCharm=ValeObject("역참 지도",new HollowArt(HollowArt.Piece.Map));
        for(int i=0;i<hoofPath.Length;i++)
            hoofPath[i]=ValeObject("말발굽 "+i,new HollowArt(HollowArt.Piece.Trail,i));
        for(int i=0;i<lost.Length;i++)
            lost[i]=i==0?ValeObject("길 잃은 망자",new ValeProp(9)):Instantiate(lost[0],valeRoot.transform);
        for(int i=0;i<townsfolk.Length;i++)
        {
            var body=townsfolk[i]=ValeObject("안개골 주민 "+Hollow.Names[i],new HollowArt(HollowArt.Piece.Resident,i));
            bool man=i==0 || i==3;
            body.localScale=Vector3.one*(man?1.066f:i==5?.91f:1);
            var face=townHeads[i]=hostHead.Child(body,man);
            face.transform.localPosition=Vector3.up*1.521f;
            if(man)
            {
                Transform cap=ValeObject("머리쓰개 "+i,new ShrineProps(ShrineProps.Piece.Cap));
                cap.SetParent(face.transform,false);
            }
        }
        for(int i=0;i<roots.Length;i++)
        {
            roots[i]=ValeObject("발목의 봉인 "+i,new HollowArt(HollowArt.Piece.Knot));
            roots[i].position=World(Hollow.Captives[i]);
        }
    }
    void PoseResidents(float t)
    {
        if(!townsfolk[0])return;
        for(int i=0;i<townHeads.Length;i++)
        {
            if(!townsfolk[i].gameObject.activeInHierarchy)continue;
            bool speaking=MissingTalk && missingLines[verse].who==Hollow.Names[i];
            bool trapped=i==5?quests.Missing<MissingStep.Report:i>1 && (quests.Freed&(1<<(i-2)))==0;
            townHeads[i].PoseChild(t+i*1.61f,speaking,trapped?.94f:quests.Missing>=MissingStep.Report?.1f:.51f);
        }
    }
    void SyncMissing(bool lit,bool field)
    {
        if(!townsfolk[0])
        {
            if(!quests.MissingOpen)return;
            BuildMissing();
        }
        var step=quests.Missing;
        bool visible=quests.MissingOpen && !LedgerTalk;
        strawShoe.gameObject.SetActive(visible && lit && step==MissingStep.Shoe);
        for(int i=0;i<hoofPath.Length;i++)
            hoofPath[i].gameObject.SetActive(visible && lit && step==MissingStep.Trail && i<=quests.Hooves && i>=quests.Hooves-1);
        Vector3 player=World(motor.Position);
        for(int i=0;i<lost.Length;i++)
        {
            int id=i+Hollow.First;
            bool alive=field && fight.Mobs.Length>id && fight.Mobs[id].Hp>0;
            lost[i].gameObject.SetActive(alive);
            if(!alive)continue;
            var m=fight.Mobs[id];
            FaceVale(lost[i],World(m.Position)+Vector3.up*(.07f+.056f*Mathf.Sin(3*fight.Time+i)),player,i==4?1.12f:.96f);
            lost[i].Rotate(-18*m.Warning,0,0);
        }
        for(int i=0;i<townsfolk.Length;i++)
        {
            bool rescued=i>=2 && (i==5?step>=MissingStep.Report:(quests.Freed&(1<<(i-2)))!=0);
            V p=i==0?Hollow.Brother:i==1?Hollow.Witness:rescued?safeSpots[i-2]:i==5?Hollow.Sister:Hollow.Captives[i-2];
            bool show=visible && (i<2 || rescued || (i==5?step==MissingStep.Sister:step>=MissingStep.Trail && quests.Hooves>=4))
                && ((motor.Position-p).Length<13 || MissingTalk);
            if(i>=2 && i<=4)roots[i-2].gameObject.SetActive(show && !rescued && lit);
            Transform body=townsfolk[i];
            body.gameObject.SetActive(show);
            if(!show)continue;
            body.position=World(p);
            body.rotation=MissingTalk && conversation==MissingStep.Report && verse<3?Quaternion.Euler(0,i==0?-39:i==5?38:0,0):Quaternion.identity;
            if(!MissingTalk && (motor.Position-p).Length<4.3f && (motor.Position-p).Length>.3f)
                body.rotation=Quaternion.LookRotation(player-body.position);
        }
        bool reveal=MissingTalk && conversation==MissingStep.Sister && (verse==3 || verse==4);
        blackCharm.gameObject.SetActive(lit && step==MissingStep.Sister && townsfolk[5].gameObject.activeSelf &&
            (!MissingTalk || verse<=4));
        if(blackCharm.parent!=townsfolk[5])blackCharm.SetParent(townsfolk[5],false);
        blackCharm.localRotation=Quaternion.Euler(0,180,0);
        blackCharm.localPosition=new Vector3(0,1.13f,reveal && verse==4?-.55f:-.236f);
    }
    void MissingCamera()
    {
        string who=missingLines[verse].who;
        Vector3 target=World(MistVale.Elder)+Vector3.up*1.33f;
        Vector3 offset=new Vector3(-.35f,.18f,2.16f);
        if(conversation==MissingStep.Shoe)
        {
            target=strawShoe.position-Vector3.up*.066f;
            offset=new Vector3(.71f,.94f,.85f);
        }
        else if(conversation==MissingStep.Sister && (verse==3 || verse==4))
        {
            target=blackCharm.position-Vector3.up*.103f;
            offset=new Vector3(.24f,.14f,verse==3?-1.61f:-1.21f);
        }
        else if(who!="월령")
        {
            int i=conversation==MissingStep.Witness?1:conversation==MissingStep.Rescue?resident+2:
                conversation==MissingStep.Sister || who=="순이"?5:0;
            var body=townsfolk[i];
            target=body.position+Vector3.up*(body.localScale.y*1.31f);
            if(conversation==MissingStep.Report && verse<3)
            {
                target=(townsfolk[0].position+townsfolk[5].position)*.5f+Vector3.up*1.29f;
                offset=new Vector3(-.17f,.2f,2.86f);
            }
        }
        cam.transform.position=target+offset;
        cam.transform.LookAt(target);cam.fieldOfView=35;
    }
}
