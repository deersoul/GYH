using System;

namespace GYH
{
    public enum NameStep { Offer, Search, Shade, Restore, Report, Complete }
    public static class StillTown
    {
        public static readonly V Seoyul=new V(-1.62f,0,-345.65f), Square=new V(0,0,-365);
        public static readonly V[] Plates={new V(-5.36f,0,-351),new V(5.5f,0,-355.7f),new V(-1.1f,0,-359.2f)};
        public static readonly V[] Owners={new V(4.8f,0,-349.4f),new V(-4.7f,0,-355.6f),new V(1.84f,0,-346.3f)};
        public static readonly string[] Names={"길재","초희","금례"};
        public static readonly string[] Places={"장독대","우물가","버드나무"};
        public static V Walk(V old,V p)
        {
            p.z=Movement.Clamp(p.z,-371,-324.8f);
            if(old.z<=-330 && p.z> -330 && Math.Abs(p.x)>1.32f)p.z=-330;
            bool gate=p.z<=-341 && p.z> -344;
            float edge=p.z> -330?1.32f:p.z> -341?9.7f:gate?2.76f:7.08f;
            if(gate && Math.Abs(p.x)>edge && (old.z>=-341 || old.z<=-344))
            {
                p.z=old.z>=-341?-341:-344;
                edge=old.z>=-341?9.7f:7.08f;
            }
            p.x=Movement.Clamp(p.x,-edge,edge);
            if(p.z< -344)
            {
                p=Around(p,new V(6.41f,0,-355.94f),1.15f);
                p=Around(p,new V(-3.29f,0,-359.8f),.85f);
                p=Around(p,Seoyul,.51f);
                foreach(V person in Owners)p=Around(p,person,.49f);
                if(p.z> -352.5f && p.z< -349.84f)p.x=Math.Max(-5.9f,p.x);
            }
            return p;
        }
        static V Around(V p,V center,float radius)
        {
            V d=p-center;
            if(d.Length<radius)return center+(d.Length<.001f?new V(0,0,1):d.Unit)*radius;
            return p;
        }
    }
    public sealed partial class FerryQuests
    {
        public const string NamesTitle="이름 없는 마을";
        public const int NamesXp=1400,NamesPotions=5,NamesCoins=2;
        public NameStep Names;
        public int FoundNames,ReturnedNames;
        public bool NamesOpen {get{return NightOpen && Night==QuestStage.Complete;}}
        public QuestStage NamesStage {get{return Names==NameStep.Offer?QuestStage.Available:
            Names==NameStep.Complete?QuestStage.Complete:Names==NameStep.Report?QuestStage.Ready:QuestStage.Accepted;}}
        public int NextName(V p)
        {
            if(Names==NameStep.Search)return Hollow.Nearest(StillTown.Plates,p,FoundNames);
            if(Names==NameStep.Restore)return Hollow.Nearest(StillTown.Owners,p,ReturnedNames);
            return -1;
        }
        public V NameTarget(Encounter f)
        {
            int id=NextName(f.Player.Position);
            if(id>=0)return Names==NameStep.Search?StillTown.Plates[id]:StillTown.Owners[id];
            if(Names==NameStep.Shade && f.Oblivion)return f.Mobs[0].Position;
            return StillTown.Seoyul;
        }
        public bool NearName(Encounter f)
        {
            return NamesOpen && InBeyond && f.Player.Beyond && !f.Finished && f.Pursuers==0 &&
                Names!=NameStep.Complete && Names!=NameStep.Shade && (NameTarget(f)-f.Player.Position).Length<=2.36f;
        }
        public bool AdvanceName(Encounter f,NameStep expected,int id)
        {
            if(Names!=expected || !NearName(f) || id!=NextName(f.Player.Position))return false;
            switch(expected)
            {
                case NameStep.Offer:Names=NameStep.Search;break;
                case NameStep.Search:
                    if(id<0 || !f.Reveals(StillTown.Plates[id]))return false;
                    FoundNames|=1<<id;
                    if(FoundNames==7){Names=NameStep.Shade;f.WakeOblivion();}
                    break;
                case NameStep.Restore:
                    if(id<0)return false;
                    ReturnedNames|=1<<id;
                    if(ReturnedNames==7)Names=NameStep.Report;
                    break;
                case NameStep.Report:
                    Names=NameStep.Complete;
                    f.GrantExperience(NamesXp);Coins+=NamesCoins;Potions+=NamesPotions;
                    break;
                default:return false;
            }
            Record(f);
            return true;
        }
        void RecordNames(Encounter f)
        {
            if(NamesOpen && Names==NameStep.Shade && f.Player.Beyond && f.Oblivion && f.Alive==0)
                Names=NameStep.Restore;
        }
    }

    public sealed partial class Encounter
    {
        public const int OblivionHp=1340,OblivionXp=560;
        public bool Oblivion {get;private set;}
        public const int MaskHp=OblivionHp*4/10;
        public const float ShadeIntro=3.16f,MaskCut=3.42f;
        public bool Unmasked {get;private set;}
        public int StolenSkill {get;private set;} // 1 lotus, 2 brand
        public float MemoryTime,RecallGlow;
        public V LostAt;
        public int MemoriesRecovered;
        bool firstLoss,shadeShown;
        int blows;
        public bool SplitStrike {get;private set;}
        V echoAxis;
        public V EchoMark(int side){return Mobs[0].Strike+echoAxis*(side*3.49f);}
        public bool ShowFragment {get{return Oblivion && StolenSkill!=0 && LanternLit && BossFilm<=0;}}
        void TakeMemory(Drowned m,int skill)
        {
            StolenSkill=skill;MemoryTime=12;RecallGlow=0;
            V toward=StillTown.Square-Player.Position;
            V axis=(m.Position-Player.Position).Unit;
            V flank=new V(axis.z,0,-axis.x)*(skill==1?-1:1);
            V side=(flank+axis*.58f+toward.Unit*(toward.Length>4.35f?1.12f:.23f)).Unit;
            V p=Player.Position+side*3.84f;
            LostAt=new V(Movement.Clamp(p.x,-5.4f,5.4f),0,Movement.Clamp(p.z,-369.65f,-361.6f));
            if((LostAt-Player.Position).Length<2.6f)
                LostAt=Player.Position+(StillTown.Square-Player.Position).Unit*3.16f;
            LightLantern(false);
            m.Ready=1.44f;m.Warning=m.Splash=0;
            SplitStrike=false;
        }
        void Fracture(Drowned m)
        {
            if(!firstLoss && m.Hp<=OblivionHp*3/4)
            {
                firstLoss=true;
                m.Hp=Math.Max(m.Hp,MaskHp+1);
                TakeMemory(m,1);
            }
            else if(!Unmasked && m.Hp<=MaskHp)
            {
                m.Hp=MaskHp;Unmasked=true;BossFilm=MaskCut;
                TakeMemory(m,2);
                m.Flash=0;blows=0;BurnsLeft=0;queuedCharm=false;
                for(int i=0;i<Charms.Length;i++)Charms[i].Live=false;
            }
            if(m.Hp==0){StolenSkill=0;MemoryTime=RecallGlow=0;SplitStrike=false;}
        }
        public bool Shrouded {get{return Oblivion && Pursuers>0 && !LanternLit;}}
        internal void WakeOblivion()
        {
            Oblivion=true;Mobs=new Drowned[1];Alive=Pursuers=0;
            Wake(0,StillTown.Square,OblivionHp);
        }
        void TickOblivion(float dt)
        {
            var m=Mobs[0];
            if(m.Hp<=0){m.DeathAge+=dt;return;}
            m.Flash=Cool(m.Flash,dt);m.Splash=Cool(m.Splash,dt);
            V home=StillTown.Square,d=Player.Position-m.Position;
            if(m.Temperament==Temper.Watch && d.Length<6.15f)
            {
                m.Temperament=Temper.Chase;Pursuers=1;
                if(!shadeShown){shadeShown=true;BossFilm=ShadeIntro;return;}
            }
            if(m.Temperament==Temper.Chase && (Player.Position-home).Length>10.2f)
            {
                m.Temperament=Temper.Return;m.Warning=0;BurnsLeft=0;
                StolenSkill=0;MemoryTime=RecallGlow=0;SplitStrike=false;
            }
            Pursuers=m.Temperament==Temper.Chase?1:0;
            if(m.Temperament==Temper.Return)
            {
                m.Position+=(home-m.Position).Unit*Math.Min((home-m.Position).Length,5*dt);
                if((home-m.Position).Length<.05f){ResetSpirit(m);m.Hp=OblivionHp;firstLoss=Unmasked=false;blows=0;}
                return;
            }
            if(Pursuers==0)return;
            RecallGlow=Cool(RecallGlow,dt);
            if(StolenSkill!=0)
            {
                MemoryTime=Cool(MemoryTime,dt);
                if(ShowFragment && (Player.Position-LostAt).Length<1.31f)
                {
                    if(StolenSkill==1)lotusLeft=0;else brandLeft=0;
                    RecallGlow=1.22f;MemoriesRecovered++;
                    StolenSkill=0;MemoryTime=0;
                }
                else if(MemoryTime==0)StolenSkill=0;
            }
            if(m.Warning>0)
            {
                m.Warning=Cool(m.Warning,dt);
                if(m.Warning==0)
                {
                    m.Splash=.32f;m.Ready=Unmasked?.62f:.95f;
                    bool hit=(Player.Position-m.Strike).Length<=StrikeRadius;
                    if(SplitStrike)hit|=(Player.Position-EchoMark(-1)).Length<=StrikeRadius ||
                        (Player.Position-EchoMark(1)).Length<=StrikeRadius;
                    if(hit && Hurt<.055f)ReceiveStrike(Unmasked?47:38);
                }
                return;
            }
            m.Ready=Cool(m.Ready,dt);
            if(m.Ready<=0 && d.Length<4.7f)
            {
                SplitStrike=Unmasked && ++blows%2==1;
                echoAxis=d.Length>.05f?new V(d.z,0,-d.x).Unit:new V(1,0,0);
                m.Strike=Player.Position;m.Warning=WindupTime;
            }
            else if(d.Length>1.8f)m.Position+=d.Unit*(3.6f*dt);
        }
    }
}
