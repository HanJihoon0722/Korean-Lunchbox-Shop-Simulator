# VARCO 제육 원본에서 게임용 세 모양(1인분, 팬에 깔린 두 면짜리 판, 재료 트레이를 채운 덩어리)을 만들고 색과 노멀을 굽는 블렌더 스크립트
import bpy, bmesh, math, os
from mathutils import Vector
from mathutils.bvhtree import BVHTree
HERE = os.path.dirname(os.path.abspath(__file__)); TEX = os.path.join(HERE, "../../../Assets/07. Materials/Food")
PAN_R, PAN_H = .129, .019          # 팬 속 고기 반지름과 가운데에서 윗면까지 높이
FX, FY, SKIRT = .1555, .1055, .018   # 트레이 덩어리의 반폭(벽 윗끝 높이 기준)과 아래 치마

def high(src, name, f):
    o = bpy.data.objects.get(name)
    if o: bpy.data.objects.remove(o)
    o = bpy.data.objects[src].copy(); o.data = o.data.copy(); o.name = name; o.location = (0, 0, 0)
    for v in o.data.vertices: v.co = f(v.co)
    o.hide_render = False; o.data.update(); return o

def new(name, bm, sc):
    old = bpy.data.objects.get(name)
    if old: bpy.data.objects.remove(old)
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o)
    for p in me.polygons: p.use_smooth = True
    return o

def top(o):
    bvh = BVHTree.FromPolygons([v.co for v in o.data.vertices], [p.vertices for p in o.data.polygons])
    def z(x, y, d=.0):
        hs = [bvh.ray_cast(Vector((x + a, y + b, 1)), Vector((0, 0, -1)))[0] for a, b in ((0, 0), (d, 0), (-d, 0), (0, d), (0, -d))]
        hs = [h.z for h in hs if h]
        return sum(hs) / len(hs) if hs else None
    return z

def disc(sc):
    raw = bpy.data.objects["SM_Food_JeyukPanHigh"]; k = PAN_R / .47
    zmax = max(v.co.z for v in raw.data.vertices); mid = -.06; kz = PAN_H / (zmax - mid)
    H = high("SM_Food_JeyukPanHigh", "SM_Food_JeyukPanSquash", lambda c: Vector((c.x * k, c.y * k, (c.z - mid) * kz))); sc.collection.objects.link(H)
    z = top(H); n = 28; rad = [.2, .38, .54, .68, .8, .89, .96, 1]
    bm = bmesh.new(); uv = bm.loops.layers.uv.new("UVMap"); rims = []
    for a in range(n):
        t = 2 * math.pi * a / n; r = PAN_R * 1.08
        while r > PAN_R * .8 and (z(r * math.cos(t), r * math.sin(t)) or -1) < -.012: r -= .001
        rims.append(min(r, PAN_R * 1.03))
    rims = [(rims[a - 1] + 2 * rims[a] + rims[(a + 1) % n]) / 4 for a in range(n)]
    for s, m in ((1, 0), (-1, 1)):
        c = bm.verts.new((0, 0, s * z(0, 0, .003))); prev = [c] * n
        for q in rad:
            cur = []
            for a in range(n):
                t = 2 * math.pi * a / n; x, y = rims[a] * q * math.cos(t), rims[a] * q * math.sin(t)
                h = 0 if q == 1 else max(.0045 if q < .97 else .0035, z(x, y, .003) or .004)
                cur.append(bm.verts.new((x, y, s * h)))
            for a in range(n):
                b = (a + 1) % n; f = [prev[a], cur[a], cur[b]] + ([] if prev[a] is prev[b] else [prev[b]])
                f = bm.faces.new(f if s > 0 else f[::-1]); f.material_index = m
            prev = cur
    for f in bm.faces:
        for l in f.loops: l[uv].uv = (l.vert.co.x / (PAN_R * 2.12) + .5, l.vert.co.y / (PAN_R * 2.12) + .5)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
    return new("SM_Food_JeyukPan", bm, sc), H

def fill(sc):
    raw = bpy.data.objects["SM_Food_JeyukPanHigh"]; ax, ay = .355, .355 * FY / FX; k = FX / ax
    import numpy as np
    zr = top(raw); P = [(x, y, zr(x, y)) for x in np.linspace(-ax, ax, 25) for y in np.linspace(-ay, ay, 17)]; P = [p for p in P if p[2] is not None]
    A = np.array([[1, x, y, x * x, y * y, x * y] for x, y, _ in P]); co = np.linalg.lstsq(A, np.array([p[2] for p in P]), rcond=None)[0]
    dome = lambda x, y: float(co @ np.array([1, x, y, x * x, y * y, x * y]))
    H = high("SM_Food_JeyukPanHigh", "SM_Food_JeyukFillFlat", lambda c: Vector((c.x * k, c.y * k, (c.z - dome(c.x, c.y)) * k * .8 + .004))); sc.collection.objects.link(H)
    z = top(H); nx, ny = 20, 14; bm = bmesh.new(); uv = bm.loops.layers.uv.new("UVMap"); G = []
    for j in range(ny + 1):
        G.append([])
        for i in range(nx + 1):
            x, y = (2 * i / nx - 1), (2 * j / ny - 1); r = .10                                   # 모서리를 둥글게
            X, Y = x * FX, y * FY; cx, cy = FX - .022, FY - .022
            if abs(X) > cx and abs(Y) > cy:
                d = Vector((abs(X) - cx, abs(Y) - cy)); m = max(d.x, d.y); d = d.normalized() * m; X = math.copysign(cx + d.x, X); Y = math.copysign(cy + d.y, Y)
            e = i in (0, nx) or j in (0, ny); h = z(X * .97, Y * .97, .003) or 0
            G[-1].append(bm.verts.new((X, Y, min(h, .004) * .5 if e else max(-.006, min(.017, h)))))
    for j in range(ny):
        for i in range(nx): bm.faces.new((G[j][i], G[j][i + 1], G[j + 1][i + 1], G[j + 1][i]))
    loop = G[0][:-1] + [r[-1] for r in G[:-1]] + G[-1][:0:-1] + [r[0] for r in G[:0:-1]]
    low = [bm.verts.new((v.co.x * .985, v.co.y * .985, -SKIRT)) for v in loop]
    for a in range(len(loop)):
        b = (a + 1) % len(loop); bm.faces.new((loop[a], low[a], low[b], loop[b]))
    for f in bm.faces:
        for l in f.loops:
            q = l.vert.co; s = .86 if q.z == -SKIRT or q.z < -SKIRT + 1e-6 else .985
            l[uv].uv = (q.x * s / (FX * 2) + .5, q.y * s / (FY * 2) + .5)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    return new("SM_Food_JeyukTrayFill", bm, sc), H

def piece(sc):
    k = .100 / .99; H = high("SM_Food_JeyukHigh", "SM_Food_JeyukSmall", lambda c: Vector((c.x * k, c.y * k, (c.z + .126) * k))); sc.collection.objects.link(H)
    o = H.copy(); o.data = H.data.copy(); old = bpy.data.objects.get("SM_Food_Jeyuk")
    if old: bpy.data.objects.remove(old)
    o.name = o.data.name = "SM_Food_Jeyuk"; sc.collection.objects.link(o); o.data.materials.clear()
    vl = bpy.context.view_layer
    for x in vl.objects: x.select_set(False)
    o.select_set(True); vl.objects.active = o
    m = o.modifiers.new("r", "REMESH"); m.mode = "VOXEL"; m.voxel_size = .0011; bpy.ops.object.modifier_apply(modifier="r")
    m = o.modifiers.new("d", "DECIMATE"); m.ratio = 915 / (len(o.data.polygons) * 2); bpy.ops.object.modifier_apply(modifier="d")
    bm = bmesh.new(); bm.from_mesh(o.data); lo = min(v.co.z for v in bm.verts)
    for v in bm.verts: v.co.z = max(0, v.co.z - lo - .001)
    bmesh.ops.triangulate(bm, faces=bm.faces); bmesh.ops.dissolve_degenerate(bm, edges=bm.edges, dist=1e-4)
    for _ in range(4):                                                       # 셋 이상 겹친 변의 작은 면과 남은 선을 지우고 메운다
        bad = {f for e in bm.edges if len(e.link_faces) > 2 for v in e.verts for f in v.link_faces}
        if bad: bmesh.ops.delete(bm, geom=list(bad), context="FACES")
        bmesh.ops.delete(bm, geom=[e for e in bm.edges if not e.link_faces], context="EDGES")
        bmesh.ops.holes_fill(bm, edges=[e for e in bm.edges if len(e.link_faces) == 1], sides=0)
    bmesh.ops.triangulate(bm, faces=bm.faces); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    # 아랫면과 윗면을 가르는 이음매 하나만 둔다
    bm.normal_update(); low = {f for f in bm.faces if f.normal.z < -.35 and f.calc_center_median().z < .008}
    for e in bm.edges: e.seam = len({f in low for f in e.link_faces}) == 2; e.smooth = True
    for f in bm.faces: f.smooth = True
    bm.to_mesh(o.data); bm.free()
    while o.data.uv_layers: o.data.uv_layers.remove(o.data.uv_layers[0])
    o.data.uv_layers.new(name="UVMap")
    bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT"); bpy.ops.uv.unwrap(method="ANGLE_BASED", margin=.01); bpy.ops.uv.pack_islands(margin=.01); bpy.ops.object.mode_set(mode="OBJECT")
    return o, H

def shift(o, d, skip):
    """skip에 든 면은 같은 그림을 나눠 쓰므로 굽는 동안 UV를 그림 밖으로 옮긴다."""
    uv = o.data.uv_layers[0].data
    for p in o.data.polygons:
        if skip(p):
            for l in p.loop_indices: uv[l].uv.x += d

def bake(o, H, tex, ext, ray, slots=1):
    skip = (lambda p: p.material_index == 1) if slots == 2 else (lambda p: tex == "JeyukFill" and abs(p.normal.z) < .1 and p.center.z < -.005)
    shift(o, 2, skip); keep = [p.material_index for p in o.data.polygons]
    sc = bpy.context.scene; sc.render.engine = "CYCLES"; sc.cycles.samples = 4; m = bpy.data.materials.new("bake"); m.use_nodes = True; o.data.materials.clear()
    for _ in range(slots): o.data.materials.append(m)
    for p, i in zip(o.data.polygons, keep): p.material_index = i
    for mt in H.data.materials:
        b = next(n for n in mt.node_tree.nodes if n.type == "BSDF_PRINCIPLED")
        for l in list(b.inputs["Metallic"].links): mt.node_tree.links.remove(l)
        b.inputs["Metallic"].default_value = 0
    t = m.node_tree.nodes.new("ShaderNodeTexImage"); m.node_tree.nodes.active = t; vl = bpy.context.view_layer
    for x in vl.objects: x.select_set(False)
    H.select_set(True); o.select_set(True); vl.objects.active = o
    for suf, typ in (("BC", "DIFFUSE"), ("N", "NORMAL")):
        im = bpy.data.images.new(tex + suf, 1024, 1024); im.colorspace_settings.name = "sRGB" if suf == "BC" else "Non-Color"; t.image = im
        bpy.ops.object.bake(type=typ, pass_filter={"COLOR"}, use_selected_to_active=True, cage_extrusion=ext, max_ray_distance=ray, margin=16)
        im.filepath_raw = os.path.abspath(os.path.join(TEX, f"T_Food_{tex}_{suf}.png")); im.file_format = "PNG"; im.save()
    shift(o, -2, skip)
    b = next(n for n in m.node_tree.nodes if n.type == "BSDF_PRINCIPLED"); b.inputs["Roughness"].default_value = .5
    nm = m.node_tree.nodes.new("ShaderNodeTexImage"); nm.image = t.image; nn = m.node_tree.nodes.new("ShaderNodeNormalMap"); m.node_tree.links.new(nm.outputs[0], nn.inputs[1]); m.node_tree.links.new(nn.outputs[0], b.inputs["Normal"])
    t.image = bpy.data.images[tex + "BC"]; m.node_tree.links.new(t.outputs[0], b.inputs["Base Color"])
    m.name = "M_Food_" + tex
