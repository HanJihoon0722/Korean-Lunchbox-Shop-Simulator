# 가로수 껍질 그림(T_Env_Bark_BC, _N)을 그리는 스크립트. 가로세로로 이어지고 세로로 길게 갈라진 틈이 있다. 프로젝트 폴더에서 실행한다
import numpy as np
from PIL import Image
OUT = "Assets/05. Art/Models/Environment/T_Env_Bark_"; N = 1024; rng = np.random.default_rng(7)
def noise(fx, fy, p=1.0):  # 이어지는 얼룩. fx, fy는 가로와 세로의 잘기다
    k = np.fft.fftfreq(N) * N; X, Y = np.meshgrid(k / fx, k / fy); a = np.real(np.fft.ifft2(np.fft.fft2(rng.standard_normal((N, N))) * np.exp(-(X ** 2 + Y ** 2) / 2) * (1 + X ** 2 + Y ** 2) ** (p / 4))); return (a - a.mean()) / a.std()
def cut(fx, fy, w): return np.clip(np.abs(noise(fx, fy, -1)) / w, 0, 1)  # 얼룩이 0을 지나는 선을 따라 난 틈. 세로로 길고 구불구불하다
big = cut(7, 1.3, .55) * (.45 + .55 * cut(13, 2.2, .4)); small = cut(30, 5, .5); fine = noise(150, 16, 1)
h = .66 * big ** .6 + .2 * small ** .7 * big + .05 * fine * (.4 + .6 * big) + .05 * noise(12, 6); h = (h - h.min()) / (h.max() - h.min())
t = np.clip((h - .1) / .62, 0, 1)[..., None]; c = np.array([52, 42, 35]) * (1 - t) + np.array([134, 118, 101]) * t; c *= (1 + .07 * noise(6, 4) + .05 * fine)[..., None]
m = np.clip(noise(5, 4) - .9, 0, 1)[..., None] * t * .45; c = c * (1 - m) + np.array([128, 134, 112]) * m  # 옅은 이끼
Image.fromarray(np.dstack([np.clip(c, 0, 255), 18 + 14 * t[..., 0]]).astype(np.uint8), "RGBA").save(OUT + "BC.png")
k = 26; n = np.dstack([-(np.roll(h, -1, 1) - np.roll(h, 1, 1)) * k / 2, (np.roll(h, -1, 0) - np.roll(h, 1, 0)) * k / 2, np.ones((N, N))]); n /= np.linalg.norm(n, axis=2, keepdims=True); Image.fromarray(((n * .5 + .5) * 255).astype(np.uint8)).save(OUT + "N.png")
