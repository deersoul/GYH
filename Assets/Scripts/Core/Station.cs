using System;
namespace GYH
{
    public enum StationStep { Offer, Seals, Guards, Duel, Father, Complete }
    public static class Yucheon
    {
        public static readonly V Pass=new V(-10,0,-146.6f), Exit=new V(0,0,-237),
            Ring=new V(0,0,-265), Gate=new V(0,0,-258), Father=new V(0,0,-272);
        public static readonly V[] Totems={new V(-9,0,-245),new V(9,0,-248),new V(-4,0,-254)};
        public static V Guard(int id){return Totems[id/2]+new V((id%2==0?-1:1)*2,0,-1.34f);}
        public static V Bound(V p,float radius)
        {
            V d=p-Ring;
            return d.Length>radius?Ring+d.Unit*radius:p;
        }
        static V Outside(V p,V center,float radius)
        {
            V offset=p-center;
            if(offset.Length>=radius)return p;
            return center+(offset.Length<.0001f?new V(0,0,1):offset.Unit)*radius;
        }
        public static V Walk(V p,bool duel,bool open)
        {
            if(duel)return Bound(p,7.48f);
            p.x=Movement.Clamp(p.x,-14,14);
            p.z=Movement.Clamp(p.z,open?-273:-258.7f,-236);
            foreach(V post in Totems)p=Outside(p,post,.68f);
            if(open)p=Outside(p,Father,1.05f);
            return p;
        }
    }

    public sealed partial class FerryQuests
    {
        public const string StationTitle="사라진 역참";
        public const int StationXp=1200,StationPots=7,StationCoins=3;
        public StationStep Station;
        public int Unbound,GuardKills;
        public bool OnRoad;
        public bool StationOpen { get {return MissingOpen && Missing==MissingStep.Complete;} }
        public QuestStage StationStage {get{return Station==StationStep.Offer?QuestStage.Available:
            Station==StationStep.Father?QuestStage.Ready:Station==StationStep.Complete?QuestStage.Complete:QuestStage.Accepted;}}
        public int NearestTotem(V p){return Hollow.Nearest(Yucheon.Totems,p,Unbound);}
        public V StationTarget(Encounter f)
        {
            if(Station==StationStep.Offer)return MistVale.Elder;
            if(!f.Player.Road)return Yucheon.Pass;
            if(Station==StationStep.Seals)return Yucheon.Totems[NearestTotem(f.Player.Position)];
            if(Station==StationStep.Guards)
            {
                int best=0;float range=float.MaxValue;
                for(int j=0;j<6;j++)
                {
                    if(f.Mobs[j].Hp<=0)continue;
                    float d=(f.Mobs[j].Position-f.Player.Position).Length;
                    if(d<range){range=d;best=j;}
                }
                return f.Mobs[best].Position;
            }
            return Station==StationStep.Duel?Yucheon.Gate:Station==StationStep.Father?Yucheon.Father:Yucheon.Exit;
        }
        public bool NearStation(Encounter f)
        {
            return StationOpen && !f.Player.Temple && !Across && !f.Finished && !f.Trial && !f.General && f.Player.Vale && f.Pursuers==0 &&
                (StationTarget(f)-f.Player.Position).Length<2.45f;
        }
        public bool AdvanceStation(Encounter f,StationStep step)
        {
            if(step!=Station || !NearStation(f) || !f.LanternLit)return false;
            if(step==StationStep.Offer && !f.Player.Road){Station=StationStep.Seals;return true;}
            if(!f.Player.Road)return false;
            if(step==StationStep.Seals)
            {
                int index=NearestTotem(f.Player.Position);
                Unbound|=1<<index;
                f.WakeGuards(index);
                if(Unbound==7)Station=StationStep.Guards;
                return true;
            }
            if(step!=StationStep.Father)return false;
            Station=StationStep.Complete;
            Coins+=StationCoins;Potions+=StationPots;
            f.GrantExperience(StationXp);Record(f);
            return true;
        }
        void RecordStation(Encounter f)
        {
            if(!StationOpen || !f.Player.Road)return;
            if(f.General)
            {
                if(Station==StationStep.Duel && f.State==ActionState.Cleared)Station=StationStep.Father;
                return;
            }
            if(Station!=StationStep.Seals && Station!=StationStep.Guards)return;
            for(int i=0;i<6;i++)
                if((Unbound&(1<<(i/2)))!=0 && f.Mobs[i].Hp<=0)GuardKills|=1<<i;
            if(Unbound==7 && GuardKills==63)Station=StationStep.Duel;
        }
    }

    public sealed partial class Encounter
    {
        public const int GeneralHp=980,GuardHp=172,RetainerHp=65;
        public bool General {get;private set;}
        public bool Charging {get;private set;}
        public bool Frenzy {get{return General && Mobs[0].Hp<=GeneralHp*3/10;}}
        public float Gallop,Darkness;
        public V DashFrom,DashTo;
        public int Charges,Swings,Summons,Shrouds;
        bool trampled,nextRush=true;
        public const float GeneralIntro=3.35f,DismountCut=2.72f,ChargeSeconds=.64f,ColumnSeconds=1.22f;
        public const float ColumnWidth=1.04f;
        public bool Dismounted {get;private set;}
        public bool Mounted {get{return General && !Dismounted;}}
        public bool Volley {get;private set;}
        public bool Columns {get;private set;}
        public int Flights, Cavalry;
        public float RideTime {get{return Time+FilmAge+(Dismounted?GeneralIntro:0);}}
        public float ColumnTime {get{return Columns && Gallop>0?1-Gallop/ColumnSeconds:0;}}
        public V Lane(int i){return DashFrom+new V(i*4.25f,0,0);}
        public float BladeRange {get{return Dismounted?3.28f:3.66f;}}
        public float AttackRadius {get{return Volley?1.78f:BladeRange;}}
        public V JumpAxis;
        public V LandingStart;
        int lastVolley;
        bool fullCharge;
        void CrossGeneralThreshold(Drowned m)
        {
            if(!Dismounted && m.Hp<=GeneralHp/2)
            {
                m.Hp=GeneralHp/2;
                LandingStart=m.Position;
                V toCentre=Yucheon.Ring-m.Position;
                JumpAxis=toCentre.Length>.1f?toCentre.Unit:new V(1,0,0);
                m.Position=Yucheon.Bound(LandingStart+JumpAxis*1.72f,6.85f);
                Dismounted=true;
                BossFilm=DismountCut;
                Charging=Volley=false;
                Darkness=Gallop=m.Warning=m.Splash=m.Flash=0;
                m.Ready=.68f;
                BurnsLeft=0;
                for(int i=0;i<Charms.Length;i++)Charms[i].Live=false;
                queuedCharm=false;
            }
            // Even a very strong counter cannot skip the first ghost charge.
            if(Dismounted && !fullCharge && m.Hp<=GeneralHp/5)
            {
                if(!Columns)
                {
                    m.Splash=m.Warning=m.Ready=Darkness=0;
                    StartColumns(m);
                }
                m.Hp=Math.Max(1,m.Hp);
            }
        }
        void StartColumns(Drowned m)
        {
            Charging=Columns=true;
            Volley=false;
            trampled=false;
            float x=Movement.Clamp(Player.Position.x,-5.8f,5.8f);
            DashFrom=Yucheon.Ring+new V(x,0,-10);
            DashTo=DashFrom+new V(0,0,20);
            m.Strike=DashTo;
            m.Warning=RoadDelay;
        }
        public float RoadDelay {get{return Columns?1.31f:Volley?1.04f:Frenzy?.84f:Dismounted?.96f:1.16f;}}
        public static Encounter RoadFight(FerryQuests q,int hp,bool boss)
        {
            var f=ValeFight(q.TotalXp,boss?Yucheon.Ring+new V(0,0,5.5f):Yucheon.Exit-new V(0,0,3),hp,false);
            f.Player.Road=true;
            f.Player.Riding=f.General=boss;
            f.Player.StationVisible=q.Station>=StationStep.Father;
            f.Player.Zoom=boss?7.8f:6.3f;
            f.Player.Pitch=boss?.43f:.37f;
            f.Mobs=new Drowned[boss?3:6];f.Alive=0;
            for(int i=0;i<f.Mobs.Length;i++)
            {
                f.Mobs[i]=new Drowned(0,-264,.72f){Hp=0,DeathAge=20};
                if(boss || (q.Unbound&(1<<(i/2)))==0 || (q.GuardKills&(1<<i))!=0)continue;
                f.Wake(i,Yucheon.Guard(i),GuardHp);
            }
            if(boss)
            {
                f.BossFilm=GeneralIntro;
                f.Wake(0,Yucheon.Ring+new V(0,0,-4),GeneralHp);
                f.Pursuers=1;
            }
            f.LightLantern(true);
            return f;
        }
        void Wake(int id,V p,int hp)
        {
            Mobs[id]=new Drowned(p.x,p.z,.71f+.15f*id){Hp=hp,Temperament=General?Temper.Chase:Temper.Watch};
            Alive++;
        }
        internal void WakeGuards(int index)
        {
            for(int i=index*2;i<index*2+2;i++)Wake(i,Yucheon.Guard(i),GuardHp);
        }
        void TickRoad(float dt)
        {
            Pursuers=0;
            if(General)
            {
                Pursuers=1;TickGeneral(dt);
                if(Finished)return;
            }
            TickGuards(dt);
        }
        void TickGuards(float dt)
        {
            for(int i=General?1:0;i<Mobs.Length && !Finished;i++)
            {
                var m=Mobs[i];
                if(m.Hp==0){m.DeathAge+=dt;continue;}
                m.Flash=Cool(m.Flash,dt);m.Splash=Cool(m.Splash,dt);
                V home=Player.Garden?DreamGarden.Haunts[i]:Player.WolhaVillage?(Mobs.Length==2?Wolha.RoadSouls[i]:Wolha.Haunts[i]):General?Yucheon.Ring:Jailers?GuardOrigin(i):FareHunt?SpiritShore.Haunts[i]:Yucheon.Guard(i),d=Player.Position-m.Position;
                if(m.Temperament==Temper.Watch && d.Length<(Jailers?5.1f:FareHunt?4.9f:6.7f))m.Temperament=Temper.Chase;
                bool retreat=OnWake?false:Player.Garden?Player.Position.z> -543 || (Player.Position-home).Length>9.8f:
                    Player.WolhaVillage?(Mobs.Length==2?Player.Position.z< -450 || Player.Position.z> -427:Player.Position.z> -452) || (Player.Position-home).Length>10:
                    Jailers?(Player.Position-home).Length>9 || Player.Position.z> -400:FareHunt?(Player.Position-home).Length>8.3f || Player.Position.z> -277 || Math.Abs(Player.Position.x)<3.35f:
                    !General && (Player.Position-home).Length>11;
                if(retreat && m.Temperament==Temper.Chase)
                {
                    m.Temperament=Temper.Return;m.Warning=0;
                    if(ReleaseGuards){EndChain();m.Splash=0;}
                    if(BrandTarget==i)BurnsLeft=0;
                }
                if(m.Temperament==Temper.Return)
                {
                    m.Position+=(home-m.Position).Unit*Math.Min((home-m.Position).Length,4.2f*dt);
                    if((home-m.Position).Length<.06f){ResetSpirit(m);m.Hp=Player.Garden?DreamHp:Player.WolhaVillage?FacelessHp:Jailers?GuardHealth:FareHunt?WandererHp:GuardHp;}
                    continue;
                }
                if(m.Temperament!=Temper.Chase)continue;
                Pursuers++;
                if(ReleaseGuards){TickBoundGuard(m,dt);continue;}
                if(m.Warning>0)
                {
                    m.Warning=Cool(m.Warning,dt);
                    if(m.Warning==0)
                    {
                        m.Ready=1f;m.Splash=.23f;
                        if((Player.Position-m.Strike).Length<Drowned.Reach && Hurt<.055f)
                        {
                            bool grasp=FareHunt && !OnWake && !Player.Evading;
                            ReceiveStrike(Player.Garden?53:Player.WolhaVillage?48:General?18:Jailers?39:FareHunt?35:31);
                            if(grasp && !Finished)
                            {
                                if(i%2==0)Slow=.82f;
                                else LightLantern(false);
                            }
                        }
                    }
                }
                else
                {
                    m.Ready=Cool(m.Ready,dt);
                    if(d.Length<1.66f && m.Ready<=0){m.Strike=Player.Position;m.Warning=Drowned.Windup;}
                    else if(d.Length>1.12f)
                    {
                        V dir=d.Unit;
                        if(OnWake && m.Position.z>Player.WakeCentre.z+1.23f)
                        {
                            // Run down the two sides of the hull before closing in.
                            V rail=Player.WakeCentre+new V(i==1?1.88f:i==2?-3.6f:-1.88f,0,.77f);
                            dir=(rail-m.Position).Unit;
                        }
                        m.Position+=dir*(dt*(OnWake?4.5f:3.65f));
                    }
                }
            }
        }
        void TickGeneral(float dt)
        {
            var m=Mobs[0];
            m.Flash=Cool(m.Flash,dt);m.Splash=Cool(m.Splash,dt);
            if(Gallop>0)
            {
                Gallop=Cool(Gallop,dt);
                if(Columns)
                {
                    // Match the three visible riders exactly. The general stays on foot.
                    for(int lane=-1;lane<=1 && !trampled;lane++)
                    {
                        V d=Player.Position-(Lane(lane)+(DashTo-DashFrom)*ColumnTime);
                        if(Math.Abs(d.x)<=ColumnWidth && Math.Abs(d.z)<.92f)
                        {trampled=true;ReceiveStrike(68);}
                    }
                    if(Gallop==0)
                    {
                        fullCharge=true;
                        Cavalry++;
                        Columns=Charging=false;
                        m.Ready=.76f;
                    }
                }
                else
                {
                    m.Position=DashFrom+(DashTo-DashFrom)*(1-Gallop/ChargeSeconds);
                    if(!trampled && (Player.Position-m.Position).Length<1.46f){trampled=true;ReceiveStrike(62);}
                    if(Gallop==0){m.Ready=.59f;m.Splash=.19f;}
                }
                return;
            }
            if(m.Warning>0)
            {
                m.Warning=Cool(m.Warning,dt);
                if(m.Warning>0)return;
                if(Charging){if(!Columns)Charges++;Gallop=Columns?ColumnSeconds:ChargeSeconds;trampled=false;}
                else if(Volley)
                {
                    Flights++;
                    if((Player.Position-m.Strike).Length<AttackRadius)ReceiveStrike(41);
                    m.Splash=.29f;m.Ready=.62f;
                }
                else
                {
                    Swings++;
                    if((Player.Position-m.Position).Length<BladeRange)ReceiveStrike(Dismounted?61:55);
                    m.Splash=.35f;m.Ready=.63f;
                }
                return;
            }
            if(Darkness>0)
            {
                Darkness=Cool(Darkness,dt);
                if(LanternLit){Darkness=0;m.Ready=.57f;}
                else if(Darkness==0)ReceiveStrike(66);
                return;
            }
            m.Ready=Cool(m.Ready,dt);
            if(m.Ready>0)return;
            if(Shrouds<2 && m.Hp<=GeneralHp*(Shrouds==0?.68f:.30f))
            {
                Shrouds++;LightLantern(false);Darkness=4;return;
            }
            if(Summons<2 && m.Hp<=GeneralHp*(Summons==0?.81f:.46f) && Alive==1)
            {
                Summons++;
                for(int i=1;i<3;i++)Wake(i,Yucheon.Bound(Player.Position+new V(i==1?-2:2,0,-1.6f),6.7f),RetainerHp);
                m.Ready=1.53f;return;
            }
            V delta=Player.Position-m.Position;
            Volley=false;
            if(Dismounted && m.Hp<=GeneralHp/5 && Swings>=Cavalry*3+1)
            {
                StartColumns(m);return;
            }
            Charging=Mounted && nextRush;
            if(Mounted && Charges>lastVolley && delta.Length>3 && !Charging)
            {
                Volley=true;lastVolley=Charges;
                m.Strike=Player.Position;m.Warning=RoadDelay;return;
            }
            if(Charging)
            {
                nextRush=false;
                DashFrom=m.Position;
                V axis=delta.Length>.1f?delta.Unit:(Yucheon.Ring-m.Position).Unit;
                if(axis.Length<.1f)axis=new V(0,0,1);
                V rel=m.Position-Yucheon.Ring;
                float dot=V.Dot(rel,axis);
                float length=(float)Math.Sqrt(Math.Max(0,dot*dot+7.15f*7.15f-V.Dot(rel,rel)))-dot;
                DashTo=DashFrom+axis*Math.Min(length,delta.Length+3.5f);
                m.Strike=DashTo;
            }
            else if(delta.Length>(Dismounted?2.04f:2.85f))
            {
                m.Position+=delta.Unit*((Frenzy?5.43f:4.32f)*dt);return;
            }
            else {m.Strike=m.Position;nextRush=true;}
            m.Warning=RoadDelay;
        }
    }
}
