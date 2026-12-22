Shader "GYH/FoxCoat"
{
    SubShader
    {
        Tags { "Queue"="Transparent-20" "RenderType"="Transparent" "DisableBatching"="True" }
        Pass
        {
            Cull Off ZWrite Off Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            #include "FoxCoat.cginc"
            float4x4 _CoatPose[7];
            struct Data
            {
                float4 pos:SV_POSITION;
                float4 uv:TEXCOORD0;
                half4 tint:COLOR;
            };
            Data vert(float4 p:POSITION,float4 uv:TEXCOORD0,float2 plume:TEXCOORD1,float3 n:NORMAL)
            {
                Data o;
                int id=(int)uv.z;
                bool tail=id>=2 && id<=4;
                float t=plume.x;
                if(tail)p.xyz=windPlume(p.xyz,t);
                float4 local=mul(_CoatPose[id],p);
                float3 world=mul(unity_ObjectToWorld,local).xyz;
                float3 normal=UnityObjectToWorldNormal(mul((float3x3)_CoatPose[id],n));
                float3 view=normalize(_WorldSpaceCameraPos-world);
                float rim=1-saturate(abs(dot(normal,view)));
                float sun=saturate(dot(normal,float3(-.47,.83,-.39))*.55+.52);
                float3 c=lerp(float3(.42,.463,.591),float3(.919,.881,.819),sun);
                if(tail)c=plumeDye(t+.07*(uv.w-.38),t)*(.76+.24*sun);
                c+=rim*rim*(tail?float3(.077,.217,.246):float3(.128,.153,.19));
                c*=.80+.19*uv.w+.164*uv.y;
                o.pos=UnityObjectToClipPos(local);
                o.uv=float4(uv.xy,uv.w,plume.y);
                float fade=1-smoothstep(5.5,12,length(_WorldSpaceCameraPos-world));
                float opacity=tail?.35+.54*smoothstep(.0,.086,abs(t-.60)):.96;
                o.tint=half4(min(c,tail?float3(.83,1.03,1.06):float3(.83,.815,.845)),opacity*fade);
                return o;
            }
            half4 frag(Data i):SV_Target
            {
                float x=i.uv.x,y=i.uv.y,seed=i.uv.z;
                float2 st=float2(seed+x*i.uv.w*3.1,seed+.36*y);
                half4 f=tex2D(_Grain,st);
                half side=1-smoothstep(.24,.99,abs(x));
                half tip=1-smoothstep(.34+.38*f.b,1.,y+.15*(1-f.b));
                half alpha=side*tip*smoothstep(.0,.19,y)*f.a*i.tint.a;
                return half4(i.tint.rgb*(.778+.246*f.r+.14*f.g),alpha);
            }
            ENDCG
        }
    }
}
