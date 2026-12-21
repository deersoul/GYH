using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    Transform memoryBow,memoryDoor,memoryFather;
    GuideHead pastFace;

    void SyncForgotten(float t)
    {
        bool scene=Remembering && quests.AtRecollection;
        bool visible=quests.ForgottenOpen && quests.AtRecollection && (scene || fight.Reveals(quests.ForgottenTarget));
        if(!memoryBow && visible)memoryBow=TempleObject("금례의 꽃댕기",new MemoryRibbon(),namesRoot.transform);
        if(memoryBow)memoryBow.gameObject.SetActive(visible);
        bool gate=visible && quests.Forgotten==ForgottenStep.Gate;
        if(gate && !memoryDoor)
        {
            memoryDoor=TempleObject("열두 해 전 귀갓길",new MemoryDoor(),namesRoot.transform);
            memoryDoor.position=new Vector3(0,0,-371.1f);
        }
        if(memoryDoor)memoryDoor.gameObject.SetActive(gate);
        bool father=scene && memoryScene!=ForgottenStep.Well;
        if(father && !memoryFather)
        {
            memoryFather=TempleObject("회상 속 아버지",new StationArt(StationArt.Piece.Robe),namesRoot.transform);
            pastFace=hostHead.Villager(memoryFather,3);
            pastFace.transform.localPosition=new Vector3(0,1.223f,.015f);
            TempleObject("아버지의 갓",new StationArt(StationArt.Piece.Hat),pastFace.transform);
        }
        if(memoryFather)memoryFather.gameObject.SetActive(father);
        if(!visible)return;
        Vector3 at=World(quests.ForgottenTarget);
        if(!scene)
        {
            FaceVale(memoryBow,at+Vector3.up*(1.08f+.066f*Mathf.Sin(2.18f*t)),World(motor.Position),1);
            memoryBow.Rotate(0,0,8*Mathf.Sin(t));
            return;
        }
        Vector3 child=at+(father?new Vector3(.53f,0,.16f):new Vector3(-.09f,0,0));
        nameChild.SetPositionAndRotation(child,Quaternion.Euler(0,father?-47:39,0));
        memoryFace.PoseChild(t,MemoryLines[verse].who=="어린 소하");
        for(int i=0;i<2;i++)memoryFeet[i].localPosition=new Vector3(i==0?-.078f:.078f,0,0);
        if(father)
        {
            memoryFather.SetPositionAndRotation(at+new Vector3(-.54f,0,-.15f),Quaternion.Euler(0,48,0));
            pastFace.PoseChild(t,MemoryLines[verse].who=="아버지",.68f,Quaternion.Euler(9,0,0));
        }
        memoryBow.position=gate?new Vector3(1.33f,1.55f,-370.89f):at+new Vector3(.84f,1.03f,.08f);
        memoryBow.rotation=Quaternion.Euler(0,-8,5*Mathf.Sin(t));
        memoryBow.localScale=Vector3.one*(gate?.86f:.52f);
    }

    void ForgottenCamera()
    {
        Vector3 focus,offset;
        if(memoryScene==ForgottenStep.Offer)
        {
            focus=owners[2].Head-Vector3.up*.16f;
            offset=new Vector3(-.36f,.097f,1.64f);
        }
        else if(memoryScene==ForgottenStep.Report)
        {
            focus=seoyul.position+Vector3.up*1.588f;
            offset=new Vector3(-.64f,.066f,2.17f);
        }
        else if(memoryScene==ForgottenStep.Well)
        {
            focus=nameChild.position+new Vector3(.39f,.88f,0);
            offset=new Vector3(1.08f,.53f,2.94f);
        }
        else
        {
            focus=World(quests.ForgottenTarget)+Vector3.up*.86f;
            offset=new Vector3(.22f,.42f,memoryScene==ForgottenStep.Gate?4.04f:3.52f);
        }
        cam.transform.position=focus+offset;
        cam.transform.LookAt(focus);
        cam.fieldOfView=32;
    }
}
