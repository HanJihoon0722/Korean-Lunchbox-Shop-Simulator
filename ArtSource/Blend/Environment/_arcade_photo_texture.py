# 학원 상가에 걸 사진 시트지, 포스터, 차림표, 미끄럼 주의와 화장실 안내판을 한 장(T_Env_ArcadePhoto_BC)에 담고 자리를 json으로 남긴다
import json, os, random
from PIL import Image, ImageChops, ImageDraw, ImageEnhance, ImageFilter, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(HERE + "/../../.."); SRC = ROOT + "/ArtSource/Textures/Arcade/Photos/"; FD = ROOT + "/ArtSource/Fonts/"
OUT = ROOT + "/Assets/05. Art/Models/Environment/T_Env_ArcadePhoto_BC.png"
FONTS = dict(jua=ROOT + "/Assets/08. Fonts/BMJUA_ttf.ttf", black=FD + "BlackHanSans-Regular.ttf", do=FD + "DoHyeon-Regular.ttf", brush=FD + "NanumBrushScript-Regular.ttf", myeong=FD + "NanumMyeongjo-ExtraBold.ttf", song=FD + "SongMyung-Regular.ttf", gaegu=FD + "Gaegu-Bold.ttf", yeon=FD + "YeonSung-Regular.ttf")
W, H = 4096, 2048
LOGO = {"camera": [(288, 100, 436, 150), (124, 160, 226, 204), (326, 186, 400, 366), (390, 330, 492, 404)], "pen": [(340, 100, 480, 250)], "bus": [(236, 1015, 336, 1125)]}  # 상표가 있는 곳
CREAM, INK = (250, 246, 236), (38, 34, 34)
queue = []


def photo(n, w, h, at=(.5, .5), zoom=1.0, box=None):
    # 상표를 지우고 w x h에 꽉 차게 자른다
    im = Image.open(SRC + n + ".jpg").convert("RGB")
    for b in LOGO.get(n, ()):
        soft = im.filter(ImageFilter.GaussianBlur(14)); m = Image.new("L", im.size, 0); ImageDraw.Draw(m).ellipse(b, fill=255); im = Image.composite(soft, im, m.filter(ImageFilter.GaussianBlur(5)))
    if box: im = im.crop(box)
    k = max(w / im.width, h / im.height) * zoom; im = im.resize((round(im.width * k), round(im.height * k)), Image.LANCZOS); x, y = round((im.width - w) * at[0]), round((im.height - h) * at[1]); return im.crop((x, y, x + w, y + h))


def text(d, box, t, f, fill, stroke=None, sw=0, align="center"):
    x0, y0, x1, y1 = box; lo, hi = 8, 600; bb = lambda m: d.multiline_textbbox((0, 0), t, font=ImageFont.truetype(FONTS[f], m), stroke_width=sw, spacing=m // 5, align=align)
    while lo < hi:
        m = (lo + hi + 1) // 2; b = bb(m)
        if b[2] - b[0] <= x1 - x0 and b[3] - b[1] <= y1 - y0: lo = m
        else: hi = m - 1
    b = bb(lo); x = (x0 + x1 - b[2] + b[0]) / 2 - b[0] if align == "center" else x0 - b[0]
    d.multiline_text((x, (y0 + y1 - b[3] + b[1]) / 2 - b[1]), t, font=ImageFont.truetype(FONTS[f], lo), fill=fill, stroke_width=sw, stroke_fill=stroke, spacing=lo // 5, align=align)


def add(name, im, print_=True):
    # 복도에 오래 걸려 볕에 바랜 인쇄물처럼 색을 조금 죽인다
    if print_:
        im = ImageEnhance.Color(im).enhance(.88); im = Image.blend(im, Image.new("RGB", im.size, (214, 206, 190)), .07); r = random.Random(name); n = Image.new("L", (im.width // 60 + 2, im.height // 60 + 2)); n.putdata([r.randint(118, 134) for _ in range(n.width * n.height)])
        im = ImageChops.add(im, Image.merge("RGB", (n.resize(im.size, Image.BICUBIC),) * 3), 1, -127)
    if name.startswith("pw"): im = im.resize((780, 468), Image.LANCZOS)
    queue.append((name, im))


# --- 창 시트지(5 : 3). 가게마다 짜임이 다르다 ---
w, h = 900, 540


def strip(im, t, f, fg, bg, y=440): d = ImageDraw.Draw(im); d.rectangle((0, y, w, h), fill=bg); text(d, (40, y + 16, w - 40, h - 16), t, f, fg); return im


q = photo("ballet", 730, 547, box=(0, 440, 960, 1160)); dark = q.crop((640, 0, 730, 547)).resize((1, 547), Image.BOX).filter(ImageFilter.GaussianBlur(30)).resize((w, 547)); m = Image.new("L", q.size, 255); m.paste(Image.linear_gradient("L").rotate(90).transpose(Image.FLIP_LEFT_RIGHT).resize((200, 547)), (530, 0)); im = dark.copy(); im.paste(q, (-70, 0), m); im = im.crop((0, 0, w, h)); d = ImageDraw.Draw(im); text(d, (560, 90, 850, 250), "발레", "song", (248, 226, 230)); text(d, (566, 268, 846, 312), "유아 초등 성인", "do", (222, 186, 194)); add("pw202", strip(im, "하나 둘 셋 찢기", "do", (74, 40, 52), (240, 186, 198), 456))
im = Image.new("RGB", (w, h), CREAM); im.paste(photo("barber", 540, 440, (.75, .5)), (360, 0)); d = ImageDraw.Draw(im); text(d, (34, 60, 326, 370), "커\n트", "black", (196, 40, 34)); add("pw105", strip(im, "짧게 아니면 더 짧게", "black", CREAM, (150, 34, 30)))
im = photo("nails", w, h, (.6, .5)); im = Image.blend(im, ImageChops.screen(im, Image.new("RGB", im.size, (84, 50, 58))), .8); d = ImageDraw.Draw(im); text(d, (36, 34, 400, 150), "네일 패디", "yeon", (255, 240, 242), (150, 70, 92), 3); add("pw106", strip(im, "예약 없이 와도 됨", "do", (110, 40, 62), (246, 196, 206), 454))
im = Image.new("RGB", (w, h), (36, 78, 150)); im.paste(photo("clothes", 480, 440, (.5, .3), 1.0, (60, 330, 900, 1085)), (0, 0)); d = ImageDraw.Draw(im); text(d, (516, 60, 866, 380), "세탁\n수선", "black", (250, 250, 246)); add("pw107", strip(im, "찾아가세요 제발", "black", (36, 78, 150), (246, 244, 236)))
im = photo("shoes", w, h, (.2, .6)); d = ImageDraw.Draw(im); text(d, (590, 50, 868, 250), "구두 수선\n굽 갈이", "brush", (255, 246, 226), (70, 34, 16), 4); add("pw110", strip(im, "30분이면 됩니다", "do", (252, 240, 216), (84, 48, 28), 452))
im = Image.new("RGB", (w, h), (24, 24, 24)); im.paste(photo("goban", 560, 540, (.5, .4)), (340, 0)); d = ImageDraw.Draw(im); text(d, (40, 50, 300, 390), "바\n둑", "myeong", (244, 236, 214)); text(d, (30, 440, 312, 500), "떠들면 불계패", "do", (222, 190, 120)); add("pw205", im)
im = photo("brush", w, h, (.45, .5), 1.0, (10, 8, 900, 384)); d = ImageDraw.Draw(im); add("pw209", strip(im, "하늘 천 땅 지 검을 현 누를 황", "myeong", (244, 226, 190), (70, 40, 24), 446))

# --- 분식집 차림표와 음식 사진 ---
FOOD = [("tteok1", "떡볶이", "3,500"), ("gimbap", "김밥", "3,000"), ("eomuk", "어묵", "1,000"), ("ramyeon", "라면", "4,000"), ("tteok2", "치즈떡볶이", "5,500")]
im = Image.new("RGB", (1400, 400), (176, 34, 26)); d = ImageDraw.Draw(im)
for i, (n, t, p) in enumerate(FOOD): x = 14 + i * 277; im.paste(photo(n, 264, 262), (x, 14)); text(d, (x + 8, 284, x + 256, 336), t, "jua", (255, 246, 226)); text(d, (x + 40, 344, x + 224, 388), p + "원", "jua", (255, 214, 84))
add("foodmenu", im)
for i, (n, t, bg) in enumerate((("tteok2", "매콤 떡볶이", (206, 44, 30)), ("gimbap", "엄마손 김밥", (44, 112, 66)), ("eomuk", "국물 공짜", (214, 138, 30)))):
    im = Image.new("RGB", (420, 340), bg); im.paste(photo(n, 400, 250), (10, 10)); text(ImageDraw.Draw(im), (24, 270, 396, 330), t, "jua", (255, 250, 236)); add("food%d" % i, im)

# --- 포스터와 액자 사진 ---
im = photo("pointe", 400, 600, (.5, .75)); add("p_pointe", im)
im = photo("ballet", 400, 600, (.42, .5), 1.0, (120, 330, 880, 1300)); d = ImageDraw.Draw(im); text(d, (50, 486, 350, 540), "정기 발표회", "song", (240, 220, 224)); text(d, (110, 552, 290, 578), "반짝 발레", "do", (190, 170, 178)); add("p_ballet", im)
im = Image.new("RGB", (480, 640), (244, 200, 70)); im.paste(photo("abacus1", 480, 250, (.3, .5)), (0, 196)); d = ImageDraw.Draw(im); text(d, (30, 26, 450, 172), "주산 암산", "black", (170, 32, 26)); text(d, (36, 470, 444, 536), "계산기보다 빠르게", "do", INK); text(d, (36, 556, 444, 612), "초등 1학년부터", "do", (170, 32, 26)); add("p_abacus", im)
im = photo("pen", 480, 640, (.38, .5)); d = ImageDraw.Draw(im); m = Image.new("L", im.size, 0); m.paste(Image.linear_gradient("L").resize((480, 260)), (0, 380)); im = Image.composite(Image.new("RGB", im.size, (24, 30, 26)), im, m); d = ImageDraw.Draw(im); text(d, (36, 456, 444, 536), "세 줄만 써 봅시다", "myeong", (246, 240, 222)); text(d, (110, 562, 370, 602), "쓱쓱 논술", "do", (206, 214, 190)); add("p_pen", im)
add("p_books", photo("books", 600, 400)); add("p_piano", photo("piano", 600, 400)); add("p_bus", photo("bus", 400, 560, (.5, .8)))
im = photo("camera", 600, 440); d = ImageDraw.Draw(im); text(d, (356, 40, 576, 150), "증명사진\n10분", "do", (250, 246, 236), (40, 44, 60), 2, "left"); add("p_camera", im)


# --- 안내판 ---
def limb(d, pts, r, c): d.line(pts, fill=c, width=r * 2, joint="curve"); [d.ellipse((x - r, y - r, x + r, y + r), fill=c) for x, y in pts]


def slipping(d, x, y, k, c):
    # 뒤로 미끄러지는 사람. 팔을 휘젓고 한쪽 다리가 들려 있다
    q = lambda *p: [(x + a * k, y + b * k) for a, b in p]; r = lambda v: max(1, round(v * k)); cx, cy = q((27, 17))[0]; d.ellipse((cx - 8 * k, cy - 8 * k, cx + 8 * k, cy + 8 * k), fill=c)
    limb(d, q((35, 33), (47, 56)), r(6.5), c); limb(d, q((33, 31), (17, 38), (8, 26)), r(3), c); limb(d, q((38, 31), (54, 32), (66, 21)), r(3), c); limb(d, q((48, 57), (67, 50), (86, 38)), r(4), c); limb(d, q((86, 38), (91, 45)), r(3), c); limb(d, q((46, 58), (56, 74), (71, 86)), r(4), c); limb(d, q((71, 86), (78, 82)), r(3), c)
    for a in ((30, 92, 60, 92), (18, 84, 40, 84)): d.line(q(a[:2], a[2:]), fill=c, width=r(2.6))


im = Image.new("RGB", (384, 512), (246, 200, 40)); d = ImageDraw.Draw(im); T = [(192, 30), (356, 316), (28, 316)]; limb(d, T + [T[0]], 12, (22, 22, 24)); d.polygon(T, fill=(22, 22, 24)); d.polygon([(192, 60), (328, 298), (56, 298)], fill=(250, 210, 50)); slipping(d, 106, 128, 1.75, (22, 22, 24)); text(d, (40, 346, 344, 420), "미끄럼 주의", "black", (22, 22, 24)); text(d, (70, 438, 314, 474), "뛰면 진짜 넘어짐", "do", (22, 22, 24)); add("wetsign", im)
K = 4; im = Image.new("RGB", (360 * K, 320 * K), (244, 243, 238)); d = ImageDraw.Draw(im); bg = (244, 243, 238)   # 흰 아크릴판. 네 배로 그려 줄인다
rr = lambda x, a, b, c_, e, r, f: d.rounded_rectangle(((x + a) * K, b * K, (x + c_) * K, e * K), r * K, fill=f)
d.rounded_rectangle((8 * K, 8 * K, 352 * K, 312 * K), 14 * K, outline=(172, 176, 178), width=2 * K); d.line((180 * K, 44 * K, 180 * K, 244 * K), fill=(172, 176, 178), width=2 * K)
x, f = 100, (40, 80, 138); d.ellipse(((x - 17) * K, 30 * K, (x + 17) * K, 64 * K), fill=f); rr(x, -36, 70, 36, 110, 15, f); d.rectangle(((x - 36) * K, 92 * K, (x + 36) * K, 112 * K), fill=bg); rr(x, -36, 78, -24, 150, 6, f); rr(x, 24, 78, 36, 150, 6, f); d.rectangle(((x - 20) * K, 80 * K, (x + 20) * K, 160 * K), fill=f); rr(x, -20, 140, -2, 244, 8, f); rr(x, 2, 140, 20, 244, 8, f)
x, f = 260, (190, 66, 76); d.ellipse(((x - 17) * K, 30 * K, (x + 17) * K, 64 * K), fill=f); rr(x, -27, 70, 27, 92, 13, f)
for e in (-1, 1): limb(d, [((x + e * 21) * K, 78 * K), ((x + e * 41) * K, 142 * K)], 6 * K, f); rr(x, *((-16, 170, -2, 244) if e < 0 else (2, 170, 16, 244)), 7, f)
q = [(x - 14, 72), (x + 14, 72), (x + 37, 178), (x - 37, 178)]; q = [(a * K, b * K) for a, b in q]; d.line([q[3], q[0]], fill=bg, width=9 * K); d.line([q[1], q[2]], fill=bg, width=9 * K); rr(x, -22, 70, 22, 84, 12, f); d.polygon(q, fill=f); limb(d, [(q[3][0] + 4 * K, q[3][1]), (q[2][0] - 4 * K, q[2][1])], 4 * K, f)
im = im.resize((360, 320), Image.LANCZOS); text(ImageDraw.Draw(im), (120, 262, 240, 292), "남녀 공용", "do", (84, 88, 92)); add("wcsign", im)
im = Image.new("RGB", (600, 220), CREAM); d = ImageDraw.Draw(im); d.rectangle((10, 10, 589, 209), outline=(92, 130, 96), width=4); text(d, (34, 34, 566, 186), "아름다운 사람은\n머문 자리도 아름답습니다", "myeong", (64, 92, 68)); add("wcword", im)
im = Image.new("RGB", (420, 260), (248, 246, 238)); d = ImageDraw.Draw(im); text(d, (24, 24, 396, 150), "휴지는 변기에\n물티슈는 휴지통에", "gaegu", (190, 40, 36)); text(d, (40, 172, 380, 236), "막히면 네가 뚫어라. 관리소장", "gaegu", (44, 52, 80)); add("wctissue", im)


page, rects, cur = Image.new("RGB", (W, H), (200, 196, 188)), {}, [8, 8, 0]
for name, im in sorted(queue, key=lambda q: -q[1].height):
    a, b = im.size
    if cur[0] + a + 16 > W: cur = [8, cur[1] + cur[2] + 16, 0]
    x, y = cur[0], cur[1]; assert y + b + 8 <= H, "가득 참 " + name
    page.paste(im.resize((a + 12, b + 12)), (x - 6, y - 6)); page.paste(im, (x, y)); rects[name] = [(x + .5) / W, 1 - (y + b - .5) / H, (x + a - .5) / W, 1 - (y + .5) / H, 4, round(b / a, 4)]; cur[0] += a + 16; cur[2] = max(cur[2], b)
page.save(OUT); json.dump(rects, open(HERE + "/_arcade_photo.json", "w")); print(len(rects), "아래 끝", cur[1] + cur[2])
