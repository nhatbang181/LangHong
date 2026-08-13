# Chi phí và chiến lược scale

**Mốc giá kiểm tra:** 2026-08-08  
**Đơn vị:** USD, chưa gồm thuế. Giá có thể đổi; kiểm tra lại trước mỗi public milestone.

## 1. Nguyên tắc tài chính

1. Giữ chi phí cố định gần 0 trong Phase 0–1; chi phí tăng theo người chơi thật.
2. Không tiết kiệm bằng cách trao authority cho client đối với combat, tiền, item hoặc reward.
3. Đặt budget alert ở 50%, 75%, 90% và 100%; một owner duyệt thay đổi quota.
4. Mỗi feature spec phải ghi cost driver: CCU, MAU, request, compute minute, storage và egress.
5. Không dùng free tier làm giả định vận hành production.

## 2. PlayFab/Azure cost baseline

Theo tài liệu chính thức tại ngày kiểm tra, PlayFab Development Mode cho phép đánh giá miễn phí nhưng giới hạn tối đa 1.000 player account được tạo trong vòng đời mỗi Title. Không dùng giới hạn này làm giả định production.

| Nhóm chi phí | Meter/giới hạn cần theo dõi | Cách giảm rủi ro |
|---|---|---|
| PlayFab core | event, profile read/write/storage, content/config | cache/coalesce read, payload nhỏ, không poll vô hạn |
| Economy v2 | inventory read/write, catalog request/storage | batch operation, continuation token, idempotency và ETag |
| CloudScript | execution count/time theo PlayFab meter | command thô, không tạo fan-out function không kiểm soát |
| Azure Functions | compute/request/storage/egress trên Azure subscription riêng | budget/alert riêng, đo cold/warm và timeout |
| Lobby/Matchmaking/Party | request, message recipient, connected/voice minute và egress | chỉ bật khi feature có consumer và cohort cap |
| PlayFab MPS nếu chọn | VM instance hour, standby/fragmentation và network egress | benchmark packing, region và standby trước public alpha |

PlayFab công bố Pay-as-you-go/plan và meter có thể thay đổi. Billing Summary cho phép theo dõi ước tính tháng; Azure Cost Management phải có budget riêng. Không ghi giá đơn vị PlayFab core vào config/forecast dài hạn; snapshot lại trước mỗi public milestone.

## 3. Chi phí database nếu rời PlayFab

Snapshot ngày 2026-08-08:

| Lựa chọn | Điểm bắt đầu công bố | Lưu ý |
|---|---|---|
| Neon Free | 100 CU-hour/project/tháng, 0.5 GB | scale-to-zero; không coi free tier là production SLA |
| Neon Launch | $0.106/CU-hour và $0.35/GB-tháng; ví dụ “typical” khoảng $15/tháng cho tải ngắt quãng 1 GB | chi phí theo hoạt động, cần cap autoscale/cold-start test |
| Supabase Free | 500 MB DB, 5 GB egress | project pause khi không hoạt động theo điều kiện plan |
| Supabase Pro | từ $25/tháng; 8 GB disk, daily backup 7 ngày | direct Data API không thay game authority |
| CockroachDB Basic | 50M RU + 10 GiB miễn phí/tháng | sau đó RU/storage usage; chỉ chọn khi cần distributed SQL |
| RDS PostgreSQL | on-demand/reserved theo region/instance | free tier cho khách mới có thời hạn; chi phí cố định hơn |

Đây chỉ là giá database. Custom backend còn compute API/worker, Redis, egress, logging, backup/PITR và giờ on-call. Vì vậy DB “$0–25” không có nghĩa backend production chỉ tốn từng đó.

## 4. Chi phí dedicated server

Edgegap PAYG công bố khoảng **$0.00115/phút/vCPU dedicated**, prorated, và **$0.10/GB egress**. Matchmaker Hobbyist khoảng **$0.0312/giờ (~$22/tháng)**; Studio khoảng **$0.146/giờ (~$105/tháng)**.

Ví dụ để hiểu công thức, không phải báo giá:

`10,000 trận × 5 phút × 0.25 vCPU × $0.00115 = $14.38 compute`

Nếu thực tế cần 0.5 vCPU/trận, compute thành khoảng **$28.75**. Chưa gồm egress, matchmaker, cold/idle time, log và thuế. Con số chỉ có giá trị sau profiler trên Linux server build thật.

## 5. Ba nấc triển khai

### Nấc A — Dev và prototype

- Dedicated server chạy local/Docker trong CI.
- PlayFab development Title và Azure dev resources riêng.
- Test offline trước; không tạo hạ tầng public luôn bật.
- Mục tiêu: chi phí dịch vụ gần $0/tháng ngoài tài khoản/tool cá nhân.

### Nấc B — Creator alpha có mã mời

- Edgegap PAYG hoặc một VM khu vực gần người chơi cho session có lịch.
- Giới hạn concurrent session và max duration.
- Dashboard theo dõi vCPU-minute, egress, crash, join failure và p95 latency.
- Hard cap theo ngày; graceful queue thay vì hóa đơn không giới hạn.

### Nấc C — Soft launch

- Autoscale nhiều location, warm capacity theo khung giờ.
- Forecast p50/p95/p99 concurrency từ dữ liệu creator alpha.
- So sánh Edgegap, PlayFab MPS, GameLift và private fleet bằng cùng workload.
- Reserved/private capacity chỉ khi utilization đủ đều để rẻ hơn PAYG.

## 6. Công thức capacity tối thiểu

Theo từng mode, đo:

- `sessions = ceil(CCU_mode / players_per_session)`;
- `processes = ceil(sessions / safe_sessions_per_process)`;
- `vCPU = processes × measured_vCPU_per_process × headroom`;
- `egress = snapshots_per_second × bytes_per_snapshot × recipients × seconds`.

Headroom ban đầu tối thiểu 30%, nhưng phải hiệu chỉnh bằng soak test. Public community tính riêng vì interest management và chat/presence khác combat 1v1.

## 7. Scaling kỹ thuật

### Realtime

- Session là đơn vị scale ngang; không chia một trận 1v1 qua nhiều server.
- Match allocator chọn region theo QoS rồi capacity.
- Server stateless ngoài state của session; kết quả ký/đẩy về meta backend khi kết thúc.
- Scene stacking chỉ bật sau test isolation, memory leak và noisy-neighbor.

### Meta

- Trusted meta command idempotent; retry không nhân đôi reward.
- Batch/coalesce các read UI không cần realtime.
- Cache catalog/config có version; không cache balance nhạy mà không có invalidation.
- Partition key bắt đầu bằng player/aggregate owner; tránh transaction xuyên nhiều người chơi khi không cần.

### Social world

- Nhiều shard nhỏ 20–30 người, không làm mega-server seamless.
- Presence/party tồn tại ngoài shard để teleport/reconnect không mất nhóm.
- Interest management theo khoảng cách/khu vực; update 10–15 Hz là điểm bắt đầu, không phải hằng số hardcode.
- Hometown chỉ đọc façade/showcase card materialized; không tải full home layout vào public shard. Assignment sticky để giảm projection/read churn.
- Solo home và offline showcase dùng versioned snapshot/cache, không DGS. HomeVisitSession chỉ allocate khi có shared visitor/interaction và đóng sau grace; theo dõi `snapshot bytes`, `validation writes`, `allocation-to-ready` và `cost/visit-minute` riêng.
- Layout edit commit theo batch/expected revision thay vì write theo drag frame; published card không render lại theo mỗi thay đổi nhỏ.
- Friend presence dùng coalesced delta/subset subscription, không fan-out exact location. DM bắt đầu online friend-only; offline free text chỉ mở sau retention/moderation/storage/egress forecast và preset postcard thử trước.
- Zone/Party/Room/DM tách channel/cursor/retention policy. Kênh Làng partition theo build/safety/language/region/capacity và dùng rolling cursor/delta; cấm mega global fan-out. Loa Làng thêm moderation + Economy ledger transaction nên phải đo `cost/accepted message`, `fan-out recipients`, evidence bytes và support volume trước public percentage.
- Pet chỉ replicate active loadout/species/variant revision trong presence/interest; client tự follow từ owner breadcrumb. Không pet transform stream mỗi tick, incubation/growth dùng trusted time/meta query và không giữ DGS.

## 8. Trigger chuyển nhà cung cấp hoặc backend riêng

Mở ADR đánh giá khi một trong các điều kiện xảy ra:

- p95 allocation-to-ready vượt SLO hai tuần liên tiếp;
- không có region đáp ứng p95 RTT mục tiêu của tập người chơi chính;
- chi phí hạ tầng/CCU vượt budget đã duyệt ba tháng liên tiếp;
- quota/rate limit chặn roadmap dù đã tối ưu request;
- thiếu tính năng bắt buộc về compliance, data ownership hoặc transaction.

Không migration chỉ vì một hóa đơn cao bất thường; xác định traffic, bug retry hoặc telemetry spam trước.

## 9. Dashboard bắt buộc trước public alpha

- CCU/MAU/DAU và session count theo mode/region.
- p50/p95/p99 RTT, packet loss, server tick time và correction magnitude.
- allocation latency, failed joins, disconnect, reconnect success.
- vCPU-minute, memory-minute, egress GB và cost/session-minute.
- PlayFab profile/event/Economy/API meter; Azure Function execution/egress; MPS compute/egress nếu dùng.
- Reward duplicate/rejected, economy delta và anomaly.

## 10. Nguồn chính thức

- PlayFab pricing/Development Mode: https://developer.microsoft.com/en-us/games/products/playfab/pricing/
- PlayFab pricing meters: https://learn.microsoft.com/en-us/gaming/playfab/pricing/meters/meters
- Azure Functions pricing: https://azure.microsoft.com/pricing/details/functions/
- Edgegap pricing: https://edgegap.com/resources/pricing
- PlayFab MPS pricing: https://learn.microsoft.com/en-us/gaming/playfab/multiplayer/servers/billing-for-thunderhead
- Amazon GameLift Servers pricing: https://aws.amazon.com/gamelift/servers/pricing/
- Photon pricing: https://doc.photonengine.com/photon/current/pricing
- Supabase pricing: https://supabase.com/pricing
- Neon pricing: https://neon.com/pricing
- CockroachDB pricing: https://www.cockroachlabs.com/pricing/
- RDS PostgreSQL pricing: https://aws.amazon.com/rds/postgresql/pricing/
