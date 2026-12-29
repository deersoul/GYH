using System;
namespace GYH
{
    public enum WolhaStep { Offer, Scribe, Memories, Hunt, Book, Duel, Read, Complete }
    public static class Wolha
    {
        public static readonly V Pass=new V(-27,0,-163), Exit=new V(0,0,-424), Tree=new V(0,0,-482),
            Register=new V(0,0,-479.9f), Court=new V(0,0,-474);
        public static readonly V[] RoadSouls={new V(-1.7f,0,-434),new V(1.86f,0,-445)};
        public static readonly V[] Clues={new V(6.2f,0,-456),new V(-6.4f,0,-462),new V(6.4f,0,-466)};
        public static readonly string[] Places={"빨랫줄","그네","우물"};
        public static readonly V[] Haunts={new V(4,0,-455),new V(-4,0,-458),new V(4,0,-463),
            new V(-4,0,-466),new V(4,0,-472),new V(-4,0,-474)};
        public static float Edge(float z){return z> -452?3.4f:z> -469?7.86f:10.2f;}
        public static V Walk(V p,bool duel)
        {
            if(duel)
            {
                V d=p-Court;
                return d.Length>6.9f?Court+d.Unit*6.9f:p;
            }
            p.z=Movement.Clamp(p.z,-481,-423);
            p.x=Movement.Clamp(p.x,-Edge(p.z),Edge(p.z));
            V well=p-Clues[2];
            if(well.Length<1.14f)p=Clues[2]+(well.Length<.01f?new V(-1,0,0):well.Unit)*1.14f;
            return p;
        }
    }
    public sealed partial class FerryQuests
    {
        public const string WolhaTitle="일흔 번째 이름";
        public const int WolhaXp=2200,WolhaPots=8,WolhaCoins=5;
        public WolhaStep Moon;
        public int MoonMemories,LostNames;
        public bool InWolha;
        public bool WolhaOpen {get{return AnswerOpen && Answer==AnswerStep.Complete;}}
        public bool HasJadeRing {get{return WolhaOpen && Moon==WolhaStep.Complete;}}
        public QuestStage MoonStage {get{return Moon==WolhaStep.Offer?QuestStage.Available:HasJadeRing?QuestStage.Complete:
            Moon==WolhaStep.Read?QuestStage.Ready:QuestStage.Accepted;}}
        public V MoonTarget(Encounter f)
        {
            if(Moon==WolhaStep.Offer)return Yucheon.Father;
            if(Moon==WolhaStep.Scribe)return Scribe;
            if(!f.Player.WolhaVillage)return Wolha.Pass;
            if(Moon==WolhaStep.Memories)return Wolha.Clues[Hollow.Nearest(Wolha.Clues,f.Player.Position,MoonMemories)];
            if(Moon==WolhaStep.Hunt)
            {
                int id=Hollow.Nearest(Wolha.Haunts,f.Player.Position,LostNames);
                if(id>=0)return f.Mobs[id].Position;
            }
            return HasJadeRing?Wolha.Exit:Wolha.Register;
        }
        public bool MoonNear(Encounter f)
        {
            if(f.Player.Garden || !WolhaOpen || !InVale || !f.Player.Vale || f.Finished || f.Pursuers>0 || f.Player.Temple || f.Trial || f.InkJudge)return false;
            if(f.Player.WolhaVillage)
            {
                if(!InWolha)return false;
                if((f.Player.Position-Wolha.Exit).Length<1.87f)return true;
                if(Moon!=WolhaStep.Memories && Moon!=WolhaStep.Book && Moon!=WolhaStep.Read)return false;
            }
            else if(f.Player.Road!= (Moon<=WolhaStep.Scribe) || OnRoad!=f.Player.Road || InWolha)return false;
            return (f.Player.Position-MoonTarget(f)).Length<=2.28f;
        }
        public bool AdvanceMoon(Encounter f,WolhaStep expected)
        {
            if(expected!=Moon || !MoonNear(f) || (f.Player.Position-MoonTarget(f)).Length>2.28f)return false;
            switch(Moon)
            {
                case WolhaStep.Offer: Moon=WolhaStep.Scribe;break;
                case WolhaStep.Scribe: Moon=WolhaStep.Memories;break;
                case WolhaStep.Memories:
                    if(!InWolha || !f.Reveals(MoonTarget(f)))return false;
                    MoonMemories|=1<<Hollow.Nearest(Wolha.Clues,f.Player.Position,MoonMemories);
                    if(MoonMemories==7)Moon=WolhaStep.Hunt;
                    break;
                case WolhaStep.Book:
                    if(!InWolha || !f.Reveals(Wolha.Register) || LostNames!=63)return false;
                    Moon=WolhaStep.Duel;break;
                case WolhaStep.Read:
                    if(!InWolha || !f.Reveals(Wolha.Register))return false;
                    Moon=WolhaStep.Complete;
                    f.GrantExperience(WolhaXp);Coins+=WolhaCoins;Potions+=WolhaPots;break;
                default:return false;
            }
            Record(f);return true;
        }
        void RecordMoon(Encounter f)
        {
            if(!InWolha || !WolhaOpen)return;
            if(Moon==WolhaStep.Hunt && f.Mobs.Length==6)
            {
                for(int i=0;i<6;i++)if(f.Mobs[i].Hp==0)LostNames|=1<<i;
                if(LostNames==63)Moon=WolhaStep.Book;
            }
            if(Moon==WolhaStep.Duel && f.InkJudge && f.Mobs[0].Hp==0)Moon=WolhaStep.Read;
        }
    }
    public sealed partial class Encounter
    {
        public const int InkHp=2080,FacelessHp=348;
        public const float InkRadius=2.48f;
        public bool InkJudge {get;private set;}
        public float InkLeft,Blackout;
        public V InkCenter;
        float inkTick;
        public const float RegisterCut=3.75f,BrushIntro=3.15f;
        public bool TornRegister {get;private set;}
        public bool ReturnStroke {get;private set;}
        public V NameSlip {get;private set;}
        public bool NameVisible {get{return InkJudge && StolenSkill!=0 && LanternLit && BossFilm<=0;}}
        public int NamesSaved {get;private set;}
        void BlotName(int skill)
        {
            StolenSkill=skill;MemoryTime=7;
            // Put the scrap inside the arena, a short step across the line of fire.
            V d=Player.Position-Wolha.Court;
            V side=d.Length<.2f?new V(1,0,0):new V(-d.z,0,d.x).Unit;
            NameSlip=Wolha.Walk(Wolha.Court+d*.71f+side*(skill==1?2.33f:-2.33f),true);
        }
        void CrossInkThreshold(Drowned m)
        {
            if(!TornRegister && m.Hp<=InkHp/2)
            {
                m.Hp=InkHp/2;
                TornRegister=true;BossFilm=RegisterCut;
                m.Position=Wolha.Court-new V(0,0,1.6f);
                m.Warning=m.Splash=m.Flash=InkLeft=Blackout=Mirage=0;
                m.Ready=.93f;Chains=false;
                LightLantern(false);BlotName(1);
            }
            if(m.Hp==0)
            {
                StolenSkill=0;MemoryTime=InkLeft=Mirage=Blackout=0;
                ReturnStroke=false;
            }
        }
        void RecoverName(float dt)
        {
            MemoryTime=Cool(MemoryTime,dt);
            if(NameVisible && (Player.Position-NameSlip).Length<1.31f)
            {
                if(StolenSkill==1)lotusLeft=0;else brandLeft=0;
                NamesSaved++;MemoryTime=0;
            }
            if(MemoryTime==0)StolenSkill=0;
        }
        void SweepBrush(Drowned m)
        {
            V axis=ChainAxis;
            // Sweep across the first stroke through the original aim point.
            V side=new V(-axis.z,0,axis.x);
            ChainOrigin=m.Strike-side*6.3f;ChainAxis=side;
            ReturnStroke=true;m.Warning=.97f;
        }
        public static Encounter MoonFight(FerryQuests q,int hp)
        {
            if(!q.WolhaOpen || q.Moon<WolhaStep.Memories || !q.InWolha)throw new InvalidOperationException("Wolha is sealed");
            bool boss=q.Moon==WolhaStep.Duel;
            V spawn=boss?Wolha.Court+new V(0,0,4):q.Moon==WolhaStep.Read?Wolha.Register+new V(0,0,2):Wolha.Exit-new V(0,0,3.4f);
            var f=ValeFight(q.TotalXp,spawn,hp,false);
            f.Player.WolhaVillage=true;f.InkJudge=f.Player.BoundCourt=boss;
            f.Player.Pitch=boss?.48f:.26f;f.Player.Zoom=boss?7.12f:5.88f;
            f.Mobs=new Drowned[boss?1:q.Moon==WolhaStep.Hunt?6:q.Moon==WolhaStep.Memories || q.HasJadeRing?2:0];
            f.Alive=f.Pursuers=0;
            if(boss)
            {
                f.BossFilm=BrushIntro;
                f.Wake(0,Wolha.Court-new V(0,0,2),InkHp);
                f.Mobs[0].Temperament=Temper.Chase;f.Pursuers=1;
            }
            else for(int i=0;i<f.Mobs.Length;i++)
            {
                if(f.Mobs.Length==2)f.Wake(i,Wolha.RoadSouls[i],FacelessHp);
                else if((q.LostNames&(1<<i))==0)f.Wake(i,Wolha.Haunts[i],FacelessHp);
                else f.Mobs[i]=new Drowned(0,0,0){Hp=0,DeathAge=10};
            }
            f.LightLantern(boss || q.Moon==WolhaStep.Read);
            return f;
        }
        void TickMoon(float dt)
        {
            if(!InkJudge && !DreamLord){Pursuers=0;TickGuards(dt);return;}
            Drowned m=Mobs[0];
            if(m.Hp==0)return;
            m.Flash=Cool(m.Flash,dt);m.Splash=Cool(m.Splash,dt);
            if(InkJudge && StolenSkill!=0)RecoverName(dt);
            if(SleepEcho>0){TickSleepEcho(dt);if(Finished)return;}
            Slow=Cool(Slow,dt);
            Blackout=Cool(Blackout,dt);InkLeft=Cool(InkLeft,dt);inkTick=Cool(inkTick,dt);
            if(InkLeft>0 && inkTick<=0 && (Player.Position-InkCenter).Length<InkRadius)
            {
                inkTick=DreamFury?.53f:.79f;
                if(DreamLord && !Player.Evading)Slow=1.9f;
                ReceiveStrike(DreamLord?19:16);
                if(Finished)return;
            }
            if(Mirage>0)
            {
                if(LanternLit){Mirage=0;m.Ready=DreamFury?.54f:.94f;return;}
                Mirage=Cool(Mirage,dt);
                if(Mirage==0){ReceiveStrike(DreamLord?68:58);Mirage=4.2f;}
                return;
            }
            if(m.Warning>0)
            {
                m.Warning=Cool(m.Warning,dt);
                if(m.Warning>0)return;
                if(Chains)
                {
                    int dodges=PerfectDodges;
                    bool hit=InChains(Player.Position);
                    if(hit)ReceiveStrike(DreamLord?76:ReturnStroke?49:63);
                    if(Finished)return;
                    if(Nightmare && PerfectDodges==dodges)
                    {
                        SleepMark=Player.Position;SleepEcho=EchoDelay;
                    }
                    if(TornRegister && !ReturnStroke && PerfectDodges==dodges)
                    {
                        SweepBrush(m);return;
                    }
                    if(ReturnStroke && hit && !Player.Evading && StolenSkill==0)BlotName(2);
                    ReturnStroke=false;
                }
                else
                {
                    InkCenter=m.Strike;InkLeft=DreamLord?6:4.8f;inkTick=.76f;
                    if((Player.Position-InkCenter).Length<=InkRadius)ReceiveStrike(DreamLord?56:44);
                }
                m.Splash=.35f;Waves++;m.Ready=DreamLord?(DreamFury?.54f:.89f):m.Hp>InkHp/2?1.13f:.76f;
                return;
            }
            if(Calls<2 && m.Hp<=(DreamLord?LordHp:InkHp)*(Calls==0?.7f:DreamLord?.30f:.32f))
            {
                Calls++;Mirage=4.2f;Blackout=3.4f;LightLantern(false);
                SleepEcho=0;
                if(TornRegister)BlotName(2);
                m.Position=(DreamLord?DreamGarden.Court:Wolha.Court)+new V(Calls==1?-3.7f:3.7f,0,-1);
                return;
            }
            V d=Player.Position-m.Position;
            m.Ready=Cool(m.Ready,dt);
            if(m.Ready>0)
            {
                if(d.Length>2.56f && m.Splash==0)m.Position+=d.Unit*(dt*(DreamFury?4.37f:2.84f));
                return;
            }
            Chains=Waves%2==1;
            ChainOrigin=m.Position;ChainAxis=d.Length<.01f?new V(0,0,1):d.Unit;
            m.Strike=Player.Position;m.Warning=WindupTime;
        }
    }
}
