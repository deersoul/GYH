Shader "GYH/WillowMeal"
{
 SubShader
 {
  Pass
  {
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.5
   #include "UnityCG.cginc"
   struct App { float4 p:POSITION; float3 n:NORMAL; float4 uv:TEXCOORD0; fixed4 col:COLOR; };
   struct Data { float4 pos:SV_POSITION; float3 p:TEXCOORD0; float3 n:TEXCOORD1; float4 uv:TEXCOORD2; float3 view:TEXCOORD3; fixed4 col:COLOR; };
   Data vert(App i)
   {
     Data o;
     o.pos=UnityObjectToClipPos(i.p);o.p=i.p.xyz;o.uv=i.uv;
     o.n=i.n;o.view=ObjSpaceViewDir(i.p);o.col=i.col;
     return o;
   }
   float hash(float2 p)
   {
     float3 q=frac(float3(p.xyx)*float3(.1031,.11369,.13787));
     q+=dot(q,q.yzx+19.19);
     return frac((q.x+q.y)*q.z);
   }
   float grain(float2 p)
   {
     float2 g=floor(p),t=smoothstep(0,1,frac(p));
     return lerp(lerp(hash(g),hash(g+float2(1,0)),t.x),lerp(hash(g+float2(0,1)),hash(g+1),t.x),t.y);
   }
   float shadow(float2 p,float x,float z,float a)
   {
     float2 q=p-float2(x,z);
     q.x-=q.y*a;
     float d=length(q*float2(1,.72));
     float h=length(float2(q.x,q.y+clamp(-q.y,.071,.444)));
     return max(1-smoothstep(.013,.084,d),.7*(1-smoothstep(.006,.039,h)));
   }
   fixed4 frag(Data i):SV_Target
   {
     float3 v=normalize(i.view),n=normalize(i.n+.00001);
     if(dot(n,v)<0)n=-n;
     float3 p=i.p;
     float3 l=normalize(float3(.49,1,.65));
     float3 c=i.col.rgb;
     float nd=saturate(dot(l,n)*.66+.34);
     float3 h=normalize(v+l);
     float d=length(p.xz),glint=saturate(dot(n,h));
     float3 r=reflect(-v,n);
     int part=(int)round(i.uv.w);
     if(part==0)
     {
       float2 w=mul(float2x2(.982,-.189,.189,.982),p.xz);
       float k=grain(w*float2(18,3)),groove=grain(w*float2(224,7)+k*4);
       c*=.52+.46*k+.26*groove+.047*sin(w.x*452+38*k+groove*5);
       float ao=1-smoothstep(.072,.222,length(w+float2(.017,.027)));
       float cut=max(shadow(w,-.303,.186,-.07),shadow(w,-.431,.218,.052));
       return fixed4(c*(.68+.39*nd)*(1-.69*ao)*(1-.64*cut),1);
     }
     if(part>=4)
     {
       float lines=grain(float2(i.uv.x*93,i.uv.y*7));
       float sky=smoothstep(-.16,.39,r.y);
       float window=smoothstep(.49,.92,r.z)*(.65+.35*sin(27*r.x));
       float3 brass=c*(.215+.36*sky+.13*nd+.064*lines);
       brass+=float3(.93,.67,.32)*(window*.45+pow(glint,25)*.21);
       brass+=float3(.29,.47,.56)*smoothstep(.24,.88,-r.x)*.64;
       brass+=float3(.59,.44,.29)*pow(glint,182)*.61;
       return fixed4(brass,1);
     }
     if(part==1)
     {
       float ao=smoothstep(.269,.447,p.y);
       c*=float3(.60,.71,.78)+float3(.55,.44,.29)*nd;
       c*=.62+.38*ao;
       c+=float3(.93,.79,.57)*pow(glint,54)*.78;
       c+=float3(.19,.29,.34)*pow(1-saturate(dot(n,v)),4);
       return fixed4(c,1);
     }
     float pulp=grain(p.xz*197);
     if(part==2 && i.uv.z<.5)c*=.91+.14*pulp+.055*grain(p.xz*66);
     c*=.65+.188*nd;
     c*=1-.31*smoothstep(.171,.203,d);
     c+=pow(glint,98)*.116;
     return fixed4(c,1);
   }
   ENDCG
  }
 }
}
