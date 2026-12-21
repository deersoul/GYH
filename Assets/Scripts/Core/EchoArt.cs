namespace GYH
{
    // The fish pendant hangs below a bronze wind bell.
    public sealed class EchoArt:Shapes
    {
        public enum Part { Chime, Ripple }
        public EchoArt(Part part)
        {
            if(part==Part.Chime)Bell();
            else
            {
                material=Fabric.Flame;
                for(int j=0;j<40;j++)Tube(Ring(j*Pi/20),Ring((j+1)*Pi/20),.016f,.016f,0x4bcbb6,5);
            }
        }
        void Bell()
        {
            material=Fabric.Metal;
            Tube(Up*.23f,Up*1.44f,.016f,.016f,0xc78845);
            Oval(Up*.163f,.178f,.174f,.178f,0x719977,22,9);
            Tube(Up*(-.031f),Up*.205f,.223f,.166f,0x4b8980,26);
            Tube(Up*(-.128f),Up*(-.031f),.277f,.225f,0x70a491,26);
            for(int s=-1;s<=1;s+=2)
                Tube(Up*(s*.12f),Up*(s*.12f+.025f),s<0?.282f:.198f,s<0?.276f:.193f,0xfed579,28);
            for(int i=0;i<16;i++)
            {
                V a=Ring(i*Pi/8)*.213f;
                Oval(a+Up*.039f,.021f,.029f,.021f,0xebae55);
            }
            Tube(Up*(-.53f),Up*(-.123f),.009f,.014f,0x982b26);
            Oval(Up*(-.214f),.052f,.086f,.051f,0xe89038);
            material=Fabric.Light;
            V p=Up*(-.56f);
            Oval(p,.177f,.073f,.026f,0x42c6b1,16,6);
            Tri(p-Right*.125f,p-Right*.27f+Up*.095f,p-Right*.27f-Up*.09f,0x36caa6);
            Oval(p+Right*.112f+North*.025f,.013f,.014f,.009f,0x151732);
        }
    }
}
