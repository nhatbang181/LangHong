# Gió Vương combat rough v001 — rejected weak-concept evidence

Gói tay-không này bị người dùng reject ngày 2026-08-10 vì J1/J2/J3 chỉ là đẩy/đấm/đá cơ bản và không tận dụng đủ Motion Reference Library. Giữ lại để chứng minh lỗi concept/QC; không tiếp tục cleanup hoặc dùng làm current choreography. Replacement là `../combat-rough-v002-polearm-reference-first/`.

## Reference evidence

- Canonical motion sheet: `references/art-ai/motion-library/user-batch-005/action-sheets/018-orange-haired-martial-artist-action-sheet.png`.
- Exact queries/selections: `references/art-ai/motion-library/selections/gio-vuong/`.
- Storyboard và 60 Hz timing intent: `storyboard.md`.

Tất cả bốn query walk/run/J1/J2/J3 đều trả đúng canonical sheet ở exact tier. Không dùng fallback và không blind-pick.

## Review status

| Family | Drawings | Best review artifact | Technical/human state |
|---|---:|---|---|
| Idle | `1` held drawing | exact master | intentionally static placeholder; animated idle deferred until body motion is approved |
| Walk | `8` | `walk/processed/candidate-v002/walk.gif` | v001 rejected for clipped last column; v002 has correct facing/topology and no clipping, but scale-profile drift `0.1969` requires human scale review |
| Run | `8` | `run/processed/candidate-v001/run.gif` | choreography reads contact/compression/drive/flight; strict QC rejected source edge `[1,3]` and grounded-anchor metric `0.0966`, so not selected |
| J1 — Tạt Mạng | `6` | `attack_1/processed/candidate-v001/attack.gif` | physical open-palm chain opener reads clearly; profile drift `0.1197`, regeneration attempt became undersized; review candidate only |
| J2 — Đẩy Sóng | `6` | `attack_2/processed/candidate-v001/attack.gif` | physical two-hand shove; profile drift `0.1288`; review candidate only |
| J3 — Đạp Bay | `6` | `attack_3/processed/candidate-v001/attack.gif` | chamber → heel extension → recoil reads as a kick rather than a raised leg; profile drift `0.1362`; review candidate only |

Numeric QC is not art approval. No threshold was globally loosened and no candidate is promoted silently. The next gate is user review of choreography and silhouette scale; after approval, redraw/regenerate only the failed families, then human cleanup.

## Runtime contract represented by this rough

- `J1`, `J2`, `J3` are three separate action clips connected by input buffer/cancel windows; one press never auto-plays all three.
- No next `J` means the current stage recovers to neutral.
- Simulation stays at `60 Hz`; authored drawings can display near `10–12 fps`, and hit-stop holds the contact drawing.
- Hit/block/whiff are separate branches. Whiff creates no target reaction.
- No Unity import/compile/test has been run.
