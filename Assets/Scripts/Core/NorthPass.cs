using System;

namespace GYH
{
    public sealed partial class Ferry
    {
        void NorthPass()
        {
            var post=MistVale.Checkpoint;
            // Continue the valley behind the sentries so the path disappears into fog.
            for(int k=3;k<17;k++)Meadow(new V(k,0,-126),new V(k+1,0,-126),new V(0,0,-144));
            for(int j=0;j<24;j++)
            {
                float z=-149+j;
                float half=MistVale.PassWidth(z)+.26f;
                V p=new V(post.x,.012f,z);
                float w=half-.14f+.09f*Sin(j*4);
                material=Fabric.Granite;
                for(int i=0;i<4;i++)
                {
                    float x=(i-1.5f)*w*.5f;
                    Oval(p+Right*x+North*Rand(-.12f,.12f),w*.29f,.031f,Rand(.45f,.69f),j%3==0?0x796f63:0x6e6760,8,3);
                }
                for(int sign=-1;sign<=1;sign+=2)
                {
                    V b=p+Right*(sign*(half+.46f));
                    material=Fabric.Granite;
                    Oval(b,.6f,Rand(.38f,1.02f),.86f,0x364645,8,4);
                    if(j>2)
                    {
                        Bamboo(b+Right*(sign*.73f),Rand(6,11),j+sign*32+242,true);
                        Bamboo(b+Right*(sign*1.94f)+North*.28f,Rand(7,12),j+sign*32+356,false);
                    }
                    for(int m=0;m<3;m++)Grass(b-Right*(sign*.69f)+North*(m*.32f),j*4+m);
                    if(j==3 || j==9 || j==14 || j==19)
                    {
                        var a=b-Right*(sign*.36f);
                        material=Fabric.Wood;
                        Tube(a,a+Up*2.68f,.085f,.066f,0x5e3529);
                        Tube(a+Up*2.5f+Right*(sign*.26f),a+Up*2.5f-Right*(sign*.75f),.062f,.06f,0x915a35);
                        a-=Right*(sign*.49f);
                        Tube(a+Up*2.5f,a+Up*2.18f,.015f,.015f,0x442323);
                        Lamp(a+Up*1.94f,.51f);
                    }
                }
            }
            for(int sign=-1;sign<=1;sign+=2)
            {
                var pillar=post+Right*(sign*1.78f)+North*1.2f;
                material=Fabric.Wood;
                Tube(pillar,pillar+Up*3.86f,.155f,.122f,0x923d28,14);
                material=Fabric.Granite;
                Box(pillar+Up*.25f,.51f,.5f,.51f,0x77777a);
                material=Fabric.Metal;
                for(int i=0;i<4;i++)Tube(pillar+Up*(2.75f+.3f*i),pillar+Up*(2.82f+.3f*i),.144f,.144f,0xc69247,12);
            }
            material=Fabric.Wood;
            Box(post+North*1.2f+Up*3.03f,4.72f,.19f,.22f,0x913728);
            for(int i=-10;i<=10;i++)
            {
                V a=post+North*1.2f+Up*3.08f+Right*(i*.176f);
                Tube(a,a+Up*.47f,.028f,.028f,0xab452e);
            }
            Box(post+North*1.2f+Up*3.52f,5.21f,.21f,.32f,0xb64123);
            Box(post+North*1.2f+Up*3.66f,5.42f,.1f,.4f,0x302730);
        }
    }

    // Negative Z faces the village. Smoothly tapered rings form a tailored jacket and jaw.
    public sealed class PassAgent : Shapes
    {
        void Cut(int c,params V[] levels)
        {
            for(int row=1;row<levels.Length;row++)
            {
                V a=levels[row-1],b=levels[row];
                for(int i=0;i<24;i++)
                {
                    float u=i*Pi/12,v=(i+1)*Pi/12;
                    Quad(new V(a.x*Sin(u),a.y,a.z*Cos(u)),new V(a.x*Sin(v),a.y,a.z*Cos(v)),
                        new V(b.x*Sin(v),b.y,b.z*Cos(v)),new V(b.x*Sin(u),b.y,b.z*Cos(u)),Tint(c,.93f+.065f*Sin(u)));
                }
            }
        }
        public PassAgent(bool folded)
        {
            int wool=folded?0x252a37:0x273344,skin=folded?0xe3a477:0xf3b990;
            material=Fabric.ChildSilk;
            Oval(Up*.007f,.53f,.012f,.29f,0x161824,18,3);
            for(int k=-1;k<=1;k+=2)
            {
                V ankle=new V(k*.202f,.104f,0),knee=new V(k*.161f,.517f,0);
                Oval(ankle-North*.066f,.088f,.075f,.185f,0x161622,14,6);
                Oval(ankle-North*.16f-Up*.034f,.09f,.046f,.122f,0x252837,14,5);
                Tube(ankle,knee,.092f,.108f,wool,16);
                Tube(knee,new V(k*.102f,1.018f,0),.108f,.129f,wool,16);
                Tube(ankle-North*.092f,knee-North*.108f,.005f,.003f,0x394355);
            }
            Cut(wool,new V(.257f,.862f,.165f),new V(.217f,1.131f,.149f),new V(.265f,1.397f,.176f),
                new V(.285f,1.496f,.143f),new V(.124f,1.554f,.103f));
            Tube(Up*1.507f,Up*1.697f,.086f,.079f,skin,16);
            Tri(new V(-.14f,1.542f,-.111f),new V(.14f,1.542f,-.111f),new V(0,1.176f,-.185f),0xf8f4e8);
            Tube(Up*1.504f,Up*1.57f,.123f,.113f,0xfffaf1,20);
            int tie=folded?0x6e2025:0x0f1423;
            Tube(new V(0,1.494f,-.157f),new V(0,1.21f,-.195f),.018f,.037f,tie);
            Oval(new V(0,1.499f,-.158f),.033f,.031f,.021f,tie);
            for(int k=-1;k<=1;k+=2)
            {
                V collar=new V(k*.098f,1.566f,-.096f),tip=new V(k*.126f,1.429f,-.175f);
                Tri(collar,tip,new V(0,1.523f,-.156f),0xf4eee7);
                V lapel=new V(k*.184f,1.407f,-.146f);
                Tri(collar,new V(k*.222f,1.485f,-.113f),tip,0x445061);
                Quad(collar,lapel,new V(-k*.012f,1.125f,-.181f),new V(k*.076f,1.365f,-.19f),0x374050);
                V shoulder=new V(k*.268f,1.407f,0),elbow=new V(k*.31f,1.107f,-.117f);
                V wrist=folded?new V(-k*.133f,1.215f+k*.068f,-.271f):new V(k*.086f,.93f,-.247f);
                V dir=(wrist-elbow).Unit;
                Oval(shoulder,.112f,.105f,.133f,wool,14,6);
                Tube(shoulder,elbow,.118f,.09f,wool,16);
                Oval(elbow,.091f,.095f,.102f,wool,12,6);
                Tube(elbow,wrist,.094f,.069f,Tint(wool,1.18f),16);
                Tube(wrist,wrist+dir*.024f,.064f,.061f,0xf8f2e5,14);
                V hand=wrist+dir*.085f+North*(folded?.023f:k*.032f);
                Oval(hand,.078f,.056f,.048f,skin,12,6);
                for(int i=0;i<4;i++)
                {
                    V start=hand+Up*(.032f-i*.021f);
                    Tube(start,start+dir*(.088f-.008f*i)+North*.027f,.014f,.01f,skin);
                }
            }
            material=Fabric.ChildSilk;
            Cut(skin,new V(.012f,1.595f,.025f),new V(.088f,1.623f,.105f),new V(.122f,1.713f,.135f),
                new V(.129f,1.825f,.132f),new V(.09f,1.894f,.094f));
            Oval(new V(0,1.72f,-.132f),.023f,.043f,.024f,skin);
            Tube(new V(-.041f,1.676f,-.129f),new V(.041f,1.676f,-.129f),.004f,.004f,0x693831);
            Oval(Up*1.846f+North*.023f,.143f,folded?.089f:.118f,.145f,0x161420,24,9);
            for(int k=-1;k<=1;k+=2)
            {
                Oval(new V(k*.126f,1.732f,0),.025f,.048f,.032f,skin,12,6);
                Oval(new V(k*.119f,1.813f,.028f),.023f,.064f,.088f,0x171621,12,6);
                V eye=new V(k*.061f,1.762f,-.135f);
                Oval(eye,.062f,.041f,.018f,0x9b754c,16,7);
                Oval(eye-North*.004f,.059f,.038f,.02f,0x090d18,18,8);
                Tube(eye+new V(-.028f,.016f,-.02f),eye+new V(.018f,.022f,-.018f),.003f,.001f,0x9ab7c4);
                Tube(eye+Right*(k*.048f),new V(k*.136f,1.765f,0),.009f,.006f,0x1a1518);
                for(int i=0;i<6;i++)
                {
                    V p=new V(k*(.015f+i*.021f),1.891f-i*.004f,-.07f);
                    Tube(p,p+new V(folded?.024f:-.049f,-.048f,-.064f+i*.009f),.043f,.013f,0x201c28);
                }
            }
            Tube(new V(-.024f,1.773f,-.149f),new V(.024f,1.773f,-.149f),.007f,.007f,0x181621);
            Oval(new V(.145f,1.744f,-.012f),.016f,.023f,.02f,0x1e232c);
            Tube(new V(.146f,1.738f,-.012f),new V(.093f,1.579f,.072f),.004f,.004f,0xbeaa89);
        }
    }
}
