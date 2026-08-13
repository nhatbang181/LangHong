# Gió Vương combat rough V006 — exact Walk retarget

Trạng thái: **rough candidate chờ user motion/art review; không runtime-eligible**.

## Authority và phạm vi

- Identity authority: `../combat-master-v001/processed-exact-side/combat_master-1.png`.
- Motion authority: `walk/references/walk-motion-row-authority.png`, lấy từ verified `WALK` row của `references/art-ai/motion-library/user-batch-005/action-sheets/012-spear-user-action-sheet.png`.
- Review scaffold: `walk/references/walk-motion-plate-2x4.png` là bản dàn cơ học tám pose authority vào đúng layout đầu ra; không sáng tác hoặc nội suy pose.
- Weapon appearance: Cây Phóng Gió — cán thép tối mảnh, mũi nêm xám, băng quấn đỏ. Vũ khí chỉ thay skin/shape, không đổi đường pole của ref.

Mục tiêu V006 là **retarget đúng motion ref, chỉ đổi nhân vật và vũ khí**. Không dùng mannequin, cut joint, weighted mesh, target, VFX hoặc Unity. Tám drawing là attacker-only complete frames.

## Candidate history

- V005 bị user reject vì GIF vẫn không giống verified Walk đủ sát.
- V006 candidate-v001 đến candidate-v003 dùng hàng ref làm conditioning nhưng paired comparison còn lệch pha ở F4 và F6–F7; giữ làm rejected evidence, không được chọn lại.
- `candidate-v004` dùng chính motion plate `2x4` làm edit target. Mỗi ô giữ một pose authority tương ứng; exact master và weapon chỉ thay appearance.

## Review output hiện tại

- Paired comparison: `walk/review/motion-vs-retarget-candidate-v004.png`.
- GIF chậm: `walk/processed/candidate-v004/animation.gif` (`140 ms/drawing`, khoảng `7.14 authored fps`).
- Complete-frame sheet: `walk/processed/candidate-v004/sheet-transparent.png`.
- Raw selected: `walk/raw/walk-v006-motion-plate-retarget-v002.png`.

Static QC pass `8/8`, zero source/output edge touch, zero clamp, `body_scale_cv = 0.01648`, `anchor_y_std = 0.00474`. Đây là containment/scale/baseline evidence, không thay human temporal review.

User gate còn phải duyệt:

- F1–F8 có thực sự đọc giống từng pose ref, đúng contact/recoil/passing/high và đổi chân;
- planted foot, stride và loop endpoint có tự nhiên ở gameplay size;
- exact-master face, áo, tỷ lệ, limb/shoe thickness có đủ nhất quán;
- tay và Cây Phóng Gió có cần human cleanup/secondary motion mà không đổi pose chân.

Chỉ sau khi user duyệt motion direction mới human-cleanup tám complete frames và áp dụng cùng exact-retarget contract cho Run/J1/J2/J3.
