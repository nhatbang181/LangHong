# Social World, Party và Community Sharding

**Loại:** research + design translation; requirement production được promote sang GDD/spec/ADR  
**Last researched:** 2026-08-13  
**Canonical research cho:** social loop, Play Together/Palia/Sky comparison và clean-room lessons

## 1. Mục tiêu trải nghiệm

Làng Hóng phải tạo được vòng lặp xã hội có chủ đích:

**Thấy người → chào/rủ → lập party → chơi cùng → nhận kỷ niệm/phần thưởng → giữ liên lạc → hẹn lần sau.**

Social không chỉ là đứng trong hub và nhìn avatar. Mỗi màn hình phải giúp người chơi đi từ “thấy ai đó” tới “làm một việc cùng nhau” trong tối đa hai thao tác.

## 2. Vai trò economy

Bốn nguồn Xu Hóng cốt lõi:

1. Nông trại.
2. Câu cá.
3. Combat.
4. Bài Hóng/đánh bài kỹ năng, không đặt cược.

Social minigame vẫn có thưởng nhưng không phải nguồn kinh tế chính:

- Thưởng chính: Vé Hội, tiến độ nhiệm vụ, sticker, emote, pose, badge và đồ trang trí sự kiện.
- Có Xu Hóng nhỏ ở lần chơi đầu/ngày và nhiệm vụ party, sau đó giảm dần.
- Mục tiêu tổng nguồn Xu Hóng từ social minigame dưới khoảng 5–10%; không cho AFK farm.
- Không buff tiền trực tiếp chỉ vì ở trong party; tránh ép người chơi solo phải lập nhóm giả.

## 3. Party

### Phạm vi launch

- Tối đa 4 người; phù hợp minigame, câu cá nhóm và chuyển khu trên mobile.
- Party tồn tại xuyên khu vực và xuyên hoạt động, không bị giải tán khi rời hub.
- Join policy: Chỉ mời / Bạn bè được vào / Mở theo mã.
- Leader có thể chọn hoạt động; bắt đầu cần ready-check nếu kéo người chơi khỏi khu hiện tại.
- Nếu leader mất kết nối, chuyển leader sau grace period; không giải tán ngay.

### Luồng rủ chơi

- Chạm người gần đó → **Rủ chơi** → chọn activity → người nhận thấy card có tên hoạt động, thời lượng dự kiến và số chỗ.
- Từ Friends/Recent Players có nút **Tham gia** nếu quyền riêng tư và activity cho phép.
- Sau một minigame, màn kết quả có: Chơi lại / Đổi trò / Kết bạn / Về cùng party.
- Party tray luôn hiện tối đa bốn portrait, leader, trạng thái Ready/Busy, khu hiện tại và nút Đến bên bạn.

## 4. Minigame xã hội

### Nguyên tắc

- 60–180 giây, giải thích dưới 15 giây.
- 2–4 người, có thể queue party hoặc ghép thêm người.
- Một nút chính + di chuyển; không cạnh tranh control với chat/emote.
- Fail vẫn tạo khoảnh khắc hài; không loại người chơi sớm rồi bắt họ ngồi xem.
- Có co-op và party-vs-party; không chỉ free-for-all.

### Bộ launch đề xuất

- **Nhảy Sạp:** rhythm co-op; cả nhóm giữ chuỗi và cứu nhịp cho nhau.
- **Ném Vòng Hội Làng:** timing/aim ngắn, chơi cá nhân hoặc 2v2.
- **Chuyền Nước:** relay co-op, người sau phải đọc hướng người trước.
- **Bắt Đom Đóm:** chạy trong khu nhỏ, đom đóm hiếm cần hai người kẹp hướng.
- **Kéo Co Phố:** 2v2 đọc nhịp, có comeback nhưng không rubber-band vô lý.
- **Trốn Mưa Chợ:** party chạy nhặt đồ và trú đúng mái hiên trước khi mưa tới.

Chỉ làm ba trò ở soft launch; các trò còn lại là rotation sau dữ liệu thật. Giữ một control grammar chung để giảm chi phí tutorial và sản xuất.

## 5. Bài Hóng — trụ cột economy riêng

Đánh bài được tách khỏi social minigame vì là một trong bốn nguồn economy chính.

- Game bài hư cấu, 2–4 người, một ván 3–5 phút.
- Bộ bài/rule chuẩn hóa; không bán lá bài mạnh, không deck power trả phí.
- Không đặt cược, không ante, không chuyển tiền/vật phẩm trực tiếp giữa người chơi và không cash-out.
- Reward đến từ hoàn thành ván, performance và nhiệm vụ; server cấp theo budget ngày/tuần và phát hiện AFK/collusion.
- Casual cho party; ranked hoặc giải tuần chỉ mở sau khi rule set đủ skill, reconnect và anti-collusion ổn định.
- Shuffle/seed và kết quả do server xác thực; lịch sử ván ngắn hỗ trợ khiếu nại/gian lận.

Mục tiêu thiết kế chi tiết của Bài Hóng cần một prototype riêng trước khi khóa luật, tránh vô tình sao chép một game bài thương mại hoặc tạo cảm giác cờ bạc.

## 6. Emote, tương tác nhanh và biểu cảm chung

- Tap nút emote mở tám ô yêu thích; hold mở wheel đầy đủ.
- Bốn quick ping không cần chat: Xin chào / Chơi cùng không? / Chờ mình / Cảm ơn.
- Emote có thể “bắt cặp”: high-five, đập tay, chụp ảnh, ngồi ghế, câu cạnh nhau. Người kia phải chấp nhận với tương tác đụng chạm/di chuyển avatar.
- Prop emote tạo khoảnh khắc khoe nhưng không chặn đường, che UI hoặc gây âm thanh spam.
- Cooldown ngắn theo nhóm emote; mute emote/audio riêng.
- Vector icon thống nhất; vùng chạm tối thiểu 48dp, phản hồi 80–150ms, motion 150–300ms và có reduced motion.

## 7. Chat

### Kênh launch

- **Gần đây/Khu vực:** chỉ người trong cùng public zone/shard; tự mất khi rời khu.
- **Party:** xuyên khu và hoạt động.
- **Phòng:** tồn tại trong minigame/private room.
- **Bạn bè 1:1:** directed message; chỉ bạn bè đã đồng thuận và online ở MVP.
- **Kênh Làng:** bounded world-feel cohort theo safety/ngôn ngữ/region/capacity; mở sau Zone/Party/DM proof.
- **Loa Làng:** highlighted recruitment/home/event broadcast, stricter moderation/cooldown và mute/report; không pay-to-bypass.
- **Hệ thống:** lời mời, kết quả, moderation và thông báo sự kiện; không cho người chơi gửi vào đây.

Không có mega world-chat firehose. Kênh Làng rollout read-only/preset → percentage free text; Loa Làng chỉ sau moderation/cost/Economy transaction gate. Crew chat chỉ mở cùng Crew.

### UX landscape mobile

- Chat mặc định thu gọn thành 2–3 dòng gần nhất, không che nhân vật hoặc control.
- Tap mở drawer có tab, unread badge, reply nhanh và nút Report trên từng message.
- Khi bàn phím mở, game chuyển sang safe idle; không đặt control gameplay dưới bàn phím.
- Thông báo DM/party được gom, không toast liên tục giữa combat/minigame.
- Có DND/Busy/Invisible, chặn DM ngoài Friends và mute theo kênh.

### Safety

- Filter tiếng Việt, rate limit, chặn link ở launch và cooldown message lặp.
- Block áp dụng đồng thời chat, invite, teleport, presence chi tiết và social matchmaking.
- Report đính kèm message context có giới hạn; lưu theo chính sách riêng tư.
- Với tài khoản trẻ, mặc định DM chỉ từ bạn bè và teleport cần quyền rõ ràng.

## 8. Đến bên bạn và Follow Party

**Đến bên bạn** không dịch chuyển tới tọa độ chính xác; nó đưa người chơi tới cổng/điểm tập kết gần bạn để tránh stalking và lỗi va chạm.

Điều kiện:

- Chỉ Friends/Party; người đích cho phép Join.
- Không vào ranked, tutorial, cutscene, farm/home riêng tư hoặc instance đã khóa.
- Có cooldown chống spam và xác nhận khi phải rời hoạt động hiện tại.
- Shard còn chỗ thì cấp join reservation ngắn; shard đầy thì ưu tiên chuyển cả party sang một shard tương thích mới.
- Block hoặc Invisible làm mất khả năng join/presence chi tiết ngay.

**Follow Leader** là tùy chọn; khi leader qua cổng, thành viên nhận toast “Đi cùng” thay vì bị kéo bất ngờ. Sau khi một người load xong, party tray vẫn giữ trạng thái/reconnect.

## 9. Community: chia khu chức năng + shard động

### Câu trả lời ngắn

Có chia khu vực, nhưng không chia người chơi bằng một danh sách server thủ công. Backend/account/economy là một thế giới chung; mỗi public zone có nhiều bản sao realtime.

### Soft-launch topology

1. **Quảng Trường–Chợ:** spawn, bảng tin, Chợ Nông Sản, Studio và Tiệm Net.
2. **Bến–Khu Vui Chơi:** câu cá social, bàn Bài Hóng, arcade/minigame và Chợ Đêm.
3. **Hometown:** khu dân cư được gán theo friends/party/recent players; nhà và farm là instance riêng.

Mỗi public shard mục tiêu 20–30 người. Sự kiện sân khấu có thể dùng instance riêng hoặc tăng capacity sau load test; không mặc định nhồi hàng trăm avatar vào một scene mobile.

### Shard Router ưu tiên

1. Party đang đi cùng.
2. Bạn bè online có quyền join.
3. Crew/Cặp Bài Trùng sau launch.
4. Người vừa chơi cùng/recent positive interaction.
5. Ngôn ngữ, latency, capacity và cân bằng tải.

Giữ sticky shard khoảng 20–30 phút để người chơi không thấy đám đông đổi liên tục. Khi full, router cấp reservation cho party hoặc tìm shard chứa nhiều bạn nhất. UI không cần server browser ở launch; chỉ cần Đến bên bạn, Đổi khu và mã phòng.

## 10. Backend

- `PresenceActivity`: availability, zoneType, activityType, joinable, partyId; không công khai tọa độ.
- `PartyState`: partyId, leaderId, members, joinPolicy, targetActivity, readyState, reservationToken.
- `ZoneShard`: shardId, zoneType, region, capacity, population, rulesetVersion.
- `ActivitySession`: sessionId, activityId, partySlots, joinPolicy, network/reward state.
- `SocialRelationship`: friend/block/close-friend, privacy overrides, createdAt.
- `ChatChannelRef`: zone/party/room/DM/world-cohort/world-broadcast, canonical audience/policy version, moderation session ID, cursor và retention policy.

UGS Friends Presence hỗ trợ availability/activity metadata; MPS Sessions quản lý nhóm người chơi và join flow. Party là lớp sản phẩm bền hơn một match session: nó tạo/rời activity session nhưng không bị thay thế bởi session đó.

Reward minigame, Bài Hóng và combat đều qua server/Cloud Code với idempotency key. Shard server chỉ phát sự kiện gameplay; không tự sửa inventory trực tiếp.

## 11. KPI và gate

- Tỷ lệ người thấy player khác rồi có positive interaction trong 60 giây.
- Invite sent → accepted; accepted → activity started; party rematch/continue rate.
- Tỷ lệ dùng Đến bên bạn thành công và lý do thất bại: full/private/busy/cooldown.
- Party activities mỗi DAU, số người chơi lại với cùng người trong bảy ngày.
- Chat participation, quick-ping adoption, DM opt-out và unread overload.
- Report/block/mute theo kênh, thời gian xử lý và repeat-offender rate.
- Shard population p50/p95, friend co-location rate, transfer failure và reconnect success.
- Xu Hóng từ social minigame dưới 5–10%; bốn economy pillar không nguồn nào vượt khoảng 40% ở nhóm sử dụng nhiều mode.

Gate trước khi mở thêm zone: friend co-location cao, chuyển zone ổn định, public shard p50 không tạo cảm giác vắng và moderation xử lý kịp volume chat hiện tại.

## 12. Research nhà, bạn bè và relationship — clean-room

### 12.1 Play Together: chuỗi hành động tạo cảm giác social

Nguồn chính thức cho thấy Play Together không dựa vào một feature đơn lẻ mà nối nhiều entry point ngắn:

- Friends cho biết trạng thái online và mở Follow, Summon, Home Parties/minigames; Follow đưa mình tới bạn, còn Summon là lời đề nghị bạn di chuyển tới mình, đều giới hạn giữa bạn bè ([Friends](https://help-playtogether.haegin.kr/hc/en-us/articles/1500008522441-What-are-Friends), [Follow](https://help-playtogether.haegin.kr/hc/en-us/articles/1500008520281-What-is-Follow), [Summon](https://help-playtogether.haegin.kr/hc/en-us/articles/1500008520401-What-is-Summon)).
- Home Party là event mời người khác tới nhà hoặc ghé nhà người khác; người chơi host/join từ Phone hoặc Home Party Building ([khái niệm](https://help-playtogether.haegin.kr/hc/en-us/articles/1500008525081-What-is-a-Home-Party), [host](https://help-playtogether.haegin.kr/hc/en-us/articles/1500008524841-How-can-I-host-a-Home-Party), [join](https://help-playtogether.haegin.kr/hc/en-us/articles/1500008498482-How-can-I-join-a-Home-Party)). Bài học là có cả entry point nhanh trong menu lẫn landmark trong world; không cần buộc người chơi tự đi tìm đúng cửa nhà.
- House Decoration tách interior categories và exterior house/floor/nameplate/fence; edit mode cho move/rotate/retrieve ([decoration](https://help-playtogether.haegin.kr/hc/en-us/articles/1500008806361-What-is-House-Decoration), [placement](https://help-playtogether.haegin.kr/hc/en-us/articles/1500008786522-How-do-I-place-furniture)). Một trang hiện ghi cap 400 món trong khi update cũ từng nêu cap khác, cho thấy placement budget là constraint kỹ thuật phải đo và có UI counter, không phải con số để sao chép ([current limit](https://help-playtogether.haegin.kr/hc/en-us/articles/1500008805721-How-many-furniture-items-can-I-place-in-my-house), [older update](https://help-playtogether.haegin.kr/hc/en-us/articles/4408927382041-Nov-8th-Update-Details)).
- Update chính thức từng thêm ghé nhà khi chủ offline. Điều này chứng minh snapshot/read-only visit có giá trị riêng với realtime party và giúp nhà luôn “có ích” mà không cần owner online ([June 16th 1.41.0 update](https://help-playtogether.haegin.kr/hc/en-us/articles/7512157676441-June-16th-1-41-0-Update-Details)).
- Message hỗ trợ gửi/nhận, reply, trang trí thư và gift; đây là lớp khác với chat bubble realtime ([Messages](https://help-playtogether.haegin.kr/hc/en-us/articles/10958509246873-What-are-messages)). Làng Hóng nên bắt đầu friend-only online DM/preset postcard rồi mới mở inbox free text vì retention và moderation cost.
- Couple dùng mutual request, closeness/daily missions và unlock paired effect/emote. Nhưng hệ thống cũng khóa breakup bảy ngày, xóa record khi breakup và không cho block partner ([Couple](https://help-playtogether.haegin.kr/hc/en-us/articles/30512123840153-Couple)). Ba điểm sau không phù hợp safety-first của Làng Hóng: Tri Kỷ phải hủy ngay được, block luôn khả dụng, kỷ niệm cá nhân không bị dùng làm đòn phạt.
- Block chính thức ngăn người bị chặn vào nhà và kick nếu đang ở trong nhà ([Block behavior](https://help-playtogether.haegin.kr/hc/en-us/articles/10995971974169-What-happens-if-I-block-someone)). Làng Hóng đi xa hơn: policy block phải đối xứng và cùng lúc chặn discovery, presence, DM, invite, teleport, home/farm và paired interaction.

### 12.2 Hai case bổ sung đáng học

- Palia Home Tours và housing QoL cho thấy creator loop cần object counter, thông báo visitor join/leave và reaction history; Palia cũng ghi nhận bug/crash/performance quanh layout lớn, nên budget ceiling và target-device profile phải là acceptance criterion chứ không phải việc tối ưu sau ([Palia 0.183](https://www.palia.com/news/patch-183)). Làng Hóng không đưa reaction ranking/reward vào launch vì dễ tạo bot và áp lực nổi tiếng.
- Sky tổ chức friendship thành tier tương tác, cho shared activity tăng quan hệ và mở paired emote; bản cập nhật mới nhấn mạnh nhiều đường tiến triển thay vì bắt mua/unlock tuyến tính ([Sky friendship system](https://thatgamecompany.helpshift.com/hc/en/17-sky-children-of-the-light/faq/1453-what-is-the-player-to-player-friendship-system-how-do-i-unlock-abilities-with-my-friend/)). Làng Hóng dịch thành shared quest/memory/pose không power, không streak và không IAP closeness.

### 12.3 Translation đã promote

| Insight | Promote sang owner | Clean-room rule |
|---|---|---|
| home party + offline visit | [Housing spec](../../docs/features/housing/personal-home-and-interactive-furniture.md) | typed invite, snapshot async, DGS theo demand |
| Follow/Summon | [Social relationship spec](../../docs/features/social/friendship-close-bond-visits-and-private-messaging.md) | consent + JoinGrant + spawn tại gate, không exact coordinate |
| Hometown cảm giác có hàng xóm | [ADR-0012](../../docs/adr/ADR-0012-instanced-home-neighborhood-and-social-access.md) | façade directory sticky, không mega-server hay địa chỉ cố định |
| Couple/friendship progression | Social relationship spec | Tri Kỷ inclusive, hủy/block an toàn, cosmetic/shared-memory only |
| placement/object budget | Housing spec | versioned device profile + counter + validation; không copy cap |
| house ranking/reaction | Housing rollout | preset reaction không economy trước; public showcase qua safety/cost gate |

Không sao chép map layout, tên menu, icon, pricing, exact capacity, progression currency, furniture set hoặc text từ game tham khảo.
