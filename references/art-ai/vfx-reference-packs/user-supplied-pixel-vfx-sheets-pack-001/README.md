# User-supplied pixel VFX sheets — reference pack 001

**Loại:** VFX visual/motion reference, không phải runtime asset hoặc style authority  
**Ngày nhận:** 2026-08-12  
**Nguồn nhận:** 8 ảnh người dùng cung cấp trong Codex  
**Source title/author/tool:** chưa xác định  
**License:** chưa xác minh  
**Rights status:** `user_supplied_reference_unverified` — chỉ phân tích nội bộ

## Mục đích

Pack giữ các sheet pixel VFX để sau này tra cứu vòng đời, silhouette, contact/origin, palette/value hierarchy và cách tách body/status/FX. Đây là **evidence/dictionary**, không tự động trở thành art direction hoặc production timing của Làng Hóng.

Cho tới khi nguồn và license được xác minh:

- chỉ dùng để phân tích và chọn thuộc tính cấp cao;
- không upload làm visual conditioning/training input;
- không trace/copy frame thành final asset;
- không đưa vào `game/`, Unity `Assets`, Addressables, marketing hoặc release build;
- không coi chữ/row order/frame spacing trên sheet là authored runtime timing.

## Semantic inventory

| File | Nhóm effect nhìn thấy | Hữu ích để nghiên cứu |
|---|---|---|
| `01-elemental-offense-defense-sheet.png` | lightning, lightning bolt, Midas touch, sun strike, explosion, spikes, fire wall, shield, black hole, fireball | projectile/travel loop, ground strike, impact expansion/collapse, shield/aura loop |
| `02-fire-poison-implosion-cube-sheet.png` | cube transform, fire blast, fire, poison, implosion | compact transform, flame lifecycle, status blob, radial implosion |
| `03-roots-damage-aura-laser-spark-charm-sheet.png` | roots, damage aura, laser, spark, charm | rooted baseline, ring aura, beam grow/hold/taper, micro-contact marker |
| `04-starfall-petrification-healing-invisible-blink-sheet.png` | starfall, petrification, healing aura, invisible, blink | descend/contact, material status buildup, support aura, dissolve/teleport |
| `05-petrification-invisible-blink-breakdown.png` | character-bound petrification, invisibility, blink breakdown | body/FX layering, palette-state transition, dissolve silhouette and teleport entry/exit |
| `06-bamboo-summoning-lightning-tornado-freeze-sheet.png` | bamboo wall, book summoning, ball lightning, tornado, freeze | grounded summon growth, prop summon, hovering projectile, vortex loop, freeze baseline |
| `07-spear-sphere-arrows-healing-icicle-sheet.png` | spear attack, sphere, arrows, healing, icicle | weapon-attached energy, orb lifecycle, projectile rain, support marker, falling shard |
| `08-icicle-summoning-freeze-breakdown.png` | icicle/body composite, book summoning, freeze breakdown | attacker/status/prop decomposition and character-bound freeze transition |

## Cách dùng sau này

1. Query `reference-pack.json` theo `semanticTags` và `usefulFor`.
2. Chọn tối đa một primary và hai secondary refs có vai trò khác nhau.
3. Crop đúng effect row; không feed nguyên tám sheet cho generator.
4. Xác định component: body-attached, projectile, impact, aura/status, ground-contact, summon/prop hoặc screen treatment.
5. Storyboard riêng `spawn/anticipation → build/travel → peak/contact → dissipate/recovery`; simulation vẫn sở hữu movement/hit/timing authoritative.
6. Tạo project-owned rough theo Visual Style Bible, rồi đi qua human cleanup, origin/socket QC, prefab/device QA và provenance gate.

## Inventory và integrity

- 8 PNG RGB, mỗi ảnh `720×480`.
- File gốc được giữ nguyên trong `images/` với tên semantic dễ tìm.
- SHA-256 và quyền sử dụng nằm trong `reference-pack.json` và `SHA256SUMS.txt`.

