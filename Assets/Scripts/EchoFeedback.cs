using GYH;
using UnityEngine;

sealed partial class CombatFeedback
{
    AudioSource mother;
    int voices,seals;
    bool extinguished;

    // Play one voice at a time. Panning follows the origin in camera space, not world X.
    public void MotherLine(int line,float pan)
    {
        if(!mother)
        {
            mother=gameObject.AddComponent<AudioSource>();
            mother.playOnAwake=false;
        }
        mother.Stop();
        mother.mute=Muted;
        mother.clip=sounds[(int)Cue.Mother0+line];
        mother.volume=.88f;
        mother.panStereo=pan;
        if(CaptureFrame>=0)Debug.Log("GYH pan "+CaptureFrame+" "+pan.ToString("F4",System.Globalization.CultureInfo.InvariantCulture));
        if(CaptureFrame>=0)Debug.Log("GYH cue "+CaptureFrame+" Mother"+line+" 0.88");
        mother.Play();
    }
    public void QuietMother()
    {
        if(!mother || !mother.clip)return;
        if(CaptureFrame>=0)Debug.Log("GYH quiet "+CaptureFrame);
        mother.Stop();
        mother.clip=null;
    }
    void EchoCues(Encounter f,bool start)
    {
        if(start)
        {
            voices=seals=0;
            extinguished=false;
            QuietMother();
            if(f.EchoFight)MotherLine(0,-.27f);
        }
        if(!f.EchoFight)return;
        if(f.Finished){QuietMother();return;}
        if(f.ShrineDark && !extinguished)
        {
            QuietMother();
            extinguished=true;
            Play(Cue.TempleBell,.94f);
            Play(Cue.Resonance,.56f);
        }
        if(voices!=f.VoiceCalls)
        {
            voices=f.VoiceCalls;
            float x=Vector3.Dot(P(f.VoiceRoot-f.Player.Position).normalized,cam.transform.right);
            MotherLine(f.ShrineDark?2:1,Mathf.Clamp(x*1.54f,-.76f,.76f));
        }
        if(seals!=f.SealsBroken)
        {
            seals=f.SealsBroken;
            QuietMother();
            Play(Cue.TempleBell,.63f);
        }
    }

    void SoundFronts(Encounter f)
    {
        var m=f.Mobs[0];
        var p=P(m.Position);
        var voice=p+up*1.79f;
        float t=f.EchoClock;
        Color lilac=new Color(.74f,.48f,1);
        Color cry=f.ShrineDark?new Color(1,.23f,.48f):new Color(1,.47f,.21f);
        if(f.BossFilm>0)
        {
            if(f.ShrineDark)
            {
                for(int i=0;i<2;i++)
                {
                    float age=f.FilmAge-(i==0?.36f:.8f);
                    if(age>=0 && age<1)
                        Scatter(P(i==0?Hill.West:Hill.East)+up*1.41f,age,1,pool,32,1.14f);
                }
            }
            for(int j=0;j<36;j++)
            {
                var a=p+Ring(j*2.4f+t)*1.39f+up*Mathf.Repeat(t*.76f+j*.17f,3);
                Glow(a,.09f,j%2==1?pool:lilac,.72f);
            }
            return;
        }
        if(f.Calling)
        {
            for(int i=0;i<3;i++)
            {
                bool real=f.SourceLit && i==f.SourceSlot;
                float intensity=f.SourceLit && !real?.22f:1;
                Color tone=real?gold:lilac;
                Vector3 ground=P(f.VoiceSpot(i));
                Vector3 core=ground+up*(1.38f+.068f*Mathf.Sin(4*t+i));
                Glow(core,.89f,tone,intensity*.63f);
                Glow(core,.29f,tone,intensity);
                Glow(core,.135f,Color.white,intensity);
                for(int j=0;j<28;j++)
                {
                    float a=j*.2244f+t*2+i;
                    Vector3 point=core+right*(Mathf.Cos(a)*.34f)+up*(Mathf.Sin(a)*.34f);
                    Streak(point,(right*(-Mathf.Sin(a))+up*Mathf.Cos(a))*.048f,.018f,tone,intensity);
                }
                for(int j=0;j<20;j++)
                {
                    float u=Mathf.Repeat(j*.07f+t*.8f,1);
                    Glow(core+Ring(i+j*2.4f+t*6)*(.19f*(1-u))+up*(.63f*u),.132f*(1-u),tone,intensity);
                }
                if(!real)continue;
                FloorRing(ground+up*.13f,.83f,t,pool,.9f,1);
                for(int j=0;j<32;j++)
                {
                    float u=Mathf.Repeat(j/32f-t*.64f,1);
                    Glow(Vector3.Lerp(core,voice,u)+up*Mathf.Sin(Mathf.PI*u)*.42f,.064f,pool,.9f);
                }
            }
        }
        if(f.Stunned>0)
        {
            float age=f.SealAge;
            if(age<.7f)Scatter(P(f.VoiceRoot)+up*1.38f,age,.7f,gold,45,1.34f);
            FloorRing(p+up*.123f,1.57f,-t,gold,.73f,1);
        }
        if(m.Warning>0)
        {
            float u=1-m.Warning/f.ChargeTime;
            Glow(voice,.35f+u*.78f,cry,.81f);
            CryRing(p,(1.54f-u*1.23f)/.84f,cry,.93f);
            for(int i=0;i<18;i++)
                Glow(voice+Ring(i*.349f-t*4)*(1-u)*1.04f+up*Mathf.Sin(t*6+i)*.19f,.084f,cry,.8f);
        }
        foreach(var front in f.Sounds)
        {
            float radius=front.Radius;
            if(radius<=0)continue;
            float alpha=Mathf.Clamp01((11-radius)*.85f);
            CryRing(p,radius/.84f,cry,alpha);
            CryRing(p,(radius-.18f)/.84f,gold,alpha*.54f);
            CryRing(p,(radius-.39f)/.84f,cry,alpha*.39f);
            for(int i=0;i<100;i++)
            {
                Vector3 a=p+Ring(i*.062832f)*radius;
                float h=.11f+.18f*Mathf.Pow(Mathf.Sin(i*.31f+t*9),4);
                a.y=Hill.Height(a.z)+.12f+h;
                Streak(a,up*h,.035f,cry,.79f*alpha);
            }
        }
    }
}
