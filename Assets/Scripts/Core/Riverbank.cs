using System;

namespace GYH
{
    // World metres, in the same frame as the fighting deck. All three paths
    // through the hamlet share one walkable bank and a six-metre pier entrance.
    public static class Riverbank
    {
        public const float Edge=30, South=-98;
        public static readonly V[] Dummies={
            new V(3.4f,0,-26.5f),new V(5.6f,0,-27),new V(7.8f,0,-26.5f)};
        public static readonly V PracticeSpot=new V(5.6f,0,-24.3f);
        public static readonly V[] Houses={
            new V(-10.5f,0,-21),new V(-20,0,-31),new V(20,0,-27),
            new V(10,0,-43),new V(-13,0,-45),new V(26,0,-42),
            new V(-14,0,-58),new V(14,0,-58),new V(-21,0,-70),new V(21,0,-70)};
        public static readonly V[] Pines={
            new V(-15,0,-16),new V(8,0,-15),new V(-25,0,-20),new V(-6,0,-27),
            new V(14,0,-28),new V(24,0,-18), new V(-10,0,-38),new V(-17,0,-38),
            new V(2,0,-49), new V(17,0,-47),new V(2,0,-32),new V(-26,0,-43),
            new V(-26,0,-49),new V(24,0,-34),new V(21,0,-48),new V(-4,0,-47),
            new V(-6,0,-52),new V(6,0,-52),new V(-11,0,-64),new V(11,0,-64),
            new V(-5,0,-73),new V(5,0,-73),new V(-24,0,-55),new V(24,0,-55),
            new V(-7,0,-78),new V(7,0,-78),new V(10,0,-83),new V(-10,0,-83),
            new V(11,0,-89),new V(-11,0,-89),new V(9,0,-94),new V(-9,0,-94),
            new V(-5,0,-96),new V(5,0,-96)};
        public static readonly V[] Lamps={
            new V(-3.08f,0,-12),new V(3.08f,0,-12),new V(-8.14f,0,-24.33f),
            new V(2.05f,0,-24.45f),new V(13,0,-19),new V(-14,0,-30),
            new V(-4.3f,0,-35),new V(7,0,-37),new V(18,0,-37),new V(-21,0,-41),
            new V(-2.8f,0,-47),new V(3,0,-57),new V(-3,0,-57),
            new V(-11.1f,0,-66.2f),new V(11.1f,0,-66.2f),
            new V(-3.6f,0,-76),new V(3.6f,0,-76),new V(-7,0,-92),new V(7,0,-92)};
        public static float Bank(float x)
        {
            float v=Math.Abs(x)-3.46f;
            return -9.98f-Movement.Clamp(v*.29f,0,1)*(3.7f+1.45f*(float)Math.Sin(x*.28f));
        }
        public static bool OnGround(float x,float z)
        {
            float r=Movement.Radius;
            if(x>Edge-r)
                return x<=109 && (x>=34?z>=-80 && z<=-22:Math.Abs(z+36)<=2.1f);
            if(Math.Abs(x)>Edge-r || z<South+r || z>Movement.Depth-r)return false;
            if(Math.Abs(x)<3.46f-r)return true;
            if(z>=-Movement.Depth+r)return Math.Abs(x)<=Movement.Width-r;
            return z<=Bank(x)-r;
        }
        static bool Blocked(V p)
        {
            if(!OnGround(p.x,p.z))return true;
            if(p.z>-10)return false;
            if(Math.Abs(p.z-FerryQuests.Pass.z)<.76f && Math.Abs(Math.Abs(p.x)-2.14f)<.69f)return true;
            if(Math.Abs(p.z-FerryQuests.BlueShrine.z)<1.38f &&
               Math.Abs(Math.Abs(p.x)-FerryQuests.BlueShrine.x)<1.82f)return true;
            if(Math.Abs(p.x-NightMarket.Stall.x)<2.27f && Math.Abs(p.z-NightMarket.Stall.z)<1.11f)return true;
            if(Math.Abs(p.x-Tuho.Center.x)<2.26f && Math.Abs(p.z-Tuho.Center.z)<.71f)return true;
            foreach(V dummy in Dummies)if(Dist2(p,dummy)<.46f)return true;
            foreach(V h in Houses)
            {
                float d=(h.x<0?1:-1)*(p.x-h.x);
                if(d> -4.95f && d<1.3f && Math.Abs(p.z-h.z)<4.27f)return true;
            }
            foreach(V tree in Pines)if(Dist2(p,tree)<.81f)return true;
            foreach(V lamp in Lamps)if(Dist2(p,lamp)<.34f)return true;
            if(Dist2(p,FerryQuests.Yeoni)<.81f)return true;
            if(Dist2(p,FerryQuests.Inn)<.85f)return true;
            if(Math.Abs(p.x-FerryQuests.Inn.x)<.74f && Math.Abs(p.z-FerryQuests.Inn.z-.88f)<.86f)return true;
            return false;
        }
        static float Dist2(V a,V b){float x=a.x-b.x,z=a.z-b.z;return x*x+z*z;}
        public static V Slide(V old,V next)
        {
            if(Blocked(new V(next.x,0,old.z)))next.x=old.x;
            if(Blocked(next))next.z=old.z;
            return next;
        }
        public static float CameraPitch(V origin,V behind)
        {
            // Lift the orbit as it crosses a roof or passes through a pine.
            V stall=NightMarket.Stall-origin;
            V gap=stall-behind*Movement.Clamp(V.Dot(stall,behind)/V.Dot(behind,behind),0,1);
            float pitch=Movement.Clamp(1-Math.Max(Math.Abs(gap.x)-2.06f,Math.Abs(gap.z)-1.14f)/1.15f,0,1)*1.07f;
            foreach(V h in Houses)
            {
                V centre=h+new V(h.x<0?-2:2,0,0);
                V d=centre-origin;
                float t=Movement.Clamp(V.Dot(d,behind)/V.Dot(behind,behind),0,1);
                V p=d-behind*t;
                float edge=Math.Max(Math.Abs(p.x)-3.1f,Math.Abs(p.z)-4.2f);
                pitch=Math.Max(pitch,Movement.Clamp(1-edge/1.6f,0,1)*1.03f);
            }
            return pitch;
        }
    }
}
