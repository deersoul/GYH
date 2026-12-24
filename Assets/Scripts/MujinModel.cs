using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using P=UnityEngine.Vector3;

// Built once on entering the temple. All surfaces share one indexed mesh and draw call.
internal sealed partial class RiverFigure
{
    enum Finish { Cloth, Skin, Hair, Straw, Brass, Timber, Eye, Thread, Ember }
    const int Ink=0x17191e, Silver=0xbeb5a1, Gold=0xbd8745, Skin=0xa76b4a, Teal=0x1b5256;
    const float Tau=2*PI;
    static readonly P X=P.right,Y=P.up,Z=P.forward;
    readonly List<P> points=new List<P>(18000);
    readonly List<int> indices=new List<int>(90000);
    readonly List<Vector4> uv=new List<Vector4>(18000);
    readonly List<Color32> tint=new List<Color32>(18000);
    readonly System.Random dice=new System.Random(615);
    float Range(float a,float b)=>Lerp(a,b,(float)dice.NextDouble());
    float nod;
    static P Ring(float a)=>new P(Sin(a),0,Cos(a));
    static Color32 Hue(int c)=>new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
    static float Bell(float v)=>Exp(-v*v);
    static P Arc(P a,P b,P c,P d,float t)
    {
        float s=1-t;
        return a*(s*s*s)+b*(3*t*s*s)+c*(3*t*t*s)+d*(t*t*t);
    }
    public Mesh BuildMujin()
    {
        Robe();Pole();Arms();Cape();BoatmanVow();
        nod=1;
        Face();Whiskers();Hat();
        return FinishMesh("황천의 뱃사공 무진");
    }
    Mesh FinishMesh(string title)
    {
        var mesh=new Mesh{name=title};
        mesh.SetVertices(points);
        mesh.SetUVs(0,uv);
        mesh.SetColors(tint);
        mesh.SetTriangles(indices,0);
        mesh.RecalculateNormals();
        mesh.UploadMeshData(true);
        return mesh;
    }
    void Surface(int cols,int rows,Finish kind,int color,Func<float,float,P> pos)
    {
        int start=points.Count;
        var c=Hue(color);
        for(int j=0;j<=rows;j++)
        for(int i=0;i<=cols;i++)
        {
            float u=(float)i/cols,v=(float)j/rows;
            points.Add(pos(u,v));
            tint.Add(c);
            uv.Add(new Vector4(u,v,(float)kind,nod));
            if(i==0 || j==0)continue;
            int a=start+(j-1)*(cols+1)+i-1,b=a+cols+1;
            indices.Add(a);indices.Add(a+1);indices.Add(b);
            indices.Add(a+1);indices.Add(b+1);indices.Add(b);
        }
    }
    void Ellipse(P c,float x,float y,float z,int color,Finish kind,int n=12)
    {
        Surface(n,n/2,kind,color,(u,v)=>{
            float a=Tau*(u-.5f),b=(v-.5f)*3.138f;
            return c+new P(x*Sin(a)*Cos(b),y*Sin(b),z*Cos(a)*Cos(b));
        });
    }
    // Parallel-transport a section down a bent sleeve, braid, finger or brush of hair.
    void Sweep(Func<float,P> path,Func<float,float,float> radius,int n,int rows,Finish kind,int color,float flat=1)
    {
        P side=P.zero,up=P.zero,center=P.zero;
        Surface(n,rows,kind,color,(u,t)=>{
            if(u==0)
            {
                center=path(t);
                P axis=(path(Min(t+.005f,1))-path(Max(t-.005f,0))).normalized;
                if(t==0)side=Abs(axis.x)<.92f?X:Z;
                up=P.Cross(axis,side).normalized;
                side=P.Cross(up,axis);
            }
            float a=Tau*u;
            return center+(side*Cos(a)+up*(Sin(a)*flat))*radius(a,t);
        });
    }
    void Line(P a,P b,float r,float end,int c,Finish kind=Finish.Thread,int sides=7)
    {
        Sweep(t=>P.Lerp(a,b,t),(u,t)=>Lerp(r,end,t),sides,1,kind,c);
    }
    void Lock(P a,P b,P c,P d,float width,int color,float flat=.48f,int rows=7)
    {
        Sweep(t=>Arc(a,b,c,d,t),(u,t)=>width*(1-t*t*.998f),5,rows,Finish.Hair,color,flat);
    }

    // A continuous face profile, with recessed temples and sockets, cheek planes,
    // a bridge tapering into the tip and alae, and a soft fold beside the mouth.
    static float Relief(float x,float y)
    {
        float d=Abs(x);
        float nose=.016f*Bell(x/.014f)*Bell((y-1.511f)/.045f)
            +.032f*Bell(x/.017f)*Bell((y-1.481f)/.014f)
            +.012f*Bell((d-.015f)/.007f)*Bell((y-1.475f)/.008f);
        return nose+.012f*Bell((d-.037f)/.03f)*Bell((y-1.543f)/.012f)
            -.009f*Bell((d-.036f)/.021f)*Bell((y-1.523f)/.012f)
            +.008f*Bell((d-.05f)/.02f)*Bell((y-1.493f)/.016f)
            -.009f*Bell((d-.056f)/.018f)*Bell((y-1.457f)/.024f)
            +.007f*Bell(d/.037f)*Bell((y-1.448f)/.015f)
            -.003f*Bell((d-.023f-(1.47f-y)*.48f)/.004f)*Bell((y-1.451f)/.024f);
    }
    static float Width(float y)=>.092f*Sqrt(Max(.001f,1-Pow((y-1.531f)/.136f,2)))*(1-.097f*Bell((y-1.455f)/.032f));
    static P OnFace(float x,float y,float bias=0)
    {
        float z=Sqrt(Clamp01(1-x*x/Pow(Width(y),2)));
        return new P(x,y,.05f+.036f*Bell((y-1.412f)/.054f)
            +(.108f*Sqrt(Max(.001f,1-Pow((y-1.531f)/.136f,2)))+Relief(x,y))*z+bias);
    }
    void Face(bool lost=false)
    {
        Surface(lost?48:80,lost?34:54,Finish.Skin,Skin,(u,t)=>{
            float y=Lerp(1.3951f,1.6669f,t),a=(u-.5f)*Tau;
            float x=Width(y)*Sin(a);
            return Cos(a)>=0?OnFace(x,y):new P(x,y,.05f+.036f*Bell((y-1.412f)/.054f)+Width(y)*Cos(a)*1.33f);
        });
        if(lost)
        {
            Ellipse(new P(0,1.53f,-.014f),.102f,.144f,.114f,Ink,Finish.Hair,18);
            for(int s=-1;s<=1;s+=2)
            {
                P lid=OnFace(s*.034f,1.521f,.003f);
                Ellipse(lid,.021f,.008f,.009f,0x101518,Finish.Eye);
                Ellipse(lid+Z*.009f,.004f,.006f,.003f,0x9af6eb,Finish.Ember,8);
                Lock(lid,lid-Y*.027f+Z*.017f,lid-Y*.053f+Z*.013f,lid-Y*.062f,.0022f,Ink);
                Ellipse(OnFace(s*.012f,1.473f,.002f),.005f,.003f,.003f,Ink,Finish.Eye,8);
            }
            Ellipse(OnFace(0,1.443f),.022f,.011f,.006f,Ink,Finish.Eye);
            return;
        }
        // A dark hemp headband holds the hair up beneath the hat.
        Surface(44,8,Finish.Cloth,0x31292a,(u,t)=>{
            float a=u*Tau,y=1.562f+.064f*t+.004f*Sin(3*a+4*t);
            return new P(.099f*Sin(a),y,.045f+.124f*Cos(a));
        });
        for(int j=0;j<2;j++)
            Sweep(t=>new P(.1f*Sin(Tau*t),1.565f+j*.007f+.004f*Sin(3*Tau*t),.045f+.125f*Cos(Tau*t)),
                (a,t)=>.002f,5,44,Finish.Thread,0x705c49);
        Ellipse(new P(0,1.529f,-.011f),.096f,.136f,.102f,0x423a35,Finish.Hair,20);
        for(int s=-1;s<=1;s+=2)
        {
            int sign=s;
            for(int j=0;j<12;j++)
            {
                float q=j/11f;
                Lock(new P(s*.025f,1.59f,.136f),new P(s*.09f,1.6f,.16f-q*.03f),
                    new P(s*.098f,1.56f,.03f+q*.07f),new P(s*.086f,1.455f+q*.057f,.015f+.07f*q),
                    .009f,j%3==0?0x887b70:0x453d39,.8f);
            }
            for(int j=0;j<4;j++)
            {
                float y=1.47f+j*.0034f;
                Sweep(t=>OnFace(sign*(.018f+.02f*t),y-.035f*t,.001f),
                    (a,t)=>.0009f*Sin(3.13f*t),4,8,Finish.Skin,j==0?0x7c4328:0x985438);
            }
            Ellipse(new P(.09f*s,1.493f,.036f),.016f,.036f,.017f,0xb87451,Finish.Skin);
            Ellipse(new P(.099f*s,1.494f,.047f),.007f,.021f,.008f,0x82412e,Finish.Skin);
            P eye=OnFace(s*.034f,1.521f,.001f);
            // Shallow, hooded eyes with a narrow amber catchlight.
            Surface(16,4,Finish.Eye,0xc2a17d,(u,v)=>{
                float x=sign*(.015f+.038f*u),y=1.519f+.002f*u+.0042f*(v*2-1)*Sin(PI*u);
                return OnFace(x,y,.0015f+.002f*Sin(PI*u));
            });
            Ellipse(eye+Z*.0031f-Y*.0008f,.006f,.0047f,.002f,0x291b13,Finish.Eye);
            Ellipse(eye+Z*.0053f+X*.0014f,.0012f,.0011f,.0006f,0xffda95,Finish.Ember,8);
            for(int k=0;k<4;k++)
            {
                int row=k;
                Sweep(t=>OnFace(sign*(.014f+t*.043f),1.519f+t*.001f+
                    (row==0?.005f:row==1?-.005f:row==2?-.011f:.011f)*Sin(PI*t)-.001f*row,.002f),
                    (a,t)=>(row==0?.0022f:.00105f)*Sin(3.13f*t),5,11,Finish.Skin,row==0?0x402319:0x875036);
            }
            for(int k=0;k<5;k++)
            {
                float dy=k*.0021f;
                Lock(OnFace(s*.009f,1.533f+dy,.004f),OnFace(s*.026f,1.537f+dy,.01f),
                    OnFace(s*.048f,1.542f+dy,.009f),OnFace(s*.073f,1.535f+dy,.003f),
                    .005f,k%2==0?0xb6afa0:0x807769,1);
            }
            for(int k=0;k<3;k++)
            {
                float y=1.52f-.003f*k;
                Sweep(t=>OnFace(sign*(.05f+.019f*t),y-.003f*t*(k+1),.0008f),
                    (a,t)=>.00073f*Sin(3.13f*t),4,6,Finish.Skin,0x78452f);
            }
            Ellipse(OnFace(.011f*s,1.474f,.001f),.005f,.0026f,.003f,0x542b20,Finish.Skin);
        }
        Sweep(t=>OnFace((t-.5f)*.061f,1.444f+.003f*Cos(t*Tau),.003f),
            (a,t)=>.0027f*Sin(3.13f*t),6,16,Finish.Skin,0x53251b);
    }

    void Whiskers()
    {
        int[] tones={0x675d51,0xa59c91,0xc6bfb2,0x998c80,0x534c46,0xaba69b};
        for(int s=-1;s<=1;s+=2)
        {
            for(int j=0;j<19;j++)
            {
                float u=j/18f,x=.079f+Range(-.01f,.01f);
                Lock(new P(x*s,1.543f,.077f-u*.138f),new P(.106f*s,1.444f,.044f-u*.13f),
                    new P(.081f*s,1.384f,.101f-u*.265f),new P(s*Range(.06f,.129f),Range(1.278f,1.387f),.14f-u*.29f),
                    Range(.005f,.015f),tones[j%5],.62f);
            }
            for(int j=0;j<42;j++)
            {
                float u=(j+.12f)/42f;
                float x=.001f+.077f*u,root=1.429f+.066f*u*u+Range(-.004f,.005f);
                float end=1.201f+.115f*u+Range(-.048f,.027f);
                float drift=Range(-.019f,.019f);
                int color=tones[j%6];
                Lock(OnFace(x*s,root,.004f),new P(s*x,1.37f,.179f+Range(0,.029f)),
                    new P(s*x*.6f+drift,1.317f,.219f+drift),new P(s*x*.53f-.025f+drift,end,.247f+drift),
                    j%3==0?.0025f:Range(.005f,.012f),color,.65f,10);
            }
            for(int j=0;j<14;j++)
            {
                float f=j/14f;
                Lock(OnFace(s*(.002f+.012f*f),1.469f-f*.01f,.004f),
                    new P(s*.036f,1.452f,.205f),new P(s*(.038f+f*.026f),1.419f,.201f),
                    new P(s*(.038f+f*.033f),1.36f+f*.057f,.216f+Range(0,.012f)),.008f,tones[j%6],.7f);
            }
        }
    }
    static P Straw(float a,float t)
    {
        float r=.024f+.364f*t;
        return Ring(a)*r+new P(0,1.814f-.257f*t-.026f*Sin(t*PI)+r*(.136f*Cos(a)-.045f*Sin(a))
            +t*t*(.006f*Sin(5*a)+.002f*Cos(12*a)),.042f);
    }
    void Hat()
    {
        Surface(96,12,Finish.Straw,0x926239,(u,t)=>Straw(u*Tau,t));
        Ellipse(new P(0,1.814f,.042f),.028f,.009f,.028f,0x50351e,Finish.Timber);
        for(int j=0;j<42;j++)
        {
            float a=j*Tau/42;
            Sweep(t=>Straw(a,t),(w,t)=>.0015f+.0019f*t,5,7,Finish.Thread,0x5f4127);
            for(int k=0;k<2;k++)
            {
                float b=a+Range(.01f,.15f);
                Line(Straw(b,.985f),Straw(b,1.013f)-Y*Range(0,.028f),.0025f,.0004f,0xba8b4d,Finish.Thread,4);
            }
        }
        foreach(float r in new[]{.16f,.21f,.89f,1f})
            Sweep(t=>Straw(Tau*t,r),(a,t)=>r==1?.006f:.003f,7,80,Finish.Thread,0x533523);
        for(int s=-1;s<=1;s+=2)
        {
            var a=new P(s*.123f,1.644f,.093f);
            Sweep(t=>Arc(a,new P(s*.102f,1.449f,.112f),new P(s*.082f,1.316f,.157f),new P(0,1.294f,.169f),t),
                (w,t)=>.0034f,6,16,Finish.Thread,0x4c2b1e);
            for(int j=0;j<10;j++)
                Ellipse(new P(s*(.118f-.0015f*j),1.568f-j*.016f,.09f+j*.002f),
                    .008f,.009f,.008f,j%4==0?Gold:0x214342,Finish.Brass,8);
        }
    }

    void Robe()
    {
        Surface(64,28,Finish.Cloth,0x263948,(u,t)=>{
            float a=Tau*(u-.5f),y=.054f+1.322f*t;
            float r=.155f+.104f*Pow(1-t,2)+.071f*Bell((y-1.214f)/.195f)-.066f*SmoothStep(0,1,Clamp01((y-1.31f)/.066f));
            float fold=(.013f*Cos(a*14+.9f*Sin(y*3+a))+.007f*Sin(a*22+y*2))*(1.2f-t);
            return new P((r+fold)*Sin(a),y+.014f*Sin(11*a)*(1-t),(.138f+(r-.17f)*.43f+fold)*Cos(a));
        });
        Ellipse(new P(0,1.393f,.019f),.071f,.117f,.076f,0x82563c,Finish.Skin);
        for(int s=-1;s<=1;s+=2)
        {
            // A wide, overlapping collar follows the chest instead of floating over the robe.
            int sign=s;
            Func<float,float,P> collar=(u,t)=>{
                float x=sign*(.115f+.062f*Sin(PI*t)-.269f*t+u*.067f);
                float y=1.4f-.492f*t-.038f*u;
                float z=.067f+.112f*Sin(PI*Min(1,t*1.22f))+.046f*t+.013f*Sin(PI*t*.9f);
                return new P(x,y,z-.034f*u+.006f*sign);
            };
            Surface(8,22,Finish.Cloth,Teal,collar);
            Surface(3,22,Finish.Cloth,0xc6af89,(u,t)=>collar(u*.26f,t)+Z*.003f);
            Sweep(t=>collar(.89f,t)+Z*.003f,(a,t)=>.0032f,6,22,Finish.Brass,Gold);
            Sweep(t=>collar(1,t)+Z*.003f,(a,t)=>.006f,6,22,Finish.Cloth,Ink);
        }
        Surface(44,9,Finish.Cloth,0x49252a,(u,t)=>{
            float a=u*Tau;
            return Ring(a)*(.177f+.003f*Sin(t*19+a))+Y*(.856f+.126f*t+.016f*Sin(a));
        });
        for(int k=0;k<3;k++)
            Sweep(t=>Ring(t*Tau)*.183f+Y*(.89f+.012f*k+.021f*Sin(t*Tau+k*.55f)),(a,t)=>.006f,
                5,42,Finish.Thread,k==1?Gold:0x79542f);
        P knot=new P(-.125f,.924f,.142f);
        Ellipse(knot,.035f,.034f,.028f,Gold,Finish.Brass);
        Ellipse(knot+Z*.021f,.022f,.022f,.013f,Teal,Finish.Brass);
        for(int j=0;j<8;j++)
            Lock(knot,knot-Y*.11f,knot-Y*.2f-X*.035f,knot-Y*Range(.28f,.33f)-X*.046f+Z*(j*.006f),.005f,0x943c28);
    }
    static P Staff(float y)=>new P(.5f*(y-.796f),y,.469f-(y-.8f)*.155f);
    void Pole()
    {
        Line(Staff(-.81f),Staff(2.41f),.032f,.022f,0x754227,Finish.Timber,14);
        foreach(float h in new[]{.75f,1.04f,1.222f,1.514f,1.87f,1.94f,2.36f})
            Line(Staff(h),Staff(h+.02f),.032f,.032f,Gold,Finish.Brass,12);
        foreach(float h in new[]{.78f,1.255f})
            Sweep(t=>Staff(h+t*.218f)+Ring(t*Tau*14)*.026f,(a,t)=>.005f,5,120,Finish.Thread,0x5e3622);
        P peg=Staff(1.92f);
        Line(peg,peg-Y*.141f+X*.045f,.004f,.004f,0x8e2123);
        peg+=X*.045f-Y*.141f;
        Ellipse(peg,.026f,.026f,.026f,0x3b8178,Finish.Brass);
        for(int i=0;i<9;i++)
            Lock(peg,peg-Y*.081f,peg-Y*.132f+X*.012f,peg-Y*Range(.182f,.22f)+X*(i*.004f),.0046f,0xae3923);
    }

    void Arms()
    {
        for(int s=-1;s<=1;s+=2)
        {
            P shoulder=new P(s*.177f,1.302f,0);
            float grip=s>0?1.356f:.909f;
            P palm=Staff(grip);
            P elbow=new P(s*.319f,s>0?1.002f:.964f,.118f);
            P wrist=palm+new P(s*.038f,-s*.041f,-.092f);
            // The elbow is below the hand on the pole side. Extra width hangs beneath it.
            Func<float,P> arm=t=>Arc(shoulder,elbow*1.44f-shoulder*.44f,
                elbow*1.39f-wrist*.39f,wrist,t);
            Sweep(arm,(a,t)=>(.115f-.046f*t+.047f*Sin(t*PI))*
                (1+.041f*Sin(9*a+t*6)+.07f*Sin(t*34+Cos(a)*2)),32,27,Finish.Cloth,0x33495b);
            P dir=(wrist-arm(.94f)).normalized;
            foreach(float f in new[]{-.019f,.006f,.028f})
                Line(wrist+dir*f,wrist+dir*(f+.026f),.082f,.078f,
                    f<0?Teal:f<.02f?0xb18c51:0xede1bc,Finish.Cloth,20);
            Line(wrist,wrist+dir*.058f,.071f,.046f,0x26242b,Finish.Cloth,20);
            Sweep(t=>wrist+dir*(.053f+t*.004f),(a,t)=>.078f*(1-t),20,1,Finish.Cloth,0x231b1b);
            P axis=(Staff(1)-Staff(0)).normalized,side=P.Cross(axis,Z).normalized*s;
            P baseHand=palm+side*.036f-Z*.039f;
            Line(wrist,baseHand,.039f,.042f,Skin,Finish.Skin,16);
            Ellipse(baseHand,.046f,.051f,.043f,Skin,Finish.Skin,14);
            for(int j=0;j<4;j++)
            {
                P p=palm+axis*(.033f-.0215f*j);
                float r=j==3?.0095f:.0115f;
                Sweep(t=>Arc(p+side*.05f-Z*.022f,p+side*.056f+Z*.046f,p-side*.024f+Z*.063f,
                    p-side*.041f+Z*.003f,t),(a,t)=>r*(1+.09f*Sin(t*13)-.24f*t*t),8,10,Finish.Skin,0xd59469);
            }
            Sweep(t=>Arc(baseHand+axis*.022f,palm+axis*.074f-Z*.044f,palm+axis*.065f-side*.061f,
                palm+axis*.014f-side*.035f+Z*.036f,t),(a,t)=>.0175f-.006f*t,9,9,Finish.Skin,0xca895e);
        }
    }

    static P Mantle(float a,float t)
    {
        float r=.114f+.318f*Sin(1.55f*t);
        return new P(r*Sin(a),1.416f-.353f*t*t+.031f*Cos(a)-.024f*Sin(5*a)*t*t,
            (.137f+.171f*t)*Cos(a)-.01f);
    }
    void BoatmanVow()
    {
        // Lacquer prayer beads and a jade pendant rest on the woven rain cape.
        for(int s=-1;s<=1;s+=2)
        {
            for(int j=0;j<13;j++)
            {
                float t=j/13f;
                P pos=Arc(new P(s*.163f,1.40f,.114f),new P(s*.241f,1.31f,.225f),
                    new P(s*.113f,1.09f,.233f),new P(0,1.081f,.267f),t);
                Ellipse(pos,.018f,.018f,.017f,j%5==0?0xe2b573:j%2==0?0x72352a:0x492b23,Finish.Brass,10);
            }
        }
        P seal=new P(0,1.062f,.265f);
        Sweep(t=>seal+new P(Sin(Tau*t),Cos(Tau*t),0)*.036f,(a,t)=>.006f,6,24,Finish.Brass,Gold);
        Ellipse(seal,.025f,.032f,.011f,0x459582,Finish.Brass,12);
        for(int j=-4;j<=4;j++)
            Line(seal-Y*.038f,seal-Y*(.149f-.001f*j*j)+X*(j*.004f),.004f,.0016f,j%2==0?0xab2922:0x741722);
        for(int k=0;k<53;k++)
        {
            float a=.68f+k*(Tau-1.36f)/52;
            Sweep(t=>Mantle(a+.013f*Sin(t*5+k),.37f+t*.67f)+Ring(a)*.028f+Y*.017f,
                (w,t)=>.0036f*(1-.88f*t),4,6,Finish.Thread,k%3==0?0xa2794b:0x493a2a);
        }
    }

    void Cape()
    {
        Surface(54,12,Finish.Cloth,0x443935,(u,v)=>Mantle(.63f+u*(Tau-1.26f),v));
        for(int j=0;j<104;j++)
        {
            float a=.64f+j*(Tau-1.28f)/103;
            float len=Range(.77f,1.146f),w=Range(.049f,.091f);
            int hue=j%4==0?0x95704a:j%4==1?0x5d4633:0x785538;
            Surface(3,6,Finish.Straw,hue,(u,v)=>{
                float angle=a+(u-.5f)*w*(1-.37f*v)+.029f*v*v*Sin(a*11);
                return Mantle(angle,v*len)+Ring(angle)*(.012f+.008f*Sin(u*PI))+Y*(.014f+.003f*Cos(u*Tau));
            });
        }
        for(int j=0;j<3;j++)
            Sweep(t=>Mantle(.63f+t*(Tau-1.26f),.14f+j*.056f)+Y*.021f,
                (a,t)=>.009f,7,53,Finish.Thread,j==1?0xac8449:0x774c2e);
    }
}
