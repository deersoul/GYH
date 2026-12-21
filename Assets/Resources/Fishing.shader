Shader "GYH/Fishing"
{
 Properties { _Species("Species",Float)=-1 }
 SubShader { Tags { "RenderType"="Opaque" }
 Pass {
 Cull Off
 CGPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #pragma target 3.0
 #include "UnityCG.cginc"
 float _Species;
 struct Data {float4 pos:SV_POSITION; float3 uv:TEXCOORD0; float3 n:TEXCOORD1;float3 view:TEXCOORD2;float3 p:TEXCOORD3;fixed4 col:COLOR;};
 Data vert(float4 p:POSITION,float3 normal:NORMAL,float3 uv:TEXCOORD0,fixed4 col:COLOR)
 {
    Data o;
    o.p=p.xyz;
    if(_Species>=0)p.z+=.115*pow(saturate(.49-p.x),2)*sin(5*_Time.y+6*p.x);
    o.pos=UnityObjectToClipPos(p);o.uv=uv;o.col=col;o.n=UnityObjectToWorldNormal(normal);o.view=WorldSpaceViewDir(p);return o;
 }
 float4 frag(Data i):SV_Target
 {
    float3 n=normalize(i.n),v=normalize(i.view);
    n=dot(n,v)<0?-n:n;
    float3 c=i.col.rgb;
    float3 p=i.p;
    float rim=pow(1-saturate(dot(n,v)),2.5);
    float2 uv=i.uv.xy;
    float y=cos(uv.y*6.283185);
    if(i.uv.z>3.5)return float4(c*1.9,1);
    if(i.uv.z>2.5){
        c*=.79+.15*sin(74*p.y+13*sin(p.x*12)+4*sin(42*p.z))+.21*frac(sin(dot(floor(p*165),float3(11,37,7)))*251.55);
    }else if(i.uv.z>1.5){
        c*=.49+.23*smoothstep(.1,.92,sin(uv.x*120))+.215*uv.y;
        c+=.24*smoothstep(.82,1,uv.y);
    }else if(i.uv.z>.5){
        float x=uv.x;
        if(_Species==9)c=lerp(c,float3(.96,.18,.055),smoothstep(.1,.21,sin(x*23+y*2)+sin(x*31-y*5)));
        c=lerp(c,float3(1,.92,.74),.76*smoothstep(.08,.98,-y));
        c*=1-.47*smoothstep(.2,.94,y);
        if(_Species==8)c*=1-.84*smoothstep(-.2,.16,sin(41*x+1.5*y*y))*smoothstep(-1,-.32,y);
        if(_Species==7 && y>0 && x<.7)c+=float3(0,.48,.63)*(1-smoothstep(.07,.165,length(frac(float2(x*16,y*4))-.5)));
        if(_Species==1)c+=float3(.39,.1,.06)*(1-smoothstep(0,.25,abs(y+.1)));
        float2 scale=float2(x*26,y*8);
        scale.x+=.5*floor(scale.y);
        float2 cell=frac(scale)-.5;
        float arc=abs(cell.x-.39+1.37*cell.y*cell.y);
        c+=(.14*(1-smoothstep(.02,.12,arc))-.052*cell.x)*(1-smoothstep(.1,.44,abs(x-.38)));
        c*=1-.44*(1-smoothstep(.003,.013,abs(x-.724+.058*(1-y*y))))*(1-smoothstep(.49,.95,abs(y)));
        if(_Species>=11)c+=i.col.rgb*(.14+.105*sin(35*x+_Time.y*2));
    }
    float3 light=normalize(float3(-.3,.83,-.38));
    float shine=pow(max(0,dot(n,normalize(light+v))),26);
    c=c*(.73+.35*dot(n,light))+.29*shine+rim*float3(.12,.23,.31);
    if(_Species>=11 && i.uv.z>.5)c+=rim*float3(.21,.23,.17);
    return float4(c,1);
 }
 ENDCG
 }
 }
}
