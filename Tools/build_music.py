#!/usr/bin/env python3
"""Arranges the run music into Assets/Audio/Music. Needs numpy and ffmpeg.

Usage: build_music.py <folder with the unpacked FLAC files> [output folder]

The melodies are the CC0 "33 Free Chiptune Loops" by hyperpixel (https://hyperpixel.itch.io/33-free-chiptune-loops,
"Equalized FLAC Files"). This script chains them into layers of the same length and adds drums and a bass that follows
their chords. MusicPlayer plays all layers at once and fades between them, so every layer must have the same number of
samples and the same bars.
"""
import subprocess
import sys
from pathlib import Path

import numpy as np

from generate_sfx import RATE, decay, drive, noise, saw, square, sweep, time, triangle

OUT = Path(__file__).resolve().parent.parent / "Assets" / "Audio" / "Music"
BPM = 150  # the ship fires on every eighth note, 0.2 s
STEP = RATE * 60 // BPM // 4  # samples of a sixteenth note
BAR = 16 * STEP
PEAK = 0.89  # -1 dB, so the Vorbis encoder has headroom

# Loop numbers of the pack for each layer.
LAYERS = {"Calm": ["04", "05", "06", "07"], "Full": ["11", "12", "13", "14"], "Peak": ["15", "16", "17", "14"], "Fever": ["17", "16", "17", "16"]}

# One bar of sixteenth notes, velocity 0-9.
PATTERNS = {
    "Calm": {"kick": "7.......7.......", "snare": "................", "hat": "..3...3...3...3.", "bass": "................"},
    "Full": {"kick": "9...9...9...9...", "snare": "....8.......8...", "hat": "3.5.3.5.3.5.3.5.", "bass": "7.7.7.7.7.7.7.7."},
    "Peak": {"kick": "9...9...9..69...", "snare": "....9.......9..3", "hat": "5364536453645364", "bass": "8.68.68.8.68.68."},
    "Fever": {"kick": "9...9...9..69.6.", "snare": "....9..3....9.33", "hat": "5374537453745374", "bass": "8686868686868686"},
}
FILL = {"kick": "9...9...9...9...", "snare": "....9...6.678899"}  # last bar of every eight
# How loud the melody, drums and bass of each layer are, and the cutoff of the melody in Hz.
MIX = {"Calm": (0.85, 0.5, 0.0, 2600), "Full": (0.8, 0.8, 0.5, 9000), "Peak": (0.95, 0.85, 0.5, 16000), "Fever": (1.1, 0.85, 0.45, 20000)}


def load(folder, name):
    path = next(Path(folder).glob(f"{name} *.flac"))
    raw = subprocess.run(["ffmpeg", "-v", "error", "-i", str(path), "-ac", "2", "-ar", str(RATE), "-f", "f32le", "-"], capture_output=True, check=True).stdout
    audio = np.frombuffer(raw, np.float32).reshape(-1, 2).astype(float)
    bars = round(len(audio) / BAR)
    if abs(len(audio) - bars * BAR) > 64:
        raise SystemExit(f"{path.name} is not a whole number of bars at {BPM} BPM")
    return np.vstack([audio, np.zeros((64, 2))])[:bars * BAR]


def band(x, low, high):
    """Zero-phase filter over the whole loop. It wraps around, so the loop point stays clean."""
    freq = np.fft.rfftfreq(len(x), 1 / RATE)
    gain = 1 / np.sqrt(1 + (freq / high) ** 4)
    if low:
        gain *= 1 / np.sqrt(1 + (low / np.maximum(freq, 1e-3)) ** 4)
    return np.fft.irfft(np.fft.rfft(x, axis=0) * (gain[:, None] if x.ndim == 2 else gain), len(x), axis=0)


def spectrum(x):
    size = 4 * len(x)
    return np.fft.rfftfreq(size, 1 / RATE), np.abs(np.fft.rfft(x * np.hanning(len(x)), size))


def tuning(x):
    """Cents above concert pitch. The pack is tuned between C and C#, and our notes have to match it."""
    freq, power = spectrum(x[:BAR * 8])
    use = (freq > 200) & (freq < 2000)
    angle = 2 * np.pi * (12 * np.log2(freq[use] / 440) % 1)
    return np.angle(np.sum(power[use] ** 2 * np.exp(1j * angle))) / (2 * np.pi) * 100


def roots(x, cents):
    """Strongest bass note of every half bar, as a frequency between 41 and 82 Hz."""
    notes = 440 * 2 ** ((np.arange(-41, -29) + cents / 100) / 12)
    found = []
    for start in range(0, len(x), BAR // 2):
        freq, power = spectrum(x[start:start + BAR // 2])
        level = [sum(power[np.abs(12 * np.log2(np.maximum(freq, 1) / (note * k))) < 0.4].max() for k in (1, 2, 4)) for note in notes]
        found.append(notes[int(np.argmax(level))])
    return found


def drum_kit():
    click = noise(sweep(9000, 2000, 0.02), 21) * decay(0.02, 0.004, 0.0005)
    kick = drive(triangle(sweep(190, 48, 0.26, 4)) * decay(0.26, 0.09, 0.001), 3)
    kick[:len(click)] += 0.35 * click
    rattle = noise(sweep(15000, 7000, 0.2), 22) * decay(0.2, 0.045, 0.001)
    snare = drive(rattle + 0.9 * triangle(sweep(330, 175, 0.2, 3)) * decay(0.2, 0.035, 0.001), 1.6)
    hiss = noise(np.full(int(0.07 * RATE), 21000.0), 23)
    hat = np.diff(hiss, prepend=0) * decay(0.07, 0.012, 0.0005)
    crash = np.diff(noise(np.full(int(1.4 * RATE), 19000.0), 24), prepend=0) * decay(1.4, 0.28, 0.001)
    return {"kick": kick, "snare": 0.75 * snare, "hat": 0.4 * hat, "crash": 0.32 * crash}


def add(track, sound, at, gain):
    """Mixes a sound in; a tail past the end wraps to the start, as it will when the loop repeats."""
    index = (at + np.arange(len(sound))) % len(track)
    track[index] += gain * sound


def drums(layer, bars):
    kit, track = drum_kit(), np.zeros(bars * BAR)
    for bar in range(bars):
        lines = dict(PATTERNS[layer], **(FILL if bar % 8 == 7 and layer != "Calm" else {}))
        for name in ("kick", "snare", "hat"):
            for step, velocity in enumerate(lines[name]):
                if velocity != ".":
                    add(track, kit[name], bar * BAR + step * STEP, int(velocity) / 9)
        if bar % 8 == 0 and layer in ("Peak", "Fever"):
            add(track, kit["crash"], bar * BAR, 1)
    return track


def bass(layer, notes):
    track = np.zeros(len(notes) * BAR // 2)
    for half, root in enumerate(notes):
        for step in range(8):
            velocity = PATTERNS[layer]["bass"][half % 2 * 8 + step]
            if velocity == ".":
                continue
            octave = 2 if step % 4 == 3 else 1  # a jump right before the beat pushes forward
            tone = np.full(int(0.17 * RATE), root * octave)
            voice = saw(tone) + 0.7 * square(tone * 1.004, 0.35) + 0.8 * triangle(tone)
            add(track, voice * decay(0.17, 0.07, 0.003), half * BAR // 2 + step * STEP, int(velocity) / 9)
    return drive(band(track, 0, 900), 1.8)  # the overtones carry the bass on a phone speaker


def pump(layer, bars):
    """Dips the melody and bass under every kick, which makes the music breathe with the beat."""
    dip = np.ones(bars * BAR)
    length = 3 * STEP
    shape = 1 - 0.45 * (1 - np.arange(length) / length) ** 1.5
    for bar in range(bars):
        for step, velocity in enumerate(PATTERNS[layer]["kick"]):
            if velocity == "9":
                at = bar * BAR + step * STEP
                dip[at:at + length] = np.minimum(dip[at:at + length], shape[:len(dip) - at])
    return dip


def arrange(layer, loops, folder):
    level = lambda x: x / np.sqrt((x ** 2).mean()) * 0.13
    melody = np.vstack([level(load(folder, name)) for name in loops])
    mono = melody.mean(axis=1)
    cents = tuning(mono)
    bars = len(melody) // BAR
    melody_gain, drum_gain, bass_gain, cutoff = MIX[layer]
    dip = pump(layer, bars)
    low = 110 if bass_gain else 0  # makes room for our own bass
    tune = band(melody, low, cutoff)
    if layer in ("Peak", "Fever"):
        tune -= 0.35 * band(melody, 200, 450)  # clears the low mids, where the melody, kick and bass pile up
    out = melody_gain * tune * dip[:, None]
    centre = 0.42 * drum_gain * drums(layer, bars)
    if bass_gain:
        centre += 0.3 * bass_gain * bass(layer, roots(mono, cents)) * dip
    out = np.tanh(0.95 * (out + centre[:, None]))
    return out, cents


def save(samples, path):
    samples = samples / np.abs(samples).max() * PEAK
    raw = (samples * 32767).astype("<i2").tobytes()
    subprocess.run(["ffmpeg", "-v", "error", "-y", "-f", "s16le", "-ar", str(RATE), "-ac", "2", "-i", "-", "-c:a", "libvorbis", "-q:a", "6", str(path)], input=raw, check=True)


def main(folder, out=OUT):
    Path(out).mkdir(parents=True, exist_ok=True)
    for layer, loops in LAYERS.items():
        samples, cents = arrange(layer, loops, folder)
        save(samples, Path(out) / f"{layer}.ogg")
        print(f"{layer}: {len(samples)} samples, {len(samples) // BAR} bars, melody {cents:+.0f} cents")


if __name__ == "__main__":
    if len(sys.argv) < 2:
        raise SystemExit(__doc__)
    main(*sys.argv[1:])
