# 종이 화면 그림(메모지 판, 종이 버튼, 영수증 조각)을 그리는 스크립트. 색은 튜토리얼 패널(T_UI_Ticket)과 정산 영수증(T_UI_Receipt)에 맞춘다. 첫 인자는 저장할 폴더다
import os, random, sys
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
