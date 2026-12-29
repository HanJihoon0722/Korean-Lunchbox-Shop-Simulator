// 배달날 봉고 짐칸. 주문한 메뉴가 든 봉투와 단체 도시락 박스를 정해진 자리에 깊은 곳부터 차곡차곡 놓고, 실려 있는 도시락 개수를 센다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Placement;
using Dosirak.Player;
using UnityEngine;

namespace Dosirak.Orders
{
    // 뒷문 입구를 막는 충돌 상자(entrance)에 붙인다. 실을 봉투를 들었을 때만 켜서, 맨손으로는 실은 봉투를 다시 집을 수 있다.
    public class VanCargo : MonoBehaviour, IMachineInput
    {
        [SerializeField] private StoryGroup story;
        [SerializeField] private Settlement settlement;
        [SerializeField] private PlayerInteractor interactor;
        [Tooltip("뒷문 입구를 덮는 충돌 상자.")]
        [SerializeField] private Collider entrance;
        [Tooltip("첫 봉투가 놓이는 자리(가장 깊은 줄의 왼쪽 끝, 짐칸 바닥). 오른쪽(+X)으로 한 줄을 채우고, 뒤(-Z)로 줄을 늘리고, 다 차면 위로 쌓는다.")]
        [SerializeField] private Transform firstSlot;
        [Tooltip("한 줄의 봉투 수, 줄 수, 층 수. 지금 주문보다 많은 주문도 실을 수 있게 넉넉히 둔다.")]
        [SerializeField] private Vector3Int slots = new Vector3Int(4, 6, 2);
        [Tooltip("봉투 사이의 가로, 높이, 앞뒤 간격(m).")]
        [SerializeField] private Vector3 spacing = new Vector3(0.34f, 0.4f, 0.35f);

        [Tooltip("단체 도시락 박스 하나가 앞뒤로 차지하는 줄 수.")]
        [SerializeField] private int boxRows = 2;

        // 칸마다 놓인 것. 박스는 차지하는 칸마다 같은 것이 들어 있다.
        private Item[] loads;
        // 짐칸은 배달날에만 켜져 그 전에는 Awake가 불리지 않으므로 처음 쓸 때 만든다.
        private Item[] Loads => loads ?? (loads = new Item[slots.x * slots.y * slots.z]);

        private void Update() => entrance.enabled = interactor.HeldWhole != null && CanReceive(interactor.HeldWhole);

        // 실려 있는 menu의 개수. 봉투를 도로 꺼내거나 봉투에서 하나를 빼면 바로 줄어든다.
        public int CountOf(MenuData menu)
        {
            var count = 0;
            var seen = new HashSet<Item>();
            for (var i = 0; i < Loads.Length; i++)
                if (IsLoaded(i) && seen.Add(Loads[i])) count += CountIn(Loads[i], menu);
            return count;
        }

        public bool CanReceive(Item item)
        {
            if (!story.IsDeliveryDay || settlement.Busy || CountIn(item, story.Active.Menu) <= 0 || FreeSlot(Rows(item)) < 0) return false;
            // 쌓아 든 것 중에 빈 박스나 다른 물건이 있으면 싣지 않는다.
            if (item.TryGetComponent<StackTop>(out var stack))
                foreach (var rider in stack.Riders)
                    if (rider != null && (!rider.TryGetComponent<Item>(out var on) || CountIn(on, story.Active.Menu) <= 0)) return false;
            return true;
        }

        // 쌓아 든 박스는 위에 얹힌 것까지 차례로 싣는다.
        public void Receive(Item item)
        {
            var riders = new List<Item>();
            if (item.TryGetComponent<StackTop>(out var stack))
            {
                foreach (var rider in stack.Riders)
                    if (rider != null && rider.TryGetComponent<Item>(out var on)) riders.Add(on);
                stack.Drop();
            }
            Load(item);
            foreach (var rider in riders) Load(rider);
        }

        private void Load(Item item)
        {
            var rows = Rows(item);
            var slot = FreeSlot(rows);
            for (var r = 0; r < rows; r++) Loads[slot + r * slots.x] = item;
            item.PutInto(firstSlot, LocalPosition(slot, rows), true);
            item.transform.localRotation = Turn(rows);
        }

        public bool TryGetPreviewPose(Item item, out Pose pose)
        {
            var rows = Rows(item);
            pose = new Pose(firstSlot.TransformPoint(LocalPosition(FreeSlot(rows), rows)), firstSlot.rotation * Turn(rows));
            return true;
        }

        // 봉투는 직접 집으므로 꺼내기는 없다.
        public bool CanUnload => false;

        public Item Docked => null;

        public Item Unload() => null;

        // 배달할 곳에 들고 들어갈 것 하나. 주문한 메뉴가 가장 많이 든 것(가득 찬 단체 도시락 박스)을 꺼낸다.
        public Item TakeFullest(MenuData menu)
        {
            Item best = null;
            for (var i = Loads.Length - 1; i >= 0; i--)
                if (IsLoaded(i) && (best == null || CountIn(Loads[i], menu) > CountIn(best, menu))) best = Loads[i];
            return best;
        }

        // 배달을 마치면 실었던 봉투를 모두 없앤다.
        public void Clear()
        {
            for (var i = 0; i < Loads.Length; i++)
                if (IsLoaded(i)) Destroy(Loads[i].gameObject);
        }

        private bool IsLoaded(int slot) => Loads[slot] != null && Loads[slot].transform.parent == firstSlot;

        private int Rows(Item item) => item.TryGetComponent<GroupBox>(out _) ? boxRows : 1;

        // 박스는 긴 쪽이 짐칸 앞뒤로 가게 돌려 놓는다.
        private static Quaternion Turn(int rows) => rows > 1 ? Quaternion.Euler(0f, 90f, 0f) : Quaternion.identity;

        // 앞뒤로 rows줄이 빈 첫 자리.
        private int FreeSlot(int rows)
        {
            for (var i = 0; i < Loads.Length; i++)
            {
                if (i / slots.x % slots.y + rows > slots.y) continue;
                var free = true;
                for (var r = 0; r < rows; r++) free &= !IsLoaded(i + r * slots.x);
                if (free) return i;
            }
            return -1;
        }

        private Vector3 LocalPosition(int slot, int rows) => new Vector3(
            slot % slots.x * spacing.x, slot / (slots.x * slots.y) * spacing.y, -(slot / slots.x % slots.y + (rows - 1) * 0.5f) * spacing.z);

        private static int CountIn(Item load, MenuData menu)
        {
            var foods = load.TryGetComponent<TakeoutBag>(out var bag) ? bag.Foods : load.TryGetComponent<GroupBox>(out var box) ? box.Foods : System.Array.Empty<Item>();
            var count = 0;
            foreach (var food in foods)
                if (TakeoutBag.TryGetMenu(food, out var made, out _, out _) && made == menu) count++;
            return count;
        }
    }
}
