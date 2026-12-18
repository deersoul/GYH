"""Original ferry theme '종이배의 왈츠'. Stereo mix with Alexander Holm's Salamander Grand Piano v3 (CC BY 3.0).
See art/audio/Salamander/CREDITS.txt for source files, edits and license.
Run with Python 3, numpy and soundfile. 40 measures of 3/4 at 66 BPM, D minor.
"""
from pathlib import Path
import wave
import soundfile as sf
from functools import lru_cache
import numpy as np
root=Path(__file__).resolve().parents[1]
rate=44100
beat=60/66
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
    release=.42 if key<54 else .62
    note=grand(key)[:,:round(rate*(duration+release))]
    t=np.arange(note.shape[1])/rate
    envelope=ease((duration+release-t)/release)*ease(t/.0015)
    spectrum=np.fft.rfft(note)
    freq=np.fft.rfftfreq(len(t),1/rate)
    cutoff=(1070+strength**1.8*3100)*(.85 if key<48 else 1)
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
lengths = np.array([3 + .078*np.cos(m*1.35) + (.25 if m%8==7 else 0) for m in range(40)])
lengths[-1] += .43
lengths *= 120 / lengths.sum()
starts = np.r_[0,np.cumsum(lengths)]
def time(m, d):
    return starts[m]+d*lengths[m]/3

# Vary the weight of the three beats. Leave clear space for the bow.
for m, chord in enumerate(chords):
    power = (.79,.68,.91,.74,.61)[m//8]*(.93+.08*np.cos(m*1.77))
    stroke = [(0,0,.76),(.96,1,.39),(1.46,2,.41),(2.14,3,.32)]
    if m%4==2 or 16<=m<22:
        stroke = [(0,0,.81),(.54,1,.47),(1.04,2,.46),(1.6,3,.42),(2.11,4,.34)]
    if m%4==1:
        stroke = [(0,0,.78),(1.11,2,.45),(1.18,3,.36)]
    if m%8==7 or m==38:
        stroke = [(0,0,.75),(.13,1,.39),(1.22,2,.36)]
    if m==39:
        stroke = [(0,0,.54),(.27,1,.34),(.63,3,.29)]
    for d,idx,weight in stroke:
        when=time(m,d)+rng.uniform(-.018,.018)
        piano(when,chord[idx],weight*power,starts[m+1]-when+.09)

# D F G A C pentatonic line, voiced an octave lower in the echoes.
theme=[
    [(.07,69),(1.39,72),(1.74,74)],[(.16,77),(1.76,74),(2.41,72)],
    [(.07,69),(1.65,67),(2.19,65)],[(.1,67),(2.4,60)],
    [(.08,62),(1.37,65),(1.80,67)],[(.12,69),(1.96,65)],
    [(.1,67),(1.63,65),(2.04,62)],[(.1,57)],
]
echo=[
    [(.19,62),(2.19,65)],[(1.67,69),(2.06,72)],
    [(.1,69),(1.57,65)],[(1.7,67),(2.42,69)],
    [(1.47,62),(2.14,65)],[(.21,69),(2.1,72)],
    [(.83,67),(1.92,65)],[(.2,62),(2.56,69)],
]
answer=[
    [(.1,74),(1.48,77),(2.27,79)],[(.05,81),(1.9,79)],
    [(.1,77),(1.35,74),(2.01,72)],[(.11,69),(1.58,65),(2.14,69)],
    [(.07,67),(2.03,74)],[(.1,77),(1.44,74),(2.12,69)],
    [(.05,72),(1.26,69),(2.16,67)],[(.09,69)],
]
ending=[
    [(.1,65),(1.62,69),(2.19,74)],[(.08,72),(1.43,69),(2.24,67)],
    [(.1,69),(1.81,74)],[(.03,77),(1.33,74),(2.06,72)],
    [(.08,67),(1.73,65)],[(.12,62),(1.65,57)],
    [(.06,62),(1.31,65),(2.12,69)],[(.18,74)],
]
phrases=theme+echo+answer+theme[:4]+echo[4:]+ending
for m,notes in enumerate(phrases):
    for j,(delay,key) in enumerate(notes):
        power=(.84,.56,.89,.73,.69)[m//8]*(1-.115*j)*rng.uniform(.92,1.05)
        onset=time(m,delay)+rng.uniform(.006,.041)
        length=min(2.73,starts[m+1]-onset+.17)
        if j+1<len(notes):
            length=min(length,notes[j+1][0]-delay+.41)
        piano(onset,key,power,length)

# Pitched excerpts from three National Gugak Center recordings (KOGL Type 1).
# Preserve the recorded attack, changing bow pressure, and vibrato. Only join
# positions inside the same stroke. Source files are listed in CREDITS.txt.
@lru_cache(None)
def source(idx):
    x,sr=sf.read(root/'tmp'/('Haegeum%d.wav'%idx),always_2d=True)
    return x.mean(axis=1),sr

# Distinct bow strokes preserve their own vibrato and release.
strokes=[(52287,4.402,7.00,655),(52288,2.19,4.16,657),
         (52307,11.115,12.46,645),(52287,5.408,6.99,659),
         (52287,2.27,4.08,870),(52288,5.53,8.38,875),
         (52307,13.66,15.55,642)]
def bow(m,d,duration,key,power,kind,glide=0):
    at=time(m,d)
    length=duration*beat
    t=np.arange(round(length*rate))/rate
    idx,begin,end,f0=strokes[kind]
    samples,sr=source(idx)
    # Slide gently up from a grace note, retaining the player's natural pitch motion.
    pitch=key+glide*(1-ease(t/min(.23,length*.31)))-.17*ease((t/length-.77)/.23)
    frames=np.cumsum(hz(pitch)/f0*sr/rate)
    assert frames[-1]<(end-begin)*sr, (m,d,kind)
    audio=samples[round(begin*sr):round(end*sr)]
    x=np.interp(frames,np.arange(len(audio)),audio)
    freq=np.fft.rfftfreq(len(x),1/rate)
    eq=(1-np.exp(-(freq/157)**2))/(1+(freq/2310)**2)
    x=np.fft.irfft(np.fft.rfft(x)*eq,n=len(x))
    x/=np.maximum(.014,np.sqrt(np.mean(x*x)))
    envelope=ease(t/min(.195,length*.29))*ease((length-t)/min(.43,length*.39))
    envelope*=.82+.18*np.sin(pi*t/length)
    play(x*envelope*power*.039,at*beat,.577)

# Short answers, rests and sustained notes across bar lines.
for phrase in [
    (3,.27,2.11,67,.54,6,-.48),(4,.14,1.43,65,.6,2,.24),(4,1.4,1.92,67,.65,1,-.61),
    (5,.26,2.39,69,.66,4,-.22),(6,.23,1.46,67,.55,3,.2),(6,1.58,1.31,65,.49,2,.32),
    (8,.16,2.54,74,.81,0,-1.1),(8,2.59,1.21,77,.78,4,-.39),(9,.69,2.1,74,.74,6,.36),
    (10,.1,1.55,72,.7,2,-.32),(10,1.54,1.74,69,.65,1,.34),(11,.15,2.26,67,.59,6,-.42),
    (12,.02,2.78,74,.78,5,-.3),(13,.26,1.41,72,.62,2,.28),(13,1.53,2.5,69,.67,0,-.42),
    (14,1.24,1.46,67,.63,3,.32),(14,2.53,2.39,62,.55,6,-.63),
    (18,.17,2.15,69,.64,1,-.23),(19,.18,2.53,74,.76,0,-.91),
    (20,.06,1.31,77,.81,2,-.58),(20,1.18,2.13,79,.88,4,-.62),(21,.21,2.96,77,.88,5,.26),
    (22,.09,1.42,74,.75,3,.22),(22,1.36,1.64,72,.67,6,.21),(23,.02,2.31,69,.57,4,-.36),
    (27,.34,2.25,67,.63,1,-.63),(28,.24,2.21,65,.65,6,.43),(28,2.38,1.52,67,.73,2,-.41),
    (29,.8,2.42,69,.69,4,-.42),(30,.1,1.39,67,.63,3,.22),(30,1.37,1.66,65,.59,1,.34),
    (31,.02,2.37,62,.56,6,-.27),(34,.26,2.14,74,.68,0,-.85),(35,.12,1.42,72,.58,2,.18),
    (35,1.43,1.93,69,.56,1,-.28),(36,.19,2.04,67,.52,6,.27),(36,2.06,1.21,65,.48,3,.26),
    (37,.15,2.42,62,.47,0,-.21)
]:
    bow(*phrase)

# Real-time friendly prerendered reverb. Periodic convolution wraps the tail
# from the final bar into the pickup of the first, without a gap at the loop.
def verb(x):
    n=rate*4
    t=np.arange(n)/rate
    diffuse=air(n,11)*np.exp(-t*1.94)*ease((t-.039)/.071)
    diffuse=diffuse/np.linalg.norm(diffuse)*.27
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
