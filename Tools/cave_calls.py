"""Rebuild mono cave sounds with Python's standard library."""
from math import exp, pi, sin, tanh
from pathlib import Path
from random import Random
import struct
import wave

RATE = 24000


def spider():
    # Three CC0 mouth sounds by qubodup. See Tools/spider/README.md.
    mix = [0.] * round(.76 * RATE)

    def layer(name, start, speed, gain):
        with wave.open(str(Path(__file__).parent / 'spider' / (name + '.wav'))) as source:
            n = source.getnframes()
            samples = struct.unpack(f'<{n}h', source.readframes(n))
        offset = round(start * RATE)
        length = min(len(mix) - offset, int((n - 1) / speed))
        scale = gain / max(map(abs, samples))
        for i in range(length):
            pos = i * speed
            j = int(pos)
            sample = samples[j] + (pos - j) * (samples[j + 1] - samples[j])
            fade = min(1, i / 120, (length - 1 - i) / 1800)
            mix[offset + i] += sample * scale * fade

    layer('rattle', 0, 1.57, 1.15)
    layer('screech', .025, .70, 1.05)
    layer('hiss', .26, 1.04, .54)
    write('SpiderHiss', [round(23900 * tanh(1.55 * value)) for value in mix])


def call(name, length, pitch, fall, flutter):
    noise = Random(name)
    phase = low = throat_low = 0
    samples = []
    for i in range(round(length * RATE)):
        t = i / RATE
        u = t / length
        air = noise.uniform(-1, 1)
        low += .13 * (air - low)
        envelope = min(1, t * 55) * (1 - u**3)
        if name == 'TrollGrowl':
            # A guttural intake, then a broken growl with a second low register.
            hz = pitch + fall*(1-u) + 48*exp(-95*(t-.17)**2) + 9*sin(31*t) + 28*low
            phase += 2*pi*hz/RATE
            teeth = sin(phase*3 + .8*sin(phase*.52)) + .52*sin(phase*6.04)
            breath = low*(1.9 + .85*sin(phase)) + .16*air
            pulse = .76 + .16*sin(flutter*t + 1.3*sin(24*t)) + .08*sin(phase*.48)
            raw = pulse*tanh(.85*sin(phase) + .62*sin(.508*phase) + .54*teeth + breath)
            throat_low += .18 * (raw - throat_low)
            value = 1.15 * throat_low + .08 * air * pulse
        else:
            # Irregular vocal pulses, a resonant throat and breath.
            hz = pitch + fall * (1 - u) + 6 * sin(27 * t) + 16 * low
            if name == 'WardenBellow':
                hz += 42 * sin(pi * u**.62)
                envelope *= min(1, t * 9) * (1 - u**2)
            phase += 2 * pi * hz / RATE
            throat = sin(phase) + .6 * sin(phase * 2) + .33 * sin(phase * 5 + sin(11 * t))
            value = tanh(throat + low * 1.8) * (.65 + .24 * sin(flutter * t))
            if name == 'VaultRoar':
                value = value * (.62 + .38 * sin(14 * t)) + .24 * sin(phase * .51)
        samples.append(round(18500 * envelope * value))
    write(name, samples)


def impact(name, length, quake):
    # A descending strike, then a short woody knock or a longer tail of rubble.
    noise = Random(name)
    samples = []
    rumble = 0
    for i in range(round(length * RATE)):
        t = i / RATE
        air = noise.uniform(-1, 1)
        rumble += .056 * (air - rumble)
        pitch = 58 if quake else 102
        body = sin(2 * pi * (pitch * t + 3 * (1 - exp(-55*t))))
        crack = .63 * air * exp(-48*t)
        if quake:
            tail = (3 * rumble + .32 * sin(2*pi*123*t)) * exp(-3*t)
        else:
            tail = .43 * sin(2*pi*310*t) * exp(-24*t)
        value = tanh(body * exp(-9*t) + crack + tail)
        samples.append(round(26000 * value * min(1, t*900, (length-t)*20)))
    write(name, samples)


def write(name, samples):
    path = Path(__file__).resolve().parents[1] / 'Assets' / 'Resources' / (name + '.wav')
    with wave.open(str(path), 'wb') as out:
        out.setparams((1, 2, RATE, 0, 'NONE', ''))
        out.writeframes(struct.pack(f'<{len(samples)}h', *samples))


if __name__ == '__main__':
    call('TrollGrowl', .68, 51, 41, 79)
    spider()
    call('WardenSnarl', .55, 160, -80, 56)
    call('VaultRoar', .95, 55, 40, 74)

    call('WardenBellow', 1.18, 59, 24, 78)
    call('WardenGrunt', .33, 54, 74, 115)
    impact('QuakeCrash', 1.1, True)
    impact('ClubThud', .42, False)
