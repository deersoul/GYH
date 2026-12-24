Shader "GYH/Seoyul"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Speaking,_Veil,_PortraitTime;
            struct App {float4 p:POSITION; float3 n:NORMAL; float4 uv:TEXCOORD0; fixed4 c:COLOR;};
            struct Data {
                float4 pos:SV_POSITION;
                float3 normal:TEXCOORD0;
                float3 local:TEXCOORD1;
                float4 uv:TEXCOORD2;
                float3 view:TEXCOORD3;
                float4 pose:TEXCOORD4;
                fixed4 color:COLOR;
            };
            // Millimetres from the eye line. Use the same lid margins for
            // the moving relief in the vertex pass and the visible eye opening.
            float2 lids(float x,float side,float blink)
            {
                float t=saturate((x-16.1)/35.9);
                float s=max(0,sin(t*3.14159265));
                float corner=exp(-t*t*57);
                float chord=-1.56+3.56*t+.19*side-.49*corner;
                float upper=chord+pow(s,.85)*(5.33-1.62*t+.12*side)-.46*s*corner;
                float lower=chord-pow(s,.81)*(3.25+1.72*t);
                float closed=lower+1.6*s;
                return lerp(float2(upper,lower),float2(closed,closed),blink);
            }
            float bell(float x){return exp(-x*x);}
            float mouthLine(float2 q)
            {
                float x=abs(q.x);
                return q.y+70.8+.46*bell(x/4)-.25*bell((x-8)/6.7)
                    +.18*bell((x-18)/7)-.35*bell((x-28)/7.6)-.012*q.x;
            }
            float blinkAt(float elapsed)
            {
                return smoothstep(-.082,0,elapsed)*(1-smoothstep(.025,.176,elapsed));
            }
            Data vert(App i)
            {
                Data o;
                float t=_PortraitTime>0?_PortraitTime:_Time.y;
                float3 p=i.p.xyz;
                o.local=p;
                o.pose=0;
                if(i.uv.w>.5)
                {
                    float beat=fmod(t,11.63);
                    float blink=blinkAt(beat-2.46)+blinkAt(beat-5.68)+blinkAt(beat-10.31);
                    float jaw=_Speaking*smoothstep(.12,.96,.46+.28*sin(17.3*t)+.19*sin(29*t)+.11*sin(7*t));
                    float look=smoothstep(2.39,2.51,beat)-smoothstep(5.6,5.76,beat);
                    float2 gaze=float2(.25*sin(t*1.23)+.66*look,.14+.15*sin(t*.83)-.47*look);
                    o.pose=float4(blink,jaw,gaze);
                    if(i.uv.z==1 && p.z>.075)
                    {
                        float2 q=(p.xy-float2(0,1.518))*1000;
                        float d=abs(q.x);
                        if(abs(q.y)<21 && d<58)
                        {
                            float2 l=lids(d,sign(q.x),blink);
                            float mask=smoothstep(16,28,d)*(1-smoothstep(42,54,d));
                            float relief=1.12*bell((q.y-l.x-1.12)/1.68)
                                -.87*bell((q.y-l.x-4.5)/1.8)*(1-blink)
                                +.77*bell((q.y-l.y+1.19)/1.72);
                            p.z+=.001*mask*relief;
                        }
                        if(q.y< -46)
                        {
                            float seam=mouthLine(q);
                            float lip=1-smoothstep(10,26,d);
                            float open=1-smoothstep(-2.5,2.2,seam);
                            float hinge=(1-smoothstep(-99,-72,q.y))*smoothstep(.075,.12,p.z);
                            p.y+=.001*jaw*lerp(lip*(1.06-3.88*open)-1.02*bell((d-24)/10)*bell(seam/12),-4.26,hinge);
                            p.z+=.001*jaw*(lip*.87*bell(seam/9)-1.18*hinge);
                            p.x*=1-.042*jaw*bell(seam/10)*lip;
                        }
                    }
                    if(i.uv.z==2)
                    {
                        float breeze=saturate((1.434-p.y)*4);
                        p.x+=breeze*breeze*(.013*sin(3.2*t+p.y*14)+.006*sin(5*t+p.x*22));
                    }
                    float neckWeight=i.uv.z==1?smoothstep(1.335,1.434,p.y):1;
                    float nod=(.017*sin(t*1.46)+.016*_Speaking*sin(4*t))*neckWeight;
                    float turn=(-.18+.045*sin(t*.77))*neckWeight;
                    float2x2 pitch=float2x2(cos(nod),-sin(nod),sin(nod),cos(nod));
                    float2x2 yaw=float2x2(cos(turn),sin(turn),-sin(turn),cos(turn));
                    p.yz=mul(pitch,p.yz-float2(1.405,.04))+float2(1.405,.04);
                    p.xz=mul(yaw,p.xz);
                    p.y+=.004*sin(2*t)*neckWeight;
                    i.n.yz=mul(pitch,i.n.yz);
                    i.n.xz=mul(yaw,i.n.xz);
                }
                else if(i.uv.z==2)p.x+=.015*i.uv.y*i.uv.y*sin(t*2.5+p.y*6);
                o.pos=UnityObjectToClipPos(float4(p,1));
                o.view=ObjSpaceViewDir(float4(p,1));
                o.uv=i.uv;
                o.normal=i.n;
                o.color=i.c;
                return o;
            }
            float grain(float2 p)
            {
                float3 q=frac(p.xyx*float3(.1031,.11369,.13787));
                q+=dot(q,q.yzx+19.19);
                return frac((q.x+q.y)*q.z);
            }
            float fibre(float x) {return sin(x)*saturate(1-.32*fwidth(x));}
            float spot(float2 xy,float2 center,float2 size)
            {
                float2 d=(xy-center)/size;
                return exp(-dot(d,d));
            }

            // The lid margins, iris and brows share the head's local coordinates.
            // Their contours stay seated on the same curved surface in profile.
            float3 complexion(float3 base,float2 pos,float4 pose,float aa)
            {
                float blink=pose.x,jaw=pose.y;
                float2 gaze=pose.zw;
                float side=sign(pos.x);
                float2 q=float2(abs(pos.x),pos.y);
                float x=q.x,y=q.y;
                float2 cell=floor(pos*2.4);
                float pore=grain(cell)-.5;
                float3 c=base;
                float hollow=spot(q,float2(34,3.5),float2(23,13));
                float cheek=spot(q,float2(49,-24),float2(23,17));
                float wing=spot(q,float2(17,-46),float2(11,7));
                float tip=spot(q,float2(0,-40),float2(14,11));
                c*=1-float3(.156,.222,.23)*hollow;
                c*=1+float3(.014,-.058,-.056)*(cheek+.86*wing+.57*tip);
                c*=1-.14*spot(q,float2(2,-51),float2(17,3.3));
                float beard=smoothstep(45,97,-y+.22*x)*(1-.74*spot(q,float2(0,-72),float2(26,11)));
                c*=1-beard*float3(.061,.052,.027);
                c+=pore*(.022+.036*beard);
                c+=float3(.013,-.02,-.032)*spot(q,float2(43,-22),float2(19,13));
                // Local colour remains soft at the root of the nose. Let
                // the diffuse light model its sides rather than two dark stripes.
                float root=spot(q,float2(14.8,3+.59*(x-13)),float2(10.6,11));
                float tear=spot(q,float2(23,-5.3-.42*(x-16)),float2(10.2,3.2));
                c*=1-float3(.115,.156,.165)*root-float3(.062,.085,.091)*tear;
                float wingFold=spot(q,float2(15.6,-47.3+.56*(x-16)),float2(5.2,2.5));
                float sidePlane=spot(q,float2(11-.176*(y+15),-16),float2(7.7,20));
                c*=1-float3(.098,.103,.117)*sidePlane-.125*wingFold;
                c+=float3(.053,.038,.032)*spot(q,float2(1,-21),float2(4.85,15));
                c*=1-.032*spot(q,float2(22-.42*(y+44),-52),float2(3.1,10));
                c+=float3(.024,.012,.007)*spot(q,float2(29,-17),float2(10,7));
                c+=float3(.045,.032,.026)*spot(q,float2(2,-38.7),float2(4.4,3.2));
                // Soft nostril openings tucked into the nasal wings.
                float nostril=spot(q,float2(9.72,-48.2+.23*(x-9)),float2(4.28,1.57));
                c=lerp(c,float3(.225,.11,.089),smoothstep(.1,.96,nostril)*.79);
                c*=1-.11*spot(q,float2(19.1-.12*(y+44),-44),float2(1.77,4.2));

                if(y< -53 && x<38)
                {
                    // The opening follows the same separation as the lower lip
                    // in the vertex pass. Fade the vermilion border at the corners.
                    float seam=mouthLine(pos);
                    float height=saturate(1-pow(x/27.4,1.74));
                    float upper=height*(5.23+1.3*bell((x-7)/4.8));
                    float lower=height*(7.85+.58*bell((x-12)/7.56));
                    float lip=smoothstep(-2.16,1.92,min(upper-seam,seam+lower))*smoothstep(0,.34,height);
                    float3 tone=lerp(float3(.839,.561,.487),float3(.696,.435,.389),smoothstep(-1,2,seam));
                    c=lerp(c,tone+.041*pore+.018*fibre(3.1*x+.047*seam*x),lip*.73);
                    c*=1-.194*spot(q,float2(26.1,-70.5+.012*pos.x),float2(3.1,1.68));
                    c+=float3(.103,.074,.058)*spot(float2(x,seam),float2(5,-4.34),float2(11,1.46));
                    c*=1-.132*spot(float2(x,seam),float2(3,-11.24),float2(15,3.1));
                    float open=jaw*height;
                    float gap=abs(seam+.12)-.42*open;
                    float crease=1-smoothstep(.05,1.12+.39*aa,gap);
                    c=lerp(c,float3(.24,.098,.092),crease*(1-smoothstep(18,28,x))*.7);
                    c=lerp(c,float3(.135,.064,.064),open*(1-smoothstep(.04,.8,abs(seam))));
                }
                if(y> -20 && y<36 && x<72)
                {
                    // Fine tapered hairs turn from upright near the nose to
                    // nearly horizontal above the outer corners of the eyes.
                    float u=saturate((x-10)/56);
                    float by=14.27+5.37*sin(2.44*u)-4.22*pow(u,5)+.54*side;
                    float h=(y-by)/(3.37-2.48*u*u);
                    float hair=x*1.43-(1.13+u*7.1)*h+.42*sin(x*.8)+.32*h*h;
                    float strand=grain(float2(floor(hair),side));
                    float edge=1-smoothstep(.41,1.52,abs(h)+.24*pore);
                    float brow=edge*smoothstep(9,24,x+strand*3)*(1-smoothstep(56,66,x));
                    c=lerp(c,float3(.103,.077,.09),brow*(.84+.15*strand+.085*fibre(hair*2.9)));
                    c*=1-.11*spot(q,float2(32,11.7),float2(19,4.2));
                    float2 l=lids(x,side,blink);
                    float above=y-l.x,below=l.y-y;
                    float spread=saturate((x-16.1)/35.9);
                    float s=sin(spread*3.1415926);
                    float taper=smoothstep(15.8,19.7,x)*(1-smoothstep(50,54.7,x));
                    float a=max(.34,.55*aa);
                    float fold=bell((above-2.35-2.42*spread)/1.24)*s*smoothstep(16,27,x);
                    c*=1-.26*fold*(1-blink);
                    c+=float3(.065,.036,.028)*bell((above-1.97)/1.1)*s*(1-blink);
                    c*=1-.098*bell((below-5.44)/1.53)*s;
                    c+=float3(.053,.036,.029)*bell((below-3.12)/1.87)*s;
                    float aperture=smoothstep(-a,a,-max(above,below))*taper*(1-blink);
                    // Spherical cornea, shaded upper margin, limbal ring, and
                    // two small catchlights from the lantern and open sky.
                    float2 iris=float2(x-33.03-gaze.x*side,y-gaze.y);
                    float radius=length(iris);
                    float3 eye=lerp(float3(.63,.495,.46),float3(.837,.842,.827),s);
                    float spokes=fibre(27*atan2(iris.y,iris.x+.0001)+radius*.88);
                    float3 amber=lerp(float3(.119,.065,.044),float3(.358,.214,.118),saturate(.37-iris.y*.123));
                    amber+=spokes*float3(.056,.039,.017)+pore*.042;
                    amber=lerp(amber,float3(.072,.044,.04),smoothstep(5.26,6.92,radius));
                    amber=lerp(float3(.035,.021,.027),amber,smoothstep(3,3.64,radius));
                    eye=lerp(eye,amber,1-smoothstep(6.94-a,6.94+a,radius));
                    eye*=.41+.57*smoothstep(0,5,-above);
                    eye+=float3(.085,.121,.163)*spot(iris,float2(.1,2.17),float2(5.6,1.53));
                    eye+=float3(1.11,1.07,1.035)*spot(iris,float2(2.66*side,1.43),float2(1.06,.96));
                    eye+=float3(.39,.56,.72)*spot(iris,float2(-3.85*side,-1.7),float2(.72,.51));
                    c=lerp(c,eye,aperture);
                    float lash=1-smoothstep(.25,1.32+.26*aa,abs(above-.32));
                    c=lerp(c,float3(.088,.054,.05),lash*taper*(.39+.43*s+.13*spread)*smoothstep(16,23,x));
                    c*=1-.225*taper*bell((below+.05)/.72)*(1-blink);
                    c+=float3(.163,.124,.092)*bell((below-.74)/.49)*s*(1-blink);
                    c=lerp(c,float3(.601,.295,.253),.68*spot(q,float2(18.35,-1.93+.17*(x-18)),float2(2.54,1.21)));
                    c*=1-.26*spot(q,float2(51.7,1.87+.23*(x-52)),float2(2.62,.7));
                }
                return c;
            }
            fixed4 frag(Data i):SV_Target
            {
                float3 v=normalize(i.view);
                float3 n=normalize(i.normal+.00001);
                if(dot(v,n)<0)n=-n;
                float3 p=i.local;
                float2 uv=i.uv.xy;
                int kind=(int)round(i.uv.z);
                float3 rgb=i.color.rgb*(1-.75*_Veil);
                float fleck=grain(floor((p.xy+p.z*.42)*475))-.5;
                float3 key=normalize(float3(1.24,2.42,1.46)-p);
                float3 moon=normalize(float3(-.92,.68,-.69));
                float warm=saturate(.43+.61*dot(n,key));
                float cold=saturate(.18+.82*dot(moon,n));
                float rim=pow(1-saturate(dot(n,v)),3);
                float3 light=float3(.37,.42,.51)+float3(.71,.57,.425)*warm+float3(.18,.36,.61)*cold;
                float3 edge=float3(.14,.29,.48)*cold+float3(.52,.31,.126)*warm;
                float glint=.02;
                if(kind==0)
                {
                    if(i.uv.w<.5 && rgb.b>rgb.r && p.y<1.385)
                    {
                        float2 weave=p.xy*float2(95,153);
                        float stitch=fibre(weave.x+1.32*sin(weave.y))*fibre(weave.y+.89*sin(weave.x));
                        rgb+=float3(.023,.035,.042)*stitch;
                    }
                    rgb*=1+.043*fibre(uv.x*780)+.054*fibre(uv.y*960)+fleck*.132;
                }
                else if(kind==1)
                {
                    float2 pos=(p.xy-float2(0,1.518))*1000;
                    float aa=clamp(length(fwidth(pos))*.69,.3,3.1);
                    if(i.uv.w>.5 && p.z>.092 && p.y>1.408)
                        rgb=lerp(rgb,complexion(rgb,pos,i.pose,aa),smoothstep(.092,.111,p.z)*smoothstep(1.408,1.419,p.y));
                    float hat=1-.44*smoothstep(1.506,1.610,p.y);
                    float shade=.59+.41*smoothstep(1.388,1.476,p.y);
                    float bounce=saturate(.45+.56*dot(n,normalize(float3(.68,.66,.83))));
                    float midface=spot(pos,float2(0,-12),float2(32,39))*smoothstep(.112,.144,p.z);
                    float sculpt=dot(n,normalize(float3(.66,.78,1.09)));
                    bounce=lerp(bounce,saturate(.263+.74*sculpt),midface);
                    float tip=spot(pos,float2(0,-41),float2(17,11));
                    bounce*=1-.146*tip*smoothstep(.05,.73,-n.y);
                    if(p.y<1.423) {
                        float throat=1-smoothstep(.088,.132,p.z);
                        shade*=1-throat*(1-smoothstep(1.388,1.423,p.y))*(.235*smoothstep(1.35,1.41,p.y)+.08);
                    }
                    {
                        float jawAO=(1-smoothstep(1.427,1.504,p.y))*(1-smoothstep(.06,.141,p.z));
                        shade*=1-.255*jawAO*smoothstep(1.373,1.441,p.y);
                        float jawLine=1.45-.345*(p.z-.046);
                        shade*=1-.24*bell((p.y-jawLine+.012)/.022)*smoothstep(.018,.076,p.z)
                            *(1-smoothstep(.12,.154,p.z));
                        float temple=spot(float2(abs(pos.x),pos.y),float2(70,28),float2(21,51));
                        shade*=1-.21*temple;
                    }
                    light=(float3(.306,.322,.368)+float3(.645,.546,.471)*bounce+float3(.164,.244,.383)*cold)*shade*hat;
                    edge*=.23;
                    glint=.033+.038*midface;
                    rgb*=lerp(1,float3(.976,.901,.849),smoothstep(.075,.091,abs(p.x))*(1-smoothstep(.052,.076,p.z)));
                }
                else if(kind==2)
                {
                    rgb*=.97+.24*fibre(uv.x*32+uv.y*1.4)+.17*fibre(uv.x*63-uv.y*4)+.23*fleck;
                    glint=.094;
                    light*=.86;
                    edge*=.72;
                }
                else if(kind==3)
                {
                    float a=uv.x*(i.uv.w>.5?192:5)*6.283185;
                    float b=uv.y*(i.uv.w>.5?360:80);
                    float weave=fibre(a+.41*sin(b))*fibre(b);
                    rgb*=.93+.27*weave+.18*fibre(a*2.5)+fleck*.27;
                    if(i.uv.w>.5 && n.y<0)rgb*=.25;
                }
                else if(kind==4){glint=.85;edge*=1.4;}
                else if(kind==5)rgb*=1+.16*fibre(uv.x*200+4*sin(uv.y*9))+fleck*.17;
                else if(kind==6){glint=.012;light*=.73;edge*=.34;}
                else if(kind==8)return fixed4(i.color.rgb*1.3,1);
                float highlight=pow(saturate(dot(normalize(key+v),n)),26);
                return fixed4(rgb*light+edge*(rim*.63)+float3(1,.75,.42)*highlight*glint,1);
            }
            ENDCG
        }
    }
}
