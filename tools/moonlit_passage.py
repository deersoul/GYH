"""Original ferry theme '강에 두고 온 말'. Stereo mix with Alexander Holm's Salamander Grand Piano v3 (CC BY 3.0).
See art/audio/Salamander/CREDITS.txt for source files, edits and license.
Run with Python 3, numpy and soundfile. 40 measures of 3/4 at 60 BPM, D minor.
"""
from pathlib import Path
import wave
import soundfile as sf
from functools import lru_cache
import numpy as np
root=Path(__file__).resolve().parents[1]
rate=44100
beat=60/60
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
    # One recorded key every minor third. The lowest E uses F sharp down a whole tone.
    base=max(30,3*round(key/3))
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
    release=.56 if key<54 else .81
    note=grand(key)[:,:round(rate*(duration+release))]
    t=np.arange(note.shape[1])/rate
    envelope=ease((duration+release-t)/release)*ease(t/.0015)
    spectrum=np.fft.rfft(note)
    freq=np.fft.rfftfreq(len(t),1/rate)
    cutoff=(932+strength**1.65*2340)*(.85 if key<48 else 1)
    filtered=np.fft.irfft(spectrum/(1+(freq/cutoff)**2),n=len(t))
    for i,ch in enumerate(filtered):
        begin=round(at*beat*rate)%N
        k=min(N-begin,len(t))
        y=ch*envelope*strength*(.88 if key<48 else 1.04)
        bus[i,begin:begin+k]+=y[:k]
        bus[i,:len(y)-k]+=y[k:]

# "강에 두고 온 말" / 40 measures. A descending bass under a rising ninth,
# then a lower reply, a wider solo, and a return that leaves the last beat open.
harmony = {
    'd':(38,45,53,57,64), 'fc':(36,41,48,57,60), 'b':(34,41,50,57,60),
    'fa':(33,41,48,53,60), 'g':(31,38,46,53,57), 'df':(29,38,45,53,57),
    'e':(28,38,46,55,62), 'a':(33,40,49,52,58), 'as':(33,40,50,55,57),
    'c':(36,43,52,55,62), 'f':(29,36,45,53,60), 'ba':(34,41,50,53,57),
    'dm':(38,45,50,53,57), 'ga':(33,43,50,58,62),
}
bars = ("d fc b fa g df e a   d fc b fa g df as a   "
        "ba c fa d g df e a   d fc b fa g df ga a   b fa g df e a dm d").split()
# Rubato follows the sung phrase. Acceleration into the crest and a long caesura at the end.
weight=np.array([
    3.24,3,2.91,3.24,3,2.93,2.91,3.48,
    3.02,2.92,2.89,3.08,2.94,2.92,3.07,3.49,
    2.88,2.79,2.72,3.01,2.78,2.72,2.81,3.26,
    2.91,2.85,2.91,3.2,2.95,2.9,3.04,3.37,
    3.11,3.05,3.16,3.27,3.06,3.28,3.47,3.93])
lengths=weight*120/weight.sum()
starts=np.r_[0,np.cumsum(lengths)]
def time(m,d):
    return starts[m]+d*lengths[m]/3

# Pedal releases follow changes of bass. Let the second and third beats vary
# between rolled dyads, arpeggios and rests so the left hand can answer the melody.
patterns=[
    [(0,0,.56),(.52,1,.31),(1.02,2,.33),(1.55,3,.27),(2.07,4,.24)],
    [(0,0,.49),(.55,1,.26),(1.04,2,.29),(1.1,3,.24),(2.07,2,.21)],
    [(0,0,.54),(.5,1,.32),(1,2,.35),(1.5,3,.28),(2,4,.26),(2.48,3,.21)],
    [(0,0,.5),(.94,1,.27),(1.01,2,.31),(1.08,3,.23)],
    [(0,0,.48),(.09,1,.27),(1.05,2,.25),(1.13,3,.2)],
    [(0,0,.52),(.47,1,.32),(.93,2,.32),(1.41,3,.33),(1.91,4,.32),(2.45,2,.24)],
]
play_order=[0,3,2,1,0,3,1,4, 1,0,3,2,3,1,4,4, 2,5,2,0,5,2,5,4, 2,1,0,3,2,1,4,3, 1,3,0,3,1,4,4,4]
energy=[.87,.83,.89,.73,.83,.71,.78,.63, .71,.65,.76,.69,.62,.66,.64,.54,
        .92,.96,1,.87,1,1.04,1.07,.79, .96,.82,.92,.78,.86,.72,.74,.61,
        .82,.69,.71,.61,.62,.58,.56,.41]
for m,chord in enumerate(bars):
    pattern=patterns[play_order[m]]
    if m==39:pattern=[(.04,0,.37),(.23,1,.25),(.51,2,.24),(.74,4,.2)]
    for d,index,amp in pattern:
        onset=max(.002,time(m,d)+rng.uniform(-.016,.016))
        piano(onset,harmony[chord][index],amp*energy[m]*rng.uniform(.93,1.07),starts[m+1]-onset+.06)

# Onsets within the bar and MIDI pitch. A third value shapes the individual attack.
melody=[
 [(0.12,69,.76),(.84,76),(1.49,74,.88),(2.41,72,.69)],
 [(.06,69),(1.68,67,.71),(2.12,65,.68)],
 [(.08,64,.89),(.64,65),(1.62,69,.87),(2.22,72,.72)],
 [(.08,67),(.82,65,.8),(2.32,60,.52)],
 [(.05,62),(.95,69,.89),(1.65,67,.8),(2.36,65,.74)],
 [(.06,64,.84),(.68,62,.84),(2.23,57,.63)],
 [(.18,58,.77),(1.65,62,.7)],[(.07,61,.78),(2.56,64,.53)],
 [(.1,65,.73),(.82,69),(1.52,64,.75),(2.22,62,.73)],
 [(.12,60,.88),(1.68,65,.75),(2.14,67,.72)],
 [(.05,69),(1.18,74,.85),(1.81,72,.78),(2.46,69,.66)],
 [(.12,65),(.98,64,.79),(1.58,60,.67)],
 [(.21,58,.82),(1.55,62,.75)],[(.19,57,.86),(1.54,62,.73)],
 [(.11,64,.76),(1.24,62,.78)],[(.11,61,.78),(2.16,69,.68),(2.64,72,.79)],
 [(.08,77),(1.65,76,.83),(2.17,74,.8)],
 [(.05,72),(.95,67,.72),(1.64,69,.88),(2.09,72,.81)],
 [(.11,76),(.84,77,.95),(1.53,81),(2.45,79,.82)],
 [(.09,77),(1.39,74,.84),(2.24,69,.64)],
 [(.03,70),(.86,74),(1.57,77,.9),(2.27,79,.8)],
 [(.14,81),(1.27,79,.88),(1.9,77,.83),(2.45,76,.72)],
 [(.07,74),(1.12,70,.79),(1.67,69,.74),(2.23,67,.67)],
 [(.13,64,.92),(1.14,61,.64),(2.35,64,.52)],
 [(.07,69,.83),(.86,76),(1.51,74,.88),(2.33,72,.71)],
 [(.1,69),(1.12,67,.66),(1.64,65,.72),(2.25,60,.55)],
 [(.07,64,.84),(.59,65),(1.41,69,.79),(2.14,74,.88)],
 [(.18,72),(1.41,69,.76),(2.08,65,.69)],
 [(.09,62,.86),(1.41,58,.68)],[(.13,57,.81),(1.67,62,.68)],
 [(.12,67,.78),(1.48,65,.74)],[(.09,64,.78),(1.11,61,.69),(2.28,69,.57)],
 [(.13,74),(1.68,72,.73),(2.2,69,.69)],[(.11,65),(1.54,64,.74),(2.25,60,.62)],
 [(.12,62,.82),(1.39,65,.74),(1.96,67,.79)],[(.13,69,.87),(1.69,65,.66)],
 [(.13,62,.9),(1.27,58,.72),(2.07,55,.66)],[(.16,57),(1.29,61,.82),(2.11,64,.77)],
 [(.14,65,.86),(1.41,64,.69),(2.14,62,.63)],[(.93,69,.64)]
]
for m,notes in enumerate(melody):
    for j,(d,k,*gain) in enumerate(notes):
        at=time(m,d)+rng.uniform(-.019,.026)
        end=time(m,notes[j+1][0]) if j+1<len(notes) else starts[m+1]+.06
        hold=min(3.32,end-at+(.19 if k>=69 else .11))
        strength=energy[m]*(gain[0] if gain else 1)*rng.uniform(.87,.964)
        piano(at,k,strength,hold)
        if j==0 and m in (2,4,10,16,18,19,20,21,22,24,26,32):
            piano(at-.049,k-12,strength*.34,hold+.17)
# Quiet appoggiaturas and inner voices on the return.
for m,d,key,amp,hold in [(2,.04,62,.26,.3),(5,1.65,57,.22,.58),(12,2.35,65,.27,.72),
 (16,.04,69,.33,1.8),(17,.01,64,.28,1.47),(18,1.42,76,.36,.29),(19,.04,69,.32,1.19),
 (21,.05,77,.41,1.31),(22,0,67,.33,1.08),(24,.8,74,.36,.19),(27,.08,65,.3,1.8),
 (32,0,65,.33,1.42),(35,.09,62,.23,1.23),(38,.01,57,.21,1.86)]:
    piano(time(m,d),key,amp,hold)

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
    eq=(1-np.exp(-(freq/157)**2))/(1+(freq/2110)**2)
    x=np.fft.irfft(np.fft.rfft(x)*eq,n=len(x))
    x/=np.maximum(.014,np.sqrt(np.mean(x*x)))
    envelope=ease(t/min(.195,length*.29))*ease((length-t)/min(.43,length*.39))
    envelope*=.82+.18*np.sin(pi*t/length)
    play(x*envelope*power*.042,at*beat,.577)

# Four responses, each beginning after the right hand has left space.
for phrase in [
    (5,1.37,1.81,69,.63,0,-.62),(6,.08,1.42,67,.61,2,.12),
    (6,1.34,1.43,65,.57,3,.09),(6,2.62,2.22,64,.49,1,-.21),
    (11,2.03,1.19,69,.59,3,-.72),(12,.07,2.11,74,.71,0,-.47),
    (12,2.04,1.28,72,.62,2,.24),(13,.18,2.08,69,.59,6,-.28),
    (13,2.12,1.54,67,.53,1,.08),(14,.49,1.55,65,.53,3,.11),(14,1.94,2.17,64,.44,0,-.29),
    (27,1.87,1.35,69,.55,1,-.72),(28,.05,2.51,74,.72,5,-.43),
    (28,2.44,1.54,77,.66,4,-.1),(29,.82,1.29,76,.65,1,.13),
    (29,1.94,1.82,74,.59,6,.27),(30,.64,1.44,70,.58,3,-.42),
    (30,1.98,2.66,69,.53,0,-.16),
    (34,2.51,1.63,62,.51,2,-.3),(35,1.01,1.91,65,.52,1,-.28),
    (35,2.75,1.91,62,.44,6,.13),(36,1.53,2.4,58,.38,0,-.27)
]:
    bow(*phrase)

# Real-time friendly prerendered reverb. Periodic convolution wraps the tail
# from the final bar into the pickup of the first, without a gap at the loop.
def verb(x):
    n=rate*4
    t=np.arange(n)/rate
    diffuse=air(n,11)*np.exp(-t*1.72)*ease((t-.039)/.071)
    diffuse=diffuse/np.linalg.norm(diffuse)*.302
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
