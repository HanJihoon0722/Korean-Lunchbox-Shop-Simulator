# VARCO 배달 스쿠터 (2026-12-24)

- 원본은 `scooter.glb`, 기본색은 `scooter_basecolor.png`, 문장은 `prompt.txt`다. 사용자가 준 사진은 올리지 않았고, 실제 상표는 넣지 않았다.
- `ArtSource/Blend/Vehicles/build_scooter.py`로 7,599 삼각형까지 줄이고, 앞뒤 바퀴 테를 나누고, 음식 통과 뚜껑, 휴대폰 거치대를 더했다. 결과는 `Assets/05. Art/Models/Vehicles/SM_Veh_Scooter.fbx`다.
- 몸체 색 여섯 가지와 음식 통 무늬는 `ArtSource/Blend/Characters/_rider_textures.py`에 `scooter_basecolor.png`를 넘겨 만든다(numpy와 Pillow가 있는 Python 3.13).
- 쓴 포인트는 이미지 50 + 3D 200 = 250점이다.
