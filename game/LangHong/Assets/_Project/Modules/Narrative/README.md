# Narrative module

**Trạng thái:** Phase 0 bounded dialogue/story foundation  
**Owner:** Narrative  
**Canonical spec:** [Dialogue và story runtime](../../../../../../docs/features/narrative/dialogue-and-story-runtime.md)  
**Architecture:** [ADR-0011](../../../../../../docs/adr/ADR-0011-data-driven-narrative-dialogue-and-outbox.md)

## Trách nhiệm và non-goals

- Sở hữu graph hội thoại versioned, fact condition, session transition và typed outcome intent.
- Domain là pure C#, deterministic, không dùng Unity, persistence, network, localization renderer hoặc vendor SDK.
- Không sở hữu NPC schedule/vị trí (World), objective/reward (LiveOpsProgression/Inventory) hay trực tiếp sửa state module khác.
- `DialogueEngine` chỉ trả `NarrativeOutcomeId`; Application/trusted host chịu trách nhiệm allowlist, idempotency, optimistic concurrency và transactional outbox.

## Public API hiện có

- `DialogueGraph`, `DialogueNode`, `DialogueChoice`: immutable definition.
- `DialogueGraphValidator`: kiểm tra reference, reachability, terminal và cycle.
- `DialogueEngine`: bắt đầu session, lọc choice theo fact snapshot và chuyển state.
- `DialogueSessionState`, `DialogueTransition`: immutable result để persistence/transport adapter ánh xạ.

## Dependency và test

- Chỉ phụ thuộc `LangHong.Foundation.DomainPrimitives`.
- Test source: `Assets/_Project/Tests/EditMode/Narrative`.
- Unity Test Runner và import/compile: `PENDING USER-RUN`; xem manual setup guide.
