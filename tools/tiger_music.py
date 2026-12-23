"""솔재 숲의 메아리. Two 32 s loops with a 3+3+2 stalking figure.
Piano credits in art/audio/Salamander/CREDITS.txt. Requires numpy and ffmpeg.
"""
import numpy as np
import keeper_music as m

# Two bare calls over open fifths, answered lower in the register.
roots = [40,40,36,38,40,35,36,35,40,43,38,36,33,36,35,35]
line = [(76,79,83),(86,83,79),(76,74,71),(69,71,74),
        (71,76,79),(78,74,71),(67,71,76),(75,78,0),
        (83,79,76),(86,83,79),(81,78,74),(79,76,71),
        (76,72,69),(67,71,72),(71,66,63),(59,63,66)]
m.bus=np.zeros(m.N)
for j,(root,notes) in enumerate(zip(roots,line)):
    at=2*j
    m.piano(at,root,2.3,.35)
    for n,when in enumerate([.03,.786,1.52]):
        if notes[n]:
            m.piano(at+when,notes[n],1.37,[.37,.24,.19][n])
    if j%2==0:
        m.bow(at+.16,notes[0]-12,1.68,.34)
        m.bow(at+1.64,notes[1]-12,2.01,.26)
    m.drum(at,61,.79)
    m.drum(at+.75,84,.46)
    if j%4!=3:
        m.drum(at+1.52,113,.61)
    else:
        m.piano(at+1.21,root+12,1.4,.18)
m.save('TigerEcho')
m.bus.fill(0)
for j,bass in enumerate(roots):
    for k,v in enumerate([1,.26,.42,.91,.19,.33,.82,.4]):
        at=j*2+k*.25
        m.drum(at,[58,147,187,88,117,151,70,124][k],v)
        if k in (1,4,6):
            m.piano(at+.011,bass+(12 if k==4 else 7),.52,.16)
    if j%2:
        m.drum(j*2+1.866,176,.48)
        m.bow(j*2+.077,line[j][0],.68,.14)
m.save('TigerFury')
