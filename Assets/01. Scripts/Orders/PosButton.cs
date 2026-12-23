// 포스기 화면의 수락, 거절 버튼. 다가가지 않고 에임으로 보고 E나 왼쪽 클릭으로 누른다. 에임이 닿으면 커지고 밝아진다
using Dosirak.Interaction;
using Dosirak.Player;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace Dosirak.Orders
{
    [RequireComponent(typeof(BoxCollider))]
    public class PosButton : MonoBehaviour, IInteractable
    {
        [SerializeField] private PosTerminal pos;
        [Tooltip("켜면 수락 버튼, 끄면 거절 버튼이다.")]
        [SerializeField] private bool accept;
        [SerializeField] private LocalizedString label;
        [Header("에임 피드백")]
        [Tooltip("지금 무엇을 보고 있는지 읽는다.")]
        [SerializeField] private PlayerInteractor interactor;
        [Tooltip("바탕 그림. 에임이 닿으면 hoverColor로 바뀐다.")]
        [SerializeField] private Image background;
        [SerializeField] private Color hoverColor = Color.white;
        [Tooltip("에임이 닿았을 때 크기 배율.")]
        [SerializeField] private float hoverScale = 1.12f;
        [Tooltip("눌렀을 때 잠깐 줄어드는 배율.")]
        [SerializeField] private float pressScale = 0.92f;
        [Tooltip("크기와 색이 따라가는 빠르기(1/초).")]
        [SerializeField] private float speed = 18f;

        private Color normalColor;
        private float scale = 1f;

        public string UseLabel => pos != null && pos.Ringing ? Loc.Get(label) : "";

        private void Awake()
        {
            if (background != null) normalColor = background.color;
        }

        private void OnEnable()
        {
            scale = 1f;
            transform.localScale = Vector3.one;
            if (background != null) background.color = normalColor;
        }

        private void Update()
        {
            var hovered = interactor != null && interactor.Target == gameObject;
            var k = 1f - Mathf.Exp(-speed * Time.deltaTime);
            scale = Mathf.Lerp(scale, hovered ? hoverScale : 1f, k);
            transform.localScale = Vector3.one * scale;
            if (background != null) background.color = Color.Lerp(background.color, hovered ? hoverColor : normalColor, k);
        }

        public void Use()
        {
            scale = pressScale;
            if (accept) pos.Accept();
            else pos.Reject();
        }
    }
}
