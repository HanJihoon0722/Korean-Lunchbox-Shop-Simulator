// 산 물건을 잠깐 뒤 뒷마당 택배 존의 빈자리에 택배 상자로 내려놓는 컴포넌트. 내용물은 상자를 조준하면 오른쪽 패널에 보인다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Shop
{
    public class DeliveryZone : MonoBehaviour
    {
        // 주문하고 상자가 도착하기까지 걸리는 시간(초).
        [SerializeField] private float deliverySeconds = 5f;
        // 택배 존 크기(m). 이 오브젝트 위치가 가운데, 앞(+Z)이 세로 방향이다.
        [SerializeField] private Vector2 size = new Vector2(4f, 2f);
        // 빈자리를 찾는 간격(m)과 상자 사이 여유(m).
        [SerializeField] private float searchStep = 0.1f;
        [SerializeField] private float gap = 0.05f;
        [SerializeField] private DeliveryBox fixtureBoxPrefab;

        private struct Pending
        {
            public ShopItemData Item;
            public int Count;
            public float ArriveTime;
        }

        private readonly List<Pending> pending = new List<Pending>();

        // 상자가 택배 존에 놓이면 상품과 상자를 알린다.
        public event System.Action<ShopItemData, GameObject> Delivered;

        // 주문했지만 아직 도착하지 않은 그 상품의 상자 수.
        public int PendingBoxes(ShopItemData item) => pending.FindAll(p => p.Item == item).Count;

        // 아직 오지 않은 주문의 상품, 개수, 남은 시간(초). 저장할 때 읽는다.
        public IEnumerable<(ShopItemData item, int count, float seconds)> Waiting
        {
            get
            {
                foreach (var p in pending) yield return (p.Item, p.Count, Mathf.Max(0f, p.ArriveTime - Time.time));
            }
        }

        // 저장한 주문을 남은 시간만큼 기다리게 되돌린다.
        public void Restore(ShopItemData item, int count, float seconds) =>
            pending.Add(new Pending { Item = item, Count = count, ArriveTime = Time.time + seconds });

        // 저장한 택배 상자를 그 자리에 다시 놓는다. 봉지 상자의 내용물은 Start 뒤에 CardboardBox.Restore로 채운다.
        public GameObject RestoreBox(ShopItemData item, Pose pose)
        {
            GameObject box;
            if (item.IsFixture)
            {
                var fixtureBox = Instantiate(fixtureBoxPrefab);
                fixtureBox.Init(item);
                box = fixtureBox.gameObject;
            }
            else box = MakeBagBox(item, 0).gameObject;
            box.transform.SetPositionAndRotation(pose.position, pose.rotation);
            return box;
        }

        private static CardboardBox MakeBagBox(ShopItemData item, int count)
        {
            var bagBox = Instantiate(item.BagBox);
            // 묶음으로 파는 것(보울 20개)은 묶음 수에 묶음 개수를 곱해 담고, 상자 이름은 낱개 이름이다.
            var name = item.PiecesPerUnit > 1 ? item.BagKind.NameText : item.NameText;
            bagBox.Init(item.BagPrefab, item.BagKind, item.FillKind, item.PiecePrefab, count * item.PiecesPerUnit, name, item.Icon);
            bagBox.Source = item;
            return bagBox;
        }

        // 상자 하나를 주문한다. count는 봉지 상자에 담을 봉지(낱개) 수다.
        public void Order(ShopItemData item, int count) =>
            pending.Add(new Pending { Item = item, Count = count, ArriveTime = Time.time + deliverySeconds });

        // 기다리는 주문을 모두 바로 도착할 때로 만들고 내려놓는다(개발자 패널의 튜토리얼 단계 스킵).
        public void ArriveNow()
        {
            for (var i = 0; i < pending.Count; i++)
            {
                var p = pending[i];
                p.ArriveTime = Time.time;
                pending[i] = p;
            }
            Update();
        }

        // 도착할 때가 된 주문을 순서대로 내려놓는다. 자리가 없으면 다음 프레임에 다시 본다.
        private void Update()
        {
            while (pending.Count > 0 && pending[0].ArriveTime <= Time.time)
            {
                if (!Deliver(pending[0].Item, pending[0].Count)) break;
                pending.RemoveAt(0);
            }
        }

        private bool Deliver(ShopItemData item, int count)
        {
            if (item.IsFixture)
            {
                var box = Instantiate(fixtureBoxPrefab);
                box.Init(item);
                return Settle(item, box.gameObject, box.Size);
            }
            if (item.ComesBare) return DeliverBare(item, count);
            var bagBox = MakeBagBox(item, count);
            return Settle(item, bagBox.gameObject, BoxSize(bagBox.transform));
        }

        // 상자 없이 오는 물건(쌀 포대)을 한자리에 위로 쌓아 놓고 하나씩 알린다.
        private bool DeliverBare(ShopItemData item, int count)
        {
            var first = ItemFactory.Create(item.BagPrefab, item.BagKind, item.FillKind, item.PiecePrefab);
            var box = first.LocalBox;
            first.gameObject.SetActive(false);
            if (!TryFindSpot(new Vector3(box.size.x, box.size.y * count, box.size.z), out var spot))
            {
                Destroy(first.gameObject);
                return false;
            }
            spot -= transform.rotation * new Vector3(box.center.x, box.min.y, box.center.z);
            for (var i = 0; i < count; i++)
            {
                var piece = i == 0 ? first : ItemFactory.Create(item.BagPrefab, item.BagKind, item.FillKind, item.PiecePrefab);
                piece.gameObject.SetActive(true);
                piece.PlaceAt(new Pose(spot + Vector3.up * (box.size.y * i), transform.rotation));
                Delivered?.Invoke(item, piece.gameObject);
            }
            return true;
        }

        // 빈자리를 찾아 상자를 놓는다. 자리가 없으면 상자를 없애고 false.
        private bool Settle(ShopItemData item, GameObject box, Vector3 boxSize)
        {
            box.SetActive(false);
            if (!TryFindSpot(boxSize, out var position))
            {
                Destroy(box);
                return false;
            }
            box.transform.SetPositionAndRotation(position, transform.rotation);
            box.SetActive(true);
            Delivered?.Invoke(item, box);
            return true;
        }

        // 택배 존 안을 뒤쪽(-Z) 왼쪽부터 훑으며 상자(바닥 중앙 기준)가 다른 것과 겹치지 않는 자리를 찾는다.
        private bool TryFindSpot(Vector3 boxSize, out Vector3 position)
        {
            position = default;
            var half = boxSize * 0.5f + new Vector3(gap, 0f, gap);
            var rangeX = size.x * 0.5f - half.x;
            var rangeZ = size.y * 0.5f - half.z;
            if (rangeX < 0f || rangeZ < 0f) return false;
            var t = transform;
            // 같은 순간에 먼저 내려놓은 것(쌀 포대, 단체 박스 더미)도 자리를 차지한 것으로 본다.
            Physics.SyncTransforms();
            // 바닥에 닿은 것이 겹침으로 잡히지 않게 조금 띄운다. 상자는 속이 비어 있어, 바닥판(5mm)보다 높이 띄우면 큰 상자 속을 빈자리로 잘못 본다.
            const float skin = 0.001f;
            var lift = Vector3.up * (half.y + skin);
            for (var z = -rangeZ; z <= rangeZ + 0.001f; z += searchStep)
            for (var x = -rangeX; x <= rangeX + 0.001f; x += searchStep)
            {
                var spot = t.TransformPoint(new Vector3(x, 0f, z));
                if (Physics.CheckBox(spot + lift, half - Vector3.up * skin, t.rotation, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)) continue;
                position = spot;
                return true;
            }
            return false;
        }

        // 루트 아래 충돌체를 모두 감싸는 크기. 봉지 상자는 루트 원점이 바닥 중앙이다.
        public static Vector3 BoxSize(Transform root)
        {
            var colliders = root.GetComponentsInChildren<BoxCollider>(true);
            var bounds = new Bounds(Vector3.zero, Vector3.zero);
            foreach (var c in colliders)
            {
                if (c.GetComponentInParent<Item>(true) != null) continue;
                var center = root.InverseTransformPoint(c.transform.TransformPoint(c.center));
                bounds.Encapsulate(new Bounds(center, Vector3.Scale(c.size, c.transform.lossyScale)));
            }
            return bounds.size;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.matrix = transform.localToWorldMatrix;
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireCube(Vector3.zero, new Vector3(size.x, 0.01f, size.y));
        }
    }
}
