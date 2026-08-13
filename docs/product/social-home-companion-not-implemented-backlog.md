# CHƯA LÀM — Social, Chat, Nhà riêng, Trang trí, Pet và Minigame

**Trạng thái:** Active delivery backlog — phần lớn chưa implement  
**Owner:** Product Lead + Technical Lead  
**Phase:** Phase 2–3 và mở rộng sau gate; không kéo vào Phase 0 ngoài contract seam  
**Canonical owner cho:** trạng thái chưa làm, thứ tự triển khai, dependency và evidence cần có của cụm Social–Home–Companions–Social Activities  
**Không sở hữu:** business rule chi tiết; mỗi task phải đọc spec/ADR được link  
**Last reviewed:** 2026-08-13

## 1. Đọc dòng này trước

Tài liệu này gom toàn bộ những gì vừa thảo luận vào **một danh sách CHƯA LÀM duy nhất**. Một mục xuất hiện ở đây không có nghĩa là đã có prefab, backend hoặc gameplay chạy được.

### Trạng thái dùng trong backlog

| Trạng thái | Nghĩa chính xác |
|---|---|
| `FOUNDATION ONLY` | Có một phần typed contract/pure policy/test source; chưa phải feature chơi được |
| `SPEC READY` | Đã khóa behavior/authority/data/UX/rollout; chưa có runtime implementation |
| `NOT STARTED` | Chưa có code/runtime artifact |
| `PENDING USER-RUN/CI` | Có artifact cần Unity/backend/device/load validation nhưng chưa có evidence |
| `EXPLORING` | Ý tưởng đáng giữ, chưa là launch commitment |
| `DEFERRED` | Cố ý để sau gate/phase, không phải bị quên |

### Nguồn sự thật liên quan

- Chat/Kênh Làng/Loa Làng/emote: [chat-and-emotes.md](../features/social/chat-and-emotes.md)
- Friends/DM/Tri Kỷ/invite/visit: [friendship-close-bond-visits-and-private-messaging.md](../features/social/friendship-close-bond-visits-and-private-messaging.md)
- UX xuyên social–home: [social-home-ux-orchestration.md](../features/social/social-home-ux-orchestration.md)
- Nhà/trang trí/đồ tương tác: [personal-home-and-interactive-furniture.md](../features/housing/personal-home-and-interactive-furniture.md)
- Pet từ trứng/nở/đi theo: [egg-hatching-and-following-pet.md](../features/companions/egg-hatching-and-following-pet.md)
- Hometown/Home topology: [ADR-0012](../adr/ADR-0012-instanced-home-neighborhood-and-social-access.md)
- Pet authority/follower: [ADR-0013](../adr/ADR-0013-companion-pet-lifecycle-and-follow-authority.md)
- Lô Tô Hội Làng: [lo-to-hoi-lang.md](../features/social-activities/lo-to-hoi-lang.md)
- Chance/no-stake boundary: [ADR-0014](../adr/ADR-0014-no-stake-chance-based-social-activities.md)

## 2. Snapshot — đã có gì, còn thiếu gì

| Cụm | Hiện có | Chưa có |
|---|---|---|
| Chat/emote | enum `Zone/Party/Room/FriendDirect/System`, typed intent/event, normalize policy, authorization/moderation/delivery ports, dev-only local gateway, test source | UI, membership thật, online transport/provider, history/cursor/unread, report/evidence, production channels, Kênh Làng, Loa Làng |
| Friends/social graph | spec + capability map | aggregate/repository/API/UI, Recent, Friends, unfriend, favorite, privacy, presence, block enforcement |
| Party/invite/join | product/spec/ADR seam | party state/router, JoinGrant/reservation, ready/reconnect, HomeGate flow, UI |
| DM | friend-only policy + UX flow | conversation store, delivery/history/unread, moderation/report, online/offline behavior |
| Home/Hometown | detailed spec + ADR | Housing module, layout schema/persistence, editor/prefab/catalog, Hometown façade directory, visit session |
| Pet | spec + ADR | Companions module, egg/pet schemas, hatch transaction, follower presenter, art/UI/backend |
| Social minigame/Lô Tô | Lô Tô spec + ADR-0014 boundary | deterministic minigame proof, SocialActivities module, legal/store/age-rating evidence, server round/card/draw, authored booth/MC/UI |
| UX level max | golden flows/acceptance contract | clickable prototype, five-user test, authored prefabs, localization copy deck, target-device evidence |

## 3. Thứ tự bắt buộc — không làm đảo

```text
UX clickable flow
  → Identity + Block/Privacy
  → Canonical Chat Channel V2
  → Zone/Party/Room + online DM
  → Friends/Party/JoinGrant/HomeGate
  → one deterministic social-minigame proof
  → One-room Home Editor + persistence
  → Offline Home snapshot + invite/visit
  → Interactive furniture
  → Starter egg + hatch + pet follower
  → Kênh Làng bounded cohort
  → Loa Làng
  → Tri Kỷ/shared memory
  → Lô Tô zero-reward internal proof + legal/platform gate
  → Public Mở Cửa Nhà / co-decorate / Crew / pet expansion
```

Lý do: chat rộng, thăm nhà và pet social đều cần block/privacy/identity trước. Home visit cần Home snapshot + JoinGrant. Loa Làng cần Kênh Làng, moderation và Economy transaction. Không “làm UI trước rồi nối rule sau”.

## 4. Milestone A — UX proof trước code production

### UX-001 — Clickable Social Shell

**Trạng thái:** `SPEC READY`, implementation `NOT STARTED`  
**Mục tiêu:** chứng minh người chơi hiểu social flow trước khi author prefab/backend.

Phải có prototype cho:

- chạm avatar → Kết bạn/Rủ chơi/Block–Report;
- Friends/Recent → DM/Đến bên bạn/Mời về nhà;
- DM → invite card → Accept → transition;
- Home HUD → Chỉnh Nhà → đặt/rotate/undo/xong;
- visitor → dùng ghế/radio/photo spot → rời nhà;
- Egg card → Khay Ấp → Ready → Nở → Cho đi theo.

**Gate:** đúng invite và Block/Report trong tối đa hai action; không participant nào mất draft hoặc hỏi “giờ bấm gì”; năm người dùng mục tiêu hoàn thành golden flow không cần developer chỉ tay.

### UX-002 — Error, pending và ReturnContext matrix

**Trạng thái:** `SPEC READY`, `NOT STARTED`

Mock đủ state: offline, full, private, busy, blocked-safe-copy, expired invite, moderation pending/reject, stale layout, missing asset, hatch transaction resume và transition reconnect.

**Gate:** mọi lỗi có một CTA cứu luồng; quay lại giữ conversation draft, Friends scroll/filter, Home draft/category và zone return.

### UX-003 — Notification budget

**Trạng thái:** `SPEC READY`, `NOT STARTED`

- Safety/session critical > direct invite/DM > friend activity > ambient/showcase.
- Join/leave/reaction được gom; combat/minigame suppress ambient.
- Loa Làng không fullscreen, không bắt âm thanh, có mute topic/sender.
- DND/Busy/Invisible có preview “người khác sẽ thấy gì”.

## 5. Milestone B — Identity, privacy và safety spine

### SOC-001 — Profile + Recent Players

**Trạng thái:** `SPEC READY`, `NOT STARTED`

- stable player ID, moderated display name, avatar/cosmetic/title projection;
- Recent entry ghi context an toàn: “gặp ở Bến Cá”, “vừa chơi Nhảy Sạp”, không exact coordinate;
- profile action capability do server projection, UI không tự suy luận;
- cursor/pagination, no full collection load.

### SOC-002 — Block, mute, report và privacy

**Trạng thái:** `SPEC READY`, `NOT STARTED`

- block thực thi hai chiều trên chat, DM, invite, presence, teleport, home/farm, paired emote và pet interaction;
- mute là preference cục bộ/account; report có bounded evidence;
- parental defaults, DM/visit/teleport friend-only;
- DND/Busy/Invisible; không leak nguyên nhân block/invisible cho đối phương;
- moderation action/retention/appeal runbook trước creator alpha.

**Gate:** policy suite xuyên module pass; block đang ở cùng Home/Party đưa về safe state mà không crash hoặc lộ thông tin.

### SOC-003 — Friends và unfriend

**Trạng thái:** `SPEC READY`, `NOT STARTED`

- request/accept/decline/ignore/expire/cross-request;
- duplicate/idempotent/rate per actor–target;
- favorite/private nickname không làm thay đổi mutual relation;
- unfriend đóng friend-only capability nhưng không tự block;
- unblock không tự kết bạn lại.

## 6. Milestone C — Chat đa kênh production

### CHAT-001 — Protocol V2 canonical channel

**Trạng thái:** V1 `FOUNDATION ONLY`; V2 `NOT STARTED`

- server resolve `ChannelId → canonical kind/audience/policyVersion`;
- client không được tự khai `WorldBroadcast`, recipient hoặc membership;
- DTO/message size/version/idempotency/rate budget;
- V1 chỉ development/backward adapter, không World/Loa.

### CHAT-002 — Kênh Khu Hiện Tại

**Trạng thái:** `SPEC READY`, `NOT STARTED`

- authoritative Zone membership;
- `Gần đây` là interest/distance filter presentation, không channel truth riêng;
- text bubble chỉ trong interest range; drawer có short cursor window;
- rời shard mất quyền gửi; draft được giữ nhưng channel disabled rõ;
- adaptive slow mode ở khu đông.

**Hook vui:** bubble xa dần thành icon nhỏ thay vì biến mất đột ngột; NPC có thể phát system bark cùng visual grammar nhưng không giả làm player.

### CHAT-003 — Party và Phòng

**Trạng thái:** `SPEC READY`, `NOT STARTED`

- party xuyên zone/activity, bounded history + unread;
- room theo activity/HomeVisitSession, đóng/archive theo policy;
- invite/result/system card typed, không nhét thành text dễ giả mạo;
- reconnect từ cursor, duplicate retry không nhân đôi.

### CHAT-004 — DM bạn bè

**Trạng thái:** `SPEC READY`, `NOT STARTED`

- online friend-only + mutual setting trước;
- conversation summary/history/unread/report/block;
- inline Rủ chơi/Mời về nhà card; trạng thái accepted/declined/expired cập nhật tại chỗ;
- unfriend/block race được recheck tại delivery;
- offline preset **Thư Hàng Xóm** trước offline free text.

**Hook vui:** postcard preset có “Ghé nhà uống trà không?”, “Ra bến câu một kèo”, “Lên chợ coi náo nhiệt”; flavor theo map nhưng CTA vẫn rõ.

### CHAT-005 — Kênh Làng

**Trạng thái:** `SPEC READY`, `DEFERRED` sau CHAT-001..004 + safety gate

- bounded cohort theo build/safety/language/region/capacity;
- rolling feed/cursor, không mega global fan-out;
- topic preset: `Tìm nhóm`, `Hỏi đáp`, `Hội chợ`, `Mở Cửa Nhà`;
- rollout read-only system event → preset → percentage free text;
- slow mode/circuit breaker/read-only fallback độc lập Party/DM.

**Hook vui:** Kênh Làng có nhịp như bảng tin chợ: tin tuyển nhóm, nhà mở cửa, hội chợ và lời hỏi đáp được phân card, không phải một bức tường chữ hỗn loạn.

### CHAT-006 — Loa Làng

**Trạng thái:** `SPEC READY`, `DEFERRED` sau Kênh Làng proof

- typed broadcast cho tuyển party/Mở Cửa Nhà/hội chợ;
- stricter eligibility, moderation, duplicate filter, actor/cohort cooldown;
- Economy consume Loa sau moderation allow + reservation; retry không double-consume;
- earned path + cap; premium chỉ cosmetic card/animation, không thêm reach/bypass;
- recipient mute Loa/topic/sender + report; reduced motion/audio off.

**Hook vui:** khi Loa phát, một loa phường/chiếc radio gần đó có thể rung nhẹ và hiện card “Có kèo mới ngoài đình”; người tắt âm vẫn nhận visual nhẹ, người đang combat chỉ nhận digest sau trận.

### CHAT-007 — Emote và paired interaction

**Trạng thái:** contracts `FOUNDATION ONLY`; catalog/UI/runtime `NOT STARTED`

- favorites + full wheel, quick ping, cooldown/mute;
- high-five/chụp ảnh/ngồi cùng/câu cạnh nhau;
- paired action tác động avatar cần consent;
- prop không collision/che UI/spam audio;
- emote catalog/server allowlist + Addressables presentation.

## 7. Milestone D — Party, presence và đi cùng nhau

### PARTY-001 — Party aggregate

**Trạng thái:** `SPEC READY`, `NOT STARTED`

- create/invite/accept/leave/kick/leader/ready;
- join policy Invite/Friends/Code;
- leader disconnect grace + transfer;
- party tồn tại ngoài activity/shard;
- max member là config, không magic number.

### PARTY-002 — Presence + Đến bên bạn

**Trạng thái:** `SPEC READY`, `NOT STARTED`

- presence chỉ online/zone category/activity/joinable, không coordinate;
- JoinGrant target-bound/single-use/TTL;
- spawn tại rally point/gate;
- full/private/busy/cooldown có typed recovery;
- Follow Leader opt-in, không kéo bất ngờ.

### PARTY-003 — After-activity social bridge

**Trạng thái:** `SPEC READY`, `NOT STARTED`

- Chơi lại primary;
- Đổi trò/Kết bạn/Về cùng party/Mời về nhà secondary;
- giữ cùng nhóm qua result → next activity;
- đo repeat-with-same-player, không chỉ total matches.

## 8. Milestone E — Hometown và Nhà riêng

### HOME-001 — Housing module + schema

**Trạng thái:** `SPEC READY`, `NOT STARTED`

- `HomeAggregate`, template/layout revision, placed item/location state;
- placement validator: surface/footprint/rotation/reserved path/budget;
- InventoryEconomy reservation/location transaction;
- save schema/version/migration/recovery inventory;
- client catalog + server validation blob, không prefab path trong save.

### HOME-002 — Editor một phòng

**Trạng thái:** `SPEC READY`, `NOT STARTED`

- tap + nudge/rotate; drag chỉ shortcut;
- palette category/search/filter/owned/recent;
- ghost/footprint + reason, không chỉ xanh/đỏ;
- Undo/Redo, draft autosave, Xong/giữ draft/bỏ;
- batch commit idempotent + per-command result;
- stale three-way merge `base/server/local`, không xóa công người chơi;
- `Cất hết` có preview/confirm/recovery.

### HOME-003 — Nội thất Việt hóa launch set

**Trạng thái:** catalog seam có; content/art `NOT STARTED`

Starter set nên đủ kể một căn nhà chứ không chỉ lấp ô:

- sàn gạch bông, vách/tủ gỗ, cửa sổ, lịch treo;
- bàn trà, ghế đẩu, phản/ghế bố;
- radio–cassette, TV cũ, quạt máy, tủ chén;
- mâm cơm, chén, nồi, hũ gia vị;
- bể cá/trophy/kệ ảnh;
- đèn bàn, bình hoa, dây cờ;
- Khay Ấp, ổ pet, bát ăn và đồ chơi.

Mọi asset đi qua cultural/art/technical/rights/provenance gate; server không load sprite/audio.

### HOME-004 — Hometown façade directory

**Trạng thái:** ADR Accepted, runtime `NOT STARTED`

- own-home anchor;
- sticky slots ưu tiên Tri Kỷ/party/friends/recent positive/Showcase opt-in;
- façade card nhỏ, không full layout/exact presence;
- ReturnContext về shard/xóm cũ hoặc safe compatible xóm;
- cache invalidation khi block/privacy/showcase đổi.

### HOME-005 — Invite, visit và offline snapshot

**Trạng thái:** `SPEC READY`, `NOT STARTED`

- direct Mời về nhà từ profile/Friends/DM;
- Accept → reservation → HomeGate;
- owner offline: published read-only snapshot, badge “chủ đang vắng”;
- visitor mặc định `UseOnly`, không sửa/move/take;
- realtime HomeVisitSession allocate theo demand, empty grace close;
- block trong nhà kick về safe zone.

### HOME-006 — Interactive furniture v1

**Trạng thái:** `SPEC READY`, `NOT STARTED`

First cluster:

1. `Seat`: ghế/ phản, occupancy lease;
2. `PhotoSpot`: owner/friend/pet pose có consent;
3. `MusicPreset`: radio/cassette với mute local;
4. `AquariumInspect`: mở Fishdex/story card;
5. `OpenClose/LightToggle`: cosmetic shared state;
6. `TableGamePortal`: preview rồi chuyển activity, reward thuộc activity.

**Hook vui:** mâm cơm có đủ ghế sẽ mở một pose “ngồi hóng”; radio bắt đúng giờ phát “Bản Tin Làng” system preset; bể cá nhận ra con cá do chính chủ từng câu nhưng không cộng stat.

### HOME-007 — Dấu ấn của khách

**Trạng thái:** `EXPLORING`, sau moderation gate

- preset postcard/sticker/reaction trước free text;
- `Tủ Lạnh Lời Nhắn` hoặc `Sổ Khách` chỉ preset ở launch;
- no economy reward/leaderboard popularity;
- free-text guestbook/public Home Party/co-decorate `DEFERRED`.

**Hook vui:** sticker không chỉ là “Like” mà là lời có ngữ cảnh: “Nhà mát ghê”, “Bể cá có nghề”, “Mâm cơm nhìn đói bụng”; mỗi người một dấu/nhà/ngày theo cap để không spam.

## 9. Milestone F — Pet từ trứng đến companion

### PET-001 — Companions module + schema

**Trạng thái:** ADR/spec ready, code `NOT STARTED`

- egg incubation state, pet profile/growth/loadout/revision;
- Economy egg ledger + Companions transaction/outbox;
- exactly-once hatch/reconciliation;
- name moderation/default localized name;
- unknown content/version fail closed, không mất egg/pet.

### PET-002 — Starter egg và Khay Ấp

**Trạng thái:** `SPEC READY`, content/runtime `NOT STARTED`

- deterministic **Trứng Quê Nhà**, biết trước species/variant;
- đặt vào Khay Ấp ở nhà;
- trusted UTC, không đổi clock máy để gian lận;
- trứng có visual crack/rock cue theo state, nhưng animation không quyết định Ready;
- không paid random egg, không login streak.

**Hook vui:** trong lúc chờ, trứng có ba phản ứng nhỏ theo giờ/ngày–đêm: khẽ lắc khi chủ về, rung theo radio, im thin thít khi khách nhìn rồi lắc lại lúc họ quay đi. Chỉ cosmetic, không spam để rút thời gian.

### PET-003 — Khoảnh khắc nở

**Trạng thái:** `SPEC READY`, `NOT STARTED`

- player chủ động bấm Nở khi Ready;
- server tạo pet trước reveal; crash resume summary;
- authored reveal ngắn, skip/reduced motion;
- đặt tên hoặc dùng gợi ý;
- pet card có ngày nở, species, variant và “điều nó thích” dưới dạng flavor/behavior tag, không stat.

### PET-004 — Pet follower

**Trạng thái:** `SPEC READY`, `NOT STARTED`

- one active pet first slice;
- local breadcrumb follow, walk/run/idle/catch-up profile;
- no Rigidbody2D dynamic, collision, hitbox hoặc transform stream;
- remote observer mô phỏng từ owner interpolated breadcrumb + loadout revision;
- interest/LOD/visibility setting `All / Friends & Party / My Pet Only`;
- Hub/Home/Farm visible, Fishing settle anchor, Ranked hidden.

### PET-005 — Pet personality không power

**Trạng thái:** `EXPLORING`, chỉ promote sau follower feel proof

Personality là data-driven animation choice, không stat:

- `Lém Lỉnh`: hay núp sau ghế rồi ló đầu;
- `Dạn Dĩ`: chạy ra chào khách nhưng vẫn theo privacy;
- `Mê Ngủ`: tìm ổ/chiếu/ghế thấp khi chủ idle;
- `Tò Mò`: ngó bể cá/radio/đồ chơi;
- `Bám Chủ`: giữ follow distance gần hơn trong profile an toàn.

Không personality nào tăng drop, tốc độ, tiền hoặc giảm incubation.

### PET-006 — Pet social và Home affordance

**Trạng thái:** `SPEC READY`, `NOT STARTED`

- owner: gọi tên/vuốt/chơi/chụp ảnh/về ổ/đổi phụ kiện;
- friend: xem hồ sơ/xin vuốt/emote theo privacy + consent;
- ổ/bát/đồ chơi/khay ấp là registered furniture profile;
- pet chọn contextual idle anchor, không sửa furniture state;
- block/privacy áp dụng ngay.

**Hook vui:** pet nhớ một “góc ruột” trong nhà bằng owner-local preference; khi khách thân quen tới, pet có greeting cue khác nhưng không tiết lộ relationship nhạy cảm.

### PET-007 — Growth/memory expansion

**Trạng thái:** `DEFERRED`

- Baby/Young/Adult chỉ cosmetic/animation/interaction;
- growth trusted time + capped meaningful activity, không hunger/death/streak;
- album: ngày nở, lần đầu ra chợ, ảnh cùng bạn, góc ngủ yêu thích;
- more species/accessories/pet furniture sau content/device throughput proof;
- breeding/mystery egg/combat pet cần ADR/spec riêng.

## 10. Milestone G — Tri Kỷ và social memory

### BOND-001 — Tri Kỷ mutual relation

**Trạng thái:** `SPEC READY`, `DEFERRED` sau safety/retention proof

- mutual request/accept/decline/end;
- inclusive, không mặc định romance;
- block luôn khả dụng, hủy ngay, không phí/cooldown trừng phạt;
- no IAP closeness, power hoặc login streak;
- paired pose/profile frame/decoration/shared memory.

### BOND-002 — Kỷ niệm chung có chất Việt

**Trạng thái:** `EXPLORING`

- “lần đầu câu được cá hiếm cùng nhau”;
- “cùng mở cửa nhà đón khách”;
- “chụp ảnh với pet vừa nở”;
- “ngồi ghế đá nghe mưa”;
- “hoàn thành một mâm cơm/đồ trang trí đôi”.

Memory phải đến từ activity thật có cap/dedup, không từ spam DM/friend request/like.

## 11. Milestone H — Lô Tô Hội Làng, không phải lô đề/xổ số

Milestone này là `EXPLORING`, sớm nhất sau một deterministic social minigame đã chứng minh invite → play → rematch. Không được kéo vào Phase 0 hoặc coi là soft-launch commitment chỉ vì spec đã chi tiết.

### LOTO-001 — Legal/store/age-rating preflight

**Trạng thái:** boundary `ACCEPTED`, evidence `NOT STARTED`

- review luật tại từng market với counsel phù hợp;
- Apple/Google policy, IARC/age-rating và App Review notes;
- tên/copy/visual lint: không lô đề, xổ số thật, odds, ticket thật, jackpot, cash-out;
- market eligibility + remote kill switch;
- review lại trước mọi material change về reward/monetization.

**Gate:** không mở internal reward hoặc public cohort nếu thiếu signed evidence. Spec/ADR không thay legal opinion.

### LOTO-002 — Zero-reward fun và accessibility proof

**Trạng thái:** `SPEC READY`, prototype `NOT STARTED`

- scripted MC call, one free equal-opportunity card, mark/auto-mark và `HÔ!`;
- caption/số lớn/repeat local audio/reduced motion;
- nhiều người đồng thắng, không claim race;
- `Nhịp Rộn`/emote/pet reaction chỉ cosmetic;
- test rematch khi reward bằng `0`.

**Gate:** người mới hiểu sau một lượt thử, tự chơi lại/cùng hô và không gọi trải nghiệm là “đánh bạc giả”.

### LOTO-003 — `SocialActivities` module + authoritative round

**Trạng thái:** `NOT STARTED`

- module README/boundary trước code;
- versioned ruleset + config validator;
- `QueueOpen → Seating → CardLocked → Calling → Resolution → Celebration`;
- server card/draw/pattern/result, RNG/clock/ID qua port;
- commit/audit, idempotent claim/snapshot/reconnect/late spectator;
- property/fairness test và protocol size/rate/version budget.

### LOTO-004 — Booth, MC call pack và Room social UX

**Trạng thái:** `NOT STARTED`

- prefab-authored booth/card/MC/result/rematch; không runtime-generated hierarchy;
- call pack Localization Table theo map/NPC voice metadata;
- cultural/native review, không nhại accent/stereotype;
- Room chat/emote dùng canonical channel + block/mute/report;
- no UGC MC voice/text trong v1.

**Hook vui:** nhiều người cùng đủ pattern tạo màn “đồng thanh”; đèn lồng/trống/khán giả/pet phản ứng theo Nhịp Rộn nhưng không đổi draw hoặc reward.

### LOTO-005 — Chance-neutral reward và quest boundary

**Trạng thái:** `NOT STARTED`

- fixed first-completed-round/ngày hoặc deterministic participation milestone;
- thắng/thua/card/draw/claim speed không thay reward có giá trị;
- no buy-in, stake, paid card/reroll/odds, trade/gift/cash-out/prize thật;
- Economy ledger idempotent + daily source budget;
- Quest chỉ yêu cầu tham gia/hoàn thành round, không yêu cầu “trúng N lần”.

**Gate:** static dependency/config test fail nếu paid value đi vào join/card/draw hoặc chance đi vào value-reward condition.

### LOTO-006 — Online, cost, safety và staged rollout

**Trạng thái:** `NOT STARTED`

- internal no-reward → creator opt-in → percentage market cohort;
- 20/80/150 ms RTT, jitter và 1–3% loss; reconnect không reroll/lose completion;
- instance cap/admission/idle close; CPU/round-minute, snapshot/event bytes;
- reward anomaly/report/cancel/reconnect alert và kill-switch rehearsal;
- rollback không refund vì tuyệt đối không có buy-in.

## 12. Những thứ cố ý chưa làm

| Feature | Lý do defer | Gate mở lại |
|---|---|---|
| Mega world chat thật | spam/fan-out/moderation/cost | không có kế hoạch; Kênh Làng cohort thay thế |
| Stranger/offline free-text DM | harassment/retention/support | online friend DM + preset postcard safety proof |
| Public voice chat | safety/storage/ops cực lớn | ADR riêng, không launch assumption |
| Public Home Party directory | capacity/moderation/popularity pressure | direct invite + async visit data |
| Co-decorate | grief/conflict/audit | stable revision/undo/recovery + temporary role proof |
| Free-text guestbook | moderation/evidence/PII | preset sticker/card proof |
| Home like ranking/reward | bot/pay-to-display pressure | chỉ cân nhắc curated showcase không reward |
| Mystery/gacha egg | legal/odds/economy | separate ADR; deterministic starter proof trước |
| Breeding/pet trading | scope/economy/RMT | retention + anti-abuse + content throughput |
| Combat/stat pet | pay-to-win/simulation scope | separate combat aggregate/ADR, không reuse follower |
| Pet hunger/death | FOMO/punishment | không thuộc product direction hiện tại |
| Marriage/lễ cưới | pressure/scope | Tri Kỷ safety/retention data trước |
| Crew/guild | moderation/ops/content | Friends/Party/Tri Kỷ loop đã khỏe |
| Lô đề/xổ số thật hoặc dùng kết quả thật | pháp lý/rating/harm/brand | không thuộc product direction; Lô Tô Hội Làng thay thế |
| Mua vé/card/lượt/reroll/odds Lô Tô | tạo consideration + paid chance | bị cấm bởi ADR-0014; muốn đổi phải ADR mới + legal/store review |
| Jackpot/prize thật/cash-out/trade reward | gambling/RMT/fraud/ops | không có kế hoạch |
| UGC làm MC Lô Tô | harassment/copyright/moderation/audio cost | authored NPC pack proof trước; ADR/spec riêng nếu mở |

## 13. Cross-feature “fun test” — phải tự vui trước quest/reward

Mỗi slice chỉ được promote nếu tạo được một khoảnh khắc người chơi tự muốn lặp lại dù reward bằng 0:

| Slice | Khoảnh khắc proof |
|---|---|
| Chat | một câu hỏi/rủ chơi dẫn tới party thật, không phải spam feed |
| Loa Làng | một broadcast giúp đủ nhóm hoặc kéo khách tới nhà mà người nhận không thấy bị làm phiền |
| Home editor | người chơi nhìn căn phòng và nói “đúng là nhà mình”, không chỉ đặt đủ objective |
| Home visit | hai người tự ngồi/radio/chụp ảnh mà không cần quest ép |
| Pet hatch | người chơi muốn quay/chụp khoảnh khắc nở |
| Pet follow | pet làm chuyến đi có cảm xúc hơn nhưng không cản đường |
| Tri Kỷ | kỷ niệm chung đáng nhớ, không phải thanh điểm cần cày |
| Lô Tô Hội Làng | cả bàn muốn cùng `HÔ!`/emote/rematch khi reward bằng `0`, không vì jackpot |

## 14. Definition of Ready trước khi bắt đầu code một task

- task thuộc phase hiện tại hoặc foundation seam được duyệt;
- owner spec/ADR Accepted hoặc Review đủ rule;
- state machine/authority/config/API/event/failure/telemetry/test rõ;
- UX golden flow và error matrix có;
- text/asset ID không hard-code; localization/art brief owner rõ;
- privacy/moderation/economy implications đã review;
- chance-based activity có legal/store/age-rating preflight và ADR-0014 invariant test;
- user đã cho phép nếu cần mở Unity/import/compile/test/build/provider;
- feature flag/kill switch/rollback được định nghĩa.

## 15. Definition of Done — không báo xong sớm

- Domain/Application unit tests + integration/reconnect/abuse cases;
- prefab-authored UI, safe-area/keyboard/text-scale/reduced-motion QA;
- backend idempotency, expected revision, retention/migration/rollback;
- server authority và no-client-trust validation;
- telemetry/dashboard/alert và cost driver đo được;
- target-device/network profile evidence;
- docs/spec/ADR/CURRENT/changelog cùng change set;
- Google Docs mirror `SYNCED` hoặc CURRENT ghi `SYNC PENDING`;
- Unity/client/Linux/server evidence do user/CI thật sự chạy; nếu chưa, giữ `PENDING USER-RUN/CI`.

## 16. Next actionable package khi Phase 2 được mở

Không bắt đầu bằng World chat, Loa, full Home hay nhiều pet. Package đầu hợp lý:

1. clickable social shell + five-user test;
2. Social relationship typed IDs/state + block/privacy policy suite;
3. Chat V2 canonical channel descriptor;
4. one Zone + one Party channel với fake/internal delivery, history cursor nhỏ;
5. online friend DM disabled-by-default trong internal cohort;
6. HomeGate fake destination để test invite/return, chưa full nhà.

Chỉ sau package này có evidence mới mở Home editor, starter egg hoặc Kênh Làng. Lô Tô còn phải chờ deterministic social-minigame proof, zero-reward fun test và legal/platform gate riêng; không thuộc package Phase 2 đầu.
