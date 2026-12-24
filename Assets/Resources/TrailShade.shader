Shader "GYH/TrailShade"
{
    Properties
    {
        _Color ("Tint",Color)=(1,1,1,1)
        _Visibility ("Visibility",Range(0,1))=1
    }
    SubShader
    {
        Tags {"Queue"="Transparent-10" "RenderType"="Transparent"}
        Pass
        {
            Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _Color;
            float _Visibility;
            struct v2f { float4 pos:SV_POSITION; float3 world:TEXCOORD0; float3 normal:TEXCOORD1; };
            v2f vert(appdata_base v)
            {
                v2f o;
                o.pos=UnityObjectToClipPos(v.vertex);
                o.world=mul(unity_ObjectToWorld,v.vertex).xyz;
                o.normal=UnityObjectToWorldNormal(v.normal);
                return o;
            }
            half4 frag(v2f i):SV_Target
            {
                float3 n=normalize(cross(ddy(i.world),ddx(i.world))+float3(0,.00000001,0));
                half edge=1-saturate(abs(dot(n,normalize(_WorldSpaceCameraPos-i.world))));
                float h=i.world.y+.1*sin(i.world.x*6+i.world.z*4+_Time.y*3);
                return half4(_Color.rgb+half3(.19,.4,.47)*edge*edge,
                    _Visibility*_Color.a*smoothstep(.02,.85,h)*(.64+.36*edge));
            }
            ENDCG
        }
    }
}
