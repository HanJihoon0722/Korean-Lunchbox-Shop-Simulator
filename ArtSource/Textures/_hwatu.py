# 섯다에 쓰는 화투 20장(1~10월 두 장씩)과 뒷면, 바닥에 깔 피 7장을 그려 한 장의 그림으로 모으는 스크립트
import math, random, sys
from PIL import Image, ImageDraw, ImageFont
ROOT = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"
OUT = ROOT + "Assets/05. Art/Models/Environment/T_Den_Hwatu_BC.png"
W, H, S = 292, 450, 3                      # 칸 크기와 확대 배율
RED, INK, PAPER, YEL, GRN, BLUE, PINK, WHITE, DGRN, PUR = (200, 32, 36), (28, 26, 30), (244, 236, 214), (240, 190, 50), (66, 120, 62), (44, 62, 140), (232, 118, 130), (252, 250, 244), (30, 62, 44), (112, 74, 150)
FONT = ROOT + "ArtSource/Fonts/NanumMyeongjo-ExtraBold.ttf"
import glob, os
if not os.path.exists(FONT): FONT = (glob.glob(ROOT + "ArtSource/Fonts/*yeongjo*") + glob.glob(ROOT + "ArtSource/Fonts/*.ttf"))[0]

class Card:
    def __init__(self, bg=PAPER):
        self.im = Image.new("RGB", (W * S, H * S), bg); self.d = ImageDraw.Draw(self.im); self.r = random.Random(7)
    def p(self, pts): return [(x * S, y * S) for x, y in pts]
    def poly(self, pts, c, edge=None, w=2):
        self.d.polygon(self.p(pts), fill=c)
        if edge: self.d.line(self.p(pts + pts[:1]), fill=edge, width=w * S, joint="curve")
    def ell(self, x, y, rx, ry, c, edge=None, w=2): self.d.ellipse([(x - rx) * S, (y - ry) * S, (x + rx) * S, (y + ry) * S], fill=c, outline=edge, width=w * S)
    def line(self, pts, c, w): self.d.line(self.p(pts), fill=c, width=int(w * S), joint="curve"); [self.ell(x, y, w / 2, w / 2, c) for x, y in (pts[0], pts[-1])]
    def curve(self, a, b, c, col, w0, w1=None, n=24):   # 굵기가 변하는 곡선
        w1 = w0 if w1 is None else w1
        for i in range(n * 3 + 1):
            t = i / (n * 3); x = (1 - t) ** 2 * a[0] + 2 * t * (1 - t) * b[0] + t * t * c[0]; y = (1 - t) ** 2 * a[1] + 2 * t * (1 - t) * b[1] + t * t * c[1]; w = w0 + (w1 - w0) * t; self.ell(x, y, w / 2, w / 2, col)
    def leaf(self, x, y, ang, L, w, c, vein=None):
        ca, sa = math.cos(ang), math.sin(ang); P = [(t * L, math.sin(math.pi * t ** .8) * w) for t in [i / 12 for i in range(13)]]
        pts = [(x + a * ca - b * sa, y + a * sa + b * ca) for a, b in P + [(a, -b) for a, b in P[::-1]]]; self.poly(pts, c)
        if vein: self.line([(x + 3 * ca, y + 3 * sa), (x + L * .85 * ca, y + L * .85 * sa)], vein, 1.4)
    def flower(self, x, y, r, c, core=YEL, n=5, rot=0, edge=None):
        for i in range(n): a = rot + i * 2 * math.pi / n; self.ell(x + math.cos(a) * r * .56, y + math.sin(a) * r * .56, r * .47, r * .47, c, edge, 1)
        self.ell(x, y, r * .3, r * .3, core); [self.ell(x + math.cos(a) * r * .42, y + math.sin(a) * r * .42, r * .06, r * .06, core) for a in [rot + math.pi / n + i * 2 * math.pi / n for i in range(n)]]
    def ribbon(self, c, text=""):
        P = [(104, 96), (166, 74), (172, 96), (168, 330), (182, 352), (120, 376), (110, 352), (114, 118)]
        self.poly([(x + 3, y + 4) for x, y in P], INK); self.poly(P, c, INK, 3)
        f = ImageFont.truetype(FONT, 50 * S)
        for i, ch in enumerate(text): self.d.text((141 * S, (165 + i * 72) * S), ch, font=f, fill=WHITE if c == BLUE else INK, anchor="mm")
    def gwang(self, x=248, y=402): self.ell(x, y, 27, 27, RED, WHITE, 3); self.d.text((x * S, y * S), "光", font=ImageFont.truetype("C:/Windows/Fonts/malgunbd.ttf", 34 * S), fill=WHITE, anchor="mm")
    def done(self):
        im = self.im.resize((W, H), Image.LANCZOS); m = Image.new("L", (W * 2, H * 2), 0); ImageDraw.Draw(m).rounded_rectangle([8, 8, W * 2 - 9, H * 2 - 9], 18, fill=255); m = m.resize((W, H), Image.LANCZOS)
        o = Image.new("RGB", (W, H), (250, 246, 232)); o.paste(im, (0, 0), m); return o

def pine(c, xs, y0):
    c.curve((40, 460), (120, 380), (90, 300), (120, 60, 40), 34, 18); c.curve((90, 330), (170, 300), (230, 330), (120, 60, 40), 16, 8)
    for x, y, r in xs:
        c.d.pieslice([(x - r) * S, (y - r) * S, (x + r) * S, (y + r) * S], 180, 360, fill=INK); c.ell(x, y, r, r * .2, INK)
        for i in range(15): a = math.pi * (i + .5) / 15; c.line([(x - math.cos(a) * 5, y - math.sin(a) * 5), (x - math.cos(a) * r * .93, y - math.sin(a) * r * .93)], (84, 142, 74), 2.6)
def plum(c, dense=9):
    c.curve((-10, 440), (120, 330), (70, 190), INK, 26, 12); c.curve((75, 300), (190, 260), (250, 120), INK, 14, 5); c.curve((80, 215), (90, 110), (170, 40), INK, 11, 4); c.curve((60, 380), (180, 390), (270, 330), INK, 11, 4)
    P = [(250, 120), (212, 180), (168, 42), (112, 100), (265, 335), (200, 372), (150, 275), (52, 168), (120, 400), (236, 232), (60, 60)]
    for i, (x, y) in enumerate(P[:dense]): c.flower(x, y, 31 if i % 3 else 37, RED if i % 4 else PINK, YEL, 5, i, INK)
def cherry(c, y0, n):
    c.curve((-10, y0 + 30), (150, y0 - 60), (300, y0 - 10), INK, 14, 7); r = random.Random(3); P = [(28 + i % 5 * 59 + r.uniform(-9, 9), y0 - 120 + i // 5 * 56 + r.uniform(-8, 8)) for i in range(n)]
    for i, (x, y) in enumerate(P): c.leaf(x, y, i * 1.3, 42, 9, DGRN)
    for i, (x, y) in enumerate(P): c.flower(x, y, 34, PINK if i % 3 else RED, WHITE if i % 3 else YEL, 5, i * .8, (150, 20, 40))
def wisteria(c, n=5, base=0):
    c.curve((-10, 60), (130, 10), (300, 50), INK, 10, 6)
    for i in range(n):
        x = 34 + i * 224 / (n - 1); L = [300, 230, 340, 250, 300, 210][i % 6]; c.curve((x, 40), (x + 14, 40 + L / 2), (x - 4, 40 + L), INK, 4, 2)
        for k in range(int(L / 21)):
            y = 62 + k * 21; g = 23 * (1 - k * 21 / L * .55); c.leaf(x + 7, y, .5, g * 1.7, g * .42, INK); c.leaf(x + 3, y, math.pi - .5, g * 1.7, g * .42, INK)
def iris(c, xs):
    for x, h, b in [(40, 230, -20), (84, 150, 12), (130, 200, -8), (176, 140, 20), (220, 190, 8), (256, 250, 26)]: c.curve((x, 460), (x, h + 90), (x + b, h), GRN if h % 40 else DGRN, 15, 2)
    for x, y in xs:
        c.line([(x, y), (x - 2, 455)], DGRN, 6)
        for a, L in ((2.6, 46), (.5, 46), (1.57, 50)): c.leaf(x, y, a, L, 19, PUR, YEL)
        for a in (-2.1, -1.0, -1.57): c.leaf(x, y, a, 44, 13, BLUE)
def peony(c, P, n=9):
    for x, y, r in P:
        for i in range(5): c.leaf(x, y, .4 + i * 1.256, r * 1.72, r * .36, DGRN if i % 2 else GRN, INK)
    for x, y, r in P:
        for k, (q, col) in enumerate(((1, RED), (.78, (222, 62, 66)), (.54, RED), (.32, (236, 110, 100)))):
            for i in range(n - k): a = i * 2 * math.pi / (n - k) + k * .5; c.ell(x + math.cos(a) * r * q * .62, y + math.sin(a) * r * q * .62, r * .36 * (q * .5 + .5), r * .36 * (q * .5 + .5), col, (120, 10, 20), 1)
        c.ell(x, y, r * .17, r * .17, YEL)
def clover(c, n=5, bottom=440):
    for i in range(n):
        x0 = 30 + i * 232 / (n - 1); a = (x0, bottom); b = (x0 + 24 * (-1) ** i, 220); e = (x0 + 40 * (-1) ** (i + 1), 60 + 26 * (i % 3)); c.curve(a, b, e, INK, 5, 2)
        for k in range(11):
            t = .06 + k * .088; x = (1 - t) ** 2 * a[0] + 2 * t * (1 - t) * b[0] + t * t * e[0]; y = (1 - t) ** 2 * a[1] + 2 * t * (1 - t) * b[1] + t * t * e[1]; col = RED if (k + i) % 3 else INK; c.leaf(x, y, -.6, 30, 9, col); c.leaf(x, y, math.pi + .6, 30, 9, col)
def mums(c, P):
    c.curve((130, 460), (150, 330), (120, 180), DGRN, 9, 5); c.curve((140, 380), (210, 330), (220, 260), DGRN, 7, 4)
    for x, y, r, col in P:
        for i in range(4): c.leaf(x, y, .6 + i * 1.57, r * 1.6, r * .42, DGRN if i % 2 else GRN)
    for x, y, r, col in P:
        for q, m in ((1, 18), (.7, 14), (.42, 9)):
            for i in range(m): a = i * 2 * math.pi / m + q; c.leaf(x, y, a, r * q, r * q * .13 + 2.4, col); 
            for i in range(m): a = (i + .5) * 2 * math.pi / m + q; c.line([(x + math.cos(a) * r * q * .3, y + math.sin(a) * r * q * .3), (x + math.cos(a) * r * q * .82, y + math.sin(a) * r * q * .82)], (150, 60, 20) if col == YEL else (110, 10, 20), 1.2)
        c.ell(x, y, r * .15, r * .15, RED if col == YEL else YEL)
def maple(c, P):
    c.curve((300, 40), (170, 90), (-10, 60), INK, 12, 6); c.curve((200, 75), (150, 180), (190, 260), INK, 8, 3)
    for i, (x, y, r, col) in enumerate(P):
        for a, L in ((-1.57, 1), (-.65, .92), (-2.49, .92), (.3, .7), (2.84, .7), (1.2, .38), (1.94, .38)): c.leaf(x, y, a + i * .5, r * L, r * .23, col, (110, 14, 16) if col != YEL else (170, 90, 20))
def hill(c, sky, moon=True):
    c.d.rectangle([0, 0, W * S, H * S], fill=sky)
    if moon: c.ell(146, 150, 104, 104, WHITE)
    c.ell(146, 520, 250, 270, INK)
    for i in range(26): x = 6 + i * 11.4; y = 520 - 270 * math.sqrt(max(0, 1 - ((x - 146) / 250) ** 2)); c.line([(x, y + 8), (x + 5, y - 12)], INK, 2.4)

def bird(c, x, y, k, body, belly, flip=1):
    q = lambda a, b: (x + a * k * flip, y + b * k); c.poly([q(-70, -10), q(-20, -8), q(-18, 10), q(-76, 14)], INK); c.poly([q(-34, 4), q(-20, -24), q(14, -32), q(36, -14), q(30, 14), q(0, 26), q(-24, 20)], body, INK, 2); c.poly([q(0, 24), q(28, 14), q(34, -4), q(10, 6)], belly)
    c.poly([q(-30, -4), q(6, -20), q(14, 2), q(-20, 16)], INK); c.ell(*q(30, -22), 16 * k, 15 * k, body, INK, 2); c.poly([q(44, -26), q(62, -19), q(44, -15)], YEL, INK, 1); c.ell(*q(34, -25), 3.4 * k, 3.4 * k, INK)
def goose(c, x, y, k):
    q = lambda a, b: (x + a * k, y + b * k); c.poly([q(-58, -16), q(-26, -26), q(0, -4), q(24, -30), q(58, -22), q(20, 2), q(6, 16), q(-10, 14)], INK); c.curve(q(0, 8), q(-10, 26), q(-34, 26), INK, 11 * k, 7 * k); c.poly([q(-34, 21), q(-50, 28), q(-34, 31)], YEL); c.poly([q(-40, -16), q(-24, -20), q(-8, -4)], WHITE); c.poly([q(40, -20), q(24, -24), q(6, 0)], WHITE)

def draw(m, k):  # k 0은 광이나 열끗, 1은 띠
    c = Card()
    if m == 1:
        if k == 0:
            c.ell(214, 86, 62, 62, RED); pine(c, [(60, 420, 62), (170, 444, 66)], 0)
            c.curve((150, 250), (190, 170), (150, 120), WHITE, 20, 15); c.poly([(70, 250), (120, 210), (180, 226), (206, 270), (170, 310), (110, 306)], WHITE, INK, 3); c.poly([(66, 246), (112, 250), (128, 300), (84, 330), (40, 318), (52, 280)], INK); [c.line([(60 + i * 16, 320 - i * 3), (74 + i * 14, 264)], WHITE, 1.6) for i in range(4)]
            c.curve((152, 236), (178, 176), (150, 118), INK, 12, 8); c.ell(148, 112, 19, 17, WHITE, INK, 2); c.d.pieslice([130 * S, 92 * S, 168 * S, 124 * S], 190, 350, fill=RED); c.poly([(134, 110), (84, 122), (134, 119)], (90, 120, 90), INK, 1); c.ell(143, 111, 2.8, 2.8, INK); c.line([(150, 304), (156, 392)], INK, 5); c.line([(168, 302), (182, 388)], INK, 5); c.gwang()
        else: pine(c, [(74, 130, 66), (212, 168, 62), (86, 262, 58), (218, 306, 66), (110, 420, 66), (238, 438, 52)], 0); c.ribbon(RED, "홍단")
    if m == 2: plum(c, 11 if k else 8); (c.ribbon(RED, "홍단") if k else bird(c, 150, 196, 1.12, (150, 160, 60), YEL))
    if m == 3:
        if k == 0:
            cherry(c, 170, 15); c.poly([(-5, 250), (300, 250), (300, 460), (-5, 460)], RED); 
            for i in range(5): x = 30 + i * 60; c.poly([(x - 12, 250), (x + 12, 250), (x + 12, 460), (x - 12, 460)], WHITE); c.poly([(x - 4, 250), (x + 4, 250), (x + 4, 460), (x - 4, 460)], BLUE)
            c.d.rectangle([0, 246 * S, W * S, 262 * S], fill=INK); [c.d.pieslice([(x - 34) * S, 222 * S, (x + 34) * S, 300 * S], 0, 180, fill=YEL, outline=INK, width=2 * S) for x in (0, 73, 146, 219, 292)]; c.gwang()
        else: cherry(c, 170, 15); cherry(c, 380, 15); c.ribbon(RED, "홍단")
    if m == 4:
        if k == 0: c.ell(196, 206, 66, 66, RED); wisteria(c, 5); c.d.rectangle([0, 0, 0, 0]); c.ell(196, 206, 0, 0, RED); bird(c, 150, 372, 1.15, (196, 160, 90), WHITE, -1)
        else: wisteria(c, 6); c.ribbon(RED)
    if m == 5:
        if k == 0:
            iris(c, [(76, 170), (196, 130)]); 
            for a, b in (((-10, 330), (120, 296)), ((96, 378), (230, 340)), ((190, 420), (310, 388))): dx, dy = b[0] - a[0], b[1] - a[1]; P = [a, b, (b[0] + 8, b[1] + 34), (a[0] + 8, a[1] + 34)]; c.poly(P, YEL, INK, 3); [c.line([(a[0] + dx * t, a[1] + dy * t), (a[0] + dx * t + 8, a[1] + dy * t + 34)], INK, 1.6) for t in (.25, .5, .75)]
        else: iris(c, [(60, 190), (232, 150), (150, 90)]); c.ribbon(RED)
    if m == 6:
        if k == 0:
            peony(c, [(92, 330, 84), (216, 400, 60)])
            for x, y, q in ((92, 116, 1.0), (210, 190, .78)):
                for f in (-1, 1): c.leaf(x, y, -.55 if f > 0 else math.pi + .55, 66 * q, 27 * q, YEL, INK); c.leaf(x, y, .6 if f > 0 else math.pi - .6, 46 * q, 20 * q, (232, 120, 40), INK); c.curve((x, y - 14 * q), (x + 6 * f, y - 40 * q), (x + 20 * f, y - 46 * q), INK, 2)
                c.ell(x, y, 6 * q, 24 * q, INK)
        else: peony(c, [(66, 120, 62), (222, 200, 62), (90, 340, 74), (228, 404, 48)]); c.ribbon(BLUE, "청단")
    if m == 7:
        clover(c, 5 if k == 0 else 6)
        if k == 0:
            c.poly([(40, 330), (70, 268), (140, 244), (214, 262), (258, 312), (252, 372), (196, 398), (110, 400), (56, 380)], INK); c.poly([(56, 330), (30, 344), (16, 366), (30, 378), (60, 374)], INK); c.poly([(76, 272), (70, 238), (98, 258)], INK); c.poly([(110, 256), (170, 252), (226, 284), (236, 330), (180, 300), (120, 292)], (120, 110, 104)); [c.line([(110 + i * 18, 260 + i * 3), (116 + i * 18, 290 + i * 4)], INK, 2) for i in range(7)]
            c.ell(78, 318, 7, 7, YEL); c.ell(78, 318, 3, 3, INK); c.poly([(38, 352), (30, 330), (50, 346)], WHITE); c.ell(22, 364, 8, 11, RED); [c.line([(x, 390), (x - 4, 424)], INK, 12) for x in (92, 128, 196, 228)]
        else: c.ribbon(RED)
    if m == 8:
        if k == 0: hill(c, RED); c.gwang()
        else: hill(c, RED, False); [goose(c, x, y, q) for x, y, q in ((92, 70, 1.0), (196, 132, 1.1), (92, 194, .95))]
    if m == 9:
        mums(c, [(80, 110, 62, YEL), (216, 176, 58, RED), (74, 270, 54, RED), (226, 330, 52, YEL)] if k else [(76, 96, 60, YEL), (214, 130, 60, RED), (60, 240, 44, RED)])
        if k: c.ribbon(BLUE, "청단")
        else: c.poly([(92, 290), (252, 290), (232, 352), (190, 372), (154, 372), (112, 352)], RED, INK, 3); c.ell(172, 290, 80, 20, (150, 16, 22), INK, 3); c.poly([(154, 372), (190, 372), (202, 402), (142, 402)], RED, INK, 3); c.d.text((172 * S, 336 * S), "壽", font=ImageFont.truetype("C:/Windows/Fonts/malgunbd.ttf", 42 * S), fill=YEL, anchor="mm")
    if m == 10:
        L = [(60, 110, 60, RED), (150, 80, 50, YEL), (236, 130, 60, RED), (90, 210, 48, YEL), (206, 230, 52, RED)]; maple(c, L + ([(66, 320, 60, RED), (226, 340, 58, YEL), (150, 420, 56, RED)] if k else []))
        if k: c.ribbon(BLUE, "청단")
        else:
            B = (190, 120, 50); c.poly([(70, 330), (110, 306), (200, 308), (238, 326), (236, 370), (190, 374), (110, 372), (76, 366)], B, INK, 3); [c.line([(x, 366), (x - 2, 440)], B, 11) for x in (90, 118, 204, 226)]; c.poly([(84, 340), (52, 268), (80, 262), (116, 310)], B, INK, 2); c.poly([(82, 262), (60, 244), (28, 268), (34, 280), (66, 284)], B, INK, 2); c.ell(58, 262, 3.4, 3.4, INK); [c.ell(x, y, 5, 5, WHITE) for x, y in ((120, 324), (146, 336), (172, 322), (198, 340), (220, 330), (134, 354), (180, 358))]
            for f in (0, 14): c.curve((70 + f, 250), (60 + f, 214), (86 + f * 1.5, 186), INK, 6, 3); c.curve((68 + f, 226), (50 + f, 214), (46 + f, 196), INK, 4, 2)
    return c.done()
def pee(m):
    c = Card()
    {1: lambda: pine(c, [(80, 170, 66), (214, 250, 66), (100, 400, 70)], 0), 3: lambda: cherry(c, 300, 15), 5: lambda: iris(c, [(76, 210), (210, 170)]), 6: lambda: peony(c, [(92, 180, 76), (212, 330, 70)]), 7: lambda: clover(c, 5), 9: lambda: mums(c, [(88, 170, 66, YEL), (208, 290, 60, RED)]), 10: lambda: maple(c, [(76, 150, 64, RED), (212, 200, 60, YEL), (100, 330, 60, YEL), (226, 384, 54, RED)])}[m](); return c.done()
def main():
    sheet = Image.new("RGB", (2048, 2048), (178, 24, 30)); cells = [draw(m, k) for m in range(1, 11) for k in (0, 1)]
    b = Card((178, 24, 30)); [b.line([(x, 0), (x + 14, 450)], (190, 34, 40), 1.5) for x in range(-10, 300, 9)]; cells.append(b.im.resize((W, H), Image.LANCZOS)); cells += [pee(m) for m in (1, 3, 5, 6, 7, 9, 10)]
    for i, im in enumerate(cells): sheet.paste(im, (i % 7 * W, i // 7 * H))
    sheet.save(OUT); return sheet
if __name__ == "__main__": main().crop((0, 0, 2044, 1800)).resize((1533, 1350)).save(sys.argv[1])
