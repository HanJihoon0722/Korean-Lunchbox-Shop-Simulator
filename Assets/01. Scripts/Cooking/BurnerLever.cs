// 화구 앞판의 레버. 왼쪽 클릭이나 E로 자기 화구의 불을 켜고 끈다
using Dosirak.Interaction;
using UnityEngine;

namespace Dosirak.Cooking
{
    public class BurnerLever : MonoBehaviour, IInteractable, IInfoSource
    {
        [SerializeField] private StoveBurner burner;

        public string UseLabel => burner.LeverLabel;

        public void Use() => burner.Toggle();

        public void Describe(InfoSheet sheet) => burner.Describe(sheet);
    }
}
