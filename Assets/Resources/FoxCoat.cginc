#ifndef GYH_FOX_COAT
#define GYH_FOX_COAT
float _Clock, _Run;
sampler2D _Grain;
float3 windPlume(float3 p,float t)
{
    float pace=_Clock*1.79+_Run*.62;
    float wave=sin(t*5-pace)+.36*sin(t*8-_Clock*3.29);
    p.x+=wave*t*t*.062;
    p.y+=t*t*(.031*sin(_Clock*2.1-5*t)-_Run*.14);
    p.z+=.036*t*t*sin(_Clock*2.2-3*t);
    return p;
}
float3 plumeDye(float band,float tip)
{
    float3 snow=lerp(float3(.242,.281,.43),float3(.814,.807,.855),smoothstep(.01,.52,band));
    float3 c=lerp(snow,float3(.093,.365,.584),smoothstep(.48,.77,band));
    c=lerp(c,float3(.067,.714,.756),smoothstep(.68,.908,band));
    return lerp(c,float3(.61,1.09,1.07),smoothstep(.887,1,tip));
}
#endif
