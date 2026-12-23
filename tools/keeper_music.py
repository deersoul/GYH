"""Original score for the ferryman, 물길을 거스르는 자. 16 bars, 6/8.
Piano samples and license in art/audio/Salamander/CREDITS.txt. Requires ffmpeg and numpy.
Render paired equal-length loops so that the drums follow the existing pulse at half health.
"""
import subprocess
import wave
from functools import lru_cache
from pathlib import Path
import numpy as np

root = Path(__file__).resolve().parents[1]
sr = 32000
N = 32*sr
rng = np.random.default_rng(597)
tau = 2*np.pi
def mix(at, signal):
    offset = round(at*sr) % N
    n = min(len(signal), N-offset)
    bus[offset:offset+n] += signal[:n]
    if n < len(signal):
        bus[:len(signal)-n] += signal[n:]

@lru_cache(None)
def source(key):
    name = ('C','Ds','Fs','A')[key%12//3]+str(key//12-1)
    path = root/'art/audio/Salamander'/(name+'.mp3')
    raw = subprocess.check_output(['ffmpeg','-loglevel','error','-i',str(path),'-t','4',
                                   '-ac','1','-ar',str(sr),'-f','f32le','-'])
    a = np.frombuffer(raw,dtype='<f4')
    return a / np.std(a[:7400])

def piano(at, pitch, life, gain):
    key = min(81,round(pitch/3)*3)
    a = source(key)
    t = np.arange(round(sr*life))/sr
    y = np.interp(t*sr*2**((pitch-key)/12),np.arange(len(a)),a)
    mix(at,y*gain*np.minimum(t/.004,1)*np.minimum((life-t)/(.47*life),1)**2)

def drum(at, root_hz, strength):
    t = np.arange(round(.89*sr))/sr
    h = root_hz*(t+.017*(1-np.exp(-t/.031)))
    noise = rng.standard_normal(len(t))
    tap = np.convolve(noise,np.ones(8)/8,'same')*np.exp(-t/.021)
    shell = sum(g*np.sin(tau*k*h)*np.exp(-t*d) for k,g,d in
                [(1,1,6),(1.54,.68,9.3),(2.1,.32,14),(3.47,.2,22)])
    mix(at,strength*(tap+.58*shell)*np.minimum(1,t/.002)*np.minimum(1,(.89-t)/.064))

def bow(at, key, duration, weight):
    t = np.arange(round(sr*duration))/sr
    v = .0048*np.sin(tau*(4.65*t+.23*t*t))*np.clip((t-.08)*3,0,1)
    freq = 440*2**((key-69)/12)*(1+v-.048*np.exp(-t/.072))
    a = tau*np.cumsum(freq)/sr
    sig = sum(np.sin(a*k+.35*k)*g for k,g in enumerate([0,1,.48,.53,.25,.18,.085,.12,.075]))
    env = np.sin(np.pi*t/duration)**.73
    mix(at,weight*sig*env*(.9+.1*np.cos(t*13)))

def save(name):
    wet = bus.copy()
    for delay,gain in [(.043,.12),(.079,.1),(.181,.083),(.271,.058),(.411,.047)]:
        wet += gain*np.roll(bus,round(sr*delay))
    y = np.tanh(.89*wet / np.percentile(np.abs(wet),99.95))
    print(name, 'rms',round(np.std(y),4),'peak',round(max(abs(y)),4))
    with wave.open(str(root/'Assets/Resources'/(name+'.wav')),'wb') as f:
        f.setparams((1,2,sr,0,'NONE',''))
        f.writeframes((y*30600).astype('<i2').tobytes())

if __name__ == '__main__':
    chords = [38,38,34,36,38,41,31,33,38,36,34,33,31,34,33,33]
    melody = [(69,72,74),(77,76,72),(74,69,65),(67,0,69),
              (62,65,69),(72,77,81),(79,77,74),(76,73,0),
              (81,79,77),(76,72,67),(69,74,77),(76,0,73),
              (74,70,67),(65,69,74),(76,73,69),(61,64,0)]
    bus = np.zeros(N)
    for bar,(bass,line) in enumerate(zip(chords,melody)):
        t = bar*2
        piano(t,bass,2.11,.47)
        piano(t+.34,bass+12,1.21,.2)
        piano(t+1,bass+7,1.33,.32)
        piano(t+1.665,bass+19,.84,.14)
        for key,delay,g in zip(line,(.023,.68,1.34),(.46,.26,.32)):
            if key:
                piano(t+delay,key,1.49,g)
        if bar%2==0:
            bow(t+.12,line[0]-12,1.7,.23)
            bow(t+1.73,line[2]-12,2.13,.26)
        drum(t,68,.97)
        drum(t+1.34,107,.54)
    save('KeeperTide')
    bus.fill(0)
    for bar,bass in enumerate(chords):
        t = bar*2
        for i,level in enumerate([1,.24,.48,.93,.29,.63]):
            drum(t+i/3,[60,167,117,75,181,96][i],level)
        if bar%2:
            drum(t+1.83,148,.49)
        for n in [0,2,3,5]:
            piano(t+n/3+.013,bass+(12 if n%2 else 7),.59,.135)
    save('KeeperDrums')
