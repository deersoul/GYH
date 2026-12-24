Shader "GYH/Wanderer"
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
            struct App {float4 p:POSITION;float3 n:NORMAL;float4 uv:TEXCOORD0;fixed4 c:COLOR;};
            struct Data {float4 pos:SV_POSITION;float3 n:TEXCOORD0;float3 p:TEXCOORD1;
                float4 uv:TEXCOORD2;float3 view:TEXCOORD3;fixed4 rgb:COLOR;};
            float _Dream;
            float4 _Haunt; // seed, pursuit, windup, strike
            float2 turn(float2 p,float a)
            {
                float s,c;
                sincos(a,s,c);
                return float2(c*p.x-s*p.y,s*p.x+c*p.y);
            }
            Data vert(App i)
            {
                Data o;
                float seed=_Haunt.x, phase=_Time.y*1.49+seed*2.51;
                float chase=_Haunt.y,wind=_Haunt.z,hit=_Haunt.w;
                float3 p=i.p.xyz,n=i.n;
                float part=i.uv.w;
                float breath=sin(phase*.81);
                float side=cos(seed*2.41+.6);
                if(part==1)
                {
                    float tilt=.17*side+.097*sin(phase*.58)+.09;
                    float bow=(_Dream>.5?.47:.31)+.085*breath-.38*chase-.21*wind+.18*hit;
                    float root=smoothstep(1.035,1.51,p.y);
                    float3 base=float3(0,1.422,.038);
                    float3 head=p-base;
                    head.xy=turn(head.xy,tilt*root);
                    head.yz=turn(head.yz,bow*root);
                    p=head+base;
                    n.xy=turn(n.xy,tilt*root);
                    n.yz=turn(n.yz,bow*root);
                    if(i.uv.z==2)
                    {
                        float end=1-root;
                        p.x+=end*(.03*sin(phase+p.y*6)+.03*sin(phase*1.26+12*p.z));
                        p.y+=end*.126*side;
                        float lift=smoothstep(.14,.19,i.p.z)*smoothstep(1.46,1.52,i.p.y);
                        p.x+=lift*wind*.026*smoothstep(.01,.032,p.x);
                        p.z+=end*(.031*sin(phase+7*p.x)-.092*chase);
                    }
                }
                float lean=.33+.054*breath+.073*chase-.19*wind+.27*hit;
                if(abs(part)==2)
                {
                    float leading=saturate(.5+sign(part)*side*1.8);
                    float swing=.16*sin(phase+part)+.25*leading-.37
                        +chase*(.29+.48*leading)+wind*(.49+.06*leading)+hit*(.46-.13*leading);
                    float2 pivot=float2(1.311,0);
                    float2 shoulder=turn(pivot-float2(.96,0),lean)+float2(.96,0);
                    p.yz=turn(p.yz-pivot,-swing)+shoulder;
                    n.yz=turn(n.yz,-swing);
                    if(i.uv.z==3)p.y-=i.uv.y*.23*max(swing,0);
                }
                float bend=abs(part)==2?0:smoothstep(.81,1.29,p.y);
                p.yz=turn(p.yz-float2(.96,0),lean*bend)+float2(.96,0);
                n.yz=turn(n.yz,lean*bend);
                float hem=saturate(1-i.p.y);
                if(part==0)
                {
                    p.x+=hem*hem*(.11*sin(phase+6*p.y)+.04*sin(phase*1.38+p.z*8));
                    p.z-=hem*hem*(.14*chase+.07*sin(phase+p.x*6));
                }
                o.pos=UnityObjectToClipPos(float4(p,1));
                o.view=ObjSpaceViewDir(float4(p,1));
                o.n=n;o.p=i.p.xyz;o.uv=i.uv;o.rgb=i.c;
                return o;
            }
            float hash21(float2 p)
            {
                float3 q=frac(p.xyx*float3(.1031,.11369,.13787));
                q+=dot(q,q.yzx+19.19);
                return frac((q.x+q.y)*q.z);
            }
            float mottling(float2 p)
            {
                float2 a=floor(p),f=frac(p);
                f=f*f*(3-2*f);
                return lerp(lerp(hash21(a),hash21(a+float2(1,0)),f.x),
                            lerp(hash21(a+float2(0,1)),hash21(a+1),f.x),f.y);
            }
            fixed4 frag(Data i):SV_Target
            {
                float3 v=normalize(i.view),n=normalize(i.n+.00001);
                if(dot(v,n)<0)n=-n;
                int mat=(int)round(i.uv.z);
                float3 p=i.p,c=i.rgb.rgb;
                float2 st=float2(p.x+.63*p.z,p.y+.14*p.z);
                float grain=hash21(floor(st*447))-.5;
                float rim=pow(1-saturate(dot(v,n)),3);
                float top=saturate(dot(n,float3(.53,.8,.28)));
                float3 light=float3(.235,.304,.369)+float3(.69,.73,.72)*top;
                float3 moon=float3(.46,.74,.88);
                float glint=pow(saturate(dot(n,normalize(v+float3(-.41,.91,.19)))),27);
                if(mat==8)return fixed4(c*(.81+.66*_Haunt.z),1);
                if(mat==2)
                {
                    float fine=sin(i.uv.x*32+sin(i.uv.y*5)+p.y*3)*.5+.5;
                    float hair=.68+.32*fine;
                    float wet=pow(saturate(1-abs(n.y-.29)),9);
                    return fixed4(c*light*hair+moon*(.087*rim+.145*glint+wet*.084)*hair,1);
                }
                if(mat==0 || mat==3)
                {
                    float dirt=mottling(st*float2(15,8)+_Haunt.x);
                    float streak=mottling(st*float2(94,21));
                    float wear=.54*dirt+.35*streak+.11*grain;
                    float edge=mat==3?1-i.uv.y:1;
                    if(edge<.17 && edge<(.55-wear)*.37)discard;
                    if(p.y<.22 && p.y+.37*wear<.143)discard;
                    float damp=smoothstep(.06,1.03,p.y+.51*(wear-.51));
                    if(abs(i.uv.w)==2)damp*=.39+.61*smoothstep(.48,1.09,p.y+.18*streak);
                    c*=lerp(float3(.061,.135,.161),float3(1,.99,.92),damp);
                    c*=.55+.75*wear+.115*grain;
                    c*=lerp(float3(.63,.43,.32),float3(1,1,1),smoothstep(.16,.43,wear));
                    c*=.73+.27*smoothstep(.095,.26,abs(p.x)+abs(p.y-1.37));
                    c*=1-.24*_Haunt.x*.2;
                    if(_Dream>.5)
                    {
                        float3 silk=_Dream>1.5?lerp(float3(.039,.011,.048),float3(.31,.024,.097),wear*wear):float3(.81,.93,.96);
                        c=silk*(.44+.78*wear)*(.45+.55*damp);
                        c+=pow(rim,3)*(_Dream>1.5?float3(.83,.15,.11):float3(.19,.42,.58));
                    }
                }
                if(mat==1)
                {
                    float2 d=float2((abs(p.x)-.034)*37,(p.y-1.521)*54);
                    float bruise=exp(-dot(d,d));
                    c=float3(.56,.579,.552)*(1-.95*bruise+grain*.18);
                    c*=i.uv.w==1?.69:.82;
                    if(_Dream<.5)
                    {
                        float x=abs(p.x)-.034+.004*sin(p.y*106)+.003*sin(p.y*298);
                        float tears=exp(-abs(x)*410)*smoothstep(1.424,1.49,p.y)*(1-smoothstep(1.51,1.524,p.y));
                        c=lerp(c,float3(.035,.052,.075),tears*.94);
                        c+=float3(.18,.28,.27)*bruise*_Haunt.z;
                    }
                }
                if(mat==4)
                {
                    float patina=mottling(st*148);
                    return fixed4(c*(.39+.34*patina+top*.36)+float3(1,.71,.33)*(glint*.58+rim*.38),1);
                }
                if(mat==6)return fixed4(c*.32,1);
                if(_Dream<.5)
                {
                    float edge=1-smoothstep(.0,.77,p.y);
                    float thread=sin(p.x*135+p.y*9+_Haunt.x);
                    c+=moon*edge*(.05+.12*rim+.045*thread);
                    c+=float3(.41,.24,.094)*exp(-length(p-float3(0,1.137,.177))*19);
                }
                return fixed4(c*light+moon*(rim*.224+glint*.063),1);
            }
            ENDCG
        }
    }
}
