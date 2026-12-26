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

def hanji(name, w, h, radius=26, lip=7, pad=20):
    """섬유가 비치는 도톰한 한지 버튼. 흰색으로 그리고 색은 유니티 Image 색으로 입힌다. 아래 두께와 그림자를 함께 굽고 9분할로 쓴다"""
    W, H = w + pad * 2, h + pad * 2; box = lambda dy, k=0: cut(W, H, lambda d: d.rounded_rectangle(((pad + k) * S, (pad + dy + k) * S, (W - pad - k) * S - 1, (H - pad - lip + dy - k) * S - 1), (radius - k) * S, fill=255))
    face = paper(W, H, (249, 249, 249), 5)
    big = Image.new("L", (W // 70 + 3, H // 70 + 3)); big.putdata([128 + random.randint(-5, 5) for _ in range(big.width * big.height)])
    fiber = Image.new("L", (W * 2, H * 2), 128); d = ImageDraw.Draw(fiber)
    for _ in range(W * H // 330):  # 짧고 옅은 결
        x, y, a, r = random.randrange(W * 2), random.randrange(H * 2), random.uniform(0, math.pi), random.uniform(8, 26)
        d.line((x, y, x + r * math.cos(a), y + r * math.sin(a)), fill=128 + random.choice((-14, -9, 9, 13)), width=2)
    for _ in range(W * H // 5200):  # 길게 휘는 닥 섬유
        x, y, a, bend = random.randrange(W * 2), random.randrange(H * 2), random.uniform(0, math.tau), random.uniform(-.09, .09); pts = [(x, y)]
        for _ in range(random.randint(8, 20)): a += bend; x += 6 * math.cos(a); y += 6 * math.sin(a); pts.append((x, y))
        d.line(pts, fill=128 + random.choice((-34, -26, -20, 16)), width=2)
    for layer in (big.resize((W, H), Image.BICUBIC), fiber.resize((W, H), Image.LANCZOS)): face = ImageChops.add(face, Image.merge("RGB", [layer] * 3), 1, -128)
    top = box(0); light = ImageChops.subtract(top, ImageChops.offset(top, 0, 3)).filter(ImageFilter.GaussianBlur(1)).point(lambda v: v * .7); inner = ImageChops.subtract(top, box(0, 3).filter(ImageFilter.GaussianBlur(4))).point(lambda v: v * .16)
    face.paste((150, 130, 105), (0, 0), inner); face.paste((255, 255, 255), (0, 0), light)
    im = Image.new("RGBA", (W, H), (45, 28, 14, 0)); im.putalpha(ImageChops.offset(box(lip), 0, 5).filter(ImageFilter.GaussianBlur(5)).point(lambda v: v * .45))
    for color, mask in ((Image.new("RGB", (W, H), (196, 180, 156)), box(lip)), (face, top)):
        layer = color.convert("RGBA"); layer.putalpha(mask); im.alpha_composite(layer)
    im.save(os.path.join(OUT, name)); print(name, im.size)
hanji("T_UI_HanjiButton.png", 960, 232)
