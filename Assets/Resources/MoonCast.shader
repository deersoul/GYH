Shader "GYH/MoonCast"
{
    SubShader
    {
        Pass
        {
            Cull Off ZWrite Off ZTest Always
            Blend One One
            BlendOp Max
            ColorMask R
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _ShadowTile,_MoonRay;
            float _CastMode;
            sampler2D _Needles;
            struct App { float4 vertex:POSITION; float4 tint:COLOR; float3 uv:TEXCOORD0; };
            struct Data { float4 pos:SV_POSITION; float3 uv:TEXCOORD0; float height:TEXCOORD1; };
            Data vert(App i)
            {
                Data o;
                float3 p=mul(unity_ObjectToWorld,i.vertex).xyz;
                float2 xy=(p.xz+_MoonRay.xy*p.y-_ShadowTile.xy)*(_ShadowTile.z*2);
                #if UNITY_UV_STARTS_AT_TOP
                    xy.y=-xy.y;
                #endif
                o.pos=float4(xy,.5,1);
                o.height=p.y;
                o.uv=i.uv;
                if(_CastMode<.5)
                {
                    // Omit the horizon, water, ground, light sprites and small grass.
                    if(i.uv.z==5 || i.uv.z==6 || i.uv.z==29 || i.uv.z==10 || i.uv.z==39 ||
                        (i.uv.z==11 && p.y<.85) || (i.uv.z>=41 && i.uv.z<=45 && i.uv.z!=44))o.height=-1;
                }
                else if(_CastMode<1.5 && (i.tint.a<.7 || i.tint.a>.8))o.height=-1;
                return o;
            }
            float4 frag(Data i):SV_Target
            {
                clip(i.height-.047);
                if(_CastMode<.5 && i.uv.z==31 && i.uv.y>0)clip(tex2D(_Needles,i.uv.xy).a-.39);
                return saturate(i.height*.1);
            }
            ENDCG
        }
    }
}
