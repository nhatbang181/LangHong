# BleachVsNaruto — combat, skill và VFX implementation review

**Trạng thái:** Research / non-normative  
**Owner:** Combat + Technical Art  
**Last reviewed:** 2026-08-09  
**Canonical for:** bằng chứng bên ngoài đã đọc; không phải requirement hay giấy phép dùng asset

## 1. Phạm vi và giới hạn sử dụng

Nguồn được review là repository [5DPLAY-Game-Studio/BleachVsNaruto](https://github.com/5DPLAY-Game-Studio/BleachVsNaruto) và các file ActionScript 3 liên quan tới input, action, hit, projectile và effect. Mục tiêu là học cách một Flash/anime fighter tổ chức cảm giác điều khiển; không sao chép nhân vật, tên chiêu, animation, VFX hoặc source code sang Làng Hóng.

Repository dùng [GPL-3.0](https://github.com/5DPLAY-Game-Studio/BleachVsNaruto/blob/master/LICENSE). License code không cấp quyền đối với hình ảnh, tên, âm thanh hoặc nhân vật Bleach/Naruto. Bất kỳ triển khai production nào của Làng Hóng phải là clean-room, dùng typed contract và asset nguyên bản của dự án.

## 2. Những gì repo thực sự làm

### 2.1 Input ít nút, nhiều command

[`FighterKeyCtrl.as`](https://github.com/5DPLAY-Game-Studio/BleachVsNaruto/blob/master/CORE_KernelLogic/src/net/play5d/game/bvn/fighter/ctrler/FighterKeyCtrl.as) biến cùng một nhóm phím thành nhiều action theo hướng và trạng thái:

- attack trung tính, lên + attack, xuống + attack;
- skill trung tính, lên + skill, xuống + skill;
- super trung tính, lên + super, xuống + super;
- action riêng khi đang ở trên không;
- dash/ghost-step và biến thể theo hướng.

Điểm đáng học là **command vocabulary nhỏ nhưng moveset rộng**, phù hợp controller và mobile. Không nên bê nguyên ma trận phím; Làng Hóng dùng command map versioned theo từng nhân vật và accessibility preset.

### 2.2 Action gate tách khỏi đọc phím

[`FighterActionLogic.as`](https://github.com/5DPLAY-Game-Studio/BleachVsNaruto/blob/master/CORE_KernelLogic/src/net/play5d/game/bvn/fighter/ctrler/FighterActionLogic.as) kiểm tra input controller, action tồn tại, trạng thái hiện tại và điều kiện tài nguyên trước khi phát action. [`FighterAction.as`](https://github.com/5DPLAY-Game-Studio/BleachVsNaruto/blob/master/CORE_KernelLogic/src/net/play5d/game/bvn/fighter/FighterAction.as) giữ action slot, trạng thái movement/guard/hurt/air và cooldown.

Pattern đáng giữ:

```text
Raw input -> command candidate -> state/resource gate -> selected action
```

Điểm không giữ: action ID dạng string rải rác, cooldown phụ thuộc render/FPS và object state gắn trực tiếp với display implementation.

### 2.3 Hit definition giàu tham số nhưng timeline là authority

[`HitVO.as`](https://github.com/5DPLAY-Game-Studio/BleachVsNaruto/blob/master/CORE_KernelLogic/src/net/play5d/game/bvn/fighter/models/HitVO.as) chứa power, hit type, guard break, knockback X/Y, hurt time, slow-down, focus target và custom hit effect. Đây là bằng chứng rằng một hit không chỉ là damage; nó là một gói phản ứng combat + presentation.

Tuy nhiên [`FighterCtrler.as`](https://github.com/5DPLAY-Game-Studio/BleachVsNaruto/blob/master/CORE_KernelLogic/src/net/play5d/game/bvn/fighter/ctrler/FighterCtrler.as) và [`FighterAttacker.as`](https://github.com/5DPLAY-Game-Studio/BleachVsNaruto/blob/master/CORE_KernelLogic/src/net/play5d/game/bvn/fighter/FighterAttacker.as) tìm vùng hit trong MovieClip/current animation frame. Cách này tiện author trong Flash nhưng không dùng được làm combat truth cho dedicated server, prediction và resimulation.

Làng Hóng phải đảo authority:

```text
Skill timeline data theo simulation tick -> hitbox/hurtbox -> hit result
                                            |
                                            +-> animation/VFX chỉ phản ánh kết quả
```

### 2.4 Projectile là gameplay object, không chỉ là sprite

[`Bullet.as`](https://github.com/5DPLAY-Game-Studio/BleachVsNaruto/blob/master/CORE_KernelLogic/src/net/play5d/game/bvn/fighter/Bullet.as) có velocity, acceleration, lifetime, hit count, HP, direction, on-hit behavior và hit definition. Bài học đúng là projectile cần lifecycle riêng và có thể va chạm/biến đổi; điểm cần thay là không lấy bounds từ MovieClip và không để render frame điều khiển lifetime/hit state.

Trong Làng Hóng, server/pure simulation sở hữu projectile position, lifetime, hit policy và collision profile; Presentation chỉ map `ProjectileSpawned/Updated/Impacted/Expired` sang sprite/VFX.

### 2.5 Effect controller gom nhiều loại feedback

[`FighterEffectCtrl.as`](https://github.com/5DPLAY-Game-Studio/BleachVsNaruto/blob/master/CORE_KernelLogic/src/net/play5d/game/bvn/fighter/ctrler/FighterEffectCtrl.as) cho thấy các nhóm effect thực tế của fighter:

- dash/air dash, jump, land và heavy floor hit;
- glow, shadow/afterimage, ghost step;
- camera shake, screen flash, slow-down;
- ultimate portrait/cut-in và background treatment;
- body-follow effect ở layer trên hoặc dưới nhân vật;
- sound đi cùng movement/effect.

Điểm đáng giữ là phân loại effect theo **trigger + attachment + lifetime + layer**. Điểm không giữ là call trực tiếp từ MovieClip/timeline và global singleton effect controller. Làng Hóng phát typed presentation event có `eventId + tick`, sau đó prefab/pool adapter xử lý idempotently.

## 3. Kết luận được promote vào canonical docs

| Từ repo tham khảo | Quyết định cho Làng Hóng |
|---|---|
| Hướng + nút tạo nhiều chiêu | Versioned `CommandDefinition`, input buffer theo tick |
| Action chỉ chạy khi state/resource hợp lệ | `SkillResolver` pure deterministic + typed reject reason |
| Hit chứa damage, knockback, hurt và custom effect | Tách `HitDefinition` gameplay khỏi `HitPresentationCue` |
| Projectile có lifecycle riêng | Deterministic `ProjectileDefinition`; sprite không sở hữu collision |
| Effect follow/body/screen/camera | Typed `VfxCueDefinition` + attachment/layer/lifetime/pool policy |
| Timeline/MC định nghĩa hit | Bị cấm; hitbox/hurtbox là server ruleset theo tick |
| Effect gọi trực tiếp từ animation | Bị cấm cho gameplay; presentation event phải dedupe qua rollback |

Canonical requirement được viết tại [combat skill và VFX feature spec](../../docs/features/combat/skill-and-vfx-system.md). Art direction nằm tại [Visual Style Bible](../../docs/product/visual-style-bible.md); production/generation flow nằm tại [AI-assisted art pipeline](../../docs/engineering/ai-assisted-2d-art-pipeline.md).
