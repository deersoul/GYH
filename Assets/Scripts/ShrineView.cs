using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    readonly Mesh[] hillMeshes=new Mesh[(int)ShrineProps.Piece.SanR+1];
    readonly GameObject[] lamps=new GameObject[2],children=new GameObject[2];
    readonly GuideHead[] childFaces=new GuideHead[2];
    readonly Transform[,] feet=new Transform[2,2];
    GameObject prints,folded;
    float descent;

    GameObject HillPiece(ShrineProps.Piece kind,V pos)
    {
        string name="Shrine "+kind;
        hillMeshes[(int)kind]=MakeMesh(name,new ShrineProps(kind),false);
        var obj=transform.Find(name).gameObject;
        obj.layer=2;
        obj.transform.position=World(pos);
        return obj;
    }
    void SetupHill()
    {
        prints=HillPiece(ShrineProps.Piece.Tracks,new V());
        folded=HillPiece(ShrineProps.Piece.Boat,Hill.Boat+new V(0,.854f,0));
        lamps[0]=HillPiece(ShrineProps.Piece.Fire,Hill.West);
        lamps[1]=Instantiate(lamps[0],World(Hill.East),Quaternion.identity,transform);
    }
    void SetupChildren()
    {
        var foot=HillPiece(ShrineProps.Piece.Foot,new V());
        var trousers=HillPiece(ShrineProps.Piece.Trousers,new V());
        for(int i=0;i<2;i++)
        {
            var root=children[i]=HillPiece(i==0?ShrineProps.Piece.Older:ShrineProps.Piece.Younger,Hill.Door);
            root.transform.localScale=Vector3.one*(i==0?1.06f:.88f);
            var face=childFaces[i]=hostHead.Child(root.transform,i==1);
            face.gameObject.layer=2;
            if(i==0)Instantiate(floodProps[0],face.transform,false).SetActive(true);
            else HillPiece(ShrineProps.Piece.Cap,new V()).transform.SetParent(face.transform,false);
            for(int k=0;k<2;k++)
            {
                var part=i==0?foot:trousers;
                var shoe=k==0?part:Instantiate(part);
                shoe.transform.SetParent(root.transform,false);
                shoe.transform.localScale=Vector3.one;
                feet[i,k]=shoe.transform;
            }
        }
    }
    static void DisplayHill(GameObject obj,bool visible)
    {
        if(obj.activeSelf!=visible)obj.SetActive(visible);
    }
    void SyncShrine()
    {
        bool active=motor.Willow && (village || fight.EchoFight) && quests.ShrineOpen && page!=Page.Sailing;
        if(!prints)
        {
            if(!active)return;
            SetupHill();
        }
        bool lit=active && fight.LanternLit && (page==Page.Play || ShrineTalk);
        DisplayHill(prints,lit && (quests.Shrine==ShrineStep.Trail || quests.Shrine==ShrineStep.Lamps));
        DisplayHill(folded,lit && quests.Shrine==ShrineStep.Trail && fight.Reveals(Hill.Boat));
        DisplayHill(lamps[0],active && quests.WestLit && !(fight.ShrineDark && fight.FilmAge>=.36f));
        DisplayHill(lamps[1],active && quests.EastLit && !(fight.ShrineDark && fight.FilmAge>=.8f));
        bool show=active && village && quests.Shrine>=ShrineStep.Children;
        motor.ChildrenHome=show && !Carrying && quests.Shrine>=ShrineStep.Report && descent<=0;
        if(show && !children[0])SetupChildren();
        if(!children[0])return;
        for(int i=0;i<2;i++)DisplayHill(children[i],show);
    }
    void AnimateChildren(float time,float dt)
    {
        if(!children[0] || !children[0].activeSelf)return;
        bool waiting=quests.Shrine==ShrineStep.Children;
        if(!waiting)descent=Mathf.Max(0,descent-dt*3.54f);
        for(int i=0;i<2;i++)
        {
            float side=i==0?-1:1;
            float z=waiting?Hill.Door.z:Hill.HomeZ+descent;
            float t=time+i*2.56f;
            float step=descent>0?Mathf.Sin(z*4.2f+i*2):0;
            float home=waiting?0:Mathf.Clamp01((61+Hill.RoadLength-z)/(61+Hill.RoadLength-Hill.HomeZ));
            float x=side*Mathf.Lerp(.36f,Hill.HomeX,home);
            if(!waiting)x+=.32f*Mathf.Sin((z-58)*.4f)*(1-home);
            Vector3 p=World(Hill.Ground(x,z-Hill.RoadLength));
            p.y+=.327f*Mathf.Clamp01((z-Hill.RoadLength-77.72f)/.42f)+Mathf.Abs(step)*.046f+.008f*Mathf.Sin(t*2)+.076f*home;
            float yaw=PaperTalk && paperTarget==PaperPoint.San && i==1?171:180+side*(waiting?12:home*32);
            if(Carrying)
            {
                if(AtFamily)
                {
                    p=ChildOnPier(i);
                    yaw=180+side*(22+32*SiblingLook);
                }
                else
                {
                    V dest=motor.Position+new V(.42f*side,0,-1.12f).Turn(motor.Facing);
                    if(OldPier.BeyondBank(motor.Position))
                    {
                        dest.z=Mathf.Clamp(motor.Position.z+1.1f,28.87f,44.48f);
                        dest.x=OldPier.Center(dest.z)+.31f*side;
                    }
                    else dest=WillowBank.Slide(motor.Position,dest,true,false,motor.PaperPath);
                    p=World(dest)+Vector3.up*.05f;
                    yaw=motor.Facing*Mathf.Rad2Deg;
                    step=Mathf.Sin(motor.Travel*4+i)*Mathf.Clamp01(motor.Speed*.38f);
                    p.y+=Mathf.Abs(step)*.042f;
                }
            }
            children[i].transform.SetPositionAndRotation(p,Quaternion.Euler(0,yaw,step*3));
            childFaces[i].PoseChild(t,SendTalk?Lines[line].who==(i==1?SanName:SisterName):
                PaperTalk?i==1 && paperTarget==PaperPoint.San:i==(sanTalking?1:0) && ShrineTalk && shrineTarget==ShrinePoint.Children,
                AtFamily && SendTalk?Mathf.SmoothStep(0,1,(line-1)*.35f):0,
                AtFamily && SendTalk?(Quaternion?)PierGaze(i,t):null);
            PosePierSleeves(i,t);
            for(int k=0;k<2;k++)
            {
                float sign=k==0?-1:1;
                float lift=.045f*Mathf.Max(0,step*sign);
                if(i==0)feet[i,k].localPosition=new Vector3(.078f*sign,lift,.153f*step*sign);
                else
                {
                    feet[i,k].localPosition=new Vector3(.086f*sign,.546f+lift,0);
                    feet[i,k].localRotation=Quaternion.Euler(22*step*sign,0,0);
                }
            }
        }
    }
    Vector3 ShrineFocus
    {
        get
        {
            switch(shrineTarget)
            {
                case ShrinePoint.Darae:return World(FerryQuests.Survivor)+Vector3.up*1.59f;
                case ShrinePoint.Boat:return World(Hill.Boat)+Vector3.up*1.01f;
                case ShrinePoint.Children:return World(Hill.Door)+Vector3.up*1.39f;
                default:return World(shrineTarget==ShrinePoint.West?Hill.West:Hill.East)+Vector3.up*1.47f;
            }
        }
    }
    void ShrineCamera()
    {
        Vector3 at=ShrineFocus;
        bool kids=shrineTarget==ShrinePoint.Children,boat=shrineTarget==ShrinePoint.Boat;
        if(shrineTarget==ShrinePoint.Darae)
        {
            var rot=Quaternion.Euler(0,162,0);
            cam.transform.position=at+rot*new Vector3(.27f,.07f,2.86f);
            cam.transform.LookAt(at+rot*new Vector3(-.64f,-.32f,0));
        }
        else
        {
            cam.transform.position=at+new Vector3(.15f,boat?.85f:.14f,kids?-3.65f:boat?-2.16f:-2.62f);
            cam.transform.LookAt(at+new Vector3(kids?.89f:boat?.57f:.65f,kids?-.32f:-.13f,0));
        }
        cam.fieldOfView=32;
    }
}
