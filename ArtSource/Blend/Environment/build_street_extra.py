# 거리의 쓰레기봉투, 맨홀, 볼링핀 간판, 화단의 풀과 나무를 만드는 블렌더 스크립트. 바닥 가운데가 원점이고, 화단 풀은 유니티 (x, z)를 그대로 쓴다
import bpy, math, os, random, sys
from mathutils import Matrix, Vector as V, noise
V_ = V
HERE = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/ArtSource/Blend/Environment/"; HERE in sys.path or sys.path.insert(0, HERE)
import build_street as S
def smooth(name, v, f, uv, mat, mi=None):  # 점을 나눠 쓰는 매끈한 모델
    me = bpy.data.meshes.new(name); me.from_pydata(v, [], f); l = me.uv_layers.new(name="UVMap"); l.data.foreach_set("uv", [c for q in uv for p in q for c in p]); me.materials.append(mat); me.shade_smooth(); me.validate(); ob = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(ob); return ob
def lathe(rings, n, u0, u1, v):  # (점 만드는 함수, v) 고리들을 잇는다
    P, F, U = [], [], []
    for r in rings: P += [tuple(r(k)) for k in range(n)]
    for i in range(len(rings) - 1):
        for k in range(n): e = (k + 1) % n; F.append((i * n + k, i * n + e, (i + 1) * n + e, (i + 1) * n + k)); a, b = u0 + (u1 - u0) * k / n, u0 + (u1 - u0) * (k + 1) / n; U.append([(a, v[i]), (b, v[i]), (b, v[i + 1]), (a, v[i + 1])])
    F.append(tuple(range(n))[::-1]); U.append([(u0 + (u1 - u0) * (.5 + .2 * math.cos(k * 6.283 / n)), .25 + .2 * math.sin(k * 6.283 / n)) for k in range(n)][::-1]); return P, F, U
def bag(name, blue, h, r, seed, mat, lie=0.0, fat=1.0, n=26):  # 목을 묶은 비닐봉투. lie만큼 눕히고 바닥에 닿은 쪽은 눌려 퍼진다
    g = random.Random(seed); O = V((g.random() * 90, g.random() * 90, seed)); prof = [(0, .5), (.015, .8), (.06, .97), (.15, 1.04), (.27, 1.06), (.4, 1.02), (.52, .97), (.62, .88), (.7, .74), (.765, .55), (.81, .33), (.84, .17), (.86, .13), (.885, .17), (.925, .3), (.965, .4), (1.0, .46)]
    R = Matrix.Rotation(lie, 3, "X"); pts = []
    for t, q in prof:
        ring = []
        for k in range(n):
            a = k * 2 * math.pi / n; d = V((math.cos(a), math.sin(a), 0)); s = V((d.x * 1.3, d.y * 1.3, t * 2.6)) + O; body = max(0, 1 - max(0, t - .6) / .22); lump = .20 * noise.noise(s * 1.15) + .13 * noise.noise(s * 2.6) + .05 * noise.noise(s * 5.5)
            w = q * r * (1 + lump * body * 1.25 + (.22 * math.sin(a * 5 + seed) + .15 * math.sin(a * 8)) * max(0, t - .84) * 5); z = t * h + (.05 * math.sin(a * 3 + seed) + .03 * math.sin(a * 7)) * max(0, t - .9) * 8 * h * .4; bend = .10 * h * math.sin(seed * 2.1) * t * t
            ring.append(R @ V((d.x * w * fat + bend, d.y * w, z)))
        pts.append(ring)
    low = min(p.z for q in pts for p in q); sink = r * (.16 + .34 * min(1, lie)); cx = sum(p.x for p in pts[5]) / n; cy = sum(p.y for p in pts[5]) / n
    for q in pts:
        for p in q:
            p.z -= low + sink
            if p.z < 0: e = -p.z; p.x += (p.x - cx) * e * .9; p.y += (p.y - cy) * e * .9; p.z = .004
            if lie > .6: p.z *= .84
    a, b = (.504, .996) if blue else (.004, .496); P, F, U = lathe([lambda k, q=q: q[k] for q in pts], n, a, b, [.01 + .985 * t for t, _ in prof]); F.append(tuple((len(prof) - 1) * n + k for k in range(n))); U.append([((a + b) / 2 + .03 * math.cos(k * 6.283 / n), .93 + .05 * math.sin(k * 6.283 / n)) for k in range(n)])
    return smooth(name, P, F, U, mat)
def pin(mat):  # 볼링장 간판으로 세운 큰 볼링핀. 핀 3.2m를 2.3m 기둥에 올렸다
    H, z0, n = 3.2, 2.3, 32; k = H / 15; A = [(0, 1.015), (.06, 1.1), (.75, 1.414), (2.25, 1.953), (3.375, 2.257), (4.5, 2.383), (5.875, 2.28), (7.25, 1.85), (8.0, 1.5), (8.625, 1.235), (9.375, .985), (10, .9), (10.875, .935), (11.75, 1.047), (12.6, 1.2), (13.4, 1.274), (14.0, 1.19), (14.5, .92), (14.82, .55), (14.97, .2), (15, .02)]
    P, F, U = lathe([lambda e, z=z, r=r: (r * k * math.cos(e * 6.28319 / n), r * k * math.sin(e * 6.28319 / n), z0 + z * k) for z, r in A], n, .002, .935, [z / 15 * .99 + .005 for z, _ in A])
    def add(rings, m, cap):  # 기둥과 받침. 모서리가 살게 점을 따로 쓴다
        for (r0, a), (r1, b) in zip(rings, rings[1:]):
            s = len(P); P.extend([(r * math.cos(e * 6.28319 / m + .785), r * math.sin(e * 6.28319 / m + .785), z) for r, z in ((r0, a), (r1, b)) for e in range(m)])
            for e in range(m): q = (e + 1) % m; F.append((s + e, s + q, s + m + q, s + m + e)); x = lambda i: .945 + .05 * i / m; U.append([(x(e), a / 3), (x(e + 1), a / 3), (x(e + 1), b / 3 + .03), (x(e), b / 3 + .03)])
    add([(.09, .2), (.09, z0 + .02)], 16, 0); add([(.24, .2), (.24, .225), (.09, .225)], 20, 0); add([(.2, z0 - .03), (.22, z0 - .03), (.22, z0 + .01)], 20, 0); add([(.5, 0), (.5, .18), (.46, .2), (0.001, .2)], 4, 0); ob = smooth("SM_Env_BowlingPin", P, F, U, mat); ob.data.set_sharp_from_angle(angle=math.radians(50)); return ob
def powerbox(mat):  # 길가 배전함. 앞(-y)에 문 두 짝, 뒤(+y)에 통풍구와 전단지
    M = S.Mesh(); q = lambda x, y, w, h: [((x + 1) / 1024, 1 - (y + h - 1) / 1024), ((x + w - 1) / 1024, 1 - (y + h - 1) / 1024), ((x + w - 1) / 1024, 1 - (y + 1) / 1024), ((x + 1) / 1024, 1 - (y + 1) / 1024)]
    W, D, z0, z1 = .6, .26, .1, 1.35; side, top, conc, iron, plain = q(0, 540, 231, 484), q(240, 540, 504, 231), q(240, 780, 504, 230), q(770, 790, 120, 120), q(8, 128, 10, 300); B = lambda *a: M.box(*a[:6], a[6], a[7] if len(a) > 7 else "", 0)
    B(-W - .06, W + .06, -D - .07, D + .07, -.02, z0 - .02, conc, "d"); B(-W - .01, W + .01, -D - .01, D + .01, z0 - .02, z0 + .02, iron, "d"); B(-W, W, -D, D, z0, z1, side, "fbtd"); M.face(-W, W, z0, z1, -D, plain, 0); M.quad([(W, D, z0), (-W, D, z0), (-W, D, z1), (W, D, z1)], q(508, 0, 504, 533), 0)
    for s in (0, 1): a, b = (-W + .006, -.005) if not s else (.005, W - .006); M.face(a, b, z0 + .03, z1 - .01, -D - .014, q(s * 252, 0, 252, 533), 0); [M.quad(p, plain, 0) for p in ([(a, -D, z0 + .03), (a, -D - .014, z0 + .03), (a, -D - .014, z1 - .01), (a, -D, z1 - .01)], [(b, -D - .014, z0 + .03), (b, -D, z0 + .03), (b, -D, z1 - .01), (b, -D - .014, z1 - .01)])]
    for s in (-1, 1):
        for z in (.32, .72, 1.12): x = s * (W - .004); B(x - .014, x + .014, -D - .024, -D - .004, z - .05, z + .05, iron, "b")  # 경첩
    B(.03, .062, -D - .022, -D - .014, .66, .84, iron, "b"); B(.036, .056, -D - .043, -D - .022, .685, .7, iron, "fb"); B(.036, .056, -D - .043, -D - .022, .8, .815, iron, "fb"); B(.0345, .0575, -D - .056, -D - .042, .683, .817, iron); B(-.05, .03, -D - .024, -D - .014, .6, .625, iron, "b"); B(-.03, .012, -D - .034, -D - .014, .545, .605, iron, "b")  # 손잡이와 자물쇠
    e = .035; x, y = W + e, D + e; P = [(-x, -y), (x, -y), (x, y), (-x, y)]  # 가운데가 살짝 솟은 지붕
    for i in range(4): a, b = P[i], P[(i + 1) % 4]; M.quad([(*a, z1 - .005), (*b, z1 - .005), (*b, z1 + .03), (*a, z1 + .03)], q(244, 744, 490, 14), 0)
    r = W - .12; M.quad([(-x, -y, z1 + .03), (x, -y, z1 + .03), (r, 0, z1 + .07), (-r, 0, z1 + .07)], top, 0); M.quad([(x, y, z1 + .03), (-x, y, z1 + .03), (-r, 0, z1 + .07), (r, 0, z1 + .07)], top, 0); M.quad([(x, -y, z1 + .03), (x, y, z1 + .03), (r, 0, z1 + .07)], top, 0); M.quad([(-x, y, z1 + .03), (-x, -y, z1 + .03), (-r, 0, z1 + .07)], top, 0); M.quad([(-x, y, z1 - .005), (x, y, z1 - .005), (x, -y, z1 - .005), (-x, -y, z1 - .005)], iron, 0)
    for z in (1.0, .4): B(W, W + .02, D - .17, D - .09, z - .012, z + .012, iron, "l")  # 옆의 전선관
    M.tube(W + .045, D - .13, 0, 1.12, .024, .024, 10, iron, 0); B(W, W + .075, D - .165, D - .095, 1.1, 1.17, iron, "l"); return M.build("SM_Env_PowerBox", [mat], bpy.context.scene)
def booth(mat):  # 오래된 구두수선 부스. 앞이 -y다. 왼쪽은 안이 보이는 미닫이문, 오른쪽은 가격표와 구두 선반이다
    import _shoe_booth_texture as T; M = S.Mesh(); g = random.Random(12); W, D, Z0, Z1 = .95, .55, .14, 2.3
    def u(k, a=0, b=0, c=1, d=1): x, y, w, h = T.RECT[k]; x, y, w, h = x + 2, y + 2, w - 4, h - 4; return [((x + w * p) / T.N, 1 - (y + h * (1 - q)) / T.N) for p, q in ((a, b), (c, b), (c, d), (a, d))]  # a~d는 왼쪽 아래가 0인 비율
    Q = lambda p, k, *r: M.quad(p, u(k, *r), 0); B = lambda x0, x1, y0, y1, z0, z1, k, skip="": M.box(x0, x1, y0, y1, z0, z1, u(k, .1, .1, .9, .9) if k in T.PAL or k in ("wood", "rust", "rubber") else u(k), skip, 0)
    def turn(s, cx, cz, deg):  # s번째 점부터 앞에서 볼 때 기울인다
        a = math.radians(deg); M.v[s:] = [(cx + (x - cx) * math.cos(a) - (z - cz) * math.sin(a), y, cz + (x - cx) * math.sin(a) + (z - cz) * math.cos(a)) for x, y, z in M.v[s:]]
    wx = lambda x: (x + W) / (2 * W); wz = lambda z: (z - Z0) / (Z1 - Z0); F = lambda x0, x1, z0, z1: Q([(x0, -D, z0), (x1, -D, z0), (x1, -D, z1), (x0, -D, z1)], "wall", wx(x0), wz(z0), wx(x1), wz(z1))
    B(-W - .08, W + .08, -D - .05, D + .08, -.02, .1, "conc", "d"); B(-W - .02, W + .02, -D - .02, D + .02, .1, Z0, "rust", "d")
    a, b, c, d = -.84, .12, .24, 2.02; F(-W, a, Z0, Z1); F(b, W, Z0, Z1); F(a, b, Z0, c); F(a, b, d, Z1)  # 앞벽. 문 자리는 비운다
    Q([(-W, D, Z0), (-W, -D, Z0), (-W, -D, Z1), (-W, D, Z1)], "left"); Q([(W, -D, Z0), (W, D, Z0), (W, D, Z1), (W, -D, Z1)], "right"); Q([(W, D, Z0), (-W, D, Z0), (-W, D, Z1), (W, D, Z1)], "wall")
    r = -D + .34; Q([(a, r, c), (b, r, c), (b, r, d), (a, r, d)], "inside"); Q([(a, -D, c), (a, r, c), (a, r, d), (a, -D, d)], "wood"); Q([(b, r, c), (b, -D, c), (b, -D, d), (b, r, d)], "wood"); Q([(a, r, d), (b, r, d), (b, -D, d), (a, -D, d)], "wood"); Q([(a, -D, c), (b, -D, c), (b, r, c), (a, r, c)], "wood")
    t = .035; B(a - t, b + t, -D - .03, -D, d, d + t, "alu", "b"); B(a - t, b + t, -D - .05, -D, c - t, c, "alu", "b"); B(a - t, a, -D - .03, -D, c, d, "alu", "btd"); B(b, b + t, -D - .03, -D, c, d, "alu", "btd")
    for x0, x1, y in ((a, a + .5, -D + .03),):  # 반쯤 열어 둔 미닫이문
        Q([(x0 + .03, y, c), (x1 - .03, y, c), (x1 - .03, y, d), (x0 + .03, y, d)], "door"); [B(p, p + .03, y - .012, y + .02, c, d, "alu", "td") for p in (x0, x1 - .03)]; B(x0 + .03, x1 - .03, y - .012, y, c + .5, c + .54, "alu", "blr"); B(x1 - .025, x1 - .008, y - .03, y - .012, 1.0, 1.16, "rust", "b")
    M.tube(-.1, -D + .2, 1.97, d, .012, .012, 6, u("black"), 0, False); M.tube(-.1, -D + .2, 1.88, 1.97, .035, .02, 8, u("glow", .3, .3, .6, .6), 0); M.quad([(-.1 + .035 * math.cos(-i * math.pi / 4), -D + .2 + .035 * math.sin(-i * math.pi / 4), 1.88) for i in range(8)], u("glow") * 2, 0)  # 알전구
    s = len(M.v); B(.26, .8, -D - .03, -D - .004, .58, 1.96, "wood", "fb"); Q([(.26, -D - .03, .58), (.8, -D - .03, .58), (.8, -D - .03, 1.96), (.26, -D - .03, 1.96)], "price"); turn(s, .53, 1.9, -.6)  # 살짝 삐뚤어진 가격표
    # 물결 철판 지붕. 뒤로 낮다
    n, x0, x1, y0, y1 = 44, -W - .11, W + .11, -D - .2, D + .15; w = lambda i: .016 * math.sin(i * math.pi / 2); top = lambda y: 2.4 - (y - y0) * .06; P = [(x0 + (x1 - x0) * i / n, w(i)) for i in range(n + 1)]
    for i in range(n):
        (p, q), (e, h) = P[i], P[i + 1]; m, o = i / n, (i + 1) / n; M.quad([(p, y0, top(y0) + q), (e, y0, top(y0) + h), (e, y1, top(y1) + h), (p, y1, top(y1) + q)], u("roof", m, 0, o, 1), 0)
        for y, f in ((y0, 1), (y1, 0)): z = top(y); k = [(p, y, z - .035), (e, y, z - .035), (e, y, z + h), (p, y, z + q)]; M.quad(k if f else [k[1], k[0], k[3], k[2]], u("rust", .2, .2, .4, .4), 0)
    for x, f in ((x0, 1), (x1, 0)): k = [(x, y1, top(y1) - .035), (x, y0, top(y0) - .035), (x, y0, top(y0)), (x, y1, top(y1))]; M.quad(k if f else [k[1], k[0], k[3], k[2]], u("rust"), 0)
    Q([(x0, y1, top(y1) - .035), (x1, y1, top(y1) - .035), (x1, y0, top(y0) - .035), (x0, y0, top(y0) - .035)], "rust"); B(-W + .02, W - .02, -D + .01, -D + .05, Z1 - .01, Z1 + .045, "wood", "td"); B(-W + .02, W - .02, D - .05, D - .01, Z1 - .01, Z1 + .0, "wood", "td")
    # 간판. 왼쪽이 조금 처졌다
    s = len(M.v); y = y0 + .03; z = 2.47; Q([(-.85, y, z), (.85, y, z), (.85, y, z + .5), (-.85, y, z + .5)], "sign"); B(-.85, .85, y, y + .1, z, z + .5, "rust", "f"); t = .03; B(-.85 - t, .85 + t, y - .02, y + .03, z + .5, z + .5 + t, "rust"); B(-.85 - t, .85 + t, y - .02, y + .03, z - t, z, "rust"); B(-.85 - t, -.85, y - .02, y + .03, z, z + .5, "rust", "td"); B(.85, .85 + t, y - .02, y + .03, z, z + .5, "rust", "td"); turn(s, .85, z, .35)
    for x in (-.6, .6): B(x - .015, x + .015, y + .101, y + .131, 2.36, z + .36, "rust", "d")
    # 천 차양
    n, L = 17, .36; ax0, ax1 = -.93, .93; X = lambda i: ax0 + (ax1 - ax0) * i / n; sag = lambda i, j: .05 * math.sin(math.pi * j / 3) * (.6 + .4 * math.sin(i * 1.3)) + .03 * math.sin(math.pi * i / n) * j / 3; A = lambda i, j: (X(i), -D - .012 - L * j / 3, 2.24 - .17 * j / 3 - sag(i, j)); V = lambda i, j: (i / n, 1 - j / 3 * .7)
    for i in range(n):
        for j in range(3):
            k = [A(i, j + 1), A(i + 1, j + 1), A(i + 1, j), A(i, j)]; uv = u("awning", V(i, j + 1)[0], V(i, j + 1)[1], V(i + 1, j)[0], V(i, j)[1]); M.quad(k, uv, 0); M.quad([(x, y, z - .006) for x, y, z in k[::-1]], [uv[q] for q in (3, 2, 1, 0)], 0)
        p, q = A(i, 3), A(i + 1, 3); h = .1 + g.uniform(-.006, .006); e = .018 * math.sin(i * 2.1); m = ((p[0] + q[0]) / 2 + .004, p[1] - e, (p[2] + q[2]) / 2 - h); k = [(p[0], p[1] - e * .6, p[2] - h * .6), m, (q[0], q[1] - e * .6, q[2] - h * .6), q, p]; a_, b_ = i / n, (i + 1) / n; uv = [u("awning", a_, .12, b_, .3)[0], u("awning", a_, .02, b_, .3)[0], u("awning", a_, .12, b_, .3)[1], u("awning", a_, .12, b_, .3)[2], u("awning", a_, .12, b_, .3)[3]]; M.quad(k, uv, 0); M.quad([(x, y + .006, z) for x, y, z in k[::-1]], uv[::-1], 0)
    def rod(p, q, r, k, n=6):  # 두 점을 잇는 막대
        p, q = V3(p), V3(q); d = (q - p).normalized(); e = d.orthogonal().normalized(); f = d.cross(e); C = [e * math.cos(i * 2 * math.pi / n) + f * math.sin(i * 2 * math.pi / n) for i in range(n)]
        for i in range(n): a, b = C[i] * r, C[(i + 1) % n] * r; M.quad([tuple(p + a), tuple(p + b), tuple(q + b), tuple(q + a)], u(k, .2, .2, .8, .8), 0, [tuple(C[i]), tuple(C[(i + 1) % n]), tuple(C[(i + 1) % n]), tuple(C[i])])
    V3 = V_; yy = -D - .012 - L; [rod((x, -D + .002, 1.78), (x, yy + .01, 2.03), .008, "rust") for x in (ax0 + .01, ax1 - .01)]; rod((ax0, yy + .012, 2.045), (ax1, yy + .012, 2.045), .009, "rust")
    # 연통. 왼벽에서 나와 위로 꺾인다
    px_, py_ = -W - .2, .2; rod((-W + .01, py_, 1.72), (px_, py_, 1.72), .048, "zinc", 12); rod((px_, py_, 1.675), (px_, py_, 2.95), .05, "zinc", 12); [rod((px_, py_, z), (px_, py_, z + .025), .055, "rust", 12) for z in (1.68, 2.3, 2.9)]; M.tube(px_, py_, 3.0, 3.08, .1, .004, 12, u("rust", .2, .2, .8, .8), 0); M.quad([(px_ + .1 * math.cos(i * math.pi / 6), py_ - .1 * math.sin(i * math.pi / 6), 3.0) for i in range(12)], (u("rust") * 3), 0); [rod((px_ + e, py_, 2.94), (px_ + e, py_, 3.004), .005, "rust", 4) for e in (-.036, .036)]; B(-W - .012, -W, py_ - .1, py_ + .1, 1.62, 1.82, "plate", "r")
    # 왼벽의 전단. 벽 바깥쪽을 본다
    def side(y0, y1, z0, z1, k, t, edge): B(-W - t, -W, y0, y1, z0, z1, edge, "lr"); Q([(-W - t, y1, z0), (-W - t, y0, z0), (-W - t, y0, z1), (-W - t, y1, z1)], k)
    side(-.48, -.14, 1.18, 1.62, "flyer", .006, "tan")
    # 선반과 구두
    def shoe(x, y, z, yaw, k, h=1.0, s=1.0):
        SEC = [(0, .05, .075), (.03, .064, .088), (.085, .06, .082), (.14, .074, .064), (.195, .09, .056), (.245, .086, .05), (.275, .056, .034)]; c_, s_ = math.cos(yaw), math.sin(yaw); O = lambda a, b, c: (x + (a * c_ - b * s_) * s, y + (a * s_ + b * c_) * s, z + c * s); R_ = []
        for l, w, t in SEC: t = t * (h if l < .1 else 1 + (h - 1) * .25); R_.append([O(-w * .46, .13 - l, 0), O(-w * .5, .13 - l, t * .5), O(-w * .24, .13 - l, t), O(w * .24, .13 - l, t), O(w * .5, .13 - l, t * .5), O(w * .46, .13 - l, 0)])
        for i in range(6):
            for j in range(5): M.quad([R_[i][j], R_[i + 1][j], R_[i + 1][j + 1], R_[i][j + 1]], u("dark" if j == 2 and i < 2 else k, .2, .2, .8, .8), 0)
        M.quad(R_[0], (u(k) * 2)[:6], 0); M.quad(R_[6][::-1], (u(k) * 2)[:6], 0)
    rx0, rx1, ry0, ry1 = .2, .9, -D - .25, -D - .04
    for x in (rx0, rx1 - .025):
        for y in (ry0, ry1 - .025): B(x, x + .025, y, y + .025, 0, .5, "rust", "d")
    for z in (.12, .3, .48): B(rx0 + .003, rx1 - .003, ry0 + .003, ry1 - .003, z, z + .016, "wood")
    for z, ks in ((.136, ("black", "brown", "navy")), (.316, ("wine", "black", "tan")), (.496, ("brown", "white", "black"))):
        for i, k in enumerate(ks): x = rx0 + .13 + i * .22 + g.uniform(-.012, .012); h = 1.9 if (k, z) in (("brown", .496), ("black", .136)) and z > .4 else 1.0; [shoe(x + e, -D - .145, z, g.uniform(-.14, .14), k, h, .74) for e in (-.04, .04)]
    # 손님용 플라스틱 의자와 슬리퍼, 문 앞 발판
    sx, sy = -.66, -D - .22; M.tube(sx, sy, .02, .3, .13, .1, 12, u("stool", .1, .1, .9, .9), 0, False); M.tube(sx, sy, .3, .325, .125, .12, 12, u("stool", .1, .1, .9, .9), 0); M.quad([(sx + .125 * math.cos(-i * math.pi / 6), sy + .125 * math.sin(-i * math.pi / 6), .3) for i in range(12)], u("stool") * 3, 0); B(-.47, .06, -D - .27, -D - .07, 0, .012, "rubber", "d")
    for x, r in ((-.3, .1), (-.18, -.25)): shoe(x, -D - .17, .012, r, "green", .6, .85)
    M.v = [(x, y, max(z, -.02)) for x, y, z in M.v]; return M.build("SM_Env_ShoeBooth", [mat], bpy.context.scene)
def manhole(mat):  # 콘크리트 판에 박힌 둥근 맨홀. 도로 위 1cm
    s, z = .45, .01; P = [(-s, -s, z), (s, -s, z), (s, s, z), (-s, s, z)]; e = .02; P += [(a + math.copysign(e, a), b + math.copysign(e, b), -.004) for a, b, _ in P[:4]]; F = [(0, 1, 2, 3)] + [(4 + i, 4 + (i + 1) % 4, (i + 1) % 4, i) for i in range(4)]; u = [(0, 0), (1, 0), (1, 1), (0, 1)]
    ob = smooth("SM_Env_Manhole", P, F, [u] + [[(.01, .01), (.99, .01), (.99, .02), (.01, .02)]] * 4, mat); ob.data.shade_flat(); return ob
def cell(i): x, y = i % 2 * .5, (1 - i // 2) * .5; e = .004; return [(x + e, y + e), (x + .5 - e, y + e), (x + .5 - e, y + .5 - e), (x + e, y + .5 - e)]
def bush(M, g, x, y, z, r, h, kind, n=17):  # 둥글게 다듬지 않은 낮은 나무
    c = V((x, y, z + h * .46)); D = V((r, r, h * .54)); o = g.uniform(0, 6)
    for k in range(n):
        a = o + k * 2.4; u = -.5 + 1.42 * ((k * .618) % 1); q = math.sqrt(max(0, 1 - u * u)); d = V((q * math.cos(a), q * math.sin(a), u)); p = c + V([d[i] * D[i] * .58 for i in range(3)]); f = (d + V([g.uniform(-.45, .45) for _ in range(3)])).normalized(); e = f.orthogonal().normalized(); t = g.uniform(0, 6.28); e, w = e * math.cos(t) + f.cross(e) * math.sin(t), f.cross(e) * math.cos(t) - e * math.sin(t); s = r * g.uniform(.6, .85); m = (d + V((0, 0, .55))).normalized()
        M.quad([tuple(p + e * (i * s) + w * (j * s)) for i, j in ((-1, -1), (1, -1), (1, 1), (-1, 1))], cell(1 if kind and k % 3 else 0), 0, [tuple(m)] * 4)
def tuft(M, g, x, y, z, w, h, c):
    o = g.uniform(0, 3)
    for k in range(2): a = o + k * 1.57 + g.uniform(-.3, .3); d = (math.cos(a) * w / 2, math.sin(a) * w / 2); M.quad([(x - d[0], y - d[1], z), (x + d[0], y + d[1], z), (x + d[0], y + d[1], z + h), (x - d[0], y - d[1], z + h)], cell(c), 0, [(0, 0, 1)] * 4)
def plants(mat):  # 화단 풀. 카메라 밖은 그리지 않게 가운데 길, 왼쪽 길, 오른쪽 길로 나눈다
    out = []; B = S.beds(); g = random.Random(77)
    for name, sel in (("Main", lambda b: b[4] in "FB"), ("Left", lambda b: b[4] in "LR" and b[0] < -11), ("Right", lambda b: b[4] in "LR" and b[0] > -11)):
        M = S.Mesh()
        for b in filter(sel, B):
            x0, x1, y0, y1 = b[:4]; along = x1 - x0 > y1 - y0; L = max(x1 - x0, y1 - y0); W = min(x1 - x0, y1 - y0); P = lambda s, t: (x0 + s, y0 + t) if along else (x0 + t, y0 + s); s = .34; run = g.random() < .4
            while s < L - .3:
                r = g.uniform(.27, .4) * (W / .7) ** .5; h = g.uniform(.45, .78)
                if g.random() < .82: bush(M, g, *P(s, W / 2 + g.uniform(-.06, .06)), -.03, r, h, run)
                else: [tuft(M, g, *P(s + g.uniform(-.25, .25), g.uniform(.14, W - .14)), -.04, g.uniform(.34, .5), g.uniform(.22, .4), g.choice((2, 3))) for _ in range(4)]
                s += r * g.uniform(1.25, 1.9); run = not run if g.random() < .22 else run
            for _ in range(int(L * 2.6)): t = g.choice((.13, W - .13)) + g.uniform(-.03, .03); tuft(M, g, *P(g.uniform(.15, L - .15), t), -.035, g.uniform(.2, .36), g.uniform(.1, .26), g.choice((2, 2, 3)))
        out.append(M.build("SM_Env_Beds" + name, [mat], bpy.context.scene))
    return out
def export(ob):
    bpy.ops.object.select_all(action="DESELECT"); ob.select_set(True); bpy.context.view_layer.objects.active = ob
    bpy.ops.export_scene.fbx(filepath=S.ART + ob.name + ".fbx", use_selection=True, apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS", axis_forward="-Z", axis_up="Y", bake_space_transform=True, mesh_smooth_type="FACE", use_triangles=True, add_leaf_bones=False, path_mode="STRIP", object_types={"MESH"})
if __name__ == "__main__":
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.context.scene.name = "거리 덧붙임"; tr = S.material("M_Env_Trash", "T_Env_Trash_BC.png", "T_Env_Trash_N.png")
    obs = [bag("SM_Env_TrashBagA", 0, .86, .215, 3, tr), bag("SM_Env_TrashBagB", 0, .62, .25, 8, tr, fat=1.08), bag("SM_Env_TrashBagC", 0, .78, .23, 5, tr, lie=1.38), bag("SM_Env_TrashBlueA", 1, .74, .24, 4, tr, lie=1.3), bag("SM_Env_TrashBlueB", 1, .52, .21, 11, tr, lie=.35, fat=1.1), bag("SM_Env_TrashBlueC", 1, .56, .18, 14, tr, lie=1.45),
           manhole(S.material("M_Env_Manhole", "T_Env_Manhole_BC.png", "T_Env_Manhole_N.png")), pin(S.material("M_Env_BowlingPin", "T_Env_Pin_BC.png")), powerbox(S.material("M_Env_PowerBox", "T_Env_PowerBox_BC.png", "T_Env_PowerBox_N.png")), booth(S.material("M_Env_ShoeBooth", "T_Env_ShoeBooth_BC.png", "T_Env_ShoeBooth_N.png"))] + plants(S.material("M_Env_Shrub", "T_Env_Shrub_BC.png", alpha=True))
    for o in obs: export(o); print("NEW", o.name, sum(len(p.vertices) - 2 for p in o.data.polygons), [round(d, 2) for d in o.dimensions], "min z %.3f" % min(v.co.z for v in o.data.vertices))
    for i, o in enumerate(obs[:10]): o.location = (i * 1.2, -4, 0)
    bpy.ops.wm.save_as_mainfile(filepath=HERE + "SM_Env_StreetExtra.blend")
