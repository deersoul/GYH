"""Render original, deterministic combat sounds. Requires only NumPy."""
from pathlib import Path
import wave
import numpy as np

rate=44100
root=Path(__file__).resolve().parents[1]
out=root/'Assets/Resources/Combat'
out.mkdir(exist_ok=True)
rng=np.random.default_rng(1786)
sounds={}
def begin(seconds):
    global t
    t=np.arange(round(seconds*rate))/rate

def env(decay,delay=0,attack=.002):
    x=np.maximum(t-delay,0.)
    return (1-np.exp(-x/attack))*np.exp(-x/decay)

def tone(hertz,drop=0,bend=.03):
    return np.sin(2*np.pi*(hertz*t+drop*bend*(1-np.exp(-t/bend))))

def noise(center,width):
    freq=np.fft.rfftfreq(len(t),1/rate)
    a=np.fft.rfft(rng.standard_normal(len(t)))*np.exp(-((freq-center)/width)**2)
    y=np.fft.irfft(a,n=len(t))
    return y/np.std(y)

def wood(pitch):
    return (tone(pitch,60)*env(.048)+.42*tone(pitch*2.56,49)*env(.029)
            +.24*tone(pitch*4.03)*env(.022)+.19*noise(1900,1700)*env(.012))

def bell(f):
    return sum(tone(f*ratio)*env(life,attack=.007)*gain for ratio,life,gain in
               [(1,.32,1),(1.002,.29,.32),(2.015,.25,.28),(2.76,.14,.21),(5.12,.07,.11)])

def save(name,y,peak):
    # Tiny early reflections off the walls of the inn.
    for ms,gain in [(29,.067),(54,.046),(85,.028)]:
        k=round(rate*ms/1000)
        y[k:]+=y[:-k]*gain
    y=np.tanh(y/np.percentile(abs(y),99.85)) * peak
    y*=np.clip((t[-1]-t)/.048,0,1)
    sounds[name]=y
    write(out/(name+'.wav'),y)

def write(path,y):
    with wave.open(str(path),'wb') as f:
        f.setparams((1,2,rate,0,'NONE',''))
        f.writeframes((np.clip(y,-1,1)*32767).astype('<i2').tobytes())

begin(.32)
save('Step',wood(138)+.39*noise(380,470)*env(.045)+.12*noise(1150,1200)*env(.048,.044),.32)
begin(.5)
save('Throw',.46*noise(4100,3000)*env(.023)+noise(980,650)*env(.052,.031,.027)
     +.39*tone(400,680,.092)*env(.053,.026)+.28*noise(2100,1300)*env(.046,.079),.52)
begin(.61)
save('Strike',tone(74,280,.024)*env(.087)+.49*noise(800,1280)*env(.039)+
     .2*noise(3800,2000)*env(.018,.009)+.4*bell(1174.66)*env(.21,.015),.71)
begin(.77)
save('Roll',noise(780,680)*env(.102,0,.07)+.48*noise(2430,1720)*env(.081,.075,.061)
     +.51*tone(72,130,.06)*env(.12,.08)+.64*np.roll(wood(107),int(rate*.358)),.5)
begin(.56)
save('Oar',wood(317)+.27*tone(172)*env(.087)+.11*noise(760,420)*env(.056),.57)
begin(1.31)
water=(.6*noise(480,410)+.31*noise(1700,1680)+.21*noise(5800,3600))*env(.215,0,.022)
for i in range(37):
    water+=.12*tone(rng.uniform(900,3600))*env(.017,rng.uniform(.032,.61))
save('Wave',water+tone(52,95,.074)*env(.137),.65)
begin(.62)
save('Hurt',tone(61,190,.045)*env(.102)+.51*noise(220,260)*env(.095)+.41*wood(111),.72)
begin(1.7)
save('Lotus',tone(68,160)*env(.21)+.24*noise(540,720)*env(.15,0,.044)
     +.59*bell(587.33)+.48*np.roll(bell(880),round(rate*.055))
     +.36*np.roll(bell(1174.66),round(rate*.11)),.69)
begin(.93)
save('Brand',.7*noise(660,510)*env(.1,0,.07)+.2*noise(3800,2500)*env(.166,.046,.07)
     +.42*tone(587,-390,.12)*env(.141,.022)+.52*bell(440),.59)
begin(.46)
save('Ember',.55*noise(1640,1600)*env(.051)+tone(110,270)*env(.064)+.21*bell(880),.38)
# Rising D minor figure, with a soft tail to sit under the next attack.
begin(1.85)
chime=np.zeros_like(t)
for start,note,gain in [(0,587.33,.56),(.12,880,.5),(.24,1174.66,.4),(.41,1396.91,.28)]:
    k=round(rate*start)
    chime[k:]+=bell(note)[:len(t)-k]*gain
save('LevelUp',chime,.54)
# A breath of silk, two struck jade notes and a low wooden heel on the return.
begin(1.16)
save('Perfect',noise(2700,1900)*env(.067,0,.018)*.21
     +.31*wood(226)+.55*bell(880)+.42*np.roll(bell(1318.51),round(.062*rate))
     +.17*noise(522,372)*env(.15,.03,.044),.67)
begin(.72)
save('Counter',.68*wood(186)+tone(82,212,.029)*env(.132)
     +.34*noise(1740,1550)*env(.034,.009)+.24*bell(659.25),.72)
demo=np.zeros(8*rate)
for offset,key in [(.16,'Step'),(.49,'Step'),(1,'Throw'),(1.56,'Strike'),(2.2,'Oar'),(2.54,'Oar'),(2.88,'Oar'),
                   (3.1,'Roll'),(3.3,'Wave'),(4.27,'Lotus'),(5.39,'Brand'),(5.59,'Ember'),(6.59,'Ember'),(7.59,'Ember')]:
    i=int(rate*offset)
    length=min(len(demo)-i,len(sounds[key]))
    demo[i:i+length]+=sounds[key][:length]
preview=root/'output/unity/Lotus'
preview.mkdir(exist_ok=True,parents=True)
write(preview/'combat-sounds.wav',demo*.84)
