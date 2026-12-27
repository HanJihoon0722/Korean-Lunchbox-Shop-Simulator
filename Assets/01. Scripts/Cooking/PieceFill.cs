// 반찬 트레이와 재료 트레이의 제육볶음처럼 낱개를 하나씩 보이지 않고, 남은 양만큼 높이가 오르내리는 반찬 덩어리 하나로 보이는 컴포넌트
using System.Collections.Generic;
using Dosirak.Data;
using UnityEngine;

namespace Dosirak.Cooking
{
    // PieceContainer가 낱개를 넣고 뺄 때마다 Show를 부른다. 목록에 있는 종류의 낱개는 용기가 숨긴다.
    public class PieceFill : MonoBehaviour
    {
        [System.Serializable]
        private struct KindLook
        {
            public ItemData kind;
            public Material material;
        }

        [Tooltip("반찬 덩어리. 원점은 윗면 가장자리 높이이고 아래로 벽 안쪽에 숨는 치마가 있다.")]
        [SerializeField] private MeshRenderer fill;
        [Tooltip("종류마다 덩어리에 입힐 머티리얼. 목록에 없는 종류는 덩어리를 보이지 않는다.")]
        [SerializeField] private List<KindLook> looks = new List<KindLook>();
        [Tooltip("1개 들었을 때 덩어리 원점 높이(m, 용기 기준).")]
        [SerializeField] private float emptyHeight = 0.003f;
        [Tooltip("가득 찼을 때 덩어리 원점 높이(m, 용기 기준).")]
        [SerializeField] private float fullHeight = 0.082f;
        [Tooltip("용기 벽 윗끝 높이(m). 벽이 아래로 좁아지는 만큼 덩어리 가로세로를 줄이는 기준이다.")]
        [SerializeField] private float wallTop = 0.095f;
        [Tooltip("바닥 높이에서 덩어리 가로세로 배율. 벽 윗끝에서는 1이다.")]
        [SerializeField] private float bottomScale = 0.94f;
        [Tooltip("이 높이(m)보다 낮으면 덩어리를 위아래로 눌러 치마가 용기 바닥 밖으로 나가지 않게 한다.")]
        [SerializeField] private float flattenBelow = 0.02f;

        public bool Handles(ItemData kind) => MaterialFor(kind) != null;

        public void Show(ItemData kind, int count, int capacity)
        {
            var material = MaterialFor(kind);
            var visible = count > 0 && material != null;
            fill.enabled = visible;
            if (!visible) return;
            fill.sharedMaterial = material;
            var t = capacity > 1 ? (count - 1) / (float)(capacity - 1) : 1f;
            var height = Mathf.Lerp(emptyHeight, fullHeight, Mathf.Clamp01(t));
            var widthScale = Mathf.Lerp(bottomScale, 1f, Mathf.Clamp01(height / wallTop));
            var heightScale = Mathf.Clamp(height / flattenBelow, 0.15f, 1f);
            var ft = fill.transform;
            ft.localPosition = new Vector3(0f, height, 0f);
            ft.localScale = new Vector3(widthScale, heightScale, widthScale);
        }

        private Material MaterialFor(ItemData kind)
        {
            if (kind == null) return null;
            foreach (var look in looks)
                if (look.kind == kind) return look.material;
            return null;
        }
    }
}
