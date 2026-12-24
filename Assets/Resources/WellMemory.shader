Shader "GYH/WellMemory"
{
    Properties { _Portrait("Father",2D)="black"{} }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _Portrait;
            float _Reveal;
            struct Vertex { float4 pos:SV_POSITION; float2 xy:TEXCOORD0; };
            Vertex vert(float4 p:POSITION)
            {
                Vertex o;
                o.pos=UnityObjectToClipPos(p);
                o.xy=p.zx;
                return o;
            }
            fixed4 frag(Vertex i):SV_Target
            {
                float2 p=i.xy;
                float t=_Time.y;
                float d=length(p);
                float wave=sin(p.y*71+t*1.4+p.x*4)+.46*sin(p.y*125-t*2.6);
                float ripple=sin(d*44-t*3.3+wave*.34+.48*sin(p.x*19+t));
                float reeds=sin(p.x*30+p.y*6+t*.37+wave*.9);
                float2 uv=.5+p*float2(1.25,1.34)+float2(.003*wave,.0023*ripple);
                float4 face=tex2D(_Portrait,uv);
                float soft=1-smoothstep(.22,.46,d);
                float3 water=lerp(float3(.021,.058,.087),float3(.114,.268,.313),.52+.18*ripple+.13*wave);
                water=lerp(water,face.rgb*float3(.88,1.01,1.1)+float3(.016,.052,.061),_Reveal*soft*face.a);
                float crest=pow(saturate(ripple),12)*smoothstep(.13,.43,d)*(.45+.35*reeds);
                float sparks=pow(saturate((wave+.28*ripple)*.61),9);
                water+=float3(.42,.73,.86)*(.31*crest+.20*sparks);
                water+=float3(.19,.14,.09)*smoothstep(.25,.5,d)*saturate(.83*reeds+.3*wave);
                return float4(water*(1-.65*smoothstep(.49,.62,d)),1);
            }
            ENDCG
        }
    }
}
