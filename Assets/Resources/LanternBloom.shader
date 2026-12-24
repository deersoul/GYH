Shader "GYH/LanternBloom"
{
    Properties { _MainTex ("Scene",2D)="white"{} }
    SubShader
    {
        Cull Off ZWrite Off ZTest Always
        CGINCLUDE
        float3 _LedgerGrade;
        #include "UnityCG.cginc"
        sampler2D _MainTex,_Near,_Far;
        float4 _MainTex_TexelSize;
        half4 extract(v2f_img i):SV_Target
        {
            float3 c=tex2D(_MainTex,i.uv).rgb;
            return half4(c*smoothstep(.76,1,max(c.r,max(c.g,c.b))),1);
        }
        half4 blur(v2f_img i):SV_Target
        {
            float2 a=_MainTex_TexelSize.xy*1.65,b=float2(a.x,-a.y);
            float3 c=tex2D(_MainTex,i.uv).rgb*2;
            c+=tex2D(_MainTex,i.uv+a).rgb+tex2D(_MainTex,i.uv-a).rgb;
            c+=tex2D(_MainTex,i.uv+b).rgb+tex2D(_MainTex,i.uv-b).rgb;
            c+=tex2D(_MainTex,i.uv+a*float2(1.75,0)).rgb+tex2D(_MainTex,i.uv-a*float2(1.75,0)).rgb;
            c+=tex2D(_MainTex,i.uv+a*float2(0,1.75)).rgb+tex2D(_MainTex,i.uv-a*float2(0,1.75)).rgb;
            return half4(c*.1,1);
        }
        half4 composite(v2f_img i):SV_Target
        {
            float2 uv=i.uv;
            float3 rgb=tex2D(_MainTex,uv).rgb;
            #if UNITY_UV_STARTS_AT_TOP
            if(_MainTex_TexelSize.y<0) uv.y=1-uv.y;
            #endif
            float3 glow=tex2D(_Near,uv).rgb*.28+tex2D(_Far,uv).rgb*.62;
            float2 q=uv-.5;
            float v=1-.49*dot(q,q);
            half3 lit=(rgb+glow*(1-rgb*.55))*v;
            half lum=dot(lit,half3(.299,.587,.114));
            half red=saturate((lit.r-max(lit.g,lit.b))*3);
            lit=lerp(lit,lum*half3(.93,.97,1.07),_LedgerGrade.x*(1-red)*.96);
            half3 paper=lerp(lit,lum*half3(1.25,1.01,.74)+half3(.115,.062,.025),.76-.51*smoothstep(.11,.45,lit.r-lit.g));
            half3 river=lum*half3(.37,.85,1.13)+half3(.012,.066,.09);
            return half4(lerp(lit,lerp(paper,river,_LedgerGrade.z)*(1-.94*dot(q,q)),_LedgerGrade.y),1);
        }
        ENDCG
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment extract
            ENDCG
        }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment blur
            ENDCG
        }
        Pass
        {
            CGPROGRAM
            #pragma vertex vert_img
            #pragma fragment composite
            ENDCG
        }
    }
}
