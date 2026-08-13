# Cấu trúc Google Docs bằng tabs

**Trạng thái:** Implemented — 2026-08-08  
**Owner:** Product Owner / Technical Lead  
**Canonical for:** cấu trúc tab và workflow đồng bộ Google Docs mirror  
**Quyết định:** dùng một Google Doc với 6 top-level tabs, tối đa 2 cấp. Tài liệu đã được migration vật lý theo cấu trúc này.

## 1. Ba phương án

### A — Giữ một tab duy nhất

Phù hợp khi tài liệu dưới khoảng 15–20 trang hoặc chỉ một nhóm đọc tuyến tính.

Ưu: tìm kiếm/copy/export đơn giản.  
Nhược: outline rất dài; người đọc gameplay gặp quá nhiều backend; cập nhật toàn bộ dễ làm mất vị trí/comment.

**Kết luận:** không còn phù hợp với GDD hiện tại.

### B — Một Google Doc, 6 top-level tabs

Phù hợp giai đoạn tiền sản xuất: một link để chia sẻ nhưng điều hướng rõ.

**Đây là phương án đã triển khai.**

### C — Tách thành nhiều Google Docs trong một Drive folder

Phù hợp khi team/permission/lifecycle tách hẳn: GDD public-ish, architecture private, operations restricted.

Ưu: permission và ownership rõ.  
Nhược: link/version/search phân tán; dễ duplicate quyết định.

**Kết luận:** chỉ dùng khi team lớn hoặc cần quyền truy cập khác nhau.

## 2. Cấu trúc 6 tabs khuyến nghị

```text
00 — Bắt đầu & Quyết định
├─ Tầm nhìn/North Star
├─ Quyết định đang hiệu lực
├─ Quyết định đang chờ spike
└─ Link build/playtest/roadmap

01 — Game Design
├─ Core loop & economy
├─ Combat
├─ Social & Community
├─ Farming & Housing
├─ Fishing
└─ Bài Hóng & Minigames

02 — Art, UI & Content
├─ Art direction
├─ UI/UX landscape mobile
├─ Content pipeline
└─ Vietnamese visual references

03 — Technical Architecture
├─ System & folder structure
├─ Multiplayer & Dedicated Server
├─ Backend options
├─ Database & persistence
├─ Security/authority
└─ Cost & scaling

04 — Roadmap & Go-to-market
├─ Phase 0 Foundation
├─ Phase 1 Combat Marketing Slice
├─ Creator Alpha
├─ Social/Farm/Fishing expansion
└─ Metrics & go/no-go

05 — Research, ADR & References
├─ ADR summary
├─ Fishing research
├─ Social/game references
├─ Technical sources
└─ Open questions/backlog
```

Google Docs hỗ trợ tab/subtab và có thể nest tối đa ba cấp. Dự án chỉ nên dùng **hai cấp** để không biến navigation thành cây thư mục phức tạp.

## 3. Ownership: Google Docs và repo Markdown

Không để hai nguồn cùng tự nhận là source of truth.

| Nội dung | Source of truth | Google Docs làm gì |
|---|---|---|
| Product vision/scope/GDD | `GAME_DESIGN_DOCUMENT.md` trong giai đoạn agent-driven hiện tại | bản đọc/review cho stakeholder |
| Architecture/BE/DB/rules | `AGENTS.md` + `docs/architecture/` + ADR | tóm tắt và decision matrix |
| Feature spec | `docs/features/` | link/summary khi cần review |
| Research/ref | `references/` | curated findings, không biến thành requirement |
| Comment/feedback | Google Docs | triage thành issue/spec/ADR trước khi code |

Nếu team muốn Google Docs thành product source of truth sau này, phải đổi workflow rõ: export/sync có owner, không sửa song song hai phía tùy ý.

## 4. Quy tắc đặt tên tab

- Prefix hai chữ số giữ thứ tự ổn định.
- Tên tab mô tả loại quyết định, không tên mơ hồ như “Khác”, “Ý tưởng”.
- Feature nhỏ là heading/subtab trong domain, không tạo top-level tab mới.
- Tab có owner/status/last reviewed ở đầu.
- Mỗi tab mở đầu bằng “Decision summary” 5–10 dòng, rồi chi tiết.

## 5. Migration an toàn từ tài liệu hiện tại

1. Export/backup bản hiện tại trước khi đổi tabs.
2. Tạo 6 tab rỗng, đặt tên và outline.
3. Copy từng nhóm section; kiểm heading, table, link và comment.
4. Tab `00` chứa mục lục/link, không duplicate toàn bộ nội dung.
5. Tìm 10 chuỗi sentinel từ đầu/cuối mỗi nhóm để xác nhận không mất đoạn.
6. Kiểm trạng thái “Đã lưu vào Drive” sau từng tab.
7. Giữ backup ít nhất một milestone; không xóa tab cũ trước khi QA xong.

## 6. Cách đồng bộ sau khi đã chia tabs

- Không dán lại toàn bộ document cho một thay đổi nhỏ.
- Mỗi tab map tới một hoặc vài Markdown source rõ ràng.
- Architecture update: sửa Markdown + ADR trước, sau đó cập nhật tab 03 theo section liên quan.
- Product update: sửa GDD và tab 01/04.
- Dùng changelog ngắn trong tab 00; không duplicate nội dung chi tiết.
- Mỗi milestone chạy link/heading/sentinel check.

## 7. Quyết định đã thực hiện

Đã chọn và triển khai **B — một Google Doc, 6 top-level tabs, tối đa 2 cấp** vào ngày 2026-08-08. Sáu tab hiện đều ở cấp cao nhất; chưa tạo subtab để giữ điều hướng đơn giản.

## 8. Bản ghi migration 2026-08-08

Mapping vật lý hiện tại giữ nguyên số section cũ để dễ đối chiếu:

- `00 — Bắt đầu & Quyết định`: phần mở đầu, section 1–4 và 21–22.
- `01 — Game Design`: section 5–14.
- `02 — Art, UI & Content`: section 15.
- `03 — Technical Architecture`: section 16.
- `04 — Roadmap & Go-to-market`: section 17–20.
- `05 — Research, ADR & References`: section 23.

QA migration:

- Đã export backup `.docx` trước khi thay đổi.
- Xác nhận đúng 6 top-level tabs, không có subtab.
- So sánh 848 paragraph có nội dung trước/sau: `0 missing`, `0 extra`.
- Đối chiếu 74 hyperlink relationship trước/sau: `0 missing`, `0 extra`.
- Google Docs hiển thị trạng thái `Đã lưu vào Drive` sau migration.

## 9. Nguồn

- Google Docs Help — document tabs/subtabs: https://support.google.com/docs/answer/15499791
