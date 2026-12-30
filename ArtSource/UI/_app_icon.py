# 프로그램 아이콘(도시락)을 로고와 같은 도시락 그림, 남색 테두리, 주황 바탕으로 만드는 스크립트. 첫 인자는 저장할 파일, 둘째 인자는 모양(photo, flat)이다
import math, os, sys
from PIL import Image, ImageChops, ImageDraw, ImageEnhance
HERE = os.path.dirname(os.path.abspath(__file__)); OUT, KIND = sys.argv[1], sys.argv[2]
S = 2048
NAVY, CREAM, ORANGE = (28, 40, 78), (252, 244, 226), (255, 170, 60)

def grow(mask, r):
    """마스크를 r픽셀만큼 둥글게 부풀린다"""
    out = mask
    for k in (r, r * .6, r * .25):
        for i in range(72):
            a = math.radians(i * 5); t = Image.new("L", mask.size, 0); t.paste(mask, (round(k * math.cos(a)), round(k * math.sin(a)))); out = ImageChops.lighter(out, t)
    return out

def photo():
    """로고의 도시락 그림. 색도 로고와 같게 맞춘다"""
    box = Image.open(os.path.join(HERE, "TitleLunchbox.png")).convert("RGBA"); r, g, b, a = box.split()
    tone = [round(255 * min(.95, (v / 255) ** .72 * .97)) for v in range(256)]
    box = Image.merge("RGB", (r.point(tone), g.point(lambda v: round(tone[v] * .975)), b.point(lambda v: round(tone[v] * .92))))
    box = ImageEnhance.Color(box).enhance(1.25); box.putalpha(a)
    return box.resize((1700, 1330), Image.LANCZOS).rotate(-7, Image.BICUBIC, expand=True)

def flat():
    """작은 크기에서도 칸과 음식이 또렷하도록 단순하게 그린 도시락"""
    im = Image.new("RGBA", (1720, 1500), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    d.rounded_rectangle((0, 90, 1719, 1499), 190, fill=(38, 38, 44)); d.rounded_rectangle((0, 0, 1719, 1400), 190, fill=(92, 92, 100))
    def slot(x0, y0, x1, y1): d.rounded_rectangle((x0, y0, x1, y1), 90, fill=(40, 38, 42))
    for x0, x1, c, dots in ((95, 575, (246, 226, 160), (232, 130, 130)), (625, 1095, (214, 62, 44), (246, 176, 80)), (1145, 1625, (150, 196, 92), (214, 232, 160))):
        slot(x0, 95, x1, 500); d.rounded_rectangle((x0 + 35, 150, x1 - 35, 470), 80, fill=c)
        for i in range(5):
            x, y = x0 + 110 + i * 62, 225 + (i * 97) % 170; d.ellipse((x, y, x + 74, y + 60), fill=dots)
    slot(95, 550, 850, 1305); d.rounded_rectangle((130, 600, 815, 1275), 110, fill=(255, 252, 242)); d.rounded_rectangle((130, 1185, 815, 1275), 80, fill=(232, 224, 206))
    for x, y, t in ((260, 740, 30), (470, 690, -20), (650, 800, 50), (330, 960, -40), (560, 1010, 15), (700, 1090, -30), (240, 1110, 10)):
        a = math.radians(t); d.line((x, y, x + 60 * math.cos(a), y + 60 * math.sin(a)), fill=(60, 56, 52), width=22)
    slot(900, 550, 1625, 1305)
    d.rounded_rectangle((950, 610, 1580, 1255), 210, fill=(150, 78, 26)); d.rounded_rectangle((950, 610, 1580, 1215), 210, fill=(226, 138, 48))
    for x in (1105, 1255, 1405): d.line((x, 640, x, 1190), fill=(150, 78, 26), width=34)
    for i in range(26):
        x, y = 1000 + (i * 173) % 520, 680 + (i * 211) % 470; d.ellipse((x, y, x + 34, y + 26), fill=(250, 184, 92))
    return im

plate = Image.new("RGBA", (S, S), (0, 0, 0, 0)); box = photo() if KIND == "photo" else flat()
m = 1.0 if KIND == "photo" else .98; box = box.resize((round(box.width * m), round(box.height * m)), Image.LANCZOS)
plate.alpha_composite(box, ((S - box.width) // 2, (S - box.height) // 2))
line = grow(plate.split()[3], 62); out = Image.new("RGBA", (S, S), (0, 0, 0, 0))
if KIND == "photo":
    back = Image.new("L", (S, S), 0); ImageDraw.Draw(back).rounded_rectangle((24, 24, S - 25, S - 25), 380, fill=255)
    layer = Image.new("RGBA", (S, S), ORANGE + (255,)); layer.putalpha(back); out.alpha_composite(layer); line = ImageChops.multiply(line, back)
layer = Image.new("RGBA", (S, S), NAVY + (255,)); layer.putalpha(line); out.alpha_composite(layer); out.alpha_composite(plate)
if KIND == "flat": out = out.crop(out.getbbox()); q = Image.new("RGBA", (max(out.size),) * 2, (0, 0, 0, 0)); q.paste(out, ((q.width - out.width) // 2, (q.height - out.height) // 2)); out = q
out.resize((1024, 1024), Image.LANCZOS).save(OUT)
