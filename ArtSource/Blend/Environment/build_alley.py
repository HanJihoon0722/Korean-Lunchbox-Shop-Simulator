# 가게 옆 골목의 콘크리트 바닥, 전봇대등, 대형 쓰레기통(뚜껑 따로), 쓰레기봉투와 벽돌을 만드는 블렌더 스크립트. 앞은 -Y, 바닥 가운데가 원점이다. 골목 바닥만 유니티 (x, z)를 그대로 (x, y)로 쓴다
import bpy, bmesh, math, random
R = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"
B = {"__name__": "street"}
for _n in ("build_street.py", "build_street_props.py"): _p = R + "ArtSource/Blend/Environment/" + _n; exec(compile(open(_p, encoding="utf-8").read(), _p, "exec"), B)
material, glyphs, LAMP = B["material"], B["glyphs"], B["LAMP"]
class Mesh(B["Mesh"]):  # 따로 적지 않으면 0번 재질을 쓴다
    def quad(self, p, uv, mat=0): super().quad(p, uv, mat)
    def box(self, *a, mat=0): super().box(*a, mat=mat)
P = lambda x0, y0, x1, y1: [(x0 / 1024, 1 - y1 / 1024), (x1 / 1024, 1 - y1 / 1024), (x1 / 1024, 1 - y0 / 1024), (x0 / 1024, 1 - y0 / 1024)]
sw = lambda i: P(768 + i % 4 * 64 + 12, 256 + i // 4 * 64 + 12, 768 + i % 4 * 64 + 52, 256 + i // 4 * 64 + 52)
ORANGE, RUBBER, LETTER, INSIDE, STEEL, GRASS1, GRASS2, DARK = map(sw, range(8)); CARD = P(772, 388, 892, 508); CONC = P(900, 388, 1020, 508)
def green(x, z): return ((8 + 496 * (x / 1.4 + .5)) / 1024, 1 - (8 + 496 * (1 - z / 1.1)) / 1024)  # 몸통은 정면에서 그림을 비춘다
def ring(hx, hy, r, z, k=3):  # 모서리가 둥근 네모. 앞 왼쪽부터 반시계
    return [(sx * (hx - r) + r * math.cos(a), sy * (hy - r) + r * math.sin(a), z) for sx, sy, b in ((-1, -1, math.pi), (1, -1, 1.5 * math.pi), (1, 1, 0), (-1, 1, .5 * math.pi)) for a in (b + math.pi / 2 * i / k for i in range(k + 1))]
def loft(M, secs, uv, cap0=None, cap1=None):
    rs = [ring(*s) for s in secs]; n = len(rs[0])
    for a, b in zip(rs, rs[1:]):
        for i in range(n):
            q = [a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]]; M.quad(q, [uv(p) for p in q])
    if cap0: M.quad(rs[0][::-1], [cap0(p) for p in rs[0][::-1]])
    if cap1: M.quad(rs[-1], [cap1(p) for p in rs[-1]])
def turned(M, pts, c, yaw, tilt=0, pitch=0):  # c를 축으로 기울이고 돌린다
    o = []
    for x, y, z in pts:
        y, z = y * math.cos(tilt) - z * math.sin(tilt), y * math.sin(tilt) + z * math.cos(tilt); x, z = x * math.cos(pitch) + z * math.sin(pitch), z * math.cos(pitch) - x * math.sin(pitch)
        o.append((x * math.cos(yaw) - y * math.sin(yaw) + c[0], x * math.sin(yaw) + y * math.cos(yaw) + c[1], z + c[2]))
    return o
def block(M, w, d, h, c, uv, yaw=0, tilt=0, pitch=0):
    F = Mesh(); F.box(-w / 2, w / 2, -d / 2, d / 2, 0, h, uv); v = turned(M, F.v, c, yaw, tilt, pitch); lo = min(p[2] for p in v) - c[2]; v = [(x, y, z - lo) for x, y, z in v]
    for f in F.f: M.quad([v[i] for i in f], uv)
def cyl(M, a, b, r, n, uv, ends=True):  # X축 방향 원기둥
    (x0, y, z), x1 = a, b; q = [(y + r * math.cos(t * 2 * math.pi / n), z + r * math.sin(t * 2 * math.pi / n)) for t in range(n)]
    for i in range(n): (a0, b0), (a1, b1) = q[i], q[(i + 1) % n]; M.quad([(x0, a0, b0), (x1, a0, b0), (x1, a1, b1), (x0, a1, b1)][::-1], uv)
    if ends: M.quad([(x1, s, t) for s, t in q], (uv * 9)[:n]); M.quad([(x0, s, t) for s, t in q][::-1], (uv * 9)[:n])
def bag(M, x, y, z, r, h, seed, black=False, yaw=0, lean=0):  # 묶은 비닐봉투
    g = random.Random(seed); n, X = 16, 512 if black else 0; prof = [(.55, 0), (.86, .06), (1.0, .24), (.97, .42), (.8, .6), (.5, .75), (.2, .85), (.1, .9), (.17, .96), (.25, 1.05)]; ph = [g.uniform(0, 6.28) for _ in range(5)]; u0 = g.uniform(0, .4); rs = []
    for i, (a, t) in enumerate(prof):
        k = max(0, (i - 2) / 7); o = []
        for j in range(n):
            w = j * 2 * math.pi / n; b = a * r * (1 + .09 * math.sin(2 * w + ph[0]) + .06 * math.sin(3 * w + ph[1] + t * 3) + .1 * k * math.sin(8 * w + ph[2]) + g.uniform(-.045, .045)); o.append((b * math.cos(w), b * math.sin(w), t * h + (g.uniform(-.012, .012) if 0 < i < 8 else 0)))
        rs.append(turned(M, o, (0, 0, 0), yaw, lean * (0 if i < 2 else 1) * .6))
    uv = lambda i, j: ((X + 10 + 492 * ((u0 + j / n * .6))) / 1024, 1 - (522 + 480 * (1 - prof[i][1] / 1.1)) / 1024)
    rs = [[(a + x, b + y, max(0, c) + z) for a, b, c in q] for q in rs]
    for i in range(len(rs) - 1):
        for j in range(n): J = (j + 1) % n; M.quad([rs[i][j], rs[i][J], rs[i + 1][J], rs[i + 1][j]], [uv(i, j), uv(i, j + 1), uv(i + 1, j + 1), uv(i + 1, j)])
    M.quad(rs[-1], [uv(9, j) for j in range(n)]); M.quad(rs[0][::-1], [uv(0, j) for j in range(n)])

def dumpster(mats, sc):
    M = Mesh(); G = lambda p: green(p[0] if abs(p[0]) < .5 else p[0] + (p[1] * .4 if p[0] < 0 else -p[1] * .4) - math.copysign(.12, p[0]), p[2]); k = lambda z: (z - .24) / .76; hx, hy = lambda z: .56 + .08 * k(z), lambda z: .31 + .055 * k(z); D = lambda p: INSIDE[0]
    loft(M, [(.53, .28, .06, .19), (.56, .31, .07, .24), (hx(.62), hy(.62), .08, .62), (.64, .365, .08, 1.0), (.68, .4, .07, 1.0), (.685, .405, .07, 1.07), (.625, .345, .06, 1.07)], G, cap0=G); loft(M, [(.625, .345, .06, 1.07), (.58, .31, .06, .5)], G)
    M.quad(ring(.58, .31, .06, .5), (INSIDE * 4)[:16]); [bag(M, x, y, .5, .23, .42, s, b, s) for x, y, s, b in ((-.3, .02, 31, False), (.27, 0, 32, True))]
    for s in (-1, 1):  # 앞뒤 테 밑의 지지대와 세로 골
        for i in range(8):
            x = -.56 + i * .16; y = lambda z: s * (hy(z) - .004); a, b = x - .008, x + .008; o = s * .392; T = [(y(1.0), 1.0), (o, 1.0), (y(.93), .93)]
            for X, f in ((a, s), (b, -s)): q = [(X, *t) for t in T]; M.quad(q if f > 0 else q[::-1], [G(p) for p in q])
            q = [(a, *T[2]), (b, *T[2]), (b, *T[1]), (a, *T[1])]; M.quad(q if s < 0 else q[::-1], [G(p) for p in q])
        for x in (-.33, .33):
            y = lambda z, t=.012: s * (hy(z) + t); a, b = x - .02, x + .02; q = [(a, y(.27), .27), (b, y(.27), .27), (b, y(.92), .92), (a, y(.92), .92)]; M.quad(q if s < 0 else q[::-1], [G(p) for p in q])
            for X, f in ((a, 1), (b, -1)): q = [(X, y(.27), .27), (X, y(.92), .92), (X, y(.92, -.01), .92), (X, y(.27, -.01), .27)]; M.quad(q if f * s < 0 else q[::-1], [G(p) for p in q])
            q = [(a, y(.92), .92), (b, y(.92), .92), (b, y(.92, -.01), .93), (a, y(.92, -.01), .93)]; M.quad(q if s < 0 else q[::-1], [G(p) for p in q])
    for s in (-1, 1): cyl(M, (min(s * .622, s * .72), 0, .9), max(s * .622, s * .72), .045, 12, RUBBER); cyl(M, (min(s * .7, s * .735), 0, .9), max(s * .7, s * .735), .075, 14, RUBBER)
    for sx in (-1, 1):  # 바퀴와 주황 받침
        for sy in (-1, 1):
            x, y = sx * .42, sy * .2; M.box(x - .06, x + .06, y - .05, y + .05, .178, .195, ORANGE); M.box(x - .038, x - .028, y - .03, y + .03, .07, .18, ORANGE, "t"); M.box(x + .028, x + .038, y - .03, y + .03, .07, .18, ORANGE, "t"); cyl(M, (x - .022, y, .085), x + .022, .085, 16, RUBBER); cyl(M, (x - .045, y, .085), x + .045, .018, 8, STEEL)
    v, f = glyphs("일 반 쓰 레 기", "JUA", 0); X, Y = [p[0] for p in v], [p[1] for p in v]; t = .56 / (max(X) - min(X)); cx, cy = (max(X) + min(X)) / 2, (max(Y) + min(Y)) / 2
    for idx, nz in f:
        q = [((v[i][0] - cx) * t, -hy(.8 + (v[i][1] - cy) * t) - .003, .8 + (v[i][1] - cy) * t) for i in idx]; M.quad(q if nz > 0 else q[::-1], (LETTER * 9)[:len(q)])
    return smooth(M.build("SM_Env_Dumpster", mats, sc))
def dumpster_lid(mats, sc):  # 원점이 뒤쪽 경첩이고 바닥에서 1.075m에 단다
    M = Mesh(); L = lambda p: ((520 + 496 * (p[0] / 1.4 + .5)) / 1024, 1 - (8 + 236 * ((p[1] + .82) / .86 + p[2] * .5) * .9) / 1024); off = lambda s: s
    F = Mesh(); loft(F, [(.69, .41, .07, 0), (.692, .412, .07, .03), (.67, .39, .07, .042), (.64, .36, .07, .05), (.61, .33, .07, .09), (.585, .305, .06, .1)], lambda p: L((p[0], p[1] - .405, p[2])), cap0=lambda p: green(p[0] * .9, .12 + (p[1] + .4) * .3), cap1=lambda p: L((p[0], p[1] - .405, p[2])))
    for x in (-.3, .3): F.box(x - .2, x + .2, -.22, .22, .099, .112, [L((x + a, b - .405, .1)) for a, b in ((-.2, -.22), (.2, -.22), (.2, .22), (-.2, .22))], "d")
    F.box(-.26, .26, -.45, -.4, .004, .024, [L((0, -.8, 0))] * 4, "b"); M.v = [(x, y - .405, z) for x, y, z in F.v]; M.f, M.u, M.m = F.f, F.u, F.m
    for x in (-.45, .45): cyl(M, (x - .06, .012, .012), x + .06, .02, 8, RUBBER)
    return smooth(M.build("SM_Env_Dumpster_Lid", mats, sc))
def brickv(M, x, y, z, yaw, tilt=0, part=1.0, k=0, pitch=0): u = 518 + k * 47 % 120; block(M, .19 * part, .09, .057, (x, y, z), P(u, 262 + k * 31 % 150, u + 120 * part, 262 + k * 31 % 150 + 90), yaw, tilt, pitch)
def clutter(mats, sc):  # 쓰레기통 자리를 원점으로 둔 둘레의 물건. 벽은 y .45다
    M = Mesh()
    for a in ((1.02, .1, 0, .25, .46, 1, False, .3, .1), (1.45, .16, 0, .24, .42, 2, False, 1.9, -.1), (1.2, -.24, 0, .19, .33, 3, True, .9, .12), (1.24, .2, .3, .2, .36, 4, False, 2.6, .25), (-1.0, .14, 0, .23, .42, 5, True, .2, 0)): bag(M, *a)
    for i, (w, h, y, t) in enumerate(((.62, .74, .36, .17), (.5, .6, .315, .2), (.56, .46, .27, .24))): block(M, w, .012, h, (-1.52 + i * .05, y, 0), CARD, 0, -t)  # 접어 세운 상자
    brickv(M, 1.86, .3, 0, .2, k=1); brickv(M, 1.9, .29, .057, -.25, k=2); brickv(M, 1.98, .02, 0, 1.1, k=3); brickv(M, -.86, -.42, 0, .7, k=4); brickv(M, -2.3, .2, 0, -.5, part=.55, k=5); brickv(M, 2.75, .28, 0, 1.4, k=6)
    return smooth(M.build("SM_Env_AlleyClutter", mats, sc))
def lamppost(mats, sc):  # 콘크리트 전봇대등. 등은 -Y로 뻗는다
    M = Mesh(); n = 14; hs = [0, .9, 1.8, 2.7, 3.6, 4.5, 5.4, 6.3, 7.2]; r = lambda h: .155 - .006 * h; c = [(math.cos(i * 2 * math.pi / n), math.sin(i * 2 * math.pi / n)) for i in range(n + 1)]; u = lambda i, t: ((900 + 120 * abs(i / n * 2 - 1)) / 1024, 1 - (508 - 120 * t) / 1024)
    for j, (a, b) in enumerate(zip(hs, hs[1:])):
        for i in range(n): p, q = c[i], c[i + 1]; s = j % 2; M.quad([(p[0] * r(a), p[1] * r(a), a), (q[0] * r(a), q[1] * r(a), a), (q[0] * r(b), q[1] * r(b), b), (p[0] * r(b), p[1] * r(b), b)], [u(i, s), u(i + 1, s), u(i + 1, 1 - s), u(i, 1 - s)])
    M.quad([(p[0] * r(7.2), p[1] * r(7.2), 7.2) for p in c[:n]], (CONC * 4)[:n])
    for z in (4.72, 5.08, 2.35, 2.75):  # 쇠띠
        for i in range(n): p, q = c[i], c[i + 1]; k = r(z) + .006; M.quad([(p[0] * k, p[1] * k, z), (q[0] * k, q[1] * k, z), (q[0] * k, q[1] * k, z + .04), (p[0] * k, p[1] * k, z + .04)], STEEL)
    pts = [(0, -.12, 4.74), (0, -.3, 4.86), (0, -.6, 5.02), (0, -.95, 5.1)]
    for a, b in zip(pts, pts[1:]):
        for i in range(8): w = [(math.cos(t * math.pi / 4) * .025, math.sin(t * math.pi / 4) * .025) for t in (i, i + 1)]; M.quad([(w[1][0], a[1], a[2] + w[1][1]), (w[0][0], a[1], a[2] + w[0][1]), (w[0][0], b[1], b[2] + w[0][1]), (w[1][0], b[1], b[2] + w[1][1])][::-1], STEEL)
    M.box(-.012, .012, -.62, -.12, 5.09, 5.115, STEEL); M.box(-.1, .1, -1.42, -.92, 5.075, 5.15, DARK, "d"); M.box(-.07, .07, -1.36, -.98, 5.15, 5.18, DARK, "d"); M.quad([(-.1, -.92, 5.075), (.1, -.92, 5.075), (.1, -1.42, 5.075), (-.1, -1.42, 5.075)], LAMP, 1)
    M.box(-.11, .11, -.22, -.13, 2.3, 2.8, STEEL, "b"); M.box(-.085, .085, -.226, -.22, 2.5, 2.74, DARK, "b"); M.box(-.02, .02, -.17, -.13, 2.8, 4.72, DARK, "bd")  # 계량기함과 전선관
    return smooth(M.build("SM_Env_AlleyLamp", mats, sc))
def floor(mats, sc):  # 0 바닥 그림, 1 소품 그림(벽 밑 잡초), 2 이음매에 번진 시멘트와 흙
    M = Mesh(); g = random.Random(9); fu = lambda x, z: ((x + 4.5) / 3.42, (z + 8.75) / 16.85)
    # 바닥 한 장이 벽 밑까지 이어진다. 뒷마당 앞에서만 1.2cm 단차를 따라 완만하게 올라가 초록 바닥 끝을 덮는다
    zs = [-8.75, -8.6] + [-8.5 + 5.45 * i / 60 for i in range(61)] + [-2.8, -2.5, 8.1]; up = {-1.6: 0, -1.45: .15, -1.3: .55, -1.17: .92, -1.1: 1}; xs = [-4.5] + list(up); wob = 0; rows = []
    for z in zs:
        t = max(0, min(1, (z + 8.75) / .25, (-2.5 - z) / .55)); wob = max(-.045, min(.045, wob * .7 + g.uniform(-.025, .025))); rows.append([(x + (wob if x == -1.1 else 0), z, -.012 + .0145 * up.get(x, 0) * t) for x in xs])
    for a, b in zip(rows, rows[1:]):
        for j in range(len(xs) - 1): q = [a[j], a[j + 1], b[j + 1], b[j]]; M.quad(q, [fu(*c[:2]) for c in q], 0)
    g = random.Random(4)  # 유니티의 재질 칸은 면이 처음 나온 순서를 따른다. 바닥, 잡초, 번진 자국 순서로 만든다
    for x, y in ((-4.44, 7.2), (-4.4, 5.1), (-4.43, 1.2), (-4.4, -.9), (-1.32, 6.4), (-1.3, 3.3), (-1.33, .6), (-1.3, -2.2), (-4.42, -7.6), (-3.95, .4), (-4.42, -1.9), (-4.3, -8.6)):
        for _ in range(g.randint(13, 20)):
            t, l, h, X, Y = g.uniform(0, 6.28), g.uniform(.03, .1), g.uniform(.1, .2), x + g.uniform(-.02, .03), y + g.uniform(-.035, .035); c, s = math.cos(t), math.sin(t); w = .007; u = g.choice((GRASS1, GRASS2)); q = [(X - s * w, Y + c * w, -.012), (X + s * w, Y - c * w, -.012), (X + c * l * .4 + s * w * .7, Y + s * l * .4 - c * w * .7, h * .6), (X + c * l, Y + s * l, h), (X + c * l * .4 - s * w * .7, Y + s * l * .4 + c * w * .7, h * .6)]
            M.quad(q, (u * 2)[:5], 1); M.quad(q[::-1], (u * 2)[:5], 1)
    P3 = [(-1.75, .0025, .1), (-1.6, .0025, .21), (-1.45, .0028, .33), (-1.3, .003, .44), (-1.17, .003, .54), (-1.0, .0035, .67), (-.6, .0035, .98)]  # 번진 자국. 그림 비율(3.34 x 1.3m)을 그대로 쓴다
    H = [-.012 + .0145 * up.get(x, 1 if x > -1.1 else 0) + e for x, e, v in P3]
    for i in range(20):
        z0, z1 = -8.5 + 5.45 * i / 20, -8.5 + 5.45 * (i + 1) / 20
        for (x0, _, v0), (x1, _, v1), h0, h1 in zip(P3, P3[1:], H, H[1:]): M.quad([(x0, z0, h0), (x1, z0, h1), (x1, z1, h1), (x0, z1, h0)], [((z + 6.22) / 3.34, v) for z, v in ((z0, v0), (z0, v1), (z1, v1), (z1, v0))], 2)
    x = -4.5
    while x < -1.17:  # 보행로와 만나는 경계석
        w = min(g.uniform(.5, .62), -1.16 - x); w = -1.16 - x if -1.16 - x - w < .2 else w; a, b, c, d, t = x + .004, x + w - .004, 8.045 + g.uniform(-.006, .006), 8.2, -.006 + g.uniform(-.002, .002); u0, v0 = x, 8.0; q = lambda *p: [fu(u0 + (X - x), v0 + (Y - 8.0)) for X, Y, Z in p]
        O, I = [(a, c, -.02), (b, c, -.02), (b, d, -.02), (a, d, -.02)], [(a + .009, c + .009, t), (b - .009, c + .009, t), (b - .009, d - .009, t), (a + .009, d - .009, t)]
        M.quad(I, q(*I), 0); [M.quad([O[k], O[(k + 1) % 4], I[(k + 1) % 4], I[k]], q(O[k], O[(k + 1) % 4], I[(k + 1) % 4], I[k]), 0) for k in range(4)]; x += w
    M.flat(-4.5, -1.16, 7.62, 8.92, -.0025, [(0, 0), (1, 0), (1, 1), (0, 1)], 2)
    return M.build("SM_Env_AlleyFloor", mats, sc)
def tuft(M, x, y, g, z=0):  # 틈에서 난 잡초 한 포기
    for _ in range(g.randint(11, 18)):
        t, l, h, X, Y = g.uniform(0, 6.28), g.uniform(.03, .1), g.uniform(.09, .22), x + g.uniform(-.03, .03), y + g.uniform(-.03, .03); c, s = math.cos(t), math.sin(t); w = .007; u = g.choice((GRASS1, GRASS2)); q = [(X - s * w, Y + c * w, z), (X + s * w, Y - c * w, z), (X + c * l * .4 + s * w * .7, Y + s * l * .4 - c * w * .7, z + h * .6), (X + c * l, Y + s * l, z + h), (X + c * l * .4 - s * w * .7, Y + s * l * .4 + c * w * .7, z + h * .6)]
        M.quad(q, (u * 2)[:5], 1); M.quad(q[::-1], (u * 2)[:5], 1)
def lane(mats, sc):  # 뒷마당 담 너머 길. 옆 골목 바닥 그림을 1.2배로 눕혀 쓴다. 판마다 기울기가 다르고 벽돌집 쪽에 덮개 있는 배수로가 지난다. 0 바닥 그림, 1 소품 그림
    M = Mesh(); g = random.Random(31); L = 16.85 * 1.2; fu = lambda x, y: ((y + 10.27) / (3.42 * 1.2), (x + 11) / L); y0, y1 = -10.27, -8.58
    joints = sorted(-11 + ((z + 8.75) / 16.85 + k) * L for z in (6.1, 3.6, .9, -1.5, -4.1, -6.6) for k in (-1, 0, 1)); cut = [-13] + [j for j in joints if -12.8 < j < 15.8] + [16]; ys = [y0 + (y1 - y0) * k / 6 for k in range(7)]
    for a, b in zip(cut, cut[1:]):  # 그림의 이음매마다 판을 나눠 조금씩 다르게 가라앉힌다
        n = max(2, round((b - a) / .3)); lift, tx, ty = g.uniform(0, .016), g.uniform(-.012, .012), g.uniform(-.012, .004); R = []
        for i in range(n + 1): x = a + (b - a) * i / n; R.append([(x, y, .014 + lift + tx * (i / n - .5) + ty * (1 - j / 6) + (g.uniform(-.004, .004) if 0 < i < n else -.006)) for j, y in enumerate(ys)])
        for p, q in zip(R, R[1:]):
            for j in range(6): c = [p[j], q[j], q[j + 1], p[j + 1]]; M.quad(c, [fu(*v[:2]) for v in c])
        for r, s in ((R[0], -1), (R[-1], 1)):  # 판 옆면
            for j in range(6): c = [r[j], r[j + 1], (*r[j + 1][:2], -.03), (*r[j][:2], -.03)]; M.quad(c if s < 0 else c[::-1], [fu(*v[:2]) for v in (c if s < 0 else c[::-1])])
        for p, q in zip(R, R[1:]): c = [(*p[0][:2], -.03), (*q[0][:2], -.03), q[0], p[0]]; M.quad(c, [fu(*v[:2]) for v in c])
    for (x0, x1, z0, z1) in ((6.2, 7.5, -8.58, -1.9), (6.2, 11.0, -1.9, 8.09)): c = [(x0, z0, .004), (x1, z0, .004), (x1, z1, .004), (x0, z1, .004)]; M.quad(c, [((v[0] - 6.2) / 3.42, (v[1] + 8.75) / 16.85) for v in c])
    M.box(-13, 16, -10.6, -10.55, -.06, .02, CONC, "fd", mat=1); M.box(-13, 16, -10.31, -10.27, -.06, .012, CONC, "d", mat=1); M.quad([(-13, -10.55, -.05), (16, -10.55, -.05), (16, -10.31, -.05), (-13, -10.31, -.05)], RUBBER, 1); x = -13; k = 0
    while x < 15.6:  # 배수로 덮개. 콘크리트 뚜껑 사이에 가끔 쇠 그레이팅이 있고, 깨져 비어 있는 곳도 있다
        k += 1; w = .5; h = g.uniform(.008, .022); a, b = x + .006, x + w - .006; r = g.random()
        if k % 6 == 0:
            for q in range(9): M.box(a + q * .058, a + q * .058 + .012, -10.55, -10.31, h - .03, h, STEEL, "d", mat=1)
            for y in (-10.55, -10.44, -10.325): M.box(a, b, y, y + .014, h - .03, h - .002, STEEL, "d", mat=1)
        elif r > .06:
            s = g.uniform(-.006, .006); T = [(a, -10.548, h - s), (b, -10.548, h + s), (b, -10.312, h + s), (a, -10.312, h - s)]; M.quad(T, CONC, 1); [M.quad([(*p[:2], -.03), (*q[:2], -.03), q, p], CONC, 1) for p, q in zip(T, T[1:] + T[:1])]
            for q in (a + .1, b - .15): M.box(q, q + .05, -10.5, -10.36, h - .01, h + .004, RUBBER, "d", mat=1)
        x += w
    for x, y in [(g.uniform(-9, 12), -8.63) for _ in range(9)] + [(g.uniform(-9, 12), -10.29) for _ in range(12)] + [(j, g.uniform(-10.1, -8.8)) for j in cut[2:-1:2]] + [(6.24 + g.uniform(0, .05), g.uniform(-8, -2.5)) for _ in range(6)]: tuft(M, x, y, g, .008)
    for i, (x, y) in enumerate(((-3.6, -8.85), (-3.42, -8.92), (1.9, -8.8), (4.9, -9.0), (8.4, -8.9))): brickv(M, x, y, .02, g.uniform(0, 3), part=g.choice((1, .55)), k=i + 2)
    return M.build("SM_Env_BackLaneFloor", mats, sc)
def smooth(o, deg=38):  # 붙은 점을 합치고 꺾인 모서리만 날카롭게 둔다
    b = bmesh.new(); b.from_mesh(o.data); bmesh.ops.remove_doubles(b, verts=b.verts, dist=.0004); bmesh.ops.dissolve_degenerate(b, edges=b.edges, dist=.0002)
    for f in b.faces: f.smooth = True
    for e in b.edges: e.smooth = len(e.link_faces) == 2 and e.calc_face_angle(0) < math.radians(deg)
    b.to_mesh(o.data); b.free(); return o
def main():
    sc = bpy.data.scenes.get("골목") or bpy.data.scenes.new("골목"); bpy.context.window.scene = sc
    for o in list(sc.collection.objects): me = o.data; bpy.data.objects.remove(o); bpy.data.meshes.remove(me)
    pr = material("M_Env_AlleyProps", "T_Env_AlleyProps_BC.png", "T_Env_AlleyProps_N.png"); fl = material("M_Env_AlleyFloor", "T_Env_AlleyFloor_BC.png", "T_Env_AlleyFloor_N.png"); at = material("M_Env_StreetAtlas", "T_Env_StreetAtlas_BC.png")
    return sc, [dumpster([pr], sc), dumpster_lid([pr], sc), clutter([pr], sc), lamppost([pr, at], sc), floor([fl, pr, material("M_Env_AlleyEdge", "T_Env_AlleyEdge_BC.png", alpha=True)], sc), lane([fl, pr], sc)]
