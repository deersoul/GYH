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
        public enum Part { Court, Arrow, Fox, Tail, Paw, Head }
        const int Red=0xbc2733,Gold=0xefbc5c;
        public TuhoArt(Part part)
        {
            if(part==Part.Court)
            {
                material=Fabric.Wood;
                Box(Up*.028f,3.26f,.041f,.71f,0x643726);
                for(int s=-1;s<=1;s+=2)
                {
                    V p=Right*(1.87f*s);
                    Tube(p,p+Up*2.22f,.067f,.072f,0x562421);
                    Lamp(p+Up*2.32f,.58f);
                    material=Fabric.Wood;
                    Box(p+Up*1.87f,.56f,.064f,.092f,0xcd9b5a);
                    material=Fabric.Plain;
                    Box(p+Up*1.24f,.42f,1.18f,.045f,0x90212a);
                    for(int i=0;i<3;i++)
                    {
                        V q=p+Up*(.86f+i*.37f)-North*.028f;
                        Quad(q-Up*.146f,q+Right*.14f,q+Up*.146f,q-Right*.14f,Gold);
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
            if(part==Part.Head)FoxHead();
            if(part==Part.Paw)FoxPaw();
            if(part==Part.Tail)FoxTail();
        }
        void Pot(V p)
        {
            bool center=p.x==0;
            int glaze=center?0xbc302d:0x16636b;
            float[] y={.02f,.09f,.178f,.34f,.49f,.55f,.68f,.84f,.878f,Tuho.Rim};
            float[] r={.23f,.227f,.32f,.368f,.33f,.305f,.232f,.231f,.267f,.267f};
            for(int i=1;i<y.Length;i++)
            for(int j=0;j<36;j++)
            {
                V a=Ring(j*Pi/18),b=Ring((j+1)*Pi/18);
                V q=p+Up*y[i-1],w=p+Up*y[i];
                int col=i==1 || i==5 || i==9?Gold:glaze;
                Quad(q+a*r[i-1],q+b*r[i-1],w+b*r[i],w+a*r[i],Tint(col,.85f+.14f*a.x+.085f*Sin(i)));
                if(i==9)
                {
                    Quad(w+a*r[i],w+b*r[i],w+b*Tuho.Radius,w+a*Tuho.Radius,Gold);
                    Quad(w+a*Tuho.Radius,w+b*Tuho.Radius,q+b*Tuho.Radius-Up*.32f,q+a*Tuho.Radius-Up*.32f,0x482826);
                    Tri(q-Up*.32f,q+b*Tuho.Radius-Up*.32f,q+a*Tuho.Radius-Up*.32f,0x150e16);
                }
            }
            V front=p-North*.374f+Up*.331f;
            for(int j=0;j<5;j++)
                Oval(front+new V(.089f*Sin(1.257f*j),.089f*Cos(1.257f*j),0),.053f,.051f,.011f,Gold);
            Oval(front,.038f,.038f,.019f,Gold);
        }
    }
}
