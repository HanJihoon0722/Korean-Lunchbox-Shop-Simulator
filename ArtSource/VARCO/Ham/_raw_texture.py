# 구운 햄 색 텍스처에서 캔에서 막 꺼낸 분홍빛 햄 색 텍스처를 만든다 (인자: 입력 BC, 출력 BC)
import sys, numpy as np
from PIL import Image
a=np.asarray(Image.open(sys.argv[1]).convert("RGB")).astype(float)/255
L=a@np.array([0.299,0.587,0.114]); m=L>0.02
lo,hi=np.percentile(L[m],4),np.percentile(L[m],96)
t=np.clip((L-lo)/(hi-lo),0,1)**0.6
red=np.clip((a[...,0]-a[...,1])/(a[...,0]+1e-4)-0.45,0,1)*(a[...,2]/(a[...,0]+1e-4)>0.42)
dark=np.array([0.80,0.46,0.45]); light=np.array([0.95,0.69,0.65])
out=dark+(light-dark)*t[...,None]
out=out*(1-red[...,None]*0.5)
Image.fromarray((np.clip(out,0,1)*255).astype(np.uint8)).save(sys.argv[2])
