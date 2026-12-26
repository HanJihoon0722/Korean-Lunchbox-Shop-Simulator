# 학원 상가 정문 너머로 흐릿하게 비치는 거리 그림(T_Env_ArcadeView_BC)을 만드는 스크립트. 바탕 사진(ArtSource/Textures/Arcade/street_shot)은 유니티에서 찍은 것이다
import os
from PIL import Image, ImageFilter

ROOT = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../.."))


def haze(im, color, k): return Image.blend(im, Image.new("RGB", im.size, color), k)


# 때 묻은 두꺼운 유리라 흐릿하다. 밑으로 갈수록 뿌옇다
im = Image.open(ROOT + "/ArtSource/Textures/Arcade/street_shot.png").convert("RGB")
im = haze(im.filter(ImageFilter.GaussianBlur(8)).point(lambda v: min(255, int(v * 1.5))), (226, 228, 224), .25); im = Image.composite(haze(im, (226, 228, 224), .45), im, Image.linear_gradient("L").resize(im.size))
im.resize((512, 512), Image.LANCZOS).save(ROOT + "/Assets/05. Art/Models/Environment/T_Env_ArcadeView_BC.png")
