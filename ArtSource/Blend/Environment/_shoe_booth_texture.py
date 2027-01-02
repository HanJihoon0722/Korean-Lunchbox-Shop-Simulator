# 길가 구두수선 부스의 낡은 철판, 간판, 가격표, 작업장 안, 차양, 지붕 텍스처를 그리는 스크립트. 자리는 RECT에 적고 build_street_extra.py가 같이 쓴다
import math, os, random
RECT = {"wall": (0, 0, 760, 880), "left": (760, 0, 440, 880), "right": (1200, 0, 440, 880), "sign": (0, 884, 850, 250), "price": (860, 884, 240, 660), "inside": (1104, 884, 430, 810), "door": (1540, 884, 230, 810), "awning": (0, 1140, 850, 260), "roof": (0, 1406, 850, 560),
        "conc": (860, 1800, 500, 248), "rust": (1364, 1700, 200, 160), "alu": (1570, 1700, 200, 160), "wood": (1364, 1866, 200, 180), "rubber": (1570, 1866, 200, 180), "flyer": (1776, 1700, 272, 348), "plate": (1644, 0, 400, 300), "glow": (1644, 310, 100, 100)}
PAL = {"brown": (104, 62, 36), "black": (42, 39, 38), "wine": (112, 40, 36), "tan": (164, 120, 76), "white": (196, 190, 178), "dark": (22, 19, 18), "stool": (52, 88, 140), "red": (168, 52, 42), "zinc": (138, 140, 138), "brick": (142, 76, 56), "navy": (48, 56, 82), "green": (70, 98, 72)}
for i, k in enumerate(PAL): RECT[k] = (1776 + i % 2 * 136, 884 + i // 2 * 135, 134, 133)
N = 2048
def main():
    import numpy as np
    from PIL import Image, ImageDraw, ImageFont, ImageFilter
    from _street_extra_textures import Field, ss, mix, save, normal
    K = 2; f = Field(N, N, 110); g = random.Random(110); im = Image.new("RGB", (N * K, N * K), (150, 150, 145)); d = ImageDraw.Draw(im); hm = Image.new("L", (N * K, N * K), 128); e = ImageDraw.Draw(hm); FT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../Fonts/")
    R = lambda x, y, w, h: (x * K, y * K, (x + w) * K, (y + h) * K); F = lambda n, k: ImageFont.truetype(FT + n, int(k * K)); BH, DH, NB, DK = "BlackHanSans-Regular.ttf", "DoHyeon-Regular.ttf", "NanumBrushScript-Regular.ttf", "Dokdo-Regular.ttf"
    def t(x, y, s, k, c, n=DH, a="mm"): d.text((x * K, y * K), s, font=F(n, k), fill=c, anchor=a)
    def fill(k, c): d.rectangle(R(*RECT[k]), fill=c)
    def shoe(x, y, w, c, flip=1):  # 선반에 놓인 구두 옆모습. x, y는 바닥 가운데다
        P = lambda *q: [((x + flip * (a - .5) * w) * K, (y - b * w) * K) for a, b in q]; d.polygon(P((0, .06), (0, .34), (.08, .38), (.34, .36), (.48, .22), (.8, .17), (.98, .1), (1, .05)), fill=c); d.polygon(P((.03, .33), (.08, .38), (.34, .36), (.36, .31)), fill=(18, 15, 14)); d.polygon(P((0, .07), (1, .06), (.98, 0), (.34, .02), (.3, 0), (0, 0)), fill=(26, 22, 20)); d.line(P((.1, .26), (.42, .22), (.7, .16)), fill=tuple(min(255, int(q * 1.5) + 14) for q in c), width=2 * K)
    for k, c in (("wall", (192, 186, 168)), ("left", (192, 186, 168)), ("right", (192, 186, 168))):  # 크림색으로 칠한 철판. 이음매와 리벳
        fill(k, c); x, y, w, h = RECT[k]
        for sx in range(0, w + 1, 220 if k != "wall" else 190): d.rectangle(R(x + sx - 1, y, 3, h), fill=(146, 140, 124)); e.rectangle(R(x + sx - 2, y, 5, h), fill=60); [(d.ellipse(R(x + sx + 8, y + r, 7, 7), fill=(172, 166, 148)), e.ellipse(R(x + sx + 8, y + r, 7, 7), fill=190)) for r in range(24, h, 96)]
        d.rectangle(R(x, y + 606, w, 4), fill=(154, 148, 131)); e.rectangle(R(x, y + 604, w, 7), fill=175)
    d.rectangle(R(*RECT["plate"]), fill=(146, 142, 134)); [d.ellipse(R(1644 + a, b, 9, 9), fill=(92, 84, 76)) for a in (12, 378) for b in (12, 145, 278)]
    x, y, w, h = RECT["sign"]; fill("sign", (40, 104, 70)); d.rectangle(R(x + 8, y + 8, w - 16, h - 16), outline=(214, 206, 172), width=4 * K)  # 간판
    t(x + 268, y + 100, "구두수선", 138, (236, 230, 208), BH); t(x + 262, y + 204, "열쇠  도장  가방  지퍼", 42, (226, 186, 70)); shoe(x + 680, y + 176, 260, (112, 62, 36), -1)
    x, y, w, h = RECT["price"]; fill("price", (224, 214, 186)); d.rectangle(R(x + 6, y + 6, w - 12, h - 12), outline=(150, 44, 36), width=5 * K); t(x + w / 2, y + 62, "가 격 표", 62, (160, 40, 34), DK)  # 붓으로 쓴 가격표
    for i, (a, b) in enumerate((("굽갈이", "5천원"), ("밑 창", "만오천"), ("광 택", "3천원"), ("찍 창", "4천원"), ("지 퍼", "8천원"), ("열 쇠", "3천원"), ("도 장", "만 원"))): q = y + 140 + i * 58; t(x + 20, q, a, 47, (34, 40, 66), NB, "lm"); t(x + w - 20, q, b, 43, (160, 40, 34), NB, "rm"); d.line((R(x + 18, q + 27, w - 36, 0)), fill=(176, 164, 136), width=K)
    d.rectangle(R(x + w - 104, y + 290, 90, 40), fill=(250, 248, 240)); t(x + w - 58, y + 310, "5천원", 40, (160, 40, 34), NB)  # 값을 고쳐 붙인 종이
    t(x + w / 2, y + 578, "못 고치는", 48, (34, 40, 66), NB); t(x + w / 2, y + 620, "구두 없음", 48, (34, 40, 66), NB)
    x, y, w, h = RECT["inside"]; fill("inside", (92, 70, 48)); c = list(PAL.values())[:5] + [PAL["navy"], (128, 84, 50)]  # 안쪽 선반
    [d.line(R(x + i * 43, y, 0, h), fill=(76, 57, 39), width=2 * K) for i in range(11)]; d.rectangle(R(x, y, w, 120), fill=(122, 96, 64))
    for i in range(3):
        for j in range(20): a, b = x + 14 + j * 21 + g.uniform(-3, 3), y + 14 + i * 36; z = g.choice([(206, 180, 96), (188, 190, 192), (168, 140, 78)]); d.ellipse(R(a - 5, b, 11, 11), outline=z, width=3 * K); d.rectangle(R(a - 1, b + 10, 3, 14), fill=z); d.rectangle(R(a + 1, b + 19, 4, 3), fill=z)  # 걸린 열쇠
    for r in range(5):
        q = y + 226 + r * 88; d.rectangle(R(x, q - 82, w, 82), fill=(52, 39, 29)); a = x + 30
        while a < x + w - 26: z = g.choice(c); n = g.uniform(54, 70); shoe(a, q - 1, n, tuple(int(v * g.uniform(.9, 1.3)) for v in z), g.choice((1, 1, -1))); a += n * g.uniform(.86, 1.06)
        d.rectangle(R(x, q, w, 7), fill=(150, 116, 76)); d.rectangle(R(x, q + 7, w, 5), fill=(34, 25, 19))
    d.rectangle(R(x, y + 600, w, 210), fill=(70, 52, 37)); d.rectangle(R(x, y + 596, w, 16), fill=(164, 128, 84)); d.rectangle(R(x + 40, y + 520, 96, 78), fill=(56, 84, 70)); d.ellipse(R(x + 60, y + 530, 54, 54), fill=(150, 150, 146)); d.ellipse(R(x + 80, y + 550, 14, 14), fill=(60, 60, 58))  # 작업대와 그라인더
    for i, z in enumerate(((168, 52, 42), (36, 34, 34), (210, 170, 60), (88, 58, 40))): d.rectangle(R(x + 180 + i * 44, y + 566, 32, 31), fill=z); d.rectangle(R(x + 180 + i * 44, y + 574, 32, 12), fill=(224, 218, 200))  # 구두약
    d.rectangle(R(x + 30, y + 640, 150, 150), fill=(150, 112, 66)); t(x + 105, y + 716, "부 속", 46, (70, 44, 26), DK); [shoe(x + 250 + i % 3 * 62, y + 790 - i // 3 * 40, 68, g.choice(c), g.choice((1, -1))) for i in range(6)]
    x, y, w, h = RECT["door"]; fill("door", (74, 82, 80)); d.rectangle(R(x, y + 560, w, 250), fill=(118, 122, 118))  # 뿌연 유리문과 아래 알루미늄 판
    for i in range(4): q = y + 130 + i * 110; d.rectangle(R(x, q, w, 5), fill=(98, 92, 78)); [shoe(x + 36 + j * 54, q, 50, tuple(int(v * .5 + 44) for v in g.choice(c))) for j in range(4)]
    for i, s in enumerate(("구두", "열쇠", "도장")): t(x + w / 2, y + 100 + i * 160, s, 92, (206, 66, 50), BH)
    x, y, w, h = RECT["awning"]; [d.rectangle(R(x + i * 50, y, 50, h), fill=(66, 112, 86) if i % 2 else (210, 205, 188)) for i in range(17)]
    fill("roof", (126, 126, 120)); fill("conc", (134, 130, 122)); fill("rust", (98, 92, 84)); fill("alu", (154, 156, 152)); fill("wood", (134, 104, 70)); fill("rubber", (42, 41, 40)); fill("glow", (255, 226, 160))
    [d.line(R(1364, 1866 + i * 11 + g.uniform(-3, 3), 200, g.uniform(-3, 3)), fill=(108, 80, 52), width=2 * K) for i in range(16)]
    for k, c in PAL.items(): fill(k, c)
    x, y, w, h = RECT["flyer"]; fill("flyer", (232, 202, 70)); t(x + w / 2, y + 62, "열쇠 출장", 66, (176, 36, 32), BH); t(x + w / 2, y + 134, "문 잠겼으면", 40, (30, 36, 60)); t(x + w / 2, y + 190, "불러 주십시오", 46, (30, 36, 60), BH); t(x + w / 2, y + 250, "점심때는", 32, (60, 46, 30)); t(x + w / 2, y + 290, "옆 국숫집에 있음", 32, (60, 46, 30))
    im = im.resize((N, N), Image.LANCZOS); h_ = (np.asarray(hm.resize((N, N), Image.LANCZOS), float) - 128) / 20; c = np.asarray(im, float); Y, X = np.mgrid[0:N, 0:N]; c *= (1 + .02 * f.noise(1) + .04 * f.noise(7) + .05 * f.noise(45))[..., None]
    big, mid, fine, streak = f.noise(26), f.noise(7), f.noise(2.2), f.noise(2.2, 60)
    def area(k): x, y, w, h = RECT[k]; return np.s_[y:y + h, x:x + w], (Y[y:y + h, x:x + w] - y) / h, (X[y:y + h, x:x + w] - x) / w
    for k in ("wall", "left", "right"):  # 밑동과 모서리만 조금 벗겨진 칠. 옆 건물들보다 혼자 낡아 보이지 않게 녹을 아낀다
        s, v, u = area(k); edge = ss(v, .62, 1.0) + .7 * ss(.07 - v, 0, .07); n = .75 * big[s] + .5 * mid[s] + .25 * fine[s] + 1.15 * edge - .95; c[s] = mix(c[s], np.array([186., 190, 172]), .30 * ss(big[s], .2, 1.8)); p1, p2 = ss(n, 1.05, 1.15), ss(n, 1.5, 1.66)
        c[s] = mix(c[s], np.array([188., 182, 164]) * (1 + .05 * mid[s])[..., None], p1); c[s] = mix(c[s], np.array([122., 92, 70]) * (1 + .16 * mid[s] + .1 * fine[s])[..., None], p2); h_[s] -= 1.1 * p1 + 1.0 * p2; r = ss(streak[s] + .5 * v, 1.0, 2.6); c[s] = c[s] * (1 - .2 * r[..., None] * np.array([.5, .8, 1.])); c[s] *= (1 - .24 * ss(v, .8, 1) - .15 * ss(.1 - v, 0, .1))[..., None]
    for k, a in (("sign", .4), ("price", .25), ("awning", .4), ("flyer", .3), ("plate", .5), ("roof", .5), ("door", .25), ("alu", .3), ("conc", .5)):  # 햇볕에 바래고 빗물 자국이 난 것들
        s, v, u = area(k); c[s] = mix(c[s], np.array([196., 190, 172]), .2 * a * ss(big[s] + .4, -1, 2)) if k not in ("roof", "conc", "alu", "door") else c[s]; r = ss(streak[s], .7, 2.6); c[s] = c[s] * (1 - .5 * a * r[..., None] * np.array([.45, .72, .95])).clip(.25, 1); c[s] *= (1 - .22 * a * ss(mid[s], .8, 2.4))[..., None]
    s, v, u = area("sign"); m = ss(.7 * big[s] + .6 * fine[s] + 1.2 * ss(u, .9, 1) * ss(v, .5, 1), 2.5, 2.6); c[s] = mix(c[s], np.array([188., 182, 168]), m)  # 시트지가 떨어진 자리
    s, v, u = area("roof"); m = ss(big[s] * .8 + mid[s] * .7, .5, 1.1); c[s] = mix(c[s], np.array([126., 74, 46]) * (1 + .15 * mid[s])[..., None], .18 * m)
    s, v, u = area("rust"); c[s] *= (1 + .2 * mid[s] + .12 * fine[s])[..., None]; s, v, u = area("awning"); c[s] *= (1 - .4 * ss(.14 - v, 0, .14) - .2 * ss(v, .8, 1))[..., None]; s, v, u = area("conc"); c[s] *= (1 + .1 * fine[s])[..., None]
    s, v, u = area("door"); m = (v < .69) * (.28 + .12 * ss(big[s], 0, 2)); c[s] = mix(c[s], np.array([150., 156, 148]), m); s, v, u = area("glow"); c[s] = np.array([255., 226, 160])
    x, y, w, h = RECT["inside"]; em = np.zeros((N, N, 3)); q = np.exp(-(((X - x - w * .8) / 300) ** 2 + ((Y - y - 130) / 420) ** 2)); s = area("inside")[0]; em[s] = (c * np.array([1., .8, .52]) * (q * .62 + .1)[..., None])[s]; em[area("glow")[0]] = (255, 214, 140); Image.fromarray(em.clip(0, 255).astype(np.uint8)).resize((N // 2, N // 2), Image.BOX).save("../../../Assets/05. Art/Models/Environment/T_Env_ShoeBooth_E.png")  # 알전구가 비추는 안쪽
    save(c, "ShoeBooth_BC"); normal(h_ + .1 * fine, "ShoeBooth_N", .8)
if __name__ == "__main__": main()
