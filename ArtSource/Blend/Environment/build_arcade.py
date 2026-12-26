# 두 층짜리 학원 상가(복도, 계단, 가게 앞면, 태권도장 안)를 만드는 스크립트. 유니티 좌표로 적고 블렌더 좌표로 옮긴다. 충돌 상자와 조명 자리는 json으로 남긴다
import bpy, bmesh, json, math, random, os
from mathutils import Vector

HERE = os.path.dirname(os.path.abspath(__file__)) if "__file__" in globals() else "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/ArtSource/Blend/Environment"
UV = json.load(open(HERE + "/_arcade_atlas.json"))
MATS = ["M_Env_Arcade", "M_Env_Terrazzo", "M_Env_TerrazzoDark", "M_Env_ArcadeGlass", "M_Env_ArcadeSticker", "M_Env_ArcadeLight", "M_Env_ArcadeB", "M_Env_ArcadeBSticker", "M_Env_StoneWall", "M_Env_ArcadeC", "M_Env_ArcadeD", "M_Env_ArcadeView", "M_Env_ArcadePhoto", "M_Env_Porcelain", "M_Env_WcWater"]
ATLAS, TER, DARK, GLASS, STICK, LIGHT, ATLB, STICKB, STONE, ATLC, ATLD, VIEW, PHOTO, PORC, WATER = range(15)
UV["street"] = [0, 0, 1, 1, 0]  # _arcade_view_texture.py가 만든 한 장. 빛을 받지 않는 재질(VIEW)로만 쓴다
UV.update(json.load(open(HERE + "/_arcade_photo.json")))  # _arcade_photo_texture.py가 만든 사진과 안내판
UV.update(porcelain=[0, 0, 1, 1, 5], water=[0, 0, 1, 1, 6])  # 그림 없이 재질의 색만 쓰는 도기와 물
page = lambda name, mat=0: (ATLC if name in SW else (ATLAS, ATLB, ATLC, ATLD, PHOTO, PORC, WATER)[UV[name][4]]) if mat == 0 else STICKB if mat == 4 and UV[name][4] else mat  # 그림이 든 장에 맞는 재질을 고른다
SW = {k[3:]: v for k, v in UV.items() if k.startswith("sw:")}  # 색 이름마다 1m짜리 질감
GRAIN = ("wood", "dwood", "chrome", "frame", "door", "dark", "grey", "rail", "gold", "kraft")  # 결이 있는 것은 긴 쪽을 따라간다
ASSETS = json.load(open(HERE + "/_arcade_assets.json")); uvr = random.Random(5)
H2, CEIL, W = 3.2, 2.7, 2.4
rnd = random.Random(7)
V = lambda x, y, z: Vector((x, y, z))
B = lambda p: Vector((-p.x, -p.z, p.y))


class Mesh:
    def __init__(s, name): s.name = name; s.bm = bmesh.new(); s.ul = s.bm.loops.layers.uv.new("UVMap"); s.col = []; s.lights = []

    # 보는 쪽에서 왼아래, 오른아래, 오른위, 왼위 차례로 준다
    def quad(s, a, b, c, d, mat, uv):
        if mat == ATLAS and isinstance(uv, str) and uv in SW: return s.surf(a, b, c, d, uv)
        f = s.bm.faces.new([s.bm.verts.new(B(p)) for p in (a, b, c, d)]); f.material_index = page(uv, mat) if isinstance(uv, str) else mat
        if isinstance(uv, str): r = UV[uv]; uv = [(r[0], r[1]), (r[2], r[1]), (r[2], r[3]), (r[0], r[3])]
        for l, t in zip(f.loops, uv): l[s.ul].uv = t

    # 실제 크기대로 질감을 입힌 면. 1m가 넘으면 나눠서 잇는다
    def surf(s, a, b, c, d, name):
        if name in GRAIN and (d - a).length > (b - a).length * 1.1: a, b, c, d = b, c, d, a
        R = SW[name]; lu, lv = max((b - a).length, (c - d).length), max((d - a).length, (c - b).length)
        if lu < 1e-5 or lv < 1e-5: return
        P = lambda u, v: a.lerp(b, u).lerp(d.lerp(c, u), v); cut = lambda l: [i for i in range(int(l - .02) + 1)] + [l]; U, W_ = cut(lu), cut(lv); ou, ov = (uvr.random() * (1 - lu) if lu < 1 else 0), (uvr.random() * (1 - lv) if lv < 1 else 0)
        for u0, u1 in zip(U, U[1:]):
            for v0, v1 in zip(W_, W_[1:]):
                f = s.bm.faces.new([s.bm.verts.new(B(P(u / lu, v / lv))) for u, v in ((u0, v0), (u1, v0), (u1, v1), (u0, v1))]); f.material_index = ATLC; w, h = min(1, u1 - u0), min(1, v1 - v0)
                for l, (x, y) in zip(f.loops, ((0, 0), (w, 0), (w, h), (0, h))): l[s.ul].uv = (R[0] + (R[2] - R[0]) * (x + ou), R[1] + (R[3] - R[1]) * (y + ov))

    # 에셋팩에서 고른 모델을 놓는다. c는 바닥 가운데, 앞면은 yaw가 가리키는 쪽이다
    def asset(s, name, c, yaw=0, k=1, col=True):
        A = ASSETS[name]; kx, ky, kz = k if isinstance(k, tuple) else (k, k, k); a = math.radians(yaw); r = V(math.cos(a), 0, math.sin(a)); n = V(r.z, 0, -r.x); vs = [s.bm.verts.new(B(c + r * (x * kx) + V(0, y * ky, 0) + n * (z * kz))) for x, y, z in A["v"]]; es = set()
        for li, uv in A["f"]:
            try: f = s.bm.faces.new([vs[i] for i in li])
            except ValueError: continue
            f.material_index = ATLD; f.smooth = True; f.normal_update(); es |= set(f.edges)
            for l, t in zip(f.loops, uv): l[s.ul].uv = t
        for e in es:
            if len(e.link_faces) == 2 and e.calc_face_angle(0) > .6: e.smooth = False
        for v in vs:
            if not v.link_faces: s.bm.verts.remove(v)
        if col:
            W_, H, D = A["size"][0] * kx, A["size"][1] * ky, A["size"][2] * kz; X = (abs(W_ * math.cos(a)) + abs(D * math.sin(a))) / 2; Z = (abs(W_ * math.sin(a)) + abs(D * math.cos(a))) / 2; s.solid((c.x - X, c.y, c.z - Z), (c.x + X, c.y + H, c.z + Z))

    # 두께가 있는 판. 네 점은 앞에서 본 차례다
    def plate(s, q, th, front, edge, back=None):
        a, b, c, d = q; o = -(b - a).cross(d - a).normalized() * th; A, B_, C, D = (p - o for p in q); s.quad(a, b, c, d, ATLAS, front); s.quad(B_, A, D, C, ATLAS, back or edge)
        for p1, p2, p3, p4 in ((b, B_, C, c), (A, a, d, D), (d, c, C, D), (A, B_, b, a)): s.quad(p1, p2, p3, p4, ATLAS, edge)

    # 돌판 벽. 한 장이 가로 3.6m, 세로 2.7m이고 y0에서 줄을 시작한다
    def stone(s, a, b, c, d, y0): e = b - a; g = (lambda p: p.x) if abs(e.x) > abs(e.z) else (lambda p: p.z); k = 1 if g(b) > g(a) else -1; s.quad(a, b, c, d, STONE, [(k * g(p) / 3.6, (p.y - y0) / 2.7) for p in (a, b, c, d)])

    # 여섯 면을 가진 상자. 축은 right, up, normal이고 o는 가운데 아래 뒷면이다. skip에 적은 면은 만들지 않는다
    def obox(s, o, r, u, n, w, h, d, pal, mat=ATLAS, skip="", col=False):
        soft = mat == ATLAS and pal in SW and min(w, h, d) >= .028; c = min(.006, min(w, h, d) * .14) if soft else 0; C = o + u * (h / 2) + n * (d / 2); ax = ((r, w / 2), (u, h / 2), (n, d / 2)); names = {(2, 1): "f", (2, -1): "b", (0, 1): "r", (0, -1): "l", (1, 1): "t", (1, -1): "d"}; on = {k for k, v in names.items() if v not in skip}
        def face(p, out, uv=pal):
            s.quad(*(p if (p[1] - p[0]).cross(p[2] - p[1]).dot(out) < 0 else [p[1], p[0], p[3], p[2]]), mat, uv)
        P = lambda e: C + sum((ax[i][0] * e[i] for i in range(3)), V(0, 0, 0))
        for (i, g) in on:
            j, k = ((0, 1), (2, 1), (0, 2))[(2, 0, 1).index(i)]; q = []
            for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1)): e = [0, 0, 0]; e[i] = g * ax[i][1]; e[j] = a * (ax[j][1] - (c if (j, a) in on else 0)); e[k] = b * (ax[k][1] - (c if (k, b) in on else 0)); q.append(P(e))
            face(q, ax[i][0] * g)
        if not soft: return
        for (i, g) in on:   # 모서리를 깎아 빛이 한 줄 걸리게 한다
            for (j, f) in on:
                if j <= i: continue
                k = 3 - i - j; q = []
                for m_, z in ((0, -1), (1, -1), (1, 1), (0, 1)): e = [0, 0, 0]; e[i] = g * (ax[i][1] - (c if m_ else 0)); e[j] = f * (ax[j][1] - (0 if m_ else c)); e[k] = z * (ax[k][1] - (c if (k, z) in on else 0)); q.append(P(e))
                face(q, ax[i][0] * g + ax[j][0] * f)

    # 축에 맞춘 상자(최소, 최대). 앞을 -z로 본다
    def box(s, mn, mx, pal, mat=ATLAS, skip="", col=True):
        c = V((mn[0] + mx[0]) / 2, mn[1], mx[2]); s.obox(c, V(1, 0, 0), V(0, 1, 0), V(0, 0, -1), mx[0] - mn[0], mx[1] - mn[1], mx[2] - mn[2], pal, mat, skip)
        if col: s.solid(mn, mx)

    def solid(s, mn, mx): s.col.append([list(map(float, mn)), list(map(float, mx))])

    def tri_floor(s, x0, x1, z0, z1, y, mat=TER, up=True):
        k = .5; p = [(x0, z0), (x1, z0), (x1, z1), (x0, z1)]
        if not up: p = [p[0], p[3], p[2], p[1]]
        s.quad(*[V(a, y, b) for a, b in p], mat, [(a * k, b * k) for a, b in p])

    def ceil(s, x0, x1, z0, z1, y): s.quad(V(x0, y, z1), V(x1, y, z1), V(x1, y, z0), V(x0, y, z0), ATLAS, "ceil")

    def cyl(s, c, r, h, pal, n=12, r2=None, axis="y"):
        r2 = r if r2 is None else r2; e = dict(y=(V(1, 0, 0), V(0, 0, 1), V(0, 1, 0)), x=(V(0, 1, 0), V(0, 0, 1), V(1, 0, 0)), z=(V(1, 0, 0), V(0, 1, 0), V(0, 0, 1)))[axis]
        P = lambda i, q, t: c + e[0] * math.cos(i / n * 6.28318) * q + e[1] * math.sin(i / n * 6.28318) * q + e[2] * t
        s.rings([[P(i, q, t) for i in range(n)] for q, t in ((r, 0), (r2, h)) if True], pal, [c, c + e[2] * h]); mid = B(c + e[2] * (h / 2))
        for q, t in ((r, 0), (r2, h)):
            if q > .001: s.cap([P(i, q, t) for i in range(n)], pal, mid)

    def cap(s, pts, pal, mid):
        f = s.bm.faces.new([s.bm.verts.new(B(p)) for p in pts]); f.normal_update(); f.material_index = page(pal); R = SW.get(pal) or UV[pal]
        if f.normal.dot(f.calc_center_median() - mid) < 0: f.normal_flip()
        c = f.calc_center_median(); a = (f.verts[0].co - c).normalized(); b = f.normal.cross(a); q = lambda v: min(1, max(0, .5 + v))
        for l in f.loops: l[s.ul].uv = (R[0] + (R[2] - R[0]) * q((l.vert.co - c).dot(a)), R[1] + (R[3] - R[1]) * q((l.vert.co - c).dot(b)))

    # 고리를 이어 매끈한 옆면을 만든다. axis는 고리마다의 가운데다. 색 이름이면 실제 크기대로, 그림이면 한 장을 두른다
    def rings(s, rs, pal, axis, out=None):
        R = SW.get(pal) or UV[pal]; real = pal in SW
        if real and axis and not out:   # 긴 관은 1m마다 나눈다
            a, b = [rs[0]], [axis[0]]
            for j in range(1, len(rs)):
                k = max(1, math.ceil((rs[j][0] - rs[j - 1][0]).length - .02))
                for i in range(1, k + 1): a.append([p.lerp(q, i / k) for p, q in zip(rs[j - 1], rs[j])]); b.append(axis[j - 1].lerp(axis[j], i / k))
            rs, axis = a, b
        vs = [[s.bm.verts.new(B(p)) for p in ring] for ring in rs]; n = len(rs[0]); circ = max(sum((g[i] - g[i - 1]).length for i in range(n)) for g in rs); L = [(rs[j + 1][0] - rs[j][0]).length for j in range(len(rs) - 1)]; tot = max(1e-6, sum(L)); cu = min(1, circ) if real else 1; ou = uvr.random() * (1 - cu); at = 0
        for j in range(len(rs) - 1):
            h = min(1, L[j]) if real else L[j] / tot; v0 = (at if at + h <= 1 else 0) if real else at; at = v0 + h
            for i in range(n):
                k = (i + 1) % n; f = s.bm.faces.new((vs[j][i], vs[j][k], vs[j + 1][k], vs[j + 1][i])); f.smooth = True; f.material_index = page(pal); f.normal_update(); mid = (rs[j][i] + rs[j][k] + rs[j + 1][k] + rs[j + 1][i]) / 4
                co = {vs[j][i]: (i / n, v0), vs[j][k]: ((i + 1) / n, v0), vs[j + 1][k]: ((i + 1) / n, v0 + h), vs[j + 1][i]: (i / n, v0 + h)}
                d = out(mid, j) if out else mid - (axis[j] + axis[j + 1]) / 2
                if f.normal.dot(B(d)) < 0: f.normal_flip()
                for l in f.loops:
                    x, y = co[l.vert]; x = ou + x * cu; x, y = (y, x) if pal in GRAIN else (x, y); l[s.ul].uv = (R[0] + (R[2] - R[0]) * x, R[1] + (R[3] - R[1]) * y)

    # 옆모습(반지름, 높이)을 돌려 만든다. 꺾인 곳은 끊어 각을 살린다
    def lathe(s, c, prof, pal, n=16):
        P = lambda i, q: c + V(math.cos(i / n * 6.28318) * q[0], q[1], math.sin(i / n * 6.28318) * q[0])
        for a, b in zip(prof, prof[1:]):
            dr, dh = b[0] - a[0], b[1] - a[1]
            if min(a[0], b[0]) < .001:
                q = a if a[0] > b[0] else b; s.cap([P(i, q) for i in range(n)], pal, B(c + V(0, q[1], 0) - V(0, 1 if dr < 0 else -1, 0))); continue
            s.rings([[P(i, q) for i in range(n)] for q in (a, b)], pal, None, lambda m_, j: ((m_ - c) * V(1, 0, 1).length * 0 + V(m_.x - c.x, 0, m_.z - c.z).normalized() * dh + V(0, -dr, 0)))

    # 점들을 잇는 둥근 관
    def tube(s, pts, r, pal, n=6):
        q = [pts[0]]  # 꺾이는 곳은 둥글게 돌린다. 한 점에서 꺾으면 관이 납작해진다
        for a, p, b in zip(pts, pts[1:], pts[2:]):
            x, y = a - p, b - p
            if x.length < 1e-5 or y.length < 1e-5 or x.angle(y) > 2.7: q.append(p); continue
            f = min(r * 3.2, x.length * .45, y.length * .45); x, y = p + x.normalized() * f, p + y.normalized() * f; q += [x.lerp(p, t).lerp(p.lerp(y, t), t) for t in (0, .33, .67, 1)]
        pts = q + [pts[-1]]; rs = []
        for i, p in enumerate(pts):
            d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized(); a = d.cross(V(0, 1, 0) if abs(d.y) < .9 else V(1, 0, 0)).normalized(); b = d.cross(a); rs.append([p + a * math.cos(k / n * 6.28318) * r + b * math.sin(k / n * 6.28318) * r for k in range(n)])
        for i in range(1, len(rs)):  # 꺾일 때 고리가 비틀리지 않게 가장 가까운 점부터 잇는다
            k = min(range(n), key=lambda q: (rs[i][q] - pts[i] - rs[i - 1][0] + pts[i - 1]).length); rs[i] = rs[i][k:] + rs[i][:k]
            if (rs[i][1] - pts[i] - rs[i - 1][1] + pts[i - 1]).length > (rs[i][-1] - pts[i] - rs[i - 1][1] + pts[i - 1]).length: rs[i] = [rs[i][0]] + rs[i][:0:-1]
        s.rings(rs, pal, pts); s.cap(rs[0], pal, B(pts[1])); s.cap(rs[-1], pal, B(pts[-2]))

    def done(s):
        me = bpy.data.meshes.new(s.name); s.bm.to_mesh(me); s.bm.free(); o = bpy.data.objects.new(s.name, me); return o


class Wall:
    # 벽 한 면. o는 보는 쪽에서 왼쪽 끝 바닥, n은 벽에서 복도로 나오는 방향이다
    def __init__(s, m, o, n): s.m, s.o, s.n = m, o, n; s.r = V(-n.z, 0, n.x); s.u = V(0, 1, 0)
    def p(s, t, h, d=0.0): return s.o + s.r * t + s.u * h + s.n * d
    def panel(s, t, h, w, hh, d, uv, mat=ATLAS): s.m.quad(s.p(t - w / 2, h, d), s.p(t + w / 2, h, d), s.p(t + w / 2, h + hh, d), s.p(t - w / 2, h + hh, d), mat, uv)
    def slab(s, t, h, w, hh, d, pal, d0=0.0, skip="b", col=False):
        o = s.p(t, h, d0); s.m.obox(o, s.r, s.u, s.n, w, hh, d, pal, skip=skip)
        if col:
            a, b = s.p(t - w / 2, h, d0), s.p(t + w / 2, h + hh, d0 + d); s.m.solid([min(a[i], b[i]) for i in range(3)], [max(a[i], b[i]) for i in range(3)])
    def board(s, t, h, w, hh, uv, frame="frame", d=.03): s.slab(t, h, w + .05, hh + .05, d, frame); s.panel(t, h + .025, w, hh, d + .002, uv)
    def base(s, t0, t1): s.slab((t0 + t1) / 2, 0, t1 - t0, .1, .015, "base")
    def frame(s, t, w, h0, h1, pal, d=.05, th=.05):
        for x in (-1, 1): s.slab(t + x * (w / 2 + th / 2), h0, th, h1 - h0, d, pal)
        s.slab(t, h1, w + 2 * th, th, d, pal)
        if h0 > .05: s.slab(t, h0 - th, w + 2 * th, th, d + .03, pal)

    def door(s, t, pal="door", no=None, w=.92, h=2.06):
        # 창과 눌린 판을 그린 문짝, 손잡이, 도어 클로저
        s.frame(t, w, 0, h, "frame", d=.07); s.slab(t, .01, w, h - .01, .036, pal, skip="bf"); s.panel(t, .01, w, h - .01, .036, "door_" + pal); f = lambda a, y, d: s.p(t + a, y, d)
        s.slab(t + w * .4, .92, .045, .2, .042, "chrome", skip="b"); s.m.tube([f(w * .4, 1.04, .04), f(w * .4, 1.04, .085), f(w * .4 - .03, 1.04, .092), f(w * .4 - .13, 1.035, .092)], .01, "chrome", 8)
        s.slab(t - w * .2, h - .13, .24, .055, .08, "grey", skip="b"); s.m.tube([f(-w * .1, h - .07, .06), f(w * .16, h - .05, .13), f(w * .02, h + .02, .07)], .008, "grey", 5)
        for y in (.3, 1.0, 1.75): s.slab(t - w / 2 + .005, y, .02, .09, .045, "chrome", skip="b")
        if no: s.board(t - w / 2 - .27, 1.55, .32, .144, no, d=.012)


def mm(a, b): return [min(a[i], b[i]) for i in range(3)], [max(a[i], b[i]) for i in range(3)]


def floors(m, y, middle):
    # 걸어다니는 곳을 칸으로 나눠, 벽에서 b 안쪽만 짙은 돌로 깐다. 길이 갈라지는 곳에서는 띠가 모서리를 따라 돈다
    b = .22; walk = [(-9, 24, 12, 12 + W), (0, 24, 0, W)] + [(x, x + W, 0, 14) for x in (0, 10.8, 21.6) if x != 10.8 or middle]; ok = lambda x, z: any(p < x < q and r_ < z < t for p, q, r_, t in walk)
    xs = sorted({0, b, 24 - b, 24} | {v for x in (0, 10.8, 21.6) for v in (x, x + b, x + W - b, x + W)}); zs = sorted({0, b, W - b, W, 12, 12 + b, 12 + W - b, 12 + W})
    for x0, x1 in zip(xs, xs[1:]):
        for z0, z1 in zip(zs, zs[1:]):
            c, d = (x0 + x1) / 2, (z0 + z1) / 2
            if x1 - x0 < 1e-6 or z1 - z0 < 1e-6 or not ok(c, d): continue
            ex, ez = (x1 - x0) / 2 + .01, (z1 - z0) / 2 + .01; edge = any(not ok(c + i * ex, d + j * ez) for i in (-1, 0, 1) for j in (-1, 0, 1)) and (min(x1 - x0, z1 - z0) < b + .01); m.tri_floor(x0, x1, z0, z1, y, DARK if edge else TER); m.ceil(x0, x1, z0, z1, y + CEIL)


def lamp(m, x, z, y, along):
    a, b = (.6, .15) if along == "x" else (.15, .6)
    m.box((x - a - .03, y + CEIL - .05, z - b - .03), (x + a + .03, y + CEIL, z + b + .03), "white", skip="td", col=False)
    m.quad(V(x - a, y + CEIL - .051, z + b), V(x + a, y + CEIL - .051, z + b), V(x + a, y + CEIL - .051, z - b), V(x - a, y + CEIL - .051, z - b), LIGHT, "ceil")


def shell(m, y, middle):
    # 두 줄 복도(A는 z 0부터, B는 z 12부터)와 잇는 복도
    floors(m, y, middle)
    blocks = [(W, 10.8), (10.8 + W, 21.6)] if middle else [(W, 21.6)]
    T = y + CEIL
    for a, b in blocks:
        m.solid((a, y, W), (b, T, 12))
        for q in (((b, W), (a, W)), ((a, 12), (b, 12)), ((a, W), (a, 12)), ((b, 12), (b, W))):
            (p1, p0) = q; m.stone(V(p0[0], y, p0[1]), V(p1[0], y, p1[1]), V(p1[0], T, p1[1]), V(p0[0], T, p0[1]), y)
    m.solid((-5.4, y - .3, -9.4), (24.4, y, 19))if y < 1 else None
    for x in range(3, 24, 4): lamp(m, x, 1.2, y, "x"); lamp(m, x, 13.2, y, "x"); m.lights += [[x, y + 1.75, 1.2], [x, y + 1.75, 13.2]] if x % 8 == 3 or x == 23 else []
    for x in (1.2, 12, 22.8):
        if x != 12 or middle:
            for z in (5, 9.4): lamp(m, x, z, y, "z")
            m.lights.append([x, y + 1.75, 7.2])
    # 천장 배관과 전선. 잇는 복도의 가는 관은 큰 덕트에서 갈라져 나온다
    ceilingworks(m, y, 0, 24, 1.2, -1, "rail" if middle else "white"); ceilingworks(m, y, 0, 24, 13.2, 1, "rail" if middle else "white")
    for x in (.55, 11.35, 22.15):
        if x > 11 and x < 12 and not middle: continue
        for o, r_, c in ((0, .055, "rail"), (.16, .03, "red"), (1.35, .025, "grey")): m.cyl(V(x + o, T - .1, .73), r_, 12.94, c, 10, axis="z")
        for z in (3.4, 5.9, 8.4, 10.9): m.box((x - .07, T - .17, z), (x + .24, T - .155, z + .03), "chrome", col=False); m.box((x + .08, T - .16, z), (x + .095, T, z + .03), "chrome", skip="td", col=False)
        sag(m, V(x + 1.5, T - .03, 3 + x * .05), V(x + 1.6, T - .03, 6.2), .16); sag(m, V(x + 1.6, T - .03, 6.2), V(x + 1.45, T - .03, 9.6), .22, "dark")


# 바깥벽: openings는 뚫을 곳(시작, 끝, 높이)
def outer(m, y, wall, length, openings, thick=.2):
    t = 0
    for a, b, h in sorted(openings) + [(length, length, 0)]:
        if a > t:
            m.stone(wall.p(t, 0), wall.p(a, 0), wall.p(a, CEIL), wall.p(t, CEIL), y); wall.base(t, a); wall.slab((t + a) / 2, 0, a - t, CEIL, thick, "white", d0=-thick, skip="fbtdrl", col=True)
        if b > a and h < CEIL: m.stone(wall.p(a, h), wall.p(b, h), wall.p(b, CEIL), wall.p(a, CEIL), y); wall.slab((a + b) / 2, h, b - a, CEIL - h, thick, "white", d0=-thick, skip="fbrlt", col=True)
        if b > a:
            for x, s_ in ((a, 1), (b, -1)):  # 뚫린 곳의 옆면
                p = [wall.p(x, 0, 0), wall.p(x, 0, -thick), wall.p(x, h, -thick), wall.p(x, h, 0)]
                m.stone(*(p if s_ > 0 else [p[1], p[0], p[3], p[2]]), y)
        t = b


# 유리로 안이 들여다보이는 가게. 방은 벽 뒤로 depth만큼 들어간다
def glassfront(m, wall, a, b, depth, floor, walls, no, stick, door_at, height=CEIL, gap=False):
    y = wall.o.y; c = (a + b) / 2; T = .2
    P = lambda t, h, d: wall.p(t, h, -T - d)
    U = lambda t, d: (t * .5, d * .5)
    m.quad(P(a, .002, -T), P(b, .002, -T), P(b, .002, depth), P(a, .002, depth), TER if floor == "ter" else ATLAS, [U(a, 0), U(b, 0), U(b, depth), U(a, depth)] if floor == "ter" else floor)
    m.quad(P(a, height, depth), P(b, height, depth), P(b, height, -T if height <= 2.45 else 0), P(a, height, -T if height <= 2.45 else 0), ATLAS, "ceil")
    m.quad(P(a, 0, depth), P(b, 0, depth), P(b, height, depth), P(a, height, depth), ATLAS, walls)
    m.quad(P(a, 0, 0), P(a, 0, depth), P(a, height, depth), P(a, height, 0), ATLAS, walls); m.quad(P(b, 0, depth), P(b, 0, 0), P(b, height, 0), P(b, height, depth), ATLAS, walls)
    m.quad(P(b, 2.4, 0), P(a, 2.4, 0), P(a, height, 0), P(b, height, 0), ATLAS, walls)
    for q in ((a - .2, a), (b, b + .2)): m.solid(*mm(P(q[0], 0, 0), P(q[1], height, depth)))
    m.solid(*mm(P(a, 0, depth), P(b, height, depth + .2)))
    # 틀과 유리
    D = .95; posts = [a + .03, door_at - D / 2 - .03, door_at + D / 2 + .03, b - .03]
    for t in posts: wall.slab(t, 0, .06, 2.4, .08, "frame", d0=-.14, skip="td")
    wall.slab(c, 2.08, b - a, .06, .08, "frame", d0=-.14, skip="rl"); wall.slab(c, 2.36, b - a, .04, .08, "frame", d0=-.14, skip="rl")
    for g0, g1 in ((posts[0], posts[1]), (posts[2], posts[3])):
        if g1 - g0 < .1: continue
        for d in (-.095, -.105):
            q = [wall.p(g0, .06, d), wall.p(g1, .06, d), wall.p(g1, 2.08, d), wall.p(g0, 2.08, d)]; m.quad(*(q if d > -.1 else [q[1], q[0], q[3], q[2]]), GLASS, "sky")
        wall.slab((g0 + g1) / 2, 0, g1 - g0, .06, .08, "frame", d0=-.14, skip="rld"); m.solid(*mm(wall.p(g0, 0, -.14), wall.p(g1, 2.4, -.06)))
    m.solid(*mm(wall.p(a, 2.08, -.14), wall.p(b, 2.4, -.06)))
    q = [wall.p(a, 2.14, -.1), wall.p(b, 2.14, -.1), wall.p(b, 2.36, -.1), wall.p(a, 2.36, -.1)]; m.quad(*q, GLASS, "sky")
    big = (posts[2], posts[3]) if posts[3] - posts[2] > posts[1] - posts[0] else (posts[0], posts[1]); w = min(1.9, big[1] - big[0] - .2)
    wall.panel(sum(big) / 2, 1.05, w, w * (200 / 900 if stick == "glassDojo" else 160 / 700), -.088, stick, STICK)
    if not gap:
        q = [wall.p(door_at - D / 2, .02, -.1), wall.p(door_at + D / 2, .02, -.1), wall.p(door_at + D / 2, 2.08, -.1), wall.p(door_at - D / 2, 2.08, -.1)]; m.quad(*q, GLASS, "sky")
        wall.slab(door_at + D * .38, .9, .03, .3, .06, "chrome", d0=-.09, skip=""); m.solid(*mm(q[0] - wall.n * .03, q[2] + wall.n * .03))
    m.lights.append([*(P(c, height - .9, depth / 2))])
    return P


# --- 복도 소품 ---
def leaf(m, b, a, l, w, up, droop, img, n=6):
    # 휘어지는 잎 한 장. 가운데 맥을 따라 살짝 접혀 있고 양면이다
    q = V(math.cos(a), 0, math.sin(a)); r = V(-q.z, 0, q.x); L = []
    for i in range(n + 1): t = i / n; c = b + q * (l * (1 - up) * t + l * droop * t * t * .5) + V(0, l * (up * t * 1.5 - droop * t * t), 0); k = w / 2 * max(.04, math.sin(3.1416 * min(1, .12 + .88 * t) ** .8)); L.append((c - r * k + V(0, k * .5, 0), c, c + r * k + V(0, k * .5, 0)))
    R = UV[img]
    for side in (1, -1):
        vs = [[m.bm.verts.new(B(p)) for p in row] for row in L]
        for i in range(n):
            for j in (0, 1):
                k = [(i, j), (i, j + 1), (i + 1, j + 1), (i + 1, j)][::side]; f = m.bm.faces.new([vs[x][y] for x, y in k]); f.smooth = True; f.material_index = ATLC
                for lp, (x, y) in zip(f.loops, k): lp[m.ul].uv = (R[0] + (R[2] - R[0]) * y / 2, R[1] + (R[3] - R[1]) * x / n)


def plant(m, x, y, z, s=1.0):
    # 팩의 토분에 심은 화초. 길게 늘어지는 것과 줄기에 넓은 잎이 달리는 것이 번갈아 나온다
    m.asset("planter_pot_mp_1_full", V(x, y, z), rnd.uniform(0, 90), 1.55 * s); b = V(x, y + .29 * s, z)
    if int(x * 10 + z * 10) % 2:
        for i in range(20): leaf(m, b + V(rnd.uniform(-.03, .03), 0, rnd.uniform(-.03, .03)) * s, i * 2.4 + rnd.uniform(-.3, .3), rnd.uniform(.42, .68) * s, rnd.uniform(.04, .06) * s, .8 - i * .018, .35 + i * .035, "leafA")
    else:
        for k in range(3):
            a = k * 2.1; e = b + V(math.cos(a) * .06, .55 + k * .12, math.sin(a) * .06) * s; m.tube([b, b.lerp(e, .5) + V(.015, 0, .01), e], .009 * s, "dwood", 6)
            for i in range(8): t = .25 + i * .1; leaf(m, b.lerp(e, min(1, t)), a + i * 2.4, rnd.uniform(.2, .28) * s, rnd.uniform(.085, .115) * s, .45 + i * .04, .5, "leafB", 5)
    m.solid((x - .17 * s, y, z - .17 * s), (x + .17 * s, y + .9 * s, z + .17 * s))


def chair(m, x, y, z, pal="blue", s=1.0, back=1): m.asset({"red": "Chair28", "blue": "Chair27", "yellow": "Chair41", "green": "Chair38"}.get(pal, "Chair05"), V(x, y, z), 0 if back > 0 else 180, s * .92)


def desk(m, x, y, z, w=.9, d=.5, h=.68, pal="wood"): m.asset("Table06" if w > .8 else "Table03", V(x, y, z), 0, (w / 1.19, h / .72, d / .73))


def wet(m, x, y, z, w):
    # 접이식 노란 안내판. 두 판이 꼭대기 손잡이에서 맞물린다
    c, r, n, u, h = V(x, y, z), V(1, 0, 0), V(0, 0, -1), V(0, 1, 0), .6
    for g in (1, -1): a, b, k = r * (w * g), n * (.16 * g), n * (.013 * g); m.plate([c - a + b, c + a + b, c + a + k + u * h, c - a + k + u * h], .018, "wetsign", "yellow")
    m.obox(c + u * (h - .012) - n * .018, r, u, n, w * 2 + .012, .035, .036, "yellow"); m.tube([c - r * .05 + u * (h + .015), c - r * .05 + u * (h + .06), c + r * .05 + u * (h + .06), c + r * .05 + u * (h + .015)], .008, "yellow"); m.tube([c + n * .1 + u * .22, c - n * .1 + u * .22], .004, "black", 5)
    m.solid((x - w, y, z - .16), (x + w, y + h, z + .16))


def yawof(w): return math.degrees(math.atan2(w.r.z, w.r.x))
def put(w, t, name, k=1, h=0, d0=.03, turn=0, col=True):
    # 팩 모델을 벽에 등지고 놓는다
    kz = k[2] if isinstance(k, tuple) else k; w.m.asset(name, w.p(t, h, d0 + ASSETS[name]["size"][2] * kz / 2), yawof(w) + turn, k, col)


def bench(w, t, pal="wood", L=1.5): put(w, t, "Chair39", (L / 1.56, .85, .72))


def shoe(m, c, yaw, pal, s=1.0, sole="white", lace=True):
    # 신발 한 짝. 밑창, 앞코로 낮아지는 몸통, 발목 입구, 끈
    a = math.radians(yaw); f, q, u = V(math.cos(a), 0, math.sin(a)), V(-math.sin(a), 0, math.cos(a)), V(0, 1, 0); L = .27 * s; n = 12
    W_ = lambda t: (.030 + .014 * math.sin(3.14 * max(0, t - .35) / .75)) * s * math.sqrt(max(.02, 1 - max(0, (.14 - t) / .14, (t - .8) / .2) ** 2))
    TS = (0, .04, .14, .35, .6, .8, .9, .96, 1); out = [(t, W_(t), g) for t, g in [(i, 1) for i in TS] + [(i, -1) for i in TS[-2:0:-1]]]; O = lambda e, y: [c + f * (L * (t - .5) * (1 + e * .04)) + q * (w * g * (1 + e * .12)) + u * (y * s) for t, w, g in out]
    m.rings([O(1, 0), O(1, .02), O(.4, .024)], sole, [c, c + u * .02, c + u * .02], lambda p, j: (p - c) * 1 if j == 0 else u); rs, ax = [], []
    for t, h in ((.02, .05), (.1, .072), (.3, .07), (.45, .066), (.6, .052), (.8, .038), (.9, .032), (.96, .024), (.995, .012)): o = c + f * (L * (t - .5)) + u * (.02 * s); w = W_(t) * .97; rs.append([o + q * (w * math.cos(i / n * 6.283)) + u * (h * s * max(0, math.sin(i / n * 6.283)) ** .75) for i in range(n)]); ax.append(o + u * .01)
    m.rings(rs, pal, ax); m.cap(rs[0], pal, B(ax[2])); o = c + f * (-L * .27) + u * (.06 * s); E = lambda k, y: [o + f * (math.cos(i / n * 6.283) * .058 * s * k) + q * (math.sin(i / n * 6.283) * .031 * s * k) + u * (y * s) for i in range(n)]
    m.rings([E(1.08, 0), E(1, .03), E(.86, .034)], pal, None, lambda p, j: (V(p.x - o.x, 0, p.z - o.z) if j == 0 else u)); m.cap(E(.88, .031), "black", B(o - u))
    for i in range(3 if lace else 0): p = c + f * (L * (-.02 + i * .06)) + u * ((.089 - i * .008) * s); m.tube([p - q * .022 * s - u * .008 * s, p, p + q * .022 * s - u * .008 * s], .004 * s, sole, 4)


def pair(w, t, h, d, pal, s=1.0, **kw):
    for e in (-.05, .05): p = w.p(t + e * s, h, d); shoe(w.m, p, math.degrees(math.atan2(w.n.z, w.n.x)) + rnd.uniform(-7, 7), pal, s, **kw)


def shoes(w, t, L=1.2, rows=3):
    # 나무 신발장. 아이들 운동화가 조금씩 비뚤게 놓여 있다
    for i in range(rows + 1): w.slab(t, i * .24 + .02, L, .025, .3, "wood", d0=.01, skip="")
    for x in (-.5, .5): w.slab(t + x * L, 0, .03, rows * .24 + .05, .3, "wood", d0=.01, skip="")
    w.slab(t, .02, L, rows * .24, .012, "dwood", d0=.002)
    for i in range(rows):
        for j in range(int(L / .24)):
            if rnd.random() < .82: pair(w, t - L / 2 + .15 + j * .24, i * .24 + .045, .17, rnd.choice(("white", "blue", "pink", "yellow", "red", "dark", "mint")), .8, sole=rnd.choice(("white", "white", "black")))
    w.m.solid(*mm(w.p(t - L / 2, 0, 0), w.p(t + L / 2, rows * .24, .3)))


def piano(m, x, y, z):
    m.box((x - .74, y, z - .15), (x + .74, y + 1.2, z + .15), "black"); m.box((x - .74, y + .6, z + .15), (x + .74, y + .7, z + .42), "black"); m.box((x - .66, y + .7, z + .2), (x + .66, y + .715, z + .4), "white", col=False)
    for i in range(35):
        if i % 7 not in (2, 6): m.box((x - .64 + i * .0375 + .014, y + .715, z + .2), (x - .64 + i * .0375 + .034, y + .725, z + .32), "black", skip="d", col=False)
    m.box((x - .2, y + .85, z + .15), (x + .2, y + 1.1, z + .17), "white", col=False); m.asset("Chair22", V(x, y, z + .8), 0, (1, .66, .8))


exec(compile(open(HERE + "/_arcade_shops.py", encoding="utf-8").read(), "_arcade_shops.py", "exec"))
exec(compile(open(HERE + "/_arcade_wc.py", encoding="utf-8").read(), "_arcade_wc.py", "exec"))
# --- 1층 ---
N, Sx = V(0, 0, -1), V(0, 0, 1)
f1 = Mesh("SM_Env_ArcadeF1"); shell(f1, 0, True)
aS = Wall(f1, V(0, 0, 0), Sx); aN = Wall(f1, V(24, 0, W), N); bS = Wall(f1, V(0, 0, 12), Sx); bN = Wall(f1, V(24, 0, 12 + W), N)
assert abs(aS.r.x) == 1
if aS.r.x < 0: aS.o = V(24, 0, 0); bS.o = V(24, 0, 12)
if aN.r.x > 0: aN.o = V(0, 0, W); bN.o = V(0, 0, 12 + W)
# x 좌표를 벽의 t로 바꾼다
def tx(w, x): return (V(x, w.o.y, w.o.z) - w.o).dot(w.r)
def span(w, x0, x1): return tuple(sorted((tx(w, x0), tx(w, x1))))
food = span(aS, 14, 18.6)
outer(f1, 0, aS, 24, [(food[0], food[1], 2.4)]); wd_ = tuple(sorted(tx(bN, x) for x in WC["door"])); outer(f1, 0, bN, 24, [(*wd_, 2.05)])
east = Wall(f1, V(24, 0, 0), V(-1, 0, 0)); east.o = V(24, 0, 0) if east.r.z > 0 else V(24, 0, 12 + W)
west = Wall(f1, V(0, 0, 0), V(1, 0, 0)); west.o = V(0, 0, 0) if west.r.z > 0 else V(0, 0, 12)
tz = lambda w, z: (V(w.o.x, w.o.y, z) - w.o).dot(w.r)
outer(f1, 0, east, 12 + W, []); outer(f1, 0, west, 12, [])
for w, x0, x1 in ((aN, W, 10.8), (aN, 13.2, 21.6), (bS, W, 10.8), (bS, 13.2, 21.6)): w.base(*span(w, x0, x1))
def side(m, x, z0, z1, n, y): w = Wall(m, V(x, y, z0), V(n, 0, 0)); w.o = V(x, y, z0) if w.r.z > 0 else V(x, y, z1); w.base(-.015, z1 - z0 + .015); return w
mW, mE, eW, wE = side(f1, 13.2, W, 12, -1, 0), side(f1, 10.8, W, 12, 1, 0), side(f1, 21.6, W, 12, 1, 0), side(f1, W, W, 12, -1, 0)
# 정문: 바깥 거리가 흐릿하게 비치는 유리문
t = tz(east, 1.2); east.frame(t, 1.9, 0, 2.2, "frame", d=.07); east.panel(t, .02, 1.9, 2.18, .012, "street", VIEW); [east.panel(t + e * .47, 1.36, .34, .136, .014, "glassPull", STICK) for e in (-1, 1)]; east.slab(t, 0, .06, 2.2, .06, "frame"); east.slab(t, .02, 1.9, .1, .05, "frame")
for k in (-.12, .12): east.slab(t + k, .85, .035, .5, .09, "chrome")
east.board(t, 2.32, .66, .23, "exit", d=.05)
east.board(tz(east, 3.9), .75, 1.5, 1.5, "board", "chrome"); f1.quad(V(23.3, .004, .55), V(22.2, .004, .55), V(22.2, .004, 1.85), V(23.3, .004, 1.85), ATLAS, "dark")
shop(aS, tx(aS, 21.3), "101", "blue"); shop(aS, tx(aS, 11), "103"); shop(aS, tx(aS, 5.6), "104", "dwood")
P = glassfront(f1, aS, *food, 3.4, "ter", "cream", "102", "glassFood", food[0] + 1.0)
fas(aS, food[0] + 2.7, "102", 3.0); awning(aS, food[0] + 3.0, 3.0, "stripeR", 2.12, .42); aframe(f1, 18.95, 0, .42, 0, 100); aS.board(food[0] - .3, 1.55, .32, .144, "no102", d=.012)
f1.box((14.4, 0, -3.3), (18.2, .95, -2.7), "red"); f1.box((14.3, .95, -3.35), (18.3, .99, -2.65), "chrome", col=False)
r = Wall(f1, V(24, 0, -3.6), Sx); r.board(tx(r, 16.3), 1.42, 2.8, .8, "foodmenu", "red"); [pic(aS, food[0] + 3.0 + (i - 1) * .74, .42, .64, "food%d" % i, d=-.086) for i in range(3)]
for x in (14.9, 15.6, 16.3): f1.cyl(V(x, .99, -3), .2, .1, "chrome", 16); f1.cyl(V(x, 1.085, -3), .18, .01, ("red", "orange", "cream")[int((x - 14.8) / .7)], 16)
f1.asset("Refrigerator01", V(18.2, 0, -2.25), -90, .85); f1.asset("MicrowaveOven01", V(17.75, .99, -3.0), 180, .85, False)
for x in (15.2, 17.2):
    desk(f1, x, 0, -1.5, 1.0, .6, .72)
    for a in (-.25, .25): chair(f1, x + a * 1.6, 0, -.98, "red", .95, 1); chair(f1, x + a * 1.6, 0, -2.05, "red", .95, -1)
shop(aN, tx(aN, 17.4), "105"); shop(aN, tx(aN, 6.6), "106", "pink", True)
shop(bS, tx(bS, 17.4), "107", "blue"); shop(bS, tx(bS, 6.6), "108", "green", True)
shop(bN, tx(bN, 20), "109", "red"); shop(bN, tx(bN, 13.4), "110", "dwood", True); shop(bN, tx(bN, 7), "111", "purple")
bN.frame(tx(bN, 2.2), .9, 0, 2.05, "frame", d=.05); bN.board(tx(bN, 2.2), 2.2, .6, .21, "wc", d=.05); pic(bN, tx(bN, 1.36), 1.42, .26, "wcsign", "white"); wc(f1, 0)
wd = tz(west, 6.4); west.door(wd, "dwood"); west.board(wd, 2.2, .6, .21, "office", d=.05); west.board(tz(west, 3.9), 1.0, 1.1, 1.1, "board", "chrome")
for w, t in ((aS, tx(aS, 13.4)), (bN, tx(bN, 16.8)), (west, tz(west, 7.6))): extinguisher(w, t)
bench(mW, 5.2); bench(aN, tx(aN, 9.4), L=1.0)
for w, x, c, h in ((aS, 8.2, 3, 4), (aN, 3.6, 3, 3), (aN, 20.6, 3, 4), (bS, 3.6, 3, 4), (bS, 14.4, 3, 5), (bN, 22.9, 3, 4), (bN, 10.2, 3, 4)): pile(w, tx(w, x), c, h)
for w, z, c, h in ((east, 10.2, 3, 4), (eW, 5.4, 2, 4), (mE, 9.6, 3, 5), (west, 9.6, 2, 3), (wE, 4.4, 3, 4)): pile(w, tz(w, z), c, h)
cart(aS, tx(aS, 1.9)); cart(bS, tx(bS, 20.5)); cart(mW, tz(mW, 9.2)); vend(aN, tx(aN, 14.2)); table(bS, tx(bS, 9.7)); table(mE, tz(mE, 6.2)); table(east, tz(east, 6.4), 1.0); crates(bN, tx(bN, 17.5), 5); crates(bN, tx(bN, 16.0), 3); crates(aS, tx(aS, 13.05), 4); crates(wE, tz(wE, 8.4), 5)
ladder(bN, tx(bN, 4.0)); ladder(mW, tz(mW, 3.2)); mop(bN, tx(bN, 3.3)); hydrant(aS, tx(aS, 3.0)); hydrant(mW, tz(mW, 11.3)); meter(aS, tx(aS, 13.4)); meter(bN, tx(bN, 9.4)); meter(bS, tx(bS, 11 - .4)); meter(eW, tz(eW, 9.6)); meter(aN, tx(aN, 9.9)); meter(bN, tx(bN, 17.0), 1.5, "cream")
banner(f1, 19.45, 0, 2.08, 2, 50); banner(f1, 4.4, 0, 2.08, 4, -50); banner(f1, 19.6, 0, 12.33, 3, 130); banner(f1, 4.7, 0, 14.08, 9, 50); aframe(f1, 11.35, 0, 3.3, 2, 95)
for x, z, no, al in ((13.4, 1.2, "103", "x"), (8.95, 1.2, "106", "x"), (22.3, 13.2, "109", "x"), (10.3, 13.2, "111", "x")): hangc(f1, x, 0, z, no, al)
for x, z in ((23.6, 4.9), (.35, 3.2)): plant(f1, x, 0, z)
chair(f1, 11.2, 0, 10.7, "green", 1, 1); wet(f1, 5.6, 0, 13.4, .15)
put(bN, tx(bN, 16.55), "Drawer21"); put(west, tz(west, 5.2), "Closet31", .95); put(bS, tx(bS, 19.25), "Drawer26"); put(east, tz(east, 11.6), "Drawer11", .9); put(east, tz(east, 11.6), "tv_mp_1", 1, .76, col=False); put(aN, tx(aN, 8.75), "jerrycan_1", .8); put(mE, tz(mE, 5.1), "wooden_crate_1", .8); put(eW, tz(eW, 3.4), "Chair05", .95)
for w, t in ((aS, tx(aS, 9.0)), (aN, tx(aN, 15.3)), (bN, tx(bN, 11.0)), (mW, tz(mW, 6.4)), (eW, tz(eW, 7.9)), (wE, tz(wE, 7.2))): put(w, t, "electrical_outlet_1", .75, .28, .001, col=False)
for w, t in ((east, tz(east, 2.6)), (west, tz(west, 7.2)), (bN, tx(bN, 3.0)), (mW, tz(mW, 2.7))): put(w, t, "light_switch_1", .9, 1.2, .001, col=False)
for w, t in ((mE, tz(mE, 7.6)), (east, tz(east, 9.0)), (bS, tx(bS, 10.7))): put(w, t, "vent_mp_1", 1.5, 2.2, .001, col=False)
put(west, tz(west, 1.2), "clock_1", 1, 1.75, .002, col=False); put(east, tz(east, 13.2), "clock_1", 1, 1.75, .002, col=False)

# --- 계단실 ---
st = Mesh("SM_Env_ArcadeStairs"); X0, XL, Z0, ZM, Z1 = -1.2, -3.72, 12, 13.2, 14.4; n = 9; rz = H2 / 18; run = (X0 - XL) / n
top = H2 + CEIL
BAND = .22
def landing(x0, x1, y, west):
    # 양쪽(와 서쪽) 벽 앞에 짙은 띠를 두른 층계참
    for z0, z1 in ((Z0, Z0 + BAND), (Z1 - BAND, Z1)): st.tri_floor(x0, x1, z0, z1, y, DARK)
    x = x0 + (BAND if west else 0); st.tri_floor(x, x1, Z0 + BAND, Z1 - BAND, y)
    if west: st.tri_floor(x0, x, Z0 + BAND, Z1 - BAND, y, DARK)
landing(X0, 0, 0, False); st.tri_floor(-5.2, X0, Z0, Z1, 0)
def steps(zz0, zz1, y0, s):
    for i in range(n):
        xa = (X0 - i * run) if s < 0 else (XL + i * run); xb = xa + s * run; y = y0 + (i + 1) * rz; lo, hi = min(xa, xb), max(xa, xb)
        fr = [V(xa, y - rz, zz1), V(xa, y - rz, zz0), V(xa, y, zz0), V(xa, y, zz1)] if s < 0 else [V(xa, y - rz, zz0), V(xa, y - rz, zz1), V(xa, y, zz1), V(xa, y, zz0)]
        st.quad(*fr[::-1], DARK, [(p.z * .5, p.y * .5) for p in fr[::-1]]); st.tri_floor(lo, hi, zz0, zz1, y)
        e = xa + s * .035; st.box((min(xa, e), y - .001, zz0), (max(xa, e), y + .006, zz1), "yellow", skip="bd", col=False)
steps(Z0, ZM - .05, 0, -1); landing(-5.2, XL, H2 / 2, True); steps(ZM + .05, Z1, H2 / 2, 1)
# 위 계단 아랫면, 두 계단 사이 벽
def wallq(p, col=None): st.quad(*p, ATLAS, col) if col else st.stone(*p, 0)
wallq([V(XL, H2 / 2 - .16, ZM + .05), V(XL, H2 / 2 - .16, Z1), V(X0, H2 - .16, Z1), V(X0, H2 - .16, ZM + .05)][::-1], "ceil"); wallq([V(XL, H2 / 2 - .16, ZM + .05), V(XL, H2 / 2 - .16, Z1), V(X0, H2 - .16, Z1), V(X0, H2 - .16, ZM + .05)], "ceil")
wallq([V(X0, 0, ZM - .05), V(XL, 0, ZM - .05), V(XL, H2 / 2 + .06, ZM - .05), V(X0, .06, ZM - .05)][::1]); wallq([V(XL, 0, ZM - .05), V(X0, 0, ZM - .05), V(X0, .06, ZM - .05), V(XL, H2 / 2 + .06, ZM - .05)])
wallq([V(X0, H2 - .16, ZM + .05), V(XL, H2 / 2 - .16, ZM + .05), V(XL, H2 / 2 + .06, ZM + .05), V(X0, H2 + .06, ZM + .05)]); wallq([V(XL, H2 / 2 - .16, ZM + .05), V(X0, H2 - .16, ZM + .05), V(X0, H2 + .06, ZM + .05), V(XL, H2 / 2 + .06, ZM + .05)])
wallq([V(XL, 0, Z1), V(XL, 0, ZM - .05), V(XL, H2 / 2, ZM - .05), V(XL, H2 / 2, Z1)][::-1]); wallq([V(XL, 0, Z1), V(XL, 0, ZM - .05), V(XL, H2 / 2, ZM - .05), V(XL, H2 / 2, Z1)])
# 계단실 벽 넷과 천장
for a, b in ((V(0, 0, Z0), V(-5.2, 0, Z0)), (V(-5.2, 0, Z0), V(-5.2, 0, Z1)), (V(-5.2, 0, Z1), V(0, 0, Z1))):
    for p in ([a, b, b + V(0, top, 0), a + V(0, top, 0)], [b, a, a + V(0, top, 0), b + V(0, top, 0)]):
        c = (p[1] - p[0]).cross(V(0, 1, 0)); 
        if c.dot(V(-2.6, 0, 13.2) - p[0]) < 0: wallq(p)
st.ceil(-5.2, 0, Z0, Z1, top); st.solid((-5.4, 0, Z0 - .2), (0, top, Z0)); st.solid((-5.4, 0, Z1), (0, top, Z1 + .2)); st.solid((-5.4, 0, Z0), (-5.2, top, Z1)); st.solid((-5.2, top, Z0), (0, top + .2, Z1))
# 2층 바닥의 층계참(두께)과 난간
landing(X0, 0, H2, False); st.ceil(X0, 0, Z0, Z1, CEIL); wallq([V(X0, CEIL, Z0), V(X0, CEIL, Z1), V(X0, H2, Z1), V(X0, H2, Z0)][::-1]); wallq([V(X0, CEIL, Z0), V(X0, CEIL, Z1), V(X0, H2, Z1), V(X0, H2, Z0)])
st.quad(V(0, CEIL, Z1), V(0, CEIL, Z0), V(0, H2, Z0), V(0, H2, Z1), ATLAS, "white")
st.solid((X0, CEIL, Z0), (0, H2, Z1)); st.solid((-5.2, H2 / 2 - .16, Z0), (XL, H2 / 2, Z1)); st.solid((X0 - .04, H2, Z0), (X0 + .02, H2 + .95, ZM + .05))
def rail(a, b, k):
    d = b - a; r = V(0, 0, .02)
    for h, th in ((.88, .045), (.45, .025)):
        u = V(0, th, 0); p, q = a + V(0, h, 0), b + V(0, h, 0)
        for o, i in ((r, 1), (-r, -1)):
            f = [p + o, q + o, q + o + u, p + o + u]; 
            if d.cross(V(0, 1, 0)).dot(o) > 0: f = [f[1], f[0], f[3], f[2]]
            st.quad(*f, ATLAS, "dwood" if th > .03 else "rail")
        f = [p - r + u, q - r + u, q + r + u, p + r + u]; st.quad(*(f if (f[1] - f[0]).cross(f[2] - f[1]).y < 0 else f[::-1]), ATLAS, "dwood" if th > .03 else "rail")
    for i in range(k + 1): p = a + d * (i / k); st.box((p.x - .015, p.y, p.z - .015), (p.x + .015, p.y + .88, p.z + .015), "rail", skip="td", col=False)
rail(V(X0 - .05, rz, ZM), V(XL, H2 / 2 + .06, ZM), 6); rail(V(XL, H2 / 2 + .06, ZM), V(X0, H2, ZM), 6)
for z in [Z0 + .02 + i * .12 for i in range(11)]: st.box((X0 - .015, H2, z - .012), (X0 + .015, H2 + .88, z + .012), "rail", skip="td", col=False)
st.box((X0 - .03, H2 + .88, Z0), (X0 + .03, H2 + .925, ZM + .03), "dwood", col=False)
sw = Wall(st, V(-5.2, H2 / 2, Z0), V(1, 0, 0)); sw.o = V(-5.2, H2 / 2, Z0) if sw.r.z > 0 else V(-5.2, H2 / 2, Z1); sw.board(1.2, 1.25, 1.0, .4, "floors", "chrome", .03)
b1 = Wall(st, V(0, 0, Z1), N); b1.o = V(0, 0, Z1) if b1.r.x < 0 else V(-5.2, 0, Z1)
for y, k in ((0, "f1"), (H2, "f2")): b1.o = V(b1.o.x, y, Z1); b1.panel(tx(b1, -.6), 1.35, .5, .5, .004, k)
b2 = Wall(st, V(0, H2, Z0), Sx); b2.o = V(0, H2, Z0) if b2.r.x < 0 else V(-5.2, H2, Z0); b2.board(tx(b2, -.6), .85, 1.0, 1.0, "board", "chrome")
st.quad(V(-.95, top - .02, 13.5), V(-.25, top - .02, 13.5), V(-.25, top - .02, 12.9), V(-.95, top - .02, 12.9), LIGHT, "ceil"); st.quad(V(-4.8, top - .02, 13.5), V(-4.1, top - .02, 13.5), V(-4.1, top - .02, 12.9), V(-4.8, top - .02, 12.9), LIGHT, "ceil")
st.lights += [[-.6, 2.3, 13.2], [-3.4, top - .5, 13.2]]
sA, sB = Wall(st, V(0, 0, Z0), Sx), Wall(st, V(-5.2, 0, Z1), N)
for y, xa, xb in ((0, X0, 0), (H2 / 2, -5.2, XL), (H2, X0, 0)):
    for w in (sA, sB): w.o.y = y; w.base(*span(w, xa, xb))
sB.o.y = 0; sB.base(*span(sB, -5.2, X0)); sw.base(0, Z1 - Z0)
def skirt(w, xa, ya, xb, yb):  # 계단을 따라 비스듬히 오르다가 위층 걸레받이 높이에서 멈춘다
    w.o.y = 0; e = xb - (xb - xa) / n; top = [(xa, ya + rz + .1), (e, yb + .1), (xb, yb + .1)]; low = [(xa, ya - .1), (e, yb - rz - .1), (xb, yb - .1)]
    for i in (0, 1):
        k = (i, i + 1) if tx(w, xa) < tx(w, xb) else (i + 1, i); a, b, c, d = (w.p(tx(w, q[0]), q[1], .015) for q in (low[k[0]], low[k[1]], top[k[1]], top[k[0]])); st.quad(a, b, c, d, ATLAS, "base"); st.quad(d, c, c - w.n * .015, d - w.n * .015, ATLAS, "base")
skirt(sA, X0, 0, XL, H2 / 2); skirt(sB, XL, H2 / 2, X0, H2)
RAMPS = [dict(a=[X0, 0, Z0], b=[XL, H2 / 2, ZM - .05]), dict(a=[X0, H2, ZM + .05], b=[XL, H2 / 2, Z1])]
st.solid((XL, 0, ZM - .05), (X0, 1.0, ZM + .05)); st.solid((XL, 1, ZM - .04), (-1.9, 2.5, ZM + .04)); st.solid((-1.9, 1, ZM - .04), (X0, H2 + .95, ZM + .04))

# --- 2층 ---
f2 = Mesh("SM_Env_ArcadeF2"); Y = H2; shell(f2, Y, False)
f2.solid((0, Y - .5, 0), (24, Y, 12 + W)); f2.solid((-.2, Y + CEIL, -.2), (24.2, Y + CEIL + .2, 14.6)); f1.solid((0, CEIL, 0), (24, CEIL + .1, 14.4))
aS = Wall(f2, V(24 if Wall(f2, V(0, 0, 0), Sx).r.x < 0 else 0, Y, 0), Sx); aN = Wall(f2, V(0 if aS.r.x < 0 else 24, Y, W), N); bS = Wall(f2, V(aS.o.x, Y, 12), Sx); bN = Wall(f2, V(aN.o.x, Y, 12 + W), N)
dj = span(aS, 13.4, 19.8); pn = span(aS, 5.6, 9.8); en = span(bN, 4.1, 8.3)
outer(f2, Y, aS, 24, [(*dj, 2.4), (*pn, 2.4)]); outer(f2, Y, bN, 24, [(*en, 2.4), (*wd_, 2.05)]); bN.frame(tx(bN, 2.2), .9, 0, 2.05, "frame", d=.05); bN.board(tx(bN, 2.2), 2.2, .6, .21, "wc", d=.05); pic(bN, tx(bN, 1.36), 1.42, .26, "wcsign", "white"); wc(f2, Y); f2.solid((.1, Y - .5, 14.4), (3.9, Y, 18.4))
east = Wall(f2, V(24, Y, east.o.z), V(-1, 0, 0)); west = Wall(f2, V(0, Y, west.o.z), V(1, 0, 0)); outer(f2, Y, east, 12 + W, []); outer(f2, Y, west, 12, [])
for w in (aN, bS): w.base(*span(w, W, 21.6))
eW, wE = side(f2, 21.6, W, 12, 1, Y), side(f2, W, W, 12, -1, Y)
P = glassfront(f2, bN, *en, 3.4, "blue", "roomblue", "201", "glassEng", en[0] + .9); fas(bN, en[0] + 2.4, "201", 3.0); banner(f2, 8.75, Y, 14.08, 1, 50); bN.board(en[0] - .3, 1.55, .32, .144, "no201", d=.012)
r = Wall(f2, V(bN.o.x, Y, 14.4 + 3.6), N); r.board(tx(r, 6.0), .95, 1.9, .95, "abc", "wood"); pic(r, tx(r, 7.55), .95, .72, "p_bus", "dwood")
for x in (4.9, 6.1, 7.3):
    for z in (15.4, 16.5): desk(f2, x, Y, z, .7, .45); chair(f2, x, Y, z - .38, "yellow", .85, -1)
P = glassfront(f2, aS, *pn, 3.4, "wood", "roompink", "207", "glassPiano", pn[1] - .9); fas(aS, pn[0] + 1.8, "207", 2.9); banner(f2, 10.2, Y, .32, 8, 130); aS.board(pn[1] + .3, 1.55, .32, .144, "no207", d=.012)
piano(f2, 6.6, Y, -3.3); piano(f2, 8.6, Y, -3.3); r = Wall(f2, V(aS.o.x, Y, -3.6), Sx); r.board(tx(r, 7.0), 1.5, 1.3, .65, "note"); pic(r, tx(r, 8.55), 1.42, 1.15, "p_piano", "black")
shop(aS, tx(aS, 2.6), "208", "mint"); shop(aN, tx(aN, 18.2), "205", "wood"); shop(aN, tx(aN, 11.6), "210", "orange", True); shop(aN, tx(aN, 5.4), "209", "dwood")
shop(bN, tx(bN, 11), "202", "pink"); shop(bN, tx(bN, 18), "211", "green", True); shop(bS, tx(bS, 6.4), "203", "blue"); shop(bS, tx(bS, 14.6), "204", "green", True)
extinguisher(bN, tx(bN, 3.45)); extinguisher(aS, tx(aS, 11.6)); extinguisher(east, tz(east, 7))
bench(east, tz(east, 10.4)); bench(aN, tx(aN, 15.2), L=1.1); shoes(aS, tx(aS, 12.3), 1.2); put(bN, tx(bN, 20.2), "Drawer23"); put(wE, tz(wE, 7.6), "Drawer26"); put(east, tz(east, 8.6), "Closet31", .95); put(aN, tx(aN, 21.0), "Drawer11", .9); put(aN, tx(aN, 20.85), "pc_monitor_mp_1", .85, .76, col=False); put(west, tz(west, 1.2), "clock_1", 1, 1.75, .002, col=False); put(east, tz(east, 13.2), "clock_1", 1, 1.75, .002, col=False); wet(f2, 22.9, Y, 5.7, .15)
for x, z in ((23.6, 13.95), (.4, 3.4), (13.6, 2.1)): plant(f2, x, Y, z)
for w, x, c, h in ((aN, 8.5, 3, 4), (bS, 10.6, 4, 4), (bS, 20.4, 3, 4), (bN, 14.4, 3, 3)): pile(w, tx(w, x), c, h)
for w, z, c, h in ((eW, 7.4, 3, 5), (wE, 9.2, 3, 4), (west, 5, 2, 3), (east, 3.9, 2, 3)): pile(w, tz(w, z), c, h)
cart(bS, tx(bS, 3.4)); cart(eW, tz(eW, 4)); table(bS, tx(bS, 18.3)); table(west, tz(west, 7.0), 1.0); vend(bN, tx(bN, 21.4)); crates(aN, tx(aN, 14.2), 4); crates(wE, tz(wE, 4.6), 4); mop(aS, tx(aS, 5.0)); ladder(west, tz(west, 11.2)); hydrant(bN, tx(bN, 15.6)); hydrant(wE, tz(wE, 6.6)); meter(aN, tx(aN, 14.3)); meter(bS, tx(bS, 9.0)); meter(eW, tz(eW, 9.6)); meter(aS, tx(aS, 11.0))
banner(f2, 17.0, Y, 12.32, 0, 130); banner(f2, 8.6, Y, 12.32, 10, 230); aframe(f2, 9.0, Y, 13.95, 1, 15)
for x, z, no, al in ((22.8, 3.3, "205", "z"), (14.1, 1.2, "210", "x"), (8.75, 13.2, "202", "x")): hangc(f2, x, Y, z, no, al)
chair(f2, 23.5, Y, 2.9, "red", 1, 1)

# --- 태권도장 ---
dm = Mesh("SM_Env_DojoRoom"); DH = 2.7; x0, x1, depth = 13.4, 19.8, 8.6; wS = Wall(dm, aS.o.copy(), Sx); a, b = dj; dA = tx(wS, 18.6)
P = glassfront(dm, wS, a, b, depth, "wood", "white", "206", "glassDojo", dA, DH, gap=True); dm.lights.pop()
f2.solid((x0 - .2, Y - .3, -depth - .4), (x1 + .2, Y, 0)); dm.solid((x0 - .2, Y + DH, -depth - .4), (x1 + .2, Y + DH + .2, 0))
fas(wS, (a + b) / 2, "206", 3.2); banner(f2, 13.12, Y, .32, 5, 130); wS.board(a - .3 if False else tx(wS, 20.15), 1.55, .32, .144, "no206", d=.012)
# 매트: 빨강과 파랑을 1m 칸으로 엇갈려 깐다
mx0, mz0 = 13.6, -8.6
for i in range(6):
    for j in range(6):
        c = "matred" if 1 <= i <= 4 and 1 <= j <= 4 else "matblue"; g = .006; dm.box((mx0 + i, Y + .003, mz0 + j), (mx0 + i + 1 - g, Y + .035, mz0 + j + 1 - g), c, skip="d", col=False)
dm.solid((mx0, Y, mz0), (mx0 + 6, Y + .035, mz0 + 6))
bk = Wall(dm, V(aS.o.x, Y, -.2 - depth), Sx); xc = 16.6; bk.board(tx(bk, xc), 1.3, 1.2, .8, "flag", "dwood"); bk.board(tx(bk, xc), 2.18, 2.52, .42, "motto", "dwood")
bk.board(tx(bk, 14.6), 1.2, .72, .96, "rule", "dwood"); bk.board(tx(bk, 18.6), 1.45, 1.12, .35, "serv", "red"); bk.board(tx(bk, 18.6), .85, .72, .48, "grade", "dwood")
xl = Wall(dm, V(x0, Y, -.2), V(1, 0, 0)); xl.o = V(x0, Y, 0) if xl.r.z > 0 else V(x0, Y, 0); zt = lambda w, z: (V(w.o.x, Y, z) - w.o).dot(w.r)
xr = Wall(dm, V(x1, Y, 0), V(-1, 0, 0))
shoes(xr, zt(xr, -1.0), 1.1, 3); xr.panel(zt(xr, -2.2), 1.3, .42, .588, .004, "post2")
# 트로피 선반과 샌드백, 발차기 미트, 송판
xr.slab(zt(xr, -5.2), .9, 2.2, .04, .3, "wood", skip="b"); xr.slab(zt(xr, -5.2), 1.4, 2.2, .04, .3, "wood", skip="b")
for i in range(7):
    for h in (.94, 1.44):
        p = xr.p(zt(xr, -5.2) - .95 + i * .31, h, .15); s = 1 if (i + (h > 1)) % 3 else 1.3; dm.cyl(p, .05 * s, .05, "black", 10); dm.cyl(p + V(0, .05, 0), .012, .08 * s, "gold", 8); dm.cyl(p + V(0, .05 + .08 * s, 0), .02, .1 * s, "gold", 10, .055 * s)
dm.cyl(V(19.2, Y + .55, -7.9), .17, 1.05, "red", 16); dm.cyl(V(19.2, Y + 1.6, -7.9), .17, .1, "black", 16, .03); dm.cyl(V(19.2, Y + 1.7, -7.9), .012, 1.0, "chrome", 6); dm.solid((19.03, Y + .5, -8.07), (19.37, Y + 1.7, -7.73))
for i in range(9): dm.box((13.55 + (i % 2) * .01, Y + .035 + i * .022, -8.7), (13.95 + (i % 2) * .01, Y + .055 + i * .022, -8.4), "wood", col=False)
for z in (-1.8, -4.4, -7.0):
    for x in (15.2, 18): lamp(dm, x, z, Y, "x"); dm.lights.append([x, Y + 1.75, z])

objs = [m.done() for m in (f1, st, f2, dm)]
# 여닫는 도장 유리문. 원점은 경첩이고 +X로 뻗는다
gd = Mesh("SM_Env_DojoDoor"); L = .94; o = V(0, 0, 0)
for x in (0, L - .05): gd.box((x, .02, -.02), (x + .05, 2.06, .02), "frame", col=False)
for y in (.02, 1.98): gd.box((.05, y, -.02), (L - .05, y + .08, .02), "frame", col=False)
q = [V(.05, .1, -.004), V(L - .05, .1, -.004), V(L - .05, 1.98, -.004), V(.05, 1.98, -.004)]; gd.quad(*q, GLASS, "sky"); q = [p + V(0, 0, .008) for p in q]; gd.quad(q[1], q[0], q[3], q[2], GLASS, "sky")
for s_ in (-1, 1): gd.box((L - .14, .8, min(s_ * .02, s_ * .06)), (L - .11, 1.25, max(s_ * .02, s_ * .06)), "chrome", col=False)
q = [V(L / 2 - .15, 1.35, -.008), V(L / 2 + .15, 1.35, -.008), V(L / 2 + .15, 1.47, -.008), V(L / 2 - .15, 1.47, -.008)]; gd.quad(*q, STICK, "glassPull")
objs.append(gd.done()); objs += [wcdoor().done(), stalldoor().done()]
mats = []
for n_ in MATS:
    mt = bpy.data.materials.get(n_) or bpy.data.materials.new(n_); mats.append(mt); nt = mt.node_tree; bs = next(q for q in nt.nodes if q.type == "BSDF_PRINCIPLED")
    if not any(q.type == "TEX_IMAGE" for q in nt.nodes):
        im = nt.nodes.new("ShaderNodeTexImage"); im.image = bpy.data.images.load(HERE + "/../../../Assets/05. Art/Models/Environment/" + {"M_Env_Terrazzo": "T_Env_Terrazzo_BC.png", "M_Env_TerrazzoDark": "T_Env_TerrazzoDark_BC.png", "M_Env_ArcadeB": "T_Env_ArcadeB_BC.png", "M_Env_ArcadeBSticker": "T_Env_ArcadeB_BC.png", "M_Env_StoneWall": "T_Env_StoneWall_BC.png", "M_Env_ArcadeC": "T_Env_ArcadeC_BC.png", "M_Env_ArcadeD": "T_Env_ArcadeD_BC.png", "M_Env_ArcadeView": "T_Env_ArcadeView_BC.png", "M_Env_ArcadePhoto": "T_Env_ArcadePhoto_BC.png"}.get(n_, "T_Env_Arcade_BC.png"), check_existing=True); nt.links.new(im.outputs[0], bs.inputs["Base Color"])
        if n_.endswith("Sticker"): nt.links.new(im.outputs[1], bs.inputs["Alpha"])
        if n_ == "M_Env_ArcadeGlass": bs.inputs["Alpha"].default_value = .12
        if n_ == "M_Env_ArcadeLight": bs.inputs["Emission Strength"].default_value = 1; nt.links.new(im.outputs[0], bs.inputs["Emission Color"])
sc = bpy.data.scenes["ArcadeWork"]
for ob in objs:
    for mt in mats: ob.data.materials.append(mt)
    sc.collection.objects.link(ob)
json.dump({ob.name: dict(colliders=m.col, lights=m.lights) for ob, m in zip(objs, (f1, st, f2, dm, gd))} | {"ramps": RAMPS, "door": [18.6 + (.47 if False else 0), Y, -.1]}, open(HERE + "/_arcade_layout.json", "w"))
print([(ob.name, len(ob.data.vertices), len(ob.data.polygons)) for ob in objs], sum(len(m.col) for m in (f1, st, f2, dm)), sum(len(m.lights) for m in (f1, st, f2, dm)))


# 정문에서 도장 앞까지 몸(반지름 .3m)이 지나갈 수 있는지 5cm 칸으로 검사한다
def reach(ms, y, start, goals, middle):
    from collections import deque
    g = .05; bx = [c for m in ms for c in m.col if c[1][1] > y + .3 and c[0][1] < y + 1.6]; bad = set()
    for a, b in bx:
        for i in range(math.ceil((a[0] - .3) / g), math.floor((b[0] + .3) / g) + 1):
            for j in range(math.ceil((a[2] - .3) / g), math.floor((b[2] + .3) / g) + 1): bad.add((i, j))
    q = deque([(round(start[0] / g), round(start[1] / g))]); seen = set(q)
    while q:
        i, j = q.popleft()
        for n_ in ((i + 1, j), (i - 1, j), (i, j + 1), (i, j - 1)):
            if n_ not in seen and n_ not in bad and -30 < n_[0] < 490 and -180 < n_[1] < 300: seen.add(n_); q.append(n_)
    # 복도를 5cm씩 훑어 몸 중심이 지나갈 수 있는 폭이 가장 좁은 곳을 찾는다
    rows = [(sum((i, j) in seen for j in range(round(z / g), round((z + W) / g) + 1)) * g, "x", round(i * g, 2), z) for z in (0, 12) for i in range(8, 472)]
    rows += [(sum((i, j) in seen for i in range(round(x / g), round((x + W) / g) + 1)) * g, "z", round(j * g, 2), x) for x in (0, 10.8, 21.6) if x != 10.8 or middle for j in range(48, 241)]
    return [(round(p[0] / g), round(p[1] / g)) in seen for p in goals], [tuple(round(v, 2) if isinstance(v, float) else v for v in q) for q in sorted(rows)[:4]]
print("1층 통로", reach((f1,), 0, (22.7, 1.2), [(12, 1.2), (1.2, 1.2), (1.2, 7), (12, 7), (22.8, 7), (12, 13.2), (22.8, 13.2), (-.6, 13.2)], True))
print("2층 통로", reach((f2, dm), Y, (-.6, 13.2), [(1.2, 7), (12, 1.2), (12, 13.2), (23, 7), (18.6, 1.2), (18.6, -.8), (16.6, -4)], False))
