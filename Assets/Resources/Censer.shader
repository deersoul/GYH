Shader "GYH/Censer"
{
 SubShader
 {
  Tags { "RenderType"="Opaque" }
  Pass
  {
   Cull Off
   CGPROGRAM
   #pragma vertex vert
   #pragma fragment frag
   #pragma target 3.0
   #include "UnityCG.cginc"
   struct App {float4 v:POSITION;float3 n:NORMAL;float4 uv:TEXCOORD0;fixed4 tint:COLOR;};
   struct Data {float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float4 uv:TEXCOORD2;fixed4 tint:COLOR;};
   Data vert(App i)
   {
     Data o;
     o.pos=UnityObjectToClipPos(i.v);
     o.p=i.v.xyz;o.n=i.n;o.uv=i.uv;o.tint=i.tint;
     return o;
   }
   float hash(float2 p)
   {
     float3 f=frac(p.xyx*float3(.1031,.11369,.13787));
     f+=dot(f,f.yzx+19.19);
     return frac((f.x+f.y)*f.z);
   }
   float mote(float2 p)
   {
     float2 b=floor(p),f=frac(p);
     f=f*f*(3-2*f);
     return lerp(lerp(hash(b),hash(b+float2(1,0)),f.x),lerp(hash(b+float2(0,1)),hash(b+1),f.x),f.y);
   }
   float bell(float d){return exp(-d*d);}
   float lantern(float3 p,float3 n,float3 v,float side)
   {
     float3 l=normalize(float3(.733*side,.327,.095)-p);
     float gloss=saturate(dot(reflect(-v,n),l));
     return .26*saturate(dot(n,l))+.57*pow(gloss,12)+.94*pow(gloss,68);
   }
   fixed4 frag(Data i):SV_Target
   {
     float3 p=i.p,v=normalize(ObjSpaceViewDir(float4(p,1))),n=normalize(i.n+.000001);
     if(dot(n,v)<0)n=-n;
     float2 q=p.xz+float2(.81,1.17)*p.y;
     float grain=hash(floor(q*1384))-.5;
     float3 moon=float3(.49,.63,.89);
     float3 flame=float3(1,.66,.28);
     float3 albedo=i.tint.rgb;
     float diffuse=.33+.5*saturate(dot(n,float3(.14,.79,.58)));
     int k=(int)round(i.uv.z);
     if(k==8)
     {
        float heat=.81+.19*sin(_Time.y*3+i.uv.w*4.6);
        return float4(1.9,.52*heat+.16*grain,.057,1);
     }
     if(k==1)
     {
        float2 q2=float2(abs(p.x)-.733,p.z-.095);
        float h=i.uv.y;
        float flicker=.021*sin(_Time.y*2.67+p.x*4)+.013*sin(_Time.y*5.9);
        float body=bell((h-.45-flicker)*3.27);
        float paper=mote(i.uv.xy*float2(42,79))-.5;
        float warm=.53+.34*body+.071*grain+.08*paper+.031*sin(73*q2.y)+flicker;
        return float4(1.08+.33*warm,warm,.106+warm*warm*.41,1);
     }
     if(k==6)
     {
        float edge=pow(1-saturate(dot(v,n)),2);
        float spec=pow(saturate(dot(n,normalize(v+normalize(float3(-.26,.75,.63))))),22);
        float light=bell((p.y-.315)*5);
        return float4(albedo*(diffuse+.47*light+.12*grain)+flame*(edge*.11+spec*.36+.16*light),1);
     }
     if(k==4)
     {
       float r=length(p.xz);
       float tarnish=mote(q*32)*.53+.47*mote(q*121);
       float wear=smoothstep(.51,.91,tarnish+grain*.12);
       float dark=1-.55*bell((p.y-.21)*108)-.35*bell((p.y-.045)*120);
       albedo=lerp(albedo,float3(.067,.181,.158),wear*.52);
       float3 l=normalize(float3(-.23,.61,.74));
       float shine=pow(saturate(dot(normalize(l+v),n)),26);
       float rim=pow(1-saturate(dot(n,v)),3);
       float lamps=lantern(p,n,v,-1)+lantern(p,n,v,1);
       float etch=smoothstep(.147,.149,p.y)*(1-smoothstep(.191,.193,p.y))*step(.211,r);
       float2 unit=p.xz/max(.0001,r);
       float a=atan2(unit.x,unit.y)*14;
       float y=(p.y-.169)*60;
       float petal=abs(abs(y)-.69*abs(cos(a)));
       float lace=(1-smoothstep(.054,.16,petal))*etch;
       albedo=lerp(albedo,float3(.123,.233,.201),etch*.84);
       albedo=lerp(albedo,float3(.91,.645,.285),lace);
       float3 rgb=albedo*(.76*diffuse+flame*lamps+.075)*dark;
       rgb+=((shine*.58+rim*.22)*moon+flame*.33*lamps)*(1-wear*.69);
       rgb*=.91+grain*.093+.055*sin(p.y*1230);
       rgb*=.48+.52*smoothstep(.0,.038,p.y);
       if(r<.199 && p.y>.177)rgb*=.55;
       return float4(rgb,1);
     }
     if(k==3)
     {
       float dust=.8+.19*grain+.23*mote(q*91);
       if(p.y<.27)
       {
         dust*=1-.51*smoothstep(.138,.191,length(p.xz));
         dust*=1-.51*bell(length(p.xz-float2(-.04,.004))*66)
                -.54*bell(length(p.xz-float2(-.004,-.021))*66)-.52*bell(length(p.xz-float2(.035,.017))*66);
       }
       return float4(albedo*dust*(diffuse+.17),1);
     }
     return float4(albedo*(.3+diffuse+grain*.13),1);
   }
   ENDCG
  }
 }
}
