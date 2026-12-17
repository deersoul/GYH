Shader "GYH/Tiger"
{
    SubShader
    {
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Hit, _Anger, _Reveal;
            struct Data { float4 pos:SV_POSITION; float3 p:TEXCOORD0; float4 color:COLOR; };
            Data vert(float4 p:POSITION, float4 c:COLOR)
            {
                Data o;
                o.pos=UnityObjectToClipPos(p);
                o.p=mul(unity_ObjectToWorld,p).xyz;
                o.color=c;
                return o;
            }
            float4 frag(Data i):SV_Target
            {
                float3 v=normalize(_WorldSpaceCameraPos-i.p);
                float3 n=normalize(cross(ddy(i.p),ddx(i.p)));
                if(dot(n,v)<0)n=-n;
                float rim=pow(saturate(1-dot(n,v)),2.6);
                float3 moon=float3(.41,.58,.79)+saturate(dot(n,normalize(float3(.35,.8,.45))))*float3(.61,.53,.35);
                float3 edge=lerp(float3(.15,.72,.98),float3(1,.27,.13),_Anger);
                float3 c=i.color.rgb*moon+rim*edge*.4;
                c+=_Reveal*float3(.08,.68,.54)*rim;
                if(i.color.a>.5)c=i.color.g>.45?edge*2.7:float3(1.8,.19,.07);
                return float4(lerp(c,float3(1,.72,.42),_Hit*.62),1);
            }
            ENDCG
        }
    }
}
