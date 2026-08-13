# Solo PvE common-monster zone — nhịp chiến đấu ngoài đời sống

**Owner:** Combat; phối hợp World, Narrative, LiveOpsProgression và InventoryEconomy  
**Trạng thái:** Accepted — architecture/content proof; implementation deferred sau combat local gate  
**Phase:** Foundation seam hiện tại; optional solo proof sau Phase 1 local combat  
**Module:** Combat  
**ADR liên quan:** [ADR-0009](../../adr/ADR-0009-zone-scene-addressables-and-server-topology.md), [ADR-0010](../../adr/ADR-0010-event-fed-quest-objective-projection.md)  
**Canonical owner cho:** common-monster encounter scope, simulation/AI boundary, quest/reward/social topology và implementation estimate  
**Last reviewed:** 2026-08-13

## 1. Vấn đề và kết quả mong muốn

Người chơi cần một hoạt động chủ động, khám phá và nhập vai giữa lúc farm chờ hoặc sau khi câu cá; creature asset hiện có cũng cần một lane gameplay hợp lý. PvE đầu tiên phải giống một chuyến đi ngắn trong life-sim: NPC giao lý do, player vào một khu nhỏ, đọc telegraph của quái thường, thu vật liệu có ích và quay về thấy một thay đổi—không phải dungeon/boss/MMO grind.

Proof thành công khi một người mới hoàn thành quest quái thường 5–8 phút, phân biệt ba archetype bằng chuyển động/cue, hiểu vì sao chúng xuất hiện và muốn thử lại ít nhất một encounter; farm/hub không phải sync quái realtime.

## 2. Non-goals

- Không boss/miniboss, raid, open-world respawn farm, loot rarity treadmill, gear-score hoặc daily kill quota ở proof đầu.
- Không spawn quái trên farm chính hoặc public hub; không ép cozy player đánh để mở main story/farm/fishing.
- Không co-op/network sync trước solo/local feel gate.
- Không tái sử dụng nguyên aggregate ranked 1v1 nếu nó làm AI/encounter dính match rule; chia sẻ combat primitives/rules nhưng aggregate PvE riêng.
- Không lấy hit/damage/drop từ Animator event, sprite frame hoặc NavMesh/Rigidbody2D authority.

## 3. Player flow

Nhận request từ NPC/Bản Tin → xem threat hint + recommended supplies → vào `PvE Activity` zone instanced → encounter 2–4 cụm nhỏ → đọc telegraph, né/đánh/kiểm soát khoảng cách → common monster `Dispersed` thay vì gore/death → nhận encounter result → quay hub/NPC → material/quest contribution được trusted grant → relay/đường/bến có authored reaction.

Proof map là **Trạm Tiếp Sóng Bờ Kênh**: một vòng 5–8 phút, ba common archetype, không boss. Có checkpoint trước encounter cuối; thoát giữa chừng không mất item đã sở hữu nhưng chưa grant drop chưa xác minh.

## 4. Rule và edge case

### 4.1 Ba common archetype đầu

| Archetype | Combat lesson | Telegraph | Không dùng |
|---|---|---|---|
| `Cục Nhiễu` | spacing + punish sau nhảy | nén người, nháy hai nhịp rồi hop | random teleport/chain stun |
| `Bóng Rơm Lạc Nhịp` | né charge có hướng | rơm nghiêng, bụi kéo thành vệt | tracking quay đầu vô lý |
| `Đom Đóm Rè` | ưu tiên mục tiêu + vùng nguy hiểm | vòng sáng tụ lại rồi pulse | projectile ngoài màn hình/flash chói |

Mỗi archetype có một locomotion, một primary action, một hurt/stagger và một disperse; không thêm elemental/status tree ở proof.

### 4.2 Encounter state

`Preparing → Active(wave/group) → Cleared | Failed | Abandoned`. Enemy state tối thiểu `Spawn → Aware → Telegraph → Commit → Recover → Stagger → Dispersed`. AI quyết định từ tick state + deterministic policy/config; Presentation chỉ render.

- Player fail: quay checkpoint, giữ story progress trước encounter; không mất currency/gear.
- Enemy mắc path: bounded recovery/return anchor; quá ngưỡng encounter fail-safe + telemetry, không grant kill giả.
- Player kéo enemy khỏi arena: leash theo authored bounds, không chase xuyên zone.
- Drop chỉ tạo từ signed encounter result; per-enemy visual pickup là presentation/pending receipt.
- Quest đếm `PveEncounterClearedV1` hoặc archetype contribution đã trusted, không đếm animation death local.

## 5. Authority và trust boundary

- Local proof dùng in-process authoritative host chạy cùng pure Combat Domain/Application seam; không grant production economy.
- Online solo/party sau này: Activity server sở hữu tick, AI, spawn, hit, damage, cooldown, enemy state và encounter result.
- Client gửi input/intent, predict player movement/attack; remote enemy interpolate, telegraph có presentation lead budget.
- Meta backend xác minh signed result rồi grant material/quest/reward idempotently.
- Không tin từ client: enemy count/HP, kill, drop, clear time, damage dealt, quest amount hoặc reward.

## 6. Data và config

| Field/ID | Owner | Source | Version/migration | Tunable? |
|---|---|---|---|---|
| encounter/arena/spawn group | Combat/World | PvE ruleset + zone manifest | versioned | có |
| enemy archetype/stats/action policy | Combat | enemy ruleset | ruleset/AI version | có |
| quest metric/subject | LiveOpsProgression adapter | typed event catalog | contract version | có |
| material/drop table/reward cap | InventoryEconomy | authoritative loot rules | economy version | có |
| lore/name/hint/dialogue | Narrative/Localization | field guide + String Table | content version | có |
| sprite/animation/VFX/audio | Presentation | Addressables/provenance manifest | content version | cosmetic |

Damage, HP, speed, aggro, leash, spawn, drop và cooldown không hard-code. Server ruleset không reference sprites/Animator/VFX.

## 7. Module/API/event

- Combat Domain dự kiến: `PveEncounterState`, `EnemyState`, `EnemyArchetypeDefinition`, deterministic `EnemyPolicy`, hit/action primitives chia sẻ có kiểm soát với 1v1.
- Application: `StartPveEncounter`, `SubmitPveInput`, `AdvancePveTick`, `AbandonPveEncounter`, `FinalizePveResult`.
- Typed events: `PveEncounterStartedV1`, `EnemyDispersedV1`, `PveEncounterClearedV1`, `PveEncounterFailedV1`.
- World chỉ load zone/arena/spawn; Narrative chỉ dẫn lý do/phản ứng; Quest project event; Economy grant result. Không module nào đọc internal enemy collection.
- Co-op transport là adapter sau gate; không đưa FishNet/Fusion type vào Domain/Application.

## 8. UI/UX

- Author trong Editor: entrance/NPC prompt, arena bounds, enemy telegraph/VFX, player HP/ability HUD tái dùng hợp lý, threat hint, result/retry/leave.
- Không phủ quest arrow trên từng enemy; encounter dùng arena readability và count/progress gọn.
- Telegraph có shape/silhouette/audio, không chỉ màu; reduced flash, haptic off và low-end VFX profile.
- Mobile encounter giới hạn số entity/FX theo profiler; quái ngoài camera không attack bằng cue không thể đọc.
- Lore xuất hiện qua NPC, field-guide card và môi trường; không lore dump giữa combat.

## 9. Online, failure và reconnect

- Prototype local không cần server/cloud cost.
- Co-op chỉ mở sau solo gate; activity room 1–4 người, không persistent world process. Chi phí scale theo **room-minutes/CCU activity**, không theo tổng farm/NPC.
- Reconnect online dùng encounter/session ID + short state snapshot; quá TTL trả fail-soft/abandon, không tự grant.
- Duplicate finalize/result dùng idempotency; result signature/ruleset/host instance/correlation ID.
- Abuse: AFK contribution threshold, impossible DPS/input, bot repeat and reward/day cap; không thưởng theo last-hit để tránh tranh quái.

## 10. Telemetry, chi phí và ước lượng solo

### Câu hỏi/metric

- first-clear, fail reason, damage taken, telegraph reaction, time/encounter, retry, archetype confusion, return-to-farm/fishing và quest comprehension.
- Content gate: mỗi archetype phải tạo đủ behavior/readability từ một action set nhỏ; không thêm quái nếu asset+AI+VFX+test throughput không đạt.

### Ước lượng sau khi movement + local combat foundation đã ổn

| Scope | Ước lượng một người full-time | Ghi chú |
|---|---:|---|
| Architecture/ruleset/test fixtures | 2–4 ngày | phần lớn đã được spec/boundary chuẩn bị |
| 1 enemy graybox + 1 arena + 1 quest không reward production | 5–10 ngày làm việc | dùng placeholder/asset sẵn, chưa polish |
| 3 archetype + lore/quest/drop cap/UI/audio/VFX + local polish | khoảng 3–6 tuần | art/animation sửa nhiều có thể tăng đáng kể |
| Co-op 2–4 + Activity server/reconnect/load/abuse | thêm khoảng 4–8+ tuần | chỉ sau solo gate; chưa gồm provider approval/store release |

Đây là range planning, không deadline. Không boss giúp giảm AI/content/VFX/test đáng kể; public MMO enemy world sẽ làm scope và chi phí lớn hơn nhiều nên bị loại.

## 11. Test và acceptance criteria

- [ ] Pure deterministic AI/encounter trace: cùng ruleset/seed/input cho cùng result/checksum.
- [ ] Ba archetype có telegraph/recover/counterplay phân biệt; không attack không đọc được.
- [ ] Một common-monster quest 5–8 phút nối NPC → zone → encounter → NPC/world payoff.
- [ ] Local player fail/abandon/retry không dupe drop/quest và không mất economy ngoài ruleset.
- [ ] Mobile entity/VFX/frame/GC budget pass; no offscreen unfair hit.
- [ ] Main story/farm/fishing không yêu cầu combat difficulty/win; assist profile hợp lệ cho quest.
- [ ] Trước co-op: 20/80/150 ms, jitter/loss, reconnect, AFK/reward/load/soak pass trên Activity workload.

Toàn bộ runtime/art/Unity/network/backend evidence hiện `PENDING USER-RUN/CI`; status chỉ là architecture/content proof.

## 12. Rollout

`pve.common_monsters.local_dev`: one enemy graybox → 3-archetype internal proof → optional creator test. Chỉ sau local combat feel/art throughput gate mới scheduling implementation. Co-op, economy reward và public activity là ba flag riêng; kill switch tắt reward/entry nhưng giữ quest-safe alternate path.

## 13. Docs phải cập nhật khi merge

- [x] GDD/world lore/module boundary/feature index/CURRENT/changelog
- [ ] Combat/PvE module code + README/ruleset/contracts khi implement
- [ ] Manual Unity authoring/network runbook khi có artifact
- [ ] Google Docs — `SYNC PENDING`
- [x] Static validation pass sau change set

## 14. Reference intent

- [Stardew Valley official overview](https://www.stardewvalley.net/about/) chỉ được dùng làm bằng chứng rằng farming, mining/combat, fishing, foraging và quan hệ có thể cùng phục vụ một country-life RPG; Làng Hóng không copy mine layout, monster, combat rule hoặc asset.
- “Genshin-like” trong scope này chỉ có nghĩa NPC hiện diện trong world, interaction/quest state đọc được và objective dẫn về gameplay; không copy quest, UI, map, nhân vật hoặc cinematic structure.
