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
            #include "FoxCoat.cginc"
            float4 _Gaze;
            float4x4 _LegPose[12];
            struct Data {float4 pos:SV_POSITION;float3 color:COLOR;float3 p:TEXCOORD0;float3 uv:TEXCOORD1;float3 normal:TEXCOORD2;float3 local:TEXCOORD3;};
            Data vert(float4 p:POSITION,float4 c:COLOR,float3 uv:TEXCOORD0,float3 normal:NORMAL)
            {
                Data o;
                o.local=p.xyz;
                if(uv.y<0)
                {
                    int bone=(int)(-uv.y)-1;
                    p=mul(_LegPose[bone],p);
                    normal=mul((float3x3)_LegPose[bone],normal);
                }
                if(uv.z==2)p.xyz=windPlume(p.xyz,uv.y);
                o.pos=UnityObjectToClipPos(p);
                o.color=c.rgb;
                o.p=mul(unity_ObjectToWorld,p).xyz;
                o.normal=UnityObjectToWorldNormal(normal);
                o.uv=uv;
                return o;
            }

            float disk(float2 p,float radius,float aa)
            {
                return 1-smoothstep(radius-aa,radius+aa,length(p));
            }
            float3 foxFace(float3 fur,float3 p)
            {
                if(p.z<.01)return fur;
                float2 f=float2(abs(p.x),p.y);
                float aa=clamp(fwidth(p.y)*.68,.0009,.004);
                // Tangent of the orbital surface in FoxArt.Skull. Project
                // the iris and both lids together, including in profile.
                float2 socket=float2(dot(float2(f.x-.090,p.z-.173),float2(.8,-.6)),f.y-.008);
                float x=socket.x/.044;
                float h=saturate(1-x*x);
                float blink=1-_Gaze.z;
                float arc=.005*x-.008*h*(1-blink);
                float y=socket.y-arc;
                float archHeight=sqrt(h)*(.79+.21*h)*blink;
                float hi=.032*archHeight,lo=-.028*archHeight;
                // Painted vermilion temple feathers, faded into the guard hairs.
                float3 ink=float3(.105,.047,.111);
                float3 rouge=float3(.64,.071,.115);
                float cheek=disk((f-float2(.126,-.033))*float2(.81,1.4),.044,.038);
                fur=lerp(fur,float3(1,.594,.576),.45*cheek);
                float u=(f.x-.109)/.059;
                float stripe=f.y+.049-.042*u*u-.006*u;
                float wing=saturate(1-abs(2*u-1));
                float marks=1-smoothstep(.006*wing,.006*wing+aa,abs(stripe));
                marks+=1-smoothstep(.004*wing,.004*wing+aa,abs(stripe+.016));
                fur=lerp(fur,rouge,saturate(marks)*smoothstep(.01,.2,wing));
                float brow=(f.x-.09)/.021;
                float arch=.064+.004*brow-.004*brow*brow-.004*_Gaze.z;
                fur=lerp(fur,rouge,.66*(1-smoothstep(.004,.004+aa,abs(f.y-arch)+.004*brow*brow)));
                float shine=disk(f-float2(.103,-.039),.0038,aa);
                fur+=shine*float3(.53,.29,.09);
                // The pupil moves under the lid. Let the upper lid cast a
                // narrow shadow and keep the reflected lights on the cornea.
                float sclera=max(max(y-hi,lo-y),abs(x)*.04-.04);
                float upper=max(abs(y-hi)-.0025*h,abs(x)*.04-.04);
                float liner=min(upper,max(abs(y-lo)-.00065,abs(x)*.04-.04));
                float2 cornea=(socket+float2(.0015,0))/.037;
                float2 iris=cornea-float2(sign(p.x)*_Gaze.x,_Gaze.y);
                float radius=length(iris);
                float3 amber=lerp(float3(.992,.607,.214),float3(.288,.104,.048),smoothstep(-.85,.46,iris.y));
                float angle=atan2(iris.y,iris.x+.00001);
                float grain=sin(angle*37+radius*5)+.42*sin(angle*71-radius*8);
                amber+=float3(.046,.029,.015)*grain*smoothstep(.44,.73,radius);
                float3 eye=lerp(amber,ink,smoothstep(.77,.99,radius));
                eye=lerp(eye,float3(.321,.191,.15),smoothstep(1.01,1.13,radius));
                eye=lerp(eye,float3(.064,.034,.065),disk(iris*float2(1.16,.96),.595,.052));
                eye*=.54+.46*smoothstep(.0,.019,hi-y);
                eye+=float3(.137,.186,.248)*disk((cornea-float2(0,.46))*float2(.77,1.66),.51,.17);
                eye+=disk(cornea-float2(-sign(p.x)*.245,.268),.118,.048)*1.12;
                eye+=disk(cornea-float2(-sign(p.x)*.41,.12),.045,.034)*.71;
                eye+=float3(.18,.115,.058)*disk((iris-float2(.13,-.68))*float2(.53,1.37),.117,.088);
                fur=lerp(fur,ink,1-smoothstep(-aa,aa,liner));
                fur=lerp(fur,eye,(1-smoothstep(-aa,aa,sclera))*smoothstep(.02,.16,blink));
                float lip=abs(f.y+.079+.004*sin(f.x*105)-.004*f.x/.041);
                float smile=1-smoothstep(.0012,.0018+aa,lip+.002*pow(saturate(f.x/.044),4));
                smile*=1-smoothstep(.032,.045,f.x);
                smile=max(smile,(1-smoothstep(.0009,.0016+aa,f.x))*step(-.079,f.y)*step(f.y,-.062));
                return lerp(fur,float3(.19,.08,.114),smile);
            }
            half4 frag(Data i):SV_Target
            {
                float3 n=normalize(i.normal);
                float3 view=normalize(_WorldSpaceCameraPos-i.p);
                if(dot(n,view)<0)n=-n;
                float rim=pow(saturate(1-dot(n,view)),2);
                float3 light=normalize(float3(-.47,.83,-.39));
                float sun=saturate(dot(n,light)*.55+.52);
                float gloss=saturate(dot(n,normalize(light+view)));
                float3 c=i.color;
                float2 q=i.uv.xy;
                int kind=(int)round(i.uv.z);
                if(kind==2)
                {
                    float a=q.x,t=saturate(q.y);
                    float flow=a+.046*sin(5*t+3*a)+.012*cos(13*t+8*a)-.17*t;
                    float4 nap=tex2D(_Grain,float2(flow*.477465,2.1*t));
                    float band=t+.036*sin(a*5+t*6)+.048*nap.g-.01;
                    c=plumeDye(band,t);
                    c*=.536+.235*sun+.302*nap.r+.178*nap.g;
                    float water=t+.024*cos(a*4+8*t)+.004*sin(a*9-3*t);
                    float crest=sin(a*4+8*t);
                    float inlay=1-smoothstep(.004,.011,abs(water-.609));
                    float bead=abs(water-.579)+.066*abs(crest);
                    inlay=max(inlay,1-smoothstep(.011,.018,bead));
                    c=lerp(c,float3(.982,.69,.327),inlay);
                    float pulse=pow(saturate(.5+.5*cos(t*11-_Clock*2.64+a*2)),6);
                    c+=float3(.066,.238,.253)*(rim+smoothstep(.60,.91,t)*pulse*.49);
                    return half4(c,1);
                }
                if(kind==3)
                {
                    float shine=.87+.13*sin(_Clock*2.73);
                    c=lerp(float3(.018,.167,.264),float3(.04,.974,.847),saturate(.54-.71*n.y))*shine;
                    return half4(c+rim*float3(.21,.57,.56)+pow(gloss,38)*1.4,1);
                }
                if(kind==5)return half4(float3(.91,.477,.131)*(.54+.39*sun)+float3(.93,.78,.416)*(.84*pow(gloss,29)+.25*rim+.24*pow(saturate(-n.y),4)),1);
                if(kind==7)return half4(float3(.117,.051,.092)+.53*pow(gloss,35)+.078*rim,1);
                if(kind==4)return half4(c*(.68+.49*sun)+float3(.23,.077,.035)*(rim+pow(gloss,10)),1);

                float3 shadow=float3(.344,.392,.524);
                float3 fur=lerp(shadow,float3(.841,.804,.761),smoothstep(-.16,1.15,sun+.09));
                // Short hairs radiate away from the muzzle. Body hair lies
                // along the flanks, turning downward on the chest.
                float3 p=i.local;
                float2 fibre;
                if(kind==1)
                {
                    float3 d=normalize(p-float3(0,-.048,.042));
                    fibre=float2(atan2(d.y,d.x)*.795775,2.87*d.z);
                }
                else if(i.uv.y<0)fibre=float2(4.4*(p.x+.61*p.z),2.2*p.y);
                else if(kind==6)fibre=float2(q.x*.32,q.y*.83);
                else fibre=float2(3.4*(p.y+.5*abs(p.x)-.19*p.z),2.8*p.z+1.45*p.y);
                fibre.x+=.003*sin(8*fibre.y+7*fibre.x);
                float4 nap=tex2D(_Grain,fibre);
                float contrast=kind==1?.66:(i.uv.y<0?.61:.93);
                fur*=.915+.085*c+contrast*(.18*(nap.r-.5)+.066*(nap.g-.5));
                fur+=rim*float3(.13,.204,.228);
                if(kind==1)
                {
                    fur=lerp(fur,float3(.826,.787,.754),.15+.20*smoothstep(.134,.24,i.local.z));
                    fur=foxFace(min(fur,float3(.804,.812,.853)),i.local);
                }
                if(kind==6)
                {
                    float cavity=(.78-.48*q.y*q.y)-abs(q.x);
                    float3 velvet=lerp(float3(.998,.604,.538),float3(.312,.106,.217),smoothstep(.10,.89,q.y));
                    fur=lerp(fur,velvet,smoothstep(.0,.09,cavity)*(1-smoothstep(.69,.79,q.y)));
                    fur=lerp(fur,float3(.125,.309,.421),smoothstep(.785,1,q.y));
                    fur+=float3(.24,.132,.038)*(1-smoothstep(.009,.03,abs(q.y-.795-.038*q.x)));
                }
                return half4(kind==1?fur:min(fur,float3(.801,.806,.836)),1);
            }
            ENDCG
        }
    }
}
