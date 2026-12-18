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
            if(f.Training || f.Tiger || f.EchoFight)return 0;
            int drops=0;
            for(int j=f.Alive;j<aliveBefore;j++)
            {
                if(random.Next(10)==0)drops++;
                if(Patrolling && PatrolKills<PatrolGoal)PatrolKills++;
            }
            Coins+=drops;
            return drops;
        }
        public int TuhoBest;
    }

    public sealed class Tuho
    {
        public const int Limit=3;
        public const float Spread=.99f,Radius=.211f,Rim=.94f,Flight=.88f;
        public static readonly V Center=new V(-4.62f,0,-15.27f),Line=Center-new V(0,0,3.42f);
        public int Throws,Score;
        public bool Won;
        public float Clock,Age,Offset;
        public bool Flying {get;private set;}
        public bool Done {get{return Throws==Limit && !Flying;}}
        public float Aim {get{return (float)Math.Sin(Clock*1.79f-1.33f)*1.53f;}}
        public int Hit {get;private set;}
        public bool Toss(FerryQuests book)
        {
            if(Flying || Done)return false;
            if(Throws==0)
            {
                if(book.Coins<1)return false;
                book.Coins--;
            }
            Offset=Aim;
            Age=0;
            Flying=true;
            Throws++;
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
            Score+=Hit;
            if(Hit==10)
            {
                Won=!book.HasFox || Won;
                book.HasFox=true;
            }
            book.TuhoBest=Math.Max(Score,book.TuhoBest);
            return true;
        }
    }

    public sealed class TuhoArt:Shapes
    {
        public enum Part { Court, Arrow, Fox, Tail, Paw }
        const int Snow=0xffefd6,Red=0xbc2733,Gold=0xefbc5c,Black=0x271832;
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
            if(part==Part.Fox)Fox();
            if(part==Part.Paw)
            {
                Oval(new V(0,-.078f,0),.054f,.108f,.054f,Snow);
                Oval(new V(0,-.173f,.021f),.053f,.046f,.075f,0xf7be89);
            }
            if(part==Part.Tail)
            {
                for(int i=0;i<18;i++)
                for(int j=0;j<12;j++)
                {
                    float a=i/18f,b=(i+1)/18f,u=j*Pi/6,v=(j+1)*Pi/6;
                    Quad(Tail(a,u),Tail(a,v),Tail(b,v),Tail(b,u),Tint(i>12?0x95ebea:Snow,.85f+.14f*Sin(u)));
                }
            }
        }
        V Tail(float t,float a)
        {
            float r=.011f+.154f*Sin(t*Pi);
            return new V(Cos(a)*r,.37f*t*t+Sin(a)*r,-.54f*t);
        }
        void Fox()
        {
            Oval(Up*.266f,.151f,.161f,.254f,Snow,16,9);
            V head=Up*.473f+North*.192f;
            Oval(head,.207f,.183f,.18f,Snow,22,11);
            Oval(head+new V(0,-.049f,.153f),.117f,.077f,.093f,0xfff8ec,14,8);
            Oval(head+new V(0,-.03f,.237f),.033f,.024f,.019f,Black);
            for(int s=-1;s<=1;s+=2)
            {
                V tip=head+new V(.195f*s,.318f,-.032f);
                Tube(head+Right*(s*.129f)+Up*.09f,tip,.089f,.008f,Snow,10);
                Tri(head+Right*(s*.067f)+Up*.125f+North*.081f,
                    head+Right*(s*.196f)+Up*.104f+North*.071f,tip+North*.024f,0xdd806e);
                V eye=head+new V(.095f*s,.004f,.158f);
                Oval(eye,.031f,.04f,.021f,Black,12,7);
                Oval(eye+new V(-.006f,.014f,.021f),.009f,.011f,.006f,0xffffee);
                for(int i=0;i<2;i++)
                    Tube(eye+new V(.031f*s,-.04f-i*.022f,-.01f),eye+new V(.079f*s,-.019f-i*.024f,-.038f),.009f,.003f,Red,6);
            }
            material=Fabric.Light;
            V gem=head+Up*.075f+North*.177f;
            Quad(gem-Right*.021f,gem+Up*.047f,gem+Right*.021f,gem-Up*.033f,0x41bcbd);
            material=Fabric.Plain;
            Tube(Up*.324f+North*.123f,Up*.359f+North*.143f,.16f,.16f,Red,18);
            Oval(Up*.283f+North*.286f,.034f,.042f,.037f,Gold);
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
