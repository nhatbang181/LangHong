# LiveOpsProgression module

**Trạng thái:** Phase 0 bounded objective-projection foundation  
**Owner:** LiveOpsProgression  
**Canonical spec:** [Quest và Request](../../../../../../docs/features/progression/quest-and-request-system.md)  
**Architecture:** [ADR-0010](../../../../../../docs/adr/ADR-0010-event-fed-quest-objective-projection.md)

## Trách nhiệm và non-goals

- Sở hữu quest/objective definition, immutable progress state và normalized contribution projection.
- Không đọc repository/entity nội bộ của Farming/Fishing/Combat/Social và không sở hữu inventory reward transaction.
- Không phải global `Manager`, event bus reflection/string hoặc dialogue/cutscene engine.

## Public API và authority

- `QuestProgressEngine.Apply` project signal vào active instance, cap target và complete khi mọi objective đạt.
- Typed source-event adapters, persistent inbox/dedup, activation/window và claim workflow thuộc Application/Infrastructure, chưa implement.
- Production backend xác minh source event và claim; client không gửi progress/reward đáng tin.
- Pure Domain không giữ danh sách event ID tăng vô hạn. Idempotency thuộc atomic inbox + expected-version commit ở Application/persistence theo ADR-0010.

## Config và test

- Definition/metric/subject/target là typed data; localization/icon/reward payload không nằm trong Domain.
- Pure test source phủ metric/subject matching, cap/completion và terminal no-op; inbox/dedup test chờ Application/persistence.
- Contracts/Application/persistence/UI/backend/Unity evidence `PENDING USER-RUN/CI`.
