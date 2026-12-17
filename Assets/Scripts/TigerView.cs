using GYH;
using UnityEngine;
using UnityEngine.Rendering;

sealed class TigerView : MonoBehaviour
{
    WhiteTiger coat;
    Mesh mesh;
    Material fur;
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
        return view;
    }
    public void Sync(Encounter f)
    {
        bool visible=f.Tiger && f.Spirit>0 && !f.TigerHidden;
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
        fur.SetFloat("_Reveal",f.LanternLit?1:0);
        fur.SetFloat("_Hit",Mathf.Clamp01(f.Flash*4));
        fur.SetFloat("_Anger",f.Enraged?1:0);
    }
    void OnDestroy(){Destroy(mesh);Destroy(fur);}
}
