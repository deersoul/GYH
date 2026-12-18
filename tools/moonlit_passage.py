"""Original ferry theme '종이배의 왈츠'. Stereo mix with Alexander Holm's Salamander Grand Piano v3 (CC BY 3.0).
See art/audio/Salamander/CREDITS.txt for source files, edits and license.
Run with Python 3, numpy and soundfile. 40 measures of 3/4 at 72 BPM, D minor.
"""
from pathlib import Path
import wave
import soundfile as sf
from functools import lru_cache
import numpy as np
root=Path(__file__).resolve().parents[1]
rate=44100
beat=60/72
N=round(120*beat*rate)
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

def piano(at,key,strength,length):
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

# Each bar breathes slightly. Ease back before a cadence and borrow time
# from the next downbeat rather than quantizing every key to a fixed grid.
bars = [
    "dm bb f c gm bb sus a", "dm bb f c gm dm6 sus a",
    "bb c f dm gm bb sus a", "dm c bb f gm dm6 a dm",
    "bb c dm f gm a dm end",
]
harmony = {
    "dm": (38,45,53,57,64), "bb": (34,41,50,57,62), "f": (29,36,48,53,57),
    "c": (36,43,52,55,62), "gm": (31,38,46,53,57), "sus": (33,40,50,55,57),
    "a": (33,40,49,52,58), "dm6": (29,38,50,57,62), "end": (38,45,50,53,57),
}
chords = [harmony[ch] for line in bars for ch in line.split()]
lengths = np.array([3 + .052*np.cos(m*1.35) + (.14 if m%8==7 else 0) for m in range(40)])
lengths[-1] += .43
lengths *= 120 / lengths.sum()
starts = np.r_[0,np.cumsum(lengths)]
def time(m, d):
    return starts[m]+d*lengths[m]/3

# Left hand steps onto the bass and relaxes on beats two and three.
for m, chord in enumerate(chords):
    power = (.78,.84,1.01,.94,.75)[m//8]*(.91+.085*np.cos(m*1.77))
    stroke = [(0,0,.84),(1.022,2,.54),(1.066,3,.44),(1.99,3,.35),(2.032,4,.31)]
    if m%4==2 or 16<=m<23:
        stroke = [(0,0,.85),(.51,1,.48),(1.04,2,.58),(1.53,3,.39),(2.02,4,.49),(2.52,3,.31)]
    if m%8==7:
        stroke = [(0,0,.85),(.085,1,.39),(1.04,2,.52),(1.098,3,.39)]
    if m==39:
        stroke = [(0,0,.54),(.28,1,.36),(.54,3,.28)]
    for d,idx,weight in stroke:
        when=time(m,d)+rng.uniform(-.012,.012)
        piano(when,chord[idx],weight*power,starts[m+1]-when+.025)

# Right hand and the bowed response. Tuples give beat offsets within a bar.
theme=[
    [(0,69),(1.56,74),(2.06,76),(2.53,77)],[(0,76),(1.46,74),(2.21,69)],
    [(.02,72),(1.54,69),(2.13,65)],[(0,67),(1.97,64)],
    [(.04,65),(1.08,67),(2.02,69)],[(0,74),(1.58,72),(2.04,69)],
    [(0,67),(1.43,65),(2,64)],[(0,61),(1.55,64),(2.49,69)],
]
answer=[
    [(0,74),(1.6,77),(2.13,79)],[(0,81),(1.51,79),(2,76)],
    [(0,77),(1,76),(1.52,74),(2.04,72)],[(0,69),(1.6,65),(2.14,69)],
    [(0,70),(1.07,74),(2.03,79)],[(0,77),(1.48,74),(2.02,70)],
    [(0,69),(1.12,67),(2.09,65)],[(0,64),(1.47,61),(2.05,64)],
]
ending=[
    [(0,65),(1.58,69),(2.03,74)],[(0,72),(1.07,69),(2.02,67)],
    [(0,69),(1.6,74),(2.04,76)],[(0,77),(1.18,76),(2,72)],
    [(0,70),(1.5,69),(2,65)],[(0,64),(1.52,61),(2,64)],
    [(0,62),(1.56,65),(2.05,69)],[(0,74)],
]
phrases=theme+theme+answer+theme[:4]+[[(0,70),(1.09,69),(2,67)],
    [(0,65),(1.54,64),(2.13,62)],[(0,61),(1.58,64),(2,69)],[(0,62)]]+ending
for m,notes in enumerate(phrases):
    for j,(delay,key) in enumerate(notes):
        power=(.93,.48,.92,.57,.81)[m//8]*(1-.115*j)
        onset=time(m,delay)+rng.uniform(.007,.049)
        length=min(2.13,starts[m+1]-onset+.12)
        if j+1<len(notes):
            length=min(length,notes[j+1][0]-delay+.32)
        piano(onset,key,power,length)

# Pitched excerpts from three National Gugak Center recordings (KOGL Type 1).
# Preserve the recorded attack, changing bow pressure, and vibrato. Only join
# positions inside the same stroke. Source files are listed in CREDITS.txt.
@lru_cache(None)
def source(idx):
    x,sr=sf.read(root/'tmp'/('Haegeum%d.wav'%idx),always_2d=True)
    return x.mean(axis=1),sr

strokes=[(52287,4.402,7.00,655),(52288,2.193,3.60,655),
         (52307,11.115,12.46,645),(52287,5.408,6.99,659)]
def bow(m,d,duration,key,power,kind,glide=0):
    at=time(m,d)
    length=duration*beat
    t=np.arange(round(length*rate))/rate
    idx,begin,end,f0=strokes[kind]
    samples,sr=source(idx)
    # A little portamento into the longer notes, with more motion on the release.
    position=t/length
    pitch=key+glide*(1-ease(t/.13))-.14*ease((position-.8)/.2)
    pitch+=.085*np.sin(2*pi*(4.47*t+.29*t*t))*ease((t-.14)/.33)
    frames=np.cumsum(hz(pitch)/f0*sr/rate)
    assert frames[-1]<(end-begin)*sr, (m,d,kind)
    audio=samples[round(begin*sr):round(end*sr)]
    x=np.interp(frames,np.arange(len(audio)),audio)
    freq=np.fft.rfftfreq(len(x),1/rate)
    eq=(1-np.exp(-(freq/172)**2))/(1+(freq/3870)**2)
    x=np.fft.irfft(np.fft.rfft(x)*eq,n=len(x))
    x/=np.maximum(.023,np.sqrt(np.mean(x*x)))
    envelope=ease(t/min(.106,length*.24))*ease((length-t)/min(.26,length*.33))
    play(x*envelope*power*.051,at*beat,.562)

# Leave space for piano-only answers and a quiet last bar.
for m in (4,5,6,8,9,10,11,12,13,14,15,18,19,20,21,22,23,24,25,26,27,28,29,30,31,34,35,36,37,38):
    notes=phrases[m]
    first=notes[0][1]
    dynamic=(.69,.94,1.02,.88,.69)[m//8]
    if m in (4,6,10,14,19,22,27,30,31,36,38):
        bow(m,.012,2.79,first,dynamic,0,-.38)
        continue
    split=notes[-1][0]
    bow(m,.015,split+.07,first,dynamic,0 if split>1.54 else 1,-.24)
    bow(m,split-.045,3.04-split,notes[-1][1],dynamic*.79,2 if m%2 else 3,.23)

# Real-time friendly prerendered reverb. Periodic convolution wraps the tail
# from the final bar into the pickup of the first, without a gap at the loop.
def verb(x):
    n=rate*4
    t=np.arange(n)/rate
    diffuse=air(n,11)*np.exp(-t*2.26)*ease((t-.039)/.071)
    diffuse=diffuse/np.linalg.norm(diffuse)*.225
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
