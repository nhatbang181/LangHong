# Gió Vương combat master v001 — selected exact master

Hai candidate này dùng built-in ImageGen với:

- exact Vua Gió combat master v004 làm camera/proportion/rendering authority;
- ảnh identity/outfit do người dùng cung cấp và xác nhận có quyền sử dụng;
- solid `#FF00FF` generation background;
- local `generate2dsprite` processor chỉ làm chroma cleanup, largest-component extraction, feet alignment và containment QC.

## Selection

| ID | Raw | Transparent/processed | Status |
|---|---|---|---|
| A — black jacket | `candidate-a-black-jacket/raw/raw-sheet.png` | `candidate-a-black-jacket/processed/sheet-transparent.png` | rejected as the exact master for this iteration; retained as history only |
| **B — patterned shirt** | `candidate-b-patterned-shirt/raw/raw-sheet.png` | `processed-exact-side/combat_master-1.png` | **selected by the user** because its side angle matches the project camera |

Canonical selection record: `selected-master.json`. Selected image SHA-256: `45FCD7FE736603B59FF98E2D5E4801C91952C60BB88370BDB53E143AAFD8CDA1`.

Master B là identity/outfit/proportion/camera authority cho rough complete-frame generation. Nó chưa runtime-eligible: human pixel cleanup, art/technical/rights approval và target-size QA vẫn bắt buộc.

## Reusable rough-generation prompt

Prompt chung đã được người dùng chốt để thay character theo full reference sheet và mở rộng thêm attack nằm tại [motion-corrected full-sheet character replacement for attack expansion](../prompts/motion-corrected-full-sheet-character-replacement-for-attack-expansion.md). Prompt ưu tiên motion continuity và identity nhận ra đúng nhân vật; không yêu cầu pixel-match `100%` ở rough pass và không thay human GIF/art review.
