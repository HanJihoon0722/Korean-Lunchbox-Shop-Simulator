// 화투방에 혼자 앉아 섯다 상대를 기다리는 사람. 보고 E나 왼쪽 클릭을 하면 판에 앉는다
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Sutda
{
    public class SutdaDealer : MonoBehaviour, IInteractable
    {
        [SerializeField] private SutdaTable table;

        public string UseLabel => Loc.Get("sutda.sit");

        public void Use() => table.Open();
    }
}
