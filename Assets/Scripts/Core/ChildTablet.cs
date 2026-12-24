namespace GYH
{
    public sealed class ChildTablet : Shapes
    {
        public ChildTablet(float[][] strokes)
        {
            material=Fabric.Wood;
            Box(new V(),.216f,.413f,.037f,0x6a3021);
            material=Fabric.Metal;
            for(int s=-1;s<=1;s+=2)
            {
                Box(Right*(s*.1f),.012f,.415f,.043f,0xbe8348);
                Box(Up*(s*.2f),.213f,.012f,.043f,0xcc904c);
            }
            material=Fabric.Plain;
            Box(North*.021f,.176f,.373f,.007f,0xfed695);
            foreach(var line in strokes)
            {
                V prev=new V();
                float prevWidth=0;
                for(int k=0;k<line.Length;k+=3)
                {
                    V p=new V(-line[k]*.00213f+.0012f*Sin(k),.148f-.00165f*line[k+1],.026f);
                    float width=.0013f+.00132f*line[k+2];
                    if(k>0)Tube(prev,p,prevWidth,width,0x301813,7);
                    Oval(p,width,width,.002f,0x351910,7,4);
                    prev=p;prevWidth=width;
                }
            }
            material=Fabric.Silk;
            for(int side=-1;side<=1;side+=2)
            {
                V prev=Up*.214f;
                for(int k=1;k<=22;k++)
                {
                    float t=k/22f;
                    V tip=Up*(.214f+.126f*Sin(5*t)-.27f*t)+Right*(side*(.49f*t+.028f*Sin(9*t)))+North*(.006f-.009f*t);
                    V edge=Up*(.034f+.006f*Sin(t*4));
                    Quad(prev-edge,prev+edge,tip+edge,tip-edge,0xa12229);
                    material=Fabric.Metal;
                    Tube(prev+edge*.73f+North*.002f,tip+edge*.73f+North*.002f,.0017f,.0017f,0xd4a54e,4);
                    material=Fabric.Silk;prev=tip;
                }
            }
            for(int s=-1;s<=1;s+=2)
            {
                V last=Up*.205f;
                for(int k=1;k<=18;k++)
                {
                    float a=Pi*k/9;
                    V p=Up*(.214f+.024f*Sin(a))+Right*(s*.056f*(1-Cos(a)))+North*.009f;
                    Tube(last,p,.008f,.009f,0xc02a25,6);last=p;
                }
                Tube(Up*.206f,Up*.278f+Right*(s*.057f),.013f,.01f,0xad141b,6);
            }
            material=Fabric.Metal;
            Oval(Up*.21f+North*.017f,.019f,.019f,.01f,0xfdb64e,12,6);
        }
    }
}
