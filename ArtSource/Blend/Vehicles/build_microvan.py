# 경밴을 부품별로 만들고 한 메시로 합쳐 팔레트 UV를 입히는 Blender 스크립트
import bpy, bmesh, math
from mathutils import Vector, Matrix

sc = bpy.data.scenes.get("VanWork") or bpy.data.scenes.new("VanWork"); bpy.context.window.scene = sc; col = sc.collection
for o in list(col.objects): bpy.data.objects.remove(o)
for m in list(bpy.data.meshes):
    if m.users == 0: bpy.data.meshes.remove(m)

# 앞에서 보면 헤드라이트 위(ZB)부터 지붕까지 한쪽 TAPER씩 좁아진다
W = 0.78; ZB = 0.95; ZT = 1.95; TAPER = 0.17
def tx(z): return W - (TAPER * (z - ZB) / (ZT - ZB) if z > ZB else 0.0)
parts = []
def bevel(o, w, seg=2, angle=30, method='ANGLE'):
    m = o.modifiers.new("Bevel", "BEVEL"); m.width = w; m.segments = seg; m.limit_method = method
    m.angle_limit = math.radians(angle); m.use_clamp_overlap = True; return m
def fin(name, bm, c):
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); col.objects.link(o); o["pal"] = c; parts.append(o); return o

# 몸체
prof = [(-1.70,0.22),(-1.725,0.30),(-1.735,0.62),(-1.725,0.95),(-1.69,1.03),(-1.62,1.06),(-1.06,1.86),(-0.94,1.935),(1.64,1.95),(1.735,1.88),(1.745,0.30),(1.70,0.22)]
bm = bmesh.new(); vl = [bm.verts.new((-W, y, z)) for y, z in prof]; f = bm.faces.new(vl)
r = bmesh.ops.extrude_face_region(bm, geom=[f])
for v in [e for e in r["geom"] if isinstance(e, bmesh.types.BMVert)]: v.co.x = W
bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
bmesh.ops.bisect_plane(bm, geom=bm.verts[:]+bm.edges[:]+bm.faces[:], plane_co=(0,0,ZB), plane_no=(0,0,1))
for v in bm.verts: v.co.x = math.copysign(tx(v.co.z), v.co.x)
bw = bm.edges.layers.float.get("bevel_weight_edge") or bm.edges.layers.float.new("bevel_weight_edge")
for e in bm.edges:
    a, b = e.verts[0].co, e.verts[1].co; mid = (a + b) / 2; along_x = abs(a.x - b.x) > 0.5
    if along_x and mid.z > 1.8: e[bw] = 1.0
    elif not along_x and abs(mid.x) > 0.5 and mid.z > 1.85: e[bw] = 1.0
    elif not along_x and abs(mid.x) > 0.6 and mid.y < -1.6 and mid.z < 1.05: e[bw] = 0.8
body = fin("Body", bm, 0)
bevel(body, 0.14, 5, 30, 'WEIGHT')
WR = 0.27; WY = (-0.90, 0.98); cutters = []
for y in WY:
    for s in (-1, 1):
        bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=32, radius1=0.335, radius2=0.335, depth=0.40)
        bmesh.ops.transform(bm, matrix=Matrix.Translation((s*0.72, y, WR)) @ Matrix.Rotation(math.pi/2, 4, 'Y'), verts=bm.verts)
        me = bpy.data.meshes.new("Cut"); bm.to_mesh(me); bm.free(); c = bpy.data.objects.new("Cut", me); col.objects.link(c)
        c.display_type = 'WIRE'; c.hide_render = True; cutters.append(c)
        m = body.modifiers.new("Arch", "BOOLEAN"); m.object = c; m.solver = 'EXACT'
bevel(body, 0.03, 2, 30)

def side_poly(name, c, pts, th=0.006, bwid=0.002):
    for s in (-1, 1):
        bm = bmesh.new(); vl = [bm.verts.new((s*tx(z) - s*th/2, y, z)) for y, z in pts]; f = bm.faces.new(vl)
        r = bmesh.ops.extrude_face_region(bm, geom=[f])
        for v in [e for e in r["geom"] if isinstance(e, bmesh.types.BMVert)]: v.co.x += s*th
        bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
        o = fin(name, bm, c)
        if bwid > 0: bevel(o, bwid, 1)
def box(name, c, center, size, bwid=0.004, seg=1):
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts: v.co = Vector((v.co.x*size[0], v.co.y*size[1], v.co.z*size[2])) + Vector(center)
    o = fin(name, bm, c)
    if bwid > 0: bevel(o, bwid, seg)
    return o
def cyl(name, c, center, r, depth, axis, verts=24, bwid=0.006, seg=2):
    bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=verts, radius1=r, radius2=r, depth=depth)
    rot = {'X': Matrix.Rotation(math.pi/2, 4, 'Y'), 'Y': Matrix.Rotation(math.pi/2, 4, 'X')}[axis]
    bmesh.ops.transform(bm, matrix=Matrix.Translation(Vector(center)) @ rot, verts=bm.verts)
    o = fin(name, bm, c)
    if bwid > 0: bevel(o, bwid, seg)
# 옆면의 문 틈 선과 줄무늬를 바퀴 구멍(가장자리 둥글림 포함)만큼 잘라 타이어 위로 내려오지 않게 한다
trim = []
for y in WY:
    bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=48, radius1=0.372, radius2=0.372, depth=2.4)
    bmesh.ops.transform(bm, matrix=Matrix.Translation((0, y, WR)) @ Matrix.Rotation(math.pi/2, 4, 'Y'), verts=bm.verts)
    me = bpy.data.meshes.new("Trim"); bm.to_mesh(me); bm.free(); c = bpy.data.objects.new("Trim", me); col.objects.link(c); trim.append(c)
def cut_arch():
    for o in parts:
        if o.name.split(".")[0] in ("Seam", "Stripe") and not o.modifiers:
            for c in trim: m = o.modifiers.new("Trim", "BOOLEAN"); m.object = c; m.solver = 'EXACT'

# 옆 유리
side_poly("WinFront", 9, [(-1.40,1.17),(-0.56,1.17),(-0.56,1.74),(-1.00,1.74)])
side_poly("WinSlide", 9, [(-0.42,1.17),(0.30,1.17),(0.30,1.74),(-0.42,1.74)])
# 앞유리
a = Vector((0,-1.62,1.06)); b = Vector((0,-1.06,1.86)); d = (b-a).normalized(); n = Vector((0,-d.z,d.y))
bm = bmesh.new(); P = []
for t in (0.10, 0.90):
    p = a + (b-a)*t; P.append((p, tx(p.z) - 0.07))
pts = [P[0][0]+Vector((-P[0][1],0,0)), P[0][0]+Vector((P[0][1],0,0)), P[1][0]+Vector((P[1][1],0,0)), P[1][0]+Vector((-P[1][1],0,0))]
vl = [bm.verts.new(p - n*0.003) for p in pts]; f = bm.faces.new(vl)
r = bmesh.ops.extrude_face_region(bm, geom=[f])
for v in [e for e in r["geom"] if isinstance(e, bmesh.types.BMVert)]: v.co += n*0.006
bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bevel(fin("Windshield", bm, 9), 0.002, 1)
for x in (-0.25, 0.28):
    o = box("Wiper", 1, (0,0,0), (0.48,0.012,0.012), 0)
    o.data.transform(Matrix.Translation(a + (b-a)*0.12 + n*0.004 + Vector((x,0,0))))
# 뒤
for s in (-1, 1): box("WinRear", 9, (s*0.29, 1.738, 1.56), (0.40, 0.016, 0.40), 0.002)
box("SeamRear", 10, (0, 1.742, 1.05), (0.012, 0.012, 1.45), 0)
# 문 틈 선 (꺾이는 높이에서 나눈다)
for y in (-0.50, 0.36, 0.80):
    for z0, z1 in ((0.30, ZB), (ZB, 1.80)):
        side_poly("Seam", 10, [(y-0.006,z0),(y+0.006,z0),(y+0.006,z1),(y-0.006,z1)], 0.009, 0)
# 줄무늬
y0, y1, z0, z1 = -1.30, 1.70, 0.52, 0.84
for off, h, c, inset in ((0.0, 0.045, 8, 0.0), (0.065, 0.022, 7, 0.012)):
    side_poly("Stripe", c, [(y0+inset,z0+off),(y1-inset,z1+off),(y1-inset,z1+off+h),(y0+inset,z0+off+h)], 0.004, 0)
cut_arch()
for y in (-0.68, 0.20): side_poly("Handle", 1, [(y,1.05),(y+0.13,1.05),(y+0.13,1.09),(y,1.09)], 0.03, 0.006)
# 앞
box("BumperF", 1, (0,-1.735,0.31), (1.62,0.14,0.26), 0.03, 3)
box("Grille", 1, (0,-1.745,0.31), (0.9,0.15,0.10), 0.005)
for s in (-1, 1):
    cyl("HeadRim", 10, (s*0.53,-1.727,0.66), 0.10, 0.03, 'Y', 24)
    cyl("Head", 4, (s*0.53,-1.755,0.66), 0.082, 0.03, 'Y', 24)
    box("SignalF", 5, (s*0.68,-1.725,0.66), (0.09,0.04,0.11), 0.01)
    box("SignalB", 5, (s*0.62,-1.80,0.31), (0.12,0.03,0.05), 0.006)
    box("MirrorArm", 1, (s*0.77,-1.36,1.22), (0.12,0.03,0.03), 0.006)
    box("Mirror", 1, (s*0.84,-1.37,1.30), (0.04,0.10,0.17), 0.012, 2)
    box("Tail", 6, (s*0.68,1.745,0.74), (0.12,0.03,0.34), 0.01)
box("BumperR", 1, (0,1.74,0.31), (1.60,0.12,0.20), 0.03, 3)
# 바퀴
for y in WY:
    cyl("Axle", 2, (0,y,WR), 0.05, 1.30, 'X', 12, 0)
    for s in (-1, 1):
        cyl("Tire", 2, (s*0.66,y,WR), WR, 0.17, 'X', 28, 0.035, 3)
        cyl("Hub", 3, (s*0.75,y,WR), 0.14, 0.02, 'X', 24)

# 팔레트 텍스처와 재질
pal = [(0xE4,0xE2,0xDA),(0x22,0x22,0x21),(0x1C,0x1B,0x1A),(0xB8,0xBC,0xBF),(0xD2,0xD8,0xD8),(0xE0,0x91,0x3C),(0xB2,0x3B,0x2F),(0x7C,0xC2,0xAE),(0x22,0x60,0x5A),(0x2A,0x30,0x34),(0x4A,0x4A,0x48)]
N = 32; CELL = 8
img = bpy.data.images.get("T_Veh_MicroVan_BC")
if img: bpy.data.images.remove(img)
img = bpy.data.images.new("T_Veh_MicroVan_BC", N, N, alpha=False)
px = [0.0]*(N*N*4)
for i, c in enumerate(pal):
    cx, cy = i % 4, i // 4
    for yy in range(cy*CELL, cy*CELL+CELL):
        for xx in range(cx*CELL, cx*CELL+CELL):
            k = (yy*N+xx)*4; px[k:k+4] = [c[0]/255, c[1]/255, c[2]/255, 1]
img.pixels = px
img.filepath_raw = r"C:\Unity_Projects\Korean-Lunchbox-Shop-Simulator\Assets\07. Materials\Vehicles\T_Veh_MicroVan_BC.png"
img.file_format = 'PNG'; img.save(); img.pack()
def mat(name, rough):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    nt = m.node_tree; bsdf = next(nd for nd in nt.nodes if nd.type == "BSDF_PRINCIPLED")
    t = next((nd for nd in nt.nodes if nd.type == "TEX_IMAGE"), None) or nt.nodes.new("ShaderNodeTexImage")
    t.image = img; t.interpolation = 'Closest'
    nt.links.new(t.outputs["Color"], bsdf.inputs["Base Color"])
    bsdf.inputs["Roughness"].default_value = rough; bsdf.inputs["Metallic"].default_value = 0
    return m
mPaint = mat("M_Veh_MicroVan", 0.45); mGlass = mat("M_Veh_MicroVan_Glass", 0.1)

# 합치기: 부품마다 Weighted Normal로 큰 면을 평평하게 보이게 하고, 면마다 자기 색 칸 안쪽(가장자리 2px 띄움)에 평면 투영한 UV를 준 뒤 join으로 합친다
# 50도보다 크게 꺾인 모서리는 날카롭게 표시해서, 큰 면의 법선이 옆 면 쪽으로 기울어 그라데이션이 번지지 않게 한다
for o in parts:
    wd = o.modifiers.new("Weld", "WELD"); wd.merge_threshold = 0.0008
dg = bpy.context.evaluated_depsgraph_get()
stage = []
for o in parts:
    me0 = bpy.data.meshes.new_from_object(o.evaluated_get(dg), depsgraph=dg)
    t = bmesh.new(); t.from_mesh(me0)
    for f in t.faces: f.smooth = True
    for e in t.edges:
        e.smooth = not (len(e.link_faces) == 2 and e.calc_face_angle(0) > math.radians(50))
        # 몸체 옆면이 안으로 꺾이기 시작하는 줄(ZB)도 날카롭게 둔다
        if o["pal"] == 0 and all(abs(v.co.z - ZB) < 0.002 and abs(v.co.x) > 0.5 for v in e.verts): e.smooth = False
    t.to_mesh(me0); t.free()
    so = bpy.data.objects.new(o.name + "_S", me0); col.objects.link(so); so.matrix_world = o.matrix_world; so["pal"] = o["pal"]
    wn = so.modifiers.new("WN", "WEIGHTED_NORMAL"); wn.mode = 'FACE_AREA'; wn.keep_sharp = True; wn.weight = 50
    stage.append(so)
for o in parts: bpy.data.objects.remove(o)
parts = stage
dg = bpy.context.evaluated_depsgraph_get()
baked = []
for o in parts:
    me = bpy.data.meshes.new_from_object(o.evaluated_get(dg), preserve_all_data_layers=True, depsgraph=dg)
    me.transform(o.matrix_world)
    c = o["pal"]
    me.materials.clear(); me.materials.append(mPaint); me.materials.append(mGlass)
    uv = me.uv_layers[0] if me.uv_layers else me.uv_layers.new(name="UVMap")
    u0 = ((c % 4)*CELL + 2)/N; v0 = ((c // 4)*CELL + 2)/N; span = (CELL - 4)/N
    for poly in me.polygons:
        poly.material_index = 1 if c == 9 else 0
        nx, ny, nz = (abs(x) for x in poly.normal)
        for li in poly.loop_indices:
            p = me.vertices[me.loops[li].vertex_index].co
            if nx >= ny and nx >= nz: a2, b2 = p.y, p.z
            elif ny >= nz: a2, b2 = p.x, p.z
            else: a2, b2 = p.x, p.y
            uv.data[li].uv = (u0 + span*((a2 + 2.0)/4.0), v0 + span*((b2 + 2.0)/4.0))
    no = bpy.data.objects.new("P", me); col.objects.link(no); baked.append(no)
for o in parts: bpy.data.objects.remove(o)
for o in cutters + trim: bpy.data.objects.remove(o)
van = baked[0]
with bpy.context.temp_override(active_object=van, object=van, selected_objects=baked, selected_editable_objects=baked):
    bpy.ops.object.join()
van.name = "SM_Veh_MicroVan_New"; me = van.data; me.name = "SM_Veh_MicroVan"
me.calc_loop_triangles()
print("tris", len(me.loop_triangles), tuple(round(x,3) for x in van.dimensions), me.has_custom_normals)
