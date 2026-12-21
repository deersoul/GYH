using System;
using System.Runtime.CompilerServices;

namespace GYH
{
    // Triangle soup with per-face shading. Reuse the buffer for the animated model.
    public partial class Shapes
    {
        public V[] Points=new V[4096];
        public V[] Surface=new V[4096];
        protected enum Fabric { Plain, Deck, Skirt, Paper, Straw, Shore, Water, Light, Silk, Spirit, Effect, Leaf, Wood, Skin, Hair, Ribbon, Metal, Flame, Pot, Wave, Portrait, Ivory, Locks, Jade, Crimson, Neck, Nail, Filament, Ear, Meadow, Granite, Pine, Boundary, ChildSilk, Giwa, EndTile, Dancheong, Bamboo, BambooLeaf }
        protected Fabric material;
        public int[] Colors=new int[4096];
        public int Count;
        protected static readonly V Up=new V(0,1,0), Right=new V(1,0,0), North=new V(0,0,1);
        protected const float Pi=(float)Math.PI;
        [MethodImpl((MethodImplOptions)256)] protected static float Sin(float a) { return (float)Math.Sin(a); }
        [MethodImpl((MethodImplOptions)256)] protected static float Cos(float a) { return (float)Math.Cos(a); }
        [MethodImpl((MethodImplOptions)256)] protected static int Rgb(float r,float g,float b)
        {
            return (Math.Min(255,(int)r)<<16)|(Math.Min(255,(int)g)<<8)|Math.Min(255,(int)b);
        }
        [MethodImpl((MethodImplOptions)256)] protected static int Tint(int col,float f)
        {
            return Rgb((col>>16)*f,((col>>8)&255)*f,(col&255)*f);
        }
        protected static int Mix(int a,int b,float f)
        {
            return Rgb((a>>16)*(1-f)+(b>>16)*f,((a>>8)&255)*(1-f)+((b>>8)&255)*f,(a&255)*(1-f)+(b&255)*f);
        }
        protected void Tri(V a,V b,V c,int color)
        {
            if(Count+3>Points.Length)
            {
                Array.Resize(ref Points,Points.Length*2);
                Array.Resize(ref Surface,Points.Length);
                Array.Resize(ref Colors,Points.Length);
            }
            Points[Count]=a; Points[Count+1]=b; Points[Count+2]=c;
            Surface[Count]=Surface[Count+1]=Surface[Count+2]=new V(0,0,(float)material);
            Colors[Count]=Colors[Count+1]=Colors[Count+2]=color;
            Count+=3;
        }
        protected void Quad(V a,V b,V c,V d,int color)
        {
            Tri(a,b,c,color); Tri(a,c,d,color);
        }
        protected void Patch(V a,V b,V c,V d,int color,Fabric kind,float u0=0,float v0=0,float u1=1,float v1=1)
        {
            int i=Count;
            if(i+6>Points.Length)
            {
                Array.Resize(ref Points,Points.Length*2);
                Array.Resize(ref Surface,Points.Length);
                Array.Resize(ref Colors,Points.Length);
            }
            Count=i+6;
            Points[i]=Points[i+3]=a; Points[i+1]=b; Points[i+2]=Points[i+4]=c; Points[i+5]=d;
            Colors[i]=Colors[i+1]=Colors[i+2]=Colors[i+3]=Colors[i+4]=Colors[i+5]=color;
            float k=(float)kind;
            Surface[i]=Surface[i+3]=new V(u0,v0,k);
            Surface[i+1]=new V(u1,v0,k);
            Surface[i+2]=Surface[i+4]=new V(u1,v1,k);
            Surface[i+5]=new V(u0,v1,k);
        }
        protected void Box(V center,float width,float height,float depth,int color,float yaw=0)
        {
            V x=(Right*(width*.5f)).Turn(yaw), z=(North*(depth*.5f)).Turn(yaw);
            V y=Up*height, a=center-y*.5f-x-z,b=a+x*2,c=b+z*2,d=a+z*2;
            Quad(a,b,b+y,a+y,Tint(color,.88f)); Quad(c,d,d+y,c+y,Tint(color,.69f));
            Quad(b,c,c+y,b+y,Tint(color,.76f)); Quad(d,a,a+y,d+y,Tint(color,.57f));
            Quad(a+y,b+y,c+y,d+y,color); Quad(d,c,b,a,Tint(color,.51f));
        }
        protected static V Ring(float angle) { return new V(Sin(angle),0,Cos(angle)); }
        // Reuse the same unit circle for stitched hems, lanterns and beads.
        static readonly V[][] circles=new V[129][];
        static V[] CircleSamples(int sides)
        {
            var data=sides<circles.Length?circles[sides]:null;
            if(data!=null)return data;
            data=new V[sides+1];
            for(int i=0;i<=sides;i++)data[i]=Ring(2*Pi*i/sides);
            if(sides<circles.Length)circles[sides]=data;
            return data;
        }
        protected void Tube(V a,V b,float bottom,float top,int color,int sides=8)
        {
            V axis=(b-a).Unit;
            V u=V.Cross(axis,Math.Abs(axis.y)>.95f ? North : Up).Unit;
            V v=V.Cross(u,axis);
            V last=u;
            V[] circle=CircleSamples(sides);
            for(int i=1;i<=sides;i++)
            {
                V n=u*circle[i].z+v*circle[i].x;
                float light=.82f+.16f*n.y+.16f*n.x+.08f*n.z;
                V p=a+last*bottom,q=a+n*bottom,r=b+n*top,s=b+last*top;
                Quad(p,q,r,s,Tint(color,light));
                if(top>0) Tri(b,s,r,color);
                if(bottom>0) Tri(a,q,p,Tint(color,.72f));
                last=n;
            }
        }
        protected void Oval(V center,float w,float h,float d,int color,int sides=9,int bands=5)
        {
            V[] circle=CircleSamples(sides);
            for(int i=0;i<bands;i++)
            {
                float lo=Pi*(i/(float)bands-.5f),hi=lo+Pi/bands;
                V a=center+Up*(Sin(lo)*h),b=center+Up*(Sin(hi)*h);
                float lower=Cos(lo),upper=Cos(hi),light=.83f+Sin(hi)*.16f;
                V prev=North*d;
                for(int k=1;k<=sides;k++)
                {
                    V n=new V(w*circle[k].x,0,d*circle[k].z);
                    float f=light+upper*(.15f*circle[k].x+.07f*circle[k].z);
                    Quad(a+prev*lower,a+n*lower,b+n*upper,b+prev*upper,Tint(color,f));
                    prev=n;
                }
            }
        }
        protected void Lamp(V pos,float size)
        {
            Fabric old=material;
            V pole=Up*size;
            material=Fabric.Light;
            Tube(pos-pole*.55f,pos+pole*.55f,size*.39f,size*.39f,0xffd063,12);
            Tube(pos-pole*.36f,pos+pole*.36f,size*.405f,size*.405f,0xfff2ad,12);
            material=Fabric.Metal;
            for(int k=-1;k<=1;k+=2)
            {
                V end=pos+pole*(k*.55f);
                Tube(end-pole*.062f,end+pole*.062f,size*.46f,size*.46f,0x452933,12);
                Tube(end-pole*.018f,end+pole*.018f,size*.475f,size*.475f,0xe39b42,12);
                V lip=pos+pole*(k*.32f);
                Tube(lip-pole*.018f,lip+pole*.018f,size*.42f,size*.42f,0x99441e,12);
            }
            for(int k=0;k<8;k++)
            {
                V rib=pos+Ring(k*Pi/4)*(size*.405f);
                Tube(rib-pole*.51f,rib+pole*.51f,size*.024f,size*.024f,0x813915,4);
            }
            Tube(pos+pole*.61f,pos+pole*.74f,size*.43f,size*.17f,0x45313a,12);
            material=old;
        }
    }
}

