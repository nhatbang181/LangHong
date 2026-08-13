# Overworld pixel-inspired reference pack 001

**Loại:** visual research/reference, không phải source of truth hay asset được phép ship  
**Ngày nhận:** 2026-08-08  
**Nguồn nhận:** 13 ảnh người dùng cung cấp trong Codex; ảnh 1 và 2 trùng nội dung nên chỉ lưu một bản  
**Source title/author:** đối chiếu là *Chef RPG* — World 2 Studio / Pixel Architect  
**Official source:** [Steam product page](https://store.steampowered.com/app/1796790/Chef_RPG/) + [development updates](https://chef-rpg.backerkit.com/hosted_preorders/project_updates?page=4)  
**License:** chưa có quyền dùng làm conditioning/training/runtime input  
**Rights status:** `pending` — chỉ dùng để phân tích đặc tính thị giác nội bộ

## Phạm vi sử dụng

- Được dùng để rút ra ngôn ngữ hình ảnh cấp cao: camera, pixel density, silhouette, palette, độ tương phản, quy mô nhân vật/môi trường và cách tách portrait khỏi overworld sprite.
- Không dùng nguyên ảnh làm input conditioning, training set, texture, marketing art hoặc runtime asset trước khi rights review được duyệt.
- Không prompt bằng tên game, studio hoặc họa sĩ để yêu cầu sao chép phong cách. Prompt production phải mô tả bằng thuộc tính thị giác độc lập và kết hợp art direction riêng của Làng Hóng.

## Đặc tính nên kế thừa ở mức ý tưởng

- Góc nhìn 3/4 top-down, nhân vật nhỏ nhưng silhouette, tóc và màu trang phục vẫn đọc được giữa môi trường dày chi tiết.
- Pixel art độ phân giải trung bình: cụm màu có chủ đích, cạnh sắc, outline tối có chọn lọc; tránh nhiễu từng pixel và tránh retro 16-bit quá thô.
- Môi trường tạo chiều sâu bằng lớp foreground/midground/background, bóng tiếp xúc và vật thể che khuất; mùa và thời tiết đổi palette nhưng không đổi material language.
- Kiến trúc, cây cối và props dùng shape lớn trước, chi tiết nhỏ sau; độ tương phản thấp hơn nhân vật ở vùng không tương tác.
- Portrait hội thoại là asset riêng, nhiều chi tiết hơn overworld sprite nhưng dùng chung tóc, mặt, costume marker và palette.
- UI có khối tối, viền rõ và font bitmap dễ đọc; chỉ xem là mood reference, chưa phải UI requirement.

## Điều chỉnh riêng cho Làng Hóng

- Thay kiến trúc/biển hiệu/đồ ăn bằng chất liệu Việt Nam đương đại có research và cultural review, không bê nguyên motif trong ảnh.
- Giữ art direction canonical: overworld 3/4 pixel-inspired/painterly; combat dùng rig side-view riêng nhưng cùng identity và costume ID.
- Tạo tiles/props theo module có grid, pivot và collision rõ; AI chỉ tạo concept/variant, artist cleanup để bảo đảm tileability và gameplay readability.
- Đối với nhân vật người thật được stylize, khóa master identity trước rồi mới sinh overworld rig, portrait và animation reference.

## Khả năng tái tạo bằng pipeline hiện tại

| Hạng mục | Khả thi | Ghi chú |
|---|---|---|
| Master character từ ảnh người thật | Cao | GPT Image 2 reference-guided edit, sau đó human chỉnh nhận diện và costume |
| Portrait hội thoại pixel-inspired | Cao | Tạo từ locked master, không tạo độc lập khỏi overworld identity |
| Overworld sprite 3/4 một pose | Cao | Cần khóa camera, tỷ lệ cơ thể, palette và target-size preview |
| Idle/walk ngắn | Trung bình–cao | Agent Sprite Forge tạo grid theo từng action, anchor/QC rồi human cleanup |
| Một cảnh minh họa giống mood | Cao | Phù hợp concept/mockup, không dùng thẳng làm map production |
| Tileset/map lớn liền mạch | Trung bình | Cần artist tách module, sửa seam, collision, depth sorting và mùa/thời tiết |
| Full animation set prompt từng frame | Thấp/không dùng | Trái pipeline đã chấp thuận vì identity, pivot và timing dễ drift |

## File inventory

12 ảnh duy nhất nằm trong `images/`; checksum nằm tại `SHA256SUMS.txt`. File `codex-clipboard-59b6cfb1-fdcd-4148-9123-d736ebdf4edc.png` không lưu thêm vì trùng SHA-256 với ảnh `01-winter-dialogue-portrait.png`.
