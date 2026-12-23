# 유니티에서 분홍 바탕으로 찍은 돈까스 도시락 탑뷰를 오려 간판 아이콘 텍스처(크림색 바탕, 노란 테두리)로 만드는 스크립트. 실행: python _shop_sign_photo.py 찍은그림.png
import sys
from PIL import Image, ImageChops, ImageDraw, ImageFilter
R = "C:/Unity_Projects/Korean-Lunchbox-Shop-Simulator/"; N = 1024
im = Image.open(sys.argv[1]).convert("RGB"); r, g, b = im.split(); on = lambda c, f: c.point(lambda v: 255 if f(v) else 0)
key = ImageChops.darker(ImageChops.darker(on(r, lambda v: v > 200), on(g, lambda v: v < 60)), on(b, lambda v: v > 200))
mask = ImageChops.invert(key).filter(ImageFilter.MinFilter(5)).filter(ImageFilter.GaussianBlur(1.2))
box = mask.getbbox(); im, mask = im.crop(box), mask.crop(box); w = 890; h = round(w * im.height / im.width); im, mask = im.resize((w, h), Image.LANCZOS), mask.resize((w, h), Image.LANCZOS)
out = Image.new("RGB", (N, N), (255, 205, 40)); ImageDraw.Draw(out).rounded_rectangle((26, 26, N - 27, N - 27), 40, fill=(250, 240, 214))
x, y = (N - w) // 2, (N - h) // 2; sh = Image.new("L", (N, N), 0); sh.paste(mask, (x + 8, y + 16)); sh = sh.filter(ImageFilter.GaussianBlur(14)).point(lambda v: v * .45)
out.paste((70, 45, 20), (0, 0), sh); out.paste(im, (x, y), mask); out.save(R + "Assets/05. Art/Models/Environment/T_Env_ShopSignPhoto_BC.png"); print(w, h)
