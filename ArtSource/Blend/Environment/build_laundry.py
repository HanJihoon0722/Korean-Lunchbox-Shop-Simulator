# 거리의 집에 널린 빨래를 만드는 블렌더 스크립트. 앞판과 뒤판을 꿰맨 옷본을 천 물리로 늘어뜨려 주름을 얻고, _laundry.json에 모아 build_street.py가 줄에 건다
# 원점은 빨랫줄 가운데, x는 줄 방향, -y가 앞이다. 옷은 옷걸이가 어깨선 전체를 받쳐서 어깨가 꺼지지 않는다
import bpy, bmesh, json, math, random
from mathutils import Vector as V, noise
from mathutils.geometry import delaunay_2d_cdt
HERE = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/ArtSource/Blend/Environment/"; HOOK = .085  # 줄에서 목 옆점까지
BOX = dict(tee=(-.42, .42, -.7, .02), long=(-.62, .62, -.72, .02), pants=(-.26, .26, -1.0, .02), towel=(-.2, .2, -.42, .36), sheet=(-.5, .5, -.75, .62), sock=(-.14, .14, -.27, .02))

def path(pts, step):
    out = []
    for a, b in zip(pts, pts[1:]): n = max(1, round(math.dist(a, b) / step)); out += [(a[0] + (b[0] - a[0]) * i / n, a[1] + (b[1] - a[1]) * i / n) for i in range(n)]
    return out + [tuple(pts[-1])]
def arc(x0, x1, y, d, n): return [(x0 + (x1 - x0) * i / n, y - d * math.sin(math.pi * i / n) ** .8) for i in range(n + 1)]
def segdist(p, a, b): a, b, p = V(a), V(b), V(p); t = max(0, min(1, (p - a).dot(b - a) / max(1e-9, (b - a).length_squared))); return (p - a - (b - a) * t).length

def panels(outlines, seams, step, puff, seed):
    """앞판과 뒤판. outlines는 판마다의 둘레, seams는 꿰맨 선이다. 꿰맨 선에서 멀수록 앞뒤로 부푼다"""
    bm = bmesh.new(); uv = bm.loops.layers.uv.new("uv"); rng = random.Random(seed)
    for side, loop in zip((-1, 1), outlines):
        xs, ys = [p[0] for p in loop], [p[1] for p in loop]; pts = [V(p) for p in loop]; n = len(pts); y = min(ys); row = 0
        while y < max(ys):
            x = min(xs) + (row % 2) * step / 2
            while x < max(xs):
                q = (x + rng.uniform(-.12, .12) * step, y + rng.uniform(-.12, .12) * step)
                if min(segdist(q, loop[i], loop[(i + 1) % n]) for i in range(n)) > step * .55: pts.append(V(q))
                x += step
            y += step * .87; row += 1
        vs, _, fs, *_ = delaunay_2d_cdt(pts, [], [list(range(n))], 1, 1e-6); bv = []
        for p in vs:
            d = min((segdist(p, a, b) for a, b in seams), default=.1); k = puff * (1 - math.exp(-d / .05)); w = noise.noise(V((p.x * 11 + seed * 3, p.y * 2.2, side * 5))) * .03 * min(1, d / .07); bv.append(bm.verts.new((p.x, side * k + w, p.y)))
        for f in fs:
            g = bm.faces.new([bv[i] for i in f]); g.normal_update()
            if g.normal.y * side < 0: g.normal_flip()
            for l in g.loops: l[uv].uv = (l.vert.co.x, l.vert.co.z)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.0008); return bm

def drape(bm, pinned, frames=70, mass=.18, bend=.12, slack=.05, self_=True):
    """천 물리. pinned(점)이 참인 점은 그 자리에 고정한다"""
    sc = bpy.context.scene; me = bpy.data.meshes.new("SM_Env_laundry_tmp"); bm.to_mesh(me); bm.free(); ob = bpy.data.objects.new(me.name, me); sc.collection.objects.link(ob)
    g = ob.vertex_groups.new(name="pin"); g.add([v.index for v in me.vertices if pinned(v.co)], 1, "REPLACE"); m = ob.modifiers.new("cloth", "CLOTH"); s = m.settings; s.quality = 8; s.mass = mass; s.tension_stiffness = s.compression_stiffness = 22; s.shear_stiffness = 8; s.bending_stiffness = bend; s.tension_damping = s.compression_damping = 8; s.air_damping = 2.2; s.vertex_group_mass = "pin"; s.shrink_min = -slack  # 천을 조금 키워 남는 만큼 주름이 진다
    m.collision_settings.use_collision = False; m.collision_settings.use_self_collision = self_; m.collision_settings.self_distance_min = .004; m.collision_settings.collision_quality = 3; m.point_cache.frame_start, m.point_cache.frame_end = 1, frames; s.effector_weights.gravity = 1
    for f in range(1, frames + 1): sc.frame_set(f)
    ev = ob.evaluated_get(bpy.context.evaluated_depsgraph_get()); out = bmesh.new(); out.from_mesh(ev.data); sc.frame_set(1); bpy.data.objects.remove(ob); bpy.data.meshes.remove(me); return out

def finish(bm, kind, extra=(), top=0.0):
    """부드럽게 다듬어 점, 면, 법선, 무늬 자리로 낸다. extra는 옷걸이와 집게다"""
    bmesh.ops.smooth_vert(bm, verts=[v for v in bm.verts if not v.is_boundary], factor=.2, use_axis_x=True, use_axis_y=True, use_axis_z=True)
    me = bpy.data.meshes.new("SM_Env_laundry_tmp"); bm.to_mesh(me); bm.free(); ob = bpy.data.objects.new(me.name, me); bpy.context.scene.collection.objects.link(ob)
    ev = ob.evaluated_get(bpy.context.evaluated_depsgraph_get()); em = ev.data; x0, x1, y0, y1 = BOX[kind]; uvs = em.uv_layers[0].data; F = []
    for p in em.polygons: F.append([[round(q, 4) for q in (*(em.vertices[em.loops[i].vertex_index].co + V((0, 0, top))), *em.vertices[em.loops[i].vertex_index].normal, (uvs[i].uv.x - x0) / (x1 - x0), (uvs[i].uv.y - y0) / (y1 - y0))] for i in p.loop_indices])
    bpy.data.objects.remove(ob); bpy.data.meshes.remove(me); return dict(kind=kind, faces=F, extra=[x for e in extra for x in e])

def tube(pts, r, c, n=5):
    """철사. c는 색 번호다"""
    P = [V(p) for p in pts]; rs = []; F = []; ref = V((0, 1, 0))
    for i, p in enumerate(P): t = (P[min(i + 1, len(P) - 1)] - P[max(i - 1, 0)]).normalized(); a = t.cross(ref if abs(t.dot(ref)) < .95 else V((1, 0, 0))).normalized(); b = t.cross(a); rs.append([(p + a * (math.cos(k / n * 6.2832) * r) + b * (math.sin(k / n * 6.2832) * r), a * math.cos(k / n * 6.2832) + b * math.sin(k / n * 6.2832)) for k in range(n)])
    for A, B_ in zip(rs, rs[1:]):
        for k in range(n):
            q = [A[k], A[(k + 1) % n], B_[(k + 1) % n], B_[k]]; nn = (q[1][0] - q[0][0]).cross(q[3][0] - q[0][0]); q = q[::-1] if nn.dot(q[0][1]) < 0 else q; F.append([[round(e, 4) for e in (*v, *m)] + [c] for v, m in q])
    return F
def peg(x, c, tilt=0, z=.012, h=.062):
    """빨래집게. 두 짝이 아래로 벌어져 줄과 천을 문다"""
    F = []
    for s in (-1, 1):
        a = [(-.006, s * .002, z), (.006, s * .002, z), (.006, s * .013, z), (-.006, s * .013, z)]; b = [(-.006, s * .004, z - h), (.006, s * .004, z - h), (.006, s * .011, z - h), (-.006, s * .011, z - h)]; T = [V((x + p[0] + tilt * (p[2] - z), p[1], p[2])) for p in a + b]; mid = sum(T, V()) / 8
        for f in ((0, 1, 2, 3), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)): q = [T[i] for i in f]; nn = (q[1] - q[0]).cross(q[2] - q[0]).normalized(); fl = nn.dot(sum(q, V()) / 4 - mid) < 0; nn = -nn if fl else nn; F.append([[round(e, 4) for e in (*v, *nn)] + [c] for v in (q[::-1] if fl else q)])
    return F
def hanger(nx):
    """세탁소 철사 옷걸이. 옷 속에 든 부분은 보이지 않아 목으로 보이는 데까지만 만든다"""
    z = -HOOK; return [tube([(-nx - .004, 0, z - .012), (0, 0, z + .014), (nx + .004, 0, z - .012)], .0028, 4), tube([(0, 0, z + .012), (0, 0, -.03), (.012, 0, -.018), (.017, 0, -.002), (.01, 0, .012), (-.004, 0, .013), (-.013, 0, .004)], .0028, 4)]

def shirt(kind, seed, w=.24, L=.66, sl=.2, ang=33, op=.155, step=.033):
    """티셔츠. 어깨선(목 옆점에서 어깨 끝까지)은 완만한 곧은 선이고 옷걸이가 그 전체를 잡는다"""
    nx, tx, ty = .085, w - .015, -.05; c, s = math.cos(math.radians(ang)), math.sin(math.radians(ang)); o = (tx + sl * c, ty - sl * s); i = (o[0] - op * s, o[1] - op * c); arm = (w, -.235); hem = (w + .012, -L); st = step
    right = path([(nx, 0), (tx, ty), o], st); cuff = path([o, i], st); under = path([i, arm, (w - .004, -.42), hem], st); bottom = path([hem, (-hem[0], -L)], st); mir = lambda P: [(-x, y) for x, y in P][::-1]; body = right[:-1] + cuff[:-1] + under[:-1] + bottom[:-1] + mir(under)[:-1] + mir(cuff)[:-1] + mir(right)
    loops = [body + arc(-nx, nx, 0, d, 10)[1:-1] for d in (.085, .022)]; seams = [q for P in (right, under) for a, b in zip(P, P[1:]) for q in ((a, b), ((-a[0], a[1]), (-b[0], b[1])))]
    bm = panels(loops, seams, st, .032, seed); on = lambda p: abs(p.y) < .002 and nx - .003 < abs(p.x) < tx + .004 and abs(p.z - ty * (abs(p.x) - nx) / (tx - nx)) < .003
    return finish(drape(bm, on), kind, hanger(nx), -HOOK)
def pants(seed, step=.036):
    W, L = .195, .95; outer = path([(W, 0), (W + .014, -.24), (W - .002, -L)], step); hem = path([(W - .002, -L), (.05, -L)], step); inner = path([(.05, -L), (0, -.31)], step); mir = lambda P: [(-x, y) for x, y in P][::-1]; loop = path([(-W, 0), (W, 0)], step)[:-1] + outer[:-1] + hem[:-1] + inner[:-1] + mir(inner)[:-1] + mir(hem)[:-1] + mir(outer)[:-1]
    seams = [q for P in (outer, inner) for a, b in zip(P, P[1:]) for q in ((a, b), ((-a[0], a[1]), (-b[0], b[1])))]; bm = panels([loop, loop], seams, step, .03, seed)
    for v in bm.verts:
        if v.co.z > -.05: v.co.y *= .35 + .65 * min(1, -v.co.z / .05)
    return finish(drape(bm, lambda p: p.z > -.002, bend=.3, slack=.018), "pants", [peg(-.15, 0, .06), peg(.15, 0, -.05)], -.012)
def hung(kind, seed, w, front, back, pins, wave, step, peg_c, bend=.15):
    """줄에 걸쳐 접은 수건과 이불. 줄 위를 넘어가는 한 장이다. 위쪽을 살짝 모아 집어서 세로 주름이 진다"""
    bm = bmesh.new(); uv = bm.loops.layers.uv.new("uv"); nx = round(w / step); G = []; r = .0075; k = r * 1.5708; run = lambda e: [k + (e - k) * (i + 1) / max(1, round((e - k) / step)) for i in range(max(1, round((e - k) / step)))]; S_ = [-q for q in run(front)][::-1] + [-k, -k / 2, 0, k / 2, k] + run(back); ny = len(S_) - 1
    for j in range(ny + 1):
        s = S_[j]; row = []
        for i in range(nx + 1):
            x = -w / 2 + w * i / nx; n = noise.noise(V((x * 7 + seed, s * .8, seed * 2.1))) * wave + math.sin(x * 38 + seed) * wave * .5; q = min(1, abs(s) / .12)
            n *= min(1, max(0, abs(s) - k) / .1); y, z = (r * math.sin(s / r), r * math.cos(s / r)) if abs(s) <= k + 1e-6 else (math.copysign(r + .014 * q, s), -abs(s) + r * 1.5708); row.append(bm.verts.new((x * (.93 + .05 * q), y + n * q, z)))
        G.append(row)
    for j in range(ny):
        for i in range(nx):
            f = bm.faces.new((G[j][i], G[j][i + 1], G[j + 1][i + 1], G[j + 1][i]))
            for l, (a, b) in zip(f.loops, ((i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1))): l[uv].uv = (-w / 2 + w * a / nx, S_[b])
    x0, x1, y0, y1 = BOX[kind]
    return finish(drape(bm, lambda p: p.z > -.012, bend=bend, mass=.25), kind, [peg(p, peg_c, random.Random(seed + p).uniform(-.1, .1), .02) for p in pins])
def sock(seed):
    out = None; F = []
    for k, cx in enumerate((-.06, .055)):
        s = 1; P = [(-.036, 0), (.036, 0), (.034, -.13), (.05, -.165), (.09, -.19), (.098, -.215), (.08, -.238), (.03, -.238), (-.015, -.222), (-.034, -.18)]; loop = path(P + [P[0]], .018)[:-1]; seams = [(a, b) for a, b in zip(P[1:], P[2:] + P[:1])]
        bm = panels([loop, loop], seams, .018, .012, seed + k); d = finish(drape(bm, lambda p: p.z > -.002, frames=30, bend=1.2, slack=.01, self_=False), "sock", [peg(0, 1 + k)], -.012)
        a = .5 * k
        for key in ("faces", "extra"):
            for f in d[key]:
                for v in f: x, y = v[0], v[1]; v[0], v[1] = round(cx + x * math.cos(a) - y * math.sin(a), 4), round(x * math.sin(a) + y * math.cos(a), 4); nx, ny = v[3], v[4]; v[3], v[4] = nx * math.cos(a) - ny * math.sin(a), nx * math.sin(a) + ny * math.cos(a)
        out = d if out is None else dict(kind="sock", faces=out["faces"] + d["faces"], extra=out["extra"] + d["extra"])
    return out

ITEMS = dict(tee1=lambda: shirt("tee", 1), tee2=lambda: shirt("tee", 5, w=.255, L=.68, sl=.21), kid=lambda: shirt("tee", 9, w=.2, L=.5, sl=.15, op=.13, step=.028), long1=lambda: shirt("long", 3, sl=.5, ang=58, op=.12), pants1=lambda: pants(2), pants2=lambda: pants(8),
             towel1=lambda: hung("towel", 2, .38, .4, .33, (-.13, .14), .022, .034, 1), towel2=lambda: hung("towel", 6, .34, .36, .3, (-.1, .12), .026, .034, 2), sheet1=lambda: hung("sheet", 4, .96, .72, .58, (-.38, -.02, .36), .034, .045, 3), socks=lambda: sock(3))
def main(only=None):
    sc = bpy.data.scenes.get("LaundryWork") or bpy.data.scenes.new("LaundryWork"); old = bpy.context.window.scene; bpy.context.window.scene = sc; sc.gravity = (0, 0, -9.81); sc.frame_end = 100
    try:
        try: D = json.load(open(HERE + "_laundry.json"))
        except OSError: D = {}
        for k, f in ITEMS.items():
            if only is None or k in only: D[k] = f(); print(k, sum(len(q) - 2 for q in D[k]["faces"] + D[k]["extra"]))
        json.dump(D, open(HERE + "_laundry.json", "w"), separators=(",", ":"))
    finally: bpy.context.window.scene = old; bpy.data.scenes.remove(sc)
