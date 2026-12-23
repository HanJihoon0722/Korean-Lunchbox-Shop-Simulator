# 우리 가게 건물(기존 1층 벽을 덮는 벽돌 외벽과 2, 3층, 옥상)과 고칠 수 있는 빈 간판, 옆 단층 가게를 만드는 블렌더 스크립트. 앞은 -Y, 건물은 왼쪽 앞 모서리가, 간판은 앞면 아래 가운데가 원점이다
import bpy, random
R = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"
_p = R + "ArtSource/Blend/Environment/build_street.py"; S = {"__name__": "street"}; exec(compile(open(_p, encoding="utf-8").read(), _p, "exec"), S)
Mesh, floorwin, window, frame, aircon, duct, swatch, material, col = (S[k] for k in "Mesh floorwin window frame aircon duct swatch material col".split())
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

def shop_building(mats, sc):
    M = Mesh(); rng = random.Random(12)
    # 앞면. 가운데 1층은 카운터 창구라 비운다.
    M.wall(1.22, 7.12, 2.56, 2.7); M.wall(0, W, 2.7, G)
    for a, b in ((0, 1.22), (7.12, W)): M.wall(a, b, 0, 2.7); M.box(a - (.03 if a == 0 else 0), b + (.03 if a else 0), -.03, 0, 0, .35, STONE, "bd"); M.grime(a, b, .35, 1.3, "splash")
    M.busy = [(0, W, 2.6, T)]
    for f in (0, 1): floorwin(M, W, G + f * FL, "punch", FRAME, rng)
    M.wall(0, W, H, T); cap(M, W); M.box(-.02, W + .02, -.05, 0, G - .02, G + .1, STONE, "b"); [M.box(q, q + .1, -.1, 0, G + .1, T - .2, ALU, "b") for q in (.1, W - .2)]; [aircon(M, W * q - .425, G + .12) for q in (.25, .75)]
    x = W - .3; M.box(x - .06, x + .06, -1.0, -.2, 4.35, 5.15, FRAME, "lr"); [M.box(x - .03, x + .03, -.2, 0, b, b + .06, FRAME, "fb") for b in (4.5, 4.95)]  # 골목 쪽 모서리의 작은 돌출 간판
    for s in (1, -1): M.at(x + .06 * s, -.6, 0, s); M.face(-.4, .4, 4.35, 5.15, 0, col("INK"), SIGN); photo(M, 0, 4.75, .72, -.004)
    # 골목 쪽 옆면
    M.at(W, 0, 0, 1); M.wall(0, D, 0, T); M.grime(0, D, 0, 1.1, "splash"); sidewin(M, D, (2.4, 5.6, 8.8), rng); cap(M, D); aircon(M, 5.1, G + .15); aircon(M, 8.3, G + FL + .15); M.box(4.1, 4.2, -.12, -.02, .1, T - .1, ALU, "btd"); M.box(1.0, 1.05, -.07, -.01, .3, T * .6, TANKY, "btd")
    for k in range(2): M.box(9.4 + k * .42, 9.72 + k * .42, -.16, 0, 1.3, 1.75, S["ACW"], "b")  # 계량기 함
    # 오른쪽 낮은 가게 쪽 옆면
    M.at(0, BD, 0, -1); M.wall(0, BD, 0, T); sidewin(M, BD, (1.5, 7.0), rng); cap(M, BD); M.at(BW, BD, -1, 0); M.wall(0, BW, 0, T); cap(M, BW); M.at(BW, D, 0, -1); M.wall(0, D - BD, 0, T); cap(M, D - BD)
    # 뒷마당 쪽 뒷면. 뒷문 자리를 비우고 작은 차양을 단다.
    M.at(W, D, -1, 0); a, b, w = 6.17, 7.07, W - BW; M.wall(0, a, 0, 2.1); M.wall(b, w, 0, 2.1); M.wall(0, w, 2.1, G); M.grime(0, a - .1, 0, 1.1, "splash"); M.busy = [(3.0, 4.2, 0, T)]
    M.box(a - .07, a, -.04, 0, 0, 2.17, FRAME, "bd"); M.box(b, b + .07, -.04, 0, 0, 2.17, FRAME, "bd"); M.box(a, b, -.04, 0, 2.1, 2.17, FRAME, "blr")
    M.paint(a - .2, b + .12, -.7, 0, 2.32, 2.38, "INK", "b"); M.paint(a - .2, b + .12, -.72, -.7, 2.26, 2.38, "YEL", "b")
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

def main():
    sc = bpy.data.scenes.get("우리 가게") or bpy.data.scenes.new("우리 가게"); bpy.context.window.scene = sc
    for o in list(sc.collection.objects): me = o.data; bpy.data.objects.remove(o); bpy.data.meshes.remove(me)
    m = [material("M_Env_Brick_Beige", "T_Env_Brick_BC.png", "T_Env_Brick_N.png"), material("M_Env_StreetAtlas", "T_Env_StreetAtlas_BC.png"), material("M_Env_StreetSign", "T_Env_StreetSign_BC.png"), material("M_Env_Grime", "T_Env_Grime_BC.png", alpha=True), material("M_Env_StreetGlass", "T_Env_StreetGlass_BC.png")]
    p = m + [material("M_Env_ShopSignPhoto", "T_Env_ShopSignPhoto_BC.png")]; S["STAND"].clear(); low = next(b for b in S["B"] if b["n"] == "LowShop")
    return sc, [shop_building(p, sc), shop_sign(p, sc), S["building"](low, [material("M_Env_Brick_White", "T_Env_Brick_BC.png", "T_Env_Brick_N.png")] + m[1:], sc)]
