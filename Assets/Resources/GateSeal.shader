Shader "GYH/GateSeal"
{
    SubShader
    {
        Tags { "Queue"="Transparent+8" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off Blend One One
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"
            float4 _Rite;
            struct V { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
            V vert(appdata_base a)
            {
                V o;o.pos=UnityObjectToClipPos(a.vertex);
                o.uv=a.texcoord.xy*float2(6.6,5.3)-float2(3.3,2.36);return o;
            }
            float thread(float d){return 1-smoothstep(.004,.016,abs(d));}
            half4 frag(V i):SV_Target
            {
                float t=_Rite.x,open=_Rite.y;
                float2 p=i.uv;
                float radius=length(p);
                float2 q=p/(.62+.43*smoothstep(.1,1.8,t)+open*2.12);
                float r=length(q);
                float a=atan2(q.y,q.x)+.47*t;
                float petal=.38+.49*pow(abs(cos(6*a)),.72);
                float lotus=thread(r-petal)+.66*thread(r-.41-.25*abs(cos(6*a+1.571)));
                float band=thread(r-.95)+thread(r-1.05)+thread(r-.18)+thread(r-.127);
                band+=.75*thread(r-1+.029*sin(a*36));
                float burst=exp(-4*abs(t-2.2));
                float rim=(lotus+band)*smoothstep(.24,1.67,t)*(1-smoothstep(2.3,3.18,t));
                float mask=(1-smoothstep(1.94,2.28,abs(p.y)))*(1-smoothstep(2.34,3.2,abs(p.x)));
                float x=abs(p.x);
                float gap=exp(-1.22*dot(p,p)/(.13+open*3.29));
                float rays=.61+.23*cos(39*a+t)+.21*sin(22*a-1.7*t);
                float flare=burst*(exp(-r*1.2)*rays+exp(-x*5)+.46*exp(-abs(p.y)*8));
                float haze=gap*(.18+.39*rays)*smoothstep(2.14,2.97,t)*(1-smoothstep(3.14,5.55,t));
                float3 gold=float3(1,.57,.14)*(rim+flare);
                return half4(mask*(gold+haze*float3(.52,.86,1)),1);
            }
            ENDCG
        }
    }
}
