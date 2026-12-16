# VARCO 돈까스 (2026-12-16)

## 만든 것
- `SM_Food_Donkatsu`: 통 돈까스 한 장. 튀김기, 손, 봉지, 트레이에서 쓴다. 7.2 x 9 x 1.5cm, 원점은 바닥 가운데, 3,000 삼각형.
- `SM_Food_DonkatsuSliced`: 두 번 썰어 세 조각이 된 돈까스. 사각 도시락 하단 오른쪽 메인 칸(바닥 안쪽 8.4 x 9.1cm)에 들어가는 모양이다. 7.4 x 8.3 x 1.6cm, 4,190 삼각형.
- 텍스처는 VARCO 원본(`...High`)에서 새로 편 UV로 1024 색과 노멀을 구웠다(`T_Food_Donkatsu_BC/N`, `T_Food_DonkatsuSliced_BC/N`).
- 덜 익은 색 `T_Food_*_Raw_BC`는 구운 색의 밝기만 살려 옅은 빵가루 색으로 바꿨다(`_raw_texture.py`). 탄 색은 잘 익은 텍스처에 짙은 갈색을 곱한다.
- 봉지 인쇄 `T_Pack_DonkatsuBag_BC`: 글씨 없이 아래쪽 주황 띠, 위쪽 밤색 띠와 흰 리본, 가운데 `01_image_whole.png`의 돈까스(`_bag_print.py`). 봉지 모양은 계란지단 봉지와 같다.
- 아이콘 `T_Icon_Donkatsu`: `01_image_whole.png`의 배경을 지워 256으로 줄였다.

## 순서
1. 프롬프트 두 개(`prompt.txt`, 통 한 장과 세 조각)로 GenerateImage 두 번, Generate3D 두 번(4000 tri, 1024). 사용자 사진(`00_reference_user.png`)은 참고로만 보고 올리지 않았다.
2. VARCO 결과는 UV 경계마다 정점이 갈라져 있고 겹친 면이 있어 그대로 줄이면 망가진다. 원본은 `...High`로 남기고, 복사본을 복셀 리메시(0.7mm, 0.5mm)한 뒤 Decimate로 줄이고 Smart UV로 다시 편 다음 원본에서 색과 노멀을 구웠다.
3. blender-asset-qa 통과. 원본 `ArtSource/Blend/Food/SM_Food_Donkatsu.blend`(두 모델과 High 둘), FBX는 `Assets/05. Art/Models/Food/`.

## 쓴 포인트
- 이미지 50 x 2 + 3D 200 x 2 = 500점.
