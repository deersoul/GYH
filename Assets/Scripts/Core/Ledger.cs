using System;
namespace GYH
{
    public enum LedgerStep { Offer, Elder, Ribbon, Stocking, Shard, Trial, Return, Complete }

    public static class MistVale
    {
        public static readonly V Gate=new V(0,0,-93), Exit=new V(0,0,-146),
            Elder=new V(-8,0,-156), Ribbon=new V(10,0,-157), River=new V(13,0,-172),
            Shrine=new V(0,0,-182), Court=new V(0,0,-176);
        public static readonly V[] Haunts={River,new V(6,0,-162),new V(-9,0,-167),new V(-4,0,-176)};
        public static readonly int[] Health={126,110,118,215};
        public static readonly string[] Names={"무덤귀","등짐귀","처녀귀","장승귀"};
        public static readonly V Checkpoint=new V(9,0,-133);
        public static float PassWidth(float z){return Movement.Clamp(1.31f+(-134-z)*.092f,1.31f,2.28f);}
        public static bool NorthRoad(float x,float z)
        {
            return z> -145.5f && z<=Checkpoint.z-1.18f && Math.Abs(x-Checkpoint.x)<PassWidth(z);
        }
        static bool Blocked(V p)
        {
            if(NorthRoad(p.x,p.z))return false;
            if(p.x< -29 || p.x>16 || p.z< -182.6f || p.z> -145.5f || (p-Elder).Length<.86f)return true;
            if(p.x< -16 && (p.z> -148 || p.z< -181))return true;
            if(Math.Abs(p.x+22)<3.48f && p.z< -177)return true;
            if(Math.Abs(p.x-5)<3.35f && p.z< -152 && p.z> -156.3f)return true;
            if(Math.Abs(p.x+8)<3.35f && p.z< -157 && p.z> -161.3f)return true;
            if(Math.Abs(p.x-10)<3.28f && p.z< -158 && p.z> -161.6f)return true;
            return false;
        }
        public static V Slide(V p,V next)
        {
            if(Blocked(new V(next.x,0,p.z)))next.x=p.x;
            if(Blocked(next))next.z=p.z;
            return next;
        }
    }
    public sealed partial class FerryQuests
    {
        public const string LedgerTitle="죽은 자의 명부";
        public const int LedgerXp=750,LedgerPotions=6;
        public LedgerStep Ledger;
        public bool InVale;
        public bool LedgerOpen {get{return SendOpen && Send==SendStep.Complete;}}
        public QuestStage LedgerStage {get{return Ledger==LedgerStep.Offer?QuestStage.Available:
            Ledger==LedgerStep.Return?QuestStage.Ready:Ledger==LedgerStep.Complete?QuestStage.Complete:QuestStage.Accepted;}}
        public V LedgerTarget
        {
            get
            {
                switch(Ledger)
                {
                    case LedgerStep.Offer:return Inn;
                    case LedgerStep.Ribbon:return MistVale.Ribbon;
                    case LedgerStep.Stocking:return MistVale.River;
                    case LedgerStep.Shard:case LedgerStep.Trial:return MistVale.Shrine;
                    default:return MistVale.Elder;
                }
            }
        }
        public bool AtLedger(Encounter f)
        {
            if(!LedgerOpen || Across || f.Finished || f.Trial || f.Player.Willow || Ledger==LedgerStep.Complete)return false;
            if(Ledger==LedgerStep.Offer)return f.Training && Nearby(f.Player.Position)==Landmark.Inn;
            return f.Player.Vale && f.Pursuers==0 && (f.Player.Position-LedgerTarget).Length<=2.35f;
        }
        public bool AdvanceLedger(Encounter f,LedgerStep step)
        {
            if(step!=Ledger || !AtLedger(f) || step==LedgerStep.Trial)return false;
            if(step!=LedgerStep.Offer && !f.LanternLit)return false;
            if(step==LedgerStep.Stocking && f.Mobs[0].Hp>0)return false;
            if(step==LedgerStep.Return)
            {
                Potions+=LedgerPotions;
                f.GrantExperience(LedgerXp);
                Record(f);
            }
            Ledger++;
            return true;
        }
    }

    public sealed partial class Encounter
    {
        public const int WardenHp=680,SealHp=64,WardenXp=300,LastInkHp=WardenHp*3/10;
        public const float WardenIntro=3.26f,InkCut=2.26f,BookReach=2.28f;
        public bool LastInk {get;private set;}
        public float InkTime {get{return Time+FilmAge+(LastInk?WardenIntro:0);}}
        public float SentenceLength {get{return LastInk?6.5f:8;}}
        public static readonly V[] Pages={new V(-3.26f,0,-176),new V(0,0,-179.14f),new V(3.26f,0,-176)};
        int openingSlot;
        public int BoundPage {get;private set;}
        public bool PageSeen {get{return Sealed && LanternLit;}}
        public bool PageInReach {get{return PageSeen && (Player.Position-Mobs[1].Position).Length<=BookReach;}}
        void SummonBooks()
        {
            var boss=Mobs[0];
            boss.Warning=boss.Flash=boss.Splash=0;
            boss.Position=MistVale.Court+new V(0,0,-4.56f);
            boss.Ready=.95f;
            Judgments++;
            if(Judgments==2){LastInk=true;BossFilm=InkCut;}
            BoundPage=(openingSlot+Judgments-1)%3;
            V p=Pages[BoundPage];
            Mirage=0;
            LightLantern(false);
            Sentence=SentenceLength;
            Mobs[1]=new Drowned(p.x,p.z,0){Hp=SealHp,Temperament=Temper.Chase};
            Alive=Pursuers=2;
            StopInkAttacks();
        }
        void StopInkAttacks()
        {
            BurnsLeft=0;
            queuedCharm=false;
            for(int j=0;j<Charms.Length;j++)Charms[j].Live=false;
        }
        void RipPage()
        {
            Sentence=0;
            BrokenSeals++;
            LastTear=Time;
            StopInkAttacks();
            Mobs[0].Position=MistVale.Court+new V(0,0,-2.25f);
            Mobs[0].Ready=1.33f;
        }
        public bool Trial {get;private set;}
        public float Slow,Sentence,Mirage;
        public bool Chains;
        public V ChainOrigin,ChainAxis;
        public int Judgments,BrokenSeals;
        public float LastTear {get;private set;}
        public bool Veiled {get{return (General && Darkness>0 || Sealed || (Trial || InkJudge || DreamLord) && Mirage>0) && !LanternLit;}}
        public bool Sealed {get{return Trial && Sentence>0;}}
        public static Encounter ValeFight(int xp,V at,int hp,bool trial,int firstPage=0)
        {
            var f=new Encounter(false,xp,true);
            f.Trial=trial;
            f.Player.Vale=f.Roaming=true;
            f.Player.BoundCourt=trial;
            f.Player.Position=at;
            f.Player.Facing=f.Player.Yaw=(float)Math.PI;
            f.Player.Zoom=6.15f;
            f.Player.Pitch=.36f;
            f.Health=hp>0?Math.Min(hp,f.Hero.MaxHealth):f.Hero.MaxHealth;
            f.State=ActionState.Skirmish;
            f.Spirit=0;
            if(trial)
            {
                f.BossFilm=WardenIntro;
                f.openingSlot=firstPage%3;
                f.Mobs=new[]{new Drowned(0,-178,.93f){Hp=WardenHp,Temperament=Temper.Chase},
                    new Drowned(0,-175,0){Hp=0,DeathAge=10}};
                f.Alive=f.Pursuers=1;
            }
            else
            {
                f.Mobs=new Drowned[4];
                for(int i=0;i<4;i++)f.Mobs[i]=new Drowned(MistVale.Haunts[i].x,MistVale.Haunts[i].z,.43f){Hp=MistVale.Health[i]};
                f.Alive=4;
            }
            return f;
        }
        public bool InChains(V p)
        {
            V d=p-ChainOrigin;
            float along=V.Dot(d,ChainAxis);
            return along>=-.4f && along<=13 && Math.Abs(d.x*ChainAxis.z-d.z*ChainAxis.x)<1.12f;
        }
        void TickWarden(float dt)
        {
            var m=Mobs[0];
            m.Flash=Cool(m.Flash,dt);m.Splash=Cool(m.Splash,dt);
            if(Sealed)
            {
                Mobs[1].Flash=Cool(Mobs[1].Flash,dt);
                Sentence=Cool(Sentence,dt);
                if(Sentence==0){Health=0;StopInkAttacks();Enter(ActionState.Fallen,0);}
                return;
            }
            if(Mirage>0)
            {
                Mirage=Cool(Mirage,dt);
                if(Mirage==0 && !LanternLit)ReceiveStrike(55);
                if(!LanternLit || Mirage>3)return;
            }
            if(m.Warning>0)
            {
                m.Warning=Cool(m.Warning,dt);
                if(m.Warning>0)return;
                m.Splash=.26f;
                if(Chains?InChains(Player.Position):(Player.Position-m.Strike).Length<=StrikeRadius)ReceiveStrike(Chains?63:57);
                Waves++;
                m.Ready=LastInk?.42f:m.Hp>WardenHp/2?.76f:.53f;
                return;
            }
            m.Ready=Cool(m.Ready,dt);
            if(m.Ready>0)return;
            if(Waves%3==2 && Mirage==0 && Calls<=Waves/3)
            {
                Calls++;LightLantern(false);Mirage=4.2f;
                m.Position=MistVale.Court+new V(Calls%2==1?3:-3,0,-1);
                return;
            }
            Chains=Waves%2==1;
            m.Strike=Player.Position;
            ChainOrigin=m.Position;
            ChainAxis=(Player.Position-m.Position).Length<.05f?new V(0,0,1):(Player.Position-m.Position).Unit;
            m.Warning=WindupTime;
        }
        void TickVale(float dt)
        {
            if(Player.WolhaVillage || Player.Garden){TickMoon(dt);return;}
            if(Player.Temple){TickTemple(dt);return;}
            if(Player.Road){TickRoad(dt);return;}
            if(Trial){TickWarden(dt);return;}
            Slow=Cool(Slow,dt);
            Pursuers=0;
            for(int i=0;i<Mobs.Length && !Finished;i++)
            {
                var m=Mobs[i];
                V home=Hollow.Home(i),d=Player.Position-m.Position;
                float distance=d.Length;
                m.Flash=Cool(m.Flash,dt);m.Splash=Cool(m.Splash,dt);
                if(m.Hp<=0){m.DeathAge+=dt;continue;}
                if(m.Temperament==Temper.Watch && distance<6.25f)m.Temperament=Temper.Chase;
                if(m.Temperament==Temper.Chase && (Player.Position-home).Length>10.5f)
                {
                    m.Temperament=Temper.Return;m.Warning=0;
                    if(BrandTarget==i)BurnsLeft=0;
                }
                if(m.Temperament==Temper.Return)
                {
                    m.Position+=(home-m.Position).Unit*Math.Min((home-m.Position).Length,dt*4.8f);
                    if((home-m.Position).Length<.06f){ResetSpirit(m);m.Hp=Hollow.Strength(i);}
                    continue;
                }
                if(m.Temperament!=Temper.Chase)continue;
                Pursuers++;
                if(m.Warning>0)
                {
                    m.Warning=Cool(m.Warning,dt);
                    if(m.Warning>0)continue;
                    m.Splash=.26f;
                    m.Ready=i>=Hollow.First?1.02f:i==3?.97f:1.23f;
                    if((Player.Position-m.Strike).Length<=StrikeRadius && Hurt<.07f)
                    {
                        if(i==2 && !Player.Evading)Slow=1.66f;
                        ReceiveStrike(i>=Hollow.First?(i==8?38:28):i==3?35:i==2?20:i==1?25:22);
                    }
                    continue;
                }
                m.Ready=Cool(m.Ready,dt);
                if(i==2 && m.Ready==0 && distance>2.1f)
                    m.Position=MistVale.Slide(Player.Position,Player.Position-Player.Forward*1.45f);
                if(m.Ready==0 && (i==1 || i==2 || distance<1.9f))
                {
                    m.Strike=Player.Position;
                    m.Warning=WindupTime;
                }
                else if(distance>(i==1?5:1.22f))
                {
                    V delta=d.Unit*(dt*(i==3?2.38f:3.14f));
                    if(i>=Hollow.First)
                    {
                        for(int j=Hollow.First;j<Mobs.Length;j++)
                        {
                            V gap=m.Position-Mobs[j].Position;
                            if(i!=j && Mobs[j].Hp>0 && gap.Length<1.22f)delta+=gap.Unit*((1.22f-gap.Length)*dt*5);
                        }
                    }
                    m.Position+=delta;
                }
            }
        }
    }
}
