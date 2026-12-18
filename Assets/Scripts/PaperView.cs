using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    readonly Mesh[] pierMeshes=new Mesh[3];
    Transform oldDock,waterway,token,letterBoat,lostChild;
    GuideHead lostFace;
    Material currentInk,childInk;
    Transform PierPart(Ferry.RiverPiece part)
    {
        string name="Paper "+part;
        pierMeshes[(int)part]=MakeMesh(name,new Ferry(part),false);
        var node=transform.Find(name);
        node.gameObject.layer=2;
        return node;
    }
    void SetupPaper()
    {
        oldDock=PierPart(Ferry.RiverPiece.Deck);
        waterway=PierPart(Ferry.RiverPiece.Waterway);
        token=PierPart(Ferry.RiverPiece.Token);
        currentInk=new Material(Resources.Load<Shader>("PaperCurrent"));
        waterway.GetComponent<MeshRenderer>().sharedMaterial=currentInk;
        letterBoat=Instantiate(folded.transform,transform);
        // Share the existing child meshes without duplicating the face rig.
        lostChild=new GameObject("별이").transform;
        lostChild.SetParent(transform,false);
        lostChild.gameObject.layer=2;
        lostChild.gameObject.AddComponent<MeshFilter>().sharedMesh=hillMeshes[(int)ShrineProps.Piece.Older];
        childInk=new Material(currentInk);
        childInk.SetFloat("_Child",1);
        lostChild.gameObject.AddComponent<MeshRenderer>().sharedMaterial=childInk;
        for(int i=0;i<2;i++)
        {
            var foot=Instantiate(feet[0,i],lostChild);
            foot.GetComponent<MeshRenderer>().sharedMaterial=childInk;
            foot.localPosition=new Vector3(i==0?-.078f:.078f,0,0);
        }
        lostFace=hostHead.Child(lostChild,false);
        lostFace.gameObject.layer=2;
        lostFace.Spirit(1);
        lostChild.localScale=Vector3.one*.91f;
    }
    void ReleasePaper()
    {
        foreach(var mesh in pierMeshes)Destroy(mesh);
        Destroy(currentInk);Destroy(childInk);
    }
    void SyncPaper()
    {
        bool active=village && motor.Willow && quests.PaperOpen && page!=Page.Sailing;
        bool lit=active && fight.LanternLit;
        motor.PaperPath=lit && quests.Paper>=PaperStep.Crossing;
        if(!oldDock)
        {
            if(!active)return;
            SetupPaper();
        }
        bool visible=motor.PaperPath && !portrait && !inspectKeeper;
        DisplayHill(oldDock.gameObject,visible);
        DisplayHill(waterway.gameObject,visible);
        DisplayHill(token.gameObject,visible && quests.Paper==PaperStep.Tag);
        bool child=visible && quests.Paper<=PaperStep.Farewell && fight.Reveals(OldPier.Child);
        DisplayHill(lostChild.gameObject,child);
        bool boat=lit && quests.Paper>=PaperStep.Launch && quests.Paper<PaperStep.Complete;
        DisplayHill(letterBoat.gameObject,boat);
        if(!lit)return;
        float t=fight.Time+(PaperTalk?pageTime:0);
        currentInk.SetFloat("_Clock",t);
        bool back=quests.Paper==PaperStep.Report;
        currentInk.SetFloat("_Direction",back?-1:1);
        if(child)
        {
            lostChild.position=World(OldPier.Child)+Vector3.up*(.147f+.047f*Mathf.Sin(t*2));
            lostFace.PoseChild(t,PaperTalk && paperTarget==PaperPoint.Child);
        }
        if(token.gameObject.activeSelf)
        {
            token.position=World(OldPier.Tag)+new Vector3(.314f,1.18f,.068f);
            token.rotation=Quaternion.Euler(0,18+Mathf.Sin(t)*11,Mathf.Sin(t*3)*6);
        }
        if(!boat)return;
        float z=quests.Paper==PaperStep.Launch?44.08f:Mathf.Clamp(motor.Position.z+(back?3.1f:-3.1f),28.34f,44.08f);
        float x=OldPier.Center(z);
        letterBoat.SetPositionAndRotation(new Vector3(x,.17f+.041f*Mathf.Sin(3*t),z),
            Quaternion.Euler(0,quests.Paper==PaperStep.Launch?10:62+Mathf.Sin(t)*8,Mathf.Sin(t*2)*6));
    }
    Vector3 PaperFocus
    {
        get
        {
            if(paperTarget==PaperPoint.San)return World(OldPier.San)+Vector3.up*1.01f;
            if(paperTarget==PaperPoint.Post)return token.position;
            if(paperTarget==PaperPoint.Boat)return letterBoat.position+Vector3.up*.14f;
            return lostChild.position+Vector3.up*.97f;
        }
    }
    void PaperCamera()
    {
        bool san=paperTarget==PaperPoint.San,boat=paperTarget==PaperPoint.Boat;
        float z=boat?2.08f:paperTarget==PaperPoint.Post?1.65f:2.71f;
        var rot=Quaternion.Euler(0,san?168:boat?0:12,0);
        cam.transform.position=PaperFocus+rot*new Vector3(0,boat?.91f:.079f,z);
        cam.transform.LookAt(PaperFocus+rot*new Vector3(-.254f*z,boat?0:-.182f,0));
        cam.fieldOfView=32;
    }
}
