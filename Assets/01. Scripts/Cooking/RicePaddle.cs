// 밥 주걱. 밥이 든 내솥에서 한 번 푸는 양만큼 떠서 빈 보울이나 사각 도시락 용기에 담거나 내솥에 되돌린다. 뜬 밥은 주걱 위 밥 덩이로 보인다
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class RicePaddle : MonoBehaviour
    {
        [Tooltip("한 번에 뜨는 양(쌀 기준 g). 밥은 두 배라 100이면 밥 200g, 보울 하나다.")]
        [SerializeField] private int scoopGrams = 100;
        [Tooltip("뜬 밥 덩이. 밥이 있을 때만 보인다.")]
        [SerializeField] private GameObject lump;

        // 뜬 밥(쌀 기준 g).
        public int Grams { get; private set; }
        public bool HasRice => Grams > 0;

        private void Awake() => lump.SetActive(false);

        public bool CanScoop(RicePot pot) => !HasRice && pot.Cooked && pot.Grams > 0;

        public void Scoop(RicePot pot) => SetGrams(pot.TakeCooked(scoopGrams));

        // 다음 날 주걱에 남은 밥을 버린다.
        public void Spoil() => SetGrams(0);

        public bool CanServe(RiceBowl bowl) => HasRice && bowl.CanAddRice;

        public void Serve(RiceBowl bowl)
        {
            bowl.AddRice(Grams);
            SetGrams(0);
        }

        public bool CanServe(SquareLunchbox lunchbox) => HasRice && lunchbox.CanAddRice;

        public void Serve(SquareLunchbox lunchbox)
        {
            lunchbox.AddRice(Grams);
            SetGrams(0);
        }

        public bool CanReturn(RicePot pot) => HasRice && pot.CanReturnCooked(Grams);

        public void ReturnTo(RicePot pot)
        {
            pot.ReturnCooked(Grams);
            SetGrams(0);
        }

        public void Describe(InfoSheet sheet)
        {
            if (HasRice) sheet.Note = Loc.Get("rice.cooked", Grams * 2);
        }

        private void SetGrams(int grams)
        {
            Grams = grams;
            lump.SetActive(HasRice);
        }
    }
}
