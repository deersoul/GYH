using System;

namespace GYH
{
    public sealed partial class FerryQuests
    {
        // Zero is unequipped, ids on disk are one-based. Old saves have no arrays.
        public int[] FishCount,FishBest;
        public int FishCharm,SpareFish;
        public void PrepareFish()
        {
            int n=Angling.Fish.Length;
            if(FishCount==null || FishCount.Length<n)Array.Resize(ref FishCount,n);
            if(FishBest==null || FishBest.Length<n)Array.Resize(ref FishBest,n);
            if(FishCharm<0 || FishCharm>n || FishCharm>0 && FishCount[FishCharm-1]==0)FishCharm=0;
        }
        public int SpeciesCount
        {
            get {int count=0;foreach(int n in FishCount)if(n>0)count++;return count;}
        }
        public bool TradeCatch()
        {
            if(SpareFish<5)return false;
            Coins+=SpareFish/5;
            SpareFish%=5;
            return true;
        }
        public bool WearFish(int index)
        {
            if(index<0 || index>=FishCount.Length || FishCount[index]<1)return false;
            FishCharm=FishCharm==index+1?0:index+1;
            return true;
        }
    }

    public enum CastStage { Ready, Waiting, Bite, Reel, Lift, Caught, Lost, Stone }
    public sealed class Angling
    {
        public static readonly V Spot=new V(5.93f,0,1.58f);
        public struct Species
        {
            public readonly string Name;
            public readonly int Rank,Tint,Accent,Low,High;
            public readonly float Depth;
            public Species(string name,int rank,int tint,int accent,int low,int high,float depth)
            { Name=name;Rank=rank;Tint=tint;Accent=accent;Low=low;High=high;Depth=depth; }
        }
        // Append new entries to keep saved records stable. Length is measured in millimetres.
        public static readonly Species[] Fish={
            new Species("붕어",0,0x968559,0xf8dd98,110,410,.29f),
            new Species("피라미",0,0x4b8b9f,0xff7e61,70,197,.16f),
            new Species("송사리",0,0xc69953,0xfff7b3,22,54,.14f),
            new Species("은어",0,0x527a61,0xe9df59,135,269,.17f),
            new Species("누치",0,0x627890,0xb6e5e5,193,605,.2f),
            new Species("잉어",1,0xab6b37,0xffaa57,213,987,.25f),
            new Species("메기",1,0x454350,0xbc9e9f,279,1030,.16f),
            new Species("참돔",1,0xed6865,0xffb7a4,240,902,.32f),
            new Species("줄돔",1,0x81afc0,0xcdebee,165,470,.36f),
            new Species("비단잉어",2,0xf6efdc,0xfc4d24,285,940,.23f),
            new Species("황금붕어",2,0xff8c19,0xffeb6b,120,455,.30f),
            new Species("월광어",3,0x5e88fe,0x9ffeff,305,836,.27f),
            new Species("도깨비잉어",3,0xd33442,0xffbf6f,425,1166,.25f),
            new Species("청룡어",4,0x128f86,0x9affe2,612,1522,.19f),
            new Species("황천금룡",4,0xe17c06,0xfff798,811,1804,.20f)
        };
        public static readonly string[] Ranks={"일반","고급","희귀","영웅","전설"};
        readonly Random rng;
        public Angling(Random random){rng=random;}
        public CastStage Stage {get;private set;}
        public int Id {get;private set;}
        public Species Target {get{return Fish[Id];}}
        public int Size {get;private set;}
        public bool First,Record,Perfect,Lit;
        public const float Wait=25f;
        public float Age,Tension,Progress,Pull;
        float pullPhase;
        public bool Pebble {get;private set;}
        public string Reason;
        public float Window {get{return 1.75f-.12f*Target.Rank;}}
        public bool Idle {get{return Stage==CastStage.Ready || Stage==CastStage.Caught || Stage==CastStage.Lost || Stage==CastStage.Stone;}}
        float Dice(){return (float)rng.NextDouble();}
        void Go(CastStage stage){Stage=stage;Age=0;}
        public void Reset(){Go(CastStage.Ready);}
        public void Cast(bool lamp)
        {
            if(!Idle)return;
            Lit=lamp;
            int roll=rng.Next(lamp?100:95);
            Id=roll<55?rng.Next(5):roll<83?rng.Next(5,9):roll<95?rng.Next(9,11):roll<99?rng.Next(11,13):rng.Next(13,15);
            pullPhase=Dice()*6.28f;
            Pebble=rng.Next(2)==0;
            Reason=null; First=Record=Perfect=false;
            Size=0; Tension=.4f; Progress=Pull=0;
            Go(CastStage.Waiting);
        }
        void Miss(string reason){Reason=reason;Go(CastStage.Lost);}
        public void Tick(float dt,bool tap,bool held,FerryQuests book)
        {
            Age+=dt;
            switch(Stage)
            {
                case CastStage.Waiting:
                    if(Age>=Wait)Go(CastStage.Bite);
                    break;
                case CastStage.Bite:
                    if(Age>Window)Miss("미끼만 물고 달아났어요.");
                    else if(tap)
                    {
                        Perfect=Age<=.67f;
                        if(Perfect)Progress=.12f;
                        Go(CastStage.Reel);
                    }
                    break;
                case CastStage.Reel:
                    Pull=(float)Math.Max(0,Math.Sin(3.15*Age+pullPhase)+.21*Math.Sin(6.3*Age));
                    Tension+=dt*((held?.38f:-.41f)+Pull*(.21f+.035f*Target.Rank));
                    if(Tension>=1)Miss("줄이 끊어졌어요.");
                    else if(Tension<=0)Miss("줄이 느슨해져 놓쳤어요.");
                    else
                    {
                        float efficiency=Tension>.23f && Tension<.78f?1:.52f;
                        Progress+=dt*(held?efficiency:.105f)/(2.73f+.39f*Target.Rank);
                        if(Progress>=1)
                        {
                            Progress=1;
                            Size=Target.Low+(int)((Target.High-Target.Low)*Math.Sqrt(Dice()*Dice()));
                            Go(CastStage.Lift);
                        }
                    }
                    break;
                case CastStage.Lift:
                    if(Age<1.42f)break;
                    if(Pebble){Go(CastStage.Stone);break;}
                    First=book.FishCount[Id]==0;
                    Record=!First && Size>book.FishBest[Id];
                    if(!First)book.SpareFish++;
                    book.FishCount[Id]++;
                    book.FishBest[Id]=Math.Max(Size,book.FishBest[Id]);
                    Go(CastStage.Caught);
                    break;
            }
        }
    }
}
