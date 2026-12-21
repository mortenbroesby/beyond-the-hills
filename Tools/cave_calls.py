"""Rebuild original mono cave warnings with Python's standard library."""
from math import exp, pi, sin, tanh
from pathlib import Path
from random import Random
import struct
import wave

RATE = 24000


def call(name, length, pitch, fall, flutter):
    noise = Random(name)
    phase = low = previous = 0
    samples = []
    for i in range(round(length * RATE)):
        t = i / RATE
        u = t / length
        air = noise.uniform(-1, 1)
        low += .13 * (air - low)
        envelope = min(1, t * 55) * (1 - u**3)
        if name == 'SpiderHiss':
            # A burst of mandible clicks above a falling hiss.
            click = exp(-48 * (t % .087))
            value = (air - previous) * (.16 + .34 * click) + .36 * click * sin(9200 * t)
        else:
            # Irregular vocal pulses, a resonant throat and breath.
            hz = pitch + fall * (1 - u) + 6 * sin(27 * t) + 16 * low
            phase += 2 * pi * hz / RATE
            throat = sin(phase) + .6 * sin(phase * 2) + .33 * sin(phase * 5 + sin(11 * t))
            value = tanh(throat + low * 1.8) * (.65 + .24 * sin(flutter * t))
            if name == 'VaultRoar':
                value = value * (.62 + .38 * sin(14 * t)) + .24 * sin(phase * .51)
        previous = air
        samples.append(round(18500 * envelope * value))
    path = Path(__file__).resolve().parents[1] / 'Assets' / 'Resources' / (name + '.wav')
    with wave.open(str(path), 'wb') as out:
        out.setparams((1, 2, RATE, 0, 'NONE', ''))
        out.writeframes(struct.pack(f'<{len(samples)}h', *samples))


if __name__ == '__main__':
    call('TrollGrowl', .54, 72, 58, 95)
    call('SpiderHiss', .56, 0, 0, 0)
    call('WardenSnarl', .55, 160, -80, 56)
    call('VaultRoar', .95, 55, 40, 74)
