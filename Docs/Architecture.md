# 코드 구조 (Architecture)

> 상태: v0.46. v0.46에서 제육덮밥을 넣었다. 양면으로 굽는 양수 팬(`FryPan`)과 가스 화구(`GasStove`, `StoveBurner`, `BurnerLever`)를 더했고, `InfoSheet`가 게이지를 여러 개 담는다. `ItemData.reheatable`과 `StoryOrderData.levelAtLeast`가 늘었고 새 인터페이스와 SO 종류는 없다(3절, 4절, 5-5절). v0.45에서 메인 화면과 저장을 넣었다. 새 네임스페이스 `Dosirak.Save`, 새 SO 종류 `SaveCatalog`, `IMachineInput.Docked`를 더했다(2절, 3절, 4절, 7-3절). v0.44에서 플레이 피드백을 반영했다. 개발자 패널의 하루 스킵(`DaySkip`)과 `StoryLine.sound`, `InfoSheet.Count`, `FryerOil.PowerSpot`을 더했고, 가구를 옮기면 자기 선반에 놓인 것도 함께 간다. 새 인터페이스와 SO 종류는 없다(3절, 4절, 5-5절, 5-8절). v0.43에서 튀김기 화재(`FryerFire`)와 소화기(`Extinguisher`), 단체 도시락 박스(`GroupBox`), 스토리 배달날 안내(`StoryDayGuide`)를 더했다. `ShopItemData.needsStory`와 `WellKind.unlockItem`이 늘었고 새 인터페이스와 SO 종류는 없다(3절, 5-4절, 5-5절). v0.42에서 행인이 손님이 되게 하고(`StreetWalkers`), 배달 기사가 스쿠터를 타고 오게 했다(`RiderTrip`, `RiderRoad`, `RiderScooter`, `StreetPath`). 재료 팩 쌓기를 `StackTop`에 더하고 수저 세트를 지웠다. 새 인터페이스와 SO 종류는 없다(5-5절). v0.41에서 스토리 단체의 배달을 3D로 바꿨다(`DeliveryVan`, `VanCargo`, `StoryTrip`, `StoryVenue`). 새 인터페이스와 SO 종류는 없다(5-5절). v0.40에서 고칠 수 있는 간판(`ShopSign`, `SignEditor`)과 튜토리얼 0단계(`TutorialSign`)를 더했다. 새 인터페이스와 SO 종류는 없다(5-8절). v0.39에서 유선 전화기와 일반 단체 주문(`GroupPhone`), 통화 화면(`CallScreen`)을 더했다(5-5절 끝). 새 인터페이스와 SO 종류는 없다. v0.38에서 튜토리얼을 9단계로 줄였다(아래 v0.37까지의 번호는 줄이기 전 번호다). 튀김 보온을 3단계에 합치고(`TutorialWarm`이 `TutorialFry`를 앞부분으로 쓴다), 9단계에 냉장고 넣기를 더했다(`Spoilage.FindChilledOutside`). 새 인터페이스와 SO 종류는 없다(5-8절). v0.37에서 튜토리얼 10단계(마감과 퇴근, `TutorialClose`)를 넣어 튜토리얼을 끝맺었다. `Settlement.SkipWarning`과 `LeaveNow`, 메뉴가 열리는 레벨(`MenuData.UnlockLevel`, `CustomerSpawner.MenuLevel`)을 더했다. 새 인터페이스와 SO 종류는 없다(5-8절). v0.36에서 튜토리얼 9단계(배달 주문, `TutorialDeliver`)를 넣었다. `PosTerminal.Patient`와 `Reprint`를 더했다. 새 인터페이스와 SO 종류는 없다(5-8절). v0.35에서 튜토리얼 6단계(가게 열기, `TutorialOpen`), 7단계(치킨마요 만들기, `TutorialBowl`), 8단계(포장해서 건네기, `TutorialPack`)를 넣었다. `CustomerSpawner.SetOnlyGuest`, `SpawnOnlyGuest`, `PlanRest`, `OrderCustomer.Patient`와 `ArriveNow`를 더했다. 새 인터페이스와 SO 종류는 없다(5-8절). v0.34에서 튜토리얼 5단계(밥하기, `TutorialRice`)와 쌀 포대 상품(`SI_RiceSack`)을 넣었다. 택배 상자 없이 물건째 쌓여 오는 상품(`ShopItemData.ComesBare`), 밥솥의 `IInteractable`(E로 밥 짓기)과 표시등, `Item.KeepHot`, `StackTop.HoldOffset`을 더했다. 새 인터페이스와 SO 종류는 없다(5-8절). v0.33에서 개발자 패널에 튜토리얼 단계 스킵을 넣었다. `TutorialTask.Complete()`, `TutorialGuide.SkipThrough`, `ShopWindow.BuyNow`, `DeliveryZone.ArriveNow`를 더했다. 새 인터페이스와 SO 종류는 없다(5-8절). v0.32에서 튜토리얼 4단계(튀김 보온하기)를 넣었다. `Dosirak.Tutorial`에 단계 공통 추상 클래스 `TutorialTask`, 4단계 `TutorialWarm`, 물건 위 알림 `TutorialNotice`를 두고, `DeliveryBox.Item`을 열었다. 새 인터페이스와 SO 종류는 없다(5-8절). v0.31에서 튜토리얼 3단계(치킨 튀기기)를 넣었다. `Dosirak.Tutorial`에 튀김 진행을 살피는 `TutorialFry`를 두었다. 새 인터페이스와 SO 종류는 없다(5-8절). v0.30에서 튜토리얼 2단계(택배 옮기기)를 넣었다. `Dosirak.Tutorial`에 벽을 뚫고 보이는 외곽선(`TutorialOutline`)을 두고, `DeliveryZone`에 `Delivered` 이벤트와 `PendingBoxes`를 더했다. 새 인터페이스와 SO 종류는 없다(5-8절). v0.29에서 튜토리얼 1단계(재료 구매)를 넣었다. 새 네임스페이스 `Dosirak.Tutorial`에 진행과 건너뛰기(`TutorialGuide`), 패널 하나를 그리고 페이드하는 `TutorialPanelView`, 화면 맨 앞에 그리는 안내 화살표(`TutorialMarker`), 강조 테두리 깜빡임(`UiPulse`)을 두고, `ShopWindow.Purchased` 이벤트와 `ShopWindow`, `PcDesktop`의 강조(`SetHighlights`)를 더했다. 식용유 통 상품(`SI_OilCan`)과 상자(`P_DeliveryBox_OilCan`)를 더했다. 새 인터페이스와 SO 종류는 없다(5-8절). v0.28. v0.28에서 보울 뚜껑(`P_Pack_BowlLid`, `TrayNest`로 겹침)과 마요 소스(`ID_SaucePair`, 마요 소스 팩 `P_Pack_SauceBag`)를 넣고, `RiceBowl`이 담긴 재료가 메뉴(`MenuData.steps`)와 같을 때만 뚜껑을 받아 그 메뉴(`RiceBowl.Menu`)가 되게 했다. `MenuData.sauce`(뚜껑 위 소스)를 더했다. 새 인터페이스와 SO 종류는 없다. v0.27에서 일회용 보울(`RiceBowl`)과 밥 주걱(`RicePaddle`, 둘 다 `Dosirak.Cooking`)을 넣었다. `TrayNest`가 보울 더미도 맡고, `CardboardBox`가 겹친 더미를 칸마다 나눠 눕혀 담으며(`nestPerSlot`), `ShopItemData.piecesPerUnit`(하나를 사면 오는 개수)와 `RicePot.startCookedGrams`(밥이 된 채로 시작)를 넣었다. 새 인터페이스와 SO 종류는 없다. v0.26에서 빈 공용 트레이를 안에 겹쳐 쌓는 `TrayNest`(`Dosirak.Cooking`)와, PC 구매 창의 상품 카드, 앱마다 따로인 장바구니, 한 번에 사서 함께 오는 택배를 넣었다. `ShopCategory`에 조리 기구(`Cooking`, 예전 `Equipment`)와 수납(`Storage`)을 두었다. 새 인터페이스와 SO 종류는 없다. v0.25에서 재료 작업대를 없애고, 건설 모드에서 작업대 상판에 트레이 홈을 파고 메우는 `TrayWellTop`과 구멍 뚫린 판 메시를 만드는 `PolygonMesh`(둘 다 `Dosirak.Placement`)를 넣었다. `TraySlot`은 판 홈 프리팹이 쓴다. 새 인터페이스와 SO 종류는 없다. v0.24에서 재료 작업대 홈(`TraySlot`, 기존 `IMachineInput`)과 `PieceContainer.kindLayouts`(종류별 담는 개수와 층 배치), PC에서 나오는 동안 조작만 멈추는 `PlayerController.Frozen`을 넣었다. 새 인터페이스와 SO 종류는 없다. v0.23에서 튀김기 배유 밸브 아래 식용유 통 칸(`OilCanSlot`, 기존 `IMachineInput`)을 넣었다. 빈 통이 있어야 밸브가 열리고, 다 빠지면 기름이 그 통에 담겨 폐식용유 통(`ID_OilCanUsed`, 쓰레기)이 되며 밸브는 저절로 닫힌다. 택배 상자 날개가 넷이 되어 긴 날개 다음에 짧은 날개가 열린다. 공용 밧드를 공용 트레이로 이름을 바꿨다. 새 인터페이스와 SO 종류는 없다. 오른쪽 음식 상태 패널과 아래 안내 글줄을 조준점 오른쪽의 설명 패널(`InfoPanel`)로 합쳤다. 대상은 새 인터페이스 `IInfoSource`로 자기 설명(`InfoSheet`)을 채우고, 조작 안내는 `PlayerInteractor.Hints`(`ActionHint`)로 받는다. `IContentsLabel`은 `IInfoSource`로 대신해 지웠다. `ItemData.needsFridge`(눈송이 표시)를 넣었다. v0.22에서 건설 모드(B)를 넣었다. `PlayerInteractor.InteriorMode` 동안은 요리 조작 대신 왼쪽 클릭으로 들고 놓으며, `Movable.interiorOnly`(가구와 큰 기구)는 모드에서만 옮긴다. 조준한 기구는 `MoveHighlight`가 외곽선을 그리고, 화면 위 띠는 `InteriorModeBand`가 그린다. 그리드는 `FixtureCarrier.GridAllowed`일 때만 쓴다. 통째로 든 용기를 쓰레기통에 왼쪽 클릭하면 전부 버리고, 빈 바구니는 왼쪽 클릭으로도 튀김기 칸에 건다. 새 인터페이스와 SO 종류는 없다. PC 바탕화면(`PcDesktop`)은 모니터 위 월드 캔버스에 늘 켜져 있고, E로 화면 쪽으로 확대하면 마우스로 쓸 수 있다. 앱 둘(재료 주문, 상점)에서 산다. 통째로 든 것 중 택배 상자만 왼쪽 클릭으로도 내려놓는다(`Movable.placeWithHand`). v0.20에서 택배 상자를 코드로 만드는 `BoxModel`(크라프트 골판지, 위 이음매 테이프, 취급주의 인쇄)로 바꾸고, 상자 면의 아이콘을 빼고 새 인터페이스 `IContentsLabel`로 내용물을 오른쪽 패널에 보인다. 팩 상자 날개는 이즈인으로 열린다. v0.19에서 쓰레기와 쓰레기통(`TrashBin`)을 넣었다. 다 빈 팩은 `PieceContainer.emptyResult`로 바뀌고(`Item.ReplaceWith`), 하나만 드는 물건은 `Item.single`로 표시해 `PlayerInteractor`가 `OilCan`을 직접 보지 않는다. 바구니 드는 기울기(`holdPitch`)와 내려놓는 방향(`placeYaw`)을 넣었다. 새 인터페이스와 SO 종류는 없다. v0.18에서 새 인터페이스 `IMachineInput`(기계 투입구)을 넣었다. 치킨 슬라이서는 왼쪽 클릭으로 넣고 오른쪽 클릭으로 다시 꺼내며, 워머 칸 미리보기도 이 인터페이스로 옮겨 `PlayerInteractor`가 `WarmerSlot`을 직접 보지 않는다. 튀김 게이지는 내린 바구니(`FryerSlot.Basket`)도 보이고 개수는 뺐다. v0.17에서 `ItemData.icon`, `CookProfileData.gaugeSeconds`, 바구니 천천히 내리기(`FryerSlot.lowerSeconds`), 워머 칸 미리보기와 왼쪽 클릭 넣기, 튀김 진행 게이지를 넣었다. 새 인터페이스와 SO 종류는 없다. v0.16에서 워머가 트레이를 받아 천천히 데우고, 다 식은 음식이 얼어붙는 `Item.Frozen`과 오른쪽 음식 상태 패널(`FoodStatusPanel`)을 넣었다. 새 인터페이스와 SO 종류는 없다. v0.15에서 트레이의 썬 치킨을 낱개 조각 더미로 보이는 `PiecePile`과, `Item`의 충돌 상자 고정(`keepBox`)과 드는 자세(`holdOffset`, `holdYaw`)를 넣었다. 새 인터페이스와 SO 종류는 없다. v0.14에서 튀김기 기름(`FryerOil`, `FryerValve`)과 식용유 통(`OilCan`)을 넣었다. 새 인터페이스와 SO 종류는 없다. v0.13에서 치킨 슬라이서 기계(`ChickenSlicer`)와 공용 트레이를 넣었다. v0.12에서 `PieceContainer`에 흩어 담기(`scatter`, `scatterHeight`, `randomYaw`, `tilt`)와 용기 안 크기(`pieceScale`)를 넣었다. v0.11에서 튀김류 공통 구조(`ItemData` 메시 변형, `CookProfileData` 단계별 머티리얼)를 넣었다.
> 새 인터페이스나 SO 종류를 추가할 때는 이 문서를 먼저 고치고 사용자에게 알린다.

---

## 1. 원칙

- 지금 필요한 추상화만 만든다. 치킨마요 한 그릇에 필요 없는 구조는 넣지 않는다.
- 데이터(SO)와 동작(MonoBehaviour)을 나눈다. 새 재료와 새 메뉴는 코드 수정 없이 SO 추가로 늘어나는 것이 목표다.
- 수치는 SO나 인스펙터 값으로 뺀다.
- 입력은 Input System 액션으로만 받는다. 한 액션에는 한 종류의 행동만 맡긴다.
- 싱글톤과 정적(static) 상태를 쓰지 않는다. 다른 오브젝트가 필요하면 인스펙터 참조로 연결한다. 정적 메서드는 상태가 없으면 써도 된다.
  - 이유. 플레이 진입 시 도메인 리로드를 꺼 두었다(아래 9절). 이 설정에서는 정적 필드가 플레이를 껐다 켜도 초기화되지 않아 이전 플레이의 값이 남는다.

---

## 2. 네임스페이스와 폴더

| 네임스페이스 | 폴더 | 내용 |
|---|---|---|
| `Dosirak.Interaction` | `Assets/01. Scripts/Interaction/` | 상호작용 인터페이스 |
| `Dosirak.Data` | `Assets/01. Scripts/Data/` | SO 정의 클래스 |
| `Dosirak.Cooking` | `Assets/01. Scripts/Cooking/` | 물건(Item), 기구(튀김기, 슬라이서, 디스펜서), 용기(보울, 봉투) |
| `Dosirak.Orders` | `Assets/01. Scripts/Orders/` | 손님, 만족도 평가 |
| `Dosirak.Player` | `Assets/01. Scripts/Player/` | 1인칭 이동(걷기, 달리기, 점프, 앉기), 시선 레이캐스트, 손에 들기, 내려놓기 미리보기, 기구 옮기기와 바닥, 벽 그리드 표시, 조준점과 안내 문구 HUD |
| `Dosirak.Placement` | `Assets/01. Scripts/Placement/` | 물건을 놓는 면, 옮길 수 있는 기구 표시 |
| `Dosirak.Shop` | `Assets/01. Scripts/Shop/` | 돈, PC 구매 창, 택배 존과 택배 상자 |
| `Dosirak.Street` | `Assets/01. Scripts/Street/` | 가게 앞 거리에 지나가는 차 |
| `Dosirak.Sutda` | `Assets/01. Scripts/Sutda/` | 화투방의 섯다. 족보, 화투장, 지폐, 판 진행, 책자, 텔레비전 (5-9절) |
| `Dosirak.Dishes` | `Assets/01. Scripts/Dishes/` | 설거지 알바. 폐주방 드나들기, 접시 닦기, 방의 으스스한 연출 (5-9절) |
| `Dosirak.Tutorial` | `Assets/01. Scripts/Tutorial/` | 튜토리얼 진행, 튜토리얼 패널, 안내 화살표 (5-8절) |
| `Dosirak.Audio` | `Assets/01. Scripts/Audio/` | 이어지는 소리(`SoundLoop`), 음량 설정(`VolumeSettings`), 화면 클릭 소리(`ClickSound`) (7-2절) |
| `Dosirak.Save` | `Assets/01. Scripts/Save/` | 메인 화면, 저장 칸, 저장과 이어하기 (7-3절) |
| `Dosirak.Texts` | `Assets/01. Scripts/Texts/` | 문자열 표 조회 도우미 (7-1절) |
| `Dosirak.PoC` | `Assets/01. Scripts/PoC/` | PoC 전용 임시 코드 (IMGUI HUD) |
| `Dosirak.EditorTools` | `Assets/01. Scripts/Editor/` | 데이터, 프리팹, 씬 생성 메뉴 |

- SO 에셋은 `Assets/02. Data/` 아래에 둔다. PoC 데이터는 `Assets/02. Data/PoC/`.
- 입력 액션 에셋은 `Assets/02. Data/Input/PlayerControls.inputactions`.

---

## 3. 인터페이스

| 이름 | 역할 | 구현 |
|---|---|---|
| `IPieceSource` | 왼쪽 클릭으로 1개를 꺼내 준다. 다음에 나올 종류(`NextKind`)를 알려 주고, 도구가 필요하면 도구를 확인한다. 꺼낸 것을 다시 받는 것(`CanReturn`, `Return`)도 맡는다 | `PieceContainer`, `PieceDispenser`(지단 통, 뚜껑 더미, 보울 더미, 봉투 더미, 밥솥 등), `Slicer`(완료된 것), `TakeoutBag`(봉투 안의 것), `BagStack`(접힌 비닐봉투 더미) |
| `IHoldInteractable` | `IInteractable` 가운데 실수로 누르면 곤란해 E를 길게 눌러야 하는 것. 조준점 둘레에 게이지가 찬다. 더 가진 멤버는 없다 | `ShopVan`(퇴근), `JobDoor`(설거지 알바 그만두기) |
| `IItemReceiver` | 손에 든 물건이나 낱개를 받을 수 있는지 판정하고 받는다 | `PieceContainer`, `FryerSlot`, `WarmerSlot`, `CardboardBox`(팩), `Slicer`, `ChickenSlicer`(트레이, 치킨), `BowlContainer`, `RiceBowl`(썬 치킨, 계란지단), `BagContainer`, `TakeoutBag`(완성 음식, 배달 영수증), `Customer`, `TrashBin`(조리 도구를 뺀 모든 물건) |
| `IMachineInput` | `IItemReceiver`를 넓힌 기계 투입구. 손에 든 것을 왼쪽 클릭으로 넣고(낱개와 통째로 든 용기 모두), 넣은 것을 오른쪽 클릭으로 다시 꺼낸다(`CanUnload`, `Unload`). 넣기 전 미리보기 자리(`TryGetPreviewPose`)와 지금 끼워져 있는 물건(`Docked`, 저장할 때 읽는다)을 알려 준다 | `ChickenSlicer`(치킨 꺼내기, 트레이 미리보기), `WarmerSlot`(미리보기, 트레이는 직접 집으므로 꺼내기 없음), `OilCanSlot`(빈 식용유 통 미리보기, 통은 직접 집으므로 꺼내기 없음), `TraySlot`(작업대에 판 트레이 홈, 공용 트레이 미리보기, 트레이는 직접 집으므로 꺼내기 없음), `RiceCooker`와 `SinkBasin`(내솥 미리보기, 내솥은 직접 집으므로 꺼내기 없음), `StoveBurner`(양수 팬 미리보기, 팬은 직접 집으므로 꺼내기 없음) |
| `IInfoSource` | 조준하면 설명 패널(`InfoPanel`)에 보일 내용을 `Describe(InfoSheet)`로 채운다. 이름, 눈송이, 내용물 줄, 메모, 게이지, 체온계 중 필요한 것만 넣는다. `CoversHeldItems`가 참이면 자기 아래에 든 물건을 조준해도 자기가 설명한다 | `Item`(이름, 담긴 것, 온도, 익힘), `FryerSlot`(튀김기 바구니, 튀김 정도 게이지. `CoversHeldItems`), `CardboardBox`, `DeliveryBox`, `ChickenSlicer`, `WarmerSlot`과 `TraySlot`(빈 칸), `FryerOil`(튀김기, 기름), `RiceCooker`(밥솥, 짓는 중 진행률, 다 지으면 보온 중, 그 전에는 안의 내솥 상태), `GasStove`(이름, 화재), `StoveBurner`와 `BurnerLever`(불 상태), `NameLabel`(이름만) |
| `IInteractable` | E 키로 기구를 조작한다. 프롬프트 문구(`UseLabel`)를 가진다. 문구가 비어 있으면 지금은 조작할 수 없다 | `FryerSlot`(바구니 내리기와 올리기), `FryerOil`(튀김기 전원 켜기와 끄기), `FryerValve`와 `OilCanSlot`(배유 밸브 열기. 닫기는 저절로), `ChickenSlicer`(슬라이서 켜기), `CardboardBox`(상자 열기와 닫기), `FridgeDoor`(냉장고 문 열기와 닫기, 왼쪽 클릭으로도), `ShopTerminal`(구매 창 열기), `OrderMonitor`(주문 내역 화면 앞으로 다가가기, 왼쪽 클릭으로도), `PosButton`(포스기 화면의 수락, 거절 버튼, 왼쪽 클릭으로도), `GroupPhone`(울리는 전화 받기, 왼쪽 클릭으로도), `DeliveryBox`(상자 풀기), `SinkBasin`(물 받기), `BurnerLever`(화구 불 켜기와 끄기, 왼쪽 클릭으로도), `FryPan`(화구 위의 고기 뒤집기, 왼쪽 클릭으로도) |

- v0.4에서 `IGrabbable`을 지웠다. 손 동작이 왼쪽 클릭 기본으로 바뀌면서, 놓여 있는 물건을 드는 일은 `Item`을 직접 보고 처리하면 충분해졌다. 보울 더미, 봉투 더미도 왼쪽 클릭으로 1개씩 꺼내므로 `PieceDispenser`가 맡는다. 예전 `Dispenser`도 지웠다.
- 새 물건을 만들고 낱개를 채우는 일은 상태가 없는 정적 도우미 `ItemFactory.Create`가 맡는다 (`PieceDispenser`, 택배로 온 `CardboardBox`가 쓴다). 씬에 처음부터 있는 것은 코드로 만들지 않고 씬에 미리 놓는다. `CardboardBox.startBags`(미리 넣은 팩)가 있으면 `startCount`만큼 새로 만들지 않고, `PieceContainer.startPieces`(미리 넣은 낱개)는 `Start`에서 그대로 받는다.
- "밥은 반찬 칸에 들어가지 않는다" 같은 규칙은 `IItemReceiver.CanReceive`에서 처리한다.

---

## 4. SO 데이터

| 이름 | 담는 값 |
|---|---|
| `ItemData` | 이름, 메시, 메시 변형 목록(`meshVariants`), 크기, 색, 머티리얼 목록(`materials`), 온도 사용 여부, 조리 직후 뜨거운지, 온도 유지 시간과 식는 속도, 조리 프로필, 슬라이스 결과, 1팩 개수(`perBag`), 설명 패널 아이콘(`icon`), 냉장 보관 표시(`needsFridge`, 패널 눈송이. 물건이 지금 냉장 재료인지는 `Item.KeepsInFridge`가 정한다. 조리 프로필이 있으면 익히기 전만, 썬 치킨처럼 없으면 늘 그렇다) |
| `CookProfileData` | 적당함 시작 시간, 탐 시작 시간, 익힘 단계별 머티리얼 3개(덜 익음, 잘 익음, 탐), 머티리얼이 없을 때 쓰는 단계별 색 3개, 단계가 바뀔 때 섞는 시간(`blendSeconds`), 튀김 진행 게이지가 가득 차는 시간(`gaugeSeconds`) |
| `MenuData` | 메뉴 이름, 담는 순서, 포장 구성(물건과 개수), 뚜껑 위에 얹는 소스(`sauce`, 없으면 소스 없는 메뉴), 주문 패널 아이콘(`icon`), 판매 가격(`price`, 원) |
| `SaveCatalog` | 저장 파일에 적는 이름(에셋 GUID)과 에셋을 잇는 목록. 물건 종류마다 다시 만들 프리팹도 둔다. 에셋은 하나(`Assets/02. Data/SaveCatalog.asset`)이고 저절로 채워진다(7-3절) |
| `StoryOrderData` | 스토리 단체 주문 하나. 전화가 오는 날(`callDay`)과 레벨(`callLevel`), 통화 화면의 사진(`portrait`)과 이름표(`speakerKey`), 메뉴와 개수, 배달할 곳(문자열 키), 대사 세 묶음(전화, 성공, 실패. 줄마다 `StoryLine`으로 말하는 사람과 문자열 키, 도착 연출의 동작과 카메라 번호), 경험치, 실패 벌점, 보상 장식(`reward`) |
| `BusinessDayData` | 영업 시계 수치. 문 여는 시각과 닫는 시각(시), 그 사이를 흐르는 현실 시간(초), 다음 날로 넘어갈 때 화면이 어두워지고 밝아지는 시간(초) |
| `SoundData` | 효과음 하나. 클립 목록, 크기, 높낮이 범위, 늦게 트는 시간(`delay`), 믹서 그룹, 들리는 거리(가까운 쪽과 먼 쪽). 재생할 때마다 클립과 높낮이를 무작위로 고른다 (7-2절) |
| `CustomerFlowData` | 손님 루프의 모든 수치. 하루 주문 계획(하루 주문 건수 `dailyOrders` 10~12, 2일차 고정 건수 `secondDayOrders` 8, 2일차 음식 개수 상한 `secondDayFoods` 20(단체 최대 개수 `groupCount.y`를 뺀 만큼을 넘지 않게 `TrimFoods`가 메뉴가 많은 건부터 줄인다), 건당 메뉴 개수 확률 `menuCountWeights` 66/24/10, 배달 비율 `deliveryShare` 0.3, 방문 손님 최소 간격 비율 `walkInGapShare` 0.3(방문 손님 평균 간격의 비율, `WalkInGapMinutes`로 계산해 `CustomerSpawner`가 앞 손님이 들어온 시각부터 그만큼 기다린 뒤 다음 손님을 들인다), 마지막 주문 시각 `lastOrderHour` 20.5시, 문을 연 뒤 첫 방문 손님이 오는 최대 시간 `firstGuestWithinMinutes` 40분, 칸 가운데가 양 끝보다 잦은 배수 `slotPeak` 2와 몰리는 폭 `slotSpread` 0.35), 손님 프리팹 목록, 메뉴 후보와 뽑힐 가중치, 기다리는 시간(기본 + 메뉴 하나당), 걷는 속도, 걷기 클립을 1배로 재생할 때 나아가는 속도(`walkClipSpeed`), 도는 속도, 나갈 때 뒤도는 속도(`turnAwaySpeed`)와 돌면서 걷기 시작할 비율(`walkStartTurnRatio`), 도착으로 보는 거리, 감속 거리와 가장 느린 걸음 비율, 곡선이 휘는 정도(`approachDepth`), 떠날 때 나가는 쪽으로 비키는 거리(`leaveSideStep`), 손님 충돌 캡슐 크기, 머리 위 패널 높이, 배달 주문 수치(수락 시간 40초, 방문 손님 시간 대비 배달 시간 비율 `riderTimeShare` 0.9와 그중 배차 비율 `dispatchShare` 0.8, 기사 모습) |

- 뼈대의 `IngredientData`는 `ItemData`로 바꿨다. 뚜껑, 용기도 같은 구조로 다루기 때문이다.
- 팩, 튀김 바구니, 워머 트레이, 주걱도 `ItemData`를 가진 `Item`이다. 낱개를 담는 기능은 `PieceContainer` 컴포넌트가 맡는다.
- 튀김류는 모두 같은 구조를 쓴다. 튀김 종류마다 `ItemData` 하나와 `CookProfileData` 하나(`CP_Karaage`, 나중에 `CP_Donkatsu`, `CP_Shrimp` 등)를 만든다. 모델은 `meshVariants`에, 익힘 단계별 머티리얼은 프로필에 넣는다. 코드는 바꾸지 않는다.
- `meshVariants`가 비어 있지 않으면 물건을 만들 때마다(팩에서 꺼낼 때 포함) 그중 하나를 무작위로 고른다. 비어 있으면 `mesh`를 쓴다. 튀김이 아닌 물건도 쓸 수 있다.
- 모델을 실제 크기(m)로 만든 물건은 `scale`을 (1, 1, 1)로 둔다.
- `materials`가 비어 있지 않으면 프리팹 머티리얼 대신 그 머티리얼들을 서브메시 순서대로 쓰고 `color`는 쓰지 않는다. 인쇄 면과 투명 창이 함께 있는 가라아게 팩처럼 머티리얼이 둘 이상인 모델에 쓴다.
- 튀김 바구니와 워머 트레이의 최대량은 담긴 재료의 `perBag`이다. 그래서 어떤 튀김이든 "최대 1팩"이 데이터로 맞춰진다.
- 메뉴에 재료가 몇 개 들어가는지는 지금 `MenuData.steps`에 같은 재료를 여러 번 넣어 표현한다. 개수가 2개 이상인 메뉴를 만들 때 개수 필드로 바꾼다.
- 냉장 보관 여부, 사각 도시락 칸 종류는 해당 기능을 만들 때 추가한다.

---

## 5. 런타임 상태

- `Item`이 익힘 시간(`CookSeconds`)과 온도(`Temperature`, 0~1)를 가진다.
- 슬라이스처럼 종류가 바뀌어도(`ChangeData`) 익힘과 온도는 유지된다. 조리 프로필도 새 종류에 프로필이 없으면 그대로 남아, 썬 치킨도 같은 익힘 머티리얼을 쓴다.
- 프로필이 있는 물건의 `materials`가 2개 이상이면, 익힘 머티리얼은 첫 서브메시(튀김옷)에만 쓰고 나머지 서브메시는 `materials`를 그대로 쓴다. 썬 치킨은 튀김옷이 익힘 색을 따르고 속살 단면은 늘 같은 머티리얼이다.
- 익힘 색은 단계 안에서는 그대로이고, 단계가 바뀌는 순간 `blendSeconds`(0.3초) 동안 이전 단계 머티리얼에서 새 단계 머티리얼로 섞어 바뀐다. 서서히 바뀌면 겉모습으로 익은 때를 알 수 없기 때문이다. 섞는 동안만 머티리얼 인스턴스를 쓰고, 끝나면 공유 머티리얼로 돌아간다.
- 온도는 조리 직후 1이고, `holdSeconds`(90초) 동안 유지된 뒤 `coolPerSecond`(초당 0.025, 약 40초에 0)씩 떨어진다.
- `Item.KeepWarm`이 켜져 있으면 온도가 떨어지지 않는다. `WarmerSlot`이 용기(메인 씬은 공용 트레이, PoC는 워머 트레이)를 받으면 안의 낱개 전부에 켜고, 매 프레임 `warmPerSecond`(초당 0.05)씩 `Item.Warm`으로 온도를 1까지 올린다.
- 따뜻했던 음식이 식어 온도가 0이 되면 `Item.Frozen`이 켜진다. 날재료는 처음부터 0이어도 얼지 않는다. 얼어붙은 음식은 데워지지도(`Warm`), 익지도(`Cook`) 않는다.
- 얼어붙으면 `Item`이 지금 머티리얼을 인스턴스로 복사해 `_BaseColor`를 `frostTint`로 `frostAmount`만큼 섞고, 매끈함(`frostSmoothness`)과 서리빛 발광(`frostGlow`)을 준다. 모델 꼭짓점 중 `iceCount`(22)곳에 얼음 조각 메시(`SM_Food_IceShard`, 약 4.7mm)를 `iceScale`(2.2~3.5배) 크기로 바깥 방향으로 붙인다. 조각마다 `blueIceShare`(0.35) 확률로 푸른 얼음(`M_Food_IceBlue`)을 쓰고 나머지는 `M_Food_Ice`다. 꼭짓점을 읽으므로 음식 FBX는 Read/Write를 켠다. 값은 낱개 프리팹(`P_Item`)의 인스펙터에 있다.
- `PiecePile`은 매 프레임 조각의 머티리얼을 물건 머티리얼과 맞춰, 트레이에 담긴 채 얼어붙은 썬 치킨도 서리빛으로 바뀐다. 조각에는 얼음 조각을 붙이지 않는다.
- 얼어붙은 음식은 `rejectFrozen`이 켜진 용기(튀김 바구니)와 워머 칸에 든 용기가 받지 않는다. `FryerSlot`은 얼어붙은 것이 든 바구니를 내리지 않는다. `ChickenSlicer`와 `Slicer`는 얼어붙은 치킨을 받지 않는다. `WarmerSlot`은 얼어붙은 것이나 잘 익지 않은 것이 하나라도 든 용기를 받지 않는다(`PieceContainer.HasFrozen`, `AllGood`).
- `FryerSlot`은 바구니를 `lowerSeconds`(0.8초)에 걸쳐 내린다. 내린 정도를 일정하게 옮기고 깊이는 그 제곱이라 내릴 때는 천천히 출발한다(Ease In). 끝까지 내려간 뒤부터 익힌다.
- 트레이를 들고 워머 칸을 보면 `PlayerInteractor`가 `IMachineInput.TryGetPreviewPose`가 준 칸 자리에 내려놓기 미리보기를 띄우고, 왼쪽 클릭(넣기)과 오른쪽 클릭(통째로 넣기) 모두 칸에 넣는다. 식용유 통은 오른쪽 클릭으로도 들고 내려놓는다.
- 워머 칸은 비어 있을 때만 칸 상자(`emptyHitBox`)로 시선을 받고, 트레이가 들어오면 그 상자를 꺼서 트레이를 직접 집게 한다. 워머 몸통은 아래 받침과 위 덮개 상자만 둔다.
- `PieceContainer`는 낱개를 `columns`열 격자로 깐다. 좌우 간격은 `spacing`, 앞뒤 간격은 `rowSpacing`(0이면 `spacing`)이다. `perLayer`가 0보다 크면 한 층에 그 개수씩 깔고 `layerHeight`씩 위로 쌓는다. 가라아게 팩은 `hidePieces`를 끄고 한 층에 10개씩 고루 펴 담아, 투명 창으로 남은 개수가 보인다. `kindLayouts`(`KindLayout`)에 종류별로 담는 개수(`capacity`), 한 층 개수(`perLayer`), 층 높이(`layerHeight`)를 따로 줄 수 있다. 0인 값은 용기 값을 쓴다. 공용 트레이는 계란지단을 20개(1팩), 한 층 4개, 층 높이 0.006으로 담는다(고루 펴 담기에서는 칸마다 0.0015씩 올라 20개를 담아도 테두리 아래다). 치킨 가라아게, 반달 돈까스, 함박 스테이크, 썬 치킨도 20개다. 양식소스는 30개(1팩)이고 `pour`로 담는다. 튀김 바구니는 튀김 3종의 `pour`를 켜고 `capacity`를 0으로 두어, `perBag`(20개)까지 쏟아 담은 모양으로 쌓는다. `KindLayout.grid`가 켜진 종류는 흩트리기와 고루 펴 담기를 쓰지 않고 종류별 `columns`, `spacing`(x 좌우, y 앞뒤) 격자에 반듯이 쌓는다. 공용 트레이의 마요 소스는 30개, 2열, 간격 (0.13, 0.096), 한 층 4개, 층 높이 0.0056이다. `showCapacity`가 켜진 용기(공용 트레이, 튀김 바구니)는 내용물 줄 개수를 "7/10"처럼 그 종류의 최대량(`CapacityFor`)과 함께 보인다. 팩은 꺼져 있어 "x10"이다. `startCookSeconds`가 0보다 크면 `startPieces`를 그만큼 튀긴(`Item.Cook`) 채로 담는다. 메인 씬 워머 맨 아래 칸의 가라아게 트레이가 22초로, 2층 칸의 돈까스 트레이("워머 트레이 (돈까스)")가 31초로 쓴다. `alignOnTake`가 켜진 용기(마요 소스 팩, 양식소스 팩)는 `TakeOne`에서 꺼낸 낱개를 용기와 같은 회전으로 바로 세운다. 그래서 `Item.PickedYaw`가 팩 방향이 되어 실루엣과 내려놓는 방향도 팩 방향(+R)이다.
- **트레이 담기 규칙.** 공용 트레이에 담는 재료는 모두 트레이 바닥 전체에 고루 퍼뜨려 담는다. 가운데에 격자로 정갈하게 쌓지 않는다. 앞으로 트레이에 담는 재료를 새로 넣을 때도 이 규칙을 따른다. 썬 치킨처럼 낱개 조각 더미로 보이는 종류는 `PiecePile`이 맡고, 그 밖의 재료(계란지단 등)는 `PieceContainer`의 고루 펴 담기가 맡는다. 튀김(가라아게, 돈까스, 함박)과 계란지단은 종류별 `KindLayout.pour`를 켜서 쏟아 담기(`LayoutPour`)로 담는다. 낱개마다 방향을 무작위로 돌리고, `pourCandidates`(16)개 후보 자리 중 앞서 놓인 낱개 위로 가장 낮게 얹히는 곳(같으면 다른 낱개와 가장 먼 곳)을 골라 바닥부터 고르게 채운다. 얹히는 높이는 겹친 낱개 가운데에 가까울수록 그 윗면에서 두께의 `pourNest`(0.4)만큼 파묻힌 높이, 가장자리일수록 그 밑면 쪽이다. 높이는 모델 기준점이 아니라 메시 가운데에서 잰다. 아래 낱개가 만든 좌우, 앞뒤 경사를 따라 `pourTilt`(22도)까지 기울이고 `tilt`만큼 더 흔든다. 칸 번호와 용기 시드로만 정해져 맨 위를 꺼내도 남은 것은 제자리다. 물리는 쓰지 않는다.
- 고루 펴 담기(`spreadArea`, 0이 아니면 켜짐)는 격자 대신 칸 번호마다 2차원 저불일치 수열(R2)로 넓이 안의 자리를 준다. 뒤 칸이 앞 칸들의 빈틈을 차례로 메워 개수와 상관없이 고루 퍼지고, 칸 번호로만 정해져 꺼내도 남은 것이 제자리에 있다. 수열의 시작점은 용기의 씨앗으로 정해 트레이마다 모양이 다르다. 높이는 한 층 개수(`perLayer`)마다 `layerHeight`만큼 칸마다 조금씩 오른다. 아래 흩어 담기(위치, 방향, 기울기)도 함께 적용된다. `spreadArea`는 용기 벽 안쪽 바닥 크기이고, 낱개는 돌린 모양의 윤곽(메시 정점을 그 방향으로 돌린 범위, `Footprint`. 정점 목록은 메시마다 한 번 읽어 두고, 읽을 수 없는 메시는 경계 상자 꼭짓점으로 잰다) 전체가 이 넓이 안에 들어오는 범위에서만 자리를 받는다. 흩트린 위치도 그 범위 안으로 되돌린다. 그래서 낱개끼리는 겹쳐도 벽 밖으로는 튀어나오지 않는다. 공용 트레이(`P_Tool_GNPan`)는 바닥 높이 안쪽 벽 기준 0.29 x 0.19m다.
- 흩어 담기 값이 있으면 칸마다 위치(`scatter`, `scatterHeight`), 방향(`randomYaw`), 기울기(`tilt`)를 무작위로 흐트러뜨려 정갈한 격자로 보이지 않게 한다. 무작위 값은 용기마다 정한 씨앗과 칸 번호로 정해서, 낱개를 꺼내도 남은 것이 흔들리지 않는다.
- `pieceScale`은 용기 안에 있는 동안만 낱개 크기에 곱한다. 꺼내면 원래 크기로 돌아온다. 가라아게 팩은 0.8이다.
- 공용 트레이 상품(`SI_GNPan`, 상자당 5개까지)은 `CardboardBox.Start`가 `bagPrefab`에 `TrayNest`가 있으면 만든 트레이를 첫 트레이에 모두 겹쳐 한 더미로 상자 가운데에 담는다. 상자 패널 개수는 더미의 `Count`를 더한다.
- `CardboardBox.nestPerSlot`이 0보다 크면 겹친 더미를 칸마다 그 개수씩 나눠 담는다. 칸의 더미는 `nestEuler`만큼 돌리고 칸 자리에서 `nestOffset`만큼 옮긴다. 보울 상자(`P_DeliveryBox_Bowl`, 0.27x0.15x0.29)는 한 층 2줄에 20개씩, 보울이 옆으로 누워(`nestEuler` z -90, 보울 위가 상자 +X) 왼쪽 줄 20개, 오른쪽 줄 20개다. 다시 넣는 더미도 같은 방향으로 눕는다. 공용 트레이 상자 `P_DeliveryBox_Tray`는 `P_DeliveryBox_Flat`을 트레이 더미 크기(34.5 x 25 x 19cm)로 줄인 것으로, 칸 1개에 5개 더미 하나를 담는다(`SI_GNPan.bagBox`).
- `TrayNest`는 공용 트레이와 일회용 보울(`P_Pack_Bowl`, `nestHeight` 0.009, `maxCount` 30), 보울 뚜껑(`P_Pack_BowlLid`, `nestHeight` 0.006, `maxCount` 40)이 함께 쓴다. 2개 이상 겹친 더미면 `Item.Describe`가 `TrayNest.StackCount`(더미 전체 개수)를 제목의 이름 오른쪽에 붙여(`stack.title`, "{0} x{1}") "일회용 보울 x30"처럼 보인다. 같은 `ItemData`끼리만 겹친다(보울 더미에 뚜껑을 겹치지 않는다). `maxInHand`(기본 1, 보울, 보울 뚜껑, 사각 도시락 용기와 뚜껑 프리팹은 3)가 1보다 크면 손에 든 것으로 같은 종류 더미를 볼 때 `PlayerInteractor`가 왼쪽 클릭을 `CanTakeOne`(손 더미가 `maxInHand`개 미만)으로 놓인 더미의 `TopNest`를 손 더미에 `Nest`하는 꺼내기로, 오른쪽 클릭을 손 더미 `TopNest`를 놓인 더미에 `Nest`하는 돌려놓기(`hint.returnOne`)로 쓴다. 손이 다 찼을 때 왼쪽 클릭은 아무 일도 하지 않는다. 빈지는 `PieceContainer`가 있으면 담긴 낱개로, 없으면 `RiceBowl.IsEmpty`로 본다. 오른쪽 클릭으로 더미를 통째로 드는 것은 `takeByHand` 용기가 아니어도 더미(`InStack`)면 된다. 상자 안에 누운 더미도 왼쪽 클릭은 맨 위 하나, 오른쪽 클릭은 줄 전체를 들고, 손에서는 바로 선다. 씬에 처음부터 있는 더미(메인 씬 밥솥 옆 작업대의 보울 30개)는 맨 아래 보울의 `startNested`에 나머지를 미리 넣어 두고 `Start`에서 그 순서대로 겹친다. 겹치려면 맨 아래가 부모 없이 놓여야 하므로 씬 루트에 둔다. 상품 `SI_Bowl`은 재료 분류(`Ingredient`, 재료 주문 앱)다.
- `TrayNest`(공용 트레이 루트)는 빈 트레이끼리 겹쳐 쌓는다. 위 트레이는 아래 트레이의 자식으로 `nestHeight`(2.5cm) 위에 `Item.PutInto`(충돌 상자 꺼짐)로 들어간다. 맨 아래 트레이의 충돌 상자를 더미 높이만큼 위로 늘려(`Fit`, 늘린 양 `stretch`만 기억) 더미 전체가 한 물건처럼 시선에 맞고, 켜고 끄기는 다른 물건처럼 `Item`(들기, 놓기, 상자 열고 닫기)이 정한다. 놓는 자리 계산도 늘린 상자로 한다. 위 트레이를 집어 가면 `LateUpdate`가 맨 아래 상자를 다시 줄인다. 겹친 트레이가 든 트레이에는 `PieceContainer`가 낱개를 받거나 돌려받지 않는다. `CanNest`는 든 트레이나 더미와 대상 더미 맨 위가 비었고, 대상 더미 맨 아래가 부모 없이 면에 놓였고, 합쳐 `maxCount`(5)개 이하일 때만 참이다. `PlayerInteractor`에서 들고 있는 빈 트레이나 더미로 `Look.Nest`를 보면 `PlanNest`가 왼쪽 클릭과 오른쪽 클릭 모두 미리보기(`NestPose`)와 함께 겹쳐 넣는다(안내 `hint.nest`). 맨손 왼쪽 클릭은 빈 트레이(더미면 `TopItem`)를 들고, 맨손 오른쪽 클릭은 더미(`InStack`)면 `BottomItem`을 들어 위 트레이가 자식으로 함께 온다. 든 것이 더미(`HasUpper`)면 왼쪽 클릭은 `PlanStackOne`이 맨 위 하나(`TopItem`)만 다룬다. 다른 더미에 하나 겹치기(`CanNestOne`, 든 더미 자신에는 안 된다), 뚜껑을 보울에 덮기, 면에 내려놓기 순이다. 놓는 자리는 더미의 늘린 충돌 상자로 구하지만 바닥이 같으므로 하나를 그 자리에 놓는다. 떼어 낸 위 트레이는 아래 트레이의 `LateUpdate`가 알아채 더미를 줄인다. 오른쪽 클릭은 `PlanNest`(더미면 안내 `hint.nestWhole`)나 `PlanPlaceStack`으로 더미째 겹치거나 내려놓고, 다른 받는 곳에는 넣지 않는다. 두 클릭의 미리보기가 겹치면 왼쪽 클릭(하나) 것을 보인다. 더미를 든 채 기계 투입구(`TraySlot`, `ChickenSlicer`, `WarmerSlot`)를 왼쪽 클릭하면 `PlanStackOne`이 맨 위 하나(`TopItem`)만 끼운다.
- `PiecePile`이 붙은 용기(공용 트레이)는 `kind`(썬 치킨)가 담기면 물건을 숨기고 물건 1개당 `piecesPerItem`(7)개의 낱개 조각 메시를 대신 보인다. 조각 자리는 에디터에서 Unity 물리로 트레이에 7조각씩 10번 떨어뜨려 구워 둔 위치와 회전 목록이고, 더미 모양 `pileCount`(4)개를 이어 붙여 저장했다. 7조각 묶음마다 가운데 조각 메시 5개와 끝 조각 메시 2개를 넣어 구웠다. 빈 트레이에 처음 담길 때 더미 하나를 고르고, 담긴 순서대로 아래 조각부터 채운다. 꺼내면 마지막 물건이 빠지므로 맨 위 7조각이 사라진다. 조각은 물건의 머티리얼(튀김옷 익힘 색, 속살)을 그대로 쓰고 충돌체가 없어, 시선은 트레이에 맞는다.
- `PieceFill`(`Dosirak.Cooking`)이 붙은 용기(반찬 트레이 `P_Tool_SideTray`, 공용 트레이 `P_Tool_GNPan`의 제육볶음)는 목록에 있는 종류(`Handles`)의 낱개를 숨기고 자식 덩어리 하나(`SM_Food_SideTrayFill`, `SM_Food_JeyukTrayFill`)를 남은 양만큼 올리고 내린다. `PieceContainer`가 낱개를 넣고 뺄 때마다 `Show(종류, 개수, 최대량)`을 부른다. 1개면 `emptyHeight`, 가득이면 `fullHeight`로 선형 보간하고, 벽이 아래로 좁아지는 만큼 가로세로를 `bottomScale`까지 줄이며, `flattenBelow`보다 낮으면 위아래로 눌러 덩어리 아래 치마가 바닥 밖으로 나가지 않게 한다. 종류마다 덩어리 머티리얼(`looks`, `M_Food_*Fill`)을 바꾸고, 목록에 없거나 비면 숨긴다.
- `PieceContainer.onlyKinds`(비어 있지 않으면 이 종류만 받기)와 `refuseKinds`(받지 않을 종류)는 담기와 되돌리기 모두에 쓴다. 반찬 트레이는 기본 반찬 4종만 받고, 공용 트레이는 그 4종을 받지 않는다.
- 낱개는 용기(`PieceContainer`) 안에 있는 동안 충돌체가 꺼진다. 시선은 용기에 맞고, 용기가 꺼내기와 넣기를 처리한다.
- 손은 "물건 1개" 또는 "낱개 최대 3개" 중 하나만 든다. 낱개를 들고 왼쪽 클릭을 하면, 바라보는 대상이 그 낱개를 꺼낸 곳일 때만 더 꺼내고, 기계 투입구(`IMachineInput`)면 넣고, 아니면 1개 내려놓는다. 그 밖의 대상에 넣기는 오른쪽 클릭이다. 든 낱개는 `PlayerInteractor.LayoutPieces`가 든 자세의 충돌 상자 크기(`HeldSize`)로 늘어놓는다. 가장 얇은 쪽이 나머지 두 쪽의 `flatRatio`(0.5) 이하면 그 쪽(뒤나 위)으로 크기에 `pieceGap`을 더한 만큼 겹치고 `pieceFanShift`만큼 비낀다. 아니면 폭에 `pieceGap`을 더한 만큼(`pieceSpacing`보다 좁지 않게) 왼쪽으로 늘어놓는다.
- `PieceContainer.takeByHand`가 켜진 용기(가라아게 팩, 튀김 바구니, 트레이)만 오른쪽 클릭으로 통째로 든다. 꺼져 있는 주걱은 왼쪽 클릭으로 든다.
- `ChickenSlicer`는 Main 씬의 치킨 슬라이서 기계다. PoC 씬의 `Slicer`는 그대로 둔다. 써는 동안은 `ChickenSlicer.Locks`가 참이라 `PlayerInteractor`가 받침판의 트레이를 집지 않는다(물을 받는 중인 내솥과 같은 방식).
  - 꺼져 있을 때 치킨(`slicedResult`가 있는 낱개)을 `sliceSecondsByCount` 길이(3개)까지 받아 `slotOffsets` 자리에 차례로 놓는다. 트레이가 없어도 받지만 `PanReady`(맞는 트레이가 있고 자리가 남음)가 아니면 켤 수 없고, 설명 패널에 `slicer.noTray`나 `slicer.trayFull`을 보인다. 튜토리얼 7단계는 이때 빈 트레이 넣기를 먼저 안내한다. `IMachineInput`이라 왼쪽 클릭으로 넣고, 돌기 전에는 맨손 오른쪽 클릭으로 마지막에 넣은 치킨부터 다시 꺼낸다.
  - E(`IInteractable`)는 치킨이 들어 있고 돌지 않을 때만 보인다. 누르면 넣은 개수에 맞는 `sliceSecondsByCount` 시간(1개 1.2초, 2개 2.25초, 3개 3초) 동안 돌고, 다 갈리면 저절로 꺼진다.
  - 아래 받침판에 공용 트레이(`ID_GNPan`)를 하나 받는다. 트레이는 `PieceContainer`(`takeByHand`)를 가진 `Item`이라 오른쪽 클릭으로 통째로 꺼낸다.
  - 켜져 있는 동안 좌우 두 드럼은 로컬 Z축(앞뒤로 뻗은 축)으로 서로 반대로 돌아 윗면이 가운데로 말려 들어간다. 방향은 드럼의 로컬 x 부호로 정한다.
  - 누름 뚜껑(`pusher`)은 평소에 숨겨 두고, 도는 동안에만 보이며 치킨과 함께 `pushDepth`만큼 내려간다. 시간이 다 되면 치킨 전부가 `ChangeData`로 슬라이스가 되어 트레이에 담기고 뚜껑은 다시 숨는다.
  - 공용 트레이는 튀김과 슬라이스를 함께 담는 용도로 쓸 예정이다. 지금은 `capacity` 5(슬라이스 5인분)로 고정했다. 종류마다 최대량이 달라야 하면 그때 정한다.
- `FryerOil`은 Main 씬 튀김기 루트에 붙어 기름통 하나의 기름 양(`Level`, 0~1)과 더러움(`Dirt`, 0~1)과 전원(`PowerOn`, `startsOn`)을 가진다. `IInteractable`이라 튀김기 루트 아래 충돌체(몸통, 뒤 상판 충돌체)를 보고 E를 누르면 전원을 켜고 끈다. `Describe`는 메모 줄에 전원 상태를 `onColor`/`offColor`로 칠해 쓰고 그 아래에 기름 게이지를 둔다. `FryerSlot`은 `HasOil`이고 `PowerOn`일 때만 익힌다. 기름 표면은 노멀 맵(`T_Food_FryOil_N`)의 UV를 `flowSpeed`로 밀고 `swayAmount`, `swaySeconds`로 흔들어 일렁이게 한다. `startsFull`이 켜져 있으면 가득 찬 새 기름으로 시작한다. 바구니 칸 3개(`FryerSlot.oil`)가 같은 `FryerOil`을 본다. `Settlement`가 날을 넘길 때 `BurnIfLeftOn`을 부르고, 켜져 있었으면 전원을 끊고 `firePrefab`(`P_FX_FryerFire`)을 기름 위에 만든다. 불이 있는 동안(`Burning`) `UseLabel`이 비고 칸도 막힌다. `PowerSpot`(튀김기 자식 `전원 자리`)은 튜토리얼 화살표가 가리킬 전원 표시등 자리다. `FryerFire`는 `Extinguisher.Spray`가 겨눈 시간을 `douseSeconds`(3초)까지 모아 꺼지고, 멈추면 `regrowSeconds`에 걸쳐 되살아난다. 소화기(`P_Tool_FireExtinguisher`)는 `PlayerInteractor.PlanSpray`가 왼쪽 클릭 길게로 뿜는다. 소화기를 든 동안(`canSpray`)에는 `Look`의 대상을 모두 비워 뿌리기와 내려놓기만 된다. PoC 씬의 칸은 `oil`이 비어 있어 기름 없이 예전처럼 튀긴다.
  - 상점 튀김기(`P_Equip_Fryer`)는 튜토리얼 씬의 튀김기와 같은 부품과 값을 가진다. 바구니는 `P_Tool_FryBasket`을 각 칸의 "바구니 자리" 아래에 넣어 두었다. 씬의 튀김기는 이 프리팹과 이어져 있지 않으므로, 한쪽의 값이나 부품을 바꾸면 다른 쪽도 함께 바꾼다. 상자를 풀면 튀김기를 바로 들므로, `FryerSlot.Start`는 들린 동안 꺼진 바구니 충돌체를 다시 켜지 않는다.
  - 붓기. 기름이 든 `OilCan`(`IsEmpty`가 아닌 통)을 들고 비어 있고 밸브가 닫힌 튀김기를 보며 왼쪽 클릭을 누르고 있으면 `PlayerInteractor`가 `BeginPour`, `SetPour(진행률)`, `FinishPour`를 부른다. 통은 `pourPoint`로 떠서 `tiltAxis` 축으로 `pourTilt`만큼 기울고, 기름 줄기가 입구에서 기름 면까지 곧장 내려간다. `BeginPour`가 통의 `Dirt`를 튀김기 `Dirt`로 옮겨, 뺐던 기름을 다시 부으면 그 더러움 그대로 찬다(새 통은 0). `pourSeconds`(3초)를 다 채우면 기름이 가득 차고 통은 `ChangeData`로 빈 통이 되어 손으로 돌아온다. 이때는 `Item.Hold(holdPoint, true)`로 들어, 기운 각도가 아니라 붓기 전에 기억한 `PickedYaw`를 지킨다. 도중에 손을 떼거나 시선이 벗어나면 `CancelPour`로 처음 상태로 돌아간다. 진행률은 F 길게 누르기와 같은 `CarryProgress` 원형 게이지에 보인다.
  - 튀기기. 바구니는 `CanLower`(가득 차 있고 `Dirt` 1 미만)일 때만 내린다. 내릴 때마다 바구니 안 개수 x `dirtPerPiece`만큼 `Dirt`가 오른다. 내린 바구니는 `HasOil`일 때만 익는다. 익는 동안 `FryerSlot`이 `fryFxPrefab`(`P_FX_Frying`, 기포와 자식 "기름 방울" 파티클)을 칸 아래에 한 번 만들어 `FryerOil.SurfaceY` 높이에서 튼다. 나오는 양은 담은 개수에 따라 `fryFxLeast`(0.35)에서 1까지다(`fryFxFullCount` 10개에 1).
  - 열선. `FryerOil.heaterRenderer`의 재질 사본 색과 발광을 `heatSeconds`(3초) 동안 `heaterHotBase`, `heaterHotGlow`로 바꾸고, 끄면 되돌린다. 전원을 켜면 바로 튀겨지며 예열은 없다. 겉모습만 바뀐다.
  - 배유. `FryerValve`(아래 통 안 밸브 손잡이, 자체 충돌체)는 `FryerOil.CanOpenValve`(기름이 있고 `drainSlot`에 빈 통이 있음)일 때만 E로 연다. 열면 `drainSeconds`(2초) 동안 기름이 줄고, 다 빠지면 `OilCanSlot.FinishDrain(Dirt)`로 통에 지금 더러움을 담은 뒤 `Dirt`를 0으로 돌리고 밸브를 닫는다. 밸브 손잡이 각도는 `FryerOil.AnimateValve`가 `valveSeconds`(0.3초) 동안 이즈인으로 `valveAxis`(밸브 로컬 위, 수평 회전) 축을 따라 `valveOpenAngle`만큼 돌린다. 밸브가 열려 있으면 붓지 못한다.
  - `OilCanSlot`(튀김기 루트 아래 "기름통 칸")은 `IMachineInput`이자 `IInteractable`이다. 통이 들어 있으면 통을 보고 E를 눌러도 부모 `FryerOil.OpenValve`를 부른다(작은 밸브를 앉아서 겨누지 않게). 빈 `OilCan`만 받아 `socket`에 두고, 비어 있을 때만 시선 상자(`emptyHitBox`)를 켠다. 통이 들어오면 통을 직접 집고(`single`이라 왼쪽, 오른쪽 클릭 모두), 넣기 전에는 `TryGetPreviewPose`로 자리 미리보기를 띄운다(오른쪽 클릭 넣기에도 띄운다). 시작할 때 `startingCan`(빈 통)을 넣는다. 튀김기 모델의 통 메시(`SM_Equip_Fryer_DrainCan`)는 껐다. 빠지는 동안은 통의 충돌 상자를 끈다.
  - `TraySlot`(작업대 상판에 판 홈 `P_Furn_TrayWell`의 루트)은 `IMachineInput`이다. `trayKind`(공용 트레이)만 받아 `socket`("트레이 자리")에 두고, 비어 있을 때만 시선 상자(`emptyHitBox`, 루트의 상자)를 켠다. 꽂은 트레이는 직접 집으므로 `CanUnload`는 거짓이다. `HasTray`가 참이면 홈을 메우지 못한다. 보온 같은 효과는 없다.
  - `OilCan`은 `emptyKind`(빈 통)와 `usedKind`(기름을 받은 통, `trash`)를 안다. `FillUsed(dirt)`로 기름을 받은 통이 되고 `Dirt`를 기억한다. 비어 있지 않은 통(새 통, 기름을 받은 통)은 모두 튀김기에 붓는다. 쓰레기라 쓰레기통에 버릴 수도 있다. `Item.Describe`가 `OilCan.DescribeOil`로 기름 게이지를 보인다(빈 통은 이름만). 새 통과 기름을 받은 통은 이름이 같은 "식용유 통"이고 데이터(`ID_OilCan`, `ID_OilCanUsed`)만 다르다.
  - 기름 게이지는 `FryerOil.DescribeGauge`가 `InfoSheet.AddGauge("기름 상태", ..., GaugeKind.Oil)`로 만든다. 값은 남은 양(1 - `Dirt`)이라 100%에서 줄어들고, 두 선은 모두 1 - `cleanUntil`(0.2)이다. `InfoPanel`은 `GaugeKind.Oil`이면 앞 구간을 `oilDirtyColor`, 뒤 구간을 `oilCleanColor`로 칠하고 % 글씨는 늘 밝게 쓴다(튀김 게이지 색은 Awake에서 기억해 되돌린다). %는 반올림, 0이 되면 "갈아야 함"이다.
  - 점수. `FryerOil.ScoreFactor`는 `Dirt`가 `cleanUntil` 이하면 1, 넘으면 1에서 `dirtiestScore`(0.5)까지 선형으로 준다. `FryerSlot`이 익히는 프레임마다 담긴 낱개에 `Item.MarkOil`로 최솟값을 남기고(`Item.OilScore`), `Customer.Evaluate`가 익힘 점수에 곱한다.
  - `dirtPerPiece`는 0.0027(팩 하나 20개에 5.4%)이다.
  - 기름 덩어리(`SM_Equip_FryerOil`)는 원점이 기름통 바닥이라 y 배율로 양을 보인다. 색은 `MaterialPropertyBlock`으로 깨끗한 색에서 더러운 색으로 섞고, 반투명이라 잠긴 튀김이 비쳐 보인다.
  - 튀김기 충돌체는 루트 상자 하나가 아니라 `충돌체` 아래 벽과 판 여러 개다. 기름통 안의 바구니 칸과 아래 통 안의 밸브를 시선으로 고를 수 있어야 하기 때문이다. 바구니 칸 충돌체는 기름 속(내린 바구니 높이)에 있고, 올린 바구니는 그 위에 있어 올린 바구니를 먼저 고른다.
- `Item.keepBox`가 켜져 있으면 모델 크기로 충돌 상자를 맞추지 않고 프리팹 값을 쓴다. 튀김 바구니는 손잡이를 뺀 몸통(25.6 x 21 x 40cm)만 잡는다. 손잡이까지 잡으면 상자가 앞으로 길게 튀어나와 시선과 내려놓을 자리를 가로막기 때문이다.
- `Item.holdOffset`, `holdYaw`, `holdPitch`는 손에 들 때 손 위치에서 더 옮기고 돌리고 기울이는 값이다. 튀김 바구니는 손잡이가 몸 쪽으로 오게 180도 돌리고, 0.2m 앞으로 0.08m 아래로 옮기고, 앞쪽이 12도 내려가게 기울인다. 일회용 보울은 담긴 것이 잘 보이게 손 위치보다 0.15m 몸 쪽, 0.1m 안쪽으로 당겨 든다.
- `Item.PickedYaw`는 들기 직전(`Item.Hold`)에 놓여 있던 월드 방향(도)이다. 물건(통째로 든 것과 낱개 모두)은 이 방향 그대로 실루엣을 보이고 내려놓는다. 면마다 면 방향을 빼서 `PlaceSurface.TryGetPose`의 `yaw`(면 기준 각도)로 넘긴다. 몸을 돌려도 방향은 그대로다. 튀김 바구니는 튀김기에 걸린 방향 그대로 놓인다. 예전의 면 기준 고정 각도 `placeYaw`는 없앴다.
- `Item.single`이 켜진 물건(식용유 통, 쓰레기)은 용기가 아니어도 낱개가 아니다(`Item.IsPiece`). 손에 하나만 들고, 왼쪽 클릭과 오른쪽 클릭 모두 들기, 내려놓기, 넣기(쓰레기통에 버리기)를 한다.
- `PieceContainer.emptyResult`가 있으면 마지막 낱개를 꺼내거나 전부 옮긴 순간 `Item.ReplaceWith`로 같은 자리에 그 물건(`P_Pack_KaraageBagEmpty`)을 만들고 자기를 없앤다. 없앤 물건의 `ReplacedBy`에 새 물건을 적어 두고, `PlayerInteractor`는 매 프레임 처음에 손에 든 물건이 바뀌었으면 새 물건을 든다.
- `ItemData.trash`가 켜진 물건이 쓰레기다(빈 팩 `ID_KaraageBagEmpty`). `TrashBin`은 `keep`(튀김 바구니, 내솥, 주걱, 되박, 소화기)에 없는 물건을 모두 받아 없애고, `PlayerInteractor.PlanTrash`가 왼쪽과 오른쪽 클릭 모두에 버리기를 건다(든 낱개는 한 번에 전부, 용기는 담긴 것 먼저). 버리면 회전 뚜껑(`flap`, 로컬 X축)을 `swingAngle`에서 줄어들며 `swingCount`번 흔들다 `swingSeconds`에 멈춘다. `openPart`가 0보다 크면 흔들지 않고, 그 비율만큼의 시간에 `swingAngle`까지 부드럽게 열렸다가 닫힌다. 골목 대형 쓰레기통(`P_Env_Dumpster`, 거리 프리팹의 `가게 옆 골목`)이 이 방식이고 `Movable`이 없어 옮길 수 없다. 주방 쓰레기통 프리팹(`P_Furn_TrashBin`)은 `Movable`(`Appliance`)이다. 버리기 안내 문구는 `PlayerInteractor.ReceiveLabel`이 정한다. 빈 택배 상자(`CardboardBox.IsEmpty`)를 든 채 쓰레기통을 보면 `PlayerInteractor`가 버리기 안내를 띄우고, 누르면 `FixtureCarrier.Discard`로 상자를 없앤 뒤 `TrashBin.Swing`으로 뚜껑을 흔든다. 함께 든 것이 모두 빈 상자면(`FixtureCarrier.HoldsEmptyBoxes`) 한 번에 버리고, 다른 것이 얹혀 있으면 버리지 않는다.
- 가스 화구와 양수 팬(제육덮밥)
  - `GasStove`(`P_Equip_GasStove` 루트)는 화구 둘(`StoveBurner`)과 화재를 맡는다. 켜 둔 화구가 있으면 `BurnIfLeftOn`(`Settlement.Advance`가 튀김기 다음에 부른다)이 `FryerFire`를 띄우고 모두 끈다. 하루 스킵(`DaySkip`)은 떠나기 전에 `TurnOff`를 부른다.
  - `StoveBurner`는 `IMachineInput`이다. `panKind`(양수 팬)만 받아 `socket`에 두고, 켜져 있으면(`On`) 불꽃(`flame`)을 보이고 매 프레임 `FryPan.Cook`을 부른다. 불타는 동안은 팬을 받지도 집게 하지도 않는다. 레버(`BurnerLever`)는 자기 화구의 `Toggle`만 부른다.
  - `FryPan`은 `Item`(`single`)과 함께 붙는다. 고기는 낱개 물건이 아니라 개수(`servings`)와 두 면의 익힌 시간(`sides`)으로 들고 있고, 불에 닿는 면(`down`)만 익는다. `Use`가 면을 바꾸고 `flipSeconds` 동안 고기 모양(`meat`)을 띄워 180도 돌린다. 모양 `SM_Food_JeyukPan`은 서브메시 둘(윗면, 아랫면)이라 면마다 `CP_Jeyuk`의 단계 머티리얼을 따로 입힌다. 설명 패널의 두 게이지는 면에 묶여 있어(앞면 `sides[0]`, 뒷면 `sides[1]`) 뒤집어도 줄이 바뀌지 않는다.
  - 팩에서 팬(`CanAdd`, `Add`), 팬에서 빈 트레이(`CanPourInto`, `PourInto`)로 옮기는 조작과 뒤집기는 `PlayerInteractor.PlanPan`이 정한다. 팩을 들고 팬을 보든 팬을 들고 트레이를 보든 같은 함수를 쓰고, 든 것이 있으면 오른쪽 클릭도 같은 일을 한다. 제육볶음 팩은 `Item.single`을 켜고 `takeByHand`를 꺼서 좌우 클릭으로 들고 놓는다. 고기가 든 팬으로 쓰레기통을 누르면 `PlanTrash`가 `FryPan.Clear`를 부른다.
  - 고기는 두 종류다. `ID_JeyukRaw`(팩 안, 팬에만 올린다. 공용 트레이가 `refuseKinds`로 거른다)와 `ID_Jeyuk`(익힌 낱개). `ID_Jeyuk`은 조리 프로필이 없고 `needsFridge`라 `KeepsInFridge`가 참이고, `reheatable`이라 온도가 0이 되어도 `Freeze`하지 않는다.
- `FryerSlot`이 바구니를 받으면 바구니의 `Item.Home`에 자기를 적어 둔다. 바구니 내용물을 워머로 전부 옮기면 바구니가 `Home`으로 돌아간다.
- 만족도는 `Customer`가 봉투 안의 완성 메뉴를 보고 계산한다. 익힘, 온도, 포장 정확도에 가중치를 곱해 별 1~5개로 바꾼다.
- 밥 짓기 준비(쌀 넣기와 물 받기). 새 인터페이스와 SO 종류는 없다.
  - `RiceStock`(`Item`과 함께, `single`)은 쌀을 그램으로 담는다. 쌀 포대는 `grams` 24000에서 시작해 `pourGrams`(1000)씩 붓고, 다 쓰면 `emptyResult`(빈 포대, 쓰레기)로 바뀐다. 되박은 `capacity` 250이고 `scoopGrams`(250)만큼 포대에서 뜨며, 부을 때는 전부 붓는다(`pourGrams` 0). 담긴 쌀 면(`fill`)은 쌀이 있을 때만 보인다.
  - `RicePot`(`Item`과 함께, `single`)은 내솥이다. 쌀 1kg이 내솥 절반쯤, 지은 밥 3kg이 내솥 끝까지 오도록 맞췄다(`heightPerKg` 0.0483, `heightCurve` 0.35, `cookedRise` 1.33). 쌀(`Grams`, 최대 `maxGrams` 3000)과 물(`Water` 0~1)을 가진다. 쌀 면(`riceSurface`)은 `floorY + maxGrams/1000 * heightPerKg * (Grams/maxGrams)^heightCurve` 높이에 놓이고, 물(`Water`)은 받은 부피의 비율이다. 물은 바닥부터 쌀 사이 빈틈(`porosity` 0.5)을 채운 뒤 쌀 면 위 `waterMargin`(1.5cm)까지 오른다. 물 면(`waterSurface`)은 그 높이에 놓이고, 쌀 면 메시의 가장 낮은 곳보다 아래면 쌀에 가려 보이지 않으므로 끈다. 물줄기는 그동안 쌀 면에서 멈춘다(`SurfaceY`). 물을 받는 동안(`Water` 0~1 사이) 설명 패널 메모는 "물 양 : N%"다. 물을 받기 시작하면 쌀을 더 넣지 못한다. `Cook`을 부르면 `Cooked`가 되고, 물이 사라지며, 쌀 면이 `cookedRise`배 높이로 올라가고 재질이 `cookedMaterial`(밥)로 바뀐다. 무게는 계속 쌀 기준(`Grams`)으로 세고, 설명 패널에는 두 배(밥 무게)로 보인다.
  - 김. 내솥 아래 파티클 둘(`steam` "김", `steamPuff` "뚜껑 김")이 쌀 면 높이를 따라다닌다. 둘 다 월드 공간이라 내솥을 들고 움직이면 김이 뒤에 남는다. `Cooked`이고 `Covered`가 아니면 `steam`이 계속 나온다. `RiceCooker`가 끼워진 내솥의 `Covered`를 뚜껑이 닫혔는지로 매 프레임 정하고, 내솥이 빠지면 끈다. 뚜껑을 열 때 `Puff`를 불러 다 된 밥이면 `steamPuff`가 한 번 터진다. 재질은 `M_FX_Steam`(URP Particles/Unlit, 소프트 파티클, `T_FX_Steam`)이다.
  - `PlayerInteractor.PlanRice`가 왼쪽 클릭의 다른 동작보다 먼저 본다. 쌀이 든 `RiceStock`을 들고 내솥을 보면 붓고, 빈 되박을 들고 포대를 보면 뜬다. 든 것은 손에 그대로 남는다.
  - `RiceCooker`(밥솥 루트)는 `IMachineInput`이다. 뚜껑(`lid`, 경첩이 원점)은 `PlayerInteractor.PlanLid`가 뚜껑 충돌체를 조준한 왼쪽 클릭으로 `ToggleLid`를 부른다. 맨손이거나 `lidTools`(주걱)를 든 채로 된다. `lidSeconds` 동안 이즈인으로 `lidOpenAngle`만큼 돈다. 뚜껑이 열려 있고 비어 있을 때만 내솥을 받고, `socket`에 둔다. 내솥은 맨손 왼쪽 클릭(`Item` 들기)으로 꺼낸다. 밥솥 몸통 충돌체는 내솥 테두리보다 낮게 두어, 위에서 보면 내솥이 먼저 맞는다.
  - `PaddleHolder`(밥솥 프리팹의 자식 `주걱 거치대 왼쪽`과 `오른쪽`, 모델 `SM_Equip_RicePaddleHolder`)는 빈 주걱 하나를 `socket`에 꽂는 `IMachineInput`이다. `startingPaddle`은 시작할 때 꽂혀 있을 주걱이다(씬에서 정한다). `RiceCooker.paddleHolders`가 둘을 알고, `DockedPaddle`이 꽂힌 주걱을 준다. 든 주걱으로 밥솥 몸체를 보면 `RiceCooker`가 손에서 가까운 빈 거치대로 보낸다. `PlayerInteractor.PlanLid`는 뚜껑, 밥 짓기 다음으로 맨손 몸체 클릭에 주걱 들기를 건다. 내솥과 꽂힌 주걱(`Item`)을 직접 보면 물러나 `PlanHand`가 집는다.
  - 밥솥은 `IInteractable`이기도 해서 `CanCook`이면 E로도 `StartCook`을 부른다. 짓는 동안 `lampRenderer`의 `lampMaterialIndex` 재질(`M_LED_Red`) 사본을 켠다. 쌀을 부으면 `RicePot`이 `pourSeconds` 동안 쌀 면을 이즈아웃으로 올린다.
  - 밥 짓기. `PlanLid`가 뚜껑이 아닌 밥솥 충돌체(몸체 상자, 앞면 패널보다 조금 큰 "밥 짓기 패널" 상자)를 왼쪽 클릭으로 받아 `StartCook`을 부른다. 물을 받은 내솥(`RicePot.ReadyToCook`)이 끼워져 있고 뚜껑이 닫혀 있어야 한다(`CanCook`). `cookSeconds`(15초)가 지나면 `RicePot.Cook`을 부른다. 짓는 동안은 뚜껑이 열리지 않는다(`CanToggleLid`). 밥솥은 `IInfoSource`라서 `NameLabel` 대신 자기 이름(`displayName`)과 상태를 보인다.
  - 밥 푸기와 보울 담기. 새 인터페이스와 SO 종류는 없다.
    - `RicePot.startCookedGrams`가 0보다 크면 그만큼(쌀 기준) 밥이 된 채로 시작한다. 메인 씬 밥솥의 내솥은 3000(밥 6kg)이다. `TakeCooked(grams)`는 밥을 덜어 내고(남은 것보다 많으면 남은 만큼) 덜어 낸 양을 돌려준다. 다 비면 `Cooked`가 꺼지고 쌀 재질로 돌아가 다시 쌀을 넣을 수 있다. `ReturnCooked(grams)`는 물이 없고 밥이거나 빈 내솥에 밥을 되돌린다(`maxGrams`까지).
    - `RicePaddle`(`Item`과 함께, `single`)은 밥 주걱이다. 한 번에 `scoopGrams`(쌀 기준 100g, 밥 200g)를 뜨고, 뜬 밥은 주걱 날 위 밥 덩이(`lump`, `SM_Food_RiceLump`)로 보인다. 설명 패널 메모에 밥 무게를 보인다. 주걱은 밥솥 `lidTools`에 들어 있어 든 채로 뚜껑을 열고 닫는다.
    - `PlayerInteractor.PlanRice`가 주걱을 들고 있으면 먼저 본다. 빈 주걱으로 밥이 든 내솥(직접 보거나 뚜껑이 열린 밥솥)을 왼쪽 클릭하면 뜨고(`hint.scoopCooked`), 밥이 든 주걱으로 빈 보울을 왼쪽 클릭하면 담는다(`hint.serveRice`). `PlanWhole`은 밥이 든 주걱으로 내솥이나 밥솥을 보면 오른쪽 클릭으로 되돌린다(`hint.returnRice`).
    - `RiceBowl`(`Item`, `TrayNest`와 함께)은 일회용 보울이다. 밥(`riceGrams`, 쌀 기준)이 들면 밥 모양(`rice`, `SM_Food_RiceBowl`)을 켠다. 밥이 있으면 썬 치킨(`chickenKind`)이나 잘 튀긴 햄(`hamKind`, 햄마요) 중 1개와 계란지단(`jidanKind`) 1개를 순서 없이 받는다. 햄은 물건을 숨기고 그 메시 한 장을 `hamBaseY` 높이에 `hamTilt`만큼 기울여 통째로 얹는다. 썬 치킨은 물건을 숨기고(`Item.HideAll`) 그 머티리얼로 낱개 조각 메시 7개(`chickenPieceMeshes` 가운데 조각, 양 끝은 `chickenEndMeshes`)를 가운데를 둘러 원으로 눕힌다. 조각마다 원(`chickenRadius`) 위에 놓고, 긴 쪽을 가운데 방향에서 `chickenSkew`만큼 돌려 바람개비처럼 눕힌다. 안쪽 끝은 `chickenTilt`만큼 조금 들고, 긴 축을 따라 같은 방향으로 `chickenRoll`만큼 기울이며, 조각마다 `chickenStack`씩 올려 옆 조각과 기와처럼 겹친다. 조각 크기는 `chickenScale`로 줄여 보울 벽 안에 들어오게 한다. 단면은 위를 보게 하고(끝 조각은 단면이 한쪽뿐이라 뒤집는다), 방향과 기울기는 보울마다 정한 씨앗으로 흐트러뜨린다. 계란지단은 물건을 숨기고 밥 윗면을 벽까지 덮는 지단 층(`jidanLayer`, `SM_Food_JidanTopping`, 채 썬 가닥을 밥 모양 위에 겹겹이 얹어 사이로 밥이 조금 보인다)을 켠다. 지단 층이 있으면 치킨은 `jidanLift`만큼 올라가므로, 무엇을 얹든 치킨 조각을 다시 놓아 순서와 상관없다. 보울에 든 채 얼어붙으면 치킨 조각도 물건 머티리얼을 따라 바뀐다. 다른 보울이 위에 겹친 보울은 받지 않는다. 설명 패널에는 밥(밥 무게), 썬 치킨, 계란지단 줄을 보인다. 낱개를 들고 보울을 보면 `PlayerInteractor.PlanHandHoldingPieces`가 왼쪽 클릭으로 얹는다(기계 투입구와 같이). 빈 보울 하나를 든 채 밥이 든 내솥(직접 보거나 뚜껑이 열린 밥솥)을 보면 `PlayerInteractor.PlanBowlScoop`이 왼쪽 클릭으로 `RiceBowl.ScoopFrom`을 불러 `scoopGrams`(쌀 기준 100g, 밥 200g)만큼 바로 담는다(안내 `hint.serveRice`). 주걱으로 담는 길도 그대로 있다.
    - 뚜껑과 소스. `RiceBowl.menus`(`Assets/02. Data/Menus/MD_ChickenMayoBowl`은 썬 치킨과 계란지단, `MD_HamMayoBowl`은 튀긴 햄과 계란지단, 소스는 둘 다 `ID_SaucePair`, `MD_JeyukBowl`은 제육볶음과 계란지단이고 소스가 없다. 제육볶음(`jeyukKind`)은 온도가 0보다 커야 받는다)에서 담긴 재료(밥은 늘 있으므로 빼고 썬 치킨, 계란지단)와 `steps`가 똑같은 메뉴를 찾는다(`FindMenu`). 그런 메뉴가 있을 때만 겹치지 않은 뚜껑 하나(`lidKind`, `ID_PackBowlLid`)를 받아 `lidPosition`에 두고 `Menu`를 정한다. 뚜껑을 덮은 뒤에는 재료를 받지 않고 `Menu.Sauce` 낱개 하나만 받아 `saucePosition`에 `sauceYaw`만큼 돌려 둔다(`HasSauce`). 얹은 것은 꺼내는 길이 없다(`RiceBowl`은 `IPieceSource`가 아니다). 설명 패널 제목은 `Menu`가 있으면 메뉴 이름이고 소스 줄이 더해진다. 손님 평가는 아직 메인 씬에 없으므로 `Menu`와 `HasSauce`만 남겨 둔다. 소스를 얹으면 미리 꺼 둔 자식 `sauceTape`("소스 테이프", `SM_Pack_SauceTape`, `M_Pack_SauceTape` 투명 URP Lit, 그림자 없음)를 `sauceYaw`만큼 돌려 켠다. 테이프 메시는 보울, 뚜껑, 소스 단면을 따라 만든 폭 2.4cm 한 면 띠이고 원점이 보울 바닥이라, 보울 옆면 중간에서 소스 긴 쪽을 가로질러 반대편 중간까지 붙는다. 소스가 없는 메뉴(제육덮밥)는 뚜껑을 덮을 때 `lidTape`("뚜껑 테이프", `SM_Pack_BowlTape`)를 켠다. 소스만큼 솟지 않고 뚜껑 윗면을 따라가는 모양이다.
    - `PlayerInteractor.PlanHandHoldingItem`은 뚜껑 하나를 들고 `RiceBowl.CanReceive`가 참인 보울을 보면 왼쪽 클릭으로 덮는다(`hint.closeLid`). 메뉴가 아니면 안내가 뜨지 않는다. 소스는 낱개라 `PlanHandHoldingPieces`가 얹고, 뚜껑을 덮은 보울이면 안내가 `hint.putOn`("{0} 얹기")이다.
    - 뚜껑(`SM_Pack_BowlLid`, `M_Pack_BowlLid` URP Lit 투명 알파 0.16)은 원점이 테두리 아래 끝이다. 마요 소스(`SM_Pack_SaucePair`, `M_Pack_SaucePair`, `T_Pack_SaucePair_BC`)는 원점이 아래 가운데다. 마요 소스 팩(`P_Pack_SauceBag`)은 지단 팩 모양(`SM_Pack_JidanBag`)을 그대로 쓰고, `PieceContainer`가 소스 낱개를 2줄 5층(`columns` 2, `perLayer` 2, `pieceScale` 0.85)으로 보인다. 다 비면 `P_Pack_SauceBagEmpty`가 된다. 상품 `SI_BowlLid`(뚜껑 상자 `P_DeliveryBox_Lid`, 0.28x0.16x0.15, 한 칸에 40개 한 더미 `nestPerSlot` 40, `piecesPerUnit` 10)와 `SI_Sauce`(납작 상자)는 재료 분류다. 소스 낱개 프리팹 `P_Pack_SaucePair`는 손에 들 때 앞면이 정면을 보고 조금 기울도록 `holdPitch` 105, `holdYaw` 180이다.
    - `PlayerInteractor`는 왼쪽 클릭이 내려놓기가 아닌 조작(밥 푸기, 담기, 뚜껑 열기 등)이면 오른쪽 클릭 내려놓기 실루엣을 띄우지 않는다(칸 미리보기는 그대로). 실루엣이 남아 있으면 무엇을 하는지 헷갈리기 때문이다.
  - `SinkBasin`(싱크대 루트)은 `IMachineInput`이자 `IInteractable`이다. 내솥을 개수대 `socket`에 받고, 쌀이 있고 물이 없으면 받는 순간 저절로(`Receive`가 `Use`를 부른다), 끼운 채 쌀을 부었으면 E(물 받기)로 수도꼭지 물줄기(`stream`)를 켜고(`PlayerInteractor.PlanSink`가 왼쪽 클릭에도 같은 `Use`를 걸어, 안내 칩 하나에 왼쪽 클릭과 E가 함께 보인다) `secondsPerKg`(1초) x 쌀 kg 동안 물을 채운다. 채우는 동안은 `RicePot.Filling`이 켜져, `PlayerInteractor`가 그 내솥을 조준해도 `Look.Item`으로 잡지 않는다. 그래서 설명 패널은 보이지만 집지는 못한다. 싱크대 충돌체는 개수대를 비워 두고 상판, 몸통, 개수대 바닥, 수도꼭지로 나눴다.

---
- 포장 **[초안]**. 새 인터페이스와 SO 종류는 없다. 모두 `Dosirak.Cooking`이다. PoC 씬의 `BagContainer`는 건드리지 않고 메인 씬은 `TakeoutBag`을 쓴다.
  - `BagStack`(`IPieceSource`, `Item`과 함께)은 접힌 비닐봉투 더미다. 남은 장수(`count`, 처음 `startCount` 100)만 숫자로 들고, 꺼낼 때 `ItemFactory.Create`로 빈 봉투(`P_Pack_TakeoutBag`)를 만든다. 두께 모델(`stackVisual`)의 y 배율을 `count / startCount`로 줄인다. 빈 봉투는 되돌려 받는다(`CanReturn`). 설명 패널 제목 옆에 남은 장수를 붙인다(`stack.title`). 마지막 한 장을 꺼내면 더미를 없앤다. 완성 음식을 들고 더미를 왼쪽 클릭하면 `PlayerInteractor`가 `CanBag`을 확인하고, 한 장 꺼내 담은 봉투를 손에 들린다.
  - `TakeoutBag`(`IItemReceiver`, `IPieceSource`, `Item`과 함께)은 비닐봉투다. 받는 것은 메뉴가 정해진 완성 음식(`RiceBowl.Menu`, 사각 도시락)과 배달 영수증이다. 음식은 `volumeCapacity`(3)까지, 하나당 부피 1이다. 담은 것은 봉투의 자식으로 넣고(`Item.PutInto`) 그 렌더러 중 켜져 있던 것만 꺼 두었다가 꺼낼 때 그대로 되살린다(보울 안에 숨긴 치킨 낱개가 다시 보이지 않게). 꺼내는 순서는 담은 순서의 역순이다. 음식을 모두 꺼내면 `DropReceipt`가 붙어 있던 영수증을 플레이어가 볼 때 오른쪽 면에 내려놓는다. `Puff()`는 빈 봉투를 담긴 모양으로 보이게만 한다(개발자 패널의 스토리 배달 스킵).
  - 봉투 모델은 둘이다. 데이터 모델(`SM_Pack_TakeoutBag`)은 음식이 든 둥근 봉투이고, `emptyMesh`(`SM_Pack_TakeoutBagEmpty`)는 바닥에 펼쳐진 봉투다. 둘 다 VARCO로 만든 뒤 Blender에서 크기와 바닥을 맞췄다(빈 봉투는 납작하게 눌러 위에서 보이는 겉면만 남긴 뒤, 가운데가 최대 1.9cm쯤 살짝 부풀고 가장자리로 갈수록 얇아지게 두께를 줬다). `TakeoutBag.RefreshShape`가 음식이 들어 있으면 데이터 모델, 비었으면(`IsEmpty`) `emptyMesh`로 `MeshFilter`를 바꾸고 `BoxCollider`를 그 모델에 맞춘다. 빈 봉투는 아주 얇아서 충돌 상자 높이는 `minBoxHeight`(0.02m)보다 낮아지지 않는다. 손에 들어도 같은 규칙이다. 재질(`M_Pack_TakeoutBag`)은 살짝 비치는 반투명이다.
  - 설명 패널은 `Item.Describe`가 `TakeoutBag.Describe`를 불러 담긴 것을 이름별 줄(`x2`)로 보인다. 음식은 메뉴 이름이다.
  - `PlayerInteractor`는 봉투 전용 분기를 따로 두지 않고 기존 흐름을 쓴다. 봉투를 들고 놓인 보울을 보면 "놓여 있는 것을 든 것에 담는다"(라벨은 메뉴 이름), 빈 봉투로 `BagStack`을 보면 `CanReturn`으로 되돌린다. 라벨은 `hint.fillKind`다. 맨손으로 놓인 봉투를 보면 기존 꺼내기(`IPieceSource`)로 하나 꺼내고, 빈 봉투면 그대로 든다.

## 5-1. 내려놓기

- `Item.Hold`는 `holdOffset`, `holdYaw`, `holdPitch`로 든 자리와 기울기를 정한다. 쌀 포대는 `holdPitch` 55로 앞면이 플레이어를 보게 세운다. `StackTop`에 얹힌 것까지 들 때는 기울이지 않고 `StackTop.HoldOffset` 자리에 눕혀 든다.
- 물건은 `PlaceSurface`가 붙은 면에만 내려놓는다. `PlaceSurface`는 같은 오브젝트의 `BoxCollider` 윗면을 놓는 범위로 쓴다. 기구 위, 물건 위, 바닥처럼 `PlaceSurface`가 없는 곳에는 놓이지 않는다. 누운 쌀 포대는 루트에 `PlaceSurface`(`Top`)를 달아 위에 놓을 수 있다.
  - 이유. 예전에는 시선이 닿은 면이 위를 향하기만 하면 놓았다. 그래서 기구 위에 올라가거나, 충돌체와 모델이 어긋나 떠 보이는 문제가 생길 수 있었다.
- 미리보기의 반투명과 언 음식의 서리빛은 실행 중에 재질의 키워드를 켜서 만든다. 저장된 재질이 쓰지 않는 셰이더 종류는 빌드에서 빠지므로, `RuntimeVariantKeeper`(에디터, 빌드 전처리)가 빌드할 때마다 필요한 조합의 재질을 `Assets/07. Materials/Resources/RuntimeVariants`에 저장해 함께 넣는다. 실행 중에 Lit 재질의 키워드를 새로 켜는 코드를 더하면 여기에도 그 조합을 더하고 빌드 화면으로 확인한다. 에디터에서는 빠진 것이 드러나지 않는다.
- 놓을 자리는 `PlaceSurface.TryGetPose` 하나로만 계산한다. 미리보기와 실제 내려놓기가 같은 결과를 쓰므로 둘이 어긋나지 않는다.
  - 시선과 윗면 평면이 만나는 점을 물건 충돌 상자의 바닥 중심으로 쓴다. 그 점이 윗면 범위 안이면 물건이 면 밖으로 걸쳐도 된다. 회전은 면의 방향을 따른다.
  - 다른 충돌체와 겹치면 `Physics.ComputePenetration`으로 겹친 깊이만큼 면을 따라 옆으로 밀어 딱 붙인다(최대 `pushIterations`번). 같은 높이로 나란히 놓인 납작한 것(옆 상자)과 겹치면 위아래 겹침이 가장 얕아 위아래 방향이 나오는데, 다른 것이 물건 높이 가운데를 가로지르면 물건 상자를 위아래로 `tallProbe`(4m)만큼 늘여 다시 재어 옆으로 빠지는 방향을 쓴다. 택배 상자(`Movable.IsPack`)는 얇은 판(바닥, 옆면, 날개) 여러 장으로 된 충돌체라, 판 하나하나 대신 상자 전체(`LocalBox`, 계산용 `상자 겹침 검사` 트리거)로 한 번만 잰다. 예전에는 옆 상자의 0.5cm 바닥 판과 위아래로 살짝 겹친 것만 보고 옆으로 밀기를 포기해, 벽이나 바닥을 가리켜 상자 옆에 붙이려 하면 내 쪽으로 빠졌다. 겹친 만큼만 밀고, 옆 물건과 끝을 맞추는 일(예전 `Align`)은 하지 않는다. 시선을 옮기면 미리보기가 따라오며 옆 물건에 밀착될 뿐 다른 자리로 착 붙지 않는다. 위아래로만 풀리는 겹침(냉장고 문 아래 턱 등), 다 밀어도 남는 겹침, 밀린 바닥 중심이 면 밖인 경우는 옆으로 밀기를 그만두고, 시선이 다른 물건에 막혔을 때처럼 보는 쪽으로 물러나 처음 빈 자리에 딱 붙인다. 그래도 빈자리가 없으면 놓지 못한다.
  - `ComputePenetration`은 켜진 충돌체가 있어야 해서, `PlaceSurface`가 처음 쓸 때 Ignore Raycast 층의 트리거 상자("놓기 겹침 검사")를 하나 만든다. 시선 레이캐스트와 겹침 검사에는 잡히지 않는다.
- `PlacementPreview`(플레이어)가 놓일 자리에 든 물건의 렌더러를 복제해 반투명하게 보여 준다. 모양과 색은 그대로 두고 알파만 낮춘다. 복제한 부품은 매 프레임 원본의 자리와 방향에 맞춘다(`MatchPart`). 그래서 닫히는 중인 택배 상자를 들어도 날개가 끝까지 닫힌 모양으로 보인다.
- 복제한 메시마다 깊이만 쓰는 사본(`depthMaterial`, `Dosirak/DepthOnly` 셰이더, 큐 Transparent-1)을 먼저 그린다. 그래서 반투명 미리보기는 맨 앞 면만 보이고, 앞면에 가려진 안쪽(내솥 속 쌀, 뒤쪽 벽)이 비쳐 보이지 않는다. 원래 투명한 면(봉지 필름, 워머 유리)만 깊이를 쓰지 않아(`_ZWrite` 0) 그 너머가 보인다. 한 모델에 섞여 있으면 면(서브메시)마다 따로 정한다. 그래서 워머는 앞의 유리로는 쇠망이 보이고 뒤판으로는 보이지 않는다.
- `StackTop`(`Dosirak.Placement`, 쌀 포대와 재료 팩 루트)은 위에 쌓인 것을 함께 든다. `Item.Hold`가 충돌체를 끄기 전에 `Lift`를 불러, 윗면 위 기둥(`riderHeight`)에서 바닥이 윗면에 닿아 있고 중심이 윗면 안에 있는 `Item`과 `Movable`을 모두 자식으로 붙이고 충돌체를 끈다. 기둥에 걸려도 그 `Movable`의 바닥(`LocalBox.min.y`)이 윗면보다 아래면 얹힌 것이 아니다(냉장고 안에서 들 때 위 선반이 걸려 냉장고가 딸려 오지 않게). 기둥 안 후보 중 바닥이 윗면에 닿은 것(`riderTolerance` 안)부터 잡고, 이미 잡은 것의 충돌체 윗면에 바닥이 닿은 것을 이어서 잡는다. 그래서 그 위에 쌓인 것은 함께 잡히지만, 냉장고 위 칸 선반에 놓인 것처럼 떨어져 있는 것은 잡히지 않는다. `Item.PlaceAt`이 `Drop`으로 원래 부모와 충돌체 상태를 되돌린다. 찾기 전에 `Physics.SyncTransforms`로 같은 프레임에 놓은 것도 잡는다.
  - 재료 팩도 `StackTop`을 쓴다. `group`(0 쌀 포대, 1 작은 팩, 2 큰 팩)이 같은 것끼리만 쌓이고, `snapShare`(팩 0.7)는 윗면 가운데에서 이 비율 안을 가리켜야 쌓인다는 뜻이다(`CanStack`). 팩을 쌓은 채 들면(`PlayerInteractor.HoldsPile`) 내려놓기만 하고, 위에 얹힌 팩(`Loaded`)에서는 `PieceContainer.CanTake`가 거짓이다. 단체 도시락 박스는 `group` 3이고, 쌓아 든 채로도 봉고에는 싣는다(`PlayerInteractor.PlanLoadPile`, `VanCargo.Receive`가 얹힌 것까지 차례로 싣는다).
  - 뚜껑(`TrayNest.IsLid`)은 `PlayerInteractor.SkipLid`가 놓을 자리를 찾지 않게 막는다. 놓는 면을 직접 가리키고 `lidClearance`(0.08m) 안에 음식이 담긴 보울이나 도시락이 없을 때만 찾는다. 음식이 담긴 용기를 들고 뚜껑 더미를 볼 때도 찾지 않는다. 재료가 든 용기(`PieceContainer`)를 들었을 때도 같은 거리 안에 그 재료를 얹는 보울(밥이 담긴 것, `RiceBowl.Uses`)이나 사각 도시락(`SquareLunchbox.Uses`)이 있으면 찾지 않는다(`NearFoodFor`).
  - 사각 도시락(`P_Pack_Lunchbox`)도 `StackTop`을 쓴다. `surface`(꺼 둔 충돌 상자를 가진 자식 `윗면`의 `PlaceSurface`)가 있으면 가운데에 맞추지 않고(`Free`), 든 도시락으로 놓인 도시락 윗면을 볼 때 `PlayerInteractor.FreeTopBelow`가 이 면을 돌려줘 작업대 윗면처럼 `TryGetPose`로 겨눈 자리에 놓는다. 충돌 상자가 꺼져 있어 시선과 다른 물건의 놓기에는 걸리지 않는다. `Loaded`는 위에 얹힌 것이 있는지이고, 참이면 `SquareLunchbox`(담기, 뚜껑), `TrayNest`(겹치기), `TakeoutBag`(봉투에 담기)이 받지 않는다. 함께 든 것이 있으면 `WithRiders`로 높이를 늘린 상자로 자리를 잰다.
  - `SquareLunchbox.FitTop`은 튀김(`mains.top`), 뚜껑, 소스(`sauceTop`)의 꼭대기까지 충돌 상자를 위로 늘린다. 위에 올린 것이 파고들지 않는다.
  - 위에 쌓인 것을 든 포대(`HasRiders`)는 `PlayerInteractor.PlanRice`가 붓기를 막는다. 놓인 포대가 되박에 다 떠져 빈 포대로 바뀔 때는 `RiceStock`이 `LowerRiders`로 위에 쌓인 것을 두 충돌 상자 윗면 높이 차이만큼 내린다.
- 바닥과 벽도 `PlaceSurface`다. 면 종류(`SurfaceKind`)는 `Top`(기구 윗면), `Floor`(바닥), `Wall`(벽) 세 가지다. 가구, 바닥 장식, 깔개는 `Floor`에만, 벽 장식은 `Wall`에만 놓는다. 물건과 조리 기구는 `Wall`에 놓지 않는다.
  - 예전 `isFloor`(bool)는 `FormerlySerializedAs`로 `kind`에 이어 읽는다. 0은 `Top`, 1은 `Floor`가 된다.

## 5-2. 기구 옮기기

- `Movable`(`Dosirak.Placement`)이 붙은 오브젝트가 옮길 수 있는 기구다. 기구의 루트에 붙인다. 종류(`MoveKind`)는 다섯 가지다. `Wall`, `Rug`는 5-3절에서 설명한다.
  - `Furniture`. 테이블, 선반, 냉장고처럼 바닥에 그리드로 놓는 가구. F 길게 누르기로 든다.
  - 냉장고 문은 `FridgeDoor`(문마다 하나, 자체 `BoxCollider`)다. 여닫이는 문 메시가 원점(경첩 축)에서 뻗은 쪽이 앞(+Z)으로 나오게 `openAngle`만큼 돌고, 미닫이(`sliding`)는 냉장고 가운데 쪽으로 `slideDistance`만큼 밀린다. 미닫이는 한 장만 열린다. 미닫이의 `Use`는 열린 장이 있으면 그 장을 닫고, 없으면 자기 장을 연다(`UseLabel`도 열린 장이 있으면 "문 닫기"). `Movable.LocalBox`는 문 충돌체까지 합친다.
  - 냉장고 문은 E 말고 왼쪽 클릭으로도 여닫는다. 손이 비어 있든, 낱개나 통째로 든 물건을 들었든, 택배 상자 같은 `Pack`을 들었든 문을 보면 "문 열기" 칩(왼쪽 클릭과 E)이 뜬다. `Pack`을 든 채 문을 보는 동안에는 왼쪽 클릭으로 내려놓지 않는다.
  - 새 냉장고 넷(`P_Furn_Fridge2Door`, `P_Furn_Fridge4Door`, `P_Furn_Showcase1`, `P_Furn_Showcase2`)은 루트 상자 하나 대신 `충돌체` 아래 상자 여러 개로 몸통을 만든다. 왼벽, 오른벽, 뒷벽, 천장은 시선을 막기만 하고, 칸 바닥(`바닥`, 2층과 양문형은 위 칸 바닥인 `칸막이`)과 `선반 N`(두께 1.8cm)은 `PlaceSurface`(`Top`)라 테이블처럼 물건을 놓는다. 크기는 모델 안쪽 면 높이를 재서 맞췄다. 양문형은 가운데 세로 칸막이가 없어 바닥, 칸막이, 선반이 안쪽 폭 전체(1.80m)다. 넷 모두 놓는 면 윗높이(바닥, 0.6223, 1.1079, 1.5652m)와 선반 깊이(0.67m)를 맞췄다. 쇼케이스는 위아래 칸막이 대신 얇은 선반 2가 그 높이에 있다. 안쪽 폭은 1칸짜리 0.90m, 2칸짜리 1.80m다. 쇼케이스 2칸 미닫이 `slideDistance`는 두 장 사이 거리(0.876m)다. 바닥 앞면은 문 안쪽(쇼케이스 2칸은 유리문 뒤)까지다.
  - 철제 선반 둘(`P_Furn_MetalRack090`, `P_Furn_MetalRack180`, 모델 `SM_Furn_MetalRack090/180`, 원본 `ArtSource/Blend/Furniture/SM_Furn_MetalRack.blend`)은 루트에 메시와 `Movable`(`Furniture`, `interiorOnly`), `NameLabel`(`fixture.metalRack090/180`)이 있고, `충돌체` 아래에 `기둥 1~4`(0.035m 각기둥)와 `선반 1~5`(폭 x 0.015 x 0.67m, `PlaceSurface` `Top`)를 둔다. 선반 윗높이는 냉장고 놓는 면 넷(0.1655, 0.6223, 1.1079, 1.5652m)에 2.0225m를 더했다. 틀은 공용 `M_Plastic_BlackMatte`, 판은 `M_Board_Particle`(크림 화이트를 10% 어둡게 한 #D7D0C2, Smoothness 0.15)이다.
  - 문이 닫혀 있으면 시선이 문 충돌체에 먼저 맞아 안에 놓지 못한다. 선반 사이보다 높은 물건은 위 선반과 겹쳐 놓지 못한다.
  - 냉장고 넷의 온도 표시창 화면은 파랗게 빛나는 `M_Screen_FridgeTemp`(Emission)다. 모델의 재질 이름은 `M_Screen_Blue` 그대로 두고, FBX 가져오기 설정의 재질 바꾸기(remap)로 `M_Screen_FridgeTemp`를 입힌다. `M_Screen_Blue`는 작업용 PC 화면도 쓰므로 직접 켜지 않는다. 새 냉장고 모델도 표시창 화면에 `M_Screen_Blue`를 쓰고 같은 remap을 건다.
  - 가구를 옮기면 그 가구의 자식 `PlaceSurface`(작업대 아래 선반, 냉장고와 선반의 칸)에 놓인 물건도 함께 옮겨진다(`FixtureCarrier.GatherRiders`). 드는 동안 함께 가는 모니터의 화면 캔버스는 꺼 두었다가 놓을 때 켠다(`hiddenScreens`). 임시 `P_Equip_Fridge`(정육면체)는 안쪽이 없어 그대로 둔다.
  - `interiorOnly`가 켜진 것(튀김기, 냉장고, 새 냉장고 넷 `P_Furn_Showcase1`, `P_Furn_Showcase2`, `P_Furn_Fridge2Door`, `P_Furn_Fridge4Door`, 작업대 셋, 포장대, 싱크대, 재료 선반과 그 프리팹)은 건설 모드에서만 옮긴다. 모드 밖에서는 `PlanCarry`가 고르지 않고, `InfoPanel`은 그 `NameLabel`을 보이지 않는다.
- 건설 모드. `PlayerInteractor.InteriorMode`. 손이 비었을 때 B(`InteriorMode`)로 들어가고 B나 Esc(`CloseMenu`)로 나온다.
  - 모드 동안 `RefreshInterior`가 `Refresh` 대신 돈다. 물건(`Item`)에 속하지 않은 `Movable`을 조준하면 `Highlighted`로 알리고 왼쪽 클릭으로 든다. 다른 손 동작과 E는 하지 않는다.
  - 든 동안은 `RefreshCarryingInterior`. 왼쪽 클릭으로 놓고, 오른쪽 클릭이나 Esc로 취소한다. `Pack`도 같다.
  - 홈 파기. 조준한 `Movable`에 `TrayWellTop`이 있으면 E로 `wellMode`에 들어가고, 그동안 `RefreshWell`이 돈다. E를 누를 때마다 `wellKind`(팔 홈 종류, 0 공용 트레이, 1 반찬 트레이)가 다음으로 바뀌고 마지막 종류에서 누르면 나온다. 오른쪽 클릭은 바로 나온다. 돌리기는 기구 배치와 같은 `UpdateRotate`와 `itemYaw`를 쓴다.
    - 홈 종류. 0번은 `TrayWellTop`의 `holeSize`, `cornerRadius`, `wellPrefab`, 두 미리보기 판이고, 1번부터는 `otherKinds`(`WellKind`: 크기, 모서리, 홈 프리팹, 미리보기 판 둘, 파기 안내 키 `cutHint`, 이 종류로 바꾸는 안내 키 `switchHint`, 이 상품이 열려야 팔 수 있는 `unlockItem`)다. `OpenKinds(레벨)`이 지금 팔 수 있는 종류 수를 준다. 지금은 반찬 트레이 홈(`P_Furn_SideTrayWell`, 15.5 x 18.7cm, 미리보기 "반찬 홈 미리보기", "반찬 메움 미리보기") 하나다. `TryAim`이 팔 종류를 받고, 판 홈(`Hole.Kind`)마다 자기 크기로 겹침, 밀어내기, 구멍 메시를 계산한다. `startHoles`도 `kind`를 적는다.
    - 씬에 처음부터 파 둘 홈은 `TrayWellTop.startHoles`(상판 메시 기준 가운데 `center`, 각도 `yaw`, 꽂을 트레이 `tray`)에 적는다. `Start`에서 차례로 파고 트레이를 `TraySlot.Receive`로 꽂는다. 홈은 실행할 때만 생기므로 씬 창에서는 상판에 구멍이 없고 트레이가 상판에 묻혀 보인다. 메인 씬 작업대 2에 반찬 트레이 홈 4개가 있다.
    - `TrayWellTop`(`Dosirak.Placement`, 작업대 루트)은 상판 메시(`top`, 몸통과 따로 나눈 `SM_Furn_WorkTable_Top`, `SM_Furn_WorkTableHalf_Top`)의 윗면에 시선 광선을 대어 `Aim`을 돌려준다. 기존 홈 안이면 메우기(`Hole` 0 이상), 아니면 새로 팔 자리다.
    - 새로 팔 자리는 `Snap`이 고친다. 팔 수 없는 자리면 돌린 홈을 감싸는 사각형으로 상판 끝 안쪽(`edgeMargin`)에 맞추고, 모서리 다리 자리(`cornerKeepout`, 지금은 0)에서는 홈의 긴 변 방향으로, 다른 홈에서는 분리축 기준 가장 짧은 거리로 밀어낸다(최대 4번 반복). 밀린 거리가 `snapDistance`(30cm, 홈 가운데 기준)를 넘으면 겨눈 자리를 그대로 쓴다.
    - 팔 수 있는지는 상판 네 변(`edgeMargin` 6.5cm. 다리 기둥이 상판 끝에서 5.9cm 안쪽까지 오므로 그 줄 전체를 비운다), 네 모서리 다리 자리(`cornerKeepout`, edgeMargin이 덮어 지금은 0), 다른 홈과의 간격(`holeGap`, 분리축 검사), 홈 위 `clearHeight` 안의 다른 충돌체(이 작업대 자식과 플레이어 `CharacterController`는 뺀다)로 정한다. 수치는 모두 인스펙터 값이다.
    - 파면 `wellPrefab`(`P_Furn_TrayWell`)을 상판 아래에 만들고, `PolygonMesh.Build`로 구멍 뚫린 상판 메시를 새로 만든다(모든 꼭짓점의 x에서 세로 띠로 자르고, 띠마다 판 안쪽 구간을 사다리꼴로 채운다. 귀 자르기는 같은 줄에 나란한 홈에서 상판이 빠져 버렸다). 홈이 없으면 원래 메시로 돌린다.
    - 구멍은 `cornerRadius`(트레이 윗면 모서리에 맞춘 2.5cm), `cornerSegments`로 모서리를 둥글린 고리다. 겹침 검사는 둥글리기 전 사각형으로 한다.
    - 미리보기는 작업대 자식 "홈 미리보기"(어두운 판 `M_Ghost_Hole`)와 "메움 미리보기"(밝은 판 `M_Ghost_Patch`)를 `PlacementPreview.Show`로 복제한다. `Awake`에서 두 판의 메시를 구멍과 같은 둥근 사각형으로 바꾼다. 본 렌더러는 프리팹과 씬에서 꺼 두어(편집 중 씬 창에 보이지 않게) `Awake`에서 켜고 `forceRenderingOff`로 숨긴 뒤, 작업대에서 떼어 씬 루트에 둔다(작업대가 없어지면 함께 지운다). 자식으로 두면 작업대를 옮길 때 `FixtureCarrier`가 내려놓으며 숨김을 풀어 상판 아래에 판이 보이고, 운반 미리보기에도 함께 복제된다. 팔 수 없으면 빨갛게 보인다.
    - 판 홈은 저장된다(7-3절). 상판의 놓는 면(`PlaceSurface`)은 그대로라 홈 위에도 물건을 놓을 수 있다.
  - `MoveHighlight`(플레이어)가 `Highlighted`의 메시(담긴 `Item`과 올려 둔 다른 `Movable` 제외)를 `Graphics.RenderMesh`로 두 번 그린다. 먼저 `M_Outline_Mark`(`Dosirak/OutlineMark`)로 스텐실 64번 비트에 자리를 표시하고, `M_Outline_Shell`(`Dosirak/OutlineShell`)로 같은 메시를 여덟 방향으로 `width`(1080p 기준 3픽셀)씩 밀어 표시 밖만 칠한다. 화면 픽셀 기준이라 거리와 상관없이 두께가 같고 모서리가 끊기지 않는다.
  - `InteriorModeBand`(HUD)가 모드 동안 화면 위 가운데 나무판 띠(`band`)를 켠다. `Slide`가 `slideSeconds` 동안 위에서 내리고, 나갈 때는 올린 뒤에 끈다. 그림은 `ArtSource/UI/_build_mode_assets.py`가 그린다. 화면 테두리(`border`)는 튜토리얼 씬에서는 비워 두었다. 키 안내 칩은 `InfoPanel.MakeChip`으로 만든다. 든 동안에는 Esc가 취소라 나가기 칩을 뺀다.
  - 그리드는 `FixtureCarrier.GridAllowed`가 참일 때만 칸에 맞추고 선을 보인다. 들 때 `PlayerInteractor.PickUp`이 `InteriorMode || interiorOnly`로 정한다(택배 상자에서 꺼낸 가구는 모드 밖에서도 그리드).
  - `Appliance`. 밥솥, 튀김기처럼 손에 들고 자유 배치하는 조리 기구. F 길게 누르기로 들고 왼쪽 클릭으로 놓는다. F를 짧게 누르거나 오른쪽 클릭하면 취소.
  - `Pack`. 디스펜서, 종이 박스, 주걱 홈. 팩처럼 오른쪽 클릭으로 통째로 들고 오른쪽 클릭으로 놓는다. 놓는 방식은 `Appliance`와 같다. `placeWithHand`가 켜진 것(택배 상자 프리팹, 발차기 트로피)은 왼쪽 클릭으로도 놓는다. 그중 택배 상자가 아닌 것은 왼쪽 클릭으로 들기도 한다(`PlayerInteractor.IsHandDeco`). 디스펜서는 든 채 왼쪽 클릭을 꺼내 쓰기에 남겨 두려고 끈다.
  - 기구 크기(`LocalBox`)는 루트 아래 BoxCollider 중 `Item`에 속하지 않은 것을 루트 기준으로 합쳐 구한다.
- `FixtureCarrier`(플레이어)가 드는 동안의 상태를 맡는다. 입력은 `PlayerInteractor`가 읽어 넘긴다. 드는 동안 `PlayerInteractor`의 다른 손 동작은 멈춘다.
  - 들 때 기구 윗면 위 기둥 공간(`riderHeight`)에서, 바닥 높이가 윗면에 닿아 있고 중심이 윗면 안에 있는 `Item`, `Movable`을 찾아 기구의 자식으로 잠시 옮긴다. `StackTop`과 같이, 바닥이 윗면보다 아래에서 시작하는 `Movable`(든 것을 감싼 냉장고)은 빼고, 윗면이나 이미 잡은 것에 닿아 이어지는 것만 잡는다. 놓거나 취소하면 원래 부모로 돌려놓는다.
  - 드는 동안 기구와 올려진 것의 충돌체를 끄고, 끝나면 원래 켜짐 상태로 되돌린다.
  - 가구는 렌더러를 `forceRenderingOff`로 숨기고 제자리에 둔다. 놓을 때 옮기고, 취소하면 다시 보이기만 한다. 놓을 자리는 `PlaceSurface.TryGetGridPose`가 계산한다. 면의 최소 모서리 기준으로 `cellSize` 칸에 맞춘다. 회전은 월드 기준 각도(`yaw`)이고, 비스듬한 가구는 돌아간 바닥 윤곽을 감싸는 사각형을 칸에 맞춘다. 플레이어를 포함한 다른 충돌체와 겹치면 물건과 같은 방식으로 밀어 붙이고, 밀린 방향은 칸에 다시 맞추지 않는다(폭이 10cm 단위가 아닌 기구도 벽에 틈 없이 붙도록). 그래도 겹치면 놓지 못한다.
  - 가구를 드는 동안 바닥을 찾는 시선은 다른 기구와 물건을 통과하고 벽처럼 그 밖의 것에서 멈춘다. 옆 기구를 가리켜도 그 아래 바닥에 대고 밀어 붙일 수 있다.
  - `Appliance`와 `Pack`은 손(`HoldPoint`)에 들고 `TryGetPose`로 물건과 똑같이 놓는다. 손에 든 동안은 `PlaceInHand`가 `LocalBox` 뒷면 왼쪽 위 모서리를 화면 `heldScreenCorner`(뷰포트 0.62, 0.38)에, 앞면을 카메라에서 `heldNearDistance`(0.5m)에 맞춘다. 기구 크기와 상관없이 그 점의 오른쪽 아래(화면의 약 1/7)만 가린다.
    - 손에 든 동안 기구와 올려진 것을 `HeldItem` 층(8번)으로 옮기고, 놓거나 취소하면 원래 층으로 되돌린다. 주 카메라는 이 층을 그리지 않고, 주 카메라 스택에 겹친 오버레이 카메라 "손 카메라"가 이 층만 그린다. 그래서 벽에 붙어도 든 기구가 벽을 뚫고 보이지 않는다. 취소하면 원래 부모와 위치로 돌아간다. `Appliance`와 `Pack`은 `yaw` 방향으로 놓고, 물건도 기구처럼 들기 전 월드 방향(`Item.PickedYaw`)에 R로 돌린 각도를 더한 방향을 따른다. `Appliance`와 `Pack`은 시선이 닿은 점에 충돌 상자 중심 대신 루트 원점(모델 바닥 중앙)을 놓는다. 손잡이처럼 한쪽으로 튀어나온 부분 때문에 충돌 상자 중심이 몸통 중심과 어긋나도, 돌릴 때 몸통이 제자리에서 돈다.
    - 손에 드는 모든 것(물건, 낱개, 택배 상자)도 같은 층으로 그린다. `PlayerInteractor.LateUpdate`가 매 프레임 `holdPoint` 아래 자손 전부(통째로 든 기구 `carrier.Carried`는 위처럼 `FixtureCarrier`가 맡으므로 뺀다)를 `HeldItem` 층으로 옮기고 원래 층을 기억했다가, 손에서 떠난 것은 원래 층으로 되돌린다. 새로 드는 방식을 더해도 `holdPoint` 아래에 두면 이 층을 거친다.
- 돌리기(`Movable.CanRotate`. 벽 장식을 뺀 전부, 곧 `Furniture`, `Rug`, `Appliance`, `Pack`)
  - `FixtureCarrier`가 든 동안의 각도 `yaw`를 가진다. 들 때 지금 놓인 방향에서 시작한다.
  - 통째로 든 물건(`PlayerInteractor.HeldWhole`. 쌀 포대, 식용유 통, 되박, 내솥, 바구니, 트레이, 팩)도 같은 R 조작으로 돈다. 각도는 `PlayerInteractor.itemYaw`이고 `Item.PickedYaw`에 더한 월드 방향에서 면 방향을 빼 `TryGetPose`의 `yaw`로 넘긴다. 다른 물건을 들면 0으로 돌아간다. 마우스로 돌리는 동안은 시선이 멈춰 있으므로 따로 축(`anchor`)을 두지 않고 매 프레임 같은 시선으로 자리를 다시 구한다. 낱개는 돌리지 않는다.
  - `PlayerInteractor`가 R 입력을 해석한다. `freeRotateHoldTime`(0.2초. 연타가 끊기지 않을 만큼 짧게)보다 짧게 누르면 `StepRotate(rotateStep)`로 다음 45도 배수까지 돌린다. 그보다 길게 누르고 있으면 `BeginFreeRotate`로 들어가 마우스 좌우를 `Rotate`로 넘기고, 떼면 `EndFreeRotate`를 부른다.
  - 마우스로 돌리는 동안 `FixtureCarrier`는 시작할 때 미리보기 자리의 루트 원점(`anchor`, 모델 바닥 중앙)을 축으로 제자리 회전만 보여 주고, 칸 맞추기와 겹침 검사와 놓기를 하지 않는다. 떼면 다음 `Tick`부터 다시 시선을 따라 칸에 맞춘다. 시선이 멈춰 있었으므로 그 근처 칸으로 옮겨진다.
  - R을 누르고 있는 동안 `PlayerController.LookLocked`를 켜서 시선을 멈춘다.
- 그리드 끄고 켜기. `FixtureCarrier.gridOn`을 G(`GridToggle`)로 바꾼다. 건설 모드에서만(또는 `GridAllowed`인 것을 든 동안) 받는다. 끄면 `cellSize` 대신 0을 넘겨 `TryGetGridPose`, `TryGetWallPose`가 칸에 맞추지 않고, 그리드 선도 숨긴다.
- `PlacementPreview`는 대상 루트 아래 렌더러를 복제하므로, 자식으로 옮겨 둔 올려진 것까지 함께 보여 준다. 숨김(`forceRenderingOff`)은 복제할 때 무시한다.
- `PlacementGrid`(플레이어)가 가구를 드는 동안 시선이 닿은 바닥 주변에 그리드 선을 보여 준다. 선 위치는 놓는 칸과 같은 기준이다.
- 가벽, 문(별도 건설 모드 키)은 아직 없다. 새로 산 기구는 택배 상자를 풀어 든다(5-4).

## 5-3. 인테리어

GDD 7장 "인테리어"의 구조다. 새 인터페이스는 만들지 않고, 기존 `Movable`과 `PlaceSurface`를 넓힌다.

- 구현함. 면 종류, 벽 장식, 깔개, 바닥 장식과 올려놓기 장식(기존 종류 그대로), 바닥재와 벽지 봉투. 메인 씬 "가게/인테리어 시험" 아래 임시 상자 4개와 봉투 2개로 시험한다.
- PC 구매와 택배는 5-4에 있다.
- 아직 없음. 가벽.

**놓는 방식과 `MoveKind`**

| 인테리어 종류 | `MoveKind` | 놓는 면 | 비고 |
|---|---|---|---|
| 바닥 장식 | `Furniture` (기존) | 바닥 | 가구와 같다 |
| 올려놓기 장식 | `Appliance` (기존) | 윗면, 바닥 | 조리 기구와 같다 |
| 벽 장식 | `Wall` (새로) | 벽 | 벽 면 10cm 그리드, 방향은 벽의 법선으로 고정, 돌리지 않음 |
| 깔개 | `Rug` (새로) | 바닥 | 바닥 그리드, 가구처럼 돌린다. 겹침 검사는 다른 깔개하고만 한다 |

- 벽 면은 `Wall` 면의 `BoxCollider` 옆면 중 시선이 맞은 면이다(`PlaceSurface.TryGetWallFace`). 면은 `SurfaceFace`(모서리, U, V, 법선, 폭, 높이)로 나타내고, `PlacementGrid`는 바닥과 벽 모두 이 값으로 그린다.
- `Wall`은 `FixtureCarrier`의 가구 흐름(숨기고 미리보기, 그리드 칸, 밀어 붙이기)을 벽 평면에서 그대로 쓴다(`PlaceSurface.TryGetWallPose`).
  - 장식의 뒷면(`LocalBox`의 -Z면)이 벽에 닿고 앞(+Z)이 벽 바깥을 본다. 그래서 벽 장식 모델은 앞을 +Z로 만든다.
  - 벽을 따라서만 밀어 붙인다. 밀린 뒤 벽 끝(문, 창구 자리) 밖으로 나가면 놓지 못한다.
  - 벽을 찾는 시선은 바닥을 찾을 때처럼 다른 기구와 물건을 통과한다.
- `Rug`는 충돌체를 트리거로 두어 플레이어와 가구를 막지 않는다. 가구의 겹침 검사는 트리거를 무시하므로, 깔개 위에 가구를 놓아도 가구는 바닥 `PlaceSurface`에 놓인 것으로 계산한다.
  - 깔개를 놓을 때만 트리거까지 검사하고, 그중 다른 깔개하고만 겹침을 본다(`TryGetGridPose`의 `rugsOnly`).
  - 깔개 루트에 `Floor` 면을 붙인다. 시선 레이캐스트는 트리거에도 맞으므로, 깔개를 보고 물건을 놓거나 깔개를 들 수 있다.
- 기구를 옮기면 위에 올린 것도 함께 옮겨지는 규칙(5-2)은 올려놓기 장식에도 그대로 적용된다. 깔개는 위의 가구를 함께 옮기지 않는다.

**SO 데이터 (새로)**

| 이름 | 담는 값 |
|---|---|
| `ShopItemData` | PC 구매 목록 한 줄. 5-4에 정리했다 |
| `FinishData` | 바닥재나 벽지 한 종류. 이름, 머티리얼, 어느 면에 바르는지(`FinishTarget` 바닥, 벽). 구현함 (`Assets/02. Data/Interior/FD_*`) |

- 조리 기구도 같은 `ShopItemData`로 판다. 기구와 인테리어는 분류만 다르다.
- 단체 주문 보상 피규어는 가격 없이 보상으로 지급되는 `ShopItemData`다.

**바닥재와 벽지**

- 바르는 단위는 벽 한쪽 면 전체, 또는 바닥 전체다(GDD 7장).
- 바를 수 있는 바닥과 벽 상자에 `FinishSurface`(MonoBehaviour)를 붙인다. `FinishTarget`(바닥, 벽)을 가진다.
- 처음 마감은 셰이더 `Dosirak/RoomFinish`(`SH_RoomFinish`)를 쓰는 재질 셋(`M_Room_Floor`, `M_Room_Wall`, `M_Room_Ceiling`)이다. 바닥, 왼 벽, 오른 벽, 천장은 주방과 카운터가 한 상자로 이어져 있어, 셰이더가 월드 z(`_Boundary`의 x, 칸막이 벽 가운데인 5m)를 경계로 주방 무늬(`_MapA`)와 카운터 무늬(`_MapB`)를 나눠 그린다. 그래서 상자와 충돌체를 쪼개지 않는다.
  - 무늬는 월드 좌표(m)로 이어지고, 한 장의 크기는 `_SizeA`, `_SizeB`다. 칸막이 벽 두께만큼의 바닥은 문턱 색(`_SillColor`)으로 칠한다. 칸막이 벽을 옮기면 `_Boundary`도 함께 맞춘다. 나무 살처럼 촘촘한 줄무늬는 비스듬히 볼 때 물결무늬가 생겨 `_SoftB`(지금 2)로 멀리서 흐린다.
  - 무늬 그림(`Assets/05. Art/Models/Shell/T_Room_*`)은 `ArtSource/Blend/Environment/_room_textures.py`가 그린다. 색 그림의 알파는 매끄러움이다.
  - 문틀은 `SM_Env_ShopDoorFrame`(`build_shop_doorframe.py`)이고 충돌체가 없다. 씬의 `가게/주방 문틀`이다.
  - 메시는 면마다 머티리얼 슬롯이 나뉜 상자 `SM_Shell_FaceCube`(`Assets/05. Art/Models/Shell/`)다. 슬롯 순서는 +X, -X, +Y, -Y, +Z, -Z이고, 바르면 그 면의 슬롯만 `FinishData.Material`로 바꾼다.
  - 바닥은 윗면만, 벽은 옆면(앞뒤좌우)만 바른다. 벽의 바깥 면도 바를 수 있다.
- 한 면은 같은 종류의 `FinishSurface` 면 중 법선이 같고 같은 평면(오차 `planeTolerance`)에 있는 면을 모두 모은 것이다. 문과 창구로 나뉜 벽 조각도 한 면이 된다. 나중에 가벽도 `FinishSurface`를 붙이면 따로 손대지 않아도 바를 수 있는 면이 된다.
- 바닥재와 벽지는 재료 팩과 같은 구조다. 롤 하나가 낱개 `Item`이고, 봉투는 `Item`과 `PieceContainer`(`takeByHand`)다. 봉투 프리팹은 `P_FinishBag`이다.
  - 낱개의 `ItemData.finish`에 바를 `FinishData`를 넣는다. 이 칸이 있는 낱개만 바를 수 있다. 1팩 개수(`perBag`)가 봉투에 든 개수다(지금 4개).
  - 꺼내기, 손에 최대 3개 들기, 다시 넣기, 봉투째 들기와 내려놓기는 다른 팩과 같다.
  - 씬에 미리 놓아 둔 봉투는 롤을 씬에 미리 넣고 `PieceContainer.startPieces`로 받는다. PC 구매로 꺼낼 때는 `ItemFactory.Create`로 채운다. `P_FinishBag`은 `hidePieces`가 켜져 있어 봉투 안의 롤이 보이지 않는다.
- `PlayerInteractor.PlanPaint`가 왼쪽 클릭의 다른 동작보다 먼저 바르기를 본다. 손에 든 낱개(없으면 든 봉투의 맨 위 낱개)에 `finish`가 있고 `FinishPainter.Preview`가 바를 수 있다고 하면, 그 낱개 하나를 없애고 바른다.
  - 이미 같은 재질인 면을 보면 바르기가 잡히지 않으므로, 원래 왼쪽 클릭 동작(내려놓기 등)을 한다.
  - 다 쓴 봉투는 다른 팩처럼 빈 채로 남는다.
- `FinishPainter`(플레이어)가 면 찾기, 미리보기, 피드백을 맡는다.
  - 미리보기. 바를 면마다 얇은 판(Unity 기본 Quad)을 면에서 `drawOffset`만큼 띄워 새 재질(`PlacementPreview.MakeTransparent`)로 보여 준다. 투명도가 `previewAlphaMin`과 `previewAlpha` 사이를 `pulseSeconds` 주기로 오가며 깜빡여, 지금 어느 면을 겨누는지 알려 준다. 이미 같은 재질이면 보여 주지 않고 바르지도 않는다.
  - 피드백. 바른 면 위에 흰 판을 `flashSeconds` 동안 띄웠다가 흐리게 사라지게 한다.
  - 판은 충돌체가 없어 시선 레이캐스트를 막지 않는다.

---

## 5-4. PC 구매와 택배

GDD 7장 "PC 구매와 택배"의 구조다. 새 인터페이스는 만들지 않는다.

**`ShopItemData` (SO, `Dosirak.Data`)**

| 값 | 뜻 |
|---|---|
| `displayName`, `icon`(Texture2D), `price`, `unlockLevel` | 이름, 아이콘, 하나(기구 1대, 팩 1개, 낱개 1개)의 가격, 해금 레벨(0과 1은 처음부터 열림. `ShopWindow.reputation`의 레벨보다 높으면 잠긴다) |
| `category` | `ShopCategory`. 조리 기구(`Cooking`), 수납(`Storage`), 인테리어, 바닥재와 벽지, 재료. 구매 창의 탭이다. 값은 에셋에 숫자로 저장되므로 바꾸지 않는다(`Cooking` 0은 예전 `Equipment`, `Storage`는 4). 탭 순서는 `PcDesktop`의 분류 목록 순서다 |
| `fixturePrefab` | 기구와 장식. 상자를 풀면 만들 `Movable` 프리팹 |
| `bagBox`, `bagPrefab`, `bagKind`, `fillKind`, `piecePrefab` | 팩으로 파는 것. `bagBox`는 담을 상자 프리팹이고, 나머지는 `ItemFactory.Create`에 그대로 넘겨 팩을 만든다. 한 상자에 `bagsPerBox`(4, 트레이 5, 보울 4)개까지 담는다. `bagBox`를 비우면(`ComesBare`, 쌀 포대) 상자 없이 물건 그대로 한자리에 `bagsPerBox`(5)개까지 위로 쌓여 온다 |
| `piecesPerUnit` | 하나를 사면 오는 물건 수(기본 1). 일회용 보울(`SI_Bowl`)은 20이라 하나(6,000원)에 보울 20개가 오고, 상자 하나에 2개(보울 40개)까지 담긴다. 1보다 크면 상자 패널 이름은 상품 이름 대신 `bagKind` 이름이다 |
| `needsStory` | 켜져 있으면 첫 스토리 전화를 받을 때까지 잠긴다(`StoryGroup.Taken`, `ShopWindow.story`). 단체 도시락 박스(`SI_GroupBox`)만 쓴다 |

- 둘 중 하나만 채운다. `fixturePrefab`이 있으면 기구 상자, 없으면 팩 상자다.
- 팩 상자 값으로 낱개 물건도 판다. 공용 트레이(`SI_GNPan`)는 `bagPrefab` `P_Tool_GNPan`, `bagKind` `ID_GNPan`이고 `fillKind`가 비어 있다. `fillKind`가 비어 있으면 상자 패널 줄은 "팩" 없이 이름만 쓴다. 구매 창 이름은 어느 상품이든 이름만 쓴다.
- 상품 이름이 이미 상자 이름 꼴(`box.title`의 "상자")로 끝나면 `CardboardBox.Describe`가 제목에 "상자"를, 줄에 "팩"을 덧붙이지 않는다. 그래서 "OO 상자 상자"나 "OO 상자 팩"이 되지 않는다.
- 상품 에셋은 `Assets/02. Data/Shop/`, 아이콘은 `Assets/05. Art/Icons/T_Icon_*`에 둔다. 아이콘은 프리팹을 카메라로 찍어 만든다. 같은 종류(소스류 등)는 같은 구도로 찍는다. 물건을 y축 -30도 돌려 눕히고 55도 내려다보는 정사영 카메라로, 물건이 화면에 꽉 차게 찍는다. 아이콘을 찍을 때만 재질 복사본의 반사(Smoothness 0.15, 하이라이트와 환경 반사 끔)를 줄여 색이 하얗게 날아가지 않게 한다.

**런타임 (`Dosirak.Shop`)**
- `Wallet`(씬에 하나). 돈(`startMoney` 인스펙터 값에서 시작), `TrySpend`, 바뀌면 알리는 이벤트. 메인 씬 HUD가 오른쪽 위에 보여 준다.
- `ShopTerminal`(PC). `IInteractable`. E나 왼쪽 클릭(`PlayerInteractor.PlanClickUse`, 냉장고 문과 같이)으로 `PcDesktop.Open`을 부른다.
- `PcDesktop`(PC 화면, 모니터 앞 1mm에 붙인 World Space uGUI 캔버스 1600x960, 0.5m x 0.3m). 바탕화면은 늘 보이고, 클릭 판정(`GraphicRaycaster`)은 쓰는 동안에만 켠다. 열면 `PlayerController.MenuOpen`으로 커서를 풀고, 카메라를 `viewAnchor`(모니터 화면 가운데, 앞이 화면 안쪽) 앞으로 `zoomSeconds` 동안 옮긴다. 거리는 화면 크기(`screenSize`)가 화면의 `fill`(0.85)만큼 차도록 카메라 시야각으로 계산한다. 다 다가가면 클릭 판정을 켠다. 부팅 화면은 없다. 바탕화면의 앱 아이콘은 `ShopWindow.Open(분류 목록)`을 부른다. 앱은 `apps` 목록(버튼, 이름 `LocalizedString`, 분류 목록)이고 위에서부터 재료 상점(재료, `pc.ingredientApp`), 가구 상점(조리 기구, 수납, `pc.shopApp`) 둘이다. 인테리어 상점(인테리어, 바닥재와 벽지, `pc.interiorApp`, 아이콘 `T_UI_App_Interior`)은 튜토리얼 씬에서 뺐다. 상품 데이터와 문자열은 남아 있어, 다시 넣으려면 아이콘 버튼을 만들어 `apps`에 더하면 된다. `CloseMenu`(Esc)와 `Whole`(오른쪽 클릭, 뒤로 가기)은 앱이 열려 있으면 앱을 닫고, 바탕화면이면 클릭 판정을 끄고 카메라를 되돌린다. 나갈 때는 곧바로 `MenuOpen`을 꺼 커서를 잠그고, 대신 `PlayerController.Frozen`을 켜 둔다. `Frozen`이 켜진 동안은 `IsActive`가 거짓이라 시선, 이동, 손 조작이 멈춘다. 다 돌아오면 `Frozen`을 끈다. `PlayerController`는 잠가 두어야 할 때(`lockWanted`) Esc(에디터)나 창 전환으로 커서가 풀리면 창이 포커스를 가진 다음 프레임에 다시 잠근다. Tab으로 푼 것은 그대로 둔다. 카메라 위치는 `PlayerController`가 커서가 풀린 동안 건드리지 않으므로, 끝나면 열기 전 로컬 자리로 되돌린다.
- `ShopWindow`(PC 앱 창, 화면 1600x960 중 아래 작업줄 60을 뺀 전체). 받은 분류만 받은 순서로 탭에 보이고, 왼쪽 `목록`(ScrollRect, `GridLayoutGroup` 3열, 칸 351x216, 늘 보이는 `스크롤바`)에 상품 카드(`cardTemplate`: 아이콘, 이름, 가격, `규격`, `냉장`, 수량 빼기/수/더하기), 오른쪽 `장바구니`(너비 388)에 장바구니 줄(`cartLineTemplate`: 아이콘, 이름, 가격, 수량 빼기/수/더하기, 통째로 빼기), 합계, 구매하기 버튼, 알림을 둔다. 카드의 규격 글은 `ShopItemData.Spec`이 프리팹과 재료 데이터(`ItemData.PerBag`, `RiceStock.Grams`, `OilCan.Liters`, `BagStack.MaxCount`, `Movable.LocalBox`)에서 계산해 따로 적지 않고, `냉장`은 `ShopItemData.NeedsFridge`일 때 켠다. 카드 오른쪽 위의 `재고`(TMP)는 재료 분류의 잠기지 않은 상품에만 켜고, NEW나 구매 수 표가 떠 있으면 `ShowFrames`가 `stockDrop`만큼 내린다. 값은 `Open`과 `Purchase`에서 `ShopStock.Count`(상태 없는 도우미)가 씬의 `Item`을 한 번 훑고 `DeliveryZone.Waiting`을 더해 센다. 단위 글은 `ShopStock.Label`이 `shop.stock.*` 키로 만든다. 판, 버튼, 스크롤바 그림은 `T_UI_Shop_*`이고 `ArtSource/Scripts/make_shop_ui.py`로 다시 만든다. 그림에 그림자 여백이 있어 판은 뿌리보다 넓힌 자식 `바탕`에 그린다. 카드와 줄의 -, +는 모두 `Change`로 장바구니 개수를 바로 바꾸고, 카드와 줄의 글은 장바구니에서 읽는다(`ShowCount`). 개수만 바뀌면 줄을 다시 만들지 않는다. 장바구니는 앱이 넘긴 분류 목록을 열쇠로 앱마다 따로 두고, 창을 닫아도 남는다. 구매하기는 합계로 `Wallet.TrySpend`가 되면 줄마다 상자 수만큼 `DeliveryZone.Order(상품, 상자에 담을 개수)`를 같은 프레임에 불러 모두 같은 도착 시간을 받는다. 기구는 하나에 한 상자, 팩과 낱개는 `bagsPerBox`개씩 나눠 담고 남는 만큼 상자를 하나 더 보낸다. 두 목록의 ScrollRect는 `Clamped`라 끝에서 더 굴려도 넘어가지 않는다. 카드와 줄을 다시 만들 때는 먼저 꺼서(`SetActive(false)`) 배치에서 바로 빠지게 한 뒤 지운다.
- `DeliveryZone`(뒷마당). 주문(상품과 담을 개수)을 줄에 넣고 `deliverySeconds` 뒤에 빈 칸(`slots` 자리 목록)에 상자를 만든다. 빈 칸이 없으면 날 때까지 기다린다. 칸은 그 자리에 다른 충돌체가 없으면 빈 것으로 본다.
- 팩 상자는 기존 `CardboardBox`로 만든 프리팹이다. 팩 모양에 따라 나눈다. 납작한 팩(재료)은 `P_DeliveryBox_Flat`(2줄 2층), 롤이 서 있는 봉투(바닥재와 벽지)는 `P_DeliveryBox_Tall`(4줄 1층). 햄 캔(`P_Pack_HamCan`, `PieceContainer.hidePieces`로 안의 햄을 숨긴다)은 `P_DeliveryBox_Can`(`BoxModel.size` 0.135 x 0.222 x 0.44, 4줄 1층). 얇은 팩(계란지단, 김치, 양배추 샐러드, 무말랭이, 마카로니 샐러드)은 `P_DeliveryBox_Thin`(`BoxModel.size` 0.2475 x 0.14 x 0.4015, 2줄 2층, `floorHeight` 0.006, `layerHeight` 0.029, `rowSpacing` 0.187)이다. 팩(데이터 크기 0.75배, 0.2025 x 0.0282 x 0.165) 넷 위로 상자 높이의 절반쯤이 빈다. 꼭 맞던 상자(0.225 x 0.07 x 0.365)가 너무 낮고 좁아 보여 키웠다. `CardboardBox.Init`으로 내용물(`ShopItemData`의 팩 값과 개수)을 받아 `Start`에서 채운다. `Movable`(`Pack`, `placeWithHand`)이라 오른쪽 클릭으로 통째로 들고 왼쪽 클릭이나 오른쪽 클릭으로 놓는다.
- 기구 상자는 `DeliveryBox`(`P_DeliveryBox_Fixture`)다. 상품 크기에 맞춰 상자 크기를 바꾼다. `IInteractable`의 `Use`는 아무것도 하지 않고, `PlayerInteractor`가 E 입력에서 `DeliveryBox`를 보면 `Unpack`(상자를 없애고 그 자리에 기구를 만듦)한 기구를 `FixtureCarrier.PickUp`에 넘긴다. 취소하면 `FixtureCarrier`가 원래 자리, 곧 상자가 있던 자리에 놓는다.
- 상자 모양은 `BoxModel`(`Dosirak.Shop`)이 `size`에 맞춰 코드로 만든다. 몸통, 위 이음매를 따라 끝면으로 내려오는 테이프, 긴 옆면 두 곳 오른쪽 아래의 취급주의 인쇄, 경첩에 달린 윗날개 네 장이다. 긴 바깥 날개 둘(`LeftFlap`, `RightFlap`)은 긴 벽 위에, 짧은 안쪽 날개 둘(`FrontFlap`, `BackFlap`)은 두께 하나만큼 낮은 짧은 벽 위에 얹혀 긴 날개 밑에 접힌다. 짧은 날개는 `w/2` 깊이라 긴 상자는 가운데가 빈다. 테이프는 날개 끝면에도 이어 붙인다. UV는 미터를 `textureMeters`로 나눈 값이라 상자 크기가 바뀌어도 종이 결과 테이프 폭이 그대로이고, 인쇄도 실제 크기(`markSize`, 약 12cm)를 지킨다. 팩 상자(`Flat` 0.35x0.20x0.55, `Tall` 0.43x0.31x0.53)는 `partColliders`로 벽과 바닥과 날개에 충돌체를 단다. 기구 상자는 `DeliveryBox.Init`이 상품 크기로 `BoxModel.Build`를 부르고, 날개는 열리지 않는다(E로 바로 풂). 머티리얼은 `M_Pack_Cardboard`, `M_Pack_Tape`, `M_Pack_FragileMark`(알파 클립)다.
- 상자 면에는 아이콘을 붙이지 않는다. 내용물은 `IInfoSource`로 설명 패널에 보인다.
- `CardboardBox`는 `BoxModel`이 있으면 그 날개를 쓴다(PoC 상자는 인스펙터 날개 그대로). 날개 쌍마다 0~1 진행값을 두고, 열 때는 긴 날개를 다 연 뒤 짧은 날개를, 닫을 때는 짧은 날개를 다 닫은 뒤 긴 날개를 `openSeconds`(쌍마다 0.38초) 동안 움직인다. 각도는 진행값을 이즈인(여는 쪽 t제곱, 닫는 쪽 1-(1-t)제곱)으로 바꾼 값이고, 도중에 방향을 바꾸면 같은 각도에서 이어지게 진행값을 바꾼다.

**놓을 수 없는 자리 표시**
- `PlaceSurface`의 `TryGetPose`, `TryGetGridPose`, `TryGetWallPose`는 겹쳐서 놓지 못할 때도 마지막으로 계산한 자리를 `pose`에 넣어 돌려준다. 면을 못 찾았거나 면보다 커서 자리를 계산하지 못했으면 `pose`는 기본값이다.
- `FixtureCarrier.Tick`은 놓지 못해도 자리가 계산됐으면 `PlacementPreview.Show(target, pose, blocked: true)`로 빨간 미리보기를 보인다. 색은 `PlacementPreview.blockedColor` 인스펙터 값이다.
- 통째로 든 것(`Pack` 기구와 `HeldWhole` 물건)으로 놓는 면이 아닌 다른 물건이나 기구(워머, 화분 등)를 가리키면, `PlaceSurface.FindBehind`가 시선을 그 물건과 기구(`Item`, `Movable`) 너머로 이어 처음 만나는 놓는 면(벽 제외)을 찾는다. 그 면에 `TryGetPose(..., blockedAt: 시선이 그 물건에 맞은 점)`로 자리를 구한다. 그 점 바로 아래 면 자리에서 맞은 면의 법선(`blockedNormal`, 수평 성분) 방향으로 `pullStep`(0.02m)씩 물러나며 겹치지 않는 첫 자리를 찾고, 그 사이를 반씩 좁힌 뒤 겹침 여유(`overlapMargin`)만큼 더 물러나 딱 붙인다. 윗면을 가리켰으면(법선이 위) 바닥을 가리켰을 때처럼 그 점 아래 자리에서 `PushOut`으로 겹친 만큼만 가장 얕은 쪽으로 밀어 맞닿게 한다. 그것으로 풀리지 않거나 법선이 없으면 보는 쪽(시선의 수평 반대 방향)으로 물러난다. 예전에는 윗면을 가리키면 앞면을 뺀 가까운 옆면 쪽으로 물러나 붙이고 줄을 맞췄는데(`NearFaces`, `frontDot`, `Align`), 팩 윗면을 살짝 가리켜도 옆으로 착 붙어 뺐다. 든 물건 바닥 윤곽 대각선만큼 물러나도 빈자리가 없거나 밀린 자리가 면 밖이면, 그 점 아래 자리에 가린 물건과 겹친 빨간 미리보기로 보이고 놓지 못한다. 벽처럼 물건이 아닌 것에 먼저 막히면 미리보기를 숨긴다.
  - `FindBehind`가 면을 못 찾았거나 찾은 면에 자리를 구하지 못했고(냉장고 문을 가리키면 그 뒤 안쪽 선반이 잡히지만 맞은 점이 선반 위가 아니다), 시선이 기구(`Movable`)의 놓는 면이 아닌 충돌체(냉장고 안 뒷벽, 천장, 바깥 옆면, 문)나 가게 벽(`Wall` 면, 벽 장식이 아닌 것을 들었을 때는 놓는 면으로 보지 않는다)에 맞았으면, `PlaceSurface.FindBelow`가 맞은 점에서 벽 바깥쪽으로 든 물건 바닥 윤곽의 짧은 변 절반만큼 떨어진 점에서 아래로 시선을 쏴 처음 만나는 놓는 면(안쪽이면 선반, 바깥이면 바닥)을 찾는다. 그 점에서 아래로 쏜 시선으로 `TryGetPose`를 불러 바닥을 겨눈 것처럼 옆으로 밀어 붙인다(구석이면 두 벽에). 옆으로 밀어 풀지 못하면 맞은 면의 법선 쪽으로 물러나 붙인다. 선반과 뒷벽 사이 틈으로 빠져 아래 칸에 놓이지 않도록 떨어뜨려 쏜다.
  - 쌓기. `FixtureCarrier`는 택배 상자(`CardboardBox`)를 들고 놓인 택배 상자의 윗면(법선이 위)을 가리키면, `PlayerInteractor`는 쌀 포대(`StackTop`)를 들고 놓인 쌀 포대의 윗면을 가리키면 `PlaceSurface.TryGetStackPose`로 아래 것의 `LocalBox` 윗면 가운데에 아래 것과 같은 방향으로 올린다. 택배 상자는 긴 쪽끼리 나란하도록 필요하면 90도 돌려 올린다(`StackTurn`). 든 상자의 바닥 넓이(`BoxModel.Size`의 x 곱하기 z)가 아래 상자보다 크면 `FitsOn`이 막아 빨간 미리보기로만 보인다. 올린 자리가 다른 충돌체와 겹치면(`stackMargin` 0.002m만큼 줄여 검사) 그 자리를 빨간 미리보기로 보인다. 아래 상자를 들면 `FixtureCarrier`가 위에 쌓인 것을 함께 들고, 아래 포대를 들면 `StackTop`이 함께 든다.
  - `PlayerInteractor`는 든 물건으로 할 수 있는 다른 손 동작(넣기, 버리기, 칸 미리보기 등)이 없을 때만 빨간 미리보기를 띄운다(`blockedPlace`).
- 그리드로 놓는 것(가구, 깔개, 벽 장식)은 손에 보이지 않으므로, 자리를 계산하지 못했을 때도(허공, 면 밖) `FixtureCarrier.AimPose`가 정한 시선 끝 자리에 빨간 미리보기를 보인다. 시선이 `reach` 안에서 발밑 높이 평면에 닿으면 그 점, 아니면 시선 끝 바로 아래 발밑 높이다. 벽 장식은 시선 끝에 띄워 플레이어 쪽을 보게 한다.
- 가구와 깔개는 시선이 바닥에 닿지 않으면 `FixtureCarrier.AimPoint`(시선 끝 아래 발밑 높이 점, 벽처럼 막는 것이 있으면 그 앞까지)의 `aimDropHeight` 위에서 아래로 시선을 쏴 바닥을 찾고, 찾으면 그 시선으로 `TryGetGridPose`를 불러 놓을 자리를 정한다.

---

## 5-5. 손님 루프와 주문 [초안]

모두 `Dosirak.Orders`다. 새 인터페이스는 없고, 새 SO 종류 `CustomerFlowData`를 더했다. PoC 씬의 `Customer`(`BagContainer`를 받는 옛 손님)는 건드리지 않는다.

- `CustomerSpawner`(씬에 하나). `CustomerFlowData`, 씬의 빈 점 둘(등장 `spawnPoint`, 퇴장 `exitPoint`), 포장 줄 `CounterLane` 목록(`lanes`)을 가진다. `BusinessDay.Opened`에 `CustomerFlowData.PlanDay(며칠째, 지금 게임 분, ...)`로 그날 주문 계획(`PlannedOrder` 목록. 시각 `Minutes`, 배달 여부 `Delivery`, 메뉴 `Menus`)을 이른 순으로 세운다. `PlanDay`는 건수를 뽑고(2일차는 `secondDayOrders`), 건마다 `RollMenuCount()`(`menuCountWeights` 가중치로 1~3개, 상한 `MaxMenusPerOrder`)로 개수를 정해 메뉴마다 메뉴 가중치로 뽑는다(같은 메뉴가 겹칠 수 있다). 여는 시각부터 `lastOrderHour`까지를 건수만큼 똑같은 칸으로 나눠 칸마다 한 건을 두고, 칸 안의 자리는 바닥을 높인 정규분포(`RollInSlot`, `slotPeak`, `slotSpread`)로 뽑는다. 첫 칸은 방문 손님이고 `firstGuestWithinMinutes` 안에 온다. 나머지 중 건수 x `deliveryShare`(반올림)건을 서로 붙지 않게 무작위로 배달로 정한다. `overlapFromDay`일차 전에는 앞 건과 `maxOrderGapMinutes`(게임 90분) 넘게 벌어진 건을 그만큼만 떨어지게 당긴다. `overlapFromDay`(3)일차부터는 이렇게 나눈 건이 모두 방문 손님이고, `AddDeliveries`가 배달 `dailyDeliveries`(3~4)건을 칸과 상관없이 하루에 고루 흩어 더한다. 배달끼리는 `deliveryGapSeconds`(현실 30초) 넘게 떨어진다. 시각이 된 방문 손님 건은 `Accepting`이고 빈자리가 있는 줄이 있을 때 만든다. 손님은 빈자리가 있는 줄 중 가장 짧은 줄(같으면 무작위)에 넣는다. 와 있는 손님은 `Customers`로 모두 볼 수 있다. 시각이 된 배달 건은 `TryTakeDelivery`로 포스기가 꺼내 간다. 개발자 패널의 손님과 배달 버튼은 계획과 상관없이 `RollOrder()`(개수는 `RollMenuCount()`)로 한 건을 더 만든다.
- `CounterLane`(카운터 줄 하나, 빈 오브젝트). 줄 자리 점 목록(`spots`, 첫 칸이 카운터 바로 앞, 앞 방향이 카운터 쪽)과 상판 위 봉투 놓을 자리(`dropZone` 점과 `dropSize` 크기, 충돌체는 두지 않는다)를 가진다. `Join`으로 손님을 맨 뒤 자리에 세우고(`OrderCustomer.MoveTo`), 손님이 떠나기 시작하면(`OrderCustomer.Departing`) 줄에서 빼고 `stepUpDelay`초 뒤 남은 손님을 한 칸씩 앞 자리로 옮긴다. 매 프레임 맨 앞 손님이 첫 자리에 서 있으면(`IsStanding`) 봉투 놓을 자리 상자 안에서 손에 들리지 않고 아무 데도 넣지 않은 `TakeoutBag`을 찾아 `OrderCustomer.Receive`로 넘긴다. `Clear`는 줄을 비운다(다음 날). `TrySnap(놓을 자리, 든 물건)`은 그 점이 봉투 놓을 자리 상자에서 `snapMargin`(0.12m) 안이고 높이 차이가 `snapHeight`(0.05m) 안이며 자리에 다른 물건이 없으면 가로 자리만 상자 가운데로 바꾼 점을 준다. `PlayerInteractor`는 `TakeoutBag`을 통째로 들고 놓을 자리를 구했을 때 `dropLanes`의 줄마다 이것을 물어, 충돌 상자 가운데가 자리 가운데에 오도록 실루엣과 놓는 자리를 옮긴다. 방향은 바꾸지 않는다. 배달 줄은 `beside`(앞 손님 옆에 설 수 있는 이웃 줄)를 두고, 뒤 기사의 봉투가 먼저 나오면 `StandFor`가 비어 있는 옆자리를 찾아 `OrderCustomer.ReadyBag`과 함께 알려 준다. 아직 오지 않은 기사의 봉투가 완성돼 있으면 `HurryRider`가 `CustomerFlowData.earlyRider`(10~15초) 뒤로 출발을 앞당긴다.
- `OrderCustomer`(손님 프리팹 인스턴스에 스포너가 붙인다). 등장 점에서 줄 자리까지 2차 베지어 곡선으로 걸어가며 진행 방향으로 부드럽게 돌고(`turnSpeed`), 도착하면 카운터 쪽(`counterPoint`의 앞 방향)으로 돌아 선다. 선 뒤부터 기다리는 시간(`waitBase + waitPerMenu x 메뉴 수`)이 줄어든다. 완성 메뉴(`RiceBowl.Menu`)가 하나라도 남은 주문과 맞는 `TakeoutBag`을 받으면 맞는 메뉴를 주문에서 지우고 봉투를 없앤다. 주문이 다 비면 `Lingering` 단계로 `leaveDelay`(1초) 동안 선 채로 있다가 떠나고(이 동안은 더 받지 않는다), 시간이 다 되면 바로 떠난다. 떠날 때는 선 채로 `turnAwaySpeed`로 재빨리 돌아서다가, 돌아야 할 각도의 `walkStartTurnRatio`(0.45)만큼 돌면 걷기 동작을 켜고 퇴장 점을 향한 곡선을 걷기 시작한다. 걷는 동안에도 진행 방향을 볼 때까지는 `turnAwaySpeed`로 마저 돌고, 그 뒤로는 `turnSpeed`로 곡선을 따른다. 끝까지 걸어가면 사라진다. 베지어의 매개변수는 길이와 비례하지 않으므로, 매 프레임 그 자리 접선 길이로 나눠 매개변수를 늘린다. 그래서 곡선 어디서나 실제 걸음 속도가 `walkSpeed`로 같다. 걷기 상태의 재생 빠르기는 애니메이터 `WalkRate`(현재 걸음 속도 / `walkClipSpeed`)로 매 프레임 맞춘다. `walkClipSpeed`는 걷기 클립의 루트 이동 속도(`averageSpeed` 1.73)에 캐릭터 크기(`humanScale` 1.101)를 곱한 1.91m/s다. 그래서 감속할 때도 발이 바닥에서 미끄러지지 않는다. 클립을 바꾸면 이 값도 다시 잰다. 곡선의 조절점은 도착 점에서 카운터 반대쪽(바깥)으로 `approachDepth`만큼 떨어진 점이라, 들어올 때는 정면에서 다가오고 나갈 때는 정면으로 물러나며 휜다. 이동은 코드로 위치를 옮기고 애니메이터의 루트 모션은 쓰지 않는다(`AC_Customer`의 `Moving`으로 걷기와 서기를 바꾼다).
- `OrderPanel`(손님 머리 위 월드 캔버스). 메뉴 칸(아이콘, 메뉴 이름)을 주문 수만큼(최대 3) 가로로 늘어놓고, 맨 아래에 원형 게이지와 남은 시간("1:35")을 하나만 둔다. 게이지 색은 `TimeColors`(직렬화 클래스, 남은 비율 0.7, 0.5, 0.3, 0.15를 기준으로 초록, 연초록, 노랑, 주황, 빨강)가 고른다. 매 프레임 플레이어 카메라를 바라본다. 창 위 벽과 블라인드에 가리지 않게, 붙을 때 모든 그래픽과 글자 재질을 `unity_GUIZTestMode`가 Always인 사본으로 바꿔 깊이 검사 없이 그린다. 사본은 원래 재질마다 하나만 만들어 패널끼리 함께 쓴다. 도메인을 다시 읽지 않고 플레이를 다시 시작하면 지난번 사본이 지워진 채 캐시에 남으므로, 지워진 사본은 새로 만든다. 칸 견본에도 적용해 복제한 칸이 물려받는다.
- `FryerOil`은 전원 표시등(`lampRenderer`의 `lampMaterialIndex` 칸, `M_LED_Red`)을 Awake에서 이 튀김기만의 재질 사본으로 바꾸고 발광을 켠다. 켜면 `lampOnBase`와 HDR 발광 `lampOnGlow`, 끄면 `lampOffBase`와 발광 없음이다. 같은 재질을 쓰는 워머와 슬라이서 표시등은 그대로다.
- `RiceBowl`과 `SquareLunchbox`는 설명 패널 밥 줄에 `riceIcon`(`T_Icon_Rice`)을 붙인다.
- `SquareLunchbox`의 뚜껑과 소스는 `RiceBowl`과 같은 방식이다. `menus`(메인은 `MD_DonkatsuLunchbox`, 재료 상단 반찬 4종과 반달 돈까스, 함박 스테이크, 치킨 가라아게, 소스 `ID_WesternSauce`)에서 밥이 있고 담긴 반찬과 메인 칸 튀김 종류가 `steps`와 똑같은 메뉴를 찾는다(`FindMenu`). 그런 메뉴가 있을 때만 겹치지 않은 뚜껑 하나(`lidKind`, `ID_PackLunchboxLid`, `P_Pack_LunchboxLid`, `TrayNest` 0.006 / 40)를 받아 `lidPosition`에 두고 `Menu`를 정하며 `MenuTemperature`를 1부터 다시 시작한다. 덮은 뒤에는 `Menu.Sauce` 낱개 하나만 받아 `saucePosition`에 `sauceYaw`만큼 돌려 두고 자식 `sauceTape`("소스 테이프", `SM_Pack_LunchboxSauceTape`)를 켠다. 테이프는 돌리지 않는다. 메시가 용기 짧은 쪽(로컬 z)을 따라 옆면 중간에서 뚜껑과 소스 위를 지나 반대편 옆면 중간까지 가는 띠라서다. `PlayerInteractor`는 뚜껑을 든 채 보면 `hint.closeLid`로 덮고, 뚜껑을 덮은 도시락에 낱개를 얹는 안내는 `hint.putOn`이다. 봉투, 손님 주문, 상함(`Spoilage`)은 아직 `RiceBowl.Menu`만 본다. 새 인터페이스와 SO 종류는 없다.
- `SquareLunchbox.mains`는 하단 오른쪽 메인 칸의 자리 목록이다. 자리마다 넣을 수 있는 튀김 종류(`kind`)와 놓이는 자리(`position`), 방향(`rotation`, 오일러 각), 크기 배율(`scale`)을 든다. 튀김을 받으면 그 종류의 빈 자리에 그대로 놓는다. 넣는 순서와 상관없이 자리가 정해져 있다. 지금은 반달 돈까스(안쪽 벽에 기대어 30도 눕혀 세움), 함박 스테이크(뚜껑 천장 4.9cm 밑에 들어가게 수직에서 48도로 세우고 위에서 37도 돌려 칸 오른쪽에 기댐), 치킨 가라아게(왼쪽 아래 빈자리) 세 자리다. 넓은 면이 칸 앞쪽을 본다. 돈까스는 반달의 둥근 쪽이 위로 가게 (0, 90, 60), 함박은 (0, 307, 318)이다. 예전의 `cutletKind`와 `toppingKind`(돈까스 위에 가라아게를 얹는 방식)는 이 목록으로 바뀌었다. 설명 패널에는 자리 순서대로 튀김마다 한 줄씩 보인다.
- 뚜껑을 덮기 전 `SquareLunchbox`는 메인 칸 튀김 중 가장 식은 것(`Coldest`)의 체온계를 보인다. 그 튀김이 얼면(`Item.Frozen`) 메인 칸의 다른 튀김에도 `Item.Freeze()`를 불러 함께 얼린다. 얼어붙은 튀김이 있으면 뚜껑을 받지 않는다. 뚜껑을 덮을 때 `MenuTemperature`는 가장 식은 튀김의 온도에서 시작하고, 이미 1보다 낮으면 유지 시간을 건너뛴다. `Item.Freeze()`는 온도를 0으로 맞춘다.
- `SquareLunchbox.sides`는 상단 반찬 칸 목록이다. 칸마다 넣을 수 있는 낱개 종류(`kind`)와 넣으면 켜지는 칸 모양(`shape`, 원점은 용기 원점)을 든다. 낱개를 받으면 그 종류의 빈 칸을 찾아 낱개를 숨기고 칸 모양을 켠다. 설명 패널에는 칸마다 줄을 두지 않고 채운 칸 수를 한 줄(`lunchbox.sides` "기본 반찬", 값 "3/4", 아이콘은 처음 채운 칸의 반찬)로 보인다. 지금은 양배추 샐러드(`샐러드`, 상단 오른쪽 끝), 김치(`김치`, 상단 오른쪽 가운데), 무말랭이(`무말랭이`, 상단 왼쪽 가운데) 세 칸이다. 왼쪽은 밥 칸 쪽(용기 로컬 +x)이다. 반찬을 더하면 이 목록에 칸을 하나 더한다.
- `RiceBowl.MenuTemperature`(완성 메뉴 온도). 뚜껑을 덮어 `Menu`가 정해지면 `Menu.Steps` 중 `UsesTemperature`인 것의 가장 긴 `HoldSeconds`와 그 재료의 `CoolPerSecond`로 1부터 다시 시작한다. 담긴 재료 `Item`의 온도는 쓰지 않는다. 보울 `Item.KeepWarm`이 켜져 있으면 식지 않는다. `Describe`가 `SetThermometer(MenuTemperature, false)`로 체온계를 붙인다. 뚜껑을 덮기 전에는 얹은 치킨(`UsesTemperature`)의 온도로 붙인다.
- 설명 패널 체온계(`InfoPanel`의 `체온계`)는 회색 `관` 바탕, 그 안의 Filled 이미지 `눈금`(`T_UI_ThermoGradient`, 10%까지 파랑, 30% 흰색, 60%부터 빨강)과 30% 높이의 `기준선`, 맨 위에 `틀`(`T_UI_Thermometer`) 순으로 그린다. `틀`은 사용자가 준 체온계 그림에서 관 안쪽만 투명하게 뚫고 아래 원을 파랗게 칠한 것이다. `관`은 그 구멍 뒤, 관 안쪽 위 끝부터 원과 만나는 곳까지라 0%면 관만 비고 원은 그대로 파랗다.
- `CustomerSpawner`는 손님을 만들 때마다 그날 몇 번째인지(`OrderCustomer.Number`, `DayStarted`에 0부터 다시)를 붙이고, 주문을 정한 직후 `Spawned(손님)`을 낸다.
- `OrderBoard`(주문 내역 모니터 화면, 모니터 화면 앞 1mm에 붙인 World Space uGUI 캔버스 1600x900. 벽걸이 0.70m, 탁상용 0.60m 너비에 맞춰 크기만 다르다). `CustomerSpawner.Spawned`로 손님을 모으고, 떠나면(`Left`) 뺀다. 다음 날로 넘어가며 지워진 손님은 알림 없이 사라지므로 매 프레임 지워진 것을 걷어 낸다. 기다리는(`IsWaiting`) 손님만 한 줄에 `columns`(3)명씩 칸으로 보인다. 칸은 처음에 칸 견본(`cardTemplate`)을 `columns` x 2개(지금 줄과 다음 줄) 복제해 두고, 보일 손님 목록이 바뀌거나 주문이 바뀌면(`OrderChanged`) 다시 채운다. 칸에는 주문 번호, 남은 시간(색은 `OrderPanel`과 같은 `TimeColors`), 남은 메뉴 줄(메뉴 하나에 한 줄, 아이콘과 이름)이 있다. `Scroll(+1/-1)`로 한 줄씩 넘기며, 다음 줄이 있으면 칸 높이를 `fullHeight`에서 `peekHeight`로 줄여 다음 줄 윗부분이 밑에 걸쳐 보이고, 줄이 둘 이상일 때만 오른쪽에 스크롤 막대를 보인다.
- `OrderMonitor`(주문 내역 모니터, `IInteractable`). E나 왼쪽 클릭(`PlayerInteractor.PlanClickUse`)으로 `PcDesktop`과 같은 방식으로 카메라를 `viewAnchor` 앞으로 옮긴다. 커서는 풀지 않고 `PlayerController.Frozen`만 켠다. 다 다가간 뒤 `Use`, `Hand`, `Whole`, `CloseMenu` 중 하나로 되돌아가고, 다 돌아오면 `Frozen`을 끈다. 휠(`ScrollScreen`)은 다가가 있을 때나, 조작 중에 `PlayerInteractor.Target`이 이 모니터일 때 `OrderBoard.Scroll`로 넘긴다(아래로 굴리면 다음 줄). 탁상용은 `Movable`을 가져 건설 모드에서 옮기고, 벽걸이는 옮기지 않는다. 다가가 있는 동안(`IsViewing`) `KeyGuide`가 오른쪽 아래 칩을 `monitorRow`(휠 `guide.scrollOrders`, E와 Esc `guide.leaveMonitor`)로 바꿔 보인다. 휠 칩은 `InfoPanel.mouseWheel`(`T_UI_MouseWheel`) 그림이다.
- 방문 손님과 기사는 손에서 바로 받지 않는다(`OrderCustomer.CanReceive(Item)`이 단체 손님에게만 참이다). 봉투는 줄의 봉투 놓을 자리에 내려놓으면 `CounterLane`이 `OrderCustomer.Receive`를 부른다.
- 줄을 옮길 때는 `OrderCustomer.MoveTo(자리)`를 부른다. 아직 처음 걸어오는 중이면 새 자리로 곡선을 다시 잡고, 이미 서서 기다리던 손님은 지금 자리에서 새 자리까지 직선에 가까운 곡선으로 걸어간 뒤 다시 카운터 쪽으로 돈다. 남은 시간은 처음 자리에 선 순간부터 걷는 동안에도 흐른다. `IsWaiting`은 처음 선 뒤부터 떠나기 전까지(걸어 나오는 중 포함) 참이고, `IsStanding`은 자리에 서 있을 때만 참이다. 떠날 때는 나가는 쪽으로 `leaveSideStep`만큼 비킨 조절점을 잡아 뒷사람을 뚫고 지나가지 않는다.
- `OrderCustomer.CanReceive`는 기다리는 동안 어떤 봉투(`TakeoutBag`)든 받는다. `Receive`가 봉투 안 완성 메뉴(`TakeoutBag.TryGetMenu`로 읽는 `RiceBowl`이나 `SquareLunchbox`의 `Menu`, `MenuTemperature`)를 온도 높은 순으로 주문에 하나씩 맞춘다. 다 맞으면 주문한 메뉴마다 `Served`를 내고, 맞춘 것 중 `HasMenuTemperature`이면서 `MenuTemperature`가 `CustomerFlowData.ColdLimit`(0.3, 체온계 기준선) 아래인 것이 있으면 `ServeResult.Cold`, 아니면 `Success`다. 하나라도 못 맞추면 `Served` 없이 `Wrong`이다. 어느 경우든 봉투는 없애고 주문을 비운 뒤 `leaveDelay`만큼 서 있다가 떠난다. 시간이 다 되면 `TimedOut`으로 바로 떠난다. 결과는 `OrderCustomer.Finished(손님, ServeResult)` 한 번과 `Result`로 알린다.
- `ShopReputation`(씬에 하나, `가게 운영`). 별점(`Rating`, `startRating` 3, 0 ~ `maxRating` 5)과 가게 레벨(`Level`, `Exp`, `ExpToNext`는 레벨 1에서 `firstLevelCustomers` 10, 그 뒤로 `secondLevelCustomers` 35 + `levelStep` 5 x (레벨-2))을 든다. `CustomerSpawner`가 손님마다 `Finished`를 `Record`에 잇는다. `Success`면 `successGain`(0.02)만큼 올리고, 그 밖은 `failPenalty`(0.2)만큼 깎는다. `Success`와 `Cold`는 경험치 1을 더한다. 경험치만으로는 `levelBeforeStory`(2)를 넘지 못하고, 스토리 단체를 배달한 `RecordStory`만 넘긴다. 첫 배달 전인데 이 레벨을 넘은 예전 저장은 `Restore`가 낮춘다. 바뀌면 `Changed`를 낸다. 아직 저장하지 않는다.

**배달 앱 주문 [초안]** 새 인터페이스와 새 SO 종류는 없다. `CustomerFlowData`에 배달 수치를 더했다.

- `PosTerminal`(카운터 포스기, `Dosirak.Orders`). 모델 `SM_Equip_Pos`, 화면 앞에 붙인 World Space uGUI 캔버스(1024x736, 화면 0.4m 너비. 루트를 1.4배로 키워 모델, 화면, 버튼 판정이 함께 크다)에 기본 화면 그림(`T_UI_PosHome`)과 주문 팝업(`popup`)이 있다. `BusinessDay.Opened`에 주문 차례를 시작한다. `Accepting`이고 팝업이 없고 `CustomerSpawner.RiderRoom`이 참일 때 `CustomerSpawner.TryTakeDelivery`로 시각이 된 배달 건을 꺼내 `Ring(메뉴)`로 띄운다. `DayStarted`에 차례를 멈추고 팝업을 닫는다.
  - `Ring()`은 인스펙터 목록 `apps`(`DeliveryApp`. 이름 `LocalizedString`, 머리 띠 색, 주문 소리)에서 하나를 고르고 받은 메뉴로 팝업을 채운다. 메뉴 없이 부르는 `Ring()`(개발자 패널)은 `CustomerFlowData.RollOrder()`로 뽑는다. 소리는 포스기의 `AudioSource`(3D, 4~30m 선형 감쇠)로 한 번 끝까지 울리고 앱마다 `ringGap`초(루팡이츠 0.8초) 쉰 뒤 다시 울린다. 팝업이 닫히면 다음 소리만 멈추고 울리던 소리는 끊지 않는다. 개발자 패널의 배달 손님 입장 버튼도 `Ring()`을 부른다.
  - 화면 앞으로 다가가는 시점 전환은 없다. 팝업의 `Accept`, `Reject` 버튼 오브젝트에 `PosButton`(`IInteractable`)과 버튼 넓이의 `BoxCollider`(화면 앞 1~6mm)가 붙어 있어, 에임으로 보고 E나 왼쪽 클릭(`PlayerInteractor.PlanClickUse`)으로 `PosTerminal.Accept`, `Reject`를 부른다. 안내 글자는 `pos.accept`, `pos.reject`이고 팝업이 없으면 버튼째 꺼져 조준되지 않는다. `PosButton`은 `PlayerInteractor.Target`이 자기 오브젝트이면 `hoverScale`(1.12배)과 `hoverColor`로 바탕을 따라가게 하고, 누르면 `pressScale`(0.92배)에서 다시 따라간다. 남은 수락 시간 막대(`timeBar`)는 Filled 대신 `T_UI_PosBar`(둥근 9분할 그림) Sliced 그림이고, 바탕 안에서 오른쪽 앵커(`anchorMax.x`)를 남은 비율로 옮겨 양끝 모양이 늘어나지 않는다. 버튼보다 뒤에 있도록 포스기 충돌체는 받침(루트 `BoxCollider`)과 기울어진 몸통(`화면 시점/몸통 충돌`)으로 나눴다.
  - 수락(`Accept`)은 `CustomerSpawner.SpawnRider(메뉴, CustomerFlowData.RiderDispatchSeconds(메뉴 수, BusinessDay.SecondsLeft), 앱 순서 번호)`로 기사를 만들고, 그 번호로 영수증(`P_Pack_Receipt`)을 만든다. 영수증은 받침 속에 숨어 있다가 `receiptSlot`(받침 앞면 구멍)에서 `printSeconds`(1초) 동안 밀려 나오고, `dropSeconds`(0.18초) 만에 떨어져 `receiptOut` 자리에 `Item.PlaceAt`으로 놓인다. 놓이기 전에는 집지 못한다. 앞서 나온 영수증이 그 자리에 남아 있으면 0.8mm씩 위에 겹친다. 거절(`Reject`)은 닫기만 한다. `acceptSeconds`(40초)가 지나면 놓침(`Miss`)이라 `ShopReputation.RecordMissed()`로 실패 한 번만큼 깎고 `RewardPopup.ShowAt(popupAnchor 자리, 0)`으로 깎인 별점을 띄운다.
- `CustomerSpawner.SpawnRider`는 `RiderPrefabs`(비어 있으면 손님 모습) 중 그 앱에서 일하는(`RiderTrip.WorksFor`) 것 하나로 `OrderCustomer`를 만들어 `BeginDelivery`로 시작하고 배달 칸 줄(`deliveryLane`)에 세운다. 번호(`Number`)는 그날 배달 주문 순서(`DayStarted`에 0부터)이고 영수증 번호와 같다. 방문 손님과 같은 `Enter`로 머리 위 패널, 장부, 별점에 잇는다. `SpawnNow()`는 개발자 패널용으로, 손님을 받지 않는 중이어도 빈 포장 줄이 있으면 손님 한 명을 바로 들인다.
- 기사는 문 닫기 전에 도착한다. `CustomerFlowData.PlanDay`가 배차와 걷는 시간(`riderWalkSeconds` 6초)을 더해 닫는 시각을 넘길 늦은 건은 배달로 뽑지 않는다. 수락이 늦어 넘기면 `RiderDispatchSeconds(메뉴 수, 남은 초)`가 배차를 남은 시간의 75~100%로 줄인다(`lateRiderSpread` 0.25). `TryTakeDelivery`는 남은 시간이 원래 배차의 `minDispatchShare`(0.5)보다 적은 밀린 건을 버린다(`CanStillDeliver`).
- `OrderCustomer.BeginDelivery`는 `IsDelivery`를 켜고 기다리는 시간을 `RiderWaitSeconds`로 바꾼다. 방문 손님 `WaitSeconds(메뉴 수)` x `riderTimeShare`가 배달 전체 시간이고, 그 `dispatchShare`가 배차(`RiderDispatchSeconds`), 나머지가 기사 대기다. `DispatchLeft`초 동안은 렌더러와 충돌체를 끄고 아무것도 하지 않는다. `HoldDispatch`가 켜져 있으면 배차 시간이 흐르지 않고, `DispatchNow`로 바로 나타나게 한다(튜토리얼). 줄 자리는 그동안에도 차지한다. 다 지나면 보이며 줄 자리로 걸어간다. 수락할 때 `OrderCustomer.App`에 주문 앱을 넣고, `OrderBoard`는 배달 칸의 종이(`Card` 이미지), 번호 글자, 번호 밑 줄을 그 앱의 `boardPaper`, `boardNumber`, `boardLine`으로 칠하고, `boardLineSprite`가 있으면 밑줄 그림으로 쓴다(루팡이츠는 네 색 띠 `T_UI_LupangStripe`). 방문 손님 칸은 견본 색으로 되돌린다. `RiderOnTheWay`(배차 중이거나 아직 서지 않음)이면 `OrderBoard`가 칸 번호를 `orderBoard.delivery`("배달 3")로, 시간을 `orderBoard.dispatching`("배차 중")으로 보인다.
- 배달 칸 `CounterLane`(`배달 줄`, 자리 3개)은 `matchReceipt`가 켜져 있다. 봉투를 가운데로 맞추지 않고(`TrySnap`이 늘 거짓), 상판 위 `dropZone` 상자(배달 칸 상판 거의 전체) 안의 봉투 중 `TakeoutBag.Receipt`가 있는 것만 보고, 줄에서 `IsStanding`이면서 `Number`가 영수증 번호와 같은 기사에게 `Receive`로 넘긴다. 줄에 기사가 없어도 매 프레임 상판 위 봉투의 `TakeoutBag.KeepFoodsWarm`을 켜고(담긴 음식 `Item.KeepWarm`), 상판을 떠난 봉투는 끈다. 그래서 올린 순간 온도가 최종 온도다.
- `DeliveryReceipt`(`Dosirak.Cooking`, 영수증 `Item`에 붙는다). `Fill(번호, 앱 이름, 메뉴)`로 겉면 TMP 글자(`Number`, `App`)를 채운다. 낱개라서 여러 장 손에 든다. `Item.Describe`가 이것을 불러 이름 자리에 `receipt.title`("영수증 3번"), 줄마다 메뉴, 메모에 앱 이름을 보인다.
- `TakeoutBag.CanReceive`는 영수증이면 아직 붙인 영수증이 없고 음식이 하나 이상 들었을 때만 참이다. `Receive`는 영수증을 안에 숨기지 않고 겉에 붙이고 `Receipt`에 둔다. 붙이는 면은 그때 주 카메라와 가장 가까운 봉투 면(앞뒤 좌우 중 하나)이고, `receiptHeight`(0.195m) 높이의 겉면(부푼 모델 꼭짓점 중 그 면 가운데 줄 가장 바깥)에서 `receiptGap`만큼 띄워, 위를 봉투 쪽으로 `receiptTilt`(15도) 눕힌다. 들거나 내려놓아 `Item.InHand`가 바뀌면 그때 플레이어 쪽 면으로 다시 붙인다. `PlacementPreview`는 놓을 자리에서 플레이어 쪽인 면(`SideToPlayer`, `ReceiptPose`)에 영수증을 그리고, 그 면이 바뀌면 다시 만든다. 영수증 충돌 상자는 봉투를 손에 든 동안만 끈다. 맨손으로 보고 있을 때 시선이 영수증 상자에 닿으면(`ReceiptHit`, 봉투 충돌 상자 안쪽이라 따로 잰다) `PlayerInteractor.PlanHand`가 `hint.detachReceipt`로 `DetachReceipt()`해 손에 든다. 봉투가 받는 완성 음식은 메뉴가 정해진 `RiceBowl`과 `SquareLunchbox`다. 봉투 설명 패널 끝에 영수증 줄을 더한다. 안내 글자는 `hint.attachReceipt`다.

**일반 단체 주문 [초안]** 새 인터페이스와 새 SO 종류는 없다. 수치는 `CustomerFlowData`의 "단체 전화" 칸에 모두 있어, 난이도별로 에셋을 나누면 확률도 따로 둘 수 있다. 지금은 튜토리얼 씬에만 있다.

- `GroupPhone`(카운터의 유선 전화기, `IInteractable`, `IInfoSource`). `BusinessDay.Opened`에 그날 전화가 올지 정한다. `groupFirstDay`(2) 전에는 없고, 아직 한 번도 안 왔으면 반드시, 그 뒤로는 `chance`로 뽑는다. 안 오면 `groupChanceStep`만큼 올리고, 울리면 `groupChance`로 되돌린다. 확률은 아직 저장하지 않는다. 시각은 `CustomerFlowData.RollGroupCallMinutes`가 `groupCallHours` 안에서 고르게 뽑는다. `Accepting`일 때 울리고, 못 받으면 `groupRetryMinutes` 뒤 한 번 더 울린다.
  - 상태는 Idle, Ringing, Talking이다. `Ring()`(개발자 패널 버튼도 부른다)은 통화 중이거나 찾아가지 않은 예약이 있거나 `CustomerSpawner.GroupRoom`이 거짓이면 울리지 않는다. 벨소리(`SFX_Phone_Ring`)가 나는 동안만 `몸`을 `hopHeight`(3.5cm) 띄우고 `shakeAngle`(5도)로 떤다.
  - 모델은 `SM_Equip_PhoneBody`, `SM_Equip_PhoneHandset`, `SM_Equip_PhoneCord`(놓인 줄), `SM_Equip_PhoneCordTaut`(당겨진 줄) 넷이고 재질 `M_Equip_Phone` 하나를 쓴다. 받는 동안 수화기를 화면 왼쪽 자리(`holdSpot`, 화면 비율과 거리)로 `liftSeconds` 동안 옮기고, 다른 물건에 잘리지 않게 HeldItem 층으로 그리고, 당겨진 줄을 두 끝(`줄 나오는 자리`, `줄 꽂는 자리`)에 맞춰 z 배율로 늘인다. 만드는 스크립트는 `ArtSource/Blend/Equipment/build_phone.py`, `_phone_texture.py`, `_phone_ring.py`다.
  - 받으면 `CallScreen.Open`에 손님 모습, 주고받을 말, 수락과 거절 뒤의 말을 넘기고, 고른 결과를 `Answer`로 받는다. 전화한 손님은 `callers`(손님 프리팹과 검은 그림의 짝) 중 하나이고, 같은 프리팹이 찾으러 온다. 말투는 문자열 키 뒤의 번호로 고른다. 손님은 `phone.order`, `phone.acceptReply`, `phone.rejectReply`에 같은 번호(1~`guestStyles`)를, 사장은 `phone.hello`, `phone.accept`, `phone.reject`에 따로 뽑은 번호(1~`ownerLines`)를 붙인다. 말투를 더할 때는 세 키를 모두 채우고 수를 올린다. 예약이 있는 동안 벽 메모지(`예약 메모지`)를 켠다. 종이는 모델 `SM_Equip_StickyNote`(아래로 갈수록 벽에서 3cm까지 뜬다)이고, 글은 World Space 캔버스 `글`에 줄마다 따로 두어 `build_stickynote.py`의 `lift` 식대로 띄우고 기울였다. 종이의 휨을 바꾸면 줄 자리도 같은 식으로 다시 맞춘다. 전화번호는 실제로 쓰이지 않는 010-0, 010-1 번호를 고른다. 벽 그림자는 그림(`T_Equip_StickyNoteShadow_BC`)이다.
- **스토리 단체 [초안]** 새 인터페이스는 없고 SO 종류 `StoryOrderData`가 하나 늘었다. 에셋은 `Assets/02. Data/Stories/`에 둔다(`ST_Dojo` 태권도장). 지금은 튜토리얼 씬에만 있다.
  - `StoryGroup`(씬의 `스토리 단체`)이 진행을 맡는다. `stories`를 차례대로 하나씩 쓰고, `Due`가 오늘 전화할 것이다. `Accept`하면 다음 날이 배달날(`IsDeliveryDay`)이고, `BusinessDay.DayStarted`에 `BusinessDay.GroupOnly`를 켠다. 배달날에는 `Item.CoolingPaused`도 켜 음식이 식지 않는다. 켜져 있으면 `CanToggle`이 거짓이라 블라인드를 올릴 수 없고, 영업이 시작되지 않아 시계도 09:00에 멈춘다. `ShopBlind`는 이날만 패널에 이유를 보인다.
  - 전화는 `GroupPhone`이 함께 맡는다. 영업을 시작할 때 `Due`가 있으면 일반 단체 전화 대신 `StoryLoop`가 `storyRetryMinutes`마다 받을 때까지 울린다. 고르기가 없어 대화를 다 들으면 `Accept`한다. 그날 못 받으면 `Due`가 그대로 남아 다음 날 다시 온다. 메모지는 전화번호 줄에 주소를, 시간 줄에 "내일 12:00 배달"을 적는다.
  - 배달날 봉고는 `DeliveryVan`(사장 차량)이 모습을 바꾼다. 평소 모델과 몸통 충돌 상자를 끄고 `배달 모습`(뒷문을 연 `SM_Veh_MicroVan_Open`, 벽마다 나눈 충돌 상자)을 켠 뒤 차를 `pullOut`(2.4m)만큼 앞으로 꺼낸다. 출근 자리는 제자리에 둔다. 차 위 글자(월드 TMP)는 `van.sign`("치킨마요 12/40")이고 모자라면 빨간색, 다 차면 초록색이다.
  - 짐칸은 `VanCargo`(`IMachineInput`)다. 주문한 메뉴가 든 비닐봉투와 단체 도시락 박스를 받아 정해진 자리(`slots` 4 x 5 x 2, 봉투 40개)에 깊은 곳부터 놓는다. 박스는 `boxRows`줄을 차지하고 90도 돌려 놓는다. 입구 충돌 상자는 실을 봉투를 들었을 때만 켜서, 빈손이면 실은 봉투를 그대로 집는다. 개수는 실려 있는 봉투를 그때그때 센 값이라 도로 꺼내면 줄어든다. `ShopVan`은 차 몸통을 눌렀을 때 짐칸으로 넘기기만 한다. 음식의 온도는 보지 않는다. E 길게는 퇴근 대신 `Depart`다. 건물에 들고 들어갈 것은 `TakeFullest`가 주문한 메뉴가 가장 많이 든 것으로 고른다.
  - `GroupBox`(`IItemReceiver`, `IPieceSource`, `Item`과 함께)는 완성 음식을 20개(`cells` 5 x 2 x 2단)까지 담는 뚜껑 없는 박스다. `P_Pack_GroupBox`이고 상자 없이 물건 그대로 배달된다.
  - `StoryDayGuide`(`TutorialTask`를 상속, 씬의 `튜토리얼`)가 배달날의 할 일 패널과 화살표, 강조를 맡는다. 필요한 박스 수는 주문 개수를 `GroupBox.Capacity`로 나눠 올린 값이다. 밥, 계란지단, 치킨 안내는 저마다 `practiceCount`(2)개까지만 짚고, 다 만든 뒤 `GuidePack`이 박스에 담는 법을 같은 개수까지 짚는다.
  - `Depart`는 하나도 싣지 않았거나 손에 든 것이 있으면 나가지 않고, 모자라면 `Settlement.Ask`(확인 창)로 먼저 묻는다. 출발하면 `StoryTrip.Go`가 화면을 어둡게 하고, 시계를 `arriveHour`(12시)로 넘기고, 스토리에 맞는 건물 씬(`places`의 `scene`)을 겹쳐 불러와 그 안의 `StoryVenue`를 찾고, 마지막에 실은 봉투 하나를 손에 들려 건물 안에 세운다.
  - 플레이어가 `StoryVenue.room` 상자에 들어서면 조작을 멈추고(`Frozen`) 카메라는 그대로 둔 채 봉투만 `lowerSeconds` 동안 봉투 자리까지 옮긴 뒤(`LowerBag`) `CallScreen`을 대화 창만 띄워(`onLine`을 준 경우. 어둡게 덮지 않고 사람 그림도 없다) 말을 보인다. `StoryLine`의 `act`(대표의 애니메이터 상태)와 `shot`(카메라 자리 번호)이 줄마다 동작과 카메라를 바꾸고, `sound`가 있으면 `StoryTrip.voice`로 한 번 낸다. `silentSeconds`가 0보다 큰 줄은 말이 없고, `CallScreen`이 대화 창을 내린 채 그만큼 기다렸다가 다시 올린다. 게임이 멈춰 있으므로 사람들의 애니메이터는 `Unscaled Time`이다. 둘레 사람들(`StoryVenue.crowd`, 도장 아이들)은 건물이 켜질 때마다 저마다 시작 지점과 빠르기(`crowdSpeed`)를 무작위로 골라 똑같이 움직이지 않는다.
  - 대답 고르기. `StoryLine.choice`가 0보다 크면 그 줄은 말이 아니라 `StoryOrderData.choices`의 그 번호(1부터) 묶음이다. 전화(`talk`)와 배달 대화가 같은 목록을 번호로 나눠 쓴다. 묶음(`StoryChoice`)은 대답(`StoryAnswer`. 사장의 대사 키와 돌아오는 대사 `reply`)을 2개 가진다. `StoryGroup.Lines`가 `CallScreen.Line`의 `Answers`와 `Replies`로 바꾸고, `CallScreen.Tell`이 고른 대답을 말한 뒤 그 `Replies`를 보이고 다음 줄로 이어 간다. 고르기 칸(`choiceBoxes`)은 개수만큼만 켜고 너비를 글에 맞춘다. 3D 장면에서는 대표를 가리지 않게 `stagedChoiceOffset`만큼 오른쪽에 놓는다.
  - 미니게임. `StoryLine.duel`을 켠 줄에서 `StoryTrip.Fight`가 `KickDuel`(씬의 `발차기 결투` 캔버스)을 돌린다. 대화 창을 내리고(`HideBox`) 한 판을 한 뒤 다시 올려, 이기면 `duelWin`, 지면 `duelLose`를 한 줄씩 차례로, `losesToSkip`(2)번부터는 다시 하기와 넘어가기를 고르게 하고 넘어가면 `duelGiveUp`을 보인다. 결과는 배달 정산에 넘기지 않는다. 입력은 `PlayerControls`의 `Duel` 맵(`Left`, `Up`, `Right`)이고 한 판을 하는 동안에만 켠다. 시간은 노래(`BGM_DojoDuel`)의 재생 위치를 따라가므로 화면이 잠깐 멈춰도 노트와 소리가 어긋나지 않는다. 노트는 `notes`에 박 번호와 길(0 왼쪽, 1 위, 2 오른쪽)로 적고, `bpm`과 `firstBeat`로 초로 바꾼다. 노트가 소리와 어긋나게 느껴지면 `soundDelay`를 고친다. 발차기 동작은 노트가 닿는 순간에 맞추고, 앞 발과 가까우면 동작의 앞을 건너뛴다. 결투하는 동안 가게 배경음악(`MusicPlayer`)은 멈췄다가 끝나면 이어 튼다. 목숨, 판정 범위, 카메라 움직임도 모두 인스펙터 값이다. 다른 미니게임이 생기면 그때 공통 부분을 나눈다.
  - 결투 동작(`Guard`, `KickLeft`, `KickRight`, `KickHigh`)은 메뉴 `Dosirak/태권도장 결투 동작 만들기`(`DojoKickClips`)가 발 자리를 뼈대 계산으로 이어 `AN_DojoMaster_*`에 굽고 `AC_DojoMaster`에 상태를 넣는다. 발이 닿는 때(0.75초)는 `KickDuel.windup`과 같아야 한다. 이름의 왼쪽과 오른쪽은 관장의 발 기준이라 화면에서는 반대다. 예전 연속 차기 `Kick`은 이제 대사에서 쓰지 않고, 이 동작들의 팔짱 낀 윗몸을 가져오는 데만 쓴다.
  - 대화가 끝나면 `DayLedger.RecordSale`과 `ShopReputation.RecordStory`로 결과를 내고(성공과 실패 모두 적어도 `StoryOrderData.levelAtLeast` 레벨로 올린다), 짐칸을 비우고, `Settlement.BeginStory`로 바로 정산한다. 다음 날이 시작될 때 `StoryTrip.Close`가 카메라를 되돌리고 건물 씬을 내리며(건물만 쓰던 텍스처도 `Resources.UnloadUnusedAssets`로 비운다), 성공했으면 `StoryOrderData.reward`(장식 `Movable`)를 `rewardPoint`(뒷마당 택배 존)에 상자 없이 놓는다. 태권도장은 `P_Deco_KickTrophy`다.
  - 태권도장 건물은 따로 떼어 낸 씬 `Assets/04. Scenes/Tutorial/Arcade.unity`의 `학원 상가`(x 300m)다. 텍스처가 커서 배달할 때만 불러온다. 건물을 더할 때도 씬을 따로 만들어 빌드 설정의 씬 목록에 넣고, 루트에 `StoryVenue`를 붙인다. 다른 씬의 오브젝트를 가리킬 수 없으므로 건물 안에서만 이어지게 한다. 모델은 `SM_Env_ArcadeF1`, `ArcadeStairs`, `ArcadeF2`, `DojoRoom`, `DojoDoor`이고 `ArtSource/Blend/Environment/build_arcade.py`가 만든다. 가게 앞면과 복도 짐, 배관, 전선은 `_arcade_shops.py`에 가게마다 따로 적고 `build_arcade.py`가 불러 쓴다. 간판과 입간판, 상자 그림은 `_arcade_textures.py`(두 번째 장은 `_arcade_textures_b.py`)가 두 장(`T_Env_Arcade_BC`, `T_Env_ArcadeB_BC`)에 그린다. 사진관 사진 3장과 미술 학원 그림 6장은 `ArtSource/Textures/Arcade`의 그림을 쓴다. 사진은 게임 속 사람 모델을 찍은 것이고, 그림은 `ArcadeArtStills.blend`의 정물을 찍어 붓 그림처럼 바꾼 것이다. 문, 나무, 쇠, 옷감, 책등, 잎처럼 질감이 있는 바탕은 `_arcade_textures_c.py`가 세 번째 장(`T_Env_ArcadeC_BC`, `_N`)에 그린다. 색 이름으로 면을 만들면 이 장의 1m짜리 질감이 실제 크기대로 입혀지고 상자 모서리도 깎인다. 의자, 책상, 서랍장, 냉장고, 모니터, 화분, 종이 상자 등은 에셋팩(Furniture Mega Pack, PSX Mega Pack) 모델을 줄이고 밝혀서 쓴다. `_arcade_assets_export.py`가 팩에서 뽑고 `_arcade_assets.json`과 네 번째 장(`T_Env_ArcadeD_BC`, `_N`)에 담으므로 게임은 팩 폴더를 참조하지 않는다. 정문 너머 거리는 `T_Env_ArcadeView_BC` 한 장이고, 빛을 받지 않는 `M_Env_ArcadeView`를 쓴다(`_arcade_view_texture.py`). 가게 사진과 안내판은 `_arcade_photo_texture.py`가 `T_Env_ArcadePhoto_BC` 한 장에 모으고 자리를 `_arcade_photo.json`에 남긴다. 바탕 사진과 출처는 `ArtSource/Textures/Arcade/Photos`에 있다. 화장실은 `_arcade_wc.py`가 두 층에 같은 모양으로 만들고, 문(`SM_Env_WcDoor`, `SM_Env_WcStallDoor`)은 `FridgeDoor`로 여닫는다. 도기는 `M_Env_Porcelain`, 물은 반투명한 `M_Env_WcWater`를 쓴다. 화장실 거울(`화장실 거울`)은 `WallMirror`가 비춘다. 거울 뒤 대칭인 자리에 카메라를 두고 거울 틀만큼만 찍어 거울 면(`M_Env_Mirror`)에 입히므로, 문을 여닫은 모습이 그대로 비친다. 부하를 줄이려고 거울이 화면에 보이고 `range`(4m) 안에 있을 때만 찍는다. 플레이어와 손에 든 것은 비치지 않는다. 햇빛은 건물을 감싼 `햇빛 막이`가 막는다. 큰 면 하나로 만들면 2층 벽에 빛이 새므로 잘게 나눈 `SM_Env_ArcadeShade`를 쓴다. 복도와 계단 벽에는 포스터를 붙이지 않는다. 벽은 이어 붙이는 돌판(`T_Env_StoneWall_BC`, `_N`)이다. 천장에 매다는 간판은 7개뿐이고 복도 한가운데에 건다. 태권도장은 매단 간판 없이 문 위 간판만 둔다. `build_arcade.py`는 끝에 몸이 지나갈 폭이 가장 좁은 곳을 적어 준다. 짐을 옮기면 이 값이 0.4m 밑으로 내려가지 않게 한다. 충돌 상자와 조명 자리는 `_arcade_layout.json`에 적혀 나온다. 도장 유리문은 `FridgeDoor`를 그대로 쓴다. 건물에 가 있는 동안(`StoryTrip.Away`)에는 `InfoPanel`이 손에 든 봉투의 설명을 띄우지 않는다.
  - 대표 모델은 `P_Char_DojoMaster`(`Assets/03. Prefabs/Characters/`)다. 손님 팩의 몸과 뼈대에 도복을 새로 입혔고(원본 `ArtSource/Blend/SK_Char_DojoMaster.blend`), `AC_DojoMaster`에 `Idle`(띠 잡고 서기), `Talk`(손짓), `Rub`(손 비비기), `Bow`(인사 뒤 `Idle`), `Kick`(연속 돌려차기 뒤 발을 든 채 멈춤, `AN_DojoMaster_Kick`) 상태가 있다. `Kick`은 카메라 자리 4번(`카메라 4 발차기`)에서 화면 쪽으로 차도록 만들었다. 뼈대는 Generic이라 `AC_Customer`의 동작과 섞어 쓰지 않는다. 통화 사진 `T_UI_Caller_DojoMaster`는 이 모델의 `Rub` 자세를 찍은 것이다. 도착 연출의 `Sulk`(팔짱 끼고 고개 돌리기), `Glance`(팔짱 끼고 내려다보기)와 아이들(`P_Char_DojoKid`)의 앉은 동작은 `AN_Char_Dojo`(원본 `ArtSource/Blend/AN_Char_Dojo.blend`)에 있다.
- `CallScreen`(통화 화면, 씬의 `통화 화면` 캔버스, Screen Space Overlay, 순서 20). 말 목록(`Line`. 손님인지와 글)을 받아 보이기만 하고 주문 내용은 모른다. 스토리 단체도 이것을 쓴다. 사장이 말할 때 빛나는 수화기는 어두운 덮개 아래의 진짜 수화기를 `GroupPhone.ShootHandset`이 같은 시점으로 한 번 찍은 투명한 그림이고, `ShowHandset`으로 넘겨 덮개 위 같은 자리에 겹친다(찍는 동안만 31번 층을 쓴다). 도착 대화에는 수화기가 없다. `accepted`가 null이면 수락과 거절을 고르지 않고, `guestNameKey`를 주면 사진으로 보고 듣는 동안 덜 어둡게 한다(`quietPhotoColor`).
  - 여는 동안 `Time.timeScale`을 0으로 두고 닫을 때 원래 배속으로 되돌린다. 그래서 화면 안의 움직임은 모두 `unscaled` 시간으로 잰다. `PlayerController.MenuOpen`을 켜 커서를 푼다.
  - 손님이 말하지 않을 때는 손님 그림에 `quietColor`를 곱하고 뒤쪽 빛을 `quietGlow`로 줄인다. 어두워질 여지가 있도록 손님 그림은 검정이 아니라 짙은 남색이다.
  - 입력은 `PlayerControls`의 `Dialogue` 맵(`Confirm`, `Click`, `Up`, `Down`, `Point`)이고 여는 동안에만 켠다. 고르기 두 칸은 uGUI 버튼이 아니라 `Point` 위치로 직접 가린다. 마우스와 키가 같은 선택 칸을 함께 옮기게 하기 위해서다.
  - 스토리 인물은 `StoryOrderData`에 자기 목소리(`letterSound`), 기본 높낮이(`letterPitch`), 소리 간격(`lettersPerSound`)을 가진다. 글자 소리는 낼 때마다 `letterPitchRange`(0.94~1.06배)로 오르내린다. 태권도 사범은 `SFX_Call_TextMaster`를 기본 1.1로, 앞부분 0.17초만 잘라 4글자마다 낸다.
  - 그림(`T_UI_Caller_01~04`, `T_UI_CallBox`, `T_UI_CallArrow`, `T_UI_CallGlow`)과 글자 소리(`SFX_Call_TextGuest`, `SFX_Call_TextOwner`)는 `ArtSource/UI/_call_screen_assets.py`가 만든다.
- 수락하면 `CustomerSpawner.SpawnGroup(손님 프리팹, 메뉴, 개수, 시각)`이 숨은 손님을 `단체 줄`(`groupLane`, 자리 하나)에 세우고, 약속한 시각보다 걷는 시간(`riderWalkSeconds`)만큼 먼저 `DispatchNow`로 내보낸다. `단체 줄`에는 봉투 놓을 자리(`dropZone`)가 없어 상판의 봉투를 집어 가지 않는다.
- `OrderCustomer.BeginGroup`은 `IsGroup`과 `PickupMinutes`를 채우고 기다리는 시간을 `GroupWaitSeconds`(메뉴 하나 방문 손님과 같다)로 둔다. `OrderCustomer`는 `IItemReceiver`를 구현하지만 `CanReceive(Item)`은 서 있는 단체 손님이 주문한 메뉴가 든, 영수증 없는 봉투를 볼 때만 참이다. `PlayerInteractor`의 보통 넣기 흐름을 그대로 타고 안내만 `hint.give`("건네기")다. 받은 만큼 `Order`에서 빼고, 다 받으면 전체 주문으로 되돌려 `Served`와 `Finished`를 낸다.
- `OrderPanel`과 `OrderBoard`는 단체 주문을 한 칸에 `orderBoard.groupMenu`("치킨마요 x6")로 모아 보이고, 오기 전(`GroupOnTheWay`)에는 `orderBoard.pickupAt`("14:30 픽업")을 보인다.
- `ShopReputation`은 단체 시간 초과에 `groupLatePenalty`(0.4)를 깎고, 다 건네면 경험치 `groupExp`(3)를 더한다.
- 배달 칸 상판 위 봉투는 영수증이 없어도 `배달 줄`이 `KeepFoodsWarm`을 켜므로 단체 봉투도 식지 않는다. `TakeoutBag.Describe`는 온도 있는 음식 중 가장 식은 것을 `SetThermometer`로 보인다.

## 5-6. 영업 시작과 마감 [초안]

모두 `Dosirak.Orders`다. 새 인터페이스는 없고, 새 SO 종류 `BusinessDayData`를 더했다.

- `BusinessDay`(씬에 하나). 블라인드가 올라가 있는지(`BlindUp`)와 게임 시각(`Minutes`, 자정부터 센 분)을 가진다. 처음 블라인드를 올린 순간 영업이 시작되고(`Started`, `Opened` 이벤트), 그때부터 `BusinessDayData`의 비율로 시계가 흐른다. 블라인드를 내려도 시계는 계속 흐른다. 닫는 시각에 닿으면 시계가 멈추고 하루가 끝난다(`Over`). 손님을 받는 때(`Accepting`)는 영업을 시작했고, 블라인드가 올라가 있고, 하루가 끝나지 않았을 때다.
- `ShopBlind`(카운터 창 바깥 블라인드 한 장마다, `IInteractable`). 왼쪽 클릭이나 E로 `BusinessDay.ToggleBlind`를 부르고, 모든 장이 `BusinessDay.BlindUp`을 따라 움직인다. 올릴 때는 아래로 살짝 당겨졌다가(`dipDepth`, `dipSeconds`) 빠르게 말려 올라가고(`raiseSeconds`), 내릴 때는 풀려 내려와 끝에서 살짝 튄다(`lowerSeconds`). 다 올려도 아래 막대와 천 끝(`raisedVisible`)이 창 위로 보여서 주방 안에서 다시 클릭할 수 있다. 천은 지그재그 주름 메시이고 위 끝을 축으로 높이만 바꾼다. 그래서 올리면 주름이 접혀 쌓이고, 내리면 펴진다. 충돌 상자도 보이는 천 크기에 맞춘다. 하루가 끝난 뒤에는 내리기만 된다. 블라인드는 카운터 상판 바깥 끝에 걸려 있어서, 내려 있어도 봉투 놓을 자리에 봉투를 놓을 수 있다.
  - 천 모델(`Fabric`)은 바깥 면과 안쪽 면이 따로 있고 재질은 한쪽 면만 그린다. 면이 한 겹이면 바깥 차양 조명이 안에서도 비쳐 보인다.
- `CustomerSpawner`는 `Accepting`일 때만 계획의 다음 손님을 만든다. 받지 않는 동안 다음 손님 차례가 되면 다시 받을 때까지 기다린다. 이미 온 손님은 그대로 기다리고 제한 시간도 그대로 흐른다.
- `PlayerHud`가 화면 위 가운데에 `BusinessDay.Day`와 `BusinessDay.Minutes`를 "Day 1 - 09:00"처럼 보여 준다.

## 5-7. 퇴근과 정산 [초안]

모두 `Dosirak.Orders`다. 새 인터페이스와 새 SO 종류는 없다. `MenuData`에 판매 가격, `BusinessDayData`에 다음 날 연출 시간을 더했다.

- `DaylightCycle`(메인 씬과 튜토리얼 씬의 `가게/조명`). 튜토리얼 씬은 방위 곡선(`azimuth`)이 메인 씬과 다르다. 해가 하루 내내 맞은편 건물 뒤에 있어(9시 145도, 21시 215도) 건물 그림자가 도로를 덮는다. 그림자가 도로에서 끊기지 않게 한낮 높이(`elevation`)도 60도에서 46도로 낮췄다. 매 프레임 `BusinessDay.Minutes`를 시(hour)로 바꿔 해(`햇빛` 방향 조명)의 높이(`elevation`), 방위(`azimuth`), 세기(`sunIntensity`), 색(`sunColor`)과 주변광 세 색(`ambientSky`, `ambientEquator`, `ambientGround`), 하늘 네 색(머리 위 `skyTop`, 중간 `skyMid`, 지평선 `skyHorizon`, 해 둘레 `skyGlow`), 반사 세기(`reflection`)를 인스펙터 곡선과 그라디언트로 정한다. 곡선 가로는 시각(시)이고, 그라디언트는 `gradientFromHour`(9)부터 `gradientToHour`(21)까지를 0에서 1로 쓴다. 18시~20시가 노을이고, 해 세기는 메인 씬에서 20시 30분, 튜토리얼 씬에서 19시 48분에 0이 된다. 가로등은 여럿이지만 `lampEye`(플레이어 카메라)에서 가장 가까운 하나(`NearestLamp`)만 그림자를 만든다. 해 세기가 0이고 `moonIntensity`가 0보다 크면 같은 방향 조명을 달 자리(`moonAngles`)와 달 색(`moonColor`)으로 바꿔 쓴다. 그림자를 만드는 방향 조명은 하나뿐이라서다. 달은 튜토리얼 씬에만 켜 두었다(메인 씬은 세기 0). 하늘은 시작할 때 스카이박스 복사본을 만들어 바꾼다(에셋을 건드리지 않는다). 하늘 재질(`M_Dev_Sky`)은 `Dosirak/Sky`(`SH_Sky.shader`)다. 세 색을 높이에 따라 잇고 해나 달을 그린다. 기본 절차 하늘은 노을 때 위쪽이 초록으로 변해 바꿨다. 해가 져도 조명을 끄지 않고 세기만 0으로 둔다. 주광을 끄면 투명한 재질이 하늘색으로 깨져 보인다.
- 가게 옆 골목등(`빛 가게 옆 골목`)도 `DaylightCycle.streetLamps`에 들어 있어 거리 가로등과 같은 세기 곡선을 쓴다. 벽이 가까워 하얗게 타지 않도록 조명 색을 어둡게 넣어 밝기를 낮췄다.
- 밤 조명은 등 모델의 등판 바로 밑에 둔다. 모델과 떨어지면 벽에서 빛이 나오는 것처럼 보인다. 공터 입구(`빛 공터 앞`)는 `SM_Env_StreetLamp`, 은행 옆 골목(`빛 골목`)은 `SM_Env_AlleyLamp`가 짝이다. 공터 안쪽(`빛 공터 안`)은 멀어서 등 모델 없이 빛만 있다.
- 거리 건물과 그림은 `ArtSource/Blend/Environment`의 스크립트로 만든다. 가게 목록은 `_street_data.py`, 간판과 유리 바탕은 `_street_signs.py`와 `_street_glass.py`가 맡는다. `_street_ads.py`가 `_street_signs.py`를 부른 뒤 은행, 임대, 바랜 간판, 풍선 간판, 유리의 음식 광고를 덧그리므로 간판을 고치면 `_street_ads.py`를 돌린다. 음식 사진은 `_street_food.py`가 블렌더에서 찍는다. 배수관, 가스관, 배기 덕트, 환풍기, 실외기, 차양, 철문은 `_street_fixtures.py`의 부품을 모든 건물이 함께 쓴다. 집에 널린 빨래는 `build_laundry.py`가 옷본의 앞판과 뒤판을 꿰매 블렌더 천 물리로 늘어뜨린 것이다. 티셔츠, 긴팔, 바지, 수건, 이불, 양말이 있고 결과를 `_laundry.json`에 모아 `build_street.py`의 `laundry`가 줄에 건다. 윗옷은 어깨선 전체를 고정해 어깨가 꺼지지 않게 한다. 천 무늬는 `_laundry_texture.py`(`T_Env_Laundry_BC`, 4 x 4칸)가 그리고 재질은 `M_Env_Laundry`(양면)다. 멀리 있는 `RoadHouse`에는 `thin`이 면을 12%(`FAR_CLOTH`)로 솎은 옷을 건다. 플레이어가 다가가지 못하는 먼 건물은 `far`를 켜 가는 철망과 받침을 뺀다. 모델은 `build_street.py`가 만들고, 풍선 간판은 `SM_Env_StreetBalloons`(씬의 `길 건너 물건` 밑)다. 화분, 풀, 가스통, 뚜껑 덮인 통도 `_street_fixtures.py`의 `pot`, `plant`, `lpg`, `pail`을 쓴다. 풀은 가로수와 같은 `M_Env_Leaf`를 쓰므로 화분이 있는 모델은 재질이 하나 더 있다. 유니티 렌더러의 재질은 블렌더 슬롯 순서가 아니라 면에 처음 나오는 순서로 넣는다. 건물 사이로 지평선이 보이던 자리는 거리 프리팹 `뒷골목` 밑의 집 다섯 채(`공터 뒤 집`, `볼링장 왼쪽 뒤 집`, `왼쪽 길 끝 집`, `오른쪽 길 끝 집`, `뒷길 서쪽 집`)가 막는다. 새 모델이 아니라 `SM_Env_RoadHouse`, `SM_Env_BackA`, `SM_Env_BackC`를 다시 놓은 것이다.
- 지상 변압기, 가스계량기, 자판기, 음료 상자, 휴지통, 신호등 머리는 `_street_gear.py`가 만들고 `build_street.py`가 불러 쓴다. 그림은 `_street_gear_textures.py`(`T_Env_StreetGear_BC`, 켜진 등은 `T_Env_StreetGear_E`), 재질은 `M_Env_StreetGear`이고 재질 칸은 늘 맨 뒤다.
- 가로수 밑 흙과 화단의 흙, 얇은 경계석은 나무가 아니라 도로 모델(`SM_Env_StreetGround`)에 있다. 자리는 `build_street.py`의 `PITS`(가로수)와 `beds()`(화단)이고, 보도블록은 그 자리를 비워 둔다. 가로수를 옮기면 `PITS`도 고쳐 다시 내보낸다.
- 쓰레기봉투, 맨홀, 볼링핀 간판, 배전함, 구두수선 부스(그림은 `_shoe_booth_texture.py`), 화단 풀(`SM_Env_BedsMain`, `Left`, `Right`)은 `build_street_extra.py`가 만들고 그림은 `_street_extra_textures.py`가 그린다. 거리 프리팹의 `쓰레기`, `맨홀`, `볼링핀`, `배전함`, `구두수선`, `화단` 밑에 있고, 플레이어가 닿는 것은 `투명 벽`에 충돌 상자가 있다. 봉투를 옮기면 번호가 같은 상자도 옮긴다.
- 길가 물건은 `build_street_life.py`가 만든다. 킥보드, 공유 자전거, 자전거 둘, 보관대는 하나씩 만들어 씬 `거리`의 `길가 물건` 밑에 놓고, 번호판, 스티커, 돔 카메라, 전봇대 띠는 한 덩어리(`SM_Env_StreetSigns`, 좌표는 유니티 x, z)다. 가게 자리는 `_street_data.py`에서 읽으므로 거리를 다시 만들면 함께 돌린다. 그림은 `_street_props_textures.py`(`T_Env_StreetProps_BC`)이고 재질은 `M_Env_StreetProps`와 `M_Env_Stainless`다. 연석에 붙은 보관대 앞에서는 `행인`의 길 두 줄을 가게 쪽으로 0.75m 굽혀 두었으므로 보관대를 옮기면 그 점들도 고친다.
- 가로수는 `build_street_props.py`의 `tree`가 만들고 껍질 그림은 `_bark_texture.py`(`T_Env_Bark_BC`, `_N`, 재질 `M_Env_Bark`)가 그린다. 재질 칸은 단색, 잎, 껍질 순서이고 `P_Env_Street`가 기억한다.
- 빌라는 `build_villa.py`가 만든 `SM_Env_PilotiVilla`이고 예전 `SM_Env_OwnA` 자리에 있다. 스크립트가 적어 주는 `_villa_colliders.json`의 상자를 투명 벽 밑에 `빌라 `로 시작하는 이름으로 놓는다.
- `StreetTraffic`(`Dosirak.Street`, 거리 프리팹의 `지나가는 차`). 차로마다 `interval`초(6~16)에 한 대씩 `carPrefabs` 중 하나를 만들어 `lanes`의 길(점 목록) 하나를 따라 `speed`(8m/s)로 보내고, 끝에 닿으면 없앤다. 꺾이는 점은 `cornerDistance`만큼 둥글게 돈다. 차 프리팹마다 붙은 `StreetCar`가 앞바퀴 축과 뒷바퀴 축을 각각 길 위의 점에 놓아 차체 방향을 정하고, 달린 거리로 바퀴를 굴리며 앞바퀴를 꺾는다. 바퀴는 `SM_Veh_Wheel` 하나를 차마다 크기를 맞춰 단다. `StreetSignal`(거리 프리팹의 `신호등`)이 시간에 맞춰 신호등 두 개의 켜진 불(`SM_Env_SignalCarRed` 등)을 켜고 끈다. 차는 `CarsMayGo`가 거짓이면 차로의 `stopLine`에서 `stopGap`만큼 앞에 서고, 앞차와는 `carGap`을 둔다. 간격은 정지선까지 남은 거리로 잰다. 길마다 출발점에서 정지선까지의 길이가 달라서다. 초록불이 꺼지는 순간 이미 멈출 수 없는 차(`braking` 기준)는 그대로 지나간다. 충돌 상자가 없고 손님이나 배달과 이어지지 않는 배경이다. 거리 프리팹은 `Assets/03. Prefabs/Environment/P_Env_Street`이고 튜토리얼 씬에만 있다. 건물, 공터, 골목, 작은 주차장, 바닥(`SM_Env_Opp`, `Own`, `End`, `BigLot`, `BigHall`, `SmallLot`, `Alley`, `StreetGround` 등)은 `ArtSource/Blend/Environment/build_street.py`로 만든다. 건물마다 폭, 층수, 벽, 창 모양, 가게와 간판은 `_street_data.py`의 목록에 있고, 이 목록에서 간판 그림(`_street_signs.py` → `T_Env_StreetSign`, 자리표 `_street_signs.json`)과 모델이 함께 나온다. 목록을 고치면 `_street_signs.py`와 `_street_glass.py`를 먼저, `build_street.py`를 나중에 실행한다. 가게의 불투명 유리(시트지, 글씨 스티커, 전단지)는 `_street_glass.py`가 가게마다 한 칸씩 `T_Env_StreetGlass`에 그린다. 위층 간판은 `build_street.py`의 `place`가 서로 겹치거나 벽 밖으로 나가지 않는 자리를 찾아 단다. 나란히 선 건물은 `GAP`(0.8m)만큼 떨어지고 그 틈은 `SM_Env_GapA`, `B`, `C`가 채운다(`건물 사이 틈`). 보도블록은 한 줄이 10cm라 보도 끝을 10cm 배수에 맞춘다. 어긋나면 얇은 벽돌 조각이 남아 멀리서 지글거린다. 걸을 수 있는 범위는 `투명 벽` 아래 충돌 상자가 정한다. 플레이어가 넘을 수 있는 턱(`Step Offset`)이 0.15m라 차도 양쪽 턱에는 비스듬한 바닥 상자를 둔다. 벽 재질(타일, 석재 판, 칠한 벽, 골판, 벽돌 노멀)과 빗물 자국은 `_street_walls.py`, 위층 창문과 단색 칸은 `_street_textures.py`(`T_Env_StreetAtlas`, `B`, `C`, `D`)가 그린다. 뒷마당과 골목 뒤를 막는 간판 없는 벽돌집(`SM_Env_Back`, `AlleyHouse`, `RoadHouse`)은 `build_street.py`의 `HOUSES` 목록에서 만든다. 실외기는 간판과 겹치는 자리에 달지 않는다. 가게 건물 모델은 모두 한 번만 쓴다. 가게 이름이 겹치지 않게 하려는 것이다. `투명 벽`은 플레이어와 물건을 인도 안에 막는 충돌 상자 묶음이고, 시선 검사에 걸리지 않게 Ignore Raycast 층이다. 가로수, 전봇대, 전선, 가로등, 차는 `build_street_props.py`로 만든다. 차 프리팹은 `Assets/03. Prefabs/Vehicles/P_Veh_`로 시작한다. 가로등과 공터, 골목 조명 7개는 `DaylightCycle.streetLamps`에 연결하고, 세기는 `lampIntensity` 곡선을 따른다. 0이면 조명을 끈다.
- `StreetWalkers`(`Dosirak.Street`, 튜토리얼 씬의 `행인`). 가게 쪽과 건너편 인도(`sides`)마다 길 둘(양방향)과 사람 수(`count`, 가게 쪽 8, 건너편 6. 인도 전체 길이 기준이라 가게 앞에서 보이는 사람은 그 절반쯤이다)를 가지고, 손님 프리팹을 `AC_Customer`로 걷게 한다. 새 사람은 지금 나와 있지 않은 모습 가운데 뽑아(`looks`) 같은 모습이 함께 보이지 않는다. 손님이 되어 가게에 가 있는 사람도 나와 있는 것으로 센다. 전화 손님은 전화한 모습 그대로 와야 해서 예외다. 길 양 끝은 모퉁이 뒤라 나타나고 사라지는 모습이 보이지 않는다. `nightHour`(19시)부터 `nightShare`(0.6)로 줄어든다. 앞에 플레이어가 있으면 `playerGap`(0.75m)만큼 옆으로 비켜 지나간다.
  - 손님은 새로 만들지 않고 행인에서 고른다. `CustomerSpawner`가 계획한 시각보다 `pickLead`(9초) 먼저 `TakeNearest(줄 자리, 거리)`로 가게 쪽 인도에서 가게로 걸어오던 가장 가까운 사람을 받아 `OrderCustomer`를 붙인다(`Dress`). 그 시각까지 가까운 사람이 없으면 멀리 있는 사람도 고른다. 볼일을 보면 `OrderCustomer.WalkOn`이 손님 컴포넌트를 떼고 `Resume`으로 가던 방향의 길에 다시 올린다. 단체 손님은 `WalkIn`으로 같은 모습의 행인이 길 끝에서 걸어와 `groupTurnIn`(5m) 앞에서 손님으로 바뀐다. `walkers`를 비운 씬(Main, Main2)은 예전처럼 등장 점에서 나타난다.
- `RiderRoad`(튜토리얼 씬의 `배달 스쿠터 길`)는 들어오는 길, 나가는 길, 도로변에 세우는 자리(`spots`, 4곳)를 맡고, `StreetPath`(모퉁이를 둥글린 길)를 만들어 준다. 출발은 `StreetSignal.CarsMayGo`이고 `StreetTraffic.Clear`로 뒤에서 오는 차가 없을 때 한다(`maxWait` 25초가 지나면 그냥 간다).
  - 인도 위 자리는 `sidewalkSpots`(자리, 올라오는 점들 `up`, 내려가는 점들 `down`)이고 번호는 `spots` 뒤로 이어진다. `sidewalkShare`(0.4) 확률로 고르며, 꺾는 곳 앞 `sidewalkClear`(2.6m)까지 도로변에 선 스쿠터가 있으면 고르지 않는다. 인도에서는 `sidewalkSpeed`(2.2m/s)로 달린다. 인도를 따라 지나가므로 두 자리 가운데 한 곳에만 세운다. 나갈 때는 신호를 기다리지 않고 `down`을 따라 횡단보도(x 2.2~5.5)를 지난 뒤, 끝에서 다섯째 점에서 `MayMerge`로 뒤에서 오는 차만 보고 도로로 내려간다. 빨간불이면 정지선에 선 차를 기다리지 않게 뒤쪽을 `clearBehindRed`(8m)까지만 본다. 달리는 스쿠터(`RiderScooter.Running`)는 행인이 플레이어처럼 비켜 간다.
- `WalkStyle`(`Dosirak.Street`)은 같은 걷기 동작 위에 사람마다 다른 걸음새를 얹는다. 속도, 두 팔의 흔들기와 팔꿈치, 상체 기울기, 어깨 돌리기, 고개 숙이기와 둘러보기를 `CustomerFlowData.WalkStyle`(`WalkStyleSettings`)의 범위에서 뽑아 `LateUpdate`에서 더한다. 행인이 손님이 되었다가 돌아가도 그대로 남고, 단체 손님은 걸어오던 사람의 것을 이어받는다(`CopyFrom`). 속도가 달라 앞사람과 `followGap`(1.3m)까지 가까워지면 `StreetWalkers`가 속도를 맞춘다. 봉투를 집는 동안은 `BagHand`가 멈춘다(`Paused`). 스쿠터를 타는 기사에게는 붙이지 않는다. 집는 동작은 `BagGrabSettings.Vary`가 시간, 허리, 팔꿈치, 머뭇거림을 집을 때마다 조금씩 흩트린다.
- `BagHand`(`Dosirak.Orders`)는 봉투를 받을 때 `OrderCustomer.PickUp`이 애니메이터가 있는 몸에 붙인다. 원래 봉투는 받는 순간 없애고 겉모습 사본을 그 자리에 두었다가 집는다. `CounterLane`은 `OrderCustomer.TakeFrom(봉투, 줄)`로 넘기고, 줄 없이 `Receive`를 부르면(튜토리얼 단계 스킵) 바로 손에 든다. 오른손 IK로 손가락 걸이(`Hook`)를 손잡이에 맞추고, 손목과 손가락은 `LateUpdate`에서 돌린다. 발은 움직이지 않고, 봉투까지의 거리에 맞춰 허리를 숙이고(`leanRange`) 비튼다(`reachTwist`, `pullTwist`). 수치는 `CustomerFlowData.BagGrab`(`BagGrabSettings`)에 있다. 이 때문에 `AC_Customer`도 IK Pass를 켠다. 기사가 통에 실을 때는 `RiderTrip`이 `Reach`와 `Release`로 같은 손을 쓴다. 단체 손님은 건넨 봉투마다 `Accept`로 하나씩 오른손, 왼손 순서로 번갈아 든다. 한 손에 둘째 봉투부터는 첫 봉투의 `BagHand`가 손을 맡고(`lead`), 나머지는 그 손에 `stackAngle`(30도)과 `stackShift`(5cm)만큼 벌어져 걸린다.
- `RiderScooter`(스쿠터 프리팹 `P_Veh_Scooter_*`, `StreetCar`와 함께)는 길 위의 자리와 기울기, 음식 통 뚜껑, 앉고 잡고 딛는 자리(빈 오브젝트), 시동 소리를 맡는다. `RiderTrip`이 올라탄 뒤 `PlayStart`(`SD_Scooter_Start`)를 부르고 `startSeconds`(1.3초) 뒤 `SetEngine(true)`로 걸려 있는 소리(`SD_Scooter_Loop`)를 이어 켠다. 세우면 끈다.
- `RiderTrip`(`Dosirak.Orders`, 기사 프리팹 `P_Char_Rider_*` 여덟 개)은 타고 와서 세우고 내리기, 봉투를 통에 싣기, 다시 타고 떠나기를 맡는다. 앉은 자세와 손발은 `AC_Rider`(`AC_Customer`의 사본)의 `OnAnimatorIK`로 맞춘다. `OrderCustomer`는 배차가 `RideSeconds`만큼 남으면 `Begin`을 부르고(`DispatchNow`에 카메라를 줬으면 길 끝이 아니라 `RiderRoad.HiddenStart`가 고른 곳에서 출발한다. 세울 자리에서 `nearestStart`(4m)부터 거꾸로 짚어 가며 화면 밖이거나 불투명한 벽에 가린 첫 자리다), `AtShop`이 되면 거기서부터 걸어온다. 걸어 나가는 자리는 `ReturnSpot`이고, 다 걸으면 `Riding` 단계에서 `Leave`를 부른 뒤 `Gone`이 되면 사라진다. `app`은 포스기 `apps`의 순서 번호이고 -1이면 어느 앱이든 온다. `RiderWarmup`(거리의 스쿠터 길)은 가게 씬이 열리는 첫 몇 프레임 동안 기사와 스쿠터를 바닥 밑에 미리 그린다. 처음 그릴 때 그래픽 드라이버가 셰이더를 준비하느라 0.15초쯤 멈추던 것을 이때로 옮긴다. 드라이버가 한 번 저장하면 다시 나타나지 않아, 확인하려면 실행 파일 이름을 바꿔 처음 상태로 재야 한다.
  - 손님 몸은 `P_Char_Customer01`~`26`(`Assets/03. Prefabs/Characters/`)이고 `CF_Default`의 `customerPrefabs`에 넣는다. 01~13은 서로 다른 사람이고, 14~26은 색만 다른 모습이다(번호 = 원래 번호 + 13). 14~26은 원래 프리팹의 프리팹 변형이라 메시와 옷 주름(노멀)을 함께 쓰고, 옷 색(1024), 얼굴, 머리, 신발 재질만 따로 가진다. 색은 `_customer_textures.py`의 `VARS`에서 바꾼다. 얼굴 바탕, 손, 신발, 짧은 머리, 뼈대는 캐릭터 팩(`npc_casual_set_00`)을 쓰므로 팩 폴더를 지우면 안 된다. 옷, 가방, 모자, 안경, 긴 머리는 새로 만들었고 얼굴은 체형 키와 새 그림으로 나이를 다르게 했다. 메시와 그림은 `Assets/05. Art/Models/Characters/Customers/`에 있다.
  - 원본은 `ArtSource/Blend/Characters/build_customers.py`(모양, 뼈 무게, 세 단계 LOD)와 `_customer_textures.py`(옷감과 얼굴 그림)이고, 옷 모델은 `SM_Char_Customers.blend`에 모아 두었다. 면을 줄이기 전에 갈라진 점을 붙여야 한다(`WELD`). 안 붙이면 먼 거리 모델에서 얼굴과 신발이 빠진다. `SkinnedMeshRenderer`의 `rootBone`은 `Hips`로 둔다. `Root`로 두면 걷는 자세에서 화면 밖으로 판정되어 사라진다.
  - 걷기 동작 `AN_Customer_Walk`는 두 걸음(1.022초)이 한 주기이고 끝과 시작이 같은 자세다. 휴머노이드 근육 값은 0을 기준으로 앞뒤 각도 배율이 다르므로(허벅지 앞 50도, 뒤 90도), 고칠 때는 각도로 바꿔 다듬고 0을 지나는 곳에 꺾인 키를 둔다. 그대로 매끄럽게 이으면 디딘 발이 떨린다. 기사도 같은 동작을 쓴다.
  - 통화 화면의 검은 모습(`T_UI_Caller_01`~`04`)은 차례로 손님 08, 02, 06, 04를 찍은 것이고, `GroupPhone`의 `callers`가 같은 손님을 `body`로 가진다. 한쪽을 바꾸면 다른 쪽도 맞춘다.
  - 기사 몸은 캐릭터 팩(`npc_casual_set_00`)이다. 재킷, 조끼, 장갑, 무릎 보호대(`SK_Char_Rider*.asset`)는 `SM_Char_RiderGear.fbx`의 정점마다 가장 가까운 몸 정점 넷의 뼈 무게를 옮겨 만들었고, 헬멧과 앞가리개는 머리 뼈에 그대로 붙인다. 원본은 `ArtSource/Blend/Characters/build_rider_gear.py`, 무늬는 `_rider_textures.py`다. 스쿠터는 VARCO 모델을 `ArtSource/Blend/Vehicles/build_scooter.py`로 줄이고 바퀴를 나누고 음식 통을 더했다.
- `BusinessDay`는 몇째 날인지(`Day`, 1부터)를 가진다. 퇴근할 수 있는 때(`CanLeave`)는 그날 영업을 한 번 시작했고(`Started`) 블라인드가 내려가 있을 때다. 21:00 전이어도, 손님이 있어도 된다. `StartNextDay`는 날을 하나 늘리고 시계를 여는 시각으로, `Started`와 `Over`를 처음으로 되돌린 뒤 `DayStarted` 이벤트를 낸다. 블라인드는 이미 내려가 있으므로 그대로다.
- `DayLedger`(씬에 하나). 그날 판 메뉴와 개수, 매출(번 돈), 지출(쓴 돈)을 모은다. 손님이 봉투를 받아 주문에서 메뉴를 지울 때마다 `OrderCustomer.Served(메뉴)`가 나고, `CustomerSpawner`가 받아 `DayLedger.RecordSale`에 넘긴다. `RecordSale`은 `Wallet.Earn(메뉴 가격)`으로 돈을 더하고 메뉴별 개수를 센다. 쓴 돈은 `Wallet.Spent` 이벤트(PC 구매 등)로 모은다. `DayStarted`에 모두 비운다.
- `Wallet`에 `Earn`과, 돈을 벌고 쓸 때마다 금액을 알리는 `Earned`, `Spent` 이벤트를 더했다.
- `CustomerSpawner`는 `DayStarted`에 기다리던 손님 생성 차례를 모두 멈추고 남은 손님을 없앤다. 다음 날 처음 블라인드를 올리면 `Opened`로 다시 시작한다.
- `ShopVan`(뒷마당 사장 차량, `IInteractable`, `IInfoSource`, `IItemReceiver`. 싣기는 스토리 단체 배달날에만). 설명 패널 이름은 `fixture.van`("봉고 차량")이다. `PlayerInteractor`는 이 차를 `Use`(E 짧게)나 `PlanClickUse`(왼쪽 클릭)로 쓰지 않고 `HoldUse`(E 1초 길게)나 `HoldHand`(빈손 왼쪽 클릭 1초 길게. 차를 보고 누르기 시작한 것만 센다)로만 쓰며, 누르는 동안 조준점 둘레 게이지(`CarryProgress`)를 채운다. 안내 "퇴근"(길게)은 늘 보이고, 쓰면 `CanLeave`일 때만 `Settlement.Begin`을 부른다. `CanLeave`가 아니면 `InfoSheet.Disabled`를 켜고 메모에 이유를 쓴다. 그날 영업을 시작하지 않았으면 `van.notOpened`, 블라인드가 올라가 있으면 `van.notClosed`다.
- `Settlement`(HUD 캔버스의 퇴근 화면). 21:00 전이면 먼저 경고 창(퇴근하기, 취소)을 띄운다. 퇴근하면 `ShopVan.PlayDepart`로 차 소리를 내고 그 길이만큼 기다린 뒤, 정산 창에 "Day N 정산", 메뉴별 줄(아이콘, 이름, 개수, 금액), 매출, 지출, 이익(흑자 초록, 적자 빨강)과 "다음 날로" 버튼을 보인다. 창이 떠 있는 동안 `PlayerController.MenuOpen`으로 커서를 푼다. 경고 창을 띄우는 순간부터 취소하거나 다음 날 연출이 끝날 때까지 `BusinessDay.Paused`를 켜 시계를 멈춘다. "다음 날로"를 누르면 화면을 검게 덮고(`fadeSeconds`), 그 사이 `BusinessDay.StartNextDay`를 부르고 플레이어를 출근 자리(`ShopVan.arrivePoint`, 택배 존과 차 앞 빈터 가운데 (0.37, 0, -5.85), 둘 쪽인 +x를 바라봄)로 옮긴 뒤 다시 밝힌다. 날짜 글자는 띄우지 않는다. 폐기는 어두운 동안 `StartNextDay` 바로 앞에서 `Spoilage.Run`이 한다. `PlayerController.Teleport`는 충돌 캡슐의 `skinWidth`만큼 올려 놓아, 멈춤이 풀릴 때 바닥에서 덜컥 솟지 않는다. 가게 안 물건은 그대로 둔다(다음 날 사라지는 규칙은 아직 없다).
- `DemoEnd`(`퇴근 화면`, `Settlement.demoEnd`). 마지막 장면이다. `BusinessDayData.demo`가 켜져 있으면 스토리 단체 배달의 정산(`BeginStory`)을 닫을 때 다음 날로 가지 않고 이 화면을 띄운다. 정산 버튼 글은 평소와 같은 "다음 날로"다. 저장하지 않고 `MainMenu.ReturnToTitle`로 돌아간다. 소개하는 내용은 문자열 표의 `demo.plan1`~`demo.plan4`(제목)와 `demo.plan1.body`~`demo.plan4.body`(설명)다. 그 뒤 날까지 이어서 하게 할 때는 `demo`를 끈다.
- `ReceiptShow`(`퇴근 화면`, `Settlement.receipt`). 정산 창이 켜지면 배경을 흐리고(`정산 흐림 볼륨`, `VP_SettleBlur`의 피사계 심도) 어둡게 한 뒤 영수증 종이를 화면 위 끝에서 뽑아 내리고 흑자나 적자 도장을 찍는다. `영수증 자리`는 화면 위로 12만큼 나가 있어 종이가 화면 밖에서 이어져 보인다. 종이 높이는 내용에 맞춰 늘어나고, `영수증 자리`보다 길면 전체를 줄인다. "다음 날로" 버튼(`next`)은 종이의 맨 아래 줄이라 함께 뽑혀 나오고, 도장이 찍힌 뒤에 눌린다. 그림은 볼펜 동그라미(`T_UI_PenCircle`)이고 색은 `Button`의 색 바꾸기가 입힌다. 눌리지 않을 때는 동그라미가 투명하다. 떠 있는 동안 `hidden`의 화면 요소(튜토리얼 패널, 화살표, 시계 등)를 숨긴다. 튜토리얼 패널과 알림은 스스로 투명도를 바꾸므로 부모인 `튜토리얼 패널 자리`, `튜토리얼 알림 자리`를 숨긴다. 스토리 단체를 배달한 날에는 배달 결과 두 줄을 더한다. 비워 두면(메인 씬) 정산 창만 뜬다. 도장 소리(`SD_Stamp`)는 도장이 종이에 닿는 순간에 맞춘다. 소리가 스피커로 나오기까지 걸리는 시간만큼(`stampSoundLead`) 먼저 튼다.
- `UnlockBoard`(`퇴근 화면`). 아침의 레벨을 기억해 두고, 정산할 때 그보다 높고 지금 레벨 이하인 `MenuData`와 `ShopItemData`의 `unlockLevel`을 찾아 메뉴, 재료, 보상 장식 세 묶음으로 나눠 아이콘과 이름을 한 줄씩 띄운다. 보상 장식의 이름과 아이콘은 `StoryOrderData.rewardNameKey`, `rewardIcon`이다.
- `Spoilage`(`영업` 오브젝트, 다음 날 폐기). GDD 3절 "보관과 폐기"의 규칙을 한 번에 적용한다. 새 인터페이스와 SO 종류는 없다.
  - 냉장고는 `FridgeDoor`가 달린 `Movable`이다. 문과 안에 놓인 물건을 뺀 충돌체를 그 기구 기준 상자 하나로 묶고, 물건 위치를 기구 기준으로 바꿔 그 상자 안인지 본다. 기구를 돌려 놓아도 맞는다.
  - 낱개가 사라지는 조건(`Spoils`). `Item.KeepsInFridge`(익히기 전의 냉장 재료. 캔에서 꺼낸 햄도 든다)면 냉장고 밖일 때 사라진다. 조리 프로필이 있고 익히기 전인데 여기에 들지 않으면(캔에 든 햄) 사라지지 않는다. 썬 치킨을 비롯해 그 밖에는 `UsesTemperature`이거나 익힌 적이 있으면 늘 사라진다.
  - 통째로 없애는 것. 비지 않은 `TakeoutBag`과 `RiceBowl`, 밥이나 튀김이 든(`HasCooked`) `SquareLunchbox`와 냉장고 밖의 비지 않은 `SquareLunchbox`(위에 얹힌 것은 `LowerRiders`로 내린다. 찬 반찬만 담아 냉장고 안에 두었으면 담긴 낱개도 건드리지 않는다), 냉장고 밖의 `CardboardBox.HoldsChilled`(냉장 재료 팩이 남은 상자), 사라질 낱개가 든 팩(`PieceContainer.IsBag`, 다 비면 빈 팩으로 바뀌는 용기). 그 밖의 용기(트레이, 바구니)는 `PieceContainer.RemoveWhere`로 낱개만 없앤다.
  - `ChickenSlicer.DiscardLoaded`, `RicePaddle.Spoil`, `RicePot.Spoil`(냉장고 안이어도), `FryPan.Clear`로 기계와 주걱과 내솥과 팬의 음식을 비운다. 남은 낱개는 `Item.SetHeat(0)`으로 차갑게 식힌다(냉장고 속 제육볶음).
  - 없앨 물건은 먼저 모은 뒤 `PlayerInteractor.Forget`으로 손에서 놓고, 들고 나르던 상자면 `FixtureCarrier.Discard`, 아니면 `Destroy`한다.

## 5-8. 튜토리얼 [초안]

GDD 10장 "첫 10분"의 구조다. 튜토리얼 씬에만 있다. 새 인터페이스와 SO 종류는 없다. 단계 수치(살 물건과 개수)는 인스펙터 값이다.

- `TutorialGuide`(씬에 하나, `Dosirak.Tutorial`). 단계 순서대로 진행한다. 지금은 0단계 내 가게 간판 걸기, 1단계 재료 구매, 2단계 택배 옮기기, 3단계 치킨 튀기기(워머에 넣기까지), 4단계 밥하기, 5단계 작업대 홈 파기, 6단계 가게 열기, 7단계 치킨마요 만들기, 8단계 포장해서 건네기, 9단계 배달 주문, 10단계 마감과 퇴근이 있다.
  - 튜토리얼 패널(설명 패널과 같은 전표 모양, 테이프)에 단계 제목, 한 줄 설명, 할 일 줄을 위에서 아래로 보인다. 패널은 둘이다. HUD 오른쪽 위(`hudPanel`)와 PC 바탕화면 오른쪽(`desktopPanel`, `바탕화면` 맨 끝)이고, 둘 다 `TutorialPanelView`(제목, 설명, 줄 본, `CanvasGroup` 알파를 `fadeSeconds` 동안 바꾸는 페이드)다. 할 일 줄은 체크 칸과 글로, 끝난 줄은 체크 표시와 흐린 글이 된다. 글이 길어 두 줄이 되면 체크 칸은 첫 줄 왼쪽에 붙는다.
  - 0단계는 `TutorialSign`(`TutorialTask`)이 맡는다. 이름이 걸리기 전에는 화살표가 `signMark`(간판 윗변 가운데)를 가리키고 간판에 외곽선(`Fetch`)을 두르고, `PulseFetch`라 `TutorialOutline`이 굵기를 `width`와 `pulseWidth` 사이로 바꾼다(이름을 적는 동안과 간판 뒤쪽에 있을 때는 숨긴다). 그 뒤에는 `door`(뒷문)를 가리킨다. 이름이 걸렸고 플레이어가 `shopArea` 안이면 끝난다. 건너뛰면 `NameIfEmpty`로 기본 이름(`sign.defaultName`)을 건다. 튜토리얼 씬의 플레이어는 가게 앞 인도에 놓고 `PlayerController.startPitch`로 간판을 올려다보게 한다.
  - `ShopSign`(간판, `IInteractable`, `IInfoSource`)은 걸어 둔 이름(`ShopName`)을 들고 월드 TMP 글자로 보인다. `SignEditor`(간판 고치기 화면)는 카메라를 `ShopSign.ViewPoint`로 옮기고, 적는 동안 조합 중인 한글까지 `Preview`로 간판에 보인다. 글자가 조작 키로 먹히지 않게 여는 동안 `Player` 맵을 끄고 `Sign` 맵(`Cancel`)만 켠다. 최대 글자 수는 `maxLetters`(10)다. 조준하기 쉽게 간판 앞에 트리거 상자를 하나 더 두었다. 가게 안 카운터에서 내다볼 때 닿지 않도록 z 9.6보다 앞에 둔다. `ShopName`은 `SaveGame`이 저장한다.
  - 건물 외벽(`SM_Env_OurShop`)은 `P_Env_Street` 안에 있고 기존 1층 벽 바깥을 1cm 띄워 덮는다. 앞면이 대칭이 되도록 오른쪽으로 1.1m 더 넓다(안쪽 벽은 그대로다). 간판 사진은 게임의 도시락을 찍은 `T_Env_ShopSignPhoto_BC`다(`_shop_sign_photo.py`). 골목 쪽 벽의 전기 계량기함(`SM_Env_MeterBoxes`, `M_Env_MeterBox`, 창은 공용 `M_PET_Clear`)은 따로 만든 모델로 `P_Env_Street` 안에 있다. 간판(`SM_Env_ShopSign`)은 `Tutorial` 씬에만 있다. 뒷문(`SM_Env_BackDoor`, `M_Env_SteelDoor`)도 `Tutorial` 씬에만 있고, `가게/뒷마당/뒷문`에 냉장고 문과 같은 `FridgeDoor`(90도)를 달았다. 원점이 경첩이다. 문 폭은 오른쪽이 벽이라 왼쪽으로만 바꿀 수 있고, 바꾸면 외벽(`build_our_shop.py`의 `a`), 안쪽 벽 두 개, 걸레받이, 충돌 상자를 함께 맞춘다. 담 너머 바닥(`SM_Env_BackLaneFloor`)은 `build_alley.py`의 `lane`이 만들고 옆 골목 바닥 그림을 함께 쓴다. 문 그림은 `_door_texture.py`가 그린다.
  - 1단계 할 일은 `buyGoals`(상품과 개수) 한 줄씩이다. 줄 글은 `tutorial.goal`(이름, 산 수, 살 수)이다. 장바구니가 아니라 `ShopWindow.Purchased`로 실제로 산 개수를 센다. 모두 사면 다음 단계로 넘어간다.
  - 2단계는 `buyGoals` 상품의 상자를 옮기는 일이다. `DeliveryZone.Delivered`로 도착한 상자를 기억하고(1단계 중에 먼저 온 것 포함), 아직 오지 않은 상자는 `PendingBoxes`로 센다. 할 일 줄은 상품마다 한 줄(옮긴 상자 수/전체 상자 수)이다. 상자가 채워지면 든 물건을 `Contents`로 기억하고(기구 상자는 `DeliveryBox.Unpacked`로 나온 기구), 그것이 모두 `kitchenArea`(가게 안, 월드 좌표) 안이면 옮긴 것으로 본다. 상자째 옮기든 내용물만 옮기든 같다. 다시 나가도 되돌리지 않는다. 손에 든 것은 플레이어 위치로 보므로, 벽 너머로 내민 것은 세지 않는다. 버리거나 써서 없어진 것은 옮긴 것으로 본다. 외곽선과 화살표는 남은 것이 든 상자, 꺼내 두었으면 그 물건에 띄운다(`Pending`). 워머(`warmerItem`)는 정해진 자리 `warmerSpot`(`SnapSpot`, `워머 자리` 오브젝트)에 놓아야 단계가 끝난다. 워머를 든 동안만 `FixtureCarrier.Spot`에 그 자리를 넘기고 `TutorialOutline`으로 자리에 테두리를 두른다(`워머 자리`에 렌더러 없이 워머 메시만 든 `MeshFilter`를 둔다). `SnapSpot.TrySnap`은 시선이 놓일 부피에서 `margin` 안을 지나면 위치와 방향을 맞춘다. 다른 것과 겹치면 빨간 미리보기다.
  - 3단계부터는 단계마다 추상 클래스 `TutorialTask`를 이은 컴포넌트가 맡는다. 할 일 줄(`Goals`), 화살표 대상과 글(`MarkTarget`, `MarkText`), 외곽선 대상(`Fetch`), PC에서 강조할 상품(`ToBuy`), 끝났는지(`Finished`)를 알려 주고, `TutorialGuide`가 그대로 그린다. 새 단계는 이 클래스를 이어 `Check()`에서 지금 상태를 보고 정한다.
  - 쓰레기(`ItemData.IsTrash`)를 처음 들면 `TutorialGuide`가 단계 화살표 대신 쓰레기통(`trashBin`)을 가리키고, 한 번 버리면 다시 하지 않는다.
  - 3단계는 `TutorialWarm`이 맡고, 치킨을 튀겨 트레이에 담는 앞부분은 `TutorialFry`(같은 오브젝트)에 맡긴다. `TutorialFry`는 순서를 기억하지 않고 `checkSeconds`(0.1초)마다 기름, 전원, 바구니, 치킨의 지금 상태를 살펴 할 일 개수, 화살표 대상과 글, 외곽선을 그릴 물건(`Fetch`)을 정한다. 태우거나 다시 꺼내도 그때 할 일로 돌아온다. 먼저 볼 순서는 내려 둔 바구니, 익은 치킨 옮기기, 기름, 빈 통을 배유 밸브 밑 칸에 두기(빈 통을 버렸으면 건너뜀), 전원, 치킨 넣기, 바구니 내리기, 탄 치킨 빼내기, 다시 구매다. 담을 개수는 `goalCount`(10)다. 슬라이서와 작업대 홈(`TraySlot`)에 꽂힌 트레이는 담을 자리로 안내하지 않는다. `TutorialGuide`는 값이 바뀔 때만 화살표와 외곽선과 할 일 줄을 고친다.
  - `TutorialWarm`의 할 일 줄은 `TutorialFry`의 줄 뒤에 트레이를 워머에 넣기를 붙인 것이다. 워머를 놓는 것은 줄 없이 화살표로만 안내한다. `TutorialFry.Finished`가 될 때까지는 그 안내를 그대로 쓰고, 그 뒤로는 워머가 없으면 구매, 상자(`DeliveryBox.Item`)가 있으면 풀기, 들고 있거나 `kitchenArea` 밖이면 작업대에 놓기, 놓았으면 튀김 트레이 넣기를 안내한다. 튀김이 모자라지면 다시 튀기는 안내로 돌아간다. 두 컴포넌트의 `Check()`는 조리한 튀김마다 `TutorialTask.KeepHot`(`Item.KeepHot`)을 불러 워머에 넣기 전까지 식지 않게 한다. 치킨을 다 담았을 때 한 번 튀김 트레이(`TutorialFry.FilledTray`) 위에 `TutorialNotice`(`showSeconds` 3초)를 띄우고, 그동안 화살표와 외곽선을 미룬다. 알림이 떠 있는 동안 `TutorialGuide.ShowHeat`가 `InfoPanel.Forced`에 그 트레이를 넣어, 조준하지 않아도 트레이의 설명 패널을 띄우고(조작 안내는 숨긴다) 체온계(`InfoPanel.Thermometer`)에 강조 테두리 본을 씌우고, 체온계의 자식 `온도계 화살표`(`thermoArrow`)를 켜 옆으로 흔든다. 알림이 사라지거나 튜토리얼을 건너뛰면 되돌린다. 4단계를 시작할 때 워머(`TutorialWarm.FilledWarmer`) 위에 한 번 더 띄운다. `TutorialNotice`는 화살표처럼 대상을 따라다니고(`TutorialMarker.Project`), 화면 밖이면 가장자리에 붙고, PC를 켜면 사라진다.
  - 4단계는 `TutorialRice`가 맡는다. `RicePot`의 쌀(`Grams`), 물(`Water`), `Cooked`와 내솥이 있는 곳(밥솥, 개수대, 손)만 보고 다음 할 일을 정한다. 쌀은 `goalGrams`(1000)부터 부은 것으로 본다. 쌓인 포대는 맨 위 것을 가리킨다. 물을 받기 시작하면 쌀을 더 넣지 못하므로 적게 부었어도 넘어간다.
  - 5단계는 `TutorialWell`이 맡는다. 공용 트레이 홈(`TraySlot.TrayKind`)과 거기 꽂힌 트레이(`JidanTray`)를 보고 홈 파기, 하나 더 파서 메우기, 트레이 꽂기, 지단 옮기기를 차례로 안내한다. 홈 자리는 상판 메시 기준 좌표 `wellSpot`, `refillSpot`이고, 지금 할 자리로 `spotMark`(`홈 자리`, 렌더러 없는 `MeshFilter`)를 옮겨 외곽선을 두른다. `TrayWellTop.Spot`에 그 자리를 넣으면 그 홈 크기의 `spotInside`(80%) 안쪽을 겨눌 때 딱 맞춰진다. 첫 홈이 `refillSpot`과 겹치면 `refillShifts`만큼 옆으로 옮긴 자리 중 `CanCut`인 곳을 쓴다. 홈 미리보기는 `PlacementPreview.wellAlpha`로 물건보다 진하게 그린다. 공용 트레이 홈이 둘 이상 되었다가 줄면 메워 본 것으로 친다(`refilled`). 자리와 상관없이 수만 센다. 밖에 꺼내 둔 지단이 남지 않거나 트레이가 가득 차면 그 트레이가 `FilledWell`이 된다(지단 말고 다른 재료 트레이가 홈에 꽂혀도 같다). `refilled`까지 되면 끝난다. 6단계를 시작할 때 `TutorialGuide`가 `FilledWell` 위에 홈을 판 이유를 기본 시간(`showSeconds` 3초) 동안 띄운다. 홈이 없으면 건설 모드(`PlayerInteractor.InteriorMode`)에서 정해 둔 자리를 가리킨다. 홈 파기에 들어가기 전(`CuttingWell`이 거짓)에는 E키를 누르라고 적는다. 건설 모드 키를 눌러야 할 때(`NeedsBuildKey`, 빈손일 때만)는 `TutorialGuide`가 HUD 맨 끝의 덮개(`keyDim`, `SpotlightOverlay`)를 켜고 `KeyGuide.BuildChip`에 두른 강조 테두리와 튜토리얼 패널 자리만 뚫는다. `SpotlightOverlay.Focus`를 `keyDimSeconds`(0.8초) 동안 0에서 1로 올려, 첫 구멍이 화면 전체에서 칩까지 오므라든다. 키로 시작하는 할 일 줄(`Goal.Key`)은 `TutorialPanelView`가 줄 본의 자식 `키`(키 배경)를 첫 글자 가운데에 맞춰 켠다. 단계 스킵은 `TrayWellTop.TryAim`으로 `wellSpot`, 막혔으면 작업대 위 빈자리(`skipOffsets`)를 찾아(없으면 다른 작업대에) 홈을 파고, 트레이를 꽂아 지단을 옮긴다.
  - 6단계는 `TutorialOpen`이 맡는다. 단계를 시작할 때 `Begin()`이 `CustomerSpawner.SetOnlyGuest(메뉴, guestMinutes)`를 불러, 영업을 열면 하루 계획 대신 그 손님 한 건만 계획에 넣는다(배달도 없다). `Spawned`로 그 손님(`Guest`)을 기억하고 `OrderCustomer.Patient`를 켜 기다리는 시간을 멈춘다. 손님이 줄에 서면(`IsWaiting`) 끝난다. `Finished` 결과가 성공이나 식음이면 `Served`를 켜고, 아니면 `SpawnOnlyGuest`로 새 손님을 바로 들인다. 튜토리얼이 끝나면 `End()`가 규칙을 되돌린다.
  - 7단계는 `TutorialBowl`이 맡는다. 가장 많이 만든 보울 하나(`RiceBowl`의 `HasRice`, `HasJidan`, `HasChicken`, `Menu`, `HasSauce`)와 슬라이서 상태만 보고 다음 할 일을 정한다. 지단은 `TutorialWell.JidanTray`(홈에 꽂은 트레이)에 있는 것을 먼저 꺼내 쓰게 한다. 재료는 `TutorialTask.Find`가 손, 밖에 놓인 것, 상자 안 순으로 찾는다. 튀긴 치킨이 없으면 `TutorialFry`, 밥이 없으면 `TutorialRice`의 안내를 빌린다.
  - 8단계는 `TutorialPack`이 맡는다. 가장 많이 담은 `TakeoutBag` 하나를 보고 치킨마요, 손님 줄의 봉투 놓을 자리(`CounterLane.DropZone`) 순으로 안내한다. 보울이 없어졌으면 7단계, 손님이 없으면 6단계 안내를 빌린다. 끝났는지는 `TutorialOpen.Served`로 본다.
  - 9단계는 `TutorialDeliver`가 맡는다. `Begin()` 뒤 `orderSeconds`(6초)가 지나면 `PosTerminal.Ring`으로 6단계와 같은 메뉴 하나를 띄운다. `PosTerminal.Patient`를 켜 수락 시간이 흐르지 않게 하고, 거절하면 같은 시간 뒤 다시 띄운다. 수락해 생긴 기사(`Spawned`, `IsDelivery`)도 `OrderCustomer.Patient`로 기다리게 하고, `HoldDispatch`로 숨겨 둔다. 영수증을 버렸으면 `Reprint`로 다시 뽑는다. 번호가 맞는 영수증을 붙인 봉투가 배달 칸 상판에 놓이면(`OnPickup`, `KeepFoodsWarm`) `DispatchNow(eye)`로 기사를 바로 부르고 `TutorialNotice`로 픽업대 위에 설명 둘을 이어서 띄운다(`Show`의 `then`). 기사가 받아 가면 끝난다. 끝나거나 건너뛰면 `End()`가 규칙을 되돌린다.
  - 10단계는 `TutorialClose`가 맡는다. `BusinessDay.CanLeave`로 블라인드와 차량(`ShopVan`) 중 가리킬 곳을 정하고(문을 닫은 뒤 냉장고 문 앞 `doorClearance`(0.6m)가 막혀 있으면 건설 모드에서 냉장고를, 다음은 `Spoilage.FindChilledOutside`에 남은 것을, 들고 있으면 냉장고를, 그다음은 켜져 있는 튀김기(`FryerOil.PowerOn`)를 먼저 가리킨다), `BusinessDay.Day`가 늘면 끝난다. 하는 동안 `Settlement.SkipWarning`을 켜 21:00 전 경고를 건너뛴다. 끝나면 `Stage.Done`이 되어 패널, 화살표, 외곽선을 없애고 `TutorialGuide`는 아무 일도 하지 않는다. `TutorialOpen.End`도 이때 불러 둘째 날부터 평소 하루 계획을 쓴다. `Tidy()`는 블라인드, 튀김기, 냉장고 자리, 냉장 재료, 다 쓴 봉지를 한 번에 정리한다. 냉장 재료는 상자에서 꺼내 `skipFridgeAreas`의 앞 칸부터 종류마다 한 칸씩 가운데에 줄 맞춰 놓고, 냉장고를 옮겨 두었어도 그 냉장고 기준으로 놓는다. 단계 스킵은 `Tidy()` 뒤 창과 연출 없이 `Settlement.LeaveNow`로 바로 다음 날로 넘긴다.
  - 손님이 시킬 메뉴는 `CustomerSpawner.menuLevel`(`ShopReputation`)의 레벨까지 열린 것만 뽑는다. 튜토리얼 씬만 이어 두었고, 메인 씬은 비워 모든 메뉴를 시킨다(상점 `ShopWindow.reputation`과 같은 방식).
  - 시험용 단계 스킵. 개발자 패널의 0~10단계 버튼이 `TutorialGuide.SkipThrough(step)`를 부르면, 지금 단계부터 그 단계까지 차례로 끝낸 상태로 만든다. 1단계는 모자란 상품을 `ShopWindow.BuyNow`로 사고 `DeliveryZone.ArriveNow`로 바로 도착시킨다. 2단계는 상자를 주방 바닥(`skipBoxArea`) 빈자리로 옮기고 워머를 `warmerSpot`에 놓는다. 3단계부터는 `TutorialTask.Complete()`가 맡는다. 새 단계를 만들면 이 함수도 채운다. 단계는 평소처럼 스스로 넘어가고, 1초 안에 넘어가지 못하면 경고를 남기고 멈춘다. 돈이 모자라면 내지 않고 산다. 손에 든 것이 있으면 버튼이 눌리지 않는다.
  - PC를 쓰는 동안(`PcDesktop.IsOn`)은 HUD 패널을 페이드로 숨기고 화살표를 숨겨 PC 화면을 가리지 않는다. 바탕화면 패널은 페이드 없이 늘 붙어 있고, 앱 창이 열리면 창이 그 위를 덮는다. 남은 상품은 `PcDesktop.SetHighlights`로 넘겨 구매 창 안에서만 강조한다.
  - 5단계까지는 `BusinessDay.OpenLocked`를 켜 영업을 열지 못하게 한다(`CanToggle`이 거짓이라 블라인드에 "영업 시작" 안내도 뜨지 않는다). 내려 둔 블라인드를 올리는 것만 막고, 열린 블라인드를 내리는 것은 막지 않는다. 10단계 전까지는 `BusinessDay.LeaveLocked`를 켜 퇴근(`CanLeave`)도 막는다. 문 닫는 시각이 지나면(`Over`) 막지 않아 하루가 멈추지 않는다.
  - 건너뛰기. HUD 패널 맨 아래 줄(`skipText`, 오른쪽 정렬, 할 일 줄 글씨의 0.7배)에 `tutorial.skip`("{0}를 길게 눌러 튜토리얼 건너뛰기", {0}은 액션 바인딩의 키 이름)을 보인다. 할 일 줄을 다시 만들 때마다 맨 아래로 보낸다. `SkipTutorial` 액션(P)을 `skipHoldSeconds`(1.5초) 누르고 있으면 `SkipDay`가 첫날을 통째로 끝낸다. `LateUpdate`가 2일차가 될 때까지 `ReceiptShow`와 `ClickSound`의 것만 빼고 모든 `AudioSource`를 음소거한다. 남은 단계에서 살 것의 값을 `ShopWindow.Pay`로 내고, 남은 판매(방문 1건, 배달 1건)를 `DayLedger.RecordSale`과 `ShopReputation.RecordSuccess`로 적은 다음 `Settlement.BeginHere`로 차 소리 없이 그 자리에서 영수증을 띄운다. 손님과 기사는 부르지 않는다. `BeginHere`에 넘긴 `FinishSkippedDay`는 `NextDay`가 화면을 검게 덮은 뒤 `Advance` 전에 돌린다. `PlayerInteractor.EmptyHands`로 손을 비우고, 개발자 패널과 같은 `SkipSteps`로 5단계(홈)까지만 끝내고(값은 이미 냈으므로 `BuyNow`의 `paid`를 켠다), `TutorialClose.Tidy`로 마감한다. 다음 날이 되면 평소처럼 `Stage.Done`이 된다. `Stage.Skipped`는 이어하기로 시작할 때만 쓴다. `PlayerController.IsActive`가 아니면(PC, 메뉴, 정산) 누른 시간을 세지 않는다. 떼면 처음부터 다시 센다. 키 이름 글자 뒤에는 설명 패널 키와 같은 키 배경(`keyBackground`, `T_UI_KeyCap` 24x25, 레이아웃 무시)을 깐다. 키 배경은 글 바로 앞 형제로 두고 매 프레임 첫 글자 가운데에 맞춘다. 키 글자 양옆은 `<space=keyGap>`(13)으로 띄워 배경이 옆 글자에 닿지 않게 한다. 글자 크기는 그대로다. 누르는 동안 원형 게이지 둘(`aimGauge`는 HUD 조준점 가운데, 옮기기 게이지와 같은 모양, `textGauge`는 키 배경 자식으로 배경보다 사방 5 큰 붉은 고리)이 위에서부터 시계 방향으로 찬다. 떼면 숨긴다.
- `GroupHandGuide`(`튜토리얼` 오브젝트). 튜토리얼이 끝난 뒤 처음 오는 일반 단체 손님이 서면 `TutorialMarker`로 "봉투를 들고 직접 건네기"(`group.handOver`)를, `TutorialOutline`으로 손님 몸 테두리를 띄운다. 봉투 하나를 건네면 끝나고, 한 봉투도 못 받고 떠나면 다음 단체 손님 때 다시 띄운다.
- `FireGuide`(`튜토리얼` 오브젝트). 처음 불이 나면(`FryerFire.Active`) 소화기에 `TutorialOutline`과 `TutorialMarker`(`fire.take`)를 띄우고, 소화기를 들면 불을 가리킨다(`fire.spray`). 불이 모두 꺼지면 `Taught`가 참이 되어 다시 나오지 않는다(저장은 `SaveData.fireTaught`). 같은 화살표를 쓰는 `GroupHandGuide`와 `StoryDayGuide`는 `Showing`인 동안 기다린다.
- `TutorialOutline`(`TutorialGuide`와 같은 오브젝트). 손님처럼 뼈대가 있는 모델은 그 순간 모양을 구워 그린다. 옮길 상자들의 화면 윤곽 둘레에 외곽선을 그린다. 방식은 `MoveHighlight`와 같고, 머티리얼만 깊이를 보지 않는 `M_Outline_MarkThrough`, `M_Outline_ShellThrough`(`_ZTest` Always, 렌더 큐 3900과 3910)를 써서 벽을 뚫고 보인다. 대상이 물건(`Item`)이면 그 물건만 그리고, 안에 든 다른 물건은 그리지 않는다. PC를 쓰는 동안은 끈다.
- `TutorialMarker`(HUD). 지금 할 일의 대상(`Transform`) 위에 아래를 가리키는 화살표와 짧은 글을 띄운다. 화면 위 캔버스(Screen Space Overlay)에 대상 위치를 옮겨 그리므로 벽이나 물건에 가리지 않고 늘 맨 앞에 보인다. 대상이 화면 밖이나 등 뒤면 화면 가장자리(`edgeMargin`, 위쪽은 돈 표시와 시계를 피해 `topMargin`)에 붙여 그쪽을 가리킨다. 글 칩(`chip`)이 화면 옆으로 나가면 화살표는 두고 칩만 `chipMargin` 안쪽으로 민다. 화살표만 위아래로 `bobHeight`만큼 `bobSpeed`로 흔들리고 글은 멈춰 있다.
- 강조 테두리. `ShopWindow`와 `PcDesktop`은 씬에 꺼 둔 테두리 본(`highlightTemplate`. 바탕화면은 노란색, 바탕이 밝은 구매 창은 주황색 본을 따로 쓴다. 구매 창의 탭, 카드, 구매하기 버튼은 모서리 반지름이 모두 26이고, 테두리 그림 `T_UI_Shop_Frame`의 안쪽 모서리도 26이라 딱 맞는다. 모서리를 바꾸면 셋과 그림을 함께 바꾸고, 어긋나지 않게 이 본의 `growth`는 0으로 둔다)을 복제해 대상(상품 카드, 분류 탭, 새 상품이 있는 앱 아이콘) 위에 씌운다. 본 자체는 그림이 없는 틀이고, 자식 `테두리`(꽉 채운 Image)에 `UiPulse`(알파를 `minAlpha`~1 사이로, 바깥 선을 `growth`(2.5)만큼 내보내며 9분할 두께도 같은 비율로 키워 안쪽 선은 제자리에 둠, `speed`로 깜빡임)가 붙어 있다. 그 형제인 `구매 수` 표(0.7배)는 깜빡임을 받지 않아 자리와 크기가 고정이다. `Dosirak.Shop`은 `Dosirak.Tutorial`을 참조하지 않는다.
  - 잠긴 상품. `ShopWindow`는 분류 안에서 `UnlockLevel` 순으로 카드를 놓고, `reputation.Level`보다 높은 상품은 카드 자식 `잠금`(회색 덮개, 자물쇠, `shop.locked` 글)을 켜고 수량을 끈다. 레벨은 창을 열거나 분류를 고를 때 읽는다. `reputation`을 비우면 잠그지 않는다. 지금은 튜토리얼 씬에만 연결했고, 메인 씬은 시험용이라 비워 두었다.
  - 강조는 상품과 더 사야 할 개수(`IReadOnlyDictionary<ShopItemData, int>`)로 넘긴다. 할 일 줄 개수 글자 색은 `TutorialGuide.pendingCountColor`(붉음)와 `doneCountColor`(초록)를 `tutorial.goal`의 `<color>`에 넣는다.
  - `PcDesktop.SetHighlights`는 `ShopWindow`에 그대로 넘긴다. 바탕화면의 앱 아이콘은 강조하지 않고, 새로 열린 상품이 있을 때의 빨간 테두리만 `UpdateNew`가 켠다. `SpotlightOverlay`(`Dosirak.Shop`, `Graphic`)는 대상 `RectTransform`들 자리만 둥근 구멍(`holePadding`, `holeRadius`)을 뚫고 나머지를 어둡게 덮는 그림이다. 건설 모드 키 안내(`TutorialGuide.keyDim`)가 쓴다.
  - `ShopWindow.SetHighlights`는 더 사야 할 개수에서 지금 앱 장바구니에 담긴 개수를 뺀 값이 남은 상품 카드와, 그 상품이 있는 분류 탭을 강조한다. 카드 오른쪽 위의 표(본의 자식 `구매 수`)에 그 값을 `shop.needCount`("N개 구매")로 보인다. 장바구니가 바뀔 때마다 카드를 다시 만들지 않고 테두리와 순서만 고친다. 남은 상품 카드는 맨 위로 올리고(`raised`), 다 담아도 그대로 두었다가 상점을 다시 열 때 원래 순서로 돌린다(`SortCards`).
- `SmoothScroll`(`Dosirak.Shop`, 구매 창 목록 ScrollRect). 휠 입력을 대신 받아 목표 자리로 `smoothTime` 동안 부드럽게 미끄러지게 한다. 휠 한 칸 거리는 ScrollRect의 원래 `scrollSensitivity`(상품 목록 42, 장바구니 28)이고, ScrollRect는 끌기와 스크롤바만 맡는다. 미끄러지는 도중 스크롤바를 잡으면 미끄러지기를 멈춘다.
- 새 상품 표시. 레벨이 올라 열렸고(`UnlockLevel` 2 이상) 아직 보지 않은 상품은 카드를 맨 위로 올리고 강조 테두리 본을 빨갛게(`newColor`) 바꿔 `shop.new`("NEW") 표와 함께 씌운다. 분류 탭과 바탕화면 앱 아이콘에도 빨간 테두리를 씌운다(탭은 좁아 표가 없다). 장바구니에 담으면 테두리가 꺼진다. 사지 않아도 창을 닫으면(`Close`) 그 앱의 새 상품을 모두 본 것(`Seen`)으로 쳐, 다음에 상점을 열 때 원래 자리로 돌아간다. 본 상품은 `SaveData.seenProducts`에 저장한다.
- `ShopWindow.Purchased(상품, 개수)`는 구매가 끝나면 장바구니 줄마다 한 번 알린다.
- `ButtonFeedback`(`Dosirak.Shop`). PC 화면의 모든 버튼(앱 아이콘, 탭, 수량, 장바구니 빼기, 구매하기, 닫기)에 붙는다. 마우스를 올리면 `hoverScale`(1.03배)까지 `seconds` 동안 커지고, 누를 수 없는 버튼은 커지지 않는다. 색은 버튼의 Color Tint가 맡는다(올리면 0.85, 누르면 0.7, `fadeDuration` 0.08초). 앱 아이콘은 원래대로 흰 막이 비친다. 구매 뒤 알림(`shop.ordered`)은 "구매 완료"를 장바구니 아래 가운데에 보인다.

---

## 5-9. 화투방과 섯다 [PoC]
- 씬의 `화투방`(방, 충돌, 철문, 빛, 사람)과 `섯다 화면`(캔버스 순서 20)이다. 방 모델은 `build_den.py`, 장판과 벽지는 `_den_textures.py`, 화투는 `ArtSource/Textures/_hwatu.py`가 만든다. 자개장(`SM_Den_Jagae`)은 `build_jagae.py`, 자개 산수화는 `_jagae_textures.py`(`T_Den_Jagae_BC`)가 만들고 재질 `M_Den_Jagae`는 `Dosirak/Nacre` 셰이더다. 그림의 알파가 자개 조각마다 다른 값(옻칠은 0)이라 조각마다 보는 각도에 따라 빛깔이 다르게 바뀐다. 철문 구멍은 `_street_data.py`의 `OppC` `doorR`이 뚫는다. 철문은 `FridgeDoor`를 그대로 쓴다. 쟁반과 주전자(`SM_Den_TeaTray`), 커피믹스 상자(`SM_Den_CoffeeBox`)는 `build_den_tea.py`, 그림(`T_Den_Tea_BC`)은 `_den_tea_textures.py`가 만든다.
- `SutdaRules`는 스무 장의 번호((달 - 1) * 2 + 0이나 1, 0이 광이나 열끗)로 족보 순위와 이름을 준다. `SutdaCard`(`P_Den_Card`)는 한 장의 그림 칸을 `MaterialPropertyBlock`의 `_BaseMap_ST`로 고르고, 모포나 손(움직이는 자리)으로 날아가 붙고(`Fly`), 돌아가고(`Turn`), 치켜들었다 내리치는(`Strike`) 움직임을 맡는다. 화투 그림(`T_Den_Hwatu_BC`, 4096)은 `ArtSource/Textures/Hwatu/hwatu_sheet.webp`(마흔여덟 장)에서 잘라 키운 것이고 한 칸은 584x960, 한 줄에 일곱 장이다. 칸 크기를 바꾸면 `SutdaCard`의 값과 족보 화면 그림의 `uvRect`를 함께 고친다. `SutdaNote`(`P_Den_Bill`)는 판돈 지폐 한 장이고 액면 칸을 같은 방식으로 고른다.
- `SutdaTable`이 판을 진행한다. 얹을 수 있는 지폐, 한 판의 최대 판돈, 하루 판 수가 인스펙터 값이다. 걸면 `PlayHand`가 돌리기부터 정산까지 진행하고 그동안 단추 판을 숨긴다. 중간에 기다리는 것은 내 패를 뒤집는 입력(`Player/Hand` 액션)뿐이다. 상대가 먼저 까고 내 패가 나중이다. 돌리고 뒤집는 소리는 `cardSound`, 내리치는 소리는 `slapSound`(`SD_HwatuSlap`)다. 상대는 `AN_Den_Slap`에 맞춰 `pickTimes`에 패를 오른손뼈의 `theirPinch`에 붙이고 `hitTimes`에 모포에 놓는다. 동작 파일의 때를 바꾸면 이 값도 고친다. 손을 치켜드는 구간은 1초에 20개 자세로 촘촘히 적혀 있다. 자세 몇 개만 근육 값으로 이으면 손목이 순식간에 돌아간다. 상대 대사는 문자열 표의 `sutda.line.상황1`, `상황2`...에서 하나를 고른다. 표에 번호를 이어 더하면 코드를 고치지 않아도 나온다. 어떤 상황인지는 `SutdaTalk`이 정한다(`Reveal`은 상대가 깐 직후, `Result`는 결과). 상황 이름의 win과 lose는 상대 쪽에서 본 것이다. 오간 돈은 `MoneyFloat`(`Dosirak.Player`)가 가진 돈 아래에 띄운다. 판돈은 걸 때 `TrySpend`로 내고, 이기면 두 배, 비기면 낸 만큼 `Wallet.Earn`으로 받는다. 지폐가 `maxNotes`장을 넘으면 큰 지폐로 바꿔 쌓는다. 내 패는 카메라 앞의 `myHold`에, 상대 패는 왼손뼈에 붙은 `theirHold`에 들리고, 상대 몸짓은 `AC_Den_Dealer`의 `Hold` 값으로 바꾼다. 치는 동안 카메라를 `viewPoint`로, 상대 패를 볼 때는 `theirPoint`로, 내 패를 깔 때는 `closePoint`로 옮기고 `HeldItem` 층을 가린다.
- `SutdaDealer`(혼자 앉은 사람)와 `SutdaBook`(책자)이 `IInteractable`이고 각각 `SutdaTable`과 `SutdaGuide`(족보 화면)를 연다. 하루 판 수는 저장하지 않는다.
- 방의 빛은 갓등 스포트라이트 둘과 약한 채움 빛, 텔레비전 빛이고, `방 밝기`(지역 볼륨 `VP_Den`)가 방 안에서만 화면을 살짝 어둡게 한다. `DenTelevision`은 뉴스 그림(`T_Den_TV_BC`, 2x2칸)을 번갈아 띄우고 빛을 어른거리게 한다. 앉은 사람의 동작은 `AN_Den_Sit`, `AN_Den_Play`, `AN_Den_Look`, `AN_Den_Slap`이고, 맞고 치는 사람의 `손패`와 `친 패`는 `AN_Den_Play`가 켜고 끈다.
- 재질 칸은 유니티가 면에 처음 나오는 순서로 매긴다. `build_den.py`가 그 순서를 `_den_slots.txt`에 적는다.
- 설거지 알바(`Dosirak.Dishes`, 씬의 `폐주방`과 `설거지 화면`). 방은 맵 아래가 아니라 멀리 떨어진 곳(x -300m)에 따로 있다.
  - `DishJob`이 전체를 맡는다. `Talk`가 시야각을 좁혀 할머니를 보게 하고 `CallScreen`(3D 장면 위 대화, 이름은 `nameKey`)으로 묻는다. `TalkLook`(할머니에 붙음)이 고개를 들게 하고, 맞고 치는 둘을 패를 쥔 채 숨만 쉬는 `Talk` 상태(`AN_Den_Wait`)로 바꿨다가 끝나면 멈춘 데부터 잇는다. 대화가 게임을 멈춰도 화투방 사람들이 움직이게 `Animator`를 멈추지 않는 시간으로 돌린다. 말은 `talkSets`벌이고 키 뒤에 번호가 붙는다. 네를 고르면 `Begin`이 `Settlement.Fade`로 어둡게 한 뒤 `PlayerController.Teleport`로 옮기고, `Quit`가 떠난 자리로 되돌린다. 다음 날이 시작되면(`BusinessDay.DayStarted`) 옮기지 않고 상태만 지운다. 방에 있는 동안(`Working`) 건설 모드를 막고, 탈출 버튼(`PlayerRescue`)은 방 입구로 되돌린다.
  - `DishSpot`(`IInteractable`)은 할머니, 공급기, 싱크대, 반납구가 함께 쓴다. 종류(`Kind`)만 다르고 누르면 `DishJob`을 부른다. 문은 `JobDoor`(`IHoldInteractable`)다.
  - 접시(`Dish`)는 `Item`이 아니다. 밖으로 가지고 나갈 수 없고 내려놓지도 않아서, 플레이어의 든 자리(`HoldPoint`)에 바로 붙인다. 그 아래의 것은 `PlayerInteractor`가 HeldItem 층으로 옮겨 주므로 벽에 잘리지 않는다. 저장하지 않는다.
  - 때는 `Dosirak/Dish` 셰이더가 `_DirtMask`(접시마다 128x128)만큼 그린다. `Dish.Wipe`가 스펀지가 지나간 길을 따라 마스크를 깎고, 때 그림(`T_Job_Dirt_BC`, 읽기 켬)의 알파로 무게를 줘 닦은 비율을 잰다. `_Shine`은 다 닦였을 때 지나가는 빛줄기다.
  - 깨짐. `DishJob`이 접시를 처음 닦기 시작할 때 세어(`DishesStarted`, `SaveData.dishesStarted`에 저장) 깨질지와 얼마나 닦았을 때 깨질지(`Dish.BreakAt`)를 정한다. 깨지면 접시를 감추고 `DishShards`(모델 `SM_Job_Shards`, 접시와 같은 UV라 때가 이어진다)를 흩뿌린 뒤 `KitchenMood.Scold`를 부른다. 그동안 `Scolding`이 참이라 문으로 나갈 수 없다.
  - `KitchenMood.Scold`는 발소리를 한 걸음씩 복도 자리에서 내 다가오게 하고, 문 앞에서 `knockDelay`만큼 쉰 뒤 `knockSound`(똑똑똑) 한 번, `poundGaps` 간격으로 `poundSound`를 낸다. 반드시 깨지는 접시면 `DishJob.Nag`를 받아 돌아가기 전에 대화 창(`dish.nag1`, `dish.nag2`)을 띄운다. 내리치는 간격은 `unevenness`만큼 그때그때 달라지고, 걸음 간격은 `stompSeconds`로 늘 같다. 문짝(`SM_Job_Door`)은 경첩을 축으로 따로 돌고 유리는 문짝의 자식이다. 걸음마다의 화면 떨림은 `PlayerController`가 카메라 자리를 잡은 뒤 `LateUpdate`에서 얹는다.
  - `KitchenMood`가 형광등을 깜빡이고, `eventSeconds`마다 달그락 소리를 낸다. 방 안 환경광은 `DaylightCycle`보다 나중에 덮어써 낮에도 어둡다. 방 소리는 `AreaSound`이고, 거리 소리(`야외 소리`)의 `duckedBy`에 들어 있다. 검은 화면에서 옮긴 직후 `AreaSound.Snap`을 불러 거리 소리가 새지 않게 한다.
  - 방 모델은 `build_job.py`, 그림은 `_job_textures.py`, 소리는 `ArtSource/Scripts/job_sounds.py`가 만든다(다 닦은 소리와 반납 소리는 받은 파일).
- 앉은 자세는 휴머노이드 근육 값으로 만든 `AN_Den_Sit`, `AN_Den_Play`이고 손님 프리팹을 그대로 쓴다. 신발 재질만 양말 색(`M_Den_Sock1`~`4`)으로 바꾼다.

## 6. 입력 액션 [PoC]

| 액션 | 현재 키 | 행동 |
|---|---|---|
| Move | WASD | 이동 |
| Look | 마우스 이동 | 시선 |
| Hand | 마우스 왼쪽 | 기본 손 동작. 냉장고 문 열고 닫기(무엇을 들고 있든). 꺼내기, 넣기(든 용기에서 1개, 기계 투입구에 넣기), 들기, 내려놓기, 담기, 건네기. 식용유 통을 들고 튀김기를 보며 누르고 있으면 기름 붓기. 통째로 든 택배 상자 내려놓기. 통째로 든 용기를 쓰레기통에 대면 전부 버리기, 빈 바구니를 튀김기 칸에 걸기. 건설 모드에서는 기구 들기와 놓기 |
| Whole | 마우스 오른쪽 | 낱개를 꺼낼 수 있는 용기를 통째로 들고 내려놓기, 전부 옮기기. 든 낱개를 용기에 넣기와 꺼낸 곳에 다시 넣기. 기계 투입구에서 다시 꺼내기. 식용유 통 들고 내려놓기. 디스펜서, 종이 박스, 주걱 홈(`Pack`) 통째로 들고 내려놓기 |
| Use | E | 기구 조작. 튀김기 바구니 내리기와 올리기, 배유 밸브 열기, 슬라이서 켜기, 박스 열기와 닫기, PC 구매 창 열기, 택배 상자 풀기 |
| Carry | F (길게 누르기, Hold) | 작은 기구와 장식 들기(`interiorOnly` 제외). 들고 있을 때 짧게 누르면 취소(오른쪽 클릭으로도 취소) |
| HoldUse | E (1초 길게 누르기, Hold) | 사장 차량 퇴근(`ShopVan`). 짧게 누르기(Use)로는 퇴근하지 않는다 |
| HoldHand | 마우스 왼쪽 (1초 길게 누르기, Hold) | 빈손으로 사장 차량 퇴근(`ShopVan`) |
| Rotate | R | 가구, 깔개, 조리 기구를 든 동안 짧게 누르면 45도 돌리기, 0.2초 넘게 누르고 있으면 마우스 좌우로 제자리에서 자유롭게 돌리기 |
| GridToggle | G | 건설 모드에서 그리드 끄고 켜기 |
| InteriorMode | B | 건설 모드 들어가기와 나가기 |
| Sprint | 왼쪽 Shift (누르는 동안) | 달리기 |
| Jump | Space | 점프. 앉은 동안에는 하지 않는다 |
| Crouch | 왼쪽 Ctrl (누르는 동안) | 앉기. 머리 위가 막혀 있으면 키를 떼도 일어서지 않는다 |
| ToggleCursor | Tab | 마우스 커서 잠금과 해제 |
| CloseMenu | Esc | PC 앱 닫기, 바탕화면에서는 PC 나가기. 건설 모드에서는 든 것 취소, 들지 않았으면 모드 나가기. 개발자 패널 닫기. 아무 화면도 열려 있지 않으면 Esc 메뉴(`PauseMenu`) 열기와 닫기 |
| DevPanel | ~ (backquote) | 개발자 패널 열기와 닫기. 에디터와 개발 빌드에서만 열린다 |
| SkipTutorial | P (1.5초 길게 누르기, 코드에서 셈) | 튜토리얼 건너뛰기. 튜토리얼 씬에서만 쓴다 |
| ScrollScreen | 마우스 휠(세로) | 주문 내역 모니터의 손님 줄 넘기기. 다가가 있거나 모니터를 보고 있을 때만 쓴다 |

- 키 배치는 PoC를 직접 해 보며 바꾼다. 자세한 규칙은 GDD 3절 "손 동작" 표를 따른다.
- 조작 안내의 키는 액션 바인딩에서 읽어 온다. 키를 바꾸면 안내도 같이 바뀐다. 마우스 버튼은 회색 마우스 그림에 그 버튼만 빨갛게 칠한 그림(`T_UI_MouseLeft`, `T_UI_MouseRight`)으로, 키보드 키는 평평한 둥근 사각(`T_UI_KeyCap`) 안에 글자로 보인다. 길게 누르는 것(`ActionHint.Hold`)은 그림 본의 자식 "고리"(`T_UI_HoldRing`, 3/4 원)를 켜서 보인다.
- 이동 수치(걷기, 달리기, 앉아 걷기 속도, 점프 높이, 서 있는 키와 앉은 키, 눈높이)는 `PlayerController` 인스펙터 값이다.
- 메인 씬은 `PlayerHud`가 조준점, 길게 누르기 게이지(F 옮기기, E 퇴근), 왼쪽 위 `상태 띠`를 보여 준다. 조작 안내는 설명 패널이 맡는다.
- `상태 띠`는 흰 한지 Image에 HorizontalLayoutGroup과 ContentSizeFitter를 붙인 한 줄이다. 왼쪽부터 `별점`(TMP, `hud.rating` "★ {0}", 소수 둘째 자리), `레벨 게이지`(어두운 바탕 위 Filled Horizontal `채움`과 가운데 `레벨` TMP `hud.level` "Lv.{0}", 검은 테두리 흰 글씨), `돈`이다. `ShopReputation.Changed`가 나면 별점을 다시 쓴다. 레벨 게이지는 보여 주는 레벨과 채움을 따로 들고 `levelFillSpeed`로 실제 값을 따라간다. 레벨이 올랐으면 1까지 채운 뒤 레벨 글자를 올리고 0부터 다시 찬다. 바탕은 `T_UI_HanjiButton`(9분할)이고, 띠를 캔버스 위 끝보다 32만큼 올려 위쪽 둥근 모서리를 화면 밖에 둔다.
- `RewardPopup`(HUD 캔버스). `CustomerSpawner.Spawned`로 손님마다 `Finished`를 듣는다(`ShopReputation.Record`보다 뒤에 이어져 `LastChange`를 읽는다). 꺼 둔 본보기 `떠오르기`(자식 `Money` `popup.money`, `Rating` `popup.rating`)를 `떠오르기 자리`에 복제하고, 손님 위치 + `faceHeight` + 카메라 오른쪽 `sideOffset` 지점을 매 프레임 화면 좌표로 바꿔 놓는다. `seconds` 동안 `riseDistance` x t² 만큼 올리고, `fadeFrom` 이후 CanvasGroup 알파를 0까지 내린다.
- 개발자 패널(`Dosirak.Player.DevPanel`, `Player` 오브젝트)은 ~로 여닫는 IMGUI 창이다. `Debug.isDebugBuild`가 아니면(출시 빌드) 꺼진다. 여는 동안 `PlayerController.MenuOpen`을 켜 커서를 풀고, 다른 메뉴가 열려 있으면 열지 않는다. 지금은 언어 버튼 넷(한국어, 영어, 중국어, 일본어)으로 `LocalizationSettings.SelectedLocale`을 바꾼다. 고른 언어는 저장하지 않는다. 배속 버튼(`speeds`, 1x~5x)은 `Time.timeScale`을 바꿔 게임 시계, 조리, 손님, 물리까지 모두 같은 배율로 빨라진다. 지금 배속은 [5x]처럼 괄호로 보인다. 패널이 사라지면(`OnDestroy`) 1배로 되돌린다. 고른 배속은 저장하지 않는다. "스토리 배달 스킵"은 다 실은 것으로 치고 `StoryGroup.SkipToVenue`로 봉투 하나를 들려 배달할 건물로 바로 보낸다. 받은 주문이 없어도 되고, 스토리를 다 끝냈으면 마지막 것을 다시 한다. 손에 든 것이 있거나 전화 중이면 누를 수 없다. "N일차 스킵"은 `DaySkip.Skip`이 그날 남은 주문(방문, 배달, 단체 전화, 배달날의 스토리)을 모두 성공한 것으로 쳐 매출, 별점, 경험치를 반영하고 다음 날로 넘긴다. 재료는 쓰지 않는다. 튜토리얼 중(1일차)에는 튜토리얼을 끝까지 건너뛴다. `tutorial`이 연결된 씬(튜토리얼)에서는 단계 스킵 버튼(1~5단계)도 나온다(5-8절).

**설명 패널 (`InfoPanel`, `Dosirak.Player`)**
- 조준점 오른쪽 고정 자리(`anchoredPosition` 인스펙터 값)에 뜬다. 맨 위에 조작 안내 칩 줄, 그 아래 주문 전표 모양 종이(이름, 눈송이, 점선, 내용물 줄, 메모, 게이지), 종이 오른쪽 밖에 체온계를 둔다. 체온계의 채움 그림(`눈금`, Filled Vertical)은 캡슐 모양 `Mask`(`눈금 틀`) 안에 있어 관 모양대로 잘린다. 모두 배민 주아체다.
- 내용은 두 곳에서 받는다. 해야 할 일을 나눠서, 패널은 그리기만 하고 무엇을 보일지는 모른다.
  - 조작 안내: `PlayerInteractor.Hints`(`IReadOnlyList<ActionHint>`). `ActionHint`는 액션, 함께 보일 다른 액션(`Alt`, 취소의 F와 오른쪽 클릭), 문구, 길게 누르기 여부다. 지금 그 대상에 실제로 할 수 있는 것만 들어 있으므로, 상관없는 물건을 들고 밥솥을 보면 안내 없이 밥솥 설명만 보인다. PoC용 `Prompt` 문자열은 같은 목록에서 만든다.
  - 대상 설명: 맞은 충돌체에서 부모 쪽으로 가장 가까운 `IInfoSource`. 그 위에 `CoversHeldItems`인 것이 있으면 그것을 쓴다(튀김기 칸에 걸린 바구니는 칸이 설명).
- 보이는 규칙. 대상 설명이 있으면 안내와 설명을 함께, 설명은 없고 안내만 있으면 안내 칩만, 둘 다 없으면 손에 든 것의 설명만 보인다. 다만 내려놓기 실루엣이 떠 있으면(`PlayerInteractor.ShowingPlacement`) 설명이 없는 대상(바닥, 벽)이라도 안내와 함께 손에 든 것의 설명을 보인다. 커서가 풀려 있으면 숨긴다. 기구를 들고 배치하는 동안은 대상이 없으니 안내 칩만 보인다.
- `InfoSheet`(`Dosirak.Interaction`, 일반 클래스)는 한 장의 설명을 담는다. 게이지는 `GaugeKind`(Cooking, Oil)로 구간 색을 고른다. `Title`, `Cold`(눈송이), `Count`(이름 줄 오른쪽 끝의 작은 개수 "40/40개"), 줄 목록(아이콘, 이름, 오른쪽 값 "x6"), `Note`(익힘 같은 한 줄), `Disabled`(지금 쓸 수 없는 대상. `InfoPanel`이 패널 전체를 `disabledAlpha`(0.6)로 흐리게 하고 메모를 `disabledNoteColor` 빨강으로 쓴다), 게이지 목록(`Gauges`. 하나마다 이름, 0~1 값, 선 자리 둘, 막대 안 글씨. `AddGauge`로 더한 순서대로 위에서부터 보인다. `InfoPanel`은 둘째부터 첫 막대를 복제해 쓴다), 체온계(0~1 온도, 얼어붙음). 패널은 매 프레임 같은 `InfoSheet`를 비우고 다시 받는다.
- `Item.Describe`: 이름은 자기 `ItemData`. 용기면 담긴 것을 종류별로 묶어 줄로 보이고, 담긴 것 중 가장 차가운 것의 온도를 체온계로, 익힘이 다르면 "익힘 섞임"을 메모로 보인다. 낱개면 자기 온도와 익힘. 자기나 담긴 것이 `KeepsInFridge`면 눈송이를 켠다.
- `FryerSlot.Describe`: 이름 "튀김기 바구니", 바구니에 담긴 것 줄, 튀김 정도 게이지(담긴 것의 평균 `CookSeconds`를 `gaugeSeconds`로 나눈 값, 막대 안 왼쪽에 %). `InfoPanel`은 게이지 막대를 `Gauge.Marks`(`goodFrom`, `burntFrom`)로 세 구간(`rawZone` 연한 노랑, `goodZone` 주황 갈색, `burntZone` 검붉은색, 색은 각 Image 값)으로 나누고, 진행률부터 끝까지를 반투명 먹색 덮개(`gaugeCover`)로 덮는다. % 글씨는 `gaugeTextFlip`(0.12)보다 차면 먹색, 덜 차면 크림색이다. 바구니가 없으면 "바구니 없음" 메모. 체온계는 보이지 않는다.
- 이름만 있는 기구(작업대, 냉장고, 쓰레기통, PC, 워머, 밥솥 등)는 `NameLabel`(`displayName` 하나)을 붙인다. 기구 프리팹에도 붙인다.
- 이전의 `FoodStatusPanel`과 `PlayerHud`의 아래 안내 글줄은 지웠다. PoC 씬은 그대로 `PoCHud`(IMGUI)를 쓴다.

---

## 7. 폰트

- 모든 글씨는 배민 주아체(`Assets/08. Fonts/BMJUA_ttf.ttf`)를 쓴다. 가게 앞 거리와 학원 상가의 간판만 예외로 검은고딕, 도현체, 나눔붓, 나눔명조를 섞는다. 학원 상가에는 구기, 연성, 독도, 송명, 큐트폰트, 개구도 쓴다. 이 글꼴들은 `ArtSource/Fonts`에 라이선스(OFL)와 함께 두고, 게임에는 그림과 모델로만 들어간다. 전화 예약 메모지의 손글씨와 정산 영수증의 흑자, 적자 도장도 예외로 나눔붓(`Assets/08. Fonts/NanumBrushScript_SDF.asset`)을 쓴다. 메인 화면 로고도 예외로 개구체를 쓴다.
- TextMeshPro용 동적 폰트 에셋은 `Assets/08. Fonts/BMJUA_SDF.asset`이다. 아틀라스 채우기 모드는 Dynamic이라 처음 쓰는 글자를 그때 아틀라스에 추가한다. 빌드할 때는 동적으로 추가된 글자를 비운다.
- `TMP Settings`의 기본 폰트를 이 에셋으로 지정했다. 새 TMP 텍스트는 따로 고르지 않아도 이 폰트가 된다.
- IMGUI는 TMP 에셋을 쓸 수 없어서, PoC HUD는 같은 TTF를 `Font`로 직접 받는다.

### 줄바꿈 검수 [확정]

화면에 보이는 문장을 새로 쓰거나 고치면 줄이 어디서 바뀌는지 반드시 확인한다. 확인하기 전에는 완료로 보지 않는다.

- 단어 중간에서 줄이 끊기면 안 된다. 줄 끝에 단어가 다 들어가지 않으면 그 단어를 통째로 다음 줄로 내린다. 예: "주방 안으로 옮 / 기자."(잘못), "주방 안으로 / 옮기자."(맞음)
- `TMP Settings`의 `Use Modern Line Breaking`(한글)을 켜 두어 띄어쓰기에서만 줄이 바뀐다. 끄지 않는다. 한 단어가 칸보다 길면 그래도 중간에서 끊기므로 문장이나 칸 폭을 고친다.
- 마지막 줄에 짧은 단어 하나만 남으면 문장을 줄여 한 줄에 넣거나, 뜻이 나뉘는 자리에서 줄을 바꾼다.
- 한 줄로 고정한 글(`NoWrap`)은 칸 밖으로 넘치거나 옆 글과 겹치지 않는지 본다. `{0}`처럼 값이 들어가는 글은 가장 긴 이름과 가장 큰 숫자를 넣어 본다.
- 확인은 플레이 모드 스크린샷으로 한다. 같은 글이 여러 곳에 보이면(HUD 패널과 PC 바탕화면 패널) 모두 본다.

---

## 7-1. 현지화

GDD의 지원 언어 4개(한국어, 영어, 중국어, 일본어)를 Unity Localization 패키지(`com.unity.localization`)로 다룬다. 새 인터페이스와 SO 종류는 만들지 않는다.

- 설정과 언어는 `Assets/02. Data/Localization/`에 있다. 언어(Locale)는 `ko`(기본), `en`, `zh-Hans`, `ja`다. `en`, `zh-Hans`, `ja`는 대체 언어(fallback)가 `ko`라, 번역이 비어 있는 키는 한국어로 보인다.
- 시작 언어는 명령줄(`-language=en`), 시스템 언어, `ko` 순서로 고른다.
- 문자열 표(String Table)는 둘이다. 둘 다 미리 읽기(preload)를 켜서 첫 프레임부터 바로 조회된다.
  - `UI`. 코드가 쓰는 글자(조작 안내, 설명 패널 메모와 게이지 이름, 상점 문구, 돈 표기). 키는 `영역.뜻` 꼴(`hint.place`, `rice.water`)이다.
  - `Names`. 물건, 기구, 상품, 메뉴, 바닥재 이름. SO는 에셋 이름(`ID_Chicken`), 씬과 프리팹의 기구는 `fixture.영문 이름`(`fixture.fryer`)이 키다.
- 코드는 정적 도우미 `Dosirak.Texts.Loc`(`Assets/01. Scripts/Texts/`)로만 조회한다. 상태가 없는 정적 메서드라 1절 원칙에 맞는다. 언어 상태는 패키지(`LocalizationSettings`)가 가진다.
  - `Loc.Get(key)`는 `UI` 표 글자, `Loc.Get(key, 값...)`은 `string.Format`으로 숫자나 이름을 끼운 글자, `Loc.Get(LocalizedString)`은 이름 필드의 글자를 준다.
  - 숫자를 끼우는 글자는 표 값에 `{0}`, `{0:N0}`처럼 적는다. 어순이 언어마다 달라도 표 값만 바꾸면 된다.
- 이름 필드는 `string` 대신 `LocalizedString`이다. `ItemData`, `ShopItemData`, `FinishData`, `MenuData`, `NameLabel`의 `nameText`, 기구(`ChickenSlicer`, `FryerOil`, `FryerSlot`, `RiceCooker`, `WarmerSlot`)의 `nameText`, `CardboardBox.contentsName`, `PcDesktop`의 앱 제목 둘이 그렇다. `DisplayName` 프로퍼티는 지금 언어 글자를 돌려준다.
- 씬에 고정된 TMP 글자(건설 모드 띠 제목, PC 앱 이름, 작업줄 나가기, 구매 버튼)는 `LocalizeStringEvent`를 붙여 표에서 받는다. 코드가 매번 덮어쓰는 글자(창 제목, 상품 줄 본, 돈)는 씬 값이 자리 표시일 뿐이다.
- 새 글자를 넣을 때는 늘 이 구조를 따른다.
  - 화면에 보이는 글자는 코드, 인스펙터 기본값, 씬 TMP에 한국어로 직접 적지 않는다.
  - 코드 글자는 `UI` 표 `ko`에 키를 더하고 `Loc.Get("키")`로 조회한다. 같은 뜻의 키가 이미 있으면 그 키를 쓴다(`common.empty` 등). 숫자나 이름을 끼우면 `Loc.Get("키", 값...)`이고, 문장을 `+`나 `$"..."`로 이어 붙이지 않는다.
  - 새 SO나 기구의 이름은 `LocalizedString` 필드로 받고 `Names` 표에 키를 더한다. SO는 에셋 이름, 기구는 `fixture.영문 이름`이 키다.
  - 씬에 고정된 TMP 글자는 `LocalizeStringEvent`로 `UI` 표 키를 받는다.
  - `en`, `zh-Hans`, `ja` 칸은 비워 두면 한국어로 보인다. 번역이 정해지면 그 칸만 채운다.
- 번역 대상이 아닌 것. 오브젝트 이름(`new GameObject("...")`, `Find("...")`), `[Tooltip]`과 `[Header]`, 로그, PoC 전용 IMGUI(`PoCHud`, `Customer` 결과 문장, `Slicer.Status`, `PlayerInteractor.Prompt`), 개발자 패널(`DevPanel`, 한국어 고정).
- 언어별 글꼴은 아직 없다. 배민 주아체에는 중국어와 일본어 글자가 없다(GDD [미정]). 정해지면 TMP 대체 글꼴이나 Localization의 에셋 표로 바꾼다.
- 빌드할 때 Localization 표는 Addressables로 묶인다. 플레이어 빌드 전에 Addressables 빌드가 함께 돌도록 둔다.

---

## 7-2. 소리와 Esc 메뉴

**믹서.** `Assets/06. Audio/AM_Main.mixer`. 그룹은 `Master` 아래 `SFX`(효과음)와 `BGM`(배경)이다. 음량은 `VolumeMaster`, `VolumeSfx`, `VolumeBgm`으로 노출한다. 모든 `AudioSource`는 이 그룹 가운데 하나로 내보낸다. 전화벨, 주문 알림, 통화 글자 소리도 `SFX`다.

**효과음 에셋.** 소리마다 `SoundData`를 `Assets/02. Data/Sounds/SD_이름.asset`으로 하나 두고, 클립은 `Assets/06. Audio/SFX/SFX_이름`에 둔다. 소리를 바꾸려면 클립이나 `SoundData` 값만 바꾼다. 코드는 바꾸지 않는다.
- 한 번 나는 소리: `SoundData.Play(위치)`가 그 자리에 재생기를 만들고 끝나면 없앤다. 싱글톤 소리 관리자는 두지 않는다.
- 이어지는 소리: `SoundLoop`의 `Amount`(0~1)를 매 프레임 정한다. 0이 되면 잦아들며 멈춘다. 튀김(`FryerSlot`, 담은 개수만큼 커짐), 고기 굽기(`FryPan`), 화구의 가스 불(`StoveBurner`), 기름 흐름(`FryerOil`, 붓기와 빼기), 슬라이서 모터(`ChickenSlicer`), 불(`FryerFire`), 소화기(`Extinguisher`)가 쓴다.

**물건 소리.** `ItemData.pickSound`(들기)와 `placeSound`(내려놓기, 넣기, 겹치기, 덮기)에 재질에 맞는 `SoundData`를 넣는다. 재생은 플레이어의 손 조작을 실행하는 `PlayerInteractor`만 한다. `Item`이 스스로 내면 씬이 시작하며 물건이 제자리에 들어갈 때도 소리가 나기 때문이다. 여러 개를 한꺼번에 옮겨도 한 프레임에 한 번만 난다. 가구와 통째로 드는 것은 `FixtureCarrier`, 버리기는 `TrashBin`이 낸다.

**지금 상태.** 2026-12-26에 사용자가 구한 소리를 넣었다. 발소리는 넣지 않기로 했다. 아직 소리가 없는 `SoundData`(바구니 올리기, 다 익음(기본 튀김기는 쓰지 않는다. 나중에 자동 튀김기가 쓴다), 밥 푸기, 쓰레기통, 가구 들기)는 클립을 비워 두었고 조용히 넘어간다. 파일을 구하면 `SFX` 폴더에 넣고 해당 `SD_`의 `clips`에 끼운다.
- 가게 뒷문은 `FridgeDoor`의 `openSound`와 `closeSound`로 여닫는 소리를 낸다. 닫는 소리는 `delay` 0.3초로 문이 닿는 때와 맞춘다. 냉장고 네 종류의 문은 `SD_Fridge_Open`과 `SD_Fridge_Close`를 쓰고, 닫는 소리는 `delay`로 문이 닿는 때와 맞춘다. 퇴근할 때(정산 창이 뜨기 전)와 배달을 나설 때는 `ShopVan.PlayDepart`가 `SD_Van_Depart`를 낸다. 플레이어가 건물로 옮겨져도 이어지게 거리와 상관없이 들린다. 되풀이하는 소리(튀김, 불, 소화기)는 끝을 처음에 겹쳐 이음매를 없앤 wav이고, 압축하면 이음매가 어긋날 수 있어 PCM으로 가져온다.
- 태권도장 유리문은 열 때 `SD_DojoDoor_Open`(`SFX_DojoDoor_Open`), 닫을 때 가게 뒷문과 같은 `SD_BackDoor_Close`를 낸다. 택배 상자를 여는 소리는 `SD_Box_Open`(`SFX_Box_Open`)이다. 여는 소리 둘은 사용자가 준 파일을 모노로 바꾸고 크기를 키운 것이다.
- 튀김이 든 바구니를 뜨거운 기름에 내리면 `SD_Fry_Lower`가 `delay` 0.25초 뒤에 난다. 작업대에 홈을 팔 때는 `SD_Well_Cut`, 메울 때는 `SD_Well_Fill`이 `TrayWellTop.Apply`에서 난다. 저장을 불러와 다시 팔 때는 나지 않는다. 영수증 소리 `SD_Receipt`는 포스기에서 배달 영수증이 나올 때(`PosTerminal.printSound`)와 정산 영수증이 뽑혀 나올 때(`ReceiptShow.printSound`) 함께 쓴다.
- 밥솥은 밥을 짓는 동안 자식 "밥 짓는 소리"의 `SoundLoop`(`SD_Cooker_Loop`)를 켜고, 다 되면 `SD_Cooker_Done`을 `doneInterval`(1.3초) 간격으로 `doneRings`(2)번 낸다. 쌀 붓는 소리(`SFX_Rice_Pour_1~2`)는 받은 파일의 고른 부분에서 0.5초씩 떼어 빠른 페이드 인과 아웃을 넣은 것이다.
- 냉장고 소음은 냉장고 프리팹의 자식 "소음"에 붙은 `SoundLoop`(`SD_Fridge_Loop`, `startAmount` 1)가 늘 낸다. 들리는 거리를 2.5m로 짧게 두어 조금만 멀어져도 들리지 않는다.
- 포장 손님이 처음 카운터에 서서 주문하는 순간 `CustomerFlowData.arriveSound`(`SD_Customer_Arrive`)가 한 번 난다. 전화 단체 손님도 난다. 배달 기사는 내지 않고, 뒷줄에서 앞 자리로 옮겨 설 때도 다시 나지 않는다. 클립은 사용자가 준 파일에서 문소리를 빼고 벨만 남긴 것이다.
- 간판 이름을 처음 걸어 불이 깜빡일 때 `ShopSign.lightSound`(`SD_Sign_Neon`)가 난다. 사용자가 잘라 준 네온 소리(1.55초)를 그대로 쓰고, 지직거리는 동안 불이 켜지게 `flicker`를 맞췄다. 소리를 바꾸면 `flicker`도 다시 맞춘다. 높낮이를 바꾸면 어긋나므로 `pitch`는 1로 둔다. 저장을 불러올 때는 깜빡임과 소리 없이 켜진 채로 둔다(`SetName`의 `lightUp`).
- 블라인드는 올릴 때와 내릴 때 같은 소리 `SD_Blind`(`SFX_Blind`)를 쓴다. `ShopBlind.Use`가 클릭한 한 장에서만 내서 3장이 겹쳐 울리지 않는다. 날을 건너뛰거나 튜토리얼을 건너뛰어 움직일 때는 나지 않는다.
- 양수 팬에서 고기가 익는 동안 나는 소리는 `SD_Grill_Loop`(`SFX_Grill_Loop`)다. 사용자가 준 파일을 끝과 처음 1초를 겹쳐 이음매 없이 반복되게 만들었다.
- 한 파일을 높낮이만 바꿔 함께 쓰는 것: `SFX_Tap`(들기, 음식), `SFX_Place_Plastic`(플라스틱 놓기, 뚜껑 닫기), `SFX_Place_Box`(종이 상자, 쌀 포대, 가구 놓기), `SFX_Bag_Rustle_1~3`(비닐봉투, 재료 팩).
- 기사 스쿠터는 `SD_Scooter_Start`와 `SD_Scooter_Loop`를 쓴다. 둘 다 사용자가 준 파일이고, 걸려 있는 소리는 끝과 처음을 겹쳐 이음매 없이 되풀이되게 만들었다. 손님이 주문을 제대로 받아 값을 내면 `RewardPopup.moneySound`(`SD_Money`)를 카메라 자리에서 튼다. 식었거나 모자란 주문에는 나지 않는다.
- 기름 붓기와 빼기, 싱크대 물 받기(`SinkBasin.flowLoop`)는 `SD_Oil_Flow`(`SFX_Oil_Pour_Loop`), 쌀 붓기와 뜨기는 `SD_Rice_Pour`(`SFX_Rice_Pour_1~2` 중 하나), 밥솥의 밥 짓기 버튼은 `SD_Cooker_Start`(튀김기 전원과 같은 `SFX_Switch`)다.
- 밥솥 뚜껑은 여는 소리(`SD_Cooker_LidOpen`)와 닫는 소리(`SD_Cooker_LidClose`)가 따로다. 닫는 소리는 `RiceCooker`가 뚜껑이 다 닫히기 `closeSoundLead`(0.05초) 전에 틀어, 부딪히는 소리가 닫히는 순간과 겹친다.
- 화구 레버와 튀김기 배유 밸브(열릴 때와 저절로 닫힐 때)는 `SD_Valve`(`SFX_Valve`, 밸브가 철컥 돌아가는 소리)를 함께 쓴다. 튀김기 전원은 신호음 `SD_Switch`다. 화구의 가스 불은 `SD_Burner_Loop`(`SFX_Burner_Loop`)다.

**배경음악과 야외 소리 (`배경 소리`, 튜토리얼 씬).** 둘 다 `BGM` 그룹이라 Esc 메뉴의 배경 슬라이더를 따른다. 클립은 `Assets/06. Audio/BGM/`에 둔다(`BGM_이름`, `AMB_이름`).
- `AreaSound`(`Dosirak.Audio`). `AudioSource`, `AudioLowPassFilter`와 함께 붙는다. 듣는 자리에서 가장 가까운 구역(`areas`, 월드 `Bounds`)까지의 거리로 크기(`volume`), 먹먹함(`cutoff`), 소리 나는 쪽(`direction`) 곡선을 읽는다. `가게 음악`의 구역은 가게 안이고, 문을 나서면 2m 안에 2D에서 3D(`배경 소리` 자리, 가게 앞쪽 가운데)로 바뀐다. 거리에 따른 크기는 `volume` 곡선만 정하고 `AudioSource`의 거리 감쇠는 쓰지 않는다. `야외 소리`의 구역은 가게 안과 학원 상가다. 구역을 옮기거나 가게를 넓히면 이 값도 고친다. 돌아앉은 방은 `areas` 대신 `room`(상자 충돌체)으로 재고, 들리기 시작할 때 처음부터 튼다. `duckedBy`에 넣은 소리들이 들리는 만큼 작아진다. `화투방 음악`이 `room`에 화투방의 `방 밝기` 상자를 쓰고, `가게 음악`과 `야외 소리`가 `화투방 음악`에 눌린다. 곡이 비어 있으면 눌리지 않는다.
- `MusicPlayer`(`Dosirak.Audio`). 곡 칸 목록(`tracks`: 이름 키, 느낌 키, 클립)을 튼다. 처음에는 고른 곡이 없다(`Current` -1). 곡이 스스로 끝나면 `gap`초 뒤 같은 곡을 처음부터 다시 튼다. 클립이 빈 칸은 건너뛴다. `Seek`는 지금 곡의 재생 위치를 옮긴다. 곡을 더하려면 `BGM` 폴더에 파일을 넣고 빈 칸에 클립과 `UI` 표의 키를 채운다.
- `MusicWindow`(`Dosirak.Shop`, `PC 화면`). 워터멜론 앱 창이다. 곡 칸 본(`rowTemplate`)을 칸 수만큼 복제한다. `PcDesktop`의 `musicButton`과 `music`이 아이콘과 창을 잇고, Esc와 오른쪽 클릭은 상점 창과 똑같이 닫는다. 음량 슬라이더는 `VolumeSettings`의 배경 줄에 `twin`으로 이어 Esc 메뉴와 값을 함께 쓴다. 진행 막대(`progress`)도 `Slider`이고, 바뀐 값을 `MusicPlayer.Seek`에 넘긴다. 그림은 `ArtSource/UI/_music_app_assets.py`가 만든다.

**클릭 소리 (`ClickSound`, `EventSystem`).** 커서가 풀린 화면(PC, 정산, 간판, Esc 메뉴)에서 누를 수 있는 버튼이나 슬라이더를 누르면 난다. 버튼마다 따로 붙이지 않는다.

**Esc 메뉴 (`PauseMenu`, `Dosirak.Player`)**
- 계속하기, 설정, 탈출, 메인 메뉴, 게임 종료를 보인다. 설정을 누르면 메뉴 판 대신 설정 창(`SettingsWindow`)이 뜨고, 뒤로 버튼이나 Esc로 메뉴에 돌아온다. 여는 동안 `Time.timeScale`을 0으로, `AudioListener.pause`를 켜서 게임과 소리를 멈춘다. `AreaSound`가 붙은 소리(가게 음악, 야외 소리, 화투방 음악)는 `ignoreListenerPause`라 이어지고, 그동안 크기가 `pausedVolume`(0.65)배로 줄고 `pausedCutoff`(5000Hz)보다 높은 소리가 깎인다. 메뉴를 여닫는 순간 바로 바뀐다. 닫으면 열기 전 배속으로 돌아간다.
- 탈출은 메뉴를 닫고 `PlayerRescue.Rescue`를 부른다. `PlayerRescue`(`Dosirak.Player`)는 `거리/투명 벽/맵 밖 받침`에 붙어 있다. 맵 10m 아래에 깐 1000 x 1000m 트리거이고, 플레이어가 닿으면 스스로도 부른다. `ShopVan.ArrivePoint`로 되돌리되 막혀 있으면 둘레의 빈 자리를 찾고(`PlayerController.CanStandAt`), 스토리 배달 중이면 `StoryTrip.Entrance`로 보낸다. `Settlement.Fade`로 화면이 다 어두워진 순간 옮기고 다시 밝힌다. 조작은 멈추지 않는다.
- 다른 화면(PC, 모니터, 건설 모드)을 닫은 Esc로는 열리지 않는다. 지난 프레임에 자유롭게 움직이고 있었을 때만 연다.
- 하루를 마칠 때만 저장되므로 나가면 오늘 한 일이 사라진다. 메인 메뉴와 종료 버튼은 빨갛게 바뀌며 안내를 보이고, 한 번 더 눌러야 나간다.
- 메인 화면의 설정은 `OpenSettings`로 설정 창만 연 것이다. 게임을 멈추지 않고, 닫기 버튼이나 Esc로 닫는다.

**설정 창 (`SettingsWindow`, `Dosirak.Player`, `Esc 메뉴`)**
- 위쪽 탭(`tabs`: 이름 키, 버튼, 쪽)으로 분류를 고르면 그 쪽만 켠다. 지금은 오디오와 그래픽이 있고, 열면 늘 첫 탭이다. 고른 탭의 버튼은 누를 수 없는 상태로 두어 노랗게 보인다. 분류를 더하려면 창 밑에 쪽과 탭 버튼을 만들어 `tabs`에 더한다.
- 음량은 움직이는 대로 바뀌고 창을 닫을 때 저장한다. 그래픽은 적용 버튼을 눌러야 바뀌고 그때 저장한다.
- 오디오 탭은 `VolumeSettings`가 맡는다. 음량 슬라이더 3개(전체, 효과음, 배경)의 값을 데시벨로 바꿔 믹서에 넣고 `PlayerPrefs`에 저장한다. 처음 값은 80%다. 전체와 효과음 슬라이더는 움직이는 동안 짧은 소리로 크기를 들려준다. 백그라운드 소리(`BackgroundSound`, 처음 값 켬)를 끄면 `OnApplicationFocus`에서 `AudioListener.volume`을 0으로 해 다른 창을 보는 동안 조용하다. 게임과 곡은 계속 흐르고, 고르는 즉시 바뀐다. 이름에 마우스를 올리면 `settings.background.tip` 설명이 뜬다.

**그래픽 탭 (`GraphicsOptions`, `Dosirak.Player`, `Esc 메뉴`)**
- 줄마다 좌우 화살표로 값을 고르면(`picked`) 글자가 주황색이 되고 적용 버튼이 켜진다. 적용을 누르면 바뀐 줄만 적용하고(`current`) 글자색과 버튼이 원래대로 돌아온다. 적용하지 않고 창을 닫으면 고른 값은 버린다. 켜고 끄는 값은 ON, OFF로 적는다. `rows`, `defaults`의 순서는 `Option`과 같고, 화면에 보이는 순서는 씬에서 줄을 놓은 자리로 정한다(그림자와 주변 음영은 프레임 제한 바로 밑). 글자는 `UI` 표의 `graphics.` 키다.
- 화면 모드와 해상도는 유니티가 기억하고, 나머지는 고른 칸 번호를 `PlayerPrefs`(`Graphics.` 이름)에 저장한다. 고를 수 있는 값(프레임 수, 배율, 그림자 단계)은 인스펙터에 있다.
- 처음 값은 수직 동기화 켬, SMAA, 배율 100%, 그림자 보통, 주변 음영 보통, 모션 블러 끔이다. 수직 동기화를 켜면 모니터가 프레임을 정하므로 프레임 제한 줄은 흐리게 잠근다.
- 설정 이름에 마우스를 올리면 `Tip` 패널이 그 줄 바로 아래에 뜬다. 글자는 `graphics.이름.tip` 키이고, 키가 없는 설정은 뜨지 않는다.
- 저장하는 것은 값이 아니라 칸 번호다. 고를 수 있는 값의 순서를 바꾸면 이미 저장된 설정이 다른 값으로 읽힌다.
- 주변 음영은 렌더러를 바꿔 고른다. `PC_Renderer`(보통, 반 해상도), `PC_Renderer_HighAO`(높음, 전체 해상도), `PC_Renderer_NoAO`(끔)이고 `PC_RPAsset`의 목록 순서가 번호다. 기능을 코드로 끄면 빌드에서 그 셰이더가 잘려 나가므로 렌더러를 나눴다. 렌더러 설정을 고치면 셋을 함께 고친다.
- 모션 블러는 `모션 블러 볼륨`(`VP_MotionBlur`)의 세기로 조절한다. 카메라가 움직일 때만 번진다.
- 안티 에일리어싱과 렌더러는 `cameras`의 카메라(메인 화면, 플레이어, 손)에 넣는다. 화면에 그리는 카메라를 더하면 여기에 넣는다.
- URP 에셋 값을 실행 중에 바꾸므로, 에디터에서는 플레이를 끝낼 때 처음 값으로 되돌린다.

**그림자 비용.**
- 주방 형광등 두 개(씬에 놓인 것만 그림자를 켰다)는 불빛의 `Culling Mask`에서 `Street` 층(9번)을 빼서 거리와 뒷마당 물건의 그림자를 만들지 않는다. 벽이 이미 막고 있어 보이는 차이가 없다. 거리 프리팹과 `가게/뒷마당`의 렌더러가 이 층이다. 벽과 뒷문은 불빛을 막아야 하므로 `Default`로 둔다. 거리에 물건을 더하면 `Street` 층에 둔다.
- 형광등 그림자의 부드러움은 `Low`다. 4K에서 1ms쯤 줄고 눈에 띄는 차이가 없다.

---

## 7-3. 메인 화면과 저장

**흐름.** 메인 화면과 게임은 같은 씬(튜토리얼 씬)이다. 씬이 열리면 `SaveSession`(정적 상태: 고른 칸 `Slot`, 불러올 저장 `Loading`)을 보고 갈린다.
- 칸을 고르지 않았으면 메인 화면이다. `MainMenu`(실행 순서 -1000)가 플레이어, HUD, 튜토리얼(`gameOnly`)을 깨어나기 전에 끄고 `메인 화면 카메라`를 켠다. 시계를 `hour`(18.25시)로 넘기고 블라인드를 올린 모습으로 바꾼다. 영업은 시작하지 않는다.
- 칸을 고르면 화면을 덮고(`화면 덮개`) 같은 씬을 다시 연다. `Loading`이 없으면 첫날 튜토리얼, 있으면 `SaveGame`이 되돌린 뒤 덮개를 걷는다.
- 에디터에서 메인 화면 없이 바로 시작하려면 `MainMenu`의 `skipInEditor`를 켠다. 이때는 저장되지 않는다.

**파일.** `SaveFiles`가 `Application.persistentDataPath/Saves/slot1~3.json`을 읽고 쓴다. 임시 파일에 다 쓴 뒤 바꿔 넣는다. 담기는 값은 `SaveData`이고, 물건은 담긴 관계를 번호(`owner`)로 적은 한 줄 목록이다.

**저장 (`SaveGame.Capture`).** `BusinessDay.DayStarted` 두 프레임 뒤에 한다. 폐기가 끝난 아침이라 익힘, 온도, 지은 밥은 적지 않는다.
- 배경음악은 곡 칸 번호가 아니라 이름 키(`music`)로 적어 곡 순서를 바꿔도 맞는 곡을 튼다(`MusicPlayer.Restore`).
- 씬에 처음부터 있는 기구와 바닥, 벽 면은 씬 안의 이름 경로로 가리킨다. 이 이름을 바꾸면 예전 저장이 그 기구를 찾지 못한다.
- 산 기구는 `Movable.Origin`(`ShopItemData`나 `StoryOrderData`), 택배 상자는 `CardboardBox.Source`로 어디서 왔는지 안다. 기구나 상자를 새로 만드는 코드를 더하면 이 값도 넣는다. 비어 있으면 콘솔에 오류가 나고 저장되지 않는다.

**이어하기 (`SaveGame.Restore`).** 씬의 물건을 모두 치우고 저장한 것으로 다시 만든다. 내솥 하나만 스토리 안내가 가리키고 있어 되쓴다. 마지막에 `BusinessDay.Restore`가 `DayStarted`를 불러 평소의 다음 날과 똑같이 준비한다.

**새 데이터.** `SaveCatalog`은 플레이와 빌드 직전에 `SaveCatalogBuilder`가 `Assets/02. Data`와 `Assets/03. Prefabs`를 훑어 다시 채운다. 물건에 새로 기억할 값(양, 더러움 등)을 더하면 `SavedItem`과 `CaptureItem`, `MakeItem`에도 넣는다.

**종이 그림.** `ArtSource/UI/_paper_assets.py`가 만든다. `T_UI_Paper`(창, 9분할), `T_UI_PaperButton`(창 안의 버튼, 9분할), `T_UI_Slip`(통화의 수락과 거절. 그림자를 함께 구워 9분할로 늘리지 않으므로 가로세로 비율을 지킨다). 메인 화면, 저장 칸, Esc 메뉴의 버튼과 왼쪽 위 상태 띠는 `T_UI_HanjiButton`(흰 한지, 9분할. 그림자와 아래 두께 포함), 저장 칸의 판은 `T_UI_HanjiPanel`(늘리지 않으므로 비율을 지킨다)이고 둘 다 `Image` 색을 입힌다. 새 창과 버튼도 이 그림을 쓴다.

**되묻는 버튼.** 한 번 더 눌러야 하는 버튼(저장 삭제, 메인 메뉴, 게임 종료)에는 `AskButton`을 붙인다. `Asked`를 켜면 빨간색 한 벌(평소, 마우스 올림, 누름)로 바뀐다. 메뉴의 버튼은 `Navigation`을 `None`으로 둔다. 그러지 않으면 한 번 누른 버튼이 선택된 채로 남아 마우스를 올려도 색이 바뀌지 않는다.

**로고.** `ArtSource/UI/_title_logo.py`가 `T_UI_TitleLogo`를 만든다. 글꼴은 `ArtSource/Fonts/Gaegu-Bold.ttf`이고, 글자가 그림에 구워지므로 게임에 글꼴을 넣지 않는다.

---

## 8. PoC 씬 재생성

- 튜토리얼 씬(`Assets/04. Scenes/Tutorial/Tutorial.unity`)은 메인 씬을 복사해 가게 안을 비운 씬이다. 건물, 조명, 블라인드, 뒷마당(택배 존, 사장 차량), 손님 스포너, 영업과 운영 시스템, HUD는 메인과 같다. 주방 기구는 작업대 1(창 아래, 위에 치킨 슬라이서와 탁상 주문 모니터), 작업대 2와 3(한가운데 붙여 정사각형), 작업대 4(앞벽 왼쪽 끝, 포장용), 튀김기 1(오른벽, 튀김 바구니 셋, `startsFull` 끔, 기름통 없음), 2층 냉장고(`P_Furn_Fridge2Door`, 튀김기 오른쪽 오른벽에 붙여 문이 주방 쪽을 본다), 쓰레기통(작업대 4와 문 사이 벽 앞)이다. 카운터에는 포스기와 작업용 PC가 있다. 벽걸이 주문 모니터는 없다. 메인 씬을 고쳐도 튜토리얼 씬에는 따라 들어가지 않는다.

- 메뉴 `Dosirak > PoC > Build Chicken Mayo Scene`을 실행하면 데이터, 프리팹, 씬(`Assets/04. Scenes/PoC/PoC_ChickenMayo.unity`)을 다시 만든다.
- 씬을 손으로 고쳤다면 재생성 시 덮어쓰이니 주의한다.

---

## 9. 에디터 설정

- Enter Play Mode Settings에서 도메인 리로드를 껐다 (`ProjectSettings/EditorSettings.asset`). 플레이 버튼을 누르면 리로드 없이 바로 시작한다.
- 씬 리로드는 켜 둔다. 플레이를 끄면 씬이 원래대로 돌아온다.
- 스크립트를 고친 뒤의 컴파일과 리로드는 그대로 일어난다. 이건 끌 수 없다.
