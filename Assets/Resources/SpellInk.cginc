// Unit disc motifs shared by the spell buttons and world-space seals.
float stroke(float d,float w)
{
    float aa=max(.001,fwidth(d)*.58);
    return 1-smoothstep(w,w+aa,abs(d));
}
float lotus(float2 p)
{
    float r=length(p);
    float a=atan2(p.y,p.x+.000001);
    float petals=.18+.54*pow(abs(cos(4*a)),.7);
    float inner=.13+.37*pow(abs(sin(4*a)),.72);
    float ticks=stroke(r-.845,.046)*smoothstep(.76,.95,cos(a*64));
    float knot=stroke(r-.81,.005)+stroke(r-.90,.009)+stroke(r-.19,.012);
    return saturate(ticks+knot+stroke(r-petals,.012)+.73*stroke(r-inner,.008)
        +.54*stroke(r-petals*.89,.006)+stroke(r-.953,.003));
}
float seal(float2 q)
{
    float2 p=abs(q);
    float frame=stroke(max(p.x,p.y)-.86,.04);
    float spine=stroke(p.x,.052)*step(p.y,.72);
    float bar=stroke(q.y-.47,.041)*step(p.x,.61)+stroke(q.y-.27,.035)*step(p.x,.38);
    float curls=stroke(p.x-.46-.16*sin(q.y*8),.054)*step(-.56,q.y)*step(q.y,.16);
    float tipMark=stroke(p.x*.53-q.y-.69,.048)*step(p.x,.49);
    return saturate(frame+spine+bar+curls+tipMark);
}
