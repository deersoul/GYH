namespace GYH
{
    public sealed partial class Ferry
    {
        void MoonStreet()
        {
            // A covered well, pulley, bamboo handle and an open wooden pail.
            V well=new V(6.41f,0,-355.94f);
            GiwaRoof(well+Up*2.27f,1.36f,1.22f,.54f,.187f,14);
            material=Fabric.Metal;
            for(int i=0;i<8;i++)
            {
                V a=well+Up*2+North*(.04f*i-.17f);
                Tube(a,a+North*.033f,.129f,.124f,i%2==0?0xa7794a:0x7b5b31,12);
            }
            material=Fabric.Wood;
            V bucket=well+Up*.87f+Right*.79f;
            for(int i=0;i<13;i++)
            {
                float a=i*Pi*2/13;
                Box(bucket+Ring(a)*.166f,.078f,.307f,.033f,0x97603a,a);
            }
            Tube(bucket+Up*.17f-Right*.19f,bucket+Up*.17f+Right*.19f,.019f,.019f,0xd39558);
            material=Fabric.Granite;
            Tube(well+Up*.32f,well+Up*.34f,.64f,.64f,0x144959,32);
            for(int s=-1;s<=1;s+=2)
            {
                // Slate gutters, stepping stones, memorial lanterns and low fences.
                for(int i=0;i<19;i++)
                {
                    V a=new V(s*2.77f,0,-344.48f-i*.89f);
                    material=Fabric.Granite;
                    Box(a,.262f,.046f,.86f,0x9f9583);
                    Box(a+Right*(s*.22f)-Up*.021f,.132f,.037f,.83f,0x414963);
                    V b=a+Right*(s*3.72f);
                    if(i%5==1 && !(s==1 && i==11))
                    {
                        b.x=s*7.36f;
                        Box(b+Up*.17f,.56f,.36f,.53f,0x455260);
                        Tube(b+Up*.3f,b+Up*.79f,.244f,.157f,0x777e81,8);
                        Box(b+Up*.76f,.58f,.114f,.58f,0x566277);
                        SpiritLamp(b+Up*1.16f);
                        GiwaRoof(b+Up*1.48f,.466f,.427f,.197f,.112f,6);
                    }
                    if(i%3==0)
                    {
                        for(int j=0;j<4;j++)
                        {
                            V step=a+Right*(s*(.716f+j*.92f))+North*(.076f*Sin(i+j));
                            Box(step-Up*.021f,.876f,.069f,.607f,0x666275,.078f*Sin(j+i));
                        }
                    }
                    if(i%5==4 || i%5==0)
                    {
                        material=Fabric.Wood;
                        V edge=b+Right*(s*.72f);
                        Tube(edge,edge+Up*1.02f,.067f,.059f,0x773c2d);
                        for(int j=0;j<2;j++)
                            Box(edge+Up*(.37f+j*.38f),.086f,.09f,.914f,0x934a31);
                    }
                }
                for(int j=0;j<53;j++)
                {
                    V p=new V(s*(6.78f+.41f*Sin(j*2.39f)),0,-344.86f-.51f*j);
                    if(j%3==0)Reeds(p);
                    if(j%4==1)Lilies(p-Right*(s*.46f));
                }
                for(int k=0;k<3;k++)
                {
                    V a=new V(s*(6.84f-k*.99f),0,-371.88f);
                    material=Fabric.Granite;
                    for(int j=0;j<3;j++)Box(a+Up*(.11f+.19f*j),.94f-.08f*j,.2f,.87f-.081f*j,0x5b6468);
                    Box(a+Up*1.32f,.68f,1.51f,.41f,0x677081);
                    GiwaRoof(a+Up*2.07f,.62f,.49f,.31f,.13f,8);
                    for(int j=0;j<5;j++)
                    {
                        material=Fabric.Flame;
                        Box(a+North*.213f+Up*(.94f+j*.18f),.15f-.07f*(j%2),.035f,.011f,0x287c82);
                    }
                }
            }
            // Gilt inlay in the courtyard stone. No raised rim to catch a dodge.
            V center=StillTown.Square+Up*.025f;
            material=Fabric.Metal;
            for(int i=0;i<144;i++)
            {
                V a=Ring(i*Pi/72),b=Ring((i+1)*Pi/72);
                for(int j=0;j<3;j++)
                {
                    float r=j==0?5.09f:j==1?4.94f:1.32f;
                    Quad(center+a*r,center+b*r,center+b*(r+.028f),center+a*(r+.028f),0xb69058);
                }
                float d=1.34f+3.12f*Sin((i%12)*Pi/12),e=1.34f+3.12f*Sin((i%12+1)*Pi/12);
                Quad(center+a*d,center+b*e,center+b*(e+.074f),center+a*(d+.074f),0x84745a);
            }
        }
    }
}
