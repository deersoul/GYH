Shader "GYH/BankAir"
{
    SubShader
    {
        Tags { "Queue"="Transparent-20" "RenderType"="Transparent" }
        Pass
        {
            ZWrite Off Cull Off Blend One OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"
            float _Breeze;
            struct App {float4 vertex:POSITION; float4 card:TEXCOORD0; float2 key:TEXCOORD1;};
            struct Data {float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float3 key:TEXCOORD1;};
            Data vert(App i)
            {
                Data o;
                float k=i.key.x, phase=i.key.y, t=_Breeze+phase;
                float3 p=i.vertex.xyz;
                if(k>2.5)
                    p+=float3(sin(.73*t),.36*sin(t*1.23),cos(.87*t))+.17*sin(t*2.49+p.yxz);
                else if(k>1.5)p.x+=1.8*sin(.19*t);
                float3 eye=mul(UNITY_MATRIX_V,float4(p,1)).xyz;
                float visibility=smoothstep(.47,1.8,-eye.z);
                if(k<1.5)eye.z+=k<.5?.26:.16;
                if(k>1.5 && k<2.5)
                {
                    // Keep mist level with the water when the player looks down.
                    float3 side=UNITY_MATRIX_V[0].xyz;
                    p+=side*i.card.x*i.card.z;
                    p.y+=i.card.y*i.card.w;
                    eye=mul(UNITY_MATRIX_V,float4(p,1)).xyz;
                    visibility*=smoothstep(2,7,-eye.z);
                }
                else eye.xy+=i.card.xy*i.card.zw;
                o.pos=mul(UNITY_MATRIX_P,float4(eye,1));
                o.uv=i.card.xy;
                o.key=float3(k,phase,visibility);
                return o;
            }
            float hash(float2 q)
            {
                float3 a=frac(q.xyx*.1031);
                a+=dot(a,a.yzx+33.33);
                return frac((a.x+a.y)*a.z);
            }
            float cloud(float2 p)
            {
                float2 a=floor(p),f=frac(p);
                f=f*f*(3-2*f);
                return lerp(lerp(hash(a),hash(a+float2(1,0)),f.x),
                            lerp(hash(a+float2(0,1)),hash(a+1),f.x),f.y);
            }
            half4 frag(Data i):SV_Target
            {
                float k=i.key.x,t=_Breeze+i.key.y;
                float r=dot(i.uv,i.uv),fall=saturate(1-r);
                float weight=fall*fall*i.key.z;
                if(k>2.5)
                {
                    float flash=saturate(.27+.67*sin(t*1.45)+.19*sin(t*3));
                    return half4(float3(1,.85,.34)*weight*flash*(.24+2.6*exp2(-r*55)),0);
                }
                if(k>1.5)
                {
                    float2 q=i.uv*float2(3.7,1.66)+float2(-.16*t,i.key.y);
                    float f=cloud(q)+.43*cloud(q*2.63+float2(.23*t,0));
                    float a=.265*weight*smoothstep(.18,1.17,f);
                    return half4(float3(.42,.6,.68)*a,a);
                }
                float intensity=k<.5?.48*exp2(-3.6*r):.123;
                float warmth=weight*intensity*(.96+.047*sin(t*3.28)+.03*cos(t*7.53));
                return half4(float3(1,.39,.077)*warmth,warmth*.34);
            }
            ENDCG
        }
    }
}
