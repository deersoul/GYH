using System;

namespace GYH
{
    public sealed partial class Encounter
    {
        public static readonly V Gate=new V(30,0,-36);
        public static readonly V[] Lairs={new V(40,0,-36),new V(44,0,-32),new V(54,0,-42),new V(58,0,-38)};
        public const float Sight=6.5f, Leash=12, Respawn=25;
        public const int WildHp=58;
        public bool Roaming {get;private set;}
        public int Pursuers {get;private set;}
        public int FieldKills {get;private set;}
        public enum Temper { Watch, Chase, Return }
        public sealed partial class Drowned
        {
            public Temper Temperament;
        }
        public static readonly V[] Causeway={new V(-1.48f,0,65),new V(1.73f,0,73),new V(-1.17f,0,82)};
        public V[] FieldHomes {get{return Player.Willow?Causeway:Lairs;}}
        int FieldHealth {get{return Player.Willow?124:WildHp;}}
        Drowned[] pack,bankPack,willowPack;
        static readonly Drowned[] emptyPack=new Drowned[0];
        void FieldBoundary(float fieldElapsed)
        {
            V p=Player.Position;
            bool inside=Player.Willow?p.z>59 && p.z<89: (p.x>=30 || (p.x>25 && Math.Abs(p.z-Gate.z)<3));
            if(!Roaming)pack=Player.Willow?willowPack:bankPack;
            if(!Roaming && !inside && pack!=null)
            {
                foreach(var m in pack)if(m.Hp<=0)m.DeathAge+=fieldElapsed;
            }
            if(inside==Roaming)return;
            Roaming=inside;
            for(int i=0;i<Charms.Length;i++)Charms[i].Live=false;
            counterArmed=queuedCharm=false;perfectAt=-10;ImpactCount=0;
            BurnsLeft=0;BurnAge=BrandAge=LotusAge=HitAge=10;
            Pursuers=Alive=0;
            Spirit=inside?0:MaxSpirit;
            State=inside?ActionState.Skirmish:ActionState.Waiting;
            if(!inside)
            {
                foreach(var m in pack)if(m.Hp>0){ResetSpirit(m);m.Hp=FieldHealth;}
                Mobs=emptyPack;
                return;
            }
            if(pack==null)
            {
                pack=new Drowned[FieldHomes.Length];
                if(Player.Willow)willowPack=pack;else bankPack=pack;
                for(int i=0;i<pack.Length;i++)pack[i]=new Drowned(FieldHomes[i].x,FieldHomes[i].z,.45f){Hp=FieldHealth};
            }
            Mobs=pack;
            for(int i=0;i<pack.Length;i++)
            {
                var m=pack[i];
                m.Position=FieldHomes[i];
                if(m.Hp>0)Alive++;
            }
        }
        static void ResetSpirit(Drowned m)
        {
            m.Temperament=Temper.Watch;
            m.Hp=WildHp;
            m.Warning=m.Splash=m.Flash=0;
            m.Ready=.44f;
        }
        void TickField(float dt)
        {
            Pursuers=0;
            for(int i=0;i<Mobs.Length && !Finished;i++)
            {
                var m=Mobs[i];
                V home=FieldHomes[i],d=Player.Position-m.Position;
                float distance=d.Length;
                if(m.Hp<=0)
                {
                    m.DeathAge+=dt;
                    if(m.DeathAge>=Respawn && (Player.Position-home).Length>Sight)
                    {
                        ResetSpirit(m);m.Hp=FieldHealth;m.DeathAge=0;m.Position=home;Alive++;
                    }
                    continue;
                }
                m.Flash=Cool(m.Flash,dt);m.Splash=Cool(m.Splash,dt);
                if(m.Temperament==Temper.Watch && distance<=Sight && (Player.Willow || Player.Position.x>=34))
                    m.Temperament=Temper.Chase;
                if(m.Temperament==Temper.Chase && (!Player.Willow && Player.Position.x<34 || (Player.Position-home).Length>Leash || distance>Leash))
                {
                    m.Temperament=Temper.Return;
                    m.Warning=m.Splash=0;
                    if(BrandTarget==i)
                    {
                        counterArmed=queuedCharm=false;
                        perfectAt=-10;
                        BurnsLeft=0;BurnAge=10;
                    }
                    for(int j=0;j<Charms.Length;j++)if(Charms[j].Target==i)Charms[j].Live=false;
                }
                if(m.Temperament==Temper.Return)
                {
                    V toHome=home-m.Position;
                    if(toHome.Length<dt*4.1f){m.Position=home;ResetSpirit(m);m.Hp=FieldHealth;}
                    else m.Position+=toHome.Unit*(dt*4.1f);
                    continue;
                }
                if(m.Temperament!=Temper.Chase)continue;
                Pursuers++;
                if(m.Warning>0)
                {
                    m.Warning=Cool(m.Warning,dt);
                    if(m.Warning==0)
                    {
                        m.Splash=.26f;m.Ready=1.04f;
                        if((Player.Position-m.Strike).Length<=Drowned.Reach)ReceiveStrike(Player.Willow?23:13);
                    }
                    continue;
                }
                m.Ready=Cool(m.Ready,dt);
                if(distance<=1.41f && m.Ready<=0){m.Warning=Drowned.Windup;m.Strike=Player.Position;continue;}
                V move=distance>1.15f?d.Unit*3.81f:new V();
                for(int j=0;j<Mobs.Length;j++)
                {
                    if(i==j || Mobs[j].Hp==0)continue;
                    V gap=m.Position-Mobs[j].Position;
                    if(gap.Length<1.21f)move+=gap.Unit*((1.21f-gap.Length)*4);
                }
                m.Position+=move*dt;
            }
        }
    }

    public sealed partial class Ferry
    {
        void EastMeadow()
        {
            // The main bank mesh ends at x=36. Keep the gate flush with it.
            for(int i=0;i<66;i++)
            {
                float x=36+i*.5f;
                Meadow(new V(x,0,-20),new V(x+.5f,0,-20),North*(-52));
            }
            for(int i=0;i<74;i++)
            {
                V p=i<18?new V(69,0,-20-i*1.86f):new V(32+(i-18)/2*1.35f,0,i%2==0?-20:-52);
                material=Fabric.Granite;
                Oval(p-Up*.73f,2.1f,Rand(1.51f,2.56f),2.1f,0x55596a,7,4);
                if(i%3==0)PineTree(p,Rand(5.7f,10.5f));
            }
            for(int i=0;i<850;i++)
            {
                V p=new V(Rand(31,68),0,Rand(-50,-22));
                if(Math.Abs(p.z+36+Sin(p.x*.28f)*1.5f)>1.53f)Grass(p,i);
            }
            for(int i=-1;i<=1;i+=2)
            {
                V p=Encounter.Gate+North*(i*2.6f);
                material=Fabric.Wood;
                Tube(p,p+Up*3.45f,.156f,.12f,Timber,10);
                Lamp(p+Up*2.52f-Right*.27f,.76f);
                Tassel(p+Up*2.19f-Right*.27f,.85f);
                for(int j=0;j<6;j++)
                {
                    V post=Encounter.Gate+new V(5.1f+j*5.36f,0,i*12.3f);
                    material=Fabric.Granite;
                    Tube(post,post+Up*1.27f,.099f,.119f,0x635f69);
                    Lamp(post+Up*1.52f,.54f);
                }
            }
            material=Fabric.Wood;
            Box(Encounter.Gate+Up*3.18f,.31f,.22f,6.32f,0x8b3924);
        }
    }
}
