# 주방과 카운터 사이 문의 짙은 나무 문틀(SM_Env_ShopDoorFrame)을 만드는 블렌더 스크립트. 원점은 문 가운데 바닥이고, 벽 두께 10cm를 감싼다
import bpy, bmesh
R = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"
W, H, T, C, P, L, B = 1.0, 2.1, .05, .07, .02, .004, .003  # 문 폭과 높이, 벽 두께 절반, 테두리 폭, 튀어나온 두께, 안쪽 판 두께, 모서리 깎기
UV = .6  # 무늬 한 장의 크기(m)
bpy.ops.wm.read_factory_settings(use_empty=True)
# 단면. (문 가장자리에서 바깥으로 나간 거리, 앞뒤 위치). 앞뒤 테두리와 안쪽 판이 ㄷ자로 벽을 감싼다.
F = T + P
sec = [(-L, -F + B), (-L + B, -F), (C - B, -F), (C, -F + B), (C, -T), (0, -T), (0, T), (C, T), (C, F - B), (C - B, F), (-L + B, F), (-L, F - B)]
n = len(sec); run = [0]
for a, b in zip(sec, sec[1:] + sec[:1]): run.append(run[-1] + ((a[0] - b[0]) ** 2 + (a[1] - b[1]) ** 2) ** .5)
bm = bmesh.new(); uv = bm.loops.layers.uv.new("UVMap")
# 왼쪽 아래, 왼쪽 위, 오른쪽 위, 오른쪽 아래를 45도로 맞물려 잇는다.
st = [[bm.verts.new((s * (W / 2 + o), y, z(o))) for o, y in sec] for s, z in ((-1, lambda o: 0), (-1, lambda o: H + o), (1, lambda o: H + o), (1, lambda o: 0))]
for k in range(3):
    for i in range(n):
        j = (i + 1) % n; f = bm.faces.new((st[k][i], st[k][j], st[k + 1][j], st[k + 1][i]))
        for l, u in zip(f.loops, (run[i], run[i + 1], run[i + 1], run[i])): l[uv].uv = (u / UV + k * .37, (l.vert.co.x if k == 1 else l.vert.co.z) / UV)
for s in (st[0], st[3]):
    f = bm.faces.new(s)
    for l in f.loops: l[uv].uv = (l.vert.co.x / UV, l.vert.co.y / UV)
bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
me = bpy.data.meshes.new("SM_Env_ShopDoorFrame"); bm.to_mesh(me); ob = bpy.data.objects.new(me.name, me); bpy.context.collection.objects.link(ob)
me.materials.append(bpy.data.materials.new("M_Wood_Dark"))
bpy.ops.wm.save_as_mainfile(filepath=R + "ArtSource/Blend/Environment/SM_Env_ShopDoorFrame.blend")
print("크기", tuple(ob.dimensions), "삼각형", sum(len(p.vertices) - 2 for p in me.polygons))
