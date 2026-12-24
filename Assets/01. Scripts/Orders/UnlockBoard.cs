// 정산 화면 오른쪽의 해금 알림. 그날 레벨이 올라 새로 열린 메뉴와 상품, 스토리 단체의 보상 장식을 빛나는 카드로 하나씩 띄운다
using System.Collections;
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Shop;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Dosirak.Orders
{
    public class UnlockBoard : MonoBehaviour
    {
        [SerializeField] private BusinessDay day;
        [SerializeField] private ShopReputation reputation;
        [SerializeField] private ShopWindow shop;
        [SerializeField] private CustomerFlowData flow;
        [SerializeField] private CanvasGroup panel;
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text levelText;
        [Tooltip("카드 견본. 자식 빛(Image), 아이콘(RawImage), 종류와 이름(TMP)을 이름으로 찾는다.")]
        [SerializeField] private GameObject cardTemplate;
        [Tooltip("카드가 하나씩 나오는 간격과 하나가 커지는 시간(초).")]
        [SerializeField] private float cardGap = 0.12f;
        [SerializeField] private float cardSeconds = 0.25f;
        [Tooltip("카드 뒤 빛이 한 번 밝아졌다 어두워지는 시간(초)과 가장 어두울 때, 밝을 때의 세기.")]
        [SerializeField] private float glowSeconds = 1.6f;
        [SerializeField] private Vector2 glowRange = new Vector2(0.35f, 0.95f);

        private readonly List<GameObject> cards = new List<GameObject>();
        private readonly List<Image> glows = new List<Image>();
        // 오늘 아침의 레벨. 이보다 높아진 만큼이 오늘 열린 것이다.
        private int morningLevel = 1;

        private void Awake()
        {
            cardTemplate.SetActive(false);
            Hide();
        }

        private void OnEnable() => day.DayStarted += OnDayStarted;
        private void OnDisable() => day.DayStarted -= OnDayStarted;
        private void OnDayStarted() => morningLevel = reputation.Level;

        // 카드를 만들어 숨겨 둔다. rewarded는 보상을 받은 스토리이고 없으면 null이다.
        public void Prepare(StoryOrderData rewarded)
        {
            Hide();
            if (rewarded != null && rewarded.Reward != null) Add(rewarded.RewardIcon, "unlock.reward", Loc.Get(rewarded.RewardNameKey));
            foreach (var menu in flow.Menus)
                if (menu != null && IsNew(menu.UnlockLevel)) Add(menu.Icon, "unlock.menu", menu.DisplayName);
            foreach (var item in shop.Items)
                if (IsNew(item.UnlockLevel)) Add(item.Icon, "unlock.item", item.DisplayName);
            title.text = Loc.Get("unlock.title");
            levelText.gameObject.SetActive(reputation.Level > morningLevel);
            levelText.text = Loc.Get("unlock.level", reputation.Level);
        }

        public IEnumerator Reveal()
        {
            if (cards.Count == 0) yield break;
            StartCoroutine(Glow());
            for (var t = 0f; t < 1f; t += Time.unscaledDeltaTime / cardSeconds)
            {
                panel.alpha = t;
                yield return null;
            }
            panel.alpha = 1f;
            foreach (var card in cards)
            {
                StartCoroutine(Pop(card.transform));
                yield return new WaitForSecondsRealtime(cardGap);
            }
        }

        public void Hide()
        {
            StopAllCoroutines();
            panel.alpha = 0f;
            foreach (var card in cards) Destroy(card);
            cards.Clear();
            glows.Clear();
        }

        private bool IsNew(int unlockLevel) => unlockLevel > morningLevel && unlockLevel <= reputation.Level;

        private void Add(Texture icon, string kindKey, string itemName)
        {
            var card = Instantiate(cardTemplate, cardTemplate.transform.parent);
            card.transform.Find("아이콘").GetComponent<RawImage>().texture = icon;
            card.transform.Find("종류").GetComponent<TMP_Text>().text = Loc.Get(kindKey);
            card.transform.Find("이름").GetComponent<TMP_Text>().text = itemName;
            card.transform.localScale = Vector3.zero;
            card.SetActive(true);
            cards.Add(card);
            glows.Add(card.transform.Find("빛").GetComponent<Image>());
        }

        // 조금 크게 튀어나왔다가 제 크기로 돌아온다.
        private IEnumerator Pop(Transform card)
        {
            for (var t = 0f; t < 1f; t += Time.unscaledDeltaTime / cardSeconds)
            {
                card.localScale = Vector3.one * (Mathf.SmoothStep(0f, 1f, t) + 0.25f * Mathf.Sin(t * Mathf.PI));
                yield return null;
            }
            card.localScale = Vector3.one;
        }

        private IEnumerator Glow()
        {
            while (true)
            {
                var wave = 0.5f + 0.5f * Mathf.Sin(Time.unscaledTime * 2f * Mathf.PI / glowSeconds);
                foreach (var glow in glows)
                {
                    var color = glow.color;
                    color.a = Mathf.Lerp(glowRange.x, glowRange.y, wave);
                    glow.color = color;
                }
                yield return null;
            }
        }
    }
}
