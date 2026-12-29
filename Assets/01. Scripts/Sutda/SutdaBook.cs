// 화투방 소반 위의 섯다 족보 책자. 보고 E나 왼쪽 클릭을 하면 족보 화면을 편다
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Sutda
{
    public class SutdaBook : MonoBehaviour, IInteractable
    {
        [SerializeField] private SutdaGuide guide;

        public string UseLabel => Loc.Get("sutda.read");

        public void Use() => guide.Open();
    }
}
