// 위에 물건을 올릴 수 있는 물건(누운 쌀 포대, 사각 도시락, 재료 팩). 들면 위에 쌓인 것을 함께 들고, 내려놓으면 함께 내려놓는다
using System.Collections.Generic;
using Dosirak.Cooking;
using UnityEngine;

namespace Dosirak.Placement
{
    [RequireComponent(typeof(BoxCollider))]
    public class StackTop : MonoBehaviour
    {
        [Tooltip("윗면 위로 함께 들 것을 찾는 높이(m). 이 안에 쌓인 것을 모두 함께 든다.")]
        [SerializeField] private float riderHeight = 1.5f;
        [Tooltip("윗면에 닿아 있다고 보는 여유(m).")]
        [SerializeField] private float riderTolerance = 0.03f;

        [Tooltip("위에 쌓인 것까지 함께 들 때 손 위치에서 더 옮기는 거리(m). 하나만 들 때는 Item의 값을 쓴다.")]
        [SerializeField] private Vector3 holdOffset;

        [Tooltip("있으면 아래 것 가운데에 맞추지 않고 윗면의 겨눈 자리에 자유롭게 올린다(사각 도시락). 꺼 둔 충돌 상자를 가진 자식이다.")]
        [SerializeField] private PlaceSurface surface;

        [Tooltip("서로 쌓을 수 있는 묶음. 같은 묶음끼리만 가운데에 맞춰 쌓는다. 0은 쌀 포대, 1은 작은 팩, 2는 큰 팩이다.")]
        [SerializeField] private int group;
        [Tooltip("윗면 가운데에서 이 비율 안을 가리켜야 가운데에 맞춰 쌓인다. 1이면 윗면 어디든 된다.")]
        [Range(0f, 1f)] [SerializeField] private float snapShare = 1f;

        private BoxCollider box;
        // 함께 든 것까지 더한 꼭대기 높이(루트 기준 m).
        private float liftedTop;
        private readonly Collider[] found = new Collider[64];
        private readonly List<Transform> riders = new List<Transform>();
        private readonly List<Transform> riderParents = new List<Transform>();
        private readonly List<Collider> colliders = new List<Collider>();
        private readonly List<bool> colliderStates = new List<bool>();
        private readonly List<Collider> buffer = new List<Collider>();
        private readonly List<Collider> candidates = new List<Collider>();
        private readonly List<Transform> candidateRoots = new List<Transform>();
        private readonly List<float> supports = new List<float>();

        // 함께 들고 있는 것이 있는지. 들고 있을 때만 의미가 있다.
        public bool HasRiders => riders.Count > 0;

        // 함께 들고 있는 것들. 저장할 때 읽는다.
        public IReadOnlyList<Transform> Riders => riders;

        public Vector3 HoldOffset => holdOffset;

        // 재료 팩인지. 쌓은 채 들면 꺼내거나 넣지 않고 내려놓기만 한다.
        public bool IsPack => group > 0;

        // held를 이 물건 윗면의 point를 가리켜 가운데에 맞춰 쌓을 수 있는지.
        public bool CanStack(StackTop held, Vector3 point)
        {
            if (Free || held.Free || held.group != group) return false;
            var local = Quaternion.Inverse(transform.rotation) * (point - transform.position) - box.center;
            return Mathf.Abs(local.x) <= box.size.x * 0.5f * snapShare && Mathf.Abs(local.z) <= box.size.z * 0.5f * snapShare;
        }

        // 겨눈 자리에 자유롭게 올리는 물건인지. 아니면 가운데에 맞춰 올린다.
        public bool Free => surface != null;

        // 자유롭게 올릴 윗면. 담긴 것에 따라 바뀌는 충돌 상자에 맞춘다.
        public PlaceSurface Surface
        {
            get
            {
                var top = surface.GetComponent<BoxCollider>();
                top.center = box.center;
                top.size = box.size;
                return surface;
            }
        }

        // 위에 얹힌 것이 있는지. 들고 있으면 함께 든 것, 놓여 있으면 윗면에 닿은 것을 본다.
        public bool Loaded
        {
            get
            {
                if (HasRiders) return true;
                if (!box.enabled) return false;
                Gather();
                var loaded = HasRiders;
                riders.Clear();
                return loaded;
            }
        }

        // 놓을 자리를 잴 상자. 함께 든 것이 있으면 그 꼭대기까지 늘인다.
        public Bounds WithRiders(Bounds own)
        {
            if (HasRiders) own.max = new Vector3(own.max.x, Mathf.Max(own.max.y, liftedTop), own.max.z);
            return own;
        }

        private void Awake() => box = GetComponent<BoxCollider>();

        // 위에 쌓인 것을 자식으로 붙이고 충돌체를 끈다. 들기 직전(충돌체가 켜져 있을 때) 부른다.
        public void Lift()
        {
            Drop();
            Gather();
            foreach (var rider in riders)
            {
                riderParents.Add(rider.parent);
                rider.SetParent(transform, true);
                rider.GetComponentsInChildren(true, buffer);
                foreach (var c in buffer)
                {
                    colliders.Add(c);
                    colliderStates.Add(c.enabled);
                    c.enabled = false;
                }
            }
        }

        // 함께 든 것을 원래 부모로 돌려놓고 충돌체를 되살린다. 내려놓은 뒤에 부른다.
        public void Drop()
        {
            // 들고 있는 동안 다음 날 폐기로 사라진 것은 건너뛴다.
            for (var i = 0; i < riders.Count; i++)
                if (riders[i] != null) riders[i].SetParent(riderParents[i], true);
            for (var i = 0; i < colliders.Count; i++)
                if (colliders[i] != null) colliders[i].enabled = colliderStates[i];
            riders.Clear();
            riderParents.Clear();
            colliders.Clear();
            colliderStates.Clear();
        }

        // 놓인 채 낮아질 때(다 쓴 포대가 납작해질 때) 위에 쌓인 것을 그만큼 내린다.
        public void LowerRiders(float drop)
        {
            Gather();
            foreach (var rider in riders) rider.position += Vector3.down * drop;
            riders.Clear();
        }

        // 윗면 위 기둥 공간에서 중심이 윗면 안에 있고, 윗면이나 이미 찾은 것의 윗면에 바닥이 닿아 있는 물건과 기구를 찾는다.
        // 닿아 있는 것만 이어 가므로 냉장고 위 칸 선반에 놓인 것처럼 떨어져 있는 것은 잡히지 않는다.
        private void Gather()
        {
            // 같은 프레임에 막 놓은 것도 찾도록 물리 위치를 먼저 맞춘다.
            Physics.SyncTransforms();
            var t = transform;
            var toLocal = Quaternion.Inverse(t.rotation);
            var top = box.center.y + box.size.y * 0.5f;
            var topY = (t.position + t.rotation * new Vector3(0f, top, 0f)).y;
            var localCenter = new Vector3(box.center.x, top + riderHeight * 0.5f, box.center.z);
            var half = new Vector3(box.size.x * 0.5f, riderHeight * 0.5f, box.size.z * 0.5f);
            var count = Physics.OverlapBoxNonAlloc(t.position + t.rotation * localCenter, half, found, t.rotation, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (var i = 0; i < count; i++)
            {
                var c = found[i];
                var root = CarryRoot(c.transform);
                if (root == null || root == t || root.IsChildOf(t) || riders.Contains(root)) continue;
                var bounds = c.bounds;
                if (bounds.min.y < topY - riderTolerance) continue;
                // 냉장고 안에 놓인 것을 들면 위 선반이 기둥에 걸린다. 그 기구 자체가 윗면보다 아래에서 시작하면 얹힌 것이 아니다.
                if (root.TryGetComponent<Movable>(out var other) && root.position.y + other.LocalBox.min.y < topY - riderTolerance) continue;
                var local = toLocal * (bounds.center - t.position);
                if (Mathf.Abs(local.x - box.center.x) > half.x || Mathf.Abs(local.z - box.center.z) > half.z) continue;
                candidates.Add(c);
                candidateRoots.Add(root);
            }
            supports.Add(topY);
            for (var added = true; added;)
            {
                added = false;
                for (var i = 0; i < candidates.Count; i++)
                {
                    var root = candidateRoots[i];
                    if (riders.Contains(root) || !Touches(candidates[i].bounds.min.y)) continue;
                    riders.Add(root);
                    // 찾은 것의 모든 충돌체 윗면이 다음 받침이 된다.
                    for (var j = 0; j < candidates.Count; j++)
                        if (candidateRoots[j] == root) supports.Add(candidates[j].bounds.max.y);
                    added = true;
                }
            }
            liftedTop = Mathf.Max(supports.ToArray()) - t.position.y;
            candidates.Clear();
            candidateRoots.Clear();
            supports.Clear();
        }

        private bool Touches(float bottom)
        {
            foreach (var s in supports)
                if (Mathf.Abs(bottom - s) <= riderTolerance) return true;
            return false;
        }

        // 충돌체에서 위로 올라가며 가장 바깥의 물건이나 기구 루트를 찾는다.
        private static Transform CarryRoot(Transform t)
        {
            Transform result = null;
            for (; t != null; t = t.parent)
                if (t.GetComponent<Item>() != null || t.GetComponent<Movable>() != null) result = t;
            return result;
        }
    }
}
