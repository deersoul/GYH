using UnityEngine;
using static UnityEngine.Mathf;
using P=UnityEngine.Vector3;

internal sealed partial class RiverFigure
{
    // One indexed mesh. UV.w labels the rigid and wind-driven parts for the apparition shader.
    const int Lacquer=0x141325, Midnight=0x201d37, Wine=0x7e1930, Gilt=0xce924b, Wisp=0x54eada;
    const int MantlePart=0, MaskPart=1, SleevePart=2, SkirtPart=3, PaperPart=4, HaloPart=5, HairPart=6;

    public Mesh BuildOblivion()
    {
        nod=MantlePart;
        MourningSilk();
        nod=HaloPart;
        Aureole();
        nod=MaskPart;
        Ellipse(new P(0,1.593f,.051f),.211f,.277f,.197f,0x100f1b,Finish.Hair,32);
        for(int s=-1;s<=1;s+=2)
        {
            nod=MaskPart;
            // Distinct pivots let the two porcelain shells peel away from the face.
            nod=s==1?7:8;
            Porcelain(s);
            nod=9;
            Surface(23,34,Finish.Skin,0x282137,(u,t)=>{
                P shell=Husk(s,u,t);
                return new P(shell.x*.88f,shell.y,.042f+shell.z*.764f);
            });
            P eye=new P(s*.071f,1.619f,.278f);
            Lock(eye-X*(s*.049f)-Y*.016f,eye,eye+X*(s*.019f)+Y*.012f,
                eye+X*(s*.061f)+Y*.034f,.012f,0xef5927);
            Ellipse(eye,.009f,.022f,.007f,0xffb458,Finish.Ember,9);
            nod=MaskPart;
            CrownAntler(s);
            nod=HairPart;
            FuneralLocks(s);
            nod=SleevePart;
            RitualSleeve(s);
        }
        nod=MantlePart;
        Reliquary();
        Debug.Log("GYH Oblivion mesh: "+points.Count+" vertices, "+indices.Count/3+" triangles");
        return FinishMesh("망각귀 · 지워진 이름");
    }

    // The two halves meet at an irregular fault. The chin recedes under a narrow nasal ridge.
    static P Husk(int s,float u,float t)
    {
        float a=u*1.83f;
        float h=Sqrt(Max(.0001f,4*t*(1-t)));
        float jaw=.67f+.33f*SmoothStep(0,1,Min(1,t*2.14f));
        float seam=.024f*Sin(12*t+.5f)+.011f*Sin(34*t)+.004f*Sin(99*t);
        float gap=.003f+.006f*Bell((t-.75f)*9)+.002f*Sin(43*t);
        float x=(seam*h+s*gap)*(1-u)+s*.194f*h*jaw*Sin(a);
        float d=Abs(x);
        float brow=Bell((t-.577f-d*.62f)*18);
        float socket=Bell((t-.484f-d*.53f)*13)*Bell((d-.093f)*18);
        float bridge=Bell(d*33)*(.042f*Bell((t-.405f)*6)+.022f*Bell((t-.355f)*20));
        float cheek=.022f*Bell((d-.112f)*21)*Bell((t-.391f)*10);
        float z=.144f+.173f*h*Cos(a)+(.018f*brow-.023f*socket+bridge+cheek+.012f*Bell((t-.22f)*12))*Cos(a);
        return new P(x,1.346f+t*.51f,z);
    }
    void Porcelain(int s)
    {
        Surface(34,68,Finish.Skin,0xe2d8c5,(u,t)=>Husk(s,u,t));
        Surface(3,68,Finish.Eye,0x181320,(u,t)=>Husk(s,0,t)-Z*(u*.039f));
        if(s>0)Surface(2,68,Finish.Ember,Wisp,(u,t)=>P.Lerp(Husk(-1,0,t),Husk(1,0,t),u)-Z*.008f);
        Sweep(t=>Husk(s,0,t)+Z*.001f,(a,t)=>.0024f+.0013f*Sin(31*t),5,68,Finish.Brass,0xc69853);
        Sweep(t=>Husk(s,.98f,t),(a,t)=>.006f,6,34,Finish.Brass,Gilt);
        // Hairline fractures run back out from the break, with a fork at the cheek.
        for(int j=0;j<4;j++)
        {
            float start=(j==0?.78f:j==1?.68f:j==2?.36f:.21f)+s*.036f;
            float incline=(j%2==0?1:-1)*(j<2?.134f:.169f);
            float span=j==2?.65f:j==0?.52f:.29f;
            P Crack(float t)=>Husk(s,span*t,start+incline*t+.017f*Sin(t*14)*Sin(PI*t)+.007f*Sin(t*48))+Z*.001f;
            Sweep(Crack,(a,t)=>.0027f*(1-.91f*t),4,23,Finish.Eye,0x473038);
            if(j%2==0)Sweep(t=>Husk(s,span*(.42f+.25f*t),start+incline*(.387f-.58f*t)+.006f*Sin(19*t))+Z*.0015f,
                (a,t)=>.0019f*(1-t),4,12,Finish.Brass,Gilt);
        }
        // A burnt-bronze brow comb with a stone set above each temple.
        Sweep(t=>Husk(s,.04f+.9f*t,.882f-.19f*t*t)+Z*.008f,(a,t)=>.012f*(1-.47f*t),6,27,Finish.Brass,Gilt);
        P pin=new P(s*.194f,1.657f,.183f);
        Ellipse(pin,.036f,.064f,.033f,Gilt,Finish.Brass,12);
        Ellipse(pin+Z*.023f,.024f,.044f,.023f,0x602036,Finish.Brass,10);
        for(int k=0;k<3;k++)
        {
            P p=pin+new P(s*(.013f+k*.014f),0,-k*.031f);
            P q=p+new P(s*.055f,-.199f-.046f*k,.022f);
            Line(p,q,.004f,.002f,0xb7793b,Finish.Brass,5);
            Ellipse(q,.012f,.015f,.012f,Gilt,Finish.Brass,7);
            Line(q-Y*.01f,q-Y*(.085f+.02f*k),.012f,.001f,k==1?Wisp:Wine,k==1?Finish.Ember:Finish.Thread,6);
        }
    }

    void CrownAntler(int s)
    {
        P Horn(float t)=>Arc(new P(s*.149f,1.721f,.012f),new P(s*.28f,1.954f,-.02f),
            new P(s*.62f,1.758f,-.149f),new P(s*.56f,2.131f,-.081f),t);
        float R(float t)=>.084f*Pow(Max(.001f,1-t),.83f);
        Sweep(Horn,(a,t)=>R(t)*(1+.077f*Cos(a*9+4*t)+.023f*Sin(88*t)),27,27,Finish.Timber,0x302738);
        for(int k=0;k<5;k++)
        {
            float start=k==0?.06f:k==1?.19f:k==2?.24f:k==3?.63f:.68f;
            float len=k==0?.091f:.019f;
            Sweep(t=>Horn(start+len*t),(a,t)=>R(start+len*t)*1.08f+.004f*Sin(t*PI),15,4,Finish.Brass,Gilt);
        }
        for(int k=0;k<2;k++)
        {
            float at=.28f+.21f*k;
            P root=Horn(at);
            P tip=new P(s*(.253f+k*.15f),2.072f-.052f*k,-.14f);
            P Spur(float t)=>Arc(root,root+new P(s*.081f,.081f,0),tip-Y*.11f-X*(s*.026f),tip,t);
            Sweep(Spur,(a,t)=>.046f*Pow(1-t,.94f)*(1+.062f*Sin(a*6)),12,14,Finish.Timber,0x372235);
            Sweep(t=>Spur(.17f+.061f*t),(a,t)=>.043f-.002f*t,12,3,Finish.Brass,Gilt);
        }
        Sweep(t=>Horn(.81f+.19f*t),(a,t)=>R(.81f+.19f*t)*1.17f,12,8,Finish.Brass,0xd2a768);
        for(int j=0;j<4;j++)
        {
            P root=new P(s*(.015f+j*.037f),1.799f-j*.012f,.237f-.017f*j);
            P tip=new P(s*(.038f+j*.061f),1.967f-j*.041f,.112f-.016f*j);
            Sweep(t=>P.Lerp(root,tip,t)+Z*(.03f*Sin(t*PI)),(a,t)=>(.029f+.009f*Sin(PI*t))*(1-t*t),7,10,Finish.Brass,j%2==0?Gilt:0x996140,.37f);
        }
    }

    void Aureole()
    {
        P Rim(float a,float r)=>new P(r*Sin(a),1.542f+r*Cos(a),-.232f);
        for(int j=0;j<12;j++)
        {
            float a=j*Tau/12;
            for(int k=0;k<2;k++)
                Sweep(t=>Rim(a+(t-.5f)*.479f,.513f+.025f*k),(v,t)=>k==0?.009f:.003f,6,10,Finish.Brass,k==0?Gilt:0xffcf78);
            P mid=Rim(a,.529f);
            Line(Rim(a,.494f),mid,.003f,.016f,Gilt,Finish.Brass,5);
            Line(mid,Rim(a,j%3==0?.614f:.567f),.016f,.001f,Gilt,Finish.Brass,5);
            Ellipse(Rim(a+PI/12,.518f),.009f,.009f,.009f,Wisp,Finish.Ember,6);
        }
    }

    void FuneralLocks(int s)
    {
        for(int j=0;j<18;j++)
        {
            float k=j/17f;
            P root=new P(s*(.12f+.07f*k),1.72f,.079f-.21f*k);
            P bend=new P(s*Range(.19f,.34f),1.36f,.12f-.45f*k);
            P end=new P(s*Range(.26f,.72f),Range(.09f,.88f),-.52f-k*.22f);
            Lock(root,bend,new P(s*(.15f+.49f*k),.91f,-.57f),end,Range(.018f,.054f),j%6==0?0x542038:0x161324,.37f,13);
        }
    }

    static P Pall(float a,float t,float offset=0)
    {
        float r=.202f+.149f*Bell((t-.154f)*7)+.245f*t*t+.103f*Sin(t*PI);
        r+=offset+(.019f+.023f*t)*Sin(14*a+4*t)+.013f*Sin(23*a-2*t);
        return new P(r*Sin(a),1.433f-1.24f*t,.716f*r*Cos(a)-.305f*t*t);
    }
    void MourningSilk()
    {
        Surface(92,24,Finish.Cloth,Midnight,(u,t)=>Pall(Tau*u,.78f*t));
        Ellipse(new P(0,1.365f,0),.311f,.131f,.208f,Lacquer,Finish.Cloth,24);
        for(int s=-1;s<=1;s+=2)
        {
            // Overlapping silk panels wrap the high collar.
            Surface(12,22,Finish.Straw,0x681e36,(u,t)=>{
                float x=s*(.198f-.304f*t+(.088f+.039f*t)*(u-.5f));
                return new P(x,1.423f-t*.495f,.216f+.136f*Sin(t*PI*.92f)+s*.017f-.054f*u*u*(1-t));
            });
            for(int j=0;j<4;j++)
            {
                float start=1.409f-j*.048f;
                Surface(22,6,Finish.Straw,j%2==0?0x242338:0x482437,(u,t)=>{
                    float a=(u-.49f)*3.17f;
                    return new P(s*(.262f+.056f*j+.102f*t+.034f*Cos(a)),start-.154f*t-.065f*Sin(a)*Sin(a)+.071f*t*t*Cos(a),
                        (.207f+.027f*t)*Sin(a)-.024f);
                });
            }
        }
        nod=SkirtPart;
        for(int j=0;j<24;j++)
        {
            float a=j*Tau/24,twist=Range(.12f,.48f),len=Range(.89f,1.136f);
            Surface(7,17,Finish.Cloth,j%4==0?0x39203a:j%3==0?0x1a1e32:0x252039,(u,t)=>{
                float b=a+(u-.5f)*.39f*(1-t*t*t)+twist*t*t;
                float v=.492f+t*(len-.492f)+.053f*Sin(4*u+7*a)*t*t*t;
                return Pall(b,v,.027f+.046f*t+Sin(u*PI)*.032f)+X*(.119f*t*t*Sin(a+6*t));
            });
        }
        for(int s=-1;s<=1;s+=2)
        {
            Surface(12,28,Finish.Straw,Wine,(u,t)=>{
                float w=(u-.5f)*(.122f+.06f*t);
                return new P(s*(.219f+w+.051f*Sin(t*9)+.296f*t*t),1.34f-1.139f*t+.082f*t*t*u,
                    .154f+.21f*Sin(PI*t)-.68f*t*t*t+.026f*Sin(u*6+t*10)+.144f*Sin(PI*Min(1,t*2.54f)));
            });
            for(int j=0;j<14;j++)
            {
                float a=s*Range(.26f,2.92f),len=Range(.94f,1.206f);
                Surface(3,14,Finish.Hair,j%4==0?0x822137:0x111222,(u,t)=>{
                    float b=a+.1f*(u-.5f)*(1-t*t)+s*.39f*t*t;
                    return Pall(b,.31f+t*(len-.31f),.039f+.142f*t)+new P(.167f*Sin(8*t+j)*t*t,0,-.21f*t*t);
                });
            }
        }
    }

    void Reliquary()
    {
        for(int j=0;j<2;j++)
        {
            P Chain(float a)=>new P(.391f*Sin(a),1.351f-(.267f+.096f*j)*Cos(a),(.438f+.021f*j)*Cos(a));
            Sweep(t=>Chain((t-.5f)*2.83f),(a,t)=>.0045f,5,30,Finish.Brass,Gilt);
            for(int k=-9;k<=9;k++)
            {
                P p=Chain(k*.148f);
                float r=k%3==0?.023f:.017f;
                Ellipse(p,r,r,r,k%3==0?Gilt:0x281b2e,Finish.Brass,8);
                if(j==0 || k==0 || k%3!=0)continue;
                Line(p,p-Y*.052f,.003f,.003f,Gilt,Finish.Brass,4);
                Ellipse(p-Y*.074f,.012f,.026f,.012f,0x907342,Finish.Brass,7);
            }
        }
        P center=new P(0,.99f,.478f);
        for(int j=0;j<10;j++)
        {
            float a=j*Tau/10;
            P d=new P(Sin(a),Cos(a),0);
            Sweep(t=>center+d*(.031f+t*(j%5==0?.107f:.074f))-Z*(.019f*t),(b,t)=>.006f+.014f*Sin(PI*t),6,6,Finish.Brass,Gilt,.62f);
        }
        Ellipse(center,.07f,.08f,.036f,0x9c6336,Finish.Brass,16);
        Ellipse(center+Z*.029f,.042f,.059f,.023f,0x25888c,Finish.Ember,12);
        Ellipse(center+Z*.046f,.018f,.039f,.009f,Wisp,Finish.Ember,10);
        for(int k=0;k<12;k++)
        {
            float a=k*Tau/12;
            P p=center+new P(Sin(a)*.051f,Cos(a)*.062f,.028f);
            Ellipse(p,.008f,.008f,.008f,0xffd581,Finish.Brass,6);
        }
        Line(center-Y*.096f,center-Y*.184f,.005f,.013f,Gilt,Finish.Brass);
        nod=PaperPart;
        for(int i=-3;i<=3;i++)
        {
            P a=center-Y*.185f+X*(i*.007f);
            Lock(a,a-Y*.083f,a-Y*.21f+X*.04f,a-Y*(.302f-.019f*Abs(i))+X*(i*.019f)-Z*.081f,.012f,0xa32c37);
        }
    }

    void RitualSleeve(int s)
    {
        P shoulder=new P(s*.271f,1.269f,-.017f);
        P elbow=new P(s*.643f,.79f,.071f);
        P wrist=new P(s*.696f,1.183f+s*.043f,.395f);
        P axis=(wrist-elbow).normalized;
        P edge=P.Cross(axis,X).normalized;
        Sweep(t=>P.Lerp(shoulder,elbow,t),(a,t)=>(.166f+.037f*Sin(PI*t))*(1+.099f*Sin(9*a+t*3)),26,12,Finish.Cloth,Midnight);
        // A wide hanging sleeve with an embroidered double facing and a dark inner lining.
        P Cuff(float u,float t)
        {
            float a=u*Tau;
            float r=.147f+.045f*t+.024f*Sin(a*7+3*t);
            float y=r*Sin(a);
            return P.Lerp(elbow,wrist-axis*.054f,t)+X*(r*Cos(a))+edge*(y-.182f*Pow(Max(0,-Sin(a)),2))
                -Y*(.155f*(1-t)) -axis*(.046f*Sin(3*a)*t);
        }
        Surface(36,14,Finish.Cloth,0x35233c,(u,t)=>Cuff(u,t*.791f));
        Surface(36,6,Finish.Straw,0x71192c,(u,t)=>Cuff(u,.79f+.21f*t));
        Surface(36,5,Finish.Cloth,0x0c0c18,(u,t)=>P.Lerp(Cuff(u,1),wrist-axis*.17f,t));
        Sweep(t=>P.Lerp(wrist-axis*.21f,wrist+axis*.027f,t),(a,t)=>.068f+.039f*(1-t)+.005f*Sin(a*10),18,7,Finish.Straw,0x201a2b);
        for(int i=0;i<2;i++)
        {
            P ring=wrist+axis*(i*.035f-.012f);
            Line(ring,ring+axis*.016f,.075f-i*.006f,.076f-i*.006f,Gilt,Finish.Brass,16);
        }
        GhostHand(s,wrist);
        nod=PaperPart;
        for(int j=0;j<6;j++)
        {
            P start=Cuff(.69f+j*.035f,1);
            float len=Range(.336f,.734f);
            int pigment=j%3==0?0xc79e68:j%3==1?0x9b2133:0x19152a;
            Surface(5,14,j%3==0?Finish.Thread:Finish.Hair,pigment,(u,t)=>{
                float w=(u-.5f)*(j%3==0?.073f:.048f*(1-t*t));
                return start+new P(w+s*(t*(.115f+j*.021f)+.047f*Sin(t*6+j)*t),
                    -len*t+.019f*t*t*Sin(9*u),.056f*Sin(t*8+j)*t-.215f*t*t+.043f+w*Sin(6*t));
            });
        }
    }

    void GhostHand(int s,P wrist)
    {
        // The knuckles form a shallow arc. Nails curl back towards the palm.
        P along=new P(s*.17f,.88f,.43f).normalized;
        P span=new P(s*.86f,-.35f,.58f).normalized;
        P palm=P.Cross(span,along).normalized*s;
        span=P.Cross(along,palm).normalized*s;
        P Local(float x,float y,float z)=>wrist+span*x+along*y+palm*z;
        Surface(20,11,Finish.Eye,0x61596b,(u,t)=>{
            float a=Tau*u;
            float width=.053f+.032f*Sin(PI*t*.78f)-.014f*t*t*t;
            return Local(Cos(a)*width,.183f*t,Sin(a)*(.052f-.026f*t)+.011f*Cos(a*2)*t);
        });
        Surface(20,5,Finish.Eye,0x61596b,(u,t)=>{
            float a=Tau*u;
            return Local(Cos(a)*.0594f*(1-t),.183f+.012f*Sin(PI*t),(.026f*Sin(a)+.011f*Cos(a*2))*(1-t));
        });
        for(int j=0;j<5;j++)
        {
            bool thumb=j==4;
            float f=j-1.5f,x=f*.038f;
            float y=.163f-.008f*f*f;
            float len=j==0?.165f:j==1?.187f:j==2?.161f:.123f;
            P baseP=thumb?Local(-.042f,.075f,.018f):Local(x,y,.003f);
            P knuckle=thumb?Local(-.106f,.132f,.052f):Local(x*1.36f,y+len*.59f,.008f+.013f*j);
            P joint=thumb?Local(-.132f,.202f,.132f):Local(x*1.48f,y+len*(.968f-.064f*j),.068f+.024f*j);
            P end=thumb?Local(-.102f,.254f,.179f):Local(x*1.32f,y+len*(1.009f-.114f*j),.122f+.025f*j);
            P nail=end+(end-joint)*.71f-along*.052f-span*(x*.28f);
            float r=thumb?.024f:.0185f-.001f*j;
            P Finger(float t)
            {
                if(t<.5f)return Arc(baseP,(baseP+knuckle)*.5f,knuckle-(joint-baseP)*.12f,knuckle,t*2);
                if(t<.79f)return Arc(knuckle,knuckle+(joint-baseP)*.084f,joint-(end-knuckle)*.17f,joint,(t-.5f)/.29f);
                return Arc(joint,joint+(end-knuckle)*.123f,P.Lerp(joint,end,.74f),end,(t-.79f)/.21f);
            }
            Sweep(Finger,(a,t)=>r*(1.22f-.68f*t+.18f*Bell((t-.5f)*16)+.11f*Bell((t-.79f)*19)),9,17,Finish.Eye,0x615369,.94f);
            Ellipse(baseP,r*1.24f,r*1.32f,r*1.23f,0x63556a,Finish.Eye,8);
            if(!thumb)Sweep(t=>P.Lerp(Local(x*.44f,.028f,.044f),baseP+palm*r,t),
                (a,t)=>.003f+.004f*Sin(t*PI),5,5,Finish.Eye,0x756580);
            Sweep(t=>Arc(end-(end-joint)*.24f,end+(end-joint)*.45f,nail+along*.023f,nail,t),
                (a,t)=>r*.86f*(1-t*t),7,7,Finish.Brass,0xb19b78,.52f);
            if(j==1 || thumb)Line(P.Lerp(baseP,knuckle,.38f),P.Lerp(baseP,knuckle,.49f),r*1.19f,r*1.19f,Gilt,Finish.Brass,10);
        }
    }
}
