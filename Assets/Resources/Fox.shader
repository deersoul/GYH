Shader "GYH/Fox"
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
            float _Clock;
            struct Data {float4 pos:SV_POSITION;float3 color:COLOR;float3 p:TEXCOORD0;float3 uv:TEXCOORD1;};
            Data vert(float4 p:POSITION,float4 c:COLOR,float3 uv:TEXCOORD0)
            {
                Data o;
                if(uv.z==1)
                {
                    float blink=1-smoothstep(.016,.119,abs(frac(_Clock*.28)*3.57-2.63));
                    p.y=lerp(p.y,.004+.018*uv.x-.006*(1-uv.x*uv.x)+.004*uv.y,blink);
                }
                o.pos=UnityObjectToClipPos(p);
                o.color=c.rgb;
                o.p=mul(unity_ObjectToWorld,p).xyz;
                o.uv=uv;
                return o;
            }
            half4 frag(Data i):SV_Target
            {
                float3 n=normalize(cross(ddx(i.p),ddy(i.p)));
                float3 view=normalize(_WorldSpaceCameraPos-i.p);
                if(dot(n,view)<0)n=-n;
                float rim=pow(saturate(1-dot(n,view)),2.5);
                float3 c=i.color;
                float2 q=i.uv.xy;
                int kind=(int)round(i.uv.z);
                if(kind==1)
                {
                    float r=length(float2(q.x*1.56,q.y*(1-q.x*q.x)));
                    float3 ink=float3(.092,.044,.125);
                    float3 amber=lerp(float3(.99,.66,.19),float3(.38,.137,.035),smoothstep(-.75,.38,q.y));
                    c=lerp(ink,amber,smoothstep(.32,.49,r)*(1-smoothstep(.72,.96,r)));
                    c+=.86*(1-smoothstep(.11,.22,length(q-float2(-.21,.29))));
                    c+=.56*(1-smoothstep(.05,.12,length(q-float2(.17,-.42))));
                    return half4(c,1);
                }
                if(kind==3)return half4(.176,.94,.97,1);
                if(kind==2)
                {
                    float a=q.x,t=q.y;
                    float fur=sin(a*18+t*9+sin(7*a-4*t));
                    float band=t+.028*sin(a*4+6*t)+.009*fur;
                    c=lerp(float3(.47,.61,.72),float3(.833,.838,.83),smoothstep(.12,.55,t));
                    c=lerp(c,float3(.055,.62,.76),smoothstep(.63,.78,band));
                    c=lerp(c,float3(.38,1,1),smoothstep(.76,1,t));
                    c+=float3(.05,.09,.083)*fur*.5;
                    c+=float3(.09,.22,.23)*(1-smoothstep(.007,.02,abs(band-.605)));
                    c+=rim*float3(.08,.24,.26);
                    return half4(c,1);
                }
                if(kind==4)return half4(c*(.91+.09*n.y)+.043*rim,1);
                float fur=smoothstep(.35,.62,min(c.g,c.b));
                c=lerp(c,c*.43+float3(.335,.352,.38),fur);
                c*=.89+.11*saturate(n.y+.34);
                c+=fur*rim*float3(.042,.112,.142);
                return half4(min(c,float3(.804,.847,.896)),1);
            }
            ENDCG
        }
    }
}
