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
        public bool Repeating {get {return EchoFight && Waves%2==1;}}
        public static Encounter EchoCourt(int xp,int health)
        {
            var f=new Encounter(false,xp,false,false,true);
            f.Health=health>0?Math.Min(health,f.Health):f.Health;
            f.Player.Willow=f.Player.OpenField=true;
            f.Player.Position=Hill.Ground(.13f,72.68f);
            f.Player.Zoom=6.1f;
            f.Player.Pitch=.43f;
            f.LightLantern(true);
            return f;
        }
        // Each cry strikes the same place twice. Rolling out of the first circle
        // leaves an opening to cast while the second cry is winding up.
        void TickEcho(float dt)
        {
            var m=Mobs[0];
            m.Flash=Math.Max(0,m.Flash-dt);
            m.Splash=Math.Max(0,m.Splash-dt);
            if(m.Warning<=0)
            {
                m.Ready-=dt;
                if(m.Ready<=0)
                {
                    if(!Repeating)m.Strike=Player.Position;
                    m.Warning=WindupTime;
                }
                return;
            }
            m.Warning=Math.Max(0,m.Warning-dt);
            if(m.Warning>0)return;
            Waves++;
            m.Ready=Repeating?.24f:1.05f;
            m.Splash=.23f;
            V d=Player.Position-m.Strike;
            if(d.x*d.x+d.z*d.z>StrikeRadius*StrikeRadius)return;
            if(Player.Evading){Dodges++;Dodge=.43f;return;}
            LastHurt=Repeating?36:48;
            LastHurt=HardHit(LastHurt);
            Health=Math.Max(0,Health-LastHurt);
            Hurt=.31f;
            if(Health==0)Enter(ActionState.Fallen,0);
        }
    }
}
