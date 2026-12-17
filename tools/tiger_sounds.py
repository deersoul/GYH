"""Synthesize the forest boss cues with no external samples."""
from array import array
from math import pi, sin, exp, tanh
from pathlib import Path
from random import Random
import wave

rate = 44100
root = Path(__file__).resolve().parents[1] / "Assets/Resources/Combat"
for name, length in [("TigerCall", .95), ("TigerSnarl", .84), ("TigerPounce", .53)]:
    samples = array("h")
    rng = Random(318)
    low = rumble = phase = 0.
    for i in range(round(rate*length)):
        t = i/rate
        u = t/length
        hiss = rng.uniform(-1, 1)
        low += .18*(hiss-low)
        rumble += .036*(low-rumble)
        if name == "TigerCall":
            phase += 2*pi/rate*(411+46*sin(t*6)+4*sin(t*33))
            tone = .38*sin(phase)+.21*sin(2.004*phase)+.09*sin(3.01*phase)
            sample = (tone+.63*low)*(.6+.4*sin(t*18))*sin(pi*u)**1.25
        elif name == "TigerSnarl":
            phase += 2*pi/rate*(83+49*sin(pi*u)-20*u+7*sin(119*t)+rumble*95)
            pulse = .53+.27*sin(phase)+.2*sin(phase*.54)
            sample = tanh(1.8*(rumble*4+low*1.7+.25*sin(phase*3)+.14*sin(phase*6)))
            sample *= pulse*min(t*14,1)*(1-u)**.64
        else:
            sample = (.65*sin(2*pi*(52*t+.93*(1-exp(-159*t))))+3*rumble+low)*exp(-8*t)
            sample += .46*hiss*exp(-42*t)
        samples.append(int(26800*max(-1,min(1,sample))*min(1,i/80,(length-t)*130)))
    with wave.open(str(root/(name+".wav")), "wb") as stream:
        stream.setparams((1,2,rate,0,"NONE","NONE"))
        stream.writeframes(samples.tobytes())
