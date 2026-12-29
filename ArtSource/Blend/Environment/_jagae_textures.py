# 화투방 자개장의 산수화 문판, 테두리, 서랍 띠를 자개 조각으로 그리는 스크립트. 알파는 조각마다 다른 값(옻칠은 0)이고 셰이더가 빛깔을 바꾸는 데 쓴다
import json, math, random, sys
from multiprocessing import Pool
import numpy as np
from PIL import Image, ImageDraw
R0 = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"; W, H, S = 4096, 2048, 2
LACQ, WOOD = (13, 10, 12), (58, 19, 20)
PAL = [(214, 226, 220), (170, 214, 200), (150, 200, 206), (226, 206, 214), (198, 190, 222), (232, 230, 214), (166, 210, 172), (206, 218, 230), (120, 178, 170), (218, 188, 196)]
GOLD = [(232, 206, 150), (238, 220, 178), (224, 190, 128)]

class Inlay:  # 자개 조각을 붙이는 판
    def __init__(s, w, h, seed, bg=LACQ):
        s.w, s.h, s.r = w, h, random.Random(seed); s.im = Image.new("RGB", (w * S, h * S), bg); s.a = Image.new("L", (w * S, h * S), 0); s.d, s.e = ImageDraw.Draw(s.im), ImageDraw.Draw(s.a); s.ph = [s.r.uniform(0, 6.28) for _ in range(4)]
    def tone(s, x, y, k=1.0, pal=None):  # 가까운 조각끼리 빛깔이 이어지게 고른다
        pal = pal or PAL; q = (math.sin(x * .011 + s.ph[0]) + math.sin(y * .008 + s.ph[1]) + 2) / 4 * len(pal) + s.r.uniform(-1.6, 1.6); c = pal[int(q) % len(pal)]; k *= s.r.uniform(.72, 1.08); return tuple(min(255, int(v * k)) for v in c)
    def poly(s, p, k=1.0, pal=None):
        x, y = p[0]; q = [(a * S, b * S) for a, b in p]; s.d.polygon(q, fill=s.tone(x, y, k, pal)); s.e.polygon(q, fill=s.r.randint(96, 255))
    def cut(s, p, k=None):  # 뒤 그림을 옻칠로 덮어 앞뒤를 가른다
        q = [(a * S, b * S) for a, b in p]; s.d.polygon(q, fill=LACQ); s.e.polygon(q, fill=0)
    def line(s, p, w, k=1.0, step=13, pal=None):  # 가는 자개 줄을 짧게 끊어 붙인다(끊음질)
        w *= 1.8; k = min(1.15, k * 1.2)
        for (x0, y0), (x1, y1) in zip(p, p[1:]):
            L = math.hypot(x1 - x0, y1 - y0); n = max(1, round(L / (step * s.r.uniform(.7, 1.3))))
            for i in range(n):
                a, b = i / n, (i + .9) / n; q = [((x0 + (x1 - x0) * t) * S, (y0 + (y1 - y0) * t) * S) for t in (a, b)]; s.d.line(q, fill=s.tone(x0, y0, k, pal), width=max(1, round(w * S))); s.e.line(q, fill=s.r.randint(96, 255), width=max(1, round(w * S)))
    def dot(s, x, y, r, k=1.0, pal=None): n = 24 if r > 15 else 7; s.poly([(x + r * math.cos(i * 6.283 / n), y + r * math.sin(i * 6.283 / n)) for i in range(n)], k, pal)
    def out(s): return s.im.resize((s.w, s.h), Image.LANCZOS), s.a.resize((s.w, s.h), Image.BOX)

def ridge(s, y0, amp, n, seed):  # 봉우리가 이어진 능선
    r = random.Random(seed); pk = [(r.uniform(-.1, 1.1) * s.w, r.uniform(.45, 1) * amp, r.uniform(.08, .2) * s.w) for _ in range(n)]; f = []
    for i in range(61): x = s.w * i / 60; f.append((x, y0 - max(h * math.exp(-abs(x - c) / w * .9) for c, h, w in pk) - r.uniform(0, amp * .035)))
    return f, pk
def mountain(s, y0, amp, n, seed, base):
    f, pk = ridge(s, y0, amp, n, seed); s.cut(f + [(s.w, base), (0, base)]); s.line(f, 2.4, 1.08, 9)
    top = lambda x: f[max(0, min(60, int(x / s.w * 60)))][1]
    for c, h, w in pk:  # 봉우리에서 갈라져 내려오는 주름
        for q in range(34):
            sg = -1 if q % 2 else 1; x = c + sg * w * (q / 34) * 2.1; y = top(x) + 4; p = [(x, y)]
            for _ in range(s.r.randint(3, 7)): x += sg * s.r.uniform(2, 9); y += s.r.uniform(12, 26); p.append((x, y))
            if y < base: s.line(p, s.r.uniform(1, 2), s.r.uniform(.55, .95), 10)
    for _ in range(int(s.w * amp / 48)):
        x = s.r.uniform(0, s.w); y = s.r.uniform(top(x) + 6, base); L = s.r.uniform(5, 16); s.line([(x, y), (x + L * s.r.choice((-1, 1)), y + L * .55)], 1.1, .62, 12)
def water(s, y0, y1, dens=1.0):
    y = y0
    while y < y1:
        x = s.r.uniform(-20, 0)
        while x < s.w:
            L = s.r.uniform(12, 58); (s.r.random() < .8 * dens) and s.line([(x, y), (x + L * .5, y - 1.4), (x + L, y)], 1.3, s.r.uniform(.45, .85), 14); x += L + s.r.uniform(3, 14)
        y += s.r.uniform(4.6, 6.4)
def pine(s, x, y, h, lean=0, k=1.0):  # 층층이 솔잎을 펼친 소나무
    r = s.r; T = [(x, y)]; 
    for i in range(1, 9): T.append((x + lean * h * (i / 8) ** 1.4 + math.sin(i * 1.3 + x) * h * .035, y - h * i / 8))
    for o in (-1.6, 0, 1.6): s.line([(a + o * (1 - i / 9) * h / 130, b) for i, (a, b) in enumerate(T)], 2.0, .85 * k, 8, GOLD if r.random() < .4 else None)
    for i in range(3, 9):
        a, b = T[i]; w = h * (.36 - .033 * i) * r.uniform(.85, 1.15)
        for sg in (-1, 1):
            e = (a + sg * w, b + h * .035 * r.uniform(-.2, 1.2)); s.line([(a, b), ((a + e[0]) / 2, b - h * .025), e], 1.5, .8 * k, 8)
            for t in (.4, .7, 1.0):
                cx, cy = a + (e[0] - a) * t, b + (e[1] - b) * t - h * .012; q = h * .075 * r.uniform(.8, 1.2); s.cut([(cx - q, cy + 2), (cx - q * .7, cy - q * .7), (cx + q * .7, cy - q * .7), (cx + q, cy + 2)])
                for g in range(11): an = math.pi * (1.02 + .96 * g / 10); s.line([(cx, cy + 1), (cx + q * math.cos(an), cy + q * .75 * math.sin(an))], 1.25, r.uniform(.75, 1.1) * k, 40)
def fir(s, x, y, h, k=.9):  # 멀리 있는 뾰족한 나무
    s.line([(x, y), (x, y - h)], 1.3, k)
    for i in range(int(h / 5)): b = y - h * .12 - i * 5; w = (1 - i * 5 / h) * h * .2; [s.line([(x, b), (x + g * w, b + w * .55)], 1.2, s.r.uniform(.6, 1) * k, 30) for g in (-1, 1)]
def rock(s, x, y, w, h):
    n = 9; P = [(x + w * (i / (n - 1) - .5), y - h * math.sin(math.pi * i / (n - 1)) ** .6 * s.r.uniform(.72, 1.06)) for i in range(n)]; s.cut(P + [(x + w / 2, y), (x - w / 2, y)]); s.line(P, 2.2, 1.05, 8)
    for _ in range(int(w * h / 42)):  # 깨진 조각을 메운다(타찰)
        a = s.r.uniform(-.42, .42); b = s.r.uniform(.06, .86) * math.sin(math.pi * (a + .5)) ** .6; q = s.r.uniform(3.2, 6.8); cx, cy = x + a * w, y - b * h; s.poly([(cx + q * s.r.uniform(.5, 1) * math.cos(g * 1.257 + a), cy + q * s.r.uniform(.4, .9) * math.sin(g * 1.257 + a)) for g in range(5)], s.r.uniform(.6, 1))
def house(s, x, y, w):  # 정자
    h = w * .5; s.cut([(x - w * .75, y - h * .9), (x, y - h * 1.75), (x + w * .75, y - h * .9), (x + w * .5, y), (x - w * .5, y)])
    for i in range(9): t = i / 8; s.line([(x + (t - .5) * w * .3, y - h * 1.5), (x + (t - .5) * w * 1.4, y - h * .92 - abs(t - .5) * h * .3)], 1.7, .95, 30)
    s.line([(x - w * .2, y - h * 1.55), (x + w * .2, y - h * 1.55)], 2.6, 1.1); s.line([(x - w * .76, y - h * 1.04), (x - w * .4, y - h * .88), (x + w * .4, y - h * .88), (x + w * .76, y - h * 1.04)], 2.4, 1.1)
    for q in (-.44, -.15, .15, .44): s.line([(x + q * w, y - h * .86), (x + q * w, y)], 2, .95, 20)
    for q in (0, .22): s.line([(x - w * .5, y - h * q), (x + w * .5, y - h * q)], 1.6, .85)
def crane(s, x, y, q, f=1, pal=None):  # 날아가는 학
    s.poly([(x - f * q, y), (x, y - q * .16), (x + f * q * .7, y - q * .05), (x, y + q * .17)], 1.15, pal); s.poly([(x - f * q * .2, y - q * .05), (x - f * q * .55, y - q * .85), (x + f * q * .3, y - q * .08)], 1.1, pal); s.poly([(x, y), (x + f * q * .35, y - q * .75), (x + f * q * .42, y)], .95, pal); s.line([(x + f * q * .6, y - q * .04), (x + f * q * 1.1, y - q * .22), (x + f * q * 1.45, y - q * .16)], 1.6, 1.1, 30, pal); s.line([(x - f * q * .9, y), (x - f * q * 1.5, y + q * .08)], 1.2, .9, 30)
def deer(s, x, y, q, f=1):
    G = GOLD; s.poly([(x + q * .66 * math.cos(i * .524), y - q * .78 + q * (.27 if i > 6 else .24) * math.sin(i * .524)) for i in range(12)], 1.05, G); s.poly([(x - f * q * .6, y - q * .92), (x - f * q * .8, y - q * .98), (x - f * q * .64, y - q * .7)], 1.1, G); s.poly([(x + f * q * .4, y - q * .95), (x + f * q * .75, y - q * 1.5), (x + f * q * .92, y - q * 1.42), (x + f * q * .62, y - q * .7)], 1.05, G); s.poly([(x + f * q * .7, y - q * 1.55), (x + f * q * 1.12, y - q * 1.4), (x + f * q * .78, y - q * 1.3)], 1.1, G)
    for g in (-.52, -.36, .36, .54): s.line([(x + f * q * g, y - q * .6), (x + f * q * (g + .04), y)], 1.8, .95, 30, G)
    for g in (0, .16): s.line([(x + f * q * (.78 + g), y - q * 1.5), (x + f * q * (.72 + g), y - q * 1.95), (x + f * q * (.9 + g), y - q * 2.1)], 1.3, 1, 30)
def flower(s, x, y, q):
    for ring, n, k in ((1, 8, .9), (.6, 6, 1.1)):
        for i in range(n): a = i * 6.283 / n + ring; s.poly([(x, y), (x + q * ring * math.cos(a - .34), y + q * ring * math.sin(a - .34)), (x + q * 1.15 * ring * math.cos(a), y + q * 1.15 * ring * math.sin(a)), (x + q * ring * math.cos(a + .34), y + q * ring * math.sin(a + .34))], k, PAL[3:5] + PAL[9:] if ring == 1 else None)
    s.dot(x, y, q * .24, 1.1, GOLD)
def bush(s, x, y, q, n=3):
    for _ in range(n * 7): a = s.r.uniform(3.3, 6.1); L = q * s.r.uniform(1, 2.2); e = (x + L * math.cos(a), y + L * .8 * math.sin(a)); s.line([(x, y), e], 1.1, .7, 12); [s.poly([e, (e[0] + 5 * math.cos(b), e[1] + 5 * math.sin(b)), (e[0] + 9 * math.cos(b + .3), e[1] + 9 * math.sin(b + .3)), (e[0] + 5 * math.cos(b + .7), e[1] + 5 * math.sin(b + .7))], .85) for b in (a - .8, a + .4)]
    for i in range(n): flower(s, x + s.r.uniform(-1.3, 1.3) * q, y - q * s.r.uniform(.5, 1.6), q * s.r.uniform(.38, .55))
def boat(s, x, y, q): s.poly([(x - q, y - q * .22), (x + q, y - q * .22), (x + q * .65, y + q * .1), (x - q * .65, y + q * .1)], 1.05); s.line([(x, y - q * .2), (x, y - q * 1.3)], 1.4, 1); s.poly([(x + 2, y - q * 1.25), (x + q * .7, y - q * .8), (x + 2, y - q * .4)], .95)

def tall(seed):  # 큰 문판. 위는 하늘과 학, 가운데는 산과 물, 아래는 바위와 꽃, 사슴
    s = Inlay(400, 1300, seed); r = s.r; w = s.w; f = 1 if seed % 2 else -1; v = seed % 3; o = r.uniform(-30, 30)
    for _ in range(r.randint(6, 9)): crane(s, r.uniform(40, 360), r.uniform(40, 165), r.uniform(8, 13), r.choice((-1, 1)))
    if seed % 3 == 0: s.dot(300 if f > 0 else 100, 78, 24, 1.15, GOLD)
    for _ in range(3):  # 구름
        x, y = r.uniform(20, 330), r.uniform(120, 200); [s.line([(x + i * 4, y + i * 6), (x + 60 - i * 3, y + i * 6 - 3)], 1.6, .7) for i in range(3)]
    mountain(s, 360, 215, 4, seed * 7, 470); [fir(s, r.uniform(0, w), r.uniform(395, 470), r.uniform(26, 46), .8) for _ in range(46)]; water(s, 452, 520, .8); mountain(s, 560, 120, 3, seed * 7 + 1, 640); [fir(s, r.uniform(0, w), r.uniform(560, 640), r.uniform(34, 62)) for _ in range(36)]
    s.cut([(0, 632), (w, 632), (w, 780), (0, 780)]); water(s, 640, 778); boat(s, 200 - f * 110, 700, 22); boat(s, 200 + f * 20, 742, 15); pine(s, 200 + f * 120, 800, (330, 260, 380)[v], -f * (.12, .22, .05)[v]); (house(s, 200 - f * 78, 800 + o * .4, (92, 116, 78)[v]) if v != 1 else pine(s, 200 - f * 120, 806, 210, f * .2))
    rock(s, 200 + f * 110, 838, 210, 78); rock(s, 200 - f * 130, 850, 170, 60); s.cut([(0, 846), (w, 846), (w, 1010), (0, 1010)]); water(s, 852, 1000, .9)
    for _ in range(3): crane(s, r.uniform(60, 340), r.uniform(870, 940), r.uniform(20, 27), -f, GOLD if r.random() < .6 else None)
    rock(s, 200 - f * 100, 1040, 240, 120); pine(s, 200 - f * 140, 950, (230, 190, 260)[v], f * .22, 1.05); rock(s, 200 - f * 130, 1052, 200, 100); rock(s, 200 + f * 120, 1080, 200 + o, 80); bush(s, 200 + f * 130 + o, 1090, 34, 4); (house(s, 200 + f * 40, 1070, 120) if v == 1 else None)
    s.cut([(0, 1086), (w, 1080), (w, 1300), (0, 1300)]); [s.line([(r.uniform(0, w), y), (r.uniform(0, w), y + 3)], 1.2, .55) for y in range(1092, 1296, 5)]; (water(s, 1110, 1230, .9), boat(s, 200 + o, 1170, 34), [crane(s, 200 + f * q, y, 26, -f, GOLD) for q, y in ((-120, 1130), (110, 1150), (60, 1215))]) if v == 1 else (deer(s, 200 + f * 10 + o, 1190, 42, f), deer(s, 200 + f * 105 + o, 1212, 32, -f), v == 2 and deer(s, 200 - f * 80 + o, 1218, 30, f)); [rock(s, r.uniform(0, w), 1262 + r.uniform(0, 20), 90, 34) for _ in range(5)]; rock(s, 200 - f * 150, 1290, 180, 110); bush(s, 200 - f * 90, 1285, 36, 4); bush(s, 200 + f * 150, 1290, 32, 3); bush(s, 200 + f * 40, 1296, 26, 2)
    return s.out()
def small(seed, w=400, h=240):  # 위아래 작은 판과 서랍 띠
    s = Inlay(w, h, seed); r = s.r; n = max(1, round(w / 400)); mountain(s, h * .62, h * .46, 3 * n, seed * 5, h * .72); [fir(s, r.uniform(0, w), r.uniform(h * .55, h * .74), r.uniform(18, 34)) for _ in range(24 * n)]; s.cut([(0, h * .72), (w, h * .72), (w, h), (0, h)]); water(s, h * .73, h - 4, .85)
    for i in range(n):
        x = (i + .5) * w / n; f = r.choice((-1, 1)); k = (seed + i) % 4; pine(s, x + f * w / n * .3, h * .93, h * .72, -f * .1); rock(s, x + f * w / n * .3, h * .97, 110, h * .2)
        if k == 0: house(s, x - f * 40, h * .86, 74)
        elif k == 1: deer(s, x - f * 30, h * .9, 28, f); deer(s, x - f * 95, h * .93, 22, f)
        elif k == 2: boat(s, x - f * 30, h * .85, 24); crane(s, x - f * 60, h * .35, 20, f, GOLD)
        else: [crane(s, x - f * q, h * e, 22, f, GOLD if q > 60 else None) for q, e in ((10, .6), (80, .42), (110, .75))]
        bush(s, x - f * w / n * .4, h * .98, 20, 2)
    for _ in range(3 * n): crane(s, r.uniform(20, w - 20), r.uniform(h * .08, h * .2), 8, r.choice((-1, 1)))
    return s.out()
def mosaic(seed, w, h, gap=.86):  # 테두리에 깔린 깨진 자개
    s = Inlay(w, h, seed); r = s.r; c = 9.0; nx, ny = round(w / c), max(1, round(h / c)); J = {(i, j): (i * w / nx + (r.uniform(-3, 3) if 0 < i < nx else 0), j * h / ny + (r.uniform(-3, 3) if 0 < j < ny else 0)) for i in range(nx + 1) for j in range(ny + 1)}
    for i in range(nx):
        for j in range(ny): p = [J[i, j], J[i + 1, j], J[i + 1, j + 1], J[i, j + 1]]; cx, cy = sum(a for a, _ in p) / 4, sum(b for _, b in p) / 4; p = [(cx + (a - cx) * gap, cy + (b - cy) * gap) for a, b in p]; (s.poly(p[:3], r.uniform(.7, 1.1)), s.poly([p[0], p[2], p[3]], r.uniform(.7, 1.1))) if r.random() < .5 else s.poly(p, r.uniform(.7, 1.1))
    return s.out()
def frieze(seed, w=1360, h=84):  # 머리판의 꽃과 덩굴
    s = Inlay(w, h, seed, WOOD); [s.line([(0, y), (w, y)], 3, .95, 16) for y in (6, h - 6)]; n = round(w / 68)
    s.line([(x, h / 2 + 16 * math.sin(x / (w / n) * math.pi)) for x in range(0, w + 1, 6)], 1.8, .85, 9)
    for i in range(n): x = (i + .5) * w / n; flower(s, x, h / 2, 19); [s.poly([(x + g * 34, h / 2), (x + g * 24, h / 2 - 9 * e), (x + g * 38, h / 2 - 20 * e), (x + g * 42, h / 2 - 8 * e)], .95) for g in (-1, 1) for e in (-1, 1)]
    return s.out()
def job(a): return a[0], globals()[a[1]](*a[2])
if __name__ == "__main__":
    J = [("tall%d" % i, "tall", (i + 1,)) for i in range(6)] + [("top%d" % i, "small", (i + 11,)) for i in range(6)] + [("bot%d" % i, "small", (i + 31,)) for i in range(6)] + [("low%d" % i, "small", (i + 51, 1300, 190)) for i in range(3)] + [("frieze", "frieze", (4,)), ("mosV", "mosaic", (5, 40, 1300)), ("mosH", "mosaic", (6, 420, 40))]
    with Pool(6) as p: out = p.map(job, J, 1)
    im = Image.new("RGB", (W, H), WOOD); al = Image.new("L", (W, H), 0); rc = {}; x = y = row = 0
    pos = {**{"tall%d" % i: (8 + i * 416, 8) for i in range(6)}, **{"top%d" % i: (8 + i * 416, 1324) for i in range(6)}, **{"bot%d" % i: (8 + i * 416, 1580) for i in range(6)}, **{"low%d" % i: (2520, 8 + i * 206) for i in range(3)}, "frieze": (2520, 640), "mosH": (2520, 740), "mosV": (4040, 8)}
    for k, (a, m) in out: w, h = a.size; x, y = pos[k]; im.paste(a.resize((w + 8, h + 8)), (x - 4, y - 4)); im.paste(a, (x, y)); al.paste(m, (x, y)); rc[k] = [x, y, w, h]
    d = ImageDraw.Draw(im)  # 붉은 옻칠, 검은 옻칠, 놋쇠, 옥 손잡이. 나뭇결은 옅게 넣는다
    g = random.Random(2); wood = Image.new("RGB", (512, 512), WOOD); e = ImageDraw.Draw(wood)
    for _ in range(420): q = g.uniform(0, 512); v = g.uniform(.82, 1.22); e.line([(q, 0), (q + g.uniform(-14, 14), 512)], fill=tuple(int(c * v) for c in WOOD), width=g.randint(1, 4))
    im.paste(wood, (2600, 1000)); rc["wood"] = [2612, 1012, 488, 488]
    for i, (k, c) in enumerate(dict(dark=(24, 11, 12), brass=(196, 158, 84), jade=(232, 228, 210), black=LACQ).items()): d.rectangle((3200 + i * 80, 1000, 3263 + i * 80, 1063), fill=c); rc[k] = [3216 + i * 80, 1016, 32, 32]
    im.putalpha(al); im.save(R0 + "Assets/05. Art/Models/Environment/T_Den_Jagae_BC.png"); json.dump(rc, open(R0 + "ArtSource/Blend/Environment/_jagae_atlas.json", "w")); print(len(rc))
