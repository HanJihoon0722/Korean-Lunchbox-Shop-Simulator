# 종이 화면 그림(메모지 판, 종이 버튼, 영수증 조각, 한지 버튼)을 그리는 스크립트. 색은 튜토리얼 패널(T_UI_Ticket)과 정산 영수증(T_UI_Receipt)에 맞춘다. 첫 인자는 저장할 폴더다
import math, os, random, sys
from PIL import Image, ImageChops, ImageDraw, ImageFilter
HERE = os.path.dirname(os.path.abspath(__file__)); OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(HERE, "../../Assets/05. Art/UI"); S = 4
random.seed(7)

def paper(w, h, color, grain=5, blotch=0):
    """잔무늬와 옅은 얼룩이 있는 종이"""
    noise = Image.new("L", (w, h)); noise.putdata([128 + random.randint(-grain, grain) for _ in range(w * h)])
    if blotch:
        big = Image.new("L", (w // 60 + 2, h // 60 + 2)); big.putdata([128 + random.randint(-blotch, blotch) for _ in range(big.width * big.height)])
        noise = ImageChops.add(noise, big.resize((w, h), Image.BICUBIC), 1, -128)
    return Image.merge("RGB", [noise.point(lambda v, c=c: max(0, min(255, c + v - 128))) for c in color])

def cut(w, h, draw):
    m = Image.new("L", (w * S, h * S), 0); draw(ImageDraw.Draw(m)); return m.resize((w, h), Image.LANCZOS)

def sheet(name, n, color, edge, line, radius):
    """9분할로 늘려 쓰는 둥근 종이. edge 색 테두리를 line 두께로 두른다"""
    box = lambda k: lambda d: d.rounded_rectangle((k * S, k * S, (n - k) * S - 1, (n - k) * S - 1), (radius - k) * S, fill=255)
    im = Image.new("RGB", (n, n), edge); im.paste(paper(n, n, color), (0, 0), cut(n, n, box(line))); im.putalpha(cut(n, n, box(0))); im.save(os.path.join(OUT, name))

sheet("T_UI_Paper.png", 512, (247, 238, 218), (214, 194, 156), 3, 16)
sheet("T_UI_PaperButton.png", 256, (255, 252, 243), (120, 96, 66), 4, 16)

def slip(name, w, h, tooth=20, deep=11):
    """아래가 톱니로 뜯긴 영수증 조각. 위아래에 점선을 인쇄하고 그림자를 함께 굽는다"""
    pad = 24; pts = [(0, 0), (w, 0), (w, h - deep)]
    pts += [(w - i * tooth / 2, h if i % 2 else h - deep) for i in range(1, round(w / tooth * 2))] + [(0, h - deep)]
    mask = Image.new("L", (w + pad * 2, h + pad * 2), 0); mask.paste(cut(w, h, lambda d: d.polygon([(x * S, y * S) for x, y in pts], fill=255)), (pad, pad))
    face = paper(w, h, (253, 250, 242), 4, 7); d = ImageDraw.Draw(face)
    for y in (30, h - 34):
        for x in range(28, w - 28, 22): d.rectangle((x, y, x + 12, y + 2), fill=(178, 170, 158))
    for i in range(14):  # 양옆이 살짝 말려 어두워진다
        c = lambda x: d.line((x, 0, x, h), fill=tuple(round(v * (.9 + i * .1 / 14)) for v in (253, 250, 242)))
        c(i); c(w - 1 - i)
    im = Image.new("RGBA", mask.size, (45, 28, 14, 0)); sh = ImageChops.offset(mask, 3, 9).filter(ImageFilter.GaussianBlur(7)).point(lambda v: v * .5); im.putalpha(sh)
    top = Image.new("RGBA", mask.size, (0, 0, 0, 0)); top.paste(face, (pad, pad)); top.putalpha(mask); im.alpha_composite(top); im.save(os.path.join(OUT, name))
slip("T_UI_Slip.png", 800, 230)

def strands(w, h):
    """흰 한지 바탕. 촘촘한 세로 결 위에 흰 닥 섬유 가닥과 뭉친 자리, 드문 티를 얹는다"""
    def noise(nw, nh, grain, blur=0):  # 작게 그려 늘린 잔무늬
        m = Image.new("L", (nw, nh)); m.putdata([128 + random.randint(-grain, grain) for _ in range(nw * nh)]); return m.resize((w, h), Image.BICUBIC).filter(ImageFilter.GaussianBlur(blur))
    face = Image.new("RGB", (w, h), (240, 239, 236))
    for layer in (noise(w, h // 5, 8, .7), noise(w // 3, h // 30 + 2, 4, .5), noise(w, h, 13, .8), noise(w // 70 + 3, h // 140 + 3, 4)): face = ImageChops.add(face, Image.merge("RGB", [layer] * 3), 1, -128)
    fine, thick, dirt = (Image.new("L", (w * 2, h * 2), 0) for _ in range(3)); a, b, c = ImageDraw.Draw(fine), ImageDraw.Draw(thick), ImageDraw.Draw(dirt)
    def strand(d, length, bend, width, alpha):
        x, y, t, k = random.randrange(w * 2), random.randrange(-80, h * 2), math.pi / 2 + random.gauss(0, .22), random.gauss(0, bend); pts = [(x, y)]
        for _ in range(length): t += k + random.gauss(0, .05); x += 8 * math.cos(t); y += 8 * math.sin(t); pts.append((x, y))
        d.line(pts, fill=alpha, width=width, joint="curve")
    for _ in range(w * h // 800): strand(a, random.randint(6, 26), .008, random.choice((1, 2, 2)), random.randint(60, 170))
    for _ in range(w * h // 6000): strand(b, random.randint(8, 34), .014, random.choice((3, 4, 5, 6)), random.randint(150, 255))
    for _ in range(w * h // 60000 + 1):  # 섬유가 뭉친 자리
        x, y, r = random.randrange(w * 2), random.randrange(h * 2), random.uniform(5, 11); b.ellipse((x, y, x + r, y + r * random.uniform(1.6, 3.2)), fill=235)
    for _ in range(w * h // 24000 + 2):
        x, y, r = random.randrange(w * 2), random.randrange(h * 2), random.uniform(2, 4); c.ellipse((x, y, x + r, y + r * random.uniform(1, 2.5)), fill=random.randint(70, 150))
    small = lambda m, blur: m.filter(ImageFilter.GaussianBlur(blur)).resize((w, h), Image.LANCZOS)
    face.paste((214, 211, 205), (0, 0), ImageChops.offset(small(thick, 2.5), 2, 2).point(lambda v: v * .55))  # 굵은 가닥은 살짝 도드라진다
    for color, mask in (((255, 255, 255), small(fine, .8)), ((255, 255, 255), small(thick, 1)), ((128, 118, 106), small(dirt, .8))): face.paste(color, (0, 0), mask)
    return face

def hanji(name, w, h, radius=26, lip=7, pad=20):
    """도톰한 흰 한지. 색은 유니티 Image 색으로 입힌다. 아래 두께와 그림자를 함께 굽는다"""
    W, H = w + pad * 2, h + pad * 2; box = lambda dy, k=0: cut(W, H, lambda d: d.rounded_rectangle(((pad + k) * S, (pad + dy + k) * S, (W - pad - k) * S - 1, (H - pad - lip + dy - k) * S - 1), (radius - k) * S, fill=255))
    face = strands(W, H); top = box(0); inner = ImageChops.subtract(top, box(0, 3).filter(ImageFilter.GaussianBlur(4))).point(lambda v: v * .14); face.paste((140, 130, 116), (0, 0), inner)
    im = Image.new("RGBA", (W, H), (45, 28, 14, 0)); im.putalpha(ImageChops.offset(box(lip), 0, 5).filter(ImageFilter.GaussianBlur(5)).point(lambda v: v * .45))
    for color, mask in ((Image.new("RGB", (W, H), (190, 184, 174)), box(lip)), (face, top)):
        layer = color.convert("RGBA"); layer.putalpha(mask); im.alpha_composite(layer)
    im.save(os.path.join(OUT, name)); print(name, im.size)
hanji("T_UI_HanjiButton.png", 960, 232); hanji("T_UI_HanjiPanel.png", 980, 1360, 36, 9)

def pencircle(name, w, h):
    """볼펜으로 글자를 두 바퀴쯤 휘갈겨 두른 동그라미. 첫 획과 끝 획이 어긋나 삐져나온다"""
    r = random.Random(12); ink = Image.new("L", (w * S, h * S), 0); d = ImageDraw.Draw(ink); n = 700; pts = []
    for i in range(n):
        t = i / n; a = math.radians(-128 - 672 * t); k = 1 + .045 * math.sin(a * 1.7 + 1) - .07 * t + (.16 * ((t - .93) / .07) ** 2 if t > .93 else 0)
        pts.append((w * S * (.5 + .43 * k * math.cos(a) + .012 * math.sin(3 * a)), h * S * (.5 - .37 * k * math.sin(a) + .018 * math.cos(2 * a + t * 3) + .03 * t)))
    for i, (x, y) in enumerate(pts[:-1]):
        t = i / n; q = 9.5 + 1.8 * math.sin(t * 23) + 1.1 * math.sin(t * 61); q *= min(1, t * 30 + .3, (1 - t) * 14 + .15); x2, y2 = pts[i + 1]
        d.line((x, y, x2, y2), fill=255, width=max(2, round(q * S / 2))); e = q * S / 4; d.ellipse((x - e, y - e, x + e, y + e), fill=255)
    m = ink.resize((w, h), Image.LANCZOS); g = Image.new("L", (w, h)); g.putdata([r.randint(196, 255) for _ in range(w * h)]); m = ImageChops.multiply(m, g.filter(ImageFilter.GaussianBlur(.6)))
    im = Image.new("RGBA", (w, h), (255, 255, 255, 0)); im.putalpha(m); im.save(os.path.join(OUT, name)); print(name, im.size)
pencircle("T_UI_PenCircle.png", 640, 200)
