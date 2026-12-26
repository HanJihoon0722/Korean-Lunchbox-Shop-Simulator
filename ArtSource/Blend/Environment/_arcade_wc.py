# 학원 상가의 화장실 한 칸(남녀 공용)과 문 두 가지를 만드는 함수들. 두 층이 같은 자리, 같은 모양이다. build_arcade.py가 불러 쓴다
WC = dict(x0=.3, x1=3.7, z0=14.6, zp=16.6, z1=18.2, door=(1.75, 2.65), mirror=(15.05, 16.35, 1.08, 1.86), stalls=((1.38, 1.46, 2.31), (2.52, 2.62, 3.47)))  # stalls는 칸 왼쪽 끝, 문이 뚫린 곳의 왼쪽과 오른쪽


def oval(c, a, b, rx, rz, n=40, egg=0.0): return [c + a * (math.cos(i / n * 6.28318) * rx) + b * (math.sin(i / n * 6.28318) * rz * (1 + egg * math.sin(i / n * 6.28318))) for i in range(n)]


def rrect(c, a, b, ra, rb, r, k=9):
    # 모서리가 둥근 네모 고리
    r = min(r, ra * .999, rb * .999); L = []
    for q, (sa, sb) in enumerate(((1, 1), (-1, 1), (-1, -1), (1, -1))):
        for i in range(k): t = (q + i / (k - 1)) * 1.5708; L.append(c + a * (sa * (ra - r) + math.cos(t) * r) + b * (sb * (rb - r) + math.sin(t) * r))
    return L


def soften(prof, k):
    # 옆모습의 점 사이를 곡선으로 잇는다. 도기처럼 각 없이 흐른다
    P = [prof[0]] + list(prof) + [prof[-1]]; out = []
    for p0, p1, p2, p3 in zip(P, P[1:], P[2:], P[3:]):
        for i in range(k): t = i / k; out.append(tuple(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3) for a, b, c, d in zip(p0, p1, p2, p3)))
    return out + [tuple(prof[-1])]


def shellof(m, c, a, b, u, prof, pal="porcelain", egg=0.0, r=None, k=3, ring=None):
    # 고리를 u 방향으로 쌓은 껍데기. prof는 (높이, 반지름 a, 반지름 b, b 쪽으로 밀린 거리)이고, 겉을 올라가 테두리를 넘어 속으로 내려가도 한 장으로 이어진다
    P = soften(prof, k) if k > 1 else prof; cs = [c + u * q[0] + b * q[3] for q in P]
    def out(p, j): q = p - (cs[j] + cs[j + 1]) / 2; q = q - u * q.dot(u); return q.normalized() * (P[j + 1][0] - P[j][0]) - u * ((P[j + 1][1] + P[j + 1][2] - P[j][1] - P[j][2]) / 2)
    m.rings([ring(q, *g) if ring else rrect(q, a, b, g[1], g[2], r) if r else oval(q, a, b, g[1], g[2], 40, egg) for q, g in zip(cs, P)], pal, None, out); return P


def disc(m, c, a, b, u, ra, rb, pal, egg=0.0, r=None): m.cap(rrect(c, a, b, ra, rb, r) if r else oval(c, a, b, ra, rb, 40, egg), pal, B(c - u))


def water(m, c, a, b, u, P, h, egg=0.0, r=None):
    # 안쪽 벽에 꼭 맞는 수면
    q = next(g for f, g in zip(P[len(P) // 2:], P[len(P) // 2 + 1:]) if g[0] <= h); disc(m, c + u * h + b * q[3], a, b, u, q[1] + .003, q[2] + .003, "water", egg, r)


def slabbox(m, c, a, b, ra, rb, h, r=.03): e = .012; P = [(0, ra - e, rb - e, 0), (.004, ra - .002, rb - .002, 0), (e, ra, rb, 0), (h - e, ra, rb, 0), (h - .004, ra - .002, rb - .002, 0), (h, ra - e, rb - e, 0)]; U_ = V(0, 1, 0); shellof(m, c, a, b, U_, P, r=r, k=1); disc(m, c + U_ * h, a, b, U_, ra - e, rb - e, "porcelain", r=r); disc(m, c, a, b, -U_, ra - e, rb - e, "porcelain", r=r)


def tiled(m, a, b, h0, h1, name, s=.6, ref=None):
    # a에서 b까지(보는 쪽에서 왼쪽, 오른쪽) 벽에 타일을 s미터마다 되풀이해 붙인다
    L = (b - a).length; r = (b - a).normalized(); u0, v0, u1, v1 = UV[name][:4]; t = 0
    while t < L - .001:
        w = min(s, L - t); h = h0
        while h < h1 - .001: k = min(s, h1 - h); p, q = a + r * t, a + r * (t + w); U, W_ = u0 + (u1 - u0) * w / s, v0 + (v1 - v0) * k / s; e = V(0, 1, 0); m.quad(p + e * h, q + e * h, q + e * (h + k), p + e * (h + k), page(name), [(u0, v0), (U, v0), (U, W_), (u0, W_)]); h += k
        t += w


def tilefloor(m, x0, x1, z0, z1, y, name, s=.6, hole=None):
    u0, v0, u1, v1 = UV[name][:4]; xs = sorted({x0, x1} | {min(x1, x0 + s * i) for i in range(12)} | ({hole[0], hole[1]} if hole else set())); zs = sorted({z0, z1} | {min(z1, z0 + s * i) for i in range(12)} | ({hole[2], hole[3]} if hole else set()))
    for a, b in zip(xs, xs[1:]):
        for c, d in zip(zs, zs[1:]):
            if b - a < .001 or d - c < .001 or hole and hole[0] < (a + b) / 2 < hole[1] and hole[2] < (c + d) / 2 < hole[3]: continue
            f = lambda v, o: ((v - o) / s) - math.floor((min(v, v) - o) / s + 1e-6); ua, va = f(a, x0), f(c, z0); ub, vb = ua + (b - a) / s, va + (d - c) / s; q = lambda x, z: (u0 + (u1 - u0) * x, v0 + (v1 - v0) * z); m.quad(V(a, y, c), V(b, y, c), V(b, y, d), V(a, y, d), page(name), [q(ua, va), q(ub, va), q(ub, vb), q(ua, vb)])


def toilet(m, x, y, zb):
    # 앉는 변기. 물통이 벽(zb)에 붙고 앞(-z)을 본다
    X, F, U_ = V(1, 0, 0), V(0, 0, -1), V(0, 1, 0); c = V(x, y, zb - .44)
    P = shellof(m, c, X, F, U_, [(0, .122, .212, -.05), (.015, .122, .212, -.05), (.05, .112, .196, -.045), (.15, .1, .172, -.03), (.24, .128, .195, -.01), (.32, .17, .232, .012), (.37, .188, .25, .02), (.392, .19, .252, .02), (.398, .182, .243, .02), (.398, .16, .215, .02), (.388, .146, .2, .02), (.34, .138, .188, .02), (.27, .108, .148, .01), (.2, .072, .095, -.01), (.14, .05, .062, -.03), (.12, .03, .036, -.035)], egg=.08)
    disc(m, c + U_ * .121 - F * .035, X, F, U_, .032, .038, "dark"); water(m, c, X, F, U_, P, .215, .08)
    shellof(m, c + U_ * .403 + F * .02, X, F, U_, [(0, .15, .204, 0), (0, .188, .25, 0), (.006, .194, .257, 0), (.016, .192, .254, 0), (.022, .18, .24, 0), (.021, .155, .21, 0), (.012, .14, .194, 0), (.002, .143, .197, 0), (0, .15, .204, 0)], egg=.08)
    slabbox(m, V(x, y + .22, zb - .11), X, F, .105, .1, .19, .04); slabbox(m, V(x, y + .4, zb - .095), X, F, .2, .09, .335, .035); slabbox(m, V(x, y + .735, zb - .097), X, F, .212, .097, .032, .038)
    tilt = (U_ + V(0, 0, .06)).normalized(); d = V(0, 0, -1); t = V(x, y + .43, zb - .2) + tilt * .235; Q = [(0, .03, .04, 0), (0, .178, .212, 0), (.006, .19, .226, 0), (.014, .187, .222, 0), (.021, .16, .19, 0), (.025, .08, .1, 0), (.026, .01, .012, 0)]; shellof(m, t, X, tilt, d, Q, egg=.05); disc(m, t, X, tilt, -d, .034, .044, "porcelain")
    for e in (-.075, .075): m.cyl(V(x + e - .02, y + .418, zb - .205), .014, .04, "porcelain", 14, axis="x")
    m.cyl(V(x, y + .765, zb - .1), .026, .008, "chrome", 24); m.tube([V(x - .24, y + .14, zb - .01), V(x - .24, y + .14, zb - .07), V(x - .17, y + .3, zb - .09), V(x - .15, y + .41, zb - .09)], .008, "chrome", 10); m.cyl(V(x - .24, y + .14, zb - .05), .016, .04, "chrome", 14, axis="z")
    m.solid((x - .2, y, zb - .72), (x + .2, y + .42, zb)); m.solid((x - .22, y, zb - .2), (x + .22, y + .78, zb))


def squat(m, x, y, zb, h, a, b, z0):
    # 쪼그려 앉는 변기. 한 단 높은 바닥에 묻혀 있고 머리 쪽(+z)이 볼록하다
    X, F, U_ = V(1, 0, 0), V(0, 0, 1), V(0, 1, 0); L = .3; c = V(x, y + h, (z0 + .2 + zb - .32) / 2)
    tilefloor(m, a, b, z0, zb, y + h, "tilew", .3, (x - .12, x + .12, c.z - L - .004, c.z + L + .004)); m.solid((a, y, z0), (b, y + h, zb))
    P = shellof(m, c, X, F, U_, [(-.004, .168, L + .05, 0), (.012, .167, L + .049, 0), (.022, .158, L + .04, 0), (.023, .142, L + .024, 0), (.012, .124, L + .006, 0), (-.04, .113, L - .012, 0), (-.09, .098, L - .04, 0), (-.12, .07, L - .09, 0), (-.128, .03, L - .15, 0)], r=.15)
    disc(m, c - U_ * .128, X, F, U_, .032, L - .148, "porcelain", r=.15); water(m, c, X, F, U_, P, -.085, r=.15); m.cyl(c + V(0, -.127, -L + .13), .026, .003, "dark", 20)
    # 앞을 막는 둥근 덮개. 속이 빈 껍데기다
    o = c + F * (L - .11) + U_ * .012; n = 24; arc = lambda i, k: [o + F * (math.sin(i / 10 * 1.5708) * (.15 - k)) + X * (math.cos(g / n * 3.14159) * (.146 - k) * max(.03, math.cos(i / 10 * 1.5708)) ** .7) + U_ * (math.sin(g / n * 3.14159) * (.135 - k) * max(.03, math.cos(i / 10 * 1.5708)) ** .7) for g in range(n + 1)]
    for k, sg in ((0, 1), (.013, -1)):
        R_ = [arc(i, k) for i in range(11)]; vs = [[m.bm.verts.new(B(p)) for p in q] for q in R_]; uv = UV["porcelain"]
        for i in range(10):
            for g in range(n):
                f = m.bm.faces.new((vs[i][g], vs[i][g + 1], vs[i + 1][g + 1], vs[i + 1][g])); f.smooth = True; f.material_index = PORC; f.normal_update()
                if f.normal.dot(f.calc_center_median() - B(o - U_ * .02)) * sg < 0: f.normal_flip()
                for l in f.loops: l[m.ul].uv = uv[:2]
    A, D_ = arc(0, 0), arc(0, .013)
    for g in range(n): m.quad(*([A[g + 1], A[g], D_[g], D_[g + 1]] if (A[g] - A[g + 1]).cross(D_[g] - A[g]).dot(-F) < 0 else [A[g], A[g + 1], D_[g + 1], D_[g]]), PORC, [(.5, .5)] * 4)
    p = V(x, y + h, zb - .05); m.tube([p + U_ * .02 - F * .03, p + U_ * .75, p + U_ * .95 + F * .04], .014, "chrome", 14); m.lathe(p + U_ * .62, [(.0, 0), (.03, 0), (.03, .09), (.02, .11), (0, .11)], "chrome", 20); m.tube([p + U_ * .68, p + U_ * .68 - F * .1, p + U_ * .66 - F * .15], .007, "chrome", 10)


def urinal(m, xw, y, z):
    # 벽(xw)에 걸린 소변기. 왼쪽(-x)을 본다. 아래로 갈수록 넓어지고 턱이 나온다
    X, F, U_ = V(0, 0, 1), V(-1, 0, 0), V(0, 1, 0); c = V(xw, y + .82, z); n = 44
    def ring(q, d, a, b, s, *_):
        L = []
        for i in range(n): t = i / n * 6.28318; h = math.sin(t); L.append(c + F * (d + s * (.5 - h * .5) ** 1.6) + X * (math.cos(t) * a * (1 - .16 * h)) + U_ * (h * b))
        return L
    G = [(0, .15, .33, 0), (.05, .172, .35, .03), (.12, .184, .362, .1), (.16, .184, .362, .15), (.178, .176, .354, .165), (.182, .162, .34, .165), (.174, .148, .324, .16), (.13, .138, .308, .125), (.08, .126, .288, .085), (.045, .1, .25, .05), (.03, .06, .18, .035), (.038, .01, .03, .006)]
    P = soften(G, 3); rs = [ring(None, *g) for g in P]
    def out(p, j): q = p - c; q = q - F * q.dot(F); return q.normalized() * (P[j + 1][0] - P[j][0]) - F * ((P[j + 1][1] + P[j + 1][2] - P[j][1] - P[j][2]) / 2)
    m.rings(rs, "porcelain", None, out); m.cap(rs[-1], "porcelain", B(c)); g = c + F * .135 - U_ * .235; m.lathe(g, [(.034, 0), (.03, .005), (.012, .006), (0, .006)], "chrome", 24)
    m.tube([c + U_ * .33 + F * .06, c + U_ * .55 + F * .06, c + U_ * .55], .013, "chrome", 14); m.lathe(c + U_ * .45 + F * .06, [(0, 0), (.026, 0), (.026, .06), (0, .07)], "chrome", 20); m.solid((xw - .32, y + .45, z - .18), (xw, y + 1.2, z + .18))


def sink(m, xw, y, z):
    # 다리 달린 세면대. 오른쪽(+x)을 본다
    X, F, U_ = V(0, 0, 1), V(1, 0, 0), V(0, 1, 0); c = V(xw + .28, y, z)
    shellof(m, V(xw + .17, y, z), X, F, U_, [(0, .115, .115, 0), (.015, .115, .115, 0), (.06, .098, .098, 0), (.2, .078, .078, 0), (.45, .076, .076, 0), (.62, .098, .098, 0), (.7, .12, .12, 0)])
    shellof(m, c, X, F, U_, [(.62, .06, .06, -.06), (.635, .12, .1, -.05), (.69, .2, .16, -.03), (.76, .256, .21, -.008), (.81, .272, .226, 0), (.828, .274, .228, 0), (.836, .266, .22, 0), (.836, .246, .198, .004), (.824, .228, .178, .008), (.78, .21, .16, .01), (.73, .165, .122, .006), (.705, .1, .072, 0), (.698, .03, .024, 0)])
    disc(m, c + U_ * .6985, X, F, U_, .032, .026, "porcelain"); m.cyl(c + U_ * .698, .022, .004, "chrome", 24); m.cyl(c + U_ * .702, .012, .001, "dark", 16)
    slabbox(m, V(xw + .046, y + .73, z), X, F, .25, .046, .118, .03); b = V(xw + .046, y + .848, z); m.lathe(b, [(.026, 0), (.024, .02), (.016, .03), (.016, .1), (0, .11)], "chrome", 24); m.tube([b + U_ * .08, b + U_ * .15 + F * .03, b + U_ * .15 + F * .13, b + U_ * .1 + F * .15], .01, "chrome", 14); m.tube([b + U_ * .105, b + U_ * .125 + X * .05], .006, "chrome", 10)
    m.tube([V(xw + .17, y + .62, z), V(xw + .17, y + .5, z + .1), V(xw + .01, y + .5, z + .1)], .012, "chrome", 12); m.solid((xw, y + .0, z - .26), (xw + .5, y + .84, z + .26))


def plunger(m, x, y, z):
    # 뚫어뻥
    m.lathe(V(x, y, z), [(.066, 0), (.07, .012), (.066, .04), (.05, .066), (.03, .08), (.022, .1), (.018, .125), (0, .125)], "red", 28); m.tube([V(x, y + .11, z), V(x + .012, y + .6, z + .035)], .011, "wood", 8)


def brush(m, x, y, z): m.lathe(V(x, y, z), [(.05, 0), (.055, .02), (.045, .13), (.036, .13), (.034, .03)], "white", 24); m.tube([V(x, y + .06, z), V(x + .01, y + .4, z + .01)], .008, "blue", 6)


def roll(m, x, y, z, side):
    # 벽에 달린 두루마리 휴지. side는 벽에서 나오는 쪽(x)이다
    c = V(x + side * .07, y, z); m.cyl(c - V(0, 0, .052), .055, .104, "white", 28, axis="z"); m.cyl(c - V(0, 0, .058), .02, .116, "kraft", 12, axis="z"); e = V(0, 0, .05); p = c + V(side * .054, 0, 0); q = p - V(0, .17, 0)
    for a, b, d in ((p - e, p + e, 1), (p + e, p - e, -1)): m.quad(a - V(0, .17, 0), b - V(0, .17, 0), b, a, ATLAS, "white")
    m.obox(V(x, y + .03, z), V(0, 0, -side), V(0, 1, 0), V(side, 0, 0), .15, .035, .11, "chrome")


def wc(m, y):
    t = m; w = WC; x0, x1, z0, zp, z1 = w["x0"], w["x1"], w["z0"], w["zp"], w["z1"]; T = CEIL; U_ = V(0, 1, 0); d0, d1 = w["door"]; DH_ = 2.05
    # 바닥, 천장, 벽. 문과 거울이 있는 곳은 비운다
    tilefloor(t, x0, x1, z0, z1, y, "tilem", .5); t.ceil(x0, x1, z0, z1, y + T); hi = y + T; k = y + 1.8
    for a, b in ((V(x0, 0, z1), V(x1, 0, z1)), (V(x1, 0, z1), V(x1, 0, z0))): tiled(t, a, b, y, k, "tilew"); t.quad(a + U_ * k, b + U_ * k, b + U_ * hi, a + U_ * hi, ATLAS, "cream")
    t.quad(V(x1, k, z0), V(x0, k, z0), V(x0, hi, z0), V(x1, hi, z0), ATLAS, "cream") if k > y + DH_ else (t.quad(V(x1, k, z0), V(d1, k, z0), V(d1, hi, z0), V(x1, hi, z0), ATLAS, "cream"), t.quad(V(d0, k, z0), V(x0, k, z0), V(x0, hi, z0), V(d0, hi, z0), ATLAS, "cream"), t.quad(V(d1, y + DH_, z0), V(d0, y + DH_, z0), V(d0, hi, z0), V(d1, hi, z0), ATLAS, "cream"))
    tiled(t, V(x1, 0, z0), V(d1, 0, z0), y, k, "tilew"); tiled(t, V(d0, 0, z0), V(x0, 0, z0), y, k, "tilew")
    tiled(t, V(x0, 0, z0), V(x0, 0, z1), y, k, "tilew"); t.quad(V(x0, k, z0), V(x0, k, z1), V(x0, hi, z1), V(x0, hi, z0), ATLAS, "cream"); a, b, h0, h1 = w["mirror"]; h0 += y; h1 += y
    t.box((d0, y - .02, z0 - .23), (d1, y + .012, z0 + .03), "grey", skip="d", col=False)   # 문턱. 벽 두께만큼 바닥이 비지 않게 덮는다
    for s in ((x0 - .2, z0 - .2, x0, z1), (x1, z0 - .2, x1 + .2, z1), (x0 - .2, z1, x1 + .2, z1 + .2)): m.solid((s[0], y, s[1]), (s[2], hi, s[3]))
    L, R, K, D = Wall(t, V(x0, y, z0), V(1, 0, 0)), Wall(t, V(x1, y, z0), V(-1, 0, 0)), Wall(t, V(x0, y, z1), V(0, 0, -1)), Wall(t, V(x0, y, z0), V(0, 0, 1)); at = lambda q, x, z: (V(x, y, z) - q.o).dot(q.r)
    # 거울 테두리와 선반, 세면대 둘
    c = (a + b) / 2; W_ = b - a; [L.slab(at(L, x0, c), h, W_ + .06, .03, .025, "chrome", skip="b") for h in (h0 - y - .03, h1 - y)]; [L.slab(at(L, x0, z), h0 - y, .03, h1 - h0, .025, "chrome", skip="b") for z in (a - .015, b + .015)]
    for z in (15.32, 16.08): sink(t, x0, y, z)
    L.slab(at(L, x0, 15.7), .97, .5, .015, .11, "chrome", skip=""); p = V(x0 + .06, y + .985, 15.62); t.lathe(p, [(0, 0), (.033, 0), (.036, .02), (.036, .11), (.02, .13), (.012, .135), (.012, .16), (0, .16)], "mint", 28); t.tube([p + U_ * .155, p + U_ * .185, p + U_ * .185 + V(.05, 0, 0)], .006, "white"); t.lathe(p + V(0, 0, .17), [(0, 0), (.04, 0), (.045, .012), (.03, .022), (0, .024)], "cream", 28)
    q = V(x0 + .02, y + 1.45, 16.5); t.tube([V(x0, y + 1.45, 16.5), q + V(.05, 0, 0)], .006, "chrome"); L.panel(at(L, x0, 16.5), 1.0, .16, .45, .04, "stripeG"); L.slab(at(L, x0, 16.5), 1.44, .17, .02, .05, "chrome")
    # 소변기 둘과 칸막이
    for z in (15.3, 15.98): urinal(t, x1, y, z)
    R.slab(at(R, x1, 15.64), .5, .03, .95, .36, "cream", skip="b", col=True)
    # 칸 둘: 왼쪽은 앉는 변기, 오른쪽은 쪼그려 앉는 변기
    s1, s2 = w["stalls"]; pt = .035; F = Wall(t, V(x1, y, zp), V(0, 0, -1)); G = lambda x: at(F, x, zp)
    for a_, b_ in ((s1[0], s1[1]), (s1[2], s2[1]), (s2[2], x1)): F.slab((G(a_) + G(b_)) / 2, .12, b_ - a_, 1.88, pt, "cream", d0=-pt, skip="", col=True); [t.cyl(V(x, y, zp + pt / 2), .012, .13, "chrome", 8) for x in (a_ + .03, b_ - .03)]
    F.slab((G(s1[0]) + G(x1)) / 2, 2.0, x1 - s1[0], .05, pt + .01, "chrome", d0=-pt - .005, skip="")
    for x in (s1[0], s2[0]): t.box((x - pt / 2, y + .12, zp + pt), (x + pt / 2, y + 2.0, z1), "cream", col=False); t.solid((x - pt / 2, y, zp), (x + pt / 2, y + 2, z1))
    cx = (s1[0] + s2[0]) / 2; toilet(t, cx, y, z1); roll(t, s2[0] - pt / 2, y + .72, z1 - .75, -1); plunger(t, s1[0] + .13, y, z1 - .14); brush(t, s2[0] - .13, y, z1 - .12)
    e = V(s2[0] - .15, y, z1 - .42); t.lathe(e, [(.08, 0), (.095, .25), (.088, .25), (.076, .02), (0, .02)], "blue", 28); [t.lathe(e + V(rnd.uniform(-.035, .035), .1 + g * .04, rnd.uniform(-.035, .035)), [(0, 0), (.03, .008), (.036, .03), (.02, .055), (0, .06)], "white", 7) for g in range(4)]
    sx = (s2[0] + x1) / 2; squat(t, sx, y, z1, .14, s2[0] + pt / 2, x1, zp + .55); tiled(t, V(s2[0], 0, zp + .55), V(x1, 0, zp + .55), y, y + .14, "tilew", .3); roll(t, x1, y + .62, zp + .85, -1); plunger(t, x1 - .13, y + .14, z1 - .13)
    # 청소 도구 자리: 걸레 빠는 수도, 양동이와 대걸레, 호스
    mop(K, at(K, .66, z1)); h = V(1.16, y + .62, z1); t.tube([h, h + V(0, 0, -.1), h + V(0, -.05, -.13)], .013, "chrome", 8); t.tube([h + V(0, .02, -.06), h + V(.05, .05, -.06)], .006, "red"); t.tube([h + V(0, -.05, -.13), h + V(.01, -.3, -.14), h + V(.05, -.56, -.2), h + V(-.1, -.6, -.36), h + V(-.24, -.6, -.22), h + V(-.1, -.6, -.1), h + V(.06, -.59, -.24)], .012, "green", 7)
    # 벽에 붙은 것: 손 닦는 종이, 안내문, 환풍기, 휴지통, 배수구, 천장 관
    D.slab(at(D, .95, z0), 1.15, .28, .36, .11, "white"); D.slab(at(D, .95, z0), 1.15, .2, .02, .115, "dark"); D.panel(at(D, .95, z0), 1.09, .17, .08, .06, "white"); e = V(1.0, y, z0 + .18); t.lathe(e, [(.13, 0), (.15, .42), (.155, .43), (.145, .44), (.13, .4), (0, .38)], "grey", 32); t.solid((e.x - .15, y, e.z - .15), (e.x + .15, y + .44, e.z + .15))
    pic(R, at(R, x1, 15.64), 1.62, .6, "wcword", "dwood"); pic(F, G((s1[2] + s2[1]) / 2), 1.3, .27, "wctissue", d=.003); put(K, at(K, .85, z1), "vent_mp_1", 1.5, 2.25, .001, col=False); t.cyl(V(1.95, y + .001, 15.75), .06, .004, "chrome", 16); t.cyl(V(1.95, y + .004, 15.75), .035, .002, "dark", 12)
    t.cyl(V(x0, hi - .12, z1 - .15), .04, x1 - x0, "white", 12, axis="x"); t.tube([V(cx, hi - .12, z1 - .15), V(cx, hi - .02, z1 - .15)], .04, "white", 12); lamp(t, 2.0, 15.6, y, "x"); lamp(t, 2.6, 17.4, y, "x")
    m.lights += [[2.0, y + 2.1, 15.6, 5, 2.2], [2.6, y + 2.2, 17.4, 3.4, 1.6]]   # 거울 면은 유니티의 WallMirror가 비춘다


def wcdoor():
    # 화장실 문. 원점은 경첩이고 -X로 뻗으며 방 안(+Z)으로 열린다
    g = Mesh("SM_Env_WcDoor"); L = WC["door"][1] - WC["door"][0] - .01; g.box((-L, .01, -.018), (0, 2.03, .018), "mint", skip="fb", col=False)
    for s in (1, -1): z = .018 * s; q = [V(-L, .01, z), V(0, .01, z), V(0, 2.03, z), V(-L, 2.03, z)]; g.quad(*(q if s < 0 else [q[1], q[0], q[3], q[2]]), ATLAS, "door_mint"); e = V(-L + .08, 1.02, z); g.lathe(e + V(0, -.05, .002 * s), [(0, 0), (.02, 0), (.02, .1), (0, .1)], "chrome", 8); g.tube([e, e + V(0, 0, .05 * s), e + V(.03, 0, .056 * s), e + V(.12, 0, .056 * s)], .01, "chrome", 8)
    return g


def stalldoor():
    # 칸막이 문. 원점은 경첩이고 +X로 뻗으며 칸 안(+Z)으로 열린다
    g = Mesh("SM_Env_WcStallDoor"); L = .84; g.box((0, .17, -.014), (L, 1.97, .014), "mint", skip="", col=False)
    for s in (1, -1): g.box((L - .1, 1.0, min(.014 * s, .03 * s)), (L - .03, 1.06, max(.014 * s, .03 * s)), "chrome", col=False); g.tube([V(L - .065, 1.03, .03 * s), V(L - .065, 1.03, .05 * s)], .016, "chrome", 10)
    for y in (.35, 1.7): g.cyl(V(0, y, 0), .017, .1, "chrome", 8)
    return g
