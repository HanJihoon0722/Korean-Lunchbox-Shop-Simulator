# 두 층짜리 학원 상가(복도, 계단, 가게 앞면, 태권도장 안)를 만드는 스크립트. 유니티 좌표로 적고 블렌더 좌표로 옮긴다. 충돌 상자와 조명 자리는 json으로 남긴다
import bpy, bmesh, json, math, random, os
from mathutils import Vector

HERE = os.path.dirname(os.path.abspath(__file__)) if "__file__" in globals() else "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/ArtSource/Blend/Environment"
UV = json.load(open(HERE + "/_arcade_atlas.json"))
MATS = ["M_Env_Arcade", "M_Env_Terrazzo", "M_Env_TerrazzoDark", "M_Env_ArcadeGlass", "M_Env_ArcadeSticker", "M_Env_ArcadeLight"]
ATLAS, TER, DARK, GLASS, STICK, LIGHT = range(6)
H2, CEIL, W = 3.2, 2.7, 2.4
rnd = random.Random(7)
V = lambda x, y, z: Vector((x, y, z))
B = lambda p: Vector((-p.x, -p.z, p.y))


class Mesh:
    def __init__(s, name): s.name = name; s.bm = bmesh.new(); s.ul = s.bm.loops.layers.uv.new("UVMap"); s.col = []; s.lights = []

    # 보는 쪽에서 왼아래, 오른아래, 오른위, 왼위 차례로 준다
    def quad(s, a, b, c, d, mat, uv):
        f = s.bm.faces.new([s.bm.verts.new(B(p)) for p in (a, b, c, d)]); f.material_index = mat
        if isinstance(uv, str): r = UV[uv]; uv = [(r[0], r[1]), (r[2], r[1]), (r[2], r[3]), (r[0], r[3])]
        for l, t in zip(f.loops, uv): l[s.ul].uv = t

    # 여섯 면을 가진 상자. 축은 right, up, normal이고 o는 가운데 아래 뒷면이다. skip에 적은 면은 만들지 않는다
    def obox(s, o, r, u, n, w, h, d, pal, mat=ATLAS, skip="", col=False):
        x, y, z = r * (w / 2), u * h, n * d; f = o + z
        q = dict(f=(f - x, f + x, f + x + y, f - x + y), b=(o + x, o - x, o - x + y, o + x + y), r=(f + x, o + x, o + x + y, f + x + y), l=(o - x, f - x, f - x + y, o - x + y),
                 t=(f - x + y, f + x + y, o + x + y, o - x + y), d=(o - x, o + x, f + x, f - x))
        for k, p in q.items():
            if k not in skip: s.quad(*p, mat, pal)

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
        uv = UV[pal]; new = []
        for i in range(n): new.append(s.bm.faces.new([s.bm.verts.new(B(p)) for p in (P(i, r, 0), P(i + 1, r, 0), P(i + 1, r2, h), P(i, r2, h))]))
        for q, t in ((r, 0), (r2, h)):
            if q > .001: new.append(s.bm.faces.new([s.bm.verts.new(B(P(i, q, t))) for i in range(n)]))
        mid = B(c + e[2] * (h / 2)); vs = {v for f in new for v in f.verts}
        for f in new:
            f.normal_update(); f.material_index = ATLAS
            if f.normal.dot(f.calc_center_median() - mid) < 0: f.normal_flip()
            for l in f.loops: l[s.ul].uv = uv[:2]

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

    # 복도 쪽으로 튀어나와 매달린 간판
    def hang(s, t, no, y=2.18):
        w, h = 1.28, .352
        for k in (.25, 1.15): s.m.box(*mm(s.p(t, y + h, .1 + k) - V(.008, 0, .008), s.p(t, CEIL, .1 + k) + V(.008, 0, .008)), "frame", col=False, skip="td")
        o = s.p(t, y, .12); s.m.obox(o + s.n * (w / 2) - s.r * .03, s.n, s.u, s.r, w, h, .06, "frame", skip="fb")
        a, b = s.p(t, y, .12), s.p(t, y, .12 + w); U = s.u * h; e = s.r * .03
        s.m.quad(a + e, b + e, b + e + U, a + e + U, ATLAS, "sign" + no) if (b - a).cross(U).dot(e) < 0 else s.m.quad(b + e, a + e, a + e + U, b + e + U, ATLAS, "sign" + no)
        e = -e; s.m.quad(a + e, b + e, b + e + U, a + e + U, ATLAS, "sign" + no) if (b - a).cross(U).dot(e) < 0 else s.m.quad(b + e, a + e, a + e + U, b + e + U, ATLAS, "sign" + no)

    def door(s, t, pal="door", no=None, w=.92, h=2.06):
        s.frame(t, w, 0, h, "frame"); s.slab(t, .01, w, h - .01, .025, pal)
        s.panel(t, 1.15, w * .5, .72, .027, "sky"); s.frame(t, w * .5, 1.15, 1.87, pal, d=.035, th=.025)
        s.slab(t + w * .4, .95, .03, .16, .07, "chrome")
        if no: s.slab(t, 0, w * .9, .16, .03, "chrome"); s.board(t - w / 2 - .27, 1.55, .32, .144, no, d=.012)

    # 가게 하나: 문, 시트지 창문, 매달린 간판, 호수판
    def shop(s, t, no, color="door", flip=False):
        k = -1 if flip else 1
        s.door(t - k * .9, color, "no" + no); s.frame(t + k * 1.0, 1.8, .85, 2.05, "frame"); s.panel(t + k * 1.0, .85, 1.8, 1.2, .01, "win" + no); s.hang(t - k * 1.62, no)


def mm(a, b): return [min(a[i], b[i]) for i in range(3)], [max(a[i], b[i]) for i in range(3)]


def corridor(m, x0, x1, z0, z1, y, along):
    # 바닥 가운데는 밝은 돌, 양쪽 가장자리는 짙은 돌 띠
    b = .22
    if along == "x": m.tri_floor(x0, x1, z0 + b, z1 - b, y); m.tri_floor(x0, x1, z0, z0 + b, y, DARK); m.tri_floor(x0, x1, z1 - b, z1, y, DARK)
    elif along == "z": m.tri_floor(x0 + b, x1 - b, z0, z1, y); m.tri_floor(x0, x0 + b, z0, z1, y, DARK); m.tri_floor(x1 - b, x1, z0, z1, y, DARK)
    else: m.tri_floor(x0, x1, z0, z1, y)
    m.ceil(x0, x1, z0, z1, y + CEIL)


def lamp(m, x, z, y, along):
    a, b = (.6, .15) if along == "x" else (.15, .6)
    m.box((x - a - .03, y + CEIL - .05, z - b - .03), (x + a + .03, y + CEIL, z + b + .03), "white", skip="td", col=False)
    m.quad(V(x - a, y + CEIL - .051, z + b), V(x + a, y + CEIL - .051, z + b), V(x + a, y + CEIL - .051, z - b), V(x - a, y + CEIL - .051, z - b), LIGHT, "ceil")


def shell(m, y, middle):
    # 두 줄 복도(A는 z 0부터, B는 z 12부터)와 잇는 복도
    corridor(m, 0, 24, 0, W, y, "x"); corridor(m, 0, 24, 12, 12 + W, y, "x")
    for x in (0, 10.8, 21.6):
        if x != 10.8 or middle: corridor(m, x, x + W, W, 12, y, "z")
    blocks = [(W, 10.8), (10.8 + W, 21.6)] if middle else [(W, 21.6)]
    T = y + CEIL
    for a, b in blocks:
        m.solid((a, y, W), (b, T, 12))
        for q in (((b, W), (a, W)), ((a, 12), (b, 12)), ((a, W), (a, 12)), ((b, 12), (b, W))):
            (p1, p0) = q; m.quad(V(p0[0], y, p0[1]), V(p1[0], y, p1[1]), V(p1[0], T, p1[1]), V(p0[0], T, p0[1]), ATLAS, "white")
    m.solid((-5.4, y - .3, -9.4), (24.4, y, 19))if y < 1 else None
    for x in range(3, 24, 4): lamp(m, x, 1.2, y, "x"); lamp(m, x, 13.2, y, "x"); m.lights += [[x, y + 1.75, 1.2], [x, y + 1.75, 13.2]] if x % 8 == 3 or x == 23 else []
    for x in (1.2, 12, 22.8):
        if x != 12 or middle:
            for z in (5, 9.4): lamp(m, x, z, y, "z")
            m.lights.append([x, y + 1.75, 7.2])
    # 천장 배관
    for z, r, c in ((.28, .045, "red"), (.42, .03, "grey"), (14.1, .045, "red"), (13.98, .03, "grey")): m.cyl(V(0, T - .09, z), r, 24, c, 8, axis="x")


# 바깥벽: openings는 뚫을 곳(시작, 끝, 높이)
def outer(m, y, wall, length, openings, thick=.2):
    t = 0
    for a, b, h in sorted(openings) + [(length, length, 0)]:
        if a > t:
            wall.slab((t + a) / 2, 0, a - t, CEIL, .0, "white", skip="brltd"); wall.base(t, a); wall.slab((t + a) / 2, 0, a - t, CEIL, thick, "white", d0=-thick, skip="fbtdrl", col=True)
        if b > a and h < CEIL: wall.panel((a + b) / 2, h, b - a, CEIL - h, 0, "white"); wall.slab((a + b) / 2, h, b - a, CEIL - h, thick, "white", d0=-thick, skip="fbrlt", col=True)
        if b > a:
            for x, s_ in ((a, 1), (b, -1)):  # 뚫린 곳의 옆면
                p = [wall.p(x, 0, 0), wall.p(x, 0, -thick), wall.p(x, h, -thick), wall.p(x, h, 0)]
                m.quad(*(p if s_ > 0 else [p[1], p[0], p[3], p[2]]), ATLAS, "white")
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
def extinguisher(w, t):
    c = w.p(t, 0, .12); w.m.cyl(c, .075, .4, "red", 12); w.m.cyl(c + V(0, .4, 0), .075, .06, "red", 12, .03); w.m.cyl(c + V(0, .46, 0), .025, .05, "black", 8); w.slab(t + .05, .48, .12, .025, .03, "black", d0=.1, skip="")
    w.panel(t, .85, .2, .28, .004, "red"); w.panel(t, .93, .16, .056, .006, "exit")


def carton(m, x, y, z, w, h, d, yaw=0):
    a = math.radians(yaw); r = V(math.cos(a), 0, math.sin(a)); n = V(-r.z, 0, r.x); o = V(x, y, z) - n * (d / 2); m.obox(o, r, V(0, 1, 0), n * -1 if False else n, w, h, d, "kraft", skip="d")
    # 테이프
    m.obox(o + V(0, h, 0), r, V(0, 1, 0), n, .05, .002, d, "wood", skip="bdrl")


def plant(m, x, y, z, s=1.0):
    m.cyl(V(x, y, z), .11 * s, .24 * s, "pot", 12, .15 * s)
    for i in range(9):
        a = i * 2.4; l = (.45 + .1 * (i % 3)) * s; q = V(math.cos(a), 0, math.sin(a)); r = V(-q.z, 0, q.x) * .05 * s; b = V(x, y + .22 * s, z)
        p = [b - r * .4, b + r * .4, b + q * l * .45 + V(0, l * .75, 0) + r, b + q * l * .45 + V(0, l * .75, 0) - r]; e = b + q * l + V(0, l * .85, 0)
        m.quad(*p, ATLAS, "leaf"); m.quad(p[1], p[0], p[3], p[2], ATLAS, "leaf"); m.quad(p[3], p[2], e + r * .1, e - r * .1, ATLAS, "leaf"); m.quad(p[2], p[3], e - r * .1, e + r * .1, ATLAS, "leaf")
    m.solid((x - .15 * s, y, z - .15 * s), (x + .15 * s, y + .8 * s, z + .15 * s))


def chair(m, x, y, z, pal="blue", s=1.0, back=1):
    for a in (-1, 1):
        for b in (-1, 1): m.box((x + a * .17 * s - .012, y, z + b * .16 * s - .012), (x + a * .17 * s + .012, y + .42 * s, z + b * .16 * s + .012), "chrome", skip="td", col=False)
    m.box((x - .21 * s, y + .42 * s, z - .2 * s), (x + .21 * s, y + .45 * s, z + .2 * s), pal, col=False); m.box((x - .2 * s, y + .58 * s, z + back * .19 * s - .015), (x + .2 * s, y + .84 * s, z + back * .19 * s + .015), pal, col=False)
    for a in (-1, 1): m.box((x + a * .17 * s - .012, y + .45 * s, z + back * .19 * s - .01), (x + a * .17 * s + .012, y + .6 * s, z + back * .19 * s + .01), "chrome", skip="td", col=False)
    m.solid((x - .2 * s, y, z - .2 * s), (x + .2 * s, y + .8 * s, z + .2 * s))


def desk(m, x, y, z, w=.9, d=.5, h=.68, pal="wood"):
    m.box((x - w / 2, y + h - .03, z - d / 2), (x + w / 2, y + h, z + d / 2), pal, col=False); m.solid((x - w / 2, y, z - d / 2), (x + w / 2, y + h, z + d / 2))
    for a in (-1, 1):
        for b in (-1, 1): m.box((x + a * (w / 2 - .04) - .015, y, z + b * (d / 2 - .04) - .015), (x + a * (w / 2 - .04) + .015, y + h - .03, z + b * (d / 2 - .04) + .015), "frame", skip="td", col=False)


def wet(m, x, y, z, w):
    h = .58
    for k in (-1, 1):
        n = V(0, 0, k); r = V(k * -1, 0, 0); a = V(x, y, z) + n * .16; b = V(x, y + h, z) + n * .015; q = [a - r * w, a + r * w, b + r * w, b - r * w]; m.quad(*q, ATLAS, "wet"); m.quad(q[1], q[0], q[3], q[2], ATLAS, "yellow")
    m.solid((x - w, y, z - .16), (x + w, y + h, z + .16))


def barber(w, t):
    c = w.p(t, 1.35, .14); w.slab(t, 1.6, .06, .06, .14, "chrome"); w.m.cyl(c + V(0, -.03, 0), .075, .04, "chrome", 12); w.m.cyl(c + V(0, .56, 0), .075, .05, "chrome", 12, .03)
    n, k = 12, 14; P = lambda i, j: c + V(math.cos(i / n * 6.28318) * .06, j / k * .56, math.sin(i / n * 6.28318) * .06)
    for j in range(k):
        for i in range(n): w.m.quad(P(i + 1, j), P(i, j), P(i, j + 1), P(i + 1, j + 1), ATLAS, ("red", "white", "blue", "white")[((i + j * 2) // 3) % 4])


def bench(w, t, pal="wood", L=1.5):
    w.slab(t, .4, L, .05, .36, pal, d0=.03, skip=""); w.m.solid(*mm(w.p(t - L / 2, 0, .02), w.p(t + L / 2, .45, .4)))
    for x in (-.4, .4): w.slab(t + x * L, 0, .05, .4, .3, "frame", d0=.06, skip="td")


def shoes(w, t, L=1.2, rows=3):
    w.slab(t, 0, L, .03, .3, "wood", d0=.01, skip="")
    for i in range(rows + 1): w.slab(t, i * .24 + .02, L, .025, .3, "wood", d0=.01, skip="")
    for x in (-.5, .5): w.slab(t + x * L, 0, .03, rows * .24 + .05, .3, "wood", d0=.01, skip="")
    for i in range(rows):
        for j in range(int(L / .24)):
            if rnd.random() < .8:
                c = rnd.choice(("white", "blue", "pink", "yellow", "red", "black"))
                for e in (-.045, .045): w.slab(t - L / 2 + .15 + j * .24 + e, i * .24 + .045, .07, .06, .19, c, d0=.06, skip="d")
    w.m.solid(*mm(w.p(t - L / 2, 0, 0), w.p(t + L / 2, rows * .24, .3)))


def piano(m, x, y, z):
    m.box((x - .74, y, z - .15), (x + .74, y + 1.2, z + .15), "black"); m.box((x - .74, y + .6, z + .15), (x + .74, y + .7, z + .42), "black"); m.box((x - .66, y + .7, z + .2), (x + .66, y + .715, z + .4), "white", col=False)
    for i in range(35):
        if i % 7 not in (2, 6): m.box((x - .64 + i * .0375 + .014, y + .715, z + .2), (x - .64 + i * .0375 + .034, y + .725, z + .32), "black", skip="d", col=False)
    m.box((x - .2, y + .85, z + .15), (x + .2, y + 1.1, z + .17), "white", col=False); m.box((x - .36, y + .42, z + .62), (x + .36, y + .5, z + .95), "dwood")
    for a in (-.32, .32):
        for b in (.66, .91): m.box((x + a - .02, y, z + b - .02), (x + a + .02, y + .42, z + b + .02), "black", skip="td", col=False)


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
outer(f1, 0, aS, 24, [(food[0], food[1], 2.4)]); outer(f1, 0, bN, 24, [])
east = Wall(f1, V(24, 0, 0), V(-1, 0, 0)); east.o = V(24, 0, 0) if east.r.z > 0 else V(24, 0, 12 + W)
west = Wall(f1, V(0, 0, 0), V(1, 0, 0)); west.o = V(0, 0, 0) if west.r.z > 0 else V(0, 0, 12)
tz = lambda w, z: (V(w.o.x, w.o.y, z) - w.o).dot(w.r)
outer(f1, 0, east, 12 + W, []); outer(f1, 0, west, 12, [])
for w, x0, x1 in ((aN, W, 10.8), (aN, 13.2, 21.6), (bS, W, 10.8), (bS, 13.2, 21.6)): w.base(*span(w, x0, x1))
def side(m, x, z0, z1, n, y): w = Wall(m, V(x, y, z0), V(n, 0, 0)); w.o = V(x, y, z0) if w.r.z > 0 else V(x, y, z1); w.base(0, z1 - z0); return w
mW, mE, eW, wE = side(f1, 13.2, W, 12, -1, 0), side(f1, 10.8, W, 12, 1, 0), side(f1, 21.6, W, 12, 1, 0), side(f1, W, W, 12, -1, 0)
# 정문: 바깥이 환하게 비치는 유리문
t = tz(east, 1.2); east.frame(t, 1.9, 0, 2.2, "frame", d=.07); east.panel(t, .02, 1.9, 2.18, .012, "exterior", LIGHT); east.slab(t, 0, .06, 2.2, .06, "frame"); east.slab(t, .02, 1.9, .1, .05, "frame")
for k in (-.12, .12): east.slab(t + k, .85, .035, .5, .09, "chrome")
east.board(t, 2.32, .66, .23, "exit", d=.05)
east.board(tz(east, 3.9), .75, 1.5, 1.5, "board", "chrome"); f1.quad(V(23.3, .004, .55), V(22.2, .004, .55), V(22.2, .004, 1.85), V(23.3, .004, 1.85), ATLAS, "dark")
aS.shop(tx(aS, 21.3), "101", "blue"); aS.shop(tx(aS, 11), "103"); aS.shop(tx(aS, 5.6), "104", "dwood")
P = glassfront(f1, aS, *food, 3.4, "ter", "cream", "102", "glassFood", food[0] + 1.0)
aS.hang(food[1] + .15, "102"); aS.board(food[0] - .3, 1.55, .32, .144, "no102", d=.012)
f1.box((14.4, 0, -3.3), (18.2, .95, -2.7), "red"); f1.box((14.3, .95, -3.35), (18.3, .99, -2.65), "chrome", col=False)
r = Wall(f1, V(24, 0, -3.6), Sx); r.board(tx(r, 16.3), 1.45, 1.4, .7, "menu")
for x in (14.9, 15.6, 16.3): f1.cyl(V(x, .99, -3), .2, .1, "chrome", 16); f1.cyl(V(x, 1.085, -3), .18, .01, ("red", "orange", "cream")[int((x - 14.8) / .7)], 16)
for x in (15.2, 17.2):
    desk(f1, x, 0, -1.5, 1.0, .6, .72)
    for a in (-.25, .25): chair(f1, x + a * 1.6, 0, -.98, "red", .95, 1); chair(f1, x + a * 1.6, 0, -2.05, "red", .95, -1)
aN.shop(tx(aN, 17.4), "105"); barber(aN, tx(aN, 17.4) + 2.25); aN.shop(tx(aN, 6.6), "106", "pink", True)
bS.shop(tx(bS, 17.4), "107", "blue"); bS.shop(tx(bS, 6.6), "108", "green", True)
bN.shop(tx(bN, 20), "109", "red"); bN.shop(tx(bN, 13.4), "110", "dwood", True); bN.shop(tx(bN, 7), "111", "purple")
bN.door(tx(bN, 2.2)); bN.board(tx(bN, 2.2), 2.2, .6, .21, "wc", d=.05)
wd = tz(west, 6.4); west.door(wd, "dwood"); west.board(wd, 2.2, .6, .21, "office", d=.05); west.board(tz(west, 3.9), 1.0, 1.1, 1.1, "board", "chrome")
for w, z, i in ((east, 7.4, 1), (east, 8.1, 7), (east, 11.3, 9), (west, 9.0, 6)): w.panel(tz(w, z), 1.25, .42, .588, .004, "post%d" % i)
for w, t, i in ((mW, 2.4, 3), (mW, 3.1, 8), (mW, 7, 5), (mE, 4, 4), (mE, 6.6, 2), (mE, 7.2, 9), (eW, 3, 11), (eW, 6.4, 6), (wE, 3, 10), (wE, 6, 1)): w.panel(t, 1.25 + rnd.uniform(-.05, .05), .42, .588, .004, "post%d" % i)
for w, t in ((aS, tx(aS, 13.4)), (bN, tx(bN, 16.8)), (west, tz(west, 7.6))): extinguisher(w, t)
bench(mW, 5.2); bench(aN, tx(aN, 9.6), L=1.0)
for x, z, w, h, d, a, y in ((23.55, 9.3, .5, .4, .5, 4, 0), (23.58, 9.32, .42, .32, .4, -8, .4), (23.6, 9.95, .44, .36, .42, 12, 0), (.4, 8.6, .5, .42, .44, -6, 0), (.36, 8.6, .4, .3, .36, 9, .42), (20.95, 13.95, .46, .4, .4, 5, 0)): carton(f1, x, y, z, w, h, d, a); f1.solid((x - w / 2, y, z - d / 2), (x + w / 2, y + h, z + d / 2)) 
for x, z in ((23.6, 5.2), (3.0, .35), (13.5, 2.05), (10.5, 12.35)): plant(f1, x, 0, z)
chair(f1, 11.2, 0, 10.7, "green", 1, 1); chair(f1, 9.3, 0, 14.0, "grey", 1, 1); wet(f1, 5.2, 0, 13.3, .15)

# --- 계단실 ---
st = Mesh("SM_Env_ArcadeStairs"); X0, XL, Z0, ZM, Z1 = -1.2, -3.72, 12, 13.2, 14.4; n = 9; rz = H2 / 18; run = (X0 - XL) / n
top = H2 + CEIL
st.tri_floor(X0, 0, Z0, Z1, 0); st.tri_floor(-5.2, X0, Z0, Z1, 0)
def steps(zz0, zz1, y0, s):
    for i in range(n):
        xa = (X0 - i * run) if s < 0 else (XL + i * run); xb = xa + s * run; y = y0 + (i + 1) * rz; lo, hi = min(xa, xb), max(xa, xb)
        fr = [V(xa, y - rz, zz1), V(xa, y - rz, zz0), V(xa, y, zz0), V(xa, y, zz1)] if s < 0 else [V(xa, y - rz, zz0), V(xa, y - rz, zz1), V(xa, y, zz1), V(xa, y, zz0)]
        st.quad(*fr[::-1], DARK, [(p.z * .5, p.y * .5) for p in fr[::-1]]); st.tri_floor(lo, hi, zz0, zz1, y)
        e = xa + s * .035; st.box((min(xa, e), y - .001, zz0), (max(xa, e), y + .006, zz1), "yellow", skip="bd", col=False)
steps(Z0, ZM - .05, 0, -1); st.tri_floor(-5.2, XL, Z0, Z1, H2 / 2); steps(ZM + .05, Z1, H2 / 2, 1)
# 위 계단 아랫면, 두 계단 사이 벽
def wallq(p, col="white"): st.quad(*p, ATLAS, col)
wallq([V(XL, H2 / 2 - .16, ZM + .05), V(XL, H2 / 2 - .16, Z1), V(X0, H2 - .16, Z1), V(X0, H2 - .16, ZM + .05)][::-1], "ceil"); wallq([V(XL, H2 / 2 - .16, ZM + .05), V(XL, H2 / 2 - .16, Z1), V(X0, H2 - .16, Z1), V(X0, H2 - .16, ZM + .05)], "ceil")
wallq([V(X0, 0, ZM - .05), V(XL, 0, ZM - .05), V(XL, H2 / 2 + .06, ZM - .05), V(X0, .06, ZM - .05)][::1], "white"); wallq([V(XL, 0, ZM - .05), V(X0, 0, ZM - .05), V(X0, .06, ZM - .05), V(XL, H2 / 2 + .06, ZM - .05)], "white")
wallq([V(X0, H2 - .16, ZM + .05), V(XL, H2 / 2 - .16, ZM + .05), V(XL, H2 / 2 + .06, ZM + .05), V(X0, H2 + .06, ZM + .05)]); wallq([V(XL, H2 / 2 - .16, ZM + .05), V(X0, H2 - .16, ZM + .05), V(X0, H2 + .06, ZM + .05), V(XL, H2 / 2 + .06, ZM + .05)])
wallq([V(XL, 0, Z1), V(XL, 0, ZM - .05), V(XL, H2 / 2, ZM - .05), V(XL, H2 / 2, Z1)][::-1]); wallq([V(XL, 0, Z1), V(XL, 0, ZM - .05), V(XL, H2 / 2, ZM - .05), V(XL, H2 / 2, Z1)])
# 계단실 벽 넷과 천장
for a, b in ((V(0, 0, Z0), V(-5.2, 0, Z0)), (V(-5.2, 0, Z0), V(-5.2, 0, Z1)), (V(-5.2, 0, Z1), V(0, 0, Z1))):
    for p in ([a, b, b + V(0, top, 0), a + V(0, top, 0)], [b, a, a + V(0, top, 0), b + V(0, top, 0)]):
        c = (p[1] - p[0]).cross(V(0, 1, 0)); 
        if c.dot(V(-2.6, 0, 13.2) - p[0]) < 0: wallq(p)
st.ceil(-5.2, 0, Z0, Z1, top); st.solid((-5.4, 0, Z0 - .2), (0, top, Z0)); st.solid((-5.4, 0, Z1), (0, top, Z1 + .2)); st.solid((-5.4, 0, Z0), (-5.2, top, Z1)); st.solid((-5.2, top, Z0), (0, top + .2, Z1))
# 2층 바닥의 층계참(두께)과 난간
st.tri_floor(X0, 0, Z0, Z1, H2); st.ceil(X0, 0, Z0, Z1, CEIL); wallq([V(X0, CEIL, Z0), V(X0, CEIL, Z1), V(X0, H2, Z1), V(X0, H2, Z0)][::-1]); wallq([V(X0, CEIL, Z0), V(X0, CEIL, Z1), V(X0, H2, Z1), V(X0, H2, Z0)])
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
sw = Wall(st, V(-5.2, H2 / 2, Z0), V(1, 0, 0)); sw.o = V(-5.2, H2 / 2, Z0) if sw.r.z > 0 else V(-5.2, H2 / 2, Z1); sw.panel(1.2, 1.2, 1.0, .175 * 2, .004, "stair"); sw.panel(.45, 1.1, .42, .588, .004, "post1")
b1 = Wall(st, V(0, 0, Z1), N); b1.o = V(0, 0, Z1) if b1.r.x < 0 else V(-5.2, 0, Z1)
for y, k in ((0, "f1"), (H2, "f2")): b1.o = V(b1.o.x, y, Z1); b1.panel(tx(b1, -.6), 1.35, .5, .5, .004, k)
b2 = Wall(st, V(0, H2, Z0), Sx); b2.o = V(0, H2, Z0) if b2.r.x < 0 else V(-5.2, H2, Z0); b2.board(tx(b2, -.6), .85, 1.0, 1.0, "board", "chrome")
st.quad(V(-.95, top - .02, 13.5), V(-.25, top - .02, 13.5), V(-.25, top - .02, 12.9), V(-.95, top - .02, 12.9), LIGHT, "ceil"); st.quad(V(-4.8, top - .02, 13.5), V(-4.1, top - .02, 13.5), V(-4.1, top - .02, 12.9), V(-4.8, top - .02, 12.9), LIGHT, "ceil")
st.lights += [[-.6, 2.3, 13.2], [-3.4, top - .5, 13.2]]
RAMPS = [dict(a=[X0, 0, Z0], b=[XL, H2 / 2, ZM - .05]), dict(a=[X0, H2, ZM + .05], b=[XL, H2 / 2, Z1])]
st.solid((XL, 0, ZM - .05), (X0, 1.0, ZM + .05)); st.solid((XL, 1, ZM - .04), (-1.9, 2.5, ZM + .04)); st.solid((-1.9, 1, ZM - .04), (X0, H2 + .95, ZM + .04))

# --- 2층 ---
f2 = Mesh("SM_Env_ArcadeF2"); Y = H2; shell(f2, Y, False)
f2.solid((0, Y - .5, 0), (24, Y, 12 + W)); f2.solid((-.2, Y + CEIL, -.2), (24.2, Y + CEIL + .2, 14.6)); f1.solid((0, CEIL, 0), (24, CEIL + .1, 14.4))
aS = Wall(f2, V(24 if Wall(f2, V(0, 0, 0), Sx).r.x < 0 else 0, Y, 0), Sx); aN = Wall(f2, V(0 if aS.r.x < 0 else 24, Y, W), N); bS = Wall(f2, V(aS.o.x, Y, 12), Sx); bN = Wall(f2, V(aN.o.x, Y, 12 + W), N)
dj = span(aS, 13.4, 19.8); pn = span(aS, 5.6, 9.8); en = span(bN, 2.4, 6.8)
outer(f2, Y, aS, 24, [(*dj, 2.4), (*pn, 2.4)]); outer(f2, Y, bN, 24, [(*en, 2.4)])
east = Wall(f2, V(24, Y, east.o.z), V(-1, 0, 0)); west = Wall(f2, V(0, Y, west.o.z), V(1, 0, 0)); outer(f2, Y, east, 12 + W, []); outer(f2, Y, west, 12, [])
for w in (aN, bS): w.base(*span(w, W, 21.6))
eW, wE = side(f2, 21.6, W, 12, 1, Y), side(f2, W, W, 12, -1, Y)
P = glassfront(f2, bN, *en, 3.4, "blue", "roomblue", "201", "glassEng", en[0] + .9); bN.hang(en[1] + .15, "201"); bN.board(en[0] - .3, 1.55, .32, .144, "no201", d=.012)
r = Wall(f2, V(bN.o.x, Y, 14.4 + 3.6), N); r.board(tx(r, 4.6), .95, 1.9, .95, "abc", "wood"); r.panel(tx(r, 6.1), 1.0, .5, .7, .004, "post8")
for x in (3.3, 4.6, 5.9):
    for z in (15.4, 16.5): desk(f2, x, Y, z, .7, .45); chair(f2, x, Y, z - .38, "yellow", .85, -1)
P = glassfront(f2, aS, *pn, 3.4, "wood", "roompink", "207", "glassPiano", pn[1] - .9); aS.hang(pn[0] - .15, "207"); aS.board(pn[1] + .3, 1.55, .32, .144, "no207", d=.012)
piano(f2, 6.6, Y, -3.3); piano(f2, 8.6, Y, -3.3); r = Wall(f2, V(aS.o.x, Y, -3.6), Sx); r.board(tx(r, 7.6), 1.5, 1.3, .65, "note"); aS.panel(pn[1] - .9, 1.2, .3, .42, -.09, "post0"); aS.panel(pn[1] + 1.0, 1.25, .42, .588, .004, "post0"); aS.panel(pn[1] + 1.5, 1.25, .42, .588, .004, "post4")
aS.shop(tx(aS, 2.6), "208", "mint"); aN.shop(tx(aN, 18.2), "205", "wood"); aN.shop(tx(aN, 11.6), "210", "orange", True); aN.shop(tx(aN, 5.4), "209", "dwood")
bN.shop(tx(bN, 11), "202", "pink"); bN.shop(tx(bN, 18), "211", "green", True); bS.shop(tx(bS, 6.4), "203", "blue"); bS.shop(tx(bS, 14.6), "204", "green", True)
for w, z, i in ((east, 4.4, 5), (east, 5, 10), (east, 9.4, 11), (west, 3.6, 9), (west, 8, 6), (west, 8.6, 1)): w.panel(tz(w, z), 1.25, .42, .588, .004, "post%d" % i)
for w, t, i in ((eW, 2.2, 3), (eW, 5.4, 5), (eW, 6.0, 8), (wE, 2.6, 11), (wE, 5.8, 7)): w.panel(t, 1.25, .42, .588, .004, "post%d" % i)
bN.panel(tx(bN, 14.2), 1.25, .42, .588, .004, "post10"); aN.panel(tx(aN, 14.6), 1.25, .42, .588, .004, "post2")
extinguisher(bN, tx(bN, 8.0)); extinguisher(aS, tx(aS, 11.6)); extinguisher(east, tz(east, 7))
bench(east, tz(east, 10.4)); bench(aN, tx(aN, 14.9), L=1.3); shoes(aS, tx(aS, 12.3), 1.2); wet(f2, 22.6, Y, 7.4, .15)
for x, z in ((23.6, 13.95), (.4, 5.8), (20.4, .35), (8.9, 14.05)): plant(f2, x, Y, z)
carton(f2, .4, Y, 10.6, .5, .42, .44, 7); f2.solid((.15, Y, 10.4), (.65, Y + .42, 10.8)); chair(f2, 23.5, Y, 2.9, "red", 1, 1)

# --- 태권도장 ---
dm = Mesh("SM_Env_DojoRoom"); DH = 2.7; x0, x1, depth = 13.4, 19.8, 8.6; wS = Wall(dm, aS.o.copy(), Sx); a, b = dj; dA = tx(wS, 18.6)
P = glassfront(dm, wS, a, b, depth, "wood", "white", "206", "glassDojo", dA, DH, gap=True); dm.lights.pop()
f2.solid((x0 - .2, Y - .3, -depth - .4), (x1 + .2, Y, 0)); dm.solid((x0 - .2, Y + DH, -depth - .4), (x1 + .2, Y + DH + .2, 0))
wS.hang(b + .15, "206"); wS.board(a - .3 if False else tx(wS, 20.15), 1.55, .32, .144, "no206", d=.012)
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
for w in (xl, xr):
    for z in (-3.4, -5.6): 
        if w is xl: w.board(zt(w, z), .3, 2.0, 1.7, "sky", "wood")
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
objs.append(gd.done())
mats = []
for n_ in MATS:
    mt = bpy.data.materials.get(n_) or bpy.data.materials.new(n_); mats.append(mt); nt = mt.node_tree; bs = next(q for q in nt.nodes if q.type == "BSDF_PRINCIPLED")
    if not any(q.type == "TEX_IMAGE" for q in nt.nodes):
        im = nt.nodes.new("ShaderNodeTexImage"); im.image = bpy.data.images.load(HERE + "/../../../Assets/05. Art/Models/Environment/" + {"M_Env_Terrazzo": "T_Env_Terrazzo_BC.png", "M_Env_TerrazzoDark": "T_Env_TerrazzoDark_BC.png"}.get(n_, "T_Env_Arcade_BC.png"), check_existing=True); nt.links.new(im.outputs[0], bs.inputs["Base Color"])
        if n_ == "M_Env_ArcadeSticker": nt.links.new(im.outputs[1], bs.inputs["Alpha"])
        if n_ == "M_Env_ArcadeGlass": bs.inputs["Alpha"].default_value = .12
        if n_ == "M_Env_ArcadeLight": bs.inputs["Emission Strength"].default_value = 1; nt.links.new(im.outputs[0], bs.inputs["Emission Color"])
sc = bpy.data.scenes["ArcadeWork"]
for ob in objs:
    for mt in mats: ob.data.materials.append(mt)
    sc.collection.objects.link(ob)
json.dump({ob.name: dict(colliders=m.col, lights=m.lights) for ob, m in zip(objs, (f1, st, f2, dm, gd))} | {"ramps": RAMPS, "door": [18.6 + (.47 if False else 0), Y, -.1]}, open(HERE + "/_arcade_layout.json", "w"))
print([(ob.name, len(ob.data.vertices), len(ob.data.polygons)) for ob in objs], sum(len(m.col) for m in (f1, st, f2, dm)), sum(len(m.lights) for m in (f1, st, f2, dm)))
