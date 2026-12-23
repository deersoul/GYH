using System;

namespace GYH
{
    public sealed partial class Guide
    {
        public int GhostStart { get; private set; }
        public int GhostEnd { get; private set; }
        void Band(V pos,float r,float width,int color)
        {
            const int segments=56;
            for(int j=0;j<segments;j++)
            {
                V a=Ring(2*Pi*j/segments), b=Ring(2*Pi*(j+1)/segments);
                Quad(pos+a*r,pos+b*r,pos+b*(r+width),pos+a*(r+width),color);
            }
        }

        // Hidden effects keep a fixed vertex count so both renderers can reuse one mesh.
        void DrawBattle(Encounter fight)
        {
            material=Fabric.Effect;
            V hidden=Up*(-35);
            float t=fight.Time;
            bool warning=!fight.KeeperDuel && fight.State==ActionState.Warning;
            bool strike=!fight.KeeperDuel && fight.State==ActionState.Impact;
            float windup=warning ? 1-fight.Remaining/fight.WarningLength : 0;
            float splash=strike ? 1-fight.Remaining/.29f : 0;
            V area=warning || strike ? fight.Center+Up*.042f : hidden;
            int color=warning ? Mix(0xff4533,0xffce59,windup*windup) : 0x62e5ff;
            Band(area,Encounter.Radius-.095f,.095f,color);
            Band(area+Up*.009f,Math.Max(.01f,Encounter.Radius*(warning?windup:splash)),.048f,0xffdd97);
            for(int i=0;i<32;i++)
            {
                V dir=Ring(i*Pi/16);
                V a=area+dir*(Encounter.Radius-.13f);
                Tri(a,a-dir*.24f,a+V.Cross(dir,Up)*.105f,color);
            }
            // Break the crest into overlapping foam, curls and airborne droplets.
            material=Fabric.Wave;
            V origin=strike && !fight.Tiger?area:hidden;
            const int steps=192;
            for(int i=0;i<steps;i++)
            {
                V dir=Ring(i*2*Pi/steps), next=Ring((i+1)*2*Pi/steps);
                float r=.23f+2.54f*splash;
                float peak=Sin(splash*Pi);
                V front=origin+dir*r, other=origin+next*r;
                V crest=front+WaveOffset(i,dir,peak), end=other+WaveOffset((i+1)%steps,next,peak);
                Quad(front-dir*.26f,crest,end,other-next*.26f,0x639ab7);
                Quad(front+dir*.21f,crest,end,other+next*.21f,0x5689a4);
                Quad(crest,end,end+next*.055f+Up*(peak*.037f),crest+dir*.055f+Up*(peak*.037f),0xb8edf1);
                for(int j=0;j<3;j++)
                {
                    float a=i*54+j*7.41f;
                    V spot=crest+dir*(peak*.44f*Sin(a))+Up*peak*(.29f+.28f*Cos(a));
                    float width=.011f+.007f*Sin(a*13);
                    V across=V.Cross(dir,Up)*width;
                    Tri(spot-across,spot+across,spot+Up*width*2,0xc8fbff);
                }
            }

            GhostStart=Count;
            V p=fight.Spirit>0 && !fight.TigerHidden ? fight.Ghost:hidden;
            if(!LocalBody)DrawPreviewKeeper(fight,p,windup,t);
            GhostEnd=Count;
            if(fight.Flash>0)
                for(int i=GhostStart;i<GhostEnd;i++) Colors[i]=Mix(Colors[i],0xfff1bb,fight.Flash*4);
            DrawTalismans(fight,p,t,hidden);
        }
        // The lightweight OpenGL preview does not load Unity resources.
        void DrawPreviewKeeper(Encounter fight,V p,float windup,float t)
        {
            bool warning=fight.State==ActionState.Warning;
            V d=(fight.Player.Position-fight.Ghost).Unit;
            if(d.Length<.01f) d=North;
            V side=V.Cross(Up,d);
            V feet=p+Up*(.19f+.072f*Sin(t*2.9f)+windup*.26f);
            V chest=feet+Up*1.54f;
            Band(p+Up*.027f,.64f,.034f,0x3ed9de);
            material=Fabric.Spirit;
            for(int i=0;i<64;i++)
            {
                V a=Ring(i*Pi/32),b=Ring((i+1)*Pi/32);
                V low=feet+a*(.51f+.061f*Sin(i*1.57f+t))+Up*(.09f+.11f*Sin(t*4+i*.69f));
                V next=feet+b*(.51f+.061f*Sin((i+1)*1.57f+t))+Up*(.09f+.11f*Sin(t*4+(i+1)*.69f));
                V belt=feet+Up;
                Quad(low,next,belt+b*.29f,belt+a*.29f,0x77bdd4);
                Quad(belt+a*.29f,belt+b*.29f,chest+b*.287f,chest+a*.287f,0x95b5c6);
                Tri(low,next,(low+next)*.5f-Up*.22f+a*.084f,0x82f7f4);
                if(i%8==0)
                {
                    V last=belt+a*.23f;
                    for(int n=1;n<=10;n++)
                    {
                        V point=belt+a*(.23f+.092f*n)-Up*(.076f*n)+side*(.14f*Sin(n*.6f+t*4+i));
                        Quad(last,last+Up*.082f,point+Up*(.082f-n*.007f),point,0x73bdc9);
                        last=point;
                    }
                }
            }
            material=Fabric.Plain;
            Tube(feet+Up*.94f,feet+Up*1.07f,.315f,.303f,0x21405b,20);
            Oval(chest+Up*.22f,.176f,.267f,.18f,0x132438,18);
            V brim=chest+Up*.41f;
            Tube(brim,brim+Up*.058f,.68f,.212f,0x1d344b,36);
            Tube(brim+Up*.054f,brim+Up*.389f,.218f,.167f,0x122539,26);
            Tube(brim+Up*.385f,brim+Up*.397f,.172f,.169f,0x508097,26);
            Tube(brim-Up*.01f,brim,.68f,.68f,0x7baac5,36);
            for(int j=0;j<28;j++)
            {
                float angle=j*Pi/14;
                V e=side*Sin(angle)+d*Cos(angle);
                Tube(brim+e*.674f,brim+Up*.064f+e*.21f,.004f,.006f,0x578995,4);
                if(Cos(angle)>.68f) continue;
                V bead=brim+e*.66f-Up*(.49f+.16f*Sin(j*2.4f)) + side*(.072f*Sin(t*3+j*.48f));
                Tube(brim+e*.66f,bead,.004f,.004f,0x638798,4);
                Oval(bead,.013f,.024f,.013f,0x82f4ff,6,4);
            }
            for(int s=-1;s<=1;s+=2)
            {
                material=Fabric.Spirit;
                V sh=chest+side*(s*.26f)-Up*.087f;
                V hand=sh+side*(s*(.19f+.26f*windup))+d*.44f+Up*(-.5f+.81f*windup+.095f*s+.059f*Sin(t*2));
                V elbow=sh+side*(s*.24f)-Up*(.397f-.31f*windup)+d*.089f;
                Tube(sh,elbow,.126f,.167f,0xbde7eb,16);
                Oval(sh,.146f,.13f,.14f,0xadcdda);
                Oval(elbow,.168f,.177f,.17f,0xb6ceda);
                Tube(elbow,hand,.165f,.184f,0xa7d2df,16);
                for(int j=0;j<14;j++)
                {
                    float u=j/14f,v=(j+1)/14f;
                    V a=hand+(elbow-hand)*u+side*(s*.058f*Cos(j*1.5f));
                    V b=hand+(elbow-hand)*v+side*(s*.058f*Cos((j+1)*1.5f));
                    V left=a-Up*(.58f-.27f*u+.065f*Sin(j*2+t*3))-d*(.21f+.08f*Sin(t*3+u*4));
                    V right=b-Up*(.58f-.27f*v+.065f*Sin((j+1)*2+t*3))-d*(.21f+.08f*Sin(t*3+v*4));
                    Quad(a,b,right,left,0x9ad5e1);
                    Tri(left,right,(left+right)*.5f-Up*.137f,0x7fd1df);
                }
                hand+=d*.114f;
                Oval(hand,.076f,.107f,.093f,0x39617b);
                Tube(sh+d*.114f,chest+d*.311f-Up*.43f,.049f,.029f,0xe4fcff,8);
                Tube(sh+d*.12f,chest+d*.32f-Up*.45f,.026f,.021f,0x26374c,8);
                material=Fabric.Flame;
                Oval(chest+Up*.247f+d*.17f+side*(s*.064f),.022f,.011f,.018f,warning?0xff993c:0x8dffff);
                material=Fabric.Plain;
                if(s==1)
                {
                    V oar=(side*.64f-Up*(1.02f-windup*.92f)+d*.41f).Unit;
                    Tube(hand-oar*1.08f,hand+oar*1.14f,.029f,.035f,0x785f43,9);
                    Tube(hand+oar*.89f,hand+oar*1.46f,.057f,.095f,0x685748,6);
                }
                V ribbon=sh+side*(s*.27f);
                Tube(ribbon+Up*.45f,ribbon-Up*.37f,.014f,.012f,0x73aece,5);
            }
            material=Fabric.Flame;
            for(int i=0;i<3;i++)
            {
                V a=feet+Ring(i*2.094f+t)*1.11f+Up*(1.63f+.52f*Sin(t*2+i*3));
                Oval(a,.094f,.119f,.092f,0x84ffff);
                V last=a;
                for(int k=1;k<=9;k++)
                {
                    V v=a+Up*(.04f*k)+Right*(.077f*Sin(t*5-k*.62f)*k/9);
                    Tube(last,v,.108f-k*.01f,.096f-k*.01f,0x1193df,7);
                    last=v;
                }
            }
        }
        void DrawTalismans(Encounter fight,V p,float t,V hidden)
        {
            material=Fabric.Effect;
            for(int k=0;k<fight.Charms.Length;k++)
            {
                var charm=fight.Charms[k];
                V at=charm.Live && !fight.TigerHidden?(charm.Windup>0?Fingertip:charm.Point):hidden, along=charm.Direction;
                V across=V.Cross(along,Up).Unit;
                V edge=(across+Up*.56f).Unit;
                along=(along+Up*.39f).Unit;
                Quad(at-along*.26f-edge*.104f,at-along*.26f+edge*.104f,
                     at+along*.26f+edge*.104f,at+along*.26f-edge*.104f,0xffe375);
                for(int j=-1;j<2;j++)
                {
                    V mark=at+along*(j*.119f)+Up*.012f;
                    Tube(mark-edge*.059f,mark+edge*.059f,.019f,.019f,0xee4214,4);
                }
                for(int j=0;j<21;j++)
                {
                    V spark=at-charm.Direction*((charm.Windup>0?.003f:.063f)*j)+edge*(.089f*Sin(j*3+t*23))+Up*(.089f*Sin(7*j+t*19));
                    float r=.034f-j*.00133f;
                    Oval(spark,r,r,r,0xffb536,4,2);
                }
            }
            for(int j=0;j<18;j++)
            {
                V a=(fight.Flash>0?p:hidden)+Up*1.3f;
                V v=Ring(j*2.4f)+Up*Sin(82*j);
                Tri(a+v*(1-fight.Flash*3),a+v*(1.4f-fight.Flash*3),a+v*(1.1f-fight.Flash*3)+Up*.087f,Gold);
            }
        }
        static V WaveOffset(int i,V dir,float peak)
        {
            float h=.297f+.094f*Sin(i*.36f)+.046f*Sin(i*.79f)+.032f*Sin(i*2.19f);
            return (Up*h+dir*(.068f*Sin(i*.45f)+.026f*Sin(i*1.1f)))*peak;
        }
    }
}
