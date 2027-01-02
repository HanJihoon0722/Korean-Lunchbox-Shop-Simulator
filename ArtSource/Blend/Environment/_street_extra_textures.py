# 보도블록, 쓰레기봉투, 화단 풀, 맨홀, 볼링핀 간판의 텍스처를 그리는 스크립트. 인자로 이름(paver, trash, shrub, manhole, pin, powerbox)을 주면 그것만 그린다
import math, os, random, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter, ImageFont
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../../Assets/05. Art/Models/Environment/T_Env_")
ss = lambda v, a, b: np.clip((v - a) / (b - a), 0, 1)
mix = lambda a, b, t: a + (b - a) * t[..., None]
class Field:  # 상하좌우로 이어지는 잡음
    def __init__(s, w, h, seed): s.w, s.h, s.R = w, h, np.random.default_rng(seed); fx, fy = np.meshgrid(np.fft.rfftfreq(w), np.fft.fftfreq(h)); s.fx, s.fy = fx ** 2, fy ** 2
    def blur(s, a, k, ky=None): return np.fft.irfft2(np.fft.rfft2(a) * np.exp(-2 * np.pi ** 2 * (k ** 2 * s.fx + (ky or k) ** 2 * s.fy)), s=(s.h, s.w))
    def noise(s, k, ky=None): n = s.blur(s.R.normal(size=(s.h, s.w)), k, ky); return n / n.std()
def slope(h): return (np.roll(h, -1, 1) - np.roll(h, 1, 1)) / 2, (np.roll(h, -1, 0) - np.roll(h, 1, 0)) / 2
def save(c, name, a=None): c = np.clip(c, 0, 255).astype(np.uint8); im = Image.fromarray(c); a is None or im.putalpha(Image.fromarray(np.clip(a, 0, 255).astype(np.uint8))); im.save(OUT + name + ".png")
def normal(h, name, k=1.0): gx, gy = slope(h); n = np.stack([-gx * k, gy * k, np.ones_like(h)], -1); n /= np.linalg.norm(n, axis=-1, keepdims=True); Image.fromarray(((n * .5 + .5) * 255).astype(np.uint8)).save(OUT + name + ".png")

def paver():  # 2 x 2m. 20 x 10cm 회색 블록 사이에 20 x 20cm 짙은 회색 블록이 1m마다 엇갈려 박힌다
    N = 1024; K = 51.2; f = Field(N, N, 5); g = random.Random(5); c = np.zeros((N, N, 3)); h = np.zeros((N, N)); Y, X = np.mgrid[0:N, 0:N] + .5
    dark = [(2, 2), (12, 2), (8, 12), (18, 12)]; cells = [(a, b, 2, 2, 1) for a, b in dark]; taken = {(a + i, b + j) for a, b in dark for i in (0, 1) for j in (0, 1)}
    for r in range(20):
        for q in range(r % 2, 20 + r % 2, 2):
            free = [i for i in (0, 1) if ((q + i) % 20, r) not in taken]; cells += [(q + free[0], r, len(free), 1, 0)] if free else []
    for x, y, w, l, d in cells:
        v = g.uniform(.93, 1.07); col = np.array([92, 94, 98] if d else [143, 145, 147]) * v + np.array([g.uniform(-2, 3), 0, g.uniform(-3, 2)])
        dx = (X - x * K) % N; e = np.minimum(np.minimum(dx, w * K - dx), np.minimum(Y - y * K, (y + l) * K - Y)); m = e > 0; t = np.where(m, ss(e, .9, 2.6), 0); c += t[..., None] * col; h += np.where(m, ss(e, .6, 5), 0) * (2.2 + g.uniform(-.25, .25))
    j = 1 - ss(c.sum(-1), 20, 250); c = mix(c, np.array([84., 80, 74]), j); c *= (1 + .035 * f.noise(.8) + .03 * f.noise(2.2) + .035 * f.noise(40) + .03 * f.noise(110))[..., None]; c *= (1 - .16 * ss(f.noise(3), 1.9, 2.5) * (1 - j))[..., None]
    save(c, "Paver_BC"); normal(h + .22 * f.noise(1.2), "Paver_N", .7)

def label(N):  # 종량제 봉투 앞뒤에 찍힌 글씨. 지역 이름과 마크는 지어낸 것이다
    K = 3; W, H = 430, 640; im = Image.new("L", (W * K, H * K)); d = ImageDraw.Draw(im); F = lambda n, k: ImageFont.truetype(os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../Fonts/" + n), k * K)
    def t(y, s, k, n="DoHyeon-Regular.ttf", x=None): d.text(((W / 2 if x is None else x) * K, y * K), s, font=F(n, k), fill=255, anchor="ma" if x is None else "la")
    t(0, "쓰레기는 이 부분까지만 담아 묶어 주십시오", 20); d.line((8 * K, 27 * K, (W - 8) * K, 27 * K), fill=255, width=3 * K)
    c = (215 * K, 92 * K); q = 44 * K; d.ellipse((c[0] - q, c[1] - q, c[0] + q, c[1] + q), fill=255); q = 36 * K; d.ellipse((c[0] - q, c[1] - q, c[0] + q, c[1] + q), fill=0)  # 둥근 테 안에 솔잎 세 가닥이 든 마크
    for a in (-38, 0, 38): u, v = math.sin(math.radians(a)), -math.cos(math.radians(a)); x, y = c[0], c[1] + 26 * K; l = 52 * K; d.polygon([(x, y), (x + u * l * .5 - v * 6 * K, y + v * l * .5 + u * 6 * K), (x + u * l, y + v * l), (x + u * l * .5 + v * 6 * K, y + v * l * .5 - u * 6 * K)], fill=255)
    t(146, "솔 바 람 시", 24); t(182, "쓰레기 종량제", 64, "BlackHanSans-Regular.ttf"); t(252, "규격봉투(20L)", 58, "BlackHanSans-Regular.ttf"); t(320, "( 일 반 용 )", 32)
    for i, q in enumerate(("1. 이 규격봉투는 반드시 일반쓰레기만", "   담아 사용하여야 합니다.", "2. 저녁 8시부터 다음날 아침 6시까지", "   배출하여 주십시오.", "3. 다른 봉투에 버리실 경우 과태료가", "   부과됩니다.")): t(368 + i * 25, q, 23, x=14)
    t(526, "솔 바 람 시 장", 46, "BlackHanSans-Regular.ttf"); d.rectangle((372 * K, 528 * K, 412 * K, 568 * K), outline=255, width=4 * K); t(534, "인", 26, x=381)
    for y in (582, 602, 622): d.line((20 * K, y * K, 410 * K, y * K), fill=255, width=2 * K)
    for x in (20, 120, 410): d.line((x * K, 582 * K, x * K, 622 * K), fill=255, width=2 * K)
    t(584, "재  질        HDPE", 16, x=40); t(604, "규  격        20리터", 16, x=40); im = im.resize((W, H), Image.LANCZOS); o = Image.new("L", (N, N)); [o.paste(im, (int(N * u) - W // 2, int(N * .262))) for u in (.25, .75)]; return np.asarray(o, float) / 255

def trash():  # 왼쪽 반은 살구색 종량제 봉투, 오른쪽 반은 파란 비닐. 위쪽(v 0.78부터)은 묶은 목이라 세로 주름이 진다. 알파는 매끈함
    N = 1024; cs, hs, al = [], [], []
    kinds = [((238, 168, 118), 8, [(236, 232, 224), (222, 206, 184), (168, 122, 78), (196, 60, 48), (64, 118, 70), (238, 196, 70), (56, 92, 160), (240, 240, 240), (92, 70, 54), (206, 110, 60), (214, 214, 210)]),
             ((52, 104, 196), 9, [(228, 232, 236), (190, 60, 52), (150, 150, 146), (236, 200, 90), (70, 60, 56), (238, 240, 240), (60, 130, 90), (180, 140, 100), (30, 40, 60)])]
    for tint, seed, pal in kinds:
        f = Field(N, N, seed); g = random.Random(seed); im = Image.new("RGB", (N * 2, N * 2), (96, 78, 64)); d = ImageDraw.Draw(im)
        for k in range(620):  # 안에 든 것. 구겨진 휴지, 과자 봉지, 상자 조각, 병뚜껑
            x, y = g.uniform(0, N), g.uniform(0, N); a = g.uniform(0, 6.28); w, l = g.uniform(14, 62), g.uniform(20, 84); c = g.choice(pal); q = g.uniform(.7, 1.1); c = tuple(min(255, int(v * q)) for v in c); n = g.choice((4, 5, 7, 9)); P = [(w * math.cos(i * 6.283 / n + .6) * g.uniform(.75, 1.1), l * math.sin(i * 6.283 / n + .6) * g.uniform(.75, 1.1)) for i in range(n)]
            for ox in (0, N):
                for oy in (0, N):
                    Q = [(x + ox + .58 * (u * math.cos(a) - v * math.sin(a)), y + oy + u * math.sin(a) + v * math.cos(a)) for u, v in P]; d.polygon(Q, fill=c)
                    if k % 3 == 0: d.line((Q[0], Q[n // 2]), fill=tuple(int(v * .62) for v in c), width=5); d.line((Q[1], Q[-1]), fill=tuple(min(255, int(v * 1.25)) for v in c), width=4)
                    if k % 7 == 0: d.line([(u * .6 + Q[0][0] * .4, v * .6 + Q[0][1] * .4) for u, v in Q[1:]], fill=g.choice(pal), width=8)
        t = np.asarray(im, float)[N // 2:N // 2 + N, N // 2:N // 2 + N]  # 가운데 한 칸은 상하좌우가 이어진다
        t = np.stack([f.blur(t[..., i], 2.2, 3.6) for i in range(3)], -1)
        v = 1 - (np.arange(N) + .5)[:, None] / N; u = np.arange(N)[None, :] / N; neck = ss(v, .7, .86) * np.ones((N, N)); low = f.noise(46)
        rid = lambda k, ky=None: 1 - np.abs(f.noise(k, ky)); h = 9 * np.clip(rid(26, 46), -1, 1) + 5 * np.clip(rid(11, 20), -1, 1) + 2.2 * np.clip(rid(4.5, 8), -1, 1); fold = np.sin(2 * np.pi * (u * 26 + .35 * low)) * 7 + np.sin(2 * np.pi * (u * 61 + .5 * low)) * 3; h = h * (1 - .7 * neck) + fold * neck
        T = np.array(tint, float); haze = np.clip(.6 + .15 * f.noise(22, 38) + .08 * f.noise(6, 10), .26, .9) * (1 - neck) + .86 * neck  # 비닐이 내용물에서 뜬 곳은 뿌옇다
        c = mix(t * (.42 + .58 * T / 255), T, haze); b = f.blur(h, 7)
        if seed == 8:  # 글씨는 비닐이 구겨진 대로 밀리고, 접힌 골에서는 끊긴다
            a = label(N); gx, gy = slope(f.blur(h, 2.5)); x = np.arange(N)[None, :] + 7 * f.noise(48) + 3 * f.noise(17) + 5.5 * gx; y = np.arange(N)[:, None] + 9 * f.noise(52) + 3.5 * f.noise(18) + 5.5 * gy; i, j = np.floor(x).astype(int), np.floor(y).astype(int); u_, v_ = x - i, y - j; g_ = lambda m, n: a[(j + m) % N, (i + n) % N]
            a = (g_(0, 0) * (1 - u_) + g_(0, 1) * u_) * (1 - v_) + (g_(1, 0) * (1 - u_) + g_(1, 1) * u_) * v_; c = mix(c, np.array([30., 36, 74]), a * .84 * (1 - .75 * ss(b - h, 2.5, 7)) * np.clip(1.0 - .28 * f.noise(34), .35, 1))
        c *= (1 - .3 * ss(b - h, 1, 9))[..., None]; c = mix(c, np.array([255., 250, 244]), .62 * ss(h - b, 2.6, 6.5)); c *= (1 - .22 * ss(.1 - v, 0, .1) * np.ones((N, N)))[..., None]
        cs.append(c); hs.append(h); al.append(168 + 26 * ss(h - b, 0, 5) - 30 * neck)
    save(np.concatenate(cs, 1), "Trash_BC", np.concatenate(al, 1)); a, b = hs; gx = np.concatenate([slope(a)[0], slope(b)[0]], 1); gy = np.concatenate([slope(a)[1], slope(b)[1]], 1); n = np.stack([-gx * .85, gy * .85, np.ones_like(gx)], -1); n /= np.linalg.norm(n, axis=-1, keepdims=True); Image.fromarray(((n * .5 + .5) * 255).astype(np.uint8)).save(OUT + "Trash_N.png")

def shrub():  # 2 x 2칸. 왼위 회양목 잎 뭉치, 오른위 꽃 핀 철쭉, 왼아래 풀포기, 오른아래 마른 풀 섞인 잡초
    S = 1024; r = random.Random(12); im = Image.new("RGBA", (S * 2, S * 2), (58, 82, 42, 0))
    def leaves(ox, oy, n, big, pal, flowers):
        d = ImageDraw.Draw(im); C = S / 2
        for k in range(8): a = r.uniform(0, 6.28); q = r.uniform(200, 380); d.line((ox + C, oy + C, ox + C + q * math.cos(a), oy + C + q * math.sin(a)), fill=(84, 68, 50, 255), width=9)
        for k in range(n):
            t = k / n; a = r.uniform(0, 6.28); q = 455 * math.sqrt(r.random()) * (1 - .12 * t) * (1 + .06 * math.sin(a * 7)); x, y = ox + C + q * math.cos(a), oy + C + q * math.sin(a); l, w, b = r.uniform(*big), r.uniform(.42, .6), a + r.uniform(-1.3, 1.3); v = r.uniform(.66, .96) + .3 * t; c = tuple(min(255, int(i * v)) for i in r.choice(pal)); w *= l
            P = [(x + l * u * math.cos(b) - w * s * math.sin(b), y + l * u * math.sin(b) + w * s * math.cos(b)) for u, s in ((-1, 0), (-.6, .7), (0, 1), (.6, .72), (1, 0), (.6, -.72), (0, -1), (-.6, -.7))]; d.polygon(P, fill=c + (255,)); d.line((*P[0], *P[4]), fill=tuple(int(i * .8) for i in c) + (255,), width=3)
        for k in range(flowers):
            a = r.uniform(0, 6.28); q = 400 * math.sqrt(r.random()); x, y = ox + C + q * math.cos(a), oy + C + q * math.sin(a); l = r.uniform(30, 42); c = r.choice([(222, 74, 128), (232, 98, 148), (206, 58, 112)]); b = r.uniform(0, 6)
            for i in range(5): u = b + i * 1.2566; z = (x + l * .62 * math.cos(u), y + l * .62 * math.sin(u)); m = l * .56; v = r.uniform(.88, 1.1); d.ellipse((z[0] - m, z[1] - m, z[0] + m, z[1] + m), fill=tuple(min(255, int(j * v)) for j in c) + (255,))
            d.ellipse((x - l * .28, y - l * .28, x + l * .28, y + l * .28), fill=(160, 30, 82, 255))
    def grass(ox, oy, n, pal, hi):
        d = ImageDraw.Draw(im)
        for k in range(n):
            x0 = ox + S / 2 + r.gauss(0, 95); ln = r.uniform(.35, 1) * hi; lean = (x0 - ox - S / 2) * 1.5 + r.gauss(0, 130); w = r.uniform(7, 13); c = r.choice(pal); v = r.uniform(.72, 1.15); c = tuple(min(255, int(i * v)) for i in c); pts = [(x0 + lean * t * t, oy + S - 6 - ln * (t - .18 * t * t * abs(lean) / 300), w * (1 - t) ** .7) for t in [i / 9 for i in range(10)]]
            pts = [(min(max(x, ox + 12), ox + S - 12), max(y, oy + 12), e) for x, y, e in pts]; d.polygon([(x - e, y) for x, y, e in pts] + [(x + e, y) for x, y, e in pts[::-1]], fill=c + (255,))
    leaves(0, 0, 1500, (17, 27), [(66, 100, 44), (80, 116, 50), (58, 90, 42), (94, 128, 58)], 0); leaves(S, 0, 1000, (20, 32), [(70, 104, 48), (84, 118, 54), (62, 94, 46)], 26)
    grass(0, S, 95, [(86, 122, 52), (104, 138, 60), (72, 106, 46), (122, 146, 70)], 900); grass(S, S, 80, [(98, 126, 56), (150, 142, 84), (84, 112, 50), (172, 156, 104)], 800)
    a = im.getchannel("A"); rgb = im.convert("RGB"); bg = Image.new("RGB", im.size, (72, 100, 46)); rgb = Image.composite(rgb, bg, a); out = rgb.resize((S, S), Image.LANCZOS); out.putalpha(a.resize((S, S), Image.LANCZOS)); out.save(OUT + "Shrub_BC.png")

def manhole():  # 90 x 90cm 콘크리트 판에 지름 65cm 둥근 뚜껑
    N = 1024; f = Field(N, N, 31); Y, X = np.mgrid[0:N, 0:N] - N / 2 + .5; r = np.hypot(X, Y); k = N / .9; R0 = .325 * k; c = np.ones((N, N, 3)) * np.array([142., 139, 133]); h = np.zeros((N, N))
    lid = ss(R0 - r, -1, 1); c = mix(c, np.array([128., 126, 122]), lid); gr = ss(7 - np.abs(r - R0 - 4), 0, 3); rim = ss(13 - np.abs(r - R0 + 18), 0, 3); c = mix(c, np.array([82., 76, 70]), rim); c = mix(c, np.array([30., 28, 26]), gr); h += 3 * rim - 9 * gr
    for q in (0, math.pi): x, y = (R0 - 74) * math.cos(q), (R0 - 74) * math.sin(q); e = np.maximum(np.abs(X - x) - 9, np.abs(Y - y) - 20); o = ss(-e, -1, 2); c = mix(c, np.array([24., 22, 20]), o); h -= 8 * o
    edge = N / 2 - np.maximum(np.abs(X), np.abs(Y)); c = mix(c, np.array([70., 66, 62]), ss(9 - edge + 4 * f.noise(9), 0, 8)); chip = ss(f.noise(13) + 1.4 * ss(40 - edge, 0, 40), 2.0, 2.3); c = mix(c, np.array([104., 99, 92]), chip * .8); h -= 3 * chip
    c *= (1 + .05 * f.noise(1) + .04 * f.noise(4) + .07 * f.noise(60) + .05 * f.noise(18))[..., None]; stain = ss(f.noise(34), .9, 2.2); c = mix(c, c * np.array([.72, .69, .64]), stain); c = mix(c, c * np.array([1.0, .84, .68]), .6 * ss(24 - np.abs(r - R0 + 8) + 9 * f.noise(12), 0, 24))
    save(c, "Manhole_BC"); normal(h + .5 * f.noise(1.5) + .6 * f.noise(5), "Manhole_N", .8)

def pin():  # 볼링핀 간판. 세로는 아래에서 위로, 가로는 한 바퀴다. 오른쪽 끝 1/16은 쇠기둥 칸
    W, H = 1024, 1024; f = Field(W, H, 44); v = (1 - (np.arange(H) + .5)[:, None] / H) * np.ones((1, W)); c = np.ones((H, W, 3)) * np.array([232., 230, 222]); h = np.zeros((H, W))
    seam = np.abs((v * 17 + .5) % 1 - .5) / 17 * H; c *= (1 - .5 * ss(2.6 - seam, 0, 1.6) - .1 * ss(14 - seam, 0, 12))[..., None]; h -= 3 * ss(3.5 - seam, 0, 2.5)
    for a, b in ((.665, .7), (.725, .76)): m = ss(v, a - .002, a) * ss(-v, -b - .002, -b); c = mix(c, np.array([176., 44, 38]), m * (1 - .15 * ss(f.noise(2.5), 1.2, 2)))
    run = ss(f.noise(3.2, 70), 1.0, 2.8); c = mix(c, c * np.array([.8, .74, .64]), .75 * run); c = mix(c, c * np.array([.72, .68, .6]), ss(.12 - v + .02 * f.noise(20), 0, .14)); c *= (1 + .025 * f.noise(50) + .015 * f.noise(1))[..., None]
    x = int(W * 15 / 16); c[:, x:] = np.array([112., 114, 116]) * (1 + .05 * f.noise(2)[:, x:] + .06 * f.noise(20)[:, x:])[..., None]; rust = ss(f.noise(9)[:, x:], 1.4, 2); c[:, x:] = mix(c[:, x:], np.array([120., 74, 46]), rust); save(c, "Pin_BC")
def powerbox():  # 길가 배전함. 420px가 1m다. 앞(차도 쪽 문) 0,0  뒤(보도 쪽) 508,0  옆 0,540  위 240,540  콘크리트 받침 240,780  쇠 760,780
    N = 1024; K = 2; f = Field(N, N, 61); g = random.Random(61); im = Image.new("RGB", (N * K, N * K), (176, 177, 164)); d = ImageDraw.Draw(im); hm = Image.new("L", (N * K, N * K), 128); e = ImageDraw.Draw(hm); R = lambda x, y, w, h: (x * K, y * K, (x + w) * K, (y + h) * K); F = lambda n, k: ImageFont.truetype(os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../Fonts/" + n), k * K)
    def t(x, y, s, k, c, n="DoHyeon-Regular.ttf", a="ma"): d.text((x * K, y * K), s, font=F(n, k), fill=c, anchor=a)
    def louver(x, y, w, n):
        for i in range(n): d.rectangle(R(x, y + i * 13, w, 5), fill=(74, 74, 68)); d.rectangle(R(x, y + i * 13 + 5, w, 2), fill=(204, 204, 192)); e.rectangle(R(x, y + i * 13, w, 5), fill=70); e.rectangle(R(x, y + i * 13 + 5, w, 3), fill=178)
    def warn(x, y, w):  # 감전 주의 표지
        d.rectangle(R(x, y, w, w * 1.15), fill=(244, 196, 34)); d.rectangle(R(x + 3, y + 3, w - 6, w * 1.15 - 6), outline=(28, 26, 24), width=3 * K); c = x + w / 2; d.polygon([(c * K, (y + 9) * K), ((x + w - 12) * K, (y + w * .7) * K), ((x + 12) * K, (y + w * .7) * K)], fill=(28, 26, 24)); d.polygon([(a * K, b * K) for a, b in ((c + 5, y + 22), (c - 9, y + w * .46), (c - 1, y + w * .46), (c - 5, y + w * .64), (c + 9, y + w * .4), (c + 1, y + w * .4))], fill=(244, 196, 34)); t(c, y + w * .76, "감전주의", w * .24, (28, 26, 24), "BlackHanSans-Regular.ttf")
    for ox in (0, 252):  # 앞문 두 짝
        louver(ox + 66, 34, 120, 5); louver(ox + 66, 470, 120, 4); e.rectangle(R(ox + 22, 118, 208, 334), outline=150, width=4 * K); d.rectangle(R(ox + 22, 118, 208, 334), outline=(158, 159, 147), width=2 * K)
    warn(92, 150, 78); d.rectangle(R(318, 152, 122, 62), fill=(232, 232, 224), outline=(60, 62, 60), width=2 * K); t(379, 157, "솔바람 배전 12-7", 15, (30, 60, 120)); t(379, 178, "고장 신고는", 12, (50, 50, 50)); t(379, 194, "동네 전기사업소", 13, (50, 50, 50))
    louver(508 + 40, 30, 180, 6); louver(508 + 284, 30, 180, 6); warn(508 + 60, 140, 66); x = 508 + 300  # 뒤쪽. 붙였다 뜯긴 전단지 자국
    d.rectangle(R(x, 138, 150, 42), fill=(226, 226, 218), outline=(178, 40, 36), width=3 * K); t(x + 75, 146, "광고물 부착금지", 19, (178, 40, 36), "BlackHanSans-Regular.ttf")
    def flyer(x, y, w, h, bg, lines, torn):
        P = [(x, y), (x + w, y)] + ([(x + w, y + h * .5)] + [(x + w - w * i / 7, y + h * g.uniform(.45, .8)) for i in range(1, 7)] + [(x, y + h * .6)] if torn else [(x + w, y + h), (x, y + h)]); d.polygon([(a * K, b * K) for a, b in P], fill=bg)
        for i, (s, k, c) in enumerate(lines): t(x + w / 2, y + 5 + sum(q[1] for q in lines[:i]) * 1.25, s, k, c, "BlackHanSans-Regular.ttf")
    flyer(508 + 176, 232, 84, 108, (238, 226, 120), [("원룸", 25, (190, 36, 30)), ("월세", 25, (190, 36, 30)), ("풀옵션", 18, (40, 50, 110))], 0); flyer(508 + 66, 250, 80, 104, (236, 236, 230), [("과외", 27, (30, 60, 130)), ("수학", 24, (30, 60, 130))], 1); flyer(508 + 352, 214, 78, 96, (210, 226, 236), [("강아지를", 17, (40, 40, 40)), ("찾습니다", 17, (40, 40, 40))], 1); flyer(150, 262, 74, 92, (240, 170, 90), [("용달", 27, (255, 255, 255)), ("이사", 27, (255, 255, 255))], 1)
    louver(50, 575, 130, 7)
    for _ in range(26): x, y = g.choice((g.uniform(20, 480), g.uniform(528, 980))), g.uniform(190, 440); w = g.uniform(14, 44); d.rectangle(R(x, y, w, 7), fill=(196, 190, 166))  # 테이프 자국
    im = im.resize((N, N), Image.LANCZOS); h = (np.asarray(hm.resize((N, N), Image.LANCZOS), float) - 128) / 22; c = np.asarray(im, float); c *= (1 + .012 * f.noise(1) + .035 * f.noise(40) + .03 * f.noise(12))[..., None]; Y, X = np.mgrid[0:N, 0:N]
    run = ss(f.noise(2.4, 46), 1.1, 3); c = mix(c, c * np.array([.74, .66, .54]), .8 * run); low = np.zeros((N, N)); low[:533] = ss(Y[:533], 400, 533); low[540:1073 if N > 1073 else N, :232] = ss(Y[540:, :232], 900, 1024); c = mix(c, np.array([98., 90, 78]), .62 * ss(low + .25 * f.noise(16), .35, 1.2)); chip = ss(f.noise(4) + 1.1 * low, 2.95, 3.2); c = mix(c, np.array([122., 72, 44]), chip); h -= 1.2 * chip
    b = np.ones((N - 780, N, 3)) * np.array([140., 137, 130]); b *= (1 + .05 * f.noise(1.4) + .07 * f.noise(20))[780:, :, None]; c[780:, 240:756] = b[:, 240:756]; c[780:, 760:] = np.array([112., 114, 114]) * (1 + .05 * f.noise(2) + .1 * ss(f.noise(8), 1, 2))[780:, 760:, None]
    save(c, "PowerBox_BC"); normal(h + .12 * f.noise(1.5), "PowerBox_N", .8)
for n in sys.argv[1:] or ("paver", "trash", "shrub", "manhole", "pin", "powerbox"): globals()[n]()
