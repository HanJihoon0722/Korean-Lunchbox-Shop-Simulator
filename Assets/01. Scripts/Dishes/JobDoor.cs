// 폐주방의 철문. E를 길게 누르면 알바를 그만두고 떠난 자리로 돌아간다
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Dishes
{
    public class JobDoor : MonoBehaviour, IHoldInteractable
    {
        [SerializeField] private DishJob job;

        public string UseLabel => job.Busy || job.Scolding ? "" : Loc.Get("dish.quit");

        public void Use() => job.Quit();
    }
}
