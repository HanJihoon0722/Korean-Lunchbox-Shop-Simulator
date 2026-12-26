// 작업대 상판에 판 홈 하나. 공용 트레이를 꽂아 두기만 하고 다른 효과는 없다
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine.Localization;
using UnityEngine;

namespace Dosirak.Cooking
{
    public class TraySlot : MonoBehaviour, IMachineInput, IInfoSource
    {
        [Tooltip("이 홈이 받는 용기 종류 (공용 트레이).")]
        [SerializeField] private ItemData trayKind;
        [SerializeField] private Transform socket;
        [SerializeField] private Item startingTray;
        [Tooltip("홈이 비어 있을 때 시선을 받는 상자. 트레이가 들어오면 꺼서 트레이를 직접 집게 한다.")]
        [SerializeField] private Collider emptyHitBox;
        [SerializeField] private LocalizedString nameText = new LocalizedString(Loc.NamesTable, "fixture.traySlot");

        private Item tray;

        public bool HasTray => tray != null && tray.transform.parent == socket;
        public Item Tray => HasTray ? tray : null;

        // 이 홈이 받는 용기 종류.
        public ItemData TrayKind => trayKind;

        public void Describe(InfoSheet sheet)
        {
            sheet.Title = Loc.Get(nameText);
            if (tray == null) sheet.Note = Loc.Get("common.empty");
        }

        // 트레이가 들어오면 트레이를 직접 집으므로 홈에서 따로 꺼내지 않는다.
        public bool CanUnload => false;

        // Item.Awake가 끝난 뒤에 넣어야 해서 Start에서 처리한다.
        private void Start()
        {
            if (startingTray != null) Receive(startingTray);
        }

        private void Update()
        {
            if (tray != null && tray.transform.parent != socket) tray = null;
            if (emptyHitBox != null) emptyHitBox.enabled = tray == null;
        }

        // 방금 꺼낸 자기 트레이는 Update 전이라도 다시 받는다.
        public bool CanReceive(Item item) =>
            (tray == null || (tray == item && item.transform.parent != socket)) && item.Data == trayKind;

        public void Receive(Item item)
        {
            tray = item;
            item.PutInto(socket, Vector3.zero, true);
        }

        public bool TryGetPreviewPose(Item item, out Pose pose)
        {
            pose = new Pose(socket.position, socket.rotation);
            return true;
        }

        public Item Docked => Tray;

        public Item Unload() => null;
    }
}
