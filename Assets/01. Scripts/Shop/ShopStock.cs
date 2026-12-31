// 상점 카드에 보일 재고를 세는 상태 없는 도우미. 팩 수가 아니라 낱개로, 날것과 안 쓴 용기만 세고 도시락에 담긴 것은 뺀다
using System.Collections.Generic;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Texts;
using UnityEngine;

namespace Dosirak.Shop
{
    public static class ShopStock
    {
        // 상품마다 가게와 택배 상자에 있는 양과 배송 중인 양을 더한다. 쌀은 g, 기름은 L, 봉투는 장, 나머지는 개다.
        public static Dictionary<ShopItemData, int> Count(IEnumerable<ShopItemData> products, DeliveryZone delivery)
        {
            var stock = new Dictionary<ShopItemData, int>();
            var items = Object.FindObjectsByType<Item>(FindObjectsInactive.Exclude);
            foreach (var product in products)
            {
                var total = 0;
                foreach (var item in items) total += AmountIn(item, product);
                stock[product] = total;
            }
            foreach (var (product, count, _) in delivery.Waiting)
                if (stock.ContainsKey(product)) stock[product] += count * PerUnit(product);
            return stock;
        }

        public static string Label(ShopItemData product, int amount)
        {
            if (product.BagPrefab.TryGetComponent<RiceStock>(out _)) return Loc.Get("shop.stock.kg", (amount / 1000f).ToString("0.#"));
            if (product.BagPrefab.TryGetComponent<OilCan>(out _)) return Loc.Get("shop.stock.liter", amount);
            if (product.BagPrefab.TryGetComponent<BagStack>(out _)) return Loc.Get("shop.stock.sheets", amount);
            return Loc.Get("shop.stock.count", amount);
        }

        private static int AmountIn(Item item, ShopItemData product)
        {
            // 쌀은 포대에서 되박에 덜어 둔 것도 센다.
            if (product.BagPrefab.TryGetComponent<RiceStock>(out _)) return item.TryGetComponent<RiceStock>(out var rice) ? rice.Grams : 0;
            if (item.Data != (product.FillKind != null ? product.FillKind : product.BagKind)) return 0;
            if (item.TryGetComponent<OilCan>(out var oil)) return oil.Liters;
            if (item.TryGetComponent<BagStack>(out var bags)) return bags.Count;
            // 빈 용기끼리는 겹쳐 쌓이므로 부모를 보지 않고 자기가 비었는지만 본다.
            if (item.TryGetComponent<RiceBowl>(out var bowl)) return bowl.IsEmpty ? 1 : 0;
            if (item.TryGetComponent<SquareLunchbox>(out var lunchbox)) return lunchbox.IsEmpty ? 1 : 0;
            if (item.TryGetComponent<GroupBox>(out var group)) return group.Foods.Count == 0 ? 1 : 0;
            var parent = item.transform.parent;
            var packed = parent != null && (parent.TryGetComponent<RiceBowl>(out _) || parent.TryGetComponent<SquareLunchbox>(out _));
            return packed || item.CookSeconds > 0f ? 0 : 1;
        }

        // 하나를 사면 오는 양.
        private static int PerUnit(ShopItemData product)
        {
            if (product.FillKind != null) return product.FillKind.PerBag;
            if (product.BagPrefab.TryGetComponent<RiceStock>(out var rice)) return rice.Grams;
            if (product.BagPrefab.TryGetComponent<OilCan>(out var oil)) return oil.Liters;
            if (product.BagPrefab.TryGetComponent<BagStack>(out var bags)) return bags.MaxCount;
            return product.PiecesPerUnit;
        }
    }
}
