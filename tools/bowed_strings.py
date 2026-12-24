"""Shared haegeum phrases. Sources and credits in art/audio/Salamander/CREDITS.txt."""
import numpy as np
import subprocess
from functools import lru_cache
import keeper_music as m

@lru_cache(None)
def stroke(which):
    idx,start,length=[(52287,4.402,2.59),(52288,2.19,1.96)][which]
    path=m.root/'tmp'/('Haegeum%d.wav'%idx)
    data=subprocess.check_output(['ffmpeg','-loglevel','error','-ss',str(start),'-t',str(length),
        '-i',str(path),'-af','highpass=f=161,lowpass=f=2050','-ac','1','-ar',str(m.sr),'-f','f32le','-'])
    x=np.frombuffer(data,dtype='<f4')
    return x/np.std(x)

def haegeum(at,n,life,gain,i):
    x=stroke(i)
    t=np.arange(round(life*m.sr))/m.sr
    rate=440*2**((n-69)/12)/(657 if i else 655)
    index=t*m.sr*rate
    assert index[-1]<len(x)
    env=np.sin(np.pi*.5*np.minimum(1,np.minimum(t/.24,(life-t)/.53)))**2
    m.mix(at,np.interp(index,np.arange(len(x)),x)*env*gain)
