# Chef RPG video reference pack 002

**Loại:** visual research/reference, không phải source of truth hay asset được phép ship  
**Ngày capture:** 2026-08-08  
**Nguồn:** [Chef RPG | 100 Ngày Trở Thành Vua Đầu Bếp](https://www.youtube.com/watch?v=mwkZXDmEKq4)  
**Uploader:** Saikuno  
**Video ID:** `mwkZXDmEKq4`  
**Source duration:** `6960` giây (`01:56:00`)  
**Source presentation:** `1920×1080`; bản làm việc tạm dùng để trích frame là `854×480`, 30 fps  
**Copyright owner/license:** chưa xác minh đầy đủ; video/game footage không cấp quyền production cho Làng Hóng  
**Rights status:** `pending` — chỉ dùng phân tích thị giác nội bộ

## Phạm vi sử dụng

- Được dùng để quan sát thuộc tính cấp cao: camera 3/4, scale actor/environment, silhouette, material, palette, lighting, biome variation, portrait/dialogue framing và UI hierarchy.
- Không dùng các PNG này làm conditioning, training set, texture, runtime asset, marketing art hoặc source để trace/copy asset.
- Không prompt bằng tên game, studio, uploader hoặc artist để yêu cầu sao chép style. Production prompt phải dùng mô tả thuộc tính độc lập và art direction riêng của Làng Hóng.
- Đây là bằng chứng intake bổ sung cho [Visual Style Bible](../../../../docs/product/visual-style-bible.md); reference pack không tự thay đổi requirement hoặc thông số candidate.

## Capture plan

Video dài gần hai giờ nên pack dùng sáu burst phân bố theo thời gian. Mỗi burst giữ 10 frame liên tiếp ở nhịp `1 frame/giây`, tổng cộng 60 PNG:

| Burst | Timestamp | Trọng tâm quan sát |
|---|---|---|
| 01 | `00:07:00–00:07:09` | waterfront/town, façade, mái, cầu gỗ, nước, portrait |
| 02 | `00:10:00–00:10:09` | night palette, local light, đường đi và silhouette |
| 03 | `00:12:00–00:12:09` | forest traversal, cây/cỏ, actor scale và movement staging |
| 04 | `01:15:00–01:15:09` | dialogue/portrait, menu state và UI hierarchy |
| 05 | `01:25:00–01:25:09` | coast/seasonal palette, NPC spacing và portrait transition |
| 06 | `01:50:00–01:50:09` | snow biome, cold lighting, architecture và dialogue portrait |

Nhịp 1 fps đủ để so composition, pose staging và state transition nhưng **không đủ để suy ra số frame/cadence của walk, idle hoặc combat**. Khi khóa animation cần capture clip ngắn ở native fps hoặc frame-step riêng từ nguồn được phép.

## Điều rút ra cho benchmark Làng Hóng

- Một camera/projection family có thể giữ ổn định qua town, forest, coast và snow trong khi palette/time-of-day đổi mạnh.
- Nhân vật overworld nhỏ vẫn đọc được nhờ hair mass, costume color block, contact point và value separation; facial identity chi tiết được chuyển sang portrait riêng.
- Local light ban đêm tạo pool sáng có chủ đích quanh cửa/đèn/đường, không nâng sáng đều toàn map.
- Building, foliage và terrain dùng primary shape lớn trước; texture/detail tập trung ở edge, trim và landmark thay vì noise đồng đều.
- Dialogue portrait, overworld sprite và UI phải được review cùng một frame để kiểm tra identity bridge và visual hierarchy.
- Các cảnh menu/loading cho thấy UI cần được xem như một art subsystem riêng; chúng không phải bằng chứng để copy layout hoặc iconography.

## File inventory

- `images/`: 60 PNG, đặt tên `frame-NN-tSSSSs.png`.
- `contact-sheet-01.png` đến `contact-sheet-03.png`: ba sheet QA, mỗi sheet 20 frame.
- `source-metadata.json`: metadata tối thiểu và capture plan, không chứa signed stream URL/cookie.
- `SHA256SUMS.txt`: checksum cho toàn bộ PNG và metadata của pack.

Pack không giữ video nguồn hoặc tool tải tạm. Các file tạm chỉ phục vụ extraction và phải bị xóa sau validation.
