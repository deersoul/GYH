using System;

namespace GYH
{
    // The first stage is also the default on a book saved before Willow opened.
    public enum FloodStep { Offer, Bowl, Ribbon, Fight, Find, Report, Complete }
    public enum FloodTarget { None, Healer, Bowl, Ribbon, Nest, Survivor }

    public sealed partial class FerryQuests
    {
        public const string FloodTitle="물에 잠긴 마을";
        public const int FloodXp=350,FloodPotions=4;
        public static readonly V Healer=new V(3.17f,0,45.92f);
        public static readonly V Bowl=new V(4.88f,0,49.51f);
        public static readonly V Ribbon=new V(-1.49f,0,53);
        public static readonly V Survivor=new V(.03f,0,57.32f+Hill.RoadLength);
        public FloodStep Flood;
        public int NetsCleared;
        public bool InWillow {get {return CanSail && Across;}}
        public bool FoundSister {get {return Flood>=FloodStep.Find;}}
        public QuestStage FloodStage
        {
            get {return Flood==FloodStep.Offer?QuestStage.Available:Flood==FloodStep.Report?
                QuestStage.Ready:Flood==FloodStep.Complete?QuestStage.Complete:QuestStage.Accepted;}
        }
        public FloodTarget FloodNear(Encounter f)
        {
            if(!InWillow || !f.Training || !f.Player.Willow || f.Finished)return FloodTarget.None;
            V p=f.Player.Position;
            if(Flood==FloodStep.Bowl && (p-Bowl).Length<=2.05f)return FloodTarget.Bowl;
            if((p-Ribbon).Length<=2.3f)
            {
                if(Flood==FloodStep.Ribbon)return FloodTarget.Ribbon;
                if(Flood==FloodStep.Fight || Flood==FloodStep.Complete)return FloodTarget.Nest;
            }
            if(FoundSister && (p-Survivor).Length<=2.4f)return FloodTarget.Survivor;
            if((p-Healer).Length<=2.26f)return FloodTarget.Healer;
            return FloodTarget.None;
        }
        public bool AdvanceFlood(Encounter f)
        {
            FloodTarget at=FloodNear(f);
            switch(Flood)
            {
                case FloodStep.Offer:
                    if(at!=FloodTarget.Healer)return false;
                    Flood=FloodStep.Bowl;
                    break;
                case FloodStep.Bowl:
                    if(at!=FloodTarget.Bowl || !f.Reveals(Bowl))return false;
                    Flood=FloodStep.Ribbon;
                    break;
                case FloodStep.Ribbon:
                    if(at!=FloodTarget.Ribbon || !f.Reveals(Ribbon))return false;
                    Flood=FloodStep.Fight;
                    break;
                case FloodStep.Find:
                    if(at!=FloodTarget.Survivor)return false;
                    Flood=FloodStep.Report;
                    break;
                case FloodStep.Report:
                    if(at!=FloodTarget.Healer)return false;
                    Flood=FloodStep.Complete;
                    Potions+=FloodPotions;
                    f.GrantExperience(FloodXp);
                    Record(f);
                    break;
                default:return false;
            }
            return true;
        }
        public Encounter StartNets(Encounter field)
        {
            if(FloodNear(field)!=FloodTarget.Nest)return null;
            return Encounter.NetCrabs(TotalXp,field.Health,Flood==FloodStep.Fight?NetsCleared:0);
        }
        void RecordNets(Encounter f)
        {
            if(!InWillow || Flood!=FloodStep.Fight)return;
            for(int i=0;i<f.Mobs.Length;i++)if(f.Mobs[i].Hp==0)NetsCleared|=1<<i;
            if(f.State==ActionState.Cleared && f.Alive==0)Flood=FloodStep.Find;
        }
    }

    public sealed partial class Encounter
    {
        public bool Nets {get;private set;}
        public const int CrabHp=102,CrabXp=45;
        public float StrikeRadius {get {return ReleaseGuards?(ChainFan?1.87f:1.58f):DreamLord || InkJudge?InkRadius:Sentencer?2.75f:Oblivion?(SplitStrike?1.69f:2.38f):Trial?2.56f:EchoFight?1.91f:Nets?2.08f:Drowned.Reach;}}
        public float WindupTime {get {return ReleaseGuards?(ChainFan?1.05f:ChainBeat==2?.68f:.92f):DreamLord?(DreamFury?.87f:1.12f):InkJudge?(ReturnStroke?.97f:TornRegister?1.01f:1.21f):Sentencer?(Wrath?.92f:1.16f):Oblivion?(Unmasked?(SplitStrike?1.15f:.89f):1.12f):Trial?(LastInk?.89f:1.18f):EchoFight?ChargeTime:Nets?1.16f:Drowned.Windup;}}
        public static readonly V NetStart=new V(.54f,0,50.83f);

        public static Encounter NetCrabs(int xp,int health,int defeated)
        {
            var f=new Encounter(false,xp,false,true);
            f.Health=health>0?Math.Min(health,f.Health):f.Health;
            f.Player.Willow=f.Player.OpenField=true;
            f.Player.Position=NetStart;
            f.Player.Zoom=7.92f;
            f.Player.Yaw=f.Player.Facing=-1.53f;
            f.LightLantern(true);
            for(int i=0;i<f.Mobs.Length;i++)
            {
                var m=f.Mobs[i];
                m.Hp=CrabHp;
                if((defeated & (1<<i))==0)continue;
                m.Hp=0;m.DeathAge=10;f.Alive--;
            }
            return f;
        }
    }
}
