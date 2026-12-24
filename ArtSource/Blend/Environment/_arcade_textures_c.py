# 학원 상가 세 번째 장(질감 있는 바탕 재질, 문, 문구 상자, 책등, 옷감, 잎)과 네 번째 장(에셋팩에서 고른 모델의 그림)을 요철 그림과 함께 그린다. _arcade_textures.py가 불러 쓴다
from PIL import ImageChops, ImageEnhance, ImageOps
Image.MAX_IMAGE_PIXELS = None
rc = random.Random(23)


def noise(w, h, cw, ch, seed, blur=0.0):
    # 이어 붙여도 이음매가 없는 얼룩(가운데 128). cw, ch는 얼룩 하나의 크기다
    r_ = random.Random(seed); a, b = max(2, w // cw), max(2, h // ch); m = Image.new("L", (a, b)); m.putdata([r_.randint(0, 255) for _ in range(a * b)])
    t = Image.new("L", (a * 3, b * 3)); [t.paste(m, (i * a, j * b)) for i in range(3) for j in range(3)]
    m = t.resize((w * 3, h * 3), Image.BICUBIC).crop((w, h, w * 2, h * 2)); return wrapblur(m, blur) if blur else m


def wrapblur(m, b):
    w, h = m.size; t = Image.new(m.mode, (w + 64, h + 64)); [t.paste(m, (32 + i * w, 32 + j * h)) for i in (-1, 0, 1) for j in (-1, 0, 1)]; return t.filter(ImageFilter.GaussianBlur(b)).crop((32, 32, 32 + w, 32 + h))


def amp(m, a): return m.point(lambda v: int(128 + (v - 128) * a))
def plus(*ms):
    o = ms[0]
    for m in ms[1:]: o = ImageChops.add(o, m, 1, -128)
    return o
def tint(c, m): return ImageChops.add(Image.new("RGB", m.size, c), Image.merge("RGB", (m,) * 3), 1, -128)


def marks(w, h, n, seed, lo, hi, long_=60, flat=False):
    # 긁힌 자국. 가운데 128인 그림에 밝거나 어두운 선을 긋는다
    r_ = random.Random(seed); m = Image.new("L", (w, h), 128); d = ImageDraw.Draw(m)
    for _ in range(n):
        x, y, a, l = r_.randint(0, w), r_.randint(0, h), r_.uniform(-.25, .25) if flat else r_.uniform(0, 6.3), r_.uniform(8, long_); v = r_.choice((lo, hi)); q = (x + math.cos(a) * l, y + math.sin(a) * l)
        for ox in (-w, 0, w):
            for oy in (-h, 0, h): d.line((x + ox, y + oy, q[0] + ox, q[1] + oy), fill=v, width=1)
    return m


N = 512
def swatch(kind, c, s):
    # 색 하나를 재질로 바꾼다. 색 그림과 높이 그림을 돌려준다
    big = noise(N, N, 170, 170, s, 2)
    if kind == "wood":
        g = plus(amp(noise(N, N, 200, 6, s + 1, .6), .2), amp(noise(N, N, 90, 3, s + 2), .16), amp(big, .16)); d = Image.new("L", (N, N), 128); q = ImageDraw.Draw(d); r_ = random.Random(s)
        for _ in range(130): x, y = r_.randint(0, N), r_.randint(0, N); q.line((x, y, x + r_.randint(10, 60), y), fill=92)
        g = plus(g, d); return tint(c, g), g
    if kind == "metal":
        g = plus(amp(noise(N, N, 260, 2, s + 1), .1), amp(big, .12), amp(marks(N, N, 26, s, 88, 176, 70, True), .6)); return tint(c, g), plus(amp(noise(N, N, 260, 2, s + 1), .22), amp(marks(N, N, 26, s, 88, 128, 70, True), .8))
    if kind == "wall":
        f = noise(N, N, 7, 7, s + 1, 1); g = plus(amp(big, .07), amp(noise(N, N, 40, 40, s + 3, 1), .05), amp(f, .08)); return tint(c, g), amp(f, .4)
    if kind == "cloth":
        w = Image.new("L", (8, 8)); w.putdata([(150 if (x // 2 + y // 2) % 2 else 106) for y in range(8) for x in range(8)]); t = Image.new("L", (N, N)); [t.paste(w, (x, y)) for x in range(0, N, 8) for y in range(0, N, 8)]
        g = plus(amp(t, .5), amp(big, .16), amp(noise(N, N, 5, 5, s), .12)); return tint(c, g), t
    if kind == "paper":
        f = plus(amp(noise(N, N, 16, 2, s + 1), .22), amp(noise(N, N, 3, 3, s + 2), .16)); return tint(c, plus(amp(f, .45), amp(big, .1))), amp(f, .5)
    if kind == "clay":
        f = noise(N, N, 5, 5, s + 1, .6); return tint(c, plus(amp(f, .22), amp(big, .16), amp(noise(N, N, 300, 12, s), .12))), amp(f, .8)
    if kind == "glass":  # 무늬 유리에 복도 불빛이 어린다
        f = noise(N, N, 14, 14, s + 1, 1.5); im = Image.new("L", (N, N), 128); d = ImageDraw.Draw(im); [d.polygon([(x, 0), (x + 90, 0), (x - 110, N), (x - 200, N)], fill=168) for x in (180, 470)]; g = plus(amp(f, .25), wrapblur(im, 6), amp(big, .35)); return tint(c, g), f
    # 플라스틱과 페인트: 오톨도톨한 결, 손때, 흠집
    f = noise(N, N, 3, 3, s + 1); k = amp(marks(N, N, 60, s, 70, 190, 46), .5); return tint(c, plus(amp(f, .12), amp(big, .09), amp(noise(N, N, 40, 40, s + 4, 2), .07), k)), plus(amp(f, .16), amp(marks(N, N, 60, s, 70, 128, 46), .6))


KIND = dict(white="wall", ceil="wall", roomwall="wall", roomblue="wall", roompink="wall", exterior="wall", concrete="wall", wood="wood", dwood="wood", chrome="metal", frame="metal", door="metal", dark="metal", grey="metal", rail="metal", gold="metal",
            kraft="paper", pot="clay", matred="cloth", matblue="cloth", sky="glass", leaf="clay")
itemsC = []   # 이름, 색 그림, 높이 그림
def addc(n, im, h=None): itemsC.append((n, im.convert("RGB"), h or Image.new("L", im.size, 128)))


SOFT = dict(red=(176, 52, 44), blue=(52, 92, 158), green=(62, 128, 84), yellow=(226, 178, 62), pink=(222, 152, 166), purple=(116, 84, 146), orange=(214, 122, 56), mint=(146, 196, 180), base=(38, 37, 38), white=(226, 222, 212), ceil=(234, 232, 224), dark=(58, 59, 62), black=(34, 33, 34))
sw = {}
for i, (k, c) in enumerate(PAL.items()): sw[k] = swatch(KIND.get(k, "plastic"), SOFT.get(k, c), 100 + i * 7); addc("sw:" + k, *sw[k])


def emboss(h, box, up=60, w=10):
    # 눌러 만든 판의 테두리
    d = ImageDraw.Draw(h); x0, y0, x1, y1 = box
    for i in range(w): d.rectangle((x0 + i, y0 + i, x1 - i, y1 - i), outline=int(128 - up * math.sin(i / w * 3.14)))


# --- 문: 색마다 한 장. 창, 눌린 판, 발판, 손때 ---
for i, k in enumerate(("door", "blue", "green", "white", "pink", "mint", "dark", "wood", "dwood", "red")):
    c, h = (m.resize((256, 256)) for m in sw[k]); im = Image.new("RGB", (256, 576)); H = Image.new("L", (256, 576), 128)
    for y in range(0, 576, 256): im.paste(c, (0, y)); H.paste(h, (0, y))
    d = ImageDraw.Draw(im); dk = tuple(int(v * .62) for v in SOFT.get(k, PAL[k])); lt = tuple(min(255, int(v * 1.16) + 10) for v in SOFT.get(k, PAL[k])); g = sw["sky"][0]
    for bx in ((36, 292, 220, 400), (36, 424, 220, 492)): emboss(H, bx, 90, 9); d.rectangle(bx, outline=dk, width=2); d.line((bx[0] + 8, bx[3] - 8, bx[2] - 8, bx[3] - 8), fill=lt, width=2)
    wn = (62, 50, 194, 254); d.rectangle((wn[0] - 10, wn[1] - 10, wn[2] + 10, wn[3] + 10), fill=dk); im.paste(g.crop((0, 0, 132, 204)), wn[:2]); emboss(H, (wn[0] - 12, wn[1] - 12, wn[2] + 12, wn[3] + 12), -90, 11); H.paste(sw["sky"][1].crop((0, 0, 132, 204)), wn[:2])
    for x in range(wn[0], wn[2], 22): d.line((x, wn[1], x, wn[3]), fill=(150, 160, 164))   # 철망 유리
    for y in range(wn[1], wn[3], 22): d.line((wn[0], y, wn[2], y), fill=(150, 160, 164))
    if k not in ("wood", "dwood"): im.paste(sw["chrome"][0].resize((256, 256)).crop((0, 0, 236, 56)), (10, 512)); d.rectangle((10, 512, 245, 567), outline=(120, 122, 124), width=2); [d.ellipse((x - 3, y - 3, x + 3, y + 3), fill=(110, 112, 114)) for x in (20, 128, 236) for y in (520, 560)]
    sm = Image.new("L", (256, 576), 0); q = ImageDraw.Draw(sm); q.ellipse((186, 262, 262, 372), fill=70); q.rectangle((0, 470, 256, 576), fill=60); q.rectangle((0, 0, 5, 576), fill=120); q.rectangle((250, 0, 256, 576), fill=120); sm = sm.filter(ImageFilter.GaussianBlur(14)); im = Image.composite(Image.new("RGB", im.size, (70, 60, 50)), im, sm); addc("door_" + k, im, H)

# --- 문방구 상자 앞면 ---
G = [("변신\n로보트", "blue", "yellow", "robot"), ("왕딱지", "red", "white", "disc"), ("팽이", "purple", "yellow", "top"), ("공기놀이", "pink", "white", "balls"), ("크레파스\n24색", "yellow", "red", "crayon"), ("물총", "mint", "navy", "gun"), ("미니카", "orange", "white", "car"), ("지우개\n똥 청소기", "green", "white", "disc"), ("비눗방울", "sky", "blue", "balls"), ("색종이", "white", "red", "crayon"), ("요요", "navy", "yellow", "disc"), ("리코더", "cream", "green", "crayon")]
for i, (t, bg, fg, pic) in enumerate(G):
    c = SOFT.get(bg, PAL[bg]); im = tint(c, amp(noise(256, 256, 90, 90, 900 + i, 2), .14)); d = ImageDraw.Draw(im); f = PAL[fg]; d.polygon([(0, 150), (256, 96), (256, 256), (0, 256)], fill=tuple(int(v * .72) for v in c)); x, y = 128, 178
    if pic == "robot": d.rectangle((92, 130, 164, 200), fill=(196, 200, 204), outline=(40, 40, 40), width=3); d.rectangle((106, 104, 150, 134), fill=(200, 50, 44), outline=(40, 40, 40), width=3); [d.ellipse((a, 112, a + 10, 122), fill=(250, 230, 90)) for a in (112, 134)]; [d.rectangle(b, fill=(60, 80, 150), outline=(40, 40, 40), width=3) for b in ((70, 136, 90, 190), (166, 136, 186, 190), (98, 202, 122, 246), (134, 202, 158, 246))]
    elif pic == "disc": [d.ellipse((x - r_, y - r_, x + r_, y + r_), fill=q) for r_, q in ((62, (40, 40, 44)), (54, (240, 196, 60)), (38, (200, 60, 50)), (16, (245, 240, 225)))]
    elif pic == "top": d.polygon([(70, 150), (186, 150), (128, 240)], fill=(220, 70, 60), outline=(40, 40, 40)); d.ellipse((66, 132, 190, 168), fill=(250, 210, 80), outline=(40, 40, 40), width=3); d.rectangle((122, 106, 134, 140), fill=(200, 160, 100))
    elif pic == "balls": [d.ellipse((a - 24, b - 24, a + 24, b + 24), fill=q, outline=(250, 250, 250), width=3) for a, b, q in ((80, 200, (230, 90, 90)), (130, 176, (90, 160, 220)), (180, 206, (250, 200, 80)), (108, 226, (120, 190, 120)))]
    elif pic == "crayon": [(d.rectangle((40 + j * 24, 150, 58 + j * 24, 240), fill=q), d.polygon([(40 + j * 24, 150), (58 + j * 24, 150), (49 + j * 24, 126)], fill=q)) for j, q in enumerate(((210, 60, 50), (240, 150, 50), (250, 210, 70), (90, 170, 90), (70, 130, 200), (120, 80, 160), (60, 50, 50)))]
    elif pic == "gun": d.polygon([(60, 150), (196, 150), (196, 176), (128, 180), (118, 232), (84, 232), (90, 182), (60, 180)], fill=(90, 190, 90), outline=(40, 40, 40)); d.ellipse((96, 122, 150, 158), fill=(250, 150, 60))
    else: d.rounded_rectangle((44, 164, 212, 212), 14, fill=(210, 50, 44)); d.polygon([(80, 166), (104, 132), (160, 132), (184, 166)], fill=(120, 170, 200)); [d.ellipse((a, 194, a + 40, 234), fill=(30, 30, 32), outline=(190, 190, 190), width=5) for a in (62, 154)]
    text(d, (16, 14, 240, 92), t, ("black", "yeon", "gugi", "cute", "jua")[i % 5], f, (40, 36, 40) if sum(f) > 380 else (245, 240, 230), 3); d.rectangle((0, 0, 255, 255), outline=tuple(int(v * .6) for v in c), width=3); addc("goods%d" % i, im)
# 책등과 공책
for i in range(18):
    c = rc.choice(((150, 52, 44), (52, 84, 136), (64, 112, 78), (196, 158, 76), (92, 70, 116), (214, 206, 186), (60, 56, 58), (168, 100, 60), (120, 150, 160))); im = tint(c, plus(amp(noise(64, 320, 30, 90, i), .16), amp(noise(64, 320, 2, 2, i), .14))); d = ImageDraw.Draw(im); f = (236, 214, 150) if sum(c) < 420 else (70, 50, 40); H = Image.new("L", (64, 320), 128); [(d.rectangle((0, y, 63, y + 3), fill=f), ImageDraw.Draw(H).rectangle((0, y, 63, y + 5), fill=170)) for y in (24, 34, 280)]
    text(d, (12, 52, 52, 236), "\n".join(("논술의신", "이순신", "흥부전", "세계사", "맞춤법", "속담", "동시집", "심청전", "과학왕")[i % 9]), ("song", "do", "myeong", "gugi")[i % 4], f); d.line((1, 0, 1, 320), fill=tuple(int(v * .55) for v in c), width=3); d.line((62, 0, 62, 320), fill=tuple(int(v * .7) for v in c), width=3); addc("spine%d" % i, im, H)
im = tint((232, 224, 204), amp(noise(128, 64, 200, 2, 5), .3)); addc("pages", im, amp(noise(128, 64, 200, 2, 5), .5))
# --- 옷감 ---
def fabric(n, c, draw=None, s=0, k=.5):
    im, h = swatch("cloth", c, 400 + s); im, h = im.resize((256, 256)), h.resize((256, 256)); d = ImageDraw.Draw(im, "RGBA"); draw and draw(d); w = plus(amp(noise(256, 256, 22, 120, 60 + s, 5), .8), amp(noise(256, 256, 60, 60, 80 + s, 6), .5)); im = ImageChops.add(im, Image.merge("RGB", (amp(w, .3),) * 3), 1, -128); addc(n, im, plus(amp(h, .3), amp(w, 1.0)))
fabric("fab0", (226, 224, 218), None, 0); fabric("fab1", (48, 58, 88), None, 1); fabric("fab2", (206, 218, 230), lambda d: [d.rectangle((x, 0, x + 5, 256), fill=(90, 120, 170, 210)) for x in range(0, 256, 16)], 2)
fabric("fab3", (168, 58, 50), lambda d: ([d.rectangle((x, 0, x + 20, 256), fill=(40, 40, 46, 110)) for x in range(0, 256, 42)], [d.rectangle((0, y, 256, y + 20), fill=(40, 40, 46, 110)) for y in range(0, 256, 42)]), 3)
fabric("fab4", (88, 110, 142), None, 4); fabric("fab5", (120, 96, 72), None, 5); fabric("fab6", (214, 168, 176), lambda d: [d.ellipse((x + (y // 32 % 2) * 16, y, x + 10 + (y // 32 % 2) * 16, y + 10), fill=(250, 244, 240, 230)) for x in range(0, 256, 32) for y in range(0, 256, 32)], 6); fabric("fab7", (62, 88, 72), lambda d: [d.line((0, y, 256, y), fill=(30, 44, 36, 255), width=5) for y in range(0, 256, 42)], 7); fabric("fab8", (44, 43, 46), None, 8); fabric("fab9", (198, 176, 138), None, 9)
# --- 잎: 가운데 맥과 옆맥 ---
for n, c, v in (("leafA", (70, 112, 58), 26), ("leafB", (52, 96, 60), 18)):
    im = tint(c, plus(amp(noise(128, 512, 30, 160, 7, 3), .3), amp(noise(128, 512, 3, 20, 8), .16))); H = Image.new("L", (128, 512), 128); d, h = ImageDraw.Draw(im), ImageDraw.Draw(H); lt = tuple(min(255, int(q * 1.45) + 14) for q in c)
    for y in range(-60, 512, v): [(d.line((64, y + 46, 64 + s_ * 64, y), fill=tuple(int(q * 1.16) for q in c), width=2), h.line((64, y + 46, 64 + s_ * 64, y), fill=96, width=3)) for s_ in (-1, 1)]
    d.line((64, 0, 64, 512), fill=lt, width=6); h.line((64, 0, 64, 512), fill=190, width=8); d.line((2, 0, 2, 512), fill=(170, 176, 96), width=4); d.line((125, 0, 125, 512), fill=(170, 176, 96), width=4); addc(n, im, H.filter(ImageFilter.GaussianBlur(1)))
im = tint((74, 54, 40), plus(amp(noise(128, 128, 6, 6, 3), .5), amp(noise(128, 128, 20, 20, 4), .3))); addc("soil", im, noise(128, 128, 6, 6, 3))


def normal(h, k): g = lambda dx, dy: ImageChops.subtract(ImageChops.offset(h, dx, dy), ImageChops.offset(h, -dx, -dy), k, 128); return Image.merge("RGB", (g(1, 0), g(0, -1), Image.new("L", h.size, 250)))


def packpage(items, W, H_, p, name, scale):
    # 높이 순으로 줄을 채우고 색, 요철 그림을 저장한다. 둘레는 가장자리 색을 늘려 번짐을 막는다
    x = y = 8; row = 0; A = Image.new("RGB", (W, H_), (128, 128, 128)); Z = Image.new("RGB", (W, H_), (128, 128, 250))
    for n, im, nm in sorted(items, key=lambda q: (-q[1].height, -q[1].width)):
        w, h = im.size
        if x + w + 8 > W: x = 8; y += row + 8; row = 0
        assert y + h + 4 <= H_, (name, n, y + h)
        for o in (4, 2, 0): A.paste(im.resize((w + o * 2, h + o * 2)), (x - o, y - o)); Z.paste(nm.resize((w + o * 2, h + o * 2)), (x - o, y - o))
        result[n] = [(x + 1) / W, 1 - (y + h - 1) / H_, (x + w - 1) / W, 1 - (y + 1) / H_, p]; x += w + 8; row = max(row, h)
    A.save(OUT + name + "_BC.png"); Z.save(OUT + name + "_N.png"); print(name, "쓴 높이", y + row, "/", H_)


result = json.load(open(HERE_ + "/_arcade_atlas.json"))
packpage([(n, im, normal(h, 1.6 if n.startswith("sw:") else 1.3)) for n, im, h in itemsC], 4096, 4096, 2, "T_Env_ArcadeC", 1)

# --- 팩에서 고른 모델: 모델이 쓰는 부분만 오려 담는다. 어두운 그림은 밝히고 채도를 조금 낮춘다 ---
TP = ROOT + "/Assets/Furniture Mega Pack/Textures/"; PP = ROOT + "/Assets/09. ThirdParty/PSX Mega Pack/Textures/"
raw = os.environ.get("TEMP", "") + "/assets_raw.json"
if os.path.exists(raw):
    import glob
    assets = json.load(open(raw)); src = {}; crops = {}
    def tex(n):
        # 재질 이름으로 색과 요철 그림을 찾는다
        if n in src: return src[n]
        b = n.split(".")[0]; f = None; nm = None
        if b.startswith("mat_"):
            k = b[4:]; k = {"ClosetDrawerShelves": "Closet", "KitchenCollection": "Kitchen"}.get(k, k); g = [q for q in glob.glob(TP + "**/*AlbedoTransparency.png", recursive=True) if "/%s/" % k in q.replace("\\", "/")]
            if g: f = Image.open(g[0]).convert("RGB"); nm = Image.open(g[0].replace("AlbedoTransparency", "Normal")).convert("RGB")
        elif os.path.exists(PP + b + ".png"):
            f = Image.open(PP + b + ".png").convert("RGB"); m = ImageOps.grayscale(f).resize((1, 1), Image.BOX).getpixel((0, 0)); f = f.resize((f.width * 2, f.height * 2), Image.LANCZOS)
            if m < 118: q = max(.42, math.log(118 / 255) / math.log(max(m, 8) / 255)); f = ImageEnhance.Color(f.point(lambda v: int(255 * (v / 255) ** q))).enhance(.9 if b.startswith("pc_") else 1.5); f = ImageEnhance.Contrast(f).enhance(1.3)
            if b.startswith("cardboard"): f = ImageChops.add(f, Image.new("RGB", f.size, (178 - 118, 142 - 112, 98 - 96)))
            nm = normal(ImageOps.grayscale(f).filter(ImageFilter.GaussianBlur(1)), 3)
        if f is None: f = Image.new("RGB", (32, 32), (44, 45, 48) if "black" in b.lower() else (150, 152, 154)); nm = Image.new("RGB", (32, 32), (128, 128, 250))
        g = Image.effect_noise(f.size, 20); f = ImageChops.add(f, Image.merge("RGB", (plus(amp(g, .22), amp(cloud(*f.size, max(24, f.width // 9), 40, 5, 3), .3)),) * 3), 1, -128)  # 한 가지 색으로 칠한 곳에도 결을 준다
        src[n] = (f, nm); return src[n]
    SIZE = lambda n: 512 if n.startswith(("Chair", "Table")) else 448 if n[0].isupper() else 384
    items = []
    for n, a in assets.items():
        a["f"] = [f for f in a["f"] if not f[2].startswith("glass_mp")]
        for t in sorted({f[2] for f in a["f"]}):
            uv = [q for f in a["f"] if f[2] == t for q in f[1]]; u0, v0, u1, v1 = min(q[0] for q in uv), min(q[1] for q in uv), max(q[0] for q in uv), max(q[1] for q in uv); f, nm = tex(t); key = (t.split(".")[0], round(u0, 2), round(v0, 2), round(u1, 2), round(v1, 2))
            if key not in crops:
                W, H_ = f.size; bx = (math.floor(u0 * W), math.floor((1 - v1) * H_), max(math.floor(u0 * W) + 4, math.ceil(u1 * W)), max(math.floor((1 - v1) * H_) + 4, math.ceil((1 - v0) * H_))); w, h = bx[2] - bx[0], bx[3] - bx[1]; k = min(1, SIZE(n) / max(w, h)); o = []
                for im in (f, nm):
                    c = Image.new("RGB", (w, h))
                    for i in range(math.floor(bx[0] / W), math.ceil(bx[2] / W)):
                        for j in range(math.floor(bx[1] / H_), math.ceil(bx[3] / H_)): c.paste(im, (i * W - bx[0], j * H_ - bx[1]))
                    o.append(c.resize((max(4, round(w * k)), max(4, round(h * k))), Image.LANCZOS))
                crops[key] = ("as%d" % len(crops), bx[0] / W, 1 - bx[3] / H_, bx[2] / W, 1 - bx[1] / H_); items.append((crops[key][0], *o))
            for q in a["f"]:
                if q[2] == t: q.append(crops[key])
    packpage(items, 4096, 2048, 3, "T_Env_ArcadeD", 1)
    for a in assets.values():
        for f in a["f"]:
            k, u0, v0, u1, v1 = f.pop(); r_ = result[k]; f[1] = [[round(r_[0] + (r_[2] - r_[0]) * (u - u0) / (u1 - u0), 5), round(r_[1] + (r_[3] - r_[1]) * (v - v0) / (v1 - v0), 5)] for u, v in f[1]]; f.pop(2)
    json.dump(assets, open(HERE_ + "/_arcade_assets.json", "w"), separators=(",", ":"))
json.dump(result, open(HERE_ + "/_arcade_atlas.json", "w"))

# --- 두 번째 장(벽돌, 타일, 널판 등)의 요철 ---
B_ = Image.open(OUT + "T_Env_ArcadeB_BC.png").convert("L"); Hb = Image.new("L", B_.size, 128)
for n, uv in result.items():
    if uv[4] == 1 and n.startswith(("brick", "tile", "plank", "shutter", "lattice", "alu", "box", "top", "hydrant", "vend")): bx = (int(uv[0] * S), int((1 - uv[3]) * S), int(uv[2] * S) + 1, int((1 - uv[1]) * S) + 1); Hb.paste(B_.crop(bx).filter(ImageFilter.GaussianBlur(1.2)), bx[:2])
normal(Hb, 2.0).save(OUT + "T_Env_ArcadeB_N.png")
