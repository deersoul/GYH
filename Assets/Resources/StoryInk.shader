Shader "GYH/StoryInk"
{
    Properties { _MainTex("Page", 2D)="white"{} }
    SubShader
    {
        Pass
        {
            ZWrite Off ZTest Always Cull Off Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _MainTex;
            float _Glyph;
            struct Input {float4 p:POSITION;float2 uv:TEXCOORD0;float4 c:COLOR;};
            struct Output {float4 p:SV_POSITION;float2 uv:TEXCOORD0;float4 c:COLOR;};
            Output vert(Input v){ Output o;o.p=UnityObjectToClipPos(v.p);o.uv=v.uv;o.c=v.c;return o; }
            fixed4 frag(Output i):SV_Target
            {
                float4 s=tex2D(_MainTex,i.uv);
                return float4(lerp(s.rgb,float3(1,1,1),_Glyph),s.a)*i.c;
            }
            ENDCG
        }
    }
}