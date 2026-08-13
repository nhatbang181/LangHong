# Quest flow — Bản Tin Trắng

**Canonical owner cho:** Phase 0 prologue beat, objective, fact/outcome và world payoff  
**Trạng thái:** Content Accepted; runtime/backend `PENDING USER-RUN/CI`

## Flow tổng

```text
Arrival at blank board
  -> choose Farm | Fishing | Combat first signal
  -> complete one low-pressure proof
  -> return / lamp check with Vua Gió + Chị Chốt Đơn
  -> Cô Mây publishes first bulletin
  -> market light + one stall/notice visual change
```

Ba first-signal path là **ba quest definition riêng** được dialogue outcome kích hoạt; do đó current quest projector không cần một objective `OR` đặc biệt và không vô tình tính activity trước khi player chọn.

## Q0 — Bản Tin Trắng

| Field | Value |
|---|---|
| Quest ID | `quest.prologue.blank_bulletin.v1` |
| Entry | interact bảng Bản Tin trống hoặc Cô Mây |
| Objective | `world.interaction.completed` subject `board.market_bulletin` target `1`; sau đó dialogue arrival |
| Choice | chọn `farm`, `fishing` hoặc `combat` first-signal path |
| Completion | outcome activation path commit thành công |
| Selection fact | đúng một trong `fact.prologue.first_signal.selected_farm/fishing/combat` |
| Reward | không economy; unlock mentor marker + recap |
| Failure/offline | bảng/Cô Mây luôn còn; không deadline |

Outcome allowlist:

- `outcome.prologue.activate_first_signal_farm`
- `outcome.prologue.activate_first_signal_fishing`
- `outcome.prologue.activate_first_signal_combat`

## Q1A — Hạt Gieo Có Tin

| Field | Value |
|---|---|
| Quest ID | `quest.prologue.first_signal.farm.v1` |
| NPC | Dì Bảy Mầm |
| Objective | `farm.crop.harvested` target `1`, subject allowlist crop tutorial của catalog |
| Player decision | tưới hay không; cả hai đều hoàn thành, quality chỉ đổi bark nhẹ |
| Fail-soft | cây không chết; reconnect/local save giữ planted timestamp/version |
| Completion fact | `fact.prologue.first_signal.complete` + `fact.prologue.first_signal.farm` |
| Reward | Mảnh Tín Hiệu story fact; không quantity economy |

Quest dạy interaction và chờ đợi mà không bắt người chơi ở lại cho đến lúc cây chín. Test profile có duration config riêng; không sửa production clock.

## Q1B — Nước Có Tin

| Field | Value |
|---|---|
| Quest ID | `quest.prologue.first_signal.fishing.v1` |
| NPC | Chú Tư Nước |
| Objective | `fishing.fish.caught` target `1`, rarity common/tutorial allowlist |
| Player decision | Thư Giãn hoặc Tiêu Chuẩn; cả hai tính main quest |
| Fail-soft | first tutorial catch guaranteed khi theo cue; fail mở hint và không mất common bait theo ruleset |
| Completion fact | `fact.prologue.first_signal.complete` + `fact.prologue.first_signal.fishing` |
| Reward | Mảnh Tín Hiệu story fact + Fishdex introduction, không khóa species |

## Q1C — Một Trận Có Người Nghe

| Field | Value |
|---|---|
| Quest ID | `quest.prologue.first_signal.combat.v1` |
| NPC | Vua Gió/Chị Chốt Đơn |
| Objective | `combat.training.completed` target `1`; không yêu cầu win/rank |
| Player decision | chọn fighter và một tone trước trận; không đổi balance |
| Fail-soft | training complete kể cả thua; rematch tự nguyện |
| Completion fact | `fact.prologue.first_signal.complete` + `fact.prologue.first_signal.combat` |
| Reward | Mảnh Tín Hiệu story fact + cosmetic preview, không competitive power |

## Q2 — Hai Người Một Cái Đèn

| Field | Value |
|---|---|
| Quest ID | `quest.prologue.lamp_check.v1` |
| Prerequisite | `fact.prologue.first_signal.complete` |
| Objective | dialogue `lamp_check`; player chọn ưu tiên `an toàn`, `đúng giờ` hoặc `nghe thử` |
| Rule | choice chỉ đổi remembered tone/bark; mọi lựa chọn hợp lệ dẫn tới cùng safety check |
| Outcome | `outcome.prologue.commit_lamp_check` qua Narrative outbox |
| Completion fact | `fact.prologue.lamp_check.complete` + một tone fact |
| Reward | mở finale; không item/currency |

Vua Gió chịu trách nhiệm luồng/điện, Chị Chốt chịu trách nhiệm checklist/mở chợ. Scene cho thấy cả hai đều đúng một phần; player không được thưởng vì “đứng về phe” ai.

## Q3 — Bản Tin Có Dòng Đầu

| Field | Value |
|---|---|
| Quest ID | `quest.prologue.market_reopens.v1` |
| Prerequisite | `fact.prologue.lamp_check.complete` |
| Objective | nói với Cô Mây, duyệt headline/tone finale |
| Outcome | `outcome.prologue.complete_market_reopening` |
| World flag | `world_story.market_bulletin_lit.v1` |
| Persistent change | Đèn Hóng tầng dưới sáng; Bản Tin có bài đầu; một stall/ambient loop mở |
| Reward | relationship beat Cô Mây + authored decoration/recap reference, quantity do economy ruleset sau quyết định |

## Character side quests sau prologue

### Dì Bảy — Một Luống Không Đều

- ID `quest.character.dia_bay.imperfect_row.v1`.
- Trồng/thu ba cây cùng crop family; care level nào cũng tính.
- Scene payoff: Dì chọn giữ một củ/quả méo cho khay hạt thử.
- Không reward theo “perfect quality”; quality chỉ mở một bark công nhận khác.

### Chú Tư — Con Cá Không Trong Lời Đồn

- ID `quest.character.chu_tu.not_a_rumor.v1`.
- Dùng cue time/spot/bait trong Fishdex/NPC để bắt một common/uncommon allowlist.
- Mỗi fail mở hint; profile Thư Giãn hợp lệ.
- Payoff là bảng cue mới ở bến, không species độc quyền.

### Vua Gió — Ba Nấc, Một Lần Thật

- ID `quest.character.vua_gio.three_levels.v1`.
- Trong training, kích hoạt ba release level; không cần trúng hoặc thắng.
- Payoff: Vua Gió thừa nhận nấc nhỏ nhất hữu dụng để kiểm tra an toàn.

### Chị Chốt — Một Tuyến Đi Vòng

- ID `quest.character.chi_chot.detour.v1`.
- Chọn một trong hai order route có cùng reward budget: nhanh nhưng ít gặp người / chậm hơn nhưng giúp NPC.
- Không timer thật; “đúng giờ” là fiction beat, không FOMO.

## Event/outcome ownership

| ID family | Owner |
|---|---|
| `farm.*`, `fishing.*`, `combat.*`, `world.interaction.*` fact source | feature module tương ứng |
| objective progress/quest status | LiveOpsProgression theo ADR-0010 |
| dialogue choice/tone/story relationship | Narrative theo ADR-0011 |
| `world_story.*` authored read model | World adapter nhận idempotent outcome |
| reward/item/currency | InventoryEconomy ledger; chưa khóa value trong content pack |

Không module nào đọc file này ở runtime. ID/version được promote sang catalog/ruleset có schema và validator trước khi dùng.
