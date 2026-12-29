# 화투방의 자개장을 만드는 블렌더 스크립트. 앞은 -Y, 왼쪽 뒤 모서리가 원점이다. 여섯 문짝마다 테두리와 문판이 따로 있다
import bpy, json, sys
HERE = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/ArtSource/Blend/Environment/"
D = {"__name__": "den"}; _p = HERE + "build_den.py"; exec(compile(open(_p, encoding="utf-8").read(), _p, "exec"), D)
J = json.load(open(HERE + "_jagae_atlas.json")); TW, TH = 4096.0, 2048.0; W, DEP, H = 2.73, .55, 2.02
def uv(k, x0=0, x1=1, y0=0, y1=1):  # 칸의 일부. y는 아래가 0이다
    x, y, w, h = J[k]; a, b, c, d = (x + 1 + (w - 2) * x0) / TW, (x + 1 + (w - 2) * x1) / TW, 1 - (y + h - 1 - (h - 2) * y0) / TH, 1 - (y + h - 1 - (h - 2) * y1) / TH; return [(a, c), (b, c), (b, d), (a, d)]
D["rc"] = lambda k: uv(k)
class M(D["M"]):
    def face(s, x0, x1, z0, z1, y, u): s.q([(x0, y, z0), (x1, y, z0), (x1, y, z1), (x0, y, z1)], u)
    def wood(s, x0, x1, y0, y1, z0, z1, b=.004, skip="", k="wood"):  # 앞 모서리를 굴린 옻칠 부재
        t = (x1 - x0) > (z1 - z0); u = uv(k, .1, .1 + min(.85, (x1 - x0)), .1, .1 + min(.85, (z1 - z0) * .5)); u = [u[1], u[2], u[3], u[0]] if t else u
        P = [(x0 + b, y0, z0 + b), (x1 - b, y0, z0 + b), (x1 - b, y0, z1 - b), (x0 + b, y0, z1 - b)]; Q = [(x0, y0 + b, z0), (x1, y0 + b, z0), (x1, y0 + b, z1), (x0, y0 + b, z1)]; s.q(P, u)
        for i in range(4): j = (i + 1) % 4; s.q([Q[i], Q[j], P[j], P[i]], [u[0], u[1], u[1], u[0]])
        s.box(x0, x1, y0 + b, y1, z0, z1, k, "fb" + skip)
    def ring(s, x0, x1, z0, z1, y0, y1, w, b=.003, k="wood"):  # 네모 테 몰딩
        s.wood(x0, x0 + w, y0, y1, z0, z1, b, "", k); s.wood(x1 - w, x1, y0, y1, z0, z1, b, "", k); s.wood(x0 + w, x1 - w, y0, y1, z0, z0 + w, b, "lr", k); s.wood(x0 + w, x1 - w, y0, y1, z1 - w, z1, b, "lr", k)
def door(m, i, x0, x1, z0, z1, y):
    m.ring(x0, x1, z0, z1, y, y + .03, .032, .006); m.ring(x0 + .032, x1 - .032, z0 + .032, z1 - .032, y + .007, y + .03, .008, .003, "dark"); a, b, c, d = x0 + .04, x1 - .04, z0 + .04, z1 - .04; yb = y + .013; g = .03
    m.face(a, a + g, c, d, yb, uv("mosV", 0, .75)); m.face(b - g, b, c, d, yb, uv("mosV", .25, 1)); L = (b - a) / .435 * 1.0; h = d - c; s = .185
    for q in (c, c + g + s, d - g * 2 - s, d - g): m.face(a + g, b - g, q, q + g, yb, uv("mosH", .02, .02 + .85, .05, .95))
    for k, p, r in (("bot", c + g, c + g + s), ("tall", c + g * 2 + s, d - g * 2 - s), ("top", d - g - s, d - g)): m.ring(a + g, b - g, p, r, y + .006, y + .03, .009, .004); m.face(a + g + .009, b - g - .009, p + .009, r - .009, y + .018, uv("%s%d" % (k, i)))
    e = x1 if i % 2 == 0 else x0; o = -1 if i % 2 == 0 else 1  # 두 짝이 만나는 쪽에 옥 손잡이, 반대쪽에 경첩
    m.box(*sorted((e + o * .009, e + o * .027)), y - .004, y, z0 + h * .435, z0 + h * .565, "brass", "b", b=.001); hx = e + o * .018; m.box(hx - .008, hx + .008, y - .02, y - .006, z0 + h * .45, z0 + h * .55, "jade", "", b=.004); [m.rod((hx, y, z0 + h * q), (hx, y - .012, z0 + h * q), .005, "brass", 8) for q in (.455, .545)]
    f = x0 if i % 2 == 0 else x1; [m.rod((f - o * -.004, y - .003, z0 + h * q), (f - o * -.004, y - .003, z0 + h * q + .1), .005, "brass", 8) for q in (.08, .46, .84)]
def cabinet():
    m = M(); F = -DEP; m.box(.03, W - .03, F + .03, 0, 0, .05, "dark", "db"); m.box(.002, W - .002, F + .02, 0, .05, 1.885, "wood", "fbt", b=0)
    m.wood(-.012, W + .012, F - .012, 0, .035, .065, .008, "b"); m.wood(-.006, W + .006, F - .004, 0, .065, .085, .006, "b"); m.wood(-.006, W + .006, F - .004, 0, .30, .318, .006, "b"); m.wood(-.012, W + .012, F - .012, 0, .318, .342, .008, "b")
    m.box(0, W, F + .02, F + .05, .05, 1.9, "dark", "lrtdb", b=0); S = W / 3
    for k in range(3):
        x = k * S; m.ring(x + .012, x + S - .012, .088, .298, F, F + .03, .022, .005); m.ring(x + .034, x + S - .034, .11, .276, F + .008, F + .03, .008, .003, "dark"); m.face(x + .042, x + S - .042, .118, .268, F + .015, uv("low%d" % k))
        m.wood(x, x + .02, F - .004, F + .03, .342, 1.86, .006); m.wood(x + S - .02, x + S, F - .004, F + .03, .342, 1.86, .006)
        for e in (0, 1): a = x + .022 + e * (S / 2 - .02); door(m, k * 2 + e, a, a + S / 2 - .024, .35, 1.852, F - .002)
        m.wood(x + .004, x + S - .004, F - .02, 0, 1.915, 1.985, .004, "b"); m.face(x + .014, x + S - .014, 1.922, 1.978, F - .0215, uv("frieze"))  # 머리판
    m.wood(-.004, W + .004, F - .008, 0, 1.86, 1.885, .006, "b"); m.wood(-.012, W + .012, F - .016, 0, 1.885, 1.913, .008, "b"); m.wood(-.026, W + .026, F - .036, 0, 1.985, 2.02, .008, "b"); return m.build("SM_Den_Jagae")
if __name__ == "__main__":
    bpy.ops.wm.read_factory_settings(use_empty=True); o = cabinet(); me = o.data; me.materials.clear(); mt = bpy.data.materials.new("M_Den_Jagae"); b = next(n for n in mt.node_tree.nodes if n.type == "BSDF_PRINCIPLED"); t = mt.node_tree.nodes.new("ShaderNodeTexImage"); t.image = bpy.data.images.load(HERE.replace("ArtSource/Blend/Environment/", "Assets/05. Art/Models/Environment/") + "T_Den_Jagae_BC.png"); mt.node_tree.links.new(t.outputs[0], b.inputs["Base Color"]); me.materials.append(mt)
    D["export"](o); print("@@", o.name, sum(len(p.vertices) - 2 for p in me.polygons), len(me.materials), tuple(round(q, 3) for q in o.dimensions)); bpy.ops.wm.save_as_mainfile(filepath=HERE + "SM_Den_Jagae.blend")
