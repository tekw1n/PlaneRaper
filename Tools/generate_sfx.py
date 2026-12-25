#!/usr/bin/env python3
"""Synthesizes the 16-bit style sound effects into Assets/Audio/Sfx. Needs numpy.

Loudness is baked in: PEAK is the level of each clip in the mix, so frequent sounds are quiet and rare ones stand out.
"""
import sys
import wave
from pathlib import Path

import numpy as np

OUT = Path(__file__).resolve().parent.parent / "Assets" / "Audio" / "Sfx"
RATE = 44100
PEAK = {
    "Shot": 0.16, "FeverShot": 0.105, "Explosion_0": 0.42, "Explosion_1": 0.4, "Explosion_2": 0.46, "Shockwave": 0.64,
    "Hurt": 0.6, "CloseCall": 0.3, "Fever": 0.63, "SlowMoIn": 0.35, "SlowMoOut": 0.3, "GameOver": 0.45,
}
NOTE = {n: 440 * 2 ** ((i - 9) / 12) for i, n in enumerate(["C4", "C#4", "D4", "D#4", "E4", "F4", "F#4", "G4", "G#4", "A4", "A#4", "B4"])}


def time(seconds):
    return np.arange(int(seconds * RATE)) / RATE


def sweep(start, end, seconds, curve=1.0):
    """Exponential frequency slide. curve > 1 drops faster at the start."""
    t = np.linspace(0, 1, int(seconds * RATE))
    return start * (end / start) ** (t ** (1 / curve))


def square(freq, duty=0.5):
    phase = np.cumsum(freq) / RATE % 1
    return np.where(phase < duty, 1.0, -1.0) - (2 * duty - 1)  # without the DC part of narrow pulses


def triangle(freq):
    return 4 * np.abs(np.cumsum(freq) / RATE % 1 - 0.5) - 1


def saw(freq):
    return 2 * (np.cumsum(freq) / RATE % 1) - 1


def brass(freq):
    return saw(0.996 * freq) + saw(1.004 * freq) + 0.8 * square(freq / 2, 0.4)  # detuned pair over a lower octave


def noise(freq, seed):
    """Console noise: a new random level at every step of the clock frequency."""
    steps = np.cumsum(freq) / RATE
    return np.random.default_rng(seed).uniform(-1, 1, int(steps[-1]) + 2)[steps.astype(int)]


def decay(seconds, half_life, attack=0.002):
    t = time(seconds)
    return np.minimum(1, t / attack) * 0.5 ** (t / half_life)


def low_pass(x, cutoff):
    k = 1 - np.exp(-2 * np.pi * cutoff / RATE)
    y, state = np.empty_like(x), 0.0
    for i, v in enumerate(x):
        state += k * (v - state)
        y[i] = state
    return y


def drive(x, gain):
    """Soft clipping. The overtones it adds carry the weight that phone speakers cannot play below 250 Hz."""
    return np.tanh(gain * x / np.abs(x).max())


def mix(*layers):
    """layers: (samples, start in seconds)."""
    out = np.zeros(max(int(start * RATE) + len(x) for x, start in layers))
    for x, start in layers:
        at = int(start * RATE)
        out[at:at + len(x)] += x
    return out


def constant(freq, seconds):
    return np.full(int(seconds * RATE), float(freq))


def melody(notes, voice, half_life):
    """notes: (frequency, start, length) in seconds."""
    return mix(*((voice(constant(freq, length)) * decay(length, half_life), start) for freq, start, length in notes))


def explosion(seed, clock, length, half_life, cutoff, echo=0.0):
    # A crunchy burst over a short pitched thump. The thump lets the combo pitch be heard as a rising note.
    # It is the same in every variation, or the random pick would scramble the climb.
    burst = low_pass(noise(sweep(clock, 500, length, 2), seed) * decay(length, half_life), cutoff)
    burst /= np.abs(burst).max()
    thump = drive(triangle(sweep(NOTE["A4"], NOTE["A4"] / 2, 0.24, 3)) * decay(0.24, 0.06), 2)
    layers = [(burst, 0), (0.6 * thump, 0)]
    if echo:
        layers.append((echo * low_pass(burst, cutoff / 2), 0.09))
    return mix(*layers)


def sounds():
    c, d_sharp, e, f, g = (NOTE[n] for n in ("C4", "D#4", "E4", "F4", "G4"))
    soft_shot = lambda freq: triangle(freq) + 0.2 * square(freq)  # heard all the time, so mostly round
    body = lambda start, end, seconds: 0.8 * triangle(sweep(start, end, seconds)) * decay(seconds, 0.03, 0.004)
    yield "Shot", low_pass(soft_shot(sweep(850, 320, 0.09, 2)) * decay(0.09, 0.02, 0.006) + body(430, 300, 0.09), 2400)
    # Shorter than the 0.1 s between two Fever shots, so that a shot never cuts off the one before it.
    fever_shot = soft_shot(sweep(1450, 420, 0.088, 1.6)) + soft_shot(sweep(1470, 426, 0.088, 1.6))
    yield "FeverShot", low_pass(drive(fever_shot * decay(0.088, 0.024, 0.004) + 0.8 * body(560, 360, 0.088), 2), 3400)
    yield "Explosion_0", explosion(1, 14000, 0.24, 0.03, 9000)  # short and sharp
    yield "Explosion_1", explosion(2, 4500, 0.42, 0.09, 1300)  # long and warm
    yield "Explosion_2", explosion(3, 8000, 0.3, 0.025, 3500, echo=1.1)  # double hit
    slide = sweep(230, 50, 0.9, 2)
    boom = drive((triangle(slide) + low_pass(0.6 * square(2 * slide, 0.4) + 0.5 * square(4 * slide, 0.4), 1500)) * decay(0.9, 0.2), 2.5)  # overtones for phone speakers
    rush = low_pass(noise(sweep(3000, 9000, 0.9), 9), 1800) * np.sin(np.pi * np.minimum(1, time(0.9) / 0.5)) ** 2
    crack = noise(sweep(12000, 900, 0.9, 3), 5) * decay(0.9, 0.05)
    spark = noise(sweep(2000, 9000, 0.025), 7) * np.linspace(0, 0.35, int(0.025 * RATE))  # a breath before the hit
    yield "Shockwave", mix((spark, 0), (boom + 0.8 * rush + 0.5 * low_pass(crack, 6000), 0.035))
    wobble = sweep(330, 110, 0.36) * (1 + 0.06 * square(constant(28, 0.36)))
    growl = drive((square(wobble) + 0.9 * square(2.83 * wobble, 0.3)) * decay(0.36, 0.11), 1.8)  # a tritone on top: this one hurts
    yield "Hurt", low_pass(growl + 0.6 * noise(sweep(5000, 700, 0.36), 3) * decay(0.36, 0.05), 3800)
    glint = [(4 * g, 0, .07), (8 * c, .05, .2)]  # thin and high, clear of the explosions
    yield "CloseCall", low_pass(melody(glint, lambda freq: triangle(freq) + 0.15 * square(freq, 0.25), 0.045), 7000)
    run = [(c, 0, .1), (g, .055, .1), (2 * c, .11, .1), (2 * e, .165, .1)]
    chord = [(n, .22, .65) for n in (c, g, 2 * c, 2 * e, 2 * g)]
    ignition = noise(sweep(1500, 14000, 0.24), 11) * np.linspace(0, 1, int(0.24 * RATE)) ** 2
    yield "Fever", mix((low_pass(drive(melody(run + chord, brass, 0.16), 2), 4500), 0), (0.35 * low_pass(ignition, 5000), 0))
    glide = sweep(620, 160, 0.4)
    yield "SlowMoIn", low_pass(triangle(glide) + 0.7 * triangle(1.007 * glide) + 0.2 * square(glide), 1800) * decay(0.4, 0.2, 0.01)
    glide = sweep(260, 1040, 0.24)
    rise = low_pass(triangle(glide) + 0.7 * triangle(1.007 * glide) + 0.2 * square(glide), 2600) * decay(0.24, 0.14, 0.01)
    yield "SlowMoOut", mix((rise, 0), (0.9 * triangle(constant(4 * c, 0.12)) * decay(0.12, 0.035), 0.22))  # locks back in
    fall = [(g, 0, .2), (f, .13, .2), (d_sharp, .26, .2)] + [(n, .39, .7) for n in (c, d_sharp, g / 2)]
    power_down = drive(triangle(sweep(420, 90, 0.35)) * decay(0.35, 0.12), 2)
    yield "GameOver", mix((low_pass(drive(melody(fall, brass, 0.18), 2), 3000), 0), (0.5 * power_down, 0))


def save(name, samples, out):
    samples = samples - samples.mean()
    fade = min(len(samples), int(0.005 * RATE))
    samples[-fade:] *= np.linspace(1, 0, fade)  # no click at the end
    samples = samples / np.abs(samples).max() * PEAK[name]
    with wave.open(str(out / f"{name}.wav"), "wb") as file:
        file.setparams((1, 2, RATE, 0, "NONE", ""))
        file.writeframes((samples * 32767).astype("<i2").tobytes())


def main(out):
    out.mkdir(parents=True, exist_ok=True)
    for name, samples in sounds():
        save(name, samples, out)


if __name__ == "__main__":
    main(Path(sys.argv[1]) if len(sys.argv) > 1 else OUT)
