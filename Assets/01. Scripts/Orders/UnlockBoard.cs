// 정산 화면 오른쪽의 해금 알림. 그날 레벨이 올라 새로 열린 메뉴와 재료, 스토리 단체의 보상 장식을 묶음별로 나눠 아이콘과 흰 글씨로 하나씩 띄운다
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
        // 제목 하나와 그 아래 줄들. 열린 것이 없으면 통째로 끈다.
        [System.Serializable]
        private class Section
        {
            public GameObject root;
            public TMP_Text title;
            public Transform rows;
        }

        [SerializeField] private BusinessDay day;
        [SerializeField] private ShopReputation reputation;
        [SerializeField] private ShopWindow shop;
        [SerializeField] private CustomerFlowData flow;
        [SerializeField] private CanvasGroup panel;
        [SerializeField] private Section menuSection;
        [SerializeField] private Section itemSection;
        [SerializeField] private Section rewardSection;
        [Tooltip("줄 견본. 자식 아이콘(RawImage)과 이름(TMP)을 이름으로 찾는다.")]
        [SerializeField] private GameObject rowTemplate;
        [Tooltip("줄이 하나씩 나오는 간격과 하나가 나타나는 시간(초).")]
        [SerializeField] private float rowGap = 0.08f;
        [SerializeField] private float rowSeconds = 0.2f;

        private readonly List<CanvasGroup> rows = new List<CanvasGroup>();
        // 오늘 아침의 레벨. 이보다 높아진 만큼이 오늘 열린 것이다.
        private int morningLevel = 1;

        private void Awake()
        {
            rowTemplate.SetActive(false);
            Hide();
        }

        private void OnEnable() => day.DayStarted += OnDayStarted;
        private void OnDisable() => day.DayStarted -= OnDayStarted;
        private void OnDayStarted() => morningLevel = reputation.Level;

        // 줄을 만들어 숨겨 둔다. rewarded는 보상을 받은 스토리이고 없으면 null이다.
        public void Prepare(StoryOrderData rewarded)
        {
            Hide();
            foreach (var menu in flow.Menus)
                if (menu != null && IsNew(menu.UnlockLevel)) Add(menuSection, menu.Icon, menu.DisplayName);
            foreach (var item in shop.Items)
                if (IsNew(item.UnlockLevel)) Add(itemSection, item.Icon, item.DisplayName);
            if (rewarded != null && rewarded.Reward != null) Add(rewardSection, rewarded.RewardIcon, Loc.Get(rewarded.RewardNameKey));
            menuSection.title.text = Loc.Get("unlock.menus");
            itemSection.title.text = Loc.Get("unlock.items");
            rewardSection.title.text = Loc.Get("unlock.reward");
        }

        public IEnumerator Reveal()
        {
            if (rows.Count == 0) yield break;
            for (var t = 0f; t < 1f; t += Time.unscaledDeltaTime / rowSeconds)
            {
                panel.alpha = t;
                yield return null;
            }
            panel.alpha = 1f;
            foreach (var row in rows)
            {
                StartCoroutine(Show(row));
                yield return new WaitForSecondsRealtime(rowGap);
            }
        }

        public void Hide()
        {
            StopAllCoroutines();
            panel.alpha = 0f;
            foreach (var row in rows) Destroy(row.gameObject);
            rows.Clear();
            foreach (var section in new[] { menuSection, itemSection, rewardSection }) section.root.SetActive(false);
        }

        private bool IsNew(int unlockLevel) => unlockLevel > morningLevel && unlockLevel <= reputation.Level;

        private void Add(Section section, Texture icon, string itemName)
        {
            section.root.SetActive(true);
            var row = Instantiate(rowTemplate, section.rows).GetComponent<CanvasGroup>();
            row.transform.Find("아이콘").GetComponent<RawImage>().texture = icon;
            row.transform.Find("이름").GetComponent<TMP_Text>().text = itemName;
            row.alpha = 0f;
            row.gameObject.SetActive(true);
            rows.Add(row);
        }

        private IEnumerator Show(CanvasGroup row)
        {
            for (var t = 0f; t < 1f; t += Time.unscaledDeltaTime / rowSeconds)
            {
                row.alpha = t;
                yield return null;
            }
            row.alpha = 1f;
        }
    }
}
