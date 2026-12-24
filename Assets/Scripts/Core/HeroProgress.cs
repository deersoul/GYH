using System;

namespace GYH
{
    // Level, HP and the remainder are derived from lifetime XP.
    public sealed class HeroProgress
    {
        public const int DrownedXp=25, KeeperXp=100, TigerXp=160, HealthPerLevel=5;
        public int Total {get; private set;}
        public int Level {get; private set;}
        public int Current {get; private set;}
        public int Required {get {return 100+50*(Level-1);}}
        public int Attack {get{return 8+Level-1;}}
        public int LotusPower {get{return Encounter.LotusDamage+2*(Level-1);}}
        public int BurnPower {get{return Encounter.BurnDamage+Level-1;}}
        public int MaxHealth {get {return 100+HealthPerLevel*(Level-1);}}

        public HeroProgress(int total=0)
        {
            Level=1;
            Gain(total);
        }
        internal void Gain(int amount)
        {
            if(amount<=0)return;
            int added=Math.Min(amount,int.MaxValue-Total);
            Total+=added;
            Current+=added;
            while(Current>=Required)
            {
                Current-=Required;
                Level++;
            }
        }
    }

    public sealed partial class Encounter
    {
        public readonly HeroProgress Hero;
        public readonly int StartingLevel;
        public int Earned {get;private set;}
        public int LastAward {get;private set;}
        public float AwardTime {get;private set;}
        public float LevelUpTime {get;private set;}
        bool awardedThisTick;

        void RewardKill(int id)
        {
            if(Player.Garden){GrantExperience(DreamLord?910:140);return;}
            if(Player.WolhaVillage){GrantExperience(InkJudge?790:125);return;}
            if(Sentencer || Jailers){GrantExperience(Sentencer?710:115);return;}
            if(Oblivion){GrantExperience(OblivionXp);return;}
            if(OnWake)return; // A cancelled crossing can be repeated.
            if(FareHunt){GrantExperience(WandererXp);return;}
            if(Gatekeeper){GrantExperience(520);return;}
            if(General){if(id==0)GrantExperience(450);return;}
            if(Player.Road){GrantExperience(85);return;}
            if(Trial){if(id==0)GrantExperience(WardenXp);return;}
            if(Player.Vale){GrantExperience(id>=Hollow.First?70:id==3?85:55);return;}
            if(Roaming && !Player.Willow && id>=4){GrantExperience(id>=12?65:40);return;}
            if(Surge){if(id==0)GrantExperience(SurgeXp);return;}
            GrantExperience(EchoFight?EchoKillXp:Nets?CrabXp:Tiger?HeroProgress.TigerXp:id<0?HeroProgress.KeeperXp:HeroProgress.DrownedXp);
        }
        internal void GrantExperience(int amount)
        {
            int before=Hero.Total, hp=Hero.MaxHealth;
            Hero.Gain(amount);
            int award=Hero.Total-before;
            Earned+=award;
            LastAward=(awardedThisTick?LastAward:0)+award;
            awardedThisTick=true;
            AwardTime=Time;
            if(Hero.MaxHealth>hp)
            {
                Health+=Hero.MaxHealth-hp;
                LevelUpTime=Time;
            }
        }
    }
}
