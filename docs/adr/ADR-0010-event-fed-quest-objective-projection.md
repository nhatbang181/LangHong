# ADR-0010: Event-fed quest/objective projection xuyên module

**Trạng thái:** Accepted  
**Ngày:** 2026-08-12  
**Owner:** Technical Lead / LiveOpsProgression  
**Thay thế bởi:**

## Bối cảnh

Quest/request cần theo dõi trồng trọt, câu cá, combat, khám phá và social. Nếu LiveOpsProgression đọc repository/internal state của từng module hoặc một `QuestManager` gọi trực tiếp mọi hệ, boundary sẽ vỡ và thêm objective mới buộc sửa gameplay. Ngược lại, một event bus dựa trên reflection/string tùy ý khó version, khó replay và dễ grant reward hai lần.

## Decision drivers

- module gameplay giữ quyền sở hữu rule/state;
- quest tiến độ được replay, idempotent và migrate theo version;
- local proof không cần backend nhưng production reward vẫn trusted;
- thêm content objective chủ yếu qua data/config, không thêm nhánh `if` rải khắp code;
- không đưa event mỗi frame vào backend hoặc làm tăng chi phí request không cần thiết.

## Các phương án

### A — Quest polling/query trực tiếp từng module

Dễ làm demo đầu nhưng tạo coupling hai chiều, race condition giữa snapshot, khó biết một hành động đã được tính hay chưa và buộc LiveOpsProgression hiểu schema nội bộ Farming/Fishing/Combat.

### B — Global string/reflection event bus

Nhanh khi prototype, nhưng typo và payload không versioned chỉ lộ ở runtime; contract khó audit, replay và chống grant trùng.

### C — Typed domain event → adapter → objective projection versioned

Module nguồn phát typed event của chính nó (`CropHarvested`, `FishCaught`, `MatchCompleted`...). Adapter tại Application/Infrastructure xác minh và chuyển event thành contribution contract versioned cho LiveOpsProgression. Quest engine chỉ project contribution vào objective definition; reward claim là transaction riêng.

## Quyết định

Chọn **C**:

1. Farming/Fishing/Combat/Social không tham chiếu LiveOpsProgression. Mỗi module public typed domain event tối thiểu, không lộ entity/repository nội bộ.
2. Adapter đăng ký typed handler tại composition root, không dùng reflection/string event bus cho core gameplay.
3. Contribution có `eventId`, actor, source event version, metric ID typed, optional subject ID, amount, occurred-at và ruleset/catalog version. Metric/subject là catalog ID, không phải text hiển thị.
4. LiveOpsProgression lưu definition version và progress version. Mỗi `(eventId, questInstanceId, definitionVersion)` chỉ áp dụng một lần; delivery được giả định at-least-once.
5. Không yêu cầu global ordering giữa mọi module. Objective nào phụ thuộc chuỗi thứ tự phải có workflow/state machine riêng và sequence contract rõ, không suy từ timestamp client.
6. Local proof dùng in-memory adapter + versioned local save và không grant economy production. Online/backend xác minh source event, objective window, cap và actor trước khi persist.
7. Hoàn tất objective chỉ đổi progress state. `ClaimQuestReward` là mutation server-authoritative có idempotency key, inventory/economy ledger và audit correlation ID.
8. Chỉ emit contribution ở business transition có ý nghĩa; không gửi movement/tick/animation event. Backend được batch contribution low-risk nhưng không gộp mất event identity.
9. Quest content, target, filter, window và reward reference nằm trong versioned server ruleset/remote config; localization chứa text riêng.

## Hệ quả

### Tích cực

- gameplay module độc lập với quest content;
- replay/idempotency và migration có điểm đặt rõ;
- cùng Domain projector chạy được local và backend;
- objective mới dựa trên metric/subject có sẵn thường không cần sửa source module.

### Tiêu cực

- cần adapter và contract mapping cho từng typed event;
- phải quản lý event/definition version và inbox/dedup store;
- eventual consistency có thể làm HUD tiến độ trễ ngắn khi online.

### Rủi ro và cách giảm

- metric generic thành “string spaghetti”: ID typed + catalog validator + adapter allowlist; không tự map tên type bằng reflection;
- event giả từ client: backend chỉ nhận event từ trusted module/function hoặc replay evidence theo authority của feature;
- grant trùng: inbox/dedup + claim ledger + idempotency key;
- backlog/event cost tăng: TTL cho inbox, compact progress, batch bounded và metric theo dõi event/request/storage.

## Cổng xác nhận

- unit test chứng minh duplicate event không tăng progress hai lần tại Application/persistence boundary;
- out-of-order delivery của objective cộng dồn cho cùng kết quả;
- definition version cũ/mới không ghi chéo instance;
- completed quest không tự grant reward; claim trùng trả cùng transaction result;
- một Farm harvest và một Fishing catch đi end-to-end qua typed adapter trong local proof;
- production load/cost test chốt batch, inbox TTL và latency trước creator alpha.

Các adapter/persistence/reward/backend gate chưa implement là `PENDING USER-RUN/CI`.

## Migration/rollback

- Disable definition version qua feature flag; instance đang active giữ pinned version hoặc được migrate bằng script explicit.
- Có thể rebuild projection từ trusted event ledger trong retention window; ngoài window dùng source snapshot + migration record.
- Nếu online projection lỗi, tắt claim và giữ event inbox; không cho client tự cộng progress/reward.

## Nguồn

- [ADR-0001](ADR-0001-modular-monolith-and-boundaries.md)
- [Backend authority](../architecture/backend-authority.md)
- [Quest/request feature spec](../features/progression/quest-and-request-system.md)
