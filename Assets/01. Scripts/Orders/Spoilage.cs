// 다음 날로 넘어갈 때 냉장고 밖의 냉장 재료와 남은 조리 음식을 없애는 폐기 규칙
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Placement;
using Dosirak.Player;
using UnityEngine;

namespace Dosirak.Orders
{
    // 규칙(GDD 3절 "보관과 폐기").
    // 냉장 재료(익히기 전의 재료)는 냉장고 안에 있어야 남는다. 그 밖의 튀기거나 데운 음식과 썬 치킨은 어디 있든 사라진다.
    // 트레이와 바구니는 남고 담긴 음식만 사라진다. 봉지, 냉장 재료 택배 상자, 음식이 든 보울과 봉투는 통째로 사라진다.
    // 찬 반찬만 담은 사각 도시락은 냉장고 안이면 통째로 남고, 밖이면 통째로 사라진다. 밥이나 튀김이 하나라도 들었으면 어디 있든 통째로 사라진다.
    // 지은 밥은 냉장고에 넣어도 사라진다. 팬에 남긴 고기도 사라진다. 익힌 제육볶음은 냉장고 안에서만 남는다.
    public class Spoilage : MonoBehaviour
    {
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private FixtureCarrier carrier;

        private readonly HashSet<GameObject> doomed = new HashSet<GameObject>();
        private readonly List<(Transform root, Bounds inside)> fridges = new List<(Transform, Bounds)>();

        public void Run()
        {
            doomed.Clear();
            FindFridges();

            foreach (var bag in FindObjectsByType<TakeoutBag>(FindObjectsSortMode.None))
                if (!bag.IsEmpty) doomed.Add(bag.gameObject);
            foreach (var bowl in FindObjectsByType<RiceBowl>(FindObjectsSortMode.None))
                if (!bowl.IsEmpty && !Gone(bowl.transform)) doomed.Add(bowl.gameObject);
            foreach (var box in FindObjectsByType<SquareLunchbox>(FindObjectsSortMode.None))
                if (!box.IsEmpty && !Gone(box.transform) && (box.HasCooked || !InFridge(box.transform.position))) doomed.Add(box.gameObject);
            foreach (var box in FindObjectsByType<CardboardBox>(FindObjectsSortMode.None))
                if (box.HoldsChilled && !InFridge(box.transform.position)) doomed.Add(box.gameObject);

            foreach (var slicer in FindObjectsByType<ChickenSlicer>(FindObjectsSortMode.None)) slicer.DiscardLoaded();
            foreach (var paddle in FindObjectsByType<RicePaddle>(FindObjectsSortMode.None))
                if (paddle.HasRice) paddle.Spoil();
            foreach (var pot in FindObjectsByType<RicePot>(FindObjectsSortMode.None))
                if (pot.Cooked) pot.Spoil();
            foreach (var pan in FindObjectsByType<FryPan>(FindObjectsSortMode.None)) pan.Clear();

            foreach (var container in FindObjectsByType<PieceContainer>(FindObjectsSortMode.None))
            {
                if (Gone(container.transform)) continue;
                var cold = InFridge(container.transform.position);
                if (!HasSpoiled(container.Pieces, cold)) continue;
                if (container.IsBag) doomed.Add(container.gameObject);
                else container.RemoveWhere(p => Spoils(p, cold));
            }

            // 용기에 담기지 않은 낱개 (작업대 위나 손에 든 것).
            foreach (var item in FindObjectsByType<Item>(FindObjectsSortMode.None))
            {
                if (!item.IsPiece || Gone(item.transform)) continue;
                var parent = item.transform.parent;
                if (parent != null && parent.GetComponentInParent<PieceContainer>() != null) continue;
                if (parent != null && parent.GetComponentInParent<SquareLunchbox>() != null) continue;
                if (Spoils(item, InFridge(item.transform.position))) doomed.Add(item.gameObject);
            }

            // 냉장고에서 하룻밤을 넘긴 음식(제육볶음)은 차갑게 식는다.
            foreach (var item in FindObjectsByType<Item>(FindObjectsSortMode.None))
                if (item.IsPiece && !Gone(item.transform)) item.SetHeat(0f);

            // 봉투에 붙이지 못하고 남은 배달 영수증은 어디에 두었든 그날로 버린다.
            foreach (var receipt in FindObjectsByType<DeliveryReceipt>(FindObjectsSortMode.None))
                if (!Gone(receipt.transform)) doomed.Add(receipt.gameObject);

            interactor.Forget(doomed);
            foreach (var go in doomed)
            {
                // 사라지는 도시락 위에 얹힌 것은 그 높이만큼 내려앉는다.
                if (go.TryGetComponent<SquareLunchbox>(out var lunchbox)) lunchbox.LowerRiders();
                if (carrier.Carried != null && carrier.Carried.gameObject == go) carrier.Discard();
                else Destroy(go);
            }
        }

        // 냉장고 밖에 있어 다음 날 사라질 냉장 재료를 found에 담는다. 상자나 봉지, 트레이에 들었으면 그 용기를 담는다(튜토리얼 마감 안내).
        public void FindChilledOutside(List<GameObject> found)
        {
            found.Clear();
            FindFridges();
            foreach (var box in FindObjectsByType<CardboardBox>(FindObjectsInactive.Exclude))
                if (box.HoldsChilled && !InFridge(box.transform.position)) found.Add(box.gameObject);
            foreach (var item in FindObjectsByType<Item>(FindObjectsInactive.Exclude))
            {
                if (!item.IsPiece || !item.KeepsInFridge) continue;
                if (item.GetComponentInParent<CardboardBox>() != null || item.GetComponentInParent<RiceBowl>() != null) continue;
                var holder = item.GetComponentInParent<PieceContainer>();
                var place = holder != null ? holder.gameObject : item.gameObject;
                if (!InFridge(place.transform.position) && !found.Contains(place)) found.Add(place);
            }
        }

        // 냉장 재료(익히기 전의 재료)는 냉장고 안에서만 남는다. 그 밖의 음식(튀긴 것, 썬 치킨, 데운 것, 밥)은 다음 날 남지 않는다.
        private static bool Spoils(Item item, bool inFridge)
        {
            var data = item.Data;
            if (item.KeepsInFridge) return !inFridge;
            // 냉장 재료가 아닌 튀김 재료(캔 햄)는 튀기기 전이면 어디에 두어도 남는다.
            if (data.CookProfile != null && item.CookSeconds <= 0f) return false;
            return data.UsesTemperature || item.CookSeconds > 0f;
        }

        private static bool HasSpoiled(IReadOnlyList<Item> pieces, bool inFridge)
        {
            foreach (var p in pieces)
                if (Spoils(p, inFridge)) return true;
            return false;
        }

        // 이미 없앨 것으로 정한 물건 안에 있는지.
        private bool Gone(Transform t)
        {
            for (; t != null; t = t.parent)
                if (doomed.Contains(t.gameObject)) return true;
            return false;
        }

        // 문이 달린 기구(냉장고)의 몸통 충돌체를 그 기구 기준 상자 하나로 묶어 둔다. 기구를 돌려 놓아도 맞는다.
        private void FindFridges()
        {
            fridges.Clear();
            var seen = new HashSet<Movable>();
            foreach (var door in FindObjectsByType<FridgeDoor>(FindObjectsSortMode.None))
            {
                var fridge = door.GetComponentInParent<Movable>();
                if (fridge == null || !seen.Add(fridge)) continue;
                var root = fridge.transform;
                var inside = new Bounds();
                var first = true;
                foreach (var box in fridge.GetComponentsInChildren<BoxCollider>())
                {
                    // 문은 열려 있으면 앞으로 튀어나오므로 빼고, 안에 놓인 물건도 뺀다.
                    if (box.GetComponentInParent<FridgeDoor>() != null || box.GetComponentInParent<Item>() != null) continue;
                    var corner = box.center - box.size * 0.5f;
                    for (var i = 0; i < 8; i++)
                    {
                        var local = corner + Vector3.Scale(box.size, new Vector3(i & 1, (i >> 1) & 1, (i >> 2) & 1));
                        var p = root.InverseTransformPoint(box.transform.TransformPoint(local));
                        if (first) inside = new Bounds(p, Vector3.zero);
                        else inside.Encapsulate(p);
                        first = false;
                    }
                }
                if (!first) fridges.Add((root, inside));
            }
        }

        private bool InFridge(Vector3 position)
        {
            foreach (var (root, inside) in fridges)
                if (inside.Contains(root.InverseTransformPoint(position))) return true;
            return false;
        }
    }
}
