# Gió Vương combat rough v002 — Cây Phóng Gió

Trạng thái: **rough body + FX + attacker-only composite đã generate; chờ human motion/art review, chưa production-accepted**.

Exact master B vẫn khóa identity, outfit, camera và tỷ lệ. V002 thêm một accessory authority xuyên suốt combat: **Cây Phóng Gió**, một phóng lợn hư cấu làm từ cán thép tối, mũi nêm xám, quấn băng đỏ gần tay cầm. Nó không phải gậy phép và không tự biến mất giữa animation.

## Tại sao chọn polearm thay vì xà beng

- Kho ref có exact side-view family cho stance/walk/run/sweep/thrust/lunge; xà beng không có family đủ mạnh, nên dùng nó sẽ phải bịa choreography hoặc fallback quá xa.
- Polearm cho silhouette riêng, range dễ đọc và escalation J1 → J2 → J3 rõ hơn tay không.
- Phóng lợn hợp chất “giang hồ mạng” hư cấu nhưng vẫn cho Gió Vương một motif riêng, không trùng quạt điện tử của Vua Gió.

## Reference contract

Các query tại `references/art-ai/motion-library/selections/gio-vuong/*-v2/` đều trả exact match; không dùng fallback:

| Family | Primary exact reference |
|---|---|
| weapon idle/walk/run | `user-batch-005/action-sheets/012-spear-user-action-sheet.png` |
| J1 sweep | `user-batch-009/action-sheets-preview/024-staff-warrior-green-part-2.png` |
| J2 thrust | `user-batch-005/action-sheets/012-spear-user-action-sheet.png` |
| J3 advancing lunge | `user-batch-007/action-sheets-preview/045-spear-monk-part-1.png` |

Ref chỉ cấp motion mechanics. Không copy identity, outfit, tỷ lệ hoặc thiết kế vũ khí của ref.

## Layering/VFX rule

- Body + Cây Phóng Gió được vẽ chung trong mỗi complete-frame drawing để tay cầm, foreshortening và weapon continuity không lệch.
- Wind trail/pressure cone/impact là source family riêng. Review composite có thể hiển thị chúng cùng body để người dùng thấy đòn hoàn chỉnh.
- Runtime có thể phát body và FX cùng lúc nhưng không bake hit impact vào attacker: whiff vẫn có swing wind, còn hit/block chọn impact riêng. Một speed smear nhỏ gắn chặt với thân vũ khí có thể bake nếu xuất hiện ở mọi branch.
- Target không bake vào attacker hoặc FX sheet.

Chi tiết drawing-by-drawing nằm trong `storyboard.md`. Người dùng đã cho phép generate rough trước để review trực quan; quyền này không đồng nghĩa chấp thuận art direction hoặc cho phép import Unity.

## Selected rough outputs

| Family | Selected processed candidate | Drawings | Trạng thái kỹ thuật |
|---|---|---:|---|
| idle | `idle/processed/candidate-v001` | 4 | strict scale/anchor gate pass |
| walk | `walk/processed/candidate-v002` | 8 | complete weapon; anchor variance cần temporal review |
| run | `run/processed/candidate-v001` | 8 | complete weapon; anchor variance cần temporal review |
| J1 Quét Mạng | `attack-1-sweep/processed/candidate-v002` | 6 | readable sweep; pose-driven bbox/anchor warning |
| J2 Xiên Bão | `attack-2-thrust/processed/candidate-v002` | 6 | repacked mechanically để giữ trọn polearm; scale/anchor pass, một containment clamp cần cleanup |
| J3 Lốc Phóng | `attack-3-lunge/processed/candidate-v002` | 8 | repacked mechanically; strict scale/anchor + containment pass |
| J1 wind crescent | `fx-attack-1-crescent/processed/candidate-v001` | 4 | separate FX; scale variance là nở/tan có chủ ý |
| J2 pressure wedge | `fx-attack-2-pressure/processed/candidate-v001` | 4 | separate FX; scale variance là nở/tan có chủ ý |
| J3 wind helix | `fx-attack-3-helix/processed/candidate-v001` | 6 | separate FX; scale variance là build/breakup có chủ ý |

Attacker-only review nằm tại `review-composites/`: ba GIF body+FX và `review-contact-sheet.png`. Composite không có target và không thay thế source body/FX tách lớp. Raw v001/v002 bị supersede vẫn được giữ làm historical evidence; không dùng nhầm làm selected candidate.

## Human review còn mở

- Walk hiện dùng one-hand low carry; cần duyệt temporal loop và chân near/far, không suy từ contact sheet tĩnh.
- J1 cần duyệt độ lớn wind crescent và nhịp A3→A5; FX peak hiện cố ý lớn để đọc lực nhưng có thể giảm sau review.
- J2 cần duyệt B2/B6 đưa polearm lên vai; không có frame nào làm vũ khí biến mất trong selected candidate.
- J3 cần duyệt root drive và recovery crouch C8; root displacement thật do gameplay timeline sở hữu.
- Chưa có target reaction, hit/block impact, human cleanup, provenance approval hoặc runtime sheet promotion.
