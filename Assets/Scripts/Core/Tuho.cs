using System;

namespace GYH
{
    public sealed partial class FerryQuests
    {
        public bool HasFox;
        public int Coins,PatrolDay,PatrolCount,PatrolKills;
        public bool Patrolling;
        public const int DailyLimit=3,PatrolGoal=3;
        public static int KoreaDay(DateTime utc)
        {
            return (int)(utc.AddHours(9).Ticks/TimeSpan.TicksPerDay);
        }
        public void RefreshPatrol(int day)
        {
            if(day<=PatrolDay)return;
            PatrolDay=day;
            PatrolCount=0;
            // Carry unfinished work across midnight. Limit claims by collection date.
        }
        public bool AcceptPatrol(int day)
        {
            RefreshPatrol(day);
            if(Patrolling || PatrolCount>=DailyLimit)return false;
            Patrolling=true;
            PatrolKills=0;
            return true;
        }
        public bool ClaimPatrol(int day)
        {
            RefreshPatrol(day);
            if(!Patrolling || PatrolKills<PatrolGoal || PatrolCount>=DailyLimit)return false;
            Patrolling=false;
            PatrolKills=0;
            PatrolCount++;
            Coins++;
            return true;
        }
        public int CollectHunt(Encounter f,int aliveBefore,Random random)
        {
            if(f.Sentencer || f.Oblivion || f.FareHunt || f.General || f.Trial || f.Training || f.Tiger || f.Surge || f.EchoFight)return 0;
            int drops=0;
            for(int j=f.Alive;j<aliveBefore;j++)
            {
                if(random.Next(10)==0)drops++;
                if(!f.Player.Vale && Patrolling && PatrolKills<PatrolGoal)PatrolKills++;
            }
            Coins+=drops;
            return drops;
        }
        public int TuhoBest;
    }

    public sealed class Tuho
    {
        public const float Spread=.99f,Radius=.211f,Rim=.94f,Flight=.88f,MaxDrift=.265f;
        public static readonly V Center=new V(-4.62f,0,-15.27f),Line=Center-new V(0,0,3.42f);
        public bool Won {get;private set;}
        public float Clock,Age;
        public float Release {get;private set;}
        public float Drift {get;private set;}
        public float Offset {get{return Release+Drift;}}
        public bool Flying {get;private set;}
        public bool Done {get;private set;}
        public float Aim {get{return (float)Math.Sin(Clock*1.79f-1.33f)*1.53f;}}
        public int Hit {get;private set;}
        public bool Toss(FerryQuests book,Random wind)
        {
            if(Flying || Done || book.Coins<=0)return false;
            // Draw just once per paid shot. Its path and the final score share this sample.
            Release=Aim;
            Drift=(float)(wind.NextDouble()*2-1)*MaxDrift;
            book.Coins--;
            Flying=true;
            return true;
        }
        public static int Points(float x)
        {
            if(Math.Abs(x)<Radius)return 10;
            return Math.Abs(Math.Abs(x)-Spread)<Radius?3:0;
        }
        public bool Tick(float dt,FerryQuests book)
        {
            Clock+=dt;
            if(!Flying)return false;
            Age+=dt;
            if(Age<Flight)return false;
            Flying=false;
            Hit=Points(Offset);
            Done=true;
            if(Hit==10)
            {
                Won=!book.HasFox;
                book.HasFox=true;
            }
            book.TuhoBest=Math.Max(Hit,book.TuhoBest);
            return true;
        }
    }

    public sealed partial class TuhoArt:Shapes
    {
        public enum Part { Court, Arrow, Fox, Tail, Paw, Ear, Head }
        const int Red=0xbc2733,Gold=0xefbc5c;
        public TuhoArt(Part part)
        {
            if(part==Part.Court)
            {
                material=Fabric.TuhoStand;
                Box(Up*.011f,3.26f,.074f,.72f,0x643726);
                material=Fabric.LanternFrame;
                for(int s=-1;s<=1;s+=2)
                {
                    Box(Up*.016f+North*(.361f*s),3.25f,.009f,.005f,0xbe8847);
                    Box(Up*.009f+Right*(1.602f*s),.054f,.08f,.727f,0x9e713f);
                }
                for(int s=-1;s<=1;s+=2)
                {
                    V p=Right*(1.87f*s);
                    Tube(p,p+Up*2.22f,.067f,.072f,0x562421);
                    StreetLamp(p+Up*2.32f,.58f,false);
                    material=Fabric.LanternFrame;
                    Tube(p+Up*1.89f,p+Up*1.956f,.088f,.164f,0xc28d52);
                    Tube(p,p+Up*.16f,.164f,.115f,0x72533e);
                    // The pennant hangs on the player's side of the post.
                    V rod=p+Up*1.87f-North*.094f;
                    Tube(rod-Right*.28f,rod+Right*.28f,.037f,.037f,0x78432a);
                    for(int side=-1;side<=1;side+=2)
                    {
                        V tip=rod+Right*(side*.254f);
                        Tube(tip,tip+Right*(side*.048f),.047f,.028f,Gold,6);
                    }
                    V top=rod-North*.018f;
                    for(int i=0;i<10;i++)
                    {
                        float x=i*.04f-.20f,xx=x+.04f;
                        V a=top+Right*x,b=top+Right*xx;
                        V c=b-Up*(.98f+.87f*Math.Abs(xx)),d=a-Up*(.98f+.87f*Math.Abs(x));
                        material=Fabric.Plain;
                        Quad(a,b,c,d,Tint(0xbc2333,.86f+.14f*Cos(1.31f*i)));
                        material=Fabric.LanternFrame;
                        V front=North*.003f;
                        Quad(d-front,c-front,c+Up*.022f-front,d+Up*.022f-front,Gold);
                        if(i==0 || i==9)
                        {
                            V u=(i==0?a:b)-front,v=(i==0?d:c)-front,w=Right*(i==0?.012f:-.012f);
                            Quad(u,u+w,v+w,v,Gold);
                        }
                    }
                    for(int i=-1;i<=1;i++)
                    {
                        V q=top-Up*(.512f+i*.287f)-North*.004f;
                        float size=i==0?.129f:.066f;
                        for(int k=0;k<4;k++)
                        {
                            V a=(Up*Cos(k*Pi/2)+Right*Sin(k*Pi/2))*size;
                            V b=(Up*Cos((k+1)*Pi/2)+Right*Sin((k+1)*Pi/2))*size;
                            Quad(q+a,q+b,q+b*.72f,q+a*.72f,Gold);
                        }
                        if(i==0)Quad(q-Up*.055f,q+Right*.055f,q+Up*.055f,q-Right*.055f,Gold);
                    }
                }
                V line=Tuho.Line-Tuho.Center+Up*.045f;
                material=Fabric.Metal;
                Box(line,2.15f,.032f,.077f,Gold);
                for(int i=-1;i<=1;i++)Pot(Right*(i*Tuho.Spread));
            }
            if(part==Part.Arrow)
            {
                material=Fabric.Wood;
                Tube(new V(),Up*1.146f,.019f,.016f,0xf4c782);
                material=Fabric.Plain;
                for(int i=0;i<3;i++)
                {
                    V d=Ring(i*2.094f)*.062f;
                    Quad(Up*.754f,Up*.884f+d,Up*1.133f+d,Up*1.083f,Red);
                }
                Tube(new V(),Up*.103f,.025f,.024f,0x4b2930);
                Tube(Up*.713f,Up*.758f,.022f,.022f,Gold);
            }
            if(part==Part.Fox)FoxBody();
            if(part==Part.Ear)Ear(1);
            if(part==Part.Head)FoxHead();
            if(part==Part.Paw)FoxPaw();
            if(part==Part.Tail)FoxTail();
        }
        // Cross section from the foot, over the lip and down the inner wall.
        // Keep the inside of the neck clear all the way down to the seated arrow.
        static readonly float[] PotY={
            .047f,.060f,.086f,.103f,.130f,.184f,.249f,.320f,.389f,.451f,.510f,.568f,
            .622f,.664f,.705f,.749f,.802f,.835f,.851f,.863f,.879f,.901f,.922f,.935f,
            Tuho.Rim,Tuho.Rim,.928f,.897f,.75f,.656f,.51f,.28f};
        static readonly float[] PotR={
            .207f,.227f,.227f,.214f,.252f,.308f,.346f,.363f,.361f,.346f,.320f,.286f,
            .251f,.236f,.232f,.232f,.237f,.244f,.259f,.272f,.276f,.269f,.274f,.266f,
            .252f,Tuho.Radius,Tuho.Radius,Tuho.Radius,Tuho.Radius,.218f,.272f,.294f};

        void Pot(V p)
        {
            int tint=p.x==0?0xb32826:0x197c78;
            const int sides=48;
            float lastSlope=0;
            for(int i=1;i<PotY.Length;i++)
            {
                int next=Math.Min(i+1,PotY.Length-1);
                float slope=(float)Math.Atan2(PotR[i-1]-PotR[next],PotY[next]-PotY[i-1]);
                Fabric surface=i>=27?Fabric.PotInside:i>=24 || i<=2?Fabric.PotBrass:Fabric.PotGlaze;
                V baseRing=p+Up*PotY[i-1],top=p+Up*PotY[i];
                V a=North;
                for(int j=1;j<=sides;j++)
                {
                    V b=j==sides?North:Ring(-2*Pi*j/sides);
                    Patch(baseRing+a*PotR[i-1],baseRing+b*PotR[i-1],top+b*PotR[i],top+a*PotR[i],
                          tint,surface,(j-1f)/sides,lastSlope,(float)j/sides,slope);
                    if(i==PotY.Length-1)
                    {
                        material=Fabric.PotInside;
                        Tri(top,top+b*PotR[i],top+a*PotR[i],tint);
                    }
                    a=b;
                }
                lastSlope=slope;
            }
            // Paired bronze ears, clear of the scoring circle.
            material=Fabric.LanternFrame;
            for(int side=-1;side<=1;side+=2)
            {
                V axis=Right*side;
                V prev=p+axis*.244f+Up*.847f;
                for(int i=1;i<=14;i++)
                {
                    float angle=Pi*i/14;
                    V point=p+axis*(.249f+.093f*Sin(angle))+Up*(.735f+.112f*Cos(angle));
                    Tube(prev,point,.018f,.018f,0xb67739,7);
                    prev=point;
                }
                V ear=p+axis*.342f+Up*.735f;
                Oval(ear,.028f,.038f,.029f,Gold,8,4);
                Oval(ear-North*.021f,.018f,.023f,.012f,p.x==0?0x358f86:0xb33322,8,4);
            }
        }
    }
}
