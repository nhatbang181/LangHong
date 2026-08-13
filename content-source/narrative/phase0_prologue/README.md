# Phase 0 prologue — Bản Tin Trắng

**Pack ID:** `narrative.phase0_prologue.v1`  
**Trạng thái:** Accepted for content proof; chưa runtime/localization-imported  
**Owner:** Narrative Design  
**Canon source:** [World & Narrative Bible](../../../docs/product/world-narrative-bible.md)  
**Runtime spec:** [Dialogue and story runtime](../../../docs/features/narrative/dialogue-and-story-runtime.md)  
**Machine graph:** [phase0-prologue.v1.json](../../../config/narrative/phase0-prologue.v1.json)

## Mục tiêu

Trong khoảng 20–30 phút tùy cách chơi, player phải:

1. hiểu Đêm Mất Sóng làm Bản Tin/Đèn Hóng ngừng hoạt động;
2. gặp Cô Mây và ít nhất một mentor hoạt động;
3. tự chọn farm, fishing hoặc combat để tạo Mảnh Tín Hiệu đầu;
4. thấy một thay đổi authored ở Quảng Trường–Chợ;
5. nhớ được ít nhất hai NPC có giọng khác nhau.

Player không cần thắng combat, bắt cá khó hoặc chăm cây hoàn hảo. Đây là onboarding có câu chuyện, không phải bài kiểm tra kỹ năng.

## Canon content trong pack

- [Quest flow](quest-flow.md) sở hữu beat, objective/alternate path, fact/outcome và payoff.
- [Vietnamese dialogue script](dialogue-script.vi.md) sở hữu line/choice text Vietnamese-first và bark test.
- Machine graph chỉ sở hữu ID/version/edge/condition/outcome/localization key; không copy rendered text.

## Graph budget

| Graph ID | NPC | Mục đích |
|---|---|---|
| `dialogue.prologue.arrival.v1` | Cô Mây | premise + chọn first-signal path |
| `dialogue.prologue.farm_intro.v1` | Dì Bảy Mầm | tutorial farm không perfection/FOMO |
| `dialogue.prologue.fishing_intro.v1` | Chú Tư Nước | cue Kéo–Nhả/fail-soft |
| `dialogue.prologue.lamp_check.v1` | Vua Gió + Chị Chốt Đơn | conflict/combat-world connection |
| `dialogue.prologue.market_reopens.v1` | Cô Mây | payoff + player tone memory |

Combat path dùng `lamp_check`; farm/fishing path có mentor graph riêng. Người chơi có thể xem các graph còn lại về sau mà không reset main chain.

## Production state

- Story/line/choice: authored v0.1.
- JSON graph + static validation: scaffold trong change set này.
- Quest definitions/runtime adapters/localization String Table/prefab/portraits/audio: `PENDING USER-RUN/CI`.
- Reward values/economy/world prefab: chưa khóa; content chỉ reference outcome/quest ID, không đặt quantity.

## Acceptance

- Không missing graph/node/choice/localization key trong pack.
- Graph acyclic, mọi node reachable và có terminal path.
- Mỗi effectful outcome nằm trong allowlist.
- Một playthrough chỉ cần một trong ba first-signal path.
- Skip reader vẫn biết objective; reader kỹ thấy choice tone được nhớ ở finale bark.
- Không line nào dựa vào meme/trend/người thật hoặc hứa feature chưa committed.
