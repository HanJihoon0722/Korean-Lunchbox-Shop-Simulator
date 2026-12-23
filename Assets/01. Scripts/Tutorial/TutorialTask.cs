// 지금 상태를 보고 다음 할 일을 정하는 튜토리얼 단계의 공통 부분. 할 일 줄, 화살표와 외곽선 대상, 더 사야 할 상품을 알려 준다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Dosirak.Tutorial
{
    public abstract class TutorialTask : MonoBehaviour
    {
        public struct Goal
        {
            public string Label;
            public int Have;
            public int Count;
            // 글 첫머리가 키 이름이면 그 뒤에 키 모양 배경을 깐다.
            public bool Key;
        }

        [Tooltip("손에 든 것을 알아볼 플레이어 루트.")]
        [SerializeField] private Transform player;
        [SerializeField] private DeliveryZone delivery;
        [Tooltip("살 것이 있으면 화살표가 가리킬 PC 자리.")]
        [SerializeField] private Transform pcTarget;
        [Tooltip("상태를 다시 살피는 간격(초).")]
        [SerializeField] private float checkSeconds = 0.1f;
        [Tooltip("물건에서 화살표 기준 높이까지(m).")]
        [SerializeField] protected float itemHeight = 0.1f;

        private float timer;

        public abstract bool Finished { get; }
        public abstract IReadOnlyList<Goal> Goals { get; }

        // 화살표를 띄울 대상(없으면 숨긴다)과 글과 높이, 외곽선을 그릴 가져올 물건(없으면 null), PC에서 강조할 상품(없으면 null).
        public Transform MarkTarget { get; private set; }
        public string MarkText { get; private set; }
        public float MarkHeight { get; private set; }
        public GameObject Fetch { get; private set; }
        public ShopItemData ToBuy { get; private set; }
        // 외곽선을 굵어졌다 가늘어지게 해 눈에 띄게 할지.
        public virtual bool PulseFetch => false;

        // 개수와 상관없이 했는지만 보는 할 일 줄.
        protected static Goal One(string key, bool done) => new Goal { Label = Loc.Get(key), Have = done ? 1 : 0, Count = 1 };

        // 키 이름으로 시작하는 할 일 줄. 키 배경이 옆 글자에 닿지 않게 키 양옆을 띄운다.
        protected static Goal KeyGoal(InputActionAsset actions, string key, string action, bool done) =>
            new Goal { Label = Loc.Get(key, $"<space=0.4em>{KeyName(actions, action)}<space=0.35em>"), Have = done ? 1 : 0, Count = 1, Key = true };

        private static string KeyName(InputActionAsset actions, string action) =>
            actions.FindActionMap("Player", true).FindAction(action, true).GetBindingDisplayString(InputBinding.DisplayStringOptions.DontIncludeInteractions);

        // 글의 {0}에 Player 액션의 지금 키 이름을 넣는다.
        protected static string KeyText(InputActionAsset actions, string key, string action) =>
            Loc.Get(key, KeyName(actions, action));

        // checkSeconds마다 상태를 다시 살핀다. 살폈으면 true다.
        public bool Tick()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return false;
            timer = checkSeconds;
            Check();
            return true;
        }

        // 지금 상태에서 할 일 개수와 다음 할 일을 다시 정한다.
        public abstract void Check();

        // 이 단계를 끝낸 상태로 만든다(개발자 패널의 단계 스킵). 손에는 아무것도 들지 않았을 때 부른다.
        public abstract void Complete();

        // area 바닥 높이에서 size 크기의 것이 아무것과도 겹치지 않는 자리(바닥 가운데)를 찾는다.
        public static bool TryFindSpot(Bounds area, Vector3 size, out Vector3 spot)
        {
            const float step = 0.1f, gap = 0.03f;
            // 바닥에서 띄우는 높이. 상자는 속이 비어 있어, 바닥판(5mm)보다 높이 띄우면 큰 상자 속을 빈자리로 잘못 본다.
            const float lift = 0.001f;
            // 방금 옮긴 것도 겹침 검사에 잡히게 한다.
            Physics.SyncTransforms();
            var half = size * 0.5f + new Vector3(gap, 0f, gap);
            for (var z = area.min.z + half.z; z <= area.max.z - half.z + 0.001f; z += step)
            for (var x = area.min.x + half.x; x <= area.max.x - half.x + 0.001f; x += step)
            {
                spot = new Vector3(x, area.min.y, z);
                if (!Physics.CheckBox(spot + Vector3.up * (half.y + lift), half - Vector3.up * (lift * 0.5f), Quaternion.identity, ~0, QueryTriggerInteraction.Ignore)) return true;
            }
            spot = default;
            return false;
        }

        // 물건을 area 안 빈자리에 내려놓는다. 자리가 없으면 그대로 둔다.
        protected static void PutDown(Item item, Bounds area)
        {
            var box = item.LocalBox;
            if (!TryFindSpot(area, box.size, out var spot)) return;
            item.PlaceAt(new Pose(spot - new Vector3(box.center.x, box.min.y, box.center.z), Quaternion.identity));
        }

        protected void Mark(Transform target, string text, float height)
        {
            MarkTarget = target;
            MarkText = text;
            MarkHeight = height;
            Fetch = null;
            ToBuy = null;
        }

        // 다른 단계가 정한 다음 할 일을 그대로 쓴다.
        protected void MarkLike(TutorialTask other)
        {
            Mark(other.MarkTarget, other.MarkText, other.MarkHeight);
            Fetch = other.Fetch;
            ToBuy = other.ToBuy;
        }

        protected bool Ordered(ShopItemData item) => delivery.PendingBoxes(item) > 0;

        // 살 것이 있으면 PC를 가리킨다. 이미 주문해 배달을 기다리는 동안은 띄우지 않는다.
        protected void MarkBuy(ShopItemData item)
        {
            if (Ordered(item)) return;
            Mark(pcTarget, Loc.Get("tutorial.fry.buy", item.DisplayName), 0f);
            ToBuy = item;
        }

        // 튀긴 것은 워머에 넣기 전까지 식지 않게 한다. 처음 하는 사람이 천천히 해도 얼어붙어 다시 튀기지 않는다.
        protected static void KeepHot(Item item)
        {
            if (item.IsCookable && item.CookSeconds > 0f) item.KeepHot();
        }

        // 손에 든 것은 외곽선을 그리지 않는다.
        protected void SetFetch(GameObject place) => Fetch = place.transform.root == player ? null : place;

        protected bool Held(Component thing) => thing.transform.root == player;

        // 용기나 상자째가 아니라 그 물건만 손에 들고 있는지.
        protected bool InHand(Item item) => Held(item) && Holder(item) == null && item.GetComponentInParent<CardboardBox>() == null;

        // 이 종류의 물건 중 쓸 것 하나. 손에 든 것, 밖에 놓인 것, 상자 안의 것 순으로 고른다. 이미 보울이나 비닐봉투에 담긴 것, 언 것, 덜 익거나 탄 것은 뺀다.
        protected Item Find(ItemData kind)
        {
            Item best = null;
            var bestScore = -1;
            foreach (var item in FindObjectsByType<Item>(FindObjectsInactive.Exclude))
            {
                if (item.Data != kind || item.Frozen || item.Doneness != Doneness.Good) continue;
                if (item.GetComponentInParent<RiceBowl>() != null || item.GetComponentInParent<TakeoutBag>() != null) continue;
                if (item.TryGetComponent<TrayNest>(out var nest) && nest.HasUpper) continue;
                var score = InHand(item) ? 3 : Held(item) ? 2 : item.GetComponentInParent<CardboardBox>() == null ? 1 : 0;
                if (score <= bestScore) continue;
                best = item;
                bestScore = score;
            }
            return best;
        }

        // 단계 스킵용. 이 종류를 하나 꺼내 온다. 없으면 새로 만든다.
        protected Item TakeOrCreate(ItemData kind, Item prefab)
        {
            var item = Find(kind);
            if (item == null) return ItemFactory.Create(prefab, kind);
            var holder = Holder(item);
            return holder != null ? holder.TakeOne(null) : item;
        }

        // 낱개가 담긴 용기(봉지, 바구니, 트레이). 낱개로 놓여 있으면 null.
        protected static PieceContainer Holder(Item piece) =>
            piece.transform.parent != null ? piece.transform.parent.GetComponentInParent<PieceContainer>() : null;

        // 가서 봐야 할 물건. 택배 상자 안이면 상자, 용기에 담겼으면 용기, 아니면 그 물건이다.
        protected static GameObject Place(Item item)
        {
            var box = item.GetComponentInParent<CardboardBox>();
            if (box != null) return box.gameObject;
            var holder = Holder(item);
            return holder != null ? holder.gameObject : item.gameObject;
        }
    }
}
