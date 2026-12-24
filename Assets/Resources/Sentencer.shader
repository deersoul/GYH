Shader "GYH/Sentencer"
{
    SubShader
    {
        Tags {"RenderType"="Opaque"}
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            float4 _Rite; // gathered force, release, damage flash, clock
            float _Wrath, _Speaking, _Lash;
            struct App { float4 p:POSITION; float3 n:NORMAL; float4 uv:TEXCOORD0; fixed4 color:COLOR; };
            struct Data { float4 pos:SV_POSITION; float3 n:TEXCOORD0; float3 p:TEXCOORD1;
                float3 eye:TEXCOORD2; float3 uv:TEXCOORD3; fixed4 color:COLOR; };
            float2 turn(float2 v,float a)
            {
                float c=cos(a),s=sin(a);
                return float2(v.x*c-v.y*s,v.x*s+v.y*c);
            }
            Data vert(App i)
            {
                Data o;
                float3 p=i.p.xyz,n=i.n;
                float t=_Rite.w,wind=_Rite.x,hit=_Rite.y,joint=i.uv.w;
                o.p=p;
                if(joint==1 || joint==2)
                {
                    float tilt=.054+.031*sin(1.67*t)-.13*wind+.19*hit;
                    float yaw=.068*sin(t*1.11)+.086*wind;
                    float3 base=float3(0,1.46,.044);
                    float jaw=(1-smoothstep(1.534,1.567,p.y))*smoothstep(.085,.16,p.z);
                    p.y-=jaw*(.0035+.0033*sin(t*16))*_Speaking;
                    p-=base;
                    p.yz=turn(p.yz,tilt);
                    p.xz=turn(p.xz,yaw);
                    n.yz=turn(n.yz,tilt);
                    n.xz=turn(n.xz,yaw);
                    p+=base;
                    if(joint==2)
                    {
                        float lag=saturate((1.6-p.y)*2);
                        p.x+=lag*lag*(.068*sin(p.y*8+t*2.3)+.028*wind);
                        p.z+=lag*lag*(.054*sin(p.x*8+1.4*t)-.082*hit);
                    }
                }
                if(joint==3)
                {
                    float h=saturate(1.14-p.y);
                    float sway=h*h*(1+.6*wind);
                    p.x+=sway*(.077*sin(2.2*t+5*p.y+4*p.z)+.045*sin(3*t+9*p.y));
                    p.z+=sway*(.049*sin(t*2.3+7*p.x)-.056*hit);
                    p.y+=sway*(.048*sin(t*2.3+7*p.x)+.07*wind);
                }
                if(joint>=4)
                {
                    bool fist=joint!=5;
                    float3 pivot=float3(fist?-.304:.304,1.327,0);
                    float rise=fist?-1.36*wind-.66*hit*_Lash+.025*sin(2*t):-.48*wind+.69*hit+.063*sin(1.8*t);
                    float open=fist?-.35*wind+.34*hit*_Lash:.23*wind+.06*sin(t*1.46);
                    float3 grip=float3(-.464,.842,.473);
                    float3 offset=0;
                    if(joint==6)
                    {
                        offset=p-grip;
                        p=grip;
                        float arc=.44+.14*sin(t*2.7)-.28*wind+1.08*hit*_Lash+.21*saturate(-offset.y);
                        offset.xy=turn(offset.xy,-.24-.13*sin(t*2.7)+.43*hit*_Lash);
                        offset.yz=turn(offset.yz,-arc);
                        n.yz=turn(n.yz,-arc);
                    }
                    else
                    {
                        n.yz=turn(n.yz,rise);
                        n.xz=turn(n.xz,-open);
                    }
                    p-=pivot;
                    p.yz=turn(p.yz,rise);
                    p.xz=turn(p.xz,-open);
                    p+=pivot+offset;
                }
                o.pos=UnityObjectToClipPos(float4(p,1));
                o.n=n;o.eye=ObjSpaceViewDir(float4(p,1));
                o.uv=i.uv.xyz;o.color=i.color;
                return o;
            }
            float dust(float2 p)
            {
                float3 a=frac(p.xyx*float3(.1031,.11369,.13787));
                a+=dot(a,a.yzx+19.19);
                return frac((a.x+a.y)*a.z);
            }
            float weave(float a){return sin(a)*saturate(1-fwidth(a)*.29);}
            fixed4 frag(Data i):SV_Target
            {
                float3 p=i.p,n=normalize(i.n+.00001),v=normalize(i.eye);
                if(dot(n,v)<0)n=-n;
                float2 uv=i.uv.xy;
                float finish=i.uv.z;
                float3 lamp=normalize(float3(-.51,.82,1.21)),moon=normalize(float3(.88,.68,-.52));
                float lit=saturate(dot(n,lamp)*.73+.27);
                float edge=saturate(dot(n,moon));
                float spec=saturate(dot(n,normalize(lamp+v)));
                float rim=pow(1-saturate(dot(n,v)),3);
                float grime=dust(floor((p.xy+.61*p.z)*330))-.5;
                float3 cold=float3(.23,.58,.84);
                float3 hot=float3(1,.26,.076);
                float3 ghost=lerp(float3(.09,.94,1),hot,_Wrath);
                float3 c=i.color.rgb;
                float pulse=.84+.13*sin(_Rite.w*3.63)+_Rite.x;
                float3 light=float3(.33,.37,.52)+float3(.81,.7,.56)*lit;
                float3 rgb=c*light;
                if(finish==1)
                {
                    float d=abs(p.x);
                    float face=max(smoothstep(1.446,1.54,p.y),smoothstep(.175,.365,d));
                    float hollow=exp(-dot(float2(d-.077,p.y-1.562)*38,float2(d-.077,p.y-1.562)*38));
                    rgb=c*(.23+.71*face)*light*(1+.066*grime-.33*hollow);
                    rgb+=.062*pow(spec,19);
                    float tear=d-.063+.009*sin(57*p.y)+.006*sin(109*p.y);
                    float stain=exp(-abs(tear)*179)*smoothstep(1.525,1.635,p.y)*smoothstep(.092,.14,p.z);
                    rgb=lerp(rgb,float3(.26,.047,.055),stain);
                    rgb*=1-.58*smoothstep(1.578,1.637,p.y);
                    rgb+=ghost*.12*exp(-abs(1.615-p.y)*83)*face;
                }
                if(finish==4)
                {
                    // Broad blue sky reflection, a warm bevel highlight and worn edges.
                    float groove=weave(uv.y*68+sin(uv.x*80)*1.8);
                    float3 sky=lerp(float3(.21,.22,.31),float3(.52,.51,.58),smoothstep(.07,.19,n.y));
                    rgb=c*(.19+.62*lit+sky*.61+.19*grime+.043*groove);
                    rgb+=float3(.97,.76,.53)*(.44*pow(spec,47)+.061*pow(spec,7));
                    rgb+=cold*(.37*pow(edge,11)+.23*rim);
                    rgb+=hot*.105*pow(saturate(dot(n,normalize(float3(-.18,-.85,.31)))),6);
                }
                if(finish==0)
                {
                    float thread=weave(uv.x*190)*weave(uv.y*270);
                    float2 tile=(p.xy+float2(p.z*.5,0))*103;
                    float brocade=weave(tile.y+sin(tile.x)*2.1)*weave(tile.x*1.7);
                    rgb*=1+.076*thread+.11*brocade+.122*grime;
                    rgb+=float3(.082,.053,.065)*pow(spec,9);
                }
                if(finish==2)
                {
                    rgb*=.79+.34*weave(uv.x*57)+.14*weave(uv.x*116+uv.y*9);
                    rgb+=float3(.105,.098,.155)*pow(spec,16);
                }
                float d=length((p-float3(0,1.126,.311))*float3(1,.83,1));
                rgb+=ghost*(.4*pulse*exp(-d*18)+.11*_Rite.x*rim);
                rgb+=(cold*edge*.46+float3(.47,.205,.071)*lit)*rim;
                if(finish==8)rgb=ghost*(1.04+.81*pulse)+.24;
                if(_Wrath>0 && (finish==4 || finish==0))
                {
                    float2 q=p.xy*float2(15,8);
                    float fault=abs(frac(q.x+.41*sin(q.y*2)+.15*sin(q.y*7)+.054*sin(q.y*19))-.5);
                    float open=saturate(1-abs(p.y-1.14)*2.25)*saturate(1.5-abs(p.x)*2.1);
                    rgb+=_Wrath*open*float3(1,.24,.035)*pulse*(exp2(-fault*26)+.18*exp2(-fault*6));
                }
                rgb+=float3(1,.31,.12)*saturate(_Rite.z*6)*.34;
                return fixed4(rgb,1);
            }
            ENDCG
        }
    }
}
