using System;

namespace GYH
{
    public sealed partial class Ferry
    {
        // Keep the paths and the training yard level. The slope rises towards the
        // roots and banks outside the walking lanes, without changing the controls.
        static float BankHeight(V p)
        {
            if(p.z<=-51 || p.z>=-10 || Math.Abs(p.x)>30)return 0;
            float verge=Riverbank.Bank(p.x)-p.z;
            float path=Math.Min(Math.Abs(p.x-2*Sin((p.z+10)*.26f)),Math.Abs(p.z+21-1.75f*Sin(p.x*.22f)));
            path=Math.Min(path,Math.Abs(p.z+37+1.65f*Sin(p.x*.18f)));
            float guard=Movement.Clamp((path-1.3f)*.54f,0,1)*Movement.Clamp((p.z+51)*.55f,0,1);
            guard*=Movement.Clamp((30-Math.Abs(p.x))*.52f,0,1);
            float clear=Math.Max(Math.Abs(p.x+8.28f)-2.53f,Math.Abs(p.z+21)-2.64f);
            guard*=Movement.Clamp(clear,0,1)*Movement.Clamp((p-Riverbank.PracticeSpot).Length-3.8f,0,1);
            float ripple=.018f+.014f*Cos(.92f*p.x+.43f*p.z)+.009f*Sin(p.z*1.54f-p.x);
            float bank=Movement.Clamp(1-Math.Abs(verge-.59f)*.86f,0,1);
            float rise=ripple+bank*(.102f+.055f*Sin(p.x*1.49f));
            foreach(V tree in Riverbank.Pines)
            {
                if(Math.Abs(tree.z-p.z)>2.15f || Math.Abs(tree.x-p.x)>2.15f)continue;
                V d=p-tree;
                float roots=Movement.Clamp(1-V.Dot(d,d)*.237f,0,1);
                rise+=.27f*roots*roots;
            }
            return guard*rise;
        }

        // Build a curved blade in three strips. UV.y goes from the soil to the tip.
        void Blade(V root,V dir,float height,float width,float arc,int tone,Fabric kind)
        {
            V w=V.Cross(dir,Up)*width;
            V m=root+Up*(.51f*height)+dir*(.15f*arc);
            V n=root+Up*(.85f*height)+dir*(.47f*arc);
            V tip=root+Up*height+dir*arc;
            Patch(root-w,root+w,m+w*.84f,m-w*.84f,tone,kind,0,0,1,.42f);
            Patch(m-w*.84f,m+w*.84f,n+w*.46f,n-w*.46f,tone,kind,0,.42f,1,.76f);
            Patch(n-w*.46f,n+w*.46f,tip+w*.014f,tip-w*.014f,tone,kind,0,.76f,1,1);
        }

        void Verge(V p,int index)
        {
            float lush=.48f+.26f*Sin(p.x*1.27f+p.z*.8f)+.25f*Cos(1.9f*p.z);
            float height=Rand(.18f,.44f)*(.65f+lush);
            int green=Mix(0x76935e,0xc1aa66,.47f+.42f*Sin(p.x*.87f-p.z*.24f));
            int stems=9+(int)(lush*8);
            // Keep wind-blown blades and blossoms clear of the tuho stand.
            V atCourt=p-Tuho.Center;
            if(Math.Abs(atCourt.x)<2.12f && Math.Abs(atCourt.z)<.91f)
                p.z=Tuho.Center.z+(atCourt.z<0?-1:1)*(.91f+.27f*Math.Abs(atCourt.z));
            for(int k=0;k<stems;k++)
            {
                V d=Ring(k*2.39996f+index);
                V a=p+d*Rand(.02f,.258f);
                a.y=BankHeight(a)-.048f;
                float h=height*Rand(.55f,1.27f);
                Blade(a,d,h,Rand(.008f,.021f),Rand(.09f,.38f),Tint(green,Rand(.56f,1.18f)),Fabric.Sedge);
            }
            if(index%6!=0)return;
            p.y=BankHeight(p)-.04f;
            for(int j=0;j<4;j++)
            {
                V d=Ring(j*2.4f+p.x),width=V.Cross(d,Up)*.006f;
                V petal=p+d*Rand(.085f,.3f)+Up*Rand(.29f,.52f);
                Patch(p-width,p+width,petal+width*.58f,petal-width*.58f,0x86a852,Fabric.Sedge);
                material=Fabric.Blossom;
                for(int k=0;k<8;k++)
                {
                    V axis=Ring(k*.7854f+j);
                    V w=V.Cross(axis,Up)*.014f;
                    V tip=petal+axis*Rand(.036f,.055f)+Up*Rand(.007f,.024f);
                    Quad(petal,tip-axis*.02f+w,tip,tip-axis*.02f-w,index%12==0?0xffdea3:0xccc3de);
                }
                Tri(petal-Right*.011f,petal+North*.011f,petal+Right*.012f+Up*.008f,0xe39d34);
            }
        }

        void SilverGrass(V p)
        {
            // Bowed stems, alternating blades and seed heads bent by their own weight.
            for(int k=0;k<23;k++)
            {
                V d=Ring(k*2.39996f+p.x);
                V a=p+d*Rand(.015f,.45f);
                V w=V.Cross(Up,d);
                int col=Tint(k%4==0?0xb59655:0x8e9c52,Rand(.67f,1.06f));
                Blade(a,d,Rand(.97f,1.6f),Rand(.013f,.034f),Rand(.38f,.94f),col,Fabric.Reed);
                if(k%3!=0)continue;
                V mid=a+d*.083f+Up*.96f;
                V end=a+d*.38f+Up*Rand(1.5f,2.04f);
                V l=w*.011f;
                Patch(a-l,a+l,mid+l,mid-l,col,Fabric.Reed,0,0,1,.55f);
                Patch(mid-l,mid+l,end+l*.51f,end-l*.51f,0xbba470,Fabric.Reed,0,.55f,1,1);
                for(int j=0;j<15;j++)
                {
                    float f=j/15f;
                    V start=end+d*(.4f*f)+Up*(.42f*f-.22f*f*f);
                    V stop=end+d*(.4f*(f+1f/15))+Up*(.42f*(f+1f/15)-.22f*(f+1f/15)*(f+1f/15));
                    V bristle=Ring(j*2.4f+k);
                    V ear=stop+(d*.062f+Up*.10f+bristle*.065f)*(1-f*.74f);
                    V span=V.Cross(bristle,Up)*(.024f-.016f*f);
                    material=Fabric.Plume;
                    Quad(start-l*.48f,start+l*.48f,stop+l*.48f,stop-l*.48f,0xc8ad82);
                    Patch(start-span,start+span,ear+span*.08f,ear-span*.08f,Tint(0xf1dcc0,Rand(.7f,1.06f)),Fabric.Plume);
                }
            }
        }

        void RiverShrubs()
        {
            // Patchy colonies along the bends in the walking trail.
            for(int j=0;j<93;j++)
            {
                float z=Rand(-36,-12.3f);
                float x=2*Sin((z+10)*.26f)+(j%2==0?1:-1)*Rand(1.76f,3.96f);
                V a=new V(x,0,z);
                if(z>Riverbank.Bank(x)-.86f || Math.Abs(z+21-1.75f*Sin(x*.22f))<1.74f ||
                    (a-Riverbank.PracticeSpot).Length<4 || (a-Tuho.Center).Length<2.14f)continue;
                for(int k=0;k<4;k++)Verge(a+Ring(k*2.4f)*Rand(.06f,.43f),j+k);
            }
        }
    }
}
