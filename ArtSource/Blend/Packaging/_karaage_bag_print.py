# 가라아게 봉지 인쇄의 가라아게 그림을 한 개짜리로 바꾼다 (인자: 봉지 인쇄, 가라아게 한 개 그림(투명 배경), 출력 경로)
import sys, numpy as np
from PIL import Image
base,src,out=sys.argv[1],sys.argv[2],sys.argv[3]
CREAM=np.array([236,231,216])
img=np.asarray(Image.open(base).convert("RGB")).astype(float)
# 투명 창 오른쪽의 예전 그림(x 600~860)을 미색으로 지운다
region=img[:,600:860]; old=np.abs(region-CREAM).sum(2)>30
faint=np.abs(region-CREAM).sum(2)>4
oldcol=region[old].mean(0); region[faint]=CREAM; img[:,600:860]=region
# 가라아게 한 개를 예전 그림 색에 맞추고, 봉지 위쪽이 그림 위가 되게 돌려 같은 자리에 둔다
food=Image.open(src).convert("RGBA"); a=np.asarray(food).astype(float)
a[...,3]=np.where(a[...,3]>40,a[...,3],0); m=a[...,3]>200; a[...,:3]=np.clip(a[...,:3]*(oldcol/a[m][:,:3].mean(0)),0,255)
food=Image.fromarray(a.astype(np.uint8)); food=food.crop(food.getbbox()).rotate(90,expand=True)
s=min(170/food.size[0],260/food.size[1]); food=food.resize((int(food.size[0]*s),int(food.size[1]*s)),Image.LANCZOS)
res=Image.fromarray(img.astype(np.uint8)); res.paste(food,(731-food.size[0]//2,521-food.size[1]//2),food)
res.save(out)
