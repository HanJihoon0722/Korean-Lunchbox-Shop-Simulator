# 설거지 알바의 소리(문지르기, 반짝, 빨려 들어감, 롤러, 물방울, 형광등, 달그락 등)를 직접 합성해 wav로 쓰는 스크립트
import wave, sys
import numpy as np
SR = 44100; OUT = sys.argv[1] if len(sys.argv) > 1 else "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/Assets/06. Audio/SFX/"; R = np.random.default_rng(7)
T = lambda s: np.arange(int(SR * s)) / SR
def band(x, lo, hi, soft=.15):  # 주파수 대역만 남긴다. 처음과 끝이 이어진다
    f = np.fft.rfftfreq(len(x), 1 / SR) + 1e-3; g = 1 / (1 + (lo / f) ** (2 / soft * .5)) / (1 + (f / hi) ** (2 / soft * .5)); return np.fft.irfft(np.fft.rfft(x) * g, len(x))
noise = lambda s: R.standard_normal(int(SR * s))
def ring(s, modes, hit=.0015):  # 두드린 그릇. (주파수, 세기, 사라지는 시간)
    t = T(s); return sum(a * np.sin(2 * np.pi * f * t + R.uniform(0, 6)) * np.exp(-t / d) for f, a, d in modes) * np.minimum(1, t / hit)
def china(s=.5, p=1, d=1): return ring(s, [(2150 * p, 1, .07 * d), (3480 * p, .7, .05 * d), (5230 * p, .45, .035 * d), (7100 * p, .25, .02 * d), (980 * p, .35, .03 * d)]) + np.r_[noise(.006) * .5, np.zeros(int(SR * s) - int(SR * .006))]
def add(a, b, at, k=1): i = int(at * SR); n = min(len(b), len(a) - i); a[i:i + n] += b[:n] * k
def room(x, wet=.2, s=.7):  # 타일 방의 울림
    t = T(s); h = band(R.standard_normal(len(t)), 300, 5000) * np.exp(-t / (s * .22)); h /= np.sqrt((h ** 2).sum()); n = len(x) + len(h); y = np.fft.irfft(np.fft.rfft(x, n) * np.fft.rfft(h, n), n)[:n]; y[:len(x)] += x / max(wet, 1e-3) * 1; return y * wet
def save(name, x, peak=.8, fade=.01):
    x = np.asarray(x, float); x = x / np.abs(x).max() * peak; n = int(SR * fade)
    if n: x[:int(SR * .001)] *= np.linspace(0, 1, int(SR * .001)); x[-n:] *= np.linspace(1, 0, n)
    with wave.open(OUT + name + ".wav", "wb") as w: w.setnchannels(1); w.setsampwidth(2); w.setframerate(SR); w.writeframes((x * 32767).astype("<i2").tobytes())
    print(name, round(len(x) / SR, 2), "초, 평균 세기", round(float(np.sqrt((x ** 2).mean())), 3))
# 스펀지로 문지르기: 왕복하는 거친 소리와 거품
s = 2.4; t = T(s); sw = np.abs(np.sin(2 * np.pi * 2.5 * t)); x = band(noise(s), 900, 4200) * (.25 + .75 * sw ** 1.5) + band(noise(s), 250, 900) * .5 * sw
for _ in range(70): add(x, np.sin(2 * np.pi * R.uniform(900, 2600) * T(.012)) * np.hanning(len(T(.012))), R.uniform(0, s - .02), R.uniform(.05, .3))
save("SFX_Dish_Scrub_Loop", x, .6, 0)
# 깨끗: 반짝이는 높은 종소리 넷이 올라가고 빛줄기가 스친다
x = np.zeros(int(SR * 1.5)); t = T(.38); sw = band(noise(.38), 2500, 9000) * np.sin(np.pi * t / .38) ** 2; add(x, sw, 0, .5)
for i, f in enumerate((1568, 2093, 2637, 3136, 4186)): add(x, ring(1.1, [(f, 1, .28), (f * 2.01, .35, .16), (f * 3.02, .12, .08)], .003), .05 + i * .055, .7 - i * .05)
save("SFX_Dish_Clean", room(x, .18), .7, .1)
# 쏘옥: 바람이 빨려 들며 음이 올라가고 뽁 닫힌다
t = T(.42); f = 260 + 1100 * (t / .42) ** 2.2; x = np.zeros(int(SR * .75)); env = np.minimum(1, t / .05) * np.minimum(1, (.42 - t) / .03); add(x, np.sin(2 * np.pi * np.cumsum(f) / SR) * env * .5 + band(noise(.42), 500, 5000) * env * (.3 + t / .42) * .6, 0)
p = T(.11); add(x, np.sin(2 * np.pi * np.cumsum(620 * np.exp(-p / .03) + 130) / SR) * np.exp(-p / .035), .42, 1.3); save("SFX_Dish_Suck", x, .75)
# 거절: 짧은 부저 두 번
x = np.zeros(int(SR * .42))
for k in (0, .18): t = T(.13); add(x, band(np.sign(np.sin(2 * np.pi * 185 * t)) + .5 * np.sign(np.sin(2 * np.pi * 247 * t)), 120, 2600) * np.minimum(1, np.minimum(t / .004, (.13 - t) / .01)), k)
save("SFX_Dish_Reject", x, .5)
# 접시가 롤러를 타고 나온다
x = np.zeros(int(SR * .95)); add(x, band(noise(.55), 120, 900) * np.hanning(int(SR * .55)), 0, .5)
for i in range(8): add(x, ring(.07, [(420 + R.uniform(-60, 60), 1, .012), (1300, .5, .008)]), .04 + i * .06, .5)
add(x, china(.4, .92), .54, .8); save("SFX_Dish_Feed", x, .6)
for i, q in enumerate((1, 1.09)): save("SFX_Dish_Take_%d" % (i + 1), china(.35, q, .8), .5)
# 달그락: 등 뒤에서 그릇 더미가 살짝 흔들린다
for k in range(3):
    x = np.zeros(int(SR * 1.3)); at = .02
    for i in range(R.integers(5, 9)): add(x, china(.3, R.uniform(.7, 1.15), R.uniform(.5, 1.1)), at, R.uniform(.25, 1) * (1 - at * .6)); at += R.uniform(.05, .2)
    save("SFX_Kitchen_Rattle_%d" % (k + 1), room(x, .3, 1.1), .7, .15)
# 물방울: 36초에 세 번, 간격이 고르지 않게
x = np.zeros(int(SR * 36))
for at in (4, 15.5, 29.5):
    t = T(.12); f = R.uniform(900, 1300); add(x, np.sin(2 * np.pi * np.cumsum(f * (1 + .7 * t / .12)) / SR) * np.exp(-t / .022) * np.minimum(1, t / .002), at, R.uniform(.6, 1)); add(x, band(noise(.03), 1500, 7000) * np.exp(-T(.03) / .006), at - .008, .3)
save("SFX_Kitchen_Drip_Loop", room(x, .35, 1.2)[:int(SR * 36)], .6, .05)
# 낡은 방의 웅웅거림: 형광등 안정기와 먼 환풍기
s = 8; t = T(s); x = band(noise(s), 40, 180) * .8 + band(noise(s), 200, 700) * .12 * (1 + .5 * np.sin(2 * np.pi * t / 4)) + .22 * np.sin(2 * np.pi * 120 * t) + .1 * np.sin(2 * np.pi * 240 * t) + .03 * np.sign(np.sin(2 * np.pi * 120 * t)); save("SFX_Kitchen_Room_Loop", x, .5, 0)
# 형광등 깜빡임: 틱틱거리는 지직 소리
x = np.zeros(int(SR * .7)); at = .0
while at < .5: d = R.uniform(.02, .06); t = T(d); add(x, (np.sign(np.sin(2 * np.pi * 120 * t)) * .5 + band(noise(d), 2000, 8000)[:len(t)]) * np.hanning(len(t)), at, R.uniform(.4, 1)); add(x, ring(.03, [(3600, 1, .004)]), at, .8); at += R.uniform(.05, .13)
save("SFX_Kitchen_Flicker", x, .4)
# 문밖을 천천히 지나가는 발소리. 문에 막혀 먹먹하다
x = np.zeros(int(SR * 3.3))
for i in range(6): t = T(.2); b = np.sin(2 * np.pi * np.cumsum(95 * np.exp(-t / .05) + 45) / SR) * np.exp(-t / .05) + band(noise(.2), 200, 900) * np.exp(-t / .04) * .3; k = .1 + i * .52 + R.uniform(-.02, .02); add(x, b, k, 1 - abs(i - 2.5) * .15); add(x, band(noise(.16), 300, 1100) * np.hanning(len(T(.16))), k + .14, .1)
save("SFX_Kitchen_Steps", room(x, .3, .9), .6, .2)
