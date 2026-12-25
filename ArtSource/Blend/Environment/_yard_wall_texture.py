# 뒷마당 낮은 담의 노출 콘크리트 텍스처(가로 4.8m x 세로 1.2m, 가로로 이어짐)를 만드는 블렌더 스크립트
import os
import bpy
import numpy as np

W, H = 4096, 1024                       # 1m에 853픽셀
OUT = r"C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/Assets/05. Art/Models/Environment/"
rng = np.random.default_rng(7)
PX = W / 4.8
yy, xx = np.mgrid[0:H, 0:W].astype(np.float32)     # y = 0이 담 밑
ym, xm = yy / PX, xx / PX

_fy = np.fft.fftfreq(H)[:, None] * H
_fx = np.fft.rfftfreq(W)[None, :] * W


def noise(size_m, spread=1.0, stretch=1.0):
    """size_m 크기의 얼룩이 나오는 잡음(평균 0, 표준 편차 1). stretch가 크면 세로로 길다."""
    f = np.sqrt((_fx / 4.8) ** 2 + (_fy / 1.2 * stretch) ** 2) * size_m
    band = np.exp(-(np.log(np.maximum(f, 1e-6)) ** 2) / (2 * spread ** 2))
    band[0, 0] = 0
    n = np.fft.irfft2(np.fft.rfft2(rng.standard_normal((H, W))) * band, s=(H, W))
    return ((n - n.mean()) / n.std()).astype(np.float32)


def smooth(a, b, v):
    t = np.clip((v - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def dist_x(c):
    d = np.abs(xm - c)
    return np.minimum(d, 4.8 - d)


tone = np.zeros((H, W), np.float32)     # 밝기 변화
height = np.zeros((H, W), np.float32)   # 높이(m)

# 큰 얼룩, 중간 구름무늬, 고운 모래알
tone += noise(0.9, .5) * .022 + noise(0.22, .6) * .020 + noise(0.05, .6) * .012 + noise(0.008, .5) * .016
height += noise(0.35, .5) * .0006 + noise(0.03, .6) * .00022 + noise(0.007, .5) * .00016

# 거푸집 판 이음선(1.2m 간격)과 판마다 조금 다른 색
wob = noise(0.3, .5)[:, :1] * .0012
for i, c in enumerate((0.0, 1.2, 2.4, 3.6)):
    shade = (-.014, .016, -.004, .010)[i]
    inside = ((xm - c) % 4.8) < 1.2
    tone[inside] += shade
    d = dist_x(c) + wob
    gap = 1 - smooth(.0015, .0045, np.abs(d))
    broken = .55 + .45 * smooth(-1, 1, noise(0.35, .5))
    tone -= gap * .10 * broken
    height -= gap * .0022 * broken
    tone += (1 - smooth(.004, .022, d)) * .022

# 거푸집 핀 자리를 메운 동그란 자국
for c in np.arange(.3, 4.8, .6):
    for r in (.33, .87):
        cx, cy = c + rng.uniform(-.008, .008), r + rng.uniform(-.006, .006)
        d = np.hypot(xm - cx, ym - cy)
        disc = 1 - smooth(.0145, .016, d)
        rim = np.exp(-((d - .0155) / .0016) ** 2)
        tone += disc * rng.uniform(-.075, -.025) - rim * .11
        height -= disc * .0022 + rim * .001

# 기포 구멍
for _ in range(620):
    cx, cy, r = rng.uniform(0, 4.8), rng.uniform(0, 1.2) ** 1.0, rng.gamma(2.0, .00075) + .0008
    r = min(r, .0055)
    x0, y0, k = int(cx * PX), int(cy * PX), int(r * PX * 1.8) + 2
    ys = np.arange(max(0, y0 - k), min(H, y0 + k + 1))
    xs = np.arange(x0 - k, x0 + k + 1)
    d = np.hypot((xs[None, :] - cx * PX) * rng.uniform(.8, 1.2), ys[:, None] - cy * PX) / (r * PX)
    hole = 1 - smooth(.65, 1.1, d)
    ix = np.ix_(ys, xs % W)
    tone[ix] -= hole * .20
    height[ix] -= hole * .0022

# 잔금 두 줄
for sx, sy, ang, ln in ((1.72, 1.2, -1.42, .62), (4.12, 0.0, 1.30, .42)):
    x, y = sx, sy
    crack = np.zeros((H, W), np.float32)
    n = int(ln * PX)
    for i in range(n):
        ang += rng.normal(0, .10)
        ang += (np.sign(ang) * 1.4 - ang) * .02
        x += np.cos(ang) / PX
        y += np.sin(ang) / PX
        py, px = int(y * PX), int(x * PX) % W
        if 0 <= py < H:
            w = 1 - i / n
            crack[py, px] = max(crack[py, px], .35 + .65 * w)
            crack[py, (px + 1) % W] = max(crack[py, (px + 1) % W], .5 * w)
    tone -= crack * .20
    height -= crack * .0015

col = np.stack([.655 + tone, .648 + tone, .628 + tone], -1)

# 위에서 흘러내린 빗물 자국. 자국마다 길이와 폭이 다르다
run = np.zeros((H, W), np.float32)
sway = noise(0.25, .5) * .0025
for _ in range(70):
    c, wd, ln, st = rng.uniform(0, 4.8), rng.gamma(2, .007) + .004, rng.gamma(2.2, .13) + .05, rng.uniform(.15, .8)
    down = 1.2 - ym
    d = np.abs((xm - c + 2.4) % 4.8 - 2.4 + sway) / (wd * (1 - .45 * np.clip(down / ln, 0, 1)))
    run = np.maximum(run, np.exp(-d ** 2) * st * (1 - smooth(.15, 1, down / ln)))
run *= .45 + .55 * smooth(-1.2, 1.2, noise(0.03, .7, 9))
top = (1 - smooth(.0, .055, 1.2 - ym + noise(0.12, .7) * .012)) * .55
dirt = np.clip(np.maximum(run, top), 0, 1)[..., None]
col = col * (1 - dirt * .38) + np.array([.20, .20, .185], np.float32) * dirt * .16

# 밑동의 습기와 옅은 이끼
damp = 1 - smooth(.03, .25, ym + noise(0.25, .6) * .035)
col *= 1 - damp[..., None] * .20
moss = (1 - smooth(.0, .10, ym + noise(0.10, .8) * .028)) * smooth(-.6, 1.8, noise(0.13, .9))
moss = np.clip(moss, 0, 1)[..., None] * .5
col = col * (1 - moss) + np.array([.33, .36, .24], np.float32) * moss
splash = (1 - smooth(.0, .16, ym)) * smooth(.9, 1.9, noise(0.012, .5))
col *= 1 - splash[..., None] * .14

col = np.clip(col, 0, 1)
gx = (np.roll(height, -1, 1) - np.roll(height, 1, 1)) * PX / 2
gy = np.gradient(height, axis=0) * PX
nrm = np.stack([-gx, -gy, np.ones_like(gx)], -1)
nrm /= np.linalg.norm(nrm, axis=-1, keepdims=True)
gloss = np.clip(.12 + damp * .10 + tone * .3, 0, .3)


def save(name, rgb, alpha, data):
    im = bpy.data.images.new(name, W, H, alpha=True)
    if data:
        im.colorspace_settings.is_data = True
    im.alpha_mode = "CHANNEL_PACKED"
    im.pixels.foreach_set(np.dstack([rgb, alpha]).astype(np.float32).ravel())
    im.filepath_raw = os.path.join(OUT, name + ".png")
    im.file_format = "PNG"
    im.save()
    bpy.data.images.remove(im)


save("T_Env_YardWall_BC", col, gloss, False)
save("T_Env_YardWall_N", nrm * .5 + .5, np.ones((H, W), np.float32), True)
print("ok", float(col.mean()), float(col.min()), float(col.max()))
