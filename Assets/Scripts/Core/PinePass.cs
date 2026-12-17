namespace GYH
{
    // Lit stepping stones lead from the village entrance to Yeoni.
    public sealed class PassClues : Shapes
    {
        public PassClues(bool lit)
        {
            if(lit)
            {
                Lamp(FerryQuests.BlueShrine+Up*1.56f+North*.18f,.77f);
                return;
            }
            material=Fabric.Light;
            for(int i=0;i<18;i++)
            {
                V p=FerryQuests.Pass+new V(.52f*i+(i%2==0?.14f:-.14f),.068f,-.74f-.666f*i);
                Oval(p,.079f,.012f,.117f,0x62ddea,6,2);
                Oval(p+new V(.085f,0,-.132f),.094f,.014f,.105f,0xadfaff,6,2);
            }
        }
    }

    public sealed partial class Ferry
    {
        void PinePass()
        {
            V gate=FerryQuests.Pass;
            for(int s=-1;s<=1;s+=2)
            {
                V foot=gate+Right*(2.14f*s);
                material=Fabric.Granite;
                Box(foot+Up*.17f,.65f,.34f,.65f,0x948879);
                material=Fabric.Wood;
                Tube(foot,foot+Up*4.28f,.18f,.136f,0xc5462c,10);
                for(int i=0;i<4;i++)
                {
                    V band=foot+Up*(.55f+i*.087f);
                    Tube(band,band+Up*.072f,.196f,.196f,0xd8b377);
                }
                Lamp(foot-Right*(s*.52f)+Up*2.91f,.68f);
                Tassel(foot-Right*(s*.52f)+Up*2.46f,.68f);
            }
            material=Fabric.Wood;
            Box(gate+Up*3.44f,5.92f,.21f,.25f,0xc54a2b);
            Box(gate+Up*4,6.14f,.23f,.31f,0x284e4c);
            for(int i=-8;i<=8;i++)
            {
                V tooth=gate+Right*(i*.233f);
                Tube(tooth+Up*3.54f,tooth+Up*4.41f,.046f,.046f,0xc64929,5);
                Tube(tooth+Up*4.41f,tooth+Up*4.63f,.087f,0,0xe9ae56,5);
            }
            material=Fabric.Metal;
            Tube(gate+Up*2.78f,gate+Up*3.43f,.34f,.19f,0xbe8a41,12);
            Tube(gate+Up*2.72f,gate+Up*2.81f,.41f,.38f,0xf0c163,12);
            Oval(gate+Up*2.66f,.088f,.12f,.088f,0x593525);
            Shrine(FerryQuests.RedShrine,0xd32e25);
            Shrine(FerryQuests.BlueShrine,0x1674c2);
            material=Fabric.Granite;
            for(int s=-1;s<=1;s+=2)
                for(int i=0;i<16;i++)
                {
                    float t=i/16f;
                    V stone=gate+new V(s*t*9,-.041f,-.65f-11.78f*t);
                    Oval(stone,.69f,.081f,.54f,i%2==0?0x958579:0x716c63,7,3);
                }
        }
        void Shrine(V p,int color)
        {
            material=Fabric.Granite;
            Box(p+Up*.18f,3.16f,.36f,2.09f,0x918879);
            Box(p+North*1.15f+Up*.09f,1.78f,.18f,.58f,0x827972);
            material=Fabric.Wood;
            Box(p+Up*1.28f-North*.53f,2.59f,1.95f,.23f,0x713829);
            Box(p+Up*.76f,2.49f,.28f,1.39f,0x653b30);
            Box(p+Up*2.32f,3.38f,.28f,2.22f,0x277268);
            for(int s=-1;s<=1;s+=2)
            {
                V post=p+Right*(s*1.18f)+North*.73f;
                material=Fabric.Wood;
                Tube(post,post+Up*2.29f,.133f,.124f,0xac3225);
                material=Fabric.Ribbon;
                Box(post+Up*1.83f+North*.15f,.46f,1.38f,.032f,color);
                Box(post+Up*1.46f+North*.17f,.42f,.038f,.028f,0xffdf87);
                Lamp(p+Right*(s*.78f)+Up*1.22f+North*.48f,.42f);
                for(int i=-10;i<=10;i++)
                {
                    V a=p+Right*(i*.174f)+North*(1.41f*s)+Up*(2.46f+.0034f*i*i);
                    V b=p+Right*(i*.135f)+Up*(3.46f+.001f*i*i);
                    material=Fabric.Plain;
                    Tube(a,b,.126f,.11f,i%2==0?0x273b54:0x435877,6);
                    Oval(a,.105f,.105f,.062f,0x9a956b,6,3);
                }
            }
            Tube(p-Right*1.74f+Up*3.56f,p+Right*1.74f+Up*3.56f,.143f,.143f,0x243040);
            material=Fabric.Metal;
            Tube(p+Up*.91f,p+Up*1.14f,.21f,.32f,0xba7d3b);
        }
    }
}
