namespace GYH
{
    public sealed partial class Encounter
    {
        public const int NoEnemy=-2;
        // The keeper and tiger use the spirit slot (-1). A boss stays pinned during summons and invulnerable phases.
        public bool MobBoss {get{return DreamLord || InkJudge || Trial || General || Gatekeeper || Surge || EchoFight || Oblivion || Sentencer;}}
        public int BannerTarget
        {
            get
            {
                if(Finished || Training)return NoEnemy;
                if(Spirit>0 && !Roaming)return -1;
                if(MobBoss && (!Oblivion || Pursuers>0)
                    && Mobs.Length>0 && Mobs[0].Hp>0)return 0;
                if(Alive==0 || Roaming && Pursuers==0)return NoEnemy;
                int id=Nearest();
                return id>=0 && Lives(id)?id:NoEnemy;
            }
        }
        public int MaximumHp(int id)
        {
            if(id<0)return Tiger?TigerHealth:MaxSpirit;
            if(Player.Garden)return DreamLord?LordHp:DreamHp;
            if(Player.WolhaVillage)return InkJudge?InkHp:FacelessHp;
            if(Sentencer || Jailers)return Sentencer?SentencerHp:GuardHealth;
            if(Oblivion)return OblivionHp;
            if(FareHunt)return WandererHp;
            if(Gatekeeper)return GatekeeperHp;
            if(Player.Road)return General?(id==0?GeneralHp:RetainerHp):GuardHp;
            if(Trial)return id==0?WardenHp:SealHp;
            if(Player.Vale)return Hollow.Strength(id);
            if(EchoFight)return EchoHp;
            if(Nets)return CrabHp;
            if(Rescue)return AmbushHp;
            if(Surge)return id==0?SurgeHp:64;
            return Roaming?FieldHealth(id):Drowned.MaxHp;
        }
        public string EnemyName(int id)
        {
            if(id<0)return Tiger?"장산범":"나루지기";
            if(Player.Garden)return DreamLord?"식몽귀":"몽귀";
            if(Player.WolhaVillage)return InkJudge?"기록살귀":"무명귀";
            if(Sentencer || Jailers)return Sentencer?"형벌지기":ReleaseGuards?(ShackleStage==1?"옥졸귀 · 포박":ShackleStage==2?"옥졸귀 · 연쇄":"옥졸귀 · 삼중옥"):"옥졸귀";
            if(Oblivion)return "망각귀";
            if(OnWake)return "물안개 속 망자";
            if(FareHunt)return "떠도는 망자";
            if(Gatekeeper)return "문지기 망령";
            if(Player.Road)return General && id==0?"흑마장군":"귀병";
            if(Trial)return id==0?"명부지기":"진짜 명부";
            if(Player.Vale)return id<Hollow.First?MistVale.Names[id]:"길 잃은 망자";
            if(EchoFight)return "메아리귀";
            if(Nets)return "그물귀";
            if(Surge && id==0)return "물살귀";
            return Roaming && !Player.Willow && id>=4?(id>=12?"늪 물귀":"갈대 물귀"):"물귀";
        }
    }
}
