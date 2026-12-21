using System;

namespace GYH
{
    public sealed partial class Ferry
    {
        // Tapered culms and folded sprays. Segment UVs are continuous, so the joint rings
        // and the wind are shared across the edges of every section.
        void Bamboo(V foot,float height,int seed,bool near)
        {
            int sides=near?7:5, steps=near?5:3, branches=near?6:4;
            float a=seed*2.39996f, thickness=.057f+.024f*Cos(1.72f*a);
            int jade=Mix(0x284638,0x708058,.46f+.43f*Cos(a*3.4f));
            V bend=Ring(a)*(.054f*height)+Ring(a*.38f)*(.073f*height);
            V stem=foot;
            float r=thickness;
            float joints=height/(.407f+.066f*Sin(a));
            for(int j=1;j<=steps;j++)
            {
                float t=(float)j/steps;
                V next=foot+Up*(height*t)+bend*(t*(.53f+.47f*t));
                float radius=thickness*(1-.72f*t);
                for(int i=0;i<sides;i++)
                {
                    V x=Ring(i*2*Pi/sides),y=Ring((i+1)*2*Pi/sides);
                    Patch(stem+x*r,stem+y*r,next+y*radius,next+x*radius,jade,Fabric.Bamboo,
                        (float)i/sides,joints*(j-1)/steps,(float)(i+1)/sides,joints*t);
                }
                stem=next;r=radius;
            }
            for(int j=0;j<branches;j++)
            {
                float spin=a+2.35f*j;
                float low=near?.23f+.12f*Cos(a*4):.38f;
                float t=(float)Math.Round(joints*(low+(.96f-low)*j/(branches-1)))/joints;
                V basePos=foot+Up*(height*t)+bend*(t*(.53f+.47f*t));
                V side=Ring(spin);
                V mid=basePos+side*(.32f+.116f*Cos(spin))+Up*(.32f+.148f*Sin(a+j));
                V tip=mid+side*(.51f+.15f*Cos(3*spin))+Up*(.093f+.19f*Sin(spin));
                V spread=Ring(spin+Pi*.5f);
                V cross=V.Cross(side+Up,spread)*.012f;
                Patch(basePos-cross,basePos+cross,mid+cross*.52f,mid-cross*.52f,jade,Fabric.BambooLeaf,0,-1,0,-1);
                for(int k=-1;k<=1;k++)
                {
                    V end=tip+spread*(.249f*k)-side*(.121f*k*k)+Up*(k*.105f);
                    Patch(mid-cross*.56f,mid+cross*.56f,end+cross*.17f,end-cross*.17f,jade,Fabric.BambooLeaf,0,-1,0,-1);
                    int leaves=near?7:4;
                    for(int l=0;l<leaves;l++)
                    {
                        float phase=spin*5+k*17+l*1.7f;
                        float u=.21f+.78f*l/(leaves-1);
                        float fan=(l%2==0?-1:1)*(.66f+.42f*Sin(phase))+.56f*k;
                        V dir=Ring(spin+fan),rot=Ring(spin+fan+Pi*.5f);
                        V start=mid+(end-mid)*u;
                        float len=.318f+.126f*Cos(phase);
                        V point=start+dir*len-Up*(.15f+.216f*Sin(phase*.89f));
                        V fold=(start+point)*.5f+Up*(.058f+.044f*Cos(phase));
                        V edge=(rot+Up*(.54f+.69f*Sin(phase)))*(.024f+.008f*Cos(phase));
                        int hue=Mix(0x305447,0x89a05a,.44f+.38f*Cos(phase*.45f));
                        Patch(start,fold+edge,point,fold-edge,hue,Fabric.BambooLeaf);
                    }
                }
            }
        }
    }
}
