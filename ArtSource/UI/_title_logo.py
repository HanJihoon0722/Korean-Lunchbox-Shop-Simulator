# 메인 화면 게임 로고(Korean Lunchbox Shop Simulator)를 주아체 글자와 게임 안 도시락 그림(TitleLunchbox.png)으로 만드는 스크립트. 첫 인자는 저장할 파일이다
import math, os, sys
from PIL import Image, ImageChops, ImageDraw, ImageEnhance, ImageFilter, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.join(HERE, "../..")
OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(ROOT, "Assets/05. Art/UI/T_UI_TitleLogo.png")
W, H = 2700, 1360
INK, CREAM, YELLOW, ORANGE = (58, 30, 18), (255, 249, 232), (255, 212, 58), (244, 138, 40)
FONT = os.path.join(ROOT, "Assets/08. Fonts/BMJUA_ttf.ttf")

def letters(text, size, center, spacing, arc, tilt):
    """글자마다 자리와 기울기를 조금씩 달리해 통통 튀게 놓은 글자 모양(마스크)"""
    font = ImageFont.truetype(FONT, size); mask = Image.new("L", (W, H), 0)
    widths = [font.getlength(c) + spacing for c in text]; x = center[0] - sum(widths) / 2
    for i, c in enumerate(text):
        t = (x + widths[i] / 2 - center[0]) / (sum(widths) / 2)
        tile = Image.new("L", (size * 2, size * 2), 0)
        ImageDraw.Draw(tile).text((size, size), c, font=font, fill=255, anchor="mm")
        tile = tile.rotate(-t * tilt + (2.2 if i % 2 else -2.2), Image.BICUBIC)
        y = center[1] + arc * t * t + (size * .02 if i % 2 else -size * .02)
        spot = (round(x + widths[i] / 2 - size), round(y - size)); layer = Image.new("L", (W, H), 0); layer.paste(tile, spot)
        mask = ImageChops.lighter(mask, layer); x += widths[i]
    return mask

def grow(mask, r):
    """마스크를 r픽셀만큼 둥글게 부풀린다"""
    out = mask
    for k in (r, r * .6, r * .25):
        for i in range(72):
            a = math.radians(i * 5); out = ImageChops.lighter(out, shift(mask, round(k * math.cos(a)), round(k * math.sin(a))))
    return out

def gradient(top, bottom, y0, y1):
    g = Image.new("RGB", (1, H)); px = g.load()
    for y in range(H):
        t = min(1, max(0, (y - y0) / (y1 - y0))); px[0, y] = tuple(round(a + (b - a) * t) for a, b in zip(top, bottom))
    return g.resize((W, H))

def shift(mask, dx, dy):
    out = Image.new("L", mask.size, 0); out.paste(mask, (dx, dy)); return out

rows = [
    (letters("KOREAN", 330, (900, 320), 6, 26, 5), gradient(CREAM, (255, 236, 196), 150, 440)),
    (letters("LUNCHBOX", 500, (1350, 715), 2, 40, 7), gradient((255, 226, 92), ORANGE, 500, 960)),
    (letters("SHOP SIMULATOR", 236, (1350, 1085), 8, 34, 6), gradient(CREAM, (255, 236, 196), 985, 1195)),
]
box = Image.open(os.path.join(HERE, "TitleLunchbox.png")).convert("RGBA")
a = box.split()[3]; tone = [round(255 * min(.95, (v / 255) ** .8 * .95)) for v in range(256)]  # 밥이 하얗게 날아가지 않게 밝은 곳을 누르고 어두운 곳을 올린다
r, g, b, _ = box.split(); box = Image.merge("RGB", (r.point(tone), g.point(lambda v: round(tone[v] * .975)), b.point(lambda v: round(tone[v] * .92))))
box = ImageEnhance.Color(box).enhance(1.2); box.putalpha(a)
box = box.resize((800, round(800 * box.height / box.width)), Image.LANCZOS).rotate(-9, Image.BICUBIC, expand=True)
spot = (1370, 30); plate = Image.new("RGBA", (W, H), (0, 0, 0, 0)); plate.paste(box, spot)
sticks = Image.new("L", (W, H), 0); d = ImageDraw.Draw(sticks)  # 도시락 뒤에서 나오는 젓가락
for x0, y0, x1, y1 in ((1970, 340, 2370, 50), (2010, 380, 2415, 115)):
    a = math.atan2(y1 - y0, x1 - x0); nx, ny = -math.sin(a), math.cos(a)
    d.polygon([(x0 + nx * 9, y0 + ny * 9), (x1 + nx * 17, y1 + ny * 17), (x1 - nx * 17, y1 - ny * 17), (x0 - nx * 9, y0 - ny * 9)], fill=255)
    d.ellipse((x1 - 17, y1 - 17, x1 + 17, y1 + 17), fill=255)

whole = ImageChops.lighter(plate.split()[3], sticks)
for mask, _ in rows: whole = ImageChops.lighter(whole, mask)
outline = grow(whole, 40); side = outline
for i in range(1, 6): side = ImageChops.lighter(side, shift(outline, 0, i * 5))  # 아래로 두툼한 두께
out = Image.new("RGBA", (W, H), INK + (0,))
shadow = shift(side, 0, 20).filter(ImageFilter.GaussianBlur(16)).point(lambda v: v * .45)
out.putalpha(shadow)
def paint(color, mask):
    layer = color.convert("RGBA") if isinstance(color, Image.Image) else Image.new("RGBA", (W, H), color + (255,))
    layer.putalpha(mask); out.alpha_composite(layer)
paint((34, 16, 10), side); paint(INK, outline)
paint((214, 160, 96), sticks); out.alpha_composite(plate)
for mask, color in rows:
    paint(INK, grow(mask, 22))
    paint((176, 82, 20) if color is rows[1][1] else (206, 160, 104), shift(mask, 0, 10))
    paint(color, mask)
    shine = ImageChops.subtract(mask, shift(mask, 0, 12)).filter(ImageFilter.GaussianBlur(2)).point(lambda v: v * .75)
    paint((255, 255, 255), shine)
box = out.getbbox(); out = out.crop(box); out = out.resize((1600, round(1600 * out.height / out.width)), Image.LANCZOS); out.save(OUT); print(out.size)
