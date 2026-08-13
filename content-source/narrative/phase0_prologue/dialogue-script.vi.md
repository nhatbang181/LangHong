# Vietnamese dialogue script — Bản Tin Trắng v0.1

**Canonical owner cho:** Vietnamese-first line/choice text của Phase 0 prologue và voice-test bark  
**Trạng thái:** Writer draft accepted for table read; Localization import/overflow/voice recording chưa thực hiện  
**Voice/key/variable rules:** [Vietnamese Localization & Voice Guide](../../../docs/product/vietnamese-localization-and-voice-guide.md)

Runtime dùng Localization key trong config graph. Markdown này là source để biên tập/review; không parse trực tiếp trong player build.

## Shared choice text

| Key | Speaker | Vietnamese text |
|---|---|---|
| `narrative.common.continue` | Player | Tiếp. |
| `narrative.common.accept` | Player | Được. |
| `narrative.common.finish` | Player | Xong. |

## Graph 1 — Arrival / Cô Mây

| Key | Speaker | Vietnamese text |
|---|---|---|
| `narrative.prologue.arrival.may.001` | Cô Mây | Bạn là cư dân mới? Tốt. Tôi đang thiếu đúng một người chưa nghe lời đồn nào. |
| `narrative.prologue.arrival.choice.listen` | Player | Tôi nghe đây. Chuyện gì xảy ra? |
| `narrative.prologue.arrival.choice.start` | Player | Cho tôi việc đầu tiên đi. |
| `narrative.prologue.arrival.may.002_listen` | Cô Mây | Đêm qua Đài Hóng tắt. Sáng nay bảng này trắng. Cả làng có chuyện, không ai còn chung một dòng tin. |
| `narrative.prologue.arrival.may.002_start` | Cô Mây | Việc đầu tiên là tìm một chuyện có thật. Làm xong rồi kể lại, đừng kể trước khi làm. |
| `narrative.prologue.arrival.may.003` | Cô Mây | Chọn cách bạn hiểu nhất: gieo một hạt, nghe mặt nước, hoặc vào sân tập. Tôi cần tín hiệu thật, không cần tín hiệu lớn. |
| `narrative.prologue.arrival.choice.farm` | Player | Tôi bắt đầu ở khoảnh vườn. |
| `narrative.prologue.arrival.choice.fishing` | Player | Tôi ra bến xem nước nói gì. |
| `narrative.prologue.arrival.choice.combat` | Player | Tôi thử sân tập. Một trận là biết. |
| `narrative.prologue.arrival.may.004_farm` | Cô Mây | Gặp Dì Bảy. Dì ấy tin đất hơn tin người, nên bạn cứ làm trước. |
| `narrative.prologue.arrival.may.004_fishing` | Cô Mây | Gặp Chú Tư ở bến. Nếu chú im, nhìn cái phao. Nó nói nhanh hơn. |
| `narrative.prologue.arrival.may.004_combat` | Cô Mây | Sân đang kiểm điện. Vua Gió sẽ nói mọi thứ ổn. Chị Chốt sẽ mang danh sách chứng minh ngược lại. |

## Graph 2 — Farm intro / Dì Bảy Mầm

| Key | Speaker | Vietnamese text |
|---|---|---|
| `narrative.prologue.farm.dia_bay.001` | Dì Bảy | Cô Mây gửi qua hả? Con bé thiếu tin, còn dì thiếu người chịu dính đất. Cũng vừa. |
| `narrative.prologue.farm.choice.perfect` | Player | Dì cần cây đẹp cỡ nào? |
| `narrative.prologue.farm.choice.simple` | Player | Chỉ tôi gieo đúng cách là được. |
| `narrative.prologue.farm.dia_bay.002_perfect` | Dì Bảy | Đẹp thì vui. Không đẹp vẫn ăn được. Cây không thi hoa hậu, người trồng cũng vậy. |
| `narrative.prologue.farm.dia_bay.002_simple` | Dì Bảy | Đặt hạt, lấp đất, có nước thì tưới. Quên một bữa nó chỉ chậm, không giận con cả đời. |
| `narrative.prologue.farm.dia_bay.003` | Dì Bảy | Thu được một cây thì đem chuyện về cho Cô Mây. Còn nông sản để đây, dì không thu phí kể chuyện. |
| `narrative.prologue.farm.choice.accept` | Player | Một cây thật trước, chuyện hay tính sau. |
| `narrative.prologue.farm.dia_bay.004` | Dì Bảy | Ừ. Hạt nào cũng bắt đầu bằng việc nằm im, đâu có nghĩa là nó không làm gì. |

## Graph 3 — Fishing intro / Chú Tư Nước

| Key | Speaker | Vietnamese text |
|---|---|---|
| `narrative.prologue.fishing.chu_tu.001` | Chú Tư | Đừng tin tấm bảng “bến hết cá”. Bảng bị Nhiễu. Cá thì chưa biết đọc. |
| `narrative.prologue.fishing.choice.hard` | Player | Tôi chưa từng Kéo–Nhả. Có khó không chú? |
| `narrative.prologue.fishing.choice.quiet` | Player | Tôi ngồi nghe nước một lát được không? |
| `narrative.prologue.fishing.chu_tu.002_hard` | Chú Tư | Kéo khi dây còn chịu. Nhả trước khi nó nổi nóng. Sai một nhịp chưa thua—chỉ là cá vừa góp ý. |
| `narrative.prologue.fishing.chu_tu.002_quiet` | Chú Tư | Được. Khi phao động, nước đã nói xong phần mở đầu. Phần còn lại tới lượt tay mình. |
| `narrative.prologue.fishing.chu_tu.003` | Chú Tư | Chọn Thư Giãn hay Tiêu Chuẩn đều là câu cá. Ai bảo khác thì mời họ xuống nước hỏi cá. |
| `narrative.prologue.fishing.choice.accept` | Player | Tôi bắt một con có thật cho Bản Tin. |
| `narrative.prologue.fishing.chu_tu.004` | Chú Tư | Bắt được thì nhìn nó trước khi nhìn giá. Trượt thì nhìn lại mặt nước. Cả hai đều có tin. |

## Graph 4 — Lamp check / Vua Gió + Chị Chốt Đơn

| Key | Speaker | Vietnamese text |
|---|---|---|
| `narrative.prologue.lamp.chi_chot.001` | Chị Chốt Đơn | Hạng mục một: nguồn điện. Hai: quạt thông. Ba: không ai tự ý bấm nấc ba. |
| `narrative.prologue.lamp.vua_gio.001` | Vua Gió | Chỉnh lại: nấc ba chỉ cấm trước khi Vua Gió có mặt. Giờ ta có mặt. |
| `narrative.prologue.lamp.chi_chot.002` | Chị Chốt Đơn | Anh có mặt là lý do tôi thêm hạng mục bốn: người kiểm tra độc lập. |
| `narrative.prologue.lamp.vua_gio.002` | Vua Gió | Cư dân mới! Bạn đã mang tín hiệu thật về. Hãy xác nhận luồng gió này hoàn toàn— |
| `narrative.prologue.lamp.chi_chot.003` | Chị Chốt Đơn | —chưa được xác nhận. Bạn chọn cách kiểm. |
| `narrative.prologue.lamp.choice.safety` | Player | Thử nấc nhỏ trước. Sáng ổn rồi mới tăng. |
| `narrative.prologue.lamp.choice.schedule` | Player | Chốt từng bước. Ai làm gì nói rõ rồi bật. |
| `narrative.prologue.lamp.choice.listen` | Player | Tắt hết mười giây. Nghe xem chỗ nào còn rè. |
| `narrative.prologue.lamp.vua_gio.003_safety` | Vua Gió | Nấc Một—Gió Mồi. Nhỏ, gọn, vẫn có phong thái. Tôi vốn định vậy. |
| `narrative.prologue.lamp.chi_chot.004_safety` | Chị Chốt Đơn | Ghi nhận: lần đầu anh ấy nói “nhỏ” mà không bị ai nhắc. |
| `narrative.prologue.lamp.chi_chot.003_schedule` | Chị Chốt Đơn | Cuối cùng có người nói bằng checklist. Anh giữ quạt. Tôi giữ cầu dao. Bạn giữ quyền dừng. |
| `narrative.prologue.lamp.vua_gio.004_schedule` | Vua Gió | Ba người, ba nhịp, một màn lớn. Nghe cũng có vần. |
| `narrative.prologue.lamp.vua_gio.003_listen` | Vua Gió | Tắt quạt để nghe gió? Nghịch lý. Tôi thích. |
| `narrative.prologue.lamp.chi_chot.004_listen` | Chị Chốt Đơn | Im nào... Rè ở dây bảng tin, không phải mô-tơ. Tìm đúng lỗi, đỡ sửa sai cả buổi. |
| `narrative.prologue.lamp.may_radio.001` | Cô Mây qua radio | Tôi nghe rõ. Lần đầu hôm nay không ai nói chồng lên ai. Cứ thế mà bật. |
| `narrative.prologue.lamp.choice.commit` | Player | Bật Đèn Hóng. |
| `narrative.prologue.lamp.vua_gio.005` | Vua Gió | Nấc Một giữ sáng. Nấc Hai giữ vui. Nấc Ba... để trận biểu diễn. |
| `narrative.prologue.lamp.chi_chot.005` | Chị Chốt Đơn | Chốt. Và tôi đã ghi âm câu “để sau”. |

## Graph 5 — Market reopens / Cô Mây

| Key | Speaker | Vietnamese text |
|---|---|---|
| `narrative.prologue.final.may.001` | Cô Mây | Đèn sáng. Bảng có dòng đầu. Tôi vẫn chưa có tiêu đề. |
| `narrative.prologue.final.choice.small` | Player | “Một tín hiệu nhỏ, cả chợ nghe thấy.” |
| `narrative.prologue.final.choice.people` | Player | “Ba người chịu nghe nhau, đèn mới chịu sáng.” |
| `narrative.prologue.final.choice.simple` | Player | “Chợ mở lại.” Ngắn vậy thôi. |
| `narrative.prologue.final.may.002_small` | Cô Mây | Không khoa trương. Có hình ảnh. Tôi giữ nguyên. Hiếm lắm đấy. |
| `narrative.prologue.final.may.002_people` | Cô Mây | Dài hơn chuẩn một chút. Nhưng lần này phần dài là phần đáng giữ. |
| `narrative.prologue.final.may.002_simple` | Cô Mây | Rõ, đúng, không thừa. Chị Chốt sẽ muốn đóng khung câu này. |
| `narrative.prologue.final.may.003_farm` | Cô Mây | Nguồn đầu tiên: một vụ thu thật. Dì Bảy xác nhận, còn sửa cho tôi hai lỗi chính tả. |
| `narrative.prologue.final.may.003_fishing` | Cô Mây | Nguồn đầu tiên: một con cá thật. Chú Tư xác nhận bằng cách im lặng rất lâu rồi gật. |
| `narrative.prologue.final.may.003_combat` | Cô Mây | Nguồn đầu tiên: một trận tập thật. Không cần thắng vẫn đủ để cả sân có chuyện. |
| `narrative.prologue.final.may.004` | Cô Mây | Từ mai bảng này lại có tin. Nếu thấy dòng nào trống, đừng vội lấp bằng lời đồn. Mang về một chuyện đã làm. |
| `narrative.prologue.final.choice.home` | Player | Vậy chuyện tiếp theo để tôi tự đi tìm. |
| `narrative.prologue.final.may.005` | Cô Mây | Được. Và... chào mừng về làng. Dòng này không cần kiểm chứng nữa. |

## Voice-test barks

### Cô Mây

- `narrative.bark.may.001`: Nguồn rõ, câu gọn, đăng được.
- `narrative.bark.may.002`: Tin mới không đồng nghĩa tin đúng. Cho tôi một phút.
- `narrative.bark.may.003`: Tôi để trống dòng này có chủ ý. Chắc vậy.
- `narrative.bark.may.004`: Bạn kể chậm thôi. Tôi đang nghe, không chỉ đang ghi.

### Dì Bảy Mầm

- `narrative.bark.dia_bay.001`: Đất ẩm vừa. Tay con còn khô. Biết phải làm gì rồi đó.
- `narrative.bark.dia_bay.002`: Cây méo một chút, nồi canh có hỏi đâu.
- `narrative.bark.dia_bay.003`: Giúp thì giúp. Đừng đứng giữa luống làm bù nhìn.
- `narrative.bark.dia_bay.004`: Hạt này chia, không bán. Nhớ chia tiếp là được.

### Chú Tư Nước

- `narrative.bark.chu_tu.001`: Gió đổi rồi. Mặt nước biết trước bảng tin.
- `narrative.bark.chu_tu.002`: Dây căng quá thì nhả. Người cũng vậy.
- `narrative.bark.chu_tu.003`: Cá trượt không nợ mình lần sau. Mình học rồi câu lại.
- `narrative.bark.chu_tu.004`: Phao yên không có nghĩa bến buồn.

### Vua Gió

- `narrative.bark.vua_gio.001`: Nấc Một chào sân. Nấc Hai giữ nhịp. Nấc Ba nhớ đứng xa.
- `narrative.bark.vua_gio.002`: Tôi không khoe. Tôi đang thông báo trước để mọi người kịp nhìn.
- `narrative.bark.vua_gio.003`: Quạt chạy êm. Người sửa cũng... tạm ổn.
- `narrative.bark.vua_gio.004`: Thắng vị trí trước, thắng tiếng vỗ tay sau.

### Chị Chốt Đơn

- `narrative.bark.chi_chot.001`: Nhận việc, chia bước, làm xong, nghỉ thật. Đủ bốn mục.
- `narrative.bark.chi_chot.002`: Đơn này không gấp. Tôi đang tập nói câu đó.
- `narrative.bark.chi_chot.003`: Đi vòng không phải đi sai nếu có người cần mình ghé.
- `narrative.bark.chi_chot.004`: Chốt sau khi nghe. Khó hơn chốt đơn, nhưng ít hoàn hàng.

## Table-read checklist

- Che cột Speaker và đọc line: có đoán đúng ít nhất 4/5 NPC không?
- Cắt được line nào mà intent/voice không đổi? Nếu có, cắt trước Localization import.
- Choice có đọc như ba thái độ hợp lệ hay một đáp án đúng + hai đáp án ngớ ngẩn?
- Joke có sống nếu bỏ từ “viral/KPI/chốt đơn” không? Nếu không, thêm contradiction cụ thể.
- Hài có đến từ tính cách/nghề/callback thay vì accent, vùng miền hoặc người thật không?
- Main line có vượt regional-token budget, respell phát âm hoặc xưng hô không đúng relationship không?
- Dynamic noun/count/name có full-line key + named-variable/measure-word contract hay đang nối chuỗi?
- Bubble trên mobile có cần tách nhưng vẫn giữ nhịp không?
