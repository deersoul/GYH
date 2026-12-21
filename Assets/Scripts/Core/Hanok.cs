using System;

namespace GYH
{
    public partial class Shapes
    {
        // One continuous bed under the half-round caps. t goes from gutter to ridge.
        struct Roof
        {
            public V origin,across,front;
            public float width,depth,rise,curl;
            public int bays;
            public V At(int i,float t,int side)
            {
                float u=i*2f/bays-1, end=u*u*u*u;
                float h=rise*t*(.23f+.77f*t)+curl*end*(1-.79f*t);
                return origin+across*(width*u*(1-.116f*t))+Up*h+
                    front*(side*depth*(1-t)*(1+.054f*end));
            }
        }

        protected void GiwaRoof(V origin,float width,float depth,float rise,float lift,int bays,
            bool painted=true,bool damaged=false,bool sideways=false)
        {
            var old=material;
            Roof r=new Roof { origin=origin, width=width, depth=depth, rise=rise, curl=lift,
                across=sideways?North:Right,front=sideways?Right:North,bays=bays };
            float pitch=width*2/bays,rad=pitch*.227f;
            float rows=Math.Max(3,(int)((depth+rise*.28f)/pitch));
            int steps=depth<1?3:5;
            V x=r.across*rad,y=Up*rad;
            for(int side=-1;side<=1;side+=2)
            {
                V forward=r.front*side;
                for(int i=0;i<=bays;i++)
                {
                    // Preserve the collapsed centre bays of the vacant houses.
                    bool gap=damaged && i>=(bays*3/8) && i<(bays*2/3);
                    bool panel=i<bays && !gap;
                    if(gap && i!=bays*3/8)continue;
                    V a=r.At(i,0,side),b=r.At(i+1,0,side);
                    int slate=Tint(0x454c57,.92f+.081f*Cos(i*7.31f+side));
                    int cap=Tint(0x5c6471,.96f+.06f*Sin(i*11.3f));
                    for(int j=0;j<steps;j++)
                    {
                        float lo=(float)j/steps,hi=(float)(j+1)/steps;
                        V c=r.At(i,hi,side),d=r.At(i+1,hi,side);
                        if(panel)
                        {
                            Patch(a,b,d,c,slate,Fabric.Giwa,0,lo*rows,1,hi*rows);
                            // The gable is closed even when seen obliquely from the alley.
                            if(i==0 || i==bays-1)
                            {
                                V l=i==0?a:b,h=i==0?c:d;
                                V inset=r.across*(i==0?.129f:-.129f);
                                material=Fabric.Wood;
                                Quad(l+inset,h+inset,h+inset-Up*(h.y-origin.y+.06f)+r.across*(i==0?.182f:-.182f),l+inset-Up*(l.y-origin.y+.06f)+r.across*(i==0?.182f:-.182f),0x432722);
                                Tube(l-y*.66f,h-y*.66f,rad,rad,0x764332,5);
                            }
                        }
                        V start=a+(j==0?forward*(rad*.72f):new V());
                        Patch(start-x,start-x*.59f+y*.87f,c-x*.59f+y*.87f,c-x,Tint(cap,.65f),Fabric.Giwa,1,lo*rows,1.29f,hi*rows);
                        Patch(start-x*.59f+y*.87f,start+x*.59f+y*.87f,c+x*.59f+y*.87f,c-x*.59f+y*.87f,cap,Fabric.Giwa,1.29f,lo*rows,1.71f,hi*rows);
                        Patch(start+x*.59f+y*.87f,start+x,c+x,c+x*.59f+y*.87f,Tint(cap,.77f),Fabric.Giwa,1.71f,lo*rows,2,hi*rows);
                        a=c;b=d;
                    }
                    if(panel && side==1)
                    {
                        material=Fabric.Wood;
                        Tube(a+y,b+y,rad*1.57f,rad*1.57f,0x455363,8);
                        Tube(a+y*2.22f,b+y*2.22f,rad*.59f,rad*.59f,0x97a29f,6);
                    }
                    a=r.At(i,0,side);b=r.At(i+1,0,side);
                    V end=a+forward*(rad*.79f)+y*.14f;
                    // Lotus end tile and a recessed timber rafter in the shadow below it.
                    Patch(end-x*1.1f-y*1.1f,end+x*1.1f-y*1.1f,end+x*1.1f+y*1.1f,end-x*1.1f+y*1.1f,
                        0xa7a49a,Fabric.EndTile,-1,-1,1,1);
                    if(!panel)continue;
                    V drop=y*1.27f;
                    Patch(a-drop,b-drop,b,a,0x626774,Fabric.Giwa,0,-1,1,0);
                    V insetBeam=forward*(rad*1.8f);
                    V l0=a-drop-insetBeam,l1=b-drop-insetBeam;
                    Patch(a-drop,b-drop,l1,l0,0x392c28,Fabric.Wood);
                    Patch(l0-y*2.27f,l1-y*2.27f,l1,l0,painted?0x42897b:0x764634,painted?Fabric.Dancheong:Fabric.Wood,i,0,i+1,1);
                    material=Fabric.Wood;
                    V tail=a-y*1.59f-forward*(rad*.72f);
                    Tube(tail-forward*(depth*.35f)+y*.61f,tail,rad*.71f,rad*.74f,painted?0x1e5148:0x553127,6);
                    Tube(tail,tail+forward*(rad*.15f),rad*.71f,rad*.66f,painted?0xc07b4b:0x946746,6);
                }
                V tip=r.At(side>0?bays:0,1,side);
                material=Fabric.Wood;
                Tube(tip,tip+y*3.11f+r.across*(side*rad),rad*1.64f,rad*.59f,0x616b77,8);
            }
            material=old;
        }

        protected void Bracket(V root,float size)
        {
            var old=material;
            material=Fabric.Wood;
            for(int j=0;j<3;j++)
            {
                V v=root+Up*(size*.106f*j);
                float w=size*(.32f+j*.21f),d=(.36f+j*.143f)*size;
                Box(v,w,size*.106f,d,j==1?0x92442d:0x2a625c);
                V p=v+North*(.5f*d+.004f);
                Patch(p-Right*(w*.5f)-Up*(.05f*size),p+Right*(w*.5f)-Up*(.05f*size),
                      p+Right*(w*.5f)+Up*(.05f*size),p-Right*(w*.5f)+Up*(.05f*size),0x43897d,Fabric.Dancheong,0,0,j+1,1);
            }
            material=old;
        }
    }
}
