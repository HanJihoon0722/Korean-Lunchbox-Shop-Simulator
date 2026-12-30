# 지상 변압기, 가스 계량기, 자판기, 음료 상자, 휴지통, 신호등 불빛 그림을 한 장(T_Env_StreetGear)에 모으고 빛나는 곳은 따로(_E) 그리는 스크립트
import json, math, random
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
R = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"; S = 2048; OUT = R + "Assets/05. Art/Models/Environment/T_Env_StreetGear_"
JUA, BH, DH = (R + p for p in ("Assets/08. Fonts/BMJUA_ttf.ttf", "ArtSource/Fonts/BlackHanSans-Regular.ttf", "ArtSource/Fonts/DoHyeon-Regular.ttf"))
rng = np.random.default_rng(4); r = random.Random(4); CELLS = []
def F(p, n): return ImageFont.truetype(p, n)
def put(d, x, y, t, f, n, c, big=9999, anchor="mm"):
    while d.textlength(t, font=F(f, n)) > big: n -= 1
    d.text((x, y), t, font=F(f, n), fill=c, anchor=anchor)
def cell(k, a, e=None): CELLS.append((k, a.convert("RGB"), e))
def cloud(w, h, *oct):  # 여러 굵기의 얼룩을 더한다. 값은 -.5~.5쯤이다
    o = np.zeros((h, w), np.float32)
    for q, amp in oct: g = Image.fromarray(rng.random((max(2, h // q + 2), max(2, w // q + 2)), np.float32)); o += (np.asarray(g.resize((w, h), Image.BICUBIC)) - .5) * amp
    return o
def mix(a, c, m): a = np.asarray(a, np.float32); m = np.clip(m, 0, 1)[..., None]; return Image.fromarray((a * (1 - m) + np.array(c, np.float32) * m).clip(0, 255).astype("uint8"))
def base(w, h, c, k=1.0): n = 1 + cloud(w, h, (90, .16 * k), (22, .08 * k), (3, .05 * k)); return Image.fromarray((np.ones((h, w, 3), np.float32) * c * n[..., None]).clip(0, 255).astype("uint8"))
def dirt(a, c=(92, 82, 66), low=.5, edge=.25, drip=.3):  # 밑과 가장자리에 때가 앉고, 위에서 물 자국이 흐른다
    w, h = a.size; y = np.linspace(0, 1, h)[:, None]; x = np.linspace(-1, 1, w)[None]; n = cloud(w, h, (60, 1.1), (16, .7), (4, .3))
    a = mix(a, c, (y ** 6) * low * (1 + n * 1.3) + np.abs(x) ** 14 * edge * (1 + n)); s = np.asarray(Image.fromarray(rng.random((1, max(4, w // 5)), np.float32)).resize((w, h), Image.BICUBIC)); return mix(a, c, np.clip(s - .72, 0, 1) * drip * 2 * (.3 + y) * (1 + n))
def scuff(a, c, n, L=(6, 60)):
    d = ImageDraw.Draw(a, "RGBA"); w, h = a.size
    for _ in range(n): x, y, t, l = r.uniform(0, w), r.uniform(h * .1, h), r.uniform(-.5, .5) + r.choice((0, 1.57)), r.uniform(*L); d.line((x, y, x + math.cos(t) * l, y + math.sin(t) * l), fill=(*c, r.randint(30, 130)), width=r.choice((1, 1, 2)))
    return a
def rust(a, spots, c=(112, 62, 34)):
    w, h = a.size; m = np.zeros((h, w), np.float32); Y, X = np.mgrid[0:h, 0:w]; n = cloud(w, h, (18, 1.0), (6, .8))
    for x, y, q in spots: m += np.clip(1.15 - np.hypot(X - x, (Y - y) * .6) / q + n, 0, 1) * (np.hypot(X - x, (Y - y) * .6) < q * 2)
    return mix(a, c, m * .85)
def bevel(d, b, up, dn, w=4): x0, y0, x1, y1 = b; d.line((x0, y1, x0, y0, x1, y0), fill=up, width=w); d.line((x0, y1, x1, y1, x1, y0), fill=dn, width=w)

# 지상 변압기. 초록 철판 문 두 짝
G = (48, 92, 66)
def louver(d, x0, x1, y0, n, h=15):
    for i in range(n): y = y0 + i * h; d.rectangle((x0, y, x1, y + h * .5), fill=(18, 34, 25)); d.line((x0, y + h * .5 + 1, x1, y + h * .5 + 1), fill=(88, 138, 106), width=3)
def trans(w, h, front):
    a = base(w, h, G); d = ImageDraw.Draw(a)
    if front:
        c = w // 2
        for x0, x1 in ((22, c - 7), (c + 7, w - 22)):
            d.rectangle((x0 - 5, 22, x1 + 5, h - 26), fill=(24, 46, 33)); a.paste(base(x1 - x0, h - 58, (54, 100, 72)), (x0, 30)); d = ImageDraw.Draw(a); bevel(d, (x0, 30, x1, h - 30), (92, 144, 110), (28, 54, 40), 5); bevel(d, (x0 + 30, 66, x1 - 30, h - 210), (34, 64, 47), (82, 130, 100), 5); louver(d, x0 + 42, x1 - 42, h - 176, 8)
        d.rounded_rectangle((c + 26, 330, c + 62, 440), 8, fill=(30, 34, 32), outline=(120, 126, 122), width=3); d.rounded_rectangle((c + 36, 350, c + 52, 420), 6, fill=(150, 154, 150))
        x = 84; d.polygon([(x + 110, 112), (x + 214, 292), (x + 6, 292)], fill=(244, 200, 36), outline=(24, 24, 24), width=9); d.polygon([(x + 122, 158), (x + 88, 222), (x + 108, 222), (x + 96, 272), (x + 136, 204), (x + 114, 204)], fill=(24, 24, 24))
        d.rectangle((x + 2, 306, x + 218, 380), fill=(206, 34, 36)); put(d, x + 110, 343, "고압 위험", BH, 54, (255, 255, 250), 200); d.rectangle((x + 2, 384, x + 218, 420), fill=(246, 244, 236)); put(d, x + 110, 402, "손대지 마십시오", DH, 27, (30, 30, 30), 204)
        x = c + 96; d.rectangle((x, 116, x + 196, 226), fill=(238, 238, 230), outline=(40, 60, 48), width=3); put(d, x + 98, 146, "지상 변압기", DH, 34, (24, 60, 40), 180); put(d, x + 98, 196, "솔바람 12호", BH, 40, (30, 30, 34), 180)
        d.rectangle((x + 20, 262, x + 176, 330), fill=(250, 214, 60)); put(d, x + 98, 284, "앞에 물건을", DH, 26, (30, 30, 30)); put(d, x + 98, 312, "두지 마십시오", DH, 26, (30, 30, 30))
        d.polygon([(x + 30, 380), (x + 128, 374), (x + 132, 470), (x + 86, 482), (x + 34, 474)], fill=(206, 200, 182)); d.line((x + 48, 400, x + 112, 397), fill=(120, 116, 106), width=4); d.line((x + 48, 418, x + 100, 415), fill=(120, 116, 106), width=4)  # 뜯긴 전단지
    else: bevel(d, (26, 30, w - 26, h - 34), (84, 132, 102), (28, 54, 40), 5); louver(d, 70, w - 70, 96, 9); louver(d, 70, w - 70, h - 250, 10)
    a = rust(a, [(r.uniform(0, w), h - r.uniform(4, 40), r.uniform(12, 34)) for _ in range(9)] + ([(w // 2, h - 60, 26), (30, 40, 16)] if front else [(40, 40, 18)])); return scuff(dirt(a), (150, 176, 158), 50)
cell("trF", trans(760, 900, True).resize((640, 758), Image.LANCZOS)); cell("trS", trans(480, 900, False).resize((404, 758), Image.LANCZOS)); cell("trT", scuff(dirt(base(260, 170, (44, 84, 62)), low=.2), (120, 150, 130), 30)); a = base(300, 90, (150, 146, 138), 1.6); cell("pad", dirt(a, low=.5))

# 가스 계량기 앞면. 숫자창, 형식 이름, 흐름 화살표
a = base(400, 460, (206, 204, 194), .5); d = ImageDraw.Draw(a); d.rounded_rectangle((44, 40, 356, 196), 14, fill=(236, 236, 230), outline=(120, 120, 114), width=4); d.rounded_rectangle((66, 62, 334, 128), 8, fill=(22, 22, 24), outline=(90, 90, 90), width=3)
for i, t in enumerate("01482637"): x = 74 + i * 32; d.rectangle((x, 70, x + 27, 120), fill=(176, 30, 32) if i > 4 else (44, 44, 48)); put(d, x + 14, 95, t, DH, 44, (246, 246, 240))
put(d, 300, 148, "세제곱미터", DH, 18, (40, 40, 44)); put(d, 128, 148, "가스 사용량", DH, 22, (40, 40, 44)); d.ellipse((300, 160, 326, 186), outline=(40, 40, 44), width=3); d.line((313, 173, 320, 164), fill=(200, 30, 30), width=3); [d.line((66 + i * 5, 162, 66 + i * 5, 186), fill=(30, 30, 30), width=r.choice((1, 2, 3))) for i in range(34)]
d.polygon([(150, 226), (228, 226), (228, 212), (258, 237), (228, 262), (228, 248), (150, 248)], fill=(200, 40, 40)); put(d, 200, 296, "별마루계기", BH, 44, (52, 62, 96)); put(d, 200, 336, "가정용 가스 계량기", DH, 26, (70, 70, 74)); d.rectangle((96, 366, 304, 420), fill=(248, 214, 62)); put(d, 200, 393, "검침일 매달 15일", DH, 28, (30, 30, 30), 196)
cell("meterF", scuff(dirt(a, low=.5, drip=.5), (120, 116, 106), 26)); cell("meterS", scuff(dirt(base(200, 460, (198, 196, 186), .6), low=.5, drip=.6), (120, 116, 106), 14))

# 자판기. 생성한 앞면에서 음료 세 줄을 잘라 폭을 줄이고, 실제 상표와 닮은 병은 무늬를 바꾼다
v = Image.open(R + "ArtSource/VARCO/StreetVending/vend.png").convert("RGB").resize((864, 1536)); d = ImageDraw.Draw(v); x0, y0, x1, y1 = 724, 364, 796, 428; b = v.crop((x0, y0, x1, y1)); q = np.asarray(b, np.float32); lum = q.max(-1, keepdims=True) / 255; m = np.zeros((y1 - y0, x1 - x0, 1), np.float32) + 1; o = np.array((240, 150, 40), np.float32) * (.35 + .65 * lum); yy = np.mgrid[0:y1 - y0, 0:x1 - x0][0]; o[(yy // 10) % 3 == 0] = np.array((250, 236, 200)) * (.4 + .6 * lum[(yy // 10) % 3 == 0]); v.paste(Image.fromarray(o.clip(0, 255).astype("uint8")), (x0, y0))
w2 = 864 - 246; a = Image.new("RGB", (w2, 1536))
for y0, y1, c in ((0, 770, 156), (770, 975, 74), (975, 1536, 156)): a.paste(v.crop((0, y0, c, y1)), (0, y0)); a.paste(v.crop((c + 246, y0, 864, y1)), (c, y0))  # 음료 세 칸을 뺀다. 동전 투입구가 잘리지 않게 그 줄은 다른 데서 자른다
d = ImageDraw.Draw(a); d.rounded_rectangle((26, 978, 430, 1094), 14, fill=(250, 246, 232)); put(d, 228, 1022, "시원한 음료", BH, 74, (196, 26, 30), 380); put(d, 228, 1072, "캔 800원  병 1,200원", DH, 32, (40, 40, 44), 380)
a = a.resize((480, 1193), Image.LANCZOS); e = np.zeros((1193, 480, 3), np.float32); q = np.asarray(a, np.float32); k = 1193 / 1536; t0, t1, u0, u1 = int(28 * k), int(752 * k), int(48 * 480 / w2), int((w2 - 48) * 480 / w2); e[t0:t1, u0:u1] = q[t0:t1, u0:u1] * .62; e[int(812 * k):int(850 * k), int((606 - 246) * 480 / w2):int((690 - 246) * 480 / w2)] = (200, 20, 16); cell("vend", a, Image.fromarray(e.astype("uint8")))
a = base(300, 700, (176, 26, 28), .8); d = ImageDraw.Draw(a); bevel(d, (14, 14, 285, 685), (214, 60, 58), (104, 14, 16), 4); [d.rectangle((60, 540 + i * 18, 240, 549 + i * 18), fill=(70, 10, 12)) for i in range(6)]; cell("vendS", scuff(dirt(a), (226, 150, 146), 30).resize((220, 513), Image.LANCZOS))

# 음료 상자. 손잡이 구멍과 칸살이 있는 플라스틱
for k, c, t, s in (("Y", (216, 162, 34), "별마루사이다", (190, 40, 36)), ("B", (34, 76, 150), "옹달샘음료", (240, 240, 232))):
    dk, lt = tuple(int(q * .55) for q in c), tuple(min(255, int(q * 1.25)) for q in c)
    for n, w in (("L", 520), ("S", 380)):
        a = base(w, 330, c, .7); d = ImageDraw.Draw(a); d.rectangle((0, 0, w, 20), fill=lt); d.rectangle((0, 20, w, 27), fill=dk); d.rectangle((0, 306, w, 330), fill=dk)
        for i in range(w // 47 + 1): x = i * 47; d.rectangle((x - 5, 27, x + 5, 306), fill=lt); d.line((x + 6, 27, x + 6, 306), fill=dk, width=4)
        d.rounded_rectangle((w / 2 - 74, 40, w / 2 + 74, 92), 18, fill=(20, 18, 16), outline=lt, width=6); d.rounded_rectangle((w / 2 - w * .4, 128, w / 2 + w * .4, 236), 10, fill=c, outline=lt, width=5); put(d, w / 2, 182, t, BH, 84, s, w * .72)
        for q in range(1, 4): y = 250 + q * 14; d.line((20, y, w - 20, y), fill=dk, width=3)
        cell("crate%s%s" % (k, n), scuff(dirt(a, low=.6), tuple(min(255, q + 60) for q in c), 46, (6, 40)).resize((w * 4 // 5, 264), Image.LANCZOS))

# 휴지통. 햇볕에 바랜 플라스틱에 긁힌 자국, 물때, 흙먼지
for k, c in (("Blue", (58, 112, 146)), ("Cream", (206, 194, 164))):
    w, h = 760, 330; a = base(w, h, c, 1.1); a = mix(a, tuple(min(255, int(q * 1.22 + 14)) for q in c), np.clip(cloud(w, h, (130, 1.6), (40, .5)), 0, 1) * .8); d = ImageDraw.Draw(a, "RGBA")
    for y in (56, 68, 246, 258): d.line((0, y, w, y), fill=(*[int(q * .6) for q in c], 150), width=5); d.line((0, y + 5, w, y + 5), fill=(*[min(255, int(q * 1.3)) for q in c], 130), width=3)
    if k == "Blue": d.rectangle((440, 96, 610, 202), fill=(238, 236, 226, 255)); put(d, 525, 130, "일반 쓰레기", BH, 34, (40, 40, 44), 156); put(d, 525, 172, "음식물 금지", DH, 28, (200, 36, 36), 156)
    a = a.convert("RGB"); a = dirt(a, (100, 90, 72), .5, 0, .5); m = np.asarray(a).astype(np.float32); f = np.linspace(0, 1, 60)[None, :, None]; m[:, -60:] = m[:, -60:] * (1 - f) + m[:, :60] * f; cell("bin" + k, scuff(Image.fromarray(m.astype("uint8")), tuple(min(255, q + 50) for q in c), 110, (8, 90)))
    a = base(300, 300, c, 1.2); d = ImageDraw.Draw(a, "RGBA"); [d.ellipse((150 - q, 150 - q, 150 + q, 150 + q), outline=(*[int(v * f_) for v in c], 150), width=4) for q, f_ in ((132, .6), (127, 1.25), (92, .65), (87, 1.2))]; a = mix(a.convert("RGB"), (104, 94, 78), np.clip(cloud(300, 300, (60, 1.2), (12, .7)), 0, 1) * .55); cell("lid" + k, scuff(a, tuple(min(255, q + 50) for q in c), 50, (8, 60)))

# 신호등. 까만 렌즈에 점 불빛. 꺼졌을 때도 점이 희미하게 보인다
def seg(p, a, b): p, a, b = map(np.array, (p, a, b)); t = np.clip(np.dot(p - a, b - a) / max(1e-6, np.dot(b - a, b - a)), 0, 1); return np.hypot(*(p - a - t * (b - a)))
WALK = [((50, 35), (50, 58), 5.5), ((50, 36), (35, 48), 2.4), ((35, 48), (30, 60), 2.4), ((50, 36), (64, 46), 2.4), ((64, 46), (72, 57), 2.4), ((49, 58), (42, 74), 3.2), ((42, 74), (28, 86), 3.2), ((51, 58), (60, 72), 3.2), ((60, 72), (66, 88), 3.2), ((66, 88), (72, 87), 1.5), ((28, 86), (24, 83), 1.5)]
STAND = [((50, 35), (50, 58), 7), ((41, 34), (38, 58), 2.4), ((59, 34), (62, 58), 2.4), ((45, 58), (45, 88), 3.4), ((55, 58), (55, 88), 3.4)]
def lens(shape, c, on, n=176):
    a = Image.new("RGB", (n, n), (15, 16, 18)); e = Image.new("RGB", (n, n)); d, g = ImageDraw.Draw(a), ImageDraw.Draw(e); s = 4.1 if shape != "disc" else 6.2; k = n / 100
    for i in range(int(100 / s)):
        for j in range(int(100 / s) + 1):
            x, y = (i + .5) * s, (j + .5) * s
            if shape == "disc": hit = math.hypot(x - 50, y - 50) < 44
            else: hit = math.hypot(x - 50, y - 22) < 8.4 or any(seg((x, y), p, q) < w for p, q, w in shape)
            if hit:
                q = s * .4; b = (x * k - q * k, y * k - q * k, x * k + q * k, y * k + q * k)
                if on: d.ellipse(b, fill=c); g.ellipse(b, fill=c)
                else: d.ellipse(b, fill=tuple(int(24 + v * .1) for v in c))
    if on: e = Image.blend(e, e.filter(ImageFilter.GaussianBlur(5)), .35); e = Image.fromarray((np.asarray(e, np.float32) * 1.25).clip(0, 255).astype("uint8"))
    return a, (e if on else None)
RED, YEL, GRN = (255, 44, 30), (255, 178, 24), (30, 246, 150)
for k, s, c in (("walk", WALK, GRN), ("stand", STAND, RED), ("carR", "disc", RED), ("carY", "disc", YEL), ("carG", "disc", GRN)):
    for on in (0, 1): a, e = lens(s, c, on); cell(k + ("On" if on else "Off"), a, e)
a = base(200, 200, (30, 31, 33), 1.2); cell("hood", mix(a, (92, 88, 80), np.clip(cloud(200, 200, (40, 1.2), (8, .8)) - .15, 0, 1) * .5))
for k, c in dict(green=G, greenD=(26, 50, 36), steel=(168, 170, 170), dark=(28, 28, 30), yel=(222, 168, 34), cream=(200, 198, 188), brass=(176, 138, 60), red=(196, 36, 36), black=(14, 14, 15), glass=(52, 92, 62), brownG=(86, 48, 26), crateY=(216, 162, 34), crateB=(34, 76, 150), blueP=(58, 112, 146), creamP=(206, 194, 164)).items(): cell(k, base(40, 40, c, .5))

im, em, rects = Image.new("RGB", (S, S), (90, 90, 90)), Image.new("RGB", (S, S)), {}
sky = np.zeros(S // 2, np.int32); P = 5  # 지금까지 쌓인 높이. 큰 것부터 가장 낮은 자리에 넣는다
for k, a, e in sorted(CELLS, key=lambda q: -q[1].size[1] * 3 - q[1].size[0]):
    w, h = a.size[0] + 2 * P, a.size[1] + 2 * P; n = (w + 1) // 2; y, i = min((int(sky[i:i + n].max()), i) for i in range(0, len(sky) - n + 1, 2)); x = i * 2; assert y + h <= S, (k, y + h); sky[i:i + n] = y + h
    im.paste(a.resize((w, h)), (x, y)); im.paste(a, (x + P, y + P)); rects[k] = [x + P, y + P, *a.size]
    if e: em.paste(e, (x + P, y + P))
print("높이", sky.max(), len(rects)); im.save(OUT + "BC.png"); em.save(OUT + "E.png"); json.dump(rects, open(R + "ArtSource/Blend/Environment/_street_gear_atlas.json", "w"))
