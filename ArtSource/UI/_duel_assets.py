# 발차기 결투의 목숨 하트 그림(T_UI_Heart)을 그리는 스크립트
import math
from PIL import Image, ImageDraw, ImageFilter

S = 512
im = Image.new('L', (S, S))
pts = []
for i in range(400):
    t = i / 400 * 2 * math.pi
    x = 16 * math.sin(t) ** 3
    y = 13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t)
    pts.append((S / 2 + x * 13, S / 2 - 20 - y * 13))
ImageDraw.Draw(im).polygon(pts, fill=255)
r = Image.new('RGBA', (S, S), (74, 30, 24, 0))
r.putalpha(im.filter(ImageFilter.MaxFilter(25)).filter(ImageFilter.GaussianBlur(3)))
r.paste(Image.new('RGBA', (S, S), (226, 64, 52, 255)), (0, 0), im)
sh = Image.new('L', (S, S))
ImageDraw.Draw(sh).ellipse((135, 135, 215, 200), fill=150)
sh = sh.rotate(25, center=(175, 168)).filter(ImageFilter.GaussianBlur(7))
r.paste(Image.new('RGBA', (S, S), (255, 220, 210, 255)), (0, 0), sh)
r.resize((128, 128), Image.LANCZOS).save('Assets/05. Art/UI/T_UI_Heart.png')


# 동그란 키(T_UI_DuelKey), 같은 크기의 발바닥 노트(T_UI_DuelNote), 셋을 잇는 아래가 열린 둥근 선(T_UI_DuelArc)
INK = (74, 48, 34, 255)


def disc(fill, rim):
    d = Image.new('RGBA', (S, S), INK[:3] + (0,))
    p = ImageDraw.Draw(d)
    p.ellipse((8, 8, S - 8, S - 8), fill=INK)
    p.ellipse((30, 30, S - 30, S - 30), fill=rim)
    p.ellipse((58, 58, S - 58, S - 58), fill=fill)
    return d


disc((255, 255, 255, 255), (226, 218, 204, 255)).resize((192, 192), Image.LANCZOS).save('Assets/05. Art/UI/T_UI_DuelKey.png')

note = disc((250, 205, 92, 255), (255, 240, 200, 255))
foot = Image.new('L', (S, S))
p = ImageDraw.Draw(foot)
p.ellipse((168, 178, 338, 312), fill=255)
p.polygon([(172, 250), (336, 240), (316, 330), (306, 390), (206, 390), (204, 340)], fill=255)
p.ellipse((200, 330, 312, 440), fill=255)
foot = foot.filter(ImageFilter.GaussianBlur(9)).point(lambda v: 255 if v > 127 else 0)
p = ImageDraw.Draw(foot)
for x, y, r in ((190, 128, 34), (246, 108, 23), (290, 116, 20), (326, 136, 18), (354, 166, 16)):
    p.ellipse((x - r, y - r * 1.15, x + r, y + r * 1.15), fill=255)
note.paste(Image.new('RGBA', (S, S), (122, 62, 34, 255)), (0, 0), foot.filter(ImageFilter.GaussianBlur(1.5)))
note.resize((192, 192), Image.LANCZOS).save('Assets/05. Art/UI/T_UI_DuelNote.png')

A = 1600
arc = Image.new('L', (A, A))
ImageDraw.Draw(arc).arc((20, 20, A - 20, A - 20), 130, 410, fill=255, width=26)
white = Image.new('RGBA', (A, A), (255, 255, 255, 0))
white.putalpha(arc)
white.resize((800, 800), Image.LANCZOS).save('Assets/05. Art/UI/T_UI_DuelArc.png')
