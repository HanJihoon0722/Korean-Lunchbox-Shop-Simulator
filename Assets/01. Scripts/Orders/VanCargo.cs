// 배달날 봉고 짐칸. 주문한 메뉴가 든 봉투를 정해진 자리에 깊은 곳부터 차곡차곡 놓고, 실려 있는 도시락 개수를 센다
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Interaction;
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

        private TakeoutBag[] bags;
        // 짐칸은 배달날에만 켜져 그 전에는 Awake가 불리지 않으므로 처음 쓸 때 만든다.
        private TakeoutBag[] Bags => bags ?? (bags = new TakeoutBag[slots.x * slots.y * slots.z]);

        private void Update() => entrance.enabled = interactor.HeldWhole != null && CanReceive(interactor.HeldWhole);

        // 실려 있는 menu의 개수. 봉투를 도로 꺼내거나 봉투에서 하나를 빼면 바로 줄어든다.
        public int CountOf(MenuData menu)
        {
            var count = 0;
            for (var i = 0; i < Bags.Length; i++)
                if (IsLoaded(i)) count += CountIn(Bags[i], menu);
            return count;
        }

        public bool CanReceive(Item item) =>
            story.IsDeliveryDay && !settlement.Busy && FreeSlot() >= 0
            && item.TryGetComponent<TakeoutBag>(out var bag) && CountIn(bag, story.Active.Menu) > 0;

        public void Receive(Item item)
        {
            var slot = FreeSlot();
            Bags[slot] = item.GetComponent<TakeoutBag>();
            item.PutInto(firstSlot, LocalPosition(slot), true);
        }

        public bool TryGetPreviewPose(Item item, out Pose pose)
        {
            pose = new Pose(firstSlot.TransformPoint(LocalPosition(FreeSlot())), firstSlot.rotation);
            return true;
        }

        // 봉투는 직접 집으므로 꺼내기는 없다.
        public bool CanUnload => false;

        public Item Unload() => null;

        // 배달할 곳에 들고 들어갈 봉투 하나. 마지막에 실은 것을 꺼낸다.
        public Item TakeLast()
        {
            for (var i = Bags.Length - 1; i >= 0; i--)
                if (IsLoaded(i)) return Bags[i].GetComponent<Item>();
            return null;
        }

        // 배달을 마치면 실었던 봉투를 모두 없앤다.
        public void Clear()
        {
            for (var i = 0; i < Bags.Length; i++)
                if (IsLoaded(i)) Destroy(Bags[i].gameObject);
        }

        private bool IsLoaded(int slot) => Bags[slot] != null && Bags[slot].transform.parent == firstSlot;

        private int FreeSlot()
        {
            for (var i = 0; i < Bags.Length; i++)
                if (!IsLoaded(i)) return i;
            return -1;
        }

        private Vector3 LocalPosition(int slot) => new Vector3(
            slot % slots.x * spacing.x, slot / (slots.x * slots.y) * spacing.y, -(slot / slots.x % slots.y) * spacing.z);

        private static int CountIn(TakeoutBag bag, MenuData menu)
        {
            var count = 0;
            foreach (var food in bag.Foods)
                if (TakeoutBag.TryGetMenu(food, out var made, out _, out _) && made == menu) count++;
            return count;
        }
    }
}
