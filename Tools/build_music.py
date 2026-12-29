#!/usr/bin/env python3
"""Arranges the run music into Assets/Audio/Music. Needs numpy and ffmpeg.

Usage: build_music.py <"Hot Rod Hot.wav"> [output folder]

The song is "Hot Rod Hot" from the Racing Music Pack by Fred Patry (CC BY 4.0, https://fan-zoo.itch.io/racing-music-pack).
This script raises it to the tempo of the ship's fire and makes four layers of the same 56 bars: a calmer one, the song
itself, and two with more drums, bass and synth. MusicPlayer plays all layers at once and fades between them, so every
layer must have the same number of samples and the same bars.
"""
import subprocess
import sys
from pathlib import Path

import numpy as np

from generate_sfx import RATE, decay, drive, noise, saw, square, sweep, triangle

OUT = Path(__file__).resolve().parent.parent / "Assets" / "Audio" / "Music"
SONG_BPM, BPM = 143, 150  # the ship fires on every eighth note, 0.2 s
STEP = RATE * 60 // BPM // 4  # samples of a sixteenth note
BAR = 16 * STEP
GAIN = 1.45  # the pack is mastered quieter than our sound effects expect
PEAK = 0.89  # -1 dB, so the Vorbis encoder has headroom

# A bar each: E flat, A flat, F minor. Same table as Harmony.cs.
CHORDS = "EEEEAAAAEEEEAAAAFAEEFAEEEEEEAAAAEEEEAAAAFAEEFAEEFAEEFAEE"
KEY = 440 * 2 ** (-19 / 12) * BPM / SONG_BPM  # D3 of the original; raising the tempo makes it about E flat
VOICINGS = {"E": (0, 7, 12, 16), "A": (5, 12, 17, 21), "F": (2, 9, 14, 17)}  # semitones from KEY, the root first

# One bar of sixteenth notes, velocity 0-9. They play on top of the drums of the song.
PATTERNS = {
    "Peak": {"kick": "9...9...9..69...", "snare": "................", "hat": "..5...5...5...5.", "bass": "8.6.8.6.8.6.8.6."},
    "Fever": {"kick": "9.6.9.6.9.6.9.66", "snare": "....8..3....8.33", "hat": "5374537453745374", "bass": "8686868686868686"},
}
FILL = {"snare": "....8...6.678899"}  # last bar of every eight
STABS = "9..9..9...9.9..."  # synth chords of the Fever layer
MIX = {"Peak": (0.3, 0.18, 0.0), "Fever": (0.32, 0.17, 0.12)}  # drums, bass and stabs over the song


def load(path):
    """The song at the new tempo. Resampled as a circle, so the loop point stays as clean as in the original."""
    raw = subprocess.run(["ffmpeg", "-v", "error", "-i", str(path), "-ac", "2", "-ar", str(RATE), "-f", "f32le", "-"], capture_output=True, check=True).stdout
    audio = np.frombuffer(raw, np.float32).reshape(-1, 2).astype(float)
    size = len(CHORDS) * BAR
    if abs(len(audio) * SONG_BPM / BPM - size) > 64:
        raise SystemExit(f"{path} is not {len(CHORDS)} bars at {SONG_BPM} BPM")
    return np.fft.irfft(np.fft.rfft(audio, axis=0)[:size // 2 + 1], size, axis=0) * size / len(audio)


def band(x, low, high):
    """Zero-phase filter over the whole loop. It wraps around, so the loop point stays clean."""
    freq = np.fft.rfftfreq(len(x), 1 / RATE)
    gain = 1 / np.sqrt(1 + (freq / high) ** 4)
    if low:
        gain *= 1 / np.sqrt(1 + (low / np.maximum(freq, 1e-3)) ** 4)
    return np.fft.irfft(np.fft.rfft(x, axis=0) * (gain[:, None] if x.ndim == 2 else gain), len(x), axis=0)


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


def hits(pattern):
    return [(step, int(velocity) / 9) for step, velocity in enumerate(pattern) if velocity != "."]


def drums(layer):
    kit, track = drum_kit(), np.zeros(len(CHORDS) * BAR)
    for bar in range(len(CHORDS)):
        lines = dict(PATTERNS[layer], **(FILL if bar % 8 == 7 else {}))
        for name in ("kick", "snare", "hat"):
            for step, velocity in hits(lines[name]):
                add(track, kit[name], bar * BAR + step * STEP, velocity)
        if bar % (4 if layer == "Fever" else 8) == 0:
            add(track, kit["crash"], bar * BAR, 1)
    return track


def bass(layer):
    track = np.zeros(len(CHORDS) * BAR)
    for bar, chord in enumerate(CHORDS):
        root = KEY / 2 * 2 ** (VOICINGS[chord][0] / 12)
        for step, velocity in hits(PATTERNS[layer]["bass"]):
            tone = np.full(int(0.17 * RATE), root)
            voice = saw(tone) + 0.7 * square(tone * 1.004, 0.35) + 0.8 * triangle(tone)
            add(track, voice * decay(0.17, 0.07, 0.003), bar * BAR + step * STEP, velocity)
    return drive(band(track, 0, 900), 1.8)  # the overtones carry the bass on a phone speaker


def stabs():
    track = np.zeros(len(CHORDS) * BAR)
    for bar, chord in enumerate(CHORDS):
        for step, velocity in hits(STABS):
            for note in VOICINGS[chord]:
                tone = np.full(int(0.24 * RATE), 2 * KEY * 2 ** (note / 12))
                add(track, (square(0.997 * tone, 0.25) + square(1.003 * tone, 0.35)) * decay(0.24, 0.07), bar * BAR + step * STEP, velocity)
    return drive(band(track, 250, 5000), 1.2)


def pump(layer):
    """Dips the song and bass under every kick, which makes the music breathe with the beat."""
    dip = np.ones(len(CHORDS) * BAR)
    length = 3 * STEP
    shape = 1 - 0.3 * (1 - np.arange(length) / length) ** 1.5
    for bar in range(len(CHORDS)):
        for step, velocity in hits(PATTERNS[layer]["kick"]):
            if velocity == 1:
                at = bar * BAR + step * STEP
                dip[at:at + length] = np.minimum(dip[at:at + length], shape)
    return dip


def limit(x, knee=0.65):
    """Leaves everything below the knee alone and bends the peaks towards PEAK."""
    level = np.abs(x)
    return np.where(level < knee, x, np.sign(x) * (knee + (PEAK - knee) * np.tanh((level - knee) / (PEAK - knee))))


def arrange(layer, song):
    if layer == "Calm":  # the same song behind a door, which opens at the first SPEED UP
        return limit(0.35 * song + 0.6 * band(song, 0, 1100))
    if layer == "Full":
        return limit(song)
    drum_gain, bass_gain, stab_gain = MIX[layer]
    dip = pump(layer)
    centre = drum_gain * drums(layer) + bass_gain * bass(layer) * dip
    if stab_gain:
        centre += stab_gain * stabs() * dip
    return limit(0.88 * song * dip[:, None] + centre[:, None])


def save(samples, path):
    raw = (samples * 32767).astype("<i2").tobytes()
    subprocess.run(["ffmpeg", "-v", "error", "-y", "-f", "s16le", "-ar", str(RATE), "-ac", "2", "-i", "-", "-c:a", "libvorbis", "-q:a", "6", str(path)], input=raw, check=True)


def main(source, out=OUT):
    Path(out).mkdir(parents=True, exist_ok=True)
    song = GAIN * load(source)
    for layer in ("Calm", "Full", "Peak", "Fever"):
        samples = arrange(layer, song)
        save(samples, Path(out) / f"{layer}.ogg")
        print(f"{layer}: {len(samples)} samples, {len(samples) // BAR} bars, {20 * np.log10(np.sqrt((samples ** 2).mean())):.1f} dB RMS")


if __name__ == "__main__":
    if len(sys.argv) < 2:
        raise SystemExit(__doc__)
    main(*sys.argv[1:])
