// 튀김기 아래 통 안의 배유 밸브. 아래 칸에 빈 통이 있으면 E로 열어 기름을 빼고, 다 빠지면 저절로 닫힌다
using Dosirak.Interaction;
using UnityEngine;

namespace Dosirak.Cooking
{
    public class FryerValve : MonoBehaviour, IInteractable
    {
        [SerializeField] private FryerOil oil;

        public string UseLabel => oil.ValveLabel;

        public void Use() => oil.OpenValve();
    }
}
