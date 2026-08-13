# Overworld foundation — di chuyển, zone và ngày–đêm

**Owner:** World module  
**Trạng thái:** Accepted — foundation slice  
**Phase:** Phase 0 foundation; authored content mở dần theo phase  
**Module:** World  
**ADR liên quan:** [ADR-0001](../../adr/ADR-0001-modular-monolith-and-boundaries.md), [ADR-0009](../../adr/ADR-0009-zone-scene-addressables-and-server-topology.md)  
**Canonical owner cho:** deterministic overworld movement, shared world clock, zone transition contract và local/server seam  
**Last reviewed:** 2026-08-13

## 1. Vấn đề và kết quả mong muốn

Người chơi cần điều khiển nhân vật trực tiếp trong thế giới 2D 3/4, đi giữa các khu và cảm nhận nhịp ngày–đêm. Foundation phải chạy local ngay, không cloud, nhưng cùng logic có thể được dedicated server sở hữu sau này. Kết quả đầu tiên là một authored test zone nơi nhân vật di chuyển mượt bằng Input System, clock đổi phase và zone có thể load/unload qua Addressables.

Tham chiếu Stardew Valley/Chef RPG chỉ định hướng về nhịp khám phá trực tiếp, composition dễ đọc và không khí giàu ánh sáng; không sao chép map, asset, nhân vật hoặc mechanic cụ thể.

## 2. Non-goals

- Không implement fishing minigame, farm economy, NPC schedule, weather simulation hoặc PvE combat trong foundation này; future NPC presence contract phải theo [NPC interaction spec](../narrative/npc-interaction-and-quest-presence.md).
- Không xây full scene/map/prefab bằng code; content được author trong Unity Editor từ asset có quyền.
- Không thêm FishNet/Fusion, cloud allocation hoặc public shard khi benchmark chưa pass.
- Không dùng Rigidbody2D Dynamic/Animator event làm movement authority.
- Không đồng nhất visual day/night với farm growth time: crop/animal persistence dùng trusted UTC/backend riêng.

## 3. Player flow

Bootstrap → load zone theo `ZoneId` → spawn ở typed `SpawnPointId` → input Move → simulation fixed tick cập nhật vị trí/facing/time → presentation render avatar/lighting → interact với cổng → load destination additive → unload zone cũ → tiếp tục điều khiển. Load fail/cancel trả người chơi về zone cũ và hiển thị retry/exit.

## 4. Rule và edge case

| Tình huống | Rule | Phản hồi người chơi |
|---|---|---|
| Input chéo/analog | chuẩn hóa bằng fixed-point integer, không vượt max step/tick | tốc độ không tăng khi đi chéo |
| Ra ngoài bounds foundation | Domain clamp theo config zone | avatar dừng ở biên; collision authored bổ sung sau |
| Load zone fail | destination không thay current lease | loading overlay báo lỗi + Retry/Về khu an toàn |
| Cancel giữa load | loader dọn handle vừa load và giữ current zone | overlay đóng hoặc về state trước |
| Qua nửa đêm | tăng `DayIndex`, wrap `MinuteOfDay` | lighting/ambient chuyển liên tục |
| Reconnect online | server snapshot thắng client prediction | fade/reconcile; không nhận client position/time làm truth |
| Farm offline nhiều giờ | trusted UTC tính tăng trưởng, không dùng số ngày visual client | inbox/sync state giải thích thay đổi |

## 5. Authority và trust boundary

- Client gửi intent: sequence/tick, trục Move và yêu cầu travel tới cổng/zone hợp lệ.
- Server xác minh: input rate, speed, transition, reservation/privacy/capacity và ruleset version.
- Server quyết định: position/time/zone authoritative khi online; activity/combat có authority riêng theo ADR-0009.
- Client được predict: local locomotion ngắn và cosmetic day/night interpolation.
- Dữ liệu không bao giờ tin từ client: teleport result, destination shard, crop elapsed time, reward, enemy state hoặc saved position mutation.
- Local mode: in-process application host là authority tạm thời; save vẫn versioned để migrate lên backend.

## 6. Data và config

| Field/ID | Owner | Source | Version/migration | Tunable? |
|---|---|---|---|---|
| `ZoneId`, `SpawnPointId`, zone kind | World Contracts | catalog/ruleset | alias + manifest migration khi rename | không remote rename |
| step/tick, bounds, tick rate, catch-up budget | World Domain/Presentation profile | typed ScriptableObject + server ruleset | profile version | có |
| minutes/day, ticks/game-minute, phase boundaries | World Domain | ruleset/profile | profile version | có |
| scene AssetReference | World Infrastructure | `ZoneCatalogAsset` | Addressables catalog/release manifest | build-time |
| lighting color/intensity curve | World Presentation | `DayNightVisualProfileSO` | content version | có, cosmetic |
| crop/animal timestamps | Farming/backend | trusted UTC persistence | save schema migration | server only |

Không hard-code scene path, movement speed, phase time, PPU, color hoặc asset reference trong MonoBehaviour.

## 7. Module/API/event

- Application command/query: `AdvanceWorldTickHandler`, `ZoneTransitionCoordinator`.
- Domain model: `WorldSimulation`, `WorldSnapshot`, `WorldTimeState`, validated configs.
- Contracts: `WorldInputFrameV1`, `WorldStateFrameV1`, `ZoneId`, `SpawnPointId`, `ZoneTransitionRequestV1`.
- External adapter: `IZoneContentLoader`; client implementation dùng Addressables, transport/server implementation thêm sau.
- Dependency mới: không có package mới; dùng Addressables/Input System/URP 2D đã pin.
- Event dự kiến: `world_tick_sampled`, `zone_transition_started/succeeded/failed`, `world_day_phase_changed`.

## 8. UI/UX

- Prefab/scene cần author trong Editor: Bootstrap loading overlay, top-down player prefab, Pixel Perfect Camera, Global Light 2D, test zone, spawn/gate marker và error modal.
- Loading có progress/cancel/retry; empty catalog và version mismatch có safe fallback.
- Landscape mobile: virtual stick/action cluster theo input map chung; safe area và touch target tối thiểu theo GDD.
- Reduced-flash làm dịu transition dusk/night/lightning; lighting không được làm mất silhouette nhân vật.
- Không dựng UI hierarchy runtime.

## 9. Online, failure và reconnect

- Mỗi transition có correlation/idempotency key; timeout/retry chỉ cho operation idempotent.
- Disconnect giữ input buffer ngắn, freeze action nguy hiểm và thử resume reservation; hết grace về safe zone.
- Catalog/ruleset/protocol mismatch chặn join và yêu cầu update, không cố load scene khác version.
- Rate limit travel intent; signed reservation + privacy/capacity check khi đi tới bạn/party.
- Client không tự chọn shard ID hoặc gửi tọa độ spawn tùy ý.

## 10. Telemetry và chi phí

- Câu hỏi sản phẩm: người chơi di chuyển/khám phá có mượt không; zone nào load lâu; phase nào làm giảm readability?
- Metric: tick debt, reconciliation distance, transition duration/failure, loaded memory, zone dwell time, day-phase contrast QA.
- Cost driver: community/activity CCU, snapshot bandwidth, Addressables CDN egress/cache miss, process memory và idle room minutes.
- Alert/SLO production sẽ khóa sau benchmark; local foundation không gọi dịch vụ tính phí.

## 11. Test và acceptance criteria

- [ ] Same state/input/config cho cùng snapshot; input chéo không vượt max step.
- [ ] Bounds, tick rollover, midnight và bốn day phase được unit test.
- [ ] Transition load-before-unload; fail/cancel giữ current zone; handle không leak.
- [ ] Authored prefab/scene validation không có runtime-built UI hoặc duplicate persistent root.
- [ ] Addressables Bootstrap → test zone → Bootstrap PlayMode test pass.
- [ ] 60 FPS target device, pixel/readability noon–night–rain và profiler budget pass.
- [ ] Online profile 20/80/150 ms + jitter + 1–3% loss pass trước public rollout.
- [ ] Linux server build không reference Presentation/Addressables content.

Unity/PlayMode/device/Linux/network evidence hiện `PENDING USER-RUN`.

## 12. Rollout

Feature flag theo zone: dev local → internal authored test zone → creator alpha public district → percentage rollout. Kill switch chuyển travel về safe zone và tắt zone catalog entry; catalog/ruleset giữ bản trước để rollback.

## 13. Docs phải cập nhật khi merge

- [x] Module README
- [x] ADR, module boundary và feature index
- [x] GDD/CURRENT/changelog/manual runbook
- [ ] Google Docs — `SYNC PENDING`
- [ ] Static validation pass sau change set
