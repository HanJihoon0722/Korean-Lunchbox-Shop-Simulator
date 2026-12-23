# 가게 앞 거리의 상가 건물 7채와 도로, 보도를 만드는 블렌더 스크립트. 건물 앞은 -Y, 왼쪽 아래 앞 모서리가 원점이다
import bpy, itertools, random, math
ART = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/Assets/05. Art/Models/Environment/"
A = 2048.0

def px(x0, y0, x1, y1):  # 텍스처 픽셀 상자를 UV (왼아래, 오아래, 오위, 왼위)로
    return [(x0 / A, 1 - y1 / A), (x1 / A, 1 - y1 / A), (x1 / A, 1 - y0 / A), (x0 / A, 1 - y0 / A)]
def sign(i): return px(i % 4 * 512 + 2, i // 4 * 128 + 2, i % 4 * 512 + 510, i // 4 * 128 + 126)
def blade(i): return px(i * 128 + 2, 770, i * 128 + 126, 1022)
def store(i): return px(i % 4 * 512 + 3, 1027 + i // 4 * 341, i % 4 * 512 + 509, 1362 + i // 4 * 341)
def window(i): return px(i % 7 * 256 + 3, 1709 + i // 7 * 171, i % 7 * 256 + 253, 1874 + i // 7 * 171)
def swatch(i): x, y = 1792 + i % 4 * 64, 1706 + i // 4 * 64; return px(x + 16, y + 16, x + 48, y + 48)
CONC, DARKC, ALU, FRAME, CREAM, STONE, AW1, AW2, AW3, AW4, ACW, ROOF, TANKY, TANKB, YEL, WHITE, CURB, BROWN, FAN, RED = range(20)

class Mesh:
    def __init__(self): self.v, self.f, self.u, self.m = [], [], [], []
    def quad(self, p, uv, mat=1):
        n = len(self.v); self.v += p; self.f.append(tuple(range(n, n + len(p)))); self.u.append(uv[:len(p)]); self.m.append(mat)
    def wall(self, x0, x1, z0, z1, y, tile=4.0):  # 앞을 보는 벽돌 면
        self.quad([(x0, y, z0), (x1, y, z0), (x1, y, z1), (x0, y, z1)], [(a / tile, b / tile) for a, b in ((x0, z0), (x1, z0), (x1, z1), (x0, z1))], 0)
    def box(self, x0, x1, y0, y1, z0, z1, sw, skip=""):  # sw가 None이면 벽돌
        F = {"f": [(x0, y0, z0), (x1, y0, z0), (x1, y0, z1), (x0, y0, z1)], "b": [(x1, y1, z0), (x0, y1, z0), (x0, y1, z1), (x1, y1, z1)],
             "l": [(x0, y1, z0), (x0, y0, z0), (x0, y0, z1), (x0, y1, z1)], "r": [(x1, y0, z0), (x1, y1, z0), (x1, y1, z1), (x1, y0, z1)],
             "t": [(x0, y0, z1), (x1, y0, z1), (x1, y1, z1), (x0, y1, z1)], "d": [(x0, y1, z0), (x1, y1, z0), (x1, y0, z0), (x0, y0, z0)]}
        for k, p in F.items():
            if k in skip: continue
            if sw is None: self.quad(p, [((a[0] if k in "fbtd" else a[1]) / 4, (a[2] if k not in "td" else a[1]) / 4) for a in p], 0)
            else: self.quad(p, swatch(sw) if isinstance(sw, int) else sw)
    def build(self, name, mats, scene):
        me = bpy.data.meshes.new(name); me.from_pydata(self.v, [], self.f); uv = me.uv_layers.new(name="UVMap")
        uv.data.foreach_set("uv", [c for face in self.u for p in face for c in p])
        for m in mats: me.materials.append(m)
        me.polygons.foreach_set("material_index", self.m); me.update()
        ob = bpy.data.objects.new(name, me); scene.collection.objects.link(ob); return ob

G, FL, PAR, D = 3.8, 3.1, 0.8, 10.0
LETTERS, COUNT = [4, 13, 5, 9, 11, 6], itertools.count()

def opening(M, x0, x1, z0, z1, depth, reveal):  # 창 구멍 안쪽 옆면
    M.quad([(x0, 0, z0), (x0, depth, z0), (x0, depth, z1), (x0, 0, z1)], swatch(reveal))
    M.quad([(x1, depth, z0), (x1, 0, z0), (x1, 0, z1), (x1, depth, z1)], swatch(reveal))
    M.quad([(x0, depth, z1), (x1, depth, z1), (x1, 0, z1), (x0, 0, z1)], swatch(reveal))
    M.quad([(x0, 0, z0), (x1, 0, z0), (x1, depth, z0), (x0, depth, z0)], swatch(reveal))
def frame(M, x0, x1, z0, z1, y, sw, bars, t=0.05):  # 창틀과 세로 살
    M.box(x0, x1, y - 0.05, y, z0, z0 + t, sw, "bd"); M.box(x0, x1, y - 0.05, y, z1 - t, z1, sw, "bt")
    for x in [x0 + t / 2] + [x0 + (x1 - x0) * b for b in bars] + [x1 - t / 2]: M.box(x - t / 2, x + t / 2, y - 0.05, y, z0 + t, z1 - t, sw, "btd")

def shop(M, x0, x1, s, rng):  # 1층 가게 한 칸
    i, kind, aw, extra = s; w = x1 - x0; a, b, top, dep = x0 + 0.2, x1 - 0.2, 2.7, 0.3
    M.box(x0, a, -0.06, 0, 0, top, STONE, "bd"); M.box(b, x1, -0.06, 0, 0, top, STONE, "bd")
    opening(M, a, b, 0.0, top, dep, DARKC)
    fr = ALU if i % 2 else FRAME; M.box(a, b, dep - 0.12, dep, 0, 0.3, DARKC, "bd")
    M.quad([(a, dep, 0.3), (b, dep, 0.3), (b, dep, top), (a, dep, top)], store(kind))
    door = 0.12 if i % 2 else 0.62; dw = 1.0 / (b - a); frame(M, a, b, 0.3, top, dep, fr, [door, door + dw, 0.72 if door < .5 else 0.3], 0.06)
    M.box(a, b, dep - 0.04, dep, 2.18, 2.24, fr, "blr")
    dx = a + (b - a) * door + 0.12; M.box(dx, dx + 0.04, dep - 0.13, dep - 0.09, 0.95, 1.5, ALU)
    M.box(a + (b - a) * door, a + (b - a) * (door + dw), dep - 0.14, dep - 0.12, 0.02, 0.3, fr, "b")
    M.wall(x0, x1, top, G, 0)
    sw = min(w - 0.3, 4.5); h = sw / 4; c = (x0 + x1) / 2; z = G - 0.06 - h
    M.box(c - sw / 2, c + sw / 2, -0.24, 0, z, z + h, FRAME, "bf"); M.quad([(c - sw / 2, -0.24, z), (c + sw / 2, -0.24, z), (c + sw / 2, -0.24, z + h), (c - sw / 2, -0.24, z + h)], sign(i))
    if aw:
        l, r, zt, zb, o, n = c - sw / 2, c + sw / 2, z - 0.02, z - 0.42, -1.0, 9
        for k in range(n):
            p, q = l + (r - l) * k / n, l + (r - l) * (k + 1) / n; u = swatch(aw if k % 2 == 0 else AW4)
            M.quad([(p, o, zb), (q, o, zb), (q, 0, zt), (p, 0, zt)], u); M.quad([(p, o, zb - 0.18), (q, o, zb - 0.18), (q, o, zb), (p, o, zb)], u)
        M.quad([(l, 0, zt - 0.02), (r, 0, zt - 0.02), (r, o + 0.02, zb - 0.02), (l, o + 0.02, zb - 0.02)], swatch(DARKC))
        M.quad([(r, o, zb), (r, 0, zb), (r, 0, zt)], swatch(aw)); M.quad([(l, 0, zb), (l, o, zb), (l, 0, zt)], swatch(aw))
    if extra == 1:  # 앞에 내놓은 매대
        for sx in (a + 0.15, b - 1.55):
            M.box(sx, sx + 1.4, -1.0, -0.35, 0, 0.42, BROWN, "dt"); cx, cy = kind % 4 * 512, 1024 + kind // 4 * 341; u = px(cx + 20, cy + 226, cx + 340, cy + 288)
            M.quad([(sx, -1.0, 0.42), (sx + 1.4, -1.0, 0.42), (sx + 1.4, -0.35, 0.72), (sx, -0.35, 0.72)], u)
            M.quad([(sx + 1.4, -1.0, 0.42), (sx + 1.4, -0.35, 0.42), (sx + 1.4, -0.35, 0.72)], swatch(BROWN)); M.quad([(sx, -0.35, 0.42), (sx, -1.0, 0.42), (sx, -0.35, 0.72)], swatch(BROWN))
            M.quad([(sx + 1.4, -0.35, 0.42), (sx, -0.35, 0.42), (sx, -0.35, 0.72), (sx + 1.4, -0.35, 0.72)], swatch(BROWN))
    if extra == 2:  # 세우는 간판
        sx = b - 0.7; u = blade(rng.randrange(16))
        for y0, y1 in ((-1.35, -1.12), (-0.89, -1.12)):
            p = [(sx, y0, 0.05), (sx + 0.55, y0, 0.05), (sx + 0.55, y1, 1.05), (sx, y1, 1.05)]
            if y0 > y1: p = [p[1], p[0], p[3], p[2]]
            M.quad(p, u)
    if extra == 3:  # 화분
        for sx in (a + 0.1, b - 0.5):
            M.box(sx, sx + 0.4, -0.55, -0.15, 0, 0.4, DARKC, "d"); M.box(sx + 0.04, sx + 0.36, -0.51, -0.19, 0.4, 0.85, AW1, "d")

def tank(M, x, y, z, sw):
    n, r, h = 10, 0.85, 1.7; P = [(x + r * math.cos(k * 2 * math.pi / n), y + r * math.sin(k * 2 * math.pi / n)) for k in range(n)]
    for k in range(n): p, q = P[k], P[(k + 1) % n]; M.quad([(*p, z), (*q, z), (*q, z + h), (*p, z + h)], swatch(sw))
    for k in range(n): p, q = P[k], P[(k + 1) % n]; M.quad([(*p, z + h), (*q, z + h), (x, y, z + h + 0.3)], swatch(sw))

def building(name, w, floors, shops, brick, atlas, scene, seed, bands, wide, fr):
    M = Mesh(); rng = random.Random(seed); n = len(shops); bw = w / n; H = G + (floors - 1) * FL
    for k, s in enumerate(shops): shop(M, k * bw, (k + 1) * bw, s, rng)
    used = []
    for fl in range(floors - 1):
        z = G + fl * FL; z0, z1 = z + 0.95, z + 2.5
        for k in range(n):
            x0, x1 = k * bw, (k + 1) * bw; m = (bw - wide * bw) / 2; a, b = x0 + m, x1 - m
            M.wall(x0, x1, z, z0, 0); M.wall(x0, x1, z1, z + FL, 0); M.wall(x0, a, z0, z1, 0); M.wall(b, x1, z0, z1, 0)
            opening(M, a, b, z0, z1, 0.16, DARKC); pool = [0, 1, 2, 3, 7, 8, 10, 12]
            t = rng.choice([q for q in pool if q not in used[-3:]]); used.append(t)
            if fl == 0 and (k + seed) % 2 == 0: t = LETTERS[next(COUNT) % 6]  # 2층 두 칸에 하나만 글자를 붙인 창
            M.quad([(a, 0.16, z0), (b, 0.16, z0), (b, 0.16, z1), (a, 0.16, z1)], window(t)); frame(M, a, b, z0, z1, 0.16, fr, [0.33, 0.67] if b - a > 2.6 else [0.5])
            M.box(a - 0.08, b + 0.08, -0.08, 0, z0 - 0.09, z0, CONC, "b")
            if rng.random() < 0.4 and fl:  # 실외기
                ax = a + rng.random() * max(0.1, b - a - 0.9); M.box(ax, ax + 0.85, -0.42, -0.1, z0 - 0.82, z0 - 0.2, ACW); cx, cz = ax + 0.3, z0 - 0.51
                M.quad([(cx + 0.23 * math.cos(q * math.pi / 4), -0.425, cz + 0.23 * math.sin(q * math.pi / 4)) for q in range(8)], swatch(FAN) * 2)
                for bx in (ax + 0.08, ax + 0.72): M.box(bx, bx + 0.05, -0.42, 0, z0 - 0.88, z0 - 0.82, DARKC, "b")
        if bands: M.box(-0.03, w + 0.03, -0.07, 0, z - 0.02, z + 0.16, bands, "b")
    M.wall(0, w, H, H + PAR, 0); T = H + PAR
    M.quad([(w, 0, 0), (w, D, 0), (w, D, T), (w, 0, T)], [(p / 4, q / 4) for p, q in ((0, 0), (D, 0), (D, T), (0, T))], 0)
    M.quad([(0, D, 0), (0, 0, 0), (0, 0, T), (0, D, T)], [(p / 4, q / 4) for p, q in ((0, 0), (D, 0), (D, T), (0, T))], 0)
    M.quad([(w, D, 0), (0, D, 0), (0, D, T), (w, D, T)], [(p / 4, q / 4) for p, q in ((0, 0), (w, 0), (w, T), (0, T))], 0)
    for fl in range(floors):  # 뒤쪽 창
        z = (G if fl else 0) + max(0, fl - 1) * FL + 1.2
        for k in range(n): c = (k + 0.5) * bw; M.quad([(c + 0.8, D + 0.02, z), (c - 0.8, D + 0.02, z), (c - 0.8, D + 0.02, z + 1.1), (c + 0.8, D + 0.02, z + 1.1)], window((k + fl) % 2 * 3)); M.box(c - 0.9, c + 0.9, D, D + 0.1, z - 0.08, z, CONC, "f")
    M.box(-0.05, w + 0.05, -0.06, D + 0.05, T, T + 0.1, CONC if bands != STONE else STONE)
    px0 = w * 0.55; M.box(px0, px0 + 3, 4, 7.5, T + 0.1, T + 2.7, None, "d"); M.box(px0 - 0.1, px0 + 3.1, 3.9, 7.6, T + 2.7, T + 2.82, CONC); tank(M, w * 0.28, 4.5, T + 0.1, TANKY if seed % 2 else TANKB)
    M.box(0.1, 0.2, -0.1, 0, 2.7, T - 0.2, ALU, "b")  # 물받이
    for k in range(1, n):
        if (k + seed) % 2 == 0 or n == 2:
            c, zb, i = k * bw, G + 0.5, rng.randrange(16); u = blade(i); M.box(c - 0.08, c + 0.08, -1.0, -0.28, zb, zb + 1.45, FRAME, "lr")
            M.quad([(c + 0.08, -1.0, zb), (c + 0.08, -0.28, zb), (c + 0.08, -0.28, zb + 1.45), (c + 0.08, -1.0, zb + 1.45)], u); M.quad([(c - 0.08, -0.28, zb), (c - 0.08, -1.0, zb), (c - 0.08, -1.0, zb + 1.45), (c - 0.08, -0.28, zb + 1.45)], u)
            for bz in (zb + 0.2, zb + 1.2): M.box(c - 0.03, c + 0.03, -0.28, 0, bz, bz + 0.06, FRAME, "fb")
    return M.build(name, [brick, atlas], scene)

def ground(mats, scene):
    M = Mesh(); L, R = -39.0, 45.0
    def flat(x0, x1, y0, y1, z, mat, tile=4.0): M.quad([(x0, y0, z), (x1, y0, z), (x1, y1, z), (x0, y1, z)], [(a / tile, b / tile) for a, b in ((x0, y0), (x1, y0), (x1, y1), (x0, y1))], mat)
    def line(x0, x1, y0, y1, sw): M.quad([(x0, y0, -0.143), (x1, y0, -0.143), (x1, y1, -0.143), (x0, y1, -0.143)], swatch(sw))
    RD, OW, OP = -0.15, -0.015, 0.0
    flat(L - 3, R + 3, 13.2, 20.2, RD, 0); flat(L - 2.82, R + 2.82, 8.1, 13.02, OW, 2, 2); flat(L - 2.82, R + 2.82, 20.38, 23.75, OP, 2, 2)
    M.box(L - 3, R + 3, 13.02, 13.2, RD, OW, CURB, "fd"); M.box(L - 3, R + 3, 20.2, 20.38, RD, OP, CURB, "bd")
    line(L + 3, R - 3, 16.63, 16.77, YEL); line(L, R, 13.5, 13.6, YEL); line(L, R, 19.8, 19.9, YEL)
    for s, e in ((-1, L), (1, R)):
        X = lambda a, b: (min(e + s * a, e + s * b), max(e + s * a, e + s * b))
        flat(*X(3, 10), -20, 55, RD, 0); flat(*X(10.18, 13.55), -20, 55, OP, 2, 2); flat(*X(0, 2.82), -20, 8.1, OW, 2, 2); flat(*X(0, 2.82), 23.75, 55, OP, 2, 2)
        M.box(*X(10, 10.18), -20, 55, RD, OP, CURB, "d"); M.box(*X(2.82, 3), -20, 13.02, RD, OW, CURB, "db"); M.box(*X(2.82, 3), 20.38, 55, RD, OP, CURB, "df")
        line(*X(6.43, 6.57), 24, 55, YEL); line(*X(6.43, 6.57), -20, 9, YEL)
        for k in range(8): line(*X(-0.6, 2.4), 13.75 + k * 0.78, 14.15 + k * 0.78, WHITE)  # 횡단보도
    return M.build("SM_Env_StreetGround", mats, scene)

def material(name, img, col=(1, 1, 1), emit=None):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; b = next(n for n in nt.nodes if n.type == "BSDF_PRINCIPLED")
    for n in [n for n in nt.nodes if n.type in ("TEX_IMAGE", "MIX")]: nt.nodes.remove(n)
    t = nt.nodes.new("ShaderNodeTexImage"); t.image = bpy.data.images.load(ART + img, check_existing=True); nt.links.new(t.outputs[0], b.inputs["Base Color"]); b.inputs["Roughness"].default_value = 0.8; m.diffuse_color = (*col, 1); return m

def main():
    sc = bpy.data.scenes.get("거리") or bpy.data.scenes.new("거리")
    for o in list(sc.collection.objects): me = o.data; bpy.data.objects.remove(o); bpy.data.meshes.remove(me)
    br, at = material("M_Env_Brick", "T_Env_Brick_BC.png"), material("M_Env_StreetAtlas", "T_Env_StreetAtlas_BC.png")
    # (간판, 유리창 안쪽, 차양, 앞에 내놓은 것)
    spec = [("SM_Env_Shop01", 13, 4, [(6, 3, AW2, 3), (4, 5, 0, 1), (10, 0, 0, 0)], STONE, .62, FRAME), ("SM_Env_Shop02", 9, 5, [(17, 7, 0, 2), (15, 3, AW1, 3)], 0, .56, ALU), ("SM_Env_Shop03", 10, 3, [(2, 6, 0, 0), (16, 2, AW3, 0)], CONC, .5, FRAME),
            ("SM_Env_Shop04", 20, 4, [(19, 0, AW1, 0), (8, 1, AW2, 1), (0, 2, 0, 2), (3, 5, 0, 0)], STONE, .66, ALU), ("SM_Env_Shop05", 12, 5, [(9, 4, AW2, 3), (12, 6, 0, 2), (21, 5, 0, 0)], 0, .56, FRAME), ("SM_Env_Shop06", 11, 3, [(1, 7, AW3, 2), (22, 0, 0, 0)], CONC, .55, ALU), ("SM_Env_Shop07", 9, 4, [(7, 2, 0, 0), (18, 7, 0, 2)], 0, .6, FRAME)]
    x = -39.0; out = []
    for i, (nm, w, fl, sh, bd, wide, fr) in enumerate(spec):
        o = building(nm, w, fl, sh, br, at, sc, i + 3, bd, wide, fr); o.location = (x, 23.7, 0); x += w; out.append(o)
    out.append(ground([material("M_Env_Asphalt", "T_Env_Asphalt_BC.png"), at, material("M_Env_Paver", "T_Env_Paver_BC.png")], sc))
    return sc, out
