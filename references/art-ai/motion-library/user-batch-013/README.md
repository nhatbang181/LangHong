# User-supplied motion reference batch 013

**Loại:** motion/pose reference, không phải runtime asset, identity authority hay style authority  
**Ngày nhận:** 2026-08-12  
**Nguồn nhận:** 8 ảnh animation người dùng cung cấp trong Codex  
**Source title/author/tool:** chưa xác định  
**License:** chưa xác minh  
**Rights status:** `user_supplied_reference_unverified` — chỉ phân tích nội bộ

## Taxonomy

Batch này được chia theo **asset family**, không gom mọi hình vào một thư mục phẳng:

- `humanoid-combat-action-sheets/` — body animation của fighter/archer, có idle, walk, attack, hurt và dead.
- `animal-directional-action-sheets/` — animal/bird animation nhiều hướng, có locomotion và reaction/death; một số sheet có attack/flight/jumping-run.

Sheet foliage/shrub gửi cùng lượt **không** nằm trong Motion Reference Library. Nó được lưu riêng tại [`../../prop-reference-packs/foliage-shrub-size-variants-pack-001/`](../../prop-reference-packs/foliage-shrub-size-variants-pack-001/README.md).

## Inventory

| File | Asset family | Nội dung chính |
|---|---|---|
| `humanoid-combat-action-sheets/001-armored-shield-saber-fighter-action-sheet.png` | humanoid combat | shield/saber idle, walk, attack, hurt, dead |
| `humanoid-combat-action-sheets/002-red-haired-archer-action-sheet.png` | humanoid combat | bow idle, walk, attack, hurt, dead |
| `humanoid-combat-action-sheets/003-blonde-archer-action-sheet.png` | humanoid combat | bow idle, walk, attack/projectile, hurt, dead |
| `animal-directional-action-sheets/004-fox-directional-action-sheet.png` | quadruped directional | front/back/side idle, walk, run, hurt, death |
| `animal-directional-action-sheets/005-black-grouse-directional-action-sheet.png` | bird directional | front/back/side idle, walk, flight, hurt, death |
| `animal-directional-action-sheets/006-deer-directional-action-sheet.png` | quadruped directional | front/back/side idle, walk, run, hurt, death |
| `animal-directional-action-sheets/007-hare-directional-action-sheet.png` | quadruped directional | front/back/side idle, run, jumping-run, hurt, death |
| `animal-directional-action-sheets/008-boar-directional-action-sheet.png` | quadruped directional | front/back/side idle, walk, run, attack, hurt, death |

## Rights và integrity

- Giữ nguyên đủ 8 motion PNG. File 001 là exact duplicate của một entry cũ trong `user-batch-005`; vẫn giữ file vật lý để bảo toàn lượt intake.
- Hash, kích thước, duplicate linkage và semantic tags nằm trong `../catalog/batches/user-batch-013.json` cùng aggregate catalog.
- Ảnh nguồn là immutable; crop/contact sheet/GIF phải nằm trong selection/working package riêng.
- Chỉ dùng để phân tích motion, direction family, pose order và silhouette; không conditioning, trace/copy hoặc đưa vào runtime khi chưa xác minh quyền.

## Query/use policy

1. Query catalog theo `subjectTypes`, `views`, `actions` và `mechanics`.
2. Chọn tối đa một primary và hai secondary refs.
3. Crop đúng action/direction cần phân tích, không feed nguyên mixed-action sheet vào generator.
4. Project-owned master/anchor vẫn là identity, scale và root authority.
5. Arrow/projectile hoặc slash line nhìn thấy trong source không tự động được bake vào body production sheet.
