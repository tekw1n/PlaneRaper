#!/usr/bin/env python3
"""Draws the placeholder ship, hit-flash, shot, explosion, Reactor, Fever and near miss sprites into Assets/Art. Needs Pillow.

Ships are symmetric: polygon points are (distance from the centre line, distance from the nose).
Each panel gets a dark outline, a dithered five-tone ramp and a lit upper edge.
"""
import math
import random
import sys
from pathlib import Path

from PIL import Image, ImageDraw

ART = Path(__file__).resolve().parent.parent / "Assets" / "Art"
FRAMES = 4
OUTLINE = (14, 14, 26)
BAYER = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]

# Dark to light.
RAMPS = {
    "white": [(74, 84, 118), (124, 138, 172), (176, 190, 214), (222, 232, 244), (255, 255, 255)],
    "steel": [(44, 48, 66), (74, 80, 102), (112, 120, 142), (158, 166, 184), (208, 214, 226)],
    "blue": [(18, 34, 104), (28, 66, 170), (46, 110, 228), (86, 164, 255), (168, 220, 255)],
    "red": [(88, 10, 38), (146, 20, 50), (208, 40, 62), (246, 88, 88), (255, 170, 150)],
    "crimson": [(62, 10, 42), (102, 16, 56), (150, 28, 72), (196, 52, 92), (238, 110, 130)],
    "orange": [(112, 44, 10), (176, 78, 14), (232, 126, 28), (255, 176, 64), (255, 224, 140)],
    "green": [(14, 66, 44), (24, 110, 60), (52, 164, 78), (112, 212, 100), (194, 246, 150)],
    "teal": [(10, 58, 74), (16, 98, 112), (32, 148, 152), (82, 204, 192), (176, 246, 226)],
    "gold": [(120, 66, 10), (190, 116, 16), (244, 176, 36), (255, 218, 92), (255, 248, 190)],
    "magenta": [(74, 8, 70), (138, 14, 112), (214, 34, 150), (255, 104, 190), (255, 206, 236)],
    "cyan": [(10, 78, 130), (20, 134, 190), (54, 194, 236), (140, 234, 255), (240, 255, 255)],
    "lime": [(44, 96, 10), (84, 156, 16), (142, 216, 32), (200, 250, 90), (246, 255, 200)],
}

SHIPS = {
    # Vanguard-01 (GDD 6.3): classic blue and white fighter.
    "Player": dict(size=(48, 46), up=True, panels=[
        ("steel", [(9, 33), (13, 34), (15, 43), (11, 45), (9, 41)]),
        ("blue", [(5, 19), (10, 21), (21, 32), (23, 41), (17, 40), (9, 37), (5, 37)]),
        ("white", [(12, 24), (15, 27), (17, 39), (13, 38)]),
        ("steel", [(19, 19), (22, 19), (23, 28), (23, 42), (19, 42), (18, 30)]),
        ("red", [(19, 27), (23, 27), (23, 34), (19, 34)]),
        ("steel", [(6, 5), (9, 5), (10, 12), (10, 18), (6, 18)]),
        ("blue", [(6, 14), (9, 13), (11, 22), (10, 33), (6, 33)]),
        ("white", [(7, 17), (9, 18), (10, 24), (7, 24)]),
        ("steel", [(3, 34), (8, 34), (9, 40), (7, 43), (4, 43)]),
        ("white", [(0, 0), (1, 0), (3, 7), (5, 16), (6, 27), (5, 37), (2, 42), (0, 42)]),
        ("blue", [(3, 18), (5, 19), (6, 28), (4, 36), (3, 32)]),
        ("red", [(0, 0), (1, 0), (2, 5), (2, 8), (0, 8)]),
        ("gold", [(0, 32), (2, 32), (2, 38), (0, 40)]),
        ("cyan", [(0, 12), (1, 12), (3, 17), (3, 24), (1, 28), (0, 28)]),
    ], vents=[(7, 28, 3), (7, 30, 3), (13, 33, 2), (13, 35, 2)],
        jets=[(5, 43, 3, 20, "cyan"), (13, 44, 2, 11, "cyan")]),
    # Fast dart with swept blades.
    "Scout": dict(size=(34, 34), up=False, panels=[
        ("steel", [(4, 22), (9, 24), (10, 31), (6, 32)]),
        ("red", [(3, 12), (7, 14), (15, 25), (16, 33), (12, 31), (6, 27), (3, 26)]),
        ("white", [(9, 19), (11, 21), (13, 30), (10, 28)]),
        ("steel", [(5, 4), (8, 4), (9, 12), (9, 20), (5, 20)]),
        ("crimson", [(0, 0), (1, 0), (3, 7), (5, 15), (5, 25), (3, 31), (0, 32)]),
        ("red", [(2, 9), (4, 14), (4, 23), (2, 22)]),
        ("steel", [(0, 25), (2, 25), (2, 32), (0, 32)]),
        ("gold", [(0, 9), (1, 9), (2, 13), (2, 18), (0, 21)]),
    ], vents=[(6, 23, 2), (6, 25, 2)], jets=[(0, 32, 3, 17, "red"), (7, 31, 2, 10, "red")]),
    # Heavy fighter with forward claws.
    "Striker": dict(size=(48, 40), up=False, panels=[
        ("steel", [(8, 26), (14, 27), (15, 36), (10, 38)]),
        ("orange", [(6, 15), (12, 13), (20, 17), (23, 25), (21, 33), (14, 31), (6, 30)]),
        ("white", [(18, 3), (20, 2), (23, 12), (23, 22), (19, 20), (17, 12)]),
        ("orange", [(18, 9), (21, 9), (23, 17), (23, 25), (19, 23)]),
        ("steel", [(9, 5), (11, 5), (12, 13), (12, 21), (9, 21)]),
        ("gold", [(12, 19), (16, 19), (18, 23), (16, 28), (12, 28), (10, 24)]),
        ("steel", [(3, 27), (8, 28), (9, 35), (6, 38), (3, 37)]),
        ("white", [(0, 5), (2, 5), (5, 11), (8, 18), (8, 27), (5, 34), (0, 36)]),
        ("orange", [(3, 10), (5, 12), (8, 19), (8, 27), (5, 32), (4, 22)]),
        ("steel", [(0, 28), (3, 28), (3, 34), (0, 36)]),
        ("lime", [(0, 11), (1, 11), (3, 15), (3, 21), (1, 25), (0, 25)]),
    ], vents=[(13, 22, 3), (13, 24, 3), (0, 30, 2), (0, 32, 2)],
        jets=[(6, 37, 3, 18, "orange"), (13, 37, 2, 11, "orange")]),
    # Wide glider with drooping fins.
    "Weaver": dict(size=(50, 34), up=False, panels=[
        ("teal", [(15, 7), (18, 4), (23, 10), (24, 22), (21, 30), (18, 24), (16, 16)]),
        ("steel", [(19, 1), (20, 0), (22, 8), (21, 13), (19, 12)]),
        ("green", [(4, 11), (11, 9), (18, 12), (20, 20), (15, 24), (5, 26)]),
        ("white", [(12, 11), (15, 12), (17, 21), (13, 23)]),
        ("teal", [(6, 18), (11, 19), (12, 27), (9, 32), (6, 28)]),
        ("steel", [(3, 3), (5, 3), (7, 9), (7, 15), (4, 14)]),
        ("green", [(0, 4), (2, 4), (6, 10), (8, 17), (7, 25), (3, 30), (0, 31)]),
        ("teal", [(3, 8), (6, 12), (8, 18), (7, 24), (4, 26), (5, 17)]),
        ("steel", [(0, 24), (3, 24), (2, 31), (0, 31)]),
        ("gold", [(0, 8), (2, 9), (4, 14), (3, 19), (1, 22), (0, 22)]),
    ], vents=[(8, 22, 2), (8, 24, 2), (0, 26, 2), (0, 28, 2)],
        jets=[(0, 31, 3, 18, "lime"), (9, 31, 2, 11, "lime")]),
    # Gun platform: a long barrel between two prongs. "charge" adds the muzzle glow frames.
    "Shooter": dict(size=(46, 40), up=False, charge=True, panels=[
        ("steel", [(8, 27), (13, 27), (14, 35), (9, 36)]),
        ("steel", [(6, 14), (13, 12), (20, 17), (22, 26), (18, 35), (14, 29), (6, 30)]),
        ("magenta", [(11, 15), (16, 16), (19, 22), (17, 30), (14, 26), (11, 25)]),
        ("white", [(6, 3), (8, 3), (11, 11), (11, 20), (6, 22)]),
        ("steel", [(0, 0), (3, 0), (4, 6), (3, 14), (0, 14)]),
        ("white", [(0, 9), (4, 10), (8, 18), (8, 27), (5, 35), (0, 37)]),
        ("steel", [(0, 28), (3, 28), (3, 35), (0, 37)]),
        ("magenta", [(0, 13), (2, 14), (4, 19), (4, 24), (1, 28), (0, 28)]),
    ], vents=[(0, 31, 2), (0, 33, 2), (6, 27, 2)],
        jets=[(0, 37, 3, 16, "magenta"), (11, 35, 2, 10, "magenta")]),
}
FLAME_ROOM = 24  # empty rows on both ends, so the body stays centred on the pivot
JET_LENGTH = [1.0, 0.82, 1.12, 0.9]


def panel_mask(w, h, poly, squeeze):
    """Union of both mirrored halves. squeeze = (left, right) horizontal scale, used for banking."""
    mask = Image.new("1", (w, h))
    for side, k in enumerate(squeeze):
        half = Image.new("1", (w, h))
        ImageDraw.Draw(half).polygon([(w // 2 + round(x * k), y + FLAME_ROOM) for x, y in poly], fill=1)
        half.paste(0, (0, 0, w // 2, h))
        if side == 0:
            half = half.transpose(Image.FLIP_LEFT_RIGHT)
        mask.paste(1, (0, 0), half)
    return mask


def draw_panel(img, mask, ramp, up, squeeze):
    w, h = img.size
    px, m = img.load(), mask.load()
    inside = lambda x, y: 0 <= x < w and 0 <= y < h and m[x, y]
    cells = [(x, y) for y in range(h) for x in range(w) if m[x, y]]
    if not cells:
        return
    dist = lambda x: x - w // 2 if x >= w // 2 else w // 2 - 1 - x
    x0, x1 = min(dist(x) for x, _ in cells), max(dist(x) for x, _ in cells)
    y0, y1 = min(y for _, y in cells), max(y for _, y in cells)
    border = {(x, y) for x, y in cells
              if not all(inside(x + dx, y + dy) for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))}
    # Tinted, not black: thin parts must stay visible on the dark navy background.
    edge = tuple((3 * a + b) // 4 for a, b in zip(ramp[0], OUTLINE))
    for x, y in cells:
        if (x, y) in border:
            px[x, y] = edge + (255,)
            continue
        ny = (y - y0) / max(1, y1 - y0)
        if not up:
            ny = 1 - ny  # enemies are flipped afterwards; light must still come from above
        nx = (dist(x) - x0) / max(1, x1 - x0)
        tone = 3.5 - 1.7 * nx - 1.5 * ny
        above, below = ((x, y - 1), (x, y + 1)) if up else ((x, y + 1), (x, y - 1))
        if above in border:
            tone += 1.2
        if below in border:
            tone -= 0.9
        if squeeze[0 if x < w // 2 else 1] < 1:
            tone -= 0.7  # the lowered wing turns away from the light
        tone += (BAYER[y % 4][x % 4] + 0.5) / 16 - 0.5
        px[x, y] = ramp[max(0, min(4, round(tone)))] + (255,)


def draw_jet(img, jet, frame, squeeze):
    x0, y0, half, length, color = jet
    w, _ = img.size
    px, ramp = img.load(), RAMPS[color]
    length = max(4, round(length * JET_LENGTH[frame]))
    for side, k in enumerate(squeeze):
        for i in range(length):
            t = i / length
            r = half - 1 if i == 0 else half if t < 0.25 else half * (1 - (t - 0.25) / 0.75)
            if t > 0.8 and (i + frame) % 2:
                continue  # broken tail
            for d in range(-math.ceil(r), math.ceil(r) + 1):
                if abs(d) > r + 0.3:
                    continue
                x = round(x0 * k) + d
                core = t < 0.32 and abs(d) < half * 0.75
                tone = 4 if core else 3 if t < 0.5 else 2
                for col in ([w // 2 + x, w // 2 - 1 - x] if x0 == 0 else [w // 2 + x if side else w // 2 - 1 - x]):
                    if px[col, y0 + FLAME_ROOM + i][3] == 0:
                        px[col, y0 + FLAME_ROOM + i] = ramp[tone] + (255,)


def draw_ship(ship, frame, bank=False):
    w, h = ship["size"]
    squeeze = (0.72, 0.94) if bank else (1, 1)
    img = Image.new("RGBA", (w, h + 2 * FLAME_ROOM))
    for color, poly in ship["panels"]:
        draw_panel(img, panel_mask(*img.size, poly, squeeze), RAMPS[color], ship["up"], squeeze)
    px = img.load()
    for x, y, n in ship["vents"]:
        for i in range(n):
            for col, k in ((w // 2 - 1 - round((x + i) * squeeze[0]), 0), (w // 2 + round((x + i) * squeeze[1]), 1)):
                px[col, y + FLAME_ROOM] = OUTLINE + (255,)
    # Canopy is the last panel: a glint slides over it, one step per frame.
    canopy = [y for _, y in ship["panels"][-1][1]]
    glint = min(canopy) + 3 + frame * (max(canopy) - min(canopy) - 5) // FRAMES
    for x, y in ((0, glint), (1, glint), (0, glint + 1)):
        px[w // 2 - 1 - x, y + FLAME_ROOM] = (255, 255, 255, 255)
    for jet in ship["jets"]:
        draw_jet(img, jet, frame, squeeze)
    return img if ship["up"] else img.transpose(Image.FLIP_TOP_BOTTOM)


def draw_orb(size, radius):
    """Round energy shot: white core, saturated rim, dark outline. Unlike the player's golden darts."""
    img = Image.new("RGBA", (size, size))
    px, c = img.load(), size / 2 - 0.5
    for y in range(size):
        for x in range(size):
            d = math.hypot(x - c, y - c) / radius
            if d <= 1:
                px[x, y] = (OUTLINE if d > 0.86 else RAMPS["magenta"][2 if d > 0.66 else 3 if d > 0.48 else 4]) + (255,)
            if d <= 0.3:
                px[x, y] = (255, 255, 255, 255)
    return img


def draw_charge(ship, frame):
    img = draw_ship(ship, frame)
    orb = draw_orb(12, (3.2, 4.2, 5.2, 4.2)[frame])
    img.alpha_composite(orb, (img.width // 2 - 6, img.height - FLAME_ROOM - 7))
    return img


def silhouette(img):
    out = Image.new("RGBA", img.size)
    out.paste((255, 255, 255, 255), (0, 0), img.getchannel("A"))
    return out


def draw_explosion(frame, count, size=48):
    """Fireball that breaks into smoke and square debris (GDD 3.8)."""
    rnd = random.Random(7)
    img = Image.new("RGBA", (size, size))
    px, c, t = img.load(), size / 2 - 0.5, (frame + 1) / count
    blobs = [(rnd.uniform(0, math.tau), rnd.uniform(0.25, 1), rnd.uniform(0.55, 1)) for _ in range(11)]
    hot = [(255, 255, 255), (255, 244, 170), (255, 196, 64), (244, 116, 30), (176, 44, 40), (84, 34, 62)]
    for y in range(size):
        for x in range(size):
            best = 0.0
            for a, far, big in blobs:
                reach, r = far * 17 * math.sqrt(t), big * 12 * (1 - 0.85 * t * t) * min(1, t * 3)
                d = math.hypot(x - c - math.cos(a) * reach, y - c - math.sin(a) * reach)
                best = max(best, 1 - d / r if r > 0 else 0)
            hollow = math.hypot(x - c, y - c) < 20 * (t - 0.55)
            if best > 0.05 and not hollow:
                tone = (1 - best) * 3 + t * 3.4 - 0.6 + (BAYER[y % 4][x % 4] / 16 - 0.5)
                px[x, y] = hot[max(0, min(5, round(tone)))] + (255,)
    for _ in range(16):
        a, v, s = rnd.uniform(0, math.tau), rnd.uniform(14, 24), rnd.choice((1, 2, 2))
        x, y = round(c + math.cos(a) * v * math.sqrt(t)), round(c + math.sin(a) * v * math.sqrt(t))
        if t < 0.95 and 0 <= x < size - s and 0 <= y < size - s:
            img.paste(hot[1 if t < 0.5 else 3] + (255,), (x, y, x + s, y + s))
    return img


def draw_reactor(frame, count, size=48):
    """Round, wingless bomb: a steel cage with six clamps around a pulsing radioactive core (GDD 4.1)."""
    img = Image.new("RGBA", (size, size))
    px, c = img.load(), size / 2 - 0.5
    steel, lime = RAMPS["steel"], RAMPS["lime"]
    pulse = 0.5 - 0.5 * math.cos(frame * math.tau / count)
    core = 7 + 3.5 * pulse
    for y in range(size):
        for x in range(size):
            dx, dy = x - c, y - c
            d, a = math.hypot(dx, dy), math.atan2(dy, dx)
            light = (BAYER[y % 4][x % 4] + 0.5) / 16 - 0.5 - (dx + 2 * dy) / 26  # lit from the upper left
            clamp = abs((a / math.tau * 6) % 1 - 0.5) * math.tau / 6 * d < 3.4
            tone = lambda base: max(0, min(4, round(base + light)))
            if d < core:
                px[x, y] = ((255, 255, 255) if d < core * 0.45 else lime[4] if d < core * 0.75 else lime[3]) + (255,)
            elif d < 12:
                glow = (12 - d) / (12 - core) + pulse - 0.4
                px[x, y] = (lime[1 if glow < 0.45 else 2] if glow > (BAYER[y % 4][x % 4] + 0.5) / 16 else OUTLINE) + (255,)
            elif clamp and d < 22.5:
                edge = d > 21.3 or d < 13 or abs((a / math.tau * 6) % 1 - 0.5) * math.tau / 6 * d > 2.4
                px[x, y] = (OUTLINE if edge else RAMPS["orange"][tone(2)] if d > 17 else steel[tone(3)]) + (255,)
            elif d < 18.5:
                px[x, y] = (OUTLINE if d > 17.5 or d < 13 else steel[tone(1.6)]) + (255,)
    return img


def draw_shockwave(frame, count, radius=96):
    """Blast ring at its true size: radius is Shockwave.radius in pixels, reached in the last frame."""
    size = 2 * radius + 4
    img = Image.new("RGBA", (size, size))
    px, c, lime = img.load(), size / 2 - 0.5, RAMPS["lime"]
    t = (frame + 1) / count
    r, width, fade = radius * t, 20 * (1 - 0.55 * t), 1 - 0.75 * max(0, t - 0.4) / 0.6
    for y in range(size):
        for x in range(size):
            d = math.hypot(x - c, y - c)
            if d > r or d < r - width:
                continue
            k = 1 - (r - d) / width  # 1 at the front, 0 at the tail
            if min(1, 0.15 + k * 1.3) * fade <= (BAYER[y % 4][x % 4] + 0.5) / 16:
                continue
            px[x, y] = ((255, 255, 255) if k > 0.88 else lime[4] if k > 0.7 else lime[3] if k > 0.45 else lime[2]) + (255,)
    return img


def draw_aura(frame, size=88):
    """Energy shell around the ship: soft dithered glow, a bright rim and arcs that run around it (GDD 3.5)."""
    img = Image.new("RGBA", (size, size))
    px, c, ramp = img.load(), size / 2 - 0.5, RAMPS["cyan"]
    for y in range(size):
        for x in range(size):
            a = math.atan2(y - c, x - c)
            r = 38 + 0.7 * math.sin(6 * a + frame * math.tau / FRAMES) + (0, 0.7, 1.2, 0.7)[frame]
            d = math.hypot(x - c, y - c) / r
            arc = (a / math.tau * 3 - frame / FRAMES) % 1 < 0.3
            if 0.94 < d <= 1:
                px[x, y] = ((255, 255, 255) if arc else ramp[3]) + (255,)
            elif 0.9 < d <= 1.05:
                px[x, y] = ramp[3 if arc else 2] + (220,)
            elif d <= 0.9 and max(0, d - 0.45) * 1.7 > (BAYER[y % 4][x % 4] + 0.5) / 16:
                px[x, y] = ramp[2] + (110,)
    return img


def draw_glint(frame, count, size=72):
    """Near miss: four needles of light that fly outwards around the ship, so the ship itself stays visible."""
    img = Image.new("RGBA", (size, size))
    px, c, ramp = img.load(), size / 2 - 0.5, RAMPS["cyan"]
    t = (frame + 1) / count
    near, far = 14 + 16 * t, 24 + 12 * t
    for y in range(size):
        for x in range(size):
            dx, dy = abs(x - c), abs(y - c)
            along, across = (dx + dy) / math.sqrt(2), abs(dx - dy) / math.sqrt(2)  # on the diagonals
            if near < along < far:
                half = 2.6 * (1 - t * 0.6) * math.sin(math.pi * (along - near) / (far - near))
                if across < half:
                    px[x, y] = ((255, 255, 255) if across < half * 0.5 else ramp[3]) + (255,)
    return img


def draw_laser(w=8, h=28):
    """Fever shot: long white core in a cyan sheath. Never magenta, that is the enemy's colour."""
    img = Image.new("RGBA", (w, h))
    px, ramp = img.load(), RAMPS["cyan"]
    for y in range(h):
        half = min(w / 2, 1 + y * 0.8, 1 + (h - 1 - y) * 0.35)
        for x in range(w):
            d = abs(x - (w - 1) / 2)
            if d < half:
                px[x, y] = ((255, 255, 255) if d < 1 or (d < 2 and y < h * 0.6) else ramp[3] if d < 3 else ramp[2]) + (255,)
    return img


def draw_bar(fill, w=240, h=10):
    """Fever bar in 10 segments. The fill is white, HudView tints it."""
    img = Image.new("RGBA", (w, h))
    draw = ImageDraw.Draw(img)
    if not fill:
        draw.rectangle((1, 0, w - 2, h - 1), fill=RAMPS["steel"][2] + (255,))
        draw.rectangle((0, 1, w - 1, h - 2), fill=RAMPS["steel"][2] + (255,))
        draw.rectangle((2, 2, w - 3, h - 3), fill=OUTLINE + (255,))
        return img
    for i in range(10):
        x0, x1 = 2 + round(i * (w - 4) / 10), 2 + round((i + 1) * (w - 4) / 10) - 2
        draw.rectangle((x0, 2, x1, h - 3), fill=(205, 205, 205, 255))
        draw.rectangle((x0, 2, x1, 3), fill=(255, 255, 255, 255))
        draw.rectangle((x0, h - 3, x1, h - 3), fill=(140, 140, 140, 255))
    return img


def main(out):
    out.mkdir(parents=True, exist_ok=True)
    for name, ship in SHIPS.items():
        for i in range(FRAMES):
            draw_ship(ship, i).save(out / f"{name}_{i}.png")
            if name == "Player":
                draw_ship(ship, i, bank=True).save(out / f"{name}Bank_{i}.png")  # banks left; flip for right
        if name != "Player":
            silhouette(draw_ship(ship, 0)).save(out / f"{name}Hit.png")
        if ship.get("charge"):
            for i in range(FRAMES):
                draw_charge(ship, i).save(out / f"{name}Charge_{i}.png")
    for i in range(FRAMES):
        draw_orb(16, (6.6, 7.2, 7.8, 7.2)[i]).save(out / f"EnemyBullet_{i}.png")
    for i in range(7):
        draw_explosion(i, 7).save(out / f"Explosion_{i}.png")
    for i in range(12):
        draw_reactor(i, 12).save(out / f"Reactor_{i}.png")
    silhouette(draw_reactor(0, 12)).save(out / "ReactorHit.png")
    for i in range(8):
        draw_shockwave(i, 8).save(out / f"Shockwave_{i}.png")
    for i in range(FRAMES):
        draw_aura(i).save(out / f"FeverAura_{i}.png")
    for i in range(5):
        draw_glint(i, 5).save(out / f"NearMiss_{i}.png")
    draw_laser().save(out / "FeverBullet.png")
    draw_bar(fill=False).save(out / "FeverBar.png")
    draw_bar(fill=True).save(out / "FeverBarFill.png")


if __name__ == "__main__":
    main(Path(sys.argv[1]) if len(sys.argv) > 1 else ART)
