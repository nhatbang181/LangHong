# Fishing Research — Index

## Mục đích

Thư mục này là nguồn tham chiếu riêng cho hệ thống câu cá của **Làng Hóng**. GDD chính chỉ giữ quyết định sản phẩm; toàn bộ review tích cực/tiêu cực, phân tích reference và đặc tả chi tiết nằm ở đây để không làm tài liệu chính quá nặng.

## Cấu trúc

- `research-synthesis.md` — tổng hợp tín hiệu từ Reddit, YouTube, ghi chú của chủ dự án và bảy ảnh reference.
- `design-spec.md` — thiết kế gameplay, economy, collection, UI/UX, accessibility, backend và mục tiêu cân bằng.
- `raw/reddit-discussion-vi.txt` — nội dung thảo luận Reddit do người dùng cung cấp.
- `raw/youtube-transcript-dtn-gamer-vi.txt` — transcript YouTube do người dùng cung cấp.
- `images/01-fish-catalog-prices-xp.png` — catalog cá, mùa, giá và XP.
- `images/02-environment-casting.png` — nhân vật câu trực tiếp trong môi trường.
- `images/03-species-poster.png` — poster bộ sưu tập loài cá.
- `images/04-pier-and-fishing-ui.png` — bố cục bến câu và HUD/minigame.
- `images/05-collection-tracker.png` — checklist Fishdex.
- `images/06-catch-card.png` — khoảnh khắc khoe cá vừa bắt.
- `images/07-minigame-guide.png` — nhu cầu hướng dẫn và làm dễ cơ chế.

## Kết luận một trang

Review không cho thấy “mọi người thích” hoặc “mọi người ghét” câu cá. Nó cho thấy hai nhóm người chơi có nhu cầu trái ngược:

1. **Người chơi thích mastery:** muốn minigame có kỹ năng, tiền tốt, cá hiếm, Perfect catch, kho báu và mục tiêu sưu tầm.
2. **Người chơi thích cozy:** muốn tiếng nước, nhịp chậm, một hoạt động có thể chơi khi nghe nhạc/podcast và không bị phạt nặng.
3. **Người ghét fishing:** thường ghét vì tutorial kém, cá thoát quá nhanh, control trên mobile/controller khó, một lần thất bại làm mất nhiều thời gian và game bắt buộc câu để hoàn thành tiến trình.

Vì vậy hệ thống đề xuất dùng **một core mechanic Kéo–Nhả** nhưng có hai profile:

- **Thư Giãn:** auto-hook tùy chọn, tension chậm hơn, cá thường rất khó thoát; nhận đủ collection/economy cơ bản.
- **Tiêu Chuẩn:** pattern đầy đủ, Perfect bonus, treasure risk/reward và đủ điều kiện cho leaderboard.

Không khóa Fishdex hoặc cốt truyện sau độ khó cao. Cạnh tranh dùng cần/mồi chuẩn hóa; người muốn thư giãn vẫn hoàn thành game.

## Quyết định đã khóa

- Fishing là nguồn **tiền chủ động tốt đầu game**, trong khi farm là thu nhập bất đồng bộ; hai hệ không giẫm chân nhau.
- Tutorial fish đầu tiên bắt thành công 100%; common fish có catch rate mục tiêu ít nhất 90% sau tutorial.
- Cá thất bại không biến mất ngay khỏi khu vực; người chơi nhận một hint về hành vi và XP nhỏ.
- Fishdex hiển thị hint trong game, giảm việc phải tra wiki.
- Có cá huyền thoại, personal best, aquarium, Community Aquarium và treasure chest phụ.
- Có crab pot/bẫy thụ động cho người không thích minigame.
- Tất cả reward, rare spawn và leaderboard được xác thực bằng backend.

## Hạn chế của nguồn

Đây là research định tính, không phải khảo sát đại diện. Reddit có self-selection; transcript YouTube phản ánh một creator và phần lớn bối cảnh cuối game. Các kết luận cần được kiểm chứng bằng prototype và telemetry thật.

