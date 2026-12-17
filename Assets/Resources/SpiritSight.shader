Shader "GYH/SpiritSight"
{
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Cull Off
            ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Clock;
            float4 _Hero;
            struct Data { float4 pos:SV_POSITION; float4 color:COLOR; float3 p:TEXCOORD0; float3 light:TEXCOORD1; };
            Data vert(float4 p:POSITION,float4 c:COLOR,float3 uv:TEXCOORD0)
            {
                Data o;
                float3 w=mul(unity_ObjectToWorld,p).xyz;
                float phase=_Clock*1.8+w.z*.48;
                if(p.y>.1 && uv.z!=15)
                {
                    w.y+=.075*sin(phase);
                    w.x+=.042*sin(phase+w.y*2)+.08*sin(phase*1.2)*saturate(1.2-w.y);
                }
                o.p=w;
                o.pos=UnityWorldToClipPos(w);
                o.color=c;
                o.light=float3(uv.z,1-smoothstep(11,14,length(w.xz-_Hero.xz)),uv.y);
                return o;
            }
            float4 frag(Data i):SV_Target
            {
                float pulse=.5+.5*sin(3*_Clock+3*i.p.z);
                if(i.light.x>14)
                {
                    float3 normal=normalize(cross(ddy(i.p),ddx(i.p)));
                    float diffuse=abs(dot(normal,normalize(float3(.3,.86,.45))));
                    return float4(i.color.rgb*(.58+.44*diffuse),i.light.y);
                }
                if(i.light.x>8)return float4(i.color.rgb*1.6,i.light.y*(.06+.43*pow(1-i.light.z,4)));
                if(i.light.x>.5)
                    return float4(i.color.rgb*(1.65+.64*pulse),.88*i.light.y);
                float3 n=normalize(cross(ddy(i.p),ddx(i.p)));
                float edge=1-abs(dot(n,normalize(_WorldSpaceCameraPos-i.p)));
                float fade=smoothstep(.11,.98,i.p.y);
                float3 c=i.color.rgb+float3(.06,.47,.68)*(edge*edge+.62*(1-fade));
                return float4(c,i.light.y*fade*(.55+.16*edge+.05*pulse));
            }
            ENDCG
        }
    }
}
