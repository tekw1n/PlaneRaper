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
    "Shot": 0.12, "FeverShot": 0.13, "Explosion_0": 0.42, "Explosion_1": 0.42, "Explosion_2": 0.42, "Shockwave": 0.75,
    "Hurt": 0.5, "Fever": 0.7, "SlowMoIn": 0.35, "SlowMoOut": 0.3, "GameOver": 0.6,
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


def constant(freq, seconds):
    return np.full(int(seconds * RATE), float(freq))


def melody(notes, voice, half_life):
    """notes: (frequency, start, length) in seconds."""
    out = np.zeros(int(max(s + n for _, s, n in notes) * RATE) + 1)
    for freq, start, length in notes:
        tone = voice(constant(freq, length)) * decay(length, half_life)
        at = int(start * RATE)
        out[at:at + len(tone)] += tone
    return out


def explosion(seed, clock, length):
    # A crunchy burst over a short pitched thump. The thump lets the combo pitch be heard as a rising note.
    burst = noise(sweep(clock, 500, length, 2), seed) * decay(length, length / 5)
    thump = triangle(sweep(NOTE["A4"], NOTE["A4"] / 2, length, 3)) * decay(length, 0.05)
    return low_pass(0.75 * burst + 0.8 * thump, 6500)


def sounds():
    c, e, g, a, f = (NOTE[n] for n in ("C4", "E4", "G4", "A4", "F4"))
    soft_pulse = lambda freq: 0.7 * square(freq, 0.25) + 0.5 * triangle(freq)
    soft_shot = lambda freq: triangle(freq) + 0.2 * square(freq)  # heard all the time, so mostly round
    yield "Shot", low_pass(soft_shot(sweep(900, 340, 0.09, 2)) * decay(0.09, 0.02, 0.006), 2600)
    yield "FeverShot", low_pass((soft_shot(sweep(1500, 440, 0.12, 2)) + soft_shot(sweep(1520, 447, 0.12, 2))) * decay(0.12, 0.026, 0.005), 3800)
    for i, (clock, length) in enumerate(((9000, 0.32), (7000, 0.36), (11000, 0.28))):
        yield f"Explosion_{i}", explosion(i + 1, clock, length)
    slide = sweep(150, 38, 0.9, 2)
    boom = (triangle(slide) + low_pass(0.5 * square(4 * slide, 0.4), 1500)) * decay(0.9, 0.2)  # overtones for phone speakers
    rush = low_pass(noise(sweep(3000, 9000, 0.9), 9), 1800) * np.sin(np.pi * np.minimum(1, time(0.9) / 0.5)) ** 2
    crack = noise(sweep(12000, 900, 0.9, 3), 5) * decay(0.9, 0.05)
    yield "Shockwave", boom + 0.8 * rush + 0.5 * crack
    wobble = sweep(330, 95, 0.4) * (1 + 0.06 * square(constant(28, 0.4)))
    yield "Hurt", low_pass(square(wobble) * decay(0.4, 0.13) + 0.6 * noise(sweep(5000, 700, 0.4), 3) * decay(0.4, 0.06), 5000)
    run = [(c, 0, .12), (e, .06, .12), (g, .12, .12), (2 * c, .18, .12), (2 * e, .24, .12), (2 * g, .30, .12)]
    yield "Fever", low_pass(melody(run + [(4 * c, .36, .6), (2 * g, .36, .6), (2 * e, .36, .6)], soft_pulse, 0.14), 8000)
    yield "SlowMoIn", triangle(sweep(620, 130, 0.45)) * decay(0.45, 0.2, 0.01)
    yield "SlowMoOut", triangle(sweep(260, 1040, 0.28)) * decay(0.28, 0.14, 0.01)
    fall = [(2 * c, 0, .26), (a, .2, .26), (f, .4, .26), (e, .6, .3), (c, .84, .8), (c / 2, .84, .8)]
    yield "GameOver", low_pass(melody(fall, soft_pulse, 0.2), 5000)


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
