// 지금 상태를 보고 다음 할 일을 정하는 튜토리얼 단계의 공통 부분. 할 일 줄, 화살표와 외곽선 대상, 더 사야 할 상품을 알려 준다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Shop;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Tutorial
{
    public abstract class TutorialTask : MonoBehaviour
    {
        public struct Goal
        {
            public string Label;
            public int Have;
            public int Count;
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

        // 손에 든 것은 외곽선을 그리지 않는다.
        protected void SetFetch(GameObject place) => Fetch = place.transform.root == player ? null : place;

        protected bool Held(Component thing) => thing.transform.root == player;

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
