# 주문 받는 카운터의 몸통과 두 상판을 만드는 블렌더 스크립트. 실제 크기이고 가운데가 원점이라 씬에서는 크기 1로 놓는다
import bpy, bmesh
from mathutils import Vector as V
SRC = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"; OUT = SRC + "Assets/05. Art/Models/Furniture/"
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene
def box(name, w, d, h, bevel, tu, tv, mat):  # tu, tv는 텍스처 한 장이 덮는 길이(m)
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1); [setattr(v, "co", V((v.co.x * w, v.co.y * d, v.co.z * h))) for v in bm.verts]; bmesh.ops.bevel(bm, geom=list(bm.edges), offset=bevel, segments=2, profile=.5, affect="EDGES", clamp_overlap=True); uv = bm.loops.layers.uv.new("UVMap")
    for f in bm.faces:
        n = [abs(q) for q in f.normal]; k = n.index(max(n)); f.smooth = True
        for l in f.loops: x, y, z = l.vert.co; l[uv].uv = ((x + w / 2) / tu, (y + d / 2) / tv) if k == 2 else ((x + w / 2) / tu, (z + h / 2) / tv) if k == 1 else ((y + d / 2) / tu + .07, (z + h / 2) / tv)
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); ob = bpy.data.objects.new(name, me); sc.collection.objects.link(ob); me.materials.append(bpy.data.materials.new(mat)); bpy.context.view_layer.objects.active = ob; ob.select_set(True)
    m = ob.modifiers.new("n", "WEIGHTED_NORMAL"); m.weight = 100; bpy.ops.object.modifier_apply(modifier="n")
    bpy.ops.object.select_all(action="DESELECT"); ob.select_set(True)
    bpy.ops.export_scene.fbx(filepath=OUT + name + ".fbx", use_selection=True, apply_unit_scale=True, apply_scale_options="FBX_SCALE_UNITS", axis_forward="-Z", axis_up="Y", bake_space_transform=True, mesh_smooth_type="FACE", use_triangles=True, add_leaf_bones=False, path_mode="STRIP", object_types={"MESH"}); print("NEW", name, sum(len(p.vertices) - 2 for p in me.polygons)); return ob
a = box("SM_Furn_CounterBody", 5.9, .6, .86, .004, 2.36, .86, "M_Furn_CounterFront"); b = box("SM_Furn_CounterTopWood", 1.4, .68, .04, .005, 1.4, .68, "M_Furn_CounterTop"); c = box("SM_Furn_CounterTopSteel", 4.5, .68, .04, .005, 1.5, .68, "M_Furn_CounterSteel")
a.location = (0, 0, .43); b.location = (-2.25, 0, .88); c.location = (.7, 0, .88); bpy.ops.wm.save_as_mainfile(filepath=SRC + "ArtSource/Blend/Environment/SM_Furn_Counter.blend")
