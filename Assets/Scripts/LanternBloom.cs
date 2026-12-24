using UnityEngine;

// Small two-scale bloom on the built-in pipeline; the interface stays sharp.
[RequireComponent(typeof(Camera))]
public sealed class LanternBloom : MonoBehaviour
{
    Material glow;
    internal StoryCanvas story;
    internal FerryGame game;
    void Awake()
    {
        var shader=Resources.Load<Shader>("LanternBloom");
        if(shader!=null && shader.isSupported) glow=new Material(shader);
    }

    void OnRenderImage(RenderTexture src, RenderTexture dst)
    {
        if(!glow) { Graphics.Blit(src,dst); if(story)story.Paint(src,dst); return; }
        int w=Mathf.Max(1,src.width/3),h=Mathf.Max(1,src.height/3);
        var small=RenderTexture.GetTemporary(w,h,0);
        var near=RenderTexture.GetTemporary(w,h,0);
        var wide=RenderTexture.GetTemporary(Mathf.Max(1,w/3),Mathf.Max(1,h/3),0);
        var far=RenderTexture.GetTemporary(wide.width,wide.height,0);
        small.filterMode=near.filterMode=wide.filterMode=far.filterMode=FilterMode.Bilinear;
        Graphics.Blit(src,small,glow,0);
        Graphics.Blit(small,near,glow,1);
        Graphics.Blit(near,wide,glow,1);
        Graphics.Blit(wide,far,glow,1);
        glow.SetTexture("_Near",near);
        glow.SetTexture("_Far",far);
        if(game)glow.SetVector("_LedgerGrade",game.LedgerGrade);
        Graphics.Blit(src,dst,glow,2);
        if(story)story.Paint(src,dst);
        RenderTexture.ReleaseTemporary(small);
        RenderTexture.ReleaseTemporary(near);
        RenderTexture.ReleaseTemporary(wide);
        RenderTexture.ReleaseTemporary(far);
    }
    void OnDestroy() { Destroy(glow); }
}
