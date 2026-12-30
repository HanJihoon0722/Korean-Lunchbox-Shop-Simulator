// 화투방 텔레비전. 뉴스 장면을 번갈아 띄우고, 화면 빛이 방 안에 푸르게 어른거리게 한다
using UnityEngine;

namespace Dosirak.Sutda
{
    public class DenTelevision : MonoBehaviour
    {
        [SerializeField] private Renderer screen;
        [SerializeField] private Light glow;
        [Tooltip("화면 그림의 가로와 세로 칸 수.")]
        [SerializeField] private Vector2Int cells = new Vector2Int(2, 2);
        [Tooltip("한 장면이 나오는 시간(초).")]
        [SerializeField] private float seconds = 7f;
        [Tooltip("장면마다의 빛 색. 칸 순서와 같다.")]
        [SerializeField] private Color[] colors = { Color.white };
        [Tooltip("빛이 어른거리는 폭과 빠르기.")]
        [SerializeField, Range(0f, 1f)] private float flicker = 0.35f;
        [SerializeField] private float flickerSpeed = 5f;

        private static readonly int BaseMapSt = Shader.PropertyToID("_BaseMap_ST");
        private MaterialPropertyBlock block;
        private float intensity;
        private int shown = -1;

        private void Awake()
        {
            block = new MaterialPropertyBlock();
            intensity = glow.intensity;
        }

        private void Update()
        {
            var frame = (int)(Time.time / seconds) % (cells.x * cells.y);
            if (frame != shown)
            {
                shown = frame;
                block.SetVector(BaseMapSt, new Vector4(1f / cells.x, 1f / cells.y, frame % cells.x / (float)cells.x, 1f - (frame / cells.x + 1f) / cells.y));
                screen.SetPropertyBlock(block);
                glow.color = colors[frame % colors.Length];
            }
            glow.intensity = intensity * (1f - flicker * Mathf.PerlinNoise(Time.time * flickerSpeed, 0.5f));
        }
    }
}
