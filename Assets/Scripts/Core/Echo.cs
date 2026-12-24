using System;

namespace GYH
{
    public enum EchoStep { Offer, Chime, Listen, Choose, Battle, Farewell, Report, Complete }
    public enum EchoPoint { None, Darae, Chime, West, East }

    public sealed partial class FerryQuests
    {
        public const string EchoTitle="엄마의 목소리";
        public const int EchoXp=450, EchoPotions=5;
        public EchoStep Echo;
        public bool HeardWest,HeardEast;
        public bool EchoOpen { get { return ShrineOpen && Shrine==ShrineStep.Complete; } }
        public QuestStage EchoStage
        {
            get { return Echo==EchoStep.Offer?QuestStage.Available:Echo==EchoStep.Report?
                QuestStage.Ready:Echo==EchoStep.Complete?QuestStage.Complete:QuestStage.Accepted; }
        }
        public EchoPoint EchoNear(Encounter f)
        {
            if(!EchoOpen || !Across || !f.Training || f.Finished || !f.Player.Willow)return EchoPoint.None;
            V p=f.Player.Position;
            if((p-Survivor).Length<=2.4f)return EchoPoint.Darae;
            if((Echo==EchoStep.Chime || Echo==EchoStep.Farewell) && (p-Hill.Door).Length<=2.42f)
                return EchoPoint.Chime;
            if(Echo==EchoStep.Listen || Echo==EchoStep.Choose || Echo==EchoStep.Battle)
            {
                if((p-Hill.West).Length<=2.14f)return EchoPoint.West;
                if(Echo!=EchoStep.Battle && (p-Hill.East).Length<=2.14f)return EchoPoint.East;
            }
            return EchoPoint.None;
        }
        public bool AdvanceEcho(Encounter f)
        {
            EchoPoint point=EchoNear(f);
            if(point==EchoPoint.None || (point!=EchoPoint.Darae && !f.LanternLit))return false;
            switch(point)
            {
                case EchoPoint.Darae:
                    if(Echo==EchoStep.Offer){Echo=EchoStep.Chime;break;}
                    if(Echo!=EchoStep.Report)return false;
                    Echo=EchoStep.Complete;
                    Potions+=EchoPotions;
                    f.GrantExperience(EchoXp);
                    Record(f);
                    break;
                case EchoPoint.Chime:
                    Echo=Echo==EchoStep.Chime?EchoStep.Listen:EchoStep.Report;
                    break;
                case EchoPoint.West:
                case EchoPoint.East:
                    if(Echo==EchoStep.Choose && point==EchoPoint.West){Echo=EchoStep.Battle;break;}
                    if(Echo!=EchoStep.Listen)return false;
                    if(point==EchoPoint.West)
                    {
                        if(HeardWest)return false;
                        HeardWest=true;
                    }
                    else
                    {
                        if(HeardEast)return false;
                        HeardEast=true;
                    }
                    if(HeardWest && HeardEast)Echo=EchoStep.Choose;
                    break;
                default:return false;
            }
            return true;
        }
        public Encounter StartEcho(Encounter field)
        {
            if(Echo!=EchoStep.Battle || EchoNear(field)!=EchoPoint.West || !field.LanternLit)return null;
            return Encounter.EchoCourt(TotalXp,field.Health);
        }
    }

    public sealed partial class Encounter
    {
        public bool EchoFight {get;private set;}
        public const int EchoHp=425,EchoKillXp=180;
public const int SilenceHp=EchoHp*40/100;
        public const float EchoIntro=3.12f, LampsOut=2.2f;
        public bool ShrineDark {get;private set;}
        public int VoiceCalls {get;private set;}
        public int SealsBroken {get;private set;}
        public int SourceSlot {get;private set;}
        public float VoiceLeft {get;private set;}
        public float Stunned {get;private set;}
        float OpeningLength {get{return ShrineDark?1.32f:1.72f;}}
        public float SealAge {get{return OpeningLength-Stunned;}}
        public float VoiceSpan {get{return ShrineDark?3.45f:3.85f;}}
        public bool Calling {get{return VoiceLeft>0 && !Finished;}}
        public V VoiceSpot(int slot)
        {
            return Hill.Ground((slot-1)*2.13f,slot==1?74.19f:75.85f);
        }
        public V VoiceRoot {get{return VoiceSpot(SourceSlot);}}
        public bool SourceLit {get{return Calling && Reveals(VoiceRoot);}}
        public bool EchoShield {get{return Calling && !SourceLit;}}
        public float SonicSpeed {get{return ShrineDark?7.5f:6.2f;}}
        public float ChargeTime {get{return ShrineDark?.84f:1.06f;}}
        public float EchoClock {get{return Time+FilmAge+(ShrineDark?EchoIntro:0);}}
        public struct Pulse {public float Radius;public bool Spent;}
        public Pulse[] Sounds {get;private set;}
        int cries;
        bool callNext,firstCall;

        public static Encounter EchoCourt(int xp,int health)
        {
            var f=new Encounter(false,xp,false,false,true);
            f.Health=health>0?Math.Min(health,f.Health):f.Health;
            f.Player.Willow=f.Player.OpenField=true;
            f.Player.Position=Hill.Ground(.13f,72.68f);
            f.Player.Zoom=6.1f;
            f.Player.Pitch=.43f;
            f.LightLantern(true);
            f.BossFilm=EchoIntro;
            f.Sounds=new Pulse[3];
            f.cries=2;
            f.firstCall=true;
            f.Mobs[0].Ready=.12f;
            return f;
        }
        void QuenchShrine()
        {
            ShrineDark=true;
            BossFilm=LampsOut;
            Array.Clear(Sounds,0,Sounds.Length);
            LightLantern(false);
            var m=Mobs[0];
            m.Ready=.08f;
            m.Warning=m.Splash=m.Flash=Stunned=VoiceLeft=0;
            for(int j=0;j<Charms.Length;j++)Charms[j].Live=false;
            callNext=true;
            queuedCharm=false;
        }
        void CallForChildren()
        {
            if(firstCall)LightLantern(false);
            firstCall=false;
            VoiceLeft=VoiceSpan;
            // Change the source each chorus, without changing the quest's west-lamp solution.
            SourceSlot=(SourceSlot+1+((Casts+VoiceCalls+1)&1))%3;
            VoiceCalls++;
            for(int j=0;j<Charms.Length;j++)Charms[j].Live=false;
            callNext=false;
            cries=ShrineDark?3:2;
        }
        void SealVoice()
        {
            VoiceLeft=0;
            SealsBroken++;
            Stunned=OpeningLength;
            Mobs[0].Ready=Stunned;
        }
        // Each expanding wave crosses the hero at most once, including during a roll.
        public float NextSound
        {
            get
            {
                float next=99;
                if(!EchoFight)return next;
                V d=Player.Position-Mobs[0].Position;
                d.y=0;
                foreach(var p in Sounds)
                    if(p.Radius>0 && !p.Spent)next=Math.Min(next,(d.Length-p.Radius)/SonicSpeed);
                return next;
            }
        }
        void TickEcho(float dt)
        {
            var m=Mobs[0];
            m.Flash=Cool(m.Flash,dt);
            m.Splash=Cool(m.Splash,dt);
            Stunned=Cool(Stunned,dt);
            V d=Player.Position-m.Position;
            d.y=0;
            for(int j=0;j<Sounds.Length;j++)
            {
                var p=Sounds[j];
                if(p.Radius==0)continue;
                p.Radius+=dt*SonicSpeed;
                if(!p.Spent && d.Length<=p.Radius)
                {
                    p.Spent=true;
                    if(Player.Evading)RegisterDodge(.43f);
                    else
                    {
                        LastHurt=HardHit(ShrineDark?42:34);
                        Health=Math.Max(0,Health-LastHurt);
                        Hurt=.31f;
                        if(Health==0){Enter(ActionState.Fallen,0);return;}
                    }
                }
                if(p.Radius>11)p.Radius=0;
                Sounds[j]=p;
            }
            if(Calling)
            {
                VoiceLeft=Cool(VoiceLeft,dt);
                if(!Calling){cries++;m.Ready=.08f;}
                return;
            }
            if(m.Warning<=0)
            {
                m.Ready=Cool(m.Ready,dt);
                if(m.Ready>0)return;
                if(callNext){CallForChildren();return;}
                m.Strike=m.Position;
                m.Warning=ChargeTime;
                return;
            }
            m.Warning=Cool(m.Warning,dt);
            if(m.Warning>0)return;
            Sounds[Waves%Sounds.Length]=new Pulse{Radius=.01f};
            Waves++;
            m.Splash=.23f;
            callNext=--cries==0;
            m.Ready=callNext?1.67f:.25f;
        }
    }
}
