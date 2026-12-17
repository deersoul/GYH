using System;

namespace GYH
{
    public sealed partial class Ferry
    {
        // Extend the existing deck into the village. The waterline and the
        // traversal mask use the same curve, including the mouth of the dock.
        // Bake the static pools of lantern light and contact shade once.
        // No additional per-pixel light loops or shadow cameras on mobile.
        int GroundLight(V p)
        {
            float shade=0,glow=0;
            foreach(var lamp in Riverbank.Lamps)
            {
                V d=p-lamp;
                glow+=1.35f/(1+.55f*V.Dot(d,d));
            }
            foreach(var h in Riverbank.Houses)
            {
                V d=p-h;
                float z=Math.Max(0,Math.Abs(d.z)-2.65f);
                if(d.x*h.x<0)glow+=1.24f/(1+.3f*(d.x*d.x+z*z));
            }
            foreach(var pine in Riverbank.Pines)
            {
                V d=p-pine;
                float r=V.Dot(d,d);
                shade+=.65f/(1+2*r)+.38f/(1+.14f*r);
            }
            return Rgb(130*glow,255*(1-Movement.Clamp(shade,0,.88f)),0);
        }
        void Meadow(V a,V b,V south)
        {
            const int bands=72;
            V c=a,d=b;
            int l=GroundLight(c),r=GroundLight(d);
            material=Fabric.Meadow;
            for(int i=1;i<=bands;i++)
            {
                V e=a+North*((south.z-a.z)*i/bands),f=b+North*((south.z-b.z)*i/bands);
                int u=GroundLight(e),v=GroundLight(f),n=Count;
                Quad(c,d,f,e,l);
                Colors[n+1]=r;Colors[n+2]=Colors[n+4]=v;Colors[n+5]=u;
                c=e;d=f;l=u;r=v;
            }
        }
        // Straw bundles bound to a timber cross, with a straw hat and a painted target.
        // Baked into the village mesh so practice adds no new draw calls.
        void StrawDummy(V p,int sash)
        {
            material=Fabric.Granite;
            Oval(p,.47f,.16f,.42f,0x69625a,10,3);
            material=Fabric.Wood;
            Tube(p,p+Up*1.66f,.098f,.076f,Timber);
            V chest=p+Up*1.16f;
            Tube(chest-Right*.86f,chest+Right*.86f,.052f,.052f,Timber);
            material=Fabric.Straw;
            Tube(p+Up*.57f,p+Up*1.36f,.27f,.23f,0xe1ac56,12);
            for(int i=0;i<18;i++)
            {
                V d=Ring(2*Pi*i/18);
                Tube(p+d*.275f+Up*(.49f+Sin(i*4)*.077f),p+d*.22f+Up*1.32f,
                     .052f,.043f,i%3==0?0xffdd7c:0xc08b40,4);
            }
            Oval(p+Up*1.59f,.216f,.245f,.2f,0xe5b866,10,5);
            Tube(p+Up*1.74f,p+Up*1.96f,.42f,.065f,0xeac177,14);
            for(int side=-1;side<=1;side+=2)
            {
                V arm=Right*side;
                material=Fabric.Straw;
                Tube(chest+arm*.18f,chest+arm*.78f,.134f,.093f,0xd3a358);
                material=Fabric.Ribbon;
                for(int j=0;j<2;j++)
                {
                    V band=chest+arm*(.42f+j*.24f);
                    Tube(band,band+arm*.054f,.132f-j*.015f,.132f-j*.015f,sash);
                }
                V mark=chest+North*(.291f*side);
                for(int j=0;j<4;j++)
                    Tube(mark+North*(side*j*.014f),mark+North*(side*(j+1)*.014f),
                        .236f-.057f*j,.236f-.057f*j,j%2==0?0xffe4aa:0xb4271e,16);
            }
            material=Fabric.Ribbon;
            Tube(p+Up*.77f,p+Up*.85f,.318f,.313f,sash,12);
            Tube(p+Up*1.34f,p+Up*1.415f,.26f,.203f,sash,12);
            V knot=p+Up*1.38f+Right*.218f;
            Oval(knot,.082f,.076f,.082f,sash,6,3);
            Tri(knot,knot+Right*.26f-Up*.23f+North*.16f,knot+Right*.11f-Up*.26f+North*.14f,sash);
        }

        void Countryside()
        {
            for(int i=0;i<Riverbank.Dummies.Length;i++)
                StrawDummy(Riverbank.Dummies[i],i==1?0xb62c21:0x265963);
            V south=North*Riverbank.South;
            for(int i=-72;i<72;i++)
            {
                float x=i*.5f;
                V a=Right*x+North*Riverbank.Bank(x);
                V b=Right*(x+.5f)+North*Riverbank.Bank(x+.5f);
                Meadow(a,b,south);
                Patch(a,b,b-Up*1.2f,a-Up*1.2f,0x727268,Fabric.Granite);
                if(Math.Abs(x)<3.6f)continue;
                material=Fabric.Granite;
                Oval(a+North*.32f-Up*.24f,.52f,Rand(.28f,.47f),Rand(.49f,.88f),0x847a70,6,3);
                if(i%4==0)Reeds(a+North*.73f-Up*.67f);
            }
            foreach(var h in Riverbank.Houses)House(h,h.x<0?1:-1);
            foreach(var lamp in Riverbank.Lamps)
            {
                material=Fabric.Wood;
                Tube(lamp,lamp+Up*2.72f,.082f,.063f,0x644332,8);
                V cross=lamp+Up*2.48f;
                Tube(cross-Right*.57f,cross+Right*.32f,.057f,.057f,0x724231,6);
                Lamp(cross-Right*.35f-Up*.41f,.58f);
                Tassel(cross-Right*.35f-Up*.79f,.47f);
                material=Fabric.Granite;
                Oval(lamp,.24f,.24f,.24f,0x807976,7,3);
            }
            foreach(V tree in Riverbank.Pines)PineTree(tree,Rand(4.7f,7.5f));
            PinePass();
            // Low rocky perimeter with taller pines behind it.
            for(int i=0;i<194;i++)
            {
                V p=i<56?new V(i*1.15f-31,0,Riverbank.South-1.5f):new V(i%2==0?-31.9f:31.9f,0,-14-(i-56)*.63f);
                material=Fabric.Granite;
                Oval(p-Up*.68f,2.23f,Rand(1.7f,3.26f),2.29f,0x626675,7,4);
                if(i%3==0)PineTree(p,Rand(6,11));
            }
            // Keep blades off the main footpaths and under the foundations.
            for(int i=0;i<4900;i++)
            {
                V c=new V(Rand(-30,30),0,Rand(Riverbank.South,-10));
                if(c.z>Riverbank.Bank(c.x)-.32f)continue;
                float path=Math.Min(Math.Abs(c.x-2*Sin((c.z+10)*.26f)),Math.Abs(c.z+21-1.75f*Sin(c.x*.22f)));
                path=Math.Min(path,Math.Abs(c.z+37+1.65f*Sin(c.x*.18f)));
                if(c.z<-72)
                {
                    if((c-Encounter.Den).Length<8.6f || Math.Abs(c.x)<2.3f)continue;
                }
                else if(c.z<-49)
                {
                    float fork=Movement.Clamp((-c.z-55)*.8f,0,9);
                    path=Math.Abs(Math.Abs(c.x)-fork);
                }
                if(path<Rand(1.3f,2.65f))continue;
                if((c-Riverbank.PracticeSpot).Length<3.85f)continue;
                bool clear=true;
                foreach(var h in Riverbank.Houses)if(Math.Abs(c.x-h.x)<3.6f && Math.Abs(c.z-h.z)<4.5f)clear=false;
                if(!clear)continue;
                material=Fabric.Leaf;
                int tone=i%8==0?0xafa04c:0x657431;
                for(int j=0;j<7;j++)
                {
                    V d=Ring(j*2.4f+i);
                    V a=c+d*Rand(.01f,.22f),b=a+d*Rand(.055f,.22f)+Up*Rand(.095f,.41f);
                    Tri(a,a+V.Cross(d,Up)*.084f,b,Tint(tone,Rand(.63f,1.35f)));
                }
                if(i%14==0)
                {
                    material=Fabric.Ribbon;
                    V bud=c+Up*.31f;
                    for(int j=0;j<5;j++)
                    {
                        V d=Ring(j*1.257f);
                        Tri(bud,bud+d*.1f+Up*.081f,bud+V.Cross(Up,d)*.066f+Up*.062f,i%3==0?0xe57e6a:0xf9dc93);
                    }
                }
            }
            // A stone apron in front of the inn and a row of stepping stones.
            material=Fabric.Granite;
            for(int j=0;j<12;j++)
            {
                float z=-10.5f-j*.71f;
                Oval(new V(2*Sin((z+10)*.26f)+Rand(-.21f,.21f),-.047f,z),Rand(.71f,.97f),.083f,.4f,0x998d7b,8,4);
            }
            for(int i=0;i<6;i++)for(int j=0;j<4;j++)
                Box(new V(-9.55f+i*.84f,-.077f,-22.35f+j*.8f),.827f,.17f,.777f,Tint(0x84776a,Rand(.86f,1.1f)));
        }
        void PineTree(V p,float h)
        {
            material=Fabric.Wood;
            V bend=p+Up*(h*.52f)+Right*Rand(-.49f,.49f);
            V top=bend+Up*(h*.48f)+North*.26f;
            Tube(p,bend,h*.059f,h*.027f,0x573e37,7);
            Tube(bend,top,h*.027f,.027f,0x573e37,6);
            for(int k=0;k<8;k++)
            {
                float f=k/8f;
                V centre=bend+(top-bend)*f;
                V limb=Ring(2.4f*k+p.z)*(h*.29f*(1-f*.7f));
                V b=centre+limb+Up*(h*.073f);
                material=Fabric.Wood;
                Tube(centre,b,.106f,.036f,0x593f30,4);
                material=Fabric.Pine;
                float spread=h*(.18f-.066f*f);
                Oval(b,spread,spread*.44f,spread,Tint(0x385649,Rand(.69f,1.3f)),7,4);
                for(int l=0;l<15;l++)
                {
                    V d=Ring(2.4f*l);
                    V local=b+d*Rand(.46f,1.16f)*spread+Up*Rand(-.3f,.33f);
                    V span=V.Cross(d,Up)*(.31f*spread);
                    for(int j=-2;j<=2;j++)
                        Tri(local-span*.42f,local+span*.42f,local+span*(j*.31f)+d*Rand(.13f,.47f)+Up*Rand(-.36f,.39f),
                            Tint(0x395e49,Rand(.59f,1.37f)));
                }
                for(int i=0;i<9;i++)
                {
                    V n=Ring(i*2.4f);
                    V tip=b+n*spread*Rand(1,1.32f)-Up*Rand(.04f,.38f);
                    Tri(tip,b+Up*.37f,b+V.Cross(n,Up)*spread*.81f,0x243f34);
                }
            }
        }
    }
}
