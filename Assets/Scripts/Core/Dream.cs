using System;
namespace GYH
{
    public enum DreamStep { Offer, Shoes, Comb, Pillow, Hunt, Call, Duel, Mother, Complete }
    public static class DreamGarden
    {
        public static readonly V Scribe=new V(2.4f,0,-479.8f), Path=new V(5.6f,0,-480.6f),
            Exit=new V(0,0,-510), Plum=new V(0,0,-562), Court=new V(0,0,-555);
        public static readonly V[] Memories={new V(2.25f,0,-546.3f),new V(-6.65f,0,-552),new V(5.82f,0,-558.8f)};
        public static readonly string[] Objects={"꽃신","나무 빗","수놓은 베개"};
        public static readonly V[] Haunts={new V(-2.4f,0,-545),new V(3,0,-547),new V(-5.4f,0,-551),
            new V(4.8f,0,-553),new V(-3.7f,0,-558),new V(2.4f,0,-560)};
        public static float Edge(float z){return z> -540?3.6f:z> -543?2.13f:8.4f;}
        public static V Walk(V p,bool duel)
        {
            if(duel)
            {
                V d=p-Court;
                return d.Length>6.83f?Court+d.Unit*6.83f:p;
            }
            p.z=Movement.Clamp(p.z,-562,-509);
            p.x=Movement.Clamp(p.x,-Edge(p.z),Edge(p.z));
            return p;
        }
    }

    public sealed partial class FerryQuests
    {
        public const string DreamTitle="어머니의 자장가";
        public const int DreamXp=2500,DreamPots=10,DreamCoins=5;
        public DreamStep Dream;
        public int Nightmares;
        public bool InGarden;
        public bool SilverPin {get{return HasJadeRing && Dream==DreamStep.Complete;}}
        public QuestStage DreamStage {get{return Dream==DreamStep.Offer?QuestStage.Available:SilverPin?QuestStage.Complete:
            Dream==DreamStep.Mother?QuestStage.Ready:QuestStage.Accepted;}}
        public V DreamTarget(Encounter f)
        {
            if(!f.Player.Garden)return Dream==DreamStep.Offer?DreamGarden.Scribe:DreamGarden.Path;
            if(Dream>=DreamStep.Shoes && Dream<=DreamStep.Pillow)return DreamGarden.Memories[(int)Dream-1];
            if(Dream==DreamStep.Hunt)
            {
                int id=Hollow.Nearest(DreamGarden.Haunts,f.Player.Position,Nightmares);
                if(id>=0)return f.Mobs[id].Position;
            }
            return DreamGarden.Plum;
        }
        public bool DreamNear(Encounter f)
        {
            if(!HasJadeRing || !InVale || !f.Player.Vale || f.Finished || f.Pursuers>0 || f.DreamLord)return false;
            if(f.Player.Garden && InGarden)
            {
                if((f.Player.Position-DreamGarden.Exit).Length<1.9f)return true;
                if(Dream==DreamStep.Hunt || Dream==DreamStep.Offer)return false;
            }
            else if(!InWolha || !f.Player.WolhaVillage || InGarden)return false;
            return (f.Player.Position-DreamTarget(f)).Length<2.36f;
        }
        public bool AdvanceDream(Encounter f,DreamStep expected)
        {
            if(Dream!=expected || !DreamNear(f) || (f.Player.Position-DreamTarget(f)).Length>=2.36f)return false;
            if(Dream==DreamStep.Offer)Dream=DreamStep.Shoes;
            else
            {
                if(!InGarden || !f.Player.Garden || !f.Reveals(DreamTarget(f)))return false;
                if(Dream>=DreamStep.Shoes && Dream<=DreamStep.Pillow)Dream++;
                else if(Dream==DreamStep.Call && Nightmares==63)Dream=DreamStep.Duel;
                else if(Dream==DreamStep.Mother)
                {
                    Dream=DreamStep.Complete;
                    f.GrantExperience(DreamXp);Coins+=DreamCoins;Potions+=DreamPots;
                }
                else return false;
            }
            Record(f);return true;
        }
        void RecordDream(Encounter f)
        {
            if(!InGarden || !HasJadeRing)return;
            if(Dream==DreamStep.Hunt && f.Mobs.Length==6)
            {
                for(int i=0;i<6;i++)if(f.Mobs[i].Hp==0)Nightmares|=1<<i;
                if(Nightmares==63)Dream=DreamStep.Call;
            }
            if(Dream==DreamStep.Duel && f.DreamLord && f.Mobs[0].Hp==0)Dream=DreamStep.Mother;
        }
    }
    public sealed partial class Encounter
    {
        public const int LordHp=2590,DreamHp=385;
        public bool DreamLord {get;private set;}
        public const float DreamIntro=3.23f, NightmareCut=4.12f, EchoDelay=1.48f;
        public bool Nightmare {get;private set;}
        public float SleepEcho {get;private set;}
        public V SleepMark {get;private set;}
        public float SleepRadius {get{return LanternLit?1.74f:2.68f;}}
        void BreakDream(Drowned m)
        {
            if(!Nightmare && m.Hp<=LordHp/2)
            {
                m.Hp=LordHp/2;
                Nightmare=true;BossFilm=NightmareCut;
                m.Position=DreamGarden.Court-new V(0,0,1.83f);
                m.Warning=m.Splash=m.Flash=Slow=InkLeft=Mirage=Blackout=0;
                m.Ready=.85f;
                // First stroke after the cut always casts a shadow.
                Chains=false;Waves|=1;
                LightLantern(false);
            }
            if(m.Hp==0)SleepEcho=Slow=InkLeft=Mirage=Blackout=0;
        }
        void TickSleepEcho(float dt)
        {
            SleepEcho=Cool(SleepEcho,dt);
            if(SleepEcho>0 || (Player.Position-SleepMark).Length>SleepRadius)return;
            if(!Player.Evading)Slow=1.37f;
            ReceiveStrike(47);
        }
        public bool DreamFury {get{return DreamLord && Mobs[0].Hp<=LordHp*3/10;}}
        public static Encounter GardenFight(FerryQuests q,int hp)
        {
            if(!q.HasJadeRing || !q.InGarden || q.Dream==DreamStep.Offer)throw new InvalidOperationException("Dream is sealed");
            bool boss=q.Dream==DreamStep.Duel;
            V spawn=boss?DreamGarden.Court+new V(0,0,4):q.Dream==DreamStep.Shoes?DreamGarden.Exit-new V(0,0,3):
                q.Dream>=DreamStep.Mother?DreamGarden.Plum+new V(0,0,2):new V(0,0,-543.82f);
            var f=ValeFight(q.TotalXp,spawn,hp,false);
            f.Player.Garden=true;f.DreamLord=f.Player.BoundCourt=boss;
            f.Player.Pitch=boss?.48f:.29f;f.Player.Zoom=boss?7.12f:5.46f;
            f.Mobs=new Drowned[boss?1:q.Dream==DreamStep.Hunt?6:0];
            f.Alive=f.Pursuers=0;
            if(boss)
            {
                f.BossFilm=DreamIntro;
                f.Wake(0,DreamGarden.Court-new V(0,0,2),LordHp);
                f.Mobs[0].Temperament=Temper.Chase;f.Pursuers=1;
            }
            else for(int i=0;i<f.Mobs.Length;i++)
            {
                if((q.Nightmares&(1<<i))==0)f.Wake(i,DreamGarden.Haunts[i],DreamHp);
                else f.Mobs[i]=new Drowned(0,0,0){Hp=0,DeathAge=10};
            }
            if(q.SilverPin && !q.HasSeolhwa)
                f.Player.Position=q.Snow==SnowStep.Offer?q.SnowTarget+new V(.34f,0,1.95f):
                    q.SnowTarget-new V(0,0,q.Befriending?7:3);
            f.LightLantern(q.Dream!=DreamStep.Shoes && !q.SilverPin);
            return f;
        }
    }
}
