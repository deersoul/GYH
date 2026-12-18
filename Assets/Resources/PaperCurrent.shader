Shader "GYH/PaperCurrent"
{
    SubShader
    {
        Tags {"Queue"="Transparent" "RenderType"="Transparent"}
        Pass
        {
            Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"
            float _Clock,_Direction,_Child;
            struct Data {float4 pos:SV_POSITION;float3 uv:TEXCOORD0;float life:TEXCOORD1;float4 tint:COLOR;};
            Data vert(float4 p:POSITION,float3 uv:TEXCOORD0,float4 c:COLOR)
            {
                Data o;
                o.tint=c;
                o.life=1;
                if(uv.z==7 && _Child<.5)
                {
                    float k=frac(p.y+.39*_Clock);
                    p.y=.08+k*1.28;
                    p.x+=.12*sin(_Clock+p.z*4);
                    o.life=sin(k*3.14159);
                    float4 eye=UnityObjectToViewPos(p).xyzz;
                    eye.w=1;
                    eye.xy+=uv.xy*.045*o.life;
                    o.pos=mul(UNITY_MATRIX_P,eye);
                }
                else
                {
                    p.y+=.024*sin(uv.y*3+_Clock*1.98);
                    o.pos=UnityObjectToClipPos(p);
                }
                o.uv=uv;
                return o;
            }
            half4 frag(Data i):SV_Target
            {
                if(_Child>.5)
                    return half4(float3(.07,.38,.54)+i.tint.rgb*float3(.43,.63,.58),.91);
                if(i.uv.z>6)return half4(1,.91,.58,i.life*(1-smoothstep(.05,.94,length(i.uv.xy))));
                float x=i.uv.x,z=i.uv.y,t=_Clock*_Direction;
                float v=z-t*1.72;
                float wave=sin(14*x+4*sin(v*.87)+.55*sin(z*5.4));
                float edgeDistance=abs(x+.022*wave+.047*sin(4*x+v*2.42));
                float edge=exp(-abs(edgeDistance-.79)*59)+.57*exp(-abs(edgeDistance-.884)*71);
                float eddy=sin(x*38+wave*2+4*sin(v*2));
                float ripple=pow(saturate(.5+.5*cos(v*4.3+abs(x)*3.8)),8);
                float3 col=float3(.026,.34,.43)+float3(.15,.31,.29)*(.65+.15*wave+.18*eddy);
                col+=float3(.38,.69,.54)*(edge+.64*ripple);
                return half4(col,(1-smoothstep(.83,.996,edgeDistance))*(.65+.3*edge+.15*ripple));
            }
            ENDCG
        }
    }
}
