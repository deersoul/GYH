using System;

namespace GYH
{
    public enum MissingStep { Offer, Witness, Shoe, Trail, Hunt, Rescue, Sister, Report, Complete }

    public static class Hollow
    {
        public static readonly V Brother=new V(-5.4f,0,-155),Witness=new V(-1,0,-151),
            Shoe=new V(5,0,-151),Sister=new V(-27,0,-168),House=new V(-22,0,-179);
        public static readonly V[] Trail={Shoe,new V(.3f,0,-148.7f),new V(-6,0,-150),
            new V(-12,0,-152),new V(-18,0,-151),new V(-22,0,-156),new V(-20,0,-162),
            new V(-22,0,-168),new V(-22,0,-173)};
        public static readonly V[] Guards={new V(-21,0,-158),new V(-19,0,-161),
            new V(-24,0,-166),new V(-21,0,-169),new V(-19,0,-173)};
        public static readonly V[] Captives={new V(-25,0,-175),new V(-22,0,-175.8f),new V(-19,0,-175)};
        public static readonly string[] Names={"덕구","말순","분이","칠복","정임","순이"};
        public const int First=4;
        public static float RoofPitch(V position,V behind)
        {
            float pitch=0;
            foreach(V center in Roofs)
            {
                V diff=center-position;
                float t=Movement.Clamp(V.Dot(diff,behind)/V.Dot(behind,behind),0,1);
                V d=diff-behind*t;
                float edge=Math.Max(Math.Abs(d.x)-3.42f,Math.Abs(d.z)-1.89f);
                pitch=Math.Max(pitch,Movement.Clamp(1-edge/1.34f,0,1)*1.12f);
            }
            return pitch;
        }
        static readonly V[] Roofs={new V(-8,0,-159.6f),new V(10,0,-160.6f),new V(5,0,-154.6f),House};
        public static int Strength(int i){return i<First?MistVale.Health[i]:i==First+4?198:148;}
        public static V Home(int i){return i<First?MistVale.Haunts[i]:Guards[i-First];}
        public static int Count(int mask)
        {
            int n=0;
            while(mask>0){n+=mask&1;mask>>=1;}
            return n;
        }
        public static int Nearest(V[] spots,V p,int skip)
        {
            int result=-1;float best=float.MaxValue;
            for(int i=0;i<spots.Length;i++)
            {
                if((skip&(1<<i))!=0)continue;
                float d=(spots[i]-p).Length;
                if(d<best){best=d;result=i;}
            }
            return result;
        }
    }

    public sealed partial class FerryQuests
    {
        public const string MissingTitle="돌아오지 않는 사람들";
        public const int MissingXp=900,MissingPotions=6,MissingCoins=2;
        public MissingStep Missing;
        public int Hooves,LostSlain,Freed;
        public bool MissingOpen {get{return LedgerOpen && Ledger==LedgerStep.Complete;}}
        public QuestStage MissingStage {get{return Missing==MissingStep.Offer?QuestStage.Available:
            Missing==MissingStep.Report?QuestStage.Ready:Missing==MissingStep.Complete?QuestStage.Complete:QuestStage.Accepted;}}
        public bool NeedsLight {get{return Missing!=MissingStep.Witness;}}
        public int Prisoner(V p){return Hollow.Nearest(Hollow.Captives,p,Freed);}
        public V MissingTarget(V p)
        {
            switch(Missing)
            {
                case MissingStep.Witness:return Hollow.Witness;
                case MissingStep.Shoe:return Hollow.Shoe;
                case MissingStep.Trail:return Hollow.Trail[Hooves+1];
                case MissingStep.Hunt:return Hollow.Guards[Hollow.Nearest(Hollow.Guards,p,LostSlain)];
                case MissingStep.Rescue:return Hollow.Captives[Prisoner(p)];
                case MissingStep.Sister:return Hollow.Sister;
                default:return MistVale.Elder;
            }
        }
        bool InHollow(Encounter f)
        {
            return MissingOpen && !Across && f.Player.Vale && !f.Trial && !f.Finished;
        }
        public bool AtMissing(Encounter f)
        {
            return InHollow(f) && Missing!=MissingStep.Complete && Missing!=MissingStep.Trail && Missing!=MissingStep.Hunt &&
                f.Pursuers==0 && (f.Player.Position-MissingTarget(f.Player.Position)).Length<=2.28f;
        }
        public bool AdvanceMissing(Encounter f,MissingStep step)
        {
            if(Missing!=step || !AtMissing(f) || (NeedsLight && !f.LanternLit))return false;
            if(step==MissingStep.Rescue)
            {
                Freed|=1<<Prisoner(f.Player.Position);
                if(Freed!=7)return true;
            }
            if(step==MissingStep.Report)
            {
                Coins+=MissingCoins;
                Potions+=MissingPotions;
                f.GrantExperience(MissingXp);
                Record(f);
            }
            Missing++;
            return true;
        }
        public bool FollowHooves(Encounter f)
        {
            if(Missing!=MissingStep.Trail || !InHollow(f) || !f.LanternLit ||
                (f.Player.Position-MissingTarget(f.Player.Position)).Length>2.18f)return false;
            Hooves++;
            if(Hooves==4)RestoreLost(f);
            if(Hooves==Hollow.Trail.Length-1)Missing=MissingStep.Hunt;
            RecordLost(f);
            return true;
        }
        public void RestoreLost(Encounter f)
        {
            if(InHollow(f) && Hooves>=4 && (Missing==MissingStep.Trail || Missing==MissingStep.Hunt))
                f.SpawnLost(LostSlain);
        }
        void RecordLost(Encounter f)
        {
            if(!MissingOpen || f.Trial || (Missing!=MissingStep.Trail && Missing!=MissingStep.Hunt))return;
            for(int i=Hollow.First;i<f.Mobs.Length;i++)
                if(f.Mobs[i].Hp==0)LostSlain|=1<<(i-Hollow.First);
            if(Missing==MissingStep.Hunt && LostSlain==31)Missing=MissingStep.Rescue;
        }
    }
    public sealed partial class Encounter
    {
        internal void SpawnLost(int slain)
        {
            if(Mobs.Length!=Hollow.First)return;
            var pack=new Drowned[Hollow.First+Hollow.Guards.Length];
            Array.Copy(Mobs,pack,Mobs.Length);
            for(int i=Hollow.First;i<pack.Length;i++)
            {
                V home=Hollow.Home(i);
                var m=pack[i]=new Drowned(home.x,home.z,.45f+.19f*(i%3));
                if((slain&(1<<(i-Hollow.First)))!=0){m.Hp=0;m.DeathAge=10;}
                else {m.Hp=Hollow.Strength(i);Alive++;}
            }
            Mobs=pack;
        }
    }
}
