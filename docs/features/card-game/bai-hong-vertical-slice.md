# Bài Hóng — vertical slice 2–4 người

**Owner:** CardGame  
**Trạng thái:** Accepted — game rule/design foundation; implementation Phase 4  
**Phase:** Foundation seam hiện tại; production vertical slice Phase 4  
**Module:** CardGame  
**ADR liên quan:** [ADR-0001](../../adr/ADR-0001-modular-monolith-and-boundaries.md), [ADR-0009](../../adr/ADR-0009-zone-scene-addressables-and-server-topology.md), [ADR-0010](../../adr/ADR-0010-event-fed-quest-objective-projection.md)  
**Canonical owner cho:** luật Bài Hóng v1, turn/hidden-state authority, social presentation, reward/AFK/collusion gate  
**Last reviewed:** 2026-08-13

## 1. Vấn đề và kết quả mong muốn

Bài Hóng cần tạo cảm giác ngồi bàn bài ở khu cộng đồng như game social mobile Việt đời trước: vào nhanh, nhìn avatar/emote, hiểu luật sau một ván và có quyết định thật. Nó không được là casino, deck power, clone một game bài cụ thể hoặc nguồn currency bot/collusion dễ khai thác.

Vertical slice thành công khi người mới tự ghép được một `Mẩu Tin`, ván 2–4 người kết thúc trong khoảng 3–5 phút, người chơi hiểu lựa chọn lấy lá công khai hay rút kín và muốn rematch vì “thiếu đúng một lá/đọc đối thủ sai”, không vì đặt cược.

## 2. Non-goals

- Không cược, ante, mua lượt, cash-out, trading, loot-box card hoặc lá/deck trả phí mạnh hơn.
- Không ranked/giải lớn, spectator, guild tournament hoặc voice chat ở slice đầu.
- Không action/wild card, combo text dài, status stacking hoặc hàng chục luật ngoại lệ v1.
- Không để client shuffle, giữ hidden truth hoặc tự khai winner/reward.
- Không bắt Bài Hóng để hoàn thành main story; quest onboarding chỉ yêu cầu chơi/học, không yêu cầu thắng.

## 3. Player flow và luật v1

### 3.1 Bộ bài

- 40 lá: bốn **Chủ Đề** `Chợ / Vườn / Nước / Gió`, mỗi chủ đề có Nhịp `1..10`.
- Mỗi player nhận 7 lá; giữa bàn có **Mâm Hóng** ba lá ngửa; phần còn lại là chồng kín.
- Không rarity/power; cosmetic card back/table/emote không đổi luật.

### 3.2 Lượt

1. Lấy đúng một lá: từ chồng kín **hoặc** một trong ba slot Mâm Hóng.
2. Có thể công bố tối đa một `Mẩu Tin` hợp lệ từ tay trong lượt.
3. Bỏ đúng một lá: nếu đã lấy từ Mâm, lá bỏ lấp slot đó; nếu rút kín, lá bỏ thay slot lâu nhất và lá bị thay đi vào chồng `Tin Cũ` công khai, không trở lại deck.
4. Hết lượt. Turn timer là config; timeout dùng safe auto-discard, không random phá bộ đã công bố.

### 3.3 Mẩu Tin và kết thúc

- `Cùng Chuyện`: ba Nhịp liên tiếp cùng Chủ Đề, ví dụ `Vườn 3–4–5`.
- `Cùng Nhịp`: cùng Nhịp ở ba Chủ Đề khác nhau, ví dụ `Chợ 6 / Nước 6 / Gió 6`.
- Lá đã công bố khóa trên bàn, không dùng lại. Người đầu công bố hai Mẩu Tin thắng ván.
- Nếu chồng kín hết hoặc tới round cap: nhiều Mẩu Tin hoàn chỉnh hơn thắng; nếu bằng nhau, tổng Nhịp trên tay thấp hơn thắng; bằng tiếp thì hòa/rematch, không sudden-death kéo dài.

Luật này tạo hidden information nhẹ và đọc Mâm Hóng, nhưng không yêu cầu ghi nhớ bộ bài chuyên sâu. Bot local dùng heuristic cùng luật, không cheat xem tay người.

## 4. Rule và edge case

| Tình huống | Rule | Phản hồi người chơi |
|---|---|---|
| Mẩu Tin overlap lá | reject; mỗi card instance chỉ thuộc một set | highlight lá trùng |
| Lấy/bỏ sai slot hoặc ngoài lượt | server reject, state refresh | cue “chưa tới lượt” |
| Timeout | auto lấy kín nếu chưa lấy, auto-discard lá ít synergy nhất theo deterministic policy | countdown + AFK warning |
| Disconnect | grace/reconnect; quá TTL bot takeover hoặc forfeit theo mode | seat giữ chỗ, không lộ hand |
| Player AFK lặp | giảm/không reward, cooldown queue | không phạt currency |
| Deck/round cap | deterministic scoring + tie | result rõ, rematch nhanh |
| Quest onboarding | hoàn thành khi công bố Mẩu Tin đầu hoặc finish ván hợp lệ | không yêu cầu win |
| Party collusion/farm reward | pair-frequency/repeat-result/reward budget | casual vẫn chơi được, reward có trần |

Match state: `Lobby → Dealing → Turn(player, phase) → ResolvingPublication → Finished | Aborted`. Action: `DrawClosed`, `TakeMarket(slot)`, `Publish(set)`, `DiscardToMarket(slot, card)`, `Reconnect`, `Forfeit`.

## 5. Authority và trust boundary

- Server/trusted local host tạo seed, shuffle, deal, hidden hands, turn timer, action validation, scoring và result.
- Client chỉ nhận own hand + public table/turn/action receipt; không nhận hand/seed đầy đủ của người khác trước match end/audit policy.
- Client gửi intent với match ID, expected revision, action ID/idempotency key.
- Meta backend grant reward từ signed match result, kiểm AFK/collusion/repeat budget.
- Không tin từ client: card drawn, set valid, turn, hand, score, winner, duration hoặc reward.
- Local bot/offline practice dùng cùng pure Domain; không cấp ranked/economy production.

## 6. Data và config

| Field/ID | Owner | Source | Version/migration | Tunable? |
|---|---|---|---|---|
| ruleset/deck/topic/rank | CardGame | versioned card ruleset | ruleset version | có |
| match/seat/card instance/revision | CardGame session | runtime state | protocol/save version | không |
| timer/round cap/reconnect grace | CardGame | server ruleset | ruleset version | có |
| reward budget/AFK/collusion thresholds | Economy/Risk | remote trusted config | versioned | có |
| card face/back/table/avatar/emote/audio | Presentation | Addressables/theme | content version | cosmetic |
| tutorial/quest/dialogue | Narrative/LiveOpsProgression | graph/quest definitions | content version | có |

Topic/number/display text/icon không hard-code trong View. V1 deck chuẩn hóa; không có player-owned deck state ảnh hưởng trận.

## 7. Module/API/event

- Domain dự kiến: `BaiHongRuleset`, `CardId/CardInstanceId`, `BaiHongMatchState`, `BaiHongAction`, `BaiHongEngine`, `BaiHongScoring`.
- Application: create/join/start/submit/reconnect/finalize match; session repository, clock, random/seed, result signer ports.
- Contracts: versioned public state, private hand state, action/receipt/result; size/rate budget trước network.
- Typed events: `BaiHongMatchStartedV1`, `BaiHongStoryPublishedV1`, `BaiHongMatchCompletedV1`.
- Quest adapter project `StoryPublished/MatchCompleted`; CardGame không đọc quest. Economy grant riêng từ signed result.

## 8. UI/UX và social feel

- Author trong Editor: bàn 2–4 seat, own hand, Mâm Hóng, published sets, turn/timer, Draw, Publish, Discard, reconnect/result/rematch.
- Avatar/người chơi ngồi quanh bàn; quick emote/reaction có cooldown. Chat dùng Social policy, không voice public.
- Tap card phóng nhẹ/preview; valid set suggestion chỉ dạy tutorial/assist, có thể tắt và không auto-play.
- Opponent action animation ngắn, không trì hoãn server state; reduced motion rút gọn.
- Portrait landscape giữ own hand đọc được; không dùng tiny text trên card—Topic bằng icon/color/pattern, Nhịp bằng số lớn.
- Tutorial do NPC hướng dẫn một turn scripted, rồi practice bot; không mở rulebook dài trước khi chơi.

## 9. Online, failure và reconnect

- Casual room thuộc Activity workload; một process có thể host nhiều match sau memory/CPU/isolation benchmark.
- Action expected revision + idempotency; reconnect nhận own private snapshot qua authenticated channel.
- Server log seed commit/result hash/action audit theo retention; không log hidden hand vào client telemetry.
- AFK bot takeover chỉ ở casual; ranked deferred. Bot không nhận reward/account progression.
- Rematch tạo match/seed mới; không reuse hidden state.
- Kill switch reward riêng với play: có thể cho practice/casual không reward khi economy/risk lỗi.

## 10. Telemetry và chi phí

- Metric: tutorial set publish, rules confusion, turn time, market-vs-closed draw, near-win/rematch, AFK/reconnect, match duration, pair repetition/collusion signal.
- Cost driver thấp hơn realtime combat: room concurrency, turn action requests, snapshot/action log và result grant; không cần 60 Hz snapshot.
- Không poll mỗi frame. Server push/action receipt; timer render client từ synchronized deadline nhưng server quyết định timeout.
- Reward budget không dựa hoàn toàn vào win để giảm boosting; finish hợp lệ + performance có cap.

## 11. Test và acceptance criteria

- [ ] Pure engine deterministic shuffle/deal/action/set/scoring với injected seed/clock.
- [ ] Hidden state không xuất hiện trong opponent/public DTO/log client.
- [ ] 2/3/4 player, draw market/closed, publish, overlap reject, cap/tie, timeout và reconnect pass.
- [ ] Bot practice không đọc hand đối thủ; quest tutorial không yêu cầu win.
- [ ] Ván median khoảng 3–5 phút và ≥80% tester công bố Mẩu Tin không cần đọc guide lần hai.
- [ ] Duplicate/out-of-turn/replayed action không mutate hai lần; reward result idempotent.
- [ ] Trước public reward: AFK/collusion/load/soak/privacy/age-rating/legal review pass.

Implementation/Unity/network/backend/economy evidence là `PENDING USER-RUN/CI`.

## 12. Rollout

`bai_hong.practice_local`: scripted tutorial → bot practice → internal 2-player → 4-player casual no reward → capped creator-alpha reward. Ranked/tournament giữ off. Nếu luật v1 chậm/khó hiểu, đổi ruleset trước khi art/content lớn; không thêm wild/action card để che vấn đề core loop.

## 13. Docs phải cập nhật khi merge

- [x] GDD/feature index/START_HERE/production plan/CURRENT/changelog
- [ ] CardGame module README/Domain/Contracts/tests khi Phase 4 implement
- [ ] Backend result/reward/risk data dictionary
- [ ] Google Docs — `SYNC PENDING`
- [x] Static validation pass sau change set

## 14. Reference intent

- [AvatarHD official TeaMobi listing](https://play.google.com/store/apps/details?id=com.TeaM.Avatar) được dùng để xác nhận fantasy social mobile Việt có farm tùy biến, fishing và minigame; Bài Hóng không copy luật, card art, UI, economy hoặc asset của Avatar.
- Bài Hóng v1 là rule hư cấu của Làng Hóng. Mọi similarity với rummy/set collection phổ quát phải được legal/design review trước release; không dùng tên/face/back/layout gây nhầm với bộ bài thương mại thật.
