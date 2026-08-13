# ADR-0008: PlayFab managed meta backend, hosting giữ độc lập

**Trạng thái:** Accepted cho Phase 0–creator alpha; review trước soft launch  
**Ngày:** 2026-08-08  
**Owner:** Backend/Platform  
**Supersedes:** [ADR-0003](ADR-0003-managed-meta-and-server-hosting.md)

## Bối cảnh

Làng Hóng cần authentication, inventory/currency, progression, live configuration, leaderboard và các mutation dài hạn có authority nhưng chưa nên vận hành database/platform riêng. Đội ưu tiên C# và đã có kinh nghiệm PlayFab/Azure. Realtime combat vẫn chạy trên Unity Linux Dedicated Server và không được phụ thuộc vào lựa chọn meta backend.

ADR-0003 từng chọn UGS cho prototype/alpha. Chưa có dữ liệu production hoặc implementation UGS cần migrate, nên đây là thời điểm rẻ nhất để đổi baseline. Quyết định phải giữ được đường thoát sang .NET/PostgreSQL và không được ngầm khóa hosting vào PlayFab Multiplayer Servers.

## Decision drivers

- server-authoritative cho economy, reward, farm timer và leaderboard;
- C# strongly typed, debug/test độc lập Unity Editor;
- managed service để giảm database/on-call ở giai đoạn đầu;
- inventory API có idempotency, concurrency control và transaction history;
- chi phí có thể đo và giới hạn trước public alpha;
- hosting realtime, network framework và meta backend thay được độc lập;
- không để SDK/DTO/ID của vendor lọt vào Domain/Application hoặc protocol gameplay.

## Các phương án

### A — UGS managed meta

UGS tích hợp Unity tốt, có Cloud Code C# module, Authentication, Cloud Save và Economy. Nhược điểm trong bối cảnh hiện tại là đội đã quen PlayFab hơn, data/transaction model vẫn cần adapter và việc giữ UGS không tạo lợi thế đủ lớn để bù cho việc duy trì một stack thứ hai.

### B — PlayFab managed meta + Azure Functions C#

PlayFab cung cấp identity, Economy v2, entity/profile data, leaderboard/statistics, matchmaking/lobby và server hosting tùy chọn. CloudScript tích hợp Azure Functions cho phép viết C#, local debug và queued function, nhưng Azure subscription và Azure Functions được tính phí riêng.

Economy v2 đã GA, hỗ trợ inventory/currency, transaction history, optimistic concurrency bằng ETag, idempotency và atomic batch trong giới hạn API. Đổi lại là meter/quota, eventual read consistency ở một số flow và lock-in ở data model/API.

### C — Custom .NET + PostgreSQL ngay

Cho transaction/query/ownership tốt nhất nhưng làm đội phải sở hữu auth, schema, migration, backup, restore, security, monitoring và on-call quá sớm. Giữ làm escape hatch, không chọn cho Phase 0.

### D — Nakama hybrid

Giảm lock-in và mạnh về social/realtime control plane, nhưng self-host cần PostgreSQL/operations; managed cloud thêm chi phí. Không tạo lợi thế đủ lớn cho combat-first Phase 0 hiện tại.

## Quyết định

### Meta/backend được chọn

- Dùng **PlayFab Authentication/Identity** làm player identity duy nhất cho gameplay backend.
- Dùng **PlayFab Economy v2** cho catalog, virtual currency, item inventory và transaction history.
- Dùng **PlayFab Player/Entity data** cho profile/progression aggregate phù hợp khả năng query/version của dịch vụ; state nhiều aggregate hoặc cần transaction tùy chỉnh phải qua cổng đánh giá PostgreSQL, không ép vào một `PlayerData` blob.
- Dùng **PlayFab Leaderboards/Statistics** khi feature Phase 1 có consumer thật.
- Authoritative meta command chạy bằng **C# trên Azure Functions, đăng ký qua PlayFab CloudScript**. Không dùng Classic CloudScript JavaScript làm baseline.
- Party, voice, moderation, matchmaking/lobby chỉ bật khi feature spec cần; không enable trước để “đủ suite”.

### Hosting không bị khóa theo backend

- Unity Linux Dedicated Server vẫn là realtime authority.
- `IGameServerAllocator`, `ISessionDirectory`, `IJoinGrantIssuer` và `IHealthReporter` là project-owned ports.
- Dev dùng local process/container; public hosting benchmark **PlayFab MPS và Edgegap** bằng cùng server artifact, region, cold/warm allocation, SLO và cost model. ADR này không Accepted MPS cho production.
- FishNet/Photon decision trong ADR-0002 không thay đổi vì PlayFab không nằm trong vòng lặp simulation/transport 60 Hz.

### Boundary chống vendor lock-in

Các port tối thiểu do Application sở hữu:

```text
IPlayerIdentity
IPlayerProfileStore
IInventoryEconomy
IRulesetProvider
ILeaderboardGateway
IPartyDirectory
IMatchmaker
IGameServerAllocator
IJoinGrantIssuer
IMatchResultSink
ITelemetrySink
```

- `Infrastructure.PlayFab` map project contract sang SDK/REST DTO; Domain/Application không reference PlayFab SDK.
- Save/API/event dùng project-owned typed ID và schema version. `PlayFabId`, Entity DTO, error code và request model không đi qua port.
- Client chỉ login, đọc dữ liệu được phép và gửi intent. Currency/item/reward/rank/farm mutation đi qua trusted C# function hoặc dedicated-server identity.
- PlayFab developer secret không bao giờ nằm trong Unity build/repository. Secret đặt trong Azure/CI secret store, có expiry/rotation và IP allowlist khi phù hợp.
- Tách `dev`, `staging`, `prod` bằng PlayFab Title và Azure resources/secret/data riêng; không chỉ dùng một flag trong cùng Title.
- Mọi economy command có idempotency key, correlation ID, rate limit, audit/receipt và optimistic concurrency. Không dựa riêng vào retention idempotency của vendor cho audit dài hạn.
- Export định kỳ project-owned snapshot/ledger receipt tối thiểu cần cho support và migration; retention/PII phải có policy trước public alpha.

### UGS còn được phép dùng độc lập

UGS không còn là source of truth cho identity, save, economy hoặc leaderboard. Các capability Unity độc lập như Analytics/Diagnostics, CCD/Addressables delivery hoặc Vivox có thể được đánh giá theo feature riêng nếu:

- không tạo identity/persistence authority thứ hai;
- nằm sau adapter và có consent/retention/cost owner;
- có lý do đo được tốt hơn capability PlayFab hoặc vendor-neutral tương ứng;
- có ADR mới nếu ảnh hưởng hai module, security, protocol hoặc chi phí material.

Không dual-write cùng một domain sang PlayFab và UGS trong production.

## Hệ quả

### Tích cực

- Giữ stack C# xuyên Unity, pure Domain/Application và backend function.
- Economy v2 cung cấp primitives phù hợp cho inventory/currency cùng idempotency/concurrency thay vì tự dựng database ngay.
- Đội tận dụng kinh nghiệm PlayFab/Azure nhưng vẫn có port để thay từng capability.
- Match server, transport và hosting có thể benchmark/migrate độc lập meta backend.

### Tiêu cực

- CloudScript bằng Azure Functions cần Azure subscription riêng và có hóa đơn Azure ngoài meter PlayFab.
- PlayFab tính theo nhiều meter: profile/data, event, CloudScript, Economy, lobby/matchmaking, MPS compute và egress nếu dùng.
- Economy v2 có throttling và read-after-write có thể eventual; client/backend phải batch, cache và retry có giới hạn.
- Game Manager/Data model/API tạo lock-in lớn hơn custom PostgreSQL.

### Rủi ro và cách giảm

- **Secret bị lộ:** client không chứa developer key; dùng managed identity/Entra hoặc secret store, expiry, rotation, IP allowlist.
- **Grant trùng:** deterministic idempotency ID, project receipt/audit và unique match result; retry giữ nguyên body/key.
- **Conflict inventory:** ETag/conditional write, serialize mutation theo player khi cần, bounded retry.
- **Chi phí bất ngờ:** Development Mode cho spike, budget alert, cohort cap, dashboard theo từng meter trước creator alpha.
- **Vendor outage/lock-in:** project-owned contracts, export/checkpoint, provider adapter và migration drill trước soft launch.
- **Azure Function cold start/latency:** đo p95/p99 cold/warm; pre-warm hoặc chuyển hot path sang provisioned .NET service khi SLO buộc phải làm.

## Cổng xác nhận

Trước khi backend baseline được coi là production-capable, phải có một vertical slice `GrantMatchReward`:

1. client login PlayFab và không có privileged secret;
2. trusted C# function nhận versioned command + idempotency/correlation ID;
3. duplicate/retry chỉ grant một lần;
4. concurrent conflict được reject/retry an toàn;
5. Economy transaction/history và project receipt đối soát được;
6. p95/p99, error/rate-limit và cost meter quan sát được;
7. contract test chứng minh có thể thay adapter giả mà Domain/Application không đổi;
8. dev/staging/prod isolation và secret rotation được diễn tập.

Tất cả hiện là `PENDING USER-RUN/NOT IMPLEMENTED`; ADR Accepted không đồng nghĩa deployment đã pass.

## Migration/rollback

### Từ UGS baseline hiện tại

Chưa có UGS runtime integration hoặc player data thật. Migration hiện tại chỉ gồm cập nhật tài liệu, scaffold và adapter naming; không có data cutover. Không cài PlayFab SDK/Azure resource cho đến khi feature spec `GrantMatchReward` và người dùng cho phép package/deploy.

### Nếu rời PlayFab

1. đóng băng project-owned contract/schema version cần migrate;
2. export profile/inventory/receipt theo checkpoint và checksum;
3. implement adapter .NET 10 LTS + PostgreSQL hoặc provider mới sau cùng port;
4. shadow-read/đối soát trên dev/staging, không dual-write vô thời hạn;
5. migrate cohort có rollback marker; giữ PlayFab read-only trong cửa sổ rollback;
6. correction dùng compensating transaction, không sửa/xóa ledger history;
7. chỉ tắt adapter cũ sau reconciliation, backup/restore drill và SLO pass.

Mở ADR thay thế khi một trong các trigger kéo dài: cost vượt budget ba tháng, quota/throttle chặn roadmap, transaction/query cần workaround không an toàn, region/SLO không đạt, hoặc data ownership/compliance yêu cầu storage riêng.

## Nguồn

- PlayFab pricing và Development Mode: https://developer.microsoft.com/en-us/games/products/playfab/pricing/
- PlayFab pricing meters: https://learn.microsoft.com/en-us/gaming/playfab/pricing/meters/meters
- CloudScript dùng Azure Functions/C#: https://learn.microsoft.com/en-us/gaming/playfab/live-service-management/service-gateway/automation/cloudscript-af/
- Economy v2 inventory: https://learn.microsoft.com/en-us/gaming/playfab/economy-monetization/economy-v2/inventory/items-and-inventory-overview
- Economy v2 idempotency: https://learn.microsoft.com/en-us/gaming/playfab/economy-monetization/economy-v2/tutorials/idempotent-transactions-and-retries
- Economy v2 concurrency/ETag: https://learn.microsoft.com/en-us/gaming/playfab/economy-monetization/economy-v2/tutorials/etags-and-concurrency-control
- Economy v2 limits: https://learn.microsoft.com/en-us/gaming/playfab/economy-monetization/economy-v2/limits
- PlayFab Multiplayer Servers: https://learn.microsoft.com/en-us/gaming/playfab/multiplayer/servers/
- Secret key management: https://learn.microsoft.com/en-us/gaming/playfab/live-service-management/gamemanager/secret-key-management
- Entra ID authentication cho PlayFab API: https://learn.microsoft.com/en-us/gaming/playfab/identity/dev-identity/authentication/entra-id-api-authentication
