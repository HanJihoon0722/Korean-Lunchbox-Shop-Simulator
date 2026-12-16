# 양식소스 낱개 봉지 인쇄 텍스처를 그린다. 왼쪽 절반이 앞면, 오른쪽 절반이 뒷면이다 (인자: 출력 경로)
import sys, numpy as np
from PIL import Image, ImageDraw, ImageFilter
out=sys.argv[1]
W,H=512,512; HALF=256
KHAKI=(196,174,136); SEAL=(182,160,122); BROWN=(74,54,38); WHITE=(246,243,236)
img=Image.new("RGB",(W,H),KHAKI); d=ImageDraw.Draw(img)
seal=int(H*0.007/0.105)
for x0 in (0,HALF):
    # 양 끝 봉합 띠와 세로 주름
    for y0,y1 in ((0,seal),(H-seal,H)):
        d.rectangle([x0,y0,x0+HALF-1,y1],fill=SEAL)
        for x in range(x0,x0+HALF,6): d.line([x,y0,x,y1],fill=(170,148,110),width=2)
# 앞면. 글씨 대신 무늬 없는 표시만 둔다
d.rounded_rectangle([118,70,236,128],radius=10,fill=WHITE)
d.rounded_rectangle([28,250,74,296],radius=6,outline=BROWN,width=6)
d.rectangle([28,318,150,336],fill=BROWN)
d.rectangle([28,348,120,358],fill=(120,98,72))
d.rectangle([28,410,110,416],fill=(120,98,72))
d.rounded_rectangle([150,402,232,446],radius=8,outline=BROWN,width=3)
# 뒷면 가운데 얇은 표
d.rectangle([HALF+60,200,HALF+196,300],outline=(140,118,88),width=2)
for y in (225,250,275): d.line([HALF+60,y,HALF+196,y],fill=(140,118,88),width=1)
a=np.asarray(img).astype(float)
rng=np.random.default_rng(3); a+=rng.normal(0,2.2,a.shape)
Image.fromarray(np.clip(a,0,255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(0.6)).save(out)
