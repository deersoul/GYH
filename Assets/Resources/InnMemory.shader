Shader "GYH/InnMemory"
{
 SubShader
 {
  Pass
  {
   Cull Off
   CGPROGRAM
   #pragma target 3.0
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   float _Dawn;
   float4 _Bowl;
   struct Data {float4 clip:SV_POSITION; float3 p:TEXCOORD0; fixed3 col:COLOR; float kind:TEXCOORD1;};
   Data vert(float4 p:POSITION,float4 color:COLOR,float3 uv:TEXCOORD0)
   {
       Data o;
       o.clip=UnityObjectToClipPos(p);
       o.p=mul(unity_ObjectToWorld,p).xyz-float3(0,14,-20);
       o.kind=uv.z;o.col=color.rgb;
       return o;
   }
   float hash(float2 p)
   {
       float3 q=frac(p.xyx*.1031);
       q+=dot(q,q.yzx+31.32);
       return frac((q.x+q.y)*q.z);
   }
   float grain(float2 p)
   {
       float2 k=floor(p),f=smoothstep(0,1,frac(p));
       return lerp(lerp(hash(k),hash(k+float2(1,0)),f.x),lerp(hash(k+float2(0,1)),hash(k+1),f.x),f.y);
   }
   fixed4 frag(Data i):SV_Target
   {
       float3 p=i.p;
       float3 n=normalize(cross(ddy(p),ddx(p)));
       float2 uv=abs(n.y)>.65?p.xz:p.xy;
       float wobble=grain(uv*float2(4,14));
       float3 c=i.col;
       float2 q=float2(abs(p.x)-1.13,p.y-.39);
       float glow=1/(1+4*(dot(q,q)+pow(abs(p.z+.35),2)));
       float pulse=1+.028*sin(_Time.y*4)+.018*sin(_Time.y*7.2);
       if(abs(i.kind-6)<.1)
       {
           float2 rain=float2(p.x*76,p.y*2.6);
           rain.y+=_Time.y*3.6+hash(floor(rain.x).xx)*24;
           float streak=smoothstep(.84,1,frac(rain.y))*step(.86,hash(floor(rain)));
           return float4(lerp(c*.56,float3(1,.8,.55),_Dawn)+streak*.26,1);
       }
       if(abs(i.kind-8)<.1)return float4(c*.68,1);
       if(abs(i.kind-7)<.1)return float4(c*pulse*(1.12+.12*cos(p.y*11)),1);
       if(abs(i.kind-3)<.1)
       {
           float paper=.63+.13*grain(uv*2)+.102*hash(floor(uv*413));
           float streak=grain(float2(uv.x*161,uv.y*2.9+_Time.y*3.4));
           float3 light=c.r<c.b?lerp(c*(.8+.27*streak),float3(1.8,1.3,.8),_Dawn):c*(.88+.38*glow+.33*_Dawn);
           return float4(light*paper,1);
       }
       if(abs(i.kind-12)<.1)
       {
           float fibre=grain(float2(uv.x*6,uv.y*335+9*wobble));
           c*=.73+.25*fibre+.16*wobble;
           if(abs(p.y-.264)<.002)
           {
               float dist=min(distance(p.xz,_Bowl.xy),distance(p.xz,_Bowl.zw));
               c*=.37+.63*smoothstep(.04,.154,dist);
           }
           if(p.y<.03)c*=.45+.55*smoothstep(.33,1,length(p.xz));
       }
       return float4(c*(.51+.33*abs(n.y)+glow*float3(1,.78,.52)*pulse)+glow*float3(.19,.07,.018),1);
   }
   ENDCG
  }
 }
}