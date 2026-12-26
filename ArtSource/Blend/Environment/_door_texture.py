# 뒷문의 흰 칠 철판 그림(T_Env_SteelDoor_BC)을 그린다. 왼쪽 반이 앞면, 오른쪽 반이 뒷면이다
import random
from PIL import Image, ImageDraw, ImageFilter, ImageChops
W, H = 1024, 1024; rng = random.Random(7); im = Image.new("RGB", (W, H), (226, 227, 224))
def blot(n, size, box, blur, amt, tint):  # 흐린 얼룩을 곱한다
    m = Image.new("L", (W, H), 0); d = ImageDraw.Draw(m)
    for _ in range(n): x, y = rng.uniform(box[0], box[2]), rng.uniform(box[1], box[3]); a, b = rng.uniform(*size[0]), rng.uniform(*size[1]); d.ellipse((x - a, y - b, x + a, y + b), fill=rng.randint(60, 255))
    m = m.filter(ImageFilter.GaussianBlur(blur)).point(lambda v: int(v * amt)); im.paste(ImageChops.multiply(im, Image.new("RGB", (W, H), tint)), mask=m)
for k in (0, 512):
    blot(40, ((30, 90), (30, 120)), (k, 0, k + 512, H), 40, .22, (232, 230, 222)); blot(60, ((2, 5), (40, 160)), (k, 80, k + 512, H), 5, .25, (222, 220, 212))
    blot(70, ((20, 70), (6, 30)), (k, H - 45, k + 512, H), 12, .55, (176, 164, 146)); blot(26, ((8, 22), (10, 26)), (k + 30, H * .47, k + 75, H * .6), 9, .3, (190, 184, 172))
    blot(22, ((1, 3), (1, 4)), (k, H - 90, k + 512, H), 1, .8, (168, 116, 78)); blot(14, ((6, 26), (.6, 1.4)), (k + 40, H * .5, k + 500, H * .95), .6, .55, (170, 168, 164))
im.save("C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/Assets/05. Art/Models/Environment/T_Env_SteelDoor_BC.png")
