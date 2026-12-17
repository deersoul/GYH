Shader "GYH/OpeningRiver"
{
    Properties { _MainTex("River bank", 2D)="white"{} _Paint("Ferry paint", 2D)="white"{} }
    SubShader
    {
        ZWrite Off ZTest Always Cull Off
        CGINCLUDE
        #include "UnityCG.cginc"
        sampler2D _MainTex,_Paint;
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
            // Banks, willow, sleeve, fire wisps and dock stay on dry land.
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
                    float spirits=max(halo(p-float2(462,606),float2(17,43)),halo(p-float2(314,533),float2(14,29)));
                    return smoothstep(2,25,edge)*(1-smoothstep(.15,.52,spirits));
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
                float spirits=max(halo(p-float2(624,467),float2(21,31)),halo(p-float2(755,420),float2(17,32)));
                return smoothstep(2,23,edge)*(1-smoothstep(.14,.5,spirits));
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
                float3 col=tex2D(_MainTex,pos).rgb;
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
    }
}
