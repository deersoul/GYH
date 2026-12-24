using System;

namespace GYH
{
    public enum NightPrize { None, Bell, Plum, Cash, Medicine, Shard }
    public enum BazaarStep { New, Choosing, Stolen, Racing, Settled }

    public sealed partial class FerryQuests
    {
        public int BazaarDay,BundleSeed,Inspected,Picked,MoonShards,CharmCollection;
        public BazaarStep Bazaar;
        public NightPrize Payout,EquippedCharm;
        public float RunTime;
        public bool CaughtThief;

        public void VisitBazaar(int day, Random dice)
        {
            // Midnight must not erase an outstanding chase or its prize.
            if(Bazaar==BazaarStep.Stolen || Bazaar==BazaarStep.Racing ||
               (Bazaar!=BazaarStep.New && day<=BazaarDay))return;
            BazaarDay=day;
            BundleSeed=dice.Next();
            Inspected=Picked=-1;
            CaughtThief=false;
            Payout=NightPrize.None;
            RunTime=0;
            Bazaar=BazaarStep.Choosing;
        }
        public bool InspectBundle(int index)
        {
            if(Bazaar!=BazaarStep.Choosing || Inspected!=-1 || index<0 || index>2)return false;
            Inspected=index;
            return true;
        }
        public NightPrize HintAt(int index)
        {
            // All six permutations, unrelated to the colour of the wrapping.
            int arrangement=new Random(BundleSeed).Next(6);
            return (NightPrize)(1+(arrangement+index*(arrangement<3?1:2))%3);
        }
        public bool Unwrap(int index)
        {
            if(Bazaar!=BazaarStep.Choosing || index<0 || index>2)return false;
            Picked=index;
            var draw=new Random(BundleSeed);
            draw.Next(6);
            for(int i=0;i<=index;i++)
                Payout=draw.Next(4)==0?NightPrize.Medicine:HintAt(index);
            if(draw.Next(10)<3)Bazaar=BazaarStep.Stolen;
            else SettleBazaar();
            return true;
        }
        public bool StartPursuit()
        {
            if(Bazaar!=BazaarStep.Stolen)return false;
            Bazaar=BazaarStep.Racing;
            return true;
        }
        public void Pursue(float dt,V player,bool rolling)
        {
            if(Bazaar!=BazaarStep.Racing)return;
            RunTime=Math.Min(NightMarket.Limit,RunTime+Math.Max(0,dt));
            CaughtThief=(player-NightMarket.Runner(RunTime)).Length<=(rolling?1.7f:1.35f);
            if(!CaughtThief && RunTime<NightMarket.Limit)return;
            if(!CaughtThief)Payout=NightPrize.Shard;
            SettleBazaar();
        }
        public bool OwnCharm(NightPrize item)
        {
            return (item==NightPrize.Bell || item==NightPrize.Plum) && (CharmCollection & (int)item)!=0;
        }
        public bool ChangeCharm(NightPrize item)
        {
            if(item!=NightPrize.Bell && item!=NightPrize.Plum)return false;
            if(!OwnCharm(item))
            {
                if(MoonShards<3)return false;
                MoonShards-=3;
                CharmCollection|=(int)item;
            }
            EquippedCharm=item==EquippedCharm?NightPrize.None:item;
            return true;
        }
        void SettleBazaar()
        {
            Bazaar=BazaarStep.Settled;
            if(OwnCharm(Payout))Payout=NightPrize.Shard;
            switch(Payout)
            {
                case NightPrize.Cash: Coins+=3;break;
                case NightPrize.Medicine: Potions+=3;break;
                case NightPrize.Bell:
                case NightPrize.Plum: CharmCollection|=(int)Payout;EquippedCharm=Payout;break;
                case NightPrize.Shard: MoonShards++;break;
            }
        }
    }

    public static class NightMarket
    {
        public static readonly V Stall=new V(5.35f,0,-16.8f);
        public static readonly V Front=Stall-new V(0,0,2.6f);
        public const float Limit=13;
        static readonly V[] Lane={
            new V(1.35f,0,-19.8f),new V(-4.1f,0,-21.3f),new V(-1,0,-23.1f),
            new V(7.45f,0,-22.6f),new V(10.5f,0,-19.4f),new V(7.5f,0,-21.96f)
        };
        public static V Runner(float time)
        {
            float travel=4.28f*time;
            for(int i=0;;i=(i+1)%Lane.Length)
            {
                V d=Lane[(i+1)%Lane.Length]-Lane[i];
                float length=d.Length;
                if(travel<=length)return Lane[i]+d*(travel/length);
                travel-=length;
            }
        }
    }
}
