# Gió Vương V002 — attacker-only storyboard

Simulation: `60 Hz`. Authored drawing cadence mục tiêu `8–12 fps`; hit-stop giữ contact drawing. Root displacement do gameplay timeline sở hữu, không suy từ sprite.

## Weapon continuity

Cây Phóng Gió dài khoảng `1.05×` chiều cao nhân vật để đủ uy lực nhưng vẫn nằm trong cell. Mũi luôn ở phía screen-right trong combat stance. Hai tay đổi vị trí dọc cán có chủ ý nhưng không đổi near/far topology. Walk mang chéo thấp sau hông; run hạ ngang để counterbalance; không teleport vũ khí lên lưng.

## Idle — 4 drawings

| Drawing | Pose | Hold |
|---:|---|---:|
| I1 | chân trước mở nhẹ, tay trước giữ giữa cán, tay sau sát đuôi, mũi chếch lên phải | 4 ticks |
| I2 | ngực hít nhẹ, mũi nâng 1–2 px, trọng lượng vẫn ở chân sau | 4 ticks |
| I3 | pelvis hạ nhẹ, cán hạ theo sau một nhịp | 4 ticks |
| I4 | trở lại I1, vạt áo/băng đỏ settle trễ | 4 ticks |

## Walk — 8 drawings

Dùng exact spear-user walk phases: contact → down → passing → up cho near leg, rồi lặp đối xứng cho far leg. Cán giữ chéo thấp và chỉ bob nhẹ; đầu mũi không đổi phía. Opposing arm/leg motion được giảm vì hai tay đang cầm vũ khí. Mỗi drawing khoảng 2 ticks.

## Run — 8 drawings

Contact → compression → drive → flight, rồi đổi chân. Torso nghiêng trước, cán gần ngang và kéo nhẹ ra sau lúc drive; băng đỏ trễ một drawing. Mỗi drawing 1–2 ticks.

## J1 — Quét Mạng, 6 drawings

Mục đích: opener tầm thấp–trung, rộng, tạo silhouette khác jab.

| Drawing | Phase | Pose/force | Hold |
|---:|---|---|---:|
| A1 | ready | stance thấp, mũi vũ khí lùi chéo sau | 2 |
| A2 | anticipation | vai/pelvis xoay trái, chân sau nén, hai tay kéo cán qua hông | 2 |
| A3 | startup | chân trước mở, hông bắt đầu xoay phải; mũi đi vào arc thấp | 1 |
| A4 | release/contact | sweep ngang low→mid screen-right; tay trước dẫn, tay sau đẩy; chân sau pivot | 1 + hit-stop |
| A5 | follow-through/cancel | mũi vượt contact, ngực quay theo nhưng trục chân còn ổn; endpoint mở đường cho thrust | 1 |
| A6 | recovery | trượt tay về grip trung tâm; nếu không nối combo thì thu về stance | 2 |

FX: wind crescent `4` drawings riêng bám theo đường mũi; whiff vẫn phát crescent, hit/block impact riêng.

## J2 — Xiên Bão, 6 drawings

Mục đích: đòn thẳng tầm xa nối tự nhiên từ endpoint A5.

| Drawing | Phase | Pose/force | Hold |
|---:|---|---|---:|
| B1 | chain pickup | cán ngang ngang eo sau sweep, hai tay bắt lại đúng grip | 1 |
| B2 | anticipation | mũi rút sát vai, chân sau nhận tải, ngực nén | 2 |
| B3 | startup | chân trước bước ngắn, tay trước trượt dọc cán | 1 |
| B4 | release/contact | mũi đâm thẳng ngực, rear foot→pelvis→vai→hai tay cùng một force line | 1 + hit-stop |
| B5 | recoil/cancel | kéo mũi về nửa cán, chân trước vẫn brace; sẵn sàng nén cho J3 | 1 |
| B6 | recovery | rút chân và trả stance nếu không có input tiếp | 2 |

FX: pressure wedge nhỏ `4` drawings riêng (`compress → narrow cone → peak → dissipate`); không phải projectile tồn tại độc lập.

## J3 — Lốc Phóng, 8 drawings

Mục đích: finisher có root drive rõ, knockback mạnh và visual payoff xứng đáng nhân vật.

| Drawing | Phase | Pose/force | Hold |
|---:|---|---|---:|
| C1 | chain pickup | từ B5, mũi lùi, hai tay khóa cán | 1 |
| C2 | deep anticipation | crouch thấp, chân sau nén, đầu/ vai hạ; wind bắt đầu cuộn quanh cán | 2 |
| C3 | launch | chân sau duỗi, root bắt đầu tiến, mũi giữ sát force line | 1 |
| C4 | drive | bước lướt dài, thân nghiêng trước, băng đỏ lag | 1 |
| C5 | fast frame | body/weapon smear ngắn theo trục ngang; đúng hai tay/chân vẫn đọc được | 1 |
| C6 | release/contact | long lunge, mũi chạm trước; chân trước brace, chân sau kéo dài | 1 + heavy hit-stop |
| C7 | recoil | tay kéo cán về, pelvis hãm, wind helix bung khỏi mũi | 1 |
| C8 | recovery | replant về stance; nếu whiff, recovery dài hơn và không có target impact | 3 |

FX: wind helix `6` drawings (`coil → gather → tight helix → peak → breakup → dissipate`) + hit/block impact riêng. Composite review hiển thị attacker + helix, nhưng source và runtime branch vẫn tách.

## Combo continuity

`J1 A5 → J2 B1` giữ cán ngang liên tục. `J2 B5 → J3 C1` giữ mũi đã rút và chuyển trực tiếp sang deep anticipation. Không stage nào reset về neutral khi có buffered `J`; nếu dừng input thì A6/B6/C8 recovery sạch. Đây là ba clip độc lập nối bằng cancel window, không phải một clip auto-play sau một lần bấm.
