// 단체 도시락 박스. 뚜껑을 덮은 완성 보울을 줄과 층으로 차곡차곡 담고, 스토리 단체를 배달하는 날 봉고에 박스째 싣는다
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class GroupBox : MonoBehaviour, IItemReceiver, IPieceSource
    {
        [Tooltip("한 층의 가로 개수, 층 수, 세로 줄 수.")]
        [SerializeField] private Vector3Int cells = new Vector3Int(5, 2, 2);
        [Tooltip("칸 하나의 크기(m). 이보다 넓은 것은 담지 못한다.")]
        [SerializeField] private Vector3 cellSize = new Vector3(0.136f, 0.092f, 0.136f);
        [Tooltip("첫 층이 놓이는 높이(m).")]
        [SerializeField] private float floorY = 0.006f;

        private readonly List<Item> foods = new List<Item>();

        public int Capacity => cells.x * cells.y * cells.z;
        // 다음 날 폐기로 음식만 사라져도 빈 박스는 남는다.
        public IReadOnlyList<Item> Foods
        {
            get
            {
                foods.RemoveAll(f => f == null);
                return foods;
            }
        }
        public bool IsFull => Foods.Count >= Capacity;
        private Item Next => Foods.Count > 0 ? foods[foods.Count - 1] : null;
        public ItemData NextKind => Next != null ? Next.Data : null;

        public bool CanReceive(Item item) =>
            !IsFull && TakeoutBag.TryGetMenu(item, out _, out _, out _)
            && !(item.TryGetComponent<TrayNest>(out var nest) && nest.HasUpper)
            && item.LocalBox.size.x <= cellSize.x && item.LocalBox.size.z <= cellSize.z;

        public void Receive(Item item)
        {
            var i = Foods.Count;
            var x = i % cells.x - (cells.x - 1) * 0.5f;
            var z = i / cells.x % cells.z - (cells.z - 1) * 0.5f;
            var y = i / (cells.x * cells.z);
            item.PutInto(transform, new Vector3(x * cellSize.x, floorY + y * cellSize.y, z * cellSize.z));
            foods.Add(item);
        }

        public bool CanTake(Item tool) => Next != null;

        public Item TakeOne(Item tool)
        {
            var item = Next;
            if (item != null) foods.Remove(item);
            return item;
        }

        public bool CanReturn(Item item) => CanReceive(item);

        public void Return(Item item) => Receive(item);

        public void Describe(InfoSheet sheet)
        {
            sheet.Title = Loc.Get("stack.titleMax", sheet.Title, Foods.Count, Capacity);
            var counts = new Dictionary<MenuData, int>();
            foreach (var food in foods)
                if (TakeoutBag.TryGetMenu(food, out var menu, out _, out _)) counts[menu] = (counts.TryGetValue(menu, out var n) ? n : 0) + 1;
            foreach (var pair in counts) sheet.AddRow(pair.Key.Icon, pair.Key.DisplayName, $"x{pair.Value}");
        }
    }
}
