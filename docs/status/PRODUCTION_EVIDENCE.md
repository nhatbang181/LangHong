# Production objective evidence ledger

**Canonical for:** mức độ hoàn thành và loại evidence của mục tiêu production; không thay GDD/architecture/ADR/spec.  
**Last audited:** 2026-08-13  
**Rule:** “đã thiết kế”, “đã scaffold” và “đã chạy pass” là ba trạng thái khác nhau.

## 1. Cách đọc trạng thái

| Trạng thái | Nghĩa |
|---|---|
| `PROVEN` | Có evidence trực tiếp đủ đúng phạm vi được nêu |
| `DESIGNED` | Canonical design/options/gate đã có; implementation chưa được suy diễn |
| `SCAFFOLDED` | File/code/tool nền đã có; chưa qua toàn bộ runtime/production gate |
| `PENDING USER-RUN` | Artifact đã sẵn sàng nhưng compile/build/test cần người dùng chủ động chạy |
| `NOT IMPLEMENTED` | Chưa có implementation evidence |
| `BLOCKED EXTERNAL` | Cần module, credential, quyền, budget hoặc quyết định bên ngoài |

Một row chỉ `PROVEN` trong phạm vi ghi ở cột evidence; không dùng một Windows smoke test để chứng minh Android/Linux/production.

## 2. Coverage của mục tiêu gốc

| Yêu cầu | Canonical design/research | Evidence hiện có | Trạng thái | Proof còn thiếu |
|---|---|---|---|---|
| Plan chi tiết hướng tới production hoàn chỉnh | [Production master plan](../product/production-master-plan.md), [phases/marketing](../product/phases-and-marketing.md) | Phase/workstream/exit gate/marketing rollout đã map | `DESIGNED` | Mỗi phase phải tạo artifact và exit evidence thật |
| Kiến trúc client/server/backend tổng thể | [System architecture](../architecture/system-architecture.md), [module boundaries](../architecture/module-boundaries.md), [backend authority](../architecture/backend-authority.md) | ADR-0001/0005/0008 + target deployable boundaries | `DESIGNED` | Linux DGS, PlayFab reward spike, contract/end-to-end evidence |
| Multiplayer mượt, server authoritative | [Networking/server](../architecture/networking-and-server.md), [1v1 spec](../features/combat/realtime-1v1-vertical-slice.md) | Pure simulation shell, V1 contracts, proposed 36-profile plan | `SCAFFOLDED` | Lock plan; FishNet/Fusion adapters; RTT/jitter/loss/reconnect/soak evidence |
| Database/economy an toàn và scale được | [Database design](../architecture/database-and-persistence-design.md), [cost/scale](../architecture/cost-and-scaling.md) | Ledger/idempotency/outbox/backup/DB options documented | `DESIGNED` | Provider selection, schema/migration code, concurrency/recovery tests |
| Clean code, pattern, modular architecture | [AGENTS](../../AGENTS.md), [coding/UI rules](../engineering/coding-and-ui-rules.md), ADR-0001 | 31 asmdefs qua static dependency gate; pure Domain static compile cho Farming/Fishing/LiveOpsProgression/Narrative; code-policy gate cấm Unity/vendor/ambient I/O trong Domain và catch-all Manager/resource lookup | `SCAFFOLDED` | Unity compile/EditMode, Application/integration tests, human review evidence và runtime profiling |
| Folder/repository setup | [Repository structure](../architecture/repository-and-folder-structure.md) | Monorepo roots, Unity project, config/contracts/tools/content-source; GitHub `main`/`origin` đồng bộ ở `d969de7`; baseline push có `1982` Git LFS object/`738 MB`, rollback/scratch bị ignore | `SCAFFOLDED` | Branch protection/CI runner, secret scan và hai worktree; backend folders khi có real consumer |
| Unity 2D production toolchain | [AI art pipeline](../engineering/ai-assisted-2d-art-pipeline.md), [manual guide](../engineering/manual-setup-and-validation-guide.md), [ADR-0007](../adr/ADR-0007-unity-6-5-supported-update-adoption.md) | Canonical `game/LangHong` pin `6000.5.7f1`; package resolve/compile pass, URP lock `17.5.0`, EditMode `6/6`; Android/Windows modules present; 6.3 evidence retained only as legacy; Git baseline đã có | `SCAFFOLDED` | Windows/Android gates; install/build Linux DGS; target-device profile và remaining importer/smoke gates |
| Research công cụ tốt nhất cho AI sprite | [Tool/repo review](../../references/art-ai/ai-sprite-animation-tools-review.md), [tool allowlist](../../config/art/ai-art-tool-allowlist.json) | Official-source comparison + 9-entry executable status register | `PROVEN` cho research ngày 2026-08-08 | Re-review terms/version trước paid use hoặc production batch |
| Character sprite + 2D animation pipeline | [Pipeline](../engineering/ai-assisted-2d-art-pipeline.md), [Phase 0 brief](../../content-source/characters/phase0_villager/brief/character.phase0_villager.v1.brief.json), [Vua Gió kit](../features/combat/vua-gio-character-kit.md) | Rigid-cutout schema v2 và weighted-mesh schema v3 bị loại. Exact master v004 giữ nguyên; action v005 đã generate/QC `Idle 4 + Run 6 + Attack 6`. Vua Gió full-chain v005 đã generate `16` beat, no-mannequin, target continuity và selected-frame containment pass | `SCAFFOLDED` | User review v005; cleanup bridge/fan reel, generate hit/block/whiff + production layers; user-run Unity import/compile/builder/EditMode/gameplay-size review; MCP runtime dependency audit và Android evidence |
| Research repository/open workflow | [Repo section](../../references/art-ai/ai-sprite-animation-tools-review.md#5-reporepository-học-được-gì) | ComfyUI/ControlNet/IP-Adapter/FLUX/SD3.5/AnimateDiff boundaries documented | `PROVEN` cho research | Pin exact repo commit/license only if selected for a spike |
| AI/license/provenance safety | [Asset provenance schema](../../config/schemas/asset-provenance.schema.json), [tool allowlist](../../config/art/ai-art-tool-allowlist.json) | AI lane restrictions, rights status, release disclosure policy, validator; Vua Gió benchmark v004 có candidate record và provenance manifest khóa input/output hash | `SCAFFOLDED` | Schema validation, human owner/work log, terms snapshot, rights/art/technical approvals và release report |
| UI sửa được trong Editor, không runtime-generated | ADR-0004 + [coding/UI rules](../engineering/coding-and-ui-rules.md) | Rule and assembly boundary documented | `DESIGNED` | Design system + authored prefabs + accessibility/device QA |
| CI/CD, security, observability, release/incident | [Production readiness](../architecture/production-readiness-and-delivery.md) | GitHub remote/baseline + static workflow scaffold, schemas/runbook targets | `SCAFFOLDED` | Branch protection/runner, secret scan, signing, telemetry backend, restore/incident drill |
| Social/farm/fishing/card/combat/narrative product systems | GDD + canonical phase plan + [World & Narrative Bible](../product/world-narrative-bible.md) | Product loops/authority/phase documented; NPC quest spine, common-monster PvE và Bài Hóng v1 có accepted specs; Farm/Fishing/Quest/Narrative có bounded pure Domain/content proof source | `SCAFFOLDED` trong bounded proofs; phần còn lại `DESIGNED` | Unity/runtime presentation, PvE/Card Domain, persistence/outbox, telemetry/economy/security/playtest evidence theo phase |
| Google Docs review mirror | [Tab structure](../product/google-doc-tabs-structure.md), [CURRENT](CURRENT.md) | 6-tab migration từng reconciled | `PENDING USER-RUN`/batch sync | Mirror material repo updates sau review, không sync lẻ tốn tool |

## 3. Evidence đã trực tiếp xác nhận

- Static docs validation pass sau các cập nhật hiện tại.
- Static repo validation pass: 31 asmdefs, 156 JSON files, art/network/narrative/code-policy invariants và pure-domain .NET compile.
- Canonical Unity `6000.5.7f1` package resolve/import/compile pass tại `game/LangHong`; builder log return code `0`.
- EditMode canonical ngày 2026-08-09: `6/6` pass; XML tại `artifacts/unity-validation/editmode-results.xml`.
- Narrative foundation có 5 graph prologue machine-readable, Vietnamese dialogue/quest source, graph/fact/session/outcome pure Domain và test source. Đây là static/content scaffold; Unity discovery/EditMode, authored UI/Localization, persistence/idempotency/outbox và table-read/playtest vẫn `PENDING USER-RUN/CI`.
- Rig reuse schema v2 từng pass `4/4` nhưng rigid-cutout bị loại; schema v3 mesh bị loại vì texture vỡ tam giác. Static preview v004 vẫn khóa neutral. Action v005 processor pass cho 16 SkinA frame (`Idle 4/Run 6/Attack 6`), palette transfer tạo 16 SkinB frame giữ alpha; schema v5 Unity evidence vẫn `PENDING USER-RUN` và processor pass không phải art approval.
- Vua Gió combat benchmark v004 có Basic-3 selected raw v002 và Floor Fan Deploy raw v001, mỗi block `8/8` frame pass technical containment với zero edge/clamp, nhưng user review yêu cầu sửa causal continuity: Basic 3 phải nối từ Basic 2 và target reaction phải liên tục. V004 chỉ còn là technical/art-history evidence, không phải production-approved animation.
- Vua Gió v005 full-chain paired candidate đã generate: raw v001 fail containment; raw v002 pass sau shared preserve-scale nhưng frame 8 thiếu attacker; bridge frame 8 được generate từ endpoint 7/9 sau hai whole-sheet edit vẫn mất prop. Selected `16/16` frame pass empty/output-edge validation và preview khoảng `76` simulation tick; art/user approval, bridge/reel cleanup, branches/layers và Unity evidence vẫn pending.
- Windows client build và 5-second headless smoke từng pass.
- Không có evidence Android build sau Android JNI fix.
- Không có Linux DGS, FishNet/Fusion runtime, production-approved/layered character art hoặc backend deployment evidence.

## 4. Thứ tự proof có giá trị cao nhất

1. **User-run platform gate:** Android rebuild; cài/chạy Linux DGS; ghi artifact/log hash.
2. **Art proof:** lock rights/style/mannequin của non-canon brief, chạy một same-brief character pipeline benchmark có người phê duyệt.
3. **Network proof:** lock package/license/device/threshold, triển khai hai adapter và chạy common workload khi người dùng cho phép.
4. **Backend proof:** implement PlayFab `GrantMatchReward` slice nhỏ bằng Azure Functions C#, có idempotency/ETag/receipt/contract/cost test trước khi dựng full economy.
5. **Release proof:** git/CI/LFS/secret/signing/observability/restore gate theo môi trường.

Không bắt đầu full feature Phase 2–5 chỉ để tăng số folder/code trước khi ba proof đầu đi qua gate.

## 5. Điều kiện đóng mục tiêu planning/setup

Không đánh dấu mục tiêu hoàn thành chỉ vì tài liệu dài. Planning/setup goal chỉ đủ evidence khi:

- mọi explicit requirement trong bảng có canonical owner và không conflict;
- foundation files/static invariants pass;
- các gate cần user-run được hướng dẫn, ghi đúng `PENDING USER-RUN`, không bị báo pass giả;
- không còn implementation hiện hữu thiếu feature/module/ADR owner;
- user-visible mirror có trạng thái sync rõ;
- remaining implementation được chia phase, owner, entry/exit proof và không bị mô tả như đã ship.

Việc hoàn thành planning/setup không đồng nghĩa game production đã ship; các row implementation vẫn phải tiến từ `DESIGNED/SCAFFOLDED` sang `PROVEN` theo từng phase.
