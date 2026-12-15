# 마카로니 샐러드 봉지 인쇄 텍스처를 만든다 (인자: 사진, 출력 경로)
import sys, numpy as np
from PIL import Image, ImageDraw, ImageFilter
src, out = sys.argv[1], sys.argv[2]
W=H=1024
img=Image.new("RGB",(W,H),(242,170,40))
food=Image.open(src).convert("RGB")
# 사진 영역 x 250..800, 세로 1024: 가운데 조각 세 개를 돌려 이어 붙인다
PX0,PX1=250,800; pw=PX1-PX0
if food.size==(pw,H):
    # 이미 다 그린 사진 띠는 그대로 붙인다
    img.paste(food,(PX0,0))
else:
    crops=[(210,250,810,760,0),(190,270,790,780,180),(230,240,830,750,0)]
    tiles=[]
    for (a,b,c,d,rot) in crops:
        t=food.crop((a,b,c,d)).rotate(rot).resize((pw,int(pw*(d-b)/(c-a))),Image.LANCZOS)
        tiles.append(np.asarray(t).astype(float))
    th=tiles[0].shape[0]; step=(H+80)//3
    canvas=np.zeros((H,pw,3)); wsum=np.zeros((H,1,1))
    for k,t in enumerate(tiles):
        y0=k*step-40
        ramp=np.ones((th,1,1))
        f=90
        ramp[:f,0,0]=np.linspace(0.02,1,f); ramp[-f:,0,0]=np.linspace(1,0.02,f)
        for yy in range(th):
            y=y0+yy
            if 0<=y<H:
                canvas[y]+=t[yy]*ramp[yy]; wsum[y]+=ramp[yy]
    canvas/=np.maximum(wsum,1e-6)
    img.paste(Image.fromarray(canvas.clip(0,255).astype(np.uint8)),(PX0,0))
d=ImageDraw.Draw(img)
# 바닥 주황 띠의 물결 경계와 흰 줄
def wave(x0,amp,per,ph): return [(x0+amp*np.sin(y/per+ph),y) for y in range(0,H+1,4)]
w1=wave(262,14,70,0.3)
d.polygon([(0,0)]+w1+[(0,H)],fill=(242,170,40))
d.line([(x-14,y) for x,y in w1],fill=(255,236,190),width=7)
d.rectangle([0,0,42,H],fill=(214,120,20))
d.line([(52,0),(52,H)],fill=(255,236,190),width=4)
# 윗부분 빨간 띠
w2=wave(800,12,85,1.1)
d.polygon(w2+[(W,H),(W,0)],fill=(204,38,36))
d.line([(x+16,y) for x,y in w2],fill=(255,255,255),width=8)
d.rectangle([968,0,W,H],fill=(160,24,24))
# 빨간 띠 안 흰 리본과 노란 점
d.rounded_rectangle([860,300,940,724],radius=30,fill=(255,250,240))
d.rounded_rectangle([874,330,926,694],radius=20,fill=(242,170,40))
for (x,y,r) in [(120,160,22),(160,420,14),(110,640,26),(170,860,16),(90,300,10)]:
    d.ellipse([x-r,y-r,x+r,y+r],fill=(255,214,120))
img=img.filter(ImageFilter.GaussianBlur(0.6))
img.save(out)
