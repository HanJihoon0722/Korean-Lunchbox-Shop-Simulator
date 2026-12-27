# 거리 건물 벽에 붙는 배수관, 가스관, 배기 덕트, 환풍기, 실외기, 차양, 철문을 그리는 부품 모음. build_street.py의 Mesh에 그리고 벽은 y 0, 바깥은 -y다
import math, random
from mathutils import Vector as V

swatch = col = None  # build_street.py가 넣어 준다
far = False  # 플레이어가 다가가지 못하는 먼 건물이면 켠다. 가는 철망과 받침이 지글거리지 않게 단순하게 그린다
CONC, DARKC, ALU, FRAME, STONE, ACW, TANKY, BROWN, FAN = 0, 1, 2, 3, 5, 10, 12, 17, 18
ATLAS, SIGN, LEAF = 1, 2, 5

def sq(M, p, out, uv, mat=ATLAS, n=None):  # out 쪽을 보게 감는다. n은 점마다의 부드러운 법선이다
    a = (V(p[1]) - V(p[0])).cross(V(p[2]) - V(p[0]))
    if a.length < 1e-10 and len(p) > 3: a = (V(p[2]) - V(p[0])).cross(V(p[3]) - V(p[0]))
    if a.dot(V(out)) < 0: p = p[::-1]; n = n and n[::-1]
    M.quad([tuple(q) for q in p], (list(uv) * 5)[:len(p)], mat, n)

def basis(d): d = V(d).normalized(); a = d.cross(V((0, 0, 1)) if abs(d.z) < .9 else V((1, 0, 0))).normalized(); return d, a, d.cross(a)
def ring(c, a, b, r, n, off=0): return [(V(c) + (a * math.cos(q) + b * math.sin(q)) * r, a * math.cos(q) + b * math.sin(q)) for q in (2 * math.pi * (k + off) / n for k in range(n))]
def turn(M, c, d, prof, n, uv, mat=ATLAS, soft=False):  # 축 d를 따라 (반지름, 거리)를 돌린 모양. soft면 옆선까지 부드럽다
    d, a, b = basis(d); c = V(c); S = []
    for (r0, t0), (r1, t1) in zip(prof, prof[1:]): L = math.hypot(r1 - r0, t1 - t0) or 1; S.append(((t1 - t0) / L, (r0 - r1) / L))
    for i, ((r0, t0), (r1, t1)) in enumerate(zip(prof, prof[1:])):
        e0 = e1 = S[i]
        if soft: e0 = tuple(x + y for x, y in zip(S[max(i - 1, 0)], S[i])); e1 = tuple(x + y for x, y in zip(S[i], S[min(i + 1, len(S) - 1)]))
        A, B = ring(c + d * t0, a, b, r0, n), ring(c + d * t1, a, b, r1, n)
        for k in range(n):
            j = (k + 1) % n; q = [(A[k][0], A[k][1], e0), (A[j][0], A[j][1], e0), (B[j][0], B[j][1], e1), (B[k][0], B[k][1], e1)]
            if r0 < 1e-5: q = q[1:]
            elif r1 < 1e-5: q = q[:3]
            out = (A[k][1] + A[j][1]) * S[i][0] + d * S[i][1] * 2; sq(M, [x[0] for x in q], out, uv, mat, [(x[1] * x[2][0] + d * x[2][1]).normalized() for x in q])

def pipe(M, pts, r, uv, mat=ATLAS, n=8, bend=2.2):  # 꺾이는 곳을 둥글게 돌린 관
    n = 6 if far else n
    P = [V(p) for p in pts]; C = [(P[0], (P[1] - P[0]).normalized())]
    for a, b, c in zip(P, P[1:], P[2:]):
        u, w = (b - a).normalized(), (c - b).normalized(); R = min(r * bend, (b - a).length * .49, (c - b).length * .49); s, e = b - u * R, b + w * R
        for k in range(5): t = k / 4; C.append((s * (1 - t) ** 2 + b * (2 * t * (1 - t)) + e * t * t, (u * (1 - t) + w * t).normalized()))
    C.append((P[-1], (P[-1] - P[-2]).normalized())); _, a, _ = basis(C[0][1]); prev = None
    for p, d in C:
        a = (a - d * a.dot(d)).normalized(); R = ring(p, a, d.cross(a), r, n, .5)
        if prev and (p - prev[1]).length > 1e-5:
            for k in range(n): j = (k + 1) % n; A = prev[0]; sq(M, [A[k][0], A[j][0], R[j][0], R[k][0]], A[k][1] + A[j][1], uv, mat, [A[k][1], A[j][1], R[j][1], R[k][1]])
        prev = (R, p)

def socket(M, c, d, r, uv, mat=ATLAS, l=.07, n=8): turn(M, V(c) - V(d).normalized() * l / 2, d, [(r, 0), (r * 1.2, .008), (r * 1.2, l - .008), (r, l)], n, uv, mat)
def strap(M, x, y, z, r, uv, mat=ATLAS, n=8):  # 관을 감싼 띠와 벽에 박은 받침
    if far: return
    turn(M, (x, y, z - .015), (0, 0, 1), [(r, 0), (r + .006, 0), (r + .006, .03), (r, .03)], n, uv, mat)
    M.box(x - .009, x + .009, y + r * .7, 0, z - .012, z + .012, swatch(DARKC), "b"); M.box(x - .035, x + .035, -.006, 0, z - .03, z + .03, swatch(DARKC), "b")

def drain(M, x, z0, z1, foot="ground", c=ALU, r=.05):  # 옥상 빗물을 내리는 배수관. 위에 빗물받이 통, 밑에 바깥으로 꺾인 끝이 있다
    y = -.105; u = swatch(c); t = z1 - .3
    p = [(x, y, t), (x, y, z0)] if foot == "ground" else [(x, y, t), (x, y, z0 + .1), (x, .02, z0 + .1)]
    if foot == "ground": p = [(x, y, t), (x, y, z0 + .13), (x, y - .15, z0 + .06)]
    pipe(M, p, r, u, n=10)
    if foot == "ground": e = V(p[2]) - V(p[1]); turn(M, V(p[2]) - e.normalized() * .05, e, [(r, 0), (r * 1.18, .006), (r * 1.18, .056), (r * .86, .056), (r * .86, 0)], 10, u); turn(M, V(p[2]) - e.normalized() * .02, e, [(r * .9, 0), (0, 0)], 10, swatch(FAN))
    w, d, a, b = .13, .11, r * 1.1, r * 1.1; h0, h1, h2 = t - .02, t + .12, t + .27  # 빗물받이 통
    B = [(x - a, y - b, h0), (x + a, y - b, h0), (x + a, y + b, h0), (x - a, y + b, h0)]; T = [(x - w, y - d, h1), (x + w, y - d, h1), (x + w, 0, h1), (x - w, 0, h1)]; O = [(0, -1, 0), (1, 0, 0), (0, 1, 0), (-1, 0, 0)]
    for k in range(3 if False else 4): sq(M, [B[k], B[(k + 1) % 4], T[(k + 1) % 4], T[k]], V(O[k]) + V((0, 0, -.5)), u)
    M.box(x - w, x + w, y - d, 0, h1, h2, u, "bdt"); M.box(x - w - .012, x + w + .012, y - d - .012, 0, h2 - .025, h2, u, "bt"); M.flat(x - w, x + w, y - d, 0, h2 - .004, swatch(FAN))
    pipe(M, [(x, y + .02, h2 - .06), (x, y + .02, h2 + .04), (x, .03, h2 + .04)], r * .8, u, n=8, bend=1.6)
    q = z0 + 1.0
    while q < t - .3: strap(M, x, y, q, r, u, n=10); q += 1.5
    q = z0 + 1.75
    while q < t - .4: socket(M, (x, y, q), (0, 0, 1), r, u, n=10); q += 3.0

def gas(M, x, z1, floors=(), z0=0, side=1):  # 땅에서 올라와 층마다 벽으로 들어가는 노란 가스관
    y, r = -.07, .021; u = col("YEL"); pipe(M, [(x, y, z0), (x, y, z1), (x, .02, z1)], r, u, SIGN); turn(M, (x, y, z0), (0, 0, 1), [(.05, 0), (.05, .02), (r, .035)], 8, swatch(CONC))
    for z in floors:
        if z0 + .5 < z < z1 - .3:
            turn(M, (x - .034 * side, y, z), (side, 0, 0), [(0, 0), (r * 1.25, 0), (r * 1.25, .068), (r, .068)], 8, u, SIGN); socket(M, (x, y, z), (0, 0, 1), r, u, SIGN, .07); pipe(M, [(x, y, z), (x + .2 * side, y, z), (x + .2 * side, .02, z)], r * .85, u, SIGN)
    z = z0 + 1.35  # 잠금 밸브
    turn(M, (x, y, z - .05), (0, 0, 1), [(r, 0), (.034, .006), (.034, .03), (.028, .035), (.028, .065), (.034, .07), (.034, .094), (r, .1)], 8, swatch(ALU)); turn(M, (x, y - .025, z), (0, -1, 0), [(.011, 0), (.011, .03), (0, .03)], 6, swatch(ALU)); M.box(x - .012, x + .012, y - .062, y - .054, z - .015, z + .105, col("RED"), "", SIGN)
    q = z0 + .7
    while q < z1 - .2: abs(q - z) > .15 and strap(M, x, y, q, r, u, SIGN); q += 1.3
def meter(M, x, z):  # 가스 계량기. 숫자창이 있는 몸통과 위로 나온 두 관
    M.box(x, x + .3, -.23, -.05, z, z + .36, swatch(ACW), "b"); M.box(x + .015, x + .285, -.215, -.05, z + .36, z + .39, swatch(DARKC), "bd"); M.box(x + .06, x + .24, -.238, -.23, z + .2, z + .3, swatch(FRAME), "b"); M.box(x + .075, x + .225, -.24, -.238, z + .235, z + .27, swatch(FAN), "b")
    for q in (.07, .23): turn(M, (x + q, -.14, z + .39), (0, 0, 1), [(.03, 0), (.03, .03), (.02, .035)], 8, swatch(ALU))
    pipe(M, [(x + .07, -.14, z + .4), (x + .07, -.14, z + .52), (x + .07, .02, z + .52)], .018, col("YEL"), SIGN); pipe(M, [(x + .23, -.14, z + .4), (x + .23, -.14, z + .52), (x + .23, .02, z + .52)], .018, col("YEL"), SIGN); M.box(x + .05, x + .25, -.05, 0, z + .1, z + .14, swatch(DARKC), "b")

def holed(M, x0, x1, z0, z1, y, cx, cz, r, n, uv, mat=ATLAS):  # 둥근 구멍이 뚫린 네모 판. 앞은 -y다
    n = 10 if far else n
    def hit(q): c, s = math.cos(q), math.sin(q); t = min([(x1 - cx) / c if c > 1e-6 else (x0 - cx) / c if c < -1e-6 else 9, (z1 - cz) / s if s > 1e-6 else (z0 - cz) / s if s < -1e-6 else 9]); return cx + c * t, cz + s * t
    for k in range(n):
        a, b = 2 * math.pi * k / n, 2 * math.pi * (k + 1) / n; A, B = hit(a), hit(b); p = [(cx + r * math.cos(a), y, cz + r * math.sin(a)), (A[0], y, A[1])]
        if abs(A[0] - B[0]) > 1e-4 and abs(A[1] - B[1]) > 1e-4: m = (a + b) / 2; p.append((x1 if math.cos(m) > 0 else x0, y, z1 if math.sin(m) > 0 else z0))
        p += [(B[0], y, B[1]), (cx + r * math.cos(b), y, cz + r * math.sin(b))]; sq(M, p, (0, -1, 0), uv, mat)
def blades(M, cx, cz, y, r, uv, num=5, n=16, guard=FRAME):  # 우묵한 통 안의 날개와 앞 철망. y는 앞판, 통 깊이는 .07이다
    n = 10 if far else n; P = [(math.cos(2 * math.pi * k / n), math.sin(2 * math.pi * k / n)) for k in range(n)]; d = .07
    for k in range(n): a, b = P[k], P[(k + 1) % n]; sq(M, [(cx + r * a[0], y, cz + r * a[1]), (cx + r * b[0], y, cz + r * b[1]), (cx + r * b[0], y + d, cz + r * b[1]), (cx + r * a[0], y + d, cz + r * a[1])], (-a[0] - b[0], 0, -a[1] - b[1]), swatch(DARKC), ATLAS, [(-a[0], 0, -a[1]), (-b[0], 0, -b[1]), (-b[0], 0, -b[1]), (-a[0], 0, -a[1])])
    sq(M, [(cx + r * a, y + d, cz + r * b) for a, b in P], (0, -1, 0), swatch(FAN))
    for k in range(num):
        q = 2 * math.pi * k / num + .3; w = 1.9 / num; f = lambda t, e, yy: (cx + e * r * math.cos(t), y + yy, cz + e * r * math.sin(t))
        sq(M, [f(q, .22, .05), f(q - w * .25, .93, .058), f(q + w * .75, .9, .022), f(q + w, .22, .03)], (0, -1, 0), uv)
    turn(M, (cx, y + .055, cz), (0, -1, 0), [(r * .24, 0), (r * .22, .035), (0, .045)], 8, swatch(DARKC), soft=True)
    if far: return
    g = swatch(guard); t = .0045
    for e in (.42, .72, .99):
        for k in range(n): a, b = P[k], P[(k + 1) % n]; R0, R1 = e * r - t, e * r + t; sq(M, [(cx + R0 * a[0], y - .012, cz + R0 * a[1]), (cx + R0 * b[0], y - .012, cz + R0 * b[1]), (cx + R1 * b[0], y - .012, cz + R1 * b[1]), (cx + R1 * a[0], y - .012, cz + R1 * a[1])], (0, -1, 0), g)
    for k in range(8): a = P[k * n // 8]; s = V((-a[1], 0, a[0])) * t; i, o = V((cx + .2 * r * a[0], y - .01, cz + .2 * r * a[1])), V((cx + 1.03 * r * a[0], y - .01, cz + 1.03 * r * a[1])); sq(M, [i - s, i + s, o + s, o - s], (0, -1, 0), g)
def aircon(M, x, z):  # 벽 받침에 올린 실외기
    y = -.42; u = swatch(ACW); w, h, cx, cz, r = .85, .62, x + .56, z + .31, .235
    holed(M, x, x + w, z, z + h, y, cx, cz, r, 16, u); blades(M, cx, cz, y, r, swatch(ALU)); M.box(x, x + w, y, -.1, z, z + h, u, "bf"); M.box(x - .008, x + w + .008, y - .008, -.095, z + h - .03, z + h + .006, u, "b")
    for k in range(0 if far else 5): M.box(x + .06, x + .25, y - .006, y, z + .2 + k * .07, z + .222 + k * .07, swatch(DARKC), "b")
    for q in (x + .12, x + w - .15): M.box(q, q + .03, -.45, 0, z - .035, z, swatch(DARKC), "b"); M.box(q, q + .03, -.03, 0, z - .34, z - .035, swatch(DARKC), "bt"); sq(M, [(q + .03, -.4, z - .035), (q + .03, -.36, z - .035), (q + .03, -.03, z - .32), (q + .03, -.03, z - .35)], (1, 0, 0), swatch(DARKC)); sq(M, [(q, -.4, z - .035), (q, -.36, z - .035), (q, -.03, z - .32), (q, -.03, z - .35)], (-1, 0, 0), swatch(DARKC)); sq(M, [(q, -.4, z - .035), (q + .03, -.4, z - .035), (q + .03, -.03, z - .35), (q, -.03, z - .35)], (0, -1, -1), swatch(DARKC))
    far or pipe(M, [(x + w - .02, -.2, z + .12), (x + w + .07, -.2, z + .12), (x + w + .07, -.2, z + .4), (x + w + .07, .02, z + .4)], .02, col("WHITE"), SIGN, n=6)
def fan(M, x, z):  # 벽 환풍기. 스테인리스 틀에 날개가 보이고 위에 빗물막이 갓이 있다
    u = swatch(ALU); a, b, y = x - .27, x + .27, -.13; holed(M, a, b, z - .02, z + .52, y, x, z + .25, .21, 16, u); blades(M, x, z + .25, y, .21, swatch(DARKC), 6); M.box(a, b, y, 0, z - .02, z + .52, u, "bf"); M.box(a - .05, b + .05, -.02, 0, z - .07, z + .57, u, "b")
    t = z + .54; f = [(a - .02, -.3, t - .1), (b + .02, -.3, t - .1), (b + .02, 0, t + .05), (a - .02, 0, t + .05)]; sq(M, f, (0, -.3, 1), u); sq(M, [(p[0], p[1], p[2] - .012) for p in f], (0, .3, -1), swatch(DARKC)); sq(M, [f[0], f[1], (b + .02, -.3, t - .135), (a - .02, -.3, t - .135)], (0, -1, 0), u)
    for q, s in ((a - .02, -1), (b + .02, 1)): sq(M, [(q, -.3, t - .1), (q, 0, t + .05), (q, 0, t - .05), (q, -.3, t - .135)], (s, 0, 0), u)
    M.grime(x - .3, x + .3, z - 1.2, z - .07, "long", -.014)
def duct(M, x, z0, z1):  # 주방 배기 덕트. 받침에 올린 송풍기 통에서 아연 원형관이 옥상 위까지 올라간다
    u, d = swatch(ALU), swatch(CONC); y, r, X = -.3, .16, .34; M.box(x - X, x + X, -.6, -.04, z0, z0 + .5, u, "btd")
    for q in (z0, z0 + .47): M.box(x - X - .025, x + X + .025, -.625, -.015, q, q + .03, d, "b")
    for q in (-X, X - .03): M.box(x + q - .004, x + q + .034, -.606, -.57, z0 + .03, z0 + .47, d, "btd")
    M.box(x - .22, x + .22, -.602, -.6, z0 + .09, z0 + .41, swatch(FAN), "b")
    for k in range(5): q = z0 + .1 + k * .064; sq(M, [(x - .22, -.602, q + .05), (x + .22, -.602, q + .05), (x + .22, -.64, q), (x - .22, -.64, q)], (0, -1, 1), u); sq(M, [(x - .22, -.6, q + .044), (x + .22, -.6, q + .044), (x + .22, -.638, q - .003), (x - .22, -.638, q - .003)], (0, 1, -1), d)
    turn(M, (x + X, -.32, z0 + .25), (1, 0, 0), [(.11, 0), (.11, .14), (.095, .16), (0, .16)], 12, swatch(DARKC)); M.box(x + X + .03, x + X + .13, -.36, -.28, z0 + .35, z0 + .41, swatch(FRAME)); pipe(M, [(x + X + .08, -.3, z0 + .41), (x + X + .08, -.3, z0 + .6), (x + X + .08, .02, z0 + .6)], .012, swatch(FAN), n=6)
    for q in (x - .27, x + .23):
        M.box(q, q + .04, -.6, 0, z0 - .04, z0, swatch(DARKC), "b"); M.box(q, q + .04, -.04, 0, z0 - .45, z0 - .04, swatch(DARKC), "bt")
        for s in (0, .04): sq(M, [(q + s, -.52, z0 - .04), (q + s, -.47, z0 - .04), (q + s, -.04, z0 - .38), (q + s, -.04, z0 - .43)], (s - .02, 0, 0), swatch(DARKC))
        sq(M, [(q, -.52, z0 - .04), (q + .04, -.52, z0 - .04), (q + .04, -.04, z0 - .43), (q, -.04, z0 - .43)], (0, -1, -1), swatch(DARKC))
    turn(M, (x, y, z0 + .5), (0, 0, 1), [(.24, 0), (.24, .02), (r, .14)], 14, u); pipe(M, [(x, y, z0 + .63), (x, y, z1)], r, u, n=14)
    q = z0 + 1.5
    while q < z1 - .3:  # 이음 테두리와 벽 받침
        turn(M, (x, y, q - .02), (0, 0, 1), [(r, 0), (r + .025, 0), (r + .025, .018), (r + .025, .036), (r, .036)], 14, d); turn(M, (x, y, q - .32), (0, 0, 1), [(r, 0), (r + .008, 0), (r + .008, .04), (r, .04)], 14, swatch(DARKC))
        for s in (-1, 1): e = x + s * .13; M.box(e - .012, e + .012, y + .1, 0, q - .32, q - .28, swatch(DARKC), "b")
        q += 1.25
    for k in range(3): t = k * 2.094 + .5; e, f = x + .15 * math.cos(t), y + .15 * math.sin(t); M.box(e - .008, e + .008, f - .008, f + .008, z1 - .05, z1 + .14, d, "d")
    turn(M, (x, y, z1 + .12), (0, 0, 1), [(0, .012), (.27, 0), (.28, .012), (0, .15)], 14, u)

def canopy(M, x0, x1, z, dep, drop, c, mat=SIGN, fr=FRAME):  # 문 위 차양. 각관 틀에 골이 진 강판을 얹고 받침대로 버틴다. z는 벽 쪽 윗선이다
    u = col(c) if mat == SIGN else swatch(c); f = swatch(fr); zf = z - drop; at = lambda y: z + drop * y / dep; n = max(4, round((x1 - x0) / .16)); w = (x1 - x0) / n; h = .022; X = []
    for k in range(n): a = x0 + k * w; X += [(a, 0), (a + w * .55, 0), (a + w * .65, h), (a + w * .9, h)]
    X.append((x1, 0)); d = dep + .06
    for (a, p), (b, q) in zip(X, X[1:]):
        nx = -(q - p) / max(b - a, 1e-6); T = [(a, -d, at(-d) + p), (b, -d, at(-d) + q), (b, 0, z + q), (a, 0, z + p)]; sq(M, T, (nx, -.2, 1), u, mat); sq(M, [(m[0], m[1], m[2] - .006) for m in T], (-nx, .2, -1), u, mat); sq(M, [T[0], T[1], (b, -d, at(-d) + q - .006), (a, -d, at(-d) + p - .006)], (0, -1, 0), u, mat)
    def bar(p, q, t=.018): p, q = V(p), V(q); e, a, b = basis(q - p); R = [a * t + b * t, a * t - b * t, -a * t - b * t, -a * t + b * t]; [sq(M, [p + R[k], p + R[(k + 1) % 4], q + R[(k + 1) % 4], q + R[k]], R[k] + R[(k + 1) % 4], f) for k in range(4)]; sq(M, [p + g for g in R], -e, f); sq(M, [q + g for g in R], e, f)
    o = -.034; L, R = x0 + .05, x1 - .05
    for q in [L, R] + ([(L + R) / 2] if x1 - x0 > 1.2 else []): bar((q, 0, z + o), (q, -dep, zf + o))
    bar((L, -dep, zf + o), (R, -dep, zf + o)); bar((L, -dep * .5, at(-dep * .5) + o), (R, -dep * .5, at(-dep * .5) + o), .012); bar((L, -.018, z + o), (R, -.018, z + o))
    for q in (L, R): bar((q, -.012, z - .46), (q, -dep * .72, at(-dep * .72) + o), .014); M.box(q - .04, q + .04, -.01, 0, z - .53, z - .39, f, "b"); [turn(M, (q, -.01, z - j), (0, -1, 0), [(.011, 0), (.011, .008), (0, .008)], 6, swatch(ALU)) for j in (.505, .415)]
    M.box(x0 - .01, x1 + .01, -.05, 0, z + h, z + h + .012, f, "b"); M.box(x0 - .01, x1 + .01, -.012, 0, z + h + .012, z + h + .06, f, "b")  # 벽 물막이

def leaf(M, x0, x1, z0, z1, y, t, uv, mat, metal, both=False, knob=1):  # 철문 한 짝. 판판한 철판에 손잡이 쪽 세로로 접힌 줄이 둘 있다. 앞면은 y, 두께는 안쪽으로 t. knob이 1이면 손잡이가 오른쪽이다
    w = x1 - x0; at = lambda q: x1 - q * w if knob > 0 else x0 + q * w; k = at(.085); zk = z0 + .97; h, e = .011, .005
    P = [(x0, 0), (x1, 0)]
    for q in (.21, .3): c = at(q); P += [(c - h, 0), (c - h * .35, e), (c + h * .35, e), (c + h, 0)]  # 바깥으로 볼록하게 접힌 줄
    P.sort()
    for yy, s in ((y, -1),) + (((y + t, 1),) if both else ()):
        for (a, d), (b, f) in zip(P, P[1:]): sq(M, [(a, yy + s * d, z0), (b, yy + s * f, z0), (b, yy + s * f, z1), (a, yy + s * d, z1)], (-s * (f - d) / (b - a) * s, s, 0), uv, mat)
        turn(M, (k, yy, zk), (0, s, 0), [(.041, 0), (.041, .003), (.037, .008), (.02, .011), (.014, .013)], 16, *metal); turn(M, (k, yy + s * .013, zk), (0, s, 0), [(.013, 0), (.014, .014), (.021, .019), (.027, .028), (.0275, .042), (.024, .05), (.014, .054), (0, .055)], 16, *metal, soft=True); turn(M, (k, yy + s * .0675, zk), (0, s, 0), [(.009, 0), (.009, .003), (0, .003)], 10, *metal)
        turn(M, (k, yy, zk + .2), (0, s, 0), [(.027, 0), (.027, .008), (.021, .013), (.012, .013), (.011, .01), (0, .01)], 16, *metal)
    M.box(x0, x1, y, y + t, z0, z1, uv, "fb", mat)
def hinges(M, x, y, z0, z1, metal): [turn(M, (x, y, z), (0, 0, 1), [(0, 0), (.011, 0), (.011, .1), (0, .1)], 8, *metal) for z in (z0 + .18, (z0 + z1) / 2, z1 - .3)]
def jamb(M, a, b, z, dep=.05, w=.07, uv=None, mat=ATLAS, back=0.):  # 문틀. a~b가 문이 드나드는 안쪽이다
    uv = uv or swatch(FRAME); M.box(a - w, a, -dep, back, 0, z + w, uv, "bd", mat); M.box(b, b + w, -dep, back, 0, z + w, uv, "bd", mat); M.box(a, b, -dep, back, z, z + w, uv, "blr", mat)
def door(M, x, z, c, roof="GBLUE"):  # 뒷골목 집의 닫힌 철문과 차양
    X, Y, dx, dy, Z = M.T; M.at(X, Y, dx, dy, Z + z); jamb(M, x - .42, x + .42, 2.02, .06, .06); leaf(M, x - .415, x + .415, .03, 2.015, -.035, .035, col(c), SIGN, (swatch(ALU), ATLAS)); hinges(M, x - .425, -.062, .03, 2.0, (swatch(ALU), ATLAS)); M.box(x - .42, x + .42, -.09, 0, 0, .03, swatch(CONC), "bd")
    canopy(M, x - .68, x + .68, 2.42, .72, .2, roof); M.at(X, Y, dx, dy, Z)
def unit(M, x0, x1, y0, y1, z0, z1, cx):  # 바닥이나 틈에 놓인 실외기
    u = swatch(ACW); cz = (z0 + z1) / 2; r = (z1 - z0) * .39; holed(M, x0, x1, z0, z1, y0, cx, cz, r, 16, u); blades(M, cx, cz, y0, r, swatch(ALU)); M.box(x0, x1, y0, y1, z0, z1, u, "f")
def pot(M, x, y, r, h, c, z=0):  # 위가 벌어지고 테두리가 도톰한 화분. 안에 흙이 있다
    turn(M, (x, y, z), (0, 0, 1), [(r * .72, 0), (r * .95, h - .04), (r * 1.07, h - .04), (r * 1.07, h), (r * .92, h), (r * .9, h - .025)], 8 if far else 14, swatch(c)); turn(M, (x, y, z), (0, 0, 1), [(r * .9, h - .025), (0, h - .025)], 8 if far else 14, swatch(BROWN))
def plant(M, x, y, z, r, h, flower=None):  # 잎 뭉치 그림을 여러 장 겹친 풀. 둥근 덩어리처럼 빛을 받는다
    g = random.Random(int(x * 971) + int(z * 577) + int(r * 7919)); c = V((x, y, z + h * .5)); D = V((r, r, h * .5))
    for k in range(6 if far else 13):
        a = k * 2.4; u = -.55 + 1.4 * ((k * .618) % 1); q = math.sqrt(max(0, 1 - u * u)); n = V((q * math.cos(a), q * math.sin(a), u)); p = c + V([n[i] * D[i] * .5 for i in range(3)]); f = (n + V([g.uniform(-.5, .5) for _ in range(3)])).normalized(); _, e, w = basis(f); s = r * g.uniform(.62, .85); o = (n + V((0, 0, .5))).normalized()
        M.quad([tuple(p + e * (i * s) + w * (j * s)) for i, j in ((-1, -1), (1, -1), (1, 1), (-1, 1))], [(0, 0), (1, 0), (1, 1), (0, 1)], LEAF, [o] * 4)
    for k in range(0 if far or not flower else 7):
        a = k * 2.4 + .7; u = .15 + .8 * ((k * .618) % 1); q = math.sqrt(1 - u * u); n = V((q * math.cos(a), q * math.sin(a), u)); p = c + V([n[i] * D[i] * .92 for i in range(3)]); _, e, w = basis(n); s = g.uniform(.024, .034)
        for j in range(5): t = j * 1.2566; m = p + (e * math.cos(t) + w * math.sin(t)) * s * .62; sq(M, [m + (e * math.cos(i * 1.2566) + w * math.sin(i * 1.2566)) * s * .55 for i in range(5)], n, col(flower), SIGN)
        sq(M, [p + n * .004 + (e * math.cos(i * 1.2566) + w * math.sin(i * 1.2566)) * s * .36 for i in range(5)], n, col("YEL" if flower != "YEL" else "ORG"), SIGN)
def lpg(M, x, y):  # 가스통. 어깨가 둥글고 위에 손잡이 테와 밸브가 있다
    n = 14; turn(M, (x, y, 0), (0, 0, 1), [(.135, 0), (.135, .05), (.155, .07), (.155, .8), (.147, .87), (.12, .92), (.07, .95), (0, .955)], n, col("GREY"), SIGN); turn(M, (x, y, .94), (0, 0, 1), [(.1, 0), (.1, .15), (.09, .15), (.09, 0)], n, col("GREY"), SIGN)
    turn(M, (x, y, .95), (0, 0, 1), [(.022, 0), (.022, .07), (.034, .07), (.034, .1), (0, .1)], 8, swatch(ALU)); turn(M, (x, y, .42), (0, 0, 1), [(.155, 0), (.1575, .002), (.1575, .16), (.155, .162)], n, col("WHITE"), SIGN)
def pail(M, x, y, r, h, c):  # 뚜껑 덮인 둥근 통
    turn(M, (x, y, 0), (0, 0, 1), [(r * .8, 0), (r * .97, h), (r * 1.06, h), (r * 1.06, h + .035), (r * .9, h + .06), (0, h + .075)], 16, col(c), SIGN); pipe(M, [(x - .07, y, h + .06), (x - .07, y, h + .12), (x + .07, y, h + .12), (x + .07, y, h + .06)], .011, col(c), SIGN)
