# 통화 화면 그림(손님 실루엣, 대화 창 9분할, 세모, 뒤쪽 빛)과 글자 소리를 만드는 스크립트. CallerMask_*.png는 손님 모델에 수화기 든 자세를 잡혀 유니티에서 구운 흰 가림판이다
import math, os, random, struct, wave
from PIL import Image, ImageChops, ImageDraw, ImageFilter
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.join(HERE, "../.."); UI = os.path.join(ROOT, "Assets/05. Art/UI"); SFX = os.path.join(ROOT, "Assets/06. Audio/SFX")

for i in range(1, 5):  # 각진 윤곽을 흐린 뒤 다시 잘라 둥글리고, 왼쪽 위 가장자리에 푸른 빛을 얇게 얹는다
    m = Image.open(os.path.join(HERE, f"CallerMask_0{i}.png")).convert("L").filter(ImageFilter.GaussianBlur(9)).point(lambda v: max(0, min(255, (v - 118) * 14)))
    rim = ImageChops.subtract(m, ImageChops.offset(m, 13, 7)).filter(ImageFilter.GaussianBlur(3)); im = Image.composite(Image.new("RGB", m.size, (128, 156, 208)), Image.new("RGB", m.size, (34, 41, 64)), rim.point(lambda v: int(v * .8)))
    im.putalpha(m); im.resize((900, 1000), Image.LANCZOS).save(os.path.join(UI, f"T_UI_Caller_0{i}.png"))

S = 4; N = 128 * S; box = Image.new("RGBA", (N, N), (0, 0, 0, 0)); d = ImageDraw.Draw(box); r = lambda k, rad, c: d.rounded_rectangle((k * S, k * S, N - 1 - k * S, N - 1 - k * S), rad * S, fill=c)
r(2, 24, (8, 9, 16, 255)); r(5, 21, (246, 232, 204, 255)); r(10, 16, (20, 23, 38, 255)); r(14, 12, (92, 98, 128, 255)); r(16, 10, (20, 23, 38, 255)); box.resize((128, 128), Image.LANCZOS).save(os.path.join(UI, "T_UI_CallBox.png"))
arrow = Image.new("RGBA", (N, N), (255, 255, 255, 0)); ImageDraw.Draw(arrow).polygon([(N * .12, N * .25), (N * .88, N * .25), (N * .5, N * .8)], fill=(255, 255, 255, 255)); arrow.resize((64, 64), Image.LANCZOS).save(os.path.join(UI, "T_UI_CallArrow.png"))
G = 256; glow = Image.new("RGBA", (G, G)); glow.putdata([(255, 255, 255, int(255 * max(0, 1 - math.hypot(x - G / 2, y - G / 2) / (G / 2)) ** 1.8)) for y in range(G) for x in range(G)]); glow.save(os.path.join(UI, "T_UI_CallGlow.png"))

def blip(name, hz, muffle, sec=.05, rate=44100):  # muffle이 클수록 전화기 너머처럼 먹먹하다
    out, low = [], 0
    for n in range(int(sec * rate)):
        t = n / rate; v = (1 if math.sin(2 * math.pi * hz * t) > 0 else -1) * .6 + math.sin(2 * math.pi * hz * t) * .4; low += (v - low) / muffle; out.append(low * min(1, t / .003) * max(0, 1 - t / sec) ** 1.5)
    k = .5 / max(abs(v) for v in out)
    with wave.open(os.path.join(SFX, name), "wb") as w: w.setparams((1, 2, rate, 0, "NONE", "")); w.writeframes(b"".join(struct.pack("<h", int(v * k * 32767)) for v in out))
blip("SFX_Call_TextGuest.wav", 330, 16); blip("SFX_Call_TextOwner.wav", 470, 6)
