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
            float _Crab,_Seed,_Clock,_Mirror,_Warn,_Hurt,_Slash,_Fade;
            struct App { float4 p:POSITION;float4 tint:COLOR;float3 n:NORMAL; };
            struct Data { float4 pos:SV_POSITION;float4 tint:COLOR;float3 local:TEXCOORD0;float3 n:TEXCOORD1;float3 world:TEXCOORD2; };
            Data vert(App v)
            {
                Data o;
                float t=_Seed+_Clock*2.75;
                float3 p=v.p.xyz;
                o.local=p;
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
                float drape=(1-_Crab)*(1-smoothstep(.03,.76,p.y));
                p.x+=.08*sin(t+p.z*7.3+p.y*5.7)*drape;
                p.z+=.064*cos(1.37*t+p.x*8.2)*drape;
                p.z+=.39*_Slash-.17*_Warn-.073*_Hurt;
                p.y+=.079*sin(t)+.14*_Warn-.074*_Slash-.85*_Fade;
                o.world=mul(unity_ObjectToWorld,float4(p,1)).xyz;
                o.n=UnityObjectToWorldNormal(v.n);
                o.tint=v.tint;
                float3 wp=o.world;
                if(_Mirror>.5)wp.y=-wp.y;
                o.pos=UnityWorldToClipPos(wp);
                return o;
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
                float3 c=i.tint.rgb*(float3(.45,.52,.66)+key*float3(.54,.48,.39));
                c+=rim*float3(.18,.31,.39)+ice*mist*(.39+.26*wave);
                c+=float3(.66,.16,.029)*_Warn*(.24+rim);
                c+=_Hurt*float3(.44,.23,.06);
                c+=ice*_Fade;
                if(_Crab>.5)c+=ice*pow(saturate(dot(n,normalize(v+float3(.4,.86,.21)))),15)*.44;
                if(i.tint.a>.5)c=lerp(float3(1.56,.28,.052),float3(.14,1.88,1.96),_Crab*(1-_Warn))+_Warn*.62;
                return float4(_Mirror>.5?c*.64:c,1);
            }
            ENDCG
        }
    }
}