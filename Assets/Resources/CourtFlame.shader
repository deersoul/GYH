Shader "GYH/CourtFlame"
{
    SubShader
    {
        Tags {"Queue"="Transparent" "RenderType"="Transparent"}
        Pass
        {
            Blend One One
            ZWrite Off
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Judgment;
            struct A { float4 p:POSITION; float3 uv:TEXCOORD0; };
            struct O { float4 pos:SV_POSITION;float4 uv:TEXCOORD0; };
            O vert(A i)
            {
                O o;
                float3 p=i.p.xyz;
                float w=i.uv.x-.5;
                if(i.uv.z==17)
                {
                    p.z-=1.54*w;
                    p+=UNITY_MATRIX_V[0].xyz*(1.54*w);
                }
                else
                {
                    p.x+=.41*sin(_Time.y+p.z);
                    p.y+=1.02*sin(_Time.y*.74+16*p.z);
                }
                o.uv=float4(w,i.uv.y,i.uv.z,p.z);
                o.pos=UnityObjectToClipPos(float4(p,1));
                return o;
            }
            fixed4 frag(O i):SV_Target
            {
                float t=_Time.y*3+i.uv.w;
                float3 c=lerp(float3(.048,.65,1),float3(1,.21,.041),_Judgment);
                if(i.uv.z<12)
                {
                    float2 v=i.uv.xy-float2(0,.5);
                    return float4(c*saturate(1-2*length(v))*(.68+.49*sin(t)),1);
                }
                float2 p=i.uv.xy-float2(0,.36);
                float halo=exp2(-17*dot(p,p));
                p.x+=p.y*(.18*sin(t+13*p.y)+.12*sin(1.7*t-7*p.y));
                float w=max(.025,.185-.36*p.y);
                float d=length(float2(p.x/w,p.y*2.8));
                float core=saturate(1-d)*smoothstep(-.14,.025,p.y);
                float strand=saturate(1-7*abs(d-.8))*saturate(p.y*8);
                return float4(c*(halo*.27+core*1.9+strand*.43)+core*core,1);
            }
            ENDCG
        }
    }
}