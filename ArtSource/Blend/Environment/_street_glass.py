# 거리 가게의 불투명 유리창 그림 한 장(T_Env_StreetGlass)과 자리표(_street_glass.json)를 그리는 스크립트. 프로젝트 폴더에서 실행한다
import sys, json, random, math
sys.path.insert(0, "ArtSource/Blend/Environment")
from PIL import Image, ImageDraw, ImageFont, ImageFilter
from _street_data import B
OUT = "Assets/05. Art/Models/Environment/"; F = "ArtSource/Fonts/"; W0, H0 = 4096, 2048; HG = 2.4
FONTS = {"JUA": "Assets/08. Fonts/BMJUA_ttf.ttf", "BH": F + "BlackHanSans-Regular.ttf", "DH": F + "DoHyeon-Regular.ttf"}
rng = random.Random(77)
WHITE, INK, RED, BLUE, GREEN, YEL, ORG, WINE, BRN, TEAL = (246, 245, 240), (38, 36, 38), (196, 40, 38), (32, 78, 164), (24, 106, 68), (242, 200, 56), (224, 112, 36), (116, 30, 42), (92, 60, 38), (22, 116, 122)
# 가게 종류마다 붙는 말. 0 옷 1 신발 2 잡화 3 카페 4 빵 5 책 6 미용 7 식당
SAY = [["신상 입고", "전 품목 세일", "수선 환영"], ["특가 세일", "신상 입고", "굽 수리"], ["할인 행사", "신상품 입고", "도매 환영"], ["따뜻한 커피", "포장 할인", "시원한 음료"], ["갓 구운 빵", "선물 포장", "단체 주문"], ["신간 입고", "학생 할인", "매입 환영"], ["예약 환영", "첫 방문 할인", "남녀 커트"], ["점심 특선", "포장됩니다", "단체석 완비"]]
MENU = {3: ["아메리카노", "카페라떼", "유자차", "대추차", "토스트"], 4: ["단팥빵", "소보로", "꽈배기", "크림빵", "식빵"], 6: ["커트", "파마", "염색", "드라이", "두피 관리"]}

def fnt(k, n): return ImageFont.truetype(FONTS[k], max(6, int(n)))
def text(d, box, t, k, fill, stroke=None):  # 상자에 꽉 차게 가운데로 쓴다
    w, h = box[2] - box[0], box[3] - box[1]; n = h * 1.4
    if w < 8 or h < 6: return
    while True:
        sw = int(n * .06) if stroke else 0; f = fnt(k, n); b = d.textbbox((0, 0), t, font=f, stroke_width=sw)
        if (b[2] - b[0] <= w and b[3] - b[1] <= h) or n < 7: break
        n *= .94
    d.text((box[0] + (w - b[2] + b[0]) / 2 - b[0], box[1] + (h - b[3] + b[1]) / 2 - b[1]), t, font=f, fill=fill, stroke_width=sw, stroke_fill=stroke)
def vtext(d, box, t, k, fill, stroke=None):  # 세로로 쓴다
    t = t.replace(" ", ""); z = (box[3] - box[1]) / len(t); [text(d, (box[0], box[1] + z * i + z * .06, box[2], box[1] + z * (i + .94)), c, k, fill, stroke) for i, c in enumerate(t)]
def frost(w, h, P, pleat):  # 불투명 유리. 안쪽은 흐린 그늘만 비친다
    a = Image.new("RGB", (w, h), (206, 212, 210)); d = ImageDraw.Draw(a)
    for _ in range(max(3, int(w / P * 2))): x, y, r = rng.uniform(0, w), rng.uniform(h * .35, h), rng.uniform(.2, .55) * P; d.ellipse((x - r, y - r, x + r, y + r * 1.5), fill=rng.choice([(184, 188, 184), (190, 184, 174), (176, 184, 188)]))
    a = a.filter(ImageFilter.GaussianBlur(.22 * P)); g = Image.linear_gradient("L").resize((w, h)); a = Image.composite(Image.blend(a, Image.new("RGB", (w, h), (120, 126, 126)), .3), a, g)
    if pleat:  # 안쪽에 친 주름 커튼
        c = Image.new("L", (w, 1)); c.putdata([int(128 + 90 * math.sin(x / P * 2 * math.pi / .11)) for x in range(w)]); a = Image.composite(Image.blend(a, Image.new("RGB", (w, h), (250, 250, 244)), .45), Image.blend(a, Image.new("RGB", (w, h), (122, 126, 122)), .22), c.resize((w, h)))
    return a
def paper(im, x, y, w, h, P, head, body, kind):  # 테이프로 붙인 전단지
    c = rng.choice([WHITE, WHITE, (250, 240, 190), (250, 214, 206), (206, 228, 240)]); p = Image.new("RGBA", (int(w), int(h)), c + (255,)); d = ImageDraw.Draw(p); k = rng.choice([RED, BLUE, GREEN, INK]); W, H = p.size
    if kind == 0: d.rectangle((0, 0, W, H * .3), fill=k); text(d, (W * .06, H * .05, W * .94, H * .26), head, "BH", WHITE)
    else: text(d, (W * .06, H * .05, W * .94, H * .3), head, "BH", k)
    if body: [text(d, (W * .08, H * (.36 + i * .15), W * .92, H * (.48 + i * .15)), t, "DH", INK) for i, t in enumerate(body[:4])]
    else: [d.rectangle((W * .12, H * (.4 + i * .1), W * rng.uniform(.6, .9), H * (.4 + i * .1) + max(1, H * .025)), fill=(120, 118, 116)) for i in range(5)]
    q = Image.new("RGBA", (W + 4, H + 4), (90, 92, 90, 90)); q.paste(p, (0, 0)); q = q.rotate(rng.uniform(-3, 3), expand=True, resample=Image.BICUBIC); im.paste(q, (int(x), int(y)), q)
    t = ImageDraw.Draw(im, "RGBA"); s = .035 * P; [t.rectangle((x + W * u - s, y - s * .4, x + W * u + s, y + s * 1.1), fill=(236, 226, 176, 200)) for u in (.12, .88)]
def price(): return "%d천원" % rng.randint(3, 9)
def draw(s, P, style):
    w, h = int((s["x1"] - s["x0"] - .4) * P), int(HG * P); im = frost(w, h, P, style == "pleat"); d = ImageDraw.Draw(im); m = .09 * P; kind, words = s["kind"], s["sub"].split(); main = rng.choice([RED, BLUE, GREEN, WINE, TEAL, BRN])
    a, b = s["dr"], s["dr"] + s["dw"]; e = [0, a, b, .8 if a < .5 else .25, 1]; e.sort(); panes = [(p * w + m, q * w - m) for p, q in zip(e, e[1:]) if (q - p) * w > .42 * P and not (p >= a - .01 and q <= b + .01)]; door = (a * w + m, b * w - m); panes.sort(key=lambda q: q[0] - q[1])
    if style == "band":  # 가운데만 불투명 띠, 위는 어두운 유리
        d.rectangle((0, 0, w, h * .27), fill=(74, 84, 88)); d.polygon([(w * .3, 0), (w * .42, 0), (w * .36, h * .27), (w * .24, h * .27)], fill=(92, 102, 106)); d.rectangle((0, h * .27, w, h * .285), fill=main)
    if style == "film":  # 색 시트지
        d.rectangle((0, h * .5, w, h), fill=main); d.rectangle((0, h * .485, w, h * .497), fill=main)
    say = SAY[kind][:]; rng.shuffle(say); items = MENU.get(kind) or (words if len(words) > 1 else words + SAY[kind][:2])
    dc = (door[0] + door[1]) / 2; dw = door[1] - door[0]; fg = WHITE if style == "film" else main
    if style != "pleat" or rng.random() < .5: text(d, (dc - dw * .32, h * (.35 if style == "film" else .44), dc + dw * .32, h * (.44 if style == "film" else .53)), rng.choice(["영업 중", "어서 오십시오", "미시오", "자동문"]), "DH", fg if style != "film" else INK)
    if style in ("clean", "pleat"):  # 이름만 작게
        if panes and rng.random() < .7: x0, x1 = panes[0]; text(d, (x0 + (x1 - x0) * .1, h * .36, x1 - (x1 - x0) * .1, h * .5), s["nm"], s["font"], main)
        return im
    for i, (x0, x1) in enumerate(panes):
        pw = x1 - x0
        if i and pw < .8 * P and style in ("letter", "film", "band"):  # 좁은 칸은 세로 글씨
            q = min(pw * .8, .24 * P); t = say[i % 3].replace(" ", ""); z = h * (.54 if style == "film" else .33 if style == "band" else .24); vtext(d, ((x0 + x1 - q) / 2, z, (x0 + x1 + q) / 2, min(h * .95, z + len(t) * q * 1.08)), t, "BH", WHITE if style == "film" else main, None if style == "film" else WHITE); continue
        if style == "film":
            if i == 0: text(d, (x0, h * .55, x1, h * .7), s["nm"], s["font"], WHITE); text(d, (x0, h * .74, x1, h * .84), s["sub"], "DH", YEL)
            else: text(d, (x0, h * .58, x1, h * .7), say[i % 3], "DH", WHITE)
            if rng.random() < .6: paper(im, x0 + pw * .3, h * .235, min(.5 * P, pw * .4), .55 * P * min(1, pw * .4 / (.5 * P)), P, say[(i + 1) % 3], None, 0)
        elif style == "letter" or (style == "band" and i == 0):  # 글씨 스티커. 가로 창틀(위에서 0.21) 아래에 둔다
            z = h * (.32 if style == "band" else .24); cs = [RED, BLUE, GREEN, ORG, INK]; rng.shuffle(cs)
            for n, t in enumerate(([s["nm"]] if i == 0 else []) + (items if i == 0 else say)[:3]): q = h * (.13 if n == 0 else .1); text(d, (x0, z, x1, z + q), t, rng.choice(["BH", "DH", "JUA"]), cs[n], WHITE); z += q + h * .035
        else:  # 전단지 여러 장
            if kind in MENU or kind == 7: ww = min(pw * .8, .85 * P); paper(im, x0 + pw * .08, h * .235, ww, min(1.05 * P, ww * 1.25), P, "가격표" if kind == 6 else "차림표", ["%s %s" % (t, price()) for t in items], 0); y0 = h * .235 + min(1.05 * P, ww * 1.25) + .12 * P
            else: i < 2 and text(d, (x0, h * .04, x1, h * .175), say[i], "BH", [RED, BLUE][i], WHITE); y0 = h * .25
            c = max(1, int(pw / (.42 * P))); r = max(1, int((h * .84 - y0) / (.5 * P)))
            for u in range(c):
                for v in range(r):
                    if rng.random() < .8: pp = min(.33 * P, pw * .8); paper(im, x0 + pw * u / c + rng.uniform(0, .05) * P, y0 + v * .5 * P + rng.uniform(0, .05) * P, pp, pp * 1.36, P, rng.choice(say + words + ["공지", "구인"]), None, rng.randint(0, 1))
    return im
styles = []
def pick():
    if not styles: styles.extend(["clean", "pleat", "film", "band", "letter", "flyer", "flyer", "letter"]); rng.shuffle(styles)
    return styles.pop()
jobs = [("plain", dict(x0=0, x1=2.4, kind=3, sub="", nm="", dr=.4, dw=.3, font="DH"), 100, None)] + [("hall%d" % i, dict(x0=0, x1=2.85, kind=7, sub="숯불구이 갈비탕", nm="장터한우마을", dr=.0, dw=.02, font="BH"), 90, ["film", "pleat", "letter", "clean"][i]) for i in range(4)]
for b in B:
    for j, s in enumerate(b["shops"]): jobs.append(("%s_%d" % (b["n"], j), s, 64 if b["n"].startswith("End") else 160, pick()))
bc = Image.new("RGB", (W0, H0), (190, 196, 194)); rects = {}; x = y = row = 0
for key, s, P, st in sorted(jobs, key=lambda q: -q[2]):
    im = frost(int(2 * P), int(HG * P), P, True) if key == "plain" else draw(s, P, st); w, h = im.size
    if x + w + 4 > W0: x, y, row = 0, y + row + 4, 0
    assert y + h <= H0, ("유리 그림이 넘친다", key, y)
    bc.paste(im, (x, y)); rects[key] = [x, y, w, h]; row = max(row, h); x += w + 4
print("유리", len(rects), "쓴 높이", y + row); json.dump(dict(size=[W0, H0], rects=rects), open("ArtSource/Blend/Environment/_street_glass.json", "w"))
r, g, b = bc.split(); em = Image.merge("RGB", (r.point(lambda v: int(v * .4)), g.point(lambda v: int(v * .36)), b.point(lambda v: int(v * .29)))); im = bc.copy(); im.putalpha(Image.new("L", (W0, H0), 150)); im.save(OUT + "T_Env_StreetGlass_BC.png"); em.resize((2048, 1024), Image.LANCZOS).save(OUT + "T_Env_StreetGlass_E.png")
