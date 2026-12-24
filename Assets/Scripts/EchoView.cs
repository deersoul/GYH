using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    readonly Mesh[] echoMeshes=new Mesh[2];
    readonly Transform[] echoes=new Transform[2],afterVoices=new Transform[2];
    Transform windBell,mantle;
    AudioClip call,answer;
    Transform EchoPiece(EchoArt.Part part)
    {
        string name="Echo "+part;
        echoMeshes[(int)part]=MakeMesh(name,new EchoArt(part),false);
        var obj=transform.Find(name);
        obj.gameObject.layer=2;
        return obj;
    }
    void ReleaseEcho()
    {
        foreach(var mesh in echoMeshes)Destroy(mesh);
        Destroy(call);Destroy(answer);
    }
    static AudioClip EchoNotes(bool falseVoice)
    {
        const int rate=24000;
        var data=new float[rate*2];
        for(int j=0;j<3;j++)
        {
            float hz=falseVoice?587.33f:j==0?587.33f:j==1?493.88f:392f;
            int first=(int)(rate*j*.36f);
            for(int i=first;i<data.Length;i++)
            {
                float t=(i-first)/(float)rate,phase=t*hz*Mathf.PI*2;
                float tone=Mathf.Sin(phase)+.42f*Mathf.Sin(phase*2.01f)+.17f*Mathf.Sin(phase*3.91f);
                if(falseVoice)tone+=.6f*Mathf.Sin(phase*1.016f);
                data[i]+=.23f*tone*Mathf.Exp(-3.6f*t)*Mathf.Min(1,t*190)*Mathf.Min(1,(data.Length-i)/1200f);
            }
        }
        AudioClip clip=AudioClip.Create(falseVoice?"Mirror call":"Mother's chime",data.Length,1,rate,false);
        clip.SetData(data,0);
        return clip;
    }
    void SoundEcho(bool mimic)
    {
        if(feedback.Muted)return;
        if(!call){call=EchoNotes(true);answer=EchoNotes(false);}
        var source=windBell.GetComponent<AudioSource>();
        source.Stop();
        source.clip=mimic?call:answer;
        source.Play();
    }
    static readonly Vector3 bellPoint=World(Hill.Door)+new Vector3(0,2.34f,-.02f);
    Vector3 EchoFocus
    {
        get
        {
            if(echoTarget==EchoPoint.Darae)return World(FerryQuests.Survivor)+Vector3.up*1.59f;
            if(echoTarget==EchoPoint.Chime)return bellPoint-Vector3.up*.13f;
            if(quests.Echo==EchoStep.Battle)return World(Hill.Ground(0,76.48f))+Vector3.up*2.12f;
            return World(echoTarget==EchoPoint.West?Hill.West:Hill.East)+Vector3.up*1.53f;
        }
    }
    void EchoCamera()
    {
        if(echoTarget==EchoPoint.Darae)
        {
            var rot=Quaternion.Euler(0,162,0);
            cam.transform.position=EchoFocus+rot*new Vector3(.27f,.07f,2.86f);
            cam.transform.LookAt(EchoFocus+rot*new Vector3(-.64f,-.32f,0));
        }
        else
        {
            float z=quests.Echo==EchoStep.Battle?3.14f:echoTarget==EchoPoint.Chime?2.65f:3.26f;
            cam.transform.position=EchoFocus+new Vector3(.08f,.01f,-z);
            cam.transform.LookAt(EchoFocus+new Vector3(z*.256f,-.12f,0));
        }
        cam.fieldOfView=32;
    }
    void SyncEcho()
    {
        bool active=motor.Willow && quests.EchoOpen && page!=Page.Sailing && !portrait && !inspectKeeper;
        bool lit=active && fight.LanternLit;
        if(!windBell)
        {
            if(!active)return;
            windBell=EchoPiece(EchoArt.Part.Chime);
            windBell.position=bellPoint;
            var source=windBell.gameObject.AddComponent<AudioSource>();
            source.playOnAwake=false;
            echoes[0]=EchoPiece(EchoArt.Part.Ripple);
            echoes[1]=Instantiate(echoes[0],transform);
        }
        float t=fight.EchoFight?fight.EchoClock:fight.Time+(EchoTalk?pageTime:0);
        DisplayHill(windBell.gameObject,lit && village && quests.Echo>=EchoStep.Chime && quests.Echo<=EchoStep.Farewell);
        windBell.rotation=Quaternion.Euler(0,180+Mathf.Sin(2*t)*14,Mathf.Sin(4*t)*6);
        for(int i=0;i<2;i++)
        {
            bool ripple=lit && (quests.Echo==EchoStep.Listen || quests.Echo==EchoStep.Choose);
            DisplayHill(echoes[i].gameObject,ripple);
            if(!ripple)continue;
            float pulse=Mathf.Repeat(t*.82f+i*.31f,1);
            echoes[i].position=World(i==0?Hill.West:Hill.East)+Vector3.up*(1.14f+pulse*.76f);
            echoes[i].localScale=Vector3.one*(.45f+.34f*Mathf.Sin(pulse*Mathf.PI));
        }
        bool boss=active && (fight.EchoFight || (EchoTalk && echoTarget==EchoPoint.West && quests.Echo==EchoStep.Battle));
        if(boss && !mantle)
        {
            mantle=SpiritFigure(transform,Apparition.Echo,out echoGhostInk);
            mantle.localScale=Vector3.one*1.38f;
            afterVoices[0]=SpiritFigure(transform,Apparition.Afterimage,out echoTraceInk);
            afterVoices[0].localScale=Vector3.one*1.22f;
            afterVoices[1]=Instantiate(afterVoices[0],transform);
        }
        if(!mantle)return;
        var m=fight.EchoFight?fight.Mobs[0]:null;
        float wind=m!=null && m.Warning>0?1-m.Warning/fight.WindupTime:0;
        if(fight.Calling)wind=.78f+.2f*Mathf.Sin(t*6);
        if(fight.EchoFight && fight.BossFilm>0)wind=Mathf.Sin(Mathf.PI*fight.FilmAge/fight.BossCutLength);
        DisplayHill(mantle.gameObject,boss);
        foreach(var voice in afterVoices)DisplayHill(voice.gameObject,boss && wind>.04f);
        if(!boss)return;
        Vector3 pos=World(m==null?Hill.Ground(0,76.48f):m.Position);
        Vector3 d=m==null?Vector3.back:World(motor.Position)-pos;
        d.y=0;
        Quaternion facing=d.sqrMagnitude>.001f?Quaternion.LookRotation(d):Quaternion.identity;
        Vector3 center=pos+Vector3.up*(.094f+.05f*Mathf.Sin(t*2.3f)+wind*.11f);
        if(fight.Stunned>0)
        {
            float bend=Mathf.Clamp01(fight.Stunned*3);
            center-=Vector3.up*(.38f*bend);
            facing*=Quaternion.Euler(24*bend,0,0);
        }
        mantle.SetPositionAndRotation(center,facing);
        RitualPose(echoGhostInk,wind,m==null?0:m.Splash/.23f,m==null?0:m.Flash);
        if(wind<=.04f)return;
        RitualPose(echoTraceInk,wind,0,0);
        for(int j=0;j<2;j++)
        {
            int s=j==0?-1:1;
            afterVoices[j].SetPositionAndRotation(center+facing*new Vector3(s*(.36f+.72f*wind),.24f+.11f*s,-.34f),
                facing*Quaternion.Euler(4,s*24,-s*9));
        }
    }
}
