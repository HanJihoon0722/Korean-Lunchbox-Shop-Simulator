// 배달 기사가 스쿠터를 타고 와 세우고 내리고, 받은 봉투를 뒤 음식 통에 넣고 다시 타고 떠나는 과정을 맡는 컴포넌트. 손님 애니메이션 위에 손발 자리를 맞춰(인간형 IK) 앉고 싣는 자세를 만든다
using System.Collections;
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Street;
using UnityEngine;

namespace Dosirak.Orders
{
    [RequireComponent(typeof(Animator))]
    public class RiderTrip : MonoBehaviour
    {
        private static readonly int MovingParam = Animator.StringToHash("Moving");

        [SerializeField] private RiderScooter scooterPrefab;
        [Tooltip("이 기사가 일하는 배달 앱의 순서 번호(포스기 apps 순서). -1이면 어느 앱이든 온다.")]
        [SerializeField] private int app = -1;
        [Tooltip("스쿠터 가운데에서 타고 내리는 자리와 봉투를 싣는 자리(스쿠터 기준 앞뒤 m).")]
        [SerializeField] private float mountForward = -0.15f;
        [SerializeField] private float loadForward = -0.8f;
        [Tooltip("스쿠터 가운데에서 인도 쪽으로 떨어져 서는 거리(m).")]
        [SerializeField] private float standAside = 0.62f;
        [Tooltip("타거나 내리는 데 걸리는 시간(초).")]
        [SerializeField] private float mountSeconds = 1f;
        [Tooltip("앉았을 때 허리를 앞으로 숙이는 각도(도).")]
        [SerializeField] private float rideLean = 12f;
        [Tooltip("봉투를 넣을 때 허리를 숙이는 각도(도).")]
        [SerializeField] private float loadLean = 14f;
        [Tooltip("봉투 바닥에서 손으로 잡는 손잡이까지의 높이(m).")]
        [SerializeField] private float bagGrip = 0.3f;

        private Animator animator;
        private RiderRoad road;
        private RiderScooter scooter;
        private int spot = -1;
        private StreetPath path;
        private Transform hips;
        private Transform hand;
        private Transform bag;
        // 앉은 자세와 허리 숙임, 양손 자리 맞춤의 세기(0~1).
        private float sit;
        private float lean;
        private float leftReach, rightReach;
        private Vector3 leftGoal, rightGoal;
        // 봉투를 손에 매달았는지. 통 안에 놓으면 꺼진다.
        private bool holdingBag;

        // 들어오는 길을 달리기 시작했는지, 내려서 걸어갈 수 있는지, 떠나 사라질 때가 됐는지.
        public bool Started { get; private set; }
        public bool AtShop { get; private set; }
        public bool Gone { get; private set; }
        // 나타나서 세울 때까지 걸리는 시간(초). 배차가 이만큼 남았을 때 출발한다.
        public float RideSeconds { get; private set; }
        // 봉투를 받은 뒤 걸어갈 자리.
        public Vector3 ReturnSpot => bag != null ? LoadSpot : MountSpot;

        public bool WorksFor(int appIndex) => app < 0 || app == appIndex;

        // 스쿠터는 늘 도로를 따라(+z가 가는 쪽) 서고, 오른쪽이 인도다.
        private Vector3 Stand(float forward)
        {
            var t = scooter.transform;
            var p = t.position + t.forward * forward + t.right * standAside;
            p.y = 0f;
            return p;
        }

        private Vector3 MountSpot => Stand(mountForward);
        private Vector3 LoadSpot => Stand(loadForward);

        private void Awake()
        {
            animator = GetComponent<Animator>();
            hips = animator.GetBoneTransform(HumanBodyBones.Hips);
            hand = animator.GetBoneTransform(HumanBodyBones.RightHand);
        }

        public void Plan(RiderRoad riderRoad)
        {
            road = riderRoad;
            RideSeconds = road.SecondsFor(road.PathIn(0));
        }

        // 길 끝에서 나타나 달려온다.
        public void Begin()
        {
            Prepare();
            StartCoroutine(Arrive());
        }

        // 달리는 과정 없이 세워 둔 상태로 만든다(튜토리얼 단계 스킵).
        public void ArriveNow()
        {
            if (AtShop) return;
            StopAllCoroutines();
            if (scooter == null) Prepare();
            scooter.Place(path, path.Length, 0f);
            sit = lean = 0f;
            AtShop = true;
        }

        private void Prepare()
        {
            Started = true;
            spot = road.TakeSpot();
            path = road.PathIn(spot);
            scooter = Instantiate(scooterPrefab);
            scooter.Place(path, 0f, 0f);
        }

        private void OnDestroy()
        {
            if (scooter != null) Destroy(scooter.gameObject);
            if (spot >= 0 && road != null) road.ReleaseSpot(spot);
        }

        private IEnumerator Arrive()
        {
            sit = 1f;
            lean = rideLean;
            var speed = road.Speed;
            for (var distance = 0f; distance < path.Length - 0.01f;)
            {
                speed = Mathf.Clamp(Mathf.Sqrt(2f * road.Acceleration * (path.Length - distance)), 0.25f, road.Speed);
                distance = Mathf.Min(path.Length, distance + speed * Time.deltaTime);
                scooter.Place(path, distance, speed);
                SitDown(1f);
                yield return null;
            }
            yield return Mount(false);
            AtShop = true;
        }

        // 스쿠터 옆과 안장 사이를 오간다. up이면 올라탄다.
        private IEnumerator Mount(bool up)
        {
            for (var t = 0f; t < 1f; t += Time.deltaTime / mountSeconds)
            {
                var on = Mathf.SmoothStep(0f, 1f, up ? t : 1f - t);
                sit = Mathf.Clamp01((on - 0.35f) / 0.65f);
                lean = rideLean * on;
                SitDown(on);
                yield return null;
            }
            sit = up ? 1f : 0f;
            lean = up ? rideLean : 0f;
            SitDown(up ? 1f : 0f);
        }

        // 옆에 선 자리(0)와 안장(1) 사이에 몸을 둔다.
        private void SitDown(float on)
        {
            animator.SetBool(MovingParam, false);
            var seat = scooter.Seat;
            var hipHeight = Vector3.Dot(hips.position - transform.position, transform.up);
            var seated = seat.position - seat.up * hipHeight;
            transform.position = Vector3.Lerp(MountSpot, seated, on) + Vector3.up * (0.14f * Mathf.Sin(on * Mathf.PI));
            transform.rotation = Quaternion.Slerp(Quaternion.LookRotation(scooter.transform.forward), seat.rotation, on);
        }

        // 받은 봉투의 겉모습만 남겨 손에 매단다. 원래 봉투는 부르는 쪽이 없앤다.
        public void TakeBag(TakeoutBag from)
        {
            bag = new GameObject("가져가는 봉투").transform;
            foreach (var source in from.GetComponentsInChildren<MeshRenderer>())
            {
                if (!source.enabled) continue;
                var copy = new GameObject(source.name);
                copy.transform.SetParent(bag, false);
                copy.transform.SetLocalPositionAndRotation(from.transform.InverseTransformPoint(source.transform.position), Quaternion.Inverse(from.transform.rotation) * source.transform.rotation);
                copy.transform.localScale = source.transform.lossyScale;
                copy.AddComponent<MeshFilter>().sharedMesh = source.GetComponent<MeshFilter>().sharedMesh;
                copy.AddComponent<MeshRenderer>().sharedMaterials = source.sharedMaterials;
            }
            bag.SetParent(transform, false);
            holdingBag = true;
        }

        // 스쿠터로 돌아온 뒤. 봉투가 있으면 통에 싣고, 올라타 떠난다.
        public void Leave() => StartCoroutine(Depart());

        private IEnumerator Depart()
        {
            animator.SetBool(MovingParam, false);
            if (bag != null)
            {
                yield return Turn(-scooter.transform.right);
                yield return Load();
                yield return Step(MountSpot);
            }
            yield return Turn(scooter.transform.forward);
            yield return Mount(true);
            for (var waited = 0f; waited < road.MaxWait && !road.MayGo(spot); waited += Time.deltaTime)
            {
                SitDown(1f);
                yield return null;
            }
            path = road.PathOut(spot);
            road.ReleaseSpot(spot);
            spot = -1;
            var speed = 0f;
            for (var distance = 0f; distance < path.Length;)
            {
                speed = Mathf.Min(road.Speed, speed + road.Acceleration * Time.deltaTime);
                distance += speed * Time.deltaTime;
                scooter.Place(path, distance, speed);
                SitDown(1f);
                yield return null;
            }
            Gone = true;
        }

        private IEnumerator Turn(Vector3 toward)
        {
            toward.y = 0f;
            var facing = Quaternion.LookRotation(toward);
            while (Quaternion.Angle(transform.rotation, facing) > 1f)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation, facing, 300f * Time.deltaTime);
                yield return null;
            }
        }

        // 스쿠터 옆을 따라 몇 걸음 걷는다.
        private IEnumerator Step(Vector3 to)
        {
            yield return Turn(to - transform.position);
            animator.SetBool(MovingParam, true);
            while ((transform.position - to).sqrMagnitude > 0.0004f)
            {
                transform.position = Vector3.MoveTowards(transform.position, to, 1.1f * Time.deltaTime);
                yield return null;
            }
            animator.SetBool(MovingParam, false);
        }

        // 왼손으로 뚜껑을 열고, 오른손의 봉투를 통 위로 들어 넣고, 뚜껑을 닫는다.
        private IEnumerator Load()
        {
            var floor = scooter.BoxFloor;
            var hung = hand.position;
            var above = floor.position + Vector3.up * (bagGrip + 0.42f);
            var inside = floor.position + Vector3.up * (bagGrip + 0.03f);
            yield return Over(0.35f, t => { leftReach = t; leftGoal = scooter.LidHandle.position; lean = loadLean * 0.5f * t; });
            yield return Over(0.45f, t => { scooter.SetLid(t); leftGoal = scooter.LidHandle.position; });
            yield return Over(0.6f, t =>
            {
                rightReach = t;
                rightGoal = Vector3.Lerp(hung, above, t);
                leftReach = 1f - t;
                lean = loadLean * (0.5f + 0.5f * t);
            });
            yield return Over(0.5f, t => rightGoal = Vector3.Lerp(above, inside, t));
            holdingBag = false;
            bag.SetParent(scooter.transform, true);
            yield return Over(0.4f, t => { rightGoal = Vector3.Lerp(inside, above, t); });
            yield return Over(0.35f, t => { rightReach = 1f - t; leftReach = t; leftGoal = scooter.LidHandle.position; });
            yield return Over(0.4f, t => { scooter.SetLid(1f - t); leftGoal = scooter.LidHandle.position; });
            Destroy(bag.gameObject);
            bag = null;
            yield return Over(0.35f, t => { leftReach = 1f - t; lean = loadLean * (1f - t); });
        }

        private static IEnumerator Over(float seconds, System.Action<float> pose)
        {
            for (var t = 0f; t < 1f; t += Time.deltaTime / seconds)
            {
                pose(Mathf.SmoothStep(0f, 1f, t));
                yield return null;
            }
            pose(1f);
        }

        private void OnAnimatorIK(int layer)
        {
            if (lean != 0f)
            {
                var spine = animator.GetBoneTransform(HumanBodyBones.Spine);
                // 뼈 축과 상관없이 몸의 오른쪽 축으로 숙인다.
                var tilt = Quaternion.AngleAxis(lean, spine.parent.InverseTransformDirection(transform.right));
                animator.SetBoneLocalRotation(HumanBodyBones.Spine, tilt * spine.localRotation);
            }
            if (scooter == null) return;
            var face = scooter.transform.rotation;
            Goal(AvatarIKGoal.LeftFoot, sit, scooter.LeftFoot.position, face, true);
            Goal(AvatarIKGoal.RightFoot, sit, scooter.RightFoot.position, face, true);
            Hint(AvatarIKHint.LeftKnee, scooter.LeftFoot);
            Hint(AvatarIKHint.RightKnee, scooter.RightFoot);
            Goal(AvatarIKGoal.LeftHand, Mathf.Max(sit, leftReach), sit > 0f ? scooter.LeftGrip.position : leftGoal, scooter.LeftGrip.rotation, sit > 0f);
            Goal(AvatarIKGoal.RightHand, Mathf.Max(sit, rightReach), sit > 0f ? scooter.RightGrip.position : rightGoal, scooter.RightGrip.rotation, sit > 0f);
        }

        private void Goal(AvatarIKGoal goal, float weight, Vector3 position, Quaternion rotation, bool turn)
        {
            animator.SetIKPositionWeight(goal, weight);
            animator.SetIKRotationWeight(goal, turn ? weight : 0f);
            if (weight <= 0f) return;
            animator.SetIKPosition(goal, position);
            if (turn) animator.SetIKRotation(goal, rotation);
        }

        private void Hint(AvatarIKHint hint, Transform foot)
        {
            animator.SetIKHintPositionWeight(hint, sit);
            if (sit > 0f) animator.SetIKHintPosition(hint, foot.position + scooter.transform.forward * 0.25f + Vector3.up * 0.7f);
        }

        // 봉투는 손에 매달려 늘 곧게 선다.
        private void LateUpdate()
        {
            if (bag == null || !holdingBag) return;
            bag.SetPositionAndRotation(hand.position + Vector3.down * bagGrip, Quaternion.Euler(0f, transform.eulerAngles.y, 0f));
        }
    }
}
