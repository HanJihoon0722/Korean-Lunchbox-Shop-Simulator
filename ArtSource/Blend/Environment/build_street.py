# 가게 앞 거리의 건물, 공터, 골목, 작은 주차장, 도로를 만드는 블렌더 스크립트. 건물 앞은 -Y, 왼쪽 앞 모서리가 원점이다. 공터와 도로는 유니티 (x, z)를 그대로 (x, y)로 쓴다
import bpy, random, math, json, sys, importlib
SRC = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"
ART = SRC + "Assets/05. Art/Models/Environment/"; HERE = SRC + "ArtSource/Blend/Environment/"
if HERE not in sys.path: sys.path.insert(0, HERE)
import _street_data; importlib.reload(_street_data); from _street_data import B, SIGNS, BALLOON
import _street_fixtures as fx; importlib.reload(fx)  # 배관, 덕트, 환풍기, 실외기, 차양, 철문
import _street_gear as gear; importlib.reload(gear)  # 변압기, 계량기, 자판기, 음료 상자, 휴지통, 신호등 머리
J = json.load(open(HERE + "_street_signs.json", encoding="utf-8")); A, Q = 2048.0, float(J["size"])
GJ = json.load(open(HERE + "_street_glass.json", encoding="utf-8")); GW, GH = map(float, GJ["size"])
WALL, ATLAS, SIGN, GRIME, GLASS, LEAF, CLOTH = range(7)

def px(x0, y0, x1, y1, s=A): return [(x0 / s, 1 - y1 / s), (x1 / s, 1 - y1 / s), (x1 / s, 1 - y0 / s), (x0 / s, 1 - y0 / s)]
def window(i): return px(i % 7 * 256 + 3, 1709 + i // 7 * 171, i % 7 * 256 + 253, 1874 + i // 7 * 171)
def swatch(i): x, y = 1792 + i % 4 * 64, 1706 + i // 4 * 64; return px(x + 16, y + 16, x + 48, y + 48)
def rect(k): x, y, w, h = J["rects"][k][:4]; return px(x + 1, y + 1, x + w - 1, y + h - 1, Q)
def glass(k): x, y, w, h = GJ["rects"][k]; return [((x + 1) / GW, 1 - (y + h - 1) / GH), ((x + w - 1) / GW, 1 - (y + h - 1) / GH), ((x + w - 1) / GW, 1 - (y + 1) / GH), ((x + 1) / GW, 1 - (y + 1) / GH)]  # 가게 불투명 유리
def col(n, lit=False): x = J["pal"][n]; y = Q - (70 if lit else 30); return px(x + 10, y, x + 30, y + 20, Q)
fx.swatch, fx.col = swatch, col; aircon, fan, duct, door = fx.aircon, fx.fan, fx.duct, fx.door
GR = {"long": px(4, 2, 252, 252, 512), "short": px(260, 2, 508, 252, 512), "splash": px(4, 262, 508, 508, 512)}
CONC, DARKC, ALU, FRAME, CREAM, STONE, AW1, AW2, AW3, AW4, ACW, ROOF, TANKY, TANKB, YEL, WHITE, CURB, BROWN, FAN, RED = range(20)
G, FL, PAR = 3.8, 3.1, 0.8

class Mesh:
    tail = (CLOTH, gear.GEAR)
    def __init__(self): self.v, self.f, self.u, self.m, self.n = [], [], [], [], []; self.busy = []; fx.far = False; self.at()
    def at(self, x=0, y=0, dx=1, dy=0, z=0): self.T = (x, y, dx, dy, z)  # 지금부터 그릴 면의 기준. (dx, dy)가 오른쪽이고 그 왼쪽이 안쪽이다
    def quad(self, p, uv, mat=ATLAS, nor=None):  # nor는 둥근 면의 점마다 법선이다
        x, y, dx, dy, z = self.T; n = len(self.v); self.v += [(x + a * dx - b * dy, y + a * dy + b * dx, c + z) for a, b, c in p]; self.f.append(tuple(range(n, n + len(p)))); self.u.append(uv[:len(p)]); self.m.append(mat); self.n.append(nor and [(a * dx - b * dy, a * dy + b * dx, c) for a, b, c in nor])
    def wall(self, x0, x1, z0, z1, y=0, tile=4.0):
        if x1 - x0 > .01 and z1 - z0 > .01: self.quad([(x0, y, z0), (x1, y, z0), (x1, y, z1), (x0, y, z1)], [(a / tile, b / tile) for a, b in ((x0, z0), (x1, z0), (x1, z1), (x0, z1))], WALL)
    def face(self, x0, x1, z0, z1, y, uv, mat=ATLAS): self.quad([(x0, y, z0), (x1, y, z0), (x1, y, z1), (x0, y, z1)], uv, mat)
    def flat(self, x0, x1, y0, y1, z, uv, mat=ATLAS): self.quad([(x0, y0, z), (x1, y0, z), (x1, y1, z), (x0, y1, z)], uv, mat)
    def box(self, x0, x1, y0, y1, z0, z1, sw, skip="", mat=ATLAS):  # sw가 None이면 벽 재질
        F = {"f": [(x0, y0, z0), (x1, y0, z0), (x1, y0, z1), (x0, y0, z1)], "b": [(x1, y1, z0), (x0, y1, z0), (x0, y1, z1), (x1, y1, z1)], "l": [(x0, y1, z0), (x0, y0, z0), (x0, y0, z1), (x0, y1, z1)], "r": [(x1, y0, z0), (x1, y1, z0), (x1, y1, z1), (x1, y0, z1)], "t": [(x0, y0, z1), (x1, y0, z1), (x1, y1, z1), (x0, y1, z1)], "d": [(x0, y1, z0), (x1, y1, z0), (x1, y0, z0), (x0, y0, z0)]}
        for k, p in F.items():
            if k in skip: continue
            if sw is None: self.quad(p, [((a[0] if k in "fbtd" else a[1]) / 4, (a[2] if k not in "td" else a[1]) / 4) for a in p], WALL)
            else: self.quad(p, swatch(sw) if isinstance(sw, int) else sw, mat)
    def paint(self, x0, x1, y0, y1, z0, z1, c, skip="", lit=False): self.box(x0, x1, y0, y1, z0, z1, col(c, lit), skip, SIGN)
    def tube(self, x, y, z0, z1, r0, r1, n, uv, mat=ATLAS, cap=True):
        P = [(math.cos(k * 2 * math.pi / n), math.sin(k * 2 * math.pi / n)) for k in range(n)]
        for k in range(n): a, b = P[k], P[(k + 1) % n]; self.quad([(x + r0 * a[0], y + r0 * a[1], z0), (x + r0 * b[0], y + r0 * b[1], z0), (x + r1 * b[0], y + r1 * b[1], z1), (x + r1 * a[0], y + r1 * a[1], z1)], uv, mat)
        if cap: self.quad([(x + r1 * a, y + r1 * b, z1) for a, b in P], (uv * 6)[:n], mat)
    def grime(self, x0, x1, z0, z1, kind, y=-.012):  # 긴 벽에서 그림이 옆으로 늘어나지 않게 제 비율에 가까운 폭으로 나눠, 하나 걸러 좌우를 뒤집어 잇는다
        n = max(1, round((x1 - x0) / ((z1 - z0) * (2.1 if kind == "splash" else 1.5)))); w = (x1 - x0) / n; a, b, c, d = GR[kind]
        for i in range(n): self.face(x0 + i * w, x0 + (i + 1) * w, z0, z1, y, [b, a, d, c] if i % 2 else [a, b, c, d], GRIME)
    def build(self, name, mats, scene):
        k = sorted(range(len(self.m)), key=lambda i: self.tail.index(self.m[i]) + 1 if self.m[i] in self.tail else 0); self.f, self.u, self.m, self.n = ([q[i] for i in k] for q in (self.f, self.u, self.m, self.n))  # tail에 적은 빨래와 거리 물건 재질이 맨 뒤 칸에 오게 한다. 씬에 정해 둔 재질 순서가 밀리지 않는다
        used = sorted(set(self.m)); me = bpy.data.meshes.new(name); me.from_pydata(self.v, [], self.f); uv = me.uv_layers.new(name="UVMap"); uv.data.foreach_set("uv", [c for face in self.u for p in face for c in p])
        for i in used: me.materials.append(mats[i])
        me.polygons.foreach_set("material_index", [used.index(i) for i in self.m]); me.update()
        if any(self.n): N = [q for k, a in enumerate(self.n) for q in (a or [tuple(me.polygons[k].normal)] * len(self.f[k]))]; me.shade_smooth(); me.normals_split_custom_set(N)
        ob = bpy.data.objects.new(name, me); scene.collection.objects.link(ob); return ob

FONTS = {"JUA": SRC + "Assets/08. Fonts/BMJUA_ttf.ttf", "BH": SRC + "ArtSource/Fonts/BlackHanSans-Regular.ttf", "DH": SRC + "ArtSource/Fonts/DoHyeon-Regular.ttf"}
def glyphs(t, font, depth):
    cu = bpy.data.curves.new("tmp", "FONT"); cu.body = t; cu.font = bpy.data.fonts.load(FONTS[font], check_existing=True); cu.resolution_u = 1; cu.extrude = depth / 2; cu.fill_mode = "FRONT" if depth else "FRONT"
    ob = bpy.data.objects.new("tmp", cu); bpy.context.scene.collection.objects.link(ob); dg = bpy.context.evaluated_depsgraph_get(); ev = ob.evaluated_get(dg); me = ev.to_mesh()
    v = [tuple(q.co) for q in me.vertices]; f = [(tuple(p.vertices), p.normal.z) for p in me.polygons]; ev.to_mesh_clear(); bpy.data.objects.remove(ob); bpy.data.curves.remove(cu); return v, f
def letters(M, t, font, cx, cz, mw, mh, y, depth, face, side, lit=True):  # 튀어나온 글자
    v, f = glyphs(t, font, 1.0); X, Y = [a[0] for a in v], [a[1] for a in v]; w, h = max(X) - min(X), max(Y) - min(Y); k = min(mw / w, mh / h); ox, oy = (max(X) + min(X)) / 2, (max(Y) + min(Y)) / 2
    for idx, nz in f:
        P = [((v[i][0] - ox) * k + cx, (v[i][1] - oy) * k + cz, v[i][2]) for i in idx]; front = nz > .5
        M.quad([(a, y - depth * (c + .5), b) for a, b, c in P], (col(face, lit) if front else col(side)) * (1 + len(P) // 4), SIGN)

def opening(M, x0, x1, z0, z1, dep, rv):
    M.quad([(x0, 0, z0), (x0, dep, z0), (x0, dep, z1), (x0, 0, z1)], swatch(rv)); M.quad([(x1, dep, z0), (x1, 0, z0), (x1, 0, z1), (x1, dep, z1)], swatch(rv))
    M.quad([(x0, dep, z1), (x1, dep, z1), (x1, 0, z1), (x0, 0, z1)], swatch(rv)); M.quad([(x0, 0, z0), (x1, 0, z0), (x1, dep, z0), (x0, dep, z0)], swatch(rv))
def frame(M, x0, x1, z0, z1, y, sw, bars, t=0.05):
    M.box(x0, x1, y - 0.05, y, z0, z0 + t, sw, "bdlr"); M.box(x0, x1, y - 0.05, y, z1 - t, z1, sw, "btlr")
    for x in [x0 + t / 2] + [x0 + (x1 - x0) * b for b in bars] + [x1 - t / 2]: M.box(x - t / 2, x + t / 2, y - 0.05, y, z0 + t, z1 - t, sw, "btd")
def board(M, key, x0, x1, z0, z1, y, d=.12):  # 틀이 있는 간판 판
    M.box(x0, x1, y, y + d, z0, z1, FRAME, "fb"); M.face(x0, x1, z0, z1, y, rect(key), SIGN); t = .035
    M.box(x0 - t, x1 + t, y - .025, y + .03, z1, z1 + t, ALU, "b"); M.box(x0 - t, x1 + t, y - .025, y + .03, z0 - t, z0, ALU, "b"); M.box(x0 - t, x0, y - .025, y + .03, z0, z1, ALU, "btd"); M.box(x1, x1 + t, y - .025, y + .03, z0, z1, ALU, "btd")
def blade(M, key, x, z, h, w=.75):  # 벽에서 튀어나온 세로 간판
    y0, y1 = -.2 - w, -.2; u = rect(key); M.box(x - .11, x + .11, y0, y1, z, z + h, FRAME, "lr")
    M.quad([(x + .11, y0, z), (x + .11, y1, z), (x + .11, y1, z + h), (x + .11, y0, z + h)], u, SIGN); M.quad([(x - .11, y1, z), (x - .11, y0, z), (x - .11, y0, z + h), (x - .11, y1, z + h)], u, SIGN)
    for b in (z + .15, z + h - .2): M.box(x - .03, x + .03, y1, 0, b, b + .06, FRAME, "fb")
def standee(M, key, x, y):  # 앞뒤 두 판이 위에서 맞닿은 입간판. 판마다 두께와 다리가 있다
    u = rect(key); w, d, h0, h1, t = .31, .24, .1, 1.05, .025; bk = swatch(ACW); ed = swatch(FRAME)
    for s in (1, -1):
        X = lambda a, o, z: (x + a * s, y - s * (d * (h1 - z) / (h1 - .04) + .012 + o), z)  # o는 바깥쪽 두께
        A = [X(-w, t, h0), X(w, t, h0), X(w, t, h1), X(-w, t, h1)]; Z = [X(-w, 0, h0), X(w, 0, h0), X(w, 0, h1), X(-w, 0, h1)]
        M.quad(A, u, SIGN); M.quad([Z[1], Z[0], Z[3], Z[2]], bk)
        for a, b in ((0, 1), (1, 2), (2, 3), (3, 0)): M.quad([Z[a], Z[b], A[b], A[a]], ed)
        for q in (-w, w - .035):
            P = [X(q, t, 0), X(q + .035, t, 0), X(q + .035, t, h0), X(q, t, h0)]; R = [X(q, 0, 0), X(q + .035, 0, 0), X(q + .035, 0, h0), X(q, 0, h0)]
            M.quad(P, ed); M.quad([R[1], R[0], R[3], R[2]], ed); M.quad([R[0], P[0], P[3], R[3]], ed); M.quad([P[1], R[1], R[2], P[2]], ed)
    for q in (-w + .06, w - .08): M.box(x + q, x + q + .02, y - .15, y + .15, .42, .44, ALU)
def parasol(M, x, y, c):
    M.tube(x, y, 0, 2.35, .03, .03, 6, swatch(ALU), cap=False); M.tube(x, y, 0, .22, .25, .22, 8, swatch(DARKC))
    for k in range(8):
        a, b = k * math.pi / 4, (k + 1) * math.pi / 4; p = [(x + 1.25 * math.cos(a), y + 1.25 * math.sin(a), 1.95), (x + 1.25 * math.cos(b), y + 1.25 * math.sin(b), 1.95), (x, y, 2.5)]; M.quad(p, col(c[k % len(c)]), SIGN); M.quad(p[::-1], swatch(DARKC))

STAND = []  # 입간판 자리. 거리가 어수선하지 않게 둘 중 하나만 세운다
def shop(M, s, key, rng):
    x0, x1, kind = s["x0"], s["x1"], s["kind"]; a, b, top, dep = x0 + .2, x1 - .2, 2.7, .3; alu = s["door"] < .5; fr = ALU if alu else FRAME
    M.box(x0, a, -.06, 0, 0, top, STONE, "bd"); M.box(b, x1, -.06, 0, 0, top, STONE, "bd"); opening(M, a, b, 0, top, dep, DARKC); M.box(a, b, dep - .12, dep, 0, .3, DARKC, "bdlr")
    M.face(a, b, .3, top, dep, glass(key), GLASS); L = b - a; dr, dw = s["dr"], s["dw"]; frame(M, a, b, .3, top, dep, fr, [dr, dr + dw, .8 if dr < .5 else .25], .06); M.box(a, b, dep - .04, dep, 2.18, 2.24, fr, "blr")
    dx = a + L * dr + .12; M.box(dx, dx + .04, dep - .13, dep - .09, .95, 1.5, ALU, "b"); M.box(a + L * dr, a + L * (dr + dw), dep - .14, dep - .115, .02, .285, fr, "b"); M.wall(x0, x1, top, G)
    c = (x0 + x1) / 2 + s["off"]; w, h, y, z = s["w"], s["h"], -s["y"], 2.76; l, r = c - w / 2, c + w / 2
    if "sign" in s:
        board(M, s["sign"], l, r, z, z + h, y, -y - .02); _, _, _, _, bg, fg = J["rects"][s["sign"]]
        if s["st"] == "base": letters(M, s["nm"], s["font"], c, z + h * .58, w * .84, h * .56, y - .02, .09, fg, "GREY" if fg in ("WHITE", "IVORY") else "INK")
        if s["st"] in ("brush", "old"):  # 간판을 비추는 등
            for k in range(max(2, int(w / 1.6))): q = l + w * (k + .5) / max(2, int(w / 1.6)); M.box(q - .015, q + .015, y - .4, y + .05, z + h + .16, z + h + .19, FRAME, "b"); M.box(q - .07, q + .07, y - .5, y - .36, z + h + .08, z + h + .17, FRAME); M.flat(q - .05, q + .05, y - .48, y - .38, z + h + .075, col("IVORY", True)[::-1], SIGN)
    else: letters(M, s["nm"], s["font"], c, z + h / 2, w * .9, h, -.04, .12, ["WHITE", "YEL", "RED", "GREEN"][int(s["door"] * 4)], "GREY"); M.box(l + .1, r - .1, -.05, 0, z + h * .2, z + h * .24, ALU, "b")
    if "pil" in s: q = b - .56 if dr < .5 else a + .04; board(M, s["pil"], q, q + .5, .45, 2.45, -.1, .06)
    if s["aw"] and s["ex"] != 4:
        zt, zb, o, n = z - .04, z - .5, -1.15, max(5, int(w / .45))
        for k in range(n):
            p, q = l + (r - l) * k / n, l + (r - l) * (k + 1) / n; u = swatch(s["aw"] if k % 2 == 0 else AW4); M.quad([(p, o, zb), (q, o, zb), (q, 0, zt), (p, 0, zt)], u); M.quad([(p, o, zb - .2), (q, o, zb - .2), (q, o, zb), (p, o, zb)], u)
        M.quad([(l, 0, zt - .02), (r, 0, zt - .02), (r, o + .02, zb - .02), (l, o + .02, zb - .02)], swatch(DARKC)); M.quad([(r, o, zb), (r, 0, zb), (r, 0, zt)], swatch(s["aw"])); M.quad([(l, 0, zb), (l, o, zb), (l, 0, zt)], swatch(s["aw"]))
    ex = s["ex"]; free = (a + .1, a + L * dr - .1) if dr > .5 else (a + L * (dr + dw) + .1, b - .1)  # 문 앞은 비운다
    if free[1] - free[0] < 1.3: ex = 2 if ex else 0
    if ex in (1, 5):  # 앞에 내놓은 매대
        q, e = free[0], min(free[1], free[0] + 1.7); cx, cy = kind % 4 * 512, 1024 + kind // 4 * 341; M.box(q, e, -1.05, -.35, 0, .42, BROWN, "dtb"); M.quad([(q, -1.05, .42), (e, -1.05, .42), (e, -.35, .74), (q, -.35, .74)], px(cx + 20, cy + 226, cx + 340, cy + 288)); M.quad([(e, -1.05, .42), (e, -.35, .42), (e, -.35, .74)], swatch(BROWN)); M.quad([(q, -.35, .42), (q, -1.05, .42), (q, -.35, .74)], swatch(BROWN))
    if ex == 2: STAND.append(key)
    if ex == 2 and len(STAND) % 2: standee(M, "st%d" % rng.choice([1, 3] if kind == 7 else [0, 2, 4] if any(k in s["nm"] for k in ("마트", "상회", "건어물")) else [7, 7] if kind == 6 else [5, 6]), free[0] + .3, -1.0)
    if ex == 3:
        for q in (free[0], free[0] + .55): h = rng.uniform(.35, .75); fx.pot(M, q + .2, -.35, .19, .36, rng.choice([DARKC, RED, STONE])); fx.plant(M, q + .2, -.35, .3, .26, h + .08)
    if ex == 4:  # 파라솔과 상자
        q = free[0] + .5; parasol(M, q, -1.35, rng.choice([("RED", "YEL", "BLUE", "WHITE"), ("GREEN", "WHITE"), ("BLUE", "WHITE")]))
        for k in range(3):  # 음료 상자 더미
            e = q - .3 + k * .52; h = rng.choice([.28, .56, .84]); c = rng.choice(["YEL", "BLUE", "RED", "IVORY"]); rng.choice(range(4)); n = round(h / .28)
            for i in range(n): gear.crate(M, e + .23 + (i % 2) * .012, -.36 - (i % 2) * .01, i * .28, "YB"[(c in ("BLUE", "RED")) ^ (i % 2)], .7 if i == n - 1 else 0, k * 7 + i)
    M.grime(x0 + .1, x1 - .1, 2.75, G, "short")

def floorwin(M, L, z, st, fr, rng, stripe=None, seg=False):  # 한 층의 창. 너비 L인 앞면 하나
    pool = [0, 1, 2, 3, 7, 8, 10, 12]
    if st in ("ribbon", "stripe"):
        z0, z1, d = z + 1.0, z + 2.45, .1; M.wall(0, L, z, z0); M.wall(0, L, z1, z + FL); M.quad([(0, 0, z0), (L, 0, z0), (L, d, z0), (0, d, z0)], swatch(CONC)); M.quad([(0, d, z1), (L, d, z1), (L, 0, z1), (0, 0, z1)], swatch(DARKC)); n = max(1, round(L / 1.5))
        for k in range(n): M.face(L * k / n, L * (k + 1) / n, z0, z1, d, window(rng.choice(pool)))
        for k in range(n + 1): q = min(L - .036, max(.036, L * k / n)); M.box(q - .03, q + .03, d - .06, d, z0, z1, fr, "btd")
        M.box(0, L, d - .05, d, z0 + .42, z0 + .47, fr, "blr"); M.box(-.02, L + .02, -.05, 0, z0 - .07, z0, CONC, "b" if seg else "b")
        if stripe: M.face(-.01, L + .01, z + .12, z + .62, -.02, col(stripe), SIGN); M.quad([(-.01, -.02, z + .62), (L + .01, -.02, z + .62), (L + .01, 0, z + .62), (-.01, 0, z + .62)], col(stripe), SIGN)
        return
    n = max(1, round(L / (3.4 if st == "punch" else 3.0))); bw = L / n; g = st == "glass"; z0, z1 = (z + .55, z + 2.5) if g else (z + .95, z + 2.42); q = .9 if g else .56
    for k in range(n):
        x0, x1 = k * bw, (k + 1) * bw; a, b = x0 + bw * (1 - q) / 2, x1 - bw * (1 - q) / 2; M.wall(x0, x1, z, z0); M.wall(x0, x1, z1, z + FL); M.wall(x0, a, z0, z1); M.wall(b, x1, z0, z1); d = .08 if g else .18; opening(M, a, b, z0, z1, d, DARKC); M.face(a, b, z0, z1, d, window(rng.choice(pool))); frame(M, a, b, z0, z1, d, fr, [.33, .67] if b - a > 2.2 else [.5])
        if g: M.box(a, b, d - .044, d, z0 + .5, z0 + .55, fr, "blr")
        else: M.box(a - .08, b + .08, -.09, 0, z0 - .09, z0, CONC, "b"); M.grime(a - .05, b + .05, z0 - .95, z0 - .09, "short")
        if rng.random() < .28 and not g:  # 간판과 겹치는 자리면 실외기를 달지 않는다
            e = a + rng.random() * max(.05, b - a - .9)
            if not any(e < u1 and e + .9 > u0 and z0 - .95 < v1 and z0 - .15 > v0 for u0, u1, v0, v1 in M.busy): aircon(M, e, z0 - .83)

def sidewall(M, L, T, floors, rng, win=True, signs=(), pipe=True, door=None):  # door는 문 구멍 (시작, 끝, 높이). 문과 안쪽 방은 build_den.py가 만든다
    if door: a, b, h = door; M.wall(0, a, 0, T); M.wall(b, L, 0, T); M.wall(a, b, h, T); M.grime(0, a - .08, 0, 1.1, "splash"); M.grime(b + .08, L, 0, 1.1, "splash")
    else: M.wall(0, L, 0, T); M.grime(0, L, 0, 1.1, "splash")
    M.grime(0, L * .5, T - 2.6, T, "long"); M.grime(L * .5, L, T - 2.2, T, "long")
    if win:
        for f in range(floors):
            z = (G + (f - 1) * FL if f else 0) + 1.1
            for x in ([L * .3, L * .7] if L > 8 else [L * .5]):
                if rng.random() < .2 or (f == 0 and rng.random() < .5): continue
                w = rng.choice([.6, .8, 1.1]); M.face(x - w, x + w, z, z + 1.1, -.015, window(rng.choice([0, 1, 3, 8, 10]))); frame(M, x - w, x + w, z, z + 1.1, -.012, ALU, [.5]); M.box(x - w - .06, x + w + .06, -.1, 0, z - .07, z, CONC, "b"); M.grime(x - w, x + w, z - 1.0, z - .07, "short")
                if rng.random() < .4: aircon(M, x - w + .1, z - .85)
    if pipe: c = L * (.5 if L > 8 else .88); fx.drain(M, c + .05, 0, T - .08); fx.gas(M, L * .12, G + (floors - 2) * FL + 1.2 if floors > 1 else T * .6, [G + k * FL + .5 for k in range(floors - 1)])
    for i, k in enumerate(signs): h = SIGNS[k]["h"]; w = SIGNS[k]["w"]; board(M, k, L / 2 - w / 2, L / 2 + w / 2, T - 1.6 - i * FL - h, T - 1.6 - i * FL, -.18, .16)

def hit(ups, x0, x1, z0, z1): return any(x0 < u[3] + .08 and x1 > u[2] - .08 and z0 < u[5] + .05 and z1 > u[4] - .05 for u in ups)
def spot(ups, xs, w, z0, z1, W): return next((x for x in xs if x >= .25 and x + w <= W - .25 and not hit(ups, x, x + w, z0, z1)), None)
def place(b, W, H, st):  # 위층 간판 자리. 서로 겹치거나 벽 밖으로 나가면 옮기고, 좁으면 비율대로 줄이고, 그래도 안 되면 달지 않는다
    out = []; nb = max(1, round(W / 4.2))
    for kind, f, j, key in b["ups"]:
        if kind == "blade": x = .35 if j else W - .35; out.append((kind, key, x - .13, x + .13, G + .95, G + .95 + SIGNS[key]["h"]))
    for kind, f, j, key in b["ups"]:
        s = SIGNS[key]; c = W * (j + .5) / nb; z = G + (f - 1) * FL
        if kind == "strip":
            for k in (1, .9, .8, .7, .6):
                w, h = s["w"] * k, s["h"] * k; x = spot(out, [c - w / 2 + e * g for e in range(9) for g in (-.1, .1)], w, z + 2.58, z + 2.58 + h, W)
                if x is not None: out.append((kind, key, x, x + w, z + 2.58, z + 2.58 + h)); break
        if kind == "vinyl":  # 창 하나의 유리 안쪽에 붙인다
            if st in ("punch", "glass"): n = max(1, round(W / (3.4 if st == "punch" else 3.0))); bw = W / n; c = (int(c / bw) + .5) * bw; w = min(2.6, bw * (.56 if st == "punch" else .9) - .16)
            else: w = 2.6
            h = .6 * w / 2.6; hit(out, c - w / 2, c + w / 2, z + 1.85 - h / 2, z + 1.85 + h / 2) or out.append((kind, key, c - w / 2, c + w / 2, z + 1.85 - h / 2, z + 1.85 + h / 2))
    for kind, f, j, key in b["ups"]:
        if kind != "banner": continue
        for k in (1, .8, .65):
            w, h = 4.6 * k, .75 * k; x = spot(out, [W / 2 - w / 2 + e * g for e in range(30) for g in (-.15, .15)], w, H + .03, H + .03 + h, W)
            if x is not None: out.append((kind, key, x, x + w, H + .03, H + .03 + h)); break
    return out

def cornersign(M, s, W, r):  # 앞 간판의 바탕색과 아래 띠를 그대로 이어 둥근 모서리를 감싸는 간판
    n = 20; z0, z1, t = 2.76, 2.76 + s["h"], .035; x0, y0, w, h = J["rects"][s["sign"]][:4]; u = px(x0 + w * .01, y0 + 1, x0 + w * .02, y0 + h - 1, Q); al, bk = swatch(ALU), swatch(FRAME); a0 = (s["x0"] + s["x1"]) / 2 + s["off"] + s["w"] / 2 + t
    def band(R, lo, hi, uv, mat): P = [(a0, r - R, 0, -1)] + [(W + R * math.sin(a), r - R * math.cos(a), math.sin(a), -math.cos(a)) for a in (math.pi / 2 * k / n for k in range(n + 1))]; [M.quad([(*p[:2], lo), (*q[:2], lo), (*q[:2], hi), (*p[:2], hi)], uv, mat, [(*p[2:], 0), (*q[2:], 0), (*q[2:], 0), (*p[2:], 0)]) for p, q in zip(P, P[1:])]; return P
    def lid(A, B, z, up, uv): [M.quad([(*p[:2], z), (*q[:2], z), (*e[:2], z), (*c[:2], z)][::1 if up else -1], uv) for p, q, c, e in zip(A, A[1:], B, B[1:])]
    O = band(r + s["y"], z0, z1, u, SIGN); I = [(a0, 0)] + [(W + r * math.sin(math.pi / 2 * k / n), r - r * math.cos(math.pi / 2 * k / n)) for k in range(n + 1)]
    for lo in (z0 - t, z1): E = band(r + s["y"] + .025, lo, lo + t, al, ATLAS); lid(E, I, lo + t, True, al); lid(E, I, lo, False, al)
    x = W + r + s["y"]; M.quad([(x, r, z0), (W + r, r, z0), (W + r, r, z1), (x, r, z1)], bk); M.box(x - .03, x + .025, r, r + t, z0 - t, z1 + t, ALU)  # 옆벽 쪽 끝
def building(b, mats, scene):
    M = Mesh(); fx.far = b["n"][:3] in ("End", "Tow", "Vil"); rng = random.Random(b["seed"]); w, floors, D, r = b["w"], b["fl"], b["d"], b.get("rnd", 0); W = w - r; near = b["n"].startswith("Opp"); H = G + (floors - 1) * FL; T = H + PAR; st = b["st"]; fr = ALU if b["seed"] % 2 else FRAME; sl, sr = b["skL"], b["skR"]; stripe = {"stripe": "GBLUE" if near else rng.choice(["KRED", "GBLUE", "NAVY", "STEEL"])}.get(st)
    for j, s in enumerate(b["shops"]): shop(M, s, "%s_%d" % (b["n"], j), rng)
    if not b["shops"]:  # 가게가 없는 1층
        M.wall(0, W, 0, G); M.box(W * .5 - .6, W * .5 + .6, -.04, 0, 0, 2.2, FRAME, "bd"); M.box(W * .5 - .9, W * .5 + .9, -.8, 0, 2.4, 2.52, CONC, "b"); M.grime(0, W, 0, 1.1, "splash")
        for x in (W * .2, W * .8): M.face(x - .7, x + .7, 1.1, 2.3, -.015, window(3)); frame(M, x - .7, x + .7, 1.1, 2.3, -.012, ALU, [.5])
    for s in b["shops"]: c = (s["x0"] + s["x1"]) / 2 + s["off"]; M.busy.append((c - s["w"] / 2, c + s["w"] / 2, 2.7, 3.0 + s["h"]))
    ups = place(b, W, H, st); M.busy += [u[2:6] for u in ups]
    for f in range(floors - 1): floorwin(M, W, G + f * FL, st, fr, rng, stripe)
    M.wall(0, W, H, T); M.box(-.04, W + (.04 if not r else 0), -.07, .2, T, T + .1, CONC, "bd"); M.grime(0, W / 2, T - 1.5, T, "long"); M.grime(W / 2, W, T - 1.7, T, "long")
    if st in ("punch", "glass"): M.box(-.02, W + .02, -.05, 0, G - .02, G + .1, STONE, "b")
    for kind, key, x0, x1, z0, z1 in ups:
        if kind == "strip": board(M, key, x0, x1, z0, z1, -.2, .18)
        if kind == "vinyl": M.face(x0, x1, z0, z1, {"glass": .01, "punch": .11}.get(st, .02), rect(key), SIGN)
        if kind == "blade": blade(M, key, (x0 + x1) / 2, z0, z1 - z0)
        if kind == "banner": M.face(x0, x1, z0, z1, -.05, rect(key), SIGN)
    if near and not any(u[0] == "banner" for u in ups):
        k = W * .4; q = spot(ups, [W / 2 - k / 2 + e * g for e in range(12) for g in (-.3, .3)], k, H + .1, H + .74, W)
        if q is not None: letters(M, b["name"], "DH", q + k / 2, H + .42, k, .5, -.02, .07, "STEEL", "INK", False)
    bl, br, bk = (sl, D), (w + sr, D), math.hypot
    if r:  # 둥근 모서리
        n = 5; P = [(W + r * math.sin(k * math.pi / 2 / n), r - r * math.cos(k * math.pi / 2 / n)) for k in range(n + 1)]
        for p, q in zip(P, P[1:]):
            L = bk(q[0] - p[0], q[1] - p[1]); M.at(*p, (q[0] - p[0]) / L, (q[1] - p[1]) / L); M.wall(0, L, 0, .4); M.face(0, L, .4, 2.7, 0, glass("plain"), GLASS); M.box(-.03, .03, -.05, 0, .4, 2.7, ALU, "btd"); M.wall(0, L, 2.7, G)
            for f in range(floors - 1): floorwin(M, L, G + f * FL, st, fr, rng, stripe, True)
            M.wall(0, L, H, T); M.box(-.02, L + .02, -.07, .2, T, T + .1, CONC, "bdlr")
        M.at(); cornersign(M, b["shops"][-1], W, r); L = D - r; M.at(w, r, 0, 1); M.wall(0, L, 0, G); M.grime(0, L, 0, 1.1, "splash"); M.box(1, 2.1, -.04, 0, 0, 2.2, FRAME, "bd")
        for f in range(floors - 1): floorwin(M, L, G + f * FL, st, fr, rng, stripe)
        M.wall(0, L, H, T); M.box(0, L, -.07, .2, T, T + .1, CONC, "bd")
    else: L = bk(sr, D); M.at(w, 0, sr / L, D / L); sidewall(M, L, T, floors, rng, bool(b.get("sideR")), b.get("sgR", ()), bool(b.get("sideR")), b.get("doorR")); M.box(.02, L - .02, -.05, .2, T, T + .096, CONC, "bd")
    L = bk(sl, D); M.at(*bl, -sl / L, -D / L); sidewall(M, L, T, floors, rng, bool(b.get("sideL")), b.get("sgL", ()), bool(b.get("sideL"))); M.box(.02, L - .02, -.05, .2, T, T + .096, CONC, "bd"); M.at()
    M.quad([(*br, 0), (*bl, 0), (*bl, T), (*br, T)], [(p / 4, q / 4) for p, q in ((0, 0), (w, 0), (w, T), (0, T))], WALL); M.quad([(0, 0, T), (W, 0, T), (w, r, T), (*br, T), (*bl, T)] if r else [(0, 0, T), (w, 0, T), (*br, T), (*bl, T)], swatch(ROOF) * 2)
    if floors > 1: c = (w + sl * .5 + sr * .5) / 2; q = min(1.5, w * .18); M.box(c, c + 2 * q, 4.5, 7.5, T, T + 2.6, None, "d"); M.box(c - .1, c + 2 * q + .1, 4.4, 7.6, T + 2.6, T + 2.72, CONC); M.tube(c - 1.4, 5.5, T, T + 1.7, .8, .8, 10, swatch(TANKY if b["seed"] % 2 else TANKB)); M.tube(c - 1.4, 5.5, T + 1.7, T + 2.0, .8, .05, 10, swatch(TANKY if b["seed"] % 2 else TANKB), cap=False)
    fx.drain(M, .15, G + .15 if floors > 1 else 2.75, T - .08, "wall"); return M.build("SM_Env_" + b["n"], mats, scene)

def lathe(M, x, y, z, prof, n, colf):
    for i in range(len(prof) - 1): M.tube(x, y, z + prof[i][0], z + prof[i + 1][0], prof[i][1], prof[i + 1][1], n, col(colf(i)), SIGN, i == len(prof) - 2)
def bowling(mats, scene):  # 공터 안쪽의 큰 볼링장 상가
    M = Mesh(); fx.far = True; w, D, n = 15.0, 12.0, 5; H = G + 4 * FL; T = H + 1.6; rng = random.Random(3)
    M.box(0, w, -.1, 0, 0, .3, CONC, "bd"); M.wall(0, 2.8, 0, G); M.wall(12.6, w, 0, G); opening(M, 2.8, 12.6, .3, 2.9, .5, DARKC); M.wall(2.8, 12.6, 2.9, G)
    for k in range(4): a = 2.8 + k * 2.45; M.face(a, a + 2.45, .3, 2.9, .5, glass("hall%d" % k), GLASS); M.box(a - .05, a + .05, .4, .5, .3, 2.9, FRAME, "btd")
    M.box(6.4, 9.0, -2.2, 0, 2.95, 3.15, DARKC, "b"); [M.box(q, q + .18, -2.1, -1.92, 0, 2.95, ALU, "td") for q in (6.5, 8.72)]; board(M, "big_food", 3.2, 12.2, 3.25, 4.65, -.35, .33); board(M, "big_left", .2, 2.6, 1.0, 3.4, -.12, .1)
    for f in range(4):
        z = G + f * FL
        if f: M.wall(0, w, z, z + .55); M.paint(-.03, w + .03, -.06, 0, z + .02, z + .5, "KRED", "b")
        else: M.wall(0, w, z, z + .55)
        M.wall(0, w, z + .55, z + FL)
        for k in range(8):
            if 2 <= k <= 5 and f in (1, 2): continue
            if rng.random() < .75: a = .5 + k * 1.8; c = rng.choice(["GBLUE", "GBLUE", "BLUE", "GREEN", "KRED"]); M.box(a, a + 1.5, -.03, 0, z + 1.35, z + 2.15, col(c), "b", SIGN); M.face(a + .06, a + 1.44, z + 1.41, z + 2.09, -.035, window(rng.choice([1, 3, 8])))
    M.wall(0, w, H, T); board(M, "big_poster", 5.0, 10.0, G + FL + .55, G + FL + 5.55, -.35, .33); board(M, "big_top", 1.0, 14.0, H + .15, H + 1.45, -.3, .28); letters(M, "한마음볼링센터", "BH", 8.4, H + .8, 9.4, .95, -.32, .18, "NAVY", "INK"); M.paint(-.05, w + .05, -.1, .3, T, T + .15, "KRED", "bd")
    lathe(M, 12.6, 2.0, T, [(0, .3), (.55, .52), (1.0, .55), (1.5, .33), (1.75, .2), (1.95, .19), (2.15, .3), (2.4, .27), (2.55, .1)], 12, lambda i: "RED" if i in (3, 5) else "WHITE")
    M.at(w, 0, 0, 1); sidewall(M, D, T, n, rng); M.at(0, D, 0, -1); sidewall(M, D, T, n, rng); M.at(); M.box(0, w, 0, D, T, T + .02, ROOF, "dfblr"); M.quad([(w, D, 0), (0, D, 0), (0, D, T), (w, D, T)], [(0, 0), (w / 4, 0), (w / 4, T / 4), (0, T / 4)], WALL); M.box(2, 5.5, 5, 9, T, T + 2.6, None, "d"); M.grime(0, 5, T - 3, T, "long"); M.grime(10, w, T - 3, T, "long"); M.grime(0, w, 0, 1.0, "splash")
    return M.build("SM_Env_BigHall", mats, scene)

def shed(mats, scene):  # 공터 왼쪽의 긴 시장 건물. 오른쪽(+X)이 공터다
    M = Mesh(); L, w = 19.6, 2.6; M.at(w, 0, 0, 1); M.box(0, L, -.08, 0, 0, 1.1, CONC, "bd"); M.wall(0, L, 1.1, 4.8); M.grime(0, L / 2, 0, 1.0, "splash", -.092); M.grime(L / 2, L, 0, 1.0, "splash", -.092); M.grime(0, L / 2, 3.0, 4.8, "long"); M.grime(L / 2, L, 3.0, 4.8, "long")
    for k in range(9):
        a = .5 + k * 2.12; M.box(a - .28, a - .16, -.12, 0, 0, 4.8, STONE, "bd")
        if k in (2, 6): M.paint(a, a + 1.6, -.06, 0, 0, 2.5, "STEEL", "bd"); [M.box(a, a + 1.6, -.086, -.06, q, q + .03, DARKC, "blr") for q in (.5, 1.0, 1.5, 2.0)]
        else:
            M.face(a, a + 1.6, 2.4, 3.9, -.02, col("INK"), SIGN)
            for q in range(6): z = 2.42 + q * .25; M.quad([(a, -.1, z), (a + 1.6, -.1, z), (a + 1.6, -.02, z + .2), (a, -.02, z + .2)], col("LOUV"), SIGN)
    M.at(); P = [(w + .35, 4.7), (w * .8, 5.5), (w * .5, 5.95), (0, 6.2)]
    for i, (p, q) in enumerate(zip(P, P[1:])): M.quad([(p[0], 0, p[1]), (p[0], L, p[1]), (q[0], L, q[1]), (q[0], 0, q[1])], col("GBLUE" if i % 2 else "STEEL"), SIGN)
    M.quad([(w + .35, L, 4.62), (w + .35, 0, 4.62), (w, 0, 4.8), (w, L, 4.8)], swatch(DARKC)); M.box(w + .33, w + .37, 0, L, 4.6, 4.72, ALU, "fb"); M.quad([(0, 0, 0), (w, 0, 0), (w, 0, 4.8), (0, 0, 6.2)], [(0, 0), (.65, 0), (.65, 1.2), (0, 1.5)], WALL); M.quad([(w, L, 0), (0, L, 0), (0, L, 6.2), (w, L, 4.8)], [(0, 0), (.65, 0), (.65, 1.5), (0, 1.2)], WALL); return M.build("SM_Env_MarketHall", mats, scene)

def apartment(mats, scene, name, w, fl, tint):
    M = Mesh(); d = 12.0; x, y, s, _ = J["rects"]["apt"][:4]; H = 0
    def side(L):
        z = 0
        while z < fl:
            m = min(4, fl - z); a = 0
            while a < L - .1: b = min(12.0, L - a); M.face(a, a + b, z * 3, (z + m) * 3, 0, px(x + 1, y + 512 - m * 128 + 1, x + b / 12 * 512 - 1, y + 511, Q), SIGN); a += b
            z += m
    side(w); M.at(w, 0, 0, 1); side(d); M.at(0, d, 0, -1); side(d); M.at(); H = fl * 3; M.paint(-.2, w + .2, -.2, d + .2, H, H + 1.2, tint); M.paint(w * .3, w * .3 + 7, 3, 9, H + 1.2, H + 5, "IVORY", "d"); M.paint(w * .5 - 1.6, w * .5 + 1.6, -.5, 0, 0, H + 3, tint, "bd"); return M.build(name, mats, scene)

def blockwall(M, x0, y0, x1, y1, h, cap=True):  # 양쪽이 보이는 블록 담
    L = math.hypot(x1 - x0, y1 - y0); M.at(x0, y0, (x1 - x0) / L, (y1 - y0) / L); M.wall(0, L, 0, h); M.box(0, L, 0, .15, 0, h, None, "fdt"); M.grime(0, L, 0, min(1.0, h), "splash"); h > 2 and M.grime(0, L, h - 1.0, h, "long"); cap and M.box(-.03, L + .03, -.04, .19, h, h + .07, CONC, "d"); M.at()
def bollard(M, x, y): M.tube(x, y, 0, .8, .045, .045, 6, col("CONE"), SIGN); M.tube(x, y, .5, .62, .05, .05, 6, col("WHITE"), SIGN, False); M.tube(x, y, 0, .05, .12, .1, 6, col("INK"), SIGN)
def cone(M, x, y): M.box(x - .18, x + .18, y - .18, y + .18, 0, .04, col("INK"), "d", SIGN); M.tube(x, y, .04, .34, .13, .08, 8, col("CONE"), SIGN, False); M.tube(x, y, .34, .5, .08, .055, 8, col("WHITE"), SIGN, False); M.tube(x, y, .5, .7, .055, .02, 8, col("CONE"), SIGN)
def stripe(M, x0, y0, x1, y1, w, c, z=.012): L = math.hypot(x1 - x0, y1 - y0); M.at(x0, y0, (x1 - x0) / L, (y1 - y0) / L); M.flat(0, L, -w / 2, w / 2, z, col(c), SIGN); M.at()

def arrow(M, x, y, d):  # 길이 2.6m 바닥 화살표. d가 1이면 안쪽(+y), -1이면 도로 쪽을 가리킨다
    M.at(x, y, d, 0); M.flat(-.15, .15, -1.3, .2, .012, col("WHITE"), SIGN); M.quad([(-.5, .2, .012), (.5, .2, .012), (0, 1.3, .012)], col("WHITE"), SIGN); M.at()

def biglot(mats, scene):  # x -16~2, y 23.7~54
    M = Mesh(); blockwall(M, -15.9, 23.9, -13.2, 23.9, 1.15); blockwall(M, -.9, 23.9, 2, 23.9, 1.15); blockwall(M, 1.85, 54, 1.85, 34, 1.9)
    for k in range(13): x = -12.6 + k * .92; M.flat(x, x + .46, 20.75, 23.3, .012, col("WHITE"), SIGN)
    M.box(-7.8, -6.2, 27.4, 30.2, 0, .16, CONC, "d"); M.box(-7.6, -6.4, 27.8, 29.9, .16, 2.5, ACW, "d"); M.box(-7.8, -6.2, 27.6, 30.1, 2.5, 2.66, ALU)  # 요금소
    for s in (0, 1): M.at(*((-6.4, 27.8, 0, 1) if s else (-7.6, 29.9, 0, -1))); M.face(.35, 1.75, 1.15, 2.2, -.01, window(3)); frame(M, .35, 1.75, 1.15, 2.2, -.008, FRAME, [.5]); M.grime(0, 2.1, .16, 1.0, "splash")
    M.at(); M.face(-7.45, -6.55, 1.15, 2.2, 27.79, window(3)); frame(M, -7.45, -6.55, 1.15, 2.2, 27.795, FRAME, []); board(M, "park2", -7.9, -6.1, 2.7, 3.4, 27.7, .1)
    for s in (-1, 1):
        x = -7 + s * 1.05; M.paint(x - .14, x + .14, 27.0, 27.3, 0, 1.0, "YEL", "d")
        for k in range(7): a, b = sorted((x + s * (.1 + k * .52), x + s * (.62 + k * .52))); M.paint(a, b, 27.1, 27.18, .82, .92, "RED" if k % 2 else "WHITE")
        for k in range(8): bollard(M, -7 + s * (5.6 - k * .22), 24.3 + k * 1.15)
        stripe(M, -7 + s * 5.9, 23.8, -7 + s * 4.2, 33, .12, "YEL")
    for a in range(5): stripe(M, -7 - .9 + a * .18, 24.6 + a * .5, -7 + .9 - a * .18, 24.6 + a * .5, .1, "YEL")
    stripe(M, -7.9, 24.5, -7, 27.2, .12, "YEL"); stripe(M, -6.1, 24.5, -7, 27.2, .12, "YEL"); arrow(M, -9.9, 25.4, -1); arrow(M, -4.1, 25.4, 1)  # 왼쪽은 나가는 길, 오른쪽은 들어가는 길
    for k in range(8): stripe(M, -3.2, 33.7 + k * 2.6, 1.7, 33.7 + k * 2.6, .1, "WHITE")
    for k in range(6): stripe(M, -16, 36.7 + k * 2.6, -11.2, 36.7 + k * 2.6, .1, "WHITE")
    for x, y in ((-12.2, 26.8), (-11.6, 27.9), (-2.1, 32.6)): cone(M, x, y)
    M.box(-.9, 1.2, 22.4, 23.6, 0, .12, CONC, "d"); M.box(-.8, 1.1, 22.45, 23.55, .12, 2.3, ACW, "d"); M.box(-.95, 1.25, 22.25, 23.7, 2.3, 2.42, ALU); M.at(0, 22.45); M.face(-.7, .25, .25, 2.1, -.01, window(3)); frame(M, -.7, .25, .25, 2.1, -.008, FRAME, [.5]); board(M, "shoe2", .42, .92, .45, 1.95, -.05, .04); board(M, "shoe", -.7, 1.0, 2.44, 2.94, -.1, .1); M.at()  # 구두 수선 부스
    M.tube(-13.0, 25.2, 0, 7, .07, .05, 8, swatch(FRAME)); M.box(-13.05, -12.95, 25.2, 26.4, 6.9, 7, FRAME); M.box(-13.2, -12.8, 26.0, 26.8, 6.82, 6.92, FRAME); return M.build("SM_Env_BigLot", mats, scene)

def smalllot(mats, scene):  # x -34~-25, y 23.7~38. 오른쪽으로 뒷길이 이어진다
    M = Mesh(); blockwall(M, -33.9, 38, -28.4, 38, 2.6); blockwall(M, -28.4, 38, -28.4, 56, 2.2); blockwall(M, -24.9, 56, -24.9, 33.8, 2.2); blockwall(M, -33.9, 23.95, -32.4, 23.95, 1.0)
    for k in range(5): stripe(M, -33.8, 25.2 + k * 2.6, -29, 25.2 + k * 2.6, .1, "WHITE")
    for k in range(4): M.paint(-33.3, -33.1, 25.7 + k * 2.6, 27.3 + k * 2.6, 0, .13, "YEL", "d")
    M.tube(-25.5, 24.1, 0, 3.4, .05, .05, 8, swatch(ALU)); M.at(-26.95, 24.0); board(M, "park", 0, 1.5, 2.55, 3.3, -.06, .06); M.face(0, 1.5, 2.55, 3.3, .02, rect("park"), SIGN); M.at()
    for k in range(7): x = -33.6 + k * .85; M.box(x, x + .05, 38.05, 38.1, 2.67, 3.7, FRAME, "d")
    M.box(-33.7, -28.4, 38.05, 38.1, 3.6, 3.66, FRAME); M.box(-33.7, -28.4, 38.05, 38.1, 3.1, 3.15, FRAME)
    M.box(-25.4, -24.95, 26, 27.5, 0, 1.1, ACW, "d"); M.paint(-25.7, -25.0, 30, 31.2, 0, 1.0, "GREEN", "d"); M.paint(-25.75, -24.95, 29.95, 31.25, 1.0, 1.08, "INK"); cone(M, -27.6, 24.4)
    for k in range(6): x = -32.0 + k * .92; M.flat(x, x + .46, 20.75, 23.3, .012, col("WHITE"), SIGN)
    return M.build("SM_Env_SmallLot", mats, scene)

def alley(mats, scene):  # 비스듬한 골목. 왼쪽 벽은 (11, 23.7)에서 (17, 33.7)이고 그 뒤는 AlleyHouse가 잇는다. 오른쪽은 (15.4, 23.7)에서 (21.4, 33.7)
    M = Mesh(); L = math.hypot(6, 10); c, s = 6 / L, 10 / L; blockwall(M, 21.4, 33.7, 23, 36.4, 2.3); M.at(11.0, 23.7, c, s)
    fx.pipe(M, [(1.35, -.05, 1.95), (3.15, -.05, 1.95), (3.15, .02, 1.95)], .024, col("YEL"), SIGN)
    for q in (1.5, 2.1, 2.7): gear.meter(M, q, 1.2, 1.95)  # 계량기
    for k, q in enumerate((4.6, 5.2, 5.75)): fx.pot(M, q + .21, -.33, .2, .34, [RED, DARKC, STONE][k]); fx.plant(M, q + .21, -.33, .28, .27, .42 + k * .14, ["PINK", None, "YEL"][k])
    for i, (q, r) in enumerate(((8.0, .34), (8.62, .28), (8.35, .3))): gear.bin(M, q, -.5 + (q - 8.35) * .9, r * .74, r * 1.72, "Blue" if q < 8.5 else "Cream", -1.9 + i * .7)
    M.at(); return M.build("SM_Env_Alley", mats, scene)

def beam(M, p, q, t, c):  # 두 점을 잇는 각재(x, z로 비스듬해도 된다)
    (x0, y, z0), (x1, _, z1) = p, q; u = col(c); a = t / 2
    if abs(x1 - x0) < abs(z1 - z0) * .2: M.box(min(x0, x1) - a, max(x0, x1) + a, y - a, y + a, min(z0, z1), max(z0, z1), u, "", SIGN); return
    if x0 > x1: x0, z0, x1, z1 = x1, z1, x0, z0
    M.quad([(x0, y - a, z0 - a), (x1, y - a, z1 - a), (x1, y - a, z1 + a), (x0, y - a, z0 + a)], u, SIGN); M.quad([(x1, y + a, z1 - a), (x0, y + a, z0 - a), (x0, y + a, z0 + a), (x1, y + a, z1 + a)], u, SIGN)
    M.quad([(x0, y - a, z0 + a), (x1, y - a, z1 + a), (x1, y + a, z1 + a), (x0, y + a, z0 + a)], u, SIGN); M.quad([(x0, y + a, z0 - a), (x1, y + a, z1 - a), (x1, y - a, z1 - a), (x0, y - a, z0 - a)], u, SIGN)
def deck(M, x0, x1, o, z, c, slab, rail=True):  # 벽에서 o만큼 나온 테라스와 난간
    M.box(x0, x1, -o, 0, z - .14, z, slab, "b"); M.grime(x0, x1, z - 1.3, z - .14, "short")
    if not rail: return
    for h in (.5, 1.0): beam(M, (x0, -o + .04, z + h), (x1, -o + .04, z + h), .045, c)
    n = max(2, round((x1 - x0) / .32))
    for k in range(n + 1): x = x0 + .03 + (x1 - x0 - .06) * k / n; M.box(x - .013, x + .013, -o + .027, -o + .053, z, z + 1.0, col(c), "td", SIGN)
    for x in (x0 + .02, x1 - .02):
        M.box(x - .02, x + .02, -o, 0, z + .97, z + 1.02, col(c), "b", SIGN)
        for k in range(1, 4): M.box(x - .013, x + .013, -o * k / 4 - .013, -o * k / 4 + .013, z, z + .97, col(c), "td", SIGN)
def steps(M, x0, x1, z0, z1, c):  # 벽을 따라 오르는 철제 계단
    n = 13; o = 1.0; beam(M, (x0, -o, z0), (x1, -o, z1), .16, c); beam(M, (x0, -.08, z0), (x1, -.08, z1), .16, c)
    for k in range(n): x = x0 + (x1 - x0) * (k + .5) / n; z = z0 + (z1 - z0) * (k + 1) / n - .012; q = abs(x1 - x0) / n / 2 + .02; M.box(x - q, x + q, -o, -.08, z - .04, z, col("STEEL"), "b", SIGN)
    beam(M, (x0, -o, z0 + 1.0), (x1, -o, z1 + 1.0), .045, c); beam(M, (x0, -o, z0 + .55), (x1, -o, z1 + .55), .03, c)
    for k in range(7): t = k / 6; x = x0 + (x1 - x0) * t; z = z0 + (z1 - z0) * t; M.box(x - .015, x + .015, -o - .015, -o + .015, z, z + 1.0, col(c), "td", SIGN)
def pane(M, x, z, w, h, t, bars, c):  # 창과 방범창
    M.face(x - w, x + w, z, z + h, -.015, window(t)); frame(M, x - w, x + w, z, z + h, -.01, ALU, [.5]); M.box(x - w - .07, x + w + .07, -.11, 0, z - .08, z, CONC, "b"); M.box(x - w - .07, x + w + .07, -.09, 0, z + h, z + h + .07, CONC, "b"); M.grime(x - w, x + w, z - 1.0, z - .08, "short")
    if bars:
        n = max(3, round(w * 2 / .16))
        for k in range(n + 1): q = x - w + w * 2 * k / n; M.box(q - .01, q + .01, -.17, -.15, z + .02, z + h, col(c), "bd", SIGN)
        for q in (z + .06, z + h - .08): M.box(x - w, x + w, -.18, -.145, q, q + .03, col(c), "", SIGN)
FAR_CLOTH = .12; LAUNDRY = json.load(open(HERE + "_laundry.json")); CLOTHES = [("tee1", .74, (0, 2, 3, 4)), ("tee2", .78, (1, 2, 4)), ("kid", .58, (0, 3, 5)), ("long1", .9, (6, 7)), ("pants1", .44, (8, 9)), ("pants2", .44, (9, 8)), ("towel1", .4, (10, 11, 12)), ("towel2", .36, (12, 10, 11)), ("sheet1", 1.0, (13, 14)), ("socks", .3, (15,))]  # 이름, 줄에서 차지하는 폭, 천 무늬 칸
THIN = {}
def thin(name):  # 먼 집에 거는 옷. 천의 면을 FAR_CLOTH만큼만 남긴다
    if name in THIN: return THIN[name]
    F = LAUNDRY[name]["faces"]; V, key = [], {}
    for f in F:
        for p in f:
            k = tuple(round(q, 5) for q in p[:3])
            if k not in key: key[k] = len(V); V.append(p[:3])
    I = [[key[tuple(round(q, 5) for q in p[:3])] for p in f] for f in F]; ok = [k for k, i in enumerate(I) if len(set(i)) == len(i)]
    me = bpy.data.meshes.new("thin"); me.from_pydata(V, [], [I[k] for k in ok]); uv = me.uv_layers.new(); uv.data.foreach_set("uv", [q for k in ok for p in F[k] for q in p[6:8]]); me.shade_smooth()
    ob = bpy.data.objects.new("thin", me); bpy.context.scene.collection.objects.link(ob); d = ob.modifiers.new("d", "DECIMATE"); d.ratio = FAR_CLOTH; d.use_collapse_triangulate = True
    ev = ob.evaluated_get(bpy.context.evaluated_depsgraph_get()); m = ev.to_mesh(); u = m.uv_layers[0].data; N = m.corner_normals
    THIN[name] = [[[*m.vertices[m.loops[l].vertex_index].co, *N[l].vector, *u[l].uv] for l in f.loop_indices] for f in m.polygons]
    ev.to_mesh_clear(); bpy.data.objects.remove(ob); bpy.data.meshes.remove(me); return THIN[name]
def laundry(M, x0, x1, y, z, rng):  # 빨랫줄. 옷과 수건은 build_laundry.py가 만든 것이다
    x = x0 + .1
    while x < x1 - .5: w = rng.uniform(.35, .6); rng.uniform(.45, .85); rng.choice(range(7)); x += w + .08  # 뒤에 오는 창 배치가 바뀌지 않게 예전만큼 난수를 쓴다
    M.box(x0, x1, y - .006, y + .006, z + .002, z + .014, FAN); r = random.Random(round(x0 * 100 + x1 * 37 + z * 1000)); left, seen, row = x1 - x0 - .16, [], []
    while True:
        c = [q for q in CLOTHES if q[1] <= left and q[0] not in seen and not (row and q[0][:3] == row[-1][0][:3])]
        if not c: break
        k = r.choice(c); cell = r.choice([e for e in k[2] if e not in seen and not (e in (1, 7) and {1, 7} & set(seen))] or k[2]); seen += [k[0], cell]; row.append((k[0], k[1], cell)); left -= k[1] + .06
    x = x0 + .08 + left / 2
    for name, w, cell in row:
        a = r.uniform(-.32, .32) if name[:3] in ("tee", "kid", "lon") else 0; q, e = math.cos(a), math.sin(a); cx = x + w / 2; x += w + .06; d = LAUNDRY[name]
        for f in (thin(name) if fx.far else d["faces"]) + d["extra"]: M.quad([(cx + p[0] * q - p[1] * e, y + p[0] * e + p[1] * q, z + .008 + p[2]) for p in f], [((cell % 4 + p[6]) / 4, 1 - (cell // 4 + 1 - p[7]) / 4) if len(p) > 7 else ((3 + (p[6] + .5) / 8) / 4, .0075) for p in f], CLOTH, [(p[3] * q - p[4] * e, p[3] * e + p[4] * q, p[5]) for p in f])
def house(b, mats, scene):  # 간판 없는 뒷골목 집. 앞면(-Y)에 계단, 테라스, 방범창, 환풍기가 붙는다
    M = Mesh(); fx.far = b["n"] == "RoadHouse"; rng = random.Random(b["seed"]); w, fl, D = b["w"], b["fl"], b["d"]; F = 2.9; T = fl * F + .7; c = b["rail"]; cell = 1.55; n = int(w // cell); X = [.55 + (w - .7) * (k + .5) / n for k in range(n)]; used = {(0, 0)}
    M.wall(0, w, 0, T); M.grime(0, w / 2, 0, 1.2, "splash"); M.grime(w / 2, w, 0, 1.2, "splash"); M.grime(0, w / 2, T - 2.4, T, "long"); M.grime(w / 2, w, T - 2.0, T, "long")
    for f in range(1, fl): M.box(-.03, w + .03, -.04, 0, f * F - .1, f * F + .06, CONC, "b")
    if b.get("stair") is not None:  # 계단이 지나가는 칸은 비운다
        a = b["stair"]; L = 3.3; steps(M, a, a + L, 0, F, c); deck(M, a + L, a + L + 1.25, 1.05, F, c, CONC); door(M, a + L + .62, F, b["door"]); used |= {(0, k) for k, x in enumerate(X) if a - .6 < x < a + L + 1.2} | {(1, k) for k, x in enumerate(X) if a + L - .9 < x < a + L + 2.0}
        if fl > 2: steps(M, a + L, a, F, 2 * F, c); deck(M, a - 1.2, a, 1.05, 2 * F, c, CONC); door(M, a - .6, 2 * F, b["door"]); used |= {(1, k) for k, x in enumerate(X) if a - .6 < x < a + L + .6} | {(2, k) for k, x in enumerate(X) if a - 1.9 < x < a + .95}
    for f, x0, x1 in b.get("terrace", ()):
        z = f * F; deck(M, x0, x1, 1.15, z, c, CONC); q = (x0 + x1) / 2; M.face(q - .85, q + .85, z + .05, z + 2.1, -.015, window(1)); frame(M, q - .85, q + .85, z + .02, z + 2.12, -.01, ALU, [.5]); used |= {(f, k) for k, x in enumerate(X) if x0 - .8 < x < x1 + .8}; laundry(M, x0 + .1, x1 - .1, -.75, z + 1.95, rng); [M.box(x, x + .03, -.765, -.735, z, z + 1.98, ALU, "d") for x in (x0 + .06, x1 - .09)]
        for k in range(3): q = x0 + .2 + k * .42; fx.pot(M, q + .15, -.92, .13, .24, [RED, STONE, DARKC][k], z); fx.plant(M, q + .15, -.92, z + .2, .18, .32 + .1 * k, ["YEL", None, "PINK"][k])
    if (0, n - 1) not in used and b.get("duct"): duct(M, X[-1], 1.9, T + .5); used |= {(f, n - 1) for f in range(fl)}
    for f in range(fl):
        for k, x in enumerate(X):
            if (f, k) in used: continue
            r = rng.random(); z = f * F
            if f == 0 and r < .3: door(M, x, 0, rng.choice(["STEEL", "GREEN", "RUST"])) if r < .14 else fan(M, x, 1.9)
            elif r < .7: pane(M, x, z + 1.05, rng.choice([.45, .6, .6]), 1.05, rng.choice([0, 1, 2, 3, 8, 10]), f == 0 or rng.random() < .4, c); rng.random() < .35 and f and aircon(M, x - .42, z + .2)
            elif r < .85: pane(M, x, z + 1.5, .32, .5, 3, False, c)
            elif r < .95: fan(M, x, z + 1.6)
    fx.drain(M, .15, 0, T - .08); fx.gas(M, .38, T - 1.2, [f * F + .45 for f in range(1, fl)]); [gear.meter(M, q, .6) for q in (.55, .95)]
    M.box(-.05, w + .05, -.08, .22, T, T + .1, CONC, "bd"); M.at(w, 0, 0, 1); sidewall(M, D, T, fl, rng); M.box(.02, D, -.05, .2, T, T + .096, CONC, "bd"); M.at(0, D, 0, -1); sidewall(M, D, T, fl, rng); M.box(0, D - .02, -.05, .2, T, T + .096, CONC, "bd"); M.at()
    M.quad([(w, D, 0), (0, D, 0), (0, D, T), (w, D, T)], [(0, 0), (w / 4, 0), (w / 4, T / 4), (0, T / 4)], WALL); M.quad([(0, 0, T), (w, 0, T), (w, D, T), (0, D, T)], swatch(ROOF))
    M.box(w * .52, w * .52 + 3, 2.4, 5.2, T, T + 2.3, None, "d"); M.box(w * .52 - .15, w * .52 + 3.15, 2.2, 5.35, T + 2.3, T + 2.42, CONC); M.face(w * .52 + .4, w * .52 + 1.3, T + 1.0, T + 1.9, 2.385, window(2)); M.box(w * .52 + 1.8, w * .52 + 2.6, 2.34, 2.4, T, T + 2.0, col("STEEL"), "bd", SIGN)  # 옥탑방
    q = w * .24; [M.box(q + u, q + u + .07, 2.0 + v, 2.07 + v, T, T + .9, FRAME, "td") for u in (-.6, .53) for v in (-.6, .53)]; M.tube(q, 2.0, T + .9, T + 2.2, .75, .75, 10, swatch(b["tank"])); M.tube(q, 2.0, T + 2.2, T + 2.42, .75, .1, 10, swatch(b["tank"]), cap=False)
    for h in (.45, .85): beam(M, (.1, .1, T + .1 + h), (w - .1, .1, T + .1 + h), .04, c)
    for k in range(int(w / 1.1) + 1): x = .1 + (w - .2) * k / int(w / 1.1); M.box(x - .02, x + .02, .08, .12, T + .1, T + .97, col(c), "td", SIGN)
    laundry(M, w * .3 + .6, w * .52 - .1, 1.1, T + 1.75, rng); M.box(w * .9, w * .9 + .03, 1.5, 1.53, T, T + 2.6, ALU, "d"); [M.box(w * .9 - .35, w * .9 + .38, 1.505, 1.525, T + h, T + h + .02, ALU) for h in (2.1, 2.3, 2.5)]
    return M.build("SM_Env_" + b["n"], mats, scene)
HOUSES = [dict(n="BackA", w=10, fl=3, d=8, wall="brickC", seed=51, rail="STEEL", door="GREEN", tank=TANKB, stair=2.2, duct=1), dict(n="BackB", w=7, fl=3, d=7, wall="brickB", seed=52, rail="GREEN", door="STEEL", tank=TANKY, terrace=[(1, .5, 3.4), (2, 2.2, 4.9)], duct=1),
          dict(n="BackC", w=9.5, fl=4, d=8, wall="stucco", seed=53, rail="RUST", door="BLUE", tank=TANKB, stair=2.6, terrace=[(3, 5.0, 8.4)]), dict(n="BackD", w=8.2, fl=3, d=7, wall="brickW", seed=54, rail="INK", door="WINE", tank=TANKY, terrace=[(1, 4.4, 7.4)], duct=0),
          dict(n="AlleyHouse", w=11, fl=3, d=4.5, wall="brickC", seed=55, rail="STEEL", door="RUST", tank=TANKY, stair=5.0, duct=0, terrace=[(1, .6, 3.4)]), dict(n="RoadHouse", w=14, fl=4, d=8, wall="stuccoY", seed=56, rail="GREEN", door="GREEN", tank=TANKB, terrace=[(1, 1, 4), (2, 6, 9), (3, 9.5, 12.5)], duct=1)]
def backlane(mats, scene):  # 뒷마당 담 너머 길에 놓인 통과 화분. 바닥은 build_alley.py의 lane이 만든다
    M = Mesh()
    for x, c in ((-6.5, "GREEN"), (7.9, "BLUE")): M.paint(x, x + 1.1, -10.35, -9.75, 0, .95, c, "d"); M.paint(x - .04, x + 1.14, -10.4, -9.7, .95, 1.03, "INK")
    for x, r in ((3.2, .3), (3.75, .24), (9.4, .32)): gear.bin(M, x, -10.1, r * .8, r * 1.8, "Cream" if x < 3.5 else "Blue", x)
    return M.build("SM_Env_BackLane", mats, scene)
def hung(M, y, z):  # 틈 안의 벽걸이 실외기. 왼쪽 벽에 박은 받침에 올리고, 0.7m로 좁은 틈에서도 양쪽 벽에 닿지 않는다
    fx.unit(M, -.24, .18, y, y + .3, z, z + .5, -.03); [(M.box(-.4, .2, y + q, y + q + .03, z - .035, z, DARKC), M.box(-.4, -.37, y + q, y + q + .03, z - .3, z - .035, DARKC, "lt")) for q in (.04, .23)]
def gap(mats, scene, n):  # 건물 사이의 0.8m 틈. 가운데가 원점이고 앞이 -Y다
    M = Mesh(); a = .39; M.flat(-a, a, .02, 9, .006, swatch(DARKC)); M.at(0, 8.6); M.wall(-a, a, 0, 9); M.at()
    for z, y in ((3.4, .7), (4.9, 1.6), (6.6, 1.0)): M.box(-a, a, y, y + .05, z, z + .05, FAN); M.box(-a, a, y + .5, y + .54, z - .3, z - .26, STONE)
    fx.pipe(M, [(-.32, 1.49, 0), (-.32, 1.49, 7), (-.42, 1.49, 7)], .045, swatch(ALU)); [fx.socket(M, (-.32, 1.49, z), (0, 0, 1), .045, swatch(ALU)) for z in (1.6, 4.4)]; fx.pipe(M, [(.34, .92, 0), (.34, .92, 6), (.42, .92, 6)], .02, col("YEL"), SIGN)
    if n == 0:  # 철문
        M.paint(-a, a, .3, .34, .06, 2.01, "GREEN", ""); [M.box(x - .012, x + .012, .28, .3, .06, 2.0, DARKC, "bd") for x in (-.2, 0, .2)]; M.box(.22, .28, .24, .28, .95, 1.1, ALU); [M.box(x - .01, x + .01, .31, .33, 2.0, 2.22, DARKC, "d") for x in (-.33, -.2, -.07, .06, .19, .32)]
        hung(M, 1.9, 2.6); hung(M, 1.9, 4.0)
    if n == 1:  # 실외기와 가스통
        for z in (.08, .78): fx.unit(M, -.36, .26, 1.0, 1.36, z, z + .6, -.05)
        for x in (-.18, .18): fx.lpg(M, x, .6)
        M.box(-a, a, .75, .79, 1.25, 1.29, ALU)
    if n == 2:  # 낮은 담과 화분
        M.box(-a, a, .5, .64, 0, 1.5, None, "d"); M.box(-a, a, .47, .67, 1.5, 1.57, CONC); M.grime(-a, a, 0, 1.2, "splash", .485); hung(M, 1.6, 2.3)
        for x, c, h in ((-.2, RED, .3), (.17, STONE, .42)): fx.pot(M, x, .26, .14, .25, c); fx.plant(M, x, .26, .2, .18, h + .06)
    return M.build("SM_Env_Gap" + "ABC"[n], mats, scene)
def bench(M, x, y, w=1.6):
    [M.box(x, x + w, y + k * .15, y + k * .15 + .12, .42, .47, BROWN) for k in range(3)]; [M.box(x, x + w, y + .45, y + .49, .6 + k * .16, .72 + k * .16, BROWN) for k in range(2)]
    for q in (x + .15, x + w - .21): M.box(q, q + .06, y + .02, y + .44, 0, .42, FRAME, "d"); M.box(q, q + .06, y + .44, y + .5, 0, .9, FRAME, "d")
def planter(M, x, y, w=1.1, c=STONE):
    n = max(1, round(w / .3)); M.box(x + .02, x + w - .02, y + .02, y + .4, 0, .34, c, "dt"); M.box(x, x + w, y, y + .42, .34, .42, c, "t"); M.flat(x + .035, x + w - .035, y + .035, y + .385, .4, swatch(BROWN))
    for a, b, e, f in ((x, x + w, y, y + .035), (x, x + w, y + .385, y + .42), (x, x + .035, y + .035, y + .385), (x + w - .035, x + w, y + .035, y + .385)): M.flat(a, b, e, f, .42, swatch(c))
    for k in range(n): fx.plant(M, x + w * (k + .5) / n, y + .21, .36, .23, .34 + .12 * (k % 2), ["PINK", "YEL", "RED"][(k + int(x)) % 3])
def bike(M, x, y, dx, dy, c):  # 앞이 dx, dy 쪽이다
    M.at(x, y, dx, dy)
    for q in (0, 1.02):
        P = [(math.cos(k * math.pi / 6), math.sin(k * math.pi / 6)) for k in range(12)]
        for a, b in zip(P, P[1:] + P[:1]):
            r = [(q + .32 * a[0], 0, .33 + .32 * a[1]), (q + .32 * b[0], 0, .33 + .32 * b[1]), (q + .27 * b[0], 0, .33 + .27 * b[1]), (q + .27 * a[0], 0, .33 + .27 * a[1])]; M.quad([(u, -.02, v) for u, _, v in r[::-1]], swatch(FAN)); M.quad([(u, .02, v) for u, _, v in r], swatch(FAN)); M.quad([(r[0][0], -.02, r[0][2]), (r[1][0], -.02, r[1][2]), (r[1][0], .02, r[1][2]), (r[0][0], .02, r[0][2])][::-1], swatch(FAN))
    for p, q in (((0, .33), (.42, .33)), ((.42, .33), (.3, .82)), ((0, .33), (.33, .7)), ((.33, .7), (.86, .74)), ((.42, .33), (.86, .7)), ((1.02, .33), (.84, .95))): beam(M, (p[0], 0, p[1]), (q[0], 0, q[1]), .035, c)
    M.box(.17, .43, -.07, .07, .82, .88, FAN); M.box(.8, .86, -.27, .27, .95, .98, ALU); M.box(.95, 1.25, -.17, .17, .72, .95, STONE); M.at()
def fill(mats, scene):  # 길 건너 인도와 골목 입구를 채우는 물건. 좌표는 유니티 (x, z)다
    M = Mesh(); bench(M, 7.7, 20.75); planter(M, 11.35, 20.7, .5, CONC); planter(M, 16.4, 20.7, 1.3); planter(M, 5.95, 20.85, .4, CONC)
    M.box(-14.9, -13.7, 20.65, 21.2, .08, 1.35, ACW, "d"); M.box(-14.95, -13.65, 20.6, 21.25, 0, .08, CONC, "d"); M.box(-14.31, -14.29, 20.63, 20.65, .1, 1.33, DARKC, "b"); M.at(-13.7, 21.2, -1, 0)
    for x, k in ((.12, "st0"), (.75, "st3")): M.face(x, x + .36, .55, 1.15, -.012, rect(k), SIGN)  # 배전함에 붙은 전단지
    M.at(15.72, 21.12, -1, 0); gear.transformer(M); M.at(); gear.vending(M, 1.55, 23.05)  # 지상 변압기는 문이 보도 쪽을 본다
    L = math.hypot(6, 10); c, s = 6 / L, 10 / L; M.at(11.0, 23.7, c, s)  # 골목 왼쪽 벽
    for q in (.45, .85): fx.lpg(M, q, -.25)
    M.at(21.4, 33.7, -c, -s)  # 골목 오른쪽 벽. 입구가 11.66이다
    for q, z in ((9.6, 2.3), (7.9, 2.3)): aircon(M, q, z)
    gear.crate(M, 10.42, -.24, 0, "Y", .9, 3); gear.crate(M, 10.44, -.25, .28, "B", .55, 5); gear.crate(M, 9.92, -.26, 0, "Y", .3, 8)
    planter(M, 8.3, -.5, 1.1); bike(M, 21.4 - 7.7 * c + .5 * -s, 33.7 - 7.7 * s + .5 * c, c, s, "BLUE"); return M.build("SM_Env_StreetFill", mats, scene)

def balloons(mats, scene):  # 길가의 풍선 간판. 바람을 넣은 원기둥이고 앞뒤 반 바퀴씩 같은 그림이다. 좌표는 유니티 (x, z)다
    M = Mesh(); n = 24; r = .34
    prof = [(.0, r * .93), (.06, r), (1.94, r), (2.06, r * .95), (2.17, r * .78), (2.24, r * .5), (2.27, .02)]
    for i, b in enumerate(BALLOON):
        x, z, s = b[:3]; M.at(x, z, -s, 0, .16); x0, y0, w, h = J["rects"]["bal%d" % i][:4]; X = lambda u: (x0 + 1 + (w - 2) * u) / Q; Y = lambda v: 1 - (y0 + 1 + (h - 2) * (1 - min(v, 1))) / Q
        for k in range(n):
            u = [(k + e) % (n // 2) + (n // 2 if e and (k + 1) % (n // 2) == 0 else 0) for e in (0, 1)]; a = [math.pi + (k + e) * 2 * math.pi / n for e in (0, 1)]
            for (z0, r0), (z1, r1) in zip(prof, prof[1:]): M.quad([(r0 * math.cos(a[0]), r0 * math.sin(a[0]), z0), (r0 * math.cos(a[1]), r0 * math.sin(a[1]), z0), (r1 * math.cos(a[1]), r1 * math.sin(a[1]), z1), (r1 * math.cos(a[0]), r1 * math.sin(a[0]), z1)], [(X(u[0] * 2 / n), Y(z0 / 2.0)), (X(u[1] * 2 / n), Y(z0 / 2.0)), (X(u[1] * 2 / n), Y(z1 / 2.0)), (X(u[0] * 2 / n), Y(z1 / 2.0))], SIGN)
        M.at(x, z); M.tube(0, 0, 0, .1, .42, .4, 16, swatch(DARKC)); M.tube(0, 0, .1, .17, .3, .3, 16, swatch(FAN)); q = -s * .4; M.box(-.12, .12, min(q, q * 1.5), max(q, q * 1.5), .0, .2, FAN, "d")  # 받침과 송풍기
    M.at(); o = M.build("SM_Env_StreetBalloons", mats, scene); si = [i for i, m in enumerate(o.data.materials) if m == mats[SIGN]][0]
    for p in o.data.polygons: p.use_smooth = p.material_index == si
    return o

def signal(mats, scene):  # 횡단보도 신호등. 기둥 밑이 원점이다. 차 신호는 -X, 보행자 신호는 +Y를 본다. 켜진 불은 따로 만들어 유니티에서 켜고 끈다
    M = Mesh(); out = []
    M.tube(0, 0, 0, .3, .15, .13, 10, swatch(FRAME)); M.tube(0, 0, .3, 5.5, .075, .06, 10, swatch(STONE)); M.box(-.04, .04, 0, 2.0, 5.16, 5.24, STONE, "f"); M.box(-.025, .025, 0, 1.2, 5.42, 5.46, STONE, "f")
    W = [(-.42, "carR", "CarRed"), (0, "carY", "CarYellow"), (.42, "carG", "CarGreen")]  # 운전자가 볼 때 왼쪽부터 빨강, 노랑, 초록
    M.at(-.13, 2.25, 0, -1); gear.carhead(M, [q[0] for q in W], 5.2, [q[1] for q in W])
    M.at(0, .3, -1, 0); gear.walkhead(M, 2.92, "stand"); gear.walkhead(M, 2.52, "walk"); M.box(-.03, .03, .2, .3, 2.4, 2.46, STONE); M.box(-.03, .03, .2, .3, 2.98, 3.04, STONE)
    for s in (1, -1): M.at(-.09 * s, 0, 0, -s); M.face(-.3, .3, 3.5, 4.1, 0, rect("cross"), SIGN)  # 횡단보도 표지판
    M.at(); out.append(M.build("SM_Env_Signal", mats, scene))
    for x, k, n in W: L = Mesh(); L.at(-.13, 2.25, 0, -1); gear.disc(L, x, 5.2, k + "On", -.012, .162); out.append(L.build("SM_Env_Signal" + n, mats, scene))
    for n, k, z in (("WalkRed", "stand", 2.92), ("WalkGreen", "walk", 2.52)): L = Mesh(); L.at(0, .3, -1, 0); gear.walklit(L, z, k); out.append(L.build("SM_Env_Signal" + n, mats, scene))
    return out

L0, R0 = -45.0, 23.0
def curb(M, path, top, bot, ends=(0, 0), w=.2, r=.03, mat=3):  # 연석. path는 보도 쪽 모서리 선이고 차도는 가는 방향의 왼쪽이다. 차도 쪽 윗모서리를 r만큼 둥글리고, 꺾이는 곳은 비스듬히 맞댄다. ends는 양 끝에서 차가 드나드는 경사까지의 길이(0이면 끝 면 없음)
    A = [q * math.pi / 8 for q in range(5)]; P = [(0, top, 0, 1)] + [(w - r + r * math.sin(a), top - r + r * math.cos(a), math.sin(a), math.cos(a)) for a in A] + [(w, bot, 1, 0)]  # 차도 쪽 거리, 높이, 법선
    V = [0]; [V.append(V[-1] + math.hypot(b[0] - a[0], b[1] - a[1])) for a, b in zip(P, P[1:])]
    D = [((b[0] - a[0]) / math.dist(a, b), (b[1] - a[1]) / math.dist(a, b)) for a, b in zip(path, path[1:])]; N = [(-d[1], d[0]) for d in D]; s = 0
    def at(i, o, z): a, b = N[max(i - 1, 0)], N[min(i, len(N) - 1)]; k = o / (1 + a[0] * b[0] + a[1] * b[1]); return (path[i][0] + (a[0] + b[0]) * k, path[i][1] + (a[1] + b[1]) * k, z)
    for i, (d, n) in enumerate(zip(D, N)):
        U = lambda p: (s + (p[0] - path[i][0]) * d[0] + (p[1] - path[i][1]) * d[1]) / 4
        for a, b, va, vb in zip(P, P[1:], V, V[1:]):
            q = [at(i + 1, a[0], a[1]), at(i + 1, b[0], b[1]), at(i, b[0], b[1]), at(i, a[0], a[1])]; no = [(n[0] * c[2], n[1] * c[2], c[3]) for c in (a, b, b, a)]
            M.quad(q, [(U(c), 1 - e / .5) for c, e in zip(q, (va, vb, vb, va))], mat, no)
        s += math.dist(path[i], path[i + 1])
    for i, e in ((0, ends[0]), (len(path) - 1, ends[1])):
        if e: q = [at(i, w - e, top)] + [at(i, c[0], c[1]) for c in P[1:]]; M.quad(q if i == 0 else q[::-1], [(.1 + math.dist(c[:2], q[0][:2]) / 4, .5 + c[2] / .5) for c in (q if i == 0 else q[::-1])], mat)
PITS = [(x, 21.05, -1) for x in (-43, -36, -23, -17, 9.7, 20.4)] + [(x, 12.35, 1) for x in (-40, -31, -22, -13.5, 13.5, 21.5)] + [(-32.3, 40.2, 0), (-29.8, 40.8, 0), (4.3, 35.2, 0), (4.8, 48, 0)]  # 가로수 자리. 끝 값은 길가 연석이 있는 쪽(+1은 +y, 0은 공터라 없음)
def beds():  # 화단 자리(x0, x1, y0, y1, 길가 연석이 있는 쪽). 가로수, 기둥, 신호등, 횡단보도, 가게 앞, 배달 스쿠터가 오르내리는 곳은 비운다
    o = [(a, b, 12.2, 13.0, "B") for a, b in ((-43.6, -41.1), (-38.9, -34.2), (-30.2, -22.9), (-21.2, -18.0), (14.4, 16.3), (17.7, 20.6))] + [(a, b, 20.4, 21.0, "F") for a, b in ((-42, -40.1), (-39, -37), (-35, -33.1), (-25.8, -24), (-22, -20.6), (-19.4, -18), (18.2, 19.5), (21.3, 22.3))]
    for a, b in ((-15, -9.6), (-8, -2.4), (-.8, 5.6), (26.5, 32), (33.4, 39)): o += [(-47.8, -47.2, a, b, "L"), (25.2, 25.8, a, b, "R")]
    for a, b in ((-16, -9), (-7.4, -.6), (1, 8), (23, 30), (31.6, 38.6), (40.2, 48)): o += [(-56, -55.2, a, b, "R"), (33.2, 34, a, b, "L")]
    return o
def hole(p):
    if len(p) > 3: return p[:4]
    x, y, s = p; a, b = (y - .6, y + .6) if not s else sorted((y + s * .65, y - s * .55)); return x - .6, x + .6, a, b
def pit(M, p, top, seed, w=.08, up=.01, c=.012):  # 나무 밑 흙. 나무 방향과 상관없이 길에 맞춰 반듯하다. 길가 연석을 한 면으로 쓰고 나머지 세 면에 얇은 경계석을 두른다
    from mathutils import noise, Vector as V
    x0, x1, y0, y1 = hole(p); tree = len(p) == 3; cx, cy = p[:2]; bot = top - .09; z = top + up; g = random.Random(seed)
    F, B, L, R = (p[2] < 0, p[2] > 0, 0, 0) if tree else [q in p[4] for q in "FBLR"]  # 길가 연석이 있는 쪽. 앞(-y), 뒤(+y), 왼쪽, 오른쪽
    def stone(a, b, n, e0, e1):  # a에서 b까지 안쪽 아랫선. n은 바깥쪽이고 가는 방향의 왼쪽이다
        L = math.dist(a, b); d = ((b[0] - a[0]) / L, (b[1] - a[1]) / L); k = g.randrange(4); P = [(0, bot), (0, z - c), (c, z), (w - c, z), (w, z - c), (w, top - .02)]; v = [0]
        for q, r in zip(P, P[1:]): v.append(v[-1] + math.dist(q, r))
        at = lambda t, q: (a[0] + d[0] * t + n[0] * q[0], a[1] + d[1] * t + n[1] * q[0], q[1]); U = lambda t: (k + .04 + (.92 * t / 1.2 if L < 1.25 else t)) / 4
        for i in range(len(P) - 1):
            q = [at(0, P[i]), at(L, P[i]), at(L, P[i + 1]), at(0, P[i + 1])]; u = [(U(0), v[i] * 2), (U(L), v[i] * 2), (U(L), v[i + 1] * 2), (U(0), v[i + 1] * 2)]; M.quad(q, u, 3)
        for t, e in ((0, e0), (L, e1)):
            if e: q = [at(t, r) for r in P]; u = [(U(0) + r[0] / 4, r[1] * 2) for r in P]; M.quad(q if t else q[::-1], u if t else u[::-1], 3)
    a, b = y0 + (0 if F else w), y1 - (0 if B else w); l, r = x0 + (0 if L else w), x1 - (0 if R else w)
    if not L: stone((l, y0), (l, y1), (-1, 0), 1, 1)
    if not R: stone((r, y1), (r, y0), (1, 0), 1, 1)
    if not F: stone((r, a), (l, a), (0, -1), R, L)
    if not B: stone((l, b), (r, b), (0, 1), L, R)
    for on, x, q in ((L, x0, 0), (R, x1, 1)):
        if on: e = [(x, a, bot), (x, b, bot), (x, b, top), (x, a, top)]; u = [(.02, 0), (.02 + (b - a) / 4, 0), (.02 + (b - a) / 4, .18), (.02, .18)]; M.quad(e[::-1] if q else e, u[::-1] if q else u, 3)
    for on, y, q in ((F, y0, 1), (B, y1, -1)):  # 길가 연석의 안쪽 면
        if on: e = [(l, y, bot), (r, y, bot), (r, y, top), (l, y, top)]; k = .02 + (r - l) / 4.75; u = [(.02, 0), (k, 0), (k, .18), (.02, .18)]; M.quad(e[::-1] if q > 0 else e, u[::-1] if q > 0 else u, 3)
    O = V((g.random() * 50, g.random() * 50, 0)); n, m = (12, 12) if tree else [max(3, round(q / .25)) for q in (r - l, b - a)]  # 흙은 가운데가 살짝 솟고 가장자리가 경계석보다 낮다
    hz = lambda x, y: top - .032 + (.034 * math.exp(-((x - cx) ** 2 + (y - cy) ** 2) / .1) if tree else .05 * min(1, (x - l) / .25, (r - x) / .25, (y - a) / .25, (b - y) / .25)) + .011 * noise.noise(V((x * 5, y * 5, 0)) + O) + .005 * noise.noise(V((x * 14, y * 14, 3)) + O)
    nr = lambda x, y: tuple(V((hz(x - .02, y) - hz(x + .02, y), hz(x, y - .02) - hz(x, y + .02), .04)).normalized())
    X, Y = [l + (r - l) * i / n for i in range(n + 1)], [a + (b - a) * i / m for i in range(m + 1)]
    for i in range(n):
        for j in range(m): q = [(X[i], Y[j]), (X[i + 1], Y[j]), (X[i + 1], Y[j + 1]), (X[i], Y[j + 1])]; M.quad([(u, v, hz(u, v)) for u, v in q], [(u - x0 + O.x, v - y0 + O.y) for u, v in q], 4, [nr(u, v) for u, v in q])
def ground(mats, scene):  # 0 아스팔트, 1 단색, 2 보도블록, 3 연석, 4 흙. 보도블록은 한 줄이 10cm라 끝을 10cm 배수에 맞춘다(어긋나면 얇은 조각이 남아 지글거린다)
    M = Mesh(); M.tail = (3, 4); L, R = L0, R0; RD, OW, OP = -0.15, -0.015, 0.0
    def flat(x0, x1, y0, y1, z, mat, tile=4.0):
        H = [h for h in map(hole, PITS + beds()) if z > RD and h[0] < x1 - .001 and h[1] > x0 + .001 and h[2] < y1 - .001 and h[3] > y0 + .001]  # 가로수 자리는 비운다. 나눈 칸의 꼭짓점이 어긋나면 실금이 보여 격자로 나눈다
        cut = lambda a, b, q: [v for v in sorted({a, b, *q}) if a <= v <= b]; X, Y = cut(x0, x1, [v for h in H for v in h[:2]]), cut(y0, y1, [v for h in H for v in h[2:]])
        for x0, x1 in zip(X, X[1:]):
            for y0, y1 in zip(Y, Y[1:]):
                if x1 - x0 > .001 and y1 - y0 > .001 and not any(h[0] < (x0 + x1) / 2 < h[1] and h[2] < (y0 + y1) / 2 < h[3] for h in H): M.quad([(x0, y0, z), (x1, y0, z), (x1, y1, z), (x0, y1, z)], [(a / tile, b / tile) for a, b in ((x0, y0), (x1, y0), (x1, y1), (x0, y1))], mat)
    def line(x0, x1, y0, y1, sw): M.flat(x0, x1, y0, y1, -.143, swatch(sw))
    cuts = [(-32.5, -26.4), (-13.0, -1.0), (11.4, 15.2)]  # 차가 드나드는 자리
    flat(L - 3, R + 3, 13.2, 20.2, RD, 0); flat(L - 2.8, R + 2.8, 8.1, 13.0, OW, 2, 2); curb(M, [(L - 2.8, -20), (L - 2.8, 13.0), (R + 2.8, 13.0), (R + 2.8, -20)], OW, RD)  # 가게 옆 골목 바닥은 build_alley.py가 만든다
    x = L - 3
    for a, b in cuts + [(R + 3, R + 3)]:
        flat(max(x, L - 2.8), min(a, R + 2.8), 20.4, 23.75, OP, 2, 2); l, r = x < L, a > R; curb(M, ([(R + 2.8, 72)] if r else []) + [(R + 2.8 if r else a, 20.4), (L - 2.8 if l else x, 20.4)] + ([(L - 2.8, 72)] if l else []), OP, RD, (0 if r else .55, 0 if l else .55))
        if b > a: M.quad([(a, 20.2, RD), (b, 20.2, RD), (b, 20.75, OP), (a, 20.75, OP)], [(a / 4, 0), (b / 4, 0), (b / 4, .14), (a / 4, .14)], 0); flat(a, b, 20.75, 23.75, OP, 0)
        x = b
    flat(-37, -24, 23.75, 72, OP, 0); flat(-19, 4, 23.75, 72, OP, 0); flat(4, 25.8, 23.75, 72, OP - .004, 0)
    for a, b in ((23.75, 34.6), (35.8, 72)): M.quad([(4, a, OP - .02), (4, b, OP - .02), (4, b, OP), (4, a, OP)], [(a / 4, 0), (b / 4, 0), (b / 4, .005), (a / 4, .005)], 0)  # 두 바닥의 4mm 턱 사이로 밖이 비치지 않게 막는다. 가로수 자리는 비운다
    X0, X1 = 2.2, 5.6  # 가게 앞 횡단보도
    for a, b in ((L, X0 - 1.4), (X1 + 1.4, R)): line(max(a, L + 3), min(b, R - 3), 16.63, 16.77, YEL); line(max(a, L + .7), min(b, R - .7), 13.5, 13.6, YEL); line(max(a, L + .7), min(b, R - .7), 19.8, 19.9, YEL)
    for k in range(8): line(X0, X1, 13.75 + k * .78, 14.15 + k * .78, WHITE)
    line(X0 - 2.45, X0 - 2.05, 13.6, 16.63, WHITE); line(X1 + 2.05, X1 + 2.45, 16.77, 19.8, WHITE)  # 정지선
    for s, e in ((-1, L), (1, R)):
        X = lambda a, b: (min(e + s * a, e + s * b), max(e + s * a, e + s * b)); flat(*X(3, 10), -20, 72, RD, 0); flat(*X(10.2, 13.55), -20, 72, OP, 2, 2); flat(*X(0, 2.8), -20, 8.1, OW, 2, 2); flat(*X(0, 2.8), 23.75, 72, OP + .004, 2, 2)
        curb(M, [(e + s * 10.2, -20), (e + s * 10.2, 72)] if s > 0 else [(e + s * 10.2, 72), (e + s * 10.2, -20)], OP, RD); line(*X(6.43, 6.57), 24, 72, YEL); line(*X(6.43, 6.57), -20, 9, YEL)
        for k in range(8): line(*X(-.6, 2.4), 13.75 + k * .78, 14.15 + k * .78, WHITE)
    for x, y in ((-20, 15.2),): M.quad([(x + .38 * math.cos(q * math.pi / 5), y + .38 * math.sin(q * math.pi / 5), -.142) for q in range(10)], swatch(DARKC) * 3)  # 멀리 있는 맨홀. 가게 앞 두 개(-9, 14.4와 9, 18.6)는 build_street_extra.py의 네모난 판이다
    for i, p in enumerate(PITS + beds()): x, _, y, _ = hole(p); pit(M, p, OW if y < 14 and L - 3 < x < R + 3 else OP + .004 if y > 23 and abs(x + 11) > 34 and L - 3 < x < R + 3 else OP, i)
    return M.build("SM_Env_StreetGround", mats, scene)

def material(name, img, normal=None, alpha=False, tint=None):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name); nt = m.node_tree; b = next(n for n in nt.nodes if n.type == "BSDF_PRINCIPLED")
    for n in [n for n in nt.nodes if n.type in ("TEX_IMAGE", "NORMAL_MAP", "MIX")]: nt.nodes.remove(n)
    t = nt.nodes.new("ShaderNodeTexImage"); t.image = bpy.data.images.load(ART + img, check_existing=True); t.image.reload(); b.inputs["Roughness"].default_value = .8
    nt.links.new(t.outputs[0], b.inputs["Base Color"]); alpha and nt.links.new(t.outputs[1], b.inputs["Alpha"])
    if normal: n = nt.nodes.new("ShaderNodeTexImage"); n.image = bpy.data.images.load(ART + normal, check_existing=True); n.image.colorspace_settings.is_data = True; q = nt.nodes.new("ShaderNodeNormalMap"); nt.links.new(n.outputs[0], q.inputs["Color"]); nt.links.new(q.outputs[0], b.inputs["Normal"])
    return m
TOWER = dict(n="Tower", w=11, fl=9, d=12, wall="panel", st="glass", k=0, skL=0, skR=0, seed=30, name="배움터타워", shops=[], ups=[("strip", f, 0, "tw%d" % (f - 1)) for f in (3, 5, 7)] + [("blade", 1, 0, "tw_side")], sideR=1, sgR=["tw3", "tw5", "tw7", "tw1"])
VILLA = dict(n="Villa", w=9, fl=3, d=9, wall="brickC", st="punch", k=0, skL=0, skR=0, seed=31, name="", shops=[], ups=[], sideL=1, sideR=1)
def main():
    sc = bpy.data.scenes.get("거리") or bpy.data.scenes.new("거리"); bpy.context.window.scene = sc
    for o in list(sc.collection.objects): me = o.data; bpy.data.objects.remove(o); bpy.data.meshes.remove(me)
    W = {k: material("M_Env_Wall_" + k, "T_Env_%s_BC.png" % v, "T_Env_%s_N.png" % v) for k, v in dict(brickW="Brick", brickB="Brick", brickC="Brick", tile="Tile", panel="Panel", stucco="Stucco", stuccoY="Stucco", corr="Corrugated").items()}
    com = [material("M_Env_StreetAtlas", "T_Env_StreetAtlas_BC.png"), material("M_Env_StreetSign", "T_Env_StreetSign_BC.png"), material("M_Env_Grime", "T_Env_Grime_BC.png", alpha=True), material("M_Env_StreetGlass", "T_Env_StreetGlass_BC.png"), material("M_Env_Leaf", "T_Env_Leaf_BC.png", alpha=True), material("M_Env_Laundry", "T_Env_Laundry_BC.png"), material("M_Env_StreetGear", "T_Env_StreetGear_BC.png")]; out = []; mt = lambda w: [W[w]] + com
    STAND.clear()
    for b in B + [TOWER, VILLA]: out.append(building(b, mt(b["wall"]), sc))
    out += [house(b, mt(b["wall"]), sc) for b in HOUSES] + [backlane(mt("stucco"), sc), fill(mt("stucco"), sc), balloons(mt("stucco"), sc)] + signal(mt("stucco"), sc) + [gap(mt(w), sc, i) for i, w in enumerate(("brickB", "stucco", "brickC"))]
    out += [bowling(mt("tile"), sc), shed(mt("corr"), sc), biglot(mt("stucco"), sc), smalllot(mt("stucco"), sc), alley(mt("stucco"), sc), apartment(mt("tile"), sc, "SM_Env_AptA", 36, 18, "LOUV"), apartment(mt("tile"), sc, "SM_Env_AptB", 24, 22, "GREY"), ground([material("M_Env_Asphalt", "T_Env_Asphalt_BC.png"), com[0], material("M_Env_Paver", "T_Env_Paver_BC.png"), material("M_Env_Curb", "T_Env_Curb_BC.png"), material("M_Env_Soil", "T_Env_Soil_BC.png", "T_Env_Soil_N.png")], sc)]
    return sc, out
