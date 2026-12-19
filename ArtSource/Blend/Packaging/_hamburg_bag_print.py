# 함박 스테이크 봉지 인쇄 텍스처를 돈까스 봉지와 같은 배치에 짙은 초록 띠로 그린다 (인자: 함박 그림, 출력 경로)
import sys, numpy as np
from PIL import Image, ImageDraw, ImageFilter
src,out=sys.argv[1],sys.argv[2]
W=H=1024
CREAM=(236,231,216); BROWN=(46,92,56); LINE=(202,192,172)
img=Image.new("RGB",(W,H),CREAM); d=ImageDraw.Draw(img)
# 가라아게 봉지와 같은 자리에 띠를 그린다. 왼쪽 띠, 봉합 쪽 띠, 봉합 줄무늬
d.rectangle([0,0,33,H],fill=BROWN)
d.rectangle([867,0,929,H],fill=BROWN)
for x in range(944,1022,14): d.rectangle([x,0,x+5,H],fill=LINE)
# 투명 창 오른쪽(가라아게 그림 자리)에 함박 그림. 봉지 위쪽이 그림 위가 되게 돌린다
food=Image.open(src).convert("RGB"); a=np.asarray(food).astype(float)
white=(a.min(2)>236)&((a.max(2)-a.min(2))<16)
mask=Image.fromarray(((~white)*255).astype(np.uint8)).filter(ImageFilter.MinFilter(5)).filter(ImageFilter.GaussianBlur(2))
bb=mask.getbbox(); food=food.crop(bb); mask=mask.crop(bb)
food=food.rotate(90,expand=True); mask=mask.rotate(90,expand=True)
s=min(190/food.size[0],300/food.size[1])
size=(int(food.size[0]*s),int(food.size[1]*s)); food=food.resize(size,Image.LANCZOS); mask=mask.resize(size,Image.LANCZOS)
img.paste(food,(735-size[0]//2,512-size[1]//2),mask)
img.save(out)
