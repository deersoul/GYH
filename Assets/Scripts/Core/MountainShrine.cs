using System;

namespace GYH
{
    public sealed partial class Ferry
    {
        void MountainShrine()
        {
            for(int i=0;i<54;i++)
            {
                float z=59.5f+i*.5f;
                Patch(Hill.Ground(-19,z),Hill.Ground(19,z),Hill.Ground(19,z+.5f),
                    Hill.Ground(-19,z+.5f),0x09f108,Fabric.Meadow);
            }
            material=Fabric.Granite;
            for(int i=0;i<27;i++)
            {
                float z=59.75f+i*.5f;
                for(int j=-1;j<=1;j++)
                {
                    V p=Hill.Ground(j*.84f+.36f*Sin(i*.29f),z);
                    Box(p-Up*.054f,Rand(.78f,.834f),.18f,.48f,Tint(0x9b9285,Rand(.74f,1.13f)),Rand(-.024f,.024f));
                }
            }
            for(int side=-1;side<=1;side+=2)
            {
                for(int i=0;i<25;i++)
                {
                    float z=62+i*.9f;
                    float x=(z<71?5:7)+Rand(.1f,1);
                    V p=Hill.Ground(x*side,z);
                    if(i%3==1)PineTree(p+Right*(side*1.2f),Rand(6,11));
                    material=Fabric.Granite;
                    Oval(p,1.52f,Rand(1.5f,3.65f),1.55f,Tint(0x556477,Rand(.84f,1.26f)),7,5);
                }
                for(int i=0;i<215;i++)
                {
                    float z=62+Rand(0,17);
                    V p=Hill.Ground(side*Rand(z<72?2.12f:4.55f,z<72?4.74f:6.8f),z);
                    material=Fabric.Leaf;
                    for(int k=0;k<5;k++)
                    {
                        V d=Ring(k*2.41f+p.x)*Rand(.07f,.31f);
                        V w=V.Cross(Up,d)*.23f;
                        Tri(p-w,p+w,p+d+Up*Rand(.17f,.46f),Tint(0x69934a,Rand(.55f,1.21f)));
                    }
                }
                for(int i=0;i<2;i++)
                {
                    V basePost=Hill.Ground((i==0?2.38f:3.99f)*side,i==0?62.26f:70.84f);
                    material=Fabric.Wood;
                    V cross=basePost+Up*2.48f;
                    Tube(basePost-Up*.34f,cross+Up*.29f,.105f,.076f,0x8c3931);
                    Tube(cross-Right*(side*.86f),cross+Right*(side*.24f),.07f,.063f,Timber);
                    Lamp(cross-Right*(side*.64f)-Up*.41f,.51f);
                    Tassel(cross-Right*(side*.64f)-Up*.74f,1);
                }
                StoneLamp(side<0?Hill.West:Hill.East);
            }
            for(int i=0;i<6;i++)PineTree(Hill.Ground(i*3.87f-10,84),Rand(8,13));
            material=Fabric.Granite;
            for(int i=0;i<5;i++)
                Oval(Hill.Boat+new V(.044f*Sin(i*4),.094f+i*.15f,0),.54f-i*.068f,.138f,.46f-i*.057f,0xa39882,11,5);
            for(int i=0;i<136;i++)
            {
                V p=Hill.Ground(Rand(-3.25f,3.25f),Rand(62.5f,77))+Up*.053f;
                V d=Ring(i*2.4f)*Rand(.05f,.122f),w=V.Cross(Up,d)*.36f;
                material=Fabric.Plain;
                Quad(p-d,p+w,p+d+Up*.024f,p-w,i%3==0?0xe44e24:0xf6ab32);
            }
            Hall(Hill.Ground(0,79.54f));
        }
        void StoneLamp(V p)
        {
            material=Fabric.Granite;
            Tube(p,p+Up*.2f,.59f,.47f,0x8b8479);
            Tube(p+Up*.2f,p+Up*1.03f,.29f,.2f,0xb6af9d);
            Tube(p+Up*.94f,p+Up*1.12f,.24f,.49f,0x918b87);
            Tube(p+Up*1.12f,p+Up*1.19f,.49f,.45f,0xccc3af);
            for(int i=0;i<6;i++)
            {
                V v=p+Ring(i*Pi/3)*.352f;
                Tube(v+Up*1.19f,v+Up*1.8f,.066f,.061f,0xa69a8e,6);
            }
            Tube(p+Up*1.8f,p+Up*1.9f,.6f,.63f,0x75808a);
            Tube(p+Up*1.9f,p+Up*2.19f,.63f,.158f,0xa3a498);
            Oval(p+Up*2.26f,.12f,.18f,.12f,0xbfb196);
        }
        static V Tile(V basePoint,float x,float t,int s)
        {
            float edge=x/5.96f;
            float curl=edge*edge*edge*edge;
            return basePoint+new V(x,4.02f+1.92f*(1-t)*(1-t)+curl*(.19f+.65f*t),2.73f+s*t*(3.83f+.54f*curl));
        }
        void Hall(V p)
        {
            material=Fabric.Granite;
            Box(p+new V(0,.25f,2),10,.52f,5.85f,0x949487);
            for(int i=0;i<3;i++)Box(p+new V(0,.08f+i*.16f,-1.48f+i*.24f),4.25f,.175f,.58f,0xc0b29c);
            material=Fabric.Wood;
            Box(p+new V(0,2.14f,2.48f),8.56f,3.27f,4.81f,0x843123);
            for(int j=-1;j<=1;j++)
            {
                V a=p+new V(j*2.76f,2.12f,0);
                material=Fabric.Light;
                Box(a,2.4f,2.38f,.08f,0xa0501e);
                material=Fabric.Wood;
                for(int k=-6;k<=6;k++)
                    Box(a+new V(k*.20f,0,-.069f),k%3==0?.077f:.034f,2.51f,.074f,0x7f311c);
                for(int k=-6;k<=6;k++)
                    Box(a+new V(0,k*.196f,-.092f),2.44f,k%3==0?.074f:.028f,.071f,0x863921);
            }
            for(int j=-3;j<=3;j+=2)
            {
                V a=p+new V(j*1.38f,0,-.61f);
                Tube(a+Up*.45f,a+Up*3.79f,.169f,.15f,0xc5442c,12);
                for(int k=0;k<4;k++)Box(a+Up*(3.28f+k*.165f),.45f+.26f*k,.153f,.41f+.13f*k,k%2==0?0x337f73:0xe27036);
                if(Math.Abs(j)==3)Lamp(a+new V(-j*.236f,2.78f,-.38f),.78f);
            }
            for(int k=0;k<4;k++)Box(p+new V(0,3.52f+k*.14f,2.5f),9.87f,.154f,6.41f,k%2==0?0x29645a:0xca562e);
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=-26;j<26;j++)
                {
                    float x=j*.229f;
                    material=Fabric.Plain;
                    for(int k=0;k<6;k++)
                    {
                        float t=k/6f,u=(k+1)/6f;
                        V a=Tile(p,x,t,s),b=Tile(p,x,u,s);
                        Quad(a,b,Tile(p,x+.23f,u,s),Tile(p,x+.23f,t,s),0x253142);
                        Tube(a,b,.056f,.056f,0x657283,5);
                    }
                    V end=Tile(p,x,1,s);
                    Tube(end,end+North*(s*.08f),.089f,.086f,0x98a9ab,8);
                    Box(end-Up*.16f,.24f,.19f,.29f,j%3==0?0xbf5930:0x327668);
                }
            }
            for(int j=-26;j<26;j++)
                Tube(Tile(p,j*.229f,0,1),Tile(p,(j+1)*.229f,0,1),.17f,.17f,0x8595a6);
        }
    }
}
