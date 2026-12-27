// 카운터 창 바깥 블라인드 한 장. 클릭하면 영업을 열고 닫으며, 위 끝을 축으로 천이 말려 오르고 풀려 내려온다
using System.Collections;
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.Localization;

namespace Dosirak.Orders
{
    public class ShopBlind : MonoBehaviour, IInteractable, IInfoSource
    {
        [SerializeField] private LocalizedString nameText = new LocalizedString(Loc.NamesTable, "fixture.blind");
        [SerializeField] private BusinessDay day;
        [Tooltip("천. 메시는 위 끝이 원점이고 높이가 1m인 지그재그 주름이다. 높이만 늘이고 줄여서, 올리면 주름이 접혀 쌓인다.")]
        [SerializeField] private Transform fabric;
        [Tooltip("천 아래 끝에 붙는 막대. 원점이 막대 위 끝이다.")]
        [SerializeField] private Transform rail;
        [Tooltip("보이는 천 크기에 맞출 충돌 상자.")]
        [SerializeField] private BoxCollider hitBox;

        [Tooltip("올리고 내릴 때 나는 소리. 3장이 함께 움직여도 클릭한 한 장에서만 난다.")]
        [SerializeField] private SoundData moveSound;

        [Header("길이(m)")]
        [Tooltip("다 내렸을 때 천 길이. 막대가 카운터 바로 위에 온다.")]
        [SerializeField] private float closedLength = 1.14f;
        [Tooltip("다 올렸을 때 남는 천 길이. 창 위로 막대가 보여 주방 안에서 다시 클릭할 수 있다.")]
        [SerializeField] private float raisedVisible = 0.1f;
        [Tooltip("올리기 전에 아래로 당겨지는 길이.")]
        [SerializeField] private float dipDepth = 0.035f;
        [Tooltip("다 내려올 때 끝에서 지나쳤다 돌아오는 길이.")]
        [SerializeField] private float lowerOvershoot = 0.02f;
        [Tooltip("충돌 상자의 가장 작은 높이와 두께. 다 올려 천이 얇게 접혀도 위 끝부터 이만큼 아래까지, 이 두께로 조준된다.")]
        [SerializeField] private float minHitHeight = 0.45f;
        [SerializeField] private float minHitDepth = 0.3f;

        [Header("시간(초)")]
        [SerializeField] private float dipSeconds = 0.12f;
        [SerializeField] private float raiseSeconds = 0.4f;
        [SerializeField] private float lowerSeconds = 0.7f;

        private float length;
        private Coroutine motion;

        public string UseLabel => !day.CanToggle ? "" : day.BlindUp ? Loc.Get("hint.closeShop") : Loc.Get("hint.openShop");

        public void Use()
        {
            var wasUp = day.BlindUp;
            day.ToggleBlind();
            if (day.BlindUp != wasUp && moveSound != null) moveSound.Play(transform.position);
        }

        // 단체만 처리하는 날에는 왜 영업을 열 수 없는지도 알린다.
        public void Describe(InfoSheet sheet)
        {
            sheet.Title = Loc.Get(nameText);
            if (!day.GroupOnly) return;
            sheet.Disabled = true;
            sheet.Note = Loc.Get("story.blindNote");
        }

        private void Awake()
        {
            SetLength(day.BlindUp ? raisedVisible : closedLength);
        }

        // 영업과 상관없이 올린 모습만 보인다(메인 화면의 배경).
        public void ShowRaised() => SetLength(raisedVisible);

        private void OnEnable() => day.BlindChanged += OnBlindChanged;
        private void OnDisable() => day.BlindChanged -= OnBlindChanged;

        private void OnBlindChanged()
        {
            if (motion != null) StopCoroutine(motion);
            motion = StartCoroutine(day.BlindUp ? Raise() : Lower());
        }

        // 아래로 살짝 당겼다가 빠르게 말려 올라간다.
        private IEnumerator Raise()
        {
            var from = length;
            var dipped = closedLength + dipDepth;
            for (var t = 0f; t < 1f && from >= closedLength - 0.001f;)
            {
                t = Mathf.Min(1f, t + Time.deltaTime / dipSeconds);
                SetLength(Mathf.Lerp(from, dipped, Mathf.SmoothStep(0f, 1f, t)));
                yield return null;
            }
            from = length;
            for (var t = 0f; t < 1f;)
            {
                t = Mathf.Min(1f, t + Time.deltaTime / raiseSeconds);
                // 처음에 확 올라가고 끝에서 감속한다.
                var eased = 1f - (1f - t) * (1f - t) * (1f - t);
                SetLength(Mathf.Lerp(from, raisedVisible, eased));
                yield return null;
            }
            motion = null;
        }

        // 풀려 내려와 끝에서 살짝 지나쳤다가 돌아온다.
        private IEnumerator Lower()
        {
            var from = length;
            var overshoot = closedLength > from ? lowerOvershoot / (closedLength - from) : 0f;
            for (var t = 0f; t < 1f;)
            {
                t = Mathf.Min(1f, t + Time.deltaTime / lowerSeconds);
                // 뒤로 넘치는 이즈아웃(back). 넘치는 양이 lowerOvershoot가 되게 맞춘다.
                var s = Mathf.Pow(6.75f * overshoot, 1f / 3f);
                var u = t - 1f;
                var eased = 1f + (s + 1f) * u * u * u + s * u * u;
                SetLength(Mathf.Lerp(from, closedLength, eased));
                yield return null;
            }
            motion = null;
        }

        private void SetLength(float value)
        {
            length = Mathf.Max(0.001f, value);
            var scale = fabric.localScale;
            fabric.localScale = new Vector3(scale.x, length, scale.z);
            rail.localPosition = new Vector3(rail.localPosition.x, fabric.localPosition.y - length, rail.localPosition.z);
            if (hitBox == null) return;
            var top = fabric.localPosition.y;
            var bottom = Mathf.Min(rail.localPosition.y - 0.04f, top - minHitHeight);
            hitBox.center = new Vector3(hitBox.center.x, (top + bottom) * 0.5f, hitBox.center.z);
            hitBox.size = new Vector3(hitBox.size.x, top - bottom, Mathf.Max(hitBox.size.z, minHitDepth));
        }
    }
}
