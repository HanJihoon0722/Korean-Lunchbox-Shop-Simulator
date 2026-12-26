# 학원 상가의 화장실 한 칸(남녀 공용)과 문 두 가지를 만드는 함수들. 두 층이 같은 자리, 같은 모양이다. build_arcade.py가 불러 쓴다
WC = dict(x0=.3, x1=3.7, z0=14.6, zp=16.6, z1=18.2, door=(1.75, 2.65), mirror=(15.05, 16.35, 1.08, 1.86), stalls=((1.38, 1.46, 2.31), (2.52, 2.62, 3.47)))  # stalls는 칸 왼쪽 끝, 문이 뚫린 곳의 왼쪽과 오른쪽


def oval(c, a, b, rx, rz, n=20, egg=0.0): return [c + a * (math.cos(i / n * 6.28318) * rx) + b * (math.sin(i / n * 6.28318) * rz * (1 + egg * math.sin(i / n * 6.28318))) for i in range(n)]
def outward(cs): return lambda m_, j: m_ - (cs[j] + cs[j + 1]) / 2
def inward(cs): return lambda m_, j: (cs[j] + cs[j + 1]) / 2 - m_


def shellof(m, c, a, b, u, prof, pal="porcelain", egg=0.0, inside=False):
    # 타원을 u 방향으로 쌓은 껍데기. prof는 (높이, 반지름 a, 반지름 b, b 쪽으로 밀린 거리)다
    cs = [c + u * h + b * s for h, _, _, s in prof]; m.rings([oval(q, a, b, ra, rb, 20, egg) for q, (_, ra, rb, _) in zip(cs, prof)], pal, cs, inward(cs) if inside else outward(cs)); return cs


def disc(m, c, a, b, u, ra, rb, pal, egg=0.0): m.cap(oval(c, a, b, ra, rb, 20, egg), pal, B(c - u))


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
    shellof(m, c, X, F, U_, [(0, .115, .2, -.04), (.02, .115, .2, -.04), (.14, .095, .165, -.03), (.26, .14, .2, 0), (.36, .185, .245, .02), (.395, .19, .25, .02)], egg=.08)
    shellof(m, c, X, F, U_, [(.395, .19, .25, .02), (.395, .14, .19, .02)], egg=.08); shellof(m, c, X, F, U_, [(.395, .14, .19, .02), (.33, .13, .175, .02), (.24, .07, .1, 0), (.2, .05, .06, -.02)], egg=.08, inside=True); disc(m, c + U_ * .235, X, F, U_, .068, .098, "sky")
    s = c + U_ * .4 + F * .02; o = [(0, .192, .252), (.018, .192, .252), (.024, .18, .24), (.024, .145, .195), (.01, .135, .185)]; cs = [s + U_ * h for h, _, _ in o]; m.rings([oval(q, X, F, a, b, 20, .08) for q, (_, a, b) in zip(cs, o)], "ceil", cs, lambda p, j: (p - s) if j < 2 else V(0, 1, 0) if j == 2 else s - p)
    k = zb - .185; m.obox(V(x, y + .25, k + .02), X, U_, F, .2, .16, .13, "porcelain"); m.obox(V(x, y + .4, zb), X, U_, F, .4, .34, .175, "porcelain"); m.obox(V(x, y + .74, zb), X, U_, F, .43, .035, .195, "porcelain")
    t = V(x, y + .43, k - .012); g = [(0, .19, .225), (.02, .19, .225)]; tilt = (U_ + V(0, 0, .06)).normalized(); d = V(0, 0, -1); cs = [t + tilt * .235 + d * h for h, _, _ in g]; m.rings([oval(q, X, tilt, a, b) for q, (_, a, b) in zip(cs, g)], "ceil", cs); [m.cap(oval(q, X, tilt, .19, .225), "ceil", B(q - d * e)) for q, e in zip(cs, (-1, 1))]
    m.cyl(V(x, y + .775, zb - .1), .024, .012, "chrome", 14); m.tube([V(x - .24, y + .14, zb - .01), V(x - .24, y + .14, zb - .07), V(x - .17, y + .3, zb - .09), V(x - .15, y + .41, zb - .09)], .008, "chrome"); m.cyl(V(x - .24, y + .14, zb - .05), .016, .04, "chrome", 10, axis="z")
    m.solid((x - .2, y, zb - .72), (x + .2, y + .42, zb)); m.solid((x - .22, y, zb - .2), (x + .22, y + .78, zb))


def squat(m, x, y, zb, h, a, b, z0):
    # 쪼그려 앉는 변기. 한 단 높은 바닥에 묻혀 있고 머리 쪽(+z)이 볼록하다
    X, F, U_ = V(1, 0, 0), V(0, 0, 1), V(0, 1, 0); c = V(x, y + h, (z0 + .2 + zb - .32) / 2); L = .3
    tilefloor(m, a, b, z0, zb, y + h, "tilew", .3, (x - .11, x + .11, c.z - L + .03, c.z + L - .03)); m.solid((a, y, z0), (b, y + h, zb))
    shellof(m, c, X, F, U_, [(0, .16, L + .05, 0), (.018, .155, L + .045, 0), (.022, .14, L + .03, 0), (.02, .118, L + .008, 0)]); shellof(m, c, X, F, U_, [(.02, .118, L + .008, 0), (-.05, .1, L - .03, 0), (-.13, .07, L - .08, 0)], inside=True); disc(m, c - U_ * .1, X, F, U_, .085, L - .055, "sky")
    hx, hz = .112, L - .028; edge = [c + X * max(-hx, min(hx, math.cos(i / 20 * 6.28318) * hx * 1.5)) + F * max(-hz, min(hz, math.sin(i / 20 * 6.28318) * hz * 1.5)) + U_ * .001 for i in range(20)]; m.rings([oval(c + U_ * .001, X, F, .1, L - .01), edge], "porcelain", None, lambda p, j: U_)
    o = c + F * (L - .06) + U_ * .012; n = 12; rs, ax = [], []   # 앞을 막는 둥근 덮개
    for i in range(6): t = i / 5 * 1.45; q = o + F * (math.sin(t) * .1); rs.append([q + X * (math.cos(k / n * 3.14159) * .125 * math.cos(t * .95)) + U_ * (math.sin(k / n * 3.14159) * .13 * math.cos(t * .95)) for k in range(n + 1)]); ax.append(q)
    for sgn in (1, -1): m.rings(rs, "porcelain", ax, (lambda p, j: p - ax[j] + F * .05) if sgn > 0 else (lambda p, j: ax[j] - p - F * .05))
    p = V(x, y + h, zb - .05); m.tube([p + U_ * .02 - F * .03, p + U_ * .75, p + U_ * .95 + F * .04], .014, "chrome", 8); m.lathe(p + U_ * .62, [(.0, 0), (.03, 0), (.03, .09), (.02, .11), (0, .11)], "chrome", 12); m.tube([p + U_ * .68, p + U_ * .68 - F * .1, p + U_ * .66 - F * .15], .007, "chrome")


def urinal(m, xw, y, z):
    # 벽(xw)에 걸린 소변기. 왼쪽(-x)을 본다
    X, F, U_ = V(0, 0, 1), V(-1, 0, 0), V(0, 1, 0); c = V(xw, y + .82, z); P = lambda d, a, b, s: [c + F * (d + s * max(0, .5 - math.sin(i / 20 * 6.28318) * .5) ** 1.5) + X * (math.cos(i / 20 * 6.28318) * a) + U_ * (math.sin(i / 20 * 6.28318) * b) for i in range(20)]
    G = [(0, .15, .32, 0), (.1, .175, .35, .06), (.16, .18, .355, .14), (.175, .165, .34, .15)]; ax = [c + F * .05] * 5; m.rings([P(*g) for g in G], "porcelain", ax[:4], lambda p, j: V(0, p.y - c.y, p.z - z) + F * (.1 if j < 2 else 1))
    K = [(.175, .165, .34, .15), (.165, .14, .315, .15), (.08, .125, .29, .08), (.03, .08, .22, .03)]; m.rings([P(*g) for g in K], "porcelain", ax[:4], lambda p, j: c + F * .5 - p); m.cap(P(*K[-1]), "porcelain", B(c)); m.lathe(c + F * .1 - U_ * .26, [(.035, 0), (.03, .006), (0, .006)], "chrome", 12)
    m.tube([c + U_ * .33 + F * .06, c + U_ * .55 + F * .06, c + U_ * .55], .013, "chrome", 8); m.lathe(c + U_ * .45 + F * .06, [(0, 0), (.026, 0), (.026, .06), (0, .07)], "chrome", 12); m.solid((xw - .32, y + .45, z - .18), (xw, y + 1.2, z + .18))


def sink(m, xw, y, z):
    # 다리 달린 세면대. 오른쪽(+x)을 본다
    X, F, U_ = V(0, 0, 1), V(1, 0, 0), V(0, 1, 0); c = V(xw + .24, y, z)
    m.lathe(V(xw + .17, y, z), [(.11, 0), (.1, .05), (.075, .2), (.075, .5), (.1, .66)], "porcelain", 16); shellof(m, c, X, F, U_, [(.62, .12, .1, -.05), (.7, .22, .17, -.02), (.79, .27, .22, 0), (.82, .275, .225, 0), (.828, .265, .215, 0), (.826, .225, .17, .01)])
    shellof(m, c, X, F, U_, [(.826, .225, .17, .01), (.77, .205, .15, .01), (.71, .13, .095, 0), (.695, .05, .04, 0)], inside=True); disc(m, c + U_ * .697, X, F, U_, .055, .045, "porcelain"); m.cyl(c + U_ * .698, .02, .004, "chrome", 12)
    m.obox(V(xw, y + .74, z), V(0, 0, -1), U_, F, .5, .1, .1, "porcelain"); b = V(xw + .07, y + .84, z); m.lathe(b, [(.026, 0), (.024, .02), (.016, .03), (.016, .1), (0, .11)], "chrome", 12); m.tube([b + U_ * .08, b + U_ * .15 + F * .03, b + U_ * .15 + F * .11, b + U_ * .1 + F * .13], .01, "chrome", 8); m.tube([b + U_ * .105, b + U_ * .125 + X * .05], .006, "chrome")
    m.tube([V(xw + .17, y + .62, z), V(xw + .17, y + .5, z + .1), V(xw + .01, y + .5, z + .1)], .012, "chrome", 8); m.solid((xw, y + .0, z - .26), (xw + .46, y + .84, z + .26))


def plunger(m, x, y, z):
    # 뚫어뻥
    m.lathe(V(x, y, z), [(.066, 0), (.07, .012), (.066, .04), (.05, .066), (.03, .08), (.022, .1), (.018, .125), (0, .125)], "red", 18); m.tube([V(x, y + .11, z), V(x + .012, y + .6, z + .035)], .011, "wood", 8)


def brush(m, x, y, z): m.lathe(V(x, y, z), [(.05, 0), (.055, .02), (.045, .13), (.036, .13), (.034, .03)], "white", 14); m.tube([V(x, y + .06, z), V(x + .01, y + .4, z + .01)], .008, "blue", 6)


def roll(m, x, y, z, side):
    # 벽에 달린 두루마리 휴지. side는 벽에서 나오는 쪽(x)이다
    c = V(x + side * .07, y, z); m.cyl(c - V(0, 0, .052), .055, .104, "white", 18, axis="z"); m.cyl(c - V(0, 0, .058), .02, .116, "kraft", 12, axis="z"); e = V(0, 0, .05); p = c + V(side * .054, 0, 0); q = p - V(0, .17, 0)
    for a, b, d in ((p - e, p + e, 1), (p + e, p - e, -1)): m.quad(a - V(0, .17, 0), b - V(0, .17, 0), b, a, ATLAS, "white")
    m.obox(V(x, y + .03, z), V(0, 0, -side), V(0, 1, 0), V(side, 0, 0), .15, .035, .11, "chrome")


def wc(m, y):
    t = Mesh("wc"); w = WC; x0, x1, z0, zp, z1 = w["x0"], w["x1"], w["z0"], w["zp"], w["z1"]; T = CEIL; U_ = V(0, 1, 0); d0, d1 = w["door"]; DH_ = 2.05
    # 바닥, 천장, 벽. 문과 거울이 있는 곳은 비운다
    tilefloor(t, x0, x1, z0, z1, y, "tilem", .5); t.ceil(x0, x1, z0, z1, y + T); hi = y + T; k = y + 1.8
    for a, b in ((V(x0, 0, z1), V(x1, 0, z1)), (V(x1, 0, z1), V(x1, 0, z0))): tiled(t, a, b, y, k, "tilew"); t.quad(a + U_ * k, b + U_ * k, b + U_ * hi, a + U_ * hi, ATLAS, "cream")
    t.quad(V(x1, k, z0), V(x0, k, z0), V(x0, hi, z0), V(x1, hi, z0), ATLAS, "cream") if k > y + DH_ else (t.quad(V(x1, k, z0), V(d1, k, z0), V(d1, hi, z0), V(x1, hi, z0), ATLAS, "cream"), t.quad(V(d0, k, z0), V(x0, k, z0), V(x0, hi, z0), V(d0, hi, z0), ATLAS, "cream"), t.quad(V(d1, y + DH_, z0), V(d0, y + DH_, z0), V(d0, hi, z0), V(d1, hi, z0), ATLAS, "cream"))
    tiled(t, V(x1, 0, z0), V(d1, 0, z0), y, k, "tilew"); tiled(t, V(d0, 0, z0), V(x0, 0, z0), y, k, "tilew")
    a, b, h0, h1 = w["mirror"]; h0 += y; h1 += y; tiled(t, V(x0, 0, z0), V(x0, 0, a), y, k, "tilew"); tiled(t, V(x0, 0, b), V(x0, 0, z1), y, k, "tilew"); tiled(t, V(x0, 0, a), V(x0, 0, b), y, h0, "tilew"); t.quad(V(x0, k, z0), V(x0, k, a), V(x0, hi, a), V(x0, hi, z0), ATLAS, "cream"); t.quad(V(x0, k, b), V(x0, k, z1), V(x0, hi, z1), V(x0, hi, b), ATLAS, "cream"); t.quad(V(x0, h1, a), V(x0, h1, b), V(x0, hi, b), V(x0, hi, a), ATLAS, "cream")
    for s in ((x0 - .2, z0 - .2, x0, z1), (x1, z0 - .2, x1 + .2, z1), (x0 - .2, z1, x1 + .2, z1 + .2)): m.solid((s[0], y, s[1]), (s[2], hi, s[3]))
    L, R, K, D = Wall(t, V(x0, y, z0), V(1, 0, 0)), Wall(t, V(x1, y, z0), V(-1, 0, 0)), Wall(t, V(x0, y, z1), V(0, 0, -1)), Wall(t, V(x0, y, z0), V(0, 0, 1)); at = lambda q, x, z: (V(x, y, z) - q.o).dot(q.r)
    # 거울 테두리와 선반, 세면대 둘
    c = (a + b) / 2; W_ = b - a; [L.slab(at(L, x0, c), h, W_ + .06, .03, .025, "chrome", skip="b") for h in (h0 - y - .03, h1 - y)]; [L.slab(at(L, x0, z), h0 - y, .03, h1 - h0, .025, "chrome", skip="b") for z in (a - .015, b + .015)]
    for z in (15.32, 16.08): sink(t, x0, y, z)
    L.slab(at(L, x0, 15.7), .97, .5, .015, .11, "chrome", skip=""); p = V(x0 + .06, y + .985, 15.62); t.lathe(p, [(0, 0), (.033, 0), (.036, .02), (.036, .11), (.02, .13), (.012, .135), (.012, .16), (0, .16)], "mint", 14); t.tube([p + U_ * .155, p + U_ * .185, p + U_ * .185 + V(.05, 0, 0)], .006, "white"); t.lathe(p + V(0, 0, .17), [(0, 0), (.04, 0), (.045, .012), (.03, .022), (0, .024)], "cream", 14)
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
    e = V(s2[0] - .15, y, z1 - .42); t.lathe(e, [(.08, 0), (.095, .25), (.088, .25), (.076, .02), (0, .02)], "blue", 16); [t.lathe(e + V(rnd.uniform(-.035, .035), .1 + g * .04, rnd.uniform(-.035, .035)), [(0, 0), (.03, .008), (.036, .03), (.02, .055), (0, .06)], "white", 7) for g in range(4)]
    sx = (s2[0] + x1) / 2; squat(t, sx, y, z1, .14, s2[0] + pt / 2, x1, zp + .55); tiled(t, V(s2[0], 0, zp + .55), V(x1, 0, zp + .55), y, y + .14, "tilew", .3); roll(t, x1, y + .62, zp + .85, -1); plunger(t, x1 - .13, y + .14, z1 - .13)
    # 청소 도구 자리: 걸레 빠는 수도, 양동이와 대걸레, 호스
    mop(K, at(K, .66, z1)); h = V(1.16, y + .62, z1); t.tube([h, h + V(0, 0, -.1), h + V(0, -.05, -.13)], .013, "chrome", 8); t.tube([h + V(0, .02, -.06), h + V(.05, .05, -.06)], .006, "red"); t.tube([h + V(0, -.05, -.13), h + V(.01, -.3, -.14), h + V(.05, -.56, -.2), h + V(-.1, -.6, -.36), h + V(-.24, -.6, -.22), h + V(-.1, -.6, -.1), h + V(.06, -.59, -.24)], .012, "green", 7)
    # 벽에 붙은 것: 손 닦는 종이, 안내문, 환풍기, 휴지통, 배수구, 천장 관
    D.slab(at(D, .95, z0), 1.15, .28, .36, .11, "white"); D.slab(at(D, .95, z0), 1.15, .2, .02, .115, "dark"); D.panel(at(D, .95, z0), 1.09, .17, .08, .06, "white"); e = V(1.0, y, z0 + .18); t.lathe(e, [(.13, 0), (.15, .42), (.155, .43), (.145, .44), (.13, .4), (0, .38)], "grey", 18); t.solid((e.x - .15, y, e.z - .15), (e.x + .15, y + .44, e.z + .15))
    pic(R, at(R, x1, 15.64), 1.62, .6, "wcword", "dwood"); pic(F, G((s1[2] + s2[1]) / 2), 1.3, .27, "wctissue", d=.003); put(K, at(K, .85, z1), "vent_mp_1", 1.5, 2.25, .001, col=False); t.cyl(V(1.95, y + .001, 15.75), .06, .004, "chrome", 16); t.cyl(V(1.95, y + .004, 15.75), .035, .002, "dark", 12)
    t.cyl(V(x0, hi - .12, z1 - .15), .04, x1 - x0, "white", 12, axis="x"); t.tube([V(cx, hi - .12, z1 - .15), V(cx, hi - .02, z1 - .15)], .04, "white", 12); lamp(t, 2.0, 15.6, y, "x"); lamp(t, 2.6, 17.4, y, "x")
    # 거울: 벽이 뚫린 자리 너머에 좌우를 뒤집은 똑같은 방이 있다. 카메라나 스크립트가 없어도 보는 자리에 맞게 비친다
    n0 = len(t.bm.faces); E = Wall(t, V(x0, y, z0), V(0, 0, 1)); door_t = at(E, (d0 + d1) / 2, z0); E.panel(door_t, .01, d1 - d0, DH_ - .02, -.03, "door_mint")
    for s in (s1, s2): F.slab((G(s[1]) + G(s[2])) / 2, .17, s[2] - s[1] - .01, 1.8, .03, "mint", d0=-pt, skip="")
    t.bm.faces.ensure_lookup_table(); uv = t.ul
    for i, f in enumerate(t.bm.faces):
        for mir in ((True,) if i >= n0 else (False, True)):
            co = [(-2 * x0 - l.vert.co.x if mir else l.vert.co.x, l.vert.co.y, l.vert.co.z, tuple(l[uv].uv)) for l in f.loops]; co = co[::-1] if mir else co
            g = m.bm.faces.new([m.bm.verts.new(q[:3]) for q in co]); g.material_index = f.material_index; g.smooth = f.smooth
            for l, q in zip(g.loops, co): l[m.ul].uv = q[3]
    t.bm.free(); m.col += t.col
    q = [V(x0 + .004, h0, a), V(x0 + .004, h0, b), V(x0 + .004, h1, b), V(x0 + .004, h1, a)]; m.quad(*q, GLASS, "sky")
    m.lights += [[2.0, y + 2.1, 15.6, 5, 2.2], [2.6, y + 2.2, 17.4, 3.4, 1.6], [2 * x0 - 2.0, y + 2.1, 15.6, 5, 2.2], [2 * x0 - 2.6, y + 2.2, 17.4, 3.4, 1.6]]


def wcdoor():
    # 화장실 문. 원점은 경첩이고 -X로 뻗으며 방 안(+Z)으로 열린다
    g = Mesh("SM_Env_WcDoor"); L = WC["door"][1] - WC["door"][0] - .01; g.box((-L, .01, -.018), (0, 2.03, .018), "mint", skip="fb", col=False)
    for s in (1, -1): z = .018 * s; q = [V(-L, .01, z), V(0, .01, z), V(0, 2.03, z), V(-L, 2.03, z)]; g.quad(*(q if s < 0 else [q[1], q[0], q[3], q[2]]), ATLAS, "door_mint"); e = V(-L + .08, 1.02, z); g.lathe(e + V(0, -.05, .002 * s), [(0, 0), (.02, 0), (.02, .1), (0, .1)], "chrome", 8); g.tube([e, e + V(0, 0, .05 * s), e + V(.03, 0, .056 * s), e + V(.12, 0, .056 * s)], .01, "chrome", 8)
    r = UV["wcsign"]; w = .26; h = w * r[5]; q = [V(-L / 2 - w / 2, 1.05, -.021), V(-L / 2 + w / 2, 1.05, -.021), V(-L / 2 + w / 2, 1.05 + h, -.021), V(-L / 2 - w / 2, 1.05 + h, -.021)]; g.quad(*q, PHOTO, "wcsign"); return g


def stalldoor():
    # 칸막이 문. 원점은 경첩이고 +X로 뻗으며 칸 안(+Z)으로 열린다
    g = Mesh("SM_Env_WcStallDoor"); L = .84; g.box((0, .17, -.014), (L, 1.97, .014), "mint", skip="", col=False)
    for s in (1, -1): g.box((L - .1, 1.0, min(.014 * s, .03 * s)), (L - .03, 1.06, max(.014 * s, .03 * s)), "chrome", col=False); g.tube([V(L - .065, 1.03, .03 * s), V(L - .065, 1.03, .05 * s)], .016, "chrome", 10)
    for y in (.35, 1.7): g.cyl(V(0, y, 0), .017, .1, "chrome", 8)
    return g
