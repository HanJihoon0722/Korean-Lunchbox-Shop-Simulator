# 유선 전화기 버튼 글자와 단색 칸을 담은 512 텍스처(T_Equip_Phone_BC)를 그리는 스크립트. 4x4칸, 왼쪽 위부터
import os
from PIL import Image, ImageDraw, ImageFont
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.join(HERE, "../../..")
F = os.path.join(ROOT, "Assets/08. Fonts/BMJUA_ttf.ttf"); S = 4; C = 128 * S
WHITE, KEY, GREY, DARK, BLACK = (232, 232, 228), (240, 240, 237), (128, 138, 138), (92, 98, 98), (26, 26, 27)
im = Image.new("RGB", (4 * C, 4 * C), WHITE); d = ImageDraw.Draw(im)
keys = [("1", ""), ("2", "ABC"), ("3", "DEF"), ("4", "GHI"), ("5", "JKL"), ("6", "MNO"), ("7", "PRS"), ("8", "TUV"), ("9", "WXY"), ("*", ""), ("0", ""), ("#", "")]
big, small = ImageFont.truetype(F, int(C * .56)), ImageFont.truetype(F, int(C * .2))
for i, (n, s) in enumerate(keys):
    x, y = i % 4 * C, i // 4 * C; d.rectangle((x, y, x + C, y + C), fill=KEY)
    d.text((x + C * .5, y + C * (.42 if s else .5)), n, font=big, fill=(48, 50, 52), anchor="mm")
    if s: d.text((x + C * .5, y + C * .78), s, font=small, fill=(90, 94, 96), anchor="mm")
for i, c in enumerate((WHITE, GREY, BLACK, DARK)): d.rectangle((i * C, 3 * C, (i + 1) * C, 4 * C), fill=c)
x, y = 3.5 * C, 3.5 * C; W = (225, 228, 226)  # 스피커 그림
d.polygon([(x - .2 * C, y - .07 * C), (x - .1 * C, y - .07 * C), (x + .02 * C, y - .18 * C), (x + .02 * C, y + .18 * C), (x - .1 * C, y + .07 * C), (x - .2 * C, y + .07 * C)], fill=W)
for r in (.12, .21): d.arc((x + .02 * C - r * C, y - r * C, x + .02 * C + r * C, y + r * C), -50, 50, fill=W, width=int(.035 * C))
out = os.path.join(ROOT, "Assets/05. Art/Models/Equipment/T_Equip_Phone_BC.png"); im.resize((512, 512), Image.LANCZOS).save(out)
