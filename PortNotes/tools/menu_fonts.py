# Bakes the menu fonts for the languages whose letters the menu font (Collection/font, Cordy 2's lettering)
# lacks: Assets/Collection/Resources/Collection/font_<set>.png + .json for ru, ja, ko, zh, same format as
# font.json (Cordy 2 glyph metrics: pixelOffset/pixelWidth/Height in font units, 44 = a line).
# Each holds only what that language's texts (Resources/Collection/texts.txt) and the game names need:
#   - letters the menu font has are copied from font.png (3x, white fill, navy outline);
#   - the others are drawn from Noto Sans Bold (PortNotes/fonts) at the same cap height, with the same outline
#     (a soft disk around the letter, offset down-right like a shadow).
# Needs Pillow + numpy (run without -I). usage: python PortNotes/tools/menu_fonts.py [preview.png]
import sys
sys.path.insert(0, r"E:\Claude\.claude\skills\python-safe-scripts\scripts")
import memguard
memguard.limit(max_mb=2000, max_seconds=300)

import os, json, math, uuid
import numpy as np
from PIL import Image, ImageDraw, ImageFont

sys.stdout.reconfigure(encoding="utf-8")
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RES = os.path.join(ROOT, "Assets", "Collection", "Resources", "Collection")
FONTS = os.path.join(ROOT, "PortNotes", "fonts")
NOTO = {"ru": "NotoSansJP-Bold.otf", "ja": "NotoSansJP-Bold.otf", "ko": "NotoSansKR-Bold.otf",
        "zh": "NotoSansSC-Bold.otf"}
GAME_NAMES = "Cordy Cordy 2 Cordy Sky CORDY SKY 0123456789"
S = 3                       # texels per font unit, as font.png
FILL = (255, 255, 255)
LINE = (11, 51, 80)         # the outline colour of font.png
OUT_R, OUT_DX, OUT_DY = 3.7, 2.3, 1.9   # outline: disk radius and offset, font units (measured on font.png)
CAP_TOP, PEN_X = 10.0, 7.0  # where a capital's fill starts in Cordy 2's metrics (line top / pen = 0)
CAP = 30.0                  # cap height, font units
GAP = 3


def texts():
    blocks, cur = {}, None
    for raw in open(os.path.join(RES, "texts.txt"), encoding="utf-8"):
        line = raw.rstrip("\n")
        if not line.strip() or line.startswith("#"):
            cur = None
            continue
        if cur is None:
            cur = blocks.setdefault(line.strip(), {})
            continue
        lang, _, text = line.partition(": ")
        cur[lang] = text
    return blocks


def main():
    main_json = json.load(open(os.path.join(RES, "font.json"), encoding="utf-8"))
    main_png = np.asarray(Image.open(os.path.join(RES, "font.png")).convert("RGBA"))
    MW, MH = main_png.shape[1], main_png.shape[0]
    main_glyphs = {g["letter"]: g for g in main_json["glyphs"]}
    blocks = texts()
    latin_missing = set()
    for b in blocks.values():
        for lang in ("en", "es", "fr", "de", "it"):
            latin_missing |= {c for c in b.get(lang, "") if c not in main_glyphs}
    if latin_missing:
        print("WARNING: the menu font lacks", "".join(sorted(latin_missing)))
    previews = []
    for name, otf in NOTO.items():
        chars = set(GAME_NAMES) | {" "}
        for b in blocks.values():
            chars |= set(b.get(name, "").replace("{0}", ""))
        font = ImageFont.truetype(os.path.join(FONTS, otf), 100)
        l, t, r, bt = font.getbbox("H", anchor="ls")
        size = 100 * CAP / (bt - t)
        font = ImageFont.truetype(os.path.join(FONTS, otf), int(round(size * S)))
        cells = []   # (char, rgba array, pixelOffsetX, pixelOffsetY, advance)
        for ch in sorted(chars):
            if ch in main_glyphs:
                g = main_glyphs[ch]
                x0, x1 = int(round(g["u0"] * MW)), int(round(g["u1"] * MW))
                y0, y1 = int(round(g["v0"] * MH)), int(round(g["v1"] * MH))
                cells.append((ch, main_png[y0:y1, x0:x1], g["pixelOffsetX"], g["pixelOffsetY"], g["actualWidth"]))
            else:
                cells.append(draw(ch, font))
        previews.append((name, write(name, cells)))
    if len(sys.argv) > 1:
        preview(sys.argv[1], previews, blocks)


def draw(ch, font):
    adv = font.getlength(ch) / S
    l, t, r, b = font.getbbox(ch, anchor="ls")
    if r <= l or b <= t:
        return (ch, np.zeros((1, 1, 4), np.uint8), 0.0, 0.0, adv)
    pad = int(math.ceil((OUT_R + max(OUT_DX, OUT_DY)) * S)) + 2
    w, h = r - l + pad * 2, b - t + pad * 2
    img = Image.new("L", (w, h), 0)
    ImageDraw.Draw(img).text((pad - l, pad - t), ch, font=font, fill=255, anchor="ls")
    fill = np.asarray(img).astype(np.float32) / 255.0
    line = np.zeros_like(fill)
    rr = OUT_R * S
    cx, cy = OUT_DX * S, OUT_DY * S
    for dy in range(int(-rr), int(rr) + 1):
        for dx in range(int(-rr), int(rr) + 1):
            d = math.hypot(dx, dy)
            if d > rr + 0.5:
                continue
            wgt = min(1.0, rr + 0.5 - d)
            sx, sy = int(round(dx + cx)), int(round(dy + cy))
            shifted = np.zeros_like(fill)
            ys = slice(max(0, sy), h + min(0, sy)); yd = slice(max(0, -sy), h + min(0, -sy))
            xs = slice(max(0, sx), w + min(0, sx)); xd = slice(max(0, -sx), w + min(0, -sx))
            shifted[ys, xs] = fill[yd, xd]
            line = np.maximum(line, shifted * wgt)
    alpha = np.maximum(fill, line)
    rgb = np.array(LINE, np.float32)[None, None, :] * (1 - fill[..., None]) + np.array(FILL, np.float32)[None, None, :] * fill[..., None]
    rgba = np.concatenate([rgb, alpha[..., None] * 255], axis=2)
    nz_y, nz_x = np.nonzero(alpha > 0.004)
    y0, y1, x0, x1 = nz_y.min(), nz_y.max() + 1, nz_x.min(), nz_x.max() + 1
    rgba = rgba[y0:y1, x0:x1]
    # position: the glyph's baseline sits where a capital's fill ends (CAP_TOP + CAP), pen at PEN_X
    ox = PEN_X + (l - pad + x0) / S
    oy = CAP_TOP + CAP + (t - pad + y0) / S
    return (ch, (rgba + 0.5).clip(0, 255).astype(np.uint8), ox, oy, adv)


def write(name, cells):
    width = 1024
    order = sorted(cells, key=lambda c: -c[1].shape[0])
    x = y = GAP
    shelf = 0
    spots = {}
    for c in order:
        h, w = c[1].shape[:2]
        if x + w + GAP > width:
            x, y, shelf = GAP, y + shelf + GAP, 0
        spots[c[0]] = (x, y)
        x += w + GAP
        shelf = max(shelf, h)
    height = 1 << max(8, int(y + shelf + GAP - 1).bit_length())
    atlas = np.zeros((height, width, 4), np.uint8)
    atlas[..., :3] = LINE
    glyphs = []
    for ch, a, ox, oy, adv in cells:
        x, y = spots[ch]
        h, w = a.shape[:2]
        atlas[y:y + h, x:x + w] = a
        glyphs.append({"letter": ch, "u0": x / width, "u1": (x + w) / width, "v0": y / height, "v1": (y + h) / height,
                       "pixelOffsetX": round(float(ox), 3), "pixelOffsetY": round(float(oy), 3),
                       "pixelWidth": round(w / S, 3), "pixelHeight": round(h / S, 3), "actualWidth": round(float(adv), 3)})
    png = os.path.join(RES, f"font_{name}.png")
    Image.fromarray(atlas, "RGBA").save(png, optimize=True)
    with open(os.path.join(RES, f"font_{name}.json"), "w", encoding="utf-8", newline="\n") as f:
        json.dump({"fontSize": 44, "ascent": 40.390625, "glyphs": glyphs}, f, ensure_ascii=False)
    meta = png + ".meta"
    if not os.path.exists(meta):
        src = open(os.path.join(RES, "font.png.meta"), encoding="utf-8").read()
        old = [l for l in src.split("\n") if l.startswith("guid: ")][0]
        with open(meta, "w", encoding="utf-8", newline="\n") as f:
            f.write(src.replace(old, "guid: " + uuid.uuid4().hex))
    print(f"font_{name}: {len(cells)} glyphs, {width}x{height}")
    return atlas


def preview(path, previews, blocks):
    rows = []
    for name, atlas in previews:
        img = Image.fromarray(atlas, "RGBA")
        bg = Image.new("RGBA", img.size, (60, 70, 160, 255))
        bg.alpha_composite(img)
        rows.append(bg.crop((0, 0, 1024, min(img.size[1], 300))))
    out = Image.new("RGBA", (1024, sum(r.size[1] for r in rows)))
    y = 0
    for r in rows:
        out.paste(r, (0, y))
        y += r.size[1]
    out.save(path)


if __name__ == "__main__":
    main()
