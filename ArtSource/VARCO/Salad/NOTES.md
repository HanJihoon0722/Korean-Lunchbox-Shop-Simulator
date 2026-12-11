# VARCO 양배추 샐러드 (2026-12-11)

## 만든 것
- `SM_Food_CabbageSalad`: 손에 드는 한 칸 분량 덩어리. 가로 5cm, 높이 3.1cm, 원점은 바닥 가운데, 4,792 삼각형.
- `SM_Food_CabbageSaladSlot`: 사각 도시락(`SM_Pack_Lunchbox6Slot`) 상단 오른쪽 끝 샐러드 칸을 채운 모양. 4,712 삼각형.
  - 원점은 도시락 원점(바닥 가운데)이다. 밥 모양(`SM_Food_RiceLunchbox`)과 같은 방식이다.
  - 칸 바닥 안쪽 치수(Blender 좌표). x 0.0448~0.0890, y 0.0280~0.0690, 바닥 z 0.0032, 칸막이 위 z 0.0336.
  - 모양은 1mm 여유를 두고 x 0.0458~0.0880, y 0.0290~0.0680, z 0.0032~0.0350에 맞췄다. 둥근 모서리(반지름 4mm) 밖으로 나간 정점은 안으로 밀었다.
- 텍스처는 BC와 N 모두 1024다. VARCO의 N은 2048이라 1024로 줄였다.

## 순서
1. 사용자 사진(`00_reference_user.png`)을 JPEG로 바꿔 `upload_image`로 올렸다.
2. 프롬프트 두 개(`prompt.txt`)로 GenerateImage 두 번(각 50점). 결과는 `01_image_slot.png`, `01_image_hand.png`.
3. Generate3D 두 번(polygonCount 4000, tri, 1024, 각 200점). 결과는 `02_mesh_slot_raw.glb`, `02_mesh_hand_raw.glb`. 약 3분 걸렸다.
4. Blender에서 정점 용접, 커스텀 노멀 삭제, 부드러운 셰이딩, 크기와 원점 맞춤. 삼각형은 VARCO 결과 그대로(5k 이하) 썼다.
5. blender-asset-qa 통과. 칸 모양은 "바닥이 z=0이 아님"(의도, 칸 바닥 높이) 과 "겹친 뒷면 4쌍" 경고만 있다.
6. 원본 `ArtSource/Blend/Food/SM_Food_CabbageSalad.blend`, FBX는 `Assets/05. Art/Models/Food/`.

## 쓴 포인트
- 이미지 50 x 2 + 3D 200 x 2 = 500점.

## 고친 점
- VARCO 텍스처가 사진보다 노랗고 갈색이었다(평균 RGB 215,182,137). Unity에서 노란 갈색 화소만 크림색 쪽으로 60% 옮겼다(평균 213,191,155). 분홍 맛살 화소는 그대로 두었다. `.blend`에 묶인 텍스처는 고치기 전 원본이다.
- 처음 테이블에 놓은 도시락이 상판(0.900m)보다 1cm 낮게 박혀 칸 바닥이 비쳐 보였다. 0.900m로 올렸다.

## 화면
- `screens/` 01~09. 03은 사각 도시락 샐러드 칸, 04는 도시락 설명 패널, 07은 봉지 설명 패널, 09는 선반 상자.

## 2차: 낱개 모양을 납작하게 (2026-12-11)
- 봉지와 트레이에 담긴 낱개가 둥근 덩어리라 공처럼 보였다. 칸 모양은 그대로 두고 낱개 `SM_Food_CabbageSalad`만 Blender에서 눌러 폈다(포인트 사용 없음).
- 가로 x1.38, 세로 x1.28, 높이 x0.45로 바꾸고, 둘레가 둥근 원이 되지 않게 각도에 따라 반지름을 +-14% 출렁이게 했다. 결과 6.7 x 6.6 x 1.7cm, 4,792 삼각형.
- 눌러 펴면서 가는 가닥끼리 겹친 면(z-fighting)이 생겨, 겹친 면만 법선 방향으로 0.7mm씩 띄우고 바닥 아래로 내려간 정점은 바닥에 맞췄다. blender-asset-qa 오류와 경고 없이 통과.
- 아이콘 `T_Icon_CabbageSalad`도 납작한 모양으로 다시 찍었다.
- 샐러드 봉지는 봉지 안쪽에 맞춰 `spreadArea` 0.21 x 0.165, `pieceScale` 0.75로 바꿨다. 화면은 `screens/12_flat_salad_bags.png`, `13_bags_side.png`.
