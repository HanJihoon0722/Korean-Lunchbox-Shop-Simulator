// 포스기 화면의 수락, 거절 버튼. 다가가지 않고 에임으로 보고 E나 왼쪽 클릭으로 누른다
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.Localization;

namespace Dosirak.Orders
{
    [RequireComponent(typeof(BoxCollider))]
    public class PosButton : MonoBehaviour, IInteractable
    {
        [SerializeField] private PosTerminal pos;
        [Tooltip("켜면 수락 버튼, 끄면 거절 버튼이다.")]
        [SerializeField] private bool accept;
        [SerializeField] private LocalizedString label;

        public string UseLabel => pos != null && pos.Ringing ? Loc.Get(label) : "";

        public void Use()
        {
            if (accept) pos.Accept();
            else pos.Reject();
        }
    }
}
