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

## Blender로 다시 만들기 (게임에 쓰는 모델)
VARCO 메시는 표면이 찌그러져 보여서, VARCO 모델을 참고 삼아 Blender에서 같은 비율로 깨끗하게 다시 만들었다. 만든 스크립트는 `ArtSource/Blend/Vehicles/build_microvan.py`(VanWork 장면에서 실행)이고, 결과 blend 안에 참고용 VARCO 메시(`REF_SM_Veh_MicroVan_Varco`)를 함께 저장했다.
- 몸체: 옆 윤곽을 폭 1.56m로 밀어 내고, 앞에서 보면 위로 갈수록 좁아지도록 헤드라이트 위(0.95m)부터 지붕까지 한쪽 17cm씩 좁혔다. 지붕 둘레와 앞 세로 모서리는 14cm로 둥글리고 나머지는 3cm 베벨. 바퀴 구멍은 불리언.
- 부품: 앞유리, 옆 창 2장, 뒷문 창 2장, 문 틈 선, 민트와 진청록 줄무늬, 손잡이, 앞뒤 범퍼, 헤드라이트, 깜빡이, 꼬리등, 거울, 와이퍼, 바퀴 4개(휠캡, 차축).
- 색은 32px 팔레트 텍스처(`T_Veh_MicroVan_BC`, 8px 칸 11색) 한 장. 재질은 차체(`M_Veh_MicroVan`)와 유리(`M_Veh_MicroVan_Glass`, 매끈함 0.9) 둘.
- Weighted Normal로 큰 면을 평평하게 음영 처리.
- blender-asset-qa 통과. 6572면, 1.72 x 3.62 x 1.95m. 받아들인 경고는 UV 겹침(팔레트 칸에 모아서), 평평한 n-gon, 부품끼리 맞닿아 숨은 면.

## 결과
- ArtSource/Blend/Vehicles/SM_Veh_MicroVan.blend
- Assets/05. Art/Models/Vehicles/SM_Veh_MicroVan.fbx
- Assets/07. Materials/Vehicles/T_Veh_MicroVan_BC.png, M_Veh_MicroVan.mat, M_Veh_MicroVan_Glass.mat
