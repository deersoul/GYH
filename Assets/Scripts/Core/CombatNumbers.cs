namespace GYH
{
    public sealed partial class Encounter
    {
        public enum HitKind { Charm, Lotus, Burn, Counter }
        public struct ImpactNumber
        {
            public V Origin;
            public float At;
            public int Target, Amount;
            public HitKind Kind;
        }
        public readonly ImpactNumber[] Impacts=new ImpactNumber[32];
        public int ImpactCount {get;private set;}
        public int LastImpact {get;private set;}
        void RegisterImpact(int target,int value,HitKind kind)
        {
            LastImpact=value;
            if(value<=0)return;
            V p=SourceLit && kind!=HitKind.Burn?VoiceRoot:Ground(target);
            if(Tiger)p.y+=TigerLeap*1.28f;
            Impacts[ImpactCount++%Impacts.Length]=new ImpactNumber{
                At=Time, Target=target, Amount=value, Origin=p, Kind=kind
            };
        }
    }
}
