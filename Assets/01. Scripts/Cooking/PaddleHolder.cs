// 밥솥 옆면의 주걱 거치대. 빈 주걱 하나를 날이 아래로 가게 꽂아 두고, 꽂힌 주걱은 직접 집거나 밥솥 몸체를 눌러 든다
using Dosirak.Interaction;
using UnityEngine;

namespace Dosirak.Cooking
{
    public class PaddleHolder : MonoBehaviour, IMachineInput
    {
        [Tooltip("주걱 원점이 놓이는 자리. 앞(+Z)이 주걱 날 쪽이다.")]
        [SerializeField] private Transform socket;
        [Tooltip("시작할 때 꽂혀 있을 주걱.")]
        [SerializeField] private Item startingPaddle;

        private Item paddle;

        // 지금 꽂혀 있는 주걱. 손에 들려 나갔으면 null.
        public Item Paddle => paddle != null && paddle.transform.parent == socket ? paddle : null;

        // Item.Awake가 끝난 뒤에 넣어야 해서 Start에서 처리한다.
        private void Start()
        {
            if (startingPaddle != null) Receive(startingPaddle);
        }

        // 밥이 붙은 주걱은 꽂지 않는다.
        public bool CanReceive(Item item) =>
            Paddle == null && item.TryGetComponent<RicePaddle>(out var p) && !p.HasRice;

        public void Receive(Item item)
        {
            paddle = item;
            item.PutInto(socket, Vector3.zero, true);
        }

        public bool TryGetPreviewPose(Item item, out Pose pose)
        {
            pose = new Pose(socket.position, socket.rotation);
            return true;
        }

        // 주걱은 직접 집으므로 꺼내기는 없다.
        public bool CanUnload => false;

        public Item Docked => Paddle;

        public Item Unload() => null;
    }
}
