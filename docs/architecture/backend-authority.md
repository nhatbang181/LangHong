# Backend và Server Authority

**Status:** Proposed  
**Nguyên tắc:** client là thiết bị không đáng tin; server là nguồn sự thật; presentation không được quyết định state

## 1. Hai loại server, hai nhiệm vụ

### Dedicated realtime server

Giải quyết logic cần tick liên tục: combat, vị trí trong public shard và một số minigame realtime. Nó không sở hữu inventory lâu dài và không gọi UI.

### Meta backend/trusted C# function

Giải quyết transaction và state dài hạn: profile, inventory, currency, progression, farm time, encounter/result, card reward, party permission, leaderboard và live config.

Dedicated server gửi **signed/authorized result intent** cho meta backend; chỉ meta backend grant reward. Không để game server tự ghi database qua credential quyền admin rộng.

## 2. Trust boundaries

### Client được phép

- authenticate;
- đọc state được phép;
- gửi input frame hoặc command intent;
- yêu cầu purchase/harvest/join/teleport;
- gửi cosmetic preference không ảnh hưởng quyền lực.

### Client không được phép

- gửi `damage`, `winner`, `rewardAmount`, `sellPrice`, `dropResult` như sự thật;
- write trực tiếp currency, inventory, farm authoritative data hoặc leaderboard;
- chọn server/shard/region ngoài signed assignment;
- tự khai ruleset/gear/item đang sở hữu;
- retry mutation không có idempotency key.

## 3. Command pipeline

Mọi mutation đi qua cùng pattern:

1. Authenticate caller.
2. Parse + schema/version validate.
3. Authorize resource/action.
4. Rate-limit và abuse check.
5. Load authoritative state/config.
6. Validate precondition/version.
7. Execute deterministic domain rule.
8. Commit transaction/idempotency record.
9. Emit domain event + telemetry.
10. Return read model mới cùng correlation ID.

Typed error tối thiểu: `Unauthenticated`, `Forbidden`, `InvalidInput`, `Conflict`, `RateLimited`, `NotFound`, `RuleRejected`, `TransientFailure`, `VersionUnsupported`.

## 4. Idempotency và concurrency

- Client tạo UUID idempotency cho mỗi logical mutation; retry dùng lại key.
- Backend lưu result theo `(playerId, operation, idempotencyKey)` trong retention phù hợp.
- State record có version/ETag; update dùng compare-and-swap.
- Economy multi-step dùng transaction/journal: debit -> grant -> commit; không grant rời rạc.
- Out-of-order request phải bị reject hoặc xử lý theo sequence, không “last write wins” mù quáng.
- Reconnect hỏi trạng thái transaction trước khi gửi lại.

## 5. Quyền theo domain

### Combat

Dedicated server quyết định tick state, hit, damage, cooldown, timeout và winner. Client giữ predicted presentation. Match result gồm match ID, players, ruleset, duration, result hash, server instance và nonce; PlayFab-backed C# function xác thực trước reward.

### PvE activity

Local proof dùng in-process trusted host cùng Combat Domain/Application seam và không grant production economy. Khi online/co-op, Activity server quyết định spawn/AI/tick/hit/damage/enemy/encounter result; client chỉ gửi input/intent và predict presentation. Meta backend chỉ grant material/quest từ signed result idempotent. Không để farm/hub client tự khai enemy dispersed/drop/clear.

### Farming

Backend dùng server clock cho plant/grow/harvest/Hái Ké. Client chỉ gửi plot/action. Transaction kiểm ownership, growth time, protection window, daily cap và version.

### Fishing

Backend tạo encounter seed/ruleset; client chạy minigame và gửi trace/result; backend replay/sanity-check theo risk tier. Tournament/high-value có validation nghiêm hơn.

### Quest và request

Module nguồn phát typed event theo authority riêng; adapter trusted chuyển thành objective contribution versioned. Backend dedup event, kiểm definition/window/cap rồi persist progress. `Completed` không tự grant: claim reward là transaction riêng có idempotency key và InventoryEconomy ledger theo [ADR-0010](../adr/ADR-0010-event-fed-quest-objective-projection.md). Client không được tự gửi amount/completed/reward đáng tin.

### Narrative/dialogue

Read-only bark/choice có thể chạy client từ graph versioned. Choice tạo story flag, relationship beat, quest activation, reward hoặc world unlock phải được trusted host xác minh bằng graph version/current node/fact snapshot. Session mutation và outcome outbox commit atomic; adapter dispatch outcome idempotently tới module owner theo [ADR-0011](../adr/ADR-0011-data-driven-narrative-dialogue-and-outbox.md). Client không tự gửi fact/outcome đáng tin.

NPC presence/schedule chung do World/session host publish; overhead quest indicator/interaction offer là projection cá nhân từ read model, không phải authority. Accept/turn-in/service effectful vẫn đi qua owner command và expected version/idempotency; NPC prefab không sửa quest/inventory/world flag.

### Bài Hóng

Server tạo seed/shuffle, giữ hand/turn hidden, validate action và kết thúc ván. Không gửi hidden state cho client khác. Anti-collusion theo pair frequency, surrender pattern, IP/device risk signal và reward budget.

### Social/teleport

Backend kiểm friend/block/privacy/activity/capacity rồi cấp reservation token TTL ngắn. Shard chỉ nhận token hợp lệ đúng player, zone, instance, version và expiry.

## 6. Access Control

Production policy mặc định:

- Player: login và read own data được phép; deny Economy/profile/leaderboard authoritative write.
- Azure Function/PlayFab CloudScript: game-scale mutation qua server identity quyền tối thiểu.
- Dedicated server: service account role tối thiểu, chỉ endpoint cần thiết.
- CI/deployer: admin deploy role, không dùng trong runtime.
- Support: tool endpoint riêng, audit log, two-person approval cho grant lớn.

Secret không nằm trong Unity project, ScriptableObject, public configuration hoặc container image. PlayFab developer key không bao giờ ship trong client; dùng Azure/CI secret manager, expiry/rotation và IP allowlist khi phù hợp.

## 7. Data ownership

| Module | Owns | Không được sửa trực tiếp |
|---|---|---|
| IdentityProfile | profile, consent, settings | economy balance |
| InventoryEconomy | currency, item instance, ledger | combat tick |
| Combat | match state/result | inventory grant |
| Farming | plot/animal/order state | profile/friend graph |
| Fishing | encounter/FishRecord | raw balance |
| CardGame | card match/rating | generic inventory |
| SocialPartyShard | relation capability, party/reservation, presence, canonical chat channel/cursor/broadcast policy | home layout, inventory ledger |
| Housing | home layout/revision, placement, visibility/snapshot | friend graph, item ledger |
| Companions | egg incubation reference, pet identity/growth/loadout | egg/cosmetic item ledger, world collision |
| Moderation | block/action/evidence/retention policy | social relation reward, economy balance |
| LiveOps | ruleset/feature rollout | player mutation không qua domain |

Không dùng shared mutable “PlayerData” khổng lồ.

## 8. API conventions

- HTTPS/JSON cho meta command ở đầu dự án; DTO versioned và giới hạn kích thước.
- Binary/packed message cho realtime input/snapshot.
- Endpoint dùng action theo domain, không CRUD database lộ ra client.
- Pagination/cursor cho history/list; không tải full collection.
- Timestamp UTC; duration bằng integer milliseconds/ticks; currency bằng integer.
- Money/premium không dùng float.

## 9. Observability

Mỗi request/match có correlation ID xuyên client -> allocator -> server -> trusted meta function.

Log fields bắt buộc: environment, build, protocol, ruleset, player hash, operation, latency, result/error, server instance. Không log access token, secret, chat raw ngoài retention/evidence policy hoặc PII không cần thiết.

Metrics tối thiểu:

- request rate/error/latency p50/p95/p99;
- transaction conflict/idempotent replay;
- reward source/sink và anomaly;
- server allocation/boot/failure;
- match disconnect/correction/timeout;
- rate-limit/cheat signal;
- Azure Function execution cùng PlayFab profile/event/Economy/API meter cost driver.

## 10. Backup, migration và rollback

- Save schema versioned từ ngày đầu.
- Migration forward có dry-run, metric, batch limit và checkpoint.
- Không deploy client yêu cầu schema mới trước backend compatible.
- Config/ruleset giữ ít nhất phiên bản hiện tại + trước đó để replay/rollback.
- Economy correction dùng compensating transaction, không sửa/xóa ledger trực tiếp.
- Production deploy canary theo percentage/build cohort, có kill switch.

## 11. Server không UI

Build validation fail khi `ServerHost` hoặc transitive dependency chứa namespace/assembly presentation. Dedicated build:

- `-batchmode -nographics` và Dedicated Server target;
- Linux container non-root, read-only filesystem khi có thể;
- health/readiness endpoint không chứa gameplay secret;
- graceful shutdown: ngừng nhận match, flush result/log, báo allocator rồi exit;
- memory/CPU budget đo theo số match/shard, không đo bằng cảm giác Editor.
