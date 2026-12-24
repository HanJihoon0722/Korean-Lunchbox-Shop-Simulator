// 배달 기사 스쿠터가 오가는 길과 가게 앞 도로변에 세우는 자리를 맡는 MonoBehaviour
using System.Collections.Generic;
using UnityEngine;

namespace Dosirak.Street
{
    public class RiderRoad : MonoBehaviour
    {
        [Tooltip("들어오는 길의 꺾이는 점들. 마지막 점 뒤에 세울 자리가 붙는다. 도로 높이의 월드 좌표다.")]
        [SerializeField] private Vector3[] inPoints;
        [Tooltip("나가는 길의 꺾이는 점들. 세운 자리에서 이 점들로 이어진다.")]
        [SerializeField] private Vector3[] outPoints;
        [Tooltip("세우는 자리(도로변). 가게와 가까운 순이다.")]
        [SerializeField] private Vector3[] spots;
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

        // 세운 스쿠터들의 뒤쪽 자리를 먼저 준다. 앞에 세운 스쿠터를 지나쳐 들어가지 않게 한다. 뒤가 다 찼으면 비어 있는 아무 자리나 준다.
        public int TakeSpot()
        {
            if (taken == null) taken = new bool[spots.Length];
            var last = System.Array.LastIndexOf(taken, true);
            var index = last + 1 < spots.Length ? last + 1 : Mathf.Max(0, System.Array.IndexOf(taken, false));
            taken[index] = true;
            return index;
        }

        public void ReleaseSpot(int index) => taken[index] = false;

        public Vector3 Spot(int index) => spots[index];

        public StreetPath PathIn(int index) => new StreetPath(new List<Vector3>(inPoints) { spots[index] }, cornerDistance);

        public StreetPath PathOut(int index)
        {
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
        public bool MayGo(int index) => signal.CarsMayGo && traffic.Clear(spots[index], outPoints[0] - spots[index], clearRange.x, clearRange.y);
    }
}
