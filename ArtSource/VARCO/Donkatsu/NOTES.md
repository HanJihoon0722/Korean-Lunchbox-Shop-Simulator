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
- 이미지 50 x 2 + 3D 200 x 2 = 500점. 반달로 다시 만들며 500점을 더 썼다.

## 반달 돈까스로 바꿈 (2026-12-16)
- 처음 만든 네모난 돈까스를 반달 돈까스(한쪽이 곧고 한쪽이 둥근 모양)로 바꿨다. 같은 VARCO 노드에 프롬프트만 바꿔 다시 돌렸다(`prompt.txt`, 500점).
- 통 한 장은 6.5 x 9.9 x 1.5cm, 3,000 삼각형. 세 조각은 5 x 8.5 x 1.6cm, 4,188 삼각형이다. 메인 칸 바닥(8.4 x 9.1cm) 가운데에 놓인다.
- 정리 방법(복셀 리메시, Decimate, 새 UV, 원본에서 굽기)과 덜 익은 텍스처 만들기는 앞과 같다. blender-asset-qa 통과.
- 봉지 인쇄와 아이콘도 `01_image_halfmoon_whole.png`로 다시 만들었다.
- 처음 만든 네모 돈까스 결과는 `01_image_rect_*`, `02_mesh_rect_*`로 이름을 바꿔 남겼다.

## 통째로 담기와 투명 창 봉지 (2026-12-16)
- 도시락 메인 칸에 세 조각 모양 대신 통 돈까스를 그대로 -18도 비스듬히, 0.86배로 담는다. 세 조각 모델(`SM_Food_DonkatsuSliced`)과 그 재질, 텍스처는 지금 쓰지 않는다.
- 봉지는 가라아게 봉지(`SM_Pack_KaraageBag`)를 1.1배로 키운 `SM_Pack_DonkatsuBag`(28 x 23.5 x 8.3cm, 인쇄면과 투명 창)이다. 2026-12-16에 가라아게 봉지를 15% 줄이고 투명 창을 가로세로 0.84배(넓이 약 30% 감소)로 줄인 뒤 다시 1.1배로 만들었다. 빈 봉지도 가라아게 빈 봉지를 1.1배로 키웠다(`SM_Pack_DonkatsuBagEmpty`). 원본은 `ArtSource/Blend/Packaging/`.
- 인쇄 `T_Pack_DonkatsuBag_BC`는 가라아게 봉지와 같은 자리에 밤색 띠와 봉합 줄무늬, 창 오른쪽에 반달 돈까스 그림을 둔다(`ArtSource/Blend/Packaging/_donkatsu_bag_print.py`).
