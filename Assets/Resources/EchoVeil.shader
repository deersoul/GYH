Shader "GYH/EchoVeil"
{
 SubShader
 {
  Tags { "RenderType"="Opaque" }
  Pass
  {
   Cull Off
   CGPROGRAM
   #pragma target 3.5
   #pragma vertex vert
   #pragma fragment frag
   #include "UnityCG.cginc"
   float _Role,_Vow,_Twin;
   float4 _Ritual; // prepare, impact, wound, chant
   struct App {float4 pos:POSITION;float3 n:NORMAL;float4 uv:TEXCOORD0;fixed4 color:COLOR;};
   struct Data {float4 pos:SV_POSITION;float3 n:TEXCOORD0;float4 uv:TEXCOORD1;float3 p:TEXCOORD2;float3 view:TEXCOORD3;fixed4 color:COLOR;};
   float2 rot(float2 p,float a){float c=cos(a),s=sin(a);return float2(p.x*c-p.y*s,p.x*s+p.y*c);}
   Data vert(App i)
   {
     Data o;
     float3 p=i.pos.xyz;
     float t=_Time.y;
     o.p=p;
     float wind=_Ritual.x,hit=_Ritual.y;
     bool echo=_Role<.5 || _Role>2.5;
     if(i.uv.w==1 || i.uv.w==2)
     {
       float jaw=(1-smoothstep(1.565,1.584,p.y))*smoothstep(.099,.138,p.z)*saturate(1-abs(p.x)*9.7);
       float tilt=echo?.14+.054*sin(1.43*t)-.38*wind+.26*hit:(_Role==1?.091:.049)+.023*sin(1.61*t)-.11*wind+.1*hit;
       float lean=echo?.126+.071*sin(t*1.1)+.14*wind:.014*sin(t);
       p.y-=jaw*(echo?.052*wind:.008*_Ritual.w);
       p.yz=rot(p.yz-float2(1.532,.021),tilt)+float2(1.532,.021);
       p.xy=rot(p.xy-float2(0,1.535),lean)+float2(0,1.535);
       i.n.yz=rot(i.n.yz,tilt);i.n.xy=rot(i.n.xy,lean);
       if(i.uv.w==2){
         float freeEnd=1-smoothstep(.42,1.54,p.y);
         p.x+=freeEnd*(.09*sin(p.y*7+2*t)+.04*sin(p.z*12+t*3.1));
         p.z+=freeEnd*(.074*sin(p.x*6+2.2*t)-.29*wind);
         if(!echo)
         {
           float beard=1-smoothstep(1.31,1.525,p.y);
           p.z=max(p.z,beard*(.354-.29*abs(p.x)));
         }
       }
     }
     else if(i.uv.w==3 && !(_Role==2 && p.x>0))
     {
       float a=(echo?-.98:-.51)*wind+.43*hit+.083*sin(t*2.36+p.x*3)-.44*_Ritual.w;
       float b=(echo?.45:.24)*sign(p.x)*wind;
       float3 anchor=float3(sign(p.x)*.235,1.365,0);
       p-=anchor;
       p.yz=rot(p.yz,a);p.xy=rot(p.xy,b);
       p+=anchor;
       i.n.yz=rot(i.n.yz,a);i.n.xy=rot(i.n.xy,b);
     }
     else
     {
       float hem=1-smoothstep(.05,.977,p.y);
       p.x+=hem*.092*sin(t*2.1+p.z*6+p.y*4.7);
       p.z+=hem*.064*cos(t*1.7+p.x*7.1);
       p.y+=hem*.048*sin(3*t+p.x*15+p.z*11);
     }
     o.pos=UnityObjectToClipPos(float4(p,1));o.view=ObjSpaceViewDir(float4(p,1));
     o.n=i.n;o.uv=i.uv;o.color=i.color;
     return o;
   }
   float grit(float2 p)
   {
     float3 f=frac(float3(p.xyx)*float3(.1031,.11369,.13787));
     f+=dot(f,f.yzx+19.19);return frac((f.x+f.y)*f.z);
   }
   float bell(float v){return exp(-v*v);}
   float inkLine(float d,float w){float e=max(.0002,fwidth(d)*.61);return 1-smoothstep(w-e,w+e,abs(d));}
   float3 paint(float3 p,float3 c,float grain)
   {
     float d=abs(p.x),y=p.y-1.65;
     float eye=(d-.053)*29;
     float recess=bell(eye*.795)*bell((y+.006)*41);
     float cheek=bell((y+.069)*29)*bell((d-.084)*46);
     c*=1-.56*recess-.24*cheek-.13*bell((y+.063)*125)*bell(d*31);
     c*=.82+.18*smoothstep(-.14,-.026,y);
     c*=1+.066*grain;
     if(_Role<.5 || _Role>2.5)
     {
       float stain=bell(eye*.76)*bell((y+.024)*45);
       c=lerp(c,float3(.085,.044,.079),.79*recess+.26*stain);
       float tear=d-.062-.008*sin(64*y)-.0017*sin(335*y+p.x*31);
       float m=smoothstep(-.124,-.071,y)*(1-smoothstep(-.028,-.008,y));
       float tint=inkLine(tear,.001+.004*m)*.77+.42*inkLine(tear-.014,.0015);
       c=lerp(c,float3(.122,.043,.055),m*tint);
       c*=1-.23*bell((d-.05+(.085+y)*.4)*137)*bell((y+.087)*36);
       c*=1-.22*smoothstep(.031,.104,y);
     }
     else
     {
       float furrow=inkLine(d-.011+.002*sin(y*160),.0012)*bell((y-.035)*47);
       float wrinkle=inkLine(y+.022-.009*eye*eye,.0013)*bell(eye*.83);
       for(int j=0;j<3;j++)
         wrinkle+=inkLine(y-.056-.014*j+.45*d*d+.001*sin(p.x*171+j),.0011)*bell(d*13);
       c*=1-.34*furrow-.27*wrinkle;
       if(_Role==2)
       {
         float mark=inkLine(length(float2(d-.023,y-.091)),.005);
         c=lerp(c,float3(.34,.11,.064),.81*mark);
         c*=1-.33*bell((d-.034+(.054+y)*.43)*163)*bell((y+.072)*33);
       }
       else
       {
         c*=1-.52*smoothstep(-.046,.068,y);
         float jaw=1-smoothstep(-.133,-.086,y-.06*smoothstep(.031,.11,d));
         c*=1-jaw*(.61+.24*grain);
         c*=1-.36*bell((d-.034+(.054+y)*.47)*127)*bell((y+.072)*36);
       }
     }
     return c;
   }
   fixed4 frag(Data i):SV_Target
   {
     float3 v=normalize(i.view),n=normalize(i.n+.00001);
     if(dot(n,v)<0)n=-n;
     float3 p=i.p;
     float2 uv=i.uv.xy;
     float3 c=i.color.rgb;
     float t=_Time.y;
     float3 key=normalize(float3(.73,1.35,.82)),moon=normalize(float3(-.61,.48,-.74));
     float l=saturate(.22+.78*dot(n,key)),r=saturate(dot(n,moon));
     float edge=pow(1-saturate(dot(n,v)),3);
     float spec=saturate(dot(n,normalize(v+key)));
     float noise=grit(floor((p.xy+p.z*.42)*731))-.5;
     float3 spirit=_Role==1?float3(1,.219,.042):float3(.22,.83,.96);
     spirit=lerp(spirit,float3(1,.145,.027),_Vow);
     float3 rim=lerp(float3(.43,.76,1),spirit,.34);
     float3 light=float3(.285,.33,.426)+float3(.79,.714,.622)*l+rim*.54*r;
     float3 trim=edge*(.29*r+.23)*rim;
     int k=(int)round(i.uv.z);
     float3 rgb=c*light;
     if(k==1)
     {
       rgb=paint(p,c*(light+.067),noise)+.082*pow(spec,26);
       trim*=.24;
     }
     else if(k==6 && i.uv.w==1 && p.z>.105)
     {
       float x=(abs(p.x)-.051)*172;
       float pupil=bell(x*(_Role==1?.94:1.39));
       float pin=bell((x+.18)*3.6)*bell((p.y-1.648)*360);
       rgb=lerp(c*light*.52,spirit*1.37,pupil)+pin+.29*spirit*(.46+_Ritual.x);
       trim=0;
     }
     else if(k==0 || k==3)
     {
       float a=82*(p.x+p.z*.58),b=p.y*97;
       float silk=sin(a+sin(b)*1.34)*sin(b+cos(a)*1.52);
       rgb*=.916+.078*silk+.089*noise;
       rgb*=.81+.19*smoothstep(.26,1.4,p.y);
       if(k==3)
       {
         float h=i.uv.w==3?uv.y:uv.x;
         float g=min(h,1-h);
         float linework=inkLine(g-.099,.041)+inkLine(g-.21,.012);
         rgb=lerp(rgb,(_Role==0?float3(.38,.41,.43):float3(.84,.56,.248))*light,saturate(linework));
       }
       if(_Role==0)
       {
         float stain=1-smoothstep(.1,.77,p.y+.047*sin(24*p.x)+.062*sin(36*p.z));
         rgb*=1-.69*stain;
         rgb*=.68+.32*smoothstep(.04,.27,abs(p.x)+abs(p.z));
       }
     }
     else if(k==2)
     {
       rgb*=.91+.184*sin(uv.x*45+uv.y*16)+.086*noise;
       rgb+=pow(spec,42)*.101;
       trim*=.53;
     }
     else if(k==4)rgb+=pow(spec,31)*float3(.66,.44,.25);
     else if(k==5)
     {
       float2 grid=uv*float2(10,9);
       float twist=grit(floor(grid));
       float2 cell=frac(grid)-.5;
       cell.x+=.059*sin(twist*357+cell.y*7);
       cell.y+=.058*cos(twist*63+cell.x*5);
       float ink=step(abs(cell.y),.41)*step(abs(cell.x),.33);

       float strokes=inkLine(cell.x+.096*sin(twist*42),.035)+inkLine(cell.y+.14,.042)*step(cell.x,.155)+inkLine(cell.y-.19+cell.x*(twist-.5),.041);
       strokes+=inkLine(cell.x-.2+cell.y*.9,.044)*step(.35,twist)+inkLine(cell.y+.23+cell.x*.4,.043)*step(twist,.45);
       ink*=step(.05,uv.x)*step(uv.x,.95)*step(.044,uv.y)*step(uv.y,.95);
       rgb*=.98+.092*noise;
       rgb*=1-.82*saturate(ink*strokes);
       rgb+=float3(.49,.15,.024)*_Ritual.w;
       if(uv.x>.67 && uv.x<.9 && uv.y<.32 && uv.y>.08)rgb=lerp(rgb,float3(.67,.038,.013),.78);
     }
     else if(k==7)trim*=.16;
     else if(k==8)rgb=i.color.rgb*1.28;
     else rgb*=.914+noise*.093;
     float dissolve=1-smoothstep(.008,.54,p.y+.059*sin(28*p.x+t*2)+.049*cos(p.z*23));
     rgb+=spirit*(.19+.28*_Ritual.x)*dissolve*dissolve;
     if(_Role>2.5)
     {
        float echo=saturate((p.y-1.31)*2.55)*(.65+.25*_Ritual.x);
        clip(echo-grit(floor(i.pos.xy)));
        return fixed4(rim*(.17+dot(rgb,float3(.32,.55,.15)))+trim,1);
     }
     clip(1.01-dissolve*dissolve-grit(floor(i.pos.xy)));
     if(_Vow>0)
     {
        float crack=smoothstep(.95,1,cos(21*p.x+6*p.y+2*sin(12*p.y+1.4*sin(35*p.y))));
        rgb+=_Vow*spirit*(.13+.34*edge+crack*.64)*(k==1?.24:1);
        if(_Twin>.5)
        {
           clip(.76-grit(floor(i.pos.xy)));
           rgb=rgb*.36+spirit*(.31+.72*edge+crack*.16);
        }
     }
     return fixed4(rgb+trim+_Ritual.z*float3(.55,.23,.13),1);
   }
   ENDCG
  }
 }
}
