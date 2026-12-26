// 빈 공용 트레이끼리, 빈 일회용 보울끼리, 보울 뚜껑끼리 안에 겹쳐 쌓는 컴포넌트. 위 트레이는 아래 트레이의 자식이 되고, 맨 아래 트레이의 충돌 상자가 더미 전체를 덮는다
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item))]
    public class TrayNest : MonoBehaviour
    {
        [Tooltip("겹친 위 트레이가 아래 트레이보다 높이 앉는 높이(m).")]
        [SerializeField] private float nestHeight = 0.025f;
        [Tooltip("한 더미에 겹칠 수 있는 트레이 수.")]
        [SerializeField] private int maxCount = 5;
        [Tooltip("씬에 미리 놓은 것. 시작할 때 이 순서대로 이 더미 위에 겹친다(작업대의 보울 더미).")]
        [SerializeField] private TrayNest[] startNested = new TrayNest[0];
        [Tooltip("더미에서 하나씩 꺼내 손에 겹쳐 들 수 있는 최대 개수(뚜껑, 보울, 사각 도시락 용기). 1이면 하나를 든 채 더 꺼내지 않는다.")]
        [SerializeField] private int maxInHand = 1;

        private Item item;
        private PieceContainer contents;
        private RiceBowl bowl;
        private SquareLunchbox lunchbox;
        private BoxCollider box;
        // 지금 충돌 상자를 위로 늘려 둔 높이. 원래 크기는 Item이 데이터로 정하므로 늘린 만큼만 기억한다.
        private float stretch;
        private TrayNest upper;

        // 트레이는 담긴 낱개로, 보울과 사각 도시락 용기는 밥과 얹은 것으로 빈지 본다.
        public bool IsEmpty => contents != null ? contents.Last == null : lunchbox != null ? lunchbox.IsEmpty : bowl == null || bowl.IsEmpty;
        // 담는 것이 없는 뚜껑인지.
        public bool IsLid => contents == null && lunchbox == null && bowl == null;
        public Item Item => item;
        // 바로 위에 겹친 트레이. 없으면 null이다.
        public TrayNest Upper => HasUpper ? upper : null;
        // 이 트레이 안에 다른 트레이가 겹쳐 있는지(이 트레이가 더미의 맨 위가 아닌지).
        public bool HasUpper => upper != null && upper.transform.parent == transform;
        // 2개 이상 겹친 더미에 속해 있는지.
        public bool InStack => HasUpper || Lower != null;
        // 이 트레이부터 위로 겹친 트레이 수(자기 포함).
        public int Count
        {
            get
            {
                Top(out var count);
                return count;
            }
        }
        // 이 트레이가 속한 더미 전체의 트레이 수(맨 아래부터 맨 위까지).
        public int StackCount => Bottom().Count;
        // 한 더미에 겹칠 수 있는 최대 개수.
        public int MaxCount => maxCount;
        // 더미 맨 아래 트레이. 더미를 통째로 들 때 이것을 든다.
        public Item BottomItem => Bottom().item;
        // 더미 맨 위 트레이. 하나만 들 때 이것을 든다.
        public Item TopItem => Bottom().Top(out _).item;

        // 이 트레이가 속한 더미의 맨 위 트레이.
        public TrayNest TopNest => Bottom().Top(out _);

        // 위에 다른 도시락이 얹힌 용기는 겹치지 않는다. 얹힌 것이 공중에 남기 때문이다.
        private bool Loaded => lunchbox != null && lunchbox.Loaded;

        private TrayNest Lower => transform.parent != null && transform.parent.TryGetComponent<TrayNest>(out var below) && below.upper == this ? below : null;

        private void Awake()
        {
            item = GetComponent<Item>();
            contents = GetComponent<PieceContainer>();
            bowl = GetComponent<RiceBowl>();
            lunchbox = GetComponent<SquareLunchbox>();
            box = GetComponent<BoxCollider>();
        }

        // Item.Awake가 끝난 뒤에 겹쳐야 해서 Start에서 처리한다.
        private void Start()
        {
            foreach (var t in startNested)
                if (t != null) Nest(t);
        }

        // 위 트레이를 집어 가면 그만큼 충돌 상자를 줄인다.
        private void LateUpdate()
        {
            if (upper == null || upper.transform.parent == transform) return;
            upper = null;
            Bottom().Fit();
        }

        // 든 트레이나 더미(held)를 이 트레이 더미 맨 위에 겹칠 수 있는지. 놓인 더미여야 하고(워머 칸, 상자 안은 안 된다), 합쳐서 maxCount개까지다.
        public bool CanNest(TrayNest held)
        {
            // 보울 더미에 뚜껑을 겹치지 않도록 같은 종류끼리만 겹친다.
            if (held == null || held.Lower != null || held.item.Data != item.Data) return false;
            var bottom = Bottom();
            if (bottom.transform.parent != null || bottom == held) return false;
            var top = bottom.Top(out var count);
            var heldTop = held.Top(out var heldCount);
            return top.IsEmpty && heldTop.IsEmpty && held.IsEmpty && count + heldCount <= maxCount && !top.Loaded && !held.Loaded;
        }

        // 든 더미(held)에서 이 더미로 옮길 수 있는 개수. 다 들어가지 않으면 남은 자리만큼이다. 겹칠 수 없으면 0이다.
        public int RoomFor(TrayNest held)
        {
            if (held == null || !CanNestOne(held.TopNest)) return 0;
            return Mathf.Min(held.Bottom().Count, maxCount - StackCount);
        }

        // 든 더미의 맨 위부터 count개를 하나씩 옮겨 겹친다.
        public void NestFrom(TrayNest held, int count)
        {
            var bottom = held.Bottom();
            for (var i = 0; i < count; i++) Nest(bottom.TopNest);
        }

        // 든 더미의 맨 위 하나(top)만 떼어 이 더미 맨 위에 겹칠 수 있는지. 든 더미 자기 자신에는 겹치지 않는다.
        public bool CanNestOne(TrayNest top)
        {
            if (top == null || top.HasUpper || top.item.Data != item.Data) return false;
            var bottom = Bottom();
            if (bottom.transform.parent != null || bottom == top.Bottom()) return false;
            var mine = bottom.Top(out var count);
            return mine.IsEmpty && top.IsEmpty && count < maxCount && !mine.Loaded;
        }

        // 손에 든 더미(이것)에 놓인 더미(placed)의 맨 위 하나를 떼어 겹칠 수 있는지. 같은 종류이고 손에 maxInHand개가 안 될 때만이다.
        public bool CanTakeOne(TrayNest placed)
        {
            if (placed == null || maxInHand <= 1 || placed.item.Data != item.Data) return false;
            var mine = Bottom();
            var theirs = placed.Bottom();
            if (mine == theirs || theirs.transform.parent != null) return false;
            var top = mine.Top(out var count);
            var theirTop = theirs.Top(out _);
            return count < maxInHand && top.IsEmpty && theirTop.IsEmpty && !mine.Loaded && !theirTop.Loaded;
        }

        // 하나씩 꺼내 손에 겹쳐 드는 종류인지.
        public bool StacksInHand => maxInHand > 1;

        // 겹쳐 넣을 자리(미리보기용).
        public Pose NestPose()
        {
            var t = Bottom().Top(out _).transform;
            return new Pose(t.position + t.up * nestHeight, t.rotation);
        }

        // 든 트레이나 더미를 맨 위에 겹친다. 겹친 트레이는 충돌 상자를 끄고, 맨 아래 트레이가 더미 높이만큼 덮는다.
        public void Nest(TrayNest held)
        {
            var bottom = Bottom();
            var top = bottom.Top(out _);
            held.item.PutInto(top.transform, Vector3.up * nestHeight);
            top.upper = held;
            for (var t = held; t != null; t = t.HasUpper ? t.upper : null) t.Fit();
            bottom.Fit();
        }

        // 맨 아래면 더미 높이만큼, 겹친 트레이면 원래 크기로 충돌 상자를 맞춘다. 켜고 끄는 것은 Item이 정한다.
        private void Fit()
        {
            var extra = Lower == null ? (Count - 1) * nestHeight : 0f;
            box.center += Vector3.up * ((extra - stretch) * 0.5f);
            box.size += Vector3.up * (extra - stretch);
            stretch = extra;
        }

        private TrayNest Bottom()
        {
            var t = this;
            while (t.Lower is TrayNest below) t = below;
            return t;
        }

        private TrayNest Top(out int count)
        {
            var t = this;
            count = 1;
            while (t.HasUpper)
            {
                t = t.upper;
                count++;
            }
            return t;
        }
    }
}
