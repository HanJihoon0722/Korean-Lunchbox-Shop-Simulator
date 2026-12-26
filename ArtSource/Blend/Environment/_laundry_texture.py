# 빨래의 천 무늬를 그리는 스크립트. 4 x 4칸이고 칸마다 옷본 하나가 꽉 차게 들어간다. 옷본 치수는 build_laundry.py와 같다
import random, os
from PIL import Image, ImageChops, ImageDraw, ImageFilter
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, "../../../Assets/05. Art/Models/Environment/T_Env_Laundry_BC.png"); N, S = 512, 2; random.seed(4)
# 옷본의 가로와 세로 범위(m). build_laundry.py의 BOX와 같아야 한다
BOX = dict(tee=(-.42, .42, -.7, .02), long=(-.62, .62, -.72, .02), pants=(-.26, .26, -1.0, .02), towel=(-.2, .2, -.42, .36), sheet=(-.5, .5, -.75, .62), sock=(-.14, .14, -.27, .02))

def cloth(c, grain=5, fade=5):
    """잔올과 물 빠진 얼룩이 있는 천"""
    im = Image.new("RGB", (N * S, N * S), c); a = Image.effect_noise((N * S, N * S), grain * 2); b = Image.effect_noise((7, 7), fade).resize((N * S, N * S), Image.BICUBIC)
    for m in (a, b): im = ImageChops.add(im, Image.merge("RGB", [m] * 3), 1, -128)
    return im
def at(kind):
    x0, x1, y0, y1 = BOX[kind]; k = N * S; return lambda x, y: ((x - x0) / (x1 - x0) * k, (y1 - y) / (y1 - y0) * k)
def shade(c, f): return tuple(max(0, min(255, round(v * f))) for v in c)
def line(d, p, pts, c, w): d.line([p(*q) for q in pts], fill=c, width=w * S, joint="curve")

def tee(c, stripe=None, pic=None, rib=None, kind="tee"):
    im = cloth(c); d = ImageDraw.Draw(im); p = at(kind); rib = rib or shade(c, .88); seam = shade(c, .74)
    if stripe:
        y = -.12
        while y > -.66: d.rectangle((*p(-.7, y), *p(.7, y - .022)), fill=stripe); y -= .055
    line(d, p, [(.09 * __import__("math").cos(a / 20 * 3.1416), -.004 - .098 * __import__("math").sin(a / 20 * 3.1416)) for a in range(21)], rib, 13); line(d, p, [(-.3, -.668), (.3, -.668)], seam, 1); line(d, p, [(-.3, -.674), (.3, -.674)], seam, 1)
    for s in (-1, 1): line(d, p, [(s * .225, -.05), (s * .222, -.15), (s * .238, -.24)], seam, 2)
    if pic == "bear":  # 곰 얼굴
        q = lambda x, y, r, f: d.ellipse((*p(x - r, y + r), *p(x + r, y - r)), fill=f); b = (150, 98, 62); [q(s * .05, -.2, .025, b) for s in (-1, 1)]; q(0, -.25, .07, b); q(0, -.272, .032, (226, 196, 160)); [q(s * .026, -.238, .008, (40, 30, 26)) for s in (-1, 1)]; q(0, -.262, .01, (40, 30, 26))
    if pic == "band": d.rectangle((*p(-.7, -.2), *p(.7, -.32)), fill=shade(c, .62)); d.rectangle((*p(-.7, -.22), *p(.7, -.23)), fill=(236, 230, 214)); d.rectangle((*p(-.7, -.29), *p(.7, -.3)), fill=(236, 230, 214))
    return im
def pants(c, denim=False):
    im = cloth(c, 12 if denim else 6); d = ImageDraw.Draw(im); p = at("pants"); s = (196, 150, 84) if denim else shade(c, .72)
    if denim:
        f = Image.new("L", im.size, 0); g = ImageDraw.Draw(f); [g.ellipse((*p(q * .11 - .05, -.2), *p(q * .11 + .05, -.72)), fill=70) for q in (-1, 1)]; im = Image.composite(Image.new("RGB", im.size, shade(c, 1.45)), im, f.filter(ImageFilter.GaussianBlur(40))); d = ImageDraw.Draw(im)
    d.rectangle((*p(-.3, .02), *p(.3, -.04)), fill=shade(c, .9)); line(d, p, [(-.3, -.04), (.3, -.04)], s, 2); line(d, p, [(0, -.04), (0, -.3)], s, 2); line(d, p, [(-.3, -.945), (.3, -.945)], s, 1)
    for q in (-1, 1): line(d, p, [(q * .1, -.04), (q * .12, -.09), (q * .21, -.12)], s, 2); line(d, p, [(q * .188, -.06), (q * .193, -.93)], shade(c, .8), 1)
    d.ellipse((*p(-.009, -.004), *p(.009, -.022)), fill=(176, 160, 130)); return im
def towel(c, band, n=3, kind="towel"):
    im = cloth(c, 13, 4); d = ImageDraw.Draw(im); p = at(kind); x0, x1, y0, y1 = BOX[kind]
    for s in (0, 1):
        e = lambda q: y0 + q if s == 0 else y1 - q
        for i in range(n): a, b = sorted((e(.05 + i * .022), e(.062 + i * .022))); d.rectangle((*p(x0, b), *p(x1, a)), fill=band)
        a, b = sorted((e(0), e(.012))); d.rectangle((*p(x0, b), *p(x1, a)), fill=shade(c, .86))
    return im
def sheet(c, kind):
    im = cloth(c, 6); d = ImageDraw.Draw(im); p = at("sheet")
    if kind == "check":
        for i in range(-6, 7):
            for col, w, o in (((92, 128, 168), .022, 0), ((196, 112, 104), .007, .035)): q = Image.new("L", im.size, 0); g = ImageDraw.Draw(q); g.rectangle((*p(i * .085 + o, .7), *p(i * .085 + o + w, -.8)), fill=120); g.rectangle((*p(-.6, i * .11 + o + w), *p(.6, i * .11 + o)), fill=120); im.paste(col, (0, 0), q)
    else:
        for i in range(70):
            x, y, r = random.uniform(-.5, .5), random.uniform(-.75, .62), random.uniform(.016, .026); f = random.choice(((206, 118, 128), (226, 168, 96), (128, 146, 190)))
            for a in range(5): u, v = x + r * __import__("math").cos(a * 1.257 + i), y + r * __import__("math").sin(a * 1.257 + i); d.ellipse((*p(u - r * .62, v + r * .62), *p(u + r * .62, v - r * .62)), fill=f)
            d.ellipse((*p(x - r * .45, y + r * .45), *p(x + r * .45, y - r * .45)), fill=(246, 222, 130))
            line(d, p, [(x + r * 1.3, y - r), (x + r * 2.2, y - r * 1.8)], (122, 150, 106), 5)
    return im
def small():
    """양말 한 짝(왼쪽 아래 넓은 칸)과 빨래집게, 철사 색"""
    im = cloth((232, 228, 218)); d = ImageDraw.Draw(im); p = at("sock"); [d.rectangle((*p(-.14, y), *p(.14, y - .012)), fill=c) for y, c in ((-.012, (62, 88, 138)), (-.036, (176, 64, 60)))]
    for i, c in enumerate(((206, 74, 66), (72, 132, 190), (236, 190, 70), (110, 164, 104), (150, 152, 154))): d.rectangle((i * N * S / 8, N * S * .94, (i + 1) * N * S / 8, N * S), fill=c)
    return im

CELLS = [tee((226, 222, 210), pic="bear"), tee((214, 214, 206), stripe=(52, 70, 104)), tee((122, 152, 172)), tee((176, 104, 112)), tee((92, 94, 98), pic="band"), tee((196, 162, 84)),
         tee((62, 78, 104), kind="long"), tee((206, 200, 186), stripe=(150, 74, 66), kind="long"), pants((66, 88, 122), True), pants((156, 138, 106)), towel((214, 180, 96), (244, 236, 214)), towel((108, 150, 148), (232, 230, 216)), towel((228, 224, 214), (88, 122, 164), 5),
         sheet((222, 218, 206), "check"), sheet((232, 224, 208), "flower"), small()]
im = Image.new("RGB", (N * 4, N * 4)); [im.paste(c.resize((N, N), Image.LANCZOS), (i % 4 * N, i // 4 * N)) for i, c in enumerate(CELLS)]; im.save(OUT)
