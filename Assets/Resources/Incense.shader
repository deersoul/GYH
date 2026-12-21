Shader "GYH/Incense"
{
 SubShader
 {
  Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
  Pass
  {
   ZWrite Off Cull Off Blend SrcAlpha OneMinusSrcAlpha
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   struct Data {float4 pos:SV_POSITION;float4 uv:TEXCOORD0;float fade:TEXCOORD1;};
   Data vert(float4 p:POSITION,float4 uv:TEXCOORD0)
   {
     Data o;
     o.uv=uv;
     float t=_Time.y;
     float3 view=ObjSpaceViewDir(p);
     float dist=length(view);
     o.fade=1-smoothstep(8,18,dist);
     float3 side=normalize(float3(view.z,0,-view.x)+.00001);
     float3 up=normalize(cross(view,side));
     if(uv.z==2)
     {
        // Sample a rising plume at the time each wisp left the coal.
        float h=uv.y,phase=2.19*uv.w+.34*unity_ObjectToWorld._m03;
        float w=t-(4.62+.42*uv.w)*h;
        float drift=.096*sin(.86*w)+.078*sin(1.71*w+.81);
        float swirl=sin(2.36*w+phase)+.33*sin(4.62*w+phase);
        p.x+=h*(.058+drift)+h*(.026+h*.114)*swirl;
        p.z+=h*(.051*sin(1.6*w+phase)+.057*swirl);
        float radius=.005+.058*h+.087*h*h+.0017*min(dist,9);
        p.xyz+=side*((uv.x*2-1)*radius);
     }
     else if(uv.z==6)
     {
        p.xyz+=side*(uv.x-.5)*.94+up*(uv.y-.5)*1.07;
     }
     else if(uv.z==8)
     {
        p.xyz+=(side*(uv.x-.5)+up*(uv.y-.5))*.127;
     }
     o.pos=UnityObjectToClipPos(p);
     return o;
   }
   float plume(float x){return exp(-x*x);}
   fixed4 frag(Data i):SV_Target
   {
     float2 uv=i.uv.xy*2-1;
     float t=_Time.y,phase=i.uv.w*2.19;
     if(i.uv.z<.5)
        return float4(.049,.021,.02,.82*(1-smoothstep(.38,1,length(uv))));
     if(i.uv.z<1.5)
        return float4(.94,.39,.094,.285*plume(uv.y*1.2)*plume(uv.x*1.4)*(1-smoothstep(.66,1,length(uv))));
     if(i.uv.z>5 && i.uv.z<7)
        return float4(1,.47,.13,.24*plume(2.15*length(uv))*i.fade);
     if(i.uv.z>7)
     {
        float d=length(uv);
        float bloom=.84+.13*sin(3*t+phase)+.03*sin(9*t);
        return float4(1,.31+.45*plume(d*6),.076,bloom*(.79*plume(d*6)+.37*plume(d*2.26))*i.fade);
     }
     float h=i.uv.y,w=t-h*(4.62+.42*i.uv.w);
     float x=uv.x-.37*h*sin(4.8*w+phase);
     float drift=.59+.33*sin(1.91*w+phase)+.08*sin(6*w);
     float silk=plume(x*(4.6-2.6*h))+.36*plume(2.37*(x-.44*sin(w*2.8+phase)));
     float alpha=(.345-.155*h)*silk*(.43+drift)*smoothstep(0,.045,h)*(1-smoothstep(.25,.98,h));
     alpha*=1-smoothstep(.67,1,abs(uv.x));
     return float4(lerp(float3(.97,.85,.727),float3(.722,.822,.883),smoothstep(0,.44,h)),alpha*i.fade);
   }
   ENDCG
  }
 }
}
