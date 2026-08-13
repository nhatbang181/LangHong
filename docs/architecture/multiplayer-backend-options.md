# Các phương án Multiplayer và Backend

**Trạng thái:** Options paper; meta backend đã chọn Gói D theo ADR-0008, realtime/hosting chưa khóa  
**Ngày đối chiếu:** 2026-08-08  
**Mục tiêu:** đưa ra các gói hoàn chỉnh để chọn, không ghép công nghệ theo tên tuổi.

## 1. Kiến trúc logic không đổi theo vendor

```text
Mobile Client
  ├─ HTTPS command/query ──> Meta API / Cloud Code
  ├─ Match ticket ─────────> Matchmaker + Session Directory
  └─ UDP input/snapshot ───> Unity Dedicated Realtime Server
                                  │
                                  ├─ in-memory 60 Hz simulation
                                  ├─ structured telemetry
                                  └─ signed MatchResult
                                          │
                                          v
                                  Result/Reward Endpoint
                                          │
                               transaction + idempotency
                                          │
                                          v
                              Persistent Store / Economy
```

Ba đường phải tách:

1. **Realtime data plane:** input/snapshot, không chạm database trong tick.
2. **Control plane:** auth, party, match ticket, allocation, reservation, health/drain.
3. **Meta/persistence plane:** inventory, currency, farm, progression, reward, audit.

Vendor đổi nhưng contract giữa ba plane không đổi.

## 2. Luồng một trận authoritative

1. Client authenticate và nhận access token ngắn hạn.
2. Client gửi `CreateMatchTicket` với mode, party, build, QoS sample; không chọn server ID tùy ý.
3. Matchmaker tạo roster; allocator chọn region/capacity và start/reserve dedicated server.
4. Control plane phát `JoinGrant` ký số: player, match, endpoint, ruleset, expiry, nonce.
5. Client kết nối UDP; server verify grant và protocol/build trước khi spawn.
6. Server chạy simulation in-memory. Client chỉ gửi `InputFrame`/intent.
7. Server phát snapshot/event; client prediction + reconciliation.
8. Kết thúc, server tạo `MatchResultEnvelope` có result hash, participant, ruleset, build, nonce.
9. Reward endpoint xác thực server identity, match uniqueness và policy; ghi transaction/idempotency/outbox atomically.
10. Client query read model mới. Retry cùng idempotency key không grant hai lần.

Nếu meta backend tạm lỗi, match result retry theo exponential backoff và bounded TTL; client thấy `RewardPending`, không tự cộng tiền. Kết quả chưa persist không được biến mất khi process shutdown: provider drain hook phải đợi result receipt hoặc chuyển envelope vào durable queue/control plane.

## 3. Năm gói lựa chọn

### Gói A — Lean Managed Hybrid

**Stack:** FishNet/Tugboat + Unity Dedicated Server + Edgegap PAYG + UGS Auth/Cloud Code/Cloud Save/Economy/Friends/Vivox.

**Phù hợp:** solo/đội nhỏ, ngân sách thấp, cần ra Combat Marketing Slice nhanh nhưng giữ authority.

Ưu điểm:

- chi phí cố định thấp, nhiều free tier;
- không phải vận hành database/auth/economy ngày đầu;
- FishNet không tính phí CCU;
- Edgegap phù hợp traffic public test theo đợt.

Trade-off:

- FishNet cần năng lực prediction/reconciliation nội bộ;
- UGS query/transaction phức tạp kém linh hoạt hơn SQL;
- nhiều vendor: Unity + Edgegap;
- observability xuyên vendor phải tự chuẩn hóa correlation ID.

**Trạng thái sau ADR-0008:** không còn là baseline; giữ làm challenger/rollback reference.

### Gói B — Networking-first Managed

**Stack:** Photon Fusion Server Mode + Unity Dedicated Server + hosting adapter + PlayFab/Azure managed meta theo ADR-0008.

**Phù hợp:** ưu tiên giảm rủi ro cảm giác combat và sẵn sàng trả phí networking.

Ưu điểm:

- prediction, resimulation, lag compensation và tooling mature hơn;
- time-to-quality có thể nhanh hơn nếu đội chưa mạnh rollback netcode;
- giữ PlayFab managed meta để network benchmark chỉ thay một biến;

Trade-off:

- Photon CCU/bandwidth cộng thêm chi phí dedicated hosting;
- Server Mode vẫn chạy full headless Unity instance do mình host;
- lock-in network API cao hơn nếu adapter/simulation không sạch;
- cần kiểm license/cost forecast trước creator alpha lớn.

**Chọn khi:** FishNet fail cổng correction/soak/timebox hoặc chi phí nhân lực lớn hơn phí Photon.

### Gói C — Nakama Hybrid

**Stack:** Nakama cho auth, friend, group, chat, presence, storage, matchmaker; Unity Dedicated Server cho combat; Edgegap/GameLift allocator; FishNet hoặc Fusion cho realtime match.

**Phù hợp:** muốn sở hữu social/meta hơn UGS và chấp nhận vận hành hoặc trả Heroic Cloud.

Ưu điểm:

- một backend game-centric cho social, storage, leaderboard, party/chat;
- open source, server runtime mở rộng Go/TypeScript/Lua;
- hỗ trợ authoritative match và session-based headless server integration;
- có management console và authoritative storage permission.

Trade-off:

- self-host cần database, backup, upgrade, monitoring và on-call;
- chạy combat simulation C# 60 Hz trực tiếp trong Nakama sẽ đòi port/rewrite logic sang Go/TS/Lua; **không khuyến nghị**;
- cluster/HA và support production tăng chi phí;
- cần tự xây/duy trì adapter allocator nếu không dùng integration có sẵn.

**Cách dùng đúng:** Nakama làm control/meta plane; Unity DGS vẫn là realtime data plane.

### Gói D — PlayFab/Azure Managed — **Selected cho meta**

**Stack:** PlayFab Identity/Entities/Economy v2 + Azure Functions C# qua CloudScript; Party/Matchmaking chỉ khi feature cần; PlayFab MPS hoặc Edgegap qua provider adapter; FishNet hoặc Fusion trong Unity DGS.

**Phù hợp:** đội quen Azure/Microsoft và muốn một vendor cho meta + fleet.

Ưu điểm:

- Economy V2 có inventory, virtual currency, transaction history, idempotency và atomic batch operations;
- MPS fleet/scale/region tích hợp với hệ PlayFab nhưng không bắt buộc;
- Game Manager/support tooling khá đầy đủ;
- đường scale enterprise rõ.

Trade-off:

- pricing/meter/quota phức tạp hơn prototype nhỏ;
- inventory API có throttling cần thiết kế batch/cache;
- vendor lock-in lớn ở Economy/Entities/MPS;
- vị trí/quota miễn phí dùng đánh giá không đồng nghĩa latency production phù hợp Việt Nam.

**Quyết định:** ADR-0008 chọn phần managed meta. Hosting vẫn phải benchmark MPS với Edgegap; không suy diễn MPS đã Accepted.

### Gói E — Custom Control

**Stack:** .NET 10 LTS modular monolith + PostgreSQL + Redis tùy nhu cầu + object storage + Unity DGS + Edgegap/GameLift/Agones.

**Phù hợp:** đội backend mạnh, transaction/reporting đặc thù, cần data ownership hoặc đã có doanh thu/tải chứng minh.

Ưu điểm:

- kiểm soát schema, transaction, query, portability và data retention;
- ledger/outbox/audit/reporting biểu diễn rõ bằng SQL;
- dễ tách module thành service khi bottleneck thật xuất hiện;
- không bị quota feature của game BaaS.

Trade-off:

- auth/security/backup/PITR/migration/on-call đều do đội chịu;
- chi phí nhân lực lớn hơn hóa đơn cloud ở giai đoạn nhỏ;
- scale database sai có thể nguy hiểm hơn vendor lock-in;
- mất thời gian sản phẩm cho platform work.

**Không chọn ngày đầu** trừ khi có ít nhất một backend engineer chịu ownership vận hành.

## 4. Ma trận chấm điểm định hướng

Điểm 1–5, **5 là tốt hơn cho tiêu chí**. Đây là đánh giá kiến trúc cho bối cảnh dự án, không phải benchmark vendor.

| Gói | Chi phí khởi đầu | Tốc độ ra alpha | Chất lượng combat tiềm năng | Data/control | Ít vận hành | Ít lock-in |
|---|---:|---:|---:|---:|---:|---:|
| A. FishNet + UGS + Edgegap | 5 | 4 | 4* | 2 | 4 | 3 |
| B. Fusion + PlayFab meta + hosting adapter | 3 | 4 | 5* | 3 | 4 | 3*** |
| C. Nakama Hybrid | 3 | 3 | 4* | 4 | 2–4** | 4 |
| D. PlayFab managed meta + hosting adapter | 3 | 4 | 4* | 3 | 4 | 3*** |
| E. Custom .NET/Postgres | 2 | 2 | 4* | 5 | 1 | 5 |

`*` Chất lượng chỉ đạt nếu simulation/input/UX đúng; framework không tự làm game mượt.  
`**` Self-host ít điểm vận hành; Heroic Cloud tăng điểm nhưng tăng chi phí.
`***` Boundary trong ADR-0008 giảm lock-in hosting/code, nhưng Economy/Entity data vẫn là vendor-specific.

## 5. Khuyến nghị theo phase

### Phase 0–1

- Chạy **FishNet vs Fusion** trên cùng Combat Slice; lựa chọn realtime không phụ thuộc backend.
- PlayFab meta ở mức tối thiểu: Identity và một `GrantMatchReward` receipt test bằng Azure Functions C#; chưa dựng full economy.
- DGS local trước; benchmark PlayFab MPS và Edgegap bằng cùng artifact/location gần tập người chơi Việt Nam.

### Creator Alpha

- Nếu FishNet pass: giữ FishNet, đo engineering support burden.
- Nếu FishNet fail nhưng Fusion pass: chọn Fusion trước khi thêm nhân vật thứ ba.
- Nếu PlayFab data/transaction bắt đầu gây workaround: spike Nakama/custom .NET bằng đúng ba command `GrantMatchReward`, `HarvestCrop`, `NeighborAction`; chưa migration toàn bộ.

### Trước soft launch

So sánh lại A/C/D/E bằng:

- cost/1.000 MAU và cost/1.000 match-minute;
- p95 API latency từ Việt Nam;
- restore drill, quota, support/SLA;
- số giờ DevOps/on-call/tháng;
- thời gian thêm một transaction economy mới;
- data export/migration proof.

## 6. Control plane contract

Các interface không phụ thuộc vendor:

```text
IIdentityGateway
IPartyDirectory
IMatchmaker
IGameServerAllocator
ISessionDirectory
IJoinGrantIssuer
IRulesetProvider
IMatchResultSink
IRewardService
IPresenceGateway
IChatModerationGateway
```

`Infrastructure.PlayFab`, `Infrastructure.AzureFunctions`, `Infrastructure.Nakama`, `Infrastructure.Edgegap` implement các port này. Không đưa SDK DTO vào Application/Domain.

## 7. SLO khởi điểm cần đo

| Flow | SLO khởi điểm | Ghi chú |
|---|---|---|
| Auth bootstrap p95 | < 2.5 s | mạng mobile cold start |
| Match ticket → allocation p95 | < 15 s alpha | đo cold/warm riêng |
| Join success | > 98% alpha | loại client version bị chặn rõ ràng |
| Server tick 60 Hz p99 | < 16.67 ms | còn headroom GC/network |
| Meta command p95 | < 500 ms | không áp cho long-running async job |
| Match result receipt | < 3 s p95 | client có `RewardPending` fallback |
| Duplicate reward | 0 | invariant, không phải mục tiêu phần trăm |

Các ngưỡng sẽ được hiệu chỉnh sau test; không hardcode vào gameplay.

## 8. Nguồn chính thức

- UGS pricing: https://unity.com/products/gaming-services/pricing
- Unity Cloud Code/Cloud Save authority: https://docs.unity.com/en-us/cloud-save/tutorials/cloud-code
- Nakama multiplayer models: https://heroiclabs.com/docs/nakama/concepts/multiplayer/
- Nakama session-based multiplayer: https://heroiclabs.com/docs/nakama/concepts/multiplayer/session-based/
- Nakama architecture: https://heroiclabs.com/docs/nakama/getting-started/architecture/
- PlayFab Economy V2 inventory: https://learn.microsoft.com/en-us/gaming/playfab/economy-monetization/economy-v2/inventory/items-and-inventory-overview
- PlayFab Economy V2 limits: https://learn.microsoft.com/en-us/gaming/playfab/economy-monetization/economy-v2/limits
- Photon topology/pricing: https://doc.photonengine.com/fusion/current/manual/network-topologies
- Edgegap pricing: https://edgegap.com/resources/pricing
