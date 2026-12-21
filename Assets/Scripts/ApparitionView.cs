using UnityEngine;

public sealed partial class FerryGame
{
    Material judgeInk,monkInk,echoGhostInk,echoTraceInk;
    static readonly int Ritual=Shader.PropertyToID("_Ritual");

    Transform SpiritFigure(Transform parent,Apparition part,out Material ink)
    {
        var obj=new GameObject(part.ToString());
        obj.transform.SetParent(parent,false);
        obj.layer=2;
        var mesh=new RiverFigure().ApparitionMesh(part);
        valeMeshes.Add(mesh);
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        ink=new Material(Resources.Load<Shader>("EchoVeil"));
        ink.SetFloat("_Role",(float)part);
        obj.AddComponent<MeshRenderer>().sharedMaterial=ink;
        if(smokeTest)Debug.Log($"Apparition {part}: {mesh.vertexCount} vertices");
        return obj.transform;
    }

    static void RitualPose(Material ink,float wind,float strike,float hurt,float chant=0)
    {
        strike=Mathf.Clamp01(strike);
        float lift=Mathf.Clamp01(wind+Mathf.SmoothStep(0,1,(strike-.69f)*3.22f));
        ink.SetVector(Ritual,new Vector4(lift,Mathf.Sin(Mathf.PI*strike)*strike,hurt*6,chant));
    }
}
