# Gió Vương combat rough V004 — verified Walk retarget spike

Trạng thái: **pending user motion/art review; không thay V002 và không runtime-eligible**.

## Authority

- Identity: `../combat-master-v001/processed-exact-side/combat_master-1.png`.
- Motion: `../../../../references/art-ai/motion-library/user-batch-005/action-sheets/012-spear-user-action-sheet.png`, đúng row `WALK`, tám pose trái sang phải.
- Output review: `walk/processed/candidate-v001/animation.gif` và `sheet-transparent.png`.

Không có choreography mới, mannequin, cut joint, weighted mesh, target hoặc Unity import trong spike này.

## Hai nhánh thử nghiệm

1. **ComfyUI + SD 1.5 + ControlNet Canny local:** chạy được trên RTX 3050 Laptop 4 GB với `--novram --cpu-vae`, nhưng hai frame đối chứng đều fail human read. Cấu hình giữ latent master làm pose đứng lấn motion guide; cấu hình Canny mạnh hơn phá silhouette và identity. Evidence được giữ tại `walk/raw/walk-06-a-identity-biased.png` và `walk/raw/walk-06-raw.png`; không sinh đủ tám frame bằng nhánh sai.
2. **Two-reference conditioned edit:** nạp đồng thời exact master và riêng verified WALK row, yêu cầu pose-retarget chứ không sáng tác. Candidate tám frame được repack cơ học rồi postprocess bằng `generate2dsprite`.

Dependency local được pin trong `config/art/ai-art-tool-allowlist.json`; framework license không được dùng để suy diễn quyền của model/output.

## QC candidate-v001

- `8/8` frame non-empty.
- Zero source/output edge touch và zero paste clamp sau repack.
- Shared feet alignment; `anchor_y_std = 0.00196`.
- `body_scale_cv = 0.02446`.
- Exactly một nhân vật, hai tay, hai chân và một phóng lợn rõ ở từng drawing theo visual review sơ bộ.

Các số trên chỉ chứng minh containment/scale/anchor. Chúng không tự duyệt timing hoặc art. Human review vẫn cần kiểm tra:

- frame 1 và frame 8 có quá gần nhau gây khựng loop hay không;
- near/far leg order và planted-foot read ở passing pose;
- tay và cây phóng có cần secondary motion rõ hơn;
- mặt, pattern áo, limb/shoe thickness có đủ sát exact master ở gameplay size hay không.

Nếu V004 được duyệt hướng motion, bước kế tiếp là human cleanup trên complete frames và áp dụng cùng two-authority contract cho `Quét Mạng → Xiên Bão → Lốc Phóng`. Không auto-promote model output thành production art.

