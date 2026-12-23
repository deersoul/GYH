using System;

namespace GYH
{
    public sealed partial class Encounter
    {
        public static readonly V Den=new V(0,0,-86);
        public const int TigerHealth=370;
        public const float MimicDuration=1.8f;
        public bool Tiger {get;private set;}
        public float TigerLeap {get;private set;}
        public float TigerGait {get;private set;}
        public V TigerLook {get;private set;}
        public V Lure {get;private set;}
        // The same forest ambush can be dodged by timing or by leaving the landing circle.
        public const int FuryHP=TigerHealth*30/100;
        public const float TigerIntro=2.76f,TigerRoar=1.64f;
        public bool Enraged {get{return Tiger && Spirit>0 && Spirit<=FuryHP;}}
        public bool Images {get{return Tiger && State==ActionState.Mimic;}}
        public float ImageDuration {get{return Enraged?1.52f:MimicDuration;}}
        public float WarningLength {get{return Enraged?.78f:WarningTime;}}
        public float TigerClock {get{return Time+(Enraged?TigerIntro:0)+FilmAge;}}
        public int Calls {get;private set;}
        public int Ambushes {get;private set;}
        public int TrueSlot {get;private set;}
        public V SecondLure {get;private set;}
        public V FadeFrom {get;private set;}
        public float VanishTime {get{return Enraged?.45f:.66f;}}
        public float SplitAge {get{return ImageDuration-Remaining;}}
        V launch,landing;
        bool showPack,followUp;
        Random choices;

        public static Encounter Forest(int xp,V start,int hp)
        {
            var f=new Encounter(false,xp);
            f.Tiger=true;
            f.choices=new Random();
            f.Player.OpenField=true;
            f.Player.Position=start;
            f.Player.Yaw=f.Player.Facing=(float)Math.PI;
            f.Player.Zoom=7;
            f.Player.Pitch=.38f;
            f.Health=Math.Min(hp,f.Hero.MaxHealth);
            f.Spirit=TigerHealth;
            f.Ghost=Den+new V(.75f,0,-3.6f);
            f.TigerLook=(start-f.Ghost).Unit;
            f.Enter(ActionState.Pursuit,1.2f);
            return f;
        }
        public void BeginTigerIntro(){BossFilm=TigerIntro;}
        void StartFury()
        {
            BossFilm=TigerRoar;
            TigerLeap=Flash=0;
            queuedCharm=followUp=false;
            LightLantern(false);
            TigerLook=(Player.Position-Ghost).Unit;
            Enter(ActionState.Pursuit,.25f);
        }
        void Stalk(float dt,V aim)
        {
            V step=aim-Ghost;
            float distance=Math.Min(step.Length,dt*(Enraged?6.35f:4.65f));
            Ghost+=step.Unit*distance;
            TigerGait+=distance*2.75f;
        }
        public void TrackTiger(float dt)
        {
            if(!Tiger || TigerHidden || BossFilm>0 || Finished || Player.Rolling)return;
            V d=Ghost-Player.Position;
            float delta=(float)Math.Atan2(d.x,d.z)-Player.Yaw;
            delta=(float)Math.Atan2(Math.Sin(delta),Math.Cos(delta));
            if(Math.Abs(delta)>.34f)
                Player.Yaw+=Movement.Clamp(delta-.25f*Math.Sign(delta),-2.8f*dt,2.8f*dt);
        }
        void Vanish(bool pack)
        {
            FadeFrom=Ghost;
            showPack=pack;
            if(Ambushes++==0)LightLantern(false);
            Enter(ActionState.Vanish,VanishTime);
        }
        V Flank(V axis,float angle)
        {
            V p=Player.Position+axis.Turn(angle)*5.5f;
            // Confine the ambush to the open clearing, toward the centre at its edge.
            V offset=p-Den;
            return offset.Length>10?Den+offset.Unit*10:p;
        }
        void Emerge()
        {
            V home=Den-Player.Position;
            V axis=home.Length>6.6f?home.Unit:Player.Forward;
            if(!showPack)
            {
                Ghost=Flank(axis,Ambushes%4==0?-1.04f:1.04f);
                StartLeap();
                return;
            }
            // Only Ghost is a combat target. The two mirages share the same posed mesh.
            TrueSlot=choices.Next(3);
            Ghost=Flank(axis,(TrueSlot-1)*.76f);
            Lure=Flank(axis,((TrueSlot+1)%3-1)*.76f);
            SecondLure=Flank(axis,((TrueSlot+2)%3-1)*.76f);
            TigerLook=(Player.Position-Ghost).Unit;
            Calls++;
            Enter(ActionState.Mimic,ImageDuration);
        }
        void TickTiger(float dt)
        {
            V d=Player.Position-Ghost;
            if(State!=ActionState.Warning && d.Length>.01f)TigerLook=d.Unit;
            switch(State)
            {
                case ActionState.Pursuit:
                    if(Remaining>0 || d.Length>6.6f)
                    {
                        Stalk(dt,Player.Position-TigerLook*4.8f);
                        return;
                    }
                    Vanish(Enraged || Waves%2==0);
                    break;
                case ActionState.Vanish:
                    if(Remaining<=0)Emerge();
                    break;
                case ActionState.Mimic:
                    TigerGait+=dt*1.48f;
                    if(Remaining<=0)StartLeap();
                    break;
                case ActionState.Warning:
                    float progress=Movement.Clamp(1-Remaining/(Enraged?.33f:.43f),0,1);
                    TigerLeap=4*progress*(1-progress);
                    Ghost=launch+(landing-launch)*progress;
                    if(Remaining>0)return;
                    Enter(ActionState.Impact,.29f);
                    if((Player.Position-Center).Length>Radius)RegisterDodge(.55f,false);
                    else if(Player.Evading)RegisterDodge(.55f);
                    else
                    {
                        Hurt=.43f;
                        LastHurt=HardHit(Enraged?49:41);
                        Health=Math.Max(0,Health-LastHurt);
                        if(Health==0) Enter(ActionState.Fallen,0);
                    }
                    break;
                case ActionState.Impact:
                    if(Remaining>0)return;
                    if(Enraged && !followUp){followUp=true;Vanish(false);}
                    else {followUp=false;Enter(ActionState.Recovery,Enraged?.47f:.86f);}
                    break;
                case ActionState.Recovery:
                    if(Remaining==0)Enter(ActionState.Pursuit,Enraged?.27f:.72f);
                    break;
            }
        }
        void StartLeap()
        {
            Center=Player.Position;
            launch=Ghost;
            TigerLook=(Center-launch).Length<.01f?Player.Forward*(-1):(Center-launch).Unit;
            landing=Center-TigerLook*2.4f;
            Enter(ActionState.Warning,WarningLength);
        }
    }

    public sealed class ClawTrail : Shapes
    {
        public ClawTrail()
        {
            for(int j=0;j<7;j++)
            {
                V p=FerryQuests.Tracks+North*(1.08f*j)+Right*(j%2==0?.32f:-.32f)+Up*.042f;
                material=Fabric.Light;
                Oval(p,.17f,.016f,.137f,0xd48c54,8,3);
                for(int i=-2;i<=1;i++)
                {
                    float x=(i+.5f)*.122f;
                    V toe=p+Right*x-North*(.26f-Math.Abs(x)*.48f);
                    Oval(toe,.055f,.02f,.078f,0xffbb67,6,3);
                    Tri(toe-Right*.034f,toe+Right*.034f,toe-North*.177f,0xffe2ac);
                }
            }
        }
    }
}
