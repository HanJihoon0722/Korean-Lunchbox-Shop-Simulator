# 화투 마흔여덟 장 그림(Hwatu/hwatu_sheet.webp)에서 필요한 장을 잘라 또렷하게 키우고 한 장의 그림으로 모으는 스크립트
# 칸 0~19는 섯다 패((달 - 1) * 2 + 0이나 1), 20은 뒷면, 21~27은 바닥에 깔 피다. 원본은 달마다 네 장씩 가로로 놓여 있다
import sys
import numpy as np
from PIL import Image, ImageDraw, ImageFilter
R = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"; SRC = R + "ArtSource/Textures/Hwatu/hwatu_sheet.webp"; OUT = R + "Assets/05. Art/Models/Environment/T_Den_Hwatu_BC.png"
W, H, S = 584, 960, 4096; src = Image.open(SRC).convert("RGBA"); A = np.asarray(src)[..., 3] > 128
def runs(m, least=60): e = np.flatnonzero(np.diff(np.r_[0, m.astype(int), 0])); return [(a, b) for a, b in zip(e[::2], e[1::2]) if b - a > least]
def boxes():  # 투명한 틈으로 카드 자리를 찾는다. 줄마다 높이가 조금씩 달라 열을 먼저 나눈다
    out = {}
    for i, (x0, x1) in enumerate(runs(A.mean(0) > .5)):
        for j, (y0, y1) in enumerate(runs(A[:, x0:x1].mean(1) > .5)): out[j, i] = (x0, y0, x1, y1)
    assert len(out) == 48, len(out); return out
B = boxes()
def sharp(im, k):  # 크게 늘인 뒤 가장자리의 섞인 색을 양쪽 색 가운데 가까운 쪽으로 몰아 선을 또렷하게 한다
    b = im.resize((im.width * k, im.height * k), Image.BICUBIC)
    for _ in range(3):
        a = np.asarray(b, np.float32); lum = a @ np.array([.3, .59, .11], np.float32); P = np.pad(a, ((3, 3), (3, 3), (0, 0)), "edge"); L = np.pad(lum, 3, "edge"); hi, lo, ch, cl = lum.copy(), lum.copy(), a.copy(), a.copy()
        for dy, dx in ((-3, 0), (3, 0), (0, -3), (0, 3), (-2, -2), (2, 2), (-2, 2), (2, -2)):
            l = L[3 + dy:3 + dy + a.shape[0], 3 + dx:3 + dx + a.shape[1]]; c = P[3 + dy:3 + dy + a.shape[0], 3 + dx:3 + dx + a.shape[1]]; m = l > hi; hi[m] = l[m]; ch[m] = c[m]; m = l < lo; lo[m] = l[m]; cl[m] = c[m]
        up = np.linalg.norm(a - ch, axis=-1) < np.linalg.norm(a - cl, axis=-1); b = Image.fromarray(np.where(up[..., None], ch, cl).astype("uint8")).filter(ImageFilter.GaussianBlur(1.2))
    return b
def card(month, n):
    j, i = (month - 1) // 2, (month - 1) % 2 * 4 + n; x0, y0, x1, y1 = B[j, i]; im = src.crop((x0 + 1, y0 + 1, x1 - 1, y1 - 1)); g = Image.new("RGBA", im.size, (230, 0, 18, 255)); g.alpha_composite(im); im = sharp(g.convert("RGB"), 8).resize((W, H), Image.LANCZOS)
    a = np.asarray(im, np.float32); w = (a.min(-1) > 225)[..., None]; return Image.fromarray(np.where(w, a * (1, .985, .95), a).clip(0, 255).astype("uint8"))  # 흰 바탕만 살짝 누렇게
sheet = Image.new("RGB", (S, S), (196, 14, 26)); put = lambda i, im: sheet.paste(im, (i % 7 * W, i // 7 * H))
for m in range(1, 11): put((m - 1) * 2, card(m, 0)); put((m - 1) * 2 + 1, card(m, 1))
a = np.ones((H, W, 3), np.float32) * (176, 24, 30); g = np.random.default_rng(2).random((H, W)) - .5; a *= 1 + g[..., None] * .1; back = Image.fromarray(a.clip(0, 255).astype("uint8")).filter(ImageFilter.GaussianBlur(.8)); ImageDraw.Draw(back).rectangle((14, 14, W - 15, H - 15), outline=(142, 16, 22), width=5); put(20, back)
for i, m in enumerate((1, 3, 5, 6, 7, 9, 10)): put(21 + i, card(m, 2))
sheet.save(OUT)
if len(sys.argv) > 1: o = Image.new("RGB", (1700, 1600)); o.paste(sheet.resize((1100, 1100), Image.LANCZOS), (0, 0)); o.paste(sheet.crop((0, 0, 584, 960)), (1110, 0)); o.save(sys.argv[1])
