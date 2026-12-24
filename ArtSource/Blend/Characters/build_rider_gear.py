# 배달 기사가 입는 재킷, 조끼, 장갑, 무릎 보호대, 헬멧을 손님 캐릭터 몸에 맞춰 만드는 스크립트. RiderWork 씬에서 돌린다
import bpy, bmesh, math
from mathutils import Vector
from mathutils.bvhtree import BVHTree

S = bpy.data.scenes["RiderWork"]
OUT = bpy.data.collections.get("RiderGear") or bpy.data.collections.new("RiderGear")
if OUT.name not in S.collection.children: S.collection.children.link(OUT)

def fresh(name):
    old = bpy.data.objects.get(name)
    if old: bpy.data.objects.remove(old, do_unlink=True)

def put(name, bm):
    fresh(name)
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    ob = bpy.data.objects.new(name, me); OUT.objects.link(ob)
    return ob

def ref(name):
    """월드 좌표로 옮긴 몸 메시"""
    ob = bpy.data.objects[name]
    bm = bmesh.new(); bm.from_mesh(ob.data); bm.transform(ob.matrix_world)
    if ob.matrix_world.determinant() < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0008)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.normal_update()
    return bm

def apply_mods(ob):
    S.view_layers[0].update()
    dg = bpy.context.evaluated_depsgraph_get()
    me = bpy.data.meshes.new_from_object(ob.evaluated_get(dg))
    ob.modifiers.clear(); old = ob.data; ob.data = me; bpy.data.meshes.remove(old)

WRIST = 0.605

def cut(bm, co, no):
    bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=co, plane_no=no, clear_outer=True)

def close(bm):
    bmesh.ops.holes_fill(bm, edges=[e for e in bm.edges if e.is_boundary], sides=0)
    bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.normal_update()

def uv_front_back(ob):
    """앞면은 위 칸, 뒷면은 아래 칸에 정면으로 비춰 편다. 1024 그림에서 1m가 800px이다"""
    me = ob.data
    lay = me.uv_layers.get("UVMap") or me.uv_layers.new(name="UVMap")
    for p in me.polygons:
        front = p.normal.y <= 0.0
        for li in p.loop_indices:
            v = me.vertices[me.loops[li].vertex_index].co
            x = v.x if front else -v.x
            u = 0.5 + x * 800 / 1024
            w = (v.z - 0.93) * 800 / 1024
            lay.data[li].uv = (u, min(max(w, 0.004), 0.496) + (0.5 if front else 0.0))
        p.use_smooth = True

def garment(name, parts, grow, voxel, tris, smooth):
    """몸 조각을 닫고 부풀려 하나로 합친 뒤 옷 모양으로 다듬는다"""
    all_bm = bmesh.new()
    for bm, extra in parts:
        close(bm)
        for v in bm.verts: v.co += v.normal * (grow + extra)
        me = bpy.data.meshes.new("tmp"); bm.to_mesh(me); bm.free(); all_bm.from_mesh(me); bpy.data.meshes.remove(me)
    ob = put(name, all_bm)
    m = ob.modifiers.new("r", "REMESH"); m.mode = "VOXEL"; m.voxel_size = voxel; m.use_smooth_shade = True
    m = ob.modifiers.new("s", "SMOOTH"); m.factor = 0.5; m.iterations = smooth
    apply_mods(ob)
    m = ob.modifiers.new("d", "DECIMATE"); m.ratio = min(1.0, tris / max(1, sum(len(p.vertices) - 2 for p in ob.data.polygons)))
    apply_mods(ob)
    return ob

def ring(bm, cx, cy, z, rx, ry, seg=20):
    return [bm.verts.new((cx + math.cos(a) * rx, cy + math.sin(a) * ry, z)) for a in [math.tau * i / seg for i in range(seg)]]

def loft(bm, rings, closed=True):
    n = len(rings[0])
    for a, b in zip(rings, rings[1:]):
        for i in range(n): bm.faces.new((a[i], a[(i + 1) % n], b[(i + 1) % n], b[i]))

def collar(ob, cx, cy, z, rx, ry):
    """목을 두르는 선 깃. 두께가 있고 위가 살짝 벌어진다"""
    bm = bmesh.new(); bm.from_mesh(ob.data)
    rs = [ring(bm, cx, cy + dy, z + h, rx + d, ry + d) for h, d, dy in
          ((-0.03, 0.016, 0), (0.012, 0.008, -0.002), (0.040, 0.010, -0.006), (0.044, 0.006, -0.006), (0.040, 0.001, -0.006), (-0.01, 0.0, -0.002))]
    loft(bm, rs)
    for r in rs:
        for v in r:  # 뒤가 높고 앞이 낮다
            v.co.z += (v.co.y - cy) * 0.28
    bm.to_mesh(ob.data); bm.free()

def body(tag):
    x = "m" if tag == "M" else "f"
    t = "npc_csl_tshirt_00%s_lod0" % x; a = "npc_hmn_01%s_arms2_lod0" % x; h = "npc_hmn_01%s_head2_lod0" % x
    find = lambda n: next(o.name for o in bpy.data.collections["ref" + tag].objects if o.name.split(".")[0] == n)
    return find(t), find(a), find(h)

def neck(head):
    """목 둘레 가운데와 반지름(깃 높이에서)"""
    bm = ref(head); zs = min(v.co.z for v in bm.verts)
    ring_v = [v.co for v in bm.verts if zs + 0.05 < v.co.z < zs + 0.10]
    cx = 0.0; ys = [c.y for c in ring_v]; xs = [abs(c.x) for c in ring_v]
    out = (cx, (min(ys) + max(ys)) / 2, zs + 0.075, max(xs), (max(ys) - min(ys)) / 2); bm.free()
    return out

def make_clothes(tag):
    t, a, h = body(tag)
    shirt = ref(t); arms = ref(a)
    cut(arms, (WRIST, 0, 0), (1, 0, 0)); cut(arms, (-WRIST, 0, 0), (-1, 0, 0))
    print(tag, "티셔츠 z", min(v.co.z for v in shirt.verts), max(v.co.z for v in shirt.verts), "팔 x", max(v.co.x for v in arms.verts))
    jacket = garment("SM_Char_Rider%sJacket" % tag, [(shirt, 0.0), (arms, 0.006)], 0.010, 0.011, 1900, 3)
    cx, cy, cz, rx, ry = neck(h); print(tag, "목", cx, cy, cz, rx, ry)
    collar(jacket, cx, cy, cz, rx + 0.006, ry + 0.006); uv_front_back(jacket)
    shirt = ref(t)
    cut(shirt, (0.205, 0, 0), (1, 0, 0)); cut(shirt, (-0.205, 0, 0), (-1, 0, 0))
    vest = garment("SM_Char_Rider%sVest" % tag, [(shirt, 0.0)], 0.013, 0.010, 1000, 2)
    uv_front_back(vest)
    # 장갑
    hands = ref(a)
    bmesh.ops.delete(hands, geom=[f for f in hands.faces if abs(f.calc_center_median().x) < WRIST - 0.03], context="FACES")
    for v in hands.verts: v.co += v.normal * 0.0035
    glove = put("SM_Char_Rider%sGloves" % tag, hands)
    m = glove.modifiers.new("d", "DECIMATE"); m.ratio = 0.8; apply_mods(glove)
    uv_front_back(glove)

def knee():
    """무릎과 정강이를 덮는 보호대. 바지 앞면에 맞춘 휜 판이다"""
    name = next(o.name for o in bpy.data.collections["refM"].objects if o.name.startswith("npc_csl_pants_00m_lod0"))
    pants = ref(name); tree = BVHTree.FromBMesh(pants); pants.free()
    bm = bmesh.new()
    for side in (-1, 1):
        cx = side * 0.125
        rows, cols = 8, 7; grid = []
        for r in range(rows + 1):
            z = 0.60 - 0.28 * r / rows; row = []
            wide = 0.058 if r < 4 else 0.046
            if r in (0, rows): wide *= 0.75
            for c in range(cols + 1):
                x = cx + wide * (c / cols * 2 - 1)
                hit = tree.ray_cast(Vector((x, -1, z)), Vector((0, 1, 0)))[0]
                y = hit.y if hit else -0.02
                bulge = 0.016 * math.exp(-((z - 0.52) / 0.045) ** 2) * (1 - (c / cols * 2 - 1) ** 2)
                row.append((x, min(y, 0.06) - 0.012 - bulge, z))
            grid.append(row)
        vs = [[bm.verts.new(p) for p in row] for row in grid]
        for r in range(rows):
            for c in range(cols): bm.faces.new((vs[r][c], vs[r + 1][c], vs[r + 1][c + 1], vs[r][c + 1]))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    if sum(f.normal.y for f in bm.faces) > 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    ob = put("SM_Char_RiderKnee", bm)
    m = ob.modifiers.new("t", "SOLIDIFY"); m.thickness = 0.009; m.offset = -1
    m = ob.modifiers.new("b", "BEVEL"); m.width = 0.003; m.segments = 1; m.limit_method = "ANGLE"
    apply_mods(ob)
    me = ob.data; lay = me.uv_layers.new(name="UVMap")
    for p in me.polygons:
        p.use_smooth = True
        for li in p.loop_indices:
            v = me.vertices[me.loops[li].vertex_index].co
            lay.data[li].uv = ((abs(v.x) - 0.06) / 0.14, (v.z - 0.31) / 0.30)

# ---------------- 헬멧 ----------------
HC = None
def head_center():
    bm = ref(body("M")[2]); top = max(v.co.z for v in bm.verts)
    ys = [v.co.y for v in bm.verts if v.co.z > top - 0.16]; c = Vector((0, (min(ys) + max(ys)) / 2 + 0.004, top - 0.115)); bm.free()
    return c

def shell_point(c, az, el, grow=0.0):
    """앞(-Y)이 방위각 0인 헬멧 겉면 점. 뒤가 조금 길고 아래로 갈수록 곧게 선다"""
    x, y, z = math.sin(az) * math.cos(el), -math.cos(az) * math.cos(el), math.sin(el)
    rx, ry, rz = 0.137 + grow, (0.158 if y < 0 else 0.166) + grow, 0.150 + grow
    if el < 0:
        # 아래쪽은 원통처럼 내려온다
        k = math.cos(el) ** 0.45; x, y = math.sin(az) * k, -math.cos(az) * k
    return c + Vector((x * rx, y * ry, z * rz))

def patch(bm, c, azs, els, grow, skip=None, uvs=None):
    vs = {}
    n = len(azs)
    for i, az in enumerate(azs):
        for j, el in enumerate(els): vs[i, j] = bm.verts.new(shell_point(c, az, el, grow))
    lay = bm.loops.layers.uv.verify()
    for i in range(n - 1):
        for j in range(len(els) - 1):
            if skip and skip((azs[i] + azs[i + 1]) / 2, (els[j] + els[j + 1]) / 2): continue
            f = bm.faces.new((vs[i, j], vs[i + 1, j], vs[i + 1, j + 1], vs[i, j + 1])); f.smooth = True
            for l, (a, b) in zip(f.loops, ((i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1))):
                l[lay].uv = (azs[a] / math.tau + 0.5, (els[b] + math.pi / 2) / math.pi)
    return vs

def rad(xs): return [math.radians(x) for x in xs]

def helmet(name, low, high, half):
    """low~high 높이, 좌우 half도까지 앞이 트인 헬멧"""
    bm = bmesh.new(); c = HC
    azs = rad(sorted(set([-180, -165, -150, -135, -120, -105, 105, 120, 135, 150, 165, 180] + [half * k / 5 for k in range(-5, 6)] + [-(half + 105) / 2, (half + 105) / 2])))
    els = rad(sorted(set([-52, -40, low, (low + high) / 2, high, 32, 46, 60, 74, 87])))
    L, H, A = math.radians(low), math.radians(high), math.radians(half)
    open_ = lambda az, el: abs(az) < A and L < el < H
    # 목 앞쪽은 턱 높이에서 끊는다
    skip = lambda az, el: open_(az, el)
    patch(bm, c, azs, els, 0.0, skip)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0004)
    # 트인 곳 모서리를 둥글린다
    for v in bm.verts:
        d = v.co - c; az = math.atan2(d.x, -d.y)
        if abs(abs(az) - A) < 0.02 and (abs(v.co.z - shell_point(c, A, H).z) < 0.004 or (low > -50 and abs(v.co.z - shell_point(c, A, L).z) < 0.004)):
            v.co = shell_point(c, math.copysign(A - 0.10, az), (H - 0.07) if v.co.z > c.z - 0.02 else (L + 0.07))
    top = [e for e in bm.edges if e.is_boundary and all(v.co.z > c.z + 0.14 for v in e.verts)]
    if top: bmesh.ops.holes_fill(bm, edges=top, sides=0)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    if sum((f.calc_center_median() - c).dot(f.normal) for f in bm.faces) < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    ob = put(name, bm)
    ob.data.materials.append(mat("rider_shell")); ob.data.materials.append(mat("rider_dark"))
    m = ob.modifiers.new("t", "SOLIDIFY"); m.thickness = 0.022; m.offset = -1; m.material_offset = 1; m.material_offset_rim = 1
    m = ob.modifiers.new("b", "BEVEL"); m.width = 0.005; m.segments = 2; m.limit_method = "ANGLE"; m.angle_limit = math.radians(50); m.material = 1
    apply_mods(ob)
    bm = bmesh.new(); bm.from_mesh(ob.data)
    # 옆 나사와 턱끈
    for s in (-1, 1):
        p = shell_point(c, math.radians(s * 92), math.radians(4), 0.0)
        r = bmesh.ops.create_cone(bm, cap_ends=True, segments=14, radius1=0.019, radius2=0.015, depth=0.012)
        for v in r["verts"]: v.co = Vector((v.co.z * s, v.co.y, v.co.x)) + p
        for f in {f for v in r["verts"] for f in v.link_faces}: f.material_index = 1
    pts = [shell_point(c, math.radians(a), math.radians(-40), -0.018) for a in (-88, 88)]
    mid = c + Vector((0, -0.075, -0.150))
    prev = None
    for k in range(9):
        t = k / 8; p = pts[0] * (1 - t) ** 2 + mid * 2 * t * (1 - t) + pts[1] * t ** 2
        p.z -= 0.035 * math.sin(math.pi * t); w = Vector((0, 0.009, 0)); d = Vector((0, 0, 0.0025))
        cur = [bm.verts.new(p + q) for q in (w + d, -w + d, -w - d, w - d)]
        if prev:
            for i in range(4):
                f = bm.faces.new((prev[i], prev[(i + 1) % 4], cur[(i + 1) % 4], cur[i])); f.material_index = 1; f.smooth = True
        prev = cur
    bmesh.ops.recalc_face_normals(bm, faces=[f for f in bm.faces if f.material_index == 1 and len(f.verts) == 4 and f.calc_area() < 0.0008])
    bm.to_mesh(ob.data); bm.free()
    return ob

def visor(name, low, high, half, lift):
    """헬멧 앞을 덮는 투명한 바람막이. lift도만큼 위로 젖힌다"""
    bm = bmesh.new()
    azs = rad([half * k / 7 for k in range(-7, 8)]); els = rad([low + (high - low) * k / 4 for k in range(5)])
    patch(bm, HC, azs, els, 0.007)
    axis = HC + Vector((0, 0, math.sin(math.radians(4)) * 0.15)); a = math.radians(lift)
    for v in bm.verts:
        d = v.co - axis; v.co = axis + Vector((d.x * (1 + 0.0010 * lift), (d.y * math.cos(a) + d.z * math.sin(a)) * (1 + 0.0014 * lift), (-d.y * math.sin(a) + d.z * math.cos(a)) * (1 + 0.0014 * lift)))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    if sum((f.calc_center_median() - HC).dot(f.normal) for f in bm.faces) < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    ob = put(name, bm); ob.data.materials.append(mat("rider_visor"))
    m = ob.modifiers.new("t", "SOLIDIFY"); m.thickness = 0.0025; m.offset = 1; apply_mods(ob)
    for p in ob.data.polygons: p.use_smooth = True
    return ob

def mat(n):
    m = bpy.data.materials.get(n) or bpy.data.materials.new(n)
    c = {"rider_shell": (0.1, 0.75, 0.65, 1), "rider_dark": (0.02, 0.02, 0.022, 1), "rider_visor": (0.1, 0.12, 0.14, 1), "rider_cloth": (0.2, 0.7, 0.62, 1)}[n]
    p = next(x for x in m.node_tree.nodes if x.type == "BSDF_PRINCIPLED"); p.inputs["Base Color"].default_value = c
    if n == "rider_visor": p.inputs["Alpha"].default_value = 0.35
    m.diffuse_color = c
    return m

def tidy(ob):
    """떨어진 점과 선을 지우고, 뒤집힌 닫힌 조각을 바로잡고, 넓이가 없는 UV 면을 그 자리에서 아주 조금 펼친다"""
    bm = bmesh.new(); bm.from_mesh(ob.data)
    bmesh.ops.delete(bm, geom=[e for e in bm.edges if not e.link_faces], context="EDGES")
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS")
    left = set(bm.faces)
    while left:
        part, stack = set(), [left.pop()]
        while stack:
            f = stack.pop(); part.add(f)
            for e in f.edges:
                for g in e.link_faces:
                    if g in left: left.discard(g); stack.append(g)
        if all(len(e.link_faces) == 2 for f in part for e in f.edges):
            vol = sum(f.calc_center_median().dot(f.normal) * f.calc_area() for f in part)
            if vol < 0: bmesh.ops.reverse_faces(bm, faces=list(part))
    lay = bm.loops.layers.uv.verify()
    for f in bm.faces:
        uv = [l[lay].uv.copy() for l in f.loops]
        if abs(sum(uv[i].x * uv[i - 1].y - uv[i - 1].x * uv[i].y for i in range(len(uv)))) > 2e-7: continue
        c = sum(uv, uv[0] * 0) / len(uv); o = f.calc_center_median(); t = f.calc_tangent_edge(); b = f.normal.cross(t); r = max((l.vert.co - o).length for l in f.loops) or 1.0
        for l in f.loops:
            d = l.vert.co - o; l[lay].uv = (min(max(c.x, 0.004), 0.996) + d.dot(t) / r * 0.003, min(max(c.y, 0.004), 0.996) + d.dot(b) / r * 0.003)
    bm.to_mesh(ob.data); bm.free()

def run():
    global HC
    HC = head_center(); print("머리", HC)
    for t in "MF": make_clothes(t)
    knee()
    for o in OUT.objects:
        if not o.data.materials: o.data.materials.append(mat("rider_dark" if "Glove" in o.name or "Knee" in o.name else "rider_cloth"))
    helmet("SM_Char_RiderHelmetOpen", -52, 20, 66); visor("SM_Char_RiderVisorDown", -34, 24, 84, 0); visor("SM_Char_RiderVisorUp", -34, 24, 84, 52)
    helmet("SM_Char_RiderHelmetFull", -18, 20, 62); visor("SM_Char_RiderVisorFull", -20, 23, 78, 0)
    for o in OUT.objects:
        tidy(o); o.data.calc_loop_triangles(); print(o.name, len(o.data.loop_triangles), [round(x, 3) for x in o.dimensions])
