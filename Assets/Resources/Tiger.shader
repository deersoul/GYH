Shader "GYH/Tiger"
{
    SubShader
    {
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float _Hit, _Anger, _Reveal;
            struct Data { float4 pos:SV_POSITION; float3 p:TEXCOORD0; float3 n:TEXCOORD1; float3 uv:TEXCOORD2; float4 color:COLOR; };
            Data vert(float4 p:POSITION,float3 n:NORMAL,float3 uv:TEXCOORD0,float4 c:COLOR)
            {
                Data o;
                o.pos=UnityObjectToClipPos(p);
                o.p=mul(unity_ObjectToWorld,p).xyz;
                o.n=UnityObjectToWorldNormal(n);
                o.uv=uv;
                o.color=c;
                return o;
            }
            float hash(float2 p)
            {
                float3 h=frac(p.xyx*.1031);
                h+=dot(h,h.yzx+33.33);
                return frac((h.x+h.y)*h.z);
            }
            float noise(float2 p)
            {
                float2 a=floor(p),f=frac(p);f=f*f*(3-2*f);
                return lerp(lerp(hash(a),hash(a+float2(1,0)),f.x),lerp(hash(a+float2(0,1)),hash(a+1),f.x),f.y);
            }
            float ink(float d,float w)
            {
                return 1-smoothstep(max(w-.009,0),w+.009,abs(d));
            }
            float4 frag(Data i):SV_Target
            {
                float3 v=normalize(_WorldSpaceCameraPos-i.p);
                float3 n=normalize(i.n);
                if(dot(n,v)<0)n=-n;
                float rim=pow(saturate(1-dot(n,v)),2.8);
                float3 spirit=lerp(float3(.11,.79,.91),float3(1,.28,.065),_Anger);
                float3 stripe=float3(.067,.094,.156);
                float3 coat=i.color.rgb;
                int kind=(int)round(i.uv.z);
                float2 uv=i.uv.xy;
                float u=uv.x,y=uv.y;
                float2 hair=uv;
                if(kind==1)hair=float2(y+.165*u*u,u*.7);
                if(kind==2)hair=uv.yx+float2(.054*sin(uv.x*21+uv.y*24),0);
                float grain=noise(hair*float2(234,13));
                float fine=noise(hair*float2(485,38));
                float rag=(grain-.5)*.022+(fine-.5)*.011;
                if(kind==1)
                {
                    // Stripes follow the skull, tapering towards the bridge and temple.
                    float x=u+.013*sin(y*25+u*8);
                    float h=y+rag;
                    float f=h-.116*x-.039*sin(10*x);
                    float brow=ink(h-(.065+.25*x+.03*sin(8*x)),.014+.022*smoothstep(.17,.49,x))*smoothstep(.10,.24,x)*(1-smoothstep(.53,.79,x));
                    float mask=(1-smoothstep(.04,.144,abs(h-.04-.22*(x-.28))))*(1-smoothstep(.09,.27,abs(x-.282)));
                    float tear=ink(x-(.145-.46*h),.016)*(1-smoothstep(.03,.14,abs(h+.026)));
                    float wing=ink(h-.04-.285*(x-.27),.022)*smoothstep(.32,.42,x)*(1-smoothstep(.47,.68,x));
                    float a=ink(f-.248,.009+.022*smoothstep(.07,.32,x))*(1-smoothstep(.46,.69,x));
                    float b=ink(f-.337,.019)*(1-smoothstep(.48,.76,x));
                    float c=ink(h-.423+.062*sin(x*10),.03)*(1-smoothstep(.71,1.03,x));
                    float cheek=h-.146*(x-.7)-.035*sin(x*8);
                    float whisk=ink(cheek+.076,.053)*smoothstep(.32,.63,x)
                              +ink(cheek+.22,.044)*smoothstep(.25,.53,x)
                              +ink(cheek-.075,.037)*smoothstep(.55,.84,x);
                    float streak=max(max(max(a,b),c),whisk*(1-smoothstep(.89,1.34,x)));
                    coat=lerp(float3(1,.979,.91),float3(.45,.53,.64),.72*mask+.24*smoothstep(.3,.97,x));
                    coat=lerp(coat,stripe,saturate(max(max(brow,tear),max(wing,streak))));
                }
                if(kind==2 || kind==3)
                {
                    float side=abs(frac(u+.5)-.5)*2;
                    float wave=sin(u*19+13*y)+.53*sin(u*33-41*y);
                    float phase=kind==2?y*10.5+.19*wave+.15*sin(29*y):y*4.5+.18*wave;
                    float k=abs(frac(phase+rag*2)-.5);
                    float w=kind==2?.136+.079*sin(u*14+y*32):.106+.046*sin(u*17+y*23);
                    float mask=1-smoothstep(w-.042,w+.04,k);
                    if(kind==2)
                    {
                        mask*=1-smoothstep(.46,.84,side+.14*sin(41*y));
                        coat*=.72+.21*side;
                    }
                    else mask*=1-smoothstep(.69,.97,y);
                    coat=lerp(coat,stripe,mask*.95);
                }
                if(kind==4)coat=lerp(coat,stripe,smoothstep(.27,.48,frac(y*9+rag*4)));
                if(kind==5)
                {
                    float lock=noise(float2(59*u+1.8*sin(y*4),3*y));
                    clip(.694+.38*lock-y-.104*abs(2*u-1));
                    coat*=.48+.42*y+.24*lock+.12*grain;
                }
                if(kind==6)
                {
                    float2 p=float2(u*1.64+.15,y+.19*u);
                    float d=length(p);
                    float iris=1-smoothstep(.76,1.09,d);
                    float slit=1-smoothstep(.76,1,length(p*float2(4.7,1.28)));
                    float fibres=noise(34*p/max(.02,d));
                    float glow=(1.04-.47*y+.31*fibres)*(1-.47*smoothstep(.41,.9,d));
                    float3 col=lerp(float3(.025,.065,.1),spirit*glow,iris);
                    col=lerp(col,float3(.01,.026,.06),slit);
                    col+=1.15*(1-smoothstep(.06,.19,length(p-float2(.29,.25))));
                    col+=.31*(1-smoothstep(.015,.10,length(p+float2(.23,.37))));
                    return float4(col,1);
                }
                if(kind==9)return float4(lerp(float3(.67,.35,.13),float3(1.44,.99,.48),1-abs(u)),1);
                if(kind==11)coat=lerp(float3(.102,.077,.128),float3(.55,.389,.409),smoothstep(.23,.89,y));
                if(kind==12)coat*=.69+.28*smoothstep(.14,.76,y)+.08*grain;
                float sky=saturate(dot(n,normalize(float3(.41,.78,.47)))*.53+.47);
                float3 moon=lerp(float3(.218,.291,.416),float3(.796,.853,.914),sky*sky);
                moon+=float3(.28,.148,.061)*saturate(dot(n,normalize(float3(-.83,.16,-.36))));
                float3 col=coat*moon*(.93+.081*grain+.067*fine);
                float hairMask=(kind==7 || kind==8 || kind==10)?0:1;
                col+=rim*(float3(.135,.18,.214)+spirit*(.08+.17*_Reveal))*hairMask;
                if(kind==7 || kind==8)col+=pow(saturate(dot(n,normalize(v+float3(.36,.61,.51)))),27)*.33;
                col*=.66+.34*smoothstep(.02,.51,i.p.y);
                return float4(lerp(col,float3(1,.72,.42),_Hit*.51),1);
            }
            ENDCG
        }
    }
}
