# Thú cưng từ trứng, nở và đi theo

**Owner:** Companions; InventoryEconomy sở hữu trứng/item; Housing sở hữu placement ổ/bát/khay ấp  
**Trạng thái:** Review — future vertical slice, chưa implement  
**Phase:** Phase 3 one-egg/one-pet proof nếu không làm trượt Farm/Home gate; roster/progression sau data  
**Module:** Companions  
**ADR liên quan:** [ADR-0001](../../adr/ADR-0001-modular-monolith-and-boundaries.md), [ADR-0009](../../adr/ADR-0009-zone-scene-addressables-and-server-topology.md), [ADR-0013](../../adr/ADR-0013-companion-pet-lifecycle-and-follow-authority.md)  
**Canonical owner cho:** egg lifecycle, hatch result, pet identity/growth, active companion loadout, follow presentation và pet interaction boundary  
**Last reviewed:** 2026-08-13

Delivery status/task order và pet personality/flavor hook `EXPLORING` nằm trong [backlog CHƯA LÀM](../../product/social-home-companion-not-implemented-backlog.md); lifecycle/authority trong spec này không đổi theo idea candidate.

## 1. Vấn đề và kết quả mong muốn

Pet phải tạo cảm giác “mình nuôi một sinh vật từ lúc còn là trứng” và tăng biểu đạt/social warmth trong hub, nhà và farm mà không trở thành stat stick hoặc workload realtime đắt tiền. Slice đầu cần chứng minh:

- nhận một trứng có nguồn gốc rõ, đặt vào khay ấp và hiểu khi nào nở;
- khoảnh khắc nở đáng nhớ, đặt tên an toàn và pet trở thành entity bền vững;
- chọn pet đi theo, pet bám mượt/không kẹt/không cản đường trên mobile;
- người khác thấy đúng species/skin/accessory nhưng server không replicate transform pet mỗi frame;
- pet có phản ứng nhỏ trong nhà/farm/social mà không tạo FOMO, đói chết hay power.

North-star: tỷ lệ `egg acquired → hatched → active companion → repeated pet interaction`, cùng guardrail FPS, network bytes, nuisance mute/hide và pet-content production cost.

## 2. Non-goals

- Không pet combat, damage/buff, auto-loot, farm yield, fishing luck hoặc rank power.
- Không pet chết/bỏ đi, bệnh nặng, hunger punishment hoặc streak bắt đăng nhập.
- Không breeding/genetics/trading/pet market, multiple active followers hoặc pet PvP trong first slice.
- Không paid random egg/gacha. MVP egg cho biết species/family và hatch result deterministic; mystery egg cần odds/legal/economy ADR riêng.
- Không network Rigidbody2D/NavMesh pet, không gửi pet position/velocity mỗi tick.
- Không cho pet collision chặn người/door/placement hoặc làm source of truth cho quest/hit.
- Không implement trong Phase 0; chỉ khóa module/data/authority/migration seam.

## 3. Player flow

### 3.1 Nhận và ấp trứng

`Quest/Shop/Event reward → preview Trứng + species/variant outcome → Grant transaction → Inventory → Về Nhà → đặt vào Khay Ấp → Bắt đầu ấp`.

- First slice dùng **Trứng Quê Nhà** biết trước pet sẽ nở; variant/palette cũng hiện trước nếu đã khóa.
- Incubation dựa trusted UTC duration/config. Người chơi có thể chạm/nghe/kể chuyện/giữ ấm theo preset để thấy egg reaction và nhận memory/cosmetic mood; không rút ngắn bằng spam hoặc tạo rarity/power.
- Home không có khay ấp thì quest tặng/đặt starter khay bằng typed tutorial; không hard-code prefab/item ID.

### 3.2 Nở

`ReadyToHatch → người chơi bấm Nở → server idempotent hatch transaction → short authored reveal → đặt tên hoặc để tên gợi ý → Pet Roster`.

- Không auto nở ngoài màn khiến mất khoảnh khắc; trusted state chỉ chuyển Ready.
- Reveal có skip/reduced-motion; pet record được tạo trước cinematic. App crash/reconnect mở lại summary, không duplicate/mất pet.
- Tên pet qua normalization/moderation; fail giữ draft và có tên mặc định localize.

### 3.3 Chọn đi theo

`Pet Roster/Home interaction → Cho đi theo → server set ActiveCompanionId → Presentation spawn/load pet → pet xuất hiện bằng cue cạnh safe anchor`.

- Một active pet per player trong first slice, config không hard-code.
- Đổi pet không cần despawn world object từ server; loadout revision phát cho observers, client transition presentation an toàn.
- Zone không cho pet: pet chuyển `HiddenByZone`, vẫn active loadout và tự trở lại khi vào zone allowed.

### 3.4 Tương tác hằng ngày và social

- Owner tap pet: Gọi tên / Vuốt / Chơi preset / Chụp ảnh / Về ổ / Đổi phụ kiện.
- Friend/visitor tap pet: Xem hồ sơ / Xin vuốt / Emote; owner privacy có thể `Friends/Party/Nobody` và paired motion cần consent.
- Home/farm: pet chọn idle anchor gần ổ, bát, đồ chơi hoặc owner; behavior chỉ presentation/read model.
- Pet Memory ghi mốc nở, lần đầu về nhà/đi chợ/chụp ảnh bằng event có cap; không event per frame.

## 4. Rule và state machine

### 4.1 Egg lifecycle

```text
EggOwned → Incubating → ReadyToHatch → HatchCommitting → Hatched
                 ↘ PausedByContentError / RecoveryRequired
```

| Tình huống | Rule | UX |
|---|---|---|
| Start incubation retry | idempotency + exact egg instance; một active incubator slot | trả cùng incubation record |
| Trusted time reached | state Ready; không auto-create pet | egg crack cue + CTA Nở |
| Client đổi clock | không ảnh hưởng server-ready time | hiển thị synced/retry |
| Hatch timeout/crash | query transaction by idempotency; pet may already exist | resume summary/reveal, no duplicate |
| Content definition missing | fail closed, giữ egg/state | placeholder + support/retry, không consume |
| Name reject | pet đã tồn tại với safe default/pending rename | inline reason, giữ draft |
| Duplicate pet/egg grant | Economy ledger/idempotency; no silent conversion | canonical receipt |

### 4.2 Pet lifecycle/loadout

```text
Baby → Young → Adult

Rostered ↔ ActiveCompanion
ActiveCompanion → HiddenByZone → ActiveCompanion
```

- First slice có thể giữ `Baby` vĩnh viễn về presentation; growth fields vẫn versioned để không migration phá save.
- Growth dựa trusted time + capped meaningful care/activity contribution, không daily streak. Growth chỉ mở animation/cosmetic/interaction, không power.
- Remove/delete pet không có ở player UI; account rollback/support dùng audited operation riêng.
- Favorite/nickname/accessory là profile/loadout revision; accessory không thay pet species identity.

## 5. Follow presentation — mượt mà không tốn mạng

### 5.1 Local algorithm

Pet là Presentation follower không collision:

1. ghi breadcrumb từ owner rendered/interpolated position theo distance/time threshold config;
2. pet chọn điểm breadcrumb sau owner bằng follow distance/formation slot;
3. chạy/walk/idle theo distance bands, acceleration và animation profile;
4. nếu path đơn giản bị chắn, thử nearby safe offset/anchor; không dùng dynamic physics làm truth;
5. nếu quá xa, offscreen đủ lâu, transition/teleport hoặc path invalid, dùng `CatchUpCue` (bụi/lá/bóng) rồi snap tới safe rear anchor;
6. khi owner idle, pet chọn bounded idle behavior từ deterministic cosmetic seed, không rời camera/critical path.

Follow profile là config theo species/zone: follow distance, walk/run threshold, max lag, catch-up threshold, idle radius, animation cues và allowed surface tags. Không magic number trong MonoBehaviour.

### 5.2 Remote observers

- Server/profile replicate `ActiveCompanionLoadout {petId, speciesId, variantId, accessoryIds, loadoutRevision}` cùng presence/join snapshot, không pet transform stream.
- Mỗi observer tự mô phỏng follower từ owner remote interpolated breadcrumbs. Sai khác cosmetic nhỏ giữa clients được chấp nhận vì pet không collision/gameplay authority.
- Loadout change/event có reliable versioned update; missing asset dùng safe placeholder/hide, không spawn wrong species.
- Interest management: chỉ load/render pet khi owner trong relevant cell/party/home; distance LOD giảm animation/audio/particles, không poll backend.
- Crowd/event/low-end profile có thể hide remote pets hoặc chỉ hiện party/friends theo preference; owner pet không bị báo mất.

### 5.3 Zone behavior

| Zone | Default | Rule |
|---|---|---|
| Home/Farm/Hometown/Hub | visible | follow + contextual idle anchors |
| Fishing | visible nếu không che prompt | settle at bank/owner anchor; no fish result effect |
| CardGame/social room | config | idle at seat/spectator anchor hoặc hidden |
| Ranked Combat | hidden | zero hitbox/stat/presentation distraction |
| PvE | hidden first slice | combat-pet là feature khác, không reuse cosmetic follower |
| Cutscene/tutorial | authored override | restore active state after exit |

## 6. Authority và trust boundary

- Client gửi intent: start incubation, hatch, rename, set active companion, equip cosmetic, request pet interaction và acknowledgement.
- InventoryEconomy xác minh/quyết định: egg/item ownership, reserve/consume/grant ledger và idempotency.
- Companions backend xác minh/quyết định: egg lifecycle/readiness, pet creation/identity/growth, active loadout revision, privacy và memory contribution cap.
- Session/World quyết định: zone pet capability/interest set; không quyết định pet identity/growth.
- Client được predict: follow position/animation, idle/catch-up cue, local audio và interaction anticipation.
- Không tin từ client: hatch ready/result/species/variant, growth/care amount, active ownership, cosmetic entitlement hoặc social interaction completion.

## 7. Data và config

| Field/ID | Owner | Source | Version/migration | Tunable? |
|---|---|---|---|---|
| egg instance/item definition | InventoryEconomy | ledger/catalog | economy version | không |
| egg species/result mapping | Companions ruleset | server config | definition version pin | content deploy |
| incubation ID/state/start/ready time | Companions | persistence | schema/expected revision | duration config |
| pet ID/species/variant/birth/name | Companions | pet aggregate | schema/name policy version | không live |
| growth stage/progress | Companions | aggregate + contribution | ruleset version/migration | có |
| active loadout/accessories/revision | Companions | profile/read model | optimistic revision | có |
| interaction/privacy/memory | Companions/Social | policy + capped events | version/retention | có |
| follow/idle/LOD/zone profile | client content + server capability | ScriptableObject/catalog/ruleset | content version | có |
| sprite/animation/audio/VFX | Presentation | Addressables | release manifest | cosmetic |
| egg/pet/name/error text | Localization | String Table | locale version | có |

`PetDefinition` server blob không chứa sprite/audio/Animator. Client definition không chứa hatch odds/reward truth. Species/egg/item IDs không hard-code trong View.

## 8. Module/API/event

- Command: `StartEggIncubation`, `HatchEgg`, `RenamePet`, `SetActiveCompanion`, `EquipPetCosmetic`, `RequestPetInteraction`.
- Query: `GetEggIncubation`, `GetPetRoster`, `GetActiveCompanionLoadout`, `GetPetInteractionCapabilities`.
- Domain: `EggIncubationState`, `PetProfile`, `PetGrowthState`, `ActiveCompanionLoadout`; clock/random/ID qua ports.
- Event: `EggIncubationStartedV1`, `EggReadyToHatchV1`, `PetHatchedV1`, `ActiveCompanionChangedV1`, `PetGrowthStageChangedV1`, `PetInteractionCompletedV1`.
- Economy adapter transactionally consume/reserve egg and create pet grant/outbox; Social/Quest consume normalized events, không đọc aggregate.
- Presentation: `PetFollowerPresenter`, `PetBreadcrumbSource`, `PetZoneVisibilityPresenter`, `PetInteractionView`; không `PetManager` singleton.
- Dependency mới: không vendor. Future pathfinding/behavior tool phải nằm Infrastructure/Presentation, không Domain.

## 9. UI/UX

- Editor-authored: Egg inventory card, Hatch Preview, Incubator status, Ready CTA, Hatch Reveal, Name sheet, Pet Roster/card/profile, Active badge, interaction sheet và privacy.
- Preview trước incubation nêu species/variant, trusted time estimate và “không cần đăng nhập liên tục”. Không countdown giả theo client clock.
- Hatch reveal ngắn, skip/reduced motion, resume-safe; server success không phụ thuộc animation event.
- One-tap `Cho đi theo/Về ổ` trên pet card; unavailable zone có reason, không làm người chơi tưởng pet mất.
- Catch-up/teleport dùng cue dễ thương nhưng không flash/camera shake bắt buộc; pet audio có volume/mute riêng.
- Remote-pet visibility preference: All/Friends & Party/My Pet Only theo capability, với clear trade-off performance/crowd.
- Tên/copy Việt hóa vui nhưng không chọc giống vùng miền hoặc xấu hổ người chơi vì không chăm hằng ngày.

## 10. Online, failure và reconnect

- Egg/hatch/loadout mutation idempotent + expected revision; transaction/outbox tránh consume egg mà không tạo pet.
- Reconnect query canonical incubation/pet/loadout; reveal summary resume, không replay grant.
- Server time is truth; offline elapsed cập nhật Ready/Growth khi query hoặc scheduled projection, không cần DGS.
- Loadout presence update coalesce; interest clients ignore stale revision.
- Zone transition despawn/pool pet presentation rồi restore from active loadout; no DontDestroy duplicate.
- Missing/corrupt pet asset hide/placeholder + telemetry; aggregate không bị sửa/xóa.
- Rate limit rename/interaction; moderate name; block/privacy chặn visitor interaction ngay.

## 11. Telemetry và chi phí

- Funnel: egg source → incubation start → ready → hatch → name → activate → repeated sessions.
- Feel: pet visible time, follow catch-up frequency, stuck/snap/offscreen, interaction/photo, remote-hide setting và pet-related frame cost.
- Safety: name reject/report, unwanted interaction deny/block correlation.
- Cost: egg/pet persistence writes, trusted time queries, loadout presence bytes, asset egress, moderation và interaction events.
- Cost control: zero per-frame pet network stream, one active pet, client follow, interest/LOD, capped memory events, no DGS for incubation/growth.
- Alert: hatch transaction mismatch, duplicate/missing pet, active loadout stale rate, catch-up excessive và asset missing.

## 12. Test và acceptance criteria

- [ ] Pure egg state test: trusted time, invalid transition, duplicate start/hatch, config/version validation.
- [ ] Economy + Companions transaction/outbox proves no consume-without-pet and no duplicate pet on retry/crash.
- [ ] Active loadout ownership/revision/zone hide/restore and stale observer update test.
- [ ] Follow presenter uses no Rigidbody2D/gameplay collision; breadcrumb/catch-up deterministic for same rendered path/config.
- [ ] Remote clients receive loadout/event only, no pet transform message per tick; network byte budget proof.
- [ ] Hub/Home/Farm transition, pooling, reconnect and missing-asset path do not duplicate/lose pet.
- [ ] Target-device crowd profile with configured visible remote pets meets FPS/memory/load target.
- [ ] Hatch/name/roster/privacy/reduced-motion/remote-hide prefab UX pass.
- [ ] Playtest confirms egg anticipation + hatch + follow is delightful without hunger/FOMO/power pressure.

Runtime/backend/UI/art/device/network evidence hiện `PENDING USER-RUN/CI`.

## 13. Rollout

1. Spec/ADR/data schema + one placeholder egg/pet definition; no runtime grant.
2. Local fake egg state + follower graybox on one pet, one zone; no backend/economy.
3. Internal trusted incubation/hatch transaction + Home incubator + Hub/Home/Farm follow.
4. Phase 3 flag: one deterministic starter egg, one species with a few cosmetic variants, owner/friend interaction.
5. Sau device/safety/retention data: more species/accessories, growth stages, memory album và pet furniture set.
6. Mystery egg/breeding/pet minigame/combat pet chỉ bằng separate spec/ADR; không lén mở từ field dự phòng.

Kill switch tách hatch grant, remote pet visibility, interaction, growth và cosmetic equip; disable presentation không mất pet aggregate.

## 14. Docs phải cập nhật khi merge

- [x] GDD, ADR-0013, architecture/module boundary, feature/index, plan/CURRENT/changelog
- [ ] Companions module README/asmdef/contracts/schema khi scaffold code
- [ ] Art brief/provenance/import/animation profile khi tạo egg/pet asset
- [ ] Manual Unity validation guide trước prefab/follower/device test
- [ ] Google Docs — `SYNC PENDING`
- [ ] Static validation pass sau change set
