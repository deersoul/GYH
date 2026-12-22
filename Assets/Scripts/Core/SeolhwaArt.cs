using System;
namespace GYH
{
    public sealed class SeolhwaArt:Shapes
    {
        public enum Piece { Head, Hoof, Bell, Prints, Fruit, Keepsake, Petals, EarLeft, EarRight, Grass, Pendant, Eardrop, Tail }
        const int Pearl=0xfff7ec,Silver=0xabc4e1,Gold=0xffce78,Dark=0x2b192b,Teal=0x75ffff,Red=0xbb2732;
        const Fabric Coat=(Fabric)0,Metal=(Fabric)1,Gem=(Fabric)2,Eye=(Fabric)3,Paint=(Fabric)4,Trace=(Fabric)5,Face=(Fabric)6,Velvet=(Fabric)8;
        public SeolhwaArt(Piece part)
        {
            if(part==Piece.Head)Head();
            else if(part==Piece.Bell)Bell();
            else if(part==Piece.Prints)Prints();
            else if(part==Piece.Fruit)Fruit();
            else if(part==Piece.Keepsake)Keepsake();
            else if(part==Piece.Petals)Petals();
            else if(part==Piece.EarLeft || part==Piece.EarRight)EarPiece(part==Piece.EarLeft?-1:1);
            else if(part==Piece.Grass)Meadow();
            else if(part==Piece.Pendant)Pendant();
            else if(part==Piece.Eardrop)Eardrop();
            else if(part==Piece.Tail)Tail();
            else if(part==Piece.Hoof)Hoof();
        }

        // Rings are (half width, centre height, depth, half height).
        void Loft(float[,] rings)
        {
            for(int j=1;j<rings.GetLength(0);j++)
            for(int k=0;k<24;k++)
            {
                float a=k*Pi/12,b=(k+1)*Pi/12;
                Quad(Profile(rings,j-1,a),Profile(rings,j-1,b),Profile(rings,j,b),Profile(rings,j,a),Pearl);
            }
        }
        static V Profile(float[,] r,int i,float a)
        {return new V(r[i,0]*Sin(a),r[i,1]+r[i,3]*Cos(a),r[i,2]);}

        internal static V Brush(float u,float a)
        {
            float r=Sin((.15f+.85f*u)*Pi);
            return new V(.079f*r*Sin(a),.02f*Sin(Pi*u)-.046f*u*u+.06f*r*Cos(a),-.215f*u);
        }
        void Tail()
        {
            material=Coat;
            for(int j=0;j<16;j++)
            for(int k=0;k<24;k++)
            {
                float a=k*Pi/12,b=(k+1)*Pi/12,u=j/16f,v=(j+1)/16f;
                Quad(Brush(u,a),Brush(u,b),Brush(v,b),Brush(v,a),Cos(a)>.22f && j<12?Silver:Pearl);
            }
        }
        void Head()
        {
            material=Face;
            Loft(new float[,]{
                {0,0,-.153f,0},{.084f,.012f,-.13f,.086f},{.132f,.008f,-.064f,.129f},
                {.142f,0,0,.137f},{.132f,-.011f,.064f,.123f},{.105f,-.034f,.115f,.093f},
                {.075f,-.065f,.16f,.067f},{.067f,-.088f,.213f,.055f},{.044f,-.087f,.25f,.035f},{0,-.09f,.263f,0}});
            material=Eye;
            Oval(new V(0,-.074f,.247f),.045f,.027f,.025f,Dark,18,10);
            for(int s=-1;s<=1;s+=2)
            {
                V p=new V(.108f*s,.005f,.092f);
                material=Gem;
                for(int j=0;j<3;j++)
                    Oval(p+new V(s*(.002f+.006f*j),-.056f+.003f*j,.001f-.017f*j),.006f,.005f,.006f,Gold);
                Antler(s);
                // Twin arcs of gold around the brow stone.
                material=Metal;
                V last=new V(0,.041f,.128f);
                for(int j=1;j<=16;j++)
                {
                    float a=j*.135f;
                    V bead=new V(s*.034f*Sin(a),.041f+.035f*(1-Cos(a)),.128f-.021f*(1-Cos(a)));
                    Tube(last,bead,.0038f,.0035f,0xe7a74c,6);
                    last=bead;
                }
                for(int j=0;j<4;j++)
                    Oval(new V((.044f+.012f*j)*s,.069f+.006f*j,.097f-.013f*j),.006f-.001f*j,.006f-.001f*j,.006f-.001f*j,Gold);
            }
            material=Metal;
            Oval(new V(0,.074f,.111f),.018f,.023f,.009f,Gold,16,8);
            material=Gem;
            Oval(new V(0,.074f,.119f),.013f,.018f,.007f,Teal,16,8);
        }
        void EarPiece(int s)
        {
            for(int j=0;j<12;j++)
            for(int k=0;k<12;k++)
            {
                float u=j/12f,v=(j+1)/12f,x=k/6f-1,y=(k+1)/6f-1;
                bool inner=Math.Abs(x+.083f)<.69f && j>1 && j<11;
                material=inner?Velvet:Coat;
                Quad(Ear(s,u,x),Ear(s,u,y),Ear(s,v,y),Ear(s,v,x),inner?0xe4a092:Pearl);
            }
            material=Metal;
            // Long jade eardrops and tiny garnet beads.
            V pin=Ear(s,.53f,-.88f)+North*.01f;
            Oval(pin,.012f,.012f,.012f,Gold,12,8);
        }
        void Eardrop()
        {
            material=Metal;
            V pin=new V();
            Tube(pin,pin-Up*.054f,.002f,.002f,Gold,6);
            material=Paint;
            Oval(pin-Up*.026f,.007f,.008f,.007f,Red);
            material=Gem;
            Oval(pin-Up*.062f,.009f,.018f,.009f,0x42d5cc);
        }
        internal static V Ear(int side,float u,float x)
        {
            float w=Sin(u*Pi);
            return new V(side*(.079f+.213f*u-.029f*x*w),.058f+.124f*u+.057f*x*w,
                -.03f-.097f*u+w*(.038f*x*x-.018f));
        }
        void Bough(V a,V b,V c,float width)
        {
            V prev=a;
            for(int j=1;j<=9;j++)
            {
                float u=j/9f,v=1-u;
                V next=a*(v*v)+b*(2*u*v)+c*(u*u);
                material=Metal;
                Tube(prev,next,width*(v+.16f),width*(v+.05f),Gold,8);
                prev=next;
            }
            material=Gem;
            Oval(c,.0062f,.011f,.0062f,Teal);
        }
        void Antler(int s)
        {
            V root=new V(.071f*s,.101f,-.036f);
            Bough(root,new V(.101f*s,.315f,-.238f),new V(.235f*s,.462f,-.122f),.023f);
            Bough(new V(.096f*s,.203f,-.116f),new V(.042f*s,.283f,-.04f),new V(.063f*s,.35f,.039f),.014f);
            Bough(new V(.125f*s,.282f,-.144f),new V(.232f*s,.302f,-.27f),new V(.29f*s,.397f,-.24f),.014f);
            Bough(new V(.164f*s,.368f,-.151f),new V(.139f*s,.404f,-.14f),new V(.132f*s,.471f,-.106f),.012f);
            material=Metal;
            for(int i=0;i<3;i++)
                Oval(root+new V(.006f*s,.016f,-.013f)*i,.027f-i*.003f,.01f,.027f-i*.003f,Gold,12,6);
            Bough(new V(.218f*s,.322f,-.21f),new V(.268f*s,.31f,-.184f),new V(.323f*s,.321f,-.135f),.009f);
            // A fine chain suspended between the outer tines.
            V old=new V(.211f*s,.418f,-.148f);
            for(int i=1;i<=16;i++)
            {
                float t=i/16f;
                V bead=new V((.211f+.067f*t)*s,.418f-.036f*t-.047f*Sin(t*Pi),-.148f-.095f*t);
                material=Metal;
                Tube(old,bead,.0017f,.0017f,Gold,5);
                old=bead;
                if(i%4==0)Oval(bead,.004f,.004f,.004f,Gold,7,4);
                if(i==8)
                {
                    Tube(bead,bead-Up*.028f,.0016f,.0016f,Gold,6);
                    material=Gem;
                    Oval(bead-Up*.035f,.006f,.011f,.006f,Teal);
                }
            }
            if(s<0)return;
            V blossom=new V(.099f,.195f,-.105f);
            for(int i=0;i<5;i++)
            {
                material=Paint;
                Oval(blossom+new V(.023f*Cos(1.257f*i),.023f*Sin(1.257f*i),.021f),.017f,.017f,.009f,0xe26c77);
            }
            material=Gem;
            Oval(blossom+North*.038f,.011f,.011f,.01f,Gold);
        }
        void Meadow()
        {
            for(int j=0;j<47;j++)
            {
                float a=2.4f*j,r=.14f*(j%13)/13;
                V outwards=Ring(a),root=outwards*r;
                V w=Ring(a+Pi*.5f)*(.005f+.002f*(j%3));
                float h=.077f+.036f*Sin(j*3.8f)+.04f*(1-r*6);
                V elbow=root+Up*(h*.67f)+outwards*.019f;
                V tip=root+Up*h+outwards*(.037f+.005f*(j%6));
                material=Paint;
                Quad(root-w,root+w,elbow+w*.72f,elbow-w*.72f,0x326356);
                Tri(elbow-w*.72f,elbow+w*.72f,tip,j%3==0?0x8bb888:0x59907b);
                if(j%11!=0)continue;
                material=Gem;
                Oval(tip,.005f,.008f,.005f,0x98e4cc,6,4);
            }
        }
        void Hoof()
        {
            V ankle=new V(0,-.235f,.017f);
            material=Metal;
            Tube(ankle+Up*.03f,ankle+Up*.041f,.024f,.024f,Gold,12);
            material=Eye;
            for(int s=-1;s<=1;s+=2)
                Oval(new V(s*.014f,-.278f,.05f),.016f,.022f,.037f,0x4c405a,10,6);
        }
        void Bell()
        {
            for(int i=0;i<28;i++)
            {
                V a=Ring(i*Pi/14)*.109f,b=Ring((i+1)*Pi/14)*.109f;
                a.y-=a.z*.49f;b.y-=b.z*.49f;
                material=Paint;
                Tube(a,b,.017f,.017f,Red);
                material=Metal;
                Tube(a+Up*.013f,b+Up*.013f,.004f,.004f,Gold,6);
            }
            for(int s=-1;s<=1;s+=2)
            for(int k=0;k<16;k++)
            {
                float a=k*Pi/8,b=(k+1)*Pi/8;
                V knot=new V(0,-.073f,.148f);
                V aa=knot+new V(s*.049f*(1-Cos(a)),.023f*Sin(a),-.024f*(1-Cos(a)));
                V bb=knot+new V(s*.049f*(1-Cos(b)),.023f*Sin(b),-.024f*(1-Cos(b)));
                material=Paint;
                Tube(aa,bb,.011f,.011f,Red,7);
                material=Metal;
                Tube(aa+North*.011f,bb+North*.011f,.0015f,.0015f,Gold,6);
            }
            Oval(new V(0,-.065f,.125f),.025f,.024f,.031f,Gold);
        }
        void Pendant()
        {
            material=Metal;
            V p=new V(0,-.074f,.035f);
            Tube(p,new V(),.007f,.007f,Gold);
            Oval(p,.042f,.048f,.042f,Gold,18,10);
            Tube(p-Up*.005f,p+Up*.004f,.045f,.045f,Gold,18);
            material=Eye;
            Oval(p+new V(0,-.017f,.039f),.006f,.007f,.004f,Dark);
            material=Paint;
            for(int s=-1;s<=1;s+=2)
            {
                V a=new V(),b=a+new V(s*.07f,-.081f,.058f);
                V w=Right*.015f;
                Quad(a-w,a+w,b+w,b-w,Red);
                V c=b+new V(s*.043f,-.121f,-.027f);
                Quad(b-w,b+w,c+w,c-w,Red);
            }
        }
        void Prints()
        {
            material=Trace;
            for(int s=-1;s<=1;s+=2)
            {
                V p=new V(s*.039f,.043f,0);
                Oval(p,.031f,.009f,.066f,Teal,12,5);
                Tube(p,p+new V(-.024f*s,0,.092f),.03f,.002f,Teal,8);
                Oval(p-North*.099f,.012f,.006f,.016f,Gold,8,4);
            }
        }
        void Petals()
        {
            for(int i=0;i<10;i++)
            {
                V center=Ring(2.4f*i)*(.036f*i)+Up*.024f;
                for(int k=0;k<5;k++)
                {
                    material=Paint;
                    Oval(center+Ring(k*1.256f)*.021f,.017f,.007f,.018f,0xff9ca5,8,4);
                }
                material=Gem;
                Oval(center+Up*.006f,.011f,.006f,.011f,Gold,6,4);
            }
        }
        void Keepsake()
        {
            V p=Up*.081f;
            material=Metal;
            Oval(p,.079f,.078f,.076f,Gold,18,12);
            Tube(p-Up*.006f,p+Up*.007f,.084f,.084f,Gold,18);
            material=Eye;
            Tube(p+Up*.079f-North*.039f,p+Up*.079f+North*.039f,.006f,.006f,Dark,7);
            for(int s=-1;s<=1;s+=2)
            {
                V a=p-North*.055f;
                for(int j=0;j<15;j++)
                {
                    float u=(j+1)/15f;
                    V b=new V(s*u*.353f,.028f+.014f*Sin(u*8),-.066f-.302f*u+.059f*Sin(6*u));
                    V w=new V(.022f*s,0,.033f);
                    material=Paint;
                    Quad(a-w,a+w,b+w,b-w,Red);
                    material=Metal;
                    Tube(a+w,b+w,.003f,.003f,Gold,5);
                    a=b;
                }
            }
        }
        void Fruit()
        {
            material=Paint;
            for(int j=0;j<3;j++)
            {
                V p=Ring(j*2.0944f)*.09f+Up*.067f;
                for(int i=0;i<12;i++)Oval(p+Ring(i*2.4f)*(.044f-.002f*i)+Up*(i*.006f),.023f,.022f,.023f,0xff3650);
                Tube(p+Up*.07f,p+Up*.118f,.007f,.004f,0x618556);
                for(int i=0;i<3;i++)Tube(p+Up*.079f,p+Ring(i*2.0944f)*.079f+Up*.1f,.024f,.001f,0x75b882);
            }
        }
    }
}
