#!/usr/bin/env python3
"""Draws the HUD, pause and game over sprites into Assets/Art/Hud. Needs Pillow."""
import math
from pathlib import Path

from PIL import Image, ImageDraw

from generate_ships import BAYER, OUTLINE, RAMPS

OUT = Path(__file__).resolve().parent.parent / "Assets" / "Art" / "Hud"
HEARTS = 5  # HudView.HealthIcons
HEART_PITCH = 16
HEART = [
    "..###...###..",
    ".#####.#####.",
    "#############",
    "#############",
    "#############",
    ".###########.",
    "..#########..",
    "...#######...",
    "....#####....",
    ".....###.....",
    "......#......",
]


def draw_hearts(full):
    img = Image.new("RGBA", (HEARTS * HEART_PITCH, len(HEART) + 1))
    px, red, steel = img.load(), RAMPS["red"], RAMPS["steel"]
    solid = lambda x, y: 0 <= y < len(HEART) and 0 <= x < 13 and HEART[y][x] == "#"
    for y in range(len(HEART)):
        for x in range(13):
            if not solid(x, y):
                continue
            edge = not all(solid(x + dx, y + dy) for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)))
            if full:
                tone = 3 - (x + 2 * y) / 11 + (BAYER[y % 4][x % 4] + 0.5) / 16 - 0.5
                color = red[0] if edge else (255, 255, 255) if (x, y) in ((3, 2), (4, 2), (3, 3)) else red[max(1, min(3, round(tone)))]
            else:
                color = steel[2] if edge else OUTLINE
            for i in range(HEARTS):
                px[i * HEART_PITCH + x, y] = color + (255 if full or edge else 170,)
    return img


def draw_ring(fill, size=28):
    """Slow-motion gauge around an hourglass. The fill is white, HudView tints it."""
    img = Image.new("RGBA", (size, size))
    px, c = img.load(), size / 2 - 0.5
    for y in range(size):
        for x in range(size):
            d = math.hypot(x - c, y - c)
            if fill and 9.6 < d <= 12.6:
                px[x, y] = (255, 255, 255, 255)
            elif not fill and 8.8 < d <= 13.8:
                px[x, y] = (RAMPS["steel"][2] if d > 12.8 else OUTLINE) + (255,)
            elif not fill and d <= 8.8:
                px[x, y] = OUTLINE + (170,)
    if not fill:
        glass = ["#######", ".#...#.", ".#####.", "..###..", "...#...", "..#.#..", ".#.#.#.", ".#####.", "#######"]
        for y, row in enumerate(glass):
            for x, cell in enumerate(row):
                if cell == "#":
                    px[x + (size - 7) // 2, y + (size - 9) // 2] = RAMPS["steel"][4] + (255,)
    return img


def draw_frame(w, h, inside, alpha):
    """Steel frame with cut corners around a dark plate."""
    img = Image.new("RGBA", (w, h))
    draw, steel = ImageDraw.Draw(img), RAMPS["steel"]
    cut = lambda i, c: [(i + c, i), (w - 1 - i - c, i), (w - 1 - i, i + c), (w - 1 - i, h - 1 - i - c),
                        (w - 1 - i - c, h - 1 - i), (i + c, h - 1 - i), (i, h - 1 - i - c), (i, i + c)]
    draw.polygon(cut(0, 5), fill=OUTLINE + (255,))
    draw.polygon(cut(1, 5), fill=steel[2] + (255,))
    draw.line([(6, 1), (w - 7, 1)], fill=steel[4] + (255,))
    draw.line([(6, h - 2), (w - 7, h - 2)], fill=steel[1] + (255,))
    draw.polygon(cut(3, 4), fill=OUTLINE + (255,))
    draw.polygon(cut(4, 4), fill=inside + (alpha,))
    return img


def draw_pause():
    img = draw_frame(28, 28, RAMPS["blue"][0], 200)
    draw = ImageDraw.Draw(img)
    for x in (9, 16):
        draw.rectangle((x, 8, x + 2, 19), fill=(255, 255, 255, 255))
    return img


def main():
    OUT.mkdir(parents=True, exist_ok=True)
    draw_hearts(full=True).save(OUT / "Health.png")
    draw_hearts(full=False).save(OUT / "HealthSlots.png")
    draw_ring(fill=False).save(OUT / "SlowMo.png")
    draw_ring(fill=True).save(OUT / "SlowMoFill.png")
    draw_pause().save(OUT / "Pause.png")
    draw_frame(200, 44, RAMPS["blue"][0], 255).save(OUT / "Button.png")
    draw_frame(296, 304, (16, 20, 46), 235).save(OUT / "Panel.png")


if __name__ == "__main__":
    main()
