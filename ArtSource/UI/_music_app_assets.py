# 워터멜론 앱 그림(앱 아이콘, 재생, 멈춤, 다음 곡 단추, 음표, 수박 원판)을 그리는 스크립트. 첫 인자는 저장할 폴더다
import math, os, sys
from PIL import Image, ImageDraw
OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../Assets/05. Art/UI"); S = 4
GREEN, PALE, RED, SEED, WHITE = (62, 150, 84, 255), (222, 240, 196, 255), (240, 92, 98, 255), (70, 38, 40, 255), (255, 255, 255, 255)
def new(n): im = Image.new("RGBA", (n * S, n * S), (255, 255, 255, 0)); return im, ImageDraw.Draw(im)
def save(im, n, name): im.resize((n, n), Image.LANCZOS).save(os.path.join(OUT, name))
def seed(d, x, y, a, k):  # 가운데 쪽을 보는 물방울 모양 씨
    c, s = math.cos(a), math.sin(a); p = [(-1, 0), (-.2, .5), (.6, .55), (1, 0), (.6, -.55), (-.2, -.5)]
    d.polygon([((x + (u * c - v * s) * k) * S, (y + (u * s + v * c) * k) * S) for u, v in p], fill=SEED)

im, d = new(256); m = Image.new("L", im.size, 0); ImageDraw.Draw(m).rounded_rectangle((4 * S, 4 * S, 252 * S, 252 * S), 56 * S, fill=255)
bg = Image.new("RGBA", im.size, (255, 158, 150, 255)); ImageDraw.Draw(bg).rectangle((0, 172 * S, 256 * S, 256 * S), fill=(236, 118, 116, 255)); im.paste(bg, (0, 0), m)
def half(r, c): d.pieslice(((128 - r) * S, (84 - r) * S, (128 + r) * S, (84 + r) * S), 0, 180, fill=c)
half(98, GREEN); half(86, PALE); half(77, RED)
for a in (28, 62, 118, 152): seed(d, 128 + 58 * math.cos(math.radians(a)), 84 + 58 * math.sin(math.radians(a)), math.radians(a), 8)
w = lambda b, r=0: d.rounded_rectangle([v * S for v in b], r * S, fill=WHITE)  # 음표
w((108, 62, 117, 138), 3); w((156, 50, 165, 126), 3); d.polygon([(108 * S, 62 * S), (165 * S, 48 * S), (165 * S, 68 * S), (108 * S, 82 * S)], fill=WHITE)
d.ellipse((86 * S, 124 * S, 117 * S, 148 * S), fill=WHITE); d.ellipse((134 * S, 112 * S, 165 * S, 136 * S), fill=WHITE); save(im, 256, "T_UI_App_Music.png")

im, d = new(512); c = 256  # 원판
for r, col in ((250, GREEN), (226, PALE), (208, RED), (46, PALE), (18, (33, 31, 28, 255))): d.ellipse(((c - r) * S, (c - r) * S, (c + r) * S, (c + r) * S), fill=col)
for i in range(18):
    a = math.radians(i * 20 + (10 if i % 2 else 0)); r = 164 if i % 2 else 112; seed(d, c + r * math.cos(a), c + r * math.sin(a), a, 15)
save(im, 512, "T_UI_MelonDisc.png")

im, d = new(128); d.polygon([(38 * S, 24 * S), (38 * S, 104 * S), (106 * S, 64 * S)], fill=WHITE); save(im, 128, "T_UI_Play.png")
im, d = new(128); d.rounded_rectangle((32 * S, 26 * S, 54 * S, 102 * S), 5 * S, fill=WHITE); d.rounded_rectangle((74 * S, 26 * S, 96 * S, 102 * S), 5 * S, fill=WHITE); save(im, 128, "T_UI_Pause.png")
im, d = new(128); d.polygon([(28 * S, 30 * S), (28 * S, 98 * S), (84 * S, 64 * S)], fill=WHITE); d.rounded_rectangle((86 * S, 30 * S, 100 * S, 98 * S), 4 * S, fill=WHITE); save(im, 128, "T_UI_Next.png")

im, d = new(128)  # 음량 줄의 음표. 앱 아이콘의 음표와 같은 모양이다
q = lambda *v: [((x - 125.5) * 1.12 + 64) * S if i % 2 == 0 else ((x - 98) * 1.12 + 64) * S for i, x in enumerate(v)]
for b in ((108, 62, 117, 138), (156, 50, 165, 126)): d.rounded_rectangle(q(*b), 3 * S, fill=WHITE)
d.polygon(q(108, 62, 165, 48, 165, 68, 108, 82), fill=WHITE)
for b in ((86, 124, 117, 148), (134, 112, 165, 136)): d.ellipse(q(*b), fill=WHITE)
save(im, 128, "T_UI_MusicNote.png")
