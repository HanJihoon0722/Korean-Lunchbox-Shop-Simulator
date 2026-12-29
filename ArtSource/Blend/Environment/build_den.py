# 트럭 골목 왼쪽 건물 안의 화투방(노란 장판 방)과 살림, 철문, 화투 한 장을 만들고, 문 구멍이 난 건물과 옮긴 가스통까지 내보내는 블렌더 스크립트
# x는 골목 안쪽으로, y는 방 안쪽으로, z는 위. 원점은 골목 벽(입구에서 1.9m) 바닥이다. 밖 벽은 y 0, 방은 y .15부터다
import bpy, math, json, random, sys
HERE = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/ArtSource/Blend/Environment/"; sys.path.insert(0, HERE)
ART = HERE.replace("ArtSource/Blend/Environment/", "Assets/05. Art/Models/Environment/")
RC = json.load(open(HERE + "_den_atlas.json")); FLOOR, WALL, ATLAS, HWATU, GLOW = range(5); NAMES = ["M_Den_Floor", "M_Den_Wall", "M_Den_Atlas", "M_Den_Hwatu", "M_Den_Glow"]
PAL = {"white", "cream", "black", "steel", "gold", "red", "brown", "sky", "mint", "grey", "lamp", "conc", "rubber", "pink", "navy", "paper"}
def rc(k, i=3):
    x, y, w, h = RC[k]
    if k in PAL: i = 20
    return [((x + i) / 2048, 1 - (y + h - i) / 2048), ((x + w - i) / 2048, 1 - (y + h - i) / 2048), ((x + w - i) / 2048, 1 - (y + i) / 2048), ((x + i) / 2048, 1 - (y + i) / 2048)]
def hw(n): x, y = n % 7 * 292 + 2, n // 7 * 450 + 2; return [(x / 2048, 1 - (y + 446) / 2048), ((x + 288) / 2048, 1 - (y + 446) / 2048), ((x + 288) / 2048, 1 - y / 2048), (x / 2048, 1 - y / 2048)]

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
    def card(s, n, x, y, a, z): T = s.T; s.at(T[0] + x, T[1] + y, a, T[4] + z); s.box(-.019, .019, -.029, .029, 0, .0016, "white", "td"); s.q([(-.019, -.029, .0016), (.019, -.029, .0016), (.019, .029, .0016), (-.019, .029, .0016)], hw(n), HWATU); s.T = T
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
    r.hit(-.1, 0, 0, LY, 0, CEIL); r.hit(LX, LX + .1, 0, LY, 0, CEIL); r.hit(0, LX, LY, LY + .1, 0, CEIL); r.hit(0, DX0, 0, .15, 0, CEIL); r.hit(DX1, LX, 0, .15, 0, CEIL); r.hit(DX0, DX1, 0, .15, DH, CEIL); r.hit(0, LX, 0, LY, CEIL, CEIL + .1)

def props(r):
    r.at(z=F0)
    # 자개장
    r.box(2.75, 4.65, 4.06, LY, 0, .09, "black", "d"); r.box(2.72, 4.68, 4.02, LY, .09, 1.86, "black", "f"); r.box(2.68, 4.72, 3.98, LY, 1.86, 1.93, "black", b=.012); r.q([(2.72, 4.02, .09), (4.68, 4.02, .09), (4.68, 4.02, 1.86), (2.72, 4.02, 1.86)], rc("jagae")); r.hit(2.7, 4.7, 4.0, LY, 0, 1.93)
    for x in (3.33, 4.0, 4.06, 4.62): r.turn(x, 4.005, [(.0, .86), (.026, .862), (.026, .9), (0, .902)], 10, "gold")
    # 개어 둔 이불
    for i, (k, h) in enumerate((("cushB", .17), ("white", .1), ("cushR", .16), ("mint", .13), ("cream", .11))): z = sum((.17, .1, .16, .13, .11)[:i]); r.at(5.08, 4.17, random.Random(i).uniform(-.03, .03), F0 + z); r.box(-.36, .36, -.33, .33, 0, h, k, "d", b=.035)
    r.at(z=F0); r.hit(4.72, 5.46, 3.84, LY, 0, .67)
    # 텔레비전과 받침장
    r.solid(.08, .92, .2, .62, 0, .42, "woodD", "d", b=.01); r.box(.12, .49, .62, .632, .05, .37, "woodL", "f"); r.box(.51, .88, .62, .632, .05, .37, "woodL", "f"); r.at(.5, .4, math.pi, F0 + .42)
    r.box(-.32, .32, -.2, .18, .02, .5, "woodD", b=.015); r.box(-.29, .29, -.205, -.2, .05, .47, "black", "b"); r.q([(-.26, -.207, .09), (.14, -.207, .09), (.14, -.207, .43), (-.26, -.207, .43)], rc("tv"), GLOW); r.box(.17, .27, -.222, -.205, .33, .43, "steel", "b"); r.box(.17, .27, -.222, -.205, .2, .3, "steel", "b"); [r.box(.17, .27, -.209, -.205, .07 + i * .022, .08 + i * .022, "grey", "b") for i in range(5)]
    r.rod((-.05, 0, .5), (-.3, 0, .86), .004, "steel", 6); r.rod((.05, 0, .5), (.28, 0, .84), .004, "steel", 6); r.hit(0, 0, 0, 0, 0, 0); r.col.pop(); r.at(z=F0); r.hit(.18, .82, .22, .6, .42, .92)
    # 선풍기
    x, y = 5.12, 3.36; r.turn(x, y, [(0, .0), (.17, .0), (.17, .03), (.13, .05), (.03, .06), (.02, .08), (.02, .62), (0, .62)], 18, "mint"); r.at(x, y, .75, F0 + .72); r.rod((0, .1, 0), (0, -.02, 0), .055, "mint", 14)
    for k in range(3): a = k * 2.0944; r.q([(math.cos(a) * .03, -.05, math.sin(a) * .03), (math.cos(a - .5) * .15, -.065, math.sin(a - .5) * .15), (math.cos(a) * .165, -.05, math.sin(a) * .165), (math.cos(a + .45) * .13, -.035, math.sin(a + .45) * .13)], rc("sky")); r.q([(math.cos(a + .45) * .13, -.035, math.sin(a + .45) * .13), (math.cos(a) * .165, -.05, math.sin(a) * .165), (math.cos(a - .5) * .15, -.065, math.sin(a - .5) * .15), (math.cos(a) * .03, -.05, math.sin(a) * .03)], rc("sky"))
    n = 20
    for yy, rr in ((-.09, .19), (-.105, .13), (-.105, .06), (.0, .19), (.015, .12)): [r.rod((math.cos(i * 2 * math.pi / n) * rr, yy, math.sin(i * 2 * math.pi / n) * rr), (math.cos((i + 1) * 2 * math.pi / n) * rr, yy, math.sin((i + 1) * 2 * math.pi / n) * rr), .003, "steel", 4) for i in range(n)]
    for i in range(n): a = i * 2 * math.pi / n; c, s_ = math.cos(a), math.sin(a); r.rod((c * .19, -.09, s_ * .19), (c * .06, -.105, s_ * .06), .0022, "steel", 4); r.rod((c * .19, .0, s_ * .19), (c * .19, -.09, s_ * .19), .0022, "steel", 4)
    r.at(z=F0); r.hit(x - .2, x + .2, y - .2, y + .2, 0, .95)
    # 벽에 걸린 것
    r.at(); r.box(1.55, 1.85, LY - .05, LY, 1.55, 1.85, "woodD", "b", front="clock"); r.q([(LX - .006, 2.75, 1.25), (LX - .006, 2.35, 1.25), (LX - .006, 2.35, 1.65), (LX - .006, 2.75, 1.65)], rc("note")); r.at(0, 2.2, math.pi / 2); r.box(-.17, .17, -.012, 0, 1.3, 1.776, "paper", "b", front="cal"); r.at()
    r.at(0, 3.55, math.pi / 2); r.box(-.4, .4, -.03, 0, 1.62, 1.68, "woodD", "b"); [r.rod((q, -.03, 1.65), (q, -.09, 1.67), .008, "gold", 6) for q in (-.3, -.1, .1, .3)]; r.box(-.36, -.22, -.14, -.05, 1.1, 1.63, "navy", b=.03); r.box(.04, .2, -.15, -.05, 1.02, 1.63, "brown", b=.03); r.at()
    # 형광등
    r.box(2.1, 3.4, 2.18, 2.42, CEIL - .05, CEIL, "white", "t"); [r.box(2.14, 3.36, y - .018, y + .018, CEIL - .09, CEIL - .055, "lamp", m=GLOW) for y in (2.24, 2.36)]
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
        for i in range(5): a = R.uniform(-.5, .5) + 1.57; T = r.T; r.at(1.35 - s * (.2 + R.uniform(-.02, .02)), 3.0 + .36 + R.uniform(-.03, .03), a, F0 + z + i * .0012); r.q([(-.075, -.035, 0), (.075, -.035, 0), (.075, .035, .003), (-.075, .035, .002)], rc("bill")); r.T = T
    # 주전자와 종이컵 쟁반
    r.at(1.0, 1.95, 0, F0); r.turn(0, 0, [(0, .004), (.17, .004), (.19, .02), (.185, .024), (.165, .012), (0, .012)], 22, "steel"); r.turn(-.05, .02, [(0, .013), (.07, .013), (.085, .04), (.08, .1), (.05, .14), (.045, .145), (.02, .155), (.012, .175), (0, .178)], 18, "gold"); r.rod((.02, .02, .07), (.1, .02, .135), .012, "gold"); pts = [(-.05 + math.cos(a) * .085, .02, .1 + math.sin(a) * .13) for a in [.3 + i * .31 for i in range(9)]]; [r.rod(a, b, .005, "black", 6) for a, b in zip(pts, pts[1:])]
    for cx, cy in ((.08, -.07), (.02, -.1), (.1, .1)): r.turn(cx, cy, [(0, .013), (.025, .013), (.034, .08), (.031, .08), (.024, .03), (0, .03)], 12, "white")
    r.hit(-.19, .19, -.19, .19, 0, .16)
    # 현관의 신발
    for i, (x, y, a, k) in enumerate(((1.42, .35, .1, "black"), (1.42, .72, -.1, "brown"), (2.58, .4, .05, "navy"), (2.58, .78, .2, "white"))):
        for s in (-.05, .05): r.at(x + s, y, a, .005); r.box(-.042, .042, -.13, .13, 0, .025, "rubber", "d"); r.box(-.038, .038, -.12, .125, .025, .062, k, "d", b=.018); r.box(-.036, .036, -.12, .02, .06, .095, k, "d", b=.012); r.q([(-.022, -.1, .0968), (.022, -.1, .0968), (.022, .005, .0968), (-.022, .005, .0968)], rc("rubber"))
    r.at()

def door():  # 원점은 경첩(골목 안쪽 끝). 문은 -x로 뻗고, 골목(-y)을 본다
    m = M(); w = DX1 - DX0 - .012; m.box(-w, 0, -.022, .022, .022, DH - .006, "door", "fb"); u = rc("door")
    m.q([(-w, -.022, .022), (0, -.022, .022), (0, -.022, DH - .006), (-w, -.022, DH - .006)], u); m.q([(0, .022, .022), (-w, .022, .022), (-w, .022, DH - .006), (0, .022, DH - .006)], [u[1], u[0], u[3], u[2]])
    for s in (-1, 1): m.rod((-w + .07, s * .02, 1.0), (-w + .07, s * .06, 1.0), .012, "steel"); m.rod((-w + .07, s * .058, 1.0), (-w + .07, s * .085, 1.0), .027, "steel", 14); m.box(-w + .035, -w + .105, *sorted((s * .022, s * .027)), .92, 1.08, "steel")
    return m.build("SM_Den_Door")
def card():  # 화투 한 장. 앞면은 위(+z), 그림 칸은 재질의 타일 값으로 고른다
    m = M(); m.box(-.5 * .076, .5 * .076, -.5 * .117, .5 * .117, 0, .0022, "white", "td"); a, b = .038, .0585
    m.q([(-a, -b, .0022), (a, -b, .0022), (a, b, .0022), (-a, b, .0022)], [(0, 0), (1, 0), (1, 1), (0, 1)], HWATU); m.q([(-a, b, 0), (a, b, 0), (a, -b, 0), (-a, -b, 0)], hw(20), FLOOR); ob = m.build("SM_Den_Card"); ob.data.materials[[x.name.split(".")[0] for x in ob.data.materials].index("M_Den_Floor")] = bpy.data.materials.new("M_Den_CardBack"); return ob
def book():
    m = M(); m.box(-.075, .075, -.105, .105, 0, .012, "paper", "t"); m.q([(-.077, -.107, .0125), (.077, -.107, .0125), (.077, .107, .0125), (-.077, .107, .0125)], rc("book")); return m.build("SM_Den_Book")

def export(ob, name=None):
    bpy.ops.object.select_all(action="DESELECT"); ob.select_set(True); bpy.context.view_layer.objects.active = ob
    bpy.ops.export_scene.fbx(filepath=ART + (name or ob.name) + ".fbx", use_selection=True, apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS", axis_forward="-Z", axis_up="Y", bake_space_transform=True, mesh_smooth_type="FACE", use_triangles=True, add_leaf_bones=False, path_mode="STRIP", object_types={"MESH"})
if __name__ == "__main__":
    bpy.ops.wm.read_factory_settings(use_empty=True); r = M(); shell(r); props(r); obs = [r.build("SM_Den_Room"), door(), card(), book()]
    json.dump(r.col, open(HERE + "_den_colliders.json", "w"))
    for o in obs: export(o); print("@@", o.name, sum(len(p.vertices) - 2 for p in o.data.polygons), [m.name for m in o.data.materials], tuple(round(q, 2) for q in o.dimensions))
    for i, o in enumerate(obs[1:]): o.location = (-1.5 - i, 0, 0)
    bpy.ops.wm.save_as_mainfile(filepath=HERE + "SM_Den_Room.blend")
