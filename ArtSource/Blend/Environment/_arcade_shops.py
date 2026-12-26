# 학원 상가의 가게 앞면(가게마다 다르게)과 복도 짐, 배관, 전선, 입간판을 만드는 함수들. build_arcade.py가 불러 쓴다


def axes(yaw): a = math.radians(yaw); r = V(math.cos(a), 0, math.sin(a)); return r, V(r.z, 0, -r.x)


def stand(m, x, y, z, yaw, w, d, h):
    # 비스듬히 놓은 물건의 충돌 상자
    a = math.radians(yaw); X = (abs(w * math.cos(a)) + abs(d * math.sin(a))) / 2; Z = (abs(w * math.sin(a)) + abs(d * math.cos(a))) / 2; m.solid((x - X, y, z - Z), (x + X, y + h, z + Z))


# --- 붙이는 것 ---
def clad(w, t0, t1, h0, h1, name, cw, ch, d=.03, edge="grey"):
    # 이어 붙이는 재질을 칸으로 나눠 덮는다
    if edge: w.slab((t0 + t1) / 2, h0, t1 - t0, h1 - h0, d - .002, edge, skip="bf")
    u0, v0, u1, v1 = UV[name][:4]; t = t0
    while t < t1 - .001:
        a = min(cw, t1 - t); h = h0
        while h < h1 - .001:
            b = min(ch, h1 - h); ur, vt = u0 + (u1 - u0) * a / cw, v0 + (v1 - v0) * b / ch
            w.m.quad(w.p(t, h, d), w.p(t + a, h, d), w.p(t + a, h + b, d), w.p(t, h + b, d), page(name), [(u0, v0), (ur, v0), (ur, vt), (u0, vt)]); h += b
        t += a


def front(w, d=.03): q = Wall(w.m, w.p(0, 0, d), w.n); q.r = w.r; return q  # 타일이나 판을 덧댄 벽의 겉면


def fas(w, t, no, L=3.0, h=2.14, d=.1): w.slab(t, h - .02, L + .06, L * 168 / 1024 + .04, d, "frame"); w.panel(t, h, L, L * 168 / 1024, d + .003, "fas" + no)
def letters(w, t, no, L=2.6, h=2.16, d=.045): w.panel(t, h, L, L * 168 / 1024, d, "let" + no, STICK)
def plate(w, t, no, h=1.55): w.board(t, h, .32, .144, "no" + no, d=.045)


def blade(w, t, name, h=1.35):
    # 벽에서 튀어나온 세로 간판. 네 옆면이 막힌 통이고 앞뒤에 글자가 있다
    W_, H_, D = .35, 1.0, .09; c = w.p(t, h, .12 + W_ / 2)
    for y in (h + .15, h + .8): w.slab(t, y, .03, .03, .14, "frame")
    w.m.obox(c + w.r * (D / 2), w.n, w.u, -w.r, W_ + .03, H_ + .03, D, "frame")
    for g in (1, -1):
        e = w.r * (g * (D / 2 + .003)) + w.u * .015; a, b = c - w.n * (W_ / 2) + e, c + w.n * (W_ / 2) + e; a, b = (a, b) if (b - a).cross(w.u).dot(w.r * g) < 0 else (b, a); w.m.quad(a, b, b + w.u * H_, a + w.u * H_, ATLAS, name)


def awning(w, t, L, name, h=2.1, out=.5):
    n = max(1, round(L / .5)); c = L / n
    for i in range(n):
        a, b = t - L / 2 + i * c, t - L / 2 + (i + 1) * c; q = [w.p(a, h - .22, out), w.p(b, h - .22, out), w.p(b, h, .02), w.p(a, h, .02)]; w.m.quad(*q, ATLAS, name); w.m.quad(q[1], q[0], q[3], q[2], ATLAS, "cream")
        q = [w.p(a, h - .32, out), w.p(b, h - .32, out), w.p(b, h - .22, out), w.p(a, h - .22, out)]; w.m.quad(*q, ATLAS, name); w.m.quad(q[1], q[0], q[3], q[2], ATLAS, "cream")


# --- 문 ---
def slide(w, t, name, L=1.5):
    # 두 짝 미닫이
    w.frame(t, L, 0, 2.08, "dwood" if name == "lattice" else "frame", d=.08)
    for s, d in ((-1, .05), (1, .03)): w.slab(t + s * L / 4, .01, L / 2 + .02, 2.06, d, "dwood" if name == "lattice" else "chrome"); w.panel(t + s * L / 4, .02, L / 2, 2.04, d + .002, name)
    w.slab(t - .06, .95, .025, .2, .075, "dark")


def plankdoor(w, t, name, W_=.92):
    w.frame(t, W_, 0, 2.06, "dwood", d=.08); w.slab(t, .01, W_, 2.05, .045, "dwood"); w.panel(t, .02, W_, 2.04, .047, name); w.m.cyl(w.p(t + W_ * .38, 1.0, .047), .03, .05, "gold", 10, axis="z" if abs(w.n.z) > .5 else "x") if (w.n.z + w.n.x) > 0 else w.slab(t + W_ * .38, .97, .05, .06, .1, "gold")


def shutter(w, t, L, h0=0.0, h1=2.05):
    # 셔터. h0이 0보다 크면 반쯤 열려 안이 어둡게 보인다
    if h0 > .01: w.panel(t, .0, L, h0, .012, "black")
    clad(w, t - L / 2, t + L / 2, h0, h1, "shutter", .5, .5, .035); w.slab(t, h1, L + .12, .1, .16, "grey"); w.slab(t, h0, L, .05, .05, "dark")
    for s in (-1, 1): w.slab(t + s * (L / 2 + .03), 0, .06, h1, .06, "frame")


def window(w, t, no, L=1.8, h=.85, H=1.2, pal="frame"): w.frame(t, L, h, h + H, pal); w.panel(t, h, L, H, .034, "pw" + no if "pw" + no in UV else "win" + no)
def pic(w, t, h, W_, name, frame=None, d=.004):
    # 사진이나 안내판. 높이는 그림 비율을 따른다. 액자가 없으면 벽에 붙인 종이다
    H = W_ * UV[name][5]; w.board(t, h, W_, H, name, frame, d=.025) if frame else w.panel(t, h, W_, H, d, name)


# --- 물건 ---
def carton(m, x, y, z, w, h, d, yaw=0, i=None, open_=False):
    # 닫힌 상자의 절반은 팩 모델, 나머지는 한글이 인쇄된 상자다. 열린 상자는 안쪽 벽과 두꺼운 날개가 있고 안에 물건이 있다
    r, n = axes(yaw); i = rnd.randrange(5) if i is None else i; u = V(0, 1, 0); c = V(x, y, z)
    if not open_ and rnd.random() < .5: A = "cardboard_box_1" if h / w < .68 else "cardboard_box_2"; S_ = ASSETS[A]["size"]; m.asset(A, c, yaw, (w / S_[0], h / S_[1], d / S_[2]), False); return
    m.obox(c - n * (d / 2), r, u, n, w, h, d, "box%d" % i, skip="dt"); K = [c - r * (w / 2) + n * (d / 2), c + r * (w / 2) + n * (d / 2), c + r * (w / 2) - n * (d / 2), c - r * (w / 2) - n * (d / 2)]
    if not open_: m.quad(*[p + u * h for p in K], ATLAS, "top%d" % i); return
    q = [p.lerp(c, .015) for p in K]; f = h * .35; m.quad(*[p + u * f for p in q], ATLAS, "kraft")
    for a, b in zip(q, q[1:] + q[:1]): m.quad(b + u * f, a + u * f, a + u * h, b + u * h, ATLAS, "kraft")
    for a, b, a2, b2 in zip(K, K[1:] + K[:1], q, q[1:] + q[:1]): m.quad(a + u * h, b + u * h, b2 + u * h, a2 + u * h, ATLAS, "kraft"); e = (b - a).normalized(); o = V(e.z, 0, -e.x); o = o if o.dot((a + b) / 2 - c) > 0 else -o; v = o * min(w, d) * .42 + u * rnd.uniform(-.05, .07); p = [a + u * h, b + u * h, b + u * h + v - e * .012, a + u * h + v + e * .012]; m.plate(p if -(p[1] - p[0]).cross(p[3] - p[0]).y > 0 else [p[1], p[0], p[3], p[2]], .006, "kraft", "kraft")
    for k in range(3): m.asset(rnd.choice(("notebook_1", "book_mp_1", "book_mp_4", "book_mp_10")), c + u * (f + k * .045) + r * rnd.uniform(-.05, .05) + n * rnd.uniform(-.03, .03), yaw + rnd.uniform(-40, 40), .8, False)


def pile(w, t, cols=3, high=3, back=.03):
    # 벽에 기대 쌓은 상자 더미. 크기와 방향을 흩트린다
    x = t - cols * .25
    for c in range(cols):
        W_ = rnd.uniform(.42, .54); y = 0; n = max(1, high - rnd.randint(0, 2)) if c else high; D = rnd.uniform(.34, .44); base = math.degrees(math.atan2(w.r.z, w.r.x))
        for k in range(n):
            s = 1 - k * rnd.uniform(.03, .1); H = rnd.uniform(.24, .38); p = w.p(x + W_ / 2 + rnd.uniform(-.02, .02), y, back + .04 + D / 2 + rnd.uniform(-.01, .02)); carton(w.m, p.x, p.y, p.z, W_ * s - .02, H, D * s, base + rnd.uniform(-7, 7), open_=k == n - 1 and rnd.random() < .45); y += H + .001
        w.m.solid(*mm(w.p(x, 0, 0), w.p(x + W_, y, D + .1))); x += W_ + .015
    if rnd.random() < .7: p = w.p(x + .1, 0, .3); carton(w.m, p.x, p.y, p.z, .36, .26, .3, rnd.uniform(0, 80), open_=True); stand(w.m, p.x, p.y, p.z, 45, .3, .3, .26)


def cart(w, t):
    # 짐 실은 손수레. 손잡이는 왼쪽에 선다
    base = math.degrees(math.atan2(w.r.z, w.r.x)); w.slab(t, .17, .95, .04, .55, "blue", d0=.06, skip="")
    for a in (-.36, .36):
        for d in (.12, .55): w.m.cyl(w.p(t + a, .085, d) - V(.02, 0, 0) if abs(w.n.x) > .5 else w.p(t + a, .085, d) - V(0, 0, .02), .085, .04, "black", 12, axis="x" if abs(w.n.x) > .5 else "z")
    a, b = w.p(t - .45, .2, .1), w.p(t - .45, .2, .57); w.m.tube([a, a + V(0, .75, 0), b + V(0, .75, 0), b], .017, "blue", 10); w.m.tube([a + V(0, .42, 0), b + V(0, .42, 0)], .012, "blue", 8)
    for x, y, W_, H, D in ((-.16, .211, .46, .32, .42), (.27, .211, .36, .26, .4), (-.1, .532, .42, .28, .36), (.27, .472, .3, .22, .3)): p = w.p(t + x, y, .33); carton(w.m, *p, W_, H, D, base + rnd.uniform(-6, 6))
    w.m.solid(*mm(w.p(t - .5, 0, .03), w.p(t + .5, .95, .63)))


def table(w, t, L=1.2):
    # 팩의 접이식 책상 위에 대야, 상자를 얹고 밑에도 넣어 둔다
    put(w, t, "Table43", (L / 1.2, 1, .85), col=False); base = yawof(w); w.m.lathe(w.p(t - L * .28, .725, .3), [(.1, 0), (.17, .1), (.18, .105), (.165, .1), (.09, .012), (0, .012)], "mint", 20); w.m.asset("sponge_mp_1", w.p(t - L * .28, .738, .3), 30, 1, False)
    p = w.p(t + L * .22, .725, .28); carton(w.m, *p, .4, .26, .34, base + 8); p = w.p(t + L * .25, .987, .28); carton(w.m, *p, .32, .2, .28, base - 9, open_=True); p = w.p(t + .1, 0, .3); carton(w.m, *p, .5, .36, .36, base - 4)
    bucket(w.m, *w.p(t - L * .28, 0, .3), "red"); w.m.solid(*mm(w.p(t - L / 2, 0, .02), w.p(t + L / 2, 1.1, .56)))


def bucket(m, x, y, z, pal): m.lathe(V(x, y, z), [(0, 0), (.1, 0), (.135, .26), (.145, .265), (.125, .26), (.095, .03), (0, .03)], pal, 14)


def crates(w, t, n=4):
    # 플라스틱 음료 상자
    for k in range(n):
        c = ("red", "blue", "green", "yellow")[(k + int(t)) % 4]; j = rnd.uniform(-.02, .02)
        w.slab(t + j, k * .27, .44, .05, .34, c, d0=.05, skip=""); w.slab(t + j, k * .27 + .19, .44, .06, .34, c, d0=.05, skip=""); w.slab(t + j, k * .27 + .05, .4, .14, .3, "dark", d0=.07, skip="td")
        for a in (-1, 0, 1): w.slab(t + j + a * .2, k * .27 + .05, .04, .14, .335, c, d0=.052, skip="td")
    for i in range(5): w.m.asset("glass_bottle_1", w.p(t - .15 + i % 3 * .15, (n - 1) * .27 + .06, .14 + i // 3 * .15), i * 50, .85, False)
    w.m.solid(*mm(w.p(t - .22, 0, 0), w.p(t + .22, n * .27, .4)))


def vend(w, t): w.slab(t, .06, .9, 1.68, .55, "navy", d0=.03); w.panel(t, .06, .9, 1.68, .583, "vend"); w.slab(t, 0, .84, .06, .48, "black", d0=.05); w.m.solid(*mm(w.p(t - .45, 0, 0), w.p(t + .45, 1.75, .59)))


def ladder(w, t):
    for a in (-.2, .2): w.m.tube([w.p(t + a, 0, .34), w.p(t + a * .8, 2.0, .05)], .018, "chrome")
    for i in range(1, 7): f = i / 7; w.m.tube([w.p(t - .2 + .04 * f, 2.0 * f, .34 - .29 * f), w.p(t + .2 - .04 * f, 2.0 * f, .34 - .29 * f)], .012, "chrome")
    w.m.solid(*mm(w.p(t - .22, 0, 0), w.p(t + .22, 1.8, .34)))


def mop(w, t):
    bucket(w.m, *w.p(t, 0, .22), "blue"); w.m.tube([w.p(t, .05, .22), w.p(t + .14, 1.35, .03)], .012, "wood"); w.m.tube([w.p(t - .16, .02, .12), w.p(t - .1, 1.25, .03)], .012, "wood"); w.slab(t - .16, .0, .2, .12, .08, "yellow", d0=.08, skip=""); w.m.solid(*mm(w.p(t - .2, 0, 0), w.p(t + .18, .5, .36)))


def banner(m, x, y, z, i, yaw):
    # 길다란 입간판
    r, n = axes(yaw); c = V(x, y, z); u = V(0, 1, 0); m.obox(c - n * .1, r, u, n, .64, .07, .2, "chrome", skip="d"); m.obox(c - n * .012, r, u, n, .02, 1.88, .02, "chrome", skip="d"); h = c + n * .02
    p = [h - r * .3 + u * .07, h + r * .3 + u * .07, h + r * .3 + u * 1.87, h - r * .3 + u * 1.87]; m.quad(*p, ATLAS, "ban%d" % i); e = n * -.004; m.quad(p[1] + e, p[0] + e, p[3] + e, p[2] + e, ATLAS, "ban%d" % i); m.obox(h - n * .012 + u * 1.86, r, u, n, .62, .025, .024, "chrome", skip="")
    stand(m, x, y, z, yaw, .62, .16, 1.88)


def aframe(m, x, y, z, i, yaw):
    # 두 판이 꼭대기에서 맞물린 입간판
    r, n = axes(yaw); c = V(x, y, z); u = V(0, 1, 0)
    for g in (1, -1): a, b, k = r * (.27 * g), n * (.2 * g), n * (.014 * g); m.plate([c - a + b, c + a + b, c + a + k + u * .8, c - a + k + u * .8], .022, "afr%d" % i, "dwood")
    m.obox(c + u * .785 - n * .019, r, u, n, .56, .03, .038, "dwood"); [m.tube([c + r * (g * .25) + n * .12 + u * .3, c + r * (g * .25) - n * .12 + u * .3], .004, "chrome", 5) for g in (1, -1)]; stand(m, x, y, z, yaw, .54, .4, .8)


def goods(w, t, L, rows, D=.32, step=.3):
    # 문방구 선반. 그림이 있는 장난감 상자, 공책 더미, 블록, 연필꽂이가 섞여 있다
    for i in range(rows + 1): w.slab(t, i * step + .04, L, .025, D, "wood", d0=.03, skip="")
    for a in (-.5, .5): w.slab(t + a * L, 0, .03, rows * step + .065, D, "wood", d0=.03, skip="")
    w.slab(t, .04, L, rows * step, .012, "dwood", d0=.018); b = yawof(w)
    for i in range(rows + 1):
        x, y = t - L / 2 + .04, i * step + .065
        while x < t + L / 2 - .2:
            k = rnd.random()
            if k < .62:
                W_, H = rnd.uniform(.13, .19), rnd.uniform(.12, .21); j = rnd.randrange(12); o = w.p(x + W_ / 2, y, rnd.uniform(.09, .13)); r, n = axes(b + rnd.uniform(-9, 9)); q = o + n * .101; w.m.obox(o, r, w.u, n, W_, H, .1, ("blue", "red", "purple", "pink", "yellow", "mint", "orange", "green", "sky", "white", "navy", "cream")[j]); w.m.quad(q - r * (W_ / 2 - .003), q + r * (W_ / 2 - .003), q + r * (W_ / 2 - .003) + w.u * (H - .003), q - r * (W_ / 2 - .003) + w.u * (H - .003), ATLAS, "goods%d" % j)
            elif k < .78: W_ = .17; [w.m.asset(rnd.choice(("notebook_1", "notebook_1", "book_mp_7")), w.p(x + W_ / 2, y + g * .03, .19), b + rnd.uniform(-12, 12), .8, False) for g in range(rnd.randint(2, 4))]
            elif k < .9: W_ = .16; [w.m.asset("toy_brick_1" + ("", "_1", "_2", "_3")[g % 4], w.p(x + .04 + g % 2 * .07, y + g // 4 * .045, .14 + g // 2 % 2 * .1), b + rnd.uniform(-30, 30), 1.5, False) for g in range(6)]
            else: W_ = .13; o = w.p(x + W_ / 2, y, .17); w.m.lathe(o, [(.036, 0), (.04, .09), (.036, .09), (.034, .02), (0, .02)], "yellow", 12); [w.m.tube([o + V(math.cos(g) * .012, .02, math.sin(g) * .012), o + V(math.cos(g) * .034, .16 + g % 3 * .012, math.sin(g) * .034)], .0045, ("red", "blue", "green", "orange", "yellow", "black")[g % 6], 5) for g in range(9)]
            x += W_ + rnd.uniform(.008, .03)
    w.m.solid(*mm(w.p(t - L / 2, 0, 0), w.p(t + L / 2, rows * step + .2, D + .03)))


def shelfbooks(w, t, L=1.2, rows=4):
    # 책장. 책을 한 권씩 꽂고 군데군데 기울이거나 눕힌다
    H = rows * .34 + .04; w.slab(t, 0, L + .06, H, .015, "dwood", d0=.002)
    for a in (-1, 1): w.slab(t + a * (L / 2 + .015), 0, .03, H + .02, .25, "dwood", skip="")
    for i in range(rows + 1): w.slab(t, i * .34, L, .028, .24, "dwood", skip="")
    for i in range(rows):
        x, y = t - L / 2 + .008, i * .34 + .028
        while x < t + L / 2 - .05:
            if rnd.random() < .05 and x < t + L / 2 - .3: [w.m.asset("book_mp_%d" % rnd.choice((1, 2, 3, 4, 5, 9, 10)), w.p(x + .14, y + g * .05, .13), yawof(w) + 90 + rnd.uniform(-6, 6), .85, False) for g in range(3)]; x += .28; continue
            T, h, d, j = rnd.uniform(.026, .05), rnd.uniform(.2, .285), rnd.uniform(.15, .19), rnd.randrange(18); lean = rnd.uniform(.02, .05) if rnd.random() < .07 else 0; o = w.p(x + T / 2, y, .03); s_ = w.r * (T / 2); n = w.n * d; k = w.r * lean; u = w.u * h; f = o + n; g = "spine%d" % j
            w.m.quad(f - s_, f + s_, f + s_ + u + k, f - s_ + u + k, ATLAS, g); w.m.quad(f - s_ + u + k, f + s_ + u + k, o + s_ + u + k, o - s_ + u + k, ATLAS, "pages"); w.m.quad(f + s_, o + s_, o + s_ + u + k, f + s_ + u + k, ATLAS, g); w.m.quad(o - s_, f - s_, f - s_ + u + k, o - s_ + u + k, ATLAS, g); x += T + .002 + lean
    w.m.solid(*mm(w.p(t - L / 2, 0, 0), w.p(t + L / 2, H, .25)))


def shirt(m, top, a, n, H, tex, sleeve):
    # 옷걸이에 걸린 윗옷. 어깨가 처지고 소매가 늘어진다. a는 어깨 방향, n은 가슴 방향이다
    u = V(0, 1, 0); E = lambda y, w, d, sh=0: [top + a * (math.cos(i / 14 * 6.2832) * w + sh) + n * (math.sin(i / 14 * 6.2832) * d * (1 + .25 * math.cos(i * 2.7))) - u * y for i in range(14)]; k = rnd.uniform(-.012, .012)
    rs = [E(.02, .05, .035), E(.035, .085, .04), E(.068, .165, .046), E(.09, .186, .05), E(.16, .198, .055), E(H * .5, .19, .05, k), E(H * .8, .2, .06, k * 2), E(H, .205, .062, k * 2)]; ax = [top - u * y for y in (.02, .035, .068, .09, .16, H * .5, H * .8, H)]; m.rings(rs, tex, ax); m.cap(rs[-1], tex, B(top)); m.cap(rs[0], "black", B(top - u))
    for g in (-1, 1):
        P = [top + a * (g * x) - u * y + n * z for x, y, z in ((.15, .062, 0), (.162, .068, 0), (.176, .083, .001), (.187, .11, .002), (.198, .16, .005), (.216, .16 + sleeve * .5, .012), (.224, .16 + sleeve, .02))]; R_ = (.012, .034, .05, .057, .059, .052, .046); q = [[p + a * (math.cos(i / 9 * 6.2832) * r_ * .75) + n * (math.sin(i / 9 * 6.2832) * r_) for i in range(9)] for p, r_ in zip(P, R_)]; m.rings(q, tex, P); m.cap(q[0], tex, B(P[-1])); m.cap(q[-1], "black", B(P[1]))
    m.tube([top + a * .16 - u * .075, top + u * .02, top - a * .16 - u * .075], .006, "wood", 5); m.tube([top + u * .01, top + u * .06, top + u * .085 + a * .02], .003, "chrome", 4)


def rack(w, t, L=1.3):
    # 옷걸이 봉에 걸린 세탁물
    for a in (-.5, .5): w.m.tube([w.p(t + a * L, 0, .28), w.p(t + a * L, 1.55, .28)], .014, "chrome"); w.m.tube([w.p(t + a * L, .03, .08), w.p(t + a * L, .03, .48)], .014, "chrome")
    w.m.tube([w.p(t - L / 2, 1.55, .28), w.p(t + L / 2, 1.55, .28)], .014, "chrome"); n = int(L / .15)
    for i in range(n): x = t - L / 2 + .12 + i * (L - .24) / (n - 1); y = rnd.uniform(-.25, .25); a = (w.n + w.r * y).normalized(); shirt(w.m, w.p(x, 1.47, .28), a, V(a.z, 0, -a.x), rnd.uniform(.62, .86), "fab%d" % ((i * 7 + 3) % 10), rnd.choice((.16, .42, .46)))
    w.m.solid(*mm(w.p(t - L / 2, 0, .04), w.p(t + L / 2, 1.55, .5)))


def capsule(w, t):
    # 뽑기 기계. 그림 붙은 몸통, 손잡이와 동전 구멍, 배출구, 캡슐이 쌓인 통, 둥근 뚜껑
    c = rnd.choice(("red", "blue", "yellow")); w.slab(t, .05, .3, .55, .28, c, d0=.03); w.slab(t, .6, .32, .025, .3, "chrome", d0=.02); w.slab(t, .625, .25, .28, .23, "sky", d0=.055); w.slab(t, .905, .32, .025, .3, "chrome", d0=.02); w.slab(t, .93, .29, .045, .27, "red", d0=.035)
    for a in (-.12, .12):
        for d in (.06, .28): w.m.cyl(w.p(t + a, 0, d), .016, .05, "black", 8)
        for d in (.05, .285): w.slab(t + a * 1.06, .625, .014, .28, .014, "chrome", d0=d)
    w.panel(t, .42, .24, .165, .3125, "goods%d" % rnd.randrange(12)); o = w.p(t, .33, .31); n = w.n; ring = lambda k, d: [o + w.r * (math.cos(i / 14 * 6.2832) * k) + w.u * (math.sin(i / 14 * 6.2832) * k) + n * d for i in range(14)]
    for k, a, b in ((.052, 0, .012), (.03, .012, .03)): w.m.rings([ring(k, a), ring(k, b)], "chrome", [o + n * a, o + n * b]); w.m.cap(ring(k, b), "chrome", B(o))
    w.m.obox(o - w.u * .008 + n * .03, w.r, w.u, n, .085, .016, .018, "chrome"); w.slab(t + .1, .31, .035, .05, .008, "chrome", d0=.31); w.slab(t + .1, .322, .005, .026, .003, "black", d0=.318, skip="b")
    w.slab(t, .09, .15, .12, .012, "chrome", d0=.31); w.slab(t, .1, .13, .1, .004, "black", d0=.322, skip="b"); w.slab(t, .098, .13, .014, .03, "chrome", d0=.322)
    for i in range(14): p = w.p(t - .09 + i % 5 * .045 + (i // 5 % 2) * .02, .632 + i // 5 * .042, .29 + rnd.uniform(-.004, .004)); w.m.lathe(p, [(0, 0), (.015, .003), (.023, .014), (.0245, .024), (.023, .034), (.015, .045), (0, .048)], ("yellow", "pink", "green", "blue", "orange")[(i * 3 + i // 5) % 5], 10)
    w.m.solid(*mm(w.p(t - .16, 0, 0), w.p(t + .16, .98, .34)))


def stool(m, x, y, z, pal="red"): m.asset("Chair23", V(x, y, z), 20, (.62, .6, .62))


def lantern(w, t, h=2.0): w.m.tube([w.p(t, h + .4, .02), w.p(t, h + .4, .26), w.p(t, h + .3, .26)], .01, "dark"); w.m.lathe(w.p(t, h - .02, .26), [(0, 0), (.06, 0), (.12, .08), (.13, .16), (.12, .24), (.06, .32), (0, .32)], "red", 14)


# --- 설비 ---
def extinguisher(w, t):
    # 받침, 어깨가 둥근 통, 손잡이 둘, 압력계, 호스와 노즐
    c = w.p(t, 0, .17); u = V(0, 1, 0); m = w.m; m.lathe(c, [(0, 0), (.12, 0), (.12, .03), (.1, .05), (.1, .055)], "dark", 18); c = c + u * .03
    m.lathe(c, [(.078, 0), (.085, .015), (.085, .35), (.079, .385), (.06, .415), (.034, .432), (.03, .44)], "red", 20); m.lathe(c + u * .44, [(.03, 0), (.03, .03), (.022, .035), (.022, .07), (0, .07)], "gold", 12)
    m.lathe(c + u * .05, [(.0862, 0), (.0862, .012)], "white", 20)
    f = math.atan2(w.n.z, w.n.x); P = lambda a, h: c + V(math.cos(a), 0, math.sin(a)) * .0866 + u * h; r_ = UV["extlabel"]
    for i in range(6): a0, a1 = f + .95 - i * .3167, f + .95 - (i + 1) * .3167; u0, u1 = r_[0] + (r_[2] - r_[0]) * i / 6, r_[0] + (r_[2] - r_[0]) * (i + 1) / 6; q = [P(a0, .13), P(a1, .13), P(a1, .29), P(a0, .29)]; q = q if (q[1] - q[0]).dot(w.r) > 0 else [q[1], q[0], q[3], q[2]]; m.quad(*q, page("extlabel"), [(u0, r_[1]), (u1, r_[1]), (u1, r_[3]), (u0, r_[3])])
    h = c + u * .5; m.tube([h - w.r * .02, h + w.r * .06 + u * .015, h + w.r * .16 + u * .005], .009, "black"); m.tube([h - w.r * .02 + u * .025, h + w.r * .06 + u * .055, h + w.r * .15 + u * .06], .009, "red"); w.slab(t - .0, .505, .035, .035, .03, "white", d0=.19)
    m.tube([h - w.r * .02 - u * .02, h - w.r * .09 - u * .01, h - w.r * .125 - u * .08, h - w.r * .115 - u * .28, h - w.r * .1 - u * .34], .011, "black", 8); m.lathe(h - w.r * .1 - u * .44, [(.02, 0), (.013, .1), (0, .1)], "black", 10)
    w.board(t, 1.35, .42, .14, "extsign", d=.02); w.m.solid(*mm(w.p(t - .13, 0, .03), w.p(t + .13, .55, .3)))


def hydrant(w, t): w.slab(t, .45, .74, 1.05, .1, "red"); w.panel(t, .48, .7, 1.0, .103, "hydrant"); w.m.lathe(w.p(t, 1.58, .06), [(0, 0), (.05, 0), (.05, .07), (.03, .1), (0, .1)], "red", 12); w.m.solid(*mm(w.p(t - .37, .4, 0), w.p(t + .37, 1.5, .1)))


def meter(w, t, h=1.7, pal="grey"):
    # 두꺼비집과 천장으로 올라가는 전선관
    w.slab(t, h, .34, .42, .12, pal); w.slab(t + .12, h + .18, .03, .08, .135, "dark"); T = CEIL
    for a in (-.1, -.03, .06): w.m.tube([w.p(t + a, h + .42, .05), w.p(t + a, T, .05)], .012, ("grey", "white", "black")[int((a + .1) * 12) % 3])
    w.m.tube([w.p(t - .12, h, .05), w.p(t - .12, h - .2, .05), w.p(t - .3, h - .45, .03), w.p(t - .3, h - .9, .03)], .009, "black", 5); w.slab(t - .3, h - 1.0, .08, .12, .035, "white")


def sag(m, a, b, d, pal="black", r=.008, n=8): m.tube([a.lerp(b, i / n) - V(0, d * 4 * (i / n) * (1 - i / n), 0) for i in range(n + 1)], r, pal, 5)


def ceilingworks(m, y, x0, x1, zc, side, duct="rail"):
    # 복도 천장: 굵은 덕트, 배관 둘, 전선 받침대와 늘어진 전선. side는 덕트가 있는 쪽이다
    T = y + CEIL; z = zc + side * .47; m.cyl(V(x0, T - .125, z), .115, x1 - x0, duct, 16, axis="x")
    for i, x in enumerate([x0 + 1 + k * 2 for k in range(int((x1 - x0) / 2))]):
        m.cyl(V(x, T - .125, z), .128, .05, "chrome" if i % 3 else "grey", 16, axis="x"); m.box((x + .4, T - .13, z - .132), (x + .43, T, z - .12), "dark", skip="td", col=False); m.box((x + .4, T - .13, z + .12), (x + .43, T, z + .132), "dark", skip="td", col=False)
    for o, r, c in ((.86, .04, "red"), (.98, .028, "grey"), (1.05, .02, "blue")): m.cyl(V(x0, T - .08, zc + side * o), r, x1 - x0, c, 10, axis="x")
    z = zc - side * .72
    for s in (-1, 1): m.box((x0, T - .2, z + s * .13 - .008), (x1, T - .14, z + s * .13 + .008), "chrome", col=False)
    for k in range(int((x1 - x0) / .6)): m.box((x0 + .3 + k * .6, T - .2, z - .13), (x0 + .33 + k * .6, T - .19, z + .13), "chrome", col=False)
    for k in range(int((x1 - x0) / 2)):
        for s in (-1, 1): m.box((x0 + 1 + k * 2, T - .14, z + s * .13 - .006), (x0 + 1.012 + k * 2, T, z + s * .13 + .006), "chrome", skip="td", col=False)
    for j, c in enumerate(("black", "dark", "blue", "black", "white")):
        pts = [V(x, T - .172 + rnd.uniform(0, .014), z - .09 + j * .045 + rnd.uniform(-.018, .018)) for x in [x0 + (x1 - x0) * i / 24 for i in range(25)]]; m.tube(pts, .012, c, 5)
    for k in range(4): a = x0 + 2 + rnd.random() * (x1 - x0 - 6); sag(m, V(a, T - .19, z + .1), V(a + rnd.uniform(1.4, 2.4), T - .19, z - .1), rnd.uniform(.08, .2), rnd.choice(("black", "dark", "grey")))


def hangc(m, x, y, z, no, along="x"):
    # 복도 한가운데에 매달린 간판. 걸어오는 양쪽에서 읽힌다
    w, h, T = 1.28, .352, CEIL; r = V(0, 0, 1) if along == "x" else V(1, 0, 0); n = V(r.z, 0, -r.x); c = V(x, y + 2.06, z); u = V(0, 1, 0)
    for k in (-.28, .28): m.obox(c + r * k + u * h - n * .008, r, u, n, .016, T - 2.06 - h, .016, "frame", skip="td")
    m.obox(c - n * .035, r, u, n, w + .04, h + .03, .07, "frame")
    for s in (1, -1): p = c + n * (.037 * s) + u * .015; e = r * (w / 2 * s); m.quad(p - e, p + e, p + e + u * h, p - e + u * h, ATLAS, "sign" + no)


def barber(w, t, h=1.2):
    # 이발관 등: 비스듬한 줄이 매끈하게 감긴 유리통
    c = w.p(t, h, .16); u = V(0, 1, 0); r_ = UV["barber"]; R, H, n = .068, .6, 20; m = w.m
    for y in (.03, .68): w.slab(t, h + y, .05, .05, .16, "chrome")
    m.lathe(c, [(0, 0), (.05, 0), (.085, .03), (.085, .07), (.07, .08)], "chrome", 20); m.lathe(c + u * (.08 + H), [(.07, 0), (.085, .01), (.085, .05), (.06, .09), (.025, .12), (.018, .15), (0, .16)], "chrome", 20)
    ring = [[m.bm.verts.new(B(c + V(math.cos(i / n * 6.28318) * R, .08 + j * H, math.sin(i / n * 6.28318) * R))) for i in range(n)] for j in (0, 1)]; vt = r_[1] + (r_[3] - r_[1]) * min(1, H / (R * 6.283 * 2))
    for i in range(n):
        k = (i + 1) % n; f = m.bm.faces.new((ring[0][i], ring[1][i], ring[1][k], ring[0][k])); f.material_index = page("barber"); f.smooth = True; a, b = r_[0] + (r_[2] - r_[0]) * i / n, r_[0] + (r_[2] - r_[0]) * (i + 1) / n; f.normal_update()
        uv = [(a, r_[1]), (a, vt), (b, vt), (b, r_[1])]
        if f.normal.dot(f.calc_center_median() - B(c + u * (.08 + H / 2))) < 0: f.normal_flip()
        co = {ring[0][i]: uv[0], ring[1][i]: uv[1], ring[1][k]: uv[2], ring[0][k]: uv[3]}
        for l in f.loops: l[m.ul].uv = co[l.vert]


# --- 가게마다 다른 앞면. t는 가게 가운데, k는 문이 있는 쪽(-1 왼쪽, 1 오른쪽) ---
def s101(w, t, k):  # 문구점: 초록 줄무늬 차양, 뽑기 기계, 완구 선반
    w.door(t + k * .9, "green", "no101"); window(w, t - k * 1.0, "101", h=1.05, H=1.0); fas(w, t, "101", 3.4); awning(w, t - k * 1.0, 2.0, "stripeG", 2.08); goods(w, t - k * .7, 1.1, 2); [capsule(w, t - k * (1.45 + i * .33)) for i in range(2)]
def s103(w, t, k):  # 열쇠: 반쯤 올린 셔터와 열쇠 판, 작은 카운터
    shutter(w, t + k * .2, 2.2, 1.0, 1.98); w.slab(t + k * .2, 0, 2.2, .8, .34, "yellow", col=True); w.slab(t + k * .2, .8, 2.3, .04, .4, "chrome"); w.panel(t + k * .2, .84, 2.1, .16, .02, "dwood"); w.board(t - k * 1.45, .95, .8, .8, "keys", "dwood"); fas(w, t + k * .2, "103", 2.4, 2.17); blade(w, t + k * 1.55, "v103"); plate(w, t - k * 1.45, "103", 1.95); stool(w.m, *w.p(t + k * .7, 0, .62), "blue"); [w.m.asset("padlock_1", w.p(t + k * .2 - .8 + g * .13, .84, .2), yawof(w) + rnd.uniform(-20, 20), 1.1, False) for g in range(5)]; w.m.asset("screwdriver_mp_1", w.p(t + k * .2 + .3, .842, .25), 60, .8, False)
def s104(w, t, k):  # 사진관: 짙은 나무 벽에 금색 글자, 액자
    clad(w, t - 1.75, t + 1.75, .1, 2.62, "plankd", .6, 1.26); plankdoor(w, t + k * .95, "plank"); letters(w, t - k * .45, "104", 2.3, 2.14); [w.board(t - k * (.05 + i * .55), 1.02 + (i % 2) * .1, .42, .56, "face%d" % i, "gold", .06) for i in range(3)]; blade(w, t + k * 1.62, "v104"); plate(w, t - k * 1.55, "104", 1.8); pic(w, t + k * 2.4, 1.3, .72, "p_camera", "black")
def s105(w, t, k):  # 이발관: 흰 타일, 양쪽 이발관 등
    clad(w, t - 1.8, t + 1.8, .1, 2.1, "tilew", .6, .6); front(w).door(t + k * .9, "blue", None); window(w, t - k * .7, "105", 1.7, 1.02, 1.0); fas(w, t, "105", 3.2); barber(w, t + k * 1.62); barber(w, t - k * 1.72); plate(w, t + k * 2.02, "105", 1.6)
def s106(w, t, k):  # 네일: 분홍 타일에 화분
    clad(w, t - 1.75, t + 1.75, .1, 2.1, "tilep", .6, .6); front(w).door(t + k * .9, "white", None); window(w, t - k * .75, "106", 1.6, .95, 1.07, "white"); fas(w, t, "106", 2.6, 2.16); plate(w, t + k * 1.58, "106", 1.7); plant(w.m, *w.p(t + k * .1, 0, .24), .8)
def s107(w, t, k):  # 세탁소: 알루미늄 미닫이, 세탁물 봉
    slide(w, t + k * .9, "alu"); window(w, t - k * .95, "107"); fas(w, t + k * .1, "107", 3.4); rack(w, t - k * .95, 1.4); plate(w, t + k * 1.88, "107", 1.6)
def s108(w, t, k):  # 컴퓨터 수리: 내린 셔터 반쪽과 쌓인 모니터
    w.door(t + k * .95, "dark", "no108"); shutter(w, t - k * .85, 1.7, 0, 2.02); fas(w, t, "108", 3.0, 2.16)
    c = t - k * .85; w.slab(c, .4, 1.5, .03, .42, "wood", d0=.05, skip=""); [w.slab(c + a, 0, .04, .4, .4, "wood", d0=.05, skip="") for a in (-.7, 0, .7)]
    for i, (a, h) in enumerate(((-.5, .43), (.02, .43), (.52, .43))): put(w, c + a, "pc_monitor_mp_1", .8, h, .04, rnd.uniform(-12, 12), False)
    for a in (-.56, -.28, .2, .5): put(w, c + a, "pc_mp_1", .68, 0, .06, rnd.uniform(-4, 4), False)
    put(w, c - .1, "pc_keyboard_mp_1", .8, .43, .3, 8, False); put(w, c + .3, "pc_speaker_1_left", .9, .43, .3, 10, False)
    w.m.solid(*mm(w.p(t - k * .85 - .75, 0, 0), w.p(t - k * .85 + .75, .8, .4)))
def s109(w, t, k):  # 직업소개소: 낡은 미닫이와 게시판
    slide(w, t + k * .9, "alu", 1.4); w.board(t - k * .75, .95, 1.5, 1.04, "bulletin", "dwood", .04); fas(w, t - k * .2, "109", 2.6); blade(w, t + k * 1.75, "v109"); plate(w, t - k * 1.7, "109"); bench(w, t - k * .8, L=1.2)
def s110(w, t, k):  # 구두 수선: 나무 매대
    clad(w, t - 1.7, t + 1.7, 1.0, 2.1, "plank", .6, 1.2); w.slab(t - k * .5, 0, 1.9, .9, .4, "dwood", col=True); clad2 = Wall(w.m, w.p(0, 0, .4), w.n); clad2.r = w.r; clad(clad2, t - k * .5 - .95, t - k * .5 + .95, 0, .9, "plank", .6, 1.2, .004, None); w.slab(t - k * .5, .9, 2.0, .04, .46, "wood")
    for i in range(5): pair(w, t - k * .5 - .75 + i * .32, .942, .24, ("black", "dwood", "red", "dark", "wood")[i], 1, sole="black", lace=i % 2 == 0)
    c = t - k * .5 + .82; [w.m.lathe(w.p(c + (g % 2) * .07 - .03, .942, .15 + g // 2 * .09), [(.028, 0), (.028, .025), (.03, .026), (.03, .034), (0, .034)], ("black", "red", "dwood", "gold")[g], 14) for g in range(4)]; w.m.asset("sponge_mp_1", w.p(c, .942, .36), 20, .8, False)
    window(w, t - k * .5, "110", 1.5, 1.12, .9, "dwood"); w.door(t + k * 1.05, "dwood", None, w=.8); fas(w, t, "110", 2.8, 2.16); plate(w, t - k * 1.52, "110", 1.7); stool(w.m, *w.p(t - k * .9, 0, .68), "orange")
def s111(w, t, k):  # 철학관: 한지 미닫이, 홍등, 벽에 쓴 붓글씨
    clad(w, t - 1.75, t + 1.75, .1, 2.12, "plankl", .6, 1.2); slide(front(w), t + k * .8, "lattice", 1.4); window(w, t - k * .85, "111", 1.4, .9, 1.1, "dwood"); letters(w, t, "111", 2.6, 2.17, .01); lantern(w, t + k * 1.68, 1.75); lantern(w, t - k * .02, 1.75); plate(w, t - k * 1.86, "111", 1.6)
def s202(w, t, k):  # 발레: 앞면 전체를 하얀 판과 분홍 굽도리로 감싸고 기둥, 몰딩, 커튼, 발레 봉을 단다
    w.slab(t, .1, 3.6, .76, .03, "pink"); w.slab(t, .86, 3.6, 1.76, .026, "white"); f = front(w); door, win = t + k * .9, t - k * .72
    for a in (-1, 1): w.slab(t + a * 1.76, .1, .14, 2.52, .075, "white", skip="bd"); w.slab(t + a * 1.76, .1, .18, .16, .09, "pink", skip="bd"); w.slab(t + a * 1.76, 2.02, .18, .07, .095, "pink"); w.slab(t + a * 1.76, 2.55, .18, .07, .095, "pink")
    f.door(door, "pink", None)
    for a, b in ((-1.69, .36), (1.44, 1.69)):   # 굽도리: 가로 몰딩과 눌린 판
        c, L = t + k * (a + b) / 2, b - a; w.slab(c, .84, L, .045, .055, "white", d0=.02); w.slab(c, .1, L, .1, .05, "white"); n = max(1, round(L / .52)); q = L / n
        for g in range(n):
            x = c - L / 2 + q * (g + .5)
            if q > .3: [w.slab(x, y, q - .1, .02, .012, "white", d0=.03) for y in (.27, .74)]; [w.slab(x + e * (q / 2 - .06), .29, .02, .45, .012, "white", d0=.03) for e in (-1, 1)]
    window(w, win, "202", 1.7, 1.0, 1.02, "white"); fas(w, t, "202", 2.86, 2.13)
    for e in (-1, 1):   # 묶어 놓은 분홍 커튼
        rs, ax = [], []
        for y, a, d in ((2.02, .15, .035), (1.75, .14, .04), (1.5, .1, .036), (1.36, .05, .026), (1.24, .075, .034), (1.03, .09, .038)): o = w.p(win + e * (.86 - a), y, .085); ax.append(o); rs.append([o + w.r * (math.cos(i / 20 * 6.2832) * a) + w.n * (math.sin(i / 20 * 6.2832) * d * (1 + .35 * math.cos(i * 1.885)))  for i in range(20)])
        w.m.rings(rs, "fab6", ax); w.m.cap(rs[-1], "fab6", B(ax[0])); w.slab(win + e * .81, 1.345, .11, .03, .06, "gold", d0=.06)
    w.m.tube([w.p(win - .95, 2.04, .09), w.p(win + .95, 2.04, .09)], .012, "gold", 8)
    w.m.tube([w.p(win - .85, .93, .16), w.p(win + .85, .93, .16)], .019, "wood", 10); [w.m.tube([w.p(win + e, .86, .05), w.p(win + e, .86, .16), w.p(win + e, .915, .16)], .009, "gold", 6) for e in (-.7, 0, .7)]
    x = t + k * .22; w.slab(x, 1.62, .07, .11, .02, "gold", d0=.026); w.m.tube([w.p(x, 1.67, .04), w.p(x, 1.67, .12), w.p(x, 1.71, .12)], .008, "gold", 6); w.m.lathe(w.p(x, 1.7, .12), [(0, 0), (.035, .004), (.062, .035), (.068, .065), (.058, .1), (.03, .125), (0, .13)], "cream", 16)
    plant(w.m, *w.p(x, 0, .2), .7); bx = win - k * .15; w.slab(bx, .3, .95, .04, .24, "white", d0=.05, skip=""); [w.slab(bx + e, 0, .04, .3, .22, "white", d0=.06, skip="d") for e in (-.42, .42)]
    for g, c in enumerate(("pink", "white", "pink")): pair(w, bx - .3 + g * .3, .34, .17, c, .78, sole="cream", lace=False)
    w.m.solid(*mm(w.p(bx - .48, 0, 0), w.p(bx + .48, .5, .3))); plate(f, t + k * 1.55, "202", 1.55); [pic(w, t - k * a, 1.0, .5, n, "gold") for a, n in ((2.2, "p_ballet"), (2.84, "p_pointe"))]


def s203(w, t, k):  # 코딩: 검은 벽과 화면들
    w.slab(t, .1, 3.6, 2.02, .03, "dark"); front(w).door(t + k * .95, "mint", None); fas(w, t, "203", 3.0, 2.16); [w.board(t - k * (.0 + (i % 3) * .56), 1.0 + (i // 3) * .46, .5, .375, ("code", "screen", "code", "code", "code", "screen")[i], "black", .07) for i in range(6)]; plate(w, t + k * 1.65, "203", 1.6)
def s204(w, t, k):  # 수학: 빨간 벽돌
    clad(w, t - 1.8, t + 1.8, .1, 2.12, "brickw", .5, .5); front(w).door(t + k * .9, "white", None); window(w, t - k * .85, "204", 1.7, .95, 1.07, "white"); fas(w, t, "204", 3.2); plate(w, t + k * 1.6, "204", 1.6)
def s205(w, t, k):  # 바둑: 밝은 나무와 살창, 밖에 바둑판
    clad(w, t - 1.75, t + 1.75, .1, 2.12, "plankl", .6, 1.2); plankdoor(w, t + k * .95, "plankd"); letters(w, t, "205", 2.7, 2.17, .01); blade(w, t + k * 1.62, "v205"); w.frame(t - k * .55, 1.7, .95, 2.02, "dwood", d=.07); w.panel(t - k * .55, .95, 1.7, 1.07, .04, "pw205"); c = w.p(t - k * .6, 0, .42)
    w.m.box((c.x - .2, c.y + .3, c.z - .2), (c.x + .2, c.y + .42, c.z + .2), "wood"); [w.m.box((c.x + a - .02, c.y, c.z + b - .02), (c.x + a + .02, c.y + .3, c.z + b + .02), "dwood", skip="td", col=False) for a in (-.16, .16) for b in (-.16, .16)]; [w.m.lathe(V(c.x - .14 + rnd.randrange(8) * .04, c.y + .42, c.z - .14 + rnd.randrange(8) * .04), [(.016, 0), (.014, .008), (0, .01)], ("black", "white")[i % 2], 8) for i in range(12)]; [stool(w.m, *w.p(t - k * .6 + a, 0, .3), "green") for a in (-.46, .46)]; plate(w, t - k * 1.6, "205", 1.7)
def s208(w, t, k):  # 미술: 벽에 건 그림들과 이젤
    front(w).door(t + k * .9, "mint", None); [w.board(t - k * (-.05 + (i % 3) * .66) - k * .2, .98 + (i // 3) * .54 + rnd.uniform(-.02, .02), .5, .39, "paint%d" % i, ("wood", "red", "blue", "yellow", "green", "purple")[i], .035) for i in range(6)]; fas(w, t, "208", 3.0, 2.18); blade(w, t + k * 1.66, "v208", 1.1); plate(w, t + k * .2, "208", 1.9)
    p = w.p(t - k * 1.0, 0, .3); [w.m.tube([p + w.r * a, p + V(0, 1.25, 0) - w.n * .06], .012, "wood") for a in (-.24, .24)]; w.m.tube([p - w.n * .24, p + V(0, 1.2, 0) - w.n * .06], .012, "wood"); w.slab(t - k * 1.0, .5, .55, .42, .02, "white", d0=.3); w.panel(t - k * 1.0, .52, .5, .38, .322, "paint2"); w.m.solid(*mm(w.p(t - k - .28, 0, 0), w.p(t - k + .28, 1.2, .34)))
def s209(w, t, k):  # 서당: 짙은 나무와 한지 문
    clad(w, t - 1.75, t + 1.75, .1, 2.12, "plankd", .6, 1.2); slide(front(w), t + k * .85, "lattice", 1.4); window(w, t - k * .85, "209", 1.4, .9, 1.1, "dwood"); fas(w, t, "209", 2.9, 2.16); shoes(w, t - k * .85, 1.0, 2); plate(w, t + k * 1.82, "209", 1.6)
def s210(w, t, k):  # 주산: 내린 셔터(오늘은 쉬는 날)
    shutter(w, t - k * .3, 2.4, 0, 2.02); fas(w, t - k * .3, "210", 2.9, 2.17); blade(w, t + k * 1.5, "v210"); plate(w, t + k * 1.2, "210", 1.6); pic(w, t - k * .62, .7, .72, "p_abacus", d=.04)
def s211(w, t, k):  # 논술: 밖에 내놓은 책장
    w.door(t + k * .9, "wood", "no211"); pic(w, t + k * 1.98, .95, .56, "p_pen", "dwood"); shelfbooks(w, t - k * .85, 1.5, 5); fas(w, t, "211", 3.1, 2.14); w.slab(t - k * .85, 1.76, .5, .03, .2, "wood"); carton(w.m, *w.p(t - k * 1.2, 1.745, .13), .3, .2, .2, math.degrees(math.atan2(w.r.z, w.r.x)))


def shop(w, t, no, color=None, flip=False): globals()["s" + no](w, t, 1 if flip else -1)
