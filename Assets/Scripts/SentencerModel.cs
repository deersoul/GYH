using UnityEngine;
using static UnityEngine.Mathf;
using P=UnityEngine.Vector3;

// The sentencer wears the instrument of punishment himself. A continuous iron
// gorget, broken seals and a blindfold carry the same motif down to the fetters.
internal sealed partial class RiverFigure
{
    const int Soot=0x151421,Iron=0x292c39,OldGold=0xaa7845,Oxide=0x784325,
        Brocade=0x691628,Pallor=0xbcb3ae,Fire=0x6cffff;
    enum SentenceJoint { Fixed, Head, Locks, Hem, Fist, Fingers, Fetters }
    void Joint(SentenceJoint joint){nod=(float)joint;}
    public Mesh BuildSentencer()
    {
        role=Apparition.Judge;
        Joint(SentenceJoint.Head);
        CondemnedFace();
        CrownOfOffice();
        Joint(SentenceJoint.Locks);
        AshLocks();
        Joint(SentenceJoint.Hem);
        SentenceSilk();
        Joint(SentenceJoint.Fixed);
        Cuirass();
        for(int s=-1;s<=1;s+=2)
        {
            Joint(s<0?SentenceJoint.Fist:SentenceJoint.Fingers);
            Gauntlet(s);
        }
        Joint(SentenceJoint.Fetters);
        Fetters();
        if(points.Count>65534)throw new System.InvalidOperationException("Sentencer vertex budget "+points.Count);
        return FinishMesh("형벌지기 · 봉인된 집행관");
    }
    void Fillet(System.Func<float,P> path,float r,int col,int steps=24,Finish f=Finish.Brass,int edges=5)
    {
        Sweep(path,(a,t)=>r,edges,steps,f,col);
    }
    void Link(P c,P x,P y,float r,int col,int n=14)
    {
        Fillet(t=>c+x*Cos(Tau*t)+y*Sin(Tau*t),r,col,n);
    }
    void CondemnedFace()
    {
        Surface(84,65,Finish.Skin,Pallor,(u,t)=>{
            float y=.3398f*(t-.5f),a=(u-.5f)*Tau,x=SkullRadius(y)*Sin(a);
            if(Cos(a)>0)return Visage(x,y);
            return new P(x,BrowHeight+y,.044f+.169f*Cos(a)*Sqrt(Clamp01(1-y*y/.0289f)));
        });
        for(int s=-1;s<=1;s+=2)
        {
            Ellipse(Visage(s*.014f,-.06f,.001f),.0056f,.0024f,.0027f,0x331b23,Finish.Thread,10);
            Surface(26,6,Finish.Thread,s<0?0x664a4d:0x402633,(u,t)=>{
                float x=u*2-1,h=1-x*x;
                return Visage(.045f*x,-.088f-.008f*x*x+s*h*(.0016f+t*.0075f)+(s>0?.0026f*Bell((Abs(x)-.21f)*8):0),
                    .001f+h*(.0019f+.003f*Sin(t*PI)));
            });
        }
        Surface(26,3,Finish.Thread,0x1a1019,(u,t)=>{
            float x=2*u-1;
            return Visage(.045f*x,-.088f-.008f*x*x+.003f*(2*t-1)*(1-x*x),.0025f);
        });
        // Folds track the nose bridge and wrap around the temples.
        P Wrap(float u,float v)
        {
            float a=(u-.5f)*PI,y=-.034f+.096f*v+.016f*Abs(Sin(a))+.005f*Sin(4*a+2*v);
            float x=SkullRadius(y)*Sin(a);
            return Visage(x,y)+Ring(a)*(.011f+.0017f*Sin(26*v+3*a)+.001f*Sin(51*v-5*a));
        }
        Surface(66,22,Finish.Cloth,0x201522,Wrap);
        Fillet(t=>Wrap(t,.024f),.0019f,OldGold,52);
        Fillet(t=>Wrap(t,.117f),.001f,Oxide,48);
        for(int s=-1;s<=1;s+=2)
        {
            for(int i=0;i<4;i++)
            {
                float u=.5f+s*(.087f+i*.047f);
                Fillet(t=>Wrap(u+s*.018f*Sin(PI*t),.21f+.42f*t),.00135f,OldGold,8);
            }
            Fillet(t=>Wrap(.5f+.046f*s*Sin(t*PI),.092f+.75f*t),.0028f,OldGold,16);
        }
        Ellipse(Wrap(.5f,.44f),.0055f,.015f,.005f,Fire,Finish.Ember,10);
    }
    void CrownOfOffice()
    {
        // Flared black silk crown, chased bronze ribs and a curved back comb.
        P Cap(float a,float h)
        {
            float r=.161f-.021f*Sin(h*PI)+.03f*h*h;
            return new P(Sin(a)*r,1.705f+h*(.305f-.053f*Cos(a))+.017f*Cos(a),.016f+Cos(a)*(r+.032f)-.089f*h*h);
        }
        Surface(48,14,Finish.Cloth,Soot,(u,v)=>Cap(u*Tau,v));
        Surface(46,4,Finish.Brass,Iron,(u,v)=>P.Lerp(Cap(u*Tau,1),new P(0,2.034f,-.075f),v));
        foreach(float h in new[]{0,.065f,.924f,1f})Fillet(t=>Cap(t*Tau,h),h==1?.008f:.004f,OldGold,48);
        for(int i=-5;i<=5;i++)
        {
            float a=i*.51f;
            Fillet(t=>Cap(a,t),.0039f,i%2==0?Oxide:OldGold,14);
        }
        for(int s=-1;s<=1;s+=2)
        {
            for(int k=0;k<3;k++)
            {
                float a=.18f+.118f*k;
                Fillet(t=>Cap(s*a*Sin(PI*t)*(.8f+.24f*t),.08f+(.5f+.136f*k)*t),.004f,OldGold,20);
            }
            // The two silk wings curl back like the ends of a magistrate's official hat.
            P Wing(float t,float v)
            {
                return new P(s*(.126f+.373f*t),1.744f+.148f*Pow(t,2.4f)+(.027f+.076f*Sin(PI*t))*(v-.5f),-.05f-.205f*t+.024f*Sin(v*PI));
            }
            Surface(23,7,Finish.Brass,Iron,Wing);
            for(int j=0;j<3;j++)Fillet(t=>Wing(t,j*.5f),.0035f,OldGold,23);
            P hook=Wing(.65f,0)+Z*.01f;
            Line(hook,hook-Y*.258f,.003f,.002f,OldGold);
            for(int j=0;j<4;j++)Ellipse(hook-Y*(.193f+.023f*j),.009f,.013f,.009f,j==2?Fire:OldGold,j==2?Finish.Ember:Finish.Brass,7);
            for(int j=0;j<5;j++)
            {
                P a=hook-Y*.265f;
                Lock(a,a-Y*.13f,a+new P(s*.04f,-.18f,-.035f),a+new P(s*(.05f+j*.008f),-.245f+j*.014f,-.081f+j*.025f),.01f,Brocade);
            }
            for(int i=0;i<3;i++)
            {
                P p=Cap(s*(.73f+i*.226f),0)+Z*.015f;
                float len=.166f+.064f*i;
                Line(p,p-Y*len,.0022f,.002f,OldGold);
                for(int j=0;j<6;j++)Ellipse(p-Y*(len*(j+1)/6),.0065f,.013f,.0065f,j%2==0?OldGold:0x8a2633,Finish.Brass,7);
                Ellipse(p-Y*(len+.024f),.008f,.022f,.008f,Fire,Finish.Ember,8);
            }
        }
        for(int j=-2;j<=2;j++)
        {
            float angle=j*.36f;
            Fillet(t=>Cap(angle+.165f*Sin(PI*t),.944f+.034f*Sin(PI*2*t)),.002f,Oxide,14);
        }
        Ellipse(Cap(0,.329f),.018f,.04f,.011f,0x8c222a,Finish.Brass,12);
        Ellipse(Cap(0,.329f)+Z*.012f,.006f,.023f,.004f,Fire,Finish.Ember,8);
    }
    void AshLocks()
    {
        Ellipse(new P(0,1.603f,-.035f),.145f,.176f,.131f,0x15101a,Finish.Hair,22);
        for(int s=-1;s<=1;s+=2)
        for(int i=0;i<30;i++)
        {
            float q=i/29f,flow=Range(.03f,.115f),length=Range(.35f,.63f)+.31f*q;
            P root=new P((.082f+.038f*Sin(PI*q))*s,1.706f,.096f-q*.201f);
            P end=new P(s*(.18f+flow+.17f*q),root.y-length,.225f-.738f*q+Range(-.042f,.05f));
            P a=new P(s*( .16f-.028f*q),1.56f,root.z+.023f);
            P b=new P(s*(.09f+flow),1.46f,end.z+.092f);
            int tone=i%7==0?0x4d4450:i%4==0?0x342d39:0x171421;
            Lock(root,a,b,end,.016f+Range(0,.016f),tone,.47f,14);
            if(i%2==0)Lock(root+Z*.015f,a+Z*.018f,b+Z*.014f,end+X*.019f,.0027f,0x978778,.7f,10);
            if(i<6)
            {
                P fly=new P(s*(.18f+i*.023f),1.291f+i*.011f,.313f-i*.008f);
                Lock(root,a+Z*.053f,b+Z*.134f,fly,.0046f,0x272031,.54f,14);
                Lock(root,a+Z*.063f,b+Z*.149f,fly+Y*.021f,.0018f,0x827572,.63f,12);
            }
        }
    }
    void SentenceSilk()
    {
        P Robe(float a,float t)
        {
            float r=.193f+.197f*t+.136f*t*t+(.012f+.036f*t)*Sin(a*19+2*t)+.018f*t*Sin(37*a-t);
            return new P(Sin(a)*r,1.025f-t*(.95f+.054f*Sin(a*11)+.045f*Sin(23*a)),r*.81f*Cos(a)-.144f*t*t);
        }
        Surface(120,16,Finish.Cloth,0x241d31,(u,t)=>Robe(u*Tau,t));
        for(int s=-1;s<=1;s+=2)
        {
            for(int j=0;j<8;j++)
            {
                float angle=.44f+j*.334f;
                float len=Range(.74f,1.13f);
                P Tail(float u,float v)
                {
                    float a=s*(angle+.055f*Sin(6*v+j)+(u-.5f)*(.43f-.135f*v));
                    float t=v*(len-.145f*Pow(u,4)+.05f*Sin(5*PI*u+j)*v*v);
                    return Robe(a,t)+Ring(a)*(.031f+v*.106f+.025f*Sin(u*PI));
                }
                Surface(11,13,Finish.Cloth,j%4==0?Brocade:j%2==0?0x372738:0x171928,Tail);
                if(j%2==0)Fillet(t=>Tail(.09f,t),.004f,OldGold,14);
            }
            // Trailing strips from the back of the cuirass.
            for(int i=0;i<6;i++)
            {
                float reach=Range(.64f,.93f),drop=Range(.75f,1.36f);
                Surface(6,15,Finish.Cloth,i%3==0?0x85212c:0x231927,(u,t)=>{
                    float x=.23f+(reach-.23f)*t+.086f*Sin(Tau*t+i);
                    return new P(s*(x+.134f*(u-.5f)*(1-t*t)),1.39f-drop*t+.045f*Sin(9*t+i),-.11f-.54f*t+.13f*Sin(i+t*5)+.036f*Sin(u*7));
                });
            }
        }
        P Apron(float u,float t)
        {
            float x=u*2-1;
            return new P(x*(.118f+.049f*t),.98f-t*(.85f-.12f*x*x),.217f+t*.186f-.039f*x*x+.009f*Sin(8*x+2*t));
        }
        Surface(26,18,Finish.Cloth,Brocade,Apron);
        foreach(float u in new[]{.02f,.076f,.924f,.98f})Fillet(t=>Apron(u,t),.0035f,OldGold,16);
        for(int i=0;i<3;i++)Fillet(t=>Apron(t,.94f+i*.03f),.0035f,OldGold,18);
        for(int i=0;i<3;i++)
        {
            float w=.105f+.106f*i;
            Fillet(t=>Apron(.5f+w*Sin(Tau*t),.647f+.225f*Cos(Tau*t)),.0032f,OldGold,30);
        }
    }
    void Cuirass()
    {
        Line(Y*1.316f,Y*1.598f,.141f,.096f,0x51404a,Finish.Skin,22);
        P Chest(float a,float t)
        {
            float w=.218f+.115f*Sin(PI*t*.72f)-.061f*Bell(t/.269f);
            return new P(w*Sin(a),.905f+.49f*t,(.173f+.046f*Sin(PI*t*.83f))*Cos(a));
        }
        Surface(48,12,Finish.Cloth,Brocade,(u,t)=>Chest(Tau*u,t));
        for(int j=0;j<6;j++)
        {
            float h=j*.143f;
            P Plate(float u,float t)
            {
                float a=Tau*(u-.5f);
                return Chest(a,h+.191f*t)+Ring(a)*(.031f-.019f*t)-Y*(.057f*Pow(Max(Cos(a),0),4));
            }
            Surface(48,4,Finish.Brass,j%2==0?Iron:0x272536,Plate);
            Fillet(t=>Plate(t,0),.0044f,OldGold,48);
            for(int i=-5;i<=5;i++)Ellipse(Plate(.5f+i*.039f,.29f),.007f,.007f,.007f,OldGold,Finish.Brass,6);
        }
        // Lacquered restraint rises around the nape, with a deep V opening.
        P Collar(float u,float h)
        {
            float a=Tau*(u-.5f),f=Cos(a);
            float r=.272f-.146f*h+.046f*Sin(PI*h);
            return new P(Sin(a)*r*1.31f,1.352f+.157f*h-.068f*Pow(Max(0,f),4),f*r-.016f);
        }
        Surface(60,12,Finish.Cloth,0x391625,Collar);
        // Four overlapping segments protect the neck under the chin.
        for(int band=0;band<4;band++)
        {
            P Gorget(float u,float v)
            {
                float a=(u-.5f)*Tau,y=(band+v)*.25f;
                return Ring(a)*(.159f-.046f*y+.009f*(1-v))+Y*(1.346f+.157f*y-.035f*Cos(a));
            }
            Surface(34,3,Finish.Brass,Iron,Gorget);
            Fillet(t=>Gorget(t,.97f),.0037f,band==3?OldGold:Oxide,34);
        }
        for(int j=0;j<3;j++)
        {
            float h=.24f+j*.123f;
            Fillet(t=>Collar(t,h+.037f*Sin(46*t)) + Ring((t-.5f)*Tau)*.002f,.002f,Oxide,48);
        }
        foreach(float h in new[]{0,.09f,.55f,.64f,.95f})Fillet(t=>Collar(t,h),.005f,h==.55f?Oxide:OldGold,56);
        for(int s=-1;s<=1;s+=2)
        {
            for(int j=0;j<4;j++)
            {
                P Scale(float u,float v)
                {
                    float a=(u-.5f)*3.82f;
                    float d=.182f+v*.087f+j*.012f;
                    return new P(s*(.245f+Cos(a)*d-.032f*j),1.431f-.07f*j-.098f*v+.113f*Cos(a)*Cos(a)*v*v,.91f*d*Sin(a)-.018f);
                }
                Surface(24,6,Finish.Brass,j==0?0x54414a:Iron,Scale);
                Fillet(t=>Scale(t,1),.008f,OldGold,24);
                Fillet(t=>Scale(t,.79f),.003f,Oxide,24);
                if(j==0)for(int i=0;i<9;i++)Ellipse(Scale(.08f+.105f*i,.585f),.011f,.011f,.011f,OldGold,Finish.Brass,7);
            }
            // Embossed pauldrons with a jade pin at the end of each rolled rim.
            for(int j=0;j<4;j++)
            {
                P a=new P(s*(.308f+j*.038f),1.393f-j*.009f,.196f-j*.019f);
                P b=a+new P(s*.055f,.162f-.018f*j,-.064f);
                Lock(a,b,a+new P(s*.089f,.083f,-.088f),a+new P(s*.103f,.121f-j*.016f,-.146f),.012f,Oxide,.46f,10);
            }
            P anchor=new P(s*.252f,1.349f,.208f);
            Link(anchor,X*.051f,Y*.057f,.012f,OldGold,20);
            Ellipse(anchor,.032f,.038f,.018f,0x832e26,Finish.Brass);
            for(int i=0;i<8;i++)
            {
                float t=i/8f;
                P p=new P(s*.25f*(1-t),1.103f+.227f*(1-t)*(1-t),.246f+.054f*Sin(PI*t));
                P across=new P(s,.11f+1.59f*(1-t),0).normalized;
                Link(p,across*.035f,(i%2==0?Z:P.Cross(across,Z))*.019f,.0068f,i%2==0?OldGold:0x896142,10);
            }
        }
        Ellipse(new P(0,1.126f,.268f),.059f,.085f,.027f,OldGold,Finish.Brass,16);
        Ellipse(new P(0,1.126f,.282f),.051f,.076f,.024f,Iron,Finish.Brass,16);
        Ellipse(new P(0,1.126f,.297f),.022f,.057f,.015f,Fire,Finish.Ember,14);
        Surface(40,6,Finish.Cloth,Brocade,(u,t)=>Ring(Tau*u)*(.24f+.006f*Sin(17*t))+Y*(.878f+.094f*t+.022f*Sin(Tau*u)));
        for(int j=0;j<2;j++)Fillet(t=>Ring(Tau*t)*.245f+Y*(.88f+.088f*j+.022f*Sin(Tau*t)),.006f,OldGold,40);
        Link(new P(0,.924f,.261f),X*.081f,Y*.05f,.013f,OldGold,24);
    }
    void Gauntlet(int s)
    {
        bool closed=s<0;
        P elbow=new P(.443f*s,1.007f,.033f),wrist=closed?new P(-.464f,.863f,.351f):new P(.563f,1.159f,.315f);
        P A(float t)=>Arc(new P(.287f*s,1.35f,0),new P(.38f*s,1.24f,-.014f),elbow+Y*.09f,elbow,t);
        Sweep(A,(a,t)=>.132f+.036f*Sin(PI*t)+.014f*Cos(9*a+4*t),26,13,Finish.Cloth,0x471929);
        Ellipse(elbow,.133f,.135f,.133f,Iron,Finish.Brass,16);
        P B(float t)=>P.Lerp(elbow,wrist,t);
        Sweep(B,(a,t)=>.12f-.059f*t+.007f*Sin(a*11),20,7,Finish.Cloth,0x321929);
        for(int i=0;i<4;i++)
        {
            float t=.076f+.213f*i,r=.134f-.061f*t;
            Line(B(t),B(t+.24f),r,r-.019f,i==3?Oxide:Iron,Finish.Brass,18);
            Line(B(t),B(t+.036f),r+.004f,r+.001f,OldGold,Finish.Brass,18);
        }
        P palm=closed?new P(-.464f,.84f,.416f):new P(.573f,1.203f,.382f);
        if(closed)Ellipse(palm,.068f,.064f,.064f,0x49343c,Finish.Cloth,14);
        else
        {
            // Tapered leather palm follows the wrist, widening at the metacarpals.
            Surface(22,12,Finish.Cloth,0x45303b,(u,t)=>{
                float a=Tau*u,h=.048f+.018f*Sin(PI*t*.81f);
                return palm+new P(h*Sin(a),-.067f+.126f*t,.039f*Cos(a)+.087f*t-.06f-.008f*Cos(a*2));
            });
            Ellipse(palm+new P(-.038f,-.012f,.014f),.031f,.047f,.024f,0x563e43,Finish.Cloth,12);
            Link(palm+new P(.006f,.007f,.035f),X*.031f,(Y+Z*.65f)*.032f,.004f,OldGold,18);
            Ellipse(palm+new P(.006f,.007f,.039f),.012f,.023f,.011f,Fire,Finish.Ember,12);
        }
        for(int i=0;i<4;i++)
        {
            float x=i-1.5f,dx=x*.028f,len=1-.076f*Abs(x)-.22f*Max(0,x-.64f);
            P root=palm+(closed?new P(-.042f,dx,.023f):new P(dx,.047f,.023f));
            P a=root+(closed?new P(-.012f,0,.083f):new P(.014f*x,.062f,.024f)*len);
            P b=root+(closed?new P(.062f,0,.086f):new P(.025f*x,.118f,.076f)*len);
            P end=root+(closed?new P(.08f,0,.031f):new P(.018f*x,.108f+.012f*Cos(i),.132f)*len);
            Sweep(t=>Arc(root,a,b,end,t),(ang,t)=>.016f*(1-.39f*t+.072f*Cos(14*t)),9,13,Finish.Skin,0xa79b99);
            P joint=Arc(root,a,b,end,.31f);
            Line(root,joint,.0175f,.015f,0x4c3642,Finish.Cloth,9);
            Line(joint,Arc(root,a,b,end,.37f),.0155f,.015f,OldGold,Finish.Brass,9);
            Line(end,end+(end-b)*.48f-Y*.012f,.0095f,.0006f,Iron,Finish.Brass);
        }
        P thumb=palm+new P(-s*.042f,-.018f,.012f);
        P tip=closed?thumb+new P(.006f,.067f,.082f):thumb+new P(-.062f,.041f,.107f);
        P bend=closed?thumb+new P(.064f,.012f,.062f):thumb+new P(-.066f,.002f,.023f);
        Sweep(t=>Arc(thumb,bend,tip-Y*.027f,tip,t),(a,t)=>.022f-.009f*t,9,12,Finish.Skin,0xa39691);
        Line(tip,tip+new P(.003f,.025f,.015f),.012f,.001f,Iron,Finish.Brass);
    }
    void Fetters()
    {
        for(int i=0;i<8;i++)
        {
            P center=new P(-.464f,.842f-i*.089f,.473f);
            Link(center,Y*.063f,(i%2==0?X:Z)*.038f,.0125f,i%3==0?OldGold:0x71717d,16);
        }
        P weight=new P(-.464f,.047f,.473f);
        Link(weight,X*.114f,Y*.114f,.029f,0x594952,28);
        Link(weight+Z*.023f,X*.118f,Y*.118f,.0065f,OldGold,28);
        for(int i=0;i<8;i++)
        {
            P dir=new P(Sin(i*PI/4),Cos(i*PI/4),0);
            Line(weight+dir*.128f,weight+dir*.19f,.023f,.001f,OldGold,Finish.Brass);
        }
    }
}
