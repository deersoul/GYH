"""물살귀와 마지막 배웅. Use keeper_music's sampled piano and the same two
National Gugak Center haegeum recordings as moonlit_passage (see CREDITS.txt)."""
import numpy as np
import keeper_music as m
from bowed_strings import haegeum

m.bus=np.zeros(m.N)
# The same descending three notes come back at half speed on the pier.
bass=[38,34,41,36,38,31,34,33,38,36,34,41,31,38,33,33]
notes=[(77,76,74),(69,65,62),(72,69,77),(76,72,67),
       (69,74,77),(79,77,74),(70,74,72),(69,64,61),
       (77,76,74),(79,76,72),(70,74,77),(81,79,77),
       (74,70,67),(69,65,62),(64,69,73),(76,73,69)]
for j,(b,line) in enumerate(zip(bass,notes)):
    at=j*2
    for k,n in enumerate([b,b+19,b+12,b+7,b+19,b+12]):
        m.piano(at+k/3,n,1.74,[.46,.19,.22,.32,.14,.17][k])
    for k,n in enumerate(line):
        m.piano(at+[0,.67,1.02][k],n,1.84,[.55,.27,.39][k])
    m.drum(at,51,.78)
    m.drum(at+1,81,.42)
    if j%2==0:haegeum(at+.02,line[-1]-12,2.58,.18,0)
    else:haegeum(at+.73,line[0],1.21,.13,1)
m.save('RiverGrief')
m.bus.fill(0)
for j,b in enumerate(bass):
    for k,n in enumerate([55,113,84,62,141,108]):
        m.drum(j*2+k/3,n,[.98,.34,.54,.88,.37,.59][k])
    m.bow(j*2,b+12,2.47,.51)
    m.piano(j*2+1.49,b+24,1.08,.21)
    noise=m.rng.standard_normal(m.sr*2)
    m.mix(j*2,np.convolve(noise,np.ones(64)/41,'same')*np.sin(np.arange(len(noise))*np.pi/len(noise))**2)
m.save('RiverStorm')
m.bus.fill(0)
for j,(b,chord) in enumerate(zip([38,34,41,36,31,38,34,33],
      [(77,76,74),(69,0,65),(72,69,0),(67,0,64),(70,69,67),(65,64,62),(65,69,0),(64,61,0)])):
    at=j*4
    for k,n in enumerate([b,b+7,b+12,b+19]):
        m.piano(at+[0,.69,1.38,2.66][k],n,3.42,[.24,.16,.12,.088][k])
    for k,n in enumerate(chord):
        if n:m.piano(at+[.084,1.36,2.05][k],n,3.34,[.39,.24,.3][k])
    if j in (1,2,4,5,6,7):
        haegeum(at+.37,chord[0],2.18 if j%2==0 else 1.58,.086,j%2)
        if chord[2]:haegeum(at+2.41,chord[2],1.44,.078,1)
m.save('PaperGoodbye')
