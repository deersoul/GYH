"""월하의 자장가. Original 16-bar piano loop using Salamander Grand Piano.
Sample credits and CC BY 3.0 attribution in art/audio/Salamander/CREDITS.txt.
"""
from pathlib import Path
import numpy as np
import soundfile as sf

root = Path(__file__).resolve().parents[1]
rate = 32000
audio = np.zeros((48 * rate, 2))
def note(start, pitch, length, level):
    key = round(pitch / 3) * 3
    name = ['C','Ds','Fs','A'][key % 12 // 3] + str(key // 12 - 1)
    raw, sr = sf.read(root / 'art/audio/Salamander' / (name + '.mp3'), frames=210000)
    t = np.arange(int(rate * length)) / rate
    pos = t * sr * 2**((pitch-key)/12)
    x = np.array([np.interp(pos, np.arange(len(raw)), ch) for ch in raw.T]).T
    fade = np.minimum(1, (length-t)/.72)**2 * np.minimum(t/.003, 1)
    x *= (level*fade/np.std(x[:10000]))[:,None]
    audio[(np.arange(len(x))+round(start*rate))%len(audio)] += x

# The first line and its answer return an octave apart.
song = [(50,69,72,74),(45,76,74,72),(46,69,67,65),(41,64,65,0),
        (43,67,69,72),(50,69,65,62),(46,65,64,60),(45,61,0,57),
        (50,57,60,62),(48,64,65,67),(46,69,72,74),(41,72,69,0),
        (43,70,69,67),(46,65,64,62),(45,64,61,57),(38,62,0,0)]
for i,(bass,*phrase) in enumerate(song):
    at = 3*i + .07*np.sin(i*np.pi/4)
    note(at, bass, 3.45, .27)
    note(at+.63, bass+7, 2.62, .145)
    if i%4 != 3:
        note(at+1.59, bass+12, 1.89, .118)
    for j,key in enumerate(phrase):
        if key:
            note(at+[.045,1.41,2.02][j],key,[2.05,1.18,1.66][j]+(1.3 if not phrase[2] else 0),
                 [.48,.32,.37][j]*(.85+.15*np.sin(i*.49)))
for delay in [.047,.109,.193,.251,.323,.42]:
    audio += .116*np.roll(audio[:,::-1],int(delay*rate),axis=0)
audio = np.tanh(audio*.34)
sf.write(root/'Assets/Resources/Lullaby.wav',audio*.81/np.max(abs(audio)), rate)
print(sf.info(root/'Assets/Resources/Lullaby.wav'))
