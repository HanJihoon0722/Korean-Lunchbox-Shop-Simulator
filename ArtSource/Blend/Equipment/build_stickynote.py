# 벽에 붙인 줄 있는 메모지 모델과 텍스처를 만드는 블렌더 스크립트. 위는 벽에 붙고 아래로 갈수록 말려 올라온다. 앞은 -Y, 원점은 벽면 위 종이 가운데
import bpy, os
HERE = os.path.dirname(os.path.abspath(__file__))
TEX = os.path.abspath(os.path.join(HERE, "../../../Assets/05. Art/Models/Equipment/T_Equip_StickyNote_BC.png"))
W, H, THICK, NX, NY = .24, .2, .0006, 6, 12
CURL, FROM = .03, .3  # 맨 아래가 뜨는 높이(m), 말리기 시작하는 자리(위에서부터의 비율)
lift = lambda t: CURL * max(0, (t - FROM) / (1 - FROM)) ** 2  # 메모 글줄의 자리와 기울기도 이 식을 따른다

def main():
    sc = bpy.data.scenes.get("메모지") or bpy.data.scenes.new("메모지"); v, f, uv = [], [], []
    for back in (0, 1):
        for j in range(NY + 1):
            for i in range(NX + 1):
                x, t = i / NX, j / NY; d = lift(t) * (1 + .2 * (x - .5)) + (.0003 if back else .0003 + THICK); v.append(((x - .5) * W, -d, (.5 - t) * H))
    n = (NX + 1) * (NY + 1); at = lambda i, j, b=0: b * n + j * (NX + 1) + i
    P = lambda k: ((k % n % (NX + 1)) / NX, 1 - (k % n // (NX + 1)) / NY)
    for j in range(NY):
        for i in range(NX):
            q = [at(i, j), at(i, j + 1), at(i + 1, j + 1), at(i + 1, j)]; f.append(q); uv.append([P(k) for k in q])
            q = [k + n for k in q[::-1]]; f.append(q); uv.append([(.02 + P(k)[0] * .06, .02 + P(k)[1] * .06) for k in q])
    rim = [at(i, 0) for i in range(NX)] + [at(NX, j) for j in range(NY)] + [at(i, NY) for i in range(NX, 0, -1)] + [at(0, j) for j in range(NY, 0, -1)]
    for a, b in zip(rim, rim[1:] + rim[:1]): f.append([a, b, b + n, a + n]); uv.append([(.02, .02), (.06, .02), (.06, .03), (.02, .03)])
    me = bpy.data.meshes.new("SM_Equip_StickyNote"); me.from_pydata(v, [], f); u = me.uv_layers.new(name="UVMap")
    for p, us in zip(me.polygons, uv):
        p.use_smooth = p.index < 2 * NX * NY
        for li, c in zip(p.loop_indices, us): u.data[li].uv = c
    m = bpy.data.materials.new("M_Equip_StickyNote"); nt = m.node_tree; b = next(x for x in nt.nodes if x.type == "BSDF_PRINCIPLED"); t = nt.nodes.new("ShaderNodeTexImage"); t.image = bpy.data.images.load(TEX, check_existing=True); nt.links.new(t.outputs[0], b.inputs["Base Color"]); b.inputs["Roughness"].default_value = .9
    me.materials.append(m); ob = bpy.data.objects.new("SM_Equip_StickyNote", me); sc.collection.objects.link(ob); return sc, ob
