# 건설 모드 표지판에 쓰는 그림(판, 빗금, 쇠사슬, 경광등, 안전모)을 그리는 스크립트
import math
import os
import random
from PIL import Image, ImageChops, ImageDraw, ImageFilter

OUT = os.path.join(os.path.dirname(__file__), "..", "..", "Assets", "05. Art", "UI")
S = 4                                   # 크게 그려 줄인다
YELLOW, BLACK = (250, 190, 20), (30, 28, 26)


def save(im, name, size):
    im.resize(size, Image.LANCZOS).save(os.path.join(OUT, name + ".png"))


def canvas(w, h, fill=(0, 0, 0, 0)):
    im = Image.new("RGBA", (w * S, h * S), fill)
    return im, ImageDraw.Draw(im)


def box(*v):
    return [x * S for x in v]


def paste_light(im, mask, color, alpha):
    """im의 불투명한 곳 안에서 mask 자리에 color를 alpha만큼 덮는다."""
    a = ImageChops.multiply(mask, im.getchannel("A")).point(lambda v: int(v * alpha))
    im.paste(Image.new("RGBA", im.size, color + (255,)), (0, 0), Image.merge("RGBA", (a,) * 4).getchannel("A"))


# 판. 가운데가 늘어나는 9조각 그림(가장자리 60)이라 볼트는 네 모서리에만 둔다
def board():
    w, h = 240, 200
    im, d = canvas(w, h)
    d.rounded_rectangle(box(0, 0, w - 1, h - 1), 22 * S, fill=BLACK + (255,))
    d.rounded_rectangle(box(6, 6, w - 7, h - 7), 17 * S, fill=YELLOW + (255,))
    edge = Image.new("L", im.size, 0)
    e = ImageDraw.Draw(edge)
    e.rounded_rectangle(box(6, 6, w - 7, h - 7), 17 * S, outline=255, width=3 * S)
    top = Image.new("L", im.size, 0)
    ImageDraw.Draw(top).rectangle(box(0, 0, w, h // 2), fill=255)
    paste_light(im, ImageChops.multiply(edge, top), (255, 232, 140), .9)
    paste_light(im, ImageChops.multiply(edge, ImageChops.invert(top)), (190, 120, 0), .8)
    for x in (24, w - 25):
        for y in (h // 2 - 45, h // 2 + 45):
            d.ellipse(box(x - 8, y - 7, x + 8, y + 9), fill=(150, 98, 0, 255))
            d.ellipse(box(x - 7.5, y - 7.5, x + 7.5, y + 7.5), fill=(92, 92, 96, 255))
            d.ellipse(box(x - 5.5, y - 6, x + 5, y + 4.5), fill=(176, 178, 184, 255))
            d.line(box(x - 3.6, y + 2.6, x + 3.6, y - 3.6), fill=(66, 66, 70, 255), width=2 * S)
    save(im, "T_UI_SignBoard", (w, h))


# 45도 빗금. 가로로 끝없이 이어진다
def stripe():
    w = h = 64
    im, d = canvas(w, h, BLACK + (255,))
    for k in (-1, 0, 1):
        x = k * w
        d.polygon(box(x, h, x + w, 0, x + w * 1.5, 0, x + w * .5, h), fill=YELLOW + (255,))
    save(im, "T_UI_HazardStripe", (w, h))


# 쇠사슬. 세로로 끝없이 이어진다
def chain():
    w, h = 32, 80
    im, d = canvas(w, h)
    for y in (-20, 60):
        d.rounded_rectangle(box(12.5, y - 8, 19.5, y + 48), 3 * S, fill=(58, 58, 64, 255))
        d.rounded_rectangle(box(14, y - 6, 17, y + 46), 1.5 * S, fill=(168, 170, 178, 255))
    d.rounded_rectangle(box(5, 14, 27, 66), 11 * S, outline=(58, 58, 64, 255), width=8 * S)
    d.rounded_rectangle(box(6.5, 15.5, 25.5, 64.5), 9.5 * S, outline=(150, 152, 160, 255), width=5 * S)
    d.arc(box(7.5, 16.5, 24.5, 34), 180, 290, fill=(222, 224, 230, 255), width=2 * S)
    d.rounded_rectangle(box(14, 24, 17, 34), 1.5 * S, fill=(168, 170, 178, 255))
    save(im, "T_UI_SignChain", (w, h))


# 경광등과 그 둘레의 불빛
def beacon():
    w, h = 96, 88
    im, d = canvas(w, h)
    d.rounded_rectangle(box(10, 66, 86, 88), 5 * S, fill=BLACK + (255,))
    d.rounded_rectangle(box(14, 69, 82, 73), 2 * S, fill=(92, 90, 88, 255))
    d.rounded_rectangle(box(18, 4, 78, 100), 28 * S, fill=BLACK + (255,))
    d.rounded_rectangle(box(22, 8, 74, 100), 24 * S, fill=(236, 92, 12, 255))
    d.ellipse(box(33, 30, 63, 66), fill=(255, 160, 40, 255))
    d.rounded_rectangle(box(29, 18, 35, 48), 3 * S, fill=(255, 214, 170, 255))
    d.rectangle(box(0, 67, w, h), fill=(0, 0, 0, 0))
    d.rounded_rectangle(box(10, 66, 86, 87.5), 5 * S, fill=BLACK + (255,))
    d.rounded_rectangle(box(14, 69, 82, 73), 2 * S, fill=(92, 90, 88, 255))
    save(im, "T_UI_Beacon", (w, h))

    n = 256
    g = Image.new("RGBA", (n, n))
    px = g.load()
    for y in range(n):
        for x in range(n):
            r = min(1, math.hypot(x - n / 2 + .5, y - n / 2 + .5) / (n / 2))
            px[x, y] = (255, 236, 190, int(255 * (1 - r) ** 2.2))
    g.save(os.path.join(OUT, "T_UI_BeaconGlow.png"))


# 안전모
def helmet():
    w, h = 128, 104
    im, d = canvas(w, h)
    d.pieslice(box(16, 4, 112, 148), 180, 360, fill=BLACK + (255,))
    d.rounded_rectangle(box(2, 72, 126, 100), 14 * S, fill=BLACK + (255,))
    d.pieslice(box(22, 10, 106, 142), 180, 360, fill=(250, 250, 246, 255))
    shade = Image.new("L", im.size, 0)
    s = ImageDraw.Draw(shade)
    s.pieslice(box(22, 10, 106, 142), 270, 360, fill=255)
    paste_light(im, shade, (206, 208, 212), 1)
    d.rounded_rectangle(box(51, 2, 77, 80), 11 * S, fill=BLACK + (255,))
    d.rounded_rectangle(box(56, 7, 72, 80), 7 * S, fill=(255, 255, 255, 255))
    d.rounded_rectangle(box(8, 77, 120, 94), 8.5 * S, fill=(238, 238, 236, 255))
    d.rounded_rectangle(box(12, 79, 116, 84), 2.5 * S, fill=(255, 255, 255, 255))
    save(im, "T_UI_HardHat", (w, h))


board(), stripe(), chain(), beacon(), helmet()
