# 길가의 초록발 킥보드와 자전거, 자전거 보관대, 주소판과 CCTV와 전봇대 띠를 만드는 블렌더 스크립트. 탈것은 앞이 -Y, 바닥 가운데가 원점이다
import bpy, math, json, sys, random
R = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"; HERE = R + "ArtSource/Blend/Environment/"; ART = R + "Assets/05. Art/Models/Environment/"
B = {"__name__": "street"}; _p = HERE + "build_street.py"; exec(compile(open(_p, encoding="utf-8").read(), _p, "exec"), B)
J = json.load(open(HERE + "_street_props_atlas.json"))
PROP, STEEL = 1, 2  # Mesh의 기본 재질 칸이 1이다
from _street_data import VACANT
def uv(k):
    x, y, w, h = J[k]; a = 1.5 if w > 40 else 12
    return [((x + a) / 2048, 1 - (y + h - a) / 2048), ((x + w - a) / 2048, 1 - (y + h - a) / 2048), ((x + w - a) / 2048, 1 - (y + a) / 2048), ((x + a) / 2048, 1 - (y + a) / 2048)]
def norm(v): l = math.sqrt(sum(q * q for q in v)) or 1; return tuple(q / l for q in v)
def cross(a, b): return (a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0])
class Mesh(B["Mesh"]):
    def b(self, x0, x1, y0, y1, z0, z1, k, skip="", mat=PROP): self.box(x0, x1, y0, y1, z0, z1, uv(k), skip, mat)
    def pipe(self, pts, r, k, n=8, mat=PROP, loop=False, cap=True):  # 부드러운 관
        N = len(pts); T = [norm([pts[(i + 1) % N if loop else min(N - 1, i + 1)][q] - pts[i - 1 if loop else max(0, i - 1)][q] for q in range(3)]) for i in range(N)]
        s = norm(cross(T[0], (0, 0, 1) if abs(T[0][2]) < .9 else (0, 1, 0))); rings = []
        for p, t in zip(pts, T):
            d = sum(a * b for a, b in zip(s, t)); s = norm([a - d * b for a, b in zip(s, t)]); u = cross(s, t); ns = [tuple(math.cos(q * 2 * math.pi / n) * s[e] + math.sin(q * 2 * math.pi / n) * u[e] for e in range(3)) for q in range(n)]
            rings.append(([tuple(p[e] + r * v[e] for e in range(3)) for v in ns], ns))
        for i in range(N if loop else N - 1):
            (a, na), (b, nb) = rings[i], rings[(i + 1) % N]
            for q in range(n): e = (q + 1) % n; self.quad([a[e], a[q], b[q], b[e]], uv(k), mat, [na[e], na[q], nb[q], nb[e]])
        if cap and not loop: self.quad(rings[0][0], uv(k) * 4, mat); self.quad(rings[-1][0][::-1], uv(k) * 4, mat)
    def wheel(self, y, z, r, w, rim="light", spokes=0):  # 축이 X인 바퀴
        n = 18; ring = lambda q: [(0, y + q * math.cos(k * 2 * math.pi / n), z + q * math.sin(k * 2 * math.pi / n)) for k in range(n)]
        self.pipe(ring(r - w / 2), w / 2, "rubber", 6, loop=True)
        if spokes:
            self.pipe(ring(r - w * 1.05), w * .28, rim, 5, loop=True); self.pipe([(-.045, y, z), (.045, y, z)], .022, "grey", 8)
            for k in range(spokes): a = k * 2 * math.pi / spokes; self.pipe([(.018 * (-1) ** k, y, z), (0, y + (r - w) * math.cos(a), z + (r - w) * math.sin(a))], .0022, "steel", 3, cap=False)
        else:
            for s in (-1, 1): c = [(s * w * .3, p[1], p[2]) for p in ring(r - w * .75)]; self.quad(c if s > 0 else c[::-1], uv(rim) * 5)
def scooter():  # 서서 타는 공유 킥보드
    M = Mesh(); M.wheel(-.47, .115, .115, .05, "grey"); M.wheel(.42, .105, .105, .05, "grey")
    M.b(-.085, .085, -.27, .33, .1, .165, "lime"); M.flat(-.078, .078, -.26, .32, .168, [uv("deck")[i] for i in (3, 0, 1, 2)]); M.b(-.088, .088, -.27, .33, .085, .1, "ink")
    M.quad([(-.05, -.27, .165), (-.05, -.27, .1), (-.045, -.42, .27), (-.045, -.42, .33)], uv("lime")); M.quad([(.05, -.27, .1), (.05, -.27, .165), (.045, -.42, .33), (.045, -.42, .27)], uv("lime")); M.quad([(-.05, -.27, .1), (.05, -.27, .1), (.045, -.42, .27), (-.045, -.42, .27)], uv("limed")); M.quad([(-.05, -.27, .165), (-.045, -.42, .33), (.045, -.42, .33), (.05, -.27, .165)], uv("lime"))
    top, bot = (-.29, 1.06), (-.455, .25)  # 기둥. (y, z)
    f = lambda t: (bot[0] + (top[0] - bot[0]) * t, bot[1] + (top[1] - bot[1]) * t); (y0, z0), (y1, z1) = f(0), f(1); w, d = .042, .035
    P = [(-w, y0 - d, z0), (w, y0 - d, z0), (w, y0 + d, z0), (-w, y0 + d, z0)]; Q = [(-w * .8, y1 - d * .8, z1), (w * .8, y1 - d * .8, z1), (w * .8, y1 + d * .8, z1), (-w * .8, y1 + d * .8, z1)]
    for a, b, k in ((0, 1, "stem"), (1, 2, "lime"), (2, 3, "stem"), (3, 0, "lime")): M.quad([P[a], P[b], Q[b], Q[a]], uv(k))
    for s in (-.04, .04): M.pipe([(s, -.455, .3), (s, -.47, .115)], .013, "ink", 6)
    M.pipe([(0, y0, z0 - .03), (0, y0 + .004, z0 + .05)], .05, "ink", 10)
    M.pipe([(-.25, -.235, 1.13), (-.16, -.255, 1.13), (0, -.27, 1.105), (.16, -.255, 1.13), (.25, -.235, 1.13)], .014, "ink", 8)
    for s in (-1, 1): M.pipe([(s * .25, -.235, 1.13), (s * .155, -.256, 1.13)], .021, "rubber", 8); M.pipe([(s * .15, -.285, 1.12), (s * .235, -.29, 1.1)], .006, "grey", 5)
    M.b(-.05, .05, -.33, -.24, 1.05, 1.15, "ink"); M.quad([(-.04, -.262, 1.153), (.04, -.262, 1.153), (.04, -.322, 1.153), (-.04, -.322, 1.153)][::-1], uv("qr")); M.face(-.028, .028, 1.075, 1.12, -.333, uv("lamp"))
    M.quad([(-.05, .3, .165), (.05, .3, .165), (.05, .47, .24), (-.05, .47, .24)], uv("ink")); M.quad([(-.05, .47, .235), (.05, .47, .235), (.05, .3, .16), (-.05, .3, .16)], uv("ink")); M.quad([(.05, .475, .2), (-.05, .475, .2), (-.05, .472, .24), (.05, .472, .24)], uv("red"))
    for s in (-1, 1): M.b(min(s * .035, s * .05), max(s * .035, s * .05), .3, .44, .09, .12, "ink")
    M.pipe([(-.08, .02, .1), (-.16, .06, .012)], .009, "grey", 6); return M.build("SM_Env_KickScooter", MATS, SC)
def bike(name, c, share):  # 자전거. share면 바구니와 배터리가 달린 초록발 전기자전거다
    M = Mesh(); r = .3 if share else .33; a, b = -.52, .5; M.wheel(a, r, r, .045 if share else .034, "grey", 14); M.wheel(b, r, r, .045 if share else .034, "grey", 14); t = .03 if share else .017
    head, crank, seat = (-.34, .78), (.08, .27), (.2, .66)
    if share: M.pipe([(0, -.33, .7), (0, -.24, .5), (0, -.08, .36), (0, .08, .3)], .045, c, 10); M.pipe([(0, *crank), (0, *seat)], .03, c, 8); M.b(-.045, .045, .16, .3, .34, .62, "ink")
    else: M.pipe([(0, *head), (0, *crank)], t, c); M.pipe([(0, -.31, .7), (0, .19, .64)], t, c); M.pipe([(0, *crank), (0, *seat)], t, c)
    for s in (-1, 1): M.pipe([(s * .03, *crank), (s * .055, b, r)], .011, c, 6); M.pipe([(s * .02, .19, .6), (s * .055, b, r)], .009, c, 6); M.pipe([(s * .045, -.375, .62), (s * .05, a, r)], .013, "grey", 6)
    M.pipe([(-.05, -.375, .62), (.05, -.375, .62)], .014, "grey", 6); M.pipe([(0, -.38, .62), (0, -.3, .93)], .02, c, 8)
    M.pipe([(-.28, -.14, 1.0), (-.2, -.22, 1.0), (-.05, -.3, .95), (.05, -.3, .95), (.2, -.22, 1.0), (.28, -.14, 1.0)], .012, "grey", 7)
    for s in (-1, 1): M.pipe([(s * .29, -.13, 1.0), (s * .215, -.205, 1.0)], .018, "rubber", 7)
    M.pipe([(0, .2, .62), (0, .235, .84)], .014, "steel", 8); M.quad([(-.03, .08, .87), (.03, .08, .87), (.085, .34, .885), (-.085, .34, .885)], uv("rubber")); M.quad([(-.085, .34, .83), (.085, .34, .83), (.03, .08, .85), (-.03, .08, .85)], uv("rubber"))
    for p, q in (((-.03, .08), (-.085, .34)), ((.085, .34), (.03, .08)), ((.03, .08), (-.03, .08)), ((-.085, .34), (.085, .34))): M.quad([(*q, .85 if q[1] < .2 else .83), (*p, .85 if p[1] < .2 else .83), (*p, .87 if p[1] < .2 else .885), (*q, .87 if q[1] < .2 else .885)], uv("rubber")); 
    M.pipe([(-.05, *crank), (.05, *crank)], .03, "grey", 8); M.pipe([(.055, .08, .27), (.065, .2, .17)], .009, "grey", 5); M.pipe([(-.055, .08, .27), (-.065, -.04, .37)], .009, "grey", 5); M.b(.06, .14, .16, .24, .16, .18, "ink"); M.b(-.14, -.06, -.08, 0, .36, .38, "ink")
    M.pipe([(.05, .3, .28), (.16, .34, .012)], .009, "grey", 5)
    for y, z0, z1 in ((b, .1, 1.0),) + (((a, .1, .95),) if share else ()):  # 흙받이
        n = 8; q = [(y + (r + .025) * math.cos(math.pi * (z0 + (z1 - z0) * k / n)), r + (r + .025) * math.sin(math.pi * (z0 + (z1 - z0) * k / n))) for k in range(n + 1)]
        for u, v in zip(q, q[1:]): M.quad([(-.032, *v), (.032, *v), (.032, *u), (-.032, *u)][::-1], uv(c)); M.quad([(-.032, *v), (.032, *v), (.032, *u), (-.032, *u)], uv(c))
    if share:  # 바구니와 이름판
        x, y0, y1, z0, z1 = .16, -.68, -.4, .7, .92; M.b(-x, x, y0, y1, z0, z0 + .012, "ink")
        for k in range(6): z = z0 + (z1 - z0) * k / 5; M.pipe([(-x, y0, z), (x, y0, z), (x, y1, z), (-x, y1, z)], .005, "ink", 4, loop=True)
        for k in range(7): q = -x + 2 * x * k / 6; [M.pipe([(q, y, z0), (q, y, z1)], .004, "ink", 3, cap=False) for y in (y0, y1)]
        for k in range(5): q = y0 + (y1 - y0) * k / 4; [M.pipe([(s * x, q, z0), (s * x, q, z1)], .004, "ink", 3, cap=False) for s in (-1, 1)]
        M.face(-.13, .13, .755, .85, y0 - .01, uv("logo")); M.quad([(.13, y0 - .009, .755), (-.13, y0 - .009, .755), (-.13, y0 - .009, .85), (.13, y0 - .009, .85)], uv("lime"))
        M.b(-.055, .055, .74, .8, .56, .68, "lime"); M.quad([(.045, .803, .57), (-.045, .803, .57), (-.045, .803, .67), (.045, .803, .67)], uv("qr")); M.b(-.03, .03, -.42, -.36, .62, .69, "lamp")
    else: M.b(-.03, .03, .74, .76, .56, .6, "red")
    return M.build(name, MATS, SC)
def rack(n=7, step=.45):  # 스테인리스 자전거 보관대. 앞바퀴를 두 관 사이에 끼운다
    M = Mesh(); L = (n - 1) * step / 2 + .16
    for y in (-.21, .19): M.b(-L, L, y - .03, y + .03, 0, .045, "steel", "d", STEEL)
    for s in (-1, 1): M.b(min(s * L, s * (L - .1)), max(s * L, s * (L - .1)), -.18, .16, 0, .042, "steel", "d", STEEL); [M.pipe([(s * (L - .05), y, .04), (s * (L - .05), y, .055)], .013, "red", 6) for y in (-.11, .1)]
    path = [(-.21, .04), (-.21, .4), (-.19, .47), (-.13, .52), (-.06, .53), (.12, .53), (.4, .63), (.47, .635), (.52, .6), (.52, .55), (.47, .51), (.27, .43), (.21, .38), (.19, .3), (.19, .04)]
    for k in range(n):
        x = (k - (n - 1) / 2) * step
        for s in (-.055, .055): M.pipe([(x + s, y, z) for y, z in path], .017, "steel", 8, STEEL); [M.pipe([(x + s, y, .045), (x + s, y, .06)], .027, "steel", 8, STEEL) for y in (-.21, .19)]
        for y, z in ((.5, .625), (.3, .445)): M.pipe([(x - .055, y, z), (x + .055, y, z)], .006, "steel", 5, STEEL, cap=False)
    return M.build("SM_Env_BikeRack", MATS, SC)
def plate(M, i, x, z, y=-.075, w=.34):  # 집 모양 건물번호판
    h = w * 220 / 210; x0, x1, zt = x - w / 2, x + w / 2, z + h; m = z + h * (1 - 62 / 220); p = [(x0, z), (x1, z), (x1, m), (x, zt), (x0, m)]; u = uv("addr%d" % i); (a, b), (c, d) = u[0], u[2]; g = lambda q, e: (a + (c - a) * (q - x0) / w, b + (d - b) * (e - z) / h)
    M.quad([(q, y - .012, e) for q, e in p], [g(q, e) for q, e in p])
    for (q, e), (s, t) in zip(p, p[1:] + p[:1]): M.quad([(s, y - .012, t), (q, y - .012, e), (q, y, e), (s, y, t)][::-1], uv("light"))
def dome(M, x, z, y=0):  # 벽에서 나온 흰 돔 CCTV
    M.b(x - .05, x + .05, y - .03, y, z - .06, z + .06, "white", "b"); M.b(x - .025, x + .025, y - .16, y - .03, z - .02, z + .02, "white", "b"); c = y - .17; M.tube(x, c, z - .05, z + .03, .075, .08, 14, uv("white")); n = 14
    prev = (.068, z - .05)
    for k in range(1, 5):
        a = k * math.pi / 8; q = (max(.001, .068 * math.cos(a)), z - .05 - .068 * math.sin(a))
        for i in range(n):
            t, e = i * 2 * math.pi / n, (i + 1) * 2 * math.pi / n; f = lambda s, w: (x + s[0] * math.cos(w), c + s[0] * math.sin(w), s[1]); g = lambda s, w: norm((s[0] * math.cos(w), s[0] * math.sin(w), s[1] - z + .05)); P = [(q, t), (q, e), (prev, e), (prev, t)]; M.quad([f(*v) for v in P], uv("lens"), PROP, [g(*v) for v in P])
        prev = q
    M.quad([(x + .075 * math.cos(-i * 2 * math.pi / n), c + .075 * math.sin(-i * 2 * math.pi / n), z - .049) for i in range(n)], uv("white") * 4)
def wrap(M, x, y, r, z0, z1, k, reps=2, n=16, a0=0, a1=1):  # 기둥을 감싸는 띠나 전단지
    U = uv(k); (u0, v0), (u1, v1) = U[0], U[2]
    for i in range(n):
        s, e = [2 * math.pi * (a0 + (a1 - a0) * q / n) for q in (i, i + 1)]; f0 = (i * reps / n) % 1; f1 = f0 + reps / n; a, b = u0 + (u1 - u0) * f0, u0 + (u1 - u0) * f1
        N = [(math.cos(q), math.sin(q), 0) for q in (s, e, e, s)]; M.quad([(x + r * v[0], y + r * v[1], z) for v, z in zip(N, (z0, z0, z1, z1))], [(a, v0), (b, v0), (b, v1), (a, v1)], PROP, N)
POLES = [(-33, 12.75), (-8, 12.75), (17, 12.75), (10.8, 20.95)]
def signs():  # 좌표는 유니티 (x, z)다
    M = Mesh(); rng = random.Random(4); D = {b["n"]: b for b in B["B"]}; n = 0
    for name, px, z, d, addr in [("OppA", -45, 23.7, 1, None), ("OppB", -25, 23.7, 1, 5), ("OppC", 2, 23.7, 1, 6), ("OppD", 15.4, 23.7, 1, 7), ("OwnB", -13.5, 8.1, -1, 4), ("OwnC", -27.5, 8.1, -1, None), ("OwnD", -37.5, 8.1, -1, None), ("OwnE", 16.6, 8.1, -1, 3), ("LowShop", 10.1, 8.1, -1, 2), ("OwnF", 23, 8.1, -1, None)]:
        M.at(px, z, d, 0); shops = D[name]["shops"]
        if addr is not None: plate(M, addr, shops[0]["x1"] if len(shops) > 1 else shops[0]["x0"] + .1, 1.75, w=.32 if len(shops) > 1 else .2)
        for j, s in enumerate(shops):
            if s.get("sign") in VACANT: continue
            a, b = s["x0"] + .2, s["x1"] - .2; L = b - a; c = a + L * (s["dr"] + s["dw"] / 2); n += 1
            if n % 2: M.face(c - .1, c + .1, 1.84, 2.113, .285, uv("hawk")) if n % 4 == 1 else M.face(c - .16, c + .16, 1.9, 2.08, .285, uv("cctv"))
            if n % 3 == 1: dome(M, s["x0"] + .12 if j % 2 else s["x1"] - .12, 2.45, -.06)
    L = math.hypot(6, 10); M.at(11.0, 23.7, 6 / L, 10 / L); plate(M, 8, 3.9, 2.2, -.005, .26)  # 화투방 철문 옆
    M.at(-4.5, 8.1, -1, 0); plate(M, 0, .35, 2.02, -.03, .3)  # 빌라
    M.at()
    for i, (x, y) in enumerate(POLES):
        [wrap(M, x, y, .183, .22 + .5 * k, .72 + .5 * k, "wrap", 1) for k in range(3)]; [wrap(M, x, y, .176, 1.78 + .02 * k, 2.08 + .02 * k, "flyer%d" % ((i + k) % 4), 1, 4, a + q, a + q + .2) for k, (a, q) in enumerate(((.62, 0), (.13, .02)))]
        for s in (1, -1) if i in (1, 2) else ():  # 길 이름판. 도로를 따라 양쪽에서 읽힌다
            y0 = y + .19; P = [(x + s * .012, y0, 2.75), (x + s * .012, y0 + .92, 2.75), (x + s * .012, y0 + .92, 2.98), (x + s * .012, y0, 2.98)]; P = P if s > 0 else [P[1], P[0], P[3], P[2]]; M.quad(P, uv("road%d" % (i % 2)))
        if i in (1, 2): M.b(x - .02, x + .02, y - .2, y + .2, 2.8, 2.93, "alum"); [M.b(x - .0115, x + .0115, y + .19, y + 1.11, z, z + .006, "alum") for z in (2.744, 2.98)]
    return M.build("SM_Env_StreetSigns", MATS, SC)
def export(ob):
    bpy.ops.object.select_all(action="DESELECT"); ob.select_set(True); bpy.context.view_layer.objects.active = ob
    bpy.ops.export_scene.fbx(filepath=ART + ob.name + ".fbx", use_selection=True, apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS", axis_forward="-Z", axis_up="Y", bake_space_transform=True, mesh_smooth_type="FACE", use_triangles=True, add_leaf_bones=False, path_mode="STRIP", object_types={"MESH"})
if __name__ == "__main__":
    bpy.ops.wm.read_factory_settings(use_empty=True); SC = bpy.context.scene; m = B["material"]("M_Env_StreetProps", "T_Env_StreetProps_BC.png"); st = bpy.data.materials.new("M_Env_Stainless"); st.diffuse_color = (.7, .7, .72, 1); MATS = [m, m, st]
    obs = [scooter(), bike("SM_Env_ShareBike", "lime", True), bike("SM_Env_BikeA", "blue", False), bike("SM_Env_BikeB", "red", False), rack(), signs()]
    for o in obs: export(o); print("@@", o.name, sum(len(p.vertices) - 2 for p in o.data.polygons), [q.name for q in o.data.materials], tuple(round(q, 2) for q in o.dimensions))
    for i, o in enumerate(obs[:-1]): o.location = (i * 1.3 if i < 4 else 7.5, 0, 0)
    obs[-1].location = (0, -40, 0); bpy.ops.wm.save_as_mainfile(filepath=HERE + "SM_Env_StreetLife.blend")
