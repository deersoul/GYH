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
            c.y+=BankHeight(c);d.y+=BankHeight(d);
            int l=GroundLight(c),r=GroundLight(d);
            material=Fabric.Meadow;
            for(int i=1;i<=bands;i++)
            {
                V e=a+North*((south.z-a.z)*i/bands),f=b+North*((south.z-b.z)*i/bands);
                e.y+=BankHeight(e);f.y+=BankHeight(f);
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
                if(i%4==0)SilverGrass(a+North*.73f-Up*.67f);
            }
            foreach(var h in Riverbank.Houses)House(h,h.x<0?1:-1);
            foreach(var lamp in Riverbank.Lamps)
            {
                material=Fabric.Wood;
                Tube(lamp,lamp+Up*2.72f,.082f,.063f,0x644332,8);
                V cross=lamp+Up*2.48f;
                Tube(cross-Right*.57f,cross+Right*.32f,.057f,.057f,0x724231,6);
                V centre=cross-Right*.35f-Up*.41f;
                StreetLamp(centre,.58f,true);
                Tassel(centre-Up*.37f,.47f);
                material=Fabric.FacingStone;
                Tube(lamp-Up*.026f,lamp+Up*.152f,.23f,.203f,0x857974);
                Tube(lamp+Up*.152f,lamp+Up*.211f,.189f,.151f,0xb1a293);
                material=Fabric.LanternFrame;
                Tube(cross-Right*.605f,cross-Right*.555f,.068f,.068f,0xb17c41);
                Tube(cross+Up*.216f,cross+Up*.292f,.103f,.046f,0xb17c41);
                for(int k=0;k<3;k++)
                {
                    V start=lamp+Up*(.212f+.032f*k);
                    Tube(start,start+Up*.029f,.097f,.097f,k==1?0xc18e45:0x462419);
                    start=cross-Up*(.061f+.026f*k);
                    Tube(start,start+Up*.022f,.079f,.079f,0xa57344);
                }
            }
            foreach(V tree in Riverbank.Pines)PineTree(tree,Rand(4.7f,7.5f));
            PinePass();
            // Low rocky perimeter with taller pines behind it.
            for(int i=0;i<194;i++)
            {
                V p=i<56?new V(i*1.15f-31,0,Riverbank.South-1.5f):new V(i%2==0?-31.9f:31.9f,0,-14-(i-56)*.63f);
                if(p.x>30 && Math.Abs(p.z+36)<4.55f)continue;
                material=Fabric.Granite;
                Oval(p-Up*.68f,2.23f,Rand(1.7f,3.26f),2.29f,0x626675,7,4);
                if(i%3==0)PineTree(p,Rand(6,11));
            }
            EastMeadow();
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
                    if(c.z< -64)path=Math.Min(path,Math.Abs(c.x));
                }
                if(path<Rand(1.3f,2.65f))continue;
                if((c-Riverbank.PracticeSpot).Length<3.85f)continue;
                bool clear=true;
                foreach(var h in Riverbank.Houses)if(Math.Abs(c.x-h.x)<3.6f && Math.Abs(c.z-h.z)<4.5f)clear=false;
                if(!clear)continue;
                if(c.z> -51)Verge(c,i);else Grass(c,i);
            }
            // Groups of fallen leaves and gravel, just above the ground.
            for(int k=0;k<1250;k++)
            {
                V p=new V(Rand(-16,16),0,Rand(-96,-11));
                if(p.z>Riverbank.Bank(p.x)-.6f)continue;
                for(int j=0;j<4;j++)
                {
                    V q=p+Ring(Rand(0,6.28f))*Rand(.02f,.58f)+Up*.008f;
                    q.y+=BankHeight(q);
                    V v=Ring(Rand(0,6.28f))*Rand(.038f,.113f);
                    V w=V.Cross(v,Up)*.45f;
                    material=Fabric.Granite;
                    if(j==0 && k%2==0)
                    {
                        V top=q+Up*Rand(.025f,.058f);
                        for(int n=0;n<5;n++)
                            Tri(q+Ring(n*1.25664f)*v.Length,q+Ring((n+1)*1.25664f)*v.Length,top,0x827365);
                    }
                    else
                    {
                        int tone=Tint(k%4==0?0xb55332:k%4==1?0xc5994d:0x94814b,Rand(.68f,1.17f));
                        Tri(q-v,q+w+Up*.013f,q+v,tone);
                        Tri(q-v,q-w+Up*.022f,q+v,Tint(tone,.71f));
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
            Courtyard();
            RiverShrubs();
        }
        void Grass(V c,int i)
        {
            float clump=.54f+.21f*Sin(c.x*1.7f+c.z)+.22f*Cos(c.z*1.32f);
            float height=Rand(.14f,.49f)*(.58f+clump);
            int tone=Mix(0x457459,0xb8ad56,clump);
            material=Fabric.Leaf;
            for(int j=0;j<9;j++)
            {
                V d=Ring(j*2.4f+i);
                V root=c+d*Rand(.01f,.28f);
                V width=V.Cross(d,Up)*Rand(.011f,.027f);
                float h=height*Rand(.61f,1.31f);
                V bend=d*Rand(.08f,.33f);
                V mid=root+Up*(h*.65f)+bend*.27f;
                V tip=root+Up*(h*.9f)+bend;
                Quad(root-width,root+width,mid+width*.61f,mid-width*.61f,Tint(tone,.78f));
                Tri(mid-width*.61f,mid+width*.61f,tip,Tint(tone,Rand(.81f,1.34f)));
            }
            if(i%9!=0)return;
            for(int k=0;k<3;k++)
            {
                V b=c+Ring(2.4f*k+i)*.19f+Up*Rand(.25f,.49f);
                Quad(c-Right*.008f,c+Right*.008f,b+Right*.005f,b-Right*.005f,0x728341);
                for(int j=0;j<6;j++)
                {
                    V d=Ring(j*Pi/3),w=V.Cross(d,Up)*.026f;
                    V basePoint=b+d*.044f+Up*.013f;
                    Quad(b,basePoint+w,b+d*.081f+Up*.044f,basePoint-w,i%2==0?0xff996e:0xece1bb);
                }
                Tri(b-Right*.024f,b+Right*.024f,b+Up*.038f,0xffbf43);
            }
        }
        void PineTree(V p,float h)
        {
            material=Fabric.Wood;
            bool close=Math.Abs(p.x)<30 && p.z>Riverbank.South;
            V lean=Ring(p.x+p.z)*Rand(.32f,.79f);
            V knee=p+Up*(h*.23f)+lean*.76f;
            V bend=p+Up*(h*.49f)+lean*.46f;
            V top=p+Up*h+lean;
            Tube(p,knee,h*.065f,h*.04f,0x664537,9);
            Tube(knee,bend,h*.041f,h*.029f,0x573e37,8);
            Tube(bend,top,h*.03f,.027f,0x573e37,6);
            if(close)for(int j=0;j<7;j++)
            {
                V dir=Ring(j*2.4f+p.z);
                Tube(p+Up*.42f,p+dir*Rand(.52f,.99f)-Up*.04f,.23f,.041f,0x604834,5);
            }
            // Asymmetric, upswept boughs with layered fans of needles.
            int tiers=close?10:7;
            for(int k=0;k<tiers;k++)
            {
                float f=k/(float)tiers;
                V centre=bend+(top-bend)*f;
                V limb=Ring(2.4f*k+p.z)*(h*Rand(.26f,.41f)*(1-f*.74f));
                V joint=centre+limb*.54f-Up*Rand(.03f,.23f);
                V b=centre+limb+Up*(h*.058f);
                material=Fabric.Wood;
                Tube(centre,joint,.121f,.078f,0x593f30,5);
                Tube(joint,b,.08f,.024f,0x694831,5);
                float spread=h*(.2f-.099f*f);
                material=Fabric.Pine;
                int hue=Tint(0x3a6b58,Rand(.79f,1.22f));
                for(int l=0;l<(close?17:10);l++)
                {
                    V dir=Ring(2.4f*l+p.x);
                    V tip=b+dir*Rand(.72f,1.22f)*spread+Up*Rand(-.19f,.18f);
                    V span=V.Cross(dir,Up)*(.24f*spread);
                    V basePoint=b-dir*(.13f*spread)+Up*Rand(.05f,.3f);
                    V fork=tip-dir*(spread*.38f);
                    int col=Tint(hue,Rand(.63f,1.31f));
                    if(close && p.z> -51)
                    {
                        // Two tilted sprays let the branches read from above and at eye height.
                        V width=span*1.62f;
                        V crest=tip+dir*.31f+Up*Rand(.15f,.38f);
                        V angle=width*.78f+Up*(l%2==0?.27f:-.27f);
                        Patch(basePoint-width,basePoint+width,crest+width,crest-width,col,Fabric.Pine);
                        Patch(basePoint-angle,basePoint+angle,tip+angle,tip-angle,Tint(col,.88f),Fabric.Pine);
                        continue;
                    }
                    Quad(basePoint-span*.51f,basePoint+span*.51f,fork+span,fork-span,Tint(col,.78f));
                    for(int m=-2;m<=2;m++)
                    {
                        V tuft=fork+span*(m*.42f);
                        Tri(tuft-span*.3f,tuft+span*.3f,tip+span*(m*.58f)+Up*Rand(-.095f,.18f)+dir*Rand(-.16f,.15f),col);
                    }
                }
            }
        }
    }
}
