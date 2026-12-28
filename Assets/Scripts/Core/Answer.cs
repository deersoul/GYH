namespace GYH
{
    public enum AnswerStep { Offer, Submit, Chains, Writ, Mirror, Father, Ledger, Complete }

    public sealed partial class FerryQuests
    {
        public const string AnswerTitle="열두 해 만의 대답";
        public const int AnswerXp=2000,AnswerCoins=5,AnswerPots=7,ErasedNames=69;
        public static readonly V AnswerPier=new V(0,0,-7.8f);
        public static readonly V[] Shackles={new V(0,0,-408),new V(5.1f,0,-416),new V(-5.1f,0,-416)};
        public static readonly V MirrorStep=new V(0,0,-420.7f);
        public static readonly V Scribe=Yucheon.Father+new V(-2.47f,0,1.43f);
        public AnswerStep Answer;
        public int BrokenChains,FreedGuards;
        public bool AnswerOpen {get{return HasTestimony;}}
        public bool FatherFree {get{return AnswerOpen && Answer>=AnswerStep.Ledger;}}
        public bool HasFatherKnot {get{return FatherFree;}}
        public QuestStage AnswerStage {get{return Answer==AnswerStep.Offer?QuestStage.Available:
            Answer==AnswerStep.Complete?QuestStage.Complete:Answer==AnswerStep.Ledger?QuestStage.Ready:QuestStage.Accepted;}}
        public bool CanBoardAtInn(Encounter f)
        {
            return AnswerOpen && Answer!=AnswerStep.Complete && !InVale && !Across && f.Training &&
                !f.Finished && !f.Player.Vale && !f.Player.Willow && (f.Player.Position-AnswerPier).Length<2.04f;
        }
        public int NextChain(V p)
        {
            return Hollow.Nearest(Shackles,p,BrokenChains);
        }
        public V AnswerTarget(Encounter f)
        {
            if(f.Player.Road)return Answer==AnswerStep.Ledger?Scribe:Yucheon.Father;
            if(!f.Player.TribunalHall)return Answer==AnswerStep.Offer?StillTown.Seoyul:Tribunal.Gate;
            if(Answer==AnswerStep.Chains)
            {
                int id=BrokenChains==FreedGuards?NextChain(f.Player.Position):-1;
                if(id>=0)return Shackles[id];
                if(f.Jailers)
                    for(int i=0;i<f.Mobs.Length;i++)if(f.Mobs[i].Hp>0)return f.Mobs[i].Position;
            }
            return Answer==AnswerStep.Submit || Answer==AnswerStep.Writ?Tribunal.Desk:MirrorStep;
        }
        public bool AtAnswer(Encounter f)
        {
            if(!AnswerOpen || f.Finished || f.Pursuers>0 || f.Sentencer || !InVale || !f.Player.Vale)return false;
            if(f.Player.Road)
                return OnRoad && !InBeyond && Answer>=AnswerStep.Father && (f.Player.Position-AnswerTarget(f)).Length<=2.32f;
            if(!InBeyond || !f.Player.Beyond || f.Player.TribunalHall!=InTribunal)return false;
            if(InTribunal)
            {
                if(Answer==AnswerStep.Offer || Answer==AnswerStep.Complete)return false;
                if(Answer==AnswerStep.Chains && (BrokenChains!=FreedGuards || NextChain(f.Player.Position)<0))return false;
            }
            else if(Answer!=AnswerStep.Offer)return false;
            return (f.Player.Position-AnswerTarget(f)).Length<=2.34f;
        }
        public bool AdvanceAnswer(Encounter f,AnswerStep expected)
        {
            if(expected!=Answer || !AtAnswer(f))return false;
            switch(expected)
            {
                case AnswerStep.Offer:Answer=AnswerStep.Submit;break;
                case AnswerStep.Submit:Answer=AnswerStep.Chains;break;
                case AnswerStep.Chains:
                    int i=NextChain(f.Player.Position);
                    if(i<0 || !f.Reveals(Shackles[i]))return false;
                    BrokenChains|=1<<i;break;
                case AnswerStep.Writ:
                    if(BrokenChains!=7 || FreedGuards!=7)return false;
                    Answer=AnswerStep.Mirror;break;
                case AnswerStep.Mirror:Answer=AnswerStep.Father;break;
                case AnswerStep.Father:Answer=AnswerStep.Ledger;break;
                case AnswerStep.Ledger:
                    Answer=AnswerStep.Complete;
                    f.GrantExperience(AnswerXp);Potions+=AnswerPots;Coins+=AnswerCoins;break;
                default:return false;
            }
            Record(f);return true;
        }
        void RecordAnswer(Encounter f)
        {
            if(!AnswerOpen || Answer!=AnswerStep.Chains || !f.ReleaseGuards)return;
            for(int i=0;i<f.Mobs.Length;i++)
                if(f.Mobs[i].Hp==0 && (f.SpawnedGuards&(1<<i))!=0)FreedGuards|=1<<i;
            if(BrokenChains==7 && FreedGuards==7)Answer=AnswerStep.Writ;
        }
    }

    public sealed partial class Encounter
    {
        // The order in which the seals are opened is up to the player.
        public int ShackleStage {get;private set;}
        public int ChainBeat {get;private set;}
        public float ChainStun {get;private set;}
        public bool ChainFan {get{return ReleaseGuards && ShackleStage==3 && ChainBeat==3;}}
        V chainSide;
        public V ChainMark(Drowned m,int side){return m.Strike+chainSide*(side*2.85f);}
        void EndChain()
        {
            ChainBeat=0;ChainStun=0;
        }
        void LockChain(Drowned m)
        {
            ChainBeat++;
            m.Strike=Player.Position;
            V axis=(m.Strike-m.Position).Unit;
            chainSide=axis.Length>.01f?new V(-axis.z,0,axis.x):new V(1,0,0);
            m.Warning=WindupTime;
        }
        void TickBoundGuard(Drowned m,float dt)
        {
            if(ChainStun>0){ChainStun=Cool(ChainStun,dt);return;}
            if(m.Warning>0)
            {
                m.Warning=Cool(m.Warning,dt);
                if(m.Warning>0)return;
                bool hit=(Player.Position-m.Strike).Length<StrikeRadius;
                if(ChainFan)
                    hit|=(Player.Position-ChainMark(m,1)).Length<StrikeRadius ||
                         (Player.Position-ChainMark(m,-1)).Length<StrikeRadius;
                int dodges=PerfectDodges;
                m.Splash=.23f;
                if(hit && Hurt<.055f)ReceiveStrike(ChainFan?53:ChainBeat==1?41:34);
                if(PerfectDodges>dodges)
                {
                    ChainStun=1.65f;
                    m.Ready=0;ChainBeat=0;
                }
                else m.Ready=ChainBeat<ShackleStage?.26f:1.24f;
                return;
            }
            m.Ready=Cool(m.Ready,dt);
            if(m.Splash>0)return;
            if(ChainBeat>=ShackleStage)ChainBeat=0;
            V d=Player.Position-m.Position;
            if(m.Ready==0 && (ChainBeat>0 || d.Length<4.8f))LockChain(m);
            else if(ChainBeat==0 && d.Length>1.5f)m.Position+=d.Unit*(3.4f*dt);
        }
        public bool ReleaseGuards {get;private set;}
        public int SpawnedGuards {get;private set;}
        public V GuardOrigin(int i){return ReleaseGuards?FerryQuests.Shackles[i]:Tribunal.Watch[i];}
        public int GuardHealth {get{return ReleaseGuards?240+135*ShackleStage:JailerHp;}}
        void WakeBoundGuards(FerryQuests q)
        {
            Jailers=ReleaseGuards=true;
            ShackleStage=System.Math.Min(3,1+Hollow.Count(q.FreedGuards));
            SpawnedGuards=q.BrokenChains & ~q.FreedGuards;
            Mobs=new Drowned[FerryQuests.Shackles.Length];
            for(int i=0;i<Mobs.Length;i++)
            {
                if((SpawnedGuards&(1<<i))!=0)Wake(i,GuardOrigin(i),GuardHealth);
                else Mobs[i]=new Drowned(0,0,0){Hp=0,DeathAge=9};
            }
        }
    }
}
