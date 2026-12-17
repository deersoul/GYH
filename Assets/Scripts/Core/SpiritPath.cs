namespace GYH
{
    // One shared figure and trail, in local coordinates facing +Z.
    public sealed class SpiritPath : Shapes
    {
        static V Hem(float a,float t)
        {
            float r=.14f+t*(.23f+.038f*Cos(a*12));
            return new V(Sin(a)*r+.11f*t*t,1.32f-t*(1.04f+.1f*Cos(a*7)),Cos(a)*r*.84f-.14f*t*t);
        }

        public SpiritPath()
        {
            material=Fabric.Light;
            for(int i=0;i<8;i++)
            {
                V foot=new V(.23f*Sin(.68f*i)+(i%2==0?.12f:-.12f),.052f,1+i*.49f);
                Oval(foot,.057f,.011f,.072f,0x53e3fa,8,2);
                Oval(foot-North*.14f,.079f,.012f,.097f,0xa2fcff,8,2);
                for(int j=-2;j<=2;j++)
                    Oval(foot-North*.253f+Right*(.033f*j),.014f,.01f,.021f,0x8aecf5,5,2);
            }
            material=Fabric.Plain;
            for(int i=0;i<48;i++)
            {
                float a=Pi*i/24,b=Pi*(i+1)/24;
                int c=Tint(0x72c7de,.81f+.17f*Cos(12*a));
                Quad(Hem(a,0),Hem(b,0),Hem(b,.75f),Hem(a,.75f),c);
                Quad(Hem(a,.75f),Hem(b,.75f),Hem(b,1),Hem(a,1),0xb4ffff);
            }
            Oval(Up*1.46f,.194f,.242f,.134f,0xe0faff);
            Tube(Up*1.27f,Up*1.343f,.164f,.161f,0x216886,16);
            V face=Up*1.82f+North*.052f;
            Oval(face-North*.076f+Up*.024f,.176f,.215f,.162f,0x123757,16,10);
            Oval(face,.133f,.176f,.129f,0xcaf7fa,16,10);
            Oval(face+North*.122f-Up*.082f,.023f,.005f,.007f,0x3f6580);
            for(int side=-1;side<=1;side+=2)
            {
                V x=Right*side;
                V shoulder=x*.154f+Up*1.547f, elbow=x*.244f+Up*1.269f+North*.087f;
                Tube(shoulder,elbow,.1f,.115f,0xb4e6ef);
                Tube(elbow,Up*1.38f+x*.061f+North*.22f,.125f,.083f,0xd5fafc);
                Tube(elbow,elbow-Up*.42f-x*.075f,.103f,.036f,0xadeaf3);
                Oval(Up*(1.39f+side*.024f)+North*.223f+x*.03f,.064f,.034f,.046f,0xe2ffff);
                Tube(Up*1.64f+x*.075f+North*.059f,Up*1.395f-x*.075f+North*.14f,.024f,.017f,0x407699);
                for(int k=0;k<6;k++)
                {
                    V lockAt=face+x*(.111f+k*.011f)+North*(.079f-k*.034f);
                    Tube(face+Up*.16f+North*.058f,lockAt,.05f,.044f,0x123757);
                    Tube(lockAt,lockAt+x*(.02f+.017f*k)-Up*(.42f+.071f*k)+North*(.114f-.056f*k),.047f,.003f,0x184460);
                }
                V eye=face+x*.055f+North*.117f-Up*.012f;
                Oval(eye,.035f,.012f,.011f,0x124363);
                material=Fabric.Light;
                Oval(eye+North*.011f,.009f,.009f,.005f,0xb3ffff,6,3);
                material=Fabric.Plain;
            }
            material=Fabric.Light;
            for(int i=0;i<32;i++)
            {
                V p=Ring(i*2.4f)*(.48f+.16f*Cos(i*3.5f))+Up*(.24f+1.62f*i/32);
                Oval(p,.012f,.023f,.012f,0x66ffff,4,2);
            }
        }
    }
}
