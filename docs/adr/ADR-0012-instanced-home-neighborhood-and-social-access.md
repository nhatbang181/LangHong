# ADR-0012: Nhà instance theo demand, Hometown directory và quyền social thống nhất

**Trạng thái:** Accepted  
**Ngày:** 2026-08-13  
**Owner:** Technical Lead / Product  
**Thay thế bởi:**

## Bối cảnh

Làng Hóng cần cảm giác “về nhà rồi bước ra là gặp cả xóm”, mời bạn, ghé nhà khi chủ online hoặc xem nhà trưng bày khi chủ vắng. Nếu mỗi căn nhà là một scene/server tồn tại 24/7, chi phí và vận hành vượt quá khả năng solo. Nếu chỉ có menu async, game mất cảm giác MMO/nhập vai và không tạo được khoảnh khắc cùng dùng nội thất.

Quyết định này mở rộng [ADR-0009](ADR-0009-zone-scene-addressables-and-server-topology.md): Home là zone instance, Hometown là public community shard, còn relationship/DM/invite thuộc meta/social service. Nó không chọn transport, hosting provider hoặc database cụ thể.

## Decision drivers

- người chơi về nhà/ra xóm/mời bạn trong luồng ngắn và nhất quán;
- solo home và offline visit không tiêu dedicated compute minute;
- public shard không tải full layout của hàng trăm/nghìn nhà;
- block/privacy có hiệu lực đồng nhất trên discovery, invite, DM, teleport và visit;
- layout persistence/versioning độc lập scene/prefab/Addressables;
- có thể thêm outdoor room, co-decorate và public home party mà không migration topology lớn;
- cost đo được theo snapshot byte, request và active visit-session minute.

## Các phương án

### A — Hometown seamless chứa nhà thật, mỗi nhà luôn online

Fantasy trực quan và đi bộ liên tục, nhưng cần giữ/stream rất nhiều layout, collision, asset và authority; khó cô lập griefing, capacity, version và mobile memory. Dedicated compute tỷ lệ theo số nhà thay vì số phiên đang có người.

### B — Hometown là directory mặt tiền sticky; nhà là snapshot + instance theo demand

Hometown chỉ render façade/showcase card được gán động. Cổng nhà route tới snapshot async hoặc tạo HomeVisitSession khi có người cần shared state. Solo editor dùng cùng aggregate/persistence nhưng không cần realtime server. Cách này giữ cảm giác hàng xóm và giới hạn cost theo activity thật.

### C — Nhà chỉ là màn async/menu, không có realtime visit

Rẻ và đơn giản nhất nhưng không đáp ứng social fantasy, paired furniture, home party hoặc return-to-neighborhood. Khó biến nhà thành “social object” thay vì collection screen.

## Quyết định

Chọn **B** với các rule bắt buộc:

1. `Housing` sở hữu `HomeAggregate`, layout revision, placement validation, visibility và published snapshot. Layout là data stable-ID; prefab/Addressables chỉ là presentation mapping.
2. `Hometown` là Community shard với các slot façade. Slot được materialize từ social graph/read model theo ưu tiên configurable: own home anchor → party/Tri Kỷ/friends → recent positive → opt-in Showcase → fallback NPC/empty plot. Assignment sticky theo session/TTL; không phải địa chỉ cố định hay ownership đất server-wide.
3. Public directory chỉ chứa minimum card: owner display projection, façade/theme, access badge và portal target opaque. Không chứa full layout, exact presence, endpoint hoặc tọa độ.
4. **Về Nhà** load owner snapshot mà không cần DGS. Khi ra cửa, `ReturnContext` đưa về shard cũ hoặc cấp `Xóm Nhà Tôi` tương thích có own façade anchor.
5. Realtime `HomeVisitSession` chỉ allocate khi có ít nhất hai participant hoặc interaction shared cần authority; đóng sau empty/grace config. Owner offline visit dùng published snapshot/read-only, không giả presence và không mở DGS.
6. SocialPartyShard tạo typed offer + target-bound, single-use `JoinGrant`/reservation. Join luôn spawn tại `HomeGate`, không tọa độ trong phòng. Party/friend/invite/privacy/capacity được kiểm lại khi accept và join.
7. Block là precedence cao nhất và thực thi hai chiều trên façade discovery, presence, DM, invite, reservation, teleport, visit, farm và paired interaction. Block khi đang ở nhà kick đối tượng về safe zone. Không relationship state nào cấm block.
8. Visitor mặc định `UseOnly`: không sửa/move/take furniture. Co-decorate chỉ thêm sau bằng explicit temporary role, expected revision, audit và undo/recovery.
9. Interactive furniture chỉ dùng registered profile/slot; không arbitrary script. Pure cosmetic có thể client-predict; occupancy/shared state do session quyết định; economic reward luôn thuộc activity/economy owner riêng.
10. Placement được preview local nhưng commit authoritative theo idempotent batch + expected layout revision + inventory transaction. Không backend write theo từng drag frame.
11. Offline free-text message/guestbook và public home-party directory bị deferred tới moderation/retention/cost gate. Preset reaction/postcard không có economic reward là bước trung gian.
12. Tri Kỷ là mutual social relation không power. Hủy được ngay; block luôn khả dụng; close-bond progress không mua bằng IAP và không dùng streak trừng phạt.

## Hệ quả

### Tích cực

- cảm giác xóm đông và ghé nhà vẫn tồn tại dù không có mega-server;
- compute tỷ lệ theo active shared visit, còn solo/offline chủ yếu là storage/read;
- privacy/safety policy có một enforcement path;
- layout save, façade discovery, realtime visit và activity portal scale/rollback độc lập;
- Hometown có thể ưu tiên người quen để tăng gặp lại mà không công khai địa chỉ.

### Tiêu cực

- đi qua cửa cần transition/loading và có thể không liền mạch tuyệt đối;
- phải xây materialized façade read model, ReturnContext, cache invalidation và snapshot migration;
- session authority cho furniture làm tăng test matrix so với nhà chỉ async;
- dynamic neighborhood có thể thấy “giả” nếu assignment đổi quá nhanh hoặc façade không phản ánh nhà.

### Rủi ro và cách giảm

- **Xóm thay người liên tục:** sticky assignment + preserve party/friend slots trong TTL; chỉ refresh có chủ đích.
- **Nhà đẹp thành popularity contest/pay-to-display:** opt-in Showcase, curated diversity, không rank/reward theo like ở launch.
- **Spam invite/DM:** per-actor/per-target rate, DND, friend-only default, block/report tại card/message.
- **Layout nặng làm rớt FPS:** budget profile theo device, counter trong Edit Mode, validation và benchmark ceiling trước scale catalog.
- **Snapshot cũ/asset thiếu:** release/version pin, safe placeholder, migration dry-run và recovery inventory; không xóa record.
- **Session cost tăng:** on-demand allocation, close grace, async offline visit và dashboard cost/visit-minute.

## Cổng xác nhận

- pure placement/migration test và idempotent inventory-backed batch commit pass;
- Hometown directory không trả full layout/exact location; block/cache invalidation contract test pass;
- Về Nhà → Ra Cửa → sticky Hometown và invite → HomeGate → return/reconnect pass;
- offline visit tạo zero dedicated session; active visit cost/visit-minute nằm trong budget đã duyệt;
- target-device ceiling layout đạt FPS/memory/load SLO;
- creator cohort chứng minh visit acceptance, meaningful interaction và repeat visit tăng mà report/block không vượt safety gate;
- offline DM/public home party chỉ mở sau retention, parental control, moderation SLA và cost forecast.

Mọi runtime/network/load/device gate hiện `PENDING USER-RUN/CI`.

## Migration/rollback

- Disable public façade/Showcase vẫn giữ nút Về Nhà và direct friend invite; layout không mất.
- Disable realtime visit chuyển nhà sang owner-only + async read-only snapshot; interaction shared bị ẩn bằng feature flag.
- Hometown assignment algorithm có version; rollback projection rồi rebuild card, không migration layout.
- Transport/hosting/database adapter thay được vì contract không chứa vendor type.
- Nếu co-decorate gây conflict/grief, revoke role feature flag; audit/recovery inventory khôi phục active revision trước.

## Nguồn

- [Play Together — What is House Decoration?](https://help-playtogether.haegin.kr/hc/en-us/articles/1500008806361-What-is-House-Decoration)
- [Play Together — What is a Home Party?](https://help-playtogether.haegin.kr/hc/en-us/articles/1500008525081-What-is-a-Home-Party)
- [Play Together — What are Friends?](https://help-playtogether.haegin.kr/hc/en-us/articles/1500008522441-What-are-Friends)
- [Play Together — What is Summon?](https://help-playtogether.haegin.kr/hc/en-us/articles/1500008520401-What-is-Summon)
- [Play Together — What happens if I block someone?](https://help-playtogether.haegin.kr/hc/en-us/articles/10995971974169-What-happens-if-I-block-someone)
- [Play Together — June 16th 1.41.0 update: offline house visit](https://help-playtogether.haegin.kr/hc/en-us/articles/7512157676441-June-16th-1-41-0-Update-Details)
- [Palia patch 0.183 — decor counter, visitor presence and Home Tours](https://www.palia.com/news/patch-183)
- [Sky — player friendship system](https://thatgamecompany.helpshift.com/hc/en/17-sky-children-of-the-light/faq/1453-what-is-the-player-to-player-friendship-system-how-do-i-unlock-abilities-with-my-friend/)
- [Social world research](../../references/social/social-world-spec.md)
- [ADR-0008](ADR-0008-playfab-managed-meta-backend.md)
- [ADR-0009](ADR-0009-zone-scene-addressables-and-server-topology.md)

