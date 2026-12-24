Shader "GYH/Oblivion"
{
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
            float4 _Rite; // windup, downward stroke, hit flash, clock
            float _Veil, _Fracture;
            struct App { float4 p:POSITION; float3 n:NORMAL; float4 uv:TEXCOORD0; fixed4 tint:COLOR; };
            struct Data {
                float4 pos:SV_POSITION;
                float3 normal:TEXCOORD0;
                float3 local:TEXCOORD1;
                float4 uv:TEXCOORD2;
                float3 view:TEXCOORD3;
                fixed4 tint:COLOR;
            };
            float2 rotate2(float2 xy,float a)
            {
                float c=cos(a),s=sin(a);
                return float2(c*xy.x-s*xy.y,s*xy.x+c*xy.y);
            }
            Data vert(App i)
            {
                Data o;
                float3 p=i.p.xyz;
                o.local=p;
                float t=_Rite.w;
                float part=i.uv.w;
                float side=sign(p.x);
                if(part==7 || part==8)
                {
                    float s=part==7?1:-1;
                    p.xy=rotate2(p.xy-float2(0,1.6),s*.59*_Fracture)+float2(0,1.6);
                    i.n.xy=rotate2(i.n.xy,s*.59*_Fracture);
                    p+=float3(s*.405,.126+.04*sin(t*2+s),-.112)*_Fracture;
                }
                if(part==1 || part==6 || part>=7)
                {
                    float turn=.10*sin(t*1.11)-.075*_Rite.x;
                    float tilt=.021+.041*sin(t*1.53)+.11*_Rite.x-.14*_Rite.y;
                    p.yz=rotate2(p.yz-float2(1.38,.05),tilt)+float2(1.38,.05);
                    p.xz=rotate2(p.xz,turn);
                    i.n.yz=rotate2(i.n.yz,tilt);
                    i.n.xz=rotate2(i.n.xz,turn);
                }
                if(part==2 || (part==4 && abs(p.x)>.31))
                {
                    float lift=-.056*_Rite.x+.72*_Rite.y+.066*sin(t*1.9+side);
                    float spread=side*(.27*_Rite.x-.15*_Rite.y+.059*sin(t*1.7+side));
                    float3 joint=float3(.271*side,1.269,-.017);
                    p-=joint;
                    p.yz=rotate2(p.yz,lift);
                    p.xy=rotate2(p.xy,spread);
                    p+=joint;
                    i.n.yz=rotate2(i.n.yz,lift);
                    i.n.xy=rotate2(i.n.xy,spread);
                }
                if(part==5)
                {
                    p.xy=rotate2(p.xy-float2(0,1.542),.18*t+.27*_Rite.x)+float2(0,1.542);
                    i.n.xy=rotate2(i.n.xy,.18*t+.27*_Rite.x);
                }
                if(part==3 || part==4 || part==6)
                {
                    float lag=part==4?i.uv.y:saturate((1.22-p.y)*.93);
                    float wave=lag*lag*(1+.67*_Rite.x);
                    p.x+=wave*(.118*sin(t*1.92+3.7*p.y+p.z*2.8)+.053*sin(t*2.31+6.2*p.y));
                    p.z+=wave*(.074*sin(2.3*t+p.x*5)-.118*_Rite.y);
                    p.y+=wave*(.056*sin(t*2.8+5*p.x)+.08*_Rite.x);
                }
                o.pos=UnityObjectToClipPos(float4(p,1));
                o.normal=i.n;o.view=ObjSpaceViewDir(float4(p,1));
                o.uv=i.uv;o.tint=i.tint;
                return o;
            }
            float noiseAt(float2 p)
            {
                float3 q=frac(p.xyx*float3(.1031,.11369,.13787));
                q+=dot(q,q.yzx+19.19);
                return frac((q.x+q.y)*q.z);
            }
            float silk(float x){return sin(x)*saturate(1-.3*fwidth(x));}
            float stroke(float d,float w)
            {
                float aa=max(.0001,fwidth(d)*.62);
                return 1-smoothstep(w-aa,w+aa,abs(d));
            }
            float3 porcelain(float3 p,float u,float t,float3 base,float3 spirit,float pulse)
            {
                // Swept eye hollows and a pin of cold light under the upper lid.
                float x=abs(p.x);
                float q=(x-.094)/.071;
                float y=p.y-1.617-.033*q-.009*q*q;
                float r=saturate(1-q*q);
                float hollow=exp(-58*y*y*19-1.38*q*q);
                float edge=smoothstep(.61,.99,u)+1-smoothstep(0,.18,t);
                base*=1-.34*saturate(edge)-.13*smoothstep(.79,.99,t);
                base*=1-.74*hollow;
                float tear=stroke(x-.112-.009*sin(t*17),.002+.006*saturate(5*t-1))*
                    smoothstep(.185,.42,t)*(1-smoothstep(.52,.535,t));
                float paint=stroke(x-.136+.02*sin(6*t),.005*saturate(5*t-1.5))*smoothstep(.31,.46,t)*(1-smoothstep(.498,.53,t));
                base=lerp(base,float3(.089,.053,.082),tear);
                base=lerp(base,float3(.54,.057,.038),paint*.82);
                float slit=stroke(y,.025*r)*saturate(17*r);
                base=lerp(base,float3(.008,.009,.023),slit);
                float sigil=stroke(y-.054-.009*q,.0035*r)*saturate(12*r);
                base=lerp(base,float3(.30,.058,.04),sigil);
                float lit=stroke(y+.004,.005*r)*r;
                float iris=stroke((q+.19)+y*3,.126*saturate(1-abs(y)*47))*stroke(y,.019*r);
                float seam=exp(-u*25);
                return base+spirit*(pulse*(lit+iris+.48*seam)+.25*hollow)+float3(.58,.92,1)*iris;
            }
            fixed4 frag(Data i):SV_Target
            {
                float3 p=i.local;
                float2 uv=i.uv.xy;
                float3 n=normalize(i.normal+.00001),v=normalize(i.view);
                if(dot(v,n)<0)n=-n;
                float3 lamp=normalize(float3(.62,1.1,1.35));
                float3 sky=normalize(float3(-.71,.43,-.58));
                float diffuse=saturate(.32+.68*dot(n,lamp));
                float cool=saturate(.23+.77*dot(n,sky));
                float rim=pow(1-saturate(dot(n,v)),3);
                float spec=saturate(dot(n,normalize(lamp+v)));
                float fleck=noiseAt(floor((p.xy+.37*p.z)*452))-.5;
                float pulse=.88+.12*sin(_Rite.w*4.5)+.67*_Rite.x+.48*_Veil;
                float3 spirit=lerp(float3(.051,.89,.96),float3(1,.13,.037),_Fracture);
                float3 cold=float3(.26,.69,.93);
                float3 amber=float3(1,.71,.38);
                float3 light=float3(.39,.43,.58)+diffuse*float3(.74,.59,.47)+cold*cool*.72;
                float3 fringe=(cold*(.21+.87*cool)+amber*.16*diffuse)*rim;
                float3 c=i.tint.rgb;
                int k=(int)round(i.uv.z);
                float3 rgb;
                if(k==1)
                {
                    float3 ivory=c*(.34+.55*diffuse+.044*fleck)+cool*cold*.2+pow(spec,46)*.17;
                    rgb=porcelain(p,uv.x,uv.y,ivory*(1-.83*_Veil),spirit,pulse);
                }
                else if(k==8)rgb=c*pulse+float3(.09,.22,.2)*pulse;
                else
                {
                    if(k==0 || k==3)
                    {
                        // Woven cloud curls in the dark silk, gilt lozenges at the facings.
                        float2 q=float2(p.x+p.z*.67,p.y-p.z*.24)*63;
                        float stitch=silk(q.x+1.57*sin(q.y)) * silk(q.y+.91*sin(q.x));
                        c*=1+.134*stitch+.083*fleck+.053*silk(uv.x*209);
                        if(k==3)
                        {
                            bool crosswise=i.uv.w==2 || (i.uv.w==0 && abs(p.x)>.28);
                            float2 band=crosswise?uv.yx:uv;
                            float h=min(band.x,1-band.x);
                            float weave=abs(frac(band.y*(crosswise?32:17))-.5);
                            float gold=max(stroke(h-.089,.026),stroke(h-.166,.012));
                            gold=max(gold,.73*stroke(abs(h-.33)+weave*.32-.108,.021));
                            c=lerp(c,float3(.85,.58,.28),gold*.88);
                        }
                        rgb=c*light+fringe*.41+pow(spec,15)*.036;
                        if(k==3)rgb*=.86+.08*silk(uv.x*73+uv.y*13);
                    }
                    else if(k==2)
                    {
                        float strand=.15*silk(uv.x*84+uv.y*9)+.12*silk(uv.x*37);
                        rgb=c*light*(1+strand)+fringe*.32+pow(spec,27)*.056;
                    }
                    else if(k==4)
                    {
                        rgb=c*light*(.86+.059*fleck)+pow(spec,43)*amber*.61+fringe*.59;
                        if(i.uv.w==5)rgb+=amber*(.19+.19*_Rite.x);
                    }
                    else if(k==5)
                    {
                        rgb=c*light*(1+.22*silk(uv.x*87+uv.y*9)+.12*fleck)+fringe*.62+pow(spec,21)*.083;
                    }
                    else if(k==7)
                    {
                        float2 cell=float2((uv.x-.5)*2,frac(uv.y*8)-.5);
                        float lineKey=noiseAt(float2(floor(uv.y*8),sign(p.x)));
                        float ink=stroke(cell.x+.12*sin(uv.y*42),.067)+stroke(cell.y+(.4-lineKey)*cell.x,.048);
                        ink+=stroke(abs(cell.x)-.36,.071)*step(lineKey-.67,cell.y);
                        ink+=stroke(cell.y-.28*cell.x-.21,.039)*step(.4,lineKey);
                        float seal=stroke(max(abs(uv.x-.5),abs(uv.y-.87)*6)-.296,.053);
                        c*=1-.84*saturate(ink)*step(abs(cell.x),.55)*step(.12,uv.y)*step(uv.y,.73);
                        c=lerp(c,float3(.79,.071,.044),seal);
                        rgb=c*light*(1+.14*fleck);
                    }
                    else
                    {
                        rgb=c*light+fringe*.28+pow(spec,31)*.044;
                        if(k==6 && i.uv.w==2)rgb*=.97-.52*smoothstep(1.31,1.55,p.y);
                    }
                    rgb*=1-.69*_Veil;
                    rgb+=cold*(.15+.59*_Veil+.16*_Rite.x)*rim;
                    if(i.uv.w==3 || i.uv.w==6)
                        rgb+=spirit*(.13+.39*rim)*pow(saturate(.91-p.y),3)*pulse;
                }
                if(i.uv.w==9)
                {
                    if(_Fracture<.02)discard;
                    if(k==1)
                    {
                        float3 fire=float3(1,.136,.009);
                        float scar=exp(-190*abs(abs(p.x)-.08+.012*sin(71*p.y)))*smoothstep(1.41,1.58,p.y);
                        rgb=porcelain(p,uv.x,uv.y,float3(.15,.099,.143)*diffuse+.19*cool*cold,fire,1.6);
                        rgb+=fire*scar*.63+rim*float3(.44,.04,.013)+pow(spec,22)*.14;
                    }
                    else rgb=float3(1,.32,.043)*(1.21+.22*sin(_Rite.w*5));
                }
                if(_Fracture>.001)
                {
                    if(i.uv.w==1 && k==2)
                    {
                        float2 face=p.xy-float2(0,1.59);
                        float tear=exp(-90*abs(face.x+.009*sin(face.y*67)));
                        rgb=float3(.015,.006,.019)+float3(.92,.09,.02)*(rim*.51+tear);
                    }
                    if(i.uv.w==7 || i.uv.w==8)
                        rgb=lerp(rgb,rgb*float3(.59,.29,.28)+rim*float3(.74,.16,.035),_Fracture);
                    if(k==8)rgb=lerp(rgb,float3(1,.2,.026)*pulse,_Fracture);
                    rgb+=float3(.64,.057,.012)*_Fracture*rim;
                }
                return fixed4(rgb+_Rite.z*float3(.54,.39,.31),1);
            }
            ENDCG
        }
    }
}
