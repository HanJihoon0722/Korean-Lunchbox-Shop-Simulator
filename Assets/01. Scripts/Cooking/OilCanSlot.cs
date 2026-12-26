// 튀김기 배유 밸브 아래 식용유 통 칸. 빈 통을 넣고 빼며, 통에 대고 E를 누르면 밸브를 열어 뺀 기름을 그 통에 담는다
using Dosirak.Interaction;
using UnityEngine;

namespace Dosirak.Cooking
{
    public class OilCanSlot : MonoBehaviour, IMachineInput, IInteractable
    {
        [Tooltip("통이 놓이는 자리. 통 바닥 가운데가 이 점에 온다.")]
        [SerializeField] private Transform socket;
        [Tooltip("칸이 비어 있을 때만 켜는 시선 상자. 통이 들어오면 통을 직접 집는다.")]
        [SerializeField] private Collider emptyHitBox;
        [SerializeField] private OilCan startingCan;

        private OilCan can;
        private bool draining;
        private FryerOil oil;

        // 작은 밸브 대신 아래 통을 보고 E를 눌러도 밸브를 연다.
        public string UseLabel => can != null && oil != null ? oil.ValveLabel : "";

        public void Use() => oil.OpenValve();

        private void Awake() => oil = GetComponentInParent<FryerOil>();

        public bool HasCan => can != null;
        public bool HasEmptyCan => can != null && can.IsEmpty;

        // Item.Awake가 끝난 뒤에 넣어야 해서 Start에서 처리한다.
        private void Start()
        {
            if (startingCan != null) Receive(startingCan.Item);
            Refresh();
        }

        private void Update()
        {
            if (can != null && can.transform.parent != socket)
            {
                can = null;
                Refresh();
            }
        }

        // 빈 통만 받는다. 방금 꺼낸 통은 Update 전이라도 다시 받는다.
        public bool CanReceive(Item item) =>
            item.TryGetComponent<OilCan>(out var c) && c.IsEmpty
            && (can == null || (can == c && item.transform.parent != socket));

        public void Receive(Item item)
        {
            can = item.GetComponent<OilCan>();
            item.PutInto(socket, Vector3.zero, true);
            Refresh();
        }

        public bool TryGetPreviewPose(Item item, out Pose pose)
        {
            pose = new Pose(socket.position, socket.rotation);
            return true;
        }

        // 통은 직접 집으므로 꺼내기는 없다.
        public bool CanUnload => false;

        public Item Docked => can != null && can.transform.parent == socket ? can.Item : null;

        public Item Unload() => null;

        // 기름이 빠지는 동안은 통을 집지 못한다.
        public void BeginDrain()
        {
            draining = true;
            can.Item.SetHittable(false);
        }

        public void FinishDrain(float dirt)
        {
            draining = false;
            can.FillUsed(dirt);
            can.Item.SetHittable(true);
        }

        private void Refresh()
        {
            if (emptyHitBox != null) emptyHitBox.enabled = can == null && !draining;
        }
    }
}
