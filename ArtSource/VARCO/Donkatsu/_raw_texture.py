# 튀긴 돈까스 색 텍스처에서 덜 익은(튀기기 전 빵가루) 색 텍스처를 만든다 (인자: 입력 BC, 출력 BC)
import sys, numpy as np
from PIL import Image
a=np.asarray(Image.open(sys.argv[1]).convert("RGB")).astype(float)/255
L=a@np.array([0.299,0.587,0.114])
lo,hi=np.percentile(L,5),np.percentile(L,95)
t=np.clip((L-lo)/(hi-lo+1e-6),0,1)
dark=np.array([0.72,0.64,0.50]); light=np.array([0.97,0.93,0.84])
out=dark+(light-dark)*t[...,None]
Image.fromarray((np.clip(out,0,1)*255).astype(np.uint8)).save(sys.argv[2])
