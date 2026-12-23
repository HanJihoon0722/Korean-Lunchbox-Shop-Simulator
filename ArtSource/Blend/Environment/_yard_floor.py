# 뒷마당 바닥의 초록 방수페인트 텍스처(T_Env_YardCoat_BC, 2048)를 그리는 스크립트. 바닥 전체(7.21 x 5.45m)에 한 장을 펴 바른다. 알파는 매끈함이다
# 그림의 위는 가게 뒷벽 쪽이고 왼쪽은 골목(-x) 쪽이다. 유니티 바닥 UV에 맞춰 저장할 때 뒤집는다
import os, random
from PIL import Image, ImageChops, ImageDraw, ImageFilter
random.seed(11); HERE = os.path.dirname(os.path.abspath(__file__)); N = 2048; MX, MY = N / 7.21, N / 5.45
def cloud(cx, cy, lo, hi): return Image.effect_noise((cx, cy), 110).resize((N, N), Image.BICUBIC).point(lambda v: int(lo + (hi - lo) * max(0, min(1, (v - 50) / 156))))
def mul(im, *ms):
    for m in ms: im = ImageChops.multiply(im, Image.merge("RGB", (m,) * 3))
    return im
def step(m, a, b): return m.point(lambda v: int(255 * max(0, min(1, (v - a) / (b - a)))))
P = lambda x, y: ((x + 1.16) * MX, (-3.05 - y) * MY)  # 유니티 (x, z) -> 그림
coat = mul(Image.new("RGB", (N, N), (70, 134, 98)), cloud(5, 4, 218, 255), cloud(22, 17, 230, 255), cloud(260, 14, 246, 255), cloud(420, 320, 236, 255))
d = ImageDraw.Draw(coat, "RGBA")
for _ in range(16):  # 덧칠한 자리. 색이 조금 다른 네모난 붓 자국
    x, y, w, h = random.randint(0, N), random.randint(0, N), random.randint(120, 460), random.randint(90, 260); d.rounded_rectangle((x, y, x + w, y + h), 26, fill=(40, 118, 78, 26) if random.random() < .5 else (96, 170, 122, 24))
conc = mul(Image.new("RGB", (N, N), (150, 146, 135)), cloud(9, 7, 205, 255), cloud(300, 240, 205, 255))
bias = Image.new("L", (N, N), 0); q = ImageDraw.Draw(bias)  # 많이 밟는 곳: 뒷문 앞, 문에서 택배 존과 골목으로 가는 길, 차 바퀴 자리
def blob(x, y, rx, ry, v): a, b = P(x, y); q.ellipse((a - rx * MX, b - ry * MY, a + rx * MX, b + ry * MY), fill=v)
blob(5.4, -3.3, .8, .55, 62); blob(4.2, -3.6, 1.3, .35, 40); blob(1.6, -3.6, 1.6, .4, 34); blob(-.6, -4.4, .8, .9, 44)
for x in (2.9, 4.8):
    for z in (-6.45, -7.75): blob(x, z, .55, .22, 46)
bias = bias.filter(ImageFilter.GaussianBlur(70)); grain = ImageChops.add(cloud(15, 11, 0, 150), cloud(90, 70, 0, 105))
wear = step(ImageChops.add(grain, bias), 232, 240); wear = wear.filter(ImageFilter.GaussianBlur(.7))
chips = step(cloud(200, 150, 0, 255), 244, 250); chips = ImageChops.multiply(chips, step(ImageChops.add(cloud(12, 9, 0, 200), bias), 195, 260)); wear = ImageChops.lighter(wear, chips)
rim = ImageChops.subtract(wear.filter(ImageFilter.MaxFilter(7)), wear); im = Image.composite(mul(coat, Image.new("L", (N, N), 196)), coat, rim); im = Image.composite(conc, im, wear)
crack = Image.new("L", (N, N)); c = ImageDraw.Draw(crack)
for x, y, dx, dy, n in ((300, 0, 5, 13, 62), (1240, 2047, -7, -12, 58), (2047, 1150, -14, 4, 44)):
    for _ in range(n): a, b = x + dx + random.randint(-11, 11), y + dy + random.randint(-9, 9); c.line((x, y, a, b), fill=random.randint(120, 230), width=random.choice((2, 2, 3, 4))); x, y = a, b
im = Image.composite(Image.new("RGB", (N, N), (42, 58, 48)), im, crack.filter(ImageFilter.GaussianBlur(.8)))
edge = Image.new("L", (N, N), 255); ImageDraw.Draw(edge).rectangle((0, 46, N - 60, N - 60), fill=0); edge = ImageChops.multiply(edge.filter(ImageFilter.GaussianBlur(34)), cloud(40, 30, 90, 255))  # 벽 밑에 낀 흙때
dirt = ImageChops.lighter(edge.point(lambda v: int(v * .5)), step(cloud(7, 5, 0, 255), 190, 480)); im = Image.composite(Image.new("RGB", (N, N), (74, 72, 56)), im, dirt)
gloss = ImageChops.multiply(cloud(18, 14, 95, 150), Image.composite(Image.new("L", (N, N), 70), Image.new("L", (N, N), 255), ImageChops.lighter(wear, dirt))); im.putalpha(gloss)
im.transpose(Image.ROTATE_180).save(os.path.join(HERE, "../../../Assets/05. Art/Models/Environment/T_Env_YardCoat_BC.png"))
