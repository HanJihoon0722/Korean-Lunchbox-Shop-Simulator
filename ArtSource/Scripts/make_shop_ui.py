# 구매 앱 화면의 재질과 버튼 그림(리넨 결 카드, 빨강과 초록 원 버튼, 스크롤바)을 그린다
import numpy as np, sys
from PIL import Image, ImageDraw, ImageFilter
O = sys.argv[1] + '/T_UI_Shop_'; S = 4
rng = np.random.default_rng(7)

def linen(n=256):  # 가로실과 세로실이 엇갈리는 이어 붙는 결. 0.93~1의 밝기
    y, x = np.mgrid[0:n, 0:n]; k = 2 * np.pi / 8
    weave = np.where((x // 8 + y // 8) % 2 == 0, np.cos(x * k) , np.cos(y * k))
    warp = np.repeat(rng.normal(0, 1, (1, n // 4)), 4, 1); weft = np.repeat(rng.normal(0, 1, (n // 4, 1)), 4, 0)
    noise = rng.normal(0, 1, (n, n)); f = np.fft.fft2(noise); fr = np.hypot(*np.meshgrid(np.fft.fftfreq(n), np.fft.fftfreq(n))); noise = np.fft.ifft2(f * np.exp(-(fr / .12) ** 2)).real; noise /= noise.std()
    v = .5 * weave + .35 * (warp + weft) + .35 * noise
    return np.clip(.968 + .013 * v, .92, 1)
L = linen()

def rr(size, box, r, fill=255):  # 네 배로 그려 줄인 둥근 사각 마스크
    m = Image.new('L', (size[0] * S, size[1] * S), 0); ImageDraw.Draw(m).rounded_rectangle([c * S for c in box], r * S, fill=fill)
    return np.asarray(m.resize(size, Image.LANCZOS)).astype(float) / 255
def blur(a, s): return np.asarray(Image.fromarray((a * 255).astype('u1')).filter(ImageFilter.GaussianBlur(s))).astype(float) / 255
def save(name, rgb, a):
    a = np.clip(a, 0, 1); im = np.dstack([np.clip(rgb, 0, 1) * 255, a * 255]).round().astype('u1'); Image.fromarray(im, 'RGBA').save(O + name + '.png'); print(name, im.shape)
def over(rgb, a, shadow, col=(.05, .16, .13)):  # 그림자 위에 얹기
    out = a + shadow * (1 - a); c = (rgb * a[..., None] + np.array(col) * (shadow * (1 - a))[..., None]) / np.maximum(out, 1e-4)[..., None]
    return c, out
def slab(w, h, m, r, tone, sh=.34, down=5, soft=6, hi=.0, lo=.16):  # 위는 밝고 아래는 어두운 테가 둘린 판
    a = rr((w, h), (m, m, w - m - 1, h - m - 1), r); inner = rr((w, h), (m + 3, m + 3, w - m - 4, h - m - 4), r - 3)
    rim = np.clip(a - inner, 0, 1); y = np.linspace(0, 1, h)[:, None]
    t = tone * (1 - rim * (lo * y + .05)) + rim * hi * (1 - y)
    s = blur(np.roll(a, down, 0), soft) * sh
    return over(np.dstack([t] * 3), a, s)

Image.fromarray((np.dstack([L] * 3) * 255).round().astype('u1')).save(O + 'Linen.png')
t = np.roll(np.tile(L, (2, 2)), (64, 64), (0, 1))[:384, :384]
save('Card', *slab(384, 384, 14, 36, t, down=6, soft=6))
g = np.linspace(1.0, .86, 160)[:, None] * np.ones((160, 160)); g[:80] = 1.0; g[80:] = .93  # 위아래 두 톤의 도톰한 버튼
g = blur(g, 14); c, a = slab(160, 160, 10, 34, g, sh=.45, down=6, soft=4, lo=.22); save('Button', c, a)
a = rr((128, 128), (4, 4, 123, 123), 59); i = rr((128, 128), (8, 8, 119, 119), 55); save('Pill', np.dstack([1 - .3 * np.clip(a - i, 0, 1)] * 3), a)

def disc(name, col, sign, dark=.72):
    n = 160; a = rr((n, n), (12, 10, 147, 145), 68); core = rr((n, n), (18, 14, 141, 137), 62); y = np.linspace(0, 1, n)[:, None]; col = np.array(col)
    base = col * dark; face = col[None, None] * (1.10 - .22 * y[..., None]); rgb = base * (1 - core[..., None]) + face * core[..., None]
    gl = rr((n, n), (34, 20, 125, 74), 27); rgb = rgb + .16 * (blur(gl, 5) * core * (1 - y))[..., None]
    m = Image.new('L', (n * S, n * S), 0); d = ImageDraw.Draw(m); cx, cy, l, w = 79.5 * S, 75.5 * S, 33 * S, 8.5 * S
    if sign in '+-': d.rounded_rectangle((cx - l, cy - w, cx + l, cy + w), w, fill=255)
    if sign == '+': d.rounded_rectangle((cx - w, cy - l, cx + w, cy + l), w, fill=255)
    if sign == 'x':
        q = 24 * S
        for s in (1, -1):
            d.line((cx - q, cy - q * s, cx + q, cy + q * s), fill=255, width=int(2 * w * .85))
            for e in (1, -1): r = w * .85; d.ellipse((cx + q * e - r, cy + q * e * s - r, cx + q * e + r, cy + q * e * s + r), fill=255)
    m = np.asarray(m.resize((n, n), Image.LANCZOS)).astype(float) / 255; sh = blur(np.roll(m, 3, 0), 2) * .35 * core; rgb = rgb * (1 - sh[..., None]); rgb = rgb * (1 - m[..., None]) + m[..., None]
    save(name, *over(rgb, a, blur(np.roll(a, 6, 0), 5) * .38))
disc('Plus', (.13, .66, .33), '+'); disc('Minus', (.90, .25, .24), '-'); disc('Remove', (.42, .52, .49), 'x')

a = rr((48, 96), (2, 2, 45, 93), 21); i = rr((48, 96), (5, 6, 42, 91), 18); e = blur(1 - i, 4) * a  # 홈처럼 파인 스크롤 길
save('ScrollTrack', np.dstack([1 - .34 * e] * 3), a)
c, a = slab(48, 96, 5, 18, np.ones((96, 48)), sh=.45, down=2, soft=2, lo=.3); save('ScrollHandle', c, a)
m = np.zeros((40, 32)); 
for y in (6, 18, 30): m[y:y + 4, 4:28] = 1
save('ScrollGrip', np.ones((40, 32, 3)), m)

n = 128; a = rr((n, n), (6, 5, 121, 120), 58); i = rr((n, n), (18, 17, 109, 108), 46); y = np.linspace(0, 1, n)[:, None, None]
rgb = np.array([1, .79, .22]) * (1.06 - .2 * y) * (1 - .16 * np.clip(a - i, 0, 1)[..., None]) ; m = Image.new('L', (n * S, n * S), 0); d = ImageDraw.Draw(m)  # 원화 동전
P = [(36, 42), (49, 86), (63.5, 52), (78, 86), (91, 42)]; d.line([(p[0] * S, p[1] * S) for p in P], fill=255, width=9 * S, joint='curve')
for p in P: d.ellipse([(p[0] - 4.5) * S, (p[1] - 4.5) * S, (p[0] + 4.5) * S, (p[1] + 4.5) * S], fill=255)
for yy in (57, 69): d.rounded_rectangle((29 * S, yy * S, 98 * S, (yy + 6) * S), 3 * S, fill=255)
m = np.asarray(m.resize((n, n), Image.LANCZOS)).astype(float) / 255; rgb = rgb * (1 - m[..., None]) + np.array([.55, .34, .03]) * m[..., None]; save('Coin', *over(rgb, a, blur(np.roll(a, 4, 0), 3) * .4))
m = Image.new('L', (n * S, n * S), 0); d = ImageDraw.Draw(m); f = lambda *v: [q * S for q in v]  # 장바구니
d.line(f(12, 26, 30, 26, 44, 82, 100, 82), fill=255, width=9 * S, joint='curve'); d.polygon(f(35, 38, 114, 38, 103, 72, 44, 72), fill=255)
for x, y in ((12, 26), (100, 82)): d.ellipse(f(x - 4.5, y - 4.5, x + 4.5, y + 4.5), fill=255)
for x in (52, 92): d.ellipse(f(x - 9, 91, x + 9, 109), fill=255)
save('Cart', np.ones((n, n, 3)), np.asarray(m.resize((n, n), Image.LANCZOS)).astype(float) / 255)
# 강조 테두리. 안쪽 모서리 반지름이 26으로, 상점의 버튼과 카드 모서리와 같다
o = rr((96, 96), (1, 1, 94, 94), 32); i = rr((96, 96), (7, 7, 88, 88), 26); save('Frame', np.ones((96, 96, 3)), o - i)
