// Original two-panel gold leaf masks for the turned tuho vessels.
// Compile with csc /r:System.Drawing.dll and run from the project root.
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

class TuhoInlay
{
    static Graphics g;
    static readonly Brush gold=Brushes.White, cut=Brushes.Black;
    static void Curve(float width, params int[] xy)
    {
        Point[] points=new Point[xy.Length/2];
        for(int i=0;i<points.Length;i++)points[i]=new Point(xy[i*2],xy[i*2+1]);
        if(width==0 || width==-1)
        {
            using(var path=new GraphicsPath())
            {
                path.AddBeziers(points);
                g.FillPath(width==0?gold:cut,path);
            }
        }
        else using(var pen=new Pen(width>0?Color.White:Color.Black,Math.Abs(width)))
        {
            pen.StartCap=pen.EndCap=LineCap.Round;
            g.DrawBeziers(pen,points);
        }
    }
    static void Bloom(int x,int y,float s)
    {
        var saved=g.Save();
        g.TranslateTransform(x,y);
        g.ScaleTransform(s,s);
        for(int k=0;k<5;k++){
            g.FillEllipse(gold,-13,-33,26,29);
            g.RotateTransform(72);
        }
        g.FillEllipse(cut,-12,-12,24,24);
        g.FillEllipse(gold,-5,-5,10,10);
        g.Restore(saved);
    }
    static void Star(int x,int y,int w)
    {
        var saved=g.Save();
        g.TranslateTransform(x,y);
        g.ScaleTransform(w/20f,w/20f);
        Curve(0,0,-25, 3,-6,5,-4,19,0, 5,4,3,6,0,25, -3,6,-5,4,-19,0, -5,-4,-3,-6,0,-25);
        g.Restore(saved);
    }
    static void Fox()
    {
        // A seated fox in profile. Three sweeping tail tips frame the moon.
        g.FillEllipse(gold,137,89,238,238);
        g.FillEllipse(cut,158,100,219,219);
        Curve(0,258,369, 413,300,333,163,432,118, 393,174,465,281,347,351, 405,335,433,284,479,310, 417,319,418,430,233,421);
        Curve(-6,311,373, 369,334,397,296,401,226);
        Curve(-5,319,393, 376,386,410,340,426,333);
        Curve(0,235,363, 258,311,223,299,231,269, 203,268,176,245,147,223,
              186,228,185,189,222,189, 224,174,221,132,235,103, 255,131,268,149,276,172,
              291,152,306,145,327,134, 326,174,312,191,311,210, 309,242,339,260,349,271,
              339,271,327,269,315,264, 345,304,341,351,302,387, 271,389,247,380,235,363);
        Curve(-1,186,218, 210,222,217,202,228,205, 219,222,201,227,186,218);
        Curve(-1,236,178, 232,155,235,142,237,137, 250,153,255,164,259,175);
        Curve(-1,251,246, 263,262,300,278,308,326, 286,294,262,293,251,246);
        Curve(0,336,388, 210,432,154,347,92,315, 131,387,124,462,286,432, 319,425,338,401,336,388);
        Curve(-5,295,414, 241,432,181,417,157,389);
        Star(135,143,18);Star(359,94,16);Star(97,268,26);Star(186,308,12);
    }
    static void Plum()
    {
        Curve(0,28,399, 131,391,99,298,219,290, 339,280,278,164,441,114,
              307,184,356,290,233,304, 126,316,137,403,28,410);
        Curve(7,198,298, 192,234,104,248,107,158);
        Curve(4,147,244, 145,209,194,184,184,111);
        Curve(6,278,283, 316,239,392,315,447,211);
        Curve(4,317,232, 332,193,306,138,282,132);
        Curve(5,111,364, 159,390,210,327,263,400);
        Curve(0,242,292, 220,254,218,214,258,192, 269,235,247,252,242,292);
        Curve(0,356,268, 382,228,399,223,416,228, 401,262,376,254,356,268);
        Curve(0,86,344, 83,285,49,288,40,267, 32,304,54,328,86,344);
        Curve(0,319,328, 332,352,362,391,411,348, 355,361,366,322,319,328);
        Bloom(202,272,1.65f);Bloom(326,201,1.32f);Bloom(114,186,.95f);
        Bloom(193,139,.66f);Bloom(134,361,.81f);Bloom(377,270,.98f);
        Bloom(293,133,.63f);Bloom(269,398,.77f);Bloom(431,121,.79f);
        Star(232,93,14);Star(73,243,13);Star(304,356,14);Star(395,409,18);
    }
    static void Main()
    {
        using(var atlas=new Bitmap(1024,512,PixelFormat.Format24bppRgb))
        using(g=Graphics.FromImage(atlas))
        {
            g.Clear(Color.Black);
            g.SmoothingMode=SmoothingMode.AntiAlias;
            Fox();
            g.TranslateTransform(512,0);
            Plum();
            atlas.Save("Assets/Resources/TuhoInlay.png",ImageFormat.Png);
        }
    }
}
