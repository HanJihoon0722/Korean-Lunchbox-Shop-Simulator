# 메모지 종이 텍스처(T_Equip_StickyNote_BC, 512). 연노랑 바탕에 회색 줄 넷과 아래쪽 붉은 줄 하나
import os, random
from PIL import Image, ImageChops, ImageDraw, ImageFilter
HERE = os.path.dirname(os.path.abspath(__file__)); S = 1024
im = Image.new("RGB", (S, S), (250, 238, 146)); d = ImageDraw.Draw(im); random.seed(3)
for y in range(S):  # 접착 띠가 있는 위쪽이 살짝 진하다
    k = max(0, 1 - y / (S * .16)); d.line((0, y, S, y), fill=(int(250 - 7 * k), int(238 - 9 * k), int(146 - 12 * k)))
for t in (.21, .37, .53, .69): d.line((0, t * S, S, t * S), fill=(188, 184, 140), width=4)
d.line((0, .85 * S, S, .85 * S), fill=(196, 128, 92), width=5)
im = im.filter(ImageFilter.GaussianBlur(.8)); px = im.load()
for _ in range(60000): x, y, n = random.randrange(S), random.randrange(S), random.randint(-5, 5); px[x, y] = tuple(max(0, min(255, c + n)) for c in px[x, y])
im.resize((512, 512), Image.LANCZOS).save(os.path.join(HERE, "../../../Assets/05. Art/Models/Equipment/T_Equip_StickyNote_BC.png"))

# 벽에 지는 그림자(T_Equip_StickyNoteShadow, 256). 종이가 뜨는 아래쪽일수록 진하고 넓게 번진다. 종이는 가운데 0.8 넓이에 놓인다
N = 256; out = Image.new("L", (N, N), 0); P = lambda t: int(N * (.1 + .8 * t))
for a, b, blur, dark in ((0, 1, 2, 60), (.45, 1.03, 6, 95), (.7, 1.07, 10, 110)):
    m = Image.new("L", (N, N), 0); ImageDraw.Draw(m).rectangle((P(0), P(a), P(1), P(b)), fill=dark); m = m.filter(ImageFilter.GaussianBlur(blur)); out = ImageChops.lighter(out, m)
sh = Image.new("RGBA", (N, N), (30, 22, 16, 0)); sh.putalpha(out); sh.save(os.path.join(HERE, "../../../Assets/05. Art/Models/Equipment/T_Equip_StickyNoteShadow_BC.png"))
