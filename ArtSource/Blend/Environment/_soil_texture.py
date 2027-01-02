# 가로수 밑 흙 텍스처(T_Env_Soil_BC, _N, 1024, 1 x 1m)를 그리는 스크립트. 상하좌우로 이어진다. 마른 흙에 덩어리, 자갈, 낙엽, 잔가지가 섞여 있다
import os
import numpy as np
from PIL import Image, ImageDraw
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../../Assets/05. Art/Models/Environment/T_Env_Soil_"); N = 1024
R = np.random.default_rng(21); FX, FY = np.meshgrid(np.fft.rfftfreq(N), np.fft.fftfreq(N)); F2 = FX ** 2 + FY ** 2
def blur(a, s): return np.fft.irfft2(np.fft.rfft2(a) * np.exp(-2 * (np.pi * s) ** 2 * F2), s=(N, N))
def noise(s): n = blur(R.normal(size=(N, N)), s); return n / n.std()
def mix(a, b, t): return a + (b - a) * t[..., None]
ss = lambda v, a, b: np.clip((v - a) / (b - a), 0, 1)
h = 1.3 * noise(60) + 1.1 * noise(18) + 1.2 * ss(noise(7), .2, 1.6) + 1.0 * ss(noise(3.2), .3, 1.8) + .45 * noise(1.3)  # 높이(픽셀 단위에 가깝다)
wet = ss(noise(75) + .5 * noise(16), -1.1, 1.4); c = mix(np.array([128., 106, 82]), np.array([88., 69, 52]), wet); c = mix(c, np.array([146., 128, 104]), .55 * ss(noise(26) + .4 * noise(4), .7, 2.0)); c *= (1 + .07 * noise(1.1) + .05 * noise(3))[..., None]
def spot(x, y, r):  # 이어지는 좌표로 작은 창을 잘라 쓴다
    k = np.arange(-r, r + 1); return np.ix_((y + k) % N, (x + k) % N), np.meshgrid(k, k)
for _ in range(620):  # 자갈과 흙덩이
    r = int(np.clip(R.lognormal(1.35, .5), 2, 15)); i, (u, v) = spot(*R.integers(0, N, 2), r + 4); a = R.uniform(0, 3.14); p, q = u * np.cos(a) + v * np.sin(a), v * np.cos(a) - u * np.sin(a); e = (np.abs(p / r) ** 2.3 + np.abs(q / (r * R.uniform(.6, .95))) ** 2.3) + .12 * np.sin(3 * np.arctan2(q, p) + a * 5)
    m = ss(-e, -1.05, -.85); dome = np.sqrt(np.clip(1 - e, 0, 1)); h[i] = h[i] * (1 - m) + m * (h[i].mean() + r * .55 * dome); col = np.array([(150, 140, 126), (122, 112, 102), (134, 112, 88), (104, 84, 64), (104, 84, 64)][R.integers(5)]) * R.uniform(.85, 1.1); c[i] = mix(c[i], col * (1 + .05 * R.normal(size=m.shape))[..., None], m * .9)
def stamp(pts, width, col, lift, vein=None):  # 낙엽과 잔가지. 가장자리를 넘으면 반대쪽에 잇는다
    global c, h
    im = Image.new("L", (N * 2, N * 2)); d = ImageDraw.Draw(im)
    d.line(pts, fill=255, width=width, joint="curve") if width else d.polygon(pts, fill=255)
    vm = Image.new("L", (N * 2, N * 2)); vein and ImageDraw.Draw(vm).line(vein, fill=255, width=2)
    f = lambda z: (lambda q: np.maximum.reduce([q[:N, :N], q[N:, :N], q[:N, N:], q[N:, N:]]))(np.asarray(z, float) / 255); m = np.clip(blur(f(im), .7), 0, 1); sh = np.clip(np.roll(blur(f(im), 3), (4, 3), (0, 1)) - m, 0, 1)
    c *= (1 - .5 * sh)[..., None]; c = mix(c, np.array(col) * (1 + .06 * noise(5))[..., None], m); c *= (1 - .28 * blur(f(vm), .6))[..., None]; h = h * (1 - m) + m * (blur(h, 9) + lift)
for k in range(15):
    x, y = R.integers(0, N, 2); a = R.uniform(0, 6.28); L = R.uniform(26, 46); w = L * R.uniform(.34, .5); t = np.linspace(0, 1, 15); side = w * np.sin(np.pi * t ** .8) * (1 + .1 * np.sin(t * 40)); bend = R.uniform(-.25, .25) * L * np.sin(np.pi * t)
    P = [((t_ - .5) * 2 * L, b + s) for t_, s, b in zip(t, side, bend)] + [((t_ - .5) * 2 * L, b - s) for t_, s, b in zip(t[::-1], side[::-1], bend[::-1])]; g = lambda p: (float(x + p[0] * np.cos(a) - p[1] * np.sin(a)) + 100, float(y + p[0] * np.sin(a) + p[1] * np.cos(a)) + 100)
    stamp([g(p) for p in P], 0, [(138, 98, 56), (116, 78, 46), (150, 118, 70), (98, 72, 48), (112, 104, 58)][k % 5], 3, [g(((t_ - .5) * 2.2 * L, b)) for t_, b in zip(t, bend)])
for k in range(11):
    x, y = R.integers(100, N, 2); a = R.uniform(0, 6.28); L = R.uniform(40, 120); stamp([(float(x + s * L * np.cos(a + .25 * np.sin(s * 5))), float(y + s * L * np.sin(a + .25 * np.sin(s * 5)))) for s in np.linspace(0, 1, 7)], int(R.integers(2, 5)), (84, 64, 48), 3)
c *= (1 - .42 * ss(blur(h, 5) - h, .3, 4.5))[..., None]; gx, gy = (np.roll(h, -1, 1) - np.roll(h, 1, 1)) / 2, (np.roll(h, -1, 0) - np.roll(h, 1, 0)) / 2
c *= (1 - .10 * np.clip(gx + gy, -1.5, 1.5))[..., None]
Image.fromarray(np.clip(c, 0, 255).astype(np.uint8)).save(OUT + "BC.png")
n = np.stack([-gx * .8, gy * .8, np.ones_like(gx)], -1); n /= np.linalg.norm(n, axis=-1, keepdims=True); Image.fromarray(((n * .5 + .5) * 255).astype(np.uint8)).save(OUT + "N.png")
