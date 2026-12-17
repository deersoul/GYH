namespace GYH
{
    // Static footprints and moving wisps around the rig, in local coordinates facing +Z.
    public sealed class SpiritPath : Shapes
    {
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
            for(int i=0;i<50;i++)
            {
                V p=Ring(i*2.4f)*(.49f+.17f*Cos(i*3.5f))+Up*(.13f+1.83f*i/50);
                Oval(p,.009f,.015f,.009f,i%6==0?0xffcb74:0x66ffff,4,2);
            }
            for(int j=0;j<5;j++)
            {
                V prev=new V(),edge=new V();
                for(int k=0;k<=32;k++)
                {
                    float u=k/32f,a=u*3.7f+j*2.4f;
                    V p=Ring(a)*(.42f+.36f*u)+Up*(.12f+.69f*u+.12f*Sin(a*2));
                    V e=p+Up*(Sin(u*Pi)*(.038f+.014f*j));
                    if(k>0)Patch(prev,edge,e,p,0x52dee9,Fabric.Spirit,u-.03125f,0,u,1);
                    prev=p;edge=e;
                }
            }
        }
    }

    public sealed class FlowerShoes : Shapes
    {
        public FlowerShoes()
        {
            for(int side=-1;side<=1;side+=2)
            {
                V at=Right*(side*.108f)+Up*.052f;
                V toe=North.Turn(-.11f*side);
                material=Fabric.Ribbon;
                Oval(at,.093f,.039f,.205f,0xf7d294,18,6);
                Oval(at+Up*.028f,.096f,.044f,.199f,0xbe2b36,18,6);
                Oval(at+Up*.052f-toe*.055f,.073f,.024f,.131f,0x47172e,16,5);
                Oval(at+Up*.052f+toe*.124f,.084f,.051f,.097f,0xe54254,16,6);
                Tube(at+Up*.061f+toe*.192f,at+Up*.099f+toe*.244f,.026f,.004f,0xedae54,14);
                V bud=at+Up*.105f+toe*.116f;
                for(int k=0;k<5;k++)Oval(bud+Ring(k*Pi*.4f)*.026f,.017f,.006f,.017f,0xffd8a9,6,3);
                Oval(bud+Up*.005f,.012f,.008f,.012f,0xffa51c);
            }
            Box(new V(0,.144f,-.061f),.27f,.009f,.133f,0xffebb9,.15f);
            Box(new V(0,.151f,-.061f),.024f,.008f,.137f,0xae222f,.15f);
            material=Fabric.Light;
            for(int i=0;i<22;i++)
            {
                V p=Ring(i*2.4f)*.292f+Up*(.14f+i*.029f);
                Oval(p,.009f,.017f,.009f,0xffc877,5,2);
            }
        }
    }
}
