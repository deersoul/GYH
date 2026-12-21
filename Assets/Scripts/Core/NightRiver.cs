using System;

namespace GYH
{
    public static class NightRiver
    {
        public static readonly V Pier=new V(0,0,-325),Landing=new V(0,0,-326.4f);
        public static V Walk(V previous,V p)
        {
            return StillTown.Walk(previous,p);
        }
    }

    // The decision has no timeout. Turning around repeats the last temptation.
    public sealed class NightVoyage
    {
        public const float Choice=21,Duration=32;
        public static readonly float[] Calls={5,10.8f,16.6f,25.7f};
        public static readonly string[] Words={"소하야… 아비다.","나 여기 있다. 이리 좀 보거라.",
            "아가… 아비 손 좀 잡아 다오.","잘했다, 소하야."};
        public float Time { get; private set; }
        public bool Ahead { get; private set; }
        public bool LookingBack { get; private set; }
        public bool Waiting {get{return !Ahead && Time>=Choice;}}
        public bool Done {get{return Time>=Duration;}}
        public void Tick(float dt)
        {
            if(dt<=0 || Done)return;
            if(LookingBack)
            {
                Time-=dt*2.75f;
                if(Time<=15){Time=15;LookingBack=false;}
            }
            else Time=Math.Min(Ahead?Duration:Choice,Time+dt);
        }
        public void Decide(bool forward)
        {
            if(!Waiting || LookingBack)return;
            Ahead=forward;LookingBack=!forward;
        }
        public int Call
        {
            get
            {
                if(LookingBack)return -1;
                for(int i=0;i<Calls.Length;i++)
                    if(Time>=Calls[i] && Time<Calls[i]+(i==0?3.1f:i==3?3.5f:4.25f))return i;
                return -1;
            }
        }
    }

    public sealed partial class FerryQuests
    {
        public const string NightTitle="돌아보지 마라";
        public const int NightXp=1250,NightPotions=4;
        public QuestStage Night;
        public bool InBeyond;
        public bool NightOpen {get{return FareOpen && Fare==QuestStage.Complete;}}
        public bool AtNightPier(Encounter f)
        {
            return NightOpen && (InBeyond?Night==QuestStage.Complete && f.Player.Beyond &&
                (f.Player.Position-NightRiver.Pier).Length<=2.45f:NearMujin(f));
        }
        public bool StartNight(Encounter f)
        {
            if(!AtNightPier(f))return false;
            if(Night==QuestStage.Available)Night=QuestStage.Accepted;
            return true;
        }
        public bool FinishNight(Encounter f,NightVoyage voyage)
        {
            if(!AtNightPier(f) || Night!=QuestStage.Accepted || voyage==null || !voyage.Done)return false;
            Night=QuestStage.Complete;
            InBeyond=true;
            f.GrantExperience(NightXp);Potions+=NightPotions;
            Record(f);
            return true;
        }
    }
}
