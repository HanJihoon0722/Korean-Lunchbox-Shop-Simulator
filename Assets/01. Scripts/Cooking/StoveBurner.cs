// 가스 화구의 불 하나. 팬을 받아 두고, 레버로 불을 켜면 불꽃을 띄우고 팬의 고기를 굽는다
using Dosirak.Audio;
using Dosirak.Data;
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.Localization;

namespace Dosirak.Cooking
{
    public class StoveBurner : MonoBehaviour, IMachineInput, IInfoSource
    {
        [SerializeField] private ItemData panKind;
        [SerializeField] private Transform socket;
        [Tooltip("켜면 보이는 불꽃 고리. 조금씩 일렁인다.")]
        [SerializeField] private Transform flame;
        [Tooltip("불꽃 높이가 일렁이는 폭(0~1)과 빠르기.")]
        [SerializeField] private float flicker = 0.18f;
        [SerializeField] private float flickerSpeed = 9f;
        [Tooltip("켜져 있는 동안 이어지는 가스 불 소리.")]
        [SerializeField] private SoundLoop fireLoop;
        [Header("레버")]
        [Tooltip("손잡이. 원점이 회전축이고 로컬 Z축으로 돈다.")]
        [SerializeField] private Transform lever;
        [SerializeField] private float leverAngle = 90f;
        [SerializeField] private float leverSeconds = 0.15f;
        [SerializeField] private SoundData leverSound;
        [Tooltip("설명 패널의 불 상태 글씨 색. 튀김기 전원과 같다.")]
        [SerializeField] private Color onColor = new Color(0.94f, 0.5f, 0.5f);
        [SerializeField] private Color offColor = new Color(0.44f, 0.66f, 0.86f);
        [SerializeField] private LocalizedString nameText = new LocalizedString(Loc.NamesTable, "fixture.burner");

        private GasStove stove;
        private Item pan;
        private FryPan contents;
        private bool wasBurning;
        private float turned;

        public bool On { get; private set; }
        public string LeverLabel => stove.Burning ? "" : Loc.Get(On ? "burner.off" : "burner.on");
        public Item Docked => pan != null && pan.transform.parent == socket ? pan : null;
        // 올려 둔 팬은 직접 집으므로 따로 꺼내지 않는다.
        public bool CanUnload => false;
        public Item Unload() => null;

        private void Awake()
        {
            stove = GetComponentInParent<GasStove>();
            flame.gameObject.SetActive(false);
        }

        public void Toggle()
        {
            if (stove.Burning) return;
            SetOn(!On);
            if (leverSound != null) leverSound.Play(lever.position);
        }

        public void SetOn(bool on)
        {
            On = on;
            flame.gameObject.SetActive(on);
            if (fireLoop != null) fireLoop.Amount = on ? 1f : 0f;
        }

        private void Update()
        {
            if (pan != null && pan.transform.parent != socket) Release();
            // 불이 난 동안은 올려 둔 팬도 집을 수 없다.
            if (stove.Burning != wasBurning)
            {
                wasBurning = stove.Burning;
                if (pan != null) pan.SetHittable(!wasBurning);
            }
            var goal = On ? 1f : 0f;
            if (turned != goal)
            {
                turned = Mathf.MoveTowards(turned, goal, leverSeconds > 0f ? Time.deltaTime / leverSeconds : 1f);
                lever.localRotation = Quaternion.Euler(0f, 0f, leverAngle * Mathf.SmoothStep(0f, 1f, turned));
            }
            if (!On) return;
            flame.localScale = new Vector3(1f, 1f + flicker * (Mathf.PerlinNoise(Time.time * flickerSpeed, transform.position.x) * 2f - 1f), 1f);
            if (contents != null) contents.Cook(Time.deltaTime);
        }

        // 방금 든 자기 팬은 Update 전이라도 다시 받는다.
        public bool CanReceive(Item item) => !stove.Burning && (pan == null || (pan == item && item.transform.parent != socket)) && item.Data == panKind;

        public void Receive(Item item)
        {
            if (pan != null) Release();
            pan = item;
            contents = item.GetComponent<FryPan>();
            item.PutInto(socket, Vector3.zero, !stove.Burning);
        }

        public bool TryGetPreviewPose(Item item, out Pose pose)
        {
            pose = new Pose(socket.position, socket.rotation);
            return true;
        }

        public void Describe(InfoSheet sheet)
        {
            if (stove.Burning)
            {
                stove.Describe(sheet);
                return;
            }
            sheet.Title = Loc.Get(nameText);
            sheet.Note = Loc.Get("burner.state", $"<color=#{ColorUtility.ToHtmlStringRGB(On ? onColor : offColor)}>{Loc.Get(On ? "fryer.on" : "fryer.off")}</color>");
        }

        private void Release()
        {
            pan = null;
            contents = null;
        }
    }
}
