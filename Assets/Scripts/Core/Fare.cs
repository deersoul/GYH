namespace GYH
{
    public static class SpiritShore
    {
        public static readonly V Mujin=new V(0,0,-285.35f);
        public static readonly V[] Haunts={
            new V(-7.6f,0,-280),new V(-12.3f,0,-281.6f),
            new V(7.6f,0,-280),new V(11.7f,0,-282),new V(15.6f,0,-279.5f)};
    }

    public sealed partial class FerryQuests
    {
        public const string FareTitle="망자의 노잣돈";
        public const int FareCost=5,FareXp=1150,FarePotions=5;
        public QuestStage Fare;
        public int FareSlain;
        public bool FareOpen {get{return TempleOpen && Temple==TempleStep.Complete;}}
        // Each unique spirit carries one coin. The same snapshot records its death
        // and the coin, even when one spell takes down multiple spirits.
        public int Myeongjeon {get{return Fare==QuestStage.Complete?0:Hollow.Count(FareSlain);}}
        public bool NearMujin(Encounter f)
        {
            return FareOpen && !Across && f.Player.Temple && f.Player.GateOpen && !f.Finished &&
                f.Pursuers==0 && (f.Player.Position-SpiritShore.Mujin).Length<=2.6f;
        }
        public bool AcceptFare(Encounter f)
        {
            if(Fare!=QuestStage.Available || !NearMujin(f))return false;
            Fare=QuestStage.Accepted;
            f.WakeWanderers(FareSlain);
            return true;
        }
        void RecordFare(Encounter f)
        {
            if(!FareOpen || Fare!=QuestStage.Accepted || !f.FareHunt)return;
            for(int i=0;i<f.Mobs.Length;i++)
                if(f.Mobs[i].Hp==0)FareSlain|=1<<i;
            if(Myeongjeon==FareCost)Fare=QuestStage.Ready;
        }
        public bool PayFare(Encounter f)
        {
            if(Fare!=QuestStage.Ready || Myeongjeon!=FareCost || !NearMujin(f))return false;
            Fare=QuestStage.Complete;
            Potions+=FarePotions;
            f.GrantExperience(FareXp);
            Record(f);
            return true;
        }
    }

    public sealed partial class Encounter
    {
        public const int WandererHp=195,WandererXp=100;
        public bool FareHunt {get;private set;}
        internal void WakeWanderers(int slain)
        {
            FareHunt=true;
            Mobs=new Drowned[SpiritShore.Haunts.Length];
            Alive=Pursuers=0;
            for(int i=0;i<Mobs.Length;i++)
            {
                V home=SpiritShore.Haunts[i];
                if((slain&(1<<i))==0)Wake(i,home,WandererHp);
                else Mobs[i]=new Drowned(home.x,home.z,0){Hp=0,DeathAge=20};
            }
        }
    }
}
