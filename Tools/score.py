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
    # A single large Vorbis write can exhaust the encoder stack on macOS.
    channels = data.shape[1] if data.ndim == 2 else 1
    with sf.SoundFile(path, 'w', RATE, channels, subtype='VORBIS', compression_level=.58) as stream:
        for i in range(0,len(data),8192):
            stream.write(data[i:i+8192])
    x, rate = sf.read(path)
    assert rate == RATE and len(x)==len(data)
    db = lambda a: 20*np.log10(max(1e-10,np.max(np.abs(a))))
    print(f'{name}: {len(x)/RATE:.2f}s {path.stat().st_size} bytes, '
          f'{meter.integrated_loudness(x):.2f} LUFS, {db(signal.resample_poly(x,4,1,axis=0)):.2f} dBTP, '
          f'ends {db(x[[0,-1]]):.1f} dBFS, seam {db(x[-1]-x[0]):.1f} dBFS')


def chime(f, seconds):
    # Felt mallet on a wooden bar, with the upper partials dying away first.
    t = times(seconds)
    return sum(a*np.sin(2*pi*f*k*t)*np.exp(-d*t)
               for k,a,d in [(1,1,2.4),(2,.21,4),(3.96,.14,8),(9.08,.04,21)]
               )*(1-np.exp(-250*t))*np.minimum(1,(seconds-t)/.16)


def felt(f, duration):
    # A softly struck pair of strings. Slight detuning gives the tail a slow shimmer.
    t = times(duration)
    body = np.zeros_like(t)
    for k, weight in enumerate((1, .41, .18, .085, .042, .027, .012), 1):
        phase = 2*pi*t*f*k*np.sqrt(1+.00014*k*k)
        strings = .55*np.sin(phase)+.45*np.sin(phase*1.00093)
        body += weight*strings*np.exp(-t*(.47+.001*f+.18*(k-1)))
    hammer = .024*noise(len(t), 250, 2600)*np.exp(-45*t)
    return (body+hammer)*(1-np.exp(-170*t))*np.minimum(1,(duration-t)/.4)


def suite(name, pulse, harmony, lines):
    # A bar is one word. Dashes sustain the previous note, dots leave space.
    notes = dict(zip('abcdefghijklm', [55,57,59,61,62,64,66,67,69,71,73,74,76]))
    chords = {
        'D': (38,45,54,57,64), 'G': (43,50,55,59,62),
        'A': (45,52,57,61,64), 'B': (35,42,50,54,57),
        'E': (40,47,52,55,59), 'F': (42,49,54,57,61),
        'S': (45,52,57,62,64)
    }
    bars = lines.split()
    beats = len(bars[0])
    track = np.zeros((round(len(bars)*beats*pulse*RATE),2))

    def voice(at, pitch, length, gain, pan, instrument=pluck):
        f = 440*2**((pitch-69)/12)
        add(track, at+rng.normal(0,.006), instrument(f,length)*gain*rng.uniform(.94,1.05), pan)

    def bow(f, duration):
        return wind_note(f,duration,True)

    for bar, (key, phrase) in enumerate(zip(harmony,bars,strict=True)):
        assert len(phrase)==beats, (name,bar,phrase)
        chord = chords[key]
        start = bar*beats*pulse
        arc = .78+.22*np.sin(pi*(bar%8)/8)
        # Each piece has its own metre, accompaniment and change of soloist.
        if name=='FjordLights':
            voice(start,chord[0],pulse*7.7,.20*arc,-.14,bow)
            voice(start+.08,chord[1],pulse*7.2,.087,.23,bow)
            for i,n in enumerate([2,3,4] if bar%4!=3 else [2]):
                voice(start+i*.13,chord[n],2.65,.32,-.36)
            if bar%2==0:
                voice(start+5*pulse,chord[3]+12,2.7,.12,.43,chime)
            lead = chime if bar<4 or bar>=20 else wind_note
        elif name=='Snowmelt':
            # Leave every fourth bass attack out so the piano can ring alone.
            if bar%4!=3:
                voice(start,chord[0]+12,4.6,.38*arc,-.26,felt)
                voice(start+.11,chord[1]+12,4.2,.19*arc,-.08,felt)
            if 5<=bar<13:
                voice(start,chord[0],pulse*7.8,.075,.22,bow)
            if bar in (3,7,11):
                voice(start+.04,notes[phrase[0]]+12,2.8,.07,.38,chime)
            lead = felt
        elif name=='Footbridge':
            # A quiet six-beat walk, with the answering line crossing the stereo field.
            for j,n in enumerate((0,2,1,3)):
                if bar%4==3 and j>0:
                    break
                voice(start+j*pulse,chord[n],2.65,.43 if j==0 else .19,-.33)
            if 6<=bar<18:
                voice(start+.055,chord[1],5*pulse,.085,.05,bow)
            lead = wind_note if 8<=bar<16 else felt
        elif name=='Cloudberries':
            # Leave the piano in front. Chimes double its opening, never interrupt it.
            voice(start,chord[0],pulse*7.65,.083*arc,-.16,bow)
            if bar%4!=3:
                voice(start+.08,chord[1],3.2,.28,-.35)
                voice(start+4*pulse,chord[2],2.65,.16,-.35)
            if bar in (0,4,12):
                voice(start,notes[phrase[0]]+12,2.4,.085,.38,chime)
            lead = felt
        elif name=='Loom':
            voice(start,chord[0],1.6,.7,-.12)
            for beat in (2,4):
                if beat==4 and bar%4==3:
                    continue
                for n in (2,3):
                    voice(start+beat*pulse+.021*n,chord[n],.85,.21,-.37)
            if 8<=bar<24:
                voice(start,chord[1],pulse*5.5,.11,.21,bow)
            lead = wind_note if 8<=bar<16 or bar>=24 else pluck
        elif name=='Tide':
            for j,n in enumerate(([0,1,3,2,4,1,2,3],[0,2,1,4,3,2,1,2])[bar%2]):
                if bar%4==3 and j>=5:
                    break
                voice(start+j*pulse,chord[n],1.9,.54 if j==0 else .22,-.38+n*.09)
            if 4<=bar<28:
                voice(start,chord[0],pulse*7.6,.12,-.16,bow)
            lead = bow if 8<=bar<24 else chime
        else:
            voice(start,chord[0],2.6,.57,-.15)
            voice(start+pulse,chord[1],2.4,.33,.32)
            if bar%4!=3:
                voice(start+pulse*3,chord[2],2.5,.18,-.34,chime)
            if 4<=bar<20:
                voice(start+.09,chord[3],pulse*5.45,.087,-.29,bow)
            lead = pluck if bar<8 or bar>=16 else wind_note
        for beat, note in enumerate(phrase):
            if note in '.-':
                continue
            span = 1
            while beat+span<beats and phrase[beat+span]=='-':
                span += 1
            length = pulse*span
            if lead==felt:
                length = max(length+1.6,3.8)
            elif lead in (pluck,chime):
                length = max(length+1.1,1.8)
            gain = .34 if lead==felt else .52 if lead==pluck else .26 if lead==chime else .22
            voice(start+beat*pulse,notes[note],length,gain*arc,.17,lead)
    return room(track)


def new_music():
    global rng
    rng = np.random.default_rng(7463)
    # Lights on the Fjord. Suspended fifths under a slow, rising whistle.
    render('FjordLights',suite('FjordLights',.37,'DGBSDEGA' 'BGDEGASD' 'GDBEGASD', """
        e---..g- h----.e- c---f-g- f-----.. i---g-e- f---h-j- i-h-e--- f-----..
        g---i-j- l----.j- i---g--- f---e-c- e---h--- i---k--- l---i-f- e-----..
        h---j-i- g----.e- c---e-g- f---c--- a---c-e- d---f-i- e---f--- e-----..
    """),-23)
    # The Weaver's Waltz. A bouncing bass with a plucked answer to the flute.
    render('Loom',suite('Loom',.29,'DGDAEGAD' 'BFGDEGSA' 'GDBAEFGA' 'DGDAEGAD', """
        e-g-ig h-e-c- b-egig f---.. c-f-hf e-c-a- b-d-f- e---..
        g-ij-i g-f-b- c-eh-j i---g- f-h-jh e-h-j- i-fe-- d---..
        h-j-lj i-g-e- c-eg-j i-f-d- f-h-jh g-ib-- c-eh-e f---..
        i-g-e- h-j-h- g-ige- f---b- c-ef-h j-he-c d-fi-f e---..
    """),-22)
    # Turning Tide. A bowed melody in four over alternating broken chords.
    render('Tide',suite('Tide',.255,'BEGDFGSA' 'BGDAEGFB' 'GEDABGSA' 'BEGDGASD', """
        c---..e- f---c--- e---h--- g-----.. b---g-i- j---h-e- f---e--- d-----..
        g----.i- j---l-j- i---g-e- f-----.. h---f-e- c---e-h- g---f--- c-----..
        j---i-h- f----.h- i---l--- k---i--- j---g-f- e---c--- b---e--- f-----..
        c---e-g- h---f--- e---h-j- i-----.. h---e--- d---b--- e---f--- e-----..
    """),-22)
    # Hearth Embers. A spare, low duet with room for the evening birds.
    render('Embers',suite('Embers',.45,'GEBDGESD' 'EBGDFGEA' 'BGADEGSD', """
        c--e-- f---.. g-e-c- b---.. a--c-e f---.. b--e-f e---..
        f--h-- g---e- h-j-h- i---.. g-f-b- c--e-- f---c- b---..
        c--g-e h---.. f--d-- e---b- c--f-- e-c-a- b--f-- e---..
    """),-22)


def quiet_music():
    global rng
    rng = np.random.default_rng(41372)
    # Snowmelt. Each answer comes to rest one step lower: F sharp, E, then D.
    question = '.j--h-e- ..g---i-'
    render('Snowmelt',suite('Snowmelt',.52,'GDBFGDGS' 'EBGAGDAD', f"""
        {question} l---j-i- g---....
        {question} j---h-g- f---....
        .f--h-j- ..i---l- j---h-e- f---....
        {question} i---f-d- e---....
    """),-22)
    # Across the Footbridge. Piano, whistle, then piano take the same four-bar walk.
    walk = 'g-ij-- i--g-e h-g-f- e---..'
    render('Footbridge',suite('Footbridge',.43,'DBGDGESA' 'DBGDGBEA' 'DBGDGESD', f"""
        {walk} h-j-l- j--h-f i-g-e- f---..
        {walk} h-j-l- j--i-g h-g-f- d---..
        {walk} h-j-l- j--h-f i-f-g- e---..
    """),-22)
    # Cloudberry Hill. Repeat the two-bar call, climb above it, then settle on D.
    call = 'e-gi--g- h--ge---'
    render('Cloudberries',suite('Cloudberries',.49,'DGBADGES' 'BFGADGSD', f"""
        {call} g-ij--i- f---....
        {call} f-hj--h- i---....
        j-il--j- i--gf--- h-gf--e- f---....
        {call} f-ei--f- e---....
    """),-22)


if __name__ == '__main__':
    render('Rowan',song(),-22)
    render('Birches',woodland(),-34)
    render('Brook',brook(),-33)
    new_music()
    quiet_music()
