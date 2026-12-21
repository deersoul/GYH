using UnityEngine;
using static UnityEngine.Mathf;
using P=UnityEngine.Vector3;

internal enum Apparition { Echo, Judge, Monk, Afterimage }

internal sealed partial class RiverFigure
{
    // All three figures share a human scale. The transform sets their height in each arena.
    const float BrowHeight=1.65f;
    Apparition role;
    bool IsEcho=>role==Apparition.Echo || role==Apparition.Afterimage;
    bool IsMonk=>role==Apparition.Monk;
    bool IsJudge=>role==Apparition.Judge;
    int AshSkin=>IsEcho?0xc9c5bc:IsJudge?0xb9a593:0xaa9890;

    public Mesh ApparitionMesh(Apparition part)
    {
        role=part;
        bool trace=part==Apparition.Afterimage;
        nod=1;
        HollowFace(trace);
        if(IsEcho)DampHair(trace);
        else
        {
            OldBeard();
            if(IsJudge)CourtCap();
        }
        nod=0;
        if(!trace)SpiritRobes();
        else
            Surface(28,10,Finish.Cloth,0x27303a,(u,t)=>new P(.32f*Sin(Tau*u)*t,1.565f-.345f*t*t,.139f*Cos(Tau*u)*t));
        return FinishMesh("Spirit "+part);
    }
    float SkullRadius(float y)
    {
        float t=y/.17f;
        return (IsEcho?.119f:IsMonk?.127f:.117f)*Sqrt(Max(.0001f,1-t*t))
             *(1-(IsEcho?.217f:.127f)*Bell((y+.114f)/.054f));
    }
    float FacePlane(float d,float y)
    {
        float orbit=Bell((d-.053f)/.035f);
        float nose=Bell(d/.017f)*((IsJudge?.035f:.024f)*Bell((y+.018f)/.055f)+.033f*Bell((y+.05f)/.018f))
            +.017f*Bell((d-.018f)/.011f)*Bell((y+.054f)/.011f);
        float cheek=(IsJudge?.025f:.017f)*Bell((d-.073f)/.038f)*Bell((y+.036f)/.027f);
        float gaunt=Bell((d-.076f)/.027f)*Bell((y+.08f)/.034f);
        float brow=(IsEcho?.013f:.023f)*Bell((y-.023f-d*.11f)/.018f)*orbit;
        float mouth=.017f*Bell(d/.051f)*Bell((y+.085f)/.029f);
        float chin=.028f*Bell(d/.047f)*Bell((y+.134f)/.021f);
        float furrow=IsEcho?0:.004f*Bell((d-.029f+(.055f+y)*.52f)/.006f)*Bell((y+.077f)/.029f);
        return nose+brow+cheek+mouth+chin-.019f*orbit*Bell(y/.016f)-.016f*gaunt-furrow;
    }
    P Visage(float x,float y,float add=0)
    {
        float cosine=Sqrt(Clamp01(1-Pow(x/SkullRadius(y),2)));
        return new P(x,BrowHeight+y,.044f+.131f*Sqrt(Clamp01(1-y*y/.0289f))*cosine+
            FacePlane(Abs(x),y)*cosine+add);
    }
    void HollowFace(bool trace)
    {
        Surface(trace?42:96,trace?34:76,Finish.Skin,AshSkin,(u,t)=>{
            float y=.3398f*(t-.5f),a=(u-.5f)*Tau,x=SkullRadius(y)*Sin(a);
            if(Cos(a)>0)return Visage(x,y);
            return new P(x,BrowHeight+y,.044f+.169f*Cos(a)*Sqrt(Clamp01(1-y*y/.0289f)));
        });
        for(int s=-1;s<=1;s+=2)
        {
            // Shadowed orbit, actual lid rims and a small wet catchlight.
            P Lid(float t,float h,float bias)
            {
                float x=.022f+.062f*t;
                float socket=IsEcho?.009f:IsJudge?.0086f:.0065f;
                float y=-.005f+(IsEcho?.002f:.009f)*t+socket*h*Pow(Max(.0001f,Sin(PI*t)),.81f);
                return Visage(x*s,y,bias);
            }
            Surface(20,7,Finish.Eye,IsEcho?0x857875:0x431f19,(u,t)=>Lid(u,t*2-1,.002f+.005f*Sin(u*PI)*Sin(t*PI)));
            if(!trace)
            {
                for(int edge=-1;edge<=1;edge+=2)
                {
                    int col=edge>0?0x221a20:0x715653;
                    Sweep(t=>Lid(t,edge,.003f),(a,t)=>.0006f+.0019f*Sin(t*PI),6,20,Finish.Thread,col);
                    Sweep(t=>Lid(t,edge*1.86f,.0006f),(a,t)=>.0014f*Sin(t*PI),5,15,Finish.Thread,0x554344);
                }
                for(int j=0;j<(IsMonk?12:IsJudge?11:7);j++)
                {
                    float dy=j*.0014f;
                    Sweep(t=>Visage(s*(.016f+.083f*t),(IsJudge?.009f+.023f*t-.005f*t*t:.017f-.006f*t*t+(IsEcho?.007f*(1-t):.005f*t))+.01f*Sin(PI*t)+dy,.002f+.0007f*Sin(t*9+j)),
                        (a,t)=>(IsMonk?.0018f:IsJudge?.0021f:.0013f)*(.65f+.36f*Sin(PI*t)-.51f*t),5,14,Finish.Hair,IsMonk?(j%2==0?0xdfdacc:0x999293):0x302531);
                }
                Ellipse(Visage(s*.014f,-.06f,.0006f),.006f,.0029f,.0026f,0x301e25,Finish.Thread,10);
                Ellipse(new P(s*.12f,1.615f,.02f),.021f,IsMonk?.051f:.038f,.022f,AshSkin,Finish.Eye);
            }
        }
        // Curved lips frame a recessed mouth. The jaw opens in the voice shader.
        for(int s=-1;s<=1;s+=2)
        {
            Surface(28,5,Finish.Thread,IsEcho?0x622834:0x492d32,(u,t)=>{
                float x=2*u-1,full=Max(0,1-x*x),arch=.003f*Bell((Abs(x)-.22f)*8);
                float h=IsEcho?.012f:.0015f;
                float y=-.089f-(IsJudge?.011f:.004f)*x*x+s*full*(h+.0065f*t)+(s>0?arch:0);
                return Visage((IsJudge?.047f:.039f)*x,y,.001f+full*(.002f+.003f*Sin(t*PI)));
            });
        }
        Surface(30,8,Finish.Thread,0x130b15,(u,t)=>{
            float x=2*u-1;
            return Visage((IsJudge?.047f:.039f)*x,-.089f-(IsJudge?.011f:.004f)*x*x+(2*t-1)*(IsEcho?.014f:.0026f)*(1-x*x),.0025f);
        });
    }
    void DampHair(bool trace)
    {
        // A centre part with heavy, rain-darkened locks and separate damp strands.
        nod=2;
        Surface(46,19,Finish.Hair,0x12131c,(u,t)=>{
            float a=(u-.5f)*Tau,b=t*(1.126f+1.22f*SmoothStep(0,1,Abs(a)*.66f)+.063f*Cos(a*8));
            return new P(.139f*Sin(a)*Sin(b),1.651f+.19f*Cos(b),.035f+.158f*Cos(a)*Sin(b));
        });
        for(int s=-1;s<=1;s+=2)
        {
            for(int j=0;j<(trace?12:40);j++)
            {
                float a=Range(.41f,2.98f),h=Cos(a),len=Range(.69f,1.46f);
                float x=Range(.11f,.234f),sway=Range(-.22f,.24f);
                P root=new P(s*.055f*Sin(a),1.796f,.035f+.074f*h);
                P b=new P(s*(.17f+.029f*h),1.721f,.019f+.248f*h);
                P c=new P(s*x,1.49f-.25f*len,h*.45f-.071f);
                P tip=new P(s*(x+sway+.24f),1.82f-len,h*.42f-.33f);
                float w=j%4==0?.004f:Range(.014f,.036f);
                int color=j%5==0?0x252538:0x10111b;
                Lock(root,b,c,tip,w,color,.36f,trace?7:17);
            }
            for(int k=0;k<(trace?4:18);k++)
            {
                float drift=Range(-.048f,.055f);
                float x=Range(.023f,.142f);
                P root=new P(s*.019f,1.806f,.116f);
                P b=new P(s*x,1.734f,.284f);
                P c=new P(s*(x+drift),1.471f,.165f);
                P tip=new P(s*(x+.083f),Range(1.01f,1.48f),.321f);
                Lock(root,b,c,tip,k%3==0?.008f:.0021f,0x15151e,.52f,17);
            }
        }
    }
    void OldBeard()
    {
        nod=2;
        for(int s=-1;s<=1;s+=2)
        {
            int dark=IsJudge?0x151320:0x53515a;
            // Follow the jaw up to the temple. Layer loose tapered hairs over a dark base.
            P Beard(float u,float t)
            {
                float y=-.112f+.066f*u*u-.004f*Cos(8*u)+.0017f*Sin(62*u);
                float x=s*((IsMonk?.102f:.108f)*u);
                var root=Visage(x,y,.002f);
                float len=(IsMonk?.356f:.258f)*(1-.54f*u*u);
                var tip=new P(x*.49f,1.542f-len,.331f-.02f*u*u);
                return Arc(root,root+new P(.022f*x,-.063f,.119f),
                    tip+new P(.044f*s*u,.126f,.038f),tip,t);
            }
            Surface(26,14,Finish.Hair,dark,Beard);
            for(int j=0;j<53;j++)
            {
                float u=(j+.32f)/54;
                var root=Beard(u,0);
                var end=Beard(u,1)+new P(Range(-.018f,.018f),Range(-.048f,.049f),Range(-.008f,.039f));
                int c=IsMonk?(j%4==0?0xb9b5ad:0x787887):(j%6==0?0x493b42:0x231f2b);
                Lock(root,Beard(u,.2f)+Z*.018f,Beard(u,.68f)+Z*.044f,end,Range(.003f,.011f),c,.55f,13);
            }
            for(int j=0;j<22;j++)
            {
                float u=j/21f;
                P a=Visage(s*(.002f+u*.026f),-.073f+.006f*u,.001f);
                P b=Visage(s*(.021f+.013f*u),-.08f+.01f*u,.014f);
                P c=Visage(s*(.045f+.019f*u),-.097f,.021f);
                P end=new P(s*(.063f+.023f*u),1.446f+Range(-.029f,.057f),.245f-.03f*u);
                Lock(a,b,c,end,.0052f,IsMonk?(j%3==0?0xcfc6b7:0x8d8585):0x1a1620,.57f,14);
            }
            if(IsJudge)
            for(int j=0;j<15;j++)
            {
                float u=j/14f;
                var a=new P(s*(.083f+.04f*u),1.754f,.138f-.077f*u);
                Lock(a,new P(s*.147f,1.659f,.083f-u*.049f),
                    new P(s*.118f,1.552f,.083f),Beard(.82f,.52f)+Y*Range(-.052f,.079f),.012f,0x191522,.56f,12);
            }
        }
    }
    void CourtCap()
    {
        nod=1;
        Surface(48,10,Finish.Cloth,0x171425,(u,t)=>new P((.172f-.042f*t)*Sin(u*Tau),1.734f+.235f*t,.019f+(.177f-.039f*t)*Cos(u*Tau)-.047f*t));
        Ellipse(new P(0,1.965f,-.029f),.131f,.025f,.143f,0x161322,Finish.Cloth,22);
        for(int k=0;k<3;k++)Sweep(t=>Ring(Tau*t)*(.178f-k*.008f)+Y*(1.739f+.026f*k)+Z*.02f,
            (a,t)=>k==1?.012f:.004f,6,40,Finish.Brass,k==1?0x802031:0xb28a53);
        Ellipse(new P(0,1.786f,.204f),.034f,.045f,.009f,Gilt,Finish.Brass,12);
        Ellipse(new P(0,1.786f,.212f),.022f,.032f,.01f,0x6b1b24,Finish.Brass,12);
        for(int s=-1;s<=1;s+=2)
        {
            P Wing(float u,float t)=>new P(s*(.113f+.341f*t),1.79f+.095f*t*t+(.104f-.046f*t)*u,-.069f-.097f*t);
            Surface(6,18,Finish.Straw,Lacquer,Wing);
            for(int k=0;k<2;k++)Sweep(t=>Wing(k,t),(a,t)=>.004f,5,15,Finish.Brass,0x906641);
            Line(Wing(0,1),Wing(1,1),.005f,.004f,Gilt);
            for(int j=0;j<3;j++)
            {
                P a=new P(s*(.129f+.021f*j),1.768f,.127f-j*.036f);
                P b=a+new P(.025f*s,-.233f-.046f*j,.061f);
                Line(a,b,.003f,.0025f,Gilt);
                for(int k=1;k<=8;k++)
                    Ellipse(P.Lerp(a,b,k*.125f),.009f,.013f,.009f,k%3==0?Gilt:0x772235,Finish.Brass,6);
                Line(b,b-Y*.095f,.012f,.004f,Wine,Finish.Thread);
            }
        }
    }
    void SpiritRobes()
    {
        float broad=IsEcho?.263f:IsMonk?.376f:.346f;
        int cloth=IsEcho?0x99a6a6:IsMonk?0x41383c:0x1d192a;
        int facing=IsEcho?0x36313b:IsJudge?0x891d2c:0x9c4328;
        float w=IsEcho?.163f:.225f;
        Line(new P(0,1.31f,0),new P(0,1.61f,.018f),.115f,.089f,AshSkin,Finish.Eye,22);
        Surface(78,32,Finish.Cloth,cloth,(u,t)=>{
            float a=Tau*u,hem=t*t*t;
            float r=w+(broad-w)*Bell((t-.099f)*9)+(.308f+.041f*Sin(9*a+3*t))*t*t;
            r+=(.012f+.026f*t)*Sin(18*a+1.8f*t)+.009f*Sin(26*a-4*t);
            return new P(r*Sin(a),1.469f-1.361f*t+hem*(.082f*Sin(14*a)+.062f*Sin(7*a)),r*.699f*Cos(a)-.148f*hem);
        });
        Ellipse(Y*1.404f,broad,.103f,.178f,cloth,Finish.Cloth,26);
        for(int side=-1;side<=1;side+=2)
        {
            int s=side;
            P Collar(float u,float t)=>new P(s*((.116f-.187f*t)+.089f*(u-.5f)),1.516f-.421f*t,
                .076f+.17f*Sin(t*PI*.76f)+.012f*s-.024f*u*u);
            Surface(9,23,Finish.Straw,IsEcho?0xc6c4b5:0xb3a68b,Collar);
            Sweep(t=>Collar(.91f,t),(a,t)=>.006f,6,18,Finish.Thread,facing);
            for(int j=0;j<10;j++)
            {
                float a=s*(.29f+.292f*j),len=Range(.833f,1.185f);
                Surface(5,18,Finish.Cloth,j%4==0?facing:cloth,(u,t)=>{
                    float angle=a+.32f*(u-.5f)*(1-t*t*t)+.25f*Sin(5*t+a)*t;
                    return Y*(1.167f-len*t)+Ring(angle)*(w+.042f+.32f*t*t+.036f*Sin(7*t+j)+.021f*Sin(u*PI))-Z*(.371f*t*t);
                });
            }
            nod=3;
            SpiritSleeve(s,broad,cloth);
            nod=0;
        }
        if(IsMonk)
        {
            Surface(15,31,Finish.Straw,0x9b3d22,(u,t)=>new P(-.264f+.496f*t+(u-.5f)*.213f,
                1.5f-.722f*t-.084f*(1-SmoothStep(0,1,t*6))*Pow(1-u,2),.081f+.184f*SmoothStep(0,1,Min(1,t*7))+.035f*Sin(PI*t)+.009f*Cos(10*u+3*t)-.036f*Pow(2*u-1,2)));
            for(int j=0;j<2;j++)
            {
                P Rosary(float a)=>new P((.285f+j*.056f)*Sin(a),1.48f-(.36f+j*.183f)*Cos(a),.394f*Cos(a)+.047f);
                Sweep(t=>Rosary((t-.5f)*3.03f),(a,t)=>.007f,5,29,Finish.Thread,0x7d5140);
                for(int k=-10;k<=10;k++)
                {
                    P p=Rosary(k*.143f);
                    Ellipse(p,.033f,.033f,.033f,k%5==0?Gilt:0x312528,Finish.Brass,10);
                }
            }
            P seal=new P(0,.86f,.433f);
            Line(seal+Y*.074f,seal,.008f,.009f,Gilt);
            Ellipse(seal,.047f,.062f,.035f,Gilt,Finish.Brass,12);
            Ellipse(seal+Z*.026f,.029f,.038f,.017f,0x55b8be,Finish.Ember,10);
        }
        else
        {
            Surface(56,7,Finish.Cloth,IsEcho?0x791928:0x55212a,(u,t)=>new P((w+.102f)*Sin(u*Tau),1.048f+.12f*t,.296f*Cos(u*Tau)));
            if(IsJudge)Verdict();
            else
            {
                Ellipse(new P(-.078f,1.117f,.303f),.047f,.039f,.023f,0x642231,Finish.Cloth);
                for(int j=-1;j<=1;j+=2)
                    Surface(6,19,Finish.Cloth,0x711928,(u,t)=>new P(-.08f+j*(.019f+t*.26f)+.045f*Sin(t*7)+.055f*u,
                        1.129f-t*(.78f+j*.094f),.329f+.113f*t+.042f*Sin(9*t+j)+.022f*Cos(6*u)));
            }
        }
    }
    void Verdict()
    {
        // The register hangs on two cords. The two bronze chains mark the line attack.
        for(int s=-1;s<=1;s+=2)
        {
            Line(new P(s*.143f,1.499f,.166f),new P(s*.117f,1.235f,.317f),.009f,.007f,Gilt,Finish.Brass);
            for(int j=0;j<4;j++)
            {
                int k=j;
                Surface(14,5,Finish.Straw,k%2==0?0x3a2930:0x68202b,(u,t)=>{
                    float a=PI*(u-.5f);
                    return new P(s*(.191f+.055f*k+.086f*t),1.516f-.043f*k-.067f*t-.104f*Sin(a)*Sin(a),.212f*Sin(a));
                });
            }
        }
        Surface(12,12,Finish.Timber,0xbc884d,(u,t)=>new P((u-.5f)*.392f,.967f+.292f*t,.327f-.044f*Abs(u-.5f)));
        for(int side=-1;side<=1;side+=2)
        {
            float x=side*.199f;
            Line(new P(x,.929f,.312f),new P(x,1.288f,.312f),.018f,.018f,0x6b3524,Finish.Brass);
            for(int j=0;j<2;j++)Ellipse(new P(x,.941f+.337f*j,.312f),.023f,.024f,.023f,Gilt,Finish.Brass,8);
        }
    }
    void SpiritSleeve(int s,float broad,int cloth)
    {
        P origin=new P(s*broad*.66f,1.378f,0);
        P elbow=new P(s*(broad+.158f),1.072f,.097f);
        P wrist=IsEcho?new P(s*.55f,1.126f+s*.109f,.523f):
            IsJudge?new P(s*.538f,1.068f,.393f):new P(s*.52f,s>0?1.146f:1.182f,.335f);
        P axis=(wrist-elbow).normalized;
        Sweep(t=>P.Lerp(origin,elbow,t),(a,t)=>.117f+.026f*t+.014f*Sin(9*a+2*t),28,11,Finish.Cloth,cloth);
        P Sleeve(float u,float t)
        {
            float a=Tau*u,r=.144f+.051f*t+.017f*Sin(8*a+4*t);
            P center=P.Lerp(elbow,wrist-axis*.042f,t);
            return center+new P(r*Sin(a),r*Cos(a)-.336f*Pow(Max(0,-Cos(a)),2)-.042f, .025f*Sin(a*4)+.015f*t);
        }
        Surface(40,18,Finish.Cloth,cloth,(u,t)=>Sleeve(u,t*.839f));
        Surface(40,6,Finish.Straw,IsEcho?0x656670:IsJudge?0x732032:0x9d4c29,(u,t)=>Sleeve(u,.839f+.161f*t));
        Surface(40,5,Finish.Cloth,0x141320,(u,t)=>P.Lerp(Sleeve(u,1),wrist-axis*.127f,t));
        if(IsMonk && s>0)
        {
            Line(wrist-axis*.154f,wrist,.065f,.047f,AshSkin,Finish.Eye,14);
            Ellipse(wrist-Z*.039f,.073f,.084f,.074f,AshSkin,Finish.Eye,16);
            for(int k=-2;k<2;k++)
            {
                P p=wrist+Y*(.034f*(k+.5f));
                Sweep(t=>p+new P(.051f*Cos(t*3.55f),.012f*t,.065f*Sin(t*3.55f)),(a,t)=>.019f-.004f*t,9,10,Finish.Eye,AshSkin);
                Ellipse(p+new P(-.047f,.011f,-.024f),.016f,.015f,.016f,AshSkin,Finish.Eye,8);
            }
            Line(wrist+Y*.064f-X*.042f,wrist+Z*.056f+Y*.006f,.023f,.017f,AshSkin,Finish.Eye,9);
            return;
        }
        P along=new P(.062f*s,IsMonk?.94f:IsJudge?-.26f:.016f,IsMonk?.23f:.927f).normalized;
        P outwards=new P(s,0,0),up=P.Cross(along,outwards)*s;
        P Palm(float x,float y,float z)=>wrist+outwards*x+up*y+along*z;
        Sweep(t=>Arc(wrist-axis*.169f,wrist-axis*.059f,wrist+along*.003f,wrist+along*.065f,t),
            (a,t)=>(.059f-.022f*Sin(PI*t*.79f))*(1-.85f*SmoothStep(0,1,(t-.63f)*2.71f)),16,16,Finish.Eye,AshSkin,.79f);
        Surface(16,15,Finish.Eye,AshSkin,(u,t)=>{
            float a=u*Tau;
            return Palm(Cos(a)*(.04f+.019f*Sin(t*2.7f)),Sin(a)*(.034f-.014f*t),.13f*t-.009f);
        });
        for(int j=0;j<5;j++)
        {
            bool thumb=j==4;
            float x=(j-1.5f)*.028f,len=(IsEcho?.151f:.121f)*(1-.12f*Abs(j-1));
            P a=thumb?Palm(-.034f,-.008f,.048f):Palm(x,0,.105f);
            P b=thumb?Palm(-.092f,-.026f,.089f):Palm(1.24f*x,.016f,.114f+len*.55f);
            P c=thumb?Palm(-.1f,-.023f,.124f):Palm(1.32f*x,.011f,.123f+len);
            P d=thumb?Palm(-.08f,-.038f,.163f):Palm(1.31f*x,IsEcho?-.076f:-.024f,.113f+len);
            float r=thumb?.021f:.0155f;
            Sweep(t=>Arc(a,b,c,d,t),(h,t)=>r*(1.11f-.52f*t+.095f*Sin(PI*t*4)),8,12,Finish.Eye,AshSkin);
            Ellipse(a,r,r,r*1.23f,AshSkin,Finish.Eye,8);
            if(IsEcho)Line(d,d-up*.042f-along*.019f,.009f,.0007f,0x261e27,Finish.Thread);
            else
            {
                Ellipse(d,.009f,.009f,.01f,AshSkin,Finish.Eye,7);
                if(!thumb)Ellipse(Palm(x,.004f,.103f),.016f,.017f,.027f,AshSkin,Finish.Eye,8);
            }
        }
        if(IsJudge)
        {
            for(int k=0;k<10;k++)
            {
                P mid=wrist+new P(s*.048f*Sin(k*.42f),.045f-k*.084f,.175f);
                P side=k%2==0?X:new P(.29f,0,.957f);
                Sweep(t=>mid+side*(.032f*Sin(Tau*t))+Y*(.054f*Cos(Tau*t)),(a,t)=>.009f,6,14,Finish.Brass,0xc5945a);
            }
        }
    }
}
