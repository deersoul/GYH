Shader "GYH/Drowned"
{
    SubShader
    {
        Tags {"RenderType"="Opaque"}
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"
            float _Crab,_Seed,_Clock,_Mirror,_Warn,_Hurt,_Slash,_Fade,_Chase;
            struct App { float4 p:POSITION;float4 tint:COLOR;float3 n:NORMAL;float4 uv:TEXCOORD0; };
            struct Data { float4 pos:SV_POSITION;float4 tint:COLOR;float3 local:TEXCOORD0;float3 n:TEXCOORD1;float3 world:TEXCOORD2;float4 uv:TEXCOORD3; };
            float2 rotatePlane(float2 p,float angle)
            {
                float s,c;
                sincos(angle,s,c);
                return float2(c*p.x-s*p.y,s*p.x+c*p.y);
            }
            Data vert(App v)
            {
                Data o;
                float t=_Seed+_Clock*2.75;
                float3 p=v.p.xyz,n=v.n;
                o.local=p;
                o.uv=v.uv;
                if(_Crab>.5)
                {
                    float foot=smoothstep(.84,1.35,abs(p.x))*(1-smoothstep(.09,.88,p.y));
                    float stride=sin(t*3+p.z*8+sign(p.x)*1.57);
                    p.y+=foot*.18*max(0,stride);
                    p.z+=foot*.087*stride;
                    float claw=smoothstep(.59,1.05,p.z);
                    p.y+=claw*(.18*sin(t+sign(p.x))+.65*_Warn-.36*_Slash);
                    p.x*=1+claw*(.13*_Warn-.24*_Slash);
                    p.z+=claw*(.49*_Slash-.12*_Warn);
                }
                else
                {
                    float bone=v.uv.w, breathe=sin(t*.63);
                    float lean=.18+.04*breathe+.105*_Chase-.19*_Warn+.25*_Slash-.16*_Hurt;
                    float2 pelvis=float2(.98,0);
                    if(abs(bone)>1.5)
                    {
                        // Rotate around each shoulder, keeping the cuff and all five fingers together.
                        float lead=sign(bone)*sin(t*.53);
                        float swing=.36+.16*lead+(.31+.096*lead)*_Chase+.64*_Warn+.39*_Slash;
                        float2 pivot=float2(1.311,0);
                        float2 joint=rotatePlane(pivot-pelvis,lean)+pelvis;
                        p.yz=rotatePlane(p.yz-pivot,-swing)+joint;
                        n.yz=rotatePlane(n.yz,-swing);
                        float flare=.04+.21*_Warn-.14*_Slash+.064*lead;
                        p.x+=sign(bone)*flare*smoothstep(.04,.58,length(v.p.yz-pivot));
                        if(v.uv.z==3)p.y-=v.uv.y*(.18*swing+.051*sin(t));
                    }
                    else
                    {
                        if(bone>.5)
                        {
                            float tilt=.086*sin(.45*t)+.09*sin(_Seed+1)-.068*_Warn;
                            float2 neck=float2(0,1.397);
                            p.xy=rotatePlane(p.xy-neck,tilt)+neck;
                            n.xy=rotatePlane(n.xy,tilt);
                            float nod=-.24+.058*sin(t*.68)-.16*_Chase-.19*_Slash;
                            float2 hinge=float2(1.398,.06);
                            p.yz=rotatePlane(p.yz-hinge,nod)+hinge;
                            n.yz=rotatePlane(n.yz,nod);
                            if(v.uv.z==2)
                            {
                                float ends=1-smoothstep(.48,1.49,v.p.y);
                                p.x+=ends*.104*sin(t*.82+p.z*7+v.p.y*5);
                                p.z-=ends*(.12*_Chase+.084*sin(t+p.x*6));
                            }
                        }
                        float bend=bone>.5?1:smoothstep(.87,1.29,p.y);
                        p.yz=rotatePlane(p.yz-pelvis,lean*bend)+pelvis;
                        n.yz=rotatePlane(n.yz,lean*bend);
                        float drift=1-smoothstep(0,1.05,v.p.y);
                        p.x+=drift*(.104*sin(t+p.z*6+v.p.y*5.7)+.043*sin(t*.6+p.x*12));
                        p.z+=drift*(.068*cos(1.37*t+p.x*8.2)-.17*_Chase);
                    }
                }
                p.z+=.39*_Slash-.17*_Warn-.073*_Hurt;
                p.y+=.079*sin(t)+.14*_Warn-.074*_Slash-.85*_Fade;
                o.world=mul(unity_ObjectToWorld,float4(p,1)).xyz;
                o.n=UnityObjectToWorldNormal(n);
                o.tint=v.tint;
                float3 wp=o.world;
                if(_Mirror>.5)wp.y=-wp.y;
                o.pos=UnityWorldToClipPos(wp);
                return o;
            }
            float hashCell(float2 p)
            {
                float3 a=frac(p.xyx*float3(.1071,.1327,.1136));
                a+=dot(a,a.yxz+21.7);
                return frac((a.x+a.z)*a.y);
            }
            float speckle(float2 p)
            {
                float2 f=frac(p),a=floor(p);
                f=f*f*(3-2*f);
                return lerp(lerp(hashCell(a),hashCell(a+float2(1,0)),f.x),
                            lerp(hashCell(a+float2(0,1)),hashCell(a+1),f.x),f.y);
            }
            float4 frag(Data i):SV_Target
            {
                float3 p=i.local;
                float3 n=normalize(i.n+.00001),v=normalize(_WorldSpaceCameraPos-i.world);
                if(dot(v,n)<0)n=-n;
                float rim=pow(1-saturate(dot(n,v)),2.6);
                float key=.6+.4*dot(n,normalize(float3(-.56,.75,.45)));
                float3 ice=float3(.16,.76,.86);
                float wave=sin(p.x*61+p.z*31+2.4*sin(p.y*9+_Clock));
                float mist=1-smoothstep(.04,lerp(.69,.18,_Crab),p.y);
                float dither=frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711056,.00583715))));
                clip(min(i.world.y+.02,1-.76*mist+mist*.12*wave-_Fade-dither));
                float3 c=i.tint.rgb;
                if(_Crab>.5)
                {
                    c*=float3(.45,.52,.66)+key*float3(.54,.48,.39);
                    c+=rim*float3(.18,.31,.39)+ice*mist*(.39+.26*wave);
                    c+=ice*pow(saturate(dot(n,normalize(v+float3(.4,.86,.21)))),15)*.44;
                }
                else
                {
                    int kind=(int)round(i.uv.z);
                    float2 st=p.xy+float2(p.z*.65,p.z*.27);
                    float grain=speckle(st*197);
                    float stain=speckle(st*float2(38,13)+_Seed);
                    float sheen=pow(saturate(dot(n,normalize(v+float3(-.43,.82,.42)))),24);
                    float3 moon=float3(.34,.64,.78);
                    float3 lit=float3(.165,.23,.32)+key*float3(.86,.81,.78);
                    if(kind==0 || kind==3)
                    {
                        float edge=kind==3?1-i.uv.y:1;
                        clip(edge-.16*saturate(.66-grain*.49-stain));
                        float warp=speckle(st*float2(168,12));
                        float3 dyed=lerp(float3(.026,.079,.12),float3(.095,.274,.32),stain*.62+warp*.38);
                        if(kind==0 && i.tint.r>.84)dyed=float3(.61,.68,.65);
                        else if(kind==3 && i.tint.r<.5)dyed=float3(.47,.069,.08);
                        else if(kind==0 && i.tint.r<.6)dyed*=.52;
                        float drenched=1-smoothstep(.1,1,p.y+stain*.24);
                        c=dyed*lit*(.61+.47*grain+.39*warp)*(1-.58*drenched);
                        c+=moon*(rim*.34+sheen*(.08+.22*stain));
                        c+=ice*mist*(.22+.22*wave+.17*warp);
                    }
                    else if(kind==2)
                    {
                        float strand=.65+.35*sin(i.uv.x*24+3*sin(i.uv.y*13));
                        float gloss=pow(saturate(1-abs(n.y-.16)),9);
                        c=c*lit*.68+moon*strand*(rim*.19+.19*sheen+.087*gloss);
                    }
                    else if(kind==5)
                    {
                        float2 delta=float2((abs(p.x)-.053)*22,(p.y-1.524)*33);
                        float sockets=exp(-dot(delta,delta));
                        float cracks=speckle(st*float2(227,43)+_Seed);
                        float wear=.54+.26*stain+.15*grain+.19*cracks;
                        float runoff=speckle(float2(p.x*116+wave*.37,p.y*13)+_Seed);
                        float lower=(1-smoothstep(1.38,1.53,p.y))*smoothstep(.026,.087,abs(p.x));
                        float edge=smoothstep(.089,.149,abs(p.x));
                        float stainMask=saturate((lower+.74*edge)*(.24+.83*runoff));
                        c=c*lit*wear*(1-.79*sockets)*lerp(float3(1,1,1),float3(.24,.39,.44),stainMask);
                        c+=moon*(.18*rim+.105*sheen);
                        c+=float3(.096,.014,.002)*sockets;
                    }
                    else if(kind==1)
                        c=float3(.31,.39,.414)*lit*(.48+.61*stain+.14*grain)+moon*(rim*.35+.19*sheen);
                    else if(kind==4)
                        c=c*lit*(.47+.57*grain)+float3(.97,.58,.25)*(sheen*.79+.2*rim);
                    else if(kind==8)
                        c=i.tint.rgb*(1.53+.39*sin(_Clock*3+_Seed))+.57*_Warn;
                    else c*=lit*(.74+.39*grain);
                }
                c+=float3(.66,.16,.029)*_Warn*(.24+rim);
                c+=_Hurt*float3(.44,.23,.06);
                c+=ice*_Fade;
                if(_Crab>.5 && i.tint.a>.5)c=lerp(float3(1.56,.28,.052),float3(.14,1.88,1.96),1-_Warn)+_Warn*.62;
                return float4(_Mirror>.5?c*.64:c,1);
            }
            ENDCG
        }
    }
}
