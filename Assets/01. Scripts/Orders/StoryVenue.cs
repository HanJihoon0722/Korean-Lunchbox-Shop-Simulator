// 스토리 단체를 배달할 건물 하나. 도착해 서는 자리, 연출이 시작되는 방, 대표와 카메라 자리를 들고 있다. 건물마다 씬이 따로 있고 배달하는 동안에만 불러온다
using UnityEngine;

namespace Dosirak.Orders
{
    public class StoryVenue : MonoBehaviour
    {
        [Tooltip("건물에 도착해 서는 자리. 앞 방향을 바라본다.")]
        [SerializeField] private Transform arrivePoint;
        [Tooltip("이 상자 안에 들어오면 연출이 시작된다(배달할 곳의 방).")]
        [SerializeField] private BoxCollider room;
        [Tooltip("대화하는 대표. 대화하는 동안 게임이 멈추므로 애니메이터는 멈추지 않는 시간(Unscaled Time)으로 둔다.")]
        [SerializeField] private Animator host;
        [Tooltip("둘레에 있는 사람들(도장 아이들). 모두 똑같이 움직이지 않게 저마다 다른 때와 빠르기로 움직인다.")]
        [SerializeField] private Animator[] crowd = new Animator[0];
        [Tooltip("둘레 사람들의 움직임 빠르기 범위. 사람마다 이 안에서 고른다. 1이 원래 빠르기다.")]
        [SerializeField] private Vector2 crowdSpeed = new Vector2(0.65f, 1.3f);
        [Tooltip("연출 동안 들고 온 봉투를 내려놓는 자리.")]
        [SerializeField] private Transform bagPoint;
        [Tooltip("연출 카메라 자리. 대사(StoryLine)의 shot 번호가 이 순서를 가리킨다.")]
        [SerializeField] private Transform[] shots = new Transform[0];

        public Transform ArrivePoint => arrivePoint;
        public Animator Host => host;
        public Transform BagPoint => bagPoint;
        public Transform Shot(int index) => shots[Mathf.Clamp(index, 0, shots.Length - 1)];

        // 건물이 켜질 때마다 사람마다 동작의 시작 지점과 빠르기를 새로 고른다. Play의 0은 지금 상태를 뜻한다.
        private void OnEnable()
        {
            foreach (var person in crowd)
            {
                person.speed = Random.Range(crowdSpeed.x, crowdSpeed.y);
                person.Play(0, 0, Random.value);
            }
        }

        // 높이까지 봐서 위아래 층을 헷갈리지 않는다.
        public bool IsInRoom(Vector3 position)
        {
            var local = room.transform.InverseTransformPoint(position) - room.center;
            var half = room.size * 0.5f;
            return Mathf.Abs(local.x) < half.x && Mathf.Abs(local.y) < half.y && Mathf.Abs(local.z) < half.z;
        }
    }
}
