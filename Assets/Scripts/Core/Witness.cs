namespace GYH
{
    public sealed partial class FerryQuests
    {
        public const string WitnessTitle="그날 밤의 증인";
        public const int WitnessXp=1700,WitnessPotions=4,WitnessCoins=3;
        public static readonly V WetBoards=new V(-3.93f,0,2.28f);
        // Older saves deserialize to Available. Only the signed page survives a finished quest.
        public QuestStage Witness;
        public bool WitnessOpen {get{return VerdictOpen && Verdict==VerdictStep.Complete;}}
        public bool HasTestimony {get{return WitnessOpen && Witness==QuestStage.Complete;}}
        public bool WitnessPier(Encounter f)
        {
            return WitnessOpen && Witness==QuestStage.Available && InBeyond && !InTribunal && AtNightPier(f);
        }
        public bool NearWitness(Encounter f,bool boards)
        {
            if(!WitnessOpen || !f.Training || f.Finished || f.Player.Willow || f.Player.Vale ||
                Across || InVale || InBeyond || InTribunal)return false;
            if(boards)return Witness==QuestStage.Accepted && (f.Player.Position-WetBoards).Length<=2.31f;
            return Nearby(f.Player.Position)==Landmark.Inn;
        }
        public bool AdvanceWitness(Encounter f,QuestStage expected)
        {
            if(expected!=Witness || !NearWitness(f,expected==QuestStage.Accepted))return false;
            switch(expected)
            {
                case QuestStage.Available:Witness=QuestStage.Accepted;break;
                case QuestStage.Accepted:
                    if(!f.Reveals(WetBoards))return false;
                    Witness=QuestStage.Ready;break;
                case QuestStage.Ready:
                    Witness=QuestStage.Complete;
                    Potions+=WitnessPotions;Coins+=WitnessCoins;
                    f.GrantExperience(WitnessXp);break;
                default:return false;
            }
            Record(f);return true;
        }
    }

    public sealed class WitnessRelic : Shapes
    {
        public WitnessRelic(bool trail)
        {
            if(!trail){Lamp(Up*.193f,.31f);return;}
            material=Fabric.Spirit;
            for(int i=0;i<8;i++)
            {
                V heel=new V((i%2==0?1:-1)*.085f+.07f*Sin(i),.024f,1.03f-i*.306f);
                Oval(heel,.035f,.008f,.046f,0x70daca,10,4);
                Oval(heel-North*.083f,.048f,.009f,.055f,0x95f5d5,10,4);
                for(int j=0;j<5;j++)Oval(heel+new V((j-2)*.019f,0,-.134f-.014f*Cos((j-2)*.82f)),.008f,.007f,.012f,0xbdfff0,6,3);
            }
        }
    }
}
