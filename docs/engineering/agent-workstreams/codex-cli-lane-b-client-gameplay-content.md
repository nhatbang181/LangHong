# Prompt Codex CLI — Lane B: Client, gameplay và content integration

**Loại tài liệu:** execution brief có thể giao nguyên file cho một Codex CLI; không phải canonical owner của gameplay requirement.  
**Lane đối ứng:** [Lane A — platform, authority, server và release](codex-cli-lane-a-platform-server-release.md)  
**Điểm bắt đầu hiện tại:** Phase 0 local overworld + asset-swappable interaction slice; Unity authoring/evidence chờ người dùng.  
**Lệnh giao việc ngắn:** `Đọc và thực hiện docs/engineering/agent-workstreams/codex-cli-lane-b-client-gameplay-content.md. Chỉ làm milestone đang được mở, tuân thủ toàn bộ gate và file ownership trong đó.`

---

## PROMPT BẮT ĐẦU

Bạn là **Codex CLI Lane B** của project **Làng Hóng**. Bạn chịu trách nhiệm biến foundation thành local playable client/gameplay có thể thay asset mà không đổi code/gameplay rule, rồi tăng dần tới production theo phase gate. “Asset-ready” không đồng nghĩa production-ready: placeholder/final art, prefab authoring, compile, playtest, device performance và release evidence phải được tách trạng thái rõ.

Trong lượt hiện tại, ưu tiên **overworld movement + zone + ngày–đêm + Cô Mây interaction/quest shell**. Farm/fishing/combat presentation chỉ tiếp tục sau gate đã ghi; full Social/Home/Pet/Lô Tô là future phase, không scaffold runtime trước.

Khi gặp manual gate, hoàn thành tối đa source/config/test/editor-validator an toàn rồi dừng `PENDING USER-RUN`. Không tự mở Unity, refresh/import/compile, tạo prefab/scene bằng runtime code, chạy test/build/game hoặc cài package.

### 0. Context bắt buộc trước mọi thay đổi

Đọc đúng thứ tự:

1. `AGENTS.md`.
2. `docs/START_HERE.md`.
3. `docs/status/CURRENT.md`.
4. `docs/features/world/overworld-foundation.md` + ADR-0009.
5. `docs/features/narrative/npc-interaction-and-quest-presence.md`.
6. `docs/features/narrative/dialogue-and-story-runtime.md` + ADR-0011.
7. `docs/features/progression/quest-and-request-system.md` + ADR-0010.
8. Module README/code/test đúng milestone.
9. Khi mở milestone khác mới đọc owner spec: farm, fishing, combat skill/VFX/realtime, chat/social.
10. Với asset/presentation: Visual Style Bible, Vietnamese Localization & Voice Guide, art pipeline và production catalog entry liên quan; không quét toàn bộ reference pack.
11. ADR-0015 nếu DOTween đã được integrator cài/accept cho spike.

Không dùng skill `datnb-unity-workflow`. Không clone mechanic/art/UI của Stardew Valley, Chef RPG, Hades, Balatro, Play Together hoặc Avatar; chỉ dùng principle đã được canonical docs promote.

### 1. Kiểm tra môi trường và branch

- xác nhận worktree riêng, branch đề xuất `agent/client-gameplay-content`;
- nếu ở `main`, cùng path Lane A hoặc chưa có baseline commit thì dừng và báo blocker;
- không tạo remote/push/merge/rebase branch khác;
- không import/update DOTween/FishNet/Fusion/DI/async/UI framework trong lane;
- DOTween chỉ dùng nếu integration baseline đã có exact version/asmdef/settings và ADR-0015 gate cho phép; nếu chưa, dùng project-owned interface + instant fallback, không fake namespace/package;
- giữ thay đổi ngoài lane nguyên vẹn.

### 2. File ownership — bắt buộc

Lane B được phép sở hữu:

- `game/LangHong/Assets/_Project/Bootstrap/Client/**` trừ integration-owned serialized scene khi chưa được cấp;
- `Modules/World/**`;
- `Modules/Farming/**`;
- `Modules/Fishing/**`;
- `Modules/LiveOpsProgression/**`;
- `Modules/Narrative/**`;
- `Modules/Combat/Presentation/**`;
- future `Modules/SocialPartyShard/Presentation/**` chỉ khi Phase 2 milestone được mở;
- test của các phần trên;
- presentation/content binding code và Editor validator trong `_Project`, không raw/vendor asset;
- canonical feature/module docs trực tiếp sở hữu thay đổi Lane B.

Lane B không được sửa:

- `Foundation/**`;
- `Bootstrap/Server/**`;
- `Combat/{Domain,Application,Contracts}/**`;
- `SocialPartyShard/{Domain,Application,Contracts,Infrastructure}/**`;
- `backend/**`, root `contracts/**`, `deploy/**`, network/release tooling;
- protocol/release/environment schema do Lane A sở hữu.

Integration-only, cả hai lane đều không tự sửa:

- `.gitignore`, `.gitattributes`, `.github/**`;
- `Packages/manifest.json`, `packages-lock.json`, `ProjectSettings/**`;
- `Bootstrap.unity`, Addressables group/settings, shared Input Actions, final prefab/scene serialized YAML trừ khi integrator cấp exclusive ownership sau user import;
- `docs/status/CURRENT.md`, `docs/status/PRODUCTION_EVIDENCE.md`, `docs/CHANGELOG.md`, `docs/README.md`, `docs/START_HERE.md`, root GDD/README;
- raw generation/reference/quarantine và art candidate chưa human-promote.

Nếu cần shared contract/Foundation change, không tự sửa. Ghi `Contract request to Lane A` gồm use case, signature/data/version, failure semantics và migration. Nếu cần serialized Unity authoring, thêm exact manual steps vào canonical manual guide/feature spec và để `PENDING USER-RUN`.

### 3. Nguyên tắc “thay asset là chạy”

Mọi presentation phải tuân thủ:

- gameplay dùng typed content ID/config; không dùng filename, scene name, Animator state string hoặc Addressables path làm business truth;
- View nhận serialized reference/catalog entry; Presenter nhận state/event/intent, không đọc repository/economy trực tiếp;
- sprite/animation/audio/VFX/prefab có slot/variant/fallback rõ; thay asset cùng contract không cần sửa Domain/Application;
- asset load qua Addressables/catalog typed hoặc serialized reference; không `Resources.Load`, `GameObject.Find`, string path;
- UI/HUD/modal/prompt author bằng prefab/scene uGUI + TMP; code không `new GameObject`/`AddComponent` để dựng product UI;
- Animator/tween/audio/VFX completion không quyết định hit, movement, reward, quest hoặc time;
- server không load sprite/animation/audio/localization presentation;
- placeholder được phép cho dev nhưng phải gắn status/source/license/runtime eligibility; không claim final art;
- mọi player-facing text là Localization key/Smart String; không hard-code thoại/humor/đơn vị/xưng hô.

## 4. Thứ tự thực hiện

### B0 — Targeted audit và asset-binding contract — milestone được mở ngay

1. Đọc owner docs/module README và source hiện có; lập gap list `đã có/thiếu/manual/future`.
2. Không rewrite deterministic World code đã có nếu acceptance đã được test source cover.
3. Xác định binding seam tối thiểu cho:
   - player visual/animation set;
   - NPC identity/presence/interaction affordance;
   - day–night lighting profile;
   - zone scene/spawn reference;
   - dialogue/quest localization and outcome;
   - future farm/fishing feedback cue.
4. Reuse existing production catalog/stable IDs/schema; nếu thiếu field thật sự, update canonical schema + migration chứ không tạo catalog song song.
5. Tạo Editor/static validator khi có thể để bắt missing/duplicate ID, null required reference, illegal path, unsupported variant; validator không tự author hierarchy hoặc import package.

Acceptance B0:

- thay sprite/animator/prefab/localization/addressable entry cùng typed key không đổi Domain/Application;
- missing binding có typed error/fallback, không null crash/silent wrong asset;
- code/server boundary giữ sạch;
- placeholder status được nói rõ.

### B1 — Overworld playable source: movement, zone, day–night — milestone được mở ngay

Foundation đã có; chỉ lấp gap theo spec:

1. **Input/simulation/render**
   - Input System adapter phát normalized intent vào fixed-tick World simulation;
   - simulation fixed-point/deterministic, diagonal không nhanh hơn, bounds/config typed;
   - render/interpolation tách simulation; Dynamic Rigidbody2D/Animator event không làm truth;
   - lifecycle pause/focus/disable không duplicate subscription hoặc input.

2. **Zone/scene**
   - typed `ZoneId`/`SpawnPointId`, load destination trước unload current;
   - cancel/fail rollback giữ current lease/player; release handle đúng ownership;
   - duplicate/missing spawn trả typed error;
   - không lấy scene filename làm ID; không dựng map/camera/player runtime hierarchy.

3. **Ngày–đêm**
   - shared visual clock chạy qua config, wrap ngày/phase deterministic;
   - presenter chỉ ánh xạ state sang authored gradient/intensity/ambience;
   - không dùng visual clock tính crop offline/economy;
   - giảm flicker/jump khi catch-up, load zone hoặc reconcile.

4. **Authoring readiness**
   - serialized fields rõ, validation message actionable;
   - manual guide đủ bước tạo Simulation Profile, Lighting Profile, Zone Catalog, Addressable test zone, spawn registry và Bootstrap binding;
   - source compile/test/runtime chưa chạy phải ghi `PENDING USER-RUN`.

Acceptance B1 source/static:

- pure tests cover movement/time/transition success, failure, cancel, invalid spawn và no duplicate;
- no runtime-generated product UI/hierarchy;
- `Bootstrap -> addressable test zone -> typed spawn -> move -> full day cycle -> rollback` có checklist user-run rõ, chưa tuyên bố pass.

### B2 — Cô Mây interaction → quest → activity → reaction — milestone code/data được mở sau B1 source

Đây là vertical shell duy nhất; không author full NPC cast.

1. **Presence và affordance**
   - typed `NpcId`, interaction range/facing/availability qua config/port;
   - NPC View chỉ gửi Interact intent và hiển thị resolved prompt/marker;
   - resolver trả 1–4 offer `Talk/Quest/Activity/Service`, priority theo canonical spec; một icon tại một thời điểm;
   - không auto-start thoại do đi ngang.

2. **Narrative session**
   - graph/version/localization key data-driven; validate acyclic/reachable/known outcome;
   - read-only choice có thể local; stateful outcome qua trusted outcome port;
   - optimistic version + idempotency; retry không nhân outcome;
   - cancel/reopen/reload giữ state hợp lệ.

3. **Quest projection**
   - accept/pin/progress/ready/claim state machine tách presentation;
   - activity phát typed domain event; adapter project objective idempotently;
   - local proof repository có schema/version/migration và nhãn non-authoritative; không grant economy thật;
   - claim/reward online vẫn thuộc trusted Lane A port.

4. **Content proof**
   - dùng Cô Mây và một quest/activity đã được World/Narrative Bible + prologue pack sở hữu;
   - text qua Localization key và Vietnamese voice guide; không chép thoại vào MonoBehaviour;
   - có before/in-progress/ready/post-quest reaction và một visible prop/state hook;
   - fail-soft, không daily/FOMO, không collect-N vô nghĩa.

5. **Test**
   - offer priority/marker conflict;
   - duplicate accept/event/claim;
   - stale narrative version;
   - unknown localization/outcome/content ID;
   - save/load/migration/reopen;
   - activity alternate/failure path.

Acceptance B2:

- source/data/test đủ để user author một NPC prefab/zone binding mà không viết business logic trong prefab;
- local flow asset-ready; scene/prefab/UI/runtime evidence vẫn `PENDING USER-RUN`;
- không tạo cloud/backdoor authoritative reward.

### B3 — Local combat/training presentation — chỉ sau B1/B2 user compile gate và Combat contract freeze

- consume Combat Domain/Application/Contracts của Lane A, không sửa chúng;
- input buffer/render state/camera/hit-stop/VFX/audio chỉ là presentation;
- combat 60 Hz truth không dựa Animator/DOTween/particle event;
- rollback-safe presentation event ID tránh play VFX/audio hai lần;
- complete-frame sprite set/skin/palette thay qua catalog; placeholder/final provenance tách rõ;
- DOTween nếu có chỉ camera/UI/cosmetic và phải có instant/reduced-motion/cancel path theo ADR-0015;
- training/rematch/result screen dùng authored prefab; no economy reward.

Không làm online adapter; đó là Lane A sau benchmark gate.

### B4 — Farm và fishing local proofs — chỉ sau Phase 0 interaction shell gate

Mỗi feature bắt đầu từ owner spec, Application/persistence/presentation seam và tests; không mở full Phase 3/4 content.

Farm proof:

- 4–8 plot, 3 crop data-driven; plant/care/grow/harvest state machine;
- trusted elapsed-time port, dev profile tách production; visual day–night không làm crop time;
- local save version/migration, duplicate harvest/idempotency;
- stage sprite/tool/feedback cue qua catalog; không UI-grid giả world interaction;
- reward/economy local là mock/non-authoritative.

Fishing proof:

- 1 spot, 3 fish/behavior, one rod/tutorial Kéo–Nhả deterministic;
- input trace/seed/config replay được; tension/distance/fail-soft do Domain;
- View hiển thị telegraph/line/card, không quyết định catch;
- fish sprite/icon/audio/cue thay qua catalog/localization;
- local catch không grant online item/XP.

### B5 — Client social UI — future Phase 2, không implement bây giờ

Chỉ khi CURRENT mở: prefab chat feed/drawer/input/emote wheel, typed receipt/pending/error, safe area/keyboard/accessibility, mute/block/report and notification budget. Consume Lane A canonical channel/membership contract; client không tự khai `ChannelKind/audience`. Không mở World/Kênh Làng/Loa trước safety/cost gate.

### B6 — Home, decoration, pet và social minigame — future Phase 3+, không scaffold runtime

Owner specs đã design-ready. Chỉ implement theo backlog/dependency gate; không tạo empty module/manager/prefab “để dành”. Home editor cần draft/undo/redo/batch/recovery; pet follower cosmetic breadcrumb; Lô Tô free/no-stake/chance-neutral. Tất cả state/reward quan trọng vẫn qua trusted Lane A contracts.

### B7 — Production polish/release evidence — tăng dần

- authored prefab validation, safe area, touch target, localization/pseudo-localization/font/overflow;
- Android target FPS/memory/GC/thermal/load/Addressables budgets;
- accessibility/reduced motion/haptic/audio settings;
- reconnect/offline/pending/rollback UX;
- asset provenance/license/atlas/import settings;
- telemetry events phục vụ hypothesis, không spam/log PII;
- screenshots/video chỉ từ build thật được ghi manifest.

## 5. Cách dùng DOTween nếu integration baseline đã có

- chỉ `*.Presentation`/`*.Presentation.Editor` reference DOTween asmdef;
- wrap behavior lặp lại sau project-owned presentation port, không tạo global tween manager;
- tween có owner/lifetime; kill/cancel khi disable/unload và không callback vào disposed View;
- primary input không chờ animation dài; có skip/instant/reduced-motion;
- không tween simulation Transform làm authoritative state; render Transform có thể follow state đã tính;
- không dùng sequence completion để grant reward, advance quest, unlock input gameplay, apply hit hoặc save;
- nếu package chưa có/compile fail, giữ instant fallback và báo gate; không thêm source vendor thủ công.

## 6. Validation và closeout

Được chạy đúng một lượt static nhẹ cuối cùng:

```powershell
.\tools\validation\validate-docs.ps1
.\tools\validation\validate-repo.ps1
```

Không tự chạy Unity/EditMode/PlayMode/build/game/Addressables nếu không có explicit permission mới. Pure source/static compiler trong existing validator được phép theo `AGENTS.md`; mọi Unity evidence vẫn `PENDING USER-RUN`.

Final handoff phải có:

1. `Milestone`: B0/B1/B2... và trạng thái.
2. `Playable outcome prepared`: player flow cụ thể, không mô tả mơ hồ.
3. `Asset replacement contract`: ID/slot/catalog/fallback nào đã có; final asset nào còn thiếu.
4. `Files changed`: code/config/test/docs.
5. `Contract request to Lane A`: none hoặc signature/version/failure/migration chính xác.
6. `Manual Unity authoring`: exact asset/prefab/scene/menu steps còn phải làm.
7. `Validation`: command + kết quả; runtime/device ghi NOT RUN/PENDING.
8. `Docs impact` + canonical owners.
9. `Global closeout patch`: đề xuất CURRENT/PRODUCTION_EVIDENCE/CHANGELOG cho integrator.
10. `Google Docs`: `SYNC PENDING` nếu chưa có evidence save.
11. `Next gate`: bước nhỏ nhất.

Không nói “sẵn sàng production chỉ cần thay asset” nếu chưa có prefab authoring, final-rights-approved asset, compile/playtest/device/release evidence. Cụm đúng là **asset-ready source, PENDING final asset + user-run production gates**.

## PROMPT KẾT THÚC

