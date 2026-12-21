# 영수증 겉면 텍스처(T_Pack_Receipt_BC)를 글자 없이 회색 줄로만 그리는 스크립트. 번호와 앱 이름은 게임에서 글자로 얹는다
import random
from PIL import Image, ImageDraw
W, H = 512, 785
random.seed(7)
im = Image.new("RGB", (W, H), (246, 244, 238))
d = ImageDraw.Draw(im)
ink = (120, 118, 114)
def dashed(y):
    for x in range(30, W - 30, 16): d.line((x, y, x + 8, y), fill=ink, width=3)
# 위 35%는 앱 이름과 큰 번호 자리라 비운다
y = int(H * 0.40)
dashed(y)
y += 28
for _ in range(6):
    d.rounded_rectangle((40, y, 40 + random.randint(140, 260), y + 14), 4, fill=ink)
    d.rounded_rectangle((W - 40 - random.randint(60, 90), y, W - 40, y + 14), 4, fill=ink)
    y += 38
dashed(y + 4)
y += 34
d.rounded_rectangle((40, y, 200, y + 22), 5, fill=(80, 78, 75))
d.rounded_rectangle((W - 170, y, W - 40, y + 22), 5, fill=(80, 78, 75))
y += 60
x = 80
while x < W - 80:
    bw = random.choice((3, 3, 5, 7)); d.rectangle((x, y, x + bw, y + 60), fill=(60, 58, 56)); x += bw + random.choice((3, 4, 6))
im.save("Assets/07. Materials/Packaging/T_Pack_Receipt_BC.png")
