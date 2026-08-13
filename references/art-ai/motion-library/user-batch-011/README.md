# User-supplied motion reference batch 011

**Loại:** motion/pose reference, không phải runtime asset, identity authority hay style authority  
**Ngày nhận:** 2026-08-12  
**Nguồn nhận:** 10 ảnh người dùng cung cấp trong Codex  
**Source title/author/tool:** chưa xác định  
**License:** chưa xác minh  
**Rights status:** `user_supplied_reference_unverified` — chỉ phân tích nội bộ

## Phạm vi

Batch này bổ sung ba nhóm humanoid side-view có combat, traversal và utility pose; đồng thời bổ sung các sheet động vật nhiều hướng cho horse, foal, rabbit, rabbit cub, goat, goatling, goose và gosling.

Cho tới khi nguồn và license được xác minh:

- chỉ dùng để phân tích pose order, weight shift, traversal mechanics, weapon trajectory và directional silhouette;
- không upload làm visual conditioning/training input;
- không trace/copy frame thành final asset;
- không đưa vào `game/`, Unity `Assets`, Addressables, marketing hoặc release build;
- chữ, khoảng cách frame và row order trên sheet không phải runtime timing authority.

## Inventory

| File | Nội dung nhìn thấy | Vai trò nghiên cứu |
|---|---|---|
| `action-sheets-preview/001-red-robed-swordswoman-combat-rest.png` | area attack, ba sword attack family, rest | sword arc, anticipation/contact/recovery, rest transition |
| `action-sheets-preview/002-red-robed-swordswoman-traversal-utility.png` | hang, pull-up, climb, roll, elixir | ledge/traversal mechanics, roll recovery, item use |
| `action-sheets-preview/003-blonde-red-robed-lightning-combat-rest.png` | lightning area attack, ba sword attack family, rest | cast buildup/release, weapon/body/FX separation |
| `action-sheets-preview/004-blonde-red-robed-traversal-utility.png` | hang, pull-up, climb, roll, elixir | traversal pose order và cloth lag |
| `action-sheets-preview/005-hooded-dark-caster-combat-rest.png` | ice area attack, ba weapon/cast attack family, rest | staff/caster force line, ground effect origin, rest transition |
| `action-sheets-preview/006-hooded-dark-caster-traversal-utility.png` | hang, pull-up, climb, roll, elixir | traversal với robe/staff silhouette |
| `animal-directional-sheets-preview/007-horse-foal-rabbit-rabbit-cub-directional-sheet-a.png` | nhiều hướng và locomotion của horse/foal/rabbit/rabbit cub | front/back/side silhouette, quadruped gait family |
| `animal-directional-sheets-preview/008-horse-foal-rabbit-rabbit-cub-directional-sheet-b-duplicate.png` | bản người dùng gửi thứ hai của file 007 | giữ nguyên intake; catalog đánh dấu exact duplicate |
| `animal-directional-sheets-preview/009-goat-goatling-goose-gosling-directional-sheet-a.png` | nhiều hướng và locomotion của goat/goatling/goose/gosling | quadruped/bird direction family và gait contrast |
| `animal-directional-sheets-preview/010-goat-goatling-goose-gosling-directional-sheet-b-duplicate.png` | bản người dùng gửi thứ hai của file 009 | giữ nguyên intake; catalog đánh dấu exact duplicate |

## Duplicate policy và integrity

- Giữ đủ cả 10 file đúng theo yêu cầu của người dùng; không xóa hoặc gộp file intake.
- Sáu file humanoid 001–006 là exact duplicate của các sheet fire/light/dark mage tương ứng trong `user-batch-008`; chúng vẫn được giữ để bảo toàn đầy đủ lần intake này.
- File 007/008 có cùng SHA-256; file 009/010 có cùng SHA-256.
- Vì vậy batch có 10 file vật lý, 8 entry được liên kết `duplicateOf` và chỉ bổ sung 2 hash canonical mới vào aggregate catalog.
- Hash, kích thước, duplicate linkage và semantic tags nằm trong `../catalog/batches/user-batch-011.json` cùng aggregate catalog.
- Ảnh nguồn trong batch được coi là immutable. Mọi crop, contact sheet hoặc GIF phục vụ một action cụ thể phải nằm ở working/selection package khác.

## Cách dùng sau này

1. Query Motion Reference Library theo action/mechanic cần làm.
2. Chọn tối đa một primary và hai secondary refs có vai trò khác nhau.
3. Crop đúng row/action đã chọn; không feed nguyên mixed-action sheet vào generator.
4. Dùng project-owned master/anchor làm identity, scale và root authority.
5. Nếu sheet có FX bake sẵn, chỉ phân tích causality; body, weapon, projectile/impact/ground FX của game vẫn tách family.
6. Human review quyết định pose, timing và cleanup trước mọi promotion.
