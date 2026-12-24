namespace GYH
{
    public sealed partial class Ferry
    {
        // Two staggered currents leave a clear lane for the skiff.
        void PrayerLights(float near,int rows)
        {
            for(int s=-1;s<=1;s+=2)
            for(int j=0;j<rows;j++)
            for(int layer=0;layer<3;layer++)
            {
                float z=near-j*1.42f+Rand(-.34f,.34f);
                V p=new V(s*(4.37f+3.4f*layer+1.31f*Sin(z*.47f+layer)+Rand(-.66f,.66f)),-.319f,z);
                float size=Rand(.72f,1.21f);
                material=Fabric.Wood;
                Tube(p-Up*.066f,p,.16f*size,.205f*size,0x552e28,8);
                material=Fabric.Light;
                Tube(p,p+Up*(size*.132f),.071f*size,.042f*size,0xffbf61,7);
                for(int k=0;k<8;k++)
                {
                    float a=k*.785398f+z;
                    V dir=Ring(a),side=Ring(a+Pi*.5f);
                    V tip=p+(dir*.212f+Up*(.159f+.048f*(k%2)))*size;
                    V middle=p+(dir*.16f+Up*.053f)*size;
                    Quad(p, middle-side*(size*.082f),tip,middle+side*(size*.082f),
                        j%7==2?0x80e9d9:k%2==0?0xf25336:0xff9952);
                }
            }
        }
        void Moorings()
        {
            for(int side=-1;side<=1;side+=2)
            {
                V last=new V();
                for(int j=0;j<6;j++)
                {
                    V p=new V(side*(1.99f+j*2.86f),0,-284.48f+.17f*Sin(3*j));
                    material=Fabric.Wood;
                    Tube(p-Up*.67f,p+Up*.82f,.116f,.102f,0x512f25,11);
                    for(int k=0;k<5;k++)Tube(p+Up*(.47f+k*.038f),p+Up*(.501f+k*.038f),.128f,.124f,0xb48b5c,10);
                    if(j>0)
                    {
                        V a=last+Up*.56f;
                        for(int k=1;k<=12;k++)
                        {
                            float t=k/12f;
                            V b=last+(p-last)*t+Up*(.56f-.34f*Sin(Pi*t));
                            Tube(a,b,.026f,.026f,0xb19769,6);a=b;
                        }
                    }
                    if(j%2==0)
                    {
                        V top=p+Up*2.72f;
                        Tube(p,top,.078f,.056f,Timber,9);
                        Tube(top-Up*.21f,top+Right*(side*.75f)-Up*.14f,.053f,.032f,0x803d27);
                        V lamp=top+Right*(side*.56f)-Up*.72f;
                        Tube(lamp,top+Right*(side*.56f)-Up*.16f,.011f,.011f,Rope);
                        Lamp(lamp,.58f);Tassel(lamp-Up*.24f,.41f);
                    }
                    last=p;
                }
                for(int j=0;j<15;j++)
                {
                    V p=new V(side*Rand(4.2f,16),-.04f,Rand(-284.95f,-284.51f));
                    Reeds(p);
                }
            }
            material=Fabric.Wood;
            for(int j=0;j<13;j++)
                Box(new V(0,-.068f,-281.95f-j*.271f),3.92f,.162f,.26f,j%2==0?0x80533a:0x6c4231);
        }

        void SkiffTrim()
        {
            for(int s=-1;s<=1;s+=2)
            {
                for(int j=0;j<20;j++)
                {
                    float x=(j-10)*.49f,b=x+.49f;
                    V a=new V(x,.14f+.035f*x*x,s*(1.34f-.049f*x*x));
                    V c=new V(b,.14f+.035f*b*b,s*(1.34f-.049f*b*b));
                    material=Fabric.Wood;
                    for(int k=1;k<=3;k++)
                        Tube(a-Up*(.178f*k),c-Up*(.178f*k),.026f,.027f,k==1?0xc98247:0x452921,5);
                    if(j%3==0)
                    {
                        for(int k=0;k<4;k++)
                        {
                            V w=a+(c-a)*(.12f+.07f*k);
                            Tube(w,w+(c-a)*.055f,.092f,.092f,Rope);
                        }
                    }
                }
                for(int i=0;i<4;i++)
                {
                    V a=new V(-1.82f+i*.74f,1.64f,s*1.424f);
                    Tassel(a,.35f);
                }
            }
        }
    }
}
