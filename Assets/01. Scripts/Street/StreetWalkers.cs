// 가게 앞과 건너편 인도를 걸어 다니는 행인을 채우고, 그중 가게로 걸어오던 사람을 손님으로 내주고, 다녀간 손님을 다시 걷게 하는 MonoBehaviour
using System;
using System.Collections.Generic;
using Dosirak.Data;
using Dosirak.Orders;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Dosirak.Street
{
    public class StreetWalkers : MonoBehaviour
    {
        [Serializable]
        private class Side
        {
            [Tooltip("걷는 길들(가는 방향마다 하나). 꺾이는 점은 월드 좌표이고, 첫 점에서 나타나 끝 점에서 사라진다.")]
            public Route[] routes;
            [Tooltip("이 인도 전체를 걷는 사람 수. 낮 기준이다.")]
            public int count = 8;
            [Tooltip("가게 쪽 인도인지. 손님은 이쪽에서만 고른다.")]
            public bool shopSide;
        }

        [Serializable]
        private class Route
        {
            public Vector3[] points;
            [NonSerialized] public StreetPath path;
        }

        private class Walker
        {
            public Transform body;
            public Animator animator;
            public Side side;
            public Route route;
            public float distance;
            // 길에서 옆으로 비킨 거리. 손님이었다가 돌아온 사람은 offset에서 시작해 길로 붙는다.
            public float shift;
            public Vector3 offset;
            // 플레이어를 비켜 가느라 옆으로 더 옮긴 거리.
            public float dodge;
            public bool moving;
            public WalkStyle style;
            // 지금 걷는 속도(m/초). 느린 앞사람 뒤에서는 그 속도에 맞춘다.
            public float speed;
        }

        private static readonly int MovingParam = Animator.StringToHash("Moving");
        private static readonly int WalkRateParam = Animator.StringToHash("WalkRate");

        [SerializeField] private CustomerFlowData flow;
        [SerializeField] private RuntimeAnimatorController animatorController;
        [SerializeField] private BusinessDay day;
        [SerializeField] private Side[] sides;
        [Tooltip("모퉁이를 둥글게 도는 거리(m).")]
        [SerializeField] private float cornerDistance = 1.2f;
        [Tooltip("사람마다 길에서 옆으로 비키는 최대 거리(m).")]
        [SerializeField] private float maxShift = 0.12f;
        [Tooltip("같은 길에서 앞사람과 벌리는 최소 거리(m).")]
        [SerializeField] private float minGap = 3f;
        [Tooltip("느린 앞사람과 이만큼(m) 가까워지면 같은 속도로 따라간다.")]
        [SerializeField] private float followGap = 1.3f;
        [Tooltip("이 시각(시)부터는 사람이 줄어든다.")]
        [SerializeField] private float nightHour = 19f;
        [Range(0f, 1f)] [SerializeField] private float nightShare = 0.6f;
        [Tooltip("행인이 비켜 갈 플레이어.")]
        [SerializeField] private Transform player;
        [Tooltip("플레이어와 옆으로 이만큼(m) 떨어져 지나간다.")]
        [SerializeField] private float playerGap = 0.75f;
        [Tooltip("플레이어가 앞으로 이만큼(m) 안에 있으면 비키기 시작한다.")]
        [SerializeField] private float dodgeAhead = 2.5f;
        [Tooltip("플레이어가 갑자기 막아서면 이만큼(m) 안에서는 멈춰 선다.")]
        [SerializeField] private float stopGap = 0.45f;
        [Tooltip("손님으로 고를 때 가게 자리까지 옆으로 남은 최소 거리(m). 너무 가까우면 갑자기 꺾는다.")]
        [SerializeField] private float minApproach = 2.5f;

        private readonly List<Walker> walkers = new List<Walker>();
        // 나와 있는 사람마다 어느 프리팹인지. 손님이 되어 가게에 가 있는 사람도 들어 있다.
        private readonly Dictionary<GameObject, GameObject> looks = new Dictionary<GameObject, GameObject>();
        private readonly List<GameObject> free = new List<GameObject>();

        private void Awake()
        {
            foreach (var side in sides)
                foreach (var route in side.routes) route.path = new StreetPath(route.points, cornerDistance);
        }

        private void OnEnable() => day.DayStarted += Scatter;
        private void OnDisable() => day.DayStarted -= Scatter;
        private void Start() => Scatter();

        // 길 곳곳에 고루 흩어 놓는다. 시작할 때와 다음 날로 넘어갈 때 부른다.
        private void Scatter()
        {
            foreach (var walker in walkers)
                if (walker.body != null) Destroy(walker.body.gameObject);
            walkers.Clear();
            looks.Clear();
            foreach (var side in sides)
                for (var i = 0; i < side.count; i++)
                {
                    var route = side.routes[i % side.routes.Length];
                    var share = side.count / (float)side.routes.Length;
                    Add(side, route, route.path.Length * Mathf.Repeat((i / side.routes.Length + Random.Range(0.15f, 0.85f)) / share, 1f), RandomBody());
                }
        }

        // 같은 모습이 함께 보이지 않게, 지금 나와 있지 않은 모습 가운데 고른다. 모두 나와 있으면 아무나 고른다.
        private GameObject RandomBody()
        {
            free.Clear();
            free.AddRange(flow.CustomerPrefabs);
            foreach (var look in looks)
                if (look.Key != null) free.Remove(look.Value);
            return free.Count > 0 ? free[Random.Range(0, free.Count)] : flow.CustomerPrefabs[Random.Range(0, flow.CustomerPrefabs.Count)];
        }

        private Walker Add(Side side, Route route, float distance, GameObject prefab)
        {
            var body = Instantiate(prefab, transform);
            body.name = "행인";
            looks[body] = prefab;
            var walker = new Walker { body = body.transform, animator = body.GetComponentInChildren<Animator>(), side = side, route = route, distance = distance, shift = Random.Range(-maxShift, maxShift) };
            walker.animator.runtimeAnimatorController = animatorController;
            walker.animator.applyRootMotion = false;
            // 모두 같은 발로 걷지 않게 걸음 시작을 흩트린다.
            walker.animator.Play(0, 0, Random.value);
            walker.style = WalkStyle.Of(walker.animator, flow.WalkStyle);
            SetMoving(walker, true);
            Place(walker);
            walkers.Add(walker);
            return walker;
        }

        private void SetMoving(Walker walker, bool moving)
        {
            walker.moving = moving;
            walker.animator.SetBool(MovingParam, moving);
            SetSpeed(walker);
        }

        // 사람마다 걷는 속도가 조금씩 달라서, 같은 길의 앞사람을 뚫고 지나가지 않게 가까워지면 속도를 맞춘다.
        private void SetSpeed(Walker walker)
        {
            walker.speed = flow.WalkSpeed * walker.style.Pace;
            foreach (var other in walkers)
            {
                var gap = other.distance - walker.distance;
                if (other.route == walker.route && gap > 0f && gap < followGap && other.speed < walker.speed) walker.speed = other.speed;
            }
            walker.animator.SetFloat(WalkRateParam, walker.speed / flow.WalkClipSpeed);
        }

        private void Update()
        {
            for (var i = walkers.Count - 1; i >= 0; i--)
            {
                var walker = walkers[i];
                var blocked = Dodge(walker);
                if (walker.moving == blocked) SetMoving(walker, !blocked);
                if (blocked)
                {
                    Place(walker);
                    continue;
                }
                SetSpeed(walker);
                walker.distance += walker.speed * Time.deltaTime;
                walker.offset = Vector3.MoveTowards(walker.offset, Vector3.zero, flow.WalkSpeed * 0.4f * Time.deltaTime);
                Place(walker);
                if (walker.distance < walker.route.path.Length) continue;
                looks.Remove(walker.body.gameObject);
                Destroy(walker.body.gameObject);
                walkers.RemoveAt(i);
            }
            foreach (var side in sides) Refill(side);
        }

        // 모자라면 길 시작에서 한 사람씩 들인다. 앞사람과 너무 붙으면 기다린다.
        private void Refill(Side side)
        {
            var now = 0;
            foreach (var walker in walkers)
                if (walker.side == side) now++;
            if (now >= Mathf.RoundToInt(side.count * (day.Minutes >= nightHour * 60f ? nightShare : 1f))) return;
            // 아무 때나 들어오게 매 프레임 조금씩 확률로 뽑는다.
            if (Random.value > Time.deltaTime * 0.25f) return;
            var route = side.routes[Random.Range(0, side.routes.Length)];
            if (RoomAtStart(route)) Add(side, route, 0f, RandomBody());
        }

        private bool RoomAtStart(Route route)
        {
            foreach (var walker in walkers)
                if (walker.route == route && walker.distance < minGap) return false;
            return true;
        }

        // 앞에 있는 플레이어나 인도를 달리는 스쿠터를 먼 쪽 옆으로 비킨다. 그래도 코앞이 막혀 있으면 true다.
        private bool Dodge(Walker walker)
        {
            if (player == null) return false;
            var from = player.position;
            foreach (var scooter in RiderScooter.Running)
                if ((scooter.transform.position - walker.body.position).sqrMagnitude < (from - walker.body.position).sqrMagnitude) from = scooter.transform.position;
            var to = Quaternion.Inverse(walker.body.rotation) * (from - walker.body.position);
            // 길 가운데에서 잰 플레이어의 옆 자리. 비킨 만큼을 되돌려 잰다.
            var side = to.x + walker.dodge;
            var near = to.z > -playerGap && to.z < dodgeAhead && Mathf.Abs(side) < playerGap && Mathf.Abs(to.y) < 1f;
            var target = near ? side + (side > 0f ? -playerGap : playerGap) : 0f;
            walker.dodge = Mathf.MoveTowards(walker.dodge, target, flow.WalkSpeed * 0.6f * Time.deltaTime);
            return near && to.z > 0f && new Vector2(to.x, to.z).magnitude < stopGap;
        }

        private static void Place(Walker walker)
        {
            var path = walker.route.path;
            var point = path.PointAt(walker.distance);
            var heading = path.PointAt(walker.distance + 0.4f) - path.PointAt(walker.distance - 0.4f);
            var facing = Quaternion.LookRotation(heading);
            var next = point + facing * Vector3.right * (walker.shift + walker.dodge) + walker.offset;
            walker.body.SetPositionAndRotation(next, Quaternion.RotateTowards(walker.body.rotation, facing, walker.offset == Vector3.zero ? 360f : 220f * Time.deltaTime));
        }

        // 가게 쪽 인도에서 at(줄 자리)으로 걸어오던 사람 중 가장 가까운 사람을 내준다. maxDistance보다 멀면 고르지 않는다. 없으면 null이다.
        public GameObject TakeNearest(Vector3 at, float maxDistance)
        {
            Walker best = null;
            var nearest = maxDistance;
            foreach (var walker in walkers)
            {
                if (!walker.side.shopSide) continue;
                var ahead = Ahead(walker, at);
                if (ahead < minApproach || ahead >= nearest) continue;
                best = walker;
                nearest = ahead;
            }
            if (best == null) return null;
            walkers.Remove(best);
            best.body.SetParent(null, true);
            return best.body.gameObject;
        }

        // 그 사람이 가던 길로 at 옆까지 남은 거리. 이미 지나쳤으면 음수다.
        private static float Ahead(Walker walker, Vector3 at) => walker.route.path.DistanceTo(at) - walker.distance;

        // body 모습의 사람을 가게 쪽 길 시작에서 걸려 보낸다. at 옆까지 left(m)만큼 남으면 arrive에 넘긴다(전화로 받은 단체 손님).
        public System.Collections.IEnumerator WalkIn(GameObject prefab, Vector3 at, float left, Action<GameObject> arrive)
        {
            var side = Array.Find(sides, s => s.shopSide);
            var route = Shortest(side, at);
            var walker = Add(side, route, 0f, prefab);
            while (walker.body != null && Ahead(walker, at) > left) yield return null;
            if (walker.body == null) yield break;
            walkers.Remove(walker);
            walker.body.SetParent(null, true);
            arrive(walker.body.gameObject);
        }

        // WalkIn이 넘길 때까지 걸리는 시간(초).
        public float WalkInSeconds(Vector3 at, float left) => (Shortest(Array.Find(sides, s => s.shopSide), at).path.DistanceTo(at) - left) / flow.WalkSpeed;

        private static Route Shortest(Side side, Vector3 at)
        {
            var best = side.routes[0];
            foreach (var route in side.routes)
                if (route.path.DistanceTo(at) < best.path.DistanceTo(at)) best = route;
            return best;
        }

        // 손님이 볼일을 보고 돌아갈 자리. 가던 방향(heading)의 길에서 at보다 ahead(m) 앞이다.
        public Vector3 WayOut(Vector3 at, Vector3 heading, float ahead)
        {
            var route = Toward(heading, at);
            return route.path.PointAt(route.path.DistanceTo(at) + ahead);
        }

        // 다녀간 손님을 가던 방향으로 다시 걷게 한다.
        public void Resume(GameObject body, Vector3 heading)
        {
            var side = Array.Find(sides, s => s.shopSide);
            var route = Toward(heading, body.transform.position);
            var walker = new Walker { body = body.transform, animator = body.GetComponentInChildren<Animator>(), side = side, route = route, distance = route.path.DistanceTo(body.transform.position) };
            walker.style = WalkStyle.Of(walker.animator, flow.WalkStyle);
            walker.offset = body.transform.position - route.path.PointAt(walker.distance);
            body.transform.SetParent(transform, true);
            body.name = "행인";
            SetMoving(walker, true);
            walkers.Add(walker);
        }

        private Route Toward(Vector3 heading, Vector3 at)
        {
            var side = Array.Find(sides, s => s.shopSide);
            var best = side.routes[0];
            var most = float.NegativeInfinity;
            foreach (var route in side.routes)
            {
                var d = route.path.DistanceTo(at);
                var along = Vector3.Dot((route.path.PointAt(d + 1f) - route.path.PointAt(d)).normalized, heading.normalized);
                if (along <= most) continue;
                most = along;
                best = route;
            }
            return best;
        }
    }
}
