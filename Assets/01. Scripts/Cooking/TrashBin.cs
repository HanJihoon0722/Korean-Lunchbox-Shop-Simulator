// 다시 살 수 없는 조리 도구만 빼고 어떤 물건이든 받아 없애고, 받을 때 뚜껑을 움직이는 쓰레기통(주방 쓰레기통, 골목 대형 쓰레기통)
using Dosirak.Data;
using Dosirak.Interaction;
using UnityEngine;

namespace Dosirak.Cooking
{
    public class TrashBin : MonoBehaviour, IItemReceiver
    {
        [Tooltip("회전 뚜껑. 로컬 X축이 회전축이다.")]
        [SerializeField] private Transform flap;
        [Tooltip("버릴 때 뚜껑이 안쪽으로 젖혀지는 최대 각도(도).")]
        [SerializeField] private float swingAngle = 40f;
        [Tooltip("뚜껑이 흔들리다 멈추기까지 걸리는 시간(초).")]
        [SerializeField] private float swingSeconds = 0.9f;
        [Tooltip("흔들리는 동안 왕복하는 횟수.")]
        [SerializeField] private float swingCount = 2.5f;
        [Tooltip("흔들리는 시간 가운데 뚜껑이 최대 각도까지 열리는 데 쓰는 비율. 0이면 곧바로 젖혀져 흔들린다. 0보다 크면 흔들리지 않고 한 번 열렸다 닫힌다.")]
        [SerializeField, Range(0f, 0.9f)] private float openPart;

        [Tooltip("버리지 못하는 물건. 상점에서 다시 살 수 없는 조리 도구다(튀김 바구니, 내솥, 주걱, 되박).")]
        [SerializeField] private ItemData[] keep = new ItemData[0];
        [SerializeField] private SoundData dropSound;

        private Quaternion flapRest;
        private float swingTimer;

        private void Awake() => flapRest = flap.localRotation;

        private void Update()
        {
            if (swingTimer <= 0f) return;
            swingTimer = Mathf.Max(0f, swingTimer - Time.deltaTime);
            var t = 1f - swingTimer / swingSeconds;
            float angle;
            // 큰 쓰레기통의 뚜껑은 부드럽게 들렸다가 내려온다.
            if (openPart > 0f) angle = swingAngle * Mathf.SmoothStep(0f, 1f, t < openPart ? t / openPart : (1f - t) / (1f - openPart));
            // 회전 뚜껑은 처음에 가장 크게 젖혀지고, 줄어들며 몇 번 흔들리다 멈춘다.
            else angle = swingAngle * (1f - t) * Mathf.Cos(t * swingCount * Mathf.PI * 2f);
            flap.localRotation = flapRest * Quaternion.Euler(angle, 0f, 0f);
        }

        public bool CanReceive(Item item) => item.Data != null && System.Array.IndexOf(keep, item.Data) < 0;

        public void Receive(Item item)
        {
            Destroy(item.gameObject);
            Swing();
        }

        // 물건이 아닌 것(빈 택배 상자)을 버릴 때도 뚜껑을 흔든다.
        public void Swing()
        {
            // 여러 개를 한꺼번에 버려도 소리는 한 번만 난다.
            if (swingTimer < swingSeconds && dropSound != null) dropSound.Play(transform.position);
            swingTimer = swingSeconds;
        }
    }
}
