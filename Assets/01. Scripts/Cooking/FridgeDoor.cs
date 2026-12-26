// 냉장고 문이나 가게 뒷문 하나. E로 열고 닫는다. 여닫이는 경첩 축으로 돌고, 미닫이는 옆으로 밀린다
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Cooking
{
    public class FridgeDoor : MonoBehaviour, IInteractable
    {
        [Tooltip("켜져 있으면 미닫이(옆으로 밀림), 꺼져 있으면 여닫이(경첩 축으로 돎).")]
        [SerializeField] private bool sliding;
        [Tooltip("여닫이가 열리는 각도(도). 도는 방향은 문 메시가 경첩에서 뻗은 쪽으로 정한다.")]
        [SerializeField] private float openAngle = 100f;
        [Tooltip("미닫이가 밀리는 거리(m). 냉장고 가운데 쪽으로 밀린다.")]
        [SerializeField] private float slideDistance = 0.62f;
        [Tooltip("다 열리거나 닫히는 데 걸리는 시간(초).")]
        [SerializeField] private float openSeconds = 0.35f;
        [Tooltip("열기 시작할 때와 닫기 시작할 때 내는 소리. 비우면 없다. 쾅 닫히는 때는 SoundData의 delay로 맞춘다.")]
        [SerializeField] private SoundData openSound;
        [SerializeField] private SoundData closeSound;

        private Vector3 closedPosition;
        private Quaternion closedRotation;
        private Vector3 openOffset;
        private float signedAngle;
        // 0이면 닫힘, 1이면 열림.
        private float timer;

        public bool IsOpen { get; private set; }
        // 미닫이는 어느 장을 보든, 열린 장이 있으면 닫기다.
        public string UseLabel => (sliding ? OpenSlidingPane() != null : IsOpen) ? Loc.Get("door.close") : Loc.Get("door.open");

        private void Awake()
        {
            closedPosition = transform.localPosition;
            closedRotation = transform.localRotation;
            // 문 메시는 원점(경첩 축)에서 한쪽으로 뻗어 있다. 그쪽이 앞(+Z)으로 나오게 돈다.
            var mesh = GetComponent<MeshFilter>().sharedMesh;
            signedAngle = mesh.bounds.center.x > 0f ? -openAngle : openAngle;
            // 미닫이는 냉장고 가운데를 지나 반대쪽으로 밀린다.
            openOffset = new Vector3(-Mathf.Sign(closedPosition.x) * slideDistance, 0f, 0f);
        }

        // 미닫이는 열린 장이 있으면 그 장을 닫고, 다 닫혀 있으면 본 쪽 장을 연다.
        public void Use()
        {
            if (!sliding)
            {
                Move(!IsOpen);
                return;
            }
            var open = OpenSlidingPane();
            if (open != null) open.Move(false);
            else Move(true);
        }

        private void Move(bool open)
        {
            IsOpen = open;
            var sound = open ? openSound : closeSound;
            if (sound != null) sound.Play(transform.position);
        }

        private FridgeDoor OpenSlidingPane()
        {
            foreach (var pane in transform.parent.GetComponentsInChildren<FridgeDoor>())
                if (pane.sliding && pane.IsOpen) return pane;
            return null;
        }

        private void Update()
        {
            var target = IsOpen ? 1f : 0f;
            if (Mathf.Approximately(timer, target)) return;
            var step = openSeconds > 0f ? Time.deltaTime / openSeconds : 1f;
            timer = Mathf.MoveTowards(timer, target, step);
            var t = Mathf.SmoothStep(0f, 1f, timer);
            if (sliding) transform.localPosition = closedPosition + openOffset * t;
            else transform.localRotation = closedRotation * Quaternion.Euler(0f, signedAngle * t, 0f);
        }
    }
}
