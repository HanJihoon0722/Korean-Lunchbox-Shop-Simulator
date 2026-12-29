# 주소판, CCTV 안내판, 전봇대 띠와 전단지, 초록발 킥보드와 자전거, 빌라 벽돌판을 한 장에 모아 그리는 스크립트
import json, math, random
from PIL import Image, ImageDraw, ImageFont, ImageFilter
R = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"; S = 2048
JUA, BH, DH = (R + p for p in ("Assets/08. Fonts/BMJUA_ttf.ttf", "ArtSource/Fonts/BlackHanSans-Regular.ttf", "ArtSource/Fonts/DoHyeon-Regular.ttf"))
im = Image.new("RGB", (S, S), (128, 128, 128)); rects = {}; X = [0, 0, 0]; rng = random.Random(3)
def cell(k, a, pad=6):  # 왼쪽 위부터 차곡차곡 붙인다. 밉맵이 번지지 않게 가장자리를 늘린다
    w, h = a.size
    if X[0] + w + 2 * pad > S: X[0] = 0; X[1] += X[2]; X[2] = 0
    x, y = X[0] + pad, X[1] + pad; assert y + h + pad <= S, k
    im.paste(a.resize((w + 2 * pad, h + 2 * pad)), (x - pad, y - pad)); im.paste(a, (x, y)); rects[k] = [x, y, w, h]; X[0] += w + 2 * pad; X[2] = max(X[2], h + 2 * pad)
def new(w, h, c): a = Image.new("RGB", (w, h), c); return a, ImageDraw.Draw(a)
def put(d, x, y, t, f, n, c, big=9999, anchor="mm"):
    F = ImageFont.truetype(f, n)
    while d.textlength(t, font=F) > big and n > 8: n -= 1; F = ImageFont.truetype(f, n)
    d.text((x, y), t, font=F, fill=c, anchor=anchor)
def noise(a, k, blur=0, seed=1):
    r = random.Random(seed); n = Image.effect_noise(a.size, 100).convert("L"); n = n.filter(ImageFilter.GaussianBlur(blur)) if blur else n
    lo, hi = n.getextrema(); n = n.point(lambda v: int((v - lo) * 255 / max(1, hi - lo))); p, q = a.load(), n.load()
    for y in range(a.size[1]):
        for x in range(a.size[0]): f = 1 + (q[x, y] / 255 - .5) * k; p[x, y] = tuple(max(0, min(255, int(v * f))) for v in p[x, y])
    return a
LIME, LIMED, INK, WHITE, BLUE = (78, 178, 88), (40, 112, 60), (34, 36, 38), (244, 244, 240), (24, 78, 162)
# 빌라 벽. 거친 화강암, 매끈한 화강암, 자주 타일, 남색 타일, 대리석
def rough(seed):
    a, d = new(300, 250, (176, 170, 160)); r = random.Random(seed)
    for _ in range(260):
        x, y, s = r.uniform(0, 300), r.uniform(0, 250), r.uniform(8, 46); v = r.randint(-17, 17); p = [(x + s * r.uniform(.5, 1) * math.cos(q * 1.05), y + s * r.uniform(.4, .8) * math.sin(q * 1.05)) for q in range(6)]; d.polygon(p, fill=(172 + v, 166 + v, 156 + v))
    a = noise(a.filter(ImageFilter.GaussianBlur(2.2)), .3, 1, seed); d = ImageDraw.Draw(a); d.rectangle((0, 0, 299, 249), outline=(120, 116, 110), width=5); d.line((6, 6, 292, 6), fill=(206, 201, 192), width=4); d.line((6, 6, 6, 242), fill=(200, 195, 186), width=3); return a
def slab(w, h, c, k=.16, seed=1, joint=.7, n=(1, 1)):
    a = noise(noise(new(w, h, c)[0], k, 0, seed), k * .8, 14, seed + 1); d = ImageDraw.Draw(a); j = tuple(int(v * joint) for v in c)
    for i in range(n[0] + 1): d.line((i * (w - 1) / n[0], 0, i * (w - 1) / n[0], h), fill=j, width=4)
    for i in range(n[1] + 1): d.line((0, i * (h - 1) / n[1], w, i * (h - 1) / n[1]), fill=j, width=4)
    return a
cell("rough0", rough(1)); cell("rough1", rough(2)); cell("rough2", rough(5)); cell("granite", slab(256, 250, (196, 188, 176), .22, 3)); cell("burg", slab(256, 250, (104, 46, 50), .16, 5, .55, (2, 2))); cell("navy", slab(256, 250, (42, 48, 76), .16, 7, .5, (2, 2))); cell("dark", slab(200, 250, (46, 42, 42), .2, 9, .8))
cell("ceil", slab(250, 250, (208, 206, 198), .05, 11, .86, (2, 2))); a = noise(noise(new(500, 250, (134, 134, 130))[0], .2, 0, 4), .3, 22, 6); d = ImageDraw.Draw(a); [d.ellipse((x - s, y - s * .6, x + s, y + s * .6), fill=(120, 120, 116)) for x, y, s in ((380, 90, 20),)]; cell("floor", a.filter(ImageFilter.GaussianBlur(1.2)))
cell("red", noise(noise(new(250, 250, (132, 58, 46))[0], .2, 0, 8), .3, 16, 9)); cell("tilein", slab(250, 250, (188, 176, 156), .1, 13, .72, (4, 4)))
# 주소판(건물번호판). 위가 뾰족한 집 모양은 모델이 자른다
for i, (road, n) in enumerate([("솔바람길", "10"), ("솔바람길", "12"), ("솔바람길", "14"), ("솔바람길", "16"), ("솔바람길", "8"), ("솔바람길", "7"), ("솔바람길", "9"), ("솔바람길", "11"), ("솔바람길 9번안길", "3")]):
    a, d = new(210, 220, BLUE); d.line([(4, 215), (4, 62), (105, 6), (205, 62), (205, 215), (4, 215)], fill=WHITE, width=5); put(d, 105, 78, road, DH, 34, WHITE, 176); d.line((28, 104, 182, 104), fill=(170, 196, 232), width=2); put(d, 105, 155, n, BH, 84, WHITE, 180); cell("addr%d" % i, a)
for i, (t, e, r) in enumerate([("솔바람길", "Solbaram-gil", "1 → 58"), ("별마루로", "Byeolmaru-ro", "1 → 204")]):
    a, d = new(480, 120, BLUE); d.rectangle((3, 3, 476, 116), outline=WHITE, width=4); put(d, 175, 48, t, DH, 62, WHITE, 300); put(d, 175, 95, e, DH, 24, WHITE); put(d, 400, 58, r, DH, 32, WHITE, 120); cell("road%d" % i, a)
# CCTV 안내. 매의눈은 지어낸 경비 회사다
def hawk(d, x, y, s, c, bg):  # 매 눈
    d.polygon([(x - 1.25 * s, y - .1 * s), (x - .2 * s, y - .72 * s), (x + 1.2 * s, y - .5 * s), (x + .7 * s, y + .45 * s), (x - .3 * s, y + .5 * s)], fill=c); d.ellipse((x - .42 * s, y - .5 * s, x + .5 * s, y + .42 * s), fill=bg); d.ellipse((x - .18 * s, y - .28 * s, x + .24 * s, y + .14 * s), fill=c); d.line((x - 1.35 * s, y - .42 * s, x + 1.3 * s, y - .78 * s), fill=c, width=max(2, int(s * .2)))
a, d = new(220, 300, (18, 40, 92)); d.rounded_rectangle((5, 5, 214, 294), 18, outline=(240, 184, 40), width=5); hawk(d, 108, 86, 54, (240, 184, 40), (18, 40, 92)); put(d, 110, 165, "매의눈", BH, 56, WHITE, 190); put(d, 110, 212, "출동 경비 구역", DH, 30, (240, 184, 40), 190); put(d, 110, 256, "24시간 CCTV 녹화 중", DH, 24, WHITE, 190); cell("hawk", a)
a, d = new(300, 170, (246, 206, 40)); d.rectangle((0, 0, 299, 46), fill=INK); put(d, 150, 24, "매의눈 안심 구역", DH, 30, (246, 206, 40), 270); d.rounded_rectangle((22, 78, 82, 112), 6, fill=INK); d.polygon([(82, 88), (102, 78), (102, 112), (82, 102)], fill=INK); put(d, 200, 96, "CCTV", BH, 56, INK, 180); put(d, 150, 146, "녹화 중입니다", DH, 28, INK); cell("cctv", a)
for i, bg in enumerate(((250, 246, 236), (246, 218, 52))):
    a, d = new(330, 190, bg); F = ImageFont.truetype(BH, 52); w1 = d.textlength("외부차량", font=F); d.text((16, 26), "외부차량", font=F, fill=INK); d.text((16, 84), "주차금지", font=F, fill=(206, 34, 38)); d.rectangle((12, 146, 318, 182), fill=(206, 34, 38)); put(d, 165, 164, "매의눈 CCTV 녹화 중", DH, 26, WHITE, 290); d.ellipse((236, 34, 316, 114), outline=(206, 34, 38), width=12); d.line((250, 50, 302, 100), fill=(206, 34, 38), width=12); d.rectangle((0, 0, 329, 189), outline=(150, 140, 120), width=3); cell("nopark%d" % i, a)
# 전봇대 띠(가로로 이어진다)와 전단지
a, d = new(512, 200, (30, 30, 32)); [d.polygon([(x, 200), (x + 64, 200), (x + 192, 0), (x + 128, 0)], fill=(226, 176, 36)) for x in range(-256, 512, 128)]; a = noise(a, .12, 0, 3); d = ImageDraw.Draw(a); [d.line((x, y, x + rng.randint(-8, 8), y + rng.randint(4, 24)), fill=(120, 112, 92), width=2) for x, y in ((rng.randint(0, 511), rng.randint(0, 180)) for _ in range(26))]; cell("wrap", a, 0)
for i, (t, s, c, bg) in enumerate([("원룸", "풀옵션 바로 입주", (30, 90, 180), (250, 250, 244)), ("이삿짐", "용달 포장 이사", (200, 40, 40), (252, 236, 120)), ("강아지를", "찾습니다", (40, 40, 40), (250, 248, 240)), ("과외", "수학 중고등 1:1", (24, 120, 70), (232, 246, 230))]):
    a, d = new(150, 210, bg); put(d, 75, 50, t, BH, 48, c, 136); put(d, 75, 100, s, DH, 26, INK, 138)
    if i == 2: d.ellipse((42, 118, 108, 180), fill=(190, 140, 90)); d.ellipse((56, 138, 66, 148), fill=INK); d.ellipse((86, 138, 96, 148), fill=INK); d.ellipse((68, 152, 84, 164), fill=INK); d.polygon([(42, 130), (30, 170), (52, 160)], fill=(130, 90, 56)); d.polygon([(108, 130), (120, 170), (98, 160)], fill=(130, 90, 56))
    else: [d.line((k * 25, 150, k * 25, 209), fill=(170, 170, 166), width=1) for k in range(1, 6)]; put(d, 75, 134, "전화 환영", DH, 20, INK); d.line((0, 150, 149, 150), fill=(170, 170, 166), width=1)
    cell("flyer%d" % i, a)
# 초록발. 발바닥 무늬
def foot(d, x, y, s, c): d.ellipse((x - .55 * s, y - .25 * s, x + .55 * s, y + .8 * s), fill=c); [d.ellipse((x + q * s - r * s, y - e * s - r * s, x + q * s + r * s, y - e * s + r * s), fill=c) for q, e, r in ((-.55, .42, .2), (-.18, .66, .2), (.22, .64, .18), (.56, .4, .16))]
a, d = new(150, 420, LIME); foot(d, 75, 66, 40, WHITE); [put(d, 75, 170 + k * 76, t, JUA, 78, WHITE) for k, t in enumerate("초록발")]; cell("stem", a)
a, d = new(420, 130, LIME); foot(d, 66, 58, 38, WHITE); put(d, 250, 66, "초록발", JUA, 90, WHITE, 280); cell("logo", a)
a, d = new(420, 130, (40, 42, 44)); [d.line((x, 0, x - 60, 130), fill=(52, 54, 56), width=6) for x in range(0, 500, 26)]; d.rounded_rectangle((8, 8, 411, 121), 16, outline=LIME, width=4); put(d, 210, 66, "초록발", JUA, 66, LIME, 300); cell("deck", a)
a, d = new(150, 150, WHITE); [d.rectangle((15 + x * 8, 15 + y * 8, 22 + x * 8, 22 + y * 8), fill=INK) for x in range(15) for y in range(15) if rng.random() < .5]
for x, y in ((15, 15), (95, 15), (15, 95)): d.rectangle((x, y, x + 40, y + 40), fill=INK); d.rectangle((x + 6, y + 6, x + 34, y + 34), fill=WHITE); d.rectangle((x + 13, y + 13, x + 27, y + 27), fill=INK)
cell("qr", a)
a, d = new(430, 150, WHITE); [d.rectangle((0, y, 429, y + 6), fill=(232, 228, 216)) for y in range(0, 150, 24)]; put(d, 215, 76, "모란빌", BH, 104, (74, 34, 40), 380); cell("villa", a)
a, d = new(200, 260, (52, 54, 58)); d.rounded_rectangle((8, 8, 191, 251), 12, fill=(34, 35, 38), outline=(110, 112, 116), width=3); d.rectangle((26, 22, 174, 62), fill=(88, 196, 220)); put(d, 100, 42, "세대 호출", DH, 26, (12, 40, 52))
for k, t in enumerate("123456789*0#"): x, y = 50 + k % 3 * 50, 92 + k // 3 * 44; d.rounded_rectangle((x - 20, y - 17, x + 20, y + 17), 6, fill=(196, 198, 200)); put(d, x, y, t, DH, 28, INK)
cell("keypad", a)
a, d = new(330, 260, (172, 176, 180))
for r in range(3):
    for c in range(3): x, y = 8 + c * 106, 8 + r * 83; d.rectangle((x, y, x + 100, y + 76), fill=(206, 209, 212), outline=(120, 124, 128), width=3); d.rectangle((x + 16, y + 14, x + 84, y + 22), fill=(60, 62, 66)); put(d, x + 50, y + 50, "%d0%d" % (r + 2, c + 1), DH, 26, INK)
cell("mail", a)
a, d = new(260, 170, (236, 234, 226)); put(d, 130, 40, "주차 안내", BH, 38, (30, 70, 140)); [put(d, 130, 82 + k * 32, t, DH, 24, INK, 240) for k, t in enumerate(("입주민 전용 주차장", "앞뒤로 한 칸씩 대기", "전조등을 꺼 주십시오"))]; cell("notice", a)
# 밝은 등과 단색
PAL = dict(lime=LIME, limed=LIMED, ink=INK, white=WHITE, grey=(120, 124, 128), light=(190, 194, 198), steel=(206, 208, 210), red=(196, 40, 40), yel=(232, 178, 36), org=(232, 116, 36), blue=BLUE, cream=(226, 218, 200), brown=(96, 66, 48), black=(18, 18, 20), lens=(26, 30, 44), lamp=(255, 246, 220), stone=(178, 172, 162), rubber=(26, 26, 28), bronze=(70, 56, 44), alum=(166, 170, 174))
for k, c in PAL.items(): cell(k, Image.new("RGB", (36, 36), c), 8)
im.save(R + "Assets/05. Art/Models/Environment/T_Env_StreetProps_BC.png"); json.dump(rects, open(R + "ArtSource/Blend/Environment/_street_props_atlas.json", "w")); print(len(rects), "끝", X[1] + X[2])
