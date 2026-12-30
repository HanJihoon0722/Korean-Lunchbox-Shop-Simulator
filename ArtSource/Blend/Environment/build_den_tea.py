# 화투방의 꽃무늬 쟁반(양은 주전자, 종이컵, 커피믹스 스틱)과 커피믹스 상자를 만드는 블렌더 스크립트. 앞은 -Y, 바닥 가운데가 원점이다
import bpy, math, json, random
HERE = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/ArtSource/Blend/Environment/"
D = {"__name__": "den"}; exec(compile(open(HERE + "build_den.py", encoding="utf-8").read(), HERE + "build_den.py", "exec"), D)
C = json.load(open(HERE + "_den_tea_atlas.json")); D["NAMES"][:2] = ["M_Den_TeaMetal", "M_Den_Tea"]; METAL, PAPER = 0, 1; TAU = 2 * math.pi
def rc(k, i=2): x, y, w, h = C[k]; return [((x + i) / 2048, 1 - (y + h - i) / 2048), ((x + w - i) / 2048, 1 - (y + h - i) / 2048), ((x + w - i) / 2048, 1 - (y + i) / 2048), ((x + i) / 2048, 1 - (y + i) / 2048)]
def at(k, u, v): U = rc(k); return (U[0][0] + (U[1][0] - U[0][0]) * u, U[0][1] + (U[2][1] - U[0][1]) * v)
flat = lambda k: [at(k, .5, .5)] * 4
def spin(m, x, y, prof, n, uv, mat, z=0):  # (반지름, 높이) 단면을 돌린다. uv(i / n, 단면 길이 비율, 자리)
    L = [0]
    for a, b in zip(prof, prof[1:]): L.append(L[-1] + math.dist(a, b))
    P = lambda i, j: (x + prof[j][0] * math.cos(i * TAU / n), y + prof[j][0] * math.sin(i * TAU / n), z + prof[j][1])
    for j in range(len(prof) - 1):
        for i in range(n):
            c = [(i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)]
            if prof[j][0] < 1e-6: c = c[1:]
            elif prof[j + 1][0] < 1e-6: c = c[:3]
            m.q([P(*e) for e in c], [uv(e[0] / n, L[e[1]] / L[-1], P(*e)) for e in c], mat, True)
def sweep(m, pts, rad, n, k, mat, caps=(1, 1), flatten=1):  # 휘는 관. 고리 방향이 갑자기 뒤집히지 않게 앞 고리를 이어받는다
    from mathutils import Vector as V
    P = [V(p) for p in pts]; s = None; R = []
    for i, p in enumerate(P):
        t = (P[min(i + 1, len(P) - 1)] - P[max(i - 1, 0)]).normalized(); s = (V((0, 1, 0)) if abs(t.y) < .9 else V((1, 0, 0))) if s is None else s; s = (s - t * s.dot(t)).normalized(); u = t.cross(s); r = rad[i] if isinstance(rad, (list, tuple)) else rad; R.append([tuple(p + (s * math.cos(q * TAU / n) * flatten + u * math.sin(q * TAU / n)) * r) for q in range(n)])
    for a, b in zip(R, R[1:]): [m.q([a[q], a[(q + 1) % n], b[(q + 1) % n], b[q]], flat(k), mat, True) for q in range(n)]
    if caps[0]: m.q(R[0][::-1], flat(k) * 4, mat)
    if caps[1]: m.q(R[-1], flat(k) * 4, mat)
    return R
def curve(pts, k=5):  # 점 사이를 매끈하게 잇는다
    E = [tuple(2 * a - b for a, b in zip(pts[0], pts[1]))] + list(pts) + [tuple(2 * a - b for a, b in zip(pts[-1], pts[-2]))]; o = []
    for a, b, c, d in zip(E, E[1:], E[2:], E[3:]): o += [tuple(.5 * (2 * q + (r - p) * t + (2 * p - 5 * q + 4 * r - s) * t * t + (3 * q - p - 3 * r + s) * t ** 3) for p, q, r, s in zip(a, b, c, d)) for t in [i / k for i in range(k)]]
    return o + [tuple(pts[-1])]
def kettle(m):  # 원점은 밑바닥 가운데. 주둥이와 손잡이가 한 줄(x)에 놓인다
    g = lambda u, t, p: at("gold", u, t)
    spin(m, 0, 0, [(0, 0), (.058, 0), (.066, .003), (.078, .018), (.085, .036), (.0865, .05), (.084, .066), (.077, .082), (.067, .095), (.058, .102), (.054, .104), (.054, .109), (.0575, .111), (.0575, .1135), (.05, .117), (.034, .122), (.016, .1255), (.008, .127), (.0065, .131), (.011, .1345), (.0135, .139), (.012, .1435), (.006, .1465), (0, .147)], 32, g, METAL)
    c = curve([(.07, 0, .04), (.093, 0, .052), (.108, 0, .078), (.12, 0, .108), (.142, 0, .124)], 4); n = len(c) - 1; R = sweep(m, c, [.021 - .0125 * (i / n) ** .7 for i in range(n + 1)], 14, "brass", METAL, (0, 0))
    e, h = c[-1], c[-2]; q = [tuple(e[i] + (p[i] - e[i]) * .72 - (e[i] - h[i]) * .25 for i in range(3)) for p in R[-1]]; [m.q([R[-1][i], R[-1][(i + 1) % 14], q[(i + 1) % 14], q[i]], flat("brass"), METAL, True) for i in range(14)]; m.q(q, flat("dark") * 4, METAL)
    for s in (-1, 1): sweep(m, [(s * .066, 0, .088), (s * .07, 0, .103), (s * .071, 0, .114)], .0052, 8, "brass", METAL, flatten=1.7); sweep(m, [(s * .071, -.0135, .11), (s * .071, .0135, .11)], .0032, 8, "brass", METAL)  # 어깨에 붙은 고리와 핀
    A = [(-.071 * math.cos(a), 0, .11 + .108 * math.sin(a) ** .8) for a in [math.pi * i / 22 for i in range(23)]]; sweep(m, A, .0026, 8, "brass", METAL); sweep(m, A[7:16], [.005, .0068, .0072, .0072, .0072, .0072, .0072, .0068, .005], 10, "black", PAPER)
def stick(m, x, y, z, a, back=0, sag=0):  # 납작한 스틱 한 봉. 양끝은 눌러 붙였다
    T = m.T; m.at(T[0] + x, T[1] + y, a, T[4] + z); L, W, nx, ny = .152, .017, 12, 4; k = "back" if back else "stick"
    f = lambda i, j: .0036 * max(0, 1 - abs(2 * i / nx - 1) ** 7) ** .6 * max(0, 1 - (2 * j / ny - 1) ** 2) ** .6
    w = lambda i: W * (1 if 0 < i < nx else 1.06); P = lambda i, j, s: ((i / nx - .5) * L, (j / ny - .5) * w(i), .0042 + s * (f(i, j) + .0003) + sag * (2 * i / nx - 1) ** 2)
    for i in range(nx):
        for j in range(ny): c = [(i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)]; m.q([P(*e, 1) for e in c], [at(k, e[0] / nx, e[1] / ny) for e in c], PAPER, True); m.q([P(*e, -1) for e in c[::-1]], [at("back", e[0] / nx, 1 - e[1] / ny) for e in c[::-1]], PAPER, True)
    rim = [(i, 0) for i in range(nx)] + [(nx, j) for j in range(ny)] + [(i, ny) for i in range(nx, 0, -1)] + [(0, j) for j in range(ny, 0, -1)]; [m.q([P(*a_, -1), P(*b, -1), P(*b, 1), P(*a_, 1)], flat("foil"), PAPER) for a_, b in zip(rim, rim[1:] + rim[:1])]; m.T = T
def cup(m, x, y, z, coffee): w = lambda u, t, p: at("white", .5, .5); spin(m, x, y, [(0, .003), (.023, .003), (.0245, 0), (.0335, .068), (.035, .0695), (.0345, .0715), (.0325, .071), (.0255, .012), (0, .012)], 20, w, PAPER, z); coffee and spin(m, x, y, [(.0308, .048), (0, .048)], 20, lambda u, t, p: at("coffee", .5, .5), PAPER, z)
def tray():
    m = D["M"](); r = .215; g = lambda u, t, p: at("tray", .5 + p[0] / r * .5, .5 + p[1] / r * .5)
    spin(m, 0, 0, [(0, .003), (r * .79, .003), (r * .825, .006), (r * .9, .025), (r * .935, .029), (r * .965, .031), (r * .99, .03), (r, .026), (r * .985, .0235), (r * .95, .026)][::-1], 48, g, METAL); spin(m, 0, 0, [(r * .95, .026), (r * .84, .0045), (r * .79, 0), (0, 0)][::-1], 48, lambda u, t, p: at("silver", .5, .5), METAL)
    T = m.T; m.at(-.07, .07, -2.5, .003); kettle(m); m.T = T; [cup(m, x, y, .003, q) for x, y, q in ((.1, .1, 1), (.135, .02, 0), (.03, .135, 1))]
    [stick(m, *q) for q in ((-.02, -.135, .003, .05, 0), (-.03, -.108, .003, -.02, 0), (.02, -.108, .0105, .42, 0), (-.075, -.085, .012, -.36, 1), (.085, -.075, .003, .75, 0))]; return m.build("SM_Den_TeaTray")
def carton():  # 커피믹스 상자. 뚜껑 이음이 살짝 들려 있다
    m = D["M"](); w, d, h = .105, .0875, .131 * 2; F = [((-w, -d), (w, -d), "front"), ((w, -d), (w, d), "side"), ((w, d), (-w, d), "front"), ((-w, d), (-w, -d), "side")]
    for (x0, y0), (x1, y1), k in F: m.q([(x0, y0, 0), (x1, y1, 0), (x1, y1, h), (x0, y0, h)], rc(k), PAPER)
    m.q([(-w, d, 0), (w, d, 0), (w, -d, 0), (-w, -d, 0)], flat("foil"), PAPER); m.q([(-w, -d, h), (w, -d, h), (w, d, h), (-w, d, h)], rc("top"), PAPER); return m.build("SM_Den_CoffeeBox")
if __name__ == "__main__":
    bpy.ops.wm.read_factory_settings(use_empty=True); obs = [tray(), carton()]; im = bpy.data.images.load(HERE.replace("ArtSource/Blend/Environment/", "Assets/05. Art/Models/Environment/") + "T_Den_Tea_BC.png")
    for q in bpy.data.materials:
        q.use_nodes = True; b = next(n for n in q.node_tree.nodes if n.type == "BSDF_PRINCIPLED"); t = q.node_tree.nodes.new("ShaderNodeTexImage"); t.image = im; q.node_tree.links.new(t.outputs[0], b.inputs["Base Color"]); b.inputs["Metallic"].default_value = .6 if "Metal" in q.name else 0; b.inputs["Roughness"].default_value = .4
    for o in obs: D["export"](o); print("@@", o.name, sum(len(p.vertices) - 2 for p in o.data.polygons), list(dict.fromkeys(o.data.materials[p.material_index].name for p in o.data.polygons)), tuple(round(q, 3) for q in o.dimensions))
    obs[1].location = (.4, 0, 0); bpy.ops.wm.save_as_mainfile(filepath=HERE + "SM_Den_TeaTray.blend")
