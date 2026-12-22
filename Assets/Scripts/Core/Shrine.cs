using System;

namespace GYH
{
    public enum ShrineStep { Offer, Trail, Lamps, Children, Report, Complete }
    public enum ShrinePoint { None, Darae, Boat, West, East, Children }

    public sealed partial class FerryQuests
    {
        public const string ShrineTitle="사당에 숨은 아이들";
        public const int ShrineXp=400, ShrinePotions=4;
        // Missing fields in an older save denote an unaccepted quest and two dark lamps.
        public ShrineStep Shrine;
        public bool WestLit,EastLit;
        public bool ShrineOpen { get { return CanSail && Flood==FloodStep.Complete; } }
        public QuestStage ShrineStage
        {
            get { return Shrine==ShrineStep.Offer?QuestStage.Available:Shrine==ShrineStep.Report?
                QuestStage.Ready:Shrine==ShrineStep.Complete?QuestStage.Complete:QuestStage.Accepted; }
        }
        public ShrinePoint ShrineNear(Encounter f)
        {
            if(!ShrineOpen || !Across || !f.Training || f.Finished || !f.Player.Willow)return ShrinePoint.None;
            V p=f.Player.Position;
            if((p-Survivor).Length<=2.4f)return ShrinePoint.Darae;
            if(Shrine==ShrineStep.Trail && (p-Hill.Boat).Length<=2.12f)return ShrinePoint.Boat;
            if(Shrine==ShrineStep.Lamps)
            {
                if(!WestLit && (p-Hill.West).Length<=2.14f)return ShrinePoint.West;
                if(!EastLit && (p-Hill.East).Length<=2.14f)return ShrinePoint.East;
            }
            if(Shrine==ShrineStep.Children && (p-Hill.Door).Length<=2.42f)return ShrinePoint.Children;
            return ShrinePoint.None;
        }
        public bool AdvanceShrine(Encounter f)
        {
            ShrinePoint at=ShrineNear(f);
            switch(at)
            {
                case ShrinePoint.Darae:
                    if(Shrine==ShrineStep.Offer){Shrine=ShrineStep.Trail;break;}
                    if(Shrine!=ShrineStep.Report)return false;
                    Shrine=ShrineStep.Complete;
                    Potions+=ShrinePotions;
                    f.GrantExperience(ShrineXp);
                    Record(f);
                    break;
                case ShrinePoint.Boat:
                    if(!f.Reveals(Hill.Boat))return false;
                    Shrine=ShrineStep.Lamps;
                    break;
                case ShrinePoint.West:
                case ShrinePoint.East:
                    if(!f.Reveals(at==ShrinePoint.West?Hill.West:Hill.East))return false;
                    if(at==ShrinePoint.West)WestLit=true;
                    else EastLit=true;
                    if(WestLit && EastLit)Shrine=ShrineStep.Children;
                    break;
                case ShrinePoint.Children:
                    Shrine=ShrineStep.Report;
                    break;
                default:return false;
            }
            return true;
        }
    }
    public static class Hill
    {
        // Shrine geometry uses local bank coordinates, movement and markers use world coordinates.
        public const float RoadLength=36;
        public static float Height(float z){return Movement.Clamp(z-RoadLength-59.5f,0,13)*.245f;}
        public static V Ground(float x,float z){return new V(x,Height(z+RoadLength),z+RoadLength);}
        public static readonly V Boat=Ground(-1.54f,65.5f),West=Ground(-2.64f,74.7f),
            East=Ground(2.64f,74.7f),Door=Ground(0,78.15f);
        public const float HomeZ=57.94f+RoadLength,HomeX=.86f;
        public static bool Blocked(V p)
        {
            float local=p.z-RoadLength;
            if(local>77.52f || Math.Abs(p.x)>(local<62.5f?1.93f:local<72?3.46f:5.52f))return true;
            p.y=Height(p.z);
            return (p-Boat).Length<.95f || (p-West).Length<.91f || (p-East).Length<.91f;
        }
    }
}
