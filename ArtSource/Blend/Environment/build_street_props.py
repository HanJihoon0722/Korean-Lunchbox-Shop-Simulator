# 거리의 가로수, 전봇대, 전선, 가로등과 지나가는 차를 만드는 블렌더 스크립트. 앞은 -Y, 바닥 가운데가 원점이다
import bpy, math, random
R = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"
B = {"__name__": "street"}; _p = R + "ArtSource/Blend/Environment/build_street.py"; exec(compile(open(_p, encoding="utf-8").read(), _p, "exec"), B)
Mesh, swatch, px, material, window = B["Mesh"], B["swatch"], B["px"], B["material"], B["window"]
CONC, DARKC, ALU, FRAME, CREAM, STONE, AW1, AW2, AW3, AW4, ACW, ROOF, TANKY, TANKB, YEL, WHITE, CURB, BROWN, FAN, RED = range(20)
LAMP = px(1562 - 1536 + 40, 1024 + 18, 1562 - 1536 + 80, 1024 + 23)  # 발광하는 형광등 칸
GLASS = px(3 * 256 + 150, 1720, 3 * 256 + 240, 1860); TAIL = px(1000, 140, 1012, 240)

def tube(M, pts, rad, n, sw, mat=1, cap=False):  # 점들을 잇는 관
    rings = []
    for i, p in enumerate(pts):
        a, b = pts[max(0, i - 1)], pts[min(len(pts) - 1, i + 1)]; t = [b[k] - a[k] for k in range(3)]; l = math.sqrt(sum(q * q for q in t)); t = [q / l for q in t]
        up = (0, 0, 1) if abs(t[2]) < 0.9 else (0, 1, 0); s = [t[1] * up[2] - t[2] * up[1], t[2] * up[0] - t[0] * up[2], t[0] * up[1] - t[1] * up[0]]; l = math.sqrt(sum(q * q for q in s)); s = [q / l for q in s]
        u = [s[1] * t[2] - s[2] * t[1], s[2] * t[0] - s[0] * t[2], s[0] * t[1] - s[1] * t[0]]; r = rad[i] if isinstance(rad, (list, tuple)) else rad
        rings.append([tuple(p[k] + r * (math.cos(q * 2 * math.pi / n) * s[k] + math.sin(q * 2 * math.pi / n) * u[k]) for k in range(3)) for q in range(n)])
    for i in range(len(pts) - 1):
        c = sw(i) if callable(sw) else sw
        for q in range(n): M.quad([rings[i][(q + 1) % n], rings[i][q], rings[i + 1][q], rings[i + 1][(q + 1) % n]], swatch(c), mat)
    if cap: M.quad(rings[-1][::-1], swatch(sw(len(pts) - 2) if callable(sw) else sw) * 4, mat)

def limb(M, ctrl, rad, n, steps, seed, foot=0, mat=2):  # 둥글고 매끈한 나무 줄기. 점 사이를 곡선으로 잇고, 굵기를 울퉁불퉁하게 하고, foot만큼 밑동을 뿌리처럼 벌린다
    from mathutils import Vector as V; g = random.Random(seed); P = [V(p) for p in ctrl]; E = [P[0] * 2 - P[1]] + P + [P[-1] * 2 - P[-2]]; C = []
    for i in range(len(P) - 1):
        a, b, c, d = E[i:i + 4]; k = steps if i or not foot else steps + 3
        for j in range(k): t = j / k; t = t ** 1.7 if foot and i == 0 else t; C.append((.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3), rad[i] + (rad[i + 1] - rad[i]) * t))
    C.append((P[-1], rad[-1])); w = [g.uniform(0, 6.283) for _ in range(5)]; R, D, L = [], [], [0]; s = None
    for i, (p, r) in enumerate(C):
        t = (C[min(i + 1, len(C) - 1)][0] - C[max(i - 1, 0)][0]).normalized(); s = (V((1, 0, 0)) if s is None else s); s = (s - t * s.dot(t)).normalized(); u = t.cross(s); ring = []; f = foot * math.exp(-max(p.z, 0) / .16)
        if i: L.append(L[-1] + (p - C[i - 1][0]).length)
        for q in range(n):
            a = q * 2 * math.pi / n; k = 1 + .05 * math.sin(2 * a + w[0] + L[i] * 1.1) + .035 * math.sin(3 * a + w[1] - L[i] * 1.7) + f * (1 + .45 * math.sin(5 * a + w[2]) + .2 * math.sin(3 * a + w[3])); ring.append(p + (s * math.cos(a) + u * math.sin(a)) * r * k)
        R.append(ring)
    for i in range(len(R)): j, k = min(i + 1, len(R) - 1), max(i - 1, 0); D.append([(R[i][(q + 1) % n] - R[i][q - 1]).cross(R[j][q] - R[k][q]).normalized() for q in range(n)])
    m = max(1, round(rad[0] * 6)); S = 2 * math.pi * rad[0] / m
    for i in range(len(R) - 1):
        for q in range(n): e = (q + 1) % n; M.quad([tuple(R[i][q]), tuple(R[i][e]), tuple(R[i + 1][e]), tuple(R[i + 1][q])], [(q * m / n, L[i] / S), ((q + 1) * m / n, L[i] / S), ((q + 1) * m / n, L[i + 1] / S), (q * m / n, L[i + 1] / S)], mat, [tuple(v) for v in (D[i][q], D[i][e], D[i + 1][e], D[i + 1][q])])

def tree(name, seed, atlas, leaf, bark, sc):
    M, rng = Mesh(), random.Random(seed); bend = [rng.uniform(-.12, .12) for _ in range(4)]
    M.box(-.6, .6, -.6, .6, -.05, .02, CURB, "d"); M.box(-.5, .5, -.5, .5, 0, .03, BROWN, "d")
    trunk = [(0, 0, 0), (bend[0], bend[1], 1.6), (bend[0] + bend[2], bend[1] + bend[3], 3.4), (bend[0], bend[1], 5.2)]; limb(M, [(0, 0, -.02)] + trunk[1:], [.165, .13, .105, .045], 14, 4, seed, .5)
    for k in range(5):
        a = k * 1.26 + rng.random(); z = 3.1 + k * .25; limb(M, [(bend[0], bend[1], z - .12), (.28 * math.cos(a) + bend[0] * .6, .28 * math.sin(a) + bend[1] * .6, z + .2), (.74 * math.cos(a), .74 * math.sin(a), z + .8), (1.3 * math.cos(a), 1.3 * math.sin(a), z + 1.6)], [.078, .06, .043, .018], 8, 3, seed * 10 + k)
    C = (0, 0, 5.6); cards = []
    for k in range(170):
        while True:
            p = [rng.uniform(-1, 1) for _ in range(3)]; l = math.sqrt(sum(q * q for q in p))
            if .35 < l < 1: break
        rad = rng.uniform(.62, .95); p = [p[i] / l * rad for i in range(3)]; c = (p[0] * 1.75, p[1] * 1.75, C[2] + p[2] * 1.75 + (.12 if p[2] > 0 else 0)); s = rng.uniform(.55, .85)
        n = [p[i] / rad + rng.uniform(-.7, .7) for i in range(3)]; l = math.sqrt(sum(q * q for q in n)); n = [q / l for q in n]; h = (0, 0, 1) if abs(n[2]) < .9 else (1, 0, 0)
        a = [h[1] * n[2] - h[2] * n[1], h[2] * n[0] - h[0] * n[2], h[0] * n[1] - h[1] * n[0]]; l = math.sqrt(sum(q * q for q in a)); a = [q / l for q in a]; b = [n[1] * a[2] - n[2] * a[1], n[2] * a[0] - n[0] * a[2], n[0] * a[1] - n[1] * a[0]]
        M.quad([tuple(c[i] + s * (x * a[i] + y * b[i]) for i in range(3)) for x, y in ((-1, -1), (1, -1), (1, 1), (-1, 1))], [(0, 0), (1, 0), (1, 1), (0, 1)], 0)
    M.tail = (2,)  # 거리 프리팹이 단색, 잎 순서를 기억하므로 껍질을 마지막 칸에 둔다
    ob = M.build(name, [leaf, atlas, bark], sc); me = ob.data; N = []
    for f in me.polygons:  # 잎은 둥근 덩어리처럼 빛을 받게 가운데에서 바깥으로 노멀을 준다
        for v in f.vertices:
            if M.m[f.index] == 0: q = [me.vertices[v].co[i] - C[i] for i in range(3)]; q[2] += .5; l = math.sqrt(sum(x * x for x in q)); N.append([x / l for x in q])
            else: q = M.n[f.index]; N.append(q[list(f.vertices).index(v)] if q else tuple(f.normal))
    me.normals_split_custom_set(N); return ob

def pole(atlas, sc):
    M = Mesh(); hs = [0, .3, .5, .7, .9, 1.1, 1.3, 1.5, 4, 7, 10]
    tube(M, [(0, 0, h) for h in hs], [.17 - .006 * h for h in hs], 10, lambda i: CONC if i in (0, 7, 8, 9) else (YEL if i % 2 else FAN), cap=True)
    for z in (9.25, 8.55):  # 가로대와 애자
        M.box(-.05, .05, -.95, .95, z, z + .09, ALU)
        for y in (-.85, 0, .85) if z > 9 else (-.85, .85): tube(M, [(0, y, z + .09), (0, y, z + .16), (0, y, z + .25)], [.045, .055, .03], 6, CREAM, cap=True)
    tube(M, [(.42, 0, 6.9), (.42, 0, 7.0), (.42, 0, 7.75), (.42, 0, 7.85)], [.2, .25, .25, .18], 10, ALU, cap=True); M.box(.1, .3, -.05, .05, 7.1, 7.18, FRAME); M.box(.1, .3, -.05, .05, 7.55, 7.63, FRAME)
    M.quad([(.42 + .2 * math.cos(-q * math.pi / 5), .2 * math.sin(-q * math.pi / 5), 6.9) for q in range(10)], swatch(ALU) * 3)  # 변압기 밑면
    M.box(-.32, -.13, -.16, .16, 5.6, 6.05, ACW); M.box(-.05, .05, -.26, -.12, 6.15, 6.3, FRAME); M.box(-.17, .17, -.21, -.17, 2.3, 2.75, CREAM); M.box(-.13, .13, -.215, -.205, 2.42, 2.63, AW1, "b")
    return single(M).build("SM_Env_UtilityPole", [atlas], sc)

def wires(atlas, sc, span=25.0):  # +X로 한 칸. 전봇대 가로대 높이에 맞춘다
    M = Mesh(); rng = random.Random(5)
    for y, z, sag, r in [(-.85, 9.58, .45, .011), (0, 9.58, .45, .011), (.85, 9.58, .45, .011), (-.85, 8.88, .5, .011), (.85, 8.88, .5, .011), (-.12, 6.35, .55, .022), (-.16, 6.2, .7, .03), (.1, 6.28, .62, .018), (-.05, 6.1, .85, .014)]:
        tube(M, [(span * t / 10, y, z - sag * 4 * (t / 10) * (1 - t / 10)) for t in range(11)], r, 3, FAN)
    return single(M).build("SM_Env_Wires", [atlas], sc)

def lamp(atlas, sc):
    M = Mesh(); M.box(-.16, .16, -.16, .16, 0, .5, FRAME, "d")
    tube(M, [(0, 0, .5), (0, 0, 3), (0, 0, 6.2), (0, -.15, 6.75), (0, -.55, 7.05), (0, -1.5, 7.15)], [.075, .065, .055, .05, .045, .04], 8, FRAME)
    M.box(-.13, .13, -2.1, -1.4, 7.1, 7.2, FRAME, "d"); M.quad([(-.13, -1.4, 7.1), (.13, -1.4, 7.1), (.13, -2.1, 7.1), (-.13, -2.1, 7.1)], LAMP)
    return single(M).build("SM_Env_StreetLamp", [atlas], sc)

class Loft:  # 점을 함께 쓰는 단면 잇기. 단면은 가운데 위에서 옆 아래로 내려가는 반쪽 점들이다
    def __init__(self): self.v, self.f, self.u, self.m = [], [], [], []
    def add(self, sections, paint, caps=(True, True)):
        rows = []
        for y, half in sections:
            i = len(self.v); full = [(-x, z) for x, z in reversed(half)][:-1] + list(half); self.v += [(x, y, z) for x, z in full]; rows.append(range(i, i + len(full)))
        n = len(rows[0])
        for a in range(len(rows) - 1):
            for k in range(n - 1): self.face((rows[a][k], rows[a][k + 1], rows[a + 1][k + 1], rows[a + 1][k]), paint(a, min(k, n - 2 - k)))
        h = n // 2
        for r, end in ((rows[0], 0), (rows[-1], 1)):
            if not caps[end]: continue
            for k in range(h):
                q = [r[k], r[k + 1], r[n - 2 - k], r[n - 1 - k]] if k + 1 < n - 2 - k else [r[k], r[k + 1], r[n - 1 - k]]
                self.face(tuple(reversed(q)) if end == 0 else tuple(q), None)
    def face(self, f, uv): self.f.append(f); self.m.append(0 if uv is None else 1); self.u.append((uv or [(0, 0), (1, 0), (1, 1), (0, 1)])[:len(f)])
    def join(self, M): n = len(self.v); self.v += M.v; self.f += [tuple(i + n for i in f) for f in M.f]; self.u += M.u; self.m += M.m
    def build(self, name, mats, sc):
        M = Mesh(); M.v, M.f, M.u, M.m, M.n = self.v, self.f, self.u, self.m, [None] * len(self.f); ob = M.build(name, mats, sc); me = ob.data
        import bmesh; bm = bmesh.new(); bm.from_mesh(me); vs = [v for v in bm.verts]; bmesh.ops.dissolve_degenerate(bm, dist=1e-4, edges=bm.edges)
        for f in bm.faces: f.smooth = True
        for e in bm.edges: e.smooth = not (e.is_boundary or (len(e.link_faces) == 2 and (e.calc_face_angle(0) > math.radians(38) or e.link_faces[0].material_index != e.link_faces[1].material_index)))
        bm.to_mesh(me); bm.free(); return ob

def wheel(M, x, y, r, w):
    s = 1 if x > 0 else -1; n = 16; o = x; i = x - s * w; P = [(y + r * math.cos(k * 2 * math.pi / n), r + r * math.sin(k * 2 * math.pi / n)) for k in range(n)]
    for k in range(n):
        a, b = P[k], P[(k + 1) % n]; q = [(i, *a), (o, *a), (o, *b), (i, *b)]; M.quad(q if s < 0 else q[::-1], swatch(FAN))
    for rr, off, c in ((1, 0, FAN), (.66, .006, ALU), (.2, .012, FRAME)):
        q = [(o + s * off, y + (p[0] - y) * rr, r + (p[1] - r) * rr) for p in P]; q = q if s > 0 else q[::-1]
        for k in range(1, n - 1): M.quad([q[0], q[k], q[k + 1]], swatch(c))
    q = [(i, *p) for p in P]; q = q[::-1] if s > 0 else q  # 안쪽 면. 없으면 먼 쪽 바퀴가 뚫려 보인다
    for k in range(1, n - 1): M.quad([q[0], q[k], q[k + 1]], swatch(FAN))
    for k in range(5):  # 휠 살 사이 어두운 틈
        a = k * 2 * math.pi / 5; q = [(o + s * .009, y + r * d * math.cos(a + e), r + r * d * math.sin(a + e)) for d, e in ((.28, -.12), (.57, -.3), (.57, .3), (.28, .12))]; M.quad(q if s > 0 else q[::-1], swatch(FRAME))

def wheel_model(mats, sc):  # 바퀴 하나. 축이 원점이고 바깥 면이 +X다. 유니티에서 차마다 크기를 맞춰 단다
    F, M = Loft(), Mesh(); M.at(z=-.32); wheel(M, 1e-6, 0, .32, .2); F.join(single(M)); return F.build("SM_Veh_Wheel", mats, sc)

def interp(tab, y):
    for (a, p), (b, q) in zip(tab, tab[1:]):
        if a <= y <= b: return p + (q - p) * (y - a) / (b - a)
    return tab[0][1] if y < tab[0][0] else tab[-1][1]

def car(name, L, W, top, cabin, pillars, wy, mats, sc, extra=None, r=.32, low=.22):
    # top: (y, 차체 윗면 높이), cabin: (y, 지붕 높이) 앞유리 밑, 지붕 앞, 지붕 뒤, 뒷유리 밑
    F, w = Loft(), W / 2; arch = r + .06; ys = {-L / 2, -L / 2 + .05, -L / 2 + .16, -L / 2 + .4, L / 2 - .4, L / 2 - .16, L / 2 - .05, L / 2} | {a for a, _ in top}
    for c in wy: ys |= {c + arch * q for q in (-1.001, -.96, -.8, -.5, 0, .5, .8, .96, 1.001)}
    ys = sorted(ys); wide = lambda y: w * (1 - .2 * max(0, (abs(y) / (L / 2) - .82) / .18) ** 2.4)
    def bottom(y): return max([low + .1 * max(0, (abs(y) / (L / 2) - .9) / .1)] + [r + math.sqrt(arch ** 2 - (y - c) ** 2) for c in wy if abs(y - c) < arch])
    sec = []
    for y in ys:
        T, b, k = interp(top, y), bottom(y), wide(y); sec.append((y, [(0, T + .03), (k * .6, T + .02), (k * .88, T - .025), (k * .975, T - .1), (k, (T + b) / 2 + .06 if b < .5 else T - .16), (k * .985, b + .02), (k * .93, b)]))
    F.add(sec, lambda a, k: None)
    M = Mesh(); a0, a1, a2, a3 = cabin; belt = lambda y: interp(top, y) - .02; Y = [a0[0], a1[0]] + pillars + [a2[0], a3[0]]; rows = []
    for y in Y:
        Rf = interp(cabin, y); b = belt(y); h = max(.02, Rf - b); full = max(q for _, q in cabin) - b; t = min(1, h / full); wb = w * .9; wr = wb - (wb - w * .7) * t
        rows.append((y, [(0, Rf + .03 * t), (wr * .6, Rf + .02 * t), (wr, Rf - .03 * t), (wr + (wb - wr) * .12, Rf - .1 * t), (wb - (wb - wr) * .1, b + .05 * t), (wb, b - .03)]))
    n = len(Y)
    def paint(a, k):  # 단면을 바깥에서 센 칸: 0 허리, 1 옆창, 2 창틀, 3~4 지붕이나 앞뒤 유리
        ends = a in (0, n - 2)
        if ends and k >= 3: return GLASS
        if k == 1 and not ends and (a % 2 == 1): return GLASS
        if k == 1 and ends: return swatch(FAN)
        return None
    F.add(rows, paint, (False, False))
    k = wide(-L / 2 + .05); zf, zr = interp(top, -L / 2 + .1), interp(top, L / 2 - .1)
    for s in (-1, 1):
        f = lambda a, b: (min(s * a, s * b), max(s * a, s * b))
        M.box(*f(k * .5, k * .93), -L / 2 - .015, -L / 2 + .2, zf - .2, zf - .07, 0, "b"); M.quad([(f(k * .53, k * .9)[0], -L / 2 - .018, zf - .185), (f(k * .53, k * .9)[1], -L / 2 - .018, zf - .185), (f(k * .53, k * .9)[1], -L / 2 - .018, zf - .085), (f(k * .53, k * .9)[0], -L / 2 - .018, zf - .085)], LAMP)
        x0, x1 = f(k * .55, k * .95); M.box(x0, x1, L / 2 - .2, L / 2 + .012, zr - .24, zr - .08, AW2, "f"); M.quad([(x1, L / 2 + .015, zr - .22), (x0, L / 2 + .015, zr - .22), (x0, L / 2 + .015, zr - .1), (x1, L / 2 + .015, zr - .1)], TAIL)
        my = a0[0] + .35; M.box(*f(w * .92, w * 1.1), my, my + .1, belt(my) + .06, belt(my) + .2, FRAME)
        for y in (pillars[0] - .02 if len(pillars) > 1 else 0, a0[0] + .22, a2[0] + .02):  # 문 틈
            if any(abs(y - c) < arch + .02 for c in wy): continue
            T, b, q = interp(top, y), bottom(y), wide(y); P = [(q * .978 + .003, T - .1), (q + .003, (T + b) / 2 + .06), (q * .985 + .003, b + .04)]
            for (xa, za), (xb, zb) in zip(P, P[1:]): v = [(s * xa, y, za), (s * xa, y + .014, za), (s * xb, y + .014, zb), (s * xb, y, zb)]; M.quad(v if s < 0 else v[::-1], swatch(FAN))
        for y in (pillars[0] - .2, a2[0] - .12): T = interp(top, y); M.box(*f(w * .97, w * 1.012), y - .09, y + .06, T - .19, T - .16, ALU)
    M.box(-k * .45, k * .45, -L / 2 - .012, -L / 2 + .1, zf - .2, zf - .1, FAN, "b"); M.box(-k * .75, k * .75, -L / 2 - .01, -L / 2 + .1, .3, .42, FAN, "b"); M.box(-k * .75, k * .75, L / 2 - .1, L / 2 + .01, .3, .4, FAN, "f")
    M.box(-.26, .26, -L / 2 - .022, -L / 2, .45, .56, WHITE, "b"); M.box(-.26, .26, L / 2, L / 2 + .022, .52, .63, WHITE, "f")
    M.box(-w * .8, w * .8, -L / 2 + .3, L / 2 - .3, low + .02, r + arch + .075, FAN, "")  # 바퀴집 틈으로 차 속이 비쳐 보이지 않게 바퀴집 위까지 채운다
    if extra: extra(M)
    F.join(M); return F.build(name, mats, sc)

def truck(mats, sc):
    F, M, w = Loft(), Mesh(), .84; rows = []
    prof = [(-2.5, .95, .45), (-2.46, 1.02, .4), (-2.4, 1.08, .4), (-2.2, 1.5, .4), (-1.98, 1.86, .4), (-1.88, 1.93, .4), (-1.05, 1.95, .4), (-1.0, 1.9, .4)]
    for y, T, b in prof:
        k = w * (.94 if y < -2.47 else 1); t = max(0, min(1, (T - 1.05) / .88)); wr = k * (1 - .12 * t); zb = min(T - .06, 1.1); F0 = [(0, T + .02), (wr * .65, T + .012), (wr * .97, T - .03)]
        rows.append((y, F0 + [(wr + (k - wr) * .1, T - .05 - .05 * t), (k * .99, zb), (k, .8), (k * .98, b)]))
    F.add(rows, lambda a, k: GLASS if (a in (2, 3) and k >= 4) or (k == 2 and a in (3, 4, 5)) else None)
    for s in (-1, 1):
        f = lambda a, b: (min(s * a, s * b), max(s * a, s * b))
        M.box(*f(.45, .76), -2.52, -2.4, .72, .87, ACW, "b"); x0, x1 = f(.48, .73); M.quad([(x0, -2.525, .74), (x1, -2.525, .74), (x1, -2.525, .85), (x0, -2.525, .85)], LAMP)
        M.box(*f(w, w + .17), -2.2, -2.1, 1.25, 1.55, FRAME); M.box(*f(w * .98, w + .012), -1.3, -1.17, .98, 1.01, ALU)
        M.box(*f(.8, .84), -.9, 2.45, .88, 1.22, ACW); M.box(*f(.62, .82), 2.4, 2.47, .62, .74, AW2); x0, x1 = f(.64, .8); M.quad([(x1, 2.474, .64), (x0, 2.474, .64), (x0, 2.474, .72), (x1, 2.474, .72)], TAIL)
        for y in (-.1, .75, 1.6): M.box(*f(.84, .855), y, y + .05, .86, 1.22, ALU)
        ay = -1.75; v = [(s * (w + .004), ay + .4 * math.cos(q * math.pi / 8), .33 + .38 * math.sin(q * math.pi / 8)) for q in range(9)]; M.quad(v if s > 0 else v[::-1], swatch(FAN) * 3)
    M.box(-.84, .84, -.92, 2.46, .8, .88, ACW); M.box(-.8, .8, -.9, -.86, .88, 1.5, ACW); M.box(-.8, .8, 2.41, 2.45, .88, 1.22, ACW); M.box(-.5, .5, -1.2, 2.3, .45, .8, FAN)
    M.box(-.6, .6, -2.515, -2.4, .55, .66, FAN, "b"); M.box(-.26, .26, -2.53, -2.5, .43, .54, WHITE, "b"); M.box(-.26, .26, 2.46, 2.48, .55, .66, WHITE, "f"); M.box(-.7, .7, -2.4, -1.1, .32, .5, FAN)
    for x, y, a, b, h, c in ((-.7, -.75, .65, .9, .55, BROWN), (0, -.75, .7, .7, .4, STONE), (-.72, .25, 1.4, 1.0, .5, AW1), (-.68, 1.35, .6, .85, .4, STONE), (.02, 1.4, .65, .8, .6, BROWN)): M.box(x, x + a, y, y + b, .88, .88 + h, c, "d")
    F.join(M); return F.build("SM_Veh_Truck", mats, sc)

def single(M):  # 재질 칸이 하나뿐인 모델
    M.m = [0] * len(M.m); return M

def main():
    sc = bpy.data.scenes.get("거리 소품") or bpy.data.scenes.new("거리 소품")
    for o in list(sc.collection.objects): me = o.data; bpy.data.objects.remove(o); bpy.data.meshes.remove(me)
    at = material("M_Env_StreetAtlas", "T_Env_StreetAtlas_BC.png"); lf = material("M_Env_Leaf", "T_Env_Leaf_BC.png"); bk = material("M_Env_Bark", "T_Env_Bark_BC.png", "T_Env_Bark_N.png"); pt = bpy.data.materials.get("M_Veh_Paint") or bpy.data.materials.new("M_Veh_Paint")
    b = next(n for n in lf.node_tree.nodes if n.type == "BSDF_PRINCIPLED"); t = next(n for n in lf.node_tree.nodes if n.type == "TEX_IMAGE"); lf.node_tree.links.new(t.outputs[1], b.inputs["Alpha"])
    b = next(n for n in pt.node_tree.nodes if n.type == "BSDF_PRINCIPLED"); b.inputs["Base Color"].default_value = (.7, .7, .68, 1); b.inputs["Roughness"].default_value = .35; pt.diffuse_color = (.7, .7, .68, 1)
    def cap(M): M.box(-.2, .2, .0, .16, 1.47, 1.6, AW1, "d"); q = LAMP; M.quad([(-.17, -.004, 1.5), (.17, -.004, 1.5), (.17, -.004, 1.58), (-.17, -.004, 1.58)], q); M.quad([(.17, .164, 1.5), (-.17, .164, 1.5), (-.17, .164, 1.58), (.17, .164, 1.58)], q)
    st, sc1 = [(-2.35, .7), (-2.2, .78), (-1.05, .93), (1.35, .98), (2.1, .96), (2.35, .86)], [(-1.15, .93), (-.35, 1.44), (.75, 1.45), (1.65, .99)]
    out = [tree("SM_Env_Tree01", 1, at, lf, bk, sc), tree("SM_Env_Tree02", 8, at, lf, bk, sc), pole(at, sc), wires(at, sc), lamp(at, sc),
           car("SM_Veh_Sedan", 4.7, 1.82, st, sc1, [.12, .2], (-1.42, 1.4), [pt, at], sc), car("SM_Veh_Taxi", 4.7, 1.82, st, sc1, [.12, .2], (-1.42, 1.4), [pt, at], sc, cap),
           car("SM_Veh_Suv", 4.5, 1.86, [(-2.25, .82), (-2.1, .92), (-1.0, 1.06), (1.6, 1.12), (2.1, 1.1), (2.25, 1.0)], [(-1.2, 1.05), (-.55, 1.64), (1.75, 1.66), (2.12, 1.1)], [.1, .19, 1.0, 1.1], (-1.38, 1.36), [pt, at], sc, r=.35, low=.26), truck([pt, at], sc), wheel_model([at], sc)]
    x = 0
    for o in out: o.location = (x, 0, 0); x += 3.2
    return sc, out
