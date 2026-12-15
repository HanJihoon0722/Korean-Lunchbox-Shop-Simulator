# VARCO 김치 (2026-12-15)

## 만든 것
- `SM_Food_Kimchi`: 손에 드는 한 줌. 납작하게 퍼진 더미로 6.0 x 5.8 x 1.7cm, 원점은 바닥 가운데, 4,878 삼각형.
- `SM_Food_KimchiSlot`: 사각 도시락(`SM_Pack_Lunchbox6Slot`) 상단 오른쪽 가운데 칸을 채운 모양. 4,732 삼각형.
  - 원점은 도시락 원점(바닥 가운데)이다. 샐러드 칸 모양과 같은 방식이다.
  - 칸 바닥 안쪽 치수(Blender 좌표). x 0.0050~0.0350, y 0.0280~0.0690, 바닥 z 0.0032, 칸막이 위 z 0.0336.
  - 모양은 1mm 여유를 두고 x 0.0060~0.0340, y 0.0290~0.0680, z 0.0032~0.0340에 맞췄다.
  - VARCO 결과가 둥근 달걀형이라 칸 모서리가 비어 보였다. 높이 띠마다 둘레를 칸의 둥근 사각형(모서리 반지름 4mm)까지 펴고, 위쪽 40%는 안으로 조금 둥글게 좁혔다.
- 텍스처는 BC와 N 모두 1024다. VARCO의 N은 2048이라 1024로 줄였다.

## 순서
1. 사용자 사진(`00_reference_user.png`, 51 x 71)을 4배로 키워 JPEG로 `upload_image`.
2. 프롬프트 두 개(`prompt.txt`)로 GenerateImage 두 번(각 50점). 결과는 `01_image_slot.png`, `01_image_hand.png`.
3. Generate3D 두 번(polygonCount 4000, tri, 1024, 각 200점). 결과는 `02_mesh_slot_raw.glb`, `02_mesh_hand_raw.glb`.
4. Blender에서 정점 용접, 커스텀 노멀 삭제, 부드러운 셰이딩, 크기와 원점 맞춤.
5. blender-asset-qa. 한 줌은 겹친 면 1쌍을 법선 방향으로 0.7mm 띄워 통과. 둘 다 "겹친 뒷면" 경고만 남았다(샐러드와 같이 받아들임). 칸 모양은 "바닥이 z=0이 아님"(의도, 칸 바닥 높이) 경고도 있다.
6. 원본 `ArtSource/Blend/Food/SM_Food_Kimchi.blend`, FBX는 `Assets/05. Art/Models/Food/`.

## 쓴 포인트
- 이미지 50 x 2 + 3D 200 x 2 = 500점.

## 불투명 봉지 (2026-12-15)
- 투명 봉지에 김치 한 줌이 몰려 보이는 것이 보기 싫다는 의견으로 인쇄 봉지로 바꿨다.
- `SM_Pack_KimchiBag`, `SM_Pack_KimchiBagEmpty`는 지단 봉지 메시를 복사해 위에서 내려다본 평면 UV를 새로 줬다(앞뒤 같은 인쇄, 원본 `ArtSource/Blend/Packaging/SM_Pack_KimchiBag.blend`). 봉합 날개 쪽이 그림의 위다.
- 인쇄 `T_Pack_KimchiBag_BC`는 `01_image_hand.png`의 김치를 가장자리 흰 배경만 지워 오려 붙였다. 글씨는 없다.

## 칸 모양 줄임 (2026-12-15)
- 칸 모양은 작고 위에서만 보여 삼각형 500개 아래로 다시 만들었다. VARCO 원본은 blend 안에 `...SlotHigh`로 남기고, 윗면 높이를 따른 격자와 짧은 치마로 바꿨다. 색과 노멀은 원본에서 512로 구웠다.
