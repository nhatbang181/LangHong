# ADR-0014: Chance-based social activity phải miễn phí, không đặt cược và reward không phụ thuộc may rủi

**Trạng thái:** Accepted  
**Ngày:** 2026-08-13  
**Owner:** Product Lead + Technical Lead  
**Thay thế bởi:**

## Bối cảnh

Người dùng đề xuất thêm lô đề/xổ số như minigame Việt Nam. Một hoạt động gọi số kiểu hội làng có thể tạo social moment rất hợp Làng Hóng, nhưng nếu nhận tiền/vật có giá trị để đổi lấy cơ hội nhận prize theo ngẫu nhiên, sản phẩm tiến gần mô hình xổ số/cờ bạc được quản lý chặt.

Pháp luật Việt Nam mô tả kinh doanh xổ số là thu tiền tham gia dự thưởng trên kết quả ngẫu nhiên rồi trả thưởng; Bộ luật Hình sự và hướng dẫn chính thức xử lý hành vi đánh bạc trái phép được/thua bằng tiền hoặc hiện vật. Google Play chỉ cho real-money gambling/lottery theo quy trình, giấy phép, market và age restriction nghiêm; Apple yêu cầu legal vetting/licensing/geo restriction cho real-money gaming và lotteries. Chính sách có thể đổi, nên architecture phải loại rủi ro ngay trong capability graph thay vì chỉ sửa copy trước submission.

## Decision drivers

- giữ bản sắc lô tô hội chợ Việt Nam và social fun;
- tránh real-money gambling, cash-out, RMT, pay-to-win và loss-chasing;
- bảo vệ người chơi nhỏ tuổi/người dễ tổn thương và giảm age-rating/store-review risk;
- reward/economy vẫn server-authoritative, idempotent và audit được;
- feature có thể kill-switch theo market mà không ảnh hưởng core game;
- solo team không gánh licensing, geofencing, responsible-gambling và financial/compliance operations.

## Các phương án

### A — Mô phỏng lô đề/xổ số thật, cho đặt Xu Hóng hoặc mua vé

Đúng trực tiếp đề xuất bề mặt nhưng tạo vòng `consideration/chance/prize`, thúc đẩy farm account/RMT, làm rối economy và có thể yêu cầu license, age gate, geo restriction cùng store review chuyên biệt. Loại.

### B — Social casino dùng tiền ảo không cash-out

Giảm một phần real-world-value risk nhưng vẫn chuẩn hóa hành vi cược, có near-miss/loss-chasing, tăng rating và dễ trượt sang bán lượt/card. Không phù hợp fantasy family-friendly/social-safe. Loại.

### C — Lô Tô Hội Làng miễn phí, một cơ hội ngang nhau, reward chance-neutral

Giữ nhịp hồi hộp/call-out/văn hóa hội chợ. Không buy-in, không bán thêm card/reroll, không kết quả thật, không cash-out/trade. Chance chỉ quyết định khoảnh khắc completion/celebration; reward có giá trị theo participation/milestone cố định. Chọn.

### D — Không làm hoạt động gọi số

Rủi ro thấp nhất nhưng bỏ một social ritual dễ hiểu và chất Việt. Giữ làm rollback nếu legal/platform/cultural test không đạt.

## Quyết định

Chọn C với các invariant bắt buộc:

1. Tên player-facing là **Lô Tô Hội Làng** hoặc tên hội chợ tương đương; không dùng “lô đề” trong product copy/marketing.
2. Entry là miễn phí. Mỗi participant có số card/cơ hội ngang nhau theo ruleset; không IAP, soft-currency buy-in, stake, pot, paid extra card, reroll hoặc odds boost.
3. Không kết quả xổ số thật, brand/tỉnh/vé/tỷ lệ cược thật, affiliate, companion app hoặc quảng cáo dịch vụ cờ bạc.
4. Không cash-out, prize vật thật, redeem code, player transfer/trade/gift hoặc reward có real-world monetary value.
5. Reward kinh tế chỉ theo round participation/milestone deterministic, không phụ thuộc card, draw, pattern thắng, thứ tự `HÔ!` hay may rủi. Cosmetic celebration/stat flavor được phép nhưng không chuyển đổi.
6. `SocialActivities` sở hữu card/draw/pattern/result; `InventoryEconomy` sở hữu chance-neutral ledger. Server quyết định toàn bộ state quan trọng, dùng idempotency/audit/rate limit; client không gửi kết quả đáng tin.
7. Random implementation qua audited port; ruleset/version/seed commit/result có bounded audit. Không dùng animation/audio/client clock làm truth.
8. Feature flag + market eligibility + kill switch là bắt buộc. Legal counsel, Apple/Google policy, IARC/age-rating và market review phải có evidence trước public rollout và được review lại trước mỗi material monetization/reward change.
9. Monetization chỉ được áp dụng cho cosmetic chung không đổi entry/card/draw/result/reward/reach. Không đặt purchase CTA trong claim/loss/rematch pressure moment.
10. Nếu bất kỳ yêu cầu nào cần phá invariant 1–9, phải tạo ADR mới và không được ship bằng “live tuning”.

Đây là product/architecture safety boundary, không phải kết luận pháp lý rằng mọi implementation miễn phí tự động hợp pháp ở mọi thị trường.

## Hệ quả

### Tích cực

- Giữ social tension và flavor Việt mà không tạo economy faucet theo may rủi.
- Claim latency không tạo lợi ích kinh tế; nhiều người có thể đồng thắng.
- Scope backend/ops nhỏ hơn real-money lottery rất nhiều.
- Có module boundary/test rõ để ngăn feature trượt thành gambling qua content update.
- Kill-switch được theo market mà không migrate ví hoặc refund stake.

### Tiêu cực

- Không đáp ứng fantasy “đánh con số ăn tiền”; người tìm gambling có thể thấy reward nhẹ.
- Cần đầu tư MC copy/audio/accessibility để activity tự vui thay vì dựa jackpot.
- Vẫn cần legal/store/age-rating review vì hình thức gọi số có thể bị nhìn như simulated gambling.
- Audit/fairness/reconnect cho feature social nhỏ vẫn có chi phí kỹ thuật.

### Rủi ro và cách giảm

- **Copy/visual trượt thành xổ số thật:** content lint + cultural/legal review; cấm chip, vé thật, odds, “đổi đời”.
- **Reward update phá chance-neutral:** Economy dependency test và config validator chặn reward condition theo win/draw/card.
- **Paid cosmetic bị hiểu là mua cơ hội:** tách store khỏi join/card/claim flow; app-review notes mô tả rõ invariant.
- **Người chơi farm AFK:** fixed/capped participation eligibility, reward nhỏ, không transferable; đo activity fun khi reward bằng 0.
- **Policy/law đổi:** review cadence trước market rollout/store submission; remote disable không phá save.
- **Scope creep:** implementation chỉ được scheduling sau deterministic Phase 2 minigame proof; không là soft-launch commitment mặc định.

## Cổng xác nhận

ADR giữ Accepted cho boundary; feature chỉ từ `Exploring` sang implementation khi:

- legal counsel + target-market/store/age-rating review có evidence và không yêu cầu invariant khác;
- một deterministic social minigame đã chứng minh invite → play → rematch;
- ruleset/reward schema và static dependency test chứng minh không có consideration/paid chance/chance-based value reward;
- prototype zero-reward vẫn đạt fun/rematch/usability gate;
- server fairness/idempotency/reconnect/kill-switch test plan được khóa;
- content/native review chấp thuận name/call-pack/visual direction.

Fail legal/store/cultural/fun gate thì chọn D: không public feature; giữ asset/call pack ngoài runtime hoặc chuyển thành hoạt động deterministic không gọi số.

## Migration/rollback

- Feature mặc định disabled; mở theo environment/market/cohort.
- Rollback đóng queue, để round kết thúc hoặc cancel không mất giá trị, dừng reward schedule và giữ stat schema đọc được.
- Không có refund/migration pot vì không buy-in/stake.
- Nếu cần bỏ chance, giữ booth/MC/social meter và thay draw bằng pattern/rhythm sequence deterministic dưới spec/ADR mới.

## Nguồn

- Chính phủ Việt Nam, Nghị định 30/2007/NĐ-CP về kinh doanh xổ số: https://vanban.chinhphu.vn/default.aspx?docid=20861&pageid=27160
- Chính phủ Việt Nam, Nghị định 78/2012/NĐ-CP sửa đổi Nghị định 30/2007: https://vanban.chinhphu.vn/?docid=163973&pageid=27160
- Cơ sở dữ liệu quốc gia về văn bản pháp luật, Bộ luật Hình sự 100/2015/QH13: https://vbpl.vn/tw/Pages/vbpq-print.aspx?ItemID=96122&dvid=13
- Cổng Thông tin điện tử Chính phủ/Bộ Công an, giải thích Điều 321 về đánh bạc trái phép: https://xaydungchinhsach.chinhphu.vn/khi-nao-danh-bac-se-bi-xu-ly-hinh-su-che-giau-viec-danh-bac-se-bi-phat-bao-nhieu-tien-119240207153645943.htm
- Google Play, Real-Money Gambling, Games, and Contests: https://support.google.com/googleplay/android-developer/answer/9877032
- Apple, App Review Guidelines §5.3 Gaming, Gambling, and Lotteries: https://developer.apple.com/app-store/review/guidelines/#gaming-gambling-and-lotteries

