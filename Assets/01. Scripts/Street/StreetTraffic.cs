// 가게 앞 거리에 차를 띄엄띄엄 내보내 정해진 길을 따라 지나가게 하는 MonoBehaviour
using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Dosirak.Street
{
    public class StreetTraffic : MonoBehaviour
    {
        [Serializable]
        private class Route
        {
            [Tooltip("차가 지나는 꺾이는 점들(이 오브젝트 기준 좌표). 첫 점에서 나타나 끝 점에서 사라진다.")]
            public Vector3[] points;
        }

        [Serializable]
        private class Lane
        {
            [Tooltip("이 차로로 들어오고 나가는 길들. 차마다 하나를 무작위로 고른다. 앞차와 겹치지 않게 차로까지의 길이를 같게 둔다.")]
            public Route[] routes;
            [Tooltip("빨간불에 멈출 정지선의 한 점(이 오브젝트 기준 좌표).")]
            public Vector3 stopLine;
            [NonSerialized] public float wait;
        }

        private class Car
        {
            public StreetCar body;
            public Lane lane;
            public List<Vector3> path;
            public float length;
            public float distance;
            public float speed;
            public float stopAt;
            public bool passing;
        }

        [SerializeField] private Lane[] lanes;
        [Tooltip("지나갈 차들. 앞(+z)이 가는 쪽이다.")]
        [SerializeField] private StreetCar[] carPrefabs;
        [Tooltip("차 빠르기(m/s).")]
        [SerializeField] private float speed = 8f;
        [Tooltip("가게 앞 횡단보도 신호등.")]
        [SerializeField] private StreetSignal signal;
        [Tooltip("멈출 때 줄이는 빠르기(m/s²).")]
        [SerializeField] private float braking = 3.5f;
        [Tooltip("다시 출발할 때 붙는 빠르기(m/s²).")]
        [SerializeField] private float acceleration = 2.5f;
        [Tooltip("멈춘 차 가운데에서 정지선까지의 거리(m).")]
        [SerializeField] private float stopGap = 3.1f;
        [Tooltip("앞차 가운데에서 뒤차 가운데까지 남기는 거리(m).")]
        [SerializeField] private float carGap = 6.5f;
        [Tooltip("한 차로에 다음 차가 나올 때까지의 시간(초). 최소와 최대 사이에서 뽑는다.")]
        [SerializeField] private Vector2 interval = new Vector2(6f, 16f);
        [Tooltip("길이 꺾이는 곳을 둥글게 도는 거리(m).")]
        [SerializeField] private float cornerDistance = 4.5f;

        private const int CornerSteps = 24;
        private const float SteerLook = 0.8f;
        private readonly List<Car> cars = new List<Car>();

        // 시작할 때 거리가 비어 보이지 않게 차로마다 한 대를 길 중간에 둔다.
        private void Start()
        {
            foreach (var lane in lanes)
            {
                var car = Spawn(lane);
                Advance(car, car.length * Random.Range(0.2f, 0.6f));
            }
        }

        private void Update()
        {
            foreach (var lane in lanes)
            {
                lane.wait -= Time.deltaTime;
                if (lane.wait <= 0f) Spawn(lane);
            }
            for (var i = cars.Count - 1; i >= 0; i--)
            {
                var car = cars[i];
                car.speed = Mathf.Min(Mathf.MoveTowards(car.speed, speed, acceleration * Time.deltaTime), SafeSpeed(car));
                if (Advance(car, car.speed * Time.deltaTime)) continue;
                Destroy(cars[i].body.gameObject);
                cars.RemoveAt(i);
            }
        }

        // point에서 heading 쪽으로 같은 방향으로 가는 차가 뒤로 behind, 앞으로 ahead 안에 없는지.
        public bool Clear(Vector3 point, Vector3 heading, float behind, float ahead)
        {
            heading.Normalize();
            foreach (var car in cars)
            {
                var offset = car.body.transform.position - point;
                var along = Vector3.Dot(offset, heading);
                if (along < -behind || along > ahead || (offset - heading * along).magnitude > 2.5f) continue;
                if (Vector3.Dot(car.body.transform.forward, heading) > 0f) return false;
            }
            return true;
        }

        // 정지선이나 앞차 뒤에 멈출 수 있는 가장 빠른 빠르기.
        private float SafeSpeed(Car car)
        {
            var room = float.MaxValue;
            var toLine = car.stopAt - car.distance;
            // 초록불이 꺼지는 순간 이미 멈출 수 없는 거리였으면 그대로 지나간다.
            if (signal.CarsMayGo) car.passing = toLine < car.speed * car.speed / (2f * braking);
            else if (!car.passing) room = toLine;
            // 길마다 정지선까지의 길이가 달라, 앞차와의 간격은 정지선까지 남은 거리로 잰다.
            foreach (var other in cars)
            {
                if (other == car || other.lane != car.lane) continue;
                var gap = toLine - (other.stopAt - other.distance);
                if (gap > 0f) room = Mathf.Min(room, gap - carGap);
            }
            return Mathf.Sqrt(2f * braking * Mathf.Max(0f, room));
        }

        private Car Spawn(Lane lane)
        {
            lane.wait = Random.Range(interval.x, interval.y);
            var path = Rounded(lane.routes[Random.Range(0, lane.routes.Length)].points);
            var body = Instantiate(carPrefabs[Random.Range(0, carPrefabs.Length)], transform);
            var car = new Car { body = body, lane = lane, path = path, length = Length(path), speed = speed };
            car.stopAt = DistanceTo(path, lane.stopLine) - stopGap;
            Advance(car, 0f);
            cars.Add(car);
            return car;
        }

        // 길을 따라 distance만큼 나아간다. 앞뒤 바퀴를 따로 길 위에 놓아 모퉁이를 매끄럽게 돈다. 끝에 닿으면 false다.
        private static bool Advance(Car car, float distance)
        {
            car.distance += distance;
            var front = PointAt(car.path, car.distance + car.body.FrontAxle);
            var rear = PointAt(car.path, car.distance - car.body.RearAxle);
            var ahead = PointAt(car.path, car.distance + car.body.FrontAxle + SteerLook);
            var behind = PointAt(car.path, car.distance + car.body.FrontAxle - SteerLook);
            car.body.Place(front, rear, ahead - behind, car.distance);
            return car.distance < car.length;
        }

        // 길 시작에서 distance만큼 간 점. 길 밖이면 첫 구간이나 끝 구간을 곧게 늘린다.
        private static Vector3 PointAt(List<Vector3> path, float distance)
        {
            var i = 1;
            for (; i < path.Count - 1; i++)
            {
                var step = Vector3.Distance(path[i - 1], path[i]);
                if (distance <= step) break;
                distance -= step;
            }
            return path[i - 1] + (path[i] - path[i - 1]).normalized * distance;
        }

        // 길에서 point와 가장 가까운 곳까지의 거리.
        private static float DistanceTo(List<Vector3> path, Vector3 point)
        {
            float walked = 0f, best = 0f, nearest = float.MaxValue;
            for (var i = 1; i < path.Count; i++)
            {
                var step = path[i] - path[i - 1];
                var along = Mathf.Clamp(Vector3.Dot(point - path[i - 1], step.normalized), 0f, step.magnitude);
                var gap = Vector3.Distance(path[i - 1] + step.normalized * along, point);
                if (gap < nearest)
                {
                    nearest = gap;
                    best = walked + along;
                }
                walked += step.magnitude;
            }
            return best;
        }

        // 꺾이는 점마다 앞뒤 cornerDistance를 곡선으로 바꾼다.
        private List<Vector3> Rounded(Vector3[] points)
        {
            var path = new List<Vector3> { points[0] };
            for (var i = 1; i < points.Length - 1; i++)
            {
                var from = Vector3.MoveTowards(points[i], points[i - 1], cornerDistance);
                var to = Vector3.MoveTowards(points[i], points[i + 1], cornerDistance);
                for (var s = 0; s <= CornerSteps; s++)
                {
                    var t = s / (float)CornerSteps;
                    path.Add(Vector3.Lerp(Vector3.Lerp(from, points[i], t), Vector3.Lerp(points[i], to, t), t));
                }
            }
            path.Add(points[points.Length - 1]);
            return path;
        }

        private static float Length(List<Vector3> path)
        {
            var sum = 0f;
            for (var i = 1; i < path.Count; i++) sum += Vector3.Distance(path[i - 1], path[i]);
            return sum;
        }
    }
}
