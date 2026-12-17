"""Build the innkeeper's independent, editable head and export Unity shape keys.
Run with bpy in Python. Coordinates are millimetres in the same frame as guide_head.
"""
from pathlib import Path
import sys
from math import pi, cos, sin
import bpy
from mathutils import Vector

sys.path.insert(0,str(Path(__file__).resolve().parent))
import guide_head as g

g.blend=g.root/'art/guide/Innkeeper.blend'
g.resource=g.root/'Assets/Resources/Innkeeper.bytes'
g.source=g.root/'Assets/Resources/Prologue/Host.png'
# Keep the expression key names and eye pivots in common with the guide.
original_rim=g.rims
original_relief=g.relief
original_part=g.part

def rims(q,key):
    a,b=original_rim(q,key)
    u=g.sat((q-g.inner)/(g.outer-g.inner))
    t=1.2-3.25*u
    return .88*a+t,.87*b+t

def relief(x,y,z,q,front,border):
    z=original_relief(x,y,z,q,front,border)
    a=abs(x)
    z+=front*(2.8*g.bell(x/11,(y+26)/29)+1.65*g.bell(x/12,(y+43)/10)
        +2.5*g.bell((a-51)/21,(y+40)/21)-1.2*g.bell((a-36)/18,(y+15)/5)
        -.68*g.bell((a-20+.41*(y+56))/4.1,(y+57)/16))
    return z

def mature(x,y,z):
    cheek=g.smooth((z-7)/46)
    a=abs(x)
    jowl=g.bell((y+75)/29)
    x*=1+.072*jowl*cheek+.075*g.smooth((-y-106)/45)
    y-=cheek*(1.7*g.smooth((-y-27)/46)-1.1*g.bell((a-22)/9,(y+69)/12))
    z-=2.4*cheek*g.bell(x/22,(y+100)/11)
    return x,y,z

# Deform once, after the jaw has been blended. Maintain rest UVs for makeup.
def part(name,slot,verts,faces,uv,shapes=None):
    if slot in (0,8):
        verts=[mature(*p) for p in verts]
        if shapes:
            shapes={key:[mature(*p) for p in ps] for key,ps in shapes.items()}
    return original_part(name,slot,verts,faces,uv,shapes)

def chignon():
    # Tight central part, gently graying temples, low bun and a brass binyeo.
    def cap(u,v,k):
        a=(u-.5)*2*pi
        b=(.01+.99*v)*(.884+.765*(1-cos(a))+.052*g.bell(a/.137))
        return (94*sin(b)*sin(a),4+132*cos(b),126*sin(b)*cos(a)-18)
    g.grid('Hairline',6,80,24,cap,flip=True)
    for s in (-1,1):
        def path(u,v,lift):
            a=-1.09+2.04*u
            root=Vector((.011,cos(a),sin(a)))
            control=Vector((1.87,.61-.59*u,-1.09+1.88*u))
            end=Vector((.23,-.56,-.91))
            n=(root*(1-v)**2+control*2*v*(1-v)+end*v*v).normalized()
            n*=1.011+lift*sin(pi*v)
            return (s*101*n.x,4+139*n.y+3*sin(8*v)*u,133*n.z-18)
        for j in range(23):
            def swept(u,v,k):
                f=(j+.5+1.5*(u-.5))/23+.012*sin(v*9+j)*sin(pi*v)
                return path(f,v,.046+.025*sin(pi*u)+.008*sin(j))
            g.grid('Coil %d %d'%(s,j),6,4,27,swept,flip=s<0)
        for j in range(27):
            def thread(u,v,k):
                f=.12+.875*j/27+.016*sin(9*v+j)*sin(pi*v)+.004*(u-.5)
                return path(f,v,.082+.022*sin(5*v+j*.72))
            g.grid('Thread %d %d'%(s,j),7,1,26,thread,flip=s<0)
        for j in range(7):
            def curl(u,v,k):
                f=j/7
                a=Vector((s*(28+4*j),90,71))
                b=Vector((s*(56+26*f),45+5*sin(j),97-16*f))
                c=Vector((s*(82+17*f),-3,52-25*f))
                d=Vector((s*(79+15*f),-33+24*sin(j*2.31),38-31*f))
                p=a*(1-v)**3+b*(3*v*(1-v)**2)+c*(3*v*v*(1-v))+d*v**3
                p.x+=s*(sin(8*v+f*3)*4+(1.25+.62*sin(j*11))*(u-.5))*sin(pi*v)
                p.z+=sin(v*14+f)*4*v
                return p
            g.grid('Wispy curl %d %d'%(s,j),7,1,29,curl)
    for j in range(17):
        def bun(u,v,k):
            b=pi*(.005+.99*v)
            a=2*pi*(j+u*1.18)/17+1.4*sin(b)
            f=1+.056*sin(pi*u)
            return 76*cos(a)*sin(b)*f,-52+57*cos(b)*f,-124+68*sin(a)*sin(b)*f
        g.grid('Low bun %d'%j,6,4,18,bun)
    def pin(u,v,k):
        a=2*pi*u
        r=3.6+5.7*g.bell((v-.956)/.037)
        return (v-.5)*238,-47+23*v+r*sin(a),-134+r*cos(a)
    g.grid('Plum hairpin',10,12,36,pin)

if __name__=='__main__':
    g.setup()
    bpy.data.materials['Porcelain'].use_nodes=False
    g.rims=rims
    g.relief=relief
    g.part=part
    g.head()
    for side in (-1,1):
        g.eyes(side)
        g.ear(side)
    g.lips()
    chignon()
    bpy.ops.wm.save_as_mainfile(filepath=str(g.blend),compress=True)
    g.export()
