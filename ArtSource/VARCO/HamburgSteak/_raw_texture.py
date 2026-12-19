# 구운 함박 색 텍스처에서 덜 익은(익히기 전 다진 고기) 분홍빛 색 텍스처를 만든다 (인자: 입력 BC, 출력 BC)
import sys, numpy as np
from PIL import Image
a=np.asarray(Image.open(sys.argv[1]).convert("RGB")).astype(float)/255
L=a@np.array([0.299,0.587,0.114])
lo,hi=np.percentile(L,5),np.percentile(L,95)
# 석쇠 자국처럼 어두운 곳은 덜 어둡게 눌러 날고기에서는 자국이 거의 보이지 않게 한다
t=np.clip((L-lo)/(hi-lo+1e-6),0,1)**0.5
dark=np.array([0.58,0.30,0.29]); light=np.array([0.86,0.58,0.55])
out=dark+(light-dark)*t[...,None]
Image.fromarray((np.clip(out,0,1)*255).astype(np.uint8)).save(sys.argv[2])
