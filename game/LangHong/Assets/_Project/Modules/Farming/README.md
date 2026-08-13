# Farming module

**Trạng thái:** Phase 0 bounded pure-domain foundation  
**Owner:** Farming  
**Canonical spec:** [Local farm vertical slice](../../../../../../docs/features/farming/local-farm-vertical-slice.md)

## Trách nhiệm và non-goals

- Sở hữu crop definition, plot state, trusted elapsed-time progression, care credit và harvest transition.
- Không sở hữu movement/scene, inventory ledger, quest definition, UI, clock implementation hoặc provider SDK.
- Foundation hiện tại chỉ là pure C#; không tạo plot prefab/UI/runtime hierarchy.

## Public API và authority

- `CropGrowthEngine.Plant/Water/Inspect/Harvest` là deterministic transition trên immutable state.
- Production adapter phải cấp trusted Unix time, expected version, idempotency và transaction inventory/economy.
- Local proof được dùng local clock/save versioned nhưng không grant economy online.
- `CropHarvestedV1` typed event/adapter theo ADR-0010 chưa implement; LiveOpsProgression không được đọc plot state trực tiếp.

## Config, persistence và test

- `CropGrowthDefinition`: ID/version, stage offsets, base yield và expected care; tất cả từ validated catalog/ruleset.
- `CropQualityRules` và `CropCareRules`: threshold/window data-driven.
- Save/backend schema, ScriptableObject mirror, Presentation và Infrastructure chưa implement.
- Pure test source phủ plant/stage/care/harvest/clock regression. Unity compile/EditMode/PlayMode/backend evidence `PENDING USER-RUN/CI`.
