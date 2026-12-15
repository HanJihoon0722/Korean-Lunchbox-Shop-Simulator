# VARCO 무말랭이 (2026-12-15)

## 만든 것
- `SM_Food_DriedRadish`: 손에 드는 한 줌. 납작하게 퍼진 더미로 6.0 x 5.8 x 1.7cm, 원점은 바닥 가운데, 4,916 삼각형. 텍스처 BC, N 1024.
- `SM_Food_DriedRadishSlot`: 사각 도시락(`SM_Pack_Lunchbox6Slot`) 상단 왼쪽 가운데 칸(왼쪽에서 두 번째). 434 삼각형, 텍스처 BC, N 512.
  - 칸 바닥 안쪽 치수(Blender 좌표). x -0.035~-0.005, y 0.028~0.069. 김치 칸과 x만 뒤집힌 자리다.
  - VARCO 원본은 x -0.034~-0.006, y 0.029~0.068, z 0.0032~0.034에 맞춰 blend 안에 `SM_Food_DriedRadishSlotHigh`로 남겼다.
  - 12 x 16 격자를 원본 윗면 높이에 맞추고 둘레만 z 0.02까지 내렸다(김치 칸과 같은 방식).
  - 원본이 둥근 더미라 칸 모서리 쪽은 구울 때 색이 비었다. 빈 자리는 가운데 무늬를 거울처럼 접어 채웠다.
- 봉지는 김치 봉지 메시(`SM_Pack_KimchiBag`, `SM_Pack_KimchiBagEmpty`)를 그대로 쓰고 인쇄만 `T_Pack_DriedRadishBag_BC`로 바꿨다. 사진은 `01_image_hand.png`를 흰 배경만 지워 오렸다.
- 아이콘 `T_Icon_DriedRadish`도 `01_image_hand.png`에서 오렸다.

## 순서
1. 사용자 사진(`00_reference_user.png`)을 176 x 170 JPEG로 줄여 `upload_image`.
2. 프롬프트 두 개(`prompt.txt`)로 GenerateImage 두 번(각 50점). 결과는 `01_image_slot.png`, `01_image_hand.png`.
3. Generate3D 두 번(polygonCount 4000, tri, 1024, 각 200점). 결과는 `02_mesh_slot_raw.glb`, `02_mesh_hand_raw.glb`.
4. Blender에서 정점 용접, 커스텀 노멀 삭제, 부드러운 셰이딩, 크기와 원점 맞춤.
5. blender-asset-qa 통과. 한 줌은 "겹친 뒷면 5쌍" 경고, 칸 모양은 "바닥이 z=0이 아님"(의도, 칸 높이) 경고만 남았다.
6. 원본 `ArtSource/Blend/Food/SM_Food_DriedRadish.blend`, FBX는 `Assets/05. Art/Models/Food/`.

## 쓴 포인트
- 이미지 50 x 2 + 3D 200 x 2 = 500점.
