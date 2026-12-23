# 유선 전화기 벨소리(띠리리링 한 번)를 만들어 SFX 폴더에 저장하는 스크립트. 쉬는 시간은 게임(GroupPhone)이 정한다
import math, struct, wave, os
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../../Assets/06. Audio/SFX/SFX_Phone_Ring.wav")
RATE, LEN = 44100, 1.15
frames, phase = [], [0.0, 0.0]
for i in range(int(RATE * LEN)):
    t = i / RATE
    s = 0
    for k, f in enumerate((1040, 1310)):  # 두 음을 1초에 20번 번갈아 울린다
        phase[k] += 2 * math.pi * f / RATE
        gate = 0.5 + 0.5 * math.tanh(6 * math.sin(2 * math.pi * 10 * t + k * math.pi))
        s += gate * (math.sin(phase[k]) + 0.35 * math.sin(3 * phase[k]) + 0.12 * math.sin(5 * phase[k]))
    env = min(1, t / 0.008) * min(1, (LEN - t) / 0.22) ** 1.5
    frames.append(struct.pack("<h", int(max(-1, min(1, s * env * 0.5)) * 32767 * 0.8)))
with wave.open(OUT, "wb") as w:
    w.setnchannels(1); w.setsampwidth(2); w.setframerate(RATE); w.writeframes(b"".join(frames))
