# Lô Tô Hội Làng — social number-calling minigame không đặt cược

**Owner:** Product Lead + Social Activities Lead  
**Trạng thái:** Review — design ready, implementation deferred  
**Phase:** Exploring; sớm nhất sau Phase 2 deterministic social-minigame proof và legal/platform gate  
**Module:** `SocialActivities`  
**ADR liên quan:** [ADR-0014](../../adr/ADR-0014-no-stake-chance-based-social-activities.md), [ADR-0009](../../adr/ADR-0009-zone-scene-addressables-and-server-topology.md), [ADR-0010](../../adr/ADR-0010-event-fed-quest-objective-projection.md)  
**Canonical owner cho:** fantasy, luật vòng chơi, authority, UX, economy boundary, reconnect, telemetry và rollout của Lô Tô Hội Làng  
**Last reviewed:** 2026-08-13

## 1. Vấn đề và kết quả mong muốn

Làng Hóng cần một hoạt động ngắn có chất Việt, người mới nhìn là hiểu, cả nhóm có thể cùng hò reo và người chơi kém thao tác vẫn tham gia được. “Lô đề/xổ số” đúng nghĩa không phù hợp vì gắn số ngẫu nhiên với tiền/vật có giá trị, tăng rủi ro pháp lý, age rating, store review, gian lận và thiết kế gây nghiện.

Hướng sản phẩm là **Lô Tô Hội Làng**: trò dò số kiểu hội chợ/bingo với MC NPC, câu hô vui, bảng số lớn, emote đồng thanh và nhiều người có thể cùng hoàn thành. Trò chơi lấy cảm giác hồi hộp của “số tiếp theo là gì” nhưng loại bỏ đặt cược, mua cơ hội, đổi thưởng và kết quả thật ngoài đời.

Kết quả chứng minh feature đáng làm:

- người mới hiểu `nghe số → dò bảng → hô` trong một lượt gọi thử;
- nhóm tự emote, hô và chơi lại dù reward kinh tế bằng `0`;
- không có lợi thế kinh tế theo tốc độ mạng, số tiền chi hoặc số tài khoản;
- người chơi nhận diện đây là hội làng vui, không phải công cụ xổ số/cờ bạc;
- report/mute/quit và cost mỗi phút hoạt động nằm trong budget social activity.

## 2. Non-goals và ranh giới tuyệt đối

- Không dùng tên player-facing/marketing **lô đề**, cá cược, xổ số thật, jackpot tiền hoặc “đổi đời”.
- Không lấy kết quả xổ số thật, tên/nhãn hiệu công ty xổ số, tỉnh quay thưởng, định dạng vé thật, tỷ lệ cược hoặc “sổ mơ”.
- Không nhận tiền thật, Vé Sao, Xu Hóng, vật phẩm mua bằng tiền hoặc vật phẩm chuyển nhượng để vào bàn.
- Không bán thêm bảng số, lượt, reroll, auto-win, lợi thế claim hoặc tỷ lệ trúng.
- Không cash-out, player-to-player transfer, marketplace, redeem quà thật, leaderboard thưởng có giá trị hoặc giải cộng dồn theo pot.
- Không dùng near-miss, loss-chasing, streak, countdown ép mua, hiệu ứng “suýt trúng” hoặc thông báo giả người khác vừa thắng lớn.
- Không để user tự phát giọng/text làm MC trong v1; toàn bộ câu gọi là localization content đã moderation.
- Không thay Nhảy Sạp/Ném Vòng làm deterministic social-minigame proof đầu tiên của Phase 2.
- Không coi tài liệu này là tư vấn pháp lý. Trước internal/public rollout phải review luật, age rating và store policy tại từng thị trường.

## 3. Fantasy và player flow

### 3.1 Golden flow

1. Người chơi thấy lịch **Hội Làng Sắp Mở** ở bảng tin/Loa hệ thống hoặc rủ party vào quầy.
2. Chạm `Tham gia miễn phí`; UI nói rõ “không cược — mọi người nhận một bảng như nhau về cơ hội”.
3. Server cấp đúng một `NumberCard` theo ruleset hiện hành; người chơi có thể bật **Tự đánh dấu**.
4. MC NPC gọi một số bằng câu vần Việt hóa; số và caption lớn luôn hiện đồng thời, không bắt buộc nghe âm thanh.
5. Người chơi chạm ô khớp hoặc để accessibility auto-mark. Giữa các nhịp, cả bàn có thể emote để làm đầy thanh cosmetic **Nhịp Rộn**.
6. Khi pattern hoàn thành, nút `HÔ!` sáng. Server đã biết ai đủ điều kiện; nút chỉ kích hoạt màn ăn mừng, không tạo lợi thế kinh tế theo RTT.
7. Mọi người hoàn thành sau cùng một lượt gọi đều là đồng thắng. Hết cửa sổ, server auto-confirm người đủ pattern nhưng không bấm vì reconnect/accessibility.
8. Kết quả hiện khoảnh khắc vui, số lượt cùng hô và mốc tham gia; CTA chính là `Chơi lại cùng bàn`, CTA phụ là `Rủ bạn` hoặc `Về khu cũ`.

### 3.2 Hook vui có thể thử

- MC call pack theo map/NPC voice metadata, dùng vần và đồ vật địa phương nhưng không nhại giọng vùng miền.
- `Nhịp Rộn` chỉ làm đèn lồng, trống, pet hoặc NPC khán giả phản ứng; không đổi draw, reward hay xác suất.
- Nếu nhiều người cùng hoàn thành, màn ăn mừng ghép thành “đồng thanh” thay vì chỉ tôn một người.
- Pet đang active có thể lắc tai/nhún chân client-side; không trở thành network actor hoặc gameplay input.
- `TableGamePortal` trong nhà chỉ mở preview/invite tới activity instance; không quay số hoặc trả reward ngay trong Home.

Ví dụ copy direction, chưa phải text ship:

- “Hai bờ kênh nhỏ — số hai ghé chơi.”
- “Tám giờ chợ họp — số tám có mặt.”
- “Bốn bề gió mát — số bốn tới rồi.”

Text ship phải nằm trong Localization Table, qua [Vietnamese Localization & Voice Guide](../../product/vietnamese-localization-and-voice-guide.md) và native/cultural review.

## 4. State machine, rule và edge case

### 4.1 State machine authoritative

```text
Disabled
  → QueueOpen
  → Seating
  → CardLocked
  → Calling ↔ SocialIntermission
  → Resolution
  → Celebration
  → Closed

QueueOpen/Seating/CardLocked/Calling/SocialIntermission
  → Cancelled
```

- `QueueOpen`: nhận join intent, reservation và party seating.
- `Seating`: khóa participant set; late join sau mốc này thành spectator hoặc chờ round sau.
- `CardLocked`: server commit ruleset, draw order và card assignment; client chỉ nhận projection cần hiển thị.
- `Calling`: server advance draw theo trusted clock và phát `NumberCalled` versioned.
- `SocialIntermission`: emote/caption/repeat-audio cục bộ; không làm thay đổi gameplay truth.
- `Resolution`: server tính pattern từ card + draw history; đồng thắng không phụ thuộc claim arrival order.
- `Cancelled`: không mất phí vì không có buy-in; reward participation chỉ grant khi đủ eligibility config.

### 4.2 Rule v1

- Một người một bảng miễn phí; số lượng ô, miền số, pattern, nhịp gọi, số người/bàn và round duration nằm trong versioned ruleset, không hard-code.
- Card generator phải chứng minh cùng distribution/cơ hội giữa seat; không cấp card “đẹp” theo IAP, account age, retention risk hoặc spend segment.
- Pattern v1 ưu tiên một hàng/shape dễ nhìn; nhiều người có thể cùng hoàn thành.
- `HÔ!` là social expression. Eligibility được xác định từ server state tại `NumberCalled`, có auto-confirm để loại bất công do latency/motor accessibility.
- Không loại người chơi sớm. Người chưa hoàn thành vẫn có emote, caption và round-end participation.
- Reward có giá trị chỉ theo **hoàn thành vòng hợp lệ/first-play/mốc tham gia cố định**, không theo số đã rút, card hiếm, người thắng duy nhất hay thứ tự claim.
- Thành tích thắng chỉ là stat/badge flavor không chuyển nhượng; không đổi thành tiền, vật phẩm trade hoặc leaderboard prize.

### 4.3 Edge-case matrix

| Tình huống | Rule | Phản hồi người chơi |
|---|---|---|
| Vào muộn sau `CardLocked` | spectate hoặc reserve round kế | “Ván đang gọi số — ngồi hóng một lát nhé” + CTA chờ/rời |
| Mất mạng ngắn | resume từ snapshot/card/draw cursor | bảng khôi phục, số vừa gọi vẫn hiện, đủ pattern thì auto-confirm |
| Mất mạng hết round | kết quả từ server; reward idempotent nếu đủ điều kiện | result summary khi reconnect |
| Bấm `HÔ!` nhiều lần | idempotency key theo round/player/pattern | một animation, không nhân reward |
| Hai/nhiều người cùng đủ pattern | cùng được công nhận | celebration đồng thanh, không “photo finish” |
| Không nghe âm thanh | visual number + caption + optional vibration | full gameplay vẫn dùng được |
| Không thể chạm nhanh | auto-mark + auto-confirm | không giảm reward/ghi nhãn người chơi |
| MC content bị kill | fallback pack đã duyệt hoặc activity disabled | system copy trung tính, không raw key |
| Ruleset mismatch | fail closed, spectator hoặc update required | typed recovery, không phát card sai version |
| Server hủy round | zero economic loss; no buy-in | xin lỗi + quay về khu/queue, không “hoàn cược” giả |
| AFK/multi-account | eligibility/presence budget server-side, không player vote | reward bị giữ theo typed reason, activity vẫn kết thúc |

## 5. Authority và trust boundary

- Client gửi intent: join/leave, chọn accessibility, mark-cell presentation, emote, `ClaimPattern`, replay local audio.
- Server xác minh: membership/reservation, feature/geo/age gate, card ownership, ruleset version, draw cursor, pattern, participation eligibility, rate limit và idempotency.
- Server quyết định: participant set, card assignment, commit/draw order, trusted timing, completion set, result, progression contribution và reward transaction.
- Client được predict: highlight tap, dabber animation, emote/pet reaction, anticipation của UI countdown; mọi prediction có thể reconcile.
- Dữ liệu không bao giờ tin từ client: card contents, số đã gọi, pattern completed, claim time là “người đầu”, reward amount, daily cap, RNG seed/result hoặc participant eligibility.

Draw/card generation dùng server-side cryptographic RNG hoặc adapter được audit; random/clock/ID đi qua port để deterministic-test. Với internal QA, server lưu commit hash trước round và reveal/audit record sau round; client không cần giữ seed làm gameplay truth.

## 6. Data và config

| Field/ID | Owner | Source | Version/migration | Tunable? |
|---|---|---|---|---|
| `SocialActivityId` | SocialActivities | server catalog + client presentation catalog | alias/migration khi đổi ID | Không live-rename |
| `LotoRulesetVersion` | SocialActivities | signed server ruleset | protocol-compatible window | Có, qua rollout |
| `NumberDomain`, `CardShape`, `PatternSet` | SocialActivities | ruleset | schema version + validator | Có |
| `CallCadenceMs`, `IntermissionMs`, `ReconnectGraceMs` | SocialActivities | remote ruleset, có đơn vị/range | versioned | Có |
| `ParticipantCapacity`, `LateJoinPolicy` | SocialPartyShard + SocialActivities | activity config | versioned | Có |
| `CardAssignment`, `DrawCommit`, `DrawCursor` | SocialActivities | authoritative round state | ephemeral + audit retention | Không từ client |
| `RewardScheduleId`, `DailyBudgetId` | InventoryEconomy | trusted backend ruleset | ledger version | Có, chance-neutral only |
| `CallPackId`, `LocalizationKey`, `VoiceProfileId` | Narrative/Localization | localization/content catalog | content version | Có |
| `FeatureFlag`, `MarketEligibility`, `KillSwitch` | LiveOps/Release | remote config | audited revision | Có |

Client ScriptableObject chỉ giữ presentation mapping: sprite/audio/prefab/localization key/Addressables label. Server ruleset không reference texture, audio, Animator hoặc Localization presentation.

## 7. Module, API và event

### 7.1 Ownership

- `SocialActivities`: round aggregate, card/draw/pattern/result và chance-safe participation projection.
- `SocialPartyShard`: queue/party/reservation/activity membership; không quyết định card/result.
- `InventoryEconomy`: fixed participation/milestone reward ledger; revalidate `RewardScheduleId`, cap và idempotency.
- `LiveOpsProgression`: nhận typed contribution cho event/quest; quest không yêu cầu thắng hoặc “trúng số”.
- `Narrative/Localization`: MC persona, call pack và regional voice; không quyết định số tiếp theo.
- `Moderation`: report/safety policy cho chat/emote; v1 MC không nhận UGC.
- `Presentation`: authored booth, board, number card, MC/audio/VFX; không tính pattern/reward.

### 7.2 Public contract candidate

- Commands: `JoinSocialActivity`, `LeaveSocialActivity`, `SetCardAccessibility`, `ClaimPattern`, `SendActivityEmote`.
- Queries: `GetActivityOffer`, `GetRoundSnapshot`, `GetParticipantProjection`, `GetRoundResult`.
- Events: `SocialActivityRoundOpenedV1`, `NumberCardAssignedV1`, `NumberCalledV1`, `PatternCompletedV1`, `SocialActivityRoundCompletedV1`, `SocialActivityRoundCancelledV1`.
- Economy command từ outbox: `GrantChanceNeutralParticipationRewardV1` với `RoundId + PlayerId + RewardScheduleId` làm idempotency scope.
- Protocol message phải có version/size budget/rate limit; không gửi toàn bộ card của người khác nếu UI không cần.

## 8. UI/UX và accessibility

Prefab/scene cần author trong Editor:

- booth/queue offer + “miễn phí, không cược” disclosure;
- seating/party roster và spectator state;
- number card prefab, dabber/highlight, số vừa gọi, call history nhỏ;
- MC portrait/caption/voice-control;
- `HÔ!` CTA, auto-mark toggle, repeat-audio, reduced-motion và result/rematch card;
- activity chat/emote overlay dùng Room channel hiện có, không tạo chat truth mới.

Acceptance UX:

- landscape safe area; bảng không bị keyboard/chat che;
- số dùng text + shape/state, không chỉ màu;
- font hỗ trợ dấu Việt và digit legibility ở thiết bị nhỏ;
- audio không bắt buộc; caption mặc định, local replay không làm server gọi lại;
- reduced motion loại screen shake/flashing, giữ state change rõ;
- touch target theo design system; auto-mark/auto-confirm không bị phạt hoặc làm xấu hổ;
- exit luôn rõ, không dùng dark pattern giữ bàn;
- result nhấn mạnh “cùng vui/cùng hô”, không dùng chip, tiền bay, máy quay số thật hoặc casino language.

## 9. Online, failure, reconnect và abuse

- Join/claim/reward đều có idempotency key; retry bounded và chỉ operation idempotent.
- Snapshot gồm state version, ruleset version, player card, draw cursor, completion projection và remaining trusted time.
- Reconnect không reroll card; stale client cursor nhận delta hoặc full bounded snapshot.
- Activity workload có instance cap, admission control, idle close và kill switch độc lập Community/Combat.
- Round log giữ bounded draw/card/result/claim/audit correlation; retention do security/privacy policy quyết định.
- Rate-limit join/leave/claim/emote; multi-account không tạo reward transferable nên động cơ abuse thấp hơn, vẫn theo dõi farm pattern.
- Không public exact anti-abuse threshold; client chỉ nhận typed UX reason.
- Không đưa UGC vào MC call pack. Room chat tuân block/mute/report của Social spec.

## 10. Economy, monetization và legal/platform gate

### 10.1 Reward cho phép

- fixed first-completed-round/ngày, không cần thắng;
- mốc tham gia deterministic, ví dụ số round hợp lệ tích lũy;
- cosmetic/badge/sticker/decoration unlock theo milestone cố định;
- quest contribution cho “tham gia hoạt động hội làng”, không cho “trúng N lần”.

### 10.2 Bị cấm

- buy-in/stake/ante/pot;
- paid or soft-currency extra card, reroll, faster claim, better odds hoặc paid auto-mark;
- reward ngẫu nhiên có giá trị theo kết quả draw;
- redeem vật thật/tiền, trade/gift, sponsored raffle, affiliate link hoặc companion cho xổ số thật;
- ads cờ bạc/xổ số hoặc CTA ra dịch vụ đặt cược;
- segment người chi tiền để đổi card/draw/reward behavior.

Có thể bán cosmetic chung của avatar/home ở store, nhưng purchase không xảy ra trong flow “mua cơ hội” và không thay card, draw, result, reward hay visibility. Trước khi public phải có checklist legal counsel/store rating/app-review notes theo market; nếu không đạt thì kill-switch activity mà không ảnh hưởng save/economy.

## 11. Telemetry và chi phí

### Câu hỏi sản phẩm

- Người chơi có hiểu luật sau một lượt thử và tự rematch không?
- Activity có tạo emote/party/friend continuation thay vì chỉ AFK lấy thưởng không?
- Call pack nào vui nhưng không gây khó hiểu/offense?
- Auto-mark/reduced-motion/caption có được dùng và có ngang kết quả không?
- Có dấu hiệu loss-chasing, account farm, report hoặc store-rating concern không?

### Event/metric/log

- `activity_offer_viewed/joined/seated/started/completed/cancelled`;
- `number_called`, `pattern_eligible`, `claim_expressed`, `auto_confirmed` dưới sampling phù hợp;
- `rematch_same_table`, `party_continued`, `emote_used`, `friend_action_after_activity`;
- `reward_grant_succeeded/duplicate/rejected`, daily source budget;
- reconnect success, snapshot bytes, event bytes, server CPU/round-minute, instance occupancy;
- report/mute/quit timing, accessibility setting và content-pack feedback ở mức privacy-safe.

Không log nội dung DM/chat vào analytics gameplay; evidence moderation theo policy riêng.

### Alert/SLO candidate

- draw/result divergence phải bằng `0`;
- duplicate economic grant phải được idempotency chặn;
- mismatch rate card/ruleset, reconnect failure, cancelled round và cost/round-minute có threshold theo environment;
- kill switch nếu reward anomaly, policy/legal issue, report spike hoặc store review yêu cầu.

## 12. Test và acceptance criteria

- [ ] Domain property test: cùng ruleset/seed cho draw hợp lệ, không duplicate/out-of-domain, card distribution đạt fairness gate.
- [ ] Pattern resolver deterministic; mọi player đủ sau cùng draw có cùng completion truth, không phụ thuộc packet order.
- [ ] Claim duplicate/out-of-order/replay không nhân result, badge hoặc reward.
- [ ] Reward suite chứng minh thắng/thua/card/draw/claim speed không đổi reward có giá trị.
- [ ] Paid currency/item cannot enter any join/card/draw/reward command path; architecture dependency test fail nếu vi phạm.
- [ ] Reconnect ở mọi state phục hồi đúng card/cursor; không reroll, không mất auto-confirm.
- [ ] Late join/spectator/AFK/cancel/ruleset mismatch/kill-switch có typed UX recovery.
- [ ] Network test ở 20/80/150 ms RTT, jitter và 1–3% loss chứng minh không có lợi thế claim kinh tế; server result nhất quán.
- [ ] Accessibility: mute audio, caption, auto-mark, reduced motion, text scale và color-blind state đều hoàn thành full flow.
- [ ] Mobile/device: number readability, touch target, safe area, chat overlay, memory/frame/network budget.
- [ ] Safety/cultural copy review; không có lô đề/xổ số thật/stereotype/nhại accent/dark pattern.
- [ ] Legal counsel + Apple/Google policy + IARC/market review có evidence trước public rollout.
- [ ] Dashboard, alert, kill switch và rollback rehearsal có evidence.

Toàn bộ runtime/backend/UI/network/device/legal evidence hiện là `PENDING USER-RUN/CI/review`.

## 13. Rollout

1. `Disabled`: chỉ spec/content prototype, không runtime commitment.
2. `Local UX proof`: scripted draw, zero reward, authored caption; không mở Unity nếu chưa có user permission.
3. `Internal`: server-authoritative, staff cohort, no Economy grant; fairness/reconnect/content review.
4. `Creator alpha opt-in`: fixed chance-neutral participation milestone, strict analytics/kill switch, no IAP surface.
5. `Percentage market cohort`: chỉ sau legal/platform/age-rating sign-off và deterministic minigame đã khỏe.
6. `Public`: không mặc định trở thành soft-launch requirement; giữ feature flag/market eligibility/instant disable.

Rollback đóng offer/queue, cho round đang chạy kết thúc hoặc cancel an toàn, dừng reward schedule, giữ stat/milestone schema để không corrupt profile. Không cần refund vì không có buy-in.

## 14. Docs phải cập nhật khi implement

- [ ] Tạo `SocialActivities` module README trước code đầu tiên.
- [ ] Machine-readable ruleset/schema/protocol/data dictionary.
- [ ] Economy reward schedule và source/sink dashboard.
- [ ] Manual authoring/validation guide cho booth/UI/audio/localization.
- [ ] App-review/legal/age-rating evidence ledger, không commit secret/PII.
- [ ] GDD/phases/backlog/CURRENT/changelog.
- [ ] Google Docs `SYNCED` hoặc CURRENT ghi `SYNC PENDING`.
- [ ] `tools/validation/validate-docs.ps1` pass.

