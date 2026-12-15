# 마카로니 사진에서 햄과 파슬리 조각 85%를 마카로니 크림색으로 바꾼다
import sys, random, numpy as np
from collections import deque
from PIL import Image, ImageFilter
src, out, keep = sys.argv[1], sys.argv[2], float(sys.argv[3])
random.seed(11)
im=Image.open(src).convert("RGB"); a=np.asarray(im).astype(float); H,W,_=a.shape
R,G,B=a[...,0],a[...,1],a[...,2]
mx=a.max(2); mn=a.min(2); sat=(mx-mn)/np.maximum(mx,1)
ham=(R-G>30)&(G-B<18)&(sat>0.18)&(mx>90)
green=(G>R+15)&(G>B+10)&(sat>0.25)
def dil(m,n): return np.asarray(Image.fromarray((m*255).astype(np.uint8)).filter(ImageFilter.MaxFilter(n)))>0
both=dil(ham|green,3)
lab=np.zeros((H,W),np.int32); comps=[]
ys,xs=np.nonzero(both); cur=0
for y0,x0 in zip(ys,xs):
    if lab[y0,x0]: continue
    cur+=1; q=deque([(y0,x0)]); lab[y0,x0]=cur; n=0; sy=0; sx=0
    while q:
        y,x=q.popleft(); n+=1; sy+=y; sx+=x
        for dy,dx in ((1,0),(-1,0),(0,1),(0,-1)):
            yy,xx=y+dy,x+dx
            if 0<=yy<H and 0<=xx<W and both[yy,xx] and not lab[yy,xx]:
                lab[yy,xx]=cur; q.append((yy,xx))
    comps.append((n,sy/n,sx/n))
ids=list(range(1,cur+1)); big=[i for i in ids if comps[i-1][0]>=40 and comps[i-1][0]<6000 and 210<comps[i-1][2]<830 and 250<comps[i-1][1]<780]
allbig=[i for i in ids if comps[i-1][0]>=40]
k=int(round(len(allbig)*keep))
# 사진에 쓰는 영역 안에서 서로 가장 멀리 떨어지게 고른다
kept=[random.choice(big)]
while len(kept)<k:
    best=max((i for i in big if i not in kept), key=lambda i:min((comps[i-1][1]-comps[j-1][1])**2+(comps[i-1][2]-comps[j-1][2])**2 for j in kept))
    kept.append(best)
kept=set(kept); print(sorted((int(comps[i-1][1]),int(comps[i-1][2]),comps[i-1][0]) for i in kept))
print("pieces",cur,"big",len(allbig),"kept",len(kept))
keepm=dil(np.isin(lab,list(kept)),7)
remove=dil(both,7)&~keepm
m=np.asarray(Image.fromarray((remove*255).astype(np.uint8)).filter(ImageFilter.MaxFilter(5)).filter(ImageFilter.GaussianBlur(1.5))).astype(float)[...,None]/255
wide=dil(remove,9)
w=(~wide).astype(float)
def box(x,r,ax):
    p=np.pad(x,[(r+1,r) if i==ax else (0,0) for i in range(2)],mode="edge"); c=np.cumsum(p,axis=ax)
    return (np.take(c,range(2*r+1,c.shape[ax]),axis=ax)-np.take(c,range(0,c.shape[ax]-2*r-1),axis=ax))/(2*r+1)
def blur(x,r):
    for _ in range(3): x=box(box(x,r,0),r,1)
    return x
bg=np.zeros_like(a)
for c in range(3):
    num=blur(a[...,c]*w,10); den=blur(w,10)
    num2=blur(a[...,c]*w,30); den2=blur(w,30)
    bg[...,c]=np.where(den>0.08,num/np.maximum(den,1e-3),num2/np.maximum(den2,1e-3))
lum=(0.3*R+0.59*G+0.11*B)
lb=blur(lum,4)
new=np.clip(bg+((lum-lb)*0.15)[...,None],0,255)
res=a*(1-m)+new*m
Image.fromarray(res.clip(0,255).astype(np.uint8)).save(out)
