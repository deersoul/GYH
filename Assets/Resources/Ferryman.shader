Shader "GYH/Ferryman"
{
    Properties
    {
        _Silks("Damask",2D)="white"{}
        _KeeperFace("Portrait",2D)="white"{}
        [HideInInspector] _Depth("Depth",Int)=1
        [HideInInspector] _Src("Source",Int)=1
        [HideInInspector] _Dst("Destination",Int)=0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            ZWrite [_Depth]
            Blend [_Src] [_Dst]
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _Silks,_KeeperFace;
            float _Clock,_Mirror,_Raise,_Strike,_Hit,_Tuck,_Sweep,_Tide;
            float3 _Hero,_Lantern;
            struct In {float4 p:POSITION; float3 n:NORMAL; float4 tint:COLOR; float3 uv:TEXCOORD0; float3 rig:TEXCOORD1;};
            struct Data {float4 pos:SV_POSITION; float3 n:TEXCOORD0; float3 p:TEXCOORD1; float3 world:TEXCOORD2; float3 uv:TEXCOORD3; float3 tint:COLOR; float role:TEXCOORD4;};
            float2 rot(float2 a,float t)
            {
                float s,c;sincos(t,s,c);
                return float2(a.x*c-a.y*s,a.x*s+a.y*c);
            }
            Data vert(In v)
            {
                Data o;
                float3 p=v.p.xyz,n=v.n;
                float t=_Clock;
                float role=v.rig.x,w=v.rig.y,free=v.rig.z;
                float gust=sin(t*2.6+p.y*5.7+p.z*2.4)+.44*sin(t*4.1+p.x*8.5);
                if(role==1 || role==2)
                {
                    float side=role==1?1:-1;
                    float3 pivot=float3(side*.298,1.836,0);
                    float raise=w*(.039*sin(t*2.9+side)+_Raise*(role==1?.89:.58)-_Strike*.14);
                    p-=pivot;
                    p.yz=rot(p.yz,-raise);n.yz=rot(n.yz,-raise);
                    p.xy=rot(p.xy,side*.18*raise);n.xy=rot(n.xy,side*.18*raise);
                    float across=w*_Sweep*(role==1?1:-.21);
                    p.xz=rot(p.xz,across);n.xz=rot(n.xz,across);
                    p+=pivot;
                }
                if(role==4)
                {
                    float wave=w*w*(.028*sin(t*2.3+p.x*4)+.035*_Raise-.045*_Strike);
                    p.x+=wave;
                    p.z+=wave*.45;
                }
                p.x+=free*(.073*gust-.18*_Raise);
                p.z+=free*(.029*sin(p.y*11+t*2.4)-.27*_Raise-.055);
                p.y+=free*(.046*sin(p.x*8+p.z*3+t*3)+.15*_Raise);
                p.y+=.05*sin(2.9*t)+.19*_Raise-.063*_Strike;
                p.z-=_Hit*.09*smoothstep(1.22,2.15,p.y);
                o.p=v.p.xyz;
                o.world=mul(unity_ObjectToWorld,float4(p,1)).xyz;
                o.n=UnityObjectToWorldNormal(n);
                float3 q=o.world;
                if(_Mirror>.5)q.y=-q.y;
                o.pos=UnityWorldToClipPos(q);
                o.uv=v.uv; o.tint=v.tint.rgb;o.role=role;
                return o;
            }
            float hash(float2 p){return frac(52.982*frac(dot(p,float2(.06711056,.00583715))));}
            float4 frag(Data i):SV_Target
            {
                float3 p=i.p, V=normalize(_WorldSpaceCameraPos-i.world),N=normalize(i.n+.000001);
                if(dot(N,V)<0)N=-N;
                int k=(int)(i.uv.z+.5);
                float2 uv=i.uv.xy;
                float3 c=i.tint;
                float alpha=1;
                float3 L=normalize(float3(-.42,.56,.81));
                float sky=.5+.5*dot(N,L);
                float rim=pow(1-saturate(dot(V,N)),2.4);
                float3 ice=float3(.27,.81,1.0);
                float silk=tex2D(_Silks,float2(.01,.51)+.48*frac(uv*float2(3,1.5))).g;
                float sp=pow(saturate(dot(N,normalize(L+V))),24);
                float3 lamp=_Lantern-i.world;
                float warm=.47*saturate(dot(N,normalize(lamp)))/(1+dot(lamp,lamp));
                float3 key=float3(.43,.55,.68)+sky*float3(.4,.37,.31)+warm*float3(1,.47,.11);
                float edge=1-smoothstep(.0,.047,min(uv.y,1-uv.y));
                float depth=1-smoothstep(.08,1.42,p.y);
                float shadow=1-.62*smoothstep(1.54,2.03,p.y)*(1-smoothstep(.28,.64,length(p.xz)));
                if(k==20)
                {
                    // Keep the upper face in unbroken shadow, even under a raised
                    // lantern. Only the mouth receives reflected light from the water.
                    float2 st=float2(.507-p.x*2.43,.371+(p.y-2.104)*2.98);
                    float3 lips=tex2D(_KeeperFace,clamp(st,float2(.28,.09),float2(.74,.335))).rgb;
                    float grey=dot(lips,float3(.27,.59,.14));
                    float2 d=float2(p.x/.072,(p.y-2.059+.085*abs(p.x))/.033);
                    float pool=exp(-dot(d,d))*smoothstep(.061,.119,p.z)
                        *(1-smoothstep(2.065,2.102,p.y-.12*p.x));
                    float edgeLight=smoothstep(.063,.125,abs(p.x))+.6*(1-smoothstep(1.997,2.04,p.y));
                    c=float3(.013,.018,.035)+float3(.029,.05,.071)*edgeLight*(.46+.54*rim);
                    c+=float3(.048,.056,.067)*(1-smoothstep(2.01,2.121,p.y-.12*p.x))*smoothstep(.006,.106,p.z);
                    c+=lerp(grey.xxx,lips,.52)*float3(.62,.71,.87)*pool*(.91+.14*sky+.16*_Raise);
                }
                else if(k==22 || k==21 || (k==6 && p.y>2.0 && abs(p.x)<.18))
                {
                    c=float3(.022,.022,.038)*(.45+.56*sky)+ice*.026*rim;
                }
                else if(k==0 || k==12 || k==16 || k==1)
                {
                    float ripple=sin(uv.x*81+3*sin(uv.y*8+uv.x*31));
                    float filigree=smoothstep(.72,.91,cos(uv.x*226+2*sin(uv.y*143))+cos(uv.y*98+ripple)*.29);
                    float embroidery=filigree*(1-smoothstep(.01,.085,abs(uv.y-.855)));
                    c=c*key*(.42+.42*silk+.046*ripple)*shadow+(.12*sp+.24*rim)*ice;
                    c+=float3(.098,.115,.13)*embroidery+.022*edge;
                    c*=1-.31*exp(-38*abs(p.y-1.302))-.27*exp(-32*abs(p.y-1.457));
                    float underChin=(1-smoothstep(.10,.21,abs(p.x)))*smoothstep(1.69,1.958,p.y);
                    c*=1-.63*underChin;
                    if(k==1 && p.y>1.675)c*=.74;
                    if(k==0 && i.role>.5 && i.role<2.5)
                    {
                        float stripe=smoothstep(.89,.91,uv.y);
                        c*=lerp(1,.56,stripe);
                        c+=float3(.24,.34,.42)*(1-smoothstep(.002,.01,abs(uv.y-.906)));
                        c*=1-.55*smoothstep(.966,.99,uv.y);
                    }
                    c=lerp(c,c*float3(.36,.83,1)+ice*(.24+rim*.56),depth);
                    if(k==16)alpha=(.77-.62*uv.y)*(.65+.35*silk);
                    else if(p.y<.68)
                    {
                        float mist=sin(p.x*73+p.y*16+_Clock*3)*.046+sin(p.z*43-p.y*28)*.034;
                        clip(smoothstep(.07,.53,p.y+mist)-hash(floor(i.pos.xy)));
                    }
                }
                else if(k==2 || k==15)
                {
                    float weave=.5+.5*sin(uv.x*790);
                    c=c*(.56+.48*sky+.22*weave)+float3(.12,.21,.31)*rim+.061*sp;
                    if(k==15)alpha=.77+.085*weave+.051*cos(uv.y*228);
                }
                else if(k==6 || k==18 || k==14)
                {
                    c=c*float3(.54,.71,.86)*key+.08*ice*rim;
                }
                else if(k==7 || k==10 || k==19)
                {
                    c=c*(.41+.42*sky)+ice*(.072*rim+.025*sp);
                }
                else if(k==8)c=float3(.012,.016,.031);
                else if(k==11)c=ice*(1.08+.67*_Raise);
                else if(k==9)
                {
                    c=c*key*(.79+.16*sin(126*uv.x+4*sin(18*uv.y)))+ice*rim*.18;
                    c+=ice*.65*smoothstep(1.12,1.77,p.x);
                }
                else
                {
                    c=c*key*(.62+.5*sky)+float3(.64,.93,1)*(.39*rim+.65*sp);
                    if(k==5)c+=ice*(.18+.28*_Raise);
                    if(k==17)c+=ice*.49;
                }
                float crest=saturate(.6+.4*sin(_Clock*4+p.y*3));
                c+=_Tide*rim*float3(.03,.46,.69)*(.45+.55*crest);
                if(k==11 || k==17)c+=_Tide*ice*crest;
                if(_Mirror>.5)return float4(c*.72,alpha);
                // Preserve the player's sightline when the camera crosses the boss.
                float3 delta=i.world-_Hero-float3(0,.88-.31*_Tuck,0);
                float front=dot(delta,V);
                float3 sep=delta-front*V;
                sep.y*=lerp(.49,.9,_Tuck);
                clip(hash(floor(i.pos.xy))+.001-.94*smoothstep(-.2,.39,front)*(1-smoothstep(.34,.73,length(sep))));
                if((k<20 && p.y<2.0) || length(p.xz)>.21) c+=_Hit*float3(.32,.19,.075);
                return float4(c,alpha);
            }
            ENDCG
        }
    }
}