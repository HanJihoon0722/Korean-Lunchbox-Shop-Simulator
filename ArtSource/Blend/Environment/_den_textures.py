# 골목 안 화투방(섯다 치는 곳)의 노란 장판, 꽃무늬 벽지, 살림살이 그림을 그리는 스크립트
import math, random, sys, json
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
ROOT = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"; ENV = ROOT + "Assets/05. Art/Models/Environment/"; F = ROOT + "ArtSource/Fonts/"
JUA = ROOT + "Assets/08. Fonts/BMJUA_ttf.ttf"; BRUSH = F + "NanumBrushScript-Regular.ttf"
rng = np.random.default_rng(5); R = random.Random(5)
def font(p, s): return ImageFont.truetype(p, s)
def noise(n, *oct):  # 이어 붙여도 티가 안 나는 얼룩
    o = np.zeros((n, n), np.float32)
    for k, a in oct:
        g = rng.random((k, k), np.float32); g = np.pad(g, 2, "wrap"); im = Image.fromarray(g).resize((int(n * (k + 4) / k),) * 2, Image.BICUBIC); s = int(n * 2 / k); o += (np.asarray(im)[s:s + n, s:s + n] - .5) * a
    return o
def tint(base, n, k=1.0): return Image.fromarray(np.clip(np.asarray(base, np.float32) * (1 + n[..., None] * k), 0, 255).astype("uint8"))

def floor():  # 1024 = 1.8m. 장판지 네 장을 겹쳐 바른 이음이 보인다
    n = 1024; a = np.ones((n, n, 3), np.float32) * (228, 186, 88); a[..., 2] += noise(n, (6, 12)); im = tint(a, noise(n, (4, .05), (11, .04), (40, .03), (256, .03)))
    d = ImageDraw.Draw(im, "RGBA")
    for q in (0, n // 2):
        for w, al in ((9, 26), (4, 60)): d.line([(q, 0), (q, n)], (120, 74, 20, al), w); d.line([(0, q), (n, q)], (120, 74, 20, al), w)
        d.line([(q + 6, 0), (q + 6, n)], (255, 226, 150, 60), 3); d.line([(0, q + 6), (n, q + 6)], (255, 226, 150, 60), 3)
    for _ in range(16): x, y = R.random() * n, R.random() * n; a = R.random() * 6.3; L = R.uniform(12, 70); d.line([(x, y), (x + math.cos(a) * L, y + math.sin(a) * L)], (130, 84, 28, 34), 2)
    im.save(ENV + "T_Den_Floor_BC.png")

def wall():  # 1024 = 1.6m
    n = 1024; a = np.ones((n, n, 3), np.float32) * (226, 214, 184); im = tint(a, noise(n, (3, .09), (9, .06), (128, .03))); d = ImageDraw.Draw(im, "RGBA")
    for i in range(4):
        x = i * 256 + 128; d.line([(x - 100, 0), (x - 100, n)], (184, 166, 126, 90), 5); d.line([(x + 100, 0), (x + 100, n)], (184, 166, 126, 90), 5)
        for j in range(4):
            y = j * 256 + (128 if i % 2 else 0)
            for yy in (y, y + n):
                for k in range(5): t = k * 1.257 + i; d.ellipse([x + math.cos(t) * 24 - 19, yy + math.sin(t) * 24 - 19, x + math.cos(t) * 24 + 19, yy + math.sin(t) * 24 + 19], (196, 128, 112, 150))
                d.ellipse([x - 11, yy - 11, x + 11, yy + 11], (214, 170, 90, 200))
                for s in (-1, 1): d.polygon([(x + s * 30, yy + 34), (x + s * 74, yy + 22), (x + s * 88, yy + 58), (x + s * 48, yy + 62)], (132, 146, 100, 140)); d.line([(x, yy + 30), (x + s * 56, yy + 46)], (120, 132, 92, 150), 4)
                d.line([(x, yy + 30), (x, yy + 112)], (120, 132, 92, 130), 4)
    im.save(ENV + "T_Den_Wall_BC.png")

N = 2048; A = Image.new("RGB", (N, N), (90, 80, 70)); D = ImageDraw.Draw(A, "RGBA"); RECT = {}
def cell(k, x, y, w, h): RECT[k] = (x, y, w, h); return Image.new("RGB", (w, h))
def put(k, im): x, y, w, h = RECT[k]; A.paste(im, (x, y))
def grainy(w, h, c, k=.06): b = np.ones((h, w, 3), np.float32) * c; m = noise(1024, (5, k * 1.6), (200, k)); return tint(b, np.asarray(Image.fromarray(m).resize((w, h))))

def flower(d, x, y, r, c, core, n=5):
    for i in range(n): t = i * 2 * math.pi / n - 1.57; d.ellipse([x + math.cos(t) * r * .6 - r * .45, y + math.sin(t) * r * .6 - r * .45, x + math.cos(t) * r * .6 + r * .45, y + math.sin(t) * r * .6 + r * .45], c)
    d.ellipse([x - r * .28, y - r * .28, x + r * .28, y + r * .28], core)

def atlas():
    # 천장 무늬 도배지
    cell("ceil", 0, 0, 512, 512); im = grainy(512, 512, (206, 194, 160), .04); d = ImageDraw.Draw(im, "RGBA")
    for i in range(4):
        for j in range(4): x, y = i * 128, j * 128; d.rectangle([x + 3, y + 3, x + 125, y + 125], outline=(160, 140, 100, 170), width=3); d.rectangle([x + 16, y + 16, x + 112, y + 112], outline=(176, 156, 116, 130), width=2); flower(d, x + 64, y + 64, 26, (176, 150, 104, 120), (150, 124, 84, 150), 8)
    put("ceil", im)
    # 초록 모포. 테두리에 흰 줄 두 개
    cell("blanket", 512, 0, 768, 512); im = grainy(768, 512, (44, 92, 52), .16); d = ImageDraw.Draw(im, "RGBA"); px = np.asarray(im).astype(np.int16); px = px + rng.integers(-9, 10, px.shape[:2])[..., None]; im = Image.fromarray(np.clip(px, 0, 255).astype("uint8")); d = ImageDraw.Draw(im, "RGBA")
    for q, w in ((26, 9), (44, 4)): d.rectangle([q, q, 767 - q, 511 - q], outline=(206, 206, 180, 190), width=w)
    put("blanket", im)
    # 방석 두 가지
    for k, x, c, e in (("cushR", 1280, (164, 34, 44), (232, 190, 80)), ("cushB", 1664, (36, 66, 118), (222, 200, 150))):
        cell(k, x, 0, 384, 384); im = grainy(384, 384, c, .09); d = ImageDraw.Draw(im, "RGBA"); d.rounded_rectangle([18, 18, 365, 365], 26, outline=(*e, 220), width=6); flower(d, 192, 192, 92, (238, 222, 196, 235), (*e, 255), 6); [flower(d, a, b, 34, (*e, 220), (*c, 255)) for a in (72, 312) for b in (72, 312)]; put(k, im)
    # 은행에서 나눠 주는 큰 숫자 달력. 2026년 3월이고 새싹은행은 지어낸 은행이다
    k = 3; cell("cal", 0, 512, 440, 640); im = Image.new("RGB", (440 * k, 640 * k), (250, 248, 240)); d = ImageDraw.Draw(im); RED, BLUE, INK = (214, 36, 34), (46, 40, 128), (24, 22, 24); BHS = F + "BlackHanSans-Regular.ttf"; MJ = "C:/Windows/Fonts/malgunbd.ttf"
    T = lambda x, y, t, f, n, c, an="mm": d.text((x * k, y * k), t, font=font(f, int(n * k)), fill=c, anchor=an)
    T(220, 60, "3", BHS, 104, RED); T(150, 104, "2026", BHS, 17, INK); T(292, 104, "병오년", JUA, 15, INK)
    for x0, m, first, n in ((24, "2", 0, 28), (306, "4", 3, 30)):
        d.rounded_rectangle((x0 * k, 22 * k, (x0 + 110) * k, 96 * k), 8 * k, outline=INK, width=k); T(x0 + 55, 14, m, BHS, 16, RED)
        for i in range(n): q = first + i; T(x0 + 12 + q % 7 * 14.4, 32 + q // 7 * 13, str(i + 1), JUA, 9, RED if q % 7 == 0 else BLUE if q % 7 == 6 else INK)
    d.rounded_rectangle((20 * k, 118 * k, 420 * k, 150 * k), 8 * k, outline=INK, width=2 * k)
    for i, t in enumerate("日月火水木金土"): T(48.5 + i * 57.1, 133, t, MJ, 23, RED if i == 0 else BLUE if i == 6 else INK)
    note = {1: "삼일절", 2: "대체휴일", 5: "경칩", 14: "월급날", 20: "춘분", 25: "조합 모임"}; d.rounded_rectangle((20 * k, 154 * k, 420 * k, 524 * k), 8 * k, outline=INK, width=2 * k)
    for i in range(1, 7): d.line(((20 + i * 57.1) * k, 154 * k, (20 + i * 57.1) * k, 524 * k), fill=(150, 146, 140), width=k)
    for i in range(1, 5): d.line((20 * k, (154 + i * 74) * k, 420 * k, (154 + i * 74) * k), fill=(110, 106, 100), width=k)
    for n in range(1, 32):
        q = n - 1; x, y = 48.5 + q % 7 * 57.1, 154 + q // 7 * 74; c = RED if q % 7 == 0 or n == 2 else BLUE if q % 7 == 6 else INK; T(x, y + 27, str(n), BHS, 38, c); l = "음 1.%d" % (n + 12) if n < 19 else "음 2.%d" % (n - 18); T(x, y + 58, note.get(n, l), JUA, 11, c if n in note else (110, 106, 100))
    d.ellipse((190 * k, 379 * k, 250 * k, 425 * k), outline=(214, 36, 34), width=3 * k)  # 누가 쳐 둔 동그라미
    T(220, 544, "\"텃밭처럼 가꾸는 우리 동네 살림\"", BRUSH, 24, (70, 60, 50)); g = (44, 128, 66)
    for sx in (-1, 1): d.ellipse(((54 + sx * 13 - 13) * k, 570 * k, (54 + sx * 13 + 13) * k, 590 * k), fill=g)
    d.rectangle((52 * k, 584 * k, 56 * k, 612 * k), fill=g); T(240, 584, "별마루 새싹은행", BHS, 42, g); T(240, 618, "별마루로 204, 시장 입구 신호등 앞", JUA, 17, INK); put("cal", im.resize((440, 640), Image.LANCZOS))
    # 밍크 이불 무늬. 큰 모란과 잎을 겹쳐 그린다
    def peony(d, x, y, r, c, a0=0):
        for q, n in ((1, 9), (.76, 8), (.52, 6), (.3, 5)):
            for i in range(n):
                t = a0 + i * 2 * math.pi / n + q * 2; X, Y = x + math.cos(t) * r * q * .62, y + math.sin(t) * r * q * .62; e = r * .42 * (.55 + q * .5); v = 1.28 - q * .42; col = tuple(min(255, int(z * v)) for z in c); d.ellipse((X - e, Y - e, X + e, Y + e), fill=(*col, 255), outline=tuple(int(z * .62) for z in c), width=2)
        d.ellipse((x - r * .13, y - r * .13, x + r * .13, y + r * .13), fill=(244, 206, 96))
    def leaf(d, x, y, t, L, c): P = [(x + math.cos(t) * u * L - math.sin(t) * math.sin(u * 3.14) * L * s * .28, y + math.sin(t) * u * L + math.cos(t) * math.sin(u * 3.14) * L * s * .28) for s in (1, -1) for u in ([i / 10 for i in range(11)] if s > 0 else [1 - i / 10 for i in range(11)])]; d.polygon(P, fill=(*c, 255)); d.line((x, y, x + math.cos(t) * L * .9, y + math.sin(t) * L * .9), fill=tuple(int(z * .7) for z in c), width=2)
    for key, x0, y0, w, h, c, f, l in (("qR", 448, 512, 512, 512, (142, 26, 40), (226, 96, 116), (76, 112, 66)), ("qB", 448, 1024, 512, 512, (34, 56, 106), (226, 196, 172), (86, 130, 134)), ("qG", 1444, 512, 300, 420, (58, 108, 88), (238, 214, 160), (120, 158, 96))):
        cell(key, x0, y0, w, h); im = grainy(w, h, c, .14); d = ImageDraw.Draw(im, "RGBA"); RR = random.Random(len(key) + x0)
        for i, (u, v, r) in enumerate(((.26, .3, .17), (.74, .62, .19), (.3, .84, .12), (.8, .16, .11))):
            x, y, r = u * w, v * h, r * w * 1.1; [leaf(d, x + math.cos(t) * r * .7, y + math.sin(t) * r * .7, t, r * .95, l) for t in [i + j * 1.05 for j in range(6)]]; peony(d, x, y, r, f if i % 2 == 0 else tuple(min(255, int(z * .8 + 50)) for z in f), i)
        for _ in range(26): x, y, r = RR.random() * w, RR.random() * h, RR.uniform(3, 7); d.ellipse((x - r, y - r, x + r, y + r), fill=(*f, 170))
        n = np.asarray(Image.fromarray(rng.random((h // 2, w // 2), np.float32)).resize((w, h))) - .5; im = Image.fromarray((np.asarray(im, np.float32) * (1 + n[..., None] * .16)).clip(0, 255).astype("uint8")); put(key, im)
    # 옷감. 남색 패딩 천과 밤색 뜨개
    cell("nylon", 0, 1152, 224, 384); im = grainy(224, 384, (44, 56, 96), .16); d = ImageDraw.Draw(im, "RGBA")
    for i in range(8): y = i * 48; d.line((0, y, 224, y), fill=(16, 20, 40, 230), width=4); d.line((0, y + 16, 224, y + 16), fill=(120, 134, 180, 90), width=10); [d.line((x, y, x + R.uniform(-5, 5), y + R.uniform(6, 16)), fill=(18, 24, 48, 130), width=2) for x in range(0, 224, 13)]
    put("nylon", im); cell("knit", 224, 1152, 224, 384); im = grainy(224, 384, (122, 82, 52), .12); d = ImageDraw.Draw(im, "RGBA")
    for x in range(0, 224, 14): d.line((x, 0, x, 384), fill=(64, 40, 24, 170), width=3); [d.line((x + 2, y, x + 7, y + 6, x + 12, y), fill=(172, 124, 84, 130), width=2) for y in range(0, 384, 9)]
    put("knit", im)
    # 녹슨 철문. 안팎이 같다
    cell("door", 1024, 512, 420, 900); im = grainy(420, 900, (74, 104, 92), .12); d = ImageDraw.Draw(im, "RGBA"); [d.rectangle([44, a, 375, b], outline=(40, 62, 54, 220), width=8) for a, b in ((60, 400), (450, 840))]; [d.rectangle([54, a, 365, b], outline=(120, 150, 136, 120), width=3) for a, b in ((70, 390), (460, 830))]
    rust = np.asarray(Image.fromarray(noise(1024, (7, 1), (22, .8), (70, .5))).resize((420, 900))) + np.linspace(-.75, .32, 900)[:, None] ** 3 * 2.2; im.paste(Image.new("RGB", (420, 900), (128, 70, 40)), (0, 0), Image.fromarray(((rust - .34) * 900).clip(0, 225).astype("uint8")))
    ImageDraw.Draw(im, "RGBA").text((210, 210), "관계자외\n출입금지", font=font(F + "DoHyeon-Regular.ttf", 66), fill=(226, 220, 200, 200), anchor="mm", align="center"); put("door", im)
    # 벽시계
    cell("clock", 1744, 512, 300, 300); im = Image.new("RGB", (300, 300), (96, 58, 32)); d = ImageDraw.Draw(im); d.ellipse([8, 8, 291, 291], fill=(240, 234, 216), outline=(60, 34, 18), width=10); [d.text((150 + 108 * math.sin(k * math.pi / 6), 150 - 108 * math.cos(k * math.pi / 6)), str(k), font=font(JUA, 34), fill=(40, 34, 30), anchor="mm") for k in range(1, 13)]; d.line([(150, 150), (98, 112)], fill=(30, 26, 24), width=11); d.line([(150, 150), (166, 56)], fill=(30, 26, 24), width=7); d.ellipse([140, 140, 160, 160], fill=(180, 30, 30)); put("clock", im)
    # 책자 겉장
    cell("book", 1744, 812, 300, 420); im = grainy(300, 420, (196, 164, 104), .1); d = ImageDraw.Draw(im); [d.line([(26, 40 + q * 85), (0, 40 + q * 85)], fill=(120, 30, 30), width=5) for q in range(5)]; d.line([(26, 0), (26, 420)], fill=(120, 30, 30), width=5); d.rectangle([92, 46, 236, 350], fill=(240, 230, 204), outline=(70, 50, 30), width=4); [d.text((164, 98 + i * 66), c, font=font(BRUSH, 88), fill=(30, 26, 24), anchor="mm") for i, c in enumerate("섯다족보")]; put("book", im)
    # 손글씨 종이
    cell("note", 1444, 932, 300, 300); im = Image.new("RGB", (300, 300), (238, 230, 206)); d = ImageDraw.Draw(im); [d.text((150, 62 + i * 84), t, font=font(BRUSH, 78), fill=(176, 28, 30) if i == 0 else (34, 30, 28), anchor="mm") for i, t in enumerate(("외상 사절", "신발은 벗고", "싸우지 말 것"))]; put("note", im)
    # 지폐. 실제 돈의 그림은 쓰지 않는다
    cell("bill", 1344, 1412, 300, 140); im = grainy(300, 140, (126, 156, 116), .06); d = ImageDraw.Draw(im, "RGBA"); d.rectangle([8, 8, 291, 131], outline=(60, 90, 60, 255), width=4); d.ellipse([190, 24, 270, 116], outline=(60, 90, 60, 255), width=4); flower(d, 230, 70, 32, (90, 124, 84, 255), (180, 190, 140, 255), 6); d.text((96, 70), "1000", font=font(JUA, 58), fill=(44, 72, 48), anchor="mm"); put("bill", im)
    # 나뭇결과 단색
    for k, x, c in (("woodD", 0, (84, 50, 30)), ("woodL", 256, (160, 108, 62))):
        cell(k, x, 1536, 256, 512); g = np.asarray(Image.fromarray(noise(1024, (34, 1))).resize((256, 4096)).crop((0, 0, 256, 512))) * .5; px = np.tile(rng.random(256)[None] - .5, (512, 1)) * .22; put(k, tint(np.ones((512, 256, 3), np.float32) * c, g * .3 + px))
    pal = dict(white=(238, 234, 224), cream=(222, 208, 176), black=(30, 28, 30), steel=(170, 172, 170), gold=(206, 160, 60), red=(180, 36, 36), brown=(92, 58, 34), sky=(112, 168, 190), mint=(134, 184, 160), grey=(120, 118, 114), lamp=(255, 250, 232), conc=(150, 146, 138), rubber=(58, 60, 62), pink=(214, 130, 140), navy=(40, 50, 84), paper=(246, 242, 230))
    for i, (k, c) in enumerate(pal.items()): RECT[k] = (512 + i % 8 * 64, 1920 + i // 8 * 64, 64, 64); D.rectangle([512 + i % 8 * 64, 1920 + i // 8 * 64, 575 + i % 8 * 64, 1983 + i // 8 * 64], fill=c)
    A.save(ENV + "T_Den_Atlas_BC.png"); json.dump(RECT, open(ROOT + "ArtSource/Blend/Environment/_den_atlas.json", "w"))
def tv():  # 뉴스 네 장면. 생성한 그림(ArtSource/VARCO/DenTV)에 자막을 넣고 브라운관 줄무늬를 준다. 방송국 이름은 지어냈다
    o = Image.new("RGB", (1024, 768)); BHS = F + "BlackHanSans-Regular.ttf"
    for i, (a, b, c) in enumerate((("도시락값 다시 들썩", "쌀값과 달걀값 함께 올라", (190, 28, 34)), ("장바구니 물가 비상", "별마루시장 대파 한 단 4천 원", (190, 28, 34)), ("오후부터 비", "내일 나갈 때 우산 챙기십시오", (24, 92, 176)), ("9회 말 끝내기 홈런", "별마루 두더지 5대 4 역전승", (22, 124, 72)))):
        im = Image.open(ROOT + "ArtSource/VARCO/DenTV/tv%d.png" % (i + 1)).convert("RGB").resize((1024, 768), Image.LANCZOS); d = ImageDraw.Draw(im, "RGBA"); d.rectangle((0, 588, 1024, 768), fill=(14, 22, 54, 235)); d.rectangle((0, 588, 1024, 598), fill=c); d.rectangle((40, 618, 214, 744), fill=c); d.text((127, 681), "뉴스", font=font(BHS, 74), fill="white", anchor="mm"); d.text((244, 650), a, font=font(BHS, 72), fill="white", anchor="lm"); d.text((246, 716), b, font=font(BHS, 42), fill=(255, 226, 120), anchor="lm")
        d.text((992, 44), "별마루뉴스", font=font(BHS, 44), fill=(255, 255, 255, 220), anchor="rm"); q = np.asarray(im.resize((512, 384), Image.LANCZOS), np.float32); y = np.arange(384)[:, None, None]; q = q * (1.04 - .16 * (y % 3 == 0)); X = np.linspace(-1, 1, 512)[None, :, None]; Y = np.linspace(-1, 1, 384)[:, None, None]; q = q * (1 - .35 * (X ** 6 + Y ** 6)); q[..., 0] = np.roll(q[..., 0], 1, 1); o.paste(Image.fromarray(q.clip(0, 255).astype("uint8")), (i % 2 * 512, i // 2 * 384))
    o.save(ENV + "T_Den_TV_BC.png"); return o
def ink(im, c, k=1.0):  # 흰 바탕의 선 그림을 잉크 색과 불투명도로 바꾼다
    g = 255 - np.asarray(im.convert("L"), np.float32); a = ((g - 10).clip(0) * 1.15 * k).clip(0, 255); return Image.fromarray(np.dstack([np.full(a.shape, q, np.float32) for q in c] + [a]).astype("uint8"), "RGBA")
def bills():  # 판돈 지폐 네 가지. 색과 짜임은 익숙하게, 인물과 은행은 지어낸 것으로(ArtSource/VARCO/DenBill)
    MJ, SM, V, W, H = F + "NanumMyeongjo-ExtraBold.ttf", F + "SongMyung-Regular.ttf", ROOT + "ArtSource/VARCO/DenBill/", 1024, 512; o = Image.new("RGB", (W * 2, H * 2)); sc = Image.open(V + "scene.jpg"); sw, sh = sc.width // 2, sc.height // 2
    for i, (t, n, c, dk, c2) in enumerate((("천 원", "1000", (150, 182, 222), (38, 56, 110), (196, 178, 220)), ("오천 원", "5000", (236, 178, 142), (116, 50, 32), (240, 214, 150)), ("만 원", "10000", (142, 206, 154), (22, 82, 52), (206, 226, 150)), ("오만 원", "50000", (244, 208, 96), (104, 66, 22), (240, 168, 108)))):
        X, Y = np.meshgrid(np.linspace(0, 1, W), np.linspace(0, 1, H)); paper = np.array([250, 247, 238], np.float32); k = np.clip((X - .10) / .22, 0, 1)[..., None] * .82; m = (.5 + .5 * np.sin(X * 5 + Y * 2.2 + i))[..., None]; a = paper * (1 - k) + (np.array(c) * (1 - m * .55) + np.array(c2) * m * .55) * k
        for q, (f, g, r) in enumerate(((46, 9, .05), (52, -7, .06), (38, 13, .045))): w = np.abs(np.sin((Y + r * np.sin(X * f * .45 + q) + .03 * np.sin(X * 31 + Y * g)) * f * 3.1)); a = a * (1 - (w < .16)[..., None] * .16 * k) + np.array(dk) * (w < .16)[..., None] * .16 * k  # 물결 선 무늬
        im = Image.fromarray(a.clip(0, 255).astype("uint8")).convert("RGBA"); lay = lambda g, xy: im.alpha_composite(g, xy)
        g = sc.crop((i % 2 * sw + 4, i // 2 * sh + 4, (i % 2 + 1) * sw - 4, (i // 2 + 1) * sh - 4)).resize((600, 340), Image.LANCZOS); g = ink(g, dk, .42); f = np.asarray(g).copy(); fx = np.clip(np.minimum(np.linspace(0, 1, 600) / .2, (1 - np.linspace(0, 1, 600)) / .25), 0, 1); fy = np.clip(np.minimum(np.linspace(0, 1, 340) / .12, (1 - np.linspace(0, 1, 340)) / .12), 0, 1); f[..., 3] = f[..., 3] * fx * fy[:, None]; lay(Image.fromarray(f), (190, 110))
        d = ImageDraw.Draw(im, "RGBA"); R0, cx, cy = 176, 800, 262  # 인물 뒤의 원 무늬
        for r in range(0, 72): e = r * math.pi / 36; d.ellipse((cx + 56 * math.cos(e) - 118, cy + 56 * math.sin(e) - 118, cx + 56 * math.cos(e) + 118, cy + 56 * math.sin(e) + 118), outline=(*dk, 60))
        P = Image.open(V + "p%d.jpg" % (i + 1)).resize((452, 452), Image.LANCZOS); g = np.asarray(P.convert("L"), np.float32); M = Image.fromarray(((g < 246) * 255).astype("uint8")); M = M.filter(ImageFilter.MaxFilter(9)).filter(ImageFilter.MinFilter(9)); N = Image.new("L", (454, 454), 0); N.paste(M, (1, 1)); [ImageDraw.floodfill(N, z, 128) for z in ((0, 0), (453, 0))]; body = Image.fromarray(((np.asarray(N)[1:453, 1:453] != 128) * 235).astype("uint8")).filter(ImageFilter.GaussianBlur(1)); face = Image.new("RGBA", P.size, tuple(int(q * .3 + 255 * .7) for q in c) + (0,)); face.putalpha(body); px, py = cx - 226, H - 452; lay(face, (px, py)); lay(ink(P, dk, 1.05), (px, py)); d = ImageDraw.Draw(im, "RGBA")
        for q in range(1, 9): x = 5 if i % 2 else 9; d.rectangle((123 - x, 14 + q * 56, 123 + x, 46 + q * 56), fill=(*dk, 80))  # 은선
        hx, hy = 250, 356; ho = np.zeros((92, 92, 4), np.uint8); yy, xx = np.mgrid[:92, :92]; hh = (xx * 2 + yy * 3 + 24 * np.sin(xx / 7)) / 60; ho[..., :3] = np.stack([188 + 60 * np.sin(hh * 6.28 + q) for q in (0, 1.6, 3.4)], -1); ho[..., 3] = (((xx - 46) ** 2 + (yy - 46) ** 2) < 44 ** 2) * 215; lay(Image.fromarray(ho), (hx - 46, hy - 46)); d = ImageDraw.Draw(im, "RGBA"); d.ellipse((hx - 45, hy - 45, hx + 45, hy + 45), outline=(*dk, 190), width=2); d.text((hx, hy), "새싹", font=font(SM, 30), fill=(*dk, 215), anchor="mm")
        d.text((330, 52), "새싹은행", font=font(MJ, 44), fill=dk, anchor="lm"); d.text((330, 124), t, font=font(MJ, 74), fill=dk, anchor="lm"); d.text((30, 438), n, font=font(MJ, 104), fill=dk, anchor="lm"); d.text((330, 190), "새싹은행 은행장", font=font(SM, 24), fill=dk, anchor="lm"); d.rectangle((498, 176, 526, 204), outline=(190, 40, 34), width=3); d.text((512, 190), "인", font=font(MJ, 18), fill=(190, 40, 34), anchor="mm")
        no = "SS %07d %s" % (3018245 + i * 1377311, "가나다라"[i]); d.text((30, 34), no, font=font(SM, 26), fill=dk, anchor="lm"); g = Image.new("RGBA", (260, 64)); ImageDraw.Draw(g).text((130, 32), n, font=font(MJ, 58), fill=dk, anchor="mm"); lay(g.rotate(-90, expand=True), (952, 14))
        q = np.asarray(im.convert("RGB"), np.float32); z = np.random.default_rng(i); q = q + z.normal(0, 3, (H, W, 1)); cr = np.asarray(Image.fromarray(z.random((6, 12)).astype(np.float32), "F").resize((W, H), Image.BICUBIC)); q = q * (.93 + .11 * cr[..., None]); fold = 1 - .10 * np.exp(-((X - .5) * W / 3) ** 2); q = q * fold[..., None]; e = np.minimum(np.minimum(X, 1 - X) * W, np.minimum(Y, 1 - Y) * H); q = q * (1 - .22 * np.exp(-e / 4))[..., None]; o.paste(Image.fromarray(q.clip(0, 255).astype("uint8")), (i % 2 * W, i // 2 * H))
    o.save(ENV + "T_Den_Bill_BC.png"); return o
floor(); wall(); atlas(); t, m = tv(), bills()
if len(sys.argv) > 1: o = Image.new("RGB", (2048, 1024)); o.paste(A.resize((1024, 1024)), (0, 0)); o.paste(t.resize((1024, 768)).resize((680, 510)), (1024, 0)); o.paste(m.resize((1000, 500)), (1024, 516)); o.save(sys.argv[1])
