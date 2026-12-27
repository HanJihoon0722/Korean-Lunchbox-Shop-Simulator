# 손님 13명의 옷감 색과 주름(노멀), 얼굴 그림과 색만 다른 13종(14~26번)의 그림을 만드는 스크립트. build_customers.py가 내보낸 폴더를 인자로 받고, 옷의 3D 위치를 보고 칠해 이음매가 없다
import os, sys
import numpy as np
from PIL import Image, ImageFilter
ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../.."))
SRC = sys.argv[1]; ONLY = [int(a) for a in sys.argv[2:] if a != "face"] or range(1, 27)
OUT = os.path.join(ROOT, "Assets/05. Art/Models/Characters/Customers/"); FACE = os.path.join(ROOT, "Assets/09. ThirdParty/npc_casual_set_00/Textures/"); os.makedirs(OUT, exist_ok=True)
R = 2048
rng = np.random.default_rng(5); LAT = rng.random((64, 64, 64)).astype("f4")

def noise(p, f, seed=0):
    q = p * f + seed * 7.31; i = np.floor(q).astype(int); t = q - i; t = t * t * (3 - 2 * t); o = 0
    for a in (0, 1):
        for b in (0, 1):
            for c in (0, 1): o = o + LAT[(i[..., 0] + a) & 63, (i[..., 1] + b) & 63, (i[..., 2] + c) & 63] * (t[..., 0] if a else 1 - t[..., 0]) * (t[..., 1] if b else 1 - t[..., 1]) * (t[..., 2] if c else 1 - t[..., 2])
    return o
def fbm(p, f, seed=0): return noise(p, f, seed) * .55 + noise(p, f * 2.1, seed + 1) * .3 + noise(p, f * 4.3, seed + 2) * .15
def sm(a, b, x): t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def near(x, c, w): return np.exp(-((x - c) / w) ** 2)
def line(x, c, w): return np.clip(1 - np.abs(x - c) / w, 0, 1)
MAP = {}  # 색만 다른 손님을 칠할 때 원래 색을 바꿔 읽는 표
def rgb(h): h = MAP.get(h, h); return np.array([int(h[i:i + 2], 16) for i in (0, 2, 4)], "f4") / 255
def saw(x): x = x % 1; return np.abs(x * 2 - 1)

def raster(d):
    uv = d["uv"] * R - .5; T = d["t"]; at = np.concatenate([d["p"], d["n"], d["ao"][:, None]], 1).astype("f4"); buf = np.zeros((R, R, 7), "f4"); part = np.full((R, R), -1, "i2")
    for t, k in zip(T, d["part"]):
        a, b, c = uv[t]; x0, y0 = np.floor(np.minimum(np.minimum(a, b), c)).astype(int) - 1; x1, y1 = np.ceil(np.maximum(np.maximum(a, b), c)).astype(int) + 1; x0, y0 = max(x0, 0), max(y0, 0); x1, y1 = min(x1, R - 1), min(y1, R - 1)
        den = (b[1] - c[1]) * (a[0] - c[0]) + (c[0] - b[0]) * (a[1] - c[1])
        if abs(den) < 1e-6 or x1 < x0 or y1 < y0: continue
        X, Y = np.meshgrid(np.arange(x0, x1 + 1), np.arange(y0, y1 + 1)); u = ((b[1] - c[1]) * (X - c[0]) + (c[0] - b[0]) * (Y - c[1])) / den; v = ((c[1] - a[1]) * (X - c[0]) + (a[0] - c[0]) * (Y - c[1])) / den; w = 1 - u - v; m = (u >= -.02) & (v >= -.02) & (w >= -.02)
        if not m.any(): continue
        q = u[m][:, None] * at[t[0]] + v[m][:, None] * at[t[1]] + w[m][:, None] * at[t[2]]; buf[Y[m], X[m]] = q; part[Y[m], X[m]] = k
    return buf, part
def spread(img, mask, n):
    img = img.copy(); mask = mask.copy()
    for _ in range(n):
        for ax, s in ((0, 1), (0, -1), (1, 1), (1, -1)):
            m = np.roll(mask, s, ax) & ~mask; img[m] = np.roll(img, s, ax)[m]; mask |= m
    return img, mask

# 팔 중심선을 따라 잰 길이와 팔 둘레를 따라 잰 거리. build_customers.py의 arc와 같다. 팔꿈치 .474, 손목 .756
SH, EL, HA = np.array([.184, .018, 1.493]), np.array([.459, .006, 1.402]), np.array([.643, -.202, 1.351]); U1 = (EL - SH) / np.linalg.norm(EL - SH); U2 = (HA - EL) / np.linalg.norm(HA - EL); AE = .184 + np.linalg.norm(EL - SH)
def armof(p):
    q = np.stack([np.abs(p[..., 0]), p[..., 1], p[..., 2]], -1); on = (q[..., 0] > .2) & (q[..., 2] > 1.26); k = (q - EL) @ (U1 + U2) / np.linalg.norm(U1 + U2); low = k > 0; k = sm(-.05, .05, k); a = (AE + (q - EL) @ U2) * k + (.184 + (q - SH) @ U1) * (1 - k); u = 0
    for U, m in ((U1, 1 - k), (U2, k)): up = np.array([0, 0, 1.]) - U * U[2]; up /= np.linalg.norm(up); sd = np.cross(U, up); u = u + m * np.arctan2((q - EL) @ sd, (q - EL) @ up) * .05
    return np.where(on, a, np.abs(p[..., 0])), u, on
# ---------------- 옷감 ----------------
def folds_top(p, amt=1., cuff=.735):
    x = armof(p)[0]; z = p[..., 2]; w = fbm(p, 7, 3); arm = sm(.20, .27, x)
    a = np.sin(6.283 * (x * 17 + p[..., 1] * 5 + 2.6 * w)); a = np.sign(a) * np.abs(a) ** 1.4
    h = arm * a * (.55 * near(x, .474, .06) + .75 * near(x, cuff - .06, .045) + .18)
    b = np.sin(6.283 * (z * 9.5 + x * 7 + 2.8 * fbm(p, 5, 8))); h += (1 - arm) * b * (.75 * near(z, 1.04, .055) + .35 * near(z, 1.15, .06) + .55 * near(x, .17, .05) * near(z, 1.33, .09) + .10)
    return h * .0032 * amt + (fbm(p, 9, 20) - .5) * .004 * amt
def folds_leg(p, amt=1., hem=.10):
    z = p[..., 2]; w = fbm(p, 8, 5); a = np.sin(6.283 * (z * 19 + p[..., 0] * 5 + 2.4 * w)); a = np.sign(a) * np.abs(a) ** 1.3
    h = a * (1.0 * near(z, hem + .06, .07) + .55 * near(z, .53, .06) + .14); b = np.sin(6.283 * ((np.abs(p[..., 0]) * 9 + z * 6) + 1.8 * w)); h += b * .8 * near(z, .93, .05) * sm(.16, .04, np.abs(p[..., 0]))
    return h * .0030 * amt + (fbm(p, 8, 31) - .5) * .0035 * amt
def around(p, c=0.): return np.arctan2(p[..., 0], -(p[..., 1] - c)) * .16  # 몸통 둘레를 따라 잰 거리(m)
def legaround(p): return np.arctan2(np.abs(p[..., 0]) - .135, -p[..., 1]) * .075
def ribs(s, w): return (np.abs(np.sin(np.pi * s / w)) - .5)
def seam(d, w=.0022): return -np.exp(-(d / w) ** 2)

class C:
    """칠할 곳의 색 c, 높이 h(m), 매끄러움 g"""
    def __init__(s, p, n): s.p, s.n = p, n; s.x, s.y, s.z = p[:, 0], p[:, 1], p[:, 2]; s.a, s.u, s.on = armof(p); s.c = np.ones((len(p), 3), "f4"); s.h = np.zeros(len(p), "f4"); s.g = np.full(len(p), .18, "f4"); s.front = n[:, 1] < 0
    def base(s, col, mott=.10, f=14): s.c[:] = rgb(col); s.c *= (1 - mott / 2 + mott * fbm(s.p, f, 40))[:, None]; return s
    def mix(s, m, col): s.c += (rgb(col) - s.c) * np.clip(m, 0, 1)[:, None]; return s
    def dark(s, m): s.c *= (1 - np.clip(m, 0, 1))[:, None]; return s
    def cut(s, d, w=.0022, depth=.0018, shade=.35): q = np.exp(-(d / w) ** 2); s.h -= q * depth; s.dark(q * shade); return s
    def stitch(s, d, along, col, w=.0011): s.mix(line(d, 0, w) * (saw(along / .006) > .35) * .8, col); return s
    def weave(s, a=.05, f=520): s.c *= (1 + a * (noise(s.p, f, 50) - .5) * 2)[:, None]; return s

def denim(s, col, hem, wear=.35):
    s.base(col, .14, 9).weave(.13, 430); s.h += folds_leg(s.p, 1.1, hem); s.mix(wear * near(s.z, .62, .20) * sm(.06, .02, np.abs(np.abs(s.x) - .135)) * s.front * (.6 + .8 * fbm(s.p, 30, 9)), "a9bdd2"); s.c *= (1 + 9 * folds_leg(s.p, 1, hem))[:, None]; pants_lines(s, hem, "c08a45")
def pants_lines(s, hem, st=None, crease=False):
    x = np.abs(s.x); out = np.abs(legaround(s.p) - .118)  # 바깥 옆선
    s.cut(np.where(x > .10, np.abs(s.y - .006), 1.), .0018, .0012, .30); s.cut(np.where((s.z > .86) & (np.abs(s.y) > .03), s.x, 1.), .002, .0012, .3); s.cut(s.z - hem - .022, .0014, .0008, .22); s.cut(s.z - 1.045, .002, .0015, .3)
    if st: s.stitch(s.z - hem - .019, s.x + s.y, st); s.stitch(s.z - 1.050, s.x, st); s.stitch(np.where(s.front & (s.z > .92), s.x - .022 - .02 * sm(.99, .93, s.z), 1.), s.z, st)
    d = np.where(s.front, x - .10 - (1.03 - s.z) * .55, 1.); s.cut(np.where((s.z > .955) & (s.z < 1.04), d, 1.), .0018, .0015, .35)
    b = np.maximum(np.abs(x - .085) - .055, np.abs(s.z - .93) - .062); s.cut(np.where(~s.front, b, 1.), .0018, .0016, .28)
    if crease: q = np.where(np.abs(s.y) > .02, np.abs(x - np.interp(s.z, [.1, .55, .95], [.152, .137, .115])), 1.); s.h += np.exp(-(q / .004) ** 2) * .0022; s.c *= (1 + .10 * np.exp(-(q / .003) ** 2))[:, None]
def slacks(s, col, hem=.085): s.base(col, .05).weave(.06); s.h += folds_leg(s.p, .75, hem); pants_lines(s, hem, None, True); s.g[:] = .22
def belt(s, col="2a211c"): m = (np.abs(s.z - 1.062) < .017); s.mix(m * 1., col); s.g[m] = .42; s.cut(np.abs(s.z - 1.062) - .017, .002, .002, .4); b = (np.maximum(np.abs(s.x) - .022, np.abs(s.z - 1.062) - .018) < 0) & s.front; s.mix(b * 1., "b9b4a6"); s.mix((np.maximum(np.abs(s.x) - .014, np.abs(s.z - 1.062) - .010) < 0) & s.front, col); s.g[b] = .6
def ribbed(s, m, along, w=.0052, d=.0016): r = ribs(along, w); s.h += np.where(m, r * d, 0); s.c *= np.where(m, 1 + .14 * r, 1)[:, None]
def sweat(s, col, hem, melange=0., cuff=.735, amt=1.15):
    s.base(col, .06).weave(.05 + melange, 620); f = folds_top(s.p, amt, cuff); s.h += f; s.c *= (1 + 10 * f)[:, None]; ax = s.a; cu = s.on & (ax > cuff - .060); lo = s.z < hem + .058
    ribbed(s, cu, s.u); ribbed(s, lo & ~cu, around(s.p)); s.cut(np.where(ax > .3, ax - cuff + .060, 1.), .002, .002); s.cut(np.where(ax < .25, s.z - hem - .058, 1.), .002, .002); armseam(s)
def armseam(s, x0=.178): ax = np.abs(s.x); s.cut(np.where(s.z > 1.22, ax - x0 - (s.z - 1.40) * -.12, 1.), .002, .0014, .25)
def zipline(s, w=.006, metal="8d8f92"): m = np.where(s.front, np.abs(s.x), 1.); s.mix(m < w * .5, metal); s.dark((m < w * .5) * (saw(s.z / .005) > .5) * .35); s.cut(m - w * 1.6, .0018, .0014, .3)
def quilt(s, col, step=.075, cross=False):
    s.base(col, .05, 20); a = around(s.p)
    if cross: q = np.minimum(np.abs((a / step + s.z / step) % 1 - .5), np.abs((a / step - s.z / step) % 1 - .5)); s.h += np.clip(q * 5, 0, 1) ** .5 * .0045; s.dark(np.exp(-(q / .05) ** 2) * .32)
    else: q = np.abs((s.z / step + .02 * noise(s.p, 12)) % 1 - .5) * 2; q = 1 - q; s.h += np.sqrt(np.clip(q, 0, 1)) * .011; s.h += .0022 * np.sin(6.283 * (a * 26 + 2 * fbm(s.p, 9))) * np.exp(-(q / .35) ** 2); s.dark(np.exp(-(q / .12) ** 2) * .38)
    s.g[:] = .34
def knit(s, col, w=.008, amt=.9):
    s.base(col, .05); a = around(s.p); ar = s.on; u = np.where(ar, s.u, a); v = np.where(ar, s.a, s.z); k = np.abs(np.sin(np.pi * u / w)) * (.65 + .35 * np.sin(6.283 * (v / (w * .8) + np.abs((u / w) % 1 - .5)))); s.h += k * .0017 + folds_top(s.p, amt); s.c *= (.86 + .22 * k)[:, None]
def flowers(s, cols, step=.045):
    q = np.stack([np.where(s.on, s.a, around(s.p)), np.where(s.on, s.u, s.z)], 1) / step; i = np.floor(q); best = np.full(len(q), 9.); ang = np.zeros(len(q)); idn = np.zeros(len(q), int)
    for dx in (-1, 0, 1):
        for dy in (-1, 0, 1):
            c = i + [dx, dy]; hsh = (np.sin(c[:, 0] * 127.1 + c[:, 1] * 311.7) * 43758.5) % 1; h2 = (np.sin(c[:, 0] * 269.5 + c[:, 1] * 183.3) * 43758.5) % 1; e = q - c - np.stack([.25 + .5 * hsh, .25 + .5 * h2], 1); r = np.hypot(e[:, 0], e[:, 1]); m = r < best; best[m] = r[m]; ang[m] = (np.arctan2(e[:, 1], e[:, 0]) + hsh * 6)[m]; idn[m] = (hsh * 997).astype(int)[m]
    pet = .20 + .10 * np.cos(ang * 5); leaf = (best < .46) & (np.cos(ang * 2 + 1) > .86) & (best > .22); s.mix(leaf * .8, "5f7a52")
    for k, c in enumerate(cols): s.mix((best < pet) & (idn % len(cols) == k), c)
    s.mix(best < .07, "f0d488")
def shirt(s, col, amt=.8, hem=1.0): s.base(col, .03).weave(.03); f = folds_top(s.p, amt); s.h += f; s.c *= (1 + 12 * f)[:, None]; armseam(s)
def placket(s, w=.016, bt="e9e6dc", zs=()):
    m = np.where(s.front & (np.abs(s.x) < .1), s.x, 1.); s.cut(m - w, .0014, .0012, .22); s.cut(m + w, .0014, .0010, .15)
    for z in zs: r = np.hypot(np.where(s.front, s.x, 1.), s.z - z); s.mix(r < .0055, bt); s.cut(r - .0055, .0012, .0010, .35)

def leather(s, col): s.base(col, .10, 30); s.h += (noise(s.p, 260) - .5) * .0006; s.g[:] = .40
def plain(s, col, g=.2): s.base(col, .06); s.weave(.05); s.g[:] = g
def hairlike(s, col): s.base(col, .3, 60); k = noise(s.p, 120, 3); s.c *= (.62 + .75 * k)[:, None]; s.h += (noise(s.p, 150, 6) - .5) * .004; s.g[:] = .30

def paint(n, name, s):
    if name == "button": s.base({3: "e8e2d2", 7: "3d2f25", 8: "6d5138", 11: "e4e0d4", 13: "23242a"}.get(n, "dddddd")); s.g[:] = .45; return
    if name == "frame": s.base({1: "1b1b1d", 4: "7b6a4a", 13: "33291f"}[n], .02); s.g[:] = .6; return
    if n == 1:
        if name == "jeans": denim(s, "3d5472", .085)
        elif name in ("hoodie", "hood", "pouch"):
            if name == "hoodie": sweat(s, "9a9c9f", .96, .16)
            else: s.base("9a9c9f", .06).weave(.21, 620); s.h += (fbm(s.p, 16, 4) - .5) * .006
            if name == "pouch": s.cut(np.abs(s.x) - .083 - np.clip(1.135 - s.z, 0, 1) * .30, .002, .001, .2)
        elif name == "cord": plain(s, "e6e6e4")
        elif name == "bag": plain(s, "24272c"); s.weave(.10, 380); s.h += (fbm(s.p, 14, 2) - .5) * .008; s.mix((np.abs(s.z - 1.29) < .004) & (s.y > .2), "6e7378"); s.cut(s.z - 1.40, .003, .002, .4); m = np.maximum(np.abs(s.x) - .030, np.abs(s.z - 1.345) - .013); s.mix((m < 0) & (s.y > .19), "b8b2a4")
        else: plain(s, "2b2e34"); s.weave(.10, 380)
    if n == 2:
        if name == "slacks": slacks(s, "2a3142"); belt(s)
        elif name == "shirt": shirt(s, "e9edf2", .85); placket(s, .017, "f7f7f4", np.arange(1.06, 1.5, .085)); s.cut(np.where(s.on, s.a - .672, 1.), .002, .0015, .22); b = np.maximum(np.abs(s.x + .085) - .045, np.abs(s.z - 1.30) - .052); s.cut(np.where(s.front, b, 1.), .0015, .0012, .20)
        elif name == "collar": s.base("eef1f5", .02).weave(.03)
        elif name == "tie": s.base("6b2433", .05); q = ((s.x + s.z) / .030) % 1; s.mix(q < .16, "c9b98f"); s.mix((q > .24) & (q < .28), "c9b98f"); s.g[:] = .36
        elif name == "lanyard": plain(s, "2f6ea8", .3)
        elif name == "card": s.base("f4f4f1", .02); s.mix(s.z > 1.195, "2f6ea8"); s.mix(np.maximum(np.abs(s.x + .012) - .011, np.abs(s.z - 1.172) - .014) < 0, "b9a892"); [s.mix(np.maximum(np.abs(s.x - .013) - .009, np.abs(s.z - z) - .0016) < 0, "8a8f96") for z in (1.182, 1.174, 1.166)]; s.mix(np.maximum(np.abs(s.x) - .020, np.abs(s.z - 1.143) - .0018) < 0, "8a8f96"); s.g[:] = .5
    if n == 3:
        if name == "slacks": slacks(s, "8d7c62", .08); belt(s, "3a2c22")
        elif name in ("polo", "placket"):
            s.base("2f4a63", .05).weave(.09, 520); ar = s.on; q = (s.z / .066) % 1; m = ~ar & (s.z < 1.40) & (name == "polo"); s.mix(m & (q < .30), "d8d6cc"); s.mix(m & (q > .42) & (q < .48), "c4553f")
            if name == "polo": f = folds_top(s.p, 1.1, .38); s.h += f; s.c *= (1 + 11 * f)[:, None]; armseam(s); c = s.on & (s.a > .335); ribbed(s, c, s.u, .0045); s.mix(c * .5, "24394e"); s.cut(s.z - 1.005, .0015, .001, .25)
        elif name == "collar": s.base("27405a", .05).weave(.1); s.mix(line(s.z, 1.512, .003) * 0, "d8d6cc")
    if n == 4:
        if name == "slacks": slacks(s, "5b5c5e", .08)
        elif name == "knit": knit(s, "7d2f33", .009)
        elif name in ("jumper", "collar2", "pocket"):
            s.base("b3a283", .05).weave(.05); s.g[:] = .26
            if name == "jumper": f = folds_top(s.p, 1.35); s.h += f; s.c *= (1 + 10 * f)[:, None]; armseam(s); cu = s.on & (s.a > .678); ribbed(s, cu, s.u); ribbed(s, (s.z < 1.050) & ~cu, around(s.p)); s.cut(np.where(np.abs(s.x) < .25, s.z - 1.050, 1.)); s.cut(np.where(s.on, s.a - .678, 1.)); m = np.abs(np.abs(s.x) - .014 - (s.z - 1.0) * .076); s.mix(s.front & (m < .005) & (s.z < 1.5), "9a958a"); s.dark((s.front & (m < .005) & (s.z < 1.5)) * (saw(s.z / .005) > .5) * .3); s.cut(np.where(s.front, m - .010, 1.), .0016, .001, .2)
            if name == "pocket": s.cut(np.abs(np.abs(s.x) - .150 - (1.125 - s.z) * .1), .003, .002, .5)
        elif name == "cap": s.base("6a6459", .06); s.c *= (.80 + .4 * noise(s.p, 210, 12))[:, None]; s.weave(.2, 420)
    if n == 5:
        if name == "cargo":
            slacks(s, "4d4f3d"); 
            b = np.maximum(np.abs(s.z - .66) - .080, np.abs(s.y - .0) - .062); m = np.abs(s.x) > .165; s.cut(np.where(m, b, 1.), .003, .004, .45); s.cut(np.where(m & (np.abs(s.y) < .062), s.z - .705, 1.), .003, .003, .4); s.h += np.where(m & (b < 0), .003, 0)
        elif name in ("sweat", "band"): sweat(s, "d9d3c4", .985, .06); 
        elif name in ("vest", "vcollar"): quilt(s, "2d4a3f", .078)
        elif name in ("cap", "brim"): plain(s, "23282d"); 
        if name == "cap": m = np.maximum(np.abs(s.x) - .026, np.abs(s.z - s.z.max() + .062) - .010); s.mix((m < 0) & (s.n[:, 1] < -.3), "d8a13a"); s.cut(np.where(np.abs(s.y) > .02, s.x, 1.), .0016, .0012, .3)
    if n == 6:
        if name == "tights": s.base("26242a", .04); s.g[:] = .3
        elif name == "skirt": s.base("5b5148", .05).weave(.05); a = np.arctan2(s.x, -s.y); q = np.cos(a * 12); k = sm(1.06, .70, s.z); s.h += q * .004 * k; s.c *= (1 + .20 * q * k)[:, None]; pl = np.minimum(saw(a * 12 / 6.2832 * 2), saw(s.z / .055)); s.mix((saw(s.z / .11) < .07) * .35, "d9c9a8"); s.mix((saw(a * 12 / 6.2832) < .06) * .30, "d9c9a8")
        elif name in ("sweat", "band"):
            sweat(s, "ece4d2", .965, .03, .60, 1.25)
            if name == "sweat": r = np.hypot(s.x, (s.z - 1.335) * 1.0); s.mix(s.front & (np.abs(r - .042) < .005), "5d7f6a"); s.mix(s.front & (np.maximum(np.abs(s.x) - .020, np.abs(s.z - 1.335) - .005) < 0), "5d7f6a"); s.mix(s.front & (np.maximum(np.abs(s.x) - .030, np.abs(np.abs(s.z - 1.335) - .016) - .0022) < 0) & (r < .036), "5d7f6a")
        elif name == "bag": leather(s, "8a5a3c"); s.cut(s.z - .985, .003, .002, .4); s.mix(np.hypot(s.y + .03, s.z - .975) < .009, "d6b26a")
        else: leather(s, "7a4e33")
    if n == 7:
        if name == "slacks": slacks(s, "24242a", .08)
        elif name in ("knit", "turtle"): knit(s, "e3dccf", .008); 
        else:
            s.base("b08a5e", .06, 8).weave(.09, 480); s.g[:] = .2
            if name == "coat": f = folds_top(s.p, .85); s.h += np.where(s.z > .95, f, (fbm(s.p * [1, 1, .25], 14, 2) - .5) * .010); s.c *= (1 + 8 * f * (s.z > .95))[:, None]; armseam(s); s.cut(np.where((s.y > .02) & (s.z < 1.45), s.x, 1.), .002, .0014, .25); s.cut(np.where(s.on, s.a - .672, 1.), .002, .0014, .22); s.cut(s.z - .555, .0016, .001, .15)
    if n == 8:
        if name == "jeans": denim(s, "4f6c8c", .095, .5)
        elif name == "stripe": s.base("f0ede4", .03); s.mix(((s.z / .030) % 1) < .36, "34455f"); s.h += folds_top(s.p, .6)
        elif name == "cardigan": knit(s, "a8636c", .010, 1.0); ribbed(s, (s.z < .985) | (s.on & (s.a > .678)), np.where(s.on, s.u, around(s.p)), .007, .002); m = np.abs(s.x) - .032 - (s.z - .93) * .07; q = s.front & (m < .026) & (np.abs(s.x) < .12); s.cut(np.where(s.front, m - .026, 1.), .002, .002, .3); ribbed(s, q, s.z, .007, .002)
        elif name == "bag": leather(s, "3b3f46"); s.mix(np.hypot(s.y + .03, s.z - .975) < .009, "c9ccd0")
        else: leather(s, "34383f")
    if n == 9:
        if name == "mompe": s.base("3f3450", .06); s.h += folds_leg(s.p, 1.5, .11); s.c *= (1 + 9 * folds_leg(s.p, 1.5, .11))[:, None]; q = np.stack([legaround(s.p), s.z], 1) / .034; i = np.floor(q); hs = (np.sin(i[:, 0] * 12.9898 + i[:, 1] * 78.233) * 43758.5) % 1; e = q - i - .5 - (hs[:, None] - .5) * .4; s.mix(np.hypot(e[:, 0], e[:, 1]) < .13 + .08 * hs, "9d8fb5")
        elif name in ("blouse", "collar"): 
            shirt(s, "f1e6dc", 1.0) if name == "blouse" else s.base("f1e6dc", .03); flowers(s, ["c4495a", "e08a4c", "7a5aa0"])
        elif name == "quilt": quilt(s, "7a3350", .055, True); m = np.abs(np.abs(s.x) - .010 - (s.z - 1.0) * .098); s.mix(s.front & (m < .008) & (s.z < 1.5), "4a1c30"); s.mix((np.abs(s.z - 1.008) < .008), "4a1c30")
        elif name == "perm": hairlike(s, "6f6a66")
    if n == 10:
        if name == "jogger": s.base("2b2d33", .05).weave(.05); s.h += folds_leg(s.p, 1.3, .11); s.c *= (1 + 9 * folds_leg(s.p, 1.3, .11))[:, None]; q = np.where((np.abs(s.x) > .14) & (np.abs(s.n[:, 0]) > .5), np.abs(s.y - .005), 1.); s.mix(q < .012, "e8e8e6"); s.mix(q < .004, "2b2d33"); m = s.z < .165; ribbed(s, m, legaround(s.p)); s.cut(s.z - .165)
        elif name in ("track", "tcollar"):
            s.base("2f6f78", .05).weave(.03); s.g[:] = .30
            if name == "track": sh = s.z > 1.41 - .25 * np.clip(np.abs(s.x) - .16, 0, .06); s.mix(sh * 1., "ecebe6"); s.cut(s.z - (1.41 - .25 * np.clip(np.abs(s.x) - .16, 0, .06)), .002, .0014, .3); ar = np.abs(s.x) > .19; q = np.where(ar, np.abs(np.where(s.on, s.u, s.y - .018)), 1.); s.mix(np.abs(q - .010) < .004, "2b2d33"); f = folds_top(s.p, 1.2); s.h += f; s.c *= (1 + 10 * f)[:, None]; zipline(s); cu = s.on & (s.a > .678); s.mix(cu * 1., "2b2d33"); ribbed(s, cu, s.u); lo = s.z < 1.04; s.mix(lo * 1., "2b2d33"); ribbed(s, lo, around(s.p))
            else: s.base("ecebe6", .03); zipline(s)
        elif name in ("cap", "brim"): plain(s, "ece7da"); 
        if name == "cap": s.cut(np.where(np.abs(s.y) > .02, s.x, 1.), .0016, .0012, .25); r = np.hypot(s.x, s.z - s.z.max() + .060); s.mix((np.abs(r - .013) < .004) & (s.n[:, 1] < -.3), "2f6f78")
    if n == 11:
        if name == "chino": slacks(s, "a8946f", .085)
        elif name in ("tee", "teeneck"): s.base("efeee9", .03).weave(.04); s.h += folds_top(s.p, .5)
        elif name in ("plaid", "collar", "button"):
            s.base("b8433c", .05).weave(.10, 480); a = np.where(s.on, s.u, around(s.p)) / .052; v = np.where(s.on, s.a, s.z) / .052
            for q in (a, v): s.mix((np.abs(q % 1 - .5) < .20) * .52, "1f2a44"); s.mix((np.abs(q % 1 - .02) < .022) * .8, "e9e2cf")
            if name == "plaid": f = folds_top(s.p, 1.0); s.h += f; s.c *= (1 + 10 * f)[:, None]; armseam(s); s.cut(np.where(s.on, s.a - .672, 1.), .002, .0015, .22)
        elif name == "bag": plain(s, "2e3a33"); s.weave(.10, 380); s.cut(s.z - .985, .003, .002, .4)
        else: plain(s, "27302b"); s.weave(.10, 380)
    if n == 12:
        if name == "hike": s.base("33363c", .05).weave(.06); s.h += folds_leg(s.p, .9, .085); s.c *= (1 + 8 * folds_leg(s.p, .9, .085))[:, None]; pants_lines(s, .085); q = np.where((np.abs(s.x) > .14) & (np.abs(s.n[:, 0]) > .45), np.abs(s.y - .02), 1.); s.mix(q < .007, "d6447a"); k = s.front & (np.abs(s.z - .53) < .095); s.mix(k * .8, "24262b"); s.cut(np.where(s.front, np.abs(s.z - .53) - .095, 1.), .002, .0014, .3)
        elif name in ("wind", "tcollar"):
            s.base("d6447a", .05).weave(.03); s.g[:] = .32
            if name == "wind":
                y = 1.33 - .10 * np.clip(np.abs(s.x) / .2, 0, 1); up = (s.z > y) & ~s.on; s.mix(up * 1., "4a3f63"); s.cut(np.where(s.on, 1., s.z - y), .002, .0016, .3); s.mix(np.where(s.on, 0, np.abs(s.z - y + .008) < .003) * 1., "f0ece4"); m = s.on & (s.a < .40); s.mix(m * 1., "4a3f63"); s.cut(np.where(s.on, s.a - .40, 1.), .002, .0014, .3)
                f = folds_top(s.p, 1.35); s.h += f; s.c *= (1 + 10 * f)[:, None]; zipline(s, .007, "f0ece4"); cu = s.on & (s.a > .700); s.mix(cu * 1., "4a3f63"); ribbed(s, cu, s.u); d = np.abs((np.abs(s.x) - .085) - (s.z - 1.07) * .35); q = s.front & (np.abs(s.z - 1.07) < .065) & ~s.on; s.mix((d < .0035) & q, "2b2732")
            else: s.mix(s.z > -1, "4a3f63"); zipline(s, .007, "f0ece4")
        elif name == "bag": plain(s, "2f7d86"); s.weave(.10, 380); s.h += (fbm(s.p, 14, 2) - .5) * .008; s.cut(s.z - 1.40, .003, .002, .4); s.mix((np.abs(s.z - 1.29) < .005) & (s.y > .2), "e8c14a")
        elif name == "strap": plain(s, "24282c"); s.weave(.10, 380)
        else: plain(s, "efe9dc")
        if name == "cap": s.cut(np.where(np.abs(s.y) > .02, s.x, 1.), .0016, .0012, .25); m = np.maximum(np.abs(s.x) - .022, np.abs(s.z - s.z.max() + .062) - .008); s.mix((m < 0) & (s.n[:, 1] < -.3), "d6447a")
    if n == 13:
        if name == "slacks": slacks(s, "3b4047")
        elif name == "shirt": shirt(s, "eef0f0", .6); placket(s, .017, "f7f7f4", np.arange(1.06, 1.5, .085))
        elif name == "collar": s.base("f1f2f2", .02).weave(.03)
        else:
            s.base("41474f", .05).weave(.10, 460); s.g[:] = .2; s.c *= (1 + .05 * (saw(np.where(s.on, s.u, around(s.p)) / .012) < .12))[:, None]
            if name == "jacket": f = folds_top(s.p, .8); s.h += f; s.c *= (1 + 9 * f)[:, None]; armseam(s); s.cut(np.where((s.y > .02) & (s.z < 1.45), s.x, 1.), .002, .0014, .25); s.cut(s.z - .902, .0016, .0008, .12); b = np.maximum(np.abs(s.x - .095) - .040, np.abs(s.z - 1.315) - .006); s.cut(np.where(s.front & ~s.on, b, 1.), .0018, .0014, .3)

# 색만 다른 손님. 번호는 원래 번호 + 13이고 모양과 주름(노멀)은 원래 손님 것을 함께 쓴다. 값은 (얼굴 그림의 머리색, 바꿀 색 표)다
VARS = {
    1: ((.19, .13, .09), {"9a9c9f": "35584b", "3d5472": "33353b", "e6e6e4": "d9d2bf", "24272c": "7d6a4d", "2b2e34": "6d5c43", "6e7378": "4b4032"}),
    2: ((.15, .11, .09), {"2a3142": "5a5d63", "e9edf2": "b4c9e2", "eef1f5": "bdd0e7", "6b2433": "1f3d5e", "c9b98f": "c3ced8", "2f6ea8": "2f7d5b"}),
    3: ((.30, .29, .28), {"8d7c62": "3d4552", "2f4a63": "e3ddcd", "d8d6cc": "5c7a4f", "c4553f": "2f3f34", "24394e": "5c7a4f", "27405a": "5c7a4f", "3a2c22": "211d1b"}),
    4: ((.22, .21, .205), {"5b5c5e": "7a6a52", "7d2f33": "c9b182", "b3a283": "47525f", "9a958a": "8f959b", "6a6459": "2f3743", "7b6a4a": "2c2c2e"}),
    5: ((.16, .11, .08), {"4d4f3d": "8a7753", "d9d3c4": "55595f", "2d4a3f": "b0552f", "23282d": "3d4a3a", "d8a13a": "e8e2d2"}),
    6: ((.30, .19, .13), {"5b5148": "36425f", "d9c9a8": "b9c2d6", "ece4d2": "a9c0da", "5d7f6a": "f2f0e8", "8a5a3c": "2c2a2b", "7a4e33": "2a2829", "26242a": "3a3436"}),
    7: ((.22, .15, .11), {"24242a": "5a4a3c", "e3dccf": "2c2c31", "b08a5e": "59616c", "3d2f25": "1d1d20"}),
    8: ((.09, .075, .07), {"4f6c8c": "e0d9c8", "c08a45": "b9ad95", "a9bdd2": "f0ebdf", "f0ede4": "f4f1ea", "34455f": "a35a4a", "a8636c": "587a6c", "6d5138": "e6dfcc", "3b3f46": "9a7148", "c9ccd0": "d6b26a", "34383f": "87613c"}),
    9: ((.20, .15, .12), {"3f3450": "2c474b", "9d8fb5": "d2a765", "f1e6dc": "dde6ea", "c4495a": "3f6fa8", "e08a4c": "d67f95", "7a5aa0": "5a8f6a", "7a3350": "3f5b41", "4a1c30": "24382a", "6f6a66": "46352b"}),
    10: ((.28, .19, .12), {"2b2d33": "2c3a5a", "2f6f78": "c65a4c", "ece7da": "2c3a5a", "ecebe6": "f0ece2"}),
    11: ((.24, .16, .11), {"a8946f": "2f3440", "efeee9": "33353a", "b8433c": "4f8a68", "1f2a44": "1f3a2e", "e9e2cf": "efe6c4", "2e3a33": "8a5f3c", "27302b": "754f31"}),
    12: ((.27, .20, .16), {"33363c": "5b4e42", "24262b": "463b32", "d6447a": "2f8fb0", "4a3f63": "f0b73a", "f0ece4": "f4f2ec", "2f7d86": "8c2f3c", "e8c14a": "e9e4d8", "efe9dc": "39424f"}),
    13: ((.42, .41, .40), {"3b4047": "7d6d57", "eef0f0": "c3d3e6", "f1f2f2": "c9d8ea", "41474f": "2b3a55", "23242a": "7b6236", "33291f": "8a8d92"}),
}

def cloth(n):
    out = n; MAP.clear()
    if n > 13: n -= 13; MAP.update(VARS[n][1])
    d = np.load(SRC + "c%02d.npz" % n); buf, part = raster(d); names = list(d["names"]); col = np.full((R, R, 3), .4, "f4"); hgt = np.zeros((R, R), "f4"); gl = np.full((R, R), .2, "f4")
    for k, name in enumerate(names):
        m = part == k
        if not m.any(): continue
        nn = buf[m][:, 3:6]; nn /= np.maximum(np.linalg.norm(nn, axis=1, keepdims=True), 1e-6); s = C(buf[m][:, :3], nn); paint(n, name, s); ao = buf[m][:, 6]; s.c *= (.56 + .44 * np.clip(ao, 0, 1) ** .8)[:, None]; col[m] = s.c; hgt[m] = s.h; gl[m] = s.g
    mask = part >= 0; hgt, _ = spread(hgt, mask, 6); col, _ = spread(col, mask, 10); gl, _ = spread(gl, mask, 10)
    # 그림 한 칸이 몇 m인지 이웃 칸의 위치 차이로 잰다
    dx = np.linalg.norm(buf[:, 1:, :3] - buf[:, :-1, :3], axis=2)[mask[:, 1:] & mask[:, :-1]]; ppm = 1 / max(np.median(dx), 1e-5); gx = (np.roll(hgt, -1, 1) - np.roll(hgt, 1, 1)) * .5 * ppm; gy = (np.roll(hgt, -1, 0) - np.roll(hgt, 1, 0)) * .5 * ppm; gx, gy = [np.clip(np.where(spread(mask, mask, 4)[1], g, 0), -1.1, 1.1) for g in (gx, gy)]; nz = 1 / np.sqrt(gx ** 2 + gy ** 2 + 1); N = np.stack([-gx * nz, -gy * nz, nz], 2) * .5 + .5
    im = np.concatenate([np.clip(col, 0, 1), np.clip(gl, 0, 1)[..., None]], 2)[::-1]; pic = Image.fromarray((im * 255 + .5).astype("u1"), "RGBA"); (pic if out == n else pic.resize((1024, 1024), Image.BOX)).save(OUT + "T_Char_Customer%02d_BC.png" % out)
    if out == n: Image.fromarray((N[::-1] * 255 + .5).astype("u1"), "RGB").resize((1024, 1024), Image.BOX).save(OUT + "T_Char_Customer%02d_N.png" % n)
    print(out, "칠한 비율", round(mask.mean(), 2), "px/m", round(ppm), names)

# ---------------- 얼굴 ----------------
FACES = {1: ("m", 1, dict(brow=.55, tone=(1.0, .97, .93), hair=(.10, .09, .09), age=0)), 2: ("m", 2, dict(brow=.75, tone=(1.0, .965, .92), hair=(.09, .085, .085), age=.1, beard=.10)), 3: ("m", 4, dict(brow=.65, tone=(.98, .93, .87), hair=(.16, .15, .15), age=.55, beard=.22, calm=.6)),
         4: ("m", 5, dict(brow=-.45, tone=(.97, .92, .86), hair=(.55, .54, .53), age=1.)), 5: ("m", 3, dict(brow=.2, tone=(.94, .87, .79), hair=(.09, .085, .08), age=.25, beard=.25)), 6: ("f", 1, dict(brow=.45, tone=(1.02, .985, .96), hair=(.17, .12, .10), age=0, blush=.30, lip=("c4595f", .40))), 7: ("f", 4, dict(brow=.45, tone=(1.0, .975, .94), hair=(.10, .085, .08), age=.05, blush=.12, lip=("b8525a", .75))),
         8: ("f", 2, dict(brow=.55, tone=(1.0, .96, .92), hair=(.16, .11, .09), age=.45, blush=.12, lip=("bd6d6e", .7))), 9: ("f", 3, dict(brow=-.05, tone=(.98, .93, .87), hair=(.42, .40, .39), age=1., calm=.7, lip=("a5686a", .3))), 10: ("f", 5, dict(brow=.10, tone=(.99, .95, .90), hair=(.12, .09, .08), age=0, calm=.5, lip=("c07a72", .9))),
         11: ("m", 1, dict(brow=.65, tone=(.99, .95, .89), hair=(.13, .10, .085), age=0)), 12: ("f", 4, dict(brow=.35, tone=(.98, .93, .87), hair=(.13, .10, .09), age=.75, calm=.4, blush=.15, lip=("b85c5e", .7))), 13: ("m", 2, dict(brow=.45, tone=(.98, .935, .88), hair=(.24, .23, .225), age=.8, beard=.14))}
FACES.update({b + 13: (FACES[b][0], FACES[b][1], dict(FACES[b][2], hair=VARS[b][0])) for b in VARS})
EYES = {('m', 1): ((0.4057, 0.4094), (0.5955, 0.4094)), ('m', 2): ((0.4057, 0.4048), (0.5955, 0.4048)), ('m', 3): ((0.4068, 0.4186), (0.5978, 0.4163)), ('m', 4): ((0.4080, 0.4025), (0.6001, 0.4094)), ('m', 5): ((0.4091, 0.4186), (0.5932, 0.4186)), ('f', 1): ((0.4057, 0.4094), (0.5932, 0.4094)), ('f', 2): ((0.4103, 0.4094), (0.5943, 0.4071)), ('f', 3): ((0.4057, 0.4117), (0.5966, 0.4117)), ('f', 4): ((0.4045, 0.4094), (0.5955, 0.4094)), ('f', 5): ((0.4068, 0.4117), (0.5932, 0.4094))}  # 얼굴 그림마다 눈동자 가운데 자리
LIGHT = 1.11  # 가게 안에서 역광으로 서도 얼굴이 어둡지 않게 올린다. 유니티 살 재질의 색에도 같은 값을 곱했다
def face(n):
    s, k, o = FACES[n]; im = np.asarray(Image.open(FACE + f"npc_hmn_face_01{s}_0{k}_01_c.tif").convert("RGB"), "f4") / 255; H, W = im.shape[:2]; V, U = np.meshgrid((np.arange(H) + .5) / H, (np.arange(W) + .5) / W, indexing="ij"); lum = im.mean(2)
    blur = np.asarray(Image.fromarray((im * 255).astype("u1")).filter(ImageFilter.GaussianBlur(26)), "f4") / 255
    if o.get("calm"): m = sm(.52, .30, np.hypot((U - .5) * 1.4, V - .52)) * o["calm"] * .5 * (1 - sm(.05, .02, np.hypot((np.abs(U - .5) - .095), (V - .41)))) * (1 - near(V, .60, .03) * near(U, .5, .05)) * (1 - near(V, .74, .045) * near(U, .5, .09)); im += (blur - im) * m[..., None]  # 붉은 기와 얼룩을 누른다
    im *= np.array(o["tone"], "f4") * LIGHT; hot = np.clip(im[..., 0] - im[..., 1] - .22, 0, 1); im[..., 0] -= hot * .5
    for c in EYES[s, k]:  # 눈동자는 모두 짙은 갈색이다
        lum = im.mean(2); r = np.hypot((U - c[0]) / .0145, (V - c[1]) / .029); d = sm(1.12, .88, r) * sm(.80, .62, lum); im += (np.array([.36, .22, .14]) * (.45 + lum[..., None] * 1.2) - im) * (d * (.8 if (s, k) not in (('m', 5), ('f', 1), ('f', 5)) else .25))[..., None]
        m = near(U, c[0], .036) * near(V, c[1], .06) * sm(1.0, 1.25, r); g = im.mean(2, keepdims=True); im += (g * np.array([1.10, 1.0, .93]) - im) * (m * .55 * (im[..., 2] > im[..., 1] - .03))[..., None]  # 눈가의 보랏빛을 살색으로 돌린다
    b = (np.abs(V - .325) < .085) * sm(.16, .13, np.abs(np.abs(U - .5) - .095) * 1.6) * (np.abs(U - .5) > .02); loc = np.asarray(Image.fromarray((np.clip(im, 0, 1) * 255).astype("u1")).filter(ImageFilter.GaussianBlur(40)), "f4").mean(2) / 255; dk = np.clip((loc - im.mean(2) - .015) * 7, 0, 1) * b; q = o["brow"]
    if q > 0: im += (np.array(o["hair"]) * 1.4 - im) * (dk * q)[..., None]
    else: im += (np.array([.62, .59, .56]) - im) * (dk * -q)[..., None]
    if o.get("beard"):
        x = np.abs(U - .5); m = sm(.56, .84, V + x * .5) * sm(.36, .14, x) * (1 - near(V, .742, .03) * near(U, .5, .07)); m = np.maximum(m, near(V, .675, .022) * sm(.10, .03, x) * .8); im *= (1 - o["beard"] * m * (.6 + .8 * rng.random((H, W))))[..., None]
    a = o["age"]
    if a:  # 이마, 팔자, 눈꼬리, 눈 밑의 주름과 검버섯
        x = np.abs(U - .5); q = np.stack([U * 2, V, U * 0], 2); wob = (noise(q, 9, 4) - .5) * .030; br = sm(.25, .65, noise(q, 11, 6)); ln = sum(np.exp(-((V - z - wob) / .0055) ** 2) for z in (.170, .208, .243)) * sm(.17, .07, x) * .42 * br
        nx = .060 + .30 * np.clip(V - .60, 0, 1) ** .9 - .5 * np.clip(V - .69, 0, 1); ln += np.exp(-((x - nx) / .010) ** 2) * sm(.585, .65, V) * sm(.775, .70, V) * .75; ln += sum(np.exp(-((V - .418 - (x - .135) * t - wob * .4) / .0045) ** 2) for t in (-.45, .05, .55)) * sm(.130, .145, x) * sm(.180, .150, x) * .38; ln += np.exp(-((V - .470 + 5 * (x - .095) ** 2) / .009) ** 2) * sm(.045, .02, np.abs(x - .095)) * .6; ln = np.clip(ln, 0, 1); im *= (1 - a * .22 * ln)[..., None] * np.array([1, .98, .96]) ** (a * ln)[..., None]
        if a > .8:
            g = np.random.default_rng(n if n < 14 else n - 13)
            for _ in range(16): u, v, r = g.uniform(.2, .8), g.uniform(.12, .92), g.uniform(.003, .007); im *= (1 - .11 * np.exp(-(((U - u) / r) ** 2 + ((V - v) / r / 1.7) ** 2)))[..., None] * np.array([1, 1, 1])
    if o.get("blush"): m = near(np.abs(U - .5), .125, .045) * near(V, .56, .07); im += (np.array([.90, .52, .48]) - im) * (m * o["blush"])[..., None]
    if o.get("lip"): m = np.clip((im[..., 0] - im[..., 1]) * 6 - .55, 0, 1) * near(V, .742, .04) * near(U, .5, .075); m = np.maximum(m, near(V, .742, .024) * sm(.066, .052, np.abs(U - .5) + np.abs(V - .742) * .6) * .75); im += (rgb(o["lip"][0]) * (.45 + im.mean(2, keepdims=True) * .95) - im) * (m * o["lip"][1])[..., None]
    # 머리카락 아래 두피
    sc = np.maximum(sm(.10, .03, V), sm(.24, .30, np.abs(U - .5)) * sm(.50, .30, V) * .9); sc = np.maximum(sc, sm(.345, .37, np.abs(U - .5)) * sm(.95, .80, V) * .95)
    if n in (4, 17): sc *= .55
    if n in (8, 21): sc = np.maximum(sc, sm(.185, .12, V + .25 * np.abs(U - .5)) * .8)
    im += (np.array(o["hair"]) * 1.3 - im) * (sc * (.80 + .2 * rng.random((H, W))))[..., None]; Image.fromarray((np.clip(im, 0, 1) * 255 + .5).astype("u1")).save(OUT + "T_Char_Customer%02d_Face_BC.png" % n)
for n in ONLY:  # 끝에 face를 붙이면 얼굴만 그린다
    if "face" not in sys.argv: cloth(n)
    face(n)
