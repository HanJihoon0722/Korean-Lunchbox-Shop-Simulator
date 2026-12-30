# 지상 변압기, 가스 계량기, 자판기, 음료 상자, 휴지통, 신호등 머리를 그리는 부품 모음. 그림은 T_Env_StreetGear 한 장이고 앞은 -y다
import json, math, random
from mathutils import Vector as V
import _street_fixtures as fx
from _street_fixtures import sq, turn, pipe
GEAR = 7; J = json.load(open("C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/ArtSource/Blend/Environment/_street_gear_atlas.json")); S = 2048
PLAIN = {"green", "greenD", "steel", "dark", "yel", "cream", "brass", "red", "black", "glass", "brownG", "crateY", "crateB", "blueP", "creamP"}
def at(k, u, v): x, y, w, h = J[k]; return ((x + 1 + (w - 2) * u) / S, 1 - (y + h - 1 - (h - 2) * v) / S)  # 칸 안의 자리. v 0이 아래다
def uv(k, u0=0, u1=1, v0=0, v1=1):
    if k in PLAIN: u0, u1, v0, v1 = .25, .75, .25, .75
    return [at(k, u0, v0), at(k, u1, v0), at(k, u1, v1), at(k, u0, v1)]
def box(M, x0, x1, y0, y1, z0, z1, k, skip="", **f): M.box(x0, x1, y0, y1, z0, z1, uv(k), skip + "".join(f), GEAR); sides(M, x0, x1, y0, y1, z0, z1, f)
def sides(M, x0, x1, y0, y1, z0, z1, f):  # 면마다 다른 그림을 붙인다
    P = dict(f=[(x0, y0, z0), (x1, y0, z0), (x1, y0, z1), (x0, y0, z1)], b=[(x1, y1, z0), (x0, y1, z0), (x0, y1, z1), (x1, y1, z1)], l=[(x0, y1, z0), (x0, y0, z0), (x0, y0, z1), (x0, y1, z1)], r=[(x1, y0, z0), (x1, y1, z0), (x1, y1, z1), (x1, y0, z1)], t=[(x0, y0, z1), (x1, y0, z1), (x1, y1, z1), (x0, y1, z1)])
    for k, n in f.items(): M.quad(P[k], uv(n) if isinstance(n, str) else n, GEAR)
def frustum(M, a, b, z0, z1, k, top=None):  # 아래 네모 a에서 위 네모 b로 좁아지는 띠
    A, B = ([(q[0], q[2]), (q[1], q[2]), (q[1], q[3]), (q[0], q[3])] for q in (a, b))
    for i in range(4): j = (i + 1) % 4; M.quad([(*A[i], z0), (*A[j], z0), (*B[j], z1), (*B[i], z1)], uv(k), GEAR)
    if top: M.quad([(*p, z1) for p in B], uv(top), GEAR)

def transformer(M):  # 폭 1.04, 깊이 .74, 높이 1.42. 앞면 가운데 바닥이 원점이다
    w, d = .52, .74; box(M, -w - .04, w + .04, -.06, d + .06, 0, .1, "pad", "d", f="pad", b="pad", l="pad", r="pad", t="pad")
    box(M, -w, w, 0, d, .1, 1.3, "green", "td", f="trF", b="trS", l="trS", r="trS")
    box(M, -w - .03, w + .03, -.045, d + .03, 1.3, 1.335, "greenD", "t"); frustum(M, (-w - .03, w + .03, -.045, d + .03), (-w + .06, w - .06, .06, d - .1), 1.335, 1.42, "trT", "trT")
    for s in (-1, 1):
        for z in (.3, .72, 1.12): turn(M, (s * (w - .008), -.008, z), (0, 0, 1), [(0, 0), (.013, 0), (.013, .1), (0, .1)], 8, uv("steel"), GEAR)  # 경첩
        for y in (.2, d - .2): turn(M, (s * .3, y, 1.375), (0, 0, 1), [(.03, 0), (.03, .05), (.012, .06), (.012, .085), (0, .085)], 8, uv("dark"), GEAR)  # 들어 올리는 고리 자리
    box(M, .034, .056, -.034, 0, .74, .86, "steel", "b"); turn(M, (.045, -.03, .7), (0, 0, 1), [(0, 0), (.017, 0), (.017, .035), (0, .035)], 8, uv("brass"), GEAR); pipe(M, [(.033, -.03, .735), (.033, -.03, .76), (.057, -.03, .76), (.057, -.03, .735)], .004, uv("steel"), GEAR, 5)

def meter(M, x, z, main=None):  # 가정용 가스 계량기. 두 쪽을 맞물린 철 통이고 왼쪽 관으로 들어와 오른쪽 관으로 나간다. main은 위로 지나가는 관의 높이
    c, hw, h, F, Bk, m = x + .15, .15, .34, -.235, -.06, -.145; r = .045; n = 3 if fx.far else 5
    def loop(g, y, q=0): return [(c + sx * (hw - g - q) + (q * math.cos(a)), y, z + h / 2 + sz * (h / 2 - g - q) + q * math.sin(a)) for sx, sz, a0 in ((1, -1, -math.pi / 2), (1, 1, 0), (-1, 1, math.pi / 2), (-1, -1, math.pi)) for a in [a0 + math.pi / 2 * i / n for i in range(n + 1)]]
    O = V((c, 0, z + h / 2)); L = [loop(.03, F, r), loop(.012, F + .022, r), loop(.012, m - .008, r), loop(-.006, m - .008, r), loop(-.006, m + .008, r), loop(.012, m + .008, r), loop(.012, Bk, r)]
    front = lambda p: at("meterF", (p[0] - x - .012) / (.3 - .024), (p[2] - z - .012) / (h - .024)); K = len(L[0])
    M.quad(L[0], [front(p) for p in L[0]], GEAR)
    for i, (A, B) in enumerate(zip(L, L[1:])):
        for k in range(K):
            j = (k + 1) % K; out = V(A[k]) + V(A[j]) - O * 2; out.y = 0; out = out.normalized() + V((0, (-1.2 if i == 0 else -30 if i == 2 else 30 if i == 4 else 0), 0)); nn = [((V(p) - O) * V((1, 0, 1))).normalized() for p in (A[k], A[j], B[j], B[k])] if i in (1, 3, 5) else None
            v0, v1 = (A[k][2] - z) / h, (A[j][2] - z) / h; e = i / 6; sq(M, [A[k], A[j], B[j], B[k]], out, [at("meterS", .1 + e * .8, min(1, max(0, v0))), at("meterS", .1 + e * .8, min(1, max(0, v1))), at("meterS", .24 + e * .8, min(1, max(0, v1))), at("meterS", .24 + e * .8, min(1, max(0, v0)))], GEAR, nn)
    t = z + h; Y, SG = fx.col("YEL"), fx.SIGN; y = -.145
    for q in (.075, .225): turn(M, (x + q, y, t - .012), (0, 0, 1), [(.026, 0), (.026, .018), (.034, .02), (.034, .046), (.024, .05), (.024, .062)], 6, uv("steel"), GEAR)  # 이음 너트
    if not fx.far: box(M, x + .1, x + .2, Bk, 0, z + .08, z + .12, "steel", "b"); box(M, x + .1, x + .2, Bk, 0, z + .25, z + .29, "steel", "b")
    pipe(M, [(x + .225, y, t + .04), (x + .225, y, t + .16), (x + .225, .02, t + .16)], .017, Y, SG); turn(M, (x + .225, -.012, t + .16), (0, 1, 0), [(.032, 0), (.032, .012)], 10, uv("steel"), GEAR); turn(M, (x + .225, -.012, t + .16), (0, -1, 0), [(.032, 0), (.017, .004)], 10, uv("steel"), GEAR)
    if main: pipe(M, [(x + .075, y, t + .04), (x + .075, y, main), (x + .075, -.05, main)], .017, Y, SG); turn(M, (x + .075, -.075, main), (0, 1, 0), [(.0, 0), (.026, 0), (.026, .025)], 8, Y, SG)
    else: pipe(M, [(x + .075, y, t + .04), (x + .075, y, t + .3), (x + .075, .02, t + .3)], .017, Y, SG); turn(M, (x + .075, -.012, t + .3), (0, -1, 0), [(.032, 0), (.017, .004)], 10, uv("steel"), GEAR)
    if not fx.far:  # 잠금 손잡이
        turn(M, (x + .075, y, t + .085), (0, 0, 1), [(.017, 0), (.026, .005), (.026, .02), (.021, .024), (.021, .04), (.026, .044), (.026, .06), (.017, .065)], 8, uv("brass"), GEAR); turn(M, (x + .075, y - .02, t + .117), (0, -1, 0), [(.009, 0), (.009, .022), (0, .022)], 6, uv("steel"), GEAR); box(M, x + .066, x + .084, y - .046, y - .04, t + .108, t + .19, "yel")

def vending(M, x, y):  # 폭 .74, 깊이 .62, 높이 1.87. 앞면 가운데 바닥이 원점이다
    w = .37; box(M, x - w + .03, x + w - .03, y + .04, y + .58, 0, .05, "dark", "td"); V0 = lambda q: q  # 앞면은 유리창 자리를 안으로 들인다
    T = 1.87; z = lambda v: .05 + (T - .05) * v; X = lambda u: x - w + 2 * w * u; u0, u1, v0, v1 = .083, .917, .505, .975; F = lambda a, b, c, d, yy=0: M.quad([(X(a), y + yy, z(c)), (X(b), y + yy, z(c)), (X(b), y + yy, z(d)), (X(a), y + yy, z(d))], uv("vend", a, b, c, d), GEAR)
    F(0, 1, 0, v0); F(0, 1, v1, 1); F(0, u0, v0, v1); F(u1, 1, v0, v1); F(u0, u1, v0, v1, .035); g = .035
    for p in ([(X(u0), y, z(v0)), (X(u1), y, z(v0)), (X(u1), y + g, z(v0)), (X(u0), y + g, z(v0))], [(X(u1), y, z(v1)), (X(u0), y, z(v1)), (X(u0), y + g, z(v1)), (X(u1), y + g, z(v1))], [(X(u0), y, z(v1)), (X(u0), y, z(v0)), (X(u0), y + g, z(v0)), (X(u0), y + g, z(v1))], [(X(u1), y, z(v0)), (X(u1), y, z(v1)), (X(u1), y + g, z(v1)), (X(u1), y + g, z(v0))]): M.quad(p, uv("dark"), GEAR)
    box(M, x - w, x + w, y, y + .62, .05, T, "red", "fd", l="vendS", r="vendS", b="vendS"); box(M, x - w - .008, x + w + .008, y - .035, y + .01, T - .035, T + .02, "red")
    a, b, c, d = .165, .775, .162, .248; box(M, X(a), X(b), y - .012, y, z(c), z(d), "dark", "b", f=uv("vend", a, b, c, d))  # 꺼내는 곳 덮개

def crate(M, x, y, z, k, full, seed=0):  # 음료 빈 병 상자. 폭 .44, 깊이 .33, 높이 .28. 가운데 바닥이 원점이다
    w, d, h, t = .22, .165, .28, .014; box(M, x - w, x + w, y - d, y + d, z, z + h, "crate" + k, "td", f="crate%sL" % k, b="crate%sL" % k, l="crate%sS" % k, r="crate%sS" % k); c = uv("crate" + k)
    for a, b, e, f in ((-w - .006, w + .006, -d - .006, -d + t), (-w - .006, w + .006, d - t, d + .006), (-w - .006, -w + t, -d + t, d - t), (w - t, w + .006, -d + t, d - t)): M.box(x + a, x + b, y + e, y + f, z + h - .018, z + h, c, "", GEAR)
    I = z + h - .15; M.quad([(x - w + t, y - d + t, I), (x + w - t, y - d + t, I), (x + w - t, y + d - t, I), (x - w + t, y + d - t, I)], uv("black"), GEAR); q = z + h - .018
    for p in ([(x + w - t, y - d + t), (x - w + t, y - d + t)], [(x - w + t, y + d - t), (x + w - t, y + d - t)], [(x - w + t, y - d + t), (x - w + t, y + d - t)], [(x + w - t, y + d - t), (x + w - t, y - d + t)]): M.quad([(*p[0], I), (*p[1], I), (*p[1], q), (*p[0], q)], c, GEAR)
    n, m = 5, 4; sx, sy = (2 * w - 2 * t) / n, (2 * d - 2 * t) / m; R = random.Random(seed)
    for i in range(1, n): M.box(x - w + t + i * sx - .003, x - w + t + i * sx + .003, y - d + t, y + d - t, I, z + h - .05, c, "dfb", GEAR)
    for i in range(1, m): M.box(x - w + t, x + w - t, y - d + t + i * sy - .003, y - d + t + i * sy + .003, I, z + h - .052, c, "dlr", GEAR)
    for i in range(n):
        for j in range(m):
            if R.random() < full: u = uv("glass" if R.random() < .75 else "brownG"); p = (x - w + t + (i + .5) * sx, y - d + t + (j + .5) * sy, I); cap = R.random() < .15; turn(M, p, (0, 0, 1), [(.029, 0), (.029, .05), (.013, .095), (.012, .135), (.0145, .138), (.0145, .15)] + ([] if cap else [(.008, .15), (.008, .12), (0, .12)]), 7, u, GEAR, True); cap and turn(M, (p[0], p[1], I + .138), (0, 0, 1), [(.0165, 0), (.0165, .014), (0, .016)], 7, uv("steel"), GEAR)

def bin(M, x, y, r, h, k, a=0):  # 뚜껑 덮인 플라스틱 통. 몸통 그림을 한 바퀴 두르고, 테와 옆 손잡이가 있다
    n = 20; P = [(.76, 0), (.78, .012), (.845, .32), (.87, .325), (.87, .36), (.853, .365), (.93, .76), (.955, .765), (.955, .8), (.937, .805), (.965, .95), (1.03, .955), (1.03, 1)]; K = "bin" + k
    ang = lambda i: a + i * 2 * math.pi / n; pt = lambda q, i: (x + r * q[0] * math.cos(ang(i)), y + r * q[0] * math.sin(ang(i)), h * q[1])
    for A, B in zip(P, P[1:]):
        dz, dr = (B[1] - A[1]) * h, (B[0] - A[0]) * r; l = math.hypot(dz, dr); nz, nr = -dr / l, dz / l
        for i in range(n): N = [(math.cos(ang(q)) * nr, math.sin(ang(q)) * nr, nz) for q in (i, i + 1, i + 1, i)]; M.quad([pt(A, i), pt(A, i + 1), pt(B, i + 1), pt(B, i)], [at(K, i / n, A[1]), at(K, (i + 1) / n, A[1]), at(K, (i + 1) / n, B[1]), at(K, i / n, B[1])], GEAR, N)
    L = [(1.09, .955), (1.1, 1.0), (1.07, 1.03), (.98, 1.045), (.95, 1.075), (.7, 1.115), (.66, 1.105), (.4, 1.125), (0, 1.13)]; C = "lid" + k; cu = lambda q, i: at(C, .5 + .49 * q[0] / 1.1 * math.cos(ang(i)), .5 + .49 * q[0] / 1.1 * math.sin(ang(i)))
    M.quad([pt((1.09, .955), -i) for i in range(n)], [cu((1.0, 0), i) for i in range(n)], GEAR)
    for A, B in zip(L, L[1:]):
        dz, dr = (B[1] - A[1]) * h, (B[0] - A[0]) * r; l = math.hypot(dz, dr); nz, nr = -dr / l, dz / l
        for i in range(n):
            p = [pt(A, i), pt(A, i + 1), pt(B, i + 1), pt(B, i)]; u = [cu(A, i), cu(A, i + 1), cu(B, i + 1), cu(B, i)]; N = [(math.cos(ang(q)) * nr, math.sin(ang(q)) * nr, nz) for q in (i, i + 1, i + 1, i)]
            if B[0] == 0: p, u, N = p[:3], u[:3], N[:3]
            M.quad(p, u, GEAR, N)
    c = uv("blueP" if k == "Blue" else "creamP"); ca, sa = math.cos(a + .6), math.sin(a + .6); q = r * .42; z = h * 1.112
    pipe(M, [(x - ca * q, y - sa * q, z - .01), (x - ca * q, y - sa * q, z + .055), (x + ca * q, y + sa * q, z + .055), (x + ca * q, y + sa * q, z - .01)], .013, c, GEAR, 8, 3)
    for s in (0, math.pi): e = V((math.cos(a + s), math.sin(a + s), 0)); g = V((-e.y, e.x, 0)); o = V((x, y, h * .84)) + e * r * .95; pipe(M, [o - g * .055, o - g * .055 + e * .035, o + g * .055 + e * .035, o + g * .055], .01, c, GEAR, 6)

def hood(M, path, depth, th=.007, k="hood"):  # 테두리를 따라 앞으로 나온 차양. path는 (x, z) 점, depth는 점마다 튀어나온 길이. 안팎과 앞 끝을 모두 막는다
    N = len(path); T = []
    for i in range(N): a, b = path[max(0, i - 1)], path[min(N - 1, i + 1)]; l = math.hypot(b[0] - a[0], b[1] - a[1]) or 1; T.append((-(b[1] - a[1]) / l, (b[0] - a[0]) / l))
    L = [0]
    for a, b in zip(path, path[1:]): L.append(L[-1] + math.hypot(b[0] - a[0], b[1] - a[1]))
    f = 1.045; cx, cz = sum(p[0] for p in path) / N, sum(p[1] for p in path) / N
    def pt(i, front, out): s = f if front else 1; return (cx + (path[i][0] - cx) * s + T[i][0] * (th if out else 0), -depth[i] if front else 0, cz + (path[i][1] - cz) * s + T[i][1] * (th if out else 0))
    for i in range(N - 1):
        j = i + 1; u = lambda a, b: at(k, .05 + .9 * L[a] / L[-1], .05 + .9 * b); o = V((T[i][0] + T[j][0], 0, T[i][1] + T[j][1])); n = lambda s: [V((T[q][0] * s, 0, T[q][1] * s)).normalized() for q in (i, j, j, i)]
        for s, w in ((1, True), (-1, False)): sq(M, [pt(i, 0, w), pt(j, 0, w), pt(j, 1, w), pt(i, 1, w)], o * s, [u(i, 0), u(j, 0), u(j, 1), u(i, 1)], GEAR, n(s))
        sq(M, [pt(i, 1, 0), pt(j, 1, 0), pt(j, 1, 1), pt(i, 1, 1)], (0, -1, 0), uv("dark"), GEAR)
    for i, s in ((0, -1), (N - 1, 1)): a, b = path[i], path[i + s * -1]; sq(M, [pt(i, 0, 0), pt(i, 1, 0), pt(i, 1, 1), pt(i, 0, 1)], (a[0] - b[0], 0, a[1] - b[1]), uv("dark"), GEAR)

def walkhead(M, z, k):  # 보행자 신호 한 칸. 가운데 높이 z. 위와 양옆을 깊은 차양이 감싼다
    h, r = .19, .035; box(M, -h, h, 0, .17, z - h, z + h, "hood", "", f="hood"); box(M, -h + .02, h - .02, .17, .2, z - h + .03, z + h - .03, "dark", "f"); q = .155
    M.quad([(-q, -.004, z - q), (q, -.004, z - q), (q, -.004, z + q), (-q, -.004, z + q)], uv(k + "Off"), GEAR)
    e = .178; P = [(-e, z - e + .02)] + [(-e, z - .05), (-e, z + e - r)] + [(-e + r - r * math.cos(a), z + e - r + r * math.sin(a)) for a in (.4, .8, 1.2)] + [(-e + r, z + e), (0, z + e + .004), (e - r, z + e)] + [(e - r + r * math.sin(a), z + e - r + r * math.cos(a)) for a in (.4, .8, 1.2)] + [(e, z + e - r), (e, z - .05), (e, z - e + .02)]
    hood(M, P, [.07 + .19 * max(0, min(1, (p[1] - z + e) / (2 * e))) ** .8 for p in P])
def walklit(M, z, k): q = .155; M.quad([(-q, -.009, z - q), (q, -.009, z - q), (q, -.009, z + q), (-q, -.009, z + q)], uv(k + "On"), GEAR)
def carhead(M, xs, z, ks):  # 차 신호. 둥근 렌즈마다 아래만 트인 통 모양 차양을 단다
    w, h = abs(xs[-1] - xs[0]) / 2 + .2, .205; c = .06; R = [(-w + c, z - h), (w - c, z - h), (w, z - h + c), (w, z + h - c), (w - c, z + h), (-w + c, z + h), (-w, z + h - c), (-w, z - h + c)]
    M.quad([(a, 0, b) for a, b in R], [at("hood", .5 + a / w * .45, .5 + (b - z) / h * .45) for a, b in R], GEAR); M.quad([(a, .2, b) for a, b in R[::-1]], uv("dark") * 2, GEAR)
    for a, b in zip(R, R[1:] + R[:1]): M.quad([(b[0], 0, b[1]), (a[0], 0, a[1]), (a[0], .2, a[1]), (b[0], .2, b[1])], uv("hood"), GEAR)
    for x, k in zip(xs, ks): disc(M, x, z, k + "Off", -.005); A = [math.radians(-50 + 280 * i / 16) for i in range(17)][::-1]; hood(M, [(x + .172 * math.cos(a), z + .172 * math.sin(a)) for a in A], [.06 + .19 * max(0, (math.sin(a) + .77) / 1.77) for a in A])
def disc(M, x, z, k, y, r=.165, n=20): M.quad([(x + r * math.cos(a), y, z + r * math.sin(a)) for a in (2 * math.pi * i / n for i in range(n))], [at(k, .5 + .5 * math.cos(a), .5 + .5 * math.sin(a)) for a in (2 * math.pi * i / n for i in range(n))], GEAR)
