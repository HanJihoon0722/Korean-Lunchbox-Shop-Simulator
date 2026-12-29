# 가게 바닥, 벽, 천장, 문틀 무늬(색과 매끄러움, 노멀)를 이음매 없이 그리는 스크립트. 넣을 폴더(와 무늬 이름)를 인자로 받는다
import numpy as np, sys, os
from PIL import Image
OUT=sys.argv[1]; rng=None
def noise(n,lo,hi,sx=1,sy=1):
    f=np.fft.fftfreq(n)*n; X,Y=np.meshgrid(f*sx,f*sy); r=np.hypot(X,Y)
    a=np.fft.ifft2(np.fft.fft2(rng.standard_normal((n,n)))*np.exp(-(r/hi)**2)*(r>=lo)).real
    return a/a.std()
def hexc(h): return np.array([int(h[i:i+2],16) for i in (1,3,5)])/255.
def save(name,c,sm,h,k):
    # h는 높이(m), k는 한 픽셀 크기(m)
    n=c.shape[0]; dx=(np.roll(h,-1,1)-np.roll(h,1,1))/(2*k); dy=(np.roll(h,1,0)-np.roll(h,-1,0))/(2*k)
    N=np.dstack([-dx,-dy,np.ones_like(h)]); N/=np.linalg.norm(N,axis=2,keepdims=True)
    Image.fromarray((np.dstack([np.clip(c,0.02,0.96),np.clip(sm,0,1)])*255+.5).astype('u1'),'RGBA').save(f'{OUT}/T_Room_{name}_BC.png')
    Image.fromarray(((N*.5+.5)*255+.5).astype('u1')).save(f'{OUT}/T_Room_{name}_N.png')
def tiles(name,n,size,tw,th,grout,col,gcol,var,sm,offset=0,edge=.003,depth=.0012,mott=0,rough=0,fleck=0):
    k=size/n; y,x=np.mgrid[0:n,0:n]*k+k/2; row=np.floor(y/th).astype(int); xs=(x+(row%2)*offset*tw)%size; ci=np.floor(xs/tw).astype(int)
    d=np.minimum(np.minimum(xs%tw,tw-xs%tw),np.minimum(y%th,th-y%th))-grout/2
    m=np.clip(d/k+.5,0,1); r=rng.standard_normal((row.max()+1,ci.max()+1)); t=r[row,ci]
    b=1+var*t+mott*noise(n,1,10)+mott*.6*noise(n,10,60)+fleck*noise(n,60,400)
    c=hexc(col)[None,None]*b[...,None]; g=hexc(gcol)[None,None]*(1+.03*noise(n,20,200))[...,None]
    c=c*m[...,None]+g*(1-m[...,None]); s=(sm+.02*noise(n,2,20))*m+.12*(1-m)
    e=np.clip(d/edge,0,1); h=depth*(1-(1-e)**2)+rough*noise(n,30,200)
    save(name,c,s,h,k)
def planks(name,n,size,w,cols,sm,lens,gap,var=.05,vert=False,depth=.0012):
    k=size/n; y,x=np.mgrid[0:n,0:n]*k+k/2; row=np.floor(y/w).astype(int); R=row.max()+1
    sh=rng.random(R)*size if lens<size else np.zeros(R); xs=(x+sh[row])%size; ci=np.floor(xs/lens).astype(int)
    dy=np.minimum(y%w,w-y%w); dx=np.minimum(xs%lens,lens-xs%lens) if lens<size else dy
    d=np.minimum(dy,dx)-gap/2; m=np.clip(d/k+.5,0,1); idx=rng.integers(0,1<<30,(R,ci.max()+1))[row,ci]
    grain=noise(n,1,220,12,1); fine=noise(n,1,460,20,1); wav=noise(n,1,14,5,1)
    off=(idx*37)%n; ix=(np.arange(n)[None,:]+off)%n; iy=(np.arange(n)[:,None]+(idx*91)%n)%n
    G,F,W=(a[iy,ix] for a in (grain,fine,wav)); t=(idx%1000)/1000-.5
    b=1+var*2*t+.05*G+.045*F+.05*W; a=((idx//7)%1000/1000)[...,None]
    c=(hexc(cols[0])*(1-a)+hexc(cols[1])*a)*b[...,None]*(.45+.55*m[...,None])
    h=depth*np.clip(d/.002,0,1)+.00004*F; s=(sm+.03*W)*m+.1*(1-m)
    if vert: c=np.rot90(c).copy(); s=np.rot90(s).copy(); h=np.rot90(h).copy()
    save(name,c,s,h,k)
jobs={
 'GrayFloor':lambda:tiles('GrayFloor',1024,1.6,.2,.2,.004,'#9A958C','#6F6B64',.03,.36,mott=.03,rough=.00005,fleck=.03),
 'PaleWoodPanel':lambda:planks('PaleWoodPanel',1024,1.2,.06,('#D2AE7E','#D8B686'),.4,9,.012,vert=True,depth=.006),
 'DarkWood':lambda:planks('DarkWood',512,.6,.6,('#6B4A33','#6B4A33'),.42,9,0,var=0,vert=True,depth=0),
}
def ceil():
    n,size=1024,1.2; k=size/n; y,x=np.mgrid[0:n,0:n]*k+k/2; d=np.minimum(np.minimum(x%.6,.6-x%.6),np.minimum(y%.3,.3-y%.3)); m=np.clip((d-.001)/k+.5,0,1)
    v=noise(n,20,130); hole=np.clip((v-1.25)*2.2,0,1)*np.clip((d-.012)/.004,0,1)
    c=hexc('#E8E3D7')*(1-.32*hole-.22*(1-m))[...,None]; save('CeilingTex',c,np.full((n,n),.1),.0015*np.clip(d/.006,0,1)-.0006*hole,k)
def terr():
    n,size=1024,2.0; k=size/n; c=np.ones((n,n,3))*hexc('#D3C8B6')*(1+.02*noise(n,1,30))[...,None]
    for hi,th,cs in ((110,1.55,'#A89478'),(90,1.6,'#EFE6D6'),(130,1.75,'#7D7468'),(100,1.8,'#C08D63')):
        a=np.clip((noise(n,30,hi)-th)*6,0,1)[...,None]; c=c*(1-a)+hexc(cs)*a
    save('Terrazzo',c,np.full((n,n),.42),np.zeros((n,n)),k)
def paint():
    n=512; save('Paint',np.ones((n,n,3))*hexc('#EFE8D8')*(1+.008*noise(n,1,8))[...,None],np.full((n,n),.12),.00006*noise(n,20,90),1.0/n)
def plaster():  # 줄눈 없는 평평한 벽. 구름 같은 밝기 차이, 가로로 흐르는 물결, 잔점이 섞인다
    n,size=2048,4.0; y,x=np.mgrid[0:n,0:n]; cloud=noise(n,2,9)+.6*noise(n,8,40)
    wx,wy=(16*noise(n,2,7)).astype(int),(22*noise(n,2,7)).astype(int); wave=noise(n,3,34,2.6,.8)[(y+wy)%n,(x+wx)%n]
    dark=np.clip((noise(n,60,330)-2.35)*3,0,1); light=np.clip((noise(n,60,300)-2.3)*3,0,1); fine=noise(n,60,500)
    b=1+.011*cloud+.0075*wave+.006*fine-.13*dark+.05*light; w=(.002*cloud)[...,None]*np.array([1,0,-1.4])
    save('Plaster',hexc('#EAE5DA')*b[...,None]+w,.2+.01*wave,.0001*wave+.00003*fine-.0001*dark,size/n)
jobs.update(CeilingTex=ceil,Terrazzo=terr,Paint=paint,Plaster=plaster)
for a in (sys.argv[2:] or jobs): rng=np.random.default_rng(7); jobs[a]()
