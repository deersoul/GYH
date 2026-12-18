Shader "GYH/Fox"
{
    SubShader
    {
        Tags {"RenderType"="Opaque"}
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct Data {float4 pos:SV_POSITION;float3 color:COLOR;float3 p:TEXCOORD0;};
            Data vert(float4 p:POSITION,float4 c:COLOR)
            {
                Data o;
                o.pos=UnityObjectToClipPos(p);
                o.color=c.rgb;
                o.p=mul(unity_ObjectToWorld,p).xyz;
                return o;
            }
            half4 frag(Data i):SV_Target
            {
                float3 n=normalize(cross(ddx(i.p),ddy(i.p)));
                float3 view=normalize(_WorldSpaceCameraPos-i.p);
                if(dot(n,view)<0)n=-n;
                float rim=pow(saturate(1-dot(n,view)),2.5);
                float3 c=i.color;
                float fur=smoothstep(.34,.66,min(c.g,c.b));
                c=lerp(c,c*.53+float3(.228,.235,.277),fur);
                c*=.87+.13*saturate(n.y+.34);
                c+=fur*(rim*float3(.052,.136,.184)+float3(.01,.018,.036));
                if(i.color.g>i.color.r*1.26)c+=float3(.03,.145,.156);
                return half4(min(c,float3(.814,.857,.902)),1);
            }
            ENDCG
        }
    }
}
