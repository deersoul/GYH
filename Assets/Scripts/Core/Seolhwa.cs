namespace GYH
{
    // The default is also the upgrade path for saves which already earned the pin.
    public enum SnowStep { Offer, Petals, Ribbon, Berries, Feed, Touch, Bell, Complete }

    public sealed partial class FerryQuests
    {
        public const string SnowTitle="달빛을 머금은 백록";
        public const int SnowXp=2700;
        public SnowStep Snow;
        public static readonly V[] SnowPath={
            new V(-1.42f,0,-561.15f),new V(-3.8f,0,-554.2f),new V(1.23f,0,-545.4f),
            new V(-1.18f,0,-536),new V(.54f,0,-525.4f)};
        public bool HasSeolhwa {get{return SilverPin && Snow==SnowStep.Complete;}}
        public int SnowBond {get{return Snow<SnowStep.Touch?0:Snow==SnowStep.Touch?1:Snow==SnowStep.Bell?2:3;}}
        public bool ReadingTracks {get{return Snow>=SnowStep.Petals && Snow<=SnowStep.Berries;}}
        public bool Befriending {get{return Snow>=SnowStep.Feed && Snow<=SnowStep.Bell;}}
        public V SnowTarget {get{return SnowPath[Befriending?4:HasSeolhwa?0:(int)Snow];}}
        public QuestStage SnowStage {get{return Snow==SnowStep.Offer?QuestStage.Available:HasSeolhwa?QuestStage.Complete:
            Snow==SnowStep.Bell?QuestStage.Ready:QuestStage.Accepted;}}
        public bool NearSnow(Encounter f)
        {
            if(!SilverPin || HasSeolhwa || !InGarden || !f.Player.Garden || f.Finished || f.Player.Rolling)return false;
            return (f.Player.Position-SnowTarget).Length<(Befriending?2.05f:2.36f);
        }
        public bool AdvanceSnow(Encounter f,SnowStep expected)
        {
            if(Snow!=expected || !NearSnow(f))return false;
            if(ReadingTracks && !f.Reveals(SnowTarget))return false;
            if(Befriending && (f.LanternLit || f.Player.Speed>Movement.Walk+.12f))return false;
            Snow++;
            if(HasSeolhwa)f.GrantExperience(SnowXp);
            Record(f);
            return true;
        }
    }
}
