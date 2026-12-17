Shader "GYH/SpellLight"
{
    SubShader
    {
        Tags {"Queue"="Transparent+14" "RenderType"="Transparent"}
        Pass
        {
            Cull Off ZWrite Off Blend One OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"
            #include "SpellInk.cginc"
            struct App {float4 pos:POSITION;float3 uv:TEXCOORD0;float4 color:COLOR;};
            struct Data {float4 pos:SV_POSITION;float3 uv:TEXCOORD0;float4 tint:COLOR;};
            Data vert(App i)
            {
                Data o;o.pos=UnityObjectToClipPos(i.pos);o.uv=i.uv;o.tint=i.color;return o;
            }
            float4 frag(Data i):SV_Target
            {
                float2 q=i.uv.xy;
                float r=length(q);
                float f=i.tint.a;
                float3 c=i.tint.rgb;
                int k=(int)(i.uv.z+.5);
                if(k==1)
                {
                    float lines=lotus(q);
                    float cloud=exp(-60*pow(abs(r-.82),2))*.18+max(0,1-r)*.16;
                    return float4(c*f*(lines*1.48+cloud),0);
                }
                if(k==2)
                {
                    float mask=1-smoothstep(.91,.99,max(abs(q.x),abs(q.y)));
                    float mark=seal(q);
                    return float4(lerp(c,float3(1,.86,.36),mark)*mask*f,mask*f*.92);
                }
                if(k==3)
                {
                    float dr=abs(r-.84);
                    return float4(c*f*(.34*exp(-dr*19)+stroke(dr,.014)),0);
                }
                if(k==5)return float4(c*f,f);
                if(k==4)
                {
                    float dust=pow(saturate(1-r*r),2)*f;
                    return float4(c*dust,dust*.42);
                }
                float v=1-saturate(r);
                return float4(c*f*(v*v+1.6*pow(v,7)),0);
            }
            ENDCG
        }
    }
}