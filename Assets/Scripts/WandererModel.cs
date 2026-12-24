using UnityEngine;
using static UnityEngine.Mathf;
using P=UnityEngine.Vector3;

internal sealed partial class RiverFigure
{
    // UV.w selects the pivot in Wanderer.shader. All five spirits share this mesh.
    public Mesh BuildWanderer(bool dream=false)
    {
        Shroud();
        if(!dream){FareToken();MourningVeil();}
        for(int side=-1;side<=1;side+=2)
        {
            nod=2*side;
            LostSleeve(side);
        }
        nod=1;
        Face(true);
        DrownedHair(dream);
        var mesh=FinishMesh("떠도는 망자");
        // Include reaching hands and the cloth trailing behind the hips.
        mesh.bounds=new Bounds(new P(0,.83f,.12f),new P(1.8f,2.32f,2.4f));
        return mesh;
    }

    static P Linen(float a,float y,float gap=0)
    {
        float down=Clamp01(1-y);
        float pleat=a+.088f*Sin(y*5+a*3)+down*.17f;
        float fold=(.55f*Sin(pleat*13)+.33f*Sin(pleat*23+y*3)+.24f*Sin(pleat*34-y*4));
        float waist=Bell((y-1.027f)/.14f);
        float neck=SmoothStep(0,1,InverseLerp(1.299f,1.404f,y));
        float r=.167f+.061f*down-.046f*waist+.019f*Bell((y-.83f)/.14f);
        r+=fold*(.009f+.026f*down)+.006f*Sin(65*y+4*a)*waist;
        float w=Lerp(r+.031f*Bell((y-1.3f)/.08f),.052f,neck);
        float depth=Lerp(.74f*r,.064f,neck);
        return new P((w+gap)*Sin(a),y,(depth+gap)*Cos(a)-.31f*down*down+.031f*neck);
    }

    void Shroud()
    {
        const int hemp=0xb9b7a7;
        Surface(88,34,Finish.Cloth,hemp,(u,t)=>{
            float a=Tau*(u-.5f);
            float hem=.105f+.065f*Sin(8*a)+.061f*Cos(17*a);
            return Linen(a,Lerp(hem,1.414f,t));
        });
        // Overlapping, uneven gores follow the same folds all the way from the belt.
        for(int j=0;j<24;j++)
        {
            float a=j*Tau/24,tip=Range(-.18f,.065f),bias=Range(-.12f,.12f);
            Surface(5,16,Finish.Straw,j%3==1?0x93958f:0xb7b7ad,(u,t)=>{
                float y=Lerp(1.046f,tip+Abs(u-.37f)*.27f+.045f*Sin(18*u+j),t);
                float b=a+(u-.5f)*.36f*(1-.8f*t*t*t)+bias*t;
                return Linen(b,y,.003f+.013f*Sin(PI*u)+.036f*t*t);
            });
        }
        Ellipse(new P(0,1.425f,.037f),.056f,.104f,.065f,Skin,Finish.Skin);
        for(int s=-1;s<=1;s+=2)
        {
            // Crossed lapels, with a raised strip of lighter lining.
            P Lapel(float u,float t)
            {
                float a=s*(1.22f-2.26f*t+(u-.5f)*.45f);
                return Linen(a,1.403f-.361f*t+.024f*(u-.5f),.011f+.005f*s+.005f*Sin(u*PI));
            }
            Surface(6,17,Finish.Cloth,0x8f9086,Lapel);
            Surface(2,17,Finish.Cloth,0xe2dac5,(u,t)=>Lapel(.05f+.19f*u,t)+Z*.002f);
        }
        Surface(48,9,Finish.Thread,0x4c3432,(u,t)=>{
            float a=Tau*u;
            return Linen(a,1.005f+.086f*t+.018f*Sin(a+t*1.5f),.018f+.004f*Sin(17*t+a*4));
        });
        // A pair of faded funeral ties hangs from the left of the knot.
        P knot=Linen(.68f,1.061f,.028f);
        Ellipse(knot,.032f,.022f,.025f,0x583734,Finish.Thread);
        for(int s=-1;s<=1;s+=2)
            Surface(5,14,Finish.Straw,0x683c36,(u,t)=>{
                float y=1.058f-(.49f+.103f*s)*t-.03f*t*Sin(u*11);
                return Linen(.68f+(u-.5f)*.238f+s*t*.39f+.13f*Sin(t*6),y,.036f+.011f*Sin(u*5+t*11));
            });
    }

    void FareToken()
    {
        P center=Y*1.137f+Z*.177f;
        for(int s=-1;s<=1;s+=2)
            Sweep(t=>Arc(new P(s*.068f,1.416f,.024f),new P(s*.105f,1.35f,.178f),
                new P(s*.028f,1.215f,.166f),center+Y*.039f,t),(a,t)=>.0028f,5,13,Finish.Thread,0x482722);
        const float radius=.044f;
        P Radial(float a)=>X*Sin(a)+Y*Cos(a);
        Surface(40,6,Finish.Brass,0xa47946,(u,t)=>{
            P dir=Radial(u*Tau);
            float hole=.014f/Max(Abs(dir.x),Abs(dir.y));
            return center+dir*Lerp(hole,radius,t)+Z*(.003f*Cos(t*Tau));
        });
        Sweep(t=>center+Radial(t*Tau)*radius,(a,t)=>.0025f,5,32,Finish.Brass,0xd2a461);
        for(int j=0;j<4;j++)
        {
            P dir=Radial(j*PI*.5f),side=P.Cross(dir,Z);
            P p=center+dir*.028f;
            Line(p-.008f*dir,p+.008f*dir,.0017f,.0017f,Gold,Finish.Brass);
            Line(p-.005f*side,p+.005f*side,.0014f,.0014f,Gold,Finish.Brass);
        }
    }

    void MourningVeil()
    {
        for(int s=-1;s<=1;s+=2)
        {
            for(int k=0;k<11;k++)
            {
                float a=s*(.67f+k*.187f);
                float len=Range(.56f,1.03f);
                Surface(3,9,Finish.Cloth,k%3==0?0x49535d:0x9da9a8,(u,t)=>{
                    float angle=a+(u-.5f)*.146f*(1-.82f*t);
                    float r=.185f+.102f*Sin(t*PI)+.113f*t+.023f*Sin(k+7*t);
                    return new P(Sin(angle)*r,1.36f-.113f*Abs(Sin(a))-t*len,Cos(angle)*r-.29f*t*t);
                });
            }
            for(int j=0;j<12;j++)
            {
                float t=(j+.3f)/12;
                P bead=Arc(new P(s*.068f,1.416f,.024f),new P(s*.105f,1.35f,.178f),
                    new P(s*.028f,1.215f,.166f),Y*1.176f+Z*.177f,t);
                Ellipse(bead,.007f,.009f,.007f,j%4==0?0xd6a062:0x913333,Finish.Brass,7);
            }
            P knot=Y*1.092f+Z*.19f;
            Lock(knot,knot+new P(.035f*s,-.07f,.01f),knot+new P(-.019f*s,-.13f,.02f),
                knot+new P(.04f*s,-.21f,.028f),.008f,0x7c191e);
        }
    }

    void LostSleeve(int s)
    {
        P shoulder=new P(s*.136f,1.311f,0);
        P elbow=new P(s*.236f,1.032f,.008f);
        P wrist=new P(s*.267f,.826f,.208f);
        P Arm(float t)=>Arc(shoulder,new P(s*.22f,1.246f,-.022f),elbow-Y*.07f,wrist,t);
        // The underside of each sleeve sags away from the forearm and frays at the cuff.
        P Sleeve(float a,float t)
        {
            float ridge=Sin(a*9+4*t)+.57f*Sin(17*a-5*t);
            float r=.085f+.012f*Sin(PI*t)-.028f*t+.009f*ridge;
            float sag=Pow(.5f-.5f*Cos(a),2)*SmoothStep(0,1,t)*(.223f+.025f*ridge);
            P across=Z*Cos(t*.8f)+Y*Sin(t*.8f);
            return Arm(t)+(X*Sin(a)+across*Cos(a))*r-(Y+Z*.6f)*sag;
        }
        Surface(32,20,Finish.Cloth,0xb8b6ab,(u,t)=>Sleeve(u*Tau,t));
        Surface(32,3,Finish.Cloth,0x858377,(u,t)=>P.Lerp(Sleeve(u*Tau,1),wrist,t*.45f)-Z*.013f*t);
        for(int j=0;j<9;j++)
        {
            float a=1.98f+j*.29f,len=Range(.075f,.285f);
            Surface(3,8,Finish.Straw,0x9b9f98,(u,t)=>{
                float b=a+.42f*(u-.5f)*(1-t*t);
                return Sleeve(b,1)-Y*(t*len)-Z*(t*t*.137f)+X*(.019f*t*Sin(j+t*6));
            });
        }

        P down=new P(.04f*s,-.85f,.52f).normalized;
        P span=new P(.82f*s,.30f,.45f).normalized;
        P inward=P.Cross(down,span)*s;
        P basePalm=wrist-.068f*down;
        Surface(14,11,Finish.Skin,Skin,(u,t)=>{
            float a=Tau*u;
            float w=.031f-.005f*Bell((t-.4f)/.21f)+.012f*Bell((t-.83f)/.2f);
            return basePalm+.158f*t*down+w*Sin(a)*span+(.026f-.011f*t)*Cos(a)*inward;
        });
        for(int j=0;j<5;j++)
        {
            bool thumb=j==4;
            float shift=thumb?-1.3f:j-1.5f;
            P start=wrist+down*(thumb?.023f:.081f)+shift*.019f*span;
            float length=thumb?.075f:.099f-.014f*Abs(j-1);
            P reach=thumb?(.58f*down-.89f*span):down+shift*.13f*span;
            P bend=inward*(thumb?.04f:.029f+.009f*j);
            P tip=start+length*reach+bend;
            P joint=tip-inward*.034f+down*.004f;
            Sweep(t=>Arc(start,start+reach*.045f,joint,tip,t),(a,t)=>
                (thumb?.012f:.0096f)*(1-.43f*t+.1f*Bell((t-.52f)/.107f)),7,8,Finish.Skin,Skin);
            Line(tip-.009f*inward,tip+.015f*inward-.008f*down,.0058f,.0008f,0x292927,Finish.Eye,6);
        }
    }

    void DrownedHair(bool dream)
    {
        // Sheets split into tapered wet locks. The crown stays rooted when the head turns.
        for(int j=0;j<83;j++)
        {
            bool wispy=j>=40;
            float angle=wispy?Range(-PI,PI):(j+.34f)*Tau/40;
            float length=(dream?Range(.96f,1.39f):Range(.47f,.85f))+.064f*Cos(7*angle);
            float width=wispy?Range(.009f,.034f):Range(.17f,.277f);
            float drift=Range(-.19f,.19f),lift=wispy?Range(.014f,.037f):Range(0,.008f);
            Surface(wispy?2:5,18,Finish.Hair,j%3==0?0x1b1a1d:0x101218,(u,t)=>{
                float fall=Max(0,(t-.28f)/.72f);
                float a=angle+(u-.5f)*width*(1-.987f*fall*fall)+fall*drift+.064f*Sin(t*8+angle*4);
                float arc=Min(t/.28f,1)*PI*.5f;
                float r=Sin(arc)*(1+lift*7+.037f*Sin(u*5+angle));
                float y=1.532f+(.159f+lift)*Cos(arc)-length*fall;
                float front=SmoothStep(0,1,InverseLerp(-.33f,.45f,Cos(a)));
                float over=SmoothStep(0,1,InverseLerp(1.487f,1.27f,y));
                float x=r*Sin(a)*(.111f+.061f*over)+fall*.032f*Sin(a*5+t*10);
                // Split the wet locks below the chin to reveal the token through the veil.
                float split=Clamp(Sin(angle)*15,-1,1);
                x+=front*over*split*(wispy?.031f:.079f);
                if(!dream && (!wispy || j%8!=0))
                    x+=front*split*.056f*SmoothStep(0,1,InverseLerp(1.631f,1.514f,y))*(1-.74f*over);
                if(wispy)x+=.047f*fall*Sin(t*12+angle);
                float z=.038f+r*Cos(a)*.155f+over*(.144f*front-.074f)+fall*.055f*Sin(a*7);
                return new P(x,y,z);
            });
        }
    }
}
