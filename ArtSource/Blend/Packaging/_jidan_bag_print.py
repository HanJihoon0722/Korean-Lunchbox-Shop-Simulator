# 계란지단 봉지 인쇄 텍스처를 그린다 (인자: 출력 경로). 노란 바탕, 위쪽 진한 띠, 지단 창, 흰 선 그림
import sys, random, numpy as np
from PIL import Image, ImageDraw, ImageFilter
out=sys.argv[1]
W=H=1024; S=2
rng=random.Random(7)
YEL=(252,214,44); DEEP=(238,176,20)
img=Image.new("RGB",(W*S,H*S),YEL)
d=ImageDraw.Draw(img)
def R(b): return [v*S for v in b]
# 위쪽(봉합 쪽) 진한 띠와 흰 줄
d.rectangle(R([800,0,W,H]),fill=DEEP)
d.rectangle(R([806,0,814,H]),fill=(255,248,220))
d.rectangle(R([968,0,W,H]),fill=(214,146,10))
d.rounded_rectangle(R([856,300,936,724]),radius=30*S,fill=(255,250,235))
d.rounded_rectangle(R([870,330,922,694]),radius=20*S,fill=YEL)
# 바닥 쪽 얇은 띠
d.rectangle(R([0,0,46,H]),fill=DEEP)
d.rectangle(R([52,0,58,H]),fill=(255,248,220))
# 지단 창: 연노랑 바탕에 가는 지단 가닥을 겹겹이 흩뿌린다
wx0,wy0,wx1,wy1=250,540,770,980
win=Image.new("RGB",((wx1-wx0)*S,(wy1-wy0)*S),(226,170,40))
wd=ImageDraw.Draw(win)
ww,wh=win.size
for layer in range(3):
    for _ in range(520):
        L=rng.uniform(70,190)*S; T=rng.uniform(7,11)*S
        a=rng.uniform(0,np.pi); cx=rng.uniform(-40,ww+40); cy=rng.uniform(-40,wh+40)
        dx,dy=np.cos(a)*L/2,np.sin(a)*L/2
        base=rng.choice([(250,206,52),(255,218,72),(246,194,40),(255,228,104)])
        edge=tuple(max(0,c-int(rng.uniform(30,50))) for c in base)
        wd.line([(cx-dx,cy-dy),(cx+dx,cy+dy)],fill=edge,width=int(T+2*S))
        wd.line([(cx-dx,cy-dy),(cx+dx,cy+dy)],fill=base,width=int(T))
        hl=tuple(min(255,c+22) for c in base)
        wd.line([(cx-dx*0.8,cy-dy*0.8-1.5*S),(cx+dx*0.8,cy+dy*0.8-1.5*S)],fill=hl,width=max(1,int(T*0.3)))
mask=Image.new("L",win.size,0); ImageDraw.Draw(mask).rounded_rectangle([0,0,ww-1,wh-1],radius=36*S,fill=255)
img.paste(win,(wx0*S,wy0*S),mask)
d.rounded_rectangle(R([wx0-6,wy0-6,wx1+6,wy1+6]),radius=40*S,outline=(255,252,240),width=8*S)
# 흰 선 그림 (김밥 줄, 김밥 단면, 계란 조각)
INK=(70,58,30); WH=(255,253,244)
def roll(x0,y0,x1,y1):
    d.rounded_rectangle(R([x0,y0,x1,y1]),radius=int((y1-y0)/2*S) if False else int(min(x1-x0,y1-y0)/2*S),fill=WH,outline=INK,width=3*S)
roll(300,70,740,130); roll(300,170,620,230)
d.rounded_rectangle(R([660,170,740,230]),radius=24*S,fill=WH,outline=INK,width=3*S)
for (cx,cy,r) in [(350,360,70),(520,400,52),(660,350,62)]:
    d.ellipse(R([cx-r,cy-r,cx+r,cy+r]),fill=WH,outline=INK,width=3*S)
    d.ellipse(R([cx-r*0.55,cy-r*0.55,cx+r*0.55,cy+r*0.55]),outline=INK,width=3*S)
    d.rectangle(R([cx-r*0.25,cy-r*0.2,cx+r*0.15,cy+r*0.2]),fill=(252,214,44),outline=INK,width=2*S)
for (x,y,r) in [(120,160,22),(160,420,14),(110,640,26),(170,860,16),(96,300,10)]:
    d.ellipse(R([x-r,y-r,x+r,y+r]),fill=(255,236,140))
img=img.resize((W,H),Image.LANCZOS).filter(ImageFilter.GaussianBlur(0.6))
img.save(out)
