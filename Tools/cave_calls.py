"""Rebuild original mono cave sounds with Python's standard library."""
from math import exp, pi, sin, tanh
from pathlib import Path
from random import Random
import struct
import wave

RATE = 24000


def call(name, length, pitch, fall, flutter):
    noise = Random(name)
    phase = low = previous = throat_low = 0
    samples = []
    for i in range(round(length * RATE)):
        t = i / RATE
        u = t / length
        air = noise.uniform(-1, 1)
        low += .13 * (air - low)
        envelope = min(1, t * 55) * (1 - u**3)
        if name == 'SpiderHiss':
            # Accelerating jaw snaps break into a rasping, descending shriek.
            snap = sum(exp(-68 * (t - onset)) for onset in
                       (.012, .123, .21, .274, .32, .356) if t >= onset)
            phase += 2*pi*(710 + 440*sin(pi*u**.56) + 115*sin(82*t) + 175*low)/RATE
            rasp = sin(phase + 1.4*sin(.49*phase)) + .44*sin(phase*2.03)
            hiss = (air - previous)*(.17 + .31*sin(pi*u))
            value = tanh(hiss + snap*(.81*sin(phase*2.7) + .62*air)
                         + .34*rasp*min(1, t*4)*(.72 + .28*sin(177*t)))
        elif name == 'TrollGrowl':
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
        previous = air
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
    call('SpiderHiss', .76, 0, 0, 0)
    call('WardenSnarl', .55, 160, -80, 56)
    call('VaultRoar', .95, 55, 40, 74)

    call('WardenBellow', 1.18, 59, 24, 78)
    call('WardenGrunt', .33, 54, 74, 115)
    impact('QuakeCrash', 1.1, True)
    impact('ClubThud', .42, False)
