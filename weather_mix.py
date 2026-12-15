"""Offline mastering only. Pass the Console Weather v2 out directory. Requires NumPy."""
from pathlib import Path
import sys, wave
import numpy as np

rate = 24000
frames = rate*32
dest = Path(__file__).parent/'Weather'
dest.mkdir(exist_ok=True)
def bed(name, low, high):
    with wave.open(str(Path(sys.argv[1])/(name+'_loop.wav')), 'rb') as f:
        assert f.getparams()[:4] == (2,3,48000,frames*2)
        raw=np.frombuffer(f.readframes(frames*2), 'u1').reshape(-1,3).astype(np.int32)
    data=(raw @ np.array([1,256,65536],np.int32) << 8 >> 8).reshape(-1,2)
    # Circular lowpass before decimation. No silence, filter transient or encoder delay.
    freqs=np.fft.rfftfreq(len(data),1/48000)
    filt=(1-np.exp(-(freqs/low)**2))/(1+(freqs/high)**4)
    filt*=np.clip((11500-freqs)/2000,0,1)
    x=np.fft.irfft(np.fft.rfft(data,axis=0)*filt[:,None],axis=0)[::2]
    return x/x.std()

def voice(start,key,length,vel,pan,kind):
    t=np.arange(int(rate*length))/rate
    phase=2*np.pi*440*2**((key-69)/12)*t
    u=t/length
    if kind=='crystal':
        env=(1-np.exp(-80*t))*np.exp(-5*u)*(1-u)
        y=np.sin(phase)+.31*np.sin(2.007*phase)*np.exp(-6*u)+.16*np.sin(3.99*phase)
    elif kind=='eave':
        env=(1-np.exp(-460*t))*np.exp(-7*u)*(1-u)
        y=np.sin(phase+.58*np.sin(phase*2)*env)+.25*np.sin(phase*1.502)
    else:
        env=np.sin(np.pi*u)**2
        y=.58*np.sin(phase+.43*np.sin(10*t))+.42*np.sin(phase*1.004)+.09*np.sin(phase*3)
    event=np.round(y*128)/128*env*vel
    ix=(round(start*rate)+np.arange(len(t)))%frames
    lead[ix]+=event[:,None]*np.sqrt([1-pan,1+pan])

for slug,low,high,loudness in [
    ('wind_soft',120,2700,394),('wind_heavy',135,2300,556),
    ('rain_soft',160,4600,445),('rain_heavy',150,3600,614),
    ('powderfall',90,3300,436),('twinkle_snow',95,4000,462)]:
    x=bed(slug,low,high)
    lead=np.zeros_like(x)
    strong=slug.endswith('heavy')
    if slug.startswith('wind'):
        # More air than whistle. Distant pitched swells travel from left to right.
        t=np.arange(frames)/rate
        gusts=[(4,5,57),(14,3,62),(25,6,64)] if strong else [(6,6,62),(23,5,69)]
        env=.78
        for a,d,key in gusts:
            g=np.sin(np.pi*np.clip((t-a)/d,0,1))**2
            env+=g*(.65 if strong else .42)
            voice(a,key,d,.38,-.52,'reed')
            voice(a+.85,key+7,d*.76,.23,.48,'reed')
        x*=env[:,None]
    elif slug.startswith('rain'):
        # Scattered resonant roof tiles. Let the underlying patter carry the pulse.
        rng=np.random.default_rng(451 if strong else 224)
        for t in rng.uniform(0,32,74 if strong else 35):
            voice(t,rng.choice([62,69,74,76,78,81])-(5 if strong else 0),
                  rng.uniform(.12,.31),rng.uniform(.46,1.22),rng.uniform(-.7,.7),'eave')
    else:
        # A slowly turning music box over Powderfall. Twinkle's celesta keeps the
        # upper voice at night while a slower counterline answers underneath.
        day=[(1,74),(2.5,78),(3.5,81),(6,76),(9,71),(11,74),(12,78),(14.5,76),
             (17,79),(18.5,83),(20,81),(22,74),(25,76),(26.5,81),(28,83),(30.5,81)]
        night=[(0,62),(3.5,69),(5,66),(7.5,64),(8,59),(10.5,66),(13,71),(15,69),
               (16,57),(18,64),(20,69),(22,71),(24,62),(26,69),(28,76),(30,74)]
        for i,(at,key) in enumerate(day if slug=='powderfall' else night):
            voice(at,key,3.8,1.38 if slug=='powderfall' else .84,.3*(-1)**i,'crystal')
            if i%4==2: voice(at+.375,key+7,2,.33,.5,'crystal')
    x+=lead+.23*np.roll(lead[:,::-1],rate*3//8,axis=0)+.1*np.roll(lead,rate*3//4,axis=0)
    pcm=np.rint(x*loudness/x.std()).astype('<i2')
    seam=abs(pcm[0]-pcm[-1]).max()
    typical=np.percentile(abs(np.diff(pcm,axis=0)),99.99)
    print(slug,'peak',abs(pcm).max(),'seam',seam,'99.99%',typical)
    assert seam<typical and abs(pcm).max()<6000
    with wave.open(str(dest/(slug+'.wav')),'wb') as w:
        w.setparams((2,2,rate,frames,'NONE','NONE'))
        w.writeframes(pcm.tobytes())
