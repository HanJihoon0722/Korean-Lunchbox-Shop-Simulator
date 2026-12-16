# 돈까스 봉지 인쇄 텍스처를 그린다 (인자: 돈까스 그림, 출력 경로). 미색 바탕, 봉합 쪽 진한 밤색 띠, 아래 주황 띠, 가운데 돈까스 그림
import sys, numpy as np
from PIL import Image, ImageDraw, ImageFilter
src,out=sys.argv[1],sys.argv[2]
W=H=1024
CREAM=(246,236,214); BROWN=(122,52,24); ORANGE=(232,128,34)
img=Image.new("RGB",(W,H),CREAM); d=ImageDraw.Draw(img)
def wave(x0,amp,per,ph): return [(x0+amp*np.sin(y/per+ph),y) for y in range(0,H+1,4)]
# 위쪽(봉합 쪽, x 큰 쪽) 밤색 띠와 흰 리본
w2=wave(800,12,85,1.1); d.polygon(w2+[(W,H),(W,0)],fill=BROWN)
d.line([(x+16,y) for x,y in w2],fill=(255,240,210),width=8)
d.rectangle([968,0,W,H],fill=(90,36,16))
d.rounded_rectangle([860,300,940,724],radius=30,fill=(255,246,228))
d.rounded_rectangle([874,330,926,694],radius=20,fill=ORANGE)
# 아래쪽 주황 띠
w1=wave(150,10,70,0.3); d.polygon([(0,0)]+w1+[(0,H)],fill=ORANGE)
d.line([(x+12,y) for x,y in w1],fill=(255,240,210),width=6)
d.rectangle([0,0,40,H],fill=(196,92,20))
# 가운데 돈까스 그림: 흰 배경을 지우고 봉지 위쪽이 그림 위가 되게 돌려 붙인다
food=Image.open(src).convert("RGB"); a=np.asarray(food).astype(float)
white=(a.min(2)>238)&((a.max(2)-a.min(2))<14)
mask=Image.fromarray(((~white)*255).astype(np.uint8)).filter(ImageFilter.MinFilter(5)).filter(ImageFilter.GaussianBlur(2))
bbox=mask.getbbox(); food=food.crop(bbox); mask=mask.crop(bbox)
food=food.rotate(90,expand=True); mask=mask.rotate(90,expand=True)
s=min(560/food.size[0],700/food.size[1])*0.72
size=(int(food.size[0]*s),int(food.size[1]*s)); food=food.resize(size,Image.LANCZOS); mask=mask.resize(size,Image.LANCZOS)
img.paste(food,(470-size[0]//2,512-size[1]//2),mask)
img=img.filter(ImageFilter.GaussianBlur(0.6)); img.save(out)
