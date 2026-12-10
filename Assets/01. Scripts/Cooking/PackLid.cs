// 물티슈 상자처럼 처음 한 번 E로 뚜껑을 없애 여는 포장 상자. 열기 전에는 안의 것을 꺼내지 못하고, 연 뒤에는 다시 닫지 않는다
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Cooking
{
    public class PackLid : MonoBehaviour, IInteractable
    {
        [Tooltip("처음에 덮여 있다가 열면 사라지는 뚜껑.")]
        [SerializeField] private Transform lid;
        [Tooltip("켜져 있으면 처음부터 뚜껑 없이 열린 채로 시작한다.")]
        [SerializeField] private bool startsOpen;
        [Tooltip("뚜껑이 떠오르며 작아져 사라지는 데 걸리는 시간(초).")]
        [SerializeField] private float vanishSeconds = 0.25f;
        [Tooltip("사라지는 동안 뚜껑이 떠오르는 높이(m).")]
        [SerializeField] private float liftHeight = 0.05f;

        private float timer = -1f;
        private Vector3 startPosition;
        private Vector3 startScale;

        public bool Open { get; private set; }
        public string UseLabel => Open ? "" : Loc.Get("box.open");

        private void Awake()
        {
            if (!startsOpen) return;
            Open = true;
            lid.gameObject.SetActive(false);
        }

        public void Use()
        {
            if (Open) return;
            Open = true;
            timer = 0f;
            startPosition = lid.localPosition;
            startScale = lid.localScale;
        }

        private void Update()
        {
            if (timer < 0f) return;
            timer += Time.deltaTime;
            var t = vanishSeconds > 0f ? Mathf.Clamp01(timer / vanishSeconds) : 1f;
            lid.localPosition = startPosition + Vector3.up * (liftHeight * t);
            lid.localScale = startScale * (1f - t * t);
            if (t < 1f) return;
            lid.gameObject.SetActive(false);
            timer = -1f;
        }
    }
}
