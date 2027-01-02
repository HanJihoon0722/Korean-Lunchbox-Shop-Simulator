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
        [Tooltip("종이가 뽑혀 나오는 동안 나는 소리.")]
        [SerializeField] private SoundData printSound;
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
        [SerializeField] private SoundData stampSound;
        [Tooltip("도장이 닿기 몇 초 전에 소리를 트는지. 소리가 스피커로 나오기까지 걸리는 시간을 메운다.")]
        [SerializeField] private float stampSoundLead = 0.03f;

        [Header("그다음")]
        [SerializeField] private UnlockBoard unlocks;
        [Tooltip("영수증 맨 아래에 인쇄된 \"다음 날로\" 버튼. 영수증과 함께 뽑혀 나오고, 도장까지 찍힌 뒤에 눌린다.")]
        [SerializeField] private CanvasGroup next;

        private AudioSource voice;

        // 정산 창이 켜진 다음에 부른다. story는 그날 배달한 스토리 단체이고 없으면 null이다.
        public void Play(int profit, StoryOrderData story, int missing)
        {
            shopName.text = sign != null && sign.Named ? sign.ShopName : Loc.Get("sign.defaultName");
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

        // 화면에서 나는 소리라 거리와 상관없이 들린다.
        private void PlayFlat(SoundData sound)
        {
            if (sound == null || sound.IsEmpty) return;
            if (voice == null) voice = gameObject.AddComponent<AudioSource>();
            sound.Setup(voice);
            voice.spatialBlend = 0f;
            voice.volume = sound.Volume;
            voice.Play();
        }

        // 배속과 상관없이 같은 빠르기로 움직인다.
        private IEnumerator Run(bool stamped)
        {
            dim.alpha = 0f;
            stamp.alpha = 0f;
            next.interactable = false;
            LayoutRebuilder.ForceRebuildLayoutImmediate(paper);
            // 영수증이 길면 맨 아래 버튼까지 보이게 줄인다.
            var room = ((RectTransform)paper.parent).rect.height;
            var scale = Mathf.Min(1f, room / paper.rect.height);
            paper.localScale = Vector3.one * scale;
            var height = paper.rect.height * scale;
            paper.anchoredPosition = new Vector2(0f, height);
            for (var t = 0f; t < 1f; t += Time.unscaledDeltaTime / dimSeconds)
            {
                Darken(Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }
            Darken(1f);
            PlayFlat(printSound);
            for (var t = 0f; t < 1f; t += Time.unscaledDeltaTime / printSeconds)
            {
                paper.anchoredPosition = new Vector2(0f, height * (1f - Mathf.SmoothStep(0f, 1f, t)));
                yield return null;
            }
            paper.anchoredPosition = Vector2.zero;
            if (stamped)
            {
                var sounded = false;
                for (var t = 0f; t < 1f; t += Time.unscaledDeltaTime / stampSeconds)
                {
                    if (!sounded && (1f - t) * stampSeconds <= stampSoundLead)
                    {
                        sounded = true;
                        PlayFlat(stampSound);
                    }
                    stamp.alpha = t;
                    stamp.transform.localScale = Vector3.one * Mathf.Lerp(stampFrom, 1f, t * t);
                    yield return null;
                }
                stamp.alpha = 1f;
                stamp.transform.localScale = Vector3.one;
                if (!sounded) PlayFlat(stampSound);
            }
            next.interactable = true;
            yield return unlocks.Reveal();
        }
    }
}
