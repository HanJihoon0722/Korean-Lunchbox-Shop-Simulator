# 배달 기사 옷, 헬멧, 스쿠터, 음식 통의 색과 무늬 그림을 만드는 스크립트. 인자로 VARCO 스쿠터 기본색 그림을 받는다
import sys, os
import numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", ".."))
CH = os.path.join(ROOT, "Assets", "05. Art", "Models", "Characters"); VE = os.path.join(ROOT, "Assets", "05. Art", "Models", "Vehicles")
JUA = os.path.join(ROOT, "Assets", "08. Fonts", "BMJUA_ttf.ttf")
if not os.path.exists(JUA):
    JUA = next(os.path.join(d, f) for d, _, fs in os.walk(os.path.join(ROOT, "Assets", "08. Fonts")) for f in fs if "JUA" in f.upper() and f.lower().endswith((".ttf", ".otf")))
RNG = np.random.default_rng(7)
MINT, WHITE, NAVY, RED, BLACK = (52, 190, 176), (236, 238, 236), (30, 44, 78), (206, 48, 44), (32, 33, 36)
FOUR = [(214, 58, 50), (242, 186, 48), (76, 168, 92), (92, 176, 224)]
REFLECT = (206, 210, 204)

def noise(n, step, amp):
    a = RNG.normal(0, 1, (max(2, n // step), max(2, n // step)))
    im = Image.fromarray(((a - a.min()) / (a.max() - a.min()) * 255).astype(np.uint8)).resize((n, n), Image.BICUBIC)
    return (np.asarray(im, float) / 255 - 0.5) * amp

def font(size): return ImageFont.truetype(JUA, size)
def text(d, xy, s, size, fill): d.text(xy, s, font=font(size), fill=fill, anchor="mm")

# ---------------- 옷 (1m가 800px, 위 절반이 앞, 아래 절반이 뒤) ----------------
def P(x, z, back=False): return (512 + (-x if back else x) * 800, (1024 if back else 512) - (z - 0.93) * 800)
def rect(d, x0, x1, z0, z1, fill, back=False):
    a, b = P(x0, z0, back), P(x1, z1, back)
    d.rectangle([min(a[0], b[0]), min(a[1], b[1]), max(a[0], b[0]), max(a[1], b[1])], fill=fill)

def cloth(name, base, sleeve=None, shoulder=None, hem=BLACK, collar=None, stripe=None, four=False, logo=None, logo_color=WHITE, vest=False, quilt=False, narrow=False):
    im = Image.new("RGB", (1024, 1024), base); d = ImageDraw.Draw(im)
    hi = Image.new("L", (1024, 1024), 128); h = ImageDraw.Draw(hi)
    dark = tuple(int(c * 0.62) for c in base)
    for back in (False, True):
        if sleeve:
            for s in (-1, 1): rect(d, s * 0.20, s * 0.66, 0.93, 1.56, sleeve, back)
        if shoulder:
            y = P(0, 1.42, back)[1]; d.rectangle([0, y - 104, 1024, y], fill=shoulder)
            h.line([0, y, 1024, y], fill=70, width=4); d.line([0, y, 1024, y], fill=dark, width=3)
        if quilt:
            for z in np.arange(1.02, 1.54, 0.062):
                y = P(0, z, back)[1]; h.rectangle([0, y - 4, 1024, y + 4], fill=60); d.line([0, y, 1024, y], fill=dark, width=2)
        # 소매 이음선과 소매 끝
        for s in (-1, 1):
            a = P(s * 0.205, 1.2, back)[0]; top = 0 if not back else 512
            h.line([a, top, a, top + 512], fill=70, width=4); d.line([a, top, a, top + 512], fill=dark, width=2)
            if not vest: rect(d, s * 0.563, s * 0.66, 0.93, 1.56, hem, back); rect(h, s * 0.558, s * 0.563, 0.93, 1.56, 60, back)
        rect(d, -0.3, 0.3, 0.93, 1.005, hem, back); rect(h, -0.3, 0.3, 1.003, 1.009, 60, back)
        # 반사 띠
        if stripe:
            for z in ((1.115, 1.150), (1.235, 1.270)) if vest else ((1.120, 1.152),):
                rect(d, -0.21, 0.21, z[0] - 0.012, z[1] + 0.012, stripe, back); rect(d, -0.21, 0.21, z[0], z[1], REFLECT, back)
                rect(h, -0.21, 0.21, z[0] - 0.012, z[1] + 0.012, 165, back)
        if not vest and stripe:
            for s in (-1, 1): rect(d, s * 0.40, s * 0.452, 0.93, 1.56, stripe, back); rect(d, s * 0.410, s * 0.442, 0.93, 1.56, REFLECT, back)
        if four:
            for i, c in enumerate(FOUR): rect(d, -0.205, 0.205, 1.365 - i * 0.013, 1.378 - i * 0.013, c, back)
    # 앞: 지퍼, 주머니, 가슴 표시
    x = P(0, 1)[0]
    d.rectangle([x - 9, 0, x + 9, 512], fill=dark); d.rectangle([x - 3, 0, x + 3, 512], fill=(150, 152, 156)); h.rectangle([x - 11, 0, x + 11, 512], fill=185); h.rectangle([x - 4, 0, x + 4, 512], fill=90)
    for s in (-1, 1):
        a, b = P(s * 0.075, 1.09), P(s * 0.155, 1.035)
        d.line([a, b], fill=dark, width=6); h.line([a, b], fill=40, width=8)
    if logo:
        # 여성 몸(narrow)은 가슴 바깥쪽이 옆으로 꺾여 글자가 늘어난다. 지퍼 가까운 평평한 자리에 짧게 쓴다
        if narrow:
            chest = logo.split(" ")
            for i, r in enumerate(chest): text(d, P(0.066, 1.325 + ((len(chest) - 1) / 2 - i) * 0.03), r, 21 if len(chest) > 1 else 19, logo_color)
        else: text(d, P(0.115, 1.325), logo, 21, logo_color)
        rows = logo.split(" ") if len(logo) > 5 else [logo]
        for i, r in enumerate(rows): text(d, P(0, (1.43 if vest else 1.27 if four else 1.33) - i * 0.075, True), r, 62, logo_color)
    c = collar or hem
    d.rectangle([0, 0, 1024, 7], fill=c); d.rectangle([0, 512, 1024, 519], fill=c)
    a = np.asarray(im, float)
    fold = noise(1024, 46, 26) + noise(1024, 14, 9); weave = noise(1024, 1, 10)
    a = a * (1 + (fold + weave)[..., None] / 255)
    # 겨드랑이와 옆구리는 조금 어둡다
    xs = np.abs((np.arange(1024) - 512) / 800); a *= (1 - 0.16 * np.exp(-((xs - 0.21) / 0.03) ** 2))[None, :, None]
    Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).save(os.path.join(CH, "T_Char_Rider%s_BC.png" % name))
    return hi, fold

def normal(hi, fold, path, k=1.6):
    z = np.asarray(hi.filter(ImageFilter.GaussianBlur(1.2)), float) / 255 * 5 + fold / 255 * 16 + noise(1024, 1, 0.35)
    gy, gx = np.gradient(z); n = np.dstack([-gx * k, gy * k, np.ones_like(z)]); n /= np.linalg.norm(n, axis=2, keepdims=True)
    Image.fromarray(((n * 0.5 + 0.5) * 255).astype(np.uint8)).save(path)

# ---------------- 헬멧 (가로가 방위각, 가운데가 앞) ----------------
def helmet(name, base, stripe=None, side=None, logo=None, four=False):
    im = Image.new("RGB", (1024, 512), base); d = ImageDraw.Draw(im); col = lambda deg: (deg / 360 + 0.5) * 1024; row = lambda el: (0.5 - el / 180) * 512
    if stripe:
        for c in (0, 180, -180): d.rectangle([col(c) - 34, 0, col(c) + 34, 512], fill=stripe)
    if side:
        for s in (-1, 1): d.polygon([(col(s * 70), row(-4)), (col(s * 128), row(20)), (col(s * 176), row(2)), (col(s * 176), row(-14)), (col(s * 126), row(-2)), (col(s * 72), row(-18))], fill=side)
    if four:
        for i, c in enumerate(FOUR):
            for s in (-1, 1): d.polygon([(col(s * 80), row(32 - i * 5)), (col(s * 178), row(16 - i * 5)), (col(s * 178), row(11 - i * 5)), (col(s * 80), row(27 - i * 5))], fill=c)
    if logo:
        g = "white" if sum(base) < 420 else NAVY
        text(d, (col(0), row(38)), logo, 26, g if not stripe else ("white" if sum(stripe) < 420 else NAVY))
    a = np.asarray(im, float); a *= (1 + noise(1024, 60, 14)[:512, :, None] / 255)
    r = RNG.random((512, 1024)) > 0.9994; a[r] *= 0.8
    Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).save(os.path.join(CH, "T_Char_RiderHelmet%s_BC.png" % name))

# ---------------- 스쿠터 색 ----------------
def scooters(src):
    im = Image.open(src).convert("RGB").resize((1024, 1024), Image.LANCZOS); a = np.asarray(im, float) / 255
    mx, mn = a.max(2), a.min(2); sat = (mx - mn) / np.maximum(mx, 1e-4)
    green = (a[..., 1] > a[..., 0] * 1.12) & (a[..., 2] > a[..., 0] * 1.02) & (mx > 0.12)
    mask = np.clip((sat - 0.14) / 0.16, 0, 1) * green
    mask = np.asarray(Image.fromarray((mask * 255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(0.8)), float)[..., None] / 255
    lum = mx / np.median(mx[(sat > 0.3) & green])
    print("칠한 곳", mask.mean())
    for n, c in {"Mint": MINT, "White": WHITE, "Navy": NAVY, "Red": RED, "Black": (44, 45, 48), "Cream": (224, 204, 164)}.items():
        paint = np.clip(lum * 0.9, 0.2, 1.08)[..., None] * np.array(c) / 255
        Image.fromarray((np.clip(a * (1 - mask) + paint * mask, 0, 1) * 255).astype(np.uint8)).save(os.path.join(VE, "T_Veh_Scooter%s_BC.png" % n))

# ---------------- 음식 통 (칸 512px가 0.5m: 왼쪽 아래 왼옆, 오른쪽 아래 오른옆, 왼쪽 위 뒤, 오른쪽 위 뚜껑) ----------------
def box(name, base, ink, words, four=False, band=None):
    im = Image.new("RGB", (1024, 1024), base); d = ImageDraw.Draw(im)
    for cx, cy, lid in ((0, 512, False), (512, 512, False), (0, 0, False), (512, 0, True)):
        mx, my = cx + 256, cy + 256
        if band and not lid: d.rectangle([cx, cy + 366, cx + 511, cy + 406], fill=band)
        if four and not lid:
            for i, c in enumerate(FOUR): d.rectangle([cx, cy + 352 + i * 11, cx + 511, cy + 362 + i * 11], fill=c)
        if not lid:
            d.rectangle([cx + 24, cy + 424, cx + 487, cy + 440], fill=REFLECT)
            for i, w in enumerate(words): text(d, (mx, cy + (250 if len(words) == 1 else 172 + i * 102)), w, 104 if len(w) < 5 else 92, ink)
        else:
            text(d, (mx, my), "".join(words), 66, ink)
            d.rounded_rectangle([cx + 40, cy + 40, cx + 471, cy + 471], 26, outline=tuple(int(c * 0.82) for c in base), width=5)
    a = np.asarray(im, float); a *= (1 + (noise(1024, 90, 20) + noise(1024, 2, 5))[..., None] / 255)
    for _ in range(46):  # 잔 흠집
        x, y = RNG.integers(0, 1000, 2); l = int(RNG.integers(6, 26)); a[y, x:x + l] = a[y, x:x + l] * 0.86
    Image.fromarray(np.clip(a, 0, 255).astype(np.uint8)).save(os.path.join(VE, "T_Veh_ScooterBox%s_BC.png" % name))

def screen():
    im = Image.new("RGB", (128, 256), (238, 240, 236)); d = ImageDraw.Draw(im)
    for y in range(20, 200, 44): d.line([0, y, 128, y + 18], fill=(255, 255, 255), width=9)
    d.line([30, 0, 44, 200], fill=(255, 255, 255), width=12); d.line([92, 180, 92, 120, 38, 100, 34, 30], fill=(60, 130, 230), width=8); d.ellipse([84, 172, 102, 190], fill=RED)
    d.rectangle([0, 200, 128, 256], fill=(48, 170, 158)); text(d, (64, 228), "배달 중", 26, "white")
    im.save(os.path.join(VE, "T_Veh_ScooterPhone_BC.png"))

if __name__ == "__main__":
    hi, fold = cloth("JacketMint", MINT, sleeve=(40, 160, 150), stripe=(28, 60, 58), logo="배달의 가족", hem=(28, 60, 58))
    normal(hi, fold, os.path.join(CH, "T_Char_RiderCloth_N.png"))
    cloth("JacketWhite", (228, 231, 228), sleeve=MINT, shoulder=MINT, stripe=(120, 126, 126), logo="배달의 가족", logo_color=(30, 140, 130), hem=(70, 76, 78), narrow=True)
    cloth("JacketNavy", NAVY, sleeve=(24, 34, 60), four=True, stripe=(18, 24, 42), logo="루팡이츠", hem=(18, 22, 34))
    cloth("JacketGray", (118, 122, 128), sleeve=(92, 96, 102), shoulder=RED, stripe=(60, 62, 66), logo="루팡이츠", hem=(52, 54, 58), narrow=True)
    cloth("JacketOlive", (92, 98, 66), sleeve=(82, 88, 60), quilt=True, hem=(46, 48, 38))
    cloth("JacketBeige", (196, 172, 134), sleeve=(112, 80, 58), shoulder=(112, 80, 58), hem=(74, 56, 44))
    cloth("VestMint", MINT, stripe=(226, 226, 70), logo="배달의 가족", hem=(28, 60, 58), vest=True)
    cloth("VestRed", RED, stripe=(226, 226, 70), logo="루팡이츠", hem=(90, 24, 24), vest=True)
    helmet("Mint", MINT, stripe=WHITE, logo="배달의 가족"); helmet("White", (232, 233, 230)); helmet("WhiteMint", (232, 233, 230), side=MINT, logo="배달의 가족")
    helmet("Navy", NAVY, four=True, logo="루팡이츠"); helmet("WhiteRed", (232, 233, 230), side=RED, logo="루팡이츠"); helmet("Red", RED, stripe=BLACK)
    helmet("Orange", (226, 122, 38), side=BLACK); helmet("Yellow", (232, 188, 52), stripe=(70, 52, 40))
    box("Mint", MINT, "white", ["배달의", "가족"]); box("White", (230, 232, 228), (30, 150, 140), ["배달의", "가족"], band=MINT)
    box("Navy", NAVY, "white", ["루팡이츠"], four=True); box("WhiteRed", (232, 232, 230), RED, ["루팡이츠"], four=True)
    box("Black", (40, 41, 44), (240, 196, 60), ["신속", "배달"]); box("Cream", (220, 200, 160), (96, 66, 46), ["동네", "배달"], band=(150, 84, 58))
    screen()
    if len(sys.argv) > 1: scooters(sys.argv[1])
