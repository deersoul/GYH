using System;

namespace GYH
{
    // -1 is the ferryman. Mob slots stay stable after death, so flight and
    // burn events cannot silently switch targets as the formation changes.
    public sealed partial class Encounter
    {
        public sealed partial class Drowned
        {
            public const int MaxHp=32;
            public const float Reach=1.52f, Windup=.76f;
            public int Hp=MaxHp;
            public V Position, Strike;
            public float Flash, Ready, Warning, Splash, DeathAge;
            public bool LotusHit;
            public Drowned(float x,float z,float delay)
            {
                Position=new V(x,0,z);
                Ready=delay;
            }
        }
        public Drowned[] Mobs {get;private set;}
        public int Alive {get;private set;}
        public int LastHurt=35;
        public int BrandTarget=-1, HitTarget=-1, LotusHits;
        public bool LotusBoss;
        // Practice targets have no HP, kill state or reward path.
        public sealed class PracticeTarget
        {
            public int LastDamage;
            public float HitTime=-10;
            public bool LotusHit;
        }
        public readonly PracticeTarget[] Targets;
        public bool Training {get {return Targets!=null && !Roaming;}}
        public bool InRange {get {return Roaming?Pursuers>0:Training && (Ground(Nearest())-Player.Position).Length<=6;}}
        public Encounter(bool withMobs=false,int totalXp=0,bool training=false)
            :this(withMobs,totalXp,training,false){}
        Encounter(bool withMobs,int totalXp,bool training,bool netFight,bool echoFight=false,bool surge=false)
        {
            if(training)
            {
                if(withMobs)throw new ArgumentException("Training cannot spawn enemies.");
                Targets=new PracticeTarget[Riverbank.Dummies.Length];
                for(int i=0;i<Targets.Length;i++)Targets[i]=new PracticeTarget();
                Player.OpenField=true;
            }
            Hero=new HeroProgress(totalXp);
            StartingLevel=Hero.Level;
            Health=Hero.MaxHealth;
            // Three inside the opening seal and one approaching from the back.
            if(surge)
            {
                Spirit=0;
                State=ActionState.Skirmish;
                Mobs=new[]{new Drowned(0,0,.68f){Position=Basin+new V(0,0,1.38f),Hp=SurgeHp},
                    new Drowned(0,0,0){Hp=0,DeathAge=10},new Drowned(0,0,0){Hp=0,DeathAge=10}};
            }
            else if(echoFight)
            {
                EchoFight=true;
                Spirit=0;
                State=ActionState.Skirmish;
                Mobs=new[]{new Drowned(0,0,.72f){Position=Hill.Ground(0,76.48f),Hp=EchoHp}};
            }
            else if(netFight)
            {
                Nets=true;
                Spirit=0;
                State=ActionState.Skirmish;
                Mobs=new[]{new Drowned(-2.86f,50.08f,.55f),new Drowned(-5.55f,52.14f,1.94f)};
            }
            else Mobs=withMobs?new[]{
                new Drowned(-1.82f,-1.59f,.48f),
                new Drowned(.18f,-.66f,1.16f),
                new Drowned(2.25f,-1.71f,1.71f),
                new Drowned(3.38f,1.49f,2.25f)
            }:new Drowned[0];
            Alive=surge?1:Mobs.Length;
        }
        public bool Lives(int id){return Roaming?id>=0 && id<Mobs.Length && !(Trial && Sealed && (id==0 || !PageInReach)) && Mobs[id].Hp>0 && Mobs[id].Temperament==Temper.Chase:Training?id>=0 && id<Targets.Length:id<0?Spirit>0:Mobs[id].Hp>0;}
        public V Ground(int id){return id<0?Ghost:Training?Riverbank.Dummies[id]:Mobs[id].Position;}
        public V AimPoint(int id){if(Sentencer && CanBreakSeal)return Original+new V(0,1.32f,0);
            if(EchoFight)return (SourceLit?VoiceRoot:Ground(id))+new V(0,SourceLit?1.38f:1.58f,0);
            return Ground(id)+new V(0,Trial?(id==0?1.94f:1.26f):Training?1.15f:InkJudge || DreamLord?1.79f:Sentencer?1.87f:Jailers?1.14f:Oblivion?1.5f:Gatekeeper?1.66f:General && id==0?(Dismounted?1.43f:2.31f):id<0?1.28f:.87f,0);}
        int Nearest()
        {
            V d=Ghost-Player.Position;
            float best=Lives(-1)?V.Dot(d,d):float.MaxValue;
            int current=-1;
            int count=Training?Targets.Length:Mobs.Length;
            for(int i=0;i<count;i++)
            {
                if(!Lives(i))continue;
                d=Ground(i)-Player.Position;
                float distance=V.Dot(d,d);
                if(distance<best){best=distance;current=i;}
            }
            return current;
        }
        public bool LotusReady {get {return !Finished && !Calling && !TigerHidden && StolenSkill!=1 && !Shrouded && InLotus(Ground(Nearest()));}}
        void Lotus()
        {
            // Resolve one instantaneous disc. Later movement across its visual
            // afterglow does not grant another hit or change the original list.
            int power=Hero.LotusPower;
            LotusCenter=Player.Position;
            LotusBoss=Lives(-1) && InLotus(Ghost);
            LotusHits=0;
            int count=Training?Targets.Length:Mobs.Length;
            for(int i=0;i<count;i++)
            {
                bool hit=Lives(i) && InLotus(Ground(i));
                if(Training)Targets[i].LotusHit=hit;
                else Mobs[i].LotusHit=hit;
                if(!hit)continue;
                Damage(i,power,.20f,HitKind.Lotus);
                LotusHits++;
            }
            if(LotusBoss){Damage(-1,power,.20f,HitKind.Lotus);LotusHits++;}
        }
        bool Damage(int id,int amount,float flash,HitKind kind)
        {
            if(!Lives(id) || Shrouded || SoulBell>0 || Veiled || (id==0 && Mist && !LanternLit))return false;
            if(Forgery)
            {
                if(CanBreakSeal && (kind==HitKind.Charm || kind==HitKind.Counter))ReleaseEdict(true);
                return false;
            }
            if(Training)
            {
                RegisterImpact(id,amount,kind);
                Targets[id].LastDamage=amount;
                Targets[id].HitTime=Time;
                return true;
            }
            if(id<0)
            {
                int before=Spirit;
                Flash=Math.Max(flash,Flash);
                Spirit=Math.Max(0,Spirit-amount);
                if(KeeperDuel && !HighTide && Spirit<=MaxSpirit/2)
                {
                    Spirit=Math.Max(1,Spirit);
                    RaiseTide();
                }
                if(Tiger && before>FuryHP && Spirit<=FuryHP)
                {
                    Spirit=Math.Max(1,Spirit);
                    StartFury();
                }
                RegisterImpact(id,before-Spirit,kind);
                if(Spirit==0)Enter(ActionState.Skirmish,0);
            }
            else
            {
                var m=Mobs[id];
                bool seal=Calling && SourceLit && (kind==HitKind.Charm || kind==HitKind.Counter);
                if(Calling && !seal && kind!=HitKind.Burn)return false;
                m.Flash=Math.Max(flash,m.Flash);
                int before=m.Hp;
                if(ReleaseGuards && ChainStun>0)amount+=amount/2;
                m.Hp=Math.Max(0,before-amount);
                if(InkJudge)CrossInkThreshold(m);
                if(DreamLord)BreakDream(m);
                if(Sentencer && before>SentencerHp/2 && Wrath)BreakSentence(m);
                if(Oblivion)Fracture(m);
                if(General && id==0)CrossGeneralThreshold(m);
                if(Gatekeeper && id==0 && !BrokenVow && m.Hp<=GatekeeperHp/2)BreakVow(m);
                bool hearing=Trial && id==0 && Judgments<2 && m.Hp<=(Judgments==0?WardenHp*68/100:LastInkHp);
                if(hearing)m.Hp=Math.Max(1,m.Hp);
                bool quench=EchoFight && !ShrineDark && m.Hp<=SilenceHp;
                bool flood=Surge && id==0 && !Storm && m.Hp<=StormHp;
                if(quench || flood)m.Hp=Math.Max(1,m.Hp);
                RegisterImpact(id,before-m.Hp,kind);
                if(hearing)SummonBooks();
                if(seal)SealVoice();
                if(quench)QuenchShrine();
                if(flood)BreakLevee();
                if(m.Hp==0)
                {
                    if(Trial && id==1)RipPage();
                    if(Roaming){if(!Trial && !General && !Gatekeeper)FieldKills++;Pursuers--;}
                    Alive--;m.Warning=m.Splash=0;
                    if(ReleaseGuards)EndChain();
                    if((General || Surge) && id==0)
                    {
                        for(int i=1;i<Mobs.Length;i++)Mobs[i].Hp=0;
                        Alive=0;
                    }
                }
            }
            if((id<0?Spirit:Mobs[id].Hp)==0)
            {
                RewardKill(id);
                if(id==BrandTarget){BurnsLeft=0;BurnAge=10;}
            }
            if((!Roaming || Trial || General || Gatekeeper) && Spirit==0 && Alive==0) Enter(ActionState.Cleared,0);
            return true;
        }
        void TickMobs(float step)
        {
            for(int i=0;i<Mobs.Length;i++)
            {
                var m=Mobs[i];
                if(m.Hp<=0){m.DeathAge+=step;continue;}
                m.Flash=Math.Max(0,m.Flash-step);
                m.Ready=Math.Max(0,m.Ready-step);
                m.Splash=Math.Max(0,m.Splash-step);
                if(m.Warning>0)
                {
                    m.Warning=Math.Max(0,m.Warning-step);
                    if(m.Warning==0)
                    {
                        m.Ready=1.48f+i*.135f;
                        m.Splash=.26f;
                        if(Nets)Waves++;
                        if((Player.Position-m.Strike).Length<=StrikeRadius)
                        {
                            if(Player.Evading)RegisterDodge(.43f);
                            else if(Hurt<=.08f)
                            {
                                LastHurt=Nets?20:Rescue?13:8;
                                LastHurt=HardHit(LastHurt);
                                Health=Math.Max(0,Health-LastHurt);
                                Hurt=.31f;
                                if(Health==0){Enter(ActionState.Fallen,0);return;}
                            }
                        }
                    }
                    continue;
                }
                V d=Player.Position-m.Position;
                if(m.Ready<=0 && d.Length<=(Nets?3.18f:1.87f))
                {
                    m.Strike=Player.Position;
                    m.Warning=WindupTime;
                    continue;
                }
                // Keep the spirits in separate lanes when they close on Soha.
                V move=d.Unit*Movement.Clamp((d.Length-(Nets?2.19f:1.41f))*3,-1,1.65f+.14f*i);
                for(int j=0;j<Mobs.Length;j++)
                {
                    if(j==i || !Lives(j))continue;
                    V gap=m.Position-Mobs[j].Position;
                    float space=Nets?2.72f:1.2f;
                    if(V.Dot(gap,gap)<space*space)move+=gap.Unit*((space-gap.Length)*4);
                }
                if(Nets)
                {
                    // Move in the flooded lane, sliding along houses instead of clamping to the original dock.
                    m.Position=WillowBank.Slide(m.Position,m.Position+move*(1.29f*step),Player.SurvivorVisible);
                    continue;
                }
                m.Position+=move*step;
                m.Position.x=Movement.Clamp(m.Position.x,-6.7f,6.7f);
                m.Position.z=Movement.Clamp(m.Position.z,-9.7f,9.7f);
            }
        }
    }
}
