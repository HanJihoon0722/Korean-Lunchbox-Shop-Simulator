// 왼쪽 위 가진 돈 아래에서 오간 돈을 띄우는 글자. 내려가면서 옅어지고 사라진다
using System.Collections;
using Dosirak.Shop;
using TMPro;
using UnityEngine;

namespace Dosirak.Player
{
    [RequireComponent(typeof(TMP_Text))]
    public class MoneyFloat : MonoBehaviour
    {
        [SerializeField] private float seconds = 2.2f;
        [Tooltip("내려가는 거리(캔버스 단위).")]
        [SerializeField] private float drop = 60f;
        [Tooltip("옅어지기 시작하는 때(0~1).")]
        [SerializeField, Range(0f, 1f)] private float fadeFrom = 0.4f;
        [SerializeField] private Color gainColor = new Color(0.18f, 0.45f, 0.24f);
        [SerializeField] private Color lossColor = new Color(0.86f, 0.16f, 0.12f);

        private TMP_Text text;
        private Vector2 home;

        private void Awake()
        {
            text = GetComponent<TMP_Text>();
            home = text.rectTransform.anchoredPosition;
            text.alpha = 0f;
        }

        public void Show(int amount)
        {
            StopAllCoroutines();
            text.text = (amount < 0 ? "-" : "+") + Wallet.Format(Mathf.Abs(amount));
            text.color = amount < 0 ? lossColor : gainColor;
            StartCoroutine(Float());
        }

        private IEnumerator Float()
        {
            for (var t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                text.rectTransform.anchoredPosition = home + Vector2.down * (drop * t);
                text.alpha = 1f - Mathf.InverseLerp(fadeFrom, 1f, t);
                yield return null;
            }
            text.alpha = 0f;
        }
    }
}
