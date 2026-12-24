# 학원 상가 건물의 간판, 창문 글자, 포스터, 층별 안내판을 한 장에 그리고 자리(UV)를 json으로 남긴다. 인조 대리석 바닥 두 장도 그린다
import json, math, os, random
from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../.."))
OUT = ROOT + "/Assets/05. Art/Models/Environment/"
FD = ROOT + "/ArtSource/Fonts/"
FONTS = {"jua": ROOT + "/Assets/08. Fonts/BMJUA_ttf.ttf", "black": FD + "BlackHanSans-Regular.ttf", "do": FD + "DoHyeon-Regular.ttf",
         "brush": FD + "NanumBrushScript-Regular.ttf", "myeong": FD + "NanumMyeongjo-ExtraBold.ttf",
         "gugi": FD + "Gugi-Regular.ttf", "yeon": FD + "YeonSung-Regular.ttf", "dokdo": FD + "Dokdo-Regular.ttf", "song": FD + "SongMyung-Regular.ttf",
         "cute": FD + "CuteFont-Regular.ttf", "gaegu": FD + "Gaegu-Bold.ttf"}
S = 4096
atlas = Image.new("RGBA", (S, S), (255, 255, 255, 255))
rects = {}
cur = [8, 72, 0]
PAL = dict(white=(236, 235, 230), ceil=(244, 244, 240), base=(30, 30, 32), door=(176, 181, 182), frame=(96, 100, 104), dark=(52, 54, 58), wood=(196, 156, 106),
           dwood=(118, 80, 50), red=(200, 44, 38), blue=(44, 92, 176), green=(52, 138, 82), yellow=(244, 196, 54), pink=(238, 158, 176), mint=(150, 212, 194),
           navy=(28, 40, 78), cream=(240, 226, 196), kraft=(190, 146, 96), chrome=(198, 202, 206), black=(20, 20, 22), matred=(196, 52, 46), matblue=(38, 84, 164),
           leaf=(74, 130, 62), pot=(170, 96, 64), orange=(236, 128, 44), sky=(190, 220, 238), grey=(140, 142, 144), concrete=(168, 166, 160), purple=(122, 84, 160),
           roomwall=(238, 232, 218), roomblue=(208, 224, 236), roompink=(246, 224, 226), rail=(150, 154, 158), exterior=(226, 238, 246), gold=(206, 160, 62))


def font(n, s): return ImageFont.truetype(FONTS[n], s)


queue = []


def add(name, im): queue.append((name, im))


# 높이가 큰 것부터 줄을 채워 빈틈을 줄인다
def pack():
    for name, im in sorted(queue, key=lambda q: (-q[1].size[1], -q[1].size[0])):
        w, h = im.size
        if cur[0] + w + 8 > S: cur[0] = 8; cur[1] += cur[2] + 8; cur[2] = 0
        assert cur[1] + h <= S, "가득 참 " + name
        atlas.paste(im, (cur[0], cur[1]))
        rects[name] = [(cur[0] + .5) / S, 1 - (cur[1] + h - .5) / S, (cur[0] + w - .5) / S, 1 - (cur[1] + .5) / S]
        cur[0] += w + 8; cur[2] = max(cur[2], h)


def text(d, box, t, f, fill, stroke=None, sw=0, align="center"):
    # box 안에 꼭 맞는 가장 큰 크기로 가운데에 쓴다
    x0, y0, x1, y1 = box
    lo, hi = 8, 600
    while lo < hi:
        m = (lo + hi + 1) // 2
        b = d.multiline_textbbox((0, 0), t, font=font(f, m), stroke_width=sw, spacing=m // 5, align=align)
        if b[2] - b[0] <= x1 - x0 and b[3] - b[1] <= y1 - y0: lo = m
        else: hi = m - 1
    b = d.multiline_textbbox((0, 0), t, font=font(f, lo), stroke_width=sw, spacing=lo // 5, align=align)
    x = (x0 + x1 - b[2] + b[0]) / 2 - b[0] if align == "center" else x0 - b[0]
    d.multiline_text((x, (y0 + y1 - b[3] + b[1]) / 2 - b[1]), t, font=font(f, lo), fill=fill, stroke_width=sw, stroke_fill=stroke, spacing=lo // 5, align=align)


for i, (k, c) in enumerate(PAL.items()):
    ImageDraw.Draw(atlas).rectangle((i * 64, 0, i * 64 + 63, 63), fill=c + (255,))
    rects[k] = [(i * 64 + 32) / S, 1 - 32 / S] * 2

# 천장에 매달린 간판: 이름, 큰 글자, 작은 글자, 바탕, 글자색, 글꼴
SIGNS = [
    ("101", "또박또박 문구", "문구 완구 실내화", "yellow", "navy", "jua"), ("102", "엄마손 분식", "떡볶이 김밥 라면", "red", "white", "yeon"),
    ("103", "번개 열쇠 도장", "3분 완성", "white", "blue", "gugi"), ("104", "꼬마 사진관", "증명사진 가족사진", "navy", "white", "song"),
    ("105", "우리동네 이발관", "커트 염색 면도", "white", "red", "black"), ("106", "달님 네일", "손톱이 반달이 된다", "pink", "purple", "cute"),
    ("107", "뽀송 세탁소", "수선 드라이", "blue", "white", "do"), ("108", "두부 컴퓨터수리", "모니터 안 켜짐 전문", "green", "white", "gugi"),
    ("109", "직업소개소", "사람 구함 사람 있음", "red", "yellow", "black"), ("110", "왕발 구두수선", "굽 밑창 지퍼", "dwood", "cream", "dokdo"),
    ("111", "용한 철학관", "사주 궁합 작명", "purple", "yellow", "brush"), ("201", "왓츠업 영어학원", "하와유 파인땡큐", "blue", "yellow", "gugi"),
    ("202", "반짝 발레", "유아 초등 성인", "pink", "white", "cute"), ("203", "코딩꾸러기", "초등 코딩 교실", "navy", "mint", "do"),
    ("204", "구구단 수학", "몰라도 외우면 된다", "white", "green", "black"), ("205", "바둑이 바둑교실", "장기는 안 가르침", "cream", "black", "myeong"),
    ("206", "불호랑이 태권도", "예의 인내 격파", "red", "white", "black"), ("207", "도레미 피아노", "체르니까지 책임", "white", "purple", "yeon"),
    ("208", "몽당연필 미술", "그리기 만들기", "mint", "dwood", "gaegu"), ("209", "하늘천 한자서당", "급수 시험 대비", "dwood", "yellow", "song"),
    ("210", "주판알 주산암산", "계산기보다 빠르게", "orange", "white", "jua"), ("211", "술술 논술", "말도 술술 글도 술술", "green", "yellow", "dokdo")]
for no, big, sub, bg, fg, f in SIGNS:
    im = Image.new("RGBA", (640, 176), PAL[bg] + (255,)); d = ImageDraw.Draw(im)
    d.rectangle((5, 5, 634, 170), outline=PAL[fg] + (255,), width=4)
    text(d, (24, 16, 616, 118), big, f, PAL[fg] + (255,)); text(d, (60, 126, 580, 162), sub, "do", PAL[fg] + (255,))
    add("sign" + no, im)
    # 문 옆 호수판
    im = Image.new("RGBA", (160, 72), PAL["white"] + (255,)); d = ImageDraw.Draw(im)
    d.rectangle((2, 2, 157, 69), outline=PAL["frame"] + (255,), width=3); text(d, (14, 10, 146, 62), no + "호", "do", PAL["dark"] + (255,)); add("no" + no, im)

# 불투명 시트지를 붙인 창문
WIN = {"101": ("실내화 있음\n리코더 있음", "준비물 없으면 여기"), "103": ("열쇠 복사\n도장 파드림", "비밀번호는 못 찾음"), "104": ("증명사진\n10분 완성", "보정은 양심껏"),
       "105": ("커트", "짧게 아니면 더 짧게"), "106": ("네일 패디", "예약 없이 와도 됨"), "107": ("세탁\n수선", "찾아가세요 제발"),
       "108": ("컴퓨터 수리", "일단 껐다 켜 보세요"), "109": ("구인\n구직", "면접 보러 온 척 금지"), "110": ("구두 수선\n굽 갈이", "30분이면 됩니다"),
       "111": ("사주\n궁합", "안 맞으면 내일 다시"), "202": ("발레", "하나 둘 셋 찢기"), "203": ("코딩", "오류도 실력이다"), "204": ("수학", "100점 보장\n(안 되면 99점)"),
       "205": ("바둑", "떠들면 불계패"), "208": ("미술", "벽에 그리지 마세요"), "209": ("하늘 천\n땅 지", "검을 현 누를 황"), "210": ("주산\n암산", "손가락 사용 가능"), "211": ("논술", "왜냐하면 때문이다")}
sg = {s[0]: s for s in SIGNS}
for no, (a, b) in WIN.items():
    c = PAL[sg[no][3]]; c = PAL[sg[no][4]] if sum(c) > 660 else c
    # 유리 너머로 흐릿하게 비치는 가게 안: 형광등, 선반, 물건. 그 위에 비스듬한 반사를 얹는다
    im = Image.new("RGBA", (576, 384), (150, 156, 150, 255)); d = ImageDraw.Draw(im); q = random.Random(int(no)); d.rectangle((0, 250, 576, 384), fill=(120, 108, 92, 255)); [d.rectangle((x, 18, x + 130, 34), fill=(255, 252, 236, 255)) for x in (60, 360)]
    for y in (110, 180, 250):
        d.rectangle((20, y, 556, y + 8), fill=(110, 90, 70, 255)); x = 26
        while x < 520: w = q.randint(16, 46); h = q.randint(20, 54); d.rectangle((x, y - h, x + w, y), fill=tuple(int(v * .5 + 70) for v in q.choice(list(PAL.values()))) + (255,)); x += w + q.randint(2, 18)
    im = im.filter(ImageFilter.GaussianBlur(9)); gl = Image.new("RGBA", im.size, (232, 240, 242, 0)); g = ImageDraw.Draw(gl); g.rectangle((0, 0, 576, 384), fill=(232, 240, 242, 96)); [g.polygon([(x, 0), (x + w, 0), (x + w - 190, 384), (x - 190, 384)], fill=(244, 250, 252, 168)) for x, w in ((250, 90), (380, 26), (640, 70))]
    im = Image.alpha_composite(im, gl.filter(ImageFilter.GaussianBlur(2))); d = ImageDraw.Draw(im)
    d.rectangle((0, 296, 576, 384), fill=c + (255,)); text(d, (40, 24, 536, 276), a, sg[no][5], c + (255,), (248, 247, 240, 255), 7); text(d, (30, 306, 546, 374), b, "do", (255, 255, 255, 255) if sum(c) < 560 else (30, 30, 40, 255))
    add("win" + no, im)

POST = [("태권도 아닙니다", "자꾸 들어오지 마세요\n피아노 학원 원장", "white", "red"), ("복도에서\n뛰지 마시오", "관리사무소", "yellow", "black"), ("관원 모집", "흰 띠 무료\n불호랑이 태권도 206호", "red", "white"),
        ("우산\n찾아가세요", "3년째 보관 중", "sky", "navy"), ("피아노 연주회", "젓가락 행진곡 40명", "pink", "purple"), ("수학 특강", "분수를 알자", "mint", "navy"),
        ("고양이 찾음", "이름 부장님\n사례함 (츄르)", "cream", "black"), ("화장실 휴지\n가져가지 마세요", "다 보고 있음", "white", "blue"), ("영어 캠프", "파인 땡큐 앤 유?", "blue", "yellow"),
        ("금연 건물", "진짜로", "white", "red"), ("이번 달 급수왕", "바둑이 바둑교실", "wood", "black"), ("미술 대회", "참가하면 다 상 줌", "orange", "white")]
for i, (a, b, bg, fg) in enumerate(POST):
    im = Image.new("RGBA", (240, 336), PAL[bg] + (255,)); d = ImageDraw.Draw(im); d.rectangle((8, 8, 231, 327), outline=PAL[fg] + (255,), width=4)
    text(d, (24, 40, 216, 190), a, "black", PAL[fg] + (255,)); text(d, (24, 220, 216, 304), b, "jua", PAL[fg] + (255,)); add("post%d" % i, im)

# 층별 안내판
im = Image.new("RGBA", (1000, 1000), PAL["navy"] + (255,)); d = ImageDraw.Draw(im)
text(d, (60, 24, 940, 120), "꿈나무 상가 층별 안내", "do", (255, 255, 255, 255))
for col, fl in enumerate(("1", "2")):
    x = 30 + col * 480; d.rectangle((x, 140, x + 460, 970), fill=(246, 246, 240, 255)); d.rectangle((x, 140, x + 460, 218), fill=PAL["yellow"] + (255,)); text(d, (x + 20, 148, x + 440, 210), fl + "층", "black", PAL["navy"] + (255,))
    for i, s in enumerate(t for t in SIGNS if t[0][0] == fl):
        y = 232 + i * 66; f = font("do", 44); d.text((x + 22, y), s[0], font=f, fill=PAL["red"] + (255,)); d.text((x + 122, y), s[1], font=f, fill=PAL["dark"] + (255,))
add("board", im)
for k, t in (("f1", "1층"), ("f2", "2층")):
    im = Image.new("RGBA", (256, 256), PAL["yellow"] + (255,)); d = ImageDraw.Draw(im); text(d, (30, 40, 226, 216), t, "black", PAL["navy"] + (255,)); add(k, im)
for k, t, c in (("wc", "화장실", "blue"), ("office", "관리사무소", "grey"), ("exit", "비상구", "green")):
    im = Image.new("RGBA", (320, 112), PAL[c] + (255,)); d = ImageDraw.Draw(im); text(d, (24, 16, 296, 96), t, "do", (255, 255, 255, 255)); add(k, im)
# 1.5층 층계참의 층 안내: 왼쪽 계단은 1층으로 내려가고 오른쪽 계단은 2층으로 올라간다
im = Image.new("RGBA", (640, 256), PAL["navy"] + (255,)); d = ImageDraw.Draw(im); d.rectangle((320, 0, 640, 256), fill=PAL["yellow"] + (255,))
for x, t, c, up in ((0, "1F", (255, 255, 255, 255), 0), (320, "2F", PAL["navy"] + (255,), 1)):
    text(d, (x + 24, 40, x + 200, 216), t, "black", c); a, b = (176, 80) if up else (80, 176); d.polygon([(x + 218, a), (x + 298, a), (x + 258, b)], fill=c)
add("floors", im)

# 도장 안
def flag(w):
    h = w * 2 // 3; q = 4; W, H = w * q, h * q; im = Image.new("RGBA", (W, H), (252, 252, 250, 255)); d = ImageDraw.Draw(im)
    # 규격대로 세로를 2로 두면 태극 지름은 1, 괘는 가운데에서 대각선으로 놓인다
    R = H / 4; cx, cy = W / 2, H / 2; a = math.atan2(2, 3); red, blue = (205, 46, 58, 255), (0, 71, 160, 255)
    layer = Image.new("RGBA", (int(R * 2) + 2,) * 2); e = ImageDraw.Draw(layer); D = R * 2
    e.pieslice((0, 0, D, D), 180, 360, fill=red); e.pieslice((0, 0, D, D), 0, 180, fill=blue); e.ellipse((0, R / 2, R, R * 1.5), fill=red); e.ellipse((R, R / 2, D, R * 1.5), fill=blue)
    layer = layer.rotate(-math.degrees(a), resample=Image.BICUBIC); im.paste(layer, (int(cx - R), int(cy - R)), layer)
    u = H / 2 / 12 / 2 * 1.0; u = R * 2 / 24  # 괘 막대 굵기는 지름의 1/12
    tri = {(-1, -1): (1, 1, 1), (1, -1): (0, 1, 0), (-1, 1): (1, 0, 1), (1, 1): (0, 0, 0)}  # 건 감 이 곤, 안쪽부터
    for (sx, sy), bars in tri.items():
        dx, dy = sx * math.cos(a), sy * math.sin(a); nx, ny = -dy, dx
        for i, full in enumerate(bars):
            r = R * 2 * (0.5 + .25) + (i * 3 + 1) * u
            px, py = cx + dx * r, cy + dy * r; L = R / 2
            for s0, s1 in (((-L, L),) if full else ((-L, -u / 2), (u / 2, L))):
                d.polygon([(px + nx * s + dx * t, py + ny * s + dy * t) for s, t in ((s0, -u), (s1, -u), (s1, u), (s0, u))], fill=(0, 0, 0, 255))
    return im.resize((w, h), Image.LANCZOS)


add("flag", flag(576))
def banner(name, w, h, t, f, bg, fg, border=True):
    im = Image.new("RGBA", (w, h), PAL[bg] + (255,)); d = ImageDraw.Draw(im)
    if border: d.rectangle((8, 8, w - 9, h - 9), outline=PAL[fg] + (255,), width=5)
    text(d, (30, 26, w - 30, h - 26), t, f, PAL[fg] + (255,)); add(name, im)


banner("motto", 1200, 200, "예의  인내  격파  서비스", "myeong", "white", "black")
banner("rule", 480, 640, "관훈\n\n하나, 인사는 크게\n둘, 도복은 매일\n셋, 밥은 두 그릇\n넷, 계란은 필수", "do", "cream", "dwood")
banner("serv", 640, 200, "서비스는\n사랑입니다", "brush", "white", "red")
banner("grade", 480, 320, "승급 심사\n이번 주 금요일\n기합 작으면 탈락", "do", "yellow", "red")
banner("menu", 640, 320, "떡볶이 3,500\n김밥 3,000\n라면 4,000", "jua", "cream", "red")
banner("abc", 640, 320, "How are you?\nI am hungry.", "do", "green", "white")
banner("note", 640, 320, "도 레 미 파\n솔 라 시 도", "jua", "white", "purple")
banner("wet", 192, 256, "미끄럼\n주의", "black", "yellow", "black")


# 유리에 붙이는 글자(바탕이 투명하다)
def sticker(name, w, h, t, f, fg, sw=0):
    im = Image.new("RGBA", (w, h), fg + (0,)); d = ImageDraw.Draw(im); text(d, (10, 6, w - 10, h - 6), t, f, fg + (255,), stroke=(255, 255, 255, 255), sw=sw); add(name, im)


sticker("glassDojo", 900, 200, "불호랑이 태권도", "black", (205, 40, 34), 7)
sticker("glassPull", 200, 80, "미세요", "do", (30, 60, 140), 3)
sticker("glassFood", 700, 160, "엄마손 분식", "black", (210, 60, 30), 6)
sticker("glassEng", 700, 160, "왓츠업 영어", "black", (36, 80, 176), 6)
sticker("glassPiano", 700, 160, "도레미 피아노", "jua", (120, 70, 160), 6)
if __name__ == "__main__": exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "_arcade_textures_b.py"), encoding="utf-8").read())
os.makedirs(OUT, exist_ok=True); HERE_ = os.path.dirname(os.path.abspath(__file__))


# 간판과 그림 전체에 옅은 손때, 빗물 자국, 가장자리 때를 입혀 단색으로 보이지 않게 한다
def aged(im, seed):
    from PIL import ImageChops
    w, h = im.size; g = Image.new("L", (w, h), 0); d = ImageDraw.Draw(g); q = random.Random(seed); d.rectangle((0, 0, w - 1, h - 1), outline=150, width=max(3, min(w, h) // 26)); [d.line((x, 0, x + q.randint(-2, 2), q.randint(h // 5, h)), fill=q.randint(30, 80), width=q.randint(1, 4)) for x in (q.randint(0, w) for _ in range(max(3, w // 60)))]; g = g.filter(ImageFilter.GaussianBlur(max(2, min(w, h) / 50))).point(lambda v: 128 - v // 4)
    n = Image.effect_noise((w, h), 18); a = im.getchannel("A"); o = im.convert("RGB")
    for m in (g, cloud(w, h, 70, 13, seed, 2), n.point(lambda v: 128 + (v - 128) // 3)): o = ImageChops.add(o, Image.merge("RGB", (m,) * 3), 1, -128)
    o = o.convert("RGBA"); o.putalpha(a); return o


queue[:] = [(n, aged(im, i) if not n.startswith("glass") else im) for i, (n, im) in enumerate(queue)]
# 두 장에 나눠 담는다. 자리 끝의 숫자가 몇 번째 장인지다
result = {}
for page, items in enumerate((queue[:first], queue[first:])):
    k = 1.0; blank = atlas
    while True:  # 다 안 들어가면 그림을 조금씩 줄인다
        queue, cur[:] = [(n, im if k == 1 else im.resize((round(im.width * k), round(im.height * k)), Image.LANCZOS)) for n, im in items], [8, 72, 0]
        atlas = blank.copy()
        try: pack(); break
        except AssertionError: k -= .04
    print("크기", round(k, 2))
    atlas.save(OUT + ("T_Env_Arcade_BC.png", "T_Env_ArcadeB_BC.png")[page]); print(page, "쓴 높이", cur[1] + cur[2])
    for name, uv in rects.items(): result.setdefault(name, uv + [page])
    atlas = Image.new("RGBA", (S, S), (255, 255, 255, 255))
json.dump(result, open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "_arcade_atlas.json"), "w"))


# 돌 알갱이가 박힌 인조 대리석. 이어 붙여도 이음매가 없다
def terrazzo(name, base, chips, n, seed):
    rnd = random.Random(seed); N = 1024; im = Image.new("RGB", (N, N), base); d = ImageDraw.Draw(im)
    for _ in range(n):
        x, y, r = rnd.random() * N, rnd.random() * N, rnd.choice((2, 3, 3, 4, 5, 7, 9)); c = rnd.choice(chips); k = rnd.randint(4, 6); a0 = rnd.random() * 6.28
        pts = [(math.cos(a0 + i * 6.283 / k) * r * rnd.uniform(.6, 1.2), math.sin(a0 + i * 6.283 / k) * r * rnd.uniform(.6, 1.2)) for i in range(k)]
        for ox in (-N, 0, N):
            for oy in (-N, 0, N):
                if -20 < x + ox < N + 20 and -20 < y + oy < N + 20: d.polygon([(x + ox + p, y + oy + q) for p, q in pts], fill=c)
    im.save(OUT + name)


terrazzo("T_Env_Terrazzo_BC.png", (206, 200, 188), [(168, 160, 148), (232, 228, 220), (140, 130, 120), (190, 172, 150), (222, 214, 200), (120, 116, 112)], 9000, 1)
terrazzo("T_Env_TerrazzoDark_BC.png", (84, 84, 86), [(150, 148, 144), (54, 54, 58), (200, 196, 190), (110, 104, 100), (36, 36, 40)], 9000, 2)
exec(open(HERE_ + "/_arcade_textures_c.py", encoding="utf-8").read())
