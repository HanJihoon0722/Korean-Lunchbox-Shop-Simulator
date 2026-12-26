# 효과음을 합성해 Assets/06. Audio/SFX에 WAV로 쓰는 스크립트 (numpy가 든 Blender 파이썬으로 실행한다)
import os
import wave
import numpy as np

SR = 44100
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "Assets", "06. Audio", "SFX")
rng = np.random.default_rng(7)


def noise(seconds):
    return rng.standard_normal(int(SR * seconds))


# 주파수 영역에서 lo~hi만 남긴다. 처음과 끝이 이어지는(순환) 필터라 반복 소리에 이음매가 없다.
def band(x, lo, hi, soft=0.25):
    f = np.fft.rfftfreq(len(x), 1 / SR) + 1e-6
    gain = 1 / (1 + (lo / f) ** (2 / soft)) / (1 + (f / hi) ** (2 / soft))
    return np.fft.irfft(np.fft.rfft(x) * gain, len(x))


def unit(x):
    return x / np.max(np.abs(x))


def times(seconds):
    return np.arange(int(SR * seconds)) / SR


# 천천히 흔들리는 크기 (순환).
def sway(n, rate, depth):
    return 1 + depth * unit(band(rng.standard_normal(n), 0.05, rate, 0.5))


# 짧은 알갱이(기름 튀는 소리, 쌀알)를 순환하도록 흩뿌린다.
def grains(n, per_second, lo, hi, decay, power=3.0):
    out = np.zeros(n)
    for _ in range(int(per_second * n / SR)):
        length = int(SR * decay * rng.uniform(3, 7))
        t = np.arange(length) / SR
        g = np.sin(2 * np.pi * rng.uniform(lo, hi) * t + rng.uniform(0, 6)) * np.exp(-t / (decay * rng.uniform(0.5, 1.5)))
        g += 0.6 * rng.standard_normal(length) * np.exp(-t / (decay * 0.5))
        at = (rng.integers(n) + np.arange(length)) % n
        out[at] += g * rng.random() ** power
    return out


def save(name, x, peak=0.7, fade=0.004):
    x = unit(x) * peak
    if fade:
        k = int(SR * fade)
        x[:k] *= np.linspace(0, 1, k)
        x[-k * 4:] *= np.linspace(1, 0, k * 4)
    with wave.open(os.path.join(OUT, name + ".wav"), "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(SR)
        w.writeframes((np.clip(x, -1, 1) * 32767).astype("<i2").tobytes())


def loop(name, x, peak=0.6):
    save(name, x, peak, 0)


# 두드리는 소리: 낮은 울림과 짧은 잡음.
def knock(seconds, tone, ring, noise_lo, noise_hi, snap):
    t = times(seconds)
    return np.sin(2 * np.pi * tone * t) * np.exp(-t / ring) + unit(band(noise(seconds), noise_lo, noise_hi)) * np.exp(-t / snap)


# 부스럭거리는 비닐: 잘게 끊어진 높은 잡음.
def rustle(seconds, density, lo, hi):
    n = int(SR * seconds)
    env = np.zeros(n)
    for _ in range(int(density * seconds)):
        at = int(rng.beta(1.6, 2.2) * n * 0.9)
        length = min(n - at, int(SR * rng.uniform(0.004, 0.03)))
        env[at:at + length] += rng.random() ** 2 * np.exp(-np.arange(length) / (length * 0.3))
    return band(noise(seconds), lo, hi) * env


def tone(freqs, seconds, decay):
    t = times(seconds)
    return sum(a * np.sin(2 * np.pi * f * t) for f, a in freqs) * np.exp(-t / decay) * np.minimum(1, t / 0.003)


def sequence(parts, seconds):
    out = np.zeros(int(SR * seconds))
    for at, x in parts:
        i = int(at * SR)
        out[i:i + len(x)] += x[:len(out) - i]
    return out


def main():
    # 튀김: 고르게 끓는 소리 위에 크고 작은 기름 튀는 소리.
    n = SR * 8
    loop("SFX_Fry_Loop", unit(band(noise(8), 1800, 9000)) * 0.35 * sway(n, 3, 0.25) + unit(band(noise(8), 250, 900)) * 0.12 * sway(n, 5, 0.4)
         + unit(grains(n, 420, 1500, 7000, 0.0015)) * 0.8 + unit(grains(n, 45, 500, 1800, 0.006)) * 0.5)
    t = times(1.1)
    save("SFX_Fry_Lower", band(noise(1.1), 900, 9000) * np.minimum(1, t / 0.25) * np.exp(-np.maximum(0, t - 0.25) / 0.3) + 0.4 * grains(len(t), 250, 600, 4000, 0.003) * np.exp(-t / 0.6), 0.6)
    t = times(0.9)
    save("SFX_Fry_Raise", band(noise(0.9), 700, 5000) * np.exp(-t / 0.18) + 0.9 * grains(len(t), 40, 500, 1500, 0.012) * np.exp(-t / 0.5), 0.5)
    bell = [(1568, 1), (3136, 0.35), (4710, 0.12)]
    save("SFX_Fry_Ready", sequence([(0, tone(bell, 0.5, 0.13)), (0.16, tone([(f * 1.335, a) for f, a in bell], 0.9, 0.24))], 1.1), 0.55)

    # 기름 붓기: 꿀렁이는 낮은 물소리.
    n = SR * 5
    loop("SFX_Oil_Pour_Loop", unit(band(noise(5), 180, 900)) * 0.4 * sway(n, 6, 0.6) + unit(grains(n, 38, 220, 620, 0.02, 1.5)) * 0.8 + unit(band(noise(5), 1200, 3500)) * 0.07)

    # 슬라이서: 모터 배음과 톱니 떨림.
    n = SR * 4
    t = times(4)
    motor = sum(np.sin(2 * np.pi * 95 * k * t + k) / k ** 1.1 for k in range(1, 14)) * (1 + 0.25 * np.sin(2 * np.pi * 23.75 * t))
    loop("SFX_Slicer_Loop", unit(band(motor, 80, 2200)) * 0.6 + unit(band(noise(4), 900, 4500)) * 0.16 * (1 + 0.5 * np.sin(2 * np.pi * 47.5 * t)), 0.5)

    # 불: 낮게 우르릉거리고 가끔 탁탁 튄다.
    n = SR * 6
    loop("SFX_Fire_Loop", unit(band(noise(6), 60, 420)) * 0.8 * sway(n, 7, 0.6) + unit(band(noise(6), 700, 3000)) * 0.16 * sway(n, 9, 0.7) + unit(grains(n, 16, 700, 3500, 0.003, 2)) * 0.6)
    n = SR * 3
    loop("SFX_Extinguisher_Loop", unit(band(noise(3), 1200, 8000)) * 0.8 * sway(n, 14, 0.15) + unit(band(noise(3), 150, 600)) * 0.25, 0.55)

    # 쌀과 밥.
    n = int(SR * 1.0)
    t = times(1.0)
    save("SFX_Rice_Pour", (grains(n, 1500, 2200, 6500, 0.0012, 2) + band(noise(1.0), 2500, 8000) * 0.25) * np.minimum(1, t / 0.08) * np.exp(-np.maximum(0, t - 0.55) / 0.12), 0.55)
    for i in range(2):
        t = times(0.32)
        save("SFX_Rice_Scoop_%d" % (i + 1), band(noise(0.32), 300, 1800 + 500 * i) * np.sin(np.pi * np.minimum(1, t / 0.24)) ** 2 + 0.15 * unit(rustle(0.32, 90, 900, 3500)) * 0.3, 0.45)

    # 비닐과 포장.
    for i in range(3):
        save("SFX_Bag_Rustle_%d" % (i + 1), rustle(0.45 + 0.08 * i, 150, 2200, 11000), 0.5)
        save("SFX_Pack_Rustle_%d" % (i + 1), rustle(0.28 + 0.04 * i, 110, 1300, 6500), 0.45)
        t = times(0.12)
        save("SFX_Lid_Close_%d" % (i + 1), sequence([(0, knock(0.1, 520 + 60 * i, 0.012, 1800, 7000, 0.006)), (0.055 + 0.01 * i, 1.3 * knock(0.12, 380 + 40 * i, 0.018, 1200, 5000, 0.008))], 0.22), 0.5)

    # 택배 상자: 테이프를 뜯고 골판지 날개가 젖혀진다.
    t = times(0.55)
    pitch = 60 + 120 * t / 0.55
    rip = band(noise(0.55), 900, 6500) * (0.35 + 0.65 * (np.sin(2 * np.pi * np.cumsum(pitch) / SR) > 0.3)) * np.minimum(1, t / 0.03) * np.minimum(1, (0.55 - t) / 0.06)
    flap = knock(0.25, 130, 0.035, 250, 1600, 0.03)
    save("SFX_Box_Open", sequence([(0, unit(rip) * 0.6), (0.52, unit(flap) * 0.8), (0.66, unit(flap) * 0.6)], 0.95), 0.6)
    save("SFX_Box_Close", sequence([(0, unit(flap) * 0.7), (0.14, unit(flap))], 0.45), 0.55)

    # 가구: 바닥을 끌며 들리는 소리. 놓는 소리는 켄니 나무 소리를 쓴다.
    t = times(0.4)
    save("SFX_Fixture_Lift", band(noise(0.4), 120, 900) * np.sin(np.pi * t / 0.4) * (1 + 0.6 * np.sin(2 * np.pi * 34 * t)), 0.5)

    # 단추와 밥솥.
    save("SFX_Switch", sequence([(0, knock(0.05, 900, 0.004, 1500, 7000, 0.003)), (0.035, 0.7 * knock(0.06, 520, 0.008, 900, 5000, 0.004))], 0.12), 0.5)
    save("SFX_Cooker_Start", tone([(1976, 1), (3952, 0.15)], 0.18, 0.09), 0.4)
    beep = tone([(1760, 1), (3520, 0.2)], 0.22, 0.1)
    save("SFX_Cooker_Done", sequence([(0, beep), (0.2, beep), (0.4, tone([(2349, 1), (4698, 0.2)], 0.6, 0.2))], 1.0), 0.45)


main()
