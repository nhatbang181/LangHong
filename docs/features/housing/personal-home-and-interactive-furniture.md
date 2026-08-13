# Nhà riêng, trang trí và đồ vật tương tác

**Owner:** Housing module; SocialPartyShard sở hữu visit/session; InventoryEconomy sở hữu vật phẩm  
**Trạng thái:** Review — future slice, chưa implement  
**Phase:** Phase 3 một phòng; mở rộng/home showcase chỉ sau gate retention, safety và device budget  
**Module:** Housing  
**ADR liên quan:** [ADR-0004](../../adr/ADR-0004-prefab-authored-ui.md), [ADR-0009](../../adr/ADR-0009-zone-scene-addressables-and-server-topology.md), [ADR-0012](../../adr/ADR-0012-instanced-home-neighborhood-and-social-access.md)  
**Canonical owner cho:** home layout, placement rule, interactive furniture, visit mode và home-session behavior  
**Last reviewed:** 2026-08-13

End-to-end navigation, action hierarchy, loading/error/notification grammar và usability gate thuộc [Social–Home UX orchestration](../social/social-home-ux-orchestration.md); spec này sở hữu Housing rule/authority/data.
Delivery status/task order và signature interaction hook `EXPLORING` nằm trong [backlog CHƯA LÀM](../../product/social-home-companion-not-implemented-backlog.md); spec này vẫn là owner của rule.

## 1. Vấn đề và kết quả mong muốn

Nhà phải là nơi người chơi thể hiện mình, tạo kỷ niệm với bạn và khoe thành quả từ farm/fishing/combat/quest; không chỉ là kho đồ đẹp. Slice đầu cần chứng minh ba giá trị:

1. đặt/sửa một căn phòng 2D nhanh, dễ hiểu trên mobile;
2. bạn bè vào nhà trong tối đa hai thao tác từ profile/Friends/invite;
3. ít nhất một cụm đồ vật tạo được khoảnh khắc chơi chung đáng nhớ mà không phát sinh economy exploit.

North-star của feature là **tỷ lệ căn nhà được sửa rồi thực sự được thăm hoặc dùng để tương tác**, không phải số furniture được bán.

## 2. Non-goals

- Không làm xây dựng tự do kiểu voxel, vật lý sandbox, scripting/mod nội thất hoặc upload asset người dùng.
- Không giữ một dedicated server chạy 24/7 cho mỗi nhà.
- Không cho visitor sửa, lấy, phá hoặc chuyển đồ của chủ nhà trong slice đầu.
- Không để ghế/giường/TV tự grant currency, item hoặc quest reward có giá trị; activity có reward phải vào workload/activity spec riêng.
- Không mở xếp hạng nhà/like có reward ở launch; tránh bot, popularity pressure và pay-to-display.
- Không mở free-text bảng hiệu/guestbook trước moderation, privacy và retention gate.
- Không dựng full Housing runtime trong Phase 0; hiện chỉ khóa boundary, data và migration seam.

## 3. Player flow

### 3.1 Về nhà và ra xóm

`Điện thoại/Bản đồ → Về Nhà → load Home snapshot → spawn tại Cửa Trong → chơi/trang trí → Ra Cửa → Xóm Nhà Tôi`.

- Nếu người chơi vừa vào từ một Hometown shard, `ReturnContext` đưa họ về đúng shard/điểm cổng cũ nếu còn hợp lệ.
- Nếu dùng **Về Nhà** trực tiếp, lúc ra cửa router cấp một `Xóm Nhà Tôi` sticky: mặt tiền của chính mình ở slot neo; slot còn lại ưu tiên Tri Kỷ/party/friends/recent positive rồi mới tới nhà Showcase opt-in.
- Không lộ vị trí realtime hoặc địa chỉ cố định của chủ nhà qua mặt tiền.

### 3.2 Trang trí

`Mở Chỉnh Nhà → chọn đồ từ kho → preview hợp lệ/không hợp lệ → xoay/đổi biến thể → đặt nhiều món → Xác nhận → trusted backend validate batch → snapshot revision mới`.

- Preview và undo trong phiên chạy local để mượt.
- Chỉ commit batch khi người chơi xác nhận hoặc qua checkpoint autosave được cấu hình; không ghi backend theo từng pixel kéo.
- Commit fail giữ local draft, chỉ rõ món/vị trí sai và cho retry/revert; không nuốt toàn bộ layout.

### 3.3 Mời và ghé nhà

`Friends/Profile/Radial → Mời về nhà hoặc Thăm nhà → policy check → card nêu chủ nhà, mode, số chỗ và thời hạn → Accept → reservation → HomeGate spawn`.

- Chủ online: accept có thể mở hoặc join `HomeVisitSession` theo demand.
- Chủ offline: nếu owner cho phép, khách xem snapshot Showcase/read-only; không giả presence, không có live chat với chủ.
- Khách rời nhà quay về `ReturnContext` hoặc safe fallback Hometown; reconnect ưu tiên lại HomeGate, không tọa độ cũ giữa đồ vật.

### 3.4 Mở cửa nhà

Tên sản phẩm Việt hóa cho home-party là **Mở Cửa Nhà**. Host chọn theme/title từ localization/preset, audience, thời lượng và activity intent. Direct invite dùng ngay trong Phase 3; public directory/scheduled party chỉ mở sau moderation + capacity gate.

## 4. Rule và edge case

### 4.1 Home state

`Uninitialized → StarterReady → Active`; mỗi layout commit đi qua `DraftLocal → CommitPending → ActiveRevision` hoặc `Rejected/Stale`.

Visit session: `Closed → SoloLoaded → Open/InviteOnly → GraceClosing → Closed`. Async snapshot không phải realtime session.

| Tình huống | Rule | Phản hồi người chơi |
|---|---|---|
| Đặt đè cửa/spawn/ô thoát | placement validator reject theo reserved footprint | highlight vùng cấm + lý do |
| Hai thiết bị sửa cùng nhà | optimistic revision; commit cũ bị stale | tải diff/reload hoặc giữ draft để đặt lại |
| Inventory thiếu món | server reject item instance không còn owned/available | đánh dấu đúng món bị thiếu |
| Đổi template nhỏ hơn | chạy dry-run; món ngoài vùng vào recovery inventory, không mất | preview danh sách ảnh hưởng trước xác nhận |
| Khách cùng dùng một ghế | interaction slot có lease/session authority | người đến sau thấy “Ghế có người ngồi rồi” |
| Chủ block khách đang ở nhà | block thắng mọi policy; kick về safe zone ngay | toast trung tính, không lộ lý do chi tiết |
| Chủ offline | chỉ snapshot được publish và đúng permission | badge “Nhà trưng bày — chủ đang vắng” |
| Session đầy/đang đóng | không overbook; reservation hết hạn có typed reason | retry/mời khi có chỗ/đi Hometown |
| Asset furniture thiếu | giữ data, hiện placeholder an toàn, không xóa record | báo content update/retry |
| Mất mạng khi commit | idempotency key + query transaction result | Syncing/Retry, không nhân đôi hoặc nuốt đồ |

### 4.2 Placement grammar

- `HomeTemplate` sở hữu floor/wall polygon, safe spawn, exit, camera bounds, placement surface và budget profile.
- `FurnitureDefinition` khai báo footprint, surface (`Floor/Wall/Tabletop/Hanging`), rotation set, collision, occlusion, interaction profile và presentation address.
- `PlacedFurniture` chỉ lưu stable item instance/definition ID, anchor/facing/variant/state và layout revision; không lưu prefab path hoặc MonoBehaviour type.
- Grid/snap step, rotation, object count, texture/memory/interaction budgets là versioned config theo device profile; không copy giới hạn của game tham khảo.
- Lối đi quan trọng phải pass reachability validator. Cosmetic occlusion dùng Y-sort/fade/outline theo GDD, không biến thành gameplay tàng hình.

### 4.3 Catalog trang trí và trạng thái sở hữu

Catalog production không phải danh sách prefab phẳng. Mỗi `FurnitureDefinition` có:

- stable `definitionId`, category/subcategory, collection/theme, rarity cosmetic, tags tìm kiếm đã localize;
- `InventoryItemDefinitionId`, stack/unique rule, tradable=false mặc định và unlock source read-only;
- surface/footprint/pivot/rotation set, collision/occlusion, wall-depth/tabletop slots và interaction profile;
- palette/material/variant IDs; variant không tạo item mới nếu chỉ đổi màu cosmetic theo economy rule;
- client presentation address, thumbnail/icon address, server validation blob và content version;
- device cost weight: renderer/sprite-atlas/material/animation/audio/interaction weight, không chỉ object count.

Category MVP:

| Nhóm | Ví dụ Việt hóa | Placement |
|---|---|---|
| Kết cấu | sàn gạch bông, vách gỗ, màu tường, cửa sổ | surface/room style |
| Bàn ghế | bàn trà, ghế đẩu, ghế bố, phản gỗ | floor + occupancy slot |
| Sinh hoạt | radio–cassette, TV cũ, quạt máy, tủ chén | floor/tabletop + optional preset |
| Bếp/mâm | bếp dầu, nồi, chén, mâm cơm, hũ gia vị | floor/tabletop; no arbitrary crafting |
| Trưng bày | bể cá, trophy, ảnh, kệ đồ, tủ kính | floor/wall/tabletop + inspect |
| Ánh sáng/trang trí | đèn bàn, dây cờ, bình hoa, lịch | floor/wall/tabletop; cosmetic state |
| Sở thích/xã hội | đàn, karaoke preset, bàn cờ portal, photo spot | registered interaction only |
| Pet | ổ nằm, bát ăn, khay ấp trứng, đồ chơi | companion affordance, no stat power |

Item instance có đúng một location state: `Inventory`, `ReservedByDraft`, `Placed(HomeId, LayoutRevision)`, `RecoveryInventory` hoặc `Consumed` nếu definition thật sự consumable. Không copy cùng một item unique vào nhiều nhà bằng retry/race.

### 4.4 Edit command, draft và save contract

Editor tạo local `HomeLayoutDraft` trên base revision và ghi command log nhỏ:

- `PlaceItem`, `MoveItem`, `RotateItem`, `ChangeVariant`, `StowItem`;
- `ChangeWallStyle`, `ChangeFloorStyle`, `ChangeRoomTheme`;
- `BatchMove/Stow` chỉ mở khi UX/device test pass; không cần cho first slice.

Rule:

1. Undo/Redo chỉ sửa draft; không gọi backend mỗi action.
2. Draft autosave local theo debounce/app-background checkpoint; không đồng nghĩa server commit.
3. `CommitLayoutBatch` gửi base revision + command batch + idempotency key. Backend replay trên canonical snapshot, validate ownership/footprint/path/budget rồi transactionally cập nhật item locations + layout revision.
4. Validation trả per-command typed result và canonical diff. Client không parse string hoặc bỏ toàn bộ draft nếu một món fail.
5. Stale revision mở three-way comparison `base / server current / local draft`; auto-reapply command không xung đột, highlight phần cần chọn.
6. App crash/reinstall chỉ restore draft nếu local/cloud draft policy cho phép; active canonical layout không bao giờ phụ thuộc draft chưa commit.
7. Nút `Cất hết` là destructive batch có preview/count/confirm và recovery; không xóa item/layout record.

Room/style changes phải chạy dry-run. Nếu template/surface biến mất, affected items chuyển `RecoveryInventory` trong cùng migration transaction; không thả ra world hoặc âm thầm xóa.

### 4.5 Budget, hiệu năng và asset delivery

Mỗi `HomeBudgetProfile` theo device/content version có nhiều trục:

- placed item count và occupied footprint;
- renderer/sprite-atlas/material/animation/audio weight;
- active interaction/occupancy slot;
- texture memory estimate, load batch và occlusion complexity;
- visitor/session capacity được config riêng, không suy từ số đồ.

Editor hiển thị budget bar/counter có category reason. Khi gần cap, ưu tiên cảnh báo sớm; khi vượt cap, chỉ block command mới gây vượt và giữ draft. Không copy giới hạn số món từ game tham khảo.

Asset delivery:

- client map `definitionId + variantId → AssetReference`; server chỉ load validation blob/interaction ruleset, không sprite/audio;
- thumbnail dùng atlas/variant riêng và lazy load; không load prefab full chỉ để hiện inventory palette;
- missing asset dùng placeholder giữ footprint/pivot/collision an toàn và report content version; không xóa placed record;
- catalog/layout/release manifest pin compatibility; content deprecate cần alias/migration trước khi gỡ Addressable;
- prompt/raw source/provenance không nằm trong runtime group; asset ship phải qua AI provenance/art/technical/rights gate.

### 4.6 Interaction whitelist

MVP chỉ cho interaction profile đã đăng ký, không script tùy ý:

| Profile | Shared state | Authority | Economy |
|---|---|---|---|
| `Seat` / `RestPose` | slot occupancy + paired pose opt-in | HomeVisitSession | không |
| `OpenClose` / `LightToggle` | cosmetic state phiên hoặc owner-persisted allowlist | session/backend theo definition | không |
| `MusicPreset` / `TVPreset` | preset ID, volume local | session policy; audio mute local | không |
| `AquariumInspect` / `TrophyInspect` | read-only collection card | Housing read model | không |
| `PhotoSpot` | participant consent + pose anchor | session | cosmetic output |
| `TableGamePortal` / `ArcadePortal` | chỉ là entry sang activity session | Activity owner | reward theo activity spec |

## 5. Authority và trust boundary

- Client gửi intent: preview/commit layout batch, publish snapshot, đổi visibility, open/close visit session, invite/accept/leave và interact furniture.
- Backend xác minh: owner, item ownership/reservation, template/surface/footprint/budget/reachability, expected revision, privacy/block, session capacity và interaction slot.
- Backend quyết định: active layout revision, item reservation, published snapshot, visibility và durable cosmetic object state.
- HomeVisitSession quyết định: member list, spawn, occupancy lease, shared toggle/preset và kick/close.
- Client được predict: placement preview, local undo, avatar approach/animation anticipation và purely local audio/FX.
- Không tin từ client: item ownership, collision exemption, guest permission, furniture reward, slot occupancy hoặc published thumbnail metadata.

## 6. Data và config

| Field/ID | Owner | Source | Version/migration | Tunable? |
|---|---|---|---|---|
| `HomeId`, owner, template ID | Housing | backend aggregate | schema + template migration | không live |
| layout revision + placed furniture | Housing | snapshot/event log tối thiểu | optimistic version + recovery | không live |
| furniture definition/footprint/surface | Housing content | server ruleset + client catalog | definition version/alias | content deploy |
| item instance/ownership | InventoryEconomy | ledger/inventory | transaction/version | không |
| visibility/join policy | Housing + Social | privacy config/owner preference | policy version | có |
| published façade/showcase card | Housing read model | materialized projection | rebuildable | có |
| interaction profile/slot/cooldown | Housing | versioned ruleset | pin session version | có |
| scene/prefab/sprite/audio | Presentation | Addressables catalog | release manifest | cosmetic |
| title/theme/system text | Localization | String Table | locale version | có |

Schema đầu phải giữ extension bag có kiểm soát hoặc versioned migration cho wall/floor/outdoor room sau này; không nhét field không hiểu vào runtime silently.

## 7. Module/API/event

- Application command: `InitializeHome`, `PreviewLayout` (local port), `CommitLayoutBatch`, `ChangeHomeVisibility`, `PublishHomeSnapshot`, `OpenHomeVisit`, `CloseHomeVisit`, `RequestFurnitureInteraction`.
- Query: `GetHomeLayout`, `GetHomeShowcaseCard`, `GetVisitPolicy`, `GetFurnitureAffordances`.
- Social command nằm ở SocialPartyShard: `InviteToHome`, `AcceptHomeInvite`, `RequestHomeVisit`, `LeaveHomeVisit`.
- Domain event: `HomeLayoutCommittedV1`, `HomeVisibilityChangedV1`, `HomeSnapshotPublishedV1`, `HomeVisitStartedV1`, `HomeVisitEndedV1`, `FurnitureInteractionCompletedV1`.
- InventoryEconomy adapter reserve/release món khi layout commit; LiveOpsProgression chỉ nhận normalized contribution qua ADR-0010.
- World chỉ sở hữu `ZoneId/HomeGate/ReturnContext`; không đọc layout.
- Dependency mới: không có vendor trong Domain/Application; persistence, session host, Addressables và moderation là adapter.

## 8. UI/UX

- Áp dụng golden flow, ReturnContext, async-action grammar và notification budget trong [Social–Home UX orchestration](../social/social-home-ux-orchestration.md); không tự tạo luồng khác trong prefab.
- Author trong Editor: Home HUD, Edit Mode screen, inventory palette/item prefab, placement inspector, conflict/recovery modal, invite card, visit permission, visitor tray và interaction prompt.
- Không dựng hierarchy runtime; dynamic inventory/visitor list chỉ pool prefab đã author.
- Placement cần grid/footprint overlay, valid/invalid không chỉ phân biệt bằng màu, undo/redo, count/budget indicator và “Cất hết món đang chọn” an toàn.
- Mobile: drag không che điểm đặt; có nudge/rotate buttons lớn, safe area và confirm khi rời draft chưa lưu.
- Visitor luôn thấy owner/visit mode, lối ra, report/block và quy tắc “chỉ xem/chỉ dùng”; owner thấy join/leave + visitor count nhưng không toast spam.
- Offline/showcase ghi rõ trạng thái; không làm avatar giả hoặc typing giả.
- Editor phải dùng đầy đủ bằng tap + nudge/rotate, không buộc drag chính xác; giữ search/category/scroll/draft khi mở inspector, transition hoặc recover conflict.

## 9. Online, failure và reconnect

- Layout commit là idempotent batch với expected revision; retry bounded và query result trước resend.
- Home snapshot được cache; realtime session chỉ mở khi có ít nhất một người cần shared state và đóng sau grace config.
- Reconnect dùng session reservation ngắn và spawn lại HomeGate; không khôi phục occupancy lease cũ nếu đã hết hạn.
- Block/mute/privacy thay đổi phải invalidate invite/reservation/cache nhanh; block kick visitor hiện tại.
- Rate limit invite, visit request, publish, interaction spam và layout commit; audit mutation liên quan inventory.
- Không gửi full layout qua public Hometown directory; chỉ façade/showcase card tối thiểu.

## 10. Telemetry và chi phí

- Câu hỏi: người chơi có tạo identity, mời bạn và dùng đồ cùng nhau hay chỉ mở editor một lần?
- Event/metric: edit start/commit/fail, time-to-first-valid-placement, undo/recovery, home visit funnel, invite accept, visit duration, interactions/visit, repeat visitor, publish opt-in, block/report/kick và return success.
- Cost driver: snapshot bytes/revision, catalog/asset egress, validation writes, showcase projection/cache, active visit-session minute, interaction message và moderation evidence.
- Cost control: batch edit; snapshot + revision thay vì server tick; façade card nhỏ; DGS on-demand; async offline visit; không render thumbnail server theo mỗi thay đổi; không free-text launch.
- Alert/SLO: commit error/stale spike, snapshot load p95, allocation-to-home-ready, missing asset rate, session cost/visit-minute và moderation rate.

## 11. Test và acceptance criteria

- [ ] Pure placement test phủ surface, footprint, rotation, reserved path, budget, inventory và deterministic result.
- [ ] Batch commit idempotent; stale revision không nuốt layout hoặc duplicate item.
- [ ] Template migration dry-run/recovery inventory/rollback pass.
- [ ] Invite → reservation → HomeGate → leave/return pass; private/full/expired/blocked có typed UX.
- [ ] Block trong phiên kick an toàn và xóa join/presence/showcase eligibility ở cả hai phía.
- [ ] Hai người tranh một interaction slot không desync; reconnect không nhân đôi lease.
- [ ] Offline snapshot không mở DGS, không lộ presence và không cho mutation.
- [ ] Target-device test với layout ở budget ceiling giữ FPS/memory/load-time được chốt trước content scale.
- [ ] Playtest chứng minh một cụm đồ tương tác tạo được lời mời/ảnh/kỷ niệm tự nhiên, không cần reward kinh tế.

Toàn bộ runtime/UI/backend/load/device evidence hiện `PENDING USER-RUN/CI`; tài liệu này không phải claim đã ship.

## 12. Rollout

1. Local one-room editor, starter catalog, save migration; feature flag dev.
2. Internal async snapshot + friend-only visit; no free text, no reward.
3. Creator alpha direct invite, on-demand visit session, một cụm `Seat/PhotoSpot/MusicPreset`.
4. Phase 3 public slice: một phòng, Hometown façade, invite/friends/party privacy và capped preset reactions.
5. Chỉ sau data: outdoor plot, co-decorate permission, Mở Cửa Nhà directory, tabletop activity portal và curated Home Showcase.

Kill switch riêng cho publish, offline visit, public showcase, shared interaction và realtime visit; rollback luôn giữ layout/inventory.

## 13. Docs phải cập nhật khi merge

- [x] GDD, ADR-0012, feature/index, architecture boundary, plan, CURRENT/changelog
- [ ] Housing module README/API/schema khi bắt đầu implementation
- [ ] Manual Unity authoring/validation guide khi có prefab/scene/catalog
- [ ] Google Docs — `SYNC PENDING`
- [ ] Static validation pass sau change set
