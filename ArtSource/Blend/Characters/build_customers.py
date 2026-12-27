# 손님 13명의 체형과 얼굴을 바꾸고 그 몸에 맞는 옷과 소품을 만들어 단계별(LOD) 메시로 내보내는 스크립트. CustomerWork 씬에서 run(출력 폴더)로 돌린다
import bpy, bmesh, math, os
import numpy as np
from mathutils import Matrix, Vector
from mathutils.bvhtree import BVHTree
from mathutils.kdtree import KDTree

SRC = OUT = None
SC = "CustomerWork"
rad = math.radians

def smooth(a, b, x):
    t = np.clip((np.asarray(x, float) - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)

# ---------------- 손님 팩의 몸 조각 ----------------
class Part:
    """유니티에서 꺼낸 몸 조각. 체형과 얼굴 조절값(keys)을 가진다. 좌표는 블렌더(앞 -Y, 위 Z)다"""
    def __init__(self, tag):
        b = open(SRC + tag + ".bin", "rb").read(); n = np.frombuffer(b, "<i4", 1)[0]; a = np.frombuffer(b, "<f4", n * 16, 4).reshape(n, 16)
        txt = open(SRC + tag + ".txt", encoding="utf-8").read().split("\n"); self.bones = txt[0].strip().split(",")
        self.co = self.space(a[:, 0:3]); self.no = self.space(a[:, 3:6]); self.uv = a[:, 6:8].astype(float)
        self.w = np.zeros((n, len(BONES))); idx = [BONES.index(x) for x in self.bones]
        for k in range(4): np.add.at(self.w, (np.arange(n), [idx[int(i)] for i in a[:, 8 + k]]), a[:, 12 + k])
        self.w /= self.w.sum(1, keepdims=True)
        o = 4 + n * 64; subs = np.frombuffer(b, "<i4", 1, o)[0]; o += 4; self.tris, self.mi = [], []
        for s in range(subs):
            c = np.frombuffer(b, "<i4", 1, o)[0]; o += 4; t = np.frombuffer(b, "<i4", c, o).reshape(-1, 3); o += c * 4; self.tris.append(t); self.mi += [s] * len(t)
        self.tris = np.concatenate(self.tris)[:, ::-1]; self.mi = np.array(self.mi)
        d = np.frombuffer(open(SRC + tag + ".key", "rb").read(), "<f4").reshape(-1, n, 3); self.keys = {l.split(",")[0]: self.space(d[i]) for i, l in enumerate(x for x in txt[1:] if x.strip())}
        _, first, inv = np.unique(np.round(self.co, 5), axis=0, return_index=True, return_inverse=True); self.first, self.inv = first, inv.ravel()
    @staticmethod
    def space(a): return np.stack([-a[:, 0], -a[:, 2], a[:, 1]], 1).astype(float)
    def shaped(self, keys):
        c = self.co.copy()
        for k, v in keys.items():
            if k in self.keys: c += self.keys[k] * v
        return c
    def bm(self, keys):  # 붙은 점을 합친 bmesh
        c = self.shaped(keys)[self.first]; bm = bmesh.new(); vs = [bm.verts.new(p) for p in c]
        for t in self.inv[self.tris]:
            if len(set(t)) == 3:
                try: bm.faces.new([vs[i] for i in t])
                except ValueError: pass
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.normal_update(); return bm
    def normals(self, c):
        p = c[self.first]; t = self.inv[self.tris]; f = np.cross(p[t[:, 1]] - p[t[:, 0]], p[t[:, 2]] - p[t[:, 0]]); n = np.zeros_like(p)
        for k in range(3): np.add.at(n, t[:, k], f)
        return (n / np.maximum(np.linalg.norm(n, axis=1, keepdims=True), 1e-12))[self.inv]

BONES = []
# ---------------- 팔 ----------------
# 팔은 팔꿈치에서 앞으로 굽어 있다. 어깨(.184)에서 팔 중심선을 따라 잰 길이(arc)로 소매 자리를 정한다. 팔꿈치 .474, 손목 .756
SH, EL, HA = Vector((.184, .018, 1.493)), Vector((.459, .006, 1.402)), Vector((.643, -.202, 1.351)); U1, U2 = (EL - SH).normalized(), (HA - EL).normalized(); AE = .184 + (EL - SH).length
def arc(p):
    x = abs(p[0])
    if x < .2 or p[2] < 1.26: return x
    q = Vector((x, p[1], p[2])); k = float(smooth(-.05, .05, (q - EL).dot((U1 + U2).normalized()))); return (AE + (q - EL).dot(U2)) * k + (.184 + (q - SH).dot(U1)) * (1 - k)
def armpt(a, side=1): q = SH + U1 * (a - .184) if a < AE else EL + U2 * (a - AE); return Vector((q.x * side, q.y, q.z))
def cutsleeve(bm, a):
    for s in (1, -1):
        g = [v for v in bm.verts if v.co.x * s > .22 and v.co.z > 1.2]; k = set(g); u = U1 if a < AE else U2; bmesh.ops.bisect_plane(bm, geom=g + [e for e in bm.edges if all(v in k for v in e.verts)] + [f for f in bm.faces if all(v in k for v in f.verts)], plane_co=armpt(a, s), plane_no=(u.x * s, u.y, u.z), clear_outer=True)
# ---------------- 옷 조각 다루기 ----------------
def tmp(bm):
    me = bpy.data.meshes.new("cw"); bm.to_mesh(me); bm.free(); ob = bpy.data.objects.new("cw", me); bpy.data.scenes[SC].collection.objects.link(ob); return ob
def baked(ob):
    bpy.data.scenes[SC].view_layers[0].update(); dg = bpy.context.evaluated_depsgraph_get(); ev = ob.evaluated_get(dg); me = ev.to_mesh(); bm = bmesh.new(); bm.from_mesh(me); ev.to_mesh_clear()
    me = ob.data; bpy.data.objects.remove(ob); bpy.data.meshes.remove(me); return bm
def cut(bm, co, no): bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=co, plane_no=no, clear_outer=True)
def close(bm):
    bmesh.ops.holes_fill(bm, edges=[e for e in bm.edges if e.is_boundary], sides=0); bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.normal_update()
def fuse(parts, voxel, it):  # 조각을 닫고 부풀려 한 덩어리로 합친다
    al = bmesh.new()
    for bm, grow in parts:
        close(bm)
        for v, n in [(v, v.normal.copy()) for v in bm.verts]: v.co += n * (grow(v.co) if callable(grow) else grow)
        me = bpy.data.meshes.new("t"); bm.to_mesh(me); bm.free(); al.from_mesh(me); bpy.data.meshes.remove(me)
    ob = tmp(al); m = ob.modifiers.new("r", "REMESH"); m.mode = "VOXEL"; m.voxel_size = voxel; m = ob.modifiers.new("s", "SMOOTH"); m.factor = .5; m.iterations = it; return baked(ob)
def reduce(bm, tris):
    n = sum(len(f.verts) - 2 for f in bm.faces)
    if n <= tris: return bm
    ob = tmp(bm); m = ob.modifiers.new("d", "DECIMATE"); m.ratio = tris / n; return baked(ob)
def rim(bm, t=.007, deep=.022):  # 트인 가장자리에 두께와 안쪽 단을 만든다
    bm.normal_update(); inside = {v: v.normal.copy() for v in bm.verts}
    es = [e for e in bm.edges if e.is_boundary]; r = bmesh.ops.extrude_edge_only(bm, edges=es)["geom"]; vs = [g for g in r if isinstance(g, bmesh.types.BMVert)]
    near = {}
    for v in vs:
        o = next((e.other_vert(v) for e in v.link_edges if e.other_vert(v) in inside), None); near[v] = o; v.co = o.co - inside[o] * t
    r = bmesh.ops.extrude_edge_only(bm, edges=[g for g in r if isinstance(g, bmesh.types.BMEdge)])["geom"]
    for v in [g for g in r if isinstance(g, bmesh.types.BMVert)]:
        p = next((e.other_vert(v) for e in v.link_edges if e.other_vert(v) in near), None); o = near[p]
        f = [e.other_vert(o) for e in o.link_edges if e.other_vert(o) in inside and not e.is_boundary]; d = sum(((q.co - o.co) for q in f), Vector()); n = inside[o]; d -= n * d.dot(n)
        v.co = p.co + (d.normalized() * deep if d.length > 1e-6 else Vector()) - n * .002
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.normal_update()
    if sum(v.normal.dot(n) for v, n in inside.items()) < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces); bm.normal_update()  # 트인 옷은 방향 계산이 뒤집힐 때가 있다
def sweep(bm, rings, loop=False, caps=True):
    vs = [[bm.verts.new(p) for p in r] for r in rings]; n = len(vs[0])
    for a, b in list(zip(vs, vs[1:])) + ([(vs[-1], vs[0])] if loop else []):
        for i in range(n): bm.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))
    if caps and not loop: bm.faces.new(vs[0][::-1]); bm.faces.new(vs[-1])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)

def lining(bm, top, t, deep):  # 치마와 코트 자락의 안쪽 면. 뒤에서 앞으로 비쳐 보이지 않게 한다
    bm.normal_update(); fs = [f for f in bm.faces if f.calc_center_median().z < top]; m = {}
    for v in {v for f in fs for v in f.verts}: m[v] = v.co - v.normal * .004
    rim(bm, t, deep)
    new = {v: bm.verts.new(c) for v, c in m.items()}
    for f in fs: bm.faces.new([new[v] for v in reversed(f.verts)])
def scraps(bm):  # 자르고 남은 부스러기
    seen, out = set(), []
    for v in bm.verts:
        if v in seen: continue
        isle, todo = [], [v]; seen.add(v)
        while todo:
            q = todo.pop(); isle.append(q)
            for e in q.link_edges:
                o = e.other_vert(q)
                if o not in seen: seen.add(o); todo.append(o)
        if len(isle) < 7: out += isle
    return out
class Wear:
    """한 사람이 입은 것을 모은다"""
    def __init__(self, spec):
        self.s = spec; x = spec["sex"]; self.x = x; k = spec["body"]; h = "npc_hmn_01" + x
        self.kb = dict(k, fit_01=.2); self.arms = Part(x + "_" + h + "_arms2_lod0"); self.head = Part(x + "_" + h + "_head2_lod0"); self.legs = Part(x + "_" + h + "_lowerbody2_lod0"); self.shoe = Part(x + "_npc_csl_shoe_01_lod0")
        self.tee = Part(x + "_npc_csl_tshirt_00%s_lod0" % x); self.pants = Part(x + "_npc_csl_pants_00%s_lod0" % x); self.kh = dict(k, **spec["face"], fit_01=.2); self.kp = dict(k, fit_01=.1, fit_03=.4)
        self.pieces = []; self.srcs = [(p.shaped(q), p.w) for p, q in ((self.tee, k), (self.arms, self.kb), (self.pants, self.kp), (self.head, self.kh))]
        c = np.concatenate([a for a, _ in self.srcs]); self.sw = np.concatenate([b for _, b in self.srcs]); self.kd = KDTree(len(c)); [self.kd.insert(p, i) for i, p in enumerate(c)]; self.kd.balance()
        pc = np.concatenate([self.srcs[2][0][self.pants.tris], self.srcs[0][0][self.tee.tris]]); q = np.array([(i / 6, j / 6, (6 - i - j) / 6) for i in range(7) for j in range(7 - i)]); self.dense = np.einsum('kj,tjc->tkc', q, pc).reshape(-1, 3); self.dense = self.dense[(abs(self.dense[:, 0]) < .24)]; self.lower = np.einsum('kj,tjc->tkc', q, self.srcs[2][0][self.pants.tris]).reshape(-1, 3)
        hc = self.head.shaped(self.kh); self.hbm = self.head.bm(self.kh); self.htree = BVHTree.FromBMesh(self.hbm); self.top = hc[:, 2].max(); up = hc[hc[:, 2] > self.top - .16]; self.hc = Vector((0, (up[:, 1].min() + up[:, 1].max()) / 2, self.top - .115))
        nz = np.einsum('kj,tjc->tkc', q, hc[self.head.tris]).reshape(-1, 3); nz = nz[(nz[:, 2] > 1.565) & (nz[:, 2] < 1.595)]; mid = nz[abs(nz[:, 0]) < .03]; y0, y1 = mid[:, 1].min(), mid[:, 1].max(); self.neck = (0., (y0 + y1) / 2, 1.565, min(.076, abs(nz[abs(nz[:, 1] - y0 - .04) < .02][:, 0]).max()), (y1 - y0) / 2)
        a = self.arms.shaped(self.kb); 
        self.skin = self.pick(self.arms, a, lambda c: np.array([arc(q) for q in c]) > spec.get("sleeve", .735) - .035)
    def pick(self, part, c, keep): return part, c, keep(c[part.tris].mean(1).reshape(-1, 3))
    # 무게
    def near(self, c, k=6, soft=2, nb=None):
        w = np.zeros((len(c), len(BONES)))
        for i, p in enumerate(c):
            for _, j, d in self.kd.find_n(p, k): w[i] += self.sw[j] / (d * d + 2e-5)
        w /= w.sum(1, keepdims=True)
        for _ in range(soft):
            m = np.zeros_like(w); n = np.zeros(len(c)); a, b = nb.T; np.add.at(m, a, w[b]); np.add.at(m, b, w[a]); np.add.at(n, a, 1); np.add.at(n, b, 1); w = w * .5 + m / np.maximum(n, 1)[:, None] * .5
        return w / w.sum(1, keepdims=True)
    def drape(self, c, w, hold):  # 다리 사이까지 이어진 치마와 코트 자락. 두 다리를 부드럽게 나눠 따라간다
        z = c[:, 2]; k = smooth(1.0, .90, z)[:, None]; a = hold * smooth(.99, .72, z); left = smooth(-.13, .13, c[:, 0]); sh = .35 * smooth(.56, .30, z); v = np.zeros_like(w)
        for n, s in (("Left", left), ("Right", 1 - left)): v[:, BONES.index(n + "UpLeg")] = a * s * (1 - sh); v[:, BONES.index(n + "Leg")] = a * s * sh
        v[:, BONES.index("Hips")] = 1 - a; return w * (1 - k) + v * k
    def add(self, bm, part, mode="body", tris=None):
        if tris: bm = reduce(bm, tris)
        bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4]); bmesh.ops.delete(bm, geom=scraps(bm), context="VERTS"); bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS"); bm.verts.index_update()
        c = np.array([v.co for v in bm.verts]); nb = np.array([[v.index for v in e.verts] for e in bm.edges]); f = [[v.index for v in q.verts] for q in bm.faces]; bm.free()
        if mode in ("body", "drape"):
            w = self.near(c, nb=nb)
            if mode == "drape": w = self.drape(c, w, .94 if part in ("coat", "jacket") else .82)
        else: w = np.zeros((len(c), len(BONES))); w[:, BONES.index(mode)] = 1
        self.pieces.append((c, f, part, w))
    # 옷
    def hull(self, z, band=.03, legs=False):  # 높이 z에서 두 다리와 엉덩이를 함께 감싸는 둘레의 반지름(각도마다)
        c = self.lower if legs else self.dense; p = c[abs(c[:, 2] - z) < band][:, :2]; an = np.arange(48) * math.tau / 48; d = np.stack([np.sin(an), -np.cos(an)], 1); s = (p @ d.T).max(0); r = np.array([min(s[j] / max(1e-3, d[i] @ d[j]) for j in range(48) if d[i] @ d[j] > .25) for i in range(48)]); return an, r
    def flare(self, z0, z1, grow, wide, pleat=0, n=14, amp=0., back=0., legs=False):  # 허리에서 아래로 퍼지는 통
        rs = []; last = None
        for i in range(n + 1):
            t = i / n; z = z0 + (z1 - z0) * t; an, r = self.hull(max(z, .80), .03, legs); r = r + grow + wide * t ** 1.2 + back * t * np.clip(-np.cos(an), 0, 1); last = r if last is None else np.maximum(last + (0 if t < .15 else .0005), r); q = last + amp * t ** .6 * np.cos(an * pleat) if pleat else last
            rs.append([Vector((math.sin(a) * k, -math.cos(a) * k, z)) for a, k in zip(an, q)])
        return rs
    def top_(self, part, grow=.010, sleeve=.735, loose=.006, hem=.98, neck=.006, voxel=.011, tris=2300, it=3, long=None, cuff=0., gap=None, mode="body", waist=0., rimt=.007, armhole=None, tuck=0.):
        s = self.s; bod = self.tee.bm(s["body"]); parts = [(bod, grow)]
        if armhole: cut(bod, (armhole, 0, 0), (1, 0, 0)); cut(bod, (-armhole, 0, 0), (-1, 0, 0))
        else:
            cut(bod, (.240, 0, 0), (1, 0, 0)); cut(bod, (-.240, 0, 0), (-1, 0, 0)); a = self.arms.bm(self.kb); cutsleeve(a, sleeve); parts.append((a, grow + loose))
        if long:
            sk = bmesh.new(); sweep(sk, self.flare(1.10, long[0] - .03, grow + .004, long[1], back=.02)); parts.append((sk, 0)); hem = long[0]; mode = "drape"
        bm = fuse(parts, voxel, it)
        for v in bm.verts:  # 소매 끝을 조이고 허리를 잡는다
            x = abs(v.co.x); t = arc(v.co)
            if cuff and t > sleeve - .10: q = armpt(t, math.copysign(1, v.co.x)); v.co = q + (v.co - q) * (1 - cuff * float(smooth(sleeve - .058, sleeve - .030, t)))
            if tuck and x < .26 and v.co.z < 1.12: k = 1 - tuck * float(smooth(1.10, 1.06, v.co.z)); v.co.x *= k; v.co.y *= k
            if waist and x < .26 and v.co.z < 1.25: k = 1 - waist * math.exp(-((v.co.z - 1.10) / .09) ** 2); v.co.x *= k; v.co.y *= k
        if not armhole: [bmesh.ops.smooth_vert(bm, verts=[v for v in bm.verts if v.co.z > 1.30 and .17 < abs(v.co.x) < .33], factor=.5, use_axis_x=True, use_axis_y=True, use_axis_z=True) for _ in range(9)]  # 어깨와 소매가 만나는 턱을 고른다
        if not armhole and sleeve > .5: self.evenarm(bm, .46)
        self.neckhole(bm, neck); self.solid = BVHTree.FromBMesh(bm); self.neckline(bm); bm = reduce(bm, tris); cx, cy, cz, rx, ry = self.neck
        if not armhole: cutsleeve(bm, sleeve - .012)
        cut(bm, (0, 0, hem), (0, 0, -1))
        if armhole:
            for q in (1, -1): cut(bm, (q * (armhole - .008), 0, 0), (q, 0, 0))
        if gap:  # 앞이 트인 옷. gap은 (아래, 위) 반너비다
            lo, hi, zt = gap[0], gap[1], 1.50
            for q in (1, -1):
                k = (hi - lo) / (zt - hem); n = Vector((q, 0, -q * q * k * q)); n = Vector((1 * q, 0, -k)).normalized()
                bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(q * lo, 0, hem), plane_no=n)
            dead = [f for f in bm.faces if f.calc_center_median().y < cy - .02 and abs(f.calc_center_median().x) < lo + (hi - lo) * (f.calc_center_median().z - hem) / (zt - hem) - 1e-4]; bmesh.ops.delete(bm, geom=dead, context="FACES")
        self.tree = BVHTree.FromBMesh(bm); lining(bm, .95, rimt, .022) if long else rim(bm, rimt); self.add(bm, part, mode); self.hem = hem; return self.tree
    def evenarm(self, bm, t1, t0=.235):  # 어깨에서 팔꿈치까지 굵기가 고르게 줄게 해 불룩한 혹을 없앤다
        for s in (1, -1):
            vs = [(v, arc(v.co)) for v in bm.verts if v.co.x * s > .2 and v.co.z > 1.26]; ts = np.arange(t0, t1 + .001, .01); ce, ra = [], []
            for t in ts: q = np.array([v.co for v, a in vs if abs(a - t) < .009]); m = (q.min(0) + q.max(0)) / 2; ce.append(m); ra.append(np.linalg.norm((q - m) - np.outer((q - m) @ np.array([U1.x * s, U1.y, U1.z]), [U1.x * s, U1.y, U1.z]), axis=1).mean())
            e = lambda v: np.array([np.mean(v[max(0, i - 3):i + 4], axis=0) for i in range(len(v))]); ce, ra = e(ce), e(ra); r1 = ra[-3:].mean(); r0 = max(r1 * 1.12, min(ra[:3].mean(), r1 * 1.28)); go = r0 + (r1 - r0) * (ts - t0) / (t1 - t0); line = ce[0] + (ce[-1] - ce[0]) * ((ts - t0) / (t1 - t0))[:, None]
            for v, a in vs:
                if t0 - .02 < a < t1: w = float(smooth(t0 - .02, t0 + .02, a)); k = 1 + (min(1.12, max(.80, float(np.interp(a, ts, go / ra)))) - 1) * w; c = Vector([np.interp(a, ts, ce[:, j]) for j in range(3)]); d = Vector([np.interp(a, ts, (line - ce)[:, j]) for j in range(3)]); v.co = c + (v.co - c) * k + d * w * .5
    def neckhole(self, bm, e):  # 목 둘레를 타원으로 도려내고 가장자리를 타원에 맞춘다
        cx, cy, cz, rx, ry = self.neck; a, b = rx + e, ry + e; k = lambda v: math.hypot(v.co.x / a, (v.co.y - cy) / b)
        bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.co.z > cz - .16 and k(v) < 1], context="VERTS")
        for v in bm.verts:
            if v.is_boundary and v.co.z > cz - .2: q = k(v); v.co.x /= q; v.co.y = cy + (v.co.y - cy) / q
    def neckline(self, bm):  # 목 둘레 가장자리의 높이(각도마다)
        cx, cy, cz, rx, ry = self.neck; q = sorted((math.atan2(v.co.x / rx, -(v.co.y - cy) / ry) % math.tau, v.co.z) for v in bm.verts if v.is_boundary and v.co.z > cz - .2 and math.hypot(v.co.x, v.co.y - cy) < .16); z = np.interp(np.arange(48) * math.tau / 48, [e[0] for e in q], [e[1] for e in q], period=math.tau)
        for _ in range(3): z = (np.roll(z, 1) + 2 * z + np.roll(z, -1)) / 4
        self.nz = z
    def inner(self, part, grow=.001, half=.15, tris=420):  # 트인 겉옷 안에 보이는 웃옷의 앞판
        bm = self.tee.bm(self.s["body"]); bm.normal_update()
        for v, n in [(v, v.normal.copy()) for v in bm.verts]: v.co += n * grow
        cut(bm, (half, 0, 0), (1, 0, 0)); cut(bm, (-half, 0, 0), (-1, 0, 0)); cut(bm, (0, .035, 0), (0, 1, 0)); self.itree = BVHTree.FromBMesh(bm); self.add(bm, part, tris=tris)
    def bottom(self, part, grow=.006, loose=0., hem=.10, voxel=.011, tris=1900, it=2, cuff=0., taper=0., under=False):
        p = self.pants.bm(self.kp)
        def g(c): return grow + loose * float(smooth(.95, .55, c.z))
        # 다리가 붙지 않게 안쪽은 덜 부풀린다
        close(p); p.normal_update()
        for v, n in [(v, v.normal.copy()) for v in p.verts]:
            k = g(v.co) * (1 - .85 * max(0, -n.x * math.copysign(1, v.co.x)) * float(smooth(.10, .05, abs(v.co.x)))); v.co += n * k; v.co.x = math.copysign(max(abs(v.co.x), .006), v.co.x) if v.co.z < .80 else v.co.x
        bm = fuse([(p, 0)], voxel, it)
        for v in bm.verts:
            if v.co.z < .42 and (cuff or taper):
                c = Vector((math.copysign(float(np.interp(v.co.z, [.13, .546], [.150, .137])), v.co.x), float(np.interp(v.co.z, [.13, .546], [.045, .014])), v.co.z)); k = 1 - taper * float(smooth(.42, .15, v.co.z)) - cuff * float(smooth(hem + .06, hem + .035, v.co.z)); v.co = c + (v.co - c) * k
        bm = reduce(bm, tris); cut(bm, (0, 0, hem), (0, 0, -1)); cut(bm, (0, 0, 1.085), (0, 0, 1)); self.ptree = BVHTree.FromBMesh(bm); rim(bm, .006, .02)
        if under: bmesh.ops.delete(bm, geom=[f for f in bm.faces if .62 < f.calc_center_median().z and (abs(f.calc_center_median().x) > .112 or f.calc_center_median().y > .05)], context="FACES")  # 코트에 가려 안 보이는 곳은 뺀다
        self.add(bm, part)
    def skirt(self, part, z0=1.07, z1=.42, wide=.10, pleat=0, amp=0.):
        bm = bmesh.new(); sweep(bm, self.flare(z0, z1, .003, wide, pleat, 12, amp, .03, True), caps=False); self.ptree = BVHTree.FromBMesh(bm); lining(bm, .80, .005, .03); self.add(bm, part, "drape")
    def tights(self, part, grow=.003, tris=700):
        bm = self.legs.bm(self.s["body"]); bm.normal_update()
        for v, n in [(v, v.normal.copy()) for v in bm.verts]: v.co += n * grow
        cut(bm, (0, 0, .10), (0, 0, -1)); self.add(bm, part, tris=tris)
    # 깃과 덧댄 조각
    def ringpt(self, a, r, h, tilt=.28):  # a는 앞(-Y)이 0인 각도
        cx, cy, cz, rx, ry = self.neck; return Vector((math.sin(a) * (rx + r), cy - math.cos(a) * (ry + r), float(np.interp((a % math.tau) / math.tau * 48, range(49), np.append(self.nz, self.nz[0]))) + h))
    def collar(self, part, prof, a0=0., n=28, tilt=.28, front=None, mode="body"):  # 목을 두르는 깃. prof는 (바깥 거리, 높이) 목록이고 a0만큼 앞을 튼다. front는 앞쪽에서 더하는 (거리, 높이)
        bm = bmesh.new(); rs = []; loop = a0 <= 0; m = n if loop else n + 1
        for i in range(m):
            a = i * math.tau / n if loop else a0 + (math.tau - 2 * a0) * i / n; f = max(0., math.cos(a)) ** 3 if a0 <= 0 else float(smooth(1.5, a0, min(a, math.tau - a)))
            rs.append([self.ringpt(a, r + (front[j][0] * f if front else 0), h + (front[j][1] * f if front else 0), tilt) for j, (r, h) in enumerate(prof)])
        sweep(bm, rs, loop); self.add(bm, part, mode)
    def shirtcollar(self, part, a0=.16, size=1., out=.004): s = size; self.collar(part, [(out, -.014), (out, .024), (out + .003, .031), (out + .009, .030), (out + .022 * s, -.002 * s), (out + .020 * s, -.006 * s), (out + .008, .020), (out + .004, -.014)], a0, front=[(0, 0), (0, 0), (0, 0), (0, 0), (.010 * s, -.028 * s), (.009 * s, -.030 * s), (0, 0), (0, 0)])
    def band(self, part, h=.016, out=.004, thick=.005, low=-.02, a0=0.): self.collar(part, [(out, low), (out - .001, h), (out + thick * .5, h + thick * .5), (out + thick, h), (out + thick + .002, low)], a0)
    def hood(self, part):  # 등 뒤로 내려온 모자
        bm = bmesh.new(); rs = []; n = 26
        for i in range(n + 1):
            a = .30 + (math.tau - .60) * i / n; b = max(0., -math.cos(a)); k = b ** .8; o = self.ringpt(a, .010 + .018 * k, -.004 + .010 * k, .30); out = Vector((math.sin(a), -math.cos(a), 0)); th = .013 + .026 * k; dr = .020 + .075 * k; r = []
            for j in range(10):
                q = j * math.tau / 10; c, s = math.cos(q), math.sin(q); r.append(o + out * (c * th + th * .55 + (.022 * k if s < 0 else 0)) + Vector((0, 0, s * (.018 + .012 * k) if s > 0 else s * dr)))
            rs.append(r)
        sweep(bm, rs); self.add(bm, part, "body")
    def snap(self, p, off):  # 몸 가운데에서 바깥으로 난 방향에서 쏘아 가장 바깥 옷 겉에 붙인다
        p = Vector(p); c = Vector((0, .01, min(max(p.z, .9), 1.36))); d = (p - c).normalized(); best = None
        for t in (self.solid, getattr(self, "ptree", None)):
            h = t.ray_cast(c + d * .6, -d, .6) if t else (None,)
            if h[0] is not None and (best is None or (h[0] - c).length > (best[0] - c).length): best = h
        if best is None: return p, d
        n = best[1] if best[1].dot(d) > 0 else -best[1]; n = (n + d).normalized(); return best[0] + n * off, n
    def plate(self, part, quad, nx=4, nz=4, off=.003, thick=.004, tree=None, bulge=0., mode="body", front=True):  # 앞이나 뒤에서 비춰 옷 겉에 붙인 판. quad는 (x, z) 넷(왼쪽 위부터 시계)
        bm = bmesh.new(); t = tree or self.tree; g = []; d = Vector((0, 1 if front else -1, 0)); a, b, c, e = [Vector(q) for q in quad]
        for j in range(nz + 1):
            v = j / nz; row = []
            for i in range(nx + 1):
                u = i / nx; q = (a * (1 - u) + b * u) * (1 - v) + (e * (1 - u) + c * u) * v; h = t.ray_cast(Vector((q.x, -1 if front else 1, q.y)), d)[0]; y = h.y if h else (row[-1][1] if row else 0.); bu = bulge * (1 - (2 * u - 1) ** 4) * (1 - (2 * v - 1) ** 4); row.append((q.x, y - d.y * (off + bu), q.y))
            g.append(row)
        top = [[bm.verts.new(p) for p in r] for r in g]; low = [[bm.verts.new((p[0], p[1] + d.y * (thick + bulge * .3), p[2])) for p in r] for r in g]
        for j in range(nz):
            for i in range(nx): bm.faces.new((top[j][i], top[j + 1][i], top[j + 1][i + 1], top[j][i + 1]))
        ed = [(0, i) for i in range(nx)] + [(j, nx) for j in range(nz)] + [(nz, i) for i in range(nx, 0, -1)] + [(j, 0) for j in range(nz, 0, -1)]
        for k in range(len(ed)): p, q = ed[k], ed[(k + 1) % len(ed)]; bm.faces.new((top[p[0]][p[1]], top[q[0]][q[1]], low[q[0]][q[1]], low[p[0]][p[1]]))
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        if sum(f.normal.y * f.calc_area() for f in bm.faces if abs(f.normal.y) > .7) * d.y > 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
        self.add(bm, part, mode)
    def ribbon(self, part, pts, width, off=.004, thick=.004, n=26, loop=False, mode="body"):  # 옷 겉을 따라 도는 끈
        P = [Vector(p) for p in pts]; cr = []; m = len(P); seg = m if loop else m - 1
        for i in range(n + (0 if loop else 1)):
            t = i / n * seg; k = min(int(t), seg - 1); u = t - k; g = lambda j: P[j % m] if loop else P[min(max(j, 0), m - 1)]; p0, p1, p2, p3 = g(k - 1), g(k), g(k + 1), g(k + 2); cr.append(((p1 * 2) + (p2 - p0) * u + (p0 * 2 - p1 * 5 + p2 * 4 - p3) * u * u + (p1 * 3 - p0 - p2 * 3 + p3) * u ** 3) * .5)
        sn = [self.snap(p, off) for p in cr]
        for _ in range(2): sn = [((sn[(i + 1) % len(sn)][0] + q[0] * 2 + sn[i - 1][0]) / 4, q[1]) if loop or 0 < i < len(sn) - 1 else q for i, q in enumerate(sn)]
        sn = [(self.snap(p, off)[0].lerp(p, .0 if loop else 1.), n) for p, n in sn]; bm = bmesh.new(); rs = []; c = len(sn)
        for i, (p, no) in enumerate(sn):
            d = sn[(i + 1) % c][0] - sn[i - 1][0] if loop else sn[min(i + 1, c - 1)][0] - sn[max(i - 1, 0)][0]; s = d.normalized().cross(no).normalized() * width / 2; rs.append([p - s, p + s, p + s + no * thick, p - s + no * thick])
        sweep(bm, rs, loop); self.add(bm, part, mode)
    def button(self, part, x, z, r=.009, off=.003, tree=None):
        t = tree or self.tree; h = t.ray_cast(Vector((x, -1, z)), Vector((0, 1, 0))); 
        if h[0] is None: return
        p, n = h[0], h[1]; u = n.cross(Vector((0, 0, 1))).normalized(); v = u.cross(n); bm = bmesh.new(); sweep(bm, [[p + n * d + (u * math.cos(a) + v * math.sin(a)) * q for a in [math.tau * i / 8 for i in range(8)]] for d, q in ((off - .003, r), (off + .002, r), (off + .003, r * .8))]); self.add(bm, part, "body")
    # 머리에 쓰는 것
    def shell(self, az, el, grow):
        d = Vector((math.sin(az) * math.cos(el), -math.cos(az) * math.cos(el), math.sin(el))); h = self.htree.ray_cast(self.hc + d * .5, -d); r = (h[0] - self.hc).length if h[0] else .1; return r + grow
    def dome(self, els, grow, low, squash=1., nz=32, puff=None):  # 머리 모양을 따라가는 모자. low(방위각)는 아래 끝 높이각
        rs = []
        for e in els:
            r = []
            for i in range(nz):
                a = i * math.tau / nz; b = low(a); el = b + (math.pi / 2 - .02 - b) * e; k = self.shell(a, el, grow) if el < 1.2 else self.shell(a, 1.2, grow); q = .5 * (k + self.shell(a + .25, min(el, 1.2), grow) * .5 + self.shell(a - .25, min(el, 1.2), grow) * .5); q += puff(a, e) if puff else 0; r.append(self.hc + Vector((math.sin(a) * math.cos(el), -math.cos(a) * math.cos(el), math.sin(el) * squash)) * q)
            rs.append(r)
        return rs
    def cap(self, part, brim, back=False):
        low = lambda a: rad(24 - 16 * (1 - math.cos(a)) / 2); self.capline = low; rs = self.dome([0, .08, .22, .40, .735, .80, 1.], .012, low, puff=lambda a, e: .006 * math.sin(math.pi * min(1, e * 1.2)) + .004); bm = bmesh.new(); sweep(bm, rs); bmesh.ops.delete(bm, geom=[f for f in bm.faces if len(f.verts) > 4 and f.calc_center_median().z < self.hc.z + .09], context="FACES"); rim(bm, .004, .012); self.add(bm, part, "Head")
        b0 = [rs[0][i] for i in range(-7, 8)]; bm = bmesh.new(); g = []
        for t in (0, .3, .65, 1.):
            r = []
            for k, p in enumerate(b0): u = (k - 7) / 7; ln = .072 * math.sqrt(max(0, 1 - (abs(u) ** 2.4))); r.append(p + Vector((0, -ln * t, -.012 * t * t - .016 * t * u * u + .002)))
            g.append(r)
        top = [[bm.verts.new(p) for p in r] for r in g]
        for a, b in zip(top, top[1:]):
            for i in range(14): bm.faces.new((a[i], b[i], b[i + 1], a[i + 1]))
        ob = tmp(bm); m = ob.modifiers.new("t", "SOLIDIFY"); m.thickness = .004; m.offset = 0; bm = baked(ob); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.0008); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); self.add(bm, brim, "Head")
        bm = bmesh.new(); p = rs[-1][0] * .5 + rs[-1][16] * .5; bmesh.ops.create_uvsphere(bm, u_segments=8, v_segments=4, radius=.008); [setattr(v, "co", Vector((v.co.x, v.co.y, v.co.z * .6)) + p) for v in bm.verts]; self.add(bm, brim, "Head")
    def flatcap(self, part):
        low = lambda a: rad(20 - 15 * (1 - math.cos(a)) / 2); self.capline = low; pf = lambda a, e: (.014 + .030 * max(0, math.cos(a))) * math.sin(math.pi * min(1, e * 1.05)) ** .8 * (1 if e < .5 else .8)
        rs = self.dome([0, .07, .20, .36, .55, .78, 1.], .011, low, .86, puff=pf); bm = bmesh.new(); sweep(bm, rs); bmesh.ops.delete(bm, geom=[f for f in bm.faces if len(f.verts) > 4 and f.calc_center_median().z < self.hc.z + .06], context="FACES"); rim(bm, .004, .012); self.add(bm, part, "Head")
        b0 = [rs[0][i] for i in range(-6, 7)]; bm = bmesh.new(); g = [[p + Vector((0, -.046 * math.sqrt(max(0, 1 - abs((k - 6) / 6) ** 2.4)) * t, -.014 * t)) for k, p in enumerate(b0)] for t in (0, .5, 1.)]; top = [[bm.verts.new(p) for p in r] for r in g]
        for a, b in zip(top, top[1:]):
            for i in range(12): bm.faces.new((a[i], b[i], b[i + 1], a[i + 1]))
        ob = tmp(bm); m = ob.modifiers.new("t", "SOLIDIFY"); m.thickness = .006; m.offset = 0; bm = baked(ob); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.0008); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); self.add(bm, part, "Head")
    def perm(self, part, seed=3, grow=.030):  # 짧게 볶은 파마머리
        from mathutils import noise
        def low(a): c = math.cos(a); return rad(-4 + 30 * c) if c > 0 else rad(-4 - 30 * (-c) ** .7)
        rs = self.dome([0, .07, .16, .27, .39, .52, .66, .82, 1.], 0, low, nz=40, puff=lambda a, e: grow * min(1, .35 + e * 5) * (1.0 if math.cos(a) < .3 else .85)); bm = bmesh.new(); sweep(bm, rs); bmesh.ops.subdivide_edges(bm, edges=[e for e in bm.edges if len(e.link_faces) == 2 and all(len(f.verts) == 4 for f in e.link_faces)], cuts=1, use_grid_fill=True); bmesh.ops.triangulate(bm, faces=bm.faces); bm.normal_update()
        for v, n in [(v, v.normal.copy()) for v in bm.verts]:
            q = v.co * 46 + Vector((seed, 0, 0)); d = noise.voronoi(q)[0][0]; v.co += n * (.009 * (1 - min(1, d * 1.6)) - .002)
        self.add(bm, part, "Head", 1500)
    def eyes(self):  # 얼굴 그림에서 눈동자 자리를 메시 위에서 찾는다
        p, c = self.head, self.head.shaped(self.kh); out = []
        for u in (.405, .595):
            q = np.array([u, .594])
            for t, m in zip(p.tris, p.mi):
                if m != 1: continue
                a, b, d = p.uv[t]; M = np.array([b - a, d - a]).T
                if abs(np.linalg.det(M)) < 1e-9: continue
                s = np.linalg.solve(M, q - a)
                if s.min() >= -1e-6 and s.sum() <= 1 + 1e-6: out.append(Vector(c[t[0]] + (c[t[1]] - c[t[0]]) * s[0] + (c[t[2]] - c[t[0]]) * s[1])); break
        return out
    def glasses(self, part, w=.021, h=.017, sq=2.6, t=.0016):
        L = sorted(self.eyes(), key=lambda p: p.x); bm = bmesh.new()
        if len(L) < 2: print("눈을 못 찾음"); return
        yf = min(p.y for p in L) - .017; z = (L[0].z + L[1].z) / 2 - .003; ex = (L[1].x - L[0].x) / 2 + .001
        def tube(pts, loop, r=t):
            rs = []; n = len(pts)
            for i, p in enumerate(pts):
                d = (pts[(i + 1) % n] - pts[i - 1] if loop else pts[min(i + 1, n - 1)] - pts[max(i - 1, 0)]).normalized(); a = d.cross(Vector((0, 0, 1)) if abs(d.z) < .9 else Vector((0, 1, 0))).normalized(); b = d.cross(a); rs.append([p + (a * math.cos(q) + b * math.sin(q)) * r for q in (0, math.tau / 4, math.tau / 2, math.tau * .75)])
            sweep(bm, rs, loop)
        for s in (-1, 1):
            c = [Vector((s * ex + w * math.copysign(abs(math.cos(a)) ** (2 / sq), math.cos(a)), yf + .10 * abs(s * ex + w * math.cos(a)) ** 1.6 * 1.2, z + h * math.copysign(abs(math.sin(a)) ** (2 / sq), math.sin(a)))) for a in [math.tau * i / 16 for i in range(16)]]; tube(c, True)
            e = Vector((s * (ex + w), c[0 if s > 0 else 8].y, z + h * .5)); hd = self.htree.ray_cast(Vector((s * .3, self.hc.y - .005, z)), Vector((-s, 0, 0)))[0]; ear = Vector((s * ((abs(hd.x) if hd else .078) + .002), self.hc.y + .012, z + .008)); tube([e, e + Vector((s * .004, .006, 0)), e * .5 + ear * .5 + Vector((s * .006, 0, .002)), ear, ear + Vector((0, .018, -.012))], False)
        tube([Vector((-ex + w, yf + .002, z + .003)), Vector((0, yf - .001, z + .006)), Vector((ex - w, yf + .002, z + .003))], False); self.add(bm, part, "Head")
    # 가방
    def box(self, part, c, sz, r=.03, mode="Spine1", top=1., at=None, rot=0.):
        bm = bmesh.new(); rs = []; X, Y, Z = sz
        for i in range(9):
            t = i / 8; z = -Z / 2 + Z * t; e = min(1, math.sin(math.pi * min(max(t, .02), .98)) ** .22); q = []; w = X / 2 * e * (1 - (1 - top) * t); d = Y / 2 * e
            for a in [math.tau * j / 20 for j in range(20)]: q.append(Vector(c) + Vector((w * math.copysign(abs(math.cos(a)) ** .5, math.cos(a)), d * math.copysign(abs(math.sin(a)) ** .5, math.sin(a)), z)))
            rs.append(q)
        sweep(bm, rs)
        if at: bmesh.ops.rotate(bm, verts=bm.verts, cent=(0, 0, 0), matrix=Matrix.Rotation(rot, 3, "Z")); bmesh.ops.translate(bm, verts=bm.verts, vec=at)
        self.add(bm, part, mode)
    def backpack(self, body, strap):
        h = self.tree.ray_cast(Vector((0, 1, 1.25)), Vector((0, -1, 0)))[0]; y = h.y + .062; self.box(body, (0, y, 1.255), (.29, .135, .42), top=.80); self.box(body, (0, y + .068, 1.165), (.21, .05, .20))
        for s in (-1, 1): self.ribbon(strap, [(s * .085, .155, 1.44), (s * .098, .08, 1.53), (s * .105, 0, 1.56), (s * .112, -.10, 1.47), (s * .125, -.16, 1.36), (s * .150, -.15, 1.22), (s * .175, -.05, 1.13), (s * .17, .06, 1.10), (s * .10, .14, 1.10)], .042, .006, .008, 30)
    def crossbag(self, body, strap, side=1):  # 어깨에서 반대쪽 허리로 멘 작은 가방
        s = side; self.ribbon(strap, [(-s * .10, 0, 1.56), (-s * .085, -.13, 1.44), (-s * .01, -.17, 1.27), (s * .07, -.17, 1.12), (s * .13, -.13, 1.03), (s * .19, -.02, 1.05), (s * .13, .13, 1.13), (0, .15, 1.28), (-s * .08, .12, 1.45)], .020, .008, .004, 48, loop=True)
        d = Vector((s * .75, -.66, 0)); h = self.solid.ray_cast(d * .6 + Vector((0, 0, .985)), -d)[0] or Vector((s * .14, -.12, .985)); c = h + d * .027; self.box(body, (0, 0, 0), (.055, .19, .14), mode="Hips", at=(c.x, c.y, .955), rot=math.atan2(d.y, d.x))
    # 머리카락
    def hairs(self, spec):
        p = Part("h_npc_haircut_%s_lod0" % spec["id"]); k = {q: v for q, v in self.kh.items() if q in p.keys and q != "fit_01"}; k["fit_02"] = spec.get("fit", .2) if "fit_02" in p.keys else 0; c = p.shaped(k); g = spec.get("grow", 0)
        if g: c = c + p.no * g
        keep = np.ones(len(p.tris), bool)
        if "cut" in spec: keep = c[p.tris][:, :, 2].max(1) > spec["cut"]; c[:, 2] = np.maximum(c[:, 2], spec["cut"])
        if getattr(self, "capline", None):  # 모자 속 머리는 모자 안으로 누르고, 밖은 그대로 둔다
            for i, q in enumerate(c):
                d = Vector(q) - self.hc; r = d.length; az = math.atan2(d.x, -d.y); el = math.asin(max(-1, min(1, d.z / r))); lim = self.shell(az, min(el, 1.2), .004); m = float(smooth(self.capline(az) - .30, self.capline(az) + .02, el))
                if r > lim: c[i] = self.hc + d * ((lim / r) * m + (1 - m))
        return p, c, keep

# ---------------- 손님 열세 명 ----------------
def S(**k): return k
SPECS = [
    S(n=1, sex="m", body={"underweight": .35}, face={"eyes_size": .1, "jaw_width": -.25, "chin_width": -.2, "nose_width": .15, "lips_size": .15, "cheeks_size": .1, "ears_width": .2}, hair=dict(id="a_02")),
    S(n=2, sex="m", body={"athletic": .25}, face={"jaw_width": .2, "chin_height": .2, "nosebridge_depth": .3, "brows_angle": .15, "cheekbone_size": .2, "ears_length": -.2}, hair=dict(id="a_01")),
    S(n=3, sex="m", body={"overweight": .55, "belly": .55}, face={"doublechin": .55, "cheeks_size": .4, "jaw_width": .35, "nose_width": .45, "eyes_size": -.25, "mouth_width": .2}, hair=dict(id="a_03"), sleeve=.37),
    S(n=4, sex="m", body={"underweight": .25, "belly": .35}, face={"cheeks_size": -.35, "cheekbone_size": .45, "eyes_depth": .35, "nose_height": -.25, "nose_width": .3, "ears_length": .45, "ears_width": .4, "mouthcorners_height": -.25, "chin_depth": .2}, hair=dict(id="a_01", grow=-.002)),
    S(n=5, sex="m", body={"athletic": .6}, face={"jaw_width": .45, "chin_width": .35, "brows_depth": .25, "nosebridge_width": .3, "nose_width": .25, "cheekbone_height": .2}, hair=dict(id="a_02")),
    S(n=6, sex="f", body={"underweight": .3}, face={"eyes_size": .25, "nose_width": -.1, "jaw_width": -.2, "lips_size": .1, "cheeks_size": .15, "eyes_angle": .15}, hair=dict(id="c_02")),
    S(n=7, sex="f", body={}, face={"cheekbone_size": .25, "nosebridge_depth": .2, "jaw_height": .2, "lips_size": .25, "eyes_angle": .3, "mouth_width": .1}, hair=dict(id="c_02", cut=1.625)),
    S(n=8, sex="f", body={"overweight": .35, "belly": .2}, face={"cheeks_size": .35, "jaw_width": .25, "doublechin": .2, "nose_width": .2, "eyes_size": .1}, hair=dict(id="d_01")),
    S(n=9, sex="f", body={"overweight": .55, "belly": .6}, face={"cheeks_size": .2, "cheekbone_size": .35, "eyes_size": -.25, "eyes_depth": .2, "nose_width": .45, "nose_height": -.15, "lips_size": -.25, "mouthcorners_height": .15, "doublechin": .35, "jaw_width": .25}, hair=None),
    S(n=10, sex="f", body={"athletic": .45}, face={"jaw_width": .1, "chin_height": -.1, "cheekbone_height": .25, "eyes_angle": .25, "nose_width": .1, "lips_size": .15}, hair=dict(id="d_01")),
    S(n=11, sex="m", body={"underweight": .15, "athletic": .15}, face={"eyes_size": .2, "jaw_width": .05, "chin_height": .15, "nose_width": -.1, "cheekbone_height": .2, "mouth_width": .15}, hair=dict(id="a_03"), unfold=0.01),
    S(n=12, sex="f", body={"overweight": .25, "belly": .15}, face={"cheekbone_size": .3, "cheeks_size": .1, "jaw_width": .15, "eyes_size": -.1, "nose_width": .3, "mouth_width": .2, "lips_size": -.1}, hair=dict(id="d_01"), unfold=.006),
    S(n=13, sex="m", body={"overweight": .25, "belly": .3}, face={"jaw_width": .3, "cheeks_size": .15, "nosebridge_depth": .25, "nose_width": .2, "eyes_depth": .2, "chin_height": .2, "ears_length": .2}, hair=dict(id="a_01"), unfold=0.006),
]

def dress(w):
    n = w.s["n"]
    if n == 1:  # 후드티를 입은 대학생
        w.bottom("jeans", .010, .010, .085, tris=1800); w.top_("hoodie", .016, .735, .010, .96, cuff=.22, neck=.012, it=4); w.hood("hood"); w.plate("pouch", [(-.085, 1.135), (.085, 1.135), (.125, 1.00), (-.125, 1.00)], 8, 4, .004, .005)
        for s in (-1, 1): w.ribbon("cord", [(s * .035, -.13, 1.50), (s * .037, -.16, 1.44), (s * .040, -.17, 1.36)], .006, .002, .005, 6)
        w.backpack("bag", "strap"); w.glasses("frame")
    if n == 2:  # 셔츠와 넥타이, 사원증을 건 회사원
        w.bottom("slacks", .017, -.003, .085); w.top_("shirt", .006, .735, .008, 1.03, cuff=.12, tuck=.15, neck=.006, it=3, waist=.03); w.shirtcollar("collar", .10); k = w.ringpt(0, .014, -.012, 0); w.box("tie", k, (.034, .024, .040), mode="Spine1", top=1.35)
        t = w.tree; w.plate("tie", [(-.013, k.z - .008), (.013, k.z - .008), (.034, 1.10), (-.034, 1.10)], 2, 9, .004, .004); w.plate("tie", [(-.034, 1.101), (.034, 1.101), (.002, 1.055), (-.002, 1.055)], 2, 2, .004, .004)
        w.ribbon("lanyard", [(.075, .03, 1.555), (.080, -.08, 1.50), (.055, -.15, 1.36), (.022, -.15, 1.24), (.0, -.15, 1.215), (-.022, -.15, 1.24), (-.055, -.15, 1.36), (-.080, -.08, 1.50), (-.075, .03, 1.555)], .010, .009, .002, 34); w.plate("card", [(-.030, 1.215), (.030, 1.215), (.030, 1.130), (-.030, 1.130)], 2, 2, .011, .003); w.belt = True
    if n == 3:  # 배 나온 아저씨의 줄무늬 카라티
        w.bottom("slacks", .008, .006, .080); w.top_("polo", .011, .372, .012, .985, neck=.006, it=3); w.shirtcollar("collar", .12, 1.1); w.plate("placket", [(-.016, 1.535), (.016, 1.535), (.016, 1.385), (-.016, 1.385)], 2, 5, .002, .003); [w.button("button", 0, z, .006, .003) for z in (1.49, 1.44, 1.40)]
    if n == 4:  # 헌팅캡과 점퍼 차림의 할아버지
        w.bottom("slacks", .009, .010, .080); w.inner("knit", .003); w.top_("jumper", .017, .735, .010, 1.0, cuff=.20, neck=.010, it=4, gap=(.012, .050)); w.shirtcollar("collar2", .42, 1.25, .010); w.flatcap("cap"); w.glasses("frame", .020, .015)
        [w.plate("pocket", [(s * .150 - .02, 1.125), (s * .150 + .02, 1.125), (s * .150 + .02 + s * .012, 1.03), (s * .150 - .02 + s * .012, 1.03)] , 2, 3, .002, .004) for s in (-1, 1)]
    if n == 5:  # 누빔 조끼를 걸친 현장 기사
        w.bottom("cargo", .010, .008, .085); w.top_("sweat", .008, .735, .008, .985, cuff=.18, neck=.006); w.band("band", .012); tr = w.tree; w.top_("vest", .026, hem=.99, neck=.020, armhole=.200, tris=1500, it=2, gap=(.004, .045), rimt=.012); w.collar("vcollar", [(.010, -.03), (.008, .030), (.014, .040), (.024, .036), (.030, .0), (.026, -.03)], .30); w.cap("cap", "brim")
        [w.plate("cpocket", [(s * .205 - .001, .70), (s * .205 + .001, .70), (s * .205 + .001, .55), (s * .205 - .001, .55)], 1, 1, .002, .003, w.ptree) for s in ()]
    if n == 6:  # 맨투맨과 주름치마를 입은 대학생
        w.tights("tights"); w.skirt("skirt", 1.07, .44, .085, 12, .010); w.top_("sweat", .017, .735, .009, .965, cuff=.24, neck=.006, it=4); w.band("band", .010); w.crossbag("bag", "strap", 1)
    if n == 7:  # 긴 코트를 걸친 직장인
        w.bottom("slacks", .001, .008, .080, tris=1300, under=True); w.inner("knit", .004, .13); w.top_("coat", .015, .735, .010, long=(.52, .055), neck=.014, tris=2900, it=4, gap=(.045, .060), rimt=.009); w.shirtcollar("collar2", .52, 1.7, .014); w.collar("turtle", [(.002, -.05), (.001, .040), (.005, .046), (.010, .040), (.011, -.05)])
        for s in (-1, 1): [w.plate("lapel", [q if s > 0 else (-q[0], q[1]) for q in (z if s > 0 else (z[1], z[0], z[3], z[2]))], 3, 5, .005, .005) for z in (((.066, 1.50), (.098, 1.50), (.128, 1.37), (.064, 1.37)), ((.064, 1.372), (.128, 1.372), (.065, 1.12), (.061, 1.12)))]; w.plate("flap", [(s * .135 - .045, 1.0), (s * .135 + .045, 1.0), (s * .135 + .045, .955), (s * .135 - .045, .955)], 4, 2, .003, .006)
        [w.button("button", .072, z, .012) for z in (1.12, 1.00)]
    if n == 8:  # 가디건을 걸친 엄마
        w.bottom("jeans", .007, .004, .095); w.inner("stripe", .003, .12); w.top_("cardigan", .014, .735, .010, .93, cuff=.18, neck=.016, it=3, gap=(.030, .070), tris=2300); [w.button("button", .050, z, .008) for z in (1.22, 1.13, 1.04, .97)]; w.crossbag("bag", "strap", 1)
    if n == 9:  # 꽃무늬 블라우스와 누빔 조끼를 입은 할머니
        w.bottom("mompe", .014, .016, .095, cuff=.30, tris=1700); w.top_("blouse", .009, .735, .013, .985, cuff=.20, neck=.006); w.shirtcollar("collar", .15, .85); w.top_("quilt", .024, hem=1.0, neck=.018, armhole=.195, tris=1400, it=2, gap=(.006, .055), rimt=.012); w.perm("perm")
    if n == 10:  # 모자를 쓴 운동복 차림
        w.bottom("jogger", .008, .008, .105, cuff=.22, taper=.10); w.top_("track", .012, .735, .008, 1.0, cuff=.20, neck=.008, it=4, waist=.04); w.collar("tcollar", [(.005, -.025), (.004, .030), (.008, .037), (.014, .032), (.016, -.025)]); w.cap("cap", "brim")
    if n == 11:  # 체크 셔츠를 풀어 흰 티 위에 걸친 대학생
        w.bottom("chino", .004, .012, .085); w.inner("tee", .005, .115); w.top_("plaid", .017, .735, .011, .92, cuff=.14, neck=.012, it=3, gap=(.050, .072), tris=2400); w.shirtcollar("collar", .52, 1.15, .010); w.band("teeneck", .004, .001, .004); [w.button("button", .070, z, .006) for z in (1.30, 1.21, 1.12, 1.03)]; w.crossbag("bag", "strap", -1)
    if n == 12:  # 등산복 차림에 배낭을 멘 아주머니
        w.bottom("hike", .008, .006, .085, tris=1800); w.top_("wind", .016, .735, .011, .955, cuff=.22, neck=.010, it=4, waist=.03); w.collar("tcollar", [(.005, -.025), (.004, .034), (.008, .041), (.014, .036), (.016, -.025)]); w.backpack("bag", "strap"); w.cap("cap", "brim")
    if n == 13:  # 정장 재킷을 입고 안경을 쓴 부장님
        w.bottom("slacks", .010, .006, .085); w.inner("shirt", -.002, .13); w.top_("jacket", .021, .735, .006, long=(.875, .030), neck=.013, it=4, gap=(.012, .068), rimt=.008, tris=2900, waist=.03); w.shirtcollar("collar", .13, .45, .001); w.collar("neckband", [(.013, -.030), (.0135, .016), (.018, .022), (.036, -.008), (.032, -.018)], .62, front=[(-.004, -.004), (-.0045, -.044), (-.008, -.050), (-.026, -.022), (-.022, -.014)])
        for s in (-1, 1): [w.plate("lapel", [q if s > 0 else (-q[0], q[1]) for q in (z if s > 0 else (z[1], z[0], z[3], z[2]))], 3, 5, .004, .004) for z in (((.074, 1.50), (.102, 1.50), (.116, 1.405), (.068, 1.405)), ((.068, 1.404), (.126, 1.390), (.048, 1.12), (.043, 1.12)))]; w.plate("flap", [(s * .120 - .038, .985), (s * .120 + .038, .985), (s * .120 + .038, .955), (s * .120 - .038, .955)], 4, 2, .004, .004)
        [w.button("button", .050, z, .010) for z in (1.08, .98)]; w.glasses("frame", .021, .014, 3.4)

# ---------------- 내보내기 ----------------
MATS = ["skin", "face", "hair", "shoe", "cloth"]
def unfold(me, gap=.0025, most=1.):  # 천이 접혀 같은 자리에 겹친 삼각형은 안쪽 것을 밀어 넣어 번쩍이지 않게 한다. most는 한 점을 밀어내는 한도(m)다
    home = [v.co.copy() for v in me.vertices]
    for _ in range(25):
        me.update(); vs = [v.co.copy() for v in me.vertices]; fs = [tuple(q.vertices) for q in me.polygons]; ns = [q.normal.copy() for q in me.polygons]; tr = BVHTree.FromPolygons(vs, fs); move = {}
        for i, t in enumerate(fs):
            a, b, c = (vs[k] for k in t); m = (a + b + c) / 3
            for p in (m, m.lerp(a, .6), m.lerp(b, .6), m.lerp(c, .6)):
                for co, _, j, _ in tr.find_nearest_range(p, .0016):
                    if j == i or set(t) & set(fs[j]) or ns[i].dot(ns[j]) < .995: continue
                    low = i if (p - vs[fs[j][0]]).dot(ns[j]) <= 0 else j
                    for k in fs[low]: move[k] = ns[low]
        if not move: return
        for k, q in move.items():
            if (me.vertices[k].co - q * gap - home[k]).length < most: me.vertices[k].co -= q * gap
def export(w):
    n = w.s["n"]; sc = bpy.data.scenes[SC]; V, F, PT, WT = [], [], [], []; names = []; o = 0
    for c, f, part, wt in w.pieces:
        if part not in names: names.append(part)
        V.append(c); F += [[i + o for i in q] for q in f]; PT += [names.index(part)] * len(f); WT.append(wt); o += len(c)
    me = bpy.data.meshes.new("Cloth%02d" % n); me.from_pydata(np.concatenate(V), [], F); at = me.attributes.new("part", "INT", "FACE"); at.data.foreach_set("value", PT); ob = bpy.data.objects.new("SM_Char_Customer%02d_Cloth" % n, me); sc.collection.objects.link(ob); wt = np.concatenate(WT)
    vl = sc.view_layers[0]; [q.select_set(False) for q in sc.objects]; ob.select_set(True); vl.objects.active = ob
    bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT"); bpy.ops.uv.smart_project(angle_limit=rad(74), island_margin=.0022, area_weight=.6, correct_aspect=True, scale_to_bounds=False); bpy.ops.object.mode_set(mode="OBJECT")
    m = ob.modifiers.new("t", "TRIANGULATE"); m.keep_custom_normals = True; dg = bpy.context.evaluated_depsgraph_get(); ob.data = bpy.data.meshes.new_from_object(ob.evaluated_get(dg)); ob.modifiers.clear(); me = ob.data; unfold(me, most=w.s.get("unfold", 1.)); ob.data.shade_smooth(); ob.data.set_sharp_from_angle(angle=rad(62)); me.update()
    # 가려진 정도
    vs = np.array([v.co for v in me.vertices]); bm = bmesh.new(); bm.from_mesh(me); hb = w.hbm.copy(); tmpm = bpy.data.meshes.new("h"); hb.to_mesh(tmpm); hb.free(); bm.from_mesh(tmpm); bpy.data.meshes.remove(tmpm); tr = BVHTree.FromBMesh(bm); bm.free(); rng = np.random.default_rng(1); ds = rng.normal(size=(28, 3)); ds /= np.linalg.norm(ds, axis=1, keepdims=True); ao = np.zeros(len(vs))
    for i, v in enumerate(me.vertices):
        nn = Vector(v.normal); h = 0; s = 0
        for d in ds:
            d = Vector(d); k = d.dot(nn)
            if k < 0: d, k = -d, -k
            s += k; r = tr.ray_cast(v.co + nn * .003, d, .12)
            if r[0] is not None: h += k * (1 - r[3] / .12 * .6)
        ao[i] = 1 - h / max(s, 1e-6)
    objs = [(ob, wt, 4)]
    def solid(name, part, c, keep, no, mat):
        t = part.tris[keep]; mi = part.mi[keep]; used = np.unique(t); mp = -np.ones(len(c), int); mp[used] = range(len(used)); m = bpy.data.meshes.new(name); m.from_pydata(c[used], [], mp[t].tolist()); u = m.uv_layers.new(name="UVMap"); L = t.ravel(); u.data.foreach_set("uv", part.uv[L].ravel()); m.update(); m.shade_smooth(); m.normals_split_custom_set([tuple(q) for q in no[L]]); m.polygons.foreach_set("material_index", [mat[q] for q in mi]); [m.materials.append(None) for _ in range(4)]; q = bpy.data.objects.new(name, m); sc.collection.objects.link(q); objs.append((q, part.w[used], None))
    hc = w.head.shaped(w.kh); solid("Head", w.head, hc, np.ones(len(w.head.tris), bool), w.head.normals(hc), {0: 0, 1: 1}); p, c, keep = w.skin; solid("Hands", p, c, keep, p.normals(c), {0: 0})
    sh = w.shoe.shaped({"fit_01": .2, "overweight": w.s["body"].get("overweight", 0) * .5}); solid("Shoes", w.shoe, sh, np.ones(len(w.shoe.tris), bool), w.shoe.normals(sh), {0: 3})
    if w.s["hair"]: p, c, keep = w.hairs(w.s["hair"]); solid("Hair", p, c, keep, p.no, {0: 2})
    out = {}
    for lod, ratio in enumerate((1., .48, .26)):
        P, N, U, W, T, M, A, G = [], [], [], [], [], [], [], []; o = 0
        for q, wv, mat in objs:
            if ratio < 1:
                # 갈라진 점을 먼저 붙인다. 그대로 줄이면 얼굴과 신발의 조각이 통째로 사라진다
                m = q.modifiers.new("w", "WELD"); m.merge_threshold = 1e-5
                m = q.modifiers.new("d", "DECIMATE"); m.ratio = max(ratio, .35) if q.name.startswith(("Head", "Hair", "Shoes")) else ratio; dg = bpy.context.evaluated_depsgraph_get(); em = bpy.data.meshes.new_from_object(q.evaluated_get(dg)); q.modifiers.clear(); kd = KDTree(len(q.data.vertices)); [kd.insert(v.co, i) for i, v in enumerate(q.data.vertices)]; kd.balance(); ww = []
                for v in em.vertices: r = kd.find_n(v.co, 3); k = np.array([1 / (x[2] + 1e-5) for x in r]); ww.append((wv[[x[1] for x in r]] * k[:, None]).sum(0) / k.sum())
                wx = np.array(ww); (c := em.attributes.get("custom_normal")) and em.attributes.remove(c); em.shade_smooth(); mat == 4 and em.set_sharp_from_angle(angle=rad(70))
            else: em, wx = q.data, wv
            em.calc_loop_triangles(); L = len(em.loops); co = np.empty(len(em.vertices) * 3); em.vertices.foreach_get("co", co); co = co.reshape(-1, 3); vi = np.empty(L, int); em.loops.foreach_get("vertex_index", vi); nn = np.array([x.vector for x in em.corner_normals]); uv = np.empty(L * 2); em.uv_layers[0].data.foreach_get("uv", uv); uv = uv.reshape(-1, 2)
            key = np.concatenate([vi[:, None], np.round(nn, 3), np.round(uv, 5)], 1); _, fi, inv = np.unique(key, axis=0, return_index=True, return_inverse=True); inv = inv.ravel(); P.append(co[vi[fi]]); N.append(nn[fi]); U.append(uv[fi]); W.append(wx[vi[fi]])
            tl = np.array([t.loops for t in em.loop_triangles]); pi = np.array([t.polygon_index for t in em.loop_triangles]); T.append(inv[tl] + o)
            if mat is None: a = np.empty(len(em.polygons), int); em.polygons.foreach_get("material_index", a); M.append(a[pi])
            else: M.append(np.full(len(tl), mat))
            if lod == 0:
                a = np.empty(len(em.polygons), int); mat is not None and em.attributes["part"].data.foreach_get("value", a); G.append(a[pi] if mat is not None else np.full(len(tl), -1)); A.append(ao[vi[fi]] if mat is not None else np.ones(len(fi)))
            o += len(fi)
            if ratio < 1: bpy.data.meshes.remove(em)
        P, N, U, W, T, M = map(np.concatenate, (P, N, U, W, T, M)); top = np.argsort(-W, 1)[:, :4]; ww = np.take_along_axis(W, top, 1); ww[ww < .01] = 0; ww /= ww.sum(1, keepdims=True); mats = [i for i in range(5) if (M == i).any()]
        with open(OUT + "c%02d_lod%d.bin" % (n, lod), "wb") as f:
            np.array([len(P), len(mats)], "<i4").tofile(f); np.concatenate([-P[:, :1], P[:, 2:3], -P[:, 1:2], -N[:, :1], N[:, 2:3], -N[:, 1:2], U, top, ww], 1).astype("<f4").tofile(f)
            for i in mats: t = T[M == i][:, ::-1]; np.array([i, t.size], "<i4").tofile(f); t.astype("<i4").tofile(f)
        if lod == 0: k = M == 4; np.savez(OUT + "c%02d.npz" % n, p=P, n=N, uv=U, t=T[k], part=np.concatenate(G)[k], ao=np.concatenate(A), names=np.array(names))
        out[lod] = (len(P), len(T))
    for q, _, _ in objs[1:]: m = q.data; bpy.data.objects.remove(q); bpy.data.meshes.remove(m)
    w.hbm.free(); return n, out, names

def run(src, dst, only=None):
    global SRC, OUT, BONES
    SRC, OUT = src, dst; os.makedirs(dst, exist_ok=True); BONES[:] = open(src + "m_npc_hmn_01m_arms2_lod0.txt", encoding="utf-8").read().split("\n")[0].strip().split(","); sc = bpy.data.scenes.get(SC) or bpy.data.scenes.new(SC); home = bpy.context.window.scene; bpy.context.window.scene = sc; res = []
    try:
        for s in SPECS:
            if only and s["n"] not in only: continue
            for q in [q for q in sc.objects if q.name.startswith("SM_Char_Customer%02d" % s["n"]) or q.name.startswith("cw")]: m = q.data; bpy.data.objects.remove(q); bpy.data.meshes.remove(m)
            w = Wear(s); dress(w); res.append(export(w))
        open(dst + "bones.txt", "w").write(",".join(BONES))
    finally: bpy.context.window.scene = home
    return res
