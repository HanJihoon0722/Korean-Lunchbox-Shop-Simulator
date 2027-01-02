# 설거지 알바를 하는 좁은 폐주방(방, 싱크대, 접시 공급기와 반납구, 살림)과 형광등, 문 유리, 접시, 스펀지를 만드는 블렌더 스크립트
# 플레이어는 문(y 0 벽) 앞에 서서 +y의 싱크대를 본다. x는 오른쪽, z는 위다. 원점은 문 쪽 벽 바닥의 가운데다
import bpy, math, json, random, sys
HERE = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/ArtSource/Blend/Environment/"; sys.path.insert(0, HERE)
import build_den as D
D.RC = json.load(open(HERE + "_job_atlas.json")); D.PAL = {"black", "rubber", "pipe", "wood", "white", "red", "yellow", "green", "blue", "brass", "cloth", "water"}
WALL, FLOOR, ATLAS, PLATE, LIGHT, GLASS = range(6); D.NAMES = ["M_Job_Wall", "M_Job_Floor", "M_Job_Atlas", "M_Job_Plate", "M_Job_Light", "M_Job_Glass"]
rc = D.rc; W, L, H = 1.8, 3.2, 2.45; R = random.Random(4)
class M(D.M):
    group = None; count = 0  # 맞닿은 다른 부품끼리 점이 합쳐지지 않게 부품마다 번호를 붙인다
    def q(s, p, uv, m=ATLAS, smooth=False): s.pid = getattr(s, "pid", []) + [s.group or 0] * len(p); super().q(p, uv, m, smooth)
    def part(s, f, *a, **k): M.count += 1; s.group = M.count; f(*a, **k); s.group = None
    def build(s, name):
        at, new, V = {}, [], []
        for v, g in zip(s.v, s.pid):
            k = (g, *(round(c, 5) for c in v))
            if k not in at: at[k] = len(V); V.append(v)
            new.append(at[k])
        F = [[new[i] for i in f] for f in s.f]; keep = [i for i, f in enumerate(F) if len(set(f)) == len(f)]; used = sorted({s.m[i] for i in keep}); me = bpy.data.meshes.new(name); me.from_pydata(V, [], [F[i] for i in keep]); uv = me.uv_layers.new(name="UVMap"); uv.data.foreach_set("uv", [c for i in keep for q in s.u[i] for c in q])
        for i in used: me.materials.append(bpy.data.materials.get(D.NAMES[i]) or bpy.data.materials.new(D.NAMES[i]))
        me.polygons.foreach_set("material_index", [used.index(s.m[i]) for i in keep]); me.polygons.foreach_set("use_smooth", [s.s[i] for i in keep]); me.update(); me.set_sharp_from_angle(angle=math.radians(50)); ob = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(ob); return ob
    def box(s, x0, x1, y0, y1, z0, z1, k, skip="", front=None, b=0): s.part(super().box, x0, x1, y0, y1, z0, z1, k, skip, front, ATLAS, b)
    def turn(s, x, y, prof, n, k, smooth=True): s.part(super().turn, x, y, prof, n, k, ATLAS, smooth)
    def rod(s, *a): s.part(super().rod, *a)

def dish(m, *a, **k): m.part(dish_, m, *a, **k)
def dish_(m, x, y, z, n=24, low=False, uv=True):  # 지름 23cm 접시. 앞면이 위다
    P = [(0, .004), (.062, .004), (.078, .0095), (.112, .021), (.115, .0195), (.08, .003), (.058, 0), (0, 0)] if not low else [(0, .004), (.07, .005), (.113, .021), (.07, 0), (0, 0)]
    C = [(math.cos(i * 2 * math.pi / n), math.sin(i * 2 * math.pi / n)) for i in range(n)]; f = lambda a: (.5 + a[0] / .234, .5 + a[1] / .234)
    for (r0, z0), (r1, z1) in zip(P, P[1:]):
        for i in range(n):
            a, b = C[i], C[(i + 1) % n]; p = [(r0 * a[0], r0 * a[1], z0), (r0 * b[0], r0 * b[1], z0), (r1 * b[0], r1 * b[1], z1), (r1 * a[0], r1 * a[1], z1)]
            if r0 < 1e-6: p = p[1:]
            elif r1 < 1e-6: p = p[:3]
            p = p[::-1]; m.q([(x + a, y + b, z + c) for a, b, c in p], [f(q) for q in p] if uv else [f(q) for q in p], PLATE, True)
def pile(m, x, y, z, n):
    for i in range(n): dish(m, x + R.uniform(-.004, .004), y + R.uniform(-.004, .004), z + i * .0062 - .0005, 14, True)
def shell(m):
    U = [(0, 0), (1, 0), (1, 1), (0, 1)]; e = L / (2 * W); V = [(0, 0), (e, 0), (e, 1), (0, 1)]; V2 = [(1 - e, 0), (1, 0), (1, 1), (1 - e, 1)]
    m.q([(-W, L, 0), (W, L, 0), (W, L, H), (-W, L, H)], U, WALL); m.part(m.q, [(W, 0, 0), (-W, 0, 0), (-W, 0, H), (W, 0, H)], U, WALL); m.q([(-W, 0, 0), (-W, L, 0), (-W, L, H), (-W, 0, H)], V2, WALL); m.q([(W, L, 0), (W, 0, 0), (W, 0, H), (W, L, H)], V, WALL)
    m.q([(-W, 0, 0), (W, 0, 0), (W, L, 0), (-W, L, 0)], U, FLOOR); m.q([(-W, L, H), (W, L, H), (W, 0, H), (-W, 0, H)], rc("ceil"))
    for a in ((-W - .2, -W, -.2, L + .2, 0, H), (W, W + .2, -.2, L + .2, 0, H), (-W, W, L, L + .2, 0, H), (-W, W, -.2, 0, 0, H), (-W, W, 0, L, -.2, 0), (-W, W, 0, L, H, H + .2)): m.hit(*a)
    for x0, x1, y0, y1, k in ((-W, W, L - .012, L, "dblr"), (-W, .38, 0, .012, "dfl"), (1.42, W, 0, .012, "dfr"), (-W, -W + .012, .012, L - .012, "dlfb"), (W - .012, W, .012, L - .012, "drfb")): m.box(x0, x1, y0, y1, 0, .1, "steelD", k)
DX0, DX1, DH = .45, 1.35, 2.05
def door(m):  # 문틀. 문짝과 유리는 흔들리게 따로 만든다
    for a in ((DX0 - .07, DX0, 0, .075, 0, DH + .07), (DX1, DX1 + .07, 0, .075, 0, DH + .07), (DX0, DX1, 0, .075, DH, DH + .07)): m.box(*a, "steelD", "d")
    m.q([(DX1, .004, .001), (DX0, .004, .001), (DX0, .004, DH), (DX1, .004, DH)], rc("black")); m.hit(DX0, DX1, 0, .06, 0, DH)
def leaf():  # 철문 문짝. 원점은 경첩 쪽 아래다
    m = M(); m.at(-DX1, 0); x0, x1, h = DX0 + .002, DX1 - .002, DH - .002; m.box(x0, x1, .006, .045, .012, h, "door", "bd"); g = (.62, 1.18, 1.18, 1.84)
    m.q([(x1, .045, .012), (x0, .045, .012), (x0, .045, h), (x1, .045, h)], rc("door"))
    for a in ((g[0] - .03, g[0], g[2] - .03, g[3] + .03), (g[1], g[1] + .03, g[2] - .03, g[3] + .03), (g[0], g[1], g[2] - .03, g[2]), (g[0], g[1], g[3], g[3] + .03)): m.box(a[0], a[1], .045, .06, a[2], a[3], "steelD", "f")
    m.rod((.53, .1, .92), (.53, .1, 1.12), .011, "steel"); [m.rod((.53, .045, z), (.53, .1, z), .009, "steel", 6) for z in (.93, 1.11)]; m.box(.5, .56, .045, .05, .8, .88, "brass", "f"); m.box(x0, x1, .045, .05, .012, .22, "rust", "f")
    for z in (.3, 1.1, 1.8): m.rod((DX1 - .005, .052, z), (DX1 - .005, .052, z + .1), .012, "steelD", 6)
    return m.build("SM_Job_Door")
def shards(src):  # 접시를 깨진 조각으로 가른다. 조각마다 원점은 제 가운데이고 UV는 접시와 같다
    import bmesh; from mathutils import Vector as V
    q = random.Random(9); S = [V((.03 + math.cos(t) * d, -.015 + math.sin(t) * d, 0)) for t, d in [(i * 1.05 + q.uniform(-.25, .25), q.uniform(.035, .055)) for i in range(6)] + [(i * .78 + .3 + q.uniform(-.2, .2), q.uniform(.085, .115)) for i in range(8)]]; out = []
    for i, a in enumerate(S):
        bm = bmesh.new(); bm.from_mesh(src.data)
        for j, b in enumerate(S):
            if i == j or not bm.faces: continue
            n = (b - a).normalized(); bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(a + b) / 2, plane_no=n, clear_outer=True, dist=1e-6)
            e = [x for x in bm.edges if x.is_boundary]
            if e: bmesh.ops.holes_fill(bm, edges=e, sides=0)
        if len(bm.faces) < 4: bm.free(); continue
        bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=2e-5); bmesh.ops.dissolve_degenerate(bm, edges=bm.edges, dist=2e-5); bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); uv = bm.loops.layers.uv.active
        for f in bm.faces:
            f.smooth = abs(f.normal.z) > .5
            for l in f.loops: l[uv].uv = (.5 + l.vert.co.x / .234 + l.vert.co.z * .02, .5 + l.vert.co.y / .234 + l.vert.co.z * .03)
        c = sum((v.co for v in bm.verts), V()) / len(bm.verts); [setattr(v, "co", v.co - c) for v in bm.verts]
        me = bpy.data.meshes.new("SM_Job_Shard%d" % (len(out) + 1)); bm.to_mesh(me); bm.free(); me.materials.append(src.data.materials[0]); o = bpy.data.objects.new(me.name, me); o.location = c; bpy.context.scene.collection.objects.link(o); out.append(o)
    return out
def sink(m):
    x0, x1, y0, y1, z = -.72, .72, 2.58, L, .88; a, b, c, d = -.44, .44, 2.67, 3.04
    for p in ((x0, x1, y0, c), (x0, x1, d, y1), (x0, a, c, d), (b, x1, c, d)): m.box(p[0], p[1], p[2], p[3], z - .035, z, "steel", "")
    t, f = z - .035, z - .27; B = rc("steelD")
    for p in ([(a, d, f), (b, d, f), (b, d, t), (a, d, t)], [(b, c, f), (a, c, f), (a, c, t), (b, c, t)], [(a, c, f), (a, d, f), (a, d, t), (a, c, t)], [(b, d, f), (b, c, f), (b, c, t), (b, d, t)], [(a, c, f), (b, c, f), (b, d, f), (a, d, f)]): m.q(p, B)
    m.q([(a, c, z - .13), (b, c, z - .13), (b, d, z - .13), (a, d, z - .13)], rc("water"))
    m.box(a - .01, b + .01, c - .01, c, f - .01, t, "steelD", "b"); m.box(a - .01, b + .01, d, d + .01, f - .01, t, "steelD", "f"); m.box(a - .01, a, c, d, f - .01, t, "steelD", "r"); m.box(b, b + .01, c, d, f - .01, t, "steelD", "l"); m.box(a - .01, b + .01, c - .01, d + .01, f - .015, f - .01, "steelD")
    m.box(x0, x1, y0 - .001, y0 + .02, z - .14, z - .035, "steel", "", b=0); m.box(x0, x1, L - .03, L, z, z + .24, "steel", "b", b=.008)
    for x in (x0 + .03, x1 - .03):
        for y in (y0 + .05, y1 - .05): m.rod((x, y, 0), (x, y, z - .03), .019, "steelD")
    m.box(x0 + .03, x1 - .03, y0 + .05, y1 - .05, .2, .225, "steelD"); m.hit(x0, x1, y0, y1, 0, z)
    F = [(0, L - .03, 1.0), (0, 3.08, 1.0), (0, 3.06, 1.02), (0, 3.06, 1.2), (0, 3.03, 1.27), (0, 2.96, 1.29), (0, 2.9, 1.26), (0, 2.88, 1.2)]; [m.rod(p, q, .012, "steel") for p, q in zip(F, F[1:])]
    for s, k in ((-1, "red"), (1, "blue")): m.rod((s * .11, L - .03, 1.0), (s * .11, 3.1, 1.0), .014, "steel"); m.rod((s * .11 - .035, 3.095, 1.0), (s * .11 + .035, 3.095, 1.0), .009, "steel", 6); m.rod((s * .11, 3.095, .965), (s * .11, 3.095, 1.035), .009, k, 6)
    m.rod((-.1, 2.86, .62), (-.1, 2.86, .225), .03, "pipe"); m.rod((-.1, 2.86, .2), (-.1, 2.86, .0), .03, "pipe")
    pile(m, -.45, 2.85, .225, 20); pile(m, .1, 2.82, .225, 11); pile(m, .6, 2.78, z, 6); m.turn(.36, 2.9, [(0, .225), (.13, .225), (.16, .42), (.15, .42), (.12, .24), (0, .24)], 16, "steelD")
def cabinet(m, s):  # 공급기와 반납구가 함께 쓰는 아래 몸통. s가 -1이면 왼쪽
    a, b = (-1.64, -.96) if s < 0 else (.96, 1.64); m.box(a, b, 2.6, L, .06, .94, "steel", "bd", b=.008); m.box(a + .03, b - .03, 2.64, L, 0, .06, "black", "bdt"); m.hit(a, b, 2.6, L, 0, .94); c = (a + b) / 2
    m.box(a + .06, b - .06, 2.592, 2.6, .16, .7, "steelD", "b"); m.box(c - .07, c + .07, 2.575, 2.592, .62, .645, "steel", "b"); m.q([(c - .1, 2.5905, .22), (c + .1, 2.5905, .22), (c + .1, 2.5905, .36), (c - .1, 2.5905, .36)], rc("grate", 0))
    return a, b, c
def hood(m, a, b, c, y, z1, mx, mz0, mz1, k="steel"):  # 구멍(가로 mx*2, 높이 mz0~mz1)이 난 윗몸통
    for p in ((a, c - mx, .94, z1), (c + mx, b, .94, z1), (c - mx, c + mx, mz1, z1), (c - mx, c + mx, .94, mz0)):
        if p[3] - p[2] > .001: m.box(p[0], p[1], y, L, p[2], p[3], k, "bd")
    m.q([(c - mx, L - .05, mz0), (c + mx, L - .05, mz0), (c + mx, L - .05, mz1), (c - mx, L - .05, mz1)], rc("black")); m.hit(a, b, y, L, .94, z1)
    for s in (-1, 1): m.box(c + s * mx - .012, c + s * mx + .012, y - .012, y, mz0 - .012, mz1, "steelD", "bt")
    m.box(c - mx, c + mx, y - .012, y, mz1, mz1 + .014, "steelD", "b")
def feeder(m):  # 롤러 위로 접시가 미끄러져 나온다
    a, b, c = cabinet(m, -1); hood(m, a, b, c, 2.93, 1.52, .17, .955, 1.2)
    for s in (-1, 1): m.box(c + s * .17 - .008, c + s * .17 + .008, 2.61, 2.93, .94, 1.0, "steelD", "d")
    for i in range(7): m.rod((c - .165, 2.64 + i * .048, .958), (c + .165, 2.64 + i * .048, .958), .012, "pipe")
    for i in range(7): x = c - .168 + i * .048; m.box(x, x + .045, 2.921 + (i % 2) * .004, 2.925 + (i % 2) * .004, 1.03 + R.uniform(-.01, .02), 1.2, "rubber", "t")
    m.rod((c, 3.05, 1.52), (c, 3.05, H), .1, "rust", 12); m.box(a + .05, a + .17, 2.918, 2.93, 1.3, 1.44, "black", "b")
def returner(m):  # 깨끗한 접시를 빨아들이는 반납구
    a, b, c = cabinet(m, 1); hood(m, a, b, c, 2.8, 1.52, .15, 1.0, 1.1, "steelD"); m.box(c - .16, c + .16, 2.66, 2.8, .975, .99, "steel", ""); m.box(c - .17, c + .17, 2.655, 2.665, .94, 1.0, "steel", "d")
    for s, z in ((0, 1.1), (1, 1.0)): m.box(c - .15, c + .15, 2.79, 2.797, z - (.022 if s == 0 else 0), z + (.022 if s else 0), "rubber", "t")
    m.rod((c, 3.0, 1.52), (c, 3.0, 2.0), .09, "steelD", 12); m.rod((c, 3.0, 2.0), (c, L, 2.1), .09, "steelD", 12); m.box(c - .1, c + .1, 2.79, 2.8, 1.22, 1.3, "black", "b")
def shelf(m):  # 왼쪽 벽 선반. 오래된 통과 냄비가 그대로 남아 있다
    for z in (.45, .95, 1.45): m.box(-W, -W + .32, .55, 1.95, z, z + .025, "steelD")
    for y in (.57, 1.93):
        for x in (-W + .015, -W + .305): m.rod((x, y, 0), (x, y, 1.75), .012, "rust", 6)
    m.hit(-W, -W + .32, .55, 1.95, 0, 1.75); x = -W + .16
    pot = lambda y, z, r, h, k: m.turn(x, y, [(0, z), (r, z), (r, z + h), (r + .008, z + h), (r + .008, z + h + .008), (r - .01, z + h + .008), (r - .01, z + .01), (0, z + .01)], 16, k)
    pot(.75, .475, .13, .17, "steelD"); pot(1.1, .475, .14, .11, "rust"); pot(1.7, .975, .12, .14, "steel"); pile(m, x, 1.45, .475, 17); pile(m, x, 1.75, .475, 9); pile(m, x, .74, .975, 13)
    for y, r, h, k in ((1.02, .05, .15, "brass"), (1.15, .045, .12, "green"), (1.28, .055, .17, "pipe"), (1.42, .045, .13, "red")): m.turn(x, y, [(0, .975), (r, .975), (r, .975 + h * .8), (r * .7, .975 + h * .88), (r * .7, .975 + h), (0, .975 + h)], 12, k)
    m.box(-W + .03, -W + .27, .62, .92, 1.475, 1.68, "wood"); m.box(-W + .05, -W + .28, 1.1, 1.34, 1.475, 1.6, "cloth", b=.02); pot(1.65, 1.475, .13, .1, "rust")
def right(m):  # 오른쪽 벽. 국자 걸이와 녹슨 장
    m.rod((W - .05, 1.95, 1.62), (W - .05, 2.5, 1.62), .009, "steelD", 6); [m.rod((W, y, 1.62), (W - .05, y, 1.62), .007, "steelD", 6) for y in (1.97, 2.48)]
    for i, y in enumerate((2.02, 2.13, 2.25, 2.38)):
        h = .3 + .04 * (i % 2); m.rod((W - .05, y, 1.63), (W - .05, y, 1.62 - h), .006, "steel", 6)
        if i % 2: m.box(W - .056, W - .044, y - .035, y + .035, 1.62 - h - .1, 1.62 - h, "steel")
        else: m.turn(W - .06, y, [(0, 1.62 - h - .05), (.035, 1.62 - h - .035), (.045, 1.62 - h), (.04, 1.62 - h), (.03, 1.62 - h - .03), (0, 1.62 - h - .043)], 10, "steel")
    m.box(W - .48, W, .85, 1.7, .05, 1.8, "rust", "rd", b=.01); m.hit(W - .48, W, .85, 1.7, 0, 1.8); [m.box(W - .46, W - .4, y, y + .06, 0, .05, "black") for y in (.87, 1.62)]
    for a, b in ((.87, 1.27), (1.285, 1.68)): m.box(W - .495, W - .48, a, b, .1, 1.76, "steelD", "r")
    for y in (1.22, 1.33): m.rod((W - .52, y, .95), (W - .52, y, 1.15), .009, "steel", 6); [m.rod((W - .49, y, z), (W - .52, y, z), .007, "steel", 5) for z in (.97, 1.13)]
    m.box(W - .42, W - .06, .95, 1.35, 1.8, 2.0, "wood"); m.turn(W - .22, 1.53, [(0, 1.8), (.11, 1.8), (.13, 1.93), (.12, 1.93), (.1, 1.81), (0, 1.81)], 14, "steelD")
def misc(m):
    m.q([(-.34, .006, 1.25), (-.64, .006, 1.25), (-.64, .006, 1.67), (-.34, .006, 1.67)], rc("poster", 0))
    m.turn(-1.45, .33, [(0, 0), (.11, 0), (.145, .27), (.135, .27), (.105, .015), (0, .015)], 16, "blue"); m.q([(-1.45 + math.cos(i * .785) * .128, .33 + math.sin(i * .785) * .128, .19) for i in range(8)], [D.part("water", .5 + .4 * math.cos(i * .785), .5 + .4 * math.sin(i * .785)) for i in range(8)]); m.hit(-1.6, -1.3, .18, .48, 0, .28)
    m.rod((-1.4, .36, .06), (-1.72, .03, 1.45), .012, "wood"); [m.rod((-1.41, .35, .1), (-1.41 + math.cos(i * .785) * .07, .35 + math.sin(i * .785) * .07, .025), .009, "cloth", 5) for i in range(8)]
    for i in range(9): x, y, a = .1 + R.uniform(-.22, .22), 1.0 + R.uniform(-.2, .25), R.uniform(0, 6); r = R.uniform(.018, .05); m.group = 900 + i; p = [(x + math.cos(a + t) * r * R.uniform(.6, 1), y + math.sin(a + t) * r * R.uniform(.6, 1)) for t in (0, 1.5, 2.9, 4.4)]; m.q([(u, v, .005 + i * .0013) for u, v in p], [(.5 + (u - x) * 4, .5 + (v - y) * 4) for u, v in p], PLATE); n = len(p); [m.q([(*p[k], .0), (*p[(k + 1) % n], .0), (*p[(k + 1) % n], .005 + i * .0013), (*p[k], .005 + i * .0013)], [(.5, .5), (.52, .5), (.52, .51), (.5, .51)], PLATE) for k in range(n)]; m.group = None
    for x, r in ((-.95, .035), (-.84, .022), (1.15, .045)): m.rod((x, 0, H - .09), (x, L, H - .09), r, "pipe"); [m.box(x - r - .01, x + r + .01, y, y + .03, H - .09 - r - .01, H, "rust") for y in (.6, 1.7, 2.7)]
    m.rod((-.84, 2.95, H - .09), (-.84, 2.95, 1.3), .016, "pipe"); m.rod((-.84, 2.95, 1.3), (-.84, L, 1.3), .016, "pipe"); m.rod((-.87, 2.95, 1.55), (-.81, 2.95, 1.55), .03, "red", 8)
    m.box(-.16, .16, 1.55, 1.87, 0, .007, "steelD", "d"); m.q([(-.14, 1.57, .0095), (.14, 1.57, .0095), (.14, 1.85, .0095), (-.14, 1.85, .0095)], rc("grate", 0))
    for x in (-.5, .5): m.rod((x, 2.3, H), (x, 2.3, H - .2), .004, "black", 5)
    m.box(-.62, .62, 2.245, 2.355, H - .235, H - .195, "white", b=.01); [m.box(s * .6 - .012, s * .6 + .012, 2.275, 2.325, H - .285, H - .235, "white") for s in (-1, 1)]  # 켜진 등의 몸통
    m.rod((-.35, .75, H), (-.35, .75, H - .06), .004, "black", 5); m.box(-.4, .75, .7, .8, H - .1, H - .06, "white"); m.rod((-.38, .75, H - .13), (.73, .75, H - .13), .013, "rubber", 8); [m.box(x - .012, x + .012, .73, .77, H - .155, H - .1, "white") for x in (-.385, .735)]  # 꺼진 등
def tube(): m = M(); n = 10; P = [(math.cos(i * 6.2832 / n) * .0135, math.sin(i * 6.2832 / n) * .0135) for i in range(n)]; [m.q([(-.588, *P[i]), (-.588, *P[(i + 1) % n]), (.588, *P[(i + 1) % n]), (.588, *P[i])][::-1], [(0, i / n), (0, (i + 1) / n), (1, (i + 1) / n), (1, i / n)], LIGHT, True) for i in range(n)]; return m.build("SM_Job_Tube")
def glass(): m = M(); m.q([(1.18, .051, 1.18), (.62, .051, 1.18), (.62, .051, 1.84), (1.18, .051, 1.84)], [(0, 0), (1, 0), (1, 1), (0, 1)], GLASS); return m.build("SM_Job_Glass")
def plate(): m = M(); dish(m, 0, 0, 0, 56); return m.build("SM_Job_Plate")
def sponge(): m = M(); m.box(-.046, .046, -.031, .031, 0, .01, "green", "t", b=0); m.box(-.046, .046, -.031, .031, .01, .036, "yellow", "d", b=.006); return m.build("SM_Job_Sponge")
if __name__ == "__main__":
    bpy.ops.wm.read_factory_settings(use_empty=True); r = M(); [f(r) for f in (shell, door, sink, feeder, returner, shelf, right, misc)]; obs = [r.build("SM_Job_Room"), leaf(), tube(), glass(), plate(), sponge()]
    json.dump(r.col, open(HERE + "_job_colliders.json", "w"))
    with open(HERE + "_job_slots.txt", "w") as f: [f.write(o.name + "|" + ",".join(dict.fromkeys(o.data.materials[p.material_index].name for p in o.data.polygons)) + "\n") for o in obs]
    for n, t in dict(M_Job_Wall="Wall", M_Job_Floor="Floor", M_Job_Atlas="Atlas", M_Job_Plate="Plate").items():
        k = bpy.data.materials[n]; k.use_nodes = True; i = k.node_tree.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(D.ART + "T_Job_%s_BC.png" % t); b = next(q for q in k.node_tree.nodes if q.type == "BSDF_PRINCIPLED"); k.node_tree.links.new(i.outputs[0], b.inputs["Base Color"])
    parts = shards(obs[-2]); bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in parts]; bpy.context.view_layer.objects.active = parts[0]
    bpy.ops.export_scene.fbx(filepath=D.ART + "SM_Job_Shards.fbx", use_selection=True, apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS", axis_forward="-Z", axis_up="Y", bake_space_transform=True, mesh_smooth_type="FACE", use_triangles=True, add_leaf_bones=False, path_mode="STRIP", object_types={"MESH"}); print("@@ 조각", len(parts), sum(len(p.vertices) - 2 for o in parts for p in o.data.polygons))
    for o in obs: D.export(o); print("@@", o.name, sum(len(p.vertices) - 2 for p in o.data.polygons), [q.name for q in o.data.materials], tuple(round(q, 3) for q in o.dimensions))
    sys.path[:0] = [HERE + "../../../.claude/skills/blender-asset-qa/scripts", HERE + "../../../.claude/skills/blender-core/scripts"]; import qa_check
    for o in obs + parts: q = qa_check.run(objects=[o.name], profile="game"); print("QA", o.name, q["pass"], len(q["errors"]), [e[:110] for e in q["errors"][:14]])
    for i, o in enumerate(obs[1:]): o.location = (3 + i, 0, 0)
    for o in parts: o.location.x += 3; o.location.y += 1
    bpy.ops.wm.save_as_mainfile(filepath=HERE + "SM_Job_Room.blend")
