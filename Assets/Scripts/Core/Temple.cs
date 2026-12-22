using System;

namespace GYH
{
    public enum TempleStep { Offer, Stones, Challenge, Unseal, Complete }

    public static class Ruins
    {
        // The temple and Yucheon are separate maps in the same render bounds.
        public static readonly V Trail=new V(-23,0,-151), Exit=new V(0,0,-237),
            Altar=new V(0,0,-257), Court=new V(0,0,-264), Door=new V(0,0,-274);
        public static readonly V[] Stones={new V(8,0,-244),new V(-9,0,-248),new V(4,0,-253)};
        public static readonly string[] Names={"솔바람 비석","돌탑 비석","연꽃 비석"};
        public const float Radius=6.65f, RefugeRadius=1.78f;
        public static V Walk(V previous,V p,bool battle,bool cleared,bool open)
        {
            if(battle)
            {
                V offset=p-Court;
                return offset.Length>Radius?Court+offset.Unit*Radius:p;
            }
            p.z=Movement.Clamp(p.z,open?-284.12f:cleared?-273.1f:-257.6f,-236);
            if(open && p.z< -273.1f && p.z> -277 && Math.Abs(p.x)>1.92f)
            {
                if(previous.z>=-273.1f)p.z=-273.1f;
                else if(previous.z<=-277)p.z=-277;
                else p.x=Movement.Clamp(p.x,-1.92f,1.92f);
            }
            float edge=p.z<=-277?17.4f:12;
            p.x=Movement.Clamp(p.x,-edge,edge);
            foreach(V stone in Stones)
            {
                V d=p-stone;
                if(d.Length<1.01f)p=stone+(d.Length<.001f?new V(0,0,1):d.Unit)*1.01f;
            }
            return p;
        }
    }

    public sealed partial class FerryQuests
    {
        public const string TempleTitle="금지된 문";
        public const int TempleXp=1350,TemplePotions=7,TempleCoins=3;
        public TempleStep Temple;
        public int LitStones;
        public bool InTemple;
        public bool TempleOpen {get{return StationOpen && Station==StationStep.Complete;}}
        public QuestStage TempleStage {get{return Temple==TempleStep.Offer?QuestStage.Available:
            Temple==TempleStep.Unseal?QuestStage.Ready:Temple==TempleStep.Complete?QuestStage.Complete:QuestStage.Accepted;}}
        public int NextStone(V p){return Hollow.Nearest(Ruins.Stones,p,LitStones);}
        public V TempleTarget(Encounter f)
        {
            if(Temple==TempleStep.Offer)return MistVale.Elder;
            if(!f.Player.Temple)return Ruins.Trail;
            if(Temple==TempleStep.Stones)return Ruins.Stones[NextStone(f.Player.Position)];
            return Temple==TempleStep.Challenge?Ruins.Altar:Temple==TempleStep.Unseal?Ruins.Door:Ruins.Exit;
        }
        public bool NearTemple(Encounter f)
        {
            if(!TempleOpen || Across || !f.Player.Vale || f.Player.Road || f.Trial || f.Gatekeeper ||
                f.Finished || f.Pursuers!=0 || (f.Player.Temple && Temple==TempleStep.Offer))return false;
            return (TempleTarget(f)-f.Player.Position).Length<=2.45f;
        }
        public bool AdvanceTemple(Encounter f,TempleStep step)
        {
            if(step!=Temple || !f.LanternLit || !NearTemple(f))return false;
            if(step==TempleStep.Offer){Temple=TempleStep.Stones;return true;}
            if(!f.Player.Temple)return false;
            if(step==TempleStep.Stones)
            {
                LitStones|=1<<NextStone(f.Player.Position);
                if(LitStones==7)Temple=TempleStep.Challenge;
                return true;
            }
            if(step!=TempleStep.Unseal || LitStones!=7)return false;
            Temple=TempleStep.Complete;f.Player.GateOpen=true;
            Coins+=TempleCoins;Potions+=TemplePotions;
            f.GrantExperience(TempleXp);Record(f);
            return true;
        }
        void RecordTemple(Encounter f)
        {
            if(TempleOpen && Temple==TempleStep.Challenge && LitStones==7 && f.Gatekeeper &&
                f.State==ActionState.Cleared && f.Alive==0)Temple=TempleStep.Unseal;
        }
    }
    public sealed partial class Encounter
    {
        public const int GatekeeperHp=1180;
        public const float BellTime=3.8f;
        public bool Gatekeeper {get;private set;}
        public float SoulBell {get;private set;}
        public V Refuge {get;private set;}
        public int Bells,TempleStrikes;
        public bool SafeFromBell {get{return LanternLit && (Player.Position-Refuge).Length<=Ruins.RefugeRadius;}}
        public bool StaffSweep {get;private set;}
        public float StaffRadius {get{return StaffSweep?3.75f:2.04f;}}
        public float StaffTime {get{return StaffSweep?1.22f:.94f;}}
        public static Encounter TempleFight(FerryQuests q,int hp,bool battle)
        {
            if(!q.TempleOpen || q.Temple==TempleStep.Offer || battle && (q.Temple!=TempleStep.Challenge || q.LitStones!=7))
                throw new InvalidOperationException("Temple is sealed");
            var f=ValeFight(q.TotalXp,battle?Ruins.Court+new V(0,0,4.7f):Ruins.Exit-new V(0,0,3),hp,false);
            f.Player.Temple=true;
            f.Player.Beyond=q.NightOpen && q.Night==QuestStage.Complete && q.InBeyond;
            f.Player.BoundCourt=f.Gatekeeper=battle;
            f.Player.TempleCleared=q.Temple>=TempleStep.Unseal;
            f.Player.GateOpen=q.Temple==TempleStep.Complete;
            f.Player.Zoom=battle?7.55f:6.35f;
            f.Player.Pitch=battle?.49f:.39f;
            f.Mobs=new Drowned[battle?1:0];f.Alive=0;
            if(battle)
            {
                f.Wake(0,Ruins.Court-new V(0,0,2.75f),GatekeeperHp);
                f.Mobs[0].Temperament=Temper.Chase;
                f.Pursuers=1;
            }
            if(q.FareOpen && q.Fare==QuestStage.Accepted)f.WakeWanderers(q.FareSlain);
            if(f.Player.Beyond && q.Names==NameStep.Shade)f.WakeOblivion();
            f.LightLantern(true);
            return f;
        }
        void TickTemple(float dt)
        {
            if(Sentencer){TickSentencer(dt);return;}
            if(Jailers){Pursuers=0;TickGuards(dt);return;}
            if(Oblivion){TickOblivion(dt);return;}
            if(FareHunt){Pursuers=0;TickGuards(dt);return;}
            if(!Gatekeeper)return;
            var m=Mobs[0];
            m.Flash=Cool(m.Flash,dt);m.Splash=Cool(m.Splash,dt);
            if(SoulBell>0)
            {
                SoulBell=Cool(SoulBell,dt);
                if(SoulBell==0)
                {
                    if(!SafeFromBell)ReceiveStrike(82);
                    m.Ready=.73f;
                }
                return;
            }
            if(m.Warning>0)
            {
                m.Warning=Cool(m.Warning,dt);
                if(m.Warning==0)
                {
                    TempleStrikes++;
                    if((Player.Position-m.Strike).Length<StaffRadius)ReceiveStrike(StaffSweep?62:47);
                    m.Ready=m.Hp<GatekeeperHp*.4f?.47f:.69f;m.Splash=.34f;
                }
                return;
            }
            if(Bells<2 && m.Hp<=GatekeeperHp*(Bells==0?.7f:.34f))
            {
                // Pick a visible spot in the arena, always within one run of the player.
                V right=new V(1,0,0).Turn(Player.Yaw);
                V offset=Player.Position-Ruins.Court;
                Refuge=Ruins.Court+right*(V.Dot(offset,right)>0?-3.15f:3.15f);
                LightLantern(false);SoulBell=BellTime;Bells++;
                return;
            }
            m.Ready=Cool(m.Ready,dt);
            if(m.Ready>0)return;
            V delta=Player.Position-m.Position;
            StaffSweep=TempleStrikes%2==1;
            if(StaffSweep && delta.Length>2.5f){m.Position+=delta.Unit*(dt*4.48f);return;}
            m.Strike=StaffSweep?m.Position:Player.Position;
            m.Warning=StaffTime;
        }
    }
}
