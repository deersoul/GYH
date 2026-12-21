using System;

namespace GYH
{
    public enum VerdictStep { Offer, Archive, Jailers, Challenge, Scroll, Complete }
    public static class Tribunal
    {
        public static readonly V Gate=new V(0,0,-369.4f),Exit=new V(0,0,-396),
            Seal=new V(0,0,-402),Arena=new V(0,0,-415),Desk=new V(0,0,-421.7f);
        public static readonly V[] Watch={
            new V(-2.6f,0,-406),new V(2.6f,0,-407),new V(-4,0,-412),
            new V(4,0,-413),new V(0,0,-417)};
        public static V Walk(V p,bool shut,bool duel)
        {
            p.z=Movement.Clamp(p.z,duel?-420.6f:-421,duel?-406:-395.6f);
            if(shut)p.z=Math.Max(p.z,-401.2f);
            float side=p.z> -403?2.88f:8.2f;
            p.x=Movement.Clamp(p.x,-side,side);
            return p;
        }
    }

    public sealed partial class FerryQuests
    {
        public const string VerdictTitle="끝나지 않은 형벌";
        public const int VerdictXp=1650,VerdictPotions=5,VerdictCoins=3;
        public VerdictStep Verdict;
        public int JailersSlain;
        public bool InTribunal;
        public bool VerdictOpen {get{return ForgottenOpen && Forgotten==ForgottenStep.Complete;}}
        public QuestStage VerdictStage {get{return Verdict==VerdictStep.Offer?QuestStage.Available:
            Verdict==VerdictStep.Complete?QuestStage.Complete:Verdict==VerdictStep.Scroll?QuestStage.Ready:QuestStage.Accepted;}}
        public V VerdictTarget(Encounter f)
        {
            if(Verdict==VerdictStep.Offer)return StillTown.Seoyul;
            if(!f.Player.TribunalHall)return Tribunal.Gate;
            if(Verdict==VerdictStep.Archive)return Tribunal.Seal;
            if(Verdict==VerdictStep.Jailers)
            {
                int id=Hollow.Nearest(Tribunal.Watch,f.Player.Position,JailersSlain);
                if(id>=0)return f.Mobs[id].Position;
            }
            return Verdict==VerdictStep.Challenge?Tribunal.Arena:Tribunal.Desk;
        }
        public bool AtTribunalExit(Encounter f)
        {
            return f.Player.TribunalHall && !f.Sentencer && f.Pursuers==0 && !f.Finished &&
                (f.Player.Position-Tribunal.Exit).Length<1.69f;
        }
        public bool NearVerdict(Encounter f)
        {
            if(!VerdictOpen || !InBeyond || !f.Player.Beyond || f.Finished || f.Pursuers>0 || f.Sentencer)return false;
            if(AtTribunalExit(f))return true;
            if(f.Player.TribunalHall && (Verdict==VerdictStep.Jailers || Verdict==VerdictStep.Complete))return false;
            return (VerdictTarget(f)-f.Player.Position).Length<2.42f;
        }
        public bool AdvanceVerdict(Encounter f,VerdictStep expected)
        {
            if(expected!=Verdict || !NearVerdict(f) || AtTribunalExit(f))return false;
            bool hall=f.Player.TribunalHall;
            if(expected==VerdictStep.Offer && !hall)Verdict=VerdictStep.Archive;
            else if(expected==VerdictStep.Archive && hall && f.Reveals(Tribunal.Seal))Verdict=VerdictStep.Jailers;
            else if(expected==VerdictStep.Scroll && hall && f.Reveals(Tribunal.Desk))
            {
                Verdict=VerdictStep.Complete;
                f.GrantExperience(VerdictXp);Potions+=VerdictPotions;Coins+=VerdictCoins;
            }
            else return false;
            Record(f);return true;
        }
        void RecordVerdict(Encounter f)
        {
            if(!VerdictOpen || !f.Player.TribunalHall)return;
            if(Verdict==VerdictStep.Jailers && f.Jailers)
            {
                for(int i=0;i<f.Mobs.Length;i++)if(f.Mobs[i].Hp==0)JailersSlain|=1<<i;
                if(JailersSlain==31)Verdict=VerdictStep.Challenge;
            }
            if(Verdict==VerdictStep.Challenge && f.Sentencer && f.Mobs[0].Hp==0)Verdict=VerdictStep.Scroll;
        }
    }

    public sealed partial class Encounter
    {
        public const int JailerHp=218,SentencerHp=1660;
        public bool Jailers {get;private set;}
        public bool Sentencer {get;private set;}
        public bool Wrath {get{return Sentencer && Mobs[0].Hp<=SentencerHp/2;}}
        public static Encounter TribunalFight(FerryQuests q,int hp,bool duel)
        {
            if(!q.VerdictOpen || !q.InBeyond || q.Verdict==VerdictStep.Offer ||
                duel && (q.Verdict!=VerdictStep.Challenge || q.JailersSlain!=31))
                throw new InvalidOperationException("Tribunal is sealed");
            var f=TempleFight(q,hp,false);
            f.Player.TribunalHall=true;
            f.Player.Facing=f.Player.Yaw=(float)Math.PI;
            f.Player.ArchiveShut=q.Verdict==VerdictStep.Archive;
            f.Player.BoundCourt=f.Sentencer=duel;
            f.Player.Zoom=duel?7.1f:6.2f;
            f.Player.Pitch=duel?.53f:f.Player.ArchiveShut?.24f:.39f;
            f.Player.Position=duel?Tribunal.Arena+new V(0,0,5.2f):
                q.Verdict==VerdictStep.Scroll?Tribunal.Desk+new V(0,0,3):
                q.Verdict==VerdictStep.Challenge?Tribunal.Arena+new V(0,0,3.8f):new V(0,0,-398.2f);
            f.LightLantern(!f.Player.ArchiveShut);
            if(duel)
            {
                f.Mobs=new Drowned[1];
                f.Wake(0,Tribunal.Arena-new V(0,0,1.8f),SentencerHp);
                f.Mobs[0].Temperament=Temper.Chase;
                f.Pursuers=1;
            }
            else if(q.AnswerOpen && q.Answer==AnswerStep.Chains)f.WakeBoundGuards(q);
            else if(q.Verdict==VerdictStep.Jailers)
            {
                f.Jailers=true;
                f.Mobs=new Drowned[Tribunal.Watch.Length];
                for(int i=0;i<f.Mobs.Length;i++)
                {
                    if((q.JailersSlain&(1<<i))==0)f.Wake(i,Tribunal.Watch[i],JailerHp);
                    else f.Mobs[i]=new Drowned(0,0,0){Hp=0,DeathAge=9};
                }
            }
            return f;
        }
        void TickSentencer(float dt)
        {
            Drowned m=Mobs[0];
            if(m.Hp==0)return;
            m.Flash=Cool(m.Flash,dt);m.Splash=Cool(m.Splash,dt);
            if(m.Warning>0)
            {
                m.Warning=Cool(m.Warning,dt);
                if(m.Warning>0)return;
                m.Splash=.39f;m.Ready=Wrath?.83f:1.24f;
                if(Chains?InChains(Player.Position):(Player.Position-m.Strike).Length<=StrikeRadius)
                    ReceiveStrike(Chains?56:49);
                Waves++;
                return;
            }
            m.Ready=Cool(m.Ready,dt);
            V d=Player.Position-m.Position;
            if(m.Ready>0)
            {
                if(m.Splash<=0 && d.Length>2.2f)m.Position+=d.Unit*(dt*3.24f);
                return;
            }
            Chains=Waves%2==0;
            ChainOrigin=m.Position;
            ChainAxis=d.Length<.02f?new V(0,0,1):d.Unit;
            m.Strike=Player.Position;
            m.Warning=WindupTime;
        }
    }
}
