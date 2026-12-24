using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    Material courtFire;
    Transform manacles,originalWord;
    readonly Transform[] ghostWords=new Transform[3];

    Transform CourtDetail(string label,TribunalArt.Part part,Material inkMaterial)
    {
        var node=CourtPiece(label,part,new V());
        node.GetComponent<MeshRenderer>().sharedMaterial=inkMaterial;
        return node;
    }
    void DecorateCourt()
    {
        courtFire=new Material(Resources.Load<Shader>("CourtFlame"));
        CourtDetail("기록고 · 금줄과 명패",TribunalArt.Part.Gallery,tribunalInk);
        CourtDetail("기록고 · 혼불",TribunalArt.Part.Lights,courtFire);
        manacles=CourtDetail("형벌의 사슬 · 포박",TribunalArt.Part.Bind,tribunalInk);
        originalWord=CourtDetail("관인이 찍힌 원본",TribunalArt.Part.Original,tribunalInk);
        ghostWords[0]=CourtDetail("거짓 판결",TribunalArt.Part.Copy,tribunalInk);
        for(int i=1;i<3;i++)ghostWords[i]=Instantiate(ghostWords[0],tribunalRoot.transform);
    }
    float CourtWrath=>!fight.Wrath?0:fight.BossFilm<=0?1:Ease(.81f,1.17f,fight.FilmAge);
    void SyncDecrees(Vector3 hero,float t)
    {
        float fire=CourtWrath;
        courtFire.SetFloat("_Judgment",fire);
        tribunalInk.SetFloat("_Judgment",fire*(fight.Forgery?1:.34f));
        manacles.gameObject.SetActive(fight.Sentencer && fight.Slow>0 && !fight.Finished);
        manacles.SetPositionAndRotation(hero,Quaternion.Euler(0,t*123,0));
        bool burst=fight.EdictBurst>1;
        bool live=(fight.Forgery || burst) && !fight.Finished;
        bool lit=live && (fight.OriginalLit || burst);
        originalWord.gameObject.SetActive(lit);
        for(int i=0;i<3;i++)
        {
            bool real=lit && i==fight.SealIndex;
            ghostWords[i].gameObject.SetActive(live && !real && !burst);
            if(!live)continue;
            var node=real?originalWord:ghostWords[i];
            float u=fight.BossFilm>0?Ease(.94f+Mathf.Abs(i-1)*.26f,2.42f,fight.FilmAge):1;
            Vector3 dest=World(Encounter.DecreeAt(i));
            Vector3 p=Vector3.Lerp(World(fight.Mobs[0].Position)+Vector3.up,u==1?dest:dest+Vector3.up*(2*Mathf.Sin(u*Mathf.PI)),u);
            p.y+=.09f*Mathf.Sin(t*2+i);
            Vector3 gaze=(fight.BossFilm>0?World(Tribunal.Arena)+Vector3.forward*12:hero)-p;
            gaze.y=0;
            node.SetPositionAndRotation(p,Quaternion.LookRotation(gaze.sqrMagnitude>.02f?gaze:Vector3.forward)
                *Quaternion.Euler(0,360*(1-u),5*Mathf.Sin(i+t*2)));
            node.localScale=Vector3.one*(.01f+.99f*u)*(burst?Ease(1,1.46f,fight.EdictBurst):1);
        }
    }
    string SentenceStatus(StoryCanvas s)
    {
        if(fight.Forgery)
        {
            if(fight.OriginalLit)Mark(s,fight.Original,2.79f,fight.CanBreakSeal?"진본  ·  부적":"진본",jade);
            return "거짓 판결   "+fight.EdictTime.ToString("0.0")+"초   ·   "+(fight.CanBreakSeal?"관인 노출":fight.OriginalLit?"진본 발견":fight.LanternLit?"관인 탐색":"꺼진 등불");
        }
        if(fight.EdictBurst>0)return "봉인 파괴   ·   무방비";
        if(fight.Slow>0)return "형벌의 사슬   ·   속박";
        return fight.Chains && fight.Mobs[0].Warning>0?"형벌의 사슬":
            fight.Mobs[0].Warning>0?"심판의 낙인":fight.Wrath?"봉인 해방   ·   2페이즈":null;
    }
    void EdictCamera()
    {
        // Keep the close seal and the player in the same frame even beside the archive roof.
        Vector3 hero=World(motor.Position);
        Vector3 forward=World(motor.Forward);
        Vector3 eye=hero-forward*4.8f+Vector3.up*5.13f;
        eye.x=Mathf.Clamp(eye.x,-8.1f,8.1f);
        eye.z=Mathf.Max(eye.z,-421.55f);
        Vector3 target=hero+forward*2.41f+Vector3.up*1.16f;
        if(fight.OriginalLit)target=Vector3.Lerp(target,Vector3.Lerp(hero,World(fight.Original),.49f)+Vector3.up*1.24f,.61f);
        cam.transform.position=eye;
        cam.transform.LookAt(target);
        cam.fieldOfView=56;
    }
    void SentenceShot()
    {
        float t=fight.FilmAge;
        Vector3 center=judge.position+Vector3.up*2.1f;
        if(!fight.Wrath)
        {
            float u=Ease(0,Encounter.SentenceIntro,t);
            cam.transform.position=center+new Vector3(2.46f-3.2f*u,-1.16f+.97f*u,7.54f-3.14f*u);
            cam.transform.LookAt(center+Vector3.right*1.47f);
        }
        else
        {
            float u=Ease(1.05f,2.98f,t);
            cam.transform.position=center+new Vector3(.45f-.87f*u,.24f+4.24f*u,2.84f+12.97f*u);
            cam.transform.LookAt(center+new Vector3(0,.26f-1.16f*u,5.18f*u));
        }
        cam.fieldOfView=42;
    }

    // Pressure paths for 형 / 벌 / 지 / 기. The strokes share the other chapter titles' ink renderer.
    static readonly float[][] sentenceStrokes={
        new float[]{9,4,1,18,8,3,23,9,.4f},
        new float[]{0,18,.3f,6,19,3,31,15,2,34,16,.2f},
        new float[]{18,22,1,6,30,3,11,40,3,22,40,2,29,30,3,23,23,1,14,23,.3f},
        new float[]{30,24,1,45,22,2},new float[]{31,36,1,45,33,2},
        new float[]{40,2,.3f,46,8,3,45,45,.1f},
        new float[]{26,48,.2f,14,55,3,15,68,3,28,73,3,41,68,2,45,57,3,36,50,2,24,50,.3f},
        new float[]{59,9,.2f,64,15,3,65,39,1},new float[]{81,5,.4f,85,10,3,84,38,1},
        new float[]{64,24,2,84,21,2},new float[]{64,38,2,85,35,1},new float[]{85,24,1,103,22,2},
        new float[]{97,0,.1f,104,6,3,103,43,.2f},
        new float[]{67,48,1,76,49,3,103,46,2,102,57,1},
        new float[]{73,60,1,102,57,2},new float[]{71,60,1,75,66,3,76,73,2,109,70,.3f},
        new float[]{116,16,.4f,123,20,4,151,15,3,139,37,3,113,60,.2f},
        new float[]{136,39,2,145,45,3,154,56,.2f},
        new float[]{156,2,.1f,163,9,4,162,65,3,160,77,.2f},
        new float[]{175,17,.2f,181,20,4,206,15,3,198,36,3,172,61,.2f},
        new float[]{212,2,.2f,219,8,4,219,69,3,217,77,.2f}
    };
}