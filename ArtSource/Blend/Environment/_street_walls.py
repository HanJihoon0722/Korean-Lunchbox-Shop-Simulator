# 거리 건물 벽 재질(타일, 석재 판, 칠한 벽, 골판)과 벽돌 노멀, 빗물 자국 그림을 그리는 스크립트. 프로젝트 폴더에서 실행한다
import random
from PIL import Image, ImageDraw, ImageChops, ImageFilter
OUT = "Assets/05. Art/Models/Environment/"; N = 1024; random.seed(12)
def cloud(cells, lo, hi):  # 이어 붙는 얼룩
    n = Image.new("L", (cells, cells)); n.putdata([random.randint(lo, hi) for _ in range(cells * cells)]); t = Image.new("L", (cells * 3, cells * 3)); [t.paste(n, (i * cells, j * cells)) for i in range(3) for j in range(3)]
    return t.resize((N * 3, N * 3), Image.BICUBIC).crop((N, N, N * 2, N * 2))
def mul(im, *ms):
    for m in ms: im = ImageChops.multiply(im, Image.merge("RGB", (m,) * 3))
    return im
def normal(h, k): # 높이 그림에서 노멀 (유니티, 초록이 위)
    f = lambda a, b: ImageChops.subtract(a, b, 1 / k, 128); return Image.merge("RGB", (f(ImageChops.offset(h, 1, 0), ImageChops.offset(h, -1, 0)), f(ImageChops.offset(h, 0, -1), ImageChops.offset(h, 0, 1)), Image.new("L", h.size, 235)))
def save(nm, im, h, k, sm):
    a = im.copy(); a.putalpha(sm if isinstance(sm, Image.Image) else Image.new("L", im.size, sm)); a.save(OUT + "T_Env_%s_BC.png" % nm); normal(h, k).save(OUT + "T_Env_%s_N.png" % nm)
im = Image.new("RGB", (N, N), (150, 146, 138)); h = Image.new("L", (N, N), 90); d, g = ImageDraw.Draw(im), ImageDraw.Draw(h)
for r in range(64):
    for c in range(-1, 32):
        x = c * 32 + (16 if r % 2 else 0); v = random.gauss(0, 5) - (16 if random.random() < .04 else 0); q = tuple(int(b + v) for b in (222, 217, 204))
        for X in ((x, x + N) if x < 0 else (x,)): d.rectangle((X + 1, r * 16 + 1, X + 30, r * 16 + 14), fill=q); g.rectangle((X + 1, r * 16 + 1, X + 30, r * 16 + 14), fill=170 + random.randint(-12, 12))
save("Tile", mul(im, cloud(6, 215, 255), cloud(24, 236, 255)), h.filter(ImageFilter.GaussianBlur(.7)), 1.1, 135)
im = Image.new("RGB", (N, N)); h = Image.new("L", (N, N), 170); d, g = ImageDraw.Draw(im), ImageDraw.Draw(h)
for r in range(8):
    for c in range(4):
        v = random.gauss(0, 5); d.rectangle((c * 256, r * 128, c * 256 + 255, r * 128 + 127), fill=tuple(int(b + v) for b in (196, 192, 184))); d.rectangle((c * 256, r * 128, c * 256 + 255, r * 128 + 127), outline=(104, 100, 94), width=2); g.rectangle((c * 256, r * 128, c * 256 + 255, r * 128 + 127), outline=60, width=3)
sp = Image.effect_noise((N, N), 34).point(lambda v: min(255, 190 + v // 3)); save("Panel", mul(im, sp, cloud(5, 222, 255)), h.filter(ImageFilter.GaussianBlur(.9)), 1.0, 105)
nz = Image.effect_noise((N, N), 60).filter(ImageFilter.GaussianBlur(1.6)); h = ImageChops.add(nz, cloud(40, 90, 160), 2); im = mul(Image.new("RGB", (N, N), (226, 220, 206)), cloud(5, 205, 255), cloud(18, 228, 255), nz.point(lambda v: min(255, 180 + v // 2))); d, g = ImageDraw.Draw(im), ImageDraw.Draw(h)
for _ in range(5):  # 갈라진 금
    x, y = random.randint(80, 940), random.randint(60, 700)
    for _ in range(26): a, b = x + random.randint(-9, 9), y + random.randint(3, 11); d.line((x, y, a, b), fill=(178, 171, 158), width=1); g.line((x, y, a, b), fill=95, width=1); x, y = a, b
save("Stucco", im, h, 1.6, 30)
im = Image.new("RGB", (N, N)); h = Image.new("L", (N, N)); d, g = ImageDraw.Draw(im), ImageDraw.Draw(h)
for x in range(N): t = abs((x % 32) - 16) / 16; v = min(1, max(0, t * 2 - .5)); d.line((x, 0, x, N), fill=tuple(int(b * (.8 + .2 * v)) for b in (196, 200, 196))); g.line((x, 0, x, N), fill=int(60 + 140 * v))
for y in (0, 512): d.line((0, y, N, y), fill=(120, 122, 118), width=4)
save("Corrugated", mul(im, cloud(6, 205, 255), cloud(30, 236, 255)), h, 1.0, 120)
b = Image.open(OUT + "T_Env_Brick_BC.png").convert("L").filter(ImageFilter.GaussianBlur(.8)); print("벽돌 줄눈 밝기", b.getpixel((2, 2)), "평균", sum(b.resize((32, 32)).getdata()) // 1024)
normal(b, 1.6).save(OUT + "T_Env_Brick_N.png")
G = Image.new("RGBA", (512, 512), (46, 41, 35, 0)); a = Image.new("L", (512, 512))  # 왼쪽 위 빗물, 오른쪽 위 짧은 빗물, 아래 흙 튄 자국
def streak(w, h, n, k):
    m = Image.new("L", (w, h)); q = ImageDraw.Draw(m)
    for _ in range(n):
        x = random.randint(6, w - 8); L = random.uniform(.25, 1) * h; t = random.randint(2, 9); s = random.uniform(.3, 1) * k
        for y in range(int(L)): v = int(255 * s * (1 - y / L) ** 1.3); q.line((x, y, x + t, y), fill=max(v, m.getpixel((x, y))))
    e = Image.new("L", (w, h)); ImageDraw.Draw(e).rectangle((10, 0, w - 11, h - 6), fill=255); return ImageChops.multiply(m.filter(ImageFilter.GaussianBlur(2.2)), e.filter(ImageFilter.GaussianBlur(5)))
a.paste(streak(256, 256, 46, .5), (0, 0)); a.paste(streak(256, 256, 18, .62), (256, 0)); g = Image.linear_gradient("L").resize((512, 256)); n = Image.effect_noise((64, 32), 90).resize((512, 256), Image.BICUBIC); a.paste(ImageChops.multiply(g.point(lambda v: int((v / 255) ** 2.2 * 190)), n.point(lambda v: min(255, 90 + v))), (0, 256))
G.putalpha(a); G.save(OUT + "T_Env_Grime_BC.png")
