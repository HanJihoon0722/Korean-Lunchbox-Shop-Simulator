# 바르코 캔 이미지의 음식 사진과 주아체 글씨로 햄 캔 겉면 인쇄 텍스처를 만든다 (인자: 저장할 경로)
import sys, os, numpy as np
from PIL import Image, ImageDraw, ImageFont, ImageFilter
H=os.path.dirname(os.path.abspath(__file__)); S=2; N=1024*S
NAVY=(13,34,92); YEL=(250,203,46); CREAM=(240,232,212); STEEL=(196,198,200)
font=lambda s: ImageFont.truetype(os.path.join(H,"../../../Assets/08. Fonts/BMJUA_ttf.ttf"),int(s*S))
# 몸통 띠: 가로 전체가 둘레(35.2cm), 세로 0~567px. 앞 0~, 오른쪽, 뒤, 왼쪽 순이고 면의 가운데는 아래 값이다.
W,D,R,HT=10.5,9.0,2.2,19.5
arc=np.pi/2*R; per=2*(W-2*R)+2*(D-2*R)+4*arc; px=N/per
img=Image.new("RGB",(N,N),STEEL); d=ImageDraw.Draw(img); BH=int(HT*px)
d.rectangle([0,0,N,BH],fill=NAVY)
fw=W-2*R; sw=D-2*R
front_w=(fw+arc)*px; side_w=(sw+arc)*px
fc=[ (fw/2+arc/2)*px, (fw/2+arc/2)*px+front_w+side_w ]      # 앞, 뒤 가운데
sc=[ front_w+side_w/2, front_w*2+side_w*1.5 ]
src=Image.open(os.path.join(H,"01_image_can.png")).convert("RGB")
# 앞면(노란 띠 사이)을 정면으로 편다
q=[(272,318),(272,1354),(918,1310),(918,280)]
pw=int(front_w); ph=int((HT-2.6)*px)
flat=src.transform((pw,ph),Image.QUAD,[c for p in q for c in p],Image.BICUBIC)
a=np.asarray(flat).astype(float)
# 파란 바탕은 지우고 음식만 남긴다
blue=a[...,2]-np.maximum(a[...,0],a[...,1]*1.0)
m=np.clip((18-blue)/22,0,1); y=np.arange(ph)[:,None]/ph; m=m*(y>0.40)*(y<0.965)
mask=Image.fromarray((m*255).astype(np.uint8)).filter(ImageFilter.MinFilter(3)).filter(ImageFilter.GaussianBlur(1.2))
mm=np.asarray(mask); ys,xs=np.where(mm>128); print("음식",xs.min()/pw,xs.max()/pw,ys.min()/ph,ys.max()/ph)
top=int(1.65*px)
for c in fc:
    x0=int(c-pw/2); img.paste(flat,(x0,top),mask)
def text(c,y,s,f,fill,edge=None,w=0): d.text((c,y),s,font=font(f),fill=fill,anchor="mm",stroke_width=int(w*S),stroke_fill=edge)
for c in fc:
    text(c,4.55*px,"햄",164,YEL)
    text(c,7.75*px,"두툼하게 썬 20조각",24,(255,255,255))
for c in sc:
    x0,x1=c-side_w/2,c+side_w/2
    d.rectangle([x0,0,x1,BH],fill=CREAM)
    text(c,3.6*px,"햄",70,NAVY)
    for i,t in enumerate(["내용량 1kg","20조각","튀겨서 바로 얹는","도시락용 햄"]): text(c,(6.4+i*1.35)*px,t,21,NAVY)
    for i in range(9):
        yy=(12.4+i*0.5)*px; ww=side_w*(0.34 if i%3 else 0.30)
        d.line([c-ww,yy,c+ww*(1 if i%2 else 0.7),yy],fill=(150,152,160),width=int(2*S))
d=ImageDraw.Draw(img); d.rectangle([0,0,N,1.25*px],fill=YEL); d.rectangle([0,BH-0.7*px,N,BH],fill=YEL)
img=img.resize((1024,1024),Image.LANCZOS); img.save(sys.argv[1]); print("몸통 높이 px",BH/S)
