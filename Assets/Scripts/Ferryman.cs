using System;
using System.IO;
using GYH;
using UnityEngine;
using UnityEngine.Rendering;

// The ferryman has its own indexed mesh. Joint, fabric and bead attributes
// are exported from Blender once and animated on the GPU during the fight.
sealed class Ferryman : MonoBehaviour
{
    Mesh body,lights;
    Material[] materials;
    static readonly int Clock=Shader.PropertyToID("_Clock"), Raise=Shader.PropertyToID("_Raise"),
        Strike=Shader.PropertyToID("_Strike"), Hit=Shader.PropertyToID("_Hit"), MirrorPass=Shader.PropertyToID("_Mirror"),
        Hero=Shader.PropertyToID("_Hero"), Lantern=Shader.PropertyToID("_Lantern"), Tuck=Shader.PropertyToID("_Tuck");
    static Vector3 Read(BinaryReader r){return new Vector3(r.ReadSingle(),r.ReadSingle(),r.ReadSingle());}
    static Vector3 World(V v){return new Vector3(v.x,v.y,v.z);}
    static Mesh Model()
    {
        using(var r=new BinaryReader(new MemoryStream(Resources.Load<TextAsset>("Ferryman").bytes)))
        {
            if(new string(r.ReadChars(4))!="FM01")throw new InvalidDataException("Ferryman format");
            int n=r.ReadInt32(),opaque=r.ReadInt32(),veil=r.ReadInt32();
            var positions=new Vector3[n]; var normals=new Vector3[n];
            var uv=new Vector3[n];var rig=new Vector3[n];var colors=new Color32[n];
            for(int j=0;j<n;j++)
            {
                positions[j]=Read(r); normals[j]=Read(r); uv[j]=Read(r); rig[j]=Read(r);
                Vector3 c=Read(r);
                colors[j]=new Color(c.x,c.y,c.z);
            }
            Mesh mesh=new Mesh{name="Ferryman • Blender",indexFormat=n>=65535?IndexFormat.UInt32:IndexFormat.UInt16};
            mesh.vertices=positions;mesh.normals=normals;mesh.colors32=colors;
            mesh.SetUVs(0,uv);mesh.SetUVs(1,rig);mesh.subMeshCount=2;
            for(int sub=0;sub<2;sub++)
            {
                var indices=new int[sub==0?opaque:veil];
                for(int j=0;j<indices.Length;j++)indices[j]=r.ReadInt32();
                mesh.SetTriangles(indices,sub,false);
            }
            if(r.BaseStream.Position!=r.BaseStream.Length)throw new InvalidDataException("Ferryman trailing data");
            mesh.bounds=new Bounds(Vector3.up*1.4f,new Vector3(6,5,6));
            mesh.UploadMeshData(true);
            Debug.Log("GYH Ferryman "+n+" vertices, "+(opaque+veil)/3+" triangles");
            return mesh;
        }
    }
    static Mesh Wisps()
    {
        const int count=3+160+3+11;
        var pos=new Vector3[count*4];var uv=new Vector4[count*4];var indices=new int[count*6];
        for(int j=0;j<count;j++)
        {
            int type=j<3?0:j<163?1:j<166?2:3;
            Vector3 center=j==0?new Vector3(.951f,1.96f,-.03f):j==1?new Vector3(-1.13f,1.64f,.13f):
                j==2?new Vector3(-.59f,2.79f,-.44f):Vector3.zero;
            for(int k=0;k<4;k++)
            {
                pos[j*4+k]=center;
                uv[j*4+k]=new Vector4(k==0 || k==3?-1:1,k<2?-1:1,type,type==2?(j-163)/3f:j*.13781f);
            }
            int a=j*4,b=j*6;
            indices[b]=indices[b+3]=a;
            indices[b+1]=a+1;indices[b+2]=indices[b+4]=a+2;indices[b+5]=a+3;
        }
        Mesh mesh=new Mesh{name="Soul fire • mist and ripples"};
        mesh.vertices=pos;mesh.SetUVs(0,uv);mesh.triangles=indices;
        mesh.bounds=new Bounds(Vector3.up*1.4f,new Vector3(5,5,5));
        mesh.UploadMeshData(true);
        return mesh;
    }
    public static Ferryman Create(Transform parent,Texture silk)
    {
        var node=new GameObject("Ferryman");
        node.transform.SetParent(parent,false);
        var actor=node.AddComponent<Ferryman>();
        var solid=new Material(Resources.Load<Shader>("Ferryman"));
        solid.SetTexture("_Silks",silk);
        solid.SetTexture("_KeeperFace",Resources.Load<Texture2D>("KeeperFace"));
        var veil=new Material(solid){renderQueue=3000};
        veil.SetInt("_Depth",0);
        veil.SetInt("_Src",(int)BlendMode.SrcAlpha);
        veil.SetInt("_Dst",(int)BlendMode.OneMinusSrcAlpha);
        var glow=new Material(Resources.Load<Shader>("SoulFire"));
        actor.materials=new[]{solid,veil,glow};
        node.AddComponent<MeshFilter>().sharedMesh=actor.body=Model();
        node.AddComponent<MeshRenderer>().sharedMaterials=new[]{solid,veil};
        var embers=new GameObject("Will-o-the-wisps");
        embers.transform.SetParent(node.transform,false);
        embers.AddComponent<MeshFilter>().sharedMesh=actor.lights=Wisps();
        embers.AddComponent<MeshRenderer>().sharedMaterial=glow;
        return actor;
    }
    public void Sync(Encounter f,V lamp,Vector3? passenger=null)
    {
        bool visible=f.Spirit>0;
        if(gameObject.activeSelf!=visible)gameObject.SetActive(visible);
        if(!visible)return;
        Vector3 position=passenger??World(f.Ghost);
        Vector3 d=World(f.Player.Position)-position;
        d.y=0;
        if(d.sqrMagnitude<.0001f)d=Vector3.forward;
        bool duel=f.KeeperDuel && !passenger.HasValue;
        bool winding=f.State==ActionState.Warning;
        bool attacking=f.State==ActionState.Impact;
        bool locked=duel && (winding || attacking);
        if(locked)d=World(f.OarAxis);
        float recoil=passenger.HasValue?0:Mathf.Sin(Mathf.PI*Mathf.Clamp01(f.Flash/.2f));
        transform.SetPositionAndRotation(position-d.normalized*(.072f*recoil),Quaternion.LookRotation(d));
        float raise=f.State==ActionState.Warning?Mathf.SmoothStep(0,1,1-f.Remaining/Encounter.WarningTime):0;
        // Land the oar on the warning boundary, exactly when damage is tested.
        if(f.State==ActionState.Warning)
        {
            float age=Encounter.WarningTime-f.Remaining;
            float knock=Mathf.Repeat(age,.34f);
            raise=Mathf.Clamp01(raise+.2f*Mathf.Sin(Mathf.PI*Mathf.Clamp01(knock/.24f)));
            raise*=Mathf.SmoothStep(0,1,f.Remaining/.158f);
        }
        float strike=0;
        if(f.State==ActionState.Impact)
        {
            float age=.29f-f.Remaining;
            raise=0;
            strike=Mathf.Sin(Mathf.PI*age/.29f);
        }
        float sweep=0;
        if(duel)
        {
            raise=strike=0;
            if(f.BossFilm>0)
            {
                float u=f.FilmAge/f.BossCutLength;
                raise=(f.HighTide?1.13f:.53f)*Mathf.Sin(Mathf.PI*u);
                if(!f.HighTide)transform.position-=Vector3.up*(.95f*(1-Mathf.SmoothStep(0,1,u*2.4f)));
            }
            if(locked && !f.CastingSurf)
            {
                float t=winding?-f.Remaining:.32f-f.Remaining;
                float load=Mathf.SmoothStep(0,1,(t+f.Telegraph)/(.61f*f.Telegraph));
                float rest=1-Mathf.SmoothStep(0,1,(t-.109f)/.211f);
                float swing=Mathf.SmoothStep(0,1,(t+.15f)/.22f);
                sweep=load*rest*Mathf.Lerp(-.69f,1.78f,swing);
                raise=load*rest*(.95f-.33f*swing);
                transform.rotation*=Quaternion.Euler(0,-sweep*12,0);
            }
            else if(locked)
            {
                float until=winding?f.Remaining:Mathf.Min(f.Surges-1,Mathf.Ceil(f.SurfElapsed/f.WaveGap))*f.WaveGap-f.SurfElapsed;
                raise=Mathf.SmoothStep(0,1,until/.18f)*Mathf.SmoothStep(0,1,(1.02f-until)/.56f);
                strike=attacking?Mathf.Clamp01(1-Mathf.Repeat(f.SurfElapsed,f.WaveGap)*4):0;
            }
        }
        foreach(var m in materials)
        {
            m.SetFloat("_Sweep",sweep);
            m.SetFloat("_Tide",duel && f.HighTide?1:0);
            m.SetFloat(Clock,duel?f.KeeperTime:f.Time);m.SetFloat(Raise,raise);m.SetFloat(Strike,strike);
            m.SetFloat(Hit,Mathf.Clamp01(f.Flash*5));
            m.SetVector(Hero,World(f.Player.Position));
            m.SetVector(Lantern,World(lamp));
            m.SetFloat(Tuck,Mathf.Clamp01(Mathf.Sin(Mathf.PI*f.Player.Phase)*2.65f));
        }
    }
    public void Mirror(bool active)
    {
        foreach(var m in materials)m.SetFloat(MirrorPass,active?1:0);
    }
    void OnDestroy()
    {
        Destroy(body);Destroy(lights);
        if(materials!=null)foreach(var m in materials)Destroy(m);
    }
}
