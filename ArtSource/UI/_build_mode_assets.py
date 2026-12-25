# 건설 모드 띠에 쓰는 나무판 배경과 망치 렌치 아이콘을 그리는 스크립트
import os
import random
from PIL import Image, ImageChops, ImageDraw, ImageFilter

OUT = os.path.join(os.path.dirname(__file__), "..", "..", "Assets", "05. Art", "UI")
S = 4


def noise(w, h, cols, rows, seed):
    """cols x rows 칸의 잡음을 w x h로 부드럽게 늘린 0~255 그림. cols가 적으면 가로로 긴 결이 된다."""
    r = random.Random(seed)
    im = Image.new("L", (cols, rows))
    im.putdata([r.randrange(256) for _ in range(cols * rows)])
    return im.resize((w, h), Image.BICUBIC)


def tint(im, color, mask, strength):
    im.paste(Image.new("RGB", im.size, color), (0, 0), mask.point(lambda v: int(max(0, v - 110) / 145 * 255 * strength)))


# 나무판 두 장을 이어 붙인 배경. 가로로 늘려 쓴다
def board():
    w, h, gap = 1200, 176, 3
    im = Image.new("RGB", (w, h), (74, 48, 30))
    for i in range(2):
        ph = (h - gap) // 2
        p = Image.new("RGB", (w, ph), ((150, 104, 66), (143, 98, 61))[i])
        tint(p, (112, 72, 42), noise(w, ph, 7, 16, 10 + i), .75)
        tint(p, (178, 130, 86), noise(w, ph, 5, 12, 20 + i), .55)
        tint(p, (98, 62, 36), noise(w, ph, 16, 58, 30 + i), .5)
        d = ImageDraw.Draw(p)
        d.line((0, 0, w, 0), fill=(186, 140, 96), width=2)
        d.line((0, ph - 2, w, ph - 2), fill=(108, 70, 42), width=3)
        im.paste(p, (0, i * (ph + gap)))
    mask = Image.new("L", (w * 2, h * 2), 0)
    ImageDraw.Draw(mask).rounded_rectangle((0, 0, w * 2 - 1, h * 2 - 1), 44, fill=255)
    mask = mask.resize((w, h), Image.LANCZOS)
    inner = Image.new("L", (w * 2, h * 2), 0)
    ImageDraw.Draw(inner).rounded_rectangle((8, 8, w * 2 - 9, h * 2 - 9), 38, fill=255)
    inner = inner.resize((w, h), Image.LANCZOS)
    im = Image.composite(im, Image.new("RGB", (w, h), (84, 54, 33)), inner)
    im.putalpha(mask)
    im.save(os.path.join(OUT, "T_UI_WoodBoard.png"))


# 엇갈린 망치와 렌치. 앱 아이콘처럼 납작한 그림이다
def tools():
    n = 128 * S
    c = n // 2
    cream, shade, wood = (255, 248, 232, 255), (222, 208, 184, 255), (240, 190, 112, 255)

    wrench = Image.new("RGBA", (n, n))
    d = ImageDraw.Draw(wrench)
    d.rounded_rectangle((c - 8 * S, 26 * S, c + 8 * S, 108 * S), 8 * S, fill=cream)
    d.ellipse((c - 20 * S, 4 * S, c + 20 * S, 44 * S), fill=cream)
    d.ellipse((c - 14 * S, 90 * S, c + 14 * S, 118 * S), fill=cream)
    hole = Image.new("L", (n, n), 255)
    e = ImageDraw.Draw(hole)
    e.polygon([(c - 9 * S, 0), (c + 9 * S, 0), (c + 9 * S, 20 * S), (c, 27 * S), (c - 9 * S, 20 * S)], fill=0)
    e.ellipse((c - 6 * S, 98 * S, c + 6 * S, 110 * S), fill=0)
    wrench.putalpha(ImageChops.multiply(wrench.getchannel("A"), hole))

    hammer = Image.new("RGBA", (n, n))
    d = ImageDraw.Draw(hammer)
    d.rounded_rectangle((c - 7 * S, 28 * S, c + 7 * S, 120 * S), 6 * S, fill=wood)
    d.rounded_rectangle((c - 26 * S, 10 * S, c + 16 * S, 36 * S), 5 * S, fill=cream)
    d.polygon([(c + 14 * S, 11 * S), (c + 34 * S, 21 * S), (c + 34 * S, 26 * S), (c + 14 * S, 34 * S)], fill=cream)
    d.rectangle((c - 26 * S, 10 * S, c - 19 * S, 36 * S), fill=shade)

    im = Image.new("RGBA", (n, n))
    for part, turn in ((wrench, 45), (hammer, -45)):
        part = part.rotate(turn, Image.BICUBIC)
        # 겹친 곳이 구분되게 둘레를 조금 파낸다
        cut = part.getchannel("A").filter(ImageFilter.MaxFilter(6 * S + 1))
        im.putalpha(ImageChops.multiply(im.getchannel("A"), ImageChops.invert(cut)))
        im.alpha_composite(part)
    im.resize((128, 128), Image.LANCZOS).save(os.path.join(OUT, "T_UI_Tools.png"))


board(), tools()
