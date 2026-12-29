Shader "GYH/River"
{
    Properties
    {
        _Atlas ("Materials",2D)="white"{}
        _Bank ("Opposite shore",2D)="white"{}
        _Portrait ("Face",2D)="white"{}
        _Silks ("Hanbok",2D)="white"{}
        _TuhoInlay ("Tuho gold leaf",2D)="black"{}
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _Needles, _TuhoInlay;
            sampler2D _Atlas, _Bank, _Reflection, _Portrait, _Silks;
            float _Blink, _Webtoon, _Fishing;
            float4 _Expression;
            float _MirrorPass;
            float3 _BodyOrigin,_BodyRight,_BodyUp,_BodyNorth;
            float3 BodyVector(float3 p)
            {
                return _BodyRight*p.x+_BodyUp*p.y+_BodyNorth*p.z;
            }
            float3 _Hero, _Lantern, _Ghost, _Face;
            float4 _ShadeFocus;
            float _PastVillage;
            float4 _MoonFront; // origin xz, radius, village active
            float _MoonLayer; // signed per-renderer era
            float _Clock, _Tuck, _Sight, _Beacon, _ShrineDusk;
            float4 _Skiff; // xz centre, signed speed, reserved
            struct App { float4 vertex:POSITION; fixed4 color:COLOR; float3 uv:TEXCOORD0; float3 smoothN:TEXCOORD1; };
            struct Data { float4 pos:SV_POSITION; float4 tint:COLOR; float3 world:TEXCOORD0; float3 uv:TEXCOORD1; float4 screen:TEXCOORD2; float3 smoothN:TEXCOORD3; };
            Data vert(App i)
            {
                Data o;
                float3 p=i.vertex.xyz;
                // 192 marks local player vertices. Scenery, ghost and world
                // effects share the shader but already use world coordinates.
                bool body=i.color.a>.70 && i.color.a<.80;
                if(body)p=_BodyOrigin+BodyVector(p);
                if(i.uv.z>=41 && i.uv.z<=45)
                {
                    float gust=sin(_Clock*1.12+p.x*.52+p.z*.74)+.29*sin(_Clock*2.83+p.x*1.31+p.z*1.41);
                    float flex=saturate(p.y*1.76);
                    if(i.uv.z==44)flex=.45+1.9*saturate((5.4-p.y)*.29);
                    else if(i.uv.z==42 || i.uv.z==43)flex=2.66*saturate((p.y+.72)*.56);
                    p.xz+=float2(.043,.018)*flex*gust;
                    if(i.uv.z==44)p.y+=.04*cos(_Clock*1.29+p.x+p.z*1.37);
                }
                if(i.uv.z==40)
                {
                    float s=i.uv.x,f=1-i.uv.y;
                    float phase=2.5*_Clock+8*s-1.3*f;
                    p.z+=f*(.22*sin(phase)+.055*cos(phase*1.6));
                    p.x+=f*(.1*sin(phase-.52)+.12);
                    p.y+=.077*f*sin(phase);
                }
                if(i.uv.z==37 || i.uv.z==38)
                {
                    float phase=_Clock*1.18+p.z*.53+p.x*.31;
                    float curve=saturate(p.y*.119);
                    p.xz+=float2(.095,.044)*curve*curve*(sin(phase)+.32*sin(2.39*phase));
                    if(i.uv.z==38 && i.uv.y>=0)
                        p.y+=.027*(i.uv.x+i.uv.y)*sin(phase*2.7+p.x*4);
                }
                if(i.uv.z==11 || i.uv.z==31)
                {
                    float wind=sin(_Clock*1.61+p.x*.75+p.z*1.12)+.38*sin(_Clock*3.4+p.z*2.1);
                    float flex=i.uv.z==31?.045:(p.z< -10?saturate(p.y*2.6)*.087:.044);
                    p.x+=flex*wind;
                    p.z+=flex*.56*cos(_Clock*1.42+p.x*1.25+p.y);
                }
                p=mul(unity_ObjectToWorld,float4(p,1)).xyz;
                float3 reflected=p;
                if(_MirrorPass>.5) reflected.y=-p.y;
                o.pos=UnityWorldToClipPos(reflected);
                o.screen=ComputeScreenPos(o.pos);
                o.tint=i.color;
                o.world=p;
                o.uv=i.uv;
                o.smoothN=body?BodyVector(i.smoothN):i.smoothN;
                return o;
            }

            float hash(float2 p)
            {
                float3 q=frac(p.xyx*.1031);
                q+=dot(q,q.yzx+33.33);
                return frac((q.x+q.y)*q.z);
            }
            float noise(float2 p)
            {
                float2 a=floor(p), f=frac(p);
                f=f*f*(3-2*f);
                return lerp(lerp(hash(a),hash(a+float2(1,0)),f.x),
                    lerp(hash(a+float2(0,1)),hash(a+1),f.x),f.y);
            }
            float sq(float a){return a*a;}
            float dist2(float2 v){return dot(v,v);}
            float glint(float3 p,float3 L,float3 view,float ripple)
            {
                float3 d=L-p;
                float3 h=normalize(normalize(d)+view);
                float2 e=h.xz+float2(ripple,ripple*.55);
                return 1.35*exp2(-dot(e,e)*26)/(1+dot(d,d)*.067);
            }
            // Use the same angle on both sides of the waterline, even when the camera is off-centre.
            float shoreU(float2 direction)
            {
                float u=atan2(direction.x,direction.y)*.63661977+.749;
                // Seam at the back of the forest, with the moon over the mouth of the pier.
                return 1-abs(2*frac(u*.5)-1);
            }
            sampler2D _BankShade,_ActorShade;
            float4 _FieldTile,_MovingTile,_MoonRay;
            float _BankLighting;
            float eclipse(sampler2D map,float4 tile,float2 projected,float y,float spread)
            {
                float2 q=(projected-tile.xy)*tile.z;
                float inside=saturate((.5-max(abs(q.x),abs(q.y)))*16);
                float2 u=q+.5;
                float2 r=tile.w*spread*float2(.91,.41);
                float2 s=float2(-r.y,r.x);
                float4 h=float4(tex2D(map,u+r).r,tex2D(map,u-r).r,tex2D(map,u+s).r,tex2D(map,u-s).r);
                return dot(smoothstep(.044,.164,10*h-y),float4(.25,.25,.25,.25))*inside;
            }
            float shadowAt(float3 p)
            {
                if(_BankLighting<.5 || p.z< -56 || p.z>16)return 0;
                float2 q=p.xz+p.y*_MoonRay.xy;
                float b=eclipse(_BankShade,_FieldTile,q,p.y,.92);
                float a=eclipse(_ActorShade,_MovingTile,q,p.y,1.07);
                return max(.63*b,.89*a);
            }
            // The vessel mesh stores the turn around the axis and the slope of
            // the potter's profile. Reconstruct a continuous normal at any distance.
            float3 tuhoWare(float2 uv,float3 p,float3 view,float3 clay,int kind)
            {
                float angle=uv.x*6.2831853;
                float3 radial=float3(-sin(angle),0,cos(angle));
                float3 normal=radial*cos(uv.y)+float3(0,sin(uv.y),0);
                float h=p.y;
                if(kind==53)
                {
                    float light=smoothstep(.68,.94,h);
                    return float3(.038,.022,.033)+light*light*(.12+.21*saturate(-radial.z))*clay;
                }
                float3 reflected=reflect(-view,normal);
                float edge=1-saturate(dot(view,normal));
                float seat=smoothstep(.04,.26,h);
                float3 key=normalize(float3(-.55,.73,-.59));
                float diffuse=saturate(dot(normal,key));
                float lantern=pow(saturate(dot(reflected,normalize(float3(-.87,.56,-.28)))),21);
                float sky=pow(saturate(dot(reflected,normalize(float3(.42,.79,-.41)))),7);
                float wick=pow(saturate(dot(reflected,normalize(float3(-.87,.56,-.28)))),180);
                float band=exp(-sq((reflected.y-.18)*13))*smoothstep(.23,.92,abs(reflected.x));
                float grain=noise(p.xz*75+h*39);
                float3 color=clay*(.49+.54*diffuse+.18*normal.y)*(.94+.09*grain);
                color*=.64+.36*seat;
                color+=float3(.12,.22,.34)*(sky+.41*edge*edge);
                color+=float3(1,.58,.24)*(.22*lantern+.43*wick+.11*band);

                // Four repeats around the belly. Use continuous gradients at the seam.
                float2 tile=float2(uv.x*4+.5,(h-.105)/.566);
                float2 coord=float2(.5*(frac(tile.x)+step(clay.r,clay.g)),saturate(tile.y));
                float2 grad=tile*float2(.5,1);
                float inlay=tex2Dgrad(_TuhoInlay,coord,ddx(grad),ddy(grad)).r;
                float thin=clamp(fwidth(h),.001,.014);
                float borderDist=min(abs(h-.136),min(abs(h-.649),abs(h-.83)));
                float trim=1-smoothstep(.004,.004+thin,borderDist);
                float petals=.619-.036*abs(cos(angle*9));
                float leaf=abs(h-petals);
                float seed=length(float2(sin(angle*9)*.030,h-.609));
                float filigree=min(leaf-.003,seed-.009);
                trim=max(trim,1-smoothstep(0,thin,filigree));
                float lip=min(abs(h-.885)-.008,abs(h-.918)-.005);
                trim=max(trim,1-smoothstep(0,thin,lip));
                float3 gilding=float3(1,.685,.294)*(.60+.46*diffuse+.21*normal.y+.06*grain);
                gilding+=float3(.56,.46,.33)*(.34*sky+.42*lantern+.34*wick+.26*band);
                float metal=kind==52?1:max(trim,inlay);
                return lerp(color,gilding,metal);
            }
            float3 night(float3 rgb,float3 pos,float dist)
            {
                float3 result=rgb;
                if(_MoonFront.w>.5 && pos.z< -423)
                {
                    float d=distance(pos.xz,_MoonFront.xy)-_MoonFront.z;
                    float past=1-smoothstep(-1.7,1.7,d);
                    float3 dusk=lerp(float3(.071,.144,.223),float3(.29,.186,.151),past);
                    float veil=smoothstep(6,37,dist)*(.44+.38*exp(-abs(pos.y)*1.36));
                    float3 tone=lerp(float3(.74,.92,1.1),float3(1.12,.992,.838),past);
                    float edge=1-smoothstep(0,1.18,abs(d));
                    return lerp(rgb*tone,dusk,veil)+float3(.4,.68,.65)*edge*edge*.42;
                }
                if(pos.z< -130)
                {
                    if(_Skiff.y < -275)
                    {
                        float band=noise(pos.xz*.16+float2(.15,-.063)*_Clock);
                        float fog=smoothstep(4,24,dist)*(.46+.45*exp(-abs(pos.y-.26)*.72));
                        float3 haze=lerp(float3(.064,.132,.186),float3(.31,.471,.52),band*.82);
                        if(pos.z< -342 && pos.z> -378)
                        {
                            fog*=.57+.2*smoothstep(18,43,dist);
                            haze*=float3(.57,.72,.95);
                        }
                        result=lerp(rgb*float3(.75,.91,.93),haze,fog);
                    }
                    else
                    {
                        float mist=smoothstep(5,32,dist)*(.78+.18*exp(-abs(pos.y)*.57));
                        result=lerp(rgb*float3(.79,.86,.96),float3(.112,.19,.244),mist);
                    }
                }
                else if(pos.z> -54 && pos.z<36 && _Hero.z> -67 && _Hero.z<32)
                {
                    float valley=smoothstep(6,41,dist);
                    float height=exp2(-1.53*abs(pos.y-.27));
                    float haze=valley*(.31+.29*height);
                    result=lerp(rgb,float3(.082,.209,.287)+height*float3(.04,.062,.075),haze);
                }
                else
                {
                    float fog=saturate((dist-9)*.026)*(.63+.37*exp(-abs(pos.y)*.64));
                    result=lerp(rgb,float3(.063,.153,.232),fog*.79);
                }
                return result;
            }
            float4 frag(Data i):SV_Target
            {
                float3 p=i.world;
                float3 view=normalize(_WorldSpaceCameraPos.xyz-p);
                float dist=distance(_WorldSpaceCameraPos.xyz,p);
                if(abs(_MoonLayer)>.1 && _MoonFront.z<85)
                {
                    float wave=_MoonFront.z-distance(p.xz,_MoonFront.xy)+.27*sin(p.x*3.8+p.z*2.75+p.y*3.4);
                    clip(_MoonLayer*wave);
                }
                float3 n=normalize(cross(ddy(p),ddx(p)));
                if(i.tint.a>.55 && i.tint.a<.9 && dot(i.smoothN,i.smoothN)>.05) n=normalize(i.smoothN);
                if(dot(n,view)<0) n=-n;
                float3 rgb=i.tint.rgb;
                float2 uv=i.uv.xy;
                int kind=(int)round(i.uv.z);
                // The shrine and the four road lanterns are baked into the same mesh.
                if(_ShrineDusk>0 && p.z>96 && p.z<123 && abs(unity_ObjectToWorld._m23)<.01)
                {
                    float off=smoothstep(.03,.62,_ShrineDusk+.13*(p.x<0?1:-1));
                    if(kind==7 || kind==3 || kind==49)
                        return float4(lerp(rgb,float3(.031,.065,.109)+.032*abs(n.y),off),1);
                    rgb*=lerp(float3(1,1,1),float3(.32,.43,.7),off);
                }
                // Fade nearby leaves and suspended offerings without cutting through roof geometry.
                if(p.z< -339 && _Hero.z< -339 && _MirrorPass<.5 && p.y>.095 &&
                   abs(unity_ObjectToWorld._m23)<.01 && i.tint.a>.95)
                {
                    float gap=distance(_WorldSpaceCameraPos.xyz,_Hero+float3(0,1,0))-dist;
                    // Include the village willow trunk and hanging stems when they block combat.
                    bool willow = (kind==11 || kind==12 || kind==15) && abs(p.x+3.29)<4.1 && abs(p.z+359.8)<4.3;
                    // In a close shot the hero remains at the interaction point.
                    // Keep foreground foliage out of the lens instead of stippling
                    // it against the two actors' faces.
                    if(_PastVillage>.5)
                    {
                        if((willow || kind==11 || kind==31 || (kind>=41 && kind<=45)) && dist<3.65) discard;
                    }
                    else if(willow && _ShadeFocus.w>.5)
                    {
                        // The spirit may be farther from the camera than Soha.
                        float farther = max(gap,distance(_WorldSpaceCameraPos.xyz,_ShadeFocus.xyz)-dist);
                        clip(hash(floor(i.pos.xy))-smoothstep(-.18,.18,farther));
                    }
                    else if(willow || kind==11 || kind==31 || (p.y>3.87 && abs(p.x)<7.9) || p.z> -344)
                        clip(hash(floor(i.pos.xy)) - smoothstep(.32,1.16,gap));
                }
                if(kind==32)clip(dist-3.95);
                if(_MirrorPass>.5)
                {
                    clip(p.y-.07);
                    if(kind==10) discard;
                    if(kind==7 || kind==3 || kind==49) return float4(1,.66,.25,1);
                    return float4(rgb*.86,1);
                }
                // Fade only the part of the ferryman between the camera and the hero.
                // A shared screen-space mask cuts all overlapping folds equally.
                if(i.tint.a<.5)
                {
                    float3 center=_Hero+float3(0,.88-.31*_Tuck,0);
                    float3 offset=p-center;
                    float depth=dot(offset,view);
                    float3 delta=offset-depth*view;
                    delta.y*=lerp(.49,.9,_Tuck);
                    float fade=smoothstep(-.2,.39,depth)*(1-smoothstep(.34,.73,length(delta)));
                    float pattern=frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711056,.00583715))));
                    clip(pattern-.94*fade);
                }
                float t=_Clock;
                float2 q=p.xz;
                if(kind==37 || kind==38)
                {
                    clip(dist-3.95);
                    float3 lit=float3(.37,.52,.61)+float3(.31,.38,.46)*saturate(n.y*.45+n.x*.48+.57);
                    if(kind==37)
                    {
                        float v=frac(uv.y);
                        float ring=1-smoothstep(.012,.049,abs(v-.053));
                        float grain=noise(float2(uv.x*71,uv.y*2.7));
                        rgb*=.86+.22*grain+.13*sin(uv.x*6.283)-.37*exp(-sq((v-.118)*27));
                        rgb=lerp(rgb,float3(.57,.616,.357),.73*ring);
                        rgb+=.085*exp(-sq((uv.x-.676)*23));
                    }
                    else if(uv.y>=0)
                    {
                        float rib=1-smoothstep(.008,.066,abs(uv.x-uv.y));
                        rgb*=.67+.34*uv.x+.27*rib;
                        rgb+=float3(.019,.045,.051)*saturate(n.y);
                    }
                    return float4(night(rgb*lit,p,dist),1);
                }
                if(kind==19)
                {
                    float2 flow=q*float2(14,19)+p.y*9+t*3;
                    float froth=noise(flow)*.63+noise(flow*3.1)*.37;
                    float foam=smoothstep(.57,.87,froth+p.y*.72);
                    float3 water=lerp(float3(.04,.19,.27),float3(.17,.62,.74),froth);
                    water+=float3(.13,.23,.29)*pow(1-saturate(dot(view,n)),2);
                    return float4(lerp(water,float3(.78,1.07,1.17),max(foam,step(.7,rgb.r))),1);
                }
                float3 gold=float3(1,.49,.145);
                if(kind==40)
                {
                    float dye=sin(uv.x*31+uv.y*3.7);
                    float hem=1-smoothstep(.01,.043,min(uv.y,1-uv.y));
                    float3 silk=lerp(rgb,float3(.38,.131,.083),hem);
                    float fibre=noise(uv*float2(158,96));
                    float edge=uv.y-.034*fibre-.069*smoothstep(.59,.77,noise(uv*float2(79,4)));
                    clip(edge);
                    return float4(night(silk*(.61+.12*dye+.16*fibre)*float3(.84,.91,1),p,dist),1);
                }
                if(kind>=41 && kind<=45)
                {
                    // Subpixel foliage can cover an MSAA sample outside the pixel centre.
                    float pixelWidth=min(.5,fwidth(uv.x));
                    uv=saturate(uv);
                    float across=abs(uv.x*2-1);
                    float vein=1-smoothstep(.03,.15+pixelWidth,across);
                    float back=saturate(dot(n,float3(-.38,.73,.56)));
                    float wash=.48+.44*back+.18*saturate(n.y);
                    float sky=(kind==44?.67+.27*uv.y:smoothstep(-.12,.39,p.y));
                    float3 key=float3(.33,.58,.84)*wash+float3(.052,.085,.103);
                    float2 post=float2(p.x<0?-6.92:6.92,clamp(round(p.z/8),-1,1)*8);
                    float lamp=1.57/(1+dist2(q-post)+sq(p.y-1.33));
                    lamp+=1.6/(1+dist2(q-_Lantern.xz)+sq(p.y-_Lantern.y));
                    lamp+=1.82/(1+.41*dist2(q-float2(-9.1,-21)));
                    lamp+=.87/(1+.42*dist2(float2(abs(q.x)-3,q.y+12)));
                    key+=gold*lamp*(.55+.53*back);
                    if(kind==43)
                    {
                        float strand=sin(uv.x*29+uv.y*3)*.16;
                        rgb*=float3(.88,.92,1.15)*(.82+strand+.27*uv.y);
                        key+=float3(.15,.21,.29);
                    }
                    else if(kind!=45)
                    {
                        rgb*=(.86+.14*vein+.14*across)*(.54+.55*sky);
                        if(kind==41 || kind==42)
                        {
                            rgb*=.70+.43*uv.y;
                            key+=float3(.16,.19,.083)*(.58+.42*uv.y);
                        }
                        if(kind==44)
                        {
                            rgb=lerp(rgb,rgb*float3(1.63,1.23,.68),smoothstep(.21,.93,uv.y));
                            key+=float3(.123,.17,.115)*pow(1-saturate(dot(n,view)),2);
                        }
                    }
                    float3 edge=float3(.073,.114,.125)*sky*across*back*(1-.91*pixelWidth);
                    return float4(night(rgb*key+edge,p,dist),1);
                }
                if(kind>=46 && kind<=48)
                {
                    float2 face=abs(n.y)>.74?q:float2(abs(n.x)>abs(n.z)?p.z:p.x,p.y);
                    float grain=noise(face*51);
                    float speck=noise(face*12+grain*.37);
                    float fill=saturate(dot(n,float3(-.38,.81,.44))*.47+.51);
                    float3 light=float3(.37,.524,.713)*(.37+.68*fill);
                    float inn=1.65/(1+.32*dist2(float2(p.x+9.72,p.z+21)));
                    float dock=1.47/(1+.51*dist2(float2(abs(p.x)-7.08,p.z-round(p.z/4)*4)));
                    float window=(.21+inn+dock)*exp(-sq((p.y-1.57)*1.14));
                    float candle=.87/(1+dist2(q-_Lantern.xz));
                    if(kind==47)
                    {
                        float trace=noise(uv*float2(930,7));
                        float bundle=noise(uv*float2(117,2.25));
                        float thread=noise(uv*float2(615,25)+bundle*.31);
                        float compression=smoothstep(.0,.062,abs(frac(uv.y*4+.5)-.5));
                        rgb*=.41+.42*trace+.37*bundle+.31*thread;
                        rgb*=.78+.22*compression;
                        light+=float3(.131,.087,.096)+gold*.56*exp(-sq((p.y-2.43)*4));
                    }
                    else
                    {
                        float occ=shadowAt(p);
                        light*=1-.68*occ;
                        light+=gold*(window*.51+candle*.68);
                        rgb*=.64+.37*grain+.26*speck;
                        if(kind==46)
                        {
                            float moss=smoothstep(.64,.94,speck+.29*grain)*(1-smoothstep(.06,.29,p.y));
                            rgb=lerp(rgb,float3(.156,.193,.094),moss);
                            rgb*=.46+.54*smoothstep(0,.236,p.y);
                        }
                        else rgb*=.68+.32*smoothstep(.0,.58,2.43-p.y);
                    }
                    return float4(night(rgb*light,p,dist),1);
                }
                if(kind==39)
                {
                    float2 border=min(uv,1-uv);
                    float grit=noise(q*81);
                    float chips=min(border.x,border.y)+.034*(grit-.5);
                    float bevel=smoothstep(0,.039,chips);
                    float wide=noise(q*1.63), veins=noise(q*17+wide*3);
                    float damp=smoothstep(.31,.76,wide*.84+veins*.24);
                    float2 offset=q-float2(-10.44,-21);
                    float window=1.3/(1+.26*offset.x*offset.x+.17*offset.y*offset.y);
                    float lantern=1.22/(.94+2.56*dist2(q-_Lantern.xz));
                    float occlusion=shadowAt(p);
                    float3 light=float3(.39,.53,.72)*(1-.72*occlusion)+gold*(window+.52*lantern)*(1-.44*occlusion);
                    float shade=.84*exp(-dist2(q-_Hero.xz)*5.7)+.72*exp(-dist2(q-float2(-8.52,-21.1))*6);
                    shade+=.42*exp(-dist2((q-float2(-8.14,-21.21))*float2(1.23,2.4)));
                    float3 stone=rgb*light*(.44+.43*grit+.32*veins)*(.43+.57*bevel)*(1-.4*damp);
                    float ripple=.158*(veins-.45)+.087*(grit-.5);
                    float glimmer=glint(p,float3(-9.89,1.89,-20.9),view,ripple)+glint(p,_Lantern,view,ripple);
                    float slit=smoothstep(.1,.32,abs(frac(q.y*2.8+veins*.14)-.5));
                    stone+=gold*(.26+.6*slit)*glimmer*(.33+damp)+float3(.092,.15,.19)*damp*(1-view.y);
                    return float4(stone*(1-saturate(shade*.86)),1);
                }
                if(kind==29)
                {
                    // Intersecting footpaths, weathered gravel and pools of window light.
                    float2 uvStone=frac(q*.147)*.474+float2(.012,.511);
                    float grain=.45*tex2D(_Atlas,uvStone).g+.55*noise(q*8);
                    float patches=noise(q*.73)+.37*noise(q*4.46)+.21*noise(q*15);
                    float lane=min(abs(q.x-2*sin((q.y+10)*.26)),abs(q.y+21-1.75*sin(q.x*.22)));
                    lane=min(lane,abs(q.y+37+1.65*sin(q.x*.18)));
                    float fork=abs(abs(q.x)-clamp((-q.y-55)*.8,0,9));
                    float forest=min(abs(q.x),max(0,length(q-float2(0,-86))-5));
                    lane=lerp(lane,fork,smoothstep(47,53,-q.y));
                    lane=min(lane,forest+5*(1-smoothstep(62,73,-q.y)));
                    if(q.y>59)lane=max(0,abs(q.x-.63*sin((q.y-59)*.49))-smoothstep(70,75,q.y)*3);
                    float broken=patches*.98+noise(q*2.65)*.57-.99;
                    float path=1-smoothstep(.94,2.91,lane+broken);
                    float3 meadow=lerp(float3(.085,.131,.111),float3(.264,.292,.131),saturate(patches*.92));
                    float3 soil=lerp(float3(.275,.226,.201),float3(.525,.438,.335),saturate(grain*.83+patches*.42));
                    float dust=noise(q*24);
                    float moss=smoothstep(.62,.94,patches+grain*.24);
                    meadow=lerp(meadow*float3(.58,.84,.91),float3(.24,.32,.148),moss);
                    float track=smoothstep(.43,.8,grain+.18*broken);
                    float3 base=lerp(meadow,soil,path)*(.49+grain*.76+.33*dust);
                    base*=.86+.26*track;
                    float damp=smoothstep(.67,.91,patches-.13*grain)*path;
                    base*=1-.3*damp;
                    float3 l=_Lantern-p;
                    float candle=2.38/(.77+dot(l,l));
                    float inn=1.98/(1+.18*dist2(q-float2(-9.1,-21)));
                    float road=.78/(1+.21*dist2(float2(abs(q.x)-3,q.y+12)));
                    float3 sun=(float3(.48,.649,.887)+float3(1,.55,.206)*(candle+inn*.47+road+rgb.r*2.3))*rgb.g;
                    float ao=.53*exp(-dist2(q-_Hero.xz)*4)+.49*exp(-dist2(q-float2(-8.52,-21.1))*4);
                    ao=saturate(ao+smoothstep(70,76,-q.y)*.63*exp(-dist2(q-_Ghost.xz)*1.28));
                    sun+=_Sight*float3(.024,.43,.61)/(1+.52*dist2(q-_Lantern.xz));
                    if(q.y< -442 && q.y> -493 && _MoonFront.w>.5)
                    {
                        float2 window=float2(abs(q.x)-7.3,frac((q.y+459)*.1+.5)*10-5);
                        float2 lamps=float2(frac(q.x*.5)*2-1,frac((q.y+459)/9+.5)*9-4.5);
                        float wave=distance(q,_MoonFront.xy)-_MoonFront.z;
                        float past=1-smoothstep(-1.4,1.4,wave);
                        float2 altar=float2(abs(q.x)-(q.y< -474?7.65:4.7),frac((q.y+452)/4.82+.5)*4.82-2.41);
                        sun+=lerp(float3(.04,.16,.24),float3(1.83,.78,.21),past)/(1+1.64*dist2(altar));
                        sun+=past*float3(1.36,.64,.22)*(1.54/(1+.31*dist2(window))+.87/(1+.43*dist2(lamps)));
                    }
                    float3 col=base*sun*(1-ao);
                    col+=float3(.075,.107,.16)*damp*(1-ao)*(1.15-abs(view.y));
                    col+=gold*damp*.27*glint(p,_Lantern,view,.034*(grain-.5));
                    col*=.85+.22*noise(q*.29+grain*.14);
                    if(_MoonFront.w>.5 && q.y< -442 && q.y> -493)
                    {
                        float wet=1-smoothstep(.24,.62,noise(q*.68)+grain*.16);
                        float grit=noise(q*42);
                        col*=.82+grit*.41;
                        col+=wet*float3(.11,.18,.24)*sq(1-abs(view.y));
                        col+=gold*wet*glint(p,_Lantern,view,(grit-.5)*.22);
                        float d=abs(length(q-float2(0,-474))-5.82);
                        col+=float3(.34,.17,.066)*(1-smoothstep(.017,.048,d))*(.44+.56*grit);
                    }
                    if(q.y> -51 && q.y< -9)
                    {
                        float fleck=noise(q*36+grain*2.3);
                        float specks=noise(q*86);
                        float turf=noise(q*6.7+patches*.64);
                        float tuft=noise(q*float2(39,21)+turf*.96);
                        float silt=noise(q*float2(16,4.1)+fleck*.54);
                        float dampLane=1-smoothstep(.46,1.54,lane+.62*(turf-.57));
                        float worn=saturate(.71*path+.32*dampLane+.29*(turf-.57));
                        float basin=smoothstep(.51,.72,patches*.49+.52*silt-.38*grain+.17*tuft-.10)*dampLane;
                        float3 mossBed=lerp(float3(.059,.099,.074),float3(.208,.277,.147),saturate(.73*patches+.48*turf-.28));
                        float3 mud=lerp(float3(.139,.111,.10),float3(.404,.328,.258),saturate(.38*silt+.57*fleck+.32*grain));
                        float3 terrain=lerp(mossBed,mud,worn);
                        terrain*=.69+.32*tuft+.27*specks+.28*fleck;
                        float granite=smoothstep(.67,.83,specks*.44+turf*.18+tuft*.51)*worn;
                        terrain=lerp(terrain,float3(.39,.344,.29),granite*.77);
                        float canopy=.5+.5*noise(q*.52+float2(.18,.046)*t);
                        float3 cool=float3(.44,.646,.865)*(.78+.29*canopy);
                        float3 fire=float3(1,.543,.214)*(candle*.84+inn*.56+road+rgb.r*1.93);
                        float occlusion=shadowAt(p);
                        float3 lighting=(cool*(1-.81*occlusion)+fire*(1-.43*occlusion))*rgb.g;
                        lighting+=_Sight*float3(.04,.53,.67)/(1+.63*dist2(q-_Lantern.xz));
                        col=terrain*lighting*(1-ao)*(.82+.24*turf);
                        col=lerp(col,float3(.043,.092,.133)+lighting*.049,basin*.64);
                        float highlights=glint(p,float3(-3.43,2,-12),view,.12*fleck)+glint(p,float3(2.73,2,-12),view,.093*fleck);
                        highlights+=glint(p,_Lantern,view,(fleck-.46)*.29);
                        col+=(float3(.19,.28,.364)*sq(1-view.y)+gold*(highlights+.11*rgb.r))*basin*(1-.54*occlusion);
                        col*=1-.68*exp(-dist2(q-float2(-8.14,-24.33))*6);
                    }
                    return float4(night(col,p,dist),1);
                }
                if(kind==11 && p.z< -10 && p.y<.85)
                {
                    float leafHeight=smoothstep(.0,.43,p.y);
                    float3 sun=float3(.45,.63,.79)+gold*(1.12/(1+dist2(q-_Lantern.xz))+.78/(1+.09*dist2(q-float2(-9,-21))));
                    return float4(night(rgb*sun*(.48+.84*leafHeight),p,dist),1);
                }
                if(kind==30 || kind==31)
                {
                    float grain=noise(q*6+p.yy)*.33+noise(q*19)*.16;
                    if(kind==31)
                    {
                        // Clear the orbit camera when it passes through the crown of a pine.
                        clip(dist-3.15);
                        if(uv.y>0)
                        {
                            float4 pine=tex2D(_Needles,uv);
                            clip(pine.a-.39);
                            rgb*=.64+.59*pine.g;
                            rgb+=float3(.05,.08,.046)*pine.r*smoothstep(.56,.88,uv.y);
                        }
                        rgb*=(.85+.9*grain)*(.78+.53*saturate(n.y));
                    }
                    float shade=saturate(dot(n,float3(.3,.83,.47))*.46+.59);
                    float3 key=float3(.42,.58,.86)*shade+float3(.03,.036,.074);
                    key+=gold*(1.14/(.69+dist2(q-_Lantern.xz)+sq(p.y-_Lantern.y))
                            +1.8/(1+.23*dist2(q-float2(-9.1,-21))));
                    if(kind==30 && p.y<1.4)key*=1-.62*shadowAt(p);
                    if(kind==30 && p.z< -344 && p.z> -374 && p.y<.08)
                    {
                        float froth=noise(q*float2(2,8));
                        float pool=smoothstep(.33,.84,froth);
                        float2 lamp=float2(abs(p.x)-7.28,frac((p.z+345.37)/4.45+.5)*4.45-2.225);
                        key+=float3(.04,.67,.72)*1.91/(.91+dot(lamp,lamp));
                        key+=float3(.84,.33,.09)*smoothstep(3,8,abs(p.x))*(.4+froth);
                        float row=abs(frac((p.z+348.4)/10.21+.5)-.5);
                        key+=float3(.12,.49,.52)*exp(-7*row)*(.42+pool);
                        rgb+=float3(.11,.27,.33)*pow(saturate(1-abs(view.y)),2)*pool;
                    }
                    return float4(night(rgb*key*(.64+grain),p,dist),1);
                }
                float3 jade=float3(.04,.78,1);
                float2 post=float2(p.x<0?-6.92:6.92,clamp(round(p.z/4),-2,2)*4);
                float2 torch=float2(post.x,clamp(round(p.z/8),-1,1)*8);
                float3 bulb=float3(torch.x,1.38,torch.y);
                float flare=.96+.04*sin(6*t+q.y)+.024*cos(4.5*t);
                float lamplight=flare/(.43+dist2(q-_Lantern.xz)*1.8+sq(p.y-_Lantern.y));
                float ghost=1/(1+dist2(q-_Ghost.xz)*.85);
                float lights=2.4/(1.74+dist2(q-torch)) + 1.28/(1+sq(p.x+7)*.34+sq(p.z-4.6)*.087);
                if(kind==5)
                {
                    if(_Hero.z> -103 && _Hero.z<34)
                    {
                        float u=shoreU(-view.xz);
                        // Project the upper sky by angle. The 3:1 panorama needs three times
                        // the vertical UV travel for the full moon to remain circular.
                        float climb=(p.y+1.4)/max(1,length(p.xz-_WorldSpaceCameraPos.xz));
                        float v=clamp(.909+(climb-.14)*1.91+min(0,climb-.095)*2.38,.414,.998);
                        float hidden=1-smoothstep(.018,.066,abs(u-.679));
                        if(view.z>-.6 || view.x<-.31)u+=.097*hidden*smoothstep(.78,.885,v);
                        float3 painted=tex2D(_Bank,float2(u,v)).rgb;
                        float3 nightSky=painted*float3(.85,.91,.94)+float3(.014,.042,.059);
                        nightSky=lerp(nightSky,float3(.025,.078,.145),smoothstep(.168,.191,climb));
                        float dawn=.16*exp(-abs(p.y-1)*.37);
                        nightSky=lerp(nightSky,float3(.26,.44,.52),dawn);
                        return float4(lerp(nightSky,float3(.027,.081,.148),smoothstep(.181,.233,climb)),1);
                    }
                    float3 farBank=tex2D(_Bank,float2(1-abs(2*frac(uv.x*.5)-1),uv.y)).rgb;
                    if(_Skiff.y < -275)
                    {
                        float3 sky=farBank*float3(.23,.34,.50)+float3(.012,.053,.084);
                        float3 ray=normalize(-view);
                        float r=length(ray-normalize(float3(.277,.19,-1)));
                        float cloud=noise(ray.xy*float2(6,49)+float2(t*.013,0));
                        float maria=noise(ray.xy*88)*.28+noise(ray.xy*37)*.35;
                        sky+=float3(.48,.065,.036)*exp(-7*r);
                        sky=lerp(sky,float3(1,.57,.32)-maria*float3(.26,.45,.23),1-smoothstep(.085,.087,r));
                        sky=lerp(sky,float3(.083,.152,.224),smoothstep(.52,.94,cloud)*.6);
                        return float4(sky,1);
                    }
                    return float4(farBank*float3(.66,.76,.86)+float3(.015,.042,.07),1);
                }
                if(kind==6)
                {
                    // At the eastern rail, waves run across the angler's line of sight.
                    float2 flow=lerp(q,q.yx,_Fishing)*float2(1.9,14);
                    float wave=noise(flow+float2(.9*t,-1.65*t))-.5;
                    float small=noise(flow*3.3+float2(t,2*t))-.5;
                    float r=wave*.8+small*.4;
                    float2 reflected=normalize(-view.xz+.00001);
                    // Intersect a distant shoreline, even when looking back from midriver.
                    float along=dot(q,reflected);
                    float2 farPoint=q+reflected*(sqrt(max(1,7056-dot(q,q)+along*along))-along);
                    float u=atan2(farPoint.x,farPoint.y)*.63662+.32;
                    float v=clamp(.385-view.y*.49+r*.095,.02,.409);
                    float3 river=tex2D(_Bank,float2(1-abs(2*frac((u+r*.012)*.5)-1),v)).rgb;
                    if(_Hero.z> -103 && _Hero.z<34 && _Fishing<.5)
                    {
                        float2 bearing=normalize(-view.xz+.00001);
                        float reflectedU=shoreU(bearing);
                        float height=saturate(.414-view.y*.63+r*.119);
                        river=tex2D(_Bank,float2(reflectedU+r*.012,min(.413,height))).rgb;
                        float shine=exp2(-sq((reflectedU-.679+r*.054)*22));
                        river=river*float3(.74,.92,.91)+float3(.48,.6,.62)*shine*(.13+smoothstep(.14,.49,r));
                        river+=float3(.01,.062,.064)*smoothstep(-.33,.31,wave);
                    }
                    float crest=smoothstep(.3,.52,r);
                    rgb=river*float3(.74,.95,1.1)+float3(.004,.038,.067)+float3(.09,.22,.27)*crest;
                    rgb+=gold*(glint(p,bulb,view,r)*1.1+glint(p,float3(2,1.3,11.65),view,r)*1.9)
                            *(.26+crest*1.8+abs(small));
                    if(_Fishing>.5)
                    {
                        float across=(p.z-1.58)/(p.x-8.85+.001);
                        float glitter=smoothstep(.15,.43,r);
                        float moon=exp(-sq((across+.205+.088*r)*6));
                        float lamps=exp(-sq((abs(across)-.416+.12*r)*9));
                        rgb=rgb*float3(.38,.48,.51)+float3(.004,.078,.093);
                        rgb+=float3(.28,.58,.72)*moon*(.08+glitter);
                        rgb+=float3(1,.58,.18)*lamps*(.048+glitter);
                        float2 delta=q-float2(13.33,1.58);
                        rgb+=float3(.013,.104,.087)*_Sight*exp(-dot(delta,delta)*.53);
                    }
                    rgb*=.48+.52*saturate(max(abs(p.x)-7,abs(p.z)-10)*.79);
                    if(p.z< -275 && _Skiff.y< -275)
                    {
                        float drifting=noise(q*.34+float2(t*.12+t*.03,small*.4));
                        rgb=lerp(rgb*float3(.51,.73,.66),float3(.41,.58,.61),.36*smoothstep(.42,.89,drifting));
                        rgb+=float3(.015,.14,.15)*crest;
                        float path=abs(view.x+.267+small*.17+r*.35);
                        rgb+=float3(1,.29,.11)*saturate(view.z)*exp(-path*17)*(.09+1.32*crest);
                        if(_Skiff.w>.5)
                        {
                            float2 local=q-_Skiff.xy+float2(.12,5.27);
                            float angle=atan2(local.x,local.y);
                            float radius=length(local);
                            float petal=abs(radius-2.38-1.56*cos(angle*10+t*.24));
                            rgb+=float3(.06,.72,.69)*(1-smoothstep(4.26,4.64,radius))*
                                (.18+.33*smoothstep(.43,.85,drifting)+.58*exp(-petal*20));
                        }
                        float2 d=q-_Skiff.xy;
                        float trail=-d.y*sign(_Skiff.z);
                        float foam=saturate(1-1.6*abs(abs(d.x)-1.14-max(0,trail)*.18+r*.43));
                        rgb+=float3(.29,.68,.76)*foam*abs(_Skiff.z)*smoothstep(-3,1,trail)*(1-smoothstep(3,10,trail))*(.33+crest);
                        rgb+=gold*glint(p,float3(_Skiff.x+1,1.46,_Skiff.y),view,r)*(.52+crest*1.53);
                    }
                    if(p.z>9)
                    {
                        float2 d=q-_Skiff.xy;
                        float trail=-d.y*sign(_Skiff.z);
                        float edge=abs(abs(d.x)-1.04-max(0,trail)*.21+r*.39);
                        float spray=saturate(1-1.75*edge)*smoothstep(-3,1,trail)*(1-smoothstep(3,11,trail));
                        rgb+=float3(.39,.83,.97)*spray*abs(_Skiff.z)*(.31+crest+abs(small));
                        rgb+=gold*glint(p,float3(_Skiff.x+1,1.4,_Skiff.y),view,r)*(.37+crest*1.55);
                        rgb+=jade*_Beacon*glint(p,float3(3.76,3.3,43.85),view,r)*2.5;
                        if(p.y>0)
                        {
                            float2 st=i.screen.xy/i.screen.w+float2(.012*r,.046*r);
                            float3 mirror=tex2D(_Reflection,st).rgb;
                            rgb=lerp(rgb,mirror,.43)+float3(.02,.051,.052);
                            float radial=length(q-_Hero.xz);
                            rgb+=jade*.13*smoothstep(.78,1,sin(radial*21-t*5+wave))*(1-smoothstep(.25,1.42,radial));
                        }
                    }
                    return float4(night(rgb,p,dist),1);
                }
                if(kind==1)
                {
                    // Plank fibres break up the mirror lobes; dark crevices remain dry.
                    float3 board=tex2D(_Atlas,float2(.005,.503)+uv*.49).rgb;
                    float grain=board.g;
                    float streak=noise(q*float2(3.7,47));
                    float rough=noise(q*float2(1.6,3.8)+grain*.9);
                    float wet=smoothstep(.14,.81,rough*.74+grain*.44+streak*.21);
                    float ripple=(streak-.5)*.23+(grain-.32)*.37;
                    float spec=glint(p,bulb,view,ripple)*1.95+glint(p,_Lantern,view,ripple)*1.71;
                    spec+=glint(p,float3(-7.15,2,4.6),view,ripple)*2.05+glint(p,float3(2,1.5,11.8),view,ripple);
                    float spectral=glint(p,_Ghost+float3(0,2,0),view,ripple)*1.24;
                    float silver=glint(p,float3(4,6,14),view,ripple);
                    float3 sheen=(spec*gold+spectral*jade+silver*float3(.47,.7,1));
                    float pattern=smoothstep(.15,.76,rough+.23*(grain-.4));
                    float halo=exp2(-sq((view.x-.112+.19*ripple)*4.2)-sq((view.z+.86)*2));
                    float windows=glint(p,float3(-6.97,1.9,1.29),view,ripple)+glint(p,float3(-6.97,1.9,4.95),view,ripple);
                    float thin=noise(q*float2(8,105));
                    sheen+=float3(.41,.63,.86)*halo*(.19+.73*thin)*pattern+float3(1,.4,.098)*windows*.91;
                    float3 albedo=lerp(board,grain.xxx,.52)*rgb.r*1.65;
                    float fibres=noise(q*float2(1.1,135)+rough*1.27);
                    float wornEdge=smoothstep(.428,.496,abs(frac((q.y+10)*2.75)-.5));
                    albedo*=float3(.96,1.04,1.07)*(.8+.28*fibres+.13*wornEdge);
                    float3 light=float3(.43,.55,.83)+gold*(lights*.96+lamplight*.83)+jade*ghost*.94;
                    float2 mirrorUV=i.screen.xy/i.screen.w;
                    mirrorUV+=float2(ripple*.054,(rough-.5)*.055+ripple*.13);
                    float3 reflected=tex2D(_Reflection,mirrorUV).rgb;
                    reflected=lerp(reflected,reflected*float3(.52,.61,.66),smoothstep(.67,.94,min(reflected.r,reflected.b)));
                    float fresnel=pow(1-saturate(view.y),2);
                    float mottled=saturate(wet*1.26+.21*pattern-.19);
                    rgb=albedo*light+sheen*mottled*mottled*(.14+grain*1.21)+float3(.016,.04,.055)*wet;
                    rgb=lerp(rgb,reflected*(.72+grain),saturate(mottled*(.09+.53*fresnel)));
                    rgb+=reflected*reflected*mottled*mottled*.38;
                    rgb+=float3(.117,.075,.033)*wornEdge*grain*(fibres+rough)*.74;
                    float seam=abs(frac((q.y+10)*2.75)-.5);
                    float moss=smoothstep(.34,.5,seam)*smoothstep(.71,1.12,pattern+.24*thin)*smoothstep(3.5,6.95,abs(q.x));
                    rgb=lerp(rgb,float3(.112,.167,.074)*(.63+thin),moss*.75);
                    rgb*=.83+.22*grain+.105*thin-.26*smoothstep(.42,.5,seam);
                    float2 heroDelta=q-_Hero.xz;
                    float shade=.59*exp(-dist2(heroDelta)*6)+.21*exp(-dist2(heroDelta-float2(.16,-.26))*2);
                    shade+=.24*exp(-dist2((heroDelta-float2(-.08,-.74))*float2(2.3,1.24)));
                    float ao=exp(-dist2(q-post)*2.8);
                    float crate=min(length(max(abs(q-float2(5,-4))-.61,0)),length(max(abs(q-float2(4.7,6))-.61,0)));
                    crate=min(crate,length(max(abs(q-float2(-5.1,2))-.46,0)));
                    float2 shadow=heroDelta-float2(.26,-.31);
                    shade+=.29*exp(-sq(shadow.x+shadow.y*.69)*7-sq(shadow.y)*2.1);
                    rgb*=saturate(1-shade*.78)*(.98-.53*ao)*(.99-.65*exp(-crate*4))*(1-shadowAt(p)*(.69-.29*saturate(max(rgb.r,rgb.b))));
                    return float4(night(rgb,p,dist),1);
                }
                if(kind==3)
                {
                    float3 screen=tex2D(_Atlas,.007+uv*.486).rgb*float3(1.22,.94,.76)*flare;
                    if(p.z> -51 && p.z<10 && _Hero.z> -76)
                    {
                        float candle=.91+.17*sin(p.z*2.3+p.x*3.5)+.037*sin(t*2+p.z);
                        float shade=1-.64*smoothstep(1.45,2.31,p.y);
                        float eclipseEdge=smoothstep(.0,.112,min(uv.x,1-uv.x));
                        screen*=candle*shade*float3(1.04,.83,.58)*(.67+.33*eclipseEdge);
                        screen+=float3(.12,.04,.012)*noise(p.xz*39+p.y*29);
                    }
                    return float4(night(screen,p,dist),1);
                }
                if(kind==54)
                {
                    float3 local=mul(unity_WorldToObject,float4(p,1)).xyz;
                    float2 plank=local.xz;
                    float wood=noise(plank*float2(6,123)+noise(plank*5));
                    float under=length(plank-float2(.99*clamp(round(plank.x/.99),-1,1),0));
                    float contact=.15+.85*smoothstep(.185,.344,under);
                    float3 finish=rgb*float3(.85,.72,.74)*(.67+.40*wood+.11*n.y);
                    return float4(night(finish*contact,p,dist),1);
                }
                if(kind>=51 && kind<=53) return float4(night(tuhoWare(uv,p,view,rgb,kind),p,dist),1);
                if(kind==49)
                {
                    // Backlit mulberry paper. Fade fine painted detail below pixel size.
                    float2 st=saturate(uv);
                    float2 scale=fwidth(uv);
                    float detail=1-smoothstep(.055,.19,scale.x+scale.y);
                    float border=min(st.x,1-st.x);
                    float flame=1+.035*sin(t*3.4+p.z*1.47)+.016*sin(t*6.23+p.x*2.1);
                    float heat=saturate(1-3.3*sq(st.y-.484)-.82*sq(st.x-.5));
                    float grain=noise(st*float2(25,69))+.43*noise(st*float2(7,29));
                    float3 paper=lerp(float3(1.05,.411,.068),float3(1.47,.926,.478),heat);
                    paper*=flame*(.91+.115*grain)*(.74+.26*smoothstep(.0,.16,border));
                    // One plum blossom and a fine twig on alternating panes.
                    float2 d=(st-float2(.50,.59))*float2(1,3.21);
                    float r=length(d);
                    float2 axis=d/max(.001,r);
                    float a=axis.y;
                    float five=a*(5+a*a*(16*a*a-20));
                    float aa=.016+min(.14,scale.x);
                    float petal=1-smoothstep(.264-aa,.264+aa,r-.054*five);
                    float heart=1-smoothstep(.055,.104+aa,r);
                    float twig=abs(st.x-(.50+d.y*.33+.038*sin(d.y*6)));
                    float ink=(1-smoothstep(.014,.029+aa*.48,twig))*step(.112,st.y)*step(st.y,.563);
                    float bud=1-smoothstep(.046,.078+aa*.33,length(d-float2(-.077,-.406)));
                    float pattern=max(.76*ink,max(bud,petal-.76*heart));
                    paper*=1-detail*step(.8,rgb.g)*pattern*float3(.32,.76,.83);
                    float band=min(st.y,1-st.y);
                    float fret=abs(frac(st.x*3)-.5)+abs(band-.054)*8;
                    paper*=1-.56*detail*(1-smoothstep(.27,.37,fret));
                    return float4(night(paper,p,dist),1);
                }
                if(kind==50)
                {
                    float rimLight=pow(1-saturate(dot(view,n)),3);
                    float sheen=pow(saturate(dot(n,normalize(view+float3(-.36,.83,.45)))),14);
                    float3 lit=rgb*(float3(.84,.65,.50)+float3(.24,.38,.61)*saturate(n.y));
                    lit+=gold*(sheen*.37+rimLight*.122);
                    return float4(night(lit,p,dist),1);
                }
                if(kind==7)
                {
                    float3 paper=rgb*float3(1.75,1.45,1.04);
                    if(i.tint.a>.70 && i.tint.a<.80)
                        paper=lerp(paper*.74,float3(.37,1.76,1.93),_Sight);
                    else if(p.z> -51 && p.z<17 && _Hero.z> -68)
                    {
                        float silk=noise(p.xz*28+p.y*57);
                        paper=lerp(float3(1.32,.58,.124),float3(1.47,.91,.41),smoothstep(.81,.9,rgb.g));
                        paper*=(.9+.16*silk+.036*sin(t*4+p.z));
                    }
                    return float4(paper,1);
                }
                if(kind==10) return float4(rgb*1.19,1);
                if(kind==17) return float4(rgb*float3(1.3,1.92,2.15),1);

                float3 faceP=p-_Face;
                if((kind==13 || kind==14) && length(faceP)<.21)
                    n=normalize(lerp(n,normalize(faceP*float3(1,.73,1)),.84));
                float rim=pow(1-saturate(abs(dot(n,view))),3);
                float moon=saturate(dot(n,float3(.49,.74,.46)));
                float3 dir=normalize(_Lantern-p);
                float warm=(.13+saturate(dot(n,dir)))*lamplight;
                float3 baseLight=float3(.44,.51,.63)+moon*float3(.43,.54,.71);
                float3 light=baseLight+(.27+max(0,dot(n,normalize(bulb-p))))*lights*gold+gold*warm*.72;
                if(kind==20)
                {
                    float2 faceUV=clamp(uv,.015,.977);
                    float dx=abs(uv.x-.5);
                    // Limit the portrait to the front plane. Continue the
                    // cheek colour around the jaw and behind the ear.
                    float outline=.128+.239*smoothstep(-.065,.33,uv.y);
                    outline-=_Webtoon*.035*(1-smoothstep(.12,.36,uv.y));
                    float mask=saturate(4*(i.uv.z-20))*(1-smoothstep(outline-.10,outline,dx));
                    float focus=_Expression.x, smile=_Expression.y, hurt=_Expression.z;
                    float closed=saturate(_Blink+.103*focus+.052*smile);
                    float aperture=saturate((dx-.089)/.17);
                    float curve=4*aperture*(1-aperture);
                    float canthus=.571+.03*aperture;
                    float lower=canthus-(.021+.009*_Webtoon)*curve;
                    float upper=canthus+(.044+.012*_Webtoon)*curve;
                    float inEye=smoothstep(.07,.097,dx)*(1-smoothstep(.254+.032*_Webtoon,.286+.048*_Webtoon,dx));
                    float eyeMask=inEye*smoothstep(lower-.005,lower+.006,uv.y)*(1-smoothstep(upper,upper+.008,uv.y));
                    float iris=(1-smoothstep(.035+.009*_Webtoon,.075,abs(dx-.166)))
                        *smoothstep(.544,.579,uv.y)*(1-smoothstep(.619,.644,uv.y));
                    faceUV.x-=_Expression.w*iris*(1-closed);
                    faceUV.y-=.0028*sin(t*1.94)*iris*(1-closed)*(1-focus);
                    float3 skin=tex2D(_Portrait,faceUV).rgb;
                    float lidLine=lerp(upper+.006,lower+.006*curve,closed);
                    float y=uv.y-lidLine;
                    float lid=inEye*(1-smoothstep(.638+.014*_Webtoon,.663+.011*_Webtoon,uv.y))*smoothstep(.05,.38,closed);
                    float3 lidSkin=tex2D(_Portrait,float2(uv.x,.482+.21*y)).rgb;
                    lidSkin*=float3(.958,.899,.904)*(.92+.08*smoothstep(0,.038,y));
                    skin=lerp(skin,lidSkin,lid*smoothstep(-.011,.001,y));
                    float lashes=(1-smoothstep(.001,.008,abs(y)))*lid;
                    skin*=1-.105*lid*exp(-sq((y-.025)*99));
                    skin=lerp(skin,float3(.177,.083,.074)*(1-.53*_Webtoon),lashes*(.66+.31*curve));
                    float wet=exp(-sq((abs(faceUV.x-.5)-.168)*120)-sq((uv.y-.612)*158));
                    skin+=eyeMask*(1-closed)*(.03*iris+wet*.18);
                    float cheek=exp(-sq((dx-.216)*8)-sq((uv.y-.43)*14));
                    skin+=float3(.031,-.011,-.003)*cheek*(.42+smile+hurt);
                    float mouth=exp(-sq((uv.y-.22)*46)-sq(dx*9));
                    skin=lerp(skin,skin*float3(.91,.95,.99)+.024,mouth);
                    // Stay in a clean patch of cheek at all heights so the
                    // projected eyebrows never repeat across the temples.
                    float3 side=tex2D(_Portrait,float2(.235,.45)).rgb;
                    side*=.835+.155*smoothstep(.005,.40,uv.y);
                    side+=float3(.018,.001,.004)*exp(-sq((uv.y-.38)*5));
                    skin=lerp(side,skin,mask);
                    float3 halfV=normalize(view+normalize(float3(-.54,.74,.48)));
                    float highlight=pow(saturate(dot(n,halfV)),38);
                    float key=saturate(.52+.46*dot(n,normalize(float3(-.48,.74,.58))));
                    float occlusion=1-.19*smoothstep(.85,1,uv.y)-.18*(1-smoothstep(.0,.14,uv.y));
                    occlusion*=1-.119*(1-mask)*smoothstep(.31,.415,dx);
                    float3 faceLight=float3(.565,.569,.625)+float3(.259,.234,.215)*key+min(light,1.15)*.168;
                    float3 sheen=highlight*float3(.036,.029,.021)+rim*float3(.044,.053,.073);
                    if(_Webtoon>.5)
                    {
                        // Split the moonlit and warm planes softly, preserving the painted linework.
                        float band=smoothstep(.41,.49,key);
                        faceLight=lerp(faceLight,float3(.67,.612,.68)+band*float3(.208,.236,.21)
                            +min(light,1.15)*.15,.68);
                        float edge=1-smoothstep(.025,.17,abs(dot(n,view)));
                        skin*=1-.39*edge;
                        // Keep pale skin below the lantern bloom threshold, including during a cast.
                        float3 paint=skin*faceLight*occlusion*.875+sheen*.42;
                        float peak=max(paint.r,max(paint.g,paint.b));
                        float excess=max(0,peak-.725);
                        return float4(paint*(1-excess*excess/((excess+.105)*max(.001,peak))),1);
                    }
                    return float4(skin*faceLight*occlusion+sheen,1);
                }
                if(kind==25 || kind==28)
                {
                    float3 albedo=tex2D(_Portrait,float2(.235,.45)).rgb;
                    float shade=.72+.22*saturate(dot(n,float3(-.38,.55,.6)));
                    float underChin=.95-.33*smoothstep(.16,.54,uv.y)-.095*(1-smoothstep(.16,.31,uv.y));
                    if(kind==28)
                    {
                        underChin=.69+.24*smoothstep(.16,.81,uv.y);
                        albedo*=float3(1.01,.925,.926);
                    }
                    return float4(albedo*(shade+min(light,1)*.12)*underChin*(1-.096*_Webtoon),1);
                }
                if(kind==26)
                {
                    float gloss=pow(saturate(dot(n,normalize(view+float3(.1,.93,.3)))),26);
                    return float4(float3(.986,.712,.637)*(.51+.46*min(light,1.07))+.19*gloss,1);
                }
                if(kind==27)
                {
                    float streak=.41+.51*moon+.15*sin(saturate(uv.y)*15);
                    float edgeLight=.035+.024*abs(uv.x*2-1);
                    return float4(rgb*streak+.034*rim+edgeLight*float3(.93,.73,.68),1);
                }
                if(kind>=21 && kind<=24)
                {
                    float2 quadrant=float2((kind==22||kind==24)?.5:0,kind<=22?.5:0);
                    rgb=tex2D(_Silks,quadrant+.007+.486*uv).rgb;
                    float shine=pow(saturate(dot(n,normalize(view+float3(.48,.82,-.38)))),16);
                    if(kind==22)
                    {
                        // Derive the lengthwise tangent of each UV strand in world space.
                        float3 tangent=ddx(p)*ddy(uv.x)-ddy(p)*ddx(uv.x);
                        tangent*=rsqrt(max(dot(tangent,tangent),1e-18));
                        float strand=uv.x*68+sin(uv.y*9+uv.x*21)*.44;
                        float fine=lerp(.5,noise(float2(strand,uv.y*4)),1-smoothstep(.65,2.5,fwidth(strand)));
                        float3 halfMoon=normalize(view+float3(.49,.74,.46));
                        tangent=normalize(tangent-n*dot(tangent,n)+float3(.00001,0,0));
                        float tDot=dot(tangent,halfMoon);
                        float cold=exp2(-52*sq(tDot+.093+.098*(fine-.5)));
                        float silk=exp2(-13*sq(tDot-.18));
                        float amber=exp2(-35*sq(dot(tangent,normalize(view+dir))+.15));
                        float band=(.39+.81*fine)*(.24+.76*saturate(dot(n,halfMoon)));
                        // Bound the footprint on flyaway strands so distant mips
                        // cannot mix ivory embroidery into the dark hair quadrant.
                        float lod=clamp(log2(max(fwidth(uv.x),fwidth(uv.y))*512+.01),0,3.4);
                        rgb=tex2Dlod(_Silks,float4(.521+.458*saturate(uv),0,lod)).rgb;
                        float3 pigment=rgb*float3(1.17,1.22,1.39)+float3(.021,.015,.036);
                        rgb=pigment*(.77+.45*fine)*light;
                        rgb+=band*(float3(.149,.159,.22)*cold+float3(.054,.042,.078)*silk);
                        rgb+=gold*warm*.097*amber+rim*float3(.052,.056,.085);
                        return float4(min(rgb,float3(.285,.289,.35)),1);
                    }
                    if(kind==21) light=.393*min(light,1.23)+float3(.399,.413,.504);
                    if(kind==23) light+=float3(.093,.179,.234);
                    if(kind==24) light+=float3(.41,.15,.14);
                    return float4(rgb*light+(.096*shine+.148*rim)*float3(1,.84,.67),1);
                }
                if(kind==34)
                {
                    // Tile lap, clay grain and the dark joints either side of the half-round cap.
                    float u=uv.x, v=uv.y;
                    float grain=noise(p.xz*35+p.y*17);
                    float edge=abs(frac(v+.5)-.5);
                    float mist=saturate(1-fwidth(v)*1.46);
                    float course=1-mist*(.46*(1-smoothstep(.021,.084,edge))-.21*exp(-sq((frac(v)-.087)*29)));
                    float crown=1-sq(2*frac(u)-1);
                    float profile=u<=1?.48+.51*crown:.54+.48*crown+.16*exp(-sq((u-1.57)*6));
                    if(v<0)profile=.51+.33*smoothstep(-1,-.87,v)+.23*exp(-sq((v+.78)*17));
                    rgb*=course*profile*(.68+.31*grain+.17*noise(p.xz*6+p.y));
                    rgb+=float3(.039,.047,.054)*crown*moon;
                    return float4(night(rgb*(light*float3(.86,.83,.74)+.091),p,dist),1);
                }
                if(kind==35)
                {
                    float d=length(uv);
                    clip(1-d);
                    float2 v=uv/max(d,.001);
                    float flower=8*sq(2*sq(v.x)-1)*sq(v.x)*sq(v.y);
                    float relief=exp(-sq((d-.83)*24))+.68*exp(-sq((d-.23)*35))
                        +.81*exp(-sq((d-.4-.24*flower)*13))+.61*exp(-d*12);
                    rgb*=.35+.53*relief+.17*uv.y+.15*noise(p.xy*98);
                    return float4(night(rgb*(light+.22),p,dist),1);
                }
                if(kind==36)
                {
                    float h=abs(uv.y-.5)*2;
                    float wave=abs(h-.37-.24*cos(6.283*uv.x));
                    float pat=1-smoothstep(.062,.091,wave);
                    rgb=lerp(rgb,float3(.67,.258,.16),smoothstep(.54,.61,h));
                    rgb=lerp(rgb,float3(.95,.73,.39),max(.75*pat,1-smoothstep(.032,.067,abs(h-.79))));
                    rgb*=.51+.33*noise(p.xz*14+p.y*54)+.072*sin(uv.y*77);
                    return float4(night(rgb*(light+.14),p,dist),1);
                }
                float2 planar=abs(n.y)>.72?q:float2(abs(n.x)>abs(n.z)?p.z:p.x,p.y);
                if(kind==4)
                {
                    rgb=tex2D(_Atlas,float2(.506,.006)+uv*.488).rgb*.64;
                    light+=gold*.25;
                    if(p.z> -51 && p.z<12 && _Hero.z> -72)
                    {
                        float straw=noise(float2((uv.x+.013*uv.y)*247,uv.y*5.8));
                        float fold=noise(float2(uv.x*54,uv.y*8));
                        rgb*=float3(1.03,.94,.83)*(.47+.81*straw+.36*fold);
                        light=light*float3(.68,.78,.94)+gold*.3*exp(-sq((p.y-2.29)*3));
                    }
                }
                if(kind==12 || kind==0)
                {
                    float2 wood=planar;
                    if(kind==12 && abs(n.y)<.67) wood=wood.yx;
                    float3 bark=tex2D(_Atlas,float2(.01,.51)+frac(wood*float2(.31,.69))*.48).rgb;
                    rgb*=.42+bark.g*1.1;
                }
                if(kind==11)
                {
                    float2 leaf=uv*2-1;
                    if(dot(abs(uv),float2(1,1))>0 && dot(leaf,leaf)>.99) discard;
                    light+=float3(.11,.24,.24)*(rim+moon);
                    rgb*=.6+.63*noise(planar*26);
                }
                if(kind==2)
                {
                    rgb=tex2D(_Atlas,float2(.506,.502)+uv*.49).rgb;
                    rgb=rgb*float3(1.19,1.27,1.26)+float3(.017,.022,.043);
                    light+=float3(.14,.19,.26)+warm*gold*.22;
                }
                if(kind==33)
                {
                    float silk=tex2D(_Atlas,float2(.52,.776)+frac(planar*1.65)*float2(.44,.19)).r;
                    float3 glow=float3(1,.73,.43)*(.09+.12*rim);
                    float3 lit=rgb*(.78+.46*silk)*(float3(.74,.76,.81)+moon*.22+glow+min(.22,warm*.19));
                    return float4(min(lit,.94),1);
                }
                if(kind==8 || kind==15)
                {
                    float brocade=tex2D(_Atlas,float2(.52,.776)+frac(planar*1.2)*float2(.44,.19)).r;
                    rgb*=.86+brocade*.74;
                }
                if(kind==9)
                {
                    rgb*=.33+.79*moon;
                    rgb+=jade*(.42*rim+.56*exp(-p.y*1.28));
                    rgb+=float3(.06,.15,.23)*noise(planar*float2(28,4)+t*.73);
                    return float4(rgb,1);
                }
                if(kind==18 && _Hero.z> -51 && p.z<10 && p.z> -51)
                {
                    float rings=.92+.048*cos(p.y*188)+.09*noise(planar*float2(17,114));
                    float gloss=pow(saturate(dot(reflect(-view,n),normalize(float3(-.37,.66,.58)))),9);
                    rgb*=rings*float3(.72,.69,.78);
                    rgb+=float3(.21,.185,.138)*gloss+gold*.18*abs(n.y);
                }
                if(kind==14 || kind==18 || kind==16)
                {
                    float gloss=pow(saturate(dot(reflect(-view,n),normalize(float3(.16,.76,.51)))),16);
                    rgb+=float3(.42,.52,.64)*gloss*.75+gold*warm*.12;
                }
                if(kind==13)
                {
                    float3 key=min(light,1.15)*.316+float3(.524,.471,.502);
                    return float4(rgb*key+.037*rim,1);
                }
                if(kind==8) return float4(min(rgb*(min(light,1.05)*.66+float3(.108,.105,.102)),.818),1);
                if((kind==12 || kind==0 || kind==18) && i.tint.a>.96 && p.y<3)
                {
                    light*=1-.47*shadowAt(p);
                    if(_BankLighting>.5 && p.z> -50)
                    {
                        float inn=1/(1+.51*sq(p.x+10.17)+.14*sq(p.z+21));
                        float dock=1/(1+sq(abs(p.x)-7.42)+.25*sq(p.z-round(p.z/4)*4));
                        float spill=(inn+dock)*exp(-sq((p.y-1.55)*.97));
                        light+=gold*spill*(.47+.38*abs(n.z));
                        light*=.66+.34*smoothstep(0,.3,p.y);
                    }
                }
                rgb=rgb*light+rim*(float3(.1,.17,.27)*moon+warm*gold*.21);
                return float4(night(rgb,p,dist),1);
            }
            ENDCG
        }
    }
}


