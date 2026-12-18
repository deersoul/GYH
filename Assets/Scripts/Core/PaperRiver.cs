using System;

namespace GYH
{
    public enum PaperStep { Offer, Launch, Crossing, Tag, Farewell, Report, Complete }
    public enum PaperPoint { None, San, Boat, Child, Post }

    public sealed partial class FerryQuests
    {
        public const string PaperTitle="돌아온 종이배";
        public const int PaperXp=500, PaperPotions=5;
        // Old saves default to Offer, including a completed Echo chapter.
        public PaperStep Paper;
        public bool PaperOpen {get {return EchoOpen && Echo==EchoStep.Complete;}}
        public QuestStage PaperStage
        {
            get {return Paper==PaperStep.Offer?QuestStage.Available:Paper==PaperStep.Report?
                QuestStage.Ready:Paper==PaperStep.Complete?QuestStage.Complete:QuestStage.Accepted;}
        }
        public PaperPoint PaperNear(Encounter f)
        {
            if(!PaperOpen || !Across || !f.Player.Willow || !f.Training || f.Finished)return PaperPoint.None;
            V p=f.Player.Position;
            float san=(p-OldPier.San).Length;
            if(san<=2.24f && san<=(p-Survivor).Length)return PaperPoint.San;
            if(Paper==PaperStep.Launch && (p-OldPier.Launch).Length<=2.06f)return PaperPoint.Boat;
            if(Paper==PaperStep.Tag && (p-OldPier.Tag).Length<=1.94f)return PaperPoint.Post;
            if((Paper==PaperStep.Crossing || Paper==PaperStep.Farewell) && (p-OldPier.Child).Length<=2.12f)
                return PaperPoint.Child;
            return PaperPoint.None;
        }
        public bool AdvancePaper(Encounter f)
        {
            PaperPoint at=PaperNear(f);
            if(at!=PaperPoint.San && !f.LanternLit)return false;
            switch(at)
            {
                case PaperPoint.San:
                    if(Paper==PaperStep.Offer){Paper=PaperStep.Launch;return true;}
                    if(Paper!=PaperStep.Report)return false;
                    Paper=PaperStep.Complete;
                    Potions+=PaperPotions;
                    f.GrantExperience(PaperXp);
                    Record(f);
                    return true;
                case PaperPoint.Boat:Paper=PaperStep.Crossing;return true;
                case PaperPoint.Child:Paper=Paper==PaperStep.Crossing?PaperStep.Tag:PaperStep.Report;return true;
                case PaperPoint.Post:Paper=PaperStep.Farewell;return true;
                default:return false;
            }
        }
    }

    public static class OldPier
    {
        public static readonly V San=new V(Hill.HomeX,0,Hill.HomeZ),Launch=new V(-1.44f,0,44.16f),
            Child=new V(-6.08f,0,25.62f),Tag=new V(-9.06f,0,23.07f);
        public static bool BeyondBank(V p){return p.x<-.42f && (p.z<44.5f || (p.z<44.6f && Math.Abs(p.x-Launch.x)<=.77f));}
        public static float Center(float z)
        {
            float t=Movement.Clamp((39-z)/10,0,1);
            return Launch.x-4.64f*t*t*(3-2*t);
        }
        public static bool OnDeck(V p){return p.z>=22.54f && p.z<=28.82f && Math.Abs(p.x-Child.x)<=3.06f;}
        public static bool Walkable(V p)
        {
            if(OnDeck(p))return (p-Child).Length>.61f && (p-Tag).Length>.48f;
            return p.z>=28.82f && p.z<44.6f && Math.Abs(p.x-Center(p.z))<=.77f;
        }
    }
}
