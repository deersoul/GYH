Shader "GYH/River"
{
    Properties
    {
        _Atlas ("Materials",2D)="white"{}
        _Bank ("Opposite shore",2D)="white"{}
        _Portrait ("Face",2D)="white"{}
        _Silks ("Hanbok",2D)="white"{}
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
            float _Clock, _Tuck, _Sight, _Beacon;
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
            float3 night(float3 rgb,float3 pos,float dist)
            {
                if(pos.z< -130)
                {
                    if(_Skiff.y < -275)
                    {
                        float band=noise(pos.xz*.16+float2(.15,-.063)*_Clock);
                        float fog=smoothstep(4,24,dist)*(.46+.45*exp(-abs(pos.y-.26)*.72));
                        float3 haze=lerp(float3(.064,.132,.186),float3(.31,.471,.52),band*.82);
                        return lerp(rgb*float3(.75,.91,.93),haze,fog);
                    }
                    float mist=smoothstep(5,32,dist)*(.78+.18*exp(-abs(pos.y)*.57));
                    return lerp(rgb*float3(.79,.86,.96),float3(.112,.19,.244),mist);
                }
                float fog=saturate((dist-9)*.026)*(.63+.37*exp(-abs(pos.y)*.64));
                return lerp(rgb,float3(.063,.153,.232),fog*.79);
            }
            float4 frag(Data i):SV_Target
            {
                float3 p=i.world;
                float3 view=normalize(_WorldSpaceCameraPos.xyz-p);
                float dist=distance(_WorldSpaceCameraPos.xyz,p);
                float3 n=normalize(cross(ddy(p),ddx(p)));
                if(i.tint.a>.55 && i.tint.a<.9 && dot(i.smoothN,i.smoothN)>.05) n=normalize(i.smoothN);
                if(dot(n,view)<0) n=-n;
                float3 rgb=i.tint.rgb;
                float2 uv=i.uv.xy;
                int kind=(int)round(i.uv.z);
                // Fade nearby leaves and suspended offerings without cutting through roof geometry.
                if(p.z< -339 && _Hero.z< -339 && _MirrorPass<.5 && p.y>.095 &&
                   abs(unity_ObjectToWorld._m23)<.01 && i.tint.a>.95)
                {
                    float gap=distance(_WorldSpaceCameraPos.xyz,_Hero+float3(0,1,0))-dist;
                    // Include the village willow trunk and hanging stems when they block combat.
                    bool willow = (kind==11 || kind==12 || kind==15) && abs(p.x+3.29)<4.1 && abs(p.z+359.8)<4.3;
                    if(willow && _ShadeFocus.w>.5)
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
                    if(kind==7 || kind==3) return float4(1,.66,.25,1);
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
                    if(q.y< -442 && _Sight>.5)
                    {
                        float2 window=float2(abs(q.x)-7.3,frac((q.y+459)*.1+.5)*10-5);
                        float2 lamps=float2(frac(q.x*.5)*2-1,frac((q.y+459)/9+.5)*9-4.5);
                        sun+=float3(1.36,.64,.22)*(1.54/(1+.31*dist2(window))+.87/(1+.43*dist2(lamps)));
                    }
                    float3 col=base*sun*(1-ao);
                    col+=float3(.075,.107,.16)*damp*(1-ao)*(1.15-abs(view.y));
                    col+=gold*damp*.27*glint(p,_Lantern,view,.034*(grain-.5));
                    col*=.85+.22*noise(q*.29+grain*.14);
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
                        rgb*=(.85+.9*grain)*(.78+.53*saturate(n.y));
                    }
                    float shade=saturate(dot(n,float3(.3,.83,.47))*.46+.59);
                    float3 key=float3(.42,.58,.86)*shade+float3(.03,.036,.074);
                    key+=gold*(1.14/(.69+dist2(q-_Lantern.xz)+sq(p.y-_Lantern.y))
                            +1.8/(1+.23*dist2(q-float2(-9.1,-21))));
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
                    float3 farBank=tex2D(_Bank,float2(1-abs(2*frac(uv.x*.5)-1),uv.y)).rgb;
                    if(_Skiff.y < -275)return float4(farBank*float3(.28,.37,.52)+float3(.015,.065,.084),1);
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
                    float3 albedo=lerp(board,grain.xxx,.54)*rgb.r*1.65;
                    float3 light=float3(.43,.55,.83)+gold*(lights*.96+lamplight*.83)+jade*ghost*.94;
                    float2 mirrorUV=i.screen.xy/i.screen.w;
                    mirrorUV+=float2(ripple*.054,(rough-.5)*.055+ripple*.13);
                    float3 reflected=tex2D(_Reflection,mirrorUV).rgb;
                    float fresnel=pow(1-saturate(view.y),2);
                    float mottled=saturate(wet*1.48-.24);
                    rgb=albedo*light+sheen*mottled*mottled*(.14+grain*1.21)+float3(.016,.04,.055)*wet;
                    rgb=lerp(rgb,reflected*(.72+grain),saturate(mottled*(.09+.53*fresnel)));
                    rgb+=reflected*reflected*mottled*mottled*.37;
                    float2 heroDelta=q-_Hero.xz;
                    float shade=.32*exp(-dist2(heroDelta)*5)+.17*exp(-dist2(heroDelta-float2(.16,-.26))*2);
                    float ao=exp(-dist2(q-post)*2.8);
                    float crate=min(length(max(abs(q-float2(5,-4))-.61,0)),length(max(abs(q-float2(4.7,6))-.61,0)));
                    crate=min(crate,length(max(abs(q-float2(-5.1,2))-.46,0)));
                    float2 shadow=heroDelta-float2(.26,-.31);
                    shade+=.29*exp(-sq(shadow.x+shadow.y*.69)*7-sq(shadow.y)*2.1);
                    rgb*=saturate(1-shade)*(.98-.53*ao)*(.99-.65*exp(-crate*4));
                    return float4(night(rgb,p,dist),1);
                }
                if(kind==3) return float4(night(tex2D(_Atlas,.007+uv*.486).rgb*float3(1.22,.94,.76)*flare,p,dist),1);
                if(kind==7)
                {
                    float3 paper=rgb*float3(1.75,1.45,1.04);
                    if(i.tint.a>.70 && i.tint.a<.80)
                        paper=lerp(paper*.74,float3(.37,1.76,1.93),_Sight);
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
                rgb=rgb*light+rim*(float3(.1,.17,.27)*moon+warm*gold*.21);
                return float4(night(rgb,p,dist),1);
            }
            ENDCG
        }
    }
}


