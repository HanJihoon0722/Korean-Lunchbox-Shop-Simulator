// 설거지 알바에서 바라보고 쓰는 자리(할머니, 접시 공급기, 싱크대, 반납구). 누르면 DishJob에 알린다
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Dishes
{
    public class DishSpot : MonoBehaviour, IInteractable
    {
        public enum Kind { Boss, Feeder, Sink, Return }

        [SerializeField] private DishJob job;
        [SerializeField] private Kind kind;

        public string UseLabel => job.CanUse(kind) ? Loc.Get(kind switch
        {
            Kind.Boss => "dish.ask",
            Kind.Feeder => "dish.take",
            Kind.Sink => "dish.wash",
            _ => "dish.return",
        }) : "";

        public void Use() => job.Use(kind);
    }
}
