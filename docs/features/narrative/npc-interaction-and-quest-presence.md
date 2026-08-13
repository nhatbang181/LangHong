# NPC interaction và quest presence — RPG/MMO feel gọn nhẹ

**Owner:** Narrative + World + LiveOpsProgression  
**Trạng thái:** Accepted — experience/architecture foundation; runtime pending  
**Phase:** Phase 0–1 interaction shell; content mở theo từng phase  
**Module:** Narrative orchestration; World presence; LiveOpsProgression quest truth  
**ADR liên quan:** [ADR-0009](../../adr/ADR-0009-zone-scene-addressables-and-server-topology.md), [ADR-0010](../../adr/ADR-0010-event-fed-quest-objective-projection.md), [ADR-0011](../../adr/ADR-0011-data-driven-narrative-dialogue-and-outbox.md)  
**Canonical owner cho:** NPC affordance, interaction menu, quest indicator priority, personal/shared state và post-quest reaction  
**Last reviewed:** 2026-08-13

## 1. Vấn đề và kết quả mong muốn

Làng Hóng cần cho người chơi cảm giác đang nhập vai trong một thế giới có cư dân và hoạt động, không phải chọn feature từ menu. NPC phải có mặt trong khu, phản ứng theo story/quest, dẫn người chơi tới farm/fishing/combat/Bài Hóng và thay đổi sau khi được giúp. Hệ thống cần gợi cảm giác RPG/MMO quen thuộc nhưng đủ nhỏ để một người author, test và vận hành.

Kết quả đầu: player đi tới Cô Mây, hiểu NPC có việc, nhận một quest, pin mục tiêu, hoàn thành activity, quay lại thấy icon/thoại/NPC hoặc prop đổi; toàn flow không cần cloud ở local proof và không có logic quest trong prefab.

## 2. Non-goals

- Không làm cinematic/camera cưỡng bức, full voice-over, lip-sync, romance hoặc lịch ngày phức tạp ở Phase 0–1.
- Không auto-start thoại chỉ vì player đi ngang; interaction quan trọng cần người chơi bấm chủ động.
- Không hiển thị nhiều dấu `!/?/shop/event` chồng trên một NPC hoặc red-dot toàn màn hình.
- Không cho NPC MonoBehaviour đọc inventory/quest repository, tự grant reward hoặc bật/tắt scene object.
- Không sync animation/dialogue NPC riêng cho từng player tới toàn shard; quest state cá nhân là projection phía client/trusted session.

## 3. Player flow

```mermaid
flowchart LR
    A["Thấy NPC trong world"] --> B["Đến gần + Interact"]
    B --> C["Resolver trả 1–4 offer"]
    C --> D["Talk / Quest / Activity / Service"]
    D --> E["Nhận hoặc tiếp tục quest"]
    E --> F["Pin objective + navigate mềm"]
    F --> G["Chơi Farm / Fishing / Combat / Bài Hóng"]
    G --> H["Typed event cập nhật quest"]
    H --> I["NPC chuyển ReadyToTurnIn"]
    I --> J["Thoại payoff + trusted claim/outcome"]
    J --> K["Bark / prop / khu vực đổi"]
```

NPC mặc định chỉ có prompt `Nói chuyện`. Khi có nhiều chức năng, mở interaction sheet nhỏ tối đa bốn mục; mục ưu tiên cao được chọn nhanh bằng nút Interact, giữ nút hoặc mở sheet để chọn mục khác. Quest tracker chỉ dẫn tới zone/địa điểm hợp lý; exploration quest có thể dùng vùng tìm kiếm thay vì mũi tên chính xác.

## 4. Rule và edge case

### 4.1 Một icon, một ưu tiên

| Priority | State | Overhead semantic | Default interaction |
|---:|---|---|---|
| 1 | mutation đang Sync/Resume | spinner nhỏ | tiếp tục/retry an toàn |
| 2 | `ReadyToTurnIn` | dấu hoàn thành | dialogue payoff/claim |
| 3 | objective pin cần nói với NPC | quest diamond | tiếp tục quest |
| 4 | `QuestAvailable` | dấu việc mới | preview/accept quest |
| 5 | story dialogue mới | speech sparkle | talk |
| 6 | activity/service | icon nghề | mở activity/service |
| 7 | ambient | không icon | bark/talk thường |

Chỉ render semantic cao nhất. Interaction sheet vẫn cho xem offer phụ hợp lệ; icon dùng shape + color + localized label, không chỉ màu.

### 4.2 Offer và trạng thái

- `NpcPresence`: NPC đang ở zone/anchor nào, có visible/interactable hay không; World sở hữu.
- `NpcInteractionOffer`: stable offer ID, semantic type, label key, availability, priority và typed target reference; Narrative Application compose từ public read model.
- `QuestIndicator`: projection từ quest state; không phải quest truth thứ hai.
- `PostQuestReaction`: graph/bark/prop flag versioned; không sửa prefab trực tiếp.
- Một quest `Completed` nhưng claim lỗi giữ icon Sync/Retry, không giả vờ đã nhận thưởng.
- Nếu NPC đổi lịch trong lúc player đang nói, session pin interaction tới hết bubble/choice hiện tại; sau đó refresh presence.
- Party member có thể ở cạnh và emote nhưng không chọn thoại/quest thay player. Quest cá nhân không lộ spoiler text trên nameplate người khác.

### 4.3 Cảm giác MMO mà không cần world server đắt

- Public hub hiển thị người thật, nameplate gọn, chat/emote và activity presence; NPC/location/ambience là shared presentation.
- Quest/story indicator và authored prop nhỏ có thể là **personal projection**; server không cần tạo một scene riêng cho mỗi người ở hub.
- Farm/home là snapshot/instance; fishing encounter riêng; PvE/Bài Hóng là activity room. Người chơi vẫn xuất phát và quay về cùng hub.
- Bản Tin, catch card, post-match reaction và nhật ký ghé farm biến hoạt động riêng thành câu chuyện xã hội.
- Community project thật dùng cohort/server flag riêng; không giả shared progress bằng client local state.

## 5. Authority và trust boundary

- Client gửi intent: target NPC, selected offer, graph/quest version, current session revision và idempotency key nếu effectful.
- Trusted host xác minh: NPC/offer eligibility, actor state, quest prerequisite, graph fact và proximity/rate limit khi có reward/unlock.
- World quyết định shared NPC presence/schedule; Narrative quyết định graph/session; LiveOpsProgression quyết định quest instance; InventoryEconomy quyết định reward.
- Client được predict: highlight, prompt, opening bubble, read-only bark và marker animation.
- Không tin từ client: quest available/completed, story fact, NPC schedule override, reward, relationship stage hoặc world unlock.

## 6. Data và config

| Field/ID | Owner | Source | Version/migration | Tunable? |
|---|---|---|---|---|
| NPC/presence/schedule ID | World | NPC presence catalog | stable ID + schedule version | có |
| offer ID/type/priority | Narrative Application | interaction profile | schema/content version | có |
| dialogue graph/line | Narrative/Localization | graph + String Table | graph/localization version | có |
| quest indicator/state | LiveOpsProgression projection | quest instance read model | protocol/definition version | không client-write |
| activity/service target | owner module | typed activity catalog | contract version | có |
| icon/prompt/nameplate/prefab | Presentation | theme/catalog/Localization | content version | cosmetic |

Không lưu GameObject/scene path trong offer. Typed activity/quest/dialogue reference được adapter resolve; unknown target fail closed.

## 7. Module/API/event

- Application dự kiến: `QueryNpcPresence`, `QueryNpcInteractionOffers`, `ExecuteNpcInteraction`, `PinQuestObjective`, `ResumeNpcInteraction`.
- Ports dự kiến: public World presence, Narrative graph/session, quest read model/command, activity entry, localization presentation.
- Events/read models: `NpcInteractionStartedV1`, `QuestAcceptedV1`, `QuestReadyToTurnInV1`, `NpcPostQuestReactionAvailableV1`.
- Không tạo `NpcManager` hoặc generic reflection command. Composition adapter map từng typed offer sang use case allowlisted.
- Shared interaction shell không sở hữu luật Farm/Fishing/Combat/Card; nó chỉ đưa người chơi tới owner module và render trạng thái.

## 8. UI/UX

- Author trong Editor: world prompt, one-icon quest indicator, interaction sheet 1–4 item prefab, dialogue panel, quest preview, pinned objective HUD, syncing/error/recap.
- Fast path: tap Interact chạy offer ưu tiên; long press/secondary mở sheet. Setting cho phép luôn mở sheet.
- Quest preview nêu `ai cần gì`, `activity`, `ước lượng ngắn/vừa`, `reward category`, không spoil chi tiết.
- Navigation có ba mức: exact target, search area, không marker nhưng có hint; quest chính không dùng mơ hồ để kéo thời gian.
- Có skip/reveal instant, dialogue review/recap và objective luôn đọc được khi bỏ qua thoại.
- Không khóa input bằng hội thoại dài ngoài authored story scene; bubble thường 1–3 đoạn theo Narrative Bible.

## 9. Online, failure và reconnect

- Query presence/offer cache theo catalog + read-model revision; read-only bark không gọi backend mỗi lần.
- Accept/turn-in/choice effectful dùng idempotency + expected version. Timeout giữ `Syncing`, query result trước retry.
- NPC absent/stale schedule trả vị trí mới/hint; không teleport NPC tùy tiện giữa session.
- Reconnect khôi phục pinned quest và pending dialogue checkpoint; không replay reward/outcome.
- Spam Interact/query bị debounce/rate-limit; no private dialogue text của player khác được broadcast.

## 10. Telemetry và chi phí

- Metric: time-to-first-NPC, offer-open/accept, quest comprehension, marker dependency, abandon/drop-off, dialogue skip, return-to-NPC, post-quest reaction seen.
- Cost thấp: presence/offer chủ yếu từ catalog + cached read model; backend chỉ cần accept/stateful choice/turn-in/claim và shared project update.
- MMO feel cost driver thật là hub CCU/chat/presence, không phải số NPC dialogue. Giữ hub 20–30 người theo GDD và activity instanced.
- Guardrail: không tăng backend polling theo frame/proximity; refresh theo event/revision/zone entry.

## 11. Test và acceptance criteria

- [ ] Resolver luôn trả cùng offer/priority với cùng presence/fact/quest snapshot; tối đa một overhead semantic.
- [ ] Available → Active → ReadyToTurnIn → PostQuest không cần prefab đọc quest state trực tiếp.
- [ ] Duplicate accept/turn-in/claim không tạo hai instance hoặc reward.
- [ ] Đi ngang NPC không auto-start quest/cutscene; fast reader vẫn hiểu objective.
- [ ] Prologue player nhận quest, chơi một trong ba activity và thấy NPC/world reaction.
- [ ] 80% tester biết phải làm gì sau interaction đầu; ít nhất hai NPC được nhớ vì tính cách, không chỉ icon.
- [ ] Hub có player presence/chat/emote nhưng quest cá nhân không leak/spoil và không cần dedicated activity process khi chỉ nói chuyện.
- [ ] Mobile safe-area/touch/localization/reduced-motion/color-independent cue pass.

Runtime resolver/contracts/prefab/Unity/online evidence là `PENDING USER-RUN/CI`.

## 12. Rollout

`npc_interaction_shell.dev`: Cô Mây + một quest → ba prologue mentor → internal hub → creator alpha. Activity/service offer bật theo feature flag owner module. Kill switch ẩn offer/graph version nhưng luôn giữ safe bark và cách resume pending mutation.

## 13. Docs phải cập nhật khi merge

- [x] Narrative/Quest/World boundary và canonical spec
- [x] GDD/feature index/START_HERE/production plan/CURRENT/changelog
- [ ] Interaction contracts/Application/prefab/localization khi implement
- [ ] Google Docs — `SYNC PENDING`
- [x] Static validation pass sau change set
