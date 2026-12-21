namespace GYH
{
    // Lit stepping stones lead from the village entrance to Yeoni.
    public sealed class PassClues : Shapes
    {
        public PassClues(bool lit)
        {
            if(lit)
            {
                Lamp(FerryQuests.BlueShrine+Up*1.831f-North*.121f,.454f);
                material=Fabric.Metal;
                Tube(FerryQuests.BlueShrine+Up*2.157f-North*.121f,FerryQuests.BlueShrine+Up*2.215f-North*.121f,.015f,.015f,0xae7a45,8);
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
            Box(p+Up*.166f,3.1f,.305f,2.06f,0x635e54);
            for(int i=-2;i<=2;i++)
            {
                Box(p+Up*.314f+Right*(i*.639f),.633f,.093f,2.133f,i%2==0?0x958a74:0x817d71);
                Box(p+Up*.159f+Right*(i*.611f)+North*1.023f,.604f,.211f,.042f,0x706c61);
            }
            Box(p+North*1.15f+Up*.09f,1.78f,.18f,.58f,0x827972);
            material=Fabric.Wood;
            Box(p+Up*1.28f-North*.53f,2.59f,1.95f,.23f,0x713829);
            Box(p+Up*.76f,2.49f,.28f,1.39f,0x653b30);
            Box(p+Up*2.32f,3.38f,.28f,2.22f,0x277268);
            Box(p+Up*.91f,2.57f,.056f,1.43f,0x86432c);
            Box(p+Up*.794f+North*.703f,2.46f,.022f,.024f,0xb78348);
            for(int s=-1;s<=1;s+=2)
            {
                V post=p+Right*(s*1.18f)+North*.73f;
                material=Fabric.Wood;
                Tube(post,post+Up*2.29f,.133f,.124f,0xac3225);
                material=Fabric.Ribbon;
                Box(post+Up*1.83f+North*.15f,.46f,1.38f,.032f,color);
                Box(post+Up*1.46f+North*.17f,.42f,.038f,.028f,0xffdf87);
                for(int k=0;k<2;k++)Box(post+Up*1.81f+Right*((k-.5f)*.406f)+North*.17f,.012f,1.33f,.013f,0xcd9047);
                Bracket(post+Up*2.023f,.86f);
                material=Fabric.Granite;
                Tube(post+Up*.33f,post+Up*.51f,.182f,.159f,0x80776a,10);
                material=Fabric.Wood;
                Tube(post+Up*.51f,post+Up*.562f,.14f,.14f,0x51312a,10);
                Box(post+Up*2.02f+North*.16f,.535f,.069f,.074f,0xc68a50);
                for(int k=0;k<2;k++)
                    Box(post+Up*(1.56f+.49f*k)+North*.171f,.435f,.018f,.018f,0xc79559);
            }
            V beam=p+North*1.116f+Up*2.305f;
            Patch(beam-Right*1.69f-Up*.123f,beam+Right*1.69f-Up*.123f,beam+Right*1.69f+Up*.123f,
                  beam-Right*1.69f+Up*.123f,0x348679,Fabric.Dancheong,0,0,12,1);
            material=Fabric.Wood;
            for(int k=0;k<=2;k++)
                Box(p+Up*(2.168f+k*.134f)+North*1.129f,3.43f,.033f,.043f,k==1?0x7d3a25:0xab7643);
            for(int k=-7;k<=7;k++)
                Box(p+Right*(k*.153f)+Up*1.54f-North*.392f,.032f,1.25f,.034f,0x462824);
            for(int k=0;k<5;k++)
                Box(p+Up*(1.06f+k*.267f)-North*.38f,2.39f,.04f,.05f,0x4f2e23);
            GiwaRoof(p+Up*2.514f,1.86f,1.41f,.984f,.308f,16);
        }
    }
}
