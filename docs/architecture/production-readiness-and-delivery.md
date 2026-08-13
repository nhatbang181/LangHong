# Production readiness, release và operations architecture

**Trạng thái:** Proposed target; triển khai tăng dần theo [production master plan](../product/production-master-plan.md)  
**Owner:** Technical Lead + Live Operations Owner  
**Review cadence:** mỗi phase gate, trước public test và khi CCU/chi phí tăng gấp đôi  
**Phạm vi:** từ source change đến client/backend/dedicated-server release, observability, security, incident và rollback

## 1. Production là một chuỗi bằng chứng

Production-ready không có nghĩa là “build chạy trên máy dev”. Mỗi release phải chứng minh:

- đúng requirement/version/config;
- deterministic/authoritative ở state quan trọng;
- test và performance pass trên target;
- artifact tái tạo, ký, truy nguồn và rollback được;
- environment/secret tách biệt;
- telemetry đủ phát hiện và chẩn đoán;
- migration/compatibility không làm mất dữ liệu;
- chi phí và blast radius có giới hạn;
- owner/on-call/runbook rõ trước khi mở người chơi.

## 2. Deployable topology

```mermaid
flowchart TB
  C["Unity client\nAndroid / Windows"]
  E["PlayFab / function entry"]
  M["Meta application\nAzure Functions C#"]
  D["Managed player data\nAuth / Economy / Save / Friends"]
  MM["Matchmaker + allocation"]
  S["Unity Linux DGS\nrealtime authority"]
  O["Observability\nlogs / metrics / traces / analytics"]
  A["Admin/liveops pipeline"]

  C --> E --> M --> D
  C --> MM --> S
  S --> M
  C --> O
  M --> O
  S --> O
  A --> M
  A --> D
```

### Client

- Render/input/UI/prediction/interpolation và local cache.
- Chỉ gửi intent/input; không được giữ service credential.
- Có app/build/protocol/content/ruleset version trong mọi session envelope.
- Không truy cập admin API hoặc mutation path bị Access Control cấm.

### Dedicated Server

- Unity Linux Dedicated Server subtarget, headless.
- Sở hữu realtime combat state, tick, validation và signed result envelope.
- Không tham chiếu Presentation/UI/Animator/Audio/texture/Addressables presentation.
- Chỉ tải versioned ruleset và server-safe catalog cần thiết.
- Không là database lâu dài; persist qua idempotent meta command.

### Meta backend

- Baseline Phase 0–creator alpha: PlayFab Identity/Economy v2/Player-Entity data + Azure Functions C# theo ADR-0008.
- Sở hữu progression, inventory, currency, reward, farm/fish/card result, reservation và social permissions.
- Adapter boundary bảo vệ domain/application khỏi vendor SDK.
- PostgreSQL/custom .NET là escape hatch, không dựng trước khi gate về query/transaction/cost/portability bị chạm.

### Control plane

- CI/CD, config publish, environment promotion, catalog/addressables publish, feature flags, schema migration và incident controls.
- Không chạy trong client/DGS gameplay loop.
- Quyền admin theo least privilege và audit log.

## 3. Environments

| Environment | Dữ liệu | Người dùng | Mục đích | Quyền deploy |
|---|---|---|---|---|
| `local` | fake/emulator/seed | developer | unit, pure simulation, UI | local owner |
| `dev` | disposable | team | integration, content iteration | CI + developer role |
| `test` | synthetic, resettable | QA/internal | E2E/network/load | CI service role |
| `staging` | production-like, sanitized | internal/creator allowlist | release candidate, migration rehearsal | release approver |
| `production` | real player data | public cohorts | live service | protected environment + approval |

Rules:

- Project/environment ID explicit; không suy ra bằng branch name ở runtime.
- Secret không nằm trong repo, build log, client config hoặc Unity asset.
- Production data không copy xuống dev; chỉ fixture/sanitized export đã duyệt.
- Mỗi environment có budget alert, rate limit, retention và kill switch riêng.
- Deploy production chỉ từ immutable artifact đã pass staging; không build lại source tại promotion time.

## 4. Artifact và version model

Một release gồm `ReleaseManifest`:

```text
releaseId
gitCommit
unityEditorVersion
clientBuildVersion
serverBuildVersion
metaBackendVersion
protocolVersionRange
contentManifestVersion
rulesetVersion
databaseSchemaVersion
featureFlagSnapshot
artifactHashes
provenanceReportHash
testEvidenceLinks
approvals
```

Compatibility matrix phải trả lời:

- client N có vào server N/N-1 không;
- server nào hiểu ruleset/content version nào;
- backend hỗ trợ client cũ trong bao lâu;
- packet/contract field nào optional/deprecated;
- khi mismatch, UX yêu cầu update hay fallback gì.

Không dùng một `version = 1` chung cho mọi thứ. Build, protocol, content, ruleset và DB schema thay đổi độc lập.

## 5. CI pipeline

```mermaid
flowchart LR
  P["Pull request"] --> F["Fast gates"]
  F --> U["Unity compile + tests"]
  U --> B["Build artifacts"]
  B --> I["Integration / network / content"]
  I --> S["Security + provenance + SBOM"]
  S --> C["Release candidate"]
  C --> ST["Staging deploy + smoke"]
  ST --> AP["Approval"]
  AP --> PR["Progressive production rollout"]
```

### Fast gates

- docs/links/governance validation;
- formatting/analyzers;
- JSON/YAML/schema validation;
- `.asmdef` dependency graph forbidden-edge check;
- generated contract drift check;
- secret scan và large binary/LFS policy;
- license/provenance completeness cho changed content.

### Compile/test gates

- pure Domain/Application unit tests;
- Unity EditMode tests;
- PlayMode smoke khi có Presentation/scene impact;
- backend unit/contract tests;
- migration forward/backward compatibility fixtures;
- no-presentation dedicated-server dependency test.

### Artifact gates

- Android development build và Windows/Editor smoke trong Phase 0;
- Linux Dedicated Server build khi module đã cài;
- content catalog/addressables report;
- immutable hashes, build log và symbols mapping;
- artifact retention theo release class.

### CI provider strategy

Baseline chi phí thấp:

1. GitHub-hosted runner cho docs/schema/pure .NET/secret/license gates.
2. Local/manual Unity batch validation trong bootstrap khi chưa có remote license runner.
3. Private, isolated Unity self-hosted runner hoặc Unity Build Automation khi team cần build tự động thường xuyên.
4. Không chạy untrusted public PR trên runner có Unity license/production secret.

Khi dùng self-hosted runner, ưu tiên ephemeral/JIT, tối thiểu secret, restricted repository, external logs và wipe workspace sau job. Không biến máy dev cá nhân có credential thành public PR runner.

## 6. CD và progressive delivery

Promotion order:

```text
dev -> test -> staging -> internal -> creator cohort -> 5% -> 25% -> 100%
```

Mỗi bước có:

- observation window;
- error/crash/latency/cost thresholds;
- cohort/region/build allowlist;
- rollback owner và command/runbook;
- feature flag kill switch độc lập với binary rollback.

Rollout DGS/server trước chỉ khi client compatibility matrix cho phép. Breaking protocol cần side-by-side server pools hoặc hard-update window có kế hoạch.

## 7. Configuration và liveops

Phân lớp config:

| Lớp | Ví dụ | Owner | Publish |
|---|---|---|---|
| build-time | package, scripting define, scene list | engineering | CI build |
| content catalog | item/fish/crop/character definitions | design/content | reviewed content publish |
| server ruleset | damage, timers, rewards, drop table | design + backend | versioned authoritative deploy |
| remote config | feature flag, cohort, tuning safe range | liveops | audited promotion |
| secret | key/token/credential | platform | secret manager only |

Mọi config có schema, unit/range, default dev-safe, owner và validation. Remote Config không được dùng để inject arbitrary script/URL/secret.

Risky liveops changes cần dry-run/simulation:

- economy source/sink projection;
- reward/drop table total probability;
- crop/fish timers và cap;
- matchmaking/shard capacity;
- feature flag dependency/conflict.

## 8. Observability

### Correlation

Các ID bắt buộc xuyên luồng phù hợp:

```text
traceId
requestId
idempotencyKey
playerIdHash
sessionId
partyId
matchId
serverAllocationId
releaseId
rulesetVersion
```

Không log access token, chat plaintext mặc định, receipt, raw PII hoặc full save blob.

### Three signals + product analytics

- **Metrics:** request rate/error/latency, DGS tick p50/p95/p99, allocation time, CCU, queue time, bandwidth, DB conflict, economy mutation, cost units.
- **Logs:** structured JSON, severity/event code, correlation, sanitized fields.
- **Traces:** meta command, backend dependency, allocation/result persistence; sampling theo environment/error.
- **Analytics:** product question đã định nghĩa; không dùng analytics như operational ledger.

### Initial SLO targets

Các con số là target Phase 0/1, phải đo và ADR nếu thay đáng kể:

| SLI | Target ban đầu | Alert/decision |
|---|---:|---|
| DGS tick duration p95 | ≤ 12 ms ở 60 Hz | fail soak nếu vượt budget kéo dài |
| Authoritative input age p95 | ≤ 3 ticks trong profile mục tiêu | inspect network/cpu |
| Match allocation p95 | ≤ 30 s creator alpha | scale/provider review |
| Meta command success | ≥ 99.5% ngoài planned maintenance | rollback/incident |
| Economy duplicate mutation | 0 | severity 1 investigation |
| Crash-free sessions | ≥ 99.5% alpha; tăng trước public | block rollout |
| Save/reward durability | không mất acknowledged mutation | severity 1 |

Error budget, traffic thật và provider limits quyết định khi nào tăng SLO; không hứa 99.99% khi chưa có nhu cầu/chi phí.

## 9. Security architecture

### Trust boundaries

- Client/device/network là untrusted.
- Dedicated server process có authority trong match nhưng không được giữ broad admin credential.
- Match result phải có allocation/session binding, nonce/version và server identity validation.
- Cloud Code/backend xác minh player ownership/permission, không tin `playerId` trong body.
- Admin/liveops path tách role, MFA/provider policy, approval và audit.

### Mandatory controls

- Authentication và object-level authorization cho mọi player/resource/party/farm.
- Server-side input validation, monotonic tick/sequence, bounds và rate limit.
- Idempotency + optimistic concurrency/write lock cho mutation.
- Economy ledger/audit envelope; không update balance kiểu read-modify-write ở client.
- Replay protection cho signed/redeemed result.
- Command allowlist; không deserialize type tùy ý.
- Dependency/package pin, lockfile, vulnerability/license review.
- Secret scanning, rotation và environment-scoped credential.
- Abuse controls cho chat, invite, teleport, report/block và Hái Ké.
- Data deletion/export/retention path trước public launch.

### Threat cases phải test

- forged combat result hoặc reward amount;
- replay same idempotency/result token;
- concurrent harvest/purchase trên hai device;
- packet flood/impossible input/tick manipulation;
- join grant reuse/cross-party teleport;
- object ID tampering để đọc/sửa farm của người khác;
- client bypass cooldown/clock;
- malicious chat/report spam;
- compromised build/config/art source hoặc CI runner.

## 10. Data lifecycle và recovery

- Mỗi authoritative record có owner module, retention, privacy class và delete/export policy.
- Migration chạy expand -> dual/read compatible -> backfill -> contract; không phá client cũ ngay.
- Backup chỉ có giá trị khi restore rehearsal pass.
- Pre-production dùng synthetic fixtures; staging rehearsal dùng sanitized data contract.
- RPO/RTO ban đầu:
  - economy/entitlement: RPO gần 0 cho acknowledged transaction; provider capability phải được xác nhận;
  - social/profile/farm: RPO target ≤ 15 phút nếu self-hosted DB sau này;
  - RTO alpha target ≤ 4 giờ; public target được chốt theo doanh thu/CCU.
- Mọi destructive migration có snapshot/backup, dry-run, row/count invariant và rollback/roll-forward strategy.

## 11. Dedicated server packaging

Image/process contract:

- Linux x64 Dedicated Server artifact;
- non-root runtime khi container hóa;
- read-only image; writable temp/log volume tối thiểu;
- config/secret inject qua environment/provider, không bake;
- health endpoint hoặc process probe: startup, ready, live;
- graceful drain/termination và final result flush có timeout;
- max match lifetime/idle timeout;
- structured stdout/stderr;
- release/ruleset/protocol version tại startup log và health metadata.

Dockerfile/provider manifests chỉ được thêm sau khi Linux build module và local DGS smoke pass. Không viết deployment “giả” chưa có binary contract.

## 12. Performance và capacity

Capacity model tối thiểu:

```text
peakCCU
playersPerMatch
serverProcessesPerNode
cpuPerProcess
memoryPerProcess
egressPerPlayerSecond
matchStartsPerMinute
allocationHeadroom
```

Load tiers:

1. pure simulation benchmark;
2. one DGS process synthetic clients;
3. multi-process node saturation;
4. matchmaking/allocation burst;
5. meta command/load + retry storm;
6. 2–8 hour soak với leak/GC/network loss.

Không scale theo average CPU duy nhất. Cần queue/allocation p95, tick budget, memory và region capacity buffer.

## 13. Incident management

Severity baseline:

| Severity | Ví dụ | Hành động đầu |
|---|---|---|
| SEV-1 | mất/nhân economy, auth compromise, toàn bộ service down | freeze rollout/economy path, incident owner, preserve evidence |
| SEV-2 | region/mode unavailable, high crash/desync | cohort/region disable, rollback/scale, update status |
| SEV-3 | degraded feature có workaround | flag off, queue fix, monitor |

Runbook bắt buộc trước public:

- rollback client/content/ruleset/backend/DGS;
- disable rewards/economy mutation;
- provider outage/failover behavior;
- bad migration/reconciliation;
- secret compromise/rotation;
- chat/moderation abuse spike;
- cost runaway/traffic attack;
- corrupted asset catalog.

Post-incident tạo action có owner/date, thêm regression test và cập nhật canonical docs; không chỉ viết timeline.

## 14. Release gates theo phase

### Phase 0 — Foundation

- docs/schema/assembly dependency validation;
- Unity client bootstrap compile/build;
- pure simulation test;
- Linux DGS module + headless build/no Presentation;
- network benchmark harness;
- sanitized release manifest;
- no production secret/service data.

### Phase 1 — Combat marketing slice

- 1v1 server-authoritative profile pass 20/80/150 ms;
- reconnect/timeout/result idempotency;
- crash/tick/network dashboards;
- internal/creator cohort rollout và rollback;
- Android target-device budget;
- capture-friendly build không bypass production authority.

### Creator alpha/social expansion

- auth/account recovery, block/report, privacy/retention;
- party/shard/teleport permission and abuse tests;
- moderation operations;
- economy ledger/reconciliation;
- capacity/cost budget alerts.

### Soft launch

- staging parity, restore/migration rehearsal;
- store compliance/IAP receipt path nếu bật monetization;
- on-call/runbook/ownership;
- progressive rollout và remote kill switches;
- 2–4 week live KPI/error/cost evidence trước global scale.

## 15. Build-vs-buy decision triggers

Không đổi provider vì cảm giác. Mở ADR khi một trong các trigger xảy ra:

- feature bắt buộc không thể biểu diễn an toàn;
- rate/size/query/transaction cap chạm trong forecast 2 phase;
- provider cost > agreed percentage doanh thu hoặc self-host break-even có evidence;
- outage/latency/SLO liên tục vượt error budget;
- data portability/compliance/publisher requirement;
- team có đủ owner vận hành custom stack; không chỉ đủ khả năng viết code.

## 16. Definition of production-ready release

Một release public chỉ được ký khi:

- ReleaseManifest immutable và artifact hashes match;
- compatibility/migration/rollback tested;
- CI gates pass, critical security/license/provenance issue = 0;
- staging smoke/load/target-device evidence linked;
- dashboards/alerts/runbooks và owner active;
- cost forecast/limit configured;
- feature flags/cohort plan rõ;
- store/privacy/moderation requirements phù hợp phase;
- known risks được owner chấp thuận, không nằm trong chat rời rạc.
