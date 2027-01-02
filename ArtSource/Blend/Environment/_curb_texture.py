# 차도 연석의 화강암 텍스처(T_Env_Curb_BC, 4096 x 512)를 그리는 스크립트. 가로 4m에 1m짜리 돌 네 개, 세로 0.5m다. 가로로 이어 붙는다
import os
import numpy as np
from PIL import Image
W, H, K = 4096, 512, 1024  # K는 1m의 픽셀 수
R = np.random.default_rng(7); FX, FY = np.meshgrid(np.fft.rfftfreq(W), np.fft.fftfreq(H))
def noise(s):  # 흐림 s픽셀인 잡음. 평균 0, 표준편차 1이고 상하좌우가 이어진다
    n = np.fft.irfft2(np.fft.rfft2(R.normal(size=(H, W))) * np.exp(-2 * (np.pi * s) ** 2 * (FX ** 2 + FY ** 2)), s=(H, W)); return n / n.std()
v = 158 + 9 * noise(.8) + 9 * noise(1.9) + 3 * noise(14) + 3.5 * noise(70)
v -= 46 * np.clip(noise(1.7) - 1.35, 0, 1)   # 검은 운모 알갱이
v += 34 * np.clip(noise(2.1) - 1.45, 0, 1)   # 흰 석영 알갱이
v -= 40 * np.clip(noise(4.5) - 3.1, 0, 1)    # 드문드문 팬 자국
x = np.arange(W); v *= np.array([1.0, .955, 1.03, .98])[x // K]  # 돌마다 조금 다른 밝기
d = np.minimum(x % K, K - x % K) + .9 * noise(6)[:1, :]; v *= 1 - .58 * np.clip((5.5 - d) / 2.5, 0, 1) - .1 * np.clip((22 - d) / 20, 0, 1)  # 돌 사이 이음매와 닳은 가장자리
im = np.clip(np.stack([v * .992, v, v * 1.0], -1), 0, 255).astype(np.uint8)
Image.fromarray(im).save(os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../../Assets/05. Art/Models/Environment/T_Env_Curb_BC.png"))
