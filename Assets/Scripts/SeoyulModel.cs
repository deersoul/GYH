using UnityEngine;
using static UnityEngine.Mathf;
using P=UnityEngine.Vector3;

internal sealed partial class RiverFigure
{
    const int Onyx=0x121626,BlueSilk=0x253247,Pearl=0xd5dce0,Jade=0x50c5b3;
    public Mesh BuildSeoyul()
    {
        CourtDress();
        CloudEmbroidery();
        nod=1;
        CourtFace();
        HorsehairHat();
        return FinishMesh("저승사자 서율");
    }

    // Sections run from the underside of the jaw to the crown in 10 mm
    // increments, measured from the eye line. The last two values are the
    // depths at the temple and at the front midline.
    static readonly P[] scribeProfile={
        new P(.2f,112,112),new P(24,85,140),new P(36.4f,66,150),new P(45,52,153),
        new P(52.4f,46,154),new P(58.3f,42,155),new P(64,41,156),new P(68,40,156),
        new P(71,40,154),new P(74,40,152),new P(77,40,151),new P(79,40,150),
        new P(80,40,149),new P(80,40,149),new P(80.5f,40,150),new P(82,40,152),
        new P(84,40,154),new P(85,40,154),new P(86,40,153),new P(87,40,151),
        new P(87,40,148),new P(86,40,144),new P(84,40,139),new P(81,40,132),
        new P(76,40,124),new P(69,40,115),new P(55,40,100),new P(37,40,80),new P(1,40,41)
    };

    static P ScribeSection(float y)
    {
        float t=Clamp(13+y*.1f,0,28);
        // Parameterize the chin cap radially so the lower pole is round even in profile.
        if(t<1)
        {
            float r=Sqrt(t);
            return new P(r*(24+r-t),112-r*(31-4*r),112+r*(29-r));
        }
        int k=Min(27,(int)t);
        P b=scribeProfile[k],c=scribeProfile[k+1];
        P m=(c-scribeProfile[Max(0,k-1)])*.5f,n=(scribeProfile[Min(28,k+2)]-b)*.5f;
        t-=k;
        return b+t*(m+t*(3*(c-b)-2*m-n+t*(2*(b-c)+m+n)));
    }

    static float Plane(float x,float y,float w,float h)
    {
        x/=w;y/=h;
        return Exp(-x*x-y*y);
    }

    // Height and half-width along the nose, sampled from the glabella
    // down to the philtrum. Coordinates are millimetres from the eye line.
    static readonly Vector2[] nasalSections={
        new Vector2(0,19),new Vector2(.45f,18),new Vector2(1.8f,17),new Vector2(3.3f,16),
        new Vector2(4.25f,14),new Vector2(4.82f,12),new Vector2(5.35f,10.7f),new Vector2(6.2f,9.7f),
        new Vector2(7.65f,9.4f),new Vector2(9.6f,9.25f),new Vector2(11.85f,9.45f),new Vector2(14.1f,9.75f),
        new Vector2(16.35f,10.2f),new Vector2(18.4f,10.44f),new Vector2(20.1f,10.66f),new Vector2(22.58f,10.97f),
        new Vector2(22.97f,11.1f),new Vector2(18.46f,9.8f),new Vector2(8.45f,6.2f),new Vector2(2.65f,5.8f),
        new Vector2(.35f,6.1f),new Vector2(0,7)
    };

    static float ScribeNose(float d,float y)
    {
        if(y>=40 || y<=-65 || d>=55)return 0;
        float v=(40-y)*.2f;
        int last=nasalSections.Length-1,i=Min((int)v,last-1);
        float t=v-i;
        Vector2 b=nasalSections[i],c=nasalSections[i+1];
        Vector2 m=(c-nasalSections[Max(0,i-1)])*.5f,n=(nasalSections[Min(last,i+2)]-b)*.5f;
        Vector2 profile=b+t*(m+t*(3*(c-b)-2*m-n+t*(2*(b-c)+m+n)));

        // A slightly flattened dorsum rolls away into the inner cheek.
        float u=d/profile.y;
        float ridge=profile.x*Bell(u)*(1+.21f*u*u*Bell((y+16)/25));
        float flank=1.48f*Plane(d-9.45f,y+26,8.5f,14);
        float ala=8.9f*Plane(d-13.1f,y+44.3f,6.7f,6.93f);
        float sill=Plane(d-9.8f,y+48.3f-(d-9)*.2f,4.3f,2.45f);
        float crease=Plane(d-19.1f+(y+44)*.12f,y+44,2.2f,5.1f);
        return ridge+flank+ala-2.95f*sill-1.42f*crease;
    }

    static float ScribePlanes(float x,float y)
    {
        float d=Abs(x);
        // Cradle the globe under the orbital ridge. Compensate for the curve
        // of the skull so both corneas face ahead, rather than outwards.
        float lid=y-.09f*(d-34);
        float arch=5.15f*Plane(d-30,y-16-(d-34)*.12f,24,11)
            +2.2f*Plane(d-13,y-13-(d-13)*.45f,11.7f,10.4f)
            -7.35f*Plane(d-34,lid,24,13.8f)
            +(6.29f+.31f*(d-34))*Plane(d-34,lid,14.4f,8.5f)
            +1.51f*Plane(d-36,lid+8,17,4.7f);
        // Let the fold below the tear duct run out diagonally towards the cheek.
        float trough=y+5.3f+(d-16)*.42f;
        arch+=.97f*Plane(d-21,y+14,11.7f,10.1f)
            -1.21f*Plane(d-23,trough,10.8f,3.8f)
            -1.39f*Plane(d-16,y+2,5.8f,5.2f);
        float cheek=4.46f*Plane(d-49,y+21,24,19)+2.94f*Plane(d-30,y+27,20,17)
            -2.45f*Plane(d-53,y+52,20,23)-3.25f*Plane(d-69,y-13,10,23)
            -.86f*Plane(d-21+(y+45)*.46f,y+53,5,15);
        float bridge=ScribeNose(d,y);
        // Sculpt the philtrum, lip volumes and under-lip hollow as one surface.
        float seam=y+70.8f+.46f*Bell(d/4)-.25f*Bell((d-8)/6.7f)
            +.18f*Bell((d-18)/7)-.35f*Bell((d-28)/7.6f)-x*.012f;
        float mouth=3.55f*Plane(d,y+65,28,20)+1.04f*Plane(d-5,y+57,3.1f,7.6f)
            +2.9f*Plane(d,seam-2.6f,20,3.7f)+3.58f*Plane(d,seam+4.5f,18.7f,4.3f)
            -1.1f*Plane(d,seam,22,1.41f)-1.93f*Plane(d-26.5f,seam,4.3f,3.8f)
            -3.1f*Plane(d,y+82,18,4.5f)+3.25f*Plane(d,y+95,22,10.8f);
        return arch+cheek+bridge+mouth;
    }

    static P ScribeHead(float a,float y)
    {
        P r=ScribeSection(y);
        float sn=Sin(a),c=Cos(a),x=r.x*sn;
        // A broad cheek plane turns into the mandible further back than the mouth.
        float z=c>=0?r.y+(r.z-r.y)*c*(1+.124f*sn*sn)+ScribePlanes(x,y)*c:
            r.y+c*r.x*1.29f;
        float under=Clamp01((124-z)/148);
        float chin=Max(0,-y-74);
        float rise=chin*chin*.0052f+.65f*Max(0,-y-44)*under*under*(3-2*under);
        // Taper the mandibular angle smoothly into the cheek and under the ear.
        x*=1-.024f*Bell((y+48)/29)+.004f*Sin(a)*Bell((y+61)/35);
        return new P(x,1518+y+rise,z)*.001f;
    }

    // Sweep from the lower lip, around the underside of the mandible, then
    // down the throat. Keeping these rings in the same strip as the face
    // lets normals and head motion flow through the jaw into the collar.
    // (half-width, side height, side depth) paired with (front height,
    // front depth, nape depth). Measurements are in millimetres.
    static readonly P[] jawSide={
        new P(63,1458,41),new P(59,1452,41),new P(55,1446,41),
        new P(51.7f,1440,41),new P(49.2f,1434,41),new P(47.3f,1427,40),
        new P(46.7f,1419,39),new P(46.6f,1410,38),new P(46.5f,1400,37),
        new P(46.5f,1388,36),new P(47,1372,35),new P(49,1351,34),
        new P(53,1331,33),new P(61,1309,32),new P(69,1286,32)
    };
    static readonly P[] jawDepth={
        new P(1448,157,-40),new P(1438,155,-36),new P(1428,155,-32),
        new P(1419,154,-29),new P(1412,149,-26),new P(1410,140,-24),
        new P(1412,127,-22),new P(1413,113,-21),new P(1408,101,-20),
        new P(1395,95,-20),new P(1374,92,-21),new P(1351,93,-23),
        new P(1331,95,-26),new P(1309,98,-29),new P(1286,102,-32)
    };

    static P Through(P[] path,float k)
    {
        int last=path.Length-1,i=Min((int)k,last-1);
        float t=k-i;
        P b=path[i],c=path[i+1];
        P m=.5f*(c-path[Max(0,i-1)]),n=.5f*(path[Min(last,i+2)]-b);
        return b+t*(m+t*(3*(c-b)-2*m-n+t*(2*(b-c)+m+n)));
    }

    static P ScribeJaw(float a,float k)
    {
        P side=Through(jawSide,k),depth=Through(jawDepth,k);
        float c=Cos(a),s=Sin(a),front=Max(0,c);
        float taper=.25f*Bell((k-5.3f)/2.45f);
        float x=s*side.x*(1-taper*front*front);
        float y=Lerp(side.y,depth.x,front*front)-Min(0,c)*7;
        float z=side.z+c*(c>0?(depth.y-side.z)*(1+.124f*s*s):side.z-depth.z);
        if(k<5)
        {
            P head=ScribeHead(a,-70-k*10)*1000;
            // Fade the lip detail into the chin independently of the angle
            // below the ear. The two regions turn at different heights.
            float blend=SmoothStep(0,1,k/3.65f);
            float cheek=SmoothStep(0,1,k/2.7f);
            x=Lerp(head.x,x,cheek);
            float lip=SmoothStep(0,1,(front-.33f)/.57f);
            y=Lerp(head.y,y,Lerp(SmoothStep(0,1,k/2.9f),blend,lip));
            z=Lerp(head.z,z,Lerp(cheek,blend,lip));
        }
        float neck=SmoothStep(0,1,(k-3)/4);
        float tendon=Bell((Abs(a)-1.39f+.133f*(k-7))/.24f)*neck;
        x+=s*3.35f*tendon;
        z+=front*3.6f*tendon+2.15f*Plane(x,y-1365,12,9);
        return new P(x,y,z)*.001f;
    }

    // Smooth across the mandibular angle, where the spacing of the rings
    // changes rapidly. Preserve lip relief and the profile of the chin.
    static P ScribeContour(float a,float k)
    {
        P Section(float row)=>row<0?ScribeHead(a,-70-row*10):ScribeJaw(a,row);
        P p=Section(k);
        float w=SmoothStep(0,1,(Abs(a)-.24f)/.91f)
            *SmoothStep(0,1,(k+2)/2)*(1-SmoothStep(0,1,(k-4)/4));
        if(w<=0)return p;
        P pair1=Section(k-1)+Section(k+1);
        P pair2=Section(k-2)+Section(k+2);
        P pair3=Section(k-3)+Section(k+3);
        return P.Lerp(p,(6*p+5*pair1+3*pair2+pair3)/24,w);
    }

    void CourtFace()
    {
        const int skin=0xefd0bb;
        // Concentrate samples at the eyelids, nose, and lips, leaving the
        // back of the skull under the hair at a lower resolution.
        Surface(156,132,Finish.Skin,skin,(u,t)=>{
            float f=2*u-1;
            float a=Abs(f)<.75f?1.36f*f/.75f:Sign(f)*Lerp(1.36f,PI,(Abs(f)-.75f)*4);
            float row=t*132;
            if(row<41)return ScribeContour(a,14*(1-row/41));
            float y=row<110?-70+110*(row-41)/69:40+110*(row-110)/22;
            // Extra samples at the two moving creases without another mesh.
            y-=1.5f*Sin((y+70)*PI/11)*Bell((y+70)/10)+1.9f*Sin(y*PI/15)*Bell(y/14);
            return y< -50?ScribeContour(a,(-70-y)*.1f):ScribeHead(a,y);
        });
        for(int s=-1;s<=1;s+=2)ScribeEar(s,skin);
        ScribeHair();
    }

    void ScribeEar(int s,int skin)
    {
        // Ear-local coordinates: u towards the cheek, v towards the temple.
        // The helix curls over the scapha, while the inner ridge forks above
        // the concha. Roll the outer edge back into the skull behind the lobe.
        int first=points.Count;
        Surface(42,22,Finish.Skin,skin,(angle,r)=>{
            float a=angle*Tau,v=Cos(a)*r,u=Sin(a)*r;
            float roll=Bell((r-.822f)/.119f)*SmoothStep(0,1,(v+.92f)/.58f);
            float bowl=Plane(u-.1f,v+.135f,.48f,.37f);
            float inner=Bell((u+.41f-.28f*v*v)/.166f)*Bell((v-.035f)/.535f);
            float fork=Bell((v-.27f-.43f*u)/.105f)*Bell((u+.12f)/.35f);
            float tragus=Plane(u-.51f,v+.145f,.172f,.222f);
            float lobe=Plane(u-.015f,v+.723f,.51f,.30f);
            float relief=5.25f*roll*(1-.67f*SmoothStep(0,1,(u-.49f)/.32f))+4.35f*inner+3.9f*fork+5.65f*tragus+3.16f*lobe
                -2.68f*bowl-1.31f*Bell((r-.635f)/.12f);
            float back=SmoothStep(0,1,(r-.885f)/.115f);
            float root=SmoothStep(0,1,(u-.57f)/.45f);
            float x=83.1f-4.8f*u+3.1f*v+relief-18*back-4.4f*root;
            float z=39+u*(17.5f+3.25f*v)-5.6f*v+relief*.27f+5*root;
            return new P(s*x,1491+31*v,z)*.001f;
        });
        // Bake the recessed folds into vertex colours, independent of which
        // side of the face is lit by the lantern.
        for(int i=first;i<points.Count;i++)
        {
            float a=uv[i].x*Tau,r=uv[i].y,u=Sin(a)*r,v=Cos(a)*r;
            float hollow=Plane(u-.095f,v+.14f,.39f,.315f);
            float groove=Bell((r-.63f)/.125f)*SmoothStep(0,1,(v+.75f)/.58f);
            float canal=Plane(u-.23f,v+.138f,.17f,.158f);
            float shade=Clamp01(.39f*hollow+.29f*groove+.52f*canal);
            tint[i]=Color32.Lerp(Hue(0xf4c7af),Hue(0x602e2b),shade);
        }
    }

    void ScribeHair()
    {
        // Fitted hairline under the gat. A swept side part leaves the gaze clear.
        P Scalp(float a,float t)
        {
            float f=Abs(a);
            float temple=SmoothStep(0,1,(f-.65f)/.83f);
            float start=76-15*f-60*temple-6*Bell((a-.35f)/.42f)
                -41*Bell((f-1.24f)/.16f)-65*SmoothStep(0,1,(f-1.45f)/.87f);
            float y=Lerp(Max(start,-95),147,t);
            float pad=Lerp(-1.5f,3.4f,SmoothStep(0,1,t*10))+6.2f*Sin(PI*t);
            P skull=y< -50?ScribeContour(a,(-70-y)*.1f):ScribeHead(a,y);
            return skull+Ring(a)*(.001f*pad);
        }
        Surface(104,24,Finish.Hair,0x161622,(u,t)=>Scalp((u-.5f)*Tau,t));
        for(int s=-1;s<=1;s+=2)
        {
            for(int j=0;j<26;j++)
            {
                float f=j/25f;
                float root=-.32f+s*(.02f+.18f*f);
                float arc=1.255f+.264f*f+.014f*Sin(j*1.43f);
                // Broad ribbons carry a narrow sheen. Tapered tips tuck behind the ears.
                Surface(5,21,Finish.Hair,j%4==0?0x282434:0x191823,(u,t)=>{
                    float a=Lerp(root,s*arc,t)+s*(u-.5f)*.108f*(1-.985f*t*t*t);
                    float h=SmoothStep(0,1,t);
                    float y=Lerp(107+19*f,-32+64*f+4*Sin(2*j),h)+15*Sin(PI*t);
                    float wave=Sin(PI*t);
                    float depth=2+wave*(5.1f+4*Sin(f*6)+.93f*Sin(PI*u)+1.5f*Sin(f*29));
                    float tuck=SmoothStep(0,1,(1-t)*6)*SmoothStep(0,1,t*9);
                    return ScribeHead(a,y)+Ring(a)*(.001f*Lerp(-2.1f,depth,tuck));
                });
            }
            // Wisps fall across the forehead from a common part. Vary the
            // arc as well as its end so they do not read as parallel lines.
            for(int j=0;j<17;j++)
            {
                float f=j/16f;
                float spread=f+.052f*Sin(2.3f*j);
                float reach=s<0?.91f:1;
                float tip=s*(.036f+spread*.039f)*reach;
                Lock(new P(-.021f,1.623f,.128f),
                    new P(s*(.038f+spread*.016f),1.585f+.026f*spread,.167f),
                    new P(s*(.061f+spread*.019f),1.562f+.007f*Sin(3*f),.161f-.026f*f),
                    new P(tip,1.534f-.033f*spread+.009f*Sin(j*2.57f),.151f-.036f*f),
                    j<3?.00051f:.0022f+.0013f*Sin(2.2f*j),j%3==0?0x25212a:0x15141c,.5f,13);
            }
            for(int j=0;j<14;j++)
            {
                float f=j/13f;
                Lock(new P(-.023f,1.619f,.137f),new P(s*(.05f+f*.022f),1.597f,.178f),
                    new P(s*(.062f+.024f*f),1.555f,.159f-f*.035f),
                    new P(s*(.053f+.022f*f),1.506f+.029f*f-.015f*Sin(4*j),.149f-f*.037f),
                    .00054f+.00044f*f,0x211d23,.62f,15);
            }
            for(int j=0;j<12;j++)
            {
                float f=j/11f;
                Lock(new P(s*.069f,1.587f,.122f),new P(s*.092f,1.548f,.113f),
                    new P(s*(.081f+.007f*f),1.498f,.105f-f*.032f),
                    new P(s*(.074f+.007f*f),1.478f-f*.02f+.01f*Sin(2.37f*j),.092f-f*.027f+.005f*Sin(j*3)),
                    .00175f,0x181724,.61f,14);
            }
        }
    }

    void HorsehairHat()
    {
        P Brim(float a,float t)
        {
            float r=.1f+.292f*t;
            return new P(Sin(a)*r,1.621f+.018f*t*t+.009f*Cos(a*2)*t,.039f+Cos(a)*r);
        }
        Surface(76,12,Finish.Straw,0x12172a,(u,t)=>Brim(u*Tau,t));
        Surface(64,16,Finish.Cloth,0x101525,(u,t)=>Y*(1.611f+.233f*t)+Z*.04f+Ring(u*Tau)*(.136f-.038f*t));
        for(int i=0;i<32;i++)
        {
            float a=Tau*i/32;
            P start=Y*1.654f+Z*.04f+Ring(a)*.134f;
            P end=Y*1.7f+Z*.04f+Ring(a+Tau/32)*.126f;
            Line(start,end,.0013f,.0007f,0xa08351,Finish.Thread);
            Line(end,Y*1.654f+Z*.04f+Ring(a+Tau/16)*.134f,.0012f,.001f,0x597782,Finish.Thread);
            if(i%4==0)Ellipse(end,.005f,.006f,.005f,Gold,Finish.Brass,7);
        }
        Sweep(t=>Brim(t*Tau,.965f)-Y*.002f,(a,t)=>.0017f,5,88,Finish.Brass,0xbb9551);
        for(int j=0;j<13;j++)
        {
            float a=(j-6)*.255f;
            Ellipse(Brim(a,.985f),.004f,.003f,.004f,Gold,Finish.Brass,6);
        }
        Ellipse(Y*1.844f+Z*.04f,.099f,.006f,.099f,Onyx,Finish.Cloth,28);
        for(int j=0;j<4;j++)
        {
            float r=j==0?.393f:j==1?.137f:j==2?.132f:.099f;
            float y=j==0?1.63f:j==1?1.637f:j==2?1.663f:1.842f;
            Sweep(t=>j==0?Brim(t*Tau,1):Y*y+Z*.04f+Ring(Tau*t)*r,(a,t)=>j==0?.004f:.0025f,6,72,Finish.Thread,j==0?0x424b60:0xae915f);
        }
        for(int s=-1;s<=1;s+=2)
        {
            P Cord(float t)=>Arc(new P(s*.136f,1.623f,.091f),new P(s*.163f,1.31f,.105f),
                new P(s*.144f,1.18f,.194f),new P(s*.107f,1.055f,.153f),t);
            Sweep(Cord,(a,t)=>.002f,5,22,Finish.Thread,Gold);
            for(int k=0;k<20;k++)Ellipse(Cord((k+.5f)/20),.009f,.013f,.009f,k%6==1?Gold:k%6==2?Jade:0x282338,Finish.Brass,7);
            P clasp=Cord(.29f);
            Ellipse(clasp,.012f,.019f,.013f,0xcba867,Finish.Brass,9);
            Ellipse(clasp+Z*.011f,.008f,.014f,.006f,0x249a9f,Finish.Brass,9);
            P p=Cord(1);
            Ellipse(p,.013f,.023f,.012f,Jade,Finish.Brass);
            Line(p,p-Y*.119f,.007f,.015f,0x722c34,Finish.Thread);
        }
    }

    void CloudEmbroidery()
    {
        // Mirrored cloud collars taper into the crossing lapels.
        for(int side=-1;side<=1;side+=2)
        {
            int s=side;
            P Seam(float t)=>Arc(new P(s*.103f,1.352f,.119f),new P(s*.208f,1.365f,.116f),
                new P(s*.24f,1.313f,.129f),new P(s*.293f,1.257f,.101f),t);
            for(int k=0;k<2;k++)
                Sweep(t=>Seam(t)-Y*(.037f*k),(a,t)=>.0022f,5,19,Finish.Thread,k==0?Gold:0x529e9b);
            for(int k=0;k<5;k++)
            {
                P root=Seam((k+.5f)/5)-Y*.017f;
                Sweep(t=>root+new P(s*Cos(Tau*t)*.017f,Sin(Tau*t)*.013f,.004f)*(1-.6f*t),
                    (a,t)=>.0016f,4,13,Finish.Thread,0xd2ac68);
            }
        }
    }

    void CourtDress()
    {
        Surface(76,43,Finish.Cloth,BlueSilk,(u,t)=>{
            float a=(u-.5f)*Tau,y=.074f+1.32f*t;
            float r=.25f-.027f*SmoothStep(0,1,(y-1.335f)/.06f)-.117f*Bell((y-1)/.26f)-.171f*Bell((y-1.392f)/.07f)
                +(.023f*Cos(a*17+t)+.01f*Sin(a*9-4*t))*(1-t);
            return new P(Sin(a)*r,y,Cos(a)*r*.66f-.068f*(1-t));
        });
        for(int s=-1;s<=1;s+=2)
        {
            Ellipse(new P(s*.1f,.058f,.024f),.074f,.06f,.162f,Onyx,Finish.Cloth,16);
            // Sweep both lapels from the nape to the crossing at the chest.
            // The white inner band sits above the dark outer fabric.
            P Collar(float u,float t)
            {
                float r=.057f+.041f*u;
                float h=1.411f-.054f*u;
                P fold=new P(s*r*.78f,h-.038f,.115f+.024f*u+s*.006f);
                if(t<.55f)
                {
                    float v=t/.55f,a=v*2.247f;
                    return new P(s*r*Sin(a),h-.038f*v*v*v,
                        .042f-(.081f+.046f*u)*Cos(a)+(.0223f-.0047f*u+s*.006f)*v*v);
                }
                return Arc(fold,fold+new P(-s*.05f,-.052f,.072f),
                    new P(-s*.07f,1.19f-.045f*u,.201f+.022f*u+s*.008f),
                    new P(-s*.125f,1.08f,.094f),(t-.55f)/.45f);
            }
            Surface(6,42,Finish.Cloth,Pearl,(u,t)=>Collar(.36f*u,t));
            Surface(10,42,Finish.Cloth,Onyx,(u,t)=>Collar(.36f+.84f*u,t));
            Sweep(t=>Collar(.47f,t),(a,t)=>.0018f,6,42,Finish.Thread,Gold);
            P shoulder=new P(s*.154f,1.305f,0),elbow=new P(s*.313f,.89f,0),wrist=new P(s*.093f,.957f,.226f);
            Sweep(t=>Arc(shoulder,shoulder+X*(s*.154f)-Y*.106f,elbow,wrist,t),(a,t)=>
                (.092f+.053f*Sin(PI*t)-.024f*t)*(1+.064f*Cos(11*a-3*t)),32,21,Finish.Cloth,Onyx);
            Surface(26,16,Finish.Cloth,Onyx,(u,t)=>{
                float a=u*Tau;
                return new P(s*(.258f+.107f*Sin(a)+.013f*Sin(9*a+t*3)),1-t*(.59f+.057f*Cos(a*3)),
                    .064f+.115f*Cos(a)-.124f*t*t);
            });
            // Fold one cuff over the other in a formal greeting.
            P cuff=wrist+new P(-s*.137f,.033f*s,.018f*s);
            P sleeve=wrist+new P(s*.055f,-.036f,-.034f);
            Sweep(t=>P.Lerp(sleeve,cuff,t),(a,t)=>
                (.079f+.025f*t+.004f*Sin(8*a+t*3)),28,10,Finish.Cloth,Onyx,1.24f);
            for(int j=0;j<3;j++)
            {
                P end=P.Lerp(cuff,sleeve,j*.061f);
                Sweep(t=>end-X*(s*.006f*t),(a,t)=>.105f-.002f*j,28,1,Finish.Thread,j==0?Pearl:j==1?BlueSilk:Gold,1.19f);
            }
            // Silver plum branches worked into each shoulder.
            for(int k=0;k<5;k++)
            {
                P p=new P(s*(.153f+k*.033f),1.349f-k*.056f,.132f+.008f*k);
                if(k>0)Line(p,p+new P(-s*.033f,.056f,-.008f),.002f,.002f,0x9da49c);
                for(int j=0;j<5;j++)
                    Ellipse(p+new P(.008f*Sin(Tau*j/5),.008f*Cos(Tau*j/5),0),.005f,.006f,.003f,Pearl,Finish.Thread,6);
                Ellipse(p,.006f,.006f,.005f,Gold,Finish.Brass,7);
            }
        }
        Surface(54,8,Finish.Cloth,0x431725,(u,t)=>Ring(u*Tau)*(.157f+.005f*Sin(t*16))+Y*(.98f+.091f*t));
        Ellipse(Y*1.037f+Z*.162f,.054f,.042f,.012f,Gold,Finish.Brass,16);
        Ellipse(Y*1.037f+Z*.173f,.039f,.031f,.008f,Jade,Finish.Brass,16);
    }
}
