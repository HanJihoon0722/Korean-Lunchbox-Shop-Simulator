// 화면 가운데 조준점과 길게 누르기 게이지, 왼쪽 위 별점과 가게 레벨과 가진 돈, 위 가운데 날과 영업 시계를 보여 주는 플레이어 HUD. 조작 안내는 설명 패널(InfoPanel)이 맡는다
using Dosirak.Orders;
using Dosirak.Shop;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Dosirak.Player
{
    public class PlayerHud : MonoBehaviour
    {
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private PlayerController controller;
        [SerializeField] private GameObject crosshair;
        // 조준점 둘레에서 시계 방향으로 차는 원형 게이지(Image, Filled Radial 360).
        [SerializeField] private Image carryGauge;
        [SerializeField] private Wallet wallet;
        [SerializeField] private TMP_Text money;
        [SerializeField] private BusinessDay day;
        [SerializeField] private TMP_Text clock;
        [SerializeField] private ShopReputation reputation;
        [SerializeField] private TMP_Text rating;
        // 레벨 게이지(Image, Filled Horizontal). 가운데에 레벨 글자가 있다.
        [SerializeField] private Image levelFill;
        [SerializeField] private TMP_Text level;
        [Tooltip("레벨 게이지가 차오르는 빠르기(초당 게이지 비율). 레벨이 오르면 끝까지 찬 뒤 비우고 다시 찬다.")]
        [SerializeField] private float levelFillSpeed = 0.6f;

        // 마지막으로 보인 날과 시계 글자. 바뀔 때만 문자열 표를 다시 찾는다.
        private int shownDay;
        private string shownClock;
        private bool reputationDirty = true;
        // 게이지가 보여 주고 있는 레벨과 채움. 실제 값을 천천히 따라간다.
        private int shownLevel;
        private float shownFill;

        private void OnEnable()
        {
            if (reputation != null)
            {
                reputation.Changed += MarkReputation;
                shownLevel = reputation.Level;
                shownFill = reputation.LevelProgress;
            }
            reputationDirty = true;
        }

        private void OnDisable()
        {
            if (reputation != null) reputation.Changed -= MarkReputation;
        }

        private void MarkReputation() => reputationDirty = true;

        // 경험치 게이지를 실제 값까지 부드럽게 채운다. 레벨이 올랐으면 끝까지 채우고 다음 레벨로 넘어가 0부터 다시 찬다.
        private void FollowLevel()
        {
            var target = shownLevel < reputation.Level ? 1f : reputation.LevelProgress;
            shownFill = Mathf.MoveTowards(shownFill, target, levelFillSpeed * Time.deltaTime);
            if (shownLevel < reputation.Level && shownFill >= 1f)
            {
                shownLevel++;
                shownFill = 0f;
            }
            if (shownLevel > reputation.Level) shownLevel = reputation.Level;
            levelFill.fillAmount = shownFill;
            var text = Loc.Get("hud.level", shownLevel);
            if (level.text != text) level.text = text;
        }

        private void LateUpdate()
        {
            // 커서를 풀어 둔 동안에는 조준점을 숨긴다.
            var active = controller.IsActive;
            crosshair.SetActive(active);
            if (carryGauge != null)
            {
                var progress = active ? interactor.CarryProgress : 0f;
                carryGauge.gameObject.SetActive(progress > 0f);
                carryGauge.fillAmount = progress;
            }
            if (day != null && clock != null)
            {
                var clockText = day.ClockText;
                if (day.Day != shownDay || clockText != shownClock)
                {
                    shownDay = day.Day;
                    shownClock = clockText;
                    clock.text = Loc.Get("hud.dayClock", shownDay, shownClock);
                }
            }
            if (reputation != null && reputationDirty)
            {
                reputationDirty = false;
                rating.text = Loc.Get("hud.rating", reputation.Rating.ToString("0.00"));
            }
            if (reputation != null) FollowLevel();
            if (wallet == null) return;
            var moneyText = Wallet.Format(wallet.Money);
            if (money.text != moneyText) money.text = moneyText;
        }
    }
}
