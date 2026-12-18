Shader "GYH/EchoVeil"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"
            float _Clock,_Warn,_Hurt,_Copy,_Body;
            struct App { float4 p:POSITION; float4 tint:COLOR; float3 uv:TEXCOORD0; };
            struct Data { float4 pos:SV_POSITION; float3 col:COLOR; float3 uv:TEXCOORD0; float3 p:TEXCOORD1; };
            Data vert(App v)
            {
                Data o;
                float3 p=v.p.xyz;
                float t=_Clock*2.3;
                float hem=(1-smoothstep(.1,1.44,p.y))*_Body;
                float arm=smoothstep(.34,1,abs(p.x))*smoothstep(.42,1.23,p.y)*_Body;
                p.y+=arm*(.11*sin(t+p.x)+.51*_Warn)+hem*.07*sin(t+p.x*7+p.z*6);
                p.z+=arm*.23*_Warn+hem*.084*sin(t+p.y*4+p.x*5);
                p.x+=hem*.125*sin(t+p.y*3+p.z*3);
                if(v.uv.z==3 && _Body==0)
                    p.x+=.032*(1-smoothstep(-.43,-.11,p.y))*sin(t+p.y*6);
                o.pos=UnityObjectToClipPos(float4(p,1));
                o.col=v.tint.rgb;
                o.uv=v.uv;
                o.p=p;
                return o;
            }
            float lineDist(float2 p,float2 a,float2 b)
            {
                float2 d=b-a;
                return length(p-a-d*saturate(dot(p-a,d)/dot(d,d)));
            }
            float3 maskPaint(float2 p)
            {
                float x=abs(p.x),y=p.y;
                float3 porcelain=lerp(float3(1,.962,.88),float3(.35,.54,.64),saturate(x*x*.65+y*y*.53-.06));
                float2 nose=float2(x*9,(y+.23)*11);
                porcelain-=.16*exp(-dot(nose-float2(1.1,0),nose-float2(1.1,0)));
                float3 rouge=float3(.48,.07,.115);
                float3 kohl=float3(.043,.016,.052);
                float a=(x-.435)*2.97;
                float eye=y-(.026+.047*a*a+.051*a);
                float shape=saturate(1-a*a);
                float shadow=exp(-eye*eye*28-a*a*1.16);
                porcelain=lerp(porcelain,float3(.34,.125,.205),shadow*.87);
                float brow=y-.32+.079*(a-.25)*(a-.25);
                porcelain=lerp(porcelain,kohl,1-smoothstep(.002,.02,abs(brow)-.022*shape+.09*max(0,abs(a)-1)));
                porcelain=lerp(porcelain,kohl,1-smoothstep(.003,.02,abs(eye)-(.048+_Warn*.036)*shape+.14*max(0,abs(a)-1)));
                float iris=exp(-a*a*9-eye*eye*(2300-1800*_Warn));
                porcelain+=float3(.36,1.26,1.18)*iris;
                float lips=y+.531-.052*pow(saturate(x*4),2);
                porcelain=lerp(porcelain,rouge,1-smoothstep(0,.014,abs(lips)-.036*(1-x*x*26)));
                porcelain=lerp(porcelain,kohl,1-smoothstep(.001,.013,abs(lips)-.004+.16*max(0,x-.17)));
                float crack=min(lineDist(p,float2(-.7,.98),float2(-.465,.595)),lineDist(p,float2(-.465,.595),float2(-.566,.452)));
                crack=min(crack,lineDist(p,float2(-.566,.452),float2(-.31,.144)));
                crack=min(crack,lineDist(p,float2(-.465,.595),float2(-.21,.524)));
                crack=min(crack,lineDist(p,float2(.99,-.14),float2(.52,-.319)));
                crack=min(crack,lineDist(p,float2(.52,-.319),float2(.58,-.55)));
                crack=min(crack,lineDist(p,float2(.58,-.55),float2(.33,-.903)));
                porcelain=lerp(porcelain,float3(.49,.25,.083),1-smoothstep(.008,.023,crack));
                porcelain+=float3(.59,.52,.27)*(1-smoothstep(.002,.012,crack));
                float tear=abs(x-.49)+.37*abs(y+.18);
                return lerp(porcelain,rouge,1-smoothstep(.018,.04,tear));
            }
            half4 frag(Data i):SV_Target
            {
                float3 p=i.p;
                float3 col=i.col;
                float k=floor(i.uv.z+.5);
                float t=_Clock;
                float2 uv=i.uv.xy;
                float3 jade=float3(.33,1,.96);
                if(_Copy>0 && k!=1)discard;
                if(k==1)col=maskPaint(uv)*.91;
                if(k==2)
                {
                    float wave=sin(uv.x*113.1+uv.y*2);
                    float silk=.79+.17*wave+.042*sin(uv.x*226.2)+.11*sin(uv.y*11);
                    col*=silk;
                    float band=uv.y+.032*sin(uv.x*75.398)+.015*sin(uv.x*150.796);
                    float lace=min(abs(band-.68),abs(band-.72));
                    col+=float3(.48,.36,.22)*(1-smoothstep(.002,.009,lace));
                    float2 petal=frac(uv*float2(24,8)+float2(.22*sin(uv.y*24),.26*cos(uv.x*75.4)))-.5;
                    float flower=length(petal)-.205-.082*cos(5*atan2(petal.y,petal.x+.00001));
                    col+=float3(.27,.31,.255)*(1-smoothstep(-.03,.035,flower))*(.38+.62*smoothstep(.05,.12,length(petal)))*smoothstep(.4,.74,uv.y);
                }
                if(k==3)col+=float3(.065,.105,.15)*pow(.5+.5*sin(37*p.y+15*p.x+2*t),4);
                if(k==4)col+=float3(.32,.29,.16)*(.5+.5*sin(25*p.x+p.y*10+3*t));
                if(k==5)col+=jade*.27;
                if(k==6)col+=float3(.29,.19,.09)*(1-smoothstep(.01,.065,abs(uv.x-.84)));
                float edge=p.y+.08*sin(32*p.x+t*4)+.053*sin(61*p.z-t*3);
                float fade=_Body*(1-smoothstep(.04,.89,edge));
                float alpha=lerp(1,smoothstep(-.04,.32,edge),_Body);
                clip(alpha-.025);
                col+=jade*fade*fade*(.76+.16*sin(t*4+p.x*18));
                if(_Copy>0)
                {
                    col=jade*(col.r*1.22+.06);
                    alpha=(1-_Copy)*smoothstep(-1,-.22,uv.y+.075*sin(17*p.x+t*4));
                }
                else col+=_Warn*(k==1?.03:.15)*jade;
                return half4(lerp(col,float3(1,.84,.7),saturate(_Hurt*.83)),alpha);
            }
            ENDCG
        }
    }
}
