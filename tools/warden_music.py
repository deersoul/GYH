"""명부지기 전용곡 '붉은 실'. Two sample-aligned loops at 120 bpm, grouped 3+3+2."""
import numpy as np
import keeper_music as m
from bowed_strings import haegeum
m.bus=np.zeros(m.N)
bass=[33,33,34,33,38,36,34,40,33,36,38,41,34,38,40,40]
melody=[(76,77,69),(72,71,69),(74,70,65),(76,72,69),
        (69,74,77),(76,72,67),(70,69,65),(68,71,76),
        (81,76,77),(79,76,72),(77,74,69),(72,69,65),
        (70,74,77),(76,74,69),(71,68,64),(65,64,68)]
for j,(b,line) in enumerate(zip(bass,melody)):
    a=j*2
    m.piano(a,b,2.63,.47)
    for k,p in enumerate(line):
        t=a+[0,.75,1.5][k]
        m.drum(t,[48,73,96][k],[.83,.45,.25][k])
        m.piano(t+.018,p,1.83,[.38,.26,.23][k])
        m.piano(t+.25,b+[19,12,19][k],.94,.14)
    if j%2==0:haegeum(a+.12,line[0]-12,2.86,.204,0)
    else:haegeum(a+.74,line[1],1.18,.11,1)
m.save('WardenInk')
m.bus.fill(0)
for j,b in enumerate(bass):
    for k,v in enumerate([1,.17,.31,.79,.26,.44,.94,.39]):
        m.drum(j*2+k*.25, [54,142,102,71,140,110,62,136][k],v)
        if k%2:m.piano(j*2+k*.25,b+12,.68,.19)
    m.bow(j*2,b+12,2.28,.34)
m.save('WardenNight')
