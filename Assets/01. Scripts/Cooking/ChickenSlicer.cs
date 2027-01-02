// 치킨을 최대 3개 넣고(왼쪽 클릭, 오른쪽 클릭으로 다시 꺼냄) E로 켜면 누름 뚜껑이 눌러 갈아 아래 밧드에 슬라이스를 떨어뜨리는 치킨 슬라이서 기계
using System.Collections.Generic;
using Dosirak.Audio;
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine.Localization;
using UnityEngine;

namespace Dosirak.Cooking
{
    public class ChickenSlicer : MonoBehaviour, IInteractable, IMachineInput, IInfoSource
    {
        [Header("부품")]
        [SerializeField] private Transform[] blades;
        [Tooltip("누름 뚜껑. 치킨을 누르는 동안에만 보인다.")]
        [SerializeField] private Transform pusher;
        [Tooltip("치킨이 놓이는 자리(위쪽 통 안).")]
        [SerializeField] private Transform hopper;
        [Tooltip("통 안에서 치킨이 놓이는 자리. 넣은 순서대로 채운다.")]
        [SerializeField] private Vector3[] slotOffsets =
        {
            new Vector3(0f, 0f, -0.038f), new Vector3(0f, 0f, 0.038f), new Vector3(0f, 0.03f, 0f),
        };
        [Tooltip("밧드가 놓이는 자리(받침판 위).")]
        [SerializeField] private Transform panSocket;
        [SerializeField] private ItemData panKind;
        [SerializeField] private Item startingPan;
        [Header("동작 값")]
        [Tooltip("넣은 치킨 개수별 가는 시간(초). [0]이 1개일 때다. 길이가 한 번에 넣을 수 있는 최대 개수다.")]
        [SerializeField] private float[] sliceSecondsByCount = { 1.2f, 2.25f, 3f };
        [Tooltip("켜져 있을 때 칼날 드럼이 도는 속도(도/초). 좌우 두 드럼은 윗면이 가운데로 말려 들어가게 서로 반대로 돈다.")]
        [SerializeField] private float bladeSpeed = 720f;
        [Tooltip("자를 때 누름 뚜껑이 내려가는 거리(m).")]
        [SerializeField] private float pushDepth = 0.05f;

        [SerializeField] private LocalizedString nameText = new LocalizedString(Loc.NamesTable, "fixture.chickenSlicer");

        private readonly List<Item> loaded = new List<Item>();
        private bool running;
        [Tooltip("칼날이 도는 동안 나는 모터 소리.")]
        [SerializeField] private SoundLoop motorLoop;
        private float timer;
        private float duration;
        private Item pan;
        private PieceContainer panContents;
        private Vector3 pusherTop;

        public bool Running => running;

        // 치킨이 들어 있고 아직 돌지 않을 때만 켤 수 있다. 다 갈리면 저절로 꺼진다.
        public void Describe(InfoSheet sheet)
        {
            sheet.Title = Loc.Get(nameText);
            if (loaded.Count > 0) sheet.AddRow(loaded[0].Data.Icon, loaded[0].Data.DisplayName, $"x{loaded.Count}");
            sheet.Note = pan == null ? Loc.Get("slicer.noTray")
                : loaded.Count > 0 && !PanReady ? Loc.Get("slicer.trayFull")
                : running ? Loc.Get("slicer.running") : loaded.Count == 0 ? Loc.Get("common.empty") : "";
        }

        // 밑에 트레이가 있고 넣은 치킨을 모두 받을 수 있는지. 아니면 켤 수 없다.
        public bool PanReady => loaded.Count > 0 ? PanFits(loaded[0].Data.SlicedResult, loaded.Count) : pan != null;

        public string UseLabel => !running && loaded.Count > 0 && PanReady ? Loc.Get("slicer.turnOn") : "";

        private void Awake()
        {
            pusherTop = pusher.localPosition;
            pusher.gameObject.SetActive(false);
        }

        // Item.Awake가 끝난 뒤에 넣어야 해서 Start에서 처리한다.
        private void Start()
        {
            if (startingPan != null) Receive(startingPan);
        }

        public void Use()
        {
            if (running || loaded.Count == 0 || !PanReady) return;
            running = true;
            duration = sliceSecondsByCount[loaded.Count - 1];
            timer = duration;
        }

        private void Update()
        {
            if (pan != null && pan.transform.parent != panSocket) ReleasePan();
            if (motorLoop != null) motorLoop.Amount = running ? 1f : 0f;
            if (!running)
            {
                pusher.gameObject.SetActive(false);
                return;
            }
            // 두 드럼의 윗면이 가운데로 말려 들어가게 돌린다. 분쇄기처럼 사이에 넣은 치킨을 아래로 끌어내린다.
            foreach (var blade in blades)
                blade.Rotate(0f, 0f, Mathf.Sign(blade.localPosition.x) * bladeSpeed * Time.deltaTime, Space.Self);

            timer -= Time.deltaTime;
            // 뚜껑이 나타나 내려가며 치킨을 칼날 쪽으로 밀어 넣는다. 다 갈리면 다시 사라진다.
            pusher.gameObject.SetActive(true);
            var push = Vector3.down * (pushDepth * Mathf.Clamp01(1f - timer / duration));
            pusher.localPosition = pusherTop + push;
            for (var i = 0; i < loaded.Count; i++) loaded[i].transform.localPosition = slotOffsets[i] + push;
            // 밧드에 자리가 모자라면, 밧드가 다시 받을 수 있을 때까지 기다린다.
            if (timer > 0f || !PanReady) return;

            foreach (var item in loaded)
            {
                item.ChangeData(item.Data.SlicedResult);
                panContents.Receive(item);
            }
            loaded.Clear();
            running = false;
        }

        // 다음 날 기계에 남은 튀긴 치킨을 버리고 멈춘다.
        public void DiscardLoaded()
        {
            foreach (var item in loaded) Destroy(item.gameObject);
            loaded.Clear();
            running = false;
        }

        // 밧드가 이 종류를 count개 더 받을 수 있는지.
        private bool PanFits(ItemData kind, int count) =>
            panContents != null && panContents.AcceptsKind(kind) && panContents.Count + count <= panContents.Capacity;

        public bool CanReceive(Item item)
        {
            if (item.Data == panKind) return pan == null || (pan == item && item.transform.parent != panSocket);
            // 얼어붙은 치킨은 썰지 않는다. 트레이가 없어도 넣을 수는 있다.
            return !running && loaded.Count < sliceSecondsByCount.Length && item.IsPiece && !item.Frozen
                && item.Data.SlicedResult != null && (pan == null || PanFits(item.Data.SlicedResult, loaded.Count + 1));
        }

        public void Receive(Item item)
        {
            if (item.Data == panKind)
            {
                if (pan != null) ReleasePan();
                pan = item;
                panContents = item.GetComponent<PieceContainer>();
                item.PutInto(panSocket, Vector3.zero, true);
                return;
            }
            item.PutInto(hopper, slotOffsets[loaded.Count]);
            loaded.Add(item);
        }

        // 트레이는 받침판 위 놓일 자리에 반투명 미리보기를 띄운다. 치킨은 띄우지 않는다.
        public bool TryGetPreviewPose(Item item, out Pose pose)
        {
            pose = new Pose(panSocket.position, panSocket.rotation);
            return item.Data == panKind;
        }

        // 돌기 전에는 마지막에 넣은 치킨부터 다시 꺼낸다.
        public bool CanUnload => !running && loaded.Count > 0;

        public Item Docked => pan != null && pan.transform.parent == panSocket ? pan : null;

        public Item Unload()
        {
            var item = loaded[loaded.Count - 1];
            loaded.RemoveAt(loaded.Count - 1);
            return item;
        }

        // 써는 동안 받침판에 놓인 트레이인지. 다 썰 때까지 빼지 못하게 한다.
        public static bool Locks(Item item) =>
            item.transform.parent != null && item.GetComponentInParent<ChickenSlicer>() is ChickenSlicer slicer && slicer.running && slicer.Docked == item;

        private void ReleasePan()
        {
            pan = null;
            panContents = null;
        }
    }
}
