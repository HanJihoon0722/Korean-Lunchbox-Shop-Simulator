// 카운터 창 바깥 블라인드 한 장. 클릭하면 영업을 열고 닫으며, 위 끝을 축으로 천이 말려 오르고 풀려 내려온다
using System.Collections;
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Orders
{
    public class ShopBlind : MonoBehaviour, IInteractable
    {
        private static readonly int BaseMapSt = Shader.PropertyToID("_BaseMap_ST");

        [SerializeField] private BusinessDay day;
        [Tooltip("천. 메시는 위 끝이 원점이고 높이가 1m다. 높이만 늘이고 줄인다.")]
        [SerializeField] private Transform fabric;
        [Tooltip("천 아래 끝에 붙는 막대. 원점이 막대 위 끝이다.")]
        [SerializeField] private Transform rail;
        [Tooltip("보이는 천 크기에 맞출 충돌 상자.")]
        [SerializeField] private BoxCollider hitBox;

        [Header("길이(m)")]
        [Tooltip("다 내렸을 때 천 길이. 막대가 카운터 바로 위에 온다.")]
        [SerializeField] private float closedLength = 1.14f;
        [Tooltip("다 올렸을 때 남는 천 길이. 창 위로 막대가 보여 주방 안에서 다시 클릭할 수 있다.")]
        [SerializeField] private float raisedVisible = 0.1f;
        [Tooltip("올리기 전에 아래로 당겨지는 길이.")]
        [SerializeField] private float dipDepth = 0.035f;
        [Tooltip("다 내려올 때 끝에서 지나쳤다 돌아오는 길이.")]
        [SerializeField] private float lowerOvershoot = 0.02f;
        [Tooltip("줄무늬 한 벌(진한 천 줄 하나와 비치는 줄 하나)의 높이.")]
        [SerializeField] private float stripePeriod = 0.1f;

        [Header("시간(초)")]
        [SerializeField] private float dipSeconds = 0.12f;
        [SerializeField] private float raiseSeconds = 0.4f;
        [SerializeField] private float lowerSeconds = 0.7f;

        private MaterialPropertyBlock block;
        private Renderer fabricRenderer;
        private Vector4 baseSt;
        private float length;
        private Coroutine motion;

        public string UseLabel => !day.CanToggle ? "" : day.BlindUp ? Loc.Get("hint.closeShop") : Loc.Get("hint.openShop");

        public void Use() => day.ToggleBlind();

        private void Awake()
        {
            block = new MaterialPropertyBlock();
            fabricRenderer = fabric.GetComponent<Renderer>();
            var material = fabricRenderer.sharedMaterial;
            baseSt = material != null && material.HasProperty(BaseMapSt) ? material.GetVector(BaseMapSt) : new Vector4(1f, 1f, 0f, 0f);
            SetLength(day.BlindUp ? raisedVisible : closedLength);
        }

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
            // 줄무늬가 눌리지 않게 세로 반복을 길이에 맞춘다. 줄무늬는 아래 끝에 붙어 함께 말려 올라간다.
            fabricRenderer.GetPropertyBlock(block);
            block.SetVector(BaseMapSt, new Vector4(baseSt.x, stripePeriod > 0f ? length / stripePeriod : baseSt.y, baseSt.z, 0f));
            fabricRenderer.SetPropertyBlock(block);
            if (hitBox == null) return;
            var top = fabric.localPosition.y;
            var bottom = rail.localPosition.y - 0.04f;
            hitBox.center = new Vector3(hitBox.center.x, (top + bottom) * 0.5f, hitBox.center.z);
            hitBox.size = new Vector3(hitBox.size.x, top - bottom, hitBox.size.z);
        }
    }
}
