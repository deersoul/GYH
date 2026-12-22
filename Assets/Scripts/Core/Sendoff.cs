using System;

namespace GYH
{
    public enum SendStep { Offer, Top, Shoes, Coat, Battle, Mother, Children, Dock, Seal, Complete }

    public sealed partial class FerryQuests
    {
        public const string SendTitle="마지막 배웅";
        public const int SendXp=600, SendPotions=5;
        public SendStep Send;
        public bool SendOpen {get{return PaperOpen && Paper==PaperStep.Complete;}}
        public QuestStage SendStage {get{return Send==SendStep.Offer?QuestStage.Available:
            Send==SendStep.Complete?QuestStage.Complete:Send==SendStep.Seal?QuestStage.Ready:QuestStage.Accepted;}}
        public static readonly V Spindle=new V(-3.42f,0,52.37f), Slipper=new V(-5.67f,0,51.82f),
            Jacket=new V(-5.02f,0,49.96f), BankGhost=new V(-4.53f,0,50.5f), FarewellSpot=new V(-6.08f,0,23.6f);
        public bool SendLight {get{return Send!=SendStep.Offer && Send!=SendStep.Children;}}
        public V SendTarget
        {
            get
            {
                switch(Send)
                {
                    case SendStep.Top:return Spindle;
                    case SendStep.Shoes:return Slipper;
                    case SendStep.Coat:case SendStep.Battle:return Jacket;
                    case SendStep.Mother:return BankGhost;
                    case SendStep.Dock:case SendStep.Seal:return FarewellSpot;
                    default:return OldPier.San;
                }
            }
        }
        public bool NearSend(Encounter f)
        {
            if(!SendOpen || !Across || Send==SendStep.Complete || !f.Training || !f.Player.Willow || f.Finished)return false;
            if(!SendLight)return PaperNear(f)==PaperPoint.San;
            return (f.Player.Position-SendTarget).Length<=(Send>=SendStep.Dock?2.84f:2.06f);
        }
        public bool AdvanceSend(Encounter f,SendStep expected)
        {
            if(Send!=expected || !NearSend(f) || (SendLight && !f.LanternLit) || Send==SendStep.Battle)return false;
            if(Send==SendStep.Seal)
            {
                Potions+=SendPotions;
                f.GrantExperience(SendXp);
                Record(f);
            }
            Send++;
            return true;
        }
    }

    public sealed partial class Encounter
    {
        public const int SurgeHp=535, SurgeXp=240;
        public const float JetWidth=.89f, EddyRadius=2.28f, SurgeDelay=1.26f;
        public static readonly V Basin=new V(-13,0,35);
        public bool Surge {get{return Player.BasinFight;}}
        public bool Jet {get;private set;}
        public bool Mist {get;private set;}
        public bool Called {get;private set;}
        public V Current {get;private set;}
        public static Encounter Whirlpool(int xp,int hp)
        {
            var f=new Encounter(false,xp,false,false,false,true);
            f.Player.BasinFight=f.Player.Willow=f.Player.OpenField=true;
            f.Player.Position=Basin-new V(0,0,2.5f);
            f.Player.Zoom=6.6f;
            f.Player.Pitch=.46f;
            if(hp>0)f.Health=Math.Min(hp,f.Health);
            f.LightLantern(true);
            return f;
        }
        public bool InSurge(V p)
        {
            V gap=p-(Jet?Mobs[0].Position:Mobs[0].Strike);
            if(!Jet)return V.Dot(gap,gap)<=EddyRadius*EddyRadius;
            float along=V.Dot(Current,gap);
            return along>=0 && along<=11 && Math.Abs(gap.x*Current.z-gap.z*Current.x)<=JetWidth;
        }
        static int HardHit(int damage){return damage+(damage+2)/5;}
        void ReceiveStrike(int damage)
        {
            if(Player.Evading){RegisterDodge(.43f);return;}
            LastHurt=damage=HardHit(damage);
            Health=Math.Max(0,Health-damage);
            Hurt=.31f;
            if(Health==0)Enter(ActionState.Fallen,0);
        }
        void TickSurge(float dt)
        {
            var boss=Mobs[0];
            if(!Called && boss.Hp<=SurgeHp*.69f)
            {
                Called=true;
                for(int i=1;i<=2;i++)
                {
                    Mobs[i]=new Drowned(0,0,i*.63f){Hp=64,Position=Basin+new V(i==1?-2.46f:2.46f,0,-.46f)};
                    Alive++;
                }
            }
            for(int i=0;i<Mobs.Length && !Finished;i++)
            {
                var m=Mobs[i];
                if(m.Hp==0){m.DeathAge+=dt;continue;}
                m.Flash=Cool(m.Flash,dt);
                m.Splash=Cool(m.Splash,dt);
                if(i==0 && Mist && !LanternLit)continue;
                if(m.Warning>0)
                {
                    m.Warning=Cool(m.Warning,dt);
                    if(m.Warning>0)continue;
                    m.Splash=.26f;
                    if(i==0)
                    {
                        Waves++;
                        m.Ready=.79f;
                        if(InSurge(Player.Position))ReceiveStrike(Jet?58:52);
                    }
                    else
                    {
                        m.Ready=2.16f;
                        if((Player.Position-m.Strike).Length<=Drowned.Reach)ReceiveStrike(21);
                    }
                    continue;
                }
                V d=Player.Position-m.Position;
                m.Ready=Cool(m.Ready,dt);
                if(i==0)
                {
                    if(m.Ready>0)continue;
                    if(Mist){Mist=false;}
                    else if(Waves%3==2)
                    {
                        Mist=true;
                        LightLantern(false);
                        m.Ready=.55f;
                        continue;
                    }
                    Jet=Waves%2!=0;
                    Current=d.Length<.01f?new V(0,0,-1):d.Unit;
                    m.Strike=Player.Position;
                    m.Warning=SurgeDelay;
                    OarBeats++;
                }
                else if(d.Length>1.12f)m.Position+=d.Unit*(dt*1.69f);
                else if(m.Ready<=0){m.Strike=Player.Position;m.Warning=Drowned.Windup;}
            }
        }
    }
}
