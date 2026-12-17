"""Blender source for the night ferryman. Unity coordinates in metres, +Z forward.
Run with the project's bpy environment. --export-only preserves the .blend file.
"""
from pathlib import Path
from math import sin,cos,pi,exp,sqrt,atan2
import bpy, sys, struct
from mathutils import Vector as V

root=Path(__file__).resolve().parents[1]
blend=root/'art/guide/Ferryman.blend'
asset=root/'Assets/Resources/Ferryman.bytes'
tau=2*pi
X,Y,Z=V((1,0,0)),V((0,1,0)),V((0,0,1))
def sat(x):return min(1,max(0,x))
def ease(x):
    x=sat(x)
    return x*x*(3-2*x)
def bell(x):return exp(-x*x)
def radial(t):return X*sin(t)+Z*cos(t)
def v3(p):return V(p)
def curve(points,t):
    a=list(map(V,points))
    while len(a)>1:a=[p.lerp(q,t) for p,q in zip(a,a[1:])]
    return a[0]
# Slot, pigment. Indigo lineage, moonlit silk, white jade, dark metal.
palette=[
 ('Moon damask',0xc6d8e3),('Deep lining',0x335675),('Black horsehair',0x162335),
 ('Silver wire',0x98bbcf),('Aged brass',0xc5944d),('Blue jade',0x188299),
 ('Ash skin',0x998484),('Raven hair',0x141725),('Spirit eye',0xa4ffff),
 ('Old timber',0x704432),('Lampblack',0x0c1221),('Foam',0x75e5ff),
 ('Pale undercoat',0x849eb6),('Crimson thread',0x912f39),('Lips',0x744752),
 ('Gat mesh',0x152238),('Lost silk',0xb7e5ff),('Mother of pearl',0xdef7ff),
 ('Bone',0x716877),('Soot',0x292334),('Keeper portrait',0xb98b77),('Chin whisker',0x241d21),('Under jaw',0x473d40)]
def group(name):
    global part,verts,faces,kinds,coords,rig
    part=name
    verts=[]; faces=[]; kinds=[]; coords=[]; rig=[]
def finish():
    mesh=bpy.data.meshes.new(part)
    mesh.from_pydata([(x,-z,y) for x,y,z in verts],[],faces)
    ob=bpy.data.objects.new(part,mesh)
    bpy.context.collection.objects.link(ob)
    for name,col in palette:mesh.materials.append(bpy.data.materials[name])
    uv=mesh.uv_layers.new(name='Pattern')
    for face,k in zip(mesh.polygons,kinds):
        face.material_index=k
        face.use_smooth=True
        for j in face.loop_indices:uv.data[j].uv=coords[mesh.loops[j].vertex_index]
    for index,name in enumerate(('Motion','Influence','Flutter')):
        field=mesh.attributes.new(name,'FLOAT','POINT')
        field.data.foreach_set('value',[p[index] for p in rig])
    mesh.update()
def patch(k,n,m,fn,motion=0,w=1.,wind=0.,closed=False):
    start=len(verts)
    for j in range(m+1):
        v=j/m
        for i in range(n+1):
            u=i/n
            verts.append(V(fn(u,v)))
            coords.append((u,v))
            rig.append((motion,w(u,v) if callable(w) else w,wind(u,v) if callable(wind) else wind))
            if i and j:
                d=len(verts)-1
                faces.append((d-n-2,d-n-1,d,d-1))
                kinds.append(k)
def bead(p,r,k,n=10,m=6,**kw):
    p=V(p)
    a,b,c=(r,r,r) if type(r) in (int,float) else r
    def sample(u,v):
        f=(v-.5)*(pi-.001)
        return p+V((a*cos(f)*sin(tau*u),b*sin(f),c*cos(f)*cos(tau*u)))
    patch(k,n,m,sample,**kw)
def tube(pts,r,k,n=7,**kw):
    pts=list(map(V,pts))
    def axis(i):return (pts[min(len(pts)-1,i+1)]-pts[max(0,i-1)]).normalized()
    d=axis(0)
    a=d.cross(Y if abs(d.y)<.95 else Z).normalized()
    basis=[]
    for j in range(len(pts)):
        d=axis(j)
        b=d.cross(a).normalized()
        a=b.cross(d).normalized()
        basis.append((a,b))
    def path(u,v):
        j=round(v*(len(pts)-1))
        a,b=basis[j]
        return pts[j]+(a*cos(u*tau)+b*sin(u*tau))*(r(v) if callable(r) else r)
    patch(k,n,len(pts)-1,path,**kw)
def ring(y,rx,rz,r,k,z=0,n=56,**kw):
    tube([(rx*sin(tau*i/n),y,z+rz*cos(tau*i/n)) for i in range(n+1)],r,k,6,**kw)
def strand(pts,r,k,steps=15,**kw):
    tube([curve(pts,j/steps) for j in range(steps+1)],r,k,6,**kw)
def profile(keys,y):
    i=0
    while i+2<len(keys) and keys[i+1][0]<y:i+=1
    a,b,c,d=keys[max(0,i-1)],keys[i],keys[i+1],keys[min(len(keys)-1,i+2)]
    h=c[0]-b[0]
    t=sat((y-b[0])/h)
    return tuple(b[j]+(c[j]-b[j])*ease(t)+t*(1-t)*h*((1-t)*(c[j]-a[j])/(c[0]-a[0])-t*(d[j]-b[j])/(d[0]-b[0])) for j in range(1,len(b)))
def portrait():
    group('01  The keeper • face')
    # Jaw, zygoma, temples, brow and cranial vault. Features are sculpted in depth.
    skull=[(1.989,.015,.111,.066),(2.006,.057,.125,.105),(2.036,.093,.13,.125),
        (2.078,.113,.126,.141),(2.135,.13,.126,.15),(2.176,.134,.121,.157),
        (2.213,.13,.129,.165),(2.29,.135,.131,.169),(2.354,.112,.089,.147),
        (2.394,.054,.035,.09),(2.402,.003,-.013,.02)]
    def relief(x,y):
        a=abs(x)
        return (.026*bell(x/.021)*bell((y-2.146)/.076)+.033*bell(x/.023)*bell((y-2.109)/.022)
          +.012*bell((a-.023)/.01)*bell((y-2.103)/.012)-.013*bell((a-.057)/.039)*bell((y-2.179)/.021)+.007*bell((a-.056)/.024)*bell((y-2.173)/.009)
          +.013*bell((a-.051)/.046)*bell((y-2.202-.18*a)/.018)
          +.01*bell((a-.085)/.038)*bell((y-2.136)/.023)+.009*bell(x/.046)*bell((y-2.067)/.019)
          -.006*bell(x/.04)*bell((y-2.037)/.009)+.005*bell(x/.031)*bell((y-2.057)/.005)-.002*bell(x/.033)*bell((y-2.063)/.002))
    def face(u,v):
        a=(u-.5)*tau
        a-=.52*sin(a)
        y=1.989+.413*v
        r,f,b=profile(skull,y)
        x=r*sin(a)
        return x,y,(f if cos(a)>0 else b)*cos(a)+relief(x,y)*ease(cos(a)*2)
    patch(20,124,109,face)
    bead((0,1.968,-.019),(.093,.167,.085),22,24,12)
    # The tied hair lies against the nape. Fine flyaways escape at the temples.
    def mane(u,v):
        t=(u-.5)*3.74
        spread=.141+.038*v+.004*sin(26*t+v*3)
        return V((spread*sin(t),2.334-.475*v,-.029-spread*cos(t)-.123*v*v))
    patch(7,84,22,mane,3,wind=lambda u,v:v*v*.12)
    for s in (-1,1):
        bead((s*.13,2.14,-.019),(.023,.05,.029),6,14,8)
        # Long side locks and whiskers framing the lower face.
        for j in range(32):
            f=j/31
            path=[(s*.094,2.325,.089),(s*(.145+.016*f),2.182,.064-.085*f),
                  (s*(.119+.02*f+.007*sin(j)),2.018,.039-.13*f),(s*(.13+.027*f+.009*sin(j)),1.828+.052*sin(j*4),.115-.24*f)]
            strand(path,lambda v:.0003+(.001+.002*sin(j)**2)*(1-v**3),7 if j%3 else 10,motion=3,wind=lambda u,v:v*v*.22)
    # The moustache and upper beard follow the skin projection. Individual
    # whiskers emerge from the dark underside of the chin rather than the lip.
    for j in range(106):
        f=j/105-.5
        a=abs(f)
        seed=2.9387*j
        x=.102*f
        z=.108-.077*a-.018*sin(seed)**2
        strand([(x,2.032+.017*a+.009*cos(seed*3),z),(x*.97,1.992,.14-.083*a),
                (x*.66+.005*sin(seed),1.976,.144-.088*a),
                (.004+x*.41+.005*sin(seed*4),1.916+.108*a+.011*sin(seed),.151-.099*a+.006*sin(seed))],
                lambda v:.00016+(.0011+.0005*cos(seed)**2)*(1-v)**1.71,21,9,
                motion=3,wind=lambda u,v:.074*v*v)
    finish()
def hat():
    group('02  Black gat • split bamboo and silver')
    def brim(t,r):
        return V((sin(t)*r,2.312-.173*r-.077*r*cos(t)+.048*r*sin(t)+.047*r*r,cos(t)*r-.009))
    patch(15,104,8,lambda u,v:brim(u*tau,.152+v*.531))
    for j in range(56):
        t=tau*j/56
        tube([brim(t,r) for r in (.149,.38,.532,.683)],.0022 if j%7==0 else .001,3 if j%7==0 else 2,4)
    for r,w,k in ((.684,.006,2),(.681,.0029,3),(.672,.0017,4),(.655,.0012,3),(.193,.006,4)):
        tube([brim(tau*i/96,r)+Y*(.005 if k==3 else 0) for i in range(97)],w,k,6)
    patch(2,72,4,lambda u,v:brim(u*tau,.182).lerp(V((0,2.317,-.01))+radial(tau*u)*.189,v))
    patch(2,60,10,lambda u,v:V((0,2.29+.375*v,-.01-.012*v))+radial(tau*u)*(.187-.048*v+.009*sin(v*pi)))
    bead((0,2.666,-.022),(.139,.014,.139),2,48,5)
    for h,r,k,w in ((2.309,.19,2,.012),(2.327,.184,4,.003),(2.35,.183,3,.002),(2.663,.14,3,.004)):
        ring(h,r,r,w,k,-.01-(h-2.29)*.032)
    for j in range(-2,3):
        bead((.034*j,2.334,.175-.003*j*j),.023 if not j else .011,5 if not j else 4,10,6)
    finish()
    group('03  Moonstone strings • gatkkeun')
    for j in range(22):
        a=(j+.5)*tau/22
        if cos(a)>.62:continue
        anchor=brim(a,.675)
        length=.34+.139*cos(4*a)**2+.058*sin(7*a)
        def point(v):return anchor-Y*(length*v)+radial(a)*(.024*v*v)
        tube([point(i/6) for i in range(7)],.0022,3,4,motion=4,w=lambda u,v:v)
        for f,m,r in ((.02,4,.009),(.13,5,.007),(.66,3,.006),(.89,4,.007),(.94,5,.01),(1,17,.014)):
            bead(point(f), (r,r*1.55,r),m,7,4,motion=4,w=f)
    for s in (-1,1):
        for j in range(32):
            f=j/31
            p=curve([(s*.155,2.285,.036),(s*.19,2.071,.141),(s*.035,1.714,.29),(0,1.67,.277)],f)
            bead(p,.0105 if j%5 else .013,5 if j%5 else 4,7,5)
    finish()

def robes():
    group('04  Moonlit dopo • skirts and lining')
    # Different lengths, pleat widths and torn edges for each overlapping panel.
    for layer in range(3):
        def skirt(u,v):
            t=tau*(u-.5)+(.25*layer+.16*sin(2*tau*u))*v
            shreds=(.088*sin(11*t+layer)+.041*sin(23*t)+.029*cos(43*t+layer)+.038*sin(t*6))*(.2+layer*.42)
            y=1.423-(1.27-.137*layer)*v+v**4*(shreds+.075*cos(t*3)+.074*layer*sin(t+.92))
            fold=.056*cos(11*t+2*v)+.019*sin(19*t-3*v)+.014*sin(28*t)
            r=.225+.013*layer+(.185+.105*layer)*v**1.43+(.011+.87*v)*fold
            return V((r*sin(t)+(-.12-.103*layer)*v**3,y,r*.86*cos(t)-.24*v**2))
        patch([1,12,0][layer],160,22,skirt,3,wind=lambda u,v:v**2)
    finish()
    group('05  Crossed lapels • cloud sash')
    def torso(t,y,add=0):
        rx,rz=profile([(1.31,.232,.168),(1.44,.228,.172),(1.59,.278,.206),(1.804,.347,.208),(1.894,.333,.176),(1.975,.127,.116)],y)
        relief=(.012*sin(t*17+y*8)+.007*sin(t*29+y*5))*(1-ease((y-1.72)/.26))
        return V((sin(t)*(rx+relief+add),y,cos(t)*(rz+relief+add)))
    patch(0,88,26,lambda u,v:torso((u-.5)*tau,1.31+.665*v))
    # Dark inner collar and overlapping breast panels.
    patch(1,52,14,lambda u,v:torso(1.73*(u-.5)*v,1.711+.264*v,.009))
    patch(1,52,9,lambda u,v:V((0,1.954+.048*v,0))+radial(u*tau)*(.132-.019*v))
    ring(1.999,.115,.115,.005,10)
    for k in range(2):
        strand([((1-2*k)*.11,2,.052),(0,1.89,.205),((2*k-1)*.096,1.777,.212)],.017,1,18)
    for s in (-1,1):
        def lapel(u,v):
            y=1.985-.564*v
            t=s*(1.12*(1-v)**2-.45*v+.24*(u-.5)*1.65)
            return torso(t,min(y,1.975),(.014 if s==1 else .019)+.007*cos((u-.5)*pi))+Y*max(0,y-1.975)
        patch(1,7,36,lapel)
        for h,k,r in ((.03,3,.004),(.93,10,.007),(.77,5,.003)):
            tube([lapel(h,i/32)+Z*.006 for i in range(33)],r,k)
    patch(1,64,10,lambda u,v:V((0,1.307+.152*v+.027*sin(u*tau),0))+V((.28*sin(u*tau),0,.222*cos(u*tau)))*(1-.073*sin(v*pi)))
    for j in range(6):
        ring(1.314+.025*j,.276,.218,.007,5 if j%3 else 3)
    for s in (-1,1):
        for h in range(2):
            tube([V((s*(.041+.108*sin(tau*i/40)),1.382+.031*sin(tau*i/20)+.047*sin(tau*i/40)*s,.235+.017*cos(tau*i/40)+.009*h)) for i in range(41)],.009,5 if h else 4)
        strand([(s*.038,1.356,.254),(s*.046,1.25,.339),(s*.19,1.07,.362),(s*.12,.842,.421)],lambda v:.017-.007*v,1,18,motion=3,wind=lambda u,v:v*v*.3)
    for z,r,k in ((.254,.084,4),(.27,.069,10),(.295,.052,5),(.323,.023,17)):
        bead((0,1.39,z),(r,r,.031),k,18,10)
    for j in range(8):
        t=j*pi/4
        bead((.064*cos(t),1.39+.064*sin(t),.303),.009,3)
    finish()
    group('06  Undertow • trailing silk')
    for j in range(15):
        s=-1 if j in (0,3,6,9,11,12,13,14) else 1
        seed=2.4*j
        def pennant(u,v):
            x=s*(.15+(.54+.22*cos(seed))*v+.118*sin(9*v+seed)*v)-.54*v*v
            y=(1.28+.21*cos(seed))-(.52+.42*sin(seed))*v+.144*sin(7*v+seed)*v
            z=-.174-(.642+.31*sin(seed))*v+.198*cos(9*v+seed)*v
            if j>=13:
                x=-.189-(1.01+.17*(j-13))*v+.095*sin(v*8)*v
                y=1.357-.56*v+.224*sin(v*7.2+seed)*v
                z=.221-.19*v+(.16 if j==13 else -.08)*sin(v*5)
            edge=(u-.5)*(.109+.16*sin(v*pi))*(1-v**4)
            return V((x,y,z))+V((.22,cos(7*v+seed),sin(7*v+seed)))*edge
        patch(16 if j%4 else 12,6,28,pennant,3,wind=lambda u,v:v)
    finish()
def sleeves():
    for s in (-1,1):
        group('07  Oarsman • gripping hand' if s>0 else '08  Beckoning hand')
        motion=1 if s>0 else 2
        sh=V((s*.298,1.836,0))
        hand=V((.618,1.382,.49)) if s>0 else V((-.743,1.488,.357))
        elbow=V((s*.559,1.406,.063))
        wrist=hand-(hand-elbow).normalized()*.126
        d=(wrist-elbow).normalized()
        # The wide hanging sleeve is continuous from the shoulder to the embroidered cuff.
        def sleeve(u,v):
            t=tau*u
            center=curve([sh-X*(s*.126),sh+X*(s*.17)-Y*.066,elbow-Y*.14,wrist],v)
            across=V((cos(v*1.22),0,-s*sin((1-v)*1.23+.24)))
            r=.101+.059*sin(v*pi)+.046*v+.019*cos(9*t+v*7)+.007*sin(17*t+v*4)
            hanging=(.286+.093*cos(t*4+v))*v**1.6*max(0,-cos(t))**1.6
            return center+across*(sin(t)*r)+Y*(cos(t)*r-hanging)+Z*(.061*v*cos(t)-hanging*.36)
        sw=lambda u,v:ease(v*2.14)
        patch(0,52,32,sleeve,motion,sw,lambda u,v:v**2*max(0,-cos(u*tau))*.35)
        patch(1,52,8,lambda u,v:sleeve(u,1).lerp(wrist-d*.226,v),motion,1,lambda u,v:(1-v)*max(0,-cos(u*tau))*.35)
        tube([wrist-d*.154,wrist,hand],lambda v:.071-.018*v,18,14,motion=motion)
        if s==1:
            shaft=V((.57,-.798,.387)).normalized()
            across=shaft.cross(Z).normalized()
            bead(hand-Z*.023,(.082,.09,.063),6,18,10,motion=motion)
            for i in range(4):
                c=hand+shaft*((i-1.5)*.031)
                strand([c-across*.049-Z*.027,c-across*.086+Z*.072,c+across*.067+Z*.084,c+across*.042],lambda v:.017-.003*v,6,9,motion=motion)
            strand([hand-shaft*.057+across*.011,hand+across*.085+Z*.084,hand+shaft*.03+Z*.057],.021,6,8,motion=motion)
            def point(f):return hand+shaft*f
            tube([point(-.558),point(.125),point(1.26)],.028,9,14,motion=motion)
            for a in (-.558,-.505,-.25,-.225,.15,.193,.91,1.15,1.19):
                tube([point(a),point(a+.024)],.036,4,14,motion=motion)
            for i in range(24):
                tube([point(-.22+.015*i),point(-.21+.015*i)],.031,10 if i%4 else 5,10,motion=motion)
            bead(point(-.576),.043,5,motion=motion)
            def paddle(u,v):
                width=.034+.078*ease(v*1.4)-.027*ease((v-.83)*6)
                return point(1.18+.535*v)+across*width*sin(tau*u)+shaft.cross(across)*.026*cos(tau*u)
            patch(9,20,16,paddle,motion)
            for a,b,k in ((.05,.084,4),(.74,.77,4),(.91,.99,5)):
                patch(k,20,4,lambda u,v:paddle(u,a+(b-a)*v)+across*.004*sin(tau*u)+shaft.cross(across)*.004*cos(tau*u),motion)
            for sign in (-1,1):
                tube([paddle(.25 if sign>0 else .75,j/16) for j in range(17)],.006,11,6,motion=motion)
        else:
            bead(hand,(.08,.043,.086),6,16,10,motion=motion)
            for i in range(5):
                thumb=i==4
                z=.031*(i-1.5)
                p=hand+V((-.041,0,z))
                tip=p+V((-.136+.019*abs(1.6-i) if not thumb else -.046,.037+.036*sin(4*i) if not thumb else .065,z*.66))
                strand([p,p-X*.083-Y*.021,tip-Y*.049,tip],lambda v:(.023 if thumb else .018)*(1-.34*v),6,9,motion=motion)
                bead(tip,.012,18,7,4,motion=motion)
        finish()

def export():
    streams=[[],[]]; records=[]
    for ob in sorted(bpy.context.scene.objects,key=lambda p:p.name):
        if ob.type!='MESH':continue
        mesh=ob.data
        mesh.calc_loop_triangles()
        roles=[mesh.attributes[n] for n in ('Motion','Influence','Flutter')]
        uv=mesh.uv_layers['Pattern']
        mapping={}
        for tri in mesh.loop_triangles:
            k=tri.material_index
            target=streams[1 if k in (15,16) else 0]
            for loop in tri.loops:
                idx=mesh.loops[loop].vertex_index
                u,v=uv.data[loop].uv
                key=(idx,k,u,v)
                if key not in mapping:
                    vert=mesh.vertices[idx]
                    x,z,y=vert.co; a,c,b=vert.normal
                    mat=mesh.materials[k]
                    mapping[key]=len(records)
                    records.append((x,y,-z,a,b,-c,u,v,k,*(r.data[idx].value for r in roles),*mat.diffuse_color[:3]))
                target.append(mapping[key])
    with asset.open('wb') as f:
        f.write(struct.pack('<4sIII',b'FM01',len(records),len(streams[0]),len(streams[1])))
        for row in records:f.write(struct.pack('<15f',*row))
        for ids in streams:f.write(struct.pack('<%di'%len(ids),*ids))
    print('Ferryman',len(records),'vertices',sum(map(len,streams))//3,'triangles')

if __name__=='__main__':
    if '--export-only' in sys.argv:
        bpy.ops.wm.open_mainfile(filepath=str(blend))
    else:
        bpy.ops.wm.read_factory_settings(use_empty=True)
        bpy.context.preferences.filepaths.save_version=0
        for name,col in palette:
            mat=bpy.data.materials.new(name)
            mat.diffuse_color=(*[((col>>i)&255)/255 for i in (16,8,0)],1)
        portrait();hat();robes();sleeves()
        for screen in bpy.data.screens:
            for area in screen.areas:
                if area.type=='VIEW_3D':
                    space=area.spaces.active
                    space.region_3d.view_location=(0,0,1.36)
                    space.region_3d.view_distance=4.3
                    space.region_3d.view_rotation=(.70710678,.70710678,0,0)
                    space.shading.color_type='MATERIAL'
        bpy.ops.wm.save_as_mainfile(filepath=str(blend),compress=True)
    export()
