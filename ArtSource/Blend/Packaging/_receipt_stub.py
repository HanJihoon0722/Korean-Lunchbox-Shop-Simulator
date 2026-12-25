# 정산 화면의 "다음 날" 버튼으로 쓰는 영수증 조각 그림을 정산 영수증 종이(T_UI_Receipt)에서 잘라 만드는 스크립트
import os
from PIL import Image, ImageChops, ImageDraw
UI = os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../../Assets/05. Art/UI/")
W, H, S = 920, 176, 4
paper = Image.open(UI + "T_UI_Receipt.png").convert("RGBA")
stub = paper.crop((0, paper.height - H, W, paper.height))
cut = Image.new("L", (W * S, H * S), 255); d = ImageDraw.Draw(cut)
for x in range(0, W + 1, 20): d.ellipse([(x - 5) * S, -5 * S, (x + 5) * S, 5 * S], fill=0)  # 절취선을 뜯은 자국
stub.putalpha(ImageChops.multiply(stub.getchannel("A"), cut.resize((W, H), Image.LANCZOS)))
stub.save(UI + "T_UI_ReceiptStub.png")
