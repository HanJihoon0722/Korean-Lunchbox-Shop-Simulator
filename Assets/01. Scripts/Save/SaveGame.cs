// 다음 날 아침이 될 때마다 가게의 모습을 저장 칸에 저장하고, 이어하면 씬을 그 모습으로 되돌리는 컴포넌트
using System;
using System.Collections;
using System.Collections.Generic;
using Dosirak.Audio;
using Dosirak.Cooking;
using Dosirak.Data;
using Dosirak.Dishes;
using Dosirak.Interaction;
using Dosirak.Orders;
using Dosirak.Placement;
using Dosirak.Player;
using Dosirak.Shop;
using Dosirak.Tutorial;
using UnityEngine;

namespace Dosirak.Save
{
    // 씬에 처음부터 있던 기구의 이름표를 다른 것이 옮기거나 만들기 전에 매긴다.
    [DefaultExecutionOrder(-900)]
    public class SaveGame : MonoBehaviour
    {
        [SerializeField] private SaveCatalog catalog;
        [SerializeField] private BusinessDay day;
        [SerializeField] private Wallet wallet;
        [SerializeField] private ShopReputation reputation;
        [SerializeField] private StoryGroup story;
        [SerializeField] private GroupPhone phone;
        [SerializeField] private ShopSign sign;
        [SerializeField] private DeliveryZone delivery;
        [SerializeField] private ShopWindow shop;
        [SerializeField] private GroupHandGuide groupGuide;
        [SerializeField] private FireGuide fireGuide;
        [SerializeField] private DishJob dishJob;
        [SerializeField] private MusicPlayer music;
        [SerializeField] private PlayerInteractor interactor;
        [SerializeField] private PlayerController controller;
        [SerializeField] private PlayerHud hud;
        [Tooltip("이어할 때 플레이어가 서는 자리를 가진 사장 차량.")]
        [SerializeField] private ShopVan van;

        private readonly Dictionary<string, Movable> sceneFixtures = new Dictionary<string, Movable>();
        private readonly Dictionary<Movable, string> fixtureKeys = new Dictionary<Movable, string>();
        private readonly Dictionary<string, FinishSurface> sceneSurfaces = new Dictionary<string, FinishSurface>();
        // 씬에 처음부터 있던 내솥. 4일차 안내가 가리키는 것이라 새로 만들지 않고 되쓴다.
        private RicePot scenePot;
        private bool restoring;

        // 되돌리기가 끝나 화면을 보여도 되는지.
        public bool Ready => SaveSession.Loading == null;

        private void Awake()
        {
            foreach (var movable in FindObjectsByType<Movable>(FindObjectsInactive.Include))
            {
                var key = Key(movable.transform, sceneFixtures);
                sceneFixtures[key] = movable;
                fixtureKeys[movable] = key;
            }
            foreach (var surface in FindObjectsByType<FinishSurface>(FindObjectsInactive.Include)) sceneSurfaces[Key(surface.transform, sceneSurfaces)] = surface;
            scenePot = FindAnyObjectByType<RicePot>();
        }

        private void OnEnable() => day.DayStarted += OnDayStarted;
        private void OnDisable() => day.DayStarted -= OnDayStarted;

        private void Start()
        {
            if (SaveSession.Loading != null) StartCoroutine(Restore(SaveSession.Loading));
        }

        private void OnDayStarted()
        {
            if (!restoring && SaveSession.Slot >= 0) StartCoroutine(SaveSoon());
        }

        // 폐기된 물건이 실제로 사라지고 보상 장식이 놓인 뒤에 저장한다. 화면은 아직 검다.
        private IEnumerator SaveSoon()
        {
            yield return null;
            yield return null;
            SaveFiles.Write(SaveSession.Slot, Capture());
        }

        // 씬 안의 자리 이름. 같은 이름의 형제는 순서까지 넣어 구별한다.
        private static string Key<T>(Transform t, Dictionary<string, T> taken)
        {
            var path = "";
            for (var p = t; p != null; p = p.parent)
            {
                var same = 0;
                if (p.parent != null)
                    for (var i = 0; i < p.GetSiblingIndex(); i++)
                        if (p.parent.GetChild(i).name == p.name) same++;
                path = $"/{p.name}{(same > 0 ? "#" + same : "")}{path}";
            }
            var key = path;
            for (var i = 1; taken.ContainsKey(key); i++) key = $"{path}@{i}";
            return key;
        }

        // ---- 저장 ----

        private SaveData Capture()
        {
            var data = new SaveData
            {
                savedAt = DateTime.Now.Ticks,
                shopName = sign.ShopName,
                day = day.Day,
                money = wallet.Money,
                rating = reputation.Rating,
                level = reputation.Level,
                exp = reputation.Exp,
                storiesTaken = story.TakenCount,
                storyActive = story.Active != null,
                storyDeliveryDay = story.DeliveryDay,
                phoneChance = phone.Chance,
                phoneCalled = phone.EverCalled,
                groupTaught = groupGuide.Taught,
                fireTaught = fireGuide.Taught,
                dishesStarted = dishJob.DishesStarted,
                music = music.Current < 0 ? "" : music.Tracks[music.Current].titleKey,
                musicPlaying = music.IsPlaying,
            };
            foreach (var item in shop.Seen)
                if (item.UnlockLevel > 1) data.seenProducts.Add(catalog.IdOf(item));
            var done = new HashSet<Item>();
            foreach (var movable in FindObjectsByType<Movable>())
                if (!movable.TryGetComponent<CardboardBox>(out _) && !movable.TryGetComponent<DeliveryBox>(out _)) CaptureFixture(data, movable, done);
            foreach (var box in FindObjectsByType<CardboardBox>())
            {
                var owner = AddBox(data, box.Source, box.transform);
                if (owner < 0) continue;
                for (var i = 0; i < box.Slots.Count; i++)
                    if (box.Slots[i] != null) CaptureItem(data, box.Slots[i], ItemPlace.Box, owner, i, done);
            }
            foreach (var box in FindObjectsByType<DeliveryBox>()) AddBox(data, box.Item, box.transform);
            foreach (var (item, count, seconds) in delivery.Waiting) data.parcels.Add(new SavedParcel { product = catalog.IdOf(item), count = count, seconds = seconds });
            CaptureFinishes(data);

            if (interactor.HeldWhole != null)
            {
                var held = interactor.HeldWhole;
                var owner = CaptureItem(data, held, ItemPlace.Held, -1, 0, done);
                if (owner >= 0 && held.TryGetComponent<StackTop>(out var stack))
                    foreach (var rider in stack.Riders)
                        if (rider != null && rider.TryGetComponent<Item>(out var item)) CaptureItem(data, item, ItemPlace.Rider, owner, 0, done);
            }
            foreach (var piece in interactor.HeldPieces) CaptureItem(data, piece, ItemPlace.Held, -1, 0, done);
            // 나머지는 바닥이나 작업대 위에 놓인 것이다. 다른 물건 안에 든 것은 그 물건이 함께 적는다.
            foreach (var item in FindObjectsByType<Item>())
                if (!done.Contains(item) && (item.transform.parent == null || item.transform.parent.GetComponentInParent<Item>() == null))
                    CaptureItem(data, item, ItemPlace.World, -1, 0, done);
            return data;
        }

        private void CaptureFixture(SaveData data, Movable movable, HashSet<Item> done)
        {
            var saved = new SavedFixture { position = movable.transform.position, rotation = movable.transform.rotation, origin = catalog.IdOf(movable.Origin) };
            if (fixtureKeys.TryGetValue(movable, out var key)) saved.sceneKey = key;
            else if (saved.origin == null)
            {
                Debug.LogError($"{movable.name}이 어디서 왔는지 몰라 저장하지 못했다.");
                return;
            }
            var owner = data.fixtures.Count;
            data.fixtures.Add(saved);
            if (movable.TryGetComponent<FryerOil>(out var oil))
            {
                saved.oilLevel = oil.Level;
                saved.oilDirt = oil.Dirt;
                saved.burning = oil.Burning;
            }
            if (movable.TryGetComponent<GasStove>(out var stove)) saved.burning = stove.Burning;
            if (movable.TryGetComponent<RiceCooker>(out var cooker)) saved.cookLeft = cooker.CookLeft;
            if (movable.TryGetComponent<TrayWellTop>(out var top))
                foreach (var well in top.Wells)
                {
                    if (well.Slot.Tray != null) CaptureItem(data, well.Slot.Tray, ItemPlace.Well, owner, saved.wells.Count, done);
                    saved.wells.Add(new SavedWell { center = well.Center, yaw = well.Yaw, kind = well.Kind });
                }
            var docks = Docks(movable);
            for (var i = 0; i < docks.Count; i++)
                if (docks[i].Docked != null) CaptureItem(data, docks[i].Docked, ItemPlace.Dock, owner, i, done);
        }

        // 기구의 투입구들. 파고 메우는 홈은 따로 다룬다.
        private static List<IMachineInput> Docks(Movable movable)
        {
            var docks = new List<IMachineInput>(movable.GetComponentsInChildren<IMachineInput>(true));
            docks.RemoveAll(d => d is TraySlot);
            return docks;
        }

        private int AddBox(SaveData data, ShopItemData product, Transform box)
        {
            var id = catalog.IdOf(product);
            if (id == null)
            {
                Debug.LogError($"{box.name}의 상품을 몰라 저장하지 못했다.");
                return -1;
            }
            data.boxes.Add(new SavedBox { product = id, position = box.position, rotation = box.rotation });
            return data.boxes.Count - 1;
        }

        private void CaptureFinishes(SaveData data)
        {
            foreach (var pair in sceneSurfaces)
                for (var face = 0; face < pair.Value.FaceCount; face++)
                {
                    if (!pair.Value.CanFinish(face)) continue;
                    var material = pair.Value.GetFaceMaterial(face);
                    foreach (var finish in catalog.All<FinishData>())
                        if (finish.Material == material) data.finishes.Add(new SavedFinish { sceneKey = pair.Key, face = face, finish = catalog.IdOf(finish) });
                }
        }

        // 물건 하나와 그 안에 든 것을 적고 번호를 돌려준다. 익힌 음식은 다음 날 아침에 남지 않으므로 익힘과 온도는 적지 않는다.
        private int CaptureItem(SaveData data, Item item, ItemPlace place, int owner, int slot, HashSet<Item> done)
        {
            foreach (var inside in item.GetComponentsInChildren<Item>(true)) done.Add(inside);
            var kind = catalog.IdOf(item.Data);
            if (kind == null || catalog.PrefabOf(kind) == null)
            {
                Debug.LogError($"{item.name}은 저장 목록에 없어 저장하지 못했다.");
                return -1;
            }
            var t = item.transform;
            var local = place == ItemPlace.Box || place == ItemPlace.Rider;
            var saved = new SavedItem
            {
                kind = kind, place = place, owner = owner, slot = slot,
                position = local ? t.localPosition : t.position,
                rotation = local ? t.localRotation : t.rotation,
            };
            var index = data.items.Count;
            data.items.Add(saved);
            if (item.TryGetComponent<PieceContainer>(out var pieces) && pieces.Count > 0)
            {
                saved.pieceKind = catalog.IdOf(pieces.Last.Data);
                saved.pieceCount = pieces.Count;
            }
            if (item.TryGetComponent<SquareLunchbox>(out var lunchbox))
                foreach (var side in lunchbox.SideKinds) saved.sides.Add(catalog.IdOf(side));
            if (item.TryGetComponent<RiceStock>(out var rice)) saved.amount = rice.Grams;
            if (item.TryGetComponent<BagStack>(out var bags)) saved.amount = bags.Count;
            if (item.TryGetComponent<OilCan>(out var can)) saved.level = can.Dirt;
            if (item.TryGetComponent<RicePot>(out var pot))
            {
                saved.amount = pot.Grams;
                saved.level = pot.Water;
            }
            if (item.TryGetComponent<DeliveryReceipt>(out var receipt))
            {
                saved.amount = receipt.Number;
                saved.appName = receipt.AppName;
                foreach (var menu in receipt.Menus) saved.menus.Add(catalog.IdOf(menu));
            }
            if (item.TryGetComponent<TrayNest>(out var nest) && nest.Upper != null) CaptureItem(data, nest.Upper.Item, ItemPlace.Nest, index, 0, done);
            return index;
        }

        // ---- 이어하기 ----

        private IEnumerator Restore(SaveData data)
        {
            restoring = true;
            controller.Frozen = true;
            // 씬에 처음부터 있던 것들이 제자리에 담기고 꽂히기(Start)를 기다린다.
            yield return null;
            yield return null;

            wallet.Restore(data.money);
            reputation.Restore(data.rating, data.level, data.exp, data.storiesTaken > (data.storyActive ? 1 : 0));
            story.Restore(data.storiesTaken, data.storyActive, data.storyDeliveryDay);
            phone.Restore(data.phoneChance, data.phoneCalled);
            groupGuide.Taught = data.groupTaught;
            fireGuide.Taught = data.fireTaught;
            dishJob.Restore(data.dishesStarted);
            shop.RestoreSeen(data.seenProducts.ConvertAll(id => catalog.Find<ShopItemData>(id)));
            music.Restore(data.music, data.musicPlaying);
            sign.SetName(data.shopName, false);
            var fixtures = data.fixtures.ConvertAll(RestoreFixture);
            var boxes = data.boxes.ConvertAll(b => delivery.RestoreBox(catalog.Find<ShopItemData>(b.product), new Pose(b.position, b.rotation)));
            foreach (var parcel in data.parcels) delivery.Restore(catalog.Find<ShopItemData>(parcel.product), parcel.count, parcel.seconds);
            foreach (var finish in data.finishes)
                if (sceneSurfaces.TryGetValue(finish.sceneKey, out var surface)) surface.SetFaceMaterial(finish.face, catalog.Find<FinishData>(finish.finish).Material);
            // 새로 만든 기구에 딸려 온 물건(튀김 바구니, 내솥)도 제자리에 꽂힌 뒤에 함께 치운다.
            yield return null;

            foreach (var item in FindObjectsByType<Item>())
                if (item != scenePot.Item) Destroy(item.gameObject);
            scenePot.transform.SetParent(null);
            var wells = new List<List<TraySlot>>();
            for (var i = 0; i < fixtures.Count; i++)
            {
                wells.Add(new List<TraySlot>());
                if (fixtures[i] == null || !fixtures[i].TryGetComponent<TrayWellTop>(out var top)) continue;
                top.ClearWells();
                foreach (var well in data.fixtures[i].wells) wells[i].Add(top.Restore(well.center, well.yaw, well.kind));
            }
            yield return null;

            var potUsed = false;
            var items = new List<Item>();
            foreach (var saved in data.items)
            {
                var item = MakeItem(saved, ref potUsed);
                items.Add(item);
                if (item != null) PutBack(item, saved, items, fixtures, boxes, wells);
            }
            if (!potUsed) Destroy(scenePot.gameObject);
            // 위에 얹힌 것까지 만든 뒤에 들어야 함께 들린다.
            for (var i = 0; i < items.Count; i++)
                if (items[i] != null && data.items[i].place == ItemPlace.Held) interactor.RestoreHeld(items[i]);

            day.Restore(data.day);
            controller.Teleport(van.ArrivePoint.position, van.ArrivePoint.eulerAngles.y);
            // 레벨 게이지가 1에서부터 차오르지 않게 지금 값으로 다시 맞춘다.
            hud.enabled = false;
            hud.enabled = true;
            controller.Frozen = false;
            restoring = false;
            SaveSession.Loaded();
        }

        private Movable RestoreFixture(SavedFixture saved)
        {
            Movable movable = null;
            if (!string.IsNullOrEmpty(saved.sceneKey)) sceneFixtures.TryGetValue(saved.sceneKey, out movable);
            else
            {
                var product = catalog.Find<ShopItemData>(saved.origin);
                var reward = catalog.Find<StoryOrderData>(saved.origin);
                var prefab = product != null ? product.FixturePrefab : reward != null ? reward.Reward : null;
                if (prefab != null)
                {
                    movable = Instantiate(prefab);
                    movable.name = product != null ? product.DisplayName : prefab.name;
                    movable.Origin = product != null ? (ScriptableObject)product : reward;
                }
            }
            if (movable == null) return null;
            movable.transform.SetPositionAndRotation(saved.position, saved.rotation);
            if (movable.TryGetComponent<FryerOil>(out var oil)) oil.Restore(saved.oilLevel, saved.oilDirt, saved.burning);
            if (movable.TryGetComponent<GasStove>(out var stove)) stove.Restore(saved.burning);
            if (movable.TryGetComponent<RiceCooker>(out var cooker)) cooker.RestoreCook(saved.cookLeft);
            return movable;
        }

        private Item MakeItem(SavedItem saved, ref bool potUsed)
        {
            var kind = catalog.Find<ItemData>(saved.kind);
            var prefab = catalog.PrefabOf(saved.kind);
            if (kind == null || prefab == null) return null;
            Item item;
            if (!potUsed && prefab.TryGetComponent<RicePot>(out _))
            {
                item = scenePot.Item;
                potUsed = true;
            }
            else
            {
                item = Instantiate(prefab);
                item.Init(kind);
            }
            if (saved.pieceCount > 0 && item.TryGetComponent<PieceContainer>(out var pieces))
                for (var i = 0; i < saved.pieceCount; i++) pieces.Receive(MakePiece(saved.pieceKind));
            if (item.TryGetComponent<SquareLunchbox>(out var lunchbox))
                foreach (var side in saved.sides) lunchbox.Receive(MakePiece(side));
            if (item.TryGetComponent<RiceStock>(out var rice)) rice.Restore(saved.amount);
            if (item.TryGetComponent<BagStack>(out var bags)) bags.Restore(saved.amount);
            if (item.TryGetComponent<OilCan>(out var can)) can.Restore(saved.level);
            if (item.TryGetComponent<RicePot>(out var pot)) pot.Restore(saved.amount, saved.level);
            if (item.TryGetComponent<DeliveryReceipt>(out var receipt)) receipt.Fill(saved.amount, saved.appName, saved.menus.ConvertAll(catalog.Find<MenuData>));
            return item;
        }

        private Item MakePiece(string kind)
        {
            var piece = Instantiate(catalog.PrefabOf(kind));
            piece.Init(catalog.Find<ItemData>(kind));
            return piece;
        }

        private static void PutBack(Item item, SavedItem saved, List<Item> items, List<Movable> fixtures, List<GameObject> boxes, List<List<TraySlot>> wells)
        {
            var pose = new Pose(saved.position, saved.rotation);
            switch (saved.place)
            {
                case ItemPlace.World:
                case ItemPlace.Held:
                    item.PlaceAt(pose);
                    break;
                case ItemPlace.Rider:
                    var below = items[saved.owner].transform;
                    item.PlaceAt(new Pose(below.TransformPoint(pose.position), below.rotation * pose.rotation));
                    break;
                case ItemPlace.Dock:
                    Docks(fixtures[saved.owner])[saved.slot].Receive(item);
                    break;
                case ItemPlace.Well:
                    wells[saved.owner][saved.slot].Receive(item);
                    break;
                case ItemPlace.Box:
                    boxes[saved.owner].GetComponent<CardboardBox>().Restore(saved.slot, item, pose.position, pose.rotation);
                    break;
                case ItemPlace.Nest:
                    items[saved.owner].GetComponent<TrayNest>().Nest(item.GetComponent<TrayNest>());
                    break;
            }
        }
    }
}
