Shader "GYH/Seoyul"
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
            float _Speaking,_Veil;
            struct App {float4 p:POSITION; float3 n:NORMAL; float4 uv:TEXCOORD0; fixed4 c:COLOR;};
            struct Data {
                float4 pos:SV_POSITION;
                float3 normal:TEXCOORD0;
                float3 local:TEXCOORD1;
                float4 uv:TEXCOORD2;
                float3 view:TEXCOORD3;
                fixed4 color:COLOR;
            };
            Data vert(App i)
            {
                Data o;
                float t=_Time.y;
                float3 p=i.p.xyz;
                o.local=p;
                if(i.uv.w>.5)
                {
                    float blink=1-smoothstep(.009,.104,abs(fmod(t,4.67)-2.46));
                    if(i.uv.z>=6 && p.y>1.5 && p.y<1.536 && p.z>.105)
                        p.y=lerp(p.y,1.514+abs(p.x)*.111,blink);
                    float jaw=_Speaking*(.5+.31*sin(19*t)+.19*sin(28*t));
                    p.y-=.006*jaw*saturate((1.45-p.y)*58);
                    if(i.uv.z==2)
                    {
                        float breeze=saturate((1.434-p.y)*4);
                        p.x+=breeze*breeze*(.013*sin(3.2*t+p.y*14)+.006*sin(5*t+p.x*22));
                    }
                    float nod=.021*sin(t*1.46)+.036*_Speaking*sin(4*t);
                    float turn=-.07+.045*sin(t*.77);
                    float2x2 pitch=float2x2(cos(nod),-sin(nod),sin(nod),cos(nod));
                    float2x2 yaw=float2x2(cos(turn),sin(turn),-sin(turn),cos(turn));
                    p.yz=mul(pitch,p.yz-float2(1.405,.04))+float2(1.405,.04);
                    p.xz=mul(yaw,p.xz);
                    p.y+=.004*sin(2*t);
                    i.n.yz=mul(pitch,i.n.yz);
                    i.n.xz=mul(yaw,i.n.xz);
                }
                else if(i.uv.z==2)p.x+=.015*i.uv.y*i.uv.y*sin(t*2.5+p.y*6);
                o.pos=UnityObjectToClipPos(float4(p,1));
                o.view=ObjSpaceViewDir(float4(p,1));
                o.uv=i.uv;
                o.normal=i.n;
                o.color=i.c;
                return o;
            }
            float grain(float2 p)
            {
                float3 q=frac(p.xyx*float3(.1031,.11369,.13787));
                q+=dot(q,q.yzx+19.19);
                return frac((q.x+q.y)*q.z);
            }
            float fibre(float x) {return sin(x)*saturate(1-.32*fwidth(x));}
            fixed4 frag(Data i):SV_Target
            {
                float3 v=normalize(i.view);
                float3 n=normalize(i.normal+.00001);
                if(dot(v,n)<0)n=-n;
                float3 p=i.local;
                float2 uv=i.uv.xy;
                int kind=(int)round(i.uv.z);
                float3 rgb=i.color.rgb*(1-.75*_Veil);
                float fleck=grain(floor((p.xy+p.z*.42)*475))-.5;
                float3 key=normalize(float3(1.24,2.42,1.46)-p);
                float3 moon=normalize(float3(-.92,.68,-.69));
                float warm=saturate(.43+.61*dot(n,key));
                float cold=saturate(.18+.82*dot(moon,n));
                float rim=pow(1-saturate(dot(n,v)),3);
                float3 light=float3(.37,.42,.51)+float3(.71,.57,.425)*warm+float3(.18,.36,.61)*cold;
                float3 edge=float3(.14,.29,.48)*cold+float3(.52,.31,.126)*warm;
                float glint=.02;
                if(kind==0)
                {
                    if(i.uv.w<.5 && rgb.b>rgb.r && p.y<1.385)
                    {
                        float2 weave=p.xy*float2(95,153);
                        float stitch=fibre(weave.x+1.32*sin(weave.y))*fibre(weave.y+.89*sin(weave.x));
                        rgb+=float3(.023,.035,.042)*stitch;
                    }
                    rgb*=1+.043*fibre(uv.x*780)+.054*fibre(uv.y*960)+fleck*.132;
                }
                else if(kind==1)
                {
                    float2 eye=float2((abs(p.x)-.035)*37,(p.y-1.522)*78);
                    float hollow=exp(-dot(eye,eye))*smoothstep(.1,.136,p.z);
                    rgb*=1-.29*hollow;
                    rgb*=1-.33*smoothstep(1.52,1.584,p.y);
                    rgb*=1+fleck*.033;
                    float shade=.83+.17*smoothstep(1.38,1.49,p.y);
                    light=(float3(.367,.39,.437)+float3(.565,.495,.425)*warm+float3(.12,.19,.25)*cold)*shade;
                    edge*=.35;
                    glint=.034;
                }
                else if(kind==2)
                {
                    rgb*=.95+.15*fibre(uv.x*44+uv.y*1.4)+.114*fibre(uv.x*87-uv.y*4);
                    glint=.052;
                    light*=.86;
                    edge*=.72;
                }
                else if(kind==3)
                {
                    float a=uv.x*(i.uv.w>.5?192:5)*6.283185;
                    float b=uv.y*(i.uv.w>.5?360:80);
                    float weave=fibre(a+.41*sin(b))*fibre(b);
                    rgb*=.93+.27*weave+.18*fibre(a*2.5)+fleck*.27;
                    if(i.uv.w>.5 && n.y<0)rgb*=.25;
                }
                else if(kind==4){glint=.85;edge*=1.4;}
                else if(kind==5)rgb*=1+.16*fibre(uv.x*200+4*sin(uv.y*9))+fleck*.17;
                else if(kind==6){glint=.012;light*=.73;edge*=.34;}
                else if(kind==8)return fixed4(i.color.rgb*1.3,1);
                float highlight=pow(saturate(dot(normalize(key+v),n)),26);
                return fixed4(rgb*light+edge*(rim*.63)+float3(1,.75,.42)*highlight*glint,1);
            }
            ENDCG
        }
    }
}
