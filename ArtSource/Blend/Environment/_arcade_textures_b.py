# 학원 상가 두 번째 장: 벽 간판, 세로 간판, 긴 입간판, 상자, 셔터, 나무 문, 타일, 진열품과 돌판 벽. _arcade_textures.py가 불러 쓴다
first = len(queue)
W255 = (255, 255, 255, 255)
C = lambda k, a=255: (PAL[k] if isinstance(k, str) else k) + (a,)
rb = random.Random(11)


def cloud(w, h, cell, amp, seed, blur=1.0):
    # 부드러운 얼룩. 가운데 값은 128이고 amp만큼 오르내린다
    r_ = random.Random(seed); m = Image.new("L", (max(2, w // cell + 3), max(2, h // cell + 3))); m.putdata([int(128 + r_.uniform(-amp, amp)) for _ in range(m.size[0] * m.size[1])])
    return m.resize((w + cell * 2, h + cell * 2), Image.BICUBIC).crop((cell, cell, cell + w, cell + h)).filter(ImageFilter.GaussianBlur(blur))


def shade(im, mask):
    # 얼룩만큼 밝기를 바꾼다
    from PIL import ImageChops
    m = Image.merge("RGB", (mask,) * 3); a = im.getchannel("A"); o = ImageChops.add(im.convert("RGB"), m, 1, -128).convert("RGBA"); o.putalpha(a); return o


# --- 벽 간판(가로 6.1 : 1) --- 번호: 모양, 큰 글자색, 바탕, 테두리색
F = {"101": ("split", "white", "green", "yellow"), "102": ("shadow", "white", "red", "yellow"), "103": ("plain", "red", "yellow", "black"), "104": ("line", "cream", "black", "gold"),
     "105": ("plain", "navy", "white", "red"), "106": ("line", "white", "pink", "purple"), "107": ("split", "white", "blue", "sky"), "108": ("shadow", "black", "cream", "green"),
     "109": ("plain", "yellow", "red", "white"), "110": ("line", "cream", "dwood", "wood"), "111": ("plain", "yellow", "purple", "red"), "201": ("shadow", "yellow", "navy", "red"),
     "202": ("line", "purple", "white", "pink"), "203": ("shadow", "mint", "black", "purple"), "204": ("split", "white", "red", "black"), "205": ("plain", "black", "wood", "dwood"),
     "206": ("plain", "white", "red", "navy"), "207": ("line", "white", "purple", "gold"), "208": ("shadow", "white", "orange", "blue"), "209": ("plain", "cream", "dwood", "gold"),
     "210": ("split", "black", "yellow", "orange"), "211": ("shadow", "white", "leaf", "navy")}
TEL = ["뛰어오면 3초", "사장님 계심", "오늘도 엽니다", "문의 환영", "주차 불가", "카드 됩니다", "들어와 보세요"]
for i, (no, big, sub, _, _, f) in enumerate(SIGNS):
    kind, fg, bg, ac = F[no]; im = Image.new("RGBA", (1024, 168), C(bg)); d = ImageDraw.Draw(im)
    if kind == "split": d.rectangle((0, 0, 210, 168), fill=C(ac)); text(d, (16, 30, 196, 138), sub.replace(" ", "\n", 1), "do", C(bg)); text(d, (236, 18, 1000, 150), big, f, C(fg))
    elif kind == "shadow": text(d, (31, 21, 727, 153), big, f, C(ac)); text(d, (24, 14, 720, 146), big, f, C(fg)); text(d, (750, 40, 1000, 128), sub.replace(" ", "\n", 1), "jua", C(fg))
    elif kind == "line": d.rectangle((10, 10, 1013, 157), outline=C(ac), width=6); text(d, (40, 22, 984, 116), big, f, C(fg)); text(d, (200, 120, 824, 148), sub, "do", C(fg if no == "202" else ac))
    else: d.rectangle((0, 140, 1024, 168), fill=C(ac)); text(d, (30, 10, 700, 132), big, f, C(fg)); text(d, (730, 34, 1000, 110), TEL[i % 7], "gaegu", C(fg))
    add("fas" + no, im)
# 벽에 바로 붙인 글자(바탕이 투명하다)
for no, f, c in (("104", "song", (214, 176, 96)), ("202", "cute", (206, 84, 130)), ("205", "yeon", (40, 34, 30)), ("111", "brush", (150, 40, 40))):
    n = [s for s in SIGNS if s[0] == no][0][1]; im = Image.new("RGBA", (1024, 168), c + (0,)); text(ImageDraw.Draw(im), (20, 8, 1004, 160), n, f, c + (255,)); add("let" + no, im)
# 세로 간판
for k, t, f, bg, fg in (("v103", "열쇠\n도장", "black", "yellow", "red"), ("v109", "직업\n소개소", "black", "red", "white"), ("v104", "증명\n사진", "song", "navy", "cream"), ("v205", "바둑", "myeong", "cream", "black"), ("v210", "주산\n암산", "gugi", "orange", "white"), ("v208", "미술", "gaegu", "mint", "dwood")):
    im = Image.new("RGBA", (224, 640), C(bg)); d = ImageDraw.Draw(im); d.rectangle((8, 8, 215, 631), outline=C(fg), width=6); text(d, (28, 34, 196, 606), "\n".join(t.replace("\n", "")), f, C(fg)); add(k, im)

# --- 긴 입간판 ---
B = [("수학 100점", "안 되면\n99점", "구구단 수학 204호", "red", "white", "yellow", "black"), ("영어", "3일이면\n인사는 한다", "왓츠업 영어학원 201호", "navy", "white", "orange", "gugi"), ("두피까지\n웃는다", "커트 염색 면도", "우리동네 이발관", "white", "navy", "red", "song"),
     ("세탁\n하나 더", "양말 한 짝도\n받습니다", "뽀송 세탁소", "blue", "white", "sky", "jua"), ("발톱도\n손톱이다", "네일 패디", "달님 네일", "pink", "purple", "white", "cute"), ("관원\n모집", "발차기 하나로\n인생이 바뀐\n사람 없음", "불호랑이 태권도", "black", "white", "red", "black"),
     ("떡볶이", "어제보다\n맵다", "엄마손 분식", "red", "yellow", "orange", "yeon"), ("급구", "사람\n아무나", "직업소개소 109호", "yellow", "red", "cream", "black"), ("피아노", "젓가락으로 시작해\n젓가락으로 끝난다", "도레미 피아노", "purple", "white", "gold", "myeong"),
     ("사주", "어제 일은\n잘 맞춤", "용한 철학관", "dwood", "yellow", "red", "brush"), ("코딩", "에러는\n숙제입니다", "코딩꾸러기 203호", "black", "mint", "purple", "do"), ("그림", "못 그려도\n액자는 해 드림", "몽당연필 미술", "mint", "navy", "yellow", "gaegu")]
for i, (a, b, c, bg, fg, ac, f) in enumerate(B):
    im = Image.new("RGBA", (320, 960), C(bg)); d = ImageDraw.Draw(im); k = i % 4
    if k == 0: d.ellipse((-60, 420, 380, 860), fill=C(ac))
    elif k == 1: d.polygon([(0, 560), (320, 380), (320, 760), (0, 880)], fill=C(ac))
    elif k == 2: [d.rectangle((0, y, 320, y + 22), fill=C(ac)) for y in range(400, 860, 64)]; d.rectangle((24, 470, 296, 800), fill=C(bg))
    else: [d.ellipse((x - r_, y - r_, x + r_, y + r_), fill=C(ac)) for x, y, r_ in ((70, 480, 90), (260, 600, 120), (90, 760, 110))]
    lum = lambda n: sum(PAL[n]); mid = fg if k == 2 or abs(lum(fg) - lum(ac)) > 180 else ("black" if lum(ac) > 380 else "white")
    text(d, (24, 50, 296, 350), a, f, C(fg)); text(d, (34, 490, 286, 790), b, ("gaegu", "jua", "do", "yeon")[k], C(mid)); d.rectangle((0, 880, 320, 960), fill=C(fg)); text(d, (16, 896, 304, 944), c, "do", C(bg)); add("ban%d" % i, im)
for i, (a, b, bg, fg, f) in enumerate((("오늘의\n점심", "라면 정식", "dwood", "cream", "gaegu"), ("영업 중", "아마도", "black", "yellow", "yeon"), ("주차\n금지", "여기 실내임", "yellow", "black", "black"))):
    im = Image.new("RGBA", (320, 480), C(bg)); d = ImageDraw.Draw(im); d.rectangle((10, 10, 309, 469), outline=C(fg), width=6); text(d, (34, 40, 286, 300), a, f, C(fg)); text(d, (40, 330, 280, 430), b, "jua", C(fg)); add("afr%d" % i, im)

# --- 상자 옆면과 윗면 ---
for i, (t, c) in enumerate((("취급 주의", (186, 142, 94)), ("파손 주의", (170, 126, 80)), ("국내산 감자", (196, 156, 108)), ("문구 도매", (178, 138, 96)), ("", (160, 118, 76)))):
    im = Image.new("RGBA", (320, 240), c + (255,)); d = ImageDraw.Draw(im); dk = tuple(int(v * .62) for v in c)
    for y in range(0, 240, 3): d.line((0, y, 320, y), fill=tuple(int(v * rb.uniform(.97, 1.02)) for v in c) + (255,))
    d.rectangle((0, 0, 319, 239), outline=tuple(int(v * .8) for v in c) + (255,), width=3); d.rectangle((136, 0, 184, 70), fill=(214, 190, 146, 255))
    if t: text(d, (24, 96, 200, 170), t, "do", dk + (255,)); d.rectangle((216, 130, 300, 206), fill=(236, 234, 226, 255)); [d.line((224 + j * 7, 140, 224 + j * 7, 176), fill=(40, 40, 40, 255), width=2 + j % 3) for j in range(10)]; [d.line((224, 184 + j * 8, 290, 184 + j * 8), fill=(120, 120, 120, 255), width=2) for j in range(2)]
    if i % 2 == 0: [d.polygon([(x, 224), (x + 14, 200), (x + 28, 224)], fill=dk + (255,)) for x in (24, 60)]
    add("box%d" % i, shade(im, cloud(320, 240, 60, 12, i)))
    im = Image.new("RGBA", (256, 256), c + (255,)); d = ImageDraw.Draw(im); d.line((0, 128, 256, 128), fill=dk + (255,), width=3); d.rectangle((0, 104, 256, 152), fill=(214, 190, 146, 255)); d.line((0, 128, 256, 128), fill=(180, 156, 116, 255), width=2); add("top%d" % i, shade(im, cloud(256, 256, 60, 10, 20 + i)))

# --- 가게 앞면 재질(가로세로로 이어 붙인다) ---
im = Image.new("RGBA", (256, 256), (150, 154, 156, 255)); d = ImageDraw.Draw(im)
for y in range(0, 256, 32): d.rectangle((0, y, 256, y + 3), fill=(92, 95, 98, 255)); d.rectangle((0, y + 4, 256, y + 9), fill=(188, 192, 194, 255)); d.rectangle((0, y + 24, 256, y + 31), fill=(124, 128, 130, 255))
add("shutter", im)
for k, base in (("plank", (150, 100, 62)), ("plankd", (92, 60, 40)), ("plankl", (206, 172, 124))):
    im = Image.new("RGBA", (256, 512), base + (255,)); d = ImageDraw.Draw(im)
    for i in range(4):
        c = tuple(int(v * rb.uniform(.86, 1.08)) for v in base); d.rectangle((i * 64, 0, i * 64 + 63, 512), fill=c + (255,))
        for _ in range(14): x = i * 64 + rb.randint(4, 60); y = rb.randint(0, 512); d.line((x, y, x + rb.randint(-3, 3), y + rb.randint(60, 260)), fill=tuple(int(v * rb.uniform(.82, .94)) for v in c) + (255,), width=rb.randint(1, 3))
        d.line((i * 64, 0, i * 64, 512), fill=tuple(int(v * .45) for v in base) + (255,), width=4)
    add(k, im)
for k, base, j in (("tilew", (236, 238, 236), (176, 180, 180)), ("tilem", (132, 190, 178), (226, 232, 228)), ("tilep", (232, 172, 186), (250, 240, 240))):
    im = Image.new("RGBA", (256, 256), j + (255,)); d = ImageDraw.Draw(im)
    for y in range(4):
        for x in range(4): d.rectangle((x * 64 + 2, y * 64 + 2, x * 64 + 61, y * 64 + 61), fill=tuple(min(255, int(v * rb.uniform(.94, 1.03))) for v in base) + (255,)); d.line((x * 64 + 8, y * 64 + 7, x * 64 + 40, y * 64 + 7), fill=(255, 255, 255, 255), width=2)
    add(k, im)
im = Image.new("RGBA", (256, 256), (186, 178, 168, 255)); d = ImageDraw.Draw(im)
for y in range(8):
    for x in range(-1, 3): x0 = x * 128 + (64 if y % 2 else 0); c = rb.uniform(.84, 1.08); d.rectangle((x0 + 3, y * 32 + 3, x0 + 125, y * 32 + 29), fill=(int(158 * c), int(84 * c), int(64 * c), 255))
add("brickw", im)
# 한지 바른 살문, 알루미늄 미닫이
im = Image.new("RGBA", (320, 768), (110, 72, 44, 255)); d = ImageDraw.Draw(im); d.rectangle((28, 28, 292, 560), fill=(240, 230, 206, 255)); d.rectangle((28, 590, 292, 740), fill=(136, 92, 58, 255))
for x in range(28, 293, 44): d.rectangle((x - 4, 28, x + 4, 560), fill=(110, 72, 44, 255))
for y in (28, 72, 116, 250, 294, 338, 472, 516, 560): d.rectangle((28, y - 4, 292, y + 4), fill=(110, 72, 44, 255))
add("lattice", im)
im = Image.new("RGBA", (320, 768), (196, 200, 202, 255)); d = ImageDraw.Draw(im); d.rectangle((26, 26, 294, 520), fill=(206, 224, 228, 255)); d.rectangle((26, 556, 294, 742), fill=(206, 224, 228, 255)); [d.line((26, 40 + y * 6, 294, 40 + y * 6), fill=(194, 214, 220, 255), width=2) for y in range(80)]; d.rectangle((26, 300, 294, 330), fill=(60, 120, 170, 255)); add("alu", im)
im = Image.new("RGBA", (256, 512), (244, 244, 242, 255)); d = ImageDraw.Draw(im)
# 이발관 등의 비스듬한 줄. 좌우와 위아래로 이어진다
for i in range(-3, 5):
    for j, c in ((0, (200, 40, 36)), (2, (36, 78, 170))): y = i * 256 + j * 64; d.polygon([(0, y), (256, y + 256), (256, y + 256 + 64), (0, y + 64)], fill=c + (255,))
add("barber", im)

# --- 소화기, 소화전, 자판기 ---
im = Image.new("RGBA", (256, 256), (240, 238, 230, 255)); d = ImageDraw.Draw(im); d.rectangle((0, 0, 256, 64), fill=(190, 30, 26, 255)); text(d, (16, 8, 240, 58), "분말 소화기", "do", W255); [d.rectangle((14, 80 + i * 56, 66, 124 + i * 56), fill=c + (255,)) for i, c in enumerate(((220, 170, 40), (60, 120, 180), (60, 140, 80)))]
for i, t in enumerate(("안전핀을 뽑는다", "노즐을 잡는다", "꽉 움켜쥔다")): text(d, (78, 84 + i * 56, 246, 120 + i * 56), t, "do", (40, 40, 40, 255))
add("extlabel", im)
im = Image.new("RGBA", (384, 128), C("red")); text(ImageDraw.Draw(im), (30, 14, 354, 114), "소화기", "black", W255); add("extsign", im)
im = Image.new("RGBA", (448, 640), (198, 40, 34, 255)); d = ImageDraw.Draw(im); d.rectangle((14, 14, 433, 625), outline=(150, 26, 22, 255), width=6); text(d, (110, 150, 338, 260), "소화전", "do", W255); d.ellipse((190, 50, 258, 118), fill=(230, 60, 50, 255), outline=(250, 220, 210, 255), width=6); d.rectangle((360, 300, 396, 360), fill=(210, 210, 206, 255)); add("hydrant", im)
im = Image.new("RGBA", (512, 960), (36, 84, 150, 255)); d = ImageDraw.Draw(im); d.rectangle((26, 90, 486, 600), fill=(226, 238, 244, 255)); text(d, (60, 14, 452, 80), "시원한 음료", "yeon", W255)
for r_ in range(3):
    for c in range(6): x, y = 46 + c * 73, 112 + r_ * 160; col = rb.choice(((210, 50, 44), (240, 180, 40), (60, 150, 90), (50, 100, 190), (236, 130, 50), (240, 240, 240), (130, 80, 160))); d.rounded_rectangle((x, y, x + 50, y + 104), 10, fill=col + (255,)); d.rectangle((x, y + 34, x + 50, y + 66), fill=tuple(min(255, v + 60) for v in col) + (255,)); d.rectangle((x + 6, y + 116, x + 44, y + 130), fill=(40, 40, 40, 255))
d.rectangle((60, 760, 330, 900), fill=(24, 28, 36, 255)); d.rectangle((370, 640, 480, 760), fill=(200, 204, 206, 255)); text(d, (60, 640, 340, 730), "잔돈 없음", "dokdo", W255); add("vend", im)

# 사진관 사진과 미술 학원 그림은 모델을 찍어 만든 그림(ArtSource/Textures/Arcade)을 쓴다. 없으면 여기서 그린 것을 쓴다
def made(name, im):
    p = ROOT + "/ArtSource/Textures/Arcade/" + name + ".png"
    return Image.open(p).convert("RGBA").resize(im.size, Image.LANCZOS) if os.path.exists(p) else im


# --- 진열품 ---
for k, n in (("books0", 1), ("books1", 2)):
    im = Image.new("RGBA", (512, 144), (60, 48, 40, 255)); d = ImageDraw.Draw(im); x = 2
    while x < 500: w = rb.randint(12, 30); h = rb.randint(96, 138); c = tuple(rb.randint(60, 225) for _ in range(3)); d.rectangle((x, 144 - h, x + w, 144), fill=c + (255,)); d.rectangle((x + 3, 144 - h + 16, x + w - 3, 144 - h + 24), fill=(240, 236, 220, 255)); x += w + 1
    add(k, im)
im = Image.new("RGBA", (384, 384), (226, 206, 160, 255)); d = ImageDraw.Draw(im)
for y in range(6):
    for x in range(8): cx, cy = 28 + x * 47, 24 + y * 62; c = rb.choice(((206, 170, 70), (176, 180, 184), (150, 120, 70))); d.ellipse((cx - 11, cy - 11, cx + 11, cy + 11), outline=c + (255,), width=6); d.rectangle((cx - 3, cy + 10, cx + 3, cy + 38), fill=c + (255,)); d.rectangle((cx, cy + 26, cx + 9, cy + 30), fill=c + (255,)); d.rectangle((cx, cy + 34, cx + 7, cy + 38), fill=c + (255,))
add("keys", im)
for i in range(6):
    im = Image.new("RGBA", (256, 200), (250, 248, 240, 255)); d = ImageDraw.Draw(im); sky_, gr = rb.choice(((150, 206, 240), (250, 200, 150), (190, 170, 230))), rb.choice(((110, 180, 90), (220, 190, 90), (90, 150, 190)))
    d.rectangle((8, 8, 247, 120), fill=sky_ + (255,)); d.rectangle((8, 120, 247, 191), fill=gr + (255,)); d.ellipse((180, 20, 224, 64), fill=(250, 210, 60, 255))
    if i % 3 == 0: d.rectangle((50, 80, 120, 140), fill=(230, 130, 90, 255)); d.polygon([(40, 80), (85, 44), (130, 80)], fill=(180, 60, 50, 255))
    elif i % 3 == 1: d.ellipse((60, 60, 120, 120), fill=(250, 220, 190, 255)); d.rectangle((84, 120, 96, 170), fill=(60, 60, 160, 255)); d.arc((76, 80, 104, 106), 20, 160, fill=(120, 40, 40, 255), width=4)
    else: [d.polygon([(x, 150), (x + 30, 70 + x % 40), (x + 60, 150)], fill=(50, 120, 80, 255)) for x in (24, 74, 120)]
    im = made("paint%d" % i, im); add("paint%d" % i, im)
for i, (bg, fc) in enumerate((((120, 150, 180), (246, 214, 184)), ((190, 160, 140), (238, 200, 168)), ((150, 170, 150), (248, 220, 194)))):
    im = Image.new("RGBA", (192, 256), bg + (255,)); d = ImageDraw.Draw(im); d.ellipse((24, 176, 168, 340), fill=(40 + i * 40, 50, 80, 255)); d.ellipse((56, 60, 136, 168), fill=fc + (255,)); d.pieslice((50, 44, 142, 140), 180, 360, fill=(40, 32, 30, 255)); d.arc((78, 118, 114, 146), 20, 160, fill=(150, 60, 60, 255), width=4); [d.ellipse((x, 104, x + 8, 112), fill=(30, 30, 30, 255)) for x in (78, 106)]; im = made("face%d" % i, im); add("face%d" % i, im)
im = Image.new("RGBA", (576, 400), (176, 130, 84, 255)); d = ImageDraw.Draw(im); d.rectangle((0, 0, 575, 399), outline=(120, 84, 54, 255), width=14)
for i, t in enumerate(("분실물\n리코더", "월세\n밀리지 마", "회식\n취소", "물 끊김\n15일", "관리비", "강아지\n분양", "과외", "청소 당번\n205호")): x, y = 36 + i % 4 * 134, 36 + i // 4 * 172; im2 = Image.new("RGBA", (112, 146), rb.choice(((250, 248, 236), (255, 240, 160), (200, 230, 250), (250, 210, 214))) + (255,)); text(ImageDraw.Draw(im2), (10, 20, 102, 120), t, rb.choice(("gaegu", "do", "brush", "dokdo")), (40, 40, 50, 255)); im2 = im2.rotate(rb.uniform(-6, 6), expand=True); im.paste(im2, (x, y), im2); d.ellipse((x + 52, y + 4, x + 64, y + 16), fill=(210, 50, 44, 255))
add("bulletin", im)
im = Image.new("RGBA", (256, 192), (30, 60, 120, 255)); d = ImageDraw.Draw(im); text(d, (20, 30, 236, 160), "입력 신호\n없음", "do", (200, 220, 255, 255)); add("screen", im)
im = Image.new("RGBA", (256, 192), (20, 22, 28, 255)); d = ImageDraw.Draw(im); [d.line((16 + (y % 3) * 14, 20 + y * 16, 60 + rb.randint(20, 160), 20 + y * 16), fill=rb.choice(((120, 220, 150), (240, 180, 90), (130, 180, 250))) + (255,), width=6) for y in range(10)]; add("code", im)
im = Image.new("RGBA", (128, 64), W255); d = ImageDraw.Draw(im); [d.rectangle((x * 32, 0, x * 32 + 15, 64), fill=(200, 48, 42, 255)) for x in range(4)]; add("stripeR", im)
im = Image.new("RGBA", (128, 64), W255); d = ImageDraw.Draw(im); [d.rectangle((x * 32, 0, x * 32 + 15, 64), fill=(52, 128, 84, 255)) for x in range(4)]; add("stripeG", im)
im = Image.new("RGBA", (128, 64), W255); d = ImageDraw.Draw(im); [d.rectangle((x * 32, 0, x * 32 + 15, 64), fill=(236, 140, 40, 255)) for x in range(4)]; add("stripeO", im)


# --- 돌판 벽: 가로 3.6m, 세로 2.7m가 한 장이다. 판 1.2 x 0.675m를 줄마다 반 칸씩 엇갈려 붙인다 ---
def stone():
    from PIL import ImageChops
    N = 2048; im = Image.new("RGB", (N, N)); h = Image.new("L", (N, N), 200); d, dh = ImageDraw.Draw(im), ImageDraw.Draw(h); pw, ph = N / 3, N / 4
    big = [Image.merge("RGB", [ImageChops.add(ImageChops.add(cloud(1024, 768, 210, 15, 40 + k, 4), cloud(1024, 768, 64, 12, 50 + k, 2), 1, -128), cloud(1024, 768, 9, 5, 60 + k, .6), 1, -128)] * 3) for k in range(4)]
    for r_ in range(4):
        for c in range(-1, 3):
            x, y = int(c * pw + (pw / 2 if r_ % 2 else 0)), int(r_ * ph); w, hh = int(pw) + 1, int(ph) + 1; rs = random.Random(r_ * 7 + (c % 3 if r_ % 2 == 0 else (c + 3) % 3))
            t = rs.choice(big); ox, oy = rs.randint(0, 1024 - w), rs.randint(0, 768 - hh); t = t.crop((ox, oy, ox + w, oy + hh)); base = rs.choice(((196, 188, 176), (186, 180, 170), (206, 197, 184), (180, 177, 171), (201, 189, 172)))
            slab = ImageChops.add(Image.new("RGB", (w, hh), base), t, 1, -128); sd = ImageDraw.Draw(slab)
            for _ in range(3):
                px, py = rs.randint(0, w), rs.randint(0, hh); pts = [(px, py)]
                for _ in range(9): px += rs.randint(20, 70); py += rs.randint(-26, 30); pts.append((px, py))
                sd.line(pts, fill=tuple(v - 16 for v in base), width=2)
            im.paste(slab.filter(ImageFilter.GaussianBlur(.7)), (x, y))
            if x + w > N: im.paste(slab.filter(ImageFilter.GaussianBlur(.7)), (x - N, y))
            for ox in (0, -N, N): d.rectangle((x + ox, y, x + ox + w - 1, y + hh - 1), outline=(112, 106, 98), width=3); d.line((x + ox + 4, y + 4, x + ox + w - 5, y + 4), fill=(222, 216, 206), width=2); dh.rectangle((x + ox, y, x + ox + w - 1, y + hh - 1), outline=40, width=4)
    im.save(OUT + "T_Env_StoneWall_BC.png")
    h = h.filter(ImageFilter.GaussianBlur(1.6)); g = lambda dx, dy: ImageChops.subtract(ImageChops.offset(h, dx, dy), ImageChops.offset(h, -dx, -dy), 2.2, 128)
    Image.merge("RGB", (g(1, 0), g(0, -1), Image.new("L", (N, N), 246))).save(OUT + "T_Env_StoneWall_N.png")


stone()
