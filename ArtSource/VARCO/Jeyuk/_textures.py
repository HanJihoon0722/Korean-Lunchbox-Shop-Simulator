# 구운 제육 색을 다듬고, 덜 익은 팬 고기 색과 냉동 제육 팩 겉면 텍스처를 만든다 (_build.py로 새로 구운 뒤 한 번만 실행한다. 일부만 새로 구웠으면 그 이름을, 팩만 다시 만들면 pack을 인자로 준다)
import os, sys, numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
H = os.path.dirname(os.path.abspath(__file__)); A = os.path.join(H, "../../../Assets"); F = os.path.join(A, "07. Materials/Food"); rng = np.random.default_rng(7)
load = lambda n: np.asarray(Image.open(os.path.join(F, n)).convert("RGB")).astype(float) / 255
def save(a, p): Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)).save(p)
def noise(n, cells, seed):
    r = np.random.default_rng(seed); return np.asarray(Image.fromarray((r.random((cells, cells)) * 255).astype(np.uint8)).resize((n, n), Image.BICUBIC)).astype(float)[..., None] / 255
# 사진 속 제육처럼 주황을 줄이고 붉게
for n in [x for x in sys.argv[1:] if x != "pack"] or (() if "pack" in sys.argv else ("Jeyuk", "JeyukPan", "JeyukFill")):
    a = load(f"T_Food_{n}_BC.png"); red = np.clip((a[..., 0] - a[..., 1]) * 3 - .3, 0, 1)[..., None]; save(a * (1 - red * (1 - np.array([.93, .74, .70]))), os.path.join(F, f"T_Food_{n}_BC.png"))
def raw(a):
    """익은 고기 색을 분홍빛 생고기에 양념이 군데군데 묻은 색으로 바꾼다. 양파와 파는 거의 그대로 둔다."""
    n = a.shape[0]; L = (a @ np.array([.4, .45, .15]))[..., None]; m = L > .03; lo, hi = np.percentile(L[m], 5), np.percentile(L[m], 95); t = np.clip((L - lo) / (hi - lo), 0, 1)
    meat = np.array([.62, .27, .26]) + (np.array([.96, .69, .66]) - np.array([.62, .27, .26])) * t; sauce = np.array([.50, .10, .07]) + (np.array([.86, .33, .24]) - np.array([.50, .10, .07])) * t
    s = np.clip((noise(n, 14, 3) * .6 + noise(n, 40, 4) * .4 - .43) * 6, 0, 1); body = meat * (1 - s) + sauce * s
    red = np.clip((a[..., 0] - a[..., 1]) * 4 - .35, 0, 1)[..., None]; return body * red + np.clip(a * 1.08, 0, 1) * (1 - red)
pan = raw(load("T_Food_JeyukPan_BC.png")); save(pan, os.path.join(F, "T_Food_JeyukPan_Raw_BC.png"))
# 팩. 위에서 본 평면 UV이고 왼쪽이 봉합 날개다. 투명 비닐 속에 성에 낀 생제육이 꽉 차 보인다
N = 1024; fill = pan; a = np.asarray(Image.fromarray((np.clip(fill, 0, 1) * 255).astype(np.uint8)).crop((150, 150, 874, 874)).resize((N, N), Image.LANCZOS)).astype(float) / 255
frost = np.clip(noise(N, 6, 5) * .5 + noise(N, 30, 6) * .3 + noise(N, 160, 8) * .35 - .42, 0, 1); a = a * (1 - frost * .8) + np.array([.90, .94, .97]) * frost * .8
yy, xx = np.mgrid[0:N, 0:N] / N; edge = np.minimum.reduce([xx - .10, 1 - xx, yy, 1 - yy]); film = np.clip(1 - edge / .035, 0, 1)[..., None]       # 가장자리는 고기가 없는 비닐
a = a * (1 - film * .85) + np.array([.86, .89, .91]) * film * .85
streak = np.clip(noise(N, 9, 11) - .68, 0, 1) * 1.1; a = a + streak * .35
def pack(a, name):
    img = Image.fromarray((np.clip(a, 0, 1) * 255).astype(np.uint8)); d = ImageDraw.Draw(img)
    d.rectangle([0, 0, 92, N], fill=(178, 30, 28)); d.rectangle([92, 0, 102, N], fill=(245, 238, 222))
    # 라벨은 눕혀 그린 뒤 봉합 쪽이 위가 되게 돌린다
    font = lambda s: ImageFont.truetype(os.path.join(A, "08. Fonts/BMJUA_ttf.ttf"), s)
    lab = Image.new("RGBA", (560, 300), (0, 0, 0, 0)); q = ImageDraw.Draw(lab); q.rounded_rectangle([0, 0, 559, 299], 34, fill=(178, 30, 28)); q.rounded_rectangle([12, 12, 547, 287], 26, outline=(245, 238, 222), width=5)
    q.text((280, 118), "양념 제육", font=font(118), fill=(255, 246, 226), anchor="mm"); q.text((280, 226), "냉동  20인분", font=font(50), fill=(250, 205, 90), anchor="mm")
    lab = lab.rotate(90, expand=True); img.paste(lab, (300, N // 2 - lab.size[1] // 2), lab)
    img.save(os.path.join(A, "07. Materials/Packaging", name + ".png"))
pack(a, "T_Pack_JeyukBag_BC")
# 빈 팩은 고기 없이 양념만 조금 남은 비닐이다
left = np.clip(noise(N, 7, 21) * .5 + noise(N, 40, 22) * .5 - .55, 0, 1) * 1.6; pack(np.array([.84, .86, .88]) * (.94 + .08 * noise(N, 20, 23)) * (1 - left) + np.array([.72, .24, .18]) * left, "T_Pack_JeyukBagEmpty_BC")
