using UnityEngine;
using GYH;

public sealed partial class FerryGame
{
    readonly Mesh[] echoMeshes=new Mesh[4];
    readonly Transform[] echoes=new Transform[2],masks=new Transform[3];
    readonly Material[] veil=new Material[3];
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
        foreach(var mat in veil)Destroy(mat);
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
            if(quests.Echo==EchoStep.Battle)return World(Hill.Ground(0,76.48f))+Vector3.up*1.59f;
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
            float z=quests.Echo==EchoStep.Battle?4.76f:echoTarget==EchoPoint.Chime?2.65f:3.26f;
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
        float t=fight.Time+(EchoTalk?pageTime:0);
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
            mantle=EchoPiece(EchoArt.Part.Mantle);
            masks[0]=EchoPiece(EchoArt.Part.Face);
            var shader=Resources.Load<Shader>("EchoVeil");
            for(int i=0;i<3;i++)veil[i]=new Material(shader);
            veil[0].SetFloat("_Body",1);
            veil[0].renderQueue=2490;
            veil[2].renderQueue=3000;
            mantle.GetComponent<MeshRenderer>().sharedMaterial=veil[0];
            masks[0].GetComponent<MeshRenderer>().sharedMaterial=veil[1];
            for(int i=1;i<3;i++)
            {
                masks[i]=Instantiate(masks[0],transform);
                masks[i].GetComponent<MeshRenderer>().sharedMaterial=veil[2];
            }
        }
        if(!mantle)return;
        var m=fight.EchoFight?fight.Mobs[0]:null;
        float wind=m!=null && m.Warning>0?1-m.Warning/fight.WindupTime:0;
        DisplayHill(mantle.gameObject,boss);
        for(int i=0;i<3;i++)DisplayHill(masks[i].gameObject,boss && (i==0 || wind>.04f));
        if(!boss)return;
        float recoil=m==null?0:m.Flash;
        Vector3 pos=World(m==null?Hill.Ground(0,76.48f):m.Position);
        Vector3 d=m==null?Vector3.back:World(motor.Position)-pos;
        d.y=0;
        Quaternion facing=d.sqrMagnitude>.001f?Quaternion.LookRotation(d):Quaternion.identity;
        Vector3 center=pos+Vector3.up*(.065f*Mathf.Sin(t*2.3f)+wind*.13f);
        mantle.SetPositionAndRotation(center,facing);
        Quaternion tilt=Quaternion.Euler(-wind*14-recoil*65,Mathf.Sin(t)*6,5+Mathf.Sin(t*1.5f)*4-wind*9);
        masks[0].SetPositionAndRotation(center+facing*new Vector3(0,2.133f,.057f),facing*tilt);
        for(int i=0;i<3;i++)
        {
            veil[i].SetFloat("_Clock",t);
            veil[i].SetFloat("_Warn",wind);
            veil[i].SetFloat("_Hurt",recoil*6);
        }
        if(wind<=.04f)return;
        veil[2].SetFloat("_Copy",Mathf.Lerp(.96f,.20f,Mathf.SmoothStep(0,1,wind*2)));
        for(int i=1;i<3;i++)
        {
            int s=i==1?-1:1;
            masks[i].SetPositionAndRotation(center+facing*new Vector3(s*(.38f+.77f*wind),2.194f+.116f*s,-.18f),
                facing*Quaternion.Euler(-wind*12,s*32,-s*15));
        }
    }
}
