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
        public bool Enraged {get {return Tiger && Spirit<=TigerHealth/2;}}
        public int Calls {get;private set;}
        V launch,landing;
        public static Encounter Forest(int xp,V start,int hp)
        {
            var f=new Encounter(false,xp);
            f.Tiger=true;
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
        // The lure is harmless. Only the red warning locks a landing point.
        void Stalk(float dt,V aim)
        {
            V step=aim-Ghost;
            float distance=Math.Min(step.Length,dt*(Enraged?5.4f:4.05f));
            Ghost+=step.Unit*distance;
            TigerGait+=distance*2.75f;
        }
        // Keep the player in view when a side roll takes the tiger behind the camera.
        // Leave a dead zone so the camera is still when both characters are visible.
        public void TrackTiger(float dt)
        {
            if(!Tiger || TigerHidden || Finished || Player.Rolling)return;
            V d=Ghost-Player.Position;
            float delta=(float)Math.Atan2(d.x,d.z)-Player.Yaw;
            delta=(float)Math.Atan2(Math.Sin(delta),Math.Cos(delta));
            if(Math.Abs(delta)>.34f)
                Player.Yaw+=Movement.Clamp(delta-.25f*Math.Sign(delta),-2.8f*dt,2.8f*dt);
        }
        void TickTiger(float dt)
        {
            V d=Player.Position-Ghost;
            if(State!=ActionState.Warning && d.Length>.01f)TigerLook=d.Unit;
            if(State!=ActionState.Warning && d.Length<2.4f && !Player.Rolling)
                Ghost=Ghost-TigerLook*Math.Min(dt*8,2.4f-d.Length);
            V side=new V(TigerLook.z,0,-TigerLook.x)*(Waves%2==0?1:-1);
            switch(State)
            {
                case ActionState.Pursuit:
                    if(Remaining>0 || d.Length>6.2f)
                    {
                        Stalk(dt,Player.Position-TigerLook*4.8f+side*1.35f);
                        return;
                    }
                    if(Enraged || Waves%2==0)
                    {
                        Lure=Player.Position+side*2.35f;
                        Calls++;
                        Enter(ActionState.Mimic,MimicDuration);
                        return;
                    }
                    StartLeap();
                    break;
                case ActionState.Mimic:
                    Stalk(dt,Player.Position-TigerLook*4.1f+side*1.05f);
                    if(Remaining==0)StartLeap();
                    break;
                case ActionState.Warning:
                    float progress=Movement.Clamp(1-Remaining/.41f,0,1);
                    TigerLeap=4*progress*(1-progress);
                    Ghost=launch+(landing-launch)*progress;
                    if(Remaining>0)return;
                    Enter(ActionState.Impact,.29f);
                    if((Player.Position-Center).Length>Radius || Player.Evading)
                    {
                        RegisterDodge(.55f,(Player.Position-Center).Length<=Radius);
                    }
                    else
                    {
                        Hurt=.43f;
                        LastHurt=Enraged?49:41;
                        LastHurt=HardHit(LastHurt);
                        Health=Math.Max(0,Health-LastHurt);
                        if(Health==0)Enter(ActionState.Fallen,0);
                    }
                    break;
                case ActionState.Impact:
                    if(Remaining==0)Enter(ActionState.Recovery,Enraged?.51f:.86f);
                    break;
                case ActionState.Recovery:
                    if(Remaining==0)Enter(ActionState.Pursuit,Enraged?.54f:.92f);
                    break;
            }
        }
        void StartLeap()
        {
            Center=Player.Position;
            launch=Ghost;
            landing=Center-TigerLook*2.4f;
            Enter(ActionState.Warning,WarningTime);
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
