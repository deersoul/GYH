Shader "GYH/Seolhwa"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" "DisableBatching"="True" }
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _Grain;
            float _Bite;
            struct Data {float4 pos:SV_POSITION;float3 world:TEXCOORD0;float3 n:TEXCOORD1;float4 local:TEXCOORD2;half3 color:COLOR;};
            Data vert(float4 p:POSITION,float3 uv:TEXCOORD0,float3 rest:TEXCOORD1,float3 n:NORMAL,half4 c:COLOR)
            {
                Data o;
                float3 local=p.xyz;
                if(uv.z==6)
                {
                    float jaw=smoothstep(.105,.192,p.z)*(1-smoothstep(-.143,-.096,p.y));
                    p.xy+=float2(.005,-.009)*(jaw*_Bite);
                }
                o.pos=UnityObjectToClipPos(p);
                o.world=mul(unity_ObjectToWorld,p).xyz;
                o.local=float4(uv.z==7?rest:local,uv.z);
                o.n=UnityObjectToWorldNormal(n);o.color=c.rgb;
                return o;
            }
            float3 deerFace(float3 coat,float3 p)
            {
                if(p.z<.015)return coat;
                float2 f=float2(abs(p.x),p.y);
                float2 d=float2(dot(float2(f.x-.102,p.z-.096),float2(.685,-.729)),f.y-.002);
                float aa=clamp(fwidth(d.y),.0008,.004);
                float x=d.x/.039;
                float eyeY=d.y-.0045*x;
                float lid=1-saturate((sin(_Time.y*1.79)-.986)*92);
                float h=sqrt(saturate(1-x*x))*(1-.16*x*x);
                float hi=.030*h*lid-.005*h*(1-lid),lo=-.025*h*lid-.005*h*(1-lid);
                float edge=max(abs(x)*.04-.04,max(eyeY-hi,lo-eyeY));
                float3 umber=float3(.127,.074,.099);
                coat=lerp(coat,float3(.51,.292,.24),.39*(1-smoothstep(.032,.062,length(d))));
                coat=lerp(coat,umber,1-smoothstep(.001,.001+aa,edge-.003*h*step(0,eyeY)));
                float2 iris=(d+float2(.0035,0))/.032;
                float r=length(iris);
                float3 c=lerp(float3(.86,.46,.156),umber,smoothstep(-.81,.41,iris.y));
                c=lerp(c,umber,smoothstep(.73,1,r));
                c=lerp(c,float3(.071,.048,.081),1-smoothstep(.58,.67,r));
                c+=float3(.15,.164,.2)*smoothstep(.02,.52,iris.y);
                c*=.6+.4*smoothstep(.0,.015,hi-eyeY);
                c+=.92*(1-smoothstep(.105,.16,length(iris-float2(-.21*sign(p.x),.29))));
                c+=.67*(1-smoothstep(.045,.09,length(iris-float2(.41*sign(p.x),-.185))));
                coat=lerp(coat,c,(1-smoothstep(-aa,aa,edge))*lid);
                float lip=abs(f.y+.118-.008*smoothstep(.012,.046,f.x));
                if(p.z>.21)coat=lerp(coat,umber,(1-smoothstep(.001,.002+aa,lip))*(1-smoothstep(.042,.052,f.x)));
                return coat;
            }
            half4 frag(Data i):SV_Target
            {
                float3 n=normalize(i.n);
                float3 v=normalize(_WorldSpaceCameraPos-i.world);
                if(dot(n,v)<0)n=-n;
                float3 l=normalize(float3(-.43,.81,-.32));
                float rim=pow(1-saturate(dot(n,v)),2);
                float g=saturate(dot(n,normalize(v+l)));
                float sun=saturate(.55+.49*dot(n,l));
                float3 c=i.color;
                int type=(int)round(i.local.w);
                if(type==5)return half4(c*(1.49+.22*sin(_Time.y*3+i.world.z*1.6)),1);
                if(type==8)
                {
                    float ear=saturate((abs(i.local.x)-.12)*6);
                    return half4(lerp(float3(.94,.68,.605),float3(.49,.247,.311),ear)*(.79+.18*sun),1);
                }
                if(type==4)return half4(c*(.82+.31*sun)+rim*.07,1);
                if(type==3)return half4(c*(.66+.48*sun)+.34*pow(g,48)+.095*rim,1);
                if(type==2)return half4(c*(1.34+.19*sin(3*_Time.y+i.world.x*7))+rim*.29,1);
                if(type==1)return half4(c*(.655+.46*sun)+float3(1,.83,.54)*(.53*pow(g,23)+rim*.24),1);
                float3 p=i.local.xyz;
                float flow=abs(p.x)+p.y*.74-.2*p.z+.009*sin(p.z*19+p.y*15);
                float fibre=(sin(flow*949)+.67*sin(flow*663+11*p.z))*(1-smoothstep(.001,.005,fwidth(flow)));
                float3 coat=lerp(float3(.361,.46,.66),float3(.92,.883,.859),sun);
                coat*=.845+.167*c+.016*fibre;
                coat+=float3(.16,.241,.29)*(rim+.16*pow(g,16));
                float2 comb=type==6?float2(4*(abs(p.x)+p.y*.63),p.z*3):float2(4.3*(p.y+.26*abs(p.x)-.21*p.z),2*p.z+p.y);
                float2 nap=tex2D(_Grain,comb).rg;
                coat*=.949+.083*nap.r+.019*nap.g;
                if(type==7)
                {
                    // Pearl dapples in broken rows, following the back.
                    float2 d=float2(11.2*p.z,(p.y-.624)*17+sin(p.z*12)*.42);
                    d.x+=floor(d.y)*.47;
                    float seed=frac(sin(dot(floor(d),float2(19.23,43.19)))*236.74);
                    float spot=1-smoothstep(.095,.17+.14*seed,length(frac(d)-.5));
                    float flank=smoothstep(.08,.14,abs(p.x))*smoothstep(.62,.72,p.y)*(1-smoothstep(.05,.27,p.z));
                    coat=lerp(coat,float3(.43,.609,.716),flank*.72);
                    coat+=spot*flank*float3(.43,.37,.28);
                }
                coat=min(coat*.864,float3(.806,.799,.822));
                if(type==6)coat=deerFace(coat,i.local.xyz);
                return half4(coat,1);
            }
            ENDCG
        }
    }
}
