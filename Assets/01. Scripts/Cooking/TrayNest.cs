// 빈 공용 트레이끼리 안에 겹쳐 쌓는 컴포넌트. 위 트레이는 아래 트레이의 자식이 되고, 놓인 더미는 맨 위 트레이만 시선에 맞는다
using UnityEngine;

namespace Dosirak.Cooking
{
    [RequireComponent(typeof(Item), typeof(PieceContainer))]
    public class TrayNest : MonoBehaviour
    {
        [Tooltip("겹친 위 트레이가 아래 트레이보다 높이 앉는 높이(m).")]
        [SerializeField] private float nestHeight = 0.014f;
        [Tooltip("한 더미에 겹칠 수 있는 트레이 수.")]
        [SerializeField] private int maxCount = 5;

        private Item item;
        private PieceContainer contents;
        private BoxCollider box;
        private TrayNest upper;

        public bool IsEmpty => contents.Last == null;
        // 이 트레이 안에 다른 트레이가 겹쳐 있는지(이 트레이가 더미의 맨 위가 아닌지).
        public bool HasUpper => upper != null && upper.transform.parent == transform;
        // 2개 이상 겹친 더미에 속해 있는지.
        public bool InStack => HasUpper || Lower != null;
        // 더미 맨 아래 트레이. 더미를 통째로 들 때 이것을 든다.
        public Item BottomItem => Bottom().item;

        private TrayNest Lower => transform.parent != null && transform.parent.TryGetComponent<TrayNest>(out var below) && below.upper == this ? below : null;

        private void Awake()
        {
            item = GetComponent<Item>();
            contents = GetComponent<PieceContainer>();
            box = GetComponent<BoxCollider>();
        }

        // 놓인 더미는 맨 위 트레이만 시선에 맞고, 손에 든 더미는 하나도 맞지 않는다.
        // 위 트레이를 집어 가 혼자 남으면, 놓여 있을 때 다시 맞게 한다.
        private void LateUpdate()
        {
            var wasStacked = upper != null;
            if (upper != null && upper.transform.parent != transform) upper = null;
            if (upper == null && Lower == null)
            {
                if (wasStacked) box.enabled = transform.parent == null;
                return;
            }
            var hittable = upper == null && Bottom().transform.parent == null;
            if (box.enabled != hittable) box.enabled = hittable;
        }

        // 든 트레이나 더미(held)를 이 트레이 더미 맨 위에 겹칠 수 있는지. 놓인 더미여야 하고(워머 칸, 상자 안은 안 된다), 합쳐서 maxCount개까지다.
        public bool CanNest(TrayNest held)
        {
            if (held == null || held.Lower != null) return false;
            var bottom = Bottom();
            if (bottom.transform.parent != null || bottom == held) return false;
            var top = bottom.Top(out var count);
            var heldTop = held.Top(out var heldCount);
            return top.IsEmpty && heldTop.IsEmpty && held.IsEmpty && count + heldCount <= maxCount;
        }

        // 겹쳐 넣을 자리(미리보기용).
        public Pose NestPose()
        {
            var t = Bottom().Top(out _).transform;
            return new Pose(t.position + t.up * nestHeight, t.rotation);
        }

        public void Nest(TrayNest held)
        {
            var top = Bottom().Top(out _);
            held.item.PutInto(top.transform, Vector3.up * nestHeight, true);
            top.upper = held;
            top.box.enabled = false;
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
