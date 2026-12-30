# 거리 건물 목록. 건물마다 크기, 벽, 창 모양, 간판을 정하고 간판 그림(_street_signs.py)과 모델(build_street.py)이 함께 읽는다
import random
R = random.Random(41)
# (이름, 작은 글, 유리창 안쪽 0 옷 1 신발 2 약 3 카페 4 빵 5 책 6 미용 7 식당)
POOL = [("공방옷장", "수선 맞춤", 0), ("황금들녘쌀상회", "쌀 잡곡 도소매", 2), ("엄마손김밥", "김밥 라면 만두", 7), ("느린서점", "헌책 삽니다", 5), ("몽당연필", "문구 팬시", 5), ("구름커피", "직접 볶는 집", 3), ("또렷안경", "시력 검사 무료", 2), ("발편한구두", "수제화 수선", 1),
 ("호밀식빵집", "아침 7시 첫 빵", 4), ("봄날옷방", "여성복 전문", 0), ("곱슬헤어", "남녀 파마 염색", 6), ("오후찻집", "대추차 쌍화차", 3), ("콩콩건어물", "멸치 김 다시마", 2), ("할매순대국", "24시간 영업", 7), ("불맛닭갈비", "볶음밥 막국수", 7), ("청바지창고", "공장 직영", 0),
 ("만화세상", "신간 입고", 5), ("누비한복", "맞춤 대여", 0), ("온가족약국", "처방 조제", 2), ("칼칼분식", "떡볶이 튀김 순대", 7), ("가위소리", "미용실", 6), ("책갈피", "동네 책방", 5), ("모퉁이커피", "포장 할인", 3), ("알뜰화장품", "기초 색조", 2),
 ("걸음걸이신발", "운동화 구두", 1), ("구운도넛", "찹쌀 꽈배기", 4), ("멋쟁이양복", "맞춤 정장", 0), ("윤슬미용실", "예약 환영", 6), ("한아름생활용품", "그릇 냄비 수저", 2), ("얼큰해장국", "선지 뼈다귀", 7), ("바삭튀김집", "왕새우 오징어", 7), ("아장아장", "아기 옷 장난감", 0),
 ("바늘소리레코드", "음반 오디오", 5), ("솜이불커튼", "맞춤 제작", 0), ("동백약국", "한약 양약", 2), ("국수한그릇", "잔치 비빔 콩국수", 7), ("삼색등이발관", "남성 전문", 6), ("종이비행기", "문구 완구", 5), ("기지개커피", "커피 토스트", 3), ("초롱안경", "돋보기 콘택트", 2),
 ("폴짝운동화", "수선 가능", 1), ("앙금팥빵", "단팥 크림 소보로", 4), ("옷걸이", "보세 옷", 0), ("손톱달네일", "손 발 관리", 6), ("노을다과점", "약과 한과", 4), ("뚝딱철물", "공구 자재 열쇠", 2), ("시골밥상", "백반 청국장", 7), ("단추양장점", "교복 수선", 0),
 ("보물장난감", "중고 매입", 5), ("빨래끝세탁소", "운동화 이불", 0), ("튼튼신발", "작업화 등산화", 1), ("달콤빵집", "매일 굽는 빵", 4), ("푸른부동산", "매매 전세 월세", 5), ("은하수사진관", "증명 가족 사진", 6), ("꼼꼼수선", "옷 가방 지퍼", 0), ("싱싱한마트", "과일 채소 정육", 2),
 ("옛골목통닭", "가마솥 통닭", 7), ("포근이불", "이불 커튼", 0), ("반짝금은방", "금 은 시계", 2), ("모아분식", "즉석 떡볶이", 7), ("참고운정육점", "한우 한돈", 2), ("산들꽃집", "꽃다발 화분", 4), ("별빛다방", "커피 쌍화차", 3), ("우리문구", "복사 코팅", 5)]
UP = ["한빛영어학원", "가람정형외과", "두루한의원", "으뜸태권도", "새길법무사", "다온치과의원", "푸른솔독서실", "별하미술학원", "장군당구장", "늘봄요가", "해맑은내과", "또박속셈학원", "소리샘피아노", "누리세무회계", "마루스크린골프", "온새미노래방", "한울컴퓨터학원", "이음사무기기", "단비피부과", "나래바둑교실",
      "가온건축사무소", "초록보청기", "한결인력", "도담어린이집", "마중여행사", "라온무용학원", "한마루탁구장", "보람직업소개소", "새벽인쇄", "토담부동산", "아름드리웨딩", "미르검도관", "슬기로운PC방", "우듬지서예원", "바름체형교정", "하늘채인테리어", "달구름볼링", "든든보험", "글꽃논술", "미리내사진"]
PRE, KEYS = "동트는 푸르미 단아 새움 이든 한결 라임 도란 여울 참빛 모란 솔밭 청아 다솔 해오름 너울 보름 은새 가온 물결 느루 초롱 나린 달보 소담 온빛 아라 두레 다복 샛별 한들 비단 윤빛 마중 버들 하람 노을 산마루 들꽃 이랑 고운 자작 맑음 바다 사랑 토리 밝은 우람".split(), "영어학원 치과의원 한의원 미용학원 수학학원 정형외과 노래방 독서실 세무사 내과의원 꽃꽂이 태권도 피부관리 당구클럽 요리학원 요가원 성악교실 법률상담 측량설계 수영용품 서예교실 안과의원 네일샵 만화방 미술교습 소아과 무용교실 인력공사 떡공방 기타교실 한자교실 양복점 이비인후과 여행사 화실 바둑학원 찻집 등산용품 공방 이발소 마사지 가구점 여성의원 낚시용품 유치원 완구점 보청기 헬스장".split()
UP += [a + b for a, b in zip(PRE, KEYS)]
SHORT = "당구 요가 치과 한의원 피부과 노래방 태권도 PC방 미술 보청기 사진 바둑 탁구 내과 독서실 법무사 이발 네일 영어 수학 피아노 검도 안과 만화 침술 학원 여행사 인쇄 보험 의상".split()
NAMES = ["한빛빌딩", "가람타워", "동성상가", "대명빌딩", "새한프라자", "우정빌딩", "청솔빌딩", "명성상가", "금강빌딩", "은성빌딩", "삼정빌딩", "보광상가", "태양빌딩", "신흥상가", "장원빌딩", "한솔상가", "유성빌딩", "광명프라자", "서진빌딩", "동산상가", "영진빌딩", "제일상가"]
NAMES = [n for n in NAMES if n not in ("제일상가", "한솔상가")]
WALLS = ["brickW", "brickB", "brickC", "tile", "panel", "stucco", "stuccoY"]
GAP = 0.8  # 붙어 선 건물 사이의 틈(m). 틈은 _GapA, B, C 모델이 채운다
# 이름, 폭, 층, 깊이, 벽, 창 모양, 가게 수, 그 밖
B = [dict(n="OppA", w=11, fl=4, d=10, wall="tile", st="punch", k=3, sideR=1), dict(n="OppB", w=9, fl=5, d=10, wall="brickC", st="glass", k=2, sideL=1, sideR=1), dict(n="OppC", w=9, fl=3, d=10, wall="brickB", st="ribbon", k=2, skR=6, sideL=1, sideR=1, doorR=(3.45, 4.35, 2.05)), dict(n="OppD", w=7.6, fl=4, d=10, wall="panel", st="stripe", k=1, skL=6, rnd=2.0, sideL=1, sideR=1),
     dict(n="OwnA", w=8.2, fl=4, d=17, wall="stucco", st="punch", k=2, sideL=1), dict(n="OwnB", w=13.2, fl=3, d=10, wall="brickW", st="ribbon", k=4), dict(n="OwnC", w=9.2, fl=5, d=10, wall="panel", st="glass", k=3), dict(n="OwnD", w=7.5, fl=2, d=10, wall="stuccoY", st="punch", k=2), dict(n="OwnE", w=5.8, fl=3, d=10, wall="brickC", st="punch", k=2, sideR=1), dict(n="OwnF", w=5.6, fl=5, d=10, wall="tile", st="stripe", k=1, sideL=1)]
ends = [(14, 3, "brickB", "ribbon", 4), (12, 5, "panel", "glass", 3), (9, 2, "stucco", "punch", 2), (13, 4, "brickC", "punch", 3), (15, 3, "tile", "ribbon", 4), (12, 5, "brickW", "stripe", 3), (11, 4, "stuccoY", "punch", 3), (14, 3, "brickC", "ribbon", 3), (10, 5, "panel", "stripe", 2), (13, 4, "tile", "glass", 3), (9, 3, "brickB", "punch", 2), (18, 4, "stucco", "ribbon", 4)]
B += [dict(n=("EndL%d" if i < 6 else "EndR%d") % (i % 6 + 1), w=a if i in (5, 6) else a - GAP, fl=b, d=10, wall=c, st=e, k=k) for i, (a, b, c, e, k) in enumerate(ends)]
B.append(dict(n="LowShop", w=3.4, fl=1, d=5.4, wall="brickW", st="punch", k=1))  # 우리 가게 바로 오른쪽의 단층 가게
SIGNS = {}
R.shuffle(SHORT)
def add(key, **k): SIGNS[key] = k; return key
pool, up = POOL[:], UP[:]; R.shuffle(pool); R.shuffle(up); lastst = None
def nxt():  # 다 쓰면 앞뒤 말을 새로 짝지어 겹치지 않게 한다
    if not up: up.extend(a[:-len(k)] + b for a, k, b in zip(UP[40:], KEYS, KEYS[17:] + KEYS[:17])); R.shuffle(up)
    return up.pop()
for i, b in enumerate(B):
    b.setdefault("skL", 0); b.setdefault("skR", 0); b["seed"] = i + 3; b["name"] = NAMES[i % len(NAMES)]; b["shops"] = []; b["ups"] = []; near = b["n"].startswith("Opp")
    cuts = [1 + R.uniform(-.22, .22) for _ in range(b["k"])]; t = sum(cuts); W = b["w"] - (b.get("rnd", 0)); xs = [0]
    for c in cuts: xs.append(xs[-1] + c / t * W)
    for j in range(b["k"]):
        nm, sub, kind = pool.pop(); st = R.choice([q for q in ("flex", "panel", "brush", "old", "photo", "base", "base", "letters") if q != lastst]); lastst = st
        bw = xs[j + 1] - xs[j]; w = bw - R.choice([.06, .06, .5, 1.0]); h = R.choice([.85, 1.05, 1.25, 1.5, 1.7]); w = max(w, 2.2)
        if len(nm) > 5: w = bw - .06
        if st == "letters": h = R.choice([.7, .85, 1.0])
        s = dict(x0=xs[j], x1=xs[j + 1], w=w, h=h, off=R.uniform(-1, 1) * (bw - w) / 2, st=st, nm=nm, kind=kind, y=R.choice([.18, .3, .45]), aw=R.choice([0, 0, 6, 7, 8]), ex=R.choice([0, 1, 2, 3, 4, 5]), door=R.random(), font=R.choice(["BH", "DH", "JUA", "BH"]), sub=sub)
        s["dw"] = 1.0 / (bw - .4); s["dr"] = .06 + s["door"] * (.88 - s["dw"])  # 문이 유리 너비에서 차지하는 자리
        if st != "letters": s["sign"] = add(b["n"] + "_s%d" % j, t=nm, sub=sub, st="flex" if st == "photo" and kind not in (4, 7) else st, kind=kind, w=w, h=h, font=s["font"])
        if R.random() < (.8 if near else .4): s["pil"] = add(b["n"] + "_p%d" % j, t=nm if len(nm) <= 5 else sub.split()[0], sub="", st="blade", w=.5, h=2.0)
        b["shops"].append(s)
    for f in range(1, b["fl"]):
        for j in range(max(1, round(W / 4.2))):
            r = R.random()
            if r < .42: h = R.choice([.65, .8, .95]); b["ups"].append(("strip", f, j, add(b["n"] + "_u%d%d" % (f, j), t=nxt(), sub="", st=R.choice(["old", "panel", "flex"]), w=min(W / max(1, round(W / 4.2)) - .1, R.choice([3.0, 3.8, 4.4])), h=h)))
            elif r < .62: b["ups"].append(("vinyl", f, j, add(b["n"] + "_v%d%d" % (f, j), t=nxt(), sub="", st="vinyl", w=2.6, h=.6)))
    n = R.choice([1, 2]) if b["fl"] > 2 else b["fl"] - 1
    for j in range(n): h = R.choice([1.6, 2.4, 3.4]); t = nxt() if h > 2 else SHORT.pop(0); b["ups"].append(("blade", 1, j, add(b["n"] + "_b%d" % j, t=t, sub="", st="blade", w=.75, h=h)))
    if b["fl"] > 2 and R.random() < .5: b["ups"].append(("banner", 0, 0, add(b["n"] + "_h", t=R.choice(["임대 문의 환영", "신규 회원 모집", "여름 특강 접수", "봄맞이 할인", "단체 예약 환영", "주차장 완비"]), sub="", st="banner", w=4.6, h=.75)))
add("big_top", t="", sub="", st="base2", w=13, h=1.3); add("big_poster", t="한마음볼링", sub="건물 전체가 볼링장", st="poster", w=5, h=5); add("big_food", t="장터한우마을", sub="숯불구이 갈비탕", st="photo", w=9, h=1.4); add("big_left", t="갈비탕", sub="점심 특선", st="flex", w=2.4, h=2.4)
for i in range(8): add("tw%d" % i, t=["정보처리학원", "간호조무사반", "이미용자격반", "제과제빵반", "용접기능반", "전기기사반", "회계실무반", "바리스타반"][i], sub="", st=["old", "panel", "flex"][i % 3], w=5.2, h=1.1)
add("tw_side", t="배움터직업학원", sub="", st="blade", w=1.5, h=9)
add("shoe", t="구두수선", sub="열쇠 도장", st="flex", w=1.7, h=.5); add("shoe2", t="구두수선", sub="", st="blade", w=.5, h=1.5); add("park", t="P", sub="골목공영주차장", st="parking", w=1.5, h=.75); add("park2", t="P", sub="고객 전용 주차장", st="parking", w=1.8, h=.7)
for i, t in enumerate(["볶은콩 메밀", "옛날통닭", "햇마늘 직판", "수제 어묵", "오늘의 과일", "오늘 할인", "신상 입고", "예약 환영"]): add("st%d" % i, t=t, sub="", st="stand", w=.62, h=1.05)
for b in B:  # 우리 가게 건물이 좌우 대칭이 되도록 오른쪽으로 넓어진 만큼 옆 단층 가게를 비율대로 줄인다
    if b["n"] == "LowShop":
        q = 2.6 / b["w"]; b["w"] = 2.6
        for s in b["shops"]: s.update(x0=s["x0"] * q, x1=s["x1"] * q, w=s["w"] * q, h=s["h"] * q)
# 아래는 그림을 다시 섞지 않게 목록을 다 만든 뒤에 바꾼다. 그림은 _street_ads.py가 덧그린다
BANK = {"OppD_0"}  # 맞은편 모퉁이의 은행
VACANT = {"OwnA_s1": "발편한구두", "OppA_s2": "알뜰화장품"}  # 비어 있는 가게. 떼어 낸 글자 자국만 남은 간판
RENT_UP = ("OppD_v20", "OwnA_v30")  # 위층 창의 임대 시트
FADED = ["OppC_u10", "OppB_u20", "OwnB_s2", "OwnA_u10", "EndR3_u10"]  # 색이 다 빠진 간판
for b in B:
    for j, s in enumerate(b["shops"]):
        if "%s_%d" % (b["n"], j) in BANK: s.update(st="flex", sign="bank_s", w=5.3, h=.92, off=0, y=.3, aw=0, ex=0)
        if s.get("sign") in VACANT: s.update(aw=0, ex=0); s.pop("pil", None)
# 풍선 간판. 자리는 유니티 (x, z)와 정면이 보는 쪽(1이면 +z, -1이면 -z), 이름, 파는 것, 아래 칸 글
BALLOON = [(11.12, 22.55, -1, "국수한그릇", ["잔치국수", "비빔국수", "콩국수"], ["멸치 육수", "손만두", "여름 냉면", "포장 됩니다"]),
 (-17.2, 22.85, -1, "바삭튀김", ["왕새우튀김", "오징어튀김", "모둠튀김"], ["떡볶이", "순대", "어묵", "포장 할인"]),
 (-40.65, 22.55, -1, "시골밥상", ["청국장", "제육볶음", "생선구이", "김치찌개"], ["아침 식사", "점심 특선", "단체 환영"]),
 (13.7, 9.85, 1, "기지개커피", ["아메리카노", "카페라떼", "토스트"], ["포장 할인", "아침 세트", "생과일"]),
 (-38.0, 9.2, 1, "불맛닭갈비", ["철판닭갈비", "치즈닭갈비", "막국수"], ["볶음밥", "주먹밥", "계란찜", "단체 환영"]),
 (-11.3, 53.0, -1, "장터한우", ["한우 모둠", "숯불 갈비", "갈비탕", "육회"], ["점심 특선", "단체석", "주차 가능"])]
