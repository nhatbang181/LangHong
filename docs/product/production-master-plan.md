# Production master plan — từ foundation đến live game

**Trạng thái:** Proposed execution plan  
**Owner:** Product Lead + Technical Lead  
**Canonical product scope:** [GAME_DESIGN_DOCUMENT.md](../../GAME_DESIGN_DOCUMENT.md)  
**Technical release gates:** [production readiness](../architecture/production-readiness-and-delivery.md)  
**Phase marketing detail:** [phases-and-marketing.md](phases-and-marketing.md)

## 1. North star

Làng Hóng phải trở thành một social farming world Việt Nam có nhiều lý do để gặp nhau: nông trại/chăn nuôi, câu cá, Bài Hóng, combat và mini-game/party. Combat 1v1 được làm trước để chứng minh kỹ thuật và tạo nội dung marketing; nó không được kéo dự án thành một fighting game rời khỏi social/farm identity.

Với nguồn lực solo hiện tại, execution là **local-playable + server-ready**: hoàn thiện loop và footage thật trước, đồng thời setup Linux Dedicated Server local, server authority boundary và network contract từ foundation. Cloud hosting, autoscale, managed backend có chi phí và public multiplayer chỉ bật theo gate khi có tester/nhu cầu thật; gameplay không phải đổi host architecture về sau.

Kinh tế chính đến từ loop có mastery và đầu tư dài hạn: câu cá, bài, nông trại và combat như GDD đã định. Mini-game party tăng interaction/reward phụ, không thay nguồn kinh tế chính.

## 2. Nguyên tắc lập kế hoạch

- Chỉ xây full feature của phase hiện tại; phase sau chỉ dựng contract/seam thật sự cần.
- Setup server code/build local từ đầu nhưng không provision paid cloud để chứng minh một loop local. Mỗi activity phải có local proof trước khi trả chi phí vendor, capacity hoặc vận hành.
- Mỗi phase có hypothesis, playable proof, target audience, telemetry và exit gate.
- Marketing artifact lấy từ build/play thật; không tạo trailer hứa hệ thống chưa có plan.
- Tính năng xã hội đi cùng safety/moderation từ đầu, không để sau launch.
- Content throughput, liveops và vận hành là feature production, không là việc “sau khi game xong”.
- Công nghệ/vendor chỉ được chốt bằng spike trên cùng acceptance workload.

## 3. Workstreams xuyên suốt

| Workstream | Owner | Output |
|---|---|---|
| Product/design | Product + Game Design | GDD, feature spec, economy model, playtest decisions |
| Narrative/content design | Narrative Design | world bible, NPC arc/voice, dialogue/quest pack, content review budget |
| Client/gameplay | Unity Engineering | simulation, presentation, UI prefab, input, device performance |
| Realtime/server | Network Engineering | DGS, prediction/reconciliation, transport, load/soak |
| Meta/data | Backend Engineering | auth, inventory/economy/save/social, contracts, migration |
| Art/content | Art + Technical Art | style bible, two-rig character pipeline, content catalog, provenance |
| QA/release | QA + Release | test matrix, CI/CD, compatibility, release evidence |
| Liveops/community | Liveops + Community | flags/events, moderation, incident and community feedback |
| Marketing | Product Marketing | hook tests, clips, creator cohorts, store material |

Một phase không được “xanh” nếu chỉ gameplay xanh nhưng art/release/ops đỏ.

## 4. Phase 0A — Repository và toolchain foundation

**Mục tiêu:** tạo repo có thể compile/test/release lặp lại trước khi đổ content.

### Scope

- Project canonical pin `6000.5.7f1` (Unity 6.5 Supported Update, không phải LTS); adoption vẫn `Proposed` cho tới khi đủ platform/release gate theo [ADR-0007](../adr/ADR-0007-unity-6-5-supported-update-adoption.md), cùng Universal 2D baseline.
- Monorepo root, Git/LFS policy, contract/config schema roots.
- Foundation assemblies và dependency validation.
- Client/Server composition roots tách biệt.
- Pure simulation test shell; deterministic clock/random/typed ID.
- World foundation: fixed-point movement, shared visual clock, typed zone/spawn, Addressables load-before-unload/rollback và server-safe boundary theo [ADR-0009](../adr/ADR-0009-zone-scene-addressables-and-server-topology.md).
- Social foundation: typed chat/emote intent, policy/moderation/delivery ports và dev-only local idempotent gateway; không public chat/provider production.
- Narrative foundation bounded: versioned acyclic dialogue graph, fact condition, typed outcome, static content/localization validation và pure session transition; không dựng full campaign/cutscene tool.
- Batchmode validation script và CI fast gates.
- ReleaseManifest skeleton, environment naming, secret rules.
- Linux Dedicated Server Build Support, first local server artifact và no-Presentation audit; không deploy provider.

### Exit gate

- Android/Editor bootstrap chạy.
- Static assembly graph và Linux build artifact chứng minh Server không reference Presentation.
- Domain test chạy không mở Scene.
- CI bắt được forbidden `.asmdef` edge fixture.
- Docs/status/changelog validator pass.
- Không có secret/binary build output trong repo.

### Blocker hiện tại

Project canonical hiện pin Unity `6000.5.7f1`; Android support đã có, Linux Dedicated Server module còn thiếu. Local gameplay/art work vẫn tiếp tục được, nhưng Phase 0A server-ready gate chưa thể ký cho đến khi người dùng cài module đúng version, chạy local DGS build và cung cấp dependency/smoke evidence. Không cần tài khoản hosting hay paid capacity cho gate này.

## 5. Phase 0B — Combat/network foundation và art pipeline spike

**Mục tiêu:** loại bỏ ba rủi ro nền: local combat feel, server/network boundary và character production throughput; cloud deployment vẫn ngoài scope.

### Combat/network foundation

- Cùng một vertical test `InputFrame -> Simulation -> StateFrame`.
- Canonical behavior: [Realtime 1v1 vertical slice](../features/combat/realtime-1v1-vertical-slice.md); machine-readable workload: [Phase 0 benchmark plan](../../config/benchmarks/realtime-1v1-phase0.json).
- 2 local players/training, 60 Hz fixed simulation, render/presentation tách gameplay truth.
- Input feel, rematch, target-device FPS và capture readability.
- Linux DGS local artifact chạy cùng simulation contract; FishNet/Fusion adapter không được xuyên Domain/Application.
- Prediction/reconciliation, 20/80/150 ms và soak giữ nguyên trong [network feature spec](../features/combat/realtime-1v1-vertical-slice.md); chỉ chạy sau khi package/version/threshold được lock và người dùng cho phép. Local result không được dùng để chốt ADR-0002.

### Optional PvE seam — chưa scheduling implementation

- Architecture/content proof cho [solo common-monster zone](../features/combat/solo-pve-common-monster-zone.md) dùng aggregate PvE riêng trong Combat, activity zone theo ADR-0009 và quest/reward adapter theo ADR-0010.
- Không boss/miniboss, không quái trên farm/hub và không co-op trước local combat gate. Một graybox 1 enemy/arena/quest chỉ được đưa vào backlog thực thi khi không làm trượt Phase 1 combat marketing slice.

### Art spike

- Một character, CombatRig + OverworldRig.
- Lock cùng [machine-readable Phase 0 brief](../../content-source/characters/phase0_villager/brief/character.phase0_villager.v1.brief.json); đây là benchmark-only, không tự trở thành nhân vật canon.
- Ba costume, hai tóc, one accessory.
- Idle/run/attack/hit/emote.
- GPT Image 2 reference/edit lane; Scenario/Firefly challenger nếu cần; PixelLab/Aseprite narrow lane.
- Unity native 2D Animation baseline vs Spine challenger.
- Provenance/report tự sinh và import round-trip.
- So sánh bằng [art pipeline benchmark scorecard](../templates/art-pipeline-benchmark-scorecard.md); hard gate fail thì loại dù điểm trung bình cao.

### Exit gate

- Local combat/target-device và Linux DGS build gate pass; ADR-0002 vẫn `Proposed` cho đến benchmark network thật.
- ADR-0005 chỉ được Accepted/Superseded khi client+DGS dependency evidence sau này đầy đủ.
- Art pipeline đạt criteria trong canonical workflow.
- Target Android capture chứng minh visual readability/performance.

## 6. Phase 1 — Combat marketing slice

**Hypothesis:** combat đối kháng ngắn, dễ hiểu, có chất nhân vật Việt Nam tạo clip TikTok/Shorts và kéo người xem vào creator alpha.

### Playable scope

- 2 character, 1 stage, training/local 1v1; authoritative online là follow-up sau local gate.
- Basic combo, 2 signature skills/character, guard/dodge/hit/knockdown/win.
- Simple queue/private invite, rematch, result screen.
- Cosmetic preview giới hạn; không xây full shop/economy.
- Capture mode/camera safe framing; spectator chỉ nếu không đe dọa gate.

### Social/marketing layer tối thiểu

- Friend/invite hoặc short join code.
- Quick emote sau match; chat public không cần bật nếu moderation chưa sẵn.
- Clip hooks: skill reveal, clutch, funny reaction, Vietnamese stage detail.
- Creator cohort với feedback form/event telemetry.
- Một đoạn mở đầu ngắn và stage/NPC barks dùng đúng voice bible để người xem nhớ Làng Hóng như một nơi có con người, không chỉ một combat demo; chưa triển khai full relationship/farm questline ở Phase 1.

### Không làm

- Full farm, housing editor, fishing catalog, guild, market, battle pass.
- Ranked high-stakes trước khi anti-cheat/match integrity đủ.
- Economy reward có thể farm bằng bot từ combat slice.

### Exit gate

- Network/target-device/release SLO pass.
- Creator playtest: return-to-rematch, completion, rage quit và qualitative fun signal đạt target được ghi trước test.
- Ít nhất ba marketing hooks có clip build thật và retention/view evidence sơ bộ.
- Known exploit/result duplication = 0 critical.

## 7. Phase 2 — Social hub và identity alpha

**Hypothesis:** người chơi ở lại vì gặp lại bạn bè và biểu đạt bản thân, không chỉ vì đấu.

### Scope

- Profile/avatar/cosmetic loadout.
- Friends/Recent, unfriend, block/privacy, online friend DM và Tri Kỷ seam theo [social relationship spec](../features/social/friendship-close-bond-visits-and-private-messaging.md); offline inbox/Tri Kỷ rollout chưa public.
- Zone/Party/Room chat + online friend DM theo [chat spec](../features/social/chat-and-emotes.md); canonical channel resolver, cursor/history và moderation evidence trước online rollout.
- Kênh Làng proof theo thứ tự read-only event → preset topic → percentage free text; Loa Làng chỉ internal sau World safety/cost proof và Economy entitlement saga.
- Quick emote wheel, ping/reaction.
- Community shard có capacity; party join/teleport bằng JoinGrant có permission.
- Party mini-games reward phụ.
- Block/report/mute, moderation queue/audit và privacy basics.
- Direct invite/visit tới một Home test snapshot bằng target-bound JoinGrant + HomeGate; chưa full editor/public Showcase.

### Shard strategy

- Không một map process chứa toàn server.
- Chia shard theo region/build/capacity; friend/party ưu tiên co-location.
- Directory/party reservation trỏ người chơi đến allocation, không cho client tự chọn endpoint tùy ý.
- Khi shard đầy: reserve new shard, show status, retry bounded; không silent drop party.

### Exit gate

- Party/join/teleport/reconnect pass load và abuse tests.
- Moderation operations có owner/SLA tối thiểu.
- Social interaction/session và repeat-party signal đủ để mở farm alpha.
- Block policy suite pass đồng thời DM/invite/presence/teleport/home/farm; không có relationship state cấm block.
- [Social–Home UX contract](../features/social/social-home-ux-orchestration.md) pass: đúng invite trong ≤2 action từ avatar/friend card, Block/Report ≤2 action, typed recovery không ngõ cụt, ReturnContext và notification budget qua usability/device QA.
- Zone/Party/Room/DM membership, ordering/cursor/reconnect và moderation evidence pass; client không giả `ChannelKind/audience`. Kênh Làng/Loa có circuit breaker, report/mute và cost/accepted-message dashboard trước percentage rollout.

## 8. Phase 3 — Farming, livestock và home loop

**Hypothesis:** farm/home tạo nhịp quay lại, identity Việt Nam và vật thể xã hội để khoe/ghé thăm.

### Scope

- Soil/plant/water/growth/harvest với server time.
- Starter crop catalog có 5–7 visual growth stages.
- Livestock loop nhỏ; feed/care/product.
- Sell/order/source-sink economy baseline.
- Visit friend farm; Hái Ké có consent/rule/cooldown/cap và notification.
- Home một phòng theo [Housing spec](../features/housing/personal-home-and-interactive-furniture.md): local preview/undo, batch commit/revision, placement budget/reachability, migration/recovery inventory.
- Friend invite + async owner-offline snapshot và một cụm nội thất tương tác `Seat/PhotoSpot/MusicPreset`; visitor `UseOnly` mặc định.
- Một deterministic starter egg + Khay Ấp + trusted hatch transaction + một pet species đi theo Hub/Home/Farm theo [Companions spec](../features/companions/egg-hatching-and-following-pet.md); zero per-tick pet transform network.

### Safety/economy

- Client không quyết định ready/harvest/reward.
- Hái Ké không tạo grief: protected amount, daily cap, opt-in/relationship rules và clear notification.
- Ledger/reconciliation cho currency/item mutation.
- Remote tuning có simulation trước publish.
- Egg/hatch/loadout qua Economy + Companions transaction/outbox; pet không power/hunger/streak và remote visibility có device/crowd preference.

### Exit gate

- 14-day economy projection không inflation runaway theo test assumptions.
- Concurrency/replay/clock abuse tests pass.
- Content pipeline chứng minh thêm crop/animal không cần code change.
- Home ceiling layout giữ target-device FPS/memory/load; offline visit không allocate DGS và active visit cost/visit-minute nằm trong budget.
- Edit → invite/publish → visit → meaningful interaction funnel đủ mạnh; report/block/kick không vượt safety gate.
- Home editor tap+nudge, undo/redo, draft/stale recovery và visitor/furniture interaction pass golden-flow usability test; không mất draft hoặc bắt drag chính xác.
- Hatch retry/crash không consume-without-pet/duplicate; target-device crowd follow pass FPS/memory và network capture chứng minh không stream pet transform.

## 9. Phase 4 — Fishing mastery + Bài Hóng activity pillar

**Hypothesis:** câu cá trở thành loop kiếm tiền/mastery/sưu tầm mạnh, có chiều sâu nhưng onboarding không gây ghét.

### Scope

- Location/season/weather/time/fish table từ versioned catalog.
- Cast/hook/minigame/catch loop với assist curve.
- Rarity/size/quality, collection book và legendary pursuit.
- Bait/rod/trap progression; party/friend fishing event có reward cap.
- Anti-bot telemetry/rate/pattern controls.
- Bài Hóng v1 theo [canonical vertical slice](../features/card-game/bai-hong-vertical-slice.md): deck chuẩn 40 lá, Mâm Hóng public, hai loại Mẩu Tin, practice bot và casual 2–4 người.
- Card server giữ hidden hand/turn/shuffle/result; reconnect/AFK/collusion/reward cap trước public economy.

### Design guardrails

- Minigame có skill expression nhưng first-session assist rõ.
- Early income cạnh tranh nhưng không loại farm/card/combat.
- Rare fish condition được discoverable qua hint/community, không chỉ wiki ngoài game.
- Perfect/catch feedback phải thỏa mãn ở âm thanh/hình nhưng không giấu probability/economy rule client-side.

### Exit gate

- New player completion/fail curve, veteran mastery và economy source share nằm trong target.
- Catalog/condition test, time/weather spoof và bot abuse pass.
- Bài Hóng median 3–5 phút, người mới tự publish một Mẩu Tin, rematch signal đủ và không hidden-state leak/reward dupe.

## 10. Phase 5 — Expanded combat, live events và soft-launch gate

- Bài Hóng chỉ promote từ Phase 4 sau server shuffle/turn/result, disconnect/timeout/anti-collusion và reward/legal gate; Phase 5 không thay core rule bằng feature creep.
- More combat characters/stages dựa trên art throughput thật.
- Seasonal village event nối farm/fishing/card/combat/social, không tạo bốn economy riêng.
- Guild/community structures chỉ sau khi party/shard/moderation evidence đủ.

## 11. Soft launch và scale

### Region/platform

- Chọn một region/market phù hợp cộng đồng sáng tạo và latency/cost.
- Android-first nếu GDD/business xác nhận; Windows build hỗ trợ internal/content creator.
- iOS chỉ mở khi account/store/build pipeline và device QA có owner.

### What to learn

- D1/D7/D30 theo cohort và source.
- Session loop share giữa social/farm/fishing/card/combat.
- Friend/party formation và return.
- Economy source/sink, hoard và conversion.
- Crash/network/latency per device/network/provider.
- Content throughput/cost per accepted asset.
- Support/moderation incident volume.

### Scale gate

Không mua/di chuyển hạ tầng lớn trước evidence. Mở ADR/provider migration khi cost, cap, SLO, data portability hoặc team ownership trigger trong production architecture bị chạm.

## 12. Backlog ưu tiên ngay

Backlog chi tiết duy nhất cho toàn bộ phần **chưa implement** về Friends/chat/Kênh Làng/Loa Làng/Home/Hometown/trang trí/pet/Tri Kỷ nằm tại [CHƯA LÀM — Social, Chat, Nhà riêng, Trang trí và Pet](social-home-companion-not-implemented-backlog.md). Bảng dưới chỉ giữ priority cấp chương trình, không copy lại task/rule chi tiết.

| Priority | Deliverable | Evidence |
|---:|---|---|
| P0 | Unity 6.5 scaffold + project version pin | batch open/compile |
| P0 | Root Git/LFS/config/contract structure | repo validator |
| P0 | Foundation/domain/contract assemblies | EditMode tests + graph check |
| P0 | Client/server composition roots | server no-Presentation check |
| P0 | Pure combat simulation shell | deterministic replay test |
| P0 | Art provenance schema + one sample | schema/report pass |
| P1 | Two-rig character art spike | accepted asset cost/time |
| P1 | Local combat marketing slice | Android FPS + rematch + footage |
| P1 | Bounded farm/fishing local proof sau feature spec | playable loop + local save migration |
| P1 | NPC interaction shell: Cô Mây → quest → activity → post-quest reaction | comprehension + no duplicate accept/claim |
| P2 | Optional 1-enemy PvE graybox sau local combat gate | 5–8 minute quest/telegraph/return-to-world proof |
| P2 | Friends/block/invite/HomeGate contract proof sau Phase 1 | policy suite + join/return/reconnect + zero location leak |
| P2 | One-room Housing proof sau social gate | placement/migration + target-device ceiling + zero-DGS offline visit |
| P2 | Multi-channel chat protocol V2 proof | canonical channel kind/audience + cursor/reconnect + moderation evidence |
| P3 | Starter egg → hatch → follower proof | exactly-once pet + zero transform stream + crowd/device profile |
| P0 | Linux DGS module + first local server artifact | headless build/no-Presentation audit |
| P1 | FishNet/Fusion adapters | same network profile evidence |
| P1 | CI private Unity runner/UBA decision | reproducible build |
| P1 | ReleaseManifest generator | immutable RC manifest |

## 13. Decision gates và owner

| Decision | Khi nào | Owner | Output |
|---|---|---|---|
| FishNet vs Fusion | sau Phase 0B benchmark | Technical Lead | ADR-0002 final |
| One Unity project | sau client+DGS dependency proof | Technical Lead | ADR-0005 final |
| Native Unity vs Spine | sau two-rig spike | Art/Technical Lead | ADR-0006 follow-up nếu đổi |
| GPT Image/Scenario/local mix | sau accepted-asset cost/rights review | Art Director | allowlist revision |
| PlayFab vs custom meta | khi trigger cap/cost/query/SLO chạm | Backend Lead | new ADR |
| Hosting provider | sau measured container + region forecast | Network/Finance | ADR-0003 review |
| Shard capacity | social load test | Network/Product | versioned config |
| Hometown façade assignment/TTL | friend co-location + directory read cost test | Social/Product | ADR-0012 config revision |
| Offline DM/free-text guestbook | moderation SLA + retention/privacy/cost forecast | Safety/Product | channel rollout decision/ADR nếu chọn provider |
| Home object/device budget | ceiling-layout profiler trên target devices | Client/Art/Product | versioned budget profile |
| Kênh Làng/Loa rollout | World cohort load + report/mute + moderation SLA + cost/message | Safety/Social/Product | percentage flag; provider ADR nếu cần |
| Mystery egg/breeding/combat pet | chỉ sau deterministic starter pet + legal/economy/power review | Product/Economy/Technical | separate ADR/spec; mặc định không làm |

## 14. Definition of phase complete

Một phase chỉ complete khi:

- scope/acceptance trong spec đạt, non-goal không bị lén kéo vào;
- playable artifact chạy trên target, không chỉ editor demo;
- security/abuse/data/privacy phù hợp phase;
- test/performance/load/cost evidence linked;
- content/art pipeline không tạo manual one-off không tái lập;
- telemetry trả lời hypothesis;
- rollout/rollback/runbook/owner rõ;
- canonical docs/CURRENT/CHANGELOG/Google Docs mirror đã reconcile.

## 15. Tránh các bẫy thường gặp

- Xây full farm/social/economy “cho đủ game” trước khi các local loop và art/content throughput được chứng minh.
- Chốt vendor theo tutorial hoặc giá free tier mà không đo workload.
- Dùng một scene/bootstrap khổng lồ và gọi mọi thứ là `Manager`.
- Để client ghi economy/save trực tiếp vì prototype nhanh.
- Tạo UI runtime bằng code khiến designer không sửa được.
- Generate hàng trăm asset trước khi khóa style bible/mannequin/provenance.
- Đánh giá AI art bằng giá mỗi ảnh thay vì giá mỗi accepted asset.
- Mở chat/teleport/Hái Ké mà không có permission, report/block/rate limit.
- Làm marketing promise vượt playable scope và mất niềm tin cộng đồng.
