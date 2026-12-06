// 밥솥. 뚜껑을 왼쪽 클릭으로 열고 닫고, 뚜껑이 열려 있으면 내솥을 받아 끼운다
using System;
using Dosirak.Data;
using Dosirak.Interaction;
using UnityEngine;

namespace Dosirak.Cooking
{
    public class RiceCooker : MonoBehaviour, IMachineInput
    {
        [Tooltip("뚜껑. 원점이 경첩이다.")]
        [SerializeField] private Transform lid;
        [SerializeField] private Collider lidCollider;
        [Tooltip("뚜껑이 열리는 각도(도). 경첩 로컬 X축으로 돈다. 음수면 앞쪽이 들린다.")]
        [SerializeField] private float lidOpenAngle = -95f;
        [Tooltip("뚜껑이 다 열리거나 닫히는 데 걸리는 시간(초).")]
        [SerializeField] private float lidSeconds = 0.35f;
        [Tooltip("내솥이 놓이는 자리. 내솥 바닥 가운데가 이 점에 온다.")]
        [SerializeField] private Transform socket;
        [SerializeField] private Item startingPot;
        [Tooltip("손에 들고 있어도 뚜껑을 열고 닫을 수 있는 것(주걱).")]
        [SerializeField] private ItemData[] lidTools;

        private Quaternion lidClosed;
        // 0이면 닫힘, 1이면 열림.
        private float lidTimer;
        private Item pot;

        public bool LidOpen { get; private set; }
        public string LidLabel => LidOpen ? "뚜껑 닫기" : "뚜껑 열기";
        // 뚜껑이 열려 있을 때만 안의 내솥에 쌀을 넣는다.
        public RicePot Pot => LidOpen && pot != null ? pot.GetComponent<RicePot>() : null;

        public bool IsLid(Collider c) => c == lidCollider;

        public bool CanToggleWith(Item held) => held == null || (lidTools != null && Array.IndexOf(lidTools, held.Data) >= 0);

        public void ToggleLid() => LidOpen = !LidOpen;

        private void Awake() => lidClosed = lid.localRotation;

        // Item.Awake가 끝난 뒤에 넣어야 해서 Start에서 처리한다.
        private void Start()
        {
            if (startingPot != null) Receive(startingPot);
        }

        private void Update()
        {
            if (pot != null && pot.transform.parent != socket) pot = null;
            // 뚜껑이 닫혀 있으면 안의 내솥을 집지 못한다.
            if (pot != null) pot.SetHittable(LidOpen);
            var target = LidOpen ? 1f : 0f;
            if (Mathf.Approximately(lidTimer, target)) return;
            var step = lidSeconds > 0f ? Time.deltaTime / lidSeconds : 1f;
            lidTimer = Mathf.MoveTowards(lidTimer, target, step);
            lid.localRotation = lidClosed * Quaternion.Euler(lidOpenAngle * Mathf.SmoothStep(0f, 1f, lidTimer), 0f, 0f);
        }

        // 방금 꺼낸 자기 내솥은 Update 전이라도 다시 받는다.
        public bool CanReceive(Item item) =>
            LidOpen && item.TryGetComponent<RicePot>(out _)
            && (pot == null || (pot == item && item.transform.parent != socket));

        public void Receive(Item item)
        {
            pot = item;
            item.PutInto(socket, Vector3.zero, LidOpen);
        }

        public bool TryGetPreviewPose(Item item, out Pose pose)
        {
            pose = new Pose(socket.position, socket.rotation);
            return true;
        }

        // 내솥은 직접 집으므로 꺼내기는 없다.
        public bool CanUnload => false;

        public Item Unload() => null;
    }
}
