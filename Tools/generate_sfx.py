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
    "Shot": 0.13, "FeverShot": 0.085, "Explosion_0": 0.42, "Explosion_1": 0.42, "Explosion_2": 0.44, "KillNote": 0.25, "Shockwave": 0.6,
    "Hurt": 0.68, "CloseCall": 0.25, "Fever": 0.48, "SpeedUp": 0.58, "SlowMoIn": 0.3, "SlowMoOut": 0.25, "GameOver": 0.45,
}
# Names as in C major; "C" sounds as the key note of the music, a D raised from 143 to 150 BPM (about E flat), see build_music.py.
NOTE = {n: 150 / 143 * 440 * 2 ** ((i - 9 + 2) / 12) for i, n in enumerate(["C4", "C#4", "D4", "D#4", "E4", "F4", "F#4", "G4", "G#4", "A4", "A#4", "B4"])}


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
    # Crack, body and tail: a bright edge, a driven bass drop that phone speakers can still render, and falling debris.
    crack = noise(constant(18000, 0.03), seed + 40) * decay(0.03, 0.006, 0.0005)
    burst = low_pass(noise(sweep(clock, 500, length, 2), seed) * decay(length, half_life), cutoff)
    burst /= np.abs(burst).max()
    thump = drive(triangle(sweep(260, 42, 0.32, 3)) * decay(0.32, 0.085, 0.001), 3.5)
    debris = low_pass(noise(sweep(clock / 3, 250, 0.45, 1.5), seed + 20) * decay(0.45, 0.08, 0.02), 1800)
    layers = [(0.45 * crack, 0), (0.8 * burst, 0), (thump, 0), (0.5 * debris / np.abs(debris).max(), 0.02)]
    if echo:
        layers.append((echo * low_pass(burst, cutoff / 2) + 0.5 * thump[:len(burst)], 0.09))
    return drive(mix(*layers), 1.6)


def sounds():
    c, d_sharp, e, f, g = (NOTE[n] for n in ("C4", "D#4", "E4", "F4", "G4"))
    soft_shot = lambda freq: triangle(freq) + 0.2 * square(freq)  # heard all the time, so mostly round
    body = lambda start, end, seconds: 0.8 * triangle(sweep(start, end, seconds)) * decay(seconds, 0.03, 0.004)
    zap = square(sweep(2400, 350, 0.045, 1.5), 0.25) * decay(0.045, 0.01, 0.001)  # the edge that cuts through the music
    # A quick fall onto the key note: SfxPlayer plays the shots as notes of the chord that is sounding.
    pitched = lambda start, length: np.concatenate([sweep(start, c, 0.02), constant(c, length - 0.02)])
    yield "Shot", low_pass(mix((soft_shot(pitched(1100, 0.18)) * decay(0.18, 0.05, 0.003) + 0.6 * body(320, 150, 0.18), 0), (0.7 * zap, 0)), 2800)
    # Shorter than the 0.1 s between two Fever shots, so that a shot never cuts off the one before it.
    fever_shot = 0.4 * square(pitched(1450, 0.088), 0.25) + soft_shot(1.006 * pitched(1450, 0.088))
    yield "FeverShot", low_pass(drive(fever_shot * decay(0.088, 0.05, 0.004) + 0.6 * body(380, 160, 0.088), 1.5), 3000)
    yield "Explosion_0", explosion(1, 14000, 0.24, 0.03, 9000)  # short and sharp
    yield "Explosion_1", explosion(2, 4500, 0.42, 0.09, 1300)  # long and warm
    yield "Explosion_2", explosion(3, 8000, 0.3, 0.025, 3500, echo=0.9)  # double hit
    pluck = 2 * c  # an octave above the shots; SfxPlayer moves it over the chord
    yield "KillNote", low_pass(drive(brass(constant(pluck, 0.32)) + 0.8 * square(constant(2 * pluck, 0.32), 0.25), 1.5), 6500) * decay(0.32, 0.075)  # a lead synth
    slide = sweep(230, 38, 1.3, 2.5)
    boom = drive((triangle(slide) + low_pass(0.6 * square(2 * slide, 0.4) + 0.5 * square(4 * slide, 0.4), 1500)) * decay(1.3, 0.26), 3.5)  # overtones for phone speakers
    rush = low_pass(noise(sweep(3000, 9000, 1.3), 9), 1800) * np.sin(np.pi * np.minimum(1, time(1.3) / 0.6)) ** 2
    crack = noise(sweep(12000, 400, 1.3, 3), 5) * (decay(1.3, 0.05) + 0.3 * decay(1.3, 0.25, 0.03))
    spark = noise(sweep(2000, 9000, 0.025), 7) * np.linspace(0, 0.35, int(0.025 * RATE))  # a breath before the hit
    slap = drive(noise(constant(9000, 0.06), 17) * decay(0.06, 0.012, 0.0005) + 1.2 * triangle(sweep(420, 60, 0.06, 2)) * decay(0.06, 0.03, 0.0005), 3)
    yield "Shockwave", mix((spark, 0), (1.1 * slap, 0.025), (0.8 * boom + 0.8 * rush + 0.6 * low_pass(crack, 6000), 0.035))
    wobble = sweep(330, 110, 0.36) * (1 + 0.06 * square(constant(28, 0.36)))
    growl = drive((square(wobble) + 0.9 * square(2.83 * wobble, 0.3)) * decay(0.36, 0.11), 1.8)  # a tritone on top: this one hurts
    slam = drive(triangle(sweep(200, 40, 0.5, 3)) * decay(0.5, 0.12, 0.001), 3.5)
    yield "Hurt", mix((1.2 * slam, 0), (low_pass(growl + 0.8 * noise(sweep(6000, 500, 0.36), 3) * decay(0.36, 0.06), 3800), 0))
    glint = [(4 * g, 0, .07), (8 * c, .05, .2)]  # thin and high, clear of the explosions
    yield "CloseCall", low_pass(melody(glint, lambda freq: triangle(freq) + 0.15 * square(freq, 0.25), 0.045), 7000)
    run = [(c, 0, .1), (g, .055, .1), (2 * c, .11, .1), (2 * e, .165, .1)]
    chord = [(n, .22, .65) for n in (c, g, 2 * c, 2 * e, 2 * g)]
    ignition = noise(sweep(1500, 14000, 0.24), 11) * np.linspace(0, 1, int(0.24 * RATE)) ** 2
    impact = drive(triangle(sweep(220, 40, 0.6, 3)) * decay(0.6, 0.14, 0.001), 3.5)  # under the chord
    yield "Fever", mix((low_pass(drive(melody(run + chord, brass, 0.16), 2), 4500), 0), (0.35 * low_pass(ignition, 5000), 0), (0.8 * impact, 0.22))
    climb = [(n, 0.1 * i, .16) for i, n in enumerate((c, e, g, 2 * c))] + [(n, .4, .5) for n in (g, 2 * c, 2 * e)]  # sixteenth notes
    whoosh = low_pass(noise(sweep(1200, 16000, 0.8), 13), 4000) * np.sin(np.pi * time(0.8) / 0.8) ** 2
    yield "SpeedUp", mix((low_pass(drive(melody(climb, brass, 0.13), 2), 5000), 0), (0.6 * whoosh, 0), (0.8 * impact, 0))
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
