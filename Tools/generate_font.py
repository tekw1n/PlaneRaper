#!/usr/bin/env python3
"""Builds the 5x7 pixel font of the HUD as Assets/Art/Fonts/PlaneRaper.ttf. Needs fontTools.

One font pixel is 1/8 em, so sizes that are multiples of 8 stay crisp. Lower case maps to upper case, except "x".
"""
from pathlib import Path

from fontTools.fontBuilder import FontBuilder
from fontTools.pens.ttGlyphPen import TTGlyphPen

OUT = Path(__file__).resolve().parent.parent / "Assets" / "Art" / "Fonts" / "PlaneRaper.ttf"
PX = 128  # font units per pixel
ROWS = 7

# Seven rows per glyph, top to bottom; "/" separates the rows.
GLYPHS = {
    "0": ".###./##.##/##.##/##.##/##.##/##.##/.###.", "1": ".##../###../.##../.##../.##../.##../####.",
    "2": "####./...##/...##/.###./##.../##.../#####", "3": "####./...##/...##/.###./...##/...##/####.",
    "4": "##.##/##.##/##.##/#####/...##/...##/...##", "5": "#####/##.../##.../####./...##/...##/####.",
    "6": ".###./##.../##.../####./##.##/##.##/.###.", "7": "#####/...##/...##/..##./..##./.##../.##..",
    "8": ".###./##.##/##.##/.###./##.##/##.##/.###.", "9": ".###./##.##/##.##/.####/...##/...##/.###.",
    "A": ".###./##.##/##.##/#####/##.##/##.##/##.##", "B": "####./##.##/##.##/####./##.##/##.##/####.",
    "C": ".####/##.../##.../##.../##.../##.../.####", "D": "####./##.##/##.##/##.##/##.##/##.##/####.",
    "E": "#####/##.../##.../####./##.../##.../#####", "F": "#####/##.../##.../####./##.../##.../##...",
    "G": ".####/##.../##.../##.##/##.##/##.##/.####", "H": "##.##/##.##/##.##/#####/##.##/##.##/##.##",
    "I": "####./.##../.##../.##../.##../.##../####.", "J": "..###/...##/...##/...##/...##/##.##/.###.",
    "K": "##.##/##.##/####./###../####./##.##/##.##", "L": "##.../##.../##.../##.../##.../##.../#####",
    "M": "#...#/##.##/#####/#.#.#/#...#/#...#/#...#", "N": "##..#/###.#/###.#/#####/#.###/#.###/#..##",
    "O": ".###./##.##/##.##/##.##/##.##/##.##/.###.", "P": "####./##.##/##.##/####./##.../##.../##...",
    "Q": ".###./##.##/##.##/##.##/##.##/.###./...##", "R": "####./##.##/##.##/####./####./##.##/##.##",
    "S": ".####/##.../##.../.###./...##/...##/####.", "T": "#####/.###./.###./.###./.###./.###./.###.",
    "U": "##.##/##.##/##.##/##.##/##.##/##.##/.###.", "V": "##.##/##.##/##.##/##.##/##.##/.###./..#..",
    "W": "#...#/#...#/#.#.#/#####/#####/##.##/#...#", "X": "##.##/##.##/.###./..#../.###./##.##/##.##",
    "Y": "##.##/##.##/##.##/.###./..#../..#../..#..", "Z": "#####/...##/..##./.##../##.../##.../#####",
    "x": "...../...../##.##/.###./..#../.###./##.##", "!": ".##../.##../.##../.##../.##../...../.##..",
    ".": "...../...../...../...../...../.##../.##..", ",": "...../...../...../...../.##../.##../.#...",
    ":": "...../.##../.##../...../.##../.##../.....", "+": "...../..#../..#../#####/..#../..#../.....",
    "-": "...../...../...../#####/...../...../.....", "%": "##..#/##.#./...#./..#../.#.../.#.##/#..##",
    " ": "...../...../...../...../...../...../.....",
}


def draw(rows):
    pen = TTGlyphPen(None)
    for y, row in enumerate(rows):
        x = 0
        while x < len(row):
            end = x
            while end < len(row) and row[end] == "#":
                end += 1
            if end > x:  # one rectangle per horizontal run, clockwise
                x0, x1, top = x * PX, end * PX, (ROWS - y) * PX
                pen.moveTo((x0, top - PX))
                pen.lineTo((x0, top))
                pen.lineTo((x1, top))
                pen.lineTo((x1, top - PX))
                pen.closePath()
            x = end + 1
    return pen.glyph()


def main():
    names = {c: f"uni{ord(c):04X}" for c in GLYPHS}
    glyphs = {".notdef": draw(["#####"] * ROWS)}
    for char, rows in GLYPHS.items():
        rows = rows.split("/")
        assert len(rows) == ROWS and all(len(r) == 5 for r in rows), char
        glyphs[names[char]] = draw(rows)
    cmap = {ord(c): n for c, n in names.items()}
    for char in GLYPHS:
        cmap.setdefault(ord(char.lower()), names[char])

    font = FontBuilder(8 * PX, isTTF=True)
    font.setupGlyphOrder(list(glyphs))
    font.setupCharacterMap(cmap)
    font.setupGlyf(glyphs)
    font.setupHorizontalMetrics({n: (6 * PX, font.font["glyf"][n].xMin if glyphs[n].numberOfContours else 0) for n in glyphs})
    font.setupHorizontalHeader(ascent=ROWS * PX, descent=-PX)
    font.setupNameTable({"familyName": "PlaneRaper", "styleName": "Regular"})
    font.setupOS2(sTypoAscender=ROWS * PX, sTypoDescender=-PX, usWinAscent=ROWS * PX, usWinDescent=PX)
    font.setupPost()
    font.font["head"].created = font.font["head"].modified = 0  # same bytes on every run
    font.font.recalcTimestamp = False
    OUT.parent.mkdir(parents=True, exist_ok=True)
    font.save(OUT)


if __name__ == "__main__":
    main()
