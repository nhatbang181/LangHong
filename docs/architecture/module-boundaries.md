# Module Boundaries và Cấu trúc Repository

**Status:** Proposed  
**Mục tiêu:** mỗi feature dễ thay, test và tách deployable mà không tạo kiến trúc ceremony quá mức

## 1. Bounded modules

### Foundation

- `Core`: result/error, clock, random, ID, guard, serialization primitives.
- `Contracts`: DTO/protocol, typed ID, version; không business behavior.
- `Configuration`: schema, manifest, validator và ruleset loader.
- `Observability`: log/metric/trace interfaces.

### Product domains

- `IdentityProfile`
- `World`
- `SocialPartyShard`
- `Combat`
- `Farming`
- `Fishing`
- `CardGame`
- `SocialActivities`
- `InventoryEconomy`
- `Housing`
- `Companions`
- `Narrative`
- `LiveOpsProgression`
- `Moderation`

Module không sở hữu UI chung hoặc SDK. Adapter vendor nằm ở Infrastructure.

`World` sở hữu deterministic overworld locomotion, shared visual/session clock, typed zone identity và transition orchestration. `Farming` vẫn sở hữu crop/animal persistence theo trusted UTC; `SocialPartyShard` sở hữu party/shard reservation; `Combat`/activity server sở hữu simulation riêng. Scene và Addressables chỉ là Infrastructure/Presentation boundary theo [ADR-0009](../adr/ADR-0009-zone-scene-addressables-and-server-topology.md).

`Housing` sở hữu home aggregate, layout revision, placement/interaction definition, visibility và published snapshot; không sở hữu social graph, inventory ledger, scene prefab hoặc realtime membership. `SocialPartyShard` sở hữu friendship/Tri Kỷ capability, invite/JoinGrant, Hometown façade assignment và HomeVisitSession membership; `Moderation` sở hữu block/evidence/policy action, `InventoryEconomy` sở hữu item instance và `World` chỉ sở hữu HomeGate/ReturnContext. Boundary và topology theo [ADR-0012](../adr/ADR-0012-instanced-home-neighborhood-and-social-access.md), [Housing spec](../features/housing/personal-home-and-interactive-furniture.md) và [social relationship spec](../features/social/friendship-close-bond-visits-and-private-messaging.md).

`Companions` sở hữu egg incubation reference, pet aggregate/growth/memory, active companion loadout và pet-interaction capability; `InventoryEconomy` vẫn sở hữu egg/cosmetic item ledger, `Housing` chỉ sở hữu placement của khay ấp/ổ/bát và `World` chỉ công bố zone pet capability. Theo [ADR-0013](../adr/ADR-0013-companion-pet-lifecycle-and-follow-authority.md), server quyết định hatch/ownership/loadout còn Presentation tự mô phỏng follower từ breadcrumb của owner, không stream pet transform mỗi tick hoặc thêm gameplay collision/power.

`LiveOpsProgression` sở hữu quest/request definition, instance progress và claim workflow, nhưng không đọc entity/repository nội bộ của Farming/Fishing/Combat/Social. Theo [ADR-0010](../adr/ADR-0010-event-fed-quest-objective-projection.md), module nguồn phát typed domain event; adapter chuyển thành contribution versioned và projector cập nhật objective idempotently. Reward vẫn qua InventoryEconomy ledger/trusted backend.

`Narrative` sở hữu dialogue graph semantics, story flag/relationship beat và dialogue session. NPC schedule/location vẫn thuộc `World`; quest progress/reward thuộc `LiveOpsProgression`/`InventoryEconomy`. Theo [ADR-0011](../adr/ADR-0011-data-driven-narrative-dialogue-and-outbox.md), Narrative chỉ đọc immutable fact snapshot qua port và trả outcome intent; stateful transition dùng expected version + transactional outbox, không gọi thẳng module khác hoặc scene object.

NPC interaction shell không trở thành module “Manager” mới. `World` public presence/schedule, `Narrative` compose dialogue/offer/reaction từ public read model, `LiveOpsProgression` public quest indicator/command và activity owner public typed entry. Presentation chỉ render một offer/indicator projection theo [NPC interaction spec](../features/narrative/npc-interaction-and-quest-presence.md).

PvE common-monster encounter nằm trong `Combat` dưới aggregate/ruleset riêng, được phép tái sử dụng combat primitives nhưng không ép AI/wave/drop vào ranked 1v1 match aggregate. `World` sở hữu zone/arena anchor, `Narrative` lore/quest framing, `LiveOpsProgression` projection và `InventoryEconomy` drop grant. `CardGame` sở hữu toàn bộ deck/hidden hand/turn/result Bài Hóng; không dùng Social hoặc Quest làm match truth.

`SocialActivities` sở hữu round/card/draw/pattern/result của các minigame xã hội ngắn như Lô Tô Hội Làng; không sở hữu party/shard membership, chat, ví hoặc quest. `SocialPartyShard` cấp reservation/membership, `InventoryEconomy` chỉ grant reward chance-neutral qua ledger, `LiveOpsProgression` nhận typed participation contribution và Presentation giữ MC/audio/VFX. Theo [ADR-0014](../adr/ADR-0014-no-stake-chance-based-social-activities.md), entry/card không được mua, chance không quyết định reward có giá trị và server là authority duy nhất. Không scaffold module/folder rỗng trước khi feature được scheduling.

## 2. Tầng trong một module

```text
Combat/
  Domain/
    Model/
    Rules/
    Events/
  Application/
    Commands/
    Queries/
    Ports/
  Contracts/
  Infrastructure/
    Networking/
    Persistence/
  Presentation/
    Views/
    Presenters/
  Tests/
    Unit/
    Integration/
  README.md
```

Không cần tạo folder rỗng trước. Chỉ thêm khi module có code thật, nhưng `README.md` và boundary phải có trước feature đầu tiên.

## 3. Unity project target

Cây đầy đủ, assembly matrix, backend/contracts/deploy và scaffold gate nằm trong [repository-and-folder-structure.md](repository-and-folder-structure.md). Tóm tắt cấp cao:

```text
Assets/_Project/
  Bootstrap/
    Client/
    Server/
  Foundation/
  Features/
  Presentation/
    UI/Prefabs/
    World/
  Content/
    Catalogs/
    Addressables/
  Editor/
  Tests/
Server~/
  Dockerfile
  Config/
CloudCode~/
  LanhHong.Backend.sln
  Modules/
docs/
```

Khi scaffold thực tế, dùng root `game/LangHong`, `backend`, `contracts`, `config`, `deploy`, `tools` và `tests` như tài liệu chi tiết; block trên chỉ minh họa boundary bên trong Unity.

Mỗi tầng/module có `.asmdef`; CI kiểm dependency graph.

## 4. Public API

Mỗi module chỉ public:

- command/query handler interface;
- immutable DTO/read model;
- domain event contract đã version;
- config schema được document.

Entity, repository implementation, SDK type và mutable collection là internal.

## 5. Cross-module pattern

- Synchronous khi cần quyết định tức thời trong cùng process: gọi port/query rõ ràng.
- Domain event cho hậu quả không cần đồng bộ: `MatchCompleted`, `CropHarvested`, `FriendJoinedParty`.
- Event handler phải idempotent; không dựa vào thứ tự giữa nhiều handler trừ khi workflow định nghĩa rõ.
- Không dùng reflection/string event bus cho core gameplay; dùng typed events.

## 6. Composition roots

- `ClientBootstrap`: bind View, input, cache, network client và application services.
- `ServerBootstrap`: bind simulation, authoritative ports, transport và structured logging.
- `MetaFunctionEntry`: bind PlayFab/Azure adapter, repository và module endpoint.
- Test composition dùng fake clock/random/repository/network.

Không resolve dependency tùy ý giữa gameplay; composition chỉ xảy ra ở root.

## 7. Ruleset và content ID

- ID là typed value (`CharacterId`, `ItemId`, `FishId`), không truyền string thô qua Domain.
- Catalog build tạo manifest và kiểm trùng/missing reference.
- Server nhận ruleset đã validate; build fail nếu config thiếu đơn vị/range/version.
- Xóa/đổi ID cần alias/migration; không reuse ID cũ cho content khác.

## 8. Module README bắt buộc

README của module ghi:

- trách nhiệm và non-goals;
- state/authority owner;
- public API/event;
- dependency được phép;
- config và version;
- persistence/schema;
- abuse/failure/reconnect;
- test/telemetry;
- ADR liên quan.
