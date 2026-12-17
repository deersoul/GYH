Shader "GYH/OpeningRiver"
{
    Properties { _MainTex("River bank", 2D)="white"{} _Paint("Ferry paint", 2D)="white"{} }
    SubShader
    {
        ZWrite Off ZTest Always Cull Off
        CGINCLUDE
        #include "UnityCG.cginc"
        sampler2D _MainTex,_Paint,_Clear;
        float4 _Boat,_Frame;
        float _Seconds,_Crossing;
        static const float2 size=float2(1672,941);
        struct Pixel { float4 pos:SV_POSITION; float2 uv:TEXCOORD0; };
        float halo(float2 p,float2 radii)
        {
            p/=radii;
            return exp2(-dot(p,p));
        }
        float candle(float t)
        {
            return .53+.228*sin(t*2.76+.31*sin(t*1.9))+.13*sin(t*5.63)+.073*sin(t*9.7+.91)+.036*sin(t*15.8);
        }
        ENDCG
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex Background
            #pragma fragment River
            Pixel Background(float4 v:POSITION,float2 uv:TEXCOORD0)
            {
                Pixel o;o.pos=UnityObjectToClipPos(v);o.uv=uv;return o;
            }
            // The two painted shorelines have different silhouettes.
            float waterMask(float2 p)
            {
                float x=p.x,y=p.y;
                if(_Crossing>.5)
                {
                    float top=451+52*saturate((960-x)/700);
                    float right=1302-.32*(y-500);
                    float edge=min(min(y-top,right-x),min(x-208-.88*(y-600),856-.28*(x-620)-y));
                    edge=min(edge,max(824-x,709-y));
                    edge=min(edge,max(634-x,794-y));
                    return smoothstep(2,25,edge);
                }
                float edge=min(y-(445+47*saturate((906-x)/375)),958-x);
                edge=min(edge,min(x-332-.73*(y-551),804-.30*(x-519)-y));
                // Keep the half-submerged cottage fixed above its waterline.
                edge=min(edge,max(888-x,y-492));
                // Bound each mooring post separately so the water still moves in the gaps.
                edge=min(edge,max(abs(x-746)-55,608-y));
                edge=min(edge,max(abs(x-674)-48,761-y));
                edge=min(edge,max(abs(x-828)-33,735-y));
                edge=min(edge,max(889-x,680-y));
                return smoothstep(2,23,edge);
            }
            float4 River(Pixel i):SV_Target
            {
                float2 p=float2(i.uv.x,1-i.uv.y)*size;
                float t=_Seconds;
                float mask=waterMask(p);
                float2 pos=i.uv;
                float glint=0,crest=0,side=0;
                // Three crossing wave trains, shorter and closer together in the distance.
                if(mask>.001)
                {
                    float z=p.y-440;
                    float along=420*log2(1+.004*z);
                    float3 wave=sin(p.x*float3(.036,-.061,.017)+along*float3(.286,.57,.96)
                        +t*float3(-1.95,2.27,-2.8)+sin(.012*p.x+t*.7));
                    side=dot(wave,float3(1.5,1,.47));
                    crest=dot(wave,float3(.51,.28,.21));
                    float depth=saturate(z/220);
                    pos+=mask*(.52+.70*depth)*float2(side*.93,crest*2.05)/size;
                    glint=mask*smoothstep(.64,.94,crest);
                }
                // Expose the clean river and the scenery behind the loose hair and tails.
                // Keep the original face, head ornaments, braid, knot and sleeves.
                float3 col=tex2D(_MainTex,pos).rgb;
                float riverPatch,locks,tails,knot;
                if(_Crossing>.5)
                {
                    riverPatch=max(1-smoothstep(699,785,p.x),smoothstep(1500,1550,p.x));
                    riverPatch=max(riverPatch,halo(p-float2(1069,429),float2(18,31)));
                    riverPatch*=smoothstep(404,418,p.y);
                    locks=halo(p-float2(1280,378),float2(62,46))*(1-smoothstep(1314,1336,p.x));
                    tails=smoothstep(524,538,p.y)*smoothstep(1377,1396,p.x)*(1-smoothstep(753,785,p.y));
                    knot=1-smoothstep(25,34,length((p-float2(1406,548))*float2(1,1.35)));
                }
                else
                {
                    riverPatch=(1-smoothstep(790,825,p.x))*smoothstep(363,397,p.y)*smoothstep(485,550,p.x);
                    locks=halo(p-float2(1189,241),float2(101,60))*(1-smoothstep(1254,1276,p.x));
                    tails=smoothstep(1456,1480,p.x)*smoothstep(337,370,p.y)*(1-smoothstep(711,750,p.y));
                    knot=1-smoothstep(19,27,length(p-float2(1477,494)));
                }
                riverPatch*=1-smoothstep(667,707,p.y);
                float cut=max(smoothstep(.18,.72,riverPatch),max(tails*(1-knot),smoothstep(.14,.43,locks)));
                col=lerp(col,tex2D(_Clear,pos).rgb,cut);
                float shine=saturate(col.r*1.6+col.g*.45);
                col*=1+mask*crest*(.074+.13*shine);
                col+=float3(.44,.77,.88)*glint*(.039+.20*shine);
                float2 lamp=p-lerp(float2(1042,600),float2(1204,775),_Crossing);
                float flicker=candle(t);
                float hot=halo(lamp,lerp(float2(64,93),float2(38,58),_Crossing));
                float bloom=halo(lamp,float2(155,171)*(1-.34*_Crossing));
                col*=1+(flicker-.52)*hot*.36;
                col+=float3(1,.53,.17)*((.014+.12*flicker)*bloom+hot*flicker*.11);
                if(_Crossing>.5)
                {
                    float2 d=(p-_Boat.xy)/_Boat.z;
                    float h=d.y;
                    float flame=candle(t+2.4);
                    float3 gold=float3(1,.54,.17);
                    col+=gold*halo(d-float2(171,-106),float2(39,46))*(.18+.20*flame);
                    // Break up the shadow and the lantern's reflected column at the wave crests.
                    if(h>-21 && h<161 && abs(d.x)<428)
                    {
                        float r=d.x+side*(4+.067*max(0,h));
                        float shineLine=sin(h*1.43+side*1.7-t*2.56+.05*r);
                        float wet=smoothstep(-8,3,h+crest*4)*mask;
                        col*=1-wet*.68*halo(float2(r,h),float2(177,42));
                        float column=halo(float2(r-171,h),float2(17+.17*abs(h),68));
                        col+=gold*wet*column*(.54+flame*.32)*(.29+.97*smoothstep(.28,.93,shineLine));
                        // The wake opens towards the stern and subsides as the ferry slows.
                        float trail=213-d.x;
                        float height=h-.06*trail+side*1.3;
                        float foam=halo(float2(trail-203,height),float2(307,10+.015*trail));
                        foam*=smoothstep(-35,6,trail)*(1-smoothstep(481,630,trail));
                        float waveEdge=sin(.6*height-.06*trail+t*2.4);
                        float wash=mask*foam*smoothstep(.51,1,waveEdge)*(.3+.7*saturate(.48+crest));
                        col+=float3(.53,.8,.83)*wash*(.18+.39*_Boat.w);
                    }
                }
                return float4(col,1);
            }
            ENDCG
        }
        Pass
        {
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex Boat
            #pragma fragment Wood
            Pixel Boat(float4 v:POSITION,float2 uv:TEXCOORD0)
            {
                float t=_Seconds;
                float yaw=.088*_Boat.w+.014*sin(t*.71);
                float pitch=.0058*sin(t*2.21+.8)+.003*sin(t*3.34);
                float roll=.12+.017*sin(t*1.83);
                float3 a=v.xyz;
                float x=a.x*cos(yaw)+a.z*sin(yaw);
                float z=a.z*cos(yaw)-a.x*sin(yaw);
                float y=a.y*cos(roll)+z*sin(roll);
                float2 offset2D=float2(x-y*pitch,y+x*pitch);
                // Suspended lamp lags the rocking of its support.
                if(a.x>155 && a.y < -66 && a.y> -136)
                    offset2D.x+=.047*sin(t*2.21-.78)*(a.y+136);
                float2 screen=_Boat.xy+offset2D*(_Boat.z/(1-z*.00018));
                Pixel o;
                o.pos=mul(UNITY_MATRIX_P,float4(_Frame.xy+screen/size*_Frame.zw,0,1));
                o.uv=uv;
                return o;
            }
            float4 Wood(Pixel i):SV_Target
            {
                float2 p=float2(i.uv.x,1-i.uv.y)*size;
                float3 wood=tex2D(_Paint,i.uv).rgb;
                float lit=halo(p-float2(1001,486),float2(47,72));
                return float4(wood*(1+.52*lit*(candle(_Seconds+2.4)-.38)),1);
            }
            ENDCG
        }
        // Loose locks and silk. Stagger the wave down each strip, pinning its root.
        Pass
        {
            Blend SrcAlpha OneMinusSrcAlpha
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex Wind
            #pragma fragment Thread
            struct Fiber { float4 pos:SV_POSITION;float2 uv:TEXCOORD0;float4 data:TEXCOORD1;float light:TEXCOORD2; };
            Fiber Wind(float4 v:POSITION,float4 strip:TEXCOORD0)
            {
                float u=strip.x,lag=strip.w,t=_Seconds;
                bool hair=strip.z<0;
                float phase=t*1.63-3.65*u-.56*lag;
                float gust=.74+.23*sin(.78*t-lag*.13);
                float air=gust*(sin(phase)+.32*sin(phase*1.91+.35*lag)+.18*sin(t*.91-5*u));
                float twist=sin(phase+1.18);
                float gain=u*(.18+.82*u);
                float3 a=v.xyz;
                if(hair)
                {
                    float lengthScale=_Crossing>.5?.78:1;
                    a.y+=gain*air*16*lengthScale;
                    a.x+=gain*(5*twist+4*sin(phase*.76+lag));
                    a.z+=gain*9*twist;
                }
                else
                {
                    float amp=strip.z>1.5?15:21;
                    a.y+=gain*(air*amp+strip.y*3.4*twist);
                    if(strip.z>1.5)a.x+=gain*8*twist;
                    a.z+=gain*(14*twist+7*strip.y*sin(phase+2.4));
                }
                float2 pivot=_Crossing>.5?float2(1406,548):float2(1477,494);
                float2 screen=pivot+(a.xy-pivot)/(1-.00036*a.z);
                Fiber o;
                o.pos=mul(UNITY_MATRIX_P,float4(_Frame.xy+screen/size*_Frame.zw,0,1));
                o.uv=float2(v.x/size.x,1-v.y/size.y);
                o.data=strip;
                o.light=twist*gain;
                return o;
            }
            float4 Thread(Fiber i):SV_Target
            {
                float u=i.data.x,b=i.data.y;
                if(i.data.z<0)
                {
                    float rim=smoothstep(-.58,.85,b)*(.82+.18*i.light);
                    float glint=.5+.5*sin(26*u+3*i.data.w+i.light);
                    float3 hair=lerp(float3(.12,.074,.06),float3(1,.68,.32),(.19+.81*rim)*(.21+.79*glint));
                    float thin=saturate(-i.data.z*1.1);
                    return float4(hair,(1-smoothstep(.13,1,abs(b)))*(1-u*u*u)*thin*.86);
                }
                float3 silk=tex2D(_MainTex,i.uv).rgb;
                float dye=smoothstep(.025,.13,silk.r-max(silk.g,silk.b)*1.13)*(1-smoothstep(.29,.42,silk.g));
                // Preserve the painted scoring and dark motifs without holes in the fabric.
                float middle=(1-smoothstep(.31,.66,abs(b)))*(1-smoothstep(.83,1,u));
                float3 hem=float3(.44,.102,.064)*(.83+.17*cos(5*b+13*u));
                return float4(lerp(hem,silk,dye)*(1+.135*i.light),max(dye,middle));
            }
            ENDCG
        }
        // Billows of cold fire, reflected under the same horizontal drift.
        Pass
        {
            Blend One One
            CGPROGRAM
            #pragma target 3.0
            #pragma vertex Drift
            #pragma fragment Wisp
            struct Spark { float4 pos:SV_POSITION;float2 local:TEXCOORD0;float3 phase:TEXCOORD1; };
            Spark Drift(float4 v:POSITION,float4 attr:TEXCOORD0)
            {
                float t=_Seconds,k=attr.z;
                float a=t*(.75+.053*k)+k;
                float dx=11*sin(a)+4*sin(a*1.82+k);
                float lift=7+4.7*sin(a*1.35+k)+1.9*sin(2.31*t+k);
                float2 p=v.xy+v.z*(attr.xy+float2(dx,0));
                Spark o;
                o.pos=mul(UNITY_MATRIX_P,float4(_Frame.xy+p/size*_Frame.zw,0,1));
                o.local=attr.xy;
                o.phase=float3(t*2.28+k,lift,.81+.11*sin(a*2.63)+.075*sin(4.81*t+k));
                return o;
            }
            float4 Wisp(Spark i):SV_Target
            {
                float2 p=i.local;
                float t=i.phase.x;
                float h=-p.y-i.phase.y;
                float rise=saturate(h/74);
                float x=p.x-3.8*rise- (2+6*rise)*sin(.123*h-t)*saturate(h/18);
                float3 cyan=float3(.075,.84,.89);
                float3 col=cyan*.23*halo(float2(p.x,h-9),float2(27,26));
                float radius=14.4*pow(1-rise,2.33)+1.14;
                float fade=smoothstep(-2,8,h)*(1-smoothstep(31,74,h));
                float edge=abs(x)/radius;
                float hollow=exp2(-5*abs(edge-.84));
                float flame=(.51*hollow+.27*saturate(1-edge))*fade;
                float w=abs(p.x+2*sin(h*.23-t)*rise);
                float core=halo(float2(w,h-6),float2(5.1,7.4));
                float curl=halo(float2(x-6*sin(.22*h+t),h-19),float2(2,13));
                float fork=abs(p.x-7*sin(h*.071-t*.43)-6*cos(h*.16-t));
                flame+=.35*halo(float2(fork,h-21),float2(1.9,15));
                col+=cyan*(flame+curl*.23)+float3(.81,1,.96)*core;
                // Scatter reflected light into broken horizontal brushstrokes.
                float wave=sin(1.42*p.y+.08*p.x+1.47*t+sin(.67*p.y-t));
                float2 r=float2(p.x+3*wave,p.y);
                float reflection=halo(r,float2(11,28))*smoothstep(-1,3,p.y);
                float ring=length(p*float2(.018,.14));
                float ripple=sin(15*ring-1.38*t+wave*.48);
                float water=halo(p,float2(41,4.2))*(.32+.32*smoothstep(.41,.93,ripple));
                col+=cyan*(reflection*(.14+.45*smoothstep(.32,.95,wave))+water);
                return float4(col*i.phase.z,0);
            }
            ENDCG
        }
    }
}
