# Networking và Dedicated Server

**Status:** Proposed, phải qua Phase 0 spike  
**Ưu tiên:** cảm giác combat > tiện tích hợp vendor

## 1. Baseline đề xuất

- FishNet pinned version sau benchmark.
- Tugboat/LiteNetLib UDP cho Android/iOS/desktop.
- Linux Unity Dedicated Server container.
- Combat fixed simulation 60 Hz.
- Client prediction/reconciliation cho local fighter; interpolation cho remote state.
- Server authoritative hit, state, timer và result.
- Edgegap on-demand ở public test; local Docker/single VM ở internal.

FishNet được chọn tạm thời vì có prediction replicate/reconcile, dedicated server, UDP mobile và scene stacking để nhiều arena tách biệt trong một server process. Không coi lựa chọn là vĩnh viễn trước spike.

## 2. Vì sao không khóa NGO ngay

Netcode for GameObjects tích hợp Unity/UGS tốt nhưng tài liệu chính thức xác nhận chỉ có client anticipation, không có full prediction/reconciliation/rollback hoàn chỉnh. Tự viết toàn bộ lớp đó cho fighting game là rủi ro lịch và chất lượng lớn.

NGO vẫn là phương án fallback nếu:

- combat chuyển sang nhịp chậm không cần rollback;
- team có chuyên gia networking tự xây prediction;
- lợi ích tích hợp MPS vượt chi phí kỹ thuật đã đo.

## 3. Photon Fusion fallback

Photon Fusion có prediction, rollback/resimulation và lag compensation mature hơn. Chuyển sang Fusion nếu FishNet spike không đạt correction/latency/time-to-build gate.

Trade-off:

- Photon Cloud tính CCU/bandwidth;
- Server Mode vẫn cần dedicated Unity build do mình host;
- vendor lock-in lớn hơn;
- tài liệu Photon lưu ý dedicated server là full Unity instance/session, có thể tăng cost nếu không pack được match.

## 4. Simulation contract

Pure simulation API mẫu:

```text
MatchState Step(MatchState previous, InputFrame[] inputs, Ruleset rules, Tick tick)
```

Không đọc `Time`, `Random`, Transform, Animator hoặc Rigidbody. State dùng integer/fixed-point đã định đơn vị:

- position: integer sub-pixel/grid unit;
- velocity: unit/tick;
- time: tick;
- angle/facing: enum hoặc fixed representation;
- damage/meter: integer.

Mọi random có seed từ server và sequence ổn định.

## 5. Tick và replication

- Simulation: 60 Hz cho combat.
- Input gửi theo tick, packed bitfield; bundle một vài tick gần nhất để chịu packet loss.
- Server broadcast state delta/snapshot ban đầu mục tiêu 20–30 Hz; tune bằng bandwidth/correction test.
- Local player dự đoán ngay; khi authoritative state lệch, rewind/replay input chưa acknowledge rồi smooth presentation correction.
- Remote player render trễ một interpolation buffer nhỏ; không extrapolate vô hạn.
- Event VFX/audio có event ID/tick để không phát trùng sau resimulation.

Không hard-code các số production: đặt trong `NetworkTuning` versioned; giá trị trên chỉ là starting target.

## 6. Hit và rollback

- Hitbox/hurtbox là data theo tick/frame, không phụ thuộc Animator event.
- Server quyết định collision theo simulation state.
- Nếu dùng lag compensation, giới hạn rewind window và clamp latency; không cho client khai timestamp tùy ý.
- Command chứa input, không chứa target hit.
- Replay buffer giữ input/state hash tối thiểu đủ investigate desync/cheat và spectator clip ngắn.

## 7. Scene/match packing

Phase 0 đo hai topology:

1. Một server process/match: đơn giản, isolate tốt, tốn RAM/cold start.
2. Một process chứa nhiều stacked arena: rẻ hơn, cần quota/cleanup/isolation chặt.

Với stacked arena:

- mỗi match có scene/physics/state riêng;
- observer chỉ nhận object đúng arena;
- crash process ảnh hưởng nhiều match, nên đặt max arenas dựa trên SLO;
- không reuse mutable static state;
- cleanup test sau 1.000 vòng create/end.

Không chốt packing density trước profiler. Target ban đầu để test: 8/16/32 arena mỗi process.

## 8. Public community

Community không cần 60 Hz:

- server authority movement/interact ở tick thấp hơn;
- snapshot/interest management 10–15 Hz starting target;
- chỉ replicate người/đồ trong zone/interest;
- cosmetic emote event có rate limit và có thể unreliable;
- shard 20–30 người trước, tăng sau load test.

Tách process pool combat và community; không để peak hub làm giật ranked.

## 9. Kết nối và session

Luồng public match:

1. Client authenticate PlayFab và nhận player/entity token theo contract của Identity adapter.
2. Party/match ticket gửi tới trusted matchmaking path.
3. Allocator chọn region/container.
4. Backend cấp assignment + signed short-lived connect token.
5. FishNet authenticator xác thực token trước spawn.
6. Server load ruleset/version, ready rồi nhận input.
7. Kết thúc: server submit result idempotent, client chỉ poll/read.

Client không gọi Edgegap deployment API hoặc biết provider credential.

## 10. Reconnect và disconnect

- Combat ranked: grace ngắn; server giữ slot/state, input neutral theo rule; quá hạn xử lý forfeit.
- Casual: bot/neutral hoặc end-no-contest theo thời điểm.
- Community: reconnect vào shard nếu reservation còn; nếu full, router chọn shard gần party.
- Server shutdown: drain, không nhận match mới, hoàn tất hoặc migrate theo mode.
- Mobile background phải được coi là disconnect có thể xảy ra, không edge case.

## 11. Phase 0 network spike gate

Prototype cùng một combat slice trên FishNet; Photon Fusion là challenger tối thiểu đủ so sánh.

Execution artifacts: [feature spec](../features/combat/realtime-1v1-vertical-slice.md), [machine-readable benchmark plan](../../config/benchmarks/realtime-1v1-phase0.json) và [scorecard](../templates/realtime-network-benchmark-scorecard.md). Plan còn `proposed`; package/license/threshold phải được lock và người dùng cho phép trước khi cài/chạy.

Test matrix:

- 0 ms local baseline và 20/80/150 ms RTT;
- jitter 0/10/30 ms;
- packet loss 0/1/3%;
- Android mid-range + PC;
- 2, 16 và 64 simulated concurrent players/server process;
- 30 phút soak và 1.000 lifecycle match.

Pass gate:

- input-to-local-feedback không chờ RTT;
- không desync permanent;
- correction nhìn thấy dưới ngưỡng tester chấp nhận ở 80 ms/1% loss và không phá control ở 150 ms;
- server 60 Hz không miss tick p99 ở packing target;
- memory không tăng sau repeated match lifecycle;
- implementation không xuyên thủng Domain/Application boundary;
- cost/1.000 match nằm trong budget Phase 1.

Nếu cả hai fail, giảm scope/move complexity trước khi viết networking framework thứ ba.
