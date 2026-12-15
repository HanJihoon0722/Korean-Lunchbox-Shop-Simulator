# 봉지 너머로 비치는 듯한 흐릿한 마카로니 샐러드 사진 띠를 그린다 (인자: 출력 경로)
import sys, random, math
from PIL import Image, ImageDraw, ImageFilter
out=sys.argv[1]; random.seed(5)
W,H,S=550,1024,2
w,h=W*S,H*S
img=Image.new("RGB",(w,h),(238,228,196))
def stick(d,cx,cy,L,T,ang,col):
    ca,sa=math.cos(ang),math.sin(ang)
    for k in range(int(L)):
        t=k-L/2; x=cx+ca*t; y=cy+sa*t
        d.ellipse([x-T/2,y-T/2,x+T/2,y+T/2],fill=col)
# 마카로니 여러 겹
for layer in range(3):
    lay=Image.new("RGBA",(w,h),(0,0,0,0)); d=ImageDraw.Draw(lay)
    for i in range(260):
        cx=random.uniform(-40,w+40); cy=random.uniform(-40,h+40)
        L=random.uniform(140,280)*S/2; T=random.uniform(36,46)*S/2
        ang=random.uniform(0,math.pi)
        v=random.uniform(-8,8)
        edge=(int(222+v),int(205+v),int(160+v),255)
        body=(int(246+v),int(234+v),int(192+v),255)
        hi=(252,246,222,255)
        stick(d,cx,cy,L,T+5,ang,edge)
        stick(d,cx,cy,L,T,ang,body)
        ox,oy=-math.sin(ang)*T*0.18,math.cos(ang)*T*0.18
        stick(d,cx-ox,cy-oy,L*0.85,T*0.3,ang,hi)
    img.paste(lay,(0,0),lay)
# 마요네즈처럼 하얗게 뭉친 자리
mayo=Image.new("L",(w,h),0); dm=ImageDraw.Draw(mayo)
for i in range(70):
    cx=random.uniform(0,w); cy=random.uniform(0,h); r=random.uniform(20,55)*S/2
    dm.ellipse([cx-r*1.4,cy-r,cx+r*1.4,cy+r],fill=150)
mayo=mayo.filter(ImageFilter.GaussianBlur(14))
img.paste(Image.new("RGB",(w,h),(252,249,238)),(0,0),mayo)
d=ImageDraw.Draw(img)
# 듬성듬성한 당근과 햄 채
for i in range(14):
    cx=random.uniform(0,w); cy=random.uniform(0,h)
    col=random.choice([(232,128,70),(236,140,80),(214,96,80)])
    stick(d,cx,cy,random.uniform(34,64)*S/2,random.uniform(7,10)*S/2,random.uniform(0,math.pi),col)
img=img.resize((W,H),Image.LANCZOS).filter(ImageFilter.GaussianBlur(1.6))
# 봉지 필름처럼 우유빛을 덮어 대비를 낮춘다
milk=Image.new("RGB",(W,H),(250,246,234))
img=Image.blend(img,milk,0.38)
img.save(out)
