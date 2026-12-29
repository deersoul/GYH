using System;
using GYH;

namespace GYH
{
    // Exercise actual damage thresholds without depending on cooldowns or a particular build.
    public sealed partial class Encounter
    {
        internal void TestBossHit(int damage)
        {
            if(!Damage(0,damage,.1f,HitKind.Charm))throw new Exception("boss hit rejected");
        }
    }
}

static class Check
{
    static void Require(bool ok,string message)
    {
        if (!ok) { Console.Error.WriteLine("FAIL: "+message); throw new Exception(message); }
    }
    static void Near(float a,float b,string message)
    {
        Require(Math.Abs(a-b)<.003f,message+": "+a+" vs "+b);
    }
    static void CheckFace()
    {
        var g=new Guide();
        var m=new Movement();
        g.Pose(m);
        int n=g.Count;
        var original=(V[])g.Points.Clone();
        g.Webtoon=true;
        g.Pose(m);
        Require(g.Count==n,"style switch topology");
        float difference=0;
        for(int i=0;i<n;i++)
            if((int)g.Surface[i].z==20)
                difference=Math.Max(difference,(original[i]-g.Points[i]).Length);
        Require(difference>.003f && difference<.015f,"webtoon face sculpt");
        g.Webtoon=false;
        g.Pose(m);
        for(int i=0;i<n;i++)
            if((int)g.Surface[i].z==20)
                Require((original[i]-g.Points[i]).Length<.00001f,"restored face cache");
        g.Webtoon=true;
        g.Sculpted=true;
        g.Pose(m);
        Require(g.Count<n && g.Smooth.Length>=g.Count,"compact sculpt geometry");
        int compact=g.Count;
        for(int i=0;i<compact;i++)
            Require((int)g.Surface[i].z!=20,"old face excluded");
        for(int i=0;i<50;i++) m.Tick(.02f,0,0,false,false);
        g.Pose(m);
        Require(g.Blink<.05f && g.Gaze>.008f,"idle gaze");
        for(int i=0;i<71;i++) m.Tick(.02f,0,0,false,false);
        g.Pose(m);
        Require(g.Blink>.95f,"closed eyelid");
        for(int i=0;i<10;i++) m.Tick(.02f,0,0,false,false);
        g.Pose(m);
        Require(g.Blink<.05f,"eye opens");
        for(int i=0;i<60;i++)
        {
            m.Tick(1f/60,1,.2f,false,i==0);
            g.Pose(m);
            Near(g.CollarUp.Length,1,"collar up");
            Near(g.CollarForward.Length,1,"collar forward");
            Near(V.Dot(g.CollarForward,g.CollarUp),0,"collar axes");
            float reach=(g.CollarAnchor-g.Face).Length;
            Require(reach>.145f && reach<.189f,"neck span");
            Require(g.Count==compact,"stable sculpt topology");
            for(int j=0;j<compact;j++)
                if((int)g.Surface[j].z==25)
                    Require((g.CollarAnchor-g.Points[j]).Length<.0001f,"legacy neck hidden");
        }
        g.Sculpted=false;
        g.Pose(m);
        Require(g.Count==n,"legacy topology restored");
        Console.WriteLine("PASS portrait switch, gaze, blink and collar attachment through roll");
    }
    static void CheckBodyTransform()
    {
        var local=new Guide {LocalBody=true,Sculpted=true,Webtoon=true};
        var world=new Guide {Sculpted=true,Webtoon=true};
        var e=new Encounter();
        for(int k=0;k<60;k++)
        {
            e.Tick(1f/60,k<35?1:-1,.2f,false,k==3,k>36);
            local.Pose(e.Player,e);
            world.Pose(e.Player,e);
            Require(world.Count-(world.GhostEnd-world.GhostStart)==local.Count && local.BodyCount<local.GhostStart,"invalid body stream");
            for(int i=0;i<local.Count;i+=7)
            {
                V p=local.Points[i];
                if(i<local.BodyCount)p=local.BodyOrigin+local.BodyRight*p.x+local.BodyUp*p.y+local.BodyNorth*p.z;
                Require((p-world.Points[i<local.GhostStart?i:i+world.GhostEnd-world.GhostStart]).Length<.00001f,"body transform");
            }
        }
        Console.WriteLine("PASS local and world body streams during roll, turn and cast");
    }
    static void CheckSkills()
    {
        foreach(int hz in new[]{20,30,60,90,120,144})
        {
            float dt=1f/hz;
            var f=new Encounter();
            f.Tick(dt,0,0,false,false,false,true);
            Require(f.State==ActionState.Waiting && f.LotusCooldown==0 && f.OutOfReach>0,"wasted lotus");
            f.Ghost=f.Player.Position+new V(Encounter.LotusRadius,0,0);
            f.Tick(dt,0,0,false,false,false,true);
            Require(f.Spirit==96 && f.LotusCasts==1 && f.BrandCooldown==0,"area boundary");
            // Hold the boss in recovery to isolate both clocks from player death.
            f.State=ActionState.Recovery;
            f.Remaining=10;
            for(int i=1;i<7*hz;i++)
            {
                f.Tick(dt,0,0,false,false,false,true,i>=hz);
                if(i==hz) Near(f.BrandCooldown-f.LotusCooldown,1,"separate timers");
                if(i==hz*2)Require(f.BurnTicks==1,"early burn");
                if(i==hz*5)Require(f.BurnTicks==4,"missing burn");
            }
            Require(f.LotusCasts==1 && f.BrandCasts==1 && f.BurnTicks==5 && f.Spirit==76,"repeat skill");
            Require(f.ImpactCount==6,"individual damage ticks");
            for(int j=1;j<=5;j++)Require(f.Impacts[j].Kind==Encounter.HitKind.Burn &&
                f.Impacts[j].Amount==4 && f.Impacts[j].At>f.Impacts[j-1].At,"burn damage label");
            Near(f.LotusCooldown,0,"lotus ready at seven seconds");
            Near(f.BrandCooldown,1,"brand countdown");
            f.Tick(dt,0,0,false,false,false,true,true);
            Require(f.LotusCasts==2 && f.BrandCasts==1,"independent recast");
            for(int i=1;i<hz;i++)f.Tick(dt,0,0,false,false,false,false,true);
            f.Tick(dt,0,0,false,false,false,false,true);
            Require(f.BrandCasts==2,"brand ready at seven seconds");
            f=new Encounter{Spirit=4};
            f.Tick(.01f,0,0,false,true,false,true,true);
            Require(f.BrandCasts+f.LotusCasts==0,"skill during roll");
            f.Tick(.56f,0,0,false,false,false);
            f.Tick(.25f,0,0,false,false,false,false,true);
            Require(f.State==ActionState.Cleared && f.BurnTicks==1 && f.BurnsLeft==0,"burn finisher");
            f=new Encounter();
            f.Ghost=f.Player.Position;
            f.Tick(.1f,0,0,false,false,false,true,true,.04f);
            Near(f.LotusCooldown,6.9f,"lotus clock during impact");
            Near(f.BrandCooldown,6.9f,"burn clock during impact");
            f.Tick(1.05f,0,0,false,false,false);
            Require(f.OarBeats==3 && f.Waves==1 && f.Health==58,"three oar beats");
        }
        Console.WriteLine("PASS: radial damage, five burns, two 7s clocks, post-roll kill, three knocks");
    }
    static void WalkTo(Encounter f,float x,float z,int rate=60)
    {
        for(int i=0;i<10*rate;i++)
        {
            V d=new V(x,0,z)-f.Player.Position;
            if(d.Length<.1f)return;
            f.Explore(1f/rate,d.Unit.x,d.Unit.z,false,false);
            Require(Riverbank.OnGround(f.Player.Position.x,f.Player.Position.z),"walk off bank");
        }
        throw new Exception("Blocked field path "+x+" "+z+" at "+f.Player.Position.x+" "+f.Player.Position.z);
    }
    static void CheckField()
    {
        var f=new Encounter();
        var q=new FerryQuests();
        f.Player.Position=FerryQuests.Arrival;
        q.Accept(true);q.Accept(false);
        WalkTo(f,0,-21);
        WalkTo(f,16,-21);
        WalkTo(f,16,-14.1f);
        Require(q.Examine(f.Player.Position),"reach lantern on foot");
        f.Explore(.62f,0,1,false,true);
        Require(f.Player.Position.z<=Riverbank.Bank(f.Player.Position.x)-Movement.Radius,"roll into river");
        WalkTo(f,16,-21);
        WalkTo(f,0,-21);
        WalkTo(f,0,8);
        Require(q.Examine(f.Player.Position),"reach knot on foot");
        WalkTo(f,0,-21);
        WalkTo(f,0,-45);
        WalkTo(f,0,-21);
        WalkTo(f,FerryQuests.Arrival.x,FerryQuests.Arrival.z);
        Require(q.TurnIn(false,f),"walk back and claim");
        f.Explore(.62f,-1,0,false,true);
        Require(f.Player.Position.x>FerryQuests.Inn.x,"roll through hostess");
        f.Player.Position=new V(-8,0,-23.2f);
        f.Explore(.62f,-1,0,false,true);
        Require(f.Player.Position.x>Riverbank.Houses[0].x,"roll through wall");
        Console.WriteLine("PASS: inn to reeds, dock, village and back, blocked shore and walls");
    }
    static void CheckQuests()
    {
        var visit=new Encounter(false,75);
        var q=new FerryQuests{TotalXp=75};
        visit.Player.Position=FerryQuests.Arrival;
        Require(q.Nearby(visit.Player.Position)==Landmark.Inn,"arrival out of range");
        Require(!q.Examine(FerryQuests.Lantern) && !q.TurnIn(false,visit),"unaccepted quest");
        Require(q.Accept(false) && !q.Accept(false) && !q.TurnIn(false,visit),"side acceptance");
        Require(!q.Examine(new V()) && q.Examine(FerryQuests.Lantern),"lantern proximity");
        visit.Player.Position=FerryQuests.Lantern;
        Require(!q.TurnIn(false,visit),"report away from inn");
        visit.Player.Position=FerryQuests.Arrival;
        Require(q.TurnIn(false,visit) && q.TotalXp==125 && visit.Hero.Level==2 &&
            q.Potions==2 && q.Main==QuestStage.Available && !q.TurnIn(false,visit),"optional rewards");
        Require(!q.Drink(visit) && q.Potions==2,"potion wasted at full HP");
        visit.Health=5;
        Require(q.Drink(visit) && visit.Health==35 && q.Potions==1,"potion heal");
        visit.Health=101;
        Require(q.Drink(visit) && visit.Health==105 && q.Potions==0 && !q.Drink(visit),"potion clamp");
        q=new FerryQuests();
        var battle=new Encounter(true);
        Require(q.Accept(true) && !q.Accept(true),"main acceptance");
        battle.State=ActionState.Cleared;
        q.Record(battle);
        Require(q.Main==QuestStage.Accepted,"practice skipped rope");
        Require(q.Examine(FerryQuests.Rope),"rope proximity");
        battle.State=ActionState.Fallen;
        q.Record(battle);
        Require(q.Main==QuestStage.Investigated && !q.TurnIn(true,visit),"failed battle paid out");
        battle.State=ActionState.Cleared;
        q.Record(battle);
        visit=new Encounter(false,q.TotalXp);
        visit.Player.Position=FerryQuests.Arrival;
        Require(q.TurnIn(true,visit) && q.TotalXp==150 && q.Potions==3 && !q.TurnIn(true,visit) &&
            q.Side==QuestStage.Available && q.Stage(true)==QuestStage.Available,"main independent claim");
        visit.Explore(2,0,0,false,false);
        Require(visit.State==ActionState.Waiting && visit.Health==105,"peaceful inn");
        Console.WriteLine("PASS: separate quest routes, prerequisites, unique claims, potion healing, level-up");
    }
    static void CheckExperience()
    {
        var progress=new HeroProgress(-1);
        Require(progress.Total==0 && progress.Level==1 && progress.Required==100,"fresh profile");
        progress.Gain(475);
        Require(progress.Level==4 && progress.Current==25 && progress.Required==250,"multi-level carry");
        foreach(int hz in new[]{20,30,60,90,120,144})
        {
            float dt=1f/hz;
            var f=new Encounter(true);
            f.Tick(dt,0,0,false,false,false,true);
            Require(f.Earned==0 && f.Hero.Total==0,"damage without kill");
            // Finish the nearest wounded target with a burn tick.
            f.Mobs[0].Hp=4;
            f.Tick(.24f,0,0,false,false,false,false,true);
            Require(f.Earned==25 && f.Alive==3 && f.BurnsLeft==0,"burn finisher");
            f=new Encounter(true,25);
            f.Health=72;
            for(int j=0;j<3;j++)f.Mobs[j].Hp=8;
            f.Tick(dt,0,0,false,false,false,true);
            Require(f.Alive==1 && f.LastAward==75 && f.Earned==75 && f.Hero.Level==2 &&
                f.Hero.Current==0 && f.Hero.MaxHealth==105 && f.Health==77,"three kills and level-up");
            f.Tick(.5f,0,0,false,false,false,true);
            Require(f.Earned==75,"repeated dead target");
            var retry=new Encounter(true,f.Hero.Total);
            Require(retry.StartingLevel==2 && retry.Health==105 && retry.Earned==0,"retry");
            f=new Encounter(true);
            f.Ghost=f.Player.Position;
            f.Spirit=8;
            foreach(var mob in f.Mobs){mob.Hp=8;mob.Position=f.Player.Position;}
            f.Tick(dt,0,0,false,false,false,true);
            Require(f.Finished && f.Earned==200 && f.LastAward==200 && f.Hero.Current==100,"final simultaneous kill");
            f.Tick(8,0,0,false,false,true,true,true);
            Require(f.Earned==200,"repeated victory");
            f=new Encounter(true,f.Hero.Total);
            for(int k=0;k<hz*40 && !f.Finished;k++)
                f.Tick(dt,0,0,false,f.State==ActionState.Warning && f.Remaining<.22f,true,k==0);
            Require(f.State==ActionState.Cleared && f.Hero.Total==400 && f.Earned==200 &&
                f.Hero.Level==3 && f.Hero.Current==150 && f.Hero.Required==200,"next fight");
            f=new Encounter(true);
            f.Mobs[0].Hp=8;
            f.Tick(dt,0,0,false,false,false,true);
            f.Tick(45,0,0,false,false,false);
            Require(f.State==ActionState.Fallen && f.Hero.Total==25 && f.Earned==25,"defeat keeps kills");
        }
        Console.WriteLine("PASS: XP, kill credit, multi-kill, next fight, level carry and defeat at 6 rates");
    }
    static void CheckMobFight()
    {
        foreach(int hz in new[]{20,30,60,90,120,144})
        {
            float dt=1f/hz;
            var f=new Encounter(true);
            f.Tick(3,0,0,false,false,false);
            Require(f.State==ActionState.Waiting && f.Health==100 && f.Alive==4,"unsafe spawn");
            f.Tick(dt,0,0,false,false,false,true);
            Require(f.LotusHits==3 && !f.LotusBoss && f.Spirit==120,"opening disc");
            Require(f.ImpactCount==3,"one number per lotus victim");
            for(int j=0;j<3;j++)Require(f.Impacts[j].Target==j && f.Impacts[j].Amount==24 &&
                f.Impacts[j].Kind==Encounter.HitKind.Lotus,"lotus damage label");
            for(int j=0;j<4;j++)Require(f.Mobs[j].Hp==(j==3?32:8),"incorrect opening hp");
            f.Tick(.51f,0,0,false,false,false,true);
            Require(f.LotusCasts==1 && f.Mobs[0].Hp==8,"double hit");
            f=new Encounter(true);
            f.Ghost=f.Player.Position+new V(3,0,0);
            f.Mobs[0].Position=f.Player.Position+new V(0,0,4);
            f.Mobs[1].Position=f.Player.Position+new V(-4.001f,0,0);
            f.Mobs[2].Position=f.Player.Position+new V(0,0,-3.6f);
            f.Mobs[3].Position=f.Player.Position;
            f.Tick(dt,0,0,false,false,false,true);
            Require(f.Spirit==96 && f.LotusHits==4 && f.Mobs[0].Hp==8 && f.Mobs[1].Hp==32 &&
                f.Mobs[2].Hp==8 && f.Mobs[3].Hp==8,"boundary, rear, center, boss");
            f=new Encounter(true);
            f.Tick(.21f,0,0,false,false,false,false,true);
            int marked=f.BrandTarget;
            Require(marked>=0 && f.Mobs[marked].Hp==28 && f.Spirit==120,"mob brand");
            f.Mobs[marked].Position=new V(-5,0,4);
            f.Tick(1.02f,0,0,false,false,false);
            Require(f.Mobs[marked].Hp==24 && f.Mobs[1].Hp==32,"brand changed targets");
            f=new Encounter(true);
            f.Tick(4,0,0,false,false,false,true);
            Require(f.Health<100 && f.Health>0,"no mob attack");
            foreach(bool evade in new[]{true,false})
            {
                f=new Encounter(true);
                f.Tick(dt,0,0,false,false,false,true);
                var attacker=f.Mobs[0];
                attacker.Strike=f.Player.Position;
                attacker.Warning=.125f;
                for(int n=0;n<.18f*hz;n++)
                    f.Tick(dt,0,0,false,n==0 && evade,false);
                Require(f.Health==(evade?100:90) && f.Dodges==(evade?1:0),"water strike dodge timing");
            }
            f=new Encounter(true);
            f.Tick(dt,0,0,false,false,false,true);
            f.Tick(.24f,0,0,false,false,false,false,true);
            Require(f.BurnsLeft==4,"mob damage start");
            f.Tick(1.01f,0,0,false,false,false);
            Require(f.Alive==3 && f.BurnsLeft==0,"mark lingered after kill");
            for(int i=0;i<hz*30 && !f.Finished;i++)
                f.Tick(dt,0,0,false,f.State==ActionState.Warning && f.Remaining<.22f,true);
            Require(f.State==ActionState.Cleared && f.Alive==0 && f.Spirit==0,"incomplete group victory");
            f=new Encounter(true);
            f.Spirit=8;
            f.Ghost=f.Player.Position;
            f.Tick(dt,0,0,false,false,false,true);
            Require(f.Spirit==0 && !f.Finished && f.Earned==100,"boss death skipped living mobs");
            for(int j=0;j<hz*15 && !f.Finished;j++)f.Tick(dt,0,0,false,false,true);
            Require(f.State==ActionState.Cleared && f.Alive==0 && f.Earned==200,"boss-first softlock");
        }
        Console.WriteLine("PASS: 4 mobs, radius boundary, burn lock, enemy attack, both clear orders at 6 frame rates");
    }
    static void WalkWillow(Encounter f,float x,float z)
    {
        V goal=z>=55.7f?Hill.Ground(x,z):new V(x,0,z);
        for(int i=0;i<1300;i++)
        {
            V d=goal-f.Player.Position;
            if(d.Length<.09f)return;
            V input=d.Unit.Turn(-f.Player.Yaw);
            f.Explore(1f/60,input.x,input.z,false,false);
        }
        throw new Exception("Blocked willow lane at "+f.Player.Position.x+", "+f.Player.Position.z);
    }
    sealed class TenRolls:Random
    {
        public int Calls;
        public override int Next(int max)
        {
            Require(max==10,"coin roll must be one in ten");
            return Calls++%max;
        }
    }
    static void CheckTuho()
    {
        var court=new TuhoArt(TuhoArt.Part.Court);
        for(int s=-1;s<=1;s++)
        {
            float x=s*Tuho.Spread,inner=float.MaxValue;
            for(int j=0;j<court.Count;j++)
            {
                V v=court.Points[j];
                if(Math.Abs(v.y-Tuho.Rim)>.0001f)continue;
                inner=Math.Min(inner,(float)Math.Sqrt((v.x-x)*(v.x-x)+v.z*v.z));
            }
            Require(Math.Abs(inner-Tuho.Radius)<.0001f,"tuho lip and scoring radius agree");
            for(int side=-1;side<=1;side+=2)
            {
                Require(Tuho.Points(x+side*(inner-.001f))==(s==0?10:3),"inside lip scores");
                Require(Tuho.Points(x+side*(inner+.001f))==0,"outside lip misses");
            }
        }
        int day=FerryQuests.KoreaDay(new DateTime(2026,12,18,14,59,59,DateTimeKind.Utc));
        Require(FerryQuests.KoreaDay(new DateTime(2026,12,18,15,0,0,DateTimeKind.Utc))==day+1,"KST rollover");
        var q=new FerryQuests();
        var dice=new TenRolls();
        var field=new Encounter(true,0);
        var practice=new Encounter(false,0,true);
        var boss=Encounter.EchoCourt(0,0);
        Require(q.CollectHunt(practice,3,dice)==0 && q.CollectHunt(boss,2,dice)==0 && dice.Calls==0,"no boss or dummy coins");
        var round=new Tuho();
        var wind=new Random(1);
        Require(!round.Toss(q,wind) && !round.Flying,"no free arrow");
        for(int j=0;j<3;j++)
        {
            Require(q.AcceptPatrol(day) && !q.AcceptPatrol(day),"patrol acceptance");
            q.CollectHunt(field,field.Alive+2,dice);
            Require(!q.ClaimPatrol(day),"partial patrol");
            q.CollectHunt(field,field.Alive+2,dice);
            Require(q.ClaimPatrol(day) && !q.ClaimPatrol(day),"patrol reward once");
        }
        Require(dice.Calls==12 && q.Coins==5 && !q.AcceptPatrol(day),"daily cap and independent drops");
        Require(q.AcceptPatrol(day+1) && q.PatrolCount==0 && q.PatrolKills==0,"new day");
        int paid=0;
        foreach(var aim in new[]{0f,.99f,-1.48f,0f})
        {
            round=new Tuho();
            round.Clock=((float)Math.Asin(aim/1.53f)+1.33f)/1.79f;
            Require(round.Toss(q,wind) && !round.Toss(q,wind) && !round.Tick(.44f,q),"one arrow in flight");
            float landing=round.Offset;
            Require(round.Tick(.46f,q) && !round.Tick(1,q) && round.Done && !round.Toss(q,wind),"lands once");
            Require(landing==round.Offset && round.Hit==Tuho.Points(landing) && round.Won==(paid==0),"flight and reward once");
            Require(q.Coins==5-++paid && q.HasFox && q.TuhoBest==10,"fee, pet and best score");
        }
        int center=0,edge=0;
        for(int i=0;i<2000;i++)
        {
            var test=new Tuho();
            test.Clock=((float)Math.Asin(i%2==0?0:Tuho.Radius/1.53f)+1.33f)/1.79f;
            q.Coins=1;
            Require(test.Toss(q,wind) && test.Tick(1,q) && !test.Won && q.Coins==0,"repeat paid shot");
            if(test.Hit==10){if(i%2==0)center++;else edge++;}
        }
        Require(center>740 && center<850 && edge>430 && edge<570,"wind and aim");
        Console.WriteLine("PASS: patrols, drops, one coin per arrow, fox once. Center {0}/1000, edge {1}/1000",center,edge);
    }
    static void CheckFare()
    {
        foreach(int rate in new[]{24,30,45,60,90,120})
        {
            float dt=1f/rate;
            var q=new FerryQuests{Main=QuestStage.Complete,Delivery=QuestStage.Complete,Hunt=QuestStage.Complete,
                Guest=QuestStage.Complete,Lights=CrossingStep.Complete,Flood=FloodStep.Complete,
                Shrine=ShrineStep.Complete,Echo=EchoStep.Complete,Paper=PaperStep.Complete,Send=SendStep.Complete,
                Ledger=LedgerStep.Complete,Missing=MissingStep.Complete,Station=StationStep.Complete,
                Temple=TempleStep.Unseal,LitStones=7,TotalXp=11500,Coins=8};
            var f=Encounter.TempleFight(q,0,false);
            V pier=SpiritShore.Mujin+new V(0,0,2);
            f.Player.Position=pier;
            Require(!q.AcceptFare(f),"gate still locked");
            q.Temple=TempleStep.Complete;
            f=Encounter.TempleFight(q,0,false);
            Require(!q.AcceptFare(f) && f.Alive==0,"talk at the pier only");
            f.Player.Position=pier;
            Require(q.AcceptFare(f) && !q.AcceptFare(f) && f.Alive==5 && !q.PayFare(f),"accept once, no early payment");
            int pots=q.Potions;
            foreach(int i in new[]{1,0,4,3,2})
            {
                if(f.Mobs[i].Hp==0)continue;
                f.Player.Position=SpiritShore.Haunts[i]+new V(0,0,1);
                if(i==1)
                {
                    for(int j=0;j<rate*30 && !f.Finished;j++)f.Tick(dt,0,0,false,false,false);
                    q.Record(f);
                    Require(f.Health==0 && q.Myeongjeon==0,"no coins on loss");
                    f=Encounter.TempleFight(q,0,false);
                    f.Player.Position=SpiritShore.Haunts[i]+new V(0,0,1);
                }
                int before=f.Alive;
                for(int j=0;j<rate*16 && f.Mobs[i].Hp>0 && !f.Finished;j++)f.Tick(dt,0,0,false,false,true,true,true);
                q.Record(f);q.Record(f);
                Require(!f.Finished && f.Alive<before && q.Myeongjeon==5-f.Alive && !q.PayFare(f),"kill and record "+rate+" "+i);
                Require(q.CollectHunt(f,before,new Random(7))==0,"no copper");
                f=Encounter.TempleFight(q,0,false);
                Require(f.Alive+q.Myeongjeon==5 && (f.Alive==0 || f.Mobs[i].Hp==0),"no duplicate spawns");
                f.Player.Position=pier;
                if(f.Alive>0)Require(!q.PayFare(f),"cannot pay with copper");
            }
            Require(q.Fare==QuestStage.Ready && q.Myeongjeon==5 && q.TotalXp==12000,"exact fare");
            Require(q.PayFare(f) && !q.PayFare(f) && !q.AcceptFare(f) && q.Myeongjeon==0 &&
                q.Potions==pots+5 && q.TotalXp==13150 && q.Coins==8,"one fare, one reward");
            Require(q.StartNight(f) && q.Night==QuestStage.Accepted && !q.FinishNight(f,null),"night crossing starts at pier");
            var voyage=new NightVoyage();
            int heard=0;
            for(int j=0;j<rate*25;j++)
            {
                voyage.Tick(dt);
                if(voyage.Call>=0)heard|=1<<voyage.Call;
            }
            Require(heard==7 && voyage.Listening && !q.FinishNight(f,voyage),"no early landing");
            foreach(float time in NightVoyage.Calls)
            {
                var turn=new NightVoyage();
                turn.Tick(time+.1f);
                float sign=time<12?-1:1;
                turn.Tick(dt,sign*109);
                Require(!turn.Attacked,"safe side glance");
                turn.Tick(dt,sign*11);
                float paused=turn.Time;
                turn.Tick(20);
                Require(turn.Attacked && turn.Time==paused && turn.Call<0 && !q.FinishNight(f,turn),"voice ambush");
                var raid=Encounter.WakeRaid(q,new V(0,0,-301),0);
                turn.Repel(raid);
                Require(turn.Attacked && raid.Pursuers==3,"cannot bypass");
                for(int j=0;j<rate*17 && raid.Alive>0 && !raid.Finished;j++)
                    {
                    bool dodge=false;
                    foreach(var m in raid.Mobs)if(m.Warning>0 && m.Warning<.21f)dodge=true;
                    raid.Tick(dt,dodge?(raid.Player.Position.x>0?-1:1):0,j<rate?-1:0,false,dodge,true,j>rate*2,true);
                }
                Require(raid.Alive==0 && !raid.Finished && raid.Hero.Total==q.TotalXp && q.Myeongjeon==0,"defend the boat "+raid.Alive+" "+raid.Health+" "+raid.Hero.Total+" "+q.TotalXp+" "+raid.Casts+" "+raid.Mobs[0].Position.z);
                turn.Repel(raid);turn.Tick(40,180);
                Require(turn.Done && turn.Escaped && !turn.Attacked,"continue after raid");
            }
            for(int j=0;j<rate*14;j++)
            {
                voyage.Tick(dt);
                if(voyage.Call>=0)heard|=1<<voyage.Call;
            }
            Require(heard==15 && q.FinishNight(f,voyage) && !q.FinishNight(f,voyage) && q.InBeyond &&
                q.Coins==8 && q.TotalXp==13150+FerryQuests.NightXp && q.Potions==pots+5+FerryQuests.NightPotions,"one crossing");
            f=Encounter.TempleFight(q,0,false);
            f.Player.Position=NightRiver.Landing;
            Require(f.Player.Beyond && q.AtNightPier(f),"beyond reload");
            for(int j=0;j<rate*3;j++)f.Tick(dt,0,1,false,false,false);
            Require(f.Player.Position.z< -330 && !q.AtNightPier(f),"walk into the netherworld");
            CheckNames(q,f,rate);
        }
        Console.WriteLine("PASS: Mujin, five drops, payment, four calls, both choices, landing and reload at six rates");
    }
    static void CheckVerdict(FerryQuests q,Encounter f,int rate)
    {
        float dt=1f/rate;
        int xp=q.TotalXp,coins=q.Coins,pots=q.Potions;
        Require(!q.WitnessOpen,"no witness before verdict");
        Require(q.VerdictOpen && q.AdvanceVerdict(f,VerdictStep.Offer),"verdict prerequisite");
        Require(!q.AdvanceVerdict(f,VerdictStep.Archive),"no archive from village");
        q.InTribunal=true;
        f=Encounter.TribunalFight(q,0,false);
        for(int j=0;j<rate*2;j++)f.Tick(dt,0,1,false,false,false);
        Require(f.Player.Position.z>=-401.21f && q.NearVerdict(f) && !q.AdvanceVerdict(f,VerdictStep.Archive),"dark archive stays sealed");
        f.LightLantern(true);
        Require(q.AdvanceVerdict(f,VerdictStep.Archive),"archive seal");
        f=Encounter.TribunalFight(q,0,false);
        for(int i=0;i<5 && f.Alive>0;i++)
        {
            int alive=f.Alive;
            f.Player.Position=q.VerdictTarget(f)+new V(0,0,2.62f);
            for(int j=0;j<rate*18 && alive==f.Alive && !f.Finished;j++)f.Tick(dt,0,0,false,false,true,true,true);
            Require(f.Alive<alive,"jailer defeat");
            q.Record(f);
            int left=f.Alive;
            f=Encounter.TribunalFight(q,0,false);
            Require(f.Alive==left,"no jailer respawn");
        }
        Require(q.Verdict==VerdictStep.Challenge && q.JailersSlain==31,"boss unlock");
        for(int tries=0;tries<2;tries++)
        {
            var duel=Encounter.TribunalFight(q,0,true);
            int health=duel.Health;
            duel.Tick(.4f,1,0,false,true,true,true,true);
            Require(duel.BossFilm>0 && duel.Time==0 && duel.Casts==0,"opening locks attacks");
            duel.EndBossCut();
            duel.Mobs[0].Hp=Encounter.SentencerHp/2+1;
            duel.Player.Position=duel.Mobs[0].Position+new V(0,0,2);
            duel.Tick(dt,0,0,false,false,false,true);
            Require(duel.Forgery && !duel.LanternLit && duel.BossFilm>0 && duel.Mobs[0].Hp==Encounter.SentencerHp/2,"half health stops burst");
            duel.Tick(.63f,1,1,false,false,true);
            Require(duel.EdictTime==Encounter.EdictLimit && duel.Health==health,"decree clock paused");
            duel.EndBossCut();
            duel.Player.Position=duel.Original+new V(0,0,1.82f);
            for(int j=0;j<rate;j++)duel.Tick(dt,0,0,false,false,true,true,true);
            Require(duel.Forgery && !duel.CanBreakSeal && duel.Casts==0,"darkness conceals seal");
            if(tries==0)
            {
                duel.LightLantern(true);
                for(int j=0;j<rate && duel.Forgery;j++)duel.Tick(dt,0,0,false,false,true);
                Require(!duel.Forgery && duel.EdictBurst>0 && duel.Health==health && duel.Mobs[0].Hp==Encounter.SentencerHp/2,"charm breaks original without killing boss");
            }
            else
            {
                for(int j=0;j<rate*10 && duel.Forgery;j++)duel.Tick(dt,0,0,false,false,false);
                Require(!duel.Forgery && duel.Health<health && duel.EdictBurst==0,"missed verdict resolves and resumes");
            }
        }
        f=Encounter.TribunalFight(q,0,true);
        f.Health=1;
        for(int j=0;j<rate*5 && !f.Finished;j++)f.Tick(dt,0,0,false,false,false);
        q.Record(f);
        Require(f.Finished && q.Verdict==VerdictStep.Challenge,"retry without waves");
        f=Encounter.TribunalFight(q,0,true);
        for(int j=0;j<rate*70 && !f.Finished && f.Alive>0;j++)
        {
            float w=f.Mobs[0].Warning;
            bool roll=w>0 && w<.22f;
            f.Tick(dt,roll?(f.Player.Position.x>0?-1:1):0,0,false,roll,true,true,true);
        }
        q.Record(f);
        Require(q.Verdict==VerdictStep.Scroll && f.Waves>=2 && !f.Finished,"dodge and defeat sentencer");
        f=Encounter.TribunalFight(q,0,false);
        Require(!q.AdvanceVerdict(f,VerdictStep.Scroll),"no remote verdict");
        f.Player.Position=Tribunal.Desk+new V(0,0,1);
        f.LightLantern(false);
        Require(!q.AdvanceVerdict(f,VerdictStep.Scroll),"hidden writing");
        f.LightLantern(true);
        Require(q.AdvanceVerdict(f,VerdictStep.Scroll) && !q.AdvanceVerdict(f,VerdictStep.Scroll) &&
            q.TotalXp==xp+1285+FerryQuests.VerdictXp && q.Coins==coins+FerryQuests.VerdictCoins &&
            q.Potions==pots+FerryQuests.VerdictPotions,"verdict paid once");
        Console.WriteLine("PASS: Tribunal, five jailers, retry, dodge, hidden writing, one reward at "+rate);
    }
    static void CheckRescue(FerryQuests q,int rate)
    {
        float dt=1f/rate;
        q.InVale=q.InBeyond=q.InTribunal=true;
        q.Answer=AnswerStep.Chains;
        int peakHp=0;
        for(int stage=1;stage<=3;stage++)
        {
            int id=(stage+rate)%3;
            V pos=FerryQuests.Shackles[id]+new V(0,0,2);
            var f=Encounter.TribunalFight(q,0,false);
            f.Player.Position=pos;
            f.LightLantern(true);
            Require(q.AdvanceAnswer(f,AnswerStep.Chains),"open a single seal");
            f=Encounter.TribunalFight(q,0,false);
            f.Player.Position=pos;
            var m=f.Mobs[id];
            Require(f.ShackleStage==stage && m.Hp>peakHp && f.Alive==1,"guard order independent of position");
            peakHp=m.Hp;
            for(int j=0;j<rate*4 && m.Warning<=0;j++)f.Tick(dt,0,0,false,false,false);
            Require(m.Warning>0,"start chain");
            f.Player.Position=Tribunal.Exit;
            f.Tick(dt,0,0,false,false,false);
            Require(f.ChainBeat==0 && m.Warning==0 && !f.ChainFan,"cancel on retreat");
            f=Encounter.TribunalFight(q,0,false);
            f.Player.Position=pos;
            m=f.Mobs[id];
            for(int i=0;i<rate*8 && f.ChainStun==0 && !f.Finished;i++)
            {
                bool roll=f.ChainBeat==stage && m.Warning>0 && m.Warning<.078f;
                if(roll && stage==3)Require(f.ChainFan && (f.ChainMark(m,1)-m.Strike).Length>2.8f,"fan");
                f.Tick(dt,0,0,false,roll,false);
            }
            Require(f.ChainStun>0 && f.PerfectDodges==1 && f.ChainBeat==0,"interrupt chain on perfect roll "+stage);
            for(int i=0;i<rate*26 && f.Alive>0 && !f.Finished;i++)
                f.Tick(dt,0,0,false,m.Warning>0 && m.Warning<.09f,true,true,true);
            q.Record(f);
            Require(f.Alive==0 && q.FreedGuards==q.BrokenChains,"free chain "+stage);
        }
        Require(q.Answer==AnswerStep.Writ,"three victories unlock release");
        q.InBeyond=q.InTribunal=false;
        q.OnRoad=true;
        q.Answer=AnswerStep.Father;
        var road=Encounter.RoadFight(q,0,false);
        road.Player.Position=Yucheon.Father+new V(0,0,1);
        Require(q.AdvanceAnswer(road,AnswerStep.Father) && q.HasFatherKnot,"father free");
        road.Player.Position=FerryQuests.Scribe;
        int xp=q.TotalXp;
        Require(q.AdvanceAnswer(road,AnswerStep.Ledger) && !q.AdvanceAnswer(road,AnswerStep.Ledger)
            && q.TotalXp==xp+FerryQuests.AnswerXp && FerryQuests.ErasedNames==69,"ledger and one payout");
        Console.WriteLine("PASS: answer rescue, retreat, perfect counters and ledger at "+rate);
    }
    static void CheckWolha(FerryQuests q,int rate)
    {
        Require(!q.WolhaOpen,"Wolha requires a reunion");
        CheckRescue(q,rate);
        q.InVale=q.OnRoad=true;
        var f=Encounter.RoadFight(q,0,false);
        f.Player.Position=Yucheon.Father+new V(0,0,1.8f);
        Require(q.AdvanceMoon(f,WolhaStep.Offer) && !q.AdvanceMoon(f,WolhaStep.Scribe),"father then scribe");
        f.Player.Position=FerryQuests.Scribe;
        Require(q.AdvanceMoon(f,WolhaStep.Scribe),"take ledger");
        q.OnRoad=false;
        f=Encounter.ValeFight(q.TotalXp,Yucheon.Pass-new V(0,0,3),0,false);
        f.Player.Yaw=0;
        for(int i=0;i<rate*4;i++)f.Explore(1f/rate,-1,0,false,false);
        for(int i=0;i<rate*4 && !q.MoonNear(f);i++)f.Explore(1f/rate,0,-1,false,false);
        Require(q.MoonNear(f) && !q.AdvanceMoon(f,q.Moon),"pass reachable from northern road");
        q.InWolha=true;
        f=Encounter.MoonFight(q,0);
        for(int j=0;j<3;j++)
        {
            int id=(j+rate/10)%3;
            V goal=Wolha.Clues[id]+new V(id==1?1.62f:-1.62f,0,0);
            for(int i=0;i<rate*18 && (goal-f.Player.Position).Length>.18f;i++)
            {
                V v=(goal-f.Player.Position).Unit.Turn(-f.Player.Yaw);
                f.Tick(1f/rate,v.x,v.z,false,false,false);
            }
            f.LightLantern(false);
            Require(!q.AdvanceMoon(f,WolhaStep.Memories),"hidden memory");
            f.LightLantern(true);
            Require(q.AdvanceMoon(f,WolhaStep.Memories) && !q.AdvanceMoon(f,WolhaStep.Memories),"walk to memory "+id+" at "+rate);
        }
        f=Encounter.MoonFight(q,0);
        Require(q.Moon==WolhaStep.Hunt && f.Alive==6,"six nameless");
        f.Player.Position=Wolha.Haunts[1];
        f.Tick(.1f,0,0,false,false,false);
        Require(f.Pursuers>0,"nameless pursue");
        f.Player.Position=Wolha.Exit;
        for(int j=0;j<rate;j++)f.Tick(1f/rate,0,0,false,false,false);
        Require(f.Pursuers==0 && q.MoonNear(f),"return to pass");
        q.LostNames=63;q.Moon=WolhaStep.Book;
        f=Encounter.MoonFight(q,0);f.Player.Position=Wolha.Register;
        f.LightLantern(true);
        Require(q.AdvanceMoon(f,WolhaStep.Book),"open book");
        f=Encounter.MoonFight(q,0);
        // Leave the slip alone on a separate attempt. A missed chain must be
        // followed by a perpendicular pass, and the seal must expire on its own.
        var retry=Encounter.MoonFight(q,0);
        retry.EndBossCut();
        retry.Mobs[0].Hp=Encounter.InkHp/2+1;
        for(int j=0;j<rate*6 && !retry.TornRegister;j++)
        {
            if(retry.Veiled)retry.LightLantern(true);
            retry.Tick(1f/rate,0,0,false,false,true);
        }
        Require(retry.TornRegister && retry.BossFilm>0,"reach register cut on retry");
        retry.EndBossCut();
        retry.Tick(.05f,0,0,false,false,false,true,false);
        Require(retry.LotusCasts==0 && !retry.NameVisible,"blocked skill and hidden slip");
        V firstAxis=new V();
        bool backstroke=false;
        for(int j=0;j<rate*9 && !retry.Finished;j++)
        {
            if(!retry.Chains && retry.Mobs[0].Warning>0)
                retry.Player.Position=Wolha.Court+(retry.Mobs[0].Strike-Wolha.Court)*-.72f;
            if(retry.Chains && retry.Mobs[0].Warning>0)
            {
                if(!retry.ReturnStroke)firstAxis=retry.ChainAxis;
                else if(!backstroke)
                {
                    Require(firstAxis.Length>.99f && Math.Abs(V.Dot(firstAxis,retry.ChainAxis))<.001f,"perpendicular brush");
                    backstroke=true;
                    retry.Player.Position=Wolha.Walk(retry.Mobs[0].Strike-firstAxis*2.4f,true);
                }
            }
            retry.Tick(1f/rate,0,0,false,false,false);
            if(retry.MemoryTime==0 && backstroke)break;
        }
        Require(backstroke && retry.StolenSkill==0 && retry.NamesSaved==0,"timed seal recovery "+rate+" hp="+retry.Health+" return="+backstroke+" waves="+retry.Waves+" seal="+retry.StolenSkill+" left="+retry.MemoryTime);
        Require(f.BossFilm==Encounter.BrushIntro,"brush introduction");
        int veils=0,cuts=0;
        for(int j=0;j<rate*65 && f.Alive>0 && !f.Finished;j++)
        {
            if(f.BossFilm>0 && f.TornRegister)
            {
                Require(f.Mobs[0].Hp==Encounter.InkHp/2 && f.StolenSkill==1 && !f.LanternLit,"phase threshold");
                int hp=f.Health;
                f.Tick(.2f,1,1,false,true,true,true,true);
                Require(f.Health==hp && f.MemoryTime==7,"freeze during broken register");
                f.EndBossCut();cuts++;
                f.LightLantern(true);
                Require(f.NameVisible,"name slip");
                f.Player.Position=f.NameSlip;f.Tick(1f/rate,0,0,false,false,false);
                Require(f.StolenSkill==0 && f.NamesSaved==1,"recover sealed skill");
            }
            if(f.Veiled)
            {
                Require(f.Blackout>0,"name wiped");
                int before=f.Mobs[0].Hp;
                f.Tick(.1f,0,0,false,false,true,true,true);
                Require(f.Mobs[0].Hp==before,"hidden boss cannot be hit");
                f.LightLantern(true);veils++;
            }
            if(j%rate==0 && f.Health<125)q.Drink(f);
            bool roll=f.Mobs[0].Warning>0 && f.Mobs[0].Warning<.22f;
            f.Tick(1f/rate,roll?(f.Player.Position.x>0?-1:1):0,0,false,roll,j>rate*5,j>rate*5,j>rate*5);
        }
        q.Record(f);
        Require(cuts==1 && f.StolenSkill==0 && veils==2 && q.Moon==WolhaStep.Read,"brush boss at "+rate+" hp "+f.Health+" enemy "+f.Mobs[0].Hp);
        f=Encounter.MoonFight(q,0);
        int xp=q.TotalXp,pots=q.Potions,coins=q.Coins;
        Require(q.AdvanceMoon(f,WolhaStep.Read) && !q.AdvanceMoon(f,WolhaStep.Read) && q.HasJadeRing &&
            q.TotalXp==xp+2200 && q.Potions==pots+8 && q.Coins==coins+5,"one Wolha reward");
        CheckDreamRoads(q,f,rate);
        q.InWolha=q.InVale=false;
        Console.WriteLine("PASS: Wolha walk, memories, aggro, boss, blackout, relight and reward at "+rate);
    }
    static void CheckDreamRoads(FerryQuests q,Encounter f,int rate)
    {
        float dt=1f/rate;
        var bank=new Encounter(false,1950,true);
        bank.Player.OpenField=bank.Player.Willow=true;
        bank.Player.Position=WillowBank.Landing;
        bank.Tick(dt,0,0,false,false,false);
        Require(bank.Training && (FerryQuests.Survivor-FerryQuests.Healer).Length>47,"safe landing and long route");
        bank.Player.Position=Encounter.Causeway[0];
        for(int j=0;j<rate*2;j++)bank.Tick(dt,0,0,false,false,false);
        Require(bank.Pursuers==1 && bank.Health<bank.Hero.MaxHealth,"causeway contact");
        bank.Player.Position=new V(0,0,86);
        bank.Tick(dt,0,0,false,false,false);
        Require(bank.Mobs[0].Temperament!=Encounter.Temper.Chase,"first spirit returns");
        bank.Player.Position=FerryQuests.Survivor;
        bank.Tick(dt,0,0,false,false,false);
        Require(bank.Pursuers==0 && bank.Training,"safe at Darae");
        bank.Player.Position=Encounter.Causeway[2];
        for(int j=0;j<rate*5 && bank.FieldKills==0;j++)bank.Tick(dt,0,0,false,false,true,true,true);
        Require(bank.FieldKills>0 && bank.Hero.Total>1950,"road xp");
        f=Encounter.MoonFight(q,0);
        f.Player.Position=Wolha.RoadSouls[0];
        f.Tick(dt,0,0,false,false,false);
        Require(f.Pursuers==1 && !q.DreamNear(f),"Wolha approach");
        f.Player.Position=DreamGarden.Scribe;
        f.Tick(dt,0,0,false,false,false);
        Require(f.Pursuers==0 && q.AdvanceDream(f,DreamStep.Offer),"scribe accepts once");
        q.InWolha=false;q.InGarden=true;
        f=Encounter.GardenFight(q,0);
        for(int j=0;j<rate*12 && f.Player.Position.z> -545.7f;j++)f.Tick(dt,0,1,false,false,false);
        Require(f.Player.Position.z< -545,"through gate");
        for(int i=0;i<3;i++)
        {
            f.Player.Position=DreamGarden.Memories[i];
            f.LightLantern(false);
            Require(!q.AdvanceDream(f,q.Dream),"hidden clue");
            f.LightLantern(true);
            Require(q.AdvanceDream(f,q.Dream),"childhood clue");
        }
        f=Encounter.GardenFight(q,0);
        for(int i=0;i<6;i++)
        {
            if(f.Mobs[i].Hp<=0)continue;
            f.Player.Position=DreamGarden.Haunts[i]+new V(0,0,1.72f);
            for(int j=0;j<rate*15 && f.Mobs[i].Hp>0 && !f.Finished;j++)
            {
                if(j%rate==0 && f.Health<140)q.Drink(f);
                f.Tick(dt,0,0,false,false,true,true,true);
            }
            q.Record(f);
            Require(!f.Finished && f.Mobs[i].Hp==0,"dream hunt "+i+" at "+rate);
        }
        f.Player.Position=DreamGarden.Plum;
        Require(q.Nightmares==63 && q.AdvanceDream(f,DreamStep.Call),"boss unlocked");
        f=Encounter.GardenFight(q,0);
        Require(f.BossFilm>0 && !f.Nightmare,"dream title");
        // Compare the same spot on the edge of the delayed strike with and without light.
        for(int attempt=0;attempt<2;attempt++)
        {
            var test=Encounter.GardenFight(q,0);
            test.EndBossCut();
            test.Mobs[0].Hp=Encounter.LordHp/2+1;
            for(int j=0;j<rate*7 && !test.Nightmare;j++)
            {
                if(test.Veiled)test.LightLantern(true);
                test.Tick(dt,0,0,false,false,true);
            }
            Require(test.Nightmare && !test.LanternLit,"dream darkness");
            test.EndBossCut();
            for(int j=0;j<rate*5 && test.SleepEcho==0;j++)test.Tick(dt,0,0,false,false,false);
            Require(test.SleepEcho>0,"shadow after missed dodge");
            int health=test.Health;
            test.Player.Position=test.SleepMark+new V(2.1f,0,0);
            test.LightLantern(attempt==1);
            for(int j=0;j<rate*2 && test.SleepEcho>0;j++)test.Tick(dt,0,0,false,false,false);
            Require(test.SleepEcho==0 && (attempt==0?test.Health<health && test.Slow>0:test.Health==health),"lit shadow radius");
        }
        int veils=0,breaks=0;
        bool cutting=false;
        for(int j=0;j<rate*75 && f.Alive>0 && !f.Finished;j++)
        {
            if(f.Nightmare && f.BossFilm>0)
            {
                if(!cutting)breaks++;
                cutting=true;
                Require(!f.LanternLit && f.Mobs[0].Hp==Encounter.LordHp/2 && f.InkLeft==0 && f.SleepEcho==0,"nightmare pause");
            }
            else cutting=false;
            if(f.Veiled){veils++;f.LightLantern(true);}
            var m=f.Mobs[0];
            bool roll=m.Warning>0 && m.Warning<.22f;
            if(j%rate==0 && f.Health<125)q.Drink(f);
            // Step out of the last pool as well as the new telegraph.
            V d=f.InkCenter-f.Player.Position;
            V step=f.InkLeft>0 && d.Length<2.57f && !roll?d.Unit:new V();
            f.Tick(dt,roll?(f.Player.Position.x>0?-1:1):step.x,step.z,false,roll,true,true,true);
        }
        q.Record(f);
        Require(breaks==1 && veils==2 && q.Dream==DreamStep.Mother,"dream victory at "+rate+" hp "+f.Health+" boss "+f.Mobs[0].Hp+" calls "+f.Calls+" veils "+veils+" step "+q.Dream+" potions "+q.Potions+" rolls "+f.Rolls);
        f=Encounter.GardenFight(q,0);
        int xp=q.TotalXp,pots=q.Potions,coins=q.Coins;
        Require(q.AdvanceDream(f,DreamStep.Mother) && !q.AdvanceDream(f,DreamStep.Mother) &&
            q.SilverPin && q.TotalXp==xp+2500 && q.Potions==pots+10 && q.Coins==coins+5,"one dream reward");
        q.InGarden=false;
        Console.WriteLine("PASS: Dream, road aggro/leash, 3 clues, 6 hunts, 2 veils, reunion and reward at "+rate);
    }
    static void CheckWitness(FerryQuests q,int rate)
    {
        Require(q.WitnessOpen && !q.HasTestimony,"witness after verdict");
        q.InTribunal=q.InBeyond=q.InTemple=q.InVale=q.Across=false;
        var f=new Encounter(false,q.TotalXp,training:true);
        f.Player.OpenField=true;
        f.Player.Position=new V(0,0,-7.8f);
        int xp=q.TotalXp,coins=q.Coins,pots=q.Potions;
        Require(!q.AdvanceWitness(f,QuestStage.Available),"no remote offer");
        WalkTo(f,0,-21,rate);
        WalkTo(f,FerryQuests.Arrival.x,FerryQuests.Arrival.z,rate);
        Require(q.AdvanceWitness(f,QuestStage.Available) && !q.AdvanceWitness(f,QuestStage.Accepted),"inn offer");
        WalkTo(f,0,-21,rate);
        WalkTo(f,0,FerryQuests.WetBoards.z,rate);
        WalkTo(f,FerryQuests.WetBoards.x+1,FerryQuests.WetBoards.z,rate);
        f.LightLantern(false);
        Require(!q.AdvanceWitness(f,QuestStage.Accepted),"footprints need lantern");
        f.LightLantern(true);
        Require(q.AdvanceWitness(f,QuestStage.Accepted) && !q.AdvanceWitness(f,QuestStage.Ready),"recover memory on pier");
        WalkTo(f,0,FerryQuests.WetBoards.z,rate);
        WalkTo(f,0,-21,rate);
        WalkTo(f,FerryQuests.Arrival.x,FerryQuests.Arrival.z,rate);
        Require(q.AdvanceWitness(f,QuestStage.Ready) && q.HasTestimony && !q.AdvanceWitness(f,QuestStage.Ready)
            && q.TotalXp==xp+FerryQuests.WitnessXp && q.Coins==coins+FerryQuests.WitnessCoins
            && q.Potions==pots+FerryQuests.WitnessPotions,"testimony and reward once");
        Console.WriteLine("PASS: Witness, walk from landing to inn and back to trail, lantern and receipt at "+rate);
    }
    static void CheckNames(FerryQuests q,Encounter f,int rate)
    {
        int xp=q.TotalXp,pots=q.Potions,coins=q.Coins;
        float dt=1f/rate;
        for(int j=0;j<rate*5 && !q.NearName(f);j++)f.Tick(dt,0,1,false,false,false);
        Require(q.AdvanceName(f,NameStep.Offer,-1) && !q.AdvanceName(f,NameStep.Offer,-1),"enter and accept at the second gate");
        for(int j=0;j<3;j++)
        {
            int id=(j+rate)%3;
            f.Player.Position=StillTown.Plates[id];
            f.LightLantern(false);
            Require(!q.AdvanceName(f,NameStep.Search,id),"hidden tablet");
            f.LightLantern(true);
            Require(q.AdvanceName(f,NameStep.Search,id) && !q.AdvanceName(f,NameStep.Search,id),"single tablet");
            f=Encounter.TempleFight(q,0,false);
            Require(f.Alive==(j==2?1:0),"spawn only on third tablet");
        }
        f.Player.Position=StillTown.Square+new V(0,0,2);
        for(int j=0;j<rate*30 && !f.Finished;j++)f.Tick(dt,0,0,false,false,false);
        q.Record(f);
        Require(f.Health==0 && q.Names==NameStep.Shade,"loss keeps tablets");
        f=Encounter.TempleFight(q,0,false);
        f.Player.Position=StillTown.Square+new V(0,0,2);
        bool darkness=false,mask=false,entry=false;
        for(int j=0;j<rate*60 && f.Alive>0 && !f.Finished;j++)
        {
            if(f.BossFilm>0)
            {
                int life=f.Mobs[0].Hp;
                if(f.Unmasked){mask=true;Require(life==Encounter.MaskHp,"mask threshold");}
                else entry=true;
                f.Tick(dt,0,0,false,true,true,true,true);
                Require(f.Mobs[0].Hp==life,"cut protected");
                continue;
            }
            if(f.Shrouded){
                int skill=f.StolenSkill,c=skill==1?f.LotusCasts:f.BrandCasts;
                Require(skill==(f.Unmasked?2:1) && !f.ShowFragment,"stolen");
                f.LightLantern(true);
                f.Tick(dt,0,0,false,false,false,skill==1,skill==2);
                Require(f.ShowFragment && c==(skill==1?f.LotusCasts:f.BrandCasts),"skill sealed");
                for(int step=0;step<rate*3 && f.StolenSkill!=0;step++)
                {
                    V toward=(f.LostAt-f.Player.Position).Turn(-f.Player.Yaw).Unit;
                    f.Tick(dt,toward.x,toward.z,false,false,false);
                }
                Require(f.StolenSkill==0 && f.RecallGlow>0 && (skill==1?f.LotusCooldown:f.BrandCooldown)==0,"remember");

                Require(f.BannerTarget==0 && f.MaximumHp(0)==Encounter.OblivionHp && f.EnemyName(0)=="망각귀","banner during warning");
                darkness=true;f.LightLantern(true);}
            bool roll=f.Mobs[0].Warning>0 && f.Mobs[0].Warning<.21f;
            f.Tick(dt,roll?(f.Player.Position.x>0?-1:1):0,0,false,roll,true,true,true);
        }
        q.Record(f);
        Require(darkness && entry && mask && f.MemoriesRecovered==2 && f.Alive==0 && q.Names==NameStep.Restore && q.TotalXp==xp+Encounter.OblivionXp,"fight and relight "+rate+" hp "+f.Health+" enemy "+f.Mobs[0].Hp);
        for(int j=2;j>=0;j--)
        {
            f=Encounter.TempleFight(q,0,false);
            f.Player.Position=StillTown.Owners[j];
            Require(f.Alive==0 && q.AdvanceName(f,NameStep.Restore,j) && !q.AdvanceName(f,NameStep.Restore,j),"one name each");
        }
        f.Player.Position=StillTown.Seoyul;
        Require(q.AdvanceName(f,NameStep.Report,-1) && !q.AdvanceName(f,NameStep.Report,-1) &&
            q.TotalXp==xp+Encounter.OblivionXp+FerryQuests.NamesXp && q.Potions==pots+FerryQuests.NamesPotions &&
            q.Coins==coins+FerryQuests.NamesCoins,"one village payout");
        Require(f.BannerTarget==Encounter.NoEnemy && q.ForgottenOpen && !q.NearForgotten(f),"village unlock and quiet HUD");
        xp=q.TotalXp;pots=q.Potions;coins=q.Coins;
        for(int i=0;i<5;i++)
        {
            var step=(ForgottenStep)i;
            f=Encounter.TempleFight(q,0,false);
            Require(!q.AdvanceForgotten(f,step,2),"no remote memory");
            f.Player.Position=q.ForgottenTarget;
            f.LightLantern(false);
            if(q.AtRecollection)Require(!q.AdvanceForgotten(f,step,2),"invisible memory");
            f.LightLantern(true);
            if(step==ForgottenStep.Willow)Require(!q.AdvanceForgotten(f,step,1),"loose knot");
            Require(q.AdvanceForgotten(f,step,2) && !q.AdvanceForgotten(f,step,2),"one memory at a time");
        }
        Require(q.Forgotten==ForgottenStep.Complete && q.TotalXp==xp+FerryQuests.ForgottenXp &&
            q.Potions==pots+FerryQuests.ForgottenPotions && q.Coins==coins+FerryQuests.ForgottenCoins,"memory payout");
        CheckVerdict(q,f,rate);
        CheckWitness(q,rate);
        CheckWolha(q,rate);
        Console.WriteLine("PASS: Forgotten Child, lantern, knots and one reward at "+rate);
        Console.WriteLine("PASS: Nameless Village, three plates, loss, darkness, dodge, return names and reward at "+rate);
    }
    static void CheckTemple()
    {
        foreach(int rate in new[]{24,30,45,60,90,120})
        {
            float dt=1f/rate;
            var q=new FerryQuests{Main=QuestStage.Complete,Delivery=QuestStage.Complete,Hunt=QuestStage.Complete,
                Guest=QuestStage.Complete,Lights=CrossingStep.Complete,Flood=FloodStep.Complete,
                Shrine=ShrineStep.Complete,Echo=EchoStep.Complete,Paper=PaperStep.Complete,Send=SendStep.Complete,
                Ledger=LedgerStep.Complete,Missing=MissingStep.Complete,TotalXp=9300};
            var f=Encounter.ValeFight(q.TotalXp,MistVale.Elder,0,false);
            f.LightLantern(true);
            Require(!q.AdvanceTemple(f,TempleStep.Offer),"locked before reunion");
            q.Station=StationStep.Complete;
            Require(q.AdvanceTemple(f,TempleStep.Offer) && !q.AdvanceTemple(f,TempleStep.Offer),"accept once");
            int seen=0;
            foreach(int i in new[]{2,0,1})
            {
                f=Encounter.TempleFight(q,0,false);
                Require(!q.AdvanceTemple(f,TempleStep.Stones) && !q.NearStation(f),"wrong map/position");
                f.Player.Position=Ruins.Stones[i]+new V(0,0,1.65f);
                f.LightLantern(false);
                Require(!q.AdvanceTemple(f,TempleStep.Stones),"stone in darkness");
                f.LightLantern(true);
                seen|=1<<i;
                Require(q.AdvanceTemple(f,TempleStep.Stones) && !q.AdvanceTemple(f,TempleStep.Stones) && q.LitStones==seen,"stone once");
            }
            Require(q.Temple==TempleStep.Challenge && !q.AdvanceTemple(f,TempleStep.Unseal),"closed before boss");
            var phase=Encounter.TempleFight(q,0,true);
            phase.EndBossCut();
            phase.TestBossHit(Encounter.GatekeeperHp*2);
            Require(phase.BrokenVow && phase.BossFilm>0 && phase.Mobs[0].Hp==590 && phase.Alive==1,"heavy hit cannot skip second phase");
            phase.EndBossCut();
            Require(phase.BossFilm==0 && phase.BrokenVow && !phase.Finished,"skip keeps vow broken");
            foreach(bool stay in new[]{true,false})
            {
                var test=Encounter.TempleFight(q,0,true);
                test.EndBossCut();
                for(int j=0;j<rate*5 && test.Mobs[0].Warning==0;j++)test.Tick(dt,0,0,false,false,false);
                Require(test.Mobs[0].Warning>0 && !test.StaffSweep,"first staff windup");
                if(!stay)test.Player.Position=Ruins.Court;
                int start=test.Health;
                for(int j=0;j<rate*4 && (test.TemplePulses==0 || test.PulseLeft>0);j++)test.Tick(dt,0,0,false,false,false);
                Require(test.TemplePulses==1 && start-test.Health==(stay?56:47),"one staff or wave hit at "+rate);
            }
            f=Encounter.TempleFight(q,0,true);
            for(int j=0;j<rate*45 && !f.Finished;j++)f.Tick(dt,0,0,false,false,false);
            q.Record(f);
            Require(f.Health==0 && q.Temple==TempleStep.Challenge && q.LitStones==7,"defeat keeps stones");
            f=Encounter.TempleFight(q,0,true);
            for(int j=0;j<rate*30 && f.SoulBell<=0 && !f.Finished;j++)
                f.Tick(dt,0,0,false,false,true,true,true);
            Require(f.SoulBell>0 && !f.LanternLit,"bell snuffs lantern");
            int health=f.Health,bossHp=f.Mobs[0].Hp;
            f.Player.Position=f.Refuge;
            while(f.SoulBell>0 && !f.Finished)f.Tick(dt,0,0,false,false,true,true,true);
            Require(f.Health==Math.Max(0,health-98) && f.LastHurt==98 && f.Mobs[0].Hp==bossHp,"unlit shelter at "+rate+" health "+health+" to "+f.Health+" boss "+bossHp+" to "+f.Mobs[0].Hp);
            f=Encounter.TempleFight(q,0,true);
            int cuts=0;
            for(int j=0;j<90*rate && !f.Finished;j++)
            {
                if(f.BossFilm>0)
                {
                    cuts++;
                    int hpBefore=f.Health;
                    float timer=f.Time;
                    while(f.BossFilm>0)f.Tick(dt,1,0,false,true,true,true,true);
                    Require(f.Time==timer && hpBefore==f.Health && f.Mobs[0].Hp==Encounter.GatekeeperHp/cuts,"gate cut freezes combat");
                    continue;
                }
                bool bell=f.SoulBell>0;
                if(bell)f.LightLantern(true);
                V dir=bell?(f.Refuge-f.Player.Position).Unit.Turn(-f.Player.Yaw):new V();
                bool move=bell && !f.SafeFromBell;
                bool roll=!bell && f.Mobs[0].Warning>0 && f.Mobs[0].Warning<.23f && f.Player.Cooldown<=0;
                int hp=f.Health;
                f.Tick(dt,move?dir.x:0,move?dir.z:0,false,roll,true,true,true);
                if(bell && f.SoulBell==0)Require(f.SafeFromBell && hp==f.Health,"protected at chime");
            }
            q.Record(f);
            Require(cuts==2 && f.BrokenVow && f.TwinCasts>0 && f.TemplePulses>0 && f.Bells==2 && q.Temple==TempleStep.Unseal && q.TotalXp==9820,"keeper and bell "+rate+" hp "+f.Health);
            f=Encounter.TempleFight(q,0,false);
            f.Player.Position=Ruins.Door+new V(0,0,1.63f);
            f.LightLantern(false);
            Require(!q.AdvanceTemple(f,TempleStep.Unseal),"sealed without lantern");
            f.LightLantern(true);
            int pots=q.Potions,coins=q.Coins;
            Require(q.AdvanceTemple(f,TempleStep.Unseal) && !q.AdvanceTemple(f,TempleStep.Unseal) &&
                q.TotalXp==11170 && q.Coins==coins+3 && q.Potions==pots+7,"one gate payout");
            f=Encounter.TempleFight(q,0,false);
            f.Player.Position=Ruins.Door+new V(0,0,2);
            for(int j=0;j<rate*2;j++)f.Tick(dt,0,1,false,false,false);
            Require(f.Player.GateOpen && f.Player.Position.z< -279 && !f.Finished,"walk past the gate");
        }
        Console.WriteLine("PASS: temple lantern, stele order, defeat, phase change, staff pulse, twins, bell shelter, retry, opening and reward at six rates");
    }
    static void CheckStation()
    {
        foreach(int rate in new[]{24,30,45,60,90,120})
        {
            float dt=1f/rate;
            var q=new FerryQuests{Main=QuestStage.Complete,Delivery=QuestStage.Complete,Hunt=QuestStage.Complete,
                Guest=QuestStage.Complete,Lights=CrossingStep.Complete,Flood=FloodStep.Complete,
                Shrine=ShrineStep.Complete,Echo=EchoStep.Complete,Paper=PaperStep.Complete,Send=SendStep.Complete,
                Ledger=LedgerStep.Complete,TotalXp=7400};
            var f=Encounter.ValeFight(q.TotalXp,MistVale.Elder,0,false);
            Require(!q.StationOpen,"locked before rescues");
            q.Missing=MissingStep.Complete;
            f.LightLantern(true);
            Require(q.AdvanceStation(f,StationStep.Offer) && !q.AdvanceStation(f,StationStep.Offer),"station offer once");
            foreach(int i in new[]{2,0,1})
            {
                f=Encounter.RoadFight(q,0,false);
                Require(!q.AdvanceStation(f,StationStep.Seals),"require totem");
                f.Player.Position=Yucheon.Totems[i]+new V(0,0,1.35f);
                f.LightLantern(false);
                Require(!q.AdvanceStation(f,StationStep.Seals),"require light");
                f.LightLantern(true);
                Require(q.AdvanceStation(f,StationStep.Seals) && f.Alive==2,"two guards");
                q.Record(f);
                f=Encounter.RoadFight(q,0,false);
                Require(f.Alive==2,"guard reload");
                f.Player.Position=Yucheon.Totems[i]+new V(0,0,1.35f);
                for(int j=0;j<rate*20 && !f.Finished && f.Alive>0;j++)
                    f.Tick(dt,0,0,false,false,true,true,true);
                q.Record(f);
                Require(f.Alive==0 && (q.GuardKills&(3<<(2*i)))!=0,"guard pair");
            }
            Require(q.TotalXp==7910 && q.Station==StationStep.Duel,"six guards");
            f=Encounter.RoadFight(q,0,true);
            for(int i=0;i<rate*60 && !f.Finished;i++)f.Tick(dt,0,0,false,false,false);
            q.Record(f);
            Require(f.Health<=0 && q.Station==StationStep.Duel && f.Swings>0 && f.Charges>0,"duel defeat");
            f=Encounter.RoadFight(q,0,true);
            foreach(float x in new[]{-4.25f,-2.125f,0,2.125f,4.25f})
            {
                var probe=Encounter.RoadFight(q,0,true);
                while(probe.BossFilm>0)probe.Tick(dt,0,0,false,false,false);
                probe.TestBossHit(Encounter.GeneralHp*2);
                Require(probe.Dismounted && probe.Mobs[0].Hp==Encounter.GeneralHp/2,"phase cannot be skipped");
                while(probe.BossFilm>0)probe.Tick(dt,0,0,false,false,false);
                probe.TestBossHit(Encounter.GeneralHp*2);
                Require(probe.Columns && probe.Mobs[0].Hp==1,"ghost charge starts");
                int before=probe.Health;
                probe.Player.Position=Yucheon.Ring+new V(x,0,0);
                for(int i=0;i<rate*4 && probe.Columns;i++)probe.Tick(dt,0,0,false,false,false);
                bool gap=Math.Abs(x)==2.125f;
                Require(probe.Cavalry==1 && before-probe.Health==(gap?0:82),"ghost lane "+x+" at "+rate);
            }
            int landings=0;bool cut=false;
            Require(f.Mounted && f.BossFilm>0,"horse entry");
            for(int i=0;i<rate*85 && !f.Finished;i++)
            {
                if(f.Dismounted && f.BossFilm>0)
                {
                    if(!cut)landings++;
                    cut=true;
                    int health=f.Health;
                    float clock=f.Time;
                    f.Tick(dt,1,0,false,true,true,true,true);
                    Require(f.Mobs[0].Hp==Encounter.GeneralHp/2 && f.Health==health && f.Time==clock,"safe landing");
                    continue;
                }
                cut=false;
                if(f.Veiled)f.LightLantern(true);
                float warn=f.Mobs[0].Warning;
                bool dodge=warn>0 && warn<.23f && f.Player.Cooldown<=0;
                f.Tick(dt,dodge && f.Charging?1:0,0,false,dodge,true,true,true);
            }
            q.Record(f);
            Require(q.Station==StationStep.Father && q.TotalXp==8360 && landings==1 && f.Dismounted && f.Cavalry>0 && f.Shrouds>0 && f.Summons>0,
                "boss "+rate+" hp "+f.Health+" boss "+f.Mobs[0].Hp+" shrouds "+f.Shrouds+" guards "+f.Summons);
            f=Encounter.RoadFight(q,0,false);
            f.Player.Position=Yucheon.Father+new V(0,0,2);
            int coins=q.Coins,pots=q.Potions;
            Require(q.AdvanceStation(f,StationStep.Father) && !q.AdvanceStation(f,StationStep.Father) &&
                q.TotalXp==9560 && q.Coins==coins+3 && q.Potions==pots+7,"one reunion");
        }
        Console.WriteLine("PASS: seals, guards, reload, charge, sweep, defeat, retry, veil, summons, dismount, three cavalry lanes, two gaps, reunion and single reward at six rates");
    }
    static void CheckMissing()
    {
        foreach(int rate in new[]{24,30,45,60,90,120})
        {
            var q=new FerryQuests{Main=QuestStage.Complete,Delivery=QuestStage.Complete,Hunt=QuestStage.Complete,
                Guest=QuestStage.Complete,Lights=CrossingStep.Complete,Flood=FloodStep.Complete,
                Shrine=ShrineStep.Complete,Echo=EchoStep.Complete,Paper=PaperStep.Complete,Send=SendStep.Complete,TotalXp=6020};
            var f=Encounter.ValeFight(q.TotalXp,MistVale.Elder,0,false);
            f.LightLantern(true);
            Require(!q.AtMissing(f),"locked before ledger");
            q.Ledger=LedgerStep.Complete;
            Require(q.AdvanceMissing(f,MissingStep.Offer) && !q.AdvanceMissing(f,MissingStep.Offer),"offer once");
            f.Player.Position=Hollow.Witness;
            Require(q.AdvanceMissing(f,MissingStep.Witness),"returned witness");
            f.Player.Position=Hollow.Shoe;
            Require(q.AdvanceMissing(f,MissingStep.Shoe),"sandal");
            f.Player.Position=Hollow.Trail[3];
            Require(!q.FollowHooves(f),"no shortcut");
            for(int k=1;k<Hollow.Trail.Length;k++)
            {
                V a=Hollow.Trail[k-1],d=Hollow.Trail[k]-a;
                for(int j=0;j<100;j++)a=MistVale.Slide(a,a+d*.01f);
                Require((a-Hollow.Trail[k]).Length<.03f,"walkable hoof trail "+k);
                f.Player.Position=a;f.LightLantern(false);
                Require(!q.FollowHooves(f),"dark trail");
                f.LightLantern(true);
                Require(q.FollowHooves(f) && !q.FollowHooves(f),"lit trail "+k);
            }
            Require(q.Missing==MissingStep.Hunt && !q.AtMissing(f),"guarded house");
            for(int j=0;j<5;j++)
            {
                if((q.LostSlain&(1<<j))!=0)continue;
                f=Encounter.ValeFight(q.TotalXp,Hollow.Guards[j]+new V(0,0,1),0,false);
                q.RestoreLost(f);
                Require(f.Alive==9-Hollow.Count(q.LostSlain),"kill persistence");
                for(int tick=0;tick<rate*10 && f.Mobs[4+j].Hp>0 && !f.Finished;tick++)
                    f.Tick(1f/rate,0,0,false,false,true,tick==2,tick==6);
                q.Record(f);
                Require((q.LostSlain&(1<<j))!=0,"lost fight "+rate+" "+j);
            }
            Require(q.Missing==MissingStep.Rescue && q.LostSlain==31,"open rescue");
            f=Encounter.ValeFight(q.TotalXp,Hollow.Sister,0,false);
            f.LightLantern(true);
            Require(!q.AdvanceMissing(f,MissingStep.Sister),"no early sister");
            foreach(int index in new[]{2,0,1})
            {
                f.Player.Position=Hollow.Captives[index];
                Require(q.AdvanceMissing(f,MissingStep.Rescue) && !q.AdvanceMissing(f,MissingStep.Rescue),"individual rescue");
            }
            f.Player.Position=Hollow.Sister;
            f.LightLantern(false);
            Require(!q.AdvanceMissing(f,MissingStep.Sister),"dark charm");
            f.LightLantern(true);
            Require(q.AdvanceMissing(f,MissingStep.Sister),"sister safe");
            int xp=q.TotalXp,hp=q.Potions,coins=q.Coins;
            f.Player.Position=MistVale.Elder;
            Require(q.AdvanceMissing(f,MissingStep.Report) && !q.AdvanceMissing(f,MissingStep.Report) &&
                q.TotalXp==xp+900 && q.Coins==coins+2 && q.Potions==hp+6,"missing paid once");
        }
        Console.WriteLine("PASS: missing villagers, dark trail, ordered hoofprints, five ghosts, three rescues, sister and reward at six rates");
    }
    static void CheckLedger()
    {
        foreach(int rate in new[]{24,30,45,60,90,120})
        {
            float dt=1f/rate;
            var q=new FerryQuests{Main=QuestStage.Complete,Delivery=QuestStage.Complete,Hunt=QuestStage.Complete,
                Guest=QuestStage.Complete,Lights=CrossingStep.Complete,Flood=FloodStep.Complete,
                Shrine=ShrineStep.Complete,Echo=EchoStep.Complete,Paper=PaperStep.Complete,TotalXp=4420};
            var f=new Encounter(false,q.TotalXp,true);
            f.Player.Position=FerryQuests.Inn;
            Require(!q.AdvanceLedger(f,LedgerStep.Offer),"sendoff prerequisite");
            q.Send=SendStep.Complete;
            Require(q.AdvanceLedger(f,LedgerStep.Offer),"hostess offer");
            f=Encounter.ValeFight(q.TotalXp,MistVale.Elder,0,false);
            Require(!q.AdvanceLedger(f,LedgerStep.Elder),"dark memory");
            f.LightLantern(true);
            Require(q.AdvanceLedger(f,LedgerStep.Elder),"elder");
            f.Player.Position=MistVale.Ribbon;
            Require(q.AdvanceLedger(f,LedgerStep.Ribbon),"ribbon");
            f.Player.Position=MistVale.River;
            Require(!q.AdvanceLedger(f,LedgerStep.Stocking),"guarded river");
            for(int j=0;j<rate*8 && f.Mobs[0].Hp>0;j++)f.Tick(dt,0,0,false,false,true,j==2,j==3);
            Require(q.AdvanceLedger(f,LedgerStep.Stocking),"retrieved stocking");
            f.Player.Position=MistVale.Shrine;
            Require(q.AdvanceLedger(f,LedgerStep.Shard) && !q.AdvanceLedger(f,LedgerStep.Trial),"no trial bypass");
            V at=MistVale.Court+new V(0,0,3.2f);
            for(int attempt=0;attempt<2;attempt++)
            {
                var b=Encounter.ValeFight(q.TotalXp,at,0,true,(attempt+rate)%3);
                int lastBook=-1,checkedBooks=0;
                int before=q.TotalXp;
                bool clone=false;
                for(int j=0;j<rate*70 && !b.Finished;j++)
                {
                    if(b.Sealed && b.BossFilm<=0 && checkedBooks<b.Judgments)
                    {
                        Require(!b.LanternLit && !b.Lives(0) && !b.Lives(1) && b.Earned==0,"no hidden book hit or early payout");
                        Require(b.BoundPage!=lastBook && b.LastInk==(checkedBooks==1),"new book, ink phase");
                        lastBook=b.BoundPage;checkedBooks++;
                        var origin=b.Player.Position;
                        b.Player.Position=Encounter.Pages[(b.BoundPage+1)%3];
                        b.LightLantern(true);
                        b.Tick(dt,0,0,false,false,true,true,true);
                        Require(!b.Lives(1) && b.Mobs[1].Hp==Encounter.SealHp,"decoy protected");
                        b.Player.Position=origin;
                    }
                    if(b.Veiled && b.BossFilm<=0){clone|=!b.Sealed;b.LightLantern(true);}
                    V seek=b.PageSeen && !b.PageInReach?(b.Mobs[1].Position-b.Player.Position).Unit.Turn(-b.Player.Yaw):new V();
                    bool dodge=b.Mobs[0].Warning>0 && b.Mobs[0].Warning<.23f;
                    bool cast=attempt>0 || !b.Sealed;
                    b.Tick(dt,seek.x,seek.z,false,dodge,cast,cast && j%rate==0,cast && j%rate==1);
                }
                q.Record(b);
                if(attempt==0)Require(b.Health==0 && b.Judgments==1 && q.Ledger==LedgerStep.Trial && before==q.TotalXp,"seal timeout");
                else Require(b.State==ActionState.Cleared && clone && b.BrokenSeals==2 && b.Earned==Encounter.WardenXp &&
                    q.Ledger==LedgerStep.Return,"warden clear "+rate+" "+b.State+" hp="+b.Health+" seals="+b.BrokenSeals+" calls="+b.Calls);
            }
            int earned=q.TotalXp,stock=q.Potions;
            f=Encounter.ValeFight(earned,MistVale.Elder,0,false);
            f.LightLantern(true);
            Require(q.AdvanceLedger(f,LedgerStep.Return) && !q.AdvanceLedger(f,LedgerStep.Return) &&
                q.TotalXp==earned+FerryQuests.LedgerXp && q.Potions==stock+FerryQuests.LedgerPotions,"ledger paid once");
            for(int i=0;i<4;i++)
            {
                f=Encounter.ValeFight(earned,MistVale.Haunts[i]+new V(0,0,1),0,false);
                for(int j=0;j<rate*2;j++)f.Tick(dt,0,0,false,false,false);
                Require(f.Health<f.Hero.MaxHealth && (i!=2 || f.Slow>0),"vale strike "+i);
                f.Player.Position=MistVale.Exit;
                for(int j=0;j<rate*4;j++)f.Tick(dt,0,0,false,false,false);
                Require(f.Pursuers==0 && f.Mobs[i].Temperament==Encounter.Temper.Watch,"vale return");
            }
        }
        Console.WriteLine("PASS: ledger, four spirits, veil, failed sentence, two seals and single payout at six rates");
    }
    static void CheckSendAndField()
    {
        foreach(int rate in new[]{20,24,30,45,60,90,120,144})
        {
            float dt=1f/rate;
            for(int extra=0;extra<2;extra++)
            {
                var tide=Encounter.Whirlpool(3580,0);
                tide.Tick(dt,0,0,false,false,true,true);
                Require(tide.Time==0 && tide.LotusCasts==0,"surge intro freezes inputs");
                tide.EndBossCut();
                tide.Mobs[0].Hp=Encounter.StormHp+tide.Hero.LotusPower+extra;
                tide.Tick(dt,0,0,false,false,false,true);
                Require(tide.Storm==(extra==0) && (tide.BossFilm>0)==tide.Storm,"30 percent threshold");
            }
            var still=Encounter.Whirlpool(3580,0);
            still.EndBossCut();
            for(int j=0;j<rate*6 && !still.Travelling;j++)still.Tick(dt,0,0,false,false,false);
            int safe=still.Health;
            Require(still.Travelling && safe>0,"wave begins at the spirit");
            still.Tick(.19f,0,0,false,false,false);
            Require(still.Health==safe,"no damage ahead of the wave");
            still.Tick(.64f,0,0,false,false,false);
            Require(still.Health==safe-still.LastHurt && still.Health>0,"only one hit on crossing");
            for(int j=0;j<rate*4 && !still.Mist;j++)still.Tick(dt,0,0,false,false,false);
            Require(still.Mist && !still.LanternLit,"dive extinguishes lantern");
            still.Tick(.44f,0,0,false,false,true,true,true);
            Require(still.Casts+still.LotusCasts+still.BrandCasts==0,"blind casts blocked");
            still.Tick(1.6f,0,0,false,false,false);
            Require(still.State==ActionState.Fallen && !still.Mist,"ambush resolves even without light");
            var q=new FerryQuests{Main=QuestStage.Complete,Delivery=QuestStage.Complete,
                Hunt=QuestStage.Complete,Guest=QuestStage.Complete,Lights=CrossingStep.Complete,
                TotalXp=3580,Potions=36,Across=true,Flood=FloodStep.Complete,Shrine=ShrineStep.Complete,Echo=EchoStep.Complete};
            var f=new Encounter(false,q.TotalXp,true);
            f.Player.Willow=f.Player.SurvivorVisible=f.Player.ChildrenHome=true;
            f.Player.Position=new V(1.6f,0,57.1f+Hill.RoadLength);
            Require(!q.AdvanceSend(f,SendStep.Offer),"no early sendoff");
            q.Paper=PaperStep.Complete;
            Require(q.AdvanceSend(f,SendStep.Offer),"sendoff available on existing save");
            WalkWillow(f,-3,54.9f);
            WalkWillow(f,-3.42f,52.37f);
            Require(!q.AdvanceSend(f,SendStep.Top),"dark house");
            f.LightLantern(true);
            Require(q.AdvanceSend(f,SendStep.Top),"wooden top");
            WalkWillow(f,-5.67f,51.82f);
            Require(q.AdvanceSend(f,SendStep.Shoes),"shoe");
            WalkWillow(f,-5.02f,49.96f);
            Require(q.AdvanceSend(f,SendStep.Coat) && !q.AdvanceSend(f,SendStep.Battle),"no boss bypass");
            var boss=Encounter.Whirlpool(q.TotalXp,0);
            int reveals=0;
            for(int i=0;i<rate*40 && !boss.Finished;i++)
            {
                if(boss.Mist && !boss.LanternLit)
                {
                    int hp=boss.Mobs[0].Hp;
                    boss.Tick(dt,0,0,false,false,true,false,true);
                    Require(boss.Mobs[0].Hp==hp,"fog protection");
                    boss.LightLantern(true);reveals++;
                }
                bool dodge=boss.Mobs[0].Warning>0 && boss.Mobs[0].Warning<.23f;
                boss.Tick(dt,dodge?(boss.Player.Position.x>Encounter.Basin.x?-1:1):0,0,false,dodge,true,i%(rate/2)==0,i%(rate/2)==0);
            }
            q.Record(boss);
            Require(reveals>0 && boss.Called && q.Send==SendStep.Mother && q.TotalXp==3820,"whirlpool win at "+rate);
            f=new Encounter(false,q.TotalXp,true);
            f.Player.Willow=f.Player.ChildrenHome=f.Player.SurvivorVisible=true;
            f.Player.Position=WillowBank.Landing;
            f.LightLantern(true);
            WalkWillow(f,1.55f,49.72f);WalkWillow(f,-4.55f,51.45f);
            Require(q.AdvanceSend(f,SendStep.Mother),"return after reload");
            WalkWillow(f,-3.52f,54.6f);WalkWillow(f,1.45f,56.69f);
            Require(q.AdvanceSend(f,SendStep.Children),"children meet");
            WalkWillow(f,1.55f,48);WalkWillow(f,-1.43f,45.34f);
            f.Player.PaperPath=true;
            for(int j=0;j<rate*4;j++)f.Tick(dt,0,-1,false,false,false);
            WalkWillow(f,-5.11f,26.55f);WalkWillow(f,-5.1f,24);
            Require(q.AdvanceSend(f,SendStep.Dock) && q.AdvanceSend(f,SendStep.Seal) &&
                !q.AdvanceSend(f,SendStep.Seal) && q.TotalXp==4420 && q.Potions==41,"sendoff once");

            f=new Encounter(false,100,true);
            Require(f.Hero.Attack==9 && f.Hero.LotusPower==26 && f.Hero.BurnPower==5,"level attack gain");
            var stats=new HeroProgress();
            for(int level=1;level<=16;level++)
            {
                int power=stats.Attack,lotus=stats.LotusPower,burn=stats.BurnPower;
                stats.Gain(stats.Required);
                Require(stats.Attack==power+1 && stats.LotusPower==lotus+2 && stats.BurnPower==burn+1,"growth per level");
            }
            Require(Encounter.SurgeHp>Encounter.EchoHp && Encounter.EchoHp>Encounter.TigerHealth &&
                Encounter.TigerHealth>Encounter.MaxSpirit && Encounter.CrabHp>Encounter.AmbushHp &&
                Encounter.AmbushHp>Encounter.Drowned.MaxHp,"quest enemy health curve");
            f.Player.Position=new V(22,0,-36);
            for(int j=0;j<rate*3;j++)f.Tick(dt,1,0,false,false,false);
            Require(f.Roaming && f.Pursuers==1,"walk through gate and pull one");
            Require(f.BannerTarget>=0 && f.Lives(f.BannerTarget) && f.MaximumHp(f.BannerTarget)==Encounter.WildHp &&
                f.EnemyName(f.BannerTarget)=="물귀","field banner follows active target");
            for(int j=0;j<rate*2;j++)f.Tick(dt,-1,0,false,false,false);
            Require(f.Pursuers==0 && f.FieldKills==0 && f.Mobs[0].Temperament==Encounter.Temper.Watch,"village safe");
            for(int j=0;j<rate*4;j++)f.Tick(dt,1,0,false,false,false);
            Require(f.Pursuers>=2,"multi aggro");
            for(int j=0;j<rate*4;j++)f.Tick(dt,0,0,false,false,true,j==0,j==1);
            Require(f.FieldKills==2 && f.Earned==50 && !f.Finished,"repeatable hunt");
            f.Player.Position=Encounter.Gate;
            for(int j=0;j<rate*26;j++)f.Tick(dt,0,0,false,false,false);
            Require(f.Alive==Encounter.Lairs.Length && f.Earned==50 && f.Pursuers==0,"respawn safe");
            f.Player.Position=Encounter.Lairs[0];
            f.Tick(dt,0,0,false,false,false);
            f.Player.Position=new V(40,0,-49);
            f.Tick(dt,0,0,false,false,false);
            Require(f.Pursuers==0 && f.BannerTarget==Encounter.NoEnemy,"tether range and quiet field HUD");
            foreach(V home in Encounter.Lairs)Require(Riverbank.OnGround(home.x,home.z),"field reachable");
            Require(!Riverbank.OnGround(110,-60) && !Riverbank.OnGround(65,-81),"field edge");
            f=new Encounter(false,4420,true);
            f.Player.Position=Encounter.Lairs[14];
            for(int j=0;j<rate*12 && f.FieldKills<1 && !f.Finished;j++)
                f.Tick(dt,0,0,false,false,true,j==1,j==2);
            Require(f.FieldKills>=1 && f.Earned>=65 && f.MaximumHp(14)==178,"deep field XP "+f.Earned+" "+f.FieldKills+" hp="+f.Health);
            f.Player.Position=new V(86,0,-24);
            for(int j=0;j<rate*27;j++)f.Tick(dt,0,0,false,false,false);
            Require(f.Pursuers==0 && f.Mobs[14].Hp==178,"deep field reset");
        }
        Console.WriteLine("PASS: sendoff path, storm, wave crossing, dive, family, one reward, attack growth, field aggro, leash, return, respawn at eight rates");
    }
    static void CheckPaper()
    {
        foreach(int rate in new[]{24,30,45,60,90,120})
        {
            var q=new FerryQuests{Main=QuestStage.Complete,Delivery=QuestStage.Complete,
                Hunt=QuestStage.Complete,Guest=QuestStage.Complete,Lights=CrossingStep.Complete,
                TotalXp=3080,Potions=31,Across=true,Flood=FloodStep.Complete,Shrine=ShrineStep.Complete};
            var f=new Encounter(false,q.TotalXp,true);
            var player=f.Player;
            player.Willow=player.SurvivorVisible=player.ChildrenHome=true;
            player.Position=WillowBank.Landing;
            WalkWillow(f,1.56f,57.25f);
            Require(!q.AdvancePaper(f),"paper locked before Echo");
            q.Echo=EchoStep.Complete;
            Require(q.AdvancePaper(f) && !q.AdvancePaper(f),"paper accept once");
            WalkWillow(f,1.56f,49);
            WalkWillow(f,-1.45f,45.5f);
            for(int i=0;i<rate;i++)player.Tick(1f/rate,0,-1,false,i==0);
            Require(player.Position.z>=44.5f && !q.AdvancePaper(f),"no rolling or launching in darkness");
            f.LightLantern(true);
            Require(q.AdvancePaper(f),"launch letter");
            player.PaperPath=true;
            for(int i=0;i<rate*4;i++)
            {
                player.Tick(1f/rate,0,-1,false,i==0);
                if(i==rate)f.LightLantern(false);
            }
            Require(f.LanternLit && OldPier.OnDeck(player.Position) && q.AdvancePaper(f),"arrive at child");
            WalkWillow(f,-8.26f,24.1f);
            Require(q.AdvancePaper(f) && !q.AdvancePaper(f),"one lost name tag");
            WalkWillow(f,-6.02f,27);
            Require(q.AdvancePaper(f),"return tag");
            for(int i=0;i<rate*4;i++)player.Tick(1f/rate,0,1,false,false);
            f.LightLantern(false);
            Require(!f.LanternLit && !player.PaperPath,"return and turn off "+player.Position.x+", "+player.Position.z);
            WalkWillow(f,1.56f,49);
            WalkWillow(f,1.56f,57.22f);
            Require(q.AdvancePaper(f) && !q.AdvancePaper(f) && q.TotalXp==3580 && q.Potions==36,"paper payout");
        }
        Console.WriteLine("PASS: paper path, roll, light lock, lost tag and reply at 6 rates");
    }
    static void CheckEcho()
    {
        for(int extra=0;extra<2;extra++)
        {
            var trial=Encounter.EchoCourt(0,0);
            trial.Mobs[0].Hp=Encounter.SilenceHp+trial.Hero.LotusPower+extra;
            trial.Tick(.2f,0,0,false,false,true,true);
            Require(trial.BossFilm>0 && trial.Time==0 && trial.LotusCasts==0,"echo opening freezes combat");
            trial.EndBossCut();
            trial.Tick(.01f,0,0,false,false,false,true);
            Require(trial.Mobs[0].Hp==170+extra && trial.ShrineDark==(extra==0),"exact 40 percent");
            if(extra==1)continue;
            Require(!trial.LanternLit && trial.BossFilm==Encounter.LampsOut,"lantern quenched");
            trial.EndBossCut();
            trial.Tick(.5f,0,0,false,false,false);
            Require(trial.EchoShield && !trial.SourceLit,"no blind reveal");
            trial.Tick(.3f,0,0,false,false,true,false,true);
            Require(trial.Casts+trial.BrandCasts==0,"no blind auto-aim");
            trial.LightLantern(true);
            Require(trial.SourceLit && (trial.AimPoint(0)-trial.VoiceRoot).Length<1.4f,"lantern retargets");
            trial.Tick(.6f,0,0,false,false,true);
            Require(trial.SealsBroken==1 && trial.Stunned>0 && !trial.Calling,"break voice with talisman");
            trial.Tick(1,0,0,false,false,false);
            Require(!trial.Calling && trial.Waves==0 && trial.BossFilm==0,"only one blackout");
        }
        var missed=Encounter.EchoCourt(2450,0);
        missed.EndBossCut();
        for(int j=0;j<120 && !missed.Calling;j++)missed.Tick(.05f,0,0,false,false,false);
        Require(missed.Calling && missed.Waves==2 && missed.Health>0,"opening two rings");
        for(int j=0;j<600 && missed.Waves<5;j++)missed.Tick(.02f,0,0,false,missed.NextSound<.13f,false);
        Require(missed.Waves==5 && missed.SealsBroken==0,"missed seal adds a wave");
        Console.WriteLine("Echo intro, 40 percent, hidden root, break and missed chorus passed");
        foreach(int rate in new[]{24,30,45,60,90,120})
        {
            float dt=1f/rate;
            var q=new FerryQuests{Main=QuestStage.Complete,Delivery=QuestStage.Complete,
                Hunt=QuestStage.Complete,Guest=QuestStage.Complete,Side=QuestStage.Ready,
                Lights=CrossingStep.Complete,TotalXp=2450,Potions=26,Across=true,Flood=FloodStep.Complete,
                Shrine=ShrineStep.Report};
            var f=new Encounter(false,q.TotalXp,true);
            f.Player.Willow=f.Player.SurvivorVisible=f.Player.ChildrenHome=true;
            f.Player.Position=new V(1.5f,0,56.45f+Hill.RoadLength);
            Require(!q.AdvanceEcho(f),"shrine before echoes");
            q.Shrine=ShrineStep.Complete;
            Require(q.AdvanceEcho(f) && !q.AdvanceEcho(f),"accept echo once");
            WalkWillow(f,1.64f,61);
            WalkWillow(f,.4f,72);
            WalkWillow(f,.4f,76.78f);
            Require(!q.AdvanceEcho(f),"dark chime");
            f.LightLantern(true);
            Require(q.AdvanceEcho(f) && !q.AdvanceEcho(f),"investigate chime once");
            float x=rate>=60?1.44f:-1.44f;
            WalkWillow(f,x,74.7f);
            Require(q.AdvanceEcho(f) && !q.AdvanceEcho(f) && q.Echo==EchoStep.Listen,"no duplicate voices");
            WalkWillow(f,-x,74.7f);
            Require(q.AdvanceEcho(f) && q.Echo==EchoStep.Choose,"both voices");
            WalkWillow(f,1.44f,74.7f);
            Require(!q.AdvanceEcho(f) && q.StartEcho(f)==null && q.Echo==EchoStep.Choose,"wrong seal");
            WalkWillow(f,-1.44f,74.7f);
            f.LightLantern(false);
            Require(!q.AdvanceEcho(f),"light required to seal");
            f.LightLantern(true);
            Require(q.AdvanceEcho(f) && q.Echo==EchoStep.Battle,"seal west");
            var lose=q.StartEcho(f);
            for(int i=0;i<rate*30 && !lose.Finished;i++)lose.Tick(dt,0,0,false,false,false);
            q.Record(lose);
            Require(lose.State==ActionState.Fallen && q.Echo==EchoStep.Battle && q.TotalXp==2450,"loss and retry");
            var win=q.StartEcho(f);
            Require(win.BossFilm>0,"echo intro");
            win.EndBossCut();
            for(int i=0;i<rate*4 && win.Waves<1;i++)win.Tick(dt,0,0,false,false,false);
            Require(win.Health==win.Hero.MaxHealth && win.NextSound>0,"sound travels before damage");
            V first=win.Mobs[0].Strike;
            int hp=win.Health;
            for(int i=0;i<rate*2 && win.Waves<2;i++)win.Tick(dt,1,0,false,win.NextSound<.12f,false);
            Require(win.Waves==2 && hp==win.Health && (win.Mobs[0].Strike-first).Length<.001f,"repeat at first mark");
            for(int i=0;i<rate*42 && !win.Finished;i++)
            {
                if(win.Calling && win.VoiceLeft<win.VoiceSpan-.75f)win.LightLantern(true);
                win.Tick(dt,0,0,false,win.NextSound<.13f,true,false,i%rate==0);
            }
            Require(win.ShrineDark && win.SealsBroken>=2 && win.PerfectDodges>0,"echo source and blackout");
            q.Record(win);
            Require(q.Echo==EchoStep.Farewell && q.TotalXp==2630 && q.StartEcho(f)==null,"one kill");
            f=new Encounter(false,q.TotalXp,true);
            f.Player.Willow=f.Player.SurvivorVisible=f.Player.ChildrenHome=true;
            f.Player.Position=Hill.Ground(0,76.5f);
            f.LightLantern(true);
            Require(q.AdvanceEcho(f) && q.EchoStage==QuestStage.Ready,"hear mother");
            WalkWillow(f,0,62);
            WalkWillow(f,1.67f,59.3f);
            WalkWillow(f,1.67f,57);
            Require(q.AdvanceEcho(f) && !q.AdvanceEcho(f) && q.TotalXp==3080 && q.Potions==31 &&
                q.Side==QuestStage.Ready && q.Shrine==ShrineStep.Complete,"one echo payout");
        }
        Console.WriteLine("PASS: echo clue order, wrong seal, defeat, two pulses, dodge, retry and payout at six rates");
    }
    static void CheckShrine()
    {
        foreach(int rate in new[]{24,30,45,60,90,120})
        {
            var q=new FerryQuests{Main=QuestStage.Complete,Delivery=QuestStage.Complete,
                Hunt=QuestStage.Complete,Guest=QuestStage.Complete,Side=QuestStage.Ready,
                Lights=CrossingStep.Complete,TotalXp=2050,Potions=22,Across=true,Flood=FloodStep.Report};
            var f=new Encounter(false,q.TotalXp,true);
            f.Player.Willow=f.Player.SurvivorVisible=true;
            f.Player.Position=new V(1.23f,0,56+Hill.RoadLength);
            Require(!q.AdvanceShrine(f),"must finish flood first");
            q.Flood=FloodStep.Complete;
            q.Across=false;
            Require(!q.AdvanceShrine(f),"must reach willow");
            q.Across=true;
            Require(q.AdvanceShrine(f) && !q.AdvanceShrine(f),"accept once");
            WalkWillow(f,1.1f,60);
            WalkWillow(f,-.22f,65);
            Require(!q.AdvanceShrine(f),"hidden note");
            f.LightLantern(true);
            Require(q.AdvanceShrine(f) && !q.AdvanceShrine(f),"read paper boat once");
            float dt=1f/rate;
            for(int i=0;i<rate*4;i++)f.Explore(dt,0,1,false,i==0);
            Require(f.Player.Position.z>77+Hill.RoadLength && !q.AdvanceShrine(f),"cannot skip lamps");
            bool eastFirst=rate>=60;
            float x=eastFirst?1.6f:-1.6f;
            WalkWillow(f,x,74.55f);
            f.LightLantern(false);
            Require(!q.AdvanceShrine(f),"dark lamp");
            f.LightLantern(true);
            Require(q.AdvanceShrine(f) && !q.AdvanceShrine(f) && q.EastLit==eastFirst && q.WestLit!=eastFirst &&
                q.Shrine==ShrineStep.Lamps,"first lamp once");
            WalkWillow(f,-x,74.55f);
            Require(q.AdvanceShrine(f) && q.WestLit && q.EastLit && !q.AdvanceShrine(f),"second lamp once");
            WalkWillow(f,0,77);
            Require(q.AdvanceShrine(f) && !q.AdvanceShrine(f),"rescue once");
            WalkWillow(f,1.22f,63);
            f.Player.ChildrenHome=true;
            for(int i=0;i<rate;i++)f.Explore(dt,0,-1,false,true);
            Require(f.Player.Position.z>=Hill.HomeZ+.519f,"cannot roll through returned children");
            WalkWillow(f,1.72f,59);
            WalkWillow(f,1.72f,57.33f);
            Require(q.AdvanceShrine(f) && !q.AdvanceShrine(f) && q.TotalXp==2450 && q.Potions==26 &&
                q.Side==QuestStage.Ready && q.ShrineStage==QuestStage.Complete,"return and pay once");
            WalkWillow(f,-.72f,54.65f);
            Require(q.StartNets(f)!=null,"crab hunt still available");
        }
        Console.WriteLine("PASS: shrine climb, both lamp orders, children, return and unique rewards at 6 rates");
    }
    static void CheckFlood()
    {
        foreach(int rate in new[]{24,30,45,60,90,120})
        {
            float dt=1f/rate;
            var q=new FerryQuests{Main=QuestStage.Complete,Delivery=QuestStage.Complete,
                Hunt=QuestStage.Complete,Guest=QuestStage.Complete,Side=QuestStage.Ready,TotalXp=1610,Potions=18};
            var f=new Encounter(false,q.TotalXp,true);
            f.Player.Position=FerryQuests.Healer;
            Require(!q.AdvanceFlood(f),"Willow locked");
            q.Lights=CrossingStep.Complete;
            Require(!q.AdvanceFlood(f),"other side of river");
            f.Player.Position=FerryQuests.Pier;
            Require(q.Land(f) && !q.AdvanceFlood(f),"ferry arrival");
            WalkWillow(f,1.72f,45.7f);
            Require(q.AdvanceFlood(f) && !q.AdvanceFlood(f),"healer once");
            WalkWillow(f,1.72f,48.7f);
            WalkWillow(f,4,49);
            Require(!q.AdvanceFlood(f),"dark bowl");
            f.LightLantern(true);
            Require(q.AdvanceFlood(f) && !q.FoundSister && q.StartNets(f)==null,"bowl only");
            WalkWillow(f,-.9f,51.6f);
            f.LightLantern(false);
            Require(!q.AdvanceFlood(f),"dark ribbon");
            f.LightLantern(true);
            Require(q.AdvanceFlood(f) && !q.AdvanceFlood(f),"ribbon once");
            var a=q.StartNets(f);
            Require(a!=null && a.Nets && a.Player.Willow && a.Alive==2 && !a.Lives(-1),"spawn two crabs");
            for(int i=0;i<rate*10 && a.Alive==2;i++)a.Tick(dt,0,0,false,false,true,i==0,false);
            q.Record(a);
            Require(a.Alive==1 && q.NetsCleared!=0 && q.TotalXp==1655 && !q.FoundSister,"save one kill");
            a.Health=1;
            for(int i=0;i<12*rate && !a.Finished;i++)a.Tick(dt,0,0,false,false,false);
            q.Record(a);
            Require(a.State==ActionState.Fallen && !q.FoundSister,"defeat preserves quest");
            var retry=q.StartNets(f);
            Require(retry.Alive==1 && retry.Hero.Total==1655,"killed crab stays dead");
            for(int i=0;i<rate*20 && !retry.Finished;i++)retry.Tick(dt,0,0,false,false,true,i%rate==0,i==0);
            q.Record(retry);
            Require(q.FoundSister && q.TotalXp==1700 && q.StartNets(f)==null,"find survivor");
            f=new Encounter(false,q.TotalXp,true);
            f.Player.Willow=true;
            f.Player.Position=WillowBank.Landing;
            WalkWillow(f,1.72f,46);
            Require(!q.AdvanceFlood(f),"cannot skip survivor");
            WalkWillow(f,1.72f,55.9f);
            WalkWillow(f,.22f,56.05f);
            Require(q.AdvanceFlood(f) && !q.AdvanceFlood(f),"sister report");
            WalkWillow(f,1.72f,53);
            WalkWillow(f,1.72f,46);
            Require(q.AdvanceFlood(f) && !q.AdvanceFlood(f) && q.TotalXp==2050 && q.Potions==22,"payout once");
            WalkWillow(f,-.9f,51.6f);
            var hunt=q.StartNets(f);
            Require(hunt.Alive==2,"optional hunt");
            for(int i=0;i<rate*20 && !hunt.Finished;i++)hunt.Tick(dt,0,0,false,false,true,i%rate==0,i==0);
            q.Record(hunt);
            Require(q.Flood==FloodStep.Complete && q.Side==QuestStage.Ready && q.Potions==22 &&
                q.TotalXp==2140,"repeat hunt gives only kill XP");
        }
        Console.WriteLine("PASS: Willow route, lantern, partial defeat, retry, single payout and repeat hunt at 6 rates");
    }
    static void CheckLights()
    {
        foreach(int rate in new[]{24,30,45,60,90,120})
        {
            float dt=1f/rate;
            var q=new FerryQuests{Main=QuestStage.Complete,Delivery=QuestStage.Complete,
                Hunt=QuestStage.Complete,Side=QuestStage.Accepted,TotalXp=1210,Potions=15};
            var f=new Encounter(false,q.TotalXp,true);
            f.Player.Position=new V(7,0,-64);
            Require(!q.AdvanceLights(f) && !q.Land(f),"lights locked before guest");
            q.Guest=QuestStage.Complete;
            Require(q.AdvanceLights(f) && !q.AdvanceLights(f) && !q.Reply(f),"ask at inn");
            WalkTo(f,0,-54);
            WalkTo(f,0,-21);
            WalkTo(f,FerryQuests.Arrival.x,FerryQuests.Arrival.z);
            Require(q.AdvanceLights(f) && !q.Reply(f),"rescue signal clue");
            WalkTo(f,0,-21);
            WalkTo(f,0,6);
            WalkTo(f,1.72f,8.67f);
            Require(!q.Reply(f) && !q.Land(f),"signal needs lantern");
            f.LightLantern(true);
            Require(q.Reply(f) && q.Reply(f) && !q.CanSail && q.Reply(f) && !q.Reply(f),"three replies only");
            var loss=Encounter.Ambush(q.TotalXp,1);
            for(int i=0;i<rate*12 && !loss.Finished;i++)loss.Tick(dt,0,0,false,false,false);
            q.Record(loss);
            Require(loss.Health==0 && q.Lights==CrossingStep.Defend && !q.AdvanceLights(f),"retry ambush");
            var win=Encounter.Ambush(q.TotalXp,0);
            Require(!win.Lives(-1) && win.Alive==4,"ferryman not hostile");
            for(int i=0;i<rate*25 && !win.Finished;i++)
                win.Tick(dt,0,0,false,false,true,i%rate==0,i==0);
            q.Record(win);
            Require(q.Lights==CrossingStep.Meet && q.TotalXp==1310 && !q.Land(f),"all four drowned");
            f=new Encounter(false,q.TotalXp,true);
            f.Player.Position=FerryQuests.Pier;
            Require(!q.AdvanceLights(f),"Gilsang needs lantern");
            f.LightLantern(true);
            Require(q.AdvanceLights(f) && !q.AdvanceLights(f) && q.TotalXp==1610 && q.Potions==18,"one passage reward");
            Require(q.Land(f) && f.Player.Willow && q.Across,"embark");
            for(int i=0;i<rate*3;i++)f.Explore(dt,0,1,false,i==0);
            Require(!q.Land(f) && f.Player.Position.z>53,"walk flooded lane");
            for(int i=0;i<rate*17;i++)f.Explore(dt,0,1,false,true);
            Require(f.Player.Position.z>77+Hill.RoadLength && f.Player.Position.z<=77.52f+Hill.RoadLength && f.Player.Position.y>3,"shrine boundary");
            for(int i=0;i<rate*20;i++)f.Explore(dt,0,-1,false,true);
            Require(f.Player.Position.z>=39.45f && q.Land(f) && !q.Across && !f.Player.Willow &&
                q.Side==QuestStage.Accepted && q.TotalXp==1610 && q.Potions==18,"return without additional reward");
        }
        Console.WriteLine("PASS: signal, defeat, retry, one passage reward, Willow bank and return at 6 rates");
    }
    static void CheckGuest()
    {
        var q=new FerryQuests{Main=QuestStage.Complete,Delivery=QuestStage.Complete,
            Hunt=QuestStage.Ready,Side=QuestStage.Ready,Flower=QuestStage.Accepted,Potions=2};
        var f=new Encounter(false,990,true);
        f.Player.Position=FerryQuests.Yeoni;
        Require(!q.GuestUnlocked && !q.AdvanceGuest(f),"guest before tiger payout");
        q.Hunt=QuestStage.Complete;
        Require(q.GuestUnlocked && !q.AdvanceGuest(new Encounter()),"guest gate");
        f.Player.Position=FerryQuests.Inn;
        Require(!q.AdvanceGuest(f),"wrong giver");
        f.Player.Position=FerryQuests.Yeoni;
        Require(q.AdvanceGuest(f) && q.SeekingBell && !q.AdvanceGuest(f),"Yeoni offer once");
        f.LightLantern(true);
        f.Player.Position=FerryQuests.Souls[1];
        Require(!q.AdvanceGuest(f),"skip clue");
        f.Player.Position=FerryQuests.Bell+new V(0,0,3);
        Require(!q.AdvanceGuest(f),"bell out of reach");
        f.Player.Position=FerryQuests.Bell;
        f.LightLantern(false);
        Require(!q.AtBell(f) && !q.AdvanceGuest(f),"dark bell");
        f.LightLantern(true);
        Require(q.AdvanceGuest(f) && q.SeekingVoice && !q.AdvanceGuest(f),"collect once");
        f.Player.Position=FerryQuests.Souls[0];
        Require(!q.AdvanceGuest(f),"wrong soul");
        f.Player.Position=FerryQuests.Souls[1];
        f.LightLantern(false);
        Require(!q.AdvanceGuest(f),"dark voice");
        f.LightLantern(true);
        Require(q.AdvanceGuest(f) && q.Guest==QuestStage.Ready && q.NearbySoul(f)<0 &&
            !q.AdvanceGuest(f),"hear name and wait for handoff");
        f.Player.Position=FerryQuests.Yeoni;
        f.LightLantern(false);
        Require(q.AdvanceGuest(f) && !q.AdvanceGuest(f) && q.Guest==QuestStage.Complete &&
            q.TotalXp==1210 && q.Potions==5 && q.Flower==QuestStage.Accepted &&
            q.Side==QuestStage.Ready,"single bell return, independent side quests");
        var walk=new FerryQuests{Main=QuestStage.Complete,Delivery=QuestStage.Complete,Hunt=QuestStage.Complete};
        f.Player.Position=new V(7,0,-64);
        Require(walk.AdvanceGuest(f),"start on foot");
        WalkTo(f,0,-54);
        WalkTo(f,0,-43);
        f.LightLantern(true);
        Require(walk.AdvanceGuest(f),"reach bell on foot");
        WalkTo(f,0,-12);
        WalkTo(f,1.65f,-9);
        Require(walk.AdvanceGuest(f),"reach guest on foot");
        WalkTo(f,0,-12);
        WalkTo(f,0,-54);
        WalkTo(f,7,-64);
        Require(walk.AdvanceGuest(f),"return on foot");
        Console.WriteLine("PASS: seventh guest, walkable route, lantern, brass bell, voice and one return reward");
    }
    static void CheckFlower()
    {
        var q=new FerryQuests{Side=QuestStage.Ready,Main=QuestStage.Accepted};
        var f=new Encounter(false,0,true);
        f.Player.Position=FerryQuests.Souls[0];
        Require(q.NearbySoul(f)<0 && !q.AdvanceFlower(f),"dark access");
        f.LightLantern(true);
        f.Player.Position=FerryQuests.Shoes;
        Require(!q.AdvanceFlower(f),"letter before request");
        f.Player.Position=FerryQuests.Souls[1];
        Require(q.NearbySoul(f)==1 && !q.AdvanceFlower(f),"wrong ghost");
        f.Player.Position=FerryQuests.Souls[0];
        Require(q.AdvanceFlower(f) && !q.AdvanceFlower(f),"accept once");
        f.Player.Position=FerryQuests.Shoes;
        f.LightLantern(false);
        Require(!q.AdvanceFlower(f),"dark collection");
        f.LightLantern(true);
        Require(q.AdvanceFlower(f) && !q.AdvanceFlower(f),"inspect once");
        f.Player.Position=FerryQuests.Souls[0];
        f.LightLantern(false);
        Require(!q.AdvanceFlower(f),"dark reward");
        f.LightLantern(true);
        Require(q.AdvanceFlower(f) && !q.AdvanceFlower(f) && q.TotalXp==100 && q.Potions==2 &&
            q.Side==QuestStage.Ready && q.Main==QuestStage.Accepted && q.NearbySoul(f)<0,"reward once");
        Require(!q.Drink(f) && q.Potions==2,"full potion");
        f.Health=70;
        Require(q.Drink(f) && f.Health==100 && q.Drink(f) && f.Health==105 &&
            q.Potions==0 && !q.Drink(f),"potion count and cap");
        Console.WriteLine("PASS: flower quest with lantern, independent reward and healing");
    }
    static void CheckSight()
    {
        var last=new Encounter{Spirit=5};
        last.Ghost=last.Player.Position+new V(0,0,2);
        last.Tick(.4f,0,0,false,false,true);
        Require(last.ImpactCount==1 && last.Impacts[0].Amount==5 && last.Spirit==0,"overkill damage");
        for(int extra=0;extra<=1;extra++)
        {
            var hunt=Encounter.Forest(0,Encounter.Den,100);
            hunt.LightLantern(true);
            hunt.BeginTigerIntro();
            hunt.Tick(1,0,0,false,false,true);
            Require(hunt.Casts==0 && hunt.Time==0,"no attacks in tiger intro");
            hunt.EndBossCut();
            hunt.Ghost=hunt.Player.Position+new V(0,0,-2);
            hunt.Spirit=119+extra;
            hunt.Tick(.4f,0,0,false,false,true);
            Require(hunt.Spirit==111+extra && hunt.Enraged==(extra==0) &&
                (hunt.BossFilm>0)==hunt.Enraged && hunt.LanternLit!=hunt.Enraged,"exact tiger rage threshold");
            if(extra>0)continue;
            hunt.EndBossCut();
            hunt.Tick(5.6f,0,0,false,false,false);
            Require(hunt.Waves==2 && hunt.Calls==1,"rage follow up");
        }
        Console.WriteLine("Tiger rage and damage labels passed");
        var f=Encounter.Forest(580,FerryQuests.Tracks,100);
        Require(!f.LanternLit && !f.Reveals(f.Player.Position),"sight starts off");
        f.LightLantern(true);
        Require(f.Reveals(f.Player.Position+new V(14,0,0)) &&
            !f.Reveals(f.Player.Position+new V(14.01f,0,0)),"sight range");
        f.LightLantern(false);
        for(int i=0;i<300 && !f.Images;i++)f.Tick(1f/60,0,0,false,false,false);
        Require(f.TigerHidden && (f.Lure-f.Ghost).Length>1 && (f.SecondLure-f.Ghost).Length>1 &&
            (f.SecondLure-f.Lure).Length>1,"two distinct mirages");
        f.Player.Yaw=0;
        f.TrackTiger(.1f);
        f.Tick(.1f,0,0,false,false,true,false,true);
        Require(f.Player.Yaw==0 && f.Casts==0 && f.BrandCooldown==0,"no blind targeting");
        float time=f.Remaining;
        f.LightLantern(true);
        Require(!f.TigerHidden && f.Remaining==time && f.Reveals(f.Ghost),"reveal same tiger");
        f.Tick(.05f,0,0,false,false,true);
        f.Tick(.05f,0,0,false,false,false,false,true);
        Require(f.Casts==1 && f.BrandCasts==1,"target revealed tiger");
        f.LightLantern(false);
        for(int i=0;i<180 && f.TigerHidden;i++)f.Tick(1f/60,0,0,false,false,false);
        Require(f.State==ActionState.Warning && f.BurnTicks>0 && f.Hits>0,"pending hits and warning");
        Console.WriteLine("Lantern reveal and combat targeting passed");
    }
    static void CheckHunt()
    {
        foreach(int hz in new[]{24,30,45,60,90,120})
        {
            float dt=1f/hz;
            var book=new FerryQuests{Main=QuestStage.Complete,Delivery=QuestStage.Ready,TotalXp=580};
            var village=new Encounter(false,580,true);
            village.Player.Position=FerryQuests.Yeoni+new V(-1.4f,0,1.3f);
            Require(!book.AcceptHunt(village.Player.Position),"early hunt");
            book.Delivery=QuestStage.Complete;
            Require(!book.AcceptHunt(FerryQuests.Inn) && book.AcceptHunt(village.Player.Position)
                && !book.AcceptHunt(village.Player.Position),"accept at Yeoni once");
            WalkTo(village,0,-69);
            WalkTo(village,0,-78);
            Require(book.Nearby(village.Player.Position)==Landmark.Tracks,"reachable hunt");
            var ordinary=new Encounter(true,580){State=ActionState.Cleared};
            book.Record(ordinary);
            var loss=Encounter.Forest(580,FerryQuests.Tracks,100);
            loss.Tick(40,0,0,false,false,false);
            book.Record(loss);
            Require(loss.State==ActionState.Fallen && book.Hunting && loss.Earned==0,"defeat or ferry advanced quest");
            var tiger=Encounter.Forest(580,FerryQuests.Tracks,100);
            var skin=new WhiteTiger();
            skin.Pose(tiger);
            int count=skin.Count, indices=skin.IndexCount;
            Require(indices%3==0 && indices>count,"indexed tiger surface");
            for(int q=0;q<indices;q++)
                Require(skin.Indices[q]>=0 && skin.Indices[q]<count,"tiger index range");
            bool jumped=false,enraged=false;
            for(int i=0;i<40*hz && !tiger.Finished;i++)
            {
                bool roll=tiger.State==ActionState.Warning && tiger.Remaining<=.21f;
                tiger.Tick(dt,roll?(tiger.Player.Position.x>0?1:-1):0,0,false,roll,true,tiger.LotusReady,true);
                if(tiger.TigerLeap>.8f)jumped=true;
                Require((tiger.Player.Position-Encounter.Den).Length<12.5f,"left forest during dodge");
                if(tiger.Enraged && tiger.State==ActionState.Mimic)enraged=true;
                if(i%8==0)
                {
                    skin.Pose(tiger);
                    Require(skin.Count==count && skin.IndexCount==indices && count<65536,"tiger mesh topology");
                    for(int k=0;k<count;k+=19)
                    {
                        V p=skin.Points[k],n=skin.Normals[k];
                        Require(Math.Abs(p.x)<3 && Math.Abs(p.y-1.4f)<3 && Math.Abs(p.z)<4.5f &&
                            V.Dot(n,n)<=1.001f,"invalid tiger position or normal");
                    }
                }
            }
            Require(tiger.State==ActionState.Cleared && tiger.Dodges>0 && jumped && enraged &&
                tiger.Earned==HeroProgress.TigerXp && tiger.Spirit==0,"tiger victory");
            book.Record(tiger);
            var report=new Encounter(false,book.TotalXp,true);
            report.Player.Position=FerryQuests.Inn;
            Require(!book.ClaimHunt(report) && !book.Hunting && book.Nearby(FerryQuests.Tracks)==Landmark.None,"wrong NPC");
            report.Player.Position=FerryQuests.Yeoni;
            Require(book.ClaimHunt(report) && book.Hunt==QuestStage.Complete && !book.ClaimHunt(report)
                && !book.AcceptHunt(report.Player.Position) && book.TotalXp==990 && book.Potions==4,"hunt payment");
        }
        Console.WriteLine("PASS: Yeoni, forest route, lure, pounce, dodge, death, victory and rewards at 6 rates");
    }
    static void CheckDelivery()
    {
        var q=new FerryQuests();
        Require(!q.Examine(FerryQuests.Yeoni) && !q.HasMedicine,"early delivery");
        q.Main=QuestStage.Complete;
        var f=new Encounter(false,150,true);
        f.Player.Position=FerryQuests.Arrival;
        Require(!q.Examine(FerryQuests.Yeoni) && q.Accept(true) && q.HasMedicine &&
            !q.Accept(true) && !q.TurnIn(true,f),"accept delivery exactly once");
        WalkTo(f,0,-21);
        WalkTo(f,0,-54);
        Require(q.Examine(f.Player.Position) && q.HasMedicine,"pass marker");
        WalkTo(f,7,-64);
        Require(q.Examine(f.Player.Position) && !q.Examine(f.Player.Position) &&
            !q.HasMedicine && !q.TurnIn(true,f),"give the parcel once");
        WalkTo(f,0,-54);
        WalkTo(f,0,-21);
        WalkTo(f,FerryQuests.Arrival.x,FerryQuests.Arrival.z);
        Require(q.TurnIn(true,f) && q.Delivery==QuestStage.Complete && q.Main==QuestStage.Complete &&
            q.Side==QuestStage.Available && q.TotalXp==330 && q.Potions==3 &&
            !q.TurnIn(true,f) && !q.Accept(true),"delivery claim");
        var direct=new FerryQuests{Main=QuestStage.Complete};
        Require(direct.Accept(true) && direct.Examine(FerryQuests.Yeoni),"alternate route");
        Console.WriteLine("PASS: delivery, round trip, side independence, alternate route and unique reward");
    }
    static void CheckTraining()
    {
        foreach(int hz in new[]{24,30,45,60,90,120})
        {
            float dt=1f/hz;
            var f=new Encounter(false,95,true);
            var q=new FerryQuests{Main=QuestStage.Investigated,Side=QuestStage.Accepted,TotalXp=95};
            f.Player.Position=FerryQuests.Arrival;
            f.Tick(dt,0,0,false,false,true,true,true);
            Require(!f.InRange && f.Casts+f.BrandCasts+f.LotusCasts==0,"cast from inn");
            f.Player.Position=Riverbank.PracticeSpot;
            f.Tick(dt,0,0,false,false,false,true,true);
            Require(f.LotusHits==3 && f.BrandTarget==1 && f.Alive==0,"practice targets");
            foreach(var t in f.Targets)Require(t.LotusHit && t.LastDamage==24,"missed straw target");
            for(int i=1;i<hz*7;i++)f.Tick(dt,0,0,false,false,true,true,true);
            Require(f.LotusCasts==1 && f.BrandCasts==1 && f.BurnTicks==5 && f.Hits>=10,"practice timing");
            f.Tick(dt,0,0,false,false,false,true,true);
            Require(f.LotusCasts==2 && f.BrandCasts==2 && f.LotusHits==3,"repeat training");
            f.Player.Position=FerryQuests.Arrival;
            f.Tick(6,0,0,false,false,true);
            q.Record(f);
            Require(f.BurnTicks==10 && f.State==ActionState.Waiting && f.Health==f.Hero.MaxHealth &&
                f.Hero.Total==95 && f.Earned==0 && q.TotalXp==95 && q.Main==QuestStage.Investigated &&
                q.Side==QuestStage.Accepted && q.Potions==0,"practice changed progress");
            f.Player.Position=Riverbank.PracticeSpot;
            f.Tick(.63f,0,-1,false,true,false);
            Require(f.Player.Position.z> -26.4f,"rolled through practice post");
        }
        Console.WriteLine("PASS: straw targets, range, repeat damage, no XP or quest credit at 6 rates");
    }
    static void KeeperTest(int hz)
    {
        float dt=1f/hz;
        var f=new Encounter();
        f.Ghost=f.Player.Position+new V(0,0,2);
        f.AwakenKeeper();
        f.Tick(1,1,0,false,true,true,true,true);
        Require(f.Time==0 && f.Health==100 && f.Casts==0 && f.LotusCasts==0,"no combat in keeper intro");
        f.EndBossCut();
        f.Tick(dt,0,0,false,false,false);
        Require(f.State==ActionState.Warning && !f.CastingSurf && f.InsideOar(f.Player.Position) &&
            !f.InsideOar(f.Ghost+new V(0,0,1)) && !f.InsideOar(f.Ghost+new V(4,0,0)),"oar shape");
        f.Player.Position=f.Ghost+new V(0,0,1);
        f.Tick(1.12f,0,0,false,false,false);
        Require(f.Health==100 && f.Sweeps==1 && f.PerfectDodges==0,"locked oar safe behind");
        for(int j=0;j<hz*5 && f.Crests<2;j++)f.Tick(dt,0,0,false,false,false);
        f.Tick(.4f,0,0,false,false,false);
        Require(f.Crests==2 && f.Health==60,"two independent wave fronts "+f.Health);
        f=new Encounter{Spirit=84};
        f.AwakenKeeper();f.EndBossCut();
        f.Ghost=f.Player.Position+new V(0,0,2);
        f.Tick(dt,0,0,false,false,false,true);
        Require(f.HighTide && f.Spirit==60 && f.BossFilm>0 && f.State==ActionState.Recovery,"half health by lotus");
        float time=f.Time;
        f.Tick(1,0,0,false,false,true);
        Require(f.Time==time && f.Health==100 && f.Casts==0,"transition freeze");
        f.EndBossCut();
        for(int j=0;j<hz*5;j++)f.Tick(dt,0,0,false,false,false);
        Require(f.Crests==3 && f.Health==25 && f.BossFilm==0,"three wave hits "+f.Health);
        // Evade all three fronts across the channel, then leave the lane entirely.
        foreach(bool sidestep in new[]{false,true})
        {
            f=new Encounter{Spirit=68};f.AwakenKeeper();f.EndBossCut();
            f.Ghost=f.Player.Position+new V(0,0,2);
            f.Tick(.32f,0,0,false,false,true);
            Require(f.HighTide && f.BossFilm>0 && f.Hits==1,"charm threshold");
            f.EndBossCut();
            for(int k=0;k<hz*5;k++)
            {
                bool dodge=false;
                if(f.CastingSurf && f.State==ActionState.Impact)
                {
                    if(sidestep)f.Player.Position=new V(4,0,-4);
                    for(int j=0;j<3;j++)
                    {
                        float ahead=2-f.Front(j);
                        if(ahead>0 && ahead<f.SurfSpeed*.141f)dodge=true;
                    }
                }
                f.Tick(dt,dodge?(f.Player.Position.x>0?-1:1):0,0,false,dodge,false);
            }
            Require(f.Health==100 && f.Crests==3 && f.PerfectDodges==(sidestep?0:3),"wave dodge or sidestep "+hz);
        }
        f=new Encounter{Spirit=64};f.AwakenKeeper();f.EndBossCut();
        f.Ghost=f.Player.Position+new V(0,0,2);
        f.Tick(.4f,0,0,false,false,false,false,true);
        Require(f.HighTide && f.BurnTicks==1 && f.BurnsLeft==4,"burn triggers phase");
        f.EndBossCut();
        f.Tick(1.6f,0,0,false,false,false);
        Require(f.BurnTicks==2 && f.BossFilm==0,"burn resumes");
        f=new Encounter();f.AwakenKeeper();f.EndBossCut();
        f.Ghost=f.Player.Position+new V(0,0,2);
        f.Tick(1.01f,0,0,false,false,false);
        f.Tick(.18f,1,0,false,true,false);
        Require(f.Health==100 && f.PerfectDodges==1,"perfect sweep");
        Console.WriteLine("PASS: keeper swipe, surf, high tide and pause at "+hz);
    }
    static void CheckPerfect(int hz)
    {
        float dt=1f/hz;
        var f=new Encounter();
        f.State=ActionState.Warning;f.Remaining=.12f;f.Center=f.Player.Position;
        f.Tick(dt,1,0,false,true,false);
        while(f.Time<.43f)f.Tick(dt,0,0,false,false,false);
        Require(f.PerfectDodges==1 && f.CounterReady && f.Health==100,"perfect roll "+hz);
        f.Tick(dt,0,0,false,false,true);
        while(f.Time<1.4f)f.Tick(dt,0,0,false,false,false);
        Require(f.Casts==1 && f.Hits==1 && f.CounterHit && f.Spirit==108 && !f.CounterReady,"buffered counter "+hz);
        f.Tick(dt,0,0,false,false,true);
        f.Tick(.91f,0,0,false,false,false);
        Require(f.Hits==2 && !f.CounterHit && f.Spirit==100,"one counter only");
        foreach(float when in new[]{.004f,.12f,.26f})
        {
            f=new Encounter{State=ActionState.Warning,Remaining=when};
            f.Center=f.Player.Position;
            f.Tick(.28f,0,0,false,true,false);
            Require(f.Health==100 && f.Dodges==1 && f.CounterReady==(when<.16f),"dodge timing");
        }
        f=new Encounter{State=ActionState.Warning,Remaining=.08f};
        f.Center=f.Player.Position+new V(8,0,0);
        f.Tick(.1f,0,0,false,true,false);
        Require(f.Dodges==1 && !f.CounterReady,"no reward outside danger");
        f=new Encounter(true){State=ActionState.Skirmish};
        for(int i=0;i<2;i++){f.Mobs[i].Strike=f.Player.Position;f.Mobs[i].Warning=.06f+.03f*i;}
        f.Tick(.12f,0,0,false,true,false);
        Require(f.Dodges==2 && f.PerfectDodges==1,"one perfect per roll");
        f.Tick(Encounter.CounterWindow+.1f,0,0,false,false,false);
        Require(!f.CounterReady,"counter expiry");
        Console.WriteLine("PASS: perfect dodge, queued counter, crowd and expiry at "+hz);
    }
    static void CheckMarket()
    {
        int theft=0,match=0;
        var dice=new Random(81);
        for(int i=0;i<3000;i++)
        {
            var q=new FerryQuests();
            q.VisitBazaar(8,dice);
            int n=i%3,seed=q.BundleSeed;
            Require(q.InspectBundle(n) && !q.InspectBundle((n+1)%3),"one clue");
            q.VisitBazaar(8,dice);
            Require(q.BundleSeed==seed && q.Inspected==n,"no reshuffle");
            Require(q.Unwrap(n) && !q.Unwrap(n),"one bundle");
            if(q.Payout==q.HintAt(n))match++;
            else Require(q.Payout==NightPrize.Medicine,"hint mismatch");
            if(q.Bazaar==BazaarStep.Stolen)
            {
                theft++;
                q.VisitBazaar(9,dice);
                Require(q.BazaarDay==8 && q.StartPursuit() && !q.StartPursuit(),"midnight and chase");
                bool win=i%2==0;
                q.Pursue(win?.2f:14,win?NightMarket.Runner(.2f):NightMarket.Stall,false);
                Require(q.CaughtThief==win && (q.Payout==NightPrize.Shard)==!win,"pursuit outcome");
            }
            Require(q.Bazaar==BazaarStep.Settled,"payout missing");
            int total=q.Coins+q.Potions+q.MoonShards+q.CharmCollection;
            q.Pursue(1,NightMarket.Runner(1),true);
            q.VisitBazaar(8,dice);
            Require(total>0 && total==q.Coins+q.Potions+q.MoonShards+q.CharmCollection && !q.Unwrap(0),"no double award");
            q.VisitBazaar(9,dice);
            Require(q.Bazaar==BazaarStep.Choosing && q.Inspected==-1,"next day");
        }
        Require(theft>800 && theft<1000 && match>2100 && match<2400,"market odds");
        var repeat=new FerryQuests{CharmCollection=3};
        for(int day=0;day<50 && repeat.MoonShards==0;day++)
        {
            repeat.VisitBazaar(day,dice);
            repeat.Unwrap(0);
            if(repeat.StartPursuit())repeat.Pursue(.3f,NightMarket.Runner(.3f),false);
        }
        Require(repeat.MoonShards==1 && repeat.Payout==NightPrize.Shard,"duplicate becomes one shard");
        var book=new FerryQuests();
        Require(!book.ChangeCharm(NightPrize.Plum),"missing shards");
        book.MoonShards=3;
        Require(book.ChangeCharm(NightPrize.Plum) && book.MoonShards==0 && book.ChangeCharm(NightPrize.Plum)
            && book.EquippedCharm==NightPrize.None,"trade and remove");
        for(int i=0;i<1300;i++)
        {
            V p=NightMarket.Runner(i*.01f);
            Require((p-NightMarket.Front).Length>1.7f,"thief must not run into an idle player");
            Require((Riverbank.Slide(NightMarket.Front,p)-p).Length<.001f,"unreachable thief");
        }
        Console.WriteLine("market: "+theft+" thefts, "+match+" matching clues / 3000");
    }

    static void Main()
    {
        foreach(int hz in new[]{20,30,60,90,120,144}){CheckPerfect(hz);KeeperTest(hz);}
        CheckFlood();
        CheckShrine();
        CheckEcho();
        CheckPaper();
        CheckSendAndField();
        CheckLedger();
        CheckMissing();
        CheckStation();
        CheckTemple();
        CheckFare();
        CheckMarket();
        CheckTuho();
        CheckLights();
        CheckGuest();
        CheckFlower();
        CheckSight();
        var road=new V(9,0,-147);
        for(int i=0;i<240;i++)road=MistVale.Slide(road,road+new V(0,0,.1f));
        Require(road.z> -134.3f && road.z<=MistVale.Checkpoint.z-1.18f,"checkpoint stops travel");
        for(int i=0;i<60;i++)road=MistVale.Slide(road,road+new V(.1f,0,.1f));
        Require(road.x<10.5f && road.z< -134,"no evading the sentries");
        for(int i=0;i<150;i++)road=MistVale.Slide(road,road-new V(0,0,.1f));
        Require(road.z< -147,"north pass return");
        CheckHunt();
        CheckDelivery();
        CheckTraining();
        CheckField();
        CheckQuests();
        CheckExperience();
        CheckMobFight();
        CheckSkills();
        CheckFace();
        CheckBodyTransform();
        CheckGarments();
        var ferry=new Ferry();
        var guide=new Guide();
        var m=new Movement();
        guide.Pose(m);
        int count=guide.Count;
        Console.WriteLine("Stage {0} triangles, guide {1}",ferry.Count/3,count/3);
        Require(count>1000 && ferry.Count>1000,"empty geometry");
        foreach(int hz in new []{20,30,60,90,120,144})
        {
            m=new Movement();
            for(int j=0;j<hz;j++) m.Tick(1f/hz,1,1,false,false);
            Near((m.Position-new V(0,0,-4)).Length,Movement.Run,"diagonal speed");
            m=new Movement();
            for(int j=0;j<hz;j++) m.Tick(1f/hz,0,1,true,false);
            Near(m.Travel,Movement.Walk,"walk");
            m=new Movement();
            for(int j=0;j<hz;j++)
            {
                m.Tick(1f/hz,0,0,false,j==0);
                guide.Pose(m);
                Near(guide.HeadForward.Length,1,"head forward axis");
                Near(guide.HeadUp.Length,1,"head up axis");
                Near(V.Dot(guide.HeadUp,guide.HeadForward),0,"roll head basis");
                Require(guide.LongestArmError<.0001f,"roll arm length");
                Require(guide.Count==count,"dynamic topology changed");
                for(int i=0;i<count;i++)
                {
                    V p=guide.Points[i];
                    Require(p.y>-.001f && p.Length<24,"invalid vertex");
                }
            }
            Near(m.Position.z,-4+Movement.RollMetres,"roll distance");
            Require(!m.Rolling && !m.Evading && m.Cooldown==0,"recovery");
        }
        m=new Movement();
        m.Look((float)Math.PI/2,0,0);
        m.Tick(.2f,0,1,false,true);
        Require(m.Evading && m.Rolling,"dodge window");
        m.Look(1,0,0);
        m.Tick(.31f,-1,0,false,true);
        Near(m.Position.z,-4,"locked direction");
        Require(!m.Evading,"dodge end");
        m.Tick(.1f,0,0,false,true);
        Require(!m.Rolling && m.Cooldown>0,"blocked roll");
        m.Tick(.3f,0,0,false,false);
        m.Tick(.01f,0,1,false,true);
        Require(m.Rolling,"ready again");
        m=new Movement();
        m.Tick(.68f,1,0,false,false);
        m.Tick(.54f,1,0,false,true);
        Require(m.Position.x<3.94f && m.Position.x>3.85f,"crate collision");
        m.Tick(5,0,-1,false,false);
        Near(m.Position.z,-Movement.Depth+Movement.Radius,"edge walk");
        m.Tick(.55f,0,-1,false,true);
        Near(m.Position.z,-Movement.Depth+Movement.Radius,"edge roll");
        var random=new Random(113);
        for(int j=0;j<12000;j++)
        {
            m.Look(.012f,0,0);
            m.Tick(.06f,random.Next(-1,2),1,false,j%15==0);
            V p=m.Position;
            Require(Math.Abs(p.x)<=Movement.Width-Movement.Radius && Math.Abs(p.z)<=Movement.Depth-Movement.Radius,"boundary");
            foreach(var a in Movement.Crates)
                Require(Math.Abs(p.x-a.x)>=1.0699f || Math.Abs(p.z-a.z)>=1.0699f,"crate");
        }
        foreach(float pitch in new []{.24f,.45f,.92f})
        foreach(float zoom in new []{4.6f,6.35f,8.2f})
        {
            m=new Movement { Pitch=pitch,Zoom=zoom };
            var forward=(m.Target-m.Eye).Unit;
            var up=V.Cross(forward,new V(1,0,0));
            for(int k=0;k<2;k++)
            {
                V q=m.Position+new V(0,2*k,0)-m.Eye;
                Require(Math.Abs(V.Dot(q,up)/V.Dot(q,forward))<.4f,"camera crop");
            }
        }
        Console.WriteLine("PASS: speed, 6 frame rates, pose, roll, cooldown, camera, 12000 collision steps");
        var strafe=new Encounter();
        for(int i=0;i<78;i++)
        {
            strafe.Tick(1f/60,1,-1,false,false,true);
            guide.Pose(strafe.Player,strafe);
            Require(guide.LongestArmError<.0001f,"casting arm length");
            if(i>12)
            {
                V target=(strafe.Ghost-strafe.Player.Position).Unit;
                V facing=new V(0,0,1).Turn(strafe.Player.Facing);
                Require(V.Dot(target,facing)>.97f,"lost target while strafing");
            }
            if(i==4) Require(strafe.Charms[0].Windup>0 && strafe.Hits==0,"early charm");
            if(i==10) Require(strafe.Charms[0].Windup==0 && strafe.Charms[0].Live,"release");
        }
        Console.WriteLine("PASS: joint lengths, charm windup, release and aim while strafing");
        foreach(int hz in new[]{20,30,60,90,120,144})
        {
            float dt=1f/hz;
            var fight=new Encounter();
            fight.Tick(5,0,0,false,false,false);
            Require(fight.Health==100 && fight.State==ActionState.Waiting,"safe arrival");
            fight.Tick(dt,0,0,false,false,true);
            Require(fight.Casts==1 && fight.Hits==0,"charm flight");
            fight.Tick(.65f,0,0,false,false,false);
            Require(fight.Hits==1 && fight.Spirit==112,"one hit per cast");
            fight.Tick(10,0,0,false,false,false);
            Require(fight.Health==0 && fight.State==ActionState.Fallen,"failed attempt");
            fight.Tick(1,1,1,false,true,true);
            Require(fight.Casts==1 && fight.Hits==1,"finished state frozen");

            fight=new Encounter();
            fight.Ghost=fight.Player.Position+new V(0,0,2);
            fight.Tick(.92f,0,0,false,false,false);
            Require(fight.State==ActionState.Warning,"attack warning");
            fight.Tick(.2f,1,0,false,true,false);
            Require(fight.Player.Evading && fight.Health==100 && fight.Dodges==1,"roll through wave");
            Require((fight.Player.Position-fight.Center).Length<Encounter.Radius,"dodge inside radius");

            fight=new Encounter();
            guide.Pose(fight.Player,fight);
            int battleCount=guide.Count;
            for(int i=0;i<30*hz && !fight.Finished;i++)
            {
                bool evade=fight.State==ActionState.Warning && fight.Remaining<.23f;
                fight.Tick(dt,0,0,false,evade,true);
                if(i%6==0 || fight.Finished)
                {
                    guide.Pose(fight.Player,fight);
                    Require(guide.Count==battleCount,"combat mesh topology");
                }
            }
            Require(fight.State==ActionState.Cleared && fight.Health==105 && fight.Hero.Level==2 && fight.Dodges>=1,"victory by dodging");
            Require(fight.Hits==15 && fight.Spirit==0,"boss health");
        }
        Console.WriteLine("PASS: safe arrival, chase, casts, telegraph, roll timing, defeat, victory at 6 frame rates");
    }
    static void CheckGarments()
    {
        var g=new Guide();
        g.Pose(new Movement());
        V initialTip=g.Tassel;
        foreach(int hz in new[]{20,30,60,90,120,144})
        {
            var m=new Movement();
            g.Pose(m);
            Near(g.HemTravel,0,"fresh drape");
            Near((g.Tassel-initialTip).Length,0,"norigae did not reset");
            V lastTip=g.Tassel,brakeTip=g.Tassel;
            float swing=0,settlingSpeed=0;
            int count=g.Count;
            float forward=0,back=0;
            for(int j=0;j<2*hz;j++)
            {
                m.Tick(1f/hz,0,j<hz?1:0,false,false);
                g.Pose(m);
                if(j==hz-1)brakeTip=g.Tassel;
                if(j>hz && j<hz*1.23f)swing=Math.Max(swing,(g.Tassel-brakeTip).Length);
                if(j>hz*1.8f)settlingSpeed=Math.Max(settlingSpeed,(g.Tassel-lastTip).Length*hz);
                lastTip=g.Tassel;
                Require(g.HemTravel<.35f && g.Count==count,"unstable cloth");
                if(j>=hz && j<hz*1.21f) forward=Math.Max(forward,g.HemOffset.z);
                if(j>hz*1.21f) back=Math.Min(back,g.HemOffset.z);
            }
            Require(forward>.055f && back<-.012f && g.HemTravel<.055f,"no cloth overshoot or settling");
            V stopped=g.HemOffset;
            g.Pose(m);
            Near((g.HemOffset-stopped).Length,0,"duplicate pose advanced cloth");
            Near((g.Tassel-lastTip).Length,0,"duplicate pose advanced norigae");
            Require(swing>.04f && swing<.42f && settlingSpeed<.27f,"norigae swing or settling");
        }
        var combat=new Encounter();
        g.Pose(combat.Player,combat);
        float relaxed=g.FingerBend;
        combat.Tick(.06f,0,0,false,false,true);
        g.Pose(combat.Player,combat);
        Require(g.FingerBend>relaxed && g.Focus>.36f,"draw pose");
        combat.Tick(.1f,0,0,false,false,true);
        g.Pose(combat.Player,combat);
        Require(g.FingerBend<relaxed && (g.Palm-g.Fingertip).Length>.073f,"release pose");
        Require((g.Grip-g.Lantern).Length<.42f,"handle separated");
        combat.Hurt=.34f;
        g.Pose(combat.Player,combat);
        Require(g.Wince>.8f && g.Blink>.6f,"impact expression");
        Console.WriteLine("PASS: cloth and norigae momentum, settling and reset, grip, fingers, expression");
    }
}
