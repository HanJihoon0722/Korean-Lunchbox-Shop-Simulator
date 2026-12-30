# 생성한 달별 화투 그림(ArtSource/VARCO/DenHwatu)을 한 장씩 잘라 홍단, 청단, 광 글자를 넣고 한 장의 그림으로 모으는 스크립트
# 칸 0~19는 섯다 패((달 - 1) * 2 + 0이나 1), 20은 뒷면, 21~27은 바닥에 깔 피다
import math, random, sys
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
R = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"; SRC = R + "ArtSource/VARCO/DenHwatu/m%d.png"; OUT = R + "Assets/05. Art/Models/Environment/T_Den_Hwatu_BC.png"
W, H, S = 584, 960, 4096; BRUSH = R + "ArtSource/Fonts/NanumMyeongjo-ExtraBold.ttf"; HANJA = "C:/Windows/Fonts/malgunbd.ttf"
import os
if not os.path.exists(BRUSH): BRUSH = R + "ArtSource/Fonts/NanumBrushScript-Regular.ttf"
sheet = Image.new("RGB", (S, S), (150, 22, 26))
def crop(m):  # 흰 바탕에 나란히 놓인 세 장을 찾아 자른다
    im = Image.open(SRC % m).convert("RGB"); a = np.asarray(im).astype(int); ink = (a[..., 0] - a[..., 1] > 70) | (a.sum(-1) < 330); col = ink.mean(0) > .3; e = np.flatnonzero(np.diff(np.r_[0, col, 0])); spans = [(x0, x1) for x0, x1 in zip(e[::2], e[1::2])]
    groups = []  # 테두리 두 줄을 한 장으로 묶는다
    for x0, x1 in spans:
        if groups and x1 - groups[-1][0] < 480: groups[-1][1] = x1
        else: groups.append([x0, x1])
    groups = [g for g in groups if g[1] - g[0] > 250]; assert len(groups) == 3, (m, groups); out = []
    for x0, x1 in groups: r = np.flatnonzero(ink[:, x0:x1].mean(1) > .5); out.append(im.crop((x0 + 2, r[0] + 2, x1 - 2, r[-1] - 1)).resize((W, H), Image.LANCZOS))
    return out
def ribbon(im, text, blue):  # 띠를 색으로 찾아 기운 방향대로 두 글자를 쓴다
    q = im.resize((W // 4, H // 4)); a = np.asarray(q).astype(int); r, g, b = a[..., 0], a[..., 1], a[..., 2]; m = (b - r > 50) & (b > 90) if blue else (r > 185) & (g < 62) & (b < 62); m[:12] = m[-12:] = False; m[:, :9] = m[:, -9:] = False
    m = np.asarray(Image.fromarray((m * 255).astype("uint8")).filter(ImageFilter.MinFilter(9)).filter(ImageFilter.MinFilter(5))) > 0  # 꽃잎처럼 가는 것은 지운다
    y, x = np.nonzero(m); P = np.stack([x, y], 1).astype(float); c = np.median(P, 0)
    for _ in range(6): d = np.linalg.norm(P - c, axis=1); P2 = P[d < 75]; c = P2.mean(0)
    w, v = np.linalg.eigh(np.cov((P2 - c).T)); ax = v[:, 1]; ax = ax if ax[1] > 0 else -ax; L = math.sqrt(w[1]) * 1.73; ang = math.degrees(math.atan2(ax[0], ax[1]))
    for s, ch in zip((-.46, .4), text):
        t = Image.new("L", (300, 300)); ImageDraw.Draw(t).text((150, 150), ch, font=ImageFont.truetype(BRUSH, 118), fill=255, anchor="mm"); t = t.rotate(ang, Image.BICUBIC); p = (c + ax * L * s) * 4; im.paste((250, 246, 234) if blue else (26, 20, 20), (int(p[0]) - 150, int(p[1]) - 150), t)
    return im
def gwang(im, x, y):  # 광 표시
    k = 4; t = Image.new("RGBA", (140 * k, 140 * k)); d = ImageDraw.Draw(t); d.ellipse((4 * k, 4 * k, 136 * k, 136 * k), fill=(250, 246, 234)); d.ellipse((11 * k, 11 * k, 129 * k, 129 * k), fill=(206, 26, 30)); d.text((70 * k, 68 * k), "光", font=ImageFont.truetype(HANJA, 84 * k), fill=(250, 246, 234), anchor="mm"); t = t.resize((140, 140), Image.LANCZOS); im.paste(t, (x - 70, y - 70), t); return im
def put(i, im): sheet.paste(im, (i % 7 * W, i // 7 * H))
cards = {m: crop(m) for m in range(1, 11)}
for m, c in cards.items():
    if m in (1, 2, 3): ribbon(c[1], "홍단", False)
    if m in (6, 9, 10): ribbon(c[1], "청단", True)
    if m in (1, 3, 8): gwang(c[0], W - 118, H - 124)
    if m == 9: d = ImageDraw.Draw(c[0]); d.text((228, 812), "壽", font=ImageFont.truetype(HANJA, 120), fill=(240, 196, 62), anchor="mm")
    put((m - 1) * 2, c[0]); put((m - 1) * 2 + 1, c[1])
a = np.ones((H, W, 3), np.float32) * (176, 24, 30); g = np.random.default_rng(2).random((H, W)) - .5; a *= 1 + g[..., None] * .1; back = Image.fromarray(a.clip(0, 255).astype("uint8")).filter(ImageFilter.GaussianBlur(.8)); ImageDraw.Draw(back).rectangle((14, 14, W - 15, H - 15), outline=(142, 16, 22), width=5); put(20, back)
for i, m in enumerate((1, 3, 5, 6, 7, 9, 10)): put(21 + i, cards[m][2])
sheet.save(OUT)
if len(sys.argv) > 1: sheet.resize((1600, 1600), Image.LANCZOS).save(sys.argv[1])
