# 유선 전화기 모델(몸체, 수화기, 늘어진 줄, 당겨진 줄)을 만드는 블렌더 스크립트. 앞은 -Y, 단위는 m
import bpy, math, os
from mathutils import Vector
HERE = os.path.dirname(os.path.abspath(__file__))
TEX = os.path.join(HERE, "../../../Assets/05. Art/Models/Equipment/T_Equip_Phone_BC.png")
W, D, F0, B0 = .172, .218, .03, .056  # 폭, 깊이, 앞 높이, 뒤 높이
SLOPE = math.atan((B0 - F0) / D); top = lambda y: F0 + (B0 - F0) * (y + D / 2) / D
WHITE, GREY, BLACK, SPK = 12, 13, 14, 15
cell = lambda i, u=.5, v=.5: ((i % 4 + u) / 4, 1 - (i // 4 + 1 - v) / 4)
flat = lambda i: (cell(i, .06, .06))  # 단색 칸 귀퉁이

class Mesh:
    def __init__(s): s.v, s.f, s.uv, s.sm = [], [], [], []
    def face(s, pts, uvs, smooth=True):
        n = len(s.v); s.v += [tuple(p) for p in pts]; s.f.append(range(n, n + len(pts))); s.uv.append(uvs if isinstance(uvs, list) else [uvs] * len(pts)); s.sm.append(smooth)
    def loft(s, rings, sw, caps=(True, True)):  # sw: 고리 사이마다의 색 칸
        n = len(rings[0])
        for a, b, c in zip(rings, rings[1:], sw):
            for i in range(n): j = (i + 1) % n; s.face([a[i], a[j], b[j], b[i]], flat(c))
        if caps[0]: s.face(rings[0][::-1], flat(sw[0]))
        if caps[1]: s.face(rings[-1], flat(sw[-1]))
    def build(s, name, mat, sc, angle=38):
        me = bpy.data.meshes.new(name); me.from_pydata(s.v, [], [tuple(f) for f in s.f]); uv = me.uv_layers.new(name="UVMap")
        for p, us in zip(me.polygons, s.uv):
            for li, u in zip(p.loop_indices, us): uv.data[li].uv = u
        me.materials.append(mat); ob = bpy.data.objects.new(name, me); sc.collection.objects.link(ob)
        import bmesh
        bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5); bmesh.ops.dissolve_degenerate(bm, edges=bm.edges, dist=1e-5)
        for f in bm.faces: f.smooth = True
        for e in bm.edges: e.smooth = len(e.link_faces) == 2 and e.calc_face_angle(0) < math.radians(angle)
        bm.to_mesh(me); bm.free(); return ob

def rrect(w, d, r, z, cx=0, cy=0, n=5):  # 모서리가 둥근 사각 고리. z는 (x, y)의 함수
    out = []
    for qx, qy, a0 in ((1, 1, 0), (-1, 1, 90), (-1, -1, 180), (1, -1, 270)):
        for k in range(n):
            a = math.radians(a0 + 90 * k / (n - 1)); x = cx + qx * (w / 2 - r) + r * math.cos(a); y = cy + qy * (d / 2 - r) + r * math.sin(a); out.append(Vector((x, y, z(x, y))))
    return out

def oval(cx, cy, rx, ry, n): return [(cx + rx * math.cos(2 * math.pi * k / n), cy + ry * math.sin(2 * math.pi * k / n)) for k in range(n)]

def button(M, cx, cy, rx, ry, h, c, n=12, art=False):  # 윗면 경사를 따라 솟은 타원 버튼
    P = oval(cx, cy, rx, ry, n); q = [(cx + (x - cx) * .86, cy + (y - cy) * .86) for x, y in P]
    a = [Vector((x, y, top(y) - .001)) for x, y in P]; b = [Vector((x, y, top(y) + h * .6)) for x, y in P]; t = [Vector((x, y, top(y) + h)) for x, y in q]
    M.loft([a, b, t], [c, c], (False, False))
    M.face(t, [cell(c, .5 + (x - cx) / rx * .46, .5 + (y - cy) / rx * .46) for x, y in q] if art else flat(c))

def body(mat, sc):
    M = Mesh(); T = lambda dz: (lambda x, y: top(y) + dz)
    M.loft([rrect(W - .01, D - .01, .014, lambda x, y: 0), rrect(W, D, .018, lambda x, y: .003), rrect(W, D, .018, lambda x, y: .013)], [GREY, GREY], (True, False))
    M.loft([rrect(W, D, .018, lambda x, y: .013), rrect(W + .003, D + .003, .019, lambda x, y: .0145), rrect(W + .002, D + .002, .019, T(-.007)), rrect(W - .003, D - .003, .017, T(-.0018)), rrect(W - .012, D - .012, .013, T(0))], [WHITE] * 4, (False, True))
    for cy, h in ((.076, .014), (-.076, .014)): M.loft([rrect(.05, .042, .008, T(-.001), -.056, cy), rrect(.046, .038, .008, T(h), -.056, cy)], [GREY], (False, True))  # 수화기 받침
    for i in range(12): button(M, .0 + i % 3 * .0265 + .001, .034 - i // 3 * .0235, .0112, .0085, .0035, i, art=True)
    button(M, .058, -.079, .0115, .0115, .002, SPK, 16, art=True)
    for y in (-.066, -.084): button(M, .0, y, .0085, .0042, .003, GREY, 10)
    button(M, .034, .079, .0215, .0078, .002, GREY, 14)
    return M.build("SM_Equip_PhoneBody", mat, sc)

def handset(mat, sc):  # 원점은 수화기 가운데 밑. 몸체 위에서는 경사만큼 기울여 놓는다
    M = Mesh(); L = .104; rings = []; n = 5
    for k in range(17):
        t = -1 + k / 8; e = abs(t); end = max(0, (e - .86) / .14); w = .05 - .008 * (1 - e ** 3) - .014 * end ** 2
        hi = .05 - .012 * e ** 2 - .012 * end ** 2; lo = .021 * (1 - min(1, max(0, (e - .42) / .2)) ** 2 * (3 - 2 * min(1, max(0, (e - .42) / .2)))) + .004 * end ** 2; y = t * L; r = min(.011, (hi - lo) * .42)
        rings.append([Vector((p.x, y, p.y)) for p in ((Vector((q.x, q.y + (hi + lo) / 2, 0))) for q in rrect(w, hi - lo, r, lambda x, z: 0, n=n))])
    N = len(rings[0])
    for a, b in zip(rings, rings[1:]):
        for i in range(N):
            j = (i + 1) % N; low = (a[i].z + a[j].z) / 2 < min(p.z for p in a) + .006
            M.face([a[i], b[i], b[j], a[j]], flat(GREY if low else WHITE))
    M.face(rings[0], flat(WHITE)); M.face(rings[-1][::-1], flat(WHITE))
    return M.build("SM_Equip_PhoneHandset", mat, sc, 50)

def coil(path, turns, r, wire, name, mat, sc, steps=6, sides=3):  # path(0~1)를 감아 도는 꼬인 줄
    M = Mesh(); N = turns * steps; C = [path(i / N) for i in range(N + 1)]; P = []; side = Vector((0, 0, 1))
    for i, c in enumerate(C):
        d = (C[min(N, i + 1)] - C[max(0, i - 1)]).normalized(); u = d.cross(side); u = u.normalized() if u.length > .1 else d.cross(Vector((1, 0, 0))).normalized(); v = d.cross(u); a = 2 * math.pi * i / steps; k = min(1, i / steps, (N - i) / steps); P.append(c + (u * math.cos(a) + v * math.sin(a)) * r * k)
    rings = []
    for i, p in enumerate(P):
        d = (P[min(N, i + 1)] - P[max(0, i - 1)]).normalized(); u = d.cross((C[i] - p) if (C[i] - p).length > 1e-5 else Vector((.1, .2, 1))).normalized(); v = d.cross(u); rings.append([p + (u * math.cos(2 * math.pi * k / sides) + v * math.sin(2 * math.pi * k / sides)) * wire for k in range(sides)])
    M.loft(rings, [BLACK] * N); return M.build(name, mat, sc, 180)

def bez(P):
    def f(t):
        n = len(P) - 1; return sum((Vector(p) * math.comb(n, i) * (1 - t) ** (n - i) * t ** i for i, p in enumerate(P)), Vector())
    return f

def main():
    sc = bpy.data.scenes.get("전화기") or bpy.data.scenes.new("전화기")
    m = bpy.data.materials.new("M_Equip_Phone"); m.use_nodes = True; nt = m.node_tree; b = next(n for n in nt.nodes if n.type == "BSDF_PRINCIPLED"); t = nt.nodes.new("ShaderNodeTexImage"); t.image = bpy.data.images.load(os.path.abspath(TEX), check_existing=True); nt.links.new(t.outputs[0], b.inputs["Base Color"]); b.inputs["Roughness"].default_value = .4
    B = body(m, sc); H = handset(m, sc)
    # 놓인 수화기 앞 끝에서 나와 왼쪽 바닥으로 늘어졌다가 몸체 왼쪽 뒤로 들어간다
    R = coil(bez([(-.056, -.106, .046), (-.06, -.17, .05), (-.125, -.185, -.03), (-.13, -.07, .014), (-.135, .03, .014), (-.083, .045, .009)]), 36, .0052, .0017, "SM_Equip_PhoneCord", m, sc)
    S = coil(lambda t: Vector((0, -.25 * t, 0)), 36, .0052, .0017, "SM_Equip_PhoneCordTaut", m, sc)
    return sc, [B, H, R, S]
