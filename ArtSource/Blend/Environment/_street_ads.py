# 거리의 풍선 간판, 은행, 임대, 바랜 간판, 가게 유리의 음식 광고 그림을 간판 장(T_Env_StreetSign)과 유리 장(T_Env_StreetGlass)에 덧그리는 스크립트. 간판 장은 _street_signs.py로 새로 그린 뒤 덧그린다. 프로젝트 폴더에서 실행한다
import sys, json, random, math, runpy
sys.path.insert(0, "ArtSource/Blend/Environment")
from PIL import Image, ImageDraw, ImageFont, ImageFilter, ImageChops, ImageEnhance
from _street_data import B, SIGNS, BANK, VACANT, FADED, RENT_UP, BALLOON
OUT = "Assets/05. Art/Models/Environment/"; H_ = "ArtSource/Blend/Environment/"; F = "ArtSource/Fonts/"
FONTS = {"JUA": "Assets/08. Fonts/BMJUA_ttf.ttf", "BH": F + "BlackHanSans-Regular.ttf", "DH": F + "DoHyeon-Regular.ttf", "MJ": F + "NanumMyeongjo-ExtraBold.ttf"}
R = random.Random(19); random.seed(19)
WHITE, INK, RED, BLUE, GREEN, YEL, ORG, CREAM = (246, 245, 240), (36, 33, 34), (200, 34, 34), (28, 74, 164), (16, 112, 62), (246, 206, 40), (226, 108, 30), (244, 236, 212)
BGREEN, BYEL, MAG = (0, 118, 72), (250, 200, 32), (206, 24, 92)
def fnt(k, n): return ImageFont.truetype(FONTS[k], max(6, int(n)))
def text(d, box, t, k, fill, stroke=None, sw=.07):  # 상자에 꽉 차게 가운데로 쓴다
    w, h = box[2] - box[0], box[3] - box[1]; n = h * 1.4
    if w < 6 or h < 5: return
    while True:
        s = int(n * sw) if stroke else 0; f = fnt(k, n); b = d.textbbox((0, 0), t, font=f, stroke_width=s)
        if (b[2] - b[0] <= w and b[3] - b[1] <= h) or n < 7: break
        n *= .94
    d.text((box[0] + (w - b[2] + b[0]) / 2 - b[0], box[1] + (h - b[3] + b[1]) / 2 - b[1]), t, font=f, fill=fill, stroke_width=s, stroke_fill=stroke)
def vtext(d, box, t, k, fill, stroke=None): t = t.replace(" ", ""); z = (box[3] - box[1]) / len(t); [text(d, (box[0], box[1] + z * i + z * .05, box[2], box[1] + z * (i + .95)), c, k, fill, stroke) for i, c in enumerate(t)]
def noise(w, h, s, q): return Image.effect_noise((max(2, int(w / s)), max(2, int(h / s))), q).resize((w, h), Image.BICUBIC)
def photo(im, name, cx, cy, w):  # 음식 사진을 가운데와 폭으로 붙인다. 밑에 그림자를 깐다
    p = Image.open(H_ + "_street_food/%s.png" % name).convert("RGBA"); p = p.crop(p.getchannel("A").getbbox()); h = w * p.height / p.width; p = p.resize((max(1, int(w)), max(1, int(h))), Image.LANCZOS); q = p.convert("RGB"); q = ImageEnhance.Color(ImageEnhance.Contrast(q).enhance(1.08)).enhance(.92); q.putalpha(p.getchannel("A"))
    s = Image.new("RGBA", q.size, (20, 12, 8, 0)); s.putalpha(p.getchannel("A").filter(ImageFilter.GaussianBlur(w * .02)).point(lambda v: int(v * .45))); im.paste(s, (int(cx - w / 2 + w * .015), int(cy - h / 2 + w * .04)), s); im.paste(q, (int(cx - w / 2), int(cy - h / 2)), q)
def worn(im, k=.35):  # 햇빛에 바랜 인쇄물
    w, h = im.size; im = Image.blend(im, Image.new("RGB", im.size, (206, 200, 186)), .12 * k * 2); return Image.composite(im, Image.blend(im, Image.new("RGB", im.size, (214, 208, 192)), .3 * k), noise(w, h, 22, 60))
def fade(im):  # 색이 다 빠진 오래된 간판. 빨강이 먼저 빠지고, 빗물 자국과 벗겨진 자리가 남는다
    w, h = im.size; g = ImageEnhance.Contrast(ImageEnhance.Color(im).enhance(.42)).enhance(.62); g = Image.blend(g, Image.new("RGB", (w, h), (214, 206, 190)), .34); top = Image.linear_gradient("L").resize((w, h)); g = Image.composite(g, Image.blend(g, Image.new("RGB", (w, h), (226, 220, 206)), .4), top)
    s = Image.effect_noise((max(2, w // 4), 1), 100).resize((w, h), Image.BICUBIC).point(lambda v: max(0, v - 140) * 2); s = ImageChops.multiply(s, noise(w, h, 30, 80).point(lambda v: min(255, v + 60))); g = Image.composite(Image.new("RGB", (w, h), (112, 94, 72)), g, s.point(lambda v: int(v * .5)))
    p = noise(w, h, 5, 100).point(lambda v: 255 if v > 240 else 0).filter(ImageFilter.GaussianBlur(.6)); return Image.composite(Image.new("RGB", (w, h), (196, 190, 176)), g, p)
def sprout(d, x, y, r, c):  # 새싹은행 표시. 둥근 흙 언덕에서 잎 두 장이 난다
    def leaf(s):
        a = [(x + s * r * u, y - r * v) for u, v in ((0, -.18), (.12, .22), (.42, .55), (.98, .62), (.9, .16), (.55, -.12), (.2, -.16))]; q = []
        for i in range(len(a)): p0, p1, p2 = a[i], a[(i + 1) % len(a)], a[(i + 2) % len(a)]; m0, m1 = ((p0[0] + p1[0]) / 2, (p0[1] + p1[1]) / 2), ((p1[0] + p2[0]) / 2, (p1[1] + p2[1]) / 2); q += [((1 - t) ** 2 * m0[0] + 2 * t * (1 - t) * p1[0] + t * t * m1[0], (1 - t) ** 2 * m0[1] + 2 * t * (1 - t) * p1[1] + t * t * m1[1]) for t in (k / 8 for k in range(8))]
        d.polygon(q, fill=c)
    leaf(1); leaf(-1); d.rectangle((x - r * .07, y + r * .05, x + r * .07, y + r * .6), fill=c); d.pieslice((x - r * .62, y + r * .42, x + r * .62, y + r * 1.42), 180, 360, fill=c)
def bank(w, h):
    im = Image.new("RGB", (w, h), BGREEN); d = ImageDraw.Draw(im); d.rectangle((0, h * .92, w, h), fill=BYEL)
    r = h * .3; sprout(d, w * .24, h * .4, r, BYEL); text(d, (w * .33, h * .17, w * .8, h * .74), "새싹은행", "DH", WHITE)
    return im
def balloon(name, items, menu, P=230):  # 풍선 간판 반 바퀴. 가운데가 정면이다
    w, h = int(1.07 * P), int(2.0 * P); bg = R.choice([(250, 214, 52), (250, 222, 90), (248, 206, 40)]); im = Image.new("RGB", (w, h), bg); d = ImageDraw.Draw(im); a, b = w * .24, w * .76
    text(d, (a, h * .05, b, h * .165), name, "BH", R.choice([RED, GREEN]), WHITE, .09); z = h * .185; cs = [RED, BLUE, RED, GREEN]
    for i, t in enumerate(items[:4]): text(d, (a, z, b, z + h * .08), t, "BH", cs[i % 4], WHITE, .06); z += h * .097
    d.rectangle((w * .2, z + h * .01, w * .8, h * .93), fill=WHITE, outline=RED, width=3); d.rectangle((w * .2, z + h * .01, w * .8, z + h * .06), fill=RED); text(d, (w * .25, z + h * .015, w * .75, z + h * .055), "정성껏 만듭니다", "DH", WHITE); z += h * .075; q = (h * .915 - z) / len(menu)
    for t in menu: text(d, (w * .26, z + q * .1, w * .74, z + q * .9), t, "BH", INK); z += q
    return worn(im, .25)
def rent(w, h, sub="상가 문의 환영"):  # 임대 현수막
    im = Image.new("RGB", (w, h), (250, 226, 44)); d = ImageDraw.Draw(im); text(d, (w * .06, h * .04, w * .94, h * .7), "임대", "BH", MAG, WHITE, .04); d.rectangle((0, h * .74, w, h), fill=RED); text(d, (w * .05, h * .78, w * .95, h * .96), sub, "DH", WHITE); return worn(im, .3)
def rent_wide(w, h):  # 위층 창에 붙이는 긴 임대 시트
    im = Image.new("RGB", (w, h), (250, 226, 44)); d = ImageDraw.Draw(im); d.rectangle((w * .5, 0, w, h), fill=RED); text(d, (w * .04, h * .08, w * .47, h * .92), "임대", "BH", MAG, WHITE, .04); text(d, (w * .54, h * .14, w * .96, h * .5), "사무실", "BH", WHITE); text(d, (w * .54, h * .56, w * .96, h * .88), "문의 환영", "DH", YEL); return worn(im, .3)
def ghost(w, h, old):  # 글자를 떼어 내고 자국만 남은 흰 간판
    im = Image.new("RGB", (w, h), (206, 204, 198)); im = Image.composite(im, Image.new("RGB", (w, h), (188, 184, 174)), noise(w, h, 24, 70)); m = Image.new("L", (w, h)); text(ImageDraw.Draw(m), (w * .1, h * .16, w * .9, h * .84), old, "BH", 255); e = ImageChops.subtract(m.filter(ImageFilter.GaussianBlur(3)), m.filter(ImageFilter.MinFilter(3))); im = Image.composite(Image.new("RGB", (w, h), (126, 120, 108)), im, e.point(lambda v: min(255, int(v * .8)))); im = Image.composite(Image.new("RGB", (w, h), (222, 220, 214)), im, m.point(lambda v: int(v * .5)))
    d = ImageDraw.Draw(im); [d.line((w * k / 3, 0, w * k / 3, h), fill=(150, 146, 138), width=2) for k in (1, 2)]; s = Image.effect_noise((max(2, w // 5), 1), 90).resize((w, h), Image.BICUBIC).point(lambda v: max(0, v - 160)); return Image.composite(Image.new("RGB", (w, h), (120, 108, 90)), im, s)

def signs():
    runpy.run_path(H_ + "_street_signs.py", run_name="base"); J = json.load(open(H_ + "_street_signs.json", encoding="utf-8")); rects = J["rects"]; bc = Image.open(OUT + "T_Env_StreetSign_BC.png"); sm = bc.getchannel("A"); bc = bc.convert("RGB"); em = Image.open(OUT + "T_Env_StreetSign_E.png").convert("RGB")
    def put(im, x, y, lit): bc.paste(im, (x, y)); sm.paste(110, (x, y, x + im.width, y + im.height)); e = im.point(lambda v: int(v * lit)).resize((im.width // 2, im.height // 2), Image.LANCZOS); em.paste(e, (x // 2, y // 2))
    def over(k, f, lit): x, y, w, h = rects[k][:4]; put(f(bc.crop((x, y, x + w, y + h))), x, y, lit)
    x, y, w, h = rects["OppC_u10"][:4]; q = Image.new("RGB", (w, h), (244, 200, 44)); text(ImageDraw.Draw(q), (w * .06, h * .14, w * .94, h * .86), "푸르미치과의원", "BH", RED); bc.paste(q, (x, y))  # 노란 바탕에 붉은 글씨였던 간판
    for k in FADED: over(k, fade, .06)
    for k in RENT_UP: over(k, lambda im: rent_wide(*im.size), 0)
    for k, old in VACANT.items(): over(k, lambda im: ghost(*im.size, old), 0)
    over("big_food", lambda im: plate_sign(*im.size), .5); over("OppD_p0", lambda im: blade_bank(*im.size), .5); over("shoe", lambda im: shoe_sign(*im.size), .4)
    new = [("bank_s", bank(1100, 190), .55)] + [("bal%d" % i, balloon(*b[3:]), .5) for i, b in enumerate(BALLOON)] + [("cross", cross_sign(188), 0)]
    x, y = 0, 2700  # _street_signs.py가 쓰고 남은 빈자리
    for k, im, lit in sorted(new, key=lambda q: -q[1].height):
        if x + im.width + 4 > 4096: x, y = 0, y + 480
        x += x % 2; assert y + im.height < 3490, k; put(im, x, y, lit); rects[k] = [x, y, im.width, im.height, None, None]; x += im.width + 4
    json.dump(J, open(H_ + "_street_signs.json", "w", encoding="utf-8")); bc.putalpha(sm); bc.save(OUT + "T_Env_StreetSign_BC.png"); em.save(OUT + "T_Env_StreetSign_E.png")
def shoe_sign(w, h, k=6):  # 구두수선 부스 간판. 구두 옆모습을 크게 그려 줄인다
    W, H = w * k, h * k; im = Image.new("RGB", (W, H), GREEN); d = ImageDraw.Draw(im); text(d, (W * .04, H * .1, W * .62, H * .68), "구두수선", "BH", WHITE); text(d, (W * .06, H * .74, W * .6, H * .93), "열쇠 도장", "DH", YEL)
    X, Y, S = W * .665, H * .16, H * .68; P = lambda *q: [(X + a * S * 1.55, Y + b * S) for a, b in q]; d.polygon(P((.02, .08), (.1, .02), (.36, .0), (.42, .1), (.56, .32), (.78, .44), (.95, .56), (1, .74), (1, .82), (.0, .82), (.03, .5)), fill=(74, 40, 22)); d.polygon(P((0, .82), (1, .82), (1, .9), (.38, .9), (.33, 1), (.0, 1)), fill=INK)
    d.line(P((.36, .0), (.34, .3), (.62, .6), (.98, .66)), fill=(120, 74, 44), width=k * 1); [d.line(P((.44 + i * .07, .2 + i * .08), (.38 + i * .07, .3 + i * .08)), fill=CREAM, width=k) for i in range(4)]; return im.resize((w, h), Image.LANCZOS)
def cross_sign(n, k=4):  # 횡단보도 표지. 파란 바탕의 흰 세모 안에 줄무늬를 건너는 사람이 있다
    S = n * k; im = Image.new("RGB", (S, S), WHITE); d = ImageDraw.Draw(im); d.rounded_rectangle((S * .025, S * .025, S * .975, S * .975), S * .05, fill=BLUE); P = lambda *q: [(a * S, b * S) for a, b in q]; L = lambda w, *q: (d.line(P(*q), fill=INK, width=int(w * S), joint="curve"), [d.ellipse((a * S - w * S / 2, b * S - w * S / 2, a * S + w * S / 2, b * S + w * S / 2), fill=INK) for a, b in q])
    d.polygon(P((.5, .09), (.93, .87), (.07, .87)), fill=WHITE); d.ellipse((S * .485, S * .285, S * .565, S * .365), fill=INK); L(.075, (.515, .42), (.495, .54)); L(.04, (.49, .56), (.56, .65), (.575, .76)); L(.04, (.485, .56), (.455, .67), (.385, .75)); L(.03, (.525, .41), (.6, .5), (.655, .51)); L(.03, (.505, .41), (.43, .47), (.4, .55))
    [d.polygon(P((a, .79), (a + .07, .79), (a + .05, .84), (a - .03, .84)), fill=INK) for a in (.21, .34, .47, .6, .73)]; return im.resize((n, n), Image.LANCZOS)
def plate_sign(w, h):  # 볼링장 1층 고깃집
    im = Image.new("RGB", (w, h), (92, 24, 20)); d = ImageDraw.Draw(im); text(d, (w * .03, h * .1, w * .52, h * .68), "장터한우마을", "BH", YEL, INK); text(d, (w * .06, h * .74, w * .5, h * .93), "숯불구이 갈비탕", "DH", WHITE); [photo(im, n, w * u, h * .5, h * 1.25) for n, u in (("pork", .66), ("soup", .87))]; return worn(im)
def blade_bank(w, h): im = Image.new("RGB", (w, h), BGREEN); d = ImageDraw.Draw(im); sprout(d, w * .5, w * .42, w * .3, BYEL); vtext(d, (w * .16, w * .95, w * .84, h - w * .2), "새싹은행", "DH", WHITE); d.rectangle((0, h - w * .12, w, h), fill=BYEL); return im

# 유리 광고. 이름마다 붙는 것이다. 판마다 (큰 글씨, 음식 사진, 아래 글)
MENU = {"국수한그릇": [("잔치국수", ["noodle"], "멸치 육수"), ("비빔냉면", ["cold"], "여름 특선"), ("만두국", ["soup"], "포장 됩니다")], "바삭튀김집": [("왕새우튀김", ["fry"], "바로 튀겨 드립니다"), ("모둠튀김", ["fry"], "포장 할인")], "시골밥상": [("청국장 백반", ["redsoup"], "아침 식사 됩니다"), ("제육볶음", ["galbi"], "2인 이상")],
 "불맛닭갈비": [("철판 닭갈비", ["galbi"], "볶음밥 서비스"), ("막국수", ["cold"], "시원합니다")], "얼큰해장국": [("뼈다귀 해장국", ["redsoup"], "24시간 영업"), ("선지국", ["redsoup"], "속이 풀립니다")], "할매순대국": [("순대국", ["soup"], "진한 국물"), ("얼큰 순대국", ["redsoup"], "포장 됩니다")], "모아분식": [("즉석 떡볶이", ["galbi"], "치즈 추가"), ("모둠튀김", ["fry"], "떡볶이와 함께")],
 "호밀식빵집": [("갓 구운 단팥빵", ["bread"], "아침 7시 첫 빵"), ("소보로빵", ["bread"], "3개 묶음 할인")], "별빛다방": [("쌍화차 커피", ["coffee"], "포장 할인"), ("카페라떼", ["coffee"], "따뜻하게")], "기지개커피": [("카페라떼", ["coffee"], "포장 할인"), ("토스트 세트", ["bread"], "아침 메뉴")], "모퉁이커피": [("카페라떼", ["coffee"], "포장 할인")], "앙금팥빵": [("단팥빵", ["bread"], "크림빵 소보로")]}
def frosted(w, h, P, k=1.0):
    im = Image.new("RGB", (w, h), tuple(int(c * k) for c in (226, 224, 212))); im = Image.composite(im, Image.blend(im, Image.new("RGB", (w, h), (196, 190, 176)), .5), noise(w, h, .5 * P, 90)); g = Image.linear_gradient("L").resize((w, h)); return Image.composite(Image.blend(im, Image.new("RGB", (w, h), (150, 148, 140)), .35), im, g.point(lambda v: 255 - v // 2) if k == 1 else g)
def sheet(w, h, head, foods, sub, P):  # 창 아래쪽을 채우는 사진 시트. 큰 글씨가 윗변에 걸친다
    w, h = int(w), int(h); dark = R.random() < .55; im = Image.new("RGB", (w, h), (52, 34, 26) if dark else CREAM); d = ImageDraw.Draw(im); im = Image.composite(im, Image.blend(im, Image.new("RGB", (w, h), ORG if dark else WHITE), .3), Image.radial_gradient("L").resize((w, h))); d = ImageDraw.Draw(im); n = len(foods)
    q = min(w / n * .94, h * .98)
    for i, f in enumerate(foods): photo(im, f, w * (i + .5) / n, h * .53, q)
    d.rectangle((0, h * .86, w, h), fill=(30, 26, 26) if not dark else (150, 30, 26)); text(d, (w * .06, h * .88, w * .94, h * .98), sub, "DH", YEL if not dark else WHITE); return worn(im, .3)
def dot(im, x, y, r, a, b, c):  # 둥근 스티커
    d = ImageDraw.Draw(im); d.ellipse((x - r, y - r, x + r, y + r), fill=c, outline=WHITE, width=max(1, int(r * .08))); text(d, (x - r * .72, y - r * .5, x + r * .72, y - r * .02), a, "BH", WHITE); text(d, (x - r * .66, y + r * .06, x + r * .66, y + r * .44), b, "BH", YEL)
def glass():
    J = json.load(open(H_ + "_street_glass.json")); rects = J["rects"]; path = OUT + "T_Env_StreetGlass_BC.png"; bc = Image.open(path).convert("RGB"); em = Image.open(OUT + "T_Env_StreetGlass_E.png").convert("RGB"); hall = dict(nm="", dr=0, dw=.02)
    jobs = [("%s_%d" % (b["n"], j), s) for b in B for j, s in enumerate(b["shops"])]
    for key, s in jobs:
        x, y, w, h = rects[key]; P = h / 2.4; a, b = s["dr"] * w, (s["dr"] + s["dw"]) * w; m = .08 * P; mull = (.8 if s["dr"] < .5 else .25) * w; e = sorted([0, a, b, mull, w]); panes = [(p + m, q - m) for p, q in zip(e, e[1:]) if q - p > .4 * P and not (p >= a - 1 and q <= b + 1)]; panes.sort(key=lambda q: q[0] - q[1]); dc = (a + b) / 2
        if key + "" in BANK:
            im = frosted(w, h, P); d = ImageDraw.Draw(im); d.rectangle((0, h * .62, w, h), fill=BGREEN); d.rectangle((0, h * .6, w, h * .615), fill=BYEL)
            for i, (p, q) in enumerate(panes):
                c = (p + q) / 2; t = min(q - p, 1.5 * P)
                if i == 0: sprout(d, c, h * .72, t * .13, BYEL); text(d, (p, h * .82, q, h * .92), "새싹은행", "DH", WHITE); u = im.width; po = Image.new("RGB", (int(.62 * P), int(.85 * P)), WHITE); dd = ImageDraw.Draw(po); W, H = po.size; dd.rectangle((0, 0, W, H * .34), fill=BGREEN); text(dd, (W * .08, H * .05, W * .92, H * .29), "새싹 적금", "BH", WHITE); text(dd, (W * .1, H * .4, W * .9, H * .6), "첫 거래 환영", "BH", INK); sprout(dd, W * .5, H * .76, W * .2, BGREEN); im.paste(worn(po, .2), (int(c - W / 2), int(h * .23)))
                else: text(d, (p, h * .3, q, h * .38), "365일", "BH", BGREEN); text(d, (p, h * .4, q, h * .47), "자동화 코너", "DH", INK); text(d, (p, h * .74, q, h * .82), "입금 출금 이체", "DH", WHITE)
            text(d, (a + m, h * .46, b - m, h * .53), "자동문", "DH", INK)
        elif s.get("sign") in VACANT:  # 비어 있는 가게
            im = frosted(w, h, P, .42); d = ImageDraw.Draw(im, "RGBA"); im2 = noise(w, h, .3 * P, 110).point(lambda v: max(0, v - 120)); im = Image.composite(Image.new("RGB", (w, h), (150, 144, 130)), im, im2.point(lambda v: int(v * .5))); d = ImageDraw.Draw(im, "RGBA")
            for _ in range(5): u, v, q = R.uniform(0, w), R.uniform(.25, .8) * h, R.uniform(.1, .2) * P; d.rectangle((u, v, u + q, v + q * 1.3), outline=(196, 190, 170, 150), width=2)  # 떼어 낸 전단지 자국
            p, q = panes[0]; t = min(q - p, 1.7 * P); r = rent(int(t), int(t * .68)); im.paste(r, (int((p + q - t) / 2), int(h * .3)))
            if len(panes) > 1: p, q = panes[1]; t = min(q - p, .6 * P); r = rent(int(t), int(t * 1.1), "문의"); im.paste(r, (int((p + q - t) / 2), int(h * .34)))
        elif s["nm"] in MENU:
            im = frosted(w, h, P); d = ImageDraw.Draw(im); M = MENU[s["nm"]]; i = 0; cafe = s["kind"] in (3, 4)
            for p, q in panes:
                g = q - p
                if g < .75 * P: d.rectangle((p, h * .235, q, h * .96), fill=(250, 220, 60)); vtext(d, (p + g * .16, h * .27, q - g * .16, h * .93), M[(i + 1) % len(M)][0], "BH", RED if i % 2 else BLUE, WHITE); i += 1; continue
                if cafe:  # 카페와 빵집은 액자 같은 세로 포스터
                    n = 2 if g > 1.55 * P and len(M) > 1 else 1; z = min(.78 * P, g / n * .86)
                    for k in range(n): f = M[(i + k) % len(M)]; po = sheet(z, z * 1.36, *f, P); dd = ImageDraw.Draw(po); text(dd, (z * .07, z * .06, z * .93, z * .27), f[0], "BH", WHITE if sum(po.getpixel((3, 3))) < 380 else (110, 50, 24)); u = p + g * (k + .5) / n - z / 2; d.rectangle((u - 3, h * .3 - 3, u + po.width + 3, h * .3 + po.height + 3), fill=(70, 52, 40)); im.paste(po, (int(u), int(h * .3)))
                else:
                    n = 2 if g > 1.9 * P and len(M) > 1 else 1
                    for k in range(n): f = M[(i + k) % len(M)]; u0, u1 = p + g * k / n, p + g * (k + 1) / n; im.paste(sheet(u1 - u0, h * .5, *f, P), (int(u0), int(h * .46))); d = ImageDraw.Draw(im); text(d, (u0 + g / n * .06, h * .385, u1 - g / n * .06, h * .5), f[0], "BH", RED, WHITE, .1)
                i += 1
            if panes and panes[0][1] - panes[0][0] > .75 * P: p, q = panes[0]; r = .17 * P; dot(im, q - r * 1.1, h * (.28 if not cafe else .92), r, "포장", "환영", RED if not cafe else (120, 64, 30))
            d = ImageDraw.Draw(im); text(d, (dc - (b - a) * .3, h * .5, dc + (b - a) * .3, h * .56), "영업 중", "DH", RED); d.rectangle((a + m, h * .68, a + m + .2 * P, h * .68 + .13 * P), fill=BLUE); text(d, (a + m, h * .69, a + m + .2 * P, h * .67 + .13 * P), "카드", "DH", WHITE)
        else: continue
        im = im.filter(ImageFilter.GaussianBlur(.4)); bc.paste(im, (x, y)); r, g, bl = im.split(); k = 0 if s.get("sign") in VACANT else 1; e = Image.merge("RGB", [c.point(lambda v, z=z: int(v * z * k)) for c, z in ((r, .4), (g, .36), (bl, .29))]); em.paste(e.resize((w // 2, h // 2), Image.LANCZOS), (x // 2, y // 2))
    bc.putalpha(Image.new("L", bc.size, 150)); bc.save(path); em.save(OUT + "T_Env_StreetGlass_E.png")
if __name__ == "__main__": signs(); glass()
