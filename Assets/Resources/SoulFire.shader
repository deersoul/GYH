Shader "GYH/SoulFire"
{
    SubShader
    {
        Tags {"Queue"="Transparent+10" "RenderType"="Transparent"}
        Pass
        {
            ZWrite Off Cull Off Blend One One
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"
            float _Clock,_Raise,_Strike,_Hit,_Mirror;
            struct In {float4 p:POSITION;float4 uv:TEXCOORD0;};
            struct Data {float4 pos:SV_POSITION;float4 uv:TEXCOORD0;};
            Data vert(In i)
            {
                Data o;
                float t=_Clock,s=i.uv.w,k=i.uv.z;
                float2 q=i.uv.xy;
                float3 center=i.p.xyz;
                float2 size;
                if(k==0)
                {
                    center.y+=.124*sin(t*2.1+s*5)+.22*_Raise;
                    center.x+=.127*sin(t*1.38+s*6);
                    center.z+=.2*sin(t*1.51+s*7);
                    size=float2(.335,.442)*(1+.22*_Raise+.054*sin(t*3+s));
                }
                else if(k==1)
                {
                    float f=frac(s*39+t*(.33+.31*frac(s*81)));
                    float a=s*248+t*.79;
                    float r=.15+.73*frac(s*135)+.17*f;
                    center=float3(r*sin(a),.083+f*(.28+1.21*frac(61*s)),r*cos(a));
                    size=float2(.006,.011)*sin(f*3.14159)*(1.3+2.6*_Raise);
                }
                else if(k==2)
                {
                    float f=frac(t*.59+s);
                    float r=.26+f*.81;
                    center=float3(q.x*r,.021+.013*s,q.y*r);
                    size=0;
                }
                else
                {
                    float a=s*285.6+t*.51;
                    center=float3(sin(a)*.53,.19+.106*sin(t*2.43+s*71),cos(a)*.57);
                    size=float2(.35,.188)*(1+.32*_Strike);
                }
                float3 world=mul(unity_ObjectToWorld,float4(center,1)).xyz;
                if(_Mirror>.5)world.y=-world.y;
                float3 view=mul(UNITY_MATRIX_V,float4(world,1)).xyz;
                view.xy+=q*size;
                o.pos=mul(UNITY_MATRIX_P,float4(view,1));
                o.uv=i.uv;
                return o;
            }
            float hash(float2 p){return frac(47.271*frac(dot(p,float2(.08954,.05491))));}
            float noise(float2 p)
            {
                float2 a=floor(p),f=frac(p); f=f*f*(3-2*f);
                return lerp(lerp(hash(a),hash(a+float2(1,0)),f.x),
                    lerp(hash(a+float2(0,1)),hash(a+1),f.x),f.y);
            }
            float4 frag(Data i):SV_Target
            {
                float t=_Clock,s=i.uv.w,k=i.uv.z;
                float2 q=i.uv.xy;
                float3 blue=float3(.022,.79,1);
                float3 white=float3(.72,1,1);
                float3 c;
                if(k<.5)
                {
                    float2 p=q;
                    float n=noise(5*p-float2(s*37,t*3))+noise(14*p-float2(s*41,t*5))*.42;
                    float f=saturate(p.y+.24);
                    p.x+=f*(.128*sin(11*p.y-t*3+s*23)+.102*sin(17*p.y-t*5)-.22)+.095*(n-.65);
                    float w=(.26+.15*(n-.64))*(1-smoothstep(-.28,.84,p.y));
                    float fire=(1-smoothstep(.28,.41,length(p+float2(0,.19))-.074*(n-.5)))+
                         (1-smoothstep(.0,w+.001,abs(p.x)))*smoothstep(-.48,-.23,p.y)*(1-smoothstep(.5,.86,p.y));
                    float core=length((p+float2(0,.23))*float2(1,.83));
                    c=blue*(.86*fire+.47*exp(-dot(q,q)*5))+white*(1.36*exp(-core*core*55));
                    c*=1-smoothstep(.76,1,length(q));
                }
                else if(k<1.5)c=white*max(0,1-dot(q,q))*(1.28+.7*_Strike);
                else if(k<2.5)
                {
                    float f=frac(t*.59+s);
                    float d=abs(length(q)-.88+.036*sin(q.x*17+t)*cos(q.y*9-t));
                    c=blue*(1-f)*(.76*exp(-130*d)+.25*exp(-22*d));
                }
                else
                {
                    float n=noise(q*3+float2(s*59,t*.9))+.37*noise(q*7-t);
                    c=blue*.18*smoothstep(.4,1.17,n)*max(0,1-dot(q,q));
                }
                return float4(c*(_Mirror>.5?.48:1),0);
            }
            ENDCG
        }
    }
}