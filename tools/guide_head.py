"""Build the editable Guide head in Blender. Run with bpy or blender -b -P.
Dimensions below are millimetres, Y up, positive Z toward the viewer.
The .blend is Z up and metre scale. Export reads actual Blender mesh data.
"""
from pathlib import Path
from math import sin, cos, pi, exp, sqrt, atan2, asin
import struct
import sys
import bpy
from mathutils import Vector

root = Path(__file__).resolve().parents[1]
blend = root / 'art/guide/Guide.blend'
resource = root / 'Assets/Resources/GuideHead.bytes'
source = root / 'Assets/Resources/GuideWebtoon.png'
keys = ('HalfBlink','Blink','Focus','Smile','Wince')

def sat(t):
    return max(0.,min(1.,t))

def smooth(t):
    t=sat(t)
    return t*t*(3-2*t)

def mix(a,b,t):
    return a+t*(b-a)

def bell(x,y=0):
    return exp(-x*x-y*y)

def to_blender(p):
    return (p[0]*.001,-p[2]*.001,p[1]*.001)

def to_unity(v):
    return (v.x,v.z,-v.y)

def setup():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.context.preferences.filepaths.save_version=0
    bpy.context.scene.unit_settings.system='METRIC'
    ref=bpy.data.images.load(str(source))
    ref.pack()
    ref.use_fake_user=True
    for i,(name,c) in enumerate([
        ('Porcelain',(1,.64,.51)),('Sclera',(1,.93,.88)),('Chestnut',(.22,.064,.018)),
        ('Ink',(.025,.007,.009)),('Crease',(.51,.194,.147)),('Helix',(.94,.5,.41)),
        ('Raven',(.017,.011,.023)),('Flyaway',(.033,.018,.027)),('Vermilion',(.28,.04,.033)),
        ('Pupil',(.016,.003,.006)),('Fringe',(.026,.014,.036))]):
        mat=bpy.data.materials.new(name)
        mat.diffuse_color=(*c,1)
        mat['slot']=i
        if i==0:
            mat.use_nodes=True
            nodes=mat.node_tree.nodes
            tex=nodes.new("ShaderNodeTexImage")
            tex.image=ref
            tex.location=(-550,310)
            tex.label='Packed colour reference / see GuideHead.shader for in-game eye mask'
            # In Blender the lids use plain skin in place of the painted eyes.
            uv=nodes.new('ShaderNodeTexCoord')
            sep=nodes.new('ShaderNodeSeparateXYZ')
            links=mat.node_tree.links
            links.new(uv.outputs['UV'],sep.inputs[0])
            def math_node(op,a,b):
                n=nodes.new('ShaderNodeMath')
                n.operation=op
                links.new(a,n.inputs[0])
                if isinstance(b,float): n.inputs[1].default_value=b
                else: links.new(b,n.inputs[1])
                return n.outputs[0]
            y=sep.outputs[1]
            inside=math_node('MULTIPLY',math_node('GREATER_THAN',y,.518),math_node('LESS_THAN',y,.665))
            node=nodes.new('ShaderNodeMixRGB')
            node.inputs[2].default_value=(1,.653,.54,1)
            links.new(inside,node.inputs[0])
            links.new(tex.outputs[0],node.inputs[1])
            links.new(node.outputs[0],nodes.get('Principled BSDF').inputs['Base Color'])

names=['Porcelain','Sclera','Chestnut','Ink','Crease','Helix','Raven','Flyaway','Vermilion','Pupil','Fringe']

def soha_contour(x,y,z):
    # Preserve the eye socket, mouth, and collar attachments on every shape key.
    lateral=smooth((abs(x)-22)/42)
    jaw=smooth((-y-5)/54)*(1-smooth((-y-72)/39))
    x*=1-.085*jaw*lateral*smooth((z+62)/60)
    y-=2.1*bell(x/33,(y+101)/13)*smooth((z-46)/24)
    return x,y,z

def part(name,slot,verts,faces,uv,shapes=None):
    if slot==0 and resource.stem=='GuideHead':
        verts=[soha_contour(*p) for p in verts]
        if shapes:
            shapes={key:[soha_contour(*p) for p in ps] for key,ps in shapes.items()}
    mesh=bpy.data.meshes.new(name)
    mesh.from_pydata([to_blender(v) for v in verts],[],faces)
    mesh.update()
    assert not mesh.validate(), name
    mesh.materials.append(bpy.data.materials[names[slot]])
    layer=mesh.uv_layers.new(name='Colour')
    for loop in mesh.loops:
        layer.data[loop.index].uv=uv[loop.vertex_index]
    for poly in mesh.polygons:
        poly.use_smooth=True
    ob=bpy.data.objects.new(name,mesh)
    bpy.context.collection.objects.link(ob)
    if shapes:
        ob.shape_key_add(name='Basis')
        for key,points in shapes.items():
            k=ob.shape_key_add(name=key)
            k.data.foreach_set('co',[f for p in points for f in to_blender(p)])
    return ob

def grid(name,slot,n,m,fn,expressions=(),flip=False):
    coords=[(i/n,j/m) for j in range(m+1) for i in range(n+1)]
    faces=[]
    for j in range(m):
        for i in range(n):
            a=j*(n+1)+i
            f=(a,a+1,a+n+2,a+n+1)
            faces.append(f[::-1] if flip else f)
    def positions(key):
        return [fn(u,v,key) for u,v in coords]
    return part(name,slot,positions(''),faces,coords,{k:positions(k) for k in expressions})

# Half breadth, forward profile and rear profile, sampled with cubic tangents.
levels=[
 (-116,1,68,67),(-114,13,78,54),(-110,22,82,43),(-104,31,84,30),
 (-98,38,84.7,15),(-90,46,85.8,0),(-82,53,87.5,-15),(-72,60.5,89,-32),
 (-62,66.6,90,-51),(-50,74,91,-74),(-36,79,92,-94),(-20,82,92,-111),
 (-8,83,91,-117),(0,84,91,-120),(14,85,94,-122),(27,86,95,-122),
 (49,86,93,-119),(65,83,89,-114),(81,77,81,-105),(96,69,67,-94),
 (110,57,52,-80),(122,38,33,-64),(130,16,2,-43),(132,1,-20,-22)]

def section(y):
    for j in range(1,len(levels)):
        if y<=levels[j][0]: break
    a,b,c,d=levels[max(0,j-2)],levels[j-1],levels[j],levels[min(j+1,len(levels)-1)]
    w=c[0]-b[0]
    t=sat((y-b[0])/w)
    return tuple(mix(b[i],c[i],smooth(t))+w*t*(1-t)*(
        (1-t)*(c[i]-a[i])/(c[0]-a[0])-t*(d[i]-b[i])/(d[0]-b[0])) for i in (1,2,3))

# Each socket has two independent rims joined at its canthi.
inner,outer=16,52
cx,cy,cz,radius=26.,.4,55.5,29.
def rims(q,key):
    w=sat((q-inner)/(outer-inner))
    arc=max(0,sin(pi*w))**.87
    line=-2.5+4.8*w
    high=line+(6.45-1.65*(w-.5))*arc
    low=line-(5.84-1.8*(w-.5))*arc
    close={'Blink':1,'HalfBlink':.5}.get(key,0)
    high=mix(high,low+1.2*arc,close)
    low+=close*1.3*arc
    return low,high

def globe(x,y):
    return cz+sqrt(max(0,radius**2-(abs(x)-cx)**2-(y-cy)**2))

def relief(x,y,z,q,front,border):
    a=abs(x)
    # Zygoma, orbital floor and brow ridge.
    z+=front*(4.8*bell((a-45)/26,(y+25)/23)-5.4*bell((a-33)/23,y/13)
        +3.2*bell((a-29)/26,(y-18)/10)-2.6*bell((a-65)/14,(y-7)/19)
        +2.8*bell((a-47)/24,(y+50)/26)-1.2*bell(a/12,(y-7)/13))
    # Continuous nasal dorsum, rounded tip, columella, alar wings and nostril hollows.
    z+=front*(8.6*bell(x/11,(y+25)/28)+8.2*bell(x/10.8,(y+39)/10.5)
        +3.6*bell(x/6,(y+44)/6)+5.1*bell((a-10.7)/6,(y+44)/6.4)
        -2.3*bell((a-8)/3.8,(y+47)/2.5)-1.4*bell((a-16)/3,(y+44)/6))
    # Philtrum columns, Cupid's bow, lower lip and labiomental fold.
    bow=1.35*bell((a-5)/4)
    z+=front*(1.4*bell((a-4)/3,(y+56)/7)+3.6*bell(x/19,(y+66-bow)/5.1)
        +4.2*bell(x/18,(y+75)/5.4)-1.9*bell(x/20,(y+70)/1.8)
        -1.18*bell(x/20,(y+84)/6)+1.3*bell(x/23,(y+98)/9)
        -1.7*bell((a-24)/5,(y+68)/6))
    # Wrap lids around the sphere, including the lower waterline.
    if front>0 and 5<q<65:
        side=max(0,inner-q,q-outer)
        k=1-smooth(sqrt((border/18)**2+(side/12)**2))
        z=mix(z,globe(x,y)+.43+1.34*smooth(border/2.7),k)
        if (a-cx)**2+(y-cy)**2<radius**2:
            z=max(z,globe(x,y)+.37)
    return z

def facepoint(theta,h,upper,key):
    q=84*abs(sin(theta))
    front=cos(theta)
    edge=rims(q,key)[int(upper)] if front>0 else 0
    # Keep the brow stationary when the upper lid closes.
    if front>0 and upper and key in ('HalfBlink','Blink'):
        neutral=rims(q,'')[1]
        edge=mix(edge,neutral,smooth((abs(h)-2)/11))
    y=h+edge*(1-smooth(abs(h)/26))
    width,nose,nape=section(y)
    x=width*sin(theta)
    z=.5*(nose+nape+front*(nose-nape))
    if front>0:
        z=relief(x,y,z,q,front,abs(h))
    # Soften the submental turn. The jaw descends from the ear to a rounded chin.
    y+=smooth((-y-56)/60)*(4.2+2.3*smooth((65-z)/65))
    y+=smooth((-y-32)/54)*smooth((24-z)/85)*4.3
    # Smooth the angle just below the earlobe and roll the underside towards the throat.
    y-=2.65*bell((z-6)/36,(y+78)/29)
    y+=1.12*bell((z-44)/31,(y+95)/28)
    z+=0.65*bell(x/29,(y+96)/13)*smooth((z-50)/25)
    return expression(x,y,z,key)

def expression(x,y,z,key):
    if z<42: return x,y,z
    s=1 if x>0 else -1
    a=abs(x)
    lip=bell((a-23)/14,(y+69)/12)
    cheek=bell((a-47)/24,(y+32)/20)
    brow=bell((a-21)/22,(y-20)/10)
    if key=='Smile':
        x+=s*1.7*lip
        y+=4.6*lip+2.2*cheek
        z+=1.4*cheek-1.6*lip
    elif key=='Focus':
        x-=s*1.4*brow
        y-=3.2*brow+1.4*lip
        z+=1.6*brow
    elif key=='Wince':
        y+=3*brow-2*lip+3.5*cheek-2.5*bell(a/38,(y+104)/17)
    return x,y,z

# Each row describes a loop from the chin around the jaw to the nape.
# Columns run from the front centreline to the rear in steps of 30 degrees.
# Following the underside back towards the hyoid avoids a seam across the throat.
jaw_rows = [
    [(0,-63,90),(33,-63,81),(58,-61,52),(68,-58,10),(59,-56,-32),(34,-55,-60),(0,-55,-71)],
    [(0,-77,88),(28,-77,81),(51,-74,54),(62,-68,9),(55,-65,-34),(32,-63,-61),(0,-63,-70)],
    [(0,-89,86),(23,-89,80),(44,-84,55),(57,-76,11),(50,-73,-36),(30,-72,-61),(0,-72,-69)],
    [(0,-97,84),(19,-97,79),(37,-93,55),(52,-82,11),(46,-80,-36),(28,-81,-61),(0,-81,-69)],
    # Round the chin and turn the hyoid arc into a continuous throat.
    [(0,-102,80),(17,-101,75),(33,-97,52),(46,-86,9),(42,-88,-36),(26,-91,-61),(0,-91,-69)],
    [(0,-106.6,75),(16,-104,69),(31,-99,47),(41,-93,6),(39,-97,-36),(24,-101,-59),(0,-101,-68)],
    [(0,-107,67),(16,-104.5,62),(30,-99,40),(38,-100,3),(37,-108,-36),(23,-111,-58),(0,-111,-67)],
    [(0,-103,57),(16,-103,52),(30,-101,33),(36,-110,0),(36,-117,-37),(22,-119,-58),(0,-119,-66)],
    [(0,-100,47),(17,-104,42),(30,-107,27),(36,-119,-3),(35,-126,-37),(21,-128,-57),(0,-128,-65)],
    [(0,-104,36),(18,-109,34),(31,-116,21),(36,-128,-6),(34,-135,-37),(21,-137,-57),(0,-137,-65)],
    [(0,-115,29),(19,-119,27),(32,-127,15),(36,-138,-9),(34,-144,-37),(21,-146,-57),(0,-146,-64)],
    [(0,-134,26),(20,-136,23),(33,-141,10),(38,-149,-12),(35,-154,-37),(21,-156,-57),(0,-156,-64)],
    [(0,-155,28),(21,-156,23),(34,-157,9),(41,-161,-14),(37,-165,-37),(22,-167,-57),(0,-167,-64)],
    [(0,-176,33),(23,-176,27),(40,-177,10),(47,-178,-15),(42,-179,-39),(25,-180,-57),(0,-180,-65)],
    [(0,-201,41),(28,-201,34),(49,-201,12),(57,-201,-16),(49,-201,-44),(28,-201,-63),(0,-201,-71)]
]

def cubic(a,b,c,d,t):
    return b+((c-a)+(2*a-5*b+4*c-d+(3*(b-c)+d-a)*t)*t)*(.5*t)

def mandible(theta,row,key):
    side=-1 if theta<0 else 1
    q=abs(theta)*6/pi
    j=min(5,int(q))
    def anchor(i):
        if i<0: return Vector(facepoint(theta,-47 if i==-1 else -32,False,''))
        r=jaw_rows[min(i,len(jaw_rows)-1)]
        def col(n):
            v=Vector(r[n if 0<=n<=6 else 1 if n<0 else 5])
            v.x*=side*(-1 if n<0 or n>6 else 1)
            return v
        p=cubic(col(j-1),col(j),col(j+1),col(j+2),q-j)
        if i<5:
            h=r[0][1]
            original=Vector(facepoint(theta,h,False,''))
            w=(1-smooth((q-.48)/1.04))*(1-smooth((i-1)/3))
            p=p.lerp(original,w)
        return p
    k=int(row)
    x,y,z=cubic(anchor(k-2),anchor(k-1),anchor(k),anchor(k+1),row-k)
    if row<4 and q<1.38:
        # Preserve the dense original vermilion and philtrum samples.
        h=((-47,-63,-77,-89,-97)[k]*(1-(row-k))+(-63,-77,-89,-97)[k]*(row-k))
        p=Vector(facepoint(theta,h,False,''))
        w=(1-smooth((q-.55)/.83))*(1-smooth((row-2.5)/1.5))
        x,y,z=Vector((x,y,z)).lerp(p,w)
    # Subtle paired tendons taper from just below the ear towards the clavicle.
    f=smooth((row-5)/10)
    tendon=1.85*bell((q-3.23+2.1*f)/.39,(f-.62)/.42)
    x+=side*tendon*sin(abs(theta))
    z+=tendon*cos(theta)
    return expression(x,y,z,key)

def head():
    angles=[asin(q/84) for q in range(0,73,2)]+[mix(asin(72/84),pi,i/32) for i in range(1,33)]
    angles=[-t for t in angles[:0:-1]]+angles[:-1]
    n=len(angles)

    # Negative heights below -200 index the continuous jaw/neck patch.
    ys=[-200-j/4 for j in range(4*len(jaw_rows),12,-1)]
    ys+=[-200-j/12 for j in range(36,0,-1)]+list(range(-47,-35))+list(range(-35,-11,3))+[-11,-8,-6,-4,-2.5,-1.3,-.6,0,0,.65,1.4,2.5,4,6,8,11,14,17,20,24,28,32]+list(range(36,130,4))+[130,132]
    samples=[]
    faces=[]
    prev=None
    for j,h in enumerate(ys):
        top=j>ys.index(0)
        seam=top and h==0
        row=[]
        for i,theta in enumerate(angles):
            q=round(84*abs(sin(theta)))
            if seam and not (cos(theta)>0 and inner<q<outer):
                row.append(prev[i])
            else:
                row.append(len(samples))
                samples.append((theta,h,top))
        if prev and not seam:
            for i in range(n):
                k=(i+1)%n
                faces.append((prev[i],prev[k],row[k],row[i]))
        prev=row
    def evaluate(key):
        points=[mandible(t,-200-h,key) if h<-200 else facepoint(t,h,up,key)
                for t,h,up in samples]
        # Fair the underside rings without smoothing the mouth or the silhouette of the chin.
        for step in range(9):
            prev=points.copy()
            for i in range(n,44*n):
                x,y,z=prev[i]
                if z>58: continue
                f=.214*(1-smooth((z-33)/25))
                lo=i-1 if i%n else i+n-1
                hi=i+1 if (i+1)%n else i-n+1
                points[i]=tuple(a+f*(b+c+d+e-4*a) for a,b,c,d,e in
                                zip(prev[i],prev[lo],prev[hi],prev[i-n],prev[i+n]))
        return points
    base=evaluate('')
    uv=[(.5-x/200,.602+y/197) for x,y,z in base]
    part('Face • orbital and labial loops',0,base,faces,uv,{k:evaluate(k) for k in keys})

def eyes(s):
    suffix='.L' if s==1 else '.R'
    def eye(u,v,key):
        a=(u-.5)*pi*2
        b=(v-.5)*pi
        return s*(cx+radius*sin(a)*cos(b)),cy+radius*sin(b),cz+radius*cos(a)*cos(b)
    grid('Globe'+suffix,1,72,40,eye,flip=s<0)
    # Polar cap conforming to the eyeball. Vertex shader rotates the entire eye about its centre.
    # Circular iris and pupil with a shared UV disc. Blender displays separate
    # materials, while Unity adds radial fibres and the view-dependent highlights.
    def cap(name,slot,lo,hi):
        verts,coords,polys=[],[],[]
        m,n=9,64
        for j in range(m+1):
            r=mix(lo,hi,j/m)
            for i in range(n):
                u,v=cos(2*pi*i/n)*r,sin(2*pi*i/n)*r
                a=u*.295+.262
                b=v*.306+.041
                verts.append((s*(cx+29.13*sin(a)*cos(b)),cy+29.13*sin(b),cz+29.13*cos(a)*cos(b)))
                coords.append((.5+u/2.27,.5+v/2.27))
                if j:
                    l=(j-1)*n+i
                    h=(j-1)*n+(i+1)%n
                    f=(l,l+n,h+n,h)
                    polys.append(f if s>0 else f[::-1])
        part(name+suffix,slot,verts,polys,coords)
    cap('Iris',2,.43,1.025)
    cap('Pupil',9,.0001,.43)
    def rim(u,v,k,top=True):
        q=mix(inner,outer,u)
        x,y,z=facepoint(asin(q/84),0,top,k)
        arc=max(0,sin(pi*u))**.6
        w=(1.82+1.12*u if top else .47)*arc
        return s*x,y+(1 if top else -1)*v*w,z+.31+v*(2.26 if top else .53)*arc
    grid('Upper waterline'+suffix,3,48,3,rim,keys,s<0)
    grid('Lower waterline'+suffix,4,48,2,lambda u,v,k:rim(u,v,k,False),keys,s>0)
    def crease(u,v,k):
        q=mix(inner+1,outer-1,u)
        arc=sin(pi*u)
        x,y,z=facepoint(asin(q/84),3.3+1.1*arc+.64*v*arc,True,k)
        return s*x,y,z+.17
    grid('Lid fold'+suffix,4,40,2,crease,keys,s<0)
    def flick(u,v,k):
        x,y,z=rim(.74+.26*u,0,k)
        return x+s*7.2*u*u,y+(2.6+u)*v*(1-u)+5.0*u*u,z+1.5+14.5*u*u
    grid('Wing'+suffix,3,18,2,flick,keys,s<0)
    for j in range(16):
        def lash(u,v,k):
            t=.24+.709*(j/15)**.91
            x,y,z=rim(t+(u-.5)*.041*(1-v),.59,k)
            close={'Blink':1,'HalfBlink':.5}.get(k,0)
            span=(1.8+3.7*t)*(.85+.15*cos(j*4))
            return (x+s*(.28+1.31*t)*v*span,
                    y+span*(.18*v+.57*v*v-.94*close*v),z+span*(v-.3*v*v))
        grid('Lash_%02d'%j+suffix,3,1,5,lash,keys,s<0)

def lips():
    def seam(u,v,key):
        x=49*(u-.5)
        y=-70+1.9*(2*u-1)**2+.38*cos(x*.33)+.55*(v-.5)*sin(pi*u)
        width,nose,nape=section(y)
        front=sqrt(1-(x/width)**2)
        z=relief(x,y,.5*(nose+nape+front*(nose-nape)),abs(x),front,50)
        return expression(x,y,z+.28,key)
    grid('Lip seam',8,64,2,seam,('Smile','Wince','Focus'))

def soha_ear(s):
    # A single continuous surface folds over the helix and back into the temple.
    # d is anterior, h is superior. The bowl is recessed behind two curved ridges.
    def pinna(u,v,key):
        a=2*pi*u
        r=.002+.998*v
        d,h=r*sin(a),r*cos(a)
        y=-15+32.5*h
        z=-8+17.2*d*(1+.22*h)-4*h+2.3*bell((h+.73)/.32)
        rim=6.9*bell((r-.824)/.125)*smooth((h+.92)/.52)
        ridge=5.8*bell((d+.405-.54*h*h)/.163)*bell((h-.018)/.58)
        fork=3.7*bell((h-.386+.41*d)/.128,(d+.053)/.35)
        hollow=3.5*bell((d-.035)/.29,(h+.06)/.29)
        tragus=5.7*bell((d-.47)/.168,(h+.14)/.192)
        lower=7.7*bell((h+.733)/.286,(d-.06)/.54)
        x=83.6-3.2*d+rim+ridge+fork+tragus+lower-hollow
        x-=16*smooth((r-.88)/.12)
        return s*x,y,z
    grid('Pinna'+str(s),5,68,40,pinna,flip=s>0)

def ear(s):
    if resource.stem=='GuideHead':
        return soha_ear(s)
    def bowl(u,v,key):
        a=2*pi*u
        r=.01+.99*v
        h=r*cos(a)
        depth=r*sin(a)
        x=83+8.7*bell((r-.81)/.152)+4.4*bell((r-.48)/.15,h)-5.7*h-14*smooth((r-.87)/.13)
        return s*x,-15+33*h,-10+19*depth*(1+.24*h)-4*h
    grid('Pinna'+str(s),5,44,18,bowl,flip=s>0)

def hair():
    # The cap sits inside the swept locks. Its lower edge follows the temples.
    def scalp(u,v,k):
        a=(u-.5)*pi*2
        b=(.008+.992*v)*(.82+.76*(1-cos(a))+.051*bell(a/.14))
        return (95*sin(b)*sin(a),5+131*cos(b),124*sin(b)*cos(a)-18)
    grid('Hair cap',6,88,28,scalp,flip=True)
    for s in (-1,1):
        def path(t,f,extra=0):
            # Strand roots follow a curved part and gather towards the comb.
            a=-.69+t*1.69
            part=.048*cos(2.5*t)-.026+.011*sin(17*t)
            start=Vector((part*s-.007,cos(a),sin(a)))
            control=Vector((1.56+.18*t,.70-.74*t,-.74+1.43*t))
            end=Vector((.46,-.37-.14*t,-.98))
            p=(start*(1-f)**2+control*2*f*(1-f)+end*f*f).normalized()
            wave=sin(f*pi)
            volume=1.009+(.047+.011*sin(18*t+4*f))*wave-.103*smooth((f-.73)/.27)+extra
            sweep=(6*sin(12*f+s*.57)-2.4*sin(6*f)+3.7*sin(19*f+s*.53))*t*t*wave
            return Vector((s*103*p.x*volume,4+139*p.y*volume+sweep+9*t*t*wave,130*p.z*volume-18))

        # A few broad underlayers and thinner, uneven overlapping top locks.
        for j in range(15):
            def lock(u,v,key):
                t=(j+.5+(u-.5)*1.42)/15+.009*sin(v*9+2*j)*sin(pi*v)
                return path(t,v,.013*sin(pi*u)+.006*cos(4*j))
            grid('Underlayer %d.%02d'%(s,j),6,5,33,lock,flip=s<0)
        for j in range(25):
            def lock(u,v,key):
                seed=j*2.39+s*.62
                width=(.021+.013*sin(seed)**2)*(.54+.52*sin(pi*v))
                t=(j+.55)/25+width*(2*u-1)+.018*sin(9*v+seed)*sin(pi*v)
                f=v*(.77+.19*sin(seed*3)**2)
                bulge=(.044+.033*cos(seed)**2)*sin(pi*v)**.48
                lift=bulge*(.48+.52*sin(pi*u))+.004*sin(pi*u)
                return path(t,f,lift)
            grid('Swept lock %d.%02d'%(s,j),6,6,36,lock,flip=s<0)

        # Fill between the lifted arcs and the hairline, following the same
        # curve as the top strands so the forehead doesn't show between them.
        def forelock(u,v,k):
            sweep=sin(pi*v)**.8
            t=.908+.131*u+.050*sin(pi*v*1.61)*sweep
            p=path(t,-.009+.523*v,(.019+.018*u)*sweep)
            p.y+=(1.4+2.8*u)*sin(pi*v)**2
            return p
        grid('Part foundation %d'%s,6,12,38,forelock,flip=s<0)
        # Fan a few tapered arcs out of the part. Offset their crests and roots
        # so the hairline never reads as a single straight cut.
        for j in range(7):
            def halo(u,v,key):
                q=j/6
                f=.004+.51*v
                sweep=sin(pi*v)**.8
                t=.953+.047*q+(.031+.023*q)*sin(pi*v*1.61)*sweep
                t+=(u-.5)*(.024+.011*cos(j))*sweep
                t+=.006*sin(j+v*10)
                p=path(t,f,(.039+.036*q+.014*sin(pi*u))*sweep)
                p.y+=(1+4*q)*sin(pi*v)**2
                return p
            grid('Parting %d.%02d'%(s,j),6,4,35,halo,flip=s<0)

        # Long lifted threads break up the outline and catch the moonlight.
        for j in range(56):
            def strand(u,v,key):
                seed=2.4*j+s
                t=(j+.2)/56+.007*cos(7*v+seed)+.009*sin(13*v+seed)*sin(pi*v)
                t+=(u-.5)*(.002+.005*sin(seed)**2)*(.08+sin(pi*v)**.7)
                f=v*(.65+.27*sin(seed)**2)
                return path(t,f,.003+(.03+.061*cos(seed)**2)*sin(pi*v)**.7)
            grid('Silk thread %d.%02d'%(s,j),7,1,32,strand,flip=s<0)
        # Loose filaments lift away around the crown, then return into the knot.
        for j in range(18):
            def loose(u,v,key):
                seed=1.76*j+s
                f=.036+.76*v
                crest=sin(pi*v)**1.1
                t=.055+j*.05+.018*sin(8*v+seed)+.006*(u-.5)*(.06+crest)
                return path(t,f,(.055+.042*cos(seed)**2)*crest+.022*sin(10*v+seed)*crest)
            grid('Loose thread %d.%02d'%(s,j),7,1,35,loose,flip=s<0)
        # Baby hairs emerge just below the part and turn back into the swept mass.
        for j in range(34):
            def baby(u,v,key):
                f=(j+.29*sin(j*3))/34
                d=.006+.257*f
                length=.057+.052*sin(j*1.64)**2
                width=.0021*(.02+sin(v*pi))
                return path(1.011+.009*cos(j*4)-.064*v+(u-.5)*width,
                            d+v*length,.018+.014*sin(pi*v)-.035*(1-v)**4)
            grid('Hairline %d.%02d'%(s,j),7,1,12,baby,flip=s<0)

        # Short, swept locks over the hairline. Each crest is rounded in depth
        # and the ends narrow into a point before they meet the moving side hair.
        fringe=[
            ((-7,87,84),(-3,39,122),(38,29,95),(56,17,77),15),
            ((-2,89,84),(15,44,126),(50,42,91),(68,6,65),23),
            ((8,95,80),(41,61,122),(69,36,84),(79,-12,42),17),
            ((17,95,80),(64,73,105),(74,24,78),(88,-4,20),12),
            ((-6,77,89),(-6,42,118),(22,37,111),(32,24,96),3.2),
            ((4,80,92),(11,40,126),(65,32,84),(67,-3,63),3.5),
            ((11,80,90),(44,52,116),(64,24,83),(72,-17,62),2.1)]
        for j,(root,c1,c2,tip,span) in enumerate(fringe):
            def sweep(u,v,key):
                def point(t):
                    t=sat(t)
                    p=Vector(root)*(1-t)**3+Vector(c1)*(3*t*(1-t)**2)+Vector(c2)*(3*t*t*(1-t))+Vector(tip)*t**3
                    p.x=p.x*s-4*(1-t)+2*(t-t*t)
                    p.y+=(4*s-3*sin(j))*t+12*t*t+7*sin(pi*t)
                    return p
                p=point(v)
                d=point(v+.005)-point(v-.005)
                axis=Vector((-d.y,d.x,-d.x*.59*s)).normalized()
                ring=sin(pi*v)**.72*(1-.42*v)
                p+=axis*(span*ring*(u-.5))
                p.z+=span*.21*sin(pi*u)*ring
                return p
            grid('Framing curl %d.%02d'%(s,j),10,7,36,sweep)

        # Asymmetric temple wisps sweep behind the brow. Thin strips follow
        # the hairline and taper away before the moving contact planes.
        for j in range(10):
            def wisp(u,v,key):
                zeta=sin(j*2.399+s)
                a=Vector((s*(4+2*j),99-1.2*j,87))
                b=Vector((s*(24+4.2*j),64+zeta*17,129+j*.46))
                c=Vector((s*(72+1.9*j),27+zeta*14,68-1.2*j))
                d=Vector((s*(71+2.4*j),-40+zeta*28,45-3.2*j))
                p=a*(1-v)**3+b*3*v*(1-v)**2+c*3*v*v*(1-v)+d*v**3
                p.z+=5*sin(11*v+j*.78)*sin(pi*v)
                p.x+=s*5*sin(10*v+zeta)*sin(pi*v)
                p.x+=s*(u-.5)*(.39+.72*zeta**2)*sin(pi*v)**.7
                p.y+=(u-.5)*.59*(1-v)
                return p
            grid('Baby wisp %d.%02d'%(s,j),10,1,25,wisp)

        # Layered golden plum hairpin, resting on the outer sweep of the hair.
        for j,(z,y,r) in enumerate([(-40,34,12.2),(-59,20,8.2),(-19,26,6.2),(-65,43,4.6),(-30,56,3.6)]):
            for petal in range(6):
                def flower(u,v,key):
                    a=(petal*1.257+.2*j)
                    if petal==5:
                        along=r*.26*cos(2*pi*u)*v
                        across=r*.26*sin(2*pi*u)*v
                    else:
                        along=r*(.08+.92*v)
                        across=(u-.5)*r*.69*max(0,sin(pi*v))**.48
                    yy=y+along*cos(a)-across*sin(a)
                    zz=z+along*sin(a)+across*cos(a)
                    xx=115.4*sqrt(1-((yy-4)/153)**2-((zz+18)/144)**2)
                    xx+=2.4*sin(pi*v)+(.8 if petal!=5 else 4.2)
                    return (s*xx,yy,zz)
                grid('Plum %d.%d.%d'%(s,j,petal),10,8 if petal==5 else 4,3 if petal==5 else 6,flower)

        # Sixteen guides form three soft groups. Give the outer hairs
        # staggered lengths but let neighbouring fibres follow a common curl.
        for j in range(16):
            def temple(u,v,key):
                f=j/15
                band=0 if j<6 else 1 if j<12 else 2
                offset=j-(2.5,8.5,13.5)[band]
                root=path(.964+.03*f,.164+.111*f,.025)
                a=Vector((s*(81+18*f),20,65-33*f))
                b=Vector((s*(65+25*f),-43,50-43*f))
                tipY=(-57,-76,-40)[band]+6.5*abs(offset)+3*sin(j*2+s)
                end=Vector((s*((71,85,92)[band]+offset*.82),tipY,(42,24,12)[band]-offset*1.35))
                p=root*(1-v)**3+a*3*v*(1-v)**2+b*3*v*v*(1-v)+end*v**3
                width=(1.57+2.13*max(0,1-abs(offset)*.32))*(1-.95*smooth((v-.45)/.55))
                p.x+=s*((u-.5)*width+(6.4*sin(7.05*v+f+s*.32)+.63*cos(j))*v)
                p.z+=(.5-u)*width+.32*sin(pi*u)+7*sin(6.34*v+f+s*.4)
                return p
            grid('Temple %d.%02d'%(s,j),7,3,27,temple,flip=s>0)

        # Wrap the back of the scalp above the bun instead of leaving a smooth cap.
        for j in range(10):
            def nape(u,v,key):
                t=(j+.5+(u-.5)*1.3)/10
                phi=(1.13+.40*t)*(1-v)-.015*v
                a=.21+1.23*t+(.37+.32*t)*v-.17*sin(pi*v)
                d=1.017+.026*sin(u*pi)+.016*sin(v*pi)*cos(8*t)
                return (s*d*98*sin(phi)*sin(a),3+d*132*cos(a),-18-d*126*cos(phi)*sin(a))
            grid('Nape %d.%02d'%(s,j),6,5,30,nape,flip=s>0)

    # Comb the chignon in skewed bands around the pin. The ornaments and
    # swinging braid stay on the same attachment points as the body rig.
    for j in range(26):
        def wrap(u,v,k):
            a=2*pi*(j+.5+1.12*(u-.5))/26
            b=pi*(.003+.994*v)
            a+=1.06*sin(b)+.14*sin(2*b+2*pi*j/26)
            d=.995+.031*sin(u*pi)+.008*sin(j*2.4)
            x=74*sin(a)*sin(b)*d
            y=67*cos(b)*d
            return .86*x-.51*y,-21+.51*x+.86*y,-118+64*cos(a)*sin(b)*d
        grid('Chignon %02d'%j,6,5,28,wrap,flip=True)

def export_fibres(ob,vertices,triangles):
    # The artist still edits the original 4-column guides. Resample three
    # separate tapered strips per guide on shared horizontal contact planes.
    side,number=map(int,ob.name.split()[1].split('.'))
    mesh=ob.data
    rows=[[] for _ in range(28)]
    for loop in mesh.loops:
        u,v=mesh.uv_layers.active.data[loop.index].uv
        rows[round(v*27)].append((round(u*3),loop.vertex_index))
    if any(len(set(r))!=4 for r in rows):
        raise ValueError('Expected 28 x 4 guide vertices on '+ob.name)
    centres=[]
    for row in rows:
        pts=[Vector(to_unity(mesh.vertices[i].co))*1000 for _,i in sorted(set(row))]
        centres.append((sum(pts,Vector())*.25,(pts[-1]-pts[0]).length))
    # Some tips turn back up slightly. Keep the curl in XZ only.
    for a,b in zip(centres,centres[1:]):
        b[0].y=min(b[0].y,a[0].y-.01)
    for lane in range(3):
        strand=(16*(side>0)+number)*3+lane
        seed=1.72*strand+side*.53
        first=max(0,min(10,round((68-centres[0][0].y)/5.6)))
        last=min(27,max(first+6,round((68-centres[-1][0].y+4*sin(seed))/5.6)))
        for j in range(first,last+1):
            y=68-j*5.6
            k=next((k for k in range(1,28) if centres[k][0].y<=y),27)
            (a,w0),(b,w1)=centres[k-1:k+1]
            t=sat((a.y-y)/(a.y-b.y))
            p=a.lerp(b,t)
            f=(j-first)/(last-first)
            width=min(1.48,.234*mix(w0,w1,t)+.18)*(1-.84*smooth((f-.81)/.19))
            p.x+=side*((lane-1)*width+f*(.51*sin(6*f+seed)+.34*cos(seed)))
            p.z+=(1-lane)*width*.74+f*.54*sin(5*f+seed)
            idx=len(vertices)
            for u in (0,1):
                d=(u-.5)*width
                vertices.append(((p.x+side*d)*.001,y*.001,(p.z-.66*d)*.001,
                                 side*.551,0.,.835,u,j/27,11+strand))
            if j!=first:
                ids=[idx-2,idx-1,idx+1,idx-2,idx+1,idx]
                triangles.extend(ids[::-1] if side>0 else ids)

def bind_lock_surfaces(vertices,triangles):
    # Adjacent fibres within a lock share a narrow strip of colour. Only join
    # matching planes and leave the ends and the three locks free to separate.
    edges={}
    for i,vert in enumerate(vertices):
        u,v,slot=vert[6:]
        if slot>=11:
            s=int(slot)-11
            edges[s,round(v*27),int(u)]=i
    for s in range(96):
        if s%48 in (2,17,35,44,47): continue
        for j in range(27):
            a,b,c,d=[edges.get(k) for k in ((s,j,1),(s+1,j,0),(s+1,j+1,0),(s,j+1,1))]
            if None in (a,b,c,d): continue
            if (s,j+3,1) not in edges or (s+1,j+3,0) not in edges: continue
            ids=[a,b,c,a,c,d]
            triangles.extend(ids if s<48 else ids[::-1])

def export():
    """One indexed mesh, one material ID per vertex. Shape normals come from Blender."""
    vertices,triangles=[],[]
    morphs={k:[] for k in keys}
    for ob in sorted(bpy.context.scene.objects,key=lambda o:o.name):
        if ob.type!='MESH': continue
        mesh=ob.data
        slot=mesh.materials[0]['slot']
        if ob.name.startswith('Temple '):
            export_fibres(ob,vertices,triangles)
            continue
        start=len(vertices)
        mesh.calc_loop_triangles()
        uv=[None]*len(mesh.vertices)
        for loop in mesh.loops:
            uv[loop.vertex_index]=mesh.uv_layers.active.data[loop.index].uv[:]
        if ob.name.startswith("Plum "):
            uv=[(u+2,v) for u,v in uv]
        for vert in mesh.vertices:
            vertices.append((*to_unity(vert.co),*to_unity(vert.normal),*uv[vert.index],float(slot)))
        for tri in mesh.loop_triangles:
            triangles.extend(start+i for i in tri.vertices)
        if not mesh.shape_keys: continue
        for key in keys:
            shape=mesh.shape_keys.key_blocks.get(key)
            if not shape: continue
            normals=shape.normals_vertex_get()
            for i,v in enumerate(mesh.vertices):
                offset=shape.data[i].co-v.co
                normal=Vector(normals[3*i:3*i+3])-v.normal
                if offset.length>1e-8 or normal.length>1e-5:
                    morphs[key].append((start+i,*to_unity(offset),*to_unity(normal)))
    bind_lock_surfaces(vertices,triangles)
    with resource.open('wb') as f:
        f.write(struct.pack('<4sIII',b'GH01',len(vertices),len(triangles),len(keys)))
        for vertex in vertices: f.write(struct.pack('<9f',*vertex))
        f.write(struct.pack('<%dI'%len(triangles),*triangles))
        for name,data in morphs.items():
            f.write(struct.pack('<16sI',name.encode(),len(data)))
            for entry in data: f.write(struct.pack('<I6f',*entry))
    print('Guide head:',len(vertices),'vertices,',len(triangles)//3,'triangles,', [len(v) for v in morphs.values()])

if __name__=='__main__' and '--export-only' in sys.argv:
    bpy.ops.wm.open_mainfile(filepath=str(blend))
    export()
elif __name__=='__main__':
    setup()
    head()
    for s in (-1,1):
        eyes(s)
        ear(s)
    lips()
    hair()
    for screen in bpy.data.screens:
        for area in screen.areas:
            if area.type=='VIEW_3D':
                space=area.spaces.active
                space.region_3d.view_distance=.46
                space.region_3d.view_rotation=(.70710678,.70710678,0,0)
                space.clip_start=.001
                space.shading.color_type='MATERIAL'
                space.overlay.show_floor=False
                space.overlay.show_axis_x=False
                space.overlay.show_axis_y=False
    bpy.ops.wm.save_as_mainfile(filepath=str(blend),compress=True)
    export()





