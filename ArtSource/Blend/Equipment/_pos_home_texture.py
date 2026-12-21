# 포스기 기본 화면 그림(T_UI_PosHome)을 글자 없이 버튼 칸과 줄로만 그리는 스크립트
from PIL import Image, ImageDraw
W, H = 1024, 736
im = Image.new("RGB", (W, H), (236, 238, 241))
d = ImageDraw.Draw(im)
gray, dark, orange, line = (205, 209, 214), (60, 70, 86), (243, 140, 52), (170, 174, 180)
d.rectangle((0, 0, W, 44), fill=dark)
for i in range(4): d.rounded_rectangle((W - 60 - i * 70, 12, W - 10 - i * 70, 32), 6, fill=(90, 102, 120))
# 왼쪽 주문 목록 판
d.rectangle((12, 56, 420, 420), fill=(255, 255, 255), outline=line, width=2)
d.rectangle((12, 56, 420, 92), fill=(222, 226, 232))
for i in range(6): d.line((24, 120 + i * 48, 408, 120 + i * 48), fill=(228, 230, 234), width=2)
d.rectangle((12, 380, 420, 420), fill=(250, 236, 222))
# 왼쪽 아래 숫자판
for r in range(4):
    for c in range(4):
        x, y = 12 + c * 102, 432 + r * 74
        d.rounded_rectangle((x, y, x + 96, y + 68), 8, fill=(250, 250, 250) if c < 3 else gray, outline=line, width=2)
# 오른쪽 메뉴 버튼 칸
for r in range(6):
    for c in range(5):
        x, y = 432 + c * 117, 56 + r * 113
        col = orange if (r, c) in ((0, 1), (0, 2)) else (250, 250, 250) if r < 4 else gray
        d.rounded_rectangle((x, y, x + 110, y + 106), 8, fill=col, outline=line, width=2)
im.save("Assets/07. Materials/UI/T_UI_PosHome.png")
