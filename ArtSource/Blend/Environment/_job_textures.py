# 설거지 알바를 하는 폐주방의 때 낀 타일 벽, 바닥, 살림, 접시와 접시에 묻은 때를 그리는 스크립트
import math, random, json
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
ROOT = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"; ENV = ROOT + "Assets/05. Art/Models/Environment/"; JUA = ROOT + "Assets/08. Fonts/BMJUA_ttf.ttf"
rng = np.random.default_rng(11); R = random.Random(11)
def noise(w, h, *oct):  # (칸 수, 세기) 얼룩의 합. 대략 -0.5~0.5
    o = np.zeros((h, w), np.float32)
    for k, a in oct: g = Image.fromarray(rng.random((max(2, k * h // w) + 2, k + 2), np.float32)); o += (np.asarray(g.resize((w, h), Image.BICUBIC)) - .5) * a
    return o
def mix(a, c, m): m = np.clip(m, 0, 1)[..., None]; return a * (1 - m) + np.array(c, np.float32) * m
def save(a, n): Image.fromarray(np.clip(a, 0, 255).astype("uint8")).save(ENV + n)
def streaks(w, h, n, lo, hi, top=(0, .6)):  # 위에서 흘러내린 물때
    im = Image.new("L", (w, h)); d = ImageDraw.Draw(im)
    for _ in range(n):
        x, y, L, t = R.uniform(0, w), h * R.uniform(*top), h * R.uniform(lo, hi), R.uniform(2, 9)
        for i in range(24): q = i / 24; d.line([(x + math.sin(q * 5) * 2, y + L * q), (x + math.sin((q + .05) * 5) * 2, y + L * (q + .05))], int(150 * (1 - q)), max(1, int(t * (1 - q * .6))))
    return np.asarray(im.filter(ImageFilter.GaussianBlur(3)), np.float32) / 255
def tiles(a, px, x0, y0, x1, y1, joint, chip=0):  # 타일마다 색을 조금 바꾸고 줄눈을 긋는다
    im = Image.fromarray(np.clip(a, 0, 255).astype("uint8")); d = ImageDraw.Draw(im, "RGBA"); nx, ny = math.ceil((x1 - x0) / px), math.ceil((y1 - y0) / px)
    for i in range(nx):
        for j in range(ny):
            x, y = x0 + i * px, y0 + j * px; v = R.gauss(0, 7); d.rectangle([x, y, x + px, y + px], (255, 255, 240, int(v * 2)) if v > 0 else (30, 40, 30, int(-v * 2.4)))
            if R.random() < chip * 1.5:
                p = [(x + R.uniform(0, px), y)]; [p.append((p[-1][0] + R.uniform(-9, 9), y + px * k / 5)) for k in range(1, 6)]; d.line(p, (60, 62, 50, 200), 2)
            d.line([(x + 3, y + 3), (x + px - 3, y + 3)], (255, 255, 245, 46), 2)
    for i in range(nx + 1): d.line([(x0 + i * px, y0), (x0 + i * px, y1)], joint, 4)
    for j in range(ny + 1): d.line([(x0, y0 + j * px), (x1, y0 + j * px)], joint, 4)
    return np.asarray(im, np.float32)

def wall():  # 3.6 x 2.45m. 아래 1.6m는 타일, 위는 곰팡이 핀 페인트
    w, h = 2048, 1394; s = w / 3.6; cut = int(h - 1.6 * s); y = np.linspace(0, 1, h)[:, None]
    a = np.ones((h, w, 3), np.float32) * (126, 140, 118); a[cut:] = (186, 192, 170); a = tiles(a, s * .1, 0, cut, w, h, (78, 76, 58, 235), .03)
    n = noise(w, h, (4, 1), (11, .8), (37, .5), (150, .3)); a = mix(a, (74, 70, 48), (n - .25) * 1.1)
    a = mix(a, (46, 50, 34), np.clip((y - .72) * 2.2, 0, 1) * (.55 + n * .7)); a = mix(a, (34, 42, 32), np.clip((.22 - y) * 4, 0, 1) * (.5 + n * 1.3))
    a = mix(a, (88, 62, 34), streaks(w, h, 70, .1, .6) * .75); a = mix(a, (38, 40, 30), streaks(w, h, 50, .2, .7, (0, .2)) * .6)
    p = noise(w, h, (16, 1), (60, .8)); m = (p[:cut] > .52); a[:cut][m] = a[:cut][m] * .3 + np.array((150, 146, 130)) * .7  # 벗겨진 페인트
    im = Image.fromarray(np.clip(a, 0, 255).astype("uint8")); d = ImageDraw.Draw(im, "RGBA"); d.rectangle([0, cut - 7, w, cut + 7], (92, 88, 66, 255)); d.line([(0, cut - 7), (w, cut - 7)], (150, 148, 120, 180), 2)
    im.save(ENV + "T_Job_Wall_BC.png")
def floor():  # 3.6 x 3.2m
    w, h = 1536, 1365; s = w / 3.6; a = tiles(np.ones((h, w, 3), np.float32) * (98, 104, 92), s * .15, 0, 0, w, h, (40, 40, 32, 255), .04)
    n = noise(w, h, (3, 1), (9, .8), (40, .5), (200, .3)); a = mix(a, (44, 42, 30), .25 + n * 1.1); X, Y = np.meshgrid(np.arange(w) / w - .5, np.arange(h) / h - .5)
    a = mix(a, (30, 31, 24), np.clip(np.maximum(abs(X), abs(Y)) * 5 - 1.7, 0, 1) * .8); a = mix(a, (64, 40, 24), (noise(w, h, (7, 1), (25, .7)) - .42) * 2.5); save(a, "T_Job_Floor_BC.png")

N = 2048; A = Image.new("RGB", (N, N), (70, 70, 62)); RECT = {}
def put(k, x, y, a): im = a if isinstance(a, Image.Image) else Image.fromarray(np.clip(a, 0, 255).astype("uint8")); RECT[k] = (x, y, im.width, im.height); A.paste(im, (x, y))
def flat(w, h, c, k=.12): return np.ones((h, w, 3), np.float32) * c * (1 + noise(w, h, (4, k), (20, k * .6), (90, k * .4)))[..., None]
def metal(w, h, c, rust, line=.07):
    a = flat(w, h, c); a *= 1 + (np.repeat(rng.random((h, 1), np.float32), w, 1) - .5)[..., None] * line; n = noise(w, h, (5, 1), (18, .8), (70, .5)); a = mix(a, (104, 62, 32), (n - .5 + rust) * 2.4); return mix(a, (52, 50, 38), streaks(w, h, int(w / 14), .1, .5, (0, .8)) * .5)
def atlas():
    c = flat(1024, 900, (104, 106, 92)); n = noise(1024, 900, (4, 1), (13, .8), (50, .5)); c = mix(c, (52, 48, 34), (n - .1) * 1.5); put("ceil", 0, 0, mix(c, (28, 32, 24), (n - .5) * 3))
    put("steel", 1024, 0, metal(512, 512, (146, 150, 146), .02)); put("steelD", 1536, 0, metal(512, 512, (92, 95, 92), .1)); put("rust", 1024, 512, metal(384, 384, (96, 74, 54), .4))
    d_ = metal(440, 1000, (94, 112, 98), .08, .02); im = Image.fromarray(np.clip(d_, 0, 255).astype("uint8")); d = ImageDraw.Draw(im, "RGBA")
    for q in range(5): d.rectangle([26 + q, 560 + q, 414 - q, 960 - q], outline=(50, 60, 50, 90)); d.rectangle([26 + q, 40 + q, 414 - q, 470 - q], outline=(40, 46, 40, 120))
    for _ in range(40): x, y = R.uniform(20, 420), R.uniform(480, 800); d.line([(x, y), (x + R.uniform(-34, 34), y + R.uniform(30, 110))], (54, 58, 48, R.randint(60, 170)), R.randint(1, 3))
    put("door", 0, 920, im)
    g = flat(320, 400, (150, 158, 140), .2); g = mix(g, (70, 72, 52), noise(320, 400, (5, 1), (20, .8)) * 1.3 + .1); im = Image.fromarray(np.clip(g, 0, 255).astype("uint8")); d = ImageDraw.Draw(im, "RGBA")  # 철망 유리
    for i in range(0, 760, 26): d.line([(i, 0), (i - 400, 400)], (40, 42, 36, 200), 2); d.line([(i - 400, 0), (i, 400)], (40, 42, 36, 200), 2)
    put("glass", 460, 920, im)
    w, h = 560, 784; p = flat(w, h, (196, 180, 138), .25); p = mix(p, (92, 68, 38), noise(w, h, (3, 1), (11, .8), (60, .4)) * 1.2 + .05); ink = Image.new("L", (w, h)); d = ImageDraw.Draw(ink); f = lambda s: ImageFont.truetype(ROOT + "ArtSource/Fonts/Dokdo-Regular.ttf", s)  # 피로 휘갈겨 쓴 듯한 수칙
    d.text((280, 130), "주방 수칙", 255, f(176), "mm", stroke_width=3); rows = ("접시는 깨끗이", "말없이 닦을 것", "뒤돌아보지 말 것")
    for i, t in enumerate(rows): d.text((280, 330 + i * 140), t, 255, f(104 if i < 2 else 90), "mm", stroke_width=2)
    a_ = np.asarray(ink); drip = ImageDraw.Draw(ink)
    for _ in range(26):  # 글씨 아래 끝에서 흘러내린 자국
        x = R.randrange(60, 500); ys = np.nonzero(a_[:, x] > 200)[0]
        if len(ys): y = int(R.choice(ys)); L = R.uniform(24, 110); e = R.uniform(2, 4.5); drip.line([(x, y), (x, y + L)], 235, int(e)); drip.ellipse([x - e, y + L - e, x + e, y + L + e * 1.6], fill=245)
    m = np.asarray(ink.filter(ImageFilter.GaussianBlur(.8)), np.float32) / 255 * np.clip(1.15 - np.clip(noise(w, h, (50, 1), (160, .9)) - .22, 0, 1) * 2.2, 0, 1); p = mix(p, (104, 12, 10), m * .95); p = mix(p, (58, 40, 22), streaks(w, h, 14, .2, .6) * .45); put("poster", 1400, 1240, p)
    for i, (k, c, r) in enumerate((("black", (18, 18, 16), 0), ("rubber", (38, 36, 32), 0), ("pipe", (110, 100, 74), 0), ("wood", (92, 70, 48), 0), ("white", (190, 188, 172), 0), ("red", (140, 48, 36), 0), ("yellow", (206, 172, 66), 0), ("green", (70, 104, 66), 0), ("blue", (62, 86, 108), 0), ("brass", (134, 112, 66), 0), ("cloth", (128, 124, 106), 0), ("water", (38, 46, 38), 0))): put(k, 1120 + i % 6 * 150, 920 + i // 6 * 150, flat(140, 140, c, .35))
    m = Image.new("RGB", (256, 256), (16, 16, 14)); d = ImageDraw.Draw(m); [d.rectangle([20, 24 + i * 30, 236, 36 + i * 30], (64, 64, 56)) for i in range(7)]; put("grate", 1120, 1240, m)
    A.save(ENV + "T_Job_Atlas_BC.png"); json.dump(RECT, open(ROOT + "ArtSource/Blend/Environment/_job_atlas.json", "w"))

def plate():  # 지름 전체가 그림 한 장
    n = 512; X, Y = np.meshgrid(np.linspace(-1, 1, n), np.linspace(-1, 1, n)); r = np.hypot(X, Y); a = np.ones((n, n, 3), np.float32) * (226, 224, 212); a *= 1 + noise(n, n, (5, .03), (120, .03))[..., None]
    for c, w, al in ((.9, .018, .85), (.84, .007, .7)): a = mix(a, (58, 84, 128), np.clip((w - abs(r - c)) * 90, 0, 1) * al)
    t = np.arctan2(Y, X); a = mix(a, (58, 84, 128), np.clip((.035 - abs(r - .755 - .03 * np.sin(t * 16))) * 60, 0, 1) * (abs(np.sin(t * 8)) > .35) * .55); save(a, "T_Job_Plate_BC.png")
def dirt():  # 2x2칸. 고추장 양념, 카레, 짜장, 국물 자국. 알파가 때의 두께다
    n = 1024; out = np.zeros((n * 2, n * 2, 4), np.float32); X, Y = np.meshgrid(np.linspace(-1, 1, n), np.linspace(-1, 1, n)); r = np.hypot(X, Y)
    for k, (c, c2, lim) in enumerate((((146, 44, 20), (96, 22, 12), .2), ((186, 128, 28), (122, 84, 22), .22), ((48, 30, 20), (28, 18, 14), .24), ((128, 100, 58), (76, 62, 34), .12))):
        b = noise(n, n, (4, 1), (9, .8), (22, .45)); wx, wy = (noise(n, n, (3, 150), (8, 90), (24, 34)) for _ in range(2)); i0 = np.arange(n); u, v = i0[None] * .8 - i0[:, None] * .6 + n * .3 + wx, i0[None] * .6 + i0[:, None] * .8 - n * .2 + wy  # 돌리고 비틀어 격자처럼 곧게 잘린 가장자리를 없앤다
        t_ = lambda q: (n - 1 - abs(q.astype(int) % (2 * n) - (n - 1))).clip(0, n - 1); b = b[t_(v), t_(u)] + noise(n, n, (70, .3), (210, .2)); al = np.clip((b + lim) * 5, 0, 1); a = mix(np.ones((n, n, 3), np.float32) * c, c2, noise(n, n, (8, 1), (40, .8)) + .35)
        ring = np.clip((.05 - abs(r - .58 - b * .12)) * 24, 0, 1) * .8; al = np.maximum(al, ring)
        g = noise(n, n, (34, 1), (80, .8), (180, .4)); m = np.clip((g - .5 + al * .12) * 9, 0, 1) * np.clip(al * 1.6, 0, 1); a = mix(a, [q * .5 for q in c2], m * .75)  # 말라붙어 뭉친 데. 얼룩 안에만 있고 모양이 고르지 않다
        h = noise(n, n, (26, 1), (70, .8)); a = mix(a, [min(255, q * 1.35 + 18) for q in c], np.clip((h - .5) * 7, 0, 1) * .35); al = al * np.clip((.93 - r) * 22, 0, 1)
        y, x = k // 2 * n, k % 2 * n; out[y:y + n, x:x + n, :3] = a; out[y:y + n, x:x + n, 3] = al * 245
    save(out, "T_Job_Dirt_BC.png")
def glass():  # 철망 유리 한 장과, 그 너머를 지나가는 사람 그림자
    im = A.crop((460, 920, 780, 1320)).resize((410, 512), Image.LANCZOS).resize((512, 512)); im.save(ENV + "T_Job_Glass_BC.png"); m = Image.new("L", (512, 512)); d = ImageDraw.Draw(m)
    d.ellipse([206, 70, 306, 200], fill=255); d.rectangle([236, 180, 276, 240], fill=255); d.polygon([(232, 212), (280, 212), (350, 246), (372, 330), (376, 512), (136, 512), (140, 330), (162, 246)], fill=255)
    a = np.zeros((512, 512, 4), np.uint8); a[..., :3] = (6, 8, 7); a[..., 3] = np.asarray(m.filter(ImageFilter.GaussianBlur(16))) * .9; a[:, :8, 3] = a[:, -8:, 3] = 0; Image.fromarray(a).save(ENV + "T_Job_Shadow_BC.png")
if __name__ == "__main__": wall(); floor(); atlas(); plate(); dirt(); glass()
