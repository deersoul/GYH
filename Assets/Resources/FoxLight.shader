Shader "GYH/FoxLight"
{
    SubShader
    {
        Tags { "Queue"="Transparent-15" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off Blend One OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"
            float4 _Tips[3];
            float _Clock;
            struct Data { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; float2 key:TEXCOORD1; };
            Data vert(float4 vertex:POSITION,float3 card:TEXCOORD0)
            {
                Data o;
                o.uv=card.xy;
                int id=(int)card.z;
                o.key=float2(id,1);
                if(id==0)
                {
                    o.pos=UnityObjectToClipPos(vertex);
                    return o;
                }
                float t=frac(id*.618+_Clock*(.39+.07*sin(id*4)));
                float a=id*2.46+t*2.22;
                float3 p=_Tips[(uint)(id-1)%3u].xyz;
                p+=float3(cos(a)*(.08+.106*t),-.12+.32*t,.119*sin(a));
                float4 eye=mul(UNITY_MATRIX_V,float4(p,1));
                float weight=sin(3.14159*t);
                float size=(.028+.014*sin(id*1.4))*weight;
                eye.xy+=card.xy*size;
                o.pos=mul(UNITY_MATRIX_P,eye);
                o.key.y=weight;
                return o;
            }
            half4 frag(Data i):SV_Target
            {
                float r=dot(i.uv,i.uv);
                if(i.key.x<.5)return half4(.007,.004,.018,.48)*(1-smoothstep(.01,1,r));
                float2 d=abs(i.uv);
                float spark=1-smoothstep(.14,.35,d.x*1.3+d.y*.62+6*d.x*d.y);
                float glow=.29*exp(-r*5);
                float3 color=lerp(float3(1.46,.793,.257),float3(.22,1.22,1.27),step(.45,frac(i.key.x*.314)));
                return half4(color*(spark+glow)*i.key.y,0);
            }
            ENDCG
        }
    }
}
