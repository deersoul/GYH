Shader "GYH/InnkeeperSilk"
{
    Properties { _Silks ("Embroidery", 2D)="white"{} }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        Pass
        {
            Cull Off
            Blend One OneMinusSrcAlpha
            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"
            sampler2D _Silks;
            float _Resident, _MirrorPass, _Sister, _Willow, _Spirit, _SpiritTime;
            float4 _FabricMotion[192];
            struct App { float4 p:POSITION;float3 n:NORMAL;float3 uv:TEXCOORD0;float4 cloth:TEXCOORD1; };
            struct Data { float4 pos:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float3 uv:TEXCOORD2; };
            Data vert(App i)
            {
                Data o;
                o.n=UnityObjectToWorldNormal(i.n);
                o.p=mul(unity_ObjectToWorld,i.p).xyz;
                if(i.uv.z==9)
                {
                    float3 centre=_FabricMotion[(int)i.cloth.x].xyz;
                    float3 axis=normalize(_FabricMotion[(int)i.cloth.z].xyz-_FabricMotion[(int)i.cloth.y].xyz);
                    float3 right=normalize(cross(float3(0,0,1),axis));
                    float3 radial=right*i.p.x+cross(axis,right)*i.p.z;
                    o.p=mul(unity_ObjectToWorld,float4(centre+radial,1)).xyz;
                    o.n=UnityObjectToWorldNormal(normalize(radial));
                }
                else if(i.cloth.x>0)
                {
                    int a=(int)i.cloth.x,b=(int)i.cloth.y;
                    float3 lo=lerp(_FabricMotion[a].xyz,_FabricMotion[b].xyz,i.cloth.z);
                    float3 hi=lerp(_FabricMotion[a+1].xyz,_FabricMotion[b+1].xyz,i.cloth.z);
                    o.p+=lerp(lo,hi,i.cloth.w);
                }
                if(_Spirit>0)
                {
                    float skirt=1-smoothstep(.07,1.22,o.p.y);
                    o.p.x+=skirt*skirt*(.16+.106*sin(4*o.p.y+_SpiritTime*1.7));
                    o.p.z+=skirt*.093*sin(_SpiritTime+o.p.y*3);
                }
                float3 p=o.p;
                if(_MirrorPass>.5)p.y=-p.y;
                o.pos=UnityWorldToClipPos(p);
                o.uv=i.uv;
                return o;
            }
            float4 frag(Data i):SV_Target
            {
                float3 view=normalize(_WorldSpaceCameraPos-i.p);
                float3 normal=normalize(i.n);
                float3 n=dot(normal,view)<0?-normal:normal;
                float3 key=normalize(float3(.64,.73,-.39));
                float3 warm=normalize(float3(-.41,.61,-.7));
                float rim=pow(saturate(1-dot(n,view)),2);
                float gloss=pow(saturate(dot(n,normalize(key+view))),20);
                float3 light=float3(.48,.49,.57)+float3(.48,.43,.38)*saturate(dot(n,key))
                    +float3(.31,.2,.11)*saturate(dot(n,warm));
                float3 spec=(.07*gloss+.12*rim)*float3(1,.83,.6);
                int kind=(int)round(i.uv.z);
                float2 uv=i.uv.xy;
                float2 tile=float2(1-abs(2*frac(uv.x*.5)-1),uv.y);
                float2 quadrant=kind==1 || kind==5?float2(.5,0):kind==2?float2(0,.5):float2(0,0);
                if(kind==1)tile.x=.076+.848*tile.x;
                float3 silk=tex2D(_Silks,.008+.484*tile+quadrant).rgb;
                float3 base=silk;
                if(kind==0)
                {
                    float thread=smoothstep(.25,.62,silk.r);
                    base=lerp(float3(.072,.17,.15)+silk.g*float3(.54,1.24,.94),silk*float3(.95,.94,.86),thread);
                }
                if(kind==1)base=float3(.122,.048,.052)+silk*float3(.81,1.42,1.15);
                if(_Sister>.5 && kind==0)base=float3(.09,.16,.34)+silk.g*float3(.38,.68,1.25);
                if(_Sister>.5 && kind==1)base=float3(.34,.145,.052)+silk.r*float3(1.31,1.02,.61);
                if(_Willow>.5)
                {
                    if(kind==0)base=_Willow<1.5?float3(.085,.3,.24)+silk.g*float3(.69,1.37,1.14):
                        float3(.38,.061,.11)+silk.g*float3(1.45,.56,.36);
                    if(kind==1)base=_Willow<1.5?float3(.123,.076,.21)+silk.r*float3(.84,.72,1.33):
                        float3(.08,.148,.24)+silk.r*float3(.47,.92,1.09);
                    if(kind==5)base=silk;
                }
                if(_Willow>2.5)
                {
                    if(kind==0)base=float3(.24,.027,.056)+silk.g*float3(1.26,.23,.22);
                    if(kind==1)base=float3(.052,.028,.074)+silk.r*float3(.58,.13,.19);
                }
                if(kind==2)base=silk*float3(1.08,1.11,1.14);
                if(kind==3)base=silk*float3(1.23,1.31,1.28);
                if(kind==4)base=float3(.88,.59,.226)+.36*gloss;
                if(kind==5)base=silk*float3(1.25,1.08,.96)+float3(.11,.042,.02);
                if(kind==6 || kind==7 || kind==10)
                {
                    float facing=saturate(dot(n,normalize(float3(.26,.75,.54)))*.46+.54);
                    float warmth=smoothstep(.62,.94,uv.y);
                    base=kind!=7?lerp(float3(.93,.701,.55),float3(.92,.61,.49),warmth):
                        lerp(float3(.918,.664,.58),float3(1,.839,.714),smoothstep(.66,1,uv.y));
                    light=.35*light+.245+.43*facing;
                    if(kind==10)
                    {
                        float crease=min(abs(uv.y-.46),abs(uv.y-.715));
                        base*=1-.045*(1-smoothstep(.001,.022,crease));
                    }
                    spec=float3(1,.87,.79)*(.024*rim+(kind==7?.105:.031)*gloss);
                }
                if(_Resident>.5 && (kind==0 || kind==1 || kind==3 || kind==5))
                {
                    int id=(int)_Resident;
                    float3 jacket=id==1?float3(.33,.56,.68):id==2?float3(.86,.43,.23):
                        id==3?float3(.31,.71,.59):id==4?float3(.61,.43,.28):
                        id==5?float3(.59,.41,.71):float3(.99,.72,.29);
                    float3 skirt=id==1?float3(.24,.32,.42):id==2?float3(.48,.12,.19):
                        id==3?float3(.075,.29,.33):id==4?float3(.29,.22,.24):
                        id==5?float3(.29,.13,.32):float3(.75,.11,.23);
                    if(id==7){jacket=float3(.91,.86,.77);skirt=float3(.32,.69,.59);}
                    float3 thread=kind==0?jacket:kind==1?skirt:kind==3?skirt*.67:
                        id==1 || id==4?float3(.135,.11,.128):float3(.67,.16,.13);
                    base=thread*(.79+1.09*silk.g)+float3(.075,.052,.038)*silk.r;
                    light+=float3(.118,.106,.077);
                    spec*=.39;
                }
                if(kind==9)
                {
                    float thread=frac(uv.x*.618034);
                    base=lerp(float3(.025,.183,.185),float3(.125,.536,.469),thread);
                    if(uv.x==3 || uv.x==11)base=float3(.64,.38,.119);
                    float band=1-smoothstep(.006,.014,abs(uv.y-.089));
                    base=lerp(base,float3(.94,.62,.23),band);
                    spec+=float3(.146,.138,.104)*pow(saturate(dot(n,normalize(view+key))),7);
                    base*=.72+.28*smoothstep(.02,.31,uv.y);
                }
                if(kind==8)base=float3(.126,.638,.534)+.44*gloss;
                if(_Spirit>0)
                {
                    float y=i.p.y;
                    float wave=.095*sin(uv.x*22+_SpiritTime)+.046*sin(uv.x*43-2*_SpiritTime);
                    float mist=1-smoothstep(.16,.94,y+wave);
                    float alpha=_Spirit*(1-mist*.99);
                    clip(alpha-.018);
                    float3 pearl=float3(.56,.85,.98),indigo=float3(.027,.108,.233);
                    float3 hue=pearl*(.63+.58*silk.g);
                    if(_Resident>6.5){pearl=float3(.95,.92,.81);indigo=float3(.084,.37,.36);hue=pearl*(.64+.58*silk.g);}
                    if(kind==1)hue=lerp(indigo,pearl,saturate(silk.r*.87+mist*.86));
                    if(kind==2)hue=float3(.8,.91,.96);
                    if(kind==6 || kind==7 || kind==10)hue=float3(.57,.71,.82);
                    if(kind==3 || kind==5 || kind==9)hue=indigo+silk*float3(.22,.49,.52);
                    if(kind==4 || kind==8)hue=float3(1.37,.94,.52)+gloss;
                    float3 glow=float3(.12,.88,1.17)*(.52*rim+mist+.19*gloss);
                    if(_Resident>6.5)
                    {
                        glow=lerp(float3(.95,.71,.37),float3(.25,.79,.85),mist)*(.52*rim+mist+.23*gloss);
                        if(kind==3 || kind==5)hue=lerp(hue,float3(.77,.48,.2),.33);
                        if(kind==1)hue*=.84+.16*cos(uv.x*63+sin(uv.y*6));
                    }
                    return float4((hue*(light+.06)+glow*.79)*alpha,alpha);
                }
                float occlusion=.71+.29*smoothstep(.03,.66,i.p.y);
                return float4((base*light+spec)*occlusion,1);
            }
            ENDCG
        }
    }
}