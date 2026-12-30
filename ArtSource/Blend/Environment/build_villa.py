# 1층이 주차장인 빌라(모란빌)를 만드는 블렌더 스크립트. 앞은 -Y, 왼쪽 앞 모서리가 원점이다. 1층 안쪽까지 걸어 들어갈 수 있고 충돌 상자도 함께 적는다
import bpy, json, random, math
HERE = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/ArtSource/Blend/Environment/"
L = {"__name__": "life"}; _p = HERE + "build_street_life.py"; exec(compile(open(_p, encoding="utf-8").read().replace("PROP, STEEL = 1, 2", "PROP, STEEL = 7, 8"), _p, "exec"), L)
B, uv, P = L["B"], L["uv"], 7; WALL, ATLAS, SIGN = 0, 1, 2
W, D, G, FL, FLOORS = 8.2, 17.0, 3.8, 3.1, 4; T = G + (FLOORS - 1) * FL + .8; IN, CEIL = 11.0, 2.75
rng = random.Random(6); COL = []
def col(n, x0, x1, y0, y1, z0, z1): COL.append([n, x0, x1, y0, y1, z0, z1])
def tiles(M, a, b, c, d, f, k, s=(.62, .62)):  # f(u, v)로 놓는 판을 바둑판으로 나눠 붙인다. k는 칸 번호를 받아 그림 이름을 준다
    n, m = max(1, round((b - a) / s[0])), max(1, round((d - c) / s[1]))
    for i in range(n):
        for j in range(m): u0, u1, v0, v1 = a + (b - a) * i / n, a + (b - a) * (i + 1) / n, c + (d - c) * j / m, c + (d - c) * (j + 1) / m; M.quad([f(u0, v0), f(u1, v0), f(u1, v1), f(u0, v1)], uv(k(i, j) if callable(k) else k), P)
rough = lambda i, j: "rough%d" % ((i * 2 + j) % 3)
def block(M, x0, x1, y0, y1, z0, z1, k, s=(.62, .5), skip=""):  # 판을 붙인 상자
    if "f" not in skip: tiles(M, x0, x1, z0, z1, lambda u, v: (u, y0, v), k, s)
    if "b" not in skip: tiles(M, -x1, -x0, z0, z1, lambda u, v: (-u, y1, v), k, s)
    if "l" not in skip: tiles(M, -y1, -y0, z0, z1, lambda u, v: (x0, -u, v), k, s)
    if "r" not in skip: tiles(M, y0, y1, z0, z1, lambda u, v: (x1, u, v), k, s)
    if "t" not in skip: tiles(M, x0, x1, y0, y1, lambda u, v: (u, v, z1), "granite", s)
    if "d" not in skip: tiles(M, x0, x1, y0, y1, lambda u, v: (u, y0 + y1 - v, z0), "granite", s)
def pier(M, x0, x1, y0, y1, n, front=True):  # 거친 화강암과 검은 띠가 번갈아 쌓인 기둥
    z = 0
    for h, k in ((.36, "burg"), (.52, rough), (.14, "dark"), (.52, rough), (.14, "dark"), (.52, rough), (.14, "dark"), (.41, rough)):
        o = .025 if k is rough else 0; block(M, x0 - o, x1 + o, y0 - o, y1 + o, z, z + h, k, (.7, h), "" if k is rough else "td"); z += h
    col(n, x0, x1, y0, y1, 0, CEIL)
def bar(M, x0, x1, y):  # 노랑, 초록 줄의 모서리 보호대
    p = [(x0, y, 0), (x0, y, .3), (x0, y, .62), (x0 + .05, y, .74), (x0 + .14, y, .78), ((x0 + x1) / 2, y, .78), (x1 - .14, y, .78), (x1 - .05, y, .74), (x1, y, .62), (x1, y, .3), (x1, y, 0)]
    for i in range(0, 10, 2): M.pipe(p[i:i + 3], .034, "yel" if i % 4 else "limed", 10, P, cap=i in (0, 8))
    [M.b(q - .07, q + .07, y - .06, y + .06, 0, .012, "grey", "d") for q in (x0, x1)]
def lantern(M, x, z, y):  # 벽에 단 옛날식 등
    M.b(x - .04, x + .04, y - .03, y, z - .1, z + .16, "bronze"); M.pipe([(x, y, z + .1), (x, y - .12, z + .2), (x, y - .2, z + .16)], .012, "bronze", 6); c = y - .2
    M.tube(x, c, z - .2, z + .04, .045, .075, 6, uv("lamp"), P, False); M.tube(x, c, z + .04, z + .16, .1, .01, 6, uv("bronze"), P); M.tube(x, c, z - .25, z - .2, .015, .05, 6, uv("bronze"), P)
    for k in range(6): a = k * math.pi / 3; M.pipe([(x + .046 * math.cos(a), c + .046 * math.sin(a), z - .2), (x + .077 * math.cos(a), c + .077 * math.sin(a), z + .04)], .005, "bronze", 3, cap=False)
def window(M, x0, x1, z0, z1, i):  # 화강암 테를 두른 흰 미닫이창
    M.face(x0, x1, z0, z1, .02, B["window"](i), ATLAS); B["frame"](M, x0, x1, z0, z1, .02, B["WHITE"], [.5], .06); t = .13
    for a, b, c, d in ((x0 - t, x1 + t, z0 - t, z0), (x0 - t, x1 + t, z1, z1 + t), (x0 - t, x0, z0, z1), (x1, x1 + t, z0, z1)): M.b(a, b, -.05, .03, c, d, "stone", "b")
def front(M):
    pier(M, -.03, .7, 0, .7, "기둥 1"); pier(M, 4.15, 4.7, 0, .7, "기둥 2"); pier(M, 7.5, W + .03, 0, .7, "기둥 3")
    tiles(M, 0, W, CEIL, 3.6, lambda u, v: (u, -.02, v), rough, (.68, .85)); M.quad([(0, .7, CEIL), (W, .7, CEIL), (W, -.02, CEIL), (0, -.02, CEIL)], uv("ceil"), P)
    for y, a, b in ((-.1, 3.6, 3.68), (-.14, 3.68, 3.76), (-.08, 3.76, 3.82)): M.b(-.02, W + .02, y, 0, a, b, "stone", "b")
    wins = [(1.95, 3.55), (4.75, 6.35)]; edge = [0, .75, 1.95, 3.55, 4.75, 6.35, 7.45, W]
    for f in range(FLOORS - 1):
        z = G + f * FL; z0, z1 = z + 1.05, z + 2.5
        for i, (a, b) in enumerate(zip(edge, edge[1:])):
            q = i in (0, 6); s = (.6, .62)
            if q: tiles(M, a, b, z, z + FL, lambda u, v: (u, -.03, v), lambda m, n: "granite", (.8, .78)); M.quad([(b, -.03, z), (b, 0, z), (b, 0, z + FL), (b, -.03, z + FL)] if i == 0 else [(a, 0, z), (a, -.03, z), (a, -.03, z + FL), (a, 0, z + FL)], uv("stone"), P); continue
            k = (lambda m, n, f=f, i=i: "navy" if (m + n + f + i) % 3 == 0 else "burg")
            if i in (2, 4): tiles(M, a, b, z, z0, lambda u, v: (u, 0, v), "granite" if f == 0 else k, s); tiles(M, a, b, z1, z + FL, lambda u, v: (u, 0, v), k, s); window(M, a, b, z0, z1, [0, 1, 3, 8, 10, 2][f * 2 + i // 4])
            elif f == 0: tiles(M, a, b, z, z0, lambda u, v: (u, 0, v), "granite", (.8, .55)); tiles(M, a, b, z0, z + FL, lambda u, v: (u, 0, v), k, s)
            else: tiles(M, a, b, z, z + FL, lambda u, v: (u, 0, v), k, s)
        if f: M.b(.7, 7.5, -.05, 0, z - .06, z + .08, "stone", "b")
    for x, s in ((0, 0), (W, 1)): p = [(x, 0, CEIL), (x, -.03, CEIL), (x, -.03, T), (x, 0, T)]; M.quad(p[::-1] if s else p, uv("stone"), P)  # 앞 돌판과 옆 벽돌벽 사이를 막는다
    for x in (2.75, 5.55):  # 네모 넷 장식
        for a in (-.13, .13):
            for b in (-.13, .13): M.b(x + a - .1, x + a + .1, -.035, 0, 4.32 + b - .1, 4.32 + b + .1, "burg", "b"); M.b(x + a - .07, x + a + .07, -.05, -.035, 4.32 + b - .07, 4.32 + b + .07, "burg", "b")
    B["letters"](M, "모란빌", "BH", 4.15, 4.33, 1.05, .42, -.005, .05, "INK", "INK", False)
    M.b(-.02, W + .02, -.09, .2, T, T + .1, "stone", "d"); tiles(M, 0, W, T - .8, T, lambda u, v: (u, -.02, v), "granite", (.8, .8)); [lantern(M, x, 3.2, -.02) for x in (2.4, 6.1)]
    M.b(.22, .3, -.78, -.02, 4.15, 4.2, "bronze"); a = .16  # 옆으로 나온 이름 간판
    M.b(.26 - a / 2, .26 + a / 2, -.86, -.14, 3.98, 4.38, "white", "lr"); [M.quad([(.26 + s * a / 2, -.86 if s > 0 else -.14, 3.98), (.26 + s * a / 2, -.14 if s > 0 else -.86, 3.98), (.26 + s * a / 2, -.14 if s > 0 else -.86, 4.38), (.26 + s * a / 2, -.86 if s > 0 else -.14, 4.38)], uv("villa"), P) for s in (1, -1)]
    M.face(.06, .64, 1.56, 1.894, -.045, uv("nopark0"), P); M.face(7.56, 8.14, 1.56, 1.894, -.045, uv("nopark1"), P); bar(M, .78, 1.12, -.12); bar(M, 3.72, 4.06, -.12); col("보호대 1", .74, 1.16, -.18, -.06, 0, .8); col("보호대 2", 3.68, 4.1, -.18, -.06, 0, .8)
    block(M, 4.7, 7.5, .18, .42, 0, .62, rough, (.7, .31), "td"); M.b(4.7, 7.5, .14, .46, .62, .68, "stone", "d"); col("낮은 담", 4.7, 7.5, .18, .42, 0, .68)
def inside(M):
    X0, X1 = .25, W - .25; F = lambda u, v: (u, v, .014)
    tiles(M, 0, W, -.02, IN, F, "floor", (2.05, 1.05)); tiles(M, 0, W, .7, IN, lambda u, v: (u, IN + .7 - v, CEIL), "ceil", (1.2, 1.2))
    for f in (lambda u, v: (X0, u, v), lambda u, v: (X1, IN + .7 - u, v)):
        tiles(M, .7, IN, 0, 1.2, f, "tilein", (.9, .6))
    M.quad([(X0, IN, 1.2), (X0, .7, 1.2), (X0, .7, CEIL), (X0, IN, CEIL)][::-1], uv("cream"), P); M.quad([(X1, .7, 1.2), (X1, IN, 1.2), (X1, IN, CEIL), (X1, .7, CEIL)][::-1], uv("cream"), P)
    tiles(M, X0, X1, 0, 1.2, lambda u, v: (u, IN, v), "tilein", (.9, .6)); M.face(X0, X1, 1.2, CEIL, IN, uv("cream"), P)
    pier(M, 4.2, 4.65, 5.4, 5.85, "가운데 기둥")
    for y in (.95, 5.95, 10.7): M.flat(4.95, 7.75, y - .05, y + .05, .02, uv("yel"), P)  # 주차선. 차 두 대가 앞뒤로 선다
    for x in (4.95, 7.7): M.flat(x - .05, x + .05, .95, 5.95, .02, uv("yel"), P); M.flat(x - .05, x + .05, 5.95, 10.7, .02, uv("yel"), P)
    for y in (5.45, 10.2):
        for k in range(4): M.b(5.45 + k * .45, 5.9 + k * .45, y, y + .14, 0, .11, "yel" if k % 2 else "ink", "d")
    # 현관. 비밀번호를 눌러야 열려서 위층은 올라가지 않는다
    a, b, y = X0, 3.7, 7.8; tiles(M, a, 1.0, 0, CEIL, lambda u, v: (u, y, v), "granite", (.8, .7)); tiles(M, 2.4, b, 0, CEIL, lambda u, v: (u, y, v), "granite", (.66, .7)); tiles(M, 1.0, 2.4, 2.3, CEIL, lambda u, v: (u, y, v), "granite", (.7, .45)); tiles(M, y, IN, 0, CEIL, lambda u, v: (b, u, v), "granite", (.8, .7))
    M.b(1.0, 2.4, y - .7, y, 2.42, 2.52, "burg", ""); M.face(1.2, 2.2, 2.425, 2.515, y - .705, uv("villa"), P); M.b(1.0, 2.4, y - .02, y + .1, 0, .02, "alum"); M.face(1.0, 2.4, 0, 2.3, y + .09, uv("lens"), P)
    for q0, q1 in ((1.0, 1.7), (1.7, 2.4)):  # 알루미늄 유리문 두 짝
        for u0, u1, v0, v1 in ((q0, q0 + .07, 0, 2.3), (q1 - .07, q1, 0, 2.3), (q0, q1, 0, .22), (q0, q1, 2.2, 2.3), (q0, q1, 1.0, 1.07)): M.b(u0, u1, y + .02, y + .08, v0, v1, "alum", "b")
    for q in (1.6, 1.8): M.pipe([(q, y + .02, .8), (q, y - .05, .84), (q, y - .05, 1.26), (q, y + .02, 1.3)], .014, "steel", 8, P)
    M.b(2.53, 2.75, y - .03, y, 1.2, 1.5, "ink", "b"); M.face(2.54, 2.74, 1.21, 1.47, y - .032, uv("keypad"), P); M.b(2.5, 2.78, y - .07, y, 1.5, 1.53, "alum", "b")
    M.b(2.88, 3.6, y - .14, y, 1.05, 1.63, "alum", "b"); M.face(2.9, 3.58, 1.07, 1.61, y - .143, uv("mail"), P); M.face(.36, .88, 1.35, 1.69, y - .006, uv("notice"), P)
    col("현관", X0, b, y - .02, IN, 0, CEIL)
    for x, q in ((2.2, 3.2), (6.3, 3.2), (6.3, 8.2)): M.b(x - .62, x + .62, q - .09, q + .09, CEIL - .06, CEIL, "white", "t"); M.quad([(x - .57, q + .06, CEIL - .062), (x + .57, q + .06, CEIL - .062), (x + .57, q - .06, CEIL - .062), (x - .57, q - .06, CEIL - .062)], uv("lamp"), P)
    M.at(X1, 6.0, 0, 1); M.face(-.3, .28, 1.5, 1.834, -.01, uv("nopark0"), P); M.at()
    col("왼쪽 벽", W - .25, W, 0, IN, 0, CEIL); col("안쪽 벽", 0, W, IN, IN + .3, 0, CEIL); col("차 1", 5.35, 7.25, 1.05, 5.55, 0, 1.6); col("차 2", 5.4, 7.2, 6.1, 10.7, 0, 1.5)
def outer(M):
    M.at(W, 0, 0, 1); B["sidewall"](M, D, T, FLOORS, rng, False, (), False); M.box(.02, D - .02, -.05, .2, T, T + .096, B["CONC"], "b"); M.at(0, D, 0, -1); B["sidewall"](M, D, T, FLOORS, rng, True); M.box(.02, D - .02, -.05, .2, T, T + .096, B["CONC"], "b"); M.at()
    M.quad([(W, D, 0), (0, D, 0), (0, D, T), (W, D, T)], [(p / 4, q / 4) for p, q in ((0, 0), (W, 0), (W, T), (0, T))], WALL); sw = B["swatch"]; M.quad([(0, 0, T), (W, 0, T), (W, D, T), (0, D, T)], sw(B["ROOF"]))
    M.box(3, 6, 5, 9, T, T + 2.6, None, "d"); M.box(2.9, 6.1, 4.9, 9.1, T + 2.6, T + 2.72, B["CONC"]); M.tube(1.6, 6, T, T + 1.7, .8, .8, 10, sw(B["TANKY"])); M.tube(1.6, 6, T + 1.7, T + 2, .8, .05, 10, sw(B["TANKY"]), cap=False)
if __name__ == "__main__":
    bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene; mt = B["material"]
    mats = [mt("M_Env_Wall_brickC", "T_Env_Brick_BC.png", "T_Env_Brick_N.png"), mt("M_Env_StreetAtlas", "T_Env_StreetAtlas_BC.png"), mt("M_Env_StreetSign", "T_Env_StreetSign_BC.png"), mt("M_Env_Grime", "T_Env_Grime_BC.png", alpha=True)] + [None] * 3 + [mt("M_Env_StreetProps", "T_Env_StreetProps_BC.png")]
    L["Mesh"].tail = (6,)  # 이 스크립트의 7번은 빌라 벽 재질이라 칸 순서를 바꾸지 않는다
    M = L["Mesh"](); front(M); inside(M); outer(M); o = M.build("SM_Env_PilotiVilla", mats, sc); L["export"](o); print("@@", o.name, sum(len(p.vertices) - 2 for p in o.data.polygons), [m.name for m in o.data.materials], tuple(round(q, 2) for q in o.dimensions))
    json.dump(COL, open(HERE + "_villa_colliders.json", "w", encoding="utf-8"), ensure_ascii=False); bpy.ops.wm.save_as_mainfile(filepath=HERE + "SM_Env_PilotiVilla.blend")
