# VARCO 함박 스테이크 (2026-12-19)

## 만든 것
- `SM_Food_HamburgSteak`: 통 함박 한 장. 튀김기, 손, 봉지, 트레이, 도시락 메인 칸에서 쓴다. 8.8 x 8.8 x 2cm, 원점은 바닥 가운데, 872 삼각형(음식 1000개 상한).
- 텍스처는 VARCO 원본(`SM_Food_HamburgSteakHigh`, 4,000 삼각형)을 복셀 리메시(0.6mm)하고 줄인 뒤 Smart UV로 다시 편 메시에 1024 색과 노멀로 구웠다(`T_Food_HamburgSteak_BC/N`).
- VARCO 결과의 석쇠 자국이 흐려서, 원본 재질에 대각선(40도) 석쇠 자국 3줄을 물체 좌표로 그려 넣고 고기색을 조금 짙게 곱한 뒤 색을 다시 구웠다. 윗면(노멀 z > 0.55)에만 그린다.
- 덜 익은 색 `T_Food_HamburgSteak_Raw_BC`는 구운 색의 밝기만 살려 분홍빛 날고기 색으로 바꿨다(`_raw_texture.py`). 석쇠 자국은 거의 보이지 않게 눌렀다. 탄 색은 잘 익은 텍스처에 짙은 갈색을 곱한다(돈까스와 같은 재질 방식).
- 봉지 인쇄 `T_Pack_HamburgBag_BC`: 반달 돈까스 봉지와 같은 배치에 띠만 짙은 초록, 창 오른쪽에 `01_image_whole.png`의 함박(`ArtSource/Blend/Packaging/_hamburg_bag_print.py`). 봉지 메시는 반달 돈까스 봉지를 그대로 쓴다.
- 아이콘 `T_Icon_HamburgSteak`: `01_image_whole.png`의 흰 배경을 지워 256으로 줄였다.

## 순서
1. 프롬프트(`prompt.txt`)로 GenerateImage 한 번(50점), Generate3D 한 번(4,000 tri, 1024, 200점). 사용자 사진은 참고로만 보고 올리지 않았다.
2. Blender에서 정점 용접, 커스텀 노멀 삭제, 부드러운 셰이딩, 크기와 원점 맞춤. 원본은 `...High`로 숨겨 남겼다.
3. blender-asset-qa 통과. 원본 `ArtSource/Blend/Food/SM_Food_HamburgSteak.blend`, FBX는 `Assets/05. Art/Models/Food/`.

## 쓴 포인트
- 이미지 50 + 3D 200 = 250점.
