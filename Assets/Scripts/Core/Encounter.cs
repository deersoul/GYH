using System;

namespace GYH
{
    public enum ActionState { Waiting, Pursuit, Warning, Impact, Recovery, Cleared, Fallen, Skirmish, Mimic, Vanish }

    // Simulation in deck coordinates. Timing and hit tests are identical on desktop and touch.
    public sealed partial class Encounter
    {
        public const int MaxSpirit=120;
        public const float CastPeriod=.48f, WarningTime=1.1f, Radius=2.65f;
        public readonly Movement Player=new Movement();
        public int Health, Spirit=MaxSpirit;
        public V Ghost=new V(1.55f,0,4.8f), Center;
        public ActionState State=ActionState.Waiting;
        public float Remaining, CastDelay, Hurt, Flash, Dodge, Time;
        public int Hits, Dodges, Casts;
        public const float PerfectWindow=.16f, CounterWindow=1.6f;
        public int PerfectDodges {get;private set;}
        public V PerfectPoint {get;private set;}
        public float PerfectAge {get{return Time-perfectAt;}}
        public bool CounterReady {get{return counterArmed && PerfectAge<CounterWindow && !Finished;}}
        public bool CounterHit {get;private set;}
        public int LastCharmDamage {get;private set;}
        float perfectAt=-10;
        int rewardedRoll=-1;
        bool counterArmed,queuedCharm;
        void RegisterDodge(float duration,bool threatened=true)
        {
            Dodge=duration;
            Dodges++;
            // A miss outside the circle still counts in the results, but grants no counter.
            if(!threatened || !Player.Evading || rewardedRoll==Rolls ||
                Player.Phase*Movement.RollSeconds>PerfectWindow+.00001f)return;
            rewardedRoll=Rolls;
            PerfectDodges++;
            perfectAt=Time;
            PerfectPoint=Player.Position;
            counterArmed=true;
        }
        public bool Finished { get { return State==ActionState.Cleared || State==ActionState.Fallen; } }
        public float Stance;
        // Ordinary warm light remains on the paper lantern. The spirit flame is player controlled.
        public bool LanternLit {get;private set;}
        public float LitAt {get;private set;}
        public bool TigerHidden {get {return Tiger && (State==ActionState.Vanish || (State==ActionState.Mimic && !LanternLit));}}
        public bool Reveals(V point)
        {
            V d=point-Player.Position;
            return LanternLit && !Finished && V.Dot(d,d)<=14*14;
        }
        public void LightLantern(bool lit)
        {
            if(Finished || lit==LanternLit)return;
            if(!lit && !Surge && Player.Willow && OldPier.BeyondBank(Player.Position))return;
            if(!lit)Player.PaperPath=false;
            LanternLit=lit;
            if(lit)LitAt=Time;
        }
        public const float Windup=.134f;
        public struct Charm { public int Target; public V Point, Direction; public bool Live, Counter; public float Windup; }
        public readonly Charm[] Charms=new Charm[2];

        // Skills use independent clocks. The real-time budget includes the brief
        // impact pause, while projectiles and the warning telegraph run in battle time.
        public const float SkillCooldown=7f, LotusRadius=4f, BurnPeriod=1f;
        public const int LotusDamage=24, BurnDamage=4, BurnCount=5;
        double lotusLeft,brandLeft;
        public float LotusCooldown {get {return (float)lotusLeft;}}
        public float BrandCooldown {get {return (float)brandLeft;}}
        public float OutOfReach;
        public float LotusAge=10, BrandAge=10, HitAge=10, BurnAge=10;
        public V LotusCenter;
        public int LotusCasts, BrandCasts, BurnTicks, BurnsLeft;
        public int OarBeats, Waves, Rolls;
        float burnNext;
        public float SkillAge {get {return Math.Min(LotusAge,BrandAge);}}
        public bool InLotus(V target)
        {
            V d=target-Player.Position;
            return d.x*d.x+d.z*d.z<=LotusRadius*LotusRadius;
        }
        static float Cool(float value,float dt)
        {
            return value<=dt+.00001f?0:value-dt;
        }
        void Skills(float dt,bool lotus,bool brand)
        {
            bool ready=!Player.Rolling && Hurt<.24f;
            if(ready && lotus && LotusCooldown<=0)
            {
                if(!LotusReady) OutOfReach=1.1f;
                else
                {
                    OutOfReach=0;
                    lotusLeft=SkillCooldown;
                    LotusAge=0;
                    LotusCasts++;
                    Lotus();
                }
            }
            if(ready && brand && (!Sealed || PageInReach) && BrandCooldown<=0 && !Finished && BossFilm<=0)
            {
                brandLeft=SkillCooldown;
                BrandAge=0;
                BrandCasts++;
                BrandTarget=Nearest();
                BurnsLeft=BurnCount;
                burnNext=.2f;
            }
            lotusLeft=lotusLeft<=dt+.000001?0:lotusLeft-dt;
            brandLeft=brandLeft<=dt+.000001?0:brandLeft-dt;
            OutOfReach=Cool(OutOfReach,dt);
        }

        void Enter(ActionState next,float duration)
        {
            if(next==ActionState.Warning) OarBeats++;
            if(next==ActionState.Impact) Waves++;
            if(next==ActionState.Cleared || next==ActionState.Fallen) BurnsLeft=0;
            State=next;
            Remaining=duration;
        }
        // Exploration runs the same motor and animation clock without aggro.
        public void Explore(float dt,float x,float z,bool walk,bool roll)
        {
            awardedThisTick=false;
            Time+=dt;
            if(roll && Player.Cooldown<=0) Rolls++;
            Player.OpenField=true;
            Player.Tick(dt,x,z,walk,roll);
        }
        public void Tick(float dt,float x,float z,bool walk,bool roll,bool cast,
                         bool lotus=false,bool brand=false,float paused=0)
        {
            if(Finished || dt<=0)return;
            if(BossFilm>0){BossFilm=Cool(BossFilm,dt);return;}
            awardedThisTick=false;
            if(Targets!=null && !Player.Vale)FieldBoundary(dt);
            // Remember a tap in the last part of the tumble, including on touch screens.
            if(Player.Rolling && Player.Phase>.70f && cast)queuedCharm=true;
            if(roll || lotus || brand)queuedCharm=false;
            cast|=queuedCharm;
            if(Targets!=null && !InRange)cast=lotus=brand=false;
            // A hidden beast cannot be locked onto. In-flight hits and burns still resolve.
            if(Veiled || SoulBell>0 || (Sealed && !PageInReach))cast=lotus=brand=false;
            if(Calling || (Mist && !LanternLit))lotus=brand=false;
            if(EchoShield || TigerHidden || (Mist && !LanternLit))cast=brand=false;
            if(Shrouded || Forgery)lotus=brand=false;
            if(Forgery && !CanBreakSeal)cast=false;
            Skills(dt,lotus && !roll && StolenSkill!=1,brand && !roll && StolenSkill!=2);
            // Keep short button presses responsive even on a hit-stop frame.
            dt=Math.Max(.0001f,dt-paused);
            // Substeps keep short invulnerability windows and projectile impacts frame independent.
            while(dt>0 && !Finished && BossFilm<=0)
            {
                float step=Math.Min(dt,1f/120);
                dt-=step;
                Time+=step;
                LotusAge+=step; BrandAge+=step; HitAge+=step; BurnAge+=step;
                if(BurnsLeft>0)
                {
                    burnNext-=step;
                    if(burnNext<=.00001f)
                    {
                        burnNext+=BurnPeriod;
                        BurnsLeft--;
                        BurnTicks++;
                        BurnAge=0;
                        Damage(BrandTarget,Hero.BurnPower,.088f,HitKind.Burn);
                        if(Finished || BossFilm>0)return;
                    }
                }
                if(roll && Player.Cooldown<=0) Rolls++;
                bool aiming=!EchoShield && !TigerHidden && (cast || CastDelay>.09f || SkillAge<.38f);
                int target=aiming?Nearest():-1;
                V? aim=aiming ? (V?)((CanBreakSeal?Original:Ground(target))-Player.Position):null;
                Player.Slowed=Slow>0;
                Player.Tick(step,x,z,walk,roll,aim);
                if(!Player.Rolling)queuedCharm=false;
                roll=false;
                Hurt=Math.Max(0,Hurt-step);
                Flash=Math.Max(0,Flash-step);
                Dodge=Math.Max(0,Dodge-step);
                CastDelay=Math.Max(0,CastDelay-step);
                Stance+=((cast || CastDelay>.085f || SkillAge<.38f ? 1:0)-Stance)*step*(cast?15:6);
                Remaining=Math.Max(0,Remaining-step);
                V toGhost=Ghost-Player.Position;
                if(!Training && State==ActionState.Waiting)
                {
                    if(!KeeperDuel && !cast && SkillAge>1 && toGhost.Length>6 && (Alive==0 || (Ground(Nearest())-Player.Position).Length>2.32f))continue;
                    Enter(ActionState.Skirmish,0);
                }
                if(State==ActionState.Skirmish && Spirit>0 &&
                    (Alive==0 || toGhost.Length<=5 || Spirit<MaxSpirit || (aiming && target<0)))
                    Enter(ActionState.Pursuit,0);
                if(Player.Vale)TickVale(step);
                else if(Roaming)TickField(step);
                else if(Surge)TickSurge(step);
                else if(EchoFight)TickEcho(step);
                else if(Mobs.Length>0) TickMobs(step);
                if(Finished || BossFilm>0)return;
                if(cast && (!Forgery || CanBreakSeal) && SoulBell<=0 && !Veiled && (!Roaming || (Pursuers>0 && Lives(target))) && !TigerHidden && !EchoShield && !(Mist && !LanternLit) && SkillAge>.27f && !Player.Rolling && CastDelay<=0 && Hurt<.24f)
                {
                    for(int i=0;i<Charms.Length;i++)
                    {
                        if(Charms[i].Live) continue;
                        CastDelay=CastPeriod;
                        Casts++;
                        Charms[i]=new Charm{Live=true,Counter=CounterReady,Target=target,Windup=Windup,Point=Player.Position+new V(0,1.32f,0),Direction=(Ground(target)-Player.Position).Unit};
                        counterArmed=false;
                        break;
                    }
                }
                for(int i=0;i<Charms.Length;i++)
                {
                    if(!Charms[i].Live) continue;
                    if(Charms[i].Windup>0)
                    {
                        Charms[i].Windup=Math.Max(0,Charms[i].Windup-step);
                        Charms[i].Point=Player.Position+new V(.237f,1.458f,.86f).Turn(Player.Facing);
                        if(Charms[i].Windup>0 && !Player.Rolling) continue;
                        Charms[i].Windup=0;
                    }
                    if(!Lives(Charms[i].Target))Charms[i].Target=Nearest();
                    if(Roaming && Charms[i].Target<0){Charms[i].Live=false;continue;}
                    V delta=AimPoint(Charms[i].Target)-Charms[i].Point;
                    if(delta.Length<=.42f+step*16)
                    {
                        Charms[i].Live=false;
                        int id=Charms[i].Target;
                        bool counter=Charms[i].Counter;
                        int power=Hero.Attack+(counter?(Hero.Attack+1)/2:0);
                        if(!Damage(id,power,counter?.26f:.2f,counter?HitKind.Counter:HitKind.Charm))continue;
                        HitAge=0;
                        Hits++;
                        HitTarget=id;
                        LastCharmDamage=LastImpact;
                        CounterHit=counter;
                        if(Finished || BossFilm>0)return;
                    }
                    else
                    {
                        Charms[i].Direction=delta.Unit;
                        Charms[i].Point+=delta.Unit*(step*16);
                    }
                }

                if(Tiger){TickTiger(step);continue;}
                if(KeeperDuel && Spirit>0){TickKeeper(step);continue;}
                switch(State)
                {
                    case ActionState.Pursuit:
                        // A floating spirit can cross crates. Commit the strike to a fixed point.
                        if(toGhost.Length>2.4f)
                            Ghost=Ghost-toGhost.Unit*(step*3.88f);
                        else
                        {
                            Center=Player.Position;
                            Enter(ActionState.Warning,WarningTime);
                        }
                        break;
                    case ActionState.Warning:
                        // The three knocks align with the oar movement and warn without a HUD.
                        if(Remaining<=.76f && Remaining+step>.76f) OarBeats++;
                        if(Remaining<=.42f && Remaining+step>.42f) OarBeats++;
                        if(Remaining>0) break;
                        Enter(ActionState.Impact,.29f);
                        if((Player.Position-Center).Length>Radius || Player.Evading)
                        {
                            RegisterDodge(.55f,(Player.Position-Center).Length<=Radius);
                        }
                        else
                        {
                            Hurt=.43f;
                            LastHurt=HardHit(35);
                            Health=Math.Max(0,Health-LastHurt);
                            if(Health==0) Enter(ActionState.Fallen,0);
                        }
                        break;
                    case ActionState.Impact:
                        if(Remaining<=0) Enter(ActionState.Recovery,.32f);
                        break;
                    case ActionState.Recovery:
                        if(Remaining<=0) Enter(ActionState.Pursuit,0);
                        break;
                }
            }
        }
    }
}
