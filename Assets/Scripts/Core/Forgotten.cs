namespace GYH
{
    public enum ForgottenStep { Offer, Well, Willow, Gate, Report, Complete }

    public sealed partial class FerryQuests
    {
        public const string ForgottenTitle="잊혀진 아이";
        public const int ForgottenXp=1500,ForgottenPotions=4,ForgottenCoins=2;
        public ForgottenStep Forgotten;
        public bool ForgottenOpen {get{return NamesOpen && Names==NameStep.Complete;}}
        public bool AtRecollection {get{return Forgotten>=ForgottenStep.Well && Forgotten<=ForgottenStep.Gate;}}
        public QuestStage ForgottenStage {get{return Forgotten==ForgottenStep.Offer?QuestStage.Available:
            Forgotten==ForgottenStep.Complete?QuestStage.Complete:Forgotten==ForgottenStep.Report?QuestStage.Ready:QuestStage.Accepted;}}
        public V ForgottenTarget
        {
            get
            {
                switch(Forgotten)
                {
                    case ForgottenStep.Offer:return StillTown.Owners[2];
                    case ForgottenStep.Well:return new V(5.1f,0,-355.8f);
                    case ForgottenStep.Willow:return new V(-2.55f,0,-358.45f);
                    case ForgottenStep.Gate:return new V(0,0,-368.6f);
                    default:return StillTown.Seoyul;
                }
            }
        }
        public bool NearForgotten(Encounter f)
        {
            return ForgottenOpen && Forgotten!=ForgottenStep.Complete && InBeyond && f.Player.Beyond &&
                !f.Finished && f.Pursuers==0 && (ForgottenTarget-f.Player.Position).Length<=2.3f;
        }
        public bool AdvanceForgotten(Encounter f,ForgottenStep expected,int knots)
        {
            if(Forgotten!=expected || !NearForgotten(f) || (AtRecollection && !f.Reveals(ForgottenTarget)))return false;
            switch(expected)
            {
                case ForgottenStep.Offer:Forgotten=ForgottenStep.Well;break;
                case ForgottenStep.Well:Forgotten=ForgottenStep.Willow;break;
                case ForgottenStep.Willow:
                    if(knots!=2)return false;
                    Forgotten=ForgottenStep.Gate;break;
                case ForgottenStep.Gate:Forgotten=ForgottenStep.Report;break;
                case ForgottenStep.Report:
                    Forgotten=ForgottenStep.Complete;
                    f.GrantExperience(ForgottenXp);Coins+=ForgottenCoins;Potions+=ForgottenPotions;
                    break;
                default:return false;
            }
            Record(f);
            return true;
        }
    }
}
