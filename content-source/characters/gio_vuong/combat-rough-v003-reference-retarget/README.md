# Gió Vương combat rough v003 — reference-retarget spike

Trạng thái: **rejected technical spike; không thay thế V002 Walk**.

Mục tiêu của spike là kiểm tra liệu built-in reference-conditioned edit có thể giữ nguyên tám pose của verified `WALK` row trong `012-spear-user-action-sheet.png`, đồng thời thay identity/outfit bằng exact master B và thay spear bằng Cây Phóng Gió.

## Authority

- Identity/art: `combat-master-v001/processed-exact-side/combat_master-1.png`.
- Motion: `walk/references/walk-motion-row.png`, crop cơ học từ đúng hàng `WALK`; thứ tự tám pose trái→phải không được thiết kế lại.
- Raw: `walk/raw/raw-sheet-v001.png`.
- Processed evidence: `walk/processed/candidate-v001/`.

## Kết quả

Identity/outfit và hướng nhìn được giữ tương đối tốt, nhưng model collapse tám drawing thành các biến thể quá giống nhau; contact/passing pose, near/far leg order và stride của motion authority không được bảo toàn đủ. Processor báo `5/8` frame chạm source-cell edge và `body_scale_cv = 0.1830`, vượt gate humanoid grounded `0.08`.

Candidate này bị reject về motion fidelity và technical QC. Không promote, không import Unity và không dùng làm nguồn cho attack/locomotion khác.

## Kết luận pipeline

Prompt + image reference của built-in ImageGen chưa thay thế được pose-conditioned retargeting. Bước kế tiếp cần ControlNet/pose-or-lineart conditioning thực sự hoặc human redraw/paint-over trên pose scaffold. ComfyUI framework đã có trong allowlist ở mức framework-only, nhưng máy hiện chưa cài ComfyUI và chưa có checkpoint/ControlNet/IP-Adapter dependency nào được allowlist; không tự tải model không được duyệt.
