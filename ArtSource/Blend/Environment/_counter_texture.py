# 주문 받는 카운터의 나무 앞판, 나무 상판, 철 상판 텍스처를 그리는 스크립트. 색은 예전 단색 재질과 같고 결만 은은하게 얹는다
import numpy as np
from PIL import Image
from _street_extra_textures import Field, ss, slope
OUT = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/Assets/05. Art/Models/Furniture/T_Furn_Counter"
WOOD, STEEL = np.array([200., 149, 94]), np.array([184., 188, 191])
def save(c, h, name, k):
    Image.fromarray(c.clip(0, 255).astype(np.uint8)).save(OUT + name + "_BC.png"); gx, gy = slope(h); n = np.stack([-gx * k, gy * k, np.ones_like(h)], -1); n /= np.linalg.norm(n, axis=-1, keepdims=True); Image.fromarray(((n * .5 + .5) * 255).astype(np.uint8)).save(OUT + name + "_N.png")
def grain(f, along):  # 길게 뻗은 나뭇결. along이면 가로, 아니면 세로
    a = lambda s, l: f.noise(l, s) if along else f.noise(s, l)
    return .5 * a(1.1, 90) + .8 * a(3.5, 220) + .9 * a(16, 300)
def front():  # 2.36 x 0.86m. 판 두 장이고, 판 사이에 가는 틈이 있다
    W, H = 2048, 768; c = np.zeros((H, W, 3)); g = np.zeros((H, W)); Y, X = np.mgrid[0:H, 0:W]
    for i, s in enumerate((21, 34)): f = Field(W, H, s); g[:, i * 1024:(i + 1) * 1024] = grain(f, False)[:, :1024]
    tone = np.where(X < 1024, 1.012, .988); c[:] = WOOD; c *= (tone * (1 + .030 * g))[..., None]; pore = ss(Field(W, H, 5).noise(.7, 14), 1.9, 3); c *= (1 - .10 * pore)[..., None]
    d = np.minimum(X % 1024, 1023 - X % 1024); gap = 1 - ss(d, 1.2, 3.2); c *= (1 - .55 * gap)[..., None]; f = Field(W, H, 9); low = ss(Y, 560, 768); c *= (1 - .10 * low - .05 * low * ss(f.noise(30), 0, 2))[..., None]
    scuff = ss(f.noise(26, 1.6), 2.3, 3.2) * ss(Y, 420, 700); c = c + (np.array([226., 190, 146]) - c) * (.28 * scuff)[..., None]; save(c, .10 * g - 1.6 * gap - .25 * pore, "Front", 1.0)
def top():  # 1.4 x 0.68m. 가로결
    W, H = 1024, 512; f = Field(W, H, 47); g = grain(f, True); pore = ss(f.noise(14, .7), 1.9, 3); c = np.ones((H, W, 3)) * WOOD; c *= (1 + .030 * g - .09 * pore + .012 * f.noise(60))[..., None]; save(c, .10 * g - .22 * pore, "Top", 1.0)
def steel():  # 1.5 x 0.68m. 가는 헤어라인과 옅은 긁힘
    W, H = 1024, 512; f = Field(W, H, 63); g = .7 * f.noise(60, .6) + .5 * f.noise(140, 1.6); s = ss(f.noise(22, .6), 2.6, 3.4); c = np.ones((H, W, 3)) * STEEL; c *= (1 + .020 * g + .05 * s + .015 * f.noise(50))[..., None]; save(c, .05 * g + .12 * s, "Steel", 1.0)
front(); top(); steel()
