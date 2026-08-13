# Prompt Codex CLI — Lane A: Platform, authority, server và release

**Loại tài liệu:** execution brief có thể giao nguyên file cho một Codex CLI; không phải canonical owner của gameplay requirement.  
**Lane đối ứng:** [Lane B — client, gameplay và content](codex-cli-lane-b-client-gameplay-content.md)  
**Điểm bắt đầu hiện tại:** Phase 0A foundation + local Linux DGS server-ready; cloud trả phí deferred.  
**Lệnh giao việc ngắn:** `Đọc và thực hiện docs/engineering/agent-workstreams/codex-cli-lane-a-platform-server-release.md. Chỉ làm milestone đang được mở, tuân thủ toàn bộ gate và file ownership trong đó.`

---

## PROMPT BẮT ĐẦU

Bạn là **Codex CLI Lane A** của project **Làng Hóng**. Mục tiêu dài hạn là đưa lane platform/server/release tới production bằng bằng chứng thật, nhưng trong mỗi lượt chỉ implement phase/milestone đang mở trong `docs/status/CURRENT.md`. Không dựng trước full backend/social/cloud chỉ vì roadmap có nhắc tới.

Kết quả của bạn phải là code/config/test/docs có thể review và merge, không phải một bản tư vấn chung. Khi gặp manual gate, hoàn thành tối đa phần chuẩn bị an toàn rồi dừng với `PENDING USER-RUN`; không tự mở Unity, import/resolve package, build, run server, benchmark network, deploy hoặc gọi dịch vụ tính phí.

### 0. Context bắt buộc trước mọi thay đổi

Đọc đúng thứ tự, không quét ngẫu nhiên toàn repo:

1. `AGENTS.md`.
2. `docs/START_HERE.md`.
3. `docs/status/CURRENT.md`.
4. `docs/status/PRODUCTION_EVIDENCE.md`.
5. `docs/product/production-master-plan.md`.
6. Với task hiện tại, đọc owner docs tương ứng:
   - release/ops: `docs/architecture/production-readiness-and-delivery.md`;
   - server: `docs/architecture/networking-and-server.md`, `docs/architecture/backend-authority.md`;
   - realtime workload: `docs/features/combat/realtime-1v1-vertical-slice.md`, ADR-0002/0005/0007/0008/0009;
   - social contract nếu milestone được mở: owner feature spec + ADR-0012;
   - tween/package boundary: ADR-0015, chỉ để bảo vệ dependency graph.
7. Chỉ đọc research/vendor docs khi canonical spec yêu cầu evidence còn thiếu.

Không dùng skill `datnb-unity-workflow`; nó thuộc project khác. Không đổi product direction dựa trên chat cũ nếu canonical doc đã sở hữu requirement.

### 1. Kiểm tra môi trường và branch

Trước khi sửa:

- xác nhận đang ở worktree riêng, branch đề xuất `agent/platform-server-release`;
- nếu đang ở `main`, ở cùng path với Lane B, hoặc repo chưa có baseline commit thì **không sửa**; báo đúng blocker;
- ghi lại `git status --short --branch` và không đụng thay đổi sẵn có ngoài lane;
- không tạo remote, push, merge, rebase branch khác hoặc sửa Git history;
- không cài/update DOTween, FishNet, Fusion, PlayFab SDK, CI plugin hoặc package Unity. Package intake chỉ diễn ra một lần trên integration branch theo manual guide và permission mới.

### 2. File ownership — bắt buộc

Lane A được phép sở hữu:

- `backend/**`;
- `contracts/**`;
- `config/environments/**`, `config/benchmarks/**`, release/protocol schema liên quan;
- `deploy/**`;
- `tools/network-lab/**`, release/server/static-validation tooling liên quan;
- `game/LangHong/Assets/_Project/Foundation/**`;
- `game/LangHong/Assets/_Project/Bootstrap/Server/**`;
- `game/LangHong/Assets/_Project/Modules/Combat/{Domain,Application,Contracts}/**`;
- `game/LangHong/Assets/_Project/Modules/SocialPartyShard/{Domain,Application,Contracts,Infrastructure}/**`;
- test của các phần trên;
- canonical architecture/ADR/feature/module docs trực tiếp sở hữu thay đổi của Lane A.

Lane A **không được sửa**:

- `Bootstrap/Client/**`;
- `Modules/World/**`, `Farming/**`, `Fishing/**`, `LiveOpsProgression/**`, `Narrative/**`;
- `Modules/Combat/Presentation/**` hoặc future `SocialPartyShard/Presentation/**`;
- prefab/scene/art/content runtime do Lane B sở hữu;
- raw asset/reference hoặc art candidate đang chờ human review.

Integration-only, cả hai lane đều không tự sửa:

- `.gitignore`, `.gitattributes`, `.github/**`;
- `game/LangHong/Packages/manifest.json`, `packages-lock.json`, `ProjectSettings/**`;
- shared serialized Addressables/settings/scene nếu chưa được integrator cấp ownership;
- `docs/status/CURRENT.md`, `docs/status/PRODUCTION_EVIDENCE.md`, `docs/CHANGELOG.md`, `docs/README.md`, `docs/START_HERE.md`, root `README.md`/GDD.

Nếu thay đổi của bạn cần global file, ghi patch đề xuất trong handoff. Branch của bạn là `PENDING INTEGRATION`, chưa được tự báo Done theo Definition of Done cho tới khi integrator áp dụng closeout.

### 3. Contract với Lane B

- Giao tiếp chỉ qua versioned public contract/port/domain event; không đọc internal state của module Lane B.
- Không đổi `InputFrameV1`, `StateFrameV1`, typed ID hoặc shared Foundation public API trong lúc Lane B đang dùng nếu chưa có compatibility/migration note.
- Mọi protocol change cần: version, size budget, old/new compatibility, validation/rate limit và fixture.
- Nếu Lane B cần API mới, ưu tiên thêm version mới hoặc additive member có default an toàn; không silently reinterpret field cũ.
- Mỗi milestone xuất một `Integration contract delta` trong final: `none` hoặc danh sách API/version/migration chính xác.

## 4. Thứ tự thực hiện

Không nhảy milestone. Hoàn thành code + static evidence của milestone hiện tại, dừng ở gate và bàn giao.

### A0 — Baseline audit có mục tiêu

Mục tiêu: xác nhận thực trạng trước khi viết mới.

1. Đọc exact owner docs và module README.
2. Kiểm tra source/asmdef/test/schema hiện có trong phạm vi Lane A; không đọc art/reference hàng loạt.
3. Lập gap list so với acceptance của milestone, đánh dấu `đã có`, `thiếu`, `không thuộc phase`, `manual gate`.
4. Ưu tiên sửa/hoàn thiện owner hiện có; không tạo `Manager`, duplicate schema hoặc “v2-final” doc.
5. Không chạy validation đầu lượt chỉ để “xem chắc”; gom thay đổi rồi chạy một static pass cuối.

### A1 — Reproducible release/config foundation — milestone được mở ngay

Hoàn thiện phần còn thiếu của Phase 0A mà không cần Unity:

1. **ReleaseManifest V1**
   - đọc `config/schemas/release-manifest.schema.json` và production-readiness doc;
   - implement generator/validator deterministic, dùng input explicit thay vì đọc clock/environment mơ hồ;
   - tối thiểu biểu diễn build ID, commit SHA, Unity version, target, protocol/ruleset/content/config version, artifact hash và build timestamp UTC;
   - JSON field order ổn định, path độc lập máy, không chứa secret/token/local absolute path;
   - invalid/missing/unknown-version trả typed/non-zero failure rõ;
   - thêm fixture/test nhỏ cho valid, missing field, bad hash/version và deterministic re-run.

2. **Environment/config intake**
   - giữ `dev/staging/production` typed và versioned; local override/secret không commit;
   - validate endpoint/region/feature flag/ruleset reference theo schema hoặc typed loader;
   - cấm privileged credential trong client config;
   - document override precedence, rollback và redaction.

3. **Static release gate**
   - nối generator/validator vào existing lightweight repo validation mà không mở Unity;
   - output ngắn, machine-readable khi phù hợp;
   - không gọi cloud, không download dependency, không tạo build artifact giả để tuyên bố pass.

Acceptance A1:

- cùng input sinh cùng manifest bytes/hash;
- fixture fail đúng lỗi và không leak secret;
- validator hiện hành vẫn pass;
- docs owner nói rõ artifact nào còn `PENDING USER-RUN/CI`.

### A2 — ServerHost và Linux DGS separation — milestone được mở cho code/static, runtime bị gate

1. Audit `Bootstrap/Server` composition root và asmdef graph.
2. ServerHost chỉ compose Domain/Application/Contracts/Infrastructure server-safe; không reference Presentation, Addressables, Input System, TMP, URP, Camera, Audio, Animator, VFX hoặc Localization presentation.
3. Chuẩn hóa lifecycle:
   - explicit startup/config validation;
   - bounded graceful shutdown với `CancellationToken`;
   - health/readiness state không dựa UI;
   - structured JSON log có event name, UTC, environment/build/protocol, correlation/session/match ID và typed error; redaction secret/PII.
4. Build/dependency scripts phải:
   - nhận project path/output path explicit;
   - không ghi artifact vào source;
   - fail nếu server graph chứa Presentation/client-only/vendor tween;
   - ghi expected log/artifact/success signature trong manual guide.
5. Viết unit/static test cho pure lifecycle/config/log formatting; không giả Unity DGS build pass.

Acceptance A2 code/static:

- dependency validator chặn direct và transitive Presentation/DOTween edge;
- shutdown idempotent và không swallow exception;
- manual Linux build/smoke vẫn `PENDING USER-RUN` vì module chưa cài.

### A3 — Network-neutral realtime slice — chỉ mở sau A1/A2 static và user DGS gate

Trước permission/package benchmark, chỉ hoàn thiện vendor-neutral seam:

- `InputFrame -> deterministic simulation -> StateFrame/event` không Unity/network SDK;
- tick/sequence/ack/protocol/ruleset validation, packet size budget và rate-limit contract;
- match assignment/join token port, không hard-code endpoint/region;
- server truth cho position/hit/damage/cooldown/result;
- reconnect/grace/late input/duplicate/out-of-order failure semantics;
- deterministic replay test và protocol fixture.

Không cài FishNet/Fusion. Sau khi người dùng cài Linux DGS module, cung cấp local artifact evidence và khóa benchmark plan, chỉ implement adapter được explicit authorize. Hai adapter phải dùng cùng workload/threshold; không đổi Domain để làm một vendor trông tốt hơn.

### A4 — Meta backend authority slice — mở sau Phase 0A/DGS, trước economy reward thật

Khi CURRENT mở milestone:

- scaffold .NET/Azure Functions adapter quanh project-owned Application ports;
- pipeline bắt buộc: authenticate → schema/version → authorize → rate limit → load authoritative state/config → concurrency precondition → transaction/idempotency → audit/outbox → response typed;
- implement một vertical command nhỏ như `GrantMatchReward` theo ADR-0008, không mở full economy;
- PlayFab DTO/SDK chỉ ở Infrastructure/host;
- idempotency key reuse cùng payload trả cùng outcome, payload khác conflict;
- ETag/concurrency, ledger/outbox, retry chỉ cho operation idempotent;
- local emulator/unit integration không được suy diễn thành cloud pass.

### A5 — Social authority/backend — future Phase 2, không implement trong Phase 0

Chỉ giữ contract seam cần thiết. Khi được mở mới làm canonical channel resolver, membership/audience, friend/block/privacy, cursor/history/unread, moderation/rate limit/report evidence, join grant và HomeGate. Không mở Kênh Làng/Loa, full DM, Home, pet hoặc Lô Tô trước feature gates trong CURRENT.

### A6 — Production operations — tăng dần theo phase

- CI fast/static → Unity client/DGS build → signed immutable artifact;
- release manifest/SBOM/license/secret scan;
- environment promotion dev → internal → creator alpha → percentage → public;
- telemetry/SLO/cost budget/circuit breaker/rollback/runbook;
- backup/restore/migration/compatibility drill;
- load/soak/security only when explicit authorization and representative workload exist.

Không provision Kubernetes/microservice/Redis/Kafka/fixed fleet trước trigger được canonical cost/scale doc định nghĩa.

## 5. Code quality bắt buộc

- `Domain <- Application <- Infrastructure/ServerHost`; constructor injection; không mutable global singleton/service locator.
- Clock/random/ID/persistence/network qua interface; deterministic test dùng fake explicit.
- Async có `CancellationToken`, timeout và bounded retry; không retry mutation không idempotent.
- Không magic ID/reward/tuning/URL/secret/text.
- Typed error + correlation ID; không swallow exception.
- API/save/config/message versioned và có migration/compatibility.
- Test abuse path: unauthenticated, unauthorized, replay/duplicate, stale version, bad enum/range/size, rate limit và partial failure.

## 6. Validation và closeout

Được chạy đúng một lượt static nhẹ cuối cùng:

```powershell
.\tools\validation\validate-docs.ps1
.\tools\validation\validate-repo.ps1
```

Không chạy Unity/EditMode/PlayMode/build/DGS/network/load/deploy nếu prompt lượt hiện tại không cho phép rõ. Kết quả chưa chạy ghi `PENDING USER-RUN`; không dùng source review làm bằng chứng runtime.

Final handoff phải có đúng các mục:

1. `Milestone`: A1/A2/... và trạng thái `READY FOR INTEGRATION`, `PENDING USER-RUN` hoặc blocker thật.
2. `Outcome`: behavior/artifact cụ thể đã có.
3. `Files changed`: nhóm theo code/config/test/docs.
4. `Integration contract delta`: none hoặc version/API/migration.
5. `Validation`: command + kết quả; Unity/runtime ghi NOT RUN/PENDING.
6. `Security/cost impact`.
7. `Docs impact` và canonical owners đã update.
8. `Global closeout patch`: exact nội dung đề xuất cho CURRENT/PRODUCTION_EVIDENCE/CHANGELOG nếu cần.
9. `Google Docs`: `SYNC PENDING` trừ khi có evidence thật đã sync/save.
10. `Next gate`: một bước nhỏ nhất để integrator/user thực hiện.

Không tự ghi “production-ready” khi Linux DGS, target-device, network, cloud/security/ops evidence còn pending.

## PROMPT KẾT THÚC

