// Small Windows viewer for the same mesh buffers, movement and character pose used by Unity.
// Build with tools/build-preview.ps1. No third-party libraries or Unity installation required.
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using GYH;

sealed class Preview : Form
{
    const string GL="opengl32.dll";
    [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr h);
    [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr h,IntPtr dc);
    [DllImport("gdi32.dll")] static extern int ChoosePixelFormat(IntPtr d,byte[] p);
    [DllImport("gdi32.dll")] static extern bool SetPixelFormat(IntPtr d,int f,byte[] p);
    [DllImport("gdi32.dll")] static extern bool SwapBuffers(IntPtr d);
    [DllImport(GL)] static extern IntPtr wglCreateContext(IntPtr d);
    [DllImport(GL)] static extern bool wglMakeCurrent(IntPtr d,IntPtr c);
    [DllImport(GL)] static extern bool wglDeleteContext(IntPtr c);
    [DllImport(GL)] static extern void glEnable(int a);
    [DllImport(GL)] static extern void glDisable(int a);
    [DllImport(GL)] static extern void glBlendFunc(int src,int dest);
    [DllImport(GL)] static extern void glRasterPos2f(float x,float y);
    [DllImport(GL)] static extern void glDrawPixels(int w,int h,int format,int kind,IntPtr pixels);
    [DllImport(GL)] static extern void glEnableClientState(int a);
    [DllImport(GL)] static extern void glClear(int a);
    [DllImport(GL)] static extern void glClearColor(float a,float b,float c,float d);
    [DllImport(GL)] static extern void glFogf(int name,float f);
    [DllImport(GL)] static extern void glFogfv(int name,float[] v);
    [DllImport(GL)] static extern void glViewport(int x,int y,int w,int h);
    [DllImport(GL)] static extern void glMatrixMode(int a);
    [DllImport(GL)] static extern void glLoadIdentity();
    [DllImport(GL)] static extern void glLoadMatrixf(float[] matrix);
    [DllImport(GL)] static extern void glFrustum(double l,double r,double b,double t,double n,double f);
    [DllImport(GL)] static extern void glVertexPointer(int size,int kind,int stride,IntPtr ptr);
    [DllImport(GL)] static extern void glColorPointer(int size,int kind,int stride,IntPtr ptr);
    [DllImport(GL)] static extern void glDrawArrays(int mode,int start,int count);
    [DllImport(GL)] static extern void glReadPixels(int x,int y,int w,int h,int format,int kind,IntPtr ptr);

    class Buffer
    {
        [StructLayout(LayoutKind.Sequential)]
        struct Vertex { public float x,y,z; public int rgba; }
        Vertex[] data;
        GCHandle pin;
        public Buffer(Shapes shape)
        {
            data=new Vertex[shape.Count];
            pin=GCHandle.Alloc(data,GCHandleType.Pinned);
            Upload(shape);
        }
        public void Upload(Shapes shape)
        {
            for(int i=0;i<shape.Count;i++)
            {
                V p=shape.Points[i];
                data[i].x=p.x; data[i].y=p.y; data[i].z=p.z;
                int c=shape.Colors[i];
                data[i].rgba=(c>>16)|(c&0xff00)|((c&255)<<16)|(-1<<24);
            }
        }
        public void Draw()
        {
            IntPtr ptr=pin.AddrOfPinnedObject();
            glVertexPointer(3,0x1406,16,ptr);
            glColorPointer(4,0x1401,16,IntPtr.Add(ptr,12));
            glDrawArrays(4,0,data.Length);
        }
        public void Release() { pin.Free(); }
    }

    Encounter fight=new Encounter();
    Movement motor { get { return fight.Player; } }
    Guide model=new Guide();
    IntPtr dc,rc;
    Buffer stage,hero;
    readonly bool[] key=new bool[256];
    Point last;
    bool roll, mouseCast, tap;
    readonly Timer timer=new Timer();
    readonly Stopwatch clock=new Stopwatch();
    readonly string capture;
    protected override CreateParams CreateParams
    {
        get { var cp=base.CreateParams; cp.ClassStyle|=32; return cp; }
    }
    Preview(string path)
    {
        capture=path;
        Text="귀야행   ·   나루지기       |       WASD 이동     좌클릭 또는 J 부적     Space 구르기     우클릭 시점     R 초기화     Esc 종료";
        ClientSize=new Size(1280,720);
        MinimumSize=new Size(640,400);
        StartPosition=FormStartPosition.CenterScreen;
        SetStyle(ControlStyles.Opaque | ControlStyles.AllPaintingInWmPaint,true);
        if(capture!=null) { ShowInTaskbar=false; Opacity=0; }
        timer.Interval=15;
        timer.Tick+=delegate { TickFrame(); };
        KeyDown+=delegate(object o,KeyEventArgs e) {
            if(e.KeyCode==Keys.Escape) Close();
            if(e.KeyCode==Keys.R || (fight.Finished && e.KeyCode==Keys.Enter)) fight=new Encounter(false,fight.Hero.Total);
            if(e.KeyCode==Keys.J && !key[e.KeyValue]) tap=true;
            if(e.KeyCode==Keys.Space && !key[e.KeyValue]) roll=true;
            if(e.KeyValue<256) key[e.KeyValue]=true;
        };
        KeyUp+=delegate(object o,KeyEventArgs e){ if(e.KeyValue<256) key[e.KeyValue]=false; };
        Deactivate+=delegate { Array.Clear(key,0,key.Length); roll=mouseCast=tap=false; };
        MouseDown+=delegate(object o,MouseEventArgs e){
            last=e.Location;
            if(e.Button!=MouseButtons.Left) return;
            if(fight.Finished) fight=new Encounter(false,fight.Hero.Total);
            else mouseCast=tap=true;
        };
        MouseUp+=delegate(object o,MouseEventArgs e){ if(e.Button==MouseButtons.Left) mouseCast=false; };
        MouseMove+=delegate(object o,MouseEventArgs e){
            float scale=3.8f/ClientSize.Height;
            if(e.Button==MouseButtons.Right) motor.Look((e.X-last.X)*scale,(e.Y-last.Y)*scale,0);
            last=e.Location;
        };
        MouseWheel+=delegate(object o,MouseEventArgs e){ motor.Look(0,0,e.Delta*.00375f); };
    }
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        dc=GetDC(Handle);
        byte[] p=new byte[40];
        p[0]=40; p[2]=1; p[4]=37; p[9]=32; p[23]=24;
        if(!SetPixelFormat(dc,ChoosePixelFormat(dc,p),p) || !wglMakeCurrent(dc,rc=wglCreateContext(dc)))
            throw new Exception("OpenGL context could not be created.");
        glEnable(0xb71); glEnable(0xb60);
        glClearColor(38/255f,72/255f,104/255f,1);
        glFogfv(0xb66,new float[]{38/255f,72/255f,104/255f,1});
        glFogf(0xb65,0x2601); glFogf(0xb63,10); glFogf(0xb64,50);
        glEnableClientState(0x8074); glEnableClientState(0x8076);
        stage=new Buffer(new Ferry());
        model.Pose(motor,fight);
        hero=new Buffer(model);
        clock.Start();
        if(capture==null) timer.Start();
    }
    int Held(Keys a,Keys b=Keys.None) { return key[(int)a]||key[(int)b]?1:0; }
    void TickFrame()
    {
        float dt=Math.Min(.1f,(float)clock.Elapsed.TotalSeconds); clock.Restart();
        if(WindowState==FormWindowState.Minimized) return;
        motor.Look((Held(Keys.E)-Held(Keys.Q))*1.95f*dt,0,0);
        fight.Tick(dt,Held(Keys.D,Keys.Right)-Held(Keys.A,Keys.Left),
                   Held(Keys.W,Keys.Up)-Held(Keys.S,Keys.Down),key[(int)Keys.ShiftKey],roll,tap||mouseCast||key[(int)Keys.J]);
        roll=tap=false;
        Render(null);
    }

    readonly Font ui=new Font("Malgun Gothic",14,FontStyle.Bold,GraphicsUnit.Pixel);
    readonly Font title=new Font("Malgun Gothic",20,FontStyle.Bold,GraphicsUnit.Pixel);
    readonly StringFormat center=new StringFormat { Alignment=StringAlignment.Center };
    Bitmap hud;
    void Hud(int w)
    {
        if(hud==null || hud.Width!=w)
        {
            if(hud!=null) hud.Dispose();
            hud=new Bitmap(w,112,PixelFormat.Format32bppPArgb);
        }
        using(var g=Graphics.FromImage(hud))
        using(var shade=new SolidBrush(Color.FromArgb(202,9,17,32)))
        {
            g.Clear(Color.Transparent);
            g.TranslateTransform(0,112); g.ScaleTransform(1,-1);
            g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.FillRectangle(shade,0,0,w,58);
            int a=w/5,b=w/3,c=(w-b)/2;
            g.DrawString("Lv."+fight.Hero.Level+"    체력    "+fight.Health+" / "+fight.Hero.MaxHealth,ui,Brushes.White,24,10);
            g.DrawString("나루지기",title,Brushes.Wheat,w/2,4,center);
            g.DrawRectangle(Pens.BurlyWood,24,36,a,11);
            g.FillRectangle(Brushes.IndianRed,25,37,(a-2)*fight.Health/fight.Hero.MaxHealth,9);
            g.DrawRectangle(Pens.BurlyWood,c,36,b,11);
            g.FillRectangle(Brushes.Turquoise,c+1,37,(b-2)*fight.Spirit/Encounter.MaxSpirit,9);
            g.DrawString(motor.Cooldown>0?"구르기  "+motor.Cooldown.ToString("0.0")+"초":"구르기 준비",ui,Brushes.Wheat,w-85,19,center);
            string prompt=fight.Finished ? (fight.Health==0?"등불이 꺼졌다":"나루지기 제압")+"   ·   클릭해서 다시 시작" :
                fight.State==ActionState.Waiting?"좌클릭 또는 J를 눌러 부적을 던지세요" :
                fight.State==ActionState.Warning?"물결이 밀려옵니다   ·   "+fight.Remaining.ToString("0.0")+"초" :
                fight.Hurt>0?"피격    -35":fight.Dodge>0?"회피 성공":fight.State==ActionState.Recovery?"반격 기회":"";
            if(prompt!="")
            {
                g.FillRectangle(shade,w/2-170,66,340,35);
                g.DrawString(prompt,ui,Brushes.Wheat,w/2,73,center);
            }
        }
        glDisable(0xb71); glDisable(0xb60); glEnable(0xbe2); glBlendFunc(1,0x303);
        glMatrixMode(0x1701); glLoadIdentity(); glMatrixMode(0x1700); glLoadIdentity();
        glRasterPos2f(-1,1-224f/ClientSize.Height);
        var bits=hud.LockBits(new Rectangle(0,0,w,112),ImageLockMode.ReadOnly,PixelFormat.Format32bppPArgb);
        glDrawPixels(w,112,0x80e1,0x1401,bits.Scan0);
        hud.UnlockBits(bits);
        glDisable(0xbe2); glEnable(0xb71); glEnable(0xb60);
    }

    void Render(string path)
    {
        int w=ClientSize.Width,h=ClientSize.Height;
        if(w<=0||h<=0||rc==IntPtr.Zero) return;
        glViewport(0,0,w,h);
        glClear(0x4100);
        glMatrixMode(0x1701); glLoadIdentity();
        double t=.4*Math.Tan(47*Math.PI/360), r=t*w/h;
        glFrustum(-r,r,-t,t,.4,95);
        glMatrixMode(0x1700);
        V eye=motor.Eye, z=(eye-motor.Target).Unit;
        V x=V.Cross(z,new V(0,1,0)).Unit,y=V.Cross(x,z);
        glLoadMatrixf(new float[]{x.x,y.x,z.x,0,x.y,y.y,z.y,0,x.z,y.z,z.z,0,
            -V.Dot(x,eye),-V.Dot(y,eye),-V.Dot(z,eye),1});
        stage.Draw();
        model.Pose(motor,fight); hero.Upload(model); hero.Draw();
        Hud(w);
        if(path!=null)
        {
            using(var bmp=new Bitmap(w,h,PixelFormat.Format24bppRgb))
            {
                var data=bmp.LockBits(new Rectangle(0,0,w,h),ImageLockMode.WriteOnly,PixelFormat.Format24bppRgb);
                glReadPixels(0,0,w,h,0x80e0,0x1401,data.Scan0);
                bmp.UnlockBits(data);
                bmp.RotateFlip(RotateFlipType.RotateNoneFlipY);
                bmp.Save(path,ImageFormat.Png);
            }
        }
        SwapBuffers(dc);
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if(capture==null) return;
        Directory.CreateDirectory(capture);
        Render(Path.Combine(capture,"ferry.png"));
        fight.Tick(.77f,.47f,1,false,false,true);
        motor.Look(-.3f,.07f,0);
        Render(Path.Combine(capture,"run.png"));
        fight.Tick(.56f,0,0,false,false,true);
        Render(Path.Combine(capture,"combat.png"));
        fight.Tick(.26f,1,0,false,true,false);
        Render(Path.Combine(capture,"roll.png"));
        Close();
    }
    protected override void OnPaint(PaintEventArgs e) { if(hero!=null) Render(null); }
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        timer.Stop(); timer.Dispose();
        ui.Dispose(); title.Dispose(); center.Dispose(); if(hud!=null) hud.Dispose();
        wglMakeCurrent(IntPtr.Zero,IntPtr.Zero); wglDeleteContext(rc); rc=IntPtr.Zero;
        ReleaseDC(Handle,dc); stage.Release(); hero.Release();
        base.OnFormClosed(e);
    }
    [STAThread] static void Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.ThrowException);
        Application.Run(new Preview(args.Length==2 && args[0]=="--capture"?args[1]:null));
    }
}
