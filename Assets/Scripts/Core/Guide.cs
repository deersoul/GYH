using System;
using System.Runtime.CompilerServices;

namespace GYH
{
    // Local coordinates: +Z is the guide's gaze, +X her casting side.
    public sealed partial class Guide : Shapes
    {
        const int Hair=0x211a24, Red=0xcc2230, Blue=0x172b53, Gold=0xf7c16e, Skin=0xffc6a1;
        public V Lantern {get;private set;}
        public V Face {get;private set;}
        public V CollarAnchor {get;private set;}
        int garmentStart;
        public V CollarUp {get;private set;}
        public V CollarForward {get;private set;}
        public V Fingertip {get;private set;}
        public V[] Smooth=new V[4096];
        public float LongestArmError {get;private set;}

        [MethodImpl((MethodImplOptions)256)] static float Sat(float t) { return t>1?1:t<0?0:t; }
        [MethodImpl((MethodImplOptions)256)] static float Ease(float t) { t=Sat(t); return t*t*(3-2*t); }
        static float Pulse(float age,float peak,float hold,float end)
        {
            return Ease(age/peak)*(1-Ease((age-hold)/(end-hold)));
        }
        [MethodImpl((MethodImplOptions)256)] static V Lerp(V a,V b,float f) {return new V(a.x+(b.x-a.x)*f,a.y+(b.y-a.y)*f,a.z+(b.z-a.z)*f);}
        static V Bend(V a,float angle)
        {
            float c=Cos(angle),s=Sin(angle);
            return new V(a.x,a.y*c-a.z*s,a.y*s+a.z*c);
        }
        static V Bezier(V a,V b,V c,float f)
        {
            return Lerp(Lerp(a,b,f),Lerp(b,c,f),f);
        }
        // Each surface uses shared grid normals at coincident corners, even at UV seams.
        const int Pitch=129;
        readonly V[] grid=new V[Pitch*56], norms=new V[Pitch*56];
        void SurfaceGrid(int cols,int rows,int tone,Fabric fabric,int tiles=1,bool closed=true,bool portrait=false)
        {
            int need=Count+cols*rows*6;
            if(Smooth.Length<need) Array.Resize(ref Smooth,Math.Max(need,Smooth.Length*2));
            for(int y=0;y<=rows;y++)
            for(int x=0;x<=cols;x++)
            {
                int k=y*Pitch+x;
                V dx=grid[k+(x==cols?(closed?1-cols:0):1)]-grid[k+(x==0?(closed?cols-1:0):-1)];
                V dy=grid[k+(y==rows?0:Pitch)]-grid[k-(y==0?0:Pitch)];
                float nx=dx.y*dy.z-dx.z*dy.y,ny=dx.z*dy.x-dx.x*dy.z,nz=dx.x*dy.y-dx.y*dy.x;
                float len=(float)Math.Sqrt(nx*nx+ny*ny+nz*nz);
                float inv=len<.00001f?0:1/len;
                norms[k]=new V(nx*inv,ny*inv,nz*inv);
            }
            int period=cols/tiles;
            for(int y=0;y<rows;y++)
            for(int x=0;x<cols;x++)
            {
                int k=y*Pitch+x,i=Count;
                float u=(x%period)/(float)period;
                Patch(grid[k],grid[k+1],grid[k+Pitch+1],grid[k+Pitch],tone,fabric,
                    u,y/(float)rows,u+1f/period,(y+1f)/rows);
                Smooth[i]=Smooth[i+3]=norms[k];
                Smooth[i+1]=norms[k+1];
                Smooth[i+2]=Smooth[i+4]=norms[k+Pitch+1];
                Smooth[i+5]=norms[k+Pitch];
                if(portrait)
                {
                    for(int j=i;j<i+6;j++)
                        Surface[j]=new V(.5f-Points[j].x/(Webtoon?.206f:.204f),.6f+Points[j].y/(Webtoon?.203f:.192f),
                            (float)fabric+.25f*Ease((Points[j].z-.004f)/.053f));
                }
            }
        }
        struct Motion
        {
            public float time,run,step,tuck,lean,reach,draw,stance,twist,turn,impact,trail;
            public float bloom,lift,cut,snap,land;
            public V hip,waist,neck,head,direction;
        }
        Motion Animate(Movement m,Encounter combat)
        {
            Motion a=new Motion();
            a.time=m.Time;
            float phase=m.Phase;
            a.tuck=Pulse(phase,.184f,.705f,.965f);
            a.land=Pulse(phase-.69f,.165f,.19f,.31f);
            a.run=Sat(m.Speed/Movement.Run)*(1-a.tuck);
            a.step=Sin(m.Stride)*a.run;
            a.direction=m.LocalStep;
            float age=combat==null?1:Math.Min(combat.SkillAge,Encounter.CastPeriod-combat.CastDelay);
            float free=1-a.tuck;
            // Choose the newest cast. Each follow-through yields to movement or a roll.
            bool skill=combat!=null && age==combat.SkillAge;
            if(skill && age==combat.BrandAge)
            {
                a.lift=Pulse(age,.104f,.112f,.212f)*free;
                a.cut=Pulse(age-.11f,.098f,.235f,.46f)*free;
                a.draw=a.lift;
                a.reach=.82f*a.cut;
            }
            else if(skill)
            {
                a.bloom=Pulse(age,.138f,.252f,.47f)*free;
                a.reach=.46f*a.bloom;
            }
            else
            {
                a.draw=Pulse(age,.058f,.072f,.135f)*free;
                a.reach=Pulse(age-.061f,.073f,.177f,.45f)*free;
                a.snap=Pulse(age-.129f,.064f,.082f,.234f)*free;
            }
            a.stance=(combat==null?0:combat.Stance)*free;
            a.impact=combat==null?0:Pulse(.43f-combat.Hurt,.065f,.106f,.43f)*free;
            a.turn=m.TrailTurn*free;
            a.trail=m.TrailSpeed*free;
            a.twist=.23f*a.step+.38f*a.draw-.89f*a.reach-.17f*a.stance+.22f*a.impact+.39f*a.bloom+.15f*a.snap-.14f*a.cut;
            a.lean=.13f*a.run+.14f*a.reach-.074f*a.draw-.23f*a.impact+.62f*a.tuck+.14f*a.land+.092f*a.cut-.105f*a.bloom-.058f*a.snap;
            float breath=.006f*Sin(a.time*2.37f);
            float drop=.054f*a.run*Cos(m.Stride)*Cos(m.Stride)+.085f*a.stance+.055f*a.reach+.049f*a.impact+.074f*a.bloom+.045f*a.cut+.066f*a.land;
            a.hip=new V(.026f*a.step-.034f*a.reach,.907f-drop+.026f*a.tuck,.039f*a.reach);
            a.waist=a.hip+Bend(Up*.282f,a.lean*.52f);
            a.neck=a.waist+Bend(Up*(.271f+breath),a.lean)+Right*(.034f*a.reach);
            a.head=a.neck+Bend(Up*.168f,a.lean*.7f+.94f*a.tuck)+North*.016f;
            return a;
        }
        // Two-link inverse kinematics. Keep the bend in the pole plane when reaching.
        static V Joint(V root,ref V end,V pole,float upper,float lower)
        {
            V axis=(end-root).Unit;
            float d=Movement.Clamp((end-root).Length,Math.Abs(upper-lower)+.008f,upper+lower-.002f);
            end=root+axis*d;
            float x=(d*d+upper*upper-lower*lower)/(2*d);
            V bend=(pole-axis*V.Dot(axis,pole)).Unit;
            return root+axis*x+bend*(float)Math.Sqrt(Math.Max(0,upper*upper-x*x));
        }
        void Leg(Motion a,int s,float gait)
        {
            float swing=Math.Max(0,s*Cos(gait))*a.run;
            float plant=s*a.stance*(1-a.run);
            V root=a.hip+Right*(s*.088f);
            V ankle=new V(s*(.134f+.041f*a.run)+plant*.268f+.141f*s*a.step*a.direction.x,
                .087f+.237f*swing*swing,.354f*s*a.step*a.direction.z+.128f*plant);
            ankle=Lerp(ankle,a.hip+new V(s*.122f,-.295f,.339f),a.tuck);
            V knee=Joint(root,ref ankle,North+Right*(.23f*s),.453f,.434f);
            legs[s+1]=new Capsule(root,knee,.106f);
            legs[s+2]=new Capsule(knee,ankle,.087f);
            material=Fabric.Silk;
            Tube(root,knee,.092f,.071f,Blue,12);
            Tube(knee,ankle,.065f,.039f,0xf3e4cb,12);
            Oval(ankle,.044f,.05f,.046f,0xf3e4cb,12,6);
            float yaw=s*(.16f+.46f*a.stance);
            int first=Count;
            material=Fabric.Hair;
            Oval(new V(0,-.041f,.042f),.049f,.039f,.122f,0x1a1324,18,8);
            Oval(new V(0,-.029f,.135f),.043f,.026f,.048f,0x211629,14,6);
            material=Fabric.Metal;
            Tube(new V(0,-.025f,.145f),new V(0,-.008f,.184f),.017f,.002f,Gold);
            for(int i=first;i<Count;i++) Points[i]=ankle+Bend(Points[i],.63f*swing+.46f*a.tuck).Turn(yaw);
        }
        static V TransformVector(V v,float c,float sn,float cy,float sy,float cb,float sb)
        {
            float y=v.y*c-v.z*sn,z=v.y*sn+v.z*c;
            float x=v.x*cb-y*sb;
            return new V(x*cy+z*sy,y*cb+v.x*sb,z*cy-x*sy);
        }
        internal long HairTicks, ClothTicks, BattleTicks;
        // The standalone CPU renderer and geometry tests still use world space.
        // Unity can transform just the body in the vertex shader instead.
        internal bool LocalBody {get;set;}
        internal int BodyCount;
        internal V BodyOrigin, BodyRight, BodyUp, BodyNorth;
        public void Pose(Movement m,Encounter combat=null)
        {
            Array.Clear(Smooth,0,Math.Min(Count,Smooth.Length));
            Count=0;
            LongestArmError=0;
            Motion a=Animate(m,combat);
            Expression(a,combat);

            float p=m.Phase,rot=2*Pi*Ease((Movement.RollProgress(p)-.037f)/.902f);
            long begin=System.Diagnostics.Stopwatch.GetTimestamp();
            BeginDrape(m,rot);
            for(int s=-1;s<=1;s+=2) Leg(a,s,m.Stride);
            garmentStart=Count;
            Chima(a);
            JacketStart=Count;
            Jacket(a);
            JacketEnd=Count;
            WaistOrnaments(a);
            for(int s=-1;s<=1;s+=2) Arm(a,s);
            ClothTicks=System.Diagnostics.Stopwatch.GetTimestamp()-begin;
            Head(a);
            float c=Cos(rot),sn=Sin(rot),cy=Cos(m.Facing),sy=Sin(m.Facing);
            float bank=.31f*a.tuck*Cos(p*Pi)-.08f*a.land;
            V pivot=Up*(.86f+.1f*a.tuck)+North*(.31f*a.tuck);
            float low=100,cb=Cos(bank),sb=Sin(bank);
            BodyCount=Count;
            if(LocalBody)
            {
                BodyRight=TransformVector(Right,c,sn,cy,sy,cb,sb);
                BodyUp=TransformVector(Up,c,sn,cy,sy,cb,sb);
                BodyNorth=TransformVector(North,c,sn,cy,sy,cb,sb);
                for(int i=0;i<Count;i++)
                {
                    float height=((Points[i].y-pivot.y)*c-(Points[i].z-pivot.z)*sn)*cb+Points[i].x*sb;
                    if(height<low)low=height;
                }
            }
            else for(int i=0;i<Count;i++)
            {
                float x=Points[i].x,y=Points[i].y-pivot.y,z=Points[i].z-pivot.z;
                float ry=y*c-z*sn,rz=y*sn+z*c,rx=x*cb-ry*sb;
                Points[i].x=rx*cy+rz*sy;
                Points[i].y=ry*cb+x*sb;
                Points[i].z=rz*cy-rx*sy;
                if(i<Smooth.Length)
                {
                    x=Smooth[i].x;y=Smooth[i].y;z=Smooth[i].z;
                    ry=y*c-z*sn;rz=y*sn+z*c;rx=x*cb-ry*sb;
                    Smooth[i].x=rx*cy+rz*sy;
                    Smooth[i].y=ry*cb+x*sb;
                    Smooth[i].z=rz*cy-rx*sy;
                }
                if(Points[i].y<low)low=Points[i].y;
            }
            V offset=m.Position+Up*(.009f-low+.041f*Sin(Pi*p));
            HeadForward=TransformVector(HeadForward,c,sn,cy,sy,cb,sb);
            HeadUp=TransformVector(HeadUp,c,sn,cy,sy,cb,sb);
            CollarAnchor=offset+TransformVector(a.neck-pivot,c,sn,cy,sy,cb,sb);
            CollarUp=TransformVector(Up,c,sn,cy,sy,cb,sb);
            CollarForward=TransformVector(North,c,sn,cy,sy,cb,sb);
            Face=offset+TransformVector(a.head-pivot,c,sn,cy,sy,cb,sb);
            Grip=offset+TransformVector(Grip-pivot,c,sn,cy,sy,cb,sb);
            Palm=offset+TransformVector(Palm-pivot,c,sn,cy,sy,cb,sb);
            Lantern=offset+TransformVector(Lantern-pivot,c,sn,cy,sy,cb,sb);
            Fingertip=offset+TransformVector(Fingertip-pivot,c,sn,cy,sy,cb,sb);
            if(LocalBody)BodyOrigin=offset-TransformVector(pivot,c,sn,cy,sy,cb,sb);
            else for(int i=0;i<Count;i++)
            {
                Points[i].x+=offset.x;
                Points[i].y+=offset.y;
                Points[i].z+=offset.z;
            }
            if(combat!=null && combat.Hurt>.1f)
                for(int i=0;i<Count;i++) Colors[i]=Mix(Colors[i],0xff452b,combat.Hurt);
            material=Fabric.Light;
            for(int i=0;i<74;i++)
            {
                V pos=new V(Sin(73*i+a.time*.47f)*6.6f,1.14f+Sin(i*5+a.time)*.96f,Cos(i*77+a.time*.2f)*9.6f);
                float r=.011f+.007f*Sin(i+a.time*3);
                Oval(pos,r,r,r,0xffdc77,4,2);
            }
            begin=System.Diagnostics.Stopwatch.GetTimestamp();
            if(combat!=null) DrawBattle(combat);
            BattleTicks=System.Diagnostics.Stopwatch.GetTimestamp()-begin;
            if(Smooth.Length<Count)Array.Resize(ref Smooth,Points.Length);
        }
    }
}


