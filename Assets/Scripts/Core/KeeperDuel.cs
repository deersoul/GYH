using System;

namespace GYH
{
    public sealed partial class Encounter
    {
        public const float OarReach=3.65f, OarHalfAngle=1.20f, SurfLength=10.5f, SurfWidth=3.65f;
        public const float KeeperIntro=2.65f, FloodBreak=1.88f;
        public bool KeeperDuel {get;private set;}
        public bool HighTide {get;private set;}
        public bool CastingSurf {get;private set;}
        public V OarAxis {get;private set;}
        public float BossFilm {get;private set;}
        public float BossCutLength {get{return DreamLord?(Nightmare?NightmareCut:DreamIntro):InkJudge?(TornRegister?RegisterCut:BrushIntro):Sentencer?(Wrath?SentenceBreak:SentenceIntro):Oblivion?(Unmasked?MaskCut:ShadeIntro):Gatekeeper?(BrokenVow?VowCut:GateIntro):General?(Dismounted?DismountCut:GeneralIntro):Trial?(LastInk?InkCut:WardenIntro):Surge?(Storm?Cloudburst:SurgeIntro):EchoFight?(ShrineDark?LampsOut:EchoIntro):Tiger?(Enraged?TigerRoar:TigerIntro):HighTide?FloodBreak:KeeperIntro;}}
        public float FilmAge {get{return BossCutLength-BossFilm;}}
        public float KeeperTime {get{return Time+(HighTide?KeeperIntro:0)+FilmAge;}}
        public int Surges {get{return HighTide?3:2;}}
        public float WaveGap {get{return HighTide?.96f:1.12f;}}
        public float SurfSpeed {get{return HighTide?8.7f:7.6f;}}
        public float Telegraph {get{return CastingSurf?1.02f:HighTide?.86f:WarningTime;}}
        public float SurfElapsed {get;private set;}
        public int Sweeps {get;private set;}
        public int Crests {get;private set;}
        bool surfNext;
        int struck,launched;

        // Only the rope encounter and its retries use the pier choreography.
        public void AwakenKeeper()
        {
            KeeperDuel=true;
            BossFilm=KeeperIntro;
        }
        public void EndBossCut(){BossFilm=0;}
        void RaiseTide()
        {
            HighTide=true;
            BossFilm=FloodBreak;
            surfNext=true;
            CastingSurf=false;
            Flash=0;
            queuedCharm=false;
            Enter(ActionState.Recovery,.34f);
        }
        public float Front(int i){return (SurfElapsed-i*WaveGap)*SurfSpeed;}
        public bool InsideOar(V point)
        {
            V d=point-Ghost;
            return d.Length<=OarReach && V.Dot(d,OarAxis)>=d.Length*(float)Math.Cos(OarHalfAngle);
        }
        void TickKeeper(float dt)
        {
            V toward=Player.Position-Ghost;
            if(State==ActionState.Pursuit)
            {
                if(toward.Length>(surfNext?6.35f:2.48f))
                {
                    Ghost=Ghost+toward.Unit*(dt*(HighTide?4.55f:3.88f));
                    return;
                }
                OarAxis=toward.Length<.001f?new V(0,0,1):toward.Unit;
                CastingSurf=surfNext;
                surfNext=!surfNext;
                SurfElapsed=0;
                struck=launched=0;
                Enter(ActionState.Warning,Telegraph);
            }
            else if(State==ActionState.Warning)
            {
                for(int i=1;i<=2;i++)
                {
                    float knock=Telegraph*(1-i*.31f);
                    if(Remaining<=knock && Remaining+dt>knock)OarBeats++;
                }
                if(Remaining>0)return;
                if(!CastingSurf)
                {
                    Enter(ActionState.Impact,.32f);
                    Sweeps++;
                    if(InsideOar(Player.Position))ReceiveStrike(HighTide?38:32);
                    else RegisterDodge(.43f,false);
                    return;
                }
                Enter(ActionState.Impact,SurfLength/SurfSpeed+(Surges-1)*WaveGap);
            }
            if(State==ActionState.Impact)
            {
                if(CastingSurf)
                {
                    SurfElapsed+=dt;
                    float along=V.Dot(toward,OarAxis);
                    float side=Math.Abs(toward.x*OarAxis.z-toward.z*OarAxis.x);
                    for(int i=0;i<Surges;i++)
                    {
                        float front=Front(i);
                        if(front<0)break;
                        if(launched==i){launched++;Crests++;if(i>0)Waves++;}
                        // The contact band is wider than one step of combined roll and wave travel.
                        if(front>SurfLength || (struck & (1<<i))!=0 || along<0 || along>SurfLength ||
                           side>SurfWidth || Math.Abs(along-front)>.22f)continue;
                        struck|=1<<i;
                        ReceiveStrike(HighTide?21:17);
                        if(Finished)return;
                    }
                }
                if(Remaining<=0)Enter(ActionState.Recovery,HighTide?.35f:.55f);
            }
            else if(State==ActionState.Recovery && Remaining<=0)Enter(ActionState.Pursuit,0);
        }
    }
}
