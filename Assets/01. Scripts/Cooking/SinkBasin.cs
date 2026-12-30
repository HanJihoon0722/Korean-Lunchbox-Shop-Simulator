// 싱크대 개수대. 쌀이 든 내솥을 끼우면 저절로 물이 나와 쌀 양에 맞는 시간 동안 차고 멈춘다. 빈 내솥을 끼운 채 쌀을 부었으면 E나 왼쪽 클릭으로 튼다
using Dosirak.Audio;
using Dosirak.Interaction;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Cooking
{
    public class SinkBasin : MonoBehaviour, IMachineInput, IInteractable
    {
        [Tooltip("내솥이 놓이는 자리. 내솥 바닥 가운데가 이 점에 온다.")]
        [SerializeField] private Transform socket;
        [Tooltip("수도꼭지 물줄기. 원점이 수도꼭지 입구이고 아래로 1m 뻗은 모델이다.")]
        [SerializeField] private Transform stream;
        [Tooltip("쌀 1kg당 물 받는 시간(초). 3kg이면 3초, 1.5kg이면 1.5초.")]
        [SerializeField] private float secondsPerKg = 1f;
        [Tooltip("물이 나오는 동안 나는 소리.")]
        [SerializeField] private SoundLoop flowLoop;

        private RicePot pot;
        private bool filling;
        private float fillSeconds;

        // 쌀이 들어 있고 아직 물을 받지 않은 내솥만 물을 받는다.
        public string UseLabel => pot != null && !filling && pot.CanTakeWater ? Loc.Get("sink.fill") : "";

        public RicePot Pot => pot;

        private void Awake() => stream.gameObject.SetActive(false);

        public void Use()
        {
            filling = true;
            fillSeconds = pot.Grams / 1000f * secondsPerKg;
            pot.Filling = true;
        }

        private void Update()
        {
            if (pot != null && pot.transform.parent != socket) pot = null;
            if (flowLoop != null) flowLoop.Amount = filling ? 1f : 0f;
            if (!filling) return;
            pot.SetWater(fillSeconds > 0f ? pot.Water + Time.deltaTime / fillSeconds : 1f);
            if (pot.Water >= 1f)
            {
                filling = false;
                stream.gameObject.SetActive(false);
                pot.Filling = false;
                return;
            }
            // 물줄기는 수도꼭지에서 물 면(없으면 쌀 면)까지 곧장 내려간다.
            var length = stream.position.y - pot.SurfaceY;
            stream.gameObject.SetActive(length > 0f);
            if (length > 0f) stream.localScale = new Vector3(1f, length / stream.parent.lossyScale.y, 1f);
        }

        // 방금 꺼낸 자기 내솥은 Update 전이라도 다시 받는다.
        public bool CanReceive(Item item) =>
            !filling && item.TryGetComponent<RicePot>(out var p)
            && (pot == null || (pot == p && item.transform.parent != socket));

        public void Receive(Item item)
        {
            pot = item.GetComponent<RicePot>();
            item.PutInto(socket, Vector3.zero, true);
            if (pot.CanTakeWater) Use();
        }

        public bool TryGetPreviewPose(Item item, out Pose pose)
        {
            pose = new Pose(socket.position, socket.rotation);
            return true;
        }

        // 내솥은 직접 집으므로 꺼내기는 없다.
        public bool CanUnload => false;

        public Item Docked => pot != null && pot.transform.parent == socket ? pot.Item : null;

        public Item Unload() => null;
    }
}
