# 가게 옆 골목의 낡은 콘크리트 바닥(T_Env_AlleyFloor, 1024x4096)과 골목 소품(T_Env_AlleyProps, 1024), 이음매에 번진 시멘트와 흙(T_Env_AlleyEdge, 2048x512) 그림을 그리는 스크립트. 알파는 매끈함이다
# 바닥 그림은 골목 전체(x -4.5~-1.08, z -8.75~8.1)에 한 장을 편다. 위가 큰길 쪽이고 왼쪽이 옆 건물 쪽이다
import os, random, math
from PIL import Image, ImageChops, ImageDraw, ImageFilter
random.seed(23); OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../../Assets/05. Art/Models/Environment/")
W, H = 1024, 4096; PX, PY = W / 3.42, H / 16.85  # 1m당 픽셀. 가로세로가 달라 원은 E()로 그린다
def cloud(size, cell, lo, hi, amp=110):  # 한 칸이 cell(m)인 얼룩
    w, h, mx, my = size; n = Image.effect_noise((max(2, int(w / mx / cell)), max(2, int(h / my / cell))), amp).resize((w, h), Image.BICUBIC); return n.point(lambda v: int(lo + (hi - lo) * max(0, min(1, (v - 50) / 156))))
def mul(im, *ms):
    for m in ms: im = ImageChops.multiply(im, Image.merge("RGB", (m,) * 3))
    return im
def step(m, a, b): return m.point(lambda v: int(255 * max(0, min(1, (v - a) / (b - a)))))
def normal(h, k): f = lambda a, b: ImageChops.subtract(a, b, 1 / k, 128); return Image.merge("RGB", (f(ImageChops.offset(h, 1, 0), ImageChops.offset(h, -1, 0)), f(ImageChops.offset(h, 0, -1), ImageChops.offset(h, 0, 1)), Image.new("L", h.size, 235)))
def over(im, c, m): return Image.composite(Image.new("RGB", im.size, c), im, m)

S = (W, H, PX, PY); C = lambda cell, lo, hi, amp=110: cloud(S, cell, lo, hi, amp)
P = lambda x, z: ((x + 4.5) * PX, (8.1 - z) * PY)
im = mul(Image.new("RGB", (W, H), (150, 145, 134)), C(1.3, 205, 255), C(.35, 222, 255), C(.05, 226, 255)); h = C(.03, 120, 150)
d, g = ImageDraw.Draw(im, "RGBA"), ImageDraw.Draw(h)
joints = [6.1, 3.6, .9, -1.5, -4.1, -6.6]
zs = [8.1] + joints + [-8.75]
for a, b in zip(zs, zs[1:]):  # 판마다 색이 조금 다르다
    v = random.randint(-14, 14); d.rectangle((0, P(0, a)[1], W, P(0, b)[1]), fill=(255, 250, 235, v * 2) if v > 0 else (40, 38, 34, -v * 2))
for x0, x1, z1, z0, c in ((-4.5, -3.5, 5.2, 2.6, (112, 110, 106, 120)), (-2.6, -.9, -.2, -3.2, (176, 170, 156, 110)), (-3.7, -2.7, -5.0, -6.3, (104, 103, 100, 130))):  # 다시 메운 네모 자국
    q = (*P(x0, z1), *P(x1, z0)); d.rectangle(q, fill=c); d.rectangle(q, outline=(58, 55, 50, 190), width=4); g.rectangle(q, outline=80, width=5)
rough = step(C(.9, 0, 255), 110, 200); rl = rough.load()  # 닳아서 잔자갈이 드러난 곳
for _ in range(150000):
    x, y = random.randrange(W), random.randrange(H)
    if random.random() * 255 > rl[x, y] * .8: continue
    r = random.choice((1.2, 1.5, 1.8, 2.2, 2.8, 3.4)); f = r * random.uniform(.6, 1) * PY / PX; k = random.choice((0, 14, 26, 38, -22, -34)); w = random.randint(-7, 7); q = (x - r, y - f, x + r, y + f)
    d.ellipse(q, fill=(146 + k + w, 141 + k, 130 + k - w, 175)); g.ellipse(q, fill=150 + random.randint(-14, 22))
gr = Image.effect_noise((W, H), 46); im = mul(im, gr.point(lambda v: max(0, min(255, 214 + (v - 128) // 2)))); h = ImageChops.add(h, gr.point(lambda v: v // 8), 1, -16)
ln = Image.new("L", (W, H)); q = ImageDraw.Draw(ln)
for z in joints:  # 판 이음매. 곧지만 가장자리가 조금 뜯겼다
    y = P(0, z)[1]; pts = [(x, y + random.uniform(-3, 3)) for x in range(0, W + 25, 24)]; q.line(pts, fill=235, width=7)
    for _ in range(16): x = random.randint(0, W); r = random.randint(5, 17); q.ellipse((x - r, y - r * .6, x + r, y + r * .6), fill=random.randint(130, 220))
def crack(x, z, ang, n, w=4):
    a, b = P(x, z)
    for k in range(n):
        ang += random.uniform(-.55, .55) * .7; e, f = a + math.cos(ang) * 17, b + math.sin(ang) * 14; q.line((a, b, e, f), fill=random.randint(150, 235), width=max(1, w - k * w // n)); a, b = e, f
        if random.random() < .07 and w > 2: crack((a / PX) - 4.5, 8.1 - b / PY, ang + random.choice((-1, 1)) * .9, n // 2, w - 1)
for a in ((-4.3, 7.4, .5, 60), (-1.4, 5.2, 2.6, 60), (-3.9, 2.2, .2, 50), (-2.0, 1.6, 1.8, 60), (-4.2, -2.0, .6, 60), (-1.5, -4.4, 2.8, 50), (-3.2, -6.8, .9, 40)): crack(*a)
im = over(im, (54, 51, 45), ln.filter(ImageFilter.GaussianBlur(.8))); h = ImageChops.subtract(h, ln.filter(ImageFilter.GaussianBlur(1.5)).point(lambda v: v // 3))
trk = Image.new("L", (W, H)); t = ImageDraw.Draw(trk)
for x in (-3.55, -2.15): a = P(x, 0)[0]; t.rectangle((a - 62, 0, a + 62, H), fill=70)
im = over(im, (86, 82, 74), ImageChops.multiply(trk.filter(ImageFilter.GaussianBlur(40)), C(.8, 60, 255)))
st = Image.new("L", (W, H)); t = ImageDraw.Draw(st)
for _ in range(15): x, z, r = random.uniform(-4.3, -1.5), random.uniform(-8.4, 7.8), random.uniform(.08, .3); a, b = P(x, z); t.ellipse((a - r * PX, b - r * PY, a + r * PX, b + r * PY), fill=random.randint(60, 150))
im = over(im, (60, 56, 48), ImageChops.multiply(st.filter(ImageFilter.GaussianBlur(16)), C(.12, 90, 255)))
ed = Image.new("L", (W, H), 255); ImageDraw.Draw(ed).rectangle((70, 0, W - 84, H), fill=0); ed = ImageChops.multiply(ed.filter(ImageFilter.GaussianBlur(28)), C(.25, 60, 255))
im = over(im, (66, 62, 50), ed.point(lambda v: int(v * .7))); ms = ImageChops.multiply(step(ed, 90, 170), step(C(.5, 0, 255), 120, 170)); ms = ImageChops.lighter(ms, ImageChops.multiply(ln, step(C(.6, 0, 255), 165, 200)).filter(ImageFilter.GaussianBlur(5))); im = over(im, (82, 98, 52), ms.point(lambda v: int(v * .45)))  # 벽 밑과 틈의 이끼
gl = Image.new("L", (W, H), 0); a, b = P(-2.75, 2.2); rx, ry = .33 * PX, .33 * PY; d, g = ImageDraw.Draw(im), ImageDraw.Draw(h); t = ImageDraw.Draw(gl)  # 맨홀
d.ellipse((a - rx * 1.16, b - ry * 1.16, a + rx * 1.16, b + ry * 1.16), fill=(112, 108, 100)); d.ellipse((a - rx, b - ry, a + rx, b + ry), fill=(70, 69, 67), outline=(38, 37, 35), width=5); t.ellipse((a - rx, b - ry, a + rx, b + ry), fill=60)
for i in range(-5, 6):
    for j in range(-5, 6):
        if i * i + j * j < 22: u, v = a + i * rx * .19, b + j * ry * .19; d.rectangle((u - 6, v - 4, u + 6, v + 4), fill=(98, 96, 92)); g.rectangle((u - 6, v - 4, u + 6, v + 4), fill=215)
x0, y0 = P(-4.18, .35); x1, y1 = P(-3.68, -.05); d.rectangle((x0 - 14, y0 - 11, x1 + 14, y1 + 11), fill=(118, 114, 104)); d.rectangle((x0, y0, x1, y1), fill=(20, 19, 18)); g.rectangle((x0, y0, x1, y1), fill=40)  # 빗물받이
for k in range(11): u = x0 + (x1 - x0) * k / 10; d.rectangle((u - 4, y0, u + 4, y1), fill=(84, 82, 78)); g.rectangle((u - 4, y0, u + 4, y1), fill=170)
d.rectangle((x0, (y0 + y1) / 2 - 4, x1, (y0 + y1) / 2 + 4), fill=(84, 82, 78))
im = mul(im, C(2.2, 224, 255)); im.putalpha(ImageChops.add(C(.6, 26, 62), gl)); im.save(OUT + "T_Env_AlleyFloor_BC.png"); normal(h.filter(ImageFilter.GaussianBlur(1)), 1.5).save(OUT + "T_Env_AlleyFloor_N.png")

N = 1024; S = (N, N, N, N); C = lambda c, lo, hi, amp=110: cloud(S, c / N, lo, hi, amp)
im = Image.new("RGB", (N, N), (128, 124, 116)); h = Image.new("L", (N, N), 128); a = Image.new("L", (N, N), 60)
def put(x, y, w, hh, im2, h2=None, sm=60): im.paste(im2.crop((x, y, x + w, y + hh)), (x, y)); a.paste(sm, (x, y, x + w, y + hh)); h2 and h.paste(h2.crop((x, y, x + w, y + hh)), (x, y))
green = mul(Image.new("RGB", (N, N), (74, 122, 66)), C(240, 226, 255), C(30, 240, 255), cloud((N, N, N, N * 6), .01, 240, 255)); q = ImageDraw.Draw(green, "RGBA")
for _ in range(70): x, y, l = random.randint(0, 511), random.randint(150, 500), random.randint(8, 70); q.line((x, y, x + l, y + random.randint(-7, 7)), fill=(150, 182, 138, random.randint(30, 90)), width=random.choice((1, 1, 2)))
drip = Image.new("L", (N, N)); q = ImageDraw.Draw(drip)
for _ in range(34):
    x, l, w = random.randint(6, 505), random.randint(60, 330), random.randint(2, 8)
    for y in range(l): q.line((x, y, x + w, y), fill=int(120 * (1 - y / l)))
grad = Image.linear_gradient("L").resize((N, 512)); low = Image.new("L", (N, N)); low.paste(grad.point(lambda v: int(max(0, v - 130) / 125 * 200)), (0, 0)); green = over(green, (52, 50, 36), ImageChops.multiply(ImageChops.lighter(drip.filter(ImageFilter.GaussianBlur(2)), low), C(18, 90, 255))); put(0, 0, 512, 512, green, None, 118)
lid = mul(Image.new("RGB", (N, N), (80, 130, 71)), C(160, 224, 255), C(24, 238, 255)); lid = over(lid, (112, 110, 88), step(C(70, 0, 255), 120, 260).point(lambda v: int(v * .5))); put(512, 0, 512, 256, lid, None, 105)
brick = mul(Image.new("RGB", (N, N), (184, 96, 70)), C(60, 205, 255), C(6, 205, 255)); brick = over(brick, (188, 180, 166), step(C(44, 0, 255), 172, 230).point(lambda v: int(v * .25))); put(512, 256, 256, 256, brick, C(5, 100, 156), 20)
for i, (c, sm) in enumerate((((206, 118, 34), 110), ((30, 30, 31), 70), ((232, 234, 226), 90), ((24, 30, 22), 20), ((112, 114, 114), 120), ((70, 92, 38), 20), ((96, 112, 50), 20), ((44, 46, 48), 110))): x, y = 768 + i % 4 * 64, 256 + i // 4 * 64; put(x, y, 64, 64, mul(Image.new("RGB", (N, N), c), C(12, 225, 255)), None, sm)
card = mul(Image.new("RGB", (N, N), (178, 138, 92)), C(50, 226, 255), cloud((N, N, N, N * 8), .012, 236, 255)); put(768, 384, 128, 128, card, None, 20)
conc = mul(Image.new("RGB", (N, N), (158, 154, 145)), C(40, 205, 255), C(5, 222, 255)); put(896, 384, 128, 128, conc, C(5, 112, 144), 30)
def crumple(k):  # 비닐 주름. 뾰족한 능선이 이리저리 지나간다
    o = Image.new("L", (N, N))
    for c, w in ((90, 1.0), (44, .6), (22, .35)): n = C(c, 0, 255, 120); o = ImageChops.add(o, n.point(lambda v: int(max(0, 1 - abs(v - 128) / 42) * 150 * w)))
    return o.filter(ImageFilter.GaussianBlur(k))
for x, c, lo, sm in ((0, (222, 224, 220), .84, 150), (512, (46, 47, 50), .55, 175)):
    r = crumple(1.6); m = r.point(lambda v: int(255 * (lo + (1 - lo) * min(1, v / 150)))); put(x, 512, 512, 512, mul(Image.new("RGB", (N, N), c), m, C(120, 225, 255)), r, sm)
im.putalpha(a); im.save(OUT + "T_Env_AlleyProps_BC.png"); normal(h, 1.3).save(OUT + "T_Env_AlleyProps_N.png")

W2, H2 = 2048, 512; S = (W2, H2, W2 / 3.34, H2 / 1.3); C = lambda c, lo, hi, amp=110: cloud(S, c, lo, hi, amp)  # 아래가 골목, 위가 보도블록이나 뒷마당 쪽. 이음매는 아래에서 45%
def band(pts):  # 아래에서 잰 높이(0~1)마다의 세기
    o = Image.new("L", (1, H2))
    for y in range(H2):
        t = 1 - y / H2
        for (a, u), (b, v) in zip(pts, pts[1:]):
            if a <= t <= b: o.putpixel((0, y), int(u + (v - u) * (t - a) / (b - a)))
    return o.resize((W2, H2))
gr = Image.effect_noise((W2, H2), 60).point(lambda v: max(0, min(255, 222 + (v - 128) // 2))); nz = lambda *l: ImageChops.add(C(l[0], 0, 150), C(l[1], 0, 105))
cem = step(ImageChops.add(nz(.3, .012), band([(0, 0), (.2, 0), (.42, 105), (.5, 130), (.6, 60), (.8, 0), (1, 0)])), 172, 262); cem = ImageChops.multiply(cem, band([(0, 0), (.16, 0), (.4, 215), (.62, 205), (.85, 0), (1, 0)]))
dirt = ImageChops.multiply(step(nz(.4, .025), 70, 190), band([(0, 0), (.12, 20), (.4, 150), (.47, 215), (.62, 130), (.92, 0), (1, 0)]))
im = mul(Image.new("RGB", (W2, H2), (66, 61, 50)), C(.1, 210, 255)); im = Image.composite(mul(Image.new("RGB", (W2, H2), (138, 133, 122)), C(.2, 215, 255), C(.03, 222, 255), gr), im, step(cem, 0, 90))
a = ImageChops.lighter(cem, dirt); im.putalpha(a.filter(ImageFilter.GaussianBlur(.8))); im.save(OUT + "T_Env_AlleyEdge_BC.png")
