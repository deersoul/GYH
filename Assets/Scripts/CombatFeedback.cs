using UnityEngine;
using UnityEngine.Rendering;
using GYH;

// One transient mesh for all lights, seals, streaks, foam and dust. The
// simulation owns damage and cooldowns. Rendering only reads those events.
sealed partial class CombatFeedback : MonoBehaviour
{
    const int Capacity=960;
    readonly Vector3[] points=new Vector3[Capacity*4], uv=new Vector3[Capacity*4];
    readonly Color32[] colors=new Color32[Capacity*4];
    readonly int[] indices=new int[Capacity*6];
    static readonly Color gold=new Color(1,.56f,.095f), fire=new Color(1,.126f,.026f),
        pool=new Color(.23f,.79f,1),white=new Color(1,.89f,.56f);
    readonly Vector3 up=Vector3.up;
    Vector3 right,vertical,forward;
    Mesh mesh;
    Material lightInk,echoInk;
    int count;
    Camera cam;
    AudioSource audioBus;
    readonly AudioClip[] sounds=new AudioClip[(int)Cue.Count];
    enum Cue {Step,Throw,Strike,Roll,Oar,Wave,Hurt,Lotus,Brand,Ember,LevelUp,TigerCall,TigerSnarl,TigerPounce,QuestAccept,QuestComplete,TempleBell,Perfect,Counter,Resonance,Mother0,Mother1,Mother2,Mother3,Mother4,Count}
    bool hadTide,hadRage;
    int ambushes,judgments,tears,rides,slashes,arrows,chargeLine;
    int perfect,bells,cast,hit,roll,beat,wave,lotus,brand,burn,hp,foot,level,calls;
    const float SlowSeconds=.26f;
    float slowLeft,pause,shock,rollStart,impactTime;
    Vector3 dustOrigin;
    Encounter previous;
    public bool Muted { get {return audioBus.mute;} set {audioBus.mute=value;if(mother)mother.mute=value;} }
    public void Setup(Camera main,bool silent)
    {
        cam=main;
        mesh=new Mesh{name="Talisman light"};
        mesh.MarkDynamic();
        lightInk=new Material(Resources.Load<Shader>("SpellLight"));
        echoInk=new Material(Resources.Load<Shader>("Echo"));
        var obj=new GameObject("Combat signs");
        obj.transform.SetParent(transform,false);
        obj.layer=2;
        obj.AddComponent<MeshFilter>().sharedMesh=mesh;
        var render=obj.AddComponent<MeshRenderer>();
        render.sharedMaterial=lightInk;
        render.shadowCastingMode=ShadowCastingMode.Off;
        render.receiveShadows=false;
        for(int j=0;j<Capacity;j++)
        {
            int n=4*j,a=6*j;
            indices[a]=indices[a+3]=n;indices[a+1]=n+1;
            indices[a+2]=indices[a+4]=n+2;indices[a+5]=n+3;
        }
        for(int i=0;i<sounds.Length;i++)
        {
            sounds[i]=Resources.Load<AudioClip>("Combat/"+(Cue)i);
            if(!sounds[i]) throw new System.Exception("Missing sound "+(Cue)i);
        }
        audioBus=gameObject.AddComponent<AudioSource>();
        audioBus.playOnAwake=false;
        audioBus.spatialBlend=0;
        Muted=silent;
        Debug.Log("GYH sound effects loaded "+sounds.Length);
    }
    public int CaptureFrame=-1;
    void Play(Cue cue,float gain=1)
    {
        if(CaptureFrame>=0)Debug.Log("GYH cue "+CaptureFrame+" "+cue+" "+(gain*.75f).ToString("F4",System.Globalization.CultureInfo.InvariantCulture));
        audioBus.PlayOneShot(sounds[(int)cue],gain*.75f);
    }
    public void FishingSound(CastStage state)
    {
        switch(state)
        {
            case CastStage.Waiting:Play(Cue.Throw,.51f);break;
            case CastStage.Bite:Play(Cue.Oar,.91f);Play(Cue.QuestAccept,.71f);break;
            case CastStage.Reel:Play(Cue.Throw,.6f);break;
            case CastStage.Lift:Play(Cue.Oar,.95f);break;
            case CastStage.Caught:Play(Cue.QuestComplete,.88f);break;
            case CastStage.Stone:Play(Cue.Step,.87f);break;
            case CastStage.Lost:Play(Cue.Strike,.5f);break;
        }
    }
    public void TuhoSound(int points)
    {
        Play(points<0?Cue.Throw:points==10?Cue.QuestComplete:points==3?Cue.Strike:Cue.Step,.73f);
    }
    public void QuestSound(bool completed)
    {
        Play(completed?Cue.QuestComplete:Cue.QuestAccept,completed?.86f:.74f);
    }
    public float Pause(float dt)
    {
        // Integrate a linear ramp from 30% speed to full speed independently
        // of frame rate. Only the encounter slows, never UI, music or skill clocks.
        float hold=Mathf.Min(pause,dt*.98f);
        pause-=hold;
        float span=Mathf.Min(dt-hold,slowLeft);
        float slow=span*.70f*(slowLeft-.5f*span)/SlowSeconds;
        slowLeft-=span;
        return hold+slow;
    }
    void Impact(float seconds,float amplitude)
    {
        pause=Mathf.Max(pause,seconds);
        shock=Mathf.Max(shock,amplitude);
        impactTime=Time.unscaledTime;
    }
    static Vector3 P(V v){return new Vector3(v.x,v.y,v.z);}
    static Vector3 Ring(float a){return new Vector3(Mathf.Sin(a),0,Mathf.Cos(a));}
    static float Frac(float f){return f-Mathf.Floor(f);}
    void Events(Encounter f)
    {
        EchoCues(f,f!=previous);
        if(f!=previous && f.Surge)Play(Cue.Wave,.86f);
        if(f!=previous)
        {
            previous=f;
            bells=calls=cast=hit=roll=beat=wave=lotus=brand=burn=foot=0;
            hp=f.Hero.MaxHealth;
            level=f.StartingLevel;
            perfect=0;
            hadTide=hadRage=false;
            ambushes=judgments=tears=rides=slashes=arrows=chargeLine=0;
            struckVow=false;staffBeat=0;
            slowLeft=pause=shock=0;
            rollStart=-10;
            echoAt=-10;
        }
        if(f.General)
        {
            if(rides!=f.Charges){rides=f.Charges;Play(Cue.Roll,.83f);}
            if(slashes!=f.Swings){slashes=f.Swings;Play(Cue.Oar,.91f);}
            if(arrows!=f.Flights){arrows=f.Flights;Play(Cue.Strike,.6f);}
            if(f.Columns && chargeLine==f.Cavalry){chargeLine++;Play(Cue.Resonance,.85f);}
        }
        if(f.Hero.Level>level){level=f.Hero.Level;Play(Cue.LevelUp);}
        if(f.Casts!=cast) Play(Cue.Throw,.78f);
        if(f.Hits!=hit)
        {
            Play(f.CounterHit?Cue.Counter:Cue.Strike,.86f);
            if(f.CounterHit)Impact(.065f,.063f);
            else Impact(.038f,.032f);
        }
        if(f.LotusCasts!=lotus)
        {
            Play(Cue.Lotus);
            if(f.LotusHits>0)Impact(.054f,.051f);
        }
        if(f.BrandCasts!=brand) Play(Cue.Brand);
        if(f.BurnTicks!=burn && f.BurnAge<.2f)
        {
            bool ignition=f.BrandAge<.5f;
            Play(Cue.Ember,ignition?1:.66f);
            if(ignition)Impact(.034f,.036f);
        }
        if(f.PerfectDodges!=perfect)
        {
            perfect=f.PerfectDodges;
            Play(Cue.Perfect);
            slowLeft=SlowSeconds;
            Impact(.028f,.033f);
        }
        if(f.Bells!=bells){Play(Cue.TempleBell,.95f);bells=f.Bells;}
        if(ambushes!=f.Ambushes){ambushes=f.Ambushes;Play(Cue.Roll,.45f);}
        if(f.Enraged && !hadRage){hadRage=true;Play(Cue.TigerSnarl);Play(Cue.TigerPounce,.59f);}
        if(f.Calls!=calls){Play(f.Trial?Cue.Resonance:Cue.TigerCall,.75f);calls=f.Calls;}
        if(f.Trial && judgments!=f.Judgments){judgments=f.Judgments;Play(Cue.TempleBell,.84f);}
        if(f.Trial && tears!=f.BrokenSeals){tears=f.BrokenSeals;Play(Cue.Counter,.68f);Impact(.049f,.039f);}
        if((f.HighTide || f.Storm) && !hadTide){hadTide=true;Play(Cue.TempleBell,.78f);Play(Cue.Wave,.8f);}
        if(f.Waves!=wave && f.KeeperDuel && !f.CastingSurf){Play(Cue.Throw);Play(Cue.Oar,.84f);Impact(0,.031f);}
        else if(f.Waves!=wave && f.Trial)Play(f.Chains?Cue.Oar:Cue.Throw,.81f);
        else if(f.Waves!=wave && f.EchoFight)Play(Cue.Resonance,.84f);
        else if(f.Waves!=wave){ Play(f.Tiger?Cue.TigerPounce:Cue.Wave,f.PerfectAge<.15f?.44f:1); Impact(0,.023f); }
        if(f.OarBeats!=beat)Play(f.Tiger?Cue.TigerSnarl:Cue.Oar,.85f);
        if(f.Health<hp){Play(Cue.Hurt); Impact(.043f,.058f);}
        if(f.Rolls!=roll)
        {
            Play(Cue.Roll);
            rollStart=f.Time;
            dustOrigin=P(f.Player.Position);
        }
        int step=Mathf.FloorToInt(f.Player.Stride/Mathf.PI);
        if(step!=foot && !f.Player.Rolling && f.Player.Speed>.6f)
            Play(Cue.Step,step%2==1?.55f:.45f);
        cast=f.Casts;hit=f.Hits;roll=f.Rolls;beat=f.OarBeats;wave=f.Waves;
        hp=f.Health;lotus=f.LotusCasts;brand=f.BrandCasts;burn=f.BurnTicks;foot=step;
        float age=Time.unscaledTime-impactTime;
        if(age<.17f && shock>0)
        {
            float s=shock*Mathf.Pow(1-age/.17f,2);
            cam.transform.position+=s*(cam.transform.right*(.54f*Mathf.Cos(age*91))+up*(.63f*Mathf.Sin(age*81))+cam.transform.forward*Mathf.Cos(age*52));
        }
        else shock=0;
    }
    void Quad(Vector3 p,Vector3 x,Vector3 y,Color tint,float opacity,int kind=0)
    {
        if(opacity<=0 || count>=Capacity)return;
        int n=count++*4;
        points[n]=p-x-y;points[n+1]=p+x-y;points[n+2]=p+x+y;points[n+3]=p-x+y;
        uv[n]=new Vector3(-1,-1,kind);uv[n+1]=new Vector3(1,-1,kind);
        uv[n+2]=new Vector3(1,1,kind);uv[n+3]=new Vector3(-1,1,kind);
        tint.a=Mathf.Clamp01(opacity);
        colors[n]=colors[n+1]=colors[n+2]=colors[n+3]=tint;
    }
    void Glow(Vector3 at,float size,Color color,float strength)
    {
        Quad(at,right*size,vertical*size,color,strength);
    }
    void FloorRing(Vector3 at,float size,float turn,Color color,float alpha,int type=3)
    {
        Quad(at,Ring(turn)*size,Ring(turn+1.570796f)*size,color,alpha,type);
    }
    void Streak(Vector3 at,Vector3 axis,float width,Color color,float alpha)
    {
        Quad(at,Vector3.Cross(axis,forward).normalized*width,axis,color,alpha);
    }
    void Scatter(Vector3 origin,float age,float duration,Color tint,int n,float span)
    {
        if(age<0 || age>=duration)return;
        float u=age/duration, fade=1-u;
        for(int j=0;j<n;j++)
        {
            float k=Frac(j*.382f+.71f);
            Vector3 d=Ring(2.4f*j)*(.3f+k)+up*(.1f+1.24f*Mathf.Sin(j*7.15f));
            Vector3 p=origin+span*(d*(.1f+u*(1.7f-u))-up*(.63f*u*u));
            Streak(p,d*(.035f+fade*fade*.19f)*span,.023f+.026f*k,j%4==0?white:tint,fade);
        }
    }
    Vector3 Contact(Encounter f,int id)
    {
        Vector3 target=P(f.Ground(id));
        Vector3 toward=(P(f.Player.Position)-target).normalized;
        if(f.Training)return target+up*1.16f+toward*.33f;
        return target+up*(id<0?1.49f+.05f*Mathf.Sin(2.9f*f.Time):.92f+.079f*Mathf.Sin(id*1.92f+f.Time*2.75f))
            +toward*(id<0?.445f:.34f);
    }
    // Project the warning circle onto both the incline and the level courtyard.
    void CryRing(Vector3 p,float r,Color tint,float opacity)
    {
        if(r<.001f)return;
        float cut=Mathf.Clamp(72.5f+Hill.RoadLength,p.z-r,p.z+r);
        for(int i=0;i<2;i++)
        {
            float lo=i==0?p.z-r:cut,hi=i==0?cut:p.z+r;
            if(hi-lo<.001f || count>=Capacity)continue;
            float y0=Hill.Height(lo)+.142f,y1=Hill.Height(hi)+.142f;
            int n=count*4;
            Quad(new Vector3(p.x,(y0+y1)*.5f,(lo+hi)*.5f),Vector3.right*r,
                new Vector3(0,(y1-y0)*.5f,(hi-lo)*.5f),tint,opacity,3);
            uv[n].y=uv[n+1].y=(lo-p.z)/r;
            uv[n+2].y=uv[n+3].y=(hi-p.z)/r;
        }
    }
    void DrownedEffects(Encounter f)
    {
        for(int i=0;i<f.Mobs.Length;i++)
        {
            var m=f.Mobs[i];
            if(f.Trial && i==1 || f.Roaming && (m.Position-f.Player.Position).Length>21)continue;
            if(f.Veiled || (f.Player.Vale && !f.Player.Temple && !f.Player.Road && !f.Player.WolhaVillage && !f.Player.Garden && !f.Trial && i==0 && m.Temperament==Encounter.Temper.Watch))continue;
            if(f.Surge && i==0)
            {
                RiverAttack(f);
                continue;
            }
            Vector3 origin=P(m.Position);
            if(m.Hp<=0)
            {
                Scatter(origin+up*.85f,m.DeathAge,.6f,pool,21,.91f);
                continue;
            }
            if(f.SleepEcho>0)
            {
                float progress=1-f.SleepEcho/Encounter.EchoDelay;
                Vector3 echo=P(f.SleepMark)+up*.111f;
                FloorRing(echo,f.SleepRadius,0,fire,.96f);
                FloorRing(echo,f.SleepRadius*progress,0,gold,.87f);
                for(int k=0;k<12;k++){
                    float a=k*Mathf.PI/6+progress;
                    Glow(echo+new Vector3(Mathf.Cos(a),0,Mathf.Sin(a))*(f.SleepRadius*.83f)+up*.46f*(1-progress),.127f,fire,.94f);
                }
            }
            bool commander=f.General && i==0;
            if(i!=0 || !f.MobBoss || f.BannerTarget!=0)
            {
                float ratio=m.Hp/(float)f.MaximumHp(i);
                Vector3 top=origin+up*(f.DreamLord?3.84f:f.InkJudge?3.56f:f.Jailers?2.68f:f.Oblivion?3.36f:f.FareHunt?2.48f:f.Player.Road?2.46f:
                    f.Player.Vale && (i==3 || i>=Hollow.First)?(i==8?2.68f:2.41f):f.Player.Vale?2.08f:1.98f);
                Quad(top,right*.383f,vertical*.036f,new Color(.085f,.042f,.032f),.94f,5);
                Quad(top-right*(.36f*(1-ratio)),right*(.36f*ratio),vertical*.017f,
                    m.Flash>.016f?white:new Color(.96f,.23f,.126f),1,5);
            }
            if(f.FareHunt)
            {
                var mist=new Color(.33f,.54f,.62f);
                for(int k=0;k<7;k++)
                {
                    float phase=i*3.3f+k*2.39f+f.Time*.67f;
                    float age=Mathf.Repeat(k*.38f+f.Time*.27f,1);
                    Vector3 wisp=origin+Ring(phase)*(.19f+age*.24f)+up*(.1f+.32f*age);
                    Quad(wisp,right*.49f,vertical*(.12f+.24f*age),mist,.18f*Mathf.Sin(age*Mathf.PI),4);
                    Streak(wisp+up*(age*.87f),up*.056f,.011f,pool,.39f*(1-age));
                }
            }
            else FloorRing(origin+up*(f.Nets?.09f:.047f),f.Nets?.97f:.565f,0,pool,.38f);
            if(f.SoulBell>0)
            {
                float u=1-f.SoulBell/Encounter.BellTime;
                Vector3 center=P(Ruins.Court)+up*.1f;
                FloorRing(center,Ruins.Radius/.84f,0,fire,.93f);
                FloorRing(center,(1-u)*Ruins.Radius/.84f,0,fire,.92f);
                if(f.LanternLit)
                {
                    Vector3 safe=P(f.Refuge)+up*.125f;
                    FloorRing(safe,Ruins.RefugeRadius/.84f,0,gold,1);
                    FloorRing(safe,(Ruins.RefugeRadius-.16f)/.84f,0,gold,.55f);
                    for(int k=0;k<26;k++)
                        Glow(safe+Ring(k*2.4f+f.Time)*1.56f+up*Mathf.Repeat(f.Time+k*.17f,.89f),.21f,gold,.79f);
                }
                continue;
            }
            if(f.ReleaseGuards && f.ChainStun>0)
            {
                Vector3 centre=P(m.Position)+up*1.94f;
                for(int k=0;k<7;k++)Glow(centre+Ring(k*.8976f+f.Time*4)*.43f,.17f,gold,.9f);
            }
            if(m.Warning>0 || m.Splash>0)
            {
                float u=m.Warning>0?1-m.Warning/(f.Gatekeeper?f.StaffTime:commander?f.RoadDelay:f.WindupTime):1;
                Vector3 mark=P(m.Strike)+up*.091f;
                float size=(f.Gatekeeper?f.StaffRadius:commander?f.AttackRadius:f.StrikeRadius)/.84f;
                if(f.ReleaseGuards)
                {
                    Vector3 hand=P(m.Position)+up*1.21f;
                    int spread=f.ChainFan?1:0;
                    for(int k=-spread;k<=spread;k++)
                    {
                        Vector3 seal=P(f.ChainMark(m,k))+up*.091f;
                        if(k!=0)
                        {
                            FloorRing(seal,size,0,fire,.89f);
                            FloorRing(seal,size*u,0,gold,.78f);
                        }
                        for(int j=0;j<18*u;j++)
                        {
                            float v=j/18f;
                            Glow(Vector3.Lerp(hand,seal,v)+up*(.63f*Mathf.Sin(v*Mathf.PI)*(1-u)),.117f,j%2==0?gold:fire,.86f);
                        }
                        if(m.Splash>0)Scatter(seal+up*.32f,.23f-m.Splash,.23f,gold,15,1.46f);
                    }
                }
                if(commander && f.Columns)continue;
                if(commander && f.Charging)
                {
                    Vector3 start=P(f.DashFrom)+up*.084f,end=P(f.DashTo)+up*.084f;
                    Vector3 axis=(end-start)*.5f,side=Vector3.Cross(up,axis.normalized);
                    Quad(start+axis,axis,side*1.46f,fire,.23f,5);
                    for(int edge=-1;edge<=1;edge+=2)
                        Quad(start+axis+side*(edge*1.46f),axis,side*.042f,fire,.94f,5);
                    Quad(start+axis*u,axis*u,side*.065f,gold,.88f,5);
                    FloorRing(end,1.46f/.84f,0,fire,.86f);
                }
                else if((f.Trial || f.Sentencer || f.InkJudge || f.DreamLord) && f.Chains)
                {
                    Vector3 axis=P(f.ChainAxis),side=Vector3.Cross(up,axis);
                    Vector3 start=P(f.ChainOrigin)+up*.1f;
                    Quad(start+axis*6.3f,axis*6.7f,side*1.12f,fire,.26f,5);
                    for(int j=-1;j<=1;j+=2)
                        Quad(start+axis*6.3f+side*(j*1.12f),axis*6.7f,side*.047f,fire,.94f,5);
                    for(int j=0;j<26*u;j++)Glow(start+axis*(j*.5f),.2f,gold,.82f);
                }
                else
                {
                    FloorRing(mark,size,0,fire,.79f);
                    FloorRing(mark,size*u,0,gold,.68f);
                }
                if(f.SplitStrike)
                {
                    for(int side=-1;side<=1;side+=2)
                    {
                        Vector3 at=P(f.EchoMark(side))+up*.091f;
                        FloorRing(at,size,0,fire,.94f);
                        FloorRing(at,size*u,0,gold,.71f);
                        if(m.Splash>0)Scatter(at+up*.47f,.32f-m.Splash,.32f,fire,21,1.31f);
                    }
                }
                if(f.Nets)
                {
                    // Tighten a glowing diamond mesh over the exact impact disc.
                    float radius=f.StrikeRadius*u;
                    for(int j=-3;j<=3;j++)
                    {
                        float d=.255f*j;
                        float length=radius*Mathf.Sqrt(1-d*d);
                        for(int k=0;k<2;k++)
                        {
                            Vector3 axis=Ring(k*1.5708f+.74f),side=Vector3.Cross(up,axis);
                            Quad(mark+side*(d*radius),axis*length,side*.012f,fire,.21f+.32f*u,5);
                        }
                    }
                }
                if(m.Splash>0) Scatter(mark+up*.31f,.26f-m.Splash,.26f,pool,14,.91f);
            }
        }
    }
    void WaterSkin(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Color tint,float fade,float low,float high)
    {
        if(count>=Capacity || fade<=0)return;
        int n=count++*4;
        points[n]=a;points[n+1]=b;points[n+2]=c;points[n+3]=d;
        uv[n]=uv[n+1]=uv[n+2]=uv[n+3]=new Vector3(0,0,5);
        tint.a=fade*low;
        colors[n]=colors[n+1]=tint;
        tint.a=fade*high;
        colors[n+2]=colors[n+3]=tint;
    }
    void TigerMist(Encounter f)
    {
        bool gone=f.State==ActionState.Vanish;
        float t=f.TigerClock;
        Color cold=new Color(.32f,.51f,.74f);
        if(f.BossFilm>0)
        {
            float roar=Mathf.Sin(Mathf.PI*f.FilmAge/f.BossCutLength);
            Color tint=f.Enraged?fire:cold;
            var origin=P(f.Ghost);
            for(int j=0;j<54;j++)
            {
                float u=Frac(.52f*t+j*.61f);
                var point=origin+Ring(j*2.4f+t*.34f)*(1.27f+u*1.9f)+up*(.07f+u*(j%3==0?2.22f:.42f));
                if(j%3==0)Glow(point,.074f,tint,1-u);
                else Quad(point,right*1.4f,up*.36f,tint,.17f*(1-u),4);
            }
            if(f.Enraged)FloorRing(origin+up*.07f,.31f+f.FilmAge*3.2f,0,fire,.78f*roar);
            return;
        }
        if(gone || f.Images)
        {
            int total=gone?1:3;
            for(int i=0;i<total;i++)
            {
                Vector3 p=P(gone?f.FadeFrom:i==0?f.Ghost:i==1?f.Lure:f.SecondLure);
                float age=gone?f.VanishTime-f.Remaining:f.SplitAge;
                Color tint=gone?cold:!f.LanternLit?cold:i==0?pool:new Color(.36f,.31f,.64f);
                for(int j=0;j<23;j++)
                {
                    float u=Frac(j*.47f+t*.72f);
                    Vector3 q=p+Ring(j*2.4f+t)*(1+u*.66f)+up*(.24f+u*u*1.24f);
                    if(j%3==0)Glow(q,.088f,tint,1-u);
                    else Quad(q,right*(.56f+u*.56f),up*.51f,tint,(1-u)*(.27f+Mathf.Clamp01(1-age*2)),4);
                }
            }
        }
        if(f.State==ActionState.Warning)
        {
            float u=Mathf.Clamp01(1-f.Remaining/f.WarningLength);
            Vector3 start=P(f.Ghost)+up*.106f,axis=P(f.Center-f.Ghost);
            Vector3 side=Vector3.Cross(up,axis.normalized);
            for(int i=-1;i<=1;i++)
                Streak(start+axis*u+side*(i*.165f),axis.normalized*.41f,.032f,f.Enraged?fire:gold,.85f);
        }
        if(f.Enraged && !f.TigerHidden)
            for(int i=0;i<25;i++)
            {
                float u=Frac(i*.618f+t*.84f);
                Vector3 a=P(f.Ghost)+Ring(i*2.4f+t)*(.75f+u*.47f)+up*(.24f+u*1.84f+f.TigerLeap*1.28f);
                Streak(a,up*.074f,.019f,fire,1-u);
            }
    }
    void KeeperEffects(Encounter f)
    {
        Vector3 root=P(f.Ghost)+up*.068f;
        float t=f.KeeperTime;
        if(f.HighTide || f.BossFilm>0)
        {
            float surge=f.BossFilm>0?Mathf.Sin(Mathf.PI*f.FilmAge/f.BossCutLength):0;
            if(surge>0)FloorRing(root,.6f+f.FilmAge*2.6f,t,pool,surge);
            for(int i=0;i<40;i++)
            {
                float u=Frac(t*.51f+i*.376f);
                Vector3 p=root+Ring(i*2.4f+t*.84f)*(.67f+u*(.83f+surge));
                float height=u*(.71f+surge*2.1f);
                Streak(p+up*height,up*(.046f+.15f*surge),.022f,pool,1-u);
                if(i%3==0)Quad(p+up*.17f,right*1.3f,up*.44f,new Color(.14f,.43f,.55f),.14f*(1-u),4);
            }
        }
        bool warning=f.State==ActionState.Warning;
        if(!warning && f.State!=ActionState.Impact)return;
        Vector3 dir=P(f.OarAxis),side=Vector3.Cross(up,dir);
        float charge=warning?1-f.Remaining/f.Telegraph:1;
        if(!f.CastingSurf)
        {
            float r=Encounter.OarReach;
            float swing=warning?-f.Remaining:.32f-f.Remaining;
            float head=Mathf.SmoothStep(0,1,(swing+.15f)/.22f);
            float fade=warning?1:f.Remaining/.32f;
            for(int i=0;i<40;i++)
            {
                float u=(i+.5f)/40;
                float angle=(1-2*u)*Encounter.OarHalfAngle;
                Vector3 ray=dir*Mathf.Cos(angle)+side*Mathf.Sin(angle);
                Vector3 axis=Vector3.Cross(up,ray);
                Vector3 rim=root+ray*r;
                if(warning)
                {
                    Streak(rim,axis*.21f,.054f,fire,.92f);
                    Streak(root+ray*r*charge,axis*(.21f*charge),.038f,gold,.94f);
                    Streak(root+ray*r*.51f,ray*r*.5f,.167f,fire,.09f+.11f*charge);
                    if(i==0 || i==39)Quad(root+ray*r*.5f,axis*.021f,ray*r*.5f,fire,.92f,5);
                }
                float trail=head-u;
                if(trail<0 || trail>.57f)continue;
                Vector3 at=root+ray*2.55f+up*(1.54f-.68f*u);
                Streak(at,axis*.204f,.083f,pool,fade*(1-trail));
                Streak(at+ray*.14f,axis*.155f,.026f,white,fade*(1-trail));
            }
            if(!warning)Scatter(root+dir*2.06f+up*.75f,swing,.32f,pool,24,1.05f);
            return;
        }
        float width=Encounter.SurfWidth;
        if(warning)
        {
            Vector3 half=dir*(Encounter.SurfLength*.5f);
            Quad(root+half,side*width,half,fire,.082f,5);
            for(int i=-1;i<=1;i+=2)Quad(root+half+side*(i*width),side*.026f,half,fire,.85f,5);
            for(int i=0;i<f.Surges;i++)
                Quad(root+dir*(.09f+.37f*i+charge*.76f),side*width,dir*.032f,gold,.76f,5);
        }
        if(warning)return;
        for(int j=0;j<f.Surges;j++)
        {
            float d=f.Front(j);
            if(d<0 || d>Encounter.SurfLength)continue;
            Vector3 center=root+dir*d;
            float fade=Mathf.Clamp01(Encounter.SurfLength-d);
            // Adjacent slices share the same lip, trough and wake vertices.
            Vector3 lastFoot=center,lastBelly=center,lastLip=center,lastFoam=center,lastWake=center;
            for(int i=0;i<=48;i++)
            {
                float x=i/24f-1, ripple=Mathf.Sin(i*.68f+t*9);
                float taper=Mathf.Sqrt(Mathf.Clamp01(1.02f-x*x));
                float h=(.54f+.17f*ripple+.082f*Mathf.Sin(i*4.14f-t*11))*taper;
                Vector3 p=center+side*(x*width);
                Vector3 foot=p+dir*(.17f+.052f*ripple);
                Vector3 belly=p+up*(h*.61f)-dir*.146f;
                Vector3 lip=p+up*h+dir*(.093f*ripple);
                Vector3 foam=lip+dir*.072f-up*(.044f+.018f*ripple);
                Vector3 wake=p-dir*(.45f+.7f*taper+.25f*ripple);
                if(i>0)
                {
                    WaterSkin(lastFoot,foot,belly,lastBelly,new Color(.024f,.26f,.46f),fade,.48f,.92f);
                    WaterSkin(lastBelly,belly,lip,lastLip,new Color(.16f,.63f,.8f),fade,.62f,.94f);
                    WaterSkin(lastFoam,foam,lip,lastLip,new Color(.77f,.98f,1),fade,.56f,1);
                    WaterSkin(lastWake,wake,lip,lastLip,new Color(.09f,.52f,.72f),fade,0,.76f);
                    Streak(lip,side*.21f,.065f,pool,fade);
                    float mist=Frac(i*.618f+t*2.6f);
                    Vector3 drop=lip+up*(mist*(.42f+.14f*ripple))-dir*(mist*.37f);
                    Streak(drop,up*.049f-dir*.033f,.024f,white,(1-mist)*fade);
                    Glow(foot-dir*.08f,.19f,pool,fade*(.65f+.32f*ripple));
                }
                lastFoot=foot;lastBelly=belly;lastLip=lip;lastFoam=foam;lastWake=wake;
            }
        }
    }
    void LevelLights(Encounter f)
    {
        if(f.Hero.Level==f.StartingLevel || f.Finished)return;
        float age=f.Time-f.LevelUpTime;
        if(age>=1.45f)return;
        Vector3 center=P(f.Player.Position)+up*.055f;
        float fade=1-age/1.45f;
        FloorRing(center,1.42f* Mathf.SmoothStep(.42f,1,age*3),-.55f*age,gold,.77f*fade,1);
        for(int i=0;i<44;i++)
        {
            float seed=Frac(i*.618f), h=(age-seed*.4f)*.94f;
            if(h<0 || h>1)continue;
            Vector3 dir=Ring(i*2.4f+age*.88f);
            Vector3 p=center+dir*(.66f+.44f*seed-.32f*h)+up*(h*(2.12f+.77f*seed));
            float bright=Mathf.Sin(h*Mathf.PI);
            Color tint=i%3==0?white:gold;
            Streak(p,up*(.08f+.22f*seed),.016f,tint,bright);
            Glow(p,.14f,tint,.84f*bright);
        }
    }
    // Curved ribbons follow the casting hand. Budgeted inside the shared effect mesh.
    void Arc(Vector3 pivot,Vector3 x,Vector3 y,float angle,float sweep,float width,Color tint,float opacity)
    {
        Vector3 last=pivot+x*Mathf.Cos(angle)+y*Mathf.Sin(angle);
        for(int i=1;i<=12;i++)
        {
            float u=i/12f, a=angle+sweep*u;
            Vector3 next=pivot+x*Mathf.Cos(a)+y*Mathf.Sin(a);
            Streak((last+next)*.5f,(next-last)*.84f,width*(.22f+.78f*u),tint,u*opacity);
            last=next;
        }
    }
    void EvadeLight(Encounter f,Guide g,Vector3 hero)
    {
        float age=f.PerfectAge;
        if(age<.58f)
        {
            float u=age/.58f,fade=(1-u)*(1-u);
            Vector3 center=P(f.PerfectPoint)+up*.086f;
            float radius=.46f+2.64f*u*(2-u);
            FloorRing(center,radius,-u,pool,fade);
            for(int i=0;i<3;i++)
                Arc(center+up*(.16f+.46f*u),right*radius,forward*radius+up*.23f,
                    2.094f*i+u*2.6f,1.47f,.049f,i==0?white:pool,fade);
            Scatter(center+up*.64f,age,.53f,pool,29,1.26f);
        }
        if(f.CounterReady && !f.Player.Rolling)
        {
            Vector3 p=P(g.Palm);
            float fade=Mathf.Clamp01((Encounter.CounterWindow-age)*4);
            Glow(p,.27f,pool,.73f*fade);
            for(int i=0;i<5;i++)
                Glow(p+Ring(age*6+i*1.257f)*.123f+up*(.067f*Mathf.Sin(age*9+i)),.045f,white,fade);
        }
        if(!f.Player.Rolling)return;
        float phase=f.Player.Phase;
        Vector3 axis=P(new V(0,0,1).Turn(f.Player.Facing)),side=Vector3.Cross(up,axis);
        float pulse=Mathf.Sin(phase*Mathf.PI);
        for(int i=-1;i<=1;i+=2)
            Streak(hero+up*(.18f+.08f*i)+side*(i*.34f)-axis*(.62f*pulse),axis*(.7f*pulse),
                .024f,age<.53f?pool:white,pulse*.66f);
    }
    void Seals(Encounter f,Guide g,bool sailing)
    {
        float t=f.Time;
        Vector3 hero=P(f.Player.Position);
        EvadeLight(f,g,hero);
        foreach(var c in f.Charms)
        {
            if(!c.Live || f.TigerHidden)continue;
            Vector3 pos=c.Windup>0?P(g.Fingertip):P(c.Point);
            Glow(pos,c.Counter?.48f:.34f,c.Counter?pool:gold,.6f);
            if(c.Windup>0)continue;
            Vector3 d=P(c.Direction);
            Streak(pos-d*.55f,d*.58f,.07f,c.Counter?pool:gold,.95f);
            if(c.Counter)
            {
                Streak(pos-d*.79f,d*.84f,.12f,pool,.59f);
                Streak(pos-d*.52f,d*.54f,.035f,white,1);
            }
            for(int j=1;j<=19;j++)
            {
                float a=j*.089f;
                Vector3 trail=pos-d*a+(up*Mathf.Sin(11*a-19*t)+right*Mathf.Cos(13*a-17*t))*a*.085f;
                Glow(trail,.075f,white,1-j*.048f);
            }
        }
        if(!f.TigerHidden && f.HitAge<.46f)
        {
            bool seal=f.EchoFight && f.Stunned>0 && Mathf.Abs(f.SealAge-f.HitAge)<.005f;
            Vector3 chest=seal?P(f.VoiceRoot)+up*1.38f:Contact(f,f.HitTarget);
            float a=f.HitAge;
            float flare=Mathf.Clamp01(1-a*4.8f);
            float scale=f.CounterHit?1.34f:1;
            Color sparks=f.CounterHit?pool:gold;
            Streak(chest,(vertical*.58f-right*.15f)*scale,.046f,sparks,flare*flare);
            Glow(chest,.37f*scale,white,flare);
            Glow(chest,.77f,gold,.59f*flare);
            Quad(chest,right*.108f+up*.035f,up*.26f-right*.076f,fire,1-a*4,2);
            Quad(chest,right*(.13f+a*1.82f),vertical*(.13f+a*1.82f),sparks,flare,3);
            Streak(chest,right*.92f+up*.09f,.051f,white,flare);
            Scatter(chest,a,.37f,sparks,36,.96f*scale);
        }
        if(f.LotusAge<1)
        {
            float a=f.LotusAge;
            float fade=1-Mathf.SmoothStep(0,1,(a-.39f)/.61f);
            Vector3 origin=P(f.LotusCenter)+up*.058f;
            // Keep the incoming wave readable through the player's seal.
            if(f.State==ActionState.Warning)
                fade*=Mathf.Lerp(.26f,.64f,Mathf.Clamp01(f.Remaining/.71f));
            if(f.State==ActionState.Impact)fade*=.23f;
            float size=Encounter.LotusRadius;
            FloorRing(origin,size*1.05f,t*.3f,gold,fade,1);
            FloorRing(origin,size*1.19f*Mathf.SmoothStep(.23f,1,a*3.1f),0,white,fade*.65f);
            if(a<.45f)
            {
                float u=a/.45f,open=u*(2-u);
                for(int petal=0;petal<12;petal++)
                {
                    Vector3 dir=Ring(petal*Mathf.PI/6+.16f*open);
                    Vector3 p=origin+dir*(.66f+2.58f*open)+up*(.05f+.56f*Mathf.Sin(u*Mathf.PI));
                    Vector3 axis=(dir+up*(1.1f-open)).normalized;
                    Streak(p,axis*(.57f-.36f*u),.13f,gold,(1-u)*fade);
                    Streak(p,axis*.37f,.033f,white,(1-u)*fade);
                }
            }
            for(int i=0;i<62;i++)
            {
                float u=Frac(i*.3417f);
                float w=Frac(i*.771f+.27f);
                float h=(.23f+1.53f*u)*Mathf.Sin(a*3.14f);
                Vector3 p=origin+Ring(i*2.4f+a*.36f)*size*(.48f+.49f*w);
                Streak(p+up*h*.65f,up*(h*.5f+.071f),.025f+.058f*u,gold,fade*.66f);
                Glow(p+up*h,.05f+.042f*w,white,fade);
            }
            if(f.Training)
                for(int i=0;i<f.Targets.Length;i++)
                    if(f.Targets[i].LotusHit)Scatter(Contact(f,i),a,.51f,gold,26,.89f);
            if(f.LotusBoss && !f.TigerHidden)Scatter(Contact(f,-1),a,.55f,gold,42,1.19f);
            for(int i=0;i<f.Mobs.Length;i++)
                if(f.Mobs[i].LotusHit)Scatter(Contact(f,i),a,.51f,gold,26,.89f);
        }
        if(!f.TigerHidden && (f.BurnsLeft>0 || f.BurnAge<.45f))
        {
            Vector3 boss=P(f.Ground(f.BrandTarget)),chest=Contact(f,f.BrandTarget);
            float a=f.BrandAge;
            float fade=f.BurnsLeft>0?1:Mathf.Clamp01(1-f.BurnAge*2.25f);
            Vector3 mark=Vector3.Lerp(P(g.Palm),chest+up*.12f,Mathf.Clamp01(a*5));
            float pulse=Mathf.Clamp01(1-3*f.BurnAge);
            if(a<.34f)
            {
                float cut=Mathf.SmoothStep(0,1,(a-.084f)/.154f);
                Vector3 axis=P(new V(0,0,1).Turn(f.Player.Facing));
                Arc(hero+up*1.39f,axis*.95f,up*.84f+Vector3.Cross(up,axis)*.32f,
                    2.12f-1.68f*cut,-1.25f,.076f,fire,cut*Mathf.Clamp01((.34f-a)*8));
            }
            if(pulse>0)
            {
                Streak(mark,up*(.81f*pulse)+right*.14f,.086f,gold,pulse);
                FloorRing(boss+up*.105f,1.52f-.92f*pulse,0,fire,.89f*pulse);
            }
            Glow(mark,.69f+.21f*pulse,fire,.46f*fade);
            Quad(mark,right*.146f-up*.049f,up*.338f+right*.114f,new Color(.83f,.034f,.012f),fade,2);
            FloorRing(boss+up*.11f,1.05f,-a,fire,fade*.84f,1);
            for(int i=0;i<39;i++)
            {
                float progress=Frac(i*.2384f+a*(.53f+Frac(i*.463f)));
                Vector3 p=boss+Ring(i*2.4f-a*3)*(.53f+.23f*progress)+up*(.17f+progress*1.83f);
                Streak(p,up*.147f+right*(.045f*Mathf.Sin(i+a*6)),.048f,i%3==0?gold:fire,fade*(1-progress));
            }
            Scatter(mark,f.BurnAge,.38f,fire,21,.73f);
        }
        float rollAge=t-rollStart;
        if(rollAge<.63f)
        {
            for(int i=0;i<30;i++)
            {
                float u=Frac(i*.61f);
                float k=rollAge-u*.18f;
                if(k<0)continue;
                Vector3 p=Vector3.Lerp(dustOrigin,hero,u)+Ring(i*2.4f)*(.19f+k*.89f)+up*(.043f+k*.42f);
                Quad(p,right*(.132f+k*.39f),up*(.09f+k*.37f),new Color(.31f,.224f,.138f),.58f-k,4);
            }
        }
        if(f.LanternLit && !f.Finished)
        {
            float age=t-f.LitAt;
            Vector3 lamp=P(g.Lantern);
            Glow(lamp,.56f,pool,.6f+.12f*Mathf.Sin(6*t));
            for(int j=0;j<10;j++)
            {
                float u=Frac(j*.31f+.64f*t);
                Vector3 spark=lamp+up*(u*.72f)+Ring(t*2+j*2.4f)*(.08f+u*.23f);
                Glow(spark,.056f,pool,.82f*(1-u));
            }
            if(!sailing && age<.84f)FloorRing(hero+up*.067f,.15f+age*10,0,pool,.68f*(1-age/.84f));
            if(f.Tiger && f.Spirit>0 && !f.TigerHidden)
            {
                Vector3 target=P(f.Ghost)+up*.084f;
                FloorRing(target,1.38f,-.46f*t,new Color(.22f,1,.66f),.9f,1);
                Glow(target+up*(2.06f+f.TigerLeap*1.28f),.19f,pool,.8f);
            }
        }

        if(f.KeeperDuel)return;
        if(f.State==ActionState.Warning || f.State==ActionState.Impact)
        {
            bool impact=f.State==ActionState.Impact;
            float u=impact?1-f.Remaining/.29f:1-f.Remaining/f.WarningLength;
            Vector3 at=P(f.Center)+up*.074f;
            float blink=impact?0:Mathf.Pow(Mathf.Max(0,1-Mathf.Repeat(u*Encounter.WarningTime,.34f)*5),2);
            FloorRing(at,Encounter.Radius*1.19f,0,impact?pool:fire,.38f+blink*.51f);
            for(int i=0;i<74;i++)
            {
                float k=Frac(i*.367f);
                float crest=Mathf.Sin(u*Mathf.PI);
                Vector3 p=at+Ring(i*2.4f)*Encounter.Radius*(impact?(.04f+u*(.87f+.27f*k)):1);
                p+=up*(impact?crest*(.15f+.93f*k):.07f*blink);
                if(impact) Streak(p,up*(.086f+.22f*k),.049f,f.Tiger?gold:pool,crest);
                else Glow(p,.096f+.1f*k,fire,.21f+blink*.28f);
            }
        }
    }
    // Cache a pose during each half of the roll. Both passes share the same
    // stencil so the translucent echo never overdraws the layers of the skirt.
    Mesh silhouette;
    Vector3[] snapshot;
    MeshRenderer bodyEcho,headEcho;
    MeshRenderer EchoPart(string title,Mesh source)
    {
        var obj=new GameObject(title);
        obj.transform.SetParent(transform,false);
        obj.layer=2;
        obj.AddComponent<MeshFilter>().sharedMesh=source;
        var renderer=obj.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=echoInk;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        return renderer;
    }
    float echoAt=-10;
    void RollEcho(Encounter f,Guide g,GuideHead head)
    {
        if(f.Player.Rolling && f.Player.Phase>.15f && f.Player.Phase<.85f && f.Time-echoAt>.187f)
        {
            if(!silhouette)
            {
                silhouette=new Mesh{name="Dodge silhouette",indexFormat=IndexFormat.UInt32};
                bodyEcho=EchoPart("Silk echo",silhouette);
                headEcho=EchoPart("Hair echo",head.RestMesh);
            }
            if(snapshot==null || snapshot.Length!=g.BodyCount)
            {
                silhouette.Clear();
                snapshot=new Vector3[g.BodyCount];
                int[] ids=new int[g.BodyCount];
                for(int i=0;i<ids.Length;i++)ids[i]=i;
                silhouette.vertices=snapshot;
                silhouette.triangles=ids;
            }
            for(int i=0;i<snapshot.Length;i++) snapshot[i]=P(g.Points[i]);
            silhouette.vertices=snapshot;
            silhouette.bounds=new Bounds(Vector3.zero,Vector3.one*6);
            bodyEcho.transform.SetPositionAndRotation(P(g.BodyOrigin),Quaternion.LookRotation(P(g.BodyNorth),P(g.BodyUp)));
            headEcho.transform.SetPositionAndRotation(head.transform.position,head.transform.rotation);
            echoAt=f.Time;
        }
        float age=f.Time-echoAt;
        if(!silhouette)return;
        bodyEcho.enabled=age<.23f;
        headEcho.enabled=age<.23f && g.Sculpted;
        if(age<.23f)echoInk.SetFloat("_Strength",(f.PerfectAge<.55f?.49f:.24f)*(1-age/.23f));
    }
    public void Sync(Encounter f,Guide g,GuideHead head,bool inspecting,bool sailing=false,bool trail=false)
    {
        Events(f);
        right=cam.transform.right;
        vertical=cam.transform.up;
        forward=cam.transform.forward;
        count=0;
        if(f.KeeperDuel && f.Spirit>0 && !inspecting)KeeperEffects(f);
        if(f.Tiger && !f.Finished)TigerMist(f);
        if(f.Surge && !f.Finished)RiverWeather(f);
        if(f.Trial && !f.Finished)WardenEffects(f);
        if(f.General && !f.Finished)GeneralEffects(f);
        if(f.Oblivion && f.Alive>0 && !f.Finished)RecallEffects(f);
        if(f.Gatekeeper && !f.Finished)TempleBattle(f);
        if(f.Player.WolhaVillage)
        {
            Vector3 home=P(f.Player.Position);
            for(int k=0;k<46;k++)
            {
                float time=f.Time+f.FilmAge;
                Vector3 p=home+Ring(k*2.4f+time*.034f)*(3+k%13)+Vector3.up*(1.43f+1.19f*Mathf.Sin(k+time*.6f));
                Glow(p,.075f,f.LanternLit?gold:pool,.48f+.34f*Mathf.Cos(k*3+time));
            }
            if(f.NameVisible)
            {
                Vector3 mark=P(f.NameSlip)+Vector3.up*.073f;
                FloorRing(mark,1.31f/.84f,0,gold,.91f);
                for(int k=0;k<16;k++)Glow(mark+Ring(k*.393f+f.Time)*.28f+Vector3.up*Mathf.Repeat(k*.61f+f.Time,1.5f),.16f,gold,.77f);
            }
        }
        if(f.OnWake)
        {
            Vector3 bow=P(f.Player.WakeCentre);
            FloorRing(bow,Movement.WakeRadius,f.Time*.045f,pool,.73f);
            FloorRing(bow,Movement.WakeRadius-.26f,-f.Time*.05f,new Color(1,.75f,.34f),.58f);
            for(int j=0;j<36;j++)
            {
                float a=j*2.399f+f.Time*.13f;
                Vector3 mote=bow+Ring(a)*(Movement.WakeRadius-.18f+.18f*Mathf.Sin(j+f.Time));
                Glow(mote+Vector3.up*(.16f+.15f*Mathf.Sin(j*.7f+f.Time)),.117f,pool,.67f);
            }
        }
        if(trail)ValleyHaze(P(f.Player.Position)+forward*4+Vector3.up*1.4f,f.Time,f.Pursuers>0?.55f:1.57f);
        if(f.EchoFight && !f.Finished)SoundFronts(f);
        else if(!inspecting && f.BossFilm<=0) DrownedEffects(f);
        if(f.BossFilm<=0)
        {
            Seals(f,g,sailing);
            LevelLights(f);
            RollEcho(f,g,head);
        }
        else if(silhouette)bodyEcho.enabled=headEcho.enabled=false;
        UploadLights();
    }
    void UploadLights()
    {
        if(count==0)
        {
            if(mesh.vertexCount>0)mesh.Clear();
            return;
        }
        mesh.Clear();
        mesh.SetVertices(points,0,count*4);
        mesh.SetColors(colors,0,count*4);
        mesh.SetUVs(0,uv,0,count*4);
        mesh.SetIndices(indices,0,count*6,MeshTopology.Triangles,0,false);
        mesh.bounds=FerryGame.FieldBounds;
    }
    void OnDestroy(){ Destroy(silhouette);Destroy(lightInk);Destroy(mesh);Destroy(echoInk); }
}