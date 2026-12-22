using System;

namespace GYH
{
    // Zero is the offer in older books. The bank only changes on disembarkation.
    public enum CrossingStep { Offer, AskHost, Signal, Defend, Meet, Complete }

    public sealed partial class FerryQuests
    {
        public const string LightsTitle="강 건너의 불빛";
        public const int LightsXp=300, LightsPotions=3;
        public static readonly V Pier=new V(1.72f,0,8.67f);
        public CrossingStep Lights;
        public int Replies;
        public bool Across;
        public bool LightsUnlocked {get {return GuestUnlocked && Guest==QuestStage.Complete;}}
        public bool CanSail {get {return LightsUnlocked && Lights==CrossingStep.Complete;}}
        public V Landing {get {return Across?WillowBank.Landing:Pier;}}
        public bool ByFerry(Encounter f)
        {
            return LightsUnlocked && Lights>=CrossingStep.Signal && f.Training && !f.Finished &&
                f.Player.Willow==Across && (f.Player.Position-Landing).Length<=2.32f;
        }
        public bool AdvanceLights(Encounter f)
        {
            if(!LightsUnlocked || Across || !f.Training || f.Finished)return false;
            var near=Nearby(f.Player.Position);
            switch(Lights)
            {
                case CrossingStep.Offer:
                    if(near!=Landmark.Yeoni)return false;
                    Lights=CrossingStep.AskHost;
                    return true;
                case CrossingStep.AskHost:
                    if(near!=Landmark.Inn)return false;
                    Lights=CrossingStep.Signal;
                    return true;
                case CrossingStep.Meet:
                    if(!ByFerry(f) || !f.LanternLit)return false;
                    Lights=CrossingStep.Complete;
                    Potions+=LightsPotions;
                    f.GrantExperience(LightsXp);
                    Record(f);
                    return true;
                default:return false;
            }
        }
        public bool Reply(Encounter f)
        {
            if(!ByFerry(f) || Lights!=CrossingStep.Signal || !f.LanternLit)return false;
            if(++Replies==3)Lights=CrossingStep.Defend;
            return true;
        }
        public bool Land(Encounter f)
        {
            if(!CanSail || !ByFerry(f))return false;
            Across=!Across;
            f.Player.Willow=Across;
            f.Player.Position=Landing;
            f.Player.Yaw=f.Player.Facing=Across?0:(float)Math.PI;
            return true;
        }
    }

    public sealed partial class Encounter
    {
        public const int AmbushHp=62;
        public bool Rescue {get;private set;}
        public static Encounter Ambush(int xp,int health)
        {
            // Only the four drowned spirits attack. Gilsang is the quest giver.
            var f=new Encounter(true,xp){Rescue=true,Spirit=0,State=ActionState.Skirmish};
            f.Health=health>0?Math.Min(f.Health,health):f.Health;
            f.Player.Position=FerryQuests.Pier;
            f.Player.Yaw=f.Player.Facing=(float)Math.PI;
            f.Player.OpenField=true;
            f.LightLantern(true);
            foreach(var m in f.Mobs){m.Hp=AmbushHp;m.Position=new V(.65f,0,2.9f)-m.Position;}
            return f;
        }
    }

    public static class WillowBank
    {
        public static readonly V Landing=new V(1.72f,0,41.63f);
        public static readonly V[] Houses={
            new V(-5,0,45),new V(8.5f,0,48),new V(-10,0,55),new V(5,0,58),
            new V(17,0,56),new V(-18,0,47),new V(17,0,42),new V(-19,0,58)};
        public static readonly V[] Trees={
            new V(-9.45f,0,40),new V(7.42f,0,41),new V(-4,0,57),new V(12,0,53)};
        static bool Blocked(V p,bool survivor,bool children,bool paperPath)
        {
            if(paperPath && p.z<44.6f && p.x<-.42f && OldPier.Walkable(p))return false;
            if(p.z>59.2f+Hill.RoadLength)return Hill.Blocked(p);
            if(p.z>59 && p.z<54+Hill.RoadLength)return Math.Abs(p.x)>3.38f;
            if(p.z>=54+Hill.RoadLength && Math.Abs(p.x)>5.2f)return true;
            if(children && Math.Abs(p.z-Hill.HomeZ)<.52f && Math.Abs(Math.Abs(p.x)-Hill.HomeX)<.52f)return true;
            if(p.z<39.45f || Math.Abs(p.x)>14.5f)return true;
            if(p.z<44.5f && Math.Abs(p.x-Landing.x)>1.64f)return true;
            if((p-FerryQuests.Healer).Length<.76f || (survivor && (p-FerryQuests.Survivor).Length<.76f))return true;
            foreach(V h in Houses)
                if(Math.Abs(p.x-h.x)<2.68f && Math.Abs(p.z-h.z)<4.22f)return true;
            foreach(V tree in Trees)if((p-tree).Length<1.24f)return true;
            if(Math.Abs(p.z-43.85f)<.68f && Math.Abs(p.x-Landing.x)>1.28f)return true;
            return Math.Abs(p.z-53)<.72f && Math.Abs(Math.Abs(p.x-1)-2.49f)<.62f;
        }
        public static V Slide(V old,V next,bool survivor=false,bool children=false,bool paperPath=false)
        {
            // A child may finish walking where Soha is standing. Let her step clear.
            if(children && Math.Abs(old.z-Hill.HomeZ)<.52f && Math.Abs(Math.Abs(old.x)-Hill.HomeX)<.52f)children=false;
            if(Blocked(new V(next.x,0,old.z),survivor,children,paperPath))next.x=old.x;
            // Slide with the bend even when walking straight forward using the stick.
            if(paperPath && OldPier.BeyondBank(old) && next.z>28.82f && next.z<44.5f &&
                (old.z>28.82f || Math.Abs(next.x-OldPier.Center(next.z))<.81f))
            {
                float x=OldPier.Center(next.z);
                next.x=Movement.Clamp(next.x,x-.76f,x+.76f);
            }
            if(Blocked(next,survivor,children,paperPath))next.z=old.z;
            next.y=Hill.Height(next.z);
            return next;
        }
        public static float CameraPitch(V origin,V behind)
        {
            if(origin.z>63+Hill.RoadLength)return Math.Max(.32f,Movement.Clamp((origin.z+behind.z-Hill.RoadLength-77)*.43f,0,1.04f));
            float pitch=.31f;
            foreach(V h in Houses)
            {
                V d=h-origin;
                V p=d-behind*Movement.Clamp(V.Dot(d,behind)/V.Dot(behind,behind),0,1);
                float edge=Math.Max(Math.Abs(p.x)-2.9f,Math.Abs(p.z)-4.1f);
                pitch=Math.Max(pitch,Movement.Clamp(1-edge/1.6f,0,1)*1.1f);
            }
            return pitch;
        }
    }
}
