using GYH;
using UnityEngine;
using UnityEngine.Rendering;

sealed class TigerView : MonoBehaviour
{
    WhiteTiger coat;
    Mesh mesh;
    Material fur;
    Vector3[] points;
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
        bool first=points==null;
        if(first)points=new Vector3[coat.Count];
        for(int i=0;i<points.Length;i++)
        {
            V p=coat.Points[i];
            points[i]=new Vector3(p.x,p.y,p.z);
        }
        mesh.SetVertices(points,0,points.Length,MeshUpdateFlags.DontRecalculateBounds);
        if(first)
        {
            var colors=new Color32[coat.Count];
            int[] indices=new int[coat.Count];
            for(int i=0;i<coat.Count;i++)
            {
                int c=coat.Colors[i];
                colors[i]=new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,
                    (byte)(coat.Surface[i].z==7?255:0));
                indices[i]=i;
            }
            mesh.colors32=colors;
            mesh.SetIndices(indices,MeshTopology.Triangles,0,false);
            mesh.bounds=new Bounds(Vector3.up*1.4f,new Vector3(5,5,8));
        }
        fur.SetFloat("_Reveal",f.LanternLit?1:0);
        fur.SetFloat("_Hit",Mathf.Clamp01(f.Flash*4));
        fur.SetFloat("_Anger",f.Enraged?1:0);
    }
    void OnDestroy(){Destroy(mesh);Destroy(fur);}
}
