# Fishing System Design Spec

## 1. Experience promise

Fishing phải phục vụ được hai câu:

- “Tôi muốn ngồi cạnh nước, nghe nhạc và kiếm chút tiền.”
- “Tôi muốn săn một con cực khó để khoe với cả server.”

Hai trải nghiệm dùng cùng một hệ thống để tránh sản xuất hai game khác nhau.

## 2. Core loop

Chọn điểm nước → xem bóng/ripple → chọn cần/mồi → quăng → bắt tín hiệu cắn → Kéo–Nhả theo hành vi → nhận catch card → bán/giữ/hiến tặng/trưng bày.

Một lượt common fish mục tiêu 15–25 giây; rare 25–40 giây; legendary tối đa khoảng 60 giây.

## 3. Ba phase của một lần câu

### Phase A — Quăng cần

- Nhấn giữ để tăng lực, kéo nhẹ để chọn hướng, thả để quăng.
- Vòng ripple cho biết vùng có cá; Perfect Cast tăng nhẹ tỷ lệ quality/treasure, không bắt buộc.
- Auto-cast là accessibility option cho người khó thao tác drag.

### Phase B — Cá cắn

- Phao, âm thanh và haptic cùng báo hiệu; không dựa chỉ vào màu.
- Cửa sổ hook đủ rộng ở tutorial/common.
- Có Auto-hook tùy chọn trong profile Thư Giãn.

### Phase C — Kéo–Nhả

- Người chơi **giữ vùng Reel** để thu dây: khoảng cách giảm, tension tăng.
- Nhả để dây chùng: tension giảm, nhưng cá lấy lại khoảng cách.
- Cá telegraph trước khi burst; nhả đúng lúc để tránh đứt dây, kéo khi cá mệt để giành khoảng cách.
- Dây chỉ đứt nếu ở vùng đỏ liên tục khoảng 1,25–1,75 giây; hook chỉ tuột nếu quá lỏng liên tục. Một lỗi đơn không làm fail ngay.
- Tension bar dùng màu + pattern + độ rung; distance dùng thanh riêng để người chơi biết mình đang tiến bộ.

Đây là mechanic riêng, không sao chép thanh xanh bám cá của Stardew.

## 4. Fish behavior archetypes

- **Êm:** bơi đều, burst chậm; dùng để học.
- **Giật:** burst ngắn theo nhịp; kiểm tra phản xạ.
- **Chạy:** kéo dài ra xa; kiểm tra kiên nhẫn và timing.
- **Lặn:** tăng tension từ từ rồi mệt; kiểm tra quản lý tài nguyên.
- **Nhảy:** telegraph mặt nước; người chơi tap đúng nhịp để giữ hook.
- **Lừa:** giả burst một lần; chỉ dùng ở rare/legendary và luôn có cue phân biệt.

Mỗi species chọn một behavior chính và tối đa một modifier. Không dùng chuyển động random hoàn toàn.

## 5. Difficulty profiles

### Thư Giãn

- Auto-hook tùy chọn.
- Tension tăng chậm hơn khoảng 30–40%.
- Grace time dài hơn.
- Common/uncommon có chống thua liên tiếp.
- Hoàn thành Fishdex, quest và economy bình thường.
- Không ghi điểm vào tournament cạnh tranh; vẫn lưu personal best.

### Tiêu Chuẩn

- Pattern/tension chuẩn.
- Có Perfect, treasure side objective và leaderboard.
- Gear tạo thuận lợi nhưng không auto-win.

### Training Pond

- Chọn behavior để luyện, không tốn bait/thời gian server.
- Hiển thị ghost hold/release và lý do fail.
- Ba cá tutorial đầu: Êm → Giật → Lặn; con đầu bắt thành công bảo đảm.

Không cần “Hard Mode” ở launch; legendary đã đóng vai trò thử thách cao.

## 6. Perfect, failure và anti-frustration

### Perfect Catch

Điều kiện: không vào danger zone quá ngưỡng, không để hook-loose và kết thúc trong par time mềm.

Reward: tăng quality/XP và hiệu ứng catch card; không khóa species hoặc quest item sau Perfect.

### Fail-soft

- Nhận XP/Insight nhỏ và cập nhật một hint behavior trong Fishdex.
- Common bait không mất ở hai lần fail đầu tutorial.
- Legendary vừa trượt vẫn để lại “Dấu Vảy”; tích đủ dùng craft mồi gọi lại, tránh mất hàng giờ vì RNG.
- Sau hai lần trượt common/uncommon liên tiếp, hệ thống mở rộng grace âm thầm trong giới hạn; setting cho phép tắt adaptive assist.

## 7. Treasure side objective

Rương trôi xuất hiện hiếm trong Phase C. Muốn lấy rương, người chơi phải kéo qua một vùng timing phụ trong khi vẫn giữ tension.

- Reward: vật liệu nâng cần, furniture biển, bait, cosmetic nhỏ hoặc collection note.
- Rương là bonus, không chứa nhân vật/đồ premium độc quyền.
- Không xuất hiện trong tournament chuẩn hóa để tránh RNG cạnh tranh.

## 8. Economy role

### Nguyên tắc

- **Fishing = active liquidity:** tiền ngay đổi lấy sự chú ý và kỹ năng.
- **Farming = passive batch return:** lợi nhuận lớn theo chu kỳ.
- **Combat = competition/progression:** reward theo trận/mùa, không phải máy in tiền tốt nhất.

Đầu game, người chơi giỏi fishing có thể kiếm tiền/phút cao hơn farm đang chờ chín. Về mid/late game, processing, đơn hàng và farm scale tốt hơn để fishing không trở thành lựa chọn duy nhất.

### Giá trị cá

`SellValue = BaseSpeciesValue × Quality × SizeBand × MarketModifier`

- Quality chịu ảnh hưởng bởi Perfect và gear trong trần nhỏ.
- Size có randomness nhưng dùng band, không để jackpot cực đoan phá economy.
- Chợ Phiên có ngày “hải sản được giá”; server cap modifier.
- Cá dùng cho recipe, phân cá, bait, aquarium, đơn hàng và Community Aquarium — không chỉ bán.

## 9. Progression

- Level fishing mở cần, dây, phao, lure và crab pot.
- Rod nâng khả năng gắn module; line tăng grace/tension control; lure đổi encounter table.
- Upgrade giúp dễ đọc và kiểm soát, không biến legendary thành auto-catch.
- Crab pot/bẫy là đường thụ động: đặt mồi, quay lại thu tôm/cua/ốc/rác; phù hợp người không thích minigame.
- Rác có use case: recycle thành scrap, bait compost hoặc nhiệm vụ dọn kênh; không là phần thưởng rỗng.

## 10. Collection và mục tiêu dài hạn

### Fishdex

Mỗi card có silhouette, vùng, mùa/time band, thời tiết, behavior hint, personal best size, best quality và số lần bắt.

- Chưa gặp: silhouette + vùng rất rộng.
- Đã thấy/trượt: mở một hint thời gian/hành vi.
- Đã bắt: mở đầy đủ data và lore ngắn.
- Pin tối đa ba loài; HUD chỉ nhắc khi điều kiện hiện tại phù hợp.

### Community Aquarium

Người chơi hiến mỗi species một lần để hoàn thành bộ vùng/mùa. Milestone mở decoration, recipe, bait blueprint và visual upgrade cho aquarium chung.

### Personal aquarium

Đặt cá đã bắt trong nhà; giữ size/quality/owner data. Đây là sink/trưng bày, không tạo tiền vô hạn.

### Legendary fish

Soft launch có bốn con hư cấu theo vùng Việt Nam, ví dụ Cá Chép Mây, Cá Lóc Sấm, Mực Đêm Sao và Cá Trê Trăng. Mỗi con có quest/hint chain, pattern riêng và trophy; không chỉ tăng tốc ngẫu nhiên.

## 11. Nội dung Việt Nam

### Ao/ruộng/kênh

Cá rô đồng, cá lóc, cá trê, cá chép, cá diếc, lươn, cua đồng, ốc.

### Sông

Cá bống, cá ngát, cá tra/basa, tôm càng xanh và các loài hư cấu theo biome.

### Biển

Cá nục, cá thu, cá cơm, cá hồng, mực, ghẹ, tôm hùm.

Danh sách cuối cần kiểm tra sinh thái/tên địa phương và legal/IP. Art ưu tiên silhouette rõ, màu hợp vùng nước và tỷ lệ phóng đại đáng yêu.

## 12. Social fishing

- Người chơi có thể ngồi cạnh nhau và thấy phao/catch reaction, nhưng encounter/reward là riêng.
- Party có buff xã hội nhỏ: tăng tốc độ phát hiện điểm cá, không tăng rare rate lớn.
- Weekly tournament dùng rod/bait chuẩn hóa và một seed/encounter table công bằng.
- Catch card có nút khoe vào party/friends; common catch tự thu gọn để không spam.
- Bảng bạn bè hiển thị species, size và điều kiện; top reward cosmetic/aquarium trophy.

## 13. UI/UX landscape mobile

### Trạng thái khám phá

- Môi trường chiếm tối thiểu 70% màn hình.
- Top edge: spot name, time/weather và bait nhỏ gọn.
- Bottom edge: rod/bait/collection shortcut.
- Điểm nước dùng ripple/silhouette tự nhiên, không phủ icon khắp mặt nước.

### Trạng thái chiến đấu với cá

- Vùng Reel lớn ở bên phải, tối thiểu 64–72dp; dùng được một ngón cái.
- Tension bar dày ở gần vùng Reel; distance bar ngang ở trên bobber/fish panel.
- Fish telegraph nằm gần trung tâm nhìn, không bắt mắt chạy giữa nhiều góc UI.
- Cancel chỉ active trước khi hook; sau khi cá cắn cần hold xác nhận để bỏ, tránh chạm nhầm.

### Feedback

- Tap feedback 80–150ms; motion 150–300ms.
- Haptic chỉ ở bite, danger pulse và catch; không rung mỗi tick.
- Cue audio riêng cho bite, burst, danger và line recovery.
- Text/icon có contrast; tension danger có màu + sọc + âm/haptic.
- Hỗ trợ reduced motion, haptic off, left-handed layout và scale UI.

## 14. Catch card

Common catch: card nhỏ 1–1,5 giây, tap để bỏ qua.  
New/rare/record: card lớn hơn hiển thị:

- Tên species và rarity.
- Size + personal best delta.
- Quality/Perfect.
- Fishdex progress.
- Value dự kiến và lựa chọn Giữ/Bán nhanh.
- Nút Khoe chỉ xuất hiện với rare/record để tránh spam.

## 15. Backend và anti-cheat

Fishing không cần dedicated realtime server, nhưng reward cần server authority.

- Server/Cloud Code tạo encounter seed từ spot, time band, weather, bait và progression.
- Client chạy state machine deterministic và gửi input trace nén + kết quả.
- Server replay/sanity-check duration, state transitions, gear và seed trước khi grant cá/XP/leaderboard.
- Competitive tournament dùng rule set/seed table versioned.
- Transaction có idempotency key; reconnect không grant hai lần.
- Offline mode chỉ cho practice/no economic reward hoặc queue kết quả low-stakes theo policy riêng.

### Data model

`FishDefinition`: id, biome, windows, rarity, behaviorProfile, baseValue, sizeRange, artId.  
`FishingEncounter`: encounterId, seed, fishId, rulesetVersion, startedAt, expiresAt.  
`FishingResult`: encounterId, duration, inputTraceHash, perfect, size, quality, treasure.  
`FishRecord`: fishId, caughtCount, bestSize, bestQuality, firstCaughtAt.  

## 16. Soft-launch content scope

- 3 biome: ao/kênh, sông, biển.
- 24 species thường/hiếm + 4 legendary.
- 6 behavior profiles dùng lại có tham số.
- 3 rod tier, 3 line, 4 lure/bait và 2 crab pot tier.
- 1 Community Aquarium room + personal aquarium cơ bản.
- 1 weekly tournament rule set.
- 12 recipe/order hooks nối với farm.

Vertical slice chỉ cần 8 species, 3 behavior, 1 legendary, 2 rod tier và một spot.

## 17. Balance targets ban đầu

- Tutorial fish: 100% thành công nếu làm theo cue.
- Common sau tutorial: 90–98% catch rate.
- Uncommon: 75–90%.
- Rare: 50–70% ở Standard với gear phù hợp.
- Legendary: 20–40% mỗi encounter sau khi đã học pattern; có Dấu Vảy chống RNG kéo dài.
- Không quá hai lần fail common/uncommon liên tiếp cho người mới trước adaptive assist.
- Perfect rate common mục tiêu 25–45% sau một giờ chơi; không quá dễ ngay lần đầu.

Các số này là target playtest, không phải giá trị khóa.

## 18. Telemetry và test plan

- Tutorial completion và thời gian hiểu hold/release.
- Catch/fail rate theo species, device, input profile và fishing level.
- Fail reason: tension high, hook loose, missed bite, quit.
- Retry rate sau fail và exit rate khỏi mode.
- Relaxed/Standard adoption và switch rate.
- Income/phút so với farming/combat theo progression.
- Fishdex completion, pinned hints và wiki-exit proxy nếu có.
- Session length, ambience idle time và audio-on rate.
- Reported frustration sau chuỗi fail; survey một câu sau buổi test, không bật trong live thường xuyên.

### Playtest gates

- Ít nhất 80% tester mới mô tả đúng cơ chế Kéo–Nhả sau tutorial.
- Người chơi Relaxed vẫn nói mình “đang câu”, không phải chỉ xem auto-play.
- Người thích skill thấy Perfect/legendary đủ chiều sâu.
- Không nhóm input/device nào có catch rate common thấp hơn mục tiêu quá 10 điểm phần trăm.
- Fishing không tạo quá 35–40% tổng soft currency ở midgame nếu farm/combat đều được sử dụng.

## 19. Kết nối với farm

- Giun/côn trùng và nông sản chế biến thành bait.
- Cá/rác tái chế thành phân, recipe hoặc vật liệu trang trí.
- Ao farm có thể trưng cá/nuôi một số loài sau khi bắt, nhưng không nhân bản legendary.
- Đơn hàng kết hợp nông sản + cá tạo lý do chơi cả hai mode.
- Không tạo vòng lặp vô hạn cá → phân → cây → bait → cá mà không có giới hạn/chi phí.

