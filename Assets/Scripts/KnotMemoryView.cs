using GYH;
using UnityEngine;
public sealed partial class FerryGame
{
    Transform morning;
    GuideHead papa,littleFace;
    readonly Transform[] wrists=new Transform[2],loops=new Transform[2];
    void BuildMorning()
    {
        morning=RoadObject("소하네 집의 아침",new TwoKnots(TwoKnots.Part.Room));
        morning.position=new Vector3(0,0,-312);
        var dad=RoadObject("아버지의 아침",new StationArt(StationArt.Piece.KnotBody),morning);
        papa=hostHead.Father(dad,true);
        RoadObject("흑립을 쓴 아버지",new StationArt(StationArt.Piece.Hat),papa.transform);
        var child=RoadObject("어린 소하의 저고리",new ShrineProps(ShrineProps.Piece.Older),morning);
        child.localPosition=Vector3.forward*.951f;
        littleFace=hostHead.Child(child,false);
        RoadObject("어린 소하의 땋은 머리",new TwoKnots(TwoKnots.Part.Hair),child);
        for(int j=0;j<2;j++)
        {
            int s=j==0?-1:1;
            wrists[j]=RoadObject("아침의 소매 "+j,new TwoKnots(TwoKnots.Part.Arm,s),dad);
            wrists[j].localPosition=new Vector3(s*.307f,.691f,.274f);
            loops[j]=RoadObject("두 번 묶은 댕기 "+j,new TwoKnots(TwoKnots.Part.Loop,s),child);
            loops[j].localPosition=new Vector3(0,.722f,-.386f);
            RoadObject("어린 소하의 꽃신 "+j,new ShrineProps(ShrineProps.Piece.Foot),child).localPosition=Vector3.right*(s*.078f);
        }
    }
    void SyncKnot()
    {
        if(morning)morning.gameObject.SetActive(KnotMemory);
        if(Reunion)
        {
            traveler.SetActive(!KnotMemory);
            head.gameObject.SetActive(!KnotMemory && guide.Sculpted);
        }
        if(!KnotMemory)return;
        if(!morning)BuildMorning();
        bool child=stationLines[verse].who=="어린 소하";
        papa.PoseChild(pageTime,!child,0,Quaternion.Euler(17+Mathf.Sin(pageTime*3)*1.8f,2,-4));
        littleFace.PoseChild(pageTime,child,0,Quaternion.Euler(4,verse==8?32*Ease(0,1,pageTime):7,2));
        for(int j=0;j<2;j++)
        {
            float s=j==0?-1:1;
            float tug=verse<6+j?0:verse>6+j?1:Ease(.13f,1.3f,pageTime);
            float release=verse==8?Ease(.18f,1.62f,pageTime):0;
            float stretch=Mathf.Sin(tug*Mathf.PI);
            wrists[j].localRotation=Quaternion.Euler(release*29-6*stretch,s*(10+6*stretch+release*19),s*stretch*9);
            loops[j].localScale=new Vector3(.14f+tug*.86f+.42f*stretch,.86f+.14f*tug,1);
            loops[j].localRotation=Quaternion.Euler(0,0,s*(18*(1-tug)+2*Mathf.Sin(3*pageTime)));
        }
    }
    void KnotCamera()
    {
        bool detail=verse==6 || verse==7;
        Vector3 target=morning.position+new Vector3(0,detail?.674f:.758f,detail?.568f:.59f);
        var offset=detail?new Vector3(.034f,.276f,-.442f):new Vector3(2.48f,.44f,1.12f);
        cam.nearClipPlane=detail?.18f:.05f;
        cam.transform.position=target+offset*(1-.083f*Ease(0,2.4f,pageTime));
        cam.transform.LookAt(target);
        cam.fieldOfView=detail?43:35;
    }
}
