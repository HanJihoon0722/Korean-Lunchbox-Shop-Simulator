// 쌀을 그램으로 담는 쌀 포대와 되박. 포대는 내솥에 정한 양씩 붓고, 되박은 포대에서 떠서 내솥에 전부 붓는다
using Dosirak.Interaction;
using Dosirak.Placement;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class RiceStock : MonoBehaviour
    {
        [Tooltip("처음 담긴 쌀(g). 포대는 24000, 되박은 0.")]
        [SerializeField] private int grams;
        [Tooltip("내솥에 한 번에 붓는 양(g). 0이면 담긴 것을 전부 붓는다(되박).")]
        [SerializeField] private int pourGrams = 1000;
        [Tooltip("포대에서 한 번에 뜨는 양(g). 0이면 뜨지 못한다(포대). 되박은 빈 채로만 뜬다.")]
        [SerializeField] private int scoopGrams;
        [Tooltip("쌀이 있을 때만 보이는 쌀 면(되박 안). 비워 두면 쓰지 않는다.")]
        [SerializeField] private GameObject fill;
        [Tooltip("다 쓰면 바뀌는 물건(빈 포대). 비워 두면 빈 채로 남는다(되박).")]
        [SerializeField] private Item emptyResult;

        private Item item;

        public int Grams => grams;

        private void Awake()
        {
            item = GetComponent<Item>();
            Refresh();
        }

        // 저장한 쌀 양을 되돌린다.
        public void Restore(int saved)
        {
            grams = saved;
            Refresh();
        }

        public void Describe(InfoSheet sheet) => sheet.Note = grams > 0 ? Loc.Get("rice.stock", grams) : Loc.Get("common.empty");

        public int PourAmount(RicePot pot) => Mathf.Min(pourGrams > 0 ? pourGrams : grams, grams, pot.Room);

        public bool CanPourInto(RicePot pot) => pot.CanAddRice && PourAmount(pot) > 0;

        public void PourInto(RicePot pot)
        {
            var amount = PourAmount(pot);
            pot.AddRice(amount);
            Take(amount);
        }

        public int ScoopAmount(RiceStock source) => Mathf.Min(scoopGrams, source.grams);

        // 빈 되박으로 뜰 수 있는 곳(뜨지 못하는 포대)에서만 뜬다.
        public bool CanScoopFrom(RiceStock source) =>
            scoopGrams > 0 && grams == 0 && source != this && source.scoopGrams == 0 && source.grams > 0;

        public void ScoopFrom(RiceStock source)
        {
            var amount = ScoopAmount(source);
            source.Take(amount);
            grams += amount;
            Refresh();
        }

        private void Take(int amount)
        {
            grams -= amount;
            Refresh();
            if (grams <= 0 && emptyResult != null)
            {
                // 놓인 채 다 쓰면 납작한 빈 포대가 되므로, 위에 쌓인 것을 그 높이만큼 내린다.
                if (TryGetComponent<StackTop>(out var stack))
                {
                    var emptyBox = emptyResult.GetComponent<BoxCollider>();
                    stack.LowerRiders(item.LocalBox.max.y - (emptyBox.center.y + emptyBox.size.y * 0.5f));
                }
                item.ReplaceWith(emptyResult);
            }
        }

        private void Refresh()
        {
            if (fill != null) fill.SetActive(grams > 0);
        }
    }
}
