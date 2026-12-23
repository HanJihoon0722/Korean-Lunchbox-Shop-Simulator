# 거리 간판 그림 한 장(T_Env_StreetSign)과 간판 자리표(_street_signs.json)를 그리는 스크립트. 프로젝트 폴더에서 실행한다
import sys, json, random, colorsys
sys.path.insert(0, "ArtSource/Blend/Environment")
from PIL import Image, ImageDraw, ImageFont, ImageFilter, ImageChops, ImageEnhance
from _street_data import SIGNS
OUT = "Assets/05. Art/Models/Environment/"; F = "ArtSource/Fonts/"
FONTS = {"JUA": "Assets/08. Fonts/BMJUA_ttf.ttf", "BH": F + "BlackHanSans-Regular.ttf", "DH": F + "DoHyeon-Regular.ttf", "BR": F + "NanumBrushScript-Regular.ttf", "MJ": F + "NanumMyeongjo-ExtraBold.ttf"}
S, P = 4096, 106; rng = random.Random(8); random.seed(8)
WHITE, IVORY, INK = (244, 242, 236), (232, 222, 198), (34, 32, 34)
RED, BLUE, NAVY, GREEN, YEL, ORG, PINK, TEAL, WINE, BLK, BRN, SKY, PUR = (186, 38, 36), (34, 78, 160), (28, 42, 84), (24, 104, 66), (240, 196, 44), (222, 108, 32), (206, 78, 126), (20, 116, 122), (112, 28, 40), (30, 28, 30), (88, 56, 34), (112, 168, 210), (92, 56, 130)
PAIR = [(RED, WHITE), (WHITE, RED), (BLUE, WHITE), (WHITE, BLUE), (NAVY, YEL), (GREEN, WHITE), (WHITE, GREEN), (YEL, INK), (YEL, RED), (ORG, WHITE), (WHITE, PINK), (PINK, WHITE), (TEAL, WHITE), (WINE, IVORY), (BLK, YEL), (BLK, WHITE), (IVORY, BRN), (BRN, IVORY), (SKY, NAVY), (PUR, WHITE), (WHITE, INK)]
def fnt(k, n): return ImageFont.truetype(FONTS[k], max(6, int(n)))
def text(d, box, t, k, fill, big=999, stroke=None, sw=0, al="c"):
    w, h = box[2] - box[0], box[3] - box[1]; n = min(big, h * 1.5)
    while True:
        f = fnt(k, n); b = d.textbbox((0, 0), t, font=f, stroke_width=int(n * sw))
        if (b[2] - b[0] <= w and b[3] - b[1] <= h) or n < 8: break
        n *= .95
    x = box[0] + (w - b[2] + b[0]) / 2 if al == "c" else box[0]; d.text((x - b[0], box[1] + (h - b[3] + b[1]) / 2 - b[1]), t, font=f, fill=fill, stroke_width=int(n * sw), stroke_fill=stroke)
def grad(w, h, a, b, vert=False):
    g = Image.linear_gradient("L"); g = (g if vert else g.rotate(90)).resize((w, h)); return Image.composite(Image.new("RGB", (w, h), b), Image.new("RGB", (w, h), a), g)
def mix(a, b, t): return tuple(int(x + (y - x) * t) for x, y in zip(a, b))
def food(d, x, y, r):  # 접시에 담긴 음식
    d.ellipse((x - r, y - r * .72, x + r, y + r * .72), fill=(236, 232, 222)); d.ellipse((x - r * .82, y - r * .56, x + r * .82, y + r * .56), fill=(150, 62, 34))
    for _ in range(26): a, b = rng.uniform(-.6, .6) * r, rng.uniform(-.36, .36) * r; q = r * rng.uniform(.08, .2); d.ellipse((x + a - q, y + b - q * .7, x + a + q, y + b + q * .7), fill=rng.choice([(206, 120, 52), (232, 170, 84), (178, 58, 36), (104, 142, 62), (240, 222, 178)]))
def flower(d, x, y, r, c):
    import math
    for k in range(6): a = k * 1.047; d.ellipse((x + math.cos(a) * r * .55 - r * .5, y + math.sin(a) * r * .55 - r * .5, x + math.cos(a) * r * .55 + r * .5, y + math.sin(a) * r * .55 + r * .5), fill=mix(c, WHITE, .15 + .08 * k))
    d.ellipse((x - r * .28, y - r * .28, x + r * .28, y + r * .28), fill=YEL)
def weather(im, k):  # 햇빛에 바래고 빗물이 흐른 자국
    w, h = im.size; n = Image.effect_noise((max(2, w // 26), max(2, h // 26)), 60).resize((w, h), Image.BICUBIC); im = Image.composite(im, Image.blend(im, Image.new("RGB", (w, h), (176, 168, 152)), .28 * k), n)
    s = Image.effect_noise((max(2, w // 5), 1), 90).resize((w, h), Image.BICUBIC); g = Image.linear_gradient("L").resize((w, h)); m = ImageChops.multiply(s.point(lambda v: max(0, v - 150) * 2), ImageChops.invert(g)).point(lambda v: int(v * .7 * k)); im = Image.composite(Image.new("RGB", (w, h), (70, 62, 52)), im, m)
    e = Image.new("L", (w, h), 0); ImageDraw.Draw(e).rectangle((3, 3, w - 4, h - 4), fill=255); return Image.composite(im, Image.blend(im, Image.new("RGB", (w, h), (30, 28, 26)), .35), e.filter(ImageFilter.GaussianBlur(4)))
last = [None]
def draw(s):
    w, h = int(s["w"] * P), int(s["h"] * P); t, sub, st = s["t"], s["sub"], s["st"]; bg, fg = rng.choice([p for p in PAIR if p[0] != last[0]]); last[0] = bg; k = s.get("font") or rng.choice(["BH", "DH", "JUA"]); age = rng.uniform(.3, .9); m = h * .12
    im = Image.new("RGB", (w, h), bg); d = ImageDraw.Draw(im); sub = "" if st in ("old", "brush") and w / h < 3.3 else sub; split = w * .7 if sub and w / h > 2.6 else w
    if st == "flex":
        im = grad(w, h, bg, mix(bg, WHITE if sum(bg) < 380 else fg, .45)); d = ImageDraw.Draw(im)
        if sub and w > 2.6 * h:
            r = h * .42
            if s.get("kind", 7) not in (3, 4, 7): flower(d, w - h * .7, h * .5, r, PINK); flower(d, w - h * .25, h * .8, r * .5, ORG)
            else: food(d, w - h * .75, h * .52, h * .62)
            text(d, (m, h * .08, w - h * 1.55, h * .7), t, k, fg, stroke=mix(bg, INK, .5) if sum(fg) > 380 else WHITE, sw=.05); text(d, (m, h * .74, w - h * 1.55, h * .94), sub, "DH", fg)
        else: text(d, (m, m, w - m, h - m if not sub else h * .66), t, k, fg, stroke=mix(bg, INK, .5) if sum(fg) > 380 else WHITE, sw=.05); sub and text(d, (m, h * .7, w - m, h * .92), sub, "DH", fg)
    elif st == "panel":
        if sub: d.rectangle((0, h * .74, w, h), fill=fg); text(d, (m, h * .78, w - m, h * .96), sub, "DH", bg); text(d, (m, h * .08, w - m, h * .7), t, k, fg)
        else: d.rectangle((0, 0, h * .9, h), fill=fg); text(d, (h * .15, h * .15, h * .75, h * .85), t[0], "BH", bg); text(d, (h, m, w - m, h - m), t, k, fg)
    elif st == "brush":
        bg, fg = rng.choice([(IVORY, INK), (BLK, IVORY), (BRN, IVORY), ((206, 200, 186), INK)]); im = Image.new("RGB", (w, h), bg); d = ImageDraw.Draw(im)
        for _ in range(int(h / 3)): y = rng.random() * h; d.line((0, y, w, y + rng.uniform(-3, 3)), fill=mix(bg, INK if sum(bg) > 300 else WHITE, rng.uniform(.03, .1)))
        text(d, (m, 0, split - m, h), t, rng.choice(["BR", "BR", "MJ"]), fg); sub and text(d, (split, h * .3, w - m * 2, h * .62), sub, "MJ", fg); d.rectangle((split - m * 1.2, h * .66, split - m * 1.2 + h * .2, h * .86), fill=RED)
    elif st == "old":
        bg = mix(bg, (170, 164, 150), .3); fg = mix(fg, (190, 184, 170), .18); im = Image.new("RGB", (w, h), bg); d = ImageDraw.Draw(im); d.rectangle((m * .4, m * .4, w - m * .4, h - m * .4), outline=fg, width=max(2, int(h * .025)))
        text(d, (m, m, split - m, h - m), t, rng.choice(["DH", "BH", "MJ"]), fg); sub and text(d, (split, h * .3, w - m * 1.4, h * .7), sub, "DH", fg); age = 1.0
    elif st == "photo":
        c = rng.choice([WINE, BLK, RED, (60, 34, 24)]); im = grad(w, h, c, mix(c, ORG, .35)); d = ImageDraw.Draw(im); n = 2 if w > 4 * h else 1; q = h * .95
        for z in range(n): food(d, w - q * (.62 + z * 1.05), h * .52, h * .52)
        e = w - q * (.1 + n * 1.1); text(d, (m, h * .08, e, h * .68), t, k, YEL, stroke=BLK, sw=.06); text(d, (m, h * .73, e, h * .93), sub, "DH", WHITE)
    elif st in ("base", "base2"):  # 글자는 모델로 튀어나온다
        s["bg"], s["fg"] = (WHITE, NAVY) if st == "base2" else (bg, fg); im = Image.new("RGB", (w, h), s["bg"]); d = ImageDraw.Draw(im)
        for x in range(0, w, int(1.2 * P)): d.line((x, 0, x, h), fill=mix(s["bg"], INK, .3), width=2)
        if st == "base2": d.ellipse((h * .2, h * .12, h * .96, h * .88), fill=RED); [d.ellipse((h * a, h * .3, h * (a + .12), h * .42), fill=INK) for a in (.42, .58)]
        elif sub: d.rectangle((0, h * .8, w, h), fill=mix(s["bg"], INK, .35)); text(d, (m, h * .83, w - m, h * .97), sub, "DH", WHITE)
    elif st == "blade":
        n = len(t); c = w * .84; d.rectangle((3, 3, w - 4, h - 4), outline=fg, width=3)
        for i, ch in enumerate(t): z = (h - m) / n; m2 = w * .1; text(d, (m2, w * .08 + i * (h - w * .16) / n + 2, w - m2, w * .08 + (i + 1) * (h - w * .16) / n - 2), ch, k, fg)
    elif st == "vinyl": im = Image.new("RGB", (w, h), mix(bg, INK, .1)); d = ImageDraw.Draw(im); text(d, (m, m, w - m, h - m), t, k, fg)
    elif st == "banner": bg, fg = rng.choice([(YEL, RED), (WHITE, BLUE), (YEL, INK), (ORG, WHITE)]); im = Image.new("RGB", (w, h), bg); d = ImageDraw.Draw(im); text(d, (m * 2, m, w - m * 2, h - m), t, "BH", fg)
    elif st == "stand": c = rng.choice([YEL, ORG, WHITE]); im = Image.new("RGB", (w, h), c); d = ImageDraw.Draw(im); a, _, b = t.partition(" "); a, b = (a, b) if b else (t[:2], t[2:]); text(d, (8, 10, w - 8, h * .4), a, "BH", RED); text(d, (8, h * .43, w - 8, h * .73), b, "BH", BLUE); d.rectangle((0, h * .78, w, h), fill=RED); text(d, (8, h * .81, w - 8, h * .96), "정성껏 준비", "DH", WHITE)
    elif st == "parking": im = Image.new("RGB", (w, h), (28, 82, 170)); d = ImageDraw.Draw(im); d.rectangle((5, 5, w - 6, h - 6), outline=WHITE, width=3); text(d, (w * .05, m, w * .3, h - m), "P", "BH", YEL); text(d, (w * .34, h * .2, w * .95, h * .8), sub, "DH", WHITE); age = .3
    elif st == "poster":
        im = grad(w, h, (20, 34, 78), (16, 120, 150), True); d = ImageDraw.Draw(im)
        for i in range(9): x = w * (.18 + i * .08); d.line((w * .5 + (x - w * .5) * .2, h * .45, w * .5 + (x - w * .5) * 2.4, h), fill=(206, 150, 88), width=6)
        for x, y, z in ((.5, .5, .2), (.36, .44, .17), (.64, .44, .17), (.24, .4, .14), (.76, .4, .14)):
            X, Y, r = x * w, y * h, z * w * .42; d.ellipse((X - r, Y - r * .4, X + r, Y + r * 2.2), fill=WHITE); d.ellipse((X - r * .55, Y - r * 2.2, X + r * .55, Y - r * .9), fill=WHITE); d.polygon([(X - r * .4, Y - r * 1.4), (X + r * .4, Y - r * 1.4), (X + r * .75, Y + r * .2), (X - r * .75, Y + r * .2)], fill=WHITE); d.rectangle((X - r * .42, Y - r * 1.15, X + r * .42, Y - r * .95), fill=RED)
        d.ellipse((w * .33, h * .62, w * .67, h * .96), fill=(150, 26, 40)); d.ellipse((w * .4, h * .66, w * .5, h * .74), fill=(214, 110, 110)); [d.ellipse((w * a, h * b, w * a + 20, h * b + 24), fill=INK) for a, b in ((.52, .7), (.57, .74), (.51, .77))]
        text(d, (w * .06, h * .04, w * .94, h * .2), t, "BH", YEL, stroke=NAVY, sw=.05); text(d, (w * .1, h * .215, w * .9, h * .27), sub, "DH", WHITE)
    return weather(im.filter(ImageFilter.GaussianBlur(.5)), age)
bc = Image.new("RGB", (S, S), (90, 88, 84)); em = Image.new("RGB", (S, S)); sm = Image.new("L", (S, S), 60); rects = {}; pal = {}
x = y = row = 0
for key, s in sorted(SIGNS.items(), key=lambda q: (-round(q[1]["h"], 2), q[0])):
    im = draw(s); w, h = im.size
    if x + w + 4 > S: x, y, row = 0, y + row + 4, 0
    assert y + h < S - 80, ("간판 그림이 넘친다", key, y)
    lit = {"blade": .5, "banner": 0, "stand": 0, "parking": .15, "vinyl": .35, "poster": .3, "old": .3}.get(s["st"], .55); bc.paste(im, (x, y)); em.paste(im.point(lambda v: int(v * lit)), (x, y)); sm.paste(110, (x, y, x + w, y + h)); rects[key] = [x, y, w, h, s.get("bg"), s.get("fg")]; row = max(row, h); x += w + 4
print("간판", len(rects), "쓴 높이", y + row)
COL = dict(WHITE=WHITE, IVORY=IVORY, INK=INK, RED=RED, BLUE=BLUE, NAVY=NAVY, GREEN=GREEN, YEL=YEL, ORG=ORG, PINK=PINK, TEAL=TEAL, WINE=WINE, BLK=BLK, BRN=BRN, SKY=SKY, PUR=PUR, STEEL=(128, 132, 134), RUST=(120, 76, 52), KRED=(168, 58, 52), CONE=(214, 74, 34), GBLUE=(120, 156, 172), GREY=(96, 96, 94), LOUV=(196, 196, 186), PINE=(60, 82, 48))
for i, (n, c) in enumerate(COL.items()):  # 색칠 칸. 위 줄은 밤에 빛나고 아래 줄은 빛나지 않는다
    X = i * 40; bc.paste(c, (X, S - 80, X + 40, S)); em.paste(mix((0, 0, 0), c, .75), (X, S - 80, X + 40, S - 40)); pal[n] = X
A = Image.new("RGB", (512, 512), (204, 196, 182)); E = Image.new("RGB", (512, 512)); d, e = ImageDraw.Draw(A), ImageDraw.Draw(E)  # 아파트 앞면 4칸 4층
for f in range(4):
    for b in range(4):
        X, Y = b * 128, f * 128; d.rectangle((X, Y, X + 5, Y + 128), fill=(168, 158, 144)); d.rectangle((X, Y, X + 128, Y + 8), fill=(178, 170, 156)); d.rectangle((X + 14, Y + 26, X + 118, Y + 104), fill=(78, 90, 100)); on = rng.random() < .3
        if on: e.rectangle((X + 14, Y + 26, X + 118, Y + 104), fill=(38, 31, 20))
        d.rectangle((X + 14, Y + 26, X + 50, Y + 104), fill=(166, 160, 148)); d.line((X + 66, Y + 26, X + 66, Y + 104), fill=(222, 220, 212), width=4); d.rectangle((X + 14, Y + 78, X + 118, Y + 82), fill=(222, 220, 212)); d.rectangle((X + 12, Y + 24, X + 120, Y + 106), outline=(222, 220, 212), width=3)
AX = S - 520; assert y + row + 520 < S - 80, y; bc.paste(A, (AX, S - 600)); em.paste(E, (AX, S - 600)); rects["apt"] = [AX, S - 600, 512, 512, None, None]
name = {v: k for k, v in COL.items()}
for r in rects.values(): r[4] = name.get(tuple(r[4])) if r[4] else None; r[5] = name.get(tuple(r[5])) if r[5] else None
json.dump(dict(size=S, rects=rects, pal=pal), open("ArtSource/Blend/Environment/_street_signs.json", "w", encoding="utf-8"))
im = bc.copy(); im.putalpha(sm); im.save(OUT + "T_Env_StreetSign_BC.png"); em.resize((2048, 2048), Image.LANCZOS).save(OUT + "T_Env_StreetSign_E.png")
