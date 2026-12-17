Shader "GYH/BrassBell"
{
    SubShader
    {
        Pass
        {
            Cull Off ZWrite On
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            struct BellPixel {float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 tint:COLOR;};
            BellPixel vert(float4 v:POSITION,float4 color:COLOR,float3 uv:TEXCOORD0)
            {
                BellPixel o;
                if(uv.z<8)v.y+=.037*sin(_Time.y*2.5+v.x*21+v.y*7);
                o.pos=UnityObjectToClipPos(v);
                o.tint=color.rgb;
                o.p=v.xyz;
                return o;
            }
            float stroke(float2 p,float x,float y,float w,float h)
            {
                float2 d=abs(p-float2(x,y))-float2(w,h);
                return length(max(0,d));
            }
            // Incised strokes spelling 단이 on the curved waist of the bell.
            float nameDistance(float2 p)
            {
                float d=stroke(p,-19,7,5,0);
                d=min(d,stroke(p,-24,11,0,4));
                d=min(d,stroke(p,-19,15,5,0));
                d=min(d,stroke(p,-8,10,0,7));
                d=min(d,stroke(p,-5,10,3,0));
                d=min(d,stroke(p,-21,22,0,3));
                d=min(d,stroke(p,-14,25,7,0));
                d=min(d,abs(length(p-float2(10,15))-6));
                return min(d,stroke(p,22,16,0,10));
            }
            float4 frag(BellPixel i):SV_Target
            {
                float3 p=i.p;
                float3 color=i.tint;
                float3 eye=normalize(ObjSpaceViewDir(float4(p,1)));
                float3 normal=normalize(cross(ddy(p),ddx(p)));
                if(dot(normal,eye)<0)normal=-normal;
                if(p.y>.4 || length(p.xz)>.18)return float4(color*1.82,1);
                float3 light=normalize(float3(-.41,.8,.45));
                float diffuse=saturate(dot(normal,light));
                color*=.62+.51*diffuse;
                if(i.tint.r>1.19*i.tint.g && i.tint.g>.2)
                {
                    float3 reflection=reflect(-eye,normal);
                    float gloss=pow(saturate(dot(reflection,normalize(float3(-.7,.18,.64)))),10);
                    float rim=pow(1-saturate(dot(normal,eye)),3);
                    color+=float3(1,.75,.34)*gloss*.68+float3(.18,.23,.3)*rim;
                    if(p.z>.046 && p.y>.148 && p.y<.205)
                    {
                        float2 uv=float2(.135-atan2(p.x,p.z),(.217-p.y)*10.8)*47;
                        float d=nameDistance(uv);
                        float aa=clamp(fwidth(d),.25,1.35);
                        color+=float3(.26,.15,.04)*(1-smoothstep(1.7,2.35,d));
                        color=lerp(color,float3(.19,.076,.027),1-smoothstep(1.32-aa*.5,1.32+aa*.5,d));
                    }
                }
                return float4(color,1);
            }
            ENDCG
        }
    }
}
