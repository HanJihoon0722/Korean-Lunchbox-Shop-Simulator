# VARCO 마카로니 샐러드 (2026-12-15)

## 만든 것
- `SM_Food_Macaroni`: 손에 들거나 봉지, 트레이에 담기는 납작한 한 줌. 6 x 5.8 x 1.7cm(무말랭이 한 줌과 같은 크기), 원점은 바닥 가운데, 4,044 삼각형. 텍스처는 VARCO 결과 그대로(BC 1024, N 2048) 쓴다.
- `SM_Food_MacaroniSlot`: 사각 도시락 상단 맨 왼쪽 칸(밥 칸이 하단 왼쪽에 오게 놓고 본 방향) 모양. 472 삼각형.
  - 원점은 도시락 원점이다. 칸 바닥 안쪽(Blender) x -0.089~-0.044, y 0.028~0.069에 1mm 여유를 두었다.
  - VARCO 덩어리(`SM_Food_MacaroniSlotHigh`)를 칸 크기로 맞춘 뒤 15 x 14 높이 격자를 위에서 쏘아 내려 만들고 둘레에 z 0.02까지 치마를 둘렀다. 색과 노멀은 512로 구웠다(`T_Food_MacaroniSlot_BC/N`).
- 봉지 인쇄 `T_Pack_MacaroniBag_BC`: 글씨 없이 아래쪽 주황 띠와 노란 점, 가운데 마카로니 사진(`01_image_hand.png` 조각 셋을 이어 붙임), 위쪽 빨간 띠와 흰 리본. 참고 봉지(`00_reference_bag.png`)의 상표 글씨와 로고는 쓰지 않았다.
- 아이콘 `T_Icon_Macaroni`: `01_image_hand.png`의 배경을 지워 256으로 줄였다.

## 순서
1. 사용자 사진(`00_reference_user.png`)을 올리고 프롬프트 두 개(`prompt.txt`)로 GenerateImage 두 번, Generate3D 두 번(4000 tri, 1024).
2. Blender에서 정점 용접, 커스텀 노멀 삭제, 부드러운 셰이딩, 크기와 원점 맞춤. blender-asset-qa 통과(칸 모양의 "바닥이 z=0이 아님"은 의도).
3. 원본 `ArtSource/Blend/Food/SM_Food_Macaroni.blend`, FBX는 `Assets/05. Art/Models/Food/`.

## 쓴 포인트
- 이미지 50 x 2 + 3D 200 x 2 = 500점.

## 봉지 사진의 햄과 파슬리 줄이기 (2026-12-15)
- 봉지 사진에 햄(분홍)과 파슬리(초록)가 너무 많아 징그러워 보였다. 조각을 색으로 찾아 85%를 지우고 15%만 사진 영역 안에서 서로 멀리 떨어지게 남겼다(`_thin_toppings.py`). 지운 자리는 둘레 마카로니 색으로 메웠다. 노란 계란과 옥수수는 그대로 두었다. 포인트는 쓰지 않았다.
- 결과 사진은 `03_bag_photo_sparse.png`이고, 봉지 인쇄는 이 사진으로 `_bag_print.py`가 만든다.
- 손에 드는 한 줌과 도시락 칸 모델의 텍스처는 바꾸지 않았다.
