using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    // 메 / 아 / 리 / 귀. Variable-width strokes follow the same brush as the first two bosses.
    static readonly float[][] echoBrush={
        new float[]{1,22,.3f,6,26,3,7,54,2,9,58,.1f},
        new float[]{5,26,2,20,21,3,22,24,3,20,53,2},
        new float[]{7,53,2,22,49,3,24,51,.1f},
        new float[]{23,35,.1f,28,36,3,34,34,2},
        new float[]{29,10,.2f,35,15,4,34,50,2,32,66,.2f},
        new float[]{40,2,.1f,46,8,4,45,45,2,42,77,.1f},
        new float[]{66,18,.1f,56,26,3,55,44,3,62,53,3,74,46,3,76,25,3,67,20,2,59,24,.1f},
        new float[]{82,3,.3f,89,8,4,88,36,3,86,65,2,83,76,.1f},
        new float[]{88,32,2,98,28,4,105,31,.1f},
        new float[]{106,16,.3f,113,18,4,134,13,3,136,17,3,131,34,1},
        new float[]{108,34,.2f,119,35,3,135,31,2},
        new float[]{109,34,1,115,39,4,111,55,3,115,59,4,137,51,2,143,48,.1f},
        new float[]{143,3,.2f,150,8,4,149,44,3,145,74,.1f},
        new float[]{158,15,.2f,166,18,3,191,12,3,194,16,4,186,38,.2f},
        new float[]{154,42,.3f,162,45,4,187,40,3,200,40,.2f},
        new float[]{176,42,3,178,49,3,174,68,2,171,73,.2f},
        new float[]{201,3,.2f,209,8,4,208,41,2,206,68,3,202,77,.1f}
    };

    void EchoShot()
    {
        float u=Mathf.SmoothStep(0,1,fight.FilmAge/fight.BossCutLength);
        bool night=fight.ShrineDark;
        Vector3 target=World(fight.Mobs[0].Position)+Vector3.up*(night?1.46f:1.74f);
        float angle=night?-.24f+.42f*u:.39f-.32f*u;
        Vector3 ray=new Vector3(Mathf.Sin(angle),0,-Mathf.Cos(angle));
        float range=night?5.52f+2.37f*u:5.8f-2.26f*u;
        cam.nearClipPlane=.06f;
        cam.fieldOfView=night?42:38;
        cam.transform.position=target+range*ray+Vector3.up*(night?.35f+u:.22f-.45f*u);
        cam.transform.LookAt(target+Vector3.Cross(Vector3.up,ray)*(night?0:range*.215f));
    }
    void EchoWords(StoryCanvas s)
    {
        if(!fight.EchoFight || fight.Finished)return;
        if(fight.SourceLit)
            Mark(s,fight.VoiceRoot,2.05f,"목소리의 근원",amber);
        string line=null;
        if(!fight.ShrineDark && fight.VoiceCalls==0 && fight.EchoClock<5.14f)
            line="여울아, 산아. 엄마야. 문 열어.";
        if(fight.Calling)line=fight.ShrineDark?"문 열어. 빨리. 엄마 춥단 말이야.":"얘들아. 엄마 여기 있어. 이리 와.";
        if(line==null)return;
        float y=fight.BossFilm>0?598:550;
        float w=s.TextWidth(22,line)+74;
        s.Round(new Rect(640-w*.5f,y-32,w,67),8,inkBlue);
        s.Text(640,y-16,14,"엄마의 목소리",new Color(.81f,.73f,1),true);
        s.Text(640,y+10,22,line,paper,true);
        if(fight.Calling)s.Box(new Rect(640-w*.5f,y+34,w*fight.VoiceLeft/fight.VoiceSpan,2),fight.SourceLit?amber:lavender);
    }
}
