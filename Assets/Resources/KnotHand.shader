Shader "GYH/KnotHand"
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
            float _Grip;
            struct InputData { float4 p:POSITION; float3 normal:NORMAL; float4 uv:TEXCOORD0; fixed4 tint:COLOR; };
            struct Vertex
            {
                float4 pos:SV_POSITION;
                float3 n:TEXCOORD0;
                float3 v:TEXCOORD1;
                float4 uv:TEXCOORD2;
                float3 base:COLOR;
            };
            Vertex vert(InputData a)
            {
                Vertex o;
                float3 p=a.p.xyz;
                if(a.uv.w>0)
                {
                    float thumb=step(4.5,a.uv.w);
                    float distal=a.uv.z>5?1:smoothstep(.43,1,a.uv.y);
                    p.y+=_Grip*distal*lerp(.005,-.006,thumb);
                    p.z+=_Grip*distal*.004;
                }
                o.pos=UnityObjectToClipPos(float4(p,1));
                o.n=a.normal;
                o.v=ObjSpaceViewDir(float4(p,1));
                o.uv=a.uv;
                o.base=a.tint.rgb;
                return o;
            }
            float bell(float x){return exp(-x*x);}
            fixed4 frag(Vertex i):SV_Target
            {
                float3 n=normalize(i.n+.00001);
                float3 v=normalize(i.v);
                if(dot(v,n)<0)n=-n;
                float3 key=normalize(float3(-.52,.92,-.36));
                float light=saturate(.42+.58*dot(key,n));
                float gloss=saturate(dot(n,normalize(v+key)));
                float rim=pow(1-saturate(dot(v,n)),3);
                float u=i.uv.x,t=i.uv.y;
                float3 color=i.base;
                if(i.uv.z<.5)
                {
                    if(i.uv.w<-.5)return float4(color*(.4+.6*light)+.034*rim,1);
                    float fold=sin(u*43.982+t*1.6);
                    color*=.87+.14*fold;
                    float seam=smoothstep(.737,.746,t)*(1-smoothstep(.837,.843,t));
                    float band=bell((t-.759)/.006)+bell((t-.821)/.005);
                    float vine=bell((t-.792-.011*sin(u*100.53))/.004);
                    float gold=saturate(band+.49*vine);
                    color=lerp(color,lerp(float3(.36,.23,.144),float3(.93,.707,.34),gold),seam);
                    color=lerp(color,float3(.75,.69,.59),smoothstep(.838,.844,t));
                    color*=1-.65*smoothstep(.91,.98,t);
                    float thread=sin(1030.44*u+sin(t*43))*(1-saturate(fwidth(u)*165));
                    color*=.97+.03*thread;
                    return float4(color*(.41+.67*light)+.047*rim+(.035+.18*gold)*pow(gloss,23),1);
                }
                float skin=i.uv.z<2?1:0;
                float finger=saturate((t-.5)*2);
                float knuckle=bell((finger-.38)/.13)+bell((finger-.68)/.1);
                float wrinkle=bell((finger-.37+.015*cos(u*6.28))/.018)+bell((finger-.68)/.016);
                float nailEdge=smoothstep(.78,.97,t);
                if(skin)
                {
                    color*=1-float3(.012,.067,.073)*knuckle-.048*wrinkle;
                    float thumb=step(4.5,i.uv.w);
                    // The thumb starts inside the shaded web, away from the key light.
                    float ambient=lerp(smoothstep(.18,.53,t),.16+.84*smoothstep(.08,.60,t),thumb);
                    color*=lerp(.63,1,ambient);
                    color*=1-.075*bell((t-.46)/.18)*(1-thumb);
                }
                else color=lerp(color,float3(.998,.87,.771),.26*nailEdge);
                float3 shade=lerp(float3(.55,.48,.445),float3(.92,.85,.80),light);
                return float4(color*shade+float3(.082,.039,.025)*rim+
                    lerp(.065,.021,skin)*pow(gloss,lerp(35,15,skin)),1);
            }
            ENDCG
        }
    }
}
