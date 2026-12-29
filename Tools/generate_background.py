#!/usr/bin/env python3
"""Draws the parallax background into Assets/Art/Background. Needs Pillow and numpy.

Every layer tiles seamlessly in both directions. Colours are muted on purpose (GDD 8.1), so ships and bullets
stay readable in front of them. PlanetSurface is not a picture but data for Planet.shader, which lights and
rotates it: red = streaks, green = craters.
"""
import sys
from pathlib import Path

import numpy as np
from PIL import Image

OUT = Path(__file__).resolve().parent.parent / "Assets" / "Art" / "Background"
TILE = 512
STAR_FRAMES = 6
SPACE = np.array([10, 13, 36])  # camera background, #0A0D24
BAYER = np.array([[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]) / 16 - 0.47


def noise(size, cells_x, cells_y, rnd):
    """Smooth value noise that wraps around in both directions."""
    grid = rnd.random((cells_y, cells_x))
    h, w = size
    y, x = np.mgrid[0:h, 0:w]
    fy, fx = y * cells_y / h, x * cells_x / w
    iy, ix = fy.astype(int), fx.astype(int)
    ty, tx = fy - iy, fx - ix
    ty, tx = ty * ty * (3 - 2 * ty), tx * tx * (3 - 2 * tx)
    at = lambda a, b: grid[(iy + a) % cells_y, (ix + b) % cells_x]
    return (at(0, 0) * (1 - tx) + at(0, 1) * tx) * (1 - ty) + (at(1, 0) * (1 - tx) + at(1, 1) * tx) * ty


def fbm(size, cells_x, cells_y, rnd, octaves=5):
    weights = 0.5 ** np.arange(1, octaves + 1)
    total = sum(noise(size, cells_x * 2 ** i, cells_y * 2 ** i, rnd) * w for i, w in enumerate(weights))
    return total / weights.sum()


def dither(size):
    h, w = size
    return np.tile(BAYER, (h // 4 + 1, w // 4 + 1))[:h, :w]


def stars(frame):
    rnd = np.random.default_rng(1)
    img = np.zeros((TILE, TILE, 4), np.uint8)
    colours = [(255, 255, 255), (190, 214, 255), (255, 206, 110), (255, 128, 60), (255, 84, 100), (150, 130, 255), (120, 240, 210)]

    def plot(x, y, colour, strength):
        img[y % TILE, x % TILE] = [*(np.array(colour) * strength + SPACE * (1 - strength)).astype(np.uint8), 255]

    for _ in range(380):  # dust
        plot(*rnd.integers(0, TILE, 2), colours[rnd.integers(0, 7)], rnd.uniform(0.25, 0.6))
    for i in range(55):  # twinkling stars: each one breathes between a dot, a cross and a sparkle
        x, y = rnd.integers(0, TILE, 2)
        colour, phase, biggest = colours[rnd.integers(0, 7)], rnd.integers(0, STAR_FRAMES), 3 if i < 16 else 2
        glow = 0.5 + 0.5 * np.cos(2 * np.pi * (frame + phase) / STAR_FRAMES)
        reach = round(glow * biggest)
        for dx in range(-reach, reach + 1):
            for dy in range(-reach, reach + 1):
                far = abs(dx) + abs(dy)
                if far <= reach and (dx == 0 or dy == 0 or far <= reach - 1):
                    plot(x + dx, y + dy, colour, max(0.25, 0.95 - 0.27 * far))
        if reach == 0:
            plot(x, y, colour, 0.6)
    return img


def clouds(seed, cells, ramp, cover, lean):
    """Billowing clouds lit from above. ramp runs from the dithered dust edge to the lit crest."""
    rnd = np.random.default_rng(seed)
    size = (TILE, TILE)
    y, x = np.mgrid[0:TILE, 0:TILE]
    warp_x, warp_y = (fbm(size, 4, 4, rnd, 3) - 0.5) * 150, (fbm(size, 4, 4, rnd, 3) - 0.5) * 150
    base = fbm(size, *cells, rnd)
    # Lean by whole tiles, so the clouds drift diagonally and still wrap.
    value = base[(y + lean * x + warp_y).astype(int) % TILE, (x + warp_x).astype(int) % TILE]
    billow = 1 - np.abs(2 * fbm(size, 9, 9, rnd, 4) - 1)
    value = value * 0.8 + billow[(y + warp_y).astype(int) % TILE, (x + warp_x).astype(int) % TILE] * 0.2
    value = (value - np.quantile(value, 1 - cover)) / (value.max() - np.quantile(value, 1 - cover))
    crest = value - np.roll(value, 7, axis=0)  # brighter where the cloud rises towards the light
    tone = value * 2.6 + crest * 6.5 + dither(size) * 0.8
    index = np.clip(np.floor(tone + 1), 0, len(ramp) - 1).astype(int)
    img = np.zeros((TILE, TILE, 4), np.uint8)
    body = value > 0.05 + dither(size) * 0.16
    img[body] = np.dstack([np.array(ramp)[index], np.full(size, 255)])[body]
    return img


def speed_lines():
    """Thin streaks that brighten towards their lower end, in the direction of flight."""
    rnd = np.random.default_rng(7)
    img = np.zeros((TILE, TILE, 4), np.uint8)
    for column in rnd.permutation(TILE // 16)[:26]:  # never side by side, which would read as a solid bar
        x, y, length = column * 16 + rnd.integers(0, 12), rnd.integers(0, TILE), rnd.integers(50, 150)
        colour = [(150, 190, 255), (190, 220, 255), (170, 150, 255)][rnd.integers(0, 3)]
        for i in range(length):
            img[(y + i) % TILE, x:x + 1 + (column % 3 == 0)] = [*colour, int(230 * (i / length) ** 1.3)]
    return img


def shooting_star():
    n = 40
    img = np.zeros((n, n, 4), np.uint8)
    for i in range(n):  # flies down-left, tail up-right
        for w in range(1 + (i > 26)):
            img[min(n - 1, i + w), n - 1 - i] = [200, 225, 255, int(255 * (i / n) ** 1.6)]
    img[-3:, :3] = [255, 255, 255, 255]
    return img


def planet_surface():
    rnd = np.random.default_rng(3)
    size = (256, 512)
    streaks = noise(size, 7, 24, rnd) * 0.55 + noise(size, 16, 48, rnd) * 0.3 + noise(size, 48, 64, rnd) * 0.15
    bend = ((noise(size, 5, 4, rnd) - 0.5) * 36).astype(int)
    y, x = np.mgrid[0:256, 0:512]
    streaks = streaks[(y + bend) % 256, x]
    streaks = (streaks - streaks.min()) / (streaks.max() - streaks.min())
    crater = np.full(size, 0.5)
    for _ in range(46):
        cx, cy, r = rnd.uniform(0, 512), rnd.uniform(30, 226), rnd.uniform(3, 13)
        squash = max(0.4, np.cos((cy / 256 - 0.5) * np.pi))  # undo the stretch towards the poles
        dx = (np.abs(x - cx) - 512 * (np.abs(x - cx) > 256)) * squash
        dist = np.hypot(dx, y - cy) / r
        crater = np.where(dist < 1, 0.0, crater)
        crater = np.where((dist >= 1) & (dist < 1.4) & (y > cy), 1.0, crater)
    return np.dstack([streaks * 255, crater * 255, np.zeros(size), np.full(size, 255)]).astype(np.uint8)


def main(out):
    out.mkdir(parents=True, exist_ok=True)
    save = lambda img, name: Image.fromarray(img).save(out / f"{name}.png")
    for i in range(STAR_FRAMES):
        save(stars(i), f"Stars_{i}")
    save(clouds(5, (3, 4), [(13, 20, 50), (15, 28, 66), (18, 40, 84), (24, 56, 102), (36, 78, 122)], 0.42, 1), "NebulaFar")
    save(clouds(31, (3, 3), [(26, 20, 54), (40, 27, 76), (60, 36, 100), (88, 46, 122), (124, 62, 138), (160, 92, 150)], 0.34, 1), "NebulaNear")
    save(speed_lines(), "SpeedLines")
    save(shooting_star(), "ShootingStar")
    save(planet_surface(), "PlanetSurface")


if __name__ == "__main__":
    main(Path(sys.argv[1]) if len(sys.argv) > 1 else OUT)
