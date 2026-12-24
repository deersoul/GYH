using GYH;
using UnityEngine;

public sealed partial class FerryGame
{
    // 물 · 살 · 귀. The last four paths share the shrine title's seal hand.
    static float[][] riverTitle;
    static float[][] riverBrush {get{return riverTitle??(riverTitle=new float[][]{
        new float[]{9,5,.3f,14,9,3,15,24,2,17,26,.2f},
        new float[]{13,9,2,46,4,3,49,7,4,45,23,1},
        new float[]{14,23,1,44,19,3,49,21,.2f},
        new float[]{0,32,.2f,6,35,4,53,29,3,61,32,.2f},
        new float[]{28,34,3,30,39,3,27,46,.2f},
        new float[]{9,49,.4f,16,51,3,45,46,4,47,49,3,44,58,2},
        new float[]{11,59,.1f,18,61,3,46,57,2},
        new float[]{13,60,2,17,63,4,15,71,3,19,73,3,49,68,3,57,70,.1f},
        new float[]{83,4,.3f,89,10,4,83,23,3,71,34,2,64,36,.2f},
        new float[]{84,18,1,94,24,4,105,32,.2f},
        new float[]{109,1,.2f,115,6,4,113,31,2,111,42,.1f},
        new float[]{114,19,2,126,15,4,133,18,.1f},
        new float[]{77,46,.3f,84,48,3,112,43,4,115,46,3,111,56,2},
        new float[]{78,56,.1f,85,58,3,116,54,2},
        new float[]{81,58,2,84,62,4,82,70,3,86,73,3,116,67,4,126,69,.2f},
        echoBrush[13],echoBrush[14],echoBrush[15],echoBrush[16]
    });}}

    void RiverShot()
    {
        float u=Mathf.SmoothStep(0,1,fight.FilmAge/fight.BossCutLength);
        Vector3 center=World(fight.Mobs[0].Position);
        bool storm=fight.Storm;
        float range=storm?4.23f+u*4.2f:7.41f-u*2.86f;
        var aim=center+Vector3.up*(storm?1.52f:1.08f+.83f*u);
        var dir=Quaternion.Euler(0,storm?17-31*u:-24+20*u,0)*Vector3.back;
        cam.fieldOfView=40;
        cam.transform.position=aim+dir*range+Vector3.up*(storm?.16f+u*2.5f:.71f-1.14f*u);
        cam.transform.LookAt(aim+Vector3.Cross(Vector3.up,dir)*(storm?0:range*.21f));
    }

    AudioSource goodbye;
    void MixGoodbye(ref float field,float dt)
    {
        bool family=Reunion || SendTalk && (sceneStep==SendStep.Dock || sceneStep==SendStep.Mother);
        bool hush=SendTalk && sceneStep>=SendStep.Seal;
        if(family && !goodbye)
        {
            goodbye=TideTrack();
            goodbye.clip=Resources.Load<AudioClip>("PaperGoodbye");
        }
        if(family || hush)field=0;
        if(hush)score.volume=Mathf.MoveTowards(score.volume,0,dt*2);
        if(!goodbye)return;
        if(family && !goodbye.isPlaying)goodbye.Play();
        goodbye.mute=score.mute;
        float vol=Reunion?(KnotMemory?.31f:verse==10?.16f:.44f):family?(Departing && LastLine?.13f:Departing?.54f:.39f):0;
        goodbye.volume=Mathf.MoveTowards(goodbye.volume,vol,dt*(hush?1.6f:.51f));
        if(!family && goodbye.volume==0 && goodbye.isPlaying)goodbye.Stop();
    }
}
