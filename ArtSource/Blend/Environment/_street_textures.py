# 가게 앞 거리(건물, 도로)의 텍스처를 그리는 스크립트
import random
from PIL import Image, ImageDraw, ImageFont, ImageFilter
OUT = "Assets/05. Art/Models/Environment/"
FONT = "Assets/08. Fonts/BMJUA_ttf.ttf"
random.seed(7)
S = 2048
bc = Image.new("RGB", (S, S), (120, 118, 114)); em = Image.new("RGB", (S, S), (0, 0, 0)); sm = Image.new("L", (S, S), 50)

def font(n): return ImageFont.truetype(FONT, n)
def scale(im, k): return im.point(lambda v: min(255, int(v * k)))
def fit(d, text, w, h, big):
    while True:
        f = font(big); b = d.textbbox((0, 0), text, font=f)
        if b[2] - b[0] <= w and b[3] - b[1] <= h: return f, b
        big -= 2
def center(d, box, text, big, fill):
    f, b = fit(d, text, box[2] - box[0], box[3] - box[1], big)
    d.text(((box[0] + box[2] - b[0] - b[2]) / 2, (box[1] + box[3] - b[1] - b[3]) / 2), text, font=f, fill=fill)
def put(im, x, y, glow, smooth):
    bc.paste(im, (x, y)); em.paste(scale(im, glow), (x, y)); sm.paste(smooth, (x, y, x + im.width, y + im.height))

CREAM, INK, GREEN, WINE, MUST, NAVY, BROWN, CHAR, SAGE, ROSE = (236, 228, 210), (52, 48, 46), (62, 98, 74), (128, 52, 50), (206, 164, 74), (58, 72, 94), (104, 76, 56), (50, 50, 52), (150, 166, 138), (190, 120, 116)
# 가로 간판 (이름, 작은 글, 바탕, 글자)
signs = [("행복한약국", "처방 조제", CREAM, GREEN), ("모아분식", "떡볶이 순대 튀김", WINE, CREAM), ("새봄미용실", "", ROSE, CREAM), ("골목책방", "헌책 새책", GREEN, CREAM),
 ("우리문구", "문구 완구", MUST, INK), ("참고운정육점", "", WINE, CREAM), ("별빛다방", "커피 토스트", BROWN, CREAM), ("맑은안경원", "", CREAM, NAVY),
 ("튼튼신발", "운동화 구두", MUST, WINE), ("달콤빵집", "매일 굽는 빵", CREAM, BROWN), ("깨끗세탁소", "", NAVY, CREAM), ("푸른부동산", "매매 전세 월세", SAGE, INK),
 ("은하수사진관", "", CHAR, CREAM), ("꼼꼼수선", "옷 가방 수선", ROSE, INK), ("싱싱한마트", "과일 채소", GREEN, MUST), ("꽃피는날", "꽃집", CREAM, ROSE),
 ("동네철물", "열쇠 전기 수도", CHAR, MUST), ("뜨끈국밥", "", BROWN, MUST), ("옛골목통닭", "", MUST, BROWN), ("옷장속옷가게", "", CREAM, CHAR),
 ("하루네일", "", ROSE, CREAM), ("든든도장열쇠", "", NAVY, MUST), ("포근이불", "이불 커튼", SAGE, CREAM), ("반짝금은방", "", CHAR, MUST)]
for i, (name, sub, bg, fg) in enumerate(signs):
    im = Image.new("RGB", (512, 128), bg); d = ImageDraw.Draw(im)
    if i % 3 == 0: d.rectangle((0, 0, 511, 9), fill=fg); d.rectangle((0, 118, 511, 127), fill=fg)
    elif i % 3 == 1: d.rectangle((6, 6, 505, 121), outline=fg, width=3)
    if sub:
        center(d, (24, 16, 330, 112), name, 84, fg); center(d, (346, 34, 494, 96), sub, 34, fg)
    else: center(d, (30, 14, 482, 114), name, 92, fg)
    put(im, i % 4 * 512, i // 4 * 128, 0.55, 90)
# 세로 돌출 간판
for i, (name, bg, fg) in enumerate([("약국", CREAM, GREEN), ("미용실", ROSE, CREAM), ("치과", CREAM, NAVY), ("당구장", GREEN, CREAM), ("피아노", CHAR, CREAM), ("태권도", CREAM, WINE), ("한의원", BROWN, CREAM), ("사진", CHAR, MUST), ("학원", MUST, INK), ("다방", BROWN, MUST), ("서예", CREAM, INK), ("분식", WINE, CREAM), ("안경", SAGE, INK), ("바둑", MUST, BROWN), ("세탁", NAVY, CREAM), ("식당", WINE, MUST)]):
    im = Image.new("RGB", (128, 256), bg); d = ImageDraw.Draw(im); d.rectangle((4, 4, 123, 251), outline=fg, width=3)
    h = 226 / len(name)
    for k, ch in enumerate(name): center(d, (18, 15 + k * h + 4, 110, 15 + (k + 1) * h - 4), ch, 96, fg)
    put(im, i * 128, 768, 0.55, 90)
# 가게 유리창 안쪽
goods = [(150, 62, 54), (196, 158, 84), (92, 118, 88), (208, 198, 178), (84, 96, 116), (172, 112, 84), (120, 92, 72), (178, 170, 160)]
def store(kind):
    W, H = 512, 341; warm = kind in (3, 4, 7); wall = (150, 118, 82) if warm else (146, 146, 138)
    im = Image.new("RGB", (W, H), wall); d = ImageDraw.Draw(im)
    for y in range(H):
        k = 1.0 - 0.5 * abs(y - 90) / 250; d.line((0, y, W, y), fill=tuple(int(c * k) for c in wall))
    d.polygon([(0, H), (W, H), (W - 60, H - 62), (60, H - 62)], fill=(96, 86, 76))
    for x in range(50, W, 105): d.rectangle((x, 16, x + 62, 25), fill=(255, 246, 222))
    if kind == 0:
        for x in range(26, W - 20, 23):
            c = random.choice(goods); d.line((x + 8, 92, x + 8, 100), fill=(60, 60, 60)); d.polygon([(x, 106), (x + 8, 99), (x + 17, 106), (x + 18, 205 + random.randint(0, 26)), (x - 1, 205 + random.randint(0, 26))], fill=c)
        d.line((14, 92, W - 14, 92), fill=(70, 68, 66), width=4)
    elif kind in (1, 2, 5):
        for y in range(78, 285, 50):
            d.rectangle((18, y + 34, W - 18, y + 40), fill=(224, 220, 208) if kind == 2 else (110, 84, 60)); x = 24
            while x < W - 42:
                w = random.randint(8, 13) if kind == 5 else random.randint(14, 30); h = random.randint(18, 32); c = random.choice(goods)
                if kind == 2: c = tuple((v + 235) // 2 for v in c)
                if kind == 1: d.ellipse((x, y + 20, x + w, y + 34), fill=c); d.rectangle((x, y + 14, x + w // 2, y + 28), fill=c)
                else: d.rectangle((x, y + 34 - h, x + w, y + 34), fill=c)
                x += w + 3
    elif kind in (3, 4):
        d.rectangle((40, 210, W - 40, 290), fill=(112, 78, 52)); d.rectangle((40, 200, W - 40, 212), fill=(206, 180, 142))
        for x in range(80, W - 60, 88): d.line((x, 25, x, 84), fill=(50, 44, 40), width=2); d.ellipse((x - 17, 82, x + 17, 108), fill=(255, 226, 160))
        for x in range(56, W - 70, 26): d.ellipse((x, 180, x + 21, 201), fill=random.choice([(190, 128, 66), (214, 162, 92), (158, 98, 54)] if kind == 4 else goods))
        d.rectangle((330, 118, 470, 176), fill=(58, 54, 50)); [d.line((342, 130 + k * 11, 342 + random.randint(60, 116), 130 + k * 11), fill=(206, 200, 186), width=3) for k in range(4)]
    elif kind == 6:
        for x in (50, 200, 350): d.rectangle((x, 82, x + 108, 214), fill=(196, 206, 206), outline=(92, 78, 64), width=6); d.rectangle((x + 32, 232, x + 80, 292), fill=(74, 56, 54))
    else:
        for x in (40, 200, 360): d.rectangle((x, 224, x + 116, 236), fill=(168, 122, 78)); d.rectangle((x + 10, 236, x + 18, 296), fill=(92, 66, 46)); d.rectangle((x + 98, 236, x + 106, 296), fill=(92, 66, 46)); d.rectangle((x + 10, 92, x + 106, 150), fill=random.choice(goods))
    im = im.filter(ImageFilter.GaussianBlur(1.3)); d = ImageDraw.Draw(im, "RGBA")
    d.polygon([(70, 0), (150, 0), (40, H), (-40, H)], fill=(235, 245, 250, 22)); d.polygon([(330, 0), (365, 0), (255, H), (220, H)], fill=(235, 245, 250, 18))
    for _ in range(3):
        x = random.choice([12, 150, 300, 420]); y = random.randint(120, 200); d.rectangle((x, y, x + 46, y + 62), fill=random.choice(goods) + (235,)); d.rectangle((x + 7, y + 9, x + 39, y + 17), fill=(240, 234, 220, 220))
    return im
for k in range(8): put(store(k), k % 4 * 512, 1024 + k // 4 * 341, 0.5, 200)
# 위층 창문: 유리, 커튼, 블라인드, 글자를 붙인 창
lets = {4: ("수학학원", GREEN), 5: ("하얀치과", NAVY), 6: ("피아노", WINE), 9: ("당구장", GREEN), 11: ("한의원", BROWN), 13: ("태권도", WINE)}
for k in range(14):
    im = Image.new("RGB", (256, 171)); d = ImageDraw.Draw(im)
    for y in range(171): v = 1 - y / 300; d.line((0, y, 256, y), fill=(int(74 * v), int(86 * v), int(94 * v)))
    lit = k in (2, 4, 5, 9, 12)
    if lit: d.rectangle((0, 0, 256, 171), fill=(150, 134, 104)); d.rectangle((30, 10, 100, 16), fill=(255, 244, 214)); d.rectangle((156, 10, 226, 16), fill=(255, 244, 214)); d.rectangle((0, 120, 256, 171), fill=(110, 96, 78))
    if k in (0, 7, 10):
        c = [(196, 186, 166), (150, 128, 112), (164, 172, 160)][(0, 7, 10).index(k)]
        for x in range(0, 256, 8):
            if x < 80 or x > 176: v = random.uniform(0.75, 1); d.rectangle((x, 0, x + 7, 171), fill=tuple(int(q * v) for q in c))
    if k in (1, 8, 12):
        for y in range(0, 100 if k != 8 else 171, 7): d.rectangle((0, y, 256, y + 5), fill=(188, 184, 174))
    if k in lets:
        t, c = lets[k]; d.rectangle((0, 48, 256, 126), fill=c); center(d, (16, 54, 240, 120), t, 70, CREAM)
    dd = ImageDraw.Draw(im, "RGBA"); dd.polygon([(40, 0), (90, 0), (10, 171), (-40, 171)], fill=(225, 238, 245, 30))
    put(im, k % 7 * 256, 1706 + k // 7 * 171, 0.4 if lit else 0.0, 205)
# 단색 칸
sw = [(176, 172, 164), (118, 114, 108), (186, 188, 188), (64, 62, 60), (222, 214, 196), (170, 154, 132), (74, 104, 82), (134, 62, 58), (84, 92, 106), (214, 202, 176),
      (206, 204, 198), (104, 104, 102), (196, 164, 88), (112, 132, 140), (200, 162, 62), (206, 204, 196), (146, 144, 140), (102, 78, 60), (44, 44, 44), (150, 72, 60)]
for i, c in enumerate(sw): bc.paste(c, (1792 + i % 4 * 64, 1706 + i // 4 * 64, 1856 + i % 4 * 64, 1770 + i // 4 * 64)); sm.paste(130 if i in (2, 3) else 45, (1792 + i % 4 * 64, 1706 + i // 4 * 64, 1856 + i % 4 * 64, 1770 + i // 4 * 64))
im = bc.copy(); im.putalpha(sm); im.save(OUT + "T_Env_StreetAtlas_BC.png"); em.resize((1024, 1024), Image.LANCZOS).save(OUT + "T_Env_StreetAtlas_E.png")

def soft(size, cells, lo, hi):
    n = Image.new("L", (cells, cells)); n.putdata([random.randint(lo, hi) for _ in range(cells * cells)])
    t = Image.new("L", (cells * 3, cells * 3)); [t.paste(n, (i * cells, j * cells)) for i in range(3) for j in range(3)]
    return t.resize((size * 3, size * 3), Image.BICUBIC).crop((size, size, size * 2, size * 2))
from PIL import ImageChops
def shade(im, m): return ImageChops.multiply(im, Image.merge("RGB", (m, m, m)))
# 벽돌 4 x 4m. 재질 색을 곱해 쓰므로 밝은 회색으로 그린다
br = Image.new("RGB", (1024, 1024), (176, 174, 170)); d = ImageDraw.Draw(br)
for r in range(64):
    for c in range(-1, 20):
        v = random.randint(206, 246); x = c * 51.2 + (25.6 if r % 2 else 0); col = (v, v - random.randint(0, 5), v - random.randint(3, 10))
        d.rectangle((x + 1.5, r * 16 + 1.5, x + 49, r * 16 + 14), fill=col)
        if x + 49 > 1024: d.rectangle((x + 1.5 - 1024, r * 16 + 1.5, x + 49 - 1024, r * 16 + 14), fill=col)
shade(br, soft(1024, 9, 222, 255)).save(OUT + "T_Env_Brick_BC.png")
# 아스팔트 4 x 4m
a = Image.new("RGB", (1024, 1024)); a.putdata([(v, v, v + 2) for v in (random.randint(78, 112) for _ in range(1024 * 1024))])
shade(a.filter(ImageFilter.GaussianBlur(0.8)), soft(1024, 7, 214, 255)).save(OUT + "T_Env_Asphalt_BC.png")
# 보도블록 2 x 2m (20 x 10cm)
p = Image.new("RGB", (512, 512), (112, 106, 100)); d = ImageDraw.Draw(p)
for r in range(20):
    for c in range(-1, 10):
        x = c * 51.2 + (25.6 if r % 2 else 0); v = random.uniform(0.88, 1.06); base = (160, 148, 138) if (r // 2 + c) % 5 else (150, 124, 112); col = tuple(int(q * v) for q in base)
        for o in (0, -512, 512): d.rectangle((x + 1 + o, r * 25.6 + 1, x + 49.5 + o, r * 25.6 + 24), fill=col)
shade(p, soft(512, 6, 226, 255)).save(OUT + "T_Env_Paver_BC.png")

# 간판 세트 B, C, D. 칸 배치와 가게 종류는 A와 같고 이름, 색, 진열한 물건만 다르다. 건물마다 재질을 바꿔 끼워 같은 이름이 반복되지 않게 한다
KIND = {0: 2, 1: 7, 2: 6, 3: 5, 4: 5, 6: 3, 7: 2, 8: 1, 9: 4, 10: 0, 12: 6, 15: 3, 16: 2, 17: 7, 18: 7, 19: 0, 21: 5, 22: 0}
SETS = {
 "B": (["새싹약국|처방 조제", "엄마손김밥|김밥 만두", "단발머리방", "느린서점|헌책 삽니다", "몽당연필|문구 팬시", "", "구름커피|직접 볶는 집", "또렷안경|시력 검사", "발편한구두", "호밀식빵집|아침 7시", "봄날옷방", "", "곱슬헤어|남녀 파마", "", "", "오후찻집|대추차 쌍화차", "콩콩건어물|멸치 김 다시마", "할매순대국", "불맛닭갈비|볶음밥", "청바지창고", "", "만화세상|신간 입고", "누비한복|맞춤 대여", ""],
       ["서점", "구두", "김밥", "이발", "요가", "탁구", "미술", "영어", "꽃집", "떡집", "시계", "카페", "공방", "네일", "수선", "국밥"], ["영어학원", "정형외과", "미술", "바둑교실", "탁구장", "요가"]),
 "C": (["온가족약국", "칼칼분식|라볶이 튀김", "가위소리|미용실", "책갈피|동네 책방", "알록문방구", "", "모퉁이커피|테이크아웃", "알뜰화장품|기초 색조", "걸음걸이신발", "구운도넛|찹쌀 꽈배기", "멋쟁이양복|맞춤 정장", "", "윤슬미용실", "", "", "달보드레찻집", "한아름생활용품", "얼큰해장국|24시", "바삭튀김집|왕새우", "아장아장|아기 옷", "", "바늘소리레코드", "솜이불커튼|맞춤 제작", ""],
       ["발레", "검도", "피부과", "독서실", "만화방", "도넛", "양복", "음반", "이불", "횟집", "칼국수", "문구", "전자", "가구", "두부", "찻집"], ["컴퓨터학원", "피부과", "발레", "독서실", "만화방", "검도"]),
 "D": (["동백약국|한약 양약", "국수한그릇|잔치 비빔", "삼색등이발관", "글숲서점", "종이비행기|문구 완구", "", "기지개커피", "초롱안경|돋보기", "폴짝운동화|수선 가능", "앙금팥빵|단팥 크림", "옷걸이|보세 옷", "", "손톱달네일", "", "", "노을다과점|약과 한과", "뚝딱철물|공구 자재", "시골밥상|백반", "꼬들라면|김밥", "단추양장점", "", "보물장난감|중고 매입", "빨래끝세탁소", ""],
       ["국수", "라면", "이용원", "기타", "볼링", "내과", "합기도", "빵집", "철물", "완구", "액자", "주단", "정육", "과일", "인삼", "약과"], ["보습학원", "내과의원", "기타교실", "볼링장", "침술원", "합기도"])}
PAIRS = [(CREAM, GREEN), (WINE, CREAM), (SAGE, INK), (CHAR, MUST), (MUST, INK), (CREAM, WINE), (BROWN, CREAM), (NAVY, CREAM), (GREEN, CREAM), (CREAM, BROWN), (ROSE, CREAM), (CREAM, NAVY), (CHAR, CREAM), (MUST, BROWN), (GREEN, MUST), (ROSE, INK), (CREAM, INK), (BROWN, MUST)]
base = (bc.copy(), em.copy(), sm.copy())
for seed, (key, (names, blades, texts)) in enumerate(SETS.items(), 21):
    random.seed(seed); bc, em, sm = (q.copy() for q in base); pairs = PAIRS[:]; random.shuffle(pairs)
    for n, i in enumerate(KIND):
        name, _, sub = names[i].partition("|"); bg, fg = pairs[n]; im = Image.new("RGB", (512, 128), bg); d = ImageDraw.Draw(im); st = (n + seed) % 5; x0 = 24
        if st == 0: d.rectangle((0, 0, 511, 9), fill=fg); d.rectangle((0, 118, 511, 127), fill=fg)
        elif st == 1: d.rectangle((6, 6, 505, 121), outline=fg, width=3)
        elif st == 2: d.rectangle((0, 100, 511, 127), fill=fg)
        elif st == 3: d.ellipse((18, 30, 86, 98), fill=fg); center(d, (30, 40, 74, 88), name[0], 50, bg); x0 = 98
        else: d.polygon([(0, 0), (58, 0), (22, 127), (0, 127)], fill=fg); d.polygon([(511, 0), (489, 0), (453, 127), (511, 127)], fill=fg); x0 = 66
        lo = 94 if st == 2 else 112; hi = 440 if st == 4 else 490
        if sub: center(d, (x0, 16, 336, lo), name, 84, fg); center(d, (350, 30, hi, lo - 8), sub, 34, fg)
        else: center(d, (x0, 14, hi, lo), name, 92, fg)
        put(im, i % 4 * 512, i // 4 * 128, 0.55, 90)
    random.shuffle(pairs)
    for i, name in enumerate(blades):
        bg, fg = pairs[i]; im = Image.new("RGB", (128, 256), bg); d = ImageDraw.Draw(im); d.rectangle((4, 4, 123, 251), outline=fg, width=3); h = 226 / len(name)
        for k, ch in enumerate(name): center(d, (18, 15 + k * h + 4, 110, 15 + (k + 1) * h - 4), ch, 96, fg)
        put(im, i * 128, 768, 0.55, 90)
    for k in range(8): put(store(k), k % 4 * 512, 1024 + k // 4 * 341, 0.5, 200)
    for n, (k, t) in enumerate(zip((4, 5, 6, 9, 11, 13), texts)):
        x, y = k % 7 * 256, 1706 + k // 7 * 171; im = bc.crop((x, y, x + 256, y + 171)); d = ImageDraw.Draw(im); c = random.choice([GREEN, NAVY, WINE, BROWN, CHAR]); d.rectangle((0, 48, 255, 126), fill=c); center(d, (16, 54, 240, 120), t, 70, CREAM); put(im, x, y, 0.4 if k in (4, 5, 9) else 0.0, 205)
    im = bc.copy(); im.putalpha(sm); im.save(OUT + f"T_Env_StreetAtlas{key}_BC.png"); em.resize((1024, 1024), Image.LANCZOS).save(OUT + f"T_Env_StreetAtlas{key}_E.png")
