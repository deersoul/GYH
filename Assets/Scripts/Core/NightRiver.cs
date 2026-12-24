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

    // Only player orbit is sampled, never the opening or landing camera.
    public sealed class NightVoyage
    {
        public const float Duration=32, Rear=118;
        public static readonly float[] Calls={5,10.8f,16.6f,25.7f};
        public static readonly string[] Words={"소하야… 아비다.","나 여기 있다. 이리 좀 보거라.",
            "아가… 아비 손 좀 잡아 다오.","잘했다, 소하야."};
        public float Time { get; private set; }
        public float Angle { get; private set; }
        public bool Attacked { get; private set; }
        public bool Escaped { get; private set; }
        public bool Listening { get { return !Escaped && Time>=5 && Time<29.2f; } }
        public bool Done {get{return Time>=Duration;}}
        public void Tick(float dt,float turn=0)
        {
            if(dt<=0 || Done || Attacked)return;
            if(Listening)
            {
                Angle=Math.Max(-180,Math.Min(180,Angle+turn));
                if(Math.Abs(Angle)>=Rear){Attacked=true;return;}
            }
            Time=Math.Min(Duration,Time+dt);
        }
        public void Repel(Encounter f)
        {
            if(!Attacked || !f.OnWake || f.Alive!=0 || f.Finished)return;
            Attacked=false;Escaped=true;Angle=0;
        }
        public int Call
        {
            get
            {
                if(Attacked || Escaped)return -1;
                for(int i=0;i<Calls.Length;i++)
                    if(Time>=Calls[i] && Time<Calls[i]+(i==0?3.1f:i==3?3.5f:4.25f))return i;
                return -1;
            }
        }
    }

    public sealed partial class Encounter
    {
        public bool OnWake {get{return Player.WakeRing;}}
        public static Encounter WakeRaid(FerryQuests q,V bow,int hp)
        {
            var f=TempleFight(q,hp,false);
            f.Player.Position=f.Player.WakeCentre=bow;
            f.Player.WakeRing=f.FareHunt=true;
            f.Player.Facing=f.Player.Yaw=0;
            f.Player.Pitch=.54f;f.Player.Zoom=6.25f;
            f.Mobs=new Drowned[3];
            for(int i=0;i<3;i++)
            {
                V p=bow+new V(i==0?-3.56f:i==1?3.56f:-2.25f,0,5.1f+i*1.75f);
                f.Wake(i,p,WandererHp);
                f.Mobs[i].Temperament=Temper.Chase;
            }
            f.Pursuers=f.Alive;
            return f;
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
