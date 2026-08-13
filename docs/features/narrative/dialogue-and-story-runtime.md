# Dialogue and story runtime — graph, fact và outcome

**Owner:** Narrative module  
**Trạng thái:** Accepted — bounded foundation  
**Phase:** Phase 0–1 foundation/content proof; mở rộng theo phase feature  
**Module:** Narrative  
**ADR liên quan:** [ADR-0001](../../adr/ADR-0001-modular-monolith-and-boundaries.md), [ADR-0010](../../adr/ADR-0010-event-fed-quest-objective-projection.md), [ADR-0011](../../adr/ADR-0011-data-driven-narrative-dialogue-and-outbox.md)  
**Canonical owner cho:** dialogue graph semantics, condition/fact, session transition, outcome boundary và presentation states  
**Last reviewed:** 2026-08-13

## 1. Vấn đề và kết quả mong muốn

NPC cần nói khác giọng, nhớ story fact và mở quest/world beat mà không nhét logic vào prefab/MonoBehaviour. Writer phải thêm một graph nhỏ bằng data, validator bắt lỗi trước Unity và pure engine trả cùng transition với cùng graph/context/input. Prologue đầu chứng minh người chơi hiểu premise, nhận ra ít nhất hai giọng NPC và không bị ép một activity.

## 2. Non-goals

- Không làm branching RPG hàng trăm ending, procedural dialogue, cinematic timeline editor hoặc general-purpose scripting language.
- Không sở hữu quest progress/reward, NPC schedule/pathfinding, relationship player-player hoặc scene mutation.
- Không hard-code thoại/asset/quest ID trong C#.
- Không dựng dialogue UI runtime bằng `new GameObject`/`AddComponent`.
- Không cho một choice local tự grant item, unlock world hoặc sửa authoritative flag.

## 3. Player flow

Đi tới NPC do World presentation hiển thị → Interact → Application load graph pinned version + fact snapshot → Domain bắt đầu session ở start node → View resolve speaker/line Localization key → hiển thị choice đang khả dụng → player chọn → Domain validate condition và trả next state + outcome IDs → choice chỉ đọc chuyển ngay; choice effectful commit state/outbox authoritative → View sang node tiếp/complete → quest/world phản ánh outcome khi adapter xác nhận.

NPC presence, overhead semantic và việc chọn `Talk/Quest/Activity/Service` trước khi mở graph thuộc [NPC interaction và quest presence](npc-interaction-and-quest-presence.md); dialogue engine không tự quyết định NPC ở đâu hoặc quest icon nào hiện.

Skip: giữ nút/tap theo setting để reveal nhanh, không tự chọn choice. Recap: khi reconnect/version restart, UI hiển thị authored summary key trước checkpoint.

## 4. Rule và edge case

| Tình huống | Rule | Phản hồi người chơi |
|---|---|---|
| Graph/node/choice trùng hoặc thiếu ref | reject ở build/catalog; runtime fail closed | NPC báo tạm bận + Retry/Đóng, log graph/version |
| Node không reachable hoặc có cycle | reject Phase 0–1 | không ship content có thể soft-lock |
| Choice thiếu required fact/có forbidden fact | không xuất hiện hoặc disabled nếu design cần giải thích | không lộ spoiler key mặc định |
| Client gửi choice không khả dụng | server/trusted host reject, state không đổi | refresh conversation/“tình hình đã thay đổi” |
| Choice terminal | session Complete sau khi commit outcome cần thiết | đóng/summary/reward pending rõ ràng |
| Choice chỉ đọc | chuyển local deterministic | phản hồi tức thì, không backend call |
| Duplicate intent | same idempotency result; không enqueue outcome hai lần | spinner kết thúc cùng state |
| Version stale giữa conversation | pin version; nếu bị kill restart checkpoint + recap | không nhảy node gần giống |
| Localization key thiếu | validator fail; runtime dùng safe missing-text state dev-only | không ship raw key production |
| Disconnect ở effectful choice | retry/resume qua session/outbox | không hiện reward/unlock trước ack |

State: `NotStarted → Active(node, revision) → Completed`; `AbortedVersion/InvalidContent` là application/UI state, không phải path content bình thường.

## 5. Authority và trust boundary

- Client gửi intent: actor/session/graph version/current revision/choice/idempotency key.
- Server/trusted host xác minh: graph/version, NPC/actor eligibility, fact snapshot, current node, choice condition và rate limit.
- Server quyết định: story flag, relationship beat, quest activation request, reward/world unlock outcome acceptance.
- Client được predict: text reveal, read-only node transition, portrait/animation/audio cosmetic và optimistic next bubble trước ack nếu rollback UX có.
- Không tin từ client: fact set, relationship stage, quest state, outcome list, reward/unlock hoặc session revision mới.

## 6. Data và config

| Field/ID | Owner | Source | Version/migration | Tunable? |
|---|---|---|---|---|
| graph/node/choice ID | Narrative | narrative catalog | graph version + checkpoint migration | content deploy |
| speaker/NPC ID | Narrative/Identity content | character catalog | alias; không reuse | content deploy |
| line/choice/recap key | Localization | String Table | locale/content version | có |
| speaker/map voice + relationship register | Narrative/Localization metadata | character/map profile + entry metadata | profile/content version | content deploy |
| named variable contract | Localization/Application | entry metadata + typed argument binder | variable schema version | có |
| required/forbidden fact | fact owner + Narrative manifest | versioned public fact catalog | owner/version mapping | content deploy |
| outcome ID | Narrative integration allowlist | versioned manifest | adapter compatibility | content deploy |
| session graph/version/node/revision/status | Narrative persistence | local save/backend | schema migration | không live |
| portrait/voice cue/emote | Presentation | prefab/Addressables | content manifest | cosmetic |

Graph JSON proof theo schema/config ở `config/narrative/`; runtime text không nằm trong JSON/C# mà ở Localization. Outcome không chứa reward quantity hoặc arbitrary method name.

Localization contract:

- graph giữ một `textKey`; `vi-VN` là source locale, còn regional voice không được nhân thành locale/table copy riêng;
- line resolve thành **cả câu**, không concatenate đại từ/prefix/reason/count/item name trong View;
- speaker/map/relationship/humor/regional-token metadata và key syntax theo [Vietnamese Localization & Voice Guide](../../product/vietnamese-localization-and-voice-guide.md);
- named variables phải được entry khai báo type/sample/fallback; nested item/location/name đều resolve qua Localization, user name được sanitize;
- relationship làm thay đổi xưng hô/cấu trúc câu phải dùng authored line variant + fact/condition rõ, không để runtime tự đoán;
- Domain chỉ xử lý graph/fact/choice; Presentation adapter bind key + typed context. Map voice không được làm cùng graph trả transition/outcome khác.

## 7. Module/API/event

- Domain: `DialogueGraph`, `DialogueNode`, `DialogueChoice`, `NarrativeFactSet`, `DialogueSessionState`, `DialogueEngine`, `DialogueGraphValidator`.
- Application dự kiến: `StartDialogue`, `ChooseDialogueOption`, `ResumeDialogue`, `AbortStaleSession`; content/context/session/outbox ports.
- External adapters: Unity Localization/catalog, local save, PlayFab/Azure persistence, World NPC availability, LiveOps quest activation và InventoryEconomy grant.
- Domain output: `DialogueTransition` chứa immutable state + outcome ID; không tự dispatch.
- Event dự kiến: `DialogueStartedV1`, `DialogueChoiceCommittedV1`, `DialogueCompletedV1`, `NarrativeOutcomeDispatchedV1`.
- Dependency mới: không package mới; Narrative Domain chỉ Foundation primitives.

## 8. UI/UX

- Author trong Editor: dialogue panel, speaker name, portrait slot, line text, choice item prefab, continue/skip/close, syncing/error/retry và recap card.
- 1–3 choice/node, tap target đúng mobile; long text scroll/continue rõ, không đặt choice dưới home indicator.
- Text reveal speed, instant text, auto-advance off by default, dyslexia-friendly font option nếu design system hỗ trợ, reduced motion và voice/haptic toggle.
- Portrait/emote không là nguồn fact; choice disabled phải có localized reason nếu hiển thị.
- Không ép camera/cutscene; player có thể skip presentation nhưng mutation vẫn qua same application path.

## 9. Online, failure và reconnect

- Stateful choice dùng idempotency key + expected revision; conflict refresh state/context.
- Session/outbox atomic; dispatcher retry bounded cho idempotent outcome, dead-letter + ops alert nếu quá ngưỡng.
- Reconnect query session + outbox status; completed conversation không tự chạy lại outcome.
- Content compatibility giữ graph version active; kill switch chuyển NPC sang safe bark/recap.
- Rate limit interact/choice; validate actor proximity/eligibility ở trusted host nếu outcome có giá trị.
- Không log raw private DM/PII; dialogue NPC authored có thể log key/choice ID, không cần log rendered text.

## 10. Telemetry và chi phí

- Câu hỏi: premise có hiểu; NPC có khác giọng; người chơi đọc/skip ở đâu; choice có gợi tò mò hay gây hiểu nhầm?
- Event: graph started/completed/aborted, node dwell, skip/reveal setting, choice distribution, unavailable/conflict/version error, outcome dispatch latency/failure.
- Cost: stateful choice request, session/outbox storage, localization/portrait Addressables; read-only bark không gọi backend.
- Guardrail: không tối ưu “thời gian đọc dài”; mục tiêu là comprehension, attachment và quay lại gameplay.

## 11. Test và acceptance criteria

- [x] Pure test source dự kiến/được scaffold cho valid graph, condition all/none, unavailable choice, deterministic transition, terminal và invalid graph cases.
- [x] JSON/content validator reject duplicate/missing/unreachable/cycle/invalid terminal và unknown outcome.
- [ ] Application expected-version/idempotency/outbox crash-recovery test.
- [ ] Prologue có 3 alternate activity path; main completion không phụ thuộc difficulty/rank.
- [ ] ≥80% tester tóm tắt premise; ít nhất hai NPC được phân biệt bằng voice mà không cần portrait.
- [ ] Skip/instant text không soft-lock; localization overflow/missing key = 0 trên target aspect/locale.
- [ ] Unity prefab/scene/input/device QA và backend authority evidence.

Unity compile/EditMode/PlayMode/UI/localization/backend evidence là `PENDING USER-RUN/CI`; static Domain/config validation không thay các gate này.

## 12. Rollout

`narrative.prologue.dev`: static config → local in-memory/read-only graph → internal authored UI → stateful outbox adapter → creator alpha cohort. Kill switch theo graph/version/NPC; safe bark và recap không grant reward. Graph mới dev → internal → percentage; không hot-edit active version in place.

## 13. Docs phải cập nhật khi merge

- [x] Narrative Bible + Phase 0 content pack
- [x] Module README + ADR-0011 + module boundary
- [x] Config schema/catalog + validator
- [x] GDD/feature/index/CURRENT/changelog/manual
- [ ] Application/outbox/data dictionary khi implement
- [ ] Google Docs — `SYNC PENDING`
- [x] Static validation pass sau change set
