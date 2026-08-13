# Bo Lac Dau Phong — Architecture & Multiplayer Reference Review

**Status:** Research / Reference — Non-normative  
**Owner:** Technical Lead research backlog  
**Last reviewed:** 2026-08-08  
**Review trigger:** trước Phase 0 networking/backend spike hoặc khi reference project thay đổi lớn  
**Canonical for:** bằng chứng quan sát được từ working copy tại thời điểm review; không canonical cho kiến trúc Làng Hóng

> Tài liệu này chỉ trả lời “có gì đáng học hoặc cần tránh”. Nó không chấp nhận Mirror, PlayFab, Edgegap, Azure Functions hay bất kỳ pattern nào cho Làng Hóng. Kiến trúc hiện hành vẫn do `docs/architecture/`, ADR Accepted và feature spec sở hữu.

## 1. Phạm vi và giới hạn

Working copy được đọc tại:

```text
C:\_NewPPSGame\BoLacDauPhong\BoLacDauPhong
├─ Bo Lac Dau Phong/   Unity client + dedicated server build
└─ bolacdauphong_be/   Azure Functions backend
```

Đã xem code first-party, project settings, CI, multiplayer/reconnect, bootstrap, end-game, PlayFab gateway/cache, Edgegap allocation và backend authority. Không lấy `Library/`, generated project files, asset vendor, `_worktrees/` hoặc file build làm bằng chứng kiến trúc.

Snapshot không phải release sạch:

- Unity checkout ở nhánh `develop`, HEAD quan sát được `54dab70d1`, có thay đổi chưa commit.
- Backend checkout ở nhánh rebase/refactor, HEAD quan sát được `aa1760f`, có commit/chỉnh sửa chưa nhập về develop.
- Vì vậy mọi số liệu và line reference chỉ đúng cho working copy ngày review.

## 2. Kiến trúc quan sát được

| Lớp | Hiện trạng quan sát được |
|---|---|
| Unity | Unity `6000.3.12f1`, mobile client và Linux Dedicated Server từ cùng project |
| Realtime | Mirror được nhúng dưới `Assets/TechFusion/OodlesParty/ThirdParty/Mirror`; KCP/Telepathy/SimpleWeb hiện diện |
| Match/control | PlayFab Multiplayer matchmaking/lobby; Azure Function điều phối deployment; Edgegap cấp server |
| Meta/persistence | PlayFab Player Data, Economy V2, TitleData, Shared Group; Azure Functions .NET `net10.0` |
| Content | Addressables cho client; server dùng scene/prefab đã strip và bỏ preload content client |
| CI | GitLab CI build Android, iOS và Linux Dedicated Server; job hiện là manual/allow-failure |
| Quy mô source | 552 file C# dưới `Assets/BoLacDauPhong/Script`, 0 `.asmdef` first-party trong vùng đó; backend có 40 Functions, 38 Helpers, 20 Models |
| Realtime footprint | Quan sát được khoảng 28 file `NetworkBehaviour`, 24 `[Command]`, 37 `[ClientRpc]`, 12 `[TargetRpc]`, 57 `[SyncVar]` trong vùng first-party |

Luồng match chính đang có dạng:

```text
Client
  -> PlayFab matchmaking ticket
  -> PlayFab match-found event
  -> Azure DeployMatchServer
  -> Edgegap deployment + webhook
  -> PlayFab SharedGroup status/endpoint/serverListening
  -> Mirror/KCP connect
  -> Unity server-authoritative gameplay
  -> Azure SubmitMatchResult
  -> PlayFab Economy/Player Data + late-fetch result
```

Đây là bằng chứng thực tế hữu ích cho việc tách control plane, realtime data plane và meta plane, nhưng implementation cụ thể còn nhiều ràng buộc/rủi ro nêu ở mục 4.

## 3. Pattern đáng học — chỉ ở mức ý tưởng

### 3.1 Tách ba plane và không để client gọi provider hosting

Matchmaking nằm ở PlayFab, allocation nằm sau Azure Function, Edgegap credential không đi vào client, còn Mirror server xử lý realtime. Đây là pattern đúng hướng:

- client gửi intent/ticket;
- backend/control plane quyết định allocation;
- client chỉ nhận endpoint sau khi deployment đủ điều kiện;
- realtime server không trực tiếp trao economy reward cho client.

**Cách chuyển sang Làng Hóng:** giữ interface vendor-neutral như `IMatchmaker`, `IGameServerAllocator`, `IJoinGrantIssuer`, `IMatchResultSink`; không copy DTO/SDK type của PlayFab hoặc Edgegap.

### 3.2 Phân biệt container ready với gameplay socket ready

Reference project phát hiện một lỗi vận hành thật: webhook “deployment ready” có thể đến trước khi Unity boot xong và KCP bind UDP. Họ thêm `MarkServerListening`, client đợi `serverListening` hoặc grace fallback rồi mới connect.

**Bài học:** lifecycle tối thiểu nên là:

```text
Allocated -> ProcessStarted -> RulesLoaded -> TransportListening -> ReadyForPlayers
             -> Draining -> ResultFlushed -> Terminated
```

Provider readiness không được đồng nghĩa với application readiness. Làng Hóng nên có signed assignment chỉ usable sau `TransportListening`, health/readiness tách biệt và drain hook rõ ràng.

### 3.3 Reconnect mobile là một state machine riêng

Reference có các lớp riêng cho liveness probe, soft reconnect, fresh-connect guard, post-login reconnect, reconnect gate, roster và server registry. App-level ping/pong giúp không phải chờ KCP heartbeat timeout sau pause/resume; `LastMatchId` + stored result hỗ trợ recovery khi app/server đã đổi trạng thái.

Đáng mang sang dưới dạng acceptance criteria:

- pause/focus, mất mạng ngắn và đổi mạng phải có đường xử lý riêng;
- probe phải có nonce/timeout và không dựa duy nhất vào flag `isConnected`;
- reconnect token phải bị invalid khi logout/account đổi;
- reconnect terminal failure có typed reason code;
- slot/server state giữ theo grace policy, có bot/neutral/forfeit theo feature spec;
- kết quả/reward phải late-fetch được nếu RPC cuối trận bị mất.

Không copy nguyên static token/coroutine orchestration. Target nên dùng state machine test được, `CancellationToken`, clock inject được và bounded retry.

### 3.4 Trusted roster snapshot và bỏ qua cosmetic client khai trong matched mode

Dedicated server nhận roster/cosmetic snapshot từ control plane qua environment. Trong matched mode, server kiểm membership và không tin display name/equipped item do client gửi. Backfill reserve bot slot trước khi gọi verify để giảm race.

**Bài học:** snapshot immutable theo `matchId + rosterVersion + rulesetVersion` rất hữu ích. Reserve-before-async-verify cũng là pattern tốt nếu reservation có TTL/rollback.

**Phải nâng cấp:** membership check không thay thế identity proof. Làng Hóng cần short-lived signed `JoinGrant` bind `playerId`, `matchId`, `serverInstance`, `build/protocol`, expiry và nonce.

### 3.5 Result/reward đi qua backend và có recovery path

Unity server tạo score snapshot, backend xếp hạng, resolve reward từ config, grant Economy với deterministic idempotency ID và ghi result cho late fetch. Các player được xử lý song song và một player lỗi không làm mất UI kết quả của cả match.

Đáng học:

- client không gửi winner/reward như truth;
- reward config nằm server-side;
- deterministic idempotency per `matchId + playerId`;
- result payload dùng được cho happy path RPC và recovery query;
- read/write độc lập được gom/batch hoặc chạy song song.

**Phải nâng cấp:** UI result và durable reward receipt là hai trạng thái khác nhau. Partial grant phải trả `RewardPending/PartialFailure`, có retry/compensation; không được trả success chung rồi chỉ log lỗi từng player.

### 3.6 Gateway/cache/batch làm choke point cho BaaS

Backend ép PlayFab call qua `PlayFabGateway`, đo latency từng operation; `PlayFabCache` gom TitleData/catalog; helper có multi-key read/write, batch inventory và read-first/write-later bằng `Task.WhenAll`.

Pattern có thể áp dụng cho mọi vendor:

- adapter/gateway duy nhất;
- telemetry theo operation/category/correlation ID;
- immutable config cache theo version;
- batch trước, song song phần độc lập, giữ tuần tự cho charge/grant/consume phụ thuộc;
- deterministic idempotency và bounded concurrency.

Không copy static global gateway trực tiếp. Adapter của Làng Hóng phải implement Application port, nhận timeout/cancellation, retry policy chỉ cho operation idempotent và có rate-limit/backpressure.

### 3.7 Bootstrap theo bước có timing và fail-fast

`BootstrapPipeline` tách auth, player init, config, inventory, content warmup thành `IBootstrapStep`; các step độc lập có thể nằm trong `ParallelBootstrapStep`; mỗi step log thời gian và pipeline dừng ở lỗi đầu tiên.

Ý tưởng này phù hợp client bootstrap của Làng Hóng. Bản target nên bổ sung:

- typed result/error thay cho string;
- timeout và cancellation cho từng step;
- retry policy/skip policy khai báo bằng data;
- dependency graph nhỏ thay vì callback lồng sâu;
- offline/degraded mode được feature spec cho phép;
- test fake step/fake clock.

### 3.8 Component composition cho character ability

`ICharacterFeature` + controller trung tâm gom feature, dispatch lifecycle, phân biệt predicted/server-authoritative ability, có prediction sequence/reject reason và watchdog cho predicted ability bị kẹt.

Có thể học:

- ability khai authority rõ;
- request chứa context server cần validate;
- prediction có sequence và đường confirm/reject;
- presentation phản ứng qua signal thay vì quyết định gameplay;
- watchdog cho action active khi owner disconnect.

Không dùng implementation này làm simulation core. Nó còn phụ thuộc `UnityEngine.Vector3`, `Time`, `Rigidbody`, `MonoBehaviour` và Mirror. Làng Hóng vẫn cần pure tick simulation/domain state; MonoBehaviour chỉ là adapter/presentation.

### 3.9 Dedicated Server build riêng và bỏ client content

Reference có Linux Server subtarget, scene list riêng, `-batchmode -nographics`, stripping, Addressables preload bypass và server secret đọc từ environment.

Giữ các mục tiêu đó, nhưng dùng assembly/dependency boundary thật. Không dựa vào hàng trăm `#if HEADLESS_SERVER` hoặc patch YAML asset trong pre-build để chứng minh server không chứa presentation.

## 4. Rủi ro và anti-pattern không được copy

### 4.1 Security — cần xử lý khẩn ở reference project

Review chỉ xác minh filename/tracked state, không đọc hay xuất nội dung secret.

1. Git đang track `.env.edgegap.local`, backend `local.settings.json`, nhiều Google service/OAuth JSON, plist client config và keystore/key text. Đây là incident-level hygiene issue: cần inventory, revoke/rotate, đưa vào secret manager, xóa khỏi index/history theo kế hoạch phối hợp và bổ sung secret scanning.
2. 35 HTTP trigger quan sát được dùng `AuthorizationLevel.Anonymous`; nhiều function economy/player lấy `CallerEntityProfile` trực tiếp từ JSON body. Nếu không có gateway restriction hoặc chữ ký upstream ngoài repo, caller có thể giả identity. Phải xác minh deployment config ngay và thêm auth middleware/PlayFab request verification.
3. Mirror join request mang raw `playFabId + matchId`; matched roster check không chứng minh người kết nối sở hữu `playFabId`. Không dùng raw ID làm authentication.
4. Game server gọi backend bằng một static shared secret. Lộ một container có thể mở blast radius toàn fleet. Nên dùng short-lived per-instance credential hoặc signed result envelope có key rotation/audience/nonce.
5. Logging middleware capture full HTTP body và có thể gửi log lỗi sang Discord. Cần allowlist field, redaction token/receipt/PII, size cap, retention và không đẩy raw request ra webhook.
6. `SubmitMatchResult` chưa thể hiện binding mạnh với server instance, roster version, result nonce/hash hoặc one-time receipt. Shared secret + `matchId` không đủ cho high-value economy.

Các điểm trên là cảnh báo cho reference project và là negative evidence cho Làng Hóng; không phải mô tả exploit đã được xác nhận trên production. Hạ tầng/gateway bên ngoài repo chưa được review.

### 4.2 Boundary không được compiler bảo vệ

- 552 script dưới thư mục first-party chính nhưng không có `.asmdef` first-party trong vùng đó.
- Server/client tách phần lớn bằng `HEADLESS_SERVER`/`UNITY_SERVER`, scene stripper và post-build bundle deletion.
- Presentation, networking và gameplay thường cùng assembly; `NetworkBehaviour`, Rigidbody và UI dễ xuyên boundary.
- Build optimizer tạm patch YAML rồi restore. Dù có backup recovery, đây là đường build mong manh và khó audit.

Làng Hóng phải giữ `.asmdef` theo Domain/Application/Contracts/Infrastructure/Presentation/ServerHost và CI fail theo dependency graph. Server content phải nhỏ từ authoring/packing, không “cắt bỏ sau cùng” bằng mutation asset.

### 4.3 God object và global mutable state

Working copy có nhiều class rất lớn: UI screen khoảng 4.686 dòng, `LobbySession` khoảng 2.104, nhiều Gacha/UI class 1.700–2.400, `CustomNetworkManager` khoảng 1.514 và `SoftReconnectOrchestrator` khoảng 1.147 dòng. `GameConstants` khoảng 817 dòng gom nhiều domain.

Rule “mọi cross-class command dùng static Action/event” cũng có thể biến event bus global thành dependency ẩn, khó biết owner/lifecycle và dễ leak subscription. Không coi static event là decoupling mặc định.

Làng Hóng nên dùng module owner, application port/typed event, composition root, state machine nhỏ và class có một lý do thay đổi. Constant kỹ thuật khác catalog/business config; không gom tất cả vào một string bag.

### 4.4 Contract/protocol drift

- Project context vẫn ghi “Unity Netcode” trong khi code hiện dùng Mirror sâu.
- Client/backend có model JSON song song (`EndGameModels` và backend DTO) thay vì shared/generated contract.
- Join message và nhiều result DTO chưa mang protocol/build/schema version rõ ràng.
- Client/server fallback và comment sự cố đang đóng vai trò tài liệu vận hành phân tán.

Làng Hóng cần contract project/schema generation, compatibility matrix, protocol version từ ngày đầu và ADR cập nhật cùng implementation.

### 4.5 Exactly-once và concurrency chưa đủ mạnh

- Deployment guard tự ghi rõ SharedGroup không có atomic compare-and-swap; read-then-write chỉ “đủ trong thực tế” có thể tạo duplicate dưới race.
- Match-result guard đọc stored result trước grant không phải atomic receipt. Economy grant có idempotency riêng, nhưng XP/quest/side effect phải chứng minh cùng guarantee.
- Per-player error bị swallow để UI vẫn chạy, có nguy cơ partial economy mà response vẫn success.
- SharedGroup đang gánh lock, session directory, recovery result và deployment state; cần TTL/size/consistency/cleanup contract rõ.

Làng Hóng nên dùng unique receipt/transaction hoặc conditional write cho mutation dài hạn; ephemeral state không được đóng vai durable ledger.

### 4.6 Error/observability chưa thành contract hoàn chỉnh

- Một số domain error trả HTTP 200 + `{ success:false }`, làm retry/metric/cache khó chuẩn hóa.
- Logging có function/invocation timing tốt nhưng chưa thấy end-to-end correlation xuyên ticket -> deployment -> server -> reward.
- Discord alert không thay dashboard, SLO hoặc durable incident evidence.

Target cần typed error mapping, HTTP semantics nhất quán, correlation ID xuyên ba plane, metric p50/p95/p99 và redaction policy.

### 4.7 CI/test gate còn yếu

- GitLab jobs đang manual và `allow_failure: true`.
- Không thấy test stage trong CI được đọc.
- Backend `Tests/` của checkout hiện chỉ còn `bin/obj` generated artifact, không thấy source test; trong khi có 40 Functions và nhiều flow economy.
- Client có editor/debug/test tools nhưng không tương đương unit/integration/network impairment suite bắt buộc.

Không dùng “build thành công” thay test. Phase 0 của Làng Hóng cần unit pure simulation, contract test, headless integration, reconnect test, latency/loss test, soak và dependency gate.

## 5. Ma trận chuyển giao sang Làng Hóng

| Quan sát từ reference | Xử lý ở Làng Hóng | Trạng thái |
|---|---|---|
| Control/realtime/meta tách nhau | Giữ logical split qua vendor-neutral ports | Candidate đã phù hợp architecture Proposed |
| `serverListening` gate | Thiết kế readiness lifecycle + signed assignment | Candidate cần spike |
| Mobile liveness/reconnect | Viết feature spec/state machine và test pause/network switch | Candidate cần spike |
| Trusted roster env snapshot | Dùng immutable roster/ruleset snapshot | Candidate cần contract |
| Raw PlayFabId join | Thay bằng signed short-lived `JoinGrant` | Reject implementation |
| Shared fleet secret | Per-instance identity/signed envelope | Reject implementation |
| Match result backend grant | Giữ authority + durable idempotent receipt | Adopt concept, redesign storage |
| PlayFab gateway/cache/batch | Adapter/port có timeout, telemetry, backpressure | Adopt concept |
| Callback bootstrap pipeline | Typed async pipeline có cancellation/timeout | Adapt |
| Ability component + prediction sequence | Học composition/reconcile; giữ pure simulation core | Adapt |
| `#if` + scene/YAML stripping | `.asmdef`/build graph/server content boundary | Reject as primary isolation |
| Shared/generated DTO absent | Contract package/schema generation | Reject duplication |

Không hàng nào trong bảng tự đổi ADR status hoặc khóa vendor.

## 6. Candidate validation backlog

Chỉ đưa vào Phase 0 khi Product/Tech Lead chọn; đây không phải committed scope.

1. **JoinGrant v1:** ký số, TTL 30–90 giây, bind player/match/server/build/protocol/nonce; replay test và key rotation.
2. **Reconnect spike:** pause 5/30/120 giây, network switch, 1–3% loss, server death, logout/account switch; typed terminal state.
3. **Readiness/drain:** đo thời gian `Allocated -> TransportListening`; client không connect trước listening; shutdown không mất result.
4. **MatchResultEnvelope:** server instance identity, roster/ruleset version, result hash, one-time receipt, duplicate/partial retry test.
5. **Meta gateway:** batch/cache/version, timeout/cancellation, bounded concurrency, metric cost driver và redaction.
6. **Assembly proof:** Linux Server build fail nếu kéo Presentation/UI/rendering; report dependency và build size.
7. **Contract proof:** một schema sinh DTO client/server/backend, compatibility test N/N-1.
8. **Security baseline:** secret scan, dependency scan, no tracked credential, anonymous endpoint audit, log-redaction test.

## 7. Evidence map

Các path dưới đây thuộc reference project, không phải source của Làng Hóng:

| Evidence | Path/line quan sát |
|---|---|
| Unity version | `ProjectSettings/ProjectVersion.txt` |
| Mirror manager và reconnect | `Assets/BoLacDauPhong/Script/Gameplay/CustomNetworkManager.cs:17`, `Gameplay/Reconnect/` |
| Join message không có signed proof | `Gameplay/Reconnect/MatchAuthMessages.cs:16-24` |
| Matched roster/custom auto-accept | `Gameplay/Reconnect/MatchAuthenticator.cs:57-150` |
| Backfill reserve rồi verify | `Gameplay/Reconnect/MatchAuthenticator.cs:153-268` |
| App-level nonce liveness probe | `Gameplay/Reconnect/LivenessProbe.cs:7-143` |
| Matchmaking -> Azure -> Edgegap -> SharedGroup | `Multiplayer/MatchmakingQuickMatchService.cs:22-34` |
| Socket-ready gate | `Multiplayer/DeploymentGateService.cs:75-188`, `Functions/MarkServerListening.cs` |
| Server secret từ environment | `Assets/BoLacDauPhong/Script/Core/ApiManager.Server.cs:266-281`, backend `Helper/ServerAuthHelper.cs` |
| Backend authoritative result | backend `Functions/SubmitMatchResult.cs`, `Helper/MatchResultProcessor.cs:39-114` |
| Deterministic reward idempotency | backend `Helper/MatchResultProcessor.cs:256-344` |
| SharedGroup/CAS limitation | backend `Functions/DeployMatchServer.cs:161-205` |
| PlayFab gateway/cache/batch | backend `Helper/PlayFabGateway.cs`, `PlayFabCache.cs`, `PlayFabHelper.cs` |
| Bootstrap steps/timing | `Bootstrap/BootstrapPipeline.cs`, `Steps/ParallelBootstrapStep.cs` |
| Ability composition/prediction | `AbilitySystem/Core/IAbility.cs`, `CharacterFeatureController.cs`, `AbilityBase.cs` |
| Linux server build | `.gitlab-ci.yml`, `Assets/Editor/CI/BuildLinuxServerCommand.cs` |
| Server build patch/strip approach | `Assets/Editor/CI/HeadlessServerSceneStripBuildProcessor.cs`, `ServerBuildSizeOptimizer.cs` |
| Anonymous body-derived identity | backend `Functions/OnPlayerLogin.cs:34-59`, `PurchaseItemWithGold.cs:26-51` |
| Full-body error logging | backend `Helper/FunctionInvocationLoggingMiddleware.cs` |

## 8. Promotion rule

Muốn dùng một kết luận trong tài liệu này:

1. tạo spike/test có acceptance metric;
2. ghi kết quả vào canonical architecture/options paper;
3. mở hoặc cập nhật ADR nếu ảnh hưởng vendor, trust boundary, protocol, database hay cost;
4. cập nhật feature spec nếu thay behavior/reconnect UX;
5. chỉ sau khi ADR/spec được chấp thuận mới coi là yêu cầu triển khai.

