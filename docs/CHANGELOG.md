# Documentation and Architecture Changelog

## 2026-08-13 — GitHub production baseline và image/reference Git LFS

- Nối workspace với `nhatbang181/LangHong` bằng merge không force-push; `main` local/remote cùng ở `d969de7` sau baseline và remote-history merge.
- Giữ canonical Unity source `game/LangHong`; ignore rollback `game/LangHong.Unity*`, `tmp` và generated folders trước commit.
- Mở rộng Git LFS cho PNG/JPG/GIF/WebP/TGA/BMP cùng các binary rule sẵn có; push thành công `1982` object/`738 MB` để Git history thường không chứa khoảng 700 MB image/reference blob.
- Chưa import DOTween hoặc tạo hai worktree; Unity/runtime/build evidence không đổi, Google Docs `SYNC PENDING`.

## 2026-08-13 — Hai Codex CLI workstream và DOTween presentation boundary

- Thêm hai execution prompt tách file/module ownership: Lane A platform/server/release và Lane B client/gameplay/content; global/package/serialized files được giữ cho integration để tránh hai CLI giẫm nhau.
- Thêm manual Git baseline → optional one-time DOTween intake → hai worktree; local root Git đã init nhưng không có commit/remote/push và rollback/scratch được ignore.
- Thêm Proposed ADR-0015 cùng static code/asmdef guard: DOTween chỉ được reference từ Presentation, có fallback/cancellation và không làm gameplay/server timing truth.
- Không import DOTween, không mở Unity, không chạy compile/test/build/runtime; toàn bộ Git/vendor/worktree/Unity evidence còn `PENDING USER-RUN`, Google Docs `SYNC PENDING`.

## 2026-08-13 — Lô Tô Hội Làng an toàn thay cho lô đề/xổ số

- Thêm [Lô Tô Hội Làng spec](features/social-activities/lo-to-hoi-lang.md): trò gọi số hội làng miễn phí, MC/caption Việt hóa, auto-mark/accessibility, nhiều người đồng thắng, server-authoritative card/draw/pattern/reconnect và zero-reward fun gate.
- Accepted [ADR-0014](adr/ADR-0014-no-stake-chance-based-social-activities.md): cấm buy-in/stake/pot, paid card/lượt/reroll/odds, kết quả/brand/vé xổ số thật, prize thật, cash-out/trade và reward có giá trị theo may rủi; Economy chỉ grant participation/milestone deterministic. Thêm target boundary `SocialActivities`, feature flag/market eligibility/kill switch và legal/store/age-rating gate.
- Cập nhật GDD/phase/backlog/index/CURRENT bằng nguồn chính thức Việt Nam, Apple và Google. Feature giữ `Exploring`, không là soft-launch commitment; chưa code/module/UI/content/backend hoặc mở Unity. Mọi legal/platform/fun/network/device evidence `PENDING USER-RUN/CI/review`, Google Docs `SYNC PENDING`.

## 2026-08-13 — Gom một backlog CHƯA LÀM cho Social–Home–Pet

- Thêm [CHƯA LÀM — Social, Chat, Nhà riêng, Trang trí và Pet](product/social-home-companion-not-implemented-backlog.md) làm canonical owner cho trạng thái/thứ tự delivery; phân biệt `FOUNDATION ONLY`, `SPEC READY`, `NOT STARTED`, `PENDING`, `EXPLORING`, `DEFERRED` và link lại owner specs/ADR thay vì copy rule thành nguồn thứ hai.
- Backlog có stable task theo UX/Safety/Chat/Party/Home/Pet/Tri Kỷ, dependency order, Definition of Ready/Done, next Phase 2 package và “fun test” bắt feature tự vui trước quest/reward. Các hook như Kênh Làng dạng bảng tin chợ, Loa từ radio/loa phường, Thư Hàng Xóm/Tủ Lạnh Lời Nhắn, mâm cơm ngồi hóng, trứng phản ứng, pet personality/góc ruột được giữ `EXPLORING`, không tự tăng soft-launch scope.
- Đồng bộ production plan/START_HERE/index/CURRENT và link từ owner specs. Không code/runtime hoặc mở Unity; validation/evidence implementation không phát sinh, Google Docs `SYNC PENDING`.

## 2026-08-13 — Chat đa kênh/Kênh Làng/Loa Làng, Housing production detail và pet từ trứng

- Audit source xác nhận chat hiện mới có `Zone/Party/Room/FriendDirect/System` contract, normalize/authorization/moderation/delivery ports, dev-only gateway và test source; chưa có UI, online membership/history/cursor/provider hay production channel. Mở rộng [chat spec](features/social/chat-and-emotes.md) cho canonical-channel V2, Zone/Party/Room/online DM, bounded `WorldCohort` Kênh Làng, `WorldBroadcast` Loa Làng, moderation/evidence/rolling cursor/circuit breaker và Economy entitlement saga không double-consume/pay-to-annoy.
- Nâng [Housing spec](features/housing/personal-home-and-interactive-furniture.md) với catalog/category Việt hóa, item location state, local command log/Undo–Redo/draft autosave, idempotent batch commit, stale three-way merge, recovery inventory, multi-axis device budget và thumbnail/Addressables/server-validation seam.
- Accepted [ADR-0013](adr/ADR-0013-companion-pet-lifecycle-and-follow-authority.md) + [Companions spec](features/companions/egg-hatching-and-following-pet.md): deterministic egg → trusted incubation/hatch → pet profile/loadout; client tự follow owner breadcrumb, không stream transform/collision/power/hunger/streak. GDD/architecture/cost/roadmap/index/CURRENT được đồng bộ.
- Không scaffold runtime module/prefab/provider, không mở Unity/deploy cloud. Protocol V2, moderation/ledger/history/UI, Housing editor và pet art/hatch/follower/backend/device/network evidence đều `PENDING USER-RUN/CI`; Google Docs `SYNC PENDING`.

## 2026-08-13 — Sửa đúng intent: Social–Home UX level max

- User clarify “level max” là UX của Friends/DM/invite/Home/editor/furniture, không phải tăng độ sâu quest. Thêm [Social–Home UX orchestration](features/social/social-home-ux-orchestration.md) làm canonical owner cho IA/action/feedback/error/notification: một primary CTA theo context, invite và Block/Report trong ≤2 action, capability projection, ReturnContext, typed recovery, notification budget và accessibility/Việt hóa.
- Housing/Social specs và GDD/production plan được link lại: Home editor phải dùng được bằng tap+nudge, giữ undo/redo/search/scroll/draft, xử lý stale diff không mất công; transition báo phase thật, DM/invite card giữ context và mọi failure có CTA cứu luồng. Quest chỉ còn là lớp nối tùy chọn, không phải trọng tâm UX request.
- Không author prefab/code hoặc mở Unity. Clickable flow, usability, prefab, localization và target-device evidence vẫn `PENDING USER-RUN/CI`; Google Docs `SYNC PENDING`.

## 2026-08-13 — Khóa social-home topology, friends/DM/Tri Kỷ và interactive Housing

- Accepted [ADR-0012](adr/ADR-0012-instanced-home-neighborhood-and-social-access.md): Hometown chỉ materialize façade directory sticky có own-home anchor; Home lưu versioned snapshot và chỉ allocate HomeVisitSession theo demand. Solo/offline visit không dùng DGS, JoinGrant target-bound spawn tại HomeGate, visitor mặc định `UseOnly` và block thực thi đối xứng trên discovery/presence/DM/invite/teleport/home/farm/paired interaction.
- Thêm [Housing spec](features/housing/personal-home-and-interactive-furniture.md) và [social relationship spec](features/social/friendship-close-bond-visits-and-private-messaging.md): one-room edit/undo/batch commit/migration, whitelisted interactive furniture, Mở Cửa Nhà/async Showcase, friends/unfriend, online friend DM, direct home invite và Tri Kỷ mutual không power/IAP/streak, hủy/block ngay được.
- Mở rộng [social research](../references/social/social-world-spec.md) bằng nguồn chính thức Play Together/Palia/Sky và clean-room translation; Quest spec thêm social/home story grammar, solo/NPC alternate và chống spam contribution. GDD/architecture/cost/plan/index/CURRENT đã đồng bộ trong repo.
- Không thêm runtime/package/provider, không mở Unity, không deploy cloud. Backend/UI/network/load/device/moderation evidence `PENDING USER-RUN/CI`; Google Docs `SYNC PENDING`.

## 2026-08-13 — Chuẩn bị production asset catalog và pipeline gen/export cho solo

- Thêm [Phase 0 Vietnamization asset catalog v1](../content-source/catalogs/phase0-vietnamization.asset-catalog.v1.json): `10` set, `47` stable asset family cho terrain/water, vegetation, market/façade, household/occupation, waterfront, `12` NPC costume, `3 crop + 3 fish`, vehicle và shared UI; mỗi entry có stable ID/file stem/runtime address/localization key, footprint, semantic slots, atlas/Addressables seam, batch order và next gate.
- Thêm schema production catalog + non-character/costume AssetBrief, mở rộng `validate-art-records.ps1` để bắt duplicate/drift/risky status/label và brief–catalog mismatch. Thêm workspace scaffold từ AssetId và deterministic Aseprite PNG/JSON/hash export; không phụ thuộc Unity hoặc server.
- Khóa [pipeline §17–18](engineering/ai-assisted-2d-art-pipeline.md#17-stable-asset-naming-và-production-catalog): AI chỉ tạo candidate theo brief, processor chỉ làm cơ học, Aseprite/human cleanup là source, Unity Aseprite Importer/Sprite Atlas V2/Addressables là delivery seam. Không generate ảnh hoặc mở Unity; toàn catalog `runtimeEligible=false`, human/taxonomy/rights/Unity evidence `PENDING USER-RUN/review`; Google Docs `SYNC PENDING`.

## 2026-08-13 — Khóa regional voice/localization và Vietnam content graph

- Thêm [Vietnamese Localization & Voice Guide v0.1](product/vietnamese-localization-and-voice-guide.md): `vi-VN` source locale, map/speaker/relationship voice metadata, full-line key + named variable/measure-word syntax, authored xưng hô, regional-token budget, humor device chống meme/nhại accent/stereotype và localization QA.
- Nâng [World & Narrative Bible v0.2](product/world-narrative-bible.md) và promote boundary vào GDD, Dialogue/Farm/Fishing/Quest specs. Regional voice không làm thay đổi Domain/outcome; UI/objective vẫn rõ, bark/dialogue mới tăng local flavor theo budget.
- Mở rộng [Vietnam material-culture and content atlas §15–25](../references/culture/vietnam-material-culture-and-asset-system.md#15-vietnam-content-graph--biến-nhiều-đồ-việt-thành-gameplay): regional map pool; cây/nông sản; cá/thủy sinh; vật nuôi/wildlife; nghề; xe/ghe; naming system; 16 NPC expansion candidate; 20 quest seed; protected/threatened species là `observation_only/prohibited`, không loot/trophy. Atlas là evidence/idea pool, không tự tăng launch scope.
- Không thêm package/code/runtime content và không mở Unity. String Table/Smart String/font/overflow/pseudo-localization/audio, taxonomy/native/community review và scene/device evidence vẫn `PENDING USER-RUN/review`; Google Docs `SYNC PENDING`.

## 2026-08-13 — Khóa Vietnam material-culture asset system

- Thêm [Vietnam material-culture and asset system](../references/culture/vietnam-material-culture-and-asset-system.md): source map và taxonomy cho đất–nước, nhà/công trình, cây–trái–crop, trang phục, household–nghề–chợ, phương tiện/signage/ambient; launch khóa `xóm kênh nước ngọt + miệt vườn phù sa + chợ nhỏ Nam Bộ + 1998–2010`, không trộn đồng lũ/rừng tràm, ngập mặn–nước lợ hoặc vùng khác vào một kit.
- Nâng [Visual Style Bible v0.5](product/visual-style-bible.md) và [overworld profile v0.5 candidate](../config/art/style-profiles/lang-hong-overworld-pixel-inspired.v0.5.json): brief mới phải có region/ecology/era/user/function/material/wealth-repair/evidence/sensitivity; universal object không bị folk-motif hóa, trang phục truyền thống không thành đồng phục và household phải có độ lệch công nghệ/kinh tế hợp lý.
- Mở rộng [AI-assisted pipeline §16](engineering/ai-assisted-2d-art-pipeline.md#16-vietnamization-lane-cho-toàn-bộ-world-costume-và-prop) thành full-coverage production lane + terrain/household/costume benchmark. Chưa generate/import asset hoặc mở Unity; photo/oral-history/art/cultural/technical/rights/Unity evidence `PENDING USER-RUN`, Google Docs `SYNC PENDING`.

## 2026-08-13 — Mở rộng case study 2D indie có bằng chứng

- Mở rộng [2D indie game-feel research](../references/game-feel/2d-indie-feel-and-vietnamese-translation.md) bằng shortlist có official devlog/GDC/direct interview: A Short Hike, CrossCode, Spiritfarer, Dave the Diver, Palia, Mina/Shovel Knight, Eastward, Sea of Stars, Roots of Pacha và Owlboy; mỗi case có module áp dụng, proof nhỏ nhất và cảnh báo scope solo.
- Promote sáu product gate vào GDD §5.6: tiny-but-dense village, signature NPC interaction, output-to-world bridge, lightweight MMO feel, modern Vietnamese nostalgia và feel-before-breadth. Không thêm runtime/code/package, không đổi phase; Unity evidence không phát sinh. Google Docs `SYNC PENDING`.

## 2026-08-13 — Khóa art direction Việt hóa và Vietnamization asset lane

- Accepted direction [Visual Style Bible v0.4](product/visual-style-bible.md): Phase 0 là xóm chợ ven kênh Nam Bộ-inspired, ký ức tuổi thơ `1998–2010`, pixel-inspired; folk motif chỉ dùng có nghiên cứu, nostalgia đến từ vật liệu/đồ vật/âm thanh/hành vi thay vì global CRT/sepia.
- Thêm [2D indie feel research](../references/game-feel/2d-indie-feel-and-vietnamese-translation.md) để dịch Balatro/Hades/Stardew Valley/Play Together/Avatar/Chef RPG thành nguyên lý clean-room; GDD/Visual Style Bible/spec vẫn là owner requirement.
- Thêm [overworld style profile v0.4 candidate](../config/art/style-profiles/lang-hong-overworld-pixel-inspired.v0.4.json), schema/static gate cho cultural identity, UI feel, Vietnamese diacritics, reduced motion và semantic redesign. Brief mới chuyển sang v0.4; candidate lịch sử giữ v0.3 để bảo toàn provenance.
- Mở rộng [AI-assisted pipeline §16](engineering/ai-assisted-2d-art-pipeline.md#16-vietnamization-lane-cho-environment-tree-crop-và-market-prop): reference rights-pending chỉ dùng taxonomy/state analysis; cấm conditioning/trace/style-transfer, cây/nhà/cầu lớn author one-by-one và benchmark batch nhỏ trước bulk conversion. Chưa generate/import asset hoặc mở Unity; art/cultural/technical/rights/Unity evidence `PENDING USER-RUN`, Google Docs `SYNC PENDING`.

## 2026-08-13 — NPC RPG/MMO spine, common-monster PvE và Bài Hóng v1

- Khóa NPC interaction/quest presence: shared World presence, personal quest projection, một overhead semantic, interaction offer tối đa bốn mục, chủ động bấm mới mở thoại và post-quest NPC/world reaction; không tạo `NpcManager` hay cho prefab tự grant.
- Khóa architecture/content proof cho Trạm Tiếp Sóng Bờ Kênh với `Cục Nhiễu`, `Bóng Rơm Lạc Nhịp`, `Đom Đóm Rè`; solo/local instanced, không boss, co-op deferred. Ghi estimate solo cho graybox/full local/co-op và giữ runtime ngoài schedule trước combat gate.
- Khóa Bài Hóng v1: 40 lá bốn Chủ Đề, Mâm Hóng ba lá, hai dạng Mẩu Tin, server hidden-state/turn/result và no-bet/no-power-card guardrail. Farm/Fishing specs được nâng bằng quest/NPC/world-change/discovery/social hooks. Chưa implement runtime; Unity/network/backend `PENDING USER-RUN/CI`, Google Docs `SYNC PENDING`.

## 2026-08-13 — Narrative bible, NPC/prologue content và clean-code gate

- Accepted World & Narrative Bible: premise `Đêm Mất Sóng`, tone/voice rules, authored world-change grammar và năm core NPC có want/need/flaw/secret/arc/payoff; thêm Phase 0 `Bản Tin Trắng` với quest flow ba đường Farm/Fishing/Combat cùng thoại Vietnamese-first.
- Accepted ADR-0011: graph data versioned/acyclic, client chỉ tự chạy read-only transition; stateful choice qua trusted host, expected revision, idempotency và transactional outbox. Thêm schema/config/content validator cùng pure Narrative Domain/test source cho condition, deterministic transition, terminal và invalid graph.
- Bổ sung pattern catalog + static code-policy gate, module/index/manual/production plan/CURRENT. Static docs/repo/asmdef/content/code-policy/.NET pure-domain validation pass; không mở Unity/backend/cloud nên Unity compile/EditMode/UI/localization/persistence/outbox evidence `PENDING USER-RUN/CI`, Google Docs `SYNC PENDING`.

## 2026-08-12 — Stardew-inspired engagement, Farm/Fishing/Quest foundations

- Tổng hợp nguồn chính thống/nghiên cứu về autonomy, mastery, mục tiêu dài hạn và world change; promote thành GDD §5.5 với guardrail “inspired, không sao chép”, chống daily checklist/FOMO và feature đứng riêng.
- Accepted ADR-0010: typed source event → versioned objective contribution → idempotent quest projection; reward claim là transaction riêng qua trusted backend/economy ledger.
- Thêm feature specs + module README + pure Domain/test source cho Farming crop state/care/harvest, Fishing Kéo–Nhả deterministic và LiveOpsProgression objective matching/cap/completion; atomic inbox/dedup được khóa ở Application/persistence, không nhét event ID vô hạn vào Domain state. Docs/repo/asmdef + .NET pure-domain compile pass; chưa mở Unity hoặc cloud nên Unity compile/EditMode/feel/UI/save/backend evidence `PENDING USER-RUN/CI`, Google Docs `SYNC PENDING`.

## 2026-08-12 — World/zone/day–night và Social foundation

- Accepted ADR-0009: Bootstrap bền vững, zone scene additive qua Addressables, typed zone/spawn, load-before-unload rollback và logical server pools Community/Activity/Combat; transport/hosting vẫn độc lập vendor.
- Thêm World Domain/Application/Contracts/Infrastructure/Presentation: fixed-point movement, shared clock, local runner, day–night Light2D profile, Addressables catalog/loader/spawn registry/runtime host; thêm Social chat/emote policy, ports và dev-only idempotent loopback gateway.
- Thêm specs/tests/module README/`.asmdef`/`.meta`, cập nhật GDD/phase/master plan/manual/CURRENT/index. Không mở Unity, không cài FishNet/Fusion, không deploy/thuê cloud; Unity/Linux/network evidence `PENDING USER-RUN`, Google Docs `SYNC PENDING`.

## 2026-08-12 — Intake swordsman, golem và elemental slime motion batch 015

- Lưu đủ 8 ảnh người dùng cung cấp thành Motion Reference batch 015: 2 directional swordsman sheet và 6 rock-golem/elemental-slime sheet.
- Catalog annotation phủ walk/run/idle/attack/hurt/death, moving sword attacks, heavy golem weight/collapse và ice/lightning/fire/rock/crystal/void slime mechanics.
- Slash arcs, contact flashes, lightning, explosion, flame, debris và crystal spikes được ghi là FX layer riêng khi production; preview không sở hữu hit timing, damage, root hoặc loop cadence. Source/license chưa xác minh nên chỉ `analysis_only`; không cần sync Google Docs.

## 2026-08-12 — Intake tree, fantasy-forest và storage prop packs

- Lưu đủ 7 ảnh người dùng cung cấp: 2 top-down tree sheet, 3 fantasy-forest object sheet, 1 storage/market shelf sheet và 1 glade sheet được gửi lại.
- Ảnh glade gửi lại có SHA-256 trùng chính xác với file 03 của glade pack nhưng vẫn giữ file 04 vật lý và ghi duplicate trong manifest/checksum để bảo toàn intake.
- Tree/forest landmarks được khóa là reference one-by-one cho footprint/occlusion/collision; storage shelves và loose goods được ghi thành semantic slots tách rời để trạng thái kho không phải bake mọi tổ hợp. Source/license chưa xác minh nên chỉ `analysis_only`; không cần sync Google Docs.

## 2026-08-12 — Intake glade, winter và cursed-land prop packs

- Lưu đủ 7 ảnh người dùng cung cấp thành ba biome prop pack: `glade` (3), `winter` (3) và `cursed-land` (1), kèm manifest, semantic tags và SHA-256.
- Houses, large trees/totems, ice prisons, ruins và monuments được đánh dấu phải author one-by-one với footprint/pivot/occlusion/collision riêng; sheet layout không phải runtime atlas contract.
- Cursed organic entries có khả năng chuyển động được phân loại là prop/hazard candidates: khi production phải promote sang creature/hazard motion family thay vì bake gameplay timing từ ảnh tĩnh. Source/license chưa xác minh nên chỉ `analysis_only`; không cần sync Google Docs.

## 2026-08-12 — Phân loại prop packs và intake slime motion batch 014

- Lưu đủ 12 ảnh người dùng cung cấp: 9 static prop sheet được chia thành bốn pack `mineral`, `dark-fantasy-forest`, `seabed` và `top-down-ruins`; 3 slime sheet vào Motion Reference Library batch 014.
- Hai blue-slime sheet có cùng SHA-256 nhưng vẫn được giữ thành hai file vật lý; catalog đánh dấu duplicate thay vì làm mất intake. Slime body và detached VFX được ghi rõ phải tách ở production khi effect làm rộng fixed cell.
- Ruins, wrecks, huts và prop lớn chỉ là reference; production phải author one-by-one với footprint/pivot/collision riêng. Toàn bộ source/license chưa xác minh nên chỉ `analysis_only`, không conditioning/runtime và không cần sync Google Docs.

Changelog này append-only cho thay đổi material về product, architecture và workflow. Current truth nằm ở canonical docs và [CURRENT.md](status/CURRENT.md).

## 2026-08-12 — Setup local DGS foundation từ đầu, chưa thuê cloud

- Điều chỉnh execution từ solo/local-only preparation thành `local-playable + server-ready`: pure simulation, authority/contracts, client/server roots và Linux DGS local artifact là foundation gate ngay từ đầu.
- Cloud hosting, autoscale, public matchmaking và paid capacity vẫn deferred; setup local không tạo tài khoản/deploy provider hoặc chi phí cố định.
- Cập nhật GDD, roadmap, manual runbook, deploy contract và CURRENT; Unity/Linux DGS/FishNet/Fusion vẫn `PENDING USER-RUN`, Google Docs `SYNC PENDING`.

## 2026-08-12 — Solo/local-first và farm 2D direct-control

- Chuyển execution hiện tại sang solo/local-first: combat, farm và fishing phải có playable proof trước dedicated server, multiplayer sync hoặc backend production; target architecture online vẫn được giữ làm seam nâng cấp.
- Khóa farm là outdoor map 3/4 top-down có nhân vật đi lại/tương tác trực tiếp, UI chỉ hỗ trợ theo ngữ cảnh; không làm farm như dashboard ô chạm kiểu UI.
- Thêm PvE đánh quái ở trạng thái `Exploring`: solo instanced zone trước, chưa cam kết soft-launch/co-op/sync; cập nhật roadmap và ghi Google Docs `SYNC PENDING`.

## 2026-08-12 — Tách taxonomy asset reference và intake batch 013

- Lưu đủ 9 ảnh người dùng cung cấp nhưng chia theo đúng family: `3` humanoid combat motion, `5` animal directional motion và `1` static foliage/environment prop sheet.
- Motion batch 013 có một exact duplicate của `user-batch-005` nhưng vẫn giữ file vật lý; foliage được tách hẳn sang `prop-reference-packs/foliage-shrub-size-variants-pack-001` với manifest/checksum riêng, không đưa vào motion catalog.
- Khóa intake taxonomy cho các đợt sau: motion chia humanoid/animal/creature action, VFX giữ riêng, environment/map props giữ riêng. Source/license chưa xác minh nên toàn bộ chỉ analysis; không cần sync Google Docs.

## 2026-08-12 — Intake Motion Reference Library user batch 012

- Lưu nguyên vẹn đủ 18 sheet người dùng cung cấp vào batch riêng: ba paired creature set và mười hai complete enemy/creature state preview, phủ attack/special/hurt/death/idle/locomotion.
- Intake hash check không tìm thấy file nào đã tồn tại trong aggregate catalog trước batch; thêm semantic tags cho aquatic, arthropod, bird, quadruped, serpent, flying và humanoid mechanics.
- Source/author/license chưa xác minh nên toàn bộ batch chỉ `analysis_only`, `visualConditioningAllowed=false`, `runtimeEligible=false`; không đổi art direction/gameplay authority và không cần sync Google Docs.

## 2026-08-12 — Intake Motion Reference Library user batch 011

- Lưu nguyên vẹn đủ 10 sheet người dùng cung cấp: sáu humanoid combat/traversal/utility và bốn animal directional sheet; không xóa hai bản horse/rabbit và hai bản goat/goose được gửi lặp.
- Catalog ghi nhận đủ `10` file vật lý: sáu humanoid sheet trùng `user-batch-008`, hai animal sheet B trùng bản A cùng batch, nên có `8` duplicate entry và `2` hash canonical mới; thêm semantic tags cho combat, hang/pull-up/climb/roll/elixir và animal front/back/side locomotion.
- Source/author/license chưa xác minh nên toàn bộ batch chỉ `analysis_only`, `visualConditioningAllowed=false`, `runtimeEligible=false`; không đổi art direction/gameplay authority và không cần sync Google Docs.

## 2026-08-12 — Intake pixel VFX reference pack 001

- Lưu nguyên vẹn 8 sheet VFX người dùng cung cấp vào `references/art-ai/vfx-reference-packs/`, thêm SHA-256, semantic inventory và query tags cho elemental/projectile/impact/aura/status/teleport/summon/weapon effects.
- Source/author/license chưa xác minh nên pack chỉ `analysis_only`, `visualConditioningAllowed=false`, `runtimeEligible=false`; không crop/animate/import Unity ở lượt intake.
- Không đổi art direction/gameplay authority; Google Docs không có nội dung canonical mới cần sync.

## 2026-08-12 — Chốt flow chung rough sprite → runtime → in-game iteration

- Thêm lifecycle/gate canonical cho character animation: per-action rough, GIF temporal review, human cleanup, transparent/shared-scale QC, animation metadata, Unity complete-frame import, gameplay-size/device review và promotion.
- Thêm symptom routing để feedback trong game quay về đúng stage nhỏ nhất; giữ version trước làm rollback và không regenerate cả bundle khi chỉ một action/pivot/cadence/prefab fail.
- Thêm manual Unity in-game validation runbook. Chưa import/mở Unity; runtime evidence vẫn `PENDING USER-RUN`, Google Docs `SYNC PENDING`.

## 2026-08-12 — Chốt reusable Gió Vương full-sheet prompt cho attack expansion

- Lưu prompt chung thay character theo full reference sheet, sửa motion tối thiểu và hỗ trợ weapon reference/additional attack row tại `content-source/characters/gio_vuong/prompts/`.
- User chấp nhận rough identity không cần pixel-match `100%`, miễn nhận ra đúng nhân vật và ổn định giữa frame; GIF motion, human cleanup, provenance và target-size QA vẫn là gate bắt buộc.
- Chưa generate thêm attack, không mở Unity; Google Docs `SYNC PENDING`.

## 2026-08-12 — Gió Vương V006 exact motion-plate Walk retarget

- User reject V005 vì Walk vẫn chưa target verified ref đủ sát. V006 dàn cơ học tám pose authority vào đúng plate `2x4`, rồi chỉ thay exact-master B và Cây Phóng Gió; không để prompt tự suy diễn row→grid.
- Reject candidate-v001–v003 vì phase drift; candidate-v004 pass paired cell mapping và static QC `8/8`, zero edge/clamp, `body_scale_cv 0.01648`, `anchor_y_std 0.00474`.
- V006 vẫn chờ user motion/art review và human cleanup, không runtime-eligible. Không mở Unity; Google Docs `SYNC PENDING`.

## 2026-08-12 — Gió Vương V005 Walk cycle correction

- User temporal review reject V004 Walk vì hai half-cycle gần như lặp cùng một chân dù static QC pass; xác nhận sheet/contact sheet không thay cho motion review bằng GIF.
- Tạo V005 bằng exact master B + verified WALK row: giữ first-half, generate opposite-leg continuation như cùng action family, ghép cơ học và postprocess complete-frame `2x4/8`. Static QC pass `8/8`, zero edge/clamp, `body_scale_cv 0.07679`, `anchor_y_std 0.04450`.
- V005 vẫn chờ user motion/art review và human cleanup, không runtime-eligible. Không mở Unity; Google Docs `SYNC PENDING`.

## 2026-08-11 — Gió Vương V004 verified Walk retarget candidate

- Pin ComfyUI v0.28.0, SD 1.5 EMA-only và ControlNet v1.1 Canny cho local internal spike; ghi exact revisions, file sizes và SHA-256 vào allowlist. Runtime/model nằm ngoài repo và ngoài Unity `Assets`.
- Local Canny-only đối chứng chạy được trên RTX 3050 Laptop 4 GB nhưng fail human identity/motion read nên dừng sau một pose, không blind-generate cả sheet.
- Two-reference edit dùng exact master B + riêng verified WALK row tạo tám complete frames; postprocess pass `8/8`, zero edge/clamp, `body_scale_cv 0.02446`, `anchor_y_std 0.00196`. Candidate vẫn chờ human review/cleanup, không thay V002, không mở Unity; Google Docs `SYNC PENDING`.

## 2026-08-11 — Gió Vương V003 Walk reference-retarget spike rejected

- Crop riêng tám pose verified WALK làm motion authority và dùng exact master B làm identity authority trong một reference-conditioned ImageGen spike; không thiết kế choreography mới.
- Kết quả giữ identity tương đối nhưng collapse contact/passing poses; processor báo `5/8` source-edge-touch và `body_scale_cv 0.1830 > 0.08`. Giữ evidence tại `combat-rough-v003-reference-retarget`, không thay V002.
- Xác nhận prompt-only editing không đủ cho production retarget. Bước kế tiếp cần pose/lineart conditioning hoặc human redraw; ComfyUI chưa cài và chưa có model/dependency tương ứng trong allowlist. Không mở Unity; Google Docs `SYNC PENDING`.

## 2026-08-11 — Gió Vương V002 polearm rough generation

- Generate/process attacker từ exact master B + verified polearm motion refs: `Idle 4 / Walk 8 / Run 8 / J1 6 / J2 6 / J3 8`; body và Cây Phóng Gió nằm chung complete-frame drawing, không bake target.
- Generate FX source riêng `4 / 4 / 6` và ba composite GIF attacker-only để review. Repack cơ học J2/J3 nhằm giữ trọn vũ khí trong cell, không redraw choreography.
- Idle/J3 đạt strict body gate; J2 còn containment warning, Walk/Run/J1 còn cảnh báo cần human temporal review. Chưa human-cleanup hoặc runtime promotion, không mở Unity; Google Docs `SYNC PENDING`.

## 2026-08-10 — Gió Vương polearm redesign và Vua Gió walk correction

- User chọn exact master B cho Gió Vương nhưng reject rough tay-không vì concept yếu. Thay bằng V002 `Cây Phóng Gió`: một phóng lợn hư cấu tồn tại xuyên suốt combat, ba clip riêng `Quét Mạng -> Xiên Bão -> Lốc Phóng` nối qua hybrid JJJ. Verified spear/staff queries đều có exact match; không fallback hoặc blind-pick.
- Khóa body + weapon thành complete-frame drawing để grip/foreshortening nhất quán. Wind/impact/target là source family riêng cho hit/block/whiff, nhưng được composite trong review; target không bake và whiff không tạo reaction. V002 hiện chỉ có reference selection + storyboard, chưa generate art.
- Tạo Vua Gió V010 walk correction thay family Walk V009 bị reject; strict containment pass `8/8`, không lỗi lật áo/limb rõ, nhưng vẫn chờ human temporal review. Không mở Unity; Google Docs `SYNC PENDING`.

## 2026-08-10 — Gió Vương identity candidates và hybrid JJJ contract

- Tạo canonical Gió Vương character-kit Draft v0.1: ba body action riêng `J1 -> J2 -> J3`, chỉ nối qua bounded input buffer/cancel; dừng input thì stage hiện tại recovery sạch. Hit/block/whiff và target reaction tiếp tục tách branch/family.
- Generate/process riêng hai combat-master outfit candidate từ user-owned identity refs + exact Vua Gió proportion/camera authority. Cả A/B containment pass `1/1`, zero empty/output-edge/clamp nhưng chờ human selection/correction; chưa generate animation.
- Audit Vua Gió V009 walk xác nhận near/far limb và shirt topology không ổn định nên fail human motion read dù technical QC pass. Chưa mở Unity; Google Docs `SYNC PENDING`.

## 2026-08-10 — Vua Gió V009 reference-first rough package

- Kết hợp exact combat master v004 làm identity authority với selected local reference rows làm motion authority; `NO_MATCH` không bị thay bằng blind-picked staff/mace choreography.
- Generate/process riêng `Idle 4`, `Walk 8`, `Palm 4`, `Kick 6`, `Wind-release body 4`, `Wind projectile 4` và `Floor-fan prop 4`; selected `34/34` pass strict containment, zero empty/edge/clamp. Giữ kick high-knee ending và fan empty/edge-touch raw làm rejected evidence.
- Cập nhật `floor_fan` thành one-burst skill-owned timeline, không persistent gameplay entity/snapshot; body/fan/FX/target vẫn tách presentation family. Chưa target/composite/human cleanup, không mở Unity; Google Docs `SYNC PENDING`.

## 2026-08-10 — Vua Gió real-reference visual review pack v1

- Xuất 3 contact sheets và 8 slow GIF bằng exact-pixel crops từ các action sheets người dùng đã cung cấp; builder kiểm giữ đủ `48/48` source drawings và không redraw/generate.
- Walk/palm có evidence để human review. Front-thrust vẫn `NO_MATCH` exact; các kick rows được khóa ở vai trò support/contrast. Fan deploy vẫn `NO_MATCH`, không blind-pick ref thay thế.
- Chưa generate art, không mở Unity; Google Docs `SYNC PENDING`.

## 2026-08-10 — Vua Gió targeted reference curation v1

- Review/tag `7` relevant motion sheets và tạo query/result/reference-selection riêng cho walk, front-thrust kick, palm wind và fan deploy.
- Walk/palm có candidate cần human review. Front-thrust exact query trả `NO_MATCH`; ba general-kick sheets chỉ là support mechanics, không exact choreography. Fan deploy trả `NO_MATCH`, không dùng staff/mace swing thay thế.
- Chưa generate art, không mở Unity; Google Docs `SYNC PENDING`.

## 2026-08-10 — Motion Reference Library v1

- Catalog `230` PNG từ sáu user batches bằng stable ID/path/hash/dimensions, giữ raw source bất biến; phát hiện `14` exact duplicates và còn `216` canonical images.
- Thêm versioned entry schema, progressive batch metadata, query/selection templates cùng build/query/validation scripts.
- Khóa no-blind-pick contract: exact trước, chỉ fallback đã khai báo rõ constraint còn giữ, không auto-select; trả `REVIEW_REQUIRED` hoặc `NO_MATCH`, còn discovery candidate luôn không selection-eligible.
- Chưa mở Unity; Google Docs `SYNC PENDING`.

## 2026-08-10 — Phase 1 fan uses a skill-owned one-burst timeline

- Supersede V007 persistent fan-entity direction cho Phase 1: `Bật Quạt` không có gameplay entity ID/lifetime/periodic pulse/multi-instance riêng; authoritative hitbox chỉ active trong one-shot skill timeline.
- Body, fan prop, airflow, impact và target reaction vẫn tách presentation asset/action family để generation, cleanup và composite review. Persistent `floor_fan` chỉ có thể trở lại như một skill/trap khác sau explicit design/architecture approval.
- Chưa generate art, không mở Unity; Google Docs `SYNC PENDING`.

## 2026-08-09 — Corrected V008 walk/kick storyboard

- Thêm pre-generation storyboard walk `2x4/8`: khóa near/far leg identity qua contact/down/passing/up, dùng AutoSprite F01–F25 như pose dictionary thay vì timeline row-major và thêm reject rules cho foot teleport/heel-lift pose.
- Đổi kick thành front thrust body-only `2x3/6`: load, chamber ngắn, hip-led fast extension, heel/sole contact và recoil/replant; contact drawing mới được hold cho hit-stop.
- Chọn fan behavior `one-burst`; body deploy, fan entity, airflow, impact và target reaction tiếp tục tách action family. Chờ user duyệt storyboard trước ImageGen; không mở Unity, Google Docs `SYNC PENDING`.

## 2026-08-09 — V007 walk/kick rejected; fan entity contract clarified

- User reject walk V007 vì leg-phase/frame order không nối sạch và reject kick vì chỉ đọc như nâng chân, thiếu hip drive, contact snap, support-foot reaction và recoil; technical containment QC không được dùng để promote motion semantics.
- Tách nguyên 25 cell AutoSprite walk reference theo row-major và xuất một slow GIF cùng năm row GIF để audit; chúng chỉ là reference derivatives, không phải authored production timeline.
- Khóa `Bật Quạt` thành body deploy clip + fan gameplay entity riêng. Simulation `60 Hz` sở hữu spawn/lifetime/pulse hitbox/despawn; fan có thể tồn tại khi hitbox tắt. Chưa regenerate walk/kick, chưa generate fan/FX/target và không mở Unity; Google Docs `SYNC PENDING`.

## 2026-08-09 — V007 exact-master recreate body benchmark

- Thêm combat style profile v0.4 candidate: giữ exact master v004/`3.7` đầu nhưng bỏ remote/fan-as-melee; normal attacks body-only, electronic fan chỉ physical deploy qua visible housing switch; body/fan/FX/target tách layer.
- Dùng built-in ImageGen + `generate2dsprite` tạo separate grounded grids: walk `2x4/8`, Chưởng `2x2/4`, kick candidate `2x4/8`, Bật Quạt attacker body `2x4/8`. Reject/correct nhiều raw vì marching knee, duplicate contact, back-view leak và high-kick drift.
- Selected review outputs đều `0` empty/output-edge/clamp. Chưởng grounded gate pass (`bodyScaleCv 0.0730`, `anchorYStd 0.0344`); walk scale pass nhưng raw anchor fail `0.0641 > 0.05`; kick technical pass nhưng đọc thành low-to-mid push kick thay vì ankle sweep; deploy-body chờ fan composite.
- Xuất transparent sheets, labeled contact sheets và slow GIFs. Chưa generate fan/FX/target, chưa mở Unity; Google Docs `SYNC PENDING`.

## 2026-08-09 — Recreate scope: walk, electronic fan and attacks

- Mở rộng proposal từ walk sang full recreate package nhưng bỏ fan-as-melee: exact-master walk `8`, canonical electronic fan `5` mechanical states, `Chưởng Gió` palm body `6`, `Quét Gió` kick body `8` và `Bật Quạt` physical deploy body `8`.
- Khóa body/fan/FX/target thành raw/action families riêng để tránh AutoSprite prop/scale/FX drift. Chờ user duyệt pose semantics trước ImageGen; chưa mở Unity, Google Docs `SYNC PENDING`.

## 2026-08-09 — Exact-master walk recreation storyboard

- Chuyển selected AutoSprite walk reference thành proposal body-only `2x4/8` cho exact master v004: `contact → compression → passing → up` cho từng chân, root/feet baseline cố định, side profile không đổi và không quạt/prop/FX.
- Chờ user duyệt `W-1..W-8` trước ImageGen. Chưa generate, chưa import/mở Unity; Google Docs `SYNC PENDING`.

## 2026-08-09 — AutoSprite trial 004: select walk, reject fan attacks

- Review sáu AutoSprite sheets do user generate. Chỉ walk được user đánh giá đủ ổn để lưu làm motion reference; năm attack sheets bị reject vì fan identity/scale đổi giữa pose, prop/FX bake chung, pose lặp và combat idea dùng quạt tấn công không thuyết phục.
- Lưu walk `1280x1280`, grid `5x5`, SHA-256 `C580C77B...4464B3F` tại `references/art-ai/combat-motion-packs/auto-sprite-user-trial-004`; reference-only, không runtime-eligible, không thay exact master và không mặc định được dùng làm visual conditioning.
- Combat attack mechanic quay lại trạng thái mở. Chưa generate sheet mới, chưa import/mở Unity; Google Docs `SYNC PENDING`.

## 2026-08-09 — Local AutoSprite analysis; three standalone fan attacks

- Ghi provenance/analysis-only manifest cho ba sheet user cung cấp tại `references/Animation`: dùng pose clarity, arm/leg opposition và secondary-motion lag; không dùng character identity/style/timing, không copy thứ tự `5x5` vì có pose trộn/lặp.
- Supersede one-row chained combo bằng ba action độc lập với pose-driven budget `7/6/7`, không ép cùng grid trước motion approval: `Gạt Vành` physical fan strike, `Hạ Quạt Nhanh` draw/place/open/direct-switch floor fan và `Phóng Gió` fully-open handheld fan projectile release. Mỗi drawing có mechanical purpose, weight/root và prop causality rõ.
- Chưa generate V007, chưa tạo target/FX và không mở Unity. Google Docs `SYNC PENDING`.

## 2026-08-09 — V006 action-semantics revision

- User review xác nhận art/tỷ lệ V006 rough ổn nhưng reject action mapping: B1 phải bắt đầu tay trống rồi rút/cầm quạt để đánh; row 2 không được trộn B2 deploy với first pose B3; row 3 phải là một complete action thay vì phần dư.
- Chuyển V006 sang `revision_required_motion_semantics` và khóa storyboard replacement `một row = một attack`: row 1 mid fan strike, row 2 low fan sweep rồi plant, row 3 remote-command planted fan thành heavy push/short lift. Mỗi row có `start/draw-load/release/contact/follow` và target vẫn tách riêng.
- Chưa regenerate V007, chưa tạo target/FX và không mở Unity. Google Docs `SYNC PENDING`.

## 2026-08-09 — Vua Gió V006 attacker-plus-fan rough

- Theo ủy quyền của user, chốt combo rough thành `Bạt Gió` empty-hand palm/forearm → `Hạ Quạt` retrieve/place/open → `Bật Luồng` remote-command fan planted. Target, reaction, impact và gust đều bị loại khỏi rough; recovery giữ fan persistent, không reel/fold.
- Dùng exact combat master v004 + `3x5` character anchor + project fan reference qua `generate2dsprite`/built-in ImageGen. Reject raw v001 ở visual gate vì D3–D4 lặp lỗi dùng fan mở như battering ram; corrected raw v002 giữ fan ở hip trong B1 và chỉ deploy ở B2.
- Selected `15`-drawing processing pass non-empty/output containment: zero output-edge touch, zero paste clamp, một reviewed raw source-edge touch ở D10. `anchorYStd 0.0486` pass `0.05`; `bodyScaleCv 0.0988` fail production gate `0.08`, nên candidate chỉ chờ user motion/identity review, không runtime-eligible. Không mở Unity; Google Docs `SYNC PENDING`.

## 2026-08-09 — Reject Vua Gió v005 motion direction; native-FPS attacker study

- Ghi nhận user chưa duyệt và loại choreography/paired combo design v005 khỏi art-direction baseline; giữ candidate chỉ làm historical failure evidence, không cleanup/regenerate tiếp theo deploy→remote→reel sequence.
- Phân tích duy nhất video local user cung cấp: H.264 CFR `30 FPS`, `728x480`, video duration `479.266667 s`, `14378` decoded frame. Tách năm action span chính xác thành labeled contact sheet, `0.5x` GIF và CSV: idle/guard `F2164–2186`, grounded chain `F2394–2453`, rising launcher `F3007–3100`, blocked opener `F3604–3617`, confirmed rush→launch `F3618–3675`.
- Thêm proposal A “Tam Nhịp Bẻ Gió” ở canonical Vua Gió kit: attacker-only `4` idle + `15` continuous combo drawing, compact fan/body/FX/target tách layer, hit/block/whiff branch rõ. Chờ user storyboard approval trước rough/generation; không mở Unity, Google Docs `SYNC PENDING`.

## 2026-08-09 — Generated Vua Gió full-chain paired motion candidate v005

- Dùng built-in ImageGen qua `generate2dsprite` với exact combat master, intact Skin B target, physical fan và deterministic `4x4` guide để tạo một continuous `16`-beat Basic 1→2→3 paired storyboard; không dùng mannequin.
- Reject whole-sheet v001 vì source/output edge và clamp. V002 containment edit dùng một shared preserve-scale `0.80` pass `16/16` nhưng frame 8 mất attacker; hai whole-sheet edit tiếp theo vẫn làm mất planted fan, nên generate riêng bridge frame 8 từ endpoint 7/9 rồi ghép deterministically cho motion review. Final selected set pass `16/16` non-empty/output-edge check.
- Preview cadence xấp xỉ `76` simulation tick và target nối low-buckle→gust contact→skid→short lift→landing/stagger. Candidate vẫn chờ user art review, bridge/fan-reel human cleanup, hit/block/whiff branches, layer separation và Unity `PENDING USER-RUN`; Google Docs `SYNC PENDING`.

## 2026-08-09 — Vua Gió full-chain/target continuity design v005

- Ghi nhận v004 `8` composite drawing chỉ là motion concept, chưa đủ production approval: Basic 3 reset từ neutral dù command là `P,P,P`, target không kế thừa low-buckle của Basic 2 và attacker/target đang bị ép chung một preview cadence.
- Khóa full-chain `4x4/16` paired storyboard: tethered compact fan mở ở Basic 1, telescopic base được đặt ở Basic 2, remote kích hoạt rồi reel/fold ở Basic 3. Production unique-drawing budget là `6/7/9` cho Basic 1/2/3; reaction choreography dùng lại là `6 light-mid / 7 low-buckle / 10 strong-push / 8 block-push`, với hit/block/whiff branch riêng.
- Exact master/complete-frame animation tiếp tục là production lane. Mannequin chỉ còn measurement/debug overlay, bị cấm làm generation conditioning, target proxy hoặc runtime art. V005 chưa gen; Unity/import/test không chạy và Google Docs vẫn `SYNC PENDING`.

## 2026-08-09 — Vua Gió exact-master fan-causality motion blocks v004

- Thêm machine-readable combat style profile v0.3 khóa exact-original master v004 khoảng `3.7` đầu, repeated anchor/cell/pivot và physical fan causality; supersede profile v0.2/Basic-3 v003 đã trộn mannequin overworld `3.0` đầu và dùng quạt như vật đẩy.
- Dùng built-in ImageGen qua `generate2dsprite` tạo riêng Basic-3 và Floor Fan Deploy, mỗi action `2x4/8`. Reject Basic-3 raw v001 vì gust đọc như phát từ tay; chọn raw v002 sau khi khóa remote gần ngực, open-palm aim và gust từ hub quạt tới target. Floor Fan Deploy có retrieve/place/unfold/spin-up nhưng compact-to-open continuity vẫn cần human cleanup.
- Hai selected motion block pass processor containment `8/8`, zero edge touch/paste clamp; preview dùng non-uniform art-review cadence và không sở hữu gameplay timing. Provenance manifest/candidate record đã tạo; user motion review, human paint-over/layer separation, Unity import/prefab/test đều pending. Không mở Unity trong lượt này; Google Docs `SYNC PENDING`.

## 2026-08-09 — Generated complete-frame action bundle v005

- Dùng built-in ImageGen qua skill `generate2dsprite`, exact combat master và repeated anchors để tạo riêng `Idle 2x2/4`, `Run 2x3/6`, `Attack 2x3/6`; processor tách/căn feet/32 màu/binary alpha. Run khóa shared scale profile; Attack reject hai attempt drift trước khi v003 đạt gate.
- Thêm deterministic whole-body palette transfer để tạo đủ 16 SkinB frame từ SkinA mà không đổi alpha/geometry; copy 32 frame candidate vào canonical Unity project.
- Nâng rig profile/builder/tests lên schema v5 và thêm `CombatFrameSwapPresenter`: shared clips drive stepped action/frame indices, không Transform fallback, `SpriteSkin`, bone, mesh hay AnimationEvent. Unity import/compile/rebuild/screenshot/EditMode `PENDING USER-RUN`; art/human approval vẫn pending, Google Docs `SYNC PENDING`.

## 2026-08-09 — Reject weighted mesh, chuyển sang intact frame-swap schema v4

- Ghi nhận screenshot user cho thấy schema v3 xé bitmap flatten thành tam giác ở `Attack`; whole-sprite `SpriteSkin`, 6 bone và weight-region bị loại, còn exact-original source/SkinB palette-only vẫn được giữ.
- Nâng profile/builder/EditMode contract lên schema v4: đúng một `SpriteRenderer` dưới `VisualRoot`, không `SpriteSkin`/bone/weighted mesh; shared fallback chỉ dịch chuyển toàn thân và production action bắt buộc complete-frame swap theo một coherent family.
- Unity import/compile/rebuild/screenshot/EditMode chưa được chạy trong lượt này và là `PENDING USER-RUN`; Google Docs mirror `SYNC PENDING`.

## 2026-08-09 — Exact-original whole-sprite deform rig v004

- Ghi nhận user art rejection của rigid-cutout v003: technical anchor/test pass không bù được việc part rời làm nhân vật khác hình gốc và giống mannequin khớp.
- Khóa bottom-left screen-right side view từ turnaround gốc thành deform master v004 không creative redraw; SkinB chỉ deterministic palette remap và có alpha silhouette hash trùng SkinA. Static preview/source lock/provenance đã lưu.
- Nâng combat rig profile/builder/EditMode contract lên schema v3: một whole-body `SpriteSkin`, 6 bone lớn, typed mesh/weight regions, source SHA validation và không có sprite cut ở cổ/khuỷu/gối. Motion mạnh phải dùng corrective frame swap nếu stretch; Unity import/compile/rebuild/evidence/test mới là `PENDING USER-RUN`. Google Docs mirror `SYNC PENDING`.

## 2026-08-09 — Pixel joint contract và Unity MCP automation

- Nâng combat rig profile lên schema v2 với source-pixel `pivotPixels`/`parentAnchorPixels`; builder xác nhận anchor nằm gần alpha ở cả Skin A/B, derive transform thay vì dùng normalized pivot/offset ước lượng, và xuất riêng neutral evidence.
- Sửa shared Attack vung theo facing screen-right, sample Run ở stride cực trị; regenerate prefab/controller/scene/evidence bằng Unity `6000.5.7f1`. Presentation EditMode qua MCP pass `4/4`, gồm test pivot/anchor contract; asset vẫn là benchmark candidate chờ paint-over/layered source/art-rights approval.
- Pin optional `com.coplaydev.unity-mcp` `v10.0.0`, setup Codex skill + `uvx` stdio bridge và Game/Scene view capture. QA screenshots chỉ giữ dưới `artifacts/`; package Runtime asmdef phải dependency-audit/remove hoặc editor-only fork trước production build nếu bị ship. Google Docs mirror `SYNC PENDING`.

## 2026-08-09 — Rig-parts v003, shared Attack và free motion intake

- Supersede rig-parts v001 vì assembled benchmark lộ tay/chân dài rời khớp; reject raw v002 bằng strict QC do hai đùi chạm source-cell edge; chọn v003 sau `12/12` containment/alpha QC, zero edge touch/paste clamp. Tạo Skin B bằng deterministic palette remap giữ alpha/silhouette và cập nhật texture tại canonical `game/LangHong`.
- Mở rộng typed rig benchmark thành shared `Idle`/`Run`/one-shot `Attack`; `Attack` không có AnimationEvent và không sở hữu gameplay hit timing. Builder, config và EditMode contract đã cập nhật; Unity regenerate/compile/test là `PENDING USER-RUN`.
- Setup Blender portable `5.2.0 LTS` và thêm headless Mixamo FBX exporter ghi neutral XYZ samples, SHA-256/license/provenance. One-to-All 1.3B/Kaggle chỉ là optional AI motion-reference lane; GPU 4 GB không phải local production target và raw video không được ship.
- Cập nhật canonical AI-assisted art pipeline, manual runbook, status và provenance candidate. Google Docs mirror `SYNC PENDING`.

## 2026-08-09 — Canonical Unity path correction và reusable rig benchmark

- Owner xác nhận Unity project canonical là `game/LangHong`; source `Assets`, `Packages` và `ProjectSettings` được copy sang đường dẫn đúng mà không xóa `game/LangHong.Unity`, hiện chỉ giữ làm rollback source cục bộ. Validation tooling, repository structure, ADR-0007 và manual guide đã đổi theo canonical path mới.
- Tạo typed rigid-cutout profile 12 semantic part, deterministic `SkinB` palette variant giữ nguyên alpha/silhouette, Unity Sprite Library/Resolver, một prefab/controller và hai transform clip `Idle`/`Run` dùng chung. Thêm EditMode test kiểm tra 12 resolver, skin swap và shared controller.
- Canonical `game/LangHong` đã first-import/resolve/compile thành công bằng Unity `6000.5.7f1`; builder return code `0`, ảnh evidence hiển thị đúng màu Skin A/Skin B dùng cùng rig/clip và EditMode pass `6/6`. Thêm URP-compatible unlit sprite shader cùng texture rebind sau resolver swap; đồng bộ manifest với package lock URP built-in `17.5.0`. Candidate tiếp tục bị chặn ship bởi human paint-over, hidden-joint fill, layered PSB/PSD và art/rights approval.
- Google Docs mirror `SYNC PENDING`.

## 2026-08-09 — Phase 0 villager side-view combat master và reusable rig source

- Giữ scope immediate ở side-view combat; true isometric không được mở thành production lane. Derive [combat master/rig-source v001](../content-source/characters/phase0_villager/combat-master-v001/combat-master-v001.candidate.json) từ identity master thay vì tạo lại identity hoặc animation riêng từng nhân vật.
- Reject raw master v001 vì anatomy kéo lên 4–5 đầu và tay dính thân; chọn v002 compact hơn, đúng profile ngang. Tạo thêm 12 semantic part đầu–thân–pelvis–tay/chân gần/xa ở một shared source scale để chuẩn bị shared Unity skeleton/Sprite Library.
- `generate2dsprite` xuất master 512 px và rig-part cells 256 px bằng nearest/32 màu/binary alpha; master và `12/12` part pass containment/alpha QC, zero edge touch/paste clamp. Candidate chưa human paint-over, hidden-joint-fill review, layered PSB/PSD, pivot/bone/weight hoặc Unity import nên chưa runtime-eligible.
- Google Docs mirror `SYNC PENDING`.

## 2026-08-09 — Basic-3 v003 attacker/target/fan motion block

- Dùng built-in GPT Image 2 + project identity/master/anchor references để tạo [Basic-3 v003](../content-source/characters/vua_gio/combat-benchmark-v003/combat-benchmark-v003.candidate.json): 8 drawing `ready -> anticipation -> release -> contact -> overshoot -> recoil/launch -> settle`, quạt nằm trong grip/force line và có target reaction proxy.
- Raw v001 bị `generate2dsprite` strict QC reject vì source spill/edge/clamp; targeted containment edit v002 giảm scale đồng đều và pass composite grid/alpha/containment QC `8/8`, zero edge touch/paste clamp. Preview dùng duration review không đều nhưng không sở hữu gameplay timing.
- Candidate vẫn `pending_user_motion_review`; body/fan/gust/impact/target reaction chưa tách production layer, human paint-over và Unity import chưa chạy.
- Google Docs mirror `SYNC PENDING`.

## 2026-08-09 — Combat frame-step study và Basic-3 v002 motion rejection

- Tạo [combat motion reference pack 001](../references/art-ai/combat-motion-packs/bleach-vs-naruto-itachi-EQLVj9Uf74Y-pack-001/README.md): frame-step khoảng 30 fps, 224 frame trong năm burst, contact sheets/GIF và timing observations; toàn bộ là external analysis-only, không phải conditioning/runtime asset.
- Cập nhật Visual Style Bible và AI art pipeline: combat benchmark phải review attacker + target reaction + contact/VFX proxy, dùng spacing/duration không đều và force line từ grip/socket tới contact trước khi gen component art.
- Reject [Basic-3 v002](../content-source/characters/vua_gio/combat-benchmark-v002/combat-benchmark-v002.candidate.json) ở visual motion gate dù processor QC pass; giữ skeleton/scale evidence nhưng không giữ pose/fan/gust timing. Vua Gió kit khóa motion-block v003 trước art generation.
- Unity/runtime validation không chạy; Google Docs mirror `SYNC PENDING`.

## 2026-08-09 — Vua Gió shared-skeleton fan combat benchmark v002

- Loại combat profile/body v001 vì đổi mannequin 3 đầu thành anatomy 5.8 đầu; profile bị đánh dấu `rejected` và asset v001 không được import.
- Cập nhật Visual Style Bible, AI art pipeline và Vua Gió kit: combat dùng cùng standard-adult v0.3 `SkeletonProfileId`, chỉ được tăng authoring canvas chứ không đổi anatomy; normal/skill fantasy quạt phải có physical fan/rotor silhouette trong composite.
- Tạo [basic-3 benchmark v002](../content-source/characters/vua_gio/combat-benchmark-v002/combat-benchmark-v002.candidate.json): body v004 6 frame ở 48 px/64 px cell pass strict scale/root QC, fan prop 6 frame và gust 4 frame tách layer, kèm composite GIF/peak preview. Candidate chờ user/human art review, paint-over, layered source và Unity import vẫn `PENDING USER-RUN`.
- Google Docs mirror `SYNC PENDING`.

## 2026-08-08 — Phase 0 identity master v001

- Ghi nhận người dùng xác nhận quyền dùng ảnh và consent cho character design; raw identity photos tiếp tục nằm trong restricted source intake, không phải runtime asset.
- Dùng GPT Image 2 derive static identity master 2×2 từ mannequin v007: adult bald face cues, áo sơ-mi sáng họa tiết thưa, quần đen, giày tối và cardinal face-marker `2/1/0`.
- Postprocess bằng `generate2dsprite` thành 64 px cell/47–48 px body, 24 màu, binary alpha, không edge touch/paste clamp; candidate vẫn chờ user art review, human paint-over và layered source trước animation/runtime.

## 2026-08-08 — Art-ready hybrid mannequin v007

- Tạo v006 từ project-owned v004 rendering candidate + v0.3 geometry guide/v005 side candidate để giữ organic pearl-gray finish mà không quay side body về 45°.
- Phát hiện eye marker v006 biến mất ở nearest-neighbor target 48 px; tạo targeted edit v007 với front hai eye cluster, side một cluster và back không marker, mỗi cue sống tối thiểu 2×2 logical pixels.
- Postprocess v007 thành 64 px cell/47–48 px body, 8 màu, binary alpha, không edge touch/paste clamp; vẫn là benchmark candidate chờ human art approval, chưa phải runtime/final asset.
- Cập nhật style profile/schema/validator và Visual Style Bible để face-marker readability trở thành contract máy đọc; chỉ dùng các candidate/guide project-owned làm conditioning.

## 2026-08-08 — Cardinal side-profile art contract v0.3

- Đối chiếu actor đi ngang từ reference pack 001/002 và ghi quy tắc trừu tượng vào canonical Visual Style Bible: west/east là body yaw `±90°` với tolerance `10°`; camera cao chỉ thêm top-plane cue, không biến thành thân 45°.
- Thêm style profile v0.3 + schema/static validation cho asymmetric head profile, stacked near/far limbs, side torso width và far-foot offset; cập nhật Phase 0 character brief sang profile mới.
- Sửa local `generate2dsprite` mannequin guide/skill để tạo side geometry thật, tạo mannequin v005 từ guide project-owned, postprocess 48 px/6 màu/binary alpha và giữ trạng thái `pending_human_art_review`.
- Đánh dấu mannequin v004/v0.2 bị từ chối ở art gate; reference packs và ảnh identity rights-pending không được upload làm conditioning.

## 2026-08-08 — Project-native sprite profile và measured mannequin gate

- Nâng Visual Style Bible lên Proposed v0.2; thay head-count chung bằng skeletal-cranium measurement, bald-cranium rule, landmark/width candidates và explicit anti-chibi/AI-texture rejects.
- Thêm machine-readable overworld style profile + schema và mở rộng static art-record validator để brief phải trỏ đúng profile versioned.
- Sửa local `generate2dsprite`: tách representation, bắt project profile, thêm measured mannequin guide, nearest-neighbor resampling, shared-palette quantization và binary-alpha cleanup cho pixel branch.
- Tạo mannequin v004 chỉ từ project-owned geometry guide; không upload Chef RPG packs hoặc identity photos rights-pending. Processor QC pass ở target 48 px nhưng art/human review vẫn pending, chưa selected và chưa phải master/runtime asset.

## 2026-08-08 — Phase 0 character identity intake 001

- Lưu ba ảnh người dùng cung cấp làm input identity tạm và tạo `character-style-anchor-v001` để review gương mặt đầu trọc, áo sơ-mi tím nhạt họa tiết, quần short đen và silhouette.
- Đặt toàn bộ input/raw generation trong `content-source/.../quarantine`; ghi hash và generation record nhưng chưa tạo approved provenance vì quyền ảnh/consent chưa được xác nhận.
- Output chỉ là non-canon concept candidate: chưa selected, chưa human paint-over/layered source, chưa khóa mannequin và không được dùng làm sprite/runtime/conditioning input tiếp theo.

## 2026-08-08 — Chef RPG video reference pack 002

- Trích 60 frame ở sáu burst 10 giây, nhịp 1 fps, phân bố xuyên video `mwkZXDmEKq4`; thêm ba contact sheet, source metadata tối thiểu và SHA-256 inventory.
- Bổ sung evidence cho waterfront/town, night lighting, forest traversal, dialogue/UI, coast và snow biome nhưng không promote exact pixel/grid/fps nếu chưa qua vertical art slice.
- Giữ rights `pending`: chỉ phân tích thị giác nội bộ, không conditioning/training/runtime/marketing; video/tool tạm không nằm trong reference pack.

## 2026-08-08 — Visual Style Bible v0.1

- Thêm [Visual Style Bible](product/visual-style-bible.md) làm canonical chi tiết cho camera/projection, pixel density, palette/material, lighting/weather, modular environment, character identity/proportion, portrait và animation language.
- Refine GDD overworld từ painterly chung thành medium-resolution pixel-inspired với painterly composition/material; giữ hai rig, thêm portrait bridge và không chuyển sang pure retro pixel art.
- Xác định Chef RPG/World 2 Studio là nguồn của reference pack 001 nhưng giữ rights `pending`; chỉ phân tích visual attributes, chưa dùng conditioning/training/runtime.
- Đặt logical resolution/tile/character height/PPU/fps ở trạng thái candidate, chỉ Accepted sau vertical art slice và target-size/device evidence.

## 2026-08-09 — Vua Gió full combat design candidate

- Thêm [Vua Gió character kit v0.1](features/combat/vua-gio-character-kit.md): character identity/outfit candidate, Gió Ba Nấc, quạt lắp sàn, directional/air commands, normalized hitbox, 60 Hz timing, cancel matrix và counterplay.
- Khóa animation/VFX decomposition cho body, rotor, gust, floor-fan pulse, hit/block/guard-break và Bão Bình Luận; `basic_3` là vertical asset/combat benchmark đầu tiên sau approval.
- Thiết kế đã đủ để review/greybox nhưng chưa production-complete: screenshot mới cần rights/provenance, absolute geometry chờ Combat Master, balance/runtime/network/device evidence vẫn pending.
- Google Docs `SYNC PENDING`; không mở Unity hoặc gen production asset trong task thiết kế này.

## 2026-08-09 — Combat skill/VFX contract và generation flow

- Thêm [canonical skill/VFX feature spec](features/combat/skill-and-vfx-system.md): command resolver, deterministic skill timeline, cancel/hit/projectile, rollback-safe combat event và typed presentation cue.
- Thêm [clean-room BleachVsNaruto review](../references/project-reviews/bleach-vs-naruto-combat-vfx-review.md); chỉ promote pattern input/action/effect, không sao chép GPL code hoặc anime/IP asset.
- Mở rộng Visual Style Bible và AI-assisted pipeline: khóa four-beat VFX language và flow `ruleset/greybox -> storyboard -> component generation -> human cleanup -> Unity cue prefab/QC`.
- Runtime/schema/asset implementation, Unity import, network resimulation và target-device profiling vẫn `PENDING USER-RUN`; Google Docs `SYNC PENDING`.

## 2026-08-08 — Clean rebuild Unity 6.5 foundation

- Đưa Universal 2D project `6000.5.7f1` về canonical `game/LangHong.Unity`; giữ bản `6000.3.12f1` local/ignored làm rollback.
- Merge code, asmdef, tests và `.meta` Phase 0; dùng scene/URP/Input settings từ template 6.5 để tránh duplicate GUID.
- Pin package graph 6.5, thêm Addressables `2.9.1` và Localization `1.5.12`, bỏ Collab/Visual Scripting/Multiplayer Center; package resolve/compile/test/build vẫn `PENDING USER-RUN`.
- Android/Windows module đã có; Linux Dedicated Server module chưa cài và được giữ đúng trạng thái blocked/pending.

## 2026-08-08 — Agent Sprite Forge internal art spike

- Chọn `agent-sprite-forge/generate2dsprite` revision `64fd0b57d3f2ae117ef0a95e4c2decc25b4c9dd2` làm first internal workflow spike quanh GPT Image 2.
- Ghi rõ MIT chỉ cấp phép code; quyền input/model/output vẫn theo allowlist riêng và raw generation không được ship.
- Giữ ADR-0006: human paint-over, layered source, semantic slots và Unity native rig vẫn là production baseline; generation/Unity evidence còn `PENDING USER-RUN`.

## 2026-08-08 — Overworld pixel-inspired visual reference pack

- Lưu 12 ảnh reference duy nhất do người dùng cung cấp; loại một bản trùng SHA-256 và ghi checksum/inventory.
- Phân tích các thuộc tính có thể dùng cho Làng Hóng: 3/4 top-down, pixel density trung bình, portrait tách rig, layered environment và seasonal palette.
- Đánh dấu source/license `pending`: chỉ dùng nghiên cứu nội bộ, chưa dùng làm conditioning/training/runtime/marketing input.

## 2026-08-08 — PlayFab managed meta backend

- Thêm [ADR-0008](adr/ADR-0008-playfab-managed-meta-backend.md), Accepted PlayFab Identity/Economy v2 + Azure Functions C# cho Phase 0–creator alpha và supersede ADR-0003.
- Giữ Unity Linux Dedicated Server, network stack và hosting độc lập qua project-owned ports; PlayFab MPS vẫn phải benchmark với Edgegap trước khi khóa production.
- Ghi boundary chống vendor lock-in, UGS capability được phép dùng độc lập, secret/idempotency/concurrency/cost gate và migration seam sang .NET/PostgreSQL.

## 2026-08-08 — Unity 6.5 adoption target và capability watchlist

- Thêm [ADR-0007](adr/ADR-0007-unity-6-5-supported-update-adoption.md): đề xuất migrate từ current `6000.3.12f1` sang `6000.5.7f1`; chưa sửa project pin hay suy diễn runtime pass.
- Phân loại đúng Unity 6.5 là Supported Update release, không phải LTS; Unity 6.3 vẫn là LTS hiện hành.
- Lưu canonical watchlist cho 2D/URP/mobile/uGUI/Android/Editor/Core/Cloud capability và manual migration/rollback gate; mọi import/compile/build/test vẫn `PENDING USER-RUN`.

## 2026-08-08 — Phase 0 foundation và manual execution gate

- Scaffold Unity `6000.3.12f1`, package pins, layered assemblies, deterministic combat slice, client/server composition roots, contracts/config schemas và static validation/CI scaffold.
- Ghi nhận evidence đã có: EditMode `4/4`, Windows client build và headless smoke 5 giây; Android build chờ người dùng xác nhận sau Android JNI fix, Linux server chờ module.
- Thêm [manual execution gate](../AGENTS.md) để agent không tự refresh/compile/test/build/deploy nặng; thêm [hướng dẫn setup và validation thủ công](engineering/manual-setup-and-validation-guide.md).
- Thêm production master plan, production readiness architecture và AI-assisted 2D art/sprite/animation pipeline với provenance/license gates.

## 2026-08-08 — AI character art execution kit

- Thêm versioned AI art tool allowlist với trạng thái internal-spike/production-tooling/legal-review, input-rights và disclosure policy.
- Thêm machine-readable character brief schema, Phase 0 two-rig benchmark brief có nhãn không-canon và benchmark scorecard dùng accepted-asset cost.
- Thêm static art-record validator; không mở Unity, gọi AI service hoặc upload asset.

## 2026-08-08 — Realtime 1v1 execution contract

- Thêm canonical feature spec cho authoritative 1v1 vertical slice và cập nhật Combat module owner link.
- Thêm machine-readable FishNet/Fusion benchmark plan, static plan validator và common scorecard; mọi package/run vẫn chờ user authorization.
- Sửa `StateFrameV1` JSON contract để khớp movement-shell C# DTO; combat state mới sẽ cần protocol field/version rõ ràng thay vì schema đi trước code.
- Thêm [production evidence ledger](status/PRODUCTION_EVIDENCE.md) để phân biệt rõ designed/scaffolded/user-run/proven và không báo hoàn thành từ evidence hẹp.

## 2026-08-08 — Google Docs 6-tab migration

- Implemented the approved [6-tab Google Docs structure](product/google-doc-tabs-structure.md) with no subtabs.
- Reconciled all 848 non-empty paragraphs and 74 hyperlinks after migration: 0 missing and 0 extra.
- Verified the Google Docs mirror was saved in Drive and updated [CURRENT.md](status/CURRENT.md) sync status.

## 2026-08-08 — Bo Lac Dau Phong reference review

- Added a non-normative [multiplayer/backend architecture review](../references/project-reviews/bo-lac-dau-phong-architecture-review.md).
- Recorded reusable patterns, security/architecture risks and Phase 0 validation candidates without changing any Accepted ADR, target stack or product requirement.

## 2026-08-08 — Documentation governance

- Added [START_HERE.md](START_HERE.md), [DOCUMENTATION_GOVERNANCE.md](DOCUMENTATION_GOVERNANCE.md) và [CURRENT.md](status/CURRENT.md).
- Added mandatory agent pre-flight/closeout vào [AGENTS.md](../AGENTS.md).
- Added documentation validation và Google Docs sync-state rule.

## 2026-08-08 — Folder, multiplayer backend và database options

- Added detailed monorepo/Unity/backend folder structure.
- Added five multiplayer/backend packages và five persistence choices.
- Added PostgreSQL logical schema, ledger/idempotency/outbox/backup design.
- Updated GDD architecture summary và Google Docs mirror.

## 2026-08-08 — Architecture baseline

- Added modular boundaries, server authority, network spike, stack/cost và prefab-authored UI rules.
- Reworked roadmap thành combat-first marketing slice rồi creator alpha/social/farm expansion.
