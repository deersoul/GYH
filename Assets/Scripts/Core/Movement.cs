using System;
using System.Runtime.CompilerServices;

namespace GYH
{
    // The deck, camera and both input adapters use metres with +Z forward.
    public struct V
    {
        public float x,y,z;
        [MethodImpl((MethodImplOptions)256)] public V(float x, float y, float z) { this.x=x; this.y=y; this.z=z; }
        [MethodImpl((MethodImplOptions)256)] public static V operator +(V a,V b) { return new V(a.x+b.x,a.y+b.y,a.z+b.z); }
        [MethodImpl((MethodImplOptions)256)] public static V operator -(V a,V b) { return new V(a.x-b.x,a.y-b.y,a.z-b.z); }
        [MethodImpl((MethodImplOptions)256)] public static V operator *(V a,float s) { return new V(a.x*s,a.y*s,a.z*s); }
        public float Length { [MethodImpl((MethodImplOptions)256)] get { return (float)Math.Sqrt(x*x+y*y+z*z); } }
        public V Unit { [MethodImpl((MethodImplOptions)256)] get { float d=Length; return d<.00001f ? new V() : this*(1/d); } }
        [MethodImpl((MethodImplOptions)256)] public static V Cross(V a,V b) { return new V(a.y*b.z-a.z*b.y,a.z*b.x-a.x*b.z,a.x*b.y-a.y*b.x); }
        [MethodImpl((MethodImplOptions)256)] public static float Dot(V a,V b) { return a.x*b.x+a.y*b.y+a.z*b.z; }
        public V Turn(float angle)
        {
            float c=(float)Math.Cos(angle), s=(float)Math.Sin(angle);
            return new V(c*x+s*z,y,c*z-s*x);
        }
    }

    public sealed class Movement
    {
        public const float Width=7, Depth=10, Radius=.45f;
        public const float RollSeconds=.54f, Recovery=.28f, RollMetres=3.15f;
        public const float Walk=2.25f, Run=4.6f;
        public static readonly V[] Crates = { new V(-5.1f,0,2), new V(5,0,-4), new V(4.7f,0,6) };
        public V Position = new V(0,0,-4);
        public bool TribunalHall,ArchiveShut,WolhaVillage,Garden;
        public bool WakeRing;
        public V WakeCentre;
        public const float WakeRadius=4.5f;
        public bool Beyond, Temple, TempleCleared, GateOpen;
        public bool Vale, BoundCourt, Slowed, Road, Riding, StationVisible;
        public bool OpenField, Willow, SurvivorVisible, ChildrenHome, PaperPath, BasinFight;
        public float Facing, Yaw, Pitch=.262f, Zoom=5.76f;
        public float Time, Stride, Travel, Speed;
        public float TrailTurn, TrailSpeed;
        public V LocalStep=NorthStep;
        static readonly V NorthStep=new V(0,0,1);
        float lastFacing;
        public float Cooldown { get; private set; }
        public bool Rolling { get { return Cooldown>Recovery; } }
        public float Phase { get { return Rolling ? 1-(Cooldown-Recovery)/RollSeconds : 0; } }
        public bool Evading { get { return Rolling && Phase<.76f; } }
        public V Forward { get { return new V(0,0,1).Turn(Yaw); } }
        // Tilt above the inn and ferry roof as the camera approaches from the river.
        float ViewPitch { get {
            V behind=Forward*(-Zoom);
            if(Garden)return Math.Max(Pitch,.84f*Clamp((Math.Abs(Position.x+behind.x)-DreamGarden.Edge(Position.z)+1)/3,0,1));
            if(WolhaVillage)
            {
                float edge=Clamp((Math.Abs(Position.x+behind.x)-7)/3,0,1);
                return Math.Max(Pitch,.98f*edge);
            }
            if(Beyond)
            {
                float edge=Clamp((Math.Abs(Position.x+behind.x)-(Position.z< -362?7.6f:5.7f))/2.4f,0,1);
                // Open the view toward the mirror while approaching the sealed archive.
                float court=TribunalHall && ArchiveShut?.24f:.46f;
                return Math.Max(Pitch,court+(.9f-court)*edge);
            }
            if(Temple && GateOpen && Position.z<=-277)
            {
                // Look over the temple wall when orbiting along the narrow river bank.
                float wall=Clamp((Position.z+behind.z+277)/3,0,1);
                float edge=Clamp((Math.Abs(Position.x+behind.x)-15.5f)/3,0,1);
                return Math.Max(Pitch,.86f*Math.Max(wall,edge));
            }
            if(Road || Temple)return Pitch;
            if(Vale)return Math.Max(Pitch,Hollow.RoofPitch(Position,behind));
            if(Willow)return Math.Max(Pitch,WillowBank.CameraPitch(Position,behind));
            if(OpenField && Position.z<-10)return Math.Max(Pitch,Riverbank.CameraPitch(Position,behind));
            float side=Clamp((Math.Abs(Position.x+behind.x)-7.3f)/3.4f,0,1);
            float boat=Clamp((Position.z+behind.z-10f)/3.5f,0,1);
            return Math.Max(Pitch,Math.Max(.96f*side,.84f*boat));
        } }
        // Place the focal point above the character on the camera's local up axis.
        // Its screen height stays fixed even at the closest zoom and highest pitch.
        public V Target { get {
            float lead=.133f*Zoom;
            float angle=ViewPitch;
            return Position+new V(0,.96f+lead*(float)Math.Cos(angle),0)+Forward*(lead*(float)Math.Sin(angle))
                   +new V(.121f*Zoom,0,0).Turn(Yaw);
        } }
        public V Eye { get {
            V eye=Target-Forward*(Zoom*(float)Math.Cos(ViewPitch))+new V(0,Zoom*(float)Math.Sin(ViewPitch),0);
            if(Garden){eye.z=Clamp(eye.z,-562.5f,-506);eye.x=Clamp(eye.x,-8.8f,8.8f);}
            if(WolhaVillage){eye.z=Math.Max(eye.z,-480.6f);eye.x=Clamp(eye.x,-10.3f,10.3f);}
            if(Beyond && Position.z< -342)
            {
                // Pull the orbit inside the eaves. The last pair of houses opens onto the wider court.
                // Keep the near plane on the arena side of the lamps and tiled eaves.
                float limit=TribunalHall?8.24f:8.26f+2.56f*Clamp((-eye.z-364)/2.1f,0,1);
                eye.x=Clamp(eye.x,-limit,limit);
                eye.z=Math.Max(eye.z,TribunalHall?-422.35f:-372.6f);
            }
            return eye;
        } }
        public static float Clamp(float a,float min,float max) { return Math.Max(min,Math.Min(max,a)); }
        public void Look(float x,float y,float wheel)
        {
            Yaw+=x; Pitch=Clamp(Pitch+y,.24f,.92f); Zoom=Clamp(Zoom-wheel,4.6f,8.2f);
        }

        // Integrate a smooth distance curve rather than accumulating a speed per frame.
        // Lead with the push-off and spend a little longer finding footing.
        public static float RollProgress(float p) { return p+.22f*p*(1-p); }
        static float Curve(float p) { p=RollProgress(p); return p*p*(3-2*p); }
        public void Tick(float dt,float horizontal,float vertical,bool walk,bool roll,V? aim=null)
        {
            V wish=new V(horizontal,0,vertical).Turn(Yaw);
            float strength=Math.Min(1,wish.Length)*(Slowed?.48f:1);
            V direction=wish.Unit;
            if (roll && Cooldown<=0)
            {
                if (strength>.05f) Facing=(float)Math.Atan2(direction.x,direction.z);
                Cooldown=RollSeconds+Recovery;
            }
            while (dt>0)
            {
                float step=Math.Min(1f/120,dt);
                dt-=step; Time+=step;
                float p=Phase;
                bool active=Rolling;
                Cooldown=Math.Max(0,Cooldown-step);
                V old=Position;
                if (active)
                {
                    float end=Rolling ? Phase : 1;
                    Move(new V(0,0,RollMetres*(Curve(end)-Curve(p))).Turn(Facing));
                }
                else
                {
                    V target=aim ?? direction;
                    if(target.Length>.05f)
                    {
                        float delta=(float)Math.Atan2(target.x,target.z)-Facing;
                        Facing+=(float)Math.Atan2(Math.Sin(delta),Math.Cos(delta))*Math.Min(1,step*23);
                    }
                    if(strength>.05f)
                    {
                        Move(direction*(strength*(walk ? Walk : Run)*step));
                        LocalStep+=(direction.Turn(-Facing)-LocalStep)*Math.Min(1,step*17);
                    }
                }
                float dist=(Position-old).Length;
                Travel+=dist;
                if(!active) Stride+=dist*(walk?4.5f:3.55f);
                Speed+=((active?0:dist/step)-Speed)*Math.Min(1,step*20);
                float turn=Facing-lastFacing;
                TrailTurn=Clamp(TrailTurn+(float)Math.Atan2(Math.Sin(turn),Math.Cos(turn)),-1.25f,1.25f)*(1-step*5);
                TrailSpeed+=(Speed/Run-TrailSpeed)*step*6;
                lastFacing=Facing;
            }
        }
        void Move(V delta)
        {
            V next=Position+delta;
            if(WakeRing)
            {
                V d=next-WakeCentre;
                // Keep the mast and the covered cabin behind the edge of the light.
                d.z=Math.Min(.76f,d.z);
                Position=WakeCentre+(d.Length>WakeRadius?d.Unit*WakeRadius:d);
                return;
            }
            if(Garden){Position=DreamGarden.Walk(next,BoundCourt);return;}
            if(WolhaVillage){Position=Wolha.Walk(next,BoundCourt);return;}
            if(TribunalHall){Position=Tribunal.Walk(next,ArchiveShut,BoundCourt);return;}
            if(Beyond){Position=NightRiver.Walk(Position,next);return;}
            if(Temple){Position=Ruins.Walk(Position,next,BoundCourt,TempleCleared,GateOpen);return;}
            if(Road){Position=Yucheon.Walk(next,Riding,StationVisible);return;}
            if(Vale)
            {
                V offsetVale=next-MistVale.Court;
                Position=BoundCourt && offsetVale.Length>5.35f?MistVale.Court+offsetVale.Unit*5.35f:MistVale.Slide(Position,next);
                return;
            }
            if(BasinFight)
            {
                V offset=next-Encounter.Basin;
                Position=offset.Length>5.35f?Encounter.Basin+offset.Unit*5.35f:next;
                return;
            }
            if(Willow){Position=WillowBank.Slide(Position,next,SurvivorVisible,ChildrenHome,PaperPath);return;}
            // Slide along the visible crate sides. Small fixed substeps prevent tunnelling.
            foreach(V c in Crates)
            {
                float pad=.62f+Radius;
                if(Math.Abs(next.x-c.x)<pad && Math.Abs(next.z-c.z)<pad)
                {
                    if(Math.Abs(Position.x-c.x)>=pad-.00001f) next.x=Position.x;
                    else next.z=Position.z;
                }
            }
            if(OpenField){Position=Riverbank.Slide(Position,next);return;}
            next.x=Clamp(next.x,-Width+Radius,Width-Radius);
            next.z=Clamp(next.z,-Depth+Radius,Depth-Radius);
            Position=next;
        }
    }
}
