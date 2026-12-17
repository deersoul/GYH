Shader "GYH/Medallion"
{
    Properties { _MainTex ("Icons",2D)="black"{} }
    SubShader { Pass {
        ZWrite Off Cull Off ZTest Always
        CGPROGRAM
        #pragma vertex vert_img
        #pragma fragment frag
        #include "UnityCG.cginc"
        #include "SpellInk.cginc"
        sampler2D _MainTex;
        float _Index;
        half4 frag(v2f_img i):SV_Target
        {
            float2 p=i.uv-.5;
            if(_Index>2.5)
            {
                float2 z=p*2;
                float r=length(z);
                float3 gold=float3(1,.74,.36);
                float motif=lotus(z*1.29);
                float3 tone=gold;
                if(_Index>3.5)
                {
                    float2 paper=float2(.96*z.x-.28*z.y,.28*z.x+.96*z.y);
                    motif=seal(paper*float2(2.72,1.51));
                    tone=float3(1,.239,.128);
                }
                float3 metal=gold*(.53+.27*z.y+.18*z.x+.34*pow(abs(z.y),6));
                float3 c=float3(.061,.042,.056)+tone*(.19*saturate(1-r)+motif);
                c+=metal*(stroke(r-.934,.027)+stroke(r-.862,.009));
                c+=float3(.88,.76,.57)*stroke(r-.969,.004);
                return half4(c,1-smoothstep(.974,.997,r));
            }
            float2 q=(p*.91+float2(.5+_Index,.505))/float2(3,1);
            return half4(tex2D(_MainTex,q).rgb,1-smoothstep(.49,.499,length(p)));
        }
        ENDCG
    }}
}
