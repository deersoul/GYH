Shader "GYH/GuideSkin"
{
    Properties { _Portrait ("Guide colour",2D)="white"{} }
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
            sampler2D _Portrait;
            float3 _Lantern, _HeadOrigin, _Front, _Up;
            float3 _Collar, _CollarUp, _CollarFront;
            float _Seorin, _Seat, _YoungSoha, _Father, _Resident, _MirrorPass, _Illustrated, _Hostess, _Speech, _Spirit, _SpiritBrightness, _Child, _Elder;
            float2 _Gaze;
            // Three batches of 32 tapered fibres with 28 contact planes each.
            float4 _Locks0[896], _Locks1[896], _Locks2[896];
            struct App { float4 vertex:POSITION; float3 normal:NORMAL; float3 uv:TEXCOORD0; };
            struct Data { float4 pos:SV_POSITION; float3 world:TEXCOORD0; float3 normal:TEXCOORD1; float3 uv:TEXCOORD2; };
            float2 rotate2(float2 p,float a)
            {
                return p*cos(a)+float2(-p.y,p.x)*sin(a);
            }
            float sq(float x){ return x*x; }
            Data vert(App i)
            {
                Data o;
                float3 p=i.vertex.xyz;
                float3 n=i.normal;
                if((i.uv.z>.5 && i.uv.z<2.5) || i.uv.z==9)
                {
                    float3 pivot=float3(sign(p.x)*.026,.0004,.0555);
                    p-=pivot;
                    p.zx=rotate2(p.zx,_Gaze.x);
                    p.zy=rotate2(p.zy,_Gaze.y);
                    n.zx=rotate2(n.zx,_Gaze.x);
                    n.zy=rotate2(n.zy,_Gaze.y);
                    p+=pivot;
                }
                // Deokgu's ear is an independent polar patch. Fold the rim back
                // towards the temple without moving the jaw or the hair mesh.
                if((_Resident==1 || _Resident==4) && i.uv.z==5)
                {
                    float r=i.uv.y, a=i.uv.x*6.283185;
                    float d=r*sin(a), h=r*cos(a);
                    float rim=7.1*exp(-sq((r-.81)/.124))*smoothstep(-.93,-.39,h);
                    float ridge=5.8*exp(-sq((d+.37-.48*h*h)/.17)-sq((h-.04)/.63));
                    float fork=3.7*exp(-sq((h-.4+.39*d)/.129)-sq((d+.08)/.32));
                    float tragus=5.4*exp(-sq((d-.44)/.154)-sq((h+.095)/.185));
                    float lobe=7.1*exp(-sq((h+.72)/.27)-sq((d-.02)/.49));
                    float concha=4.1*exp(-sq((d-.045)/.29)-sq((h+.08)/.32));
                    float x=88.6-3.5*d+1.1*h+rim+ridge+fork+tragus+lobe-concha-14*smoothstep(.87,1,r);
                    p=float3(sign(p.x)*x,-15+32*h,3+17.6*d*(1+.17*h)-4.2*h+1.9*lobe/7)*.001;
                }
                // Apply the same smooth deformation to lids, lashes and eye caps
                // after gaze and facial animation so they still meet during a blink.
                if(_Illustrated>.5 && (i.uv.z<=4 || i.uv.z==8 || i.uv.z==9))
                {
                    float3 m=p*1000;
                    float a=abs(m.x);
                    float front=smoothstep(24,66,m.z);
                    float eye=front*smoothstep(1,15,a)*(1-smoothstep(51,73,a))
                         *(1-smoothstep(9,32,abs(m.y)));
                    // Almond aperture and a longer side plane at the outer canthus.
                    m.x+=sign(m.x)*.068*(a-34)*eye;
                    m.y+=(.148*m.y-.86-.061*(a-34))*eye;
                    m.z+=(3.1-.17*(a-30))*eye;
                    // A continuous ogee from the brow to the lit tip and upper lip.
                    float tip=front*exp(-sq(m.x/10)-sq((m.y+38)/9));
                    float alar=front*exp(-sq(m.x/16)-sq((m.y+43)/10));
                    m.z+=3.3*tip-4.0*alar-1.8*front*exp(-sq(m.x/13)-sq((m.y+16)/19));
                    m.y+=1.52*tip;
                    float lip=front*exp(-sq(m.x/29)-sq((m.y+70)/13));
                    m.z+=2.15*lip-2.65*front*exp(-sq(m.x/21)-sq((m.y+83)/6));
                    m.x*=1-.21*lip;
                    m.y+=3.6*lip;
                    if(_Hostess>.5)
                        m.y-=_Speech*3.8*smoothstep(62,80,-m.y)*front*exp(-sq(m.x/31));
                    float jaw=smoothstep(34,91,-m.y)*smoothstep(0,48,m.z);
                    m.x*=1-lerp(.058,.015,_Hostess)*jaw;
                    m.z-=2.1*front*exp(-sq(m.x/28)-sq((m.y+96)/13));
                    m.y+=2.2*jaw;
                    if(_Hostess<.5)
                    {
                        // Soha alone. Carry the animated eye surface, lash line and lids
                        // through a single deformation, preserving their depth order.
                        m.x+=sign(m.x)*.12*(a-34)*eye;
                        m.y+=eye*(.274*m.y+.049*(a-34)-.8);
                        float cheek=exp(-sq((m.y+39)/17))*smoothstep(30,63,a);
                        m.x*=1-.046*cheek-.052*jaw;
                        m.y+=jaw*5.1+lip*1.9+alar*1.42;
                        m.z+=tip*1.64+.92*front*exp(-sq(m.x/8)-sq((m.y+17)/22));
                        m.x*=1-.048*lip;
                        m.y+=1.16*lip*smoothstep(5,14,a);
                    }
                    if(_Resident==1 || _Resident==4)
                    {
                        m.x*=1+(_Resident==1?.085:.153)*jaw;
                        m.y+=eye*(-.24*m.y+.044*(a-34))-jaw*3.2;
                        m.z+=tip*3.1+3.4*front*exp(-sq(m.x/11)-sq((m.y+21)/22));
                    }
                    if(_Father>.01)
                    {
                        // Lengthen the lower face, sink the sockets and build a supraorbital ridge.
                        float orbit=front*exp(-sq((a-33)/23)-sq(m.y/11));
                        float arch=front*exp(-sq((a-31)/26)-sq((m.y-16)/9));
                        float cheek=front*exp(-sq((a-45)/21)-sq((m.y+22)/14));
                        m.z+=4.9*arch-4.6*orbit+2.5*cheek+2.8*alar;
                        m.z+=front*(3.3*exp(-sq(a/12)-sq((m.y+24)/25))
                              -4.1*exp(-sq((a-46)/19)-sq((m.y+51)/22)));
                        m.x+=sign(m.x)*(1.8*cheek-.105*(a-34)*eye);
                        m.x*=1+.096*lip+.085*alar;
                        m.y-=jaw*4.2+.074*eye*m.y;
                        m.z+=jaw*4.2*exp(-sq(a/24)-sq((m.y+104)/18));
                    }
                    if(_Child>.5)
                    {
                        // Fuller cheeks and rounder eye contours on the two younger faces.
                        m.x*=1+(.054+.018*_Child)*jaw;
                        m.y+=jaw*(2+_Child);
                        m.y+=eye*(m.y*0.29-1.67);
                        m.z-=tip*(1+_Child);
                        if(_YoungSoha>.5)
                        {
                            m.y+=jaw*2.6;
                            m.y+=eye*(.075*m.y+.05*(a-32)+.9);
                            m.x+=sign(m.x)*.034*(a-32)*eye;
                            m.x*=1-.04*jaw;
                            m.z+=front*2.4*exp(-sq((a-43)/24)-sq((m.y+26)/18));
                        }
                    }
                    p=m*.001;
                }
                if((_Resident==1 || _Resident==4) && i.uv.z==6 && p.z<-.05)
                {
                    float under=1-smoothstep(-.072,.018,p.y);
                    p.y=max(p.y,-.047);
                    p.z=max(p.z,-.133+.05*under);
                    p.x*=1-.146*under;
                }
                if((_Child>1.5 || _Resident==1 || _Resident==4) && (i.uv.z==7 || i.uv.z==10))
                {
                    p.z=max(p.z,-.093);
                    p.y=max(p.y,-.05);
                    p.x=clamp(p.x,-.094,.094);
                    if(i.uv.z==10 && (_Resident==1 || _Resident==4))p=float3(0,0,0);
                }
                if(i.uv.z>=11)
                {
                    int index=(int)(i.uv.z-11)*28+(int)round(i.uv.y*27);
                    int row=index<896?index:(index<1792?index-896:index-1792);
                    p+=index<896?_Locks0[row].xyz:(index<1792?_Locks1[row].xyz:_Locks2[row].xyz);
                }
                if((_Resident==1 || _Resident==4) && i.uv.z>=6 && i.uv.z!=8 && i.uv.z!=9)
                {
                    float side=smoothstep(.062,.087,abs(p.x));
                    float tuck=exp(-sq((p.z-.001)/.034)-sq((p.y+.007)/.034))*side;
                    p.y+=.023*tuck;
                    p.x*=1-.176*tuck;
                }
                o.world=mul(unity_ObjectToWorld,float4(p,1)).xyz;
                o.normal=UnityObjectToWorldNormal(n);
                if(i.uv.z==0 && p.y<-.063 && (_Hostess<.5 || _YoungSoha>.5 || _Seat>.5))
                {
                    // Dual attachment: anchor the lower loops at the jacket, preserving the jaw.
                    float throat=smoothstep(-.03,.052,p.z);
                    float w=smoothstep(.066+.039*throat,.163,-p.y);
                    if(_Illustrated>.5)
                        w*=1-smoothstep(.014,.057,p.z)*(1-smoothstep(.11,.157,-p.y));
                    float3 right=cross(_CollarUp,_CollarFront);
                    float3 rest=_Collar+right*p.x+_CollarUp*(p.y+.168)+_CollarFront*(p.z+.016);
                    if(_YoungSoha>.5)
                    {
                        w=smoothstep(.074+.023*throat,.146,-p.y)*(1-smoothstep(.032,.061,p.z));
                        rest=_Collar+right*p.x*1.19+_CollarUp*((p.y+.165)*1.17)+_CollarFront*(p.z+.017)*1.12;
                    }
                    if(_Seat>.5)
                    {
                        w=smoothstep(.069+.028*throat,.152,-p.y)*(1-smoothstep(.037,.068,p.z));
                        rest=_Collar+right*p.x*1.22+_CollarUp*((p.y+.17)*1.22)+_CollarFront*(p.z+.012)*1.22;
                    }
                    o.world=lerp(o.world,rest,w);
                    o.normal=normalize(lerp(o.normal,right*n.x+_CollarUp*n.y+_CollarFront*n.z,w));
                }
                float3 rp=o.world;
                if(_MirrorPass>.5) rp.y=-rp.y;
                o.pos=UnityWorldToClipPos(rp);
                o.uv=i.uv;
                if(i.uv.z>=11) o.uv.z=_Illustrated>.5?11:7;
                return o;
            }
            // Colour shapes follow the rest UVs through the smile, focus and
            // wince poses. Lighting follows the head, including the mobile lantern.
            float3 paintedSkin(float2 uv,float3 local,float rim,float sky,float warm)
            {
                float x=abs(uv.x-.5)*200, y=(uv.y-.602)*197;
                if(_Hostess>.5)
                {
                    rim*=.22+.78*smoothstep(39,70,x);
                    sky=lerp(.21,sky,.41);
                    warm=lerp(.24,warm,.58);
                }
                float front=smoothstep(24,66,local.z);
                // Don't inherit a crescent of rim light from the sculpted eye socket.
                bool soha=_Hostess<.5 || _YoungSoha>.5;
                if(soha)
                {
                    // Use the head's orientation for broad fill. A painted mask
                    // over the cheek alone would leave an edge above the mouth.
                    float3 broad=normalize(_Front+.36*(uv.x-.5)*cross(_Up,_Front)+.003*y*_Up);
                    float fill=dot(broad,float3(-.52,.74,.55));
                    sky=lerp(.07+.38*fill,sky,.115);
                    warm=lerp(.115,warm,.31);
                    rim*=smoothstep(38,74,x);
                }
                // Follow the turn from chin to hyoid in the animated head space.
                float jaw=smoothstep(-16,14,-(y+.365*local.z)-80);
                jaw*=1-.29*smoothstep(116,153,-y);
                float neck=1-smoothstep(-155,-88,y);
                // Diffuse contact shadow curving back from the chin to the ear.
                float arc=exp(-sq((y+79+.31*local.z)/15))*smoothstep(-33,39,local.z);
                jaw=max(jaw,.58*arc*(1-smoothstep(52,82,local.z)));
                float side=smoothstep(49,83,x)*smoothstep(-86,-32,y);
                float shadow=max(jaw*.78,side*.54+.45*smoothstep(46,83,y));
                float shade=smoothstep(-.35,.24,sky+.45*front);
                float3 skin=lerp(float3(.695,.42,.343),float3(1,.822,.666),.42+.43*shade+.14*sky);
                skin-=float3(.194,.195,.171)*saturate(shadow+neck*.2);
                skin+=warm*float3(.27,.143,.024);
                float blush=soha?0:exp(-sq((x-47)/21)-sq((y+22)/14))*front;
                bool male=_Resident==1 || _Resident==4;
                skin+=float3(.087,-.103,-.041)*blush*(male?.08:1);
                skin-=(soha?float3(.083,.110,.102):float3(.108,.175,.164))*exp(-sq((x-35)/24)-sq((y-6)/10))*front;
                // One tapered brushstroke per brow.
                float t=saturate((x-12)/47);
                float browY=17.7+.4*t+4.88*sin(3.08*t)+_Hostess*(3.6-7*t);
                float w=(2.5-1.76*t)*smoothstep(0,.13,t)*(1-smoothstep(.86,1,t));
                if(_Hostess<.5){browY+=1.9+2.4*t-1.66*sin(3.08*t);w*=.75;}
                if(_Child>1.5){browY=17+4*t+2*sin(3.08*t);w*=1.48;}
                if(male){browY=15+4*t+2.6*sin(3.08*t);w*=1.47;}
                if(_Father>.01)
                {
                    browY=15.7+4.1*sin(2.86*t)-2.2*t;
                    float hairs=sin(3.64*x-1.31*y+.016*x*y);
                    w*=.91+.081*hairs;
                }
                float brow=1-smoothstep(-.24,.48,abs(y-browY)-w);
                skin=lerp(skin,float3(.21,.126,.11),front*brow*smoothstep(0,.29,w));
                // Small triangular nose shadow and a single stroke for the lips.
                float tip=exp(-sq((x-2)/4.7)-sq((y+44-.32*x)/1.8));
                skin-=float3(.211,.281,.209)*tip*front;
                skin+=float3(.077,.101,.086)*exp(-sq(x/2.65)-sq((y+37.5)/2.9))*front;
                float lipY=y+70-1.9*sq(x/24)-.38*cos(x*.33);
                float rose=exp(-sq(x/17.8)-sq(lipY/5.08));
                skin=lerp(skin,float3(.886,.259,.184),rose*front*(male?.19:_Child>1.5?.32:.91));
                float lipStroke=(1-smoothstep(.45,1.29,abs(lipY)))*(1-smoothstep(19,24,x));
                skin=lerp(skin,float3(.34,.063,.064),lipStroke*front);
                skin+=.145*front*exp(-sq((x-2)/5)-sq((lipY+3.2)/.8));
                float border=smoothstep(.56,.99,rim)*smoothstep(-115,-67,y)*(1-neck)*lerp(.13,1,smoothstep(15,32,x));
                float bridge=exp(-sq((uv.x-.536)/.024)-sq((y+29)/17))*front;
                skin-=float3(.081,.106,.093)*bridge;
                skin-=float3(.099,.121,.101)*smoothstep(51,77,x+.34*max(y,0))*front;
                skin-=float3(.049,.066,.072)*smoothstep(30,64,y);
                skin+=float3(.06,.058,.055)*neck;
                skin=lerp(skin,skin*float3(.63,.43,.51),.65*border);
                // Avoid the threshold for broad-area lantern bloom on the cheeks.
                float haze=soha?0:exp(-sq((x-41)/28)-sq((y+12)/7))*front;
                float fireLight=smoothstep(.29,.98,rim)*front*(1-smoothstep(34,70,x));
                float noseEdge=exp(-sq((x-4)/4.8)-sq((y+34)/10))*front;
                float lid=exp(-sq((x-38)/26)-sq((y-8)/9))*front;
                skin+=float3(.088,.071,.059)*haze-float3(.15,.148,.129)*lid;
                skin+=float3(.117,.085,.06)*noseEdge;
                float softLight=exp(-sq((x-24)/23)-sq((y+24)/37))*front;
                skin+=float3(.087,.055,.042)*softLight;
                skin-=float3(.082,.091,.094)*smoothstep(37,84,x)*front;
                skin*=float3(.862,.874,.92);
                skin+=float3(.194,.156,.083)*fireLight;
                skin+=float3(.128,.127,.081)*smoothstep(.53,.97,rim)*smoothstep(17,78,local.z)*smoothstep(-123,-101,y);
                skin-=float3(.056,.104,.073)*front*exp(-sq((x-8.8)/3.6)-sq((y+45)/1.6));
                skin-=float3(.084,.077,.066)*exp(-sq((y+81)/3)-sq(x/12))*front;
                if(_Hostess>.5)
                {
                    float mouth=sqrt(saturate(1-sq(x/16)))*_Speech;
                    float aperture=(1-smoothstep(.25,1.04,abs(lipY)-mouth*3.55))*(1-smoothstep(14,17,x));
                    skin=lerp(skin,float3(.228,.058,.051),aperture*front);
                    float slope=exp(-sq((x-6)/5.1)-sq((y+23)/18))*smoothstep(.5,.53,uv.x);
                    skin-=float3(.103,.11,.095)*slope*front;
                    skin+=float3(.087,.059,.041)*front*exp(-sq((x-1)/3)-sq((y+32)/10));
                    float fold=exp(-sq((x-21+.42*(y+56))/2.8)-sq((y+57)/14));
                    float lidCrease=exp(-sq((y+12-.009*sq(x-35))/1.85)-sq((x-38)/14));
                    float fan=exp(-sq((y+5+.35*(x-55))/1.15)-sq((x-58)/6));
                    skin-=front*float3(.102,.113,.097)*(fold*.74+lidCrease+.78*fan)*(_Child>.5?.08:1);
                    skin*=float3(.958,.923,.915);
                    skin-=float3(.064,.021,.016)*rose*front;
                }
                if(_Hostess<.5)
                {
                    // Cool pearl in the shadows, plum at the lids and lip edge.
                    skin=skin*float3(1,.975,.97)+float3(.026,.038,.084);
                    float petal=exp(-sq(x/16.5)-sq(lipY/4.43))*front;
                    skin=lerp(skin,float3(.84,.203,.315),.51*petal);
                    skin+=float3(.28,.17,.13)*exp(-sq((x-3)/5)-sq((lipY+2.8)/.76))*front;
                    skin-=float3(.033,.039,.025)*lid;
                    skin+=float3(.072,.064,.054)*front*exp(-sq(x/2.6)-sq((y+32)/8));
                }
                if(male)
                {
                    skin*=float3(.916,.918,.89);
                    float beard=smoothstep(67,102,-y+.34*x)*(1-smoothstep(103,136,-y))*front;
                    float stubble=frac(sin(dot(floor(local.xy*2),float2(12.13,78.3)))*4257.82);
                    skin-=beard*(.024+.036*stubble);
                    if(_Resident==4 && _Father<.01)
                    {
                        float moustache=exp(-sq((y+60+.018*x*x)/4.6)-sq((x-12)/11));
                        skin=lerp(skin,float3(.139,.084,.069),.74*moustache*front);
                    }
                }
                float excess=max(0,skin.r-(_Hostess<.5?.784:.765));
                return skin*(1-excess*excess/((.058+excess)*max(.01,skin.r)));
            }
            // UV anchored hair and creases stay put through jaw and eyelid animation.
            float3 fatherSkin(float3 baseColor,float2 uv,float3 local,float3 n,float3 view)
            {
                float x=abs(uv.x-.5)*200, y=(uv.y-.602)*197;
                float front=smoothstep(17,61,local.z);
                float age=_Father;
                float2 cell=floor(uv*392);
                float grain=frac(52.982*frac(dot(cell,float2(.06711,.005837))))-.5;
                float bag=y+13-.008*sq(x-34);
                float socket=exp(-sq((x-34)/20)-sq((y+6)/13));
                float crease=exp(-sq(bag/1.35)-sq((x-35)/15));
                float fan=exp(-sq((x-54)/10))*(exp(-sq((y+4+.24*(x-54))/1.2))+.8*exp(-sq((y+7+.52*(x-54))/1.35)));
                float fold=exp(-sq((x-21+.46*(y+55))/2.1)-sq((y+57)/17));
                float brow=exp(-sq((x-5-.22*(y-19))/1.86)-sq((y-22)/10));
                float plane=exp(-sq((x-47)/19)-sq((y+46)/24));
                float forehead=exp(-sq((y-34-.002*x*x)/1.1)-sq(x/36));
                float3 c=baseColor*float3(.94,.918,.92)+.019*grain;
                c-=front*(float3(.092,.067,.044)*socket+float3(.083,.079,.061)*plane
                   +age*float3(.105,.098,.081)*(.63*crease+.65*fan+.94*fold+.65*brow+.56*forehead));
                c+=front*.054*exp(-sq((bag+1.9)/1.3)-sq((x-35)/12));
                float nostril=exp(-sq((x-8.4)/3.3)-sq((y+44+.11*x)/1.62));
                c-=front*(.162*nostril+.056*exp(-sq((x-10)/5)-sq((y+29)/14)));
                float whisker=y+58+.012*x*x;
                float hair=.5+.5*sin(4*whisker+.23*x+grain*1.4);
                float upper=exp(-sq(whisker/5.28)-sq((x-14)/14))*smoothstep(.2,5,x);
                float edge=86-.46*x+5*exp(-sq((x-14)/12));
                float chin=smoothstep(edge-5,edge+12,-y)*(1-smoothstep(110,133,-y));
                float tuft=exp(-sq((y+82)/5)-sq(x/9));
                float stubble=saturate(.73*chin+.51*tuft+.94*upper)*front;
                c=lerp(c,float3(.115,.082,.079)+.051*hair+.04*grain,
                    saturate(stubble*(.65+.3*age+.36*grain+.28*hair)));
                float3 key=normalize(_Front+.57*_Up-.94*cross(_Up,_Front));
                float ndl=dot(key,n);
                float shade=.72+.33*smoothstep(-.48,.88,ndl);
                shade*=1-.27*smoothstep(0,68,y);
                c=c*shade+float3(.052,.066,.098)*(1-saturate(ndl));
                float spec=pow(saturate(dot(normalize(view+key),n)),32);
                c+=.064*spec*front+.073*pow(1-saturate(abs(dot(view,n))),3);
                return saturate(c);
            }
            float3 paintedEye(float2 uv,float3 local,float3 view,int kind)
            {
                float3 white=lerp(float3(.819,.731,.652),float3(.495,.342,.282),smoothstep(-4,6,local.y));
                if(_Hostess<.5)white+=float3(.028,.059,.078);
                if(_Father>.01)white*=.82;
                if(kind==1) return white;
                float2 q=(uv-.5)*(_Hostess<.5?2.09:2.27);
                if(_Father>.01)q*=1.1;
                if(_YoungSoha>.5)q*=.938;
                q.x*=sign(local.x);
                q.y+=.057;
                float r=length(q);
                float3 ink=float3(.114,.057,.05);
                float3 iris=lerp(float3(.486,.222,.08),float3(.212,.087,.048),smoothstep(-.76,.17,q.y));
                iris+=float3(.142,.124,.049)*exp(-sq((r-.71)/.14))*(1-smoothstep(-.62,.1,q.y));
                iris=lerp(ink,iris,smoothstep(.47,.535,r)*(1-smoothstep(.835,.96,r)));
                float2 glint=q-float2(-.31,.238)-float2(dot(view,cross(_Up,_Front)),dot(view,_Up))*.12;
                iris=lerp(iris,float3(1,.992,.942),1-smoothstep(.072,_Hostess<.5?.199:.139,length(glint)));
                iris+=.53*(1-smoothstep(.044,.105,length(glint-float2(.41,-.102))));
                return lerp(iris,white,smoothstep(.965,1.035,r));
            }
            float4 portrait(Data i)
            {
                float3 p=i.world;
                float3 n=normalize(i.normal);
                float3 view=normalize(_WorldSpaceCameraPos-p);
                float3 delta=p-_HeadOrigin;
                float3 local=float3(dot(delta,cross(_Up,_Front)),dot(delta,_Up),dot(delta,_Front))*(1000/(1+.22*_Hostess));
                float ax=abs(local.x);
                float2 uv=i.uv.xy;
                int kind=(int)(i.uv.z+.5);
                float3 moon=normalize(float3(-.52,.74,.55));
                float sky=dot(n,moon);
                float band=smoothstep(-.31,.18,sky);
                float3 lamp=_Lantern-p;
                float warm=saturate(.56+.44*dot(n,normalize(lamp)))/(1+dot(lamp,lamp)*2);
                float rim=1-smoothstep(.08,.52,abs(dot(n,view)));
                float3 light=float3(.676,.632,.691)+float3(.112,.122,.131)*band
                    +float3(.051,.052,.052)*sky+float3(.147,.078,.04)*warm;
                if(_Illustrated>.5)
                {
                    if(kind==10 && uv.x>1.5)
                    {
                        float vein=abs(uv.x-2.5);
                        float3 metal=lerp(float3(.44,.21,.047),float3(.967,.729,.326),saturate(.34+.4*sky+.29*uv.y+.44*rim));
                        return float4(metal*(.86+.19*smoothstep(.012,.106,vein)),1);
                    }
                    if(kind==0)
                    {
                        float3 skin=paintedSkin(uv,local,rim,sky,warm);
                        if(_YoungSoha>.5)skin*=.76+.24*smoothstep(-128,-85,local.y);
                        if(_Father>.01)return float4(fatherSkin(skin,uv,local,n,view),1);
                        if(_Elder>.5)
                        {
                            float crease=exp(-sq((local.y+11-.18*abs(ax-31))/1.5))*exp(-sq((ax-36)/16));
                            crease+=exp(-sq((ax-16+.28*(local.y+36))/2))*exp(-sq((local.y+48)/18));
                            crease+=exp(-sq((local.y-32-.004*ax*ax)/1.3))*exp(-sq(ax/37));
                            float corner=exp(-sq((ax-53)/8));
                            crease+=corner*(.74*exp(-sq((local.y+3+.4*(ax-53))/1.4))+.46*exp(-sq((local.y+6+.55*(ax-53))/1.5)));
                            skin=lerp(skin,float3(.61,.48,.406),.24)-.086*crease*smoothstep(12,39,local.z);
                        }
                        return float4(skin,1);
                    }
                    if(kind==1 || kind==2 || kind==9) return float4(paintedEye(uv,local,view,kind),1);
                    if(kind==3 && _Elder>.5) return float4(.264,.199,.169,1);
                    if(kind==3) return _Hostess<.5?float4(.086,.035,.079,1):float4(.128,.054,.037,1);
                    if(kind==4) return float4(.536,.275,.193,1);
                    if(kind==8) return float4(.413,.133,.149,1);
                }
                if(kind==0)
                {
                    float dx=abs(uv.x-.5);
                    float3 tex=tex2D(_Portrait,clamp(uv,.02,.98)).rgb;
                    float3 base=float3(.995,.826,.726);
                    // Sample the drawing only on the front. Remove the two painted eyes
                    // so that the anatomical socket, moving lids and eyeballs remain visible.
                    // Keep the illustrated jaw outline and the ears off the turning cheek.
                    float cut=min(.346,.045+.79*uv.y);
                    float fade=1-smoothstep(cut-.09,cut,dx);
                    float aperture=(1-smoothstep(.058,.078,abs(uv.y-.596)))*smoothstep(.025,.075,dx);
                    float3 tint=lerp(base,tex,fade*smoothstep(24,66,local.z)*(1-aperture)
                        *smoothstep(.017,.124,uv.y)*(1-smoothstep(.88,.974,uv.y)));
                    float socket=exp(-sq((ax-34)/23)-sq(local.y/12))*smoothstep(44,70,local.z);
                    float cheekMask=smoothstep(.07,.16,dx)*smoothstep(.34,.46,uv.y)*(1-smoothstep(.55,.60,uv.y));
                    if(_Hostess<.5 || _YoungSoha>.5)tint=lerp(tint,base,cheekMask);
                    tint*=1-float3(.074,.133,.13)*socket;
                    float occlusion=1-.18*smoothstep(56,92,local.y)-.11*(1-smoothstep(-112,-80,local.y))+.017*smoothstep(0,50,local.z)+.028*smoothstep(-35,20,local.y)
                        -.12*smoothstep(63,85,ax);
                    // Skin and throat share the same lighting, including the shadow beneath the chin.
                    float height=(uv.y-.602)*197;
                    float neck=(1-smoothstep(-136,-95,height))*(1-smoothstep(30,62,local.z));
                    float below=-(height+.405*local.z)-78;
                    float underJaw=smoothstep(-8,13,below)*(1-smoothstep(29,82,below));
                    occlusion=lerp(occlusion,.94-.1*(1-smoothstep(-186,-154,height)),neck);
                    tint*=1-float3(.168,.204,.195)*underJaw;
                    float3 softNeck=lerp(light,float3(.786,.736,.735)+warm*float3(.114,.076,.051),.42);
                    light=lerp(light,softNeck,smoothstep(-6,10,below));
                    float3 colour=tint*light*occlusion;
                    colour+=float3(.031,.027,.024)*pow(saturate(dot(n,normalize(view+moon))),32);
                    float throat=(1-smoothstep(-.85,-.18,dot(n,_Up)))*(1-smoothstep(-88,-57,local.y));
                    colour*=1-throat*float3(.047,.068,.065);
                    colour=lerp(colour,colour*float3(.69,.57,.62),rim*.28*(1-smoothstep(0,14,below)));
                    float peak=max(colour.r,max(colour.g,colour.b));
                    float e=max(0,peak-.74);
                    return float4(colour*(1-e*e/((e+.108)*max(.01,peak))),1);
                }
                if(kind==1 || kind==2 || kind==9)
                {
                    float shade=.588+.223*(1-smoothstep(-4,6,local.y))-.216*smoothstep(8,18,abs(ax-34));
                    float3 white=float3(1,.857,.806)*shade;
                    if(kind==1) return float4(white,1);
                    float2 q=(uv-.5)*2.27;
                    q.x*=sign(local.x);
                    float r=length(q);
                    float a=atan2(q.y,q.x);
                    float threads=sin(43*a+4*r)*sin(67*a-3*r);
                    float depth=(.8+.2*threads)*smoothstep(.74,-.85,q.y);
                    float3 iris=lerp(float3(.19,.104,.087),float3(.70,.373,.188),depth);
                    iris+=float3(.22,.132,.052)*exp(-sq((r-.69)*6))*smoothstep(.2,-.81,q.y);
                    iris=lerp(iris,float3(.194,.1,.076),smoothstep(.82,.99,r));
                    iris=lerp(float3(.146,.068,.064),iris,smoothstep(.39,.485,r));
                    float2 glint=q-float2(-.245,.265)-float2(dot(view,cross(_Up,_Front)),dot(view,_Up))*.18;
                    iris+=float3(1,.94,.81)*(1-smoothstep(.087,.175,length(glint)));
                    iris+=.56*(1-smoothstep(.027,.076,length(glint-float2(.284,-.125))));
                    return float4(lerp(iris,white,smoothstep(.956,1.04,r)),1);
                }
                if(kind==3) return float4(.141,.061,.061,1);
                if(kind==4) return float4(.49,.263,.23,1);
                if(kind==5)
                {
                    if(_Resident==1 || _Resident==4)
                    {
                        float2 q=uv.y*float2(sin(uv.x*6.283185),cos(uv.x*6.283185));
                        float hollow=exp(-sq((q.x-.044)/.32)-sq((q.y+.104)/.31));
                        float curl=exp(-sq((uv.y-.82)/.112))*smoothstep(-.9,-.26,q.y);
                        float ridge=exp(-sq((q.x+.37-.48*q.y*q.y)/.158)-sq((q.y-.04)/.57));
                        float inset=exp(-sq((uv.y-.635)/.083))*smoothstep(-.41,.36,q.y);
                        float3 ear=lerp(float3(.746,.477,.365),float3(.45,.205,.16),hollow+.46*inset);
                        float branch=exp(-sq((q.y-.4+.39*q.x)/.13)-sq((q.x+.08)/.32));
                        float tab=exp(-sq((q.x-.44)/.154)-sq((q.y+.095)/.185));
                        float groove=exp(-sq((uv.y-.62)/.105))*smoothstep(-.74,.08,q.y);
                        ear+=float3(.113,.116,.104)*(curl+.81*ridge+.73*branch+.85*tab-.78*groove);
                        ear+=float3(.041,.022,.018)*smoothstep(.41,.79,-q.y);
                        return float4(ear*(.96+.064*sky+.064*warm),1);
                    }
                    if(_Hostess>.5)return float4(float3(.96,.698,.607)*light*(.71+.22*uv.y),1);
                    float2 q=float2(sin(6.283185*uv.x),cos(6.283185*uv.x))*uv.y;
                    float bowl=exp(-sq((q.x-.034)/.364)-sq((q.y+.073)/.32));
                    float curl=exp(-sq((uv.y-.824)/.137))*smoothstep(-.94,-.4,q.y);
                    float fold=exp(-sq((q.x+.405-.54*q.y*q.y)/.15)-sq(q.y/.58));
                    float3 ear=lerp(float3(.929,.658,.553),float3(.55,.255,.222),.83*bowl);
                    ear+=float3(.086,.113,.104)*(curl+.66*fold);
                    ear*=.91+.14*sky+.07*warm;
                    return float4(ear,1);
                }
                if(kind==8) return float4(.466,.167,.153,1);
                if(dot(n,view)<0) n=-n;
                // Local fibre direction is the longitudinal UV derivative, independent
                // of camera rotation. Suppress sub-pixel threads instead of aliasing them.
                float3 tangent=ddx(p)*ddy(uv.x)-ddy(p)*ddx(uv.x);
                tangent-=n*dot(tangent,n);
                tangent*=rsqrt(max(1e-20,dot(tangent,tangent)));
                float u=uv.x, v=uv.y;
                float along=u*6.2+.135*sin(v*12+u*6);
                float fade=1-smoothstep(.28,.85,fwidth(along));
                float fibre=.5+fade*(.31*sin(along*6.283)+.18*sin(along*11.78+v*4));
                float ridge=sin(3.14159*saturate(u));
                float3 h=normalize(view+moon);
                float t=abs(dot(tangent,h));
                float reflection=exp2(-49*sq(t-.12-.11*(fibre-.5)));
                float scatter=exp2(-16*sq(t-.31));
                float body=saturate(dot(n,moon)*.48+.53);
                float3 hair=float3(.052,.039,.063)+float3(.059,.045,.065)*(.24+.76*body);
                hair*=.79+.24*ridge+.23*fibre;
                hair+=float3(.169,.16,.218)*(reflection*.75+scatter*.27)
                    *(.23+.77*fibre)*(.34+.66*body);
                hair+=float3(.045,.056,.087)*rim*(.4+.6*body);
                hair+=float3(.174,.077,.018)*warm*(.6+.55*ridge);
                if(kind==7)
                {
                    hair=lerp(hair,float3(.116,.076,.082),.28);
                    hair+=float3(.059,.061,.094)*reflection;
                }
                if(_Illustrated>.5)
                {
                    // Low-contrast ink between locks, with a ribbon of light
                    // across the sweep rather than highlights on every fibre.
                    float crown=saturate((local.y+15)*.007);
                    float3 dye=lerp(float3(.034,.027,.04),float3(.095,.076,.079),.51*body+.49*crown);
                    float curve=local.y-.0031*sq(ax)+.13*local.z;
                    float sheen=exp(-sq((curve-61)/16));
                    float glimmer=smoothstep(.47,.81,sheen+.13*ridge+.07*fibre);
                    float wave=.44*sheen+.29*glimmer+.27*reflection;
                    hair=dye*(.78+.22*ridge+.078*fibre);
                    hair+=float3(.102,.117,.148)*wave*(.29+.52*ridge+.19*fibre);
                    hair+=float3(.057,.062,.099)*rim*(.42+.58*body);
                    hair+=float3(.235,.117,.044)*warm;
                    if(kind==11)
                    {
                        float sweep=exp(-sq((local.y+18-.26*(local.z-40))/10));
                        hair=lerp(float3(.065,.047,.043)+float3(.056,.043,.043)*sweep,hair,smoothstep(8,42,local.y));
                        hair+=float3(.062,.028,.017)*warm;
                    }
                    if(_Hostess>.5 && kind==7) hair+=float3(.089,.081,.079)*smoothstep(28,83,ax);
                    if(kind==10) hair+=float3(.033,.024,.016)*ridge;
                }
                else if(kind==10) discard;
                if(_Father>.01)
                {
                    float silver=smoothstep(63,89,ax)*(1-smoothstep(19,71,local.y));
                    float comb=sin(1.58*local.x+.61*local.y-.006*local.z*local.z);
                    hair+=smoothstep(.46,1,_Father)*silver*float3(.29,.286,.29)*(.51+.35*comb);
                }
                if(_Elder>.5)hair=hair*1.52+float3(.514,.524,.53)*(.83+.31*sky);
                return float4(hair,1);
            }
            float4 frag(Data i):SV_Target
            {
                if(_YoungSoha>.5 && i.uv.z==10) discard;
                float4 c=portrait(i);
                if(_Spirit>0)
                {
                    float3 v=normalize(_WorldSpaceCameraPos-i.world);
                    float edge=pow(saturate(1-abs(dot(v,normalize(i.normal)))),2.6);
                    float lum=dot(c.rgb,float3(.28,.6,.12));
                    int k=(int)round(i.uv.z);
                    float3 tint=lerp(float3(.012,.037,.1),float3(.689,.859,.968),saturate((lum-.04)*1.03));
                    tint+=float3(.056,.252,.33)*edge;
                    if(k==0)tint+=float3(.106,.157,.177)*saturate(lum*1.48);
                    if(k==2 || k==9)tint+=float3(.02,.33,.36)*(1-lum);
                    if(k==8)tint+=float3(.28,.044,.09);
                    if(k==10 && i.uv.x>1.5)tint=lerp(float3(.22,.32,.38),float3(1.65,1.26,.67),lum);
                    if(_Seorin>.5)
                    {
                        tint=lerp(c.rgb,tint,.21)+edge*float3(.19,.24,.2);
                        if(k==0)tint*=float3(1.04,1.01,.96);
                    }
                    if(_Spirit<1)
                        clip(_Spirit-frac(52.982*frac(dot(floor(i.pos.xy),float2(.06711056,.00583715)))));
                    c.rgb=tint*_SpiritBrightness;
                }
                return c;
            }
            ENDCG
        }
    }
}


