# 우리 가게 건물(기존 1층 벽을 덮는 벽돌 외벽과 2, 3층, 옥상)과 고칠 수 있는 빈 간판, 옆 단층 가게, 여닫는 뒷문을 만드는 블렌더 스크립트. 앞은 -Y, 건물은 왼쪽 앞 모서리가, 간판은 앞면 아래 가운데가 원점이다
import bpy, random
R = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"
_p = R + "ArtSource/Blend/Environment/build_street.py"; S = {"__name__": "street"}; exec(compile(open(_p, encoding="utf-8").read(), _p, "exec"), S)
Mesh, floorwin, window, frame, aircon, duct, swatch, material, col = (S[k] for k in "Mesh floorwin window frame aircon duct swatch material col".split())
fx = S["fx"]
G, FL, PAR, WALL, ATLAS, SIGN, CONC, DARKC, ALU, FRAME, STONE, ROOF, TANKB, TANKY, CREAM = (S[k] for k in "G FL PAR WALL ATLAS SIGN CONC DARKC ALU FRAME STONE ROOF TANKB TANKY CREAM".split())
W, D, H, T, PHOTO = 8.34, 11.07, G + 2 * FL, G + 2 * FL + PAR, 5  # 유니티에서 x 7.17 ~ -1.17, z 8.01 ~ -3.06이다. 카운터 창구(x 0.05 ~ 5.95)가 가운데에 온다
BW, BD = 1.11, 9.3  # 오른쪽으로 넓힌 부분의 폭과 깊이. 뒷집과 겹치지 않게 앞쪽만 넓힌다

def photo(M, cx, cz, s, y): M.face(cx - s / 2, cx + s / 2, cz - s / 2, cz + s / 2, y, [(0, 0), (1, 0), (1, 1), (0, 1)], PHOTO)  # 돈까스 도시락 사진

def sidewin(M, L, xs, rng):  # 옆면 2, 3층의 작은 창
    for f in (0, 1):
        z = G + f * FL + 1.1
        for x in xs:
            w = rng.choice([.5, .7]); M.face(x - w, x + w, z, z + 1.1, -.015, window(rng.choice([0, 1, 3, 8, 10]))); frame(M, x - w, x + w, z, z + 1.1, -.012, ALU, [.5]); M.box(x - w - .06, x + w + .06, -.1, 0, z - .07, z, CONC, "b"); M.grime(x - w, x + w, z - 1.0, z - .07, "short")

def cap(M, L): M.grime(0, L / 2, T - 1.6, T, "long"); M.grime(L / 2, L, T - 1.8, T, "long"); M.box(-.04, L + .04, -.07, .2, T, T + .1, CONC, "bd")

def inner_jamb(M, a, b, h, y=.11, t=.015, e=.045, d=.05):  # 뒷문 안쪽 문틀. 벽에 붙은 테두리와, 문짝 가장자리를 가리는 비스듬한 문받이
    u = col("WHITE"); [M.paint(*q, "WHITE", "d") for q in ((a - .05, a, y, y + t, 0, h + .05), (b, b + .05, y, y + t, 0, h + .05))]; M.paint(a, b, y, y + t, h, h + .05, "WHITE", "dlr")
    for x, s in ((a, 1), (b, -1)): c = x + s * e; fx.sq(M, [(x, y + t, 0), (c, d, 0), (c, d, h), (x, y + t, h)], (s, 1, 0), u, SIGN); fx.sq(M, [(x, d, 0), (c, d, 0), (c, d, h), (x, d, h)], (0, -1, 0), u, SIGN)
    fx.sq(M, [(a, y + t, h), (b, y + t, h), (b, d, h - e), (a, d, h - e)], (0, 1, -1), u, SIGN); fx.sq(M, [(a, d, h - e), (b, d, h - e), (b, d, h), (a, d, h)], (0, -1, 0), u, SIGN)
def shop_building(mats, sc):
    M = Mesh(); rng = random.Random(12)
    # 앞면. 가운데 1층은 카운터 창구라 비운다.
    M.wall(1.22, 7.12, 2.56, 2.7); M.wall(0, W, 2.7, G)
    for a, b in ((0, 1.22), (7.12, W)): M.wall(a, b, 0, 2.7); M.box(a - (.03 if a == 0 else 0), b + (.03 if a else 0), -.03, 0, 0, .35, STONE, "bd"); M.grime(a, b, .35, 1.3, "splash")
    M.busy = [(0, W, 2.6, T)]
    for f in (0, 1): floorwin(M, W, G + f * FL, "punch", FRAME, rng)
    M.wall(0, W, H, T); cap(M, W); M.box(-.02, W + .02, -.05, 0, G - .02, G + .1, STONE, "b"); [fx.drain(M, q, G + .15, T - .08, "wall") for q in (.15, W - .15)]; [aircon(M, W * q - .425, G + .12) for q in (.25, .75)]
    x = W - .3; M.box(x - .06, x + .06, -1.0, -.2, 4.35, 5.15, FRAME, "lr"); [M.box(x - .03, x + .03, -.2, 0, b, b + .06, FRAME, "fb") for b in (4.5, 4.95)]  # 골목 쪽 모서리의 작은 돌출 간판
    for s in (1, -1): M.at(x + .06 * s, -.6, 0, s); M.face(-.4, .4, 4.35, 5.15, 0, col("INK"), SIGN); photo(M, 0, 4.75, .72, -.004)
    # 골목 쪽 옆면
    M.at(W, 0, 0, 1); M.wall(0, D, 0, T); M.grime(0, D, 0, 1.1, "splash"); sidewin(M, D, (2.4, 5.6, 8.8), rng); cap(M, D); aircon(M, 5.1, G + .15); aircon(M, 8.3, G + FL + .15); fx.drain(M, 4.15, 0, T - .08); fx.gas(M, .55, G + FL + 1.2, [G + .5, G + FL + .5])
    # 오른쪽 낮은 가게 쪽 옆면
    M.at(0, BD, 0, -1); M.wall(0, BD, 0, T); sidewin(M, BD, (1.5, 7.0), rng); cap(M, BD); M.at(BW, BD, -1, 0); M.wall(0, BW, 0, T); cap(M, BW); M.at(BW, D, 0, -1); M.wall(0, D - BD, 0, T); cap(M, D - BD)
    # 뒷마당 쪽 뒷면. 뒷문 자리를 비우고 작은 차양을 단다.
    M.at(W, D, -1, 0); a, b, w = 5.99, 7.07, W - BW; M.wall(0, a, 0, 2.1); M.wall(b, w, 0, 2.1); M.wall(0, w, 2.1, G); M.grime(0, a - .1, 0, 1.1, "splash"); M.busy = [(3.0, 4.2, 0, T)]
    fx.jamb(M, a, b, 2.1, .03, .06, col("WHITE"), SIGN); inner_jamb(M, a, b, 2.1); fx.canopy(M, a - .24, b + .14, 2.68, .85, .2, "INK", fr=ALU)
    for f in (0, 1): floorwin(M, w, G + f * FL, "punch", ALU, rng)
    duct(M, 3.6, 2.2, T + .5); M.wall(0, w, H, T); cap(M, w)
    # 옥상
    M.at(); M.quad([(0, 0, T), (W, 0, T), (W, BD, T), (0, BD, T)], swatch(ROOF)); M.quad([(BW, BD, T), (W, BD, T), (W, D, T), (BW, D, T)], swatch(ROOF)); M.box(3.9, 6.5, 4.5, 7.5, T, T + 2.5, None, "d"); M.box(3.8, 6.6, 4.4, 7.6, T + 2.5, T + 2.62, CONC); M.tube(2.0, 5.5, T, T + 1.7, .8, .8, 10, swatch(TANKB)); M.tube(2.0, 5.5, T + 1.7, T + 2.0, .8, .05, 10, swatch(TANKB), cap=False)
    return M.build("SM_Env_OurShop", mats, sc)

def shop_sign(mats, sc):  # 차양을 감싸는 검정 간판. 아래에 노란 띠, 왼쪽에 돈까스 도시락 사진, 글자 자리는 비워 둔다
    M = Mesh(); w, h, d = 4.21, .98, 1.22; I = col("INK")
    M.box(-w, w, 0, d, 0, h, I, "bd", SIGN); M.quad([(-w, d, 0), (w, d, 0), (w, 0, 0), (-w, 0, 0)], swatch(CREAM))
    M.paint(-w, w, -.03, 0, .05, .17, "YEL", "b", True)
    for s in (-1, 1): x = s * w; M.paint(min(x, x + s * .03), max(x, x + s * .03), -.03, d, .05, .17, "YEL", "r" if s < 0 else "l", True)
    M.box(-w - .04, w + .04, -.05, .03, h, h + .05, ALU, "b"); M.box(-w - .04, w + .04, -.05, .03, -.02, .05, ALU, "b")
    M.box(-w - .04, -w, -.05, .03, .05, h, ALU, "btd"); M.box(w, w + .04, -.05, .03, .05, h, ALU, "btd")
    photo(M, -w + .52, .575, .74, -.02); M.box(-w + .13, -w + .91, -.018, 0, .185, .965, FRAME, "b")
    return M.build("SM_Env_ShopSign", mats, sc)

def back_door(sc):  # 흰 철문. 원점이 경첩이고 왼쪽(-X)으로 뻗는다. 0 칠한 철판, 1 둥근 손잡이와 경첩
    M = Mesh(); me = (swatch(ALU), 1); fx.leaf(M, -1.07, 0, .02, 2.09, 0, .042, swatch(ALU), 0, me, True, -1); fx.hinges(M, -.003, -.006, .02, 2.09, me); o = M.build("SM_Env_BackDoor", [material("M_Env_SteelDoor", "T_Env_SteelDoor_BC.png"), material("M_Env_DoorKnob", "T_Env_StreetAtlas_BC.png")], sc)
    uv = o.data.uv_layers[0].data
    for p in o.data.polygons:  # 앞뒤 면에 그림을 정면으로 비춘다. 왼쪽 반이 앞면, 오른쪽 반이 뒷면이다
        for i in p.loop_indices if p.material_index == 0 else (): q = o.data.vertices[o.data.loops[i].vertex_index].co; uv[i].uv = ((q.x + 1.08) / 2.18 + (.5 if q.y > .02 else 0) + q.y * .1, q.z / 2.1 - q.y * .1 + .003)
    return o

def main():
    sc = bpy.data.scenes.get("우리 가게") or bpy.data.scenes.new("우리 가게"); bpy.context.window.scene = sc
    for o in list(sc.collection.objects): me = o.data; bpy.data.objects.remove(o); bpy.data.meshes.remove(me)
    m = [material("M_Env_Brick_Beige", "T_Env_Brick_BC.png", "T_Env_Brick_N.png"), material("M_Env_StreetAtlas", "T_Env_StreetAtlas_BC.png"), material("M_Env_StreetSign", "T_Env_StreetSign_BC.png"), material("M_Env_Grime", "T_Env_Grime_BC.png", alpha=True), material("M_Env_StreetGlass", "T_Env_StreetGlass_BC.png")]
    p = m + [material("M_Env_ShopSignPhoto", "T_Env_ShopSignPhoto_BC.png")]; S["STAND"].clear(); low = next(b for b in S["B"] if b["n"] == "LowShop")
    return sc, [shop_building(p, sc), shop_sign(p, sc), S["building"](low, [material("M_Env_Brick_White", "T_Env_Brick_BC.png", "T_Env_Brick_N.png")] + m[1:] + [material("M_Env_Leaf", "T_Env_Leaf_BC.png", alpha=True)], sc), back_door(sc)]
