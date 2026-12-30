# 화투방의 꽃무늬 쟁반, 양은 주전자, 커피믹스(지어낸 상표 "Maximum") 그림판을 그리는 스크립트
import math, random, json
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
ROOT = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"; F = ROOT + "ArtSource/Fonts/"; JUA = ROOT + "Assets/08. Fonts/BMJUA_ttf.ttf"; R = random.Random(3); rng = np.random.default_rng(3)
N = 2048; A = Image.new("RGB", (N, N), (120, 120, 120))
CELL = {"tray": (0, 0, 1024, 1024), "front": (1024, 0, 480, 600), "side": (1504, 0, 400, 600), "top": (1024, 600, 480, 400), "stick": (0, 1024, 1024, 112), "back": (0, 1136, 1024, 112), "gold": (0, 1280, 1024, 512)}
for i, (k, c) in enumerate({"silver": (196, 198, 200), "brass": (226, 166, 66), "dark": (70, 50, 24), "white": (252, 238, 208), "coffee": (104, 62, 30), "black": (30, 28, 28), "foil": (206, 178, 96)}.items()): CELL[k] = (1100 + i * 80, 1100, 64, 64); A.paste(c, (1100 + i * 80, 1100, 1164 + i * 80, 1164))
def font(p, s): return ImageFont.truetype(p, s)
def mix(a, b, t): return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))
Q = 2  # 두 배로 그려 줄인다
def petal(d, x, y, a, L, w, dark, light, notch=0):  # (x, y)에서 a쪽으로 뻗는 꽃잎. 안쪽은 짙고 끝은 옅은 테가 있다
    def ring(k): return [(x + math.cos(a) * L * k * u - math.sin(a) * w * k * v, y + math.sin(a) * L * k * u + math.cos(a) * w * k * v) for u, v in P]
    P = [(0, .12), (.3, .34), (.62, .5), (.86, .44), (.98, .22), (1 - notch, 0), (.98, -.22), (.86, -.44), (.62, -.5), (.3, -.34), (0, -.12)]
    d.polygon(ring(1), fill=light)
    for k in range(1, 7): d.polygon(ring(.955 - k * .045), fill=mix(light, dark, .45 + k * .09))
    for v in (-.26, -.13, 0, .13, .26): d.line([(x + math.cos(a) * L * .35 - math.sin(a) * w * v * .6, y + math.sin(a) * L * .35 + math.cos(a) * w * v * .6), (x + math.cos(a) * L * .84 - math.sin(a) * w * v, y + math.sin(a) * L * .84 + math.cos(a) * w * v)], fill=mix(light, dark, .3), width=2)
def peony(d, x, y, r, dark, light, core=None):  # 겹꽃. 바깥부터 안으로 겹겹이 얹는다
    for k, (n, s) in enumerate(((9, 1), (8, .8), (7, .6), (6, .42), (5, .26))):
        for i in range(n): a = i * 6.283 / n + k * .5 + R.uniform(-.1, .1); petal(d, x, y, a, r * s * R.uniform(.94, 1.05), r * s * 6.283 / n * .95, mix(dark, (20, 0, 10), .1 * (k % 2)), mix(light, dark, k * .07), .06)
    if core: d.ellipse([x - r * .2, y - r * .2, x + r * .2, y + r * .2], fill=core); [d.ellipse([x + math.cos(i) * r * .13 - r * .04, y + math.sin(i) * r * .13 - r * .04, x + math.cos(i) * r * .13 + r * .04, y + math.sin(i) * r * .13 + r * .04], fill=(255, 226, 110)) for i in range(7)]
def leaf(d, x, y, a, L, w, c=(46, 138, 52)):
    P = [(L * t, w * math.sin(t * math.pi) ** .8 * (1 - .35 * t)) for t in [i / 12 for i in range(13)]]; pt = lambda u, v: (x + math.cos(a) * u - math.sin(a) * v, y + math.sin(a) * u + math.cos(a) * v)
    d.polygon([pt(u, v) for u, v in P] + [pt(u, -v) for u, v in P[::-1]], fill=mix(c, (14, 60, 24), .5)); d.polygon([pt(u * .97 + 2, v * .84) for u, v in P] + [pt(u * .97 + 2, 0) for u, v in P[::-1]], fill=c); d.polygon([pt(u * .97 + 2, -v * .84) for u, v in P] + [pt(u * .97 + 2, 0) for u, v in P[::-1]], fill=mix(c, (190, 226, 90), .3))
    d.line([pt(0, 0), pt(L * .95, 0)], fill=(206, 232, 150), width=3); [d.line([pt(L * t, 0), pt(L * (t + .14), s * w * .62 * math.sin(t * 3.14))], fill=(170, 210, 120), width=2) for t in (.2, .36, .52, .68) for s in (-1, 1)]
def tray():
    n = 1024 * Q; yy, xx = np.mgrid[0:n, 0:n]; r = np.hypot(xx - n / 2, yy - n / 2) / (n / 2); t = np.arctan2(yy - n / 2, xx - n / 2)
    b = 196 + 9 * np.cos(2 * t + .7) + np.interp(r * 700, np.arange(1001), rng.normal(0, 2.2, 1001)); b -= 34 * np.exp(-((r - .80) / .012) ** 2) + 18 * np.exp(-((r - .885) / .012) ** 2); b += 20 * np.exp(-((r - .955) / .02) ** 2)
    im = Image.fromarray(np.clip(np.dstack([b, b + 1, b + 3]), 0, 255).astype(np.uint8)); d = ImageDraw.Draw(im); c = n / 2; X = lambda q: c + q * n / 2
    red, red2, pink, pink2, vio, vio2, org, org2 = (150, 8, 30), (246, 150, 160), (176, 8, 110), (250, 166, 220), (66, 26, 140), (180, 150, 240), (226, 110, 14), (255, 214, 90)
    for x0, y0, x1, y1, x2, y2 in ((-.02, -.05, -.12, -.3, -.24, -.42), (.02, -.05, .12, -.3, .25, -.46), (-.1, 0, -.35, -.05, -.5, -.2), (-.2, .1, -.42, .12, -.52, .05), (.1, 0, .34, -.1, .5, -.05), (.15, -.05, .3, -.3, .5, -.3), (0, .2, .02, .35, .02, .45)): d.line([((1 - u) ** 2 * X(x0) + 2 * u * (1 - u) * X(x1) + u * u * X(x2), (1 - u) ** 2 * X(y0) + 2 * u * (1 - u) * X(y1) + u * u * X(y2)) for u in [i / 16 for i in range(17)]], fill=(38, 112, 44), width=9)
    for x, y, a, L, w in ((-.1, -.14, -2.0, .3, .085), (.02, -.16, -1.6, .34, .09), (.12, -.14, -1.1, .32, .085), (-.24, -.08, -2.7, .3, .08), (-.3, .1, 2.9, .3, .085), (-.24, .22, 2.3, .32, .09), (-.08, .26, 1.9, .34, .085), (.12, .26, 1.1, .34, .085), (.26, .2, .6, .32, .085), (.32, .02, .1, .3, .08), (.26, -.14, -.5, .28, .075), (-.44, -.13, -1.9, .13, .04), (-.5, .03, 2.4, .13, .04), (.16, -.4, -2.6, .16, .045), (.18, -.36, .1, .17, .045), (-.14, -.36, .3, .15, .04), (.08, .42, .2, .2, .05), (-.02, -.4, -1.5, .15, .03), (-.2, .38, 2.0, .2, .035)): leaf(d, X(x), X(y), a, L * n / 2, w * n / 2, (46, 138 + R.randint(-14, 14), 52))
    k = n / 2; peony(d, X(-.2), X(.08), .23 * k, red, red2); peony(d, X(.22), X(-.03), .23 * k, pink, pink2); peony(d, X(.08), X(.18), .145 * k, vio, vio2); peony(d, X(-.25), X(-.44), .16 * k, red, red2); peony(d, X(.27), X(-.48), .115 * k, vio, vio2, (190, 40, 60)); peony(d, X(.03), X(.5), .115 * k, pink, pink2); peony(d, X(.52), X(-.03), .06 * k, pink, pink2); peony(d, X(-.5), X(-.24), .08 * k, red, red2); peony(d, X(-.54), X(.02), .045 * k, red, red2); peony(d, X(-.04), X(-.1), .065 * k, vio, vio2)
    for x, y in ((.04, -.12), (.05, -.03), (.0, .02)): peony(d, X(x), X(y), .055 * k, org, org2)
    for i in range(7): x, y = .36 + i * .035, -.36 + (i * .035) ** 2 * 3.2 + (i % 2) * .05; d.ellipse([X(x) - 13, X(y) - 18, X(x) + 13, X(y) + 18], fill=(206, 24, 30)); d.ellipse([X(x) - 7, X(y) - 11, X(x) + 1, X(y) - 2], fill=(255, 170, 160))
    return im.resize((1024, 1024), Image.LANCZOS)
def text(d, xy, s, f, c, a="mm", **k): d.text(xy, s, font=f, fill=c, anchor=a, **k)
def cup(d, x, y, r):  # 받침 있는 노란 커피잔
    d.ellipse([x - r * 1.75, y + r * .75, x + r * 1.75, y + r * 1.4], fill=(150, 92, 10)); d.ellipse([x - r * 1.7, y + r * .68, x + r * 1.7, y + r * 1.28], fill=(255, 214, 70)); d.ellipse([x + r * .7, y - r * .3, x + r * 1.5, y + r * .5], outline=(250, 190, 30), width=max(3, int(r * .16))); d.pieslice([x - r, y - r * 1.2, x + r, y + r * 1.1], 0, 180, fill=(255, 200, 40)); d.ellipse([x - r, y - r * .36, x + r, y + r * .24], fill=(255, 236, 170)); d.ellipse([x - r * .88, y - r * .27, x + r * .88, y + r * .17], fill=(120, 68, 28)); d.ellipse([x - r * .6, y - r * .18, x + r * .3, y + r * .02], fill=(176, 112, 56))
def yellow(w, h):
    y, x = np.mgrid[0:h, 0:w]; t = (x / w * .5 + y / h * .6)[..., None]; im = Image.fromarray(np.clip(np.array([255, 205, 26]) * (1 - t) + np.array([240, 150, 16]) * t, 0, 255).astype(np.uint8)); d = ImageDraw.Draw(im, "RGBA"); d.ellipse([-w * .5, h * .5, w * .9, h * 1.5], fill=(255, 226, 90, 110)); d.ellipse([w * .4, h * .62, w * 1.6, h * 1.7], fill=(222, 116, 8, 90)); return im
def panel(w, h, kind):
    im = yellow(w * Q, h * Q); d = ImageDraw.Draw(im); W, H = w * Q, h * Q; f = lambda p, s: font(p, int(s * Q)); br, wh = (92, 40, 10), (255, 252, 240)
    if kind == "front": text(d, (W / 2, H * .15), "Maximum", f(F + "DoHyeon-Regular.ttf", 98), wh, stroke_width=7, stroke_fill=(158, 30, 20)); text(d, (W / 2, H * .285), "모카골드 순한맛", f(JUA, 48), br); text(d, (W / 2, H * .355), "커피믹스", f(JUA, 28), br); cup(d, W * .5, H * .6, 98 * Q); d.rounded_rectangle([W * .06, H * .885, W * .32, H * .955], 14, fill=(44, 122, 54)); text(d, (W * .19, H * .92), "간편 컷", f(JUA, 24), wh); text(d, (W * .94, H * .92), "230개입", f(JUA, 42), br, "rm")
    elif kind == "side": text(d, (W / 2, H * .13), "Maximum", f(F + "DoHyeon-Regular.ttf", 80), wh, stroke_width=6, stroke_fill=(158, 30, 20)); text(d, (W / 2, H * .25), "이렇게 드십시오", f(JUA, 34), br); [text(d, (W * .1, H * (.36 + i * .085)), s, f(JUA, 25), br, "lm") for i, s in enumerate(("1. 봉지를 뜯어 컵에 붓습니다.", "2. 뜨거운 물 100ml를 붓습니다.", "3. 잘 저어서 마십니다."))]; d.rounded_rectangle([W * .08, H * .64, W * .92, H * .94], 18, fill=(255, 244, 200)); [text(d, (W * .13, H * (.69 + i * .067)), s, f(JUA, 21), br, "lm") for i, s in enumerate(("식품유형  커피믹스", "내용량  12g x 230개", "보관  서늘하고 건조한 곳", "별마루식품"))]
    else: text(d, (W / 2, H * .5), "Maximum", f(F + "DoHyeon-Regular.ttf", 96), wh, stroke_width=7, stroke_fill=(158, 30, 20)); d.line([(0, H * .5 - 90 * Q), (W, H * .5 - 90 * Q)], fill=(214, 140, 10), width=3)
    return im.resize((w, h), Image.LANCZOS)
def stick(back):
    w, h = 1024, 112; im = yellow(w * Q, h * Q); d = ImageDraw.Draw(im); W, H = w * Q, h * Q; f = lambda p, s: font(p, int(s * Q)); br, wh = (92, 40, 10), (255, 252, 240)
    d.polygon([(0, 0), (W * .15, 0), (W * .115, H), (0, H)], fill=(38, 120, 52)); text(d, (W * .078, H * .5), "간편 컷", f(JUA, 32), wh)
    if back: text(d, (W * .52, H * .32), "뜨거운 물 100ml에 잘 저어 드십시오.", f(JUA, 30), br); text(d, (W * .52, H * .7), "커피믹스 12g  별마루식품", f(JUA, 26), br)
    else: text(d, (W * .31, H * .5), "Maximum", f(F + "DoHyeon-Regular.ttf", 84), wh, stroke_width=6, stroke_fill=(158, 30, 20)); text(d, (W * .6, H * .34), "모카골드 순한맛", f(JUA, 38), br); text(d, (W * .6, H * .73), "커피믹스", f(JUA, 26), br); cup(d, W * .83, H * .46, 30 * Q)
    for x0, x1 in ((0, .03), (.97, 1)): [d.line([(W * (x0 + (x1 - x0) * i / 7), 0), (W * (x0 + (x1 - x0) * i / 7), H)], fill=(190, 150, 60), width=4) for i in range(8)]  # 눌러 붙인 끝
    return im.resize((w, h), Image.LANCZOS)
def gold():  # 가로는 한 바퀴, 세로는 밑에서 뚜껑까지. 돌려 깎은 결과 긁힌 자국이 있다
    w, h = 1024, 512; row = np.repeat(rng.normal(0, 1, (h, 1)), w, 1) * 5; im = np.ones((h, w, 3)) * (232, 172, 68) + row[..., None]; q = rng.random((5, 9)); q[:, -2:] = q[:, :2]; g = np.asarray(Image.fromarray((q * 255).astype(np.uint8)).resize((w, h), Image.BICUBIC), float)[..., None] / 255; im = im * (.9 + .16 * g); im[-70:] = im[-70:] * (1 - .35 * np.linspace(0, 1, 70)[:, None, None]) + np.array([80, 62, 40]) * .35 * np.linspace(0, 1, 70)[:, None, None]; o = Image.fromarray(np.clip(im, 0, 255).astype(np.uint8)); d = ImageDraw.Draw(o, "RGBA")
    for _ in range(70): x, y, L = R.randrange(w), R.randrange(h), R.uniform(8, 44); a = R.uniform(-.7, .7); d.line([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L)], (R.choice(((250, 226, 150, 90), (140, 100, 40, 90)))), 1)
    return o
for k, im in (("tray", tray()), ("front", panel(480, 600, "front")), ("side", panel(400, 600, "side")), ("top", panel(480, 400, "top")), ("stick", stick(0)), ("back", stick(1)), ("gold", gold())): A.paste(im, CELL[k][:2])
A.save(ROOT + "Assets/05. Art/Models/Environment/T_Den_Tea_BC.png"); json.dump(CELL, open(ROOT + "ArtSource/Blend/Environment/_den_tea_atlas.json", "w"))
