using System;
using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using GYH;

// Blender mesh, normals, UVs, per-vertex material and sparse shape keys.
// See tools/guide_head.py for the corresponding exporter.
sealed class GuideHead : MonoBehaviour
{
    SkinnedMeshRenderer skin;
    Material material;
    Mesh mesh;
    public Mesh RestMesh {get {return mesh;}}
    int half, blink, focus, smile, pain;

    static Vector3 ReadVector(BinaryReader data)
    {
        return new Vector3(data.ReadSingle(),data.ReadSingle(),data.ReadSingle());
    }
    int Shape(string key)
    {
        int index=mesh.GetBlendShapeIndex(key);
        if(index<0) throw new InvalidDataException("Missing head shape "+key);
        return index;
    }
    const int Batch=Guide.StrandCount*Guide.StrandRows/3;
    readonly Vector4[] strands=new Vector4[Batch];
    static readonly int[] batches={Shader.PropertyToID("_Locks0"),Shader.PropertyToID("_Locks1"),Shader.PropertyToID("_Locks2")};
    void Load(TextAsset asset,Guide guide)
    {
        using(var stream=new MemoryStream(asset.bytes))
        using(var data=new BinaryReader(stream))
        {
            if(new string(data.ReadChars(4))!="GH01") throw new InvalidDataException("Guide head format");
            int count=data.ReadInt32(), indexCount=data.ReadInt32(), shapes=data.ReadInt32();
            var vertices=new Vector3[count];
            var normals=new Vector3[count];
            var uv=new Vector3[count];
            for(int i=0;i<count;i++)
            {
                vertices[i]=ReadVector(data);
                normals[i]=ReadVector(data);
                uv[i]=ReadVector(data);
                if(guide!=null && uv[i].z>=11)
                {
                    Vector3 p=vertices[i];
                    guide.ReadLockVertex((int)uv[i].z-11,uv[i].y,new V(p.x,p.y,p.z));
                }
            }
            if(guide!=null)guide.BindLocks();
            var indices=new int[indexCount];
            for(int i=0;i<indexCount;i++) indices[i]=data.ReadInt32();
            mesh=new Mesh { name=asset.name+" • Blender", indexFormat=count>65535?IndexFormat.UInt32:IndexFormat.UInt16 };
            mesh.vertices=vertices;
            mesh.normals=normals;
            mesh.SetUVs(0,uv);
            mesh.triangles=indices;
            for(int i=0;i<shapes;i++)
            {
                string key=new string(data.ReadChars(16)).TrimEnd('\0');
                int edits=data.ReadInt32();
                var delta=new Vector3[count];
                var dn=new Vector3[count];
                for(int j=0;j<edits;j++)
                {
                    int id=data.ReadInt32();
                    delta[id]=ReadVector(data);
                    dn[id]=ReadVector(data);
                }
                mesh.AddBlendShapeFrame(key,100,delta,dn,null);
            }
            if(stream.Position!=stream.Length) throw new InvalidDataException("Unexpected guide data");
            half=Shape("HalfBlink"); blink=Shape("Blink"); focus=Shape("Focus");
            smile=Shape("Smile"); pain=Shape("Wince");
            Debug.Log("GYH Blender head "+mesh.vertexCount+" vertices, "+mesh.blendShapeCount+" shapes");
        }
    }
    public static GuideHead Create(Transform parent,Texture2D portrait,Guide guide)
    {
        return Make(parent,portrait,guide,"GuideHead");
    }
    public void Elder(){material.SetFloat("_Elder",1);}
    public static GuideHead CreateHost(Transform parent)
    {
        var head=Make(parent,null,null,"Innkeeper");
        head.material.SetFloat("_Hostess",1);
        head.Illustrate(true);
        head.transform.localScale=Vector3.one*1.22f;
        return head;
    }
    // Share the host mesh and blend shapes, with separate expressions and proportions.
    public GuideHead Child(Transform parent,bool boy)
    {
        var obj=new GameObject("아이 얼굴");
        obj.transform.SetParent(parent,false);
        var child=obj.AddComponent<GuideHead>();
        child.skin=obj.AddComponent<SkinnedMeshRenderer>();
        child.skin.sharedMesh=mesh;
        child.material=new Material(material.shader);
        child.material.SetFloat("_Hostess",1);
        child.Illustrate(true);
        child.material.SetFloat("_Child",boy?2:1);
        child.skin.sharedMaterial=child.material;
        child.skin.localBounds=skin.localBounds;
        child.half=half;
        child.blink=blink;
        child.focus=focus;
        child.smile=smile;
        child.pain=pain;
        child.transform.localPosition=Vector3.up*1.068f;
        child.transform.localScale=boy?new Vector3(1.36f,1.16f,1.23f):new Vector3(1.27f,1.12f,1.19f);
        return child;
    }
    // Same orbital topology and expression keys in all of his scenes.
    public GuideHead Father(Transform parent,bool past)
    {
        var face=Villager(parent,3);
        face.name=past?"열두 해 전의 아버지":"소하의 아버지";
        face.material.SetFloat("_Father",past?.46f:1);
        face.transform.localScale=new Vector3(1.195f,1.302f,1.235f);
        face.transform.localPosition=new Vector3(0,1.223f,.015f);
        return face;
    }
    public GuideHead Villager(Transform parent,int id)
    {
        var face=Child(parent,false);
        face.name=GYH.Hollow.Names[id]+" 얼굴";
        face.material.SetFloat("_Child",0);
        face.material.SetFloat("_Resident",id+1);
        face.transform.localScale=id==0?new Vector3(1.26f,1.29f,1.24f):
            id==3?new Vector3(1.32f,1.23f,1.22f):
            id==5?new Vector3(1.23f,1.17f,1.19f):
            id==2?new Vector3(1.16f,1.22f,1.2f):Vector3.one*1.22f;
        return face;
    }
    bool youngSoha;
    public void YoungSoha()
    {
        youngSoha=true;
        transform.localScale=new Vector3(1.27f,1.17f,1.22f);
        material.SetFloat("_YoungSoha",1);
    }
    public void PoseChild(float t,bool talking,float grief=0,Quaternion? pose=null,float eyesClosed=0)
    {
        float voice=talking?Mathf.Abs(Mathf.Sin(t*10)):0;
        if(youngSoha)
        {
            voice*=.57f;
            Transform body=transform.parent;
            material.SetVector("_Collar",body.TransformPoint(new Vector3(0,.875f,0)));
            material.SetVector("_CollarUp",body.up);
            material.SetVector("_CollarFront",body.forward);
            material.SetVector("_Gaze",new Vector4(.02f*Mathf.Sin(t*1.28f),.028f+.009f*Mathf.Sin(t*2),0,0));
        }
        float lid=Mathf.Max(eyesClosed,Mathf.SmoothStep(1,0,Mathf.Abs(t%3.8f-2.2f)/.14f));
        transform.localRotation=pose ?? Quaternion.Euler(-4+voice*3+grief*8,Mathf.Sin(t)*5,3*Mathf.Cos(t*1.65f));
        if(youngSoha)
        {
            // Keep the upper lid clear of the pupil until the actual blink.
            float cycle=Mathf.Repeat(t,4.71f);
            lid=Mathf.Max(eyesClosed,Mathf.SmoothStep(1,0,Mathf.Abs(cycle-3.72f)/.096f));
        }
        skin.SetBlendShapeWeight(half,100*(1-Mathf.Abs(2*lid-1)));
        skin.SetBlendShapeWeight(blink,100*Mathf.Max(0,2*lid-1));
        skin.SetBlendShapeWeight(smile,(youngSoha?22:talking?29:60)*(1-grief));
        skin.SetBlendShapeWeight(pain,grief*(talking?21:14));
        material.SetFloat("_Speech",voice);
        material.SetVector("_HeadOrigin",transform.position);
        material.SetVector("_Front",transform.forward);
        material.SetVector("_Up",transform.up);
        material.SetVector("_Lantern",transform.position+transform.forward*1.2f);
    }
    public void SeatAtCollar(InnkeeperBody body)
    {
        var up=body.transform.up;
        material.SetFloat("_Seat",1);
        material.SetVector("_Collar",body.Head-up*.214f-body.transform.forward*.036f);
        material.SetVector("_CollarUp",up);
        material.SetVector("_CollarFront",body.transform.forward);
    }
    // Scripted eye line for the supper scene, independent of the player's position.
    public void SupperExpression(float t,Quaternion turn,float gazeX,float gazeY,float lids,float sorrow,float warmth,float speech)
    {
        PoseChild(t,false,sorrow,turn,lids);
        skin.SetBlendShapeWeight(smile,warmth);
        skin.SetBlendShapeWeight(pain,sorrow*24);
        material.SetVector("_Gaze",new Vector4(gazeX+.007f*Mathf.Sin(t*1.2f),gazeY,0,0));
        material.SetFloat("_Speech",speech);
    }
    public void ReunionPose(Guide g,float t,bool talking,float relief=0,float dip=0,float shut=0,float strength=1)
    {
        if(!g.Sculpted)return;
        float nod=talking?1.4f*Mathf.Sin(3.3f*t):0;
        transform.rotation=Quaternion.LookRotation(World(g.HeadForward),World(g.HeadUp))*Quaternion.Euler(9+nod*strength+dip,0,-2+relief*3);
        float lid=Mathf.Max(shut,Mathf.SmoothStep(1,0,Mathf.Abs(t%4.68f-2.53f)/.16f));
        skin.SetBlendShapeWeight(half,100*(1-Mathf.Abs(2*lid-1)));
        skin.SetBlendShapeWeight(blink,100*Mathf.Max(0,2*lid-1));
        skin.SetBlendShapeWeight(pain,22-relief*13);
        if(relief>0)skin.SetBlendShapeWeight(smile,relief*36);
        material.SetFloat("_Speech",talking?strength*Mathf.Abs(Mathf.Sin(t*9)):0);
        material.SetVector("_Front",transform.forward);
        material.SetVector("_Up",transform.up);
    }
    public void MotherPortrait(){material.SetFloat("_Seorin",1);}
    public void MotherExpression(int line,float age)
    {
        bool tender=line<6 || line>=11 && line<=15;
        float close=line==11?Mathf.SmoothStep(0,1,age/1.27f):line==12?1:line==13?1-Mathf.SmoothStep(0,1,age/1.57f):0;
        skin.SetBlendShapeWeight(smile,tender?32+13*close:7);
        skin.SetBlendShapeWeight(pain,line>=6 && line<=10?28:line>=19?14:5);
        if(close>0)
        {
            skin.SetBlendShapeWeight(half,100*(1-Mathf.Abs(2*close-1)));
            skin.SetBlendShapeWeight(blink,100*Mathf.Max(0,2*close-1));
        }
    }
    public void Spirit(float fade,float brightness=1)
    {
        material.SetFloat("_Spirit",fade);
        material.SetFloat("_SpiritBrightness",brightness);
    }
    public void PoseHost(float t,V visitor,bool talking,bool happy,InnkeeperBody body,float dt)
    {
        Vector3 p=body.transform.position;
        Vector3 offset=World(visitor)-p;
        float facing=body.transform.eulerAngles.y;
        float yaw=facing;
        if(offset.sqrMagnitude<25)
            yaw+=Mathf.Clamp(Mathf.DeltaAngle(yaw,Mathf.Atan2(offset.x,offset.z)*Mathf.Rad2Deg),-34,34);
        float nod=talking?1.6f+1.34f*Mathf.Sin(3.13f*t):.6f*Mathf.Sin(1.59f*t);
        if(talking)yaw=Mathf.Lerp(facing-8.44f,yaw,.22f);
        Quaternion target=Quaternion.Euler(nod+body.Lean*1.33f+body.Voice*1.7f,yaw,1.2f+Mathf.Sin(t*.87f));
        transform.rotation=transform.position==Vector3.zero?target:
            Quaternion.Slerp(transform.rotation,target,1-Mathf.Exp(-dt*8));
        transform.position=body.Head;
        material.SetFloat("_Speech",body.Voice);
        float lid=Mathf.Max(.66f*body.Bow,Mathf.SmoothStep(1,0,Mathf.Abs(t%4.36f-2.64f)/.14f));
        skin.SetBlendShapeWeight(half,100*(1-Mathf.Abs(2*lid-1)));
        skin.SetBlendShapeWeight(blink,100*Mathf.Max(0,2*lid-1));
        skin.SetBlendShapeWeight(focus,talking && !happy?18+body.Voice*18:0);
        skin.SetBlendShapeWeight(smile,happy?85:talking?24:10);
        material.SetVector("_Gaze",new Vector4(.014f*Mathf.Sin(2*t)+body.Reach*.045f,-.013f-.06f*body.Bow,0,0));
        material.SetVector("_Lantern",p+new Vector3(.8f,1.86f,-.87f));
        material.SetVector("_HeadOrigin",transform.position);
        material.SetVector("_Front",transform.forward);
        material.SetVector("_Up",transform.up);
    }
    static GuideHead Make(Transform parent,Texture2D portrait,Guide guide,string resource)
    {
        var obj=new GameObject(resource);
        obj.transform.SetParent(parent,false);
        var head=obj.AddComponent<GuideHead>();
        head.Load(Resources.Load<TextAsset>(resource),guide);
        head.material=new Material(Resources.Load<Shader>("GuideSkin"));
        head.material.SetTexture("_Portrait",portrait);
        head.skin=obj.AddComponent<SkinnedMeshRenderer>();
        head.skin.sharedMesh=head.mesh;
        head.skin.sharedMaterial=head.material;
        head.skin.localBounds=new Bounds(Vector3.zero,Vector3.one*.58f);
        head.skin.updateWhenOffscreen=guide!=null;
        return head;
    }
    public void Illustrate(bool active) { material.SetFloat("_Illustrated",active?1:0); }
    public void Mirror(bool active) { material.SetFloat("_MirrorPass",active?1:0); }
    public void Sync(Guide g,float t)
    {
        if(!g.Sculpted) return;
        material.SetFloat("_Speech",0);
        transform.SetPositionAndRotation(World(g.Face),Quaternion.LookRotation(World(g.HeadForward),World(g.HeadUp)));
        float lid=Mathf.Clamp01(g.Blink+.08f*g.Focus+.035f*g.Smile);
        skin.SetBlendShapeWeight(half,100*(1-Mathf.Abs(2*lid-1)));
        skin.SetBlendShapeWeight(blink,100*Mathf.Max(0,2*lid-1));
        skin.SetBlendShapeWeight(focus,100*g.Focus);
        skin.SetBlendShapeWeight(smile,100*g.Smile);
        skin.SetBlendShapeWeight(pain,100*g.Wince);
        material.SetVector("_Gaze",new Vector4(-g.Gaze*4.1f,.018f*Mathf.Sin(t*1.94f)*(1-g.Focus),0,0));
        material.SetVector("_Lantern",World(g.Lantern));
        material.SetVector("_HeadOrigin",transform.position);
        material.SetVector("_Front",transform.forward);
        material.SetVector("_Up",transform.up);
        material.SetVector("_Collar",World(g.CollarAnchor));
        for(int b=0;b<batches.Length;b++)
        {
            for(int i=0;i<Batch;i++) strands[i]=World(g.LockDelta[b*Batch+i]);
            material.SetVectorArray(batches[b],strands);
        }
        material.SetVector("_CollarUp",World(g.CollarUp));
        material.SetVector("_CollarFront",World(g.CollarForward));
    }
    static Vector3 World(V p) { return new Vector3(p.x,p.y,p.z); }
    void OnDestroy() { Destroy(material); Destroy(mesh); }
}
