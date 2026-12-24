"""닫힌 문 너머. A 32-second piano and bowed-string round, with a synchronized night layer.
From the project root run tools/echo_lines.ps1 using the offline Korean voice, then this file.
"""
import subprocess
import wave
import numpy as np
import keeper_music as m

m.bus = np.zeros(m.N)
melody = [(76,74,71),(67,71,74),(76,79,78),(74,71,0),
          (72,76,74),(71,67,64),(66,71,69),(63,66,0),
          (76,74,71),(67,64,71),(78,76,74),(71,69,67),
          (64,67,72),(71,74,71),(69,67,66),(63,59,0)]
bass=[40,36,43,38,33,36,42,35,40,36,38,43,33,36,42,35]
for j,(lo,notes) in enumerate(zip(bass,melody)):
    at=j*2
    m.piano(at,lo,2.77,.30)
    for k,n in enumerate(notes):
        if n:
            m.piano(at+[0,.5,1.27][k],n,1.96,[.46,.18,.32][k])
            m.piano(at+[.42,.92,1.69][k],n-12,1.43,.103)
    if j%2==0:
        m.bow(at+.06,notes[0]-12,2.78,.33)
        m.bow(at+2.33,notes[-1]-12,1.53,.21)
    m.drum(at,62,.44)
    m.drum(at+.43,71,.23)
m.save('EchoDoor')
m.bus.fill(0)
for j,lo in enumerate(bass):
    at=j*2
    for k,v in enumerate([.88,.28,.54,.75,.35,.21,.73,.13]):
        m.drum(at+k*.25,[51,120,145,86,153,82,114,82][k],v)
    m.bow(at,lo+12,2.37,.56)
    m.piano(at+.74,lo+19,1.42,.27)
    if j%2:m.piano(at+1.5,lo+25,1.35,.24)
m.save('EchoNight')

def write(name, samples):
    with wave.open(str(m.root/'Assets/Resources/Combat'/(name+'.wav')),'wb') as w:
        w.setparams((1,2,m.sr,0,'NONE',''))
        w.writeframes((samples*28900/max(.001,np.max(np.abs(samples)))).astype('<i2').tobytes())
    print(name,len(samples)/m.sr)

for i in range(5):
    src=m.root/'tmp'/('echo-line%d.wav'%i)
    raw=subprocess.check_output(['ffmpeg','-loglevel','error','-i',str(src),'-af',
        'highpass=f=95,lowpass=f=7100,acompressor=threshold=0.075:ratio=3,atempo=1.05',
        '-ar',str(m.sr),'-ac','1','-f','f32le','-'])
    dry=np.frombuffer(raw,dtype='<f4')
    dry=dry[:np.where(np.abs(dry)>.004)[0][-1]+720]
    out=np.zeros(len(dry)+m.sr)
    out[:len(dry)]=dry
    for delay,volume,rate in [(.026,.22,.993),(.121,.19,1.003),(.284,.20,.98),(.47,.123,1),(.84,.067,1)]:
        at=round(delay*m.sr)
        out[at:at+len(dry)]+=volume*np.interp(np.arange(len(dry))*rate,np.arange(len(dry)),dry)
    if i<3:
        t=np.arange(len(dry))/m.sr
        out[:len(dry)]+=.25*np.interp(t*m.sr*(.866 if i<2 else .73),np.arange(len(dry)),dry)*np.minimum(t*.65,1)
    write('Mother%d'%i,out)
t=np.arange(m.sr*2)/m.sr
a=2*np.pi*(112*t+62*(1-np.exp(-9*t)))
write('Resonance',(.62*np.sin(a)+.29*np.sin(2.013*a)+.23*np.sin(3.31*a)+.13*np.sin(4.05*a))*
      np.exp(-2.82*t)*np.minimum(1,t*28))
