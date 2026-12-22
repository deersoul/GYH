using UnityEngine;
using UnityEngine.Rendering;
using GYH;

public sealed partial class FerryGame
{
    // Project along the moonlight onto the xz plane. Red stores the highest blocker.
    // Scenery is drawn once. A smaller, texel-aligned map follows the actors.
    Material shadeWriter;
    RenderTexture bankShade,actorShade;
    CommandBuffer shadeCommands;
    Renderer innSilk,innFace,heroFace;
    static readonly int ShadowTile=Shader.PropertyToID("_ShadowTile");
    static readonly int CastMode=Shader.PropertyToID("_CastMode");
    static readonly Vector4 MoonRay=new Vector4(.73f,-.91f,0,0);
    static Vector4 Tile(float x,float z,float span,int size)
    {
        float cell=span/size;
        return new Vector4(Mathf.Round(x/cell)*cell,Mathf.Round(z/cell)*cell,1/span,1f/size);
    }
    static RenderTexture HeightMap(string name,int n)
    {
        var format=SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.R8)
            && SystemInfo.SupportsBlendingOnRenderTextureFormat(RenderTextureFormat.R8)
            ?RenderTextureFormat.R8:RenderTextureFormat.ARGB32;
        var map=new RenderTexture(n,n,0,format,RenderTextureReadWrite.Linear)
            {name=name,wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear};
        map.Create();
        return map;
    }
    void ShadeTarget(RenderTexture map,Vector4 tile)
    {
        shadeCommands.SetRenderTarget(map);
        shadeCommands.ClearRenderTarget(false,true,Color.clear);
        shadeCommands.SetGlobalVector(ShadowTile,tile);
    }
    void ShadowPerson(Renderer person,Vector3 centre)
    {
        if(!person || !person.gameObject.activeInHierarchy || (person.transform.position-centre).sqrMagnitude>169)return;
        shadeCommands.DrawRenderer(person,shadeWriter,0,0);
    }
    void RenderBankShadows()
    {
        Vector3 centre=World(motor.Position);
        bool visible=!motor.Vale && !motor.Willow && !AtFishery && centre.z> -55 && centre.z<19;
        ink.SetFloat("_BankLighting",visible?1:0);
        if(!visible)return;
        if(!shadeWriter)
        {
            shadeWriter=new Material(Resources.Load<Shader>("MoonCast"));
            shadeWriter.SetTexture("_Needles",pineSpray);
            shadeWriter.SetVector("_MoonRay",MoonRay);
            ink.SetVector("_MoonRay",MoonRay);
            shadeCommands=new CommandBuffer{name="나루터 달그림자"};
            heroFace=head.GetComponent<Renderer>();
            bankShade=HeightMap("Village shade",Application.isMobilePlatform?1024:2048);
            actorShade=HeightMap("Moving shade",Application.isMobilePlatform?384:640);
            ink.SetTexture("_BankShade",bankShade);
            ink.SetTexture("_ActorShade",actorShade);
            sceneryReady=false;
        }
        if(!innSilk && hostBody)
        {
            innSilk=hostBody.GetComponent<Renderer>();
            innFace=hostHead.GetComponent<Renderer>();
        }
        shadeCommands.Clear();
        if(!sceneryReady || !bankShade.IsCreated())
        {
            if(!bankShade.IsCreated())bankShade.Create();
            Vector4 field=Tile(0,-20,72,bankShade.width);
            ink.SetVector("_FieldTile",field);
            ShadeTarget(bankShade,field);
            shadeCommands.SetGlobalFloat(CastMode,0);
            shadeCommands.DrawMesh(bankMesh,Matrix4x4.identity,shadeWriter,0,0);
            shadeCommands.DrawMesh(stageMesh,Matrix4x4.identity,shadeWriter,0,0);
            if(hostMesh)shadeCommands.DrawMesh(hostMesh,Matrix4x4.identity,shadeWriter,0,0);
            sceneryReady=true;
        }
        if(!actorShade.IsCreated())actorShade.Create();
        Vector4 moving=Tile(centre.x,centre.z,20,actorShade.width);
        ink.SetVector("_MovingTile",moving);
        ShadeTarget(actorShade,moving);
        if(!traveler || traveler.activeInHierarchy)
        {
            // Same local-to-world basis as Guide.Pose, including the roll pivot.
            var basis=Matrix4x4.identity;
            basis.SetColumn(0,World(guide.BodyRight));
            basis.SetColumn(1,World(guide.BodyUp));
            basis.SetColumn(2,World(guide.BodyNorth));
            Vector3 p=World(guide.BodyOrigin);
            basis.SetColumn(3,new Vector4(p.x,p.y,p.z,1));
            shadeCommands.SetGlobalFloat(CastMode,1);
            shadeCommands.DrawMesh(playerMesh,basis,shadeWriter,0,0);
        }
        shadeCommands.SetGlobalFloat(CastMode,2);
        ShadowPerson(heroFace,centre);
        ShadowPerson(innSilk,centre);
        ShadowPerson(innFace,centre);
        if(skiff && centre.z>3)shadeCommands.DrawMesh(skiffMesh,skiff.localToWorldMatrix,shadeWriter,0,0);
        Graphics.ExecuteCommandBuffer(shadeCommands);
    }
    bool sceneryReady;
    void ReleaseShade()
    {
        shadeCommands?.Release();
        Destroy(bankShade);Destroy(actorShade);Destroy(shadeWriter);
    }
}
