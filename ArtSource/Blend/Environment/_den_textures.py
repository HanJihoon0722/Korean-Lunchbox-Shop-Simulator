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
    # 자개장. 검은 옻칠에 자개 소나무, 학, 산, 해
    cell("jagae", 0, 512, 1024, 1024); im = grainy(1024, 1024, (24, 16, 15), .2); mask = Image.new("L", (1024, 1024), 0); d = ImageDraw.Draw(mask)
    for i in range(3):
        x = i * 341; d.rectangle([x + 14, 16, x + 327, 1006], outline=255, width=4); d.rectangle([x + 26, 28, x + 315, 760], outline=190, width=2); d.rectangle([x + 26, 780, x + 315, 994], outline=190, width=2)
        for q in range(3): d.polygon([(x + 30 + q * 80, 756), (x + 90 + q * 74, 620 - q % 2 * 60), (x + 160 + q * 70, 756)], fill=150)
        for q in range(4): X, Y = x + 80 + q * 56, 420 + (q % 2) * 70 - i * 30; d.pieslice([X - 54, Y - 46, X + 54, Y + 46], 180, 360, fill=230); d.line([(X, Y), (x + 170, 700)], fill=170, width=7)
        X, Y = x + 170 + (i - 1) * 40, 170 + i * 46; d.ellipse([X - 60 + i * 60, Y - 90, X + i * 60, Y - 30], outline=255, width=5)
        for s in (-1, 1): d.polygon([(X, Y + 20), (X + s * 84, Y - 22), (X + s * 96, Y + 10), (X + s * 24, Y + 44)], fill=235)
        d.line([(X, Y + 30), (X - 46, Y + 76)], fill=235, width=9); d.line([(X, Y + 30), (X + 40, Y + 96)], fill=200, width=5); [flower(d, x + 70 + q * 68, 890 + q % 2 * 30, 40, 235, 0, 6) for q in range(4)]
    g = np.linspace(0, 9, 1024)[None] + np.linspace(0, 7, 1024)[:, None] + noise(1024, (9, 9), (40, 3)); nac = np.stack([196 + 46 * np.sin(g), 214 + 30 * np.sin(g + 2.1), 206 + 44 * np.sin(g + 4.2)], -1).clip(0, 255).astype("uint8"); im.paste(Image.fromarray(nac), (0, 0), mask); put("jagae", im)
    # 녹슨 철문. 안팎이 같다
    cell("door", 1024, 512, 420, 900); im = grainy(420, 900, (74, 104, 92), .12); d = ImageDraw.Draw(im, "RGBA"); [d.rectangle([44, a, 375, b], outline=(40, 62, 54, 220), width=8) for a, b in ((60, 400), (450, 840))]; [d.rectangle([54, a, 365, b], outline=(120, 150, 136, 120), width=3) for a, b in ((70, 390), (460, 830))]
    rust = np.asarray(Image.fromarray(noise(1024, (7, 1), (22, .8), (70, .5))).resize((420, 900))) + np.linspace(-.75, .32, 900)[:, None] ** 3 * 2.2; im.paste(Image.new("RGB", (420, 900), (128, 70, 40)), (0, 0), Image.fromarray(((rust - .34) * 900).clip(0, 225).astype("uint8")))
    ImageDraw.Draw(im, "RGBA").text((210, 210), "관계자외\n출입금지", font=font(F + "DoHyeon-Regular.ttf", 66), fill=(226, 220, 200, 200), anchor="mm", align="center"); put("door", im)
    # 달력. 큰 날짜 한 장짜리
    cell("cal", 1444, 512, 300, 420); im = Image.new("RGB", (300, 420), (246, 242, 230)); d = ImageDraw.Draw(im); d.rectangle([0, 0, 300, 54], fill=(186, 34, 38)); d.text((150, 27), "황금들녘쌀상회", font=font(JUA, 32), fill="white", anchor="mm"); d.text((150, 205), "8", font=font(JUA, 260), fill=(30, 30, 34), anchor="mm"); d.text((150, 345), "음력 칠월 보름", font=font(JUA, 30), fill=(90, 80, 70), anchor="mm"); d.text((150, 388), "쌀 잡곡 도소매", font=font(JUA, 26), fill=(186, 34, 38), anchor="mm"); put("cal", im)
    # 벽시계
    cell("clock", 1744, 512, 300, 300); im = Image.new("RGB", (300, 300), (96, 58, 32)); d = ImageDraw.Draw(im); d.ellipse([8, 8, 291, 291], fill=(240, 234, 216), outline=(60, 34, 18), width=10); [d.text((150 + 108 * math.sin(k * math.pi / 6), 150 - 108 * math.cos(k * math.pi / 6)), str(k), font=font(JUA, 34), fill=(40, 34, 30), anchor="mm") for k in range(1, 13)]; d.line([(150, 150), (98, 112)], fill=(30, 26, 24), width=11); d.line([(150, 150), (166, 56)], fill=(30, 26, 24), width=7); d.ellipse([140, 140, 160, 160], fill=(180, 30, 30)); put("clock", im)
    # 책자 겉장
    cell("book", 1744, 812, 300, 420); im = grainy(300, 420, (196, 164, 104), .1); d = ImageDraw.Draw(im); [d.line([(26, 40 + q * 85), (0, 40 + q * 85)], fill=(120, 30, 30), width=5) for q in range(5)]; d.line([(26, 0), (26, 420)], fill=(120, 30, 30), width=5); d.rectangle([92, 46, 236, 350], fill=(240, 230, 204), outline=(70, 50, 30), width=4); [d.text((164, 98 + i * 66), c, font=font(BRUSH, 88), fill=(30, 26, 24), anchor="mm") for i, c in enumerate("섯다족보")]; put("book", im)
    # 손글씨 종이
    cell("note", 1444, 932, 300, 300); im = Image.new("RGB", (300, 300), (238, 230, 206)); d = ImageDraw.Draw(im); [d.text((150, 62 + i * 84), t, font=font(BRUSH, 78), fill=(176, 28, 30) if i == 0 else (34, 30, 28), anchor="mm") for i, t in enumerate(("외상 사절", "신발은 벗고", "싸우지 말 것"))]; put("note", im)
    # 옛 텔레비전 화면
    cell("tv", 1024, 1412, 320, 240); im = Image.new("RGB", (320, 240)); y, x = np.mgrid[0:240, 0:320]; b = np.stack([90 + 60 * np.sin(x / 50.), 130 + 40 * np.cos(y / 40.), 150 + 40 * np.sin((x + y) / 60.)], -1); b *= (.82 + .18 * (y % 4 < 2))[..., None]; im = Image.fromarray(b.clip(0, 255).astype("uint8")); d = ImageDraw.Draw(im); d.ellipse([120, 60, 200, 150], fill=(222, 180, 150)); d.rectangle([90, 145, 230, 240], fill=(60, 60, 110)); d.rectangle([0, 200, 320, 232], fill=(30, 40, 90)); d.text((160, 216), "저녁 뉴스", font=font(JUA, 24), fill="white", anchor="mm"); put("tv", im)
    # 지폐. 실제 돈의 그림은 쓰지 않는다
    cell("bill", 1344, 1412, 300, 140); im = grainy(300, 140, (126, 156, 116), .06); d = ImageDraw.Draw(im, "RGBA"); d.rectangle([8, 8, 291, 131], outline=(60, 90, 60, 255), width=4); d.ellipse([190, 24, 270, 116], outline=(60, 90, 60, 255), width=4); flower(d, 230, 70, 32, (90, 124, 84, 255), (180, 190, 140, 255), 6); d.text((96, 70), "1000", font=font(JUA, 58), fill=(44, 72, 48), anchor="mm"); put("bill", im)
    # 나뭇결과 단색
    for k, x, c in (("woodD", 0, (84, 50, 30)), ("woodL", 256, (160, 108, 62))):
        cell(k, x, 1536, 256, 512); g = np.asarray(Image.fromarray(noise(1024, (34, 1))).resize((256, 4096)).crop((0, 0, 256, 512))) * .5; px = np.tile(rng.random(256)[None] - .5, (512, 1)) * .22; put(k, tint(np.ones((512, 256, 3), np.float32) * c, g * .3 + px))
    pal = dict(white=(238, 234, 224), cream=(222, 208, 176), black=(30, 28, 30), steel=(170, 172, 170), gold=(206, 160, 60), red=(180, 36, 36), brown=(92, 58, 34), sky=(112, 168, 190), mint=(134, 184, 160), grey=(120, 118, 114), lamp=(255, 250, 232), conc=(150, 146, 138), rubber=(58, 60, 62), pink=(214, 130, 140), navy=(40, 50, 84), paper=(246, 242, 230))
    for i, (k, c) in enumerate(pal.items()): RECT[k] = (512 + i % 8 * 64, 1920 + i // 8 * 64, 64, 64); D.rectangle([512 + i % 8 * 64, 1920 + i // 8 * 64, 575 + i % 8 * 64, 1983 + i // 8 * 64], fill=c)
    A.save(ENV + "T_Den_Atlas_BC.png"); json.dump(RECT, open(ROOT + "ArtSource/Blend/Environment/_den_atlas.json", "w"))
floor(); wall(); atlas()
if len(sys.argv) > 1:
    o = Image.new("RGB", (1800, 1200)); o.paste(A.resize((1200, 1200)), (0, 0)); o.paste(Image.open(ENV + "T_Den_Floor_BC.png").resize((600, 600)), (1200, 0)); o.paste(Image.open(ENV + "T_Den_Wall_BC.png").resize((600, 600)), (1200, 600)); o.save(sys.argv[1])
