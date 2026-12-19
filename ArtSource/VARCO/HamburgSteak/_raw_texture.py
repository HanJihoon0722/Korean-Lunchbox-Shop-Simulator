# 구운 함박 색 텍스처에서 덜 익은(익히기 전 다진 고기) 분홍빛 색 텍스처를 만든다 (인자: 입력 BC, 출력 BC)
import sys, numpy as np
from PIL import Image, ImageFilter
img=Image.open(sys.argv[1]).convert("RGB")
a=np.asarray(img).astype(float)/255
L=a@np.array([0.299,0.587,0.114])
m=L>0.02
lo,hi=np.percentile(L[m],5),np.percentile(L[m],95)
t=np.clip((L-lo)/(hi-lo+1e-6),0,1)**0.8
dark=np.array([0.58,0.30,0.29]); light=np.array([0.88,0.60,0.57])
out=dark+(light-dark)*t[...,None]
# 석쇠 자국(주변보다 훨씬 어두운 줄)은 날고기에서도 눌린 자국으로 보이게 짙은 고기색으로 남긴다
blur=np.asarray(Image.fromarray((L*255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(25))).astype(float)/255
mark=np.clip((blur-L-0.03)/0.06,0,1)*m
mark=np.asarray(Image.fromarray((mark*255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(2))).astype(float)/255
groove=np.array([0.36,0.15,0.14])
out=out*(1-mark[...,None]*0.85)+groove*mark[...,None]*0.85
Image.fromarray((np.clip(out,0,1)*255).astype(np.uint8)).save(sys.argv[2])
