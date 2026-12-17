"""Original ferry theme '달이 잠긴 물길'. Stereo mix with Alexander Holm's Salamander Grand Piano v3 (CC BY 3.0).
See art/audio/Salamander/CREDITS.txt for source files, edits and license.
Run with Python 3, numpy and soundfile. 32 measures of 4/4 at 72 BPM, D minor.
"""
from pathlib import Path
import wave
import soundfile as sf
from functools import lru_cache
import numpy as np
root=Path(__file__).resolve().parents[1]
rate=44100
beat=60/72
N=round(128*beat*rate)
bus=np.zeros((2,N))
rng=np.random.default_rng(751291)
pi=np.pi
def hz(key):return 440*2**((key-69)/12)
def ease(v):
    v=np.clip(v,0,1)
    return v*v*(3-2*v)
def play(x,at,pan=.5):
    a=round(at*rate)%N
    b=min(len(x),N-a)
    for i,g in enumerate((np.cos(pan*pi*.5),np.sin(pan*pi*.5))):
        bus[i,a:a+b]+=g*x[:b]
        if b<len(x):bus[i,:len(x)-b]+=g*x[b:]
def air(n,width):
    # Soft-band noise with a smoothly varying bow or hammer spectrum.
    a=rng.normal(0,1,n+width)
    s=np.cumsum(a)
    return (s[width:]-s[:-width])/width**.5
@lru_cache(None)
def grand(key):
    # One recorded key every minor third. Transpose at most one semitone.
    base=3*round(key/3)
    name=['C','Ds','Fs','A'][(base%12)//3]+str(base//12-1)
    x,sr=sf.read(root/'art/audio/Salamander'/(name+'.mp3'),frames=rate*6,always_2d=True)
    speed=sr/rate*2**((key-base)/12)
    timeline=np.arange(0,len(x)-1,speed)
    stereo=np.array([np.interp(timeline,np.arange(len(ch)),ch) for ch in x.T])
    level=np.mean(stereo[:,:rate//2]**2)**.5
    return stereo*(.08/level)**.78

def piano(at,key,strength,length,pluck=False):
    if not pluck:
        # Keep the stereo microphone pair, soften quiet hammer strokes and let
        # the bass strings decay until the change of pedal at the next bar.
        duration=length*beat
        release=.25 if key<54 else .43
        note=grand(key)[:,:round(rate*(duration+release))]
        t=np.arange(note.shape[1])/rate
        envelope=ease((duration+release-t)/release)*ease(t/.0015)
        spectrum=np.fft.rfft(note)
        freq=np.fft.rfftfreq(len(t),1/rate)
        cutoff=(1180+strength**1.8*3750)*(.85 if key<48 else 1)
        filtered=np.fft.irfft(spectrum/(1+(freq/cutoff)**2),n=len(t))
        for i,ch in enumerate(filtered):
            begin=round(at*beat*rate)%N
            k=min(N-begin,len(t))
            y=ch*envelope*strength*(.88 if key<48 else 1.04)
            bus[i,begin:begin+k]+=y[:k]
            bus[i,:len(y)-k]+=y[k:]
        return
    f=hz(key)
    duration=length*beat
    t=np.arange(round(rate*(duration+.71)))/rate
    x=np.zeros(len(t))
    for n in range(1,23):
        freq=f*n*np.sqrt(1+n*n*.000053)
        if freq>15100:break
        amp=(.37+.63*abs(np.sin(n*.47)))/n**.96
        if n==1:amp=1
        if n==2:amp*=1.22
        tau=.96*(196/f)**.36/(1+.195*(n-1)**1.27)
        phase=2*pi*freq*t+.32*n*(1-np.exp(-38*t))
        x+=amp*np.sin(phase+.157*n)*np.exp(-t/tau)
    x+=.15*air(len(t),14)*np.exp(-t*82)
    x*=ease(t/.003)*ease((duration+.7-t)/.7)
    play(x*strength*.031,at*beat,.68)

# Bass, open fifths, inner voices and the high answering notes.
chords=[
 (38,45,53,57,64),(34,41,50,57,62),(29,41,48,57,60),(36,43,52,55,62),
 (38,45,53,57,64),(33,40,48,55,60),(34,41,50,53,57),(29,36,48,53,57),
 (31,38,46,53,57),(34,41,50,57,62),(33,40,50,55,60),(33,40,49,52,58),
 (38,45,53,57,62),(36,43,52,55,62),(34,41,50,57,65),(29,36,48,53,60),
 (31,38,46,53,57),(38,45,50,53,60),(34,41,50,53,57),(33,40,49,55,58),
 (38,45,53,57,62),(34,41,50,57,62),(31,38,46,53,60),(33,40,50,52,57),
 (38,45,53,57,64),(36,43,52,55,60),(34,41,50,57,62),(29,36,48,53,60),
 (31,38,46,53,57),(33,40,49,55,58),(38,45,53,57,64),(38,45,50,53,57)]
for m,chord in enumerate(chords):
    pattern=[(0,0,.88),(.56,1,.49),(1.03,2,.59),(1.51,3,.38),(2.06,4,.53),(3.07,2,.33)]
    if m%4==1:pattern=[(0,0,.8),(.53,1,.46),(1,2,.51),(1.06,3,.38),(2.49,4,.4),(3,3,.35)]
    if m%4==3:pattern=[(0,0,.75),(.09,1,.46),(.98,3,.45),(1.07,4,.42),(2.55,2,.45)]
    if 12<=m<20:pattern+=[(3.53,1,.31)]
    if m==31:pattern=[(0,0,.6),(.64,1,.37),(1.08,2,.36)]
    for delay,idx,power in pattern:
        piano(4*m+delay+rng.uniform(-.015,.015),chord[idx],power*(.9+.1*np.sin(m*.8)),4.08-delay)
# Echo of the main melody, answered by a plucked string in the second half.
for m,tones in [(0,[69,72,74]),(1,[69,67,65]),(2,[64,65,69]),(3,[67,64,62]),
                (10,[65,64,62]),(11,[61,64,69]),(20,[74,76,77]),(21,[72,69,65]),
                (22,[67,69,72]),(23,[69,64,62]),(30,[69,65,62]),(31,[62])]:
    for d,k in zip((.25,1.78,2.54),tones):
        piano(m*4+d,k,.91 if d==.25 else .81,3.8-d)
# Piano answers the ends of the bows, leaving a breath before each new phrase.
for m,notes in [(4,[69,67,65]),(5,[64,60]),(6,[62,65,69]),(7,[65,60]),(8,[62,67]),
                (9,[69,72,69]),(12,[74,77,76]),(13,[72,69]),(14,[65,69]),(15,[72,69,67]),
                (16,[67,69,65]),(17,[62,57]),(18,[65,69]),(19,[64,61]),
                (24,[69,74]),(25,[67,64]),(26,[65,69,72]),(27,[69,65]),(28,[67,62]),(29,[64,61,57])]:
    for j,key in enumerate(notes):
        delay=(.12,1.58,2.82)[j] if len(notes)==3 else (.35,2.24)[j]
        piano(4*m+delay+rng.uniform(-.027,.027),key,(.79,.66,.61)[j],min(3.84-delay,2.47))
for m in (5,7,9,13,14,16,18,20,23,25,28):
    for j,k in enumerate((chords[m][3]+12,chords[m][2]+12,chords[m][4]+12)):
        piano(m*4+2.51+.41*j,k,.56,1.33-j*.18,True)

# Each tuple is a single bow with a continuous pitch curve and delayed nonghyeon.
# (beat, pitch, duration, intensity, optional passing notes)
bows=[
 (14.95,62,.86,.59,[]),(16,69,3.65,.82,[(.7,67),(.84,65)]),
 (20.01,64,2.8,.66,[(.59,65),(.78,64)]),(23.08,60,.78,.48,[]),
 (24,62,4.22,.8,[(.47,65),(.83,62)]),(28.65,60,2.58,.55,[]),
 (32.16,62,2.5,.76,[(.64,65)]),(34.8,67,.94,.64,[]),
 (36,69,3.47,.89,[(.55,72),(.74,69)]),(39.73,67,2.83,.75,[(.52,65)]),
 (42.73,62,1.14,.62,[]),(44.06,61,2.65,.58,[(.76,64)]),
 (47.44,69,.49,.55,[]),(48,74,4.61,.97,[(.62,76),(.8,74)]),
 (52.92,72,2.83,.83,[(.71,69)]),(56.05,65,2.95,.72,[(.74,69)]),
 (59.16,72,2.09,.79,[]),(61.34,69,2.16,.7,[(.66,65)]),
 (64,67,3.67,.88,[(.44,69),(.68,67),(.89,65)]),(68.04,62,3.18,.66,[]),
 (72.18,65,2.48,.83,[(.56,67)]),(74.83,69,.88,.72,[]),
 (76.03,64,3.6,.78,[(.67,61)]),(80,62,4.27,.57,[]),
 (91.45,57,2.39,.5,[(.72,60)]),(94.06,62,1.13,.6,[]),
 (96.08,69,3.8,.83,[(.52,72),(.72,69)]),(100.02,67,3.4,.79,[(.71,64)]),
 (104,65,2.17,.76,[]),(106.37,69,1.54,.61,[]),(108.02,72,3.42,.79,[(.56,69),(.86,65)]),
 (112,67,2.39,.65,[(.74,65)]),(114.6,62,1.23,.6,[]),(116,64,2.89,.63,[(.7,61)]),
 (119.98,62,5.93,.71,[(.28,65),(.44,62)])]
for at,key,duration,volume,changes in bows:
    length=duration*beat
    t=np.arange(round(rate*length))/rate
    u=t/length
    seed=rng.random()*6
    vib=(.19+.056*np.sin(7*t+seed))*np.sin(2*pi*5.18*t+.32*np.sin(8*t)+seed)
    slide=key-.51*(1-ease(t/.123))-.32*ease((u-.83)/.17)
    drift=np.interp(t,np.arange(0,length+.041,.04),rng.normal(0,.021,len(np.arange(0,length+.041,.04))))
    pitch=slide+vib*ease((t-.09)/.32)+drift
    for frac,target in changes:
        pitch=pitch+(target-key)*ease((u-frac+.065)/.099)
        key=target
    phase=np.cumsum(hz(pitch))*2*pi/rate
    x=np.zeros(len(t))
    # Bow rasp, small resonator and two broad nasal formants.
    for h in range(1,21):
        f=hz(np.mean(pitch))*h
        amp=(.73+1.14*np.exp(-((f-990)/294)**2)+.79*np.exp(-((f-2280)/530)**2))/h**1.29
        amp*=1 if h<10 else .52
        x+=amp*np.sin(phase*h+np.sin(h*3.75)*.58)*(1+.045*np.sin(t*(4+h)+.45*h))
    x+=.024*(air(len(x),8)-.58*air(len(x),28))
    env=ease(t/min(.158,.31*length))*ease((length-t)/min(.28,.32*length))
    env*=.67+.32*np.sin(pi*u)+.044*np.sin(4.27*t+seed)
    play(.042*x*volume*env,beat*at,.53)
# Real-time friendly prerendered reverb. Periodic convolution wraps the tail
# from the final bar into the pickup of the first, without a gap at the loop.
def verb(x):
    n=rate*4
    t=np.arange(n)/rate
    diffuse=air(n,11)*np.exp(-t*2.26)*ease((t-.039)/.071)
    diffuse=diffuse/np.linalg.norm(diffuse)*.19
    for sec,gain in ((.035,.12),(.069,.127),(.117,.088),(.176,.068),(.298,.04)):
        diffuse[int((sec+rng.uniform(-.009,.009))*rate)]+=gain
    return np.fft.irfft(np.fft.rfft(x)*np.fft.rfft(diffuse,n=N),n=N)
mid=bus.mean(axis=0)
for ch in bus:ch+=verb(mid)
bus-=np.mean(bus,axis=1,keepdims=True)
bus=np.tanh(bus*1.58)
bus*=.85/np.max(np.abs(bus))
def save(path,samples):
    with wave.open(str(path),'wb') as out:
        out.setparams((2,2,rate,0,'NONE',''))
        out.writeframes((samples.T*32767).astype('<i2').tobytes())
save(root/'Assets/Resources/MoonlitPassage.wav',bus)
print('Stereo loop',N/rate,'seconds, RMS',20*np.log10(np.mean(bus*bus)**.5),'dB, boundary step',abs(bus[:,0]-bus[:,-1]))
