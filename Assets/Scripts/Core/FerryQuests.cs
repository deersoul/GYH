using System;

namespace GYH
{
    public enum QuestStage { Available, Accepted, Investigated, Ready, Complete }
    public enum Landmark { None, Inn, Rope, Lantern, Pass, Yeoni, Tracks }

    [Serializable]
    public sealed partial class FerryQuests
    {
        // Long-lived story data. Combat and camera state are intentionally transient.
        // Older saves omit Delivery. Its zero value unlocks only after the first payout.
        public QuestStage Main, Side, Delivery;
        public QuestStage Hunt;
        // A missing field in pre-guest books maps to Available. Hunt is the gate.
        public QuestStage Guest;
        public const string GuestTitle="일곱 번째 손님";
        public const int GuestXp=220,GuestPotions=3,GuestSoul=1;
        public static readonly V Bell=new V(-.97f,0,-42.6f);
        public bool GuestUnlocked {get {return HuntUnlocked && Hunt==QuestStage.Complete;}}
        public bool SeekingBell {get {return GuestUnlocked && Guest==QuestStage.Accepted;}}
        public bool SeekingVoice {get {return GuestUnlocked && Guest==QuestStage.Investigated;}}
        public bool GuestGone {get {return GuestUnlocked && (Guest==QuestStage.Ready || Guest==QuestStage.Complete);}}
        public bool AtBell(Encounter field)
        {
            return SeekingBell && field.Training && field.Reveals(Bell) && (field.Player.Position-Bell).Length<=2.15f;
        }
        public bool AdvanceGuest(Encounter field)
        {
            if(!GuestUnlocked || !field.Training || field.Finished)return false;
            bool yeoni=Nearby(field.Player.Position)==Landmark.Yeoni;
            switch(Guest)
            {
                case QuestStage.Available:
                    if(!yeoni)return false;
                    Guest=QuestStage.Accepted;
                    break;
                case QuestStage.Accepted:
                    if(!AtBell(field))return false;
                    Guest=QuestStage.Investigated;
                    break;
                case QuestStage.Investigated:
                    if(NearbySoul(field)!=GuestSoul)return false;
                    Guest=QuestStage.Ready;
                    break;
                case QuestStage.Ready:
                    if(!yeoni)return false;
                    Guest=QuestStage.Complete;
                    Potions+=GuestPotions;
                    field.GrantExperience(GuestXp);
                    Record(field);
                    break;
                default:return false;
            }
            return true;
        }
        // Older books have no entry, so this story starts undiscovered.
        public QuestStage Flower;
        public const int FlowerXp=100, FlowerPotions=2;
        public static readonly V[] Souls={
            new V(-7.95f,0,-16.54f),new V(3,0,-8),new V(2.5f,0,-47),new V(-2.3f,0,-75.7f)
        };
        public static readonly V Shoes=new V(-5.66f,0,-3.4f);
        public bool FlowerOpen {get {return Flower==QuestStage.Accepted || Flower==QuestStage.Ready;}}
        public int NearbySoul(Encounter field)
        {
            if(!field.Training || !field.LanternLit || field.Finished)return -1;
            for(int i=0;i<Souls.Length;i++)
            {
                if((i==0 && Flower==QuestStage.Complete) || (i==GuestSoul && GuestGone))continue;
                if((Souls[i]-field.Player.Position).Length<=2.2f)return i;
            }
            return -1;
        }
        public bool AtShoes(Encounter field)
        {
            return Flower==QuestStage.Accepted && field.Training && field.Reveals(Shoes)
                && (Shoes-field.Player.Position).Length<=2.1f;
        }
        public bool AdvanceFlower(Encounter field)
        {
            if(AtShoes(field)){Flower=QuestStage.Ready;return true;}
            if(NearbySoul(field)!=0)return false;
            if(Flower==QuestStage.Available){Flower=QuestStage.Accepted;return true;}
            if(Flower!=QuestStage.Ready)return false;
            Flower=QuestStage.Complete;
            Potions+=FlowerPotions;
            field.GrantExperience(FlowerXp);
            Record(field);
            return true;
        }
        public const string HuntTitle="솔재 숲의 장산범";
        public const int HuntXp=250, HuntPotions=4;
        public static readonly V Tracks=new V(0,0,-78);
        public bool HuntUnlocked {get {return SecondChapter && Delivery==QuestStage.Complete;}}
        public bool Hunting {get {return HuntUnlocked && Hunt==QuestStage.Accepted;}}
        public bool AcceptHunt(V position)
        {
            if(!HuntUnlocked || Hunt!=QuestStage.Available || Nearby(position)!=Landmark.Yeoni)return false;
            Hunt=QuestStage.Accepted;
            return true;
        }
        public bool ClaimHunt(Encounter visit)
        {
            if(!HuntUnlocked || Hunt!=QuestStage.Ready || !visit.Training ||
               Nearby(visit.Player.Position)!=Landmark.Yeoni)return false;
            Hunt=QuestStage.Complete;
            Potions+=HuntPotions;
            visit.GrantExperience(HuntXp);
            Record(visit);
            return true;
        }
        public bool SecondChapter {get {return Main==QuestStage.Complete;}}
        public static readonly V Pass=new V(0,0,-54);
        public static readonly V RedShrine=new V(-9,0,-68);
        public static readonly V BlueShrine=new V(9,0,-68);
        public static readonly V Yeoni=new V(8.35f,0,-65.45f);
        public bool HasMedicine {get {return SecondChapter &&
            (Delivery==QuestStage.Accepted || Delivery==QuestStage.Investigated);}}
        public int Potions, TotalXp;
        public const int Heal=30;
        public static readonly V Inn=new V(-8.52f,0,-21.1f);
        public static readonly V Rope=new V(-.25f,0,8.94f);
        public static readonly V Lantern=new V(16.1f,0,-13.58f);
        public static readonly V Arrival=new V(-6.45f,0,-21.84f);

        public static int Xp(bool main,bool delivery=false){return !main?50:delivery?180:150;}
        public static int Bottles(bool main){return main?3:2;}
        public static string Name(bool main,bool delivery=false){return !main?"떠내려간 등롱":delivery?"솔재마을 약 배달":"일곱 번째 매듭";}
        public QuestStage Stage(bool main){return !main?Side:SecondChapter?Delivery:Main;}
        public bool Accept(bool main)
        {
            if(Stage(main)!=QuestStage.Available)return false;
            if(main && SecondChapter) Delivery=QuestStage.Accepted;
            else if(main) Main=QuestStage.Accepted;
            else Side=QuestStage.Accepted;
            return true;
        }
        public Landmark Nearby(V p)
        {
            if(Hunting && (p-Tracks).Length<=2.65f)return Landmark.Tracks;
            if((p-Inn).Length<=2.55f)return Landmark.Inn;
            if((p-Rope).Length<=2.25f)return Landmark.Rope;
            if(Side==QuestStage.Accepted && (p-Lantern).Length<=2.25f)return Landmark.Lantern;
            if((p-Yeoni).Length<=2.55f)return Landmark.Yeoni;
            if(HasMedicine && Delivery==QuestStage.Accepted && (p-Pass).Length<=2.65f)return Landmark.Pass;
            return Landmark.None;
        }
        public bool Examine(V position)
        {
            var near=Nearby(position);
            if(near==Landmark.Pass)Delivery=QuestStage.Investigated;
            else if(near==Landmark.Yeoni && HasMedicine)Delivery=QuestStage.Ready;
            else if(near==Landmark.Rope && Main==QuestStage.Accepted)
                Main=QuestStage.Investigated;
            else if(near==Landmark.Lantern && Side==QuestStage.Accepted)
                Side=QuestStage.Ready;
            else return false;
            return true;
        }
        public void Record(Encounter fight)
        {
            TotalXp=fight.Hero.Total;
            if(fight.Player.Vale)
            {
                if(fight.Player.Garden){RecordDream(fight);return;}
                if(fight.Player.WolhaVillage){RecordMoon(fight);return;}
                if(fight.Player.Temple){RecordTemple(fight);RecordFare(fight);RecordNames(fight);RecordVerdict(fight);RecordAnswer(fight);return;}
                RecordStation(fight);
                RecordLost(fight);
                if(LedgerOpen && Ledger==LedgerStep.Trial && fight.Trial && fight.State==ActionState.Cleared)
                    Ledger=LedgerStep.Return;
                return;
            }
            if(fight.Surge)
            {
                if(SendOpen && Across && Send==SendStep.Battle && fight.State==ActionState.Cleared && fight.Alive==0)
                    Send=SendStep.Mother;
                return;
            }
            if(fight.EchoFight)
            {
                if(EchoOpen && Across && Echo==EchoStep.Battle && fight.State==ActionState.Cleared && fight.Alive==0)
                    Echo=EchoStep.Farewell;
                return;
            }
            if(fight.Nets){RecordNets(fight);return;}
            if(fight.Rescue)
            {
                if(LightsUnlocked && Lights==CrossingStep.Defend && fight.State==ActionState.Cleared && fight.Alive==0)
                    Lights=CrossingStep.Meet;
                return;
            }
            if(fight.Tiger)
            {
                if(Hunting && fight.State==ActionState.Cleared && fight.Spirit==0)Hunt=QuestStage.Ready;
                return;
            }
            if(fight.State==ActionState.Cleared && Main==QuestStage.Investigated)
                Main=QuestStage.Ready;
        }
        public bool TurnIn(bool main, Encounter visit)
        {
            if(Stage(main)!=QuestStage.Ready || Nearby(visit.Player.Position)!=Landmark.Inn || visit.Finished)return false;
            bool delivery=main && SecondChapter;
            if(delivery)Delivery=QuestStage.Complete;
            else if(main)Main=QuestStage.Complete;
            else Side=QuestStage.Complete;
            Potions+=Bottles(main);
            visit.GrantExperience(Xp(main,delivery));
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
