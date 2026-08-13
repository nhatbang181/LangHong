# Gió Vương combat rough V005 — walk cycle correction

Trạng thái: **rough candidate chờ user motion/art review; không runtime-eligible**.

## Authority và mục tiêu

- Identity authority: `../combat-master-v001/processed-exact-side/combat_master-1.png`.
- Motion authority: `../combat-rough-v003-reference-retarget/walk/references/walk-motion-row.png`, nguồn gốc từ verified row `WALK` trong `references/art-ai/motion-library/user-batch-005/action-sheets/012-spear-user-action-sheet.png`.
- Mục tiêu sửa V004: tránh lặp cùng một nửa chu kỳ; bắt buộc có near-leg contact và far-leg contact, mỗi nửa đi qua contact/down/passing/up.

Không dùng mannequin, cut joint, weighted mesh, target hoặc Unity. Tám drawing là complete-frame attacker-only, gồm body và một Cây Phóng Gió thẳng đứng sau lưng.

## Cách tạo candidate

Ba lượt two-reference conditioned edit đều nạp exact master và verified WALK row:

1. full `2x4` bị reject nội bộ vì hai hàng gần như lặp;
2. lượt sửa full sheet vẫn chưa tách rõ hai nửa;
3. lượt `2x2` chỉ tạo tiếp **opposite-leg half-cycle**, không prompt tám frame độc lập.

`scripts/assemble_walk_candidate.py` ghép bốn drawing đầu của lượt 2 với bốn drawing đối chân của lượt 3. `generate2dsprite` chỉ tách frame, chroma-key, chuẩn hóa scale/baseline và xuất preview; nó không sáng tác pose.

## Review output

- GIF chậm: `walk/processed/candidate-v001/animation.gif` (`150 ms/drawing`, khoảng `6.67 authored fps`).
- Contact sheet trong suốt: `walk/processed/candidate-v001/sheet-transparent.png`.
- Raw ghép: `walk/raw/walk-v005-assembled-2x4.png`.

Static QC pass `8/8`, zero edge touch/clamp, `body_scale_cv = 0.07679`, `anchor_y_std = 0.04450`. Đây chỉ là containment/scale/baseline QC. Human gate vẫn phải kiểm tra:

- hai contact có đọc rõ là đổi chân hay vẫn giống cùng một chân lặp;
- frame nối giữa hai nửa có bị hold/khựng;
- planted foot có trượt;
- tay và spear có secondary motion hợp lý;
- mặt, áo, chân và giày có giữ đúng exact master ở gameplay size.

Candidate chưa được coi là production art. Nếu motion direction được duyệt, bước sau là human cleanup trên tám complete frames trước khi làm attack family.
