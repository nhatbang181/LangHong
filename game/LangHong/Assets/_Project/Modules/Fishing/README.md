# Fishing module

**Trạng thái:** Phase 0 deterministic rules foundation  
**Owner:** Fishing  
**Canonical spec:** [Fishing mastery prototype](../../../../../../docs/features/fishing/fishing-mastery-prototype.md)

## Trách nhiệm và non-goals

- Sở hữu Kéo–Nhả fight state, fixed-integer tension/distance, grace/fail outcome và deterministic replay seam.
- Không sở hữu World clock/zone, quest, economy, UI/animation hoặc backend provider.
- Pure foundation bắt đầu ở phase Hooked; cast/bite/encounter catalog/presentation được thêm qua layer riêng.

## Public API và authority

- `FishingSimulation.Step` nhận immutable state, input và trusted deterministic fish-pressure frame.
- Production backend tạo seed/ruleset và replay/sanity-check trace trước reward.
- Local proof dùng scripted pressure và không cấp economy/leaderboard online.
- `FishCaughtV1`/trace/result contracts và ADR-0010 adapter chưa implement.

## Config và test

- Tất cả distance/tension/gain/grace/duration/pressure budget nằm trong `FishingSimulationConfig`.
- Không có fish ID, balance number, asset hoặc Unity type hard-code trong simulation.
- Pure test source phủ deterministic result, catch, line break, hook lost và grace reset. Unity compile/EditMode/feel/presentation/backend evidence `PENDING USER-RUN/CI`.
