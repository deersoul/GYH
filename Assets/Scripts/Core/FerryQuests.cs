using System;

namespace GYH
{
    public enum QuestStage { Available, Accepted, Investigated, Ready, Complete }
    public enum Landmark { None, Inn, Rope, Lantern }

    [Serializable]
    public sealed class FerryQuests
    {
        // Long-lived story data. Combat and camera state are intentionally transient.
        public QuestStage Main, Side;
        public int Potions, TotalXp;
        public const int Heal=30;
        public static readonly V Inn=new V(-8.52f,0,-21.1f);
        public static readonly V Rope=new V(-.25f,0,8.94f);
        public static readonly V Lantern=new V(16.1f,0,-13.58f);
        public static readonly V Arrival=new V(-6.45f,0,-21.84f);

        public static int Xp(bool main){return main?150:50;}
        public static int Bottles(bool main){return main?3:2;}
        public static string Name(bool main){return main?"일곱 번째 매듭":"떠내려간 등롱";}
        public QuestStage Stage(bool main){return main?Main:Side;}
        public bool Accept(bool main)
        {
            if(Stage(main)!=QuestStage.Available)return false;
            if(main) Main=QuestStage.Accepted;
            else Side=QuestStage.Accepted;
            return true;
        }
        public Landmark Nearby(V p)
        {
            if((p-Inn).Length<=2.55f)return Landmark.Inn;
            if((p-Rope).Length<=2.25f)return Landmark.Rope;
            if(Side==QuestStage.Accepted && (p-Lantern).Length<=2.25f)return Landmark.Lantern;
            return Landmark.None;
        }
        public bool Examine(V position)
        {
            var near=Nearby(position);
            if(near==Landmark.Rope && Main==QuestStage.Accepted)
                Main=QuestStage.Investigated;
            else if(near==Landmark.Lantern && Side==QuestStage.Accepted)
                Side=QuestStage.Ready;
            else return false;
            return true;
        }
        public void Record(Encounter fight)
        {
            TotalXp=fight.Hero.Total;
            if(fight.State==ActionState.Cleared && Main==QuestStage.Investigated)
                Main=QuestStage.Ready;
        }
        public bool TurnIn(bool main, Encounter visit)
        {
            if(Stage(main)!=QuestStage.Ready || Nearby(visit.Player.Position)!=Landmark.Inn || visit.Finished)return false;
            if(main)Main=QuestStage.Complete;
            else Side=QuestStage.Complete;
            Potions+=Bottles(main);
            visit.GrantExperience(Xp(main));
            Record(visit);
            return true;
        }
        public bool Drink(Encounter fight)
        {
            if(Potions<=0 || fight.Finished || fight.Health<=0 || fight.Health>=fight.Hero.MaxHealth)return false;
            Potions--;
            fight.Health=Math.Min(fight.Health+Heal,fight.Hero.MaxHealth);
            return true;
        }
    }
}
