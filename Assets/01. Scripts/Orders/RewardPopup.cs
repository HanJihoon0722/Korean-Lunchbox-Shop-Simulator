// 손님 결과가 정해지면 손님 얼굴 옆에 받은 돈과 바뀐 별점을 띄워 위로 떠오르며(이즈인) 흐려져 사라지게 하는 HUD 표시
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Shop;
using Dosirak.Texts;
using TMPro;
using UnityEngine;

namespace Dosirak.Orders
{
    public class RewardPopup : MonoBehaviour
    {
        [SerializeField] private CustomerSpawner spawner;
        [SerializeField] private ShopReputation reputation;
        [SerializeField] private Camera cam;
        [Tooltip("떠오르기 한 개의 본보기(꺼 둔다). 자식에 돈 글자 Money, 별점 글자 Rating이 있다.")]
        [SerializeField] private RectTransform template;
        [Tooltip("손님 발밑에서 얼굴까지의 높이(m).")]
        [SerializeField] private float faceHeight = 1.6f;
        [Tooltip("얼굴에서 화면 오른쪽으로 떨어뜨리는 거리(m).")]
        [SerializeField] private float sideOffset = 0.35f;
        [Tooltip("다 떠오를 때까지 올라가는 거리(캔버스 픽셀).")]
        [SerializeField] private float riseDistance = 120f;
        [SerializeField] private float seconds = 1.6f;
        [Tooltip("이 비율(0~1)만큼 지난 뒤부터 흐려진다.")]
        [SerializeField, Range(0f, 1f)] private float fadeFrom = 0.45f;
        [SerializeField] private Color gainColor = new Color(1f, 0.86f, 0.3f);
        [SerializeField] private Color lossColor = new Color(1f, 0.38f, 0.32f);

        [Tooltip("주문을 제대로 받은 손님이 돈을 낼 때 나는 소리. 주방 안에서도 들리게 카메라 자리에서 튼다.")]
        [SerializeField] private SoundData moneySound;

        private class Popup
        {
            public RectTransform Rect;
            public CanvasGroup Group;
            public Vector3 Anchor;
            public float Time;
        }

        private readonly List<Popup> popups = new List<Popup>();
        private RectTransform area;

        private void Awake()
        {
            area = (RectTransform)template.parent;
            template.gameObject.SetActive(false);
        }

        private void OnEnable() => spawner.Spawned += Watch;
        private void OnDisable() => spawner.Spawned -= Watch;

        private void Watch(OrderCustomer customer) => customer.Finished += Show;

        private void Show(OrderCustomer customer, ServeResult result)
        {
            var paid = result == ServeResult.Success || result == ServeResult.Cold;
            var won = 0;
            if (paid)
                foreach (var menu in customer.Order) won += menu.Price;
            if (result == ServeResult.Success && moneySound != null) moneySound.Play(cam.transform.position);
            ShowAt(customer.transform.position + Vector3.up * faceHeight + cam.transform.right * sideOffset, won);
        }

        // anchor(월드) 자리에서 받은 돈(0이면 돈 줄 없이)과 방금 바뀐 별점을 띄운다. 놓친 배달 주문은 포스기 자리에서 띄운다.
        public void ShowAt(Vector3 anchor, int won)
        {
            var rect = Instantiate(template, area);
            rect.gameObject.SetActive(true);
            var money = rect.Find("Money").GetComponent<TMP_Text>();
            money.gameObject.SetActive(won > 0);
            money.text = Loc.Get("popup.money", Wallet.Format(won));
            var change = reputation != null ? reputation.LastChange : 0f;
            var rating = rect.Find("Rating").GetComponent<TMP_Text>();
            rating.text = Loc.Get("popup.rating", (change >= 0f ? "+" : "") + change.ToString("0.00"));
            rating.color = change >= 0f ? gainColor : lossColor;
            var group = rect.GetComponent<CanvasGroup>();
            if (group == null) group = rect.gameObject.AddComponent<CanvasGroup>();
            popups.Add(new Popup { Rect = rect, Group = group, Anchor = anchor });
            Place(popups[popups.Count - 1]);
        }

        private void LateUpdate()
        {
            for (var i = popups.Count - 1; i >= 0; i--)
            {
                var p = popups[i];
                p.Time += Time.deltaTime;
                if (p.Time >= seconds)
                {
                    Destroy(p.Rect.gameObject);
                    popups.RemoveAt(i);
                    continue;
                }
                Place(p);
            }
        }

        // 손님 얼굴 옆 화면 자리에서, 흐른 시간만큼 이즈인으로 떠오르고 뒤쪽 시간 동안 흐려진다.
        private void Place(Popup p)
        {
            var t = Mathf.Clamp01(p.Time / seconds);
            var screen = cam.WorldToScreenPoint(p.Anchor);
            // 카메라 뒤로 가면 숨긴다. 캔버스는 화면 오버레이라 카메라 없이 좌표를 바꾼다. 본보기는 area 가운데에 앵커를 둔다.
            var local = Vector2.zero;
            var visible = screen.z > 0f && RectTransformUtility.ScreenPointToLocalPointInRectangle(area, screen, null, out local);
            p.Rect.gameObject.SetActive(visible);
            if (!visible) return;
            p.Rect.anchoredPosition = local + Vector2.up * (riseDistance * t * t);
            p.Group.alpha = t <= fadeFrom ? 1f : 1f - (t - fadeFrom) / (1f - fadeFrom);
        }
    }
}
