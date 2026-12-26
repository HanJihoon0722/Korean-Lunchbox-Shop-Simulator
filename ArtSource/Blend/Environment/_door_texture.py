# 뒷문의 흰 칠 철판 그림(T_Env_SteelDoor_BC)을 그린다. 왼쪽 반이 앞면, 오른쪽 반이 뒷면이고, 반마다 가로 .91m, 세로 2.1m다. 나뭇결처럼 보이는 세로 얼룩은 넣지 않는다
import random, sys
from PIL import Image, ImageDraw, ImageFilter, ImageChops
W, H = 2048, 2048; HW = W // 2; rng = random.Random(11); im = Image.new("RGB", (W, H), (233, 234, 232))
OUT = sys.argv[1] if len(sys.argv) > 1 else "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/Assets/05. Art/Models/Environment/T_Env_SteelDoor_BC.png"
sx, sy = HW / .91, H / 2.1  # 1m의 픽셀 수
def tint(m, c): im.paste(ImageChops.multiply(im, Image.new("RGB", (W, H), c)), mask=m)
def cloud(n, amt):  # 구름 같은 얼룩. 0~amt
    m = Image.new("L", (n, n)); m.putdata([rng.randint(0, 255) for _ in range(n * n)]); return m.resize((W, H), Image.BICUBIC).point(lambda v: int(max(0, v - 128) / 127 * amt * 255))
tint(cloud(6, .3), (238, 236, 228)); tint(cloud(22, .22), (236, 234, 228)); tint(cloud(700, .05), (150, 150, 150))
def dirt(k, box, n, r, blur, amt, c):
    m = Image.new("L", (W, H), 0); d = ImageDraw.Draw(m)
    for _ in range(n): x, y, q = k + rng.uniform(box[0], box[2]) * sx, H - rng.uniform(box[1], box[3]) * sy, rng.uniform(*r); d.ellipse((x - q * sx, y - q * sy, x + q * sx, y + q * sy), fill=rng.randint(80, 255))
    m = m.filter(ImageFilter.GaussianBlur(blur)); m.paste(0, (0, 0, k, H)); m.paste(0, (k + HW, 0, W, H)); tint(m.point(lambda v: int(v * amt)), c)
def chip(d, x, y, r):  # 칠이 벗겨져 녹이 드러난 자국. 가장자리가 들쭉날쭉하다
    p = [(x + r * rng.uniform(.45, 1.2) * sx * a, y + r * rng.uniform(.45, 1.2) * sy * b) for a, b in ((1, 0), (.7, .7), (0, 1), (-.7, .7), (-1, 0), (-.7, -.7), (0, -1), (.7, -.7))]
    d.polygon(p, fill=rng.choice([(142, 92, 62), (122, 78, 54), (160, 112, 78)])); q = r * .5; d.ellipse((x - q * sx, y - q * sy, x + q * sx, y + q * sy), fill=(96, 62, 46))
for k in (0, HW):
    dirt(k, (0, 0, .91, .07), 60, (.02, .06), 22, .5, (190, 180, 164)); dirt(k, (.02, .85, .2, 1.25), 24, (.015, .045), 24, .32, (196, 190, 178)); dirt(k, (0, .1, .91, .6), 12, (.03, .07), 40, .22, (214, 208, 196))
    d = ImageDraw.Draw(im)
    for _ in range(26): chip(d, k + rng.uniform(.01, .9) * sx, H - abs(rng.gauss(0, .035)) * sy - 8, rng.uniform(.0012, .0045))  # 밑단
    for _ in range(12): chip(d, k + rng.choice([.012, .898]) * sx + rng.uniform(-4, 4), H - rng.uniform(.05, 2.0) * sy, rng.uniform(.001, .0032))  # 옆 모서리
    for _ in range(9): chip(d, k + rng.uniform(.04, .88) * sx, H - rng.uniform(.15, 1.1) * sy, rng.uniform(.0007, .0018))
    for _ in range(16):  # 긁힌 자국. 방향이 제각각이다
        x, y, a, l = k + rng.uniform(.05, .84) * sx, H - rng.uniform(.12, 1.15) * sy, rng.uniform(-.9, .9), rng.uniform(.01, .06); d.line((x, y, x + l * sx, y + l * a * sy), fill=rng.choice([(196, 194, 188), (176, 172, 164), (168, 140, 116)]), width=rng.choice([1, 2, 2]))
im.save(OUT)
