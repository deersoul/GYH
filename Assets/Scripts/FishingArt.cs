using UnityEngine;
using GYH;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using P=UnityEngine.Vector3;

// A fish faces +X. The third UV coordinate selects scales, fin rays, or plain metal/wood.
internal sealed class FishingArt
{
    readonly List<P> pos=new List<P>(), uv=new List<P>();
    readonly List<Color> col=new List<Color>();
    readonly List<int> tri=new List<int>();
    public static Color Tint(int c)=>new Color32((byte)(c>>16),(byte)(c>>8),(byte)c,255);
    void Grid(int nx,int ny,System.Func<float,float,P> point,int c,int kind=0)
    {
        int offset=pos.Count;
        for(int i=0;i<=nx;i++)for(int j=0;j<=ny;j++)
        {
            float u=i/(float)nx,v=j/(float)ny;
            pos.Add(point(u,v));uv.Add(new P(u,v,kind));col.Add(Tint(c));
            if(i==nx || j==ny)continue;
            int a=offset+i*(ny+1)+j,b=a+ny+1;
            tri.Add(a);tri.Add(b);tri.Add(a+1);
            tri.Add(b);tri.Add(b+1);tri.Add(a+1);
        }
    }
    void Oval(P center,float x,float y,float z,int c,int kind=0)
    {
        Grid(12,16,(u,v)=>{
            float a=(u-.5f)*PI,t=v*2*PI;
            return center+new P(Sin(a)*x,Cos(a)*Cos(t)*y,Cos(a)*Sin(t)*z);
        },c,kind);
    }
    void Pole(P a,P b,float radius,int c,float taper=1)
    {
        P axis=(b-a).normalized,side=P.Cross(axis,Abs(axis.z)<.95f?P.forward:P.up).normalized,up=P.Cross(axis,side);
        Grid(1,10,(u,v)=>P.Lerp(a,b,u)+(side*Cos(2*PI*v)+up*Sin(2*PI*v))*radius*Lerp(1,taper,u),c);
    }
    Mesh Finish(string title)
    {
        Mesh m=new Mesh{name=title};
        m.SetVertices(pos);m.SetUVs(0,uv);m.SetColors(col);m.SetTriangles(tri,0);m.RecalculateNormals();
        var box=m.bounds;box.Expand(.4f);m.bounds=box;
        return m;
    }
    public Mesh Fish(int index)
    {
        var f=Angling.Fish[index];float h=f.Depth*.66f;
        bool royal=f.Rank>=3, bream=index==7 || index==8;
        float Shape(float u)=>Pow(Max(0,Sin(PI*u)),.62f)*(.5f+.86f*u)+.156f*Pow(1-u,4);
        Grid(54,36,(u,v)=>{
            float r=Shape(u),a=v*PI*2;
            return new P(-.278f+.81f*u,h*r*Cos(a)+.012f*Sin(PI*u),(.065f+h*.19f)*r*Sin(a));
        },f.Tint,1);
        int accent=f.Accent;
        float fan=royal?1.33f:1;
        Grid(32,10,(u,v)=>{
            float k=u*2-1,b=Abs(k);
            return new P(-.231f-v*(.175f+.116f*b*fan),k*(.019f+v*.151f*fan),.021f*v*Sin(PI*u*3));
        },accent,2);
        for(int side=-1;side<=1;side+=2)
        {
            int s=side;
            Grid(48,6,(u,v)=>{
                float edge=(s==1?.092f:.054f)*fan*(.55f+u)*Pow(Sin(PI*u),.46f);
                if(bream && s==1)edge*=.92f+.12f*Cos(u*24*PI);
                float t=(s==1?.1f:.11f)+u*(s==1?.57f:.3f);
                return new P(-.278f+.81f*t-v*.07f,s*(h*Shape(t)*.88f+v*edge)+.01f,.006f*v);
            },accent,2);
            Grid(20,6,(u,v)=>new P(.24f-v*(.131f+.059f*Sin(PI*u)),.009f-.039f*u-v*(.021f+.094f*u),
                s*(.057f+.032f*v+h*.14f+.031f*Sin(PI*v))),accent,2);
            P eye=new P(.411f,.32f*h,s*(.056f+h*.16f));
            Oval(eye,.031f,.031f,.013f,0xffd479);
            Oval(eye+new P(.005f,0,s*.008f),.022f,.022f,.014f,0x061723);
            Oval(eye+new P(.012f,.011f,s*.021f),.008f,.008f,.004f,0xffffff,4);
            if(royal || index==6 || index==5)
            {
                P last=new P(.506f,-.008f,s*.012f);
                for(int j=1;j<=14;j++){
                    float t=j/14f;
                    P next=new P(.506f+.105f*Sin(t*3.6f),-.01f-.127f*t,s*(.015f+.16f*t));
                    Pole(last,next,.005f*(1-.7f*t),accent);last=next;
                }
            }
        }
        Oval(new P(.512f,-.008f,0),.028f,.013f,.03f,0x9c6253);
        Oval(new P(.515f,-.024f,0),.023f,.009f,.028f,0xc18c74);
        return Finish(f.Name);
    }
    public Mesh Rock()
    {
        Grid(23,32,(u,v)=>{
            float a=(u-.5f)*PI,t=v*2*PI;
            P p=new P(Sin(a)*.343f,Cos(a)*Cos(t)*.232f,Cos(a)*Sin(t)*.258f);
            return p*(1+.061f*Sin(p.x*23+p.y*14)+.042f*Cos(p.z*35+p.x*13));
        },0x777779,3);
        Pole(new P(-.35f,.118f,-.042f),new P(.32f,-.14f,-.007f),.025f,0x3c551e);
        for(int j=0;j<8;j++)Oval(new P(-.15f+.037f*j,.192f+.011f*Sin(j*3),.025f*Cos(j*4)),.072f,.046f,.119f,0x657d37,3);
        return Finish("이끼 낀 돌멩이");
    }
    public Mesh Float()
    {
        Pole(P.down*.16f,P.up*.323f,.009f,0x352926);
        Oval(P.up*.032f,.049f,.099f,.049f,0xea4925);
        Oval(P.up*.051f,.051f,.036f,.051f,0xffe6a0);
        for(int i=0;i<4;i++)Pole(P.up*(.152f+i*.044f),P.up*(.186f+i*.044f),.014f,i%2==0?0xff4d18:0xffda67);
        Oval(P.up*.334f,.018f,.027f,.018f,0xff9860,4);
        return Finish("오동나무 찌");
    }
    public Mesh Rod()
    {
        for(int i=0;i<8;i++)
        {
            float u=i/8f,r=.034f-.024f*u;
            Pole(P.forward*u,P.forward*(u+.125f),r,i%2==0?0xaa5a24:0xbe7432,1-.003f/r);
            Pole(P.forward*u,P.forward*(u+.012f),r+.004f,0x41232a);
            Pole(P.forward*u,P.forward*(u+.003f),r+.005f,0xffcb61);
        }
        Oval(P.forward,.015f,.015f,.008f,0xffbc52);
        return Finish("대나무 낚싯대");
    }
    public Mesh Basket()
    {
        for(int i=0;i<24;i++)
        {
            float a=i*PI/12;
            P v=new P(Cos(a),0,Sin(a));
            Pole(v*.225f,v*.265f+P.up*.392f,.033f,i%2==0?0x88451e:0xae6835);
        }
        foreach(float h in new[]{.04f,.314f,.39f})
            Grid(36,8,(u,v)=>new P(Cos(u*2*PI),0,Sin(u*2*PI))*(.227f+h*.106f+.016f*Cos(v*2*PI))+P.up*(h+.017f*Sin(v*2*PI)),0xd69e54);
        Oval(P.up*.308f,.24f,.01f,.24f,0x254744);
        Pole(new P(0,0,.45f),new P(0,.98f,.45f),.029f,0x9a6c39);
        Pole(new P(0,.93f,.45f),new P(0,.93f,.7f),.023f,0xe1a15a);
        Pole(new P(0,.65f,.66f),new P(0,.93f,.66f),.034f,0x3a2821);
        Oval(new P(0,.732f,.66f),.105f,.133f,.105f,0x45eaca,4);
        return Finish("낚시터 어망");
    }
}
