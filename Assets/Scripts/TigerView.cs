using GYH;
using UnityEngine;
using UnityEngine.Rendering;

sealed class TigerView : MonoBehaviour
{
    WhiteTiger coat;
    Mesh mesh;
    Material fur,phantom;
    readonly Transform[] doubles=new Transform[2];
    public bool PackVisible=>gameObject.activeSelf && doubles[0].gameObject.activeSelf;
    void SpawnDouble(int i)
    {
        var copy=new GameObject("장산범 그림자 "+(i+1));
        doubles[i]=copy.transform;
        doubles[i].SetParent(transform,false);
        copy.AddComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=copy.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=phantom;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        copy.SetActive(false);
    }
    void PlaceDouble(int i,V origin,V hero)
    {
        Transform copy=doubles[i];
        copy.gameObject.SetActive(true);
        var toward=new Vector3(hero.x-origin.x,0,hero.z-origin.z);
        copy.SetPositionAndRotation(new Vector3(origin.x,0,origin.z),
            toward.sqrMagnitude<.001f?Quaternion.identity:Quaternion.LookRotation(toward));
    }
    public Vector3 Head {get {return transform.TransformPoint(new Vector3(coat.Head.x,coat.Head.y,coat.Head.z));}}
    public static TigerView Create(Transform parent)
    {
        var root=new GameObject("장산범");
        root.transform.SetParent(parent,false);
        var view=root.AddComponent<TigerView>();
        view.mesh=new Mesh{name="White tiger"};
        view.mesh.MarkDynamic();
        root.AddComponent<MeshFilter>().sharedMesh=view.mesh;
        view.fur=new Material(Resources.Load<Shader>("Tiger"));
        var renderer=root.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=view.fur;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        view.coat=new WhiteTiger();
        view.phantom=new Material(view.fur);
        for(int i=0;i<2;i++)view.SpawnDouble(i);
        return view;
    }
    public void Sync(Encounter f)
    {
        bool visible=f.Tiger && f.Spirit>0 && f.State!=ActionState.Vanish;
        if(gameObject.activeSelf!=visible)gameObject.SetActive(visible);
        if(!visible)return;
        coat.Pose(f);
        var d=f.TigerLook;
        transform.SetPositionAndRotation(new Vector3(f.Ghost.x,f.TigerLeap*1.28f,f.Ghost.z),
            Quaternion.LookRotation(new Vector3(d.x,0,d.z)));
        bool first=mesh.vertexCount==0;
        if(first)
        {
            // Bind indices, coat colours and the stripe coordinates only once.
            mesh.SetVertexBufferParams(coat.Count,
                new VertexAttributeDescriptor(VertexAttribute.Position,VertexAttributeFormat.Float32,3,0),
                new VertexAttributeDescriptor(VertexAttribute.Normal,VertexAttributeFormat.Float32,3,1),
                new VertexAttributeDescriptor(VertexAttribute.Color,VertexAttributeFormat.UNorm8,4,2),
                new VertexAttributeDescriptor(VertexAttribute.TexCoord0,VertexAttributeFormat.Float32,3,3));
            var colors=new Color32[coat.Count];
            for(int i=0;i<coat.Count;i++)
            {
                int c=coat.Colors[i];
                colors[i]=new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
            }
            mesh.SetVertexBufferData(colors,0,0,coat.Count,2);
            mesh.SetVertexBufferData(coat.Surface,0,0,coat.Count,3);
            mesh.SetIndices(coat.Indices,0,coat.IndexCount,MeshTopology.Triangles,0,false);
            mesh.bounds=new Bounds(Vector3.up*1.4f,new Vector3(6,6,9));
        }
        mesh.SetVertexBufferData(coat.Points,0,0,coat.Count,0,MeshUpdateFlags.DontRecalculateBounds);
        mesh.SetVertexBufferData(coat.Normals,0,0,coat.Count,1,MeshUpdateFlags.DontRecalculateBounds);
        float appear=f.Images?Mathf.Clamp01(f.SplitAge*5):1;
        if(f.Images)
        {
            PlaceDouble(0,f.Lure,f.Player.Position);
            PlaceDouble(1,f.SecondLure,f.Player.Position);
            phantom.SetFloat("_Anger",f.Enraged?1:0);
            phantom.SetFloat("_Phantom",f.LanternLit?1:0);
            phantom.SetFloat("_Appear",appear);
        }
        else if(PackVisible)foreach(var copy in doubles)copy.gameObject.SetActive(false);
        fur.SetFloat("_Appear",appear);
        fur.SetFloat("_Reveal",f.LanternLit && f.BossFilm<=0?1:0);
        fur.SetFloat("_Hit",f.TigerHidden?0:Mathf.Clamp01(f.Flash*4));
        fur.SetFloat("_Anger",f.Enraged?1:0);
    }
    void OnDestroy(){Destroy(mesh);Destroy(fur);Destroy(phantom);}
}
