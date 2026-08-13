# Combat module

**Trạng thái:** Phase 0 deterministic simulation shell  
**Owner:** Combat team  
**Feature specs:** [Realtime 1v1 vertical slice](../../../../../../docs/features/combat/realtime-1v1-vertical-slice.md) — Phase 0B network workload; [Combat skill và VFX system](../../../../../../docs/features/combat/skill-and-vfx-system.md) — Phase 1 command/skill/event/presentation contract; [Vua Gió character kit](../../../../../../docs/features/combat/vua-gio-character-kit.md) — first complete character design candidate

## Trách nhiệm

- `Domain`: pure integer simulation, tick, combatant state và deterministic checksum.
- `Contracts`: DTO versioned dùng ở boundary; chưa quyết định wire serializer/transport.
- `Application`: map intent contract vào domain và advance use case.
- `Infrastructure`: chỉ tạo khi FishNet/Fusion spike bắt đầu.
- `Presentation`: chứa benchmark rigid-cutout combat rig, Sprite Library/Resolver skin swap và shared transform clips; chỉ hiển thị, không quyết định gameplay.
- `Server`: authority/replication host chỉ tạo cùng network adapter.

## Authority

Dedicated server sở hữu state combat. Client chỉ gửi `InputFrameV1`; presentation không tạo hit/damage/result. Phase 0 shell hiện chỉ chứng minh deterministic movement và assembly boundary, không phải combat design đã chốt.

Skill/VFX feature spec đang ở `Review`; chưa có `SkillDefinitionV1`, projectile simulation hoặc VFX cue implementation trong module. Khi scaffold, gameplay data thuộc Domain/ruleset; cue resolver/prefab/pool chỉ thuộc Presentation.

Vua Gió kit v0.1 đã đủ design input/moveset/timing/hitbox/cancel/VFX để review nhưng chưa được coi là implementation hoặc balance proof. Absolute hitbox scale chờ accepted Combat Master; greybox, Unity prefab và network/device evidence đều pending.

## Dependencies

```text
Combat.Domain <- Combat.Application
Combat.Contracts <- Combat.Application
Foundation abstractions <- Combat.Application
```

Domain không reference UnityEngine/network/UI. CI/PowerShell validator bảo vệ dependency graph.

## Rig reuse benchmark

- Canonical profile: `config/art/rig-profiles/phase0-villager-combat-rig.v0.1.json`.
- Prefab sinh tự động: `Assets/_Project/Art/Characters/Phase0Villager/Combat/Rig/Phase0VillagerCombatRig.prefab`.
- `SkinA` và `SkinB` dùng chung một Sprite Library, Animator Controller, `Idle` và `Run`; mỗi skin chỉ thay 12 semantic sprite label.
- Custom `LangHong/Combat Sprite Unlit` shader giữ benchmark độc lập với Light2D/2D Renderer và `CombatRigSkinSelector` cập nhật texture binding sau mỗi Sprite Resolver swap.
- Menu tái dựng: **Làng Hóng → Art → Build Phase 0 Combat Rig Benchmark**. Builder cần graphics device nếu xuất evidence screenshot.
- Đây là technical benchmark candidate, không phải final art: raw AI, human paint-over, hidden-joint fill, layered PSB/PSD và art/rights approval vẫn là gate bắt buộc.

## Test

- cùng initial state + input sequence phải cho cùng checksum;
- input trái/phải đối xứng;
- velocity/position giữ trong integer domain và config validation reject giá trị vô hiệu.
- EditMode presentation test xác nhận đủ 12 resolver, cả hai skin resolve sprite khác nhau và cùng tham chiếu một Idle/Run controller.
- Evidence canonical ngày 2026-08-09: builder/compile return code `0`, EditMode `6/6` pass tại `game/LangHong`; Windows/Android/Linux build không nằm trong lượt này.
