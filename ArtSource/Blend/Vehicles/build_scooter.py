# VARCO로 뽑은 스쿠터를 실제 크기로 다듬어 바퀴를 나누고, 뒤 짐칸에 얹는 음식 통(몸통과 뚜껑)을 만드는 스크립트. RiderWork 씬에서 돌린다
import bpy, bmesh, math
from mathutils import Vector, Matrix

S = bpy.data.scenes["RiderWork"]
OUT = bpy.data.collections.get("Scooter") or bpy.data.collections.new("Scooter")
if OUT.name not in S.collection.children: S.collection.children.link(OUT)

def fresh(n):
    o = bpy.data.objects.get(n)
    if o: bpy.data.objects.remove(o, do_unlink=True)

def put(name, me, loc=(0, 0, 0)):
    fresh(name); ob = bpy.data.objects.new(name, me); ob.location = loc; OUT.objects.link(ob); return ob

def scooter(length=1.90):
    src = bpy.data.objects["remesh"]
    bm = bmesh.new(); bm.from_mesh(src.data); bm.transform(src.matrix_world)
    ys = [v.co.y for v in bm.verts]; k = length / (max(ys) - min(ys))
    bmesh.ops.scale(bm, vec=(k, k, k), verts=bm.verts)
    # 받침대 말고 바퀴 바닥을 땅에 댄다
    front = [v.co for v in bm.verts if v.co.y < min(ys) * k + 0.45 and abs(v.co.x) < 0.08]
    z0 = min(c.z for c in front); y0 = (min(ys) + max(ys)) * k / 2
    bmesh.ops.translate(bm, vec=(0, -y0, -z0), verts=bm.verts)
    return bm

def info(bm):
    for a, b in ((-0.95, -0.40), (0.35, 0.95)):
        c = [v.co for v in bm.verts if a < v.co.y < b and v.co.z < 0.06 and abs(v.co.x) < 0.07]
        print("바닥 닿는 곳", a, round(min(x.y for x in c), 3), round(max(x.y for x in c), 3), min(x.z for x in c))
    for y in (-0.95, 0.95):
        pass
    hi = sorted((v.co.z, v.co.y, v.co.x) for v in bm.verts)
    print("맨 위", hi[-1], "받침 바닥", hi[0])
    for name, f in (("안장", lambda c: abs(c.x) < 0.03 and 0.0 < c.y < 0.35), ("짐칸", lambda c: c.y > 0.60 and c.z > 0.70), ("발판", lambda c: abs(c.x) < 0.05 and -0.30 < c.y < -0.1), ("손잡이", lambda c: abs(c.x) > 0.27 and 0.85 < c.z < 1.05)):
        c = [v.co for v in bm.verts if f(v.co)]
        if c: print(name, [(round(min(x[i] for x in c), 3), round(max(x[i] for x in c), 3)) for i in range(3)])

AXLES = {"Front": (-0.688, 0.262), "Rear": (0.606, 0.262)}
BOX_Y, BOX_Z = 0.800, 0.884      # 음식 통 바닥 가운데
BOX = (0.46, 0.44, 0.36)         # 몸통 폭, 깊이, 높이
LID = 0.055

def mat(n, color):
    m = bpy.data.materials.get(n) or bpy.data.materials.new(n)
    next(x for x in m.node_tree.nodes if x.type == "BSDF_PRINCIPLED").inputs["Base Color"].default_value = color
    m.diffuse_color = color
    return m

def decimate(ob, tris):
    m = ob.modifiers.new("d", "DECIMATE"); m.ratio = min(1, tris / len(ob.data.polygons)); m.use_collapse_triangulate = True
    bpy.context.view_layer.update()
    me = bpy.data.meshes.new_from_object(ob.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    ob.modifiers.clear(); ob.data = me

def split():
    bm = scooter(); src = bpy.data.objects["remesh"].data
    def part(keep):
        b = bm.copy(); bmesh.ops.delete(b, geom=[f for f in b.faces if not keep(f)], context="FACES")
        return b
    def wheel(f, half=0.046):
        for n, (y, z) in AXLES.items():
            if all(math.hypot(v.co.y - y, v.co.z - z) < 0.215 and abs(v.co.x) < (half if math.hypot(v.co.y - y, v.co.z - z) > 0.12 else 0.036) for v in f.verts): return n
        return None
    names = {f.index: wheel(f) for f in bm.faces}
    for n, tris in (("Body", 7600), ("Front", 1100), ("Rear", 1100)):
        b = part(lambda f: names[f.index] == (None if n == "Body" else n))
        loc = (0, 0, 0) if n == "Body" else (0, AXLES[n][0], AXLES[n][1])
        bmesh.ops.translate(b, vec=[-c for c in loc], verts=b.verts)
        me = bpy.data.meshes.new("m"); b.to_mesh(me); b.free(); me.materials.append(src.materials[0])
        ob = put("SM_Veh_Scooter" + ("" if n == "Body" else "Wheel" + n), me, loc)
        decimate(ob, tris); ob.data.name = ob.name
        for p in ob.data.polygons: p.use_smooth = True
    bm.free()

def uv_box(bm, half_w, half_d, bottom, height, lid):
    """겉면을 옆 둘, 뒤, 뚜껑 윗면 네 칸(칸마다 0.5m)에 나눠 편다"""
    lay = bm.loops.layers.uv.verify()
    for f in bm.faces:
        n = f.normal
        for l in f.loops:
            c = l.vert.co
            if abs(n.z) > 0.7: cell, p, q = (1, 1), c.x + 0.25, c.y - BOX_Y + 0.25
            elif lid: cell, p, q = (1, 1), 0.012, 0.012
            elif abs(n.x) >= abs(n.y): cell, p, q = ((0, 0) if n.x < 0 else (1, 0)), (-(c.y - BOX_Y) if n.x < 0 else (c.y - BOX_Y)) + 0.25, c.z - bottom + 0.05
            else: cell, p, q = (0, 1), (-c.x if n.y > 0 else c.x) + 0.25, c.z - bottom + 0.05
            l[lay].uv = ((cell[0] + min(max(p / 0.5, 0.01), 0.99)) / 2, (cell[1] + min(max(q / 0.5, 0.01), 0.99)) / 2)

def cuboid(bm, lo, hi, mi, bevel=0.0, seg=2):
    r = bmesh.ops.create_cube(bm, size=1)["verts"]
    for v in r: v.co = Vector([(lo[i] + hi[i]) / 2 + v.co[i] * (hi[i] - lo[i]) for i in range(3)])
    fs = {f for v in r for f in v.link_faces}
    if bevel:
        out = bmesh.ops.bevel(bm, geom=list({e for f in fs for e in f.edges}), offset=bevel, segments=seg, affect="EDGES", profile=0.5)
        fs = set(out["faces"]) | {f for f in fs if f.is_valid}
    for f in fs: f.material_index = mi; f.smooth = True
    return fs

def food_box():
    w, d, h = BOX; y0, y1 = BOX_Y - d / 2, BOX_Y + d / 2; z0, z1 = BOX_Z, BOX_Z + h
    mats = [mat("scooter_box", (0.1, 0.75, 0.65, 1)), mat("scooter_boxin", (0.7, 0.72, 0.74, 1)), mat("rider_dark", (0.02, 0.02, 0.022, 1))]
    # 몸통: 둥근 상자의 윗면을 떼고 안쪽 벽과 바닥을 만든다
    bm = bmesh.new()
    cuboid(bm, (-w / 2, y0, z0), (w / 2, y1, z1 + 0.05), 0, 0.022, 3)
    bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, 0, z1), plane_no=(0, 0, 1), clear_outer=True)
    rim = [e for e in bm.edges if e.is_boundary]
    r = bmesh.ops.extrude_edge_only(bm, edges=rim)
    vs = [g for g in r["geom"] if isinstance(g, bmesh.types.BMVert)]
    for v in vs: v.co.x *= (w / 2 - 0.022) / (w / 2); v.co.y = BOX_Y + (v.co.y - BOX_Y) * (d / 2 - 0.022) / (d / 2)
    for f in [g for g in r["geom"] if isinstance(g, bmesh.types.BMFace)]: f.material_index = 2
    e2 = [e for e in bm.edges if e.is_boundary]
    r = bmesh.ops.extrude_edge_only(bm, edges=e2)
    for v in [g for g in r["geom"] if isinstance(g, bmesh.types.BMVert)]: v.co.z = z0 + 0.022
    for f in [g for g in r["geom"] if isinstance(g, bmesh.types.BMFace)]: f.material_index = 1
    fill = bmesh.ops.holes_fill(bm, edges=[e for e in bm.edges if e.is_boundary], sides=0)
    for f in fill["faces"]: f.material_index = 1
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.normal_update()
    uv_box(bm, w / 2, d / 2, z0, h, False)
    # 짐칸에 얹는 받침판, 뒤 걸쇠, 옆 손잡이
    cuboid(bm, (-0.17, BOX_Y - 0.17, z0 - 0.022), (0.17, BOX_Y + 0.15, z0 + 0.004), 2, 0.004, 1)
    for x in (-0.10, 0.10): cuboid(bm, (x - 0.018, y1 - 0.004, z1 - 0.075), (x + 0.018, y1 + 0.012, z1 - 0.012), 2, 0.003, 1)
    bm.normal_update()
    me = bpy.data.meshes.new("SM_Veh_ScooterBox"); bm.to_mesh(me); bm.free()
    for m in mats: me.materials.append(m)
    put("SM_Veh_ScooterBox", me)
    # 뚜껑: 축은 안장 쪽 위 모서리
    bm = bmesh.new()
    cuboid(bm, (-w / 2 - 0.008, y0 - 0.008, z1 - 0.004), (w / 2 + 0.008, y1 + 0.008, z1 + LID), 0, 0.020, 3)
    bm.normal_update(); uv_box(bm, w / 2, d / 2, z1, LID, True)
    for f in bm.faces:
        if f.normal.z < -0.9: f.material_index = 1
    cuboid(bm, (-0.055, y1 + 0.002, z1 + 0.014), (0.055, y1 + 0.024, z1 + 0.032), 2, 0.004, 1)
    hinge = Vector((0, y0, z1)); bmesh.ops.translate(bm, vec=-hinge, verts=bm.verts)
    me = bpy.data.meshes.new("SM_Veh_ScooterBoxLid"); bm.to_mesh(me); bm.free()
    for m in mats: me.materials.append(m)
    put("SM_Veh_ScooterBoxLid", me, hinge)

def phone():
    """왼쪽 손잡이 옆에 단 휴대폰 거치대"""
    bm = bmesh.new()
    cuboid(bm, (-0.040, -0.006, -0.082), (0.040, 0.006, 0.082), 0, 0.004, 1)
    cuboid(bm, (-0.012, -0.05, -0.012), (0.012, 0.0, 0.012), 0, 0.003, 1)
    fs = [bm.faces.new([bm.verts.new(p) for p in ((-0.035, 0.0078, -0.076), (0.035, 0.0078, -0.076), (0.035, 0.0078, 0.076), (-0.035, 0.0078, 0.076))])]
    bm.normal_update()
    if fs[0].normal.y < 0: fs[0].normal_flip()
    lay = bm.loops.layers.uv.verify(); fs[0].material_index = 1
    for l in fs[0].loops: l[lay].uv = (0.5 - l.vert.co.x / 0.07, 0.5 + l.vert.co.z / 0.152)
    bm.transform(Matrix.Translation((0.118, -0.31, 1.105)) @ Matrix.Rotation(math.radians(35), 4, "X"))
    me = bpy.data.meshes.new("SM_Veh_ScooterPhone"); bm.to_mesh(me); bm.free()
    me.materials.append(mat("rider_dark", (0.02, 0.02, 0.022, 1))); me.materials.append(mat("scooter_screen", (0.8, 0.85, 0.9, 1)))
    put("SM_Veh_ScooterPhone", me)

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
    split(); food_box(); phone()
    for o in OUT.objects:
        tidy(o); o.data.calc_loop_triangles(); print(o.name, len(o.data.loop_triangles), [round(x, 3) for x in o.dimensions], [round(x, 3) for x in o.location])
