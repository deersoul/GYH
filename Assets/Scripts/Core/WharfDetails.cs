using System;

namespace GYH
{
    public sealed partial class Ferry
    {
        // Recess one of the four bays so the room has real depth when the camera orbits.
        void SupperRoom(V wall,V front)
        {
            V sill=wall+North*.915f;
            V inside=sill-front*1.22f;
            material=Fabric.Wood;
            Box(inside+Up*.138f,2.51f,.276f,1.85f,0x986344);
            Box(inside+Up*2.363f,2.56f,.2f,1.86f,0x54301c);
            for(int s=-1;s<=1;s+=2)
            {
                Box(inside+North*(.91f*s)+Up*1.2f,2.58f,2.33f,.09f,0x633427);
                V post=sill+North*(.824f*s);
                Box(post+Up*1.28f,.21f,2.56f,.128f,0x9c572f);
                Box(post+Up*.28f,.23f,.134f,.15f,0x3f241b);
            }
            // Paper screen, low table, dishes and a small lamp.
            V a=inside-front*1.07f-North*.82f+Up*.66f;
            Patch(a,a+North*1.64f,a+North*1.64f+Up*1.17f,a+Up*1.17f,0xf09249,Fabric.Paper);
            V centre=inside+front*.08f+Up*.62f;
            Box(centre,.89f,.075f,1.19f,0xbd7640);
            for(int j=-1;j<=1;j+=2)
            {
                Box(centre+North*(j*.47f)-Up*.168f,.74f,.32f,.072f,0x753b21);
                V dish=centre+North*(j*.17f)+Up*.039f;
                material=Fabric.Pot;
                Tube(dish,dish+Up*.083f,.053f,.126f,0xc2ac7d,10);
                Tube(dish+Up*.083f,dish+Up*.087f,.114f,.111f,0x582a19,10);
                material=Fabric.Wood;
            }
            Lamp(centre+North*.416f+Up*.24f,.29f);
            Box(sill+front*.165f+Up*.239f,.61f,.087f,1.79f,0x9e5a2e);
            Box(sill+front*.45f+Up*.096f,.58f,.18f,1.77f,0x655044);
            // Rolled reed blind tied to the lintel.
            for(int j=0;j<10;j++)
            {
                V p=sill+Up*(2.288f-.041f*j)+front*.105f;
                Box(p,.046f,.034f,1.67f,Tint(0xd6a361,.79f+.18f*Sin(j)));
            }
            V rod=sill+Up*1.88f+front*.14f;
            Tube(rod-North*.87f,rod+North*.87f,.077f,.077f,0x9b6137,9);
            for(int j=-1;j<=1;j+=2)
            {
                V knot=rod+North*(.57f*j)+front*.078f;
                Box(knot+Up*.175f,.032f,.55f,.039f,0x502421);
            }
        }

        void CourtyardWall(V wall,V front,int side)
        {
            V outSide=North*side;
            V o=wall+outSide*.036f-front*2.05f;
            material=Fabric.Limewash;
            Box(o+Up*1.22f,4.1f,2.45f,.086f,0xb9a889);
            material=Fabric.Wood;
            for(int j=-2;j<=2;j++)
                Box(o+front*(1.024f*j)+outSide*.083f+Up*1.21f,.112f,2.45f,.134f,0x774331);
            for(int j=0;j<3;j++)
                Box(o+outSide*.094f+Up*(.47f+.824f*j),4.28f,.102f,.112f,0x5c3125);
            for(int j=-1;j<=1;j+=2)
            {
                V frame=o+front*(.516f*j)+outSide*.152f+Up*.836f;
                V a=frame-Right*.383f;
                Patch(a,a+Right*.766f,a+Right*.766f+Up*1.106f,a+Up*1.106f,0xffa362,Fabric.Paper);
                for(int k=-1;k<=1;k+=2)
                {
                    Box(frame+Right*(k*.39f)+Up*.55f,.066f,1.21f,.116f,0x774128);
                    Box(frame+Up*(k<0?-.04f:1.132f),.93f,.079f,.149f,0x6d3e28);
                }
                Box(frame+Up*.54f+outSide*.034f,.834f,.036f,.068f,0x693821);
            }
            material=Fabric.FacingStone;
            for(int j=0;j<8;j++)
                Box(o+outSide*.114f+front*(j*.534f-1.87f)+Up*.16f,.519f,.33f,.293f,Tint(0x867966,.9f+.13f*Cos(j)));
            material=Fabric.Wood;
        }

        void Portico(V origin,V front)
        {
            // Round columns in stone shoes support projecting beams and angled braces.
            for(int i=0;i<5;i++)
            {
                V foot=origin+North*(i*1.83f-3.66f)+front*.407f;
                material=Fabric.FacingStone;
                Tube(foot,foot+Up*.31f,.216f,.173f,0x908374,9);
                Tube(foot+Up*.31f,foot+Up*.379f,.181f,.161f,0xb2a28a,9);
                material=Fabric.Wood;
                Tube(foot+Up*.366f,foot+Up*2.17f,.105f,.089f,0x79402b,12);
                for(int j=0;j<3;j++)
                {
                    Box(foot+Up*(2.04f+j*.085f),.26f+.14f*j,.086f,.242f+.093f*j,j==1?0x573125:0xa75e3d);
                    Tube(foot+Up*(.39f+j*.033f),foot+Up*(.413f+j*.033f),.117f,.117f,j==1?0xaa8049:0x422b25,10);
                }
                for(int side=-1;side<=1;side+=2)
                {
                    if(i+side<0 || i+side>4)continue;
                    Tube(foot+Up*1.78f,foot+North*(.324f*side)+Up*2.145f,.051f,.067f,0x905139,6);
                }
            }
            Box(origin+front*.43f+Up*2.22f,.21f,.173f,7.97f,0x572c22);
            Box(origin+front*.53f+Up*2.14f,.054f,.048f,7.96f,0xae6e3e);
            for(int i=0;i<4;i++)
            {
                if(i==1)continue;
                V sill=origin+North*(i*1.83f-2.75f);
                for(int j=0;j<4;j++)
                    Box(sill+front*(.222f+.134f*j)+Up*.292f,.129f,.058f,1.74f,Tint(0x93613d,.8f+.163f*Cos(i+j)));
                material=Fabric.FacingStone;
                for(int j=0;j<4;j++)
                    Box(sill+front*.503f+North*(j*.416f-.624f)+Up*.124f,.256f,.25f,.403f,Tint(0x827366,.93f+.15f*Sin(i*6+j)));
                material=Fabric.Wood;
            }
            BoundThatch(origin,front);
        }

        V BoundRoof(V origin,V front,float u,float t)
        {
            float y=2.48f+1.56f*t+(.216f+.013f*Cos(u*91))*Sin(Pi*t);
            return origin+front*(1.08f-3.08f*t)+North*((2*u-1)*(4.23f-.846f*t))+Up*(y+.018f);
        }

        // Bound thatch bulges out between ridge and eaves.
        void BoundThatch(V origin,V front)
        {
            const int strips=28,rows=8;
            for(int j=0;j<rows;j++)
            for(int k=0;k<strips;k++)
            {
                float u=(float)k/strips,v=(float)(k+1)/strips,t=(float)j/rows,b=(float)(j+1)/rows;
                V p=BoundRoof(origin,front,u,t),q=BoundRoof(origin,front,v,t),
                  r=BoundRoof(origin,front,v,b),s=BoundRoof(origin,front,u,b);
                Patch(p,q,r,s,0xa47746,Fabric.RoofReed,u,t,v,b);
                if(j%2==1)Tube(p+Up*.023f,q+Up*.023f,.021f,.021f,0x79603f,5);
                if(k%2==0)Tube(p+Up*.022f,s+Up*.022f,.014f,.014f,0x54412a,5);
                if(k==0 || k==strips-1)
                {
                    V l=k==0?p:q,h=k==0?s:r;
                    Patch(l-Up*.29f,h-Up*.29f,h,l,0x79522d,Fabric.RoofReed,u,0,v,.19f);
                }
            }
        }

        void EaveDetail(V origin,V front)
        {
            Portico(origin,front);
            V edge=origin+front*1.08f+Up*2.48f;
            material=Fabric.Wood;
            for(int i=0;i<34;i++)
            {
                V end=edge+North*(-4.12f+.25f*i)-Up*.263f;
                Tube(end-front*.77f+Up*.303f,end+front*.018f,.055f,.057f,0x653622,6);
            }
            // Overlapping scallops of split straw, with loose ends below the rafters.
            for(int i=0;i<122;i++)
            {
                float f=i/122f;
                V p=edge+North*(8.46f*f-4.23f);
                float length=.29f+.037f*Sin(i*.83f)+.026f*Cos(i*1.4f);
                V toe=p+front*(.047f+.018f*Sin(i*1.8f))-Up*length;
                V start=p+front*.01f;
                V w=North*.073f;
                Patch(toe,toe+w,start+w,start,0x986139,Fabric.Straw,f,0,f+.044f,.33f);
                Tri(toe+Up*.146f,toe+w+Up*.153f,toe+front*.026f-Up*(.039f+.052f*Sin(i)),0xae7441);
            }
            V ridge=origin-front*2+Up*4.04f;
            Tube(ridge-North*3.52f,ridge+North*3.52f,.134f,.134f,0x986136,10);
            for(int j=0;j<4;j++)
            {
                V a=edge+North*(-4.23f+.2f*j)-front*(.21f+.807f*j)+Up*(.132f+.408f*j);
                Tube(a,a+North*(8.46f-.4f*j),.019f,.019f,0x936744,5);
            }
            // Carved lintels, sill moulding and timber screens over the paper.
            for(int j=0;j<4;j++)
            {
                V p=origin+North*(j*1.83f-3.66f);
                Box(p+front*.136f+Up*2.04f,.24f,.094f,.185f,0x9f603d);
                Box(p+front*.09f+Up*.32f,.168f,.46f,.224f,0x573f36);
                if(j==1)continue;
                for(int k=0;k<2;k++)
                {
                    V stile=p+North*(.45f+k*.918f)+front*.072f;
                    for(int r=0;r<2;r++)Box(stile+Up*(.99f+r*.94f),.058f,.037f,.9f,0x4c2922);
                    for(int r=-1;r<=1;r+=2)Box(stile+North*(r*.214f)+Up*1.475f,.046f,1.47f,.026f,0x71361c);
                }
            }
            Box(origin+front*.092f+Up*2.323f,.13f,.12f,7.67f,0x623322);
        }

        void Courtyard()
        {
            // Staggered, chipped flagstones. UV is local to each stone, for the wet edge.
            for(int row=0;row<7;row++)
            {
                float z=-23.19f+row*.633f;
                float x=-10.21f;
                for(int j=0;x< -5.94f;j++)
                {
                    float length=Rand(.68f,1.18f);
                    float end=x+length> -6.3f?-5.93f:x+length;
                    float y=Rand(.014f,.029f);
                    V a=new V(x,y,z),b=new V(end-.018f,y,z+Rand(-.027f,.019f));
                    V c=new V(end-.012f,y,z+.614f),d=new V(x,y,z+.61f);
                    int tint=Tint(0x847364,Rand(.68f,1.13f));
                    Patch(a,b,c,d,tint,Fabric.Flagstone);
                    material=Fabric.Granite;
                    Quad(a,b,b-Up*.04f,a-Up*.04f,Tint(tint,.42f));
                    Quad(b,c,c-Up*.04f,b-Up*.04f,Tint(tint,.56f));
                    x=end;
                }
            }
            // Low stacked granite edging, leaving both the inn and the games accessible.
            for(int j=0;j<9;j++)
            {
                V p=new V(-10.08f,0,-18.57f+j*.52f);
                material=Fabric.Granite;
                Oval(p,.32f,.24f,.39f,0x646162,8,4);
                Oval(p+Up*.17f,.23f,.19f,.325f,0x857e74,7,4);
                if(j%3==0)Lilies(p+Right*.4f);
            }
            for(int i=0;i<120;i++)
            {
                V p=new V(Rand(-10.1f,-5.87f),.038f,Rand(-23.25f,-18.75f));
                if(Math.Abs(p.z+21)<1.51f && i%5!=0)continue;
                V dir=Ring(2.4f*i)*Rand(.059f,.143f),w=V.Cross(dir,Up)*.29f;
                material=Fabric.Plain;
                Quad(p-dir,p+w+Up*.016f,p+dir,p-w,i%4==0?0xb7371d:i%3==0?0x986427:0x66582c);
            }
            // Fill the banks, leaving the central approach to the pier clear.
            for(int s=-1;s<=1;s+=2)
            for(int j=0;j<138;j++)
            {
                float x=s*Rand(3.71f,22);
                V p=new V(x,0,Riverbank.Bank(x)-Rand(.21f,1.52f));
                Verge(p,j);
                if(j%23==0)Lilies(p);
            }
        }
    }
}
