// 접힌 비닐봉투 더미. 남은 장수만 숫자로 들고, 한 장 꺼내면 펼친 빈 봉투를 만들어 준다. 빈 봉투는 되돌려 받고, 다 쓰면 더미가 사라진다
using Dosirak.Data;
using Dosirak.Interaction;
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class BagStack : MonoBehaviour, IPieceSource
    {
        [SerializeField] private Item bagPrefab;
        [SerializeField] private ItemData bagKind;
        [Tooltip("처음 장수. 이만큼 있을 때 모델 두께 그대로다.")]
        [SerializeField] private int startCount = 100;
        [Tooltip("남은 장수만큼 위아래로 얇아지는 모델(Item의 Visual).")]
        [SerializeField] private Transform stackVisual;
        [Tooltip("한 장 남았을 때의 두께 배율.")]
        [SerializeField] private float minScale = 0.05f;

        private BoxCollider box;
        private Vector3 fullCenter;
        private Vector3 fullSize;
        private Vector3 fullScale;

        public int Count { get; private set; }
        public int MaxCount => startCount;
        public ItemData NextKind => Count > 0 ? bagKind : null;

        private void Awake() => Count = startCount;

        // Item.Awake가 모델 크기와 충돌 상자를 정한 뒤에 그 값을 가득 찬 두께로 삼는다.
        private void Start()
        {
            box = GetComponent<BoxCollider>();
            fullCenter = box.center;
            fullSize = box.size;
            fullScale = stackVisual.localScale;
            Refresh();
        }

        // 저장한 장수를 되돌린다.
        public void Restore(int count)
        {
            Count = count;
            Refresh();
        }

        public bool CanTake(Item tool) => Count > 0;

        // 든 완성 음식을 새 봉투에 바로 담을 수 있는지.
        public bool CanBag(Item food) => Count > 0 && bagPrefab.GetComponent<TakeoutBag>().CanReceive(food);

        public Item TakeOne(Item tool)
        {
            var bag = ItemFactory.Create(bagPrefab, bagKind);
            bag.transform.SetPositionAndRotation(transform.position, transform.rotation);
            Count--;
            if (Count <= 0) Destroy(gameObject);
            else Refresh();
            return bag;
        }

        public bool CanReturn(Item item) =>
            Count < startCount && item.Data == bagKind && item.TryGetComponent<TakeoutBag>(out var bag) && bag.IsEmpty;

        public void Return(Item item)
        {
            Destroy(item.gameObject);
            Count++;
            Refresh();
        }

        private void Refresh()
        {
            if (box == null) return;
            var ratio = Mathf.Max(minScale, (float)Count / startCount);
            stackVisual.localScale = new Vector3(fullScale.x, fullScale.y * ratio, fullScale.z);
            var bottom = fullCenter.y - fullSize.y * 0.5f;
            box.size = new Vector3(fullSize.x, fullSize.y * ratio, fullSize.z);
            box.center = new Vector3(fullCenter.x, bottom + box.size.y * 0.5f, fullCenter.z);
        }
    }
}
