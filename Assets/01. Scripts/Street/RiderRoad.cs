// 배달 기사 스쿠터가 오가는 길과 가게 앞 도로변에 세우는 자리를 맡는 MonoBehaviour
using System.Collections.Generic;
using UnityEngine;

namespace Dosirak.Street
{
    public class RiderRoad : MonoBehaviour
    {
        // 인도 위에 세우는 자리 하나. 자리 번호는 도로변 자리(spots) 뒤로 이어진다.
        [System.Serializable]
        private class SidewalkSpot
        {
            public Vector3 spot;
            [Tooltip("도로에서 턱을 넘어 자리로 올라오는 점들. 첫 점은 도로변을 벗어나는 곳이다.")]
            public Vector3[] up;
            [Tooltip("자리에서 인도를 따라가다 횡단보도를 지나 도로로 합류하는 점들. 끝에서 다섯째 점이 턱을 내려가기 전에 멈춰 볼 곳, 둘째 점이 도로에 내려선 곳, 끝 점이 차로다. 차로부터는 나가는 길의 둘째 점으로 이어진다.")]
            public Vector3[] down;
        }

        [Tooltip("들어오는 길의 꺾이는 점들. 마지막 점 뒤에 세울 자리가 붙는다. 도로 높이의 월드 좌표다.")]
        [SerializeField] private Vector3[] inPoints;
        [Tooltip("나가는 길의 꺾이는 점들. 세운 자리에서 이 점들로 이어진다.")]
        [SerializeField] private Vector3[] outPoints;
        [Tooltip("세우는 자리(도로변). 가게와 가까운 순이다.")]
        [SerializeField] private Vector3[] spots;
        [Tooltip("인도 위에 세우는 자리.")]
        [SerializeField] private SidewalkSpot[] sidewalkSpots = new SidewalkSpot[0];
        [Tooltip("인도 위에 세울 확률.")]
        [Range(0f, 1f)] [SerializeField] private float sidewalkShare = 0.4f;
        [Tooltip("인도 위에서 달리는 빠르기(m/s).")]
        [SerializeField] private float sidewalkSpeed = 2.2f;
        [Tooltip("인도로 꺾는 곳에서 앞으로 이만큼(m) 안에 도로변에 세운 스쿠터가 있으면 인도로 올라가지 않는다.")]
        [SerializeField] private float sidewalkClear = 2.6f;
        [Tooltip("출발할 때 차도로 나오는 자리까지의 앞쪽 거리와 옆 거리(m).")]
        [SerializeField] private Vector2 pullOut = new Vector2(3.5f, 0.7f);
        [Tooltip("달리는 빠르기(m/s)와 줄이고 붙이는 빠르기(m/s²).")]
        [SerializeField] private float speed = 8f;
        [SerializeField] private float acceleration = 3.5f;
        [Tooltip("모퉁이를 둥글게 도는 거리(m).")]
        [SerializeField] private float cornerDistance = 4.5f;
        [Tooltip("출발할 때 볼 신호등과, 지나갈 때까지 기다릴 차들.")]
        [SerializeField] private StreetSignal signal;
        [SerializeField] private StreetTraffic traffic;
        [Tooltip("출발할 때 비어 있어야 하는 차도의 뒤쪽과 앞쪽 거리(m).")]
        [SerializeField] private Vector2 clearRange = new Vector2(16f, 7f);
        [Tooltip("빨간불일 때 인도에서 내려오며 볼 뒤쪽 거리(m). 정지선에 서 있는 차는 기다리지 않게 clearRange보다 짧다.")]
        [SerializeField] private float clearBehindRed = 8f;
        [Tooltip("차가 끊이지 않아도 이만큼(초) 기다리면 출발한다.")]
        [SerializeField] private float maxWait = 25f;

        [Tooltip("가까운 곳에서 나타날 때 세울 자리까지 적어도 남길 거리(m).")]
        [SerializeField] private float nearestStart = 4f;
        [Tooltip("나타날 때 화면 가장자리에서 더 떨어뜨릴 정도(화면 비율).")]
        [SerializeField] private float hiddenMargin = 0.1f;

        private bool[] taken;

        public float Speed => speed;
        public float Acceleration => acceleration;
        public float MaxWait => maxWait;
        public float SidewalkSpeed => sidewalkSpeed;

        // 세운 스쿠터들의 뒤쪽 자리를 먼저 준다. 앞에 세운 스쿠터를 지나쳐 들어가지 않게 한다. 뒤가 다 찼으면 비어 있는 아무 자리나 준다.
        public int TakeSpot()
        {
            if (taken == null) taken = new bool[spots.Length + sidewalkSpots.Length];
            var index = Random.value < sidewalkShare ? FreeSidewalk() : -1;
            if (index < 0)
            {
                var last = System.Array.LastIndexOf(taken, true, spots.Length - 1);
                index = last + 1 < spots.Length ? last + 1 : Mathf.Max(0, System.Array.IndexOf(taken, false, 0, spots.Length));
            }
            taken[index] = true;
            return index;
        }

        public void ReleaseSpot(int index) => taken[index] = false;

        // 올라가는 길을 도로변에 세운 스쿠터가 막지 않는 인도 자리. 인도를 따라 지나가다 부딪히지 않게 인도에는 한 대만 세운다. 없으면 -1이다.
        private int FreeSidewalk()
        {
            if (System.Array.IndexOf(taken, true, spots.Length) >= 0) return -1;
            var first = Random.Range(0, sidewalkSpots.Length);
            for (var n = 0; n < sidewalkSpots.Length; n++)
            {
                var i = (first + n) % sidewalkSpots.Length;
                var blocked = false;
                for (var j = 0; j < spots.Length; j++) blocked |= taken[j] && spots[j].x < sidewalkSpots[i].up[0].x + sidewalkClear;
                if (!blocked) return spots.Length + i;
            }
            return -1;
        }

        private SidewalkSpot Sidewalk(int index) => index >= spots.Length ? sidewalkSpots[index - spots.Length] : null;

        public bool OnSidewalk(int index) => index >= spots.Length;

        public Vector3 Spot(int index) => Sidewalk(index)?.spot ?? spots[index];

        public StreetPath PathIn(int index)
        {
            var points = new List<Vector3>(inPoints);
            if (Sidewalk(index) is SidewalkSpot walk) points.AddRange(walk.up);
            points.Add(Spot(index));
            return new StreetPath(points, cornerDistance);
        }

        // 들어오는 길의 distance에서 낼 수 있는 빠르기. 인도로 올라가기 전에 미리 줄인다.
        public float SpeedIn(int index, StreetPath path, float distance)
        {
            if (!(Sidewalk(index) is SidewalkSpot walk)) return speed;
            var left = Mathf.Max(0f, path.DistanceTo(walk.up[1]) - distance);
            return Mathf.Min(speed, Mathf.Sqrt(sidewalkSpeed * sidewalkSpeed + 2f * acceleration * left));
        }

        // 들어오는 길에서 스쿠터와 기사가 eye에 보이지 않는, 세울 자리와 가장 가까운 곳까지의 거리. 다 보이면 길 처음이다.
        public float HiddenStart(int index, StreetPath path, Camera eye)
        {
            const float step = 0.5f;
            var last = path.Length - nearestStart;
            // 턱을 오르는 도중에는 나타나지 않는다.
            if (Sidewalk(index) is SidewalkSpot walk) last = Mathf.Min(last, path.DistanceTo(walk.up[0]) - step);
            for (var distance = last; distance > 0f; distance -= step)
                if (!Seen(path, distance, eye)) return distance;
            return 0f;
        }

        // 스쿠터와 기사가 차지하는 곳(길이 2m, 폭 0.8m, 높이 1.8m)의 점 하나라도 보이는지.
        private bool Seen(StreetPath path, float distance, Camera eye)
        {
            for (var along = -1f; along <= 1f; along += 0.5f)
            {
                var center = path.PointAt(distance + along);
                var side = Vector3.Cross(Vector3.up, path.PointAt(distance + along + 0.1f) - center).normalized * 0.4f;
                for (var height = 0.2f; height <= 1.85f; height += 0.8f)
                    if (Seen(center + side + Vector3.up * height, eye) || Seen(center - side + Vector3.up * height, eye)) return true;
            }
            return false;
        }

        // 화면 안이고, 사이를 가리는 불투명한 벽이나 물건이 없는지. 유리와 보이지 않는 충돌체는 가리지 않는 것으로 본다.
        private bool Seen(Vector3 point, Camera eye)
        {
            var view = eye.WorldToViewportPoint(point);
            if (view.z <= 0f || view.x < -hiddenMargin || view.x > 1f + hiddenMargin || view.y < -hiddenMargin || view.y > 1f + hiddenMargin) return false;
            var from = eye.transform.position;
            foreach (var hit in Physics.RaycastAll(from, point - from, Vector3.Distance(from, point), ~0, QueryTriggerInteraction.Ignore))
                if (hit.collider.TryGetComponent<MeshRenderer>(out var r) && r.enabled && System.Array.TrueForAll(r.sharedMaterials, m => m != null && m.renderQueue < (int)UnityEngine.Rendering.RenderQueue.AlphaTest)) return false;
            return true;
        }

        // 나가는 길에서 인도를 다 내려갈 때까지의 거리. 도로변에서 떠나면 0이다.
        public float SlowOutLength(int index, StreetPath path) => Sidewalk(index) is SidewalkSpot walk ? path.DistanceTo(walk.down[walk.down.Length - 2]) : 0f;

        // 나가는 길에서 턱을 내려가기 전에 차를 볼 곳까지의 거리. 도로변에서 떠나면 0이다.
        public float CurbLength(int index, StreetPath path) => Sidewalk(index) is SidewalkSpot walk ? path.DistanceTo(walk.down[walk.down.Length - 5]) : 0f;

        public StreetPath PathOut(int index)
        {
            if (Sidewalk(index) is SidewalkSpot walk)
            {
                var off = new List<Vector3> { walk.spot };
                off.AddRange(walk.down);
                for (var i = 1; i < outPoints.Length; i++) off.Add(outPoints[i]);
                return new StreetPath(off, cornerDistance);
            }
            var first = (outPoints[0] - spots[index]).normalized;
            var side = Vector3.Cross(Vector3.up, first) * -pullOut.y;
            // 자리를 비스듬히 벗어난 뒤 차도를 따라 나란히 간다.
            var merged = spots[index] + first * pullOut.x + side;
            var points = new List<Vector3> { spots[index], spots[index] + first * 0.6f, merged };
            points.AddRange(outPoints);
            return new StreetPath(points, cornerDistance);
        }

        // 들어오는 데 걸리는 시간(초). 달리다가 끝에서 멈춘다.
        public float SecondsFor(StreetPath path) => path.Length / speed + speed / (2f * acceleration);

        // 초록불이고 지나가는 차가 없어 차도로 나가도 되는지.
        public bool MayGo(int index)
        {
            var from = spots[index];
            return signal.CarsMayGo && traffic.Clear(from, outPoints[0] - from, clearRange.x, clearRange.y);
        }

        // 인도에서 횡단보도 너머 도로로 내려가도 되는지. 신호는 보지 않고 지나가는 차만 본다.
        public bool MayMerge()
        {
            var down = sidewalkSpots[0].down;
            return traffic.Clear(down[down.Length - 1], Vector3.right, signal.CarsMayGo ? clearRange.x : clearBehindRed, clearRange.y);
        }
    }
}
