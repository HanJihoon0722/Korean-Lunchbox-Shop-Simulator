# VARCO 3D 가라아게 테스트 기록

2026-12-11. NC AI VARCO 공모전용 AI 활용 사례 첫 테스트다. 이미 게임에 있는 `SM_Food_Karaage`(Blender로 직접 만든 모델)와 같은 음식을 VARCO 3D로 만들어 비교했다.

## 흐름

VARCO 3D MCP 플로(`6f412a20-78e7-4049-911d-1927671ece50`)에 노드 3개를 이었다.

1. TextInput: 프롬프트 (`prompt.txt`)
2. GenerateImage: 모델 `gpt-image-2.5-flare`(작업 공간 기본값), 1:1, 1장
3. Generate3D: polygonCount 6000, topology tri, textureSize 1024, 나머지 기본값

## 비용

| 단계 | 포인트 |
|---|---|
| GenerateImage | 50 |
| Generate3D | 200 |
| 합계 | 250 |

요금제는 CREATOR. 시작 전 안내한 220점은 이미지 단가를 20점으로 본 값이었는데, 실제 이미지 모델이 50점이라 30점 더 들었다.

## 걸린 시간 (작업 PC 시계 기준)

| 구간 | 시각 | 걸린 시간 |
|---|---|---|
| 시작 (플로 만들기) | 18:58:49 | |
| 이미지 생성 끝 | 18:59 대 | 1분 안쪽 |
| 3D 생성 시작에서 GLB 받기까지 | 19:00 ~ 19:02:22 | 약 2분 30초 |
| Blender 정리, QA, FBX 내보내기 | 19:02:29 ~ 19:03:27 | 약 1분 |
| Unity 들여오기와 비교 스크린샷 | 19:03:30 ~ 19:06:03 | 약 2분 30초 |
| 전체 | | 약 7분 |

## 원본 파일

- `01_image_gpt-image-2.5-flare.png`: 생성된 레퍼런스 이미지 (1024)
- `02_mesh_varco_raw.glb`: VARCO 3D가 만든 원본 그대로 (8.1MB)

원본 상태: 한 오브젝트, 삼각형 7,156개, 크기 약 0.96 x 0.99 x 0.61 (단위 없이 1 크기로 맞춰 나옴), 원점 가운데, 베이스 컬러 1024 + 노멀 2048, UV 펼침 있음(겹침 0.02%). UV 이음매마다 정점이 갈라져 있어 중복 정점 2,595개, 섬 341개, 경계 모서리 5,200개.

## Blender 정리 (고친 점)

- 긴 축이 X가 되게 Z축 90도 돌림 (기존 가라아게와 같은 방향)
- 크기: 가로 긴 쪽을 9.5cm에 맞춰 균등 축소 (0.0956배). 결과 9.5 x 9.2 x 5.85cm
- 원점을 바닥 가운데로, 변환 적용(스케일 1)
- UV 이음매에서 갈라진 정점 용접(거리 0.000001, UV는 그대로 유지): 정점 6,503개에서 3,580개, 섬 341개에서 1개, 닫힌 메시가 됨
- glTF 커스텀 노멀 지우고 부드러운 셰이딩
- 노멀맵 2048에서 1024로 줄임
- Roughness 0.75 (아트 가이드 튀김옷 0.70~0.85), Metallic 0
- 이름: `SM_Food_KaraageVarco`, `M_Food_KaraageVarco`, `T_Food_KaraageVarco_BC`, `T_Food_KaraageVarco_N`
- 익힘 색 대응용 흑백 텍스처 `T_Food_KaraageVarco_BCGray` 추가 (아래 참고)
- blender-asset-qa (game 프로필): 통과, 오류 0, 경고 0 (용접 전에는 중복 정점 경고 1개)

결과 파일: `ArtSource/Blend/Food/SM_Food_KaraageVarco.blend`, `Assets/05. Art/Models/Food/SM_Food_KaraageVarco.fbx`(unity 프리셋, 493KB), 텍스처와 머티리얼은 `Assets/07. Materials/Food/`.

## 익힘 색 문제

기존 가라아게는 흑백 텍스처 `T_Food_Karaage_BC`에 `CP_Karaage`의 덜 익음/잘 익음/탐 머티리얼 색을 곱해서 상태를 보여 준다. VARCO 텍스처는 이미 황금색으로 구워져 있어서 그대로 쓰면 "덜 익음"도 주황색으로 보인다 (`screens/03_lineup.png` 맨 아래 줄). 그래서 VARCO 베이스 컬러에서 밝기만 뽑은 흑백 텍스처를 따로 만들었고, 이것을 쓰면 기존 익힘 머티리얼 방식 그대로 색이 바뀐다 (가운데 줄).

## 기존 모델과 비교

| | 기존 SM_Food_Karaage | VARCO SM_Food_KaraageVarco |
|---|---|---|
| 만든 방법 | Blender MCP로 직접 | VARCO 3D 생성 후 Blender 정리 |
| 변형 | 5개 | 1개 |
| 삼각형 | 조각당 3,888 | 7,156 |
| 크기 (예: 03번) | 9.2 x 7.3 x 4.3cm | 9.5 x 9.2 x 5.85cm |
| 텍스처 | 흑백 BC 512 + 노멀 (타일 느낌) | BC 1024 + 노멀 1024 (형태에 맞게 구운 것) |
| 모양 | 납작하고 매끈한 덩어리 | 동글고 울퉁불퉁한 튀김옷 알갱이가 큼 |

스크린샷 (`screens/`)
- `03_lineup.png`: 줄 세우기. 화면 왼쪽부터 탐, 잘 익음, 덜 익음. 위 줄 기존, 가운데 VARCO 흑백+익힘 색, 아래 VARCO 원래 색+익힘 색, 가운데 줄 맨 왼쪽은 VARCO 원래 머티리얼
- `04_fryer_v2.png`: 튀김기 바구니. 가운데 VARCO, 오른쪽 기존
- `05_warmer.png`: 워머. 위 트레이 VARCO, 아래 트레이 기존

비교 장면은 Main 씬에 임시로 놓고 찍은 뒤 저장하지 않고 다시 열었다. `ID_Chicken`의 모델은 바꾸지 않았다.

## 남은 판단

- 교체 여부 (사용자 결정)
- 교체한다면 변형 1개만으로 충분한지, VARCO로 몇 개 더 만들지
- VARCO 쪽이 높이가 1.5cm 정도 더 높다. 균등 축소를 유지할지, 높이를 기존에 맞춰 눌러 줄지
