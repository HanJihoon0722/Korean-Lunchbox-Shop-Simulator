# 사장 차량 경밴 (VARCO 3D)

- 00_reference_user.png: 사용자가 준 참고 사진(흰 경밴).
- 01_image.png: GenerateImage(gpt-image-2.5-flare, 4:3) 결과. 프롬프트는 prompt.txt. 로고, 글자, 번호판 없이 민트와 진청록 줄무늬만 넣었다.
- 02_mesh_raw.glb: Generate3D(tri, 8000면, 텍스처 2048, PBR 없음) 원본.

## Blender 정리
1. 길이(Y)를 3.49m로 맞춰 균일 배율, 배율 적용.
2. 0.5mm 안의 점 합치기, 사용자 법선 지우기, 40도 기준 부드럽게.
3. 원점을 바닥 가운데로. 앞(헤드라이트)이 -Y.
4. 떠 있던 작은 조각 2개(7, 9점) 삭제, UV 넓이 0인 면 1개와 세 면이 붙은 모서리 2개 정리.
5. 오른쪽 뒷바퀴 덩어리(130점)가 몸체에서 3cm 떨어져 있어 몸체에 닿게 옮김.
6. blender-asset-qa 통과(오류, 경고 없음). 8128면, 1.85 x 3.49 x 2.01m(거울 포함).

## 결과
- ArtSource/Blend/Vehicles/SM_Veh_MicroVan.blend
- Assets/05. Art/Models/Vehicles/SM_Veh_MicroVan.fbx
- Assets/07. Materials/Vehicles/T_Veh_MicroVan_BC.png, T_Veh_MicroVan_N.png
