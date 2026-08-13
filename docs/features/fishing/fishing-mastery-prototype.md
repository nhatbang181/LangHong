# Fishing mastery prototype — Kéo–Nhả deterministic

**Owner:** Fishing module  
**Trạng thái:** Accepted — rules foundation; feel tuning pending  
**Phase:** Phase 0 solo activity proof; production scope ở Phase 4  
**Module:** Fishing  
**ADR liên quan:** [ADR-0001](../../adr/ADR-0001-modular-monolith-and-boundaries.md), [ADR-0010](../../adr/ADR-0010-event-fed-quest-objective-projection.md)  
**Canonical owner cho:** deterministic Kéo–Nhả prototype, onboarding/fail-soft và proof scope  
**Last reviewed:** 2026-08-13

## 1. Vấn đề và kết quả mong muốn

Chứng minh cơ chế riêng của Làng Hóng tạo được hai cảm giác: người mới câu common fish thư giãn, người thích mastery đọc telegraph và Kéo–Nhả đúng nhịp. Sau tutorial, ít nhất 80% tester mô tả đúng “kéo khi an toàn, nhả khi tension nguy hiểm”; common catch không thấp hơn target theo GDD.

## 2. Non-goals

- Không clone thanh giữ cá của Stardew Valley hoặc asset/UI/reference cụ thể.
- Không làm đủ Fishdex/Aquarium/tournament/24+4 species/economy ở proof đầu.
- Không dùng Animator event/Rigidbody2D làm encounter truth.
- Không grant cá/XP có giá trị online từ local/offline trace chưa xác minh.

## 3. Player flow

Đến một authored fishing spot → chọn rod/bait → quăng → bite cue → vào Kéo–Nhả → giữ Reel giảm distance nhưng tăng tension; nhả giảm tension nhưng cá kéo xa một phần → đọc telegraph/pattern → catch hoặc fail-soft → catch card/hint → giữ/bán giả lập hoặc thử lại.

Proof lane: 1 spot, 3 fish, ba behavior `Êm/Giật/Lặn`, một rod profile và tutorial. Vertical slice Phase 4 mới mở lên scope trong GDD §9.12.

### 3.1 Bốn lớp làm câu cá thú vị mà vẫn gọn

1. **Nghi thức ở địa điểm:** player phải đi tới bờ/kè/cầu, thấy ripple/bóng cá, nghe ambience và chọn một cast angle; spot là một nơi đáng nhớ chứ không phải nút menu.
2. **Đọc tính cách cá:** ba fish proof không chỉ đổi stat. Mỗi loài khóa một behavior dễ gọi tên, telegraph và một hint NPC/Fishdex; player học được điều có thể kể lại.
3. **Quyết định trước và trong encounter:** trước khi quăng chọn bait/spot/time hint; khi kéo chọn giữ tiến độ hay nhả an toàn. Không thêm nhiều gear slot trước khi hai quyết định này vui.
4. **Payoff ngoài tiền:** new catch mở Fishdex/lore, record/catch card để khoe, Aquarium/world project, đơn NPC hoặc material nối farm; common catch vẫn skip nhanh.

### 3.2 Session và quest grammar

- **3–5 phút:** ghé spot, bắt 1–3 cá hoặc kiểm crab pot; luôn có một kết quả hữu ích.
- **10–15 phút:** theo một rumor/hint, đổi bait/time-band và thử một behavior target; fail mở thêm hint thay vì xóa hết tiến độ.
- **Nhiều phiên:** hoàn Fishdex/Aquarium, personal record và authored legendary trail; không daily checklist ép đúng giờ.

Quest câu cá ưu tiên bốn dạng: `học cue`, `quan sát điều kiện`, `đóng góp Aquarium`, `giúp bến/kênh thay đổi`. Tránh “bắt 20 con cùng loài”. Main/NPC quest tính profile Thư Giãn và không yêu cầu Perfect/leaderboard. Chú Tư/Cô Mây phải phản ứng khác sau catch/record; bảng cue, phao báo hoặc Aquarium đổi nhìn thấy được để fishing nối lại world/NPC.

### 3.3 Social/MMO feel chi phí thấp

- Người chơi khác, phao, emote và rare/record reaction có thể hiện ở bờ chung; encounter/seed/reward vẫn riêng nên không sync cá theo tick giữa mọi người.
- Party tạo “ngồi cùng chỗ” và share observation ping/hint nhỏ, không buff rare rate đủ để thành bắt buộc.
- Catch card chỉ broadcast theo opt-in/new/rare/record và rate limit; không spam hub/chat.
- Tournament/leaderboard là Phase 4 gate riêng. Local proof không cần dedicated server hay cloud.

### 3.4 Vietnam fish content boundary

Pool cá/thủy sinh theo habitat nằm tại [Vietnam content atlas §18](../../../references/culture/vietnam-material-culture-and-asset-system.md#18-cá-và-thủy-sinh-candidate-atlas). Feature này chỉ promote species thuộc đúng `FishHabitatProfile` của spot; không chọn từ một danh sách “cá Việt Nam” chung.

Proof `1 spot/3 fish` ở kênh/ao nước ngọt chọn ba silhouette/telegraph khác nhau từ candidate như cá rô đồng, cá lóc, cá trê đồng, cá sặc, cá bống hoặc cá chạch **sau taxonomic/fisheries/cultural review**. Behavior `Êm/Giật/Lặn` là gameplay profile data, không khẳng định sinh học nếu chưa có evidence; mỗi species cần một observation cue thật rồi mới stylize thành pattern.

Mỗi production species có:

- `SpeciesDefinitionId` ổn định, `ScientificTaxonId`, `LocalNameKeys[]`, habitat/salinity/water/time/weather band và source date;
- conservation/catchability (`catchable`, `observation_only`, `prohibited`); protected/threatened species không biến thành rare loot;
- measure-word/localization metadata, NPC hint, catch line và translation note theo [Vietnamese Localization & Voice Guide](../../product/vietnamese-localization-and-voice-guide.md);
- ít nhất hai output-to-world như Fishdex/Aquarium, món/đơn, bait/material, NPC quest, record/story — không chỉ giá bán;
- local name không làm stable ID vì một tên có thể chỉ nhiều taxon và một taxon có thể có nhiều tên theo vùng.

Catch humor dựa vào động tác/encounter/callback, không gán loài thành “ngu/nghèo/xấu” hoặc dùng tên vùng làm punchline.

## 4. Rule và edge case

| Tình huống | Rule | Phản hồi người chơi |
|---|---|---|
| Hold Reel | distance giảm; tension tăng theo config + fish pressure | line/tension/audio phản hồi ngay |
| Release | tension hạ; distance có thể tăng trong giới hạn | thấy rõ trade-off, không mất toàn bộ progress tức thì |
| Tension đỏ | chỉ fail sau break grace liên tục | pulse/haptic/cảnh báo nguyên nhân |
| Dây quá lỏng | chỉ tuột sau slack grace liên tục | cue khác với tension cao |
| Distance về 0 | catch | animation/card, record delta |
| Input/behavior trace hết sớm | invalid/incomplete, không grant | retry hoặc reconnect result check |
| Fail tutorial/common | giữ bait theo fail-soft config, nhận hint/Insight | khuyến khích thử lại |
| Profile Thư Giãn | grace/tension/assist là ruleset riêng; không vào leaderboard chuẩn | badge/profile rõ, không shame |

State pure prototype: `Hooked → Fighting → Caught | LineBroken | HookLost`. Cast/Bite là orchestration/presentation ở proof đầu; production encounter seed quyết định behavior timeline. Mọi giá trị distance/tension dùng fixed integer; config sở hữu gain/loss/grace/duration.

## 5. Authority và trust boundary

- Client gửi intent/trace: cast intent, input sequence/tick, encounter ID, result hash và idempotency key.
- Backend xác minh: seed/ruleset/gear, duration, transition, input budget và risk tier.
- Backend quyết định: encounter/species, accepted result, quantity/quality/record/reward.
- Client được predict: toàn bộ minigame tức thời và presentation; server replay/sanity-check trước grant.
- Không tin từ client: fish/species/rarity, behavior seed, perfect, reward, duration hoặc leaderboard result.
- Local proof dùng scripted deterministic behavior và không cấp economy online.

## 6. Data và config

| Field/ID | Owner | Source | Version/migration | Tunable? |
|---|---|---|---|---|
| fish/spot/rod/bait ID | Fishing | catalogs/ruleset | alias + manifest migration | ID không remote rename |
| taxon/local-name/habitat/conservation | Fishing content + Cultural review | species catalog + evidence record | species content version | content deploy |
| initial/max distance, reel/release delta | Fishing Domain | encounter ruleset | ruleset version | có |
| tension gain/recovery, limits/grace | Fishing Domain | difficulty/profile config | ruleset version | có |
| behavior timeline/seed | Fishing backend | deterministic generator | algorithm + seed version | có |
| catch/reward/record | Fishing + Economy | trusted result/ledger | schema version | có |
| cue/card/sprite/audio | Presentation | prefab/Addressables/localization | content version | cosmetic |

Không hard-code fish tuning trong simulation hoặc MonoBehaviour. Test values chỉ là fixture.

## 7. Module/API/event

- Domain: `FishingSimulationConfig`, `FishingFightState`, `FishingSimulation`, `FishingFightInput`, `FishPressureFrame`.
- Application dự kiến: create/replay encounter, compress/validate trace, claim result qua trusted port.
- Typed event dự kiến: `FishingEncounterStartedV1`, `FishCaughtV1`, `FishingAttemptFailedV1`.
- ADR-0010 adapter nhận `FishCaughtV1`; Fishing không biết quest definition.
- World cung cấp spot/zone/time-band read model; Fishing sở hữu encounter/rule/result.

## 8. UI/UX

- Author trong Editor: fishing spot, cast/bobber, tension+distance HUD, Reel touch area, tutorial ghost, catch/fail card.
- Environment giữ tối thiểu 70% diện tích theo GDD; UI có layout tay trái, reduced motion và haptic off.
- Không dùng màu làm cue duy nhất; high tension và slack có pattern/audio/haptic khác nhau.
- Card common bỏ qua nhanh; new/rare/record mới chiếm attention lớn.

## 9. Online, failure và reconnect

- Encounter/result có idempotency key, expiry và ruleset version.
- Disconnect trước verified result: resume trace nếu seed/session còn hiệu lực; nếu không, fail-soft/refund theo ruleset, không grant cá.
- Trace quá lớn, tick bất hợp lệ, version stale hoặc impossible transition bị reject có typed reason.
- Rate limit create/result; tournament/high-value dùng replay đầy đủ và anti-tamper nghiêm hơn.

## 10. Telemetry và chi phí

- Câu hỏi: tutorial có dạy đúng; profile nào giữ được người chơi; fail do khó hay cue kém?
- Metric: catch rate theo fish/profile/device/input, fail reason, retry latency, tension danger time, tutorial comprehension, trace bytes.
- Cost: encounter/result request, trace storage/compute replay, catalog/CDN; không cần dedicated realtime server.
- Chỉ giữ raw trace theo risk/retention; metric aggregate thay cho lưu vô hạn.

## 11. Test và acceptance criteria

- [x] Pure test source cho deterministic replay, catch, line break, hook lost và grace reset.
- [ ] 1 spot/3 fish/3 behavior chạy bằng data và scripted seed.
- [ ] Một NPC hint → spot → catch/fail-soft → NPC/world reaction chạy trọn, không yêu cầu Perfect.
- [ ] ≥80% tester mô tả đúng Kéo–Nhả sau tutorial; common catch đạt GDD target.
- [ ] Thư Giãn vẫn có quyết định, không thành autoplay; Tiêu Chuẩn có Perfect/mastery rõ.
- [ ] Cue pass color-blind/reduced-motion/haptic-off và touch layout hai tay.
- [ ] Replay cùng config/behavior/input cho cùng outcome/hash; invalid trace không grant.
- [ ] Android frame time/GC/audio latency đạt budget.

Unity compile/EditMode/PlayMode/presentation/device/backend replay evidence là `PENDING USER-RUN/CI`.

## 12. Rollout

`fishing.local_proof`: dev scripted fish → internal feel test → chỉnh ruleset/tutorial → marketing capture. Economy/Fishdex/leaderboard dùng flag khác ở Phase 4; kill switch tắt reward nhưng giữ Ao Luyện Tập.

## 13. Docs phải cập nhật khi merge

- [x] GDD/research, module README, ADR-0010, feature/index/CURRENT/changelog
- [x] Pure deterministic Domain + unit-test source
- [ ] Encounter/contracts/backend replay/presentation khi implement
- [ ] Google Docs — `SYNC PENDING`
- [x] Static validation pass sau change set
