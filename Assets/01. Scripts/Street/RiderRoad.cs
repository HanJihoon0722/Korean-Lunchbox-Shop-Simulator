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
            [Tooltip("자리에서 턱을 넘어 도로로 내려가는 점들.")]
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
        [Tooltip("차가 끊이지 않아도 이만큼(초) 기다리면 출발한다.")]
        [SerializeField] private float maxWait = 25f;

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

        // 비어 있고, 올라가는 길을 도로변에 세운 스쿠터가 막지 않는 인도 자리. 없으면 -1이다.
        private int FreeSidewalk()
        {
            for (var i = 0; i < sidewalkSpots.Length; i++)
            {
                if (taken[spots.Length + i]) continue;
                var blocked = false;
                for (var j = 0; j < spots.Length; j++) blocked |= taken[j] && spots[j].x < sidewalkSpots[i].up[0].x + sidewalkClear;
                if (!blocked) return spots.Length + i;
            }
            return -1;
        }

        private SidewalkSpot Sidewalk(int index) => index >= spots.Length ? sidewalkSpots[index - spots.Length] : null;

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

        // 나가는 길에서 인도를 다 내려갈 때까지의 거리. 도로변에서 떠나면 0이다.
        public float SlowOutLength(int index, StreetPath path) => Sidewalk(index) is SidewalkSpot walk ? path.DistanceTo(walk.down[walk.down.Length - 1]) : 0f;

        public StreetPath PathOut(int index)
        {
            if (Sidewalk(index) is SidewalkSpot walk)
            {
                var off = new List<Vector3> { walk.spot };
                off.AddRange(walk.down);
                off.AddRange(outPoints);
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
            var from = Sidewalk(index) is SidewalkSpot walk ? walk.down[walk.down.Length - 1] : spots[index];
            return signal.CarsMayGo && traffic.Clear(from, outPoints[0] - from, clearRange.x, clearRange.y);
        }
    }
}
