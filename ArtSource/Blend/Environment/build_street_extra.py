# 거리의 쓰레기봉투, 맨홀, 볼링핀 간판, 화단의 풀과 나무를 만드는 블렌더 스크립트. 바닥 가운데가 원점이고, 화단 풀은 유니티 (x, z)를 그대로 쓴다
import bpy, math, os, random, sys
from mathutils import Matrix, Vector as V, noise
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
           manhole(S.material("M_Env_Manhole", "T_Env_Manhole_BC.png", "T_Env_Manhole_N.png")), pin(S.material("M_Env_BowlingPin", "T_Env_Pin_BC.png")), powerbox(S.material("M_Env_PowerBox", "T_Env_PowerBox_BC.png", "T_Env_PowerBox_N.png"))] + plants(S.material("M_Env_Shrub", "T_Env_Shrub_BC.png", alpha=True))
    for o in obs: export(o); print("NEW", o.name, sum(len(p.vertices) - 2 for p in o.data.polygons), [round(d, 2) for d in o.dimensions], "min z %.3f" % min(v.co.z for v in o.data.vertices))
    for i, o in enumerate(obs[:9]): o.location = (i * 1.2, -4, 0)
    bpy.ops.wm.save_as_mainfile(filepath=HERE + "SM_Env_StreetExtra.blend")
