// 퇴근 화면과 확인 창. 21:00 전이면 경고를 띄우고, 하루 정산 창을 보인 뒤 화면을 어둡게 했다 밝히며 다음 날 차 옆에서 시작하게 한다
using System.Collections;
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Player;
using Dosirak.Shop;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Dosirak.Orders
{
    public class Settlement : MonoBehaviour
    {
        [SerializeField] private BusinessDay day;
        [SerializeField] private BusinessDayData data;
        [SerializeField] private DayLedger ledger;
        [SerializeField] private PlayerController controller;

        [Header("21:00 전 경고")]
        [SerializeField] private GameObject warningPanel;
        [SerializeField] private TMP_Text warningText;
        [SerializeField] private Button warningConfirm;
        [SerializeField] private TMP_Text warningConfirmLabel;
        [SerializeField] private Button warningCancel;
        [SerializeField] private TMP_Text warningCancelLabel;

        [Header("정산 창")]
        [SerializeField] private GameObject summaryPanel;
        [SerializeField] private TMP_Text summaryTitle;
        [Tooltip("메뉴 줄 견본. 아이콘(RawImage)과 글자 셋(이름, 개수, 금액)을 차례로 가진다.")]
        [SerializeField] private GameObject rowTemplate;
        [Tooltip("팔린 메뉴가 없을 때 보이는 글자.")]
        [SerializeField] private TMP_Text emptyText;
        [SerializeField] private TMP_Text earnedLabel;
        [SerializeField] private TMP_Text earnedText;
        [SerializeField] private TMP_Text spentLabel;
        [SerializeField] private TMP_Text spentText;
        [SerializeField] private TMP_Text profitLabel;
        [SerializeField] private TMP_Text profitText;
        [SerializeField] private Color profitColor = new Color(0.25f, 0.7f, 0.35f);
        [SerializeField] private Color lossColor = new Color(0.85f, 0.3f, 0.3f);
        [SerializeField] private Button nextButton;
        [SerializeField] private TMP_Text nextLabel;

        [Header("다음 날 연출")]
        [Tooltip("화면 전체를 덮는 검은 판.")]
        [SerializeField] private CanvasGroup fade;
        [Tooltip("다음 날로 넘어가는 동안 냉장고 밖 재료와 남은 음식을 없앤다.")]
        [SerializeField] private Spoilage spoilage;

        private readonly List<GameObject> rows = new List<GameObject>();
        private ShopVan van;
        private System.Action confirmed;
        private Vector2 confirmHome;

        // 경고, 정산 창, 다음 날 연출 중 하나가 진행 중이다.
        public bool Busy { get; private set; }
        // 켜져 있으면 21:00 전이어도 경고 없이 바로 정산한다. 튜토리얼 첫날은 일찍 퇴근시키기 때문이다.
        public bool SkipWarning { get; set; }

        private void Awake()
        {
            warningConfirm.onClick.AddListener(Confirm);
            confirmHome = ((RectTransform)warningConfirm.transform).anchoredPosition;
            warningCancel.onClick.AddListener(Cancel);
            nextButton.onClick.AddListener(() => StartCoroutine(NextDay()));
            rowTemplate.SetActive(false);
            warningPanel.SetActive(false);
            summaryPanel.SetActive(false);
            fade.alpha = 0f;
            fade.blocksRaycasts = false;
        }

        // now면 21:00 전이어도 묻지 않고 바로 정산한다(스토리 단체 배달을 마친 날).
        public void Begin(ShopVan from, bool now = false)
        {
            if (Busy) return;
            van = from;
            if (now || day.Over || SkipWarning)
            {
                Hold();
                ShowSummary();
                return;
            }
            Ask(Loc.Get("settle.warning"), Loc.Get("settle.leave"), () =>
            {
                Hold();
                ShowSummary();
            });
        }

        // 확인 창으로 묻는다. 확인을 누르면 창을 닫고 게임을 되돌린 뒤 onConfirm을 부른다. 취소하면 아무 일도 없다.
        public void Ask(string text, string confirm, System.Action onConfirm) => Open(text, confirm, onConfirm, true);

        // 확인만 있는 창으로 알린다.
        public void Tell(string text, string confirm, System.Action onConfirm) => Open(text, confirm, onConfirm, false);

        private void Open(string text, string confirm, System.Action onConfirm, bool canCancel)
        {
            if (Busy) return;
            Hold();
            confirmed = onConfirm;
            warningText.text = text;
            warningConfirmLabel.text = confirm;
            warningCancelLabel.text = Loc.Get("settle.cancel");
            warningCancel.gameObject.SetActive(canCancel);
            ((RectTransform)warningConfirm.transform).anchoredPosition = canCancel ? confirmHome : new Vector2(0f, confirmHome.y);
            warningPanel.SetActive(true);
        }

        private void Confirm()
        {
            Cancel();
            confirmed();
        }

        // 창이 떠 있는 동안 커서를 풀고 시계를 멈춘다.
        private void Hold()
        {
            Busy = true;
            controller.MenuOpen = true;
            day.Paused = true;
        }

        private void Cancel()
        {
            warningPanel.SetActive(false);
            controller.MenuOpen = false;
            day.Paused = false;
            Busy = false;
        }

        private void ShowSummary()
        {
            summaryTitle.text = Loc.Get("settle.title", day.Day);
            foreach (var row in rows) Destroy(row);
            rows.Clear();
            foreach (var menu in ledger.Menus)
            {
                var row = Instantiate(rowTemplate, rowTemplate.transform.parent);
                row.SetActive(true);
                row.GetComponentInChildren<RawImage>(true).texture = menu.Icon;
                var texts = row.GetComponentsInChildren<TMP_Text>(true);
                var count = ledger.CountOf(menu);
                texts[0].text = menu.DisplayName;
                texts[1].text = Loc.Get("settle.count", count);
                texts[2].text = Wallet.Format(count * menu.Price);
                rows.Add(row);
            }
            emptyText.gameObject.SetActive(rows.Count == 0);
            emptyText.text = Loc.Get("settle.empty");
            earnedLabel.text = Loc.Get("settle.earned");
            spentLabel.text = Loc.Get("settle.spent");
            profitLabel.text = Loc.Get("settle.profit");
            earnedText.text = Wallet.Format(ledger.Earned);
            spentText.text = ledger.Spent > 0 ? Loc.Get("settle.minus", Wallet.Format(ledger.Spent)) : Wallet.Format(0);
            var profit = ledger.Profit;
            profitText.text = profit < 0 ? Loc.Get("settle.minus", Wallet.Format(-profit)) : Wallet.Format(profit);
            profitText.color = profit < 0 ? lossColor : profitColor;
            nextLabel.text = Loc.Get("settle.next");
            summaryPanel.SetActive(true);
        }

        private IEnumerator NextDay()
        {
            summaryPanel.SetActive(false);
            controller.MenuOpen = false;
            controller.Frozen = true;
            fade.blocksRaycasts = true;
            yield return Fade(0f, 1f);
            Advance();
            yield return Fade(1f, 0f);
            fade.blocksRaycasts = false;
            controller.Frozen = false;
            day.Paused = false;
            Busy = false;
        }

        // 창과 연출 없이 바로 다음 날로 넘어간다(개발자 패널의 튜토리얼 단계 스킵).
        public void LeaveNow(ShopVan from)
        {
            if (Busy) return;
            van = from;
            Advance();
        }

        private void Advance()
        {
            spoilage.Run();
            day.StartNextDay();
            var point = van.ArrivePoint;
            controller.Teleport(point.position, point.eulerAngles.y);
        }

        // 검은 판을 from에서 to까지 바꾼다. 배달을 나설 때도 쓴다.
        public IEnumerator Fade(float from, float to)
        {
            var seconds = Mathf.Max(0.01f, data.FadeSeconds);
            for (var t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                fade.alpha = Mathf.Lerp(from, to, t);
                yield return null;
            }
            fade.alpha = to;
        }
    }
}
