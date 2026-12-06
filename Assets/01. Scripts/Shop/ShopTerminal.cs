// 가게 안 PC. 보고 E나 왼쪽 클릭을 하면 PC 화면을 켠다
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Shop
{
    public class ShopTerminal : MonoBehaviour, IInteractable
    {
        [SerializeField] private PcDesktop desktop;

        public string UseLabel => Loc.Get("pc.use");

        public void Use() => desktop.Open();
    }
}
