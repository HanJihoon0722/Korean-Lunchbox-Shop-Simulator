// 정산 영수증 연출. 배경을 흐리고 어둡게 하고, 영수증을 위에서 뽑아 내린 뒤 흑자나 적자 도장을 찍고 해금 알림을 띄운다
using System.Collections;
using Dosirak.Data;
using Dosirak.Shop;
using Dosirak.Texts;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Dosirak.Orders
{
    public class ReceiptShow : MonoBehaviour
    {
        [Header("배경")]
        [Tooltip("배경을 흐리는 볼륨. 세기를 0에서 1로 올린다.")]
        [SerializeField] private Volume blur;
        [Tooltip("화면을 덮는 어두운 판.")]
        [SerializeField] private CanvasGroup dim;
        [SerializeField] private float dimSeconds = 0.4f;
        [Tooltip("영수증이 떠 있는 동안 숨기는 화면 요소(튜토리얼 패널, 안내 화살표, 시계 등).")]
        [SerializeField] private CanvasGroup[] hidden = new CanvasGroup[0];

        [Header("영수증")]
        [SerializeField] private ShopSign sign;
        [Tooltip("뽑혀 나오는 종이. 높이는 내용에 맞춰 늘어난다.")]
        [SerializeField] private RectTransform paper;
        [SerializeField] private float printSeconds = 1.1f;
        [SerializeField] private TMP_Text shopName;
        [SerializeField] private TMP_Text menuHeader;
        [SerializeField] private TMP_Text countHeader;
        [SerializeField] private TMP_Text priceHeader;
        [Tooltip("스토리 단체 배달 결과 묶음. 배달한 날에만 켠다.")]
        [SerializeField] private GameObject storyBlock;
        [SerializeField] private TMP_Text storyLabel;
        [SerializeField] private TMP_Text storyText;
        [SerializeField] private TMP_Text storyBonusLabel;
        [SerializeField] private TMP_Text storyBonusText;

        [Header("도장")]
        [SerializeField] private CanvasGroup stamp;
        [SerializeField] private TMP_Text stampText;
        [SerializeField] private Color plusInk = new Color(0.16f, 0.5f, 0.3f);
        [SerializeField] private Color minusInk = new Color(0.8f, 0.2f, 0.18f);
        [SerializeField] private float stampSeconds = 0.18f;
        [Tooltip("찍히기 직전의 크기 배율. 여기서 1로 줄며 찍힌다.")]
        [SerializeField] private float stampFrom = 2.2f;

        [Header("그다음")]
        [SerializeField] private UnlockBoard unlocks;
        [Tooltip("\"다음 날\" 버튼으로 쓰는 영수증 조각. 영수증이 다 나온 뒤 그 바로 밑에 나타난다.")]
        [SerializeField] private CanvasGroup next;
        [Tooltip("영수증 아래 끝에서 조각까지의 틈과, 화면 아래 끝에서 조각까지 남길 최소 거리(캔버스 단위).")]
        [SerializeField] private float stubGap = 8f;
        [SerializeField] private float stubMargin = 14f;

        // 정산 창이 켜진 다음에 부른다. story는 그날 배달한 스토리 단체이고 없으면 null이다.
        public void Play(int profit, StoryOrderData story, int missing)
        {
            shopName.text = sign != null && sign.Named ? sign.ShopName : Loc.Get("settle.noName");
            menuHeader.text = Loc.Get("settle.headMenu");
            countHeader.text = Loc.Get("settle.headCount");
            priceHeader.text = Loc.Get("settle.headPrice");
            storyBlock.SetActive(story != null);
            if (story != null)
            {
                storyLabel.text = Loc.Get("settle.story");
                storyText.text = missing == 0 ? Loc.Get("settle.storyDone") : Loc.Get("settle.storyShort", missing);
                storyBonusLabel.text = Loc.Get(missing == 0 ? "settle.exp" : "settle.rating");
                storyBonusText.text = missing == 0 ? "+" + story.Exp : "-" + story.FailPenalty.ToString("0.0");
            }
            var ink = profit < 0 ? minusInk : plusInk;
            stampText.text = Loc.Get(profit < 0 ? "settle.minusStamp" : "settle.plusStamp");
            foreach (var graphic in stamp.GetComponentsInChildren<Graphic>(true)) graphic.color = ink;
            unlocks.Prepare(missing == 0 ? story : null);
            StopAllCoroutines();
            StartCoroutine(Run(profit != 0));
        }

        // 화면이 검게 덮인 뒤에 부른다.
        public void Hide()
        {
            StopAllCoroutines();
            blur.weight = 0f;
            foreach (var group in hidden) group.alpha = 1f;
            unlocks.Hide();
        }

        private void Darken(float amount)
        {
            dim.alpha = blur.weight = amount;
            foreach (var group in hidden) group.alpha = 1f - amount;
        }

        // 배속과 상관없이 같은 빠르기로 움직인다.
        private IEnumerator Run(bool stamped)
        {
            dim.alpha = 0f;
            stamp.alpha = 0f;
            next.alpha = 0f;
            next.interactable = false;
            LayoutRebuilder.ForceRebuildLayoutImmediate(paper);
            var height = paper.rect.height;
            paper.anchoredPosition = new Vector2(0f, height);
            for (var t = 0f; t < 1f; t += Time.unscaledDeltaTime / dimSeconds)
            {
                Darken(Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }
            Darken(1f);
            for (var t = 0f; t < 1f; t += Time.unscaledDeltaTime / printSeconds)
            {
                paper.anchoredPosition = new Vector2(0f, height * (1f - Mathf.SmoothStep(0f, 1f, t)));
                yield return null;
            }
            paper.anchoredPosition = Vector2.zero;
            if (stamped)
            {
                for (var t = 0f; t < 1f; t += Time.unscaledDeltaTime / stampSeconds)
                {
                    stamp.alpha = t;
                    stamp.transform.localScale = Vector3.one * Mathf.Lerp(stampFrom, 1f, t * t);
                    yield return null;
                }
                stamp.alpha = 1f;
                stamp.transform.localScale = Vector3.one;
            }
            var stub = (RectTransform)next.transform;
            stub.position = paper.TransformPoint(new Vector3(0f, paper.rect.yMin - stubGap, 0f));
            // 영수증이 길어도 조각은 화면 안에 남긴다.
            stub.anchoredPosition = new Vector2(0f, Mathf.Max(stubMargin + stub.rect.height, stub.anchoredPosition.y));
            next.alpha = 1f;
            next.interactable = true;
            yield return unlocks.Reveal();
        }
    }
}
