# 가로수 잎 뭉치(투명 바탕) 텍스처를 그리는 스크립트
import math, random
from PIL import Image, ImageDraw
random.seed(3); S = 1024
im = Image.new("RGBA", (S, S), (70, 96, 48, 0)); d = ImageDraw.Draw(im)
for _ in range(9):
    a = random.uniform(0, 2 * math.pi); r = random.uniform(150, 330); d.line((S / 2, S / 2, S / 2 + r * math.cos(a), S / 2 + r * math.sin(a)), fill=(92, 78, 58, 255), width=9)
for k in range(520):
    t = k / 520; a = random.uniform(0, 2 * math.pi); r = 440 * math.sqrt(random.random()) * (1 - 0.15 * t); x, y = S / 2 + r * math.cos(a), S / 2 + r * math.sin(a)
    l, w, g = random.uniform(34, 54), random.uniform(15, 23), a + random.uniform(-1.1, 1.1); v = random.uniform(0.72, 1.0) + 0.22 * t; c = tuple(int(q * v) for q in random.choice([(84, 118, 56), (96, 130, 62), (76, 108, 54), (108, 136, 68)]))
    P = [(x + l * u * math.cos(g) - w * q * math.sin(g), y + l * u * math.sin(g) + w * q * math.cos(g)) for u, q in ((-1, 0), (-.5, .75), (.1, .95), (.6, .6), (1, 0), (.6, -.6), (.1, -.95), (-.5, -.75))]
    d.polygon(P, fill=c + (255,)); d.line((*P[0], *P[4]), fill=tuple(int(q * .82) for q in c) + (255,), width=2)
im.resize((512, 512), Image.LANCZOS).save("Assets/05. Art/Models/Environment/T_Env_Leaf_BC.png")
