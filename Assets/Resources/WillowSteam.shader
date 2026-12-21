Shader "GYH/WillowSteam"
{
 SubShader
 {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" }
  Pass
  {
   Blend SrcAlpha OneMinusSrcAlpha
   ZWrite Off Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   struct Data { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
   Data vert(float4 p:POSITION,float2 uv:TEXCOORD0)
   {
     Data o;o.pos=UnityObjectToClipPos(p);o.uv=uv;return o;
   }
   fixed4 frag(Data i):SV_Target
   {
     float y=i.uv.y,x=i.uv.x-.5,t=_Time.y;
     float density=0;
     for(int k=0;k<3;k++)
     {
       float b=17*y-1.9*t+k*2.1;
       float w=.024+.078*y;
       float d=(x-.183*(k-1)-(.011+.048*y)*sin(b)-.033*sin(8*y+1.67*k-.79*t))/w;
       density+=exp(-d*d)*(.64+.29*cos(b+4*y));
     }
     return fixed4(1,.964,.86,.38*density*smoothstep(0,.13,y)*(1-smoothstep(.09,.95,y)));
   }
   ENDCG
  }
 }
}
