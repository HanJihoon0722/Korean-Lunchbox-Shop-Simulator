# 2구 가스 화구(몸체, 레버, 불꽃 고리)와 양수 팬을 만드는 블렌더 스크립트. 앞은 -Y, 단위는 m
import bpy, bmesh, math
from mathutils import Vector, Matrix

W, D, H = 1.0, .75, .9          # 폭, 깊이, 팬이 놓이는 높이
BX, BY = .245, .02              # 화구 가운데(좌우, 앞뒤)
STEEL, BLACK, TRAY, BRASS = 0, 1, 2, 3

def mat(name, color, rough, metal=0):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.use_nodes = True
    b = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
    b.inputs["Base Color"].default_value = (*color, 1); b.inputs["Roughness"].default_value = rough; b.inputs["Metallic"].default_value = metal
    return m

class Part:
    """bmesh 하나에 도형을 더해 가며 만든다. 도형마다 모서리를 둥글게 깎는다."""
    def __init__(s): s.bm = bmesh.new()
    def _merge(s, bm, m, bevel, seg, mtx):
        if bevel:
            es = [e for e in bm.edges if len(e.link_faces) == 2 and e.calc_face_angle(0) > .6]
            bmesh.ops.bevel(bm, geom=es, offset=bevel, segments=seg, affect='EDGES', profile=.5, clamp_overlap=True)
        for f in bm.faces: f.material_index = m; f.smooth = True
        if mtx: bm.transform(mtx)
        me = bpy.data.meshes.new("_t"); bm.to_mesh(me); s.bm.from_mesh(me); bpy.data.meshes.remove(me); bm.free()
    def box(s, size, at, m=STEEL, bevel=.002, seg=2, mtx=None):
        bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1)
        bm.transform(Matrix.Translation(at) @ Matrix.Diagonal((*size, 1))); s._merge(bm, m, bevel, seg, mtx)
    def cyl(s, r, h, at, axis='Z', m=STEEL, n=16, bevel=.001, seg=1, r2=None, mtx=None):
        bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=n, radius1=r, radius2=r if r2 is None else r2, depth=h)
        R = {'Z': Matrix(), 'X': Matrix.Rotation(math.pi / 2, 4, 'Y'), 'Y': Matrix.Rotation(math.pi / 2, 4, 'X')}[axis]
        bm.transform(Matrix.Translation(at) @ R); s._merge(bm, m, bevel, seg, mtx)
    def lathe(s, prof, m, n=32, at=(0, 0, 0)):
        """prof: (반지름, 높이) 목록을 z축으로 돌린다. 반지름 0이면 한 점으로 모은다."""
        bm = bmesh.new(); rings = []
        for r, z in prof:
            rings.append([bm.verts.new((0, 0, z))] if r == 0 else [bm.verts.new((r * math.cos(2 * math.pi * k / n), r * math.sin(2 * math.pi * k / n), z)) for k in range(n)])
        for a, b in zip(rings, rings[1:]):
            for k in range(n):
                j = (k + 1) % n; q = [a[k % len(a)], a[j % len(a)], b[j % len(b)], b[k % len(b)]]
                q = list(dict.fromkeys(q))
                if len(q) > 2: bm.faces.new(q)
        bm.transform(Matrix.Translation(at)); s._merge(bm, m, 0, 0, None)
    def build(s, name, mats, sc, angle=35, planar=False):
        bmesh.ops.dissolve_degenerate(s.bm, edges=s.bm.edges, dist=1e-6)
        for e in s.bm.edges: e.smooth = len(e.link_faces) == 2 and e.calc_face_angle(0) < math.radians(angle)
        uv = s.bm.loops.layers.uv.new("UVMap")
        for f in s.bm.faces:
            n = f.normal; ax = max(range(3), key=lambda i: abs(n[i])); u, v = [i for i in range(3) if i != ax]
            if planar and abs(n[2]) > .3: u, v = 0, 1
            k = planar or 1
            for l in f.loops: l[uv].uv = (l.vert.co[u] / k + .5, l.vert.co[v] / k + .5)
        me = bpy.data.meshes.new(name); s.bm.to_mesh(me); s.bm.free()
        for m in mats: me.materials.append(m)
        ob = bpy.data.objects.new(name, me); sc.collection.objects.link(ob)
        w = ob.modifiers.new("WN", 'WEIGHTED_NORMAL'); w.keep_sharp = True
        return ob

def stove(mats, sc):
    P = Part(); leg = .042; top = H - .035   # 상판 테두리 윗면
    for x in (-1, 1):
        for y in (-1, 1):
            P.box((leg, leg, .72), (x * (W / 2 - leg / 2 - .012), y * (D / 2 - leg / 2 - .012), .40), bevel=.003)
            P.cyl(.017, .03, (x * (W / 2 - leg / 2 - .012), y * (D / 2 - leg / 2 - .012), .032), n=12)
            P.cyl(.024, .018, (x * (W / 2 - leg / 2 - .012), y * (D / 2 - leg / 2 - .012), .009), m=BLACK, n=12)
    P.box((W - .03, D - .03, .028), (0, 0, .185), bevel=.004)           # 아래 선반
    # 몸통. 위가 트인 상자라 옆판 넷과 우묵한 검은 받침으로 만든다
    bz, bh = top - .075, .15
    rim = .055
    P.box((W, rim, bh), (0, -D / 2 + rim / 2, bz), bevel=.006, seg=3)   # 앞판
    P.box((W, rim, bh), (0, D / 2 - rim / 2, bz), bevel=.006, seg=3)
    for x in (-1, 1): P.box((rim, D - 2 * rim, bh), (x * (W / 2 - rim / 2), 0, bz), bevel=.006, seg=3)
    P.box((W - 2 * rim + .004, D - 2 * rim + .004, .006), (0, 0, top - .062), m=BLACK, bevel=0)
    P.box((.03, D - 2 * rim + .002, .052), (0, 0, top - .036), m=BLACK, bevel=.003)   # 두 받침 사이 칸막이
    iw, id_ = W / 2 - rim, D / 2 - rim                                   # 안쪽 벽을 덮는 검은 판
    for y in (-1, 1): P.box((2 * iw - .002, .003, .056), (0, y * (id_ - .0035), top - .035), m=BLACK, bevel=0)
    for x in (-1, 1): P.box((.003, 2 * id_ - .012, .056), (x * (iw - .0035), 0, top - .035), m=BLACK, bevel=0)
    # 뒤쪽 낮은 턱
    P.box((W - .004, .018, .05), (0, D / 2 - .011, top + .022), bevel=.004)
    for s in (-1, 1):
        cx = s * BX
        # 무쇠 버너
        P.lathe([(.052, top - .062), (.052, top - .046), (.040, top - .040), (.040, top - .030), (.047, top - .028), (.047, top - .020), (.036, top - .016), (0, top - .016)], BLACK, 24, (cx, BY, 0))
        # 삼발이. 네모 테두리와 가운데를 향한 살 여섯
        gw, gd, t = .392, .56, .014
        for y in (-1, 1): P.box((gw, t, .022), (cx, BY - .02 + y * (gd / 2 - t / 2), top - .012), m=BLACK, bevel=.002, seg=1)
        for x in (-1, 1): P.box((t, gd - 2 * t, .022), (cx + x * (gw / 2 - t / 2), BY - .02, top - .012), m=BLACK, bevel=.002, seg=1)
        for k in range(8):
            a = math.pi / 4 * k; dx, dy = math.cos(a), math.sin(a)
            tx = (gw / 2 - t) / abs(dx) if abs(dx) > 1e-3 else 9; ty = ((gd / 2 - t) + (.02 if dy < 0 else -.02) * -1) / abs(dy) if abs(dy) > 1e-3 else 9
            r1 = min(tx, ty); r0 = .062; L = r1 - r0 + .004
            M = Matrix.Translation((cx, BY, 0)) @ Matrix.Rotation(a, 4, 'Z')
            P.box((L, .011, .024), (r0 + L / 2, 0, top - .009 + .001 * (k % 2)), m=BLACK, bevel=.002, seg=1, mtx=M)
            P.box((.075, .013, .034), (r0 + .0375, 0, H - .017 - .0002 * (k % 2)), m=BLACK, bevel=.002, seg=1, mtx=M)  # 팬을 받치는 턱
        # 레버 받침판
        P.cyl(.031, .006, (cx, -D / 2 - .002, bz + .012), 'Y', n=24, bevel=.0015)
        P.cyl(.013, .022, (cx, -D / 2 - .012, bz + .012), 'Y', n=16)
    # 앞쪽 가스관과 받침, 양 끝 마개
    P.cyl(.013, W + .02, (0, -D / 2 - .035, bz - .052), 'X', n=16, bevel=0)
    for x in (-1, 1):
        P.box((.02, .046, .02), (x * (W / 2 - .06), -D / 2 - .016, bz - .052), bevel=.002, seg=1)
        P.cyl(.019, .03, (x * (W / 2 + .012), -D / 2 - .035, bz - .052), 'X', n=12)
        P.cyl(.016, .022, (x * (W / 2 + .034), -D / 2 - .035, bz - .052), 'X', m=BLACK, n=12)
    return P.build("SM_Equip_GasStove", mats, sc)

def lever(mats, sc):
    """원점은 회전축 앞면. 꺼짐은 옆으로 누운 모양이고 게임에서 90도 돌려 켠다."""
    P = Part()
    P.cyl(.0105, .0115, (0, -.00575, 0), 'Y', m=0, n=16)
    P.box((.062, .007, .013), (.028, -.0115, 0), m=1, bevel=.0025, seg=2)
    P.cyl(.0078, .0095, (.059, -.0115, 0), 'Y', m=1, n=12, bevel=.0015)
    return P.build("SM_Equip_GasStoveLever", mats, sc)

def flame(mats, sc, n=22, r=.043):
    """버너 둘레의 파란 불꽃. 원점은 버너 구멍 높이. UV의 V가 아래에서 위로 간다."""
    bm = bmesh.new(); uv = bm.loops.layers.uv.new("UVMap")
    for k in range(n):
        a = 2 * math.pi * (k + .5) / n; o = Vector((math.cos(a), math.sin(a), 0)); t = Vector((-o.y, o.x, 0)); h = .022 + .004 * (k % 3); w = .0052
        path = [(r, 0, w), (r + .012, h * .35, w * 1.15), (r + .017, h * .72, w * .7), (r + .018, h, 0)]
        for q in (t, (o + Vector((0, 0, .5))).normalized()):
            prev = None
            for i, (rr, z, ww) in enumerate(path):
                c = o * rr + Vector((0, 0, z)); v = i / 3
                cur = [bm.verts.new(c)] if ww == 0 else [bm.verts.new(c - q * ww), bm.verts.new(c + q * ww)]
                if prev:
                    f = bm.faces.new(prev + cur[::-1])
                    us = [(0, pv), (1, pv)] + ([(.5, v)] if len(cur) == 1 else [(1, v), (0, v)])
                    for l, u in zip(f.loops, us): l[uv].uv = u
                prev = cur; pv = v
    me = bpy.data.meshes.new("SM_Equip_GasStoveFlame"); bm.to_mesh(me); bm.free(); me.materials.append(mats[0])
    ob = bpy.data.objects.new("SM_Equip_GasStoveFlame", me); sc.collection.objects.link(ob); return ob

def pan(mats, sc):
    """양수 팬. 안쪽 바닥 반지름 13cm, 윗지름 34cm, 손잡이는 좌우(X)."""
    P = Part(); n = 24; t = .003
    P.lathe([(0, 0), (.128, 0), (.140, .006), (.163, .046), (.170, .050), (.169, .0525), (.161, .0485), (.137, .0085), (.127, t), (0, t)], 0, n)
    for s in (-1, 1):
        M = Matrix() if s > 0 else Matrix.Rotation(math.pi, 4, 'Z')
        for y in (-1, 1):
            P.box((.050, .008, .010), (.186, y * .040, .0545), m=0, bevel=.0015, seg=1, mtx=M @ Matrix.Translation((.186, y * .04, .0545)) @ Matrix.Rotation(math.radians(-14), 4, 'Y') @ Matrix.Translation((-.186, -y * .04, -.0545)))
            P.cyl(.0052, .003, (.1605, y * .017, .0405), 'X', m=2, n=8, bevel=0, mtx=M)
        P.cyl(.0135, .074, (.208, 0, .061), 'Y', m=1, n=12, bevel=.003, seg=1, mtx=M)
    return P.build("SM_Tool_FryPan", mats, sc, angle=24, planar=.36)

def main():
    sc = bpy.data.scenes.get("가스 화구") or bpy.data.scenes.new("가스 화구")
    for o in list(sc.collection.objects): bpy.data.objects.remove(o)
    steel = mat("M_Steel_Brushed", (.48, .50, .52), .5, 1); black = mat("M_Iron_Black", (.02, .02, .022), .6, .3); tray = mat("M_Steel_Tray", (.48, .5, .52), .45, 1)
    knob = mat("M_Lever_Brass", (.78, .5, .1), .45); fl = mat("M_FX_GasFlame", (.1, .3, 1), 1); coat = mat("M_Tool_FryPan", (.018, .017, .017), .5); wood = mat("M_Wood_Dark", (.26, .08, .03), .5)
    a = stove([steel, black], sc); b = lever([steel, knob], sc); c = flame([fl], sc); d = pan([coat, wood, steel], sc)
    b.location = (.0, -1.0, 0); c.location = (.3, -1, 0); d.location = (0, -1.4, 0)
    return sc, [a, b, c, d]
