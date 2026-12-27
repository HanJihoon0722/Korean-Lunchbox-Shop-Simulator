# VARCO 제육볶음 (2026-12-27)

## 만든 것
- `SM_Food_Jeyuk`: 손에 들고 보울에 얹는 1인분. 9.9 x 10.0 x 2.4cm, 904 삼각형, 원점은 바닥 가운데.
- `SM_Food_JeyukPan`: 양수 팬에 깔리는 둥근 판. 지름 26cm, 두께 3.5cm, 840 삼각형. 윗면과 아랫면이 다른 재질 칸이고 같은 그림을 나눠 쓴다. 원점은 두께의 가운데(뒤집는 축)다.
- `SM_Food_JeyukTrayFill`: 공용 트레이를 채우는 덩어리. 696 삼각형. 원점은 윗면 가장자리 높이이고 아래로 1.8cm 치마가 있다.
- 텍스처는 모두 1024. 덜 익은 색 `T_Food_JeyukPan_Raw_BC`는 익은 색에서 만들었고, 탄 색은 익은 텍스처에 짙은 갈색을 곱한다.
- 팩은 김치 팩 메시를 그대로 쓰고 겉면 그림(`T_Pack_JeyukBag_BC`, `T_Pack_JeyukBagEmpty_BC`)만 새로 만들었다.

## 순서
1. `prompt.txt`의 두 프롬프트로 GenerateImage(각 2장). 첫째 장씩 골랐다.
2. Generate3D 두 번(polygonCount 40000, tri, 2048). 결과는 `02_mesh_piece_raw.glb`, `02_mesh_pan_raw.glb`.
3. 블렌더에서 두 glb를 `SM_Food_JeyukHigh`, `SM_Food_JeyukPanHigh`로 불러와 `_build.py`의 disc, fill, piece와 bake로 만들고 굽는다.
4. `_textures.py`로 색을 다듬고 팩 그림을 만든다.
5. blender-asset-qa 통과. 원본 `ArtSource/Blend/Food/SM_Food_Jeyuk.blend`.

## 쓴 포인트
- 이미지 200 + 3D 400 = 600점. 사용자 사진은 참고로만 보고 올리지 않았다.
