# User-supplied motion reference batch 012

**Loại:** motion/pose reference, không phải runtime asset, identity authority hay style authority  
**Ngày nhận:** 2026-08-12  
**Nguồn nhận:** 18 ảnh người dùng cung cấp trong Codex  
**Source title/author/tool:** chưa xác định  
**License:** chưa xác minh  
**Rights status:** `user_supplied_reference_unverified` — chỉ phân tích nội bộ

## Phạm vi

Batch giữ các complete action preview cho enemy/creature side-view. Ba creature đầu có hai sheet bổ trợ nhau: một sheet `Attack1–4 + Death`, một sheet `Hurt + Idle + Special + Walk`. Mười hai sheet còn lại gom `Attack + Death + Hurt + Idle + Walk` cho humanoid, bird, quadruped, serpent/insect và flying creature.

Cho tới khi nguồn và license được xác minh:

- chỉ dùng để phân tích pose order, creature gait, attack silhouette, hurt/death transition và projectile/weapon causality;
- không upload làm visual conditioning/training input;
- không trace/copy frame thành final asset;
- không đưa vào `game/`, Unity `Assets`, Addressables, marketing hoặc release build;
- chữ, khoảng cách frame và row order trên sheet không phải runtime timing authority.

## Inventory

| File | Nội dung chính |
|---|---|
| `creature-action-sheets-preview/001-shark-attacks-death.png` | shark Attack1–4, Death |
| `creature-action-sheets-preview/002-shark-hurt-idle-special-walk.png` | shark Hurt, Idle, Special turn/roll, Walk |
| `creature-action-sheets-preview/003-blue-scorpion-attacks-death.png` | blue scorpion Attack1–4, Death |
| `creature-action-sheets-preview/004-blue-scorpion-hurt-idle-special-walk.png` | blue scorpion Hurt, Idle, Special, Walk/dash |
| `creature-action-sheets-preview/005-red-crustacean-beast-attacks-death.png` | red crustacean beast Attack1–4, Death |
| `creature-action-sheets-preview/006-red-crustacean-beast-hurt-idle-special-walk.png` | red crustacean beast Hurt, Idle, Special, Walk |
| `humanoid-action-sheets-preview/007-blue-white-thrower-attack-death-hurt-idle-walk.png` | humanoid throw attack và common state rows |
| `humanoid-action-sheets-preview/008-yellow-white-swordsman-attack-death-hurt-idle-walk.png` | curved-sword slash và common state rows |
| `creature-action-sheets-preview/009-vulture-attack-death-hurt-idle-walk.png` | vulture attack/flight, death, hurt, idle, walk |
| `creature-action-sheets-preview/010-green-long-neck-creature-attack-death-hurt-idle-walk.png` | low green creature attack/death/hurt/idle/walk |
| `creature-action-sheets-preview/011-hyena-attack-death-hurt-idle-walk.png` | hyena bite, collapse, hurt, idle, run/walk |
| `creature-action-sheets-preview/012-red-black-snake-attack-death-hurt-idle-walk.png` | snake lunge, collapse, hurt, idle, crawl |
| `humanoid-action-sheets-preview/013-hooded-female-thrower-attack-death-hurt-idle-walk.png` | hooded projectile thrower common state set |
| `humanoid-action-sheets-preview/014-hooded-male-knife-fighter-attack-death-hurt-idle-walk.png` | knife fighter slash và common state rows |
| `creature-action-sheets-preview/015-purple-beetle-attack-death-hurt-idle-walk.png` | beetle attack/death/hurt/idle/walk |
| `creature-action-sheets-preview/016-brown-boar-attack-death-hurt-idle-walk.png` | boar charge/bite, collapse, hurt, idle, run/walk |
| `humanoid-action-sheets-preview/017-gray-armored-thrower-attack-death-hurt-idle-walk.png` | armored projectile thrower common state set |
| `creature-action-sheets-preview/018-bat-attack-death-hurt-idle-walk.png` | bat flight attack/death/hurt/idle/walk family |

## Integrity và cách dùng

- Giữ nguyên đủ 18 file vật lý; intake hash check ban đầu không tìm thấy file nào đã tồn tại trong aggregate catalog trước batch này.
- Hash, kích thước, duplicate linkage và semantic tags nằm trong `../catalog/batches/user-batch-012.json` cùng aggregate catalog.
- Ảnh nguồn trong batch được coi là immutable. Crop/contact sheet/GIF phải được tạo trong working/selection package riêng.
- Khi dùng, query action/mechanic trước, chọn tối đa một primary và hai secondary refs, rồi crop đúng row cần phân tích.
- Project-owned master/anchor vẫn là identity/scale/root authority; external sheet chỉ làm motion evidence.
- Projectile, weapon trail, hurt flash và death debris nhìn thấy trong sheet không tự động được bake vào production body asset.
