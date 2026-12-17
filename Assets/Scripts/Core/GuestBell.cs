namespace GYH
{
    // A cast bell with a double lip, clapper, red cord and jade bead.
    public sealed class GuestBell : Shapes
    {
        public GuestBell()
        {
            material=Fabric.Ribbon;
            V baseAt=Up*.081f;
            int brass=0xe7a452,edge=0xffdc85;
            Oval(Up*.052f,.031f,.039f,.031f,0x976030,14,6);
            Tube(baseAt,baseAt+Up*.019f,.147f,.147f,edge,36);
            Tube(Up*.10f,Up*.146f,.143f,.108f,brass,36);
            Tube(Up*.146f,Up*.222f,.108f,.093f,brass,36);
            Oval(Up*.214f,.094f,.063f,.094f,brass,32,9);
            foreach(float h in new[]{.114f,.143f,.207f,.227f})
            {
                float r=h<.12f?.135f:h<.15f?.113f:.101f;
                Tube(Up*h,Up*(h+.008f),r,r,edge,36);
            }
            for(int i=0;i<16;i++)
            {
                V p=Ring(i*Pi/8)*.104f+Up*.18f;
                if(p.z>.06f)continue;
                Oval(p,.009f,.014f,.009f,i%2==0?edge:0x9d501f,6,4);
            }
            V last=new V();
            for(int i=0;i<=20;i++)
            {
                float t=Pi*i/10;
                V p=Up*(.29f+.04f*Cos(t))+Right*(.035f*Sin(t));
                if(i>0)Tube(last,p,.009f,.009f,edge);
                last=p;
            }
            V tie=Up*.327f;
            Oval(tie,.023f,.016f,.02f,0xd83930);
            for(int side=-1;side<=1;side+=2)
            {
                V dir=Right*side;
                for(int i=0;i<=22;i++)
                {
                    float t=Pi*i/11;
                    V p=tie+dir*(.061f*(1-Cos(t)))+Up*(.024f*Sin(t)+.018f*(1-Cos(t)));
                    if(i>0)Tube(last,p,.006f,.006f,0xd63626,6);
                    last=p;
                }
                Tube(tie,tie+dir*.132f-Up*.091f,.013f,.007f,0xa41b21);
            }
            Oval(tie+Up*.025f,.019f,.017f,.017f,0x51dbcf,10,6);
            material=Fabric.Light;
            for(int i=0;i<26;i++)
            {
                V p=Ring(i*2.41f)*(.21f+.05f*Sin(i))+Up*(.08f+.026f*i);
                Oval(p,.007f,.014f,.007f,i%4==0?0x5affed:0xffc567,5,2);
            }
        }
    }
}
