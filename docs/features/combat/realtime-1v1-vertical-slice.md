# Realtime 1v1 vertical slice

**Owner:** Combat + Network  
**Trạng thái:** Review  
**Phase:** Phase 0B spike → Phase 1 combat marketing slice  
**Module:** Combat  
**ADR liên quan:** [ADR-0001](../../adr/ADR-0001-modular-monolith-and-boundaries.md), [ADR-0002](../../adr/ADR-0002-realtime-network-baseline.md), [ADR-0005](../../adr/ADR-0005-monorepo-one-unity-project.md)  
**Canonical owner cho:** behavior, authority, failure và acceptance của cùng một 1v1 workload dùng để so network adapter  
**Last reviewed:** 2026-08-08

## 1. Vấn đề và kết quả mong muốn

Làng Hóng cần chứng minh combat 1v1 có local feedback tức thời nhưng kết quả vẫn do dedicated server quyết định. Slice phải tách simulation khỏi FishNet/Photon để lựa chọn vendor bằng evidence thay vì tutorial hoặc cảm giác chủ quan.

Kết quả mong muốn:

- cùng `InputFrameV1 -> pure Simulation -> StateFrameV1` chạy trên hai adapter;
- prediction/reconciliation/interpolation không xuyên Domain/Application;
- 60 Hz server, không permanent desync trong matrix đã khóa;
- Android mid-range vẫn 60 FPS mục tiêu;
- benchmark tạo đủ cost/complexity/quality evidence để chốt ADR-0002.

## 2. Non-goals

- Không chốt full moveset, balance, VFX, roster hoặc ranked economy.
- Không triển khai farm/social/fishing trong server combat.
- Không cho client-host quyết định hit/result.
- Không làm rollback fighter engine hoàn chỉnh trước khi movement/input slice qua gate.
- Không tự chạy benchmark khi người dùng chưa cho phép.

Skill/moveset/VFX không được định nghĩa trong network workload này; canonical behavior và presentation-event contract nằm tại [Combat skill và VFX system](skill-and-vfx-system.md).

## 3. Player flow

1. Client authenticated nhận signed, short-lived match assignment từ trusted backend.
2. Dedicated server xác minh token, build/protocol/ruleset và cấp entity slot.
3. Hai client gửi `InputFrameV1` theo tick; local client predict ngay.
4. Server validate input, advance pure simulation và phát `StateFrameV1`/event theo tick.
5. Client reconcile input chưa acknowledge; remote entity render qua interpolation buffer.
6. Disconnect giữ slot trong bounded grace; quá hạn áp dụng mode policy.
7. Server chốt result idempotently. Phase 0 không phát economy reward.

## 4. Rule và edge case

| Tình huống | Rule | Phản hồi người chơi |
|---|---|---|
| Duplicate sequence/tick | Ignore idempotently; không advance hai lần | Không phát feedback trùng |
| Input quá cũ/quá xa tương lai | Reject theo versioned tick window + metric | Client resync hoặc reconnect state |
| Axis ngoài contract | Reject frame; không clamp âm thầm | Không crash, log reason code |
| Unknown button bit | Reject/strip theo protocol policy đã khóa | Client-version error nếu lặp lại |
| Mất input ngắn | Bounded grace rồi neutral input; value nằm trong ruleset | Character không tự đánh/chạy vô hạn |
| Checksum mismatch | Snapshot/resync, record replay window | Smooth correction; không phát VFX lặp |
| Protocol/build không tương thích | Reject trước spawn | Localized update-required screen |
| Mobile background | Coi là disconnect có thể xảy ra | Reconnect countdown/grace rõ |
| Server drain | Không nhận match mới; hoàn tất hoặc no-contest theo mode | Thông báo và retry assignment |
| Integer overflow | Domain saturating arithmetic như shell hiện tại | Không wrap/teleport |

## 5. Authority và trust boundary

- Client gửi intent: movement/aim/button bitfield + tick/sequence.
- Server xác minh: identity/token, protocol, sequence/tick window, input rate, button mask, ruleset và entity ownership.
- Server quyết định: position/state authoritative, hit/damage/cooldown, round/result và mọi reward tương lai.
- Client được predict: local movement/presentation và cosmetic anticipation có thể rollback.
- Dữ liệu không bao giờ tin từ client: target hit, damage, position cuối, cooldown complete, win/result, reward.

## 6. Data và config

| Field/ID | Owner | Source | Version/migration | Tunable? |
|---|---|---|---|---|
| `InputFrameV1` | Combat.Contracts | [JSON Schema](../../../contracts/realtime/input-frame.schema.json) + C# DTO | Protocol V1; breaking change tạo V2 | Không live-tune |
| `StateFrameV1` | Combat.Contracts | [JSON Schema](../../../contracts/realtime/state-frame.schema.json) + C# DTO | Protocol V1; optional/new message trước break | Không live-tune |
| simulation tick | Combat server | `NetworkTuning`/ruleset version | Release manifest ghi version | Có, nhưng Phase 0 gate là 60 Hz |
| state send rate | Replication adapter | benchmark plan/ruleset | Versioned | Có; starting target 20 Hz |
| input/tick/reconnect windows | Server policy | `NetworkTuning` | Versioned; server owns | Có |
| acceleration/max speed/deceleration | Combat ruleset | `CombatSimulationConfig` adapter | Versioned ruleset | Có; không hard-code product value |
| feature flag | LiveOps/backend | `combat.online_1v1` | Cohort + kill switch | Có |

Wire payload budget ban đầu: `InputFrameV1 ≤ 24 bytes`, `StateFrameV1 ≤ 64 bytes` trước transport overhead cho 1v1 movement shell. Serializer thực tế phải đo và ghi scorecard; không suy diễn từ C# layout.

## 7. Module/API/event

- Application command: `AdvanceCombatTickHandler.Handle(current, first, second)` hiện có; network host về sau dùng batched validated input.
- Domain: `CombatSimulation.Step` + deterministic `CombatSnapshot.Checksum`.
- Contracts: `InputFrameV1`, `StateFrameV1`; event envelope/replay record chưa scaffold.
- External adapter: `FishNet/Tugboat` baseline và `Photon Fusion Server Mode` challenger, mỗi adapter nằm trong Infrastructure/Server assembly riêng.
- Dependency mới: chưa pin/cài package trước khi benchmark plan `locked` và người dùng chấp thuận.

## 8. UI/UX

- Prefab/scene cần author trong Editor: connection overlay, ready countdown, in-match HUD, reconnect state, result/no-contest, update-required.
- Loading/empty/error/retry/offline/disabled đều là authored prefab state; không tạo Canvas/Button runtime.
- Mobile landscape, safe area, touch target và configurable input layout.
- Prediction correction tác động transform presentation, không nhảy UI hoặc phát lặp audio/VFX.

## 9. Online, failure và reconnect

- Connect token short-lived, single assignment, consumed/idempotent; client không giữ provider credential.
- Retry chỉ ở assignment/query idempotent; không tự resend result mutation không có key.
- Reconnect dùng session/player/match binding; server snapshot + acknowledged input tick.
- Stale contract/ruleset trả typed reason; không cố parse “best effort” cho ranked.
- Per-session input rate limit, max future tick, malformed packet counter và disconnect escalation.
- Replay evidence dùng pseudonymous ID; không log token/chat/PII.

## 10. Telemetry và chi phí

- Câu hỏi: framework nào đạt feel/authority với engineering time và cost thấp nhất cho Phase 1?
- Metrics: input latency, tick p50/p95/p99, correction rate/magnitude, checksum mismatch, bandwidth, CPU/RAM/arena, reconnect, lifecycle leak, dev hours.
- Cost driver: CCU minutes, process packing, egress, Photon usage/license, Edgegap/provider allocation và engineer time.
- Alert/SLO Phase 0: permanent desync > 0, tick p99 > budget, memory tăng qua lifecycle, reconnect/result duplication.
- Machine-readable workload: [realtime-1v1-phase0.json](../../../config/benchmarks/realtime-1v1-phase0.json).

## 11. Test và acceptance criteria

### Evidence hiện có

- [x] Domain simulation không reference Unity/network/UI; asmdef static gate pass.
- [x] Deterministic movement/checksum EditMode baseline từng pass `4/4`.
- [x] Input/state V1 có C# DTO và JSON Schema parity cho movement shell.
- [x] Windows Bootstrap build + 5-second headless smoke từng pass.

### PENDING USER-RUN / implementation

- [ ] Benchmark plan chuyển `proposed -> locked`: package versions, license/cost và ba threshold còn null được điền.
- [ ] Linux DGS module/build pass; server dependency scan không kéo Presentation.
- [ ] FishNet adapter pass toàn bộ 36 network combinations, reconnect, lifecycle và soak.
- [ ] Fusion adapter pass cùng workload/build quality.
- [ ] Android mid-range 60 FPS target + thermal/profile capture.
- [ ] Server tick p99 ≤ 16.67 ms tại packing target đã chọn; permanent desync = 0.
- [ ] 80 ms/1% correction không phá feel; 150 ms/3% vẫn điều khiển được theo blind test.
- [ ] Result idempotency/reconnect không nhân đôi session/reward.
- [ ] Completed [network scorecard](../../templates/realtime-network-benchmark-scorecard.md) cho cả hai candidate và cập nhật ADR-0002.

## 12. Rollout

- Flags: `combat.local_training`, `combat.private_1v1`, `combat.online_1v1`, `combat.reward_enabled` tách riêng.
- Thứ tự: local/internal → private creator cohort → percentage casual; ranked/reward luôn off đến khi ADR/network/security gates pass.
- Kill switch tắt assignment mới; DGS đang chạy drain theo policy.
- Rollback adapter giữ nguyên simulation/contracts và previous compatible server image.

## 13. Docs phải cập nhật khi merge

- [ ] Combat module README và contract schema/C# parity.
- [ ] Benchmark plan/scorecard + ADR-0002.
- [ ] Network architecture nếu topology/tick/authority đổi.
- [ ] CURRENT evidence, blocker và next gate.
- [ ] Changelog/runbook/release manifest khi có artifact mới.
- [ ] Google Docs `SYNCED` hoặc CURRENT ghi `SYNC PENDING`.
- [ ] Static docs/repo validation pass; Unity/build/network test chỉ chạy theo manual execution gate.
