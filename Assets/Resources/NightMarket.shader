Shader "GYH/NightMarket"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct App { float4 vertex:POSITION; float3 normal:NORMAL; float4 color:COLOR; float3 uv:TEXCOORD0; };
            struct Data { float4 pos:SV_POSITION; float3 tint:COLOR; float3 world:TEXCOORD0; float3 uv:TEXCOORD1; float3 normal:TEXCOORD2; };
            float4 _MarketGlow;
            Data vert(App i)
            {
                Data o;
                o.pos=UnityObjectToClipPos(i.vertex);
                o.world=mul(unity_ObjectToWorld,i.vertex).xyz;
                o.normal=mul((float3x3)unity_ObjectToWorld,i.normal);
                o.uv=i.uv; o.tint=i.color.rgb;
                return o;
            }
            fixed4 frag(Data i):SV_Target
            {
                float3 n=normalize(cross(ddy(i.world),ddx(i.world)));
                float3 v=normalize(_WorldSpaceCameraPos-i.world);
                if(dot(i.normal,i.normal)>.001)n=normalize(i.normal);
                n*=sign(dot(v,n));
                float3 l=normalize(float3(-.42,.76,-.57));
                float3 rgb=i.tint;
                float k=i.uv.z;
                if(abs(k-7)<.1)return float4(rgb*(1.15+.22*dot(v,n)+.06*sin(_Time.y*4)),1);
                if(abs(k-8)<.1)
                {
                    float2 u=i.uv.xy;
                    float2 p=frac(float2(u.x*18+u.y*2,u.y*5))-.5;
                    float r=length(p);
                    float petals=.225+.059*cos(5*atan2(p.y,p.x+.0001));
                    float pattern=1-smoothstep(.021,.059,min(abs(r-petals),abs(r-.066)));
                    rgb=lerp(rgb,float3(1,.8,.44),pattern*.69*saturate(1-7*fwidth(u.y)));
                    rgb*=.96+.04*sin(u.x*1200)*cos(u.y*570);
                }
                if(abs(k-12)<.1)rgb*=.935+.065*sin(i.world.y*280+sin(i.world.x*14)*3);
                float spec=pow(saturate(dot(n,normalize(l+v))),24);
                float rim=pow(1-saturate(dot(n,v)),3);
                float3 c=rgb*(float3(.52,.48,.54)+.63*saturate(dot(n,l)))+rim*float3(.155,.19,.24);
                c+=spec*(abs(k-16)<.1?.54:.085);
                float3 d=i.world-_MarketGlow.xyz;
                c+=_MarketGlow.w*float3(.24,.49,.41)*saturate(1-length(d)*1.8)*(.39+rim);
                return float4(c,1);
            }
            ENDCG
        }
    }
}
