# /// script
# requires-python = ">=3.11"
# dependencies = ["numpy==2.5.5", "scipy==1.18.1", "soundfile==0.14.0", "pyloudnorm==0.2.0"]
# ///
"""uv run Tools/score.py — original music and field sounds, synthesised offline."""
from pathlib import Path
import numpy as np
from scipy import signal
import soundfile as sf
import pyloudnorm as loudness

RATE = 32000
ROOT = Path(__file__).resolve().parents[1] / 'Assets' / 'Resources'
rng = np.random.default_rng(9521)
pi = np.pi


def times(seconds):
    return np.arange(round(seconds * RATE)) / RATE


def noise(n, low, high):
    filt = signal.butter(2, (low, high), btype='bandpass', fs=RATE, output='sos')
    x = signal.sosfilt(filt, rng.normal(size=n))
    return x / x.std()


def add(track, start, x, pan=0):
    # Wrap every note, including its release, into the next cycle.
    i = round(start * RATE) % len(track)
    count = min(len(x), len(track) - i)
    stereo = x[:, None] * np.sqrt([.5-.5*pan, .5+.5*pan])
    track[i:i+count] += stereo[:count]
    track[:len(x)-count] += stereo[count:]


def room(x):
    t = times(2.4)
    for channel in range(2):
        impulse = noise(len(t), 120, 4200)*np.exp(-3.4*t)
        impulse[t < .029] = 0
        impulse *= .21 / np.linalg.norm(impulse)
        for delay, gain in [(.016,.09),(.037,.08),(.072,.055)]:
            impulse[int((delay + channel*.003)*RATE)] += gain
        reflection = signal.fftconvolve(.7*x[:, channel]+.3*x[:, 1-channel], impulse)
        x[:, channel] += reflection[:len(x)]
        x[:len(impulse)-1, channel] += reflection[len(x):]
    return x


def pluck(f, duration):
    # Fingered string. Overtones disperse slightly and die faster than the fundamental.
    t = times(duration)
    position = rng.uniform(.15,.26)
    x = np.zeros_like(t)
    for k in range(1, min(18, int(8600/f))):
        phase = 2*pi*f*k*np.sqrt(1+.000031*k*k)*t
        x += (np.sin(phase)*np.sin(pi*k*position) / k**1.28
              * np.exp(-t*(1.15+.35*k+.0013*f)))
    x += .04*noise(len(t),650,4200)*np.exp(-75*t)
    return x*(1-np.exp(-500*t))*np.minimum(1,(duration-t)/.095)


def wind_note(f, duration, bowed=False):
    t = times(duration+.16)
    vibrato = np.sin(2*pi*rng.uniform(4.6,5.2)*t)*np.minimum(.003,t*.006)
    drift = .0013*np.sin(pi*t*2.7)-.011*np.exp(-42*t)
    phase = np.cumsum(2*pi*f*(1+vibrato+drift)/RATE)
    harmonics = [1,.39,.27,.11,.08,.04,.05] if bowed else [1,.17,.091,.022,.015]
    x = sum(a*np.sin((k+1)*phase+.31*k) for k,a in enumerate(harmonics))
    x += (.032 if bowed else .045)*noise(len(t),f*1.5,min(6400,7*f))
    attack = .22 if bowed else .05
    return x*(1-np.exp(-t/attack))*np.exp(-17*np.maximum(0,t-duration)) * np.minimum(1,(t[-1]-t)/.065)


def song():
    # Rowan at the ford. Two related 16-bar phrases in lilting 6/8.
    pulse = .29
    track = np.zeros((round(32*6*pulse*RATE),2))
    chords = {
        'D': (38,45,54,57,62), 'G': (43,50,55,59,62),
        'A': (45,52,57,61,64), 'B': (35,47,54,59,62),
        'E': (40,47,55,59,64), 'F': (42,49,54,57,61),
        'S': (45,52,57,62,64)
    }
    progression = 'DGBADGEA' 'BFGDEGSD' 'GDBAEDSA' 'BFGDEGAD'
    # Each tuple is a sequence of (MIDI note, duration in eighths). Zero is a rest.
    melody = [
        [(0,4),(62,1),(64,1)], [(67,3),(66,2),(62,1)],
        [(59,3),(62,2),(66,1)], [(64,4),(0,2)],
        [(69,2),(66,1),(62,3)], [(59,2),(57,1),(55,2),(59,1)],
        [(64,3),(67,2),(66,1)], [(64,4),(0,2)],
        [(66,2),(69,1),(71,3)], [(69,3),(66,2),(64,1)],
        [(62,1),(64,1),(67,1),(71,2),(69,1)], [(66,4),(0,2)],
        [(64,2),(62,1),(59,2),(57,1)], [(55,2),(59,1),(62,3)],
        [(64,3),(62,2),(61,1)], [(62,5),(0,1)],
        [(0,3),(59,2),(62,1)], [(66,3),(69,3)],
        [(71,2),(69,1),(66,2),(62,1)], [(64,3),(61,2),(57,1)],
        [(59,3),(64,2),(67,1)], [(66,2),(64,1),(62,2),(66,1)],
        [(69,3),(74,2),(71,1)], [(69,4),(0,2)],
        [(66,1),(69,1),(71,1),(74,3)], [(73,3),(69,2),(66,1)],
        [(67,2),(66,1),(62,2),(59,1)], [(57,4),(0,2)],
        [(59,2),(62,1),(64,2),(66,1)], [(67,3),(62,3)],
        [(61,2),(59,1),(57,3)], [(62,4),(0,2)]
    ]

    def freq(midi):
        return 440*2**((midi-69)/12)

    for bar, (key, phrase) in enumerate(zip(progression, melody, strict=True)):
        chord = chords[key]
        start = bar*6*pulse
        arc = .82+.21*np.sin(pi*(bar%8)/8)+(.1 if bar in range(17,28) else 0)
        pattern = ([0,2,3,1,4,2], [0,1,4,2,3,1], [0,3,2,1,3,4])[bar%3]
        for j, index in enumerate(pattern):
            if (bar%4==3 and j==5) or (bar==31 and j>2):
                continue
            gain = [.72,.39,.33,.51,.34,.27][j]*rng.uniform(.89,1.08)
            add(track,start+j*pulse+rng.normal(0,.009),
                pluck(freq(chord[index]),2.1)*gain*arc,-.28+.07*index)
        if 3 < bar < 31 and bar != 15:
            bass = chord[0] - (12 if chord[0]>=43 else 0)
            add(track,start+.03,wind_note(freq(bass),pulse*5.6,True)*.125*arc,.22)
        beat = 0
        for note, span in phrase:
            if note:
                at = start+beat*pulse+rng.normal(0,.01)
                gain = arc*rng.uniform(.91,1.04)*(.85 if span==1 else 1)
                if bar < 4 or 16 <= bar < 18 or bar==31:
                    add(track,at,pluck(freq(note),1.9)*.69*gain,.29)
                else:
                    add(track,at,wind_note(freq(note),pulse*span-.038)*.183*gain,.18)
            beat += span
        assert beat==6
    return room(track)


def woodland():
    # Filtered gusts are crossfaded before adding distant bird exchanges.
    t = times(33)
    track = np.zeros((len(t),2))
    for channel in range(2):
        gust = .65+.13*np.sin(1.09*t+channel)+.18*np.sin(.39*t)
        track[:,channel] = (.63*noise(len(t),90,460) + .43*noise(len(t),370,1210)
                            + .14*noise(len(t),1600,5400))*gust
    track = overlap(track)
    for start,pan,f in [(1.2,-.63,1860),(4.1,.55,2280),(12.3,.28,1730),(20.5,-.4,2060),(24.8,.66,1480)]:
        for i in range(rng.integers(2,5)):
            t = times(rng.uniform(.11,.29))
            u = t/t[-1]
            pitch = f*(1+.14*i+.38*np.sin(pi*u)-.19*u+.037*np.sin(22*u))
            phase = np.cumsum(pitch)*2*pi/RATE
            chirp = np.sin(pi*u)**2*(np.sin(phase)+.09*np.sin(2*phase))
            add(track,start,chirp*rng.uniform(.29,.64),pan)
            start += t[-1]+rng.uniform(.07,.22)
    return room(track)


def overlap(x):
    n = 2*RATE
    phase = np.linspace(0,pi/2,n)[:,None]
    x[:n] = np.sin(phase)*x[:n]+np.cos(phase)*x[-n:]
    return x[:-n]


def brook():
    t = times(21)
    bed = (.5*noise(len(t),165,900)+.31*noise(len(t),700,3100)+.16*noise(len(t),2900,6800))
    bed *= (.78+.07*np.sin(3*t)+.06*np.sin(4.17*t))
    x = overlap(bed[:,None]).ravel()
    for _ in range(960):
        t = times(.092)
        f = rng.uniform(380,2100)
        drop = np.sin(2*pi*f*t*(1+.68*t))*np.exp(-62*t)*(1-np.exp(-640*t))
        i = rng.integers(0,len(x)-len(t))
        x[i:i+len(t)] += drop*rng.uniform(.06,.68)
    return x


def render(name, data, target):
    meter = loudness.Meter(RATE)
    # A short taper keeps the stored endpoints quiet after lossy encoding.
    ramp = np.sin(np.linspace(0,pi/2,round(.008*RATE)))**2
    if data.ndim == 2:
        ramp = ramp[:,None]
    data[:len(ramp)] *= ramp
    data[-len(ramp):] *= ramp[::-1]
    data *= 10**((target-meter.integrated_loudness(data))/20)
    path = ROOT/(name+'.ogg')
    sf.write(path,data,RATE,subtype='VORBIS',compression_level=.58)
    x, rate = sf.read(path)
    assert rate == RATE and len(x)==len(data)
    db = lambda a: 20*np.log10(max(1e-10,np.max(np.abs(a))))
    print(f'{name}: {len(x)/RATE:.2f}s {path.stat().st_size} bytes, '
          f'{meter.integrated_loudness(x):.2f} LUFS, {db(signal.resample_poly(x,4,1,axis=0)):.2f} dBTP, '
          f'ends {db(x[[0,-1]]):.1f} dBFS, seam {db(x[-1]-x[0]):.1f} dBFS')


if __name__ == '__main__':
    render('Rowan',song(),-22)
    render('Birches',woodland(),-34)
    render('Brook',brook(),-33)
