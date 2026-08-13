# ADR-0011: Narrative data-driven, fact snapshot và transactional outbox

**Trạng thái:** Accepted  
**Ngày:** 2026-08-13  
**Owner:** Technical Lead / Narrative / LiveOpsProgression  
**Thay thế bởi:**

## Bối cảnh

Làng Hóng cần NPC, thoại, relationship beat và story choice nối World, Quest, Farming, Fishing và Combat. Nếu mỗi NPC là một MonoBehaviour chứa `if quest...`, UnityEvent và gọi trực tiếp inventory/scene, content sẽ không test/migrate được và server không xác minh reward. Nếu dùng một scripting language hoặc reflection event bus quá sớm, solo developer phải vận hành thêm interpreter/toolchain trong khi content đầu chỉ cần graph nhỏ.

Narrative cần chạy local để author/test không tốn cloud, nhưng story flag, reward và unlock production vẫn phải trusted. Một câu thoại chỉ để đọc không đáng một network round-trip; một choice tạo mutation phải idempotent và không được rơi vào trạng thái “thoại đã qua nhưng quest chưa mở”.

## Decision drivers

- text/content thay được không sửa C#;
- NPC/quest/world giữ boundary và authority riêng;
- graph/condition kiểm được tĩnh, không soft-lock hoặc missing localization;
- mutation story/reward atomic, idempotent và replay được;
- local proof không cloud nhưng cùng Domain/Application seam production;
- request/storage cost hợp lý cho mobile/solo project.

## Các phương án

### A — MonoBehaviour/UnityEvent theo từng NPC

Nhanh ở scene đầu nhưng logic dính prefab, text hard-code, khó unit test, rename/migration dễ vỡ và server không có cùng graph. Reward/unlock có thể bị client giả.

### B — General-purpose scripting/visual scripting runtime

Linh hoạt nhưng cần sandbox, debugger, versioning, security và authoring tool lớn. Chưa có content volume chứng minh chi phí này.

### C — Versioned dialogue graph + typed fact snapshot + outcome outbox

Graph chỉ chứa stable ID, localization key, condition đơn giản và outcome ID allowlisted. Pure Domain quyết định choice khả dụng/transition. Application lấy fact qua port; stateful transition commit session/flag cùng outbox, sau đó adapter dispatch outcome idempotently tới module owner.

## Quyết định

Chọn **C** với các rule:

1. Thêm bounded module `Narrative`. Module sở hữu dialogue graph semantics, story flag/relationship beat và dialogue session; không sở hữu quest progress, NPC movement schedule, inventory hoặc scene object.
2. Content là graph versioned, acyclic trong Phase 0–1. Node dùng `SpeakerId` + `LocalizationKey`; choice có required-all/forbidden-any `NarrativeFactId`, terminal/next-node và `NarrativeOutcomeId`.
3. Không embed display text, asset path, C# method name, UnityEvent, arbitrary expression hoặc reflection type vào graph.
4. Fact là snapshot immutable, namespaced và versioned do Application adapter dựng từ Narrative flag và public read model/contract của World/LiveOpsProgression/feature owner. Narrative không query repository nội bộ module khác.
5. Outcome là **intent đã validate**, không phải effect đã chạy. Mapping outcome → typed application command nằm trong allowlisted composition adapter. Unknown outcome fail closed.
6. Transition có mutation dùng expected session version + idempotency key. Persistence commit dialogue/session flag và outbox record trong một transaction; dispatcher apply outcome qua port idempotent. Không gọi ba module tuần tự rồi hy vọng rollback.
7. Quest activation/completion/reward vẫn thuộc LiveOpsProgression/InventoryEconomy theo ADR-0010. Narrative outcome chỉ yêu cầu `ActivateQuest`/`RecordChoice`/`SetWorldStoryFlag` qua adapter được phép.
8. NPC location/schedule thuộc World config. Presentation hỏi World “NPC hiện ở đâu”, rồi mở dialogue bằng `DialogueGraphId`; dialogue không teleport/move GameObject.
9. Read-only bark/graph không outcome có thể resolve hoàn toàn client từ signed/versioned content. Stateful graph cho phép client chạy các node chỉ đọc, nhưng server/trusted local host phải xác minh choice effectful/terminal trước mutation.
10. Local proof dùng in-memory fact/outbox adapters và local save versioned; không upload mù local story state thành production account.
11. Phase 0–1 reject cycle để tránh loop/soft-lock. Nếu content sau này thật sự cần loop, mở ADR/spec revision với explicit visit budget và validator.
12. Dialogue graph không chứa timing/camera animation; Presentation authored prefab/cutscene cue chỉ phản ánh transition và có skip/accessibility.

## Hệ quả

### Tích cực

- writer thêm/sửa line/choice qua data + Localization, không chạm gameplay C#;
- pure graph/engine test được không mở Unity;
- boundary quest/world/economy rõ, mutation không grant nửa vời;
- read-only conversation gần như không phát sinh backend cost;
- có đường nâng cấp editor graph riêng khi content volume chứng minh.

### Tiêu cực

- condition Phase 0 chỉ hỗ trợ fact all/none; logic số/phức tạp cần fact được tính trước bởi owner;
- cần catalog/localization/outcome allowlist validator;
- outbox tạo persistence/dispatcher/ops work trước stateful production.

### Rủi ro và cách giảm

- “fact string spaghetti”: typed ID, namespace convention, catalog validator, owner manifest và cấm display name làm key;
- outcome generic thành backdoor: allowlist mapping, least privilege, structured audit và fail unknown;
- dialogue/state lệch version: session pin graph version, compatibility window và explicit migration/restart UX;
- network chậm ở choice effectful: optimistic bubble được phép nhưng complete/reward/unlock chờ authoritative response; retry idempotent;
- content graph phình: budget node/choice, unreachable/cycle validation và telemetry skip/drop-off.

## Cổng xác nhận

- pure test: graph valid/duplicate/missing/unreachable/cycle, condition all/none, unavailable choice, terminal và same-input deterministic;
- config validator reject missing line key placeholder, missing node, cycle, duplicate ID và unknown outcome;
- Application test: expected-version conflict và duplicate idempotency key không dispatch outcome hai lần;
- crash giữa commit và dispatch được outbox resume; applied outcome không replay side effect;
- stateful choice giả từ client bị server reject nếu fact không thỏa;
- localization/prefab QA và prologue comprehension/skip gate trong Narrative Bible pass.

Domain/config/test source đầu tiên có thể hoàn thành không mở Unity. Application persistence/outbox, localization import, authored UI và backend evidence hiện `PENDING USER-RUN/CI`.

## Migration/rollback

- Session pin `graphId + version`; content cũ giữ trong compatibility window.
- Safe update chỉ đổi localization/cosmetic metadata. Node/choice/outcome change tăng graph version.
- Nếu version bị kill, session được restart tại authored checkpoint với recap; không map node gần giống.
- Outbox giữ event ID/idempotency status; rollback dispatcher không xóa record chưa xử lý.

## Nguồn

- [ADR-0001](ADR-0001-modular-monolith-and-boundaries.md)
- [ADR-0010](ADR-0010-event-fed-quest-objective-projection.md)
- [World & Narrative Bible](../product/world-narrative-bible.md)
- [Dialogue and story runtime spec](../features/narrative/dialogue-and-story-runtime.md)
