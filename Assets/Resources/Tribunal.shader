Shader "GYH/Tribunal"
{
    Properties { _Atlas ("Wood and stone",2D)="white"{} }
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
            sampler2D _Atlas;
            float4 _Bearer;
            float _Judgment;
            struct App { float4 vertex:POSITION; fixed4 color:COLOR; float3 uv:TEXCOORD0; };
            struct Data { float4 pos:SV_POSITION; float3 tint:COLOR; float3 world:TEXCOORD0; float3 uv:TEXCOORD1; };
            Data vert(App i)
            {
                Data o;
                float3 p=i.vertex.xyz;
                if(i.uv.z==40)p.z+=i.uv.y*.035*sin(7*i.uv.y+p.x+_Time.y*2);
                if(i.uv.z==8) p.z+=i.uv.y*i.uv.y*.094*sin(5*i.uv.x+p.x+_Time.y*1.65);
                o.pos=UnityObjectToClipPos(float4(p,1));
                o.world=mul(unity_ObjectToWorld,float4(p,1)).xyz;
                o.uv=i.uv;
                o.tint=i.color.rgb;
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
                float2 a=floor(p),f=frac(p);
                f=f*f*(3-2*f);
                return lerp(lerp(hash(a),hash(a+float2(1,0)),f.x),lerp(hash(a+float2(0,1)),hash(a+1),f.x),f.y);
            }
            float d2(float2 v){return dot(v,v);}
            float sq(float x){return x*x;}
            float stripe(float x,float w,float aa){return 1-smoothstep(w,w+aa,abs(x));}
            float repeatDist(float x){return abs(frac(x+.5)-.5);}
            // Fold a radial ornament into twelve petals without an angular texture seam.
            float lotus(float2 v,float aa)
            {
                float r=max(length(v),.001);
                float u=v.x/r;
                float c3=u*(4*u*u-3),c6=2*c3*c3-1;
                float petal=abs(c6),leaf=sqrt(saturate(1-petal*petal));
                float lobe=stripe(r-.23-.43*petal,.011,aa*2.1);
                lobe+=stripe(r-.32-.41*leaf,.011,aa*1.94);
                lobe+=stripe(r-.19-.36*petal,.007,aa*1.65);
                lobe+=stripe(r-.807,.013,aa)+stripe(r-.87,.005,aa)+stripe(r-.958,.01,aa);
                lobe+=stripe(r-.17,.013,aa)+stripe(r-.099,.006,aa);
                lobe+=1-smoothstep(.035,.035+aa,abs(r-.914)+.33*min(petal,leaf));
                return saturate(lobe);
            }
            float3 sky(float3 p)
            {
                float3 view=normalize(p-_WorldSpaceCameraPos);
                float2 q=view.xz*6;
                float h=view.y;
                float2 cloud=q+float2(_Time.y*.012,11*h);
                float drift=noise(cloud)*.64+noise(cloud*3)*.26+noise(cloud*9)*.1;
                float moon=length(view-normalize(float3(-.628,.233,-1)));
                float3 c=lerp(float3(.023,.044,.099),float3(.115,.253,.369),saturate(.93-1.53*h+.47*drift));
                c+=float3(.25,.48,.56)*(.59*exp2(-8*moon)+.24*drift);
                c+=float3(.47,.455,.372)*(1-smoothstep(.039,.042,moon))*(.61+.54*drift);
                c*=.43+.76*drift;
                float ridge=.074+.101*noise(q*1.5)+.034*noise(q*5)+.018*noise(q*23);
                c=lerp(float3(.068,.132,.191)+drift*.085,c,smoothstep(ridge,ridge+.007,h));
                return lerp(float3(.035,.072,.126)+drift*.069,c,smoothstep(.013,.024,h-.13*noise(q*3.4)));
            }
            float3 paving(float3 p,float3 eye)
            {
                float2 q=p.xz+float2(0,415);
                float2 tile=q/float2(1.58,1.3)+.5;
                float2 edge=abs(frac(tile)-.5);
                float seam=.5-max(edge.x,edge.y);
                float aa=clamp(fwidth(p.x)+fwidth(p.z)*.31,.003,.19);
                float dust=noise(q*11)+.4*noise(q*41);
                float stain=noise(q*1.5);
                float x=abs(p.x),z=p.z;
                float3 stone=float3(.051,.081,.125)*(.53+.32*hash(floor(tile))+.53*dust+.29*stain);
                // Bronze wire and lotus petals flush with the stone. No raised combat geometry.
                float radius=length(q);
                float filigree=0;
                if(radius<5.12)filigree=lotus(q*.193,aa*.172);
                float rail=abs(x-2.43);
                float inlay=max(stripe(rail-.08,.013,aa*.42),stripe(rail-.14,.009,aa*.32));
                inlay+=stripe(rail+repeatDist(q.y*2.15)*.156,.033,aa*.32);
                float gold=saturate(filigree+inlay*smoothstep(5.04,5.26,radius));
                // Rain-darkened flagstones break the reflected lights into short strokes.
                float2 ray=-eye.xz/max(eye.y,.06);
                float ripple=(noise(q*float2(4,41))-.5)*.44+(dust-.7)*.135;
                float2 side=abs(p.xz+ray*3.43+float2(ripple,397.36));
                float lamps=exp2(-sq((side.x-9.06)*1.67)-sq(repeatDist(side.y/4.72)*3.3));
                float2 back=p.xz+ray*3.79+float2(ripple,-ripple);
                float dawn=exp2(-sq((back.y+422.26)*.29));
                float warm=lamps+dawn*(.11+.63*exp2(-sq(repeatDist((abs(back.x)-2.72)/3.13)*8)));
                float2 low=p.xz+ray*1.27+float2(ripple,395.61);
                warm+=step(-403.6,low.y)*exp2(-sq((abs(low.x)-3.31)*2.94)-sq(repeatDist(low.y/3.22)*5));
                float3 shine=float3(.75,.386,.137)*warm;
                shine+=float3(.094,.267,.34)*dawn*exp2(-sq(back.x*.69));
                float pools=exp2(-.34*sq(x-9)-.42*sq(repeatDist((z+397.36)/4.72)*4.72));
                pools+=exp2(-.55*sq(z+422.3))*(.42+.49*exp2(-sq(x-1.46)));
                pools+=step(-403.6,z)*exp2(-1.74*sq(x-3.31)-.82*sq(repeatDist((z+395.61)/3.22)*3.22));
                stone+=float3(.214,.102,.043)*pools+shine*(.23+.59*dust)*(.44+.43*stain);
                stone*=.46+.54*smoothstep(.002,.014+aa*.29,seam);
                stone+=stripe(seam-.014,.001,.005)*(.029+.21*warm);
                stone=lerp(stone,float3(.62,.419,.185)*(.59+.51*dust+.28*pools)+shine*.34,gold*.54);
                float2 hero=p.xz-_Bearer.xz;
                stone+=lerp(float3(.341,.149,.041),float3(.064,.283,.31),_Bearer.w)*exp2(-d2(hero)*.66);
                stone*=1-.79*exp2(-d2(hero*float2(1.83,2.32)));
                stone*=1-.64*exp2(-sq((x-9.48)*1.26)-sq(repeatDist((z+395)/4.72)*6.35));
                stone*=1-.78*exp2(-sq((z+422)*1.67)-sq(x*.57));
                float2 pool=float2(x-9.15,repeatDist((z+401.06)/4.72)*4.72);
                float blue=exp2(-dot(pool,pool)*.68);
                stone+=float3(.037,.24,.34)*blue;
                stone+=gold*_Judgment*float3(.46,.086,.022)*(.75+.23*sin(5*radius-3*_Time.y));
                return stone;
            }
            float3 screenPaper(float2 uv,float3 p)
            {
                float2 q=uv-.5;
                float2 bars=abs(frac(q*float2(6,10)+.5)-.5);
                float2 t=abs(q);
                float grille=min(bars.x,bars.y);
                if(t.y>.346 || t.x>.32)grille=min(grille,repeatDist(6*q.x+10*q.y)*.81);
                float lit=.33+.73*exp2(-4.7*d2(q+float2(.03,.09)));
                float3 paper=lerp(float3(.84,.176,.032),float3(1.12,.678,.279),saturate(lit*1.61-.89));
                // Passing souls behind the upper paper screens.
                float id=floor((p.x+1.02)/2.04);
                float seed=hash(float2(id,9));
                float2 shade=float2(q.x-.245*sin(_Time.y*.29+7*id),q.y+.015+seed*.067);
                float head=1-smoothstep(.079,.141,length(shade*float2(1,1.32)));
                float shoulder=1-smoothstep(.13,.216,length((shade+float2(0,.252))*float2(1,.89)));
                paper*=1-.72*max(head,shoulder)*step(6,p.y)*step(.39,seed);
                float wood=smoothstep(.062,.142,grille)*smoothstep(.014,.048,.5-max(t.x,t.y));
                return lerp(float3(.099,.051,.044),paper*(.54+.26*noise(p.xy*12)+.16*noise(p.xy*31))*lit,wood);
            }
            float4 frag(Data i):SV_Target
            {
                float3 p=i.world;
                float3 eye=normalize(_WorldSpaceCameraPos-p);
                float2 uv=i.uv.xy;
                int kind=(int)round(i.uv.z);
                if(kind==32)return float4(sky(p),1);
                float3 n=normalize(cross(ddy(p),ddx(p)));
                n*=dot(n,eye)<0?-1:1;
                float3 rgb=i.tint;
                float x=abs(p.x);
                float z=p.z;
                float t=_Time.y;
                float3 sun=float3(1,.413,.125);
                float3 cold=float3(.32,.87,1);
                float fog=saturate((distance(_WorldSpaceCameraPos,p)-7)*.0094);
                float grain=noise((p.xy+p.zy*.69)*19);
                if(kind==40)
                {
                    float2 q=abs(uv-.5);
                    float border=max(stripe(q.x-.43,.013,.008),stripe(q.y-.446,.009,.007));
                    float seal=lotus((uv-.5)*float2(2.83,4.41),.021);
                    float bars=step(.277,q.y)*step(q.y,.401)*step(q.x,.32)
                        *step(.4,frac(uv.x*16))*step(.37,hash(floor(uv*float2(16,27))));
                    rgb=lerp(rgb*(.8+.22*grain),float3(.37,.049,.025),saturate(seal+border+bars));
                }
                else if(kind==9)rgb=rgb*1.5;
                else if(kind==1)rgb=paving(p,eye);
                else if(kind==23)
                {
                    float r=length(uv);
                    clip(1-r);
                    float2 q=uv;
                    float vapor=noise(q*2+t*.064)*.55+.29*noise(q*5-t*.031)+.16*noise(q*11);
                    rgb=float3(.017,.155,.197)*(.72+vapor);
                    rgb+=cold*(.31*exp2(-5*r)+.16*vapor+.22*stripe(r-.984,.005,.02));
                    rgb+=float3(.726,.52,.248)*lotus(q,.018)*.82;
                    rgb+=float3(.718,.76,.52)*(1-smoothstep(.126,.145,r));
                }
                else if(kind==3 && p.z < -424)rgb=screenPaper(uv,p);
                else if(kind==7)
                {
                    float shimmer=.95+.045*sin(3*t+z)+.033*sin(7.1*t+x);
                    rgb=float3(1.18,.675,.239)*(.84+rgb.g*.43)*shimmer;
                    rgb+=float3(.06,.21,.211)*smoothstep(.73,.88,i.tint.g);
                }
                else
                {
                    float source=abs(repeatDist((z+397.36)/4.72))*4.72;
                    float side=exp2(-.358*(sq(x-9.06)+sq(source)+sq(p.y-3.43)));
                    float face=exp2(-.38*(sq(repeatDist((x-2.72)/3.13)*3.13)+sq(z+422.26)+sq(p.y-3.99)));
                    float desk=exp2(-.93*(sq(x-1.485)+sq(z+422.01)+sq(p.y-1.316)));
                    float low=step(-403.55,z)*exp2(-.91*(sq(x-3.31)+sq(repeatDist((z+395.61)/3.22)*3.22)+sq(p.y-1.27)));
                    float glow=side*.62+face*.57+desk*.42+low*.45;
                    float moon=exp2(-.382*(sq(x)+sq(z+422.54)+sq(p.y-3.47)));
                    float3 light=float3(.419,.495,.646)*(.81+.73*max(n.y,0)+.165*n.x);
                    light+=sun*glow*1.03+cold*moon*.397;
                    if(kind==34)
                    {
                        float joint=repeatDist(uv.y);
                        float crown=1-sq(2*frac(uv.x)-1);
                        float lap=1-.53*stripe(joint,.023,.049)+.33*stripe(joint-.118,.012,.066);
                        float sheen=(.38+.73*crown)*lap*(.78+.38*grain);
                        rgb=rgb*sheen*float3(.454,.705,.826);
                        rgb+=float3(.041,.082,.111)*sq(crown)*(.55+.6*noise(p.xz*3))*smoothstep(.32,1,n.y);
                        light+=.164;
                    }
                    else if(kind==35)
                    {
                        float r=length(uv);
                        clip(1-r);
                        rgb=float3(.13,.173,.21)+float3(.42,.308,.21)*lotus(uv,.087);
                        light+=.33;
                    }
                    else if(kind==36)
                    {
                        float h=abs(uv.y-.5)*2;
                        float wave=abs(h-.37-.24*cos(6.283*uv.x));
                        rgb=lerp(rgb,float3(.77,.164,.071),smoothstep(.54,.61,h));
                        rgb=lerp(rgb,float3(.98,.742,.354),max(stripe(wave,.054,.045),stripe(h-.79,.037,.035)));
                        light*=.76;
                    }
                    else if(kind==8)
                    {
                        float2 q=uv-.5;
                        float trim=max(stripe(abs(q.x)-.428,.014,.014),stripe(abs(q.y)-.465,.006,.009));
                        float sigil=lotus(float2(q.x,(q.y+.09)*2.66)*2.62,.034);
                        float fold=.79+.205*cos(uv.x*18.85)+.06*grain;
                        rgb=lerp(float3(.512,.06,.09),float3(.872,.609,.317),max(trim,sigil))*fold;
                        light+=.13;
                    }
                    else if(kind==4)
                    {
                        float2 shelf=uv*float2(2,4);
                        float band=frac(shelf.y);
                        float u=frac(shelf.x);
                        float cover=max(step(.793,band),step(u,.126));
                        rgb=lerp(float3(.83,.624,.398),float3(.14,.203,.22),cover);
                        rgb*=.41+.64*hash(floor(shelf)+floor(p.zy));
                    }
                    else if(kind==16)
                    {
                        float gleam=.114+.27*sq(1-abs(dot(eye,n)))+.206*noise(p.xy*4+p.zy);
                        light*=.66;
                        light+=float3(1.12,.854,.51)*gleam;
                    }
                    else if(kind==12)
                    {
                        float2 wood=float2(abs(n.x)>.7?p.z:p.x,p.y);
                        float3 textureTint=tex2D(_Atlas,float2(.01,.51)+frac(wood*float2(.66,.21))*.48).rgb;
                        rgb*=.73+.44*textureTint+.19*grain;
                        light+=float3(.144,.072,.064);
                    }
                    else rgb*=.67+.48*grain;
                    float eave=1-.39*smoothstep(4.34,5.46,p.y)*(1-smoothstep(5.68,6.01,p.y));
                    rgb*=light*(.51+.49*smoothstep(0,.74,p.y))*eave;
                    rgb=rgb/(1+.55*max(0,rgb-.474));
                    rgb+=sun*(glow*.058)+cold*moon*.098;
                }
                float surge=_Judgment*(.8+.2*sin(t*3));
                if(kind!=40 && kind!=9)
                    rgb=lerp(rgb,rgb*float3(1.22,.55,.53)+float3(.21,.024,.005)*smoothstep(.51,.99,rgb.r),surge);
                float mist=exp2(-abs(p.y-.16)*1.67)*smoothstep(6,22,distance(_WorldSpaceCameraPos,p));
                mist*=.77+.78*noise(p.xz*.51+t*.19);
                return float4(lerp(rgb,lerp(float3(.082,.178,.247),float3(.27,.075,.082),surge),saturate(fog*.75+mist*.54)),1);
            }
            ENDCG
        }
    }
}
