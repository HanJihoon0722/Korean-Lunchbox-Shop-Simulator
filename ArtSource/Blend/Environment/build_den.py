# 트럭 골목 왼쪽 건물 안의 화투방(노란 장판 방)과 살림, 철문, 화투 한 장을 만들고, 문 구멍이 난 건물과 옮긴 가스통까지 내보내는 블렌더 스크립트
# x는 골목 안쪽으로, y는 방 안쪽으로, z는 위. 원점은 골목 벽(입구에서 1.9m) 바닥이다. 밖 벽은 y 0, 방은 y .15부터다
import bpy, math, json, random, sys
HERE = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/ArtSource/Blend/Environment/"; sys.path.insert(0, HERE)
ART = HERE.replace("ArtSource/Blend/Environment/", "Assets/05. Art/Models/Environment/")
RC = json.load(open(HERE + "_den_atlas.json")); FLOOR, WALL, ATLAS, HWATU, GLOW, BILL, TV, BACK = range(8); NAMES = ["M_Den_Floor", "M_Den_Wall", "M_Den_Atlas", "M_Den_Hwatu", "M_Den_Glow", "M_Den_Bill", "M_Den_TV", "M_Den_CardBack"]
PAL = {"white", "cream", "black", "steel", "gold", "red", "brown", "sky", "mint", "grey", "lamp", "conc", "rubber", "pink", "navy", "paper"}
def rc(k, i=3):
    x, y, w, h = RC[k]
    if k in PAL: i = 20
    return [((x + i) / 2048, 1 - (y + h - i) / 2048), ((x + w - i) / 2048, 1 - (y + h - i) / 2048), ((x + w - i) / 2048, 1 - (y + i) / 2048), ((x + i) / 2048, 1 - (y + i) / 2048)]
def hw(n): x, y = n % 7 * 584 + 3, n // 7 * 960 + 3; return [(a / 4096, 1 - b / 4096) for a, b in ((x, y + 954), (x + 578, y + 954), (x + 578, y), (x, y))]
def bill(n): x, y = n % 2 * .5, .5 - n // 2 * .5; return [(x, y), (x + .5, y), (x + .5, y + .5), (x, y + .5)]
def part(k, u, v):  # 그림 칸 안의 한 점. 칸을 벗어나면 거울처럼 되접는다
    u, v = (1 - abs(1 - t % 2) for t in (u, v)); U = rc(k); return (U[0][0] + (U[1][0] - U[0][0]) * u, U[0][1] + (U[2][1] - U[0][1]) * v)

class M:
    def __init__(s): s.v, s.f, s.u, s.m, s.s, s.col = [], [], [], [], [], []; s.at()
    def at(s, x=0, y=0, a=0, z=0): s.T = (x, y, math.cos(a), math.sin(a), z)
    def q(s, p, uv, m=ATLAS, smooth=False):
        x, y, c, k, z = s.T; n = len(s.v); s.v += [(x + a * c - b * k, y + a * k + b * c, d + z) for a, b, d in p]; s.f.append(tuple(range(n, n + len(p)))); s.u.append((list(uv) * 9)[:len(p)]); s.m.append(m); s.s.append(smooth)
    def box(s, x0, x1, y0, y1, z0, z1, k, skip="", front=None, m=ATLAS, b=0):  # b는 윗모서리를 깎는 폭
        F = {"f": [(x0, y0, z0), (x1, y0, z0), (x1, y0, z1 - b), (x0, y0, z1 - b)], "b": [(x1, y1, z0), (x0, y1, z0), (x0, y1, z1 - b), (x1, y1, z1 - b)], "l": [(x0, y1, z0), (x0, y0, z0), (x0, y0, z1 - b), (x0, y1, z1 - b)], "r": [(x1, y0, z0), (x1, y1, z0), (x1, y1, z1 - b), (x1, y0, z1 - b)],
             "t": [(x0 + b, y0 + b, z1), (x1 - b, y0 + b, z1), (x1 - b, y1 - b, z1), (x0 + b, y1 - b, z1)], "d": [(x0, y1, z0), (x1, y1, z0), (x1, y0, z0), (x0, y0, z0)]}
        if b: F |= {"1": [(x0, y0, z1 - b), (x1, y0, z1 - b), (x1 - b, y0 + b, z1), (x0 + b, y0 + b, z1)], "2": [(x1, y1, z1 - b), (x0, y1, z1 - b), (x0 + b, y1 - b, z1), (x1 - b, y1 - b, z1)], "3": [(x0, y1, z1 - b), (x0, y0, z1 - b), (x0 + b, y0 + b, z1), (x0 + b, y1 - b, z1)], "4": [(x1, y0, z1 - b), (x1, y1, z1 - b), (x1 - b, y1 - b, z1), (x1 - b, y0 + b, z1)]}
        for k_, p in F.items():
            if k_ not in skip: s.q(p, rc(front if front and k_ == "f" else k), m)
    def solid(s, *a, **k): s.box(*a, **k); s.hit(*a[:6])
    def hit(s, x0, x1, y0, y1, z0, z1): x, y, *_ , z = s.T; s.col.append((x0 + x, x1 + x, y0 + y, y1 + y, z0 + z, z1 + z))
    def turn(s, x, y, prof, n, k, m=ATLAS, smooth=True):  # (반지름, 높이) 단면을 돌린다. 아래에서 위로 적으면 바깥을 본다
        P = [(math.cos(i * 2 * math.pi / n), math.sin(i * 2 * math.pi / n)) for i in range(n)]; U = rc(k) if isinstance(k, str) else k
        for (r0, z0), (r1, z1) in zip(prof, prof[1:]):
            for i in range(n):
                a, b = P[i], P[(i + 1) % n]; p = [(x + r0 * a[0], y + r0 * a[1], z0), (x + r0 * b[0], y + r0 * b[1], z0), (x + r1 * b[0], y + r1 * b[1], z1), (x + r1 * a[0], y + r1 * a[1], z1)]
                if r0 < 1e-6: p = p[1:]
                elif r1 < 1e-6: p = p[:3]
                s.q(p, U, m, smooth)
    def rod(s, a, b, r, k, n=8):  # 두 점을 잇는 막대
        from mathutils import Vector as V
        a, b = V(a), V(b); d = (b - a).normalized(); u = d.cross(V((0, 0, 1)) if abs(d.z) < .9 else V((1, 0, 0))).normalized(); w = d.cross(u); R = [(u * math.cos(i * 6.2832 / n) + w * math.sin(i * 6.2832 / n)) * r for i in range(n)]
        for i in range(n): j = (i + 1) % n; s.q([tuple(a + R[i]), tuple(a + R[j]), tuple(b + R[j]), tuple(b + R[i])], rc(k), ATLAS, True)
        s.q([tuple(b + c) for c in R], (rc(k) * 3)[:n]); s.q([tuple(a + c) for c in R[::-1]], (rc(k) * 3)[:n])
    def pad(s, w, d, h, k, nx, ny, bump=0, seed=1, power=4):  # 가운데가 부푼 방석이나 살짝 구겨진 모포
        r = random.Random(seed); W = [(r.uniform(3, 9), r.uniform(3, 9), r.uniform(0, 6), r.uniform(.4, 1)) for _ in range(5)]; U = rc(k)
        def z(a, b): e = (1 - abs(2 * a - 1) ** power) * (1 - abs(2 * b - 1) ** power); return .004 + h * max(0, e) ** .5 + bump * sum(c[3] * math.sin(c[0] * a + c[1] * b + c[2]) for c in W) / 5 * max(0, e) ** .5
        P = lambda i, j: ((i / nx - .5) * w, (j / ny - .5) * d, z(i / nx, j / ny)); uv = lambda i, j: (U[0][0] + (U[1][0] - U[0][0]) * i / nx, U[0][1] + (U[2][1] - U[0][1]) * j / ny)
        for i in range(nx):
            for j in range(ny): c = [(i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)]; s.q([P(*e) for e in c], [uv(*e) for e in c], ATLAS, True)
        rim = [(i, 0) for i in range(nx)] + [(nx, j) for j in range(ny)] + [(i, ny) for i in range(nx, 0, -1)] + [(0, j) for j in range(ny, 0, -1)]
        for a, b in zip(rim, rim[1:] + rim[:1]): p, q = P(*a), P(*b); s.q([(p[0], p[1], 0), (q[0], q[1], 0), q, p], [uv(*a), uv(*b), uv(*b), uv(*a)])
    def card(s, n, x, y, a, z): T = s.T; s.at(T[0] + x, T[1] + y, a, T[4] + z); w, h = .021, .0326; s.box(-w, w, -h, h, 0, .0016, "red", "td"); s.q([(-w, -h, .0016), (w, -h, .0016), (w, h, .0016), (-w, h, .0016)], hw(n), HWATU); s.T = T
    def out(s, p, uv, c, m=ATLAS, smooth=True):  # 점 c에서 먼 쪽을 보게 감는다
        a, b, d = p[0], p[1], p[2]; u, v = [b[i] - a[i] for i in range(3)], [d[i] - a[i] for i in range(3)]
        if len(p) > 3: u, v = [p[2][i] - a[i] for i in range(3)], [p[3][i] - b[i] for i in range(3)]
        n = (u[1] * v[2] - u[2] * v[1], u[2] * v[0] - u[0] * v[2], u[0] * v[1] - u[1] * v[0]); g = [sum(q[i] for q in p) / len(p) - c[i] for i in range(3)]
        if sum(n[i] * g[i] for i in range(3)) < 0: p, uv = p[::-1], list(uv)[::-1]
        s.q(p, uv, m, smooth)
    def loft(s, rows, axis, k, uv=None, caps=(0, 0)):  # 닫힌 고리들을 잇는다. axis는 고리마다의 속 점
        n = len(rows[0]); f = uv or (lambda i, j: rc(k)[0])
        for j in range(len(rows) - 1):
            c = [(axis[j][i] + axis[j + 1][i]) / 2 for i in range(3)]
            for i in range(n): e = (i + 1) % n; s.out([rows[j][i], rows[j][e], rows[j + 1][e], rows[j + 1][i]], [f(i, j), f(i + 1, j), f(i + 1, j + 1), f(i, j + 1)], c)
        for on, j, o in ((caps[0], 0, 1), (caps[1], -1, -2)):
            if on: s.out(list(rows[j]), [f(0, 0)] * n, axis[o], smooth=False)
    def shoe(s, x, y, z, a, k, sole="white", lace=True, S=1.0):  # 신발 한 짝. 태권도장 신발(build_arcade.py)과 같은 모양이다
        f, q = (math.cos(a), math.sin(a)), (-math.sin(a), math.cos(a)); L = .27 * S; n = 12; at = lambda u, v, h: (x + f[0] * u + q[0] * v, y + f[1] * u + q[1] * v, z + h)
        W_ = lambda t: (.030 + .014 * math.sin(3.14 * max(0, t - .35) / .75)) * S * math.sqrt(max(.02, 1 - max(0, (.14 - t) / .14, (t - .8) / .2) ** 2)); TS = (0, .04, .14, .35, .6, .8, .9, .96, 1); O = lambda e, h: [at(L * (t - .5) * (1 + e * .04), W_(t) * g * (1 + e * .12), h * S) for t, g in [(i, 1) for i in TS] + [(i, -1) for i in TS[-2:0:-1]]]
        s.loft([O(1, 0), O(1, .02)], [at(0, 0, .01)] * 2, sole); s.loft([O(1, .02), O(.4, .024)], [at(0, 0, -.2)] * 2, sole); rs, ax = [], []
        for t, h in ((.02, .05), (.1, .072), (.3, .07), (.45, .066), (.6, .052), (.8, .038), (.9, .032), (.96, .024), (.995, .012)): w = W_(t) * .97; rs.append([at(L * (t - .5), w * math.cos(i / n * 6.2832), (.02 + h * max(0, math.sin(i / n * 6.2832)) ** .75) * S) for i in range(n)]); ax.append(at(L * (t - .5), 0, .03 * S))
        s.loft(rs, ax, k, caps=(1, 0)); E = lambda e, h: [at(-L * .27 + math.cos(i / n * 6.2832) * .058 * S * e, math.sin(i / n * 6.2832) * .031 * S * e, (.06 + h) * S) for i in range(n)]; c = at(-L * .27, 0, .07 * S)
        s.loft([E(1.08, 0), E(1, .03)], [c, c], k); s.loft([E(1, .03), E(.86, .034)], [at(-L * .27, 0, -.2)] * 2, k); s.out(E(.88, .031), [rc("black")[0]] * n, at(-L * .27, 0, 0), smooth=False)
        for i in range(3 if lace else 0): u, h = L * (-.02 + i * .06), (.089 - i * .008) * S; s.rod(at(u, -.022 * S, h - .008 * S), at(u, 0, h), .004 * S, sole, 4); s.rod(at(u, 0, h), at(u, .022 * S, h - .008 * S), .004 * S, sole, 4)
    def quilt(s, k, w, d, z, h, seed, ink=1.0):  # 접은 이불 한 겹. 가장자리가 둥글고 무늬는 앞 접힌 곳까지 이어진다
        r = random.Random(seed); ph = [r.uniform(0, 6) for _ in range(4)]; nx, ny = 14, 12; A = [-math.pi / 2 + math.pi * i / 5 for i in range(6)]; e = h / 2
        prof = [(-d / 2 + e - math.cos(a) * e, e + math.sin(a) * e) for a in A] + [(-d / 2 + e + (d - h) * i / ny, h) for i in range(1, ny)] + [(d / 2 - e + math.cos(a) * e, e + math.sin(a) * e) for a in A[::-1]]; arc = [0]
        for a, b in zip(prof, prof[1:]): arc.append(arc[-1] + math.dist(a, b))
        X = [-1, -.985, -.95, -.9] + [-.9 + 1.8 * i / nx for i in range(1, nx)] + [.9, .95, .985, 1]
        def P(i, j):
            x, (y, t) = X[i], prof[j]; g = max(0, 1 - max(0, (abs(x) - .9) / .1) ** 2) ** .5; b = .1 * h * math.sin(x * 7 + ph[0] + y * 5) + .08 * h * math.sin(y * 13 + ph[1] - x * 3); return (x * w / 2 + .006 * math.sin(j * 1.3 + ph[2]), y * (1 - .02 * abs(x) ** 6) + .008 * math.sin(x * 6 + ph[3]) * (1 if j < 6 else 0), z + e + (t - e) * g + (b * g if t > e else 0))
        q = RC[k]; u = lambda i, j: part(k, (X[i] * .5 + .5) * ink, arc[j] / w * q[2] / q[3] * ink)
        for i in range(len(X) - 1):
            for j in range(len(prof) - 1): p = [P(i, j), P(i + 1, j), P(i + 1, j + 1), P(i, j + 1)]; s.out(p, [u(i, j), u(i + 1, j), u(i + 1, j + 1), u(i, j + 1)], (X[i] * w / 2 * .9, max(-d / 2 + h, min(d / 2 - h, p[0][1])), z + e))
    def coat(s, x, y, z, k, w, L, trim, puff=0, seed=0):  # 옷걸이에 걸린 웃옷. 앞은 -y. 단면을 어깨부터 밑단까지 잇고 소매 둘을 단다
        r = random.Random(seed); n = 28; rows, ax = [], []; q = RC[k]
        S = [(.0, .075, .045), (.012, .1, .05), (.035, w * .72, .06), (.06, w * .95, .072), (.1, w, .082)] + [(.1 + (L - .1) * i / 12, w * (1 - .05 * math.sin(i / 12 * 3.1)), .085 + .012 * i / 12) for i in range(1, 13)] + [(L + .004, w * .93, .075)]
        for h, a, b in S:
            row = []
            for i in range(n): t = i / n * 2 * math.pi; c, d = math.cos(t), math.sin(t); f = 1 + min(1, max(0, h - .12) / .3) * (.05 * math.sin(t * 5 + seed) + .035 * math.sin(t * 9 + seed * 2)); m = 1 + puff * abs(math.sin(h / .07 * math.pi)); row.append((x + a * f * abs(c) ** .8 * (1 if c > 0 else -1) * (1 + (m - 1) * .5), y + b * f * m * abs(d) ** .8 * (1 if d > 0 else -1) * (.65 if d > 0 else 1), z - h))
            rows.append(row); ax.append((x, y, z - h))
        uv = lambda i, j: part(k, i / n * 4 + .5, 1 - S[j][0] / .56); s.loft(rows, ax, k, uv, (0, 1))
        for g in (-1, 1):
            C = [(x + g * w * .9, y, z - .075), (x + g * (w * 1.08), y - .01, z - .14), (x + g * (w * 1.2), y - .02, z - .28), (x + g * (w * 1.24), y - .035, z - .42), (x + g * (w * 1.22), y - .055, z - .54)]; D = []
            for a, b in zip(C, C[1:]): D += [[a[t] + (b[t] - a[t]) * i / 4 for t in range(3)] for i in range(4)]
            D.append(C[-1]); D.append((C[-1][0], C[-1][1] - .001, C[-1][2] - .03)); R_ = [(.058 - .016 * i / len(D)) * (1 + puff * abs(math.sin(i / 2 * math.pi)) + .05 * math.sin(i * 1.7 + seed)) for i in range(len(D))]; R_[-1] = .034
            rr = [[(c[0] + math.cos(t * .6283) * e * .85, c[1] + math.sin(t * .6283) * e, c[2] + math.cos(t * .6283) * e * (.5 if i < 5 else .12) * -g) for t in range(10)] for i, (c, e) in enumerate(zip(D, R_))]; s.loft(rr, D, k, lambda i, j: part(k, i / 5, 1 - j * .03 / .56), (0, 1))
        s.loft([[(x + math.cos(t * .3927) * a, y + math.sin(t * .3927) * b - .01, z + h) for t in range(16)] for a, b, h in ((.082, .05, -.012), (.086, .056, .02), (.078, .05, .045))], [(x, y, z)] * 3, trim); s.loft([[(x + math.cos(t * .3927) * a, y + math.sin(t * .3927) * b - .01, z + h) for t in range(16)] for a, b, h in ((.078, .05, .045), (.068, .04, .01))], [(x, y, z - .3)] * 2, trim)
        for h0, h1 in [(.02 + (L - .03) * i / 10, .02 + (L - .03) * (i + 1) / 10) for i in range(10)]: F = lambda h: y - next(b * (1 + puff) for hh, a, b in S if hh >= h - 1e-6) * 1.07 - .003; s.rod((x, F(h0), z - h0), (x, F(h1), z - h1), .005 if puff else .004, "steel" if puff else trim, 5)
        s.rod((x - w * .75, y, z - .04), (x, y, z + .02), .006, "steel", 6); s.rod((x + w * .75, y, z - .04), (x, y, z + .02), .006, "steel", 6); s.rod((x, y, z + .02), (x, y + .02, z + .09), .003, "steel", 5); s.rod((x, y + .02, z + .09), (x, y - .01, z + .11), .003, "steel", 5)
    def shade(s, x, y, z, k):  # 천장에서 늘어뜨린 갓등. z는 갓 밑
        s.turn(x, y, [(.19, z), (.185, z + .012), (.12, z + .1), (.05, z + .135), (.032, z + .19), (0, z + .19)], 24, k); s.turn(x, y, [(0, z + .125), (.045, z + .125), (.115, z + .09), (.18, z + .005), (.19, z)], 24, "white"); s.turn(x, y, [(0, z + .02), (.026, z + .032), (.036, z + .055), (.03, z + .085), (.016, z + .11), (.016, z + .13)], 14, "lamp", GLOW); s.rod((x, y, z + .18), (x, y, CEIL), .004, "black", 6); s.turn(x, y, [(.045, CEIL), (.04, CEIL - .03), (0, CEIL - .03)][::-1], 14, "white")
    def build(s, name):
        used = sorted(set(s.m)); me = bpy.data.meshes.new(name); me.from_pydata(s.v, [], s.f); uv = me.uv_layers.new(name="UVMap"); uv.data.foreach_set("uv", [c for g in s.u for p in g for c in p])
        for i in used: me.materials.append(bpy.data.materials.get(NAMES[i]) or bpy.data.materials.new(NAMES[i]))
        me.polygons.foreach_set("material_index", [used.index(i) for i in s.m]); me.polygons.foreach_set("use_smooth", s.s); import bmesh; bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5); bmesh.ops.dissolve_degenerate(bm, edges=bm.edges, dist=1e-5); bm.to_mesh(me); bm.free()
        for e in me.edges: pass
        me.set_sharp_from_angle(angle=math.radians(50)); ob = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(ob); return ob

LX, LY, F0, CEIL = 5.5, 4.55, .12, 2.42; DX0, DX1, DH = 1.55, 2.45, 2.05; EX0, EX1, EY = 1.3, 2.7, 1.1
def shell(r):
    def tile(p, axes, size, m): r.q(p, [(a[axes[0]] / size, a[axes[1]] / size) for a in p], m)
    for x0, x1, y0, y1 in ((0, EX0, .15, LY), (EX0, EX1, EY, LY), (EX1, LX, .15, LY)): tile([(x0, y0, F0), (x1, y0, F0), (x1, y1, F0), (x0, y1, F0)], (0, 1), 1.8, FLOOR); r.hit(x0, x1, y0, y1, -.1, F0)
    r.q([(EX0, 0, .005), (EX1, 0, .005), (EX1, EY, .005), (EX0, EY, .005)], rc("conc")); r.hit(EX0, EX1, 0, EY, -.1, .005)
    r.box(EX0 - .04, EX1 + .04, EY - .03, EY + .05, .005, F0 + .012, "woodD", "db"); r.box(EX0 - .05, EX0, .15, EY - .03, .005, F0 + .012, "woodD", "dl", b=0); r.box(EX1, EX1 + .05, .15, EY - .03, .005, F0 + .012, "woodD", "dr")
    W = lambda p: tile(p, (0, 2) if abs(p[0][0] - p[1][0]) > .01 else (1, 2), 1.6, WALL)
    W([(LX, LY, 0), (0, LY, 0), (0, LY, CEIL), (LX, LY, CEIL)][::-1][::-1] if 0 else [(0, LY, 0), (LX, LY, 0), (LX, LY, CEIL), (0, LY, CEIL)])
    W([(0, .15, 0), (0, LY, 0), (0, LY, CEIL), (0, .15, CEIL)]); W([(LX, LY, 0), (LX, .15, 0), (LX, .15, CEIL), (LX, LY, CEIL)])
    for x0, x1, z0 in ((0, DX0, 0), (DX1, LX, 0), (DX0, DX1, DH)): W([(x1, .15, z0), (x0, .15, z0), (x0, .15, CEIL), (x1, .15, CEIL)])
    for i in range(4):
        for j in range(3): x0, x1, y0, y1 = LX * i / 4, LX * (i + 1) / 4, .15 + (LY - .15) * j / 3, .15 + (LY - .15) * (j + 1) / 3; r.q([(x0, y1, CEIL), (x1, y1, CEIL), (x1, y0, CEIL), (x0, y0, CEIL)], rc("ceil"))
    for a, b, c, d in ((0, LX, LY - .015, LY), (0, .015, .15, LY), (LX - .015, LX, .15, LY), (0, EX0, .15, .165), (EX1, LX, .15, .165)): r.box(a, b, c, d, F0, F0 + .09, "woodD", "d"); r.box(a, b, c, d, CEIL - .06, CEIL, "woodD", "t")
    for x0, x1 in ((DX0 - .07, DX0), (DX1, DX1 + .07)): r.box(x0, x1, -.035, .17, 0, DH + .07, "rubber", "d")  # 문틀
    r.box(DX0, DX1, -.035, .17, DH, DH + .07, "rubber"); r.box(DX0, DX1, -.03, .17, 0, .018, "steel", "d")
    for q in ((DX0 - .001, DX0 + .03, .018, DH), (DX1 - .03, DX1 + .001, .018, DH), (DX0, DX1, DH - .03, DH + .001), (DX0, DX1, .012, .046)): r.box(q[0], q[1], -.03, -.006, q[2], q[3], "rubber")  # 문이 기대는 턱. 닫으면 문 가장자리 틈을 덮는다
    r.hit(-.1, 0, 0, LY, 0, CEIL); r.hit(LX, LX + .1, 0, LY, 0, CEIL); r.hit(0, LX, LY, LY + .1, 0, CEIL); r.hit(0, DX0, 0, .15, 0, CEIL); r.hit(DX1, LX, 0, .15, 0, CEIL); r.hit(DX0, DX1, 0, .15, DH, CEIL); r.hit(0, LX, 0, LY, CEIL, CEIL + .1)

def props(r):
    r.at(z=F0)
    r.hit(1.95, 4.69, 3.99, LY, 0, 2.14)  # 자개장. 모델은 build_jagae.py가 만든다
    # 개어 둔 이불
    z = 0
    for i, (k, h, w, d) in enumerate((("qB", .095, .72, .64), ("qB", .09, .71, .63), ("qR", .085, .7, .62), ("qR", .08, .69, .62), ("qG", .075, .68, .6), ("qG", .07, .67, .6))): r.at(5.09, 4.19, random.Random(i // 2).uniform(-.04, .04), F0); r.quilt(k, w, d, z, h, i); z += h * .9
    for i, (x, a) in enumerate(((-.16, .1), (.17, -.12))): r.at(5.09 + x, 4.2, math.pi / 2 + a, F0); r.quilt("cream", .5, .3, z, .11, 9 + i)
    r.at(z=F0); r.hit(4.72, 5.46, 3.84, LY, 0, .58)
    # 텔레비전과 받침장
    r.solid(.08, .92, .2, .62, 0, .42, "woodD", "d", b=.01); r.box(.12, .49, .62, .632, .05, .37, "woodL", "f"); r.box(.51, .88, .62, .632, .05, .37, "woodL", "f"); r.at(.5, .4, math.pi, F0 + .42)
    r.box(-.32, .32, -.2, .18, .02, .5, "woodD", b=.015); r.box(-.29, .29, -.205, -.2, .05, .47, "black", "b"); r.box(-.285, .155, -.212, -.204, .075, .445, "grey", "b"); r.box(.17, .27, -.222, -.205, .33, .43, "steel", "b"); r.box(.17, .27, -.222, -.205, .2, .3, "steel", "b"); [r.box(.17, .27, -.209, -.205, .07 + i * .022, .08 + i * .022, "grey", "b") for i in range(5)]
    r.rod((-.05, 0, .5), (-.3, 0, .86), .004, "steel", 6); r.rod((.05, 0, .5), (.28, 0, .84), .004, "steel", 6); r.hit(0, 0, 0, 0, 0, 0); r.col.pop(); r.at(z=F0); r.hit(.18, .82, .22, .6, .42, .92)
    # 선풍기
    x, y = 5.12, 3.36; r.turn(x, y, [(0, .0), (.17, .0), (.17, .03), (.13, .05), (.03, .06), (.02, .08), (.02, .62), (0, .62)], 18, "mint"); r.at(x, y, .75, F0 + .72); r.rod((0, .1, 0), (0, -.02, 0), .055, "mint", 14)
    for k in range(3): a = k * 2.0944; r.q([(math.cos(a) * .03, -.05, math.sin(a) * .03), (math.cos(a - .5) * .15, -.065, math.sin(a - .5) * .15), (math.cos(a) * .165, -.05, math.sin(a) * .165), (math.cos(a + .45) * .13, -.035, math.sin(a + .45) * .13)], rc("sky")); r.q([(math.cos(a + .45) * .13, -.035, math.sin(a + .45) * .13), (math.cos(a) * .165, -.05, math.sin(a) * .165), (math.cos(a - .5) * .15, -.065, math.sin(a - .5) * .15), (math.cos(a) * .03, -.05, math.sin(a) * .03)], rc("sky"))
    n = 20
    for yy, rr in ((-.09, .19), (-.105, .13), (-.105, .06), (.0, .19), (.015, .12)): [r.rod((math.cos(i * 2 * math.pi / n) * rr, yy, math.sin(i * 2 * math.pi / n) * rr), (math.cos((i + 1) * 2 * math.pi / n) * rr, yy, math.sin((i + 1) * 2 * math.pi / n) * rr), .003, "steel", 4) for i in range(n)]
    for i in range(n): a = i * 2 * math.pi / n; c, s_ = math.cos(a), math.sin(a); r.rod((c * .19, -.09, s_ * .19), (c * .06, -.105, s_ * .06), .0022, "steel", 4); r.rod((c * .19, .0, s_ * .19), (c * .19, -.09, s_ * .19), .0022, "steel", 4)
    r.at(z=F0); r.hit(x - .2, x + .2, y - .2, y + .2, 0, .95)
    # 벽에 걸린 것
    r.at(); r.box(1.0, 1.3, LY - .05, LY, 1.55, 1.85, "woodD", "b", front="clock"); r.q([(LX - .006, 2.75, 1.25), (LX - .006, 2.35, 1.25), (LX - .006, 2.35, 1.65), (LX - .006, 2.75, 1.65)], rc("note")); r.at(0, 2.2, math.pi / 2); r.box(-.22, .22, -.012, 0, 1.18, 1.82, "paper", "b", front="cal"); r.box(-.222, .222, -.017, 0, 1.808, 1.83, "steel", "b"); r.rod((-.05, -.006, 1.83), (0, -.004, 1.88), .002, "steel", 4); r.rod((.05, -.006, 1.83), (0, -.004, 1.88), .002, "steel", 4); r.rod((0, 0, 1.878), (0, -.02, 1.88), .005, "steel", 6); r.at()
    r.at(0, 3.55, math.pi / 2); r.box(-.4, .4, -.03, 0, 1.62, 1.68, "woodD", "b"); [r.rod((q, -.03, 1.65), (q, -.09, 1.67), .008, "gold", 6) for q in (-.33, -.21, 0, .22, .35)]; r.coat(-.21, -.115, 1.56, "nylon", .175, .56, "navy", .12, 1); r.coat(.24, -.105, 1.56, "knit", .16, .5, "brown", 0, 4); r.at()
    # 꺼 둔 형광등과 모포 위의 갓등
    r.box(2.1, 3.4, 2.18, 2.42, CEIL - .05, CEIL, "white", "t"); [r.box(2.14, 3.36, y - .018, y + .018, CEIL - .09, CEIL - .055, "paper") for y in (2.24, 2.36)]; r.shade(4.0, 2.2, 1.72, "mint"); r.shade(1.35, 3.0, 1.72, "mint")
    # 섯다 자리. 모포, 방석, 소반과 책자, 돈
    r.at(4.0, 2.2, 0, F0); r.pad(1.1, .8, .012, "blanket", 22, 16, .007, 3, 8)
    for x, y, k, a in ((4.0, 3.12, "cushR", .05), (4.0, 1.3, "cushB", -.06)): r.at(x, y, a, F0); r.pad(.56, .56, .09, k, 14, 14, .005, 4, 4)
    r.at(4.95, 1.62, 0, F0); r.turn(0, 0, [(0, .24), (.2, .24), (.23, .25), (.235, .275), (.225, .28), (.215, .265), (0, .265)], 20, "woodD"); [r.rod((math.cos(a) * .15, math.sin(a) * .15, .245), (math.cos(a) * .17, math.sin(a) * .17, 0), .016, "woodD", 8) for a in (.8, 2.37, 3.94, 5.5)]; r.hit(-.23, .23, -.23, .23, 0, .27)
    r.turn(.12, .1, [(0, .266), (.025, .266), (.034, .335), (.031, .335), (.024, .29), (0, .29)], 14, "white"); r.turn(.12, .1, [(0, .318), (.0295, .318)][::-1], 14, "brown")
    # 맞고 자리
    r.at(1.35, 3.0, math.pi / 2, F0); r.pad(1.0, .74, .012, "blanket", 20, 15, .007, 8, 8)
    for x, y, k, a in ((.44, 3.0, "cushB", .04), (2.28, 3.0, "cushR", -.05), (1.35, 3.98, "cushB", .1)): r.at(x, y, a, F0); r.pad(.56, .56, .09, k, 14, 14, .005, 6, 4)
    R = random.Random(11); r.at(1.35, 3.0, math.pi / 2, F0); deck = [i for i in range(28) if i != 20]; R.shuffle(deck); z = .019
    for i in range(8): r.card(deck.pop(), -.24 + i % 4 * .115 + R.uniform(-.014, .014), (-.055 if i < 4 else .04) + R.uniform(-.012, .012), R.uniform(-.22, .22), z + i * .0013)
    for i in range(14): r.card(20, .24 + R.uniform(-.0012, .0012), -.005 + R.uniform(-.0012, .0012), R.uniform(-.03, .03), z + i * .0016)
    for s in (-1, 1):
        for i in range(6): r.card(deck.pop(), -.3 + i * .048 + R.uniform(-.006, .006), s * (.245 + i % 2 * .016), (0 if s < 0 else math.pi) + R.uniform(-.12, .12), z + i * .0013)
        for i in range(5): a = R.uniform(-.5, .5) + 1.57; T = r.T; r.at(1.35 - s * (.2 + R.uniform(-.02, .02)), 3.0 + .415 + R.uniform(-.012, .012), a, F0 + z + i * .0012); r.q([(-.075, -.0375, 0), (.075, -.0375, 0), (.075, .0375, .003), (-.075, .0375, .002)], bill(R.choice((0, 0, 1, 2))), BILL); r.T = T
    # 주전자와 종이컵 쟁반
    r.at(1.0, 1.95, 0, F0); r.turn(0, 0, [(0, .004), (.17, .004), (.19, .02), (.185, .024), (.165, .012), (0, .012)], 22, "steel"); r.turn(-.05, .02, [(0, .013), (.07, .013), (.085, .04), (.08, .1), (.05, .14), (.045, .145), (.02, .155), (.012, .175), (0, .178)], 18, "gold"); r.rod((.02, .02, .07), (.1, .02, .135), .012, "gold"); pts = [(-.05 + math.cos(a) * .085, .02, .1 + math.sin(a) * .13) for a in [.3 + i * .31 for i in range(9)]]; [r.rod(a, b, .005, "black", 6) for a, b in zip(pts, pts[1:])]
    for cx, cy in ((.08, -.07), (.02, -.1), (.1, .1)): r.turn(cx, cy, [(0, .013), (.025, .013), (.034, .08), (.031, .08), (.024, .03), (0, .03)], 12, "white")
    r.hit(-.19, .19, -.19, .19, 0, .16)
    # 현관의 신발
    r.at()
    for x, y, a, k, sole, lace in ((1.43, .27, 3.2, "black", "black", False), (1.44, .56, 3.05, "white", "white", True), (1.44, .93, 1.7, "brown", "black", True), (1.68, .94, 1.5, "navy", "white", True), (1.93, .955, 1.62, "red", "white", True)):  # 문이 안으로 열리므로 문이 지나는 자리를 비운다
        for g in (-1, 1): e = a + g * .06 + .05 * math.sin(x * 40 + g); r.shoe(x - math.sin(a) * g * .055, y + math.cos(a) * g * .055 + g * .008, .005, e, k, sole, lace)
    r.at()

def door():  # 원점은 경첩(골목 안쪽 끝). 문은 -x로 뻗고, 골목(-y)을 본다
    m = M(); w = DX1 - DX0 - .012; m.box(-w, 0, -.022, .022, .022, DH - .006, "door", "fb"); u = rc("door")
    m.q([(-w, -.022, .022), (0, -.022, .022), (0, -.022, DH - .006), (-w, -.022, DH - .006)], u); m.q([(0, .022, .022), (-w, .022, .022), (-w, .022, DH - .006), (0, .022, DH - .006)], [u[1], u[0], u[3], u[2]])
    for s in (-1, 1): m.rod((-w + .07, s * .02, 1.0), (-w + .07, s * .06, 1.0), .012, "steel"); m.rod((-w + .07, s * .058, 1.0), (-w + .07, s * .085, 1.0), .027, "steel", 14); m.box(-w + .035, -w + .105, *sorted((s * .022, s * .027)), .92, 1.08, "steel")
    return m.build("SM_Den_Door")
def card():  # 화투 한 장. 앞면은 위(+z), 그림 칸은 재질의 타일 값으로 고른다. 모서리를 말 수 있게 잘게 나눈다
    m = M(); a, b, t, nx, ny = .038, .059, .0022, 8, 12; X = lambda i: -a + 2 * a * i / nx; Y = lambda j: -b + 2 * b * j / ny; B = hw(20); red = rc("red")
    rim = [(i, 0) for i in range(nx)] + [(nx, j) for j in range(ny)] + [(i, ny) for i in range(nx, 0, -1)] + [(0, j) for j in range(ny, 0, -1)]
    for p, q in zip(rim, rim[1:] + rim[:1]): m.q([(X(p[0]), Y(p[1]), 0), (X(q[0]), Y(q[1]), 0), (X(q[0]), Y(q[1]), t), (X(p[0]), Y(p[1]), t)], red)
    for i in range(nx):
        for j in range(ny):
            c = [(i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)]; m.q([(X(p), Y(q), t) for p, q in c], [(p / nx, q / ny) for p, q in c], HWATU, True)
            m.q([(X(p), Y(q), 0) for p, q in c[::-1]], [(B[0][0] + (B[1][0] - B[0][0]) * p / nx, B[0][1] + (B[2][1] - B[0][1]) * q / ny) for p, q in c[::-1]], BACK, True)
    return m.build("SM_Den_Card")
def fan():  # 손에 부채꼴로 쥔 패 다섯 장. 원점은 쥐는 자리, 앞면은 +z, 패는 +y로 뻗는다
    m = M(); w, h = .021, .0326
    for i, n in enumerate((3, 15, 21, 10, 26)):
        a = (2 - i) * .3; m.at(-math.sin(a) * .05, math.cos(a) * .05 - .02, a, i * .0016); m.box(-w, w, -h, h, 0, .0012, "red", "td"); m.q([(-w, -h, .0012), (w, -h, .0012), (w, h, .0012), (-w, h, .0012)], hw(n), HWATU); m.q([(-w, h, 0), (w, h, 0), (w, -h, 0), (-w, -h, 0)], hw(20), BACK)
    return m.build("SM_Den_Fan")
def single():  # 손에 든 패 한 장. 부채와 같은 자리잡기
    m = M(); w, h = .021, .0326; m.at(0, .022); m.box(-w, w, -h, h, 0, .0014, "red", "td"); m.q([(-w, -h, .0014), (w, -h, .0014), (w, h, .0014), (-w, h, .0014)], hw(13), HWATU); m.q([(-w, h, 0), (w, h, 0), (w, -h, 0), (-w, -h, 0)], hw(20), BACK); return m.build("SM_Den_HandCard")
def note():  # 판돈 지폐 한 장. 그림 칸은 재질의 타일 값으로 고른다. 살짝 휘었다
    m = M(); w, h, n = .075, .0375, 6; z = lambda i: .001 + .004 * (2 * i / n - 1) ** 2
    for i in range(n): x0, x1 = -w + 2 * w * i / n, -w + 2 * w * (i + 1) / n; p = [(x0, -h, z(i)), (x1, -h, z(i + 1)), (x1, h, z(i + 1)), (x0, h, z(i))]; u = [(i / n, 0), ((i + 1) / n, 0), ((i + 1) / n, 1), (i / n, 1)]; m.q(p, u, BILL, True); m.q([(a, b, c - .0006) for a, b, c in p[::-1]], u[::-1], BILL, True)
    return m.build("SM_Den_Bill")
def screen():  # 가운데가 볼록한 텔레비전 화면. 네 장면 중 한 칸은 재질의 타일 값으로 고른다
    m = M(); m.at(.5, .4, math.pi, F0 + .42); n = 8; Z = lambda i, j: (-.275 + .42 * i / n, -.2125 - .014 * (1 - (2 * i / n - 1) ** 2) * (1 - (2 * j / n - 1) ** 2), .1025 + .315 * j / n)
    for i in range(n):
        for j in range(n): c = [(i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)]; m.q([Z(*e) for e in c], [(a / n, b / n) for a, b in c], TV, True)
    return m.build("SM_Den_TVScreen")
def book():
    m = M(); m.box(-.075, .075, -.105, .105, 0, .012, "paper", "t"); m.q([(-.077, -.107, .0125), (.077, -.107, .0125), (.077, .107, .0125), (-.077, .107, .0125)], rc("book")); return m.build("SM_Den_Book")

def export(ob, name=None):
    bpy.ops.object.select_all(action="DESELECT"); ob.select_set(True); bpy.context.view_layer.objects.active = ob
    bpy.ops.export_scene.fbx(filepath=ART + (name or ob.name) + ".fbx", use_selection=True, apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS", axis_forward="-Z", axis_up="Y", bake_space_transform=True, mesh_smooth_type="FACE", use_triangles=True, add_leaf_bones=False, path_mode="STRIP", object_types={"MESH"})
if __name__ == "__main__":
    bpy.ops.wm.read_factory_settings(use_empty=True); r = M(); shell(r); props(r); obs = [r.build("SM_Den_Room"), door(), card(), book(), fan(), single(), note(), screen()]
    json.dump(r.col, open(HERE + "_den_colliders.json", "w"))
    with open(HERE + "_den_slots.txt", "w") as f:  # 유니티가 매기는 재질 칸 순서(면에 처음 나오는 순서)
        for o in obs: f.write(o.name + "|" + ",".join(dict.fromkeys(o.data.materials[p.material_index].name for p in o.data.polygons)) + "\n")
    for o in obs: export(o); print("@@", o.name, sum(len(p.vertices) - 2 for p in o.data.polygons), [m.name for m in o.data.materials], tuple(round(q, 2) for q in o.dimensions))
    for i, o in enumerate(obs[1:]): o.location = (-1.5 - i, 0, 0)
    bpy.ops.wm.save_as_mainfile(filepath=HERE + "SM_Den_Room.blend")
